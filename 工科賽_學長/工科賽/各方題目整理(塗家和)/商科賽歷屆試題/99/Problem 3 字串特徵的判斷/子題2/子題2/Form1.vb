Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim a, b, c, d, P(4), o, k, g, s, ans, w
        FileOpen(1, "in1.txt", OpenMode.Input)
        FileOpen(2, "in2.txt", OpenMode.Input)
        FileOpen(3, "out.txt", OpenMode.Output)
        For ss = 1 To 2
            For r = 1 To 4
                Input(ss, a)
                b = 0 : c = 0 : d = 0 : o = 0 : ans = 0
                For i = 0 To Len(a) - 1
                    If i < Len(a) - 2 Then
                        If a(i) & a(i + 1) = "民國" Then
                            P(1) = i + 1
                            o = 1
                        End If
                    End If
                    If a(i) = "年" Then
                        P(2) = i
                        o = 1
                    ElseIf a(i) = "月" Then
                        P(3) = i
                        o = 1
                    ElseIf a(i) = "日" Then
                        P(4) = i
                        o = 1
                    End If
                    If o = 1 And P(1) > 0 And P(2) > P(1) And P(3) > P(2) And P(4) > P(3) Then
                        o = 0 : s = 0 : g = 0 : b = 0 : c = 0 : d = 0
                        k = Mid(a, P(1) + 2, P(2) - P(1) - 1)
                        k = Val(k)
                        If k >= 1 And k <= 999 Then
                            b = 1
                            If (k + 1911) Mod 400 = 0 Or ((k + 1911) Mod 100 <> 0 And (k + 1911) Mod 4 = 0) Then
                                s = 1
                            End If
                        End If
                        k = Mid(a, P(2) + 2, P(3) - P(2) - 1)
                        k = Val(k)
                        If k >= 1 And k <= 12 Then
                            c = 1
                            If k = 1 Or k = 3 Or k = 5 Or k = 7 Or k = 8 Or k = 10 Or k = 12 Then
                                g = 1
                            ElseIf k = 2 Then
                                If s = 1 Then
                                    g = -1
                                Else
                                    g = -2
                                End If
                            Else
                                g = 0
                            End If
                        End If
                        k = Mid(a, P(3) + 2, P(4) - P(3) - 1)
                        k = Val(k)
                        If k >= 1 And k <= (30 + g) Then
                            d = 1
                        End If
                        If b = 1 And c = 1 And d = 1 Then
                            ans = 1
                            Exit For
                        End If
                    End If
                Next
                If ans = 1 Then
                    w = w & "符合"
                Else
                    w = w & "不符合"
                End If
                w = w & vbNewLine
                For kk = 1 To 4
                    P(kk) = 0
                Next
            Next
            w = w & vbNewLine
        Next
        Print(3, w)
    End Sub
End Class
