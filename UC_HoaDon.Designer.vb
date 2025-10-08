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
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.txtTongTien = New System.Windows.Forms.TextBox()
        Me.lblTongTien = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.dgvChiTietHoaDon = New System.Windows.Forms.DataGridView()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.dgvHoaDon = New System.Windows.Forms.DataGridView()
        Me.Panel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        CType(Me.dgvChiTietHoaDon, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel3.SuspendLayout()
        CType(Me.dgvHoaDon, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1469, 128)
        Me.Panel1.TabIndex = 0
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 28.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(163, Byte))
        Me.Label1.Location = New System.Drawing.Point(510, 38)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(391, 62)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Quản lý hóa đơn"
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.txtTongTien)
        Me.Panel2.Controls.Add(Me.lblTongTien)
        Me.Panel2.Controls.Add(Me.Label4)
        Me.Panel2.Controls.Add(Me.dgvChiTietHoaDon)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel2.Location = New System.Drawing.Point(0, 462)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(1469, 338)
        Me.Panel2.TabIndex = 1
        '
        'txtTongTien
        '
        Me.txtTongTien.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTongTien.Location = New System.Drawing.Point(1206, 272)
        Me.txtTongTien.Name = "txtTongTien"
        Me.txtTongTien.ReadOnly = True
        Me.txtTongTien.Size = New System.Drawing.Size(218, 28)
        Me.txtTongTien.TabIndex = 3
        Me.txtTongTien.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'lblTongTien
        '
        Me.lblTongTien.AutoSize = True
        Me.lblTongTien.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTongTien.Location = New System.Drawing.Point(1039, 270)
        Me.lblTongTien.Name = "lblTongTien"
        Me.lblTongTien.Size = New System.Drawing.Size(115, 29)
        Me.lblTongTien.TabIndex = 2
        Me.lblTongTien.Text = "Tổng tiền"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Segoe UI", 16.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(14, 23)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(230, 38)
        Me.Label4.TabIndex = 1
        Me.Label4.Text = "Chi tiết hóa đơn"
        '
        'dgvChiTietHoaDon
        '
        Me.dgvChiTietHoaDon.BackgroundColor = System.Drawing.Color.Gainsboro
        Me.dgvChiTietHoaDon.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvChiTietHoaDon.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvChiTietHoaDon.Location = New System.Drawing.Point(0, 0)
        Me.dgvChiTietHoaDon.Name = "dgvChiTietHoaDon"
        Me.dgvChiTietHoaDon.RowHeadersWidth = 51
        Me.dgvChiTietHoaDon.RowTemplate.Height = 24
        Me.dgvChiTietHoaDon.Size = New System.Drawing.Size(1469, 338)
        Me.dgvChiTietHoaDon.TabIndex = 0
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.Label2)
        Me.Panel3.Controls.Add(Me.dgvHoaDon)
        Me.Panel3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel3.Location = New System.Drawing.Point(0, 128)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(1469, 334)
        Me.Panel3.TabIndex = 2
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Segoe UI", 16.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(14, 17)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(270, 38)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Danh sách hóa đơn"
        '
        'dgvHoaDon
        '
        Me.dgvHoaDon.BackgroundColor = System.Drawing.Color.Gainsboro
        Me.dgvHoaDon.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvHoaDon.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvHoaDon.Location = New System.Drawing.Point(0, 0)
        Me.dgvHoaDon.Name = "dgvHoaDon"
        Me.dgvHoaDon.RowHeadersWidth = 51
        Me.dgvHoaDon.RowTemplate.Height = 24
        Me.dgvHoaDon.Size = New System.Drawing.Size(1469, 334)
        Me.dgvHoaDon.TabIndex = 0
        '
        'UC_HoaDon
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.Panel3)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Name = "UC_HoaDon"
        Me.Size = New System.Drawing.Size(1469, 800)
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        CType(Me.dgvChiTietHoaDon, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel3.ResumeLayout(False)
        Me.Panel3.PerformLayout()
        CType(Me.dgvHoaDon, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents Panel2 As Panel
    Friend WithEvents dgvChiTietHoaDon As DataGridView
    Friend WithEvents Panel3 As Panel
    Friend WithEvents dgvHoaDon As DataGridView
    Friend WithEvents Label4 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txtTongTien As TextBox
    Friend WithEvents lblTongTien As Label
End Class
