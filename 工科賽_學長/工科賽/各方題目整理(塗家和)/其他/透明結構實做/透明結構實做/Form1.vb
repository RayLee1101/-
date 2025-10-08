Public Class Form1
    Dim o = 1
    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        
    End Sub


    Private Class BetterImage
        Public BackImage As Bitmap
        Dim ip As Integer = -1
        Public bmp(ip) As Bitmap
        Public sta(ip) As Point
        Public NewImage As Bitmap
        Public Overridable Sub Ref()  '刷新圖片功能
            NewImage = New Bitmap(BackImage)
            Dim g As Graphics = System.Drawing.Graphics.FromImage(NewImage)
            For i = 0 To BackImage.Width - 1
                For j = 0 To BackImage.Height - 1
                    Dim bs(ip) As Color : Dim ktg As Color = BackImage.GetPixel(i, j)
                    For r = 0 To ip
                        bs(r) = bmp(r).GetPixel(i, j)
                        If bs(r).ToArgb <> Color.White.ToArgb Then
                            ktg = bs(r)
                        End If
                    Next
                    NewImage.SetPixel(i, j, ktg)
                Next
            Next
        End Sub
        Public Overridable Sub Add(ByVal bmps As Bitmap, ByVal x As Integer, ByVal y As Integer)  '新增圖片功能
            ip += 1
            ReDim Preserve bmp(ip), sta(ip)
            sta(ip).X = x : sta(ip).Y = y
            bmp(ip) = New Bitmap(BackImage.Width, BackImage.Height)
            Dim g As Graphics = System.Drawing.Graphics.FromImage(bmp(ip))
            g.Clear(Color.White)
            g.DrawImage(bmps, sta(ip).X, sta(ip).Y, bmps.Width, bmps.Height)
            Call Ref()
        End Sub
        Public Overridable Sub revise(ByVal k As Integer, ByVal bmps As Bitmap, ByVal x As Integer, ByVal y As Integer)  '修改圖片
            sta(k).X = x : sta(k).Y = y
            bmp(k) = New Bitmap(BackImage.Width, BackImage.Height)
            Dim g As Graphics = System.Drawing.Graphics.FromImage(bmp(k))
            g.Clear(Color.White)
            g.DrawImage(bmps, sta(k).X, sta(k).Y, bmps.Width, bmps.Height)
            Call Ref()
        End Sub
    End Class

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim k As BetterImage = New BetterImage
        k.BackImage = PictureBox1.Image
        k.Add(ImageList1.Images(0), 10, 10)
        k.Add(ImageList1.Images(1), 100, 50)
        k.Add(ImageList1.Images(2), 150, 100)
        PictureBox1.Image = k.NewImage
    End Sub
End Class
