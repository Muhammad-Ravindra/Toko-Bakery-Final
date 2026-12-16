Imports System.ComponentModel
Imports System.Drawing
Imports System.Windows.Forms

Namespace TokoRotiVB
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class FrmPelanggan
        Inherits System.Windows.Forms.Form

        Private components As IContainer

        <System.Diagnostics.DebuggerNonUserCode()>
        Protected Overrides Sub Dispose(disposing As Boolean)
            If disposing AndAlso components IsNot Nothing Then components.Dispose()
            MyBase.Dispose(disposing)
        End Sub

        <System.Diagnostics.DebuggerStepThrough()>
        Private Sub InitializeComponent()
            Dim DataGridViewCellStyle1 As DataGridViewCellStyle = New DataGridViewCellStyle()
            Dim DataGridViewCellStyle2 As DataGridViewCellStyle = New DataGridViewCellStyle()
            lblJudulPelanggan = New Label()
            lblSeksiInput = New Label()
            lblNama = New Label()
            txtNama = New TextBox()
            lblTipe = New Label()
            cmbTipe = New ComboBox()
            lblAlamat = New Label()
            txtAlamat = New TextBox()
            lblEmail = New Label()
            txtEmail = New TextBox()
            lblNoHp = New Label()
            txtNoHp = New TextBox()
            lblTermin = New Label()
            numTermin = New NumericUpDown()
            btnTambah = New Button()
            btnUbah = New Button()
            btnHapus = New Button()
            btnBersihkan = New Button()
            lblInfoRole = New Label()
            lblDaftarPelanggan = New Label()
            txtCari = New TextBox()
            dgvPelanggan = New DataGridView()
            CType(numTermin, ISupportInitialize).BeginInit()
            CType(dgvPelanggan, ISupportInitialize).BeginInit()
            SuspendLayout()
            ' 
            ' lblJudulPelanggan
            ' 
            lblJudulPelanggan.Font = New Font("Segoe UI", 21.0F, FontStyle.Bold)
            lblJudulPelanggan.ForeColor = Color.FromArgb(CByte(31), CByte(47), CByte(70))
            lblJudulPelanggan.Location = New Point(28, 18)
            lblJudulPelanggan.Name = "lblJudulPelanggan"
            lblJudulPelanggan.Size = New Size(520, 42)
            lblJudulPelanggan.TabIndex = 0
            lblJudulPelanggan.Text = "Data Pelanggan"
            lblJudulPelanggan.TextAlign = ContentAlignment.MiddleLeft
            ' 
            ' lblSeksiInput
            ' 
            lblSeksiInput.Font = New Font("Segoe UI", 11.0F, FontStyle.Bold)
            lblSeksiInput.ForeColor = Color.FromArgb(CByte(43), CByte(94), CByte(142))
            lblSeksiInput.Location = New Point(30, 75)
            lblSeksiInput.Name = "lblSeksiInput"
            lblSeksiInput.Size = New Size(520, 26)
            lblSeksiInput.TabIndex = 1
            lblSeksiInput.Text = "Input Pelanggan"
            lblSeksiInput.TextAlign = ContentAlignment.MiddleLeft
            ' 
            ' lblNama
            ' 
            lblNama.Font = New Font("Segoe UI", 9.0F)
            lblNama.ForeColor = Color.FromArgb(CByte(45), CByte(55), CByte(65))
            lblNama.Location = New Point(30, 105)
            lblNama.Name = "lblNama"
            lblNama.Size = New Size(250, 22)
            lblNama.TabIndex = 2
            lblNama.Text = "Nama Pelanggan"
            lblNama.TextAlign = ContentAlignment.MiddleLeft
            ' 
            ' txtNama
            ' 
            txtNama.Location = New Point(30, 129)
            txtNama.MaxLength = 100
            txtNama.Name = "txtNama"
            txtNama.Size = New Size(250, 27)
            txtNama.TabIndex = 3
            ' 
            ' lblTipe
            ' 
            lblTipe.Font = New Font("Segoe UI", 9.0F)
            lblTipe.ForeColor = Color.FromArgb(CByte(45), CByte(55), CByte(65))
            lblTipe.Location = New Point(300, 105)
            lblTipe.Name = "lblTipe"
            lblTipe.Size = New Size(250, 22)
            lblTipe.TabIndex = 4
            lblTipe.Text = "Tipe Pelanggan"
            lblTipe.TextAlign = ContentAlignment.MiddleLeft
            ' 
            ' cmbTipe
            ' 
            cmbTipe.DropDownStyle = ComboBoxStyle.DropDownList
            cmbTipe.Items.AddRange(New Object() {"individu", "reseller", "perusahaan"})
            cmbTipe.Location = New Point(300, 128)
            cmbTipe.Name = "cmbTipe"
            cmbTipe.Size = New Size(250, 28)
            cmbTipe.TabIndex = 5
            ' 
            ' lblAlamat
            ' 
            lblAlamat.Font = New Font("Segoe UI", 9.0F)
            lblAlamat.ForeColor = Color.FromArgb(CByte(45), CByte(55), CByte(65))
            lblAlamat.Location = New Point(30, 170)
            lblAlamat.Name = "lblAlamat"
            lblAlamat.Size = New Size(520, 22)
            lblAlamat.TabIndex = 6
            lblAlamat.Text = "Alamat Pengiriman"
            lblAlamat.TextAlign = ContentAlignment.MiddleLeft
            ' 
            ' txtAlamat
            ' 
            txtAlamat.Location = New Point(30, 194)
            txtAlamat.MaxLength = 255
            txtAlamat.Name = "txtAlamat"
            txtAlamat.Size = New Size(520, 27)
            txtAlamat.TabIndex = 7
            ' 
            ' lblEmail
            ' 
            lblEmail.Font = New Font("Segoe UI", 9.0F)
            lblEmail.ForeColor = Color.FromArgb(CByte(45), CByte(55), CByte(65))
            lblEmail.Location = New Point(30, 235)
            lblEmail.Name = "lblEmail"
            lblEmail.Size = New Size(250, 22)
            lblEmail.TabIndex = 8
            lblEmail.Text = "Email"
            lblEmail.TextAlign = ContentAlignment.MiddleLeft
            ' 
            ' txtEmail
            ' 
            txtEmail.Location = New Point(30, 259)
            txtEmail.MaxLength = 100
            txtEmail.Name = "txtEmail"
            txtEmail.Size = New Size(250, 27)
            txtEmail.TabIndex = 9
            ' 
            ' lblNoHp
            ' 
            lblNoHp.Font = New Font("Segoe UI", 9.0F)
            lblNoHp.ForeColor = Color.FromArgb(CByte(45), CByte(55), CByte(65))
            lblNoHp.Location = New Point(300, 235)
            lblNoHp.Name = "lblNoHp"
            lblNoHp.Size = New Size(250, 22)
            lblNoHp.TabIndex = 10
            lblNoHp.Text = "No. HP"
            lblNoHp.TextAlign = ContentAlignment.MiddleLeft
            ' 
            ' txtNoHp
            ' 
            txtNoHp.Location = New Point(300, 259)
            txtNoHp.MaxLength = 20
            txtNoHp.Name = "txtNoHp"
            txtNoHp.Size = New Size(250, 27)
            txtNoHp.TabIndex = 11
            ' 
            ' lblTermin
            ' 
            lblTermin.Font = New Font("Segoe UI", 9.0F)
            lblTermin.ForeColor = Color.FromArgb(CByte(45), CByte(55), CByte(65))
            lblTermin.Location = New Point(30, 300)
            lblTermin.Name = "lblTermin"
            lblTermin.Size = New Size(250, 22)
            lblTermin.TabIndex = 12
            lblTermin.Text = "Termin Pembayaran (hari)"
            lblTermin.TextAlign = ContentAlignment.MiddleLeft
            ' 
            ' numTermin
            ' 
            numTermin.Location = New Point(30, 324)
            numTermin.Maximum = New Decimal(New Integer() {365, 0, 0, 0})
            numTermin.Name = "numTermin"
            numTermin.Size = New Size(250, 27)
            numTermin.TabIndex = 13
            numTermin.TextAlign = HorizontalAlignment.Right
            numTermin.ThousandsSeparator = True
            ' 
            ' btnTambah
            ' 
            btnTambah.BackColor = Color.FromArgb(CByte(43), CByte(94), CByte(142))
            btnTambah.Cursor = Cursors.Hand
            btnTambah.FlatStyle = FlatStyle.Flat
            btnTambah.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
            btnTambah.ForeColor = Color.White
            btnTambah.Location = New Point(30, 380)
            btnTambah.Name = "btnTambah"
            btnTambah.Size = New Size(124, 40)
            btnTambah.TabIndex = 14
            btnTambah.Text = "Tambah"
            btnTambah.UseVisualStyleBackColor = False
            ' 
            ' btnUbah
            ' 
            btnUbah.BackColor = Color.FromArgb(CByte(224), CByte(235), CByte(246))
            btnUbah.Cursor = Cursors.Hand
            btnUbah.Enabled = False
            btnUbah.FlatStyle = FlatStyle.Flat
            btnUbah.ForeColor = Color.FromArgb(CByte(31), CByte(47), CByte(70))
            btnUbah.Location = New Point(162, 380)
            btnUbah.Name = "btnUbah"
            btnUbah.Size = New Size(124, 40)
            btnUbah.TabIndex = 15
            btnUbah.Text = "Ubah"
            btnUbah.UseVisualStyleBackColor = False
            ' 
            ' btnHapus
            ' 
            btnHapus.BackColor = Color.FromArgb(CByte(224), CByte(235), CByte(246))
            btnHapus.Cursor = Cursors.Hand
            btnHapus.Enabled = False
            btnHapus.FlatStyle = FlatStyle.Flat
            btnHapus.ForeColor = Color.FromArgb(CByte(31), CByte(47), CByte(70))
            btnHapus.Location = New Point(294, 380)
            btnHapus.Name = "btnHapus"
            btnHapus.Size = New Size(124, 40)
            btnHapus.TabIndex = 16
            btnHapus.Text = "Hapus"
            btnHapus.UseVisualStyleBackColor = False
            ' 
            ' btnBersihkan
            ' 
            btnBersihkan.BackColor = Color.FromArgb(CByte(224), CByte(235), CByte(246))
            btnBersihkan.Cursor = Cursors.Hand
            btnBersihkan.FlatStyle = FlatStyle.Flat
            btnBersihkan.ForeColor = Color.FromArgb(CByte(31), CByte(47), CByte(70))
            btnBersihkan.Location = New Point(426, 380)
            btnBersihkan.Name = "btnBersihkan"
            btnBersihkan.Size = New Size(124, 40)
            btnBersihkan.TabIndex = 17
            btnBersihkan.Text = "Bersihkan"
            btnBersihkan.UseVisualStyleBackColor = False
            ' 
            ' lblInfoRole
            ' 
            lblInfoRole.Font = New Font("Segoe UI", 8.5F, FontStyle.Italic)
            lblInfoRole.ForeColor = Color.FromArgb(CByte(104), CByte(115), CByte(127))
            lblInfoRole.Location = New Point(30, 430)
            lblInfoRole.Name = "lblInfoRole"
            lblInfoRole.Size = New Size(520, 36)
            lblInfoRole.TabIndex = 18
            lblInfoRole.Text = "Mode Kasir: hanya dapat menambah pelanggan baru. Ubah dan Hapus khusus Owner."
            lblInfoRole.Visible = False
            ' 
            ' lblDaftarPelanggan
            ' 
            lblDaftarPelanggan.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
            lblDaftarPelanggan.Font = New Font("Segoe UI", 11.0F, FontStyle.Bold)
            lblDaftarPelanggan.ForeColor = Color.FromArgb(CByte(43), CByte(94), CByte(142))
            lblDaftarPelanggan.Location = New Point(580, 75)
            lblDaftarPelanggan.Name = "lblDaftarPelanggan"
            lblDaftarPelanggan.Size = New Size(510, 26)
            lblDaftarPelanggan.TabIndex = 19
            lblDaftarPelanggan.Text = "Daftar Pelanggan"
            lblDaftarPelanggan.TextAlign = ContentAlignment.MiddleLeft
            ' 
            ' txtCari
            ' 
            txtCari.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
            txtCari.Location = New Point(580, 105)
            txtCari.Name = "txtCari"
            txtCari.Size = New Size(510, 27)
            txtCari.TabIndex = 20
            ' 
            ' dgvPelanggan
            ' 
            dgvPelanggan.AllowUserToAddRows = False
            dgvPelanggan.AllowUserToDeleteRows = False
            dgvPelanggan.AllowUserToResizeRows = False
            dgvPelanggan.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
            dgvPelanggan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            dgvPelanggan.BackgroundColor = Color.White
            DataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft
            DataGridViewCellStyle1.BackColor = Color.FromArgb(CByte(43), CByte(94), CByte(142))
            DataGridViewCellStyle1.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
            DataGridViewCellStyle1.ForeColor = Color.White
            DataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight
            DataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText
            DataGridViewCellStyle1.WrapMode = DataGridViewTriState.True
            dgvPelanggan.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
            dgvPelanggan.ColumnHeadersHeight = 29
            DataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft
            DataGridViewCellStyle2.BackColor = SystemColors.Window
            DataGridViewCellStyle2.Font = New Font("Segoe UI", 9.0F)
            DataGridViewCellStyle2.ForeColor = SystemColors.ControlText
            DataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(CByte(214), CByte(231), CByte(247))
            DataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(CByte(40), CByte(49), CByte(59))
            DataGridViewCellStyle2.WrapMode = DataGridViewTriState.False
            dgvPelanggan.DefaultCellStyle = DataGridViewCellStyle2
            dgvPelanggan.EnableHeadersVisualStyles = False
            dgvPelanggan.Location = New Point(580, 140)
            dgvPelanggan.MultiSelect = False
            dgvPelanggan.Name = "dgvPelanggan"
            dgvPelanggan.ReadOnly = True
            dgvPelanggan.RowHeadersVisible = False
            dgvPelanggan.RowHeadersWidth = 51
            dgvPelanggan.SelectionMode = DataGridViewSelectionMode.FullRowSelect
            dgvPelanggan.Size = New Size(510, 550)
            dgvPelanggan.TabIndex = 21
            dgvPelanggan.TabStop = False
            ' 
            ' FrmPelanggan
            ' 
            AutoScaleDimensions = New SizeF(8.0F, 20.0F)
            AutoScaleMode = AutoScaleMode.Font
            BackColor = Color.FromArgb(CByte(245), CByte(247), CByte(250))
            ClientSize = New Size(1120, 720)
            Controls.Add(lblJudulPelanggan)
            Controls.Add(lblSeksiInput)
            Controls.Add(lblNama)
            Controls.Add(txtNama)
            Controls.Add(lblTipe)
            Controls.Add(cmbTipe)
            Controls.Add(lblAlamat)
            Controls.Add(txtAlamat)
            Controls.Add(lblEmail)
            Controls.Add(txtEmail)
            Controls.Add(lblNoHp)
            Controls.Add(txtNoHp)
            Controls.Add(lblTermin)
            Controls.Add(numTermin)
            Controls.Add(btnTambah)
            Controls.Add(btnUbah)
            Controls.Add(btnHapus)
            Controls.Add(btnBersihkan)
            Controls.Add(lblInfoRole)
            Controls.Add(lblDaftarPelanggan)
            Controls.Add(txtCari)
            Controls.Add(dgvPelanggan)
            Font = New Font("Segoe UI", 9.0F)
            MinimumSize = New Size(960, 560)
            Name = "FrmPelanggan"
            StartPosition = FormStartPosition.CenterScreen
            Text = "Data Pelanggan - Sistem Kasir Toko Roti"
            CType(numTermin, ISupportInitialize).EndInit()
            CType(dgvPelanggan, ISupportInitialize).EndInit()
            ResumeLayout(False)
            PerformLayout()
        End Sub

        Friend WithEvents lblJudulPelanggan As System.Windows.Forms.Label
        Friend WithEvents lblSeksiInput As System.Windows.Forms.Label
        Friend WithEvents lblNama As System.Windows.Forms.Label
        Friend WithEvents txtNama As System.Windows.Forms.TextBox
        Friend WithEvents lblTipe As System.Windows.Forms.Label
        Friend WithEvents cmbTipe As System.Windows.Forms.ComboBox
        Friend WithEvents lblAlamat As System.Windows.Forms.Label
        Friend WithEvents txtAlamat As System.Windows.Forms.TextBox
        Friend WithEvents lblEmail As System.Windows.Forms.Label
        Friend WithEvents txtEmail As System.Windows.Forms.TextBox
        Friend WithEvents lblNoHp As System.Windows.Forms.Label
        Friend WithEvents txtNoHp As System.Windows.Forms.TextBox
        Friend WithEvents lblTermin As System.Windows.Forms.Label
        Friend WithEvents numTermin As System.Windows.Forms.NumericUpDown
        Friend WithEvents btnTambah As System.Windows.Forms.Button
        Friend WithEvents btnUbah As System.Windows.Forms.Button
        Friend WithEvents btnHapus As System.Windows.Forms.Button
        Friend WithEvents btnBersihkan As System.Windows.Forms.Button
        Friend WithEvents lblInfoRole As System.Windows.Forms.Label
        Friend WithEvents lblDaftarPelanggan As System.Windows.Forms.Label
        Friend WithEvents txtCari As System.Windows.Forms.TextBox
        Friend WithEvents dgvPelanggan As System.Windows.Forms.DataGridView
    End Class
End Namespace