Imports Microsoft.WindowsAzure.Storage.Blob
Imports System.Threading
Imports Microsoft.WindowsAzure.Storage

Public Class TestForm

    Private _downloader As New Downloader
    Private _connStr As String = "DefaultEndpointsProtocol=https;AccountName=parkview1;AccountKey={{AZURE_STORAGE_KEY}};EndpointSuffix=core.windows.net"
    Private _cont As String = "mytestcontainer"
    Private Sub TestForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Dim c As CloudBlobContainer = AzureSimple.GetContainer(_connStr, "cmax")

        Dim blobs = c.ListBlobs(Nothing, True, BlobListingDetails.None).ToArray



    End Sub

    Private Sub TestDeleteLock()

        Dim blob As CloudBlockBlob = AzureSimple.GetBlockBlob(_connStr, _cont, "acx")

        blob.OpenWrite.Close()

        Task.Run(Sub()
                     Dim lock As IBlobLock = AzureSimple.SyncLockBlob(blob)

                     Thread.Sleep(3000)

                     blob.Delete(DeleteSnapshotsOption.None, New AccessCondition With {.LeaseId = lock.LeaseID})

                 End Sub)

        Task.Run(Sub()

                     Dim lock As IBlobLock = AzureSimple.SyncLockBlob(blob)


                     Stop

                 End Sub)

    End Sub

    Private Sub TestLock()

        Dim objName As String = "Dellock"

        Task.Run(Sub()


                     Dim lock As ICloudLock = AzureSimple.SyncLockOnObject(_connStr, _cont, objName)

                     Debug.WriteLine("Task 1 entered.")

                     Thread.Sleep(3000)

                     lock.ReleaseLock()

                     Debug.WriteLine("Task 1 exited.")

                 End Sub)


        Task.Run(Sub()

                     Dim lock As ICloudLock = AzureSimple.SyncLockOnObject(_connStr, _cont, objName)

                     Debug.WriteLine("Task 2 entered.")

                     Thread.Sleep(3000)

                     lock.ReleaseLock()

                     Debug.WriteLine("Task 2 exited.")

                 End Sub)



        Task.Run(Sub()

                     Dim lock As ICloudLock = AzureSimple.SyncLockOnObject(_connStr, _cont, objName)

                     Debug.WriteLine("Task 3 entered.")

                     Thread.Sleep(3000)

                     lock.ReleaseLock()

                     Debug.WriteLine("Task 3 exited.")

                 End Sub)



        Task.Run(Sub()

                     Dim lock As ICloudLock = AzureSimple.SyncLockOnObject(_connStr, _cont, objName)

                     Debug.WriteLine("Task 4 entered.")

                     Thread.Sleep(3000)

                     lock.ReleaseLock()

                     Debug.WriteLine("Task 4 exited.")

                 End Sub)


    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        Dim b As Byte() = New Byte(10000000) {}

    End Sub
End Class
