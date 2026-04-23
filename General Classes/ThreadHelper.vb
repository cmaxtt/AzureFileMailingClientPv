Imports System.Threading

Public Class ThreadHelper

    Public Shared Function RunOnBackgroundThread(ByVal action As Action) As Thread
        Dim t As New Thread(Sub()
                                action.Invoke()
                            End Sub)

        t.IsBackground = True

        t.Start()

        Return t
    End Function


End Class
