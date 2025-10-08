Imports System.Numerics

Public Class Form1

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim w = ""
        FileOpen(1, "in1.txt", OpenMode.Input)
        FileOpen(2, "in2.txt", OpenMode.Input)
        FileOpen(3, "out.txt", OpenMode.Output)
        For ss = 1 To 2
            Dim s = LineInput(ss)
            For r As Integer = 1 To s
                Dim B, P, M As BigInteger
                Dim k1, k2, k3
                Input(ss, k1) : Input(ss, k2) : Input(ss, k3)
                BigInteger.TryParse(k1, B)
                BigInteger.TryParse(k2, P)
                BigInteger.TryParse(k3, M)
                Dim ans As BigInteger
                BigInteger.DivRem(BigInteger.Pow(B, P), M, ans)
                w = w & ans.ToString & vbNewLine
            Next
            w = w & vbNewLine
        Next
        Print(3, w)
        FileClose(1)
        FileClose(2)
        FileClose(3)
        Close()
    End Sub
End Class
