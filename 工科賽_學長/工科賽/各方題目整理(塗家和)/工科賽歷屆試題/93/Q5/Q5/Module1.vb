Module Module1

    Sub Main()
        While 1
            Dim k() = Split(Console.ReadLine, " ")
            Dim f = Val(k(0)) : Dim time = Val(k(1))
            Dim money = 0
            If f = 1 Then
                money = 600
                money += (time * 5)
            ElseIf f = 2 Then
                money = -200
                money += (time * 9)
                If money < 200 Then
                    money = 200
                End If
            Else
                money = -66
                time -= 5
                If time > 5 Then
                    money += (time * 12)
                End If
                If money < 66 Then
                    money = 66
                End If
            End If
            Console.WriteLine(money)
        End While
    End Sub

End Module
