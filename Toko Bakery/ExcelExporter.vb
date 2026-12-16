Imports System
Imports System.Collections.Generic
Imports System.Globalization
Imports System.IO
Imports System.IO.Compression
Imports System.Linq
Imports System.Security
Imports System.Text
Imports System.Windows.Forms

Namespace TokoRotiVB
    Public NotInheritable Class ExcelExporter
        Private Sub New()
        End Sub

        Public Shared Sub ExportLaporanXlsx(filePath As String, judul As String, subJudul As String, dgv As DataGridView)
            Dim cols = dgv.Columns.Cast(Of DataGridViewColumn)().Where(Function(c) c.Visible).ToList()
            If cols.Count = 0 Then Throw New InvalidOperationException("Tidak ada kolom yang dapat di-export.")

            If File.Exists(filePath) Then File.Delete(filePath)

            Using fs As New FileStream(filePath, FileMode.Create, FileAccess.Write),
                  zip As New ZipArchive(fs, ZipArchiveMode.Create)
                WriteEntry(zip, "[Content_Types].xml", BuildContentTypesXml())
                WriteEntry(zip, "_rels/.rels", BuildRootRelsXml())
                WriteEntry(zip, "xl/workbook.xml", BuildWorkbookXml())
                WriteEntry(zip, "xl/_rels/workbook.xml.rels", BuildWorkbookRelsXml())
                WriteEntry(zip, "xl/styles.xml", BuildStylesXml())
                WriteEntry(zip, "xl/worksheets/sheet1.xml", BuildSheetXml(judul, subJudul, cols, dgv))
            End Using
        End Sub

        Private Shared Sub WriteEntry(zip As ZipArchive, entryName As String, content As String)
            Dim entry = zip.CreateEntry(entryName, CompressionLevel.Optimal)
            Using writer As New StreamWriter(entry.Open(), New UTF8Encoding(False))
                writer.Write(content)
            End Using
        End Sub

        Private Shared Function BuildContentTypesXml() As String
            Return "<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?>" &
                "<Types xmlns=""http://schemas.openxmlformats.org/package/2006/content-types"">" &
                "<Default Extension=""rels"" ContentType=""application/vnd.openxmlformats-package.relationships+xml""/>" &
                "<Default Extension=""xml"" ContentType=""application/xml""/>" &
                "<Override PartName=""/xl/workbook.xml"" ContentType=""application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml""/>" &
                "<Override PartName=""/xl/worksheets/sheet1.xml"" ContentType=""application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml""/>" &
                "<Override PartName=""/xl/styles.xml"" ContentType=""application/vnd.openxmlformats-officedocument.spreadsheetml.styles+xml""/>" &
                "</Types>"
        End Function

        Private Shared Function BuildRootRelsXml() As String
            Return "<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?>" &
                "<Relationships xmlns=""http://schemas.openxmlformats.org/package/2006/relationships"">" &
                "<Relationship Id=""rId1"" Type=""http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument"" Target=""xl/workbook.xml""/>" &
                "</Relationships>"
        End Function

        Private Shared Function BuildWorkbookXml() As String
            Return "<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?>" &
                "<workbook xmlns=""http://schemas.openxmlformats.org/spreadsheetml/2006/main"" xmlns:r=""http://schemas.openxmlformats.org/officeDocument/2006/relationships"">" &
                "<sheets><sheet name=""Laporan Penjualan"" sheetId=""1"" r:id=""rId1""/></sheets>" &
                "</workbook>"
        End Function

        Private Shared Function BuildWorkbookRelsXml() As String
            Return "<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?>" &
                "<Relationships xmlns=""http://schemas.openxmlformats.org/package/2006/relationships"">" &
                "<Relationship Id=""rId1"" Type=""http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet"" Target=""worksheets/sheet1.xml""/>" &
                "<Relationship Id=""rId2"" Type=""http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles"" Target=""styles.xml""/>" &
                "</Relationships>"
        End Function

        Private Shared Function BuildStylesXml() As String
            Return "<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?>" &
                "<styleSheet xmlns=""http://schemas.openxmlformats.org/spreadsheetml/2006/main"">" &
                "<numFmts count=""1""><numFmt numFmtId=""164"" formatCode=""#,##0""/></numFmts>" &
                "<fonts count=""8"">" &
                "<font><sz val=""10""/><name val=""Segoe UI""/></font>" &
                "<font><b/><sz val=""14""/><color rgb=""FF1F2F46""/><name val=""Segoe UI""/></font>" &
                "<font><i/><sz val=""10""/><color rgb=""FF475569""/><name val=""Segoe UI""/></font>" &
                "<font><b/><sz val=""10""/><color rgb=""FFFFFFFF""/><name val=""Segoe UI""/></font>" &
                "<font><b/><sz val=""10""/><color rgb=""FF1F2F46""/><name val=""Segoe UI""/></font>" &
                "<font><b/><sz val=""10""/><color rgb=""FF166534""/><name val=""Segoe UI""/></font>" &
                "<font><b/><sz val=""10""/><color rgb=""FF92400E""/><name val=""Segoe UI""/></font>" &
                "<font><b/><sz val=""10""/><color rgb=""FF991B1B""/><name val=""Segoe UI""/></font>" &
                "</fonts>" &
                "<fills count=""5"">" &
                "<fill><patternFill patternType=""none""/></fill>" &
                "<fill><patternFill patternType=""gray125""/></fill>" &
                "<fill><patternFill patternType=""solid""><fgColor rgb=""FF2B5E8E""/></patternFill></fill>" &
                "<fill><patternFill patternType=""solid""><fgColor rgb=""FFF5F8FC""/></patternFill></fill>" &
                "<fill><patternFill patternType=""solid""><fgColor rgb=""FFECF2F8""/></patternFill></fill>" &
                "</fills>" &
                "<borders count=""3"">" &
                "<border><left/><right/><top/><bottom/><diagonal/></border>" &
                "<border><left style=""thin""><color rgb=""FFCBD5E1""/></left><right style=""thin""><color rgb=""FFCBD5E1""/></right><top style=""thin""><color rgb=""FFCBD5E1""/></top><bottom style=""thin""><color rgb=""FFCBD5E1""/></bottom><diagonal/></border>" &
                "<border><left style=""thin""><color rgb=""FFCBD5E1""/></left><right style=""thin""><color rgb=""FFCBD5E1""/></right><top style=""thin""><color rgb=""FF1F2F46""/></top><bottom style=""double""><color rgb=""FF1F2F46""/></bottom><diagonal/></border>" &
                "</borders>" &
                "<cellStyleXfs count=""1""><xf numFmtId=""0"" fontId=""0"" fillId=""0"" borderId=""0""/></cellStyleXfs>" &
                "<cellXfs count=""19"">" &
                "<xf numFmtId=""0"" fontId=""0"" fillId=""0"" borderId=""0"" xfId=""0""/>" &
                "<xf numFmtId=""0"" fontId=""1"" fillId=""0"" borderId=""0"" xfId=""0"" applyFont=""1"" applyAlignment=""1""><alignment vertical=""center""/></xf>" &
                "<xf numFmtId=""0"" fontId=""2"" fillId=""4"" borderId=""1"" xfId=""0"" applyFont=""1"" applyFill=""1"" applyBorder=""1"" applyAlignment=""1""><alignment vertical=""center""/></xf>" &
                "<xf numFmtId=""0"" fontId=""3"" fillId=""2"" borderId=""1"" xfId=""0"" applyFont=""1"" applyFill=""1"" applyBorder=""1"" applyAlignment=""1""><alignment horizontal=""center"" vertical=""center"" wrapText=""1""/></xf>" &
                "<xf numFmtId=""0"" fontId=""0"" fillId=""0"" borderId=""1"" xfId=""0"" applyBorder=""1"" applyAlignment=""1""><alignment vertical=""center"" wrapText=""1""/></xf>" &
                "<xf numFmtId=""0"" fontId=""0"" fillId=""3"" borderId=""1"" xfId=""0"" applyFill=""1"" applyBorder=""1"" applyAlignment=""1""><alignment vertical=""center"" wrapText=""1""/></xf>" &
                "<xf numFmtId=""0"" fontId=""0"" fillId=""0"" borderId=""1"" xfId=""0"" applyBorder=""1"" applyAlignment=""1""><alignment horizontal=""right"" vertical=""center""/></xf>" &
                "<xf numFmtId=""0"" fontId=""0"" fillId=""3"" borderId=""1"" xfId=""0"" applyFill=""1"" applyBorder=""1"" applyAlignment=""1""><alignment horizontal=""right"" vertical=""center""/></xf>" &
                "<xf numFmtId=""164"" fontId=""0"" fillId=""0"" borderId=""1"" xfId=""0"" applyNumberFormat=""1"" applyBorder=""1"" applyAlignment=""1""><alignment horizontal=""right"" vertical=""center""/></xf>" &
                "<xf numFmtId=""164"" fontId=""0"" fillId=""3"" borderId=""1"" xfId=""0"" applyNumberFormat=""1"" applyFill=""1"" applyBorder=""1"" applyAlignment=""1""><alignment horizontal=""right"" vertical=""center""/></xf>" &
                "<xf numFmtId=""0"" fontId=""4"" fillId=""4"" borderId=""2"" xfId=""0"" applyFont=""1"" applyFill=""1"" applyBorder=""1"" applyAlignment=""1""><alignment vertical=""center""/></xf>" &
                "<xf numFmtId=""0"" fontId=""4"" fillId=""4"" borderId=""2"" xfId=""0"" applyFont=""1"" applyFill=""1"" applyBorder=""1"" applyAlignment=""1""><alignment horizontal=""right"" vertical=""center""/></xf>" &
                "<xf numFmtId=""164"" fontId=""4"" fillId=""4"" borderId=""2"" xfId=""0"" applyNumberFormat=""1"" applyFont=""1"" applyFill=""1"" applyBorder=""1"" applyAlignment=""1""><alignment horizontal=""right"" vertical=""center""/></xf>" &
                "<xf numFmtId=""0"" fontId=""5"" fillId=""0"" borderId=""1"" xfId=""0"" applyFont=""1"" applyBorder=""1"" applyAlignment=""1""><alignment horizontal=""center"" vertical=""center""/></xf>" &
                "<xf numFmtId=""0"" fontId=""5"" fillId=""3"" borderId=""1"" xfId=""0"" applyFont=""1"" applyFill=""1"" applyBorder=""1"" applyAlignment=""1""><alignment horizontal=""center"" vertical=""center""/></xf>" &
                "<xf numFmtId=""0"" fontId=""6"" fillId=""0"" borderId=""1"" xfId=""0"" applyFont=""1"" applyBorder=""1"" applyAlignment=""1""><alignment horizontal=""center"" vertical=""center""/></xf>" &
                "<xf numFmtId=""0"" fontId=""6"" fillId=""3"" borderId=""1"" xfId=""0"" applyFont=""1"" applyFill=""1"" applyBorder=""1"" applyAlignment=""1""><alignment horizontal=""center"" vertical=""center""/></xf>" &
                "<xf numFmtId=""0"" fontId=""7"" fillId=""0"" borderId=""1"" xfId=""0"" applyFont=""1"" applyBorder=""1"" applyAlignment=""1""><alignment horizontal=""center"" vertical=""center""/></xf>" &
                "<xf numFmtId=""0"" fontId=""7"" fillId=""3"" borderId=""1"" xfId=""0"" applyFont=""1"" applyFill=""1"" applyBorder=""1"" applyAlignment=""1""><alignment horizontal=""center"" vertical=""center""/></xf>" &
                "</cellXfs>" &
                "</styleSheet>"
        End Function

        Private Shared Function BuildSheetXml(judul As String, subJudul As String, cols As List(Of DataGridViewColumn), dgv As DataGridView) As String
            Dim sb As New StringBuilder()
            sb.Append("<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?>")
            sb.Append("<worksheet xmlns=""http://schemas.openxmlformats.org/spreadsheetml/2006/main"">")
            sb.Append("<sheetViews><sheetView workbookViewId=""0""><pane ySplit=""4"" topLeftCell=""A5"" activePane=""bottomLeft"" state=""frozen""/></sheetView></sheetViews>")

            ' Hitung lebar kolom otomatis
            sb.Append("<cols>")
            For i As Integer = 0 To cols.Count - 1
                Dim col = cols(i)
                Dim maxLen As Integer = col.HeaderText.Length
                For Each row As DataGridViewRow In dgv.Rows
                    Dim txt As String = If(row.Cells(col.Index).FormattedValue Is Nothing, String.Empty, row.Cells(col.Index).FormattedValue.ToString())
                    If txt.Length > maxLen Then maxLen = txt.Length
                Next
                Dim width As Double = Math.Min(48.0, Math.Max(10.0, maxLen + 4.0))
                If String.Equals(col.DataPropertyName, "daftar_produk", StringComparison.OrdinalIgnoreCase) Then
                    width = Math.Min(52.0, Math.Max(28.0, width))
                End If
                sb.AppendFormat(CultureInfo.InvariantCulture, "<col min=""{0}"" max=""{0}"" width=""{1:F1}"" customWidth=""1""/>", i + 1, width)
            Next
            sb.Append("</cols>")

            sb.Append("<sheetData>")

            ' Row 1: Judul
            Dim lastColLetter As String = ColumnLetter(cols.Count)
            sb.Append("<row r=""1"" ht=""26"" customHeight=""1"">")
            sb.Append(InlineStrCell("A1", judul, 1))
            sb.Append("</row>")

            ' Row 2: Subjudul / Filter
            sb.Append("<row r=""2"" ht=""20"" customHeight=""1"">")
            For i As Integer = 0 To cols.Count - 1
                Dim cellRef As String = ColumnLetter(i + 1) & "2"
                sb.Append(InlineStrCell(cellRef, If(i = 0, subJudul, String.Empty), 2))
            Next
            sb.Append("</row>")

            ' Row 3: Spasi
            sb.Append("<row r=""3"" ht=""8"" customHeight=""1""/>")

            ' Row 4: Header Tabel
            sb.Append("<row r=""4"" ht=""26"" customHeight=""1"">")
            For i As Integer = 0 To cols.Count - 1
                sb.Append(InlineStrCell(ColumnLetter(i + 1) & "4", cols(i).HeaderText, 3))
            Next
            sb.Append("</row>")

            ' Row 5+: Data
            Dim firstDataRow As Integer = 5
            Dim currentRow As Integer = firstDataRow
            For rIdx As Integer = 0 To dgv.Rows.Count - 1
                Dim row = dgv.Rows(rIdx)
                Dim isOdd As Boolean = (rIdx Mod 2 = 1)
                sb.AppendFormat("<row r=""{0}"">", currentRow)

                For cIdx As Integer = 0 To cols.Count - 1
                    Dim col = cols(cIdx)
                    Dim prop As String = If(col.DataPropertyName, String.Empty).ToLowerInvariant()
                    Dim cellRef As String = ColumnLetter(cIdx + 1) & currentRow.ToString()
                    Dim rawVal As Object = row.Cells(col.Index).Value
                    Dim formatted As String = If(row.Cells(col.Index).FormattedValue Is Nothing, String.Empty, row.Cells(col.Index).FormattedValue.ToString())

                    If prop = "no_nota" OrElse prop = "total_qty" Then
                        Dim numVal As Decimal
                        If rawVal IsNot Nothing AndAlso Decimal.TryParse(Convert.ToString(rawVal, CultureInfo.InvariantCulture), NumberStyles.Any, CultureInfo.InvariantCulture, numVal) Then
                            sb.Append(NumberCell(cellRef, numVal, If(isOdd, 7, 6)))
                        Else
                            sb.Append(InlineStrCell(cellRef, formatted, If(isOdd, 5, 4)))
                        End If
                    ElseIf prop = "total" OrElse prop = "sudah_dibayar" OrElse prop = "sisa" Then
                        Dim moneyVal As Decimal
                        If rawVal IsNot Nothing AndAlso Decimal.TryParse(Convert.ToString(rawVal, CultureInfo.InvariantCulture), NumberStyles.Any, CultureInfo.InvariantCulture, moneyVal) Then
                            sb.Append(NumberCell(cellRef, moneyVal, If(isOdd, 9, 8)))
                        Else
                            sb.Append(InlineStrCell(cellRef, formatted, If(isOdd, 5, 4)))
                        End If
                    ElseIf prop = "status_bayar" Then
                        Dim styleIdx As Integer = If(isOdd, 5, 4)
                        If formatted = "LUNAS" Then
                            styleIdx = If(isOdd, 14, 13)
                        ElseIf formatted = "DP" Then
                            styleIdx = If(isOdd, 16, 15)
                        ElseIf formatted = "BELUM" Then
                            styleIdx = If(isOdd, 18, 17)
                        End If
                        sb.Append(InlineStrCell(cellRef, formatted, styleIdx))
                    Else
                        sb.Append(InlineStrCell(cellRef, formatted, If(isOdd, 5, 4)))
                    End If
                Next

                sb.Append("</row>")
                currentRow += 1
            Next

            ' Baris Total dengan formula SUM Excel asli
            If dgv.Rows.Count > 0 Then
                Dim lastDataRow As Integer = currentRow - 1
                sb.AppendFormat("<row r=""{0}"" ht=""24"" customHeight=""1"">", currentRow)
                For cIdx As Integer = 0 To cols.Count - 1
                    Dim col = cols(cIdx)
                    Dim prop As String = If(col.DataPropertyName, String.Empty).ToLowerInvariant()
                    Dim colLtr As String = ColumnLetter(cIdx + 1)
                    Dim cellRef As String = colLtr & currentRow.ToString()
                    If cIdx = 0 Then
                        sb.Append(InlineStrCell(cellRef, "TOTAL", 10))
                    ElseIf prop = "total_qty" Then
                        sb.Append(FormulaCell(cellRef, String.Format("SUM({0}{1}:{0}{2})", colLtr, firstDataRow, lastDataRow), 11))
                    ElseIf prop = "total" OrElse prop = "sudah_dibayar" OrElse prop = "sisa" Then
                        sb.Append(FormulaCell(cellRef, String.Format("SUM({0}{1}:{0}{2})", colLtr, firstDataRow, lastDataRow), 12))
                    Else
                        sb.Append(InlineStrCell(cellRef, String.Empty, 10))
                    End If
                Next
                sb.Append("</row>")
            End If

            sb.Append("</sheetData>")
            sb.AppendFormat("<mergeCells count=""2""><mergeCell ref=""A1:{0}1""/><mergeCell ref=""A2:{0}2""/></mergeCells>", lastColLetter)
            sb.Append("<pageSetup orientation=""landscape"" paperSize=""9""/>")
            sb.Append("</worksheet>")
            Return sb.ToString()
        End Function

        Private Shared Function InlineStrCell(cellRef As String, value As String, styleIdx As Integer) As String
            Dim escaped As String = If(String.IsNullOrEmpty(value), String.Empty, SecurityElement.Escape(value))
            Return String.Format("<c r=""{0}"" s=""{1}"" t=""inlineStr""><is><t xml:space=""preserve"">{2}</t></is></c>", cellRef, styleIdx, escaped)
        End Function

        Private Shared Function NumberCell(cellRef As String, value As Decimal, styleIdx As Integer) As String
            Return String.Format(CultureInfo.InvariantCulture, "<c r=""{0}"" s=""{1}""><v>{2}</v></c>", cellRef, styleIdx, value)
        End Function

        Private Shared Function FormulaCell(cellRef As String, formula As String, styleIdx As Integer) As String
            Return String.Format("<c r=""{0}"" s=""{1}""><f>{2}</f></c>", cellRef, styleIdx, SecurityElement.Escape(formula))
        End Function

        Private Shared Function ColumnLetter(columnNumber As Integer) As String
            Dim result As String = String.Empty
            Dim n As Integer = columnNumber
            While n > 0
                Dim modulo As Integer = (n - 1) Mod 26
                result = ChrW(65 + modulo) & result
                n = (n - modulo) \ 26
            End While
            Return result
        End Function
    End Class
End Namespace
