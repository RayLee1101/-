Public Class Form1

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim w
        FileOpen(1, "in1.txt", OpenMode.Input)
        FileOpen(2, "in2.txt", OpenMode.Input)
        FileOpen(3, "out.txt", OpenMode.Output)
        For s = 1 To 2
            Dim k : Input(s, k)
            For i = 1 To k
                Dim r : Input(s, r)
                Dim data(r), ans
                ans = 0
                For j = 1 To r
                    Input(s, data(j))
                    If j > 1 Then
                        If data(j) > data(j - 1) Then
                            ans += ((data(j) - data(j - 1)) * 20)
                        Else
                            ans += ((data(j - 1) - data(j)) * 10)
                        End If
                    End If
                Next
                w = w & ans & vbNewLine
            Next
            w = w & vbNewLine
        Next
        Print(3, w)
    End Sub
End Class
