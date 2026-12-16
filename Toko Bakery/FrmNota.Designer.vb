Imports System.ComponentModel
Imports System.Drawing
Imports System.Windows.Forms

Namespace TokoRotiVB
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class FrmNota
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
            lblJudulNota = New Label()
            lblNoNota = New Label()
            txtNoNota = New TextBox()
            lblFilterStatus = New Label()
            cmbFilterStatus = New ComboBox()
            btnCari = New Button()
            btnTampilkanSemua = New Button()
            btnCetakKecil = New Button()
            btnCetak = New Button()
            btnExport = New Button()
            dgvNota = New DataGridView()
            lblUbahStatus = New Label()
            lblNotaTerpilih = New Label()
            cmbUbahStatus = New ComboBox()
            btnSimpanStatus = New Button()
            CType(dgvNota, ISupportInitialize).BeginInit()
            SuspendLayout()
            ' 
            ' lblJudulNota
            ' 
            lblJudulNota.Font = New Font("Segoe UI", 21.0F, FontStyle.Bold)
            lblJudulNota.ForeColor = Color.FromArgb(CByte(31), CByte(47), CByte(70))
            lblJudulNota.Location = New Point(28, 16)
            lblJudulNota.Name = "lblJudulNota"
            lblJudulNota.Size = New Size(700, 42)
            lblJudulNota.TabIndex = 0
            lblJudulNota.Text = "Nota Transaksi && Status Pesanan"
            lblJudulNota.TextAlign = ContentAlignment.MiddleLeft
            ' 
            ' lblNoNota
            ' 
            lblNoNota.Font = New Font("Segoe UI", 9.0F)
            lblNoNota.ForeColor = Color.FromArgb(CByte(45), CByte(55), CByte(65))
            lblNoNota.Location = New Point(30, 74)
            lblNoNota.Name = "lblNoNota"
            lblNoNota.Size = New Size(230, 22)
            lblNoNota.TabIndex = 1
            lblNoNota.Text = "Cari No. Nota atau Nama Pelanggan"
            lblNoNota.TextAlign = ContentAlignment.MiddleLeft
            ' 
            ' txtNoNota
            ' 
            txtNoNota.Location = New Point(30, 98)
            txtNoNota.Name = "txtNoNota"
            txtNoNota.Size = New Size(230, 27)
            txtNoNota.TabIndex = 2
            ' 
            ' lblFilterStatus
            ' 
            lblFilterStatus.Font = New Font("Segoe UI", 9.0F)
            lblFilterStatus.ForeColor = Color.FromArgb(CByte(45), CByte(55), CByte(65))
            lblFilterStatus.Location = New Point(272, 74)
            lblFilterStatus.Name = "lblFilterStatus"
            lblFilterStatus.Size = New Size(135, 22)
            lblFilterStatus.TabIndex = 3
            lblFilterStatus.Text = "Filter Status"
            lblFilterStatus.TextAlign = ContentAlignment.MiddleLeft
            ' 
            ' cmbFilterStatus
            ' 
            cmbFilterStatus.DropDownStyle = ComboBoxStyle.DropDownList
            cmbFilterStatus.Items.AddRange(New Object() {"Semua Status", "BARU", "DIPROSES", "SELESAI", "BATAL"})
            cmbFilterStatus.Location = New Point(272, 97)
            cmbFilterStatus.Name = "cmbFilterStatus"
            cmbFilterStatus.Size = New Size(135, 28)
            cmbFilterStatus.TabIndex = 4
            ' 
            ' btnCari
            ' 
            btnCari.BackColor = Color.FromArgb(CByte(43), CByte(94), CByte(142))
            btnCari.Cursor = Cursors.Hand
            btnCari.FlatStyle = FlatStyle.Flat
            btnCari.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
            btnCari.ForeColor = Color.White
            btnCari.Location = New Point(419, 93)
            btnCari.Name = "btnCari"
            btnCari.Size = New Size(105, 36)
            btnCari.TabIndex = 5
            btnCari.Text = "Cari"
            btnCari.UseVisualStyleBackColor = False
            ' 
            ' btnTampilkanSemua
            ' 
            btnTampilkanSemua.BackColor = Color.FromArgb(CByte(224), CByte(235), CByte(246))
            btnTampilkanSemua.Cursor = Cursors.Hand
            btnTampilkanSemua.FlatStyle = FlatStyle.Flat
            btnTampilkanSemua.ForeColor = Color.FromArgb(CByte(31), CByte(47), CByte(70))
            btnTampilkanSemua.Location = New Point(534, 93)
            btnTampilkanSemua.Name = "btnTampilkanSemua"
            btnTampilkanSemua.Size = New Size(140, 36)
            btnTampilkanSemua.TabIndex = 6
            btnTampilkanSemua.Text = "Tampilkan Semua"
            btnTampilkanSemua.UseVisualStyleBackColor = False
            ' 
            ' btnCetakKecil
            ' 
            btnCetakKecil.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            btnCetakKecil.BackColor = Color.FromArgb(CByte(43), CByte(94), CByte(142))
            btnCetakKecil.Cursor = Cursors.Hand
            btnCetakKecil.FlatStyle = FlatStyle.Flat
            btnCetakKecil.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
            btnCetakKecil.ForeColor = Color.White
            btnCetakKecil.Location = New Point(802, 93)
            btnCetakKecil.Name = "btnCetakKecil"
            btnCetakKecil.Size = New Size(130, 36)
            btnCetakKecil.TabIndex = 7
            btnCetakKecil.Text = "Nota Kecil"
            btnCetakKecil.UseVisualStyleBackColor = False
            ' 
            ' btnCetak
            ' 
            btnCetak.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            btnCetak.BackColor = Color.FromArgb(CByte(43), CByte(94), CByte(142))
            btnCetak.Cursor = Cursors.Hand
            btnCetak.FlatStyle = FlatStyle.Flat
            btnCetak.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
            btnCetak.ForeColor = Color.White
            btnCetak.Location = New Point(940, 93)
            btnCetak.Name = "btnCetak"
            btnCetak.Size = New Size(130, 36)
            btnCetak.TabIndex = 8
            btnCetak.Text = "Nota Besar"
            btnCetak.UseVisualStyleBackColor = False
            ' 
            ' btnExport
            ' 
            btnExport.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            btnExport.BackColor = Color.FromArgb(CByte(224), CByte(235), CByte(246))
            btnExport.Cursor = Cursors.Hand
            btnExport.FlatStyle = FlatStyle.Flat
            btnExport.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
            btnExport.ForeColor = Color.FromArgb(CByte(31), CByte(47), CByte(70))
            btnExport.Location = New Point(1078, 93)
            btnExport.Name = "btnExport"
            btnExport.Size = New Size(132, 36)
            btnExport.TabIndex = 9
            btnExport.Text = "Export CSV"
            btnExport.UseVisualStyleBackColor = False
            ' 
            ' dgvNota
            ' 
            dgvNota.AllowUserToAddRows = False
            dgvNota.AllowUserToDeleteRows = False
            dgvNota.AllowUserToResizeRows = False
            dgvNota.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
            dgvNota.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells
            dgvNota.BackgroundColor = Color.White
            DataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft
            DataGridViewCellStyle1.BackColor = Color.FromArgb(CByte(43), CByte(94), CByte(142))
            DataGridViewCellStyle1.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
            DataGridViewCellStyle1.ForeColor = Color.White
            DataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight
            DataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText
            DataGridViewCellStyle1.WrapMode = DataGridViewTriState.True
            dgvNota.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
            dgvNota.ColumnHeadersHeight = 32
            DataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft
            DataGridViewCellStyle2.BackColor = SystemColors.Window
            DataGridViewCellStyle2.Font = New Font("Segoe UI", 9.0F)
            DataGridViewCellStyle2.ForeColor = SystemColors.ControlText
            DataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(CByte(214), CByte(231), CByte(247))
            DataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(CByte(40), CByte(49), CByte(59))
            DataGridViewCellStyle2.WrapMode = DataGridViewTriState.False
            dgvNota.DefaultCellStyle = DataGridViewCellStyle2
            dgvNota.EnableHeadersVisualStyles = False
            dgvNota.Location = New Point(30, 146)
            dgvNota.MultiSelect = False
            dgvNota.Name = "dgvNota"
            dgvNota.ReadOnly = True
            dgvNota.RowHeadersVisible = False
            dgvNota.RowHeadersWidth = 51
            dgvNota.SelectionMode = DataGridViewSelectionMode.FullRowSelect
            dgvNota.Size = New Size(1180, 504)
            dgvNota.TabIndex = 9
            ' 
            ' lblUbahStatus
            ' 
            lblUbahStatus.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
            lblUbahStatus.Font = New Font("Segoe UI", 9.0F)
            lblUbahStatus.ForeColor = Color.FromArgb(CByte(45), CByte(55), CByte(65))
            lblUbahStatus.Location = New Point(30, 672)
            lblUbahStatus.Name = "lblUbahStatus"
            lblUbahStatus.Size = New Size(185, 24)
            lblUbahStatus.TabIndex = 10
            lblUbahStatus.Text = "Ubah Status Pesanan Terpilih:"
            lblUbahStatus.TextAlign = ContentAlignment.MiddleLeft
            ' 
            ' lblNotaTerpilih
            ' 
            lblNotaTerpilih.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
            lblNotaTerpilih.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
            lblNotaTerpilih.ForeColor = Color.FromArgb(CByte(31), CByte(47), CByte(70))
            lblNotaTerpilih.Location = New Point(220, 672)
            lblNotaTerpilih.Name = "lblNotaTerpilih"
            lblNotaTerpilih.Size = New Size(245, 24)
            lblNotaTerpilih.TabIndex = 11
            lblNotaTerpilih.Text = "Belum ada nota dipilih"
            lblNotaTerpilih.TextAlign = ContentAlignment.MiddleLeft
            ' 
            ' cmbUbahStatus
            ' 
            cmbUbahStatus.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
            cmbUbahStatus.DropDownStyle = ComboBoxStyle.DropDownList
            cmbUbahStatus.Enabled = False
            cmbUbahStatus.Items.AddRange(New Object() {"BARU", "DIPROSES", "SELESAI", "BATAL"})
            cmbUbahStatus.Location = New Point(475, 670)
            cmbUbahStatus.Name = "cmbUbahStatus"
            cmbUbahStatus.Size = New Size(140, 28)
            cmbUbahStatus.TabIndex = 12
            ' 
            ' btnSimpanStatus
            ' 
            btnSimpanStatus.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
            btnSimpanStatus.BackColor = Color.FromArgb(CByte(43), CByte(94), CByte(142))
            btnSimpanStatus.Cursor = Cursors.Hand
            btnSimpanStatus.Enabled = False
            btnSimpanStatus.FlatStyle = FlatStyle.Flat
            btnSimpanStatus.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
            btnSimpanStatus.ForeColor = Color.White
            btnSimpanStatus.Location = New Point(625, 666)
            btnSimpanStatus.Name = "btnSimpanStatus"
            btnSimpanStatus.Size = New Size(145, 36)
            btnSimpanStatus.TabIndex = 13
            btnSimpanStatus.Text = "Simpan Status"
            btnSimpanStatus.UseVisualStyleBackColor = False
            ' 
            ' FrmNota
            ' 
            AutoScaleDimensions = New SizeF(8.0F, 20.0F)
            AutoScaleMode = AutoScaleMode.Font
            BackColor = Color.FromArgb(CByte(245), CByte(247), CByte(250))
            ClientSize = New Size(1240, 724)
            Controls.Add(lblJudulNota)
            Controls.Add(lblNoNota)
            Controls.Add(txtNoNota)
            Controls.Add(lblFilterStatus)
            Controls.Add(cmbFilterStatus)
            Controls.Add(btnCari)
            Controls.Add(btnTampilkanSemua)
            Controls.Add(btnCetakKecil)
            Controls.Add(btnCetak)
            Controls.Add(btnExport)
            Controls.Add(dgvNota)
            Controls.Add(lblUbahStatus)
            Controls.Add(lblNotaTerpilih)
            Controls.Add(cmbUbahStatus)
            Controls.Add(btnSimpanStatus)
            Font = New Font("Segoe UI", 9.0F)
            MinimumSize = New Size(1020, 600)
            Name = "FrmNota"
            StartPosition = FormStartPosition.CenterScreen
            Text = "Nota & Status Pesanan - Sistem Kasir Toko Roti"
            CType(dgvNota, ISupportInitialize).EndInit()
            ResumeLayout(False)
            PerformLayout()
        End Sub

        Friend WithEvents lblJudulNota As System.Windows.Forms.Label
        Friend WithEvents lblNoNota As System.Windows.Forms.Label
        Friend WithEvents txtNoNota As System.Windows.Forms.TextBox
        Friend WithEvents lblFilterStatus As System.Windows.Forms.Label
        Friend WithEvents cmbFilterStatus As System.Windows.Forms.ComboBox
        Friend WithEvents btnCari As System.Windows.Forms.Button
        Friend WithEvents btnTampilkanSemua As System.Windows.Forms.Button
        Friend WithEvents btnCetakKecil As System.Windows.Forms.Button
        Friend WithEvents btnCetak As System.Windows.Forms.Button
        Friend WithEvents btnExport As System.Windows.Forms.Button
        Friend WithEvents dgvNota As System.Windows.Forms.DataGridView
        Friend WithEvents lblUbahStatus As System.Windows.Forms.Label
        Friend WithEvents lblNotaTerpilih As System.Windows.Forms.Label
        Friend WithEvents cmbUbahStatus As System.Windows.Forms.ComboBox
        Friend WithEvents btnSimpanStatus As System.Windows.Forms.Button
    End Class
End Namespace
