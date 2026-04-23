Imports Microsoft.WindowsAzure
Imports Microsoft.WindowsAzure.Storage
Imports Microsoft.WindowsAzure.Storage.Blob
Imports System.IO
Imports System.Collections.ObjectModel
Imports System.Threading
Imports System.Net


Public Interface ICloudLock
    Inherits IDisposable
    Sub ReleaseLock()
End Interface

Public Interface IBlobLock
    Inherits ICloudLock
    ReadOnly Property LeaseID As String
    ReadOnly Property BlobExists As Boolean
End Interface


Public Class AzureSimple

    Private Shared _lastException As Exception

    Public Shared ReadOnly Property LastException As Exception
        Get
            Return _lastException
        End Get
    End Property

    Public Shared Function IsValidInfo(ByVal containerName As String, ByVal connectionString As String) As Boolean
        Dim storageAcc As CloudStorageAccount = CloudStorageAccount.Parse(connectionString)
        Dim blobClient As CloudBlobClient = storageAcc.CreateCloudBlobClient
        Dim container As CloudBlobContainer = blobClient.GetContainerReference(containerName)

        Dim blobs As IEnumerable(Of IListBlobItem) = container.ListBlobs()

        Dim enumerator = blobs.GetEnumerator

        Try
            enumerator.MoveNext()
            'Catch ex As StorageException When ex.InnerException IsNot Nothing AndAlso (TypeOf ex.InnerException Is WebException AndAlso DirectCast(ex.InnerException, WebException).Status = WebExceptionStatus.NameResolutionFailure)
        Catch ex As Exception
            _lastException = ex

            Return False
        End Try

        Return True
    End Function

    Public Shared Async Function IsConnectionStringValidAsync(ByVal cs As String) As Task(Of Boolean)

        Dim result As Boolean

        Await Task.Run(Sub()
                           result = IsConnectionStringValid(cs)
                       End Sub)

        Return result
    End Function

    Public Shared Function IsConnectionStringValid(ByVal cs As String) As Boolean
        Try

            Dim storageAcc As CloudStorageAccount = CloudStorageAccount.Parse(cs)
            Dim blobClient As CloudBlobClient = storageAcc.CreateCloudBlobClient

            Dim containers As IEnumerable(Of CloudBlobContainer) = blobClient.ListContainers

            Dim enumerator = containers.GetEnumerator()


            enumerator.MoveNext()
            'Catch ex As StorageException When ex.InnerException IsNot Nothing AndAlso (TypeOf ex.InnerException Is WebException AndAlso DirectCast(ex.InnerException, WebException).Status = WebExceptionStatus.NameResolutionFailure)
        Catch ex As Exception
            _lastException = ex

            Return False
        End Try

        Return True
    End Function

    Public Shared Function GetBlockBlob(ByVal connectionString As String, ByVal containerName As String, ByVal blobName As String) As CloudBlockBlob
        Dim storageAcc As CloudStorageAccount = CloudStorageAccount.Parse(connectionString)
        Dim blobClient As CloudBlobClient = storageAcc.CreateCloudBlobClient
        Dim container As CloudBlobContainer = blobClient.GetContainerReference(containerName)

        Return container.GetBlockBlobReference(blobName)
    End Function

    Public Shared Function GetContainer(ByVal connectionString As String, ByVal containerName As String) As CloudBlobContainer
        Dim storageAcc As CloudStorageAccount = CloudStorageAccount.Parse(connectionString)
        Dim blobClient As CloudBlobClient = storageAcc.CreateCloudBlobClient

        Return blobClient.GetContainerReference(containerName)
    End Function

    Public Shared Sub WaitForLeaseEnd(ByVal blob As CloudBlob)
        blob.FetchAttributes()

        Do Until blob.Properties.LeaseState <> LeaseState.Leased
            blob.FetchAttributes()
            Threading.Thread.Sleep(300)
        Loop
    End Sub
    Public Shared Function SyncLockOnObject(ByVal connectionString As String, ByVal containerName As String, ByVal objectName As String) As ICloudLock

        Dim blobName As String = "$$LOCKOBJECT" + objectName.ToUpper + "$$"

        Dim lockObjectBlob As CloudBlockBlob = AzureSimple.GetBlockBlob(connectionString, containerName, blobName)

        If Not lockObjectBlob.Exists Then
            Try
                lockObjectBlob.OpenWrite.Close()

                '412 - There is currently a lease on the blob and no lease ID was specified in the request.
            Catch ex As StorageException When ex.RequestInformation.HttpStatusCode = 412

            End Try

        End If

        Return AzureSimple.SyncLockBlob(lockObjectBlob)
    End Function
    Public Shared Function SyncLockBlob(ByVal b As CloudBlob) As IBlobLock

        Do
            Try
                Return New BlobLock(b)

                'Most likely this blob has already been leased
            Catch ex As StorageException When ex.RequestInformation.HttpStatusCode = 409

                Try
                    WaitForLeaseEnd(b)


                Catch ex2 As StorageException When ex2.RequestInformation.HttpStatusCode = 404


                    'Whoever held the lease deleted the blob while they leased it
                    Return New DeletedBlobLock
                End Try

            Catch ex As StorageException When ex.RequestInformation.HttpStatusCode = 404

                Return New DeletedBlobLock

            End Try
        Loop

    End Function

    Private Class DeletedBlobLock
        Implements IBlobLock

        Public ReadOnly Property BlobExists As Boolean Implements IBlobLock.BlobExists
            Get
                Return False
            End Get
        End Property

        Public ReadOnly Property LeaseID As String Implements IBlobLock.LeaseID
            Get
                Return "-"
            End Get
        End Property

        Public Sub ReleaseLock() Implements ICloudLock.ReleaseLock

        End Sub

#Region "IDisposable Support"
        Private disposedValue As Boolean ' To detect redundant calls

        ' IDisposable
        Protected Overridable Sub Dispose(disposing As Boolean)
            If Not Me.disposedValue Then
                If disposing Then
                    ' TODO: dispose managed state (managed objects).
                End If

                ' TODO: free unmanaged resources (unmanaged objects) and override Finalize() below.
                ' TODO: set large fields to null.
            End If
            Me.disposedValue = True
        End Sub

        ' TODO: override Finalize() only if Dispose(ByVal disposing As Boolean) above has code to free unmanaged resources.
        'Protected Overrides Sub Finalize()
        '    ' Do not change this code.  Put cleanup code in Dispose(ByVal disposing As Boolean) above.
        '    Dispose(False)
        '    MyBase.Finalize()
        'End Sub

        ' This code added by Visual Basic to correctly implement the disposable pattern.
        Public Sub Dispose() Implements IDisposable.Dispose
            ' Do not change this code.  Put cleanup code in Dispose(disposing As Boolean) above.
            Dispose(True)
            GC.SuppressFinalize(Me)
        End Sub
#End Region

    End Class

    Private Class BlobLock
        Implements IBlobLock, IDisposable

        Private _blob As CloudBlob
        Private _lease As String
        Private _lock As LockMaintainer

        Public Sub New(ByVal blob As CloudBlob)

            _blob = blob

            _lease = blob.AcquireLease(TimeSpan.FromSeconds(30), Nothing)

            _lock = New LockMaintainer(_blob, 30, _lease)
        End Sub
        Public ReadOnly Property LeaseID As String Implements IBlobLock.LeaseID
            Get
                Return _lease
            End Get
        End Property

        Public ReadOnly Property BlobExists As Boolean Implements IBlobLock.BlobExists
            Get
                Return True
            End Get
        End Property
        Public Sub ReleaseLock() Implements IBlobLock.ReleaseLock
            If _lock IsNot Nothing Then
                _lock.ReleaseLock()
            End If

        End Sub

#Region "IDisposable Support"
        Private disposedValue As Boolean ' To detect redundant calls

        ' IDisposable
        Protected Overridable Sub Dispose(disposing As Boolean)
            If Not Me.disposedValue Then
                If disposing Then
                    ' TODO: dispose managed state (managed objects).
                End If

                Me.ReleaseLock()

                ' TODO: free unmanaged resources (unmanaged objects) and override Finalize() below.
                ' TODO: set large fields to null.
            End If
            Me.disposedValue = True
        End Sub

        ' TODO: override Finalize() only if Dispose(ByVal disposing As Boolean) above has code to free unmanaged resources.
        Protected Overrides Sub Finalize()
            ' Do not change this code.  Put cleanup code in Dispose(ByVal disposing As Boolean) above.
            Dispose(False)
            MyBase.Finalize()
        End Sub

        ' This code added by Visual Basic to correctly implement the disposable pattern.
        Public Sub Dispose() Implements IDisposable.Dispose
            ' Do not change this code.  Put cleanup code in Dispose(disposing As Boolean) above.
            Dispose(True)
            GC.SuppressFinalize(Me)
        End Sub
#End Region

        Private Class LockMaintainer
            Private _stop As Boolean
            Private _blob As CloudBlob
            Private _t As Thread
            Public Sub New(ByVal blob As CloudBlob, leaseLengthSeconds As Integer, ByVal leaseID As String)

                _stop = False

                _blob = blob

                _t = ThreadHelper.RunOnBackgroundThread(Sub()
                                                            LockLoop(leaseID, leaseLengthSeconds)
                                                        End Sub)
            End Sub

            Public Sub ReleaseLock()
                _stop = True
                If _t IsNot Nothing Then
                    If _t.IsAlive Then _t.Join()
                End If
            End Sub

            Private Sub LockLoop(ByVal leaseID As String, ByVal leaseLen As Integer)
                Dim acc As New AccessCondition

                acc.LeaseId = leaseID

                Dim t As Date = Date.Now
                Try

                    Do Until _stop
                        Threading.Thread.Sleep(20)

                        If (Date.Now - t).TotalSeconds >= CInt(leaseLen * 0.8) Then
                            _blob.RenewLease(acc)
                            t = Date.Now
                        End If

                    Loop

                    _blob.ReleaseLease(acc)

                    'End gracefully if the blob was deleted while leased
                Catch ex As StorageException When ex.RequestInformation.HttpStatusCode = 404

                End Try

            End Sub
        End Class


    End Class



End Class


