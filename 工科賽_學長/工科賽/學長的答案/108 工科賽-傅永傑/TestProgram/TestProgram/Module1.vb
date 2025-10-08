Module Module1

    Sub Main()
        Dim Y As Short
        Y = FUN(5)
        Console.WriteLine(Y)
        Console.ReadKey()
    End Sub
    Function FUN(ByVal A As Integer) As Integer
        If A <= 1 Then FUN = 1 Else FUN = FUN(A - 1) + FUN(A - 2)
    End Function
End Module
