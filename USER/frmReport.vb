Imports MySql.Data.MySqlClient
Imports System.Drawing.Printing

Public Class frmReport
    Dim currentRow As Integer = 0

    Private Sub frmReport_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dbconn()
        DataGridView1.RowTemplate.Height = 25
        DataGridView1.AllowUserToAddRows = False
        Load_Report()
    End Sub

    Sub Load_Report()
        DataGridView1.Rows.Clear()
        Try
            If conn.State = ConnectionState.Open Then conn.Close()
            conn.Open()

            cmd = New MySqlCommand("SELECT `transno`, `transdate`, `transmonth`, `bookid`, `bookname`, `author`, `price`, `tax`, `totalprice`, `grandtotal` FROM `tblbookinventory` ORDER BY transdate DESC", conn)
            dr = cmd.ExecuteReader

            While dr.Read()
                DataGridView1.Rows.Add(
                    DataGridView1.Rows.Count + 1,
                    dr("transdate"),
                    dr("transno"),
                    dr("bookid"),
                    dr("bookname"),
                    dr("author"),
                    dr("price"),
                    dr("tax"),
                    dr("totalprice"),
                    dr("grandtotal")
                )
            End While

        Catch ex As Exception
            MsgBox("Error loading report: " & ex.Message, vbCritical)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub

    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
        DataGridView1.Rows.Clear()
        Try
            If conn.State = ConnectionState.Open Then conn.Close()
            conn.Open()

            cmd = New MySqlCommand("
                SELECT `transno`, `transdate`, `transmonth`, `bookid`, `bookname`, `author`, `price`, `tax`, `totalprice`, `grandtotal`
                FROM `tblbookinventory`
                WHERE transno LIKE @search OR bookid LIKE @search OR bookname LIKE @search OR author LIKE @search
                ORDER BY transdate DESC", conn)

            cmd.Parameters.AddWithValue("@search", "%" & txtSearch.Text & "%")
            dr = cmd.ExecuteReader

            While dr.Read()
                DataGridView1.Rows.Add(
                    DataGridView1.Rows.Count + 1,
                    dr("transdate"),
                    dr("transno"),
                    dr("bookid"),
                    dr("bookname"),
                    dr("author"),
                    dr("price"),
                    dr("tax"),
                    dr("totalprice"),
                    dr("grandtotal")
                )
            End While

        Catch ex As Exception
            MsgBox("Search error: " & ex.Message, vbCritical)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub

    Private Sub btnFilter_Click(sender As Object, e As EventArgs) Handles btnFilter.Click
        Dim date1 As String = DateTimePicker1.Value.ToString("yyyy-MM-dd")
        Dim date2 As String = DateTimePicker2.Value.ToString("yyyy-MM-dd")

        DataGridView1.Rows.Clear()
        Try
            If conn.State = ConnectionState.Open Then conn.Close()
            conn.Open()

            cmd = New MySqlCommand("
                SELECT `transno`, `transdate`, `transmonth`, `bookid`, `bookname`, `author`, `price`, `tax`, `totalprice`, `grandtotal`
                FROM `tblbookinventory`
                WHERE transdate BETWEEN @start AND @end
                ORDER BY transdate DESC", conn)

            cmd.Parameters.AddWithValue("@start", date1)
            cmd.Parameters.AddWithValue("@end", date2)
            dr = cmd.ExecuteReader

            While dr.Read()
                DataGridView1.Rows.Add(
                    DataGridView1.Rows.Count + 1,
                    dr("transdate"),
                    dr("transno"),
                    dr("bookid"),
                    dr("bookname"),
                    dr("author"),
                    dr("price"),
                    dr("tax"),
                    dr("totalprice"),
                    dr("grandtotal")
                )
            End While

        Catch ex As Exception
            MsgBox("Filter error: " & ex.Message, vbCritical)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub

    Sub total()
        Try
            Dim sum As Double = 0
            Dim uniqueTransNos As New HashSet(Of String)

            For j As Integer = 0 To DataGridView1.Rows.Count - 1
                Dim transNo As String = DataGridView1.Rows(j).Cells(2).Value.ToString()
                Dim grandTotal As Double = Val(DataGridView1.Rows(j).Cells(9).Value)

                If grandTotal > 0 AndAlso Not uniqueTransNos.Contains(transNo) Then
                    sum += grandTotal
                    uniqueTransNos.Add(transNo)
                End If
            Next

            lbltotal.Text = Format(sum, "#,##0.00")
        Catch ex As Exception
            MsgBox("Error calculating total: " & ex.Message, vbCritical)
        End Try
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        total()
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub

    ' ✅ Print Preview Button
    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click
        PrintPreviewDialog1.Document = PrintDocument1
        PrintPreviewDialog1.ShowDialog()
    End Sub

    ' ✅ PrintDocument PrintPage Event
    Private Sub PrintDocument1_PrintPage(sender As Object, e As Printing.PrintPageEventArgs) Handles PrintDocument1.PrintPage
        Dim font As New Font("Arial", 8)
        Dim headerFont As New Font("Arial", 8, FontStyle.Bold)
        Dim titleFont As New Font("Arial", 11, FontStyle.Bold)
        Dim y As Integer = e.MarginBounds.Top
        Dim x As Integer = e.MarginBounds.Left
        Dim rowHeight As Integer = 27

        ' === SHOP NAME AND DATE HEADER ===
        Dim shopName As String = "HEMMS BOOKSHOP"
        Dim printDate As String = "Printed on: " & DateTime.Now.ToString("dd/MM/yyyy hh:mm tt")

        ' Center shop name
        Dim shopNameSize As SizeF = e.Graphics.MeasureString(shopName, titleFont)
        e.Graphics.DrawString(shopName, titleFont, Brushes.Black,
            New PointF((e.PageBounds.Width - shopNameSize.Width) / 2, y))
        y += 25

        ' Right-align print date
        e.Graphics.DrawString(printDate, font, Brushes.Black,
            New PointF(e.MarginBounds.Right - e.Graphics.MeasureString(printDate, font).Width, y))
        y += 25

        ' === Table Header ===
        Dim colWidths() As Integer = {27, 72, 84, 69, 200, 80, 40, 27, 40, 50}
        Dim colHeaders() As String = {"#", "Date", "TransNo", "BookID", "Book Name", "Author", "Price", "Tax", "Total", "Grand Total"}

        x = e.MarginBounds.Left
        For i As Integer = 0 To colHeaders.Length - 1
            e.Graphics.DrawRectangle(Pens.Black, x, y, colWidths(i), rowHeight)
            e.Graphics.DrawString(colHeaders(i), headerFont, Brushes.Black, New RectangleF(x + 2, y + 2, colWidths(i) - 4, rowHeight))
            x += colWidths(i)
        Next

        y += rowHeight

        ' === Data Rows ===
        While currentRow < DataGridView1.Rows.Count
            If y + rowHeight > e.MarginBounds.Bottom Then
                e.HasMorePages = True
                Return
            End If

            x = e.MarginBounds.Left
            For i As Integer = 0 To colWidths.Length - 1
                Dim cellValue As String = If(DataGridView1.Rows(currentRow).Cells(i).Value?.ToString(), "")
                e.Graphics.DrawRectangle(Pens.Black, x, y, colWidths(i), rowHeight)
                e.Graphics.DrawString(cellValue, font, Brushes.Black, New RectangleF(x + 2, y + 2, colWidths(i) - 4, rowHeight))
                x += colWidths(i)
            Next

            y += rowHeight
            currentRow += 1
        End While

        currentRow = 0
        e.HasMorePages = False
    End Sub
End Class
