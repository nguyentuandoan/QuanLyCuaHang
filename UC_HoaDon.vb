Imports System.Data.SqlClient
Imports System.Data

Public Class UC_HoaDon

    Private connectionString As String = "Data Source=DESKTOP-6M3TV9P;Initial Catalog=QuanLyCuaHangTapHoa;Integrated Security=True"

    Private Sub UC_HoaDon_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadDanhSachHoaDon()
    End Sub

    Private Sub LoadDanhSachHoaDon()
        Try
            Dim dt As New DataTable()
            Dim cauLenh As String = "SELECT MaHD, MaKH, MaNV, NgayLap FROM HoaDon"
            Using conn As New SqlConnection(connectionString)
                Using da As New SqlDataAdapter(cauLenh, conn)
                    da.Fill(dt)
                End Using
            End Using
            dgvDanhSachHoaDon.DataSource = dt
        Catch ex As Exception
            MessageBox.Show("Lỗi khi tải danh sách hóa đơn: " & ex.Message)
        End Try
    End Sub

    Private Sub dgvDanhSachHoaDon_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvDanhSachHoaDon.CellClick
        If e.RowIndex >= 0 Then
            Dim maHD As String = dgvDanhSachHoaDon.Rows(e.RowIndex).Cells("MaHD").Value.ToString()
            LoadChiTietHoaDon(maHD)
        End If
    End Sub

    Private Sub LoadChiTietHoaDon(maHD As String)
        Try
            Dim dt As New DataTable()
            Dim cauLenh As String = "SELECT cthd.MaSP, sp.TenSP, cthd.SoLuong, sp.DonGia, (cthd.SoLuong * sp.DonGia) AS ThanhTien " &
                                   "FROM ChiTietHoaDon cthd JOIN SanPham sp ON cthd.MaSP = sp.A_MaSP " &
                                   "WHERE cthd.MaHD = '" & maHD & "'"


            Using conn As New SqlConnection(connectionString)
                Using da As New SqlDataAdapter(cauLenh, conn)
                    da.Fill(dt)
                End Using
            End Using
            dgvChiTietHoaDon.DataSource = dt

            Dim tongTien As Decimal = 0
            For Each row As DataRow In dt.Rows
                tongTien += Convert.ToDecimal(row("ThanhTien"))
            Next
            lblTongTien.Text = "Tổng tiền: " & tongTien.ToString("N0") & " VND"

        Catch ex As Exception
            MessageBox.Show("Lỗi khi tải chi tiết hóa đơn: " & ex.Message)
        End Try
    End Sub

End Class