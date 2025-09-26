
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class ucNhapDiem
    Inherits System.Windows.Forms.UserControl

    'UserControl overrides dispose to clean up the component list.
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

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.dgvDiem = New System.Windows.Forms.DataGridView()
        Me.txtMaHS = New System.Windows.Forms.TextBox()
        Me.txtMonHoc = New System.Windows.Forms.TextBox()
        Me.txtDiemMieng = New System.Windows.Forms.TextBox()
        Me.txtDiemGiuaKy = New System.Windows.Forms.TextBox()
        Me.txtDiemCuoiKy = New System.Windows.Forms.TextBox()
        Me.txtDiemTB = New System.Windows.Forms.TextBox()
        Me.btnThem = New System.Windows.Forms.Button()
        Me.btnSua = New System.Windows.Forms.Button()
        Me.btnXoa = New System.Windows.Forms.Button()
        Me.btnHienThi = New System.Windows.Forms.Button()
        Me.lblMaHS = New System.Windows.Forms.Label()
        Me.lblMonHoc = New System.Windows.Forms.Label()
        Me.lblDiemMieng = New System.Windows.Forms.Label()
        Me.lblDiemGiuaKy = New System.Windows.Forms.Label()
        Me.lblDiemCuoiKy = New System.Windows.Forms.Label()
        Me.lblDiemTB = New System.Windows.Forms.Label()
        CType(Me.dgvDiem, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dgvDiem
        '
        Me.dgvDiem.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvDiem.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvDiem.Location = New System.Drawing.Point(91, 246)
        Me.dgvDiem.Name = "dgvDiem"
        Me.dgvDiem.Size = New System.Drawing.Size(700, 250)
        Me.dgvDiem.TabIndex = 0
        '
        'txtMaHS
        '
        Me.txtMaHS.Location = New System.Drawing.Point(120, 20)
        Me.txtMaHS.Name = "txtMaHS"
        Me.txtMaHS.Size = New System.Drawing.Size(150, 20)
        Me.txtMaHS.TabIndex = 1
        '
        'txtMonHoc
        '
        Me.txtMonHoc.Location = New System.Drawing.Point(120, 60)
        Me.txtMonHoc.Name = "txtMonHoc"
        Me.txtMonHoc.Size = New System.Drawing.Size(150, 20)
        Me.txtMonHoc.TabIndex = 3
        '
        'txtDiemMieng
        '
        Me.txtDiemMieng.Location = New System.Drawing.Point(120, 100)
        Me.txtDiemMieng.Name = "txtDiemMieng"
        Me.txtDiemMieng.Size = New System.Drawing.Size(150, 20)
        Me.txtDiemMieng.TabIndex = 5
        '
        'txtDiemGiuaKy
        '
        Me.txtDiemGiuaKy.Location = New System.Drawing.Point(120, 140)
        Me.txtDiemGiuaKy.Name = "txtDiemGiuaKy"
        Me.txtDiemGiuaKy.Size = New System.Drawing.Size(150, 20)
        Me.txtDiemGiuaKy.TabIndex = 7
        '
        'txtDiemCuoiKy
        '
        Me.txtDiemCuoiKy.Location = New System.Drawing.Point(120, 180)
        Me.txtDiemCuoiKy.Name = "txtDiemCuoiKy"
        Me.txtDiemCuoiKy.Size = New System.Drawing.Size(150, 20)
        Me.txtDiemCuoiKy.TabIndex = 9
        '
        'txtDiemTB
        '
        Me.txtDiemTB.Location = New System.Drawing.Point(120, 220)
        Me.txtDiemTB.Name = "txtDiemTB"
        Me.txtDiemTB.ReadOnly = True
        Me.txtDiemTB.Size = New System.Drawing.Size(150, 20)
        Me.txtDiemTB.TabIndex = 11
        '
        'btnThem
        '
        Me.btnThem.Location = New System.Drawing.Point(320, 20)
        Me.btnThem.Name = "btnThem"
        Me.btnThem.Size = New System.Drawing.Size(100, 30)
        Me.btnThem.TabIndex = 12
        Me.btnThem.Text = "Thêm"
        '
        'btnSua
        '
        Me.btnSua.Location = New System.Drawing.Point(320, 60)
        Me.btnSua.Name = "btnSua"
        Me.btnSua.Size = New System.Drawing.Size(100, 30)
        Me.btnSua.TabIndex = 13
        Me.btnSua.Text = "Sửa"
        '
        'btnXoa
        '
        Me.btnXoa.Location = New System.Drawing.Point(320, 100)
        Me.btnXoa.Name = "btnXoa"
        Me.btnXoa.Size = New System.Drawing.Size(100, 30)
        Me.btnXoa.TabIndex = 14
        Me.btnXoa.Text = "Xóa"
        '
        'btnHienThi
        '
        Me.btnHienThi.Location = New System.Drawing.Point(320, 140)
        Me.btnHienThi.Name = "btnHienThi"
        Me.btnHienThi.Size = New System.Drawing.Size(100, 30)
        Me.btnHienThi.TabIndex = 15
        Me.btnHienThi.Text = "Hiển thị"
        '
        'lblMaHS
        '
        Me.lblMaHS.Location = New System.Drawing.Point(20, 20)
        Me.lblMaHS.Name = "lblMaHS"
        Me.lblMaHS.Size = New System.Drawing.Size(100, 23)
        Me.lblMaHS.TabIndex = 0
        Me.lblMaHS.Text = "Mã HS"
        '
        'lblMonHoc
        '
        Me.lblMonHoc.Location = New System.Drawing.Point(20, 60)
        Me.lblMonHoc.Name = "lblMonHoc"
        Me.lblMonHoc.Size = New System.Drawing.Size(100, 23)
        Me.lblMonHoc.TabIndex = 2
        Me.lblMonHoc.Text = "Môn học"
        '
        'lblDiemMieng
        '
        Me.lblDiemMieng.Location = New System.Drawing.Point(20, 100)
        Me.lblDiemMieng.Name = "lblDiemMieng"
        Me.lblDiemMieng.Size = New System.Drawing.Size(100, 23)
        Me.lblDiemMieng.TabIndex = 4
        Me.lblDiemMieng.Text = "Điểm miệng"
        '
        'lblDiemGiuaKy
        '
        Me.lblDiemGiuaKy.Location = New System.Drawing.Point(20, 140)
        Me.lblDiemGiuaKy.Name = "lblDiemGiuaKy"
        Me.lblDiemGiuaKy.Size = New System.Drawing.Size(100, 23)
        Me.lblDiemGiuaKy.TabIndex = 6
        Me.lblDiemGiuaKy.Text = "Điểm giữa kỳ"
        '
        'lblDiemCuoiKy
        '
        Me.lblDiemCuoiKy.Location = New System.Drawing.Point(20, 180)
        Me.lblDiemCuoiKy.Name = "lblDiemCuoiKy"
        Me.lblDiemCuoiKy.Size = New System.Drawing.Size(100, 23)
        Me.lblDiemCuoiKy.TabIndex = 8
        Me.lblDiemCuoiKy.Text = "Điểm cuối kỳ"
        '
        'lblDiemTB
        '
        Me.lblDiemTB.Location = New System.Drawing.Point(20, 220)
        Me.lblDiemTB.Name = "lblDiemTB"
        Me.lblDiemTB.Size = New System.Drawing.Size(100, 23)
        Me.lblDiemTB.TabIndex = 10
        Me.lblDiemTB.Text = "Điểm TB"
        '
        'ucNhapDiem
        '
        Me.Controls.Add(Me.lblMaHS)
        Me.Controls.Add(Me.txtMaHS)
        Me.Controls.Add(Me.lblMonHoc)
        Me.Controls.Add(Me.txtMonHoc)
        Me.Controls.Add(Me.lblDiemMieng)
        Me.Controls.Add(Me.txtDiemMieng)
        Me.Controls.Add(Me.lblDiemGiuaKy)
        Me.Controls.Add(Me.txtDiemGiuaKy)
        Me.Controls.Add(Me.lblDiemCuoiKy)
        Me.Controls.Add(Me.txtDiemCuoiKy)
        Me.Controls.Add(Me.lblDiemTB)
        Me.Controls.Add(Me.txtDiemTB)
        Me.Controls.Add(Me.btnThem)
        Me.Controls.Add(Me.btnSua)
        Me.Controls.Add(Me.btnXoa)
        Me.Controls.Add(Me.btnHienThi)
        Me.Controls.Add(Me.dgvDiem)
        Me.Name = "ucNhapDiem"
        Me.Size = New System.Drawing.Size(1074, 571)
        CType(Me.dgvDiem, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents dgvDiem As DataGridView
    Friend WithEvents txtMaHS As TextBox
    Friend WithEvents txtMonHoc As TextBox
    Friend WithEvents txtDiemMieng As TextBox
    Friend WithEvents txtDiemGiuaKy As TextBox
    Friend WithEvents txtDiemCuoiKy As TextBox
    Friend WithEvents txtDiemTB As TextBox
    Friend WithEvents btnThem As Button
    Friend WithEvents btnSua As Button
    Friend WithEvents btnXoa As Button
    Friend WithEvents btnHienThi As Button
    Friend WithEvents lblMaHS As Label
    Friend WithEvents lblMonHoc As Label
    Friend WithEvents lblDiemMieng As Label
    Friend WithEvents lblDiemGiuaKy As Label
    Friend WithEvents lblDiemCuoiKy As Label
    Friend WithEvents lblDiemTB As Label
End Class
