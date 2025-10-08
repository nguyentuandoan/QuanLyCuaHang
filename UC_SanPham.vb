Public Class UC_SanPham
    Private Sub UC_SanPham_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            Dim db As New DBConnect()
            Dim dt As DataTable = db.GetDataTable("SELECT * FROM SanPham")
            dgvSanPham.DataSource = dt

            dgvSanPham.Columns("MaSP").HeaderText = "Mã Sản Phẩm"
            dgvSanPham.Columns("TenSP").HeaderText = "Tên Sản Phẩm"
            dgvSanPham.Columns("SoLuong").HeaderText = "Số Lượng"

            dgvSanPham.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

        Catch ex As Exception
            MessageBox.Show("Lỗi tải dữ liệu sản phẩm: " & ex.Message)
        End Try
    End Sub


End Class
