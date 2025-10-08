Public Class Form1

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim w
        FileOpen(1, "in1.txt", OpenMode.Input)
        FileOpen(2, "in2.txt", OpenMode.Input)
        FileOpen(3, "out.txt", OpenMode.Output)
        For s = 1 To 2
            Dim k : Input(s, k)
            Dim num(5)
            For i = 1 To 5
                Input(s, num(i))
            Next
            For r = 1 To k
                Dim Data(6), test(6, 5), ip(6)
                For i = 1 To 6
                    Input(s, Data(i))
                Next
                For i = 1 To 6
                    Dim rst = 0
                    For j = 1 To 6
                        If j <> i Then
                            test(i, j - rst) = Data(j)
                        Else
                            rst = 1
                        End If
                    Next
                Next
                For i = 1 To 6
                    For j = 1 To 5
                        For g = 1 To 5
                            If test(i, j) = num(g) Then
                                ip(i) += 1
                            End If
                        Next
                    Next
                Next
                Dim ans(5) : ans(1) = 0 : ans(2) = 0 : ans(3) = 0 : ans(4) = 0 : ans(5) = 0
                For i = 1 To 6
                    ans(ip(i)) += 1
                Next
                For i = 2 To 5
                    If i <> 2 Then
                        w = w & "," & ans(i)
                    Else
                        w = w & ans(i)
                    End If
                Next
                w = w & vbNewLine
            Next
            w = w & vbNewLine
        Next
        Print(3, w)
    End Sub
End Class
