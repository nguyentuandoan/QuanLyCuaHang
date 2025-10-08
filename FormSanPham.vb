
Imports System.Data.SqlClient

    Public Class FormSanPham
        Dim conn As SqlConnection
        Dim da As SqlDataAdapter
        Dim dt As DataTable

        Private Sub FormSanPham_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            conn = New SqlConnection("Data Source=DESKTOP-6M3TV9P;Initial Catalog=QuanLyCuaHangTapHoa;Integrated Security=True")
            LoadData()
        End Sub

        Private Sub LoadData()
            da = New SqlDataAdapter("SELECT * FROM SanPham", conn)
            dt = New DataTable()
            da.Fill(dt)
            dgvSanPham.DataSource = dt
        End Sub
End Class