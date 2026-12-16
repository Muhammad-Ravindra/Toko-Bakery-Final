Imports System.ComponentModel
Imports System.Drawing
Imports System.Windows.Forms
Imports CrystalDecisions.Windows.Forms

Namespace TokoRotiVB
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class FrmLaporan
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
            Me.pnlFilter = New System.Windows.Forms.Panel()
            Me.lblJudul = New System.Windows.Forms.Label()
            Me.lblAwal = New System.Windows.Forms.Label()
            Me.dtpAwal = New System.Windows.Forms.DateTimePicker()
            Me.lblAkhir = New System.Windows.Forms.Label()
            Me.dtpAkhir = New System.Windows.Forms.DateTimePicker()
            Me.lblStatus = New System.Windows.Forms.Label()
            Me.cmbFilterStatus = New System.Windows.Forms.ComboBox()
            Me.lblStatusBayar = New System.Windows.Forms.Label()
            Me.cmbFilterBayar = New System.Windows.Forms.ComboBox()
            Me.btnCetak = New System.Windows.Forms.Button()
            Me.btnExport = New System.Windows.Forms.Button()
            Me.btnKembaliTabel = New System.Windows.Forms.Button()
            Me.btnTampilkan = New System.Windows.Forms.Button()
            Me.lblInfoRingkas = New System.Windows.Forms.Label()
            Me.dgvLaporan = New System.Windows.Forms.DataGridView()
            Me.CrystalReportViewer1 = New CrystalDecisions.Windows.Forms.CrystalReportViewer()
            Me.pnlFilter.SuspendLayout()
            CType(Me.dgvLaporan, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.SuspendLayout()
            '
            'pnlFilter
            '
            Me.pnlFilter.BackColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(250, Byte), Integer))
            Me.pnlFilter.Controls.Add(Me.lblJudul)
            Me.pnlFilter.Controls.Add(Me.lblAwal)
            Me.pnlFilter.Controls.Add(Me.dtpAwal)
            Me.pnlFilter.Controls.Add(Me.lblAkhir)
            Me.pnlFilter.Controls.Add(Me.dtpAkhir)
            Me.pnlFilter.Controls.Add(Me.lblStatus)
            Me.pnlFilter.Controls.Add(Me.cmbFilterStatus)
            Me.pnlFilter.Controls.Add(Me.lblStatusBayar)
            Me.pnlFilter.Controls.Add(Me.cmbFilterBayar)
            Me.pnlFilter.Controls.Add(Me.btnCetak)
            Me.pnlFilter.Controls.Add(Me.btnExport)
            Me.pnlFilter.Controls.Add(Me.btnKembaliTabel)
            Me.pnlFilter.Controls.Add(Me.btnTampilkan)
            Me.pnlFilter.Controls.Add(Me.lblInfoRingkas)
            Me.pnlFilter.Dock = System.Windows.Forms.DockStyle.Top
            Me.pnlFilter.Location = New System.Drawing.Point(0, 0)
            Me.pnlFilter.Name = "pnlFilter"
            Me.pnlFilter.Size = New System.Drawing.Size(1240, 122)
            Me.pnlFilter.TabIndex = 0
            '
            'lblJudul
            '
            Me.lblJudul.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold)
            Me.lblJudul.ForeColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(47, Byte), Integer), CType(CType(70, Byte), Integer))
            Me.lblJudul.Location = New System.Drawing.Point(20, 12)
            Me.lblJudul.Name = "lblJudul"
            Me.lblJudul.Size = New System.Drawing.Size(560, 34)
            Me.lblJudul.TabIndex = 0
            Me.lblJudul.Text = "Laporan Penjualan Toko Roti"
            Me.lblJudul.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'lblAwal
            '
            Me.lblAwal.Font = New System.Drawing.Font("Segoe UI", 9.0!)
            Me.lblAwal.ForeColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(55, Byte), Integer), CType(CType(65, Byte), Integer))
            Me.lblAwal.Location = New System.Drawing.Point(20, 54)
            Me.lblAwal.Name = "lblAwal"
            Me.lblAwal.Size = New System.Drawing.Size(120, 20)
            Me.lblAwal.TabIndex = 2
            Me.lblAwal.Text = "Dari Tanggal"
            '
            'dtpAwal
            '
            Me.dtpAwal.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
            Me.dtpAwal.Location = New System.Drawing.Point(20, 76)
            Me.dtpAwal.Name = "dtpAwal"
            Me.dtpAwal.Size = New System.Drawing.Size(135, 27)
            Me.dtpAwal.TabIndex = 3
            '
            'lblAkhir
            '
            Me.lblAkhir.Font = New System.Drawing.Font("Segoe UI", 9.0!)
            Me.lblAkhir.ForeColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(55, Byte), Integer), CType(CType(65, Byte), Integer))
            Me.lblAkhir.Location = New System.Drawing.Point(170, 54)
            Me.lblAkhir.Name = "lblAkhir"
            Me.lblAkhir.Size = New System.Drawing.Size(120, 20)
            Me.lblAkhir.TabIndex = 4
            Me.lblAkhir.Text = "Sampai Tanggal"
            '
            'dtpAkhir
            '
            Me.dtpAkhir.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
            Me.dtpAkhir.Location = New System.Drawing.Point(170, 76)
            Me.dtpAkhir.Name = "dtpAkhir"
            Me.dtpAkhir.Size = New System.Drawing.Size(135, 27)
            Me.dtpAkhir.TabIndex = 5
            '
            'lblStatus
            '
            Me.lblStatus.Font = New System.Drawing.Font("Segoe UI", 9.0!)
            Me.lblStatus.ForeColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(55, Byte), Integer), CType(CType(65, Byte), Integer))
            Me.lblStatus.Location = New System.Drawing.Point(320, 54)
            Me.lblStatus.Name = "lblStatus"
            Me.lblStatus.Size = New System.Drawing.Size(140, 20)
            Me.lblStatus.TabIndex = 6
            Me.lblStatus.Text = "Status Pesanan"
            '
            'cmbFilterStatus
            '
            Me.cmbFilterStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cmbFilterStatus.Items.AddRange(New Object() {"Semua Status", "BARU", "DIPROSES", "SELESAI", "BATAL"})
            Me.cmbFilterStatus.Location = New System.Drawing.Point(320, 75)
            Me.cmbFilterStatus.Name = "cmbFilterStatus"
            Me.cmbFilterStatus.Size = New System.Drawing.Size(145, 28)
            Me.cmbFilterStatus.TabIndex = 7
            '
            'lblStatusBayar
            '
            Me.lblStatusBayar.Font = New System.Drawing.Font("Segoe UI", 9.0!)
            Me.lblStatusBayar.ForeColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(55, Byte), Integer), CType(CType(65, Byte), Integer))
            Me.lblStatusBayar.Location = New System.Drawing.Point(480, 54)
            Me.lblStatusBayar.Name = "lblStatusBayar"
            Me.lblStatusBayar.Size = New System.Drawing.Size(140, 20)
            Me.lblStatusBayar.TabIndex = 8
            Me.lblStatusBayar.Text = "Status Pembayaran"
            '
            'cmbFilterBayar
            '
            Me.cmbFilterBayar.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cmbFilterBayar.Items.AddRange(New Object() {"Semua Bayar", "BELUM", "DP", "LUNAS"})
            Me.cmbFilterBayar.Location = New System.Drawing.Point(480, 75)
            Me.cmbFilterBayar.Name = "cmbFilterBayar"
            Me.cmbFilterBayar.Size = New System.Drawing.Size(145, 28)
            Me.cmbFilterBayar.TabIndex = 9
            '
            'btnCetak
            '
            Me.btnCetak.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.btnCetak.BackColor = System.Drawing.Color.FromArgb(CType(CType(43, Byte), Integer), CType(CType(94, Byte), Integer), CType(CType(142, Byte), Integer))
            Me.btnCetak.Cursor = System.Windows.Forms.Cursors.Hand
            Me.btnCetak.FlatStyle = System.Windows.Forms.FlatStyle.Flat
            Me.btnCetak.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
            Me.btnCetak.ForeColor = System.Drawing.Color.White
            Me.btnCetak.Location = New System.Drawing.Point(655, 70)
            Me.btnCetak.Name = "btnCetak"
            Me.btnCetak.Size = New System.Drawing.Size(95, 36)
            Me.btnCetak.TabIndex = 10
            Me.btnCetak.Text = "Cetak"
            Me.btnCetak.UseVisualStyleBackColor = False
            '
            'btnExport
            '
            Me.btnExport.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.btnExport.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(235, Byte), Integer), CType(CType(246, Byte), Integer))
            Me.btnExport.Cursor = System.Windows.Forms.Cursors.Hand
            Me.btnExport.FlatStyle = System.Windows.Forms.FlatStyle.Flat
            Me.btnExport.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
            Me.btnExport.ForeColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(47, Byte), Integer), CType(CType(70, Byte), Integer))
            Me.btnExport.Location = New System.Drawing.Point(758, 70)
            Me.btnExport.Name = "btnExport"
            Me.btnExport.Size = New System.Drawing.Size(110, 36)
            Me.btnExport.TabIndex = 11
            Me.btnExport.Text = "Export"
            Me.btnExport.UseVisualStyleBackColor = False
            '
            'btnKembaliTabel
            '
            Me.btnKembaliTabel.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.btnKembaliTabel.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(235, Byte), Integer), CType(CType(246, Byte), Integer))
            Me.btnKembaliTabel.Cursor = System.Windows.Forms.Cursors.Hand
            Me.btnKembaliTabel.FlatStyle = System.Windows.Forms.FlatStyle.Flat
            Me.btnKembaliTabel.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
            Me.btnKembaliTabel.ForeColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(47, Byte), Integer), CType(CType(70, Byte), Integer))
            Me.btnKembaliTabel.Location = New System.Drawing.Point(876, 70)
            Me.btnKembaliTabel.Name = "btnKembaliTabel"
            Me.btnKembaliTabel.Size = New System.Drawing.Size(145, 36)
            Me.btnKembaliTabel.TabIndex = 12
            Me.btnKembaliTabel.Text = "Lihat Daftar Tabel"
            Me.btnKembaliTabel.UseVisualStyleBackColor = False
            Me.btnKembaliTabel.Visible = False
            '
            'btnTampilkan
            '
            Me.btnTampilkan.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.btnTampilkan.BackColor = System.Drawing.Color.FromArgb(CType(CType(43, Byte), Integer), CType(CType(94, Byte), Integer), CType(CType(142, Byte), Integer))
            Me.btnTampilkan.Cursor = System.Windows.Forms.Cursors.Hand
            Me.btnTampilkan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
            Me.btnTampilkan.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
            Me.btnTampilkan.ForeColor = System.Drawing.Color.White
            Me.btnTampilkan.Location = New System.Drawing.Point(1029, 70)
            Me.btnTampilkan.Name = "btnTampilkan"
            Me.btnTampilkan.Size = New System.Drawing.Size(191, 36)
            Me.btnTampilkan.TabIndex = 13
            Me.btnTampilkan.Text = "Tampilkan Crystal Report"
            Me.btnTampilkan.UseVisualStyleBackColor = False
            '
            'lblInfoRingkas
            '
            Me.lblInfoRingkas.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.lblInfoRingkas.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
            Me.lblInfoRingkas.ForeColor = System.Drawing.Color.FromArgb(CType(CType(43, Byte), Integer), CType(CType(94, Byte), Integer), CType(CType(142, Byte), Integer))
            Me.lblInfoRingkas.Location = New System.Drawing.Point(640, 16)
            Me.lblInfoRingkas.Name = "lblInfoRingkas"
            Me.lblInfoRingkas.Size = New System.Drawing.Size(580, 26)
            Me.lblInfoRingkas.TabIndex = 1
            Me.lblInfoRingkas.Text = "Menampilkan 0 pesanan"
            Me.lblInfoRingkas.TextAlign = System.Drawing.ContentAlignment.MiddleRight
            '
            'dgvLaporan
            '
            Me.dgvLaporan.AllowUserToAddRows = False
            Me.dgvLaporan.AllowUserToDeleteRows = False
            Me.dgvLaporan.AllowUserToResizeRows = False
            Me.dgvLaporan.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells
            Me.dgvLaporan.BackgroundColor = System.Drawing.Color.White
            DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
            DataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(CType(CType(43, Byte), Integer), CType(CType(94, Byte), Integer), CType(CType(142, Byte), Integer))
            DataGridViewCellStyle1.Font = New System.Drawing.Font("Segoe UI", 9.0!)
            DataGridViewCellStyle1.ForeColor = System.Drawing.Color.White
            DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
            DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
            DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
            Me.dgvLaporan.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
            Me.dgvLaporan.ColumnHeadersHeight = 32
            DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
            DataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window
            DataGridViewCellStyle2.Font = New System.Drawing.Font("Segoe UI", 9.0!)
            DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText
            DataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(231, Byte), Integer), CType(CType(247, Byte), Integer))
            DataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(49, Byte), Integer), CType(CType(59, Byte), Integer))
            DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
            Me.dgvLaporan.DefaultCellStyle = DataGridViewCellStyle2
            Me.dgvLaporan.Dock = System.Windows.Forms.DockStyle.Fill
            Me.dgvLaporan.EnableHeadersVisualStyles = False
            Me.dgvLaporan.Location = New System.Drawing.Point(0, 122)
            Me.dgvLaporan.MultiSelect = False
            Me.dgvLaporan.Name = "dgvLaporan"
            Me.dgvLaporan.ReadOnly = True
            Me.dgvLaporan.RowHeadersVisible = False
            Me.dgvLaporan.RowHeadersWidth = 51
            Me.dgvLaporan.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
            Me.dgvLaporan.Size = New System.Drawing.Size(1240, 598)
            Me.dgvLaporan.TabIndex = 1
            '
            'CrystalReportViewer1
            '
            Me.CrystalReportViewer1.ActiveViewIndex = -1
            Me.CrystalReportViewer1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
            Me.CrystalReportViewer1.Cursor = System.Windows.Forms.Cursors.Default
            Me.CrystalReportViewer1.Dock = System.Windows.Forms.DockStyle.Fill
            Me.CrystalReportViewer1.Location = New System.Drawing.Point(0, 122)
            Me.CrystalReportViewer1.Name = "CrystalReportViewer1"
            Me.CrystalReportViewer1.Size = New System.Drawing.Size(1240, 598)
            Me.CrystalReportViewer1.TabIndex = 2
            Me.CrystalReportViewer1.Visible = False
            '
            'FrmLaporan
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 20.0!)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
            Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(250, Byte), Integer))
            Me.ClientSize = New System.Drawing.Size(1240, 720)
            Me.Controls.Add(Me.CrystalReportViewer1)
            Me.Controls.Add(Me.dgvLaporan)
            Me.Controls.Add(Me.pnlFilter)
            Me.Font = New System.Drawing.Font("Segoe UI", 9.0!)
            Me.MinimumSize = New System.Drawing.Size(1080, 600)
            Me.Name = "FrmLaporan"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
            Me.Text = "Laporan Penjualan - Sistem Kasir Toko Roti"
            Me.pnlFilter.ResumeLayout(False)
            CType(Me.dgvLaporan, System.ComponentModel.ISupportInitialize).EndInit()
            Me.ResumeLayout(False)

        End Sub

        Friend WithEvents pnlFilter As Panel
        Friend WithEvents lblJudul As Label
        Friend WithEvents lblInfoRingkas As Label
        Friend WithEvents lblAwal As Label
        Friend WithEvents dtpAwal As DateTimePicker
        Friend WithEvents lblAkhir As Label
        Friend WithEvents dtpAkhir As DateTimePicker
        Friend WithEvents lblStatus As Label
        Friend WithEvents cmbFilterStatus As ComboBox
        Friend WithEvents lblStatusBayar As Label
        Friend WithEvents cmbFilterBayar As ComboBox
        Friend WithEvents btnCetak As Button
        Friend WithEvents btnExport As Button
        Friend WithEvents btnKembaliTabel As Button
        Friend WithEvents btnTampilkan As Button
        Friend WithEvents dgvLaporan As DataGridView
        Friend WithEvents CrystalReportViewer1 As CrystalReportViewer
    End Class
End Namespace
