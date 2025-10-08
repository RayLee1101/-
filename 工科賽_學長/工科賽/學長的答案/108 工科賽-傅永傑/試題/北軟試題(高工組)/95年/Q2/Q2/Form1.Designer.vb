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
        Me.Driver1 = New Microsoft.VisualBasic.Compatibility.VB6.DriveListBox()
        Me.Dir1 = New Microsoft.VisualBasic.Compatibility.VB6.DirListBox()
        Me.FL1 = New Microsoft.VisualBasic.Compatibility.VB6.FileListBox()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.R2 = New System.Windows.Forms.RadioButton()
        Me.R1 = New System.Windows.Forms.RadioButton()
        Me.P1 = New System.Windows.Forms.PictureBox()
        Me.P2 = New System.Windows.Forms.PictureBox()
        Me.T1 = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.T2 = New System.Windows.Forms.TextBox()
        Me.C1 = New System.Windows.Forms.ComboBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.T4 = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.T3 = New System.Windows.Forms.TextBox()
        Me.T5 = New System.Windows.Forms.TextBox()
        Me.HScrollBar1 = New System.Windows.Forms.HScrollBar()
        Me.ShapeContainer1 = New Microsoft.VisualBasic.PowerPacks.ShapeContainer()
        Me.LineShape4 = New Microsoft.VisualBasic.PowerPacks.LineShape()
        Me.LineShape3 = New Microsoft.VisualBasic.PowerPacks.LineShape()
        Me.LineShape2 = New Microsoft.VisualBasic.PowerPacks.LineShape()
        Me.LineShape1 = New Microsoft.VisualBasic.PowerPacks.LineShape()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.T6 = New System.Windows.Forms.TextBox()
        Me.T7 = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.Button3 = New System.Windows.Forms.Button()
        Me.Button4 = New System.Windows.Forms.Button()
        Me.L1 = New System.Windows.Forms.Label()
        Me.GroupBox1.SuspendLayout()
        CType(Me.P1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.P2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Driver1
        '
        Me.Driver1.FormattingEnabled = True
        Me.Driver1.Location = New System.Drawing.Point(12, 12)
        Me.Driver1.Name = "Driver1"
        Me.Driver1.Size = New System.Drawing.Size(121, 23)
        Me.Driver1.TabIndex = 0
        '
        'Dir1
        '
        Me.Dir1.FormattingEnabled = True
        Me.Dir1.IntegralHeight = False
        Me.Dir1.Location = New System.Drawing.Point(13, 50)
        Me.Dir1.Name = "Dir1"
        Me.Dir1.Size = New System.Drawing.Size(120, 100)
        Me.Dir1.TabIndex = 1
        '
        'FL1
        '
        Me.FL1.FormattingEnabled = True
        Me.FL1.Location = New System.Drawing.Point(150, 50)
        Me.FL1.Name = "FL1"
        Me.FL1.Pattern = "*.png;*.bmp;*.jpg;*.jpeg"
        Me.FL1.Size = New System.Drawing.Size(120, 100)
        Me.FL1.TabIndex = 2
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(195, 156)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(75, 23)
        Me.Button1.TabIndex = 3
        Me.Button1.Text = "載入圖片"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.R2)
        Me.GroupBox1.Controls.Add(Me.R1)
        Me.GroupBox1.Location = New System.Drawing.Point(296, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(248, 35)
        Me.GroupBox1.TabIndex = 4
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "圖片"
        '
        'R2
        '
        Me.R2.AutoSize = True
        Me.R2.Location = New System.Drawing.Point(201, 15)
        Me.R2.Name = "R2"
        Me.R2.Size = New System.Drawing.Size(47, 16)
        Me.R2.TabIndex = 7
        Me.R2.Text = "圖二"
        Me.R2.UseVisualStyleBackColor = True
        '
        'R1
        '
        Me.R1.AutoSize = True
        Me.R1.Checked = True
        Me.R1.Location = New System.Drawing.Point(50, 15)
        Me.R1.Name = "R1"
        Me.R1.Size = New System.Drawing.Size(47, 16)
        Me.R1.TabIndex = 5
        Me.R1.TabStop = True
        Me.R1.Text = "圖一"
        Me.R1.UseVisualStyleBackColor = True
        '
        'P1
        '
        Me.P1.Location = New System.Drawing.Point(296, 53)
        Me.P1.Name = "P1"
        Me.P1.Size = New System.Drawing.Size(147, 126)
        Me.P1.TabIndex = 6
        Me.P1.TabStop = False
        '
        'P2
        '
        Me.P2.Location = New System.Drawing.Point(449, 53)
        Me.P2.Name = "P2"
        Me.P2.Size = New System.Drawing.Size(147, 126)
        Me.P2.TabIndex = 7
        Me.P2.TabStop = False
        '
        'T1
        '
        Me.T1.Location = New System.Drawing.Point(22, 213)
        Me.T1.Name = "T1"
        Me.T1.Size = New System.Drawing.Size(47, 22)
        Me.T1.TabIndex = 8
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("新細明體", 12.0!)
        Me.Label1.Location = New System.Drawing.Point(75, 217)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(31, 16)
        Me.Label1.TabIndex = 9
        Me.Label1.Text = "X +"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("新細明體", 12.0!)
        Me.Label2.Location = New System.Drawing.Point(165, 219)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(31, 16)
        Me.Label2.TabIndex = 11
        Me.Label2.Text = "Y ="
        '
        'T2
        '
        Me.T2.Location = New System.Drawing.Point(112, 215)
        Me.T2.Name = "T2"
        Me.T2.Size = New System.Drawing.Size(47, 22)
        Me.T2.TabIndex = 10
        '
        'C1
        '
        Me.C1.FormattingEnabled = True
        Me.C1.Items.AddRange(New Object() {"1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15", "16", "17", "18", "19", "20"})
        Me.C1.Location = New System.Drawing.Point(202, 218)
        Me.C1.Name = "C1"
        Me.C1.Size = New System.Drawing.Size(73, 20)
        Me.C1.TabIndex = 12
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("新細明體", 12.0!)
        Me.Label3.Location = New System.Drawing.Point(165, 258)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(31, 16)
        Me.Label3.TabIndex = 16
        Me.Label3.Text = "Y ="
        '
        'T4
        '
        Me.T4.Location = New System.Drawing.Point(112, 254)
        Me.T4.Name = "T4"
        Me.T4.Size = New System.Drawing.Size(47, 22)
        Me.T4.TabIndex = 15
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("新細明體", 12.0!)
        Me.Label4.Location = New System.Drawing.Point(75, 256)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(31, 16)
        Me.Label4.TabIndex = 14
        Me.Label4.Text = "X +"
        '
        'T3
        '
        Me.T3.Location = New System.Drawing.Point(22, 252)
        Me.T3.Name = "T3"
        Me.T3.Size = New System.Drawing.Size(47, 22)
        Me.T3.TabIndex = 13
        '
        'T5
        '
        Me.T5.Location = New System.Drawing.Point(202, 256)
        Me.T5.Name = "T5"
        Me.T5.Size = New System.Drawing.Size(73, 22)
        Me.T5.TabIndex = 17
        '
        'HScrollBar1
        '
        Me.HScrollBar1.Location = New System.Drawing.Point(195, 281)
        Me.HScrollBar1.Maximum = 136
        Me.HScrollBar1.Name = "HScrollBar1"
        Me.HScrollBar1.Size = New System.Drawing.Size(86, 17)
        Me.HScrollBar1.TabIndex = 18
        '
        'ShapeContainer1
        '
        Me.ShapeContainer1.Location = New System.Drawing.Point(0, 0)
        Me.ShapeContainer1.Margin = New System.Windows.Forms.Padding(0)
        Me.ShapeContainer1.Name = "ShapeContainer1"
        Me.ShapeContainer1.Shapes.AddRange(New Microsoft.VisualBasic.PowerPacks.Shape() {Me.LineShape4, Me.LineShape3, Me.LineShape2, Me.LineShape1})
        Me.ShapeContainer1.Size = New System.Drawing.Size(618, 339)
        Me.ShapeContainer1.TabIndex = 19
        Me.ShapeContainer1.TabStop = False
        '
        'LineShape4
        '
        Me.LineShape4.Name = "LineShape4"
        Me.LineShape4.X1 = 339
        Me.LineShape4.X2 = 378
        Me.LineShape4.Y1 = 283
        Me.LineShape4.Y2 = 256
        '
        'LineShape3
        '
        Me.LineShape3.Name = "LineShape3"
        Me.LineShape3.X1 = 338
        Me.LineShape3.X2 = 380
        Me.LineShape3.Y1 = 223
        Me.LineShape3.Y2 = 257
        '
        'LineShape2
        '
        Me.LineShape2.Name = "LineShape2"
        Me.LineShape2.X1 = 307
        Me.LineShape2.X2 = 360
        Me.LineShape2.Y1 = 267
        Me.LineShape2.Y2 = 267
        '
        'LineShape1
        '
        Me.LineShape1.Name = "LineShape1"
        Me.LineShape1.X1 = 307
        Me.LineShape1.X2 = 360
        Me.LineShape1.Y1 = 241
        Me.LineShape1.Y2 = 241
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("新細明體", 12.0!)
        Me.Label5.Location = New System.Drawing.Point(395, 248)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(31, 16)
        Me.Label5.TabIndex = 20
        Me.Label5.Text = "X ="
        '
        'T6
        '
        Me.T6.Location = New System.Drawing.Point(432, 246)
        Me.T6.Name = "T6"
        Me.T6.Size = New System.Drawing.Size(47, 22)
        Me.T6.TabIndex = 21
        '
        'T7
        '
        Me.T7.Location = New System.Drawing.Point(532, 246)
        Me.T7.Name = "T7"
        Me.T7.Size = New System.Drawing.Size(47, 22)
        Me.T7.TabIndex = 23
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("新細明體", 12.0!)
        Me.Label6.Location = New System.Drawing.Point(495, 248)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(31, 16)
        Me.Label6.TabIndex = 22
        Me.Label6.Text = "Y ="
        '
        'Button2
        '
        Me.Button2.Location = New System.Drawing.Point(304, 304)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(75, 23)
        Me.Button2.TabIndex = 24
        Me.Button2.Text = "清除係數"
        Me.Button2.UseVisualStyleBackColor = True
        '
        'Button3
        '
        Me.Button3.Location = New System.Drawing.Point(432, 304)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(75, 23)
        Me.Button3.TabIndex = 25
        Me.Button3.Text = "計算"
        Me.Button3.UseVisualStyleBackColor = True
        '
        'Button4
        '
        Me.Button4.Location = New System.Drawing.Point(513, 304)
        Me.Button4.Name = "Button4"
        Me.Button4.Size = New System.Drawing.Size(75, 23)
        Me.Button4.TabIndex = 26
        Me.Button4.Text = "結束"
        Me.Button4.UseVisualStyleBackColor = True
        '
        'L1
        '
        Me.L1.AutoSize = True
        Me.L1.Font = New System.Drawing.Font("新細明體", 15.0!)
        Me.L1.Location = New System.Drawing.Point(292, 193)
        Me.L1.Name = "L1"
        Me.L1.Size = New System.Drawing.Size(61, 20)
        Me.L1.TabIndex = 27
        Me.L1.Text = "無解!!"
        Me.L1.Visible = False
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(618, 339)
        Me.Controls.Add(Me.L1)
        Me.Controls.Add(Me.Button4)
        Me.Controls.Add(Me.Button3)
        Me.Controls.Add(Me.Button2)
        Me.Controls.Add(Me.T7)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.T6)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.HScrollBar1)
        Me.Controls.Add(Me.T5)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.T4)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.T3)
        Me.Controls.Add(Me.C1)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.T2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.T1)
        Me.Controls.Add(Me.P2)
        Me.Controls.Add(Me.P1)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.FL1)
        Me.Controls.Add(Me.Dir1)
        Me.Controls.Add(Me.Driver1)
        Me.Controls.Add(Me.ShapeContainer1)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.P1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.P2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Driver1 As Microsoft.VisualBasic.Compatibility.VB6.DriveListBox
    Friend WithEvents Dir1 As Microsoft.VisualBasic.Compatibility.VB6.DirListBox
    Friend WithEvents FL1 As Microsoft.VisualBasic.Compatibility.VB6.FileListBox
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents R2 As System.Windows.Forms.RadioButton
    Friend WithEvents R1 As System.Windows.Forms.RadioButton
    Friend WithEvents P1 As System.Windows.Forms.PictureBox
    Friend WithEvents P2 As System.Windows.Forms.PictureBox
    Friend WithEvents T1 As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents T2 As System.Windows.Forms.TextBox
    Friend WithEvents C1 As System.Windows.Forms.ComboBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents T4 As System.Windows.Forms.TextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents T3 As System.Windows.Forms.TextBox
    Friend WithEvents T5 As System.Windows.Forms.TextBox
    Friend WithEvents HScrollBar1 As System.Windows.Forms.HScrollBar
    Friend WithEvents ShapeContainer1 As Microsoft.VisualBasic.PowerPacks.ShapeContainer
    Friend WithEvents LineShape4 As Microsoft.VisualBasic.PowerPacks.LineShape
    Friend WithEvents LineShape3 As Microsoft.VisualBasic.PowerPacks.LineShape
    Friend WithEvents LineShape2 As Microsoft.VisualBasic.PowerPacks.LineShape
    Friend WithEvents LineShape1 As Microsoft.VisualBasic.PowerPacks.LineShape
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents T6 As System.Windows.Forms.TextBox
    Friend WithEvents T7 As System.Windows.Forms.TextBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Button2 As System.Windows.Forms.Button
    Friend WithEvents Button3 As System.Windows.Forms.Button
    Friend WithEvents Button4 As System.Windows.Forms.Button
    Friend WithEvents L1 As System.Windows.Forms.Label

End Class
