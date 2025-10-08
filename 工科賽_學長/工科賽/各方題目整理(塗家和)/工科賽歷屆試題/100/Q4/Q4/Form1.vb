Public Class Form1
    Dim bmp, bmp2 As Bitmap
    Dim data(256), min, max
    Private Sub 開起彩色影像檔OpenColorImageToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 開起彩色影像檔OpenColorImageToolStripMenuItem.Click
        bmp = New Bitmap("Human1.JPG")
        P1.Image = bmp
    End Sub

    Private Sub 結束ExitToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 結束ExitToolStripMenuItem.Click
        Close()
    End Sub

    Private Sub 彩色影像轉灰階影像ToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 彩色影像轉灰階影像ToolStripMenuItem.Click
        bmp2 = bmp
        min = 258
        max = 0
        For i = 0 To bmp.Width - 1
            For j = 0 To bmp.Height - 1
                Dim t = bmp.GetPixel(i, j)
                Dim gray = (0.299 * t.R) + (0.587 * t.G) + (0.114 * t.B)
                bmp2.SetPixel(i, j, Color.FromArgb(gray, gray, gray))
                data(gray) += 1
                If gray > max Then
                    max = Fix(gray)
                End If
                If gray < min Then
                    min = Fix(gray)
                End If
            Next
        Next
        P2.Image = bmp2
    End Sub

    Private Sub 求最小灰階和最大灰階ToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 求最小灰階和最大灰階ToolStripMenuItem.Click
        T1.Text = min : T2.Text = max
    End Sub

    Private Sub 求出現最多之灰階和此機率ToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 求出現最多之灰階和此機率ToolStripMenuItem.Click
        Dim a, b
        b = 0
        For i = 0 To 256
            If data(i) > b Then
                b = data(i)
                a = i
            End If
        Next
        T3.Text = a
        T4.Text = b / (bmp.Width * bmp.Height)
    End Sub

    Private Sub 畫出灰階影像直方圖ToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles 畫出灰階影像直方圖ToolStripMenuItem.Click
        Dim g As Graphics = P3.CreateGraphics
        Dim pdf(255) As Point
        For i = 0 To 255
            pdf(i).Y = 255 * (1 - ((data(i) / (bmp.Width * bmp.Height) * 20)))
            pdf(i).X = i
        Next
        g.DrawLines(pens.Black,pdf)
    End Sub
End Class
