Imports System.ComponentModel
Imports System.Drawing
Imports System.Windows.Forms

Namespace TokoRotiVB
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class FrmDashboard
        Inherits System.Windows.Forms.Form

        Private components As IContainer

        <System.Diagnostics.DebuggerNonUserCode()>
        Protected Overrides Sub Dispose(disposing As Boolean)
            If disposing AndAlso components IsNot Nothing Then components.Dispose()
            MyBase.Dispose(disposing)
        End Sub

        <System.Diagnostics.DebuggerStepThrough()>
        Private Sub InitializeComponent()
            pnlSidebar = New Panel()
            lblBrand = New Label()
            btnPelanggan = New Button()
            btnProduk = New Button()
            btnPesanan = New Button()
            btnPembayaran = New Button()
            btnNota = New Button()
            btnLaporan = New Button()
            btnLogout = New Button()
            pnlKonten = New Panel()
            lblJudul = New Label()
            lblWelcome = New Label()
            btnRefresh = New Button()
            pnlSidebar.SuspendLayout()
            pnlKonten.SuspendLayout()
            SuspendLayout()
            ' 
            ' pnlSidebar
            ' 
            pnlSidebar.BackColor = Color.FromArgb(CByte(31), CByte(47), CByte(70))
            pnlSidebar.Controls.Add(lblBrand)
            pnlSidebar.Controls.Add(btnPelanggan)
            pnlSidebar.Controls.Add(btnProduk)
            pnlSidebar.Controls.Add(btnPesanan)
            pnlSidebar.Controls.Add(btnPembayaran)
            pnlSidebar.Controls.Add(btnNota)
            pnlSidebar.Controls.Add(btnLaporan)
            pnlSidebar.Controls.Add(btnLogout)
            pnlSidebar.Dock = DockStyle.Left
            pnlSidebar.Location = New Point(0, 0)
            pnlSidebar.Name = "pnlSidebar"
            pnlSidebar.Size = New Size(260, 740)
            pnlSidebar.TabIndex = 0
            ' 
            ' lblBrand
            ' 
            lblBrand.Font = New Font("Segoe UI", 18.0F, FontStyle.Bold)
            lblBrand.ForeColor = Color.White
            lblBrand.Location = New Point(20, 22)
            lblBrand.Name = "lblBrand"
            lblBrand.Size = New Size(220, 64)
            lblBrand.TabIndex = 1
            lblBrand.Text = "TOKO ROTI"
            lblBrand.TextAlign = ContentAlignment.MiddleCenter
            ' 
            ' btnPelanggan
            ' 
            btnPelanggan.BackColor = Color.FromArgb(CByte(49), CByte(66), CByte(89))
            btnPelanggan.Cursor = Cursors.Hand
            btnPelanggan.FlatAppearance.BorderSize = 0
            btnPelanggan.FlatStyle = FlatStyle.Flat
            btnPelanggan.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
            btnPelanggan.ForeColor = Color.White
            btnPelanggan.Location = New Point(20, 112)
            btnPelanggan.Name = "btnPelanggan"
            btnPelanggan.Size = New Size(220, 48)
            btnPelanggan.TabIndex = 2
            btnPelanggan.Text = "Data Pelanggan"
            btnPelanggan.UseVisualStyleBackColor = False
            ' 
            ' btnProduk
            ' 
            btnProduk.BackColor = Color.FromArgb(CByte(49), CByte(66), CByte(89))
            btnProduk.Cursor = Cursors.Hand
            btnProduk.FlatAppearance.BorderSize = 0
            btnProduk.FlatStyle = FlatStyle.Flat
            btnProduk.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
            btnProduk.ForeColor = Color.White
            btnProduk.Location = New Point(20, 172)
            btnProduk.Name = "btnProduk"
            btnProduk.Size = New Size(220, 48)
            btnProduk.TabIndex = 3
            btnProduk.Text = "Data Produk"
            btnProduk.UseVisualStyleBackColor = False
            ' 
            ' btnPesanan
            ' 
            btnPesanan.BackColor = Color.FromArgb(CByte(49), CByte(66), CByte(89))
            btnPesanan.Cursor = Cursors.Hand
            btnPesanan.FlatAppearance.BorderSize = 0
            btnPesanan.FlatStyle = FlatStyle.Flat
            btnPesanan.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
            btnPesanan.ForeColor = Color.White
            btnPesanan.Location = New Point(20, 232)
            btnPesanan.Name = "btnPesanan"
            btnPesanan.Size = New Size(220, 48)
            btnPesanan.TabIndex = 4
            btnPesanan.Text = "Pemesanan"
            btnPesanan.UseVisualStyleBackColor = False
            ' 
            ' btnPembayaran
            ' 
            btnPembayaran.BackColor = Color.FromArgb(CByte(49), CByte(66), CByte(89))
            btnPembayaran.Cursor = Cursors.Hand
            btnPembayaran.FlatAppearance.BorderSize = 0
            btnPembayaran.FlatStyle = FlatStyle.Flat
            btnPembayaran.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
            btnPembayaran.ForeColor = Color.White
            btnPembayaran.Location = New Point(20, 292)
            btnPembayaran.Name = "btnPembayaran"
            btnPembayaran.Size = New Size(220, 48)
            btnPembayaran.TabIndex = 5
            btnPembayaran.Text = "Pembayaran"
            btnPembayaran.UseVisualStyleBackColor = False
            ' 
            ' btnNota
            ' 
            btnNota.BackColor = Color.FromArgb(CByte(49), CByte(66), CByte(89))
            btnNota.Cursor = Cursors.Hand
            btnNota.FlatAppearance.BorderSize = 0
            btnNota.FlatStyle = FlatStyle.Flat
            btnNota.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
            btnNota.ForeColor = Color.White
            btnNota.Location = New Point(20, 352)
            btnNota.Name = "btnNota"
            btnNota.Size = New Size(220, 48)
            btnNota.TabIndex = 6
            btnNota.Text = "Nota && Status Pesanan"
            btnNota.UseVisualStyleBackColor = False
            ' 
            ' btnLaporan
            ' 
            btnLaporan.BackColor = Color.FromArgb(CByte(49), CByte(66), CByte(89))
            btnLaporan.Cursor = Cursors.Hand
            btnLaporan.FlatAppearance.BorderSize = 0
            btnLaporan.FlatStyle = FlatStyle.Flat
            btnLaporan.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
            btnLaporan.ForeColor = Color.White
            btnLaporan.Location = New Point(20, 412)
            btnLaporan.Name = "btnLaporan"
            btnLaporan.Size = New Size(220, 48)
            btnLaporan.TabIndex = 7
            btnLaporan.Text = "Laporan Penjualan"
            btnLaporan.UseVisualStyleBackColor = False
            ' 
            ' btnLogout
            ' 
            btnLogout.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
            btnLogout.BackColor = Color.FromArgb(CByte(224), CByte(235), CByte(246))
            btnLogout.Cursor = Cursors.Hand
            btnLogout.FlatAppearance.BorderSize = 0
            btnLogout.FlatStyle = FlatStyle.Flat
            btnLogout.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
            btnLogout.ForeColor = Color.FromArgb(CByte(31), CByte(47), CByte(70))
            btnLogout.Location = New Point(20, 668)
            btnLogout.Name = "btnLogout"
            btnLogout.Size = New Size(220, 46)
            btnLogout.TabIndex = 7
            btnLogout.Text = "Keluar / Logout"
            btnLogout.UseVisualStyleBackColor = False
            ' 
            ' pnlKonten
            ' 
            pnlKonten.BackColor = Color.FromArgb(CByte(245), CByte(247), CByte(250))
            pnlKonten.Controls.Add(btnRefresh)
            pnlKonten.Controls.Add(lblJudul)
            pnlKonten.Controls.Add(lblWelcome)
            pnlKonten.Dock = DockStyle.Fill
            pnlKonten.Location = New Point(260, 0)
            pnlKonten.Name = "pnlKonten"
            pnlKonten.Size = New Size(1020, 740)
            pnlKonten.TabIndex = 8
            ' 
            ' lblJudul
            ' 
            lblJudul.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
            lblJudul.Font = New Font("Segoe UI", 20.0F, FontStyle.Bold)
            lblJudul.ForeColor = Color.FromArgb(CByte(31), CByte(47), CByte(70))
            lblJudul.Location = New Point(28, 22)
            lblJudul.Name = "lblJudul"
            lblJudul.Size = New Size(810, 44)
            lblJudul.TabIndex = 9
            lblJudul.Text = "Dashboard Sistem Kasir Toko Roti"
            lblJudul.TextAlign = ContentAlignment.MiddleLeft
            ' 
            ' lblWelcome
            ' 
            lblWelcome.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
            lblWelcome.Font = New Font("Segoe UI", 10.5F)
            lblWelcome.ForeColor = Color.FromArgb(CByte(80), CByte(91), CByte(103))
            lblWelcome.Location = New Point(28, 70)
            lblWelcome.Name = "lblWelcome"
            lblWelcome.Size = New Size(810, 32)
            lblWelcome.TabIndex = 10
            lblWelcome.Text = "Pengguna:"
            lblWelcome.TextAlign = ContentAlignment.MiddleLeft
            ' 
            ' btnRefresh
            ' 
            btnRefresh.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            btnRefresh.BackColor = Color.FromArgb(CByte(43), CByte(94), CByte(142))
            btnRefresh.Cursor = Cursors.Hand
            btnRefresh.FlatStyle = FlatStyle.Flat
            btnRefresh.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
            btnRefresh.ForeColor = Color.White
            btnRefresh.Location = New Point(872, 28)
            btnRefresh.Name = "btnRefresh"
            btnRefresh.Size = New Size(120, 38)
            btnRefresh.TabIndex = 11
            btnRefresh.Text = "Muat Ulang"
            btnRefresh.UseVisualStyleBackColor = False
            ' 
            ' FrmDashboard
            ' 
            AutoScaleDimensions = New SizeF(8.0F, 20.0F)
            AutoScaleMode = AutoScaleMode.Font
            BackColor = Color.FromArgb(CByte(245), CByte(247), CByte(250))
            ClientSize = New Size(1280, 740)
            Controls.Add(pnlKonten)
            Controls.Add(pnlSidebar)
            Font = New Font("Segoe UI", 9.0F)
            MinimumSize = New Size(1024, 640)
            Name = "FrmDashboard"
            StartPosition = FormStartPosition.CenterScreen
            Text = "Dashboard - Sistem Kasir Toko Roti"
            pnlSidebar.ResumeLayout(False)
            pnlKonten.ResumeLayout(False)
            ResumeLayout(False)
        End Sub

        Friend WithEvents pnlSidebar As System.Windows.Forms.Panel
        Friend WithEvents lblBrand As System.Windows.Forms.Label
        Friend WithEvents btnPelanggan As System.Windows.Forms.Button
        Friend WithEvents btnProduk As System.Windows.Forms.Button
        Friend WithEvents btnPesanan As System.Windows.Forms.Button
        Friend WithEvents btnPembayaran As System.Windows.Forms.Button
        Friend WithEvents btnNota As System.Windows.Forms.Button
        Friend WithEvents btnLaporan As System.Windows.Forms.Button
        Friend WithEvents btnLogout As System.Windows.Forms.Button
        Friend WithEvents pnlKonten As System.Windows.Forms.Panel
        Friend WithEvents lblJudul As System.Windows.Forms.Label
        Friend WithEvents lblWelcome As System.Windows.Forms.Label
        Friend WithEvents btnRefresh As System.Windows.Forms.Button
    End Class
End Namespace
