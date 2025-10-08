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
        Me.R5 = New System.Windows.Forms.RadioButton()
        Me.R4 = New System.Windows.Forms.RadioButton()
        Me.R3 = New System.Windows.Forms.RadioButton()
        Me.R2 = New System.Windows.Forms.RadioButton()
        Me.R1 = New System.Windows.Forms.RadioButton()
        Me.T1 = New System.Windows.Forms.TextBox()
        Me.L1 = New System.Windows.Forms.Label()
        Me.T2 = New System.Windows.Forms.TextBox()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.T3 = New System.Windows.Forms.TextBox()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.R5)
        Me.GroupBox1.Controls.Add(Me.R4)
        Me.GroupBox1.Controls.Add(Me.R3)
        Me.GroupBox1.Controls.Add(Me.R2)
        Me.GroupBox1.Controls.Add(Me.R1)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(416, 48)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "運算方法"
        '
        'R5
        '
        Me.R5.AutoSize = True
        Me.R5.Location = New System.Drawing.Point(329, 21)
        Me.R5.Name = "R5"
        Me.R5.Size = New System.Drawing.Size(47, 16)
        Me.R5.TabIndex = 2
        Me.R5.Text = "連加"
        Me.R5.UseVisualStyleBackColor = True
        '
        'R4
        '
        Me.R4.AutoSize = True
        Me.R4.Location = New System.Drawing.Point(260, 21)
        Me.R4.Name = "R4"
        Me.R4.Size = New System.Drawing.Size(47, 16)
        Me.R4.TabIndex = 2
        Me.R4.Text = "除法"
        Me.R4.UseVisualStyleBackColor = True
        '
        'R3
        '
        Me.R3.AutoSize = True
        Me.R3.Location = New System.Drawing.Point(187, 21)
        Me.R3.Name = "R3"
        Me.R3.Size = New System.Drawing.Size(47, 16)
        Me.R3.TabIndex = 2
        Me.R3.Text = "乘法"
        Me.R3.UseVisualStyleBackColor = True
        '
        'R2
        '
        Me.R2.AutoSize = True
        Me.R2.Location = New System.Drawing.Point(108, 21)
        Me.R2.Name = "R2"
        Me.R2.Size = New System.Drawing.Size(47, 16)
        Me.R2.TabIndex = 2
        Me.R2.Text = "減法"
        Me.R2.UseVisualStyleBackColor = True
        '
        'R1
        '
        Me.R1.AutoSize = True
        Me.R1.Checked = True
        Me.R1.Location = New System.Drawing.Point(38, 21)
        Me.R1.Name = "R1"
        Me.R1.Size = New System.Drawing.Size(47, 16)
        Me.R1.TabIndex = 1
        Me.R1.TabStop = True
        Me.R1.Text = "加法"
        Me.R1.UseVisualStyleBackColor = True
        '
        'T1
        '
        Me.T1.Location = New System.Drawing.Point(53, 95)
        Me.T1.Name = "T1"
        Me.T1.Size = New System.Drawing.Size(100, 22)
        Me.T1.TabIndex = 1
        '
        'L1
        '
        Me.L1.AutoSize = True
        Me.L1.Location = New System.Drawing.Point(204, 98)
        Me.L1.Name = "L1"
        Me.L1.Size = New System.Drawing.Size(11, 12)
        Me.L1.TabIndex = 2
        Me.L1.Text = "+"
        '
        'T2
        '
        Me.T2.Location = New System.Drawing.Point(258, 95)
        Me.T2.Name = "T2"
        Me.T2.Size = New System.Drawing.Size(100, 22)
        Me.T2.TabIndex = 3
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(58, 149)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(97, 34)
        Me.Button1.TabIndex = 4
        Me.Button1.Text = "="
        Me.Button1.UseVisualStyleBackColor = True
        '
        'T3
        '
        Me.T3.BackColor = System.Drawing.SystemColors.MenuText
        Me.T3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.T3.Font = New System.Drawing.Font("新細明體", 12.0!)
        Me.T3.ForeColor = System.Drawing.Color.Lime
        Me.T3.Location = New System.Drawing.Point(193, 149)
        Me.T3.Multiline = True
        Me.T3.Name = "T3"
        Me.T3.Size = New System.Drawing.Size(159, 34)
        Me.T3.TabIndex = 5
        Me.T3.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(436, 252)
        Me.Controls.Add(Me.T3)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.T2)
        Me.Controls.Add(Me.L1)
        Me.Controls.Add(Me.T1)
        Me.Controls.Add(Me.GroupBox1)
        Me.Name = "Form1"
        Me.Text = "四則運算"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents R5 As System.Windows.Forms.RadioButton
    Friend WithEvents R4 As System.Windows.Forms.RadioButton
    Friend WithEvents R3 As System.Windows.Forms.RadioButton
    Friend WithEvents R2 As System.Windows.Forms.RadioButton
    Friend WithEvents R1 As System.Windows.Forms.RadioButton
    Friend WithEvents T1 As System.Windows.Forms.TextBox
    Friend WithEvents L1 As System.Windows.Forms.Label
    Friend WithEvents T2 As System.Windows.Forms.TextBox
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents T3 As System.Windows.Forms.TextBox

End Class
