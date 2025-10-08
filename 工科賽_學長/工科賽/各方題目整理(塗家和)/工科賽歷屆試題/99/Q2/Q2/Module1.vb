Module Module1
    Dim ans, n
    Dim sk As Integer = 1
    Sub Main()
        While sk = 1
            n = Console.ReadLine()
            n = Val(n)
            For i = 1 To n
                Dim Data(n), k, p, r, s
                p = 0 : k = 0 : Data(1) = 1 : r = 0 : s = 1
                While p = 0
                    If Data(s) = 0 Then
                        k += 1
                    End If
                    If k = i Then
                        Data(s) = 1
                        k = 0
                        r += 1
                    End If
                    If r = n - 2 Then
                        Exit While
                    End If
                    If s = n Then
                        s = 0
                    End If
                    s += 1
                End While
                If Data(13) = 0 Then
                    ans = i
                    Exit For
                End If
            Next
            Console.Write(ans & vbNewLine)
            ans = ""
        End While
    End Sub
End Module
