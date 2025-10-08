Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        FileOpen(1, "test3.txt", OpenMode.Input)
        FileOpen(2, "result3.txt", OpenMode.Output)
        Dim a, b(10), c(10), c1(10), d, f, ans, w
        Input(1, a)
        For i = 1 To a
            Input(1, b(i)) : Input(1, c(i))
            c1(i) = c(i)
        Next
        For i = 1 To a - 1
            c1(i + 1) = GCD(c1(i), c1(i + 1))
        Next
        For i = 1 To a
            d += b(i) * (c1(a) / c(i))
        Next
        f = Fix(d / c1(a))
        ans = f
        d -= f * c1(a)
        f = BCD(d, c1(a))
        d /= f
        c1(a) /= f
        w = w & ans & " " & d & " " & c1(a)
        Print(2, w)
    End Sub
    Function GCD(ByVal a, b)
        Dim c, x, y
        x = a : y = b
        While 1
            If a > b Then
                c = Fix(a / b)
                a -= b * c
            Else
                c = Fix(b / a)
                b -= a * c
            End If
            If a = 0 Then
                Return (x * y) / b
            ElseIf b = 0
                Return (x * y) / a
            End If
        End While
    End Function
    Function BCD(ByVal a, b)
        Dim c, x, y
        x = a : y = b
        While 1
            If a > b Then
                c = Fix(a / b)
                a -= b * c
            Else
                c = Fix(b / a)
                b -= a * c
            End If
            If a = 0 Then
                Return b
            ElseIf b = 0
                Return a
            End If
        End While
    End Function
End Class
