Module Module1
    Dim cash()
    Sub Main()
        While 1
            Dim n = Val(Console.ReadLine)
            ReDim cash(n - 1)
            For i = 0 To n - 1
                cash(i) = Val(Console.ReadLine)
            Next
            Dim k = Val(Console.ReadLine)
            Dim ployee(k)
            For i = 1 To k
                ployee(i) = Val(Console.ReadLine)
            Next
            Dim B = Val(Console.ReadLine) : Dim BB = B
            Dim R = -1
            While B > 0
                R += 1
                B = BB
                Dim nc(n - 1)
                For i = 0 To n - 1
                    nc(i) = check(i - R, i + R, i)
                Next
                For i = 1 To k
                    B -= nc(ployee(i))
                Next
                If R > (n / 2) Then
                    Exit While
                End If
            End While
            Console.WriteLine(R - 1)
        End While
    End Sub
    Function check(ByVal a As Integer, ByVal b As Integer, ByVal Rs As Integer)
        Dim ans = 0
        If a < 0 Then
            a += UBound(cash) + 1
        End If
        If b > UBound(cash) Then
            b -= UBound(cash) - 1
        End If
        If a > b Then
            For i = 0 To b
                ans = Math.Max(ans, cash(i))
            Next
            For i = a To UBound(cash)
                ans = Math.Max(ans, cash(i))
            Next
        Else
            For i = a To b
                ans = Math.Max(ans, cash(i))
            Next
        End If
        Return ans
    End Function
End Module
