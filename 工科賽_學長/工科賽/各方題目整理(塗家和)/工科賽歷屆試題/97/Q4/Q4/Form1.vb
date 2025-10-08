Public Class Form1
    Dim p(0) As Point
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim k = Val(T1.Text)
        Dim x2, xy, x, y, m, xb, yb, b
        For i = 1 To k * 2
            Dim r = Fix(i / 2 + 0.5)
            ReDim Preserve p(r)
            If i Mod 2 = 0 Then
                p(r).Y = InputBox("請輸入第" & r & "點的y座標", "輸入") - 1
                xy += (p(r).X * p(r).Y)
                x += p(r).X : y += p(r).Y
                x2 += (p(r).X ^ 2)
            Else
                p(r).X = InputBox("請輸入第" & r & "點的x座標", "輸入") - 1
            End If
        Next
        Dim t
        t = t & "線性回歸﹝Linear Regression﹞" & vbNewLine & "利用最小平方法讓一條線來逼近一些點" & vbNewLine & "請輸入資總比數:" & k & vbNewLine
        For i = 1 To UBound(p)
            t = t & "請輸入每一點資料的x，y座標[x,y]: [" & p(i).X + 1 & "," & p(i).Y + 1 & "]" & vbNewLine
        Next
        xb = x / k : yb = y / k
        m = (xy - (x * yb)) / (x2 - (x * xb))
        b = yb - (m * xb)
        t = t & "最小平方直線的回歸係數:" & vbNewLine
        t = t & "   斜率(m)   =   " & m & vbNewLine
        t = t & "   截距(b)   =   " & b & vbNewLine
        t = t & "   總資料點數   =   " & k
        T2.Text = t
        Dim graph As Graphics = P1.CreateGraphics
        graph.Clear(Color.White)
        For i = 10 To 360 Step 50
            If i <> 10 And i <> 360 Then
                For j = 10 To 350 Step 10
                    graph.DrawLine(Pens.Black, i, j, i, j + 5)
                    graph.DrawLine(Pens.Black, j, i, j + 5, i)
                Next
            Else
                graph.DrawLine(Pens.Black, i, 10, i, 360)
                graph.DrawLine(Pens.Black, 10, i, 360, i)
            End If
            graph.DrawString((i - 10) / 50 + 1, Me.Font, Brushes.Black, i - 2, 365)
            graph.DrawString((i - 10) / 50 + 1, Me.Font, Brushes.Black, 1, 365 - i)
        Next
        For i = 1 To UBound(p)
            graph.DrawEllipse(Pens.Blue, p(i).X * 50 + 6, 360 - p(i).Y * 50 - 5, 8, 8)
        Next
        Dim max = 7
        Dim gx = CInt((max - b) / m)
        graph.DrawLine(Pens.Red, CInt(b * 50) + 8, 360, CInt(gx * 50) + 8, 10)
    End Sub

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub
End Class
