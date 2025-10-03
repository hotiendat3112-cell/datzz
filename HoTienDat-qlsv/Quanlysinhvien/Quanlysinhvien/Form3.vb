Imports System.Data.SqlClient
Imports Microsoft.Data.SqlClient

Public Class Form3
    Dim connectionString As String = "Data Source=MSI\SQLEXPRESS;Initial Catalog=QuanLySinhVien;Integrated Security=True;Trust Server Certificate=True"

    Private Sub Form3_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Thêm quyền vào ComboBox
        cboQuyen.Items.Add("Admin")
        cboQuyen.Items.Add("User")
        cboQuyen.SelectedIndex = 1 ' mặc định User
    End Sub

    Private Sub btnDangKy_Click(sender As Object, e As EventArgs) Handles BtnDangKy.Click
        Dim tenDN As String = TxtTenDangNhap.Text.Trim()
        Dim matKhau As String = TxtMatKhau.Text.Trim()
        Dim quyen As String = cboQuyen.SelectedItem.ToString()

        If tenDN = "" Or matKhau = "" Then
            MessageBox.Show("Vui lòng nhập đủ tên đăng nhập và mật khẩu.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Using conn As New SqlConnection(connectionString)
                conn.Open()
                Dim query As String = "INSERT INTO NguoiDung (TenDangNhap, MatKhau, Quyen) VALUES (@TenDN, @MatKhau, @Quyen)"
                Using cmd As New SqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@TenDN", tenDN)
                    cmd.Parameters.AddWithValue("@MatKhau", matKhau)
                    cmd.Parameters.AddWithValue("@Quyen", quyen)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Đăng ký thành công! Mời bạn đăng nhập.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)

            ' Mở form đăng nhập
            Dim frmDangNhap As New Form2
            frmDangNhap.Show()
            Me.Hide()

        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class
