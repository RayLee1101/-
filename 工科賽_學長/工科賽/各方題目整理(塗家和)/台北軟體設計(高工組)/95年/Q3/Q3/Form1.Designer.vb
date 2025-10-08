<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form 覆寫 Dispose 以清除元件清單。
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

    '為 Windows Form 設計工具的必要項
    Private components As System.ComponentModel.IContainer

    '注意: 以下為 Windows Form 設計工具所需的程序
    '可以使用 Windows Form 設計工具進行修改。
    '請不要使用程式碼編輯器進行修改。
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.T1 = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.C1 = New System.Windows.Forms.ComboBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.C2 = New System.Windows.Forms.ComboBox()
        Me.S1 = New System.Windows.Forms.TextBox()
        Me.S2 = New System.Windows.Forms.TextBox()
        Me.S3 = New System.Windows.Forms.TextBox()
        Me.S6 = New System.Windows.Forms.TextBox()
        Me.S5 = New System.Windows.Forms.TextBox()
        Me.S4 = New System.Windows.Forms.TextBox()
        Me.S9 = New System.Windows.Forms.TextBox()
        Me.S8 = New System.Windows.Forms.TextBox()
        Me.S7 = New System.Windows.Forms.TextBox()
        Me.S12 = New System.Windows.Forms.TextBox()
        Me.S11 = New System.Windows.Forms.TextBox()
        Me.S10 = New System.Windows.Forms.TextBox()
        Me.S15 = New System.Windows.Forms.TextBox()
        Me.S14 = New System.Windows.Forms.TextBox()
        Me.S13 = New System.Windows.Forms.TextBox()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.L1 = New System.Windows.Forms.Label()
        Me.S16 = New System.Windows.Forms.TextBox()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(39, 32)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(77, 24)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "欲傳送的資料" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "    (5~8Bits)："
        '
        'T1
        '
        Me.T1.Location = New System.Drawing.Point(122, 33)
        Me.T1.Name = "T1"
        Me.T1.Size = New System.Drawing.Size(100, 22)
        Me.T1.TabIndex = 1
        Me.T1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(284, 36)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(77, 12)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "同位的方式："
        '
        'C1
        '
        Me.C1.FormattingEnabled = True
        Me.C1.Items.AddRange(New Object() {"奇同位", "偶同位", "無同位"})
        Me.C1.Location = New System.Drawing.Point(367, 33)
        Me.C1.Name = "C1"
        Me.C1.Size = New System.Drawing.Size(89, 20)
        Me.C1.TabIndex = 3
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(517, 39)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(77, 12)
        Me.Label3.TabIndex = 4
        Me.Label3.Text = "停止位元數："
        '
        'C2
        '
        Me.C2.FormattingEnabled = True
        Me.C2.Items.AddRange(New Object() {"1", "2"})
        Me.C2.Location = New System.Drawing.Point(596, 34)
        Me.C2.Name = "C2"
        Me.C2.Size = New System.Drawing.Size(41, 20)
        Me.C2.TabIndex = 5
        '
        'S1
        '
        Me.S1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.S1.Location = New System.Drawing.Point(23, 145)
        Me.S1.Name = "S1"
        Me.S1.Size = New System.Drawing.Size(44, 22)
        Me.S1.TabIndex = 6
        Me.S1.Visible = False
        '
        'S2
        '
        Me.S2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.S2.Location = New System.Drawing.Point(66, 145)
        Me.S2.Name = "S2"
        Me.S2.Size = New System.Drawing.Size(44, 22)
        Me.S2.TabIndex = 7
        Me.S2.Visible = False
        '
        'S3
        '
        Me.S3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.S3.Location = New System.Drawing.Point(109, 145)
        Me.S3.Name = "S3"
        Me.S3.Size = New System.Drawing.Size(44, 22)
        Me.S3.TabIndex = 8
        Me.S3.Visible = False
        '
        'S6
        '
        Me.S6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.S6.Location = New System.Drawing.Point(238, 145)
        Me.S6.Name = "S6"
        Me.S6.Size = New System.Drawing.Size(44, 22)
        Me.S6.TabIndex = 11
        Me.S6.Visible = False
        '
        'S5
        '
        Me.S5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.S5.Location = New System.Drawing.Point(195, 145)
        Me.S5.Name = "S5"
        Me.S5.Size = New System.Drawing.Size(44, 22)
        Me.S5.TabIndex = 10
        Me.S5.Visible = False
        '
        'S4
        '
        Me.S4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.S4.Location = New System.Drawing.Point(152, 145)
        Me.S4.Name = "S4"
        Me.S4.Size = New System.Drawing.Size(44, 22)
        Me.S4.TabIndex = 9
        Me.S4.Visible = False
        '
        'S9
        '
        Me.S9.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.S9.Location = New System.Drawing.Point(367, 145)
        Me.S9.Name = "S9"
        Me.S9.Size = New System.Drawing.Size(44, 22)
        Me.S9.TabIndex = 14
        Me.S9.Visible = False
        '
        'S8
        '
        Me.S8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.S8.Location = New System.Drawing.Point(324, 145)
        Me.S8.Name = "S8"
        Me.S8.Size = New System.Drawing.Size(44, 22)
        Me.S8.TabIndex = 13
        Me.S8.Visible = False
        '
        'S7
        '
        Me.S7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.S7.Location = New System.Drawing.Point(281, 145)
        Me.S7.Name = "S7"
        Me.S7.Size = New System.Drawing.Size(44, 22)
        Me.S7.TabIndex = 12
        Me.S7.Visible = False
        '
        'S12
        '
        Me.S12.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.S12.Location = New System.Drawing.Point(496, 145)
        Me.S12.Name = "S12"
        Me.S12.Size = New System.Drawing.Size(44, 22)
        Me.S12.TabIndex = 17
        Me.S12.Visible = False
        '
        'S11
        '
        Me.S11.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.S11.Location = New System.Drawing.Point(453, 145)
        Me.S11.Name = "S11"
        Me.S11.Size = New System.Drawing.Size(44, 22)
        Me.S11.TabIndex = 16
        Me.S11.Visible = False
        '
        'S10
        '
        Me.S10.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.S10.Location = New System.Drawing.Point(410, 145)
        Me.S10.Name = "S10"
        Me.S10.Size = New System.Drawing.Size(44, 22)
        Me.S10.TabIndex = 15
        Me.S10.Visible = False
        '
        'S15
        '
        Me.S15.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.S15.Location = New System.Drawing.Point(625, 145)
        Me.S15.Name = "S15"
        Me.S15.Size = New System.Drawing.Size(44, 22)
        Me.S15.TabIndex = 20
        Me.S15.Visible = False
        '
        'S14
        '
        Me.S14.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.S14.Location = New System.Drawing.Point(582, 145)
        Me.S14.Name = "S14"
        Me.S14.Size = New System.Drawing.Size(44, 22)
        Me.S14.TabIndex = 19
        Me.S14.Visible = False
        '
        'S13
        '
        Me.S13.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.S13.Location = New System.Drawing.Point(539, 145)
        Me.S13.Name = "S13"
        Me.S13.Size = New System.Drawing.Size(44, 22)
        Me.S13.TabIndex = 18
        Me.S13.Visible = False
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(194, 67)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(321, 23)
        Me.Button1.TabIndex = 21
        Me.Button1.Text = "產生串列傳輸波形"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'L1
        '
        Me.L1.AutoSize = True
        Me.L1.Location = New System.Drawing.Point(12, 9)
        Me.L1.Name = "L1"
        Me.L1.Size = New System.Drawing.Size(37, 12)
        Me.L1.TabIndex = 22
        Me.L1.Text = "Label4"
        Me.L1.Visible = False
        '
        'S16
        '
        Me.S16.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.S16.Location = New System.Drawing.Point(668, 145)
        Me.S16.Name = "S16"
        Me.S16.Size = New System.Drawing.Size(44, 22)
        Me.S16.TabIndex = 23
        Me.S16.Visible = False
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(738, 179)
        Me.Controls.Add(Me.S16)
        Me.Controls.Add(Me.L1)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.S15)
        Me.Controls.Add(Me.S14)
        Me.Controls.Add(Me.S13)
        Me.Controls.Add(Me.S12)
        Me.Controls.Add(Me.S11)
        Me.Controls.Add(Me.S10)
        Me.Controls.Add(Me.S9)
        Me.Controls.Add(Me.S8)
        Me.Controls.Add(Me.S7)
        Me.Controls.Add(Me.S6)
        Me.Controls.Add(Me.S5)
        Me.Controls.Add(Me.S4)
        Me.Controls.Add(Me.S3)
        Me.Controls.Add(Me.S2)
        Me.Controls.Add(Me.S1)
        Me.Controls.Add(Me.C2)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.C1)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.T1)
        Me.Controls.Add(Me.Label1)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents T1 As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents C1 As System.Windows.Forms.ComboBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents C2 As System.Windows.Forms.ComboBox
    Friend WithEvents S1 As System.Windows.Forms.TextBox
    Friend WithEvents S2 As System.Windows.Forms.TextBox
    Friend WithEvents S3 As System.Windows.Forms.TextBox
    Friend WithEvents S6 As System.Windows.Forms.TextBox
    Friend WithEvents S5 As System.Windows.Forms.TextBox
    Friend WithEvents S4 As System.Windows.Forms.TextBox
    Friend WithEvents S9 As System.Windows.Forms.TextBox
    Friend WithEvents S8 As System.Windows.Forms.TextBox
    Friend WithEvents S7 As System.Windows.Forms.TextBox
    Friend WithEvents S12 As System.Windows.Forms.TextBox
    Friend WithEvents S11 As System.Windows.Forms.TextBox
    Friend WithEvents S10 As System.Windows.Forms.TextBox
    Friend WithEvents S15 As System.Windows.Forms.TextBox
    Friend WithEvents S14 As System.Windows.Forms.TextBox
    Friend WithEvents S13 As System.Windows.Forms.TextBox
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents L1 As System.Windows.Forms.Label
    Friend WithEvents S16 As System.Windows.Forms.TextBox

End Class
