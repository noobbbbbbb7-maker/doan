Imports System.Data.SqlClient

Public Class ucQuanLyLop
    Dim connectionString As String = "Data Source=DESKTOP-15CO6TL\MSSQLSERVER01;Initial Catalog=QL_SinhVien;Integrated Security=True;Encrypt=True;TrustServerCertificate=True"
    Dim connection As SqlConnection
    Dim adapter As SqlDataAdapter
    Dim table As DataTable

    ' Load dữ liệu
    Private Sub LoadData()
        connection = New SqlConnection(connectionString)
        adapter = New SqlDataAdapter("SELECT MaLop, TenLop, GVCN FROM Lop", connection)
        table = New DataTable()
        adapter.Fill(table)
        dgvLop.DataSource = table
    End Sub

    Private Sub ucQuanLyLop_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData()
    End Sub

    ' Thêm
    Private Sub btnThem_Click(sender As Object, e As EventArgs) Handles btnThem.Click
        Dim query As String = "INSERT INTO Lop (TenLop, GVCN) VALUES (@TenLop, @GVCN)"
        Using conn As New SqlConnection(connectionString)
            Using cmd As New SqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@TenLop", txtTenLop.Text)
                cmd.Parameters.AddWithValue("@GVCN", txtGVCN.Text)
                conn.Open()
                cmd.ExecuteNonQuery()
            End Using
        End Using
        LoadData()
    End Sub

    ' Sửa
    Private Sub btnSua_Click(sender As Object, e As EventArgs) Handles btnSua.Click
        Dim query As String = "UPDATE Lop SET TenLop=@TenLop, GVCN=@GVCN WHERE MaLop=@MaLop"
        Using conn As New SqlConnection(connectionString)
            Using cmd As New SqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@MaLop", txtMaLop.Text)
                cmd.Parameters.AddWithValue("@TenLop", txtTenLop.Text)
                cmd.Parameters.AddWithValue("@GVCN", txtGVCN.Text)
                conn.Open()
                cmd.ExecuteNonQuery()
            End Using
        End Using
        LoadData()
    End Sub

    ' Xóa
    Private Sub btnXoa_Click(sender As Object, e As EventArgs) Handles btnXoa.Click
        Dim query As String = "DELETE FROM Lop WHERE MaLop=@MaLop"
        Using conn As New SqlConnection(connectionString)
            Using cmd As New SqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@MaLop", txtMaLop.Text)
                conn.Open()
                cmd.ExecuteNonQuery()
            End Using
        End Using
        LoadData()
    End Sub

    ' Click vào DataGridView -> hiển thị dữ liệu
    Private Sub dgvLop_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvLop.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvLop.Rows(e.RowIndex)
            txtMaLop.Text = row.Cells("MaLop").Value.ToString()
            txtTenLop.Text = row.Cells("TenLop").Value.ToString()
            txtGVCN.Text = row.Cells("GVCN").Value.ToString()
        End If
    End Sub

    ' Tìm kiếm
    Private Sub btnTimKiem_Click(sender As Object, e As EventArgs) Handles btnTimKiem.Click
        Dim query As String = "SELECT * FROM Lop WHERE TenLop LIKE @TenLop"
        Using conn As New SqlConnection(connectionString)
            Using adapter As New SqlDataAdapter(query, conn)
                adapter.SelectCommand.Parameters.AddWithValue("@TenLop", "%" & txtTimKiem.Text & "%")
                Dim dt As New DataTable()
                adapter.Fill(dt)
                dgvLop.DataSource = dt
            End Using
        End Using
    End Sub
End Class
