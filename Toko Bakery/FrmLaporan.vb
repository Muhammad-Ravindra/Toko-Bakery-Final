Imports System
Imports System.Data
Imports System.Drawing
Imports System.Drawing.Printing
Imports System.IO
Imports System.Linq
Imports System.Text
Imports System.Windows.Forms
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Imports MySql.Data.MySqlClient

Namespace TokoRotiVB
    Partial Public Class FrmLaporan
        Private _currentReport As ReportDocument = Nothing
        Private _initializing As Boolean = True
        Private _printRowIndex As Integer = 0
        Private _printPageNumber As Integer = 1

        Public Sub New()
            InitializeComponent()
            UiHelpers.ConfigureGrid(dgvLaporan)
            dgvLaporan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells

            dtpAwal.Value = New Date(Date.Today.Year, Date.Today.Month, 1)
            dtpAkhir.Value = Date.Today
            cmbFilterStatus.SelectedIndex = 0
            cmbFilterBayar.SelectedIndex = 0
            _initializing = False

            AddHandler dtpAwal.ValueChanged, AddressOf Filter_Changed
            AddHandler dtpAkhir.ValueChanged, AddressOf Filter_Changed
            AddHandler cmbFilterStatus.SelectedIndexChanged, AddressOf Filter_Changed
            AddHandler cmbFilterBayar.SelectedIndexChanged, AddressOf Filter_Changed
            AddHandler btnKembaliTabel.Click, Sub(sender, e) TampilkanModeTabel()
            AddHandler btnCetak.Click, Sub(sender, e) CetakLaporan()
            AddHandler btnExport.Click, Sub(sender, e) ExportLaporan()
        End Sub

        Private Sub FrmLaporan_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            If Not AppSession.IsOwner Then
                MessageBox.Show("Menu Laporan Penjualan hanya dapat diakses oleh Owner.", "Akses Ditolak", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Close()
                Return
            End If
            TampilkanModeTabel()
            MuatDaftarTabel()
        End Sub

        Private Sub FrmLaporan_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
            If _currentReport IsNot Nothing Then
                _currentReport.Close()
                _currentReport.Dispose()
                _currentReport = Nothing
            End If
        End Sub

        Private Sub Filter_Changed(sender As Object, e As EventArgs)
            If _initializing Then Return
            If dtpAkhir.Value.Date < dtpAwal.Value.Date Then Return
            MuatDaftarTabel()
            If CrystalReportViewer1.Visible Then
                MuatCrystalReport()
            End If
        End Sub

        Private Sub TampilkanModeTabel()
            CrystalReportViewer1.Visible = False
            dgvLaporan.Visible = True
            btnKembaliTabel.Visible = False
            btnTampilkan.Text = "Tampilkan Crystal Report"
        End Sub

        Private Sub TampilkanModeReport()
            dgvLaporan.Visible = False
            CrystalReportViewer1.Visible = True
            btnKembaliTabel.Visible = True
            btnTampilkan.Text = "Perbarui Crystal Report"
        End Sub

        Private Function BangunFilterSql(parameters As List(Of MySqlParameter)) As String
            Dim kondisi As New List(Of String)()
            kondisi.Add("p.tgl_pesan >= @awal AND p.tgl_pesan < @akhir")
            parameters.Add(New MySqlParameter("@awal", dtpAwal.Value.Date))
            parameters.Add(New MySqlParameter("@akhir", dtpAkhir.Value.Date.AddDays(1)))

            Dim statusPesanan As String = Convert.ToString(cmbFilterStatus.SelectedItem)
            If Not String.IsNullOrEmpty(statusPesanan) AndAlso statusPesanan <> "Semua Status" Then
                kondisi.Add("p.status_pesanan = @status_pesanan")
                parameters.Add(New MySqlParameter("@status_pesanan", statusPesanan))
            End If

            Dim statusBayar As String = Convert.ToString(cmbFilterBayar.SelectedItem)
            If Not String.IsNullOrEmpty(statusBayar) AndAlso statusBayar <> "Semua Bayar" Then
                kondisi.Add("p.status_bayar = @status_bayar")
                parameters.Add(New MySqlParameter("@status_bayar", statusBayar))
            End If

            Return " WHERE " & String.Join(" AND ", kondisi)
        End Function

        Private Sub AturKolomTabel()
            Dim judul As New Dictionary(Of String, String) From {
                {"no_nota", "No. Nota"},
                {"tgl_pesan", "Tgl. Pesan"},
                {"tgl_kirim", "Tgl. Kirim"},
                {"nama_pelanggan", "Pelanggan"},
                {"daftar_produk", "Daftar Produk"},
                {"total_qty", "Total Qty"},
                {"total", "Total Pesanan (Rp)"},
                {"sudah_dibayar", "Sudah Dibayar (Rp)"},
                {"sisa", "Sisa Tagihan (Rp)"},
                {"status_bayar", "Status Bayar"},
                {"status_pesanan", "Status Pesanan"}
            }
            For Each col As DataGridViewColumn In dgvLaporan.Columns
                Dim teks As String = Nothing
                If judul.TryGetValue(col.DataPropertyName, teks) Then col.HeaderText = teks
                Select Case col.DataPropertyName.ToLowerInvariant()
                    Case "total", "sudah_dibayar", "sisa"
                        UiHelpers.FormatMoneyColumn(col)
                    Case "tgl_pesan", "tgl_kirim"
                        UiHelpers.FormatDateColumn(col)
                    Case "no_nota", "total_qty"
                        col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
                End Select
            Next
        End Sub

        Private Sub MuatDaftarTabel()
            Try
                Dim parameters As New List(Of MySqlParameter)()
                Dim whereSql As String = BangunFilterSql(parameters)
                Dim sql As String =
                    "SELECT p.id_pesanan AS no_nota, p.tgl_pesan, p.tgl_kirim, pl.nama AS nama_pelanggan, " &
                    "       GROUP_CONCAT(CONCAT(pr.nama_produk, ' (', d.qty, 'x)') ORDER BY d.id_detail SEPARATOR ', ') AS daftar_produk, " &
                    "       SUM(d.qty) AS total_qty, " &
                    "       p.total, GREATEST(p.total - p.sisa, 0) AS sudah_dibayar, p.sisa, " &
                    "       p.status_bayar, p.status_pesanan " &
                    "FROM pesanan p " &
                    "INNER JOIN pelanggan pl ON pl.id_pelanggan = p.id_pelanggan " &
                    "INNER JOIN detail_pesanan d ON d.id_pesanan = p.id_pesanan " &
                    "INNER JOIN produk pr ON pr.id_produk = d.id_produk " &
                    whereSql &
                    " GROUP BY p.id_pesanan, p.tgl_pesan, p.tgl_kirim, pl.nama, p.total, p.sisa, p.status_bayar, p.status_pesanan " &
                    "ORDER BY p.tgl_pesan DESC, p.id_pesanan DESC"

                Dim dt As DataTable = Database.Query(sql, parameters.ToArray())
                dgvLaporan.DataSource = dt
                AturKolomTabel()
                dgvLaporan.ClearSelection()

                Dim totalNominal As Decimal = 0D
                Dim totalDibayar As Decimal = 0D
                Dim totalSisa As Decimal = 0D
                For Each row As DataRow In dt.Rows
                    totalNominal += Convert.ToDecimal(row("total"))
                    totalDibayar += Convert.ToDecimal(row("sudah_dibayar"))
                    totalSisa += Convert.ToDecimal(row("sisa"))
                Next
                lblInfoRingkas.Text = String.Format(
                    "Menampilkan {0} pesanan  |  Total: {1}  |  Dibayar: {2}  |  Sisa: {3}",
                    dt.Rows.Count,
                    UiHelpers.FormatRupiahPrefix(totalNominal),
                    UiHelpers.FormatRupiahPrefix(totalDibayar),
                    UiHelpers.FormatRupiahPrefix(totalSisa))
            Catch ex As Exception
                UiHelpers.ShowError(ex, "Gagal memuat daftar laporan pesanan")
            End Try
        End Sub

        Private Sub btnTampilkan_Click(sender As Object, e As EventArgs) Handles btnTampilkan.Click
            If dtpAkhir.Value.Date < dtpAwal.Value.Date Then
                MessageBox.Show("Tanggal akhir tidak boleh lebih awal dari tanggal awal.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
            MuatDaftarTabel()
            MuatCrystalReport()
        End Sub

        Private Shared Function CariFileReport() As String
            For Each namaFile As String In New String() {"rptPenjualan.rpt", "CrystalReport1.rpt"}
                Dim pathBin As String = Path.Combine(Application.StartupPath, namaFile)
                If File.Exists(pathBin) Then Return pathBin

                Dim pathProject As String = Path.GetFullPath(Path.Combine(Application.StartupPath, "..\..\..\" & namaFile))
                If File.Exists(pathProject) Then Return pathProject
            Next
            Return String.Empty
        End Function

        Private Sub MuatCrystalReport()
            Try
                Dim rptPath As String = CariFileReport()
                If String.IsNullOrEmpty(rptPath) Then
                    MessageBox.Show(
                        "File desain Crystal Report ('CrystalReport1.rpt' atau 'rptPenjualan.rpt') belum ditemukan.",
                        "File Report Belum Ada", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Return
                End If

                Dim parameters As New List(Of MySqlParameter)()
                Dim whereSql As String = BangunFilterSql(parameters)
                Dim sql As String =
                    "SELECT p.tgl_pesan AS TGL_TRANSAKSI, " &
                    "       p.id_pesanan AS NO_TRANSAKSI, " &
                    "       pl.nama AS NAMA_PELANGGAN, " &
                    "       pr.nama_produk AS NAMA_PRODUK, " &
                    "       d.qty AS QTY, " &
                    "       d.harga_satuan AS HARGA_SATUAN, " &
                    "       d.subtotal AS SUBTOTAL, " &
                    "       p.status_bayar AS STATUS_BAYAR, " &
                    "       p.status_pesanan AS STATUS_PESANAN, " &
                    "       p.tgl_pesan, p.id_pesanan, pl.nama AS nama_pelanggan, " &
                    "       pr.nama_produk, d.qty, d.harga_satuan, d.subtotal " &
                    "FROM pesanan p " &
                    "JOIN pelanggan pl ON pl.id_pelanggan = p.id_pelanggan " &
                    "JOIN detail_pesanan d ON p.id_pesanan = d.id_pesanan " &
                    "JOIN produk pr ON d.id_produk = pr.id_produk " &
                    whereSql &
                    " ORDER BY p.tgl_pesan, p.id_pesanan"

                ' Nama DataTable HARUS sama persis dengan nama DataTable di dsPenjualan.xsd / dsTokoBakery.xsd ("Penjualan")
                Dim dt As New DataTable("Penjualan")
                Using conn As MySqlConnection = Database.CreateConnection()
                    Using cmd As New MySqlCommand(sql, conn)
                        cmd.Parameters.AddRange(parameters.ToArray())
                        Using da As New MySqlDataAdapter(cmd)
                            da.Fill(dt)
                        End Using
                    End Using
                End Using

                If dt.Rows.Count = 0 Then
                    MessageBox.Show("Tidak ada transaksi sesuai filter tanggal dan status tersebut.",
                                    "Laporan Kosong", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    CrystalReportViewer1.ReportSource = Nothing
                    TampilkanModeTabel()
                    Return
                End If

                If _currentReport IsNot Nothing Then
                    _currentReport.Close()
                    _currentReport.Dispose()
                End If

                Dim paramsRingkasan As New List(Of MySqlParameter)()
                Dim whereRingkasan As String = BangunFilterSql(paramsRingkasan)
                Dim totalDibayar As Decimal = 0D
                Dim totalSisa As Decimal = 0D
                Dim sqlRingkasan As String =
                    "SELECT COALESCE(SUM(GREATEST(p.total - p.sisa, 0)), 0) AS total_dibayar, " &
                    "       COALESCE(SUM(p.sisa), 0) AS total_sisa " &
                    "FROM pesanan p " &
                    whereRingkasan
                Dim dtRingkasan As DataTable = Database.Query(sqlRingkasan, paramsRingkasan.ToArray())
                If dtRingkasan.Rows.Count > 0 Then
                    totalDibayar = Convert.ToDecimal(dtRingkasan.Rows(0)("total_dibayar"))
                    totalSisa = Convert.ToDecimal(dtRingkasan.Rows(0)("total_sisa"))
                End If

                Dim statusBayar As String = Convert.ToString(cmbFilterBayar.SelectedItem)
                Dim statusPesanan As String = Convert.ToString(cmbFilterStatus.SelectedItem)
                Dim infoFilter As String = "Status Bayar: " & statusBayar & " | Status Pesanan: " & statusPesanan
                Dim labelTotal As String
                Select Case statusBayar
                    Case "LUNAS"
                        labelTotal = "TOTAL PENDAPATAN (LUNAS) (Rp)"
                    Case "DP"
                        labelTotal = "TOTAL NILAI PESANAN (DP) (Rp)"
                    Case "BELUM"
                        labelTotal = "TOTAL TAGIHAN (BELUM BAYAR) (Rp)"
                    Case Else
                        labelTotal = "TOTAL NILAI PESANAN (Rp)"
                End Select

                _currentReport = New ReportDocument()
                _currentReport.Load(rptPath)
                _currentReport.SetDataSource(dt)
                ' SetParameterValue dipanggil SETELAH SetDataSource jika parameter tersedia di .rpt
                For Each p As CrystalDecisions.Shared.ParameterField In _currentReport.ParameterFields
                    Select Case p.Name.ToLowerInvariant()
                        Case "tglawal"
                            _currentReport.SetParameterValue(p.Name, dtpAwal.Value.Date)
                        Case "tglakhir"
                            _currentReport.SetParameterValue(p.Name, dtpAkhir.Value.Date)
                        Case "infofilter"
                            _currentReport.SetParameterValue(p.Name, infoFilter)
                        Case "labeltotal"
                            _currentReport.SetParameterValue(p.Name, labelTotal)
                        Case "totaldibayar"
                            _currentReport.SetParameterValue(p.Name, UiHelpers.FormatRupiahPrefix(totalDibayar))
                        Case "totalsisa"
                            _currentReport.SetParameterValue(p.Name, UiHelpers.FormatRupiahPrefix(totalSisa))
                    End Select
                Next
                CrystalReportViewer1.ReportSource = _currentReport
                TampilkanModeReport()
            Catch ex As Exception
                UiHelpers.ShowError(ex, "Gagal memuat laporan Crystal Report")
            End Try
        End Sub

        Private Sub CetakLaporan()
            Try
                If CrystalReportViewer1.Visible AndAlso _currentReport IsNot Nothing Then
                    CrystalReportViewer1.PrintReport()
                    Return
                End If

                If dgvLaporan.Rows.Count = 0 Then
                    MessageBox.Show("Tidak ada data laporan untuk dicetak.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Return
                End If

                _printRowIndex = 0
                _printPageNumber = 1
                Using doc As New PrintDocument()
                    doc.DocumentName = "Laporan Penjualan Toko Bakery"
                    doc.DefaultPageSettings.Landscape = True
                    doc.DefaultPageSettings.Margins = New Margins(40, 40, 40, 45)
                    AddHandler doc.PrintPage, AddressOf PrintTabelLaporan_PrintPage
                    Using preview As New PrintPreviewDialog()
                        preview.Document = doc
                        preview.WindowState = FormWindowState.Maximized
                        preview.PrintPreviewControl.Zoom = 1.0
                        preview.ShowDialog(Me)
                    End Using
                End Using
            Catch ex As Exception
                UiHelpers.ShowError(ex, "Gagal mencetak laporan")
            End Try
        End Sub

        Private Sub PrintTabelLaporan_PrintPage(sender As Object, e As PrintPageEventArgs)
            Dim g As Graphics = e.Graphics
            g.TextRenderingHint = Drawing.Text.TextRenderingHint.ClearTypeGridFit
            Dim leftMargin As Single = e.MarginBounds.Left
            Dim rightMargin As Single = e.MarginBounds.Right
            Dim totalWidth As Single = e.MarginBounds.Width
            Dim y As Single = e.MarginBounds.Top
            Dim footerLimit As Single = e.MarginBounds.Bottom - 24

            Using fontJudul As New Font("Segoe UI", 14.0F, FontStyle.Bold),
                  fontSub As New Font("Segoe UI", 10.0F, FontStyle.Bold),
                  fontMeta As New Font("Segoe UI", 8.5F, FontStyle.Regular),
                  fontHeader As New Font("Segoe UI", 8.5F, FontStyle.Bold),
                  fontNormal As New Font("Segoe UI", 8.5F, FontStyle.Regular),
                  fontBold As New Font("Segoe UI", 8.5F, FontStyle.Bold),
                  brushNavy As New SolidBrush(Color.FromArgb(31, 47, 70)),
                  brushHeaderBg As New SolidBrush(Color.FromArgb(43, 94, 142)),
                  brushZebra As New SolidBrush(Color.FromArgb(245, 248, 252)),
                  brushFilterBg As New SolidBrush(Color.FromArgb(236, 242, 248)),
                  penBorder As New Pen(Color.FromArgb(210, 218, 228), 1.0F),
                  penNavy As New Pen(Color.FromArgb(43, 94, 142), 1.5F),
                  sfRight As New StringFormat() With {.Alignment = StringAlignment.Far, .LineAlignment = StringAlignment.Center},
                  sfLeft As New StringFormat() With {.Alignment = StringAlignment.Near, .LineAlignment = StringAlignment.Center},
                  sfWrapLeft As New StringFormat() With {.Alignment = StringAlignment.Near, .LineAlignment = StringAlignment.Near}

                ' Header Halaman
                g.DrawString("TOKO BAKERY", fontJudul, brushNavy, leftMargin, y)
                g.DrawString("Dicetak: " & Date.Now.ToString("dd/MM/yyyy HH:mm"), fontMeta, Brushes.DimGray, rightMargin, y + 3, New StringFormat() With {.Alignment = StringAlignment.Far})
                y += 23
                g.DrawString("LAPORAN PENJUALAN", fontSub, brushNavy, leftMargin, y)
                y += 20

                Dim infoFilter As String = String.Format(
                    "Periode: {0:dd/MM/yyyy} s.d. {1:dd/MM/yyyy}   |   Status Bayar: {2}   |   Status Pesanan: {3}",
                    dtpAwal.Value.Date, dtpAkhir.Value.Date,
                    Convert.ToString(cmbFilterBayar.SelectedItem),
                    Convert.ToString(cmbFilterStatus.SelectedItem))
                Dim filterRect As New RectangleF(leftMargin, y, totalWidth, 22)
                g.FillRectangle(brushFilterBg, filterRect)
                g.DrawRectangle(penBorder, leftMargin, y, totalWidth, 22)
                g.DrawString("  " & infoFilter, fontMeta, brushNavy, filterRect, sfLeft)
                y += 30

                ' Proporsi lebar kolom agar selalu pas dengan lebar kertas (A4/Letter Landscape)
                Dim colSpecs = New(Name As String, Header As String, Weight As Single, IsRight As Boolean)() {
                    ("no_nota", "No.", 0.042F, True),
                    ("tgl_pesan", "Tgl. Pesan", 0.082F, False),
                    ("tgl_kirim", "Tgl. Kirim", 0.082F, False),
                    ("nama_pelanggan", "Pelanggan", 0.132F, False),
                    ("daftar_produk", "Daftar Produk", 0.242F, False),
                    ("total_qty", "Qty", 0.045F, True),
                    ("total", "Total (Rp)", 0.092F, True),
                    ("sudah_dibayar", "Dibayar (Rp)", 0.092F, True),
                    ("sisa", "Sisa (Rp)", 0.085F, True),
                    ("status_bayar", "Bayar", 0.053F, False),
                    ("status_pesanan", "Status", 0.053F, False)
                }

                ' Header Tabel
                Dim headerHeight As Single = 26
                g.FillRectangle(brushHeaderBg, leftMargin, y, totalWidth, headerHeight)
                Dim x As Single = leftMargin
                For Each cs In colSpecs
                    Dim w As Single = totalWidth * cs.Weight
                    Dim rect As New RectangleF(x + 4, y, w - 8, headerHeight)
                    g.DrawString(cs.Header, fontHeader, Brushes.White, rect, If(cs.IsRight, sfRight, sfLeft))
                    x += w
                Next
                y += headerHeight

                ' Baris Data dengan tinggi dinamis
                While _printRowIndex < dgvLaporan.Rows.Count
                    Dim row As DataGridViewRow = dgvLaporan.Rows(_printRowIndex)
                    Dim maxTextH As Single = 18
                    For Each cs In colSpecs
                        Dim w As Single = (totalWidth * cs.Weight) - 8
                        Dim valObj = row.Cells(cs.Name).FormattedValue
                        Dim textVal As String = If(valObj Is Nothing, String.Empty, valObj.ToString())
                        Dim measured As SizeF = g.MeasureString(textVal, fontNormal, CInt(Math.Max(20, w)))
                        If measured.Height > maxTextH Then maxTextH = measured.Height
                    Next
                    Dim rowHeight As Single = Math.Max(22, maxTextH + 6)

                    If y + rowHeight > footerLimit Then
                        DrawPrintFooter(g, leftMargin, rightMargin, totalWidth, e.MarginBounds.Bottom - 16, _printPageNumber, fontMeta, penBorder)
                        _printPageNumber += 1
                        e.HasMorePages = True
                        Return
                    End If

                    If _printRowIndex Mod 2 = 1 Then
                        g.FillRectangle(brushZebra, leftMargin, y, totalWidth, rowHeight)
                    End If
                    g.DrawRectangle(penBorder, leftMargin, y, totalWidth, rowHeight)

                    x = leftMargin
                    For Each cs In colSpecs
                        Dim w As Single = totalWidth * cs.Weight
                        Dim valObj = row.Cells(cs.Name).FormattedValue
                        Dim textVal As String = If(valObj Is Nothing, String.Empty, valObj.ToString())
                        Dim cellRect As New RectangleF(x + 4, y + 3, w - 8, rowHeight - 6)
                        Dim textBrush As Brush = Brushes.Black
                        If cs.Name = "status_bayar" Then
                            If textVal = "LUNAS" Then
                                textBrush = Brushes.DarkGreen
                            ElseIf textVal = "DP" Then
                                textBrush = Brushes.DarkGoldenrod
                            ElseIf textVal = "BELUM" Then
                                textBrush = Brushes.Firebrick
                            End If
                        End If
                        If cs.IsRight Then
                            g.DrawString(textVal, fontNormal, textBrush, cellRect, New StringFormat() With {.Alignment = StringAlignment.Far, .LineAlignment = StringAlignment.Near})
                        Else
                            g.DrawString(textVal, fontNormal, textBrush, cellRect, sfWrapLeft)
                        End If
                        g.DrawLine(penBorder, x + w, y, x + w, y + rowHeight)
                        x += w
                    Next

                    y += rowHeight
                    _printRowIndex += 1
                End While

                ' Ringkasan Total + TTD pada halaman terakhir
                Dim summaryHeight As Single = 88
                If y + summaryHeight > footerLimit Then
                    DrawPrintFooter(g, leftMargin, rightMargin, totalWidth, e.MarginBounds.Bottom - 16, _printPageNumber, fontMeta, penBorder)
                    _printPageNumber += 1
                    e.HasMorePages = True
                    Return
                End If

                y += 12
                g.DrawLine(penNavy, leftMargin, y, rightMargin, y)
                y += 8

                Dim totalNominal As Decimal = 0D
                Dim totalDibayar As Decimal = 0D
                Dim totalSisa As Decimal = 0D
                For Each r As DataGridViewRow In dgvLaporan.Rows
                    totalNominal += Convert.ToDecimal(r.Cells("total").Value)
                    totalDibayar += Convert.ToDecimal(r.Cells("sudah_dibayar").Value)
                    totalSisa += Convert.ToDecimal(r.Cells("sisa").Value)
                Next

                Dim sumBoxWidth As Single = 390
                g.FillRectangle(brushFilterBg, leftMargin, y, sumBoxWidth, 72)
                g.DrawRectangle(penBorder, leftMargin, y, sumBoxWidth, 72)
                g.DrawString("Jumlah Pesanan: " & dgvLaporan.Rows.Count.ToString() & " nota", fontBold, brushNavy, leftMargin + 10, y + 6)
                g.DrawString("Total Nilai Pesanan: " & UiHelpers.FormatRupiahPrefix(totalNominal), fontBold, brushNavy, leftMargin + 10, y + 23)
                g.DrawString("Sudah Dibayar / DP Masuk: " & UiHelpers.FormatRupiahPrefix(totalDibayar), fontBold, Brushes.DarkGreen, leftMargin + 10, y + 40)
                g.DrawString("Sisa Tagihan: " & UiHelpers.FormatRupiahPrefix(totalSisa), fontBold, Brushes.Firebrick, leftMargin + 10, y + 56)

                ' Blok Tanda Tangan di kanan bawah halaman terakhir
                Dim ttdX As Single = rightMargin - 170
                g.DrawString("Mengetahui,", fontMeta, Brushes.Black, ttdX, y + 4)
                g.DrawString("Pemilik Toko Bakery", fontBold, brushNavy, ttdX, y + 18)
                g.DrawLine(Pens.Gray, ttdX, y + 64, rightMargin - 10, y + 64)

                DrawPrintFooter(g, leftMargin, rightMargin, totalWidth, e.MarginBounds.Bottom - 16, _printPageNumber, fontMeta, penBorder)
                e.HasMorePages = False
            End Using
        End Sub

        Private Shared Sub DrawPrintFooter(g As Graphics, leftMargin As Single, rightMargin As Single, totalWidth As Single, footerY As Single, pageNumber As Integer, fontMeta As Font, penBorder As Pen)
            g.DrawLine(penBorder, leftMargin, footerY - 4, rightMargin, footerY - 4)
            g.DrawString("Sistem Kasir Toko Roti - Laporan Penjualan", fontMeta, Brushes.DimGray, leftMargin, footerY)
            g.DrawString("Halaman " & pageNumber.ToString(), fontMeta, Brushes.DimGray, rightMargin, footerY, New StringFormat() With {.Alignment = StringAlignment.Far})
        End Sub

        Private Sub ExportLaporan()
            Try
                Dim isReportMode As Boolean = CrystalReportViewer1.Visible AndAlso _currentReport IsNot Nothing
                If Not isReportMode AndAlso dgvLaporan.Rows.Count = 0 Then
                    MessageBox.Show("Tidak ada data laporan untuk di-export.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Return
                End If

                Using sfd As New SaveFileDialog()
                    sfd.Title = "Export Laporan Penjualan"
                    sfd.Filter = "Excel Workbook (*.xlsx)|*.xlsx|PDF Document (*.pdf)|*.pdf|CSV File (*.csv)|*.csv"
                    sfd.FileName = "Laporan_Penjualan_" & Date.Now.ToString("yyyyMMdd_HHmm")
                    If sfd.ShowDialog(Me) <> DialogResult.OK Then Return

                    Dim ext As String = Path.GetExtension(sfd.FileName).ToLowerInvariant()
                    If ext = ".xlsx" Then
                        Dim subJudul As String = String.Format(
                            "Periode: {0:dd/MM/yyyy} s.d. {1:dd/MM/yyyy}  |  Status Bayar: {2}  |  Status Pesanan: {3}",
                            dtpAwal.Value.Date, dtpAkhir.Value.Date,
                            Convert.ToString(cmbFilterBayar.SelectedItem),
                            Convert.ToString(cmbFilterStatus.SelectedItem))
                        ExcelExporter.ExportLaporanXlsx(sfd.FileName, "TOKO BAKERY - LAPORAN PENJUALAN", subJudul, dgvLaporan)
                    ElseIf ext = ".pdf" Then
                        If isReportMode Then
                            _currentReport.ExportToDisk(ExportFormatType.PortableDocFormat, sfd.FileName)
                        Else
                            ExportTabelToPdf(sfd.FileName)
                        End If
                    Else
                        ExportGridToCsv(sfd.FileName)
                    End If

                    MessageBox.Show("Laporan berhasil di-export ke:" & Environment.NewLine & sfd.FileName,
                                    "Export Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End Using
            Catch ex As Exception
                UiHelpers.ShowError(ex, "Gagal export laporan")
            End Try
        End Sub

        Private Sub ExportTabelToPdf(filePath As String)
            Const pdfPrinter As String = "Microsoft Print to PDF"
            Dim hasPdfPrinter As Boolean = PrinterSettings.InstalledPrinters.Cast(Of String)().
                Any(Function(p) String.Equals(p, pdfPrinter, StringComparison.OrdinalIgnoreCase))

            If Not hasPdfPrinter Then
                Throw New InvalidOperationException("Printer 'Microsoft Print to PDF' tidak ditemukan di Windows. Gunakan mode Crystal Report untuk export PDF.")
            End If

            _printRowIndex = 0
            _printPageNumber = 1
            Using doc As New PrintDocument()
                doc.DocumentName = "Laporan Penjualan Toko Bakery"
                doc.DefaultPageSettings.Landscape = True
                doc.DefaultPageSettings.Margins = New Margins(40, 40, 40, 45)
                doc.PrinterSettings.PrinterName = pdfPrinter
                doc.PrinterSettings.PrintToFile = True
                doc.PrinterSettings.PrintFileName = filePath
                doc.PrintController = New StandardPrintController()
                AddHandler doc.PrintPage, AddressOf PrintTabelLaporan_PrintPage
                doc.Print()
            End Using
        End Sub

        Private Sub ExportGridToCsv(filePath As String)
            Dim sb As New StringBuilder()
            Dim visibleCols = dgvLaporan.Columns.Cast(Of DataGridViewColumn)().Where(Function(c) c.Visible).ToList()
            sb.AppendLine(String.Join(",", visibleCols.Select(Function(c) EscapeCsv(c.HeaderText))))

            For Each row As DataGridViewRow In dgvLaporan.Rows
                Dim cells = visibleCols.Select(Function(c)
                                                   Dim v = row.Cells(c.Index).FormattedValue
                                                   Return EscapeCsv(If(v Is Nothing, String.Empty, v.ToString()))
                                               End Function)
                sb.AppendLine(String.Join(",", cells))
            Next

            File.WriteAllText(filePath, sb.ToString(), New UTF8Encoding(True))
        End Sub

        Private Shared Function EscapeCsv(teks As String) As String
            If teks.Contains(","c) OrElse teks.Contains(""""c) OrElse teks.Contains(vbCr) OrElse teks.Contains(vbLf) Then
                Return """" & teks.Replace("""", """""") & """"
            End If
            Return teks
        End Function


    End Class
End Namespace
