Public Class Form1
    Dim L() As Point
    Dim a, t1, Lx()
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim OFD As OpenFileDialog = New OpenFileDialog
        OFD.ShowDialog()
        FileOpen(1, OFD.FileName, OpenMode.Input)
        FileOpen(2, "out.txt", OpenMode.Output)
        Dim b, c, sum
        Input(1, a)
        sum = 0
        Dim k(a) As Point
        For i = 1 To a
            Input(1, k(i).X) : Input(1, k(i).Y)
        Next
        Input(1, b) : Input(1, c)
        Dim qs(b, c)
        For i = 1 To b
            For j = 1 To c
                Input(1, qs(i, j))
            Next
        Next
        For i = 1 To a Step 1
            Dim ts = Fix(i / 2) + 1
            ReDim Preserve L(ts)
            ReDim Preserve Lx(ts)
            Lx(ts) = k(i).X
            If i = 1 Then
                If k(i).X = k(a).X Then
                    L(ts).X = Math.Min(k(a).Y, k(i).Y)
                    L(ts).Y = Math.Max(k(a).Y, k(i).Y)
                    i += 1
                End If
            Else
                If k(i).X = k(i - 1).X Then
                    L(ts).X = Math.Min(k(i - 1).Y, k(i).Y)
                    L(ts).Y = Math.Max(k(i - 1).Y, k(i).Y)
                    i += 1
                End If
            End If
        Next
        Dim rou(,)
        Dim ip = 1
        Dim k1, k2 As Boolean
        ReDim Preserve rou(1000, 3)
        While check()
            If check2(ip) Then
                k1 = False : k2 = False
                If L(ip).X = L(t1).X Then
                    k1 = True
                End If
                If L(ip).Y = L(t1).Y Then
                    k2 = True
                End If
                Dim g1, g2
                If k1 = True And k2 = False Then
                    g1 = Math.Min(L(ip).Y, L(t1).Y)
                    g2 = Math.Max(L(ip).Y, L(t1).Y)
                    rou(sum + 1, 1) = Math.Abs(Lx(ip) - Lx(t1)) * Math.Abs(g1 - L(ip).X)
                    rou(sum + 1, 2) = g1
                    rou(sum + 1, 3) = Lx(t1)
                    If g2 = L(ip).Y Then
                        Lx(t1) = Lx(ip)
                    End If
                    L(t1).X = g1 : L(t1).Y = g2
                    L(ip) = Nothing
                    sum += 1
                ElseIf k1 = False And k2 = True Then
                    g1 = Math.Min(L(ip).X, L(t1).X)
                    g2 = Math.Max(L(ip).X, L(t1).X)
                    rou(sum + 1, 1) = Math.Abs(Lx(ip) - Lx(t1)) * Math.Abs(g2 - L(ip).Y)
                    rou(sum + 1, 2) = L(ip).Y
                    rou(sum + 1, 3) = Lx(t1)
                    If g2 = L(t1).X Then
                        Lx(t1) = Lx(ip)
                    End If
                    L(t1).X = g1 : L(t1).Y = g2
                    L(ip) = Nothing
                    sum += 1
                Else
                    rou(sum + 1, 1) = Math.Abs(Lx(ip) - Lx(t1)) * Math.Abs(Math.Min(L(ip).Y, L(t1).Y) - L(ip).X)
                    rou(sum + 1, 2) = Math.Max(L(ip).X, L(t1).Y)
                    rou(sum + 1, 3) = Lx(t1)
                    L(ip) = Nothing
                    L(t1) = Nothing
                    sum += 1
                End If
            End If
            ip += 1
            If ip > UBound(L) Then
                ip = 1
            End If
        End While
        For i = 1 To sum
            For j = i + 1 To sum
                If rou(i, 2) > rou(j, 2) Then
                    Dim ks1, ks2, ks3
                    ks1 = rou(i, 1)
                    ks2 = rou(i, 2)
                    ks3 = rou(i, 3)
                    rou(i, 1) = rou(j, 1)
                    rou(i, 2) = rou(j, 2)
                    rou(i, 3) = rou(j, 3)
                    rou(j, 1) = ks1
                    rou(j, 2) = ks2
                    rou(j, 3) = ks3
                End If
            Next
        Next
        For i = 1 To sum
            Dim kst = 0
            If rou(i, 2) = rou(i + 1, 2) Then
                For j = 2 To sum - i
                    If rou(i, 2) <> rou(i + j, 2) Then
                        kst = j - 1
                        Exit For
                    End If
                Next
                For ts1 = i To i + kst
                    For ts2 = ts1 + 1 To i + kst
                        If rou(ts1, 3) > rou(ts2, 3) Then
                            Dim ks1, ks2, ks3
                            ks1 = rou(ts1, 1)
                            ks2 = rou(ts1, 2)
                            ks3 = rou(ts1, 3)
                            rou(ts1, 1) = rou(ts2, 1)
                            rou(ts1, 2) = rou(ts2, 2)
                            rou(ts1, 3) = rou(ts2, 3)
                            rou(ts2, 1) = ks1
                            rou(ts2, 2) = ks2
                            rou(ts2, 3) = ks3
                        End If
                    Next
                Next
            End If
        Next
        Dim ans(2 + b), asum
        asum = 0
        For i = 1 To sum
            asum += rou(i, 1)
        Next
        For i = 1 To sum Step 2
            ans(1) += rou(i, 1)
        Next
        asum /= sum
        For i = 1 To sum
            If rou(i, 1) >= asum Then
                ans(2) += rou(i, 1)
            End If
        Next
        For i = 1 To b
            For j = 1 To c
                ans(i + 2) += rou(qs(i, j), 1)
            Next
        Next
        Print(2, sum & vbNewLine)
        For i = 1 To UBound(ans)
            Print(2, ans(i) & vbNewLine)
        Next
    End Sub
    Function check()
        Dim ps As Boolean
        For i = 1 To UBound(L)
            If L(i) <> Nothing Then
                ps = True
                Exit For
            End If
        Next
        Return ps
    End Function
    Function check2(ByVal sg As Integer)
        Dim k = 0
        Dim rk = sg
        If L(rk) = Nothing Then
            Return False
        End If
        For i = 1 To a
            If rk + i > UBound(L) Then
                If k = 1 Then
                    Exit For
                End If
                rk = 0
                i = 0
                k = 1
            ElseIf L(rk + i) <> Nothing Then
                t1 = i + rk
                If L(rk + i).X >= L(sg).Y Or L(rk + i).Y <= L(sg).X Then
                    Return False
                Else
                    Return True
                End If
            End If
        Next
        Return False
    End Function
    Function check3(ByVal kd1 As Integer, ByVal kd2 As Integer)  ' 中間卡線判斷 待完成
        Dim ps = 0
        For i = kd1 + 1 To kd2 - 1
            If L(i) <> Nothing Then

            End If
        Next
    End Function
    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub
End Class
