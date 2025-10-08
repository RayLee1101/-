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
        Me.Button1 = New System.Windows.Forms.Button()
        Me.PB1 = New System.Windows.Forms.PictureBox()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.Label1 = New System.Windows.Forms.Label()
        Me.C1 = New System.Windows.Forms.ComboBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.T1 = New System.Windows.Forms.TextBox()
        Me.ContextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.放大x2ToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.放大x15ToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.放大x12ToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.縮小x09ToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.縮小x07ToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.縮小x05ToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        CType(Me.PB1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ContextMenuStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(12, 14)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(141, 23)
        Me.Button1.TabIndex = 0
        Me.Button1.Text = "試著開啟圖檔吧！"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'PB1
        '
        Me.PB1.Location = New System.Drawing.Point(12, 188)
        Me.PB1.Name = "PB1"
        Me.PB1.Size = New System.Drawing.Size(100, 50)
        Me.PB1.TabIndex = 1
        Me.PB1.TabStop = False
        '
        'Timer1
        '
        Me.Timer1.Interval = 10
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("新細明體", 12.0!)
        Me.Label1.Location = New System.Drawing.Point(203, 17)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(56, 16)
        Me.Label1.TabIndex = 2
        Me.Label1.Text = "難度："
        '
        'C1
        '
        Me.C1.FormattingEnabled = True
        Me.C1.Items.AddRange(New Object() {"極簡單", "超簡單", "簡單", "普通", "困難", "超困難", "極困難"})
        Me.C1.Location = New System.Drawing.Point(259, 14)
        Me.C1.Name = "C1"
        Me.C1.Size = New System.Drawing.Size(67, 20)
        Me.C1.TabIndex = 3
        Me.C1.Text = "超簡單"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("新細明體", 12.0!)
        Me.Label2.Location = New System.Drawing.Point(357, 19)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(154, 16)
        Me.Label2.TabIndex = 4
        Me.Label2.Text = "影像大小縮放(0~5)："
        '
        'T1
        '
        Me.T1.Location = New System.Drawing.Point(511, 16)
        Me.T1.Name = "T1"
        Me.T1.Size = New System.Drawing.Size(77, 22)
        Me.T1.TabIndex = 5
        Me.T1.Text = "0.2"
        '
        'ContextMenuStrip1
        '
        Me.ContextMenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.放大x2ToolStripMenuItem, Me.放大x15ToolStripMenuItem, Me.放大x12ToolStripMenuItem, Me.縮小x09ToolStripMenuItem, Me.縮小x07ToolStripMenuItem, Me.縮小x05ToolStripMenuItem})
        Me.ContextMenuStrip1.Name = "ContextMenuStrip1"
        Me.ContextMenuStrip1.Size = New System.Drawing.Size(153, 158)
        '
        '放大x2ToolStripMenuItem
        '
        Me.放大x2ToolStripMenuItem.Name = "放大x2ToolStripMenuItem"
        Me.放大x2ToolStripMenuItem.Size = New System.Drawing.Size(152, 22)
        Me.放大x2ToolStripMenuItem.Text = "放大(x2)"
        '
        '放大x15ToolStripMenuItem
        '
        Me.放大x15ToolStripMenuItem.Name = "放大x15ToolStripMenuItem"
        Me.放大x15ToolStripMenuItem.Size = New System.Drawing.Size(152, 22)
        Me.放大x15ToolStripMenuItem.Text = "放大(x1.5)"
        '
        '放大x12ToolStripMenuItem
        '
        Me.放大x12ToolStripMenuItem.Name = "放大x12ToolStripMenuItem"
        Me.放大x12ToolStripMenuItem.Size = New System.Drawing.Size(152, 22)
        Me.放大x12ToolStripMenuItem.Text = "放大(x1.2)"
        '
        '縮小x09ToolStripMenuItem
        '
        Me.縮小x09ToolStripMenuItem.Name = "縮小x09ToolStripMenuItem"
        Me.縮小x09ToolStripMenuItem.Size = New System.Drawing.Size(152, 22)
        Me.縮小x09ToolStripMenuItem.Text = "縮小(x0.9)"
        '
        '縮小x07ToolStripMenuItem
        '
        Me.縮小x07ToolStripMenuItem.Name = "縮小x07ToolStripMenuItem"
        Me.縮小x07ToolStripMenuItem.Size = New System.Drawing.Size(152, 22)
        Me.縮小x07ToolStripMenuItem.Text = "縮小(x0.7)"
        '
        '縮小x05ToolStripMenuItem
        '
        Me.縮小x05ToolStripMenuItem.Name = "縮小x05ToolStripMenuItem"
        Me.縮小x05ToolStripMenuItem.Size = New System.Drawing.Size(152, 22)
        Me.縮小x05ToolStripMenuItem.Text = "縮小(x0.5)"
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(642, 520)
        Me.Controls.Add(Me.T1)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.C1)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.PB1)
        Me.Controls.Add(Me.Button1)
        Me.Name = "Form1"
        Me.Text = "智慧拼圖"
        CType(Me.PB1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ContextMenuStrip1.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents PB1 As System.Windows.Forms.PictureBox
    Friend WithEvents Timer1 As System.Windows.Forms.Timer
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents C1 As System.Windows.Forms.ComboBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents T1 As System.Windows.Forms.TextBox
    Friend WithEvents ContextMenuStrip1 As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents 放大x2ToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents 放大x15ToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents 放大x12ToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents 縮小x09ToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents 縮小x07ToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents 縮小x05ToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem

End Class
