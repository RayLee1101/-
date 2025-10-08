Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        FileOpen(1, "in1.txt", OpenMode.Input)
        FileOpen(2, "in2.txt", OpenMode.Input)
        FileOpen(3, "out.txt", OpenMode.Output)
        Dim b, c, d, array(5), now(5), r, w
        Dim a As String
        For ss = 1 To 2
            Input(ss, a)
            now(1) = "1" : now(2) = "2" : now(3) = "3" : now(4) = "4" : now(5) = "5"
            w = w & "12345" & vbNewLine
            For i = 0 To 4
                array(i + 1) = a(i)
            Next
            For i = 5 To 2 Step -1
                b = array(i)
                For j = 1 To 5
                    If now(j) = b Then
                        c = j
                    End If
                Next
                If c <> 1 Then
                    r = now(1)
                    now(1) = now(c)
                    now(c) = r
                    For k = 1 To 5
                        w = w & now(k)
                    Next
                    w = w & vbNewLine
                End If
                r = now(i)
                now(i) = now(1)
                now(1) = r
                For k = 1 To 5
                    w = w & now(k)
                Next
                w = w & vbNewLine
            Next
            w = w & vbNewLine
        Next
        Print(3, w)
    End Sub
End Class
