Public Class frmConfigUploads

    Private Sub frmConfigUploads_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadUploadTasks()
    End Sub

    Private Sub AddUploadTaskToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AddUploadTaskToolStripMenuItem.Click
        Dim f As New frmAddUploadTask

        If f.ShowDialog = System.Windows.Forms.DialogResult.OK Then
            Dim i As Integer = dgvUploads.Rows.Add

            SetRowValue(dgvUploads.Rows(i), f.NewTask)
        End If
    End Sub

    Private Sub LoadUploadTasks()
        Dim s As New ClientSettings

        dgvUploads.Rows.Clear()

        For Each t As UploadTask In s.UploadTasks
            Dim i As Integer = dgvUploads.Rows.Add()

            SetRowValue(dgvUploads.Rows(i), t)
        Next

    End Sub

    Private Sub SetRowValue(ByVal row As DataGridViewRow, ByVal task As UploadTask)

        With row
            .Cells(clmFolder.Name).Value = task.Folder
            .Cells(clmRec.Name).Value = String.Join(", ", task.Recipients)
            .Cells(clmObjRef.Name).Value = task
        End With

    End Sub

    Private Sub tsBtnOk_Click(sender As Object, e As EventArgs) Handles tsBtnOk.Click

        Dim s As New ClientSettings

        s.UploadTasks.Clear()

        For Each row As DataGridViewRow In dgvUploads.Rows
            s.UploadTasks.Add(row.Cells(clmObjRef.Name).Value)
        Next

        s.Save()


        Me.DialogResult = System.Windows.Forms.DialogResult.OK

    End Sub

    Private Sub RemoveTaskToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RemoveTaskToolStripMenuItem.Click

        Dim s As New ClientSettings

        For Each row As DataGridViewRow In dgvUploads.SelectedRows.Cast(Of DataGridViewRow)()
            dgvUploads.Rows.Remove(row)
        Next

    End Sub
End Class
