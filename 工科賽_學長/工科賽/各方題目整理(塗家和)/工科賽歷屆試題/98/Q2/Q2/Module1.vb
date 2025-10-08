Module Module1
    Dim Data(10)
    Sub Main()
        Dim a
        Data(1) = "1"
        For i = 2 To 10
            Dim count(9)
            For j = 0 To Len(Data(i - 1)) - 1
                count(Val(Data(i - 1)(j))) += 1
            Next
            For j = 9 To 1 Step -1
                If count(j) <> 0 Then
                    Data(i) = Data(i) & count(j) & j
                End If
            Next
        Next
        While 1
            a = Console.ReadLine
            a = Val(a)
            Console.WriteLine(Data(a))
        End While
    End Sub

End Module
