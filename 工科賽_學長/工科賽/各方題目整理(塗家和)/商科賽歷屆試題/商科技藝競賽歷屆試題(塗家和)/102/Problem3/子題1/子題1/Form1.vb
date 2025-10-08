Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        FileOpen(1, "in1.txt", OpenMode.Input)
        FileOpen(2, "in2.txt", OpenMode.Input)
        FileOpen(3, "out.txt", OpenMode.Output)
        Dim a, b, c, d, f, s, ans, w, jj
        Dim M(80, 80), Sta(80)
        For ss = 1 To 2
            Input(ss, a)
            For r = 1 To a
                If r <> 1 Then
                    jj = LineInput(ss)
                End If
                For i = 0 To 80
                    For j = 0 To 80
                        M(i, j) = 0
                    Next
                Next
                Input(ss, b) : Input(ss, c)
                For i = 1 To b
                    Input(ss, d) : Input(ss, f)
                    If f = 99 Then
                        s = d
                    Else
                        M(d, f) = 1
                        M(f, d) = 1
                    End If
                Next
                For i = 0 To 80
                    Sta(i) = 99
                Next
                Sta(s) = 0
                ans = 0
                For i = 0 To c - 1
                    For j = 0 To 80
                        If Sta(j) = i Then
                            For g = 0 To 80
                                If M(j, g) = 1 Then
                                    M(j, g) = 99
                                    M(g, j) = 99
                                    Sta(g) = i + 1
                                    If i = c - 1 Then
                                        ans += 1
                                    End If
                                End If
                            Next
                        End If
                    Next
                Next
                w = w & ans & vbNewLine
            Next
            w = w & vbNewLine
        Next
        Print(3, w)
    End Sub
End Class
