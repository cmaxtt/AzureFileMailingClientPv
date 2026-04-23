Imports Microsoft.WindowsAzure.Storage

Public Class frmClientConfig

    Private Sub frmClientConfig_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim settings = New ClientSettings

        tboxContainerName.Text = settings.ContainerName
        tboxConnectionString.Text = settings.ConnectionString

        For Each mb As FileMailBox In settings.MailBoxes
            AddMailBoxRow(mb.MailBoxName, mb.Folder)
        Next
    End Sub

    Private Sub tsBtnOk_Click(sender As Object, e As EventArgs) Handles tsBtnOk.Click

        Dim settings As New ClientSettings

        settings.MailBoxes.Clear()

        Try
            NameValidator.ValidateContainerName(tboxContainerName.Text)
        Catch ex As Exception
            Dim msg As String = "Error : " + ex.Message

            MessageBox.Show(msg, "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End Try

        For Each row As DataGridViewRow In dgvMailBoxes.Rows
            Dim mb As New FileMailBox(row.Cells(clmMailBox.Name).Value, row.Cells(clmFolder.Name).Value)

            settings.MailBoxes.Add(mb)
        Next

        settings.ContainerName = tboxContainerName.Text
        settings.ConnectionString = tboxConnectionString.Text

        settings.Save()

        Me.DialogResult = System.Windows.Forms.DialogResult.OK
    End Sub

    Private Sub tsBtnCancel_Click(sender As Object, e As EventArgs) Handles tsBtnCancel.Click
        Me.DialogResult = System.Windows.Forms.DialogResult.Cancel
    End Sub

    Private Sub btnDefault_Click(sender As Object, e As EventArgs) Handles btnDefault.Click
        Dim cs As String = "DefaultEndpointsProtocol=https;AccountName=parkview1;AccountKey={{AZURE_STORAGE_KEY}};EndpointSuffix=core.windows.net"

        tboxConnectionString.Text = cs
    End Sub

    Private Async Sub btnValidateConnStr_Click(sender As Object, e As EventArgs) Handles btnValidateConnStr.Click
        btnValidateConnStr.Enabled = False

        lblValidating.Visible = True

        If Await AzureSimple.IsConnectionStringValidAsync(tboxConnectionString.Text) Then
            MessageBox.Show("Connection string is valid.", "Ok", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Else
            Dim msg As String = "Failed to connect to Azure Storage." + Environment.NewLine


            msg += "Error:" + AzureSimple.LastException.Message

            MessageBox.Show(msg, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If

        lblValidating.Visible = False
        btnValidateConnStr.Enabled = True

    End Sub

    Private Sub AddMailBoxDlg()

        Using dlg As New frmEditMailBox

            If dlg.ShowDialog = System.Windows.Forms.DialogResult.OK Then
                AddMailBoxRow(dlg.MailBoxName, dlg.Folder)
            End If
        End Using

    End Sub
    Private Sub tsBtnAddMailBox_Click(sender As Object, e As EventArgs) Handles tsBtnAddMailBox.Click
        AddMailBoxDlg()
    End Sub

    Private Sub AddMailBoxRow(ByVal name As String, ByVal folder As String)
        With dgvMailBoxes.Rows.Item(dgvMailBoxes.Rows.Add())
            .Cells(clmFolder.Name).Value = folder
            .Cells(clmMailBox.Name).Value = name
        End With


    End Sub

    Private Sub AddToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AddToolStripMenuItem.Click
        AddMailBoxDlg()
    End Sub

    Private Sub RemoveToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RemoveToolStripMenuItem.Click

        If dgvMailBoxes.SelectedRows.Count > 0 Then
            For Each r As DataGridViewRow In dgvMailBoxes.Rows
                If r.Selected Then
                    dgvMailBoxes.Rows.Remove(r)
                End If
            Next
        End If

    End Sub
End Class
