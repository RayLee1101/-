Public Class Form1
    Dim bmp, bmp2, bmp3, bmp4, bmp5, bmp6, bmp7 As Bitmap
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim OFD As OpenFileDialog = New OpenFileDialog
        If OFD.ShowDialog = DialogResult.OK Then
            Try
                bmp = New Bitmap(OFD.FileName)
                Call creat()
                Dim g As Graphics = P1.CreateGraphics
                g.DrawImage(bmp, 0, 0, P1.Width, P1.Height)
            Catch ex As Exception
                MsgBox("開啟的檔案不是影像！", , "善良的提醒")
            End Try
        End If
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Dim gs As Graphics = P2.CreateGraphics
        gs.DrawImage(bmp2, 0, 0, P2.Width, P2.Height)
    End Sub
    Private Sub creat()
        bmp2 = New Bitmap(bmp)
        For i = 0 To bmp2.Width - 1
            For j = 0 To bmp.Height - 1
                Dim R As Double = bmp2.GetPixel(i, j).R
                Dim G As Double = bmp2.GetPixel(i, j).G
                Dim B As Double = bmp2.GetPixel(i, j).B
                Dim Gray As Double = 0.2125 * R + 0.7154 * G + 0.0721 * B
                bmp2.SetPixel(i, j, Color.FromArgb(Gray, Gray, Gray))
            Next
        Next

        bmp3 = New Bitmap(bmp2)
        For i = 1 To bmp3.Width - 2
            For j = 1 To bmp3.Height - 2
                Dim k As Double = 0
                k += bmp2.GetPixel(i - 1, j - 1).R
                k += bmp2.GetPixel(i, j - 1).R
                k += bmp2.GetPixel(i + 1, j - 1).R
                k -= bmp2.GetPixel(i - 1, j + 1).R
                k -= bmp2.GetPixel(i, j + 1).R
                k -= bmp2.GetPixel(i + 1, j + 1).R
                k /= 6 : k = Math.Abs(k)
                bmp3.SetPixel(i, j, Color.FromArgb(k, k, k))
            Next
        Next


        bmp4 = New Bitmap(bmp2)
        For i = 1 To bmp4.Width - 2
            For j = 1 To bmp4.Height - 2
                Dim k As Double = 0
                k += bmp2.GetPixel(i - 1, j - 1).R
                k += bmp2.GetPixel(i - 1, j).R
                k += bmp2.GetPixel(i - 1, j + 1).R
                k -= bmp2.GetPixel(i + 1, j - 1).R
                k -= bmp2.GetPixel(i + 1, j).R
                k -= bmp2.GetPixel(i + 1, j + 1).R
                k /= 6 : k = Math.Abs(k)
                bmp4.SetPixel(i, j, Color.FromArgb(k, k, k))
            Next
        Next


        bmp7 = New Bitmap(bmp2)
        bmp6 = New Bitmap(bmp2)
        bmp5 = New Bitmap(bmp2)
        For i = 1 To bmp7.Width - 2
            For j = 1 To bmp.Height - 2
                Dim k As Double = bmp3.GetPixel(i, j).R
                Dim p As Double = bmp4.GetPixel(i, j).R
                bmp7.SetPixel(i, j, Color.FromArgb((k * p) Mod 255, (k * p) Mod 255, (k * p) Mod 255))
                bmp5.SetPixel(i, j, Color.FromArgb((k ^ 2) Mod 255, (k ^ 2) Mod 255, (k ^ 2) Mod 255))
                bmp6.SetPixel(i, j, Color.FromArgb((p ^ 2) Mod 255, (p ^ 2) Mod 255, (p ^ 2) Mod 255))
            Next
        Next
    End Sub
    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        Dim g As Graphics = P2.CreateGraphics
        g.DrawImage(bmp3, 0, 0, P2.Width, P2.Height)
    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        Dim g As Graphics = P2.CreateGraphics
        g.DrawImage(bmp4, 0, 0, P2.Width, P2.Height)
    End Sub

    Private Sub Button5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button5.Click
        Dim g As Graphics = P2.CreateGraphics
        g.DrawImage(bmp5, 0, 0, P2.Width, P2.Height)
    End Sub

    Private Sub Button6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button6.Click
        Dim g As Graphics = P2.CreateGraphics
        g.DrawImage(bmp6, 0, 0, P2.Width, P2.Height)
    End Sub

    Private Sub Button7_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button7.Click
        Dim g As Graphics = P2.CreateGraphics
        g.DrawImage(bmp7, 0, 0, P2.Width, P2.Height)
    End Sub
End Class
