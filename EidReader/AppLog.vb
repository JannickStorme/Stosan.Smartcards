Imports System.IO
Imports System.Text
Imports Stosan.Smartcard

''' <summary>
''' Log file of the app: %LOCALAPPDATA%\Stosan\EidReader\eidreader.log.
''' Everything that goes to Trace ends up here: the steps of the app and the trace of Stosan.Smartcard
''' (PC/SC calls, APDUs, status words). Data from the card is only logged with --trace-data.
''' </summary>
Friend Module AppLog

    Public ReadOnly Property FilePath As String =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Stosan", "EidReader", "eidreader.log")

    Public Sub Start(includeCardData As Boolean)
        Trace.Listeners.Add(New TimestampFileListener(FilePath))
        Trace.AutoFlush = True
        SmartcardTrace.Enabled = True
        SmartcardTrace.IncludeCardData = includeCardData

        Write(New String("-"c, 60))
        Write($"EidReader {GetType(AppLog).Assembly.GetName().Version} started, {Runtime.InteropServices.RuntimeInformation.FrameworkDescription}, " &
              $"{If(Environment.Is64BitProcess, "64", "32")}-bit, {Environment.OSVersion}")
        Write($"Card data in the log: {If(includeCardData, "YES (--trace-data)", "no")}")
    End Sub

    Public Sub Write(message As String)
        Trace.WriteLine("APP: " & message)
    End Sub

    ''' <summary>Writes each line with a time stamp to a file that grows (append).</summary>
    Private NotInheritable Class TimestampFileListener
        Inherits TraceListener

        Private ReadOnly _Writer As StreamWriter
        Private _AtLineStart As Boolean = True

        Public Sub New(fileName As String)
            Directory.CreateDirectory(Path.GetDirectoryName(fileName))
            _Writer = New StreamWriter(fileName, append:=True, New UTF8Encoding(False)) With {.AutoFlush = True}
        End Sub

        Public Overrides Sub Write(message As String)
            If _AtLineStart Then _Writer.Write($"{Date.Now:yyyy-MM-dd HH:mm:ss.fff}  ")
            _Writer.Write(message)
            _AtLineStart = False
        End Sub

        Public Overrides Sub WriteLine(message As String)
            Write(message)
            _Writer.WriteLine()
            _AtLineStart = True
        End Sub

        Protected Overrides Sub Dispose(disposing As Boolean)
            If disposing Then _Writer.Dispose()
            MyBase.Dispose(disposing)
        End Sub
    End Class

End Module
