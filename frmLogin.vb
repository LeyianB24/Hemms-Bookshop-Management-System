Imports MySql.Data.MySqlClient

Public Class frmLogin
    Private Sub frmLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dbconn()
    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        ' Validate input
        If txtUsername.Text = "" Or txtPassword.Text = "" Then
            MessageBox.Show("Please enter both username and password.", "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            ' Ensure connection is closed before opening
            If conn.State = ConnectionState.Open Then conn.Close()
            conn.Open()

            ' Query to check both username and password
            cmd = New MySqlCommand("SELECT * FROM `tbluser` WHERE `username`=@username AND `password`=@password", conn)
            cmd.Parameters.Clear()
            cmd.Parameters.AddWithValue("@username", txtUsername.Text)
            cmd.Parameters.AddWithValue("@password", txtPassword.Text)

            dr = cmd.ExecuteReader()

            If dr.Read() Then
                ' Extract user info
                Dim name As String = dr("name").ToString()
                Dim role As String = dr("role").ToString().ToUpper()

                MsgBox("Welcome " & name, vbInformation, "Login Success")

                ' Close reader and connection before moving to next form
                dr.Close()
                conn.Close()

                ' Hide login and show the appropriate form
                Me.Hide()

                If role = "ADMIN" Then
                    frmAdminMain.lblUserInfo.Text = "Logged in as: " & name & "   Login Time: " & Date.Now.ToString("hh:mm:ss tt")
                    frmAdminMain.Show()
                ElseIf role = "USER" Then
                    frmUserMain.lblUserMain.Text = "Logged in as: " & name & "   Login Time: " & Date.Now.ToString("hh:mm:ss tt")
                    frmUserMain.Show()
                End If
            Else
                dr.Close()
                MessageBox.Show("Invalid username or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If

        Catch ex As Exception
            MessageBox.Show("Login failed: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            ' Make sure connection is closed
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try

        ' Reset form
        txtUsername.Clear()
        txtPassword.Clear()
        txtUsername.Focus()
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        If MessageBox.Show("Are you sure you want to exit?", "Exit Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Application.Exit()
        End If
    End Sub
End Class
