Imports System.IO

Public Class frmEditMailBox
    Private Sub btnSelect_Click(sender As Object, e As EventArgs) Handles btnSelect.Click

        Dim dlg As New FolderBrowserDialog

        If dlg.ShowDialog = System.Windows.Forms.DialogResult.OK Then
            tboxFolder.Text = dlg.SelectedPath
        End If

    End Sub

    Public ReadOnly Property Folder As String
        Get
            Return tboxFolder.Text
        End Get
    End Property

    Public ReadOnly Property MailBoxName As String
        Get
            Return tboxName.Text
        End Get
    End Property

    Private Sub tsBtnOk_Click(sender As Object, e As EventArgs) Handles tsBtnOk.Click

        If Not Directory.Exists(Me.Folder) Then
            MessageBox.Show("Folder doesn't exist.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)

            Return
        End If

        If String.IsNullOrEmpty(Me.MailBoxName) Then
            MessageBox.Show("File mail box needs a name.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)

            Return
        End If

        Me.DialogResult = System.Windows.Forms.DialogResult.OK
    End Sub

    Private Sub tsBtnCancel_Click(sender As Object, e As EventArgs) Handles tsBtnCancel.Click
        Me.DialogResult = System.Windows.Forms.DialogResult.Cancel
    End Sub
End Class
