Imports System.Data.SqlClient
Imports Microsoft.Data.SqlClient

Public Class Form2
    Dim connectionString As String = "Data Source=MSI\SQLEXPRESS;Initial Catalog=QuanLySinhVien;Integrated Security=True;Trust Server Certificate=True"

    Private Sub btnDangNhap_Click(sender As Object, e As EventArgs) Handles BtnDangNhap.Click
        Dim tenDN As String = TxtTenDangNhap.Text.Trim()
        Dim matKhau As String = TxtMatKhau.Text.Trim()

        If tenDN = "" Or matKhau = "" Then
            MessageBox.Show("Vui lòng nhập đầy đủ tài khoản và mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Using conn As New SqlConnection(connectionString)
                conn.Open()
                Dim query As String = "SELECT Quyen FROM NguoiDung WHERE TenDangNhap=@TenDN AND MatKhau=@MatKhau"
                Using cmd As New SqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@TenDN", tenDN)
                    cmd.Parameters.AddWithValue("@MatKhau", matKhau)
                    Dim quyen = cmd.ExecuteScalar()

                    If quyen IsNot Nothing Then
                        MessageBox.Show("Đăng nhập thành công với quyền: " & quyen.ToString(), "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)

                        ' Chuyển sang form chính
                        Dim frmMain As New Form1
                        frmMain.QuyenNguoiDung = quyen.ToString() ' truyền quyền qua form chính
                        frmMain.Show()
                        Me.Hide()
                    Else
                        MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End If
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class
