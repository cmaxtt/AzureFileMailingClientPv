<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmClientConfig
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmClientConfig))
        Me.ToolStrip1 = New System.Windows.Forms.ToolStrip()
        Me.tsBtnOk = New System.Windows.Forms.ToolStripButton()
        Me.tsBtnCancel = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripSeparator1 = New System.Windows.Forms.ToolStripSeparator()
        Me.tsBtnAddMailBox = New System.Windows.Forms.ToolStripButton()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.tboxContainerName = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.tboxConnectionString = New System.Windows.Forms.TextBox()
        Me.btnDefault = New System.Windows.Forms.Button()
        Me.btnValidateConnStr = New System.Windows.Forms.Button()
        Me.lblValidating = New System.Windows.Forms.Label()
        Me.dgvMailBoxes = New System.Windows.Forms.DataGridView()
        Me.clmMailBox = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.clmFolder = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ctxMailBoxDGV = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.AddToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripMenuItem1 = New System.Windows.Forms.ToolStripSeparator()
        Me.RemoveToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStrip1.SuspendLayout()
        CType(Me.dgvMailBoxes, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ctxMailBoxDGV.SuspendLayout()
        Me.SuspendLayout()
        '
        'ToolStrip1
        '
        Me.ToolStrip1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.ToolStrip1.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ToolStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.tsBtnOk, Me.tsBtnCancel, Me.ToolStripSeparator1, Me.tsBtnAddMailBox})
        Me.ToolStrip1.Location = New System.Drawing.Point(0, 328)
        Me.ToolStrip1.Name = "ToolStrip1"
        Me.ToolStrip1.Size = New System.Drawing.Size(720, 39)
        Me.ToolStrip1.TabIndex = 2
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
        'ToolStripSeparator1
        '
        Me.ToolStripSeparator1.Name = "ToolStripSeparator1"
        Me.ToolStripSeparator1.Size = New System.Drawing.Size(6, 39)
        '
        'tsBtnAddMailBox
        '
        Me.tsBtnAddMailBox.Image = CType(resources.GetObject("tsBtnAddMailBox.Image"), System.Drawing.Image)
        Me.tsBtnAddMailBox.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None
        Me.tsBtnAddMailBox.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.tsBtnAddMailBox.Name = "tsBtnAddMailBox"
        Me.tsBtnAddMailBox.Size = New System.Drawing.Size(137, 36)
        Me.tsBtnAddMailBox.Text = "Add Mail Box"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(12, 9)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(105, 16)
        Me.Label2.TabIndex = 3
        Me.Label2.Text = "Container Name"
        '
        'tboxContainerName
        '
        Me.tboxContainerName.Location = New System.Drawing.Point(123, 6)
        Me.tboxContainerName.Name = "tboxContainerName"
        Me.tboxContainerName.Size = New System.Drawing.Size(585, 22)
        Me.tboxContainerName.TabIndex = 4
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(9, 239)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(112, 16)
        Me.Label3.TabIndex = 5
        Me.Label3.Text = "Connection String"
        '
        'tboxConnectionString
        '
        Me.tboxConnectionString.Location = New System.Drawing.Point(127, 236)
        Me.tboxConnectionString.Name = "tboxConnectionString"
        Me.tboxConnectionString.Size = New System.Drawing.Size(581, 22)
        Me.tboxConnectionString.TabIndex = 6
        '
        'btnDefault
        '
        Me.btnDefault.Location = New System.Drawing.Point(127, 264)
        Me.btnDefault.Name = "btnDefault"
        Me.btnDefault.Size = New System.Drawing.Size(180, 26)
        Me.btnDefault.TabIndex = 7
        Me.btnDefault.Text = "Default Connection String"
        Me.btnDefault.UseVisualStyleBackColor = True
        '
        'btnValidateConnStr
        '
        Me.btnValidateConnStr.Location = New System.Drawing.Point(313, 264)
        Me.btnValidateConnStr.Name = "btnValidateConnStr"
        Me.btnValidateConnStr.Size = New System.Drawing.Size(180, 26)
        Me.btnValidateConnStr.TabIndex = 8
        Me.btnValidateConnStr.Text = "Validate Connection String"
        Me.btnValidateConnStr.UseVisualStyleBackColor = True
        '
        'lblValidating
        '
        Me.lblValidating.AutoSize = True
        Me.lblValidating.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblValidating.ForeColor = System.Drawing.Color.DarkGreen
        Me.lblValidating.Location = New System.Drawing.Point(124, 293)
        Me.lblValidating.Name = "lblValidating"
        Me.lblValidating.Size = New System.Drawing.Size(238, 15)
        Me.lblValidating.TabIndex = 9
        Me.lblValidating.Text = "Validating connection string. Please wait...."
        Me.lblValidating.Visible = False
        '
        'dgvMailBoxes
        '
        Me.dgvMailBoxes.AllowUserToAddRows = False
        Me.dgvMailBoxes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvMailBoxes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvMailBoxes.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.clmMailBox, Me.clmFolder})
        Me.dgvMailBoxes.ContextMenuStrip = Me.ctxMailBoxDGV
        Me.dgvMailBoxes.Location = New System.Drawing.Point(12, 34)
        Me.dgvMailBoxes.MultiSelect = False
        Me.dgvMailBoxes.Name = "dgvMailBoxes"
        Me.dgvMailBoxes.ReadOnly = True
        Me.dgvMailBoxes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvMailBoxes.Size = New System.Drawing.Size(696, 196)
        Me.dgvMailBoxes.TabIndex = 10
        '
        'clmMailBox
        '
        Me.clmMailBox.FillWeight = 50.0!
        Me.clmMailBox.HeaderText = "Mail Box Name"
        Me.clmMailBox.Name = "clmMailBox"
        Me.clmMailBox.ReadOnly = True
        '
        'clmFolder
        '
        Me.clmFolder.HeaderText = "Mail Box Folder"
        Me.clmFolder.Name = "clmFolder"
        Me.clmFolder.ReadOnly = True
        '
        'ctxMailBoxDGV
        '
        Me.ctxMailBoxDGV.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.AddToolStripMenuItem, Me.ToolStripMenuItem1, Me.RemoveToolStripMenuItem})
        Me.ctxMailBoxDGV.Name = "ctxMailBoxDGV"
        Me.ctxMailBoxDGV.Size = New System.Drawing.Size(118, 54)
        '
        'AddToolStripMenuItem
        '
        Me.AddToolStripMenuItem.Name = "AddToolStripMenuItem"
        Me.AddToolStripMenuItem.Size = New System.Drawing.Size(152, 22)
        Me.AddToolStripMenuItem.Text = "Add"
        '
        'ToolStripMenuItem1
        '
        Me.ToolStripMenuItem1.Name = "ToolStripMenuItem1"
        Me.ToolStripMenuItem1.Size = New System.Drawing.Size(149, 6)
        '
        'RemoveToolStripMenuItem
        '
        Me.RemoveToolStripMenuItem.Name = "RemoveToolStripMenuItem"
        Me.RemoveToolStripMenuItem.Size = New System.Drawing.Size(152, 22)
        Me.RemoveToolStripMenuItem.Text = "Remove"
        '
        'frmClientConfig
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(720, 367)
        Me.Controls.Add(Me.dgvMailBoxes)
        Me.Controls.Add(Me.lblValidating)
        Me.Controls.Add(Me.btnValidateConnStr)
        Me.Controls.Add(Me.btnDefault)
        Me.Controls.Add(Me.tboxConnectionString)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.tboxContainerName)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.ToolStrip1)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(59, Byte), Integer))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.Name = "frmClientConfig"
        Me.Text = "Configuration"
        Me.ToolStrip1.ResumeLayout(False)
        Me.ToolStrip1.PerformLayout()
        CType(Me.dgvMailBoxes, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ctxMailBoxDGV.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents ToolStrip1 As System.Windows.Forms.ToolStrip
    Friend WithEvents tsBtnOk As System.Windows.Forms.ToolStripButton
    Friend WithEvents tsBtnCancel As System.Windows.Forms.ToolStripButton
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents tboxContainerName As System.Windows.Forms.TextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents tboxConnectionString As System.Windows.Forms.TextBox
    Friend WithEvents btnDefault As System.Windows.Forms.Button
    Friend WithEvents btnValidateConnStr As System.Windows.Forms.Button
    Friend WithEvents lblValidating As System.Windows.Forms.Label
    Friend WithEvents dgvMailBoxes As System.Windows.Forms.DataGridView
    Friend WithEvents clmMailBox As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmFolder As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ToolStripSeparator1 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents tsBtnAddMailBox As System.Windows.Forms.ToolStripButton
    Friend WithEvents ctxMailBoxDGV As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents AddToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents ToolStripMenuItem1 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents RemoveToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
End Class
