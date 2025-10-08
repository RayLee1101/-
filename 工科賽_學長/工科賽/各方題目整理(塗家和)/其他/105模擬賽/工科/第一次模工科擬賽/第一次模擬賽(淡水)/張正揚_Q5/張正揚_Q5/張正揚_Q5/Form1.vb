Public Class Form1

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        If OpenFileDialog1.ShowDialog = vbOK Then
            PictureBox1.Image = Image.FromFile(OpenFileDialog1.FileName)
        End If
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Dim f
        Dim a As Bitmap = PictureBox1.Image
        For i = 0 To a.Height - 1
            For j = 0 To a.Width - 1

                f = a.GetPixel(j, i).R * 0.3 + a.GetPixel(j, i).G * 0.59 + a.GetPixel(j, i).B * 0.11
                a.SetPixel(j, i, Color.FromArgb(255, f, f, f))
            Next
        Next
        PictureBox2.Image = a
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        Dim f
        Dim a As Bitmap = Image.FromFile(OpenFileDialog1.FileName)
    


       
        For i = 0 To a.Height - 1
            For j = 0 To a.Width - 1

                f = a.GetPixel(j, i).R
                a.SetPixel(j, i, Color.FromArgb(255, f, 0, 0))
            Next
        Next
        PictureBox3.Image = a

        a = Image.FromFile(OpenFileDialog1.FileName)
        For i = 0 To a.Height - 1
            For j = 0 To a.Width - 1

                f = a.GetPixel(j, i).G
                a.SetPixel(j, i, Color.FromArgb(255, 0, f, 0))
            Next
        Next

        PictureBox4.Image = a

        a = Image.FromFile(OpenFileDialog1.FileName)
        For i = 0 To a.Height - 1
            For j = 0 To a.Width - 1

                f = a.GetPixel(j, i).B
                a.SetPixel(j, i, Color.FromArgb(255, 0, 0, f))
            Next
        Next

        PictureBox5.Image = a
    End Sub
End Class
