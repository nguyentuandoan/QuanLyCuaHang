Imports System.Data.SqlClient
Imports System.Data

Public Class DBConnect
    ' Chuỗi kết nối tới SQL Server
    Private connectionString As String = "Data Source=DESKTOP-6M3TV9P;Initial Catalog=QuanLyCuaHangTapHoa;Integrated Security=True"

    ' Hàm lấy DataTable từ câu lệnh SQL
    Public Function GetDataTable(query As String) As DataTable
        Dim dt As New DataTable()
        Using conn As New SqlConnection(connectionString)
            conn.Open()
            Using cmd As New SqlCommand(query, conn)
                Using da As New SqlDataAdapter(cmd)
                    da.Fill(dt)
                End Using
            End Using
        End Using
        Return dt
    End Function

    ' Hàm thực thi câu lệnh INSERT/UPDATE/DELETE
    Public Function ExecuteNonQuery(query As String) As Integer
        Using conn As New SqlConnection(connectionString)
            conn.Open()
            Using cmd As New SqlCommand(query, conn)
                Return cmd.ExecuteNonQuery()
            End Using
        End Using
    End Function
End Class
