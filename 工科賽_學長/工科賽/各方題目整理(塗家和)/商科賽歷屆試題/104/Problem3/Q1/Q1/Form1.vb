Public Class Form1

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim w
        FileOpen(1, "in1.txt", OpenMode.Input)
        FileOpen(2, "in2.txt", OpenMode.Input)
        FileOpen(3, "out.txt", OpenMode.Output)
        For s = 1 To 2
            Dim k : Input(s, k)
            For r = 1 To k
                Dim data : Input(s, data) : data = Val(data)
                w = w & ans(data) & vbNewLine
            Next
            w = w & vbNewLine
        Next
        Print(3, w)
    End Sub
    Function ans(ByVal a As Integer)
        Dim k = 0
        While a <> 0
            If a Mod 2 = 1 Then
                k += 1
            End If
            a = Fix(a / 2)
        End While
        Return k
    End Function
End Class
