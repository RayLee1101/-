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
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.R1 = New System.Windows.Forms.RadioButton()
        Me.R2 = New System.Windows.Forms.RadioButton()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.R4 = New System.Windows.Forms.RadioButton()
        Me.R3 = New System.Windows.Forms.RadioButton()
        Me.R5 = New System.Windows.Forms.RadioButton()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.R8 = New System.Windows.Forms.RadioButton()
        Me.R7 = New System.Windows.Forms.RadioButton()
        Me.R6 = New System.Windows.Forms.RadioButton()
        Me.GroupBox4 = New System.Windows.Forms.GroupBox()
        Me.C1 = New System.Windows.Forms.CheckBox()
        Me.C2 = New System.Windows.Forms.CheckBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.T1 = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.T2 = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.T3 = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        Me.GroupBox4.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.R2)
        Me.GroupBox1.Controls.Add(Me.R1)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(378, 54)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "主餐"
        '
        'R1
        '
        Me.R1.AutoSize = True
        Me.R1.Checked = True
        Me.R1.Location = New System.Drawing.Point(18, 24)
        Me.R1.Name = "R1"
        Me.R1.Size = New System.Drawing.Size(169, 16)
        Me.R1.TabIndex = 1
        Me.R1.TabStop = True
        Me.R1.Text = "１號餐：兩塊雞套餐(129元)"
        Me.R1.UseVisualStyleBackColor = True
        '
        'R2
        '
        Me.R2.AutoSize = True
        Me.R2.Location = New System.Drawing.Point(200, 24)
        Me.R2.Name = "R2"
        Me.R2.Size = New System.Drawing.Size(175, 16)
        Me.R2.TabIndex = 2
        Me.R2.Text = "２號餐：雙層漢堡套餐(99元)"
        Me.R2.UseVisualStyleBackColor = True
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.R5)
        Me.GroupBox2.Controls.Add(Me.R4)
        Me.GroupBox2.Controls.Add(Me.R3)
        Me.GroupBox2.Location = New System.Drawing.Point(12, 72)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(378, 54)
        Me.GroupBox2.TabIndex = 1
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "副餐"
        '
        'R4
        '
        Me.R4.AutoSize = True
        Me.R4.Location = New System.Drawing.Point(115, 24)
        Me.R4.Name = "R4"
        Me.R4.Size = New System.Drawing.Size(47, 16)
        Me.R4.TabIndex = 2
        Me.R4.Text = "玉米"
        Me.R4.UseVisualStyleBackColor = True
        '
        'R3
        '
        Me.R3.AutoSize = True
        Me.R3.Checked = True
        Me.R3.Location = New System.Drawing.Point(18, 24)
        Me.R3.Name = "R3"
        Me.R3.Size = New System.Drawing.Size(47, 16)
        Me.R3.TabIndex = 1
        Me.R3.TabStop = True
        Me.R3.Text = "薯條"
        Me.R3.UseVisualStyleBackColor = True
        '
        'R5
        '
        Me.R5.AutoSize = True
        Me.R5.Location = New System.Drawing.Point(224, 24)
        Me.R5.Name = "R5"
        Me.R5.Size = New System.Drawing.Size(47, 16)
        Me.R5.TabIndex = 3
        Me.R5.Text = "沙拉"
        Me.R5.UseVisualStyleBackColor = True
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.R8)
        Me.GroupBox3.Controls.Add(Me.R7)
        Me.GroupBox3.Controls.Add(Me.R6)
        Me.GroupBox3.Location = New System.Drawing.Point(12, 133)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(378, 54)
        Me.GroupBox3.TabIndex = 2
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "飲料"
        '
        'R8
        '
        Me.R8.AutoSize = True
        Me.R8.Location = New System.Drawing.Point(224, 24)
        Me.R8.Name = "R8"
        Me.R8.Size = New System.Drawing.Size(47, 16)
        Me.R8.TabIndex = 3
        Me.R8.Text = "雪碧"
        Me.R8.UseVisualStyleBackColor = True
        '
        'R7
        '
        Me.R7.AutoSize = True
        Me.R7.Location = New System.Drawing.Point(115, 24)
        Me.R7.Name = "R7"
        Me.R7.Size = New System.Drawing.Size(47, 16)
        Me.R7.TabIndex = 2
        Me.R7.Text = "紅茶"
        Me.R7.UseVisualStyleBackColor = True
        '
        'R6
        '
        Me.R6.AutoSize = True
        Me.R6.Checked = True
        Me.R6.Location = New System.Drawing.Point(18, 24)
        Me.R6.Name = "R6"
        Me.R6.Size = New System.Drawing.Size(47, 16)
        Me.R6.TabIndex = 1
        Me.R6.TabStop = True
        Me.R6.Text = "可樂"
        Me.R6.UseVisualStyleBackColor = True
        '
        'GroupBox4
        '
        Me.GroupBox4.Controls.Add(Me.C2)
        Me.GroupBox4.Controls.Add(Me.C1)
        Me.GroupBox4.Location = New System.Drawing.Point(12, 193)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Size = New System.Drawing.Size(378, 48)
        Me.GroupBox4.TabIndex = 3
        Me.GroupBox4.TabStop = False
        Me.GroupBox4.Text = "５元升級"
        '
        'C1
        '
        Me.C1.AutoSize = True
        Me.C1.Location = New System.Drawing.Point(18, 21)
        Me.C1.Name = "C1"
        Me.C1.Size = New System.Drawing.Size(72, 16)
        Me.C1.TabIndex = 0
        Me.C1.Text = "薯條加大"
        Me.C1.UseVisualStyleBackColor = True
        '
        'C2
        '
        Me.C2.AutoSize = True
        Me.C2.Location = New System.Drawing.Point(149, 21)
        Me.C2.Name = "C2"
        Me.C2.Size = New System.Drawing.Size(72, 16)
        Me.C2.TabIndex = 4
        Me.C2.Text = "可樂加大"
        Me.C2.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(19, 264)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(29, 12)
        Me.Label1.TabIndex = 4
        Me.Label1.Text = "單價"
        '
        'T1
        '
        Me.T1.Enabled = False
        Me.T1.Location = New System.Drawing.Point(54, 257)
        Me.T1.Name = "T1"
        Me.T1.Size = New System.Drawing.Size(60, 22)
        Me.T1.TabIndex = 5
        Me.T1.Text = "129"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(124, 263)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(37, 12)
        Me.Label2.TabIndex = 6
        Me.Label2.Text = "X數量"
        '
        'T2
        '
        Me.T2.Location = New System.Drawing.Point(167, 257)
        Me.T2.Name = "T2"
        Me.T2.Size = New System.Drawing.Size(71, 22)
        Me.T2.TabIndex = 7
        Me.T2.Text = "1"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(244, 263)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(11, 12)
        Me.Label3.TabIndex = 8
        Me.Label3.Text = "="
        '
        'T3
        '
        Me.T3.BackColor = System.Drawing.Color.Turquoise
        Me.T3.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.T3.Font = New System.Drawing.Font("新細明體", 16.0!)
        Me.T3.ForeColor = System.Drawing.SystemColors.Menu
        Me.T3.Location = New System.Drawing.Point(261, 256)
        Me.T3.Name = "T3"
        Me.T3.Size = New System.Drawing.Size(71, 26)
        Me.T3.TabIndex = 9
        Me.T3.Text = "129"
        Me.T3.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(338, 263)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(17, 12)
        Me.Label4.TabIndex = 10
        Me.Label4.Text = "元"
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(361, 256)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(48, 23)
        Me.Button1.TabIndex = 11
        Me.Button1.Text = "結帳"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(421, 294)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.T3)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.T2)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.T1)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.GroupBox4)
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.Name = "Form1"
        Me.Text = "HAPPY速食店"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        Me.GroupBox4.ResumeLayout(False)
        Me.GroupBox4.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents R2 As System.Windows.Forms.RadioButton
    Friend WithEvents R1 As System.Windows.Forms.RadioButton
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents R5 As System.Windows.Forms.RadioButton
    Friend WithEvents R4 As System.Windows.Forms.RadioButton
    Friend WithEvents R3 As System.Windows.Forms.RadioButton
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents R8 As System.Windows.Forms.RadioButton
    Friend WithEvents R7 As System.Windows.Forms.RadioButton
    Friend WithEvents R6 As System.Windows.Forms.RadioButton
    Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox
    Friend WithEvents C2 As System.Windows.Forms.CheckBox
    Friend WithEvents C1 As System.Windows.Forms.CheckBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents T1 As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents T2 As System.Windows.Forms.TextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents T3 As System.Windows.Forms.TextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Button1 As System.Windows.Forms.Button

End Class
