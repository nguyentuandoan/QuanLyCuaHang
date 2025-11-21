Public Class FormHome

    Private Sub LoadUserControl(uc As UserControl)
        PanelMain.Controls.Clear()
        uc.Dock = DockStyle.Fill
        PanelMain.Controls.Add(uc)
    End Sub

    Private Sub btnNhanVien_Click(sender As Object, e As EventArgs) Handles btnNhanVien.Click
        LoadUserControl(New UC_NhanVien())
    End Sub

    Private Sub btnKhachHang_Click(sender As Object, e As EventArgs) Handles btnKhachHang.Click
        LoadUserControl(New UC_KhachHang())
    End Sub

    Private Sub btnSanPham_Click(sender As Object, e As EventArgs) Handles btnSanPham.Click
        LoadUserControl(New UC_SanPham())
    End Sub

    Private Sub btnHoaDon_Click(sender As Object, e As EventArgs) Handles btnHoaDon.Click
        LoadUserControl(New UC_HoaDon())
    End Sub

End Class