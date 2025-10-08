Public Class UC_HoaDon

    ' Khi load UC => load danh sách hóa đơn
    Private Sub UC_HoaDon_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadHoaDon()
    End Sub

    ' Hàm load danh sách hóa đơn
    Private Sub LoadHoaDon()
        Try
            Dim db As New DBConnect()
            Dim dt As DataTable = db.GetDataTable("SELECT * FROM HoaDon")
            dgvHoaDon.DataSource = dt

            ' Gán tên hiển thị cho cột
            dgvHoaDon.Columns("MaHD").HeaderText = "Mã Hóa Đơn"
            dgvHoaDon.Columns("MaKH").HeaderText = "Mã Khách Hàng"
            dgvHoaDon.Columns("MaNV").HeaderText = "Mã Nhân Viên"
            dgvHoaDon.Columns("NgayLap").HeaderText = "Ngày Lập"

            ' Tự động co giãn cột
            dgvHoaDon.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

        Catch ex As Exception
            MessageBox.Show("Lỗi tải dữ liệu hóa đơn: " & ex.Message)
        End Try
    End Sub

    ' Khi chọn 1 hóa đơn trong dgvHoaDon => load chi tiết + tính tổng tiền
    Private Sub dgvHoaDon_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvHoaDon.CellClick
        If e.RowIndex >= 0 Then
            Dim maHD As String = dgvHoaDon.Rows(e.RowIndex).Cells("MaHD").Value.ToString()
            LoadChiTietHoaDon(maHD)
        End If
    End Sub

    ' Hàm load chi tiết hóa đơn
    Private Sub LoadChiTietHoaDon(maHD As String)
        Try
            Dim db As New DBConnect()
            Dim query As String =
                "SELECT cthd.MaSP, sp.TenSP, cthd.SoLuong, 
                        (cthd.SoLuong * 10000) AS ThanhTien
                 FROM ChiTietHoaDon cthd
                 JOIN SanPham sp ON cthd.MaSP = sp.MaSP
                 WHERE MaHD = '" & maHD & "'"

            Dim dt As DataTable = db.GetDataTable(query)
            dgvChiTietHoaDon.DataSource = dt

            ' Đặt header cho dgvChiTietHoaDon
            dgvChiTietHoaDon.Columns("MaSP").HeaderText = "Mã Sản Phẩm"
            dgvChiTietHoaDon.Columns("TenSP").HeaderText = "Tên Sản Phẩm"
            dgvChiTietHoaDon.Columns("SoLuong").HeaderText = "Số Lượng"
            dgvChiTietHoaDon.Columns("ThanhTien").HeaderText = "Thành Tiền"

            dgvChiTietHoaDon.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

            ' Tính tổng tiền
            Dim tong As Decimal = 0
            For Each row As DataRow In dt.Rows
                tong += Convert.ToDecimal(row("ThanhTien"))
            Next
            txtTongTien.Text = tong.ToString("N0") & " VND"

        Catch ex As Exception
            MessageBox.Show("Lỗi tải chi tiết hóa đơn: " & ex.Message)
        End Try
    End Sub

End Class
