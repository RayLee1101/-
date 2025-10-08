Module Module1

    Sub Main()
        Dim w = ""
        For i = 1 To 10000
            If i Mod 3 = 2 And i Mod 7 = 2 And i Mod 9 = 2 Then
                w = w & i & " "
            End If
        Next
        Console.Write(w)
        Console.ReadKey()
    End Sub

End Module
