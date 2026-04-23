Public Enum EngineState
    EngineOff
    EngineOn
End Enum

Public Enum EngineSecondaryState
    Idle
    Scanning
    TransferringFiles
    EngineError
End Enum

Public Class FilesFoundEventArgs
    Inherits EventArgs

    Private _fileCount As Integer
    Public Sub New(ByVal fileCount As Integer)
        _fileCount = fileCount
    End Sub

    Public ReadOnly Property FileCount As Integer
        Get
            Return _fileCount
        End Get
    End Property

End Class

Public Class TransferCompleteEventArgs
    Inherits EventArgs

    Private _totalFiles As Integer
    Private _fileTransferred As Integer

    Public Sub New(ByVal totalFiles As Integer, ByVal filesTransferred As Integer)
        _totalFiles = totalFiles
        _fileTransferred = filesTransferred
    End Sub

    Public ReadOnly Property TotalFiles As Integer
        Get
            Return _totalFiles
        End Get
    End Property

    Public ReadOnly Property FilesTransferred As Integer
        Get
            Return _fileTransferred
        End Get
    End Property


End Class

Public Class TransferProgressEventArgs
    Inherits EventArgs

    Private _fileProgress As FileProgress
    Private _totalProgress As TotalProgress

    Public Sub New(ByVal fileProg As FileProgress, ByVal totalProg As TotalProgress)
        _fileProgress = fileProg
        _totalProgress = totalProg
    End Sub
    Public ReadOnly Property FileTransferProgress As FileProgress
        Get
            Return _fileProgress
        End Get
    End Property

    Public ReadOnly Property TotalProgress As TotalProgress
        Get
            Return _totalProgress
        End Get
    End Property

End Class

Public Class TotalProgress

    Private _totalBytes As Long
    Private _bytesTrans As Long

    Private _totalFiles As Integer
    Private _filesTrans As Integer
    Public Sub New(ByVal totalBytes As Long, ByVal bytesTrans As Long, ByVal totalFiles As Integer, ByVal filesTrans As Integer)
        _totalBytes = totalBytes
        _bytesTrans = bytesTrans

        _totalFiles = totalFiles
        _filesTrans = filesTrans
    End Sub

    Public ReadOnly Property TotalBytes As Long
        Get
            Return _totalBytes
        End Get
    End Property

    Public ReadOnly Property BytesTransferred As Long
        Get
            Return _bytesTrans
        End Get
    End Property

    Public ReadOnly Property TotalFiles As Integer
        Get
            Return _totalFiles
        End Get
    End Property

    Public ReadOnly Property FilesTransferred As Integer
        Get
            Return _filesTrans
        End Get
    End Property

End Class

Public Class FileProgress

    Private _fileSize As Long
    Private _bytesTrans As Long
    Private _fileName As String

    Public Sub New(ByVal fileSize As Long, ByVal bytesTrans As Long, ByVal fileName As String)
        _fileSize = fileSize
        _bytesTrans = bytesTrans
        _fileName = fileName
    End Sub
    Public ReadOnly Property FileSize As Long
        Get
            Return _fileSize
        End Get
    End Property

    Public ReadOnly Property BytesTransferred As Long
        Get
            Return _bytesTrans
        End Get
    End Property

    Public ReadOnly Property FileName As String
        Get
            Return _fileName
        End Get
    End Property

End Class


Public Class EngineStateChangedEventArgs
    Inherits EventArgs

    Private _state As EngineState
    Private _secondaryState As EngineSecondaryState
    Public Sub New(ByVal state As EngineState)
        _state = state
        _secondaryState = EngineSecondaryState.Idle
    End Sub

    Public Sub New(ByVal state As EngineState, ByVal secondaryState As EngineSecondaryState)
        Me.New(state)

        _secondaryState = secondaryState
    End Sub

    Public ReadOnly Property State As EngineState
        Get
            Return _state
        End Get
    End Property

    Public ReadOnly Property SecondaryState As EngineSecondaryState
        Get
            Return _secondaryState
        End Get
    End Property

End Class
