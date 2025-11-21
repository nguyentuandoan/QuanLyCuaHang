Imports System.Data.SqlClient
Imports System.Data

Public Class UC_KhachHang

    Private connectionString As String = "Data Source=DESKTOP-6M3TV9P;Initial Catalog=QuanLyCuaHangTapHoa;Integrated Security=True"

    Private Sub UC_KhachHang_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData()
    End Sub

    Private Sub LoadData()
        Try
            Dim dt As New DataTable()
            Using conn As New SqlConnection(connectionString)
                Using da As New SqlDataAdapter("SELECT * FROM KhachHang", conn)
                    da.Fill(dt)
                End Using
            End Using
            dgvKhachHang.DataSource = dt
        Catch ex As Exception
            MessageBox.Show("Lỗi khi tải dữ liệu: " & ex.Message)
        End Try
    End Sub

    Private Sub dgvKhachHang_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvKhachHang.CellClick
        If e.RowIndex >= 0 Then
            txtMaKH.Text = dgvKhachHang.Rows(e.RowIndex).Cells("MaKH").Value.ToString()
            txtTenKH.Text = dgvKhachHang.Rows(e.RowIndex).Cells("TenKH").Value.ToString()
        End If
    End Sub

    Private Sub btnThem_Click(sender As Object, e As EventArgs) Handles btnThem.Click
        Dim maKH As String = txtMaKH.Text
        Dim tenKH As String = txtTenKH.Text

        If String.IsNullOrWhiteSpace(maKH) OrElse String.IsNullOrWhiteSpace(tenKH) Then
            MessageBox.Show("Vui lòng nhập đầy đủ mã và tên.")
            Return
        End If

        Dim cauLenh As String = "INSERT INTO KhachHang (MaKH, TenKH) VALUES ('" & maKH & "', N'" & tenKH & "')"

        Try
            Using conn As New SqlConnection(connectionString)
                Using cmd As New SqlCommand(cauLenh, conn)
                    conn.Open()
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            MessageBox.Show("Thêm thành công!")
            LoadData()
        Catch ex As Exception
            MessageBox.Show("Lỗi khi thêm: " & ex.Message)
        End Try
    End Sub

    Private Sub btnSua_Click(sender As Object, e As EventArgs) Handles btnSua.Click
        Dim maKH As String = txtMaKH.Text
        Dim tenKH As String = txtTenKH.Text
        Dim cauLenh As String = "UPDATE KhachHang SET TenKH = N'" & tenKH & "' WHERE MaKH = '" & maKH & "'"
        Using conn As New SqlConnection(connectionString)
            Using cmd As New SqlCommand(cauLenh, conn)
                conn.Open()
                cmd.ExecuteNonQuery()
            End Using
        End Using
        MessageBox.Show("Sửa thành công!")
        LoadData()
    End Sub

    Private Sub btnXoa_Click(sender As Object, e As EventArgs) Handles btnXoa.Click
        Dim maKH As String = txtMaKH.Text
        Dim cauLenh As String = "DELETE FROM KhachHang WHERE MaKH = '" & maKH & "'"
        Using conn As New SqlConnection(connectionString)
            Using cmd As New SqlCommand(cauLenh, conn)
                conn.Open()
                cmd.ExecuteNonQuery()
            End Using
        End Using
        MessageBox.Show("Xóa thành công!")
        LoadData()
    End Sub

    Private Sub btnLamMoi_Click(sender As Object, e As EventArgs) Handles btnLamMoi.Click
        txtMaKH.Clear()
        txtTenKH.Clear()
        dgvKhachHang.ClearSelection()
    End Sub

End Class