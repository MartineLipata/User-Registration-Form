Public Class Form1

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        cmbCountry.Items.Add("Philippines")
        cmbCountry.Items.Add("USA")
        cmbCountry.Items.Add("Japan")
        cmbCountry.Items.Add("Canada")
        cmbCountry.Items.Add("Australia")

        cmbCountry.SelectedIndex = -1

    End Sub

    Private Function ValidateInputs() As Boolean

        Dim valid As Boolean = True

        ErrorProvider1.Clear()

        If txtFullName.Text.Trim() = "" Then
            ErrorProvider1.SetError(txtFullName, "Required")
            valid = False
        End If

        If txtEmail.Text.Trim() = "" Then
            ErrorProvider1.SetError(txtEmail, "Required")
            valid = False
        End If

        If txtPassword.Text.Trim() = "" Then
            ErrorProvider1.SetError(txtPassword, "Required")
            valid = False
        End If

        If cmbCountry.SelectedIndex = -1 Then
            ErrorProvider1.SetError(cmbCountry, "Select country")
            valid = False
        End If

        If Not radMale.Checked And
           Not radFemale.Checked And
           Not radOther.Checked Then

            ErrorProvider1.SetError(radOther, "Select gender")
            valid = False
        End If

        If Not chkTerms.Checked Then
            ErrorProvider1.SetError(chkTerms, "Required")
            valid = False
        End If

        Return valid

    End Function

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click

        If ValidateInputs() Then

            Dim gender As String = ""

            If radMale.Checked Then
                gender = "Male"
            ElseIf radFemale.Checked Then
                gender = "Female"
            Else
                gender = "Other"
            End If

            MessageBox.Show(
                "Registration Successful!" & vbCrLf &
                "Name: " & txtFullName.Text & vbCrLf &
                "Email: " & txtEmail.Text & vbCrLf &
                "Country: " & cmbCountry.Text & vbCrLf &
                "Gender: " & gender
            )

        End If

    End Sub

End Class