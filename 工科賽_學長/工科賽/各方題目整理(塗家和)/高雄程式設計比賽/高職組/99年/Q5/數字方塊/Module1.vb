Module Module1

    Sub Main()
        While 1
            Dim n = Val(Console.ReadLine())
            For s = 1 To n
                Dim k = Val(Console.ReadLine)
                Dim ans(k, k * 2)
                For i = 0 To k
                    Dim ip = 0 : Dim dip = 1
                    For j = 0 To k * 2
                        If ip <= i Then
                            ans(i, j) = ip
                        Else
                            ans(i, j) = " "
                        End If
                        If ip >= k Then
                            dip = -1
                        End If
                        ip += dip
                    Next
                Next
                For i = 0 To k
                    For j = 0 To k * 2
                        Console.Write(ans(i, j))
                    Next
                    Console.Write(vbNewLine)
                Next
                For i = k - 1 To 0 Step -1
                    For j = 0 To k * 2
                        Console.Write(ans(i, j))
                    Next
                    Console.Write(vbNewLine)
                Next
            Next
        End While
    End Sub

End Module
