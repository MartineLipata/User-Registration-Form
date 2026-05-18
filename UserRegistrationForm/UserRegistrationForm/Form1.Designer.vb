<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        lblTitle = New Label()
        lblFullName = New Label()
        lblEmail = New Label()
        lblPassword = New Label()
        lblCountry = New Label()
        txtFullName = New TextBox()
        txtEmail = New TextBox()
        txtPassword = New TextBox()
        cmbCountry = New ComboBox()
        grpGender = New GroupBox()
        radMale = New RadioButton()
        radFemale = New RadioButton()
        radOther = New RadioButton()
        chkTerms = New CheckBox()
        btnSubmit = New Button()
        ErrorProvider1 = New ErrorProvider(components)
        grpGender.SuspendLayout()
        CType(ErrorProvider1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' lblTitle
        ' 
        lblTitle.AutoSize = True
        lblTitle.Location = New Point(278, 9)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(150, 15)
        lblTitle.TabIndex = 0
        lblTitle.Text = "USER REGISTRATION FORM"
        ' 
        ' lblFullName
        ' 
        lblFullName.AutoSize = True
        lblFullName.Location = New Point(86, 61)
        lblFullName.Name = "lblFullName"
        lblFullName.Size = New Size(61, 15)
        lblFullName.TabIndex = 1
        lblFullName.Text = "Full Name"
        ' 
        ' lblEmail
        ' 
        lblEmail.AutoSize = True
        lblEmail.Location = New Point(86, 101)
        lblEmail.Name = "lblEmail"
        lblEmail.Size = New Size(36, 15)
        lblEmail.TabIndex = 2
        lblEmail.Text = "Email"
        ' 
        ' lblPassword
        ' 
        lblPassword.AutoSize = True
        lblPassword.Location = New Point(86, 141)
        lblPassword.Name = "lblPassword"
        lblPassword.Size = New Size(57, 15)
        lblPassword.TabIndex = 3
        lblPassword.Text = "Password"
        ' 
        ' lblCountry
        ' 
        lblCountry.AutoSize = True
        lblCountry.Location = New Point(86, 181)
        lblCountry.Name = "lblCountry"
        lblCountry.Size = New Size(50, 15)
        lblCountry.TabIndex = 4
        lblCountry.Text = "Country"
        ' 
        ' txtFullName
        ' 
        txtFullName.Location = New Point(153, 58)
        txtFullName.Name = "txtFullName"
        txtFullName.Size = New Size(100, 23)
        txtFullName.TabIndex = 5
        ' 
        ' txtEmail
        ' 
        txtEmail.Location = New Point(153, 98)
        txtEmail.Name = "txtEmail"
        txtEmail.Size = New Size(100, 23)
        txtEmail.TabIndex = 6
        ' 
        ' txtPassword
        ' 
        txtPassword.Location = New Point(153, 138)
        txtPassword.Name = "txtPassword"
        txtPassword.PasswordChar = "*"c
        txtPassword.Size = New Size(100, 23)
        txtPassword.TabIndex = 7
        ' 
        ' cmbCountry
        ' 
        cmbCountry.DropDownStyle = ComboBoxStyle.DropDownList
        cmbCountry.FormattingEnabled = True
        cmbCountry.Location = New Point(153, 178)
        cmbCountry.Name = "cmbCountry"
        cmbCountry.Size = New Size(155, 23)
        cmbCountry.TabIndex = 8
        ' 
        ' grpGender
        ' 
        grpGender.Controls.Add(radMale)
        grpGender.Controls.Add(radFemale)
        grpGender.Controls.Add(radOther)
        grpGender.Location = New Point(86, 231)
        grpGender.Name = "grpGender"
        grpGender.Size = New Size(222, 131)
        grpGender.TabIndex = 9
        grpGender.TabStop = False
        grpGender.Text = "Gender:"
        ' 
        ' radMale
        ' 
        radMale.AutoSize = True
        radMale.Location = New Point(30, 22)
        radMale.Name = "radMale"
        radMale.Size = New Size(51, 19)
        radMale.TabIndex = 10
        radMale.TabStop = True
        radMale.Text = "Male"
        radMale.UseVisualStyleBackColor = True
        ' 
        ' radFemale
        ' 
        radFemale.AutoSize = True
        radFemale.Location = New Point(30, 59)
        radFemale.Name = "radFemale"
        radFemale.Size = New Size(63, 19)
        radFemale.TabIndex = 11
        radFemale.TabStop = True
        radFemale.Text = "Female"
        radFemale.UseVisualStyleBackColor = True
        ' 
        ' radOther
        ' 
        radOther.AutoSize = True
        radOther.Location = New Point(30, 94)
        radOther.Name = "radOther"
        radOther.Size = New Size(55, 19)
        radOther.TabIndex = 12
        radOther.TabStop = True
        radOther.Text = "Other"
        radOther.UseVisualStyleBackColor = True
        ' 
        ' chkTerms
        ' 
        chkTerms.AutoSize = True
        chkTerms.Location = New Point(86, 368)
        chkTerms.Name = "chkTerms"
        chkTerms.Size = New Size(213, 19)
        chkTerms.TabIndex = 10
        chkTerms.Text = "I agree to the Terms and Conditions"
        chkTerms.UseVisualStyleBackColor = True
        ' 
        ' btnSubmit
        ' 
        btnSubmit.BackColor = Color.Lime
        btnSubmit.ForeColor = Color.Black
        btnSubmit.Location = New Point(316, 392)
        btnSubmit.Name = "btnSubmit"
        btnSubmit.Size = New Size(75, 23)
        btnSubmit.TabIndex = 11
        btnSubmit.Text = "SUBMIT"
        btnSubmit.UseVisualStyleBackColor = False
        ' 
        ' ErrorProvider1
        ' 
        ErrorProvider1.ContainerControl = Me
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(btnSubmit)
        Controls.Add(chkTerms)
        Controls.Add(grpGender)
        Controls.Add(cmbCountry)
        Controls.Add(txtPassword)
        Controls.Add(txtEmail)
        Controls.Add(txtFullName)
        Controls.Add(lblCountry)
        Controls.Add(lblPassword)
        Controls.Add(lblEmail)
        Controls.Add(lblFullName)
        Controls.Add(lblTitle)
        Name = "Form1"
        Text = "Form1"
        grpGender.ResumeLayout(False)
        grpGender.PerformLayout()
        CType(ErrorProvider1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblTitle As Label
    Friend WithEvents lblFullName As Label
    Friend WithEvents lblEmail As Label
    Friend WithEvents lblPassword As Label
    Friend WithEvents lblCountry As Label
    Friend WithEvents txtFullName As TextBox
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents cmbCountry As ComboBox
    Friend WithEvents grpGender As GroupBox
    Friend WithEvents radFemale As RadioButton
    Friend WithEvents radOther As RadioButton
    Friend WithEvents radMale As RadioButton
    Friend WithEvents chkTerms As CheckBox
    Friend WithEvents btnSubmit As Button
    Friend WithEvents ErrorProvider1 As ErrorProvider

End Class
