Module Module1
    Dim ip, k()
    Dim visit() As Boolean
    Dim r() As Integer
    Sub Main()
        Dim data = Console.ReadLine
        If data <> "0" Then
            k = Split(data, " ")
            ip = 0 : ReDim r(ip)
            ReDim visit(UBound(k))

            data = Console.ReadLine
        End If
    End Sub
    Sub creat(ByVal n As Integer)
        If ip = n And check(r) Then

        Else
            For i = 0 To k(UBound(k))
                If visit(i) = False Then
                    ip += 1
                    r(ip) = k(i)
                    visit(i) = True
                    Call creat(n)
                    visit(i) = False
                    r(ip) = ""
                    ip -= 1
                End If
            Next
        End If
    End Sub
    Function check(ByVal ks() As Integer)
        For i = 0 To UBound(ks)
            Dim a = 0
            For j = 0 To UBound(ks)
                If i <> j Then
                    a += ks(j)
                End If
            Next
            If ks(i) >= a Then
                Return False
            End If
        Next
        Return True
    End Function
End Module
