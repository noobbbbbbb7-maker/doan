<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class ucKTKL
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

    'NOTE: The following procedure is required by the Windows Form Designer
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.lblMaKTKL = New System.Windows.Forms.Label()
        Me.txtMaKTKL = New System.Windows.Forms.TextBox()
        Me.lblMaHS = New System.Windows.Forms.Label()
        Me.txtMaHS = New System.Windows.Forms.TextBox()
        Me.lblNgay = New System.Windows.Forms.Label()
        Me.dtpNgay = New System.Windows.Forms.DateTimePicker()
        Me.lblHinhThuc = New System.Windows.Forms.Label()
        Me.txtHinhThuc = New System.Windows.Forms.TextBox()
        Me.lblNoiDung = New System.Windows.Forms.Label()
        Me.txtNoiDung = New System.Windows.Forms.TextBox()
        Me.btnThem = New System.Windows.Forms.Button()
        Me.btnSua = New System.Windows.Forms.Button()
        Me.btnXoa = New System.Windows.Forms.Button()
        Me.btnLamMoi = New System.Windows.Forms.Button()
        Me.dgvKTKL = New System.Windows.Forms.DataGridView()
        CType(Me.dgvKTKL, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblTitle
        '
        Me.lblTitle.AutoSize = True
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblTitle.Location = New System.Drawing.Point(280, 10)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(283, 25)
        Me.lblTitle.TabIndex = 0
        Me.lblTitle.Text = "Quản lý Khen thưởng – Kỷ luật"
        '
        'lblMaKTKL
        '
        Me.lblMaKTKL.AutoSize = True
        Me.lblMaKTKL.Location = New System.Drawing.Point(20, 60)
        Me.lblMaKTKL.Name = "lblMaKTKL"
        Me.lblMaKTKL.Size = New System.Drawing.Size(52, 13)
        Me.lblMaKTKL.TabIndex = 1
        Me.lblMaKTKL.Text = "Mã KTKL"
        '
        'txtMaKTKL
        '
        Me.txtMaKTKL.Location = New System.Drawing.Point(100, 57)
        Me.txtMaKTKL.Name = "txtMaKTKL"
        Me.txtMaKTKL.Size = New System.Drawing.Size(150, 20)
        Me.txtMaKTKL.TabIndex = 2
        '
        'lblMaHS
        '
        Me.lblMaHS.AutoSize = True
        Me.lblMaHS.Location = New System.Drawing.Point(20, 95)
        Me.lblMaHS.Name = "lblMaHS"
        Me.lblMaHS.Size = New System.Drawing.Size(40, 13)
        Me.lblMaHS.TabIndex = 3
        Me.lblMaHS.Text = "Mã HS"
        '
        'txtMaHS
        '
        Me.txtMaHS.Location = New System.Drawing.Point(100, 92)
        Me.txtMaHS.Name = "txtMaHS"
        Me.txtMaHS.Size = New System.Drawing.Size(150, 20)
        Me.txtMaHS.TabIndex = 4
        '
        'lblNgay
        '
        Me.lblNgay.AutoSize = True
        Me.lblNgay.Location = New System.Drawing.Point(20, 130)
        Me.lblNgay.Name = "lblNgay"
        Me.lblNgay.Size = New System.Drawing.Size(32, 13)
        Me.lblNgay.TabIndex = 5
        Me.lblNgay.Text = "Ngày"
        '
        'dtpNgay
        '
        Me.dtpNgay.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpNgay.Location = New System.Drawing.Point(100, 127)
        Me.dtpNgay.Name = "dtpNgay"
        Me.dtpNgay.Size = New System.Drawing.Size(150, 20)
        Me.dtpNgay.TabIndex = 6
        '
        'lblHinhThuc
        '
        Me.lblHinhThuc.AutoSize = True
        Me.lblHinhThuc.Location = New System.Drawing.Point(20, 165)
        Me.lblHinhThuc.Name = "lblHinhThuc"
        Me.lblHinhThuc.Size = New System.Drawing.Size(53, 13)
        Me.lblHinhThuc.TabIndex = 7
        Me.lblHinhThuc.Text = "Hình thức"
        '
        'txtHinhThuc
        '
        Me.txtHinhThuc.Location = New System.Drawing.Point(100, 162)
        Me.txtHinhThuc.Name = "txtHinhThuc"
        Me.txtHinhThuc.Size = New System.Drawing.Size(200, 20)
        Me.txtHinhThuc.TabIndex = 8
        '
        'lblNoiDung
        '
        Me.lblNoiDung.AutoSize = True
        Me.lblNoiDung.Location = New System.Drawing.Point(20, 200)
        Me.lblNoiDung.Name = "lblNoiDung"
        Me.lblNoiDung.Size = New System.Drawing.Size(50, 13)
        Me.lblNoiDung.TabIndex = 9
        Me.lblNoiDung.Text = "Nội dung"
        '
        'txtNoiDung
        '
        Me.txtNoiDung.Location = New System.Drawing.Point(100, 197)
        Me.txtNoiDung.Multiline = True
        Me.txtNoiDung.Name = "txtNoiDung"
        Me.txtNoiDung.Size = New System.Drawing.Size(250, 60)
        Me.txtNoiDung.TabIndex = 10
        '
        'btnThem
        '
        Me.btnThem.Location = New System.Drawing.Point(400, 57)
        Me.btnThem.Name = "btnThem"
        Me.btnThem.Size = New System.Drawing.Size(75, 30)
        Me.btnThem.TabIndex = 11
        Me.btnThem.Text = "Thêm"
        Me.btnThem.UseVisualStyleBackColor = True
        '
        'btnSua
        '
        Me.btnSua.Location = New System.Drawing.Point(400, 97)
        Me.btnSua.Name = "btnSua"
        Me.btnSua.Size = New System.Drawing.Size(75, 30)
        Me.btnSua.TabIndex = 12
        Me.btnSua.Text = "Sửa"
        Me.btnSua.UseVisualStyleBackColor = True
        '
        'btnXoa
        '
        Me.btnXoa.Location = New System.Drawing.Point(400, 137)
        Me.btnXoa.Name = "btnXoa"
        Me.btnXoa.Size = New System.Drawing.Size(75, 30)
        Me.btnXoa.TabIndex = 13
        Me.btnXoa.Text = "Xóa"
        Me.btnXoa.UseVisualStyleBackColor = True
        '
        'btnLamMoi
        '
        Me.btnLamMoi.Location = New System.Drawing.Point(400, 177)
        Me.btnLamMoi.Name = "btnLamMoi"
        Me.btnLamMoi.Size = New System.Drawing.Size(75, 30)
        Me.btnLamMoi.TabIndex = 14
        Me.btnLamMoi.Text = "Làm mới"
        Me.btnLamMoi.UseVisualStyleBackColor = True
        '
        'dgvKTKL
        '
        Me.dgvKTKL.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvKTKL.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvKTKL.Location = New System.Drawing.Point(20, 280)
        Me.dgvKTKL.Name = "dgvKTKL"
        Me.dgvKTKL.Size = New System.Drawing.Size(731, 200)
        Me.dgvKTKL.TabIndex = 15
        '
        'ucKTKL
        '
        Me.Controls.Add(Me.lblTitle)
        Me.Controls.Add(Me.lblMaKTKL)
        Me.Controls.Add(Me.txtMaKTKL)
        Me.Controls.Add(Me.lblMaHS)
        Me.Controls.Add(Me.txtMaHS)
        Me.Controls.Add(Me.lblNgay)
        Me.Controls.Add(Me.dtpNgay)
        Me.Controls.Add(Me.lblHinhThuc)
        Me.Controls.Add(Me.txtHinhThuc)
        Me.Controls.Add(Me.lblNoiDung)
        Me.Controls.Add(Me.txtNoiDung)
        Me.Controls.Add(Me.btnThem)
        Me.Controls.Add(Me.btnSua)
        Me.Controls.Add(Me.btnXoa)
        Me.Controls.Add(Me.btnLamMoi)
        Me.Controls.Add(Me.dgvKTKL)
        Me.Name = "ucKTKL"
        Me.Size = New System.Drawing.Size(924, 551)
        CType(Me.dgvKTKL, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblTitle As Label
    Friend WithEvents lblMaKTKL As Label
    Friend WithEvents txtMaKTKL As TextBox
    Friend WithEvents lblMaHS As Label
    Friend WithEvents txtMaHS As TextBox
    Friend WithEvents lblNgay As Label
    Friend WithEvents dtpNgay As DateTimePicker
    Friend WithEvents lblHinhThuc As Label
    Friend WithEvents txtHinhThuc As TextBox
    Friend WithEvents lblNoiDung As Label
    Friend WithEvents txtNoiDung As TextBox
    Friend WithEvents btnThem As Button
    Friend WithEvents btnSua As Button
    Friend WithEvents btnXoa As Button
    Friend WithEvents btnLamMoi As Button
    Friend WithEvents dgvKTKL As DataGridView
End Class
