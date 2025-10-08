Imports System.Numerics
Public Class Form1

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim data = Split(Trim(T1.Text), vbCrLf)
        For i = 0 To UBound(data)
            data(i) = Val(data(i))
        Next
        Dim nc As BigInteger = 1 : Dim np As BigInteger = Val(data(UBound(data)))
        For i = UBound(data) - 1 To 0 Step -1
            nc += (np * data(i))
            Dim k = nc
            nc = np
            np = k
        Next
        Dim gcd = BigInteger.GreatestCommonDivisor(nc, np)
        nc /= gcd
        np /= gcd
        T2.Text = nc.ToString
        T3.Text = np.ToString
    End Sub
End Class
