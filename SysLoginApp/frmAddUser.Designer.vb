<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmAddUser
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.lblUserName = New System.Windows.Forms.Label()
        Me.lblPwd = New System.Windows.Forms.Label()
        Me.lblFname = New System.Windows.Forms.Label()
        Me.lblConfirmPwd = New System.Windows.Forms.Label()
        Me.lblLastName = New System.Windows.Forms.Label()
        Me.lblGender = New System.Windows.Forms.Label()
        Me.grpGender = New System.Windows.Forms.GroupBox()
        Me.radMale = New System.Windows.Forms.RadioButton()
        Me.radFemale = New System.Windows.Forms.RadioButton()
        Me.txtUserName = New System.Windows.Forms.TextBox()
        Me.txtPwd = New System.Windows.Forms.TextBox()
        Me.txtConfirmPwd = New System.Windows.Forms.TextBox()
        Me.txtFName = New System.Windows.Forms.TextBox()
        Me.txtLName = New System.Windows.Forms.TextBox()
        Me.txtAddUserPhoto = New System.Windows.Forms.TextBox()
        Me.lblAddUserPhoto = New System.Windows.Forms.Label()
        Me.btnBrowse = New System.Windows.Forms.Button()
        Me.lblStudent = New System.Windows.Forms.Label()
        Me.chkStudent = New System.Windows.Forms.CheckBox()
        Me.btnSave = New System.Windows.Forms.Button()
        Me.btnCancel = New System.Windows.Forms.Button()
        Me.grpAddUser = New System.Windows.Forms.GroupBox()
        Me.lblAddUser = New System.Windows.Forms.Label()
        Me.lblUserIncome = New System.Windows.Forms.Label()
        Me.txtUserIncome = New System.Windows.Forms.TextBox()
        Me.ofdBrowse = New System.Windows.Forms.OpenFileDialog()
        Me.lblPetName = New System.Windows.Forms.Label()
        Me.txtBffName = New System.Windows.Forms.TextBox()
        Me.picPfp = New System.Windows.Forms.PictureBox()
        Me.btnShowPwd = New System.Windows.Forms.Button()
        Me.grpGender.SuspendLayout()
        Me.grpAddUser.SuspendLayout()
        CType(Me.picPfp, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblUserName
        '
        Me.lblUserName.AutoSize = True
        Me.lblUserName.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblUserName.Location = New System.Drawing.Point(74, 67)
        Me.lblUserName.Name = "lblUserName"
        Me.lblUserName.Size = New System.Drawing.Size(78, 16)
        Me.lblUserName.TabIndex = 0
        Me.lblUserName.Text = "Username"
        '
        'lblPwd
        '
        Me.lblPwd.AutoSize = True
        Me.lblPwd.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPwd.Location = New System.Drawing.Point(74, 112)
        Me.lblPwd.Name = "lblPwd"
        Me.lblPwd.Size = New System.Drawing.Size(75, 16)
        Me.lblPwd.TabIndex = 1
        Me.lblPwd.Text = "Password"
        '
        'lblFname
        '
        Me.lblFname.AutoSize = True
        Me.lblFname.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblFname.Location = New System.Drawing.Point(74, 190)
        Me.lblFname.Name = "lblFname"
        Me.lblFname.Size = New System.Drawing.Size(82, 16)
        Me.lblFname.TabIndex = 2
        Me.lblFname.Text = "First Name"
        '
        'lblConfirmPwd
        '
        Me.lblConfirmPwd.AutoSize = True
        Me.lblConfirmPwd.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblConfirmPwd.Location = New System.Drawing.Point(74, 152)
        Me.lblConfirmPwd.Name = "lblConfirmPwd"
        Me.lblConfirmPwd.Size = New System.Drawing.Size(92, 16)
        Me.lblConfirmPwd.TabIndex = 3
        Me.lblConfirmPwd.Text = "Confirm Pwd"
        '
        'lblLastName
        '
        Me.lblLastName.AutoSize = True
        Me.lblLastName.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblLastName.Location = New System.Drawing.Point(74, 229)
        Me.lblLastName.Name = "lblLastName"
        Me.lblLastName.Size = New System.Drawing.Size(81, 16)
        Me.lblLastName.TabIndex = 4
        Me.lblLastName.Text = "Last Name"
        '
        'lblGender
        '
        Me.lblGender.AutoSize = True
        Me.lblGender.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblGender.Location = New System.Drawing.Point(2, 18)
        Me.lblGender.Name = "lblGender"
        Me.lblGender.Size = New System.Drawing.Size(58, 16)
        Me.lblGender.TabIndex = 0
        Me.lblGender.Text = "Gender"
        '
        'grpGender
        '
        Me.grpGender.Controls.Add(Me.radMale)
        Me.grpGender.Controls.Add(Me.radFemale)
        Me.grpGender.Controls.Add(Me.lblGender)
        Me.grpGender.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grpGender.Location = New System.Drawing.Point(146, 414)
        Me.grpGender.Name = "grpGender"
        Me.grpGender.Size = New System.Drawing.Size(200, 100)
        Me.grpGender.TabIndex = 11
        Me.grpGender.TabStop = False
        '
        'radMale
        '
        Me.radMale.AutoSize = True
        Me.radMale.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.radMale.Location = New System.Drawing.Point(5, 63)
        Me.radMale.Name = "radMale"
        Me.radMale.Size = New System.Drawing.Size(62, 20)
        Me.radMale.TabIndex = 1
        Me.radMale.Text = "Male"
        Me.radMale.UseVisualStyleBackColor = True
        '
        'radFemale
        '
        Me.radFemale.AutoSize = True
        Me.radFemale.Checked = True
        Me.radFemale.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.radFemale.Location = New System.Drawing.Point(5, 37)
        Me.radFemale.Name = "radFemale"
        Me.radFemale.Size = New System.Drawing.Size(80, 20)
        Me.radFemale.TabIndex = 0
        Me.radFemale.TabStop = True
        Me.radFemale.Text = "Female"
        Me.radFemale.UseVisualStyleBackColor = True
        '
        'txtUserName
        '
        Me.txtUserName.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtUserName.Location = New System.Drawing.Point(176, 66)
        Me.txtUserName.Name = "txtUserName"
        Me.txtUserName.Size = New System.Drawing.Size(100, 22)
        Me.txtUserName.TabIndex = 0
        '
        'txtPwd
        '
        Me.txtPwd.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPwd.Location = New System.Drawing.Point(176, 111)
        Me.txtPwd.Name = "txtPwd"
        Me.txtPwd.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtPwd.Size = New System.Drawing.Size(100, 22)
        Me.txtPwd.TabIndex = 1
        '
        'txtConfirmPwd
        '
        Me.txtConfirmPwd.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtConfirmPwd.Location = New System.Drawing.Point(176, 151)
        Me.txtConfirmPwd.Name = "txtConfirmPwd"
        Me.txtConfirmPwd.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtConfirmPwd.Size = New System.Drawing.Size(100, 22)
        Me.txtConfirmPwd.TabIndex = 2
        '
        'txtFName
        '
        Me.txtFName.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtFName.Location = New System.Drawing.Point(176, 189)
        Me.txtFName.Name = "txtFName"
        Me.txtFName.Size = New System.Drawing.Size(100, 22)
        Me.txtFName.TabIndex = 4
        '
        'txtLName
        '
        Me.txtLName.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtLName.Location = New System.Drawing.Point(176, 228)
        Me.txtLName.Name = "txtLName"
        Me.txtLName.Size = New System.Drawing.Size(100, 22)
        Me.txtLName.TabIndex = 5
        '
        'txtAddUserPhoto
        '
        Me.txtAddUserPhoto.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAddUserPhoto.Location = New System.Drawing.Point(176, 272)
        Me.txtAddUserPhoto.Name = "txtAddUserPhoto"
        Me.txtAddUserPhoto.Size = New System.Drawing.Size(100, 22)
        Me.txtAddUserPhoto.TabIndex = 6
        '
        'lblAddUserPhoto
        '
        Me.lblAddUserPhoto.AutoSize = True
        Me.lblAddUserPhoto.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblAddUserPhoto.Location = New System.Drawing.Point(73, 279)
        Me.lblAddUserPhoto.Name = "lblAddUserPhoto"
        Me.lblAddUserPhoto.Size = New System.Drawing.Size(79, 16)
        Me.lblAddUserPhoto.TabIndex = 13
        Me.lblAddUserPhoto.Text = "Add Photo"
        '
        'btnBrowse
        '
        Me.btnBrowse.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnBrowse.Location = New System.Drawing.Point(282, 272)
        Me.btnBrowse.Name = "btnBrowse"
        Me.btnBrowse.Size = New System.Drawing.Size(32, 22)
        Me.btnBrowse.TabIndex = 7
        Me.btnBrowse.Text = "..."
        Me.btnBrowse.TextAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnBrowse.UseVisualStyleBackColor = True
        '
        'lblStudent
        '
        Me.lblStudent.AutoSize = True
        Me.lblStudent.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblStudent.Location = New System.Drawing.Point(218, 396)
        Me.lblStudent.Name = "lblStudent"
        Me.lblStudent.Size = New System.Drawing.Size(59, 16)
        Me.lblStudent.TabIndex = 15
        Me.lblStudent.Text = "Student"
        '
        'chkStudent
        '
        Me.chkStudent.AutoSize = True
        Me.chkStudent.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkStudent.Location = New System.Drawing.Point(194, 395)
        Me.chkStudent.Name = "chkStudent"
        Me.chkStudent.Size = New System.Drawing.Size(18, 17)
        Me.chkStudent.TabIndex = 10
        Me.chkStudent.UseVisualStyleBackColor = True
        '
        'btnSave
        '
        Me.btnSave.Location = New System.Drawing.Point(76, 520)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(200, 48)
        Me.btnSave.TabIndex = 12
        Me.btnSave.Text = "&Save"
        Me.btnSave.UseVisualStyleBackColor = True
        '
        'btnCancel
        '
        Me.btnCancel.Location = New System.Drawing.Point(282, 520)
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(150, 48)
        Me.btnCancel.TabIndex = 13
        Me.btnCancel.Text = "&Cancel"
        Me.btnCancel.UseVisualStyleBackColor = True
        '
        'grpAddUser
        '
        Me.grpAddUser.Controls.Add(Me.lblAddUser)
        Me.grpAddUser.Location = New System.Drawing.Point(34, 12)
        Me.grpAddUser.Name = "grpAddUser"
        Me.grpAddUser.Size = New System.Drawing.Size(150, 40)
        Me.grpAddUser.TabIndex = 20
        Me.grpAddUser.TabStop = False
        '
        'lblAddUser
        '
        Me.lblAddUser.AutoSize = True
        Me.lblAddUser.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblAddUser.Location = New System.Drawing.Point(20, 15)
        Me.lblAddUser.Name = "lblAddUser"
        Me.lblAddUser.Size = New System.Drawing.Size(106, 16)
        Me.lblAddUser.TabIndex = 0
        Me.lblAddUser.Text = "Add New User"
        '
        'lblUserIncome
        '
        Me.lblUserIncome.AutoSize = True
        Me.lblUserIncome.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblUserIncome.Location = New System.Drawing.Point(74, 373)
        Me.lblUserIncome.Name = "lblUserIncome"
        Me.lblUserIncome.Size = New System.Drawing.Size(94, 16)
        Me.lblUserIncome.TabIndex = 21
        Me.lblUserIncome.Text = "User Income"
        Me.lblUserIncome.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'txtUserIncome
        '
        Me.txtUserIncome.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtUserIncome.Location = New System.Drawing.Point(176, 366)
        Me.txtUserIncome.Name = "txtUserIncome"
        Me.txtUserIncome.Size = New System.Drawing.Size(100, 22)
        Me.txtUserIncome.TabIndex = 9
        '
        'lblPetName
        '
        Me.lblPetName.AutoSize = True
        Me.lblPetName.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPetName.Location = New System.Drawing.Point(74, 324)
        Me.lblPetName.Name = "lblPetName"
        Me.lblPetName.Size = New System.Drawing.Size(70, 16)
        Me.lblPetName.TabIndex = 22
        Me.lblPetName.Text = "Bff Name"
        '
        'txtBffName
        '
        Me.txtBffName.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtBffName.Location = New System.Drawing.Point(176, 317)
        Me.txtBffName.Name = "txtBffName"
        Me.txtBffName.Size = New System.Drawing.Size(100, 22)
        Me.txtBffName.TabIndex = 8
        '
        'picPfp
        '
        Me.picPfp.BackColor = System.Drawing.Color.Transparent
        Me.picPfp.Location = New System.Drawing.Point(361, 66)
        Me.picPfp.Name = "picPfp"
        Me.picPfp.Padding = New System.Windows.Forms.Padding(1)
        Me.picPfp.Size = New System.Drawing.Size(180, 180)
        Me.picPfp.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.picPfp.TabIndex = 17
        Me.picPfp.TabStop = False
        '
        'btnShowPwd
        '
        Me.btnShowPwd.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnShowPwd.Location = New System.Drawing.Point(282, 111)
        Me.btnShowPwd.Name = "btnShowPwd"
        Me.btnShowPwd.Size = New System.Drawing.Size(73, 62)
        Me.btnShowPwd.TabIndex = 3
        Me.btnShowPwd.Text = "Show"
        Me.btnShowPwd.UseVisualStyleBackColor = True
        '
        'frmAddUser
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.RosyBrown
        Me.ClientSize = New System.Drawing.Size(590, 580)
        Me.Controls.Add(Me.btnShowPwd)
        Me.Controls.Add(Me.txtBffName)
        Me.Controls.Add(Me.lblPetName)
        Me.Controls.Add(Me.txtUserIncome)
        Me.Controls.Add(Me.lblUserIncome)
        Me.Controls.Add(Me.grpAddUser)
        Me.Controls.Add(Me.btnCancel)
        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.picPfp)
        Me.Controls.Add(Me.chkStudent)
        Me.Controls.Add(Me.lblStudent)
        Me.Controls.Add(Me.btnBrowse)
        Me.Controls.Add(Me.lblAddUserPhoto)
        Me.Controls.Add(Me.txtAddUserPhoto)
        Me.Controls.Add(Me.txtLName)
        Me.Controls.Add(Me.txtFName)
        Me.Controls.Add(Me.txtConfirmPwd)
        Me.Controls.Add(Me.txtPwd)
        Me.Controls.Add(Me.txtUserName)
        Me.Controls.Add(Me.grpGender)
        Me.Controls.Add(Me.lblLastName)
        Me.Controls.Add(Me.lblConfirmPwd)
        Me.Controls.Add(Me.lblFname)
        Me.Controls.Add(Me.lblPwd)
        Me.Controls.Add(Me.lblUserName)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
        Me.Name = "frmAddUser"
        Me.Padding = New System.Windows.Forms.Padding(1)
        Me.Text = "Add New User"
        Me.grpGender.ResumeLayout(False)
        Me.grpGender.PerformLayout()
        Me.grpAddUser.ResumeLayout(False)
        Me.grpAddUser.PerformLayout()
        CType(Me.picPfp, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblUserName As Label
    Friend WithEvents lblPwd As Label
    Friend WithEvents lblFname As Label
    Friend WithEvents lblConfirmPwd As Label
    Friend WithEvents lblLastName As Label
    Friend WithEvents lblGender As Label
    Friend WithEvents grpGender As GroupBox
    Friend WithEvents radMale As RadioButton
    Friend WithEvents radFemale As RadioButton
    Friend WithEvents txtUserName As TextBox
    Friend WithEvents txtPwd As TextBox
    Friend WithEvents txtConfirmPwd As TextBox
    Friend WithEvents txtFName As TextBox
    Friend WithEvents txtLName As TextBox
    Friend WithEvents txtAddUserPhoto As TextBox
    Friend WithEvents lblAddUserPhoto As Label
    Friend WithEvents btnBrowse As Button
    Friend WithEvents lblStudent As Label
    Friend WithEvents chkStudent As CheckBox
    Friend WithEvents picPfp As PictureBox
    Friend WithEvents btnSave As Button
    Friend WithEvents btnCancel As Button
    Friend WithEvents grpAddUser As GroupBox
    Friend WithEvents lblAddUser As Label
    Friend WithEvents lblUserIncome As Label
    Friend WithEvents txtUserIncome As TextBox
    Friend WithEvents ofdBrowse As OpenFileDialog
    Friend WithEvents lblPetName As Label
    Friend WithEvents txtBffName As TextBox
    Friend WithEvents btnShowPwd As Button
End Class
