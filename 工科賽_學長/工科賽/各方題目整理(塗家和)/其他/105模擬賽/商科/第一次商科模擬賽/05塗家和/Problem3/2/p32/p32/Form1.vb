Public Class Form1

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        FileOpen(1, "in1.txt", OpenMode.Input)
        FileOpen(2, "in2.txt", OpenMode.Input)
        FileOpen(3, "out.txt", OpenMode.Output)
        Dim w
        For ss = 1 To 2
            Dim s
            Input(ss, s)
            For k = 1 To s
                Dim m, r, n
                Input(ss, m) : Input(ss, r) : Input(ss, r) : Input(ss, n)
                Dim A(m, r), B(r, n), AB(m, n)
                Dim o, t1, t2
                For i = 1 To m
                    For j = 1 To r
                        Input(ss, A(i, j))
                        If Val(A(i, j)) = 9999 Then
                            o = 1
                            t1 = i : t2 = j
                        End If
                    Next
                Next
                For i = 1 To r
                    For j = 1 To n
                        Input(ss, B(i, j))
                        If Val(B(i, j)) = 9999 Then
                            o = 2
                            t1 = j : t2 = i
                        End If
                    Next
                Next
                For i = 1 To m
                    For j = 1 To n
                        Input(ss, AB(i, j))
                    Next
                Next
                If o = 1 Then
                    Dim os
                    For i = 1 To n
                        If B(t2, i) <> 0 Then
                            os = i
                            Exit For
                        End If
                    Next
                    Dim ret = 0
                    For i = 1 To r
                        If i <> t2 Then
                            ret += Val(A(t1, i)) * Val(B(i, os))
                        End If
                    Next
                    Dim ans = (Val(AB(t1, os)) - ret) / (Val(B(t2, os)))
                    w = w & ans & vbNewLine
                ElseIf o = 2 Then
                    Dim os
                    For i = 1 To n
                        If A(i, t2) <> 0 Then
                            os = i
                            Exit For
                        End If
                    Next
                    Dim ret = 0
                    For i = 1 To r
                        If i <> t2 Then
                            ret += Val(B(i, t1)) * Val(A(os, i))
                        End If
                    Next
                    Dim ans = (Val(AB(os, t1)) - ret) / (Val(A(os, t2)))
                    w = w & ans & vbNewLine
                End If
            Next
            w = w & vbNewLine
        Next
        Print(3, w)
        FileClose(1)
        FileClose(2)
        FileClose(3)
    End Sub
End Class
