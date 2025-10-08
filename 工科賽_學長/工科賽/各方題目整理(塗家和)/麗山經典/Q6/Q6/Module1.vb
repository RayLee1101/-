Module Module1

    Sub Main()
        Dim Data = Console.ReadLine()
        Dim C = 2.71828 ^ (-0.693)
        Dim H = 29
        While Data <> ""
            Dim r() = Split(Data, ",")
            Dim G = Val(r(0))
            Dim Y = Val(r(1))
            Console.WriteLine(Math.Round(G * (C ^ (Y / H)), 4))
            Data = Console.ReadLine
            Dim r2() = Split(Data, ",")
            G = Val(r2(0))
            Y = Val(r2(1))
            Console.WriteLine(Math.Round(G / (C ^ (Y / H)), 4))
            Data = Console.ReadLine
        End While
    End Sub

End Module
