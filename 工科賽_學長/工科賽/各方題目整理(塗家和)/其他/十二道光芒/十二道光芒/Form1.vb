Public Class Form1
    Dim p1, p2 As Brush
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        p1 = Brushes.Blue
        p2 = Brushes.White
        Dim g As Graphics = PictureBox1.CreateGraphics
        g.Clear(Color.White)
        g.FillEllipse(p1, 25, 25, 400, 400)
        g.FillEllipse(p2, 75, 75, 300, 300)
        g.FillEllipse(p1, 85, 85, 280, 280)
        g.FillEllipse(p2, 100, 100, 250, 250)
        Dim tra(12, 3, 2)  ' 1左 2上 3右
        'tra(1, 1, 1) = 225 - 150 * Math.Cos(75 / 180 * Math.PI)
        'tra(1, 1, 2) = 225 - 150 * Math.Sin(75 / 180 * Math.PI)
        'tra(1, 2, 1) = 225 + 200 * Math.Cos(90 / 180 * Math.PI)
        'tra(1, 2, 2) = 225 - 200 * Math.Sin(90 / 180 * Math.PI)
        'tra(1, 3, 1) = 225 + 150 * Math.Cos(75 / 180 * Math.PI)
        'tra(1, 3, 2) = 225 - 150 * Math.Sin(75 / 180 * Math.PI)
        For i = 90 To -240 Step -30
            tra(Math.Abs((i - 90)) / 30 + 1, 1, 1) = 225 + 150 * Math.Cos((i + 15) / 180 * Math.PI)
            tra(Math.Abs((i - 90)) / 30 + 1, 1, 2) = 225 - 150 * Math.Sin((i + 15) / 180 * Math.PI)
            tra(Math.Abs((i - 90)) / 30 + 1, 2, 1) = 225 + 200 * Math.Cos(i / 180 * Math.PI)
            tra(Math.Abs((i - 90)) / 30 + 1, 2, 2) = 225 - 200 * Math.Sin(i / 180 * Math.PI)
            tra(Math.Abs((i - 90)) / 30 + 1, 3, 1) = 225 + 150 * Math.Cos((i - 15) / 180 * Math.PI)
            tra(Math.Abs((i - 90)) / 30 + 1, 3, 2) = 225 - 150 * Math.Sin((i - 15) / 180 * Math.PI)
        Next
        Dim p(2) As Point
        For i = 1 To 12
            p(0).X = tra(i, 1, 1)
            p(0).Y = tra(i, 1, 2)
            p(1).X = tra(i, 2, 1)
            p(1).Y = tra(i, 2, 2)
            p(2).X = tra(i, 3, 1)
            p(2).Y = tra(i, 3, 2)
            g.FillPolygon(p2, p)
        Next
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        p1 = Brushes.White
        p2 = Brushes.Blue
        Dim g As Graphics = PictureBox1.CreateGraphics
        g.Clear(Color.Red)
        g.FillEllipse(p1, 25, 25, 400, 400)
        g.FillEllipse(p2, 75, 75, 300, 300)
        g.FillEllipse(p1, 85, 85, 280, 280)
        g.FillEllipse(p2, 100, 100, 250, 250)
        Dim tra(12, 3, 2)  ' 1左 2上 3右
        'tra(1, 1, 1) = 225 - 150 * Math.Cos(75 / 180 * Math.PI)
        'tra(1, 1, 2) = 225 - 150 * Math.Sin(75 / 180 * Math.PI)
        'tra(1, 2, 1) = 225 + 200 * Math.Cos(90 / 180 * Math.PI)
        'tra(1, 2, 2) = 225 - 200 * Math.Sin(90 / 180 * Math.PI)
        'tra(1, 3, 1) = 225 + 150 * Math.Cos(75 / 180 * Math.PI)
        'tra(1, 3, 2) = 225 - 150 * Math.Sin(75 / 180 * Math.PI)
        For i = 90 To -240 Step -30
            tra(Math.Abs((i - 90)) / 30 + 1, 1, 1) = 225 + 150 * Math.Cos((i + 15) / 180 * Math.PI)
            tra(Math.Abs((i - 90)) / 30 + 1, 1, 2) = 225 - 150 * Math.Sin((i + 15) / 180 * Math.PI)
            tra(Math.Abs((i - 90)) / 30 + 1, 2, 1) = 225 + 200 * Math.Cos(i / 180 * Math.PI)
            tra(Math.Abs((i - 90)) / 30 + 1, 2, 2) = 225 - 200 * Math.Sin(i / 180 * Math.PI)
            tra(Math.Abs((i - 90)) / 30 + 1, 3, 1) = 225 + 150 * Math.Cos((i - 15) / 180 * Math.PI)
            tra(Math.Abs((i - 90)) / 30 + 1, 3, 2) = 225 - 150 * Math.Sin((i - 15) / 180 * Math.PI)
        Next
        Dim p(2) As Point
        For i = 1 To 12
            p(0).X = tra(i, 1, 1)
            p(0).Y = tra(i, 1, 2)
            p(1).X = tra(i, 2, 1)
            p(1).Y = tra(i, 2, 2)
            p(2).X = tra(i, 3, 1)
            p(2).Y = tra(i, 3, 2)
            g.FillPolygon(p2, p)
        Next
    End Sub
End Class
