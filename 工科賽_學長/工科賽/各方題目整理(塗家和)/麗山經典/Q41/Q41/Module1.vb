Imports System.Numerics
Module Module1

    Sub Main()
        Dim k1 = Console.ReadLine
        While k1 <> ""
            Dim k2 = Console.ReadLine
            Dim a As BigInteger = Nothing
            Dim b As BigInteger = Nothing
            BigInteger.TryParse(k1, a)
            BigInteger.TryParse(k2, b)
            Console.WriteLine((a - b).ToString)
            k1 = Console.ReadLine
        End While
    End Sub

End Module
