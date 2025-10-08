Module Module1

    Sub Main()
        While 1
            Dim data = Console.ReadLine
            Dim sd(Len(data) * 2)
            Dim ip = 1
            For i = 0 To Len(data) - 1
                sd(ip) = data(i)
                ip += 1
                Try
                    If data(i + 1) = "+" Or data(i + 1) = "*" Then
                        sd(ip) = data(i + 1)
                        i += 1
                        ip += 1
                    Else
                        sd(ip) = 1
                        ip += 1
                    End If
                Catch ex As Exception
                    sd(ip) = " "
                    ip += 1
                End Try
            Next
            Dim a = Val(Console.ReadLine)
            Dim o = -1
            For s = 1 To a
                Dim b = Console.ReadLine
                Dim b2(Len(b) * 2)
                ip = 1
                For i = 0 To Len(b) - 1
                    Try
                        If b(i + 1) <> b(i) Then
                            b2(ip) = b(i)
                            ip += 1
                            b2(ip) = i - o
                            o = i
                            ip += 1
                        End If
                    Catch ex As Exception
                        b2(ip) = b(i)
                        ip += 1
                        b2(ip) = i - o
                        o = i
                        ip += 1
                    End Try
                Next
                Dim ip2 = 1
                Dim ans As Boolean = True
                For i = 1 To (ip - 1) / 2
A:
                    If b2((i - 1) * 2 + 1) = sd(ip2) Then
                        If Val(sd(ip2 + 1)) = 1 And Val(b2(i * 2)) <> 1 Then
                            ans = False
                            Exit For
                        End If
                        ip2 += 2
                    ElseIf b2((i - 1) * 2 + 1) <> sd(ip2) Then
                        Try
                            If sd(ip2 + 1) = "*" Then
                                ip2 += 2
                                GoTo A
                            Else
                                ans = False
                                Exit For
                            End If
                        Catch ex As Exception
                            ans = False
                            Exit For
                        End Try
                    End If
                Next
                If ans Then
                    Console.WriteLine("Yes")
                Else
                    Console.WriteLine("No")
                End If
            Next
        End While
    End Sub

End Module
