Public Class Form1

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        FileOpen(1, "data.in", OpenMode.Input)
        FileOpen(2, "data.out", OpenMode.Output)
        Dim d1, p1 : Dim D, P As String
        Input(1, d1)
        Input(1, D)
        Input(1, p1)
        Input(1, P)
        Dim E1 = D & StrDup(p1 - 1, "0")
        Dim R = cha2(cha1(E1) Mod cha1(P))
        R = StrDup(p1 - Len(R) - 1, "0") & R
        Print(2, "R=" & R & vbNewLine)
        Print(2, "S=" & D & R)
        FileClose(1)
        FileClose(2)
        Close()
    End Sub
    Private Function cha1(ByVal s As String)
        Dim ans As Long = 0
        For i = Len(s) - 1 To 0 Step -1
            ans += (Val(s(i)) * (2 ^ (Len(s) - 1 - i)))
        Next
        Return ans
    End Function
    Private Function cha2(ByVal a As Integer)
        Dim s As String = ""
        While a > 0
            s = ((a Mod 2) & s)
            a = Fix(a / 2)
        End While
        Return s
    End Function
End Class
