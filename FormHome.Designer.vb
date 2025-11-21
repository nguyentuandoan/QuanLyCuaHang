<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormHome
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.PanelLeft = New System.Windows.Forms.Panel()
        Me.PanelMain = New System.Windows.Forms.Panel()
        Me.btnNhanVien = New System.Windows.Forms.Button()
        Me.btnSanPham = New System.Windows.Forms.Button()
        Me.btnKhachHang = New System.Windows.Forms.Button()
        Me.btnHoaDon = New System.Windows.Forms.Button()
        Me.PanelLeft.SuspendLayout()
        Me.SuspendLayout()
        '
        'PanelLeft
        '
        Me.PanelLeft.Controls.Add(Me.btnHoaDon)
        Me.PanelLeft.Controls.Add(Me.btnKhachHang)
        Me.PanelLeft.Controls.Add(Me.btnSanPham)
        Me.PanelLeft.Controls.Add(Me.btnNhanVien)
        Me.PanelLeft.Dock = System.Windows.Forms.DockStyle.Left
        Me.PanelLeft.Location = New System.Drawing.Point(0, 0)
        Me.PanelLeft.Name = "PanelLeft"
        Me.PanelLeft.Size = New System.Drawing.Size(935, 714)
        Me.PanelLeft.TabIndex = 0
        '
        'PanelMain
        '
        Me.PanelMain.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PanelMain.Location = New System.Drawing.Point(935, 0)
        Me.PanelMain.Name = "PanelMain"
        Me.PanelMain.Size = New System.Drawing.Size(738, 714)
        Me.PanelMain.TabIndex = 1
        '
        'btnNhanVien
        '
        Me.btnNhanVien.Location = New System.Drawing.Point(31, 524)
        Me.btnNhanVien.Name = "btnNhanVien"
        Me.btnNhanVien.Size = New System.Drawing.Size(125, 40)
        Me.btnNhanVien.TabIndex = 0
        Me.btnNhanVien.Text = "Quản lý nhân viên"
        Me.btnNhanVien.UseVisualStyleBackColor = True
        '
        'btnSanPham
        '
        Me.btnSanPham.Location = New System.Drawing.Point(31, 591)
        Me.btnSanPham.Name = "btnSanPham"
        Me.btnSanPham.Size = New System.Drawing.Size(125, 40)
        Me.btnSanPham.TabIndex = 0
        Me.btnSanPham.Text = "Quản lý sản phẩm"
        Me.btnSanPham.UseVisualStyleBackColor = True
        '
        'btnKhachHang
        '
        Me.btnKhachHang.Location = New System.Drawing.Point(31, 447)
        Me.btnKhachHang.Name = "btnKhachHang"
        Me.btnKhachHang.Size = New System.Drawing.Size(125, 40)
        Me.btnKhachHang.TabIndex = 0
        Me.btnKhachHang.Text = "Quản lý khách hàng"
        Me.btnKhachHang.UseVisualStyleBackColor = True
        '
        'btnHoaDon
        '
        Me.btnHoaDon.Location = New System.Drawing.Point(31, 368)
        Me.btnHoaDon.Name = "btnHoaDon"
        Me.btnHoaDon.Size = New System.Drawing.Size(125, 40)
        Me.btnHoaDon.TabIndex = 0
        Me.btnHoaDon.Text = "Quản lý hóa đơn"
        Me.btnHoaDon.UseVisualStyleBackColor = True
        '
        'FormHome
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1673, 714)
        Me.Controls.Add(Me.PanelMain)
        Me.Controls.Add(Me.PanelLeft)
        Me.Name = "FormHome"
        Me.Text = "FormHome"
        Me.PanelLeft.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents PanelLeft As Panel
    Friend WithEvents PanelMain As Panel
    Friend WithEvents btnHoaDon As Button
    Friend WithEvents btnKhachHang As Button
    Friend WithEvents btnSanPham As Button
    Friend WithEvents btnNhanVien As Button
End Class
