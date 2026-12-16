Imports System.ComponentModel
Imports System.Drawing
Imports System.Windows.Forms

Namespace TokoRotiVB
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class FrmProduk
        Inherits System.Windows.Forms.Form

        Private components As IContainer

        <System.Diagnostics.DebuggerNonUserCode()>
        Protected Overrides Sub Dispose(disposing As Boolean)
            If disposing AndAlso components IsNot Nothing Then components.Dispose()
            MyBase.Dispose(disposing)
        End Sub

        <System.Diagnostics.DebuggerStepThrough()>
        Private Sub InitializeComponent()
            Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
            Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
            Me.lblJudulProduk = New System.Windows.Forms.Label()
            Me.lblSeksiInput = New System.Windows.Forms.Label()
            Me.lblNamaProduk = New System.Windows.Forms.Label()
            Me.txtNamaProduk = New System.Windows.Forms.TextBox()
            Me.lblKategori = New System.Windows.Forms.Label()
            Me.cmbKategori = New System.Windows.Forms.ComboBox()
            Me.lblHargaJual = New System.Windows.Forms.Label()
            Me.numHargaJual = New System.Windows.Forms.TextBox()
            Me.lblHpp = New System.Windows.Forms.Label()
            Me.numHpp = New System.Windows.Forms.TextBox()
            Me.lblMasaSimpan = New System.Windows.Forms.Label()
            Me.numMasaSimpan = New System.Windows.Forms.NumericUpDown()
            Me.btnTambah = New System.Windows.Forms.Button()
            Me.btnUbah = New System.Windows.Forms.Button()
            Me.btnHapus = New System.Windows.Forms.Button()
            Me.btnBersihkan = New System.Windows.Forms.Button()
            Me.lblInfoRole = New System.Windows.Forms.Label()
            Me.btnBundle = New System.Windows.Forms.Button()
            Me.lblDaftarProduk = New System.Windows.Forms.Label()
            Me.txtCari = New System.Windows.Forms.TextBox()
            Me.cmbFilterKategori = New System.Windows.Forms.ComboBox()
            Me.dgvProduk = New System.Windows.Forms.DataGridView()
            CType(Me.numMasaSimpan, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.dgvProduk, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SuspendLayout()
            '
            'lblJudulProduk
            '
            Me.lblJudulProduk.Font = New System.Drawing.Font("Segoe UI", 21.0!, System.Drawing.FontStyle.Bold)
            Me.lblJudulProduk.ForeColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(47, Byte), Integer), CType(CType(70, Byte), Integer))
            Me.lblJudulProduk.Location = New System.Drawing.Point(28, 18)
            Me.lblJudulProduk.Name = "lblJudulProduk"
            Me.lblJudulProduk.Size = New System.Drawing.Size(520, 42)
            Me.lblJudulProduk.TabIndex = 0
            Me.lblJudulProduk.Text = "Data Produk Roti dan Kue"
            Me.lblJudulProduk.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'lblSeksiInput
            '
            Me.lblSeksiInput.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
            Me.lblSeksiInput.ForeColor = System.Drawing.Color.FromArgb(CType(CType(43, Byte), Integer), CType(CType(94, Byte), Integer), CType(CType(142, Byte), Integer))
            Me.lblSeksiInput.Location = New System.Drawing.Point(30, 75)
            Me.lblSeksiInput.Name = "lblSeksiInput"
            Me.lblSeksiInput.Size = New System.Drawing.Size(520, 26)
            Me.lblSeksiInput.TabIndex = 1
            Me.lblSeksiInput.Text = "Input Produk"
            Me.lblSeksiInput.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'lblNamaProduk
            '
            Me.lblNamaProduk.Font = New System.Drawing.Font("Segoe UI", 9.0!)
            Me.lblNamaProduk.ForeColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(55, Byte), Integer), CType(CType(65, Byte), Integer))
            Me.lblNamaProduk.Location = New System.Drawing.Point(30, 105)
            Me.lblNamaProduk.Name = "lblNamaProduk"
            Me.lblNamaProduk.Size = New System.Drawing.Size(250, 22)
            Me.lblNamaProduk.TabIndex = 2
            Me.lblNamaProduk.Text = "Nama Produk"
            Me.lblNamaProduk.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'txtNamaProduk
            '
            Me.txtNamaProduk.Location = New System.Drawing.Point(30, 129)
            Me.txtNamaProduk.MaxLength = 100
            Me.txtNamaProduk.Name = "txtNamaProduk"
            Me.txtNamaProduk.Size = New System.Drawing.Size(250, 27)
            Me.txtNamaProduk.TabIndex = 3
            '
            'lblKategori
            '
            Me.lblKategori.Font = New System.Drawing.Font("Segoe UI", 9.0!)
            Me.lblKategori.ForeColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(55, Byte), Integer), CType(CType(65, Byte), Integer))
            Me.lblKategori.Location = New System.Drawing.Point(300, 105)
            Me.lblKategori.Name = "lblKategori"
            Me.lblKategori.Size = New System.Drawing.Size(250, 22)
            Me.lblKategori.TabIndex = 4
            Me.lblKategori.Text = "Kategori"
            Me.lblKategori.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'cmbKategori
            '
            Me.cmbKategori.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cmbKategori.Items.AddRange(New Object() {"Kue", "Roti", "Jajan Basah", "Jajan Kering"})
            Me.cmbKategori.Location = New System.Drawing.Point(300, 128)
            Me.cmbKategori.Name = "cmbKategori"
            Me.cmbKategori.Size = New System.Drawing.Size(250, 28)
            Me.cmbKategori.TabIndex = 5
            '
            'lblHargaJual
            '
            Me.lblHargaJual.Font = New System.Drawing.Font("Segoe UI", 9.0!)
            Me.lblHargaJual.ForeColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(55, Byte), Integer), CType(CType(65, Byte), Integer))
            Me.lblHargaJual.Location = New System.Drawing.Point(30, 170)
            Me.lblHargaJual.Name = "lblHargaJual"
            Me.lblHargaJual.Size = New System.Drawing.Size(250, 22)
            Me.lblHargaJual.TabIndex = 6
            Me.lblHargaJual.Text = "Harga Jual (Rp)"
            Me.lblHargaJual.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'numHargaJual
            '
            Me.numHargaJual.Location = New System.Drawing.Point(30, 194)
            Me.numHargaJual.MaxLength = 13
            Me.numHargaJual.Name = "numHargaJual"
            Me.numHargaJual.Size = New System.Drawing.Size(250, 27)
            Me.numHargaJual.TabIndex = 7
            Me.numHargaJual.Text = "0"
            Me.numHargaJual.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'lblHpp
            '
            Me.lblHpp.Font = New System.Drawing.Font("Segoe UI", 9.0!)
            Me.lblHpp.ForeColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(55, Byte), Integer), CType(CType(65, Byte), Integer))
            Me.lblHpp.Location = New System.Drawing.Point(300, 170)
            Me.lblHpp.Name = "lblHpp"
            Me.lblHpp.Size = New System.Drawing.Size(250, 22)
            Me.lblHpp.TabIndex = 8
            Me.lblHpp.Text = "HPP (Rp)"
            Me.lblHpp.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'numHpp
            '
            Me.numHpp.Location = New System.Drawing.Point(300, 194)
            Me.numHpp.MaxLength = 13
            Me.numHpp.Name = "numHpp"
            Me.numHpp.Size = New System.Drawing.Size(250, 27)
            Me.numHpp.TabIndex = 9
            Me.numHpp.Text = "0"
            Me.numHpp.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'lblMasaSimpan
            '
            Me.lblMasaSimpan.Font = New System.Drawing.Font("Segoe UI", 9.0!)
            Me.lblMasaSimpan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(55, Byte), Integer), CType(CType(65, Byte), Integer))
            Me.lblMasaSimpan.Location = New System.Drawing.Point(30, 235)
            Me.lblMasaSimpan.Name = "lblMasaSimpan"
            Me.lblMasaSimpan.Size = New System.Drawing.Size(250, 22)
            Me.lblMasaSimpan.TabIndex = 10
            Me.lblMasaSimpan.Text = "Masa Simpan (jam)"
            Me.lblMasaSimpan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'numMasaSimpan
            '
            Me.numMasaSimpan.Location = New System.Drawing.Point(30, 259)
            Me.numMasaSimpan.Maximum = New Decimal(New Integer() {8760, 0, 0, 0})
            Me.numMasaSimpan.Name = "numMasaSimpan"
            Me.numMasaSimpan.Size = New System.Drawing.Size(250, 27)
            Me.numMasaSimpan.TabIndex = 11
            Me.numMasaSimpan.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            Me.numMasaSimpan.ThousandsSeparator = True
            '
            'btnTambah
            '
            Me.btnTambah.BackColor = System.Drawing.Color.FromArgb(CType(CType(43, Byte), Integer), CType(CType(94, Byte), Integer), CType(CType(142, Byte), Integer))
            Me.btnTambah.Cursor = System.Windows.Forms.Cursors.Hand
            Me.btnTambah.FlatStyle = System.Windows.Forms.FlatStyle.Flat
            Me.btnTambah.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
            Me.btnTambah.ForeColor = System.Drawing.Color.White
            Me.btnTambah.Location = New System.Drawing.Point(30, 315)
            Me.btnTambah.Name = "btnTambah"
            Me.btnTambah.Size = New System.Drawing.Size(124, 40)
            Me.btnTambah.TabIndex = 12
            Me.btnTambah.Text = "Tambah"
            Me.btnTambah.UseVisualStyleBackColor = False
            '
            'btnUbah
            '
            Me.btnUbah.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(235, Byte), Integer), CType(CType(246, Byte), Integer))
            Me.btnUbah.Cursor = System.Windows.Forms.Cursors.Hand
            Me.btnUbah.Enabled = False
            Me.btnUbah.FlatStyle = System.Windows.Forms.FlatStyle.Flat
            Me.btnUbah.ForeColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(47, Byte), Integer), CType(CType(70, Byte), Integer))
            Me.btnUbah.Location = New System.Drawing.Point(300, 305)
            Me.btnUbah.Name = "btnUbah"
            Me.btnUbah.Size = New System.Drawing.Size(124, 40)
            Me.btnUbah.TabIndex = 13
            Me.btnUbah.Text = "Ubah"
            Me.btnUbah.UseVisualStyleBackColor = False
            '
            'btnHapus
            '
            Me.btnHapus.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(235, Byte), Integer), CType(CType(246, Byte), Integer))
            Me.btnHapus.Cursor = System.Windows.Forms.Cursors.Hand
            Me.btnHapus.Enabled = False
            Me.btnHapus.FlatStyle = System.Windows.Forms.FlatStyle.Flat
            Me.btnHapus.ForeColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(47, Byte), Integer), CType(CType(70, Byte), Integer))
            Me.btnHapus.Location = New System.Drawing.Point(432, 305)
            Me.btnHapus.Name = "btnHapus"
            Me.btnHapus.Size = New System.Drawing.Size(124, 40)
            Me.btnHapus.TabIndex = 14
            Me.btnHapus.Text = "Hapus"
            Me.btnHapus.UseVisualStyleBackColor = False
            '
            'btnBersihkan
            '
            Me.btnBersihkan.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(235, Byte), Integer), CType(CType(246, Byte), Integer))
            Me.btnBersihkan.Cursor = System.Windows.Forms.Cursors.Hand
            Me.btnBersihkan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
            Me.btnBersihkan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(47, Byte), Integer), CType(CType(70, Byte), Integer))
            Me.btnBersihkan.Location = New System.Drawing.Point(432, 251)
            Me.btnBersihkan.Name = "btnBersihkan"
            Me.btnBersihkan.Size = New System.Drawing.Size(124, 40)
            Me.btnBersihkan.TabIndex = 15
            Me.btnBersihkan.Text = "Bersihkan"
            Me.btnBersihkan.UseVisualStyleBackColor = False
            '
            'lblInfoRole
            '
            Me.lblInfoRole.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Italic)
            Me.lblInfoRole.ForeColor = System.Drawing.Color.FromArgb(CType(CType(104, Byte), Integer), CType(CType(115, Byte), Integer), CType(CType(127, Byte), Integer))
            Me.lblInfoRole.Location = New System.Drawing.Point(30, 368)
            Me.lblInfoRole.Name = "lblInfoRole"
            Me.lblInfoRole.Size = New System.Drawing.Size(520, 36)
            Me.lblInfoRole.TabIndex = 16
            Me.lblInfoRole.Text = "Mode Kasir: hanya dapat menambah produk baru. Ubah dan Hapus khusus Owner."
            Me.lblInfoRole.Visible = False
            '
            'btnBundle
            '
            Me.btnBundle.BackColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(47, Byte), Integer), CType(CType(70, Byte), Integer))
            Me.btnBundle.Cursor = System.Windows.Forms.Cursors.Hand
            Me.btnBundle.FlatStyle = System.Windows.Forms.FlatStyle.Flat
            Me.btnBundle.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
            Me.btnBundle.ForeColor = System.Drawing.Color.White
            Me.btnBundle.Location = New System.Drawing.Point(30, 416)
            Me.btnBundle.Name = "btnBundle"
            Me.btnBundle.Size = New System.Drawing.Size(520, 42)
            Me.btnBundle.TabIndex = 21
            Me.btnBundle.Text = "Kelola Paket Bundle / Snack Box"
            Me.btnBundle.UseVisualStyleBackColor = False
            '
            'lblDaftarProduk
            '
            Me.lblDaftarProduk.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.lblDaftarProduk.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
            Me.lblDaftarProduk.ForeColor = System.Drawing.Color.FromArgb(CType(CType(43, Byte), Integer), CType(CType(94, Byte), Integer), CType(CType(142, Byte), Integer))
            Me.lblDaftarProduk.Location = New System.Drawing.Point(580, 75)
            Me.lblDaftarProduk.Name = "lblDaftarProduk"
            Me.lblDaftarProduk.Size = New System.Drawing.Size(510, 26)
            Me.lblDaftarProduk.TabIndex = 17
            Me.lblDaftarProduk.Text = "Daftar Produk"
            Me.lblDaftarProduk.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'txtCari
            '
            Me.txtCari.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtCari.Location = New System.Drawing.Point(580, 105)
            Me.txtCari.Name = "txtCari"
            Me.txtCari.Size = New System.Drawing.Size(330, 27)
            Me.txtCari.TabIndex = 18
            '
            'cmbFilterKategori
            '
            Me.cmbFilterKategori.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.cmbFilterKategori.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cmbFilterKategori.Items.AddRange(New Object() {"Semua Kategori", "Kue", "Roti", "Jajan Basah", "Jajan Kering"})
            Me.cmbFilterKategori.Location = New System.Drawing.Point(920, 104)
            Me.cmbFilterKategori.Name = "cmbFilterKategori"
            Me.cmbFilterKategori.Size = New System.Drawing.Size(170, 28)
            Me.cmbFilterKategori.TabIndex = 19
            '
            'dgvProduk
            '
            Me.dgvProduk.AllowUserToAddRows = False
            Me.dgvProduk.AllowUserToDeleteRows = False
            Me.dgvProduk.AllowUserToResizeRows = False
            Me.dgvProduk.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.dgvProduk.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
            Me.dgvProduk.BackgroundColor = System.Drawing.Color.White
            DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
            DataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(CType(CType(43, Byte), Integer), CType(CType(94, Byte), Integer), CType(CType(142, Byte), Integer))
            DataGridViewCellStyle1.Font = New System.Drawing.Font("Segoe UI", 9.0!)
            DataGridViewCellStyle1.ForeColor = System.Drawing.Color.White
            DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
            DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
            DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
            Me.dgvProduk.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
            Me.dgvProduk.ColumnHeadersHeight = 29
            DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
            DataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window
            DataGridViewCellStyle2.Font = New System.Drawing.Font("Segoe UI", 9.0!)
            DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText
            DataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(231, Byte), Integer), CType(CType(247, Byte), Integer))
            DataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(49, Byte), Integer), CType(CType(59, Byte), Integer))
            DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
            Me.dgvProduk.DefaultCellStyle = DataGridViewCellStyle2
            Me.dgvProduk.EnableHeadersVisualStyles = False
            Me.dgvProduk.Location = New System.Drawing.Point(580, 140)
            Me.dgvProduk.MultiSelect = False
            Me.dgvProduk.Name = "dgvProduk"
            Me.dgvProduk.ReadOnly = True
            Me.dgvProduk.RowHeadersVisible = False
            Me.dgvProduk.RowHeadersWidth = 51
            Me.dgvProduk.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
            Me.dgvProduk.Size = New System.Drawing.Size(510, 550)
            Me.dgvProduk.TabIndex = 20
            Me.dgvProduk.TabStop = False
            '
            'FrmProduk
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 20.0!)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
            Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(250, Byte), Integer))
            Me.ClientSize = New System.Drawing.Size(1120, 720)
            Me.Controls.Add(Me.lblJudulProduk)
            Me.Controls.Add(Me.lblSeksiInput)
            Me.Controls.Add(Me.lblNamaProduk)
            Me.Controls.Add(Me.txtNamaProduk)
            Me.Controls.Add(Me.lblKategori)
            Me.Controls.Add(Me.cmbKategori)
            Me.Controls.Add(Me.lblHargaJual)
            Me.Controls.Add(Me.numHargaJual)
            Me.Controls.Add(Me.lblHpp)
            Me.Controls.Add(Me.numHpp)
            Me.Controls.Add(Me.lblMasaSimpan)
            Me.Controls.Add(Me.numMasaSimpan)
            Me.Controls.Add(Me.btnTambah)
            Me.Controls.Add(Me.btnUbah)
            Me.Controls.Add(Me.btnHapus)
            Me.Controls.Add(Me.btnBersihkan)
            Me.Controls.Add(Me.lblInfoRole)
            Me.Controls.Add(Me.btnBundle)
            Me.Controls.Add(Me.lblDaftarProduk)
            Me.Controls.Add(Me.txtCari)
            Me.Controls.Add(Me.cmbFilterKategori)
            Me.Controls.Add(Me.dgvProduk)
            Me.Font = New System.Drawing.Font("Segoe UI", 9.0!)
            Me.MinimumSize = New System.Drawing.Size(960, 560)
            Me.Name = "FrmProduk"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
            Me.Text = "Data Produk - Sistem Kasir Toko Roti"
            CType(Me.numMasaSimpan, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.dgvProduk, System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

        Friend WithEvents lblJudulProduk As System.Windows.Forms.Label
        Friend WithEvents lblSeksiInput As System.Windows.Forms.Label
        Friend WithEvents lblNamaProduk As System.Windows.Forms.Label
        Friend WithEvents txtNamaProduk As System.Windows.Forms.TextBox
        Friend WithEvents lblKategori As System.Windows.Forms.Label
        Friend WithEvents cmbKategori As System.Windows.Forms.ComboBox
        Friend WithEvents lblHargaJual As System.Windows.Forms.Label
        Friend WithEvents numHargaJual As System.Windows.Forms.TextBox
        Friend WithEvents lblHpp As System.Windows.Forms.Label
        Friend WithEvents numHpp As System.Windows.Forms.TextBox
        Friend WithEvents lblMasaSimpan As System.Windows.Forms.Label
        Friend WithEvents numMasaSimpan As System.Windows.Forms.NumericUpDown
        Friend WithEvents btnTambah As System.Windows.Forms.Button
        Friend WithEvents btnUbah As System.Windows.Forms.Button
        Friend WithEvents btnHapus As System.Windows.Forms.Button
        Friend WithEvents btnBersihkan As System.Windows.Forms.Button
        Friend WithEvents lblInfoRole As System.Windows.Forms.Label
        Friend WithEvents btnBundle As System.Windows.Forms.Button
        Friend WithEvents lblDaftarProduk As System.Windows.Forms.Label
        Friend WithEvents txtCari As System.Windows.Forms.TextBox
        Friend WithEvents cmbFilterKategori As System.Windows.Forms.ComboBox
        Friend WithEvents dgvProduk As System.Windows.Forms.DataGridView
    End Class
End Namespace
