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
        lbBursaryApplicationForm = New Label()
        lbFirstName = New Label()
        txtFirstName = New TextBox()
        lbMiddleName = New Label()
        txtMiddleName = New TextBox()
        lbLastName = New Label()
        txtLastName = New TextBox()
        lbAdimNo = New Label()
        txtAdmNo = New TextBox()
        lbDOB = New Label()
        txtDOB = New TextBox()
        lbStudentDetails = New Label()
        lbContactDetails = New Label()
        lbPhoneNumber = New Label()
        txtPhoneNumber = New TextBox()
        lbEmail = New Label()
        txtEmail = New TextBox()
        lbLocation = New Label()
        txtLocationAddress = New TextBox()
        lbInstitutionName = New Label()
        lbInstitution = New Label()
        txtInstitutionName = New TextBox()
        lbCourseOfStudy = New Label()
        txtCourse = New TextBox()
        Label1 = New Label()
        lbYearOfStudy = New Label()
        txtYearOfStudy = New TextBox()
        lbFinancialDetails = New Label()
        txtFees = New TextBox()
        lbFees = New Label()
        lbTotalFees = New Label()
        txtTotalFees = New TextBox()
        Label2 = New Label()
        Label3 = New Label()
        lbIdNumber = New Label()
        txtIdNumber = New TextBox()
        lbParentFirstName = New Label()
        lbParentLastName = New Label()
        txtParentFirstName = New TextBox()
        txtParentLastName = New TextBox()
        lbGender = New Label()
        cbGender = New ComboBox()
        cbParent = New ComboBox()
        btnSave = New Button()
        Label4 = New Label()
        txtParentPhoneNumber = New TextBox()
        SuspendLayout()
        ' 
        ' lbBursaryApplicationForm
        ' 
        lbBursaryApplicationForm.AutoSize = True
        lbBursaryApplicationForm.Font = New Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lbBursaryApplicationForm.Location = New Point(286, 22)
        lbBursaryApplicationForm.Name = "lbBursaryApplicationForm"
        lbBursaryApplicationForm.Size = New Size(240, 25)
        lbBursaryApplicationForm.TabIndex = 0
        lbBursaryApplicationForm.Text = "Bursary Application Form"
        ' 
        ' lbFirstName
        ' 
        lbFirstName.AutoSize = True
        lbFirstName.Location = New Point(80, 95)
        lbFirstName.Name = "lbFirstName"
        lbFirstName.Size = New Size(64, 15)
        lbFirstName.TabIndex = 1
        lbFirstName.Text = "First Name"
        ' 
        ' txtFirstName
        ' 
        txtFirstName.Location = New Point(201, 91)
        txtFirstName.Name = "txtFirstName"
        txtFirstName.Size = New Size(160, 23)
        txtFirstName.TabIndex = 2
        ' 
        ' lbMiddleName
        ' 
        lbMiddleName.AutoSize = True
        lbMiddleName.Location = New Point(80, 126)
        lbMiddleName.Name = "lbMiddleName"
        lbMiddleName.Size = New Size(79, 15)
        lbMiddleName.TabIndex = 3
        lbMiddleName.Text = "Middle Name"
        ' 
        ' txtMiddleName
        ' 
        txtMiddleName.Location = New Point(201, 128)
        txtMiddleName.Name = "txtMiddleName"
        txtMiddleName.Size = New Size(160, 23)
        txtMiddleName.TabIndex = 4
        ' 
        ' lbLastName
        ' 
        lbLastName.AutoSize = True
        lbLastName.Location = New Point(81, 160)
        lbLastName.Name = "lbLastName"
        lbLastName.Size = New Size(63, 15)
        lbLastName.TabIndex = 5
        lbLastName.Text = "Last Name"
        ' 
        ' txtLastName
        ' 
        txtLastName.Location = New Point(201, 160)
        txtLastName.Name = "txtLastName"
        txtLastName.Size = New Size(160, 23)
        txtLastName.TabIndex = 6
        ' 
        ' lbAdimNo
        ' 
        lbAdimNo.AutoSize = True
        lbAdimNo.Location = New Point(81, 192)
        lbAdimNo.Name = "lbAdimNo"
        lbAdimNo.Size = New Size(110, 15)
        lbAdimNo.TabIndex = 7
        lbAdimNo.Text = "Admission Number"
        ' 
        ' txtAdmNo
        ' 
        txtAdmNo.Location = New Point(201, 192)
        txtAdmNo.Name = "txtAdmNo"
        txtAdmNo.Size = New Size(100, 23)
        txtAdmNo.TabIndex = 8
        ' 
        ' lbDOB
        ' 
        lbDOB.AutoSize = True
        lbDOB.Location = New Point(81, 229)
        lbDOB.Name = "lbDOB"
        lbDOB.Size = New Size(75, 15)
        lbDOB.TabIndex = 9
        lbDOB.Text = "Date Of Birth"
        ' 
        ' txtDOB
        ' 
        txtDOB.Location = New Point(201, 229)
        txtDOB.Name = "txtDOB"
        txtDOB.Size = New Size(100, 23)
        txtDOB.TabIndex = 10
        ' 
        ' lbStudentDetails
        ' 
        lbStudentDetails.AutoSize = True
        lbStudentDetails.Location = New Point(155, 56)
        lbStudentDetails.Name = "lbStudentDetails"
        lbStudentDetails.Size = New Size(86, 15)
        lbStudentDetails.TabIndex = 11
        lbStudentDetails.Text = "Student Details"
        ' 
        ' lbContactDetails
        ' 
        lbContactDetails.AutoSize = True
        lbContactDetails.Location = New Point(155, 339)
        lbContactDetails.Name = "lbContactDetails"
        lbContactDetails.Size = New Size(87, 15)
        lbContactDetails.TabIndex = 12
        lbContactDetails.Text = "Contact Details"
        ' 
        ' lbPhoneNumber
        ' 
        lbPhoneNumber.AutoSize = True
        lbPhoneNumber.Location = New Point(81, 366)
        lbPhoneNumber.Name = "lbPhoneNumber"
        lbPhoneNumber.Size = New Size(88, 15)
        lbPhoneNumber.TabIndex = 13
        lbPhoneNumber.Text = "Phone Number"
        ' 
        ' txtPhoneNumber
        ' 
        txtPhoneNumber.Location = New Point(201, 366)
        txtPhoneNumber.Name = "txtPhoneNumber"
        txtPhoneNumber.Size = New Size(160, 23)
        txtPhoneNumber.TabIndex = 14
        ' 
        ' lbEmail
        ' 
        lbEmail.AutoSize = True
        lbEmail.Location = New Point(81, 392)
        lbEmail.Name = "lbEmail"
        lbEmail.Size = New Size(84, 30)
        lbEmail.TabIndex = 15
        lbEmail.Text = "Email Address " & vbCrLf & "(Optional)"
        ' 
        ' txtEmail
        ' 
        txtEmail.Location = New Point(201, 399)
        txtEmail.Name = "txtEmail"
        txtEmail.Size = New Size(160, 23)
        txtEmail.TabIndex = 16
        ' 
        ' lbLocation
        ' 
        lbLocation.AutoSize = True
        lbLocation.Location = New Point(80, 439)
        lbLocation.Name = "lbLocation"
        lbLocation.Size = New Size(98, 15)
        lbLocation.TabIndex = 17
        lbLocation.Text = "Location Address"
        ' 
        ' txtLocationAddress
        ' 
        txtLocationAddress.Location = New Point(201, 436)
        txtLocationAddress.Name = "txtLocationAddress"
        txtLocationAddress.Size = New Size(160, 23)
        txtLocationAddress.TabIndex = 18
        ' 
        ' lbInstitutionName
        ' 
        lbInstitutionName.AutoSize = True
        lbInstitutionName.Location = New Point(536, 250)
        lbInstitutionName.Name = "lbInstitutionName"
        lbInstitutionName.Size = New Size(99, 15)
        lbInstitutionName.TabIndex = 19
        lbInstitutionName.Text = "Institution Details"
        ' 
        ' lbInstitution
        ' 
        lbInstitution.AutoSize = True
        lbInstitution.Location = New Point(463, 285)
        lbInstitution.Name = "lbInstitution"
        lbInstitution.Size = New Size(96, 15)
        lbInstitution.TabIndex = 20
        lbInstitution.Text = "Institution Name"
        ' 
        ' txtInstitutionName
        ' 
        txtInstitutionName.Location = New Point(595, 282)
        txtInstitutionName.Name = "txtInstitutionName"
        txtInstitutionName.Size = New Size(160, 23)
        txtInstitutionName.TabIndex = 21
        ' 
        ' lbCourseOfStudy
        ' 
        lbCourseOfStudy.AutoSize = True
        lbCourseOfStudy.Location = New Point(462, 314)
        lbCourseOfStudy.Name = "lbCourseOfStudy"
        lbCourseOfStudy.Size = New Size(93, 15)
        lbCourseOfStudy.TabIndex = 22
        lbCourseOfStudy.Text = "Course Of Study"
        ' 
        ' txtCourse
        ' 
        txtCourse.Location = New Point(595, 311)
        txtCourse.Name = "txtCourse"
        txtCourse.Size = New Size(160, 23)
        txtCourse.TabIndex = 23
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(470, 364)
        Label1.Name = "Label1"
        Label1.Size = New Size(0, 15)
        Label1.TabIndex = 24
        ' 
        ' lbYearOfStudy
        ' 
        lbYearOfStudy.AutoSize = True
        lbYearOfStudy.Location = New Point(462, 343)
        lbYearOfStudy.Name = "lbYearOfStudy"
        lbYearOfStudy.Size = New Size(78, 15)
        lbYearOfStudy.TabIndex = 25
        lbYearOfStudy.Text = "Year Of Study"
        ' 
        ' txtYearOfStudy
        ' 
        txtYearOfStudy.Location = New Point(594, 340)
        txtYearOfStudy.Name = "txtYearOfStudy"
        txtYearOfStudy.Size = New Size(160, 23)
        txtYearOfStudy.TabIndex = 26
        ' 
        ' lbFinancialDetails
        ' 
        lbFinancialDetails.AutoSize = True
        lbFinancialDetails.Location = New Point(536, 376)
        lbFinancialDetails.Name = "lbFinancialDetails"
        lbFinancialDetails.Size = New Size(92, 15)
        lbFinancialDetails.TabIndex = 27
        lbFinancialDetails.Text = "Financial Details"
        ' 
        ' txtFees
        ' 
        txtFees.Location = New Point(594, 402)
        txtFees.Name = "txtFees"
        txtFees.Size = New Size(100, 23)
        txtFees.TabIndex = 28
        ' 
        ' lbFees
        ' 
        lbFees.AutoSize = True
        lbFees.Location = New Point(463, 402)
        lbFees.Name = "lbFees"
        lbFees.Size = New Size(82, 30)
        lbFees.TabIndex = 29
        lbFees.Text = "Fees Paid Per" & vbCrLf & "Year/Semester"
        ' 
        ' lbTotalFees
        ' 
        lbTotalFees.AutoSize = True
        lbTotalFees.Location = New Point(462, 439)
        lbTotalFees.Name = "lbTotalFees"
        lbTotalFees.Size = New Size(58, 15)
        lbTotalFees.TabIndex = 30
        lbTotalFees.Text = "Total Fees"
        ' 
        ' txtTotalFees
        ' 
        txtTotalFees.Location = New Point(594, 431)
        txtTotalFees.Name = "txtTotalFees"
        txtTotalFees.Size = New Size(100, 23)
        txtTotalFees.TabIndex = 31
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(536, 56)
        Label2.Name = "Label2"
        Label2.Size = New Size(122, 15)
        Label2.TabIndex = 32
        Label2.Text = "Parent/Gudian Details"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(462, 90)
        Label3.Name = "Label3"
        Label3.Size = New Size(84, 15)
        Label3.TabIndex = 33
        Label3.Text = "Parent/Gudian"
        ' 
        ' lbIdNumber
        ' 
        lbIdNumber.AutoSize = True
        lbIdNumber.Location = New Point(463, 121)
        lbIdNumber.Name = "lbIdNumber"
        lbIdNumber.Size = New Size(64, 15)
        lbIdNumber.TabIndex = 35
        lbIdNumber.Text = "Id Number"
        ' 
        ' txtIdNumber
        ' 
        txtIdNumber.Location = New Point(595, 118)
        txtIdNumber.Name = "txtIdNumber"
        txtIdNumber.Size = New Size(100, 23)
        txtIdNumber.TabIndex = 36
        ' 
        ' lbParentFirstName
        ' 
        lbParentFirstName.AutoSize = True
        lbParentFirstName.Location = New Point(462, 150)
        lbParentFirstName.Name = "lbParentFirstName"
        lbParentFirstName.Size = New Size(64, 15)
        lbParentFirstName.TabIndex = 37
        lbParentFirstName.Text = "First Name"
        ' 
        ' lbParentLastName
        ' 
        lbParentLastName.AutoSize = True
        lbParentLastName.Location = New Point(463, 179)
        lbParentLastName.Name = "lbParentLastName"
        lbParentLastName.Size = New Size(63, 15)
        lbParentLastName.TabIndex = 38
        lbParentLastName.Text = "Last Name"
        ' 
        ' txtParentFirstName
        ' 
        txtParentFirstName.Location = New Point(595, 147)
        txtParentFirstName.Name = "txtParentFirstName"
        txtParentFirstName.Size = New Size(160, 23)
        txtParentFirstName.TabIndex = 39
        ' 
        ' txtParentLastName
        ' 
        txtParentLastName.Location = New Point(595, 176)
        txtParentLastName.Name = "txtParentLastName"
        txtParentLastName.Size = New Size(160, 23)
        txtParentLastName.TabIndex = 40
        ' 
        ' lbGender
        ' 
        lbGender.AutoSize = True
        lbGender.Location = New Point(81, 269)
        lbGender.Name = "lbGender"
        lbGender.Size = New Size(45, 15)
        lbGender.TabIndex = 41
        lbGender.Text = "Gender"
        ' 
        ' cbGender
        ' 
        cbGender.FormattingEnabled = True
        cbGender.Items.AddRange(New Object() {"Male", "Female"})
        cbGender.Location = New Point(201, 266)
        cbGender.Name = "cbGender"
        cbGender.Size = New Size(121, 23)
        cbGender.TabIndex = 42
        cbGender.Text = "--Select Gender--"
        ' 
        ' cbParent
        ' 
        cbParent.FormattingEnabled = True
        cbParent.Items.AddRange(New Object() {"Parent", "Gudian"})
        cbParent.Location = New Point(594, 87)
        cbParent.Name = "cbParent"
        cbParent.Size = New Size(121, 23)
        cbParent.TabIndex = 43
        cbParent.Text = "--Select One--"
        ' 
        ' btnSave
        ' 
        btnSave.Location = New Point(363, 471)
        btnSave.Name = "btnSave"
        btnSave.Size = New Size(107, 47)
        btnSave.TabIndex = 44
        btnSave.Text = "Save"
        btnSave.UseVisualStyleBackColor = True
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(462, 213)
        Label4.Name = "Label4"
        Label4.Size = New Size(88, 15)
        Label4.TabIndex = 45
        Label4.Text = "Phone Number"
        ' 
        ' txtParentPhoneNumber
        ' 
        txtParentPhoneNumber.Location = New Point(595, 210)
        txtParentPhoneNumber.Name = "txtParentPhoneNumber"
        txtParentPhoneNumber.Size = New Size(160, 23)
        txtParentPhoneNumber.TabIndex = 46
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 542)
        Controls.Add(txtParentPhoneNumber)
        Controls.Add(Label4)
        Controls.Add(btnSave)
        Controls.Add(cbParent)
        Controls.Add(cbGender)
        Controls.Add(lbGender)
        Controls.Add(txtParentLastName)
        Controls.Add(txtParentFirstName)
        Controls.Add(lbParentLastName)
        Controls.Add(lbParentFirstName)
        Controls.Add(txtIdNumber)
        Controls.Add(lbIdNumber)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(txtTotalFees)
        Controls.Add(lbTotalFees)
        Controls.Add(lbFees)
        Controls.Add(txtFees)
        Controls.Add(lbFinancialDetails)
        Controls.Add(txtYearOfStudy)
        Controls.Add(lbYearOfStudy)
        Controls.Add(Label1)
        Controls.Add(txtCourse)
        Controls.Add(lbCourseOfStudy)
        Controls.Add(txtInstitutionName)
        Controls.Add(lbInstitution)
        Controls.Add(lbInstitutionName)
        Controls.Add(txtLocationAddress)
        Controls.Add(lbLocation)
        Controls.Add(txtEmail)
        Controls.Add(lbEmail)
        Controls.Add(txtPhoneNumber)
        Controls.Add(lbPhoneNumber)
        Controls.Add(lbContactDetails)
        Controls.Add(lbStudentDetails)
        Controls.Add(txtDOB)
        Controls.Add(lbDOB)
        Controls.Add(txtAdmNo)
        Controls.Add(lbAdimNo)
        Controls.Add(txtLastName)
        Controls.Add(lbLastName)
        Controls.Add(txtMiddleName)
        Controls.Add(lbMiddleName)
        Controls.Add(txtFirstName)
        Controls.Add(lbFirstName)
        Controls.Add(lbBursaryApplicationForm)
        Name = "Form1"
        Text = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lbBursaryApplicationForm As Label
    Friend WithEvents lbFirstName As Label
    Friend WithEvents txtFirstName As TextBox
    Friend WithEvents lbMiddleName As Label
    Friend WithEvents txtMiddleName As TextBox
    Friend WithEvents lbLastName As Label
    Friend WithEvents txtLastName As TextBox
    Friend WithEvents lbAdimNo As Label
    Friend WithEvents txtAdmNo As TextBox
    Friend WithEvents lbDOB As Label
    Friend WithEvents txtDOB As TextBox
    Friend WithEvents lbStudentDetails As Label
    Friend WithEvents lbContactDetails As Label
    Friend WithEvents lbPhoneNumber As Label
    Friend WithEvents txtPhoneNumber As TextBox
    Friend WithEvents lbEmail As Label
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents lbLocation As Label
    Friend WithEvents txtLocationAddress As TextBox
    Friend WithEvents lbInstitutionName As Label
    Friend WithEvents lbInstitution As Label
    Friend WithEvents txtInstitutionName As TextBox
    Friend WithEvents lbCourseOfStudy As Label
    Friend WithEvents txtCourse As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents lbYearOfStudy As Label
    Friend WithEvents txtYearOfStudy As TextBox
    Friend WithEvents lbFinancialDetails As Label
    Friend WithEvents txtFees As TextBox
    Friend WithEvents lbFees As Label
    Friend WithEvents lbTotalFees As Label
    Friend WithEvents txtTotalFees As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents lbIdNumber As Label
    Friend WithEvents txtIdNumber As TextBox
    Friend WithEvents lbParentFirstName As Label
    Friend WithEvents lbParentLastName As Label
    Friend WithEvents txtParentFirstName As TextBox
    Friend WithEvents txtParentLastName As TextBox
    Friend WithEvents lbGender As Label
    Friend WithEvents cbGender As ComboBox
    Friend WithEvents cbParent As ComboBox
    Friend WithEvents btnSave As Button
    Friend WithEvents Label4 As Label
    Friend WithEvents txtParentPhoneNumber As TextBox

End Class
