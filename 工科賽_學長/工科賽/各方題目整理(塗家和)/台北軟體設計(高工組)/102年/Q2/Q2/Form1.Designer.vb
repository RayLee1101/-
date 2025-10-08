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
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.T1 = New System.Windows.Forms.TextBox()
        Me.T2 = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.T4 = New System.Windows.Forms.TextBox()
        Me.T3 = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.T6 = New System.Windows.Forms.TextBox()
        Me.T5 = New System.Windows.Forms.TextBox()
        Me.L3 = New System.Windows.Forms.Label()
        Me.L2 = New System.Windows.Forms.Label()
        Me.L1 = New System.Windows.Forms.Label()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.L4 = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(12, 29)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(101, 12)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "請輸入三個點座標"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(161, 29)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(13, 12)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "X"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(232, 29)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(13, 12)
        Me.Label3.TabIndex = 2
        Me.Label3.Text = "Y"
        '
        'T1
        '
        Me.T1.Location = New System.Drawing.Point(129, 65)
        Me.T1.Name = "T1"
        Me.T1.Size = New System.Drawing.Size(72, 22)
        Me.T1.TabIndex = 3
        '
        'T2
        '
        Me.T2.Location = New System.Drawing.Point(207, 65)
        Me.T2.Name = "T2"
        Me.T2.Size = New System.Drawing.Size(72, 22)
        Me.T2.TabIndex = 4
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(42, 68)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(35, 12)
        Me.Label4.TabIndex = 5
        Me.Label4.Text = "座標1"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(42, 99)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(35, 12)
        Me.Label5.TabIndex = 8
        Me.Label5.Text = "座標2"
        '
        'T4
        '
        Me.T4.Location = New System.Drawing.Point(207, 96)
        Me.T4.Name = "T4"
        Me.T4.Size = New System.Drawing.Size(72, 22)
        Me.T4.TabIndex = 7
        '
        'T3
        '
        Me.T3.Location = New System.Drawing.Point(129, 96)
        Me.T3.Name = "T3"
        Me.T3.Size = New System.Drawing.Size(72, 22)
        Me.T3.TabIndex = 6
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(42, 132)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(35, 12)
        Me.Label6.TabIndex = 11
        Me.Label6.Text = "座標3"
        '
        'T6
        '
        Me.T6.Location = New System.Drawing.Point(207, 129)
        Me.T6.Name = "T6"
        Me.T6.Size = New System.Drawing.Size(72, 22)
        Me.T6.TabIndex = 10
        '
        'T5
        '
        Me.T5.Location = New System.Drawing.Point(129, 129)
        Me.T5.Name = "T5"
        Me.T5.Size = New System.Drawing.Size(72, 22)
        Me.T5.TabIndex = 9
        '
        'L3
        '
        Me.L3.AutoSize = True
        Me.L3.Location = New System.Drawing.Point(42, 315)
        Me.L3.Name = "L3"
        Me.L3.Size = New System.Drawing.Size(35, 12)
        Me.L3.TabIndex = 14
        Me.L3.Text = "座標3"
        Me.L3.Visible = False
        '
        'L2
        '
        Me.L2.AutoSize = True
        Me.L2.Location = New System.Drawing.Point(42, 282)
        Me.L2.Name = "L2"
        Me.L2.Size = New System.Drawing.Size(35, 12)
        Me.L2.TabIndex = 13
        Me.L2.Text = "座標2"
        Me.L2.Visible = False
        '
        'L1
        '
        Me.L1.AutoSize = True
        Me.L1.Location = New System.Drawing.Point(42, 251)
        Me.L1.Name = "L1"
        Me.L1.Size = New System.Drawing.Size(35, 12)
        Me.L1.TabIndex = 12
        Me.L1.Text = "座標1"
        Me.L1.Visible = False
        '
        'Button1
        '
        Me.Button1.Font = New System.Drawing.Font("新細明體", 12.0!)
        Me.Button1.Location = New System.Drawing.Point(88, 186)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(166, 34)
        Me.Button1.TabIndex = 15
        Me.Button1.Text = "判斷"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'L4
        '
        Me.L4.AutoSize = True
        Me.L4.Font = New System.Drawing.Font("新細明體", 15.0!)
        Me.L4.Location = New System.Drawing.Point(40, 351)
        Me.L4.Name = "L4"
        Me.L4.Size = New System.Drawing.Size(58, 20)
        Me.L4.TabIndex = 16
        Me.L4.Text = "座標3"
        Me.L4.Visible = False
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(357, 401)
        Me.Controls.Add(Me.L4)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.L3)
        Me.Controls.Add(Me.L2)
        Me.Controls.Add(Me.L1)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.T6)
        Me.Controls.Add(Me.T5)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.T4)
        Me.Controls.Add(Me.T3)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.T2)
        Me.Controls.Add(Me.T1)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents T1 As System.Windows.Forms.TextBox
    Friend WithEvents T2 As System.Windows.Forms.TextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents T4 As System.Windows.Forms.TextBox
    Friend WithEvents T3 As System.Windows.Forms.TextBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents T6 As System.Windows.Forms.TextBox
    Friend WithEvents T5 As System.Windows.Forms.TextBox
    Friend WithEvents L3 As System.Windows.Forms.Label
    Friend WithEvents L2 As System.Windows.Forms.Label
    Friend WithEvents L1 As System.Windows.Forms.Label
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents L4 As System.Windows.Forms.Label

End Class
