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
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.C1 = New System.Windows.Forms.ComboBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.T1 = New System.Windows.Forms.TextBox()
        Me.ContextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.放大ToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.放大15ToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.放大2ToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.縮小05ToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.縮小07ToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.縮小ToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.Button3 = New System.Windows.Forms.Button()
        Me.ImageList1 = New System.Windows.Forms.ImageList(Me.components)
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ContextMenuStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(16, 12)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(146, 23)
        Me.Button1.TabIndex = 0
        Me.Button1.Text = "試著開啟圖檔吧！"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'Button2
        '
        Me.Button2.Location = New System.Drawing.Point(555, 12)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(94, 23)
        Me.Button2.TabIndex = 1
        Me.Button2.Text = "我拼好了！"
        Me.Button2.UseVisualStyleBackColor = True
        '
        'PictureBox1
        '
        Me.PictureBox1.Location = New System.Drawing.Point(16, 228)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(158, 98)
        Me.PictureBox1.TabIndex = 2
        Me.PictureBox1.TabStop = False
        '
        'C1
        '
        Me.C1.FormattingEnabled = True
        Me.C1.Items.AddRange(New Object() {"極簡單", "超簡單", "簡單", "普通", "難", "困難", "超困難", "極困難"})
        Me.C1.Location = New System.Drawing.Point(234, 13)
        Me.C1.Name = "C1"
        Me.C1.Size = New System.Drawing.Size(72, 20)
        Me.C1.TabIndex = 3
        Me.C1.TabStop = False
        Me.C1.Text = "超簡單"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(193, 18)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(41, 12)
        Me.Label1.TabIndex = 4
        Me.Label1.Text = "難度："
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(320, 16)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(115, 12)
        Me.Label2.TabIndex = 5
        Me.Label2.Text = "使用圖檔比率(0~5)："
        Me.Label2.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'T1
        '
        Me.T1.Location = New System.Drawing.Point(436, 11)
        Me.T1.Name = "T1"
        Me.T1.Size = New System.Drawing.Size(63, 22)
        Me.T1.TabIndex = 6
        Me.T1.TabStop = False
        Me.T1.Text = "1"
        '
        'ContextMenuStrip1
        '
        Me.ContextMenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.放大ToolStripMenuItem, Me.放大15ToolStripMenuItem, Me.放大2ToolStripMenuItem, Me.縮小05ToolStripMenuItem, Me.縮小07ToolStripMenuItem, Me.縮小ToolStripMenuItem})
        Me.ContextMenuStrip1.Name = "ContextMenuStrip1"
        Me.ContextMenuStrip1.Size = New System.Drawing.Size(131, 136)
        '
        '放大ToolStripMenuItem
        '
        Me.放大ToolStripMenuItem.Name = "放大ToolStripMenuItem"
        Me.放大ToolStripMenuItem.Size = New System.Drawing.Size(130, 22)
        Me.放大ToolStripMenuItem.Text = "放大(*1.1)"
        '
        '放大15ToolStripMenuItem
        '
        Me.放大15ToolStripMenuItem.Name = "放大15ToolStripMenuItem"
        Me.放大15ToolStripMenuItem.Size = New System.Drawing.Size(130, 22)
        Me.放大15ToolStripMenuItem.Text = "放大(*1.5)"
        '
        '放大2ToolStripMenuItem
        '
        Me.放大2ToolStripMenuItem.Name = "放大2ToolStripMenuItem"
        Me.放大2ToolStripMenuItem.Size = New System.Drawing.Size(130, 22)
        Me.放大2ToolStripMenuItem.Text = "放大(*2)"
        '
        '縮小05ToolStripMenuItem
        '
        Me.縮小05ToolStripMenuItem.Name = "縮小05ToolStripMenuItem"
        Me.縮小05ToolStripMenuItem.Size = New System.Drawing.Size(130, 22)
        Me.縮小05ToolStripMenuItem.Text = "縮小(*0.5)"
        '
        '縮小07ToolStripMenuItem
        '
        Me.縮小07ToolStripMenuItem.Name = "縮小07ToolStripMenuItem"
        Me.縮小07ToolStripMenuItem.Size = New System.Drawing.Size(130, 22)
        Me.縮小07ToolStripMenuItem.Text = "縮小(*0.7)"
        '
        '縮小ToolStripMenuItem
        '
        Me.縮小ToolStripMenuItem.Name = "縮小ToolStripMenuItem"
        Me.縮小ToolStripMenuItem.Size = New System.Drawing.Size(130, 22)
        Me.縮小ToolStripMenuItem.Text = "縮小(*0.9)"
        '
        'Button3
        '
        Me.Button3.Location = New System.Drawing.Point(16, 41)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(146, 23)
        Me.Button3.TabIndex = 7
        Me.Button3.Text = "隨機載入圖片"
        Me.Button3.UseVisualStyleBackColor = True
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
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(667, 551)
        Me.Controls.Add(Me.Button3)
        Me.Controls.Add(Me.T1)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.C1)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.Button2)
        Me.Controls.Add(Me.Button1)
        Me.Name = "Form1"
        Me.Text = "令人興奮的拼圖遊戲"
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ContextMenuStrip1.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents Button2 As System.Windows.Forms.Button
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents C1 As System.Windows.Forms.ComboBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents T1 As System.Windows.Forms.TextBox
    Friend WithEvents ContextMenuStrip1 As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents 放大ToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents 縮小ToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents 放大15ToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents 放大2ToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents 縮小07ToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents 縮小05ToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents Button3 As System.Windows.Forms.Button
    Friend WithEvents ImageList1 As System.Windows.Forms.ImageList

End Class
