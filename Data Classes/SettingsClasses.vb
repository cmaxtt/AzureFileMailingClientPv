Imports System.IO
Imports Newtonsoft.Json

Public MustInherit Class ConfigSettingsBase

    Public Sub New()
        Me.Load()
    End Sub

    Public Sub Save()
        Try
            Dim json As String = JsonConvert.SerializeObject(Me, Formatting.Indented)
            File.WriteAllText(Me.SettingsFileJson, json)
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine("Error saving settings as JSON: " & ex.Message)
        End Try
    End Sub

    Public Sub Load()
        OnLoadingSettings()

        Try
            ' 1. Try to load from Settings.json
            Dim jsonFile As String = Me.SettingsFileJson
            If File.Exists(jsonFile) Then
                Dim json As String = File.ReadAllText(jsonFile)
                JsonConvert.PopulateObject(json, Me)
                Return
            End If

            ' 2. Fallback: Try to load from legacy Settings.cfg
            Dim legacyFile As String = Me.SettingsFileLegacy
            If File.Exists(legacyFile) Then
                Using fs As New FileStream(legacyFile, FileMode.Open, FileAccess.Read, FileShare.Read)
                    Using br As New BinaryReader(fs)
                        Try
                            ReadSettings(br)
                        Catch ex As Exception
                            System.Diagnostics.Debug.WriteLine("Error reading legacy settings: " & ex.Message)
                        End Try
                    End Using
                End Using

                ' Save in new JSON format immediately
                Me.Save()

                ' Backup the legacy file to avoid migrating it again
                Try
                    Dim backupFile As String = legacyFile & ".bak"
                    If File.Exists(backupFile) Then
                        File.Delete(backupFile)
                    End If
                    File.Move(legacyFile, backupFile)
                Catch ex As Exception
                    ' Ignore backup failures
                End Try
            End If
        Catch ex As Exception
            ' Silently fail if something was wrong with settings
            System.Diagnostics.Debug.WriteLine("Error in Load settings: " & ex.Message)
        End Try
    End Sub

    Public ReadOnly Property SettingsFileJson As String
        Get
            Return Me.SettingsPath + "\" + Me.SettingsFileNameJson
        End Get
    End Property

    Public ReadOnly Property SettingsFileLegacy As String
        Get
            Return Me.SettingsPath + "\" + Me.SettingsFileNameLegacy
        End Get
    End Property

    Protected Overridable ReadOnly Property SettingsFileNameJson As String
        Get
            Return "Settings.json"
        End Get
    End Property

    Protected Overridable ReadOnly Property SettingsFileNameLegacy As String
        Get
            Return "Settings.cfg"
        End Get
    End Property

    Protected MustOverride ReadOnly Property VersionNumber As Double
    Protected MustOverride Sub ReadSettings(ByVal br As BinaryReader)
    Protected MustOverride Sub WriteSettings(ByVal bw As BinaryWriter)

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

    <JsonProperty("ContainerName")>
    Public Property ContainerName As String = "cmax"

    Private _connectionString As String = "DefaultEndpointsProtocol=https;AccountName=parkview1;AccountKey={{AZURE_STORAGE_KEY}};EndpointSuffix=core.windows.net"

    <JsonProperty("ConnectionString")>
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

    <JsonProperty("MailBoxes")>
    Public ReadOnly Property MailBoxes As FileMailBoxCollection
        Get
            Return _mailBoxes
        End Get
    End Property

    <JsonProperty("UploadTasks")>
    Public ReadOnly Property UploadTasks As UploadTaskCollection
        Get
            Return _uploadTasks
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

        Dim version As Double = br.ReadDouble

        If version = 1 Then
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

    <JsonProperty("Folder")>
    Public Property Folder As String

    <JsonProperty("Recipients")>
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
