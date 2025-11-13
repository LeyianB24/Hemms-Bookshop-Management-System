Imports MySql.Data.MySqlClient
Public Class frmManageUsers
    Private Sub frmManageUsers_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dbconn()
    End Sub
    Public Sub clear()
        txtName.Clear()
        txtPassword.Clear()
        txtUserName.Clear()
        cmbRole.SelectedIndex = -1

    End Sub
    Private Sub btnRegister_Click(sender As Object, e As EventArgs) Handles btnRegister.Click
        Try
            conn.Open()
            cmd = New MySqlCommand("Insert INTO `tbluser`(`name`, `username`, `password`, `role`) VALUES (@name,@username,@password,@role)", conn)
            cmd.Parameters.Clear()
            cmd.Parameters.AddWithValue("@name", txtName.Text)
            cmd.Parameters.AddWithValue("@username", txtUserName.Text)
            cmd.Parameters.AddWithValue("@password", txtPassword.Text)
            cmd.Parameters.AddWithValue("@role", cmbRole.Text)
            i = cmd.ExecuteNonQuery()
            If i > 0 Then
                MessageBox.Show("User Registered Successfully !", "Hemms Bookshop", MessageBoxButtons.OK, MessageBoxIcon.Information)

            Else
                MessageBox.Show("User Registration Failed !", "Hemms Bookshop", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        conn.Close()
        clear()

    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        clear()
        Me.Close()
    End Sub
End Class
