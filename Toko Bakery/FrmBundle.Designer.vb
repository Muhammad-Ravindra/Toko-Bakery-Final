Imports System.ComponentModel
Imports System.Drawing
Imports System.Windows.Forms

Namespace TokoRotiVB
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class FrmBundle
        Inherits System.Windows.Forms.Form

        Private components As IContainer

        <System.Diagnostics.DebuggerNonUserCode()>
        Protected Overrides Sub Dispose(disposing As Boolean)
            If disposing AndAlso components IsNot Nothing Then components.Dispose()
            MyBase.Dispose(disposing)
        End Sub

        <System.Diagnostics.DebuggerStepThrough()>
        Private Sub InitializeComponent()
            lblJudul = New Label()
            lblNamaBundle = New Label()
            txtNamaBundle = New TextBox()
            lblPilihProduk = New Label()
            cmbProduk = New ComboBox()
            lblQtyIsi = New Label()
            numQtyIsi = New NumericUpDown()
            btnTambahIsi = New Button()
            btnHapusIsi = New Button()
            dgvIsiBundle = New DataGridView()
            lblTotalPaket = New Label()
            btnSimpan = New Button()
            btnUbah = New Button()
            btnHapus = New Button()
            btnBersihkan = New Button()
            lblDaftarBundle = New Label()
            dgvBundle = New DataGridView()
            CType(numQtyIsi, ISupportInitialize).BeginInit()
            CType(dgvIsiBundle, ISupportInitialize).BeginInit()
            CType(dgvBundle, ISupportInitialize).BeginInit()
            SuspendLayout()
            '
            ' lblJudul
            '
            lblJudul.Font = New Font("Segoe UI", 18.0F, FontStyle.Bold)
            lblJudul.ForeColor = Color.FromArgb(31, 47, 70)
            lblJudul.Location = New Point(24, 16)
            lblJudul.Name = "lblJudul"
            lblJudul.Size = New Size(600, 38)
            lblJudul.Text = "Kelola Paket Bundle / Snack Box"
            '
            ' lblNamaBundle
            '
            lblNamaBundle.Location = New Point(24, 68)
            lblNamaBundle.Name = "lblNamaBundle"
            lblNamaBundle.Size = New Size(250, 20)
            lblNamaBundle.Text = "Nama Paket Bundle"
            '
            ' txtNamaBundle
            '
            txtNamaBundle.Location = New Point(24, 91)
            txtNamaBundle.MaxLength = 100
            txtNamaBundle.Name = "txtNamaBundle"
            txtNamaBundle.Size = New Size(480, 27)
            '
            ' lblPilihProduk
            '
            lblPilihProduk.Location = New Point(24, 130)
            lblPilihProduk.Name = "lblPilihProduk"
            lblPilihProduk.Size = New Size(250, 20)
            lblPilihProduk.Text = "Tambah Produk ke Dalam Bundle"
            '
            ' cmbProduk
            '
            cmbProduk.DropDownStyle = ComboBoxStyle.DropDownList
            cmbProduk.Location = New Point(24, 153)
            cmbProduk.Name = "cmbProduk"
            cmbProduk.Size = New Size(270, 28)
            '
            ' lblQtyIsi
            '
            lblQtyIsi.Location = New Point(304, 130)
            lblQtyIsi.Name = "lblQtyIsi"
            lblQtyIsi.Size = New Size(60, 20)
            lblQtyIsi.Text = "Qty"
            '
            ' numQtyIsi
            '
            numQtyIsi.Location = New Point(304, 153)
            numQtyIsi.Maximum = New Decimal(New Integer() {1000, 0, 0, 0})
            numQtyIsi.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
            numQtyIsi.Name = "numQtyIsi"
            numQtyIsi.Size = New Size(65, 27)
            numQtyIsi.TextAlign = HorizontalAlignment.Right
            numQtyIsi.Value = New Decimal(New Integer() {1, 0, 0, 0})
            '
            ' btnTambahIsi
            '
            btnTambahIsi.BackColor = Color.FromArgb(43, 94, 142)
            btnTambahIsi.Cursor = Cursors.Hand
            btnTambahIsi.FlatStyle = FlatStyle.Flat
            btnTambahIsi.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
            btnTambahIsi.ForeColor = Color.White
            btnTambahIsi.Location = New Point(377, 151)
            btnTambahIsi.Name = "btnTambahIsi"
            btnTambahIsi.Size = New Size(127, 30)
            btnTambahIsi.Text = "+ Tambah Isi"
            btnTambahIsi.UseVisualStyleBackColor = False
            '
            ' dgvIsiBundle
            '
            dgvIsiBundle.AllowUserToAddRows = False
            dgvIsiBundle.AllowUserToDeleteRows = False
            dgvIsiBundle.Location = New Point(24, 194)
            dgvIsiBundle.MultiSelect = False
            dgvIsiBundle.Name = "dgvIsiBundle"
            dgvIsiBundle.ReadOnly = True
            dgvIsiBundle.RowHeadersVisible = False
            dgvIsiBundle.SelectionMode = DataGridViewSelectionMode.FullRowSelect
            dgvIsiBundle.Size = New Size(480, 290)
            '
            ' btnHapusIsi
            '
            btnHapusIsi.BackColor = Color.FromArgb(224, 235, 246)
            btnHapusIsi.Cursor = Cursors.Hand
            btnHapusIsi.FlatStyle = FlatStyle.Flat
            btnHapusIsi.ForeColor = Color.FromArgb(31, 47, 70)
            btnHapusIsi.Location = New Point(24, 494)
            btnHapusIsi.Name = "btnHapusIsi"
            btnHapusIsi.Size = New Size(160, 34)
            btnHapusIsi.Text = "Hapus Item Terpilih"
            btnHapusIsi.UseVisualStyleBackColor = False
            '
            ' lblTotalPaket
            '
            lblTotalPaket.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
            lblTotalPaket.ForeColor = Color.FromArgb(31, 47, 70)
            lblTotalPaket.Location = New Point(195, 494)
            lblTotalPaket.Name = "lblTotalPaket"
            lblTotalPaket.Size = New Size(309, 34)
            lblTotalPaket.Text = "Total Harga Paket: Rp 0"
            lblTotalPaket.TextAlign = ContentAlignment.MiddleRight
            '
            ' btnSimpan
            '
            btnSimpan.BackColor = Color.FromArgb(43, 94, 142)
            btnSimpan.Cursor = Cursors.Hand
            btnSimpan.FlatStyle = FlatStyle.Flat
            btnSimpan.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
            btnSimpan.ForeColor = Color.White
            btnSimpan.Location = New Point(24, 545)
            btnSimpan.Name = "btnSimpan"
            btnSimpan.Size = New Size(125, 38)
            btnSimpan.Text = "Simpan Baru"
            btnSimpan.UseVisualStyleBackColor = False
            '
            ' btnUbah
            '
            btnUbah.BackColor = Color.FromArgb(224, 235, 246)
            btnUbah.Cursor = Cursors.Hand
            btnUbah.Enabled = False
            btnUbah.FlatStyle = FlatStyle.Flat
            btnUbah.ForeColor = Color.FromArgb(31, 47, 70)
            btnUbah.Location = New Point(157, 545)
            btnUbah.Name = "btnUbah"
            btnUbah.Size = New Size(110, 38)
            btnUbah.Text = "Ubah Paket"
            btnUbah.UseVisualStyleBackColor = False
            '
            ' btnHapus
            '
            btnHapus.BackColor = Color.FromArgb(224, 235, 246)
            btnHapus.Cursor = Cursors.Hand
            btnHapus.Enabled = False
            btnHapus.FlatStyle = FlatStyle.Flat
            btnHapus.ForeColor = Color.FromArgb(31, 47, 70)
            btnHapus.Location = New Point(275, 545)
            btnHapus.Name = "btnHapus"
            btnHapus.Size = New Size(110, 38)
            btnHapus.Text = "Hapus Paket"
            btnHapus.UseVisualStyleBackColor = False
            '
            ' btnBersihkan
            '
            btnBersihkan.BackColor = Color.FromArgb(224, 235, 246)
            btnBersihkan.Cursor = Cursors.Hand
            btnBersihkan.FlatStyle = FlatStyle.Flat
            btnBersihkan.ForeColor = Color.FromArgb(31, 47, 70)
            btnBersihkan.Location = New Point(393, 545)
            btnBersihkan.Name = "btnBersihkan"
            btnBersihkan.Size = New Size(111, 38)
            btnBersihkan.Text = "Bersihkan"
            btnBersihkan.UseVisualStyleBackColor = False
            '
            ' lblDaftarBundle
            '
            lblDaftarBundle.Font = New Font("Segoe UI", 11.0F, FontStyle.Bold)
            lblDaftarBundle.ForeColor = Color.FromArgb(43, 94, 142)
            lblDaftarBundle.Location = New Point(530, 65)
            lblDaftarBundle.Name = "lblDaftarBundle"
            lblDaftarBundle.Size = New Size(550, 24)
            lblDaftarBundle.Text = "Daftar Paket Bundle"
            '
            ' dgvBundle
            '
            dgvBundle.AllowUserToAddRows = False
            dgvBundle.AllowUserToDeleteRows = False
            dgvBundle.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
            dgvBundle.Location = New Point(530, 92)
            dgvBundle.MultiSelect = False
            dgvBundle.Name = "dgvBundle"
            dgvBundle.ReadOnly = True
            dgvBundle.RowHeadersVisible = False
            dgvBundle.SelectionMode = DataGridViewSelectionMode.FullRowSelect
            dgvBundle.Size = New Size(560, 491)
            '
            ' FrmBundle
            '
            BackColor = Color.FromArgb(245, 247, 250)
            ClientSize = New Size(1114, 610)
            Controls.Add(lblJudul)
            Controls.Add(lblNamaBundle)
            Controls.Add(txtNamaBundle)
            Controls.Add(lblPilihProduk)
            Controls.Add(cmbProduk)
            Controls.Add(lblQtyIsi)
            Controls.Add(numQtyIsi)
            Controls.Add(btnTambahIsi)
            Controls.Add(dgvIsiBundle)
            Controls.Add(btnHapusIsi)
            Controls.Add(lblTotalPaket)
            Controls.Add(btnSimpan)
            Controls.Add(btnUbah)
            Controls.Add(btnHapus)
            Controls.Add(btnBersihkan)
            Controls.Add(lblDaftarBundle)
            Controls.Add(dgvBundle)
            Font = New Font("Segoe UI", 9.0F)
            MinimumSize = New Size(980, 560)
            Name = "FrmBundle"
            StartPosition = FormStartPosition.CenterParent
            Text = "Paket Bundle / Snack Box - Sistem Kasir Toko Roti"
            CType(numQtyIsi, ISupportInitialize).EndInit()
            CType(dgvIsiBundle, ISupportInitialize).EndInit()
            CType(dgvBundle, ISupportInitialize).EndInit()
            ResumeLayout(False)
            PerformLayout()
        End Sub

        Friend WithEvents lblJudul As Label
        Friend WithEvents lblNamaBundle As Label
        Friend WithEvents txtNamaBundle As TextBox
        Friend WithEvents lblPilihProduk As Label
        Friend WithEvents cmbProduk As ComboBox
        Friend WithEvents lblQtyIsi As Label
        Friend WithEvents numQtyIsi As NumericUpDown
        Friend WithEvents btnTambahIsi As Button
        Friend WithEvents btnHapusIsi As Button
        Friend WithEvents dgvIsiBundle As DataGridView
        Friend WithEvents lblTotalPaket As Label
        Friend WithEvents btnSimpan As Button
        Friend WithEvents btnUbah As Button
        Friend WithEvents btnHapus As Button
        Friend WithEvents btnBersihkan As Button
        Friend WithEvents lblDaftarBundle As Label
        Friend WithEvents dgvBundle As DataGridView
    End Class
End Namespace
