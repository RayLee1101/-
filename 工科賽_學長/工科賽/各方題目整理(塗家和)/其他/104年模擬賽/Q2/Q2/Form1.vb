Public Class Form1
    Dim x0
    Dim bmp1, bmp2, bmp3 As Bitmap
    Dim OFD As OpenFileDialog = New OpenFileDialog
    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        OFD.ShowDialog()
        TextBox1.Text = OFD.FileName
        bmp1 = New Bitmap(OFD.FileName)
        PictureBox1.Image = bmp1
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        x0 = Val(TextBox2.Text)
        Dim oldR, oldG, oldB As Double
        Dim min = 1000000 : Dim max = 0
        Dim meta(bmp1.Width - 1, bmp1.Height - 1, 3)
        For i = 0 To bmp1.Width - 1
            For j = 0 To bmp1.Height - 1
                If i = 0 And j = 0 Then
                    meta(i, j, 1) = x0
                    meta(i, j, 2) = x0
                    meta(i, j, 3) = x0
                    oldR = x0
                    oldG = x0
                    oldB = x0
                Else
                    oldR = 3.95 * oldR * (1 - oldR)
                    oldG = 3.97 * oldG * (1 - oldG)
                    oldB = 4 * oldB * (1 - oldB)
                    meta(i, j, 1) = oldR
                    meta(i, j, 2) = oldG
                    meta(i, j, 3) = oldB
                End If
            Next
        Next
        bmp2 = New Bitmap(bmp1)
        For i = 0 To bmp1.Width - 1
            For j = 0 To bmp1.Height - 1
                Dim R As Double = bmp2.GetPixel(i, j).R
                Dim G As Double = bmp2.GetPixel(i, j).G
                Dim B As Double = bmp2.GetPixel(i, j).B
                R = R Xor Fix(meta(i, j, 1) * 255)
                G = G Xor Fix(meta(i, j, 2) * 255)
                B = B Xor Fix(meta(i, j, 3) * 255)
                bmp2.SetPixel(i, j, Color.FromArgb(R, G, B))
            Next
        Next
        PictureBox2.Image = bmp2
        Dim k = OFD.FileName
        Dim op
        For i = 0 To Len(k) - 1
            If k(i) = "\" Then
                op = i + 1
            End If
        Next
        k = Mid(k, op + 1, Len(k) - op - 1)
        bmp2.Save("~" & k & ".bmp")
    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        OFD.ShowDialog()
        TextBox4.Text = OFD.FileName
        bmp1 = New Bitmap(OFD.FileName)
        PictureBox1.Image = bmp1
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        x0 = Val(TextBox3.Text)
        Dim oldR, oldG, oldB As Double
        Dim min = 1000000 : Dim max = 0
        Dim meta(bmp1.Width - 1, bmp1.Height - 1, 3)
        For i = 0 To bmp1.Width - 1
            For j = 0 To bmp1.Height - 1
                If i = 0 And j = 0 Then
                    meta(i, j, 1) = x0
                    meta(i, j, 2) = x0
                    meta(i, j, 3) = x0
                    oldR = x0
                    oldG = x0
                    oldB = x0
                Else
                    oldR = 3.95 * oldR * (1 - oldR)
                    oldG = 3.97 * oldG * (1 - oldG)
                    oldB = 4 * oldB * (1 - oldB)
                    meta(i, j, 1) = oldR
                    meta(i, j, 2) = oldG
                    meta(i, j, 3) = oldB
                End If
            Next
        Next
        bmp3 = New Bitmap(bmp1)
        For i = 0 To bmp1.Width - 1
            For j = 0 To bmp1.Height - 1
                Dim R As Double = bmp3.GetPixel(i, j).R
                Dim G As Double = bmp3.GetPixel(i, j).G
                Dim B As Double = bmp3.GetPixel(i, j).B
                R = R Xor Fix(meta(i, j, 1) * 255)
                G = G Xor Fix(meta(i, j, 2) * 255)
                B = B Xor Fix(meta(i, j, 3) * 255)
                bmp3.SetPixel(i, j, Color.FromArgb(R, G, B))
            Next
        Next
        PictureBox3.Image = bmp3
        Dim k = OFD.FileName
        Dim op
        For i = 0 To Len(k) - 1
            If k(i) = "\" Then
                op = i + 1
            End If
        Next
        k = Mid(k, op + 1, Len(k) - op - 1)
        bmp3.Save("~" & k & ".bmp")
    End Sub
End Class

