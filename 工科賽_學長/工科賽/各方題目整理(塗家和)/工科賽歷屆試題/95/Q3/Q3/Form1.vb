Public Class Form1

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        R1.Checked = True
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim p(360) As Point
        If R1.Checked = True Then
            For i = 0 To 360
                p(i).Y = 70 * (1 - Math.Sin(i / 180 * Math.PI)) + 30
                p(i).X = i
            Next
        Else
            For i = 0 To 360
                p(i).Y = 70 * (1 - Math.Cos(i / 180 * Math.PI)) + 30
                p(i).X = i
            Next
        End If
        Dim g As Graphics = PictureBox1.CreateGraphics
        g.Clear(Color.White)
        g.DrawLines(Pens.Black, p)
        g.DrawLine(Pens.Black, 0, 100, 360, 100)
        g.DrawLine(Pens.Black, 0, 0, 0, 200)
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Dim g As Graphics = PictureBox1.CreateGraphics
        g.Clear(Color.White)
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        Close()
    End Sub
End Class
