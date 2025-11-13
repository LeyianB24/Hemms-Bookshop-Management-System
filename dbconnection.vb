Imports MySql.Data.MySqlClient

Module dbconnection
    Public conn As New MySqlConnection
    Public cmd As New MySqlCommand
    Public dr As MySqlDataReader
    Public da As New MySqlDataAdapter
    Public dt As New DataTable
    Public i As Integer
    Public result As Boolean

    Public Function dbconn() As Boolean
        Try
            If conn.State <> ConnectionState.Closed Then conn.Close()
            conn.ConnectionString = "server=localhost;username=root;password=;database=hemms_bookshop;Allow Zero Datetime=True;Convert Zero Datetime=True"

            conn.Open()
            conn.Close()
            result = True
        Catch ex As Exception
            result = False
            MsgBox("Server Not Connected! " & ex.Message, vbExclamation)
        End Try
        Return result
    End Function
End Module
