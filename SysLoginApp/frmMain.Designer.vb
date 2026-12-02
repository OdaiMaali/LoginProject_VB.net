<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmMain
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
        Me.btnExit = New System.Windows.Forms.Button()
        Me.lblWelcome = New System.Windows.Forms.Label()
        Me.mnufrmMain = New System.Windows.Forms.MenuStrip()
        Me.UsersToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.AddUserToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.UpdateToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.DeleteToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.SystemToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.AboutToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ExitToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.pnlAbout = New System.Windows.Forms.Panel()
        Me.lblAbout3 = New System.Windows.Forms.Label()
        Me.lblAbout2 = New System.Windows.Forms.Label()
        Me.lblAbout = New System.Windows.Forms.Label()
        Me.mnufrmMain.SuspendLayout()
        Me.pnlAbout.SuspendLayout()
        Me.SuspendLayout()
        '
        'btnExit
        '
        Me.btnExit.Location = New System.Drawing.Point(656, 393)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(132, 45)
        Me.btnExit.TabIndex = 1
        Me.btnExit.Text = "E&xit"
        Me.btnExit.UseVisualStyleBackColor = True
        '
        'lblWelcome
        '
        Me.lblWelcome.AutoSize = True
        Me.lblWelcome.Font = New System.Drawing.Font("Microsoft Sans Serif", 25.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblWelcome.Location = New System.Drawing.Point(210, 191)
        Me.lblWelcome.Name = "lblWelcome"
        Me.lblWelcome.Size = New System.Drawing.Size(202, 48)
        Me.lblWelcome.TabIndex = 1
        Me.lblWelcome.Text = "Welcome"
        '
        'mnufrmMain
        '
        Me.mnufrmMain.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.mnufrmMain.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.UsersToolStripMenuItem, Me.SystemToolStripMenuItem})
        Me.mnufrmMain.Location = New System.Drawing.Point(0, 0)
        Me.mnufrmMain.Name = "mnufrmMain"
        Me.mnufrmMain.Size = New System.Drawing.Size(800, 28)
        Me.mnufrmMain.TabIndex = 0
        '
        'UsersToolStripMenuItem
        '
        Me.UsersToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.AddUserToolStripMenuItem, Me.UpdateToolStripMenuItem, Me.DeleteToolStripMenuItem})
        Me.UsersToolStripMenuItem.Name = "UsersToolStripMenuItem"
        Me.UsersToolStripMenuItem.Size = New System.Drawing.Size(58, 24)
        Me.UsersToolStripMenuItem.Text = "Users"
        '
        'AddUserToolStripMenuItem
        '
        Me.AddUserToolStripMenuItem.Name = "AddUserToolStripMenuItem"
        Me.AddUserToolStripMenuItem.Size = New System.Drawing.Size(174, 26)
        Me.AddUserToolStripMenuItem.Text = "Add User"
        '
        'UpdateToolStripMenuItem
        '
        Me.UpdateToolStripMenuItem.Name = "UpdateToolStripMenuItem"
        Me.UpdateToolStripMenuItem.Size = New System.Drawing.Size(174, 26)
        Me.UpdateToolStripMenuItem.Text = "Update User"
        '
        'DeleteToolStripMenuItem
        '
        Me.DeleteToolStripMenuItem.Name = "DeleteToolStripMenuItem"
        Me.DeleteToolStripMenuItem.Size = New System.Drawing.Size(174, 26)
        Me.DeleteToolStripMenuItem.Text = "Delete"
        '
        'SystemToolStripMenuItem
        '
        Me.SystemToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.AboutToolStripMenuItem, Me.ExitToolStripMenuItem})
        Me.SystemToolStripMenuItem.Name = "SystemToolStripMenuItem"
        Me.SystemToolStripMenuItem.Size = New System.Drawing.Size(70, 24)
        Me.SystemToolStripMenuItem.Text = "System"
        '
        'AboutToolStripMenuItem
        '
        Me.AboutToolStripMenuItem.Name = "AboutToolStripMenuItem"
        Me.AboutToolStripMenuItem.Size = New System.Drawing.Size(133, 26)
        Me.AboutToolStripMenuItem.Text = "About"
        '
        'ExitToolStripMenuItem
        '
        Me.ExitToolStripMenuItem.Name = "ExitToolStripMenuItem"
        Me.ExitToolStripMenuItem.Size = New System.Drawing.Size(133, 26)
        Me.ExitToolStripMenuItem.Text = "Exit"
        '
        'pnlAbout
        '
        Me.pnlAbout.BackColor = System.Drawing.Color.Black
        Me.pnlAbout.Controls.Add(Me.lblAbout3)
        Me.pnlAbout.Controls.Add(Me.lblAbout2)
        Me.pnlAbout.Controls.Add(Me.lblAbout)
        Me.pnlAbout.Location = New System.Drawing.Point(218, 31)
        Me.pnlAbout.Name = "pnlAbout"
        Me.pnlAbout.Size = New System.Drawing.Size(214, 78)
        Me.pnlAbout.TabIndex = 4
        '
        'lblAbout3
        '
        Me.lblAbout3.AutoSize = True
        Me.lblAbout3.BackColor = System.Drawing.Color.Black
        Me.lblAbout3.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.lblAbout3.Location = New System.Drawing.Point(3, 52)
        Me.lblAbout3.Name = "lblAbout3"
        Me.lblAbout3.Size = New System.Drawing.Size(119, 16)
        Me.lblAbout3.TabIndex = 2
        Me.lblAbout3.Text = "All Right Reserved"
        '
        'lblAbout2
        '
        Me.lblAbout2.AutoSize = True
        Me.lblAbout2.BackColor = System.Drawing.Color.Black
        Me.lblAbout2.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.lblAbout2.Location = New System.Drawing.Point(3, 26)
        Me.lblAbout2.Name = "lblAbout2"
        Me.lblAbout2.Size = New System.Drawing.Size(68, 16)
        Me.lblAbout2.TabIndex = 1
        Me.lblAbout2.Text = "Login App"
        '
        'lblAbout
        '
        Me.lblAbout.AutoSize = True
        Me.lblAbout.BackColor = System.Drawing.Color.Black
        Me.lblAbout.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.lblAbout.Location = New System.Drawing.Point(3, 0)
        Me.lblAbout.Name = "lblAbout"
        Me.lblAbout.Size = New System.Drawing.Size(132, 16)
        Me.lblAbout.TabIndex = 0
        Me.lblAbout.Text = "Done by : Odai Maali"
        '
        'frmMain
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.pnlAbout)
        Me.Controls.Add(Me.lblWelcome)
        Me.Controls.Add(Me.btnExit)
        Me.Controls.Add(Me.mnufrmMain)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
        Me.MainMenuStrip = Me.mnufrmMain
        Me.Name = "frmMain"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.mnufrmMain.ResumeLayout(False)
        Me.mnufrmMain.PerformLayout()
        Me.pnlAbout.ResumeLayout(False)
        Me.pnlAbout.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents btnExit As Button
    Friend WithEvents lblWelcome As Label
    Friend WithEvents mnufrmMain As MenuStrip
    Friend WithEvents UsersToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents AddUserToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents UpdateToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents DeleteToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents SystemToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents AboutToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ExitToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents pnlAbout As Panel
    Friend WithEvents lblAbout As Label
    Friend WithEvents lblAbout3 As Label
    Friend WithEvents lblAbout2 As Label
End Class
