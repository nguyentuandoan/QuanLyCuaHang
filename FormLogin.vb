Imports System.Data.SqlClient

Public Class FormLogin

    Private Sub btnDangNhap_Click(sender As Object, e As EventArgs) Handles btnDangNhap.Click
        If txtTaiKhoan.Text = "" Or txtMatKhau.Text = "" Then
            MessageBox.Show("Vui lòng nhập đầy đủ tài khoản và mật khẩu")
            Return
        End If

        Try
            Using conn = DBConnect.GetConnection()
                conn.Open()

                Dim sql As String =
                    "SELECT Quyen FROM NhanVien WHERE TaiKhoan=@tk AND MatKhau=@mk"

                Dim cmd As New SqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@tk", txtTaiKhoan.Text)
                cmd.Parameters.AddWithValue("@mk", txtMatKhau.Text)

                Dim role = cmd.ExecuteScalar()

                If role IsNot Nothing Then
                    MessageBox.Show("Đăng nhập thành công (" & role.ToString() & ")")

                    Dim f As New FormHome()
                    f.Show()
                    Me.Hide()
                Else
                    MessageBox.Show("Sai tài khoản hoặc mật khẩu")
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message)
        End Try
    End Sub

    Private Sub btnThoat_Click(sender As Object, e As EventArgs) Handles btnThoat.Click
        Application.Exit()
    End Sub

End Class
