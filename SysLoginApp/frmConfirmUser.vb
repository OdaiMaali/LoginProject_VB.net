Public Class frmConfirmUser
    Private Sub frmConfirmUser_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtUserName.Text = strUsername
        txtFName.Text = strFname
        txtLName.Text = strLname
        txtPwd.Text = strPwd
        txtUserIncome.Text = decUserIncome
        txtBffName.Text = strBffName
        picPfp.ImageLocation = strUserPhoto
        txtAddUserPhoto.Text = strUserPhoto
        chkStudent.Checked = bolUserStudent
        If strUserGender = "Female" Then
            radFemale.Checked = True
            radMale.Checked = False
        Else
            radMale.Checked = True
            radFemale.Checked = False
        End If
    End Sub
    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Me.Close()
    End Sub
    Private Sub btnShowPwd_MouseDown(sender As Object, e As MouseEventArgs) Handles btnShowPwd.MouseDown
        txtPwd.PasswordChar = ""
        txtPwd.Text = strPwd
        btnShowPwd.Text = "Hide"
    End Sub
    Private Sub btnShowPwd_MouseUp(sender As Object, e As MouseEventArgs) Handles btnShowPwd.MouseUp
        txtPwd.PasswordChar = "*"
        txtPwd.Text = strPwd
        btnShowPwd.Text = "Show"
    End Sub
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        frmAddUser.Close()
        Me.Close()
        frmMain.Show()
    End Sub
End Class