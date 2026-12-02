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
        Me.lblAddPhoto = New System.Windows.Forms.Label()
        Me.btnBrowse = New System.Windows.Forms.Button()
        Me.lblStudent = New System.Windows.Forms.Label()
        Me.chkStudent = New System.Windows.Forms.CheckBox()
        Me.picUserPhoto = New System.Windows.Forms.PictureBox()
        Me.btnSave = New System.Windows.Forms.Button()
        Me.btnCancel = New System.Windows.Forms.Button()
        Me.lblAddUser = New System.Windows.Forms.Label()
        Me.grpLblAddUser = New System.Windows.Forms.GroupBox()
        Me.ofdUserPhoto = New System.Windows.Forms.OpenFileDialog()
        Me.grpGender.SuspendLayout()
        CType(Me.picUserPhoto, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.grpLblAddUser.SuspendLayout()
        Me.SuspendLayout()
        '
        'lblUserName
        '
        Me.lblUserName.AutoSize = True
        Me.lblUserName.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblUserName.Location = New System.Drawing.Point(58, 46)
        Me.lblUserName.Name = "lblUserName"
        Me.lblUserName.Size = New System.Drawing.Size(78, 16)
        Me.lblUserName.TabIndex = 0
        Me.lblUserName.Text = "Username"
        '
        'lblPwd
        '
        Me.lblPwd.AutoSize = True
        Me.lblPwd.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPwd.Location = New System.Drawing.Point(58, 91)
        Me.lblPwd.Name = "lblPwd"
        Me.lblPwd.Size = New System.Drawing.Size(75, 16)
        Me.lblPwd.TabIndex = 1
        Me.lblPwd.Text = "Password"
        '
        'lblFname
        '
        Me.lblFname.AutoSize = True
        Me.lblFname.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblFname.Location = New System.Drawing.Point(58, 169)
        Me.lblFname.Name = "lblFname"
        Me.lblFname.Size = New System.Drawing.Size(82, 16)
        Me.lblFname.TabIndex = 2
        Me.lblFname.Text = "First Name"
        '
        'lblConfirmPwd
        '
        Me.lblConfirmPwd.AutoSize = True
        Me.lblConfirmPwd.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblConfirmPwd.Location = New System.Drawing.Point(58, 131)
        Me.lblConfirmPwd.Name = "lblConfirmPwd"
        Me.lblConfirmPwd.Size = New System.Drawing.Size(92, 16)
        Me.lblConfirmPwd.TabIndex = 3
        Me.lblConfirmPwd.Text = "Confirm Pwd"
        '
        'lblLastName
        '
        Me.lblLastName.AutoSize = True
        Me.lblLastName.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblLastName.Location = New System.Drawing.Point(58, 208)
        Me.lblLastName.Name = "lblLastName"
        Me.lblLastName.Size = New System.Drawing.Size(81, 16)
        Me.lblLastName.TabIndex = 4
        Me.lblLastName.Text = "Last Name"
        '
        'lblGender
        '
        Me.lblGender.AutoSize = True
        Me.lblGender.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblGender.Location = New System.Drawing.Point(6, 18)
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
        Me.grpGender.Location = New System.Drawing.Point(99, 326)
        Me.grpGender.Name = "grpGender"
        Me.grpGender.Size = New System.Drawing.Size(200, 100)
        Me.grpGender.TabIndex = 8
        Me.grpGender.TabStop = False
        '
        'radMale
        '
        Me.radMale.AutoSize = True
        Me.radMale.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.radMale.Location = New System.Drawing.Point(9, 63)
        Me.radMale.Name = "radMale"
        Me.radMale.Size = New System.Drawing.Size(62, 20)
        Me.radMale.TabIndex = 2
        Me.radMale.Text = "Male"
        Me.radMale.UseVisualStyleBackColor = True
        '
        'radFemale
        '
        Me.radFemale.AutoSize = True
        Me.radFemale.Checked = True
        Me.radFemale.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.radFemale.Location = New System.Drawing.Point(9, 37)
        Me.radFemale.Name = "radFemale"
        Me.radFemale.Size = New System.Drawing.Size(80, 20)
        Me.radFemale.TabIndex = 1
        Me.radFemale.TabStop = True
        Me.radFemale.Text = "Female"
        Me.radFemale.UseVisualStyleBackColor = True
        '
        'txtUserName
        '
        Me.txtUserName.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtUserName.Location = New System.Drawing.Point(161, 46)
        Me.txtUserName.Name = "txtUserName"
        Me.txtUserName.Size = New System.Drawing.Size(100, 22)
        Me.txtUserName.TabIndex = 0
        '
        'txtPwd
        '
        Me.txtPwd.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPwd.Location = New System.Drawing.Point(161, 91)
        Me.txtPwd.Name = "txtPwd"
        Me.txtPwd.Size = New System.Drawing.Size(100, 22)
        Me.txtPwd.TabIndex = 1
        '
        'txtConfirmPwd
        '
        Me.txtConfirmPwd.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtConfirmPwd.Location = New System.Drawing.Point(161, 131)
        Me.txtConfirmPwd.Name = "txtConfirmPwd"
        Me.txtConfirmPwd.Size = New System.Drawing.Size(100, 22)
        Me.txtConfirmPwd.TabIndex = 2
        '
        'txtFName
        '
        Me.txtFName.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtFName.Location = New System.Drawing.Point(161, 169)
        Me.txtFName.Name = "txtFName"
        Me.txtFName.Size = New System.Drawing.Size(100, 22)
        Me.txtFName.TabIndex = 3
        '
        'txtLName
        '
        Me.txtLName.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtLName.Location = New System.Drawing.Point(161, 208)
        Me.txtLName.Name = "txtLName"
        Me.txtLName.Size = New System.Drawing.Size(100, 22)
        Me.txtLName.TabIndex = 4
        '
        'txtAddUserPhoto
        '
        Me.txtAddUserPhoto.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAddUserPhoto.Location = New System.Drawing.Point(161, 252)
        Me.txtAddUserPhoto.Name = "txtAddUserPhoto"
        Me.txtAddUserPhoto.Size = New System.Drawing.Size(100, 22)
        Me.txtAddUserPhoto.TabIndex = 5
        '
        'lblAddPhoto
        '
        Me.lblAddPhoto.AutoSize = True
        Me.lblAddPhoto.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblAddPhoto.Location = New System.Drawing.Point(58, 258)
        Me.lblAddPhoto.Name = "lblAddPhoto"
        Me.lblAddPhoto.Size = New System.Drawing.Size(79, 16)
        Me.lblAddPhoto.TabIndex = 13
        Me.lblAddPhoto.Text = "Add Photo"
        '
        'btnBrowse
        '
        Me.btnBrowse.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnBrowse.Location = New System.Drawing.Point(267, 252)
        Me.btnBrowse.Name = "btnBrowse"
        Me.btnBrowse.Size = New System.Drawing.Size(32, 22)
        Me.btnBrowse.TabIndex = 6
        Me.btnBrowse.Text = "..."
        Me.btnBrowse.TextAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnBrowse.UseVisualStyleBackColor = True
        '
        'lblStudent
        '
        Me.lblStudent.AutoSize = True
        Me.lblStudent.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblStudent.Location = New System.Drawing.Point(158, 292)
        Me.lblStudent.Name = "lblStudent"
        Me.lblStudent.Size = New System.Drawing.Size(59, 16)
        Me.lblStudent.TabIndex = 15
        Me.lblStudent.Text = "Student"
        '
        'chkStudent
        '
        Me.chkStudent.AutoSize = True
        Me.chkStudent.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkStudent.Location = New System.Drawing.Point(134, 291)
        Me.chkStudent.Name = "chkStudent"
        Me.chkStudent.Size = New System.Drawing.Size(18, 17)
        Me.chkStudent.TabIndex = 7
        Me.chkStudent.UseVisualStyleBackColor = True
        '
        'picUserPhoto
        '
        Me.picUserPhoto.BackColor = System.Drawing.Color.Black
        Me.picUserPhoto.Location = New System.Drawing.Point(299, 30)
        Me.picUserPhoto.Name = "picUserPhoto"
        Me.picUserPhoto.Size = New System.Drawing.Size(200, 200)
        Me.picUserPhoto.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.picUserPhoto.TabIndex = 17
        Me.picUserPhoto.TabStop = False
        '
        'btnSave
        '
        Me.btnSave.Location = New System.Drawing.Point(36, 459)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(200, 48)
        Me.btnSave.TabIndex = 9
        Me.btnSave.Text = "&Save"
        Me.btnSave.UseVisualStyleBackColor = True
        '
        'btnCancel
        '
        Me.btnCancel.Location = New System.Drawing.Point(267, 459)
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(150, 48)
        Me.btnCancel.TabIndex = 10
        Me.btnCancel.Text = "&Cancel"
        Me.btnCancel.UseVisualStyleBackColor = True
        '
        'lblAddUser
        '
        Me.lblAddUser.AutoSize = True
        Me.lblAddUser.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblAddUser.Location = New System.Drawing.Point(20, 11)
        Me.lblAddUser.Name = "lblAddUser"
        Me.lblAddUser.Size = New System.Drawing.Size(111, 26)
        Me.lblAddUser.TabIndex = 18
        Me.lblAddUser.Text = "Add User"
        '
        'grpLblAddUser
        '
        Me.grpLblAddUser.Controls.Add(Me.lblAddUser)
        Me.grpLblAddUser.Location = New System.Drawing.Point(36, 0)
        Me.grpLblAddUser.Name = "grpLblAddUser"
        Me.grpLblAddUser.Size = New System.Drawing.Size(169, 40)
        Me.grpLblAddUser.TabIndex = 19
        Me.grpLblAddUser.TabStop = False
        '
        'frmAddUser
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.DimGray
        Me.ClientSize = New System.Drawing.Size(514, 531)
        Me.Controls.Add(Me.grpLblAddUser)
        Me.Controls.Add(Me.btnCancel)
        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.picUserPhoto)
        Me.Controls.Add(Me.chkStudent)
        Me.Controls.Add(Me.lblStudent)
        Me.Controls.Add(Me.btnBrowse)
        Me.Controls.Add(Me.lblAddPhoto)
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
        Me.Name = "frmAddUser"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Add User"
        Me.grpGender.ResumeLayout(False)
        Me.grpGender.PerformLayout()
        CType(Me.picUserPhoto, System.ComponentModel.ISupportInitialize).EndInit()
        Me.grpLblAddUser.ResumeLayout(False)
        Me.grpLblAddUser.PerformLayout()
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
    Friend WithEvents lblAddPhoto As Label
    Friend WithEvents btnBrowse As Button
    Friend WithEvents lblStudent As Label
    Friend WithEvents chkStudent As CheckBox
    Friend WithEvents picUserPhoto As PictureBox
    Friend WithEvents btnSave As Button
    Friend WithEvents btnCancel As Button
    Friend WithEvents lblAddUser As Label
    Friend WithEvents grpLblAddUser As GroupBox
    Friend WithEvents ofdUserPhoto As OpenFileDialog
End Class
