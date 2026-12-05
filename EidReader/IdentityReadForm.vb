' "EidReader" is also the name of this app's namespace, hence the alias.
Imports CardReader = Stosan.Smartcard.EID.EidReader
Imports Stosan.Smartcard.EID
Imports System.Runtime.InteropServices
Imports System.Security.Cryptography.X509Certificates
Imports Stosan.Smartcard

Public Class IdentityReadForm

    Private _monitor As CardMonitor
    Private _reading As Boolean
    Private _certificates As EidCertificates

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

        ' Fill the reader list right away, so automatic reading can start without a click.
        LoadReaders()
    End Sub

    Private Sub IdentityReadForm_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        StopMonitor()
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
        LoadReaders()
    End Sub

    Private Sub LoadReaders()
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

        AppLog.Write($"Load identity clicked, reader: {ReadersCombo.Text}")
        Await ReadCardAsync(ReadersCombo.Text, showWarnings:=True)
    End Sub

    ''' <summary>Reads identity, address, photo and the RRN signatures, and shows them.</summary>
    Private Async Function ReadCardAsync(readerName As String, showWarnings As Boolean) As Task
        If _reading Then Return
        _reading = True
        LoadIdentityButton.Enabled = False
        UseWaitCursor = True
        Try
            ' Reading the card (with photo) takes a few seconds: do it in the background so the window stays responsive.
            Dim identity = Await Task.Run(Function() New CardReader(readerName).ReadIdentity())
            If identity Is Nothing Then
                AppLog.Write("ReadIdentity returned nothing (see the EID lines above for the reason)")
                If showWarnings Then
                    MessageBox.Show("Could not read EID." & vbCrLf & vbCrLf & "Details in the log: " & AppLog.FilePath,
                                    "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
                Return
            End If

            IdentityBindingSource.DataSource = identity
            AddressBindingSource.DataSource = identity.Address
            AppLog.Write($"Identity shown, address: {If(identity.Address Is Nothing, "missing", "ok")}, " &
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
            ' A card pulled out halfway is no reason for a message box when reading automatically.
            If showWarnings Then ShowError("Load identity", ex) Else AppLog.Write($"Automatic read failed: {ex.Message}")
        Finally
            UseWaitCursor = False
            LoadIdentityButton.Enabled = True
            _reading = False
        End Try
    End Function

    Private Sub AutoReadCheckBox_CheckedChanged(sender As Object, e As EventArgs) Handles AutoReadCheckBox.CheckedChanged
        AppLog.Write($"Automatic reading {If(AutoReadCheckBox.Checked, "on", "off")}")
        RestartMonitor()
    End Sub

    Private Sub ReadersCombo_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ReadersCombo.SelectedIndexChanged
        RestartMonitor()
    End Sub

    ''' <summary>Watches the selected reader when automatic reading is on.</summary>
    Private Sub RestartMonitor()
        StopMonitor()
        If Not AutoReadCheckBox.Checked OrElse String.IsNullOrWhiteSpace(ReadersCombo.Text) Then Return
        ' Made on the UI thread: the events then arrive on the UI thread too.
        _monitor = New CardMonitor(ReadersCombo.Text)
        AddHandler _monitor.CardInserted, AddressOf Monitor_CardInserted
        AddHandler _monitor.CardRemoved, AddressOf Monitor_CardRemoved
        _monitor.Start()
    End Sub

    Private Sub StopMonitor()
        If _monitor Is Nothing Then Return
        RemoveHandler _monitor.CardInserted, AddressOf Monitor_CardInserted
        RemoveHandler _monitor.CardRemoved, AddressOf Monitor_CardRemoved
        _monitor.Dispose()
        _monitor = Nothing
    End Sub

    Private Async Sub Monitor_CardInserted(sender As Object, readerName As String)
        AppLog.Write("Card inserted: reading automatically")
        Await ReadCardAsync(readerName, showWarnings:=False)
    End Sub

    Private Sub Monitor_CardRemoved(sender As Object, readerName As String)
        AppLog.Write("Card removed: clearing the window")
        ClearCard()
    End Sub

    ''' <summary>Empties all fields, so no personal data stays on screen once the card is out.</summary>
    Private Sub ClearCard()
        IdentityBindingSource.DataSource = GetType(Identity)
        AddressBindingSource.DataSource = GetType(Address)
        PhotoPictureBox.Image?.Dispose()
        PhotoPictureBox.Image = Nothing
        CardDetailsList.Items.Clear()
        DisposeCertificates()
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

            Dim signature = identity.Signature
            If signature IsNot Nothing Then
                SetDetail("RRN signature", SignatureText(signature), SignatureColor(signature))
                SetDetail("RRN certificate", signature.ChainText,
                          If(signature.ChainValid = True, Drawing.Color.Green, Drawing.Color.Red))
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

    Private Async Sub CertificatesButton_Click(sender As Object, e As EventArgs) Handles CertificatesButton.Click
        If String.IsNullOrWhiteSpace(ReadersCombo.Text) Then
            MessageBox.Show("Please select the reader first", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim readerName = ReadersCombo.Text
        AppLog.Write($"Certificates clicked, reader: {readerName}")
        CertificatesButton.Enabled = False
        UseWaitCursor = True
        Try
            Dim certificates = Await Task.Run(Function() New CardReader(readerName).ReadCertificates())
            If certificates Is Nothing Then
                MessageBox.Show("Could not read the card." & vbCrLf & vbCrLf & "Details in the log: " & AppLog.FilePath,
                                "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
            DisposeCertificates()
            _certificates = certificates

            ' One row per certificate with its validity, and a menu to open it in the Windows certificate window.
            Dim menu As New ContextMenuStrip()
            For Each entry In certificates.All()
                Dim certificate = entry.Certificate
                If certificate Is Nothing Then
                    SetDetail($"Cert: {entry.Name}", "not on the card", SystemColors.GrayText)
                    Continue For
                End If
                Dim expired = certificate.NotAfter < Date.Now
                SetDetail($"Cert: {entry.Name}", $"valid until {certificate.NotAfter:d}{If(expired, " (expired)", "")}",
                          If(expired, Drawing.Color.Red, SystemColors.WindowText))
                menu.Items.Add($"{entry.Name}...", Nothing, Sub() ShowCertificate(certificate))
            Next
            FitDetailColumns()
            If menu.Items.Count > 0 Then
                AddHandler menu.Closed, Sub() BeginInvoke(Sub() menu.Dispose())
                menu.Show(CertificatesButton, New Point(0, CertificatesButton.Height))
            End If
        Catch ex As Exception
            ShowError("Certificates", ex)
        Finally
            UseWaitCursor = False
            CertificatesButton.Enabled = True
        End Try
    End Sub

    Private Sub DisposeCertificates()
        If _certificates Is Nothing Then Return
        For Each entry In _certificates.All()
            entry.Certificate?.Dispose()
        Next
        _certificates = Nothing
    End Sub

    ' The certificate window of Windows (X509Certificate2UI does not exist in .NET Core and later).
    <DllImport("cryptui.dll", CharSet:=CharSet.Unicode, SetLastError:=True)>
    Private Shared Function CryptUIDlgViewContext(dwContextType As Integer, pvContext As IntPtr, hwnd As IntPtr,
                                                  pwszTitle As String, dwFlags As Integer, pvReserved As IntPtr) As Boolean
    End Function

    Private Sub ShowCertificate(certificate As X509Certificate2)
        Const CERT_STORE_CERTIFICATE_CONTEXT = 1
        If Not CryptUIDlgViewContext(CERT_STORE_CERTIFICATE_CONTEXT, certificate.Handle, Handle, Nothing, 0, IntPtr.Zero) Then
            Dim errorCode = Marshal.GetLastWin32Error()
            ' 1223 = ERROR_CANCELLED: the window was closed, that is fine.
            If errorCode <> 1223 AndAlso errorCode <> 0 Then
                AppLog.Write($"Certificate window failed: Win32 error {errorCode}")
            End If
        End If
    End Sub

    Private Shared Function SignatureText(signature As RrnSignatureCheck) As String
        If signature.IdentityValid Is Nothing Then Return "not checked"
        Dim identityOk = signature.IdentityValid = True
        Dim addressOk = signature.AddressValid = True
        If identityOk AndAlso addressOk Then Return $"OK, identity + address ({signature.Algorithm})"
        Return $"identity {If(identityOk, "OK", "INVALID")}, address {If(addressOk, "OK", If(signature.AddressValid Is Nothing, "not checked", "INVALID"))}"
    End Function

    Private Shared Function SignatureColor(signature As RrnSignatureCheck) As Color
        If signature.IdentityValid Is Nothing Then Return SystemColors.GrayText
        Return If(signature.IdentityValid = True AndAlso signature.AddressValid = True, Drawing.Color.Green, Drawing.Color.Red)
    End Function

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
