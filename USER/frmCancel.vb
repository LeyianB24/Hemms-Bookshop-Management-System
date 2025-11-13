Imports MySql.Data.MySqlClient

Public Class frmCancel
    Private Sub frmCancel_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dbconn()
        Load_Transaction()
    End Sub

    Sub Load_Transaction()
        DataGridView1.Rows.Clear()
        Try
            If conn.State = ConnectionState.Open Then conn.Close()
            conn.Open()

            ' Corrected SQL to properly group by transno and calculate grandtotal
            Dim query As String = "SELECT transno, transdate, SUM(totalprice) AS grandtotal " &
                                  "FROM tblbookinventory " &
                                  "GROUP BY transno, transdate " &
                                  "ORDER BY transdate DESC"

            cmd = New MySqlCommand(query, conn)
            dr = cmd.ExecuteReader()

            While dr.Read()
                Dim transDateStr As String = ""
                Try
                    If Not IsDBNull(dr("transdate")) Then
                        Dim transDate As DateTime = Convert.ToDateTime(dr("transdate"))
                        transDateStr = transDate.ToString("dd/MM/yyyy")
                    End If
                Catch ex As Exception
                    transDateStr = "Invalid Date"
                End Try

                Dim transNo As String = dr("transno").ToString()
                Dim grandTotalFormatted As String = String.Format("{0:N2}", dr("grandtotal"))

                DataGridView1.Rows.Add(DataGridView1.Rows.Count + 1, transDateStr, transNo, grandTotalFormatted)
            End While

            dr.Close()
        Catch ex As Exception
            MsgBox("Error loading transactions: " & ex.Message, vbCritical, "Load Error")
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick
        Dim colName As String = DataGridView1.Columns(e.ColumnIndex).Name
        If colName = "Column5" Then
            If MsgBox("Are You Sure You Want To Cancel This Order", vbQuestion + vbYesNo) = vbYes Then
                conn.Open()
                cmd = New MySqlCommand("DELETE FROM `tblbookinventory` WHERE `transno`=@transno", conn)
                cmd.Parameters.AddWithValue("@transno", DataGridView1.CurrentRow.Cells(2).Value)
                i = cmd.ExecuteNonQuery
                If i > 0 Then
                    MsgBox("Order Cancelled Successfully !", vbInformation, "Success")
                Else
                    MsgBox("Failed to Cancel Order !", vbExclamation, "Error")
                End If
                conn.Close()
            End If
        End If
        Load_Transaction()
        Update_BookStatus()
        frmUserMain.Load_Books()
    End Sub

    Sub Update_BookStatus()
        Try
            If conn.State = ConnectionState.Open Then conn.Close()
            conn.Open()

            ' Dictionary to hold bookid and count of how many times it appears
            Dim bookCounts As New Dictionary(Of String, Integer)

            ' Get the transno of the selected transaction
            Dim selectedTransNo As String = DataGridView1.CurrentRow.Cells(2).Value.ToString()

            ' Fetch all bookids in the cancelled transaction
            cmd = New MySqlCommand("SELECT bookid FROM tblbookinventory WHERE transno = @transno", conn)
            cmd.Parameters.AddWithValue("@transno", selectedTransNo)
            dr = cmd.ExecuteReader()

            While dr.Read()
                Dim bookid As String = dr("bookid").ToString()
                If bookCounts.ContainsKey(bookid) Then
                    bookCounts(bookid) += 1
                Else
                    bookCounts.Add(bookid, 1)
                End If
            End While
            dr.Close()

            ' Now update soldcount in tblbookmaster for each bookid
            For Each kvp As KeyValuePair(Of String, Integer) In bookCounts
                Dim updateCmd As New MySqlCommand("UPDATE tblbookmaster SET soldcount = GREATEST(soldcount - @qty, 0) WHERE bookid = @bookid", conn)
                updateCmd.Parameters.AddWithValue("@qty", kvp.Value)
                updateCmd.Parameters.AddWithValue("@bookid", kvp.Key)
                updateCmd.ExecuteNonQuery()
            Next

        Catch ex As Exception
            MsgBox("Error updating book sold count: " & ex.Message)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub


    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Hide()
    End Sub
End Class
