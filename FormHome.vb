Imports System.Data.SqlClient
Imports System.Configuration

Public Class FormHome

    Private Sub FormHome_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            Dim connStr As String =
                ConfigurationManager.ConnectionStrings("QuanLyCuaHangDB").ConnectionString

            Using conn As New SqlConnection(connStr)
                conn.Open()
                MessageBox.Show("Kết nối SQL thành công 🎉", "OK",
                                MessageBoxButtons.OK, MessageBoxIcon.Information)
            End Using

        Catch ex As Exception
            MessageBox.Show("Lỗi kết nối SQL: " & ex.Message)
        End Try
    End Sub


End Class
