Public Class frmMain
    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Application.Exit()
    End Sub

    Private Sub FrmMain_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblWelcome.Text = "Welcome " & userinfo_strUserName & " !!"
        'picPfp.ImageLocation = strUserPhoto
        pnlAbout.Hide()
    End Sub

    Private Sub ExitToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExitToolStripMenuItem.Click
        Application.Exit()
    End Sub

    Private Sub AddUserToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AddUserToolStripMenuItem.Click
        frmAddUser.ShowDialog()
    End Sub

    Private Sub AboutToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AboutToolStripMenuItem.MouseHover
        pnlAbout.Show()
    End Sub
    Private Sub AboutToolStripMenuItem_MouseLeave(sender As Object, e As EventArgs) Handles AboutToolStripMenuItem.MouseLeave
        pnlAbout.Hide()
    End Sub
End Class