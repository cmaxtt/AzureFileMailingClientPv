<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ctlLogViewer
    Inherits System.Windows.Forms.UserControl

    'UserControl overrides dispose to clean up the component list.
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
        Me.dgvEvents = New System.Windows.Forms.DataGridView()
        Me.clmDateTime = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.clmEvent = New System.Windows.Forms.DataGridViewTextBoxColumn()
        CType(Me.dgvEvents, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dgvEvents
        '
        Me.dgvEvents.AllowUserToAddRows = False
        Me.dgvEvents.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvEvents.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvEvents.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.clmDateTime, Me.clmEvent})
        Me.dgvEvents.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvEvents.Location = New System.Drawing.Point(0, 0)
        Me.dgvEvents.MultiSelect = False
        Me.dgvEvents.Name = "dgvEvents"
        Me.dgvEvents.ReadOnly = True
        Me.dgvEvents.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvEvents.Size = New System.Drawing.Size(700, 392)
        Me.dgvEvents.TabIndex = 2
        '
        'clmDateTime
        '
        Me.clmDateTime.FillWeight = 25.0!
        Me.clmDateTime.HeaderText = "Date/Time"
        Me.clmDateTime.Name = "clmDateTime"
        Me.clmDateTime.ReadOnly = True
        '
        'clmEvent
        '
        Me.clmEvent.HeaderText = "Event"
        Me.clmEvent.Name = "clmEvent"
        Me.clmEvent.ReadOnly = True
        '
        'ctlLogViewer
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Controls.Add(Me.dgvEvents)
        Me.Name = "ctlLogViewer"
        Me.Size = New System.Drawing.Size(700, 392)
        CType(Me.dgvEvents, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents dgvEvents As System.Windows.Forms.DataGridView
    Friend WithEvents clmDateTime As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmEvent As System.Windows.Forms.DataGridViewTextBoxColumn

End Class
