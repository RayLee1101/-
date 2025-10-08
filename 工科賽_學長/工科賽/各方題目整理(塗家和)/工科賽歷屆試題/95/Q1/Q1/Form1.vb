Public Class Form1
    Dim all(1), max(3)

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim a = Val(T1.Text)
        If a > UBound(all) Then
            Dim k = UBound(all)
            ReDim Preserve all(a)
            For i = k + 1 To a
                Dim o As Boolean
                o = False
                For j = 2 To Fix(Math.Sqrt(i))
                    If i Mod j = 0 Then
                        o = True
                        Exit For
                    End If
                Next
                If o = True Then
                    all(i) = False
                Else
                    all(i) = True
                End If
            Next
        End If
        Dim c = 3, ans
        For i = a - 1 To 1 Step -1
            If c > 0 And all(i) = True Then
                max(c) = i
                ans += 1
                c -= 1
            ElseIf all(i) = True Then
                ans += 1
            End If
        Next
        T2.Text = ans
        T3.Text = max(1) : T4.Text = max(2) : T5.Text = max(3)
    End Sub

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        all(1) = False
    End Sub
End Class
