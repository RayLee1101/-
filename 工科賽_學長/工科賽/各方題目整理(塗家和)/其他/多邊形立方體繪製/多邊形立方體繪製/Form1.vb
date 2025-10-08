Public Class Form1

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        
    End Sub
    Private Class turtle
        Public x As Integer
        Public y As Integer
        Public angel As Integer
        Public g As Graphics
        Public c As Pen
        Public Overridable Sub FD(ByVal site As Integer)
            Dim nx As Integer = x + (Math.Cos(angel * Math.PI / 180) * site)
            Dim ny As Integer = y - (Math.Sin(angel * Math.PI / 180) * site)
            g.DrawLine(Pens.Black, x, y, nx, ny)
            x = nx
            y = ny
        End Sub
        Public Overloads Sub BK(ByVal site As Integer)
            Dim nx As Integer = x - (Math.Cos(angel * Math.PI / 180) * site)
            Dim ny As Integer = y + (Math.Sin(angel * Math.PI / 180) * site)
            g.DrawLine(c, x, y, nx, ny)
            x = nx
            y = ny
        End Sub
        Public Overridable Sub RT(ByVal r As Integer)
            angel -= r
        End Sub
        Public Overloads Sub LT(ByVal r As Integer)
            angel += r
        End Sub
    End Class

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim t As turtle = New turtle
        t.x = 175
        t.y = 175
        t.angel = 180
        t.g = P1.CreateGraphics
        t.c = Pens.Black
        t.g.Clear(Color.White)
        Dim k = 50
        Dim d = 50
        Dim n = Val(T1.Text)
        If n <> 4 Then
            Dim sta(n) As Point
            Dim p = ((n - 2) * 180) / n
            For i = 1 To n
                t.RT(180 - p)
                t.FD(d)
                sta(i).X = t.x : sta(i).Y = t.y
            Next
            Dim min = 500 : Dim max = 0 : Dim a, b
            For i = 1 To n
                If sta(i).X >= max Then
                    max = sta(i).X
                    b = i
                End If
                If sta(i).X < min Then
                    min = sta(i).Y
                    a = i
                End If
            Next
            If (a + 1) > (b - 1) Then    ' 三角形
                sta(1) = Nothing
                MsgBox("請把頭在往下45度，方能感受三角體")
            End If
            For i = a + 1 To b - 1
                sta(i) = Nothing
            Next
            Dim g As Graphics = P1.CreateGraphics
            Dim os = 0
            For i = 1 To n
                If sta(i) = Nothing Then
                    os += 1
                    For j = i To n - 1
                        sta(j) = sta(j + 1)
                    Next
                    i -= 1
                End If
            Next
            For i = 1 To n - os
                For j = i + 1 To n - os
                    If sta(i).X > sta(j).X Then
                        Dim ks = sta(i)
                        sta(i) = sta(j)
                        sta(j) = ks
                    End If
                Next
            Next
            For i = 1 To n - os
                g.DrawLine(Pens.Black, sta(i).X, sta(i).Y, sta(i).X, sta(i).Y + 50)
                If i <> n - os Then
                    g.DrawLine(Pens.Black, sta(i).X, sta(i).Y + 50, sta(i + 1).X, sta(i + 1).Y + 50)
                End If
            Next
        Else
            t.FD(d)
            t.RT(k)
            t.FD(d)
            t.RT(90 - k)
            t.FD(d)
            t.RT(90)
            t.FD(d)
            t.RT(k)
            t.FD(d)
            t.RT(90 - k)
            t.FD(d)   ' 外框
            t.RT(90)
            t.FD(d)
            t.RT(90)
            t.FD(d)
            t.LT(90 - k)
            t.FD(d)
            t.BK(d)
            t.RT(180 - k)
            t.FD(d)
        End If
    End Sub
End Class
