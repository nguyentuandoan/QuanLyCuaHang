<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UC_KhachHang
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
        Dim lblMaKH As System.Windows.Forms.Label
        Me.dgvKhachHang = New System.Windows.Forms.DataGridView()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.btnSua = New System.Windows.Forms.Button()
        Me.btnLamMoi = New System.Windows.Forms.Button()
        Me.btnXoa = New System.Windows.Forms.Button()
        Me.btnThem = New System.Windows.Forms.Button()
        Me.txtTenKH = New System.Windows.Forms.TextBox()
        Me.txtMaKH = New System.Windows.Forms.TextBox()
        Me.lblTenKH = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        lblMaKH = New System.Windows.Forms.Label()
        CType(Me.dgvKhachHang, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'lblMaKH
        '
        lblMaKH.AutoSize = True
        lblMaKH.Location = New System.Drawing.Point(288, 90)
        lblMaKH.Name = "lblMaKH"
        lblMaKH.Size = New System.Drawing.Size(98, 16)
        lblMaKH.TabIndex = 1
        lblMaKH.Text = "Mã khách hàng"
        '
        'dgvKhachHang
        '
        Me.dgvKhachHang.BackgroundColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.dgvKhachHang.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvKhachHang.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.dgvKhachHang.Location = New System.Drawing.Point(0, 415)
        Me.dgvKhachHang.Name = "dgvKhachHang"
        Me.dgvKhachHang.RowHeadersWidth = 51
        Me.dgvKhachHang.RowTemplate.Height = 24
        Me.dgvKhachHang.Size = New System.Drawing.Size(1427, 318)
        Me.dgvKhachHang.TabIndex = 0
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Panel1.Controls.Add(Me.btnSua)
        Me.Panel1.Controls.Add(Me.btnLamMoi)
        Me.Panel1.Controls.Add(Me.btnXoa)
        Me.Panel1.Controls.Add(Me.btnThem)
        Me.Panel1.Controls.Add(Me.txtTenKH)
        Me.Panel1.Controls.Add(Me.txtMaKH)
        Me.Panel1.Controls.Add(Me.lblTenKH)
        Me.Panel1.Controls.Add(lblMaKH)
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1427, 415)
        Me.Panel1.TabIndex = 1
        '
        'btnSua
        '
        Me.btnSua.Location = New System.Drawing.Point(534, 329)
        Me.btnSua.Name = "btnSua"
        Me.btnSua.Size = New System.Drawing.Size(111, 38)
        Me.btnSua.TabIndex = 3
        Me.btnSua.Text = "Sửa"
        Me.btnSua.UseVisualStyleBackColor = True
        '
        'btnLamMoi
        '
        Me.btnLamMoi.Location = New System.Drawing.Point(1016, 329)
        Me.btnLamMoi.Name = "btnLamMoi"
        Me.btnLamMoi.Size = New System.Drawing.Size(111, 38)
        Me.btnLamMoi.TabIndex = 4
        Me.btnLamMoi.Text = "Làm mới"
        Me.btnLamMoi.UseVisualStyleBackColor = True
        '
        'btnXoa
        '
        Me.btnXoa.Location = New System.Drawing.Point(791, 329)
        Me.btnXoa.Name = "btnXoa"
        Me.btnXoa.Size = New System.Drawing.Size(111, 38)
        Me.btnXoa.TabIndex = 5
        Me.btnXoa.Text = "Xóa"
        Me.btnXoa.UseVisualStyleBackColor = True
        '
        'btnThem
        '
        Me.btnThem.Location = New System.Drawing.Point(291, 329)
        Me.btnThem.Name = "btnThem"
        Me.btnThem.Size = New System.Drawing.Size(111, 38)
        Me.btnThem.TabIndex = 6
        Me.btnThem.Text = "Thêm"
        Me.btnThem.UseVisualStyleBackColor = True
        '
        'txtTenKH
        '
        Me.txtTenKH.Location = New System.Drawing.Point(791, 130)
        Me.txtTenKH.Name = "txtTenKH"
        Me.txtTenKH.Size = New System.Drawing.Size(336, 22)
        Me.txtTenKH.TabIndex = 2
        '
        'txtMaKH
        '
        Me.txtMaKH.Location = New System.Drawing.Point(291, 130)
        Me.txtMaKH.Name = "txtMaKH"
        Me.txtMaKH.Size = New System.Drawing.Size(354, 22)
        Me.txtMaKH.TabIndex = 2
        '
        'lblTenKH
        '
        Me.lblTenKH.AutoSize = True
        Me.lblTenKH.Location = New System.Drawing.Point(788, 90)
        Me.lblTenKH.Name = "lblTenKH"
        Me.lblTenKH.Size = New System.Drawing.Size(103, 16)
        Me.lblTenKH.TabIndex = 1
        Me.lblTenKH.Text = "Tên khách hàng"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 22.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(549, 27)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(370, 42)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Quản lý khách hàng"
        '
        'UC_KhachHang
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.dgvKhachHang)
        Me.Name = "UC_KhachHang"
        Me.Size = New System.Drawing.Size(1427, 733)
        CType(Me.dgvKhachHang, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents dgvKhachHang As DataGridView
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents btnSua As Button
    Friend WithEvents btnLamMoi As Button
    Friend WithEvents btnXoa As Button
    Friend WithEvents btnThem As Button
    Friend WithEvents txtTenKH As TextBox
    Friend WithEvents txtMaKH As TextBox
    Friend WithEvents lblTenKH As Label
End Class
