Public Class Form1
    Dim steps = 1
    Dim mode = 0
    Dim p1(9) As PointF
    Dim p2(19) As PointF
    Dim p3(39) As PointF
    Dim col = {Pens.MediumPurple, Pens.MediumBlue}
    Private Sub PictureBox1_Paint(ByVal sender As System.Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles PictureBox1.Paint
        Dim g = e.Graphics
        Dim cen = 350
        g.DrawEllipse(Pens.Brown, 250, 250, 200, 200)
        g.DrawEllipse(Pens.Brown, 150, 150, 400, 400)
        g.DrawEllipse(Pens.Brown, 50, 50, 600, 600)
        Dim n = 36
        Dim center = New PointF(350, 350)
        For i = 0 To 9
            p1(i) = New Point(100 * cos(n * i) + 350, 100 * sin(n * i) + 350)
            g.DrawLine(col(Math.Min(mode \ 1, 1)), p1(i), center)
        Next
        n = 18
        For i = 0 To 19
            p2(i) = New Point(100 * cos(n * i - 9) + p1(i \ 2).X, 100 * sin(n * i - 9) + p1(i \ 2).Y)
            g.DrawLine(col(Math.Min(mode \ 2, 2)), p2(i), p1(i \ 2))
        Next
        n = 9
        For i = 0 To 39
            p3(i) = New Point(100 * cos(n * i - 9 - 4.5) + p2(i \ 2).X, 100 * sin(n * i - 9 - 4.5) + p2(i \ 2).Y)
            g.DrawLine(col(Math.Min(mode \ 3, 1)), p3(i), p2(i \ 2))
        Next
    End Sub
    Function sin(ByVal a@)
        Return Math.Sin(a * Math.PI / 180)
    End Function
    Function cos(ByVal a@)
        Return Math.Cos(a * Math.PI / 180)
    End Function

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        mode += steps
        If mode = 3 Then
            steps = -1
        ElseIf mode = 0 Then
            steps = 1
        End If
        PictureBox1.Refresh()
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Timer1.Enabled = Not Timer1.Enabled
    End Sub

End Class
