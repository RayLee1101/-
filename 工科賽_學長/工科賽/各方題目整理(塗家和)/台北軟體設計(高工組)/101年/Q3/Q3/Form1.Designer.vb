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
        Me.T2 = New System.Windows.Forms.TextBox()
        Me.T3 = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.T4 = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.T5 = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.T6 = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.T7 = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.T8 = New System.Windows.Forms.TextBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.T9 = New System.Windows.Forms.TextBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.T10 = New System.Windows.Forms.TextBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.P1 = New System.Windows.Forms.PictureBox()
        Me.Button1 = New System.Windows.Forms.Button()
        CType(Me.P1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(23, 30)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(136, 12)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "請輸入資料(以空白隔開):"
        '
        'T1
        '
        Me.T1.Location = New System.Drawing.Point(163, 25)
        Me.T1.Name = "T1"
        Me.T1.Size = New System.Drawing.Size(344, 22)
        Me.T1.TabIndex = 1
        Me.T1.Text = "39 32 20 34 40 33 31 29 25 30 31 32 22"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(23, 89)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(44, 12)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "最大值:"
        '
        'T2
        '
        Me.T2.Location = New System.Drawing.Point(70, 84)
        Me.T2.Name = "T2"
        Me.T2.Size = New System.Drawing.Size(61, 22)
        Me.T2.TabIndex = 3
        '
        'T3
        '
        Me.T3.Location = New System.Drawing.Point(184, 84)
        Me.T3.Name = "T3"
        Me.T3.Size = New System.Drawing.Size(61, 22)
        Me.T3.TabIndex = 5
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(137, 89)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(44, 12)
        Me.Label3.TabIndex = 4
        Me.Label3.Text = "最小值:"
        '
        'T4
        '
        Me.T4.Location = New System.Drawing.Point(320, 84)
        Me.T4.Name = "T4"
        Me.T4.Size = New System.Drawing.Size(61, 22)
        Me.T4.TabIndex = 7
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(262, 89)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(56, 12)
        Me.Label4.TabIndex = 6
        Me.Label4.Text = "最大上限:"
        '
        'T5
        '
        Me.T5.Location = New System.Drawing.Point(441, 86)
        Me.T5.Name = "T5"
        Me.T5.Size = New System.Drawing.Size(61, 22)
        Me.T5.TabIndex = 9
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(407, 89)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(28, 12)
        Me.Label5.TabIndex = 8
        Me.Label5.Text = "IQR:"
        '
        'T6
        '
        Me.T6.Location = New System.Drawing.Point(70, 112)
        Me.T6.Name = "T6"
        Me.T6.Size = New System.Drawing.Size(61, 22)
        Me.T6.TabIndex = 11
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(42, 115)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(22, 12)
        Me.Label6.TabIndex = 10
        Me.Label6.Text = "Q3:"
        '
        'T7
        '
        Me.T7.Location = New System.Drawing.Point(184, 115)
        Me.T7.Name = "T7"
        Me.T7.Size = New System.Drawing.Size(61, 22)
        Me.T7.TabIndex = 13
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(137, 120)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(43, 12)
        Me.Label7.TabIndex = 12
        Me.Label7.Text = "Median:"
        '
        'T8
        '
        Me.T8.Location = New System.Drawing.Point(320, 117)
        Me.T8.Name = "T8"
        Me.T8.Size = New System.Drawing.Size(61, 22)
        Me.T8.TabIndex = 15
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(296, 121)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(22, 12)
        Me.Label8.TabIndex = 14
        Me.Label8.Text = "Q1:"
        '
        'T9
        '
        Me.T9.Location = New System.Drawing.Point(441, 117)
        Me.T9.Name = "T9"
        Me.T9.Size = New System.Drawing.Size(61, 22)
        Me.T9.TabIndex = 17
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(383, 122)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(56, 12)
        Me.Label9.TabIndex = 16
        Me.Label9.Text = "最小下限:"
        '
        'T10
        '
        Me.T10.Location = New System.Drawing.Point(180, 155)
        Me.T10.Name = "T10"
        Me.T10.Size = New System.Drawing.Size(197, 22)
        Me.T10.TabIndex = 19
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(137, 160)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(40, 12)
        Me.Label10.TabIndex = 18
        Me.Label10.Text = "Outlier:"
        '
        'P1
        '
        Me.P1.Location = New System.Drawing.Point(114, 199)
        Me.P1.Name = "P1"
        Me.P1.Size = New System.Drawing.Size(299, 304)
        Me.P1.TabIndex = 20
        Me.P1.TabStop = False
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(453, 490)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(75, 23)
        Me.Button1.TabIndex = 21
        Me.Button1.Text = "繪製"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(550, 536)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.P1)
        Me.Controls.Add(Me.T10)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.T9)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.T8)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.T7)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.T6)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.T5)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.T4)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.T3)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.T2)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.T1)
        Me.Controls.Add(Me.Label1)
        Me.Name = "Form1"
        Me.Text = "Form1"
        CType(Me.P1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents T1 As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents T2 As System.Windows.Forms.TextBox
    Friend WithEvents T3 As System.Windows.Forms.TextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents T4 As System.Windows.Forms.TextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents T5 As System.Windows.Forms.TextBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents T6 As System.Windows.Forms.TextBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents T7 As System.Windows.Forms.TextBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents T8 As System.Windows.Forms.TextBox
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents T9 As System.Windows.Forms.TextBox
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents T10 As System.Windows.Forms.TextBox
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents P1 As System.Windows.Forms.PictureBox
    Friend WithEvents Button1 As System.Windows.Forms.Button

End Class
