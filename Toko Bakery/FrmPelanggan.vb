Imports System
Imports System.Data
Imports System.Text.RegularExpressions
Imports System.Windows.Forms
Imports MySql.Data.MySqlClient

Namespace TokoRotiVB
    Partial Public Class FrmPelanggan
        Private _selectedId As Integer? = Nothing
        Private _dataPelanggan As DataTable = Nothing

        Private Shared ReadOnly PolaEmail As New Regex("^[^@\s]+@[^@\s]+\.[^@\s]+$")
        Private Shared ReadOnly PolaNoHp As New Regex("^[0-9+\-\s]+$")

        Public Sub New()
            InitializeComponent()
            UiHelpers.ConfigureGrid(dgvPelanggan)
            If cmbTipe.Items.Count > 0 Then cmbTipe.SelectedIndex = 0
            lblInfoRole.Visible = Not AppSession.IsOwner

            AddHandler btnTambah.Click, Sub(sender, e) Tambah()
            AddHandler btnUbah.Click, Sub(sender, e) Ubah()
            AddHandler btnHapus.Click, Sub(sender, e) Hapus()
            AddHandler btnBersihkan.Click, Sub(sender, e) Bersihkan()
            AddHandler dgvPelanggan.CellClick, Sub(sender, e) PilihBaris()
            AddHandler txtCari.TextChanged, Sub(sender, e) TerapkanFilter()
            AddHandler Me.Load, Sub(sender, e) MuatData()
            AddHandler txtNoHp.KeyPress, AddressOf NoHp_KeyPress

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

        ' No. HP hanya boleh angka, spasi, tanda '-' dan '+'.
        Private Sub NoHp_KeyPress(sender As Object, e As KeyPressEventArgs)
            If Char.IsControl(e.KeyChar) OrElse Char.IsDigit(e.KeyChar) OrElse e.KeyChar = "-"c OrElse e.KeyChar = "+"c OrElse e.KeyChar = " "c Then Return
            e.Handled = True
        End Sub

        Private Sub AturKolomGrid()
            Dim judul As New Dictionary(Of String, String) From {
                {"nama", "Nama Pelanggan"},
                {"tipe", "Tipe"},
                {"termin_hari", "Termin (Hari)"},
                {"alamat_pengiriman", "Alamat Pengiriman"},
                {"email", "Email"},
                {"no_hp", "No. HP"}
            }
            For Each col As DataGridViewColumn In dgvPelanggan.Columns
                Dim teks As String = Nothing
                If judul.TryGetValue(col.DataPropertyName, teks) Then col.HeaderText = teks
                If String.Equals(col.DataPropertyName, "termin_hari", StringComparison.OrdinalIgnoreCase) Then
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
                End If
            Next
        End Sub

        Private Sub MuatData()
            Try
                _dataPelanggan = Database.Query("SELECT id_pelanggan, nama, tipe, termin_hari, alamat_pengiriman, email, no_hp FROM pelanggan WHERE is_deleted = 0 ORDER BY id_pelanggan DESC")
                TerapkanFilter()
            Catch ex As Exception
                UiHelpers.ShowError(ex, "Gagal memuat data pelanggan")
            End Try
        End Sub

        Private Sub TerapkanFilter()
            If _dataPelanggan Is Nothing Then Return
            Dim dv As New DataView(_dataPelanggan)
            Dim kata As String = UiHelpers.EscapeRowFilterLike(txtCari.Text.Trim())
            If kata.Length > 0 Then
                dv.RowFilter = String.Format(
                    "Convert(nama, 'System.String') LIKE '%{0}%' OR " &
                    "Convert(no_hp, 'System.String') LIKE '%{0}%' OR " &
                    "Convert(email, 'System.String') LIKE '%{0}%' OR " &
                    "Convert(alamat_pengiriman, 'System.String') LIKE '%{0}%'", kata)
            End If
            dgvPelanggan.DataSource = dv
            AturKolomGrid()
            dgvPelanggan.ClearSelection()
        End Sub

        ' Mengembalikan False (dan menampilkan pesan) jika isian tidak valid.
        Private Function ValidasiInput() As Boolean
            If String.IsNullOrWhiteSpace(txtNama.Text) Then
                MessageBox.Show("Nama pelanggan wajib diisi.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtNama.Focus()
                Return False
            End If
            Dim email As String = txtEmail.Text.Trim()
            If email.Length > 0 AndAlso Not PolaEmail.IsMatch(email) Then
                MessageBox.Show("Format email tidak valid. Contoh: nama@gmail.com", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtEmail.Focus()
                Return False
            End If
            Dim hp As String = txtNoHp.Text.Trim()
            If hp.Length > 0 Then
                If Not PolaNoHp.IsMatch(hp) Then
                    MessageBox.Show("No. HP hanya boleh berisi angka, spasi, tanda '+' atau '-'.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    txtNoHp.Focus()
                    Return False
                End If
                Dim jumlahAngka As Integer = Regex.Replace(hp, "\D", "").Length
                If jumlahAngka < 8 OrElse jumlahAngka > 15 Then
                    MessageBox.Show("No. HP harus berisi 8 sampai 15 angka.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    txtNoHp.Focus()
                    Return False
                End If
            End If
            Return True
        End Function

        ' Teks kosong disimpan sebagai NULL.
        Private Shared Function NilaiAtauNull(teks As String) As Object
            Return If(String.IsNullOrWhiteSpace(teks), CType(DBNull.Value, Object), teks.Trim())
        End Function

        ' Parameter yang sama untuk INSERT dan UPDATE.
        Private Function ParameterPelanggan() As List(Of MySqlParameter)
            Return New List(Of MySqlParameter) From {
                New MySqlParameter("@nama", txtNama.Text.Trim()),
                New MySqlParameter("@tipe", If(cmbTipe.SelectedItem Is Nothing, "individu", Convert.ToString(cmbTipe.SelectedItem))),
                New MySqlParameter("@termin", Decimal.ToInt32(numTermin.Value)),
                New MySqlParameter("@alamat", NilaiAtauNull(txtAlamat.Text)),
                New MySqlParameter("@email", NilaiAtauNull(txtEmail.Text)),
                New MySqlParameter("@hp", NilaiAtauNull(txtNoHp.Text))
            }
        End Function

        Private Sub Tambah()
            If Not ValidasiInput() Then Return
            Try
                Database.Execute("INSERT INTO pelanggan (nama, tipe, termin_hari, alamat_pengiriman, email, no_hp) VALUES (@nama, @tipe, @termin, @alamat, @email, @hp)",
                                 ParameterPelanggan().ToArray())
                MuatData()
                Bersihkan()
                MessageBox.Show("Data pelanggan berhasil ditambahkan.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                UiHelpers.ShowError(ex, "Gagal menambah pelanggan")
            End Try
        End Sub

        Private Sub Ubah()
            If Not AppSession.IsOwner Then Return
            If Not HasSelection Then
                MessageBox.Show("Pilih pelanggan yang ingin diubah.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If
            If Not ValidasiInput() Then Return
            Try
                Dim parameter = ParameterPelanggan()
                parameter.Add(New MySqlParameter("@id", _selectedId.Value))
                Database.Execute("UPDATE pelanggan SET nama=@nama, tipe=@tipe, termin_hari=@termin, alamat_pengiriman=@alamat, email=@email, no_hp=@hp WHERE id_pelanggan=@id",
                                 parameter.ToArray())
                MuatData()
                Bersihkan()
                MessageBox.Show("Data pelanggan berhasil diperbarui.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                UiHelpers.ShowError(ex, "Gagal mengubah pelanggan")
            End Try
        End Sub

        Private Sub Hapus()
            If Not AppSession.IsOwner Then Return
            If Not HasSelection Then
                MessageBox.Show("Pilih pelanggan yang ingin dihapus.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If
            If MessageBox.Show("Nonaktifkan pelanggan terpilih dari daftar aktif? Riwayat pesanan lama tetap tersimpan.", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) <> DialogResult.Yes Then Return
            Try
                Database.Execute("UPDATE pelanggan SET is_deleted = 1 WHERE id_pelanggan=@id", New MySqlParameter("@id", _selectedId.Value))
                MuatData()
                Bersihkan()
                MessageBox.Show("Data pelanggan berhasil dinonaktifkan.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                UiHelpers.ShowError(ex, "Gagal menghapus pelanggan")
            End Try
        End Sub

        Private Shared Function TeksSel(row As DataGridViewRow, kolom As String) As String
            Dim v As Object = row.Cells(kolom).Value
            Return If(v Is Nothing OrElse v Is DBNull.Value, String.Empty, Convert.ToString(v))
        End Function

        Private Sub PilihBaris()
            If dgvPelanggan.CurrentRow Is Nothing Then Return
            Dim row As DataGridViewRow = dgvPelanggan.CurrentRow

            Dim id As Integer
            If Not Integer.TryParse(Convert.ToString(row.Cells("id_pelanggan").Value), id) Then Return
            _selectedId = id

            txtNama.Text = TeksSel(row, "nama")
            cmbTipe.SelectedItem = TeksSel(row, "tipe")
            txtAlamat.Text = TeksSel(row, "alamat_pengiriman")
            txtEmail.Text = TeksSel(row, "email")
            txtNoHp.Text = TeksSel(row, "no_hp")

            Dim termin As Decimal
            Decimal.TryParse(Convert.ToString(row.Cells("termin_hari").Value), termin)
            numTermin.Value = Math.Max(numTermin.Minimum, Math.Min(numTermin.Maximum, termin))

            UpdateButtonState()
        End Sub

        Private Sub Bersihkan()
            _selectedId = Nothing
            txtNama.Clear()
            txtAlamat.Clear()
            txtEmail.Clear()
            txtNoHp.Clear()
            numTermin.Value = 0
            If cmbTipe.Items.Count > 0 Then cmbTipe.SelectedIndex = 0
            dgvPelanggan.ClearSelection()
            txtNama.Focus()

            UpdateButtonState()
        End Sub
    End Class
End Namespace
