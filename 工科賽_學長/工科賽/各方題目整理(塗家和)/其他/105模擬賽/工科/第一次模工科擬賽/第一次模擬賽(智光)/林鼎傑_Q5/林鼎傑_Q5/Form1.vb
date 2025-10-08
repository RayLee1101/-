Public Class Form1

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        OpenFileDialog1.ShowDialog()
    End Sub

    Private Sub OpenFileDialog1_FileOk(ByVal sender As System.Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles OpenFileDialog1.FileOk
        PictureBox1.ImageLocation = OpenFileDialog1.FileName
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Dim bmp As New Bitmap(PictureBox1.Image)
        For x = 0 To bmp.Width - 1
            For y = 0 To bmp.Height - 1
                bmp.SetPixel(x, y, Gray(bmp.GetPixel(x, y)))
            Next
        Next
        PictureBox2.Image = bmp
    End Sub
    Function Gray(ByVal a As Color)
        Dim n = 0.3 * a.R + 0.59 * a.G + 0.11 * a.B
        Return Color.FromArgb(n, n, n)
    End Function

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        Dim r As New Bitmap(PictureBox1.Image)
        Dim g As New Bitmap(PictureBox1.Image)
        Dim b As New Bitmap(PictureBox1.Image)
        For x = 0 To r.Width - 1
            For y = 0 To r.Height - 1
                Dim c = r.GetPixel(x, y)
                r.SetPixel(x, y, gC(c.R, 0, 0))
                g.SetPixel(x, y, gC(0, c.G, 0))
                b.SetPixel(x, y, gC(0, 0, c.B))
            Next
        Next
        PictureBox3.Image = r
        PictureBox4.Image = g
        PictureBox5.Image = b
    End Sub
    Function gC(ByVal r, ByVal g, ByVal b)
        Return Color.FromArgb(r, g, b)
    End Function
End Class
