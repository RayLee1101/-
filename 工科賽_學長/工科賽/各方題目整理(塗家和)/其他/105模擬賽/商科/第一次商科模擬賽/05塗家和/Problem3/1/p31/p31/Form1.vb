Public Class Form1

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        FileOpen(1, "in1.txt", OpenMode.Input)
        FileOpen(2, "in2.txt", OpenMode.Input)
        FileOpen(3, "out.txt", OpenMode.Output)
        Dim w
        For ss = 1 To 2
            Dim a
            Input(ss, a)
            For k = 1 To a
                Dim h, m
                Input(ss, h) : Input(ss, m)
                Dim s = h * 60 + m
                s += 150
                h = Fix(s / 60)
                m = s Mod 60
                If h >= 24 Then
                    h -= 24
                End If
                If h < 10 Then
                    w = w & "0" & h & ":"
                Else
                    w = w & h & ":"
                End If
                If m < 10 Then
                    w = w & "0" & m & vbNewLine
                Else
                    w = w & m & vbNewLine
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
