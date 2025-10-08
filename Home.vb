Imports System.Data.SqlClient

Public Class Home

    Private Sub menuSanPham_Click(sender As Object, e As EventArgs) Handles menuSanPham.Click
        Dim f As New FormSanPham()
        f.MdiParent = Me
        f.Show()
    End Sub

    Private Sub menuKhachHang_Click(sender As Object, e As EventArgs) Handles menuKhachHang.Click
        Dim f As New FormKhachHang()
        f.MdiParent = Me
        f.Show()
    End Sub

    Private Sub menuNhanVien_Click(sender As Object, e As EventArgs) Handles menuNhanVien.Click
        Dim f As New FormNhanVien()
        f.MdiParent = Me
        f.Show()
    End Sub

    Private Sub menuHoaDon_Click(sender As Object, e As EventArgs) Handles menuHoaDon.Click
        Dim f As New FormHoaDon()
        f.MdiParent = Me
        f.Show()
    End Sub

    Private Sub menuThoat_Click(sender As Object, e As EventArgs) Handles menuThoat.Click
        Application.Exit()
    End Sub

    ' ================== HÀM LOAD USERCONTROL ==================
    Private Sub LoadControl(ctrl As UserControl)
        PanelRight.Controls.Clear()
        ctrl.Dock = DockStyle.Fill
        PanelRight.Controls.Add(ctrl)
    End Sub

    ' ================== CÁC NÚT BÊN TRÁI ==================
    Private Sub btnNhanVien_Click(sender As Object, e As EventArgs) Handles btnNhanVien.Click
        LoadControl(New UC_NhanVien())
    End Sub

    Private Sub btnKhachHang_Click(sender As Object, e As EventArgs) Handles btnKhachHang.Click
        LoadControl(New UC_KhachHang())
    End Sub

    Private Sub btnSanPham_Click(sender As Object, e As EventArgs) Handles btnSanPham.Click
        LoadControl(New UC_SanPham())
    End Sub

    Private Sub btnHoaDon_Click(sender As Object, e As EventArgs) Handles btnHoaDon.Click
        LoadControl(New UC_HoaDon())
    End Sub

    ' ================== HIỆU ỨNG NÚT ==================
    Private Sub Button_MouseEnter(sender As Object, e As EventArgs) Handles btnNhanVien.MouseEnter, btnKhachHang.MouseEnter, btnSanPham.MouseEnter, btnHoaDon.MouseEnter
        CType(sender, Button).BackColor = Color.LightGray
    End Sub

    Private Sub Button_MouseLeave(sender As Object, e As EventArgs) Handles btnNhanVien.MouseLeave, btnKhachHang.MouseLeave, btnSanPham.MouseLeave, btnHoaDon.MouseLeave
        CType(sender, Button).BackColor = Color.LightSteelBlue
    End Sub

End Class
