Public Class Form1
    Dim x, y
    Dim p1(10), p2(20) As Point
    Dim ip = 0, Add = 1
    Dim sp1 As System.EventArgs
    Dim sp2 As Object
    Dim rsp = 0
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        If Timer1.Enabled = True Then
            Timer1.Stop()
        Else
            Timer1.Start()
        End If
        ip = 0
    End Sub

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        x = CInt(PictureBox1.Width / 2)
        y = CInt(PictureBox1.Height / 2)

    End Sub
    Sub No1(ByVal a As Pen)
        Dim g As Graphics = PictureBox1.CreateGraphics
        For i = 1 To 10
            Dim k = (36 * i) * Math.PI / 180
            Dim x1, y1
            x1 = 60 * Math.Sin(k)
            y1 = 60 * Math.Cos(k)
            p1(i).X = x + x1 : p1(i).Y = y - y1
            g.DrawLine(a, CInt(x), CInt(y), CInt(x + x1), CInt(y - y1))
            g.DrawEllipse(Pens.Brown, x - 60, y - 60, 120, 120)
        Next
    End Sub
    Sub No2(ByVal a As Pen)
        Dim g As Graphics = PictureBox1.CreateGraphics
        For i = 1 To 10
            Dim k1 = ((36 * i) + 10) * Math.PI / 180
            Dim k2 = ((36 * i) - 10) * Math.PI / 180
            Dim x1, x2, y1, y2
            x1 = 120 * Math.Sin(k1) : y1 = 120 * Math.Cos(k1)
            x2 = 120 * Math.Sin(k2) : y2 = 120 * Math.Cos(k2)
            p2((i - 1) * 2 + 1).X = x1 + x : p2((i - 1) * 2 + 1).Y = y - y1
            p2((i - 1) * 2 + 2).X = x2 + x : p2((i - 1) * 2 + 2).Y = y - y2
            g.DrawLine(a, p1(i).X, p1(i).Y, CInt(x + x1), CInt(y - y1))
            g.DrawLine(a, p1(i).X, p1(i).Y, CInt(x + x2), CInt(y - y2))
            'g.DrawString((i - 1) * 2 + 1, Label1.Font, Brushes.Black, CInt(x + x1), CInt(y - y1))
            g.DrawEllipse(Pens.Brown, x - 120, y - 120, 240, 240)
        Next
    End Sub
    Sub No3(ByVal a As Pen)
        Dim g As Graphics = PictureBox1.CreateGraphics

        For i = 1 To 20
            Dim k1, k2
            Dim x1, x2, y1, y2
            If i Mod 2 = 0 Then
                k1 = ((36 * Math.Ceiling(i / 2)) - 15) * Math.PI / 180
                k2 = ((36 * Math.Ceiling(i / 2)) - 5) * Math.PI / 180
            Else
                k1 = ((36 * Math.Ceiling(i / 2)) + 15) * Math.PI / 180
                k2 = ((36 * Math.Ceiling(i / 2)) + 5) * Math.PI / 180
            End If
            x1 = 180 * Math.Sin(k1) : y1 = 180 * Math.Cos(k1)
            x2 = 180 * Math.Sin(k2) : y2 = 180 * Math.Cos(k2)
            g.DrawLine(a, p2(i).X, p2(i).Y, CInt(x + x1), CInt(y - y1))
            g.DrawLine(a, p2(i).X, p2(i).Y, CInt(x + x2), CInt(y - y2))
            g.DrawEllipse(Pens.Brown, x - 180, y - 180, 360, 360)
        Next
    End Sub

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs)
        
    End Sub

    Private Sub Form1_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles Me.Paint

    End Sub

    Private Sub PictureBox1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PictureBox1.Click

    End Sub

    Private Sub Timer1_Tick_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        If Add = 1 Then
            ip += 1
        Else
            ip -= 1
        End If
        If ip = 4 Then
            Add = 0
        ElseIf ip = 0 Then
            Add = 1
        End If
        Dim p1, p2, p3 As Pen
        If ip = 1 Then
            p1 = New Pen(Color.Purple)
            p2 = New Pen(Color.Purple)
            p3 = New Pen(Color.Purple)
            Call No1(p1)
            Call No2(p2)
            Call No3(p3)
        ElseIf ip = 2 Then
            p1 = New Pen(Color.Blue)
            p2 = New Pen(Color.Purple)
            p3 = New Pen(Color.Purple)
            Call No1(p1)
            Call No2(p2)
            Call No3(p3)
        ElseIf ip = 3 Then
            p1 = New Pen(Color.Blue)
            p2 = New Pen(Color.Blue)
            p3 = New Pen(Color.Purple)
            Call No1(p1)
            Call No2(p2)
            Call No3(p3)
        ElseIf ip = 4 Then
            p1 = New Pen(Color.Blue)
            p2 = New Pen(Color.Blue)
            p3 = New Pen(Color.Blue)
            Call No1(p1)
            Call No2(p2)
            Call No3(p3)
        End If
    End Sub
End Class
