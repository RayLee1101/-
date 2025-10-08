Public Class Form1
    Dim bmp As Bitmap
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim OFD As OpenFileDialog = New OpenFileDialog
        OFD.ShowDialog()
        bmp = New Bitmap(OFD.FileName)
        PictureBox1.Image = bmp
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Dim Ma, Mb, Oa, Ob, Qm1, Qm2
        For i = 0 To bmp.Width - 1
            For j = 0 To bmp.Height - 1
                Dim Ap, Bp As Integer
                Dim r As Integer = bmp.GetPixel(i, j).R
                Dim g As Integer = bmp.GetPixel(i, j).G
                Dim b As Integer = bmp.GetPixel(i, j).B
                Ap = r - g
                Bp = (r + g) * 0.5 - b
                Ma += Ap
                Mb += Bp
            Next
        Next
        Ma /= (bmp.Width * bmp.Height)
        Mb /= (bmp.Width * bmp.Height)
        For i = 0 To bmp.Width - 1
            For j = 0 To bmp.Height - 1
                Dim r As Integer = bmp.GetPixel(i, j).R
                Dim g As Integer = bmp.GetPixel(i, j).G
                Dim b As Integer = bmp.GetPixel(i, j).B
                Dim Ap, Bp
                Ap = r - g
                Bp = (r + g) * 0.5 - b
                Oa += ((Ap ^ 2) - (Ma ^ 2))
                Ob += ((Bp ^ 2) - (Mb ^ 2))
            Next
        Next
        Oa /= (bmp.Width * bmp.Height)
        Ob /= (bmp.Width * bmp.Height)
        Qm1 = (Math.Sqrt(Oa + Ob) + 0.3 * Math.Sqrt(Ma ^ 2 + Mb ^ 2)) / 85.59
        Qm2 = 0.02 * Math.Log10(Oa / Math.Pow(Math.Abs(Ma), 0.2)) * Math.Log10(Ob / Math.Pow(Math.Abs(Mb), 0.2))
        TextBox1.Text = Qm1
        TextBox2.Text = Qm2
    End Sub
End Class
