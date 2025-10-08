Module Module1

    Sub Main()
        Dim k = Console.ReadLine
        While k <> ""
            k = Val(k)
            Dim kt = Val(k)
            Dim t As Double = 0
            Dim os As Long = 1
            Dim opt = Math.Sign(kt) : k = Math.Abs(kt)
            While (k - (t ^ 7)) > 0
                t += (1 / os)
                If (k - (t ^ 7)) < 0 Then
                    t -= (1 / os)
                    os *= 10
                End If
                If os = 100000000 Then
                    Exit While
                End If
            End While
            Console.WriteLine(Format(t * opt, "0.000000"))
            k = Console.ReadLine
        End While
    End Sub

End Module
