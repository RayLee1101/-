Public Class Form1
    Dim sou(6, 8)
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim a() = Split(TextBox1.Text, vbNewLine)
        Dim ans(UBound(a))
        For i = 0 To UBound(a)
            ans(i) = ans(i) & a(i)(0)
            For j = 1 To Len(a(i)) - 1
                Dim k = check(a(i)(j - 1)) : Dim r = check(a(i)(j))
                If k <> r And r <> 0 Then
                    ans(i) = ans(i) & r
                End If
            Next
        Next
        For i = 0 To UBound(ans)
            ans(i) = Mid(ans(i), 1, 4)
            If Len(ans(i)) < 4 Then
                For j = 1 To 4 - Len(ans(i))
                    ans(i) = ans(i) & "0"
                Next
            End If
            TextBox2.Text = TextBox2.Text & ans(i) & vbNewLine
        Next
    End Sub

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        sou(1, 1) = "B" : sou(1, 2) = "P" : sou(1, 3) = "F" : sou(1, 4) = "V"
        sou(2, 1) = "C" : sou(2, 2) = "S" : sou(2, 3) = "K" : sou(2, 4) = "G" : sou(2, 5) = "J" : sou(2, 6) = "Q" : sou(2, 7) = "X" : sou(2, 8) = "Z"
        sou(3, 1) = "D" : sou(3, 2) = "T"
        sou(4, 1) = "L"
        sou(5, 1) = "M" : sou(5, 1) = "N"
        sou(6, 1) = "R"
    End Sub
    Function check(ByVal a As String)
        For i = 1 To 6
            For j = 1 To 8
                If a = sou(i, j) Then
                    Return i
                End If
            Next
        Next
        Return 0
    End Function
End Class
