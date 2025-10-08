Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        FileOpen(1, "test8.txt", OpenMode.Input)
        FileOpen(2, "result.txt", OpenMode.Output)
        Dim a, b, now, x, y, w
        Dim max, min As Point
        While Not EOF(1)
            a = LineInput(1)
            Dim c(1000, 1000)
            b = All(Len(a))
            min.Y = 2
            min.X = 1
            max.X = b
            max.Y = b
            x = 1 : y = 1
            now = 1
            c(1, 1) = a(0)
            For i = 1 To Len(a) - 1
                If now = 1 Then
                    x += 1
                    If (x + 1) > max.X Then
                        max.X -= 1
                        now = 2
                    End If
                ElseIf now = 2 Then
                    y += 1
                    If (y + 1) > max.Y Then
                        max.Y -= 1
                        now = 3
                    End If
                ElseIf now = 3 Then
                    x -= 1
                    If (x - 1) < min.X Then
                        min.X += 1
                        now = 4
                    End If
                ElseIf now = 4 Then
                    y -= 1
                    If (y - 1) < min.Y Then
                        min.Y += 1
                        now = 1
                    End If
                End If
                c(x, y) = a(i)
            Next
            For j = 1 To All(Len(a))
                For i = 1 To All(Len(a))
                    w = w & c(i, j)
                    If c(i, j) = "" Then
                        w = w & "  "
                    End If
                Next
                w = w & vbNewLine
            Next
            w = w & vbNewLine
        End While
        Print(2, w)
    End Sub
    Private Function All(ByVal a As Integer)
        Dim b
        b = Math.Sqrt(a)
        If (b - Fix(b)) > 0 Then
            b = Fix(b) + 1
        End If
        Return b
    End Function
End Class
