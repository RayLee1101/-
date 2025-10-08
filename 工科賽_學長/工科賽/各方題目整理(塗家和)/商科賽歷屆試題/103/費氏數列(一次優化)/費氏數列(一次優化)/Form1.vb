Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim a(18), w, b, c, g(18), x
        a(0) = 0 : a(1) = 1
        For i = 2 To 18
            a(i) = a(i - 1) + a(i - 2)
        Next
        FileOpen(1, "in1.txt", OpenMode.Input)
        FileOpen(2, "in2.txt", OpenMode.Input)
        FileOpen(3, "out.txt", OpenMode.Output)
        For ss = 1 To 2
            Input(ss, b)
            For r = 1 To b
                Input(ss, c)
                x = c
                For i = 18 To 2 Step -1
                    If a(i) <= c Then
                        b = i
                        Exit For
                    End If
                Next
                For i = b To 2 Step -1
                    If a(i) <= c Then
                        c -= a(i)
                        g(i) = 1
                    Else
                        g(i) = 0
                    End If
                Next
                w = w & x & "="
                For i = b To 2 Step -1
                    w = w & g(i)
                Next
                w = w & vbNewLine
            Next
            w = w & vbNewLine
        Next
        Print(3, w)
    End Sub
End Class
