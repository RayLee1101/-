Module Module1

    Sub Main()
        Dim code(9)
        Dim data = Console.ReadLine
        For i = 0 To Len(data) - 1
            code(Val(data(i))) = 1
        Next
        Dim k = Console.ReadLine
        While k <> ""
            If check(k) Then
                Dim A = 0 : Dim B = 0
                For i = 0 To Len(k) - 1
                    If code(Val(k(i))) = 1 Then
                        B += 1
                    End If
                    If data(i) = k(i) Then
                        A += 1 : B -= 1
                    End If
                Next
                If A = 4 Then
                    Console.WriteLine("BINGO")
                Else
                    Console.WriteLine(A & "A" & B & "B")
                End If
            Else
                Console.WriteLine("Error")
            End If
            k = Console.ReadLine
        End While
    End Sub
    Private Function check(ByVal s As String)
        For i = 0 To Len(s) - 1
            For j = i + 1 To Len(s) - 1
                If s(i) = s(j) Then
                    Return False
                End If
            Next
        Next
        Return True
    End Function
End Module
