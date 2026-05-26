Imports System.IO
Imports System.Threading
Imports Microsoft.WindowsAzure.Storage.Blob
Imports Microsoft.WindowsAzure.Storage


Public Class Downloader

    Private _mailBoxes As New FileMailBoxCollection

    Private _containerETAG As String

    Private _cancellationTokenSource As CancellationTokenSource
    Private _runningTask As Task

    Private _currentProgress As DownloadProgessInfo


    Public Event ScanningBlobs As EventHandler(Of ScanningBlobsEventArgs)
    Protected Overridable Sub OnScanningBlobs(ByVal e As ScanningBlobsEventArgs)
        RaiseEvent ScanningBlobs(Me, e)
    End Sub

    Public Event FilesFound As EventHandler(Of FilesFoundEventArgs)
    Protected Overridable Sub OnFilesFound(ByVal e As FilesFoundEventArgs)
        RaiseEvent FilesFound(Me, e)
    End Sub

    Public Event TransferProgress As EventHandler(Of TransferProgressEventArgs)
    Protected Overridable Sub OnTransferProgress(ByVal e As TransferProgressEventArgs)
        RaiseEvent TransferProgress(Me, e)
    End Sub

    Public Event TransferComplete As EventHandler(Of TransferCompleteEventArgs)
    Protected Overridable Sub OnTransferComplete(ByVal e As TransferCompleteEventArgs)
        RaiseEvent TransferComplete(Me, e)
    End Sub

    Public Event DownloaderStateChanged As EventHandler(Of EngineStateChangedEventArgs)
    Protected Overridable Sub OnDownloaderStateChanged(ByVal e As EngineStateChangedEventArgs)
        RaiseEvent DownloaderStateChanged(Me, e)
    End Sub

    Public Property ContainerName As String
    Public Property ConnectionString As String

    Public Sub New()
        Me.CheckIntervalSeconds = 5
    End Sub
    Public Property CheckIntervalSeconds As Integer
    Public ReadOnly Property Mailboxes As FileMailBoxCollection
        Get
            Return _mailBoxes
        End Get
    End Property
    Public ReadOnly Property IsRunning As Boolean
        Get
            Return _runningTask IsNot Nothing AndAlso Not _runningTask.IsCompleted
        End Get
    End Property


    Public Sub Start()
        StopEverything()

        _cancellationTokenSource = New CancellationTokenSource()

        Dim token As CancellationToken = _cancellationTokenSource.Token
        _runningTask = Task.Run(Function() CheckLoop(token), token)
    End Sub

    Public Async Function StopEverythingAsync() As Task
        If _cancellationTokenSource IsNot Nothing Then
            _cancellationTokenSource.Cancel()
        End If

        If _runningTask IsNot Nothing Then
            Try
                Await _runningTask
            Catch ex As Exception
                ' Ignore task cancellation/exceptions during stop
            End Try
        End If
    End Function

    Public Sub StopEverything()
        If _cancellationTokenSource IsNot Nothing Then
            _cancellationTokenSource.Cancel()
        End If

        If _runningTask IsNot Nothing Then
            Try
                _runningTask.Wait()
            Catch ex As Exception
                ' Ignore task cancellation/exceptions during stop
            End Try
        End If
    End Sub

    Private Async Function CheckLoop(ByVal token As CancellationToken) As Task

        OnDownloaderStateChanged(New EngineStateChangedEventArgs(EngineState.EngineOn))

        'We subtract from the present time so the first iteration of the loop will
        'perform the check
        Dim t As Date = Date.Now.AddSeconds(-(Me.CheckIntervalSeconds + 1))

        Do Until token.IsCancellationRequested
            If (Date.Now - t).TotalSeconds >= Me.CheckIntervalSeconds Then

                Try
                    OnDownloaderStateChanged(New EngineStateChangedEventArgs(EngineState.EngineOn, EngineSecondaryState.Scanning))

                    Dim files As FileDownloadInfo() = ResolveRelevantFiles(token)

                    If files.Length > 0 AndAlso Not token.IsCancellationRequested Then
                        OnFilesFound(New FilesFoundEventArgs(files.Length))

                        OnDownloaderStateChanged(New EngineStateChangedEventArgs(EngineState.EngineOn, EngineSecondaryState.TransferringFiles))
                        Await DownloadFilesAsync(files, token)

                    End If

                    t = Date.Now
                Catch ex As Exception
                    ' Log the error and continue, prevent app crash
                    System.Diagnostics.Debug.WriteLine("Error in Downloader CheckLoop: " & ex.Message)
                    t = Date.Now ' Reset timer even on error to prevent immediate tight loops
                End Try
            End If

            OnDownloaderStateChanged(New EngineStateChangedEventArgs(EngineState.EngineOn, EngineSecondaryState.Idle))
            Try
                Await Task.Delay(50, token)
            Catch ex As TaskCanceledException
                Exit Do
            End Try
        Loop

        OnDownloaderStateChanged(New EngineStateChangedEventArgs(EngineState.EngineOff))
    End Function

    Private Async Function DownloadFilesAsync(ByVal files As IList(Of FileDownloadInfo), ByVal token As CancellationToken) As Task

        _currentProgress = New DownloadProgessInfo

        _currentProgress.TotalProgess.BytesTransferred = 0
        _currentProgress.TotalProgess.TotalBytes = files.Sum(Function(f) f.FileSize)
        _currentProgress.TotalProgess.TotalFiles = files.Count
        _currentProgress.TotalProgess.FilesTransferred = 0

        'In case of multiple versions of the same file, we make sure
        'to download in order from earliest to latest.
        For Each f As FileDownloadInfo In files.OrderBy(Function(fff) fff.LastModified)

            _currentProgress.FileProgress.FileName = f.FileName
            _currentProgress.FileProgress.FileSize = f.FileSize
            _currentProgress.FileProgress.BytesTrans = 0

            Dim downloadedFile As String = Await DownloadBlobToTempFolderAsync(f.BlobReference, token)

            If downloadedFile = "<stopped>" Then
                Exit For
            End If

            For Each folder In f.DestinationFolders
                If Not Directory.Exists(folder) Then
                    Directory.CreateDirectory(folder)
                End If

                File.Copy(downloadedFile, folder + "\" + f.FileName, True)
            Next

            RemoveLocalMailboxesFromBlob(f.BlobReference)

            File.Delete(downloadedFile)

            _currentProgress.TotalProgess.FilesTransferred += 1

            If token.IsCancellationRequested Then Exit For
        Next

        If Not token.IsCancellationRequested Then
            RaiseProgressChanged()

            'It is not necessary to wait for this
            'to complete so we execute it on another thread.
            Dim blobRefs As List(Of CloudBlockBlob) = files.Select(Function(ff) ff.BlobReference).ToList()
            Dim cleanTask = Task.Run(Sub() CleanUpDeliveredBlobs(blobRefs))

            OnTransferComplete(New TransferCompleteEventArgs(files.Count, files.Count))
        End If
    End Function

    Private Async Function DownloadBlobToTempFolderAsync(ByVal blob As CloudBlockBlob, ByVal token As CancellationToken) As Task(Of String)

        Dim tempFolder As String = GetAndCreateTempFolder()
        Dim tmpFile As String
        Dim buffer As Byte()

        tmpFile = tempFolder + "\" + GenerateRandomFileName()

        Using fs As New FileStream(tmpFile, FileMode.Create, FileAccess.Write, FileShare.None)
            Using blobStream As Stream = Await blob.OpenReadAsync(token)
                Using br As BinaryReader = New BinaryReader(blobStream)
                    Using bw As New BinaryWriter(fs)
                        Do
                            If token.IsCancellationRequested Then
                                Return "<stopped>"
                            End If

                            buffer = br.ReadBytes(AppConstants.DOWNLOAD_BUFFER_SIZE)
                            If buffer.Length > 0 Then
                                bw.Write(buffer)

                                _currentProgress.FileProgress.BytesTrans += buffer.Length
                                _currentProgress.TotalProgess.BytesTransferred += buffer.Length

                                RaiseProgressChanged()
                            Else
                                Exit Do
                            End If

                        Loop
                    End Using
                End Using
            End Using
        End Using

        Return tmpFile
    End Function

    Private Function ResolveRelevantFiles(ByVal token As CancellationToken) As FileDownloadInfo()

        Dim ret As New List(Of FileDownloadInfo)
        Dim container As CloudBlobContainer = AzureSimple.GetContainer(Me.ConnectionString, Me.ContainerName)

        Dim blobs As CloudBlockBlob() = container.ListBlobs(Nothing, True, BlobListingDetails.Metadata).OfType(Of CloudBlockBlob)().ToArray
        Dim cnt As Integer = 0

        For Each b In blobs
            If token.IsCancellationRequested Then Exit For
            cnt += 1

            OnScanningBlobs(New ScanningBlobsEventArgs(cnt, blobs.Length))

            'Wait for exclusive write/delete access to this blob
            Using blobLock As IBlobLock = AzureSimple.SyncLockBlob(b)

                'Make sure the blob wasn't cleaned up by another instance of
                'the downloader on another machine while they held the lock
                If blobLock.BlobExists Then
                    Dim mailInfo As MailInfoMetadata = GetMailInfoMetadata(b, True)

                    If mailInfo IsNot Nothing Then
                        Dim destinations As String() = ResolveDownloadDestinations(mailInfo)

                        If destinations.Length > 0 Then
                            ret.Add(New FileDownloadInfo(mailInfo.FileName, b.Properties.Length, GetLocalTime(b.Properties.LastModified), destinations, b))
                        Else
                            'Deletes any delivered blob that may have escaped clean up
                            'due to crashes etc
                            If mailInfo.TargetMailBoxes.Count = 0 Then
                                b.Delete(DeleteSnapshotsOption.None, New AccessCondition With {.LeaseId = blobLock.LeaseID})
                            End If
                        End If

                    End If
                End If

            End Using
        Next

        Return ret.ToArray
    End Function

    Private Sub CleanUpDeliveredBlobs(ByVal blobs As IEnumerable(Of CloudBlockBlob))

        For Each b As CloudBlockBlob In blobs
            Using lock As IBlobLock = AzureSimple.SyncLockBlob(b)
                If lock.BlobExists Then
                    Dim mailInfo As MailInfoMetadata = GetMailInfoMetadata(b)

                    If mailInfo IsNot Nothing Then
                        If mailInfo.TargetMailBoxes.Count = 0 Then
                            b.Delete(DeleteSnapshotsOption.None, New AccessCondition With {.LeaseId = lock.LeaseID})
                        End If
                    End If
                End If
            End Using
        Next
    End Sub


    Private Sub RaiseProgressChanged()
        Dim e As New TransferProgressEventArgs(New FileProgress(_currentProgress.FileProgress.FileSize, _currentProgress.FileProgress.BytesTrans, _currentProgress.FileProgress.FileName), New TotalProgress(_currentProgress.TotalProgess.TotalBytes, _currentProgress.TotalProgess.BytesTransferred, _currentProgress.TotalProgess.TotalFiles, _currentProgress.TotalProgess.FilesTransferred))

        OnTransferProgress(e)
    End Sub


    Private Function ResolveDownloadDestinations(ByVal mailInfo As MailInfoMetadata) As String()
        Dim destFolders As New List(Of String)

        For Each mbName As String In mailInfo.TargetMailBoxes

            Dim mb As FileMailBox = Me.Mailboxes.FirstOrDefault(Function(m) m.MailBoxName.Equals(mbName, StringComparison.CurrentCultureIgnoreCase))

            If mb IsNot Nothing Then
                destFolders.Add(mb.Folder)
            End If
        Next

        Return destFolders.ToArray
    End Function

    Private Sub RemoveLocalMailboxesFromBlob(ByVal blob As CloudBlockBlob) ', ByVal mailboxes As IEnumerable(Of String))
        Using lock As IBlobLock = AzureSimple.SyncLockBlob(blob)
            Dim localMailboxes As String() = Me.Mailboxes.Select(Function(mb) mb.MailBoxName).ToArray
            Dim mbInfo As MailInfoMetadata = GetMailInfoMetadata(blob)

            If mbInfo IsNot Nothing Then
                Dim newList = mbInfo.TargetMailBoxes.
                    Where(Function(s) localMailboxes.
                    FirstOrDefault(Function(s2) s2.Equals(s, StringComparison.CurrentCultureIgnoreCase)) Is Nothing).ToArray

                mbInfo.TargetMailBoxes.Clear()
                mbInfo.TargetMailBoxes.AddRange(newList)

                blob.Metadata.Item("MAILINFO") = mbInfo.ToBase64
                blob.SetMetadata(New AccessCondition With {.LeaseId = lock.LeaseID})
            End If
        End Using

    End Sub

    Private Function GetAndCreateTempFolder() As String
        Dim folder As String = Application.StartupPath + "\TMP"

        If Not Directory.Exists(folder) Then
            Directory.CreateDirectory(folder)
        End If

        Return folder
    End Function

    Private Function GenerateRandomFileName() As String
        Return "BlobDownload[" + Guid.NewGuid.ToString + "].tmp"
    End Function

    Private Function GetMailInfoMetadata(ByVal blob As CloudBlockBlob) As MailInfoMetadata
        Return GetMailInfoMetadata(blob, False)
    End Function

    Private Function GetMailInfoMetadata(ByVal blob As CloudBlockBlob, ByVal metadataFetched As Boolean) As MailInfoMetadata

        If Not metadataFetched Then
            blob.FetchAttributes()
        End If

        If blob.Metadata.ContainsKey("MAILINFO") Then
            Return MailInfoMetadata.FromBase64(blob.Metadata.Item("MAILINFO"))
        End If

        Return Nothing
    End Function

    Private Function ContainerModified() As Boolean

        Dim cont As CloudBlobContainer = AzureSimple.GetContainer(Me.ConnectionString, Me.ContainerName)
        Dim ret As Boolean

        cont.CreateIfNotExists()

        cont.FetchAttributes()

        If String.IsNullOrEmpty(_containerETAG) Then
            ret = True
        Else
            ret = _containerETAG <> cont.Properties.ETag
        End If

        _containerETAG = cont.Properties.ETag

        Return ret
    End Function

    Private Function GetLocalTime(ByVal utc As DateTimeOffset) As Date
        Return utc.UtcDateTime.ToLocalTime
    End Function

    Private Class DownloadProgessInfo

        Private _fileProgress As New FileProg

        Private _totalPr As New TotalProg

        Public ReadOnly Property FileProgress As FileProg
            Get
                Return _fileProgress
            End Get
        End Property
        Public ReadOnly Property TotalProgess As TotalProg
            Get
                Return _totalPr
            End Get
        End Property

    End Class

    Private Class FileProg
        Public Property FileName As String
        Public Property FileSize As Long
        Public Property BytesTrans As Long
    End Class

    Private Class TotalProg
        Public Property TotalBytes As Long
        Public Property BytesTransferred As Long

        Public Property TotalFiles As Integer
        Public Property FilesTransferred As Integer
    End Class

    Private Class FileDownloadInfo
        Public Sub New(ByVal fileName As String, ByVal fileSize As Long, ByVal lastModified As Date, ByVal destinations As String(), ByVal blobRef As CloudBlockBlob)
            Me.FileName = fileName
            Me.FileSize = fileSize
            Me.DestinationFolders = destinations
            Me.LastModified = lastModified
            Me.BlobReference = blobRef
        End Sub
        Public Property FileName As String
        Public Property DestinationFolders As String()
        Public Property LastModified As Date


        Public Property BlobReference As CloudBlockBlob

        Public Property FileSize As Long

    End Class

End Class

Public Class ScanningBlobsEventArgs
    Inherits EventArgs

    Private _scanCount As Integer
    Private _total As Integer

    Public Sub New(ByVal scanCount As Integer, ByVal total As Integer)
        _scanCount = scanCount
        _total = total
    End Sub

    Public ReadOnly Property TotalBlobs As Integer
        Get
            Return _total
        End Get
    End Property


    Public ReadOnly Property BlobsScannned As Integer
        Get
            Return _scanCount
        End Get
    End Property
End Class
