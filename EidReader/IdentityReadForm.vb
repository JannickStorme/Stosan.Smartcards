' "EidReader" is also the name of this app's namespace, hence the alias.
Imports CardReader = Stosan.Smartcard.EID.EidReader

Public Class IdentityReadForm

    Private Sub LoadReadersButton_Click(sender As Object, e As EventArgs) Handles LoadReadersButton.Click
        Try
            Dim readers = CardReader.EnumSmartCardReaders()
            ReadersCombo.Items.Clear()
            ReadersCombo.Items.AddRange(readers.ToArray())
            If readers.Any() Then
                ReadersCombo.SelectedIndex = 0
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Async Sub LoadIdentityButton_Click(sender As Object, e As EventArgs) Handles LoadIdentityButton.Click
        If String.IsNullOrWhiteSpace(ReadersCombo.Text) Then
            MessageBox.Show("Please select the reader first", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim readerName = ReadersCombo.Text
        LoadIdentityButton.Enabled = False
        UseWaitCursor = True
        Try
            ' Reading the card (with photo) takes a few seconds: do it in the background so the window stays responsive.
            Dim identity = Await Task.Run(Function() New CardReader(readerName).ReadIdentity())
            If identity Is Nothing Then
                MessageBox.Show("Could not read EID", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            IdentityBindingSource.DataSource = identity
            AddressBindingSource.DataSource = identity.Addres

            PhotoPictureBox.Image?.Dispose()
            PhotoPictureBox.Image = Nothing
            If identity.Photo IsNot Nothing Then
                ' GDI+ needs the stream as long as the image lives, so keep a copy that does not depend on it.
                Using stream As New IO.MemoryStream(identity.Photo), photo = Image.FromStream(stream)
                    PhotoPictureBox.Image = New Bitmap(photo)
                End Using
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            UseWaitCursor = False
            LoadIdentityButton.Enabled = True
        End Try
    End Sub

End Class
