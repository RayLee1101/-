Public Class Form1
    Dim bmp1, bmp2, bmp3 As Bitmap
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim OFD As OpenFileDialog = New OpenFileDialog
        OFD.ShowDialog()
        bmp1 = New Bitmap(OFD.FileName)
        PictureBox1.Image = bmp1
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        bmp2 = New Bitmap(PictureBox1.Image)
        bmp3 = New Bitmap(PictureBox1.Image)
        For i = 0 To bmp2.Width - 1
            For j = 0 To bmp2.Height - 1
                Dim r As Integer = bmp2.GetPixel(i, j).R
                Dim g As Integer = bmp2.GetPixel(i, j).G
                Dim b As Integer = bmp2.GetPixel(i, j).B
                Dim gary = (r + g + b) / 3
                If gary = 0 Then
                    If check(bmp2, i, j) Then
                        bmp3.SetPixel(i, j, Color.FromArgb(255, 255, 255))
                    End If
                End If
            Next
        Next
        PictureBox1.Image = bmp3
    End Sub
    Function check(ByVal bmp As Bitmap, ByVal a As Integer, ByVal b As Integer)
        Dim ks As Boolean
        For i = -1 To 1
            For j = -1 To 1
                Dim r1 As Integer = bmp.GetPixel(a + i, b + j).R
                Dim g1 As Integer = bmp.GetPixel(a + i, b + j).G
                Dim b1 As Integer = bmp.GetPixel(a + i, b + j).B
                Dim gary = (r1 + g1 + b1) / 3
                If gary = 255 Then
                    ks = True
                    Exit For
                End If
            Next
        Next
        Return ks
    End Function
End Class
