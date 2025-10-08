Public Class Form1
    Dim bmp1, bmp2, bmp3 As Bitmap
    Dim fn1, fn2 As String
    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim OFD As New OpenFileDialog
        Try
            OFD.ShowDialog()
            fn1 = OFD.FileName
            bmp1 = New Bitmap(OFD.FileName)
            P1.Image = bmp1
        Catch ex As Exception
            MsgBox("無法開啟檔案", MsgBoxStyle.OkOnly)
        End Try
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Try
            Dim OFD As New OpenFileDialog
            OFD.ShowDialog()
            fn2 = OFD.FileName
            bmp2 = New Bitmap(OFD.FileName)
            P2.Image = bmp2
        Catch ex As Exception
            MsgBox("無法開啟檔案", MsgBoxStyle.OkOnly)
        End Try
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        Dim a = Val(TextBox1.Text)
        bmp1 = New Bitmap(fn1) : bmp2 = New Bitmap(fn2) : bmp3 = New Bitmap(fn1)
        For i = 0 To bmp1.Width - 1
            For j = 0 To bmp1.Height - 1
                Dim k = bmp1.GetPixel(i, j)
                Dim p = bmp2.GetPixel(i, j)
                Dim c = True
                If Math.Abs(Val(k.R) - Val(p.R)) > a Then
                    c = False
                End If
                If Math.Abs(Val(k.G) - Val(p.G)) > a Then
                    c = False
                End If
                If Math.Abs(Val(k.B) - Val(p.B)) > a Then
                    c = False
                End If
                If c = True Then
                    bmp3.SetPixel(i, j, Color.FromArgb(255, 255, 255))
                End If
            Next
        Next
        P3.Image = bmp3
    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        Try
            Dim SFD As SaveFileDialog = New SaveFileDialog
            SFD.Filter = "圖片檔|*.jpg"
            SFD.ShowDialog()
            bmp3.Save(SFD.FileName)
        Catch ex As Exception
            MsgBox("無法儲存檔案", MsgBoxStyle.OkOnly)
        End Try
    End Sub
End Class
