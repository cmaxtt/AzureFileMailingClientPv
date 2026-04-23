<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmConfigUploads
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmConfigUploads))
        Me.ToolStrip1 = New System.Windows.Forms.ToolStrip()
        Me.tsBtnOk = New System.Windows.Forms.ToolStripButton()
        Me.tsBtnCancel = New System.Windows.Forms.ToolStripButton()
        Me.dgvUploads = New System.Windows.Forms.DataGridView()
        Me.ctxDGV = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.AddUploadTaskToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripMenuItem1 = New System.Windows.Forms.ToolStripSeparator()
        Me.RemoveTaskToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.clmFolder = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.clmRec = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.clmObjRef = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ToolStrip1.SuspendLayout()
        CType(Me.dgvUploads, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ctxDGV.SuspendLayout()
        Me.SuspendLayout()
        '
        'ToolStrip1
        '
        Me.ToolStrip1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.ToolStrip1.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ToolStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.tsBtnOk, Me.tsBtnCancel})
        Me.ToolStrip1.Location = New System.Drawing.Point(0, 333)
        Me.ToolStrip1.Name = "ToolStrip1"
        Me.ToolStrip1.Size = New System.Drawing.Size(719, 39)
        Me.ToolStrip1.TabIndex = 3
        Me.ToolStrip1.Text = "ToolStrip1"
        '
        'tsBtnOk
        '
        Me.tsBtnOk.Image = CType(resources.GetObject("tsBtnOk.Image"), System.Drawing.Image)
        Me.tsBtnOk.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None
        Me.tsBtnOk.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.tsBtnOk.Name = "tsBtnOk"
        Me.tsBtnOk.Size = New System.Drawing.Size(66, 36)
        Me.tsBtnOk.Text = "Ok"
        '
        'tsBtnCancel
        '
        Me.tsBtnCancel.Image = CType(resources.GetObject("tsBtnCancel.Image"), System.Drawing.Image)
        Me.tsBtnCancel.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None
        Me.tsBtnCancel.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.tsBtnCancel.Name = "tsBtnCancel"
        Me.tsBtnCancel.Size = New System.Drawing.Size(92, 36)
        Me.tsBtnCancel.Text = "Cancel"
        '
        'dgvUploads
        '
        Me.dgvUploads.AllowUserToAddRows = False
        Me.dgvUploads.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvUploads.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvUploads.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.clmFolder, Me.clmRec, Me.clmObjRef})
        Me.dgvUploads.ContextMenuStrip = Me.ctxDGV
        Me.dgvUploads.Location = New System.Drawing.Point(12, 12)
        Me.dgvUploads.Name = "dgvUploads"
        Me.dgvUploads.ReadOnly = True
        Me.dgvUploads.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvUploads.Size = New System.Drawing.Size(695, 318)
        Me.dgvUploads.TabIndex = 4
        '
        'ctxDGV
        '
        Me.ctxDGV.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.AddUploadTaskToolStripMenuItem, Me.ToolStripMenuItem1, Me.RemoveTaskToolStripMenuItem})
        Me.ctxDGV.Name = "ctxDGV"
        Me.ctxDGV.Size = New System.Drawing.Size(165, 54)
        '
        'AddUploadTaskToolStripMenuItem
        '
        Me.AddUploadTaskToolStripMenuItem.Name = "AddUploadTaskToolStripMenuItem"
        Me.AddUploadTaskToolStripMenuItem.Size = New System.Drawing.Size(164, 22)
        Me.AddUploadTaskToolStripMenuItem.Text = "Add Upload Task"
        '
        'ToolStripMenuItem1
        '
        Me.ToolStripMenuItem1.Name = "ToolStripMenuItem1"
        Me.ToolStripMenuItem1.Size = New System.Drawing.Size(161, 6)
        '
        'RemoveTaskToolStripMenuItem
        '
        Me.RemoveTaskToolStripMenuItem.Name = "RemoveTaskToolStripMenuItem"
        Me.RemoveTaskToolStripMenuItem.Size = New System.Drawing.Size(164, 22)
        Me.RemoveTaskToolStripMenuItem.Text = "Remove Task"
        '
        'clmFolder
        '
        Me.clmFolder.HeaderText = "Folder"
        Me.clmFolder.Name = "clmFolder"
        Me.clmFolder.ReadOnly = True
        '
        'clmRec
        '
        Me.clmRec.HeaderText = "Recipients"
        Me.clmRec.Name = "clmRec"
        Me.clmRec.ReadOnly = True
        '
        'clmObjRef
        '
        Me.clmObjRef.HeaderText = "ObjRef"
        Me.clmObjRef.Name = "clmObjRef"
        Me.clmObjRef.ReadOnly = True
        Me.clmObjRef.Visible = False
        '
        'frmConfigUploads
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(719, 372)
        Me.Controls.Add(Me.dgvUploads)
        Me.Controls.Add(Me.ToolStrip1)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(59, Byte), Integer))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.Name = "frmConfigUploads"
        Me.Text = "Upload Configuration"
        Me.ToolStrip1.ResumeLayout(False)
        Me.ToolStrip1.PerformLayout()
        CType(Me.dgvUploads, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ctxDGV.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents ToolStrip1 As System.Windows.Forms.ToolStrip
    Friend WithEvents tsBtnOk As System.Windows.Forms.ToolStripButton
    Friend WithEvents tsBtnCancel As System.Windows.Forms.ToolStripButton
    Friend WithEvents dgvUploads As System.Windows.Forms.DataGridView
    Friend WithEvents ctxDGV As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents AddUploadTaskToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents ToolStripMenuItem1 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents RemoveTaskToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents clmFolder As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmRec As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmObjRef As System.Windows.Forms.DataGridViewTextBoxColumn
End Class
