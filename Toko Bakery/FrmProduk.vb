Imports System
Imports System.Data
Imports System.Globalization
Imports System.Text
Imports System.Windows.Forms
Imports MySql.Data.MySqlClient

Namespace TokoRotiVB
    Partial Public Class FrmProduk
        Private Const MaxHarga As Decimal = 9999999999D ' Batas aman untuk DECIMAL(12,2)

        Private _selectedId As Integer? = Nothing
        Private _dataProduk As DataTable = Nothing

        Public Sub New()
            InitializeComponent()
            UiHelpers.ConfigureGrid(dgvProduk)
            cmbFilterKategori.SelectedIndex = 0
            lblInfoRole.Visible = Not AppSession.IsOwner

            AddHandler btnTambah.Click, Sub(sender, e) Tambah()
            AddHandler btnUbah.Click, Sub(sender, e) Ubah()
            AddHandler btnHapus.Click, Sub(sender, e) Hapus()
            AddHandler btnBersihkan.Click, Sub(sender, e) Bersihkan()
            AddHandler btnBundle.Click, Sub(sender, e)
                                            Using frm As New FrmBundle()
                                                frm.ShowDialog(Me)
                                            End Using
                                        End Sub
            AddHandler dgvProduk.CellClick, Sub(sender, e) PilihBaris()
            AddHandler txtCari.TextChanged, Sub(sender, e) TerapkanFilter()
            AddHandler cmbFilterKategori.SelectedIndexChanged, Sub(sender, e) TerapkanFilter()
            AddHandler Me.Load, Sub(sender, e) MuatData()

            AddHandler numHpp.KeyPress, AddressOf NumberOnly_KeyPress
            AddHandler numHargaJual.KeyPress, AddressOf NumberOnly_KeyPress
            AddHandler numHpp.Leave, AddressOf FormatNumber_Leave
            AddHandler numHargaJual.Leave, AddressOf FormatNumber_Leave

            UpdateButtonState()
        End Sub

        Private ReadOnly Property HasSelection As Boolean
            Get
                Return _selectedId.HasValue
            End Get
        End Property

        Private Sub UpdateButtonState()
            Dim isSelected As Boolean = HasSelection
            btnTambah.Enabled = Not isSelected
            btnUbah.Enabled = isSelected AndAlso AppSession.IsOwner
            btnHapus.Enabled = isSelected AndAlso AppSession.IsOwner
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

        Private Function GetMoneyValue(txt As TextBox) As Decimal
            Dim digits As String = ExtractDigits(txt.Text)
            If digits.Length = 0 Then Return 0D
            Dim val As Decimal
            If Decimal.TryParse(digits, NumberStyles.None, CultureInfo.InvariantCulture, val) Then
                Return val
            End If
            Return 0D
        End Function

        Private Sub FormatNumber_Leave(sender As Object, e As EventArgs)
            Dim txt As TextBox = TryCast(sender, TextBox)
            If txt Is Nothing Then Return

            Dim digits As String = ExtractDigits(txt.Text)
            If digits.Length = 0 Then
                txt.Text = "0"
                Return
            End If

            Dim val As Decimal
            If Decimal.TryParse(digits, NumberStyles.None, CultureInfo.InvariantCulture, val) Then
                If val > MaxHarga Then val = MaxHarga
                txt.Text = UiHelpers.FormatRupiah(val)
            End If
        End Sub

        Private Sub AturKolomGrid()
            Dim judul As New Dictionary(Of String, String) From {
                {"nama_produk", "Nama Produk"},
                {"kategori", "Kategori"},
                {"harga_jual", "Harga Jual (Rp)"},
                {"hpp", "HPP (Rp)"},
                {"masa_simpan_jam", "Masa Simpan (jam)"}
            }
            For Each col As DataGridViewColumn In dgvProduk.Columns
                Dim teks As String = Nothing
                If judul.TryGetValue(col.DataPropertyName, teks) Then col.HeaderText = teks
                If String.Equals(col.DataPropertyName, "harga_jual", StringComparison.OrdinalIgnoreCase) OrElse
                   String.Equals(col.DataPropertyName, "hpp", StringComparison.OrdinalIgnoreCase) Then
                    UiHelpers.FormatMoneyColumn(col)
                ElseIf String.Equals(col.DataPropertyName, "masa_simpan_jam", StringComparison.OrdinalIgnoreCase) Then
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
                End If
            Next
        End Sub

        Private Sub MuatData()
            Try
                _dataProduk = Database.Query("SELECT id_produk, nama_produk, kategori, harga_jual, hpp, masa_simpan_jam FROM produk ORDER BY id_produk DESC")
                TerapkanFilter()
            Catch ex As Exception
                UiHelpers.ShowError(ex, "Gagal memuat data produk")
            End Try
        End Sub

        Private Sub TerapkanFilter()
            If _dataProduk Is Nothing Then Return
            Dim dv As New DataView(_dataProduk)
            Dim kondisi As New List(Of String)()

            Dim kata As String = UiHelpers.EscapeRowFilterLike(txtCari.Text.Trim())
            If kata.Length > 0 Then
                kondisi.Add(String.Format("Convert(nama_produk, 'System.String') LIKE '%{0}%'", kata))
            End If

            Dim kat As String = Convert.ToString(cmbFilterKategori.SelectedItem)
            If Not String.IsNullOrEmpty(kat) AndAlso kat <> "Semua Kategori" Then
                kondisi.Add(String.Format("kategori = '{0}'", kat.Replace("'", "''")))
            End If

            dv.RowFilter = String.Join(" AND ", kondisi)
            dgvProduk.DataSource = dv
            AturKolomGrid()
            dgvProduk.ClearSelection()
        End Sub

        Private Function ValidasiInput(isUpdate As Boolean) As Boolean
            Dim nama As String = txtNamaProduk.Text.Trim()
            If String.IsNullOrWhiteSpace(nama) Then
                MessageBox.Show("Nama produk wajib diisi.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtNamaProduk.Focus()
                Return False
            End If
            If cmbKategori.SelectedIndex < 0 Then
                MessageBox.Show("Pilih kategori: Kue, Roti, Jajan Basah, atau Jajan Kering.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                cmbKategori.Focus()
                Return False
            End If

            Dim hargaJual As Decimal = GetMoneyValue(numHargaJual)
            Dim hpp As Decimal = GetMoneyValue(numHpp)

            If hargaJual <= 0D Then
                MessageBox.Show("Harga jual harus lebih besar dari Rp 0.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                numHargaJual.Focus()
                Return False
            End If
            If hargaJual > MaxHarga OrElse hpp > MaxHarga Then
                MessageBox.Show("Nominal harga jual atau HPP melebihi batas maksimum (Rp 9.999.999.999).", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return False
            End If

            ' Cek duplikat nama produk
            Try
                Dim duplikatCount As Integer
                If isUpdate AndAlso _selectedId.HasValue Then
                    duplikatCount = Convert.ToInt32(Database.Scalar(
                        "SELECT COUNT(*) FROM produk WHERE LOWER(nama_produk) = LOWER(@nama) AND id_produk <> @id",
                        New MySqlParameter("@nama", nama),
                        New MySqlParameter("@id", _selectedId.Value)))
                Else
                    duplikatCount = Convert.ToInt32(Database.Scalar(
                        "SELECT COUNT(*) FROM produk WHERE LOWER(nama_produk) = LOWER(@nama)",
                        New MySqlParameter("@nama", nama)))
                End If
                If duplikatCount > 0 Then
                    MessageBox.Show("Produk dengan nama '" & nama & "' sudah terdaftar.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    txtNamaProduk.Focus()
                    Return False
                End If
            Catch ex As Exception
                UiHelpers.ShowError(ex, "Gagal memeriksa duplikat produk")
                Return False
            End Try

            If hpp > hargaJual Then
                Dim konfirmasi = MessageBox.Show(
                    "HPP (Rp " & UiHelpers.FormatRupiah(hpp) & ") lebih besar dari Harga Jual (Rp " & UiHelpers.FormatRupiah(hargaJual) & "). Tetap simpan?",
                    "Peringatan Margin", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
                If konfirmasi <> DialogResult.Yes Then Return False
            End If

            Return True
        End Function

        Private Sub Tambah()
            If Not ValidasiInput(False) Then Return

            Dim hargaJual As Decimal = GetMoneyValue(numHargaJual)
            Dim hpp As Decimal = GetMoneyValue(numHpp)
            Dim masaSimpan As Object = If(numMasaSimpan.Value > 0D, CType(Decimal.ToInt32(numMasaSimpan.Value), Object), DBNull.Value)

            Try
                Database.Execute("INSERT INTO produk (nama_produk, kategori, harga_jual, hpp, masa_simpan_jam) VALUES (@nama, @kategori, @harga, @hpp, @masa)",
                    New MySqlParameter("@nama", txtNamaProduk.Text.Trim()),
                    New MySqlParameter("@kategori", cmbKategori.Text.Trim()),
                    New MySqlParameter("@harga", hargaJual),
                    New MySqlParameter("@hpp", hpp),
                    New MySqlParameter("@masa", masaSimpan))
                MuatData()
                Bersihkan()
                MessageBox.Show("Data produk berhasil ditambahkan.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                UiHelpers.ShowError(ex, "Gagal menambah produk")
            End Try
        End Sub

        Private Sub Ubah()
            If Not AppSession.IsOwner Then Return
            If Not HasSelection Then
                MessageBox.Show("Pilih produk yang ingin diubah.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If
            If Not ValidasiInput(True) Then Return

            Dim hargaJual As Decimal = GetMoneyValue(numHargaJual)
            Dim hpp As Decimal = GetMoneyValue(numHpp)
            Dim masaSimpan As Object = If(numMasaSimpan.Value > 0D, CType(Decimal.ToInt32(numMasaSimpan.Value), Object), DBNull.Value)

            Try
                Database.Execute("UPDATE produk SET nama_produk=@nama, kategori=@kategori, harga_jual=@harga, hpp=@hpp, masa_simpan_jam=@masa WHERE id_produk=@id",
                    New MySqlParameter("@nama", txtNamaProduk.Text.Trim()),
                    New MySqlParameter("@kategori", cmbKategori.Text.Trim()),
                    New MySqlParameter("@harga", hargaJual),
                    New MySqlParameter("@hpp", hpp),
                    New MySqlParameter("@masa", masaSimpan),
                    New MySqlParameter("@id", _selectedId.Value))
                MuatData()
                Bersihkan()
                MessageBox.Show("Data produk berhasil diperbarui.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                UiHelpers.ShowError(ex, "Gagal mengubah produk")
            End Try
        End Sub

        Private Sub Hapus()
            If Not AppSession.IsOwner Then Return
            If Not HasSelection Then
                MessageBox.Show("Pilih produk yang ingin dihapus.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If
            If MessageBox.Show("Hapus produk terpilih?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) <> DialogResult.Yes Then Return
            Try
                Database.Execute("DELETE FROM produk WHERE id_produk=@id", New MySqlParameter("@id", _selectedId.Value))
                MuatData()
                Bersihkan()
                MessageBox.Show("Data produk berhasil dihapus.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As MySqlException When ex.Number = 1451
                MessageBox.Show("Produk tidak dapat dihapus karena sudah pernah digunakan dalam transaksi pesanan.", "Tidak Dapat Dihapus", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Catch ex As Exception
                UiHelpers.ShowError(ex, "Gagal menghapus produk")
            End Try
        End Sub

        Private Sub PilihBaris()
            If dgvProduk.CurrentRow Is Nothing Then Return
            Dim row As DataGridViewRow = dgvProduk.CurrentRow

            Dim id As Integer
            If Not Integer.TryParse(Convert.ToString(row.Cells("id_produk").Value), id) Then Return
            _selectedId = id

            txtNamaProduk.Text = Convert.ToString(row.Cells("nama_produk").Value)
            cmbKategori.SelectedItem = Convert.ToString(row.Cells("kategori").Value)

            Dim harga As Decimal = 0D, hpp As Decimal = 0D, masa As Decimal = 0D
            If row.Cells("harga_jual").Value IsNot Nothing AndAlso Not IsDBNull(row.Cells("harga_jual").Value) Then
                harga = Convert.ToDecimal(row.Cells("harga_jual").Value)
            End If
            If row.Cells("hpp").Value IsNot Nothing AndAlso Not IsDBNull(row.Cells("hpp").Value) Then
                hpp = Convert.ToDecimal(row.Cells("hpp").Value)
            End If
            If row.Cells("masa_simpan_jam").Value IsNot Nothing AndAlso Not IsDBNull(row.Cells("masa_simpan_jam").Value) Then
                masa = Convert.ToDecimal(row.Cells("masa_simpan_jam").Value)
            End If

            numHargaJual.Text = UiHelpers.FormatRupiah(harga)
            numHpp.Text = UiHelpers.FormatRupiah(hpp)
            numMasaSimpan.Value = Math.Max(numMasaSimpan.Minimum, Math.Min(numMasaSimpan.Maximum, masa))

            UpdateButtonState()
        End Sub

        Private Sub Bersihkan()
            _selectedId = Nothing
            txtNamaProduk.Clear()
            cmbKategori.SelectedIndex = -1

            numHargaJual.Text = "0"
            numHpp.Text = "0"

            numMasaSimpan.Value = 0
            dgvProduk.ClearSelection()
            txtNamaProduk.Focus()

            UpdateButtonState()
        End Sub

        Private Sub txtNamaProduk_TextChanged(sender As Object, e As EventArgs) Handles txtNamaProduk.TextChanged

        End Sub
    End Class
End Namespace