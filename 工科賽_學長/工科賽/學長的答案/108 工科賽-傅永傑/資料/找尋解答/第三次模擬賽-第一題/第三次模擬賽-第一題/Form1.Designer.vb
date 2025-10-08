<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form 覆寫 Dispose 以清除元件清單。
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.TextBoxS = New System.Windows.Forms.TextBox()
        Me.TextBoxP = New System.Windows.Forms.TextBox()
        Me.Button比對 = New System.Windows.Forms.Button()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.TextBox輸出 = New System.Windows.Forms.TextBox()
        Me.NumericUpDown1 = New System.Windows.Forms.NumericUpDown()
        CType(Me.NumericUpDown1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(27, 13)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(17, 12)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "S="
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(27, 36)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(17, 12)
        Me.Label2.TabIndex = 0
        Me.Label2.Text = "p="
        '
        'TextBoxS
        '
        Me.TextBoxS.Location = New System.Drawing.Point(50, 10)
        Me.TextBoxS.Name = "TextBoxS"
        Me.TextBoxS.Size = New System.Drawing.Size(100, 22)
        Me.TextBoxS.TabIndex = 1
        '
        'TextBoxP
        '
        Me.TextBoxP.Location = New System.Drawing.Point(50, 33)
        Me.TextBoxP.Name = "TextBoxP"
        Me.TextBoxP.Size = New System.Drawing.Size(100, 22)
        Me.TextBoxP.TabIndex = 1
        '
        'Button比對
        '
        Me.Button比對.Location = New System.Drawing.Point(183, 33)
        Me.Button比對.Name = "Button比對"
        Me.Button比對.Size = New System.Drawing.Size(75, 23)
        Me.Button比對.TabIndex = 2
        Me.Button比對.Text = "比對"
        Me.Button比對.UseVisualStyleBackColor = True
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(15, 60)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(29, 12)
        Me.Label3.TabIndex = 0
        Me.Label3.Text = "輸出"
        '
        'TextBox輸出
        '
        Me.TextBox輸出.Location = New System.Drawing.Point(50, 57)
        Me.TextBox輸出.Name = "TextBox輸出"
        Me.TextBox輸出.Size = New System.Drawing.Size(100, 22)
        Me.TextBox輸出.TabIndex = 1
        '
        'NumericUpDown1
        '
        Me.NumericUpDown1.Location = New System.Drawing.Point(183, 70)
        Me.NumericUpDown1.Maximum = New Decimal(New Integer() {5, 0, 0, 0})
        Me.NumericUpDown1.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        Me.NumericUpDown1.Name = "NumericUpDown1"
        Me.NumericUpDown1.Size = New System.Drawing.Size(75, 22)
        Me.NumericUpDown1.TabIndex = 3
        Me.NumericUpDown1.Value = New Decimal(New Integer() {1, 0, 0, 0})
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(284, 104)
        Me.Controls.Add(Me.NumericUpDown1)
        Me.Controls.Add(Me.Button比對)
        Me.Controls.Add(Me.TextBox輸出)
        Me.Controls.Add(Me.TextBoxP)
        Me.Controls.Add(Me.TextBoxS)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Name = "Form1"
        Me.Text = "Form1"
        CType(Me.NumericUpDown1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents TextBoxS As System.Windows.Forms.TextBox
    Friend WithEvents TextBoxP As System.Windows.Forms.TextBox
    Friend WithEvents Button比對 As System.Windows.Forms.Button
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents TextBox輸出 As System.Windows.Forms.TextBox
    Friend WithEvents NumericUpDown1 As NumericUpDown
End Class
