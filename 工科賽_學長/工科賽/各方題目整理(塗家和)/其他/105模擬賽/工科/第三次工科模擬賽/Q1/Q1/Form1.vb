Public Class Form1
    Dim bmp As Bitmap
    Dim pen As Pen = New Pen(Brushes.Black)
    Dim stack = 1
    Dim gs As Graphics
    Dim opa = 0
    Dim p As Point
    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub

    Private Sub 載入圖檔LToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 載入圖檔LToolStripMenuItem.Click
        If OpenFileDialog1.ShowDialog = DialogResult.OK Then
            Try
                bmp = New Bitmap(OpenFileDialog1.FileName)
                Dim nbmp = New Bitmap(PB1.Width, PB1.Height)
                Dim g As Graphics = System.Drawing.Graphics.FromImage(nbmp)
                g.DrawImage(bmp, 0, 0, nbmp.Width, nbmp.Height)
                bmp = New Bitmap(nbmp)
                PB1.Image = bmp
                gs = System.Drawing.Graphics.FromImage(bmp)
            Catch ex As Exception
                MsgBox("請選擇圖片！")
            End Try
        End If
    End Sub

    Private Sub 建立新畫布NToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 建立新畫布NToolStripMenuItem.Click
        bmp = New Bitmap(PB1.Width, PB1.Height)
        Dim g As Graphics = System.Drawing.Graphics.FromImage(bmp)
        g.FillRectangle(Brushes.White, 0, 0, bmp.Width, bmp.Height)
        PB1.Image = bmp
        gs = System.Drawing.Graphics.FromImage(bmp)
    End Sub

    Private Sub 顏色ToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 顏色ToolStripMenuItem.Click
        ColorDialog1.ShowDialog()
        pen.Color = ColorDialog1.Color
    End Sub

    Private Sub 直線ToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 直線ToolStripMenuItem.Click
        stack = 1
    End Sub

    Private Sub 矩形ToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 矩形ToolStripMenuItem.Click
        stack = 2
    End Sub

    Private Sub 橢圓ToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 橢圓ToolStripMenuItem.Click
        stack = 3
    End Sub

    Private Sub ToolStripMenuItem2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripMenuItem2.Click
        pen.Width = 2
    End Sub

    Private Sub ToolStripMenuItem3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripMenuItem3.Click
        pen.Width = 4
    End Sub

    Private Sub PB1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PB1.Click

    End Sub

    Private Sub PB1_MouseDown(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles PB1.MouseDown
        If Not (PB1.Image Is Nothing) Then
            opa = 1
            p = New Point(e.X, e.Y)
        Else
            MsgBox("請先開啟檔案")
        End If
    End Sub

    Private Sub PB1_MouseUp(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles PB1.MouseUp
        If opa = 1 Then
            opa = 0
            Dim np As Point = New Point(e.X, e.Y)
            Select Case stack
                Case 1
                    gs.DrawLine(pen, p, np)
                    PB1.Refresh()
                Case 2
                    gs.DrawRectangle(pen, Math.Min(p.X, np.X), Math.Min(p.Y, np.Y), Math.Abs(np.X - p.X), Math.Abs(np.Y - p.Y))
                    PB1.Refresh()
                Case 3
                    gs.DrawEllipse(pen, Math.Min(p.X, np.X), Math.Min(p.Y, np.Y), Math.Abs(np.X - p.X), Math.Abs(np.Y - p.Y))
                    PB1.Refresh()
            End Select
        End If
    End Sub

    Private Sub 儲存圖片SToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 儲存圖片SToolStripMenuItem.Click
        If SaveFileDialog1.ShowDialog = DialogResult.OK Then
            Try
                bmp.Save(SaveFileDialog1.FileName)
            Catch ex As Exception
                MsgBox("儲存失敗，請先開啟檔案")
            End Try
        Else
            MsgBox("儲存失敗，請確認檔案名稱及路徑")
        End If
    End Sub
End Class
