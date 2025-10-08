Public Class Form1

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        FileOpen(1, "test1.txt", OpenMode.Input)
        FileOpen(2, "result1.txt", OpenMode.Output)
        Dim a(4), b, ans, w
        b = 10000
        For i = 1 To 4
            Input(1, a(i))
            If a(i) < b Then
                b = a(i)
            End If
        Next
        For i = 1 To b
            If a(1) Mod i = 0 And a(2) Mod i = 0 And a(3) Mod i = 0 And a(4) Mod i = 0 Then
                ans = i
            End If
        Next
        w = w & ans & vbNewLine
        w = w & "1000  " & a(1) / ans & vbNewLine
        w = w & "500    " & a(2) / ans & vbNewLine
        w = w & "200    " & a(3) / ans & vbNewLine
        w = w & "100    " & a(4) / ans & vbNewLine
        Print(2, w)
    End Sub
End Class
