Imports System.Data.SqlClient

Public Class ucKTKL
    Dim connectionString As String = "Data Source=DESKTOP-15CO6TL\MSSQLSERVER01;Initial Catalog=QL_SinhVien;Integrated Security=True;Encrypt=True;TrustServerCertificate=True"
    Dim conn As SqlConnection
    Dim da As SqlDataAdapter
    Dim dt As DataTable

    Private Sub ucKTKL_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData()
    End Sub

    'Load dữ liệu vào DataGridView
    Private Sub LoadData()
        Try
            conn = New SqlConnection(connectionString)
            conn.Open()
            da = New SqlDataAdapter("SELECT * FROM KTKL", conn)
            dt = New DataTable()
            da.Fill(dt)
            dgvKTKL.DataSource = dt
            conn.Close()
        Catch ex As Exception
            MessageBox.Show("Lỗi tải dữ liệu: " & ex.Message)
        End Try
    End Sub

    'Làm mới input
    Private Sub ClearInput()
        txtMaKTKL.Clear()
        txtMaHS.Clear()
        dtpNgay.Value = DateTime.Now
        txtHinhThuc.Clear()
        txtNoiDung.Clear()
    End Sub

    'Thêm
    Private Sub btnThem_Click(sender As Object, e As EventArgs) Handles btnThem.Click
        Try
            Using conn As New SqlConnection(connectionString)
                conn.Open()
                Dim sql As String = "INSERT INTO KTKL (MaHS, Ngay, HinhThuc, NoiDung) VALUES (@MaHS, @Ngay, @HinhThuc, @NoiDung)"
                Using cmd As New SqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@MaHS", txtMaHS.Text)
                    cmd.Parameters.AddWithValue("@Ngay", dtpNgay.Value)
                    cmd.Parameters.AddWithValue("@HinhThuc", txtHinhThuc.Text)
                    cmd.Parameters.AddWithValue("@NoiDung", txtNoiDung.Text)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            MessageBox.Show("Thêm thành công!")
            LoadData()
            ClearInput()
        Catch ex As Exception
            MessageBox.Show("Lỗi thêm: " & ex.Message)
        End Try
    End Sub

    'Sửa
    Private Sub btnSua_Click(sender As Object, e As EventArgs) Handles btnSua.Click
        If txtMaKTKL.Text = "" Then
            MessageBox.Show("Vui lòng chọn bản ghi để sửa!")
            Return
        End If

        Try
            Using conn As New SqlConnection(connectionString)
                conn.Open()
                Dim sql As String = "UPDATE KTKL SET MaHS=@MaHS, Ngay=@Ngay, HinhThuc=@HinhThuc, NoiDung=@NoiDung WHERE MaKTKL=@MaKTKL"
                Using cmd As New SqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@MaHS", txtMaHS.Text)
                    cmd.Parameters.AddWithValue("@Ngay", dtpNgay.Value)
                    cmd.Parameters.AddWithValue("@HinhThuc", txtHinhThuc.Text)
                    cmd.Parameters.AddWithValue("@NoiDung", txtNoiDung.Text)
                    cmd.Parameters.AddWithValue("@MaKTKL", txtMaKTKL.Text)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            MessageBox.Show("Sửa thành công!")
            LoadData()
            ClearInput()
        Catch ex As Exception
            MessageBox.Show("Lỗi sửa: " & ex.Message)
        End Try
    End Sub

    'Xóa
    Private Sub btnXoa_Click(sender As Object, e As EventArgs) Handles btnXoa.Click
        If txtMaKTKL.Text = "" Then
            MessageBox.Show("Vui lòng chọn bản ghi để xóa!")
            Return
        End If

        Try
            Using conn As New SqlConnection(connectionString)
                conn.Open()
                Dim sql As String = "DELETE FROM KTKL WHERE MaKTKL=@MaKTKL"
                Using cmd As New SqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@MaKTKL", txtMaKTKL.Text)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            MessageBox.Show("Xóa thành công!")
            LoadData()
            ClearInput()
        Catch ex As Exception
            MessageBox.Show("Lỗi xóa: " & ex.Message)
        End Try
    End Sub

    'Làm mới
    Private Sub btnLamMoi_Click(sender As Object, e As EventArgs) Handles btnLamMoi.Click
        ClearInput()
        LoadData()
    End Sub

    'Click chọn row -> hiển thị lên textbox
    Private Sub dgvKTKL_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvKTKL.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvKTKL.Rows(e.RowIndex)
            txtMaKTKL.Text = row.Cells("MaKTKL").Value.ToString()
            txtMaHS.Text = row.Cells("MaHS").Value.ToString()
            dtpNgay.Value = Convert.ToDateTime(row.Cells("Ngay").Value)
            txtHinhThuc.Text = row.Cells("HinhThuc").Value.ToString()
            txtNoiDung.Text = row.Cells("NoiDung").Value.ToString()
        End If
    End Sub
End Class
