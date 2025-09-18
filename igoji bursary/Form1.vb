Public Class Form1
    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles lbBursaryApplicationForm.Click

    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click


        Dim firstName As String = txtFirstName.Text.Trim()
        Dim middleName As String = txtMiddleName.Text.Trim()
        Dim lastName As String = txtLastName.Text.Trim()
        Dim admissionNumber As String = txtAdmNo.Text.Trim()
        Dim dateOfBirth As String = txtDOB.Text.Trim()
        Dim gender As String = cbGender.SelectedItem.ToString()

        ' Capture Contact Details
        Dim phoneNumber As String = txtPhoneNumber.Text.Trim()
        Dim emailAddress As String = txtEmail.Text.Trim()
        Dim locationAddress As String = txtLocationAddress.Text.Trim()

        ' Capture Parent/Guardian Details
        Dim parentGuardian As String = cbParent.SelectedItem.ToString()
        Dim parentId As String = txtIdNumber.Text.Trim()
        Dim parentFirstName As String = txtParentFirstName.Text.Trim()
        Dim parentLastName As String = txtParentLastName.Text.Trim()
        Dim parentPhone As String = txtParentPhoneNumber.Text.Trim()

        ' Capture Institution Details
        Dim institutionName As String = txtInstitutionName.Text.Trim()
        Dim courseOfStudy As String = txtCourse.Text.Trim()
        Dim yearOfStudy As String = txtYearOfStudy.Text.Trim()
        ' Capture Financial Details
        Dim feesPaid As String = txtFees.Text.Trim()
        Dim totalFees As String = txtFees.Text.Trim()


    End Sub
End Class
