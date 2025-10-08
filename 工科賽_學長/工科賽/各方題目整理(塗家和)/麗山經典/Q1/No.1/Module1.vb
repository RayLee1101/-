Module Module1

    Sub Main()
        While True
            Dim a = Console.ReadLine
            Dim b = Val(Console.ReadLine)
            Dim p As Double = 1 : Dim k As Double = 1
            If Val(Mid(a, 1, 2)) >= 18 Or Val(Mid(a, 1, 2)) < 8 Then
                p = 0.5
            End If
            If b >= 60 Then
                k = 0.85
            End If
            Dim t = b / 5
            If Fix(t) < t Then
                t = Fix(t) + 1
            End If
            Dim ans = t * 1.7 * p * k * 1.04
            Console.WriteLine(ans)
        End While
    End Sub

End Module
