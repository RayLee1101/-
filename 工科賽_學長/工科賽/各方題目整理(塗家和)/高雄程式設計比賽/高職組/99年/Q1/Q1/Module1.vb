Module Module1

    Sub Main()
        While 1
            Dim n = Val(Console.ReadLine)
            For ss = 1 To n
                Dim data() = Split(Replace(Console.ReadLine, "  ", " "), " ")
                Dim k = data(0) & data(1) & data(2) & data(3)
                Dim a = 0
                For i = 1 To Len(k)
                    If i Mod 2 = 1 Then
                        a += (Val(Mid(k, i, 1)) * 1)
                    Else
                        a += (Val(Mid(k, i, 1)) * 3)
                    End If
                Next
                If 10 - (a Mod 10) = Val(data(4)) Then
                    Console.WriteLine("The ISBN is correct")
                Else
                    Console.WriteLine("The ISBN is wrong")
                End If
            Next
        End While
    End Sub

End Module
