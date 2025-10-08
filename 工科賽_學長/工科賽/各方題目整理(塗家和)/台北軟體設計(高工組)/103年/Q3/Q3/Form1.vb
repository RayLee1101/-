Public Class Form1
    Dim data(,)
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim w
        Dim x() = Split(TextBox1.Text, ",")
        Dim y() = Split(TextBox2.Text, ",")
        ReDim Preserve x(UBound(x) - 1) : ReDim Preserve y(UBound(y) - 1)
        ReDim data(UBound(x), UBound(y))
        For i = 0 To UBound(x)
            For j = 0 To UBound(y)
                If i = 0 And j = 0 Then
                    data(i, j) = Math.Abs(x(i) - y(j))
                ElseIf i = 0 And j > 0 Then
                    data(i, j) = Math.Abs(x(i) - y(j)) + data(1, j - 1)
                ElseIf i > 0 And j = 0 Then
                    data(i, j) = Math.Abs(x(i) - y(j)) + data(i - 1, 1)
                ElseIf i > 0 And j > 0 Then
                    Dim a = data(i - 1, j) : Dim b = data(i - 1, j - 1) : Dim c = data(i, j - 1)
                    data(i, j) = Math.Abs(x(i) - y(j)) + Math.Min(Math.Min(a, b), c)
                End If
            Next
        Next
        For i = 0 To UBound(x)
            For j = 0 To UBound(y)
                data(i, j) = Str(data(i, j))
            Next
        Next
        w = w & "0     "
        For i = 0 To UBound(y) + 1
            If i <> 0 Then
                w = w & y(i - 1) & StrDup(6 - Len(y(i - 1)), " ")
            End If
            For j = 0 To UBound(x)
                If i = 0 Then
                    w = w & x(j) & StrDup(6 - Len(x(i)), " ")
                Else
                    w = w & data(i - 1, j) & StrDup(6 - Len(data(i - 1, j)), " ")
                End If
            Next
            w = w & vbNewLine
        Next
        TextBox3.Text = w
    End Sub
End Class
