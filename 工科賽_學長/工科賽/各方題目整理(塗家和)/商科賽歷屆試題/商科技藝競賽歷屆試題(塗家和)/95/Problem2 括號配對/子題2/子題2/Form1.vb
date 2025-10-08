Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        FileOpen(1, "test2.txt", OpenMode.Input)
        FileOpen(2, "result2.txt", OpenMode.Output)
        Dim a, b, c, ans
        Input(1, a)
        Dim D1, D2
        For ss = 1 To a
            b = LineInput(1)
            D1 = 0 : D2 = 0 : ans = 0
            For i = 0 To Len(b) - 1
                If b(i) = "(" Then
                    D1 += 1
                ElseIf b(i) = "〔"
                    D2 += 1
                ElseIf b(i) = ")"
                    D1 -= 1
                ElseIf b(i) = "〕"
                    D2 -= 1
                End If
                If D1 < 0 Or D2 < 0 Then
                    ans = 1
                    Exit For
                End If
            Next
            If D1 = 0 And D2 = 0 And ans = 0 Then
                c = c & "Yes" & vbNewLine
            Else
                c = c & "No" & vbNewLine
            End If
        Next
        Print(2, c)
    End Sub
End Class
