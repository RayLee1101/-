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
        Me.檔案FToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.新網頁ToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.開啟網頁ToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.存檔ToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.開啟記錄RToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.TabControl1 = New System.Windows.Forms.TabControl()
        Me.TP1 = New System.Windows.Forms.TabPage()
        Me.R1 = New System.Windows.Forms.RichTextBox()
        Me.TP2 = New System.Windows.Forms.TabPage()
        Me.WB1 = New System.Windows.Forms.WebBrowser()
        Me.MenuStrip1.SuspendLayout()
        Me.TabControl1.SuspendLayout()
        Me.TP1.SuspendLayout()
        Me.TP2.SuspendLayout()
        Me.SuspendLayout()
        '
        'MenuStrip1
        '
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.檔案FToolStripMenuItem, Me.開啟記錄RToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Size = New System.Drawing.Size(595, 24)
        Me.MenuStrip1.TabIndex = 0
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        '檔案FToolStripMenuItem
        '
        Me.檔案FToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.新網頁ToolStripMenuItem, Me.開啟網頁ToolStripMenuItem, Me.存檔ToolStripMenuItem})
        Me.檔案FToolStripMenuItem.Name = "檔案FToolStripMenuItem"
        Me.檔案FToolStripMenuItem.Size = New System.Drawing.Size(50, 20)
        Me.檔案FToolStripMenuItem.Text = "檔案F"
        '
        '新網頁ToolStripMenuItem
        '
        Me.新網頁ToolStripMenuItem.Name = "新網頁ToolStripMenuItem"
        Me.新網頁ToolStripMenuItem.Size = New System.Drawing.Size(124, 22)
        Me.新網頁ToolStripMenuItem.Text = "新網頁"
        '
        '開啟網頁ToolStripMenuItem
        '
        Me.開啟網頁ToolStripMenuItem.Name = "開啟網頁ToolStripMenuItem"
        Me.開啟網頁ToolStripMenuItem.Size = New System.Drawing.Size(124, 22)
        Me.開啟網頁ToolStripMenuItem.Text = "開啟網頁"
        '
        '存檔ToolStripMenuItem
        '
        Me.存檔ToolStripMenuItem.Name = "存檔ToolStripMenuItem"
        Me.存檔ToolStripMenuItem.Size = New System.Drawing.Size(124, 22)
        Me.存檔ToolStripMenuItem.Text = "存檔"
        '
        '開啟記錄RToolStripMenuItem
        '
        Me.開啟記錄RToolStripMenuItem.Name = "開啟記錄RToolStripMenuItem"
        Me.開啟記錄RToolStripMenuItem.Size = New System.Drawing.Size(76, 20)
        Me.開啟記錄RToolStripMenuItem.Text = "開啟記錄R"
        '
        'TabControl1
        '
        Me.TabControl1.Controls.Add(Me.TP1)
        Me.TabControl1.Controls.Add(Me.TP2)
        Me.TabControl1.Location = New System.Drawing.Point(0, 27)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.Size = New System.Drawing.Size(595, 477)
        Me.TabControl1.TabIndex = 1
        '
        'TP1
        '
        Me.TP1.Controls.Add(Me.R1)
        Me.TP1.Location = New System.Drawing.Point(4, 22)
        Me.TP1.Name = "TP1"
        Me.TP1.Padding = New System.Windows.Forms.Padding(3)
        Me.TP1.Size = New System.Drawing.Size(587, 451)
        Me.TP1.TabIndex = 0
        Me.TP1.Text = "HTML編輯"
        Me.TP1.UseVisualStyleBackColor = True
        '
        'R1
        '
        Me.R1.Location = New System.Drawing.Point(3, 3)
        Me.R1.Name = "R1"
        Me.R1.Size = New System.Drawing.Size(581, 445)
        Me.R1.TabIndex = 0
        Me.R1.Text = ""
        '
        'TP2
        '
        Me.TP2.Controls.Add(Me.WB1)
        Me.TP2.Location = New System.Drawing.Point(4, 22)
        Me.TP2.Name = "TP2"
        Me.TP2.Padding = New System.Windows.Forms.Padding(3)
        Me.TP2.Size = New System.Drawing.Size(587, 451)
        Me.TP2.TabIndex = 1
        Me.TP2.Text = "網頁預覽"
        Me.TP2.UseVisualStyleBackColor = True
        '
        'WB1
        '
        Me.WB1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.WB1.Location = New System.Drawing.Point(3, 3)
        Me.WB1.MinimumSize = New System.Drawing.Size(20, 20)
        Me.WB1.Name = "WB1"
        Me.WB1.Size = New System.Drawing.Size(581, 445)
        Me.WB1.TabIndex = 0
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(595, 506)
        Me.Controls.Add(Me.TabControl1)
        Me.Controls.Add(Me.MenuStrip1)
        Me.MainMenuStrip = Me.MenuStrip1
        Me.Name = "Form1"
        Me.Text = "網頁編輯"
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.TabControl1.ResumeLayout(False)
        Me.TP1.ResumeLayout(False)
        Me.TP2.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents MenuStrip1 As System.Windows.Forms.MenuStrip
    Friend WithEvents 檔案FToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents 新網頁ToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents 開啟網頁ToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents 存檔ToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents 開啟記錄RToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents TabControl1 As System.Windows.Forms.TabControl
    Friend WithEvents TP1 As System.Windows.Forms.TabPage
    Friend WithEvents TP2 As System.Windows.Forms.TabPage
    Friend WithEvents R1 As System.Windows.Forms.RichTextBox
    Friend WithEvents WB1 As System.Windows.Forms.WebBrowser

End Class
