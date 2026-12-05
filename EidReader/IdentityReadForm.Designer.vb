<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class IdentityReadForm
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(IdentityReadForm))
        Me.Label1 = New System.Windows.Forms.Label()
        Me.ReadersCombo = New System.Windows.Forms.ComboBox()
        Me.LoadReadersButton = New System.Windows.Forms.Button()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.TextBox1 = New System.Windows.Forms.TextBox()
        Me.IdentityBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.TextBox2 = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.TextBox3 = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.TextBox4 = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.TextBox5 = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.TextBox6 = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.TextBox7 = New System.Windows.Forms.TextBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.TextBox8 = New System.Windows.Forms.TextBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.TextBox9 = New System.Windows.Forms.TextBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.TextBox10 = New System.Windows.Forms.TextBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.TextBox11 = New System.Windows.Forms.TextBox()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.TextBox12 = New System.Windows.Forms.TextBox()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.TextBox13 = New System.Windows.Forms.TextBox()
        Me.AddressBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.Label14 = New System.Windows.Forms.Label()
        Me.TextBox14 = New System.Windows.Forms.TextBox()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.TextBox15 = New System.Windows.Forms.TextBox()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.LoadIdentityButton = New System.Windows.Forms.Button()
        Me.PhotoPictureBox = New System.Windows.Forms.PictureBox()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.CardGroupBox = New System.Windows.Forms.GroupBox()
        Me.CardDetailsList = New System.Windows.Forms.ListView()
        Me.FieldColumn = New System.Windows.Forms.ColumnHeader()
        Me.ValueColumn = New System.Windows.Forms.ColumnHeader()
        Me.PinStatusButton = New System.Windows.Forms.Button()
        Me.CertificatesButton = New System.Windows.Forms.Button()
        Me.AutoReadCheckBox = New System.Windows.Forms.CheckBox()
        Me.ExportButton = New System.Windows.Forms.Button()
        Me.CardGroupBox.SuspendLayout()
        CType(Me.IdentityBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AddressBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PhotoPictureBox, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(24, 16)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(36, 13)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Lezer:"
        '
        'ReadersCombo
        '
        Me.ReadersCombo.FormattingEnabled = True
        Me.ReadersCombo.Location = New System.Drawing.Point(88, 16)
        Me.ReadersCombo.Name = "ReadersCombo"
        Me.ReadersCombo.Size = New System.Drawing.Size(432, 21)
        Me.ReadersCombo.TabIndex = 1
        '
        'LoadReadersButton
        '
        Me.LoadReadersButton.Location = New System.Drawing.Point(528, 16)
        Me.LoadReadersButton.Name = "LoadReadersButton"
        Me.LoadReadersButton.Size = New System.Drawing.Size(96, 23)
        Me.LoadReadersButton.TabIndex = 2
        Me.LoadReadersButton.Text = "Load readers"
        Me.LoadReadersButton.UseVisualStyleBackColor = True
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(16, 88)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(67, 13)
        Me.Label2.TabIndex = 3
        Me.Label2.Text = "Cardnumber:"
        '
        'TextBox1
        '
        Me.TextBox1.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.IdentityBindingSource, "CardNumber", True))
        Me.TextBox1.Location = New System.Drawing.Point(104, 88)
        Me.TextBox1.Name = "TextBox1"
        Me.TextBox1.Size = New System.Drawing.Size(152, 20)
        Me.TextBox1.TabIndex = 4
        '
        'IdentityBindingSource
        '
        Me.IdentityBindingSource.DataSource = GetType(Stosan.Smartcard.EID.Identity)
        '
        'TextBox2
        '
        Me.TextBox2.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.IdentityBindingSource, "ChipNumber", True))
        Me.TextBox2.Location = New System.Drawing.Point(104, 120)
        Me.TextBox2.Name = "TextBox2"
        Me.TextBox2.Size = New System.Drawing.Size(152, 20)
        Me.TextBox2.TabIndex = 6
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(16, 120)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(66, 13)
        Me.Label3.TabIndex = 5
        Me.Label3.Text = "Chipnumber:"
        '
        'TextBox3
        '
        Me.TextBox3.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.IdentityBindingSource, "ValidityDateBegin", True))
        Me.TextBox3.Location = New System.Drawing.Point(360, 88)
        Me.TextBox3.Name = "TextBox3"
        Me.TextBox3.Size = New System.Drawing.Size(152, 20)
        Me.TextBox3.TabIndex = 8
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(272, 88)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(56, 13)
        Me.Label4.TabIndex = 7
        Me.Label4.Text = "Valid from:"
        '
        'TextBox4
        '
        Me.TextBox4.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.IdentityBindingSource, "ValidityDateEnd", True))
        Me.TextBox4.Location = New System.Drawing.Point(360, 120)
        Me.TextBox4.Name = "TextBox4"
        Me.TextBox4.Size = New System.Drawing.Size(152, 20)
        Me.TextBox4.TabIndex = 10
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(272, 120)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(45, 13)
        Me.Label5.TabIndex = 9
        Me.Label5.Text = "Valid till:"
        '
        'TextBox5
        '
        Me.TextBox5.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.IdentityBindingSource, "Municipality", True))
        Me.TextBox5.Location = New System.Drawing.Point(104, 168)
        Me.TextBox5.Name = "TextBox5"
        Me.TextBox5.Size = New System.Drawing.Size(152, 20)
        Me.TextBox5.TabIndex = 12
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(16, 168)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(65, 13)
        Me.Label6.TabIndex = 11
        Me.Label6.Text = "Municipality:"
        '
        'TextBox6
        '
        Me.TextBox6.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.IdentityBindingSource, "NationalNumber", True))
        Me.TextBox6.Location = New System.Drawing.Point(104, 200)
        Me.TextBox6.Name = "TextBox6"
        Me.TextBox6.Size = New System.Drawing.Size(152, 20)
        Me.TextBox6.TabIndex = 14
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(16, 200)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(67, 13)
        Me.Label7.TabIndex = 13
        Me.Label7.Text = "National no.:"
        '
        'TextBox7
        '
        Me.TextBox7.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.IdentityBindingSource, "Surname", True))
        Me.TextBox7.Location = New System.Drawing.Point(104, 232)
        Me.TextBox7.Name = "TextBox7"
        Me.TextBox7.Size = New System.Drawing.Size(152, 20)
        Me.TextBox7.TabIndex = 16
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(16, 232)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(52, 13)
        Me.Label8.TabIndex = 15
        Me.Label8.Text = "Surname:"
        '
        'TextBox8
        '
        Me.TextBox8.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.IdentityBindingSource, "FirstName", True))
        Me.TextBox8.Location = New System.Drawing.Point(104, 264)
        Me.TextBox8.Name = "TextBox8"
        Me.TextBox8.Size = New System.Drawing.Size(152, 20)
        Me.TextBox8.TabIndex = 18
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(16, 264)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(55, 13)
        Me.Label9.TabIndex = 17
        Me.Label9.Text = "Firstname:"
        '
        'TextBox9
        '
        Me.TextBox9.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.IdentityBindingSource, "Nationality", True))
        Me.TextBox9.Location = New System.Drawing.Point(104, 296)
        Me.TextBox9.Name = "TextBox9"
        Me.TextBox9.Size = New System.Drawing.Size(152, 20)
        Me.TextBox9.TabIndex = 20
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(16, 296)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(56, 13)
        Me.Label10.TabIndex = 19
        Me.Label10.Text = "Nationality"
        '
        'TextBox10
        '
        Me.TextBox10.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.IdentityBindingSource, "BirthLocation", True))
        Me.TextBox10.Location = New System.Drawing.Point(104, 328)
        Me.TextBox10.Name = "TextBox10"
        Me.TextBox10.Size = New System.Drawing.Size(152, 20)
        Me.TextBox10.TabIndex = 22
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Location = New System.Drawing.Point(16, 328)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(51, 13)
        Me.Label11.TabIndex = 21
        Me.Label11.Text = "Birth loc.:"
        '
        'TextBox11
        '
        Me.TextBox11.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.IdentityBindingSource, "BirthDate", True))
        Me.TextBox11.Location = New System.Drawing.Point(104, 360)
        Me.TextBox11.Name = "TextBox11"
        Me.TextBox11.Size = New System.Drawing.Size(152, 20)
        Me.TextBox11.TabIndex = 24
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Location = New System.Drawing.Point(16, 360)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(49, 13)
        Me.Label12.TabIndex = 23
        Me.Label12.Text = "Birthdate"
        '
        'TextBox12
        '
        Me.TextBox12.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.IdentityBindingSource, "Gender", True))
        Me.TextBox12.Location = New System.Drawing.Point(104, 392)
        Me.TextBox12.Name = "TextBox12"
        Me.TextBox12.Size = New System.Drawing.Size(152, 20)
        Me.TextBox12.TabIndex = 26
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Location = New System.Drawing.Point(16, 392)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(45, 13)
        Me.Label13.TabIndex = 25
        Me.Label13.Text = "Gender:"
        '
        'TextBox13
        '
        Me.TextBox13.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.AddressBindingSource, "Street", True))
        Me.TextBox13.Location = New System.Drawing.Point(360, 168)
        Me.TextBox13.Name = "TextBox13"
        Me.TextBox13.Size = New System.Drawing.Size(152, 20)
        Me.TextBox13.TabIndex = 28
        '
        'AddressBindingSource
        '
        Me.AddressBindingSource.DataSource = GetType(Stosan.Smartcard.EID.Address)
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Location = New System.Drawing.Point(272, 168)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(35, 13)
        Me.Label14.TabIndex = 27
        Me.Label14.Text = "Street:"
        '
        'TextBox14
        '
        Me.TextBox14.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.AddressBindingSource, "Municipality", True))
        Me.TextBox14.Location = New System.Drawing.Point(360, 200)
        Me.TextBox14.Name = "TextBox14"
        Me.TextBox14.Size = New System.Drawing.Size(152, 20)
        Me.TextBox14.TabIndex = 30
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Location = New System.Drawing.Point(272, 200)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(65, 13)
        Me.Label15.TabIndex = 29
        Me.Label15.Text = "Municipality:"
        '
        'TextBox15
        '
        Me.TextBox15.DataBindings.Add(New System.Windows.Forms.Binding("Text", Me.AddressBindingSource, "Zip", True))
        Me.TextBox15.Location = New System.Drawing.Point(360, 232)
        Me.TextBox15.Name = "TextBox15"
        Me.TextBox15.Size = New System.Drawing.Size(152, 20)
        Me.TextBox15.TabIndex = 32
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Location = New System.Drawing.Point(272, 232)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(25, 13)
        Me.Label16.TabIndex = 31
        Me.Label16.Text = "Zip:"
        '
        'LoadIdentityButton
        '
        Me.LoadIdentityButton.Location = New System.Drawing.Point(104, 48)
        Me.LoadIdentityButton.Name = "LoadIdentityButton"
        Me.LoadIdentityButton.Size = New System.Drawing.Size(96, 23)
        Me.LoadIdentityButton.TabIndex = 33
        Me.LoadIdentityButton.Text = "Load Identity"
        Me.LoadIdentityButton.UseVisualStyleBackColor = True
        '
        'PhotoPictureBox
        '
        Me.PhotoPictureBox.Location = New System.Drawing.Point(360, 264)
        Me.PhotoPictureBox.Name = "PhotoPictureBox"
        Me.PhotoPictureBox.Size = New System.Drawing.Size(200, 232)
        Me.PhotoPictureBox.TabIndex = 34
        Me.PhotoPictureBox.TabStop = False
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Location = New System.Drawing.Point(272, 264)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(38, 13)
        Me.Label17.TabIndex = 35
        Me.Label17.Text = "Photo:"
        '
        'CardGroupBox
        '
        Me.CardGroupBox.Controls.Add(Me.CardDetailsList)
        Me.CardGroupBox.Controls.Add(Me.PinStatusButton)
        Me.CardGroupBox.Controls.Add(Me.CertificatesButton)
        Me.CardGroupBox.Location = New System.Drawing.Point(576, 80)
        Me.CardGroupBox.Name = "CardGroupBox"
        Me.CardGroupBox.Size = New System.Drawing.Size(296, 416)
        Me.CardGroupBox.TabIndex = 36
        Me.CardGroupBox.TabStop = False
        Me.CardGroupBox.Text = "Card"
        '
        'CardDetailsList
        '
        Me.CardDetailsList.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.FieldColumn, Me.ValueColumn})
        Me.CardDetailsList.FullRowSelect = True
        Me.CardDetailsList.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable
        Me.CardDetailsList.Location = New System.Drawing.Point(8, 20)
        Me.CardDetailsList.Name = "CardDetailsList"
        Me.CardDetailsList.Size = New System.Drawing.Size(280, 352)
        Me.CardDetailsList.TabIndex = 0
        Me.CardDetailsList.UseCompatibleStateImageBehavior = False
        Me.CardDetailsList.View = System.Windows.Forms.View.Details
        '
        'FieldColumn
        '
        Me.FieldColumn.Text = "Field"
        Me.FieldColumn.Width = 110
        '
        'ValueColumn
        '
        Me.ValueColumn.Text = "Value"
        Me.ValueColumn.Width = 160
        '
        'PinStatusButton
        '
        Me.PinStatusButton.Location = New System.Drawing.Point(8, 380)
        Me.PinStatusButton.Name = "PinStatusButton"
        Me.PinStatusButton.Size = New System.Drawing.Size(120, 23)
        Me.PinStatusButton.TabIndex = 1
        Me.PinStatusButton.Text = "Check PIN tries"
        Me.PinStatusButton.UseVisualStyleBackColor = True
        '
        'CertificatesButton
        '
        Me.CertificatesButton.Location = New System.Drawing.Point(136, 380)
        Me.CertificatesButton.Name = "CertificatesButton"
        Me.CertificatesButton.Size = New System.Drawing.Size(120, 23)
        Me.CertificatesButton.TabIndex = 2
        Me.CertificatesButton.Text = "Certificates..."
        Me.CertificatesButton.UseVisualStyleBackColor = True
        '
        'AutoReadCheckBox
        '
        Me.AutoReadCheckBox.AutoSize = True
        Me.AutoReadCheckBox.Checked = True
        Me.AutoReadCheckBox.CheckState = System.Windows.Forms.CheckState.Checked
        Me.AutoReadCheckBox.Location = New System.Drawing.Point(216, 52)
        Me.AutoReadCheckBox.Name = "AutoReadCheckBox"
        Me.AutoReadCheckBox.Size = New System.Drawing.Size(196, 17)
        Me.AutoReadCheckBox.TabIndex = 34
        Me.AutoReadCheckBox.Text = "Read automatically on card insert"
        Me.AutoReadCheckBox.UseVisualStyleBackColor = True
        '
        'ExportButton
        '
        Me.ExportButton.Location = New System.Drawing.Point(424, 48)
        Me.ExportButton.Name = "ExportButton"
        Me.ExportButton.Size = New System.Drawing.Size(96, 23)
        Me.ExportButton.TabIndex = 37
        Me.ExportButton.Text = "Export..."
        Me.ExportButton.UseVisualStyleBackColor = True
        '
        'IdentityReadForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(884, 511)
        Me.Controls.Add(Me.CardGroupBox)
        Me.Controls.Add(Me.AutoReadCheckBox)
        Me.Controls.Add(Me.ExportButton)
        Me.Controls.Add(Me.Label17)
        Me.Controls.Add(Me.PhotoPictureBox)
        Me.Controls.Add(Me.LoadIdentityButton)
        Me.Controls.Add(Me.TextBox15)
        Me.Controls.Add(Me.Label16)
        Me.Controls.Add(Me.TextBox14)
        Me.Controls.Add(Me.Label15)
        Me.Controls.Add(Me.TextBox13)
        Me.Controls.Add(Me.Label14)
        Me.Controls.Add(Me.TextBox12)
        Me.Controls.Add(Me.Label13)
        Me.Controls.Add(Me.TextBox11)
        Me.Controls.Add(Me.Label12)
        Me.Controls.Add(Me.TextBox10)
        Me.Controls.Add(Me.Label11)
        Me.Controls.Add(Me.TextBox9)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.TextBox8)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.TextBox7)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.TextBox6)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.TextBox5)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.TextBox4)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.TextBox3)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.TextBox2)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.TextBox1)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.LoadReadersButton)
        Me.Controls.Add(Me.ReadersCombo)
        Me.Controls.Add(Me.Label1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "IdentityReadForm"
        Me.Text = "Eid uitlezen"
        CType(Me.IdentityBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AddressBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PhotoPictureBox, System.ComponentModel.ISupportInitialize).EndInit()
        Me.CardGroupBox.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout

End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents ReadersCombo As ComboBox
    Friend WithEvents LoadReadersButton As Button
    Friend WithEvents IdentityBindingSource As BindingSource
    Friend WithEvents Label2 As Label
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents TextBox2 As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents TextBox3 As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents TextBox4 As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents TextBox5 As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents TextBox6 As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents TextBox7 As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents TextBox8 As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents TextBox9 As TextBox
    Friend WithEvents Label10 As Label
    Friend WithEvents TextBox10 As TextBox
    Friend WithEvents Label11 As Label
    Friend WithEvents TextBox11 As TextBox
    Friend WithEvents Label12 As Label
    Friend WithEvents TextBox12 As TextBox
    Friend WithEvents Label13 As Label
    Friend WithEvents TextBox13 As TextBox
    Friend WithEvents Label14 As Label
    Friend WithEvents AddressBindingSource As BindingSource
    Friend WithEvents TextBox14 As TextBox
    Friend WithEvents Label15 As Label
    Friend WithEvents TextBox15 As TextBox
    Friend WithEvents Label16 As Label
    Friend WithEvents LoadIdentityButton As Button
    Friend WithEvents PhotoPictureBox As PictureBox
    Friend WithEvents Label17 As Label
    Friend WithEvents CardGroupBox As GroupBox
    Friend WithEvents CardDetailsList As ListView
    Friend WithEvents FieldColumn As ColumnHeader
    Friend WithEvents ValueColumn As ColumnHeader
    Friend WithEvents PinStatusButton As Button
    Friend WithEvents CertificatesButton As Button
    Friend WithEvents AutoReadCheckBox As CheckBox
    Friend WithEvents ExportButton As Button
End Class
