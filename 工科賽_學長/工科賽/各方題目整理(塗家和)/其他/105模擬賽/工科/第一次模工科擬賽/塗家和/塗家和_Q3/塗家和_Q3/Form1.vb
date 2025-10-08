Public Class Form1
    Dim time = 0
    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim k(4), w
        time += 1
        Dim p = Fix(Rnd() * 10)
        k(1) = (time * 10 + p) Mod 40
        k(2) = (k(1) + 8 + p) Mod 40
        k(3) = (k(1) + 16 + p) Mod 40
        k(4) = (k(1) + 24 + p) Mod 40
        For i = 1 To 40
            Dim o As Boolean = False
            For j = 1 To 4
                If k(j) = i Then
                    o = True
                End If
            Next
            If o = True Then
                w = w & "1"
            Else
                w = w & "0"
            End If
        Next
        TextBox1.Text = w
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Dim data = TextBox1.Text
        Dim k(1)
        Dim ip = 1
        k(1) = -1
        Dim w
        For i = 0 To Len(data) - 1
            If data(i) = "1" Then
                ip += 1
                ReDim Preserve k(ip)
                k(ip) = i
            End If
        Next
        If data(Len(data) - 1) <> "1" Then
            ip += 1
            ReDim Preserve k(ip)
            k(ip) = Len(data)
        End If
        For i = 2 To UBound(k)
            w = w & two(k(i) - k(i - 1) - 1) & " "
        Next
        TextBox2.Text = w
        w = Trim(w)
        TextBox3.Text = (Len(w) / Len(data)) * 100 & "%"
    End Sub
    Function two(ByVal a As Integer)
        If a = 0 Then
            Return "0"
        End If
        Dim k
        While a > 0
            k = (a Mod 2) & k
            a = Fix(a / 2)
        End While
        Return k
    End Function

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        Close()
    End Sub
End Class
