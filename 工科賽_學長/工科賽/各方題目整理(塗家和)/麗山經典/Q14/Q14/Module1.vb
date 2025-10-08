Module Module1

    Sub Main()
        Dim data = Console.ReadLine()
        While data <> ""
            data = Replace(data, ".", "")
            Dim r() = Split(data, " ")
            For i = 0 To UBound(r)
                Select Case Len(r(i))
                    Case 3
                        r(i) = "3+"
                    Case 4
                        r(i) = "4*"
                    Case 5
                        r(i) = "5?"
                End Select
            Next
            Console.WriteLine(Join(r, " ") & ".")
            data = Console.ReadLine
        End While
    End Sub

End Module
