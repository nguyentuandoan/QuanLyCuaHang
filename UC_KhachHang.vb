Public Class UC_KhachHang
    Private Sub UC_KhachHang_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            Dim db As New DBConnect()
            Dim dt As DataTable = db.GetDataTable("SELECT * FROM KhachHang")
            dgvKhachHang.DataSource = dt

            ' Đặt tên cột hiển thị
            dgvKhachHang.Columns("MaKH").HeaderText = "Mã Khách Hàng"
            dgvKhachHang.Columns("TenKH").HeaderText = "Tên Khách Hàng"

            ' Căn chỉnh
            dgvKhachHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

        Catch ex As Exception
            MessageBox.Show("Lỗi tải dữ liệu khách hàng: " & ex.Message)
        End Try
    End Sub

End Class
