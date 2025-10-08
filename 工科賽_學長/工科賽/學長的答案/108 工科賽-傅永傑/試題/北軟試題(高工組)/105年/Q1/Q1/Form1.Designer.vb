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
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.T1 = New System.Windows.Forms.TextBox()
        Me.T2 = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.T3 = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.T4 = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.T5 = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'Button1
        '
        Me.Button1.Font = New System.Drawing.Font("新細明體", 12.0!)
        Me.Button1.Location = New System.Drawing.Point(57, 12)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(282, 40)
        Me.Button1.TabIndex = 0
        Me.Button1.Text = "載入文字檔進行水果銷售分析"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("新細明體", 12.0!)
        Me.Label1.Location = New System.Drawing.Point(54, 70)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(136, 16)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "最多人買的水果是"
        '
        'T1
        '
        Me.T1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.T1.Font = New System.Drawing.Font("新細明體", 12.0!)
        Me.T1.Location = New System.Drawing.Point(239, 64)
        Me.T1.Name = "T1"
        Me.T1.Size = New System.Drawing.Size(100, 27)
        Me.T1.TabIndex = 2
        '
        'T2
        '
        Me.T2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.T2.Font = New System.Drawing.Font("新細明體", 12.0!)
        Me.T2.Location = New System.Drawing.Point(239, 97)
        Me.T2.Name = "T2"
        Me.T2.Size = New System.Drawing.Size(100, 27)
        Me.T2.TabIndex = 4
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("新細明體", 12.0!)
        Me.Label2.Location = New System.Drawing.Point(54, 103)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(152, 16)
        Me.Label2.TabIndex = 3
        Me.Label2.Text = "第二多人買的水果是"
        '
        'T3
        '
        Me.T3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.T3.Font = New System.Drawing.Font("新細明體", 12.0!)
        Me.T3.Location = New System.Drawing.Point(239, 130)
        Me.T3.Name = "T3"
        Me.T3.Size = New System.Drawing.Size(100, 27)
        Me.T3.TabIndex = 6
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("新細明體", 12.0!)
        Me.Label3.Location = New System.Drawing.Point(54, 136)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(152, 16)
        Me.Label3.TabIndex = 5
        Me.Label3.Text = "第三多人買的水果是"
        '
        'T4
        '
        Me.T4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.T4.Font = New System.Drawing.Font("新細明體", 12.0!)
        Me.T4.Location = New System.Drawing.Point(239, 163)
        Me.T4.Name = "T4"
        Me.T4.Size = New System.Drawing.Size(100, 27)
        Me.T4.TabIndex = 8
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("新細明體", 12.0!)
        Me.Label4.Location = New System.Drawing.Point(54, 169)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(152, 16)
        Me.Label4.TabIndex = 7
        Me.Label4.Text = "第四多人買的水果是"
        '
        'T5
        '
        Me.T5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.T5.Font = New System.Drawing.Font("新細明體", 12.0!)
        Me.T5.Location = New System.Drawing.Point(239, 244)
        Me.T5.Name = "T5"
        Me.T5.Size = New System.Drawing.Size(100, 27)
        Me.T5.TabIndex = 10
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("新細明體", 12.0!)
        Me.Label5.Location = New System.Drawing.Point(54, 250)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(136, 16)
        Me.Label5.TabIndex = 9
        Me.Label5.Text = "最少人買的水果是"
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(434, 382)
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
        Me.Controls.Add(Me.Button1)
        Me.Name = "Form1"
        Me.Text = "水果銷售分析"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents T1 As System.Windows.Forms.TextBox
    Friend WithEvents T2 As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents T3 As System.Windows.Forms.TextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents T4 As System.Windows.Forms.TextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents T5 As System.Windows.Forms.TextBox
    Friend WithEvents Label5 As System.Windows.Forms.Label

End Class
