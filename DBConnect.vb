Imports System.Data.SqlClient
Imports System.Configuration

Public Class DBConnect
    Public Shared Function GetConnection() As SqlConnection
        Dim connStr As String =
            ConfigurationManager.ConnectionStrings("QLCuaHang").ConnectionString
        Return New SqlConnection(connStr)
    End Function
End Class
