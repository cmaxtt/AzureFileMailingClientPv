<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmEditMailBox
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmEditMailBox))
        Me.Label1 = New System.Windows.Forms.Label()
        Me.tboxName = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.btnSelect = New System.Windows.Forms.Button()
        Me.tboxFolder = New System.Windows.Forms.TextBox()
        Me.ToolStrip1 = New System.Windows.Forms.ToolStrip()
        Me.tsBtnOk = New System.Windows.Forms.ToolStripButton()
        Me.tsBtnCancel = New System.Windows.Forms.ToolStripButton()
        Me.ToolStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(12, 9)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(95, 16)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Mailbox Name"
        '
        'tboxName
        '
        Me.tboxName.Location = New System.Drawing.Point(117, 6)
        Me.tboxName.Name = "tboxName"
        Me.tboxName.Size = New System.Drawing.Size(282, 22)
        Me.tboxName.TabIndex = 0
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(12, 37)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(47, 16)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Folder"
        '
        'btnSelect
        '
        Me.btnSelect.Location = New System.Drawing.Point(117, 62)
        Me.btnSelect.Name = "btnSelect"
        Me.btnSelect.Size = New System.Drawing.Size(129, 23)
        Me.btnSelect.TabIndex = 2
        Me.btnSelect.Text = "Select Folder"
        Me.btnSelect.UseVisualStyleBackColor = True
        '
        'tboxFolder
        '
        Me.tboxFolder.Location = New System.Drawing.Point(117, 34)
        Me.tboxFolder.Name = "tboxFolder"
        Me.tboxFolder.Size = New System.Drawing.Size(282, 22)
        Me.tboxFolder.TabIndex = 1
        '
        'ToolStrip1
        '
        Me.ToolStrip1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.ToolStrip1.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ToolStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.tsBtnOk, Me.tsBtnCancel})
        Me.ToolStrip1.Location = New System.Drawing.Point(0, 99)
        Me.ToolStrip1.Name = "ToolStrip1"
        Me.ToolStrip1.Size = New System.Drawing.Size(410, 39)
        Me.ToolStrip1.TabIndex = 5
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
        'frmEditMailBox
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(410, 138)
        Me.Controls.Add(Me.ToolStrip1)
        Me.Controls.Add(Me.btnSelect)
        Me.Controls.Add(Me.tboxFolder)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.tboxName)
        Me.Controls.Add(Me.Label1)
        Me.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.Name = "frmEditMailBox"
        Me.Text = "File Mailbox"
        Me.ToolStrip1.ResumeLayout(False)
        Me.ToolStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents tboxName As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents btnSelect As System.Windows.Forms.Button
    Friend WithEvents tboxFolder As System.Windows.Forms.TextBox
    Friend WithEvents ToolStrip1 As System.Windows.Forms.ToolStrip
    Friend WithEvents tsBtnOk As System.Windows.Forms.ToolStripButton
    Friend WithEvents tsBtnCancel As System.Windows.Forms.ToolStripButton
End Class
