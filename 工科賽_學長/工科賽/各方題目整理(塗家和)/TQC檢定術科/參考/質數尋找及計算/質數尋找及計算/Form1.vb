Public Class Form1
    Dim n(32767) As Boolean
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim k = Val(T1.Text)
        If IsNumeric(T1.Text) = False Then
            MsgBox("請輸入數值")
        ElseIf k < 2 Or k > 32767 Then
            MsgBox("就說了N要介於2跟32767，不要鬧了")
        Else
            Dim count = 0
            Dim sum = 0
            Dim max = 0
            For i = 2 To k
                If n(i) Then
                    count += 1
                    sum += i
                    max = i
                End If
            Next
            T2.Text = count
            T3.Text = sum
            T4.Text = max
        End If
    End Sub
    Function check(ByVal a As Integer)
        For i = 2 To Math.Sqrt(a)
            If a Mod i = 0 Then
                Return False
            End If
        Next
        Return True
    End Function

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        For i = 2 To 32767
            n(i) = check(i)
        Next
    End Sub
End Class
