Module Module1

    Sub Main()
        While True
            Dim k = Console.ReadLine
            Dim p = 0
            For i = 0 To Len(k) - 1
                p += Val(k(i))
            Next
            If p Mod 9 = 0 Then
                Console.WriteLine("是")
            Else
                Console.WriteLine("不是")
            End If
        End While
    End Sub

End Module
