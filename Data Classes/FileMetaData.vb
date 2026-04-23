Imports System.IO

Public Class MailInfoMetadata

    Private _targetMailBoxes As New List(Of String)
    Public Property FileName As String
    Public ReadOnly Property TargetMailBoxes As List(Of String)
        Get
            Return _targetMailBoxes
        End Get
    End Property
    Public Function ToBase64() As String
        Dim ms As New MemoryStream

        Using ms
            Using br As New BinaryWriter(ms)
                br.Write(Me.FileName)

                br.Write(Me.TargetMailBoxes.Count)
                For Each s As String In Me.TargetMailBoxes
                    br.Write(s)
                Next

            End Using
        End Using

        Return Convert.ToBase64String(ms.ToArray)
    End Function

    Public Shared Function FromBase64(ByVal base64String As String) As MailInfoMetadata
        Return MailInfoMetadata.FromBytes(Convert.FromBase64String(base64String))
    End Function
    Private Shared Function FromBytes(ByVal bytes As Byte()) As MailInfoMetadata
        Dim f As New MailInfoMetadata

        Using ms As New MemoryStream(bytes)
            Using br As New BinaryReader(ms)
                With f
                    .FileName = br.ReadString

                    For i = 0 To br.ReadInt32 - 1
                        .TargetMailBoxes.Add(br.ReadString)
                    Next

                End With
            End Using
        End Using

        Return f
    End Function


End Class
