Module Module1

    Sub Main()
        While True
            Dim r, n
            Console.Write("請輸入徑向距離(r)=")
            r = Val(Console.ReadLine())
            Console.Write("請輸入徑向多項式的次數(n)=")
            n = Val(Console.ReadLine())
            Dim m = 0
            While Math.Abs(m) <= n
                If (n - Math.Abs(m)) Mod 2 = 0 Then
                    Dim ans As Double = 0
                    For s = 0 To (n - Math.Abs(m)) / 2
                        Dim a1 = Level(n - s) '*
                        Dim a2 = Level(s) '/
                        Dim a3 = Level(((n + Math.Abs(m)) / 2) - s) '/
                        Dim a4 = Level(((n - Math.Abs(m)) / 2) - s) '/
                        Dim a5 = r ^ (n - (2 * s)) '*
                        Dim a6 = (-1) ^ s '*
                        ans += (a1 * a5 * a6) / (a2 * a3 * a4)
                    Next
                    Console.WriteLine("計算徑向多項式(radial polynomials)...,r = " & r & ", n = " & n & " ,m = " & m)
                    Console.WriteLine("所求之徑向多項式為 = " & ans)
                End If
                m += 1
            End While
        End While
    End Sub
    Function Level(ByVal a As Integer)
            Dim k = 1
            For i = 2 To a
                k *= i
            Next
            Return k
    End Function
End Module
