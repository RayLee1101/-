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
        Me.Button1 = New System.Windows.Forms.Button()
        Me.P1 = New System.Windows.Forms.PictureBox()
        Me.Ls1 = New System.Windows.Forms.Label()
        CType(Me.P1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(18, 24)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(53, 12)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "輸入座標"
        '
        'T1
        '
        Me.T1.Location = New System.Drawing.Point(77, 19)
        Me.T1.Name = "T1"
        Me.T1.Size = New System.Drawing.Size(391, 22)
        Me.T1.TabIndex = 1
        Me.T1.Text = "-1,2 3,5 2,1 -5,5"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(32, 55)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(164, 12)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "格式：  x1,y1 x2,y2 x3,y3 x4,y4"
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(393, 55)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(75, 23)
        Me.Button1.TabIndex = 3
        Me.Button1.Text = "確認"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'P1
        '
        Me.P1.Location = New System.Drawing.Point(38, 104)
        Me.P1.Name = "P1"
        Me.P1.Size = New System.Drawing.Size(430, 430)
        Me.P1.TabIndex = 4
        Me.P1.TabStop = False
        '
        'Ls1
        '
        Me.Ls1.AutoSize = True
        Me.Ls1.Location = New System.Drawing.Point(12, 550)
        Me.Ls1.Name = "Ls1"
        Me.Ls1.Size = New System.Drawing.Size(37, 12)
        Me.Ls1.TabIndex = 5
        Me.Ls1.Text = "Label3"
        Me.Ls1.Visible = False
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(534, 571)
        Me.Controls.Add(Me.Ls1)
        Me.Controls.Add(Me.P1)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.T1)
        Me.Controls.Add(Me.Label1)
        Me.Name = "Form1"
        Me.Text = "兩線段關係"
        CType(Me.P1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents T1 As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents P1 As System.Windows.Forms.PictureBox
    Friend WithEvents Ls1 As System.Windows.Forms.Label

End Class
