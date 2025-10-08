Public Class Form1
    Dim ip = 1
    Dim bmp(5) As Bitmap
    Dim k As Double = 0
    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        For i = 1 To 5
            bmp(i) = New Bitmap(ImageList1.Images(i - 1))
        Next
        P1.Image = bmp(1)
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        k = 0
        ip = 1
        Button5.Enabled = True
        Button6.Enabled = True
        Button3.Enabled = False
        Button4.Enabled = False
        P1.Image = bmp(ip)
    End Sub

    Private Sub Button6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button6.Click
        k = 0
        ip = 5
        Button5.Enabled = False
        Button6.Enabled = False
        Button3.Enabled = True
        Button4.Enabled = True
        P1.Image = bmp(ip)
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        'Dim bmp1 = New Bitmap(P1.Image, 255, 255)
        'Dim bmp2 As Bitmap = New Bitmap(255, 255)
        'Dim g As Graphics = System.Drawing.Graphics.FromImage(bmp2)
        'g.DrawImage(bmp1, 10, 10, 230, 230)
        'P1.Image = bmp2
        'P1.Image = Nothing
        If k < 0.4 Then
            k += 0.05
            Dim bmp1 As Bitmap = New Bitmap(bmp(ip))
            Dim bmp2 As Bitmap = New Bitmap(255, 255)
            Dim g As Graphics = System.Drawing.Graphics.FromImage(bmp2)
            g.DrawImage(bmp1, CInt(255 * k / 2), CInt(255 * k / 2), CInt(255 * (1 - (k))), CInt(255 * (1 - (k))))
            P1.Image = bmp2
        End If
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        k -= 0.05
        Dim bmp1 As Bitmap = New Bitmap(bmp(ip))
        Dim bmp2 As Bitmap = New Bitmap(255, 255)
        Dim g As Graphics = System.Drawing.Graphics.FromImage(bmp2)
        g.DrawImage(bmp1, CInt(255 * k / 2), CInt(255 * k / 2), CInt(255 * (1 - (k))), CInt(255 * (1 - (k))))
        P1.Image = bmp2
    End Sub

    Private Sub Button5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button5.Click
        k = 0
        ip += 1
        If ip = 5 Then
            Button5.Enabled = False
            Button6.Enabled = False
        End If
        If ip > 1 Then
            Button3.Enabled = True
            Button4.Enabled = True
        End If
        P1.Image = bmp(ip)
    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        k = 0
        ip -= 1
        If ip = 1 Then
            Button3.Enabled = False
            Button4.Enabled = False
        End If
        If ip < 5 Then
            Button5.Enabled = True
            Button6.Enabled = True
        End If
        P1.Image = bmp(ip)
    End Sub
End Class
