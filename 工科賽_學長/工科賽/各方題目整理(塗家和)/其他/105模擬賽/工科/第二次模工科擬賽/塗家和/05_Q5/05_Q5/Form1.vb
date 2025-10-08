Public Class Form1
    Dim bmp1, bmp2, bmp3, bmp4, bmp5 As Bitmap
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Try
            Dim OFD As OpenFileDialog = New OpenFileDialog
            OFD.ShowDialog()
            bmp1 = New Bitmap(OFD.FileName)
            P1.Image = bmp1
        Catch ex As Exception
            MsgBox("無法開啟檔案")
        End Try
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Try
            Dim OFD As OpenFileDialog = New OpenFileDialog
            OFD.ShowDialog()
            bmp3 = New Bitmap(OFD.FileName)
            P3.Image = bmp3
        Catch ex As Exception
            MsgBox("無法開啟檔案")
        End Try
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        bmp2 = New Bitmap(bmp1)
        Try
            For i = 0 To bmp2.Width - 1
                For j = 0 To bmp2.Height - 1
                    Dim R As Double = bmp2.GetPixel(i, j).R
                    Dim G As Double = bmp2.GetPixel(i, j).G
                    Dim B As Double = bmp2.GetPixel(i, j).B
                    Dim Gray = (R + G + B) / 3
                    bmp2.SetPixel(i, j, Color.FromArgb(Gray, Gray, Gray))
                Next
            Next
            P2.Image = bmp2
        Catch ex As Exception
            MsgBox("尚未開啟影像")
        End Try
    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        bmp4 = New Bitmap(bmp3)
        Try
            For i = 0 To bmp4.Width - 1
                For j = 0 To bmp4.Height - 1
                    Dim R As Double = bmp3.GetPixel(i, j).R
                    Dim G As Double = bmp3.GetPixel(i, j).G
                    Dim B As Double = bmp3.GetPixel(i, j).B
                    Dim Gray = (R + G + B) / 3
                    bmp4.SetPixel(i, j, Color.FromArgb(Gray, Gray, Gray))
                Next
            Next
            P4.Image = bmp4
        Catch ex As Exception
            MsgBox("尚未開啟影像")
        End Try
    End Sub

    Private Sub Button5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button5.Click
        bmp5 = New Bitmap(bmp2)
        Try
            Dim x, y
            x = Math.Min(bmp2.Width - 1, bmp4.Width - 1)
            y = Math.Min(bmp4.Height - 1, bmp2.Height - 1)
            For i = 0 To x
                For j = 0 To y
                    Dim k1 As Double = bmp2.GetPixel(i, j).R
                    Dim k2 As Double = bmp4.GetPixel(i, j).R
                    If Math.Abs(k1 - k2) < 10 Then
                        bmp5.SetPixel(i, j, Color.White)
                    End If
                Next
            Next
            P5.Image = bmp5
        Catch ex As Exception
            MsgBox("尚未開啟影像")
        End Try
    End Sub

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub
End Class
