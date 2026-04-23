Imports System.IO

Public MustInherit Class ConfigSettingsBase

    Public Sub New()
        Me.Load()
    End Sub
    Public Sub Save()
        Using fs As New FileStream(Me.SettingsFile, FileMode.Create, FileAccess.Write, FileShare.None)
            Using bw As New BinaryWriter(fs)
                WriteSettings(bw)
            End Using
        End Using
    End Sub

    Public Sub Load()
        OnLoadingSettings()

        Using fs As New FileStream(Me.SettingsFile, FileMode.OpenOrCreate, FileAccess.Read, FileShare.Read)
            Using br As New BinaryReader(fs)
                Try
                    ReadSettings(br)
                Catch ex As Exception
                    'Silently fail if something was wrong with settings
                End Try
            End Using
        End Using
    End Sub

    Public ReadOnly Property SettingsFile As String
        Get
            Return Me.SettingsPath + "\" + Me.SettingsFileName
        End Get
    End Property

    Protected MustOverride ReadOnly Property VersionNumber As Double
    Protected MustOverride Sub ReadSettings(ByVal br As BinaryReader)
    Protected MustOverride Sub WriteSettings(ByVal bw As BinaryWriter)
    Protected MustOverride ReadOnly Property SettingsFileName

    Protected Overridable Sub OnLoadingSettings()

    End Sub
    Protected Overridable ReadOnly Property SettingsPath As String
        Get
            Return Application.StartupPath
        End Get
    End Property

End Class

Public Class ClientSettings
    Inherits ConfigSettingsBase

    Private _uploadTasks As UploadTaskCollection

    Private _mailBoxes As FileMailBoxCollection
    Public Property ContainerName As String = "cmax"

    Private _connectionString As String = "DefaultEndpointsProtocol=https;AccountName=parkview1;AccountKey={{AZURE_STORAGE_KEY}};EndpointSuffix=core.windows.net"

    Public Property ConnectionString As String
        Get
            If String.IsNullOrWhiteSpace(_connectionString) OrElse _connectionString.Contains("AccountName=heroespharm1") OrElse _connectionString.Contains("AccountName=cmaxtemp") Then
                _connectionString = "DefaultEndpointsProtocol=https;AccountName=parkview1;AccountKey={{AZURE_STORAGE_KEY}};EndpointSuffix=core.windows.net"
            End If
            Return _connectionString
        End Get
        Set(value As String)
            _connectionString = value
        End Set
    End Property


    Public ReadOnly Property MailBoxes As FileMailBoxCollection
        Get
            Return _mailBoxes
        End Get
    End Property
    Public ReadOnly Property UploadTasks As UploadTaskCollection
        Get
            Return _uploadTasks
        End Get
    End Property
    Protected Overrides ReadOnly Property SettingsFileName As Object
        Get
            Return "Settings.cfg"
        End Get
    End Property

    Protected Overrides ReadOnly Property VersionNumber As Double
        Get
            Return 1
        End Get
    End Property

    Protected Overrides Sub OnLoadingSettings()
        _uploadTasks = New UploadTaskCollection
        _mailBoxes = New FileMailBoxCollection
    End Sub
    Protected Overrides Sub WriteSettings(bw As BinaryWriter)
        bw.Write(Me.VersionNumber)
        bw.Write(Me.ContainerName)
        bw.Write(Me.ConnectionString)

        bw.Write(Me.UploadTasks.Count)

        For Each t As UploadTask In Me.UploadTasks
            bw.Write(t.Folder)
            bw.Write(t.Recipients.Count)
            For Each ss As String In t.Recipients
                bw.Write(ss)
            Next
        Next

        bw.Write(Me.MailBoxes.Count)

        For Each mb As FileMailBox In Me.MailBoxes
            bw.Write(mb.Folder)
            bw.Write(mb.MailBoxName)
        Next

    End Sub

    Protected Overrides Sub ReadSettings(br As BinaryReader)
        Me.UploadTasks.Clear()
        Me.MailBoxes.Clear()

        'Reserved to allow for future changes. Will allow
        'for multiple versions in the wild.
        Dim versionNumber As Double = br.ReadDouble

        If versionNumber = 1 Then
            Me.ContainerName = br.ReadString
            Me.ConnectionString = br.ReadString

            Dim taskCount As Integer = br.ReadInt32
            For i = 1 To taskCount
                Dim t As New UploadTask
                t.Folder = br.ReadString

                Dim recipientCount As Integer = br.ReadInt32
                For x = 1 To recipientCount
                    t.Recipients.Add(br.ReadString)
                Next

                Me.UploadTasks.Add(t)
            Next

            Dim mbCount As Integer = br.ReadInt32
            For i = 1 To mbCount
                Dim mb As New FileMailBox

                mb.Folder = br.ReadString
                mb.MailBoxName = br.ReadString

                Me.MailBoxes.Add(mb)
            Next
        End If

    End Sub
End Class

Public Class UploadTask

    Private _recipients As New List(Of String)
    Public Property Folder As String

    Public ReadOnly Property Recipients As List(Of String)
        Get
            Return _recipients
        End Get
    End Property

End Class

Public Class UploadTaskCollection
    Inherits Collections.ObjectModel.Collection(Of UploadTask)

    Public Sub New()

    End Sub
    Public Sub New(ByVal tasks As IEnumerable(Of UploadTask))
        Me.AddRange(tasks)
    End Sub

    Public Sub AddRange(ByVal tasks As IEnumerable(Of UploadTask))
        For Each t As UploadTask In tasks
            Me.Add(t)
        Next
    End Sub

End Class
