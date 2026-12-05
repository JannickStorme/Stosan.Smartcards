' "EidReader" is also the name of this app's namespace, hence the alias.
Imports CardReader = Stosan.Smartcard.EID.EidReader

Public Class IdentityReadForm

    Private Sub IdentityReadForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' A link to the log file, bottom left (made here instead of in the designer to keep the form file as it was).
        Dim openLogLink As New LinkLabel With {
            .Text = "Open log",
            .AutoSize = True,
            .Anchor = AnchorStyles.Left Or AnchorStyles.Bottom
        }
        openLogLink.Location = New Point(12, ClientSize.Height - openLogLink.PreferredHeight - 10)
        AddHandler openLogLink.LinkClicked, AddressOf OpenLog
        Controls.Add(openLogLink)
    End Sub

    Private Sub OpenLog(sender As Object, e As LinkLabelLinkClickedEventArgs)
        If IO.File.Exists(AppLog.FilePath) Then
            Process.Start(New ProcessStartInfo(AppLog.FilePath) With {.UseShellExecute = True})
        Else
            MessageBox.Show("There is no log yet: " & AppLog.FilePath, "Log", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub LoadReadersButton_Click(sender As Object, e As EventArgs) Handles LoadReadersButton.Click
        AppLog.Write("Load readers clicked")
        Try
            Dim readers = CardReader.EnumSmartCardReaders()
            For Each foundReader In readers
                AppLog.Write($"  reader: {foundReader}")
            Next
            ReadersCombo.Items.Clear()
            ReadersCombo.Items.AddRange(readers.ToArray())
            If readers.Any() Then
                ReadersCombo.SelectedIndex = 0
            End If
        Catch ex As Exception
            ShowError("Load readers", ex)
        End Try
    End Sub

    Private Async Sub LoadIdentityButton_Click(sender As Object, e As EventArgs) Handles LoadIdentityButton.Click
        If String.IsNullOrWhiteSpace(ReadersCombo.Text) Then
            AppLog.Write("Load identity clicked without a reader")
            MessageBox.Show("Please select the reader first", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim readerName = ReadersCombo.Text
        AppLog.Write($"Load identity clicked, reader: {readerName}")
        LoadIdentityButton.Enabled = False
        UseWaitCursor = True
        Try
            ' Reading the card (with photo) takes a few seconds: do it in the background so the window stays responsive.
            Dim identity = Await Task.Run(Function() New CardReader(readerName).ReadIdentity())
            If identity Is Nothing Then
                AppLog.Write("ReadIdentity returned nothing (see the EID lines above for the reason)")
                MessageBox.Show("Could not read EID." & vbCrLf & vbCrLf & "Details in the log: " & AppLog.FilePath,
                                "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            IdentityBindingSource.DataSource = identity
            AddressBindingSource.DataSource = identity.Addres
            AppLog.Write($"Identity shown, address: {If(identity.Addres Is Nothing, "missing", "ok")}, " &
                         $"photo: {If(identity.Photo Is Nothing, "missing", identity.Photo.Length & " bytes")}")

            PhotoPictureBox.Image?.Dispose()
            PhotoPictureBox.Image = Nothing
            If identity.Photo IsNot Nothing Then
                ' GDI+ needs the stream as long as the image lives, so keep a copy that does not depend on it.
                Using stream As New IO.MemoryStream(identity.Photo), photo = Image.FromStream(stream)
                    PhotoPictureBox.Image = New Bitmap(photo)
                    AppLog.Write($"Photo decoded: {photo.Width}x{photo.Height}, {photo.RawFormat}")
                End Using
            End If
        Catch ex As Exception
            ShowError("Load identity", ex)
        Finally
            UseWaitCursor = False
            LoadIdentityButton.Enabled = True
        End Try
    End Sub

    Private Shared Sub ShowError(action As String, ex As Exception)
        AppLog.Write($"{action} failed: {ex}")
        MessageBox.Show(ex.Message & vbCrLf & vbCrLf & "Details in the log: " & AppLog.FilePath,
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Sub

End Class
