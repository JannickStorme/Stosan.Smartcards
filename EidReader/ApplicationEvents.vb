Imports Microsoft.VisualBasic.ApplicationServices

Namespace My

    Partial Friend Class MyApplication

#If NET Then
        ' .NET: sharp text on every monitor. (.NET Framework gets this from app.manifest and App.config.)
        Private Sub MyApplication_ApplyApplicationDefaults(sender As Object, e As ApplyApplicationDefaultsEventArgs) Handles Me.ApplyApplicationDefaults
            e.HighDpiMode = HighDpiMode.PerMonitorV2
        End Sub

#End If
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
