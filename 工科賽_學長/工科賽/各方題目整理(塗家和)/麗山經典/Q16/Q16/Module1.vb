Module Module1

    Sub Main()
        Dim level(9) : Dim ans() : Dim ip = 0
        level(0) = 1
        For i = 1 To 9
            level(i) = i * level(i - 1)
        Next
        For i = 1 To 50000
            Dim k = Str(i)
            k = Mid(k, 2, Len(k) - 1)
            Dim p = 0
            For j = 0 To Len(k) - 1
                p += level(Val(k(j)))
            Next
            If p = i Then
                ip += 1
                ReDim Preserve ans(ip)
                ans(ip) = i
            End If
        Next
        For i = 1 To ip
            Console.Write(ans(i) & " ")
        Next
        Console.ReadKey()
    End Sub
End Module
