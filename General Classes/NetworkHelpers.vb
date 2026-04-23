Public Class NetworkHelpers
    Public Shared Function IsInternetConnected() As Boolean
        Return System.Net.NetworkInformation.NetworkInterface.GetIsNetworkAvailable()
    End Function
End Class
