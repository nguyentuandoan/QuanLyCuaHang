<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UC_SanPham
    Inherits System.Windows.Forms.UserControl

    'UserControl overrides dispose to clean up the component list.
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
        Me.dgvSanPham = New System.Windows.Forms.DataGridView()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.btnSua = New System.Windows.Forms.Button()
        Me.btnLamMoi = New System.Windows.Forms.Button()
        Me.btnXoa = New System.Windows.Forms.Button()
        Me.btnThem = New System.Windows.Forms.Button()
        Me.txtSoLuong = New System.Windows.Forms.TextBox()
        Me.txtTenSP = New System.Windows.Forms.TextBox()
        Me.txtMaSP = New System.Windows.Forms.TextBox()
        Me.lblSoLuong = New System.Windows.Forms.Label()
        Me.lblTenSP = New System.Windows.Forms.Label()
        Me.lblMaSP = New System.Windows.Forms.Label()
        CType(Me.dgvSanPham, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'dgvSanPham
        '
        Me.dgvSanPham.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvSanPham.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.dgvSanPham.Location = New System.Drawing.Point(0, 287)
        Me.dgvSanPham.Name = "dgvSanPham"
        Me.dgvSanPham.RowHeadersWidth = 51
        Me.dgvSanPham.RowTemplate.Height = 24
        Me.dgvSanPham.ScrollBars = System.Windows.Forms.ScrollBars.None
        Me.dgvSanPham.Size = New System.Drawing.Size(982, 301)
        Me.dgvSanPham.TabIndex = 0
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.btnSua)
        Me.Panel1.Controls.Add(Me.btnLamMoi)
        Me.Panel1.Controls.Add(Me.btnXoa)
        Me.Panel1.Controls.Add(Me.btnThem)
        Me.Panel1.Controls.Add(Me.txtSoLuong)
        Me.Panel1.Controls.Add(Me.txtTenSP)
        Me.Panel1.Controls.Add(Me.txtMaSP)
        Me.Panel1.Controls.Add(Me.lblSoLuong)
        Me.Panel1.Controls.Add(Me.lblTenSP)
        Me.Panel1.Controls.Add(Me.lblMaSP)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(982, 287)
        Me.Panel1.TabIndex = 1
        '
        'btnSua
        '
        Me.btnSua.Location = New System.Drawing.Point(281, 208)
        Me.btnSua.Name = "btnSua"
        Me.btnSua.Size = New System.Drawing.Size(111, 38)
        Me.btnSua.TabIndex = 2
        Me.btnSua.Text = "Sửa"
        Me.btnSua.UseVisualStyleBackColor = True
        '
        'btnLamMoi
        '
        Me.btnLamMoi.Location = New System.Drawing.Point(669, 208)
        Me.btnLamMoi.Name = "btnLamMoi"
        Me.btnLamMoi.Size = New System.Drawing.Size(111, 38)
        Me.btnLamMoi.TabIndex = 2
        Me.btnLamMoi.Text = "Làm mới"
        Me.btnLamMoi.UseVisualStyleBackColor = True
        '
        'btnXoa
        '
        Me.btnXoa.Location = New System.Drawing.Point(469, 208)
        Me.btnXoa.Name = "btnXoa"
        Me.btnXoa.Size = New System.Drawing.Size(111, 38)
        Me.btnXoa.TabIndex = 2
        Me.btnXoa.Text = "Xóa"
        Me.btnXoa.UseVisualStyleBackColor = True
        '
        'btnThem
        '
        Me.btnThem.Location = New System.Drawing.Point(110, 208)
        Me.btnThem.Name = "btnThem"
        Me.btnThem.Size = New System.Drawing.Size(111, 38)
        Me.btnThem.TabIndex = 2
        Me.btnThem.Text = "Thêm"
        Me.btnThem.UseVisualStyleBackColor = True
        '
        'txtSoLuong
        '
        Me.txtSoLuong.Location = New System.Drawing.Point(202, 135)
        Me.txtSoLuong.Name = "txtSoLuong"
        Me.txtSoLuong.Size = New System.Drawing.Size(197, 22)
        Me.txtSoLuong.TabIndex = 1
        '
        'txtTenSP
        '
        Me.txtTenSP.Location = New System.Drawing.Point(582, 85)
        Me.txtTenSP.Name = "txtTenSP"
        Me.txtTenSP.Size = New System.Drawing.Size(197, 22)
        Me.txtTenSP.TabIndex = 1
        '
        'txtMaSP
        '
        Me.txtMaSP.Location = New System.Drawing.Point(202, 79)
        Me.txtMaSP.Name = "txtMaSP"
        Me.txtMaSP.Size = New System.Drawing.Size(197, 22)
        Me.txtMaSP.TabIndex = 1
        '
        'lblSoLuong
        '
        Me.lblSoLuong.AutoSize = True
        Me.lblSoLuong.Location = New System.Drawing.Point(86, 135)
        Me.lblSoLuong.Name = "lblSoLuong"
        Me.lblSoLuong.Size = New System.Drawing.Size(60, 16)
        Me.lblSoLuong.TabIndex = 0
        Me.lblSoLuong.Text = "Số lượng"
        '
        'lblTenSP
        '
        Me.lblTenSP.AutoSize = True
        Me.lblTenSP.Location = New System.Drawing.Point(466, 85)
        Me.lblTenSP.Name = "lblTenSP"
        Me.lblTenSP.Size = New System.Drawing.Size(93, 16)
        Me.lblTenSP.TabIndex = 0
        Me.lblTenSP.Text = "Tên sản phẩm"
        '
        'lblMaSP
        '
        Me.lblMaSP.AutoSize = True
        Me.lblMaSP.Location = New System.Drawing.Point(86, 79)
        Me.lblMaSP.Name = "lblMaSP"
        Me.lblMaSP.Size = New System.Drawing.Size(88, 16)
        Me.lblMaSP.TabIndex = 0
        Me.lblMaSP.Text = "Mã sản phẩm"
        '
        'UC_SanPham
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.dgvSanPham)
        Me.Name = "UC_SanPham"
        Me.Size = New System.Drawing.Size(982, 588)
        CType(Me.dgvSanPham, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents dgvSanPham As DataGridView
    Friend WithEvents Panel1 As Panel
    Friend WithEvents btnSua As Button
    Friend WithEvents btnLamMoi As Button
    Friend WithEvents btnXoa As Button
    Friend WithEvents btnThem As Button
    Friend WithEvents txtSoLuong As TextBox
    Friend WithEvents txtTenSP As TextBox
    Friend WithEvents txtMaSP As TextBox
    Friend WithEvents lblSoLuong As Label
    Friend WithEvents lblTenSP As Label
    Friend WithEvents lblMaSP As Label
End Class
