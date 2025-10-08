Module Module1

    Sub Main()
        FileOpen(1, "in1.txt", OpenMode.Input)

    End Sub
    Function poin(ByVal x1 As Double, ByVal y1 As Double, ByVal x2 As Double, ByVal y2 As Double, ByVal x3 As Double, ByVal y3 As Double, ByVal x4 As Double, ByVal y4 As Double)
        Dim m1 = (x2 - x1) / (y2 - y1)
        Dim m2 = (x4 - x3) / (y4 - y3)
        If m1 = m2 Then
            Return "0"
        Else
            Dim c1 = m1 * x1 - y1
            Dim c2 = m2 * x3 - y3
            Dim x = (c1 - c2) / (m1 - m2)
            Dim y = m1 * x - c1
            If x >= Math.Min(x1, x2) And x <= Math.Max(x1, x2) And y >= Math.Min(y1, y2) And y <= Math.Max(y1, y2) Then
                Return x & " " & y
            Else
                Return "0"
            End If
        End If
    End Function
End Module
