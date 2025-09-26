<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class ucQuanLyLop
    Inherits System.Windows.Forms.UserControl

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.dgvLop = New System.Windows.Forms.DataGridView()
        Me.lblMaLop = New System.Windows.Forms.Label()
        Me.lblTenLop = New System.Windows.Forms.Label()
        Me.lblGVCN = New System.Windows.Forms.Label()
        Me.txtMaLop = New System.Windows.Forms.TextBox()
        Me.txtTenLop = New System.Windows.Forms.TextBox()
        Me.txtGVCN = New System.Windows.Forms.TextBox()
        Me.btnThem = New System.Windows.Forms.Button()
        Me.btnSua = New System.Windows.Forms.Button()
        Me.btnXoa = New System.Windows.Forms.Button()
        Me.btnTimKiem = New System.Windows.Forms.Button()
        Me.txtTimKiem = New System.Windows.Forms.TextBox()
        CType(Me.dgvLop, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dgvLop
        '
        Me.dgvLop.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvLop.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvLop.Location = New System.Drawing.Point(353, 20)
        Me.dgvLop.Name = "dgvLop"
        Me.dgvLop.Size = New System.Drawing.Size(500, 221)
        Me.dgvLop.TabIndex = 0
        '
        'lblMaLop
        '
        Me.lblMaLop.AutoSize = True
        Me.lblMaLop.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblMaLop.Location = New System.Drawing.Point(69, 24)
        Me.lblMaLop.Name = "lblMaLop"
        Me.lblMaLop.Size = New System.Drawing.Size(62, 16)
        Me.lblMaLop.TabIndex = 1
        Me.lblMaLop.Text = "Mã Lớp:"
        '
        'lblTenLop
        '
        Me.lblTenLop.AutoSize = True
        Me.lblTenLop.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTenLop.Location = New System.Drawing.Point(69, 64)
        Me.lblTenLop.Name = "lblTenLop"
        Me.lblTenLop.Size = New System.Drawing.Size(68, 16)
        Me.lblTenLop.TabIndex = 2
        Me.lblTenLop.Text = "Tên Lớp:"
        '
        'lblGVCN
        '
        Me.lblGVCN.AutoSize = True
        Me.lblGVCN.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblGVCN.Location = New System.Drawing.Point(58, 104)
        Me.lblGVCN.Name = "lblGVCN"
        Me.lblGVCN.Size = New System.Drawing.Size(79, 16)
        Me.lblGVCN.TabIndex = 3
        Me.lblGVCN.Text = "Giáo Viên:"
        '
        'txtMaLop
        '
        Me.txtMaLop.Location = New System.Drawing.Point(150, 20)
        Me.txtMaLop.Name = "txtMaLop"
        Me.txtMaLop.ReadOnly = True
        Me.txtMaLop.Size = New System.Drawing.Size(131, 20)
        Me.txtMaLop.TabIndex = 4
        '
        'txtTenLop
        '
        Me.txtTenLop.Location = New System.Drawing.Point(150, 60)
        Me.txtTenLop.Name = "txtTenLop"
        Me.txtTenLop.Size = New System.Drawing.Size(131, 20)
        Me.txtTenLop.TabIndex = 5
        '
        'txtGVCN
        '
        Me.txtGVCN.Location = New System.Drawing.Point(150, 100)
        Me.txtGVCN.Name = "txtGVCN"
        Me.txtGVCN.Size = New System.Drawing.Size(131, 20)
        Me.txtGVCN.TabIndex = 6
        '
        'btnThem
        '
        Me.btnThem.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnThem.Location = New System.Drawing.Point(39, 140)
        Me.btnThem.Name = "btnThem"
        Me.btnThem.Size = New System.Drawing.Size(75, 23)
        Me.btnThem.TabIndex = 7
        Me.btnThem.Text = "Thêm"
        Me.btnThem.UseVisualStyleBackColor = True
        '
        'btnSua
        '
        Me.btnSua.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSua.Location = New System.Drawing.Point(139, 140)
        Me.btnSua.Name = "btnSua"
        Me.btnSua.Size = New System.Drawing.Size(75, 23)
        Me.btnSua.TabIndex = 8
        Me.btnSua.Text = "Sửa"
        Me.btnSua.UseVisualStyleBackColor = True
        '
        'btnXoa
        '
        Me.btnXoa.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnXoa.Location = New System.Drawing.Point(231, 140)
        Me.btnXoa.Name = "btnXoa"
        Me.btnXoa.Size = New System.Drawing.Size(75, 23)
        Me.btnXoa.TabIndex = 9
        Me.btnXoa.Text = "Xóa"
        Me.btnXoa.UseVisualStyleBackColor = True
        '
        'btnTimKiem
        '
        Me.btnTimKiem.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnTimKiem.Location = New System.Drawing.Point(626, 244)
        Me.btnTimKiem.Name = "btnTimKiem"
        Me.btnTimKiem.Size = New System.Drawing.Size(84, 23)
        Me.btnTimKiem.TabIndex = 10
        Me.btnTimKiem.Text = "Tìm kiếm"
        Me.btnTimKiem.UseVisualStyleBackColor = True
        '
        'txtTimKiem
        '
        Me.txtTimKiem.Location = New System.Drawing.Point(447, 244)
        Me.txtTimKiem.Name = "txtTimKiem"
        Me.txtTimKiem.Size = New System.Drawing.Size(147, 20)
        Me.txtTimKiem.TabIndex = 11
        '
        'ucQuanLyLop
        '
        Me.Controls.Add(Me.txtTimKiem)
        Me.Controls.Add(Me.btnTimKiem)
        Me.Controls.Add(Me.btnXoa)
        Me.Controls.Add(Me.btnSua)
        Me.Controls.Add(Me.btnThem)
        Me.Controls.Add(Me.txtGVCN)
        Me.Controls.Add(Me.txtTenLop)
        Me.Controls.Add(Me.txtMaLop)
        Me.Controls.Add(Me.lblGVCN)
        Me.Controls.Add(Me.lblTenLop)
        Me.Controls.Add(Me.lblMaLop)
        Me.Controls.Add(Me.dgvLop)
        Me.Name = "ucQuanLyLop"
        Me.Size = New System.Drawing.Size(959, 553)
        CType(Me.dgvLop, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents dgvLop As DataGridView
    Friend WithEvents lblMaLop As Label
    Friend WithEvents lblTenLop As Label
    Friend WithEvents lblGVCN As Label
    Friend WithEvents txtMaLop As TextBox
    Friend WithEvents txtTenLop As TextBox
    Friend WithEvents txtGVCN As TextBox
    Friend WithEvents btnThem As Button
    Friend WithEvents btnSua As Button
    Friend WithEvents btnXoa As Button
    Friend WithEvents btnTimKiem As Button
    Friend WithEvents txtTimKiem As TextBox
End Class
