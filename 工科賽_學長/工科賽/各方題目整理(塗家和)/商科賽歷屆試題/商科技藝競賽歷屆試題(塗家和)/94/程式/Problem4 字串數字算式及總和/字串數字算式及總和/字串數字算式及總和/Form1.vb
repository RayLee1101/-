Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        FileOpen(1, "test4.txt", OpenMode.Input)
        FileOpen(2, "result4.txt", OpenMode.Output)
        Dim b(5), c, w, ans, j
        c = 0
        j = 1
        Dim a As String
        Input(1, a)
        For i = 0 To Len(a) - 1
            If Asc(a(i)) >= 48 And Asc(a(i)) <= 57 Then
                b(j) = (b(j) * 10) + (Asc(a(i)) - 48)
            ElseIf a(i) = " "
                j += 1
            End If
        Next
        For i = 1 To 5
            If b(i) <> 0 Then
                If c = 0 Then
                    w = w & b(i)
                    c = 1
                Else
                    w = w & "+" & b(i)
                End If
                ans += b(i)
            End If
        Next
        w = w & "=" & ans
        Print(2, w)
    End Sub
End Class
