Imports System.Data.SqlClient

Public Class FormSanPham

    Private Sub FormSanPham_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If Me.DesignMode Then Exit Sub
        LoadLoai()
        LoadSanPham()
    End Sub

    Private Sub LoadLoai()
        Using conn = DBConnect.GetConnection()
            Dim da As New SqlDataAdapter(
                "SELECT MaLoai, TenLoai FROM LoaiSanPham", conn)
            Dim dt As New DataTable()
            da.Fill(dt)

            cboLoai.DataSource = dt
            cboLoai.DisplayMember = "TenLoai"
            cboLoai.ValueMember = "MaLoai"
        End Using
    End Sub

    Private Sub LoadSanPham()
        Using conn = DBConnect.GetConnection()
            Dim sql As String =
            "SELECT MaSP, TenSP, TenLoai, DonViTinh, DonGia, SoLuong
             FROM SanPham sp
             JOIN LoaiSanPham l ON sp.MaLoai = l.MaLoai"

            Dim da As New SqlDataAdapter(sql, conn)
            Dim dt As New DataTable()
            da.Fill(dt)

            dgvSanPham.DataSource = dt
        End Using
    End Sub

    Private Sub dgvSanPham_CellClick(sender As Object, e As DataGridViewCellEventArgs) _
        Handles dgvSanPham.CellClick

        If e.RowIndex < 0 Then Exit Sub

        Dim r = dgvSanPham.Rows(e.RowIndex)
        txtMaSP.Text = r.Cells("MaSP").Value.ToString()
        txtTenSP.Text = r.Cells("TenSP").Value.ToString()
        txtDonVi.Text = r.Cells("DonViTinh").Value.ToString()
        txtDonGia.Text = r.Cells("DonGia").Value.ToString()
        txtSoLuong.Text = r.Cells("SoLuong").Value.ToString()
        cboLoai.Text = r.Cells("TenLoai").Value.ToString()
    End Sub

    Private Sub btnThem_Click(sender As Object, e As EventArgs) Handles btnThem.Click
        Using conn = DBConnect.GetConnection()
            conn.Open()

            Dim sql As String =
            "INSERT INTO SanPham
             (MaSP, TenSP, MaLoai, DonViTinh, DonGia, SoLuong)
             VALUES
             (@MaSP, @TenSP, @MaLoai, @DonVi, @Gia, @SL)"

            Dim cmd As New SqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@MaSP", txtMaSP.Text)
            cmd.Parameters.AddWithValue("@TenSP", txtTenSP.Text)
            cmd.Parameters.AddWithValue("@MaLoai", cboLoai.SelectedValue)
            cmd.Parameters.AddWithValue("@DonVi", txtDonVi.Text)
            cmd.Parameters.AddWithValue("@Gia", Decimal.Parse(txtDonGia.Text))
            cmd.Parameters.AddWithValue("@SL", Integer.Parse(txtSoLuong.Text))

            cmd.ExecuteNonQuery()
            MessageBox.Show("Thêm thành công")
            LoadSanPham()
        End Using
    End Sub
End Class
