Public Class frmAddUploadTask

    Private _settings As New ClientSettings

    Private _newTask As UploadTask

    Public ReadOnly Property NewTask As UploadTask
        Get
            Return _newTask
        End Get
    End Property

    Private Sub btnSelFolder_Click(sender As Object, e As EventArgs) Handles btnSelFolder.Click

        If dlgSelFolder.ShowDialog = System.Windows.Forms.DialogResult.OK Then
            tboxFolder.Text = dlgSelFolder.SelectedPath
        End If

    End Sub

    Private Sub btnAddRecipient_Click(sender As Object, e As EventArgs) Handles btnAddRecipient.Click

        Dim s As String = InputBox("Recipient Name", "Enter Recipient")

        If Not String.IsNullOrEmpty(s) AndAlso Not String.IsNullOrWhiteSpace(s) Then
            lboxRecipients.Items.Add(s)

        Else
            MessageBox.Show("Invalid client name.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
        End If


    End Sub

    Private Sub tsBtnOk_Click(sender As Object, e As EventArgs) Handles tsBtnOk.Click
        Dim task As New UploadTask

        task.Folder = tboxFolder.Text

        For Each r As String In lboxRecipients.Items
            task.Recipients.Add(r)
        Next

        _newTask = task

        Me.DialogResult = System.Windows.Forms.DialogResult.OK
    End Sub

    Private Sub frmAddUploadTask_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub tsBtnCancel_Click(sender As Object, e As EventArgs) Handles tsBtnCancel.Click
        Me.DialogResult = System.Windows.Forms.DialogResult.Cancel
    End Sub

    Private Sub RemoveRecipientToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RemoveRecipientToolStripMenuItem.Click

        If lboxRecipients.SelectedItem IsNot Nothing Then
            lboxRecipients.Items.RemoveAt(lboxRecipients.SelectedIndex)
        End If

    End Sub
End Class
