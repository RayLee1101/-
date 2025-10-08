Public Class Form1

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim w
        FileOpen(1, "in1.txt", OpenMode.Input)
        FileOpen(2, "in2.txt", OpenMode.Input)
        FileOpen(3, "out.txt", OpenMode.Output)
        For s = 1 To 2
            Dim k : Input(s, k)
            For r = 1 To k
                Dim a, b, c, ip(3)
                Input(s, a) : Input(s, b) : Input(s, b) : Input(s, c)
                Dim A1(a, b), B1(b, c), AB(a, c)
                For i = 1 To a
                    For j = 1 To b
                        Input(s, A1(i, j))
                        If A1(i, j) = 9999 Then
                            ip(1) = 1 : ip(2) = i : ip(3) = j
                        End If
                    Next
                Next
                For i = 1 To b
                    For j = 1 To c
                        Input(s, B1(i, j))
                        If B1(i, j) = 9999 Then
                            ip(1) = 2 : ip(2) = i : ip(3) = j
                        End If
                    Next
                Next
                For i = 1 To a
                    For j = 1 To c
                        Input(s, AB(i, j))
                    Next
                Next
                Dim key, che : che = 0
                If ip(1) = 1 Then
                    For i = 1 To b
                        If B1(i, ip(3)) <> 0 Then
                            key = i
                            Exit For
                        End If
                    Next
                    For i = 1 To b
                        If i <> ip(3) Then
                            che += (A1(ip(2), i) * B1(i, key))
                        End If
                    Next
                    Dim an = AB(ip(2), key) - che
                    Dim ans = an / B1(ip(3), key)
                    w = w & ans & vbNewLine
                Else
                    For i = 1 To b
                        If A1(ip(3), i) <> 0 Then
                            key = i
                            Exit For
                        End If
                    Next
                    For i = 1 To b
                        If i <> ip(2) Then
                            che += (B1(i, ip(3)) * A1(key, i))
                        End If
                    Next
                    Dim an = AB(key, ip(3)) - che
                    Dim ans = an / A1(key, ip(2))
                    w = w & ans & vbNewLine
                End If
            Next
            w = w & vbNewLine
        Next
        Print(3, w)
    End Sub
End Class
