Public Class Form1
    Dim c, n
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        If Timer1.Enabled = True Then Timer1.Enabled = False Else Timer1.Enabled = True
      

    End Sub

    Function one(ByVal x As Point, ByVal y As Double, ByVal z As Double)
        Dim w As Point
        w.X = x.X + y * Math.Cos(z * Math.PI / 180)
        w.Y = x.Y - y * Math.Sin(z * Math.PI / 180)
        Return w
    End Function

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        c = 1
    End Sub

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        Dim g As Graphics

        If c = 1 Then
            n = 1
        ElseIf c = 4 Then
            n = -1
        End If
        c = c + n
        g = PictureBox1.CreateGraphics
        g.Clear(Me.BackColor)
        g.DrawEllipse(Pens.Brown, 200, 200, 100, 100)
        g.DrawEllipse(Pens.Brown, 125, 125, 250, 250)
        g.DrawEllipse(Pens.Brown, 75, 75, 350, 350)
        For i = 0 To 9
            g.DrawLine(Pens.Violet, New Point(250, 250), one(New Point(250, 250), 50, 36 * i))
            g.DrawLine(Pens.Violet, one(one(New Point(250, 250), 75, 36 * i + 14), 50, 36 * i), one(New Point(250, 250), 50, 36 * i))
            g.DrawLine(Pens.Violet, one(one(New Point(250, 250), 75, 36 * i - 14), 50, 36 * i), one(New Point(250, 250), 50, 36 * i))
            g.DrawLine(Pens.Violet, one(one(New Point(250, 250), 75, 36 * i + 14), 50, 36 * i), one(one(one(New Point(250, 250), 75, 36 * i + 14), 50, 36 * i + 28), 50, 36 * i))
            g.DrawLine(Pens.Violet, one(one(New Point(250, 250), 75, 36 * i + 14), 50, 36 * i), one(one(one(New Point(250, 250), 75, 36 * i + 14), 50, 36 * i), 50, 36 * i))
            g.DrawLine(Pens.Violet, one(one(New Point(250, 250), 75, 36 * i - 14), 50, 36 * i), one(one(one(New Point(250, 250), 75, 36 * i - 14), 50, 36 * i - 28), 50, 36 * i))
            g.DrawLine(Pens.Violet, one(one(New Point(250, 250), 75, 36 * i - 14), 50, 36 * i), one(one(one(New Point(250, 250), 75, 36 * i - 14), 50, 36 * i), 50, 36 * i))
        Next
        For i = 0 To 9
            If c > 1 Then
                g.DrawLine(New Pen(Brushes.LightBlue, 3), New Point(250, 250), one(New Point(250, 250), 50, 36 * i))
                g.DrawEllipse(New Pen(Brushes.Brown, 3), 200, 200, 100, 100)
            End If
            If c > 2 Then
                g.DrawLine(New Pen(Brushes.LightBlue, 3), one(one(New Point(250, 250), 75, 36 * i + 14), 50, 36 * i), one(New Point(250, 250), 50, 36 * i))
                g.DrawEllipse(New Pen(Brushes.Brown, 3), 125, 125, 250, 250)
                g.DrawLine(New Pen(Brushes.LightBlue, 3), one(one(New Point(250, 250), 75, 36 * i - 14), 50, 36 * i), one(New Point(250, 250), 50, 36 * i))
            End If
            If c > 3 Then
                g.DrawLine(New Pen(Brushes.LightBlue, 3), one(one(New Point(250, 250), 75, 36 * i + 14), 50, 36 * i), one(one(one(New Point(250, 250), 75, 36 * i + 14), 50, 36 * i + 28), 50, 36 * i))
                g.DrawLine(New Pen(Brushes.LightBlue, 3), one(one(New Point(250, 250), 75, 36 * i + 14), 50, 36 * i), one(one(one(New Point(250, 250), 75, 36 * i + 14), 50, 36 * i), 50, 36 * i))
                g.DrawLine(New Pen(Brushes.LightBlue, 3), one(one(New Point(250, 250), 75, 36 * i - 14), 50, 36 * i), one(one(one(New Point(250, 250), 75, 36 * i - 14), 50, 36 * i - 28), 50, 36 * i))
                g.DrawLine(New Pen(Brushes.LightBlue, 3), one(one(New Point(250, 250), 75, 36 * i - 14), 50, 36 * i), one(one(one(New Point(250, 250), 75, 36 * i - 14), 50, 36 * i), 50, 36 * i))
                g.DrawEllipse(New Pen(Brushes.Brown, 3), 75, 75, 350, 350)
            End If
        Next
    End Sub

    Private Sub Timer2_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer2.Tick
        Dim g As Graphics



        g = PictureBox1.CreateGraphics
        g.Clear(Me.BackColor)
        g.DrawEllipse(Pens.Brown, 200, 200, 100, 100)
        g.DrawEllipse(Pens.Brown, 125, 125, 250, 250)
        g.DrawEllipse(Pens.Brown, 75, 75, 350, 350)
        For i = 0 To 9
            g.DrawLine(Pens.Violet, New Point(250, 250), one(New Point(250, 250), 50, 36 * i))
            g.DrawLine(Pens.Violet, one(one(New Point(250, 250), 75, 36 * i + 14), 50, 36 * i), one(New Point(250, 250), 50, 36 * i))
            g.DrawLine(Pens.Violet, one(one(New Point(250, 250), 75, 36 * i - 14), 50, 36 * i), one(New Point(250, 250), 50, 36 * i))
            g.DrawLine(Pens.Violet, one(one(New Point(250, 250), 75, 36 * i + 14), 50, 36 * i), one(one(one(New Point(250, 250), 75, 36 * i + 14), 50, 36 * i + 28), 50, 36 * i))
            g.DrawLine(Pens.Violet, one(one(New Point(250, 250), 75, 36 * i + 14), 50, 36 * i), one(one(one(New Point(250, 250), 75, 36 * i + 14), 50, 36 * i), 50, 36 * i))
            g.DrawLine(Pens.Violet, one(one(New Point(250, 250), 75, 36 * i - 14), 50, 36 * i), one(one(one(New Point(250, 250), 75, 36 * i - 14), 50, 36 * i - 28), 50, 36 * i))
            g.DrawLine(Pens.Violet, one(one(New Point(250, 250), 75, 36 * i - 14), 50, 36 * i), one(one(one(New Point(250, 250), 75, 36 * i - 14), 50, 36 * i), 50, 36 * i))
        Next
        Timer2.Enabled = False
    End Sub
End Class
