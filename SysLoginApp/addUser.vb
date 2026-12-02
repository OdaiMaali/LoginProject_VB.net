Imports System.Diagnostics.Eventing.Reader

Public Class frmAddUser
    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.Close()
    End Sub
    Private Sub btnBrowse_Click(sender As Object, e As EventArgs) Handles btnBrowse.Click
        ofdUserPhoto.InitialDirectory = "C:\"
        picUserPhoto.ImageLocation = ofdUserPhoto.FileName
        ofdUserPhoto.Filter = "Images|*.JPG;*.JPEG;*.PNG|JPG|*.JPG|PNG|*.PNG|JPEG|*.JPEG)"
        ofdUserPhoto.ShowDialog()
        txtAddUserPhoto.Text = ofdUserPhoto.FileName
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If String.IsNullOrEmpty(txtUserName.Text) Then
            MessageBox.Show("Empty Username !!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Stop)
            txtUserName.Focus()
        End If
        strUsername = txtUserName.Text
        If String.IsNullOrEmpty(txtPwd.Text) Then
            MessageBox.Show("Empty Password !!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Stop)
            txtPwd.Focus()
        ElseIf String.IsNullOrEmpty(txtConfirmPwd.Text) Then
            MessageBox.Show("Empty Confirm Password !!", "Error")
            txtConfirmPwd.Focus()
        ElseIf txtConfirmPwd.Text = txtPwd.Text Then
            strPwd = txtPwd.Text
        Else MessageBox.Show("Passwords Dont Match !!", "Error")
            txtPwd.Clear()
            txtConfirmPwd.Clear()
            txtPwd.Focus()
        End If
        If radFemale.Checked = True Then
            strUserGender = "Female"
        Else
            strUserGender = "Male"
        End If
        If chkStudent.Checked Then
            bolUserStudent = True
        End If
    End Sub
End Class