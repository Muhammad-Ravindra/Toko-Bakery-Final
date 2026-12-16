Imports System
Imports System.Data
Imports System.Drawing
Imports System.Windows.Forms
Imports System.Windows.Forms.DataVisualization.Charting

Namespace TokoRotiVB
    Partial Public Class FrmDashboard
        Private pnlIsi As Panel
        Private kartuPesanan, kartuPemasukan, kartuPiutang, kartuKirim As Panel
        Private chartPenjualan, chartProduk As Chart
        Private lblProdukKosong As Label

        Public Sub New()
            InitializeComponent()
            lblWelcome.Text = "Pengguna: " & AppSession.Username & If(AppSession.IsOwner, "  |  Owner", "  |  Kasir / Produksi")
            AddHandler btnPelanggan.Click, Sub(sender, e) OpenChild(New FrmPelanggan())
            AddHandler btnProduk.Click, Sub(sender, e) OpenChild(New FrmProduk())
            AddHandler btnPesanan.Click, Sub(sender, e) OpenChild(New FrmPesanan())
            AddHandler btnPembayaran.Click, Sub(sender, e) OpenChild(New FrmPembayaran())
            AddHandler btnNota.Click, Sub(sender, e) OpenChild(New FrmNota())
            AddHandler btnLaporan.Click, Sub(sender, e) OpenChild(New FrmLaporan())
            AddHandler btnRefresh.Click, Sub(sender, e) MuatData()
            AddHandler btnLogout.Click, Sub(sender, e) Close()
            TerapkanHakAkses()
        End Sub

        Private Sub TerapkanHakAkses()
            Dim isOwner As Boolean = AppSession.IsOwner
            ' Owner: akses penuh Data Master, Nota, dan Laporan Penjualan; transaksi kasir (Pemesanan & Pembayaran) khusus Kasir.
            ' Kasir: akses Pemesanan, Pembayaran, Nota, dan tambah Data Pelanggan/Produk; Laporan Penjualan khusus Owner.
            AturTombolMenu(btnPesanan, Not isOwner, "(Khusus Kasir)")
            AturTombolMenu(btnPembayaran, Not isOwner, "(Khusus Kasir)")
            AturTombolMenu(btnLaporan, isOwner, "(Khusus Owner)")
        End Sub

        Private Shared Sub AturTombolMenu(btn As Button, bolehAkses As Boolean, labelKhusus As String)
            btn.Enabled = bolehAkses
            If bolehAkses Then
                btn.BackColor = Color.FromArgb(49, 66, 89)
                btn.ForeColor = Color.White
            Else
                btn.BackColor = Color.FromArgb(37, 50, 68)
                btn.ForeColor = Color.FromArgb(130, 145, 165)
                btn.Text = btn.Text & Environment.NewLine & labelKhusus
            End If
        End Sub

        Private Sub FrmDashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            BuatDashboard()
            MuatData()
        End Sub

        Private Sub OpenChild(child As Form)
            Using child
                child.ShowDialog(Me)
            End Using
            MuatData() ' refresh setelah form anak ditutup
        End Sub

        ' ---------- MEMBUAT TAMPILAN ----------
        Private Sub BuatDashboard()
            pnlIsi = New Panel With {
                .Location = New Point(28, 118),
                .Size = New Size(pnlKonten.ClientSize.Width - 56, pnlKonten.ClientSize.Height - 142),
                .Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right Or AnchorStyles.Bottom
            }
            pnlKonten.Controls.Add(pnlIsi)

            Dim tlp As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 4, .RowCount = 2}
            For i = 1 To 4
                tlp.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25))
            Next
            tlp.RowStyles.Add(New RowStyle(SizeType.Absolute, 115))
            tlp.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
            pnlIsi.Controls.Add(tlp)

            kartuPesanan = BuatKartu("Pesanan Hari Ini", Color.FromArgb(52, 152, 219))
            kartuPemasukan = BuatKartu("Pemasukan Hari Ini", Color.FromArgb(39, 174, 96))
            kartuPiutang = BuatKartu("Sisa Tagihan", Color.FromArgb(231, 76, 60))
            kartuKirim = BuatKartu("Pengiriman Hari Ini", Color.FromArgb(243, 156, 18))
            tlp.Controls.Add(kartuPesanan, 0, 0)
            tlp.Controls.Add(kartuPemasukan, 1, 0)
            tlp.Controls.Add(kartuPiutang, 2, 0)
            tlp.Controls.Add(kartuKirim, 3, 0)

            chartPenjualan = BuatChart("Penjualan 7 Hari Terakhir (Rp)", SeriesChartType.Column)
            chartProduk = BuatChart("5 Produk Terlaris (30 Hari)", SeriesChartType.Bar)

            Dim pnlChartProduk As New Panel With {.Dock = DockStyle.Fill, .BackColor = Color.White, .Margin = New Padding(5)}
            chartProduk.Margin = New Padding(0)
            lblProdukKosong = New Label With {
                .Text = "Belum ada data penjualan produk dalam 30 hari terakhir.",
                .ForeColor = Color.FromArgb(120, 130, 140),
                .BackColor = Color.White,
                .Font = New Font("Segoe UI", 9.5F, FontStyle.Italic),
                .TextAlign = ContentAlignment.MiddleCenter,
                .Location = New Point(8, 42),
                .Size = New Size(pnlChartProduk.ClientSize.Width - 16, pnlChartProduk.ClientSize.Height - 50),
                .Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right,
                .Visible = False
            }
            pnlChartProduk.Controls.Add(chartProduk)
            pnlChartProduk.Controls.Add(lblProdukKosong)
            lblProdukKosong.BringToFront()

            tlp.Controls.Add(chartPenjualan, 0, 1)
            tlp.SetColumnSpan(chartPenjualan, 2)
            tlp.Controls.Add(pnlChartProduk, 2, 1)
            tlp.SetColumnSpan(pnlChartProduk, 2)
        End Sub

        Private Function BuatKartu(judul As String, warna As Color) As Panel
            Dim p As New Panel With {.Dock = DockStyle.Fill, .BackColor = warna, .Margin = New Padding(5)}
            Dim lblJ As New Label With {
                .Text = judul, .ForeColor = Color.White, .Font = New Font("Segoe UI", 10),
                .Dock = DockStyle.Top, .Height = 35, .Padding = New Padding(12, 10, 0, 0)
            }
            Dim lblV As New Label With {
                .Name = "val", .Text = "0", .ForeColor = Color.White,
                .Font = New Font("Segoe UI", 16, FontStyle.Bold),
                .Dock = DockStyle.Fill, .TextAlign = ContentAlignment.MiddleLeft, .Padding = New Padding(12, 0, 8, 0)
            }
            p.Controls.Add(lblV)
            p.Controls.Add(lblJ)
            Return p
        End Function

        Private Function BuatChart(judul As String, tipe As SeriesChartType) As Chart
            Dim ch As New Chart With {.Dock = DockStyle.Fill, .BackColor = Color.White, .Margin = New Padding(5)}
            Dim area As New ChartArea("area")
            area.AxisX.MajorGrid.Enabled = False
            area.AxisX.Interval = 1
            area.AxisY.MajorGrid.LineColor = Color.Gainsboro
            area.AxisY.Minimum = 0
            ch.ChartAreas.Add(area)
            ch.Titles.Add(New Title(judul, Docking.Top, New Font("Segoe UI", 11, FontStyle.Bold), Color.FromArgb(30, 45, 70)))
            Dim s As New Series("data") With {.ChartType = tipe, .Color = Color.FromArgb(30, 45, 70), .IsValueShownAsLabel = True}
            ch.Series.Add(s)
            Return ch
        End Function

        ' ---------- MENGISI DATA ----------
        Private Sub MuatData()
            Try
                Dim jmlPesanan As Integer = Convert.ToInt32(Database.Scalar("SELECT COUNT(*) FROM pesanan WHERE tgl_pesan = CURDATE() AND status_pesanan <> 'BATAL'"))
                Dim pemasukanHariIni As Decimal = Convert.ToDecimal(Database.Scalar("SELECT IFNULL(SUM(jumlah),0) FROM pembayaran WHERE tgl_bayar = CURDATE()"))
                Dim sisaTagihan As Decimal = Convert.ToDecimal(Database.Scalar("SELECT IFNULL(SUM(sisa),0) FROM pesanan WHERE sisa > 0 AND status_pesanan <> 'BATAL'"))
                Dim jmlKirim As Integer = Convert.ToInt32(Database.Scalar("SELECT COUNT(*) FROM pesanan WHERE tgl_kirim = CURDATE() AND status_pesanan <> 'BATAL'"))

                SetNilai(kartuPesanan, jmlPesanan.ToString() & " pesanan")
                SetNilai(kartuPemasukan, UiHelpers.FormatRupiahPrefix(pemasukanHariIni))
                SetNilai(kartuPiutang, UiHelpers.FormatRupiahPrefix(sisaTagihan))
                SetNilai(kartuKirim, jmlKirim.ToString() & " pesanan")

                ' Grafik penjualan 7 hari (hari tanpa penjualan tetap tampil = 0)
                Dim dt As DataTable = Database.Query(
                    "SELECT tgl_pesan AS tgl, SUM(total) AS jml FROM pesanan " &
                    "WHERE tgl_pesan >= CURDATE() - INTERVAL 6 DAY AND status_pesanan <> 'BATAL' " &
                    "GROUP BY tgl_pesan")
                Dim sPenjualan = chartPenjualan.Series(0)
                sPenjualan.Points.Clear()
                Dim maxPenjualan As Decimal = 0D
                For i As Integer = 6 To 0 Step -1
                    Dim tgl As Date = Date.Today.AddDays(-i)
                    Dim total As Decimal = 0D
                    For Each r As DataRow In dt.Rows
                        If CDate(r("tgl")).Date = tgl Then total = CDec(r("jml"))
                    Next
                    If total > maxPenjualan Then maxPenjualan = total
                    sPenjualan.Points.AddXY(tgl.ToString("dd/MM"), total)
                Next
                sPenjualan.LabelFormat = "#,##0"
                chartPenjualan.ChartAreas(0).AxisY.LabelStyle.Format = "#,##0"
                chartPenjualan.ChartAreas(0).AxisY.Maximum = If(maxPenjualan <= 0D, 100000.0, Double.NaN)

                ' Grafik produk terlaris
                Dim dtProduk As DataTable = Database.Query(
                    "SELECT p.nama_produk, SUM(d.qty) AS terjual FROM detail_pesanan d " &
                    "JOIN produk p ON p.id_produk = d.id_produk " &
                    "JOIN pesanan o ON o.id_pesanan = d.id_pesanan " &
                    "WHERE o.tgl_pesan >= CURDATE() - INTERVAL 30 DAY AND o.status_pesanan <> 'BATAL' " &
                    "GROUP BY p.id_produk, p.nama_produk ORDER BY terjual DESC LIMIT 5")
                Dim sProduk = chartProduk.Series(0)
                sProduk.Points.Clear()
                For Each r As DataRow In dtProduk.Rows
                    sProduk.Points.AddXY(r("nama_produk").ToString(), CDbl(r("terjual")))
                Next
                chartProduk.ChartAreas(0).AxisX.IsReversed = True ' terlaris di atas
                lblProdukKosong.Visible = (dtProduk.Rows.Count = 0)
                If lblProdukKosong.Visible Then lblProdukKosong.BringToFront()
            Catch ex As Exception
                UiHelpers.ShowError(ex, "Gagal memuat data dashboard")
            End Try
        End Sub

        Private Sub SetNilai(kartu As Panel, teks As String)
            kartu.Controls("val").Text = teks
        End Sub
    End Class
End Namespace