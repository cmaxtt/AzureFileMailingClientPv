Imports System.Collections.ObjectModel
'
Public Class FileMailBox

    Public Sub New()

    End Sub

    Public Sub New(ByVal name As String, ByVal folder As String)
        Me.MailBoxName = name
        Me.Folder = folder
    End Sub

    Public Property MailBoxName As String
    Public Property Folder As String


End Class

Public Class FileMailBoxCollection
    Inherits Collection(Of FileMailBox)
    Public Sub New()

    End Sub

    Public Sub New(list As IEnumerable(Of FileMailBox))
        Me.AddRange(list)
    End Sub

    Public Sub AddRange(ByVal list As IEnumerable(Of FileMailBox))
        For Each mb As FileMailBox In list
            Me.Add(mb)
        Next
    End Sub



End Class
