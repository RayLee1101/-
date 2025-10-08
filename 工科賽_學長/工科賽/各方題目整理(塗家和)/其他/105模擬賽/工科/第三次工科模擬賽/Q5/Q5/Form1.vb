Public Class Form1

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim n = Val(TextBox1.Text)
        Call creat(n)
    End Sub
    Private Sub creat(ByVal n As Integer)
        Dim bmp As Bitmap = New Bitmap(PictureBox1.Width, PictureBox1.Height)
        Dim g As Graphics = System.Drawing.Graphics.FromImage(bmp)
        g.Clear(Color.White)
        For i = 1 To n
            Dim p As Point = New Point
            Dim w, h As Integer
            p.X = Fix(Rnd() * 250)
            p.Y = Fix(Rnd() * 250)
            w = Fix(Rnd() * 250)
            h = Fix(Rnd() * 250)
            Dim c As Color = Color.FromArgb(CInt(Rnd() * 255), CInt(Rnd() * 255), CInt(Rnd() * 255))
            Dim nc As Color = Color.FromArgb(CInt(Rnd() * 255), CInt(Rnd() * 255), CInt(Rnd() * 255))
            Dim ps = Fix(Rnd() * 100000)
            For s1 = p.X To p.X + w
                For s2 = p.Y To p.Y + h
                    If bmp.GetPixel(s1, s2).ToArgb = Color.White.ToArgb Then
                        bmp.SetPixel(s1, s2, c)
                    Else
                        Dim Rs As Double = bmp.GetPixel(s1, s2).R
                        Dim Gs As Double = bmp.GetPixel(s1, s2).G
                        Dim Bs As Double = bmp.GetPixel(s1, s2).B
                        Rs = (Rs + ps) Mod 255
                        Gs = (Gs + ps) Mod 255
                        Bs = (Bs + ps) Mod 255
                        If Rs - bmp.GetPixel(s1, s2).R < 30 Then
                            Rs = (Rs + 30) Mod 255
                            Gs = (Gs + 30) Mod 255
                            Bs = (Bs + 30) Mod 255
                        End If
                        bmp.SetPixel(s1, s2, Color.FromArgb(Rs, Gs, Bs))
                    End If
                Next
            Next
        Next
        PictureBox1.Image = bmp
    End Sub
End Class
