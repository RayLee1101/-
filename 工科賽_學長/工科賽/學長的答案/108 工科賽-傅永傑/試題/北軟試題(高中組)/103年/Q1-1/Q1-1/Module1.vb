Module Module1

    Sub Main()
        While True
            Dim p() = Split(Console.ReadLine(), " ")
            Dim n = Val(p(0)) : Dim d = Val(p(1))
            Dim s1 = p(2) : Dim s2 = p(3)
            Dim w
            w = w & s1 & " "
            While s1 <> s2
                For i = 0 To Len(s1) - 1
                    If s1(i) <> s2(i) Then
                        If Val(s1(i)) > Val(s2(i)) Then
                            s1 = Mid(s1, 1, i) & (Val(s1(i)) - 1) & Mid(s1, i + 2, Len(s1) - i - 1)
                        Else
                            s1 = Mid(s1, 1, i) & (Val(s1(i)) + 1) & Mid(s1, i + 2, Len(s1) - i - 1)
                        End If
                        Exit For
                    End If
                Next
                w = w & s1 & " "
            End While
            Console.WriteLine(w)
        End While

    End Sub

End Module
