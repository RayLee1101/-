Module Module1

    Sub Main()
        Dim Ro, Cl, Tb, Rb, Cb, R, C, W
        Ro = 350 : Cl = 0.2 : Tb = 350 : Rb = 350 : Cb = 0.04
        While 1
            Dim k() = Split(Console.ReadLine, " ")
            W = k(0)
            R = k(1)
            C = Val(k(2))
            If W = 0 Then
                Console.WriteLine((Ro + R) * (C + Cl) & "ps")
            Else
                Console.WriteLine((Ro + (R / 2)) * ((C / 2) + (W * Cb)) + Tb + (((Rb / W) + (R / 2)) * (C / 2 + Cl)) & "ps")
            End If
        End While
    End Sub

End Module
