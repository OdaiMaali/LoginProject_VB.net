<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmConfirmUser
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
        Me.txtBffName = New System.Windows.Forms.TextBox()
        Me.ofdBrowse = New System.Windows.Forms.OpenFileDialog()
        Me.txtUserIncome = New System.Windows.Forms.TextBox()
        Me.lblUserIncome = New System.Windows.Forms.Label()
        Me.lblAddUser = New System.Windows.Forms.Label()
        Me.lblBffName = New System.Windows.Forms.Label()
        Me.grpAddUser = New System.Windows.Forms.GroupBox()
        Me.btnBack = New System.Windows.Forms.Button()
        Me.btnSave = New System.Windows.Forms.Button()
        Me.chkStudent = New System.Windows.Forms.CheckBox()
        Me.lblStudent = New System.Windows.Forms.Label()
        Me.lblAddUserPhoto = New System.Windows.Forms.Label()
        Me.txtAddUserPhoto = New System.Windows.Forms.TextBox()
        Me.txtFName = New System.Windows.Forms.TextBox()
        Me.txtPwd = New System.Windows.Forms.TextBox()
        Me.txtUserName = New System.Windows.Forms.TextBox()
        Me.radMale = New System.Windows.Forms.RadioButton()
        Me.radFemale = New System.Windows.Forms.RadioButton()
        Me.grpGender = New System.Windows.Forms.GroupBox()
        Me.lblGender = New System.Windows.Forms.Label()
        Me.txtLName = New System.Windows.Forms.TextBox()
        Me.lblLastName = New System.Windows.Forms.Label()
        Me.lblFname = New System.Windows.Forms.Label()
        Me.lblPwd = New System.Windows.Forms.Label()
        Me.lblUserName = New System.Windows.Forms.Label()
        Me.btnShowPwd = New System.Windows.Forms.Button()
        Me.picPfp = New System.Windows.Forms.PictureBox()
        Me.grpAddUser.SuspendLayout()
        Me.grpGender.SuspendLayout()
        CType(Me.picPfp, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'txtBffName
        '
        Me.txtBffName.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtBffName.Location = New System.Drawing.Point(174, 282)
        Me.txtBffName.Name = "txtBffName"
        Me.txtBffName.ReadOnly = True
        Me.txtBffName.Size = New System.Drawing.Size(100, 22)
        Me.txtBffName.TabIndex = 7
        '
        'txtUserIncome
        '
        Me.txtUserIncome.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtUserIncome.Location = New System.Drawing.Point(174, 331)
        Me.txtUserIncome.Name = "txtUserIncome"
        Me.txtUserIncome.ReadOnly = True
        Me.txtUserIncome.Size = New System.Drawing.Size(100, 22)
        Me.txtUserIncome.TabIndex = 8
        '
        'lblUserIncome
        '
        Me.lblUserIncome.AutoSize = True
        Me.lblUserIncome.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblUserIncome.Location = New System.Drawing.Point(71, 337)
        Me.lblUserIncome.Name = "lblUserIncome"
        Me.lblUserIncome.Size = New System.Drawing.Size(94, 16)
        Me.lblUserIncome.TabIndex = 45
        Me.lblUserIncome.Text = "User Income"
        Me.lblUserIncome.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblAddUser
        '
        Me.lblAddUser.AutoSize = True
        Me.lblAddUser.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblAddUser.Location = New System.Drawing.Point(5, 15)
        Me.lblAddUser.Name = "lblAddUser"
        Me.lblAddUser.Size = New System.Drawing.Size(128, 16)
        Me.lblAddUser.TabIndex = 0
        Me.lblAddUser.Text = "Confirm Add User"
        '
        'lblBffName
        '
        Me.lblBffName.AutoSize = True
        Me.lblBffName.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblBffName.Location = New System.Drawing.Point(71, 288)
        Me.lblBffName.Name = "lblBffName"
        Me.lblBffName.Size = New System.Drawing.Size(70, 16)
        Me.lblBffName.TabIndex = 46
        Me.lblBffName.Text = "Bff Name"
        '
        'grpAddUser
        '
        Me.grpAddUser.Controls.Add(Me.lblAddUser)
        Me.grpAddUser.Location = New System.Drawing.Point(32, 12)
        Me.grpAddUser.Name = "grpAddUser"
        Me.grpAddUser.Size = New System.Drawing.Size(150, 40)
        Me.grpAddUser.TabIndex = 44
        Me.grpAddUser.TabStop = False
        '
        'btnBack
        '
        Me.btnBack.Location = New System.Drawing.Point(280, 520)
        Me.btnBack.Name = "btnBack"
        Me.btnBack.Size = New System.Drawing.Size(150, 48)
        Me.btnBack.TabIndex = 12
        Me.btnBack.Text = "&Back"
        Me.btnBack.UseVisualStyleBackColor = True
        '
        'btnSave
        '
        Me.btnSave.Location = New System.Drawing.Point(74, 520)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(200, 48)
        Me.btnSave.TabIndex = 11
        Me.btnSave.Text = "&Save"
        Me.btnSave.UseVisualStyleBackColor = True
        '
        'chkStudent
        '
        Me.chkStudent.AutoCheck = False
        Me.chkStudent.AutoSize = True
        Me.chkStudent.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkStudent.Location = New System.Drawing.Point(191, 379)
        Me.chkStudent.Name = "chkStudent"
        Me.chkStudent.Size = New System.Drawing.Size(18, 17)
        Me.chkStudent.TabIndex = 9
        Me.chkStudent.UseVisualStyleBackColor = True
        '
        'lblStudent
        '
        Me.lblStudent.AutoSize = True
        Me.lblStudent.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblStudent.Location = New System.Drawing.Point(215, 380)
        Me.lblStudent.Name = "lblStudent"
        Me.lblStudent.Size = New System.Drawing.Size(59, 16)
        Me.lblStudent.TabIndex = 42
        Me.lblStudent.Text = "Student"
        '
        'lblAddUserPhoto
        '
        Me.lblAddUserPhoto.AutoSize = True
        Me.lblAddUserPhoto.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblAddUserPhoto.Location = New System.Drawing.Point(70, 243)
        Me.lblAddUserPhoto.Name = "lblAddUserPhoto"
        Me.lblAddUserPhoto.Size = New System.Drawing.Size(82, 16)
        Me.lblAddUserPhoto.TabIndex = 41
        Me.lblAddUserPhoto.Text = "Photo Path"
        '
        'txtAddUserPhoto
        '
        Me.txtAddUserPhoto.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAddUserPhoto.Location = New System.Drawing.Point(174, 237)
        Me.txtAddUserPhoto.Name = "txtAddUserPhoto"
        Me.txtAddUserPhoto.ReadOnly = True
        Me.txtAddUserPhoto.Size = New System.Drawing.Size(100, 22)
        Me.txtAddUserPhoto.TabIndex = 5
        '
        'txtFName
        '
        Me.txtFName.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtFName.Location = New System.Drawing.Point(174, 154)
        Me.txtFName.Name = "txtFName"
        Me.txtFName.ReadOnly = True
        Me.txtFName.Size = New System.Drawing.Size(100, 22)
        Me.txtFName.TabIndex = 3
        '
        'txtPwd
        '
        Me.txtPwd.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPwd.Location = New System.Drawing.Point(174, 111)
        Me.txtPwd.Name = "txtPwd"
        Me.txtPwd.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtPwd.ReadOnly = True
        Me.txtPwd.Size = New System.Drawing.Size(100, 22)
        Me.txtPwd.TabIndex = 1
        '
        'txtUserName
        '
        Me.txtUserName.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtUserName.Location = New System.Drawing.Point(174, 66)
        Me.txtUserName.Name = "txtUserName"
        Me.txtUserName.ReadOnly = True
        Me.txtUserName.Size = New System.Drawing.Size(100, 22)
        Me.txtUserName.TabIndex = 0
        '
        'radMale
        '
        Me.radMale.AutoCheck = False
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
        Me.radFemale.AutoCheck = False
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
        'grpGender
        '
        Me.grpGender.Controls.Add(Me.radMale)
        Me.grpGender.Controls.Add(Me.radFemale)
        Me.grpGender.Controls.Add(Me.lblGender)
        Me.grpGender.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grpGender.Location = New System.Drawing.Point(144, 402)
        Me.grpGender.Name = "grpGender"
        Me.grpGender.Size = New System.Drawing.Size(200, 100)
        Me.grpGender.TabIndex = 10
        Me.grpGender.TabStop = False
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
        'txtLName
        '
        Me.txtLName.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtLName.Location = New System.Drawing.Point(174, 193)
        Me.txtLName.Name = "txtLName"
        Me.txtLName.ReadOnly = True
        Me.txtLName.Size = New System.Drawing.Size(100, 22)
        Me.txtLName.TabIndex = 4
        '
        'lblLastName
        '
        Me.lblLastName.AutoSize = True
        Me.lblLastName.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblLastName.Location = New System.Drawing.Point(71, 193)
        Me.lblLastName.Name = "lblLastName"
        Me.lblLastName.Size = New System.Drawing.Size(81, 16)
        Me.lblLastName.TabIndex = 32
        Me.lblLastName.Text = "Last Name"
        '
        'lblFname
        '
        Me.lblFname.AutoSize = True
        Me.lblFname.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblFname.Location = New System.Drawing.Point(71, 154)
        Me.lblFname.Name = "lblFname"
        Me.lblFname.Size = New System.Drawing.Size(82, 16)
        Me.lblFname.TabIndex = 28
        Me.lblFname.Text = "First Name"
        '
        'lblPwd
        '
        Me.lblPwd.AutoSize = True
        Me.lblPwd.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPwd.Location = New System.Drawing.Point(71, 111)
        Me.lblPwd.Name = "lblPwd"
        Me.lblPwd.Size = New System.Drawing.Size(75, 16)
        Me.lblPwd.TabIndex = 27
        Me.lblPwd.Text = "Password"
        '
        'lblUserName
        '
        Me.lblUserName.AutoSize = True
        Me.lblUserName.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblUserName.Location = New System.Drawing.Point(71, 66)
        Me.lblUserName.Name = "lblUserName"
        Me.lblUserName.Size = New System.Drawing.Size(78, 16)
        Me.lblUserName.TabIndex = 24
        Me.lblUserName.Text = "Username"
        '
        'btnShowPwd
        '
        Me.btnShowPwd.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnShowPwd.Location = New System.Drawing.Point(280, 111)
        Me.btnShowPwd.Name = "btnShowPwd"
        Me.btnShowPwd.Size = New System.Drawing.Size(73, 25)
        Me.btnShowPwd.TabIndex = 2
        Me.btnShowPwd.Text = "Show"
        Me.btnShowPwd.TextAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnShowPwd.UseVisualStyleBackColor = True
        '
        'picPfp
        '
        Me.picPfp.BackColor = System.Drawing.Color.Transparent
        Me.picPfp.Location = New System.Drawing.Point(359, 66)
        Me.picPfp.Name = "picPfp"
        Me.picPfp.Size = New System.Drawing.Size(180, 180)
        Me.picPfp.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.picPfp.TabIndex = 43
        Me.picPfp.TabStop = False
        '
        'frmConfirmUser
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ActiveBorder
        Me.ClientSize = New System.Drawing.Size(590, 580)
        Me.Controls.Add(Me.btnShowPwd)
        Me.Controls.Add(Me.txtBffName)
        Me.Controls.Add(Me.txtUserIncome)
        Me.Controls.Add(Me.lblUserIncome)
        Me.Controls.Add(Me.lblBffName)
        Me.Controls.Add(Me.grpAddUser)
        Me.Controls.Add(Me.btnBack)
        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.picPfp)
        Me.Controls.Add(Me.chkStudent)
        Me.Controls.Add(Me.lblStudent)
        Me.Controls.Add(Me.lblAddUserPhoto)
        Me.Controls.Add(Me.txtAddUserPhoto)
        Me.Controls.Add(Me.txtFName)
        Me.Controls.Add(Me.txtPwd)
        Me.Controls.Add(Me.txtUserName)
        Me.Controls.Add(Me.grpGender)
        Me.Controls.Add(Me.txtLName)
        Me.Controls.Add(Me.lblLastName)
        Me.Controls.Add(Me.lblFname)
        Me.Controls.Add(Me.lblPwd)
        Me.Controls.Add(Me.lblUserName)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
        Me.Name = "frmConfirmUser"
        Me.Text = "Confirm Add User"
        Me.grpAddUser.ResumeLayout(False)
        Me.grpAddUser.PerformLayout()
        Me.grpGender.ResumeLayout(False)
        Me.grpGender.PerformLayout()
        CType(Me.picPfp, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents txtBffName As TextBox
    Friend WithEvents ofdBrowse As OpenFileDialog
    Friend WithEvents txtUserIncome As TextBox
    Friend WithEvents lblUserIncome As Label
    Friend WithEvents lblAddUser As Label
    Friend WithEvents lblBffName As Label
    Friend WithEvents grpAddUser As GroupBox
    Friend WithEvents btnBack As Button
    Friend WithEvents btnSave As Button
    Friend WithEvents picPfp As PictureBox
    Friend WithEvents chkStudent As CheckBox
    Friend WithEvents lblStudent As Label
    Friend WithEvents lblAddUserPhoto As Label
    Friend WithEvents txtAddUserPhoto As TextBox
    Friend WithEvents txtFName As TextBox
    Friend WithEvents txtPwd As TextBox
    Friend WithEvents txtUserName As TextBox
    Friend WithEvents radMale As RadioButton
    Friend WithEvents radFemale As RadioButton
    Friend WithEvents grpGender As GroupBox
    Friend WithEvents lblGender As Label
    Friend WithEvents txtLName As TextBox
    Friend WithEvents lblLastName As Label
    Friend WithEvents lblFname As Label
    Friend WithEvents lblPwd As Label
    Friend WithEvents lblUserName As Label
    Friend WithEvents btnShowPwd As Button
End Class
