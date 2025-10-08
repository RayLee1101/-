Module Module1
    Dim data(), kts, o
    Sub Main()
        While 1
            Dim n = Val(Console.ReadLine())
            For i = 1 To n
                Dim k() = Split(Trim(Console.ReadLine), " ")
                Dim ip = 0 : o = 1
                ReDim data(ip)
                For j = 0 To UBound(k)
                    If j <> UBound(k) Then
                        ip += 1 : ReDim Preserve data(ip) : data(ip) = k(j)
                        If j < UBound(k) - 1 Then
                            ip += 1 : ReDim Preserve data(ip) : data(ip) = ""
                        End If
                    Else
                        kts = k(j)
                    End If
                Next
                Call Go()
                If o Then
                    Console.WriteLine("NO EXPRESSION")
                End If
            Next
        End While
    End Sub
    Sub Go()
        If data(UBound(data) - 1) <> "" And o = 1 Then
            If count() = kts Then
                Console.WriteLine(Join(data, "") & "=" & kts)
                o = 0
            End If
        End If
        For i = 1 To UBound(data)
            If data(i) = "" Then
                data(i) = "+"
                Call Go()
                data(i) = "-"
                Call Go()
                data(i) = "*"
                Call Go()
                data(i) = "/"
                Call Go()
                data(i) = ""
                Exit For
            End If
        Next
    End Sub
    Function count()
        Dim ans As Integer = Val(data(1))
        For i = 2 To UBound(data) - 1
            If data(i) = "+" Then
                ans += data(i + 1)
            ElseIf data(i) = "-" Then
                ans -= data(i + 1)
            ElseIf data(i) = "*" Then
                ans *= data(i + 1)
            ElseIf data(i) = "/" Then
                ans /= data(i + 1)
            End If
        Next
        Return ans
    End Function
End Module
