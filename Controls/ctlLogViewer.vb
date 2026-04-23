Imports System.Collections.ObjectModel
Imports System.Collections
Public Class ctlLogViewer

    Private _events As New EventRowCollection

    Public ReadOnly Property EventList As EventRowCollection
        Get
            Return _events
        End Get
    End Property

    Public Function AddEvent(ByVal text As String) As EventRow

        Dim index As Integer = dgvEvents.Rows.Add()
        Dim eventRow As New EventRow(dgvEvents.Rows.Item(index))

        eventRow.Text = text
        eventRow.TimeStamp = Date.Now

        Return eventRow
    End Function

    Public Function AddEvent(ByVal text As String, ByVal foreColor As Color, ByVal backColor As Color)
        Dim e As EventRow = AddEvent(text)

        e.ForeColor = foreColor
        e.BackColor = backColor

        Return e
    End Function

End Class


Public Class EventRow

    Private _gridRow As DataGridViewRow
    Private _text As String
    Private _timeStamp As Date

    Public Sub New(ByVal gridRow As DataGridViewRow)
        _gridRow = gridRow
    End Sub

    Public Property BackColor As Color
        Get
            Return _gridRow.Cells(1).Style.BackColor
        End Get
        Set(value As Color)
            _gridRow.Cells(1).Style.BackColor = value
        End Set
    End Property


    Public Property ForeColor As Color
        Get
            Return _gridRow.Cells(1).Style.ForeColor
        End Get
        Set(value As Color)
            _gridRow.Cells(1).Style.ForeColor = value
        End Set
    End Property

    Public Property Text As String
        Get
            Return _gridRow.Cells(1).Value
        End Get
        Set(value As String)
            _gridRow.Cells(1).Value = value
        End Set
    End Property

    Public Property TimeStamp As Date
        Get
            Return _gridRow.Cells(0).Value
        End Get
        Set(value As Date)
            _gridRow.Cells(0).Value = value
        End Set
    End Property

End Class

Public Class EventRowCollection
    Inherits Collection(Of EventRow)




End Class
