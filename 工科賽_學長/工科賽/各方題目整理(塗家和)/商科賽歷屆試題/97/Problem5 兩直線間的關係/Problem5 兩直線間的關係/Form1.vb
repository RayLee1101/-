Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim a(4) As Point
        Dim m1, m2, b1, b2, w
        FileOpen(1, "test5.txt", OpenMode.Input)
        FileOpen(2, "result5.txt", OpenMode.Output)
        While Not EOF(1)
            For i = 1 To 4
                Input(1, a(i).X) : Input(1, a(i).Y)
            Next
            m1 = (a(2).Y - a(1).Y) / (a(2).X - a(1).X)
            m2 = (a(4).Y - a(3).Y) / (a(4).X - a(3).X)
            b1 = a(1).Y - (a(1).X * m1)
            b2 = a(3).Y - (a(3).X * m2)
            If m1 <> m2 Then
                w = w & "I" & vbNewLine
            Else
                If b1 = b2 Then
                    w = w & "L" & vbNewLine
                Else
                    w = w & "N" & vbNewLine
                End If
            End If
        End While
        Print(2, w)
    End Sub
End Class
