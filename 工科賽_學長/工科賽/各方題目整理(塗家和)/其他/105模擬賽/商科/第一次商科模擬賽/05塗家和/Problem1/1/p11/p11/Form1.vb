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
                Dim b, ans
                ans = 0
                Input(ss, b)
                Dim data(b)
                For i = 1 To b
                    Input(ss, data(i))
                    If i > 1 Then
                        If data(i) > data(i - 1) Then
                            ans += ((data(i) - data(i - 1)) * 20)
                        Else
                            ans += ((data(i - 1) - data(i)) * 10)
                        End If
                    End If
                Next
                w = w & ans & vbNewLine
            Next
            w = w & vbNewLine
        Next
        Print(3, w)
        FileClose(1)
        FileClose(2)
        FileClose(3)
    End Sub
End Class
