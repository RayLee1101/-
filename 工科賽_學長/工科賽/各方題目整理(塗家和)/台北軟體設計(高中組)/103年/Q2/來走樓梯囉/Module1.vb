Imports System.Numerics
Module Module1
    Dim code(1000) As BigInteger
    Dim all, r()
    Sub Main()
        While 1
            For i = 0 To 1000
                code(i) = 0
            Next
            code(1) = 1 : code(0) = 1
            Dim m, n
            Console.WriteLine("請輸入一共有多少階樓梯：")
            m = Val(Console.ReadLine) : all = m
            Console.WriteLine("請輸入你一次最多可以走多少階樓梯：")
            n = Val(Console.ReadLine)
            Console.WriteLine("有哪些階層是嚴重損壞導致無法使用的嗎?(N個 n1 n2 n3 ...)")
            r = Split(Console.ReadLine, " ")
            r(0) = "-1"
            Console.WriteLine("你一共有" & walk(m, n).ToString & "種走法" & vbNewLine)
        End While
    End Sub
    Function walk(ByVal n As Integer, ByVal m As Integer)
        Dim ans As BigInteger = 0
        If n >= 0 Then
            If code(n) <> 0 Then
                ans = code(n)
            ElseIf n > 1 Then
                Dim o As Boolean = False
                For i = 1 To m
                    If check(all - (n - i)) Then
                        ans += walk(n - i, m)
                    Else
                        o = True
                    End If
                Next
                If o = False Then
                    code(n) = ans
                End If
            End If
        End If
        Return ans
    End Function
    Function check(ByVal a As Integer)
        For i = 0 To UBound(r)
            If (all - a) = Val(r(i)) Then
                Return False
            End If
        Next
        Return True
    End Function
End Module
