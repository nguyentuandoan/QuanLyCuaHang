<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Home
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.menuHome = New System.Windows.Forms.MenuStrip()
        Me.menuHeThong = New System.Windows.Forms.ToolStripMenuItem()
        Me.menuDangNhap = New System.Windows.Forms.ToolStripMenuItem()
        Me.menuDangKy = New System.Windows.Forms.ToolStripMenuItem()
        Me.menuDoiMatKhau = New System.Windows.Forms.ToolStripMenuItem()
        Me.menuQuanLy = New System.Windows.Forms.ToolStripMenuItem()
        Me.menuSanPham = New System.Windows.Forms.ToolStripMenuItem()
        Me.menuKhachHang = New System.Windows.Forms.ToolStripMenuItem()
        Me.menuNhanVien = New System.Windows.Forms.ToolStripMenuItem()
        Me.menuBanHang = New System.Windows.Forms.ToolStripMenuItem()
        Me.menuHoaDon = New System.Windows.Forms.ToolStripMenuItem()
        Me.menuChiTietHoaDon = New System.Windows.Forms.ToolStripMenuItem()
        Me.menuTroGiup = New System.Windows.Forms.ToolStripMenuItem()
        Me.menuGioiThieu = New System.Windows.Forms.ToolStripMenuItem()
        Me.menuHuongDan = New System.Windows.Forms.ToolStripMenuItem()
        Me.menuThoat = New System.Windows.Forms.ToolStripMenuItem()
        Me.PanelRight = New System.Windows.Forms.Panel()
        Me.btnHoaDon = New System.Windows.Forms.Button()
        Me.btnSanPham = New System.Windows.Forms.Button()
        Me.btnKhachHang = New System.Windows.Forms.Button()
        Me.btnNhanVien = New System.Windows.Forms.Button()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.dgvData = New System.Windows.Forms.DataGridView()
        Me.menuHome.SuspendLayout()
        Me.PanelRight.SuspendLayout()
        Me.Panel2.SuspendLayout()
        CType(Me.dgvData, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'menuHome
        '
        Me.menuHome.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.menuHome.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.menuHeThong, Me.menuQuanLy, Me.menuBanHang, Me.menuTroGiup, Me.menuThoat})
        Me.menuHome.Location = New System.Drawing.Point(0, 0)
        Me.menuHome.Name = "menuHome"
        Me.menuHome.Size = New System.Drawing.Size(1619, 30)
        Me.menuHome.TabIndex = 0
        Me.menuHome.Text = "MenuStrip1"
        '
        'menuHeThong
        '
        Me.menuHeThong.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.menuDangNhap, Me.menuDangKy, Me.menuDoiMatKhau})
        Me.menuHeThong.Name = "menuHeThong"
        Me.menuHeThong.Size = New System.Drawing.Size(85, 26)
        Me.menuHeThong.Text = "Hệ thống"
        '
        'menuDangNhap
        '
        Me.menuDangNhap.Name = "menuDangNhap"
        Me.menuDangNhap.Size = New System.Drawing.Size(181, 26)
        Me.menuDangNhap.Text = "Đăng nhập"
        '
        'menuDangKy
        '
        Me.menuDangKy.Name = "menuDangKy"
        Me.menuDangKy.Size = New System.Drawing.Size(181, 26)
        Me.menuDangKy.Text = "Đăng Ký"
        '
        'menuDoiMatKhau
        '
        Me.menuDoiMatKhau.Name = "menuDoiMatKhau"
        Me.menuDoiMatKhau.Size = New System.Drawing.Size(181, 26)
        Me.menuDoiMatKhau.Text = "Đổi mật khẩu"
        '
        'menuQuanLy
        '
        Me.menuQuanLy.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.menuSanPham, Me.menuKhachHang, Me.menuNhanVien})
        Me.menuQuanLy.Name = "menuQuanLy"
        Me.menuQuanLy.Size = New System.Drawing.Size(73, 26)
        Me.menuQuanLy.Text = "Quản lý"
        '
        'menuSanPham
        '
        Me.menuSanPham.Name = "menuSanPham"
        Me.menuSanPham.Size = New System.Drawing.Size(169, 26)
        Me.menuSanPham.Text = "Sản phẩm"
        '
        'menuKhachHang
        '
        Me.menuKhachHang.Name = "menuKhachHang"
        Me.menuKhachHang.Size = New System.Drawing.Size(169, 26)
        Me.menuKhachHang.Text = "Khách hàng"
        '
        'menuNhanVien
        '
        Me.menuNhanVien.Name = "menuNhanVien"
        Me.menuNhanVien.Size = New System.Drawing.Size(169, 26)
        Me.menuNhanVien.Text = "Nhân viên "
        '
        'menuBanHang
        '
        Me.menuBanHang.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.menuHoaDon, Me.menuChiTietHoaDon})
        Me.menuBanHang.Name = "menuBanHang"
        Me.menuBanHang.Size = New System.Drawing.Size(85, 26)
        Me.menuBanHang.Text = "Bán hàng"
        '
        'menuHoaDon
        '
        Me.menuHoaDon.Name = "menuHoaDon"
        Me.menuHoaDon.Size = New System.Drawing.Size(202, 26)
        Me.menuHoaDon.Text = "Hóa đơn"
        '
        'menuChiTietHoaDon
        '
        Me.menuChiTietHoaDon.Name = "menuChiTietHoaDon"
        Me.menuChiTietHoaDon.Size = New System.Drawing.Size(202, 26)
        Me.menuChiTietHoaDon.Text = "Chi tiết hóa đơn "
        '
        'menuTroGiup
        '
        Me.menuTroGiup.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.menuGioiThieu, Me.menuHuongDan})
        Me.menuTroGiup.Name = "menuTroGiup"
        Me.menuTroGiup.Size = New System.Drawing.Size(78, 26)
        Me.menuTroGiup.Text = "Trợ giúp"
        '
        'menuGioiThieu
        '
        Me.menuGioiThieu.Name = "menuGioiThieu"
        Me.menuGioiThieu.Size = New System.Drawing.Size(224, 26)
        Me.menuGioiThieu.Text = "Giới thiệu"
        '
        'menuHuongDan
        '
        Me.menuHuongDan.Name = "menuHuongDan"
        Me.menuHuongDan.Size = New System.Drawing.Size(224, 26)
        Me.menuHuongDan.Text = "Hướng dẫn sử dụng"
        '
        'menuThoat
        '
        Me.menuThoat.Name = "menuThoat"
        Me.menuThoat.Size = New System.Drawing.Size(61, 26)
        Me.menuThoat.Text = "Thoát"
        '
        'PanelRight
        '
        Me.PanelRight.BackColor = System.Drawing.Color.LightGray
        Me.PanelRight.Controls.Add(Me.btnHoaDon)
        Me.PanelRight.Controls.Add(Me.btnSanPham)
        Me.PanelRight.Controls.Add(Me.btnKhachHang)
        Me.PanelRight.Controls.Add(Me.btnNhanVien)
        Me.PanelRight.Dock = System.Windows.Forms.DockStyle.Left
        Me.PanelRight.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PanelRight.Location = New System.Drawing.Point(0, 30)
        Me.PanelRight.Name = "PanelRight"
        Me.PanelRight.Size = New System.Drawing.Size(683, 729)
        Me.PanelRight.TabIndex = 2
        '
        'btnHoaDon
        '
        Me.btnHoaDon.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnHoaDon.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnHoaDon.Dock = System.Windows.Forms.DockStyle.Top
        Me.btnHoaDon.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnHoaDon.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnHoaDon.Location = New System.Drawing.Point(0, 245)
        Me.btnHoaDon.Name = "btnHoaDon"
        Me.btnHoaDon.Size = New System.Drawing.Size(683, 94)
        Me.btnHoaDon.TabIndex = 4
        Me.btnHoaDon.Text = " "
        Me.btnHoaDon.UseVisualStyleBackColor = False
        '
        'btnSanPham
        '
        Me.btnSanPham.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnSanPham.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSanPham.Dock = System.Windows.Forms.DockStyle.Top
        Me.btnSanPham.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSanPham.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSanPham.Location = New System.Drawing.Point(0, 162)
        Me.btnSanPham.Name = "btnSanPham"
        Me.btnSanPham.Size = New System.Drawing.Size(683, 83)
        Me.btnSanPham.TabIndex = 4
        Me.btnSanPham.Text = "Sản phẩm"
        Me.btnSanPham.UseVisualStyleBackColor = False
        '
        'btnKhachHang
        '
        Me.btnKhachHang.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnKhachHang.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnKhachHang.Dock = System.Windows.Forms.DockStyle.Top
        Me.btnKhachHang.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnKhachHang.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnKhachHang.Location = New System.Drawing.Point(0, 80)
        Me.btnKhachHang.Name = "btnKhachHang"
        Me.btnKhachHang.Size = New System.Drawing.Size(683, 82)
        Me.btnKhachHang.TabIndex = 4
        Me.btnKhachHang.Text = "Khách hàng"
        Me.btnKhachHang.UseVisualStyleBackColor = False
        '
        'btnNhanVien
        '
        Me.btnNhanVien.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnNhanVien.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnNhanVien.Dock = System.Windows.Forms.DockStyle.Top
        Me.btnNhanVien.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnNhanVien.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnNhanVien.Location = New System.Drawing.Point(0, 0)
        Me.btnNhanVien.Name = "btnNhanVien"
        Me.btnNhanVien.Size = New System.Drawing.Size(683, 80)
        Me.btnNhanVien.TabIndex = 4
        Me.btnNhanVien.Text = "Nhân viên"
        Me.btnNhanVien.UseVisualStyleBackColor = False
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.dgvData)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel2.Location = New System.Drawing.Point(683, 30)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(936, 729)
        Me.Panel2.TabIndex = 3
        '
        'dgvData
        '
        Me.dgvData.BackgroundColor = System.Drawing.Color.LightGray
        Me.dgvData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvData.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvData.Location = New System.Drawing.Point(0, 0)
        Me.dgvData.Name = "dgvData"
        Me.dgvData.RowHeadersWidth = 51
        Me.dgvData.RowTemplate.Height = 24
        Me.dgvData.Size = New System.Drawing.Size(936, 729)
        Me.dgvData.TabIndex = 0
        '
        'Home
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1619, 759)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.PanelRight)
        Me.Controls.Add(Me.menuHome)
        Me.Cursor = System.Windows.Forms.Cursors.Hand
        Me.IsMdiContainer = True
        Me.Name = "Home"
        Me.Text = "Home"
        Me.menuHome.ResumeLayout(False)
        Me.menuHome.PerformLayout()
        Me.PanelRight.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        CType(Me.dgvData, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents menuHome As MenuStrip
    Friend WithEvents menuHeThong As ToolStripMenuItem
    Friend WithEvents menuDangNhap As ToolStripMenuItem
    Friend WithEvents menuDangKy As ToolStripMenuItem
    Friend WithEvents menuDoiMatKhau As ToolStripMenuItem
    Friend WithEvents menuQuanLy As ToolStripMenuItem
    Friend WithEvents menuBanHang As ToolStripMenuItem
    Friend WithEvents menuTroGiup As ToolStripMenuItem
    Friend WithEvents menuThoat As ToolStripMenuItem
    Friend WithEvents menuSanPham As ToolStripMenuItem
    Friend WithEvents menuKhachHang As ToolStripMenuItem
    Friend WithEvents menuNhanVien As ToolStripMenuItem
    Friend WithEvents menuHoaDon As ToolStripMenuItem
    Friend WithEvents menuChiTietHoaDon As ToolStripMenuItem
    Friend WithEvents menuGioiThieu As ToolStripMenuItem
    Friend WithEvents menuHuongDan As ToolStripMenuItem
    Friend WithEvents PanelRight As Panel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents btnHoaDon As Button
    Friend WithEvents btnSanPham As Button
    Friend WithEvents btnKhachHang As Button
    Friend WithEvents btnNhanVien As Button
    Friend WithEvents dgvData As DataGridView
End Class
