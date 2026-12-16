Imports System
Imports System.Data
Imports System.Windows.Forms
Imports MySql.Data.MySqlClient

Namespace TokoRotiVB
    Partial Public Class FrmBundle
        Private ReadOnly _isiTable As New DataTable()
        Private _selectedBundleId As Integer? = Nothing

        Public Sub New()
            InitializeComponent()
            UiHelpers.ConfigureGrid(dgvIsiBundle)
            UiHelpers.ConfigureGrid(dgvBundle)

            _isiTable.Columns.Add("id_produk", GetType(Integer))
            _isiTable.Columns.Add("nama_produk", GetType(String))
            _isiTable.Columns.Add("qty", GetType(Integer))
            _isiTable.Columns.Add("harga_jual", GetType(Decimal))
            _isiTable.Columns.Add("subtotal", GetType(Decimal))
            dgvIsiBundle.DataSource = _isiTable

            AddHandler btnTambahIsi.Click, Sub(sender, e) TambahIsi()
            AddHandler btnHapusIsi.Click, Sub(sender, e) HapusIsi()
            AddHandler btnSimpan.Click, Sub(sender, e) SimpanBundleBaru()
            AddHandler btnUbah.Click, Sub(sender, e) UbahBundle()
            AddHandler btnHapus.Click, Sub(sender, e) HapusBundle()
            AddHandler btnBersihkan.Click, Sub(sender, e) Bersihkan()
            AddHandler dgvBundle.CellClick, Sub(sender, e) PilihBundle()
            AddHandler Me.Load, Sub(sender, e) MuatDataAwal()

            PerbaruiTombol()
        End Sub

        Private Sub PerbaruiTombol()
            Dim hasSel As Boolean = _selectedBundleId.HasValue
            btnUbah.Enabled = hasSel AndAlso AppSession.IsOwner
            btnHapus.Enabled = hasSel AndAlso AppSession.IsOwner
        End Sub

        Private Sub MuatDataAwal()
            Try
                Dim dtProduk As DataTable = Database.Query("SELECT id_produk, nama_produk, harga_jual FROM produk ORDER BY nama_produk ASC")
                cmbProduk.DataSource = dtProduk
                cmbProduk.DisplayMember = "nama_produk"
                cmbProduk.ValueMember = "id_produk"

                AturKolomIsi()
                MuatDaftarBundle()
            Catch ex As Exception
                UiHelpers.ShowError(ex, "Gagal memuat data paket bundle")
            End Try
        End Sub

        Private Sub AturKolomIsi()
            If dgvIsiBundle.Columns.Contains("id_produk") Then dgvIsiBundle.Columns("id_produk").Visible = False
            If dgvIsiBundle.Columns.Contains("nama_produk") Then dgvIsiBundle.Columns("nama_produk").HeaderText = "Nama Produk"
            If dgvIsiBundle.Columns.Contains("qty") Then
                dgvIsiBundle.Columns("qty").HeaderText = "Qty"
                dgvIsiBundle.Columns("qty").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
            End If
            If dgvIsiBundle.Columns.Contains("harga_jual") Then
                dgvIsiBundle.Columns("harga_jual").HeaderText = "Harga (Rp)"
                UiHelpers.FormatMoneyColumn(dgvIsiBundle.Columns("harga_jual"))
            End If
            If dgvIsiBundle.Columns.Contains("subtotal") Then
                dgvIsiBundle.Columns("subtotal").HeaderText = "Subtotal (Rp)"
                UiHelpers.FormatMoneyColumn(dgvIsiBundle.Columns("subtotal"))
            End If
        End Sub

        Private Sub MuatDaftarBundle()
            Dim sql As String =
                "SELECT b.id_bundle, b.nama_bundle, " &
                "       COALESCE(GROUP_CONCAT(CONCAT(p.nama_produk, ' (', db.qty, 'x)') ORDER BY db.id_detail_bundle SEPARATOR ', '), '-') AS daftar_isi, " &
                "       COALESCE(SUM(db.qty * p.harga_jual), 0) AS harga_paket " &
                "FROM bundle b " &
                "LEFT JOIN detail_bundle db ON db.id_bundle = b.id_bundle " &
                "LEFT JOIN produk p ON p.id_produk = db.id_produk " &
                "GROUP BY b.id_bundle, b.nama_bundle " &
                "ORDER BY b.nama_bundle ASC"
            dgvBundle.DataSource = Database.Query(sql)

            If dgvBundle.Columns.Contains("id_bundle") Then dgvBundle.Columns("id_bundle").Visible = False
            If dgvBundle.Columns.Contains("nama_bundle") Then dgvBundle.Columns("nama_bundle").HeaderText = "Nama Paket"
            If dgvBundle.Columns.Contains("daftar_isi") Then dgvBundle.Columns("daftar_isi").HeaderText = "Isi Paket"
            If dgvBundle.Columns.Contains("harga_paket") Then
                dgvBundle.Columns("harga_paket").HeaderText = "Harga Paket (Rp)"
                UiHelpers.FormatMoneyColumn(dgvBundle.Columns("harga_paket"))
            End If
            dgvBundle.ClearSelection()
        End Sub

        Private Sub TambahIsi()
            Dim drv As DataRowView = TryCast(cmbProduk.SelectedItem, DataRowView)
            If drv Is Nothing Then Return

            Dim idProduk As Integer = Convert.ToInt32(drv("id_produk"))
            Dim namaProduk As String = Convert.ToString(drv("nama_produk"))
            Dim harga As Decimal = Convert.ToDecimal(drv("harga_jual"))
            Dim qty As Integer = Convert.ToInt32(numQtyIsi.Value)

            For Each r As DataRow In _isiTable.Rows
                If Convert.ToInt32(r("id_produk")) = idProduk Then
                    Dim qtyBaru As Integer = Convert.ToInt32(r("qty")) + qty
                    r("qty") = qtyBaru
                    r("subtotal") = qtyBaru * harga
                    HitungTotalPaket()
                    Return
                End If
            Next

            _isiTable.Rows.Add(idProduk, namaProduk, qty, harga, qty * harga)
            HitungTotalPaket()
        End Sub

        Private Sub HapusIsi()
            If dgvIsiBundle.CurrentRow Is Nothing OrElse dgvIsiBundle.CurrentRow.Index < 0 Then Return
            _isiTable.Rows.RemoveAt(dgvIsiBundle.CurrentRow.Index)
            HitungTotalPaket()
        End Sub

        Private Sub HitungTotalPaket()
            Dim total As Decimal = 0D
            For Each r As DataRow In _isiTable.Rows
                total += Convert.ToDecimal(r("subtotal"))
            Next
            lblTotalPaket.Text = "Total Harga Paket: " & UiHelpers.FormatRupiahPrefix(total)
        End Sub

        Private Sub PilihBundle()
            If dgvBundle.CurrentRow Is Nothing Then Return
            _selectedBundleId = Convert.ToInt32(dgvBundle.CurrentRow.Cells("id_bundle").Value)
            txtNamaBundle.Text = Convert.ToString(dgvBundle.CurrentRow.Cells("nama_bundle").Value)

            _isiTable.Clear()
            Dim sql As String =
                "SELECT db.id_produk, p.nama_produk, db.qty, p.harga_jual, (db.qty * p.harga_jual) AS subtotal " &
                "FROM detail_bundle db " &
                "INNER JOIN produk p ON p.id_produk = db.id_produk " &
                "WHERE db.id_bundle = @id ORDER BY db.id_detail_bundle ASC"
            Dim dt As DataTable = Database.Query(sql, New MySqlParameter("@id", _selectedBundleId.Value))
            For Each r As DataRow In dt.Rows
                _isiTable.Rows.Add(r("id_produk"), r("nama_produk"), r("qty"), r("harga_jual"), r("subtotal"))
            Next
            HitungTotalPaket()
            PerbaruiTombol()
        End Sub

        Private Function ValidasiInput() As Boolean
            If String.IsNullOrWhiteSpace(txtNamaBundle.Text) Then
                MessageBox.Show("Nama paket bundle wajib diisi.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtNamaBundle.Focus()
                Return False
            End If
            If _isiTable.Rows.Count = 0 Then
                MessageBox.Show("Tambahkan minimal satu produk ke dalam bundle.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return False
            End If
            Return True
        End Function

        Private Sub SimpanBundleBaru()
            If Not ValidasiInput() Then Return
            Try
                Using conn As MySqlConnection = Database.CreateConnection()
                    conn.Open()
                    Using tx As MySqlTransaction = conn.BeginTransaction()
                        Dim idBundle As Integer
                        Using cmd As New MySqlCommand("INSERT INTO bundle (nama_bundle) VALUES (@nama)", conn, tx)
                            cmd.Parameters.AddWithValue("@nama", txtNamaBundle.Text.Trim())
                            cmd.ExecuteNonQuery()
                            idBundle = Convert.ToInt32(cmd.LastInsertedId)
                        End Using
                        SimpanDetail(conn, tx, idBundle)
                        tx.Commit()
                    End Using
                End Using
                Bersihkan()
                MuatDaftarBundle()
                MessageBox.Show("Paket bundle berhasil ditambahkan.", "Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                UiHelpers.ShowError(ex, "Gagal menyimpan paket bundle")
            End Try
        End Sub

        Private Sub UbahBundle()
            If Not _selectedBundleId.HasValue OrElse Not AppSession.IsOwner Then Return
            If Not ValidasiInput() Then Return
            Try
                Using conn As MySqlConnection = Database.CreateConnection()
                    conn.Open()
                    Using tx As MySqlTransaction = conn.BeginTransaction()
                        Using cmd As New MySqlCommand("UPDATE bundle SET nama_bundle = @nama WHERE id_bundle = @id", conn, tx)
                            cmd.Parameters.AddWithValue("@nama", txtNamaBundle.Text.Trim())
                            cmd.Parameters.AddWithValue("@id", _selectedBundleId.Value)
                            cmd.ExecuteNonQuery()
                        End Using
                        Using cmdDel As New MySqlCommand("DELETE FROM detail_bundle WHERE id_bundle = @id", conn, tx)
                            cmdDel.Parameters.AddWithValue("@id", _selectedBundleId.Value)
                            cmdDel.ExecuteNonQuery()
                        End Using
                        SimpanDetail(conn, tx, _selectedBundleId.Value)
                        tx.Commit()
                    End Using
                End Using
                Bersihkan()
                MuatDaftarBundle()
                MessageBox.Show("Paket bundle berhasil diperbarui.", "Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                UiHelpers.ShowError(ex, "Gagal mengubah paket bundle")
            End Try
        End Sub

        Private Sub HapusBundle()
            If Not _selectedBundleId.HasValue OrElse Not AppSession.IsOwner Then Return
            If MessageBox.Show("Hapus paket bundle ini?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Return
            Try
                Using conn As MySqlConnection = Database.CreateConnection()
                    conn.Open()
                    Using tx As MySqlTransaction = conn.BeginTransaction()
                        Using cmdDel As New MySqlCommand("DELETE FROM detail_bundle WHERE id_bundle = @id", conn, tx)
                            cmdDel.Parameters.AddWithValue("@id", _selectedBundleId.Value)
                            cmdDel.ExecuteNonQuery()
                        End Using
                        Using cmd As New MySqlCommand("DELETE FROM bundle WHERE id_bundle = @id", conn, tx)
                            cmd.Parameters.AddWithValue("@id", _selectedBundleId.Value)
                            cmd.ExecuteNonQuery()
                        End Using
                        tx.Commit()
                    End Using
                End Using
                Bersihkan()
                MuatDaftarBundle()
            Catch ex As Exception
                UiHelpers.ShowError(ex, "Gagal menghapus paket bundle")
            End Try
        End Sub

        Private Sub SimpanDetail(conn As MySqlConnection, tx As MySqlTransaction, idBundle As Integer)
            For Each r As DataRow In _isiTable.Rows
                Using cmd As New MySqlCommand("INSERT INTO detail_bundle (id_bundle, id_produk, qty) VALUES (@b, @p, @q)", conn, tx)
                    cmd.Parameters.AddWithValue("@b", idBundle)
                    cmd.Parameters.AddWithValue("@p", Convert.ToInt32(r("id_produk")))
                    cmd.Parameters.AddWithValue("@q", Convert.ToInt32(r("qty")))
                    cmd.ExecuteNonQuery()
                End Using
            Next
        End Sub

        Private Sub Bersihkan()
            _selectedBundleId = Nothing
            txtNamaBundle.Clear()
            _isiTable.Clear()
            numQtyIsi.Value = 1
            HitungTotalPaket()
            dgvBundle.ClearSelection()
            PerbaruiTombol()
        End Sub
    End Class
End Namespace
