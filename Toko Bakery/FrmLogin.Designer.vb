Imports System.ComponentModel
Imports System.Drawing
Imports System.Windows.Forms

Namespace TokoRotiVB
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class FrmLogin
        Inherits System.Windows.Forms.Form

        Private components As IContainer

        <System.Diagnostics.DebuggerNonUserCode()>
        Protected Overrides Sub Dispose(disposing As Boolean)
            If disposing AndAlso components IsNot Nothing Then components.Dispose()
            MyBase.Dispose(disposing)
        End Sub

        <System.Diagnostics.DebuggerStepThrough()>
        Private Sub InitializeComponent()
            Me.pnlLogin = New System.Windows.Forms.Panel()
            Me.tlpLogin = New System.Windows.Forms.TableLayoutPanel()
            Me.lblJudul = New System.Windows.Forms.Label()
            Me.lblUsername = New System.Windows.Forms.Label()
            Me.txtUsername = New System.Windows.Forms.TextBox()
            Me.lblPassword = New System.Windows.Forms.Label()
            Me.txtPassword = New System.Windows.Forms.TextBox()
            Me.chkLoginOwner = New System.Windows.Forms.CheckBox()
            Me.btnLogin = New System.Windows.Forms.Button()
            Me.tlpMain = New System.Windows.Forms.TableLayoutPanel()
            Me.pnlLogin.SuspendLayout()
            Me.tlpLogin.SuspendLayout()
            Me.tlpMain.SuspendLayout()
            Me.SuspendLayout()
            '
            'pnlLogin
            '
            Me.pnlLogin.BackColor = System.Drawing.Color.White
            Me.pnlLogin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
            Me.pnlLogin.Controls.Add(Me.tlpLogin)
            Me.pnlLogin.Dock = System.Windows.Forms.DockStyle.Fill
            Me.pnlLogin.Location = New System.Drawing.Point(57, 53)
            Me.pnlLogin.Name = "pnlLogin"
            Me.pnlLogin.Size = New System.Drawing.Size(426, 394)
            Me.pnlLogin.TabIndex = 0
            '
            'tlpLogin
            '
            Me.tlpLogin.AutoSize = True
            Me.tlpLogin.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
            Me.tlpLogin.ColumnCount = 3
            Me.tlpLogin.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 10.0!))
            Me.tlpLogin.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 80.0!))
            Me.tlpLogin.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 10.0!))
            Me.tlpLogin.Controls.Add(Me.lblJudul, 0, 1)
            Me.tlpLogin.Controls.Add(Me.lblUsername, 1, 3)
            Me.tlpLogin.Controls.Add(Me.txtUsername, 1, 4)
            Me.tlpLogin.Controls.Add(Me.lblPassword, 1, 6)
            Me.tlpLogin.Controls.Add(Me.txtPassword, 1, 7)
            Me.tlpLogin.Controls.Add(Me.chkLoginOwner, 1, 8)
            Me.tlpLogin.Controls.Add(Me.btnLogin, 1, 9)
            Me.tlpLogin.Dock = System.Windows.Forms.DockStyle.Fill
            Me.tlpLogin.Location = New System.Drawing.Point(0, 0)
            Me.tlpLogin.Name = "tlpLogin"
            Me.tlpLogin.RowCount = 11
            Me.tlpLogin.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25.0!))
            Me.tlpLogin.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 45.0!))
            Me.tlpLogin.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60.0!))
            Me.tlpLogin.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24.0!))
            Me.tlpLogin.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 27.0!))
            Me.tlpLogin.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22.0!))
            Me.tlpLogin.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24.0!))
            Me.tlpLogin.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 27.0!))
            Me.tlpLogin.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28.0!))
            Me.tlpLogin.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42.0!))
            Me.tlpLogin.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
            Me.tlpLogin.Size = New System.Drawing.Size(424, 392)
            Me.tlpLogin.TabIndex = 1
            '
            'lblJudul
            '
            Me.tlpLogin.SetColumnSpan(Me.lblJudul, 3)
            Me.lblJudul.Dock = System.Windows.Forms.DockStyle.Fill
            Me.lblJudul.Font = New System.Drawing.Font("Segoe UI", 20.0!, System.Drawing.FontStyle.Bold)
            Me.lblJudul.ForeColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(47, Byte), Integer), CType(CType(70, Byte), Integer))
            Me.lblJudul.Location = New System.Drawing.Point(3, 25)
            Me.lblJudul.Name = "lblJudul"
            Me.lblJudul.Size = New System.Drawing.Size(418, 45)
            Me.lblJudul.TabIndex = 1
            Me.lblJudul.Text = "Sistem Kasir Toko Roti"
            Me.lblJudul.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
            '
            'lblUsername
            '
            Me.lblUsername.Dock = System.Windows.Forms.DockStyle.Fill
            Me.lblUsername.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
            Me.lblUsername.ForeColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(55, Byte), Integer), CType(CType(65, Byte), Integer))
            Me.lblUsername.Location = New System.Drawing.Point(45, 130)
            Me.lblUsername.Name = "lblUsername"
            Me.lblUsername.Size = New System.Drawing.Size(333, 24)
            Me.lblUsername.TabIndex = 2
            Me.lblUsername.Text = "Username"
            Me.lblUsername.TextAlign = System.Drawing.ContentAlignment.BottomLeft
            '
            'txtUsername
            '
            Me.txtUsername.Dock = System.Windows.Forms.DockStyle.Fill
            Me.txtUsername.Location = New System.Drawing.Point(45, 157)
            Me.txtUsername.Name = "txtUsername"
            Me.txtUsername.Size = New System.Drawing.Size(333, 27)
            Me.txtUsername.TabIndex = 3
            '
            'lblPassword
            '
            Me.lblPassword.Dock = System.Windows.Forms.DockStyle.Fill
            Me.lblPassword.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
            Me.lblPassword.ForeColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(55, Byte), Integer), CType(CType(65, Byte), Integer))
            Me.lblPassword.Location = New System.Drawing.Point(45, 203)
            Me.lblPassword.Name = "lblPassword"
            Me.lblPassword.Size = New System.Drawing.Size(333, 24)
            Me.lblPassword.TabIndex = 4
            Me.lblPassword.Text = "Password"
            Me.lblPassword.TextAlign = System.Drawing.ContentAlignment.BottomLeft
            '
            'txtPassword
            '
            Me.txtPassword.Dock = System.Windows.Forms.DockStyle.Fill
            Me.txtPassword.Location = New System.Drawing.Point(45, 230)
            Me.txtPassword.Name = "txtPassword"
            Me.txtPassword.Size = New System.Drawing.Size(333, 27)
            Me.txtPassword.TabIndex = 5
            Me.txtPassword.UseSystemPasswordChar = True
            '
            'chkLoginOwner
            '
            Me.chkLoginOwner.Dock = System.Windows.Forms.DockStyle.Fill
            Me.chkLoginOwner.Font = New System.Drawing.Font("Segoe UI", 9.0!)
            Me.chkLoginOwner.ForeColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(55, Byte), Integer), CType(CType(65, Byte), Integer))
            Me.chkLoginOwner.Location = New System.Drawing.Point(45, 257)
            Me.chkLoginOwner.Name = "chkLoginOwner"
            Me.chkLoginOwner.Size = New System.Drawing.Size(333, 22)
            Me.chkLoginOwner.TabIndex = 6
            Me.chkLoginOwner.Text = "Login as owner"
            Me.chkLoginOwner.UseVisualStyleBackColor = True
            '
            'btnLogin
            '
            Me.btnLogin.AutoSize = True
            Me.btnLogin.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
            Me.btnLogin.BackColor = System.Drawing.Color.FromArgb(CType(CType(43, Byte), Integer), CType(CType(94, Byte), Integer), CType(CType(142, Byte), Integer))
            Me.btnLogin.Cursor = System.Windows.Forms.Cursors.Hand
            Me.btnLogin.Dock = System.Windows.Forms.DockStyle.Fill
            Me.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat
            Me.btnLogin.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
            Me.btnLogin.ForeColor = System.Drawing.Color.White
            Me.btnLogin.Location = New System.Drawing.Point(45, 285)
            Me.btnLogin.Name = "btnLogin"
            Me.btnLogin.Size = New System.Drawing.Size(333, 36)
            Me.btnLogin.TabIndex = 7
            Me.btnLogin.Text = "Masuk"
            Me.btnLogin.UseVisualStyleBackColor = False
            '
            'tlpMain
            '
            Me.tlpMain.ColumnCount = 3
            Me.tlpMain.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 10.0!))
            Me.tlpMain.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 80.0!))
            Me.tlpMain.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 10.0!))
            Me.tlpMain.Controls.Add(Me.pnlLogin, 1, 1)
            Me.tlpMain.Dock = System.Windows.Forms.DockStyle.Fill
            Me.tlpMain.Location = New System.Drawing.Point(0, 0)
            Me.tlpMain.Name = "tlpMain"
            Me.tlpMain.RowCount = 3
            Me.tlpMain.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10.0!))
            Me.tlpMain.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 80.0!))
            Me.tlpMain.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10.0!))
            Me.tlpMain.Size = New System.Drawing.Size(540, 500)
            Me.tlpMain.TabIndex = 0
            '
            'FrmLogin
            '
            Me.AcceptButton = Me.btnLogin
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 20.0!)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
            Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(250, Byte), Integer))
            Me.ClientSize = New System.Drawing.Size(540, 500)
            Me.Controls.Add(Me.tlpMain)
            Me.Font = New System.Drawing.Font("Segoe UI", 9.0!)
            Me.MaximizeBox = False
            Me.MinimumSize = New System.Drawing.Size(540, 498)
            Me.Name = "FrmLogin"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
            Me.Text = "Login - Sistem Kasir Toko Roti"
            Me.pnlLogin.ResumeLayout(False)
            Me.pnlLogin.PerformLayout()
            Me.tlpLogin.ResumeLayout(False)
            Me.tlpLogin.PerformLayout()
            Me.tlpMain.ResumeLayout(False)
            Me.ResumeLayout(False)

        End Sub

        Friend WithEvents pnlLogin As System.Windows.Forms.Panel
        Friend WithEvents lblJudul As System.Windows.Forms.Label
        Friend WithEvents lblUsername As System.Windows.Forms.Label
        Friend WithEvents txtUsername As System.Windows.Forms.TextBox
        Friend WithEvents lblPassword As System.Windows.Forms.Label
        Friend WithEvents txtPassword As System.Windows.Forms.TextBox
        Friend WithEvents chkLoginOwner As System.Windows.Forms.CheckBox ' <--- ADDED DECLARATION
        Friend WithEvents btnLogin As System.Windows.Forms.Button
        Friend WithEvents tlpMain As System.Windows.Forms.TableLayoutPanel
        Friend WithEvents tlpLogin As System.Windows.Forms.TableLayoutPanel
    End Class
End Namespace