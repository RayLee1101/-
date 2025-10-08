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
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.功能選單ToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.冰品選擇ToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.八寶冰ToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.水果冰ToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.重選ToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.結束ToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.L1 = New System.Windows.Forms.ListBox()
        Me.L2 = New System.Windows.Forms.ListBox()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Lb1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.TextBox1 = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.TextBox2 = New System.Windows.Forms.TextBox()
        Me.Lb2 = New System.Windows.Forms.Label()
        Me.MenuStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'MenuStrip1
        '
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.功能選單ToolStripMenuItem, Me.結束ToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Size = New System.Drawing.Size(347, 24)
        Me.MenuStrip1.TabIndex = 0
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        '功能選單ToolStripMenuItem
        '
        Me.功能選單ToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.冰品選擇ToolStripMenuItem, Me.重選ToolStripMenuItem})
        Me.功能選單ToolStripMenuItem.Name = "功能選單ToolStripMenuItem"
        Me.功能選單ToolStripMenuItem.Size = New System.Drawing.Size(68, 20)
        Me.功能選單ToolStripMenuItem.Text = "功能選單"
        '
        '冰品選擇ToolStripMenuItem
        '
        Me.冰品選擇ToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.八寶冰ToolStripMenuItem, Me.水果冰ToolStripMenuItem})
        Me.冰品選擇ToolStripMenuItem.Name = "冰品選擇ToolStripMenuItem"
        Me.冰品選擇ToolStripMenuItem.Size = New System.Drawing.Size(152, 22)
        Me.冰品選擇ToolStripMenuItem.Text = "冰品選擇"
        '
        '八寶冰ToolStripMenuItem
        '
        Me.八寶冰ToolStripMenuItem.Name = "八寶冰ToolStripMenuItem"
        Me.八寶冰ToolStripMenuItem.Size = New System.Drawing.Size(152, 22)
        Me.八寶冰ToolStripMenuItem.Text = "八寶冰"
        '
        '水果冰ToolStripMenuItem
        '
        Me.水果冰ToolStripMenuItem.Name = "水果冰ToolStripMenuItem"
        Me.水果冰ToolStripMenuItem.Size = New System.Drawing.Size(152, 22)
        Me.水果冰ToolStripMenuItem.Text = "水果冰"
        '
        '重選ToolStripMenuItem
        '
        Me.重選ToolStripMenuItem.Name = "重選ToolStripMenuItem"
        Me.重選ToolStripMenuItem.Size = New System.Drawing.Size(152, 22)
        Me.重選ToolStripMenuItem.Text = "重選"
        '
        '結束ToolStripMenuItem
        '
        Me.結束ToolStripMenuItem.Name = "結束ToolStripMenuItem"
        Me.結束ToolStripMenuItem.Size = New System.Drawing.Size(44, 20)
        Me.結束ToolStripMenuItem.Text = "結束"
        '
        'L1
        '
        Me.L1.FormattingEnabled = True
        Me.L1.ItemHeight = 12
        Me.L1.Location = New System.Drawing.Point(12, 76)
        Me.L1.Name = "L1"
        Me.L1.Size = New System.Drawing.Size(120, 112)
        Me.L1.TabIndex = 1
        '
        'L2
        '
        Me.L2.FormattingEnabled = True
        Me.L2.ItemHeight = 12
        Me.L2.Location = New System.Drawing.Point(215, 76)
        Me.L2.Name = "L2"
        Me.L2.Size = New System.Drawing.Size(120, 112)
        Me.L2.TabIndex = 2
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(138, 89)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(75, 23)
        Me.Button1.TabIndex = 3
        Me.Button1.Text = ">>"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'Button2
        '
        Me.Button2.Location = New System.Drawing.Point(138, 147)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(75, 23)
        Me.Button2.TabIndex = 4
        Me.Button2.Text = "<<"
        Me.Button2.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("新細明體", 12.0!)
        Me.Label1.Location = New System.Drawing.Point(12, 233)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(40, 16)
        Me.Label1.TabIndex = 5
        Me.Label1.Text = "單價"
        '
        'Lb1
        '
        Me.Lb1.AutoSize = True
        Me.Lb1.Font = New System.Drawing.Font("新細明體", 12.0!)
        Me.Lb1.Location = New System.Drawing.Point(67, 233)
        Me.Lb1.Name = "Lb1"
        Me.Lb1.Size = New System.Drawing.Size(16, 16)
        Me.Lb1.TabIndex = 6
        Me.Lb1.Text = "0"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("新細明體", 12.0!)
        Me.Label2.Location = New System.Drawing.Point(92, 233)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(40, 16)
        Me.Label2.TabIndex = 7
        Me.Label2.Text = "數量"
        '
        'TextBox1
        '
        Me.TextBox1.Location = New System.Drawing.Point(137, 230)
        Me.TextBox1.Name = "TextBox1"
        Me.TextBox1.Size = New System.Drawing.Size(49, 22)
        Me.TextBox1.TabIndex = 8
        Me.TextBox1.Text = "1"
        Me.TextBox1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("新細明體", 12.0!)
        Me.Label3.Location = New System.Drawing.Point(203, 233)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(40, 16)
        Me.Label3.TabIndex = 9
        Me.Label3.Text = "合計"
        '
        'TextBox2
        '
        Me.TextBox2.BackColor = System.Drawing.SystemColors.MenuText
        Me.TextBox2.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.TextBox2.Font = New System.Drawing.Font("新細明體", 12.0!)
        Me.TextBox2.ForeColor = System.Drawing.Color.LawnGreen
        Me.TextBox2.Location = New System.Drawing.Point(249, 230)
        Me.TextBox2.Name = "TextBox2"
        Me.TextBox2.Size = New System.Drawing.Size(75, 20)
        Me.TextBox2.TabIndex = 10
        Me.TextBox2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Lb2
        '
        Me.Lb2.AutoSize = True
        Me.Lb2.Location = New System.Drawing.Point(247, 36)
        Me.Lb2.Name = "Lb2"
        Me.Lb2.Size = New System.Drawing.Size(65, 12)
        Me.Lb2.TabIndex = 11
        Me.Lb2.Text = "請選擇冰品"
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(347, 267)
        Me.Controls.Add(Me.Lb2)
        Me.Controls.Add(Me.TextBox2)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.TextBox1)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Lb1)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.Button2)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.L2)
        Me.Controls.Add(Me.L1)
        Me.Controls.Add(Me.MenuStrip1)
        Me.Name = "Form1"
        Me.Text = "剉冰店"
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents MenuStrip1 As System.Windows.Forms.MenuStrip
    Friend WithEvents 功能選單ToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents 冰品選擇ToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents 八寶冰ToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents 水果冰ToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents 重選ToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents 結束ToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents L1 As System.Windows.Forms.ListBox
    Friend WithEvents L2 As System.Windows.Forms.ListBox
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents Button2 As System.Windows.Forms.Button
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Lb1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents TextBox1 As System.Windows.Forms.TextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents TextBox2 As System.Windows.Forms.TextBox
    Friend WithEvents Lb2 As System.Windows.Forms.Label

End Class
