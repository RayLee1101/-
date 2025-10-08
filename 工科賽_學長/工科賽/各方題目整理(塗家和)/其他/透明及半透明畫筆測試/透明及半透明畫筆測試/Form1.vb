Public Class Form1
    Dim stack As Integer = 0
    Dim p As Point
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim bmp As Bitmap = New Bitmap(401, 401)
        Dim g As Graphics = System.Drawing.Graphics.FromImage(bmp)
        For i = 0 To 20
            g.DrawLine(Pens.Black, 0, i * 20, 400, i * 20)
            g.DrawLine(Pens.Black, i * 20, 0, i * 20, 400)
        Next
        p1.BackgroundImage = bmp
        Dim c As Color = Color.FromArgb(100, 0, 255, 255)
        Dim p As Brush = New SolidBrush(c)
        'g.FillRectangle(p, 20, 20, 100, 100)
        Dim nbmp As Bitmap = New Bitmap(P2.Width, P2.Height)
        Dim g2 As Graphics = System.Drawing.Graphics.FromImage(nbmp)
        g2.Clear(Color.Transparent)
        g2.FillRectangle(p, 0, 0, 50, 50)
        P2.Image = nbmp

        Dim nbmp2 As Bitmap = New Bitmap(P3.Width, P3.Height)
        Dim g3 As Graphics = System.Drawing.Graphics.FromImage(nbmp2)
        g3.Clear(Color.FromArgb(0, 255, 255, 255))
        Dim np(5) As Point
        np(0) = New Point(0, 0)
        np(1) = New Point(0, 50)
        np(2) = New Point(25, 50)
        np(3) = New Point(25, 25)
        np(4) = New Point(50, 25)
        np(5) = New Point(50, 50)
        g3.FillPolygon(p, np)
        P3.Image = nbmp2
    End Sub

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        P2.BackColor = Color.Transparent
        P2.Parent = P1

        P3.BackColor = Color.Transparent
        P3.Parent = P1
    End Sub

    Private Sub P2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles P2.Click

    End Sub

    Private Sub P2_MouseDown(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles P2.MouseDown
        stack = 1
        p.X = e.X
        p.Y = e.Y
    End Sub

    Private Sub P2_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles P2.MouseMove
        If stack = 1 Then
            P2.Top += (e.Y - p.Y)
            P2.Left += (e.X - p.X)
            'p.X = e.X : p.Y = e.Y
        End If
    End Sub

    Private Sub P2_MouseUp(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles P2.MouseUp
        If stack = 1 Then
            P2.Top += (e.Y - p.Y)
            P2.Left += (e.X - p.X)
            stack = 0
        End If
    End Sub

    Private Sub P3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles P3.Click

    End Sub

    Private Sub P3_MouseDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles P3.MouseDoubleClick

    End Sub

    Private Sub P3_MouseDown(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles P3.MouseDown
        Dim bmp As Bitmap = New Bitmap(P3.Image)
        If bmp.GetPixel(e.X, e.Y).ToArgb <> 0 Then
            stack = 2
            p.X = e.X
            p.Y = e.Y
        End If

    End Sub

    Private Sub P3_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles P3.MouseMove
        If stack = 2 Then
            P3.Top += (e.Y - p.Y)
            P3.Left += (e.X - p.X)
            'p.X = e.X : p.Y = e.Y
        End If
    End Sub

    Private Sub P3_MouseUp(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles P3.MouseUp
        If stack = 2 Then
            P3.Top += (e.Y - p.Y)
            P3.Left += (e.X - p.X)
            stack = 0
        End If
    End Sub
End Class
