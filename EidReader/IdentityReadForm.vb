' "EidReader" is also the name of this app's namespace, hence the alias.
Imports CardReader = Stosan.Smartcard.EID.EidReader
Imports Stosan.Smartcard.EID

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

            ShowCardDetails(identity)
        Catch ex As Exception
            ShowError("Load identity", ex)
        Finally
            UseWaitCursor = False
            LoadIdentityButton.Enabled = True
        End Try
    End Sub

    Private Async Sub PinStatusButton_Click(sender As Object, e As EventArgs) Handles PinStatusButton.Click
        If String.IsNullOrWhiteSpace(ReadersCombo.Text) Then
            MessageBox.Show("Please select the reader first", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim readerName = ReadersCombo.Text
        AppLog.Write($"Check PIN tries clicked, reader: {readerName}")
        PinStatusButton.Enabled = False
        UseWaitCursor = True
        Try
            ' No PIN is sent; the library picks a command that does not lower the counter (see EidReader.ReadPinStatus).
            Dim status = Await Task.Run(Function() New CardReader(readerName).ReadPinStatus())
            If status Is Nothing Then
                MessageBox.Show("Could not read the card." & vbCrLf & vbCrLf & "Details in the log: " & AppLog.FilePath,
                                "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim color = If(status.Blocked, Drawing.Color.Red,
                           If(status.TriesLeft.HasValue AndAlso status.TriesLeft.Value < 3, Drawing.Color.DarkOrange, SystemColors.WindowText))
            SetDetail("PIN", status.ToString(), color)
            FitDetailColumns()
        Catch ex As Exception
            ShowError("Check PIN tries", ex)
        Finally
            UseWaitCursor = False
            PinStatusButton.Enabled = True
        End Try
    End Sub

    ''' <summary>Fills the Card list: extra identity fields, photo check and the card data.</summary>
    Private Sub ShowCardDetails(identity As Identity)
        CardDetailsList.BeginUpdate()
        Try
            CardDetailsList.Items.Clear()
            SetDetail("Third name initial", identity.ThirdFirstNameInitial)
            SetDetail("Noble condition", identity.NobleCondition)
            SetDetail("Document type", identity.DocumentTypeText)
            SetDetail("Special status", identity.SpecialStatusText)

            If identity.PhotoVerified Is Nothing Then
                SetDetail("Photo check", "not checked")
            ElseIf identity.PhotoVerified.Value Then
                SetDetail("Photo check", $"OK ({HashName(identity.PhotoHash)} matches)", Drawing.Color.Green)
            Else
                SetDetail("Photo check", $"DOES NOT MATCH ({HashName(identity.PhotoHash)})", Drawing.Color.Red)
            End If

            Dim card = identity.Card
            If card IsNot Nothing Then
                SetDetail("Applet version", card.AppletVersionText)
                SetDetail("Life cycle", card.LifeCycleText)
                SetDetail("Global OS version", $"0x{card.GlobalOsVersion:X4}")
                SetDetail("ATR", card.Atr)
            End If

            SetDetail("PIN", "click 'Check PIN tries'", SystemColors.GrayText)
        Finally
            CardDetailsList.EndUpdate()
        End Try
        FitDetailColumns()
    End Sub

    ''' <summary>Column widths in the designer do not follow the DPI: size them to their content (-1) and the rest (-2).</summary>
    Private Sub FitDetailColumns()
        FieldColumn.Width = -1
        ValueColumn.Width = -2
    End Sub

    ''' <summary>Adds a row to the Card list, or changes it when a row with that name is already there.</summary>
    Private Sub SetDetail(field As String, value As String, Optional color As Color = Nothing)
        Dim item = CardDetailsList.Items.Cast(Of ListViewItem)().FirstOrDefault(Function(i) i.Text = field)
        If item Is Nothing Then
            item = CardDetailsList.Items.Add(field)
            item.SubItems.Add("")
            item.UseItemStyleForSubItems = False
        End If
        item.SubItems(1).Text = If(String.IsNullOrEmpty(value), "-", value)
        item.SubItems(1).ForeColor = If(color.IsEmpty, SystemColors.WindowText, color)
    End Sub

    Private Shared Function HashName(hash As Byte()) As String
        If hash Is Nothing Then Return "hash"
        Select Case hash.Length
            Case 20 : Return "SHA-1"
            Case 32 : Return "SHA-256"
            Case 48 : Return "SHA-384"
            Case Else : Return "hash"
        End Select
    End Function

    Private Shared Sub ShowError(action As String, ex As Exception)
        AppLog.Write($"{action} failed: {ex}")
        MessageBox.Show(ex.Message & vbCrLf & vbCrLf & "Details in the log: " & AppLog.FilePath,
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Sub

End Class
