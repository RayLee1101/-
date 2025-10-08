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
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Me.ImageList1 = New System.Windows.Forms.ImageList(Me.components)
        Me.P1 = New System.Windows.Forms.PictureBox()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.L7 = New System.Windows.Forms.Label()
        Me.C1 = New System.Windows.Forms.CheckBox()
        Me.C2 = New System.Windows.Forms.CheckBox()
        Me.C3 = New System.Windows.Forms.CheckBox()
        Me.C4 = New System.Windows.Forms.CheckBox()
        Me.C5 = New System.Windows.Forms.CheckBox()
        Me.C6 = New System.Windows.Forms.CheckBox()
        Me.L1 = New System.Windows.Forms.Label()
        Me.L2 = New System.Windows.Forms.Label()
        Me.L3 = New System.Windows.Forms.Label()
        Me.L4 = New System.Windows.Forms.Label()
        Me.L5 = New System.Windows.Forms.Label()
        Me.L6 = New System.Windows.Forms.Label()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        CType(Me.P1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'ImageList1
        '
        Me.ImageList1.ImageStream = CType(resources.GetObject("ImageList1.ImageStream"), System.Windows.Forms.ImageListStreamer)
        Me.ImageList1.TransparentColor = System.Drawing.Color.Transparent
        Me.ImageList1.Images.SetKeyName(0, "1.bmp")
        Me.ImageList1.Images.SetKeyName(1, "2.bmp")
        Me.ImageList1.Images.SetKeyName(2, "3.bmp")
        Me.ImageList1.Images.SetKeyName(3, "4.bmp")
        Me.ImageList1.Images.SetKeyName(4, "5.bmp")
        Me.ImageList1.Images.SetKeyName(5, "6.bmp")
        '
        'P1
        '
        Me.P1.Location = New System.Drawing.Point(25, 12)
        Me.P1.Name = "P1"
        Me.P1.Size = New System.Drawing.Size(60, 60)
        Me.P1.TabIndex = 0
        Me.P1.TabStop = False
        '
        'Button1
        '
        Me.Button1.Font = New System.Drawing.Font("新細明體", 15.0!)
        Me.Button1.Location = New System.Drawing.Point(25, 78)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(60, 35)
        Me.Button1.TabIndex = 1
        Me.Button1.Text = "Bet"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'L7
        '
        Me.L7.AutoSize = True
        Me.L7.Font = New System.Drawing.Font("新細明體", 15.0!)
        Me.L7.Location = New System.Drawing.Point(39, 131)
        Me.L7.Name = "L7"
        Me.L7.Size = New System.Drawing.Size(36, 20)
        Me.L7.TabIndex = 2
        Me.L7.Text = "200"
        '
        'C1
        '
        Me.C1.AutoCheck = False
        Me.C1.AutoSize = True
        Me.C1.Font = New System.Drawing.Font("新細明體", 12.0!, System.Drawing.FontStyle.Bold)
        Me.C1.Location = New System.Drawing.Point(105, 12)
        Me.C1.Name = "C1"
        Me.C1.Size = New System.Drawing.Size(36, 20)
        Me.C1.TabIndex = 3
        Me.C1.Text = "1"
        Me.C1.UseVisualStyleBackColor = True
        '
        'C2
        '
        Me.C2.AutoCheck = False
        Me.C2.AutoSize = True
        Me.C2.Font = New System.Drawing.Font("新細明體", 12.0!, System.Drawing.FontStyle.Bold)
        Me.C2.Location = New System.Drawing.Point(105, 37)
        Me.C2.Name = "C2"
        Me.C2.Size = New System.Drawing.Size(36, 20)
        Me.C2.TabIndex = 4
        Me.C2.Text = "2"
        Me.C2.UseVisualStyleBackColor = True
        '
        'C3
        '
        Me.C3.AutoCheck = False
        Me.C3.AutoSize = True
        Me.C3.Font = New System.Drawing.Font("新細明體", 12.0!, System.Drawing.FontStyle.Bold)
        Me.C3.Location = New System.Drawing.Point(105, 63)
        Me.C3.Name = "C3"
        Me.C3.Size = New System.Drawing.Size(36, 20)
        Me.C3.TabIndex = 5
        Me.C3.Text = "3"
        Me.C3.UseVisualStyleBackColor = True
        '
        'C4
        '
        Me.C4.AutoCheck = False
        Me.C4.AutoSize = True
        Me.C4.Font = New System.Drawing.Font("新細明體", 12.0!, System.Drawing.FontStyle.Bold)
        Me.C4.Location = New System.Drawing.Point(105, 89)
        Me.C4.Name = "C4"
        Me.C4.Size = New System.Drawing.Size(36, 20)
        Me.C4.TabIndex = 6
        Me.C4.Text = "4"
        Me.C4.UseVisualStyleBackColor = True
        '
        'C5
        '
        Me.C5.AutoCheck = False
        Me.C5.AutoSize = True
        Me.C5.Font = New System.Drawing.Font("新細明體", 12.0!, System.Drawing.FontStyle.Bold)
        Me.C5.Location = New System.Drawing.Point(105, 113)
        Me.C5.Name = "C5"
        Me.C5.Size = New System.Drawing.Size(36, 20)
        Me.C5.TabIndex = 7
        Me.C5.Text = "5"
        Me.C5.UseVisualStyleBackColor = True
        '
        'C6
        '
        Me.C6.AutoCheck = False
        Me.C6.AutoSize = True
        Me.C6.Font = New System.Drawing.Font("新細明體", 12.0!, System.Drawing.FontStyle.Bold)
        Me.C6.Location = New System.Drawing.Point(105, 138)
        Me.C6.Name = "C6"
        Me.C6.Size = New System.Drawing.Size(36, 20)
        Me.C6.TabIndex = 8
        Me.C6.Text = "6"
        Me.C6.UseVisualStyleBackColor = True
        '
        'L1
        '
        Me.L1.AutoSize = True
        Me.L1.Font = New System.Drawing.Font("新細明體", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.L1.Location = New System.Drawing.Point(142, 14)
        Me.L1.Name = "L1"
        Me.L1.Size = New System.Drawing.Size(47, 16)
        Me.L1.TabIndex = 9
        Me.L1.Text = "-->10"
        Me.L1.Visible = False
        '
        'L2
        '
        Me.L2.AutoSize = True
        Me.L2.Font = New System.Drawing.Font("新細明體", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.L2.Location = New System.Drawing.Point(143, 40)
        Me.L2.Name = "L2"
        Me.L2.Size = New System.Drawing.Size(47, 16)
        Me.L2.TabIndex = 10
        Me.L2.Text = "-->10"
        Me.L2.Visible = False
        '
        'L3
        '
        Me.L3.AutoSize = True
        Me.L3.Font = New System.Drawing.Font("新細明體", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.L3.Location = New System.Drawing.Point(143, 66)
        Me.L3.Name = "L3"
        Me.L3.Size = New System.Drawing.Size(47, 16)
        Me.L3.TabIndex = 11
        Me.L3.Text = "-->10"
        Me.L3.Visible = False
        '
        'L4
        '
        Me.L4.AutoSize = True
        Me.L4.Font = New System.Drawing.Font("新細明體", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.L4.Location = New System.Drawing.Point(143, 89)
        Me.L4.Name = "L4"
        Me.L4.Size = New System.Drawing.Size(47, 16)
        Me.L4.TabIndex = 12
        Me.L4.Text = "-->10"
        Me.L4.Visible = False
        '
        'L5
        '
        Me.L5.AutoSize = True
        Me.L5.Font = New System.Drawing.Font("新細明體", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.L5.Location = New System.Drawing.Point(144, 113)
        Me.L5.Name = "L5"
        Me.L5.Size = New System.Drawing.Size(47, 16)
        Me.L5.TabIndex = 13
        Me.L5.Text = "-->10"
        Me.L5.Visible = False
        '
        'L6
        '
        Me.L6.AutoSize = True
        Me.L6.Font = New System.Drawing.Font("新細明體", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(136, Byte))
        Me.L6.Location = New System.Drawing.Point(143, 137)
        Me.L6.Name = "L6"
        Me.L6.Size = New System.Drawing.Size(47, 16)
        Me.L6.TabIndex = 14
        Me.L6.Text = "-->10"
        Me.L6.Visible = False
        '
        'Timer1
        '
        Me.Timer1.Interval = 500
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(204, 164)
        Me.Controls.Add(Me.L6)
        Me.Controls.Add(Me.L5)
        Me.Controls.Add(Me.L4)
        Me.Controls.Add(Me.L3)
        Me.Controls.Add(Me.L2)
        Me.Controls.Add(Me.L1)
        Me.Controls.Add(Me.C6)
        Me.Controls.Add(Me.C5)
        Me.Controls.Add(Me.C4)
        Me.Controls.Add(Me.C3)
        Me.Controls.Add(Me.C2)
        Me.Controls.Add(Me.C1)
        Me.Controls.Add(Me.L7)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.P1)
        Me.Name = "Form1"
        Me.Text = "來賭博囉"
        CType(Me.P1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents ImageList1 As System.Windows.Forms.ImageList
    Friend WithEvents P1 As System.Windows.Forms.PictureBox
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents L7 As System.Windows.Forms.Label
    Friend WithEvents C1 As System.Windows.Forms.CheckBox
    Friend WithEvents C2 As System.Windows.Forms.CheckBox
    Friend WithEvents C3 As System.Windows.Forms.CheckBox
    Friend WithEvents C4 As System.Windows.Forms.CheckBox
    Friend WithEvents C5 As System.Windows.Forms.CheckBox
    Friend WithEvents C6 As System.Windows.Forms.CheckBox
    Friend WithEvents L1 As System.Windows.Forms.Label
    Friend WithEvents L2 As System.Windows.Forms.Label
    Friend WithEvents L3 As System.Windows.Forms.Label
    Friend WithEvents L4 As System.Windows.Forms.Label
    Friend WithEvents L5 As System.Windows.Forms.Label
    Friend WithEvents L6 As System.Windows.Forms.Label
    Friend WithEvents Timer1 As System.Windows.Forms.Timer

End Class
