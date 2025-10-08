Public Class Form1
    Dim sh(6)
    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim w = ""
        FileOpen(1, "in1.txt", OpenMode.Input)
        FileOpen(2, "in2.txt", OpenMode.Input)
        FileOpen(3, "out.txt", OpenMode.Output)
        sh(1) = "XXL" : sh(2) = "XL" : sh(3) = "L" : sh(4) = "M" : sh(5) = "S" : sh(6) = "XS"
        For ss = 1 To 2
            Dim s = LineInput(ss)
            For k As Integer = 1 To s
                Dim m, n, ans
                Input(ss, m) : Input(ss, n) : ans = 0
                Dim p(2, n), ps(6), rk(6)
                For i = 1 To 6
                    ps(i) = 0
                    rk(i) = m / 6
                Next
                For i = 1 To n
                    Input(ss, p(1, i)) : Input(ss, p(2, i))
                    ps(check(p(1, i))) += 1 : ps(check(p(2, i))) += 1
                Next
                For i = 1 To n
                    If rk(check(p(1, i))) > 0 Or rk(check(p(2, i))) > 0 Then
                        If rk(check(p(1, i))) = 0 Then
                            rk(check(p(2, i))) -= 1
                        ElseIf rk(check(p(2, i))) = 0 Then
                            rk(check(p(1, i))) -= 1
                        ElseIf ps(check(p(1, i))) > ps(check(p(2, i))) Then
                            rk(check(p(2, i))) -= 1
                        Else
                            rk(check(p(1, i))) -= 1
                        End If
                    Else
                        ans = 1
                        Exit For
                    End If
                Next
                If ans Then
                    w = w & "NO"
                Else
                    w = w & "YES"
                End If
                w = w & vbNewLine
            Next
            w = w & vbNewLine
        Next
        Print(3, w)
        FileClose(1)
        FileClose(2)
        FileClose(3)
        Close()
    End Sub
    Function check(ByVal s As String)
        For i = 1 To 6
            If s = sh(i) Then
                Return i
            End If
        Next
        Return -1
    End Function
End Class
