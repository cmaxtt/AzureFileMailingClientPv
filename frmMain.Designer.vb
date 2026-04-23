<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmMain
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
        Me.NotifyIcon1 = New System.Windows.Forms.NotifyIcon(Me.components)
        Me.lblHeroes = New System.Windows.Forms.Label()
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.SettingsToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ExitToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ClientConfigurationToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.MailingToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ConfigureUploadsToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.StatusStrip1 = New System.Windows.Forms.StatusStrip()
        Me.ToolStripStatusLabel1 = New System.Windows.Forms.ToolStripStatusLabel()
        Me.tsLblUplState = New System.Windows.Forms.ToolStripStatusLabel()
        Me.tsPbarUpl = New System.Windows.Forms.ToolStripProgressBar()
        Me.tsLblUplCurFile = New System.Windows.Forms.ToolStripStatusLabel()
        Me.StatusStrip2 = New System.Windows.Forms.StatusStrip()
        Me.ToolStripStatusLabel2 = New System.Windows.Forms.ToolStripStatusLabel()
        Me.tsLblDlState = New System.Windows.Forms.ToolStripStatusLabel()
        Me.ToolStripStatusLabel3 = New System.Windows.Forms.ToolStripStatusLabel()
        Me.tsPbarDl = New System.Windows.Forms.ToolStripProgressBar()
        Me.tsLblDlCurFile = New System.Windows.Forms.ToolStripStatusLabel()
        Me.lvMain = New AzureFileMailingClient.ctlLogViewer()
        Me.MenuStrip1.SuspendLayout()
        Me.StatusStrip1.SuspendLayout()
        Me.StatusStrip2.SuspendLayout()
        Me.SuspendLayout()
        '
        'MenuStrip1
        '
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.SettingsToolStripMenuItem, Me.MailingToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Padding = New System.Windows.Forms.Padding(7, 2, 0, 2)
        Me.MenuStrip1.Size = New System.Drawing.Size(716, 24)
        Me.MenuStrip1.TabIndex = 0
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'lblHeroes
        '
        Me.lblHeroes.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblHeroes.Font = New System.Drawing.Font("Segoe UI Semibold", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblHeroes.ForeColor = System.Drawing.Color.FromArgb(CType(CType(37, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(235, Byte), Integer))
        Me.lblHeroes.Location = New System.Drawing.Point(0, 24)
        Me.lblHeroes.Name = "lblHeroes"
        Me.lblHeroes.Size = New System.Drawing.Size(716, 45)
        Me.lblHeroes.TabIndex = 4
        Me.lblHeroes.Text = "Park View Pharmacy Ltd. "
        Me.lblHeroes.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'SettingsToolStripMenuItem
        '
        Me.SettingsToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ClientConfigurationToolStripMenuItem, Me.ExitToolStripMenuItem})
        Me.SettingsToolStripMenuItem.Name = "SettingsToolStripMenuItem"
        Me.SettingsToolStripMenuItem.Size = New System.Drawing.Size(61, 20)
        Me.SettingsToolStripMenuItem.Text = "Settings"
        '
        'ExitToolStripMenuItem
        '
        Me.ExitToolStripMenuItem.Name = "ExitToolStripMenuItem"
        Me.ExitToolStripMenuItem.Size = New System.Drawing.Size(182, 22)
        Me.ExitToolStripMenuItem.Text = "Exit"
        '
        'ClientConfigurationToolStripMenuItem
        '
        Me.ClientConfigurationToolStripMenuItem.Name = "ClientConfigurationToolStripMenuItem"
        Me.ClientConfigurationToolStripMenuItem.Size = New System.Drawing.Size(182, 22)
        Me.ClientConfigurationToolStripMenuItem.Text = "Client Configuration"
        '
        'MailingToolStripMenuItem
        '
        Me.MailingToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ConfigureUploadsToolStripMenuItem})
        Me.MailingToolStripMenuItem.Name = "MailingToolStripMenuItem"
        Me.MailingToolStripMenuItem.Size = New System.Drawing.Size(59, 20)
        Me.MailingToolStripMenuItem.Text = "Mailing"
        '
        'ConfigureUploadsToolStripMenuItem
        '
        Me.ConfigureUploadsToolStripMenuItem.Name = "ConfigureUploadsToolStripMenuItem"
        Me.ConfigureUploadsToolStripMenuItem.Size = New System.Drawing.Size(173, 22)
        Me.ConfigureUploadsToolStripMenuItem.Text = "Configure Uploads"
        '
        'StatusStrip1
        '
        Me.StatusStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ToolStripStatusLabel1, Me.tsLblUplState, Me.tsPbarUpl, Me.tsLblUplCurFile})
        Me.StatusStrip1.Location = New System.Drawing.Point(0, 471)
        Me.StatusStrip1.Name = "StatusStrip1"
        Me.StatusStrip1.Size = New System.Drawing.Size(716, 24)
        Me.StatusStrip1.TabIndex = 2
        Me.StatusStrip1.Text = "StatusStrip1"
        '
        'ToolStripStatusLabel1
        '
        Me.ToolStripStatusLabel1.AutoSize = False
        Me.ToolStripStatusLabel1.Name = "ToolStripStatusLabel1"
        Me.ToolStripStatusLabel1.Size = New System.Drawing.Size(129, 19)
        Me.ToolStripStatusLabel1.Text = "Upload Engine State"
        Me.ToolStripStatusLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'tsLblUplState
        '
        Me.tsLblUplState.AutoSize = False
        Me.tsLblUplState.BorderSides = CType((((System.Windows.Forms.ToolStripStatusLabelBorderSides.Left Or System.Windows.Forms.ToolStripStatusLabelBorderSides.Top) _
            Or System.Windows.Forms.ToolStripStatusLabelBorderSides.Right) _
            Or System.Windows.Forms.ToolStripStatusLabelBorderSides.Bottom), System.Windows.Forms.ToolStripStatusLabelBorderSides)
        Me.tsLblUplState.BorderStyle = System.Windows.Forms.Border3DStyle.Etched
        Me.tsLblUplState.Name = "tsLblUplState"
        Me.tsLblUplState.Size = New System.Drawing.Size(100, 19)
        Me.tsLblUplState.Text = "N/A"
        '
        'tsPbarUpl
        '
        Me.tsPbarUpl.Name = "tsPbarUpl"
        Me.tsPbarUpl.Size = New System.Drawing.Size(150, 18)
        '
        'tsLblUplCurFile
        '
        Me.tsLblUplCurFile.AutoSize = False
        Me.tsLblUplCurFile.BorderSides = CType((((System.Windows.Forms.ToolStripStatusLabelBorderSides.Left Or System.Windows.Forms.ToolStripStatusLabelBorderSides.Top) _
            Or System.Windows.Forms.ToolStripStatusLabelBorderSides.Right) _
            Or System.Windows.Forms.ToolStripStatusLabelBorderSides.Bottom), System.Windows.Forms.ToolStripStatusLabelBorderSides)
        Me.tsLblUplCurFile.BorderStyle = System.Windows.Forms.Border3DStyle.SunkenInner
        Me.tsLblUplCurFile.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tsLblUplCurFile.Name = "tsLblUplCurFile"
        Me.tsLblUplCurFile.Size = New System.Drawing.Size(250, 19)
        Me.tsLblUplCurFile.Text = "N/A"
        '
        'StatusStrip2
        '
        Me.StatusStrip2.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ToolStripStatusLabel2, Me.tsLblDlState, Me.ToolStripStatusLabel3, Me.tsPbarDl, Me.tsLblDlCurFile})
        Me.StatusStrip2.Location = New System.Drawing.Point(0, 495)
        Me.StatusStrip2.Name = "StatusStrip2"
        Me.StatusStrip2.Size = New System.Drawing.Size(716, 24)
        Me.StatusStrip2.TabIndex = 3
        Me.StatusStrip2.Text = "StatusStrip2"
        '
        'ToolStripStatusLabel2
        '
        Me.ToolStripStatusLabel2.AutoSize = False
        Me.ToolStripStatusLabel2.Name = "ToolStripStatusLabel2"
        Me.ToolStripStatusLabel2.Size = New System.Drawing.Size(129, 19)
        Me.ToolStripStatusLabel2.Text = "Download Engine State"
        Me.ToolStripStatusLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'tsLblDlState
        '
        Me.tsLblDlState.AutoSize = False
        Me.tsLblDlState.BorderSides = CType((((System.Windows.Forms.ToolStripStatusLabelBorderSides.Left Or System.Windows.Forms.ToolStripStatusLabelBorderSides.Top) _
            Or System.Windows.Forms.ToolStripStatusLabelBorderSides.Right) _
            Or System.Windows.Forms.ToolStripStatusLabelBorderSides.Bottom), System.Windows.Forms.ToolStripStatusLabelBorderSides)
        Me.tsLblDlState.BorderStyle = System.Windows.Forms.Border3DStyle.Etched
        Me.tsLblDlState.Name = "tsLblDlState"
        Me.tsLblDlState.Size = New System.Drawing.Size(100, 19)
        Me.tsLblDlState.Text = "N/A"
        '
        'ToolStripStatusLabel3
        '
        Me.ToolStripStatusLabel3.Name = "ToolStripStatusLabel3"
        Me.ToolStripStatusLabel3.Size = New System.Drawing.Size(0, 19)
        '
        'tsPbarDl
        '
        Me.tsPbarDl.Name = "tsPbarDl"
        Me.tsPbarDl.Size = New System.Drawing.Size(150, 18)
        '
        'tsLblDlCurFile
        '
        Me.tsLblDlCurFile.AutoSize = False
        Me.tsLblDlCurFile.BorderSides = CType((((System.Windows.Forms.ToolStripStatusLabelBorderSides.Left Or System.Windows.Forms.ToolStripStatusLabelBorderSides.Top) _
            Or System.Windows.Forms.ToolStripStatusLabelBorderSides.Right) _
            Or System.Windows.Forms.ToolStripStatusLabelBorderSides.Bottom), System.Windows.Forms.ToolStripStatusLabelBorderSides)
        Me.tsLblDlCurFile.BorderStyle = System.Windows.Forms.Border3DStyle.SunkenInner
        Me.tsLblDlCurFile.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tsLblDlCurFile.Name = "tsLblDlCurFile"
        Me.tsLblDlCurFile.Size = New System.Drawing.Size(250, 19)
        Me.tsLblDlCurFile.Text = "N/A"
        '
        'lvMain
        '
        Me.lvMain.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lvMain.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lvMain.Location = New System.Drawing.Point(0, 24)
        Me.lvMain.Name = "lvMain"
        Me.lvMain.Size = New System.Drawing.Size(716, 447)
        Me.lvMain.TabIndex = 1
        '
        'frmMain
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(716, 519)
        Me.Controls.Add(Me.lvMain)
        Me.Controls.Add(Me.lblHeroes)
        Me.Controls.Add(Me.StatusStrip1)
        Me.Controls.Add(Me.StatusStrip2)
        Me.Controls.Add(Me.MenuStrip1)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(59, Byte), Integer))
        Me.MainMenuStrip = Me.MenuStrip1
        Me.Name = "frmMain"
        Me.Text = "Azure File Mailing Client - Park View Pharmacy Ltd. "
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.StatusStrip1.ResumeLayout(False)
        Me.StatusStrip1.PerformLayout()
        Me.StatusStrip2.ResumeLayout(False)
        Me.StatusStrip2.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents MenuStrip1 As System.Windows.Forms.MenuStrip
    Friend WithEvents SettingsToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents ExitToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents ClientConfigurationToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents MailingToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents ConfigureUploadsToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents lvMain As AzureFileMailingClient.ctlLogViewer
    Friend WithEvents StatusStrip1 As System.Windows.Forms.StatusStrip
    Friend WithEvents ToolStripStatusLabel1 As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents tsLblUplState As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents StatusStrip2 As System.Windows.Forms.StatusStrip
    Friend WithEvents ToolStripStatusLabel2 As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents tsLblDlState As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents tsPbarUpl As System.Windows.Forms.ToolStripProgressBar
    Friend WithEvents tsPbarDl As System.Windows.Forms.ToolStripProgressBar
    Friend WithEvents ToolStripStatusLabel3 As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents tsLblUplCurFile As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents tsLblDlCurFile As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents NotifyIcon1 As System.Windows.Forms.NotifyIcon
    Friend WithEvents lblHeroes As System.Windows.Forms.Label
End Class
