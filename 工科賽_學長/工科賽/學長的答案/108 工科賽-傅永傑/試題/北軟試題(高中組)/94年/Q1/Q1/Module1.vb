Module Module1

    Sub Main()
        While 1
            Dim a = Val(Console.ReadLine)
            Dim sum = 0
            For i = 1 To a
                Dim x, y As Double : Dim k : Dim k2
                x = (Rnd() * 2)
                y = (Rnd() * 1)
                k = Rnd() : k2 = Rnd()
                If k > 0.5 Then
                    x = x * (-1)
                End If
                If k2 > 0.5 Then
                    y = y * (-1)
                End If
                If x / 4 + y <= 1 Then
                    sum += 1
                End If
            Next
            Console.WriteLine(Math.Round(sum / a, 5) * 8)
        End While
    End Sub
End Module
