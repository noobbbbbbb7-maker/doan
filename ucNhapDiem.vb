Imports System.Data.SqlClient

Public Class ucNhapDiem

    ' Kết nối SQL
    Private connectionString As String = "Data Source=DESKTOP-15CO6TL\MSSQLSERVER01;Initial Catalog=QL_SinhVien;Integrated Security=True;Encrypt=True;TrustServerCertificate=True"

    ' Hàm load dữ liệu vào DataGridView
    Private Sub LoadData()
        Using conn As New SqlConnection(connectionString)
            Dim query As String = "SELECT MaDiem, MaHS, MonHoc, DiemMieng, DiemGiuaKy, DiemCuoiKy, DiemTB FROM Diem"
            Dim adapter As New SqlDataAdapter(query, conn)
            Dim table As New DataTable()
            adapter.Fill(table)
            dgvDiem.DataSource = table
        End Using
    End Sub

    '=== Sự kiện hiển thị dữ liệu ===
    Private Sub btnHienThi_Click(sender As Object, e As EventArgs) Handles btnHienThi.Click
        LoadData()
    End Sub

    '=== Thêm dữ liệu ===
    Private Sub btnThem_Click(sender As Object, e As EventArgs) Handles btnThem.Click
        Try
            Using conn As New SqlConnection(connectionString)
                conn.Open()
                Dim query As String = "INSERT INTO Diem(MaHS, MonHoc, DiemMieng, DiemGiuaKy, DiemCuoiKy) 
                                       VALUES (@MaHS, @MonHoc, @DiemMieng, @DiemGiuaKy, @DiemCuoiKy)"
                Using cmd As New SqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@MaHS", txtMaHS.Text)
                    cmd.Parameters.AddWithValue("@MonHoc", txtMonHoc.Text)
                    cmd.Parameters.AddWithValue("@DiemMieng", txtDiemMieng.Text)
                    cmd.Parameters.AddWithValue("@DiemGiuaKy", txtDiemGiuaKy.Text)
                    cmd.Parameters.AddWithValue("@DiemCuoiKy", txtDiemCuoiKy.Text)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            MessageBox.Show("Thêm điểm thành công!")
            LoadData()
        Catch ex As Exception
            MessageBox.Show("Lỗi khi thêm: " & ex.Message)
        End Try
    End Sub

    '=== Sửa dữ liệu ===
    Private Sub btnSua_Click(sender As Object, e As EventArgs) Handles btnSua.Click
        Try
            If dgvDiem.CurrentRow Is Nothing Then
                MessageBox.Show("Vui lòng chọn dòng cần sửa.")
                Return
            End If

            Dim maDiem As Integer = dgvDiem.CurrentRow.Cells("MaDiem").Value

            Using conn As New SqlConnection(connectionString)
                conn.Open()
                Dim query As String = "UPDATE Diem 
                                       SET MaHS=@MaHS, MonHoc=@MonHoc, DiemMieng=@DiemMieng, 
                                           DiemGiuaKy=@DiemGiuaKy, DiemCuoiKy=@DiemCuoiKy
                                       WHERE MaDiem=@MaDiem"
                Using cmd As New SqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@MaHS", txtMaHS.Text)
                    cmd.Parameters.AddWithValue("@MonHoc", txtMonHoc.Text)
                    cmd.Parameters.AddWithValue("@DiemMieng", txtDiemMieng.Text)
                    cmd.Parameters.AddWithValue("@DiemGiuaKy", txtDiemGiuaKy.Text)
                    cmd.Parameters.AddWithValue("@DiemCuoiKy", txtDiemCuoiKy.Text)
                    cmd.Parameters.AddWithValue("@MaDiem", maDiem)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            MessageBox.Show("Cập nhật thành công!")
            LoadData()
        Catch ex As Exception
            MessageBox.Show("Lỗi khi sửa: " & ex.Message)
        End Try
    End Sub

    '=== Xóa dữ liệu ===
    Private Sub btnXoa_Click(sender As Object, e As EventArgs) Handles btnXoa.Click
        Try
            If dgvDiem.CurrentRow Is Nothing Then
                MessageBox.Show("Vui lòng chọn dòng cần xóa.")
                Return
            End If

            Dim maDiem As Integer = dgvDiem.CurrentRow.Cells("MaDiem").Value

            Using conn As New SqlConnection(connectionString)
                conn.Open()
                Dim query As String = "DELETE FROM Diem WHERE MaDiem=@MaDiem"
                Using cmd As New SqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@MaDiem", maDiem)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            MessageBox.Show("Xóa thành công!")
            LoadData()
        Catch ex As Exception
            MessageBox.Show("Lỗi khi xóa: " & ex.Message)
        End Try
    End Sub

    '=== Khi chọn dòng trên DataGridView thì load vào TextBox ===
    Private Sub dgvDiem_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvDiem.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvDiem.Rows(e.RowIndex)
            txtMaHS.Text = row.Cells("MaHS").Value.ToString()
            txtMonHoc.Text = row.Cells("MonHoc").Value.ToString()
            txtDiemMieng.Text = row.Cells("DiemMieng").Value.ToString()
            txtDiemGiuaKy.Text = row.Cells("DiemGiuaKy").Value.ToString()
            txtDiemCuoiKy.Text = row.Cells("DiemCuoiKy").Value.ToString()
            txtDiemTB.Text = row.Cells("DiemTB").Value.ToString()
        End If
    End Sub

End Class
