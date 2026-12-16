Imports System
Imports System.Configuration
Imports System.Windows.Forms
Imports MySql.Data.MySqlClient

Namespace TokoRotiVB
    Partial Public Class FrmLogin
        Private Const DefaultConnStr As String = "Server=localhost;Database=toko_roti_roti;Uid=root;Pwd=;CharacterSet=utf8mb4;"

        Public Sub New()
            InitializeComponent()
            AddHandler btnLogin.Click, AddressOf btnLogin_Click
            AddHandler Me.Shown, Sub(sender, e) txtUsername.Focus()
        End Sub

        Private Sub btnLogin_Click(sender As Object, e As EventArgs)
            Login()
        End Sub

        Private Shared Function BuildConnectionString(userId As String, password As String) As String
            Dim baseSetting = ConfigurationManager.ConnectionStrings("TokoRotiDB")
            Dim baseConnStr As String = If(baseSetting IsNot Nothing AndAlso Not String.IsNullOrWhiteSpace(baseSetting.ConnectionString),
                                           baseSetting.ConnectionString, DefaultConnStr)
            Dim builder As New MySqlConnectionStringBuilder(baseConnStr) With {
                .UserID = userId,
                .Password = password,
                .ConnectionTimeout = 6,
                .CharacterSet = "utf8mb4"
            }
            Return builder.ConnectionString
        End Function

        Private Shared Function TryTestConnection(connStr As String, ByRef authFailed As Boolean) As Boolean
            authFailed = False
            Try
                Using connection As New MySqlConnection(connStr)
                    connection.Open()
                    Using command As New MySqlCommand("SELECT 1", connection)
                        command.ExecuteScalar()
                    End Using
                End Using
                Return True
            Catch ex As MySqlException When ex.Number = 1045 OrElse ex.Number = 1044
                authFailed = True
                Return False
            End Try
        End Function

        Private Shared Function CekAkunAplikasi(username As String, password As String, ByRef role As String) As Boolean
            If (String.Equals(username, "owner_toko_roti", StringComparison.OrdinalIgnoreCase) OrElse
                String.Equals(username, "owner", StringComparison.OrdinalIgnoreCase)) AndAlso
                password = "owner123" Then
                role = "Owner"
                Return True
            End If

            If (String.Equals(username, "kasir_toko_roti", StringComparison.OrdinalIgnoreCase) OrElse
                String.Equals(username, "kasir", StringComparison.OrdinalIgnoreCase)) AndAlso
                password = "kasir123" Then
                role = "Kasir"
                Return True
            End If

            role = String.Empty
            Return False
        End Function

        Private Shared Sub MuatInfoKaryawan(connStr As String, username As String, ByRef karyawanId As Integer?, ByRef roleDb As String)
            karyawanId = Nothing
            roleDb = String.Empty
            Try
                Using connection As New MySqlConnection(connStr)
                    connection.Open()
                    Using cmd As New MySqlCommand("SELECT id_karyawan, role FROM karyawan WHERE LOWER(nama) = LOWER(@nama) LIMIT 1", connection)
                        cmd.Parameters.AddWithValue("@nama", username)
                        Using reader = cmd.ExecuteReader()
                            If reader.Read() Then
                                karyawanId = reader.GetInt32(reader.GetOrdinal("id_karyawan"))
                                roleDb = reader.GetString(reader.GetOrdinal("role"))
                            End If
                        End Using
                    End Using
                End Using
            Catch
                ' Abaikan jika tabel karyawan belum memiliki data yang cocok.
            End Try
        End Sub

        Private Sub Login()
            Dim username As String = txtUsername.Text.Trim()
            Dim password As String = txtPassword.Text
            Dim inginOwner As Boolean = chkLoginOwner.Checked

            If String.IsNullOrWhiteSpace(username) Then
                MessageBox.Show("Username wajib diisi.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtUsername.Focus()
                Return
            End If

            If String.IsNullOrEmpty(password) AndAlso Not String.Equals(username, "root", StringComparison.OrdinalIgnoreCase) Then
                MessageBox.Show("Password wajib diisi.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtPassword.Focus()
                Return
            End If

            Try
                Dim activeConnStr As String = BuildConnectionString(username, password)
                Dim role As String = "Kasir"
                Dim authFailed As Boolean = False

                ' 1. Coba autentikasi langsung sebagai user MySQL.
                If TryTestConnection(activeConnStr, authFailed) Then
                    Dim isRoot As Boolean = String.Equals(username, "root", StringComparison.OrdinalIgnoreCase)
                    Dim isOwnerUser As Boolean = String.Equals(username, "owner_toko_roti", StringComparison.OrdinalIgnoreCase) OrElse
                                                 String.Equals(username, "owner", StringComparison.OrdinalIgnoreCase)
                    If isOwnerUser OrElse (isRoot AndAlso inginOwner) Then
                        role = "Owner"
                    Else
                        role = "Kasir"
                    End If
                ElseIf authFailed Then
                    ' 2. Fallback untuk lingkungan XAMPP lokal (root tanpa password) dengan verifikasi akun aplikasi.
                    Dim appRole As String = String.Empty
                    If Not CekAkunAplikasi(username, password, appRole) Then
                        MessageBox.Show("Username atau password salah." & Environment.NewLine & Environment.NewLine &
                                        "Gunakan user MySQL yang valid, atau akun aplikasi:" & Environment.NewLine &
                                        "- Owner: owner_toko_roti / owner123" & Environment.NewLine &
                                        "- Kasir: kasir / kasir123",
                                        "Login Gagal", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        txtPassword.Clear()
                        txtPassword.Focus()
                        Return
                    End If

                    activeConnStr = BuildConnectionString("root", "")
                    Dim rootAuthFailed As Boolean = False
                    If Not TryTestConnection(activeConnStr, rootAuthFailed) Then
                        MessageBox.Show("Tidak dapat terhubung ke server MySQL lokal. Pastikan layanan MySQL/XAMPP sudah berjalan.",
                                        "Koneksi Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        Return
                    End If
                    role = appRole
                End If

                ' Cocokkan data opsional di tabel karyawan (jika sudah diisi).
                Dim karyawanId As Integer? = Nothing
                Dim roleDb As String = String.Empty
                MuatInfoKaryawan(activeConnStr, username, karyawanId, roleDb)
                If Not String.IsNullOrEmpty(roleDb) Then
                    role = roleDb
                End If

                ' Validasi checkbox "Login as owner".
                If inginOwner AndAlso Not String.Equals(role, "Owner", StringComparison.OrdinalIgnoreCase) Then
                    MessageBox.Show("Akun '" & username & "' tidak memiliki hak akses Owner.",
                                    "Akses Ditolak", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    txtPassword.Clear()
                    txtPassword.Focus()
                    Return
                End If

                AppSession.ConnectionString = activeConnStr
                AppSession.Username = username
                AppSession.KaryawanId = karyawanId
                AppSession.Role = role

                txtPassword.Clear()
                Dim dashboard As New FrmDashboard()
                AddHandler dashboard.FormClosed, Sub(sender2, e2)
                                                     If Not IsDisposed Then
                                                         AppSession.Clear()
                                                         Show()
                                                         txtPassword.Clear()
                                                         txtUsername.Focus()
                                                     End If
                                                 End Sub
                Hide()
                dashboard.Show()
            Catch ex As MySqlException
                MessageBox.Show("Tidak dapat terhubung ke MySQL. Periksa server, nama database, dan hak akses." &
                                Environment.NewLine & Environment.NewLine & ex.Message,
                                "Login Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Catch ex As Exception
                UiHelpers.ShowError(ex, "Login gagal")
            End Try
        End Sub
    End Class
End Namespace
