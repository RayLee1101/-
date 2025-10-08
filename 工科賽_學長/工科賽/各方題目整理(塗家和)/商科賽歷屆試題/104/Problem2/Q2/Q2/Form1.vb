Public Class Form1

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim w
        FileOpen(1, "in1.txt", OpenMode.Input)
        FileOpen(2, "in2.txt", OpenMode.Input)
        FileOpen(3, "out.txt", OpenMode.Output)
        For s = 1 To 2
            Dim k : Input(s, k)
            For r = 1 To k
                Dim g = LineInput(s)
                Dim Data() = Split(g, ",")
                For i = 1 To UBound(Data)
                    Data(i) = GCD(Data(i - 1), Data(i))
                Next
                w = w & Data(UBound(Data)) & vbNewLine
            Next
            w = w & vbNewLine
        Next
        Print(3, w)
    End Sub
    Function GCD(ByVal a As Integer, ByVal b As Integer)
        While a <> 0 And b <> 0
            If a > b Then
                Dim c = Fix(a / b)
                a -= (b * c)
            Else
                Dim c = Fix(b / a)
                b -= (a * c)
            End If
        End While
        If a = 0 Then
            Return b
        Else
            Return a
        End If
    End Function
End Class
