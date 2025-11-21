<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UC_HoaDon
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
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.dgvDanhSachHoaDon = New System.Windows.Forms.DataGridView()
        Me.lblTongTien = New System.Windows.Forms.Label()
        Me.dgvChiTietHoaDon = New System.Windows.Forms.DataGridView()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        CType(Me.SplitContainer1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        CType(Me.dgvDanhSachHoaDon, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvChiTietHoaDon, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'SplitContainer1
        '
        Me.SplitContainer1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SplitContainer1.Location = New System.Drawing.Point(0, 0)
        Me.SplitContainer1.Name = "SplitContainer1"
        '
        'SplitContainer1.Panel1
        '
        Me.SplitContainer1.Panel1.Controls.Add(Me.Label2)
        Me.SplitContainer1.Panel1.Controls.Add(Me.dgvDanhSachHoaDon)
        '
        'SplitContainer1.Panel2
        '
        Me.SplitContainer1.Panel2.Controls.Add(Me.Label1)
        Me.SplitContainer1.Panel2.Controls.Add(Me.lblTongTien)
        Me.SplitContainer1.Panel2.Controls.Add(Me.dgvChiTietHoaDon)
        Me.SplitContainer1.Size = New System.Drawing.Size(1705, 755)
        Me.SplitContainer1.SplitterDistance = 680
        Me.SplitContainer1.TabIndex = 0
        '
        'dgvDanhSachHoaDon
        '
        Me.dgvDanhSachHoaDon.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvDanhSachHoaDon.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvDanhSachHoaDon.Location = New System.Drawing.Point(0, 0)
        Me.dgvDanhSachHoaDon.Name = "dgvDanhSachHoaDon"
        Me.dgvDanhSachHoaDon.RowHeadersWidth = 51
        Me.dgvDanhSachHoaDon.RowTemplate.Height = 24
        Me.dgvDanhSachHoaDon.Size = New System.Drawing.Size(850, 1180)
        Me.dgvDanhSachHoaDon.TabIndex = 0
        '
        'lblTongTien
        '
        Me.lblTongTien.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblTongTien.AutoSize = True
        Me.lblTongTien.Location = New System.Drawing.Point(673, 700)
        Me.lblTongTien.Name = "lblTongTien"
        Me.lblTongTien.Size = New System.Drawing.Size(111, 16)
        Me.lblTongTien.TabIndex = 1
        Me.lblTongTien.Text = "Tổng tiền : 0 VND"
        '
        'dgvChiTietHoaDon
        '
        Me.dgvChiTietHoaDon.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None
        Me.dgvChiTietHoaDon.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvChiTietHoaDon.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvChiTietHoaDon.Location = New System.Drawing.Point(0, 0)
        Me.dgvChiTietHoaDon.Name = "dgvChiTietHoaDon"
        Me.dgvChiTietHoaDon.RowHeadersWidth = 51
        Me.dgvChiTietHoaDon.RowTemplate.Height = 24
        Me.dgvChiTietHoaDon.Size = New System.Drawing.Size(1276, 944)
        Me.dgvChiTietHoaDon.TabIndex = 0
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(359, 31)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(98, 16)
        Me.Label1.TabIndex = 2
        Me.Label1.Text = "Chi tiết hóa đơn"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(352, 31)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(123, 16)
        Me.Label2.TabIndex = 3
        Me.Label2.Text = "Danh sách hóa đơn"
        '
        'UC_HoaDon
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.SplitContainer1)
        Me.Name = "UC_HoaDon"
        Me.Size = New System.Drawing.Size(1705, 755)
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel1.PerformLayout()
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        Me.SplitContainer1.Panel2.PerformLayout()
        CType(Me.SplitContainer1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer1.ResumeLayout(False)
        CType(Me.dgvDanhSachHoaDon, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvChiTietHoaDon, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents SplitContainer1 As SplitContainer
    Friend WithEvents dgvDanhSachHoaDon As DataGridView
    Friend WithEvents lblTongTien As Label
    Friend WithEvents dgvChiTietHoaDon As DataGridView
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
End Class
