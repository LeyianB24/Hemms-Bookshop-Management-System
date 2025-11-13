Imports MySql.Data.MySqlClient
Imports System.IO

Public Class frmManageBooks
    Private Sub frmManageBooks_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dbconn()
        DataGridView1.RowTemplate.Height = 30
        Load_Books()
        Auto_bookid()
    End Sub

    Public Sub Load_Books()
        DataGridView1.Rows.Clear()
        Try
            If conn.State = ConnectionState.Open Then conn.Close()
            conn.Open()
            cmd = New MySqlCommand("SELECT `bookid`, `bookname`, `author`, `price`, `tax`, `totalprice` FROM `tblbookmaster`", conn)
            dr = cmd.ExecuteReader()
            While dr.Read()
                DataGridView1.Rows.Add(DataGridView1.Rows.Count + 1, dr("bookid"), dr("bookname"), dr("author"),
                                        CDec(dr("price")).ToString("0.00"), dr("tax"), CDec(dr("totalprice")).ToString("0.00"))
            End While
            dr.Close()
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub

    Public Sub clear()
        picBookImage.Image = Nothing
        txtBookName.Clear()
        txtAuthor.Clear()
        txtBookID.Clear()
        txtPrice.Clear()
        txtTotalPrice.Clear()
        cobTax.SelectedIndex = -1
    End Sub

    Public Sub Auto_bookid()
        Try
            If conn.State = ConnectionState.Open Then conn.Close()
            conn.Open()
            cmd = New MySqlCommand("SELECT * FROM `tblbookmaster` ORDER BY id DESC", conn)
            dr = cmd.ExecuteReader()
            If dr.Read() Then
                txtBookID.Text = dr("bookid").ToString + 1
            Else
                txtBookID.Text = Date.Now.ToString("yyyy") & "0001"
            End If
            dr.Close()
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If txtBookName.Text = "" Or txtPrice.Text = "" Or txtTotalPrice.Text = "" Or txtAuthor.Text = "" Then
            MsgBox("Warning : Missing Required Field", vbExclamation)
            Return
        End If
        Try
            If conn.State = ConnectionState.Open Then conn.Close()
            conn.Open()
            cmd = New MySqlCommand("INSERT INTO `tblbookmaster`(`bookid`, `bookname`, `author`, `price`, `tax`, `totalprice`, `img`) VALUES (@bookid,@bookname,@author,@price,@tax,@totalprice,@img)", conn)
            cmd.Parameters.Clear()
            cmd.Parameters.AddWithValue("@bookid", txtBookID.Text)
            cmd.Parameters.AddWithValue("@bookname", txtBookName.Text)
            cmd.Parameters.AddWithValue("@author", txtAuthor.Text)
            cmd.Parameters.AddWithValue("@price", CDec(txtPrice.Text))
            cmd.Parameters.AddWithValue("@tax", cobTax.Text)
            cmd.Parameters.AddWithValue("@totalprice", CDec(txtTotalPrice.Text))

            Dim mstream As New MemoryStream()
            picBookImage.Image.Save(mstream, Imaging.ImageFormat.Jpeg)
            Dim picture() As Byte = mstream.ToArray()
            mstream.Close()

            cmd.Parameters.AddWithValue("@img", picture)

            i = cmd.ExecuteNonQuery()
            If i > 0 Then
                MsgBox("New Book Added Successfully!", vbInformation)
            Else
                MsgBox("New Book Adding Failed!", vbExclamation)
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
            clear()
            Auto_bookid()
            Load_Books()
        End Try
    End Sub

    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        Try
            If conn.State = ConnectionState.Open Then conn.Close()
            conn.Open()
            cmd = New MySqlCommand("UPDATE `tblbookmaster` SET `bookname`=@bookname,`author`=@author,`price`=@price,`tax`=@tax,`totalprice`=@totalprice,`img`=@img WHERE `bookid`=@bookid", conn)
            cmd.Parameters.Clear()
            cmd.Parameters.AddWithValue("@bookname", txtBookName.Text)
            cmd.Parameters.AddWithValue("@author", txtAuthor.Text)
            cmd.Parameters.AddWithValue("@price", CDec(txtPrice.Text))
            cmd.Parameters.AddWithValue("@tax", cobTax.Text)
            cmd.Parameters.AddWithValue("@totalprice", CDec(txtTotalPrice.Text))

            Dim mstream As New MemoryStream()
            picBookImage.Image.Save(mstream, Imaging.ImageFormat.Jpeg)
            Dim picture() As Byte = mstream.ToArray()
            mstream.Close()
            cmd.Parameters.AddWithValue("@img", picture)
            cmd.Parameters.AddWithValue("@bookid", txtBookID.Text)

            i = cmd.ExecuteNonQuery()
            If i > 0 Then
                MsgBox("Book Updated Successfully!", vbInformation)
            Else
                MsgBox("Book Update Failed!", vbExclamation)
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
            clear()
            Auto_bookid()
            Load_Books()
        End Try
    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        Try
            If conn.State = ConnectionState.Open Then conn.Close()
            conn.Open()
            cmd = New MySqlCommand("SELECT `bookid`, `bookname`, `author`, `price`, `tax`, `totalprice`, `img` FROM `tblbookmaster` WHERE bookid=@bookid", conn)
            cmd.Parameters.AddWithValue("@bookid", txtSearch.Text.Trim())
            dr = cmd.ExecuteReader()
            If dr.Read() Then
                txtBookID.Text = dr("bookid")
                txtBookName.Text = dr("bookname")
                txtAuthor.Text = dr("author")
                txtPrice.Text = CDec(dr("price")).ToString("0.00")
                cobTax.Text = dr("tax")
                txtTotalPrice.Text = CDec(dr("totalprice")).ToString("0.00")
                Dim bytes As Byte() = CType(dr("img"), Byte())
                Dim ms As New MemoryStream(bytes)
                picBookImage.Image = Image.FromStream(ms)
            End If
            dr.Close()
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If MsgBox("Are you sure you want to delete?", vbQuestion + vbYesNo) = vbYes Then
            Try
                If conn.State = ConnectionState.Open Then conn.Close()
                conn.Open()
                cmd = New MySqlCommand("DELETE FROM `tblbookmaster` WHERE `bookid`=@bookid", conn)
                cmd.Parameters.Clear()
                cmd.Parameters.AddWithValue("@bookid", txtBookID.Text)

                i = cmd.ExecuteNonQuery()
                If i > 0 Then
                    MsgBox("Book Deleted Successfully!", vbInformation)
                Else
                    MsgBox("Book Deletion Failed!", vbExclamation)
                End If
            Catch ex As Exception
                MsgBox(ex.Message)
            Finally
                If conn.State = ConnectionState.Open Then conn.Close()
                clear()
                Auto_bookid()
                Load_Books()
            End Try
        End If
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub picBookImage_Click(sender As Object, e As EventArgs) Handles picBookImage.Click
        Dim pop As New OpenFileDialog()
        If pop.ShowDialog() = DialogResult.OK Then
            picBookImage.Image = Image.FromFile(pop.FileName)
        End If
    End Sub

    Private Sub cobTax_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cobTax.SelectedIndexChanged
        Try
            If IsNumeric(txtPrice.Text) AndAlso IsNumeric(cobTax.Text) Then
                Dim price As Decimal = Decimal.Parse(txtPrice.Text)
                Dim tax As Decimal = Decimal.Parse(cobTax.Text)
                Dim total As Decimal = (price * tax / 100) + price
                txtTotalPrice.Text = total.ToString("0.00")
            Else
                txtTotalPrice.Text = ""
            End If
        Catch ex As Exception
            MsgBox("Please enter valid price and tax.", MsgBoxStyle.Critical, "HEMMS BOOK SHOP")
        End Try
    End Sub
End Class
