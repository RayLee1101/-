Imports System.Numerics

Public Class Form1

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim w = ""
        FileOpen(1, "in1.txt", OpenMode.Input)
        FileOpen(2, "in2.txt", OpenMode.Input)
        FileOpen(3, "out.txt", OpenMode.Output)
        For ss = 1 To 2
            Dim k = LineInput(ss)
            For r As Integer = 1 To k
                Dim data
                data = LineInput(ss)
                Dim k1, k2 As String
                Dim g() = Split(data, " ")
                k1 = g(0) : k2 = g(1)
                Dim b1, b2, ans As BigInteger
                BigInteger.TryParse(k1, b1)
                BigInteger.TryParse(k2, b2)
                ans = b1 * b2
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
