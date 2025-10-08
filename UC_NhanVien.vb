Public Class UC_NhanVien
    Private Sub UC_NhanVien_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            Dim db As New DBConnect()
            Dim dt As DataTable = db.GetDataTable("SELECT * FROM NhanVien")
            dgvNhanVien.DataSource = dt

            ' Đặt tên cột hiển thị
            dgvNhanVien.Columns("MaNV").HeaderText = "Mã Nhân Viên"
            dgvNhanVien.Columns("TenNV").HeaderText = "Tên Nhân Viên"

            ' Căn chỉnh
            dgvNhanVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

        Catch ex As Exception
            MessageBox.Show("Lỗi tải dữ liệu nhân viên: " & ex.Message)
        End Try
    End Sub

    Private Sub txtTenNV_TextChanged(sender As Object, e As EventArgs) Handles txtTenNV.TextChanged

    End Sub
End Class
