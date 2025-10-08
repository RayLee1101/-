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
        Me.P3 = New System.Windows.Forms.PictureBox()
        Me.P2 = New System.Windows.Forms.PictureBox()
        Me.P1 = New System.Windows.Forms.PictureBox()
        Me.Ps1 = New System.Windows.Forms.PictureBox()
        Me.Ps2 = New System.Windows.Forms.PictureBox()
        Me.Ps3 = New System.Windows.Forms.PictureBox()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        CType(Me.P3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.P2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.P1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Ps1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Ps2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Ps3, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'P3
        '
        Me.P3.BackColor = System.Drawing.SystemColors.MenuHighlight
        Me.P3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.P3.Location = New System.Drawing.Point(82, 176)
        Me.P3.Name = "P3"
        Me.P3.Size = New System.Drawing.Size(100, 18)
        Me.P3.TabIndex = 0
        Me.P3.TabStop = False
        '
        'P2
        '
        Me.P2.BackColor = System.Drawing.SystemColors.MenuHighlight
        Me.P2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.P2.Location = New System.Drawing.Point(93, 159)
        Me.P2.Name = "P2"
        Me.P2.Size = New System.Drawing.Size(79, 18)
        Me.P2.TabIndex = 1
        Me.P2.TabStop = False
        '
        'P1
        '
        Me.P1.BackColor = System.Drawing.SystemColors.MenuHighlight
        Me.P1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.P1.Location = New System.Drawing.Point(106, 142)
        Me.P1.Name = "P1"
        Me.P1.Size = New System.Drawing.Size(53, 18)
        Me.P1.TabIndex = 2
        Me.P1.TabStop = False
        '
        'Ps1
        '
        Me.Ps1.Location = New System.Drawing.Point(82, 74)
        Me.Ps1.Name = "Ps1"
        Me.Ps1.Size = New System.Drawing.Size(100, 120)
        Me.Ps1.TabIndex = 3
        Me.Ps1.TabStop = False
        '
        'Ps2
        '
        Me.Ps2.Location = New System.Drawing.Point(216, 74)
        Me.Ps2.Name = "Ps2"
        Me.Ps2.Size = New System.Drawing.Size(100, 120)
        Me.Ps2.TabIndex = 5
        Me.Ps2.TabStop = False
        '
        'Ps3
        '
        Me.Ps3.Location = New System.Drawing.Point(350, 74)
        Me.Ps3.Name = "Ps3"
        Me.Ps3.Size = New System.Drawing.Size(100, 120)
        Me.Ps3.TabIndex = 6
        Me.Ps3.TabStop = False
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(22, 28)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(75, 23)
        Me.Button1.TabIndex = 7
        Me.Button1.Text = "Show"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'Timer1
        '
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(528, 266)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.P1)
        Me.Controls.Add(Me.P2)
        Me.Controls.Add(Me.P3)
        Me.Controls.Add(Me.Ps1)
        Me.Controls.Add(Me.Ps2)
        Me.Controls.Add(Me.Ps3)
        Me.Name = "Form1"
        Me.Text = "河內塔"
        CType(Me.P3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.P2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.P1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Ps1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Ps2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Ps3, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents P3 As System.Windows.Forms.PictureBox
    Friend WithEvents P2 As System.Windows.Forms.PictureBox
    Friend WithEvents P1 As System.Windows.Forms.PictureBox
    Friend WithEvents Ps1 As System.Windows.Forms.PictureBox
    Friend WithEvents Ps2 As System.Windows.Forms.PictureBox
    Friend WithEvents Ps3 As System.Windows.Forms.PictureBox
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents Timer1 As System.Windows.Forms.Timer

End Class
