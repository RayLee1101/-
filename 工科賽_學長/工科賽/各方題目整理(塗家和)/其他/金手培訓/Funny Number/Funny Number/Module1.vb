Module Module1
    Dim data(,), r, ip, ip2, g(), ans(,), w
    Dim k(), p() As Boolean
    Sub Main()
        While 1
            r = Val(Console.ReadLine)
            ReDim k(r)
            ReDim data(1000000, r)
            ip2 = 0
            w = ""
            ip = 0
            Call make(1)
            Dim rou(ip, r)
            For i = 1 To ip
                For j = 1 To r
                    If data(i, j) <> 0 Then
                        rou(i, data(i, j)) += 1
                    End If
                Next
            Next
            ReDim p(ip)
            For i = 1 To ip
                For j = i + 1 To ip
                    Dim opt As Boolean
                    opt = False
                    For ss = 1 To r
                        If rou(i, ss) <> rou(j, ss) Then
                            opt = True
                            Exit For
                        End If
                    Next
                    If opt = False Then
                        For ss = 1 To r
                            rou(j, ss) = Nothing
                        Next
                        p(j) = True
                    End If
                Next
            Next
            Dim crc, ts
            ts = 0
            For i = 1 To ip
                If p(i) = False Then
                    crc = ""
                    For j = 1 To r
                        If rou(i, j) <> 0 Then
                            For ss = 1 To rou(i, j)
                                crc = crc & j & "+"
                            Next
                        End If
                    Next
                    w = w & Mid(crc, 1, Len(crc) - 1) & vbNewLine
                    ts += 1
                End If
            Next
            Console.Write(w & ts & vbNewLine)
        End While
    End Sub
    Sub make(ByVal a As Integer)
        For i = 1 To r
            If (a + i - 1) <= r Then
                For j = a To a + i - 1
                    k(j) = True
                Next
                If k(r) = True Then
                    ip += 1
                    ip2 += 1
                    ReDim Preserve g(ip2) : g(ip2) = i
                    For ss = 1 To ip2
                        data(ip, ss) = g(ss)
                    Next
                    ip2 -= 1 : ReDim Preserve g(ip2)
                    For j = a To a + i - 1
                        k(j) = False
                    Next
                Else
                    ip2 += 1
                    ReDim Preserve g(ip2) : g(ip2) = i
                    Call make(a + i)
                    ip2 -= 1
                    ReDim Preserve g(ip2)
                End If
            End If
        Next
    End Sub
End Module
