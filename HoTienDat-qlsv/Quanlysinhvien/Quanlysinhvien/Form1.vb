Imports System.Data.SqlClient
Imports Microsoft.Data.SqlClient

Public Class Form1
    Public Property QuyenNguoiDung As String

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If QuyenNguoiDung = "User" Then
            ' Nếu là User thì ẩn một số chức năng quản trị
            btnQuanLyNguoiDung.Enabled = False
        ElseIf QuyenNguoiDung = "Admin" Then
            ' Admin có đầy đủ quyền
            btnQuanLyNguoiDung.Enabled = True
        End If
    End Sub

    Dim conn As New SqlConnection("Data Source=MSI\SQLEXPRESS;Initial Catalog=QuanLySinhVien;Integrated Security=True;Trust Server Certificate=True")

    ' Load dữ liệu
    Private Sub QuanLySinhVien_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData()

        ' Kiểm tra quyền
        Dim role As Integer = 0
        If Me.Tag IsNot Nothing Then
            role = Convert.ToInt32(Me.Tag)
        End If

        If role = 0 Then
            BtnXoa.Enabled = False
            BtnSua.Enabled = False
        End If
    End Sub

    Sub LoadData()
        Dim da As New SqlDataAdapter("SELECT * FROM SinhVien", conn)
        Dim dt As New DataTable()
        da.Fill(dt)
        dgvSinhVien.DataSource = dt
    End Sub

    ' Thêm
    Private Sub BtnThem_Click(sender As Object, e As EventArgs) Handles BtnThem.Click
        Try
            conn.Open()
            Dim sql As String = "INSERT INTO SinhVien (MaSV, HoTen, NgaySinh, DiaChi, Lop, GioiTinh, SDT) VALUES (@MaSV, @HoTen, @NgaySinh, @DiaChi, @Lop, @GioiTinh, @SDT)"
            Dim cmd As New SqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@MaSV", TxtMaSV.Text)
            cmd.Parameters.AddWithValue("@HoTen", TxtHoTen.Text)
            cmd.Parameters.AddWithValue("@NgaySinh", dtpNgaySinh.Value.Date)
            cmd.Parameters.AddWithValue("@DiaChi", TxtDiaChi.Text)
            cmd.Parameters.AddWithValue("@Lop", TxtLop.Text)
            cmd.Parameters.AddWithValue("@GioiTinh", TxtGioiTinh.Text)
            cmd.Parameters.AddWithValue("@SDT", TxtSDT.Text)
            cmd.ExecuteNonQuery()
            conn.Close()
            MessageBox.Show("Thêm thành công!")
            LoadData()
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message)
            conn.Close()
        End Try
    End Sub

    ' Sửa
    Private Sub BtnSua_Click(sender As Object, e As EventArgs) Handles BtnSua.Click
        Try
            conn.Open()
            Dim sql As String = "UPDATE SinhVien SET HoTen=@HoTen, NgaySinh=@NgaySinh, DiaChi=@DiaChi, Lop=@Lop, GioiTinh=@GioiTinh, SDT=@SDT WHERE MaSV=@MaSV"
            Dim cmd As New SqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@MaSV", TxtMaSV.Text)
            cmd.Parameters.AddWithValue("@HoTen", TxtHoTen.Text)
            cmd.Parameters.AddWithValue("@NgaySinh", dtpNgaySinh.Value.Date)
            cmd.Parameters.AddWithValue("@DiaChi", TxtDiaChi.Text)
            cmd.Parameters.AddWithValue("@Lop", TxtLop.Text)
            cmd.Parameters.AddWithValue("@GioiTinh", TxtGioiTinh.Text)
            cmd.Parameters.AddWithValue("@SDT", TxtSDT.Text)
            cmd.ExecuteNonQuery()
            conn.Close()
            MessageBox.Show("Sửa thành công!")
            LoadData()
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message)
            conn.Close()
        End Try
    End Sub

    ' Xóa
    Private Sub BtnXoa_Click(sender As Object, e As EventArgs) Handles BtnXoa.Click
        Try
            conn.Open()
            Dim sql As String = "DELETE FROM SinhVien WHERE MaSV=@MaSV"
            Dim cmd As New SqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@MaSV", TxtMaSV.Text)
            cmd.ExecuteNonQuery()
            conn.Close()
            MessageBox.Show("Xóa thành công!")
            LoadData()
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message)
            conn.Close()
        End Try
    End Sub

    ' Khi click vào 1 dòng trong DataGridView
    Private Sub dgvSinhVien_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvSinhVien.CellClick
        Dim i As Integer = dgvSinhVien.CurrentRow.Index
        TxtMaSV.Text = dgvSinhVien.Item(0, i).Value.ToString()
        TxtHoTen.Text = dgvSinhVien.Item(1, i).Value.ToString()
        dtpNgaySinh.Value = Convert.ToDateTime(dgvSinhVien.Item(2, i).Value)
        TxtDiaChi.Text = dgvSinhVien.Item(3, i).Value.ToString()
        TxtLop.Text = dgvSinhVien.Item(4, i).Value.ToString()
        TxtGioiTinh.Text = dgvSinhVien.Item(5, i).Value.ToString()
        TxtSDT.Text = dgvSinhVien.Item(6, i).Value.ToString()
    End Sub
    ' Nút Tìm Kiếm
    Private Sub BtnTimKiem_Click(sender As Object, e As EventArgs) Handles BtnTimKiem.Click
        Try
            Dim sql As String = "SELECT * FROM SinhVien 
                                 WHERE MaSV LIKE @TuKhoa 
                                    OR HoTen LIKE @TuKhoa 
                                    OR Lop LIKE @TuKhoa 
                                    OR GioiTinh LIKE @TuKhoa 
                                    OR DiaChi LIKE @TuKhoa"
            Dim da As New SqlDataAdapter(sql, conn)
            da.SelectCommand.Parameters.AddWithValue("@TuKhoa", "%" & TxtTimKiem.Text & "%")
            Dim dt As New DataTable()
            da.Fill(dt)
            dgvSinhVien.DataSource = dt
        Catch ex As Exception
            MessageBox.Show("Lỗi tìm kiếm: " & ex.Message)
        End Try
    End Sub

    ' Đăng xuất
    Private Sub BtnDangXuat_Click(sender As Object, e As EventArgs) Handles BtnDangXuat.Click
        Dim f As New Form2()
        f.Show()
        Me.Close()
    End Sub
End Class
