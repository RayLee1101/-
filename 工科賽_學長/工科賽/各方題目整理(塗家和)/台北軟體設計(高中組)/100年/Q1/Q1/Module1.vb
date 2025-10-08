Module Module1
    Dim o(15) As Boolean
    Dim ans(), ip, sk(), m
    Sub Main()
        Dim k = Console.ReadLine
        ip = 1
        ReDim ans(ip)
        For i = 1 To 15
            o(i) = False
        Next
        While k <> ""
            Dim n = Val(k)
            m = Val(Console.ReadLine)
            ReDim sk(m)
            For i = 1 To m
                Dim r() = Split(Console.ReadLine, " ")
                sk(i) = r(0) & r(1)
            Next
            Call creat(n)
            Call check()
            For i = 1 To 15
                o(i) = False
            Next
            ip = 1
            k = Console.ReadLine
        End While
    End Sub
    Sub creat(ByVal a As Integer)
        For i = 1 To a
            If o(i) = False Then
                ans(ip) = ans(ip) & Chr(i + Asc("A") - 1)
                o(i) = True
                Call creat(a)
                o(i) = False
            End If
        Next
        If Len(ans(ip)) = a Then
            ip += 1
            ReDim Preserve ans(ip)
        ElseIf ans(ip) <> Nothing Then
            ans(ip) = Mid(ans(ip - 1), 1, a - Len(ans(ip))) & ans(ip)
            ip += 1
            ReDim Preserve ans(ip)
        End If
    End Sub
    Sub check()
        For i = 1 To ip - 1
            For j = 1 To m
                For k = 1 To Len(ans(i)) - 1
                    Dim s = Mid(ans(i), k, 2)
                    If s = sk(j) Or s = StrReverse(sk(j)) Then
                        ans(i) = Nothing
                        Exit For
                    End If
                Next
                If ans(i) = Nothing Then
                    Exit For
                End If
            Next
            If ans(i) <> Nothing Then
                Console.WriteLine(ans(i))
                Exit For
            ElseIf ans(i) = Nothing And i = ip - 1 Then
                Console.WriteLine("No Solution")
            End If
        Next
    End Sub
End Module
