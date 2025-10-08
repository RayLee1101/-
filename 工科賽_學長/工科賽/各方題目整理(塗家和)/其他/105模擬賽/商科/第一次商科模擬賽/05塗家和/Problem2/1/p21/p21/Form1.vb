Public Class Form1

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        FileOpen(1, "in1.txt", OpenMode.Input)
        FileOpen(2, "in2.txt", OpenMode.Input)
        FileOpen(3, "out.txt", OpenMode.Output)
        Dim w
        For ss = 1 To 2
            Dim a, maxl
            Input(ss, a)
            maxl = 0
            Dim data(a)
            For k = 1 To a
                data(k) = LineInput(ss)
                If Len(data(k)) > maxl Then
                    maxl = Len(data(k))
                End If
            Next
            Dim data2(a, maxl) ' 正
            Dim data3(a, maxl) ' 負
            Dim len2(a), len3(a)
            Dim ip2, ip3
            ip2 = 0 : ip3 = 0
            For i = 1 To a
                If data(i)(0) = "-" Then
                    ip3 += 1
                    len3(ip3) = Len(data(i)) - 1
                    For j = -1 To Len(data(i)) - 3
                        data3(ip3, j + 2) = data(i)(Len(data(i)) - 2 - j)
                    Next
                Else
                    ip2 += 1
                    len2(ip2) = Len(data(i))
                    For j = 0 To Len(data(i)) - 1
                        data2(ip2, j + 1) = data(i)(Len(data(i)) - 1 - j)
                    Next
                End If
            Next
            For i = 0 To a
                For j = 1 To maxl
                    If data2(i, j) = Nothing Then
                        data2(i, j) = 0
                    End If
                    If data3(i, j) = Nothing Then
                        data3(i, j) = 0
                    End If
                Next
            Next
            Dim G(9, a + 2), ip(9)
            For i = 0 To 9
                ip(i) = 0
                For j = 0 To a + 2
                    G(i, j) = Nothing
                Next
            Next
            For i = 1 To ip2
                ip(Val(data2(i, 1))) += 1
                G(Val(data2(i, 1)), ip(Val(data2(i, 1)))) = i
            Next
            For i = 2 To maxl
                Dim visit(a) As Boolean
                For pt = 0 To a
                    visit(pt) = False
                Next
                For k1 = 0 To 9
                    Dim k2 = 1
                    Dim ggc = ip(k1)
                    While k2 <= ggc
                        Dim ps = G(k1, k2)
                        If visit(Val(G(k1, k2))) = False Then
                            visit(Val(G(k1, k2))) = True
                            ip(Val(data2(G(k1, k2), i))) += 1
                            G(Val(data2(G(k1, k2), i)), ip(Val(data2(G(k1, k2), i)))) = ps
                            For t = k2 To ip(k1)
                                G(k1, t) = G(k1, t + 1)
                            Next
                            ip(k1) -= 1
                        End If
                        ggc -= 1
                    End While
                Next
            Next

            Dim G2(9, a + 2) : Dim ipx(9)
            For i = 0 To 9
                ipx(i) = 0
                For j = 0 To a + 2
                    G2(i, j) = Nothing
                Next
            Next
            For i = 1 To ip3
                ipx(Val(data3(i, 1))) += 1
                G2(Val(data3(i, 1)), ipx(Val(data3(i, 1)))) = i
            Next
            For i = 2 To maxl
                For k1 = 0 To 9
                    Dim k2 = 1
                    Dim ggc = ipx(k1)
                    While k2 <= ggc
                        Dim ps = G2(k1, k2)
                        If k1 <> Val(data3(G2(k1, k2), i)) Then
                            ipx(Val(data3(G2(k1, k2), i))) += 1
                            G2(Val(data3(G2(k1, k2), i)), ipx(Val(data3(G2(k1, k2), i)))) = ps
                            For t = k2 To ipx(k1)
                                G2(k1, t) = G2(k1, t + 1)
                            Next
                            ipx(k1) -= 1
                        End If
                        ggc -= 1
                    End While
                Next
            Next
            For i = 9 To 0 Step -1
                For j = ipx(i) To 1 Step -1
                    w = w & "-"
                    For k = len3(G2(i, j)) To 1 Step -1
                        w = w & data3(G2(i, j), k)
                    Next
                    w = w & vbNewLine
                Next
            Next
            For i = 0 To 9
                For j = 1 To ip(i)
                    For k = len2(G(i, j)) To 1 Step -1
                        w = w & data2(G(i, j), k)
                    Next
                    w = w & vbNewLine
                Next
            Next
            w = w & vbNewLine
        Next
        Print(3, w)
        FileClose(1)
        FileClose(2)
        FileClose(3)
    End Sub
End Class
