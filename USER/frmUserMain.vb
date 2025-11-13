Imports MySql.Data.MySqlClient
Imports System.IO
Imports System.Drawing.Printing
Public Class frmUserMain
    Private WithEvents pic As New PictureBox
    Private WithEvents lblbookid As New Label
    Private WithEvents lblbookname As New Label
    Private WithEvents lblprice As New Label

    Dim receiptContent As String = ""
    Dim cashierName As String = ""
    Dim receivedAmount As Double = 0
    Dim change As Double = 0

    Private Sub frmUserMain_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If Not dbconn() Then
            MsgBox("Database connection failed.", vbCritical)
            Exit Sub
        End If

        DataGridView1.RowTemplate.Height = 28
        lblTransactionDate.Text = Date.Now.ToString("dd/MM/yyyy")
        cashierName = "Served by: " & frmLogin.txtUsername.Text ' Use full name
        Auto_genrateTransNo()
        Load_Books()
    End Sub

    Private Sub Auto_genrateTransNo()
        Try
            If conn.State = ConnectionState.Open Then conn.Close()
            conn.Open()
            cmd = New MySqlCommand("SELECT transno FROM tblbookinventory ORDER BY id DESC LIMIT 1", conn)
            dr = cmd.ExecuteReader()
            Dim newTransNo As String
            Dim currentPrefix As String = Date.Now.ToString("yyyyMM") ' e.g. 202509

            If dr.Read() Then
                Dim lastTransNo As String = dr("transno").ToString.Trim()
                Dim lastPrefix As String = lastTransNo.Substring(0, 6) ' first 6 digits = yyyyMM

                If lastPrefix = currentPrefix Then
                    ' Same month → just increment last number
                    Dim lastNumber As Long = CLng(lastTransNo)
                    newTransNo = (lastNumber + 1).ToString()
                Else
                    ' New month → reset counter
                    newTransNo = currentPrefix & "0001"
                End If
            Else
                ' No records → start fresh
                newTransNo = currentPrefix & "0001"
            End If

            dr.Close()
            lblTransactionNo.Text = newTransNo
        Catch ex As Exception
            MsgBox("Error generating transaction number: " & ex.Message)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub


    Sub Total()
        Dim sum As Double = 0
        For i As Integer = 0 To DataGridView1.Rows.Count() - 1
            sum += Convert.ToDouble(DataGridView1.Rows(i).Cells(6).Value)
        Next
        lblGrandTotal.Text = Format(CDec(sum), "#,##0.00")
    End Sub

    Sub Load_controls()
        Dim len As Long = dr.GetBytes(0, 0, Nothing, 0, 0)
        Dim array(CInt(len)) As Byte
        dr.GetBytes(0, 0, array, 0, CInt(len))

        pic = New PictureBox With {
            .Width = 120,
            .Height = 140,
            .BackgroundImageLayout = ImageLayout.Stretch,
            .Tag = dr("bookid").ToString
        }

        lblbookid = New Label With {
            .ForeColor = Color.Black,
            .BackColor = Color.Beige,
            .TextAlign = ContentAlignment.MiddleLeft,
            .Dock = DockStyle.Top,
            .Font = New Font("Segoe UI", 8, FontStyle.Bold),
            .Tag = dr("bookid").ToString,
            .Text = "ID: " & dr("bookid").ToString
        }

        lblbookname = New Label With {
            .ForeColor = Color.Black,
            .BackColor = Color.Beige,
            .TextAlign = ContentAlignment.MiddleLeft,
            .Dock = DockStyle.Top,
            .Font = New Font("Segoe UI", 8, FontStyle.Bold),
            .Tag = dr("bookid").ToString,
            .Text = "Book: " & dr("bookname").ToString
        }

        lblprice = New Label With {
            .ForeColor = Color.Orange,
            .BackColor = Color.Bisque,
            .TextAlign = ContentAlignment.MiddleLeft,
            .Dock = DockStyle.Bottom,
            .Font = New Font("Segoe UI", 7, FontStyle.Bold),
            .Tag = dr("bookid").ToString,
            .Text = "Ksh " & dr("totalprice").ToString & " | Sold: " & dr("soldcount").ToString
        }

        Dim ms As New MemoryStream(array)
        pic.BackgroundImage = New Bitmap(ms)

        pic.Controls.Add(lblbookid)
        pic.Controls.Add(lblbookname)
        pic.Controls.Add(lblprice)

        FlowLayoutPanel1.Controls.Add(pic)

        AddHandler pic.Click, AddressOf Selecting_Click
        AddHandler lblbookid.Click, AddressOf Selecting_Click
        AddHandler lblbookname.Click, AddressOf Selecting_Click
        AddHandler lblprice.Click, AddressOf Selecting_Click
    End Sub

    Public Sub Selecting_Click(sender As Object, e As EventArgs)
        Try
            If conn.State = ConnectionState.Open Then conn.Close()
            conn.Open()
            cmd = New MySqlCommand("SELECT bookid, bookname, author, price, tax, totalprice FROM tblbookmaster WHERE bookid LIKE @id", conn)
            cmd.Parameters.AddWithValue("@id", "%" & sender.tag.ToString() & "%")
            dr = cmd.ExecuteReader()
            While dr.Read()
                DataGridView1.Rows.Add(DataGridView1.Rows.Count + 1, dr("bookid"), dr("bookname"), dr("author"), dr("price"), dr("tax"), dr("totalprice"))
            End While
            dr.Close()
        Catch ex As Exception
            MsgBox("Error loading book: " & ex.Message)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub

    Public Sub Load_Books()
        Try
            FlowLayoutPanel1.AutoScroll = True
            FlowLayoutPanel1.Controls.Clear()
            If conn.State = ConnectionState.Open Then conn.Close()
            conn.Open()
            cmd = New MySqlCommand("SELECT img, bookid, bookname, author, price, tax, totalprice, soldcount FROM tblbookmaster", conn)
            dr = cmd.ExecuteReader()
            While dr.Read()
                Load_controls()
            End While
            dr.Close()
        Catch ex As Exception
            MsgBox("Error loading books: " & ex.Message)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Total()
        lblTime.Text = Date.Now.ToString("hh:mm:ss tt")
    End Sub

    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
        Try
            FlowLayoutPanel1.AutoScroll = True
            FlowLayoutPanel1.Controls.Clear()
            If conn.State = ConnectionState.Open Then conn.Close()
            conn.Open()
            cmd = New MySqlCommand("SELECT img, bookid, bookname, author, price, tax, totalprice, soldcount FROM tblbookmaster WHERE bookid LIKE @search OR bookname LIKE @search", conn)
            cmd.Parameters.AddWithValue("@search", "%" & txtSearch.Text & "%")
            dr = cmd.ExecuteReader()
            While dr.Read()
                Load_controls()
            End While
            dr.Close()
        Catch ex As Exception
            MsgBox("Error during search: " & ex.Message)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub

    Private Sub btnPay_Click(sender As Object, e As EventArgs) Handles btnPay.Click
        If Val(txtEnteramount.Text) < Val(lblGrandTotal.Text) Then
            MsgBox("Insufficient amount entered.", vbExclamation)
            Return
        End If

        Dim grandTotal As Double = 0
        For j As Integer = 0 To DataGridView1.Rows.Count - 1
            grandTotal += Val(DataGridView1.Rows(j).Cells(6).Value)
        Next

        receivedAmount = Val(txtEnteramount.Text)
        change = receivedAmount - grandTotal

        Try
            If conn.State = ConnectionState.Open Then conn.Close()
            conn.Open()

            cmd = New MySqlCommand("INSERT INTO tblbookinventory 
            (transno, transdate, transmonth, bookid, bookname, author, price, tax, totalprice, grandtotal)
            VALUES (@transno, @transdate, @transmonth, @bookid, @bookname, @author, @price, @tax, @totalprice, @grandtotal)", conn)

            Dim successCount As Integer = 0
            For j As Integer = 0 To DataGridView1.Rows.Count - 1
                cmd.Parameters.Clear()
                cmd.Parameters.AddWithValue("@transno", lblTransactionNo.Text)
                cmd.Parameters.AddWithValue("@transdate", Date.Now.ToString("yyyy-MM-dd"))
                cmd.Parameters.AddWithValue("@transmonth", Date.Now.ToString("MM"))
                cmd.Parameters.AddWithValue("@bookid", DataGridView1.Rows(j).Cells(1).Value)
                cmd.Parameters.AddWithValue("@bookname", DataGridView1.Rows(j).Cells(2).Value)
                cmd.Parameters.AddWithValue("@author", DataGridView1.Rows(j).Cells(3).Value)
                cmd.Parameters.AddWithValue("@price", DataGridView1.Rows(j).Cells(4).Value)
                cmd.Parameters.AddWithValue("@tax", DataGridView1.Rows(j).Cells(5).Value)
                cmd.Parameters.AddWithValue("@totalprice", DataGridView1.Rows(j).Cells(6).Value)

                If j = 0 Then
                    cmd.Parameters.AddWithValue("@grandtotal", grandTotal)
                Else
                    cmd.Parameters.AddWithValue("@grandtotal", 0)
                End If

                successCount += cmd.ExecuteNonQuery()
            Next

            If successCount > 0 Then
                MsgBox("Transaction Saved Successfully!", vbInformation)
            End If

        Catch ex As Exception
            MsgBox("Error during payment: " & ex.Message)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try

        Build_Receipt(grandTotal)
        PrintPreviewDialog1.Document = PrintDocument1
        PrintPreviewDialog1.ShowDialog()

        update_bookstock()
        clear()
    End Sub
    Sub Build_Receipt(ByVal grandTotal As Double)
        Dim sb As New System.Text.StringBuilder()
        Dim receiptWidth As Integer = 35 ' Adjust receipt width as needed
        sb.AppendLine("       HEMMS BOOKSHOP")
        sb.AppendLine("  Kitengela | Tel: 0796157265")
        sb.AppendLine(New String("="c, receiptWidth))
        sb.AppendLine("Date: " & Date.Now.ToString("dd/MM/yyyy") & "  Time: " & Date.Now.ToString("hh:mm tt"))
        sb.AppendLine("Transaction #: " & lblTransactionNo.Text)
        sb.AppendLine(New String("-"c, receiptWidth))

        ' Column headers (will be drawn bold in PrintPage)
        sb.AppendLine("Book Name".PadRight(20) & "Qty".PadLeft(5) & "Price".PadLeft(10))
        sb.AppendLine(New String("-"c, receiptWidth))

        ' Dictionary to hold items and their totals
        Dim items As New Dictionary(Of String, (Qty As Integer, UnitPrice As Decimal))

        ' Group items first
        For Each row As DataGridViewRow In DataGridView1.Rows
            If row.IsNewRow Then Continue For

            Dim bookName As String = row.Cells(2).Value.ToString()
            Dim price As Decimal = CDec(row.Cells(6).Value) ' unit price

            If items.ContainsKey(bookName) Then
                items(bookName) = (items(bookName).Qty + 1, price)
            Else
                items(bookName) = (1, price)
            End If
        Next

        ' Print grouped items
        For Each kvp In items
            Dim bookName As String = kvp.Key
            Dim qty As Integer = kvp.Value.Qty
            Dim unitPrice As Decimal = kvp.Value.UnitPrice
            Dim totalPrice As Decimal = qty * unitPrice
            Dim priceStr As String = Format(totalPrice, "#,##0.00")

            ' First line: book name
            sb.AppendLine(bookName)

            ' Second line: qty + price aligned under headers
            sb.AppendLine("".PadRight(20) & qty.ToString().PadLeft(5) & priceStr.PadLeft(10))
        Next

        sb.AppendLine(New String("-"c, receiptWidth))
        sb.AppendLine("TOTAL:".PadRight(20) & ("Ksh " & Format(CDec(grandTotal), "#,##0.00")).PadLeft(15))
        sb.AppendLine("Cash:".PadRight(20) & ("Ksh " & Format(CDec(receivedAmount), "#,##0.00")).PadLeft(15))
        sb.AppendLine("Change:".PadRight(20) & ("Ksh " & Format(CDec(change), "#,##0.00")).PadLeft(15))
        sb.AppendLine(New String("-"c, receiptWidth))
        sb.AppendLine("Served by: " & cashierName)
        sb.AppendLine("Thank you and welcome again!")
        sb.AppendLine(New String("="c, receiptWidth))

        receiptContent = sb.ToString()
    End Sub

    Private Function SplitText(ByVal text As String, ByVal maxLineLength As Integer) As List(Of String)
        Dim result As New List(Of String)
        Dim start As Integer = 0

        While start < text.Length
            Dim length As Integer = Math.Min(maxLineLength, text.Length - start)
            result.Add(text.Substring(start, length))
            start += length
        End While
        Return result
    End Function
    Private Sub PrintDocument1_PrintPage(sender As Object, e As Printing.PrintPageEventArgs) Handles PrintDocument1.PrintPage
        Dim fontRegular As New Font("Courier New", 10, FontStyle.Regular)
        Dim fontBold As New Font("Courier New", 10, FontStyle.Bold)

        Dim yPos As Single = 20
        Dim leftMargin As Single = 20

        Dim lines() As String = receiptContent.Split(Environment.NewLine)

        For i As Integer = 0 To lines.Length - 1
            Dim line As String = lines(i).Trim()

            ' Bold conditions: Shop header + Column headers + Totals
            If line.StartsWith("HEMMS BOOKSHOP") OrElse
           line.StartsWith("Kitengela") OrElse
           line.StartsWith("Book Name") OrElse
           line.StartsWith("TOTAL:") OrElse
           line.StartsWith("Cash:") OrElse
           line.StartsWith("Change:") Then

                e.Graphics.DrawString(lines(i), fontBold, Brushes.Black, leftMargin, yPos)
            Else
                e.Graphics.DrawString(lines(i), fontRegular, Brushes.Black, leftMargin, yPos)
            End If

            yPos += fontRegular.GetHeight(e.Graphics)
        Next
    End Sub


    Sub update_bookstock()
        Try
            If conn.State = ConnectionState.Open Then conn.Close()
            conn.Open()
            cmd = New MySqlCommand("UPDATE tblbookmaster SET soldcount = soldcount + 1 WHERE bookid = @bookid", conn)
            For j As Integer = 0 To DataGridView1.Rows.Count - 1
                cmd.Parameters.Clear()
                cmd.Parameters.AddWithValue("@bookid", DataGridView1.Rows(j).Cells(1).Value)
                i = cmd.ExecuteNonQuery()
            Next
        Catch ex As Exception
            MsgBox("Error updating stock: " & ex.Message)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub

    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        clear()
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Hide()
        frmLogin.Show()
    End Sub
    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        frmCancel.ShowDialog()
    End Sub
    Private Sub btnReport_Click(sender As Object, e As EventArgs) Handles btnReport.Click
        frmReport.ShowDialog()
    End Sub
    Private Sub clear()
        ' Clear the DataGridView (cart items)
        DataGridView1.Rows.Clear()

        ' Reset totals and amounts
        lblGrandTotal.Text = "0.00"
        txtEnteramount.Clear()
        receivedAmount = 0
        change = 0

        ' Generate a fresh transaction number
        Auto_genrateTransNo()
    End Sub
End Class
