Imports System.Data.SqlClient
Imports System.Data

Public Class UC_NhanVien

    Private connectionString As String = "Data Source=DESKTOP-6M3TV9P;Initial Catalog=QuanLyCuaHangTapHoa;Integrated Security=True"

    Private Sub UC_NhanVien_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData()
    End Sub

    Private Sub LoadData()
        Try
            Dim dt As New DataTable()
            Using conn As New SqlConnection(connectionString)
                Using da As New SqlDataAdapter("SELECT * FROM NhanVien", conn)
                    da.Fill(dt)
                End Using
            End Using
            dgvNhanVien.DataSource = dt
        Catch ex As Exception
            MessageBox.Show("Lỗi khi tải dữ liệu: " & ex.Message)
        End Try
    End Sub

    Private Sub dgvNhanVien_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvNhanVien.CellClick
        If e.RowIndex >= 0 Then
            txtMaNV.Text = dgvNhanVien.Rows(e.RowIndex).Cells("MaNV").Value.ToString()
            txtTenNV.Text = dgvNhanVien.Rows(e.RowIndex).Cells("TenNV").Value.ToString()
        End If
    End Sub

    Private Sub btnThem_Click(sender As Object, e As EventArgs) Handles btnThem.Click
        Dim maNV As String = txtMaNV.Text
        Dim tenNV As String = txtTenNV.Text

        If String.IsNullOrWhiteSpace(maNV) OrElse String.IsNullOrWhiteSpace(tenNV) Then
            MessageBox.Show("Vui lòng nhập đầy đủ mã và tên.")
            Return
        End If

        Dim cauLenh As String = "INSERT INTO NhanVien (MaNV, TenNV) VALUES ('" & maNV & "', N'" & tenNV & "')"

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
        Dim maNV As String = txtMaNV.Text
        Dim tenNV As String = txtTenNV.Text
        Dim cauLenh As String = "UPDATE NhanVien SET TenNV = N'" & tenNV & "' WHERE MaNV = '" & maNV & "'"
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
        Dim maNV As String = txtMaNV.Text
        Dim cauLenh As String = "DELETE FROM NhanVien WHERE MaNV = '" & maNV & "'"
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
        txtMaNV.Clear()
        txtTenNV.Clear()
        dgvNhanVien.ClearSelection()
    End Sub

End Class