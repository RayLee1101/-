Imports System.Numerics
Module Module1
    Sub Main()
        Dim k1 = Console.ReadLine
        While k1 <> ""
            Dim k2 = Console.ReadLine
            Dim a, b As BigInteger
            Dim rpt1, rpt2 : rpt1 = InStr(k1, ".") : rpt2 = InStr(k2, ".")
            Dim p As BigInteger
            BigInteger.TryParse(1 & StrDup(100, "0"), p)
            BigInteger.TryParse(Replace(k1, ".", ""), a)
            BigInteger.TryParse(Replace(k2, ".", ""), b)
            Dim s = BigInteger.Divide(a * p, b).ToString
            Dim ans = ""
            If rpt1 = 0 Then
                rpt1 = Len(k1)
            End If
            If rpt2 = 0 Then
                rpt2 = Len(k2)
            End If
            Dim o = Len(s)
            Dim c = Len(s) - 100 - (Len(k1) - rpt1) + (Len(k2) - rpt2)
            If c < 0 Then
                s = StrDup(Math.Abs(c) + 1, "0") & s
                c = 1
            End If
            If Mid(s, 1, c) <> Nothing And Mid(s, 1, c) <> "-" Then
                ans = Mid(s, 1, c) & "."
            ElseIf Mid(s, 1, c) = Nothing Then
                ans = "0."
            Else
                ans = "-0."
            End If
            For i = 1 To Len(s) - c - 1
                If Mid(s, c + 1, i) = Mid(s, c + 1 + i, i) Then
                    o = i
                    Exit For
                End If
            Next
            If Mid(s, c + 1, o) <> "0" Then
                ans = ans & Mid(s, c + 1, o * 2)
                Dim tq = 0
                For i = Len(ans) - 1 To 0 Step -1
                    If ans(i) <> "0" Then
                        tq = i + 1
                        Exit For
                    End If
                Next
                ans = Mid(ans, 1, tq)
            Else
                ans = Replace(ans, ".", "")
            End If
            Console.WriteLine(ans)
            k1 = Console.ReadLine
        End While
    End Sub
End Module