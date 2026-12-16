Imports System
Imports System.Globalization
Imports System.Windows.Forms

Namespace TokoRotiVB
    Friend NotInheritable Class UiHelpers
        Private Sub New()
        End Sub

        Public Shared ReadOnly IdCulture As CultureInfo = CultureInfo.GetCultureInfo("id-ID")

        Public Shared Function FormatRupiah(nilai As Decimal) As String
            Return nilai.ToString("N0", IdCulture)
        End Function

        Public Shared Function FormatRupiahPrefix(nilai As Decimal) As String
            Return "Rp " & nilai.ToString("N0", IdCulture)
        End Function

        Public Shared Sub ConfigureGrid(grid As DataGridView)
            grid.ReadOnly = True
            grid.AllowUserToAddRows = False
            grid.AllowUserToDeleteRows = False
            grid.AllowUserToResizeRows = False
            grid.MultiSelect = False
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect
            grid.RowHeadersVisible = False
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            grid.BackgroundColor = Drawing.Color.White
            grid.BorderStyle = BorderStyle.FixedSingle
            grid.EnableHeadersVisualStyles = False
            grid.ColumnHeadersDefaultCellStyle.BackColor = Drawing.Color.FromArgb(43, 94, 142)
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Drawing.Color.White
            grid.ColumnHeadersDefaultCellStyle.Font = New Drawing.Font("Segoe UI", 9.0F, Drawing.FontStyle.Bold)
            grid.DefaultCellStyle.SelectionBackColor = Drawing.Color.FromArgb(214, 231, 247)
            grid.DefaultCellStyle.SelectionForeColor = Drawing.Color.FromArgb(40, 49, 59)
            grid.AlternatingRowsDefaultCellStyle.BackColor = Drawing.Color.FromArgb(248, 250, 252)

            ' Kolom ID (id_pelanggan, id_produk, id_bayar, ...) tidak ditampilkan ke pengguna,
            ' tapi nilainya tetap ada di sel sehingga kode masih bisa membacanya.
            SembunyikanKolomId(grid)
            RemoveHandler grid.DataBindingComplete, AddressOf OnGridDataBindingComplete
            AddHandler grid.DataBindingComplete, AddressOf OnGridDataBindingComplete
        End Sub

        Private Shared Sub OnGridDataBindingComplete(sender As Object, e As DataGridViewBindingCompleteEventArgs)
            Dim grid As DataGridView = TryCast(sender, DataGridView)
            If grid IsNot Nothing Then SembunyikanKolomId(grid)
        End Sub

        Public Shared Sub SembunyikanKolomId(grid As DataGridView)
            For Each col As DataGridViewColumn In grid.Columns
                Dim nama As String = If(String.IsNullOrEmpty(col.DataPropertyName), col.Name, col.DataPropertyName)
                If nama.StartsWith("id_", StringComparison.OrdinalIgnoreCase) Then col.Visible = False
            Next
        End Sub

        Public Shared Sub FormatMoneyColumn(col As DataGridViewColumn)
            If col Is Nothing Then Return
            col.DefaultCellStyle.FormatProvider = IdCulture
            col.DefaultCellStyle.Format = "N0"
            col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        End Sub

        Public Shared Sub FormatDateColumn(col As DataGridViewColumn)
            If col Is Nothing Then Return
            col.DefaultCellStyle.Format = "dd/MM/yyyy"
            col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        End Sub

        Public Shared Sub ShowError(ex As Exception, Optional context As String = "Operasi gagal")
            MessageBox.Show(context & ":" & Environment.NewLine & ex.Message, "Sistem Kasir Toko Roti", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Sub

        Public Shared Function IsNumericId(value As String, ByRef id As Integer) As Boolean
            Return Integer.TryParse(value, id) AndAlso id > 0
        End Function

        Public Shared Function EscapeRowFilterLike(value As String) As String
            If String.IsNullOrEmpty(value) Then Return String.Empty
            Dim sb As New System.Text.StringBuilder(value.Length)
            For Each c As Char In value
                Select Case c
                    Case "["c, "]"c, "*"c, "%"c
                        sb.Append("["c).Append(c).Append("]"c)
                    Case "'"c
                        sb.Append("''")
                    Case Else
                        sb.Append(c)
                End Select
            Next
            Return sb.ToString()
        End Function
    End Class
End Namespace
