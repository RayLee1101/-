Public Class Form1
    Dim bmp As Bitmap
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim OFD As OpenFileDialog = New OpenFileDialog
        OFD.ShowDialog()
        bmp = New Bitmap(OFD.FileName)
        PictureBox1.Image = bmp
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Dim bmp2 As Bitmap = New Bitmap(PictureBox1.Image)
        For i = 0 To bmp.Width - 1
            For j = 0 To bmp.Height - 1
                Dim R As Integer = bmp.GetPixel(i, j).R
                Dim G As Integer = bmp.GetPixel(i, j).G
                Dim B As Integer = bmp.GetPixel(i, j).B
                Dim gray = 0.3 * R + 0.59 * G + 0.11 * B
                bmp2.SetPixel(i, j, Color.FromArgb(gray, gray, gray))
            Next
        Next
        PictureBox2.Image = bmp2
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        Dim bmp3, bmp4, bmp5 As Bitmap
        bmp3 = New Bitmap(PictureBox1.Image)
        bmp4 = New Bitmap(PictureBox1.Image)
        bmp5 = New Bitmap(PictureBox1.Image)
        For i = 0 To bmp.Width - 1
            For j = 0 To bmp.Height - 1
                Dim R As Integer = bmp.GetPixel(i, j).R
                Dim G As Integer = bmp.GetPixel(i, j).G
                Dim B As Integer = bmp.GetPixel(i, j).B
                bmp3.SetPixel(i, j, Color.FromArgb(R, 0, 0))
                bmp4.SetPixel(i, j, Color.FromArgb(0, G, 0))
                bmp5.SetPixel(i, j, Color.FromArgb(0, 0, B))
            Next
        Next
        PictureBox3.Image = bmp3
        PictureBox4.Image = bmp4
        PictureBox5.Image = bmp5
    End Sub

End Class
