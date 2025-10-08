Module Module1

    Sub Main()
        While True
            Dim k() = Split(Console.ReadLine, ",")
            Dim ans = 0
            For i = 0 To UBound(k)
                If k(i) = 0 Then
                    Exit For
                Else
                    If ans = 0 Then
                        ans = 1
                    End If
                    ans *= Val(k(i))
                End If
            Next
            Console.WriteLine(ans)
        End While
    End Sub

End Module
