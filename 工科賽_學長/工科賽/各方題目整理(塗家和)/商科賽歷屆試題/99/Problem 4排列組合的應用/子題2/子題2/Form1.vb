Public Class Form1
    Dim B(8) As Integer
    Dim solution(8) As String
    Dim used(8) As Boolean
    Dim A(8) As String
    Dim r As Integer
    Dim w, money, ans
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        FileOpen(1, "in1.txt", OpenMode.Input)
        FileOpen(2, "in2.txt", OpenMode.Input)
        FileOpen(3, "out.txt", OpenMode.Output)
        Input(1, money)
        For i = 1 To 8
            Input(1, solution(i)) : Input(1, B(i))
        Next
        For i = 1 To 8
            Call clear()
            r = i
            C(8, 1)
        Next
        ans = ans & vbNewLine
        Input(2, money)
        For i = 1 To 8
            Input(2, solution(i)) : Input(2, B(i))
        Next
        For i = 1 To 8
            Call clear()
            r = i
            C(8, 1)
        Next
        Print(3, ans)
    End Sub
    Private Sub C(ByVal m As Integer, ByVal n As Integer)
        If n = r + 1 Then
            Call check()
        Else
            For i = 1 To m
                If used(i) = 0 Then
                    used(i) = 1
                    A(n) = i
                    C(m, n + 1)
                    For j = i + 1 To m
                        used(j) = 0
                    Next
                End If
            Next
        End If
    End Sub
    Private Sub check()
        Dim total As Integer
        For i = 1 To r
            total += B(A(i))
        Next
        If total < money Then
            For i = 1 To r
                ans = ans & solution(A(i)) & " "
            Next
            ans = ans & total & vbNewLine
        End If
    End Sub
    Private Sub clear()
        For i = 1 To 8
            used(i) = 0
        Next
    End Sub
End Class
