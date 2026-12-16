Imports System
Imports System.Data
Imports System.Drawing
Imports System.Drawing.Printing
Imports System.IO
Imports System.Text
Imports System.Windows.Forms
Imports MySql.Data.MySqlClient

Namespace TokoRotiVB
    Partial Public Class FrmNota
        Private Const QueryNota As String =
            "SELECT ps.id_pesanan AS no_nota, ps.tgl_pesan, ps.tgl_kirim, pl.nama AS nama_pelanggan, " &
            "pl.tipe AS tipe_pelanggan, " &
            "GROUP_CONCAT(CONCAT(pr.nama_produk, ' (', dp.qty, 'x)') ORDER BY dp.id_detail SEPARATOR ', ') AS daftar_produk, " &
            "SUM(dp.qty) AS total_qty, " &
            "ps.total, GREATEST(ps.total - ps.sisa, 0) AS sudah_dibayar, ps.sisa, " &
            "ps.status_bayar, ps.status_pesanan, ps.catatan AS catatan_pesanan " &
            "FROM pesanan ps " &
            "INNER JOIN pelanggan pl ON ps.id_pelanggan = pl.id_pelanggan " &
            "INNER JOIN detail_pesanan dp ON ps.id_pesanan = dp.id_pesanan " &
            "INNER JOIN produk pr ON dp.id_produk = pr.id_produk"

        Private Const GroupByNota As String =
            " GROUP BY ps.id_pesanan, ps.tgl_pesan, ps.tgl_kirim, pl.nama, pl.tipe, " &
            "ps.total, ps.sisa, ps.status_bayar, ps.status_pesanan, ps.catatan"

        Private _selectedOrderId As Integer? = Nothing
        Private _printData As DataTable = Nothing

        Public Sub New()
            InitializeComponent()
            UiHelpers.ConfigureGrid(dgvNota)
            dgvNota.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells
            cmbFilterStatus.SelectedIndex = 0

            AddHandler btnCari.Click, Sub(sender, e) CariNota()
            AddHandler btnTampilkanSemua.Click, Sub(sender, e) ResetFilterDanMuat()
            AddHandler cmbFilterStatus.SelectedIndexChanged, Sub(sender, e) CariNota()
            AddHandler dgvNota.SelectionChanged, Sub(sender, e) PerbaruiPilihanNota()
            AddHandler btnSimpanStatus.Click, Sub(sender, e) SimpanStatusPesanan()
            AddHandler btnCetakKecil.Click, Sub(sender, e) CetakNota(True)
            AddHandler btnCetak.Click, Sub(sender, e) CetakNota(False)
            AddHandler btnExport.Click, Sub(sender, e) ExportCsv()
            AddHandler Me.Load, Sub(sender, e) MuatSemua()
            AddHandler txtNoNota.KeyDown, AddressOf txtNoNota_KeyDown
        End Sub

        Private Sub txtNoNota_KeyDown(sender As Object, e As KeyEventArgs)
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                CariNota()
            End If
        End Sub

        Private Sub AturKolomGrid()
            Dim judul As New Dictionary(Of String, String) From {
                {"no_nota", "No. Nota"},
                {"tgl_pesan", "Tgl. Pesan"},
                {"tgl_kirim", "Tgl. Kirim"},
                {"nama_pelanggan", "Pelanggan"},
                {"tipe_pelanggan", "Tipe"},
                {"daftar_produk", "Daftar Produk"},
                {"total_qty", "Total Qty"},
                {"total", "Total Pesanan (Rp)"},
                {"sudah_dibayar", "Sudah Dibayar (Rp)"},
                {"sisa", "Sisa Tagihan (Rp)"},
                {"status_bayar", "Status Bayar"},
                {"status_pesanan", "Status Pesanan"},
                {"catatan_pesanan", "Catatan Pesanan"}
            }

            For Each col As DataGridViewColumn In dgvNota.Columns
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

        Private Sub ResetFilterDanMuat()
            txtNoNota.Clear()
            cmbFilterStatus.SelectedIndex = 0
            MuatSemua()
        End Sub

        Private Sub MuatSemua()
            Try
                dgvNota.DataSource = Database.Query(QueryNota & GroupByNota & " ORDER BY ps.id_pesanan DESC")
                AturKolomGrid()
                dgvNota.ClearSelection()
                PerbaruiPilihanNota()
            Catch ex As Exception
                UiHelpers.ShowError(ex, "Gagal memuat nota transaksi")
            End Try
        End Sub

        Private Sub CariNota()
            Dim kata As String = txtNoNota.Text.Trim()
            Dim filterStatus As String = Convert.ToString(cmbFilterStatus.SelectedItem)
            Dim kondisi As New List(Of String)()
            Dim parameters As New List(Of MySqlParameter)()

            If kata.Length > 0 Then
                Dim id As Integer
                If Integer.TryParse(kata, id) AndAlso id > 0 Then
                    kondisi.Add("(ps.id_pesanan = @id OR pl.nama LIKE @q)")
                    parameters.Add(New MySqlParameter("@id", id))
                    parameters.Add(New MySqlParameter("@q", "%" & kata & "%"))
                Else
                    kondisi.Add("pl.nama LIKE @q")
                    parameters.Add(New MySqlParameter("@q", "%" & kata & "%"))
                End If
            End If

            If Not String.IsNullOrEmpty(filterStatus) AndAlso filterStatus <> "Semua Status" Then
                kondisi.Add("ps.status_pesanan = @status")
                parameters.Add(New MySqlParameter("@status", filterStatus))
            End If

            Dim whereSql As String = If(kondisi.Count > 0, " WHERE " & String.Join(" AND ", kondisi), String.Empty)

            Try
                dgvNota.DataSource = Database.Query(QueryNota & whereSql & GroupByNota & " ORDER BY ps.id_pesanan DESC", parameters.ToArray())
                AturKolomGrid()
                dgvNota.ClearSelection()
                PerbaruiPilihanNota()
            Catch ex As Exception
                UiHelpers.ShowError(ex, "Gagal mencari nota")
            End Try
        End Sub

        Private Sub PerbaruiPilihanNota()
            If dgvNota.SelectedRows.Count = 0 OrElse dgvNota.CurrentRow Is Nothing Then
                _selectedOrderId = Nothing
                lblNotaTerpilih.Text = "Belum ada nota dipilih"
                cmbUbahStatus.SelectedIndex = -1
                cmbUbahStatus.Enabled = False
                btnSimpanStatus.Enabled = False
                Return
            End If

            Dim row As DataGridViewRow = dgvNota.CurrentRow
            Dim id As Integer
            If Not Integer.TryParse(Convert.ToString(row.Cells("no_nota").Value), id) Then
                _selectedOrderId = Nothing
                cmbUbahStatus.Enabled = False
                btnSimpanStatus.Enabled = False
                Return
            End If

            _selectedOrderId = id
            Dim namaPelanggan As String = Convert.ToString(row.Cells("nama_pelanggan").Value)
            Dim statusSekarang As String = Convert.ToString(row.Cells("status_pesanan").Value)

            lblNotaTerpilih.Text = "Nota #" & id.ToString() & " - " & namaPelanggan
            cmbUbahStatus.SelectedItem = statusSekarang
            cmbUbahStatus.Enabled = True
            btnSimpanStatus.Enabled = True
        End Sub

        Private Sub SimpanStatusPesanan()
            If Not _selectedOrderId.HasValue Then
                MessageBox.Show("Pilih baris nota terlebih dahulu.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If
            If cmbUbahStatus.SelectedItem Is Nothing Then
                MessageBox.Show("Pilih status pesanan baru.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim statusBaru As String = Convert.ToString(cmbUbahStatus.SelectedItem)
            Dim konfirmasi = MessageBox.Show(
                "Ubah status Pesanan #" & _selectedOrderId.Value.ToString() & " menjadi '" & statusBaru & "'?",
                "Konfirmasi Status", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If konfirmasi <> DialogResult.Yes Then Return

            Try
                Database.Execute("UPDATE pesanan SET status_pesanan = @status WHERE id_pesanan = @id",
                                 New MySqlParameter("@status", statusBaru),
                                 New MySqlParameter("@id", _selectedOrderId.Value))
                MessageBox.Show("Status pesanan berhasil diperbarui menjadi " & statusBaru & ".", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                CariNota()
            Catch ex As Exception
                UiHelpers.ShowError(ex, "Gagal mengubah status pesanan")
            End Try
        End Sub

        Private Sub CetakNota(Optional notaKecil As Boolean = False)
            If Not _selectedOrderId.HasValue Then
                MessageBox.Show("Pilih baris nota yang ingin dicetak terlebih dahulu.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If

            Try
                Dim sql As String =
                    "SELECT ps.id_pesanan, ps.tgl_pesan, ps.tgl_kirim, ps.jam_kirim, " &
                    "COALESCE(ps.alamat_pengiriman, pl.alamat_pengiriman, '-') AS alamat, " &
                    "pl.nama AS nama_pelanggan, pl.no_hp, pr.nama_produk, dp.qty, dp.harga_satuan, dp.subtotal, " &
                    "dp.catatan AS catatan_item, ps.total, GREATEST(ps.total - ps.sisa, 0) AS sudah_dibayar, " &
                    "ps.sisa, ps.status_bayar, ps.status_pesanan, ps.catatan AS catatan_pesanan " &
                    "FROM pesanan ps " &
                    "INNER JOIN pelanggan pl ON ps.id_pelanggan = pl.id_pelanggan " &
                    "INNER JOIN detail_pesanan dp ON ps.id_pesanan = dp.id_pesanan " &
                    "INNER JOIN produk pr ON dp.id_produk = pr.id_produk " &
                    "WHERE ps.id_pesanan = @id ORDER BY dp.id_detail ASC"
                _printData = Database.Query(sql, New MySqlParameter("@id", _selectedOrderId.Value))
                If _printData.Rows.Count = 0 Then
                    MessageBox.Show("Data nota tidak ditemukan.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Return
                End If

                Using doc As New PrintDocument()
                    doc.DocumentName = If(notaKecil, "Nota_Kecil_", "Nota_Besar_") & _selectedOrderId.Value.ToString()
                    If notaKecil Then
                        doc.DefaultPageSettings.PaperSize = New PaperSize("Struk80mm", 315, 1100)
                        doc.DefaultPageSettings.Margins = New Margins(12, 12, 14, 14)
                        AddHandler doc.PrintPage, AddressOf PrintNotaKecil_PrintPage
                    Else
                        AddHandler doc.PrintPage, AddressOf PrintNota_PrintPage
                    End If
                    Using preview As New PrintPreviewDialog()
                        preview.Document = doc
                        preview.Width = If(notaKecil, 520, 760)
                        preview.Height = If(notaKecil, 680, 620)
                        preview.PrintPreviewControl.Zoom = 1.0
                        preview.StartPosition = FormStartPosition.CenterParent
                        preview.ShowDialog(Me)
                    End Using
                End Using
            Catch ex As Exception
                UiHelpers.ShowError(ex, "Gagal mencetak nota")
            End Try
        End Sub

        Private Sub PrintNotaKecil_PrintPage(sender As Object, e As PrintPageEventArgs)
            If _printData Is Nothing OrElse _printData.Rows.Count = 0 Then Return

            Dim g As Graphics = e.Graphics
            g.TextRenderingHint = Drawing.Text.TextRenderingHint.ClearTypeGridFit
            Dim header As DataRow = _printData.Rows(0)
            Dim x As Single = e.MarginBounds.Left
            Dim w As Single = e.MarginBounds.Width
            Dim y As Single = e.MarginBounds.Top

            Using fTitle As New Font("Consolas", 13.0F, FontStyle.Bold),
                  fBold As New Font("Consolas", 8.5F, FontStyle.Bold),
                  fReg As New Font("Consolas", 8.5F, FontStyle.Regular),
                  sfCenter As New StringFormat() With {.Alignment = StringAlignment.Center},
                  sfRight As New StringFormat() With {.Alignment = StringAlignment.Far}

                g.DrawString("TOKO ROTI", fTitle, Brushes.Black, New RectangleF(x, y, w, 24), sfCenter)
                y += 22
                g.DrawString("Roti, Kue, Jajan Basah & Jajan", fReg, Brushes.Black, New RectangleF(x, y, w, 15), sfCenter)
                y += 14
                g.DrawString("Kering", fReg, Brushes.Black, New RectangleF(x, y, w, 15), sfCenter)
                y += 17

                Dim garisGanda As New String("="c, 36)
                Dim garisPutus As New String("-"c, 36)

                g.DrawString(garisGanda, fReg, Brushes.Black, x, y) : y += 15

                Dim noNota As String = Convert.ToInt32(header("id_pesanan")).ToString("D5")
                Dim tglPesan As String = If(header("tgl_pesan") Is DBNull.Value, "-", CDate(header("tgl_pesan")).ToString("dd/MM/yyyy"))
                Dim tglKirim As String = If(header("tgl_kirim") Is DBNull.Value, "-", CDate(header("tgl_kirim")).ToString("dd/MM/yyyy"))
                Dim jamKirim As String = If(header("jam_kirim") Is DBNull.Value, "", " " & header("jam_kirim").ToString().Substring(0, Math.Min(5, header("jam_kirim").ToString().Length)))
                Dim namaPel As String = Convert.ToString(header("nama_pelanggan"))
                Dim noHp As String = If(header("no_hp") Is DBNull.Value OrElse String.IsNullOrWhiteSpace(Convert.ToString(header("no_hp"))), "-", Convert.ToString(header("no_hp")))

                g.DrawString("No. Nota : " & noNota, fReg, Brushes.Black, x, y) : y += 15
                g.DrawString("Tanggal  : " & tglPesan, fReg, Brushes.Black, x, y) : y += 15
                g.DrawString("Kirim    : " & tglKirim & jamKirim, fReg, Brushes.Black, x, y) : y += 15
                g.DrawString("Pelanggan: " & namaPel, fReg, Brushes.Black, New RectangleF(x, y, w, 16)) : y += 15
                g.DrawString("No. HP   : " & noHp, fReg, Brushes.Black, x, y) : y += 15

                g.DrawString(garisPutus, fReg, Brushes.Black, x, y) : y += 15

                Dim totalPcs As Integer = 0
                For Each r As DataRow In _printData.Rows
                    Dim namaProd As String = Convert.ToString(r("nama_produk"))
                    Dim qty As Integer = Convert.ToInt32(r("qty"))
                    Dim harga As Decimal = Convert.ToDecimal(r("harga_satuan"))
                    Dim subT As Decimal = Convert.ToDecimal(r("subtotal"))
                    totalPcs += qty

                    g.DrawString(namaProd, fReg, Brushes.Black, New RectangleF(x, y, w, 16))
                    y += 14
                    g.DrawString("  " & qty.ToString() & " x " & UiHelpers.FormatRupiah(harga), fReg, Brushes.Black, x, y)
                    g.DrawString(UiHelpers.FormatRupiah(subT), fReg, Brushes.Black, New RectangleF(x, y, w, 16), sfRight)
                    y += 16
                Next

                g.DrawString(garisPutus, fReg, Brushes.Black, x, y) : y += 15

                g.DrawString(_printData.Rows.Count.ToString() & " item, " & totalPcs.ToString() & " pcs", fReg, Brushes.Black, x, y)
                y += 16

                Dim total As Decimal = Convert.ToDecimal(header("total"))
                Dim dibayar As Decimal = Convert.ToDecimal(header("sudah_dibayar"))
                Dim sisa As Decimal = Convert.ToDecimal(header("sisa"))
                Dim statusBayar As String = Convert.ToString(header("status_bayar")).ToUpperInvariant()
                Dim labelStatus As String = If(statusBayar = "LUNAS", "LUNAS", If(statusBayar = "DP", "BELUM LUNAS (DP)", "BELUM BAYAR"))

                g.DrawString("TOTAL", fBold, Brushes.Black, x, y)
                g.DrawString(UiHelpers.FormatRupiah(total), fBold, Brushes.Black, New RectangleF(x, y, w, 16), sfRight)
                y += 16

                g.DrawString("DIBAYAR", fReg, Brushes.Black, x, y)
                g.DrawString(UiHelpers.FormatRupiah(dibayar), fReg, Brushes.Black, New RectangleF(x, y, w, 16), sfRight)
                y += 16

                g.DrawString("SISA", fBold, Brushes.Black, x, y)
                g.DrawString(UiHelpers.FormatRupiah(sisa), fBold, Brushes.Black, New RectangleF(x, y, w, 16), sfRight)
                y += 16

                g.DrawString("STATUS", fBold, Brushes.Black, x, y)
                g.DrawString(labelStatus, fBold, Brushes.Black, New RectangleF(x, y, w, 16), sfRight)
                y += 17

                g.DrawString(garisGanda, fReg, Brushes.Black, x, y) : y += 16

                Dim catPesanan As String = If(header("catatan_pesanan") Is DBNull.Value, String.Empty, Convert.ToString(header("catatan_pesanan")).Trim())
                If catPesanan.Length > 0 Then
                    g.DrawString("Catatan: " & catPesanan, fReg, Brushes.Black, New RectangleF(x, y, w, 30))
                    y += 22
                End If

                y += 8
                g.DrawString("Terima kasih atas pesanan Anda!", fReg, Brushes.Black, New RectangleF(x, y, w, 16), sfCenter)
                y += 15
                g.DrawString(Date.Now.ToString("dd/MM/yyyy HH.mm"), fReg, Brushes.Black, New RectangleF(x, y, w, 16), sfCenter)
            End Using

            e.HasMorePages = False
        End Sub

        Private Sub PrintNota_PrintPage(sender As Object, e As PrintPageEventArgs)
            If _printData Is Nothing OrElse _printData.Rows.Count = 0 Then Return

            Dim g As Graphics = e.Graphics
            Dim header As DataRow = _printData.Rows(0)
            Dim x As Single = e.MarginBounds.Left
            Dim right As Single = e.MarginBounds.Right
            Dim y As Single = e.MarginBounds.Top

            Using fTitle As New Font("Segoe UI", 16.0F, FontStyle.Bold),
                  fBold As New Font("Segoe UI", 9.5F, FontStyle.Bold),
                  fReg As New Font("Segoe UI", 9.5F),
                  fSmall As New Font("Segoe UI", 8.5F, FontStyle.Italic),
                  penLine As New Pen(Color.FromArgb(43, 94, 142), 1.5F),
                  penThin As New Pen(Color.Gray, 0.75F)

                g.DrawString("TOKO ROTI - NOTA TRANSAKSI", fTitle, Brushes.Black, x, y)
                y += 32
                g.DrawLine(penLine, x, y, right, y)
                y += 12

                Dim tglPesan As String = If(header("tgl_pesan") Is DBNull.Value, "-", CDate(header("tgl_pesan")).ToString("dd/MM/yyyy"))
                Dim tglKirim As String = If(header("tgl_kirim") Is DBNull.Value, "-", CDate(header("tgl_kirim")).ToString("dd/MM/yyyy"))
                Dim jamKirim As String = If(header("jam_kirim") Is DBNull.Value, "", " " & header("jam_kirim").ToString())

                g.DrawString("No. Nota      : #" & header("id_pesanan").ToString(), fBold, Brushes.Black, x, y) : y += 20
                g.DrawString("Pelanggan     : " & Convert.ToString(header("nama_pelanggan")), fReg, Brushes.Black, x, y) : y += 18
                g.DrawString("No. HP        : " & If(header("no_hp") Is DBNull.Value, "-", Convert.ToString(header("no_hp"))), fReg, Brushes.Black, x, y) : y += 18
                g.DrawString("Alamat Kirim  : " & Convert.ToString(header("alamat")), fReg, Brushes.Black, x, y) : y += 18
                g.DrawString("Tgl. Pesan    : " & tglPesan & "    |    Jadwal Kirim: " & tglKirim & jamKirim, fReg, Brushes.Black, x, y) : y += 18
                g.DrawString("Status        : " & Convert.ToString(header("status_pesanan")) & " (" & Convert.ToString(header("status_bayar")) & ")", fReg, Brushes.Black, x, y) : y += 24

                g.DrawLine(penThin, x, y, right, y) : y += 8
                g.DrawString("Produk", fBold, Brushes.Black, x, y)
                g.DrawString("Qty", fBold, Brushes.Black, x + 290, y)
                g.DrawString("Harga", fBold, Brushes.Black, x + 360, y)
                g.DrawString("Subtotal", fBold, Brushes.Black, x + 480, y)
                y += 22
                g.DrawLine(penThin, x, y, right, y) : y += 8

                For Each r As DataRow In _printData.Rows
                    g.DrawString(Convert.ToString(r("nama_produk")), fReg, Brushes.Black, x, y)
                    g.DrawString(Convert.ToInt32(r("qty")).ToString(), fReg, Brushes.Black, x + 290, y)
                    g.DrawString("Rp " & UiHelpers.FormatRupiah(Convert.ToDecimal(r("harga_satuan"))), fReg, Brushes.Black, x + 360, y)
                    g.DrawString("Rp " & UiHelpers.FormatRupiah(Convert.ToDecimal(r("subtotal"))), fReg, Brushes.Black, x + 480, y)
                    y += 20

                    Dim catItem As String = If(r("catatan_item") Is DBNull.Value, String.Empty, Convert.ToString(r("catatan_item")).Trim())
                    If catItem.Length > 0 Then
                        g.DrawString("   Catatan: " & catItem, fSmall, Brushes.DimGray, x, y)
                        y += 16
                    End If
                Next

                y += 8
                g.DrawLine(penThin, x, y, right, y) : y += 10

                g.DrawString("Total Pesanan : Rp " & UiHelpers.FormatRupiah(Convert.ToDecimal(header("total"))), fBold, Brushes.Black, x + 320, y) : y += 20
                g.DrawString("Sudah Dibayar : Rp " & UiHelpers.FormatRupiah(Convert.ToDecimal(header("sudah_dibayar"))), fReg, Brushes.Black, x + 320, y) : y += 20
                g.DrawString("Sisa Tagihan  : Rp " & UiHelpers.FormatRupiah(Convert.ToDecimal(header("sisa"))), fBold, Brushes.DarkRed, x + 320, y) : y += 28

                Dim catPesanan As String = If(header("catatan_pesanan") Is DBNull.Value, String.Empty, Convert.ToString(header("catatan_pesanan")).Trim())
                If catPesanan.Length > 0 Then
                    g.DrawString("Catatan Pesanan: " & catPesanan, fReg, Brushes.Black, x, y) : y += 24
                End If

                g.DrawString("Terima kasih telah berbelanja di Toko Roti.", fSmall, Brushes.DimGray, x, y + 10)
            End Using

            e.HasMorePages = False
        End Sub

        Private Sub ExportCsv()
            If dgvNota.Rows.Count = 0 Then
                MessageBox.Show("Tidak ada data nota untuk di-export.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If

            Using sfd As New SaveFileDialog()
                sfd.Title = "Export Nota ke CSV"
                sfd.Filter = "CSV File (*.csv)|*.csv"
                sfd.FileName = "Nota_Toko_Roti_" & Date.Now.ToString("yyyyMMdd_HHmm") & ".csv"
                If sfd.ShowDialog(Me) <> DialogResult.OK Then Return

                Try
                    Dim sb As New StringBuilder()
                    Dim visibleCols = dgvNota.Columns.Cast(Of DataGridViewColumn)().Where(Function(c) c.Visible).ToList()
                    sb.AppendLine(String.Join(",", visibleCols.Select(Function(c) EscapeCsv(c.HeaderText))))

                    For Each row As DataGridViewRow In dgvNota.Rows
                        Dim cells = visibleCols.Select(Function(c)
                                                           Dim v = row.Cells(c.Index).FormattedValue
                                                           Return EscapeCsv(If(v Is Nothing, String.Empty, v.ToString()))
                                                       End Function)
                        sb.AppendLine(String.Join(",", cells))
                    Next

                    File.WriteAllText(sfd.FileName, sb.ToString(), New UTF8Encoding(True))
                    MessageBox.Show("Data nota berhasil di-export ke:" & Environment.NewLine & sfd.FileName, "Export Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Catch ex As Exception
                    UiHelpers.ShowError(ex, "Gagal export CSV")
                End Try
            End Using
        End Sub

        Private Shared Function EscapeCsv(teks As String) As String
            If teks.Contains(","c) OrElse teks.Contains(""""c) OrElse teks.Contains(vbCr) OrElse teks.Contains(vbLf) Then
                Return """" & teks.Replace("""", """""") & """"
            End If
            Return teks
        End Function
    End Class
End Namespace
