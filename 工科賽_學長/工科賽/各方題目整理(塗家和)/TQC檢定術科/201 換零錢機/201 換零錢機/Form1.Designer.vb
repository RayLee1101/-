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
        Me.功能ToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.兌換ToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.離開ToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.T1 = New System.Windows.Forms.TextBox()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.C1 = New System.Windows.Forms.CheckBox()
        Me.C2 = New System.Windows.Forms.CheckBox()
        Me.C3 = New System.Windows.Forms.CheckBox()
        Me.C4 = New System.Windows.Forms.CheckBox()
        Me.T2 = New System.Windows.Forms.TextBox()
        Me.T3 = New System.Windows.Forms.TextBox()
        Me.T4 = New System.Windows.Forms.TextBox()
        Me.T5 = New System.Windows.Forms.TextBox()
        Me.MenuStrip1.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'MenuStrip1
        '
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.功能ToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Size = New System.Drawing.Size(358, 24)
        Me.MenuStrip1.TabIndex = 0
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        '功能ToolStripMenuItem
        '
        Me.功能ToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.兌換ToolStripMenuItem, Me.離開ToolStripMenuItem})
        Me.功能ToolStripMenuItem.Name = "功能ToolStripMenuItem"
        Me.功能ToolStripMenuItem.ShortcutKeyDisplayString = ""
        Me.功能ToolStripMenuItem.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.F), System.Windows.Forms.Keys)
        Me.功能ToolStripMenuItem.Size = New System.Drawing.Size(58, 20)
        Me.功能ToolStripMenuItem.Text = "功能(F)"
        '
        '兌換ToolStripMenuItem
        '
        Me.兌換ToolStripMenuItem.Name = "兌換ToolStripMenuItem"
        Me.兌換ToolStripMenuItem.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.C), System.Windows.Forms.Keys)
        Me.兌換ToolStripMenuItem.Size = New System.Drawing.Size(160, 22)
        Me.兌換ToolStripMenuItem.Text = "兌換(C)"
        '
        '離開ToolStripMenuItem
        '
        Me.離開ToolStripMenuItem.Name = "離開ToolStripMenuItem"
        Me.離開ToolStripMenuItem.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.X), System.Windows.Forms.Keys)
        Me.離開ToolStripMenuItem.Size = New System.Drawing.Size(160, 22)
        Me.離開ToolStripMenuItem.Text = "離開(X)"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(30, 39)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(65, 12)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "兌換金額："
        '
        'T1
        '
        Me.T1.Location = New System.Drawing.Point(96, 33)
        Me.T1.Name = "T1"
        Me.T1.Size = New System.Drawing.Size(229, 22)
        Me.T1.TabIndex = 2
        Me.T1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.T5)
        Me.GroupBox1.Controls.Add(Me.T4)
        Me.GroupBox1.Controls.Add(Me.T3)
        Me.GroupBox1.Controls.Add(Me.T2)
        Me.GroupBox1.Controls.Add(Me.C4)
        Me.GroupBox1.Controls.Add(Me.C3)
        Me.GroupBox1.Controls.Add(Me.C2)
        Me.GroupBox1.Controls.Add(Me.C1)
        Me.GroupBox1.Location = New System.Drawing.Point(32, 71)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(293, 85)
        Me.GroupBox1.TabIndex = 3
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "兌換種類"
        '
        'C1
        '
        Me.C1.AutoSize = True
        Me.C1.Location = New System.Drawing.Point(21, 31)
        Me.C1.Name = "C1"
        Me.C1.Size = New System.Drawing.Size(42, 16)
        Me.C1.TabIndex = 0
        Me.C1.Text = "$50"
        Me.C1.UseVisualStyleBackColor = True
        '
        'C2
        '
        Me.C2.AutoSize = True
        Me.C2.Location = New System.Drawing.Point(73, 31)
        Me.C2.Name = "C2"
        Me.C2.Size = New System.Drawing.Size(42, 16)
        Me.C2.TabIndex = 1
        Me.C2.Text = "$10"
        Me.C2.UseVisualStyleBackColor = True
        '
        'C3
        '
        Me.C3.AutoSize = True
        Me.C3.Location = New System.Drawing.Point(131, 31)
        Me.C3.Name = "C3"
        Me.C3.Size = New System.Drawing.Size(36, 16)
        Me.C3.TabIndex = 2
        Me.C3.Text = "$5"
        Me.C3.UseVisualStyleBackColor = True
        '
        'C4
        '
        Me.C4.AutoSize = True
        Me.C4.Location = New System.Drawing.Point(189, 31)
        Me.C4.Name = "C4"
        Me.C4.Size = New System.Drawing.Size(36, 16)
        Me.C4.TabIndex = 3
        Me.C4.Text = "$1"
        Me.C4.UseVisualStyleBackColor = True
        '
        'T2
        '
        Me.T2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.T2.Location = New System.Drawing.Point(21, 53)
        Me.T2.Name = "T2"
        Me.T2.Size = New System.Drawing.Size(42, 22)
        Me.T2.TabIndex = 4
        Me.T2.Text = "0"
        Me.T2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'T3
        '
        Me.T3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.T3.Location = New System.Drawing.Point(73, 53)
        Me.T3.Name = "T3"
        Me.T3.Size = New System.Drawing.Size(42, 22)
        Me.T3.TabIndex = 5
        Me.T3.Text = "0"
        Me.T3.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'T4
        '
        Me.T4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.T4.Location = New System.Drawing.Point(131, 53)
        Me.T4.Name = "T4"
        Me.T4.Size = New System.Drawing.Size(42, 22)
        Me.T4.TabIndex = 6
        Me.T4.Text = "0"
        Me.T4.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'T5
        '
        Me.T5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.T5.Location = New System.Drawing.Point(189, 53)
        Me.T5.Name = "T5"
        Me.T5.Size = New System.Drawing.Size(74, 22)
        Me.T5.TabIndex = 7
        Me.T5.Text = "0"
        Me.T5.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(358, 164)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.T1)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.MenuStrip1)
        Me.MainMenuStrip = Me.MenuStrip1
        Me.Name = "Form1"
        Me.Text = "換零錢機"
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents MenuStrip1 As System.Windows.Forms.MenuStrip
    Friend WithEvents 功能ToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents 兌換ToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents 離開ToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents T1 As System.Windows.Forms.TextBox
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents T5 As System.Windows.Forms.TextBox
    Friend WithEvents T4 As System.Windows.Forms.TextBox
    Friend WithEvents T3 As System.Windows.Forms.TextBox
    Friend WithEvents T2 As System.Windows.Forms.TextBox
    Friend WithEvents C4 As System.Windows.Forms.CheckBox
    Friend WithEvents C3 As System.Windows.Forms.CheckBox
    Friend WithEvents C2 As System.Windows.Forms.CheckBox
    Friend WithEvents C1 As System.Windows.Forms.CheckBox

End Class
