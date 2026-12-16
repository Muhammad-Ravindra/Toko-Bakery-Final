Imports System
Imports System.Data
Imports System.Text
Imports System.Windows.Forms
Imports MySql.Data.MySqlClient

Namespace TokoRotiVB
    Partial Public Class FrmPesanan
        Private ReadOnly _detailTable As New DataTable()
        Private ReadOnly bsPelanggan As New BindingSource()
        Private _dtProduk As DataTable = Nothing
        Private _dtBundle As DataTable = Nothing
        Private _updatingSummary As Boolean = False
        Private _lastSavedOrderId As Integer? = Nothing

        Public Sub New()
            InitializeComponent()
            cmbStatusBayar.Enabled = False
            UiHelpers.ConfigureGrid(dgvDetailPesanan)
            dgvDetailPesanan.AutoGenerateColumns = False

            _detailTable.Columns.Add("id_produk", GetType(Integer))
            _detailTable.Columns.Add("nama_produk", GetType(String))
            _detailTable.Columns.Add("qty", GetType(Integer))
            _detailTable.Columns.Add("harga_satuan", GetType(Decimal))
            _detailTable.Columns.Add("subtotal", GetType(Decimal))
            _detailTable.Columns.Add("catatan", GetType(String))
            dgvDetailPesanan.DataSource = _detailTable

            dgvDetailPesanan_qtyColumn.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
            UiHelpers.FormatMoneyColumn(dgvDetailPesanan_harga_satuanColumn)
            UiHelpers.FormatMoneyColumn(dgvDetailPesanan_subtotalColumn)

            AddHandler btnTambahItem.Click, Sub(sender, e) TambahItem()
            AddHandler btnHapusItem.Click, Sub(sender, e) HapusItem()
            AddHandler btnSimpan.Click, Sub(sender, e) SimpanPesanan()
            AddHandler btnBersihkan.Click, Sub(sender, e) Bersihkan()
            AddHandler cmbPelanggan.SelectedIndexChanged, Sub(sender, e) IsiAlamatPelanggan()
            AddHandler cmbProduk.SelectedIndexChanged, Sub(sender, e) PerbaruiHargaProduk()
            AddHandler chkModeBundle.CheckedChanged, Sub(sender, e) GantiModeProdukBundle()
            AddHandler numQty.ValueChanged, Sub(sender, e) HitungSubtotalItem()
            AddHandler numDP.KeyPress, AddressOf NumberOnly_KeyPress
            AddHandler numDP.TextChanged, Sub(sender, e) HitungRingkasan()
            AddHandler numDP.Leave, AddressOf FormatDP_Leave
            AddHandler Me.Load, Sub(sender, e)
                                    If AppSession.IsOwner Then
                                        MessageBox.Show("Menu Pemesanan hanya dapat diakses oleh Kasir.", "Akses Ditolak", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                        Close()
                                        Return
                                    End If
                                    MuatPilihan()
                                End Sub
        End Sub

        Private Sub MuatPilihan()
            Try
                cmbPelanggan.DropDownStyle = ComboBoxStyle.DropDown
                cmbPelanggan.AutoCompleteMode = AutoCompleteMode.SuggestAppend
                cmbPelanggan.AutoCompleteSource = AutoCompleteSource.ListItems
                bsPelanggan.DataSource = Database.Query("SELECT id_pelanggan, nama AS pilihan, alamat_pengiriman FROM pelanggan WHERE is_deleted = 0 ORDER BY nama")
                cmbPelanggan.DataSource = bsPelanggan
                cmbPelanggan.DisplayMember = "pilihan"
                cmbPelanggan.ValueMember = "id_pelanggan"

                cmbProduk.DropDownStyle = ComboBoxStyle.DropDown
                cmbProduk.AutoCompleteMode = AutoCompleteMode.SuggestAppend
                cmbProduk.AutoCompleteSource = AutoCompleteSource.ListItems
                _dtProduk = Database.Query("SELECT id_produk, nama_produk, harga_jual, nama_produk AS pilihan FROM produk ORDER BY nama_produk")
                _dtBundle = Database.Query(
                    "SELECT b.id_bundle, b.nama_bundle, COALESCE(SUM(db.qty * p.harga_jual), 0) AS harga_jual, b.nama_bundle AS pilihan " &
                    "FROM bundle b " &
                    "INNER JOIN detail_bundle db ON db.id_bundle = b.id_bundle " &
                    "INNER JOIN produk p ON p.id_produk = db.id_produk " &
                    "GROUP BY b.id_bundle, b.nama_bundle " &
                    "ORDER BY b.nama_bundle")
                GantiModeProdukBundle()

                cmbSumber.SelectedItem = "WA"
                cmbStatusPesanan.SelectedItem = "BARU"
                cmbStatusBayar.SelectedItem = "BELUM"
                cmbMetodeDP.SelectedItem = "transfer"
                dtpTanggalPesan.Value = Date.Today
                dtpTanggalKirim.Value = Date.Today
                dtpTanggalKirim.Checked = False
                dtpJamKirim.Checked = False

                IsiAlamatPelanggan()
                PerbaruiHargaProduk()
                HitungRingkasan()
            Catch ex As Exception
                UiHelpers.ShowError(ex, "Gagal memuat pilihan pelanggan/produk")
            End Try
        End Sub

        Private Function PelangganTerpilih(Optional cekTeks As Boolean = False) As DataRowView
            Dim row As DataRowView = TryCast(cmbPelanggan.SelectedItem, DataRowView)
            If row Is Nothing Then Return Nothing
            If cekTeks AndAlso Not String.Equals(cmbPelanggan.Text.Trim(), Convert.ToString(row("pilihan")), StringComparison.OrdinalIgnoreCase) Then
                Return Nothing
            End If
            Return row
        End Function

        Private Function ProdukTerpilih(Optional cekTeks As Boolean = False) As DataRowView
            Dim row As DataRowView = TryCast(cmbProduk.SelectedItem, DataRowView)
            If row Is Nothing Then Return Nothing
            If cekTeks AndAlso Not String.Equals(cmbProduk.Text.Trim(), Convert.ToString(row("pilihan")), StringComparison.OrdinalIgnoreCase) Then
                Return Nothing
            End If
            Return row
        End Function

        Private Sub IsiAlamatPelanggan()
            Dim row As DataRowView = PelangganTerpilih(False)
            If row Is Nothing OrElse row("alamat_pengiriman") Is DBNull.Value Then
                txtAlamatKirim.Clear()
            Else
                txtAlamatKirim.Text = Convert.ToString(row("alamat_pengiriman"))
            End If
        End Sub

        Private Sub PerbaruiHargaProduk()
            Dim row As DataRowView = ProdukTerpilih(False)
            If row Is Nothing Then
                txtHarga.Clear()
                txtSubtotal.Text = "0"
                Return
            End If
            Dim harga As Decimal = Convert.ToDecimal(row("harga_jual"))
            txtHarga.Text = UiHelpers.FormatRupiah(harga)
            HitungSubtotalItem()
        End Sub

        Private Sub HitungSubtotalItem()
            Dim row As DataRowView = ProdukTerpilih(False)
            If row Is Nothing Then
                txtSubtotal.Text = "0"
                Return
            End If
            txtSubtotal.Text = UiHelpers.FormatRupiah(Convert.ToDecimal(row("harga_jual")) * numQty.Value)
        End Sub

        Private Sub GantiModeProdukBundle()
            If chkModeBundle.Checked Then
                lblProduk.Text = "Nama Paket Bundle"
                cmbProduk.DataSource = _dtBundle
                cmbProduk.DisplayMember = "pilihan"
                cmbProduk.ValueMember = "id_bundle"
            Else
                lblProduk.Text = "Nama Produk"
                cmbProduk.DataSource = _dtProduk
                cmbProduk.DisplayMember = "pilihan"
                cmbProduk.ValueMember = "id_produk"
            End If
            PerbaruiHargaProduk()
        End Sub

        Private Sub TambahBarisKeKeranjang(idProduk As Integer, namaProduk As String, qty As Integer, harga As Decimal, catatanItem As String)
            For Each existing As DataRow In _detailTable.Rows
                Dim existingId As Integer = Convert.ToInt32(existing("id_produk"))
                Dim existingCatatan As String = Convert.ToString(existing("catatan"))
                If existingId = idProduk AndAlso String.Equals(existingCatatan, catatanItem, StringComparison.OrdinalIgnoreCase) Then
                    Dim qtyBaru As Integer = Convert.ToInt32(existing("qty")) + qty
                    existing("qty") = qtyBaru
                    existing("subtotal") = qtyBaru * harga
                    Return
                End If
            Next
            _detailTable.Rows.Add(idProduk, namaProduk, qty, harga, qty * harga, catatanItem)
        End Sub

        Private Sub TambahItem()
            Dim row As DataRowView = ProdukTerpilih(True)
            If row Is Nothing Then
                MessageBox.Show(If(chkModeBundle.Checked, "Pilih paket bundle yang valid dari daftar terlebih dahulu.", "Pilih produk yang valid dari daftar terlebih dahulu."),
                                "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                cmbProduk.Focus()
                Return
            End If

            Dim qtyBox As Integer = Decimal.ToInt32(numQty.Value)
            Dim catatanTambahan As String = txtCatatanItem.Text.Trim()

            If chkModeBundle.Checked Then
                Dim idBundle As Integer = Convert.ToInt32(row("id_bundle"))
                Dim namaBundle As String = Convert.ToString(row("nama_bundle"))
                Dim sqlIsi As String =
                    "SELECT db.id_produk, p.nama_produk, db.qty, p.harga_jual " &
                    "FROM detail_bundle db " &
                    "INNER JOIN produk p ON p.id_produk = db.id_produk " &
                    "WHERE db.id_bundle = @id ORDER BY db.id_detail_bundle ASC"
                Dim dtIsi As DataTable = Database.Query(sqlIsi, New MySqlParameter("@id", idBundle))
                If dtIsi.Rows.Count = 0 Then
                    MessageBox.Show("Paket bundle ini belum memiliki isi produk.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Return
                End If

                Dim catatanPaket As String = "Paket: " & namaBundle & If(String.IsNullOrEmpty(catatanTambahan), String.Empty, " - " & catatanTambahan)
                For Each r As DataRow In dtIsi.Rows
                    Dim idProd As Integer = Convert.ToInt32(r("id_produk"))
                    Dim namaProd As String = Convert.ToString(r("nama_produk"))
                    Dim qtyTotal As Integer = Convert.ToInt32(r("qty")) * qtyBox
                    Dim hargaProd As Decimal = Convert.ToDecimal(r("harga_jual"))
                    TambahBarisKeKeranjang(idProd, namaProd, qtyTotal, hargaProd, catatanPaket)
                Next

                Dim infoBundlePesanan As String = "Paket: " & namaBundle & " (" & qtyBox.ToString() & " box)"
                If String.IsNullOrWhiteSpace(txtCatatan.Text) Then
                    txtCatatan.Text = infoBundlePesanan
                ElseIf txtCatatan.Text.IndexOf(namaBundle, StringComparison.OrdinalIgnoreCase) < 0 Then
                    txtCatatan.Text = txtCatatan.Text.Trim() & "; " & infoBundlePesanan
                End If
            Else
                Dim id As Integer = Convert.ToInt32(row("id_produk"))
                Dim nama As String = Convert.ToString(row("nama_produk"))
                Dim harga As Decimal = Convert.ToDecimal(row("harga_jual"))
                TambahBarisKeKeranjang(id, nama, qtyBox, harga, catatanTambahan)
            End If

            txtCatatanItem.Clear()
            numQty.Value = 1
            HitungRingkasan()
        End Sub

        Private Sub HapusItem()
            If dgvDetailPesanan.CurrentRow Is Nothing Then
                MessageBox.Show("Pilih item di keranjang yang ingin dihapus.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If
            Dim view As DataRowView = TryCast(dgvDetailPesanan.CurrentRow.DataBoundItem, DataRowView)
            If view IsNot Nothing Then
                _detailTable.Rows.Remove(view.Row)
                HitungRingkasan()
            End If
        End Sub

        Private Function TotalPesanan() As Decimal
            Dim total As Decimal = 0D
            For Each row As DataRow In _detailTable.Rows
                total += Convert.ToDecimal(row("subtotal"))
            Next
            Return total
        End Function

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

        Private Function GetDP() As Decimal
            Dim digits As String = ExtractDigits(numDP.Text)
            If digits.Length = 0 Then Return 0D
            Dim hasil As Decimal = 0D
            Decimal.TryParse(digits, hasil)
            Return hasil
        End Function

        Private Sub SetDP(nilai As Decimal)
            numDP.Text = UiHelpers.FormatRupiah(Math.Max(nilai, 0D))
        End Sub

        Private Sub FormatDP_Leave(sender As Object, e As EventArgs)
            SetDP(GetDP())
        End Sub

        Private Sub HitungRingkasan()
            If _updatingSummary Then Return
            _updatingSummary = True
            Try
                Dim total As Decimal = TotalPesanan()
                Dim dp As Decimal = GetDP()
                If dp > total Then
                    dp = total
                    SetDP(dp)
                End If
                txtTotal.Text = UiHelpers.FormatRupiah(total)
                txtSisa.Text = UiHelpers.FormatRupiah(Math.Max(total - dp, 0D))
                cmbMetodeDP.Enabled = (dp > 0D)

                If total > 0D AndAlso dp >= total Then
                    cmbStatusBayar.SelectedItem = "LUNAS"
                ElseIf dp > 0D Then
                    cmbStatusBayar.SelectedItem = "DP"
                Else
                    cmbStatusBayar.SelectedItem = "BELUM"
                End If
            Finally
                _updatingSummary = False
            End Try
        End Sub

        Private Sub SimpanPesanan()
            Dim pelangganRow As DataRowView = PelangganTerpilih(True)
            If pelangganRow Is Nothing Then
                MessageBox.Show("Pilih pelanggan yang valid dari daftar.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                cmbPelanggan.Focus()
                Return
            End If
            If _detailTable.Rows.Count = 0 Then
                MessageBox.Show("Tambahkan minimal satu item produk.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                cmbProduk.Focus()
                Return
            End If
            If cmbSumber.SelectedItem Is Nothing Then
                MessageBox.Show("Sumber pesanan wajib dipilih.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                cmbSumber.Focus()
                Return
            End If
            If dtpTanggalKirim.Checked AndAlso dtpTanggalKirim.Value.Date < dtpTanggalPesan.Value.Date Then
                MessageBox.Show("Tanggal kirim tidak boleh lebih awal dari tanggal pesan.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                dtpTanggalKirim.Focus()
                Return
            End If

            Dim total As Decimal = TotalPesanan()
            Dim dp As Decimal = GetDP()
            If dp > total Then
                MessageBox.Show("DP tidak boleh melebihi total pesanan.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim metodeDp As String = If(cmbMetodeDP.SelectedItem Is Nothing, "transfer", Convert.ToString(cmbMetodeDP.SelectedItem))
            Dim idPelanggan As Integer = Convert.ToInt32(pelangganRow("id_pelanggan"))
            Dim idKaryawan As Object = If(AppSession.KaryawanId.HasValue, CType(AppSession.KaryawanId.Value, Object), DBNull.Value)

            Try
                Using connection As MySqlConnection = Database.CreateConnection()
                    connection.Open()
                    Using transaction As MySqlTransaction = connection.BeginTransaction()
                        Try
                            Dim sql As String = "INSERT INTO pesanan (id_pelanggan, id_karyawan, alamat_pengiriman, tgl_pesan, tgl_kirim, jam_kirim, sumber, total, dp, sisa, status_pesanan, status_bayar, catatan) " &
                                                "VALUES (@pelanggan, @karyawan, @alamat, @tgl_pesan, @tgl_kirim, @jam_kirim, @sumber, @total, @dp, @sisa, @status_pesanan, @status_bayar, @catatan)"
                            Using command As New MySqlCommand(sql, connection, transaction)
                                command.Parameters.AddWithValue("@pelanggan", idPelanggan)
                                command.Parameters.AddWithValue("@karyawan", idKaryawan)
                                command.Parameters.AddWithValue("@alamat", If(String.IsNullOrWhiteSpace(txtAlamatKirim.Text), CType(DBNull.Value, Object), txtAlamatKirim.Text.Trim()))
                                command.Parameters.AddWithValue("@tgl_pesan", dtpTanggalPesan.Value.Date)
                                command.Parameters.Add("@tgl_kirim", MySqlDbType.Date).Value = If(dtpTanggalKirim.Checked, CType(dtpTanggalKirim.Value.Date, Object), DBNull.Value)
                                command.Parameters.Add("@jam_kirim", MySqlDbType.Time).Value = If(dtpJamKirim.Checked, CType(dtpJamKirim.Value.TimeOfDay, Object), DBNull.Value)
                                command.Parameters.AddWithValue("@sumber", Convert.ToString(cmbSumber.SelectedItem))
                                command.Parameters.AddWithValue("@total", total)
                                command.Parameters.AddWithValue("@dp", dp)
                                command.Parameters.AddWithValue("@sisa", Math.Max(total - dp, 0D))
                                command.Parameters.AddWithValue("@status_pesanan", If(cmbStatusPesanan.SelectedItem Is Nothing, "BARU", Convert.ToString(cmbStatusPesanan.SelectedItem)))
                                Dim statusBayar As String = If(total > 0D AndAlso dp >= total, "LUNAS", If(dp > 0D, "DP", "BELUM"))
                                command.Parameters.AddWithValue("@status_bayar", statusBayar)
                                command.Parameters.Add("@catatan", MySqlDbType.Text).Value = If(String.IsNullOrWhiteSpace(txtCatatan.Text), CType(DBNull.Value, Object), txtCatatan.Text.Trim())
                                command.ExecuteNonQuery()
                            End Using

                            Dim idPesanan As Integer
                            Using idCommand As New MySqlCommand("SELECT LAST_INSERT_ID()", connection, transaction)
                                idPesanan = Convert.ToInt32(idCommand.ExecuteScalar())
                            End Using

                            For Each row As DataRow In _detailTable.Rows
                                Dim catatanItem As String = Convert.ToString(row("catatan"))
                                Using itemCommand As New MySqlCommand("INSERT INTO detail_pesanan (id_pesanan, id_produk, qty, harga_satuan, subtotal, catatan) VALUES (@pesanan, @produk, @qty, @harga, @subtotal, @catatan)", connection, transaction)
                                    itemCommand.Parameters.AddWithValue("@pesanan", idPesanan)
                                    itemCommand.Parameters.AddWithValue("@produk", Convert.ToInt32(row("id_produk")))
                                    itemCommand.Parameters.AddWithValue("@qty", Convert.ToInt32(row("qty")))
                                    itemCommand.Parameters.AddWithValue("@harga", Convert.ToDecimal(row("harga_satuan")))
                                    itemCommand.Parameters.AddWithValue("@subtotal", Convert.ToDecimal(row("subtotal")))
                                    itemCommand.Parameters.AddWithValue("@catatan", If(String.IsNullOrWhiteSpace(catatanItem), CType(DBNull.Value, Object), catatanItem))
                                    itemCommand.ExecuteNonQuery()
                                End Using
                            Next

                            If dp > 0D Then
                                Dim jenisAwal As String = If(dp >= total, "LUNAS", "DP")
                                Using paymentCommand As New MySqlCommand("INSERT INTO pembayaran (id_pesanan, id_karyawan, tgl_bayar, jumlah, metode, jenis) VALUES (@pesanan, @karyawan, @tanggal, @jumlah, @metode, @jenis)", connection, transaction)
                                    paymentCommand.Parameters.AddWithValue("@pesanan", idPesanan)
                                    paymentCommand.Parameters.AddWithValue("@karyawan", idKaryawan)
                                    paymentCommand.Parameters.AddWithValue("@tanggal", dtpTanggalPesan.Value.Date)
                                    paymentCommand.Parameters.AddWithValue("@jumlah", dp)
                                    paymentCommand.Parameters.AddWithValue("@metode", metodeDp)
                                    paymentCommand.Parameters.AddWithValue("@jenis", jenisAwal)
                                    paymentCommand.ExecuteNonQuery()
                                End Using
                            End If

                            transaction.Commit()
                            _lastSavedOrderId = idPesanan

                            MessageBox.Show("Pesanan berhasil disimpan dengan No. Nota #" & idPesanan.ToString() & ".", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                            Bersihkan()
                        Catch
                            transaction.Rollback()
                            Throw
                        End Try
                    End Using
                End Using
            Catch ex As Exception
                UiHelpers.ShowError(ex, "Gagal menyimpan pesanan")
            End Try
        End Sub

        Private Sub Bersihkan()
            _detailTable.Clear()
            _lastSavedOrderId = Nothing

            txtCatatan.Clear()
            txtCatatanItem.Clear()
            SetDP(0D)
            cmbMetodeDP.SelectedItem = "transfer"
            dtpTanggalPesan.Value = Date.Today
            dtpTanggalKirim.Value = Date.Today
            dtpTanggalKirim.Checked = False
            dtpJamKirim.Checked = False
            cmbSumber.SelectedItem = "WA"
            cmbStatusPesanan.SelectedItem = "BARU"
            cmbStatusBayar.SelectedItem = "BELUM"

            If cmbPelanggan.Items.Count > 0 Then cmbPelanggan.SelectedIndex = 0
            If cmbProduk.Items.Count > 0 Then cmbProduk.SelectedIndex = 0
            numQty.Value = 1
            IsiAlamatPelanggan()
            PerbaruiHargaProduk()
            HitungRingkasan()
        End Sub
    End Class
End Namespace