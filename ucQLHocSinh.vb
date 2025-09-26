Imports System.Data.SqlClient

Public Class ucQLHocSinh
    Dim connectionString As String = "Data Source=DESKTOP-15CO6TL\MSSQLSERVER01;Initial Catalog=QL_SinhVien;Integrated Security=True;Encrypt=True;TrustServerCertificate=True"
    Dim connection As SqlConnection
    Dim adapter As SqlDataAdapter
    Dim table As DataTable

    ' Load dữ liệu từ SQL
    Private Sub LoadData()
        connection = New SqlConnection(connectionString)
        adapter = New SqlDataAdapter("SELECT MaHS, HoTen, NgaySinh, GioiTinh, DiaChi, MaLop FROM HocSinh", connection)
        table = New DataTable()
        adapter.Fill(table)
        dgvHocSinh.DataSource = table
    End Sub

    ' Khi UserControl load
    Private Sub ucQLHocSinh_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData()
    End Sub

    ' Nút Thêm
    Private Sub btnThem_Click(sender As Object, e As EventArgs) Handles btnThem.Click
        Dim query As String = "INSERT INTO HocSinh (MaHS, HoTen, NgaySinh, GioiTinh, DiaChi, MaLop) VALUES (@MaHS, @HoTen, @NgaySinh, @GioiTinh, @DiaChi, @MaLop)"
        Using conn As New SqlConnection(connectionString)
            Using cmd As New SqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@MaHS", txtMaHS.Text)
                cmd.Parameters.AddWithValue("@HoTen", txtHoTen.Text)
                cmd.Parameters.AddWithValue("@NgaySinh", dtpNgaySinh.Value)
                cmd.Parameters.AddWithValue("@GioiTinh", cboGioiTinh.Text)
                cmd.Parameters.AddWithValue("@DiaChi", txtDiaChi.Text)
                cmd.Parameters.AddWithValue("@MaLop", txtMaLop.Text)
                conn.Open()
                cmd.ExecuteNonQuery()
            End Using
        End Using
        LoadData()
    End Sub

    ' Nút Sửa
    Private Sub btnSua_Click(sender As Object, e As EventArgs) Handles btnSua.Click
        Dim query As String = "UPDATE HocSinh SET HoTen=@HoTen, NgaySinh=@NgaySinh, GioiTinh=@GioiTinh, DiaChi=@DiaChi, MaLop=@MaLop WHERE MaHS=@MaHS"
        Using conn As New SqlConnection(connectionString)
            Using cmd As New SqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@MaHS", txtMaHS.Text)
                cmd.Parameters.AddWithValue("@HoTen", txtHoTen.Text)
                cmd.Parameters.AddWithValue("@NgaySinh", dtpNgaySinh.Value)
                cmd.Parameters.AddWithValue("@GioiTinh", cboGioiTinh.Text)
                cmd.Parameters.AddWithValue("@DiaChi", txtDiaChi.Text)
                cmd.Parameters.AddWithValue("@MaLop", txtMaLop.Text)
                conn.Open()
                cmd.ExecuteNonQuery()
            End Using
        End Using
        LoadData()
    End Sub

    ' Nút Xóa
    Private Sub btnXoa_Click(sender As Object, e As EventArgs) Handles btnXoa.Click
        Dim query As String = "DELETE FROM HocSinh WHERE MaHS=@MaHS"
        Using conn As New SqlConnection(connectionString)
            Using cmd As New SqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@MaHS", txtMaHS.Text)
                conn.Open()
                cmd.ExecuteNonQuery()
            End Using
        End Using
        LoadData()
    End Sub

    ' Click vào DataGridView thì hiện dữ liệu ra TextBox
    Private Sub dgvHocSinh_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvHocSinh.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvHocSinh.Rows(e.RowIndex)
            txtMaHS.Text = row.Cells("MaHS").Value.ToString()
            txtHoTen.Text = row.Cells("HoTen").Value.ToString()
            dtpNgaySinh.Value = Convert.ToDateTime(row.Cells("NgaySinh").Value)
            cboGioiTinh.Text = row.Cells("GioiTinh").Value.ToString()
            txtDiaChi.Text = row.Cells("DiaChi").Value.ToString()
            txtMaLop.Text = row.Cells("MaLop").Value.ToString()
        End If
    End Sub

    ' Nút Tìm kiếm
    Private Sub btnTimKiem_Click(sender As Object, e As EventArgs) Handles btnTimKiem.Click
        Dim query As String = "SELECT * FROM HocSinh WHERE HoTen LIKE @HoTen"
        Using conn As New SqlConnection(connectionString)
            Using adapter As New SqlDataAdapter(query, conn)
                adapter.SelectCommand.Parameters.AddWithValue("@HoTen", "%" & txtTimKiem.Text & "%")
                Dim dt As New DataTable()
                adapter.Fill(dt)
                dgvHocSinh.DataSource = dt
            End Using
        End Using
    End Sub
End Class

