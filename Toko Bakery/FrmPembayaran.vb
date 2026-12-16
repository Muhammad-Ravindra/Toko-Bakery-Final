Imports System
Imports System.Globalization
Imports System.Text
Imports System.Windows.Forms
Imports MySql.Data.MySqlClient

Namespace TokoRotiVB
    Partial Public Class FrmPembayaran
        Private _sisaTerpilih As Decimal = 0D

        Public Sub New()
            InitializeComponent()
            UiHelpers.ConfigureGrid(dgvRiwayatBayar)
            cmbJenisBayar.SelectedItem = "DP"
            cmbMetode.SelectedItem = "transfer"
            dtpTanggalBayar.Value = Date.Today

            AddHandler btnBayar.Click, Sub(sender, e) SimpanPembayaran()
            AddHandler btnBersihkan.Click, Sub(sender, e) Bersihkan()
            AddHandler cmbPesanan.SelectedIndexChanged, Sub(sender, e) MuatRingkasan()
            AddHandler chkTampilkanLunas.CheckedChanged, Sub(sender, e) MuatPesanan()
            AddHandler numJumlahBayar.KeyPress, AddressOf NumberOnly_KeyPress
            AddHandler numJumlahBayar.TextChanged, Sub(sender, e) TentukanJenisOtomatis()
            AddHandler numJumlahBayar.Leave, AddressOf FormatJumlahBayar_Leave
            AddHandler Me.Load, Sub(sender, e)
                                    If AppSession.IsOwner Then
                                        MessageBox.Show("Menu Pembayaran hanya dapat diakses oleh Kasir.", "Akses Ditolak", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                        Close()
                                        Return
                                    End If
                                    MuatPesanan()
                                End Sub
        End Sub

        Private Sub NumberOnly_KeyPress(sender As Object, e As KeyPressEventArgs)
            If Not Char.IsControl(e.KeyChar) AndAlso Not Char.IsDigit(e.KeyChar) Then
                e.Handled = True
            End If
        End Sub

        Private Shared Function ExtractDigits(text As String) As String
            If String.IsNullOrEmpty(text) Then Return String.Empty
            Dim sb As New StringBuilder(text.Length)
            For Each c As Char In text
                If Char.IsDigit(c) Then sb.Append(c)
            Next
            Return sb.ToString()
        End Function

        Private Function GetJumlahBayar() As Decimal
            Dim digits As String = ExtractDigits(numJumlahBayar.Text)
            If digits.Length = 0 Then Return 0D
            Dim val As Decimal
            If Decimal.TryParse(digits, NumberStyles.None, CultureInfo.InvariantCulture, val) Then
                Return val
            End If
            Return 0D
        End Function

        Private Sub FormatJumlahBayar_Leave(sender As Object, e As EventArgs)
            Dim nilai As Decimal = GetJumlahBayar()
            If _sisaTerpilih > 0D AndAlso nilai > _sisaTerpilih Then
                nilai = _sisaTerpilih
            End If
            numJumlahBayar.Text = UiHelpers.FormatRupiah(nilai)
        End Sub

        ' Jumlah = sisa tagihan -> LUNAS, kurang dari sisa -> DP.
        Private Sub TentukanJenisOtomatis()
            If _sisaTerpilih <= 0D Then Return
            cmbJenisBayar.SelectedItem = If(GetJumlahBayar() >= _sisaTerpilih, "LUNAS", "DP")
        End Sub

        Private Sub AturKolomRiwayat()
            Dim judul As New Dictionary(Of String, String) From {
                {"tgl_bayar", "Tanggal"},
                {"jumlah", "Jumlah (Rp)"},
                {"metode", "Metode"},
                {"jenis", "Jenis"}
            }
            For Each col As DataGridViewColumn In dgvRiwayatBayar.Columns
                Dim teks As String = Nothing
                If judul.TryGetValue(col.DataPropertyName, teks) Then col.HeaderText = teks
            Next
            If dgvRiwayatBayar.Columns.Contains("jumlah") Then
                UiHelpers.FormatMoneyColumn(dgvRiwayatBayar.Columns("jumlah"))
            End If
            If dgvRiwayatBayar.Columns.Contains("tgl_bayar") Then
                UiHelpers.FormatDateColumn(dgvRiwayatBayar.Columns("tgl_bayar"))
            End If
        End Sub

        Private Function IdPesananTerpilih() As Integer?
            If cmbPesanan.SelectedValue Is Nothing Then Return Nothing
            Dim id As Integer
            If Integer.TryParse(Convert.ToString(cmbPesanan.SelectedValue), id) AndAlso id > 0 Then Return id
            Return Nothing
        End Function

        Private Sub SetInputBayarEnabled(aktif As Boolean)
            numJumlahBayar.Enabled = aktif
            dtpTanggalBayar.Enabled = aktif
            cmbMetode.Enabled = aktif
            cmbJenisBayar.Enabled = aktif
            btnBayar.Enabled = aktif
        End Sub

        Private Sub MuatPesanan()
            Try
                Dim filterSisa As String = If(chkTampilkanLunas.Checked, String.Empty, "ps.sisa > 0 AND ")
                Dim sql As String =
                    "SELECT ps.id_pesanan, CONCAT('Pesanan #', ps.id_pesanan, ' - ', pl.nama, " &
                    "CASE WHEN ps.sisa <= 0 THEN ' [LUNAS]' ELSE '' END) AS pilihan " &
                    "FROM pesanan ps INNER JOIN pelanggan pl ON pl.id_pelanggan = ps.id_pelanggan " &
                    "WHERE " & filterSisa & "ps.status_pesanan <> 'BATAL' AND pl.is_deleted = 0 " &
                    "ORDER BY ps.id_pesanan DESC"

                Dim table = Database.Query(sql)
                cmbPesanan.DataSource = table
                cmbPesanan.DisplayMember = "pilihan"
                cmbPesanan.ValueMember = "id_pesanan"
                MuatRingkasan()
            Catch ex As Exception
                UiHelpers.ShowError(ex, "Gagal memuat daftar pesanan")
            End Try
        End Sub

        Private Sub MuatRingkasan()
            Dim id As Integer? = IdPesananTerpilih()
            If Not id.HasValue Then
                _sisaTerpilih = 0D
                txtPelanggan.Clear()
                txtTotal.Clear()
                txtSudahBayar.Clear()
                txtSisaTagihan.Clear()
                numJumlahBayar.Text = "0"
                dgvRiwayatBayar.DataSource = Nothing
                SetInputBayarEnabled(False)
                Return
            End If

            Try
                Dim header = Database.Query("SELECT pl.nama, ps.total, ps.sisa FROM pesanan ps INNER JOIN pelanggan pl ON pl.id_pelanggan=ps.id_pelanggan WHERE ps.id_pesanan=@id", New MySqlParameter("@id", id.Value))
                If header.Rows.Count = 0 Then
                    SetInputBayarEnabled(False)
                    Return
                End If

                Dim row = header.Rows(0)
                txtPelanggan.Text = Convert.ToString(row("nama"))
                Dim total As Decimal = Convert.ToDecimal(row("total"))
                Dim sisa As Decimal = Convert.ToDecimal(row("sisa"))
                Dim sudahBayar As Decimal = Convert.ToDecimal(Database.Scalar("SELECT COALESCE(SUM(jumlah), 0) FROM pembayaran WHERE id_pesanan=@id", New MySqlParameter("@id", id.Value)))

                txtTotal.Text = UiHelpers.FormatRupiah(total)
                txtSudahBayar.Text = UiHelpers.FormatRupiah(sudahBayar)
                txtSisaTagihan.Text = UiHelpers.FormatRupiah(sisa)
                _sisaTerpilih = sisa

                Dim masihAdaSisa As Boolean = (sisa > 0D)
                SetInputBayarEnabled(masihAdaSisa)

                If Not masihAdaSisa Then
                    numJumlahBayar.Text = "0"
                ElseIf GetJumlahBayar() > sisa Then
                    numJumlahBayar.Text = UiHelpers.FormatRupiah(sisa)
                End If
                TentukanJenisOtomatis()

                dgvRiwayatBayar.DataSource = Database.Query("SELECT id_bayar, tgl_bayar, jumlah, metode, jenis FROM pembayaran WHERE id_pesanan=@id ORDER BY tgl_bayar DESC, id_bayar DESC", New MySqlParameter("@id", id.Value))
                AturKolomRiwayat()
                dgvRiwayatBayar.ClearSelection()
            Catch ex As Exception
                UiHelpers.ShowError(ex, "Gagal memuat ringkasan pembayaran")
            End Try
        End Sub

        Private Sub SimpanPembayaran()
            Dim id As Integer? = IdPesananTerpilih()
            If Not id.HasValue Then
                MessageBox.Show("Tidak ada pesanan dengan sisa tagihan. Silakan pilih atau buat pesanan terlebih dahulu.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If
            Dim jumlahBayar As Decimal = GetJumlahBayar()
            If jumlahBayar <= 0D Then
                MessageBox.Show("Jumlah pembayaran harus lebih dari nol.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                numJumlahBayar.Focus()
                Return
            End If
            If cmbMetode.SelectedItem Is Nothing Then
                MessageBox.Show("Metode pembayaran wajib dipilih.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                cmbMetode.Focus()
                Return
            End If

            Dim idKaryawan As Object = If(AppSession.KaryawanId.HasValue, CType(AppSession.KaryawanId.Value, Object), DBNull.Value)

            Try
                Using connection = Database.CreateConnection()
                    connection.Open()
                    Using transaction = connection.BeginTransaction()
                        Try
                            Dim sisaSaatIni As Decimal
                            Using check As New MySqlCommand("SELECT total, sisa FROM pesanan WHERE id_pesanan=@id FOR UPDATE", connection, transaction)
                                check.Parameters.AddWithValue("@id", id.Value)
                                Using reader = check.ExecuteReader()
                                    If Not reader.Read() Then Throw New InvalidOperationException("Pesanan tidak ditemukan.")
                                    sisaSaatIni = reader.GetDecimal(reader.GetOrdinal("sisa"))
                                End Using
                            End Using

                            If sisaSaatIni <= 0D Then Throw New InvalidOperationException("Pesanan ini sudah lunas.")

                            Dim jenis As String = If(cmbJenisBayar.SelectedItem Is Nothing, "DP", Convert.ToString(cmbJenisBayar.SelectedItem))
                            If jumlahBayar > sisaSaatIni Then Throw New InvalidOperationException("Jumlah pembayaran melebihi sisa tagihan.")
                            If jenis = "LUNAS" AndAlso jumlahBayar <> sisaSaatIni Then Throw New InvalidOperationException("Pembayaran berjenis LUNAS harus sama dengan sisa tagihan.")
                            If jenis = "DP" AndAlso jumlahBayar >= sisaSaatIni Then Throw New InvalidOperationException("Jika pembayaran menutup seluruh sisa tagihan, pilih jenis LUNAS.")

                            Using insert As New MySqlCommand("INSERT INTO pembayaran (id_pesanan, id_karyawan, tgl_bayar, jumlah, metode, jenis) VALUES (@id, @karyawan, @tanggal, @jumlah, @metode, @jenis)", connection, transaction)
                                insert.Parameters.AddWithValue("@id", id.Value)
                                insert.Parameters.AddWithValue("@karyawan", idKaryawan)
                                insert.Parameters.AddWithValue("@tanggal", dtpTanggalBayar.Value.Date)
                                insert.Parameters.AddWithValue("@jumlah", jumlahBayar)
                                insert.Parameters.AddWithValue("@metode", Convert.ToString(cmbMetode.SelectedItem))
                                insert.Parameters.AddWithValue("@jenis", jenis)
                                insert.ExecuteNonQuery()
                            End Using

                            Dim totalBayar As Decimal
                            Using sumCommand As New MySqlCommand("SELECT COALESCE(SUM(jumlah),0) FROM pembayaran WHERE id_pesanan=@id", connection, transaction)
                                sumCommand.Parameters.AddWithValue("@id", id.Value)
                                totalBayar = Convert.ToDecimal(sumCommand.ExecuteScalar())
                            End Using

                            ' Konsisten dengan FrmPesanan: kolom dp menyimpan total nominal yang sudah dibayarkan (capped pada total).
                            Dim updateSql As String =
                                "UPDATE pesanan " &
                                "SET dp = LEAST(total, @terbayar), " &
                                "    sisa = GREATEST(total - @terbayar, 0), " &
                                "    status_bayar = CASE WHEN @terbayar >= total THEN 'LUNAS' WHEN @terbayar > 0 THEN 'DP' ELSE 'BELUM' END " &
                                "WHERE id_pesanan = @id"
                            Using updateCommand As New MySqlCommand(updateSql, connection, transaction)
                                updateCommand.Parameters.AddWithValue("@terbayar", totalBayar)
                                updateCommand.Parameters.AddWithValue("@id", id.Value)
                                updateCommand.ExecuteNonQuery()
                            End Using

                            transaction.Commit()
                        Catch
                            transaction.Rollback()
                            Throw
                        End Try
                    End Using
                End Using

                MessageBox.Show("Pembayaran berhasil dicatat.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                numJumlahBayar.Text = "0"
                MuatPesanan()
            Catch ex As Exception
                UiHelpers.ShowError(ex, "Gagal menyimpan pembayaran")
            End Try
        End Sub

        Private Sub Bersihkan()
            dtpTanggalBayar.Value = Date.Today
            numJumlahBayar.Text = "0"
            cmbMetode.SelectedItem = "transfer"
            cmbJenisBayar.SelectedItem = "DP"
            If numJumlahBayar.Enabled Then numJumlahBayar.Focus()
        End Sub
    End Class
End Namespace
