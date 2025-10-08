Module Module1
    Dim ans(), ip, visit(), rst, t()
    Sub Main()
        While 1
            Dim k() = Split(Console.ReadLine, " ")
            ReDim t(Len(k(0)))
            ReDim visit(Len(k(0)))
            ip = 1
            rst = 0
            ReDim ans(ip)
            For i = 0 To Len(k(0)) - 1
                t(i + 1) = k(0)(i)
            Next
            For i = 1 To UBound(t)
                For j = i + 1 To UBound(t)
                    If t(i) > t(j) Then
                        Dim a = t(i)
                        t(i) = t(j)
                        t(j) = a
                    End If
                Next
            Next
            Call creat()
            For i = 1 To UBound(ans) - 1
                For j = i + 1 To UBound(ans) - 1
                    If ans(i) = ans(j) Then
                        ans(j) = Nothing
                    End If
                Next
            Next
            For j = 1 To UBound(ans) - 1
                For i = 1 To UBound(ans) - 1
                    If ans(i) = Nothing Then
                        ans(i) = ans(i + 1)
                        ans(i + 1) = Nothing
                    End If
                Next
            Next
            For i = 1 To UBound(ans) - 1
                If ans(i) <> Nothing Then
                    Console.WriteLine("(" & i & ")" & ans(i))
                End If
            Next
            Console.WriteLine(ans(Val(k(1))))
        End While
    End Sub
    Sub creat()
        If rst = UBound(visit) Then
            If Len(ans(ip)) < UBound(visit) Then
                ans(ip) = Left(ans(ip - 1), UBound(visit) - Len(ans(ip))) & ans(ip)
            End If
            ip += 1
            ReDim Preserve ans(ip)
        Else
            For i = 1 To UBound(visit)
                If visit(i) = Nothing Then
                    visit(i) = 1
                    ans(ip) &= t(i)
                    rst += 1
                    Call creat()
                    rst -= 1
                    visit(i) = Nothing
                End If
            Next
        End If
    End Sub
End Module
