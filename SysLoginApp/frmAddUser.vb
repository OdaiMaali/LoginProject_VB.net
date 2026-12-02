Public Class frmAddUser
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If String.IsNullOrEmpty(txtUserName.Text) Then
            MessageBox.Show("Empty Username !", "Error", MessageBoxButtons.OK, MessageBoxIcon.Stop)
            txtUserName.Focus()
            Exit Sub
        Else
            strUsername = txtUserName.Text
        End If
        If String.IsNullOrEmpty(txtPwd.Text) Then
            MessageBox.Show("Empty Password !", "Error", MessageBoxButtons.OK, MessageBoxIcon.Stop)
            txtPwd.Focus()
            Exit Sub
        Else
            strPwd = txtPwd.Text
        End If
        If String.IsNullOrEmpty(txtConfirmPwd.Text) Then
            MessageBox.Show("Empty Confirm Password !", "Error", MessageBoxButtons.OK, MessageBoxIcon.Stop)
            txtConfirmPwd.Focus()
            Exit Sub
        Else
            strConfirmPwd = txtConfirmPwd.Text
        End If
        If txtConfirmPwd.Text = txtPwd.Text Then
            strPwd = txtPwd.Text
        Else
            MessageBox.Show("Passwords Dont Match !!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Stop)
            txtPwd.Clear()
            txtConfirmPwd.Clear()
            txtPwd.Focus()
            Exit Sub
        End If
        If String.IsNullOrEmpty(txtFName.Text) Then
            MessageBox.Show("Empty First Name !", "Error", MessageBoxButtons.OK, MessageBoxIcon.Stop)
            txtFName.Focus()
            Exit Sub
        Else
            strFname = txtFName.Text
        End If
        If String.IsNullOrEmpty(txtLName.Text) Then
            MessageBox.Show("Empty Last Name !", "Error", MessageBoxButtons.OK, MessageBoxIcon.Stop)
            txtLName.Focus()
            Exit Sub
        Else
            strLname = txtLName.Text
        End If
        If String.IsNullOrEmpty(txtAddUserPhoto.Text) Then
            MessageBox.Show("Empty User Photo Path !", "Error", MessageBoxButtons.OK, MessageBoxIcon.Stop)
            txtAddUserPhoto.Focus()
            Exit Sub
        Else
            strUserPhoto = txtAddUserPhoto.Text
            picPfp.ImageLocation = txtAddUserPhoto.Text
        End If
        If String.IsNullOrEmpty(txtUserIncome.Text) Then
            MessageBox.Show("Empty Income !", "Error", MessageBoxButtons.OK, MessageBoxIcon.Stop)
            txtUserIncome.Focus()
            Exit Sub
            decUserIncome = txtUserIncome.Text
        End If
        If String.IsNullOrEmpty(txtBffName.Text) Then
            MessageBox.Show("Empty Bff Name !", "Error", MessageBoxButtons.OK, MessageBoxIcon.Stop)
            txtBffName.Focus()
            Exit Sub
        Else
            strBffName = txtBffName.Text
        End If
        If radFemale.Checked = True Then
            strUserGender = "Female"
        Else
            strUserGender = "Male"
        End If
        If chkStudent.Checked Then
            bolUserStudent = True
        End If
        Try
            decUserIncome = txtUserIncome.Text
            txtUserIncome.Text = decUserIncome.ToString("c3")
        Catch ex As Exception
            MessageBox.Show("Enter Numbers !", "Error", MessageBoxButtons.OK, MessageBoxIcon.Stop)
            txtUserIncome.Clear()
            txtUserIncome.Focus()
            Exit Sub
        End Try
        frmConfirmUser.ShowDialog()
    End Sub
    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.Close()
    End Sub
    Private Sub btnBrowse_Click(sender As Object, e As EventArgs) Handles btnBrowse.Click
        ofdBrowse.InitialDirectory = "C:\"
        ofdBrowse.ShowDialog()
        ofdBrowse.Filter = "Images|*.JPG;*.JPEG;*.PNG|JPG|*.JPG|PNG|*.PNG|JPEG|*.JPEG)"
        txtAddUserPhoto.Text = ofdBrowse.FileName
        picPfp.ImageLocation = ofdBrowse.FileName
    End Sub
    Private Sub btnShowPwd_MouseDown(sender As Object, e As EventArgs) Handles btnShowPwd.MouseDown, btnShowPwd.KeyDown
        txtPwd.PasswordChar = ""
        txtConfirmPwd.PasswordChar = ""
        strPwd = txtPwd.Text
        strConfirmPwd = txtConfirmPwd.Text
        btnShowPwd.Text = "Hide"
    End Sub
    Private Sub btnShowPwd_MouseUp(sender As Object, e As EventArgs) Handles btnShowPwd.MouseUp, btnShowPwd.KeyUp
        txtPwd.PasswordChar = "*"
        txtConfirmPwd.PasswordChar = "*"
        strPwd = txtPwd.Text
        strConfirmPwd = txtConfirmPwd.Text
        btnShowPwd.Text = "Show"
    End Sub
End Class