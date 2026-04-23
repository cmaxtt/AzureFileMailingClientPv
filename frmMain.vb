Imports System.Threading

Public Class frmMain

    Private WithEvents _uploader As Uploader
    Private WithEvents _downloader As Downloader

    Private Enum TransferType
        Upload
        Download
    End Enum

    Private _allowExit As Boolean = False


    'Private _activeUploadEvent As EventRow
    'Private _activeDownloadEvent As EventRow

    Private Async Sub frmMain_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim iconPath As String = System.IO.Path.Combine(Application.StartupPath, "cloud_upload_download_icon.png")
        If System.IO.File.Exists(iconPath) Then
            Dim bmp As New System.Drawing.Bitmap(iconPath)
            Dim newIcon As System.Drawing.Icon = System.Drawing.Icon.FromHandle(bmp.GetHicon())
            NotifyIcon1.Icon = newIcon
            Me.Icon = newIcon
        Else
            NotifyIcon1.Icon = System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath)
            Me.Icon = NotifyIcon1.Icon
        End If

        NotifyIcon1.Text = "Azure File Mailing Client"
        NotifyIcon1.Visible = True

        lvMain.AddEvent("Application started.")

        Await ResetTransferEngines()

        Me.WindowState = FormWindowState.Minimized
        Me.Hide()
    End Sub

    Private Async Function ResetTransferEngines() As Task
        Dim settings As New ClientSettings

        If _uploader IsNot Nothing AndAlso _uploader.IsRunning Then
            lvMain.AddEvent("Attempting to stop upload engine.")

            Await _uploader.StopEverythingAsync

            lvMain.AddEvent("Upload engine stopped.")


        End If

        If _downloader IsNot Nothing AndAlso _downloader.IsRunning Then

            lvMain.AddEvent("Attempting to stop download engine.")

            Await _downloader.StopEverythingAsync

            lvMain.AddEvent("Download engine stopped.")


        End If

        lvMain.AddEvent("Validating connection string...")

        If Await AzureSimple.IsConnectionStringValidAsync(settings.ConnectionString) Then
            lvMain.AddEvent("Connection string is valid.").BackColor = Color.Green

            SetupAndRunUploadEngine(settings)
            SetupAndRunDownloadEngine(settings)
        Else
            Dim msg As String = "Failed to contact cloud." + Environment.NewLine
            msg += "Error : " + AzureSimple.LastException.Message

            lvMain.AddEvent(msg, Color.White, Color.Red)
        End If


    End Function

    Private Sub SetupAndRunUploadEngine(ByVal settings As ClientSettings)
        _uploader = New Uploader

        lvMain.AddEvent("Staring upload engine. Interval = " + _uploader.CheckIntervalSeconds.ToString + " seconds.")

        _uploader.UploadTasks.Clear()
        _uploader.UploadTasks.AddRange(settings.UploadTasks)
        _uploader.ConnectionString = settings.ConnectionString
        _uploader.ContainerName = settings.ContainerName
        _uploader.StartChecking()

        lvMain.AddEvent("Upload engine started. Waiting for file changes in selected folders.")


    End Sub


    Private Sub SetupAndRunDownloadEngine(ByVal settings As ClientSettings)
        _downloader = New Downloader

        lvMain.AddEvent("Staring download engine. Interval = " + _downloader.CheckIntervalSeconds.ToString + " seconds.")

        _downloader.Mailboxes.Clear()
        _downloader.Mailboxes.AddRange(settings.MailBoxes)
        _downloader.ConnectionString = settings.ConnectionString
        _downloader.ContainerName = settings.ContainerName
        _downloader.Start()

        lvMain.AddEvent("Download engine started. Waiting for new downloads.")
    End Sub

    Private Async Sub ClientConfigurationToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ClientConfigurationToolStripMenuItem.Click

        Dim f As New frmClientConfig

        If f.ShowDialog() = System.Windows.Forms.DialogResult.OK Then
            Await ResetTransferEngines()
        End If

    End Sub

    Private Async Sub ConfigureUploadsToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ConfigureUploadsToolStripMenuItem.Click

        Dim f As New frmConfigUploads

        If f.ShowDialog() = System.Windows.Forms.DialogResult.OK Then
            Await ResetTransferEngines()
        End If

    End Sub

    Private Sub _downloader_ScanningBlobs(sender As Object, e As ScanningBlobsEventArgs) Handles _downloader.ScanningBlobs

        Me.Invoke(Sub()

                      tsLblDlCurFile.Text = "Blob " + e.BlobsScannned.ToString + " of " + e.TotalBlobs.ToString + " being checked."
                      tsPbarDl.Minimum = 0
                      tsPbarDl.Maximum = e.TotalBlobs
                      tsPbarDl.Value = e.BlobsScannned
                  End Sub)

    End Sub


    Private Sub _uploader_UploaderStateChanged(sender As Object, e As EngineStateChangedEventArgs) Handles _uploader.UploaderStateChanged
        Me.Invoke(Sub()
                      Select Case e.State

                          Case EngineState.EngineOff
                              tsLblUplState.ForeColor = Color.Black
                              tsLblUplState.Text = "Off"
                          Case EngineState.EngineOn
                              tsLblUplState.ForeColor = Color.Green
                              tsLblUplState.Text = "On"

                              Select Case e.SecondaryState
                                  Case EngineSecondaryState.Scanning
                                      tsLblUplState.Text = "Scanning Files"
                                  Case EngineSecondaryState.TransferringFiles
                                      tsLblUplState.Text = "Uploading"
                              End Select


                      End Select
                  End Sub)

    End Sub

    Private Sub _downloader_DownloaderStateChanged(sender As Object, e As EngineStateChangedEventArgs) Handles _downloader.DownloaderStateChanged
        Me.Invoke(Sub()
                      Select Case e.State

                          Case EngineState.EngineOff
                              tsLblDlState.ForeColor = Color.Black
                              tsLblDlState.Text = "Off"
                          Case EngineState.EngineOn
                              tsLblDlState.ForeColor = Color.Green
                              tsLblDlState.Text = "On"

                              Select Case e.SecondaryState
                                  Case EngineSecondaryState.Scanning
                                      tsLblDlState.Text = "Scanning Blobs"
                                  Case EngineSecondaryState.TransferringFiles
                                      tsLblDlState.Text = "Downloading"
                              End Select
                      End Select
                  End Sub)

    End Sub

    Private Sub _uploader_FilesFound(sender As Object, e As FilesFoundEventArgs) Handles _uploader.FilesFound
        Me.Invoke(Sub()
                      lvMain.AddEvent(e.FileCount.ToString + " files have been changed locally. Preparing to upload.")
                  End Sub)
    End Sub



    Private Sub _downloader_FilesFound(sender As Object, e As FilesFoundEventArgs) Handles _downloader.FilesFound

        Me.Invoke(Sub()
                      lvMain.AddEvent(e.FileCount.ToString + " files new files have been found on cloud. Preparing to download.")


                  End Sub)
    End Sub


    Private Sub _uploader_TransferComplete(sender As Object, e As TransferCompleteEventArgs) Handles _uploader.TransferComplete
        Me.Invoke(Sub()


                      Dim ev = lvMain.AddEvent("Uploads completed. " + e.FilesTransferred.ToString + " of " + e.TotalFiles.ToString + " uploaded.")
                      ev.BackColor = Color.Green

                  End Sub)
    End Sub


    Private Sub _downloader_TransferComplete(sender As Object, e As TransferCompleteEventArgs) Handles _downloader.TransferComplete
        Me.Invoke(Sub()

                      Dim ev = lvMain.AddEvent("Downloads completed. " + e.FilesTransferred.ToString + " of " + e.TotalFiles.ToString + " downloaded.")
                      ev.BackColor = Color.Green
                  End Sub)

    End Sub


    Private Sub _uploader_TransferProgress(sender As Object, e As TransferProgressEventArgs) Handles _uploader.TransferProgress
        Me.Invoke(Sub()

                      tsPbarUpl.Maximum = 100
                      tsPbarUpl.Value = CalculateTotalProgress2(e)
                      tsLblUplCurFile.Text = e.FileTransferProgress.FileName

                  End Sub)

    End Sub

    Private Sub _downloader_TransferProgress(sender As Object, e As TransferProgressEventArgs) Handles _downloader.TransferProgress

        Me.Invoke(Sub()
                      tsPbarDl.Maximum = 100
                      tsPbarDl.Value = CalculateTotalProgress2(e)
                      tsLblDlCurFile.Text = e.FileTransferProgress.FileName

                  End Sub)

    End Sub

    Private Function CalculateTotalProgress(ByVal e As TransferProgressEventArgs) As Integer

        Dim total As Long = e.TotalProgress.TotalBytes + e.TotalProgress.TotalFiles
        Dim prog As Long = e.TotalProgress.BytesTransferred + e.TotalProgress.FilesTransferred

        Return CInt((prog / total) * 100)
    End Function


    Private Function CalculateTotalProgress2(ByVal e As TransferProgressEventArgs) As Integer

        Dim progBlockSize As Double = 100 / e.TotalProgress.TotalFiles

        Dim blockProg As Double

        If e.FileTransferProgress.FileSize = 0 Then
            blockProg = 0
        Else
            blockProg = (e.FileTransferProgress.BytesTransferred / e.FileTransferProgress.FileSize) * progBlockSize
        End If

        Dim i As Integer = CInt((progBlockSize * e.TotalProgress.FilesTransferred) + blockProg)

        Return If(i > 100, 100I, i)
    End Function




    'Private Function GetProgressText(ByVal prog As TransferProgressEventArgs, ByVal transType As TransferType) As String
    '    Dim prefix As String = ""

    '    If transType = TransferType.Upload Then
    '        prefix = "Uploading file"
    '    End If

    '    If transType = TransferType.Download Then
    '        prefix = "Dowloading file"
    '    End If

    '    Dim msg As String = prefix + " '" + prog.FileName + "'["
    '    Dim percentOfFile As Integer
    '    Dim percentOfWholeUpload As Integer = CInt((prog.FilesSent / prog.FileCount) * 100)

    '    If prog.MaxBytes = 0 Then
    '        percentOfFile = 100
    '    Else
    '        percentOfFile = CInt((prog.BytesTransferred / prog.MaxBytes) * 100)
    '    End If

    '    msg += percentOfFile.ToString + " %] "
    '    msg += "Entire Batch Progress -  " + percentOfWholeUpload.ToString + " %"


    '    Return msg

    'End Function

    Private Sub MenuStrip1_ItemClicked(sender As Object, e As ToolStripItemClickedEventArgs) Handles MenuStrip1.ItemClicked

    End Sub

    Private Sub lvMain_Load(sender As Object, e As EventArgs) Handles lvMain.Load

    End Sub

    Private Sub frmMain_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        If Not _allowExit Then
            If e.CloseReason = CloseReason.UserClosing Then
                e.Cancel = True
                Me.WindowState = FormWindowState.Minimized
            End If
        End If
    End Sub

    Private Sub ExitToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExitToolStripMenuItem.Click
        _allowExit = True
        Me.Close()
    End Sub

    Private Sub frmMain_Resize(sender As Object, e As EventArgs) Handles MyBase.Resize
        If Me.WindowState = FormWindowState.Minimized Then
            Me.Hide()
        End If
    End Sub

    Private Sub NotifyIcon1_MouseDoubleClick(sender As Object, e As MouseEventArgs) Handles NotifyIcon1.MouseDoubleClick
        Me.Show()
        Me.WindowState = FormWindowState.Normal
        Me.Activate()
    End Sub
End Class
