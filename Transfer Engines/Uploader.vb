Imports System.IO
Imports System.Threading
Imports System.IO.Compression
Imports Microsoft.WindowsAzure.Storage.Blob

Public Class Uploader

    Private _uploadTasks As New UploadTaskCollection

    Private _cancellationTokenSource As CancellationTokenSource
    Private _runningTask As Task

    Private _curProgress As New UploadProgressInfo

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

    Public Event UploaderStateChanged As EventHandler(Of EngineStateChangedEventArgs)
    Protected Overridable Sub OnUploaderStateChanged(ByVal e As EngineStateChangedEventArgs)
        RaiseEvent UploaderStateChanged(Me, e)
    End Sub

    Public Sub New()
        Me.CheckIntervalSeconds = 5
    End Sub

    Public Property ContainerName As String
    Public Property ConnectionString As String
    'Public Property ThisClientName As String
    Public ReadOnly Property UploadTasks As UploadTaskCollection
        Get
            Return _uploadTasks
        End Get
    End Property

    Public Property CheckIntervalSeconds As Integer

    Public ReadOnly Property IsRunning As Boolean
        Get
            Return _runningTask IsNot Nothing AndAlso Not _runningTask.IsCompleted
        End Get
    End Property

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

    Public Sub StartChecking()
        StopEverything()

        _cancellationTokenSource = New CancellationTokenSource()

        Dim token As CancellationToken = _cancellationTokenSource.Token
        _runningTask = Task.Run(Function() CheckLoop(token), token)
    End Sub

    Private Async Function CheckLoop(ByVal token As CancellationToken) As Task
        OnUploaderStateChanged(New EngineStateChangedEventArgs(EngineState.EngineOn))

        'We subtract from the present time so the first iteration of the loop will
        'perform the check
        Dim t As Date = Date.Now.AddSeconds(-(Me.CheckIntervalSeconds + 1))

        Do Until token.IsCancellationRequested
            If (Date.Now - t).TotalSeconds >= Me.CheckIntervalSeconds Then

                Try
                    OnUploaderStateChanged(New EngineStateChangedEventArgs(EngineState.EngineOn, EngineSecondaryState.Scanning))
                    Dim changedFiles As FileUploadInfo() = InitFilesForUpload()

                    If changedFiles.Length > 0 AndAlso Not token.IsCancellationRequested Then
                        ' Wait 10 seconds before starting the upload to ensure the files have finished saving completely
                        Await Task.Delay(10000, token)

                        If Not token.IsCancellationRequested Then
                            OnFilesFound(New FilesFoundEventArgs(changedFiles.Length))

                            OnUploaderStateChanged(New EngineStateChangedEventArgs(EngineState.EngineOn, EngineSecondaryState.TransferringFiles))
                            Await UploadFilesAsync(changedFiles, token)
                        End If
                    End If

                    t = Date.Now
                Catch ex As Exception
                    ' Log the error and continue, prevent app crash
                    System.Diagnostics.Debug.WriteLine("Error in Uploader CheckLoop: " & ex.Message)
                    t = Date.Now ' Reset timer even on error to prevent immediate tight loops
                End Try
            End If

            OnUploaderStateChanged(New EngineStateChangedEventArgs(EngineState.EngineOn, EngineSecondaryState.Idle))
            Try
                Await Task.Delay(50, token)
            Catch ex As TaskCanceledException
                Exit Do
            End Try
        Loop

        OnUploaderStateChanged(New EngineStateChangedEventArgs(EngineState.EngineOff))
    End Function

    Private Async Function UploadFilesAsync(ByVal files As IList(Of FileUploadInfo), ByVal token As CancellationToken) As Task

        Dim container As CloudBlobContainer = AzureSimple.GetContainer(Me.ConnectionString, Me.ContainerName)

        Dim buffer As Byte()

        Dim uploadSize As Long = files.Sum(Function(f) f.Info.Length)

        _curProgress = New UploadProgressInfo

        _curProgress.TotalUploadSize = uploadSize
        _curProgress.TotalFiles = files.Count
        _curProgress.TotalBytesTransferred = 0
        _curProgress.FilesTransferred = 0

        Await container.CreateIfNotExistsAsync(token)

        For Each file As FileUploadInfo In files

            _curProgress.FileName = file.Info.Name
            _curProgress.CurrentFileSize = file.Info.Length
            _curProgress.FileBytesTransferred = 0

            Dim blobName As String = MakeUnique(file.Info.Name)
            Dim blob As CloudBlockBlob = container.GetBlockBlobReference(blobName)
            Dim completed As Boolean
            Dim blobWriter As AzureBlockBlobWriter

            blob.Metadata.Add("MAILINFO", file.Metadata.ToBase64)

            Using fs As New FileStream(file.Info.FullName, FileMode.Open, FileAccess.Read, FileShare.Read)
                Using br As BinaryReader = New BinaryReader(fs)
                    blobWriter = New AzureBlockBlobWriter(blob)

                    blobWriter.BlockSize = AppConstants.UPLOAD_BUFFER_SIZE

                    Do Until fs.Position = fs.Length OrElse token.IsCancellationRequested
                        buffer = br.ReadBytes(AppConstants.UPLOAD_BUFFER_SIZE)

                        blobWriter.WriteBytes(buffer)

                        _curProgress.FileBytesTransferred += buffer.Length
                        _curProgress.TotalBytesTransferred += buffer.Length

                        RaiseProgress()
                    Loop

                    completed = fs.Position = fs.Length
                End Using
            End Using

            If completed Then
                blobWriter.Commit()

                'This is a round about way of changing the ETag property
                'of the container. Operations on blobs within a container do not
                'affect the ETag property. We must make some kind of change
                'to the container itself, not it's contents.
                'Note: The ETag property of Azure resources like containers and blobs
                'can be used as a way of knowing when something
                'has changed. It changes every time an update is made to the resource.
                ContainerUpdated(container)

                file.Info.Attributes = file.Info.Attributes Xor FileAttributes.Archive

                Try
                    ArchiveFile(file.Info)
                Catch ex As Exception
                    ' Log or ignore archiving error
                End Try

                _curProgress.FilesTransferred += 1

            End If

            If token.IsCancellationRequested Then Exit For
        Next


        If Not token.IsCancellationRequested Then
            RaiseProgress()
            OnTransferComplete(New TransferCompleteEventArgs(_curProgress.TotalFiles, _curProgress.FilesTransferred))
        End If
    End Function

    Private Sub ArchiveFile(ByVal fileInfo As FileInfo)
        Dim arcbakDir As String = Path.Combine(Application.StartupPath, "ARCBAK")
        If Not Directory.Exists(arcbakDir) Then
            Directory.CreateDirectory(arcbakDir)
        End If

        Dim timestamp As String = Date.Now.ToString("yyyyMMdd_HHmmss")
        Dim baseName As String = Path.GetFileNameWithoutExtension(fileInfo.Name)

        Dim newFileName As String = String.Format("{0}_{1}.txt", baseName, timestamp)
        Dim newFilePath As String = Path.Combine(arcbakDir, newFileName)

        fileInfo.CopyTo(newFilePath, True)
        fileInfo.Delete()
    End Sub

    Private Sub RaiseProgress()
        OnTransferProgress(New TransferProgressEventArgs(New FileProgress(_curProgress.CurrentFileSize, _curProgress.FileBytesTransferred, _curProgress.FileName), New TotalProgress(_curProgress.TotalUploadSize, _curProgress.TotalBytesTransferred, _curProgress.TotalFiles, _curProgress.FilesTransferred)))
    End Sub

    Private Function MakeUnique(ByVal s As String)
        Return s + "[" + Guid.NewGuid.ToString + "]"
    End Function

    Private Function InitFilesForUpload() As FileUploadInfo()
        Dim ret As New List(Of FileUploadInfo)

        For Each t As UploadTask In Me.UploadTasks

            'Get changed files
            Dim files As FileInfo() = Directory.GetFiles(t.Folder, "*.*").
                Select(Function(s) New FileInfo(s)).
                Where(Function(fn) Path.GetExtension(fn.Name).ToLower <> ".$$mail").
                Where(Function(fn) CanReadFile(fn.FullName)).
                Where(Function(fn) fn.Attributes And FileAttributes.Archive).ToArray()


            For Each f As FileInfo In files

                If t.Recipients.Count > 0 Then
                    UpdateUploadList(ret, f, t.Recipients)
                Else
                    Dim recipients As String() = ResolveRecipientsFromFile(f)

                    If recipients.Length > 0 Then
                        UpdateUploadList(ret, f, recipients)
                    End If
                End If
            Next
        Next

        Return ret.ToArray
    End Function


    Private Sub UpdateUploadList(ByVal list As List(Of FileUploadInfo), ByVal file As FileInfo, ByVal recipients As IList(Of String))

        If recipients.Count > 0 Then

            'There can be multiple upload tasks targeting the same folder so
            'we check for duplicate file names in the list
            Dim duplicateEntry As FileUploadInfo = list.FirstOrDefault(Function(nfo) nfo.Info.FullName = file.FullName)

            If duplicateEntry Is Nothing Then
                Dim md As New MailInfoMetadata

                'Prepare metadata for Blob storage
                md.TargetMailBoxes.AddRange(recipients)
                md.FileName = file.Name

                list.Add(New FileUploadInfo(file, md))
            Else
                For Each recipient In recipients

                    'For files that have been already added due to a previous upload 
                    'task targeting the same folder,
                    'we use that entry to add any new recipients from the current upload task.
                    'This point of this is to prevent the uploader from uploading the same file
                    'more than once.
                    If duplicateEntry.Metadata.TargetMailBoxes.FirstOrDefault(Function(re) re.Equals(recipient, StringComparison.CurrentCultureIgnoreCase)) Is Nothing Then
                        duplicateEntry.Metadata.TargetMailBoxes.Add(recipient)
                    End If
                Next
            End If
        End If
    End Sub
    Private Function ResolveRecipientsFromFile(ByVal file As FileInfo) As String()

        Dim mailFile As FileInfo = New FileInfo(file.FullName + ".$$mail")

        If mailFile.Exists AndAlso CanReadFile(mailFile.FullName) Then
            Return IO.File.ReadAllLines(mailFile.FullName).Where(Function(s) Not String.IsNullOrEmpty(s.Trim)).ToArray
        End If

        Return New String() {}
    End Function
    Private Function CanReadFile(ByVal fileName As String) As Boolean
        Try
            'Try to open the file with no sharing. 
            Using fs As New FileStream(fileName, FileMode.Open, FileAccess.Read, FileShare.None)

            End Using

        Catch ex As IOException
            Return False

        End Try
        Return True
    End Function

    Private Sub UpdateContainerVersionKey(ByVal c As CloudBlobContainer)
        Dim writeVersion As Long = 0
        Dim key As String = "VERSIONKEY"

        c.FetchAttributes()

        If c.Metadata.ContainsKey(key) Then
            writeVersion = CInt(c.Metadata.Item(key))
        Else
            c.Metadata.Add(key, "")
        End If

        writeVersion += 1

        c.Metadata.Item(key) = writeVersion.ToString

        c.SetMetadata()
    End Sub

    Private Sub ContainerUpdated(ByVal c As CloudBlobContainer)

        'This effectively changes the ETag and Last Modified properties of
        'a container. It is a way to signal to all interesting parties that
        'this container has been changed. We need to do this as a way of signalling
        'that the contents of a container has changed, since changing the contents
        'dont actually affect the container's ETag and Last Modified properties.
        c.FetchAttributes()
        c.SetMetadata()

    End Sub


    Private Class UploadProgressInfo
        Public Property TotalUploadSize As Long
        Public Property TotalBytesTransferred As Long

        Public Property TotalFiles As Integer

        Public Property FilesTransferred As Integer

        Public Property FileName As String
        Public Property CurrentFileSize As Long
        Public Property FileBytesTransferred As Long

    End Class

    Private Class FileUploadInfo
        Public Sub New(ByVal fileInfo As FileInfo, ByVal metaData As MailInfoMetadata)
            Me.Info = fileInfo
            Me.Metadata = metaData
        End Sub
        Public Property Info As FileInfo
        Public Property Metadata As MailInfoMetadata

    End Class
End Class
