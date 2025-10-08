Module Module1
    Dim p(5, 2)
    Sub Main()
        FileOpen(1, "in1.txt", OpenMode.Input)
        Dim ip, r, x, y, ans(), ip2
        ip = 1 : ip2 = 0
        ReDim ans(ip2)
        While Not EOF(1)
            Input(1, p(ip, 1)) : Input(1, p(ip, 2))
            ip += 1
        End While
        For i = 1 To 5
            For j = i + 1 To 5
                x = (p(i, 1) + p(j, 1)) / 2
                y = (p(i, 2) + p(j, 2)) / 2
                r = Math.Sqrt(((x - p(i, 1)) ^ 2) + ((y - p(i, 2)) ^ 2))
                If check(x, y, r) Then
                    ip2 += 1
                    ReDim Preserve ans(ip2)
                    ans(ip2) = x & " " & y & " " & r
                End If
            Next
        Next
        For i = 1 To 5
            For j = i + 1 To 5
                For s = j + 1 To 5
                    If IsNothing(ks(p(i, 1), p(i, 2), p(j, 1), p(j, 2), p(s, 1), p(s, 2))) = False Then
                        Dim re() = Split(ks(p(i, 1), p(i, 2), p(j, 1), p(j, 2), p(s, 1), p(s, 2)), " ")
                        x = Val(re(0)) : y = Val(re(1))
                        r = Math.Sqrt(((x - p(i, 1)) ^ 2) + ((y - p(i, 2)) ^ 2))
                        If check(x, y, r) Then
                            ip2 += 1
                            ReDim Preserve ans(ip2)
                            ans(ip2) = x & " " & y & " " & r
                        End If
                    End If
                Next
            Next
        Next
        Dim min = 1000000000
        Dim at
        For i = 1 To ip2
            Dim str() = Split(ans(i), " ")
            If Val(str(2)) < min Then
                min = Val(str(2))
                at = i
            End If
        Next
        Dim ar() = Split(ans(at), " ")
        Console.WriteLine("圓心：(" & ar(0) & "," & ar(1) & ")")
        Console.WriteLine("半徑：" & ar(2))
        Console.ReadKey()
    End Sub
    Function ks(ByVal x1 As Double, ByVal y1 As Double, ByVal x2 As Double, ByVal y2 As Double, ByVal x3 As Double, ByVal y3 As Double)
        Dim k1 = (x1 + x2) / 2
        Dim k2 = (y1 + y2) / 2
        Dim k3 = (x2 + x3) / 2
        Dim k4 = (y2 + y3) / 2
        Dim m1 = (k2 - y3) / (k1 - x3)
        Dim m2 = (k4 - y1) / (k3 - x1)
        Dim c1, c2
        If (k1 - x3) <> 0 And (k3 - x1) <> 0 And m1 <> m2 Then
            c1 = m1 * x3 - y3
            c2 = m2 * x1 - y1
            Dim x = (c1 - c2) / (m1 - m2)
            Dim y = m1 * x - c1
            Return x & " " & y
        ElseIf k1 - x3 = 0 And (k3 - x1) <> 0 And m1 <> m2 Then
            c2 = m2 * x1 - y1
            Dim x = x3
            Dim y = m2 * x - c2
            Return x & " " & y
        ElseIf k1 - x3 <> 0 And (k3 - x1) = 0 And m1 <> m2 Then
            c1 = m1 * x3 - y3
            Dim x = x1
            Dim y = m1 * x - c1
            Return x & " " & y
        Else
            Return Nothing
        End If
    End Function
    Function check(ByVal x As Double, ByVal y As Double, ByVal r As Double)
        Dim o As Boolean = True
        For i = 1 To 5
            Dim k = Math.Sqrt(((x - p(i, 1)) ^ 2) + ((y - p(i, 2)) ^ 2))
            If k > r Then
                o = False
                Exit For
            End If
        Next
        Return o
    End Function
End Module
