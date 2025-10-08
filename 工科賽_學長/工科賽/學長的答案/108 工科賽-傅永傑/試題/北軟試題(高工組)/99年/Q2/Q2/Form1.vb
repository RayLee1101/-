Public Class Form1
    Dim data(10, 300)
    Dim ip = 0
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim OFD As OpenFileDialog = New OpenFileDialog
        OFD.ShowDialog()
        FileOpen(1, OFD.FileName, OpenMode.Input)
        Dim a
        Input(1, ip) : Input(1, a)
        For i = 1 To a * 3
            Input(1, data(ip, i))
        Next
        Dim xm, xs, ym, ys
        xm = 0 : ym = 0 : xs = data(ip, 1) : ys = data(ip, 2)
        For i = 1 To ip
            For j = 1 To 300
                If IsNothing(data(i, j)) Then
                    Exit For
                Else
                    If j Mod 3 = 1 Then
                        If data(i, j) > xm Then
                            xm = data(i, j)
                        End If
                        If data(i, j) < xs Then
                            xs = data(i, j)
                        End If
                    ElseIf j Mod 3 = 2 Then
                        If data(i, j) > ym Then
                            ym = data(i, j)
                        End If
                        If data(i, j) < ys Then
                            ys = data(i, j)
                        End If
                    End If
                End If
            Next
        Next
        Dim g As Graphics = P1.CreateGraphics
        g.DrawLine(Pens.Black, 30, 30, 30, 430)
        g.DrawLine(Pens.Black, 30, 430, 530, 430)
        Dim rk = Five(xm, 2, 50)
        For i = 0 To rk Step 50
            g.DrawLine(Pens.Black, 30 + CInt(i * 500 / rk), 430, 30 + CInt(i * 500 / rk), 425)
            g.DrawString(i, Button1.Font, Brushes.Black, 25 + CInt(i * 500 / rk), 435)
        Next
        Dim y1 = Five(ys, 2, 10)
        Dim y2 = Five(ym, 1, 10)
        Dim ip2 = 0
        For i = y1 To y2 Step 10
            g.DrawLine(Pens.Black, 30, 434 - CInt(400 * (ip2 / (y2 - y1))), 35, 434 - CInt(400 * (ip2 / (y2 - y1))))
            g.DrawString(i, Button1.Font, Brushes.Black, 8, 433 - CInt(400 * (ip2 / (y2 - y1))))
            ip2 += 10
        Next
        For i = 1 To a * 3 Step 3
            Dim dx = data(ip, i)
            Dim dy = data(ip, i + 1)
            Dim sty = data(ip, i + 2)
            dx = (dx / rk) * 500 + 30
            dy = 430 - ((dy - y1) / (y2 - y1) * 400)
            If sty = 1 Then
                cir(dx, dy)
            Else
                xx(dx, dy)
            End If
        Next
    End Sub
    Function Five(ByVal a As Integer, ByVal b As Integer, ByVal c As Integer)
        Dim k = a Mod c
        If b = 1 Then
            Return a + (c - k)
        Else
            Return a - k
        End If
    End Function
    Sub cir(ByVal x As Integer, ByVal y As Integer)
        Dim g As Graphics = P1.CreateGraphics
        g.DrawEllipse(Pens.Red, x, y, 5, 5)
    End Sub
    Sub xx(ByVal x As Integer, ByVal y As Integer)
        Dim g As Graphics = P1.CreateGraphics
        g.DrawLine(Pens.Blue, x - 2, y, x + 2, y)
        g.DrawLine(Pens.Blue, x, y - 2, x, y + 2)
    End Sub
    Private Sub P1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles P1.Click

    End Sub

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub
End Class
