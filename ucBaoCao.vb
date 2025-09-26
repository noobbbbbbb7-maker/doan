Imports System.Data.SqlClient

Public Class ucBaoCao
    Dim conn As SqlConnection = New SqlConnection("Data Source=DESKTOP-15CO6TL\MSSQLSERVER01;Initial Catalog=QL_SinhVien;Integrated Security=True;Encrypt=True;TrustServerCertificate=True")

    Private Sub ucBaoCao_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadLop()
    End Sub

    Private Sub LoadLop()
        Dim cmd As New SqlCommand("SELECT MaLop, TenLop FROM Lop", conn)
        Dim adapter As New SqlDataAdapter(cmd)
        Dim dt As New DataTable()
        adapter.Fill(dt)

        cboLop.DataSource = dt
        cboLop.DisplayMember = "TenLop"
        cboLop.ValueMember = "MaLop"
    End Sub

    Private Sub btnThongKe_Click(sender As Object, e As EventArgs) Handles btnThongKe.Click
        Dim sql As String = ""
        If cboLoaiBaoCao.SelectedIndex = 0 Then
            ' Thống kê HS giỏi / yếu
            sql = "SELECT L.MaLop, L.TenLop,
                          SUM(CASE WHEN D.DiemTB >= 8.0 THEN 1 ELSE 0 END) AS SoHocSinhGioi,
                          SUM(CASE WHEN D.DiemTB < 5.0 THEN 1 ELSE 0 END) AS SoHocSinhYeu
                   FROM Diem D
                   JOIN HocSinh HS ON D.MaHS = HS.MaHS
                   JOIN Lop L ON HS.MaLop = L.MaLop
                   WHERE L.MaLop = @MaLop
                   GROUP BY L.MaLop, L.TenLop"
        ElseIf cboLoaiBaoCao.SelectedIndex = 1 Then
            ' Bảng điểm theo lớp
            sql = "SELECT HS.MaHS, HS.HoTen, D.MonHoc, D.DiemMieng, D.DiemGiuaKy, D.DiemCuoiKy, D.DiemTB
                   FROM Diem D
                   JOIN HocSinh HS ON D.MaHS = HS.MaHS
                   WHERE HS.MaLop = @MaLop"
        End If

        Dim cmd As New SqlCommand(sql, conn)
        cmd.Parameters.AddWithValue("@MaLop", cboLop.SelectedValue)

        Dim adapter As New SqlDataAdapter(cmd)
        Dim dt As New DataTable()
        adapter.Fill(dt)

        dgvBaoCao.DataSource = dt
    End Sub
End Class
