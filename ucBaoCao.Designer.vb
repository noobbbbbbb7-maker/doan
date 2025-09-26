<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class ucBaoCao
    Inherits System.Windows.Forms.UserControl

    'UserControl overrides dispose to clean up component list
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

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.dgvBaoCao = New System.Windows.Forms.DataGridView()
        Me.cboLoaiBaoCao = New System.Windows.Forms.ComboBox()
        Me.btnThongKe = New System.Windows.Forms.Button()
        Me.cboLop = New System.Windows.Forms.ComboBox()
        Me.lblChonLop = New System.Windows.Forms.Label()
        CType(Me.dgvBaoCao, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblTitle
        '
        Me.lblTitle.AutoSize = True
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblTitle.Location = New System.Drawing.Point(280, 20)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(211, 25)
        Me.lblTitle.TabIndex = 0
        Me.lblTitle.Text = "BÁO CÁO – THỐNG KÊ"
        '
        'dgvBaoCao
        '
        Me.dgvBaoCao.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvBaoCao.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvBaoCao.Location = New System.Drawing.Point(50, 120)
        Me.dgvBaoCao.Name = "dgvBaoCao"
        Me.dgvBaoCao.Size = New System.Drawing.Size(700, 300)
        Me.dgvBaoCao.TabIndex = 1
        '
        'cboLoaiBaoCao
        '
        Me.cboLoaiBaoCao.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboLoaiBaoCao.Items.AddRange(New Object() {"Thống kê HS giỏi / yếu", "Bảng điểm theo lớp"})
        Me.cboLoaiBaoCao.Location = New System.Drawing.Point(50, 70)
        Me.cboLoaiBaoCao.Name = "cboLoaiBaoCao"
        Me.cboLoaiBaoCao.Size = New System.Drawing.Size(250, 21)
        Me.cboLoaiBaoCao.TabIndex = 2
        '
        'btnThongKe
        '
        Me.btnThongKe.Location = New System.Drawing.Point(600, 70)
        Me.btnThongKe.Name = "btnThongKe"
        Me.btnThongKe.Size = New System.Drawing.Size(100, 30)
        Me.btnThongKe.TabIndex = 5
        Me.btnThongKe.Text = "Thống kê"
        '
        'cboLop
        '
        Me.cboLop.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboLop.Location = New System.Drawing.Point(380, 70)
        Me.cboLop.Name = "cboLop"
        Me.cboLop.Size = New System.Drawing.Size(200, 21)
        Me.cboLop.TabIndex = 3
        '
        'lblChonLop
        '
        Me.lblChonLop.AutoSize = True
        Me.lblChonLop.Location = New System.Drawing.Point(330, 75)
        Me.lblChonLop.Name = "lblChonLop"
        Me.lblChonLop.Size = New System.Drawing.Size(52, 13)
        Me.lblChonLop.TabIndex = 4
        Me.lblChonLop.Text = "Chọn lớp:"
        '
        'ucBaoCao
        '
        Me.Controls.Add(Me.lblTitle)
        Me.Controls.Add(Me.dgvBaoCao)
        Me.Controls.Add(Me.cboLoaiBaoCao)
        Me.Controls.Add(Me.cboLop)
        Me.Controls.Add(Me.lblChonLop)
        Me.Controls.Add(Me.btnThongKe)
        Me.Name = "ucBaoCao"
        Me.Size = New System.Drawing.Size(922, 478)
        CType(Me.dgvBaoCao, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblTitle As Label
    Friend WithEvents dgvBaoCao As DataGridView
    Friend WithEvents cboLoaiBaoCao As ComboBox
    Friend WithEvents btnThongKe As Button
    Friend WithEvents cboLop As ComboBox
    Friend WithEvents lblChonLop As Label
End Class
