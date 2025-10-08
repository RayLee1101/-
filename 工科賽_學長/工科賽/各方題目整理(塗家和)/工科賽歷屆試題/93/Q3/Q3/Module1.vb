Module Module1

    Sub Main()

        While 1
            Dim p(4), d(4, 2)
            Dim m1, m2 As Double
            Console.Write("A(X1,Y1)=") : p(1) = Split(Console.ReadLine(), " ")
            Console.Write("B(X1,Y1)=") : p(2) = Split(Console.ReadLine(), " ")
            Console.Write("C(X1,Y1)=") : p(3) = Split(Console.ReadLine(), " ")
            Console.Write("D(X1,Y1)=") : p(4) = Split(Console.ReadLine(), " ")
            For i = 1 To 4
                d(i, 1) = Val(p(i)(0))
                d(i, 2) = Val(p(i)(1))
            Next
            If d(2, 1) - d(1, 1) = 0 Then
                m1 = 999
            Else
                m1 = (d(2, 2) - d(1, 2)) / (d(2, 1) - d(1, 1))
            End If
            If (d(4, 1) - d(3, 1)) = 0 Then
                m2 = 999
            Else
                m2 = (d(4, 2) - d(3, 2)) / (d(4, 1) - d(3, 1))
            End If
            If m1 = m2 Then
                Console.WriteLine("線無交叉.")
            Else
                Dim x, y
                If m1 <> 999 And m2 <> 999 Then
                    x = (d(1, 1) * m1 - d(3, 1) * m2 - d(1, 2) + d(3, 2)) / (m1 - m2)
                    y = (x - d(1, 1)) * m1 + d(1, 2)
                Else
                    If m1 = 999 Then
                        x = d(1, 1)
                        y = (x - d(3, 1)) * m2 + d(3, 2)
                    ElseIf m2 = 999 Then
                        x = d(3, 1)
                        y = (x - d(1, 1)) * m1 + d(1, 2)
                    End If
                End If
                If ((x <= d(1, 1) And x >= d(2, 1)) Or (x >= d(1, 1) And x <= d(2, 1))) And ((y <= d(1, 2) And y >= d(2, 2)) Or (y >= d(1, 2) And y <= d(2, 2))) Then
                    Console.WriteLine("線有交叉.")
                Else
                    Console.WriteLine("線無交叉.")
                End If
            End If
        End While
    End Sub

End Module
