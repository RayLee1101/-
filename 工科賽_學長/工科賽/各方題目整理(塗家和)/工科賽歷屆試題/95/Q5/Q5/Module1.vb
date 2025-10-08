Module Module1

    Sub Main()
        While 1
            Dim data = Console.ReadLine()
            Dim k() = Split(data, " ")
            Dim w, e
            Select Case Val(k(0))
                Case Is < 50
                    w = 1
                Case Is < 100
                    w = 2
                Case Else
                    w = 3
            End Select
            Select Case Val(k(1))
                Case Is < 100
                    e = 1
                Case Is < 200
                    e = 2
                Case Else
                    e = 3
            End Select
            Dim ans
            If w = 1 And e = 1 Then
                ans = (Val(k(0)) + Val(k(1))) / 2 * 0.6
            ElseIf (w = 1 And e = 2) Or (w = 2 And e = 1) Then
                ans = (Val(k(0)) + Val(k(1))) / 2 * 0.8
            ElseIf w = 3 And e = 3 Then
                ans = (Val(k(0)) + Val(k(1))) / 2 * 1.4
            ElseIf (w = 3 And e = 2) Or (w = 2 And e = 3) Then
                ans = (Val(k(0)) + Val(k(1))) / 2 * 1.2
            Else
                ans = (Val(k(0)) + Val(k(1))) / 2
            End If
            Console.Write(ans * 5 & vbNewLine)
        End While
    End Sub

End Module
