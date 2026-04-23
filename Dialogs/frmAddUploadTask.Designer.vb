<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmAddUploadTask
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmAddUploadTask))
        Me.Label1 = New System.Windows.Forms.Label()
        Me.lboxRecipients = New System.Windows.Forms.ListBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.ToolStrip1 = New System.Windows.Forms.ToolStrip()
        Me.tsBtnOk = New System.Windows.Forms.ToolStripButton()
        Me.tsBtnCancel = New System.Windows.Forms.ToolStripButton()
        Me.btnSelFolder = New System.Windows.Forms.Button()
        Me.btnAddRecipient = New System.Windows.Forms.Button()
        Me.tboxFolder = New System.Windows.Forms.TextBox()
        Me.dlgSelFolder = New System.Windows.Forms.FolderBrowserDialog()
        Me.ctxRecipients = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.RemoveRecipientToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStrip1.SuspendLayout()
        Me.ctxRecipients.SuspendLayout()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(12, 9)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(42, 15)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Folder"
        '
        'lboxRecipients
        '
        Me.lboxRecipients.ContextMenuStrip = Me.ctxRecipients
        Me.lboxRecipients.FormattingEnabled = True
        Me.lboxRecipients.ItemHeight = 15
        Me.lboxRecipients.Location = New System.Drawing.Point(60, 55)
        Me.lboxRecipients.Margin = New System.Windows.Forms.Padding(3, 10, 3, 3)
        Me.lboxRecipients.Name = "lboxRecipients"
        Me.lboxRecipients.Size = New System.Drawing.Size(242, 169)
        Me.lboxRecipients.TabIndex = 2
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(57, 30)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(65, 15)
        Me.Label2.TabIndex = 3
        Me.Label2.Text = "Recipients"
        '
        'ToolStrip1
        '
        Me.ToolStrip1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.ToolStrip1.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ToolStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.tsBtnOk, Me.tsBtnCancel})
        Me.ToolStrip1.Location = New System.Drawing.Point(0, 265)
        Me.ToolStrip1.Name = "ToolStrip1"
        Me.ToolStrip1.Size = New System.Drawing.Size(426, 39)
        Me.ToolStrip1.TabIndex = 4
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
        'btnSelFolder
        '
        Me.btnSelFolder.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSelFolder.Location = New System.Drawing.Point(308, 6)
        Me.btnSelFolder.Name = "btnSelFolder"
        Me.btnSelFolder.Size = New System.Drawing.Size(110, 21)
        Me.btnSelFolder.TabIndex = 5
        Me.btnSelFolder.Text = "Select Folder"
        Me.btnSelFolder.UseVisualStyleBackColor = True
        '
        'btnAddRecipient
        '
        Me.btnAddRecipient.Location = New System.Drawing.Point(60, 230)
        Me.btnAddRecipient.Name = "btnAddRecipient"
        Me.btnAddRecipient.Size = New System.Drawing.Size(121, 28)
        Me.btnAddRecipient.TabIndex = 6
        Me.btnAddRecipient.Text = "Add Recipient"
        Me.btnAddRecipient.UseVisualStyleBackColor = True
        '
        'tboxFolder
        '
        Me.tboxFolder.Location = New System.Drawing.Point(60, 6)
        Me.tboxFolder.Name = "tboxFolder"
        Me.tboxFolder.Size = New System.Drawing.Size(242, 21)
        Me.tboxFolder.TabIndex = 7
        '
        'ctxRecipients
        '
        Me.ctxRecipients.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.RemoveRecipientToolStripMenuItem})
        Me.ctxRecipients.Name = "ctxRecipients"
        Me.ctxRecipients.Size = New System.Drawing.Size(170, 48)
        '
        'RemoveRecipientToolStripMenuItem
        '
        Me.RemoveRecipientToolStripMenuItem.Name = "RemoveRecipientToolStripMenuItem"
        Me.RemoveRecipientToolStripMenuItem.Size = New System.Drawing.Size(169, 22)
        Me.RemoveRecipientToolStripMenuItem.Text = "Remove Recipient"
        '
        'frmAddUploadTask
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(426, 304)
        Me.Controls.Add(Me.tboxFolder)
        Me.Controls.Add(Me.btnAddRecipient)
        Me.Controls.Add(Me.btnSelFolder)
        Me.Controls.Add(Me.ToolStrip1)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.lboxRecipients)
        Me.Controls.Add(Me.Label1)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(59, Byte), Integer))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Name = "frmAddUploadTask"
        Me.Text = "Add Upload Task"
        Me.ToolStrip1.ResumeLayout(False)
        Me.ToolStrip1.PerformLayout()
        Me.ctxRecipients.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents lboxRecipients As System.Windows.Forms.ListBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents ToolStrip1 As System.Windows.Forms.ToolStrip
    Friend WithEvents tsBtnOk As System.Windows.Forms.ToolStripButton
    Friend WithEvents tsBtnCancel As System.Windows.Forms.ToolStripButton
    Friend WithEvents btnSelFolder As System.Windows.Forms.Button
    Friend WithEvents btnAddRecipient As System.Windows.Forms.Button
    Friend WithEvents tboxFolder As System.Windows.Forms.TextBox
    Friend WithEvents dlgSelFolder As System.Windows.Forms.FolderBrowserDialog
    Friend WithEvents ctxRecipients As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents RemoveRecipientToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
End Class
