Module Module1

    Sub Main()
        Dim data, w, t
        While True
            t = 0
            w = ""
            data = Console.ReadLine
            Dim k() = Split(data, " ")
            While k(0) > 0
                w = w & k(0) & " "
                k(0) = Fix(k(0) / 2 - (k(1) / 5))
                t += 1
            End While
            w = w & "0 "
            Console.WriteLine(w & t - 1)
        End While
    End Sub

End Module
