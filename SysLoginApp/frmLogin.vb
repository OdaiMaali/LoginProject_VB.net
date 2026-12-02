Public Class frmLogin
    Private Sub btnEnter_Click(sender As Object, e As EventArgs) Handles btnEnter.Click
        If String.IsNullOrEmpty(txtUserName.Text) Then
            MessageBox.Show("Empty UserName", "Error Login", MessageBoxButtons.OK, MessageBoxIcon.Stop)
            txtUserName.Focus()
            Exit Sub
        End If
        If String.IsNullOrEmpty(txtPwd.Text) Then
            MessageBox.Show("Empty Password", "Error Login", MessageBoxButtons.OK, MessageBoxIcon.Stop)
            txtPwd.Focus()
            Exit Sub
        End If
        userinfo_strUserName = txtUserName.Text
        userinfo_strPwd = txtPwd.Text
        If userinfo_strUserName = "Odai" And userinfo_strPwd = "123" Then
            LoginAttempt = 1
            Me.Hide()
            frmMain.ShowDialog()
            Me.Close()
        Else
            LoginAttempt += 1
            If LoginAttempt >= 3 Then
                MessageBox.Show("Exceeded Login Entries !", "Error", MessageBoxButtons.OK, MessageBoxIcon.Stop)
                Me.Close()
            Else
                MessageBox.Show("Wrong Credintials !", "Error", MessageBoxButtons.OK, MessageBoxIcon.Stop)
                txtPwd.Clear()
                txtUserName.Clear()
                txtUserName.Focus()
            End If
        End If
    End Sub
    Private Sub btnCancel_Click(sender As Object, e As MouseEventArgs) Handles btnCancel.Click
        Me.Close()
    End Sub
    Private Sub btnShowPwd_MouseDown(sender As Object, e As EventArgs) Handles btnShowPwd.MouseDown, btnShowPwd.KeyDown
        txtPwd.PasswordChar = ""
        btnShowPwd.Text = "Hide"
    End Sub
    Private Sub btnShowPwd_MouseUp(sender As Object, e As EventArgs) Handles btnShowPwd.MouseUp, btnShowPwd.KeyUp
        txtPwd.PasswordChar = "*"
        btnShowPwd.Text = "Show"
    End Sub
End Class
