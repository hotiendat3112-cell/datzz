<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form3
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        BtnDangKy = New Button()
        Label1 = New Label()
        TxtTenDangNhap = New TextBox()
        Label2 = New Label()
        BtnDangNhap = New Button()
        TxtMatKhau = New TextBox()
        cboQuyen = New ComboBox()
        Label3 = New Label()
        SuspendLayout()
        ' 
        ' BtnDangKy
        ' 
        BtnDangKy.Location = New Point(269, 305)
        BtnDangKy.Name = "BtnDangKy"
        BtnDangKy.Size = New Size(94, 29)
        BtnDangKy.TabIndex = 0
        BtnDangKy.Text = "Đăng ký"
        BtnDangKy.UseVisualStyleBackColor = True
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(168, 105)
        Label1.Name = "Label1"
        Label1.Size = New Size(112, 20)
        Label1.TabIndex = 1
        Label1.Text = "Tên Đăng Nhập"
        ' 
        ' TxtTenDangNhap
        ' 
        TxtTenDangNhap.Location = New Point(305, 102)
        TxtTenDangNhap.Name = "TxtTenDangNhap"
        TxtTenDangNhap.Size = New Size(251, 27)
        TxtTenDangNhap.TabIndex = 2
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(186, 248)
        Label2.Name = "Label2"
        Label2.Size = New Size(51, 20)
        Label2.TabIndex = 1
        Label2.Text = "Quyền"
        ' 
        ' BtnDangNhap
        ' 
        BtnDangNhap.Location = New Point(473, 305)
        BtnDangNhap.Name = "BtnDangNhap"
        BtnDangNhap.Size = New Size(94, 29)
        BtnDangNhap.TabIndex = 0
        BtnDangNhap.Text = "Đăng Nhập"
        BtnDangNhap.UseVisualStyleBackColor = True
        ' 
        ' TxtMatKhau
        ' 
        TxtMatKhau.Location = New Point(305, 170)
        TxtMatKhau.Name = "TxtMatKhau"
        TxtMatKhau.Size = New Size(251, 27)
        TxtMatKhau.TabIndex = 2
        ' 
        ' cboQuyen
        ' 
        cboQuyen.FormattingEnabled = True
        cboQuyen.Location = New Point(305, 240)
        cboQuyen.Name = "cboQuyen"
        cboQuyen.Size = New Size(251, 28)
        cboQuyen.TabIndex = 3
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(186, 177)
        Label3.Name = "Label3"
        Label3.Size = New Size(72, 20)
        Label3.TabIndex = 1
        Label3.Text = "Mật Khẩu"
        ' 
        ' Form3
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(cboQuyen)
        Controls.Add(TxtMatKhau)
        Controls.Add(TxtTenDangNhap)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(BtnDangNhap)
        Controls.Add(BtnDangKy)
        Name = "Form3"
        Text = "Form3"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents BtnDangKy As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents TxtTenDangNhap As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents BtnDangNhap As Button
    Friend WithEvents TxtMatKhau As TextBox
    Friend WithEvents cboQuyen As ComboBox
    Friend WithEvents Label3 As Label
End Class
