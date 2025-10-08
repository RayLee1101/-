Public Class Form1

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim Z, I, M, L, ans, r, w
        Dim A(1000)
        ans = 0
        r = 0
        FileOpen(1, "test1.txt", OpenMode.Input)
        FileOpen(2, "result1.txt", OpenMode.Output)
        While 1
            Input(1, Z) : Input(1, I) : Input(1, M) : Input(1, L)
            ' w = w & "Z=" & Z & " I=" & I & " M=" & M & " L=" & L & vbNewLine
            If Z = 0 And I = 0 And M = 0 And L = 0 Then
                Exit While
            Else
                A(0) = L
                For j = 0 To 1000
                    A(j + 1) = ((Z * A(j)) + I) Mod M
                    ' w = w & A(j + 1) & vbNewLine
                    For k = 0 To j
                        If A(k) = A(j + 1) Then
                            '    w = w & "A(" & k & ")=" & A(k) & "  A(" & j + 1 & ")=" & A(j + 1) & vbNewLine
                            ans = 1
                            Exit For
                        End If
                    Next
                    If ans = 1 Then
                        w = w & j + 1 & vbNewLine
                        ans = 0
                        Exit For
                    End If
                Next
            End If
        End While
        Print(2, w)
    End Sub
End Class
