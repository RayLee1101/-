Public Class Form1

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        FileOpen(1, "test1.txt", OpenMode.Input)
        FileOpen(2, "result1.txt", OpenMode.Output)
        Dim a, R(100), w
        a = 1
        While a <> 0
            Input(1, a)
            If a = 0 Then
                Exit While
            End If
            Dim ans = 0
            For i = 1 To a
                Input(1, R(i))
            Next
            For i = 1 To a - 1
                If R(i + 1) - R(i) < 0 Then
                    If R(i + 1) - R(i - 1) > 0 Then
                        ans += 1
                        For j = i To a - 1
                            R(j) = R(j + 1)
                        Next
                        i -= 1
                    Else
                        ans += 1
                        For j = i + 1 To a - 1
                            R(j) = R(j + 1)
                        Next
                        i -= 1
                    End If
                End If
            Next
            w = w & ans & vbNewLine
        End While
        Print(2, w)
    End Sub
End Class
