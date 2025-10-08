Public Class Form1
    Dim p1(4), p2(4) As Obt
    Dim prot As Boolean = True
    Dim ts1 = 0
    Private Class Obt
        Public x, y As Integer
        Public dx As Integer = 10
        Public dy As Integer = 10
        Public max = 284 : Public may = 262
        Public Sub move()
            x += dx
            y += dy
            If x >= max Then
                dx *= -1
                x = max
            End If
            If y >= may Then
                dy *= -1
                y = may
            End If
            If x <= 0 Then
                dx *= -1
                x = 0
            End If
            If y <= 0 Then
                dy *= -1
                y = 0
            End If
        End Sub
    End Class

    Private Sub Form1_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.A Then
            prot = Not prot
        End If
        If prot And Timer3.Enabled = False Then
            If Form2.Visible = True Then
                Form2.Visible = False
            End If
            Form2.Show()
        End If
    End Sub
    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Randomize()
        Me.TopMost = True
        Me.ControlBox = False
        For i = 1 To 4
            p1(i) = New Obt
            p2(i) = New Obt
            p1(i).x = Fix(Rnd() * 1000) : p1(i).y = Fix(Rnd() * 1000)
            p1(i).dx = Fix(Rnd() * 10) : p1(i).dy = Fix(Rnd() * 10)
            p1(i).max = PictureBox1.Width : p1(i).may = PictureBox1.Height
            p2(i).x = Fix(Rnd() * 1000) : p2(i).y = Fix(Rnd() * 1000)
            p2(i).dx = Fix(Rnd() * 10) : p2(i).dx = Fix(Rnd() * 10)
            p2(i).max = PictureBox1.Width : p2(i).may = PictureBox1.Height
        Next
        Timer1.Start()
        Timer2.Start()
    End Sub
    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        Dim g As Graphics = PictureBox1.CreateGraphics
        Dim ps1(3), ps2(3) As Point
        For i = 1 To 4
            p1(i).move()
            p2(i).move()
            ps1(i - 1).X = p1(i).x : ps1(i - 1).Y = p1(i).y
            ps2(i - 1).X = p2(i).x : ps2(i - 1).Y = p2(i).y
        Next
        g.DrawPolygon(Pens.Red, ps1)
        g.DrawPolygon(Pens.Blue, ps2)
    End Sub

    Private Sub Timer2_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer2.Tick
        Dim g As Graphics = PictureBox1.CreateGraphics
        g.Clear(Color.Black)
        For i = 1 To 4
            p1(i) = New Obt
            p2(i) = New Obt
            p1(i).x = Fix(Rnd() * 1000) : p1(i).y = Fix(Rnd() * 1000)
            p1(i).dx = Fix(Rnd() * 10) : p1(i).dy = Fix(Rnd() * 10)
            p1(i).max = PictureBox1.Width : p1(i).may = PictureBox1.Height
            p2(i).x = Fix(Rnd() * 1000) : p2(i).y = Fix(Rnd() * 1000)
            p2(i).dx = Fix(Rnd() * 10) : p2(i).dx = Fix(Rnd() * 10)
            p2(i).max = PictureBox1.Width : p2(i).may = PictureBox1.Height
        Next
    End Sub
    Private Sub PictureBox1_MouseDown(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles PictureBox1.MouseDown

        If prot And Timer3.Enabled = False Then
            If Form2.Visible = True Then
                Form2.Visible = False
            End If
            Form2.Show()
        End If
    End Sub

    Private Sub PictureBox1_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles PictureBox1.MouseMove
        If prot And Timer3.Enabled = False Then
            Form2.Show()
        End If
    End Sub

    Private Sub Timer3_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer3.Tick
        If ts1 = 1 Then
            ts1 = 0
            Timer3.Stop()
        Else
            ts1 += 1
        End If
    End Sub

    Private Sub PictureBox1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PictureBox1.Click

    End Sub

    Private Sub PictureBox1_PreviewKeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.PreviewKeyDownEventArgs) Handles PictureBox1.PreviewKeyDown

    End Sub

    Private Sub Form1_PreviewKeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.PreviewKeyDownEventArgs) Handles Me.PreviewKeyDown

    End Sub
End Class
