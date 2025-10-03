<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        BtnThem = New Button()
        Label1 = New Label()
        TxtHoTen = New TextBox()
        dgvSinhVien = New DataGridView()
        dtpNgaySinh = New DateTimePicker()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        BtnSua = New Button()
        BtnXoa = New Button()
        BtnDangXuat = New Button()
        TxtGioiTinh = New TextBox()
        TxtSDT = New TextBox()
        Label5 = New Label()
        Label6 = New Label()
        Label7 = New Label()
        TxtMaSV = New TextBox()
        TxtLop = New TextBox()
        TxtDiaChi = New TextBox()
        TxtTimKiem = New TextBox()
        BtnTimKiem = New Button()
        BtnQuanLyNguoiDung = New Button()
        CType(dgvSinhVien, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' BtnThem
        ' 
        BtnThem.Location = New Point(196, 400)
        BtnThem.Name = "BtnThem"
        BtnThem.Size = New Size(94, 29)
        BtnThem.TabIndex = 0
        BtnThem.Text = "THêm"
        BtnThem.UseVisualStyleBackColor = True
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(124, 183)
        Label1.Name = "Label1"
        Label1.Size = New Size(95, 20)
        Label1.TabIndex = 1
        Label1.Text = "Mã Sinh Viên"
        ' 
        ' TxtHoTen
        ' 
        TxtHoTen.Location = New Point(621, 222)
        TxtHoTen.Name = "TxtHoTen"
        TxtHoTen.Size = New Size(197, 27)
        TxtHoTen.TabIndex = 2
        ' 
        ' dgvSinhVien
        ' 
        dgvSinhVien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvSinhVien.Location = New Point(94, 12)
        dgvSinhVien.Name = "dgvSinhVien"
        dgvSinhVien.RowHeadersWidth = 51
        dgvSinhVien.Size = New Size(867, 137)
        dgvSinhVien.TabIndex = 3
        ' 
        ' dtpNgaySinh
        ' 
        dtpNgaySinh.Location = New Point(255, 229)
        dtpNgaySinh.Name = "dtpNgaySinh"
        dtpNgaySinh.Size = New Size(197, 27)
        dtpNgaySinh.TabIndex = 4
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(124, 229)
        Label2.Name = "Label2"
        Label2.Size = New Size(76, 20)
        Label2.TabIndex = 1
        Label2.Text = "Ngày Sinh"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(528, 278)
        Label3.Name = "Label3"
        Label3.Size = New Size(68, 20)
        Label3.TabIndex = 1
        Label3.Text = "Giới Tính"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(124, 324)
        Label4.Name = "Label4"
        Label4.Size = New Size(57, 20)
        Label4.TabIndex = 1
        Label4.Text = "ĐỊa Chỉ"
        ' 
        ' BtnSua
        ' 
        BtnSua.Location = New Point(335, 400)
        BtnSua.Name = "BtnSua"
        BtnSua.Size = New Size(94, 29)
        BtnSua.TabIndex = 0
        BtnSua.Text = "Sửa"
        BtnSua.UseVisualStyleBackColor = True
        ' 
        ' BtnXoa
        ' 
        BtnXoa.Location = New Point(480, 400)
        BtnXoa.Name = "BtnXoa"
        BtnXoa.Size = New Size(94, 29)
        BtnXoa.TabIndex = 0
        BtnXoa.Text = "Xóa"
        BtnXoa.UseVisualStyleBackColor = True
        ' 
        ' BtnDangXuat
        ' 
        BtnDangXuat.Location = New Point(631, 403)
        BtnDangXuat.Name = "BtnDangXuat"
        BtnDangXuat.Size = New Size(94, 29)
        BtnDangXuat.TabIndex = 0
        BtnDangXuat.Text = "Đăng Xuất"
        BtnDangXuat.UseVisualStyleBackColor = True
        ' 
        ' TxtGioiTinh
        ' 
        TxtGioiTinh.Location = New Point(621, 275)
        TxtGioiTinh.Name = "TxtGioiTinh"
        TxtGioiTinh.Size = New Size(197, 27)
        TxtGioiTinh.TabIndex = 2
        ' 
        ' TxtSDT
        ' 
        TxtSDT.Location = New Point(621, 324)
        TxtSDT.Name = "TxtSDT"
        TxtSDT.Size = New Size(197, 27)
        TxtSDT.TabIndex = 2
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(540, 229)
        Label5.Name = "Label5"
        Label5.Size = New Size(56, 20)
        Label5.TabIndex = 1
        Label5.Text = "Họ Tên"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(133, 278)
        Label6.Name = "Label6"
        Label6.Size = New Size(34, 20)
        Label6.TabIndex = 1
        Label6.Text = "Lớp"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(506, 327)
        Label7.Name = "Label7"
        Label7.Size = New Size(102, 20)
        Label7.TabIndex = 1
        Label7.Text = "Số Điện Thoại"
        ' 
        ' TxtMaSV
        ' 
        TxtMaSV.Location = New Point(255, 187)
        TxtMaSV.Name = "TxtMaSV"
        TxtMaSV.Size = New Size(197, 27)
        TxtMaSV.TabIndex = 2
        ' 
        ' TxtLop
        ' 
        TxtLop.Location = New Point(255, 278)
        TxtLop.Name = "TxtLop"
        TxtLop.Size = New Size(197, 27)
        TxtLop.TabIndex = 2
        ' 
        ' TxtDiaChi
        ' 
        TxtDiaChi.Location = New Point(255, 320)
        TxtDiaChi.Name = "TxtDiaChi"
        TxtDiaChi.Size = New Size(197, 27)
        TxtDiaChi.TabIndex = 2
        ' 
        ' TxtTimKiem
        ' 
        TxtTimKiem.Location = New Point(868, 250)
        TxtTimKiem.Name = "TxtTimKiem"
        TxtTimKiem.Size = New Size(154, 27)
        TxtTimKiem.TabIndex = 2
        ' 
        ' BtnTimKiem
        ' 
        BtnTimKiem.Location = New Point(904, 308)
        BtnTimKiem.Name = "BtnTimKiem"
        BtnTimKiem.Size = New Size(94, 29)
        BtnTimKiem.TabIndex = 0
        BtnTimKiem.Text = "Tìm Kiếm"
        BtnTimKiem.UseVisualStyleBackColor = True
        ' 
        ' BtnQuanLyNguoiDung
        ' 
        BtnQuanLyNguoiDung.Location = New Point(769, 400)
        BtnQuanLyNguoiDung.Name = "BtnQuanLyNguoiDung"
        BtnQuanLyNguoiDung.Size = New Size(178, 29)
        BtnQuanLyNguoiDung.TabIndex = 0
        BtnQuanLyNguoiDung.Text = "Quản Lý"
        BtnQuanLyNguoiDung.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1049, 589)
        Controls.Add(dtpNgaySinh)
        Controls.Add(dgvSinhVien)
        Controls.Add(TxtDiaChi)
        Controls.Add(TxtTimKiem)
        Controls.Add(TxtSDT)
        Controls.Add(TxtLop)
        Controls.Add(TxtMaSV)
        Controls.Add(TxtGioiTinh)
        Controls.Add(TxtHoTen)
        Controls.Add(Label4)
        Controls.Add(Label5)
        Controls.Add(Label6)
        Controls.Add(Label7)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(BtnTimKiem)
        Controls.Add(BtnQuanLyNguoiDung)
        Controls.Add(BtnDangXuat)
        Controls.Add(BtnXoa)
        Controls.Add(BtnSua)
        Controls.Add(BtnThem)
        Name = "Form1"
        Text = "Form1"
        CType(dgvSinhVien, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents BtnThem As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents TxtHoTen As TextBox
    Friend WithEvents dgvSinhVien As DataGridView
    Friend WithEvents dtpNgaySinh As DateTimePicker
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents BtnSua As Button
    Friend WithEvents BtnXoa As Button
    Friend WithEvents BtnDangXuat As Button
    Friend WithEvents TxtGioiTinh As TextBox
    Friend WithEvents TxtSDT As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents TxtMaSV As TextBox
    Friend WithEvents TxtLop As TextBox
    Friend WithEvents TxtDiaChi As TextBox
    Friend WithEvents TxtTimKiem As TextBox
    Friend WithEvents BtnTimKiem As Button
    Friend WithEvents BtnQuanLyNguoiDung As Button

End Class
