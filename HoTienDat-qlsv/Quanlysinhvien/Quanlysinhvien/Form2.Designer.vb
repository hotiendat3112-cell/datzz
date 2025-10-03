<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form2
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
        BtnDangNhap = New Button()
        Label1 = New Label()
        TxtTenDangNhap = New TextBox()
        BtnDangXuat = New Button()
        TxtMatKhau = New TextBox()
        Label2 = New Label()
        SuspendLayout()
        ' 
        ' BtnDangNhap
        ' 
        BtnDangNhap.Location = New Point(287, 291)
        BtnDangNhap.Name = "BtnDangNhap"
        BtnDangNhap.Size = New Size(94, 29)
        BtnDangNhap.TabIndex = 0
        BtnDangNhap.Text = "Đăng Nhập"
        BtnDangNhap.UseVisualStyleBackColor = True
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(195, 135)
        Label1.Name = "Label1"
        Label1.Size = New Size(112, 20)
        Label1.TabIndex = 1
        Label1.Text = "Tên Đăng Nhập"
        ' 
        ' TxtTenDangNhap
        ' 
        TxtTenDangNhap.Location = New Point(328, 132)
        TxtTenDangNhap.Name = "TxtTenDangNhap"
        TxtTenDangNhap.Size = New Size(185, 27)
        TxtTenDangNhap.TabIndex = 2
        ' 
        ' BtnDangXuat
        ' 
        BtnDangXuat.Location = New Point(448, 291)
        BtnDangXuat.Name = "BtnDangXuat"
        BtnDangXuat.Size = New Size(94, 29)
        BtnDangXuat.TabIndex = 0
        BtnDangXuat.Text = "Đăng Xuất"
        BtnDangXuat.UseVisualStyleBackColor = True
        ' 
        ' TxtMatKhau
        ' 
        TxtMatKhau.Location = New Point(328, 203)
        TxtMatKhau.Name = "TxtMatKhau"
        TxtMatKhau.Size = New Size(185, 27)
        TxtMatKhau.TabIndex = 2
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(195, 210)
        Label2.Name = "Label2"
        Label2.Size = New Size(72, 20)
        Label2.TabIndex = 1
        Label2.Text = "Mật Khẩu"
        ' 
        ' Form2
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(TxtMatKhau)
        Controls.Add(TxtTenDangNhap)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(BtnDangXuat)
        Controls.Add(BtnDangNhap)
        Name = "Form2"
        Text = "Form2"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents BtnDangNhap As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents TxtTenDangNhap As TextBox
    Friend WithEvents BtnDangXuat As Button
    Friend WithEvents TxtMatKhau As TextBox
    Friend WithEvents Label2 As Label
End Class
