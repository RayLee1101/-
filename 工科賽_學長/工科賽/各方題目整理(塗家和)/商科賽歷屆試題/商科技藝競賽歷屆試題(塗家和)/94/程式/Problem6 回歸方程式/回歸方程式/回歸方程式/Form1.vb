Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        FileOpen(1, "test6.txt", OpenMode.Input)
        FileOpen(2, "result6.txt", OpenMode.Output)
        Dim a, b, c, k1, k2, k3, k4, k5, G, w
        Dim X(10), Y(10)
        Input(1, a)
        For i = 1 To a
            Input(1, X(i)) : Input(1, Y(i))
            k2 += X(i) : k3 += Y(i)
        Next
        For i = 1 To a
            k1 += X(i) * Y(i)
            k4 += X(i) * X(i)
        Next
        k1 *= a
        k4 *= a
        k5 = k2 * k2
        b = (k1 - (k2 * k3)) / (k4 - k5)
        For i = 1 To a
            G += Y(i) - (b * X(i))
        Next
        G /= a
        G = Fix(G * 1000 + 0.5) / 1000
        b = Fix(b * 1000 + 0.5) / 1000
        w = "Y=" & G & "+" & b & "Y"
        Print(2, w)
    End Sub
End Class
