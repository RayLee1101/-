Module Module1
    Dim map(,), ans(), ip, rpt
    Dim visit(,)
    Sub Main()
        While 1
            Dim s = Val(Console.ReadLine)
            While s > 0
                s -= 1
                Dim m = Val(Console.ReadLine)
                Dim n = Val(Console.ReadLine)
                ReDim map(m, n), visit(m, n)
                For i = 1 To m
                    Dim ks() = Split(Console.ReadLine, " ")
                    For j = 0 To UBound(ks)
                        map(i, j + 1) = Val(ks(j))
                    Next
                Next
                ip = 1
                rpt = 0
                ReDim ans(ip)
                Dim ts = Timer()
                Call creat(1, 1)
                Dim g = comput(1)
                For i = 1 To ip - 1
                    If comput(i) < g Then
                        g = comput(i)
                    End If
                Next
                Console.WriteLine(g + map(1, 1) & "    計算時間：" & Timer() - ts & "秒")
            End While
        End While
    End Sub
    Sub creat(ByVal x As Integer, ByVal y As Integer)
        If x = UBound(map, 1) And y = UBound(map, 2) Then
            Dim k1 = 1 : Dim k2 = 1 : Dim ik = 1
            While k1 <> UBound(map, 1) Or k2 <> UBound(map, 2)
                If k1 + 1 <= UBound(map, 1) Then
                    If visit(k1 + 1, k2) = ik Then
                        k1 += 1 : ik += 1
                        ans(ip) &= (k1 & "," & k2 & " ")
                    End If
                End If
                If k1 - 1 >= 1 Then
                    If visit(k1 - 1, k2) = ik Then
                        k1 -= 1 : ik += 1
                        ans(ip) &= (k1 & "," & k2 & " ")
                    End If
                End If
                If k2 + 1 <= UBound(map, 2) Then
                    If visit(k1, k2 + 1) = ik Then
                        k2 += 1 : ik += 1
                        ans(ip) &= (k1 & "," & k2 & " ")
                    End If
                End If
                If k2 - 1 >= 0 Then
                    If visit(k1, k2 - 1) = ik Then
                        k2 -= 1 : ik += 1
                        ans(ip) &= (k1 & "," & k2 & " ")
                    End If
                End If
            End While
            ip += 1
            ReDim Preserve ans(ip)
        Else
            If x + 1 <= UBound(map, 1) Then
                If visit(x + 1, y) = 0 Then
                    rpt += 1
                    visit(x + 1, y) = rpt
                    Call creat(x + 1, y)
                    rpt -= 1
                    visit(x + 1, y) = 0
                End If
            End If
            If x - 1 > 0 Then
                If visit(x - 1, y) = 0 Then
                    rpt += 1
                    visit(x - 1, y) = rpt
                    Call creat(x - 1, y)
                    rpt -= 1
                    visit(x - 1, y) = 0
                End If
            End If
            If y + 1 <= UBound(map, 2) Then
                If visit(x, y + 1) = 0 Then
                    rpt += 1
                    visit(x, y + 1) = rpt
                    Call creat(x, y + 1)
                    rpt -= 1
                    visit(x, y + 1) = 0
                End If
            End If
            If y - 1 > 0 Then
                If visit(x, y - 1) = 0 Then
                    rpt += 1
                    visit(x, y - 1) = rpt
                    Call creat(x, y - 1)
                    rpt -= 1
                    visit(x, y - 1) = 0
                End If
            End If
        End If
    End Sub
    Function comput(ByVal k As Integer)
        Dim ar = 0
        Dim s() = Split(Trim(ans(k)), " ")
        For i = 0 To UBound(s)
            Dim r() = Split(s(i), ",")
            ar += map(Val(r(0)), Val(r(1)))
        Next
        Return ar
    End Function
End Module
