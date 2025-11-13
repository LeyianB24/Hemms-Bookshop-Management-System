Imports System.Windows.Forms.DataVisualization.Charting
Imports MySql.Data.MySqlClient

Public Class frmSalesReport

    ' MySQL connection
    Dim conn As New MySqlConnection("server=localhost;user=root;password=;database=hemms_bookshop")

    Private Sub frmSalesReport_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cmbReportType.Items.Clear()
        cmbReportType.Items.Add("Daily")
        cmbReportType.Items.Add("Monthly")
        cmbReportType.Items.Add("Annual")
        cmbReportType.SelectedIndex = 0 ' Optional: selects the first item by default
    End Sub


    Private Sub cmbReportType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbReportType.SelectedIndexChanged
        Select Case cmbReportType.Text
            Case "Daily"
                LoadDailySales()
            Case "Monthly"
                LoadMonthlySales()
            Case "Annual"
                LoadAnnualSales()
        End Select
    End Sub

    Private Sub LoadDailySales()
        Try
            conn.Open()
            Dim cmd As New MySqlCommand("SELECT DATE(transdate) AS day, SUM(totalprice) AS total FROM tblbookinventory WHERE MONTH(transdate)=MONTH(CURDATE()) AND YEAR(transdate)=YEAR(CURDATE()) GROUP BY day ORDER BY day", conn)
            Dim reader As MySqlDataReader = cmd.ExecuteReader()

            PrepareChart("Daily Sales")

            While reader.Read()
                ChartSales.Series("Sales").Points.AddXY(CDate(reader("day")).ToString("dd MMM"), reader("total"))
            End While
        Catch ex As Exception
            MessageBox.Show("Error loading daily sales: " & ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub

    Private Sub LoadMonthlySales()
        Try
            conn.Open()
            Dim cmd As New MySqlCommand("SELECT MONTHNAME(transdate) AS month, SUM(totalprice) AS total FROM tblbookinventory WHERE YEAR(transdate)=YEAR(CURDATE()) GROUP BY MONTH(transdate) ORDER BY MONTH(transdate)", conn)
            Dim reader As MySqlDataReader = cmd.ExecuteReader()

            PrepareChart("Monthly Sales")

            While reader.Read()
                ChartSales.Series("Sales").Points.AddXY(reader("month").ToString(), reader("total"))
            End While
        Catch ex As Exception
            MessageBox.Show("Error loading monthly sales: " & ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub

    Private Sub LoadAnnualSales()
        Try
            conn.Open()
            Dim cmd As New MySqlCommand("SELECT YEAR(transdate) AS year, SUM(totalprice) AS total FROM tblbookinventory GROUP BY year ORDER BY year", conn)
            Dim reader As MySqlDataReader = cmd.ExecuteReader()

            PrepareChart("Annual Sales")

            While reader.Read()
                ChartSales.Series("Sales").Points.AddXY(reader("year").ToString(), reader("total"))
            End While
        Catch ex As Exception
            MessageBox.Show("Error loading annual sales: " & ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub

    Private Sub PrepareChart(title As String)
        ' Reset chart
        ChartSales.Series.Clear()
        ChartSales.Titles.Clear()

        Dim series As New Series("Sales")
        series.ChartType = SeriesChartType.Column
        series.Color = Color.DarkGoldenrod ' Appealing blue
        series.BorderWidth = 1
        series.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        series.SetCustomProperty("PointWidth", "0.5") ' Use this in VB.NET

        ' Add series
        ChartSales.Series.Add(series)

        ' Set title
        ChartSales.Titles.Add(title)
        With ChartSales.Titles(0)
            .Font = New Font("Segoe UI", 14, FontStyle.Bold)
            .ForeColor = Color.DarkSlateGray
        End With

        ' Axis styling
        With ChartSales.ChartAreas(0)
            .AxisX.Title = "Date / Month / Year"
            .AxisY.Title = "Sales (KES)"
            .AxisX.TitleFont = New Font("Segoe UI", 10, FontStyle.Bold)
            .AxisY.TitleFont = New Font("Segoe UI", 10, FontStyle.Bold)
            .AxisX.LabelStyle.Font = New Font("Segoe UI", 9)
            .AxisY.LabelStyle.Font = New Font("Segoe UI", 9)
            .AxisX.MajorGrid.LineColor = Color.LightGray
            .AxisY.MajorGrid.LineColor = Color.LightGray
            .BackColor = Color.WhiteSmoke
        End With
    End Sub


    Private Sub FormatChart()
        ChartSales.BackColor = Color.White
        ChartSales.Legends.Clear()
        ChartSales.ChartAreas(0).BackColor = Color.White
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub
End Class
