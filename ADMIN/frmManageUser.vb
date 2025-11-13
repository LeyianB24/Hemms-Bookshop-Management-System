Imports MySql.Data.MySqlClient

Public Class frmManageUser

    Private Sub frmManageUser_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dbconn()
        DataGridView1.RowTemplate.Height = 30
        Load_Users()
    End Sub

    Public Sub clear()
        txtName.Clear()
        txtUserName.Clear()
        txtPassword.Clear()
        cboRole.SelectedIndex = -1
    End Sub

    Private Sub btnRegister_Click(sender As Object, e As EventArgs) Handles btnRegister.Click
        If txtName.Text = "" Or txtUserName.Text = "" Or txtPassword.Text = "" Or cboRole.Text = "" Then
            MessageBox.Show("Please fill in all fields.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            If conn.State = ConnectionState.Open Then conn.Close()
            conn.Open()

            cmd = New MySqlCommand("INSERT INTO `tbluser`(`name`, `username`, `password`, `role`) VALUES (@name, @username, @password, @role)", conn)
            cmd.Parameters.Clear()
            cmd.Parameters.AddWithValue("@name", txtName.Text.Trim())
            cmd.Parameters.AddWithValue("@username", txtUserName.Text.Trim())
            cmd.Parameters.AddWithValue("@password", txtPassword.Text.Trim())
            cmd.Parameters.AddWithValue("@role", cboRole.Text.Trim())

            i = cmd.ExecuteNonQuery()

            If i > 0 Then
                MessageBox.Show("New user registered successfully!", "HEMMS BOOKSHOP", MessageBoxButtons.OK, MessageBoxIcon.Information)
                clear()
                Load_Users() ' <-- Add this line to refresh the DataGridView
            Else
                MessageBox.Show("User registration failed.", "HEMMS BOOKSHOP", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If

        Catch ex As Exception
            MsgBox("Error: " & ex.Message, vbCritical, "Database Error")

        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub


    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        clear()

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Me.Close()
    End Sub

    Public Sub Load_Users()
        DataGridView1.Rows.Clear()
        Try
            If conn.State = ConnectionState.Open Then conn.Close()
            conn.Open()
            cmd = New MySqlCommand("SELECT `ID`, `name`, `username`, `password`, `role` FROM `tbluser`", conn)
            dr = cmd.ExecuteReader()
            While dr.Read()
                DataGridView1.Rows.Add(DataGridView1.Rows.Count + 1, dr("ID"), dr("name"), dr("username"), dr("password"),
                                        dr("role"))
            End While
            dr.Close()
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick
        Dim colName As String = DataGridView1.Columns(e.ColumnIndex).Name

        If colName = "Column6" Then ' This should be your Delete Button Column name
            If MsgBox("Are You Sure You Want To Delete User?", vbQuestion + vbYesNo) = vbYes Then
                Try
                    If conn.State = ConnectionState.Open Then conn.Close()
                    conn.Open()

                    ' Delete using username (safer than name)
                    cmd = New MySqlCommand("DELETE FROM `tbluser` WHERE `ID`=@ID", conn)
                    cmd.Parameters.AddWithValue("@ID", DataGridView1.CurrentRow.Cells(1).Value)
                    i = cmd.ExecuteNonQuery

                    If i > 0 Then
                        MsgBox("User Deleted Successfully!", vbInformation, "Success")
                        Load_Users()
                    Else
                        MsgBox("Failed to Delete User!", vbExclamation, "Error")
                    End If
                Catch ex As Exception
                    MsgBox("Error: " & ex.Message, vbCritical)
                Finally
                    If conn.State = ConnectionState.Open Then conn.Close()
                End Try
            End If
        End If
    End Sub
End Class
