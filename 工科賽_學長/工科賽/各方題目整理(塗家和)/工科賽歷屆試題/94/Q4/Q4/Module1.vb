Module Module1

    Sub Main()
        Dim data
        While True
            data = Console.ReadLine
            Dim num() = Split(data, " ")
            Dim k() = Split(num(1), "/")
            Console.WriteLine(Math.Round(Val(num(0)) * Val(k(0)) / Val(num(2)) / Val(k(1)), 0))
        End While
    End Sub
End Module