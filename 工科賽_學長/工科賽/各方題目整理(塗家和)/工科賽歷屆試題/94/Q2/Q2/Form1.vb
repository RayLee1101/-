Public Class Form1
    Dim bmp1, bmp2 As Bitmap
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        bmp1 = New Bitmap("家(1).bmp")
        Dim g As Graphics = PictureBox1.CreateGraphics
        g.DrawImage(bmp1, 0, 0, PictureBox1.Width, PictureBox1.Height)
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        bmp2 = New Bitmap("家(2).bmp")
        Dim g As Graphics = PictureBox2.CreateGraphics
        g.DrawImage(bmp2, 0, 0, PictureBox2.Width, PictureBox2.Height)
    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        For i = 0 To bmp1.Width - 1
            For j = 0 To bmp1.Height - 1
                Dim r As Integer = bmp1.GetPixel(i, j).R
                Dim g As Integer = bmp1.GetPixel(i, j).G
                Dim b As Integer = bmp1.GetPixel(i, j).B
                Dim gray
                If r + g + b <> 0 Then
                    gray = (r + g + b) / 3
                Else
                    gray = 0
                End If
                bmp1.SetPixel(i, j, Color.FromArgb(gray, gray, gray))
            Next
        Next
        Dim k As Graphics = PictureBox4.CreateGraphics
        k.DrawImage(bmp1, 0, 0, PictureBox4.Width, PictureBox4.Height)
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        For i = 0 To bmp2.Width - 1
            For j = 0 To bmp2.Height - 1
                Dim r As Integer = bmp2.GetPixel(i, j).R
                Dim g As Integer = bmp2.GetPixel(i, j).G
                Dim b As Integer = bmp2.GetPixel(i, j).B
                Dim gray
                If r + g + b <> 0 Then
                    gray = (r + g + b) / 3
                Else
                    gray = 0
                End If
                bmp2.SetPixel(i, j, Color.FromArgb(gray, gray, gray))
            Next
        Next
        Dim k As Graphics = PictureBox3.CreateGraphics
        k.DrawImage(bmp2, 0, 0, PictureBox3.Width, PictureBox3.Height)
    End Sub

    Private Sub Button5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button5.Click
        For i = 0 To bmp2.Width - 1
            For j = 0 To bmp2.Height - 1
                Dim b1 = bmp1.GetPixel(i, j)
                Dim b2 = bmp2.GetPixel(i, j)
                If Math.Abs(Val(b1.R) - Val(b2.R)) < 10 Then
                    bmp2.SetPixel(i, j, Color.FromArgb(255, 255, 255))
                Else

                End If
            Next
        Next
        Dim k As Graphics = PictureBox5.CreateGraphics
        k.DrawImage(bmp2, 0, 0, PictureBox5.Width, PictureBox5.Height)
    End Sub
End Class
