Imports System.Data.SqlClient
Imports System.Data

Public Class UC_SanPham

    Private connectionString As String = "Data Source=DESKTOP-6M3TV9P;Initial Catalog=QuanLyCuaHangTapHoa;Integrated Security=True"

    Private Sub UC_SanPham_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData()
    End Sub

    Private Sub LoadData()
        Try
            Dim dt As New DataTable()
            Using conn As New SqlConnection(connectionString)
                Using da As New SqlDataAdapter("SELECT * FROM SanPham", conn)
                    da.Fill(dt)
                End Using
            End Using
            dgvSanPham.DataSource = dt
        Catch ex As Exception
            MessageBox.Show("Lỗi khi tải dữ liệu: " & ex.Message)
        End Try
    End Sub

    Private Sub dgvSanPham_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvSanPham.CellClick
        If e.RowIndex >= 0 Then
            Dim dongChon As DataGridViewRow = dgvSanPham.Rows(e.RowIndex)
            txtMaSP.Text = dongChon.Cells("MaSP").Value.ToString()
            txtTenSP.Text = dongChon.Cells("TenSP").Value.ToString()
            txtSoLuong.Text = dongChon.Cells("SoLuong").Value.ToString()
            txtDonGia.Text = dongChon.Cells("DonGia").Value.ToString()
        End If
    End Sub

    Private Sub btnThem_Click(sender As Object, e As EventArgs) Handles btnThem.Click
        Dim maSP As String = txtMaSP.Text
        Dim tenSP As String = txtTenSP.Text
        Dim soLuong As String = txtSoLuong.Text
        Dim donGia As String = txtDonGia.Text

        If String.IsNullOrWhiteSpace(maSP) OrElse String.IsNullOrWhiteSpace(tenSP) Then
            MessageBox.Show("Vui lòng nhập đầy đủ thông tin.")
            Return
        End If

        Dim cauLenh As String = "INSERT INTO SanPham (MaSP, TenSP, SoLuong, DonGia) VALUES ('" & maSP & "', N'" & tenSP & "', " & soLuong & ", " & donGia & ")"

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
        Dim maSP As String = txtMaSP.Text
        Dim tenSP As String = txtTenSP.Text
        Dim soLuong As String = txtSoLuong.Text
        Dim donGia As String = txtDonGia.Text
        Dim cauLenh As String = "UPDATE SanPham SET TenSP = N'" & tenSP & "', SoLuong = " & soLuong & ", DonGia = " & donGia & " WHERE MaSP = '" & maSP & "'"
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
        Dim maSP As String = txtMaSP.Text
        Dim cauLenh As String = "DELETE FROM SanPham WHERE MaSP = '" & maSP & "'"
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
        txtMaSP.Clear()
        txtTenSP.Clear()
        txtSoLuong.Clear()
        txtDonGia.Clear()
        dgvSanPham.ClearSelection()
    End Sub

End Class