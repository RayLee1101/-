Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        FileOpen(1, "in1.txt", OpenMode.Input)
        FileOpen(3, "out.txt", OpenMode.Output)
        Dim c, a, b, ans
        While 1
            If a > b Then
                c = Fix(a / b)
                a -= (b * c)
                If a = 0 Then
                    ans = b
                End If
            Else
                c = Fix(b / a)
                b -= (a * c)
                If b = 0 Then
                    ans = a
                End If
            End If
        End While
        TextBox1.Text = ans
    End Sub
    Function GCD(ByVal a, b)
        Dim c
        While 1
            If a > b Then
                c = Fix(a / b)
                a -= (b * c)
                If a = 0 Then
                    Return b
                End If
            Else
                c = Fix(b / a)
                b -= (a * c)
                If b = 0 Then
                    Return a
                End If
            End If
        End While
    End Function
End Class
