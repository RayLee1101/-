Module Module1
    Dim k(122)
    Sub Main()
        While 1
            ReDim k(122)
            Dim w = ""
            Dim data = Console.ReadLine()
            For i = 0 To Len(data) - 1
                k(Asc(data(i))) += 1
            Next
            For i = 0 To 122
                If k(i) <> 0 Then
                    w = w & Chr(34) & Chr(i) & Chr(34) & "=" & k(i) & ";"
                End If
            Next
            Console.WriteLine(w)
        End While
    End Sub

End Module
