Public Class Form1
    Dim bmp1(4) As Bitmap
    Dim bmp2(4) As Bitmap
    Dim stake = 0
    Dim t1, t2
    Dim sta(4) As Point
    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        sta(1).X = 20 : sta(1).Y = 40
        sta(2).X = 260 : sta(2).Y = 60
        sta(3).X = 60 : sta(3).Y = 180
        sta(4).X = 240 : sta(4).Y = 180
        Me.SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.DoubleBuffer Or ControlStyles.UserPaint, True)
    End Sub
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub
    Private Sub Button1_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub Form1_MouseDown(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles Me.MouseDown
        Dim c(4) As Color
        For i = 1 To 4
            c(i) = bmp1(i).GetPixel(e.X, e.Y)
        Next
        If c(1).ToArgb = Color.Red.ToArgb Then
            stake = 1
            t1 = e.X - sta(1).X : t2 = e.Y - sta(1).Y
        End If
        If c(2).ToArgb = Color.Green.ToArgb Then
            stake = 2
            t1 = e.X - sta(2).X : t2 = e.Y - sta(2).Y
        End If
        If c(3).ToArgb = Color.Yellow.ToArgb Then
            stake = 3
            t1 = e.X - sta(3).X : t2 = e.Y - sta(3).Y
        End If
        If c(4).ToArgb = Color.Purple.ToArgb Then
            stake = 4
            t1 = e.X - sta(4).X : t2 = e.Y - sta(4).Y
        End If
    End Sub

    Private Sub Form1_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles Me.MouseMove
        If stake = 1 Then
            Call Ref1(e.X - t1, e.Y - t2, True)
        ElseIf stake = 2 Then
            Call Ref2(e.X - t1, e.Y - t2, True)
        ElseIf stake = 3 Then
            Call Ref3(e.X - t1, e.Y - t2, True)
        ElseIf stake = 4 Then
            Call Ref4(e.X - t1, e.Y - t2, True)
        End If
    End Sub

    Private Sub Form1_MouseUp(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles Me.MouseUp
        If stake = 1 Then
            stake = 0
            Call Ref1(e.X - t1, e.Y - t2, True)
        ElseIf stake = 2 Then
            stake = 0
            Call Ref2(e.X - t1, e.Y - t2, True)
        ElseIf stake = 3 Then
            stake = 0
            Call Ref3(e.X - t1, e.Y - t2, True)
        ElseIf stake = 4 Then
            stake = 0
            Call Ref4(e.X - t1, e.Y - t2, True)
        End If
    End Sub
    Private Sub Ref1(ByVal a As Integer, ByVal b As Integer, ByVal o As Boolean)
        sta(1).X = a : sta(1).Y = b
        Dim g As Graphics = Me.CreateGraphics
        If o Then
            g.Clear(Color.White)
            Call Ref2(sta(2).X, sta(2).Y, False)
            Call Ref3(sta(3).X, sta(3).Y, False)
            Call Ref4(sta(4).X, sta(4).Y, False)
        End If
        Dim p(2) As Point
        Dim k1, k2 : k1 = a : k2 = b
        p(0).X = 0 + k1 : p(0).Y = 60 + k2
        p(1).X = 160 + k1 : p(1).Y = 60 + k2
        p(2).X = 160 + k1 : p(2).Y = 0 + k2
        g.FillPolygon(Brushes.Red, p)
        bmp1(1) = New Bitmap(400, 400)
        Dim g2 As Graphics = System.Drawing.Graphics.FromImage(bmp1(1))
        g2.FillPolygon(Brushes.Red, p)
        Call block()
    End Sub
    Private Sub block()
        Dim g As Graphics = Me.CreateGraphics
        For i = 0 To 400 Step 20
            g.DrawLine(Pens.Black, i, 0, i, 400)
            g.DrawLine(Pens.Black, 0, i, 400, i)
        Next
    End Sub
    Private Sub Ref2(ByVal a As Integer, ByVal b As Integer, ByVal o As Boolean)
        sta(2).X = a : sta(2).Y = b
        Dim g As Graphics = Me.CreateGraphics
        If o Then
            g.Clear(Color.White)
            Call Ref1(sta(1).X, sta(1).Y, False)
            Call Ref3(sta(3).X, sta(3).Y, False)
            Call Ref4(sta(4).X, sta(4).Y, False)
        End If
        Dim p(2) As Point
        Dim k1, k2 : k1 = a : k2 = b
        p(0).X = 0 + k1 : p(0).Y = 40 + k2
        p(1).X = 100 + k1 : p(1).Y = 40 + k2
        p(2).X = 100 + k1 : p(2).Y = 0 + k2
        g.FillPolygon(Brushes.Green, p)
        bmp1(2) = New Bitmap(400, 400)
        Dim g2 As Graphics = System.Drawing.Graphics.FromImage(bmp1(2))
        g2.FillPolygon(Brushes.Green, p)
        'Dim g3 As Graphics = PictureBox1.CreateGraphics
        'g3.Clear(Color.White)
        'g3.DrawImage(bmp1(2), 0, 0, 100, 66)
        Call block()
    End Sub
    Private Sub Ref3(ByVal a As Integer, ByVal b As Integer, ByVal o As Boolean)
        sta(3).X = a : sta(3).Y = b
        Dim g As Graphics = Me.CreateGraphics
        If o Then
            g.Clear(Color.White)
            Call Ref2(sta(2).X, sta(2).Y, False)
            Call Ref1(sta(1).X, sta(1).Y, False)
            Call Ref4(sta(4).X, sta(4).Y, False)
        End If
        Dim p(5) As Point
        Dim k1, k2 : k1 = a : k2 = b
        p(0).X = 0 + k1 : p(0).Y = 0 + k2
        p(1).X = 100 + k1 : p(1).Y = 0 + k2
        p(2).X = 100 + k1 : p(2).Y = 20 + k2
        p(3).X = 40 + k1 : p(3).Y = 20 + k2
        p(4).X = 40 + k1 : p(4).Y = 40 + k2
        p(5).X = 0 + k1 : p(5).Y = 40 + k2
        g.FillPolygon(Brushes.Yellow, p)
        bmp1(3) = New Bitmap(400, 400)
        Dim g2 As Graphics = System.Drawing.Graphics.FromImage(bmp1(3))
        g2.FillPolygon(Brushes.Yellow, p)
        Call block()
    End Sub
    Private Sub Ref4(ByVal a As Integer, ByVal b As Integer, ByVal o As Boolean)
        sta(4).X = a : sta(4).Y = b
        Dim g As Graphics = Me.CreateGraphics
        If o Then
            g.Clear(Color.White)
            Call Ref2(sta(2).X, sta(2).Y, False)
            Call Ref1(sta(1).X, sta(1).Y, False)
            Call Ref3(sta(3).X, sta(3).Y, False)
        End If
        Dim p(5) As Point
        Dim k1, k2 : k1 = a : k2 = b
        p(0).X = 0 + k1 : p(0).Y = 20 + k2
        p(1).X = 40 + k1 : p(1).Y = 20 + k2
        p(2).X = 40 + k1 : p(2).Y = 0 + k2
        p(3).X = 100 + k1 : p(3).Y = 0 + k2
        p(4).X = 100 + k1 : p(4).Y = 40 + k2
        p(5).X = 0 + k1 : p(5).Y = 40 + k2
        g.FillPolygon(Brushes.Purple, p)
        bmp1(4) = New Bitmap(400, 400)
        Dim g2 As Graphics = System.Drawing.Graphics.FromImage(bmp1(4))
        g2.FillPolygon(Brushes.Purple, p)
        Call block()
    End Sub
    Private Sub Form1_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles Me.Paint
        Call Ref1(sta(1).X, sta(1).Y, True)
    End Sub
    Private Sub Timer1_Tick_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        Call Ref1(sta(1).X, sta(1).Y, False)
        Call Ref2(sta(2).X, sta(2).Y, False)
        Call Ref3(sta(3).X, sta(3).Y, False)
        Call Ref4(sta(4).X, sta(4).Y, False)
        Timer1.Stop()
    End Sub
End Class
