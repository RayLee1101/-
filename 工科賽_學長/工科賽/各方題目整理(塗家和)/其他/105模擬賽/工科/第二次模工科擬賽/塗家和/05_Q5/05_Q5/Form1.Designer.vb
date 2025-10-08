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
        Me.Button2 = New System.Windows.Forms.Button()
        Me.Button3 = New System.Windows.Forms.Button()
        Me.Button4 = New System.Windows.Forms.Button()
        Me.P1 = New System.Windows.Forms.PictureBox()
        Me.P3 = New System.Windows.Forms.PictureBox()
        Me.P2 = New System.Windows.Forms.PictureBox()
        Me.P4 = New System.Windows.Forms.PictureBox()
        Me.Button5 = New System.Windows.Forms.Button()
        Me.P5 = New System.Windows.Forms.PictureBox()
        CType(Me.P1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.P3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.P2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.P4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.P5, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(23, 23)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(75, 23)
        Me.Button1.TabIndex = 0
        Me.Button1.Text = "載入影像1"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'Button2
        '
        Me.Button2.Location = New System.Drawing.Point(23, 314)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(75, 23)
        Me.Button2.TabIndex = 1
        Me.Button2.Text = "載入影像2"
        Me.Button2.UseVisualStyleBackColor = True
        '
        'Button3
        '
        Me.Button3.Location = New System.Drawing.Point(417, 23)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(75, 23)
        Me.Button3.TabIndex = 2
        Me.Button3.Text = "灰階影像1"
        Me.Button3.UseVisualStyleBackColor = True
        '
        'Button4
        '
        Me.Button4.Location = New System.Drawing.Point(417, 314)
        Me.Button4.Name = "Button4"
        Me.Button4.Size = New System.Drawing.Size(75, 23)
        Me.Button4.TabIndex = 3
        Me.Button4.Text = "灰階影像2"
        Me.Button4.UseVisualStyleBackColor = True
        '
        'P1
        '
        Me.P1.Location = New System.Drawing.Point(23, 52)
        Me.P1.Name = "P1"
        Me.P1.Size = New System.Drawing.Size(391, 256)
        Me.P1.TabIndex = 4
        Me.P1.TabStop = False
        '
        'P3
        '
        Me.P3.Location = New System.Drawing.Point(23, 343)
        Me.P3.Name = "P3"
        Me.P3.Size = New System.Drawing.Size(391, 256)
        Me.P3.TabIndex = 5
        Me.P3.TabStop = False
        '
        'P2
        '
        Me.P2.Location = New System.Drawing.Point(417, 52)
        Me.P2.Name = "P2"
        Me.P2.Size = New System.Drawing.Size(391, 256)
        Me.P2.TabIndex = 6
        Me.P2.TabStop = False
        '
        'P4
        '
        Me.P4.Location = New System.Drawing.Point(417, 343)
        Me.P4.Name = "P4"
        Me.P4.Size = New System.Drawing.Size(391, 256)
        Me.P4.TabIndex = 7
        Me.P4.TabStop = False
        '
        'Button5
        '
        Me.Button5.Location = New System.Drawing.Point(823, 155)
        Me.Button5.Name = "Button5"
        Me.Button5.Size = New System.Drawing.Size(75, 23)
        Me.Button5.TabIndex = 8
        Me.Button5.Text = "兩影像相減"
        Me.Button5.UseVisualStyleBackColor = True
        '
        'P5
        '
        Me.P5.BackColor = System.Drawing.SystemColors.Control
        Me.P5.Location = New System.Drawing.Point(823, 195)
        Me.P5.Name = "P5"
        Me.P5.Size = New System.Drawing.Size(391, 256)
        Me.P5.TabIndex = 9
        Me.P5.TabStop = False
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1283, 641)
        Me.Controls.Add(Me.P5)
        Me.Controls.Add(Me.Button5)
        Me.Controls.Add(Me.P4)
        Me.Controls.Add(Me.P2)
        Me.Controls.Add(Me.P3)
        Me.Controls.Add(Me.P1)
        Me.Controls.Add(Me.Button4)
        Me.Controls.Add(Me.Button3)
        Me.Controls.Add(Me.Button2)
        Me.Controls.Add(Me.Button1)
        Me.Name = "Form1"
        Me.Text = "Form1"
        CType(Me.P1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.P3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.P2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.P4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.P5, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents Button2 As System.Windows.Forms.Button
    Friend WithEvents Button3 As System.Windows.Forms.Button
    Friend WithEvents Button4 As System.Windows.Forms.Button
    Friend WithEvents P1 As System.Windows.Forms.PictureBox
    Friend WithEvents P3 As System.Windows.Forms.PictureBox
    Friend WithEvents P2 As System.Windows.Forms.PictureBox
    Friend WithEvents P4 As System.Windows.Forms.PictureBox
    Friend WithEvents Button5 As System.Windows.Forms.Button
    Friend WithEvents P5 As System.Windows.Forms.PictureBox

End Class
