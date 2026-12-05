Imports Microsoft.VisualBasic.ApplicationServices

Namespace My

    Partial Friend Class MyApplication

        Private Sub MyApplication_Startup(sender As Object, e As StartupEventArgs) Handles Me.Startup
            AppLog.Start(includeCardData:=e.CommandLine.Contains("--trace-data"))
        End Sub

        Private Sub MyApplication_UnhandledException(sender As Object, e As UnhandledExceptionEventArgs) Handles Me.UnhandledException
            AppLog.Write("Unhandled exception: " & e.Exception.ToString())
        End Sub

        Private Sub MyApplication_Shutdown(sender As Object, e As EventArgs) Handles Me.Shutdown
            AppLog.Write("Stopped")
        End Sub

    End Class

End Namespace
