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
        Me.功能FToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.票選第一品牌OToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.離開XToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.T1 = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.R1 = New System.Windows.Forms.RadioButton()
        Me.R2 = New System.Windows.Forms.RadioButton()
        Me.R3 = New System.Windows.Forms.RadioButton()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.T2 = New System.Windows.Forms.TextBox()
        Me.T3 = New System.Windows.Forms.TextBox()
        Me.T4 = New System.Windows.Forms.TextBox()
        Me.MenuStrip1.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        Me.SuspendLayout()
        '
        'MenuStrip1
        '
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.功能FToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Size = New System.Drawing.Size(308, 24)
        Me.MenuStrip1.TabIndex = 0
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        '功能FToolStripMenuItem
        '
        Me.功能FToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.票選第一品牌OToolStripMenuItem, Me.離開XToolStripMenuItem})
        Me.功能FToolStripMenuItem.Name = "功能FToolStripMenuItem"
        Me.功能FToolStripMenuItem.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.F), System.Windows.Forms.Keys)
        Me.功能FToolStripMenuItem.Size = New System.Drawing.Size(58, 20)
        Me.功能FToolStripMenuItem.Text = "功能(F)"
        '
        '票選第一品牌OToolStripMenuItem
        '
        Me.票選第一品牌OToolStripMenuItem.Name = "票選第一品牌OToolStripMenuItem"
        Me.票選第一品牌OToolStripMenuItem.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.O), System.Windows.Forms.Keys)
        Me.票選第一品牌OToolStripMenuItem.Size = New System.Drawing.Size(212, 22)
        Me.票選第一品牌OToolStripMenuItem.Text = "票選第一品牌(O)"
        '
        '離開XToolStripMenuItem
        '
        Me.離開XToolStripMenuItem.Name = "離開XToolStripMenuItem"
        Me.離開XToolStripMenuItem.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.X), System.Windows.Forms.Keys)
        Me.離開XToolStripMenuItem.Size = New System.Drawing.Size(212, 22)
        Me.離開XToolStripMenuItem.Text = "離開(X)"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.Button1)
        Me.GroupBox1.Controls.Add(Me.T1)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 42)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(288, 54)
        Me.GroupBox1.TabIndex = 1
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "熱門手機品牌的票選系統"
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(192, 18)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(75, 23)
        Me.Button1.TabIndex = 2
        Me.Button1.Text = "參與投票"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'T1
        '
        Me.T1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.T1.Location = New System.Drawing.Point(86, 21)
        Me.T1.Name = "T1"
        Me.T1.ReadOnly = True
        Me.T1.Size = New System.Drawing.Size(82, 22)
        Me.T1.TabIndex = 2
        Me.T1.Text = "0"
        Me.T1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(19, 28)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(65, 12)
        Me.Label1.TabIndex = 2
        Me.Label1.Text = "總投票數："
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.R3)
        Me.GroupBox2.Controls.Add(Me.R2)
        Me.GroupBox2.Controls.Add(Me.R1)
        Me.GroupBox2.Location = New System.Drawing.Point(12, 102)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(181, 156)
        Me.GroupBox2.TabIndex = 2
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "選擇手機品牌"
        '
        'R1
        '
        Me.R1.AutoSize = True
        Me.R1.Location = New System.Drawing.Point(21, 33)
        Me.R1.Name = "R1"
        Me.R1.Size = New System.Drawing.Size(114, 16)
        Me.R1.TabIndex = 0
        Me.R1.TabStop = True
        Me.R1.Text = "Motorola摩托羅拉"
        Me.R1.UseVisualStyleBackColor = True
        '
        'R2
        '
        Me.R2.AutoSize = True
        Me.R2.Location = New System.Drawing.Point(21, 78)
        Me.R2.Name = "R2"
        Me.R2.Size = New System.Drawing.Size(150, 16)
        Me.R2.TabIndex = 1
        Me.R2.TabStop = True
        Me.R2.Text = "SonyErricsson新力易利信"
        Me.R2.UseVisualStyleBackColor = True
        '
        'R3
        '
        Me.R3.AutoSize = True
        Me.R3.Location = New System.Drawing.Point(21, 123)
        Me.R3.Name = "R3"
        Me.R3.Size = New System.Drawing.Size(87, 16)
        Me.R3.TabIndex = 2
        Me.R3.TabStop = True
        Me.R3.Text = "Nokia諾基亞"
        Me.R3.UseVisualStyleBackColor = True
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.T4)
        Me.GroupBox3.Controls.Add(Me.T3)
        Me.GroupBox3.Controls.Add(Me.T2)
        Me.GroupBox3.Location = New System.Drawing.Point(203, 102)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(92, 151)
        Me.GroupBox3.TabIndex = 3
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "目前票數"
        '
        'T2
        '
        Me.T2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.T2.Location = New System.Drawing.Point(7, 33)
        Me.T2.Name = "T2"
        Me.T2.ReadOnly = True
        Me.T2.Size = New System.Drawing.Size(68, 22)
        Me.T2.TabIndex = 0
        Me.T2.Text = "0"
        Me.T2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'T3
        '
        Me.T3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.T3.Location = New System.Drawing.Point(7, 78)
        Me.T3.Name = "T3"
        Me.T3.ReadOnly = True
        Me.T3.Size = New System.Drawing.Size(68, 22)
        Me.T3.TabIndex = 1
        Me.T3.Text = "0"
        Me.T3.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'T4
        '
        Me.T4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.T4.Location = New System.Drawing.Point(7, 123)
        Me.T4.Name = "T4"
        Me.T4.ReadOnly = True
        Me.T4.Size = New System.Drawing.Size(68, 22)
        Me.T4.TabIndex = 2
        Me.T4.Text = "0"
        Me.T4.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(308, 265)
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.MenuStrip1)
        Me.MainMenuStrip = Me.MenuStrip1
        Me.Name = "Form1"
        Me.Text = "熱門手機品牌票選"
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents MenuStrip1 As System.Windows.Forms.MenuStrip
    Friend WithEvents 功能FToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents 票選第一品牌OToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents 離開XToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents T1 As System.Windows.Forms.TextBox
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents R3 As System.Windows.Forms.RadioButton
    Friend WithEvents R2 As System.Windows.Forms.RadioButton
    Friend WithEvents R1 As System.Windows.Forms.RadioButton
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents T4 As System.Windows.Forms.TextBox
    Friend WithEvents T3 As System.Windows.Forms.TextBox
    Friend WithEvents T2 As System.Windows.Forms.TextBox

End Class
