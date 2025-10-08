Module Module1

    Sub Main()
        While 1
            Dim k = Console.ReadLine()
            Dim r() = Split(k, ",")
            Dim x = Val(r(0))
            Dim y = Val(r(1))
            Dim ans1 = cha1(x, y)
            Dim ans2 = cha2(x, y)
            Dim s1() = Split(ans1, " ")
            Dim s2() = Split(ans2, " ")
            If Math.Abs(Val(s1(1)) - Val(s1(0))) > Math.Abs(Val(s2(1)) - Val(s2(0))) Then
                Console.WriteLine(ans2)
            Else
                Console.WriteLine(ans1)
            End If
        End While
    End Sub
    Function cha1(ByVal x As Double, ByVal y As Double)
        Dim k1 = Math.Sqrt((x ^ 2) + (y ^ 2))
        Dim k2 = Math.Atan(y / x) * 180 / Math.PI
        If x < 0 And y < 0 Then
            k2 -= 180
        ElseIf x < 0 And y > 0 Then
            k2 += 180
        End If
        Return k1 & " " & k2
    End Function
    Function cha2(ByVal r As Double, ByVal th As Double)
        Dim x, y, rs
        rs = th
        th = th * Math.PI / 180
        y = Math.Abs(r * Math.Sin(th))
        x = Math.Abs(r * Math.Cos(th))
        If Fix(x * 10 Mod 10) = 0 And Fix(x * 100 Mod 10) = 0 And Fix(x * 1000 Mod 10) = 0 Then
            x = Fix(x)
        ElseIf Fix(x * 10 Mod 10) = 9 And Fix(x * 100 Mod 10) = 9 And Fix(x * 1000 Mod 10) = 9 Then
            x = Fix(x) + 1
        End If
        If Fix(y * 10 Mod 10) = 0 And Fix(y * 100 Mod 10) = 0 And Fix(y * 1000 Mod 10) = 0 Then
            y = Fix(y)
        ElseIf Fix(y * 10 Mod 10) = 9 And Fix(y * 100 Mod 10) = 9 And Fix(y * 1000 Mod 10) = 9 Then
            y = Fix(y) + 1
        End If
        If rs < -90 Then
            x *= -1
            y *= -1
        ElseIf rs < 0 And rs > -90 Then
            y *= -1
        ElseIf rs > 90 Then
            x *= -1
        End If
        Return x & " " & y
    End Function
End Module
