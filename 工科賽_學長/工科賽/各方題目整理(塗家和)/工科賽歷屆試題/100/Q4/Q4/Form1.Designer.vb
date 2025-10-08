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
        Me.檔案FileToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.開起彩色影像檔OpenColorImageToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.結束ExitToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.功能要求ToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.彩色影像轉灰階影像ToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.畫出灰階影像直方圖ToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.求最小灰階和最大灰階ToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.求出現最多之灰階和此機率ToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.P1 = New System.Windows.Forms.PictureBox()
        Me.P2 = New System.Windows.Forms.PictureBox()
        Me.P3 = New System.Windows.Forms.PictureBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.T1 = New System.Windows.Forms.TextBox()
        Me.T2 = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.T3 = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.T4 = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.MenuStrip1.SuspendLayout()
        CType(Me.P1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.P2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.P3, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'MenuStrip1
        '
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.檔案FileToolStripMenuItem, Me.功能要求ToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Size = New System.Drawing.Size(786, 24)
        Me.MenuStrip1.TabIndex = 0
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        '檔案FileToolStripMenuItem
        '
        Me.檔案FileToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.開起彩色影像檔OpenColorImageToolStripMenuItem, Me.結束ExitToolStripMenuItem})
        Me.檔案FileToolStripMenuItem.Name = "檔案FileToolStripMenuItem"
        Me.檔案FileToolStripMenuItem.Size = New System.Drawing.Size(71, 20)
        Me.檔案FileToolStripMenuItem.Text = "檔案(File)"
        '
        '開起彩色影像檔OpenColorImageToolStripMenuItem
        '
        Me.開起彩色影像檔OpenColorImageToolStripMenuItem.Name = "開起彩色影像檔OpenColorImageToolStripMenuItem"
        Me.開起彩色影像檔OpenColorImageToolStripMenuItem.Size = New System.Drawing.Size(267, 22)
        Me.開起彩色影像檔OpenColorImageToolStripMenuItem.Text = "開起彩色影像檔(OpenColorImage)"
        '
        '結束ExitToolStripMenuItem
        '
        Me.結束ExitToolStripMenuItem.Name = "結束ExitToolStripMenuItem"
        Me.結束ExitToolStripMenuItem.Size = New System.Drawing.Size(267, 22)
        Me.結束ExitToolStripMenuItem.Text = "結束(Exit)"
        '
        '功能要求ToolStripMenuItem
        '
        Me.功能要求ToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.彩色影像轉灰階影像ToolStripMenuItem, Me.畫出灰階影像直方圖ToolStripMenuItem, Me.求最小灰階和最大灰階ToolStripMenuItem, Me.求出現最多之灰階和此機率ToolStripMenuItem})
        Me.功能要求ToolStripMenuItem.Name = "功能要求ToolStripMenuItem"
        Me.功能要求ToolStripMenuItem.Size = New System.Drawing.Size(68, 20)
        Me.功能要求ToolStripMenuItem.Text = "功能要求"
        '
        '彩色影像轉灰階影像ToolStripMenuItem
        '
        Me.彩色影像轉灰階影像ToolStripMenuItem.Name = "彩色影像轉灰階影像ToolStripMenuItem"
        Me.彩色影像轉灰階影像ToolStripMenuItem.Size = New System.Drawing.Size(220, 22)
        Me.彩色影像轉灰階影像ToolStripMenuItem.Text = "彩色影像轉灰階影像"
        '
        '畫出灰階影像直方圖ToolStripMenuItem
        '
        Me.畫出灰階影像直方圖ToolStripMenuItem.Name = "畫出灰階影像直方圖ToolStripMenuItem"
        Me.畫出灰階影像直方圖ToolStripMenuItem.Size = New System.Drawing.Size(220, 22)
        Me.畫出灰階影像直方圖ToolStripMenuItem.Text = "畫出灰階影像直方圖"
        '
        '求最小灰階和最大灰階ToolStripMenuItem
        '
        Me.求最小灰階和最大灰階ToolStripMenuItem.Name = "求最小灰階和最大灰階ToolStripMenuItem"
        Me.求最小灰階和最大灰階ToolStripMenuItem.Size = New System.Drawing.Size(220, 22)
        Me.求最小灰階和最大灰階ToolStripMenuItem.Text = "求最小灰階和最大灰階"
        '
        '求出現最多之灰階和此機率ToolStripMenuItem
        '
        Me.求出現最多之灰階和此機率ToolStripMenuItem.Name = "求出現最多之灰階和此機率ToolStripMenuItem"
        Me.求出現最多之灰階和此機率ToolStripMenuItem.Size = New System.Drawing.Size(220, 22)
        Me.求出現最多之灰階和此機率ToolStripMenuItem.Text = "求出現最多之灰階和此機率"
        '
        'P1
        '
        Me.P1.Location = New System.Drawing.Point(48, 59)
        Me.P1.Name = "P1"
        Me.P1.Size = New System.Drawing.Size(203, 261)
        Me.P1.TabIndex = 1
        Me.P1.TabStop = False
        '
        'P2
        '
        Me.P2.Location = New System.Drawing.Point(304, 59)
        Me.P2.Name = "P2"
        Me.P2.Size = New System.Drawing.Size(197, 261)
        Me.P2.TabIndex = 2
        Me.P2.TabStop = False
        '
        'P3
        '
        Me.P3.Location = New System.Drawing.Point(517, 59)
        Me.P3.Name = "P3"
        Me.P3.Size = New System.Drawing.Size(255, 255)
        Me.P3.TabIndex = 3
        Me.P3.TabStop = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(30, 44)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(120, 12)
        Me.Label1.TabIndex = 4
        Me.Label1.Text = "彩色影像(Color Image)"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(279, 44)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(145, 12)
        Me.Label2.TabIndex = 5
        Me.Label2.Text = "灰階影像(Gray Level Image)"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(522, 44)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(242, 12)
        Me.Label3.TabIndex = 6
        Me.Label3.Text = "灰階影像直方圖(Histogram of GrayLevel Image)"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(46, 333)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(109, 12)
        Me.Label4.TabIndex = 7
        Me.Label4.Text = "最小灰階(亮度)為："
        '
        'T1
        '
        Me.T1.Location = New System.Drawing.Point(48, 348)
        Me.T1.Name = "T1"
        Me.T1.Size = New System.Drawing.Size(122, 22)
        Me.T1.TabIndex = 8
        '
        'T2
        '
        Me.T2.Location = New System.Drawing.Point(217, 348)
        Me.T2.Name = "T2"
        Me.T2.Size = New System.Drawing.Size(122, 22)
        Me.T2.TabIndex = 10
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(215, 333)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(109, 12)
        Me.Label5.TabIndex = 9
        Me.Label5.Text = "最大灰階(亮度)為："
        '
        'T3
        '
        Me.T3.Location = New System.Drawing.Point(383, 348)
        Me.T3.Name = "T3"
        Me.T3.Size = New System.Drawing.Size(122, 22)
        Me.T3.TabIndex = 12
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(381, 333)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(145, 12)
        Me.Label6.TabIndex = 11
        Me.Label6.Text = "出現最多之灰階(亮度)為："
        '
        'T4
        '
        Me.T4.Location = New System.Drawing.Point(568, 348)
        Me.T4.Name = "T4"
        Me.T4.Size = New System.Drawing.Size(122, 22)
        Me.T4.TabIndex = 14
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(566, 333)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(145, 12)
        Me.Label7.TabIndex = 13
        Me.Label7.Text = "最多灰階(亮度)之機率為："
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(786, 395)
        Me.Controls.Add(Me.T4)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.T3)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.T2)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.T1)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.P3)
        Me.Controls.Add(Me.P2)
        Me.Controls.Add(Me.P1)
        Me.Controls.Add(Me.MenuStrip1)
        Me.MainMenuStrip = Me.MenuStrip1
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        CType(Me.P1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.P2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.P3, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents MenuStrip1 As System.Windows.Forms.MenuStrip
    Friend WithEvents 檔案FileToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents 開起彩色影像檔OpenColorImageToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents 結束ExitToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents 功能要求ToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents 彩色影像轉灰階影像ToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents 畫出灰階影像直方圖ToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents 求最小灰階和最大灰階ToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents 求出現最多之灰階和此機率ToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents P1 As System.Windows.Forms.PictureBox
    Friend WithEvents P2 As System.Windows.Forms.PictureBox
    Friend WithEvents P3 As System.Windows.Forms.PictureBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents T1 As System.Windows.Forms.TextBox
    Friend WithEvents T2 As System.Windows.Forms.TextBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents T3 As System.Windows.Forms.TextBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents T4 As System.Windows.Forms.TextBox
    Friend WithEvents Label7 As System.Windows.Forms.Label

End Class
