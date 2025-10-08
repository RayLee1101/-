Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        FileOpen(1, "in1.txt", OpenMode.Input)
        FileOpen(2, "in2.txt", OpenMode.Input)
        FileOpen(3, "out.txt", OpenMode.Output)
        Dim a, b, c, w, q
        Dim G(10)
        Dim L(26) As Integer
        q = 0
        For i = 1 To 22
            If i = 9 Then
                L(i) = 34
                q += 1
            ElseIf i = 15 Then
                L(i) = 35
                q += 1
            Else
                L(i) = 9 + i - q
            End If
        Next
        L(23) = 32 : L(24) = 30 : L(25) = 31 : L(26) = 33
        For ss = 1 To 2
            Input(ss, a)
            For k = 1 To a
                b = 0
                G(k) = Val(LineInput(ss))
                c = G(k) Mod 10
                b += c
                G(k) = Fix(G(k) / 10)
                For r = 1 To 8
                    c = G(k) Mod 10
                    b += (c * r)
                    G(k) = Fix(G(k) / 10)
                Next
                For i = 1 To 26
                    c = ((L(i) Mod 10) * 9) + Fix(L(i) / 10)
                    If (b + c) Mod 10 = 0 Then
                        w = w & Chr(i + 64)
                    End If
                Next
                w = w & vbNewLine
            Next
            w = w & vbNewLine
        Next
        Print(3, w)
    End Sub
End Class
