Imports MySql.Data.MySqlClient
Imports System.Windows.Forms.DataVisualization.Charting
Imports System.IO

Public Class frmAdminMain
    ' Slideshow variables
    Private bookImages As New List(Of Image)
    Private bookImageIndex As Integer = 0
    Private bookImageTimer As New Timer()

    Private Sub frmAdminMain_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dbconn()
        Get_Dashboard()
        LoadDailySalesLineGraph()
        Timer1.Start()

        ' Load book images and start slideshow
        LoadBookImages()
        AddHandler bookImageTimer.Tick, AddressOf ShowNextBookImage
        bookImageTimer.Interval = 3000 ' every 3 seconds

        If bookImages.Count > 0 Then
            PictureBox2.Image = bookImages(0)
            PictureBox2.SizeMode = PictureBoxSizeMode.StretchImage
            bookImageTimer.Start()
        End If
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        lblTime.Text = Date.Now.ToString("hh:mm:ss tt")
        lblDate.Text = Date.Now.ToString("dddd, d MMMM yyyy")
    End Sub


    Public Sub Get_Dashboard()
        Try
            ' Today's Total Sales
            If conn.State = ConnectionState.Open Then conn.Close()
            conn.Open()
            cmd = New MySqlCommand("SELECT SUM(`totalprice`) FROM `tblbookinventory` WHERE DATE(`transdate`) = CURDATE()", conn)
            Dim todaySales = cmd.ExecuteScalar()
            lblTodaySales.Text = If(IsDBNull(todaySales), "0.00", Format(CDec(todaySales), "#,##0.00"))
            conn.Close()

            ' Today's Number of Transactions
            conn.Open()
            cmd = New MySqlCommand("SELECT COUNT(`bookid`) FROM `tblbookinventory` WHERE DATE(`transdate`) = CURDATE()", conn)
            Dim countToday = cmd.ExecuteScalar()
            lblNoofTodaySales.Text = If(IsDBNull(countToday), "0", countToday.ToString())
            conn.Close()

            ' Current Month Total Sales
            conn.Open()
            cmd = New MySqlCommand("SELECT SUM(`totalprice`) FROM `tblbookinventory` WHERE MONTH(`transdate`) = MONTH(CURDATE()) AND YEAR(`transdate`) = YEAR(CURDATE())", conn)
            Dim monthSales = cmd.ExecuteScalar()
            lblCurrentMonthSale.Text = If(IsDBNull(monthSales), "0.00", Format(CDec(monthSales), "#,##0.00"))
            conn.Close()

            ' Current Month Number of Transactions
            conn.Open()
            cmd = New MySqlCommand("SELECT COUNT(`bookid`) FROM `tblbookinventory` WHERE MONTH(`transdate`) = MONTH(CURDATE()) AND YEAR(`transdate`) = YEAR(CURDATE())", conn)
            Dim countMonth = cmd.ExecuteScalar()
            lblNoOfMonthlySales.Text = If(IsDBNull(countMonth), "0", countMonth.ToString())
            conn.Close()

            ' ==== FIXED SECTION START ====

            ' Annual Total Sales
            conn.Open()
            cmd = New MySqlCommand("SELECT SUM(`totalprice`) FROM `tblbookinventory` WHERE YEAR(`transdate`) = YEAR(CURDATE())", conn)
            Dim annualSales = cmd.ExecuteScalar()
            lblAnnualSale.Text = If(IsDBNull(annualSales), "0.00", Format(CDec(annualSales), "#,##0.00"))
            conn.Close()

            ' Annual Number of Transactions
            conn.Open()
            cmd = New MySqlCommand("SELECT COUNT(`bookid`) FROM `tblbookinventory` WHERE YEAR(`transdate`) = YEAR(CURDATE())", conn)
            Dim countYear = cmd.ExecuteScalar()
            lblNoofAnnualSales.Text = If(IsDBNull(countYear), "0", countYear.ToString())
            conn.Close()

            ' ==== FIXED SECTION END ====

            ' Total Books
            conn.Open()
            cmd = New MySqlCommand("SELECT COUNT(`bookid`) FROM `tblbookmaster`", conn)
            Dim bookCount = cmd.ExecuteScalar()
            lblTotalBooks.Text = If(IsDBNull(bookCount), "0", bookCount.ToString())
            conn.Close()

            ' Total Users
            conn.Open()
            cmd = New MySqlCommand("SELECT COUNT(`name`) FROM `tbluser`", conn)
            Dim userCount = cmd.ExecuteScalar()
            lblTotalUsers.Text = If(IsDBNull(userCount), "0", userCount.ToString())
            conn.Close()

            ' Best Selling Book
            conn.Open()
            cmd = New MySqlCommand("SELECT `bookname` FROM `tblbookmaster` ORDER BY `soldcount` DESC LIMIT 1", conn)
            Dim bestSeller = cmd.ExecuteScalar()
            lblBestSeller.Text = If(IsDBNull(bestSeller), "N/A", bestSeller.ToString())
            conn.Close()


        Catch ex As Exception
            MsgBox("Error loading dashboard: " & ex.Message, vbCritical, "Dashboard Error")
        End Try
    End Sub
    Private Sub btnManageUsers_Click(sender As Object, e As EventArgs) Handles btnManageUsers.Click
        frmManageUser.ShowDialog()
        Get_Dashboard()
    End Sub

    Private Sub btnManageBooks_Click(sender As Object, e As EventArgs) Handles btnManageBooks.Click
        frmManageBooks.ShowDialog()
        Get_Dashboard()
    End Sub

    Private Sub btnReports_Click(sender As Object, e As EventArgs) Handles btnReports.Click
        frmReport.ShowDialog()
    End Sub

    Private Sub btnExit_Click_1(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
        frmLogin.Show()
    End Sub

    Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
        ' Optional click handler
    End Sub

    ' === Slideshow Code ===

    Private Sub LoadBookImages()
        bookImages.Clear()

        Try
            If conn.State = ConnectionState.Open Then conn.Close()
            conn.Open()
            cmd = New MySqlCommand("SELECT img FROM tblbookmaster WHERE img IS NOT NULL", conn)
            dr = cmd.ExecuteReader()

            While dr.Read()
                If Not IsDBNull(dr("img")) Then
                    Dim imgData As Byte() = CType(dr("img"), Byte())
                    Using ms As New MemoryStream(imgData)
                        bookImages.Add(Image.FromStream(ms))
                    End Using
                End If
            End While

            conn.Close()
        Catch ex As Exception
            MsgBox("Error loading images: " & ex.Message, vbCritical)
        End Try
    End Sub

    Private Sub ShowNextBookImage(sender As Object, e As EventArgs)
        If bookImages.Count = 0 Then Exit Sub

        bookImageIndex = (bookImageIndex + 1) Mod bookImages.Count
        PictureBox2.Image = bookImages(bookImageIndex)
        PictureBox2.SizeMode = PictureBoxSizeMode.Zoom
    End Sub

    Private Sub btnSales_Click(sender As Object, e As EventArgs) Handles btnSales.Click
        frmSalesReport.ShowDialog()
        Get_Dashboard()
    End Sub
    Private Sub LoadDailySalesLineGraph()
        Try
            conn.Open()
            Dim cmd As New MySqlCommand("SELECT DATE(transdate) AS day, SUM(totalprice) AS total FROM tblbookinventory WHERE MONTH(transdate)=MONTH(CURDATE()) AND YEAR(transdate)=YEAR(CURDATE()) GROUP BY day ORDER BY day", conn)
            Dim reader As MySqlDataReader = cmd.ExecuteReader()

            ' Clear and style chart
            Chart1.Series.Clear()
            Chart1.Titles.Clear()
            Chart1.Legends.Clear()

            Dim series As New Series("Daily Sales")
            With series
                .ChartType = SeriesChartType.Line ' smoother line
                .Color = Color.SpringGreen
                .BorderWidth = 2
                .IsValueShownAsLabel = True
                .Font = New Font("Segoe UI", 7, FontStyle.Bold)
                .MarkerStyle = MarkerStyle.Diamond
                .MarkerSize = 6
                .MarkerColor = Color.DarkRed
            End With

            Chart1.Series.Add(series)

            ' Chart title
            Dim title As New Title("📈 Daily Sales Trend", Docking.Top, New Font("Segoe UI", 10, FontStyle.Bold), Color.DarkSlateGray)
            Chart1.Titles.Add(title)

            ' Axis formatting
            With Chart1.ChartAreas(0)
                .BackColor = Color.White
                .AxisX.Title = "Date"
                .AxisY.Title = "Sales (KES)"
                .AxisX.TitleFont = New Font("Segoe UI", 8, FontStyle.Bold)
                .AxisY.TitleFont = New Font("Segoe UI", 8, FontStyle.Bold)
                .AxisX.LabelStyle.Angle = -65
                .AxisX.Interval = 1
                .AxisX.MajorGrid.LineColor = Color.LightGray
                .AxisY.MajorGrid.LineColor = Color.LightGray
                .ShadowColor = Color.LightGray
                .ShadowOffset = 2
            End With

            ' Add points
            While reader.Read()
                series.Points.AddXY(CDate(reader("day")).ToString("dd MMM"), reader("total"))
            End While

        Catch ex As Exception
            MessageBox.Show("Error loading daily sales: " & ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub


End Class
