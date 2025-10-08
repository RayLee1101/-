Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        FileOpen(1, "test3.txt", OpenMode.Input)
        FileOpen(2, "result3.txt", OpenMode.Output)
        Dim M(9, 9), x, y, w, r, r1, p
        For i = 1 To 9
            For j = 1 To 9
                Input(1, M(j, i))
            Next
        Next
        Input(1, x) : Input(1, y)
        p = 0
        While x <> 0 And y <> 0
            Dim ans(9)
            If M(x, y) = 0 Then
                p = 0
                For i = 1 To 9
                    ans(M(x, i)) = 1
                    ans(M(i, y)) = 1
                Next
                r = x Mod 3
                r1 = y Mod 3
                If r1 = 0 Then
                    r1 = 3
                End If
                If r = 0 Then
                    r = 3
                End If
                For i = 1 To 3
                    For j = 1 To 3
                        ans(M((x + i - r), (y + j - r1))) = 1
                    Next
                Next
                For i = 1 To 9
                    If ans(i) <> 1 Then
                        w = w & i & " "
                        p = 1
                    End If
                Next
                If p = 0 Then
                    w = w & "0"
                End If
                w = w & vbNewLine
            Else
                w = w & "0" & vbNewLine
            End If
            Input(1, x) : Input(1, y)
        End While
        Print(2, w)
    End Sub
End Class
