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
        Me.新增視窗WToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.開啟OToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.儲存SToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.結束XToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.編輯EToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.搜尋SToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.剪下TToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.複製CToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.貼上PToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.OpenFileDialog1 = New System.Windows.Forms.OpenFileDialog()
        Me.SaveFileDialog1 = New System.Windows.Forms.SaveFileDialog()
        Me.MenuStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'MenuStrip1
        '
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.檔案FToolStripMenuItem, Me.編輯EToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Size = New System.Drawing.Size(399, 24)
        Me.MenuStrip1.TabIndex = 1
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        '檔案FToolStripMenuItem
        '
        Me.檔案FToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.新增視窗WToolStripMenuItem, Me.開啟OToolStripMenuItem, Me.儲存SToolStripMenuItem, Me.結束XToolStripMenuItem})
        Me.檔案FToolStripMenuItem.Name = "檔案FToolStripMenuItem"
        Me.檔案FToolStripMenuItem.Size = New System.Drawing.Size(58, 20)
        Me.檔案FToolStripMenuItem.Text = "檔案(&F)"
        '
        '新增視窗WToolStripMenuItem
        '
        Me.新增視窗WToolStripMenuItem.Name = "新增視窗WToolStripMenuItem"
        Me.新增視窗WToolStripMenuItem.Size = New System.Drawing.Size(152, 22)
        Me.新增視窗WToolStripMenuItem.Text = "新增視窗(&W)"
        '
        '開啟OToolStripMenuItem
        '
        Me.開啟OToolStripMenuItem.Name = "開啟OToolStripMenuItem"
        Me.開啟OToolStripMenuItem.Size = New System.Drawing.Size(152, 22)
        Me.開啟OToolStripMenuItem.Text = "開啟(&O)"
        '
        '儲存SToolStripMenuItem
        '
        Me.儲存SToolStripMenuItem.Name = "儲存SToolStripMenuItem"
        Me.儲存SToolStripMenuItem.Size = New System.Drawing.Size(152, 22)
        Me.儲存SToolStripMenuItem.Text = "儲存(&S)"
        '
        '結束XToolStripMenuItem
        '
        Me.結束XToolStripMenuItem.Name = "結束XToolStripMenuItem"
        Me.結束XToolStripMenuItem.Size = New System.Drawing.Size(152, 22)
        Me.結束XToolStripMenuItem.Text = "結束(&X)"
        '
        '編輯EToolStripMenuItem
        '
        Me.編輯EToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.搜尋SToolStripMenuItem, Me.剪下TToolStripMenuItem, Me.複製CToolStripMenuItem, Me.貼上PToolStripMenuItem})
        Me.編輯EToolStripMenuItem.Name = "編輯EToolStripMenuItem"
        Me.編輯EToolStripMenuItem.Size = New System.Drawing.Size(59, 20)
        Me.編輯EToolStripMenuItem.Text = "編輯(&E)"
        '
        '搜尋SToolStripMenuItem
        '
        Me.搜尋SToolStripMenuItem.Name = "搜尋SToolStripMenuItem"
        Me.搜尋SToolStripMenuItem.Size = New System.Drawing.Size(152, 22)
        Me.搜尋SToolStripMenuItem.Text = "搜尋(&S)"
        '
        '剪下TToolStripMenuItem
        '
        Me.剪下TToolStripMenuItem.Name = "剪下TToolStripMenuItem"
        Me.剪下TToolStripMenuItem.Size = New System.Drawing.Size(152, 22)
        Me.剪下TToolStripMenuItem.Text = "剪下(&T)"
        '
        '複製CToolStripMenuItem
        '
        Me.複製CToolStripMenuItem.Name = "複製CToolStripMenuItem"
        Me.複製CToolStripMenuItem.Size = New System.Drawing.Size(152, 22)
        Me.複製CToolStripMenuItem.Text = "複製(&C)"
        '
        '貼上PToolStripMenuItem
        '
        Me.貼上PToolStripMenuItem.Name = "貼上PToolStripMenuItem"
        Me.貼上PToolStripMenuItem.Size = New System.Drawing.Size(152, 22)
        Me.貼上PToolStripMenuItem.Text = "貼上(&P)"
        '
        'SaveFileDialog1
        '
        Me.SaveFileDialog1.Filter = """文字檔(txt)|*.txt|所有檔案|*.*"""
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(399, 376)
        Me.Controls.Add(Me.MenuStrip1)
        Me.IsMdiContainer = True
        Me.MainMenuStrip = Me.MenuStrip1
        Me.Name = "Form1"
        Me.Text = "多文件記事本"
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents MenuStrip1 As System.Windows.Forms.MenuStrip
    Friend WithEvents 檔案FToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents 新增視窗WToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents 開啟OToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents 儲存SToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents 結束XToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents 編輯EToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents 搜尋SToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents 剪下TToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents 複製CToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents 貼上PToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents OpenFileDialog1 As System.Windows.Forms.OpenFileDialog
    Friend WithEvents SaveFileDialog1 As System.Windows.Forms.SaveFileDialog

End Class
