Imports System.Numerics
Public Class Form1

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim nc, np As BigInteger
        BigInteger.TryParse(T1.Text, nc)
        BigInteger.TryParse(T2.Text, np)
        Dim w = nc.ToString & "/" & np.ToString & "="
        Dim o As Boolean = False
        While nc <> 1
            Dim k = np / nc
            If o = True Then
                w = w & "+"
            End If
            w &= "1" & "/" & (k + 1).ToString
            nc = (nc * (k + 1)) - np
            np = np * (k + 1)
            Dim ps = BigInteger.GreatestCommonDivisor(nc, np)
            nc /= ps : np /= ps
            o = True
        End While
        If o = True Then
            w = w & "+"
        End If
        w = w & nc.ToString & "/" & np.ToString
        L1.Text = w
        L1.Visible = True
    End Sub
End Class
