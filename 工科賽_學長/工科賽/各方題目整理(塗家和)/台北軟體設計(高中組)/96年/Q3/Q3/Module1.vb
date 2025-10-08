Imports System.Numerics
Module Module1

    Sub Main()
        Dim ds = Console.ReadLine
        While ds <> ""
            Select Case ds
                Case "prog1"
                    Console.Write("請輸入連續正整數，以-1結束，代表一有理數(例如5 1 2 3 -1)：")
                    Dim k = Console.ReadLine
                    Dim r() = Split(k, " ") : ReDim Preserve r(UBound(r) - 1)
                    Console.WriteLine(No1(r) & "=[" & Join(r, ".") & "]")
                Case "prog2"
                    Console.Write("請輸入兩個正整數：")
                    Dim k = Console.ReadLine
                    Dim r() = Split(k, " ")
                    Dim p As ArrayList = No2(Val(r(0)), Val(r(1)))
                    Dim w = Val(r(0)) & "/" & Val(r(1)) & "=[" & p(0) & ";"
                    p.Remove(p(0))
                    w &= Join(p.ToArray, ".") & "]"
                    Console.WriteLine(w)
                Case "prog3"

                    Console.Write("請輸入兩個正整數：")
                    Dim k = Console.ReadLine
                    Dim r() = Split(k, " ")
                    Dim p As ArrayList = No2(Fix(Val(r(0)) * Math.PI * 1000000), 1000000)
                    Dim ps() = Split(No1(p.ToArray), "/")
                    Console.WriteLine(k(0) & "Π" & "大約是[" & Join(p.ToArray, ".") & "]  誤差為" & Val(r(0)) * Math.PI - (ps(0) / ps(1)))
                Case "prog4"
                    Console.WriteLine("請輸入一個正整數：")
                    Dim k = Val(Console.ReadLine)
                    Dim p = k ^ (1 / 2)
                    Dim t As ArrayList = No2(Fix(p * 1000000000), 1000000000)
                    Dim rrr(10)
                    rrr(0) = t(0)
                    Dim rt = t(0) & ";"
                    For i = 1 To 10
                        rt &= (t(i) & ".")
                        rrr(i) = t(i)
                    Next
                    Dim g = No1(rrr)
                    rt = Mid(rt, 1, Len(rt) - 1)
                    Console.WriteLine(k & "^(1/2)" & "大約是[" & rt & "]" & "亦即" & g)
            End Select


            ds = Console.ReadLine
        End While
    End Sub
    Function No1(ByVal r() As Object)
        Dim np, nc As BigInteger
        np = Val(r(UBound(r)))
        nc = 1
        For i = UBound(r) - 1 To 0 Step -1
            nc += (Val(r(i)) * np)
            Dim k = nc
            nc = np
            np = k
        Next
        Dim gcd = BigInteger.GreatestCommonDivisor(np, nc)
        np /= gcd
        np /= gcd
        Return np.ToString & "/" & nc.ToString
    End Function
    Function No2(ByVal a As Integer, ByVal b As Integer)
        Dim arr As ArrayList = New ArrayList
        Dim k = Fix(a / b)
        arr.Add(k)
        a -= (b * k)
        While a <> 1 And b <> 1 And a <> 0 And b <> 0
            If a > b Then
                k = Fix(a / b)
                arr.Add(k)
                a -= (b * k)
            Else
                k = Fix(b / a)
                arr.Add(k)
                b -= (a * k)
            End If
        End While
        If a <> 1 And a <> 0 And b <> 0 Then
            arr.Add(a)
        ElseIf b <> 1 And a <> 0 And b <> 0 Then
            arr.Add(b)
        End If
        Return arr
    End Function
End Module
