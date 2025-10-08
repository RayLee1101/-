Public Class Form1
    Dim M(8, 8)
    Dim used(8) As Boolean
    Dim a, b
    Dim ans As Integer = 0
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim w
        FileOpen(1, "in1.txt", OpenMode.Input)
        FileOpen(2, "in2.txt", OpenMode.Input)
        FileOpen(3, "out.txt", OpenMode.Output)
        For ss = 1 To 2
            For i = 1 To 8
                For j = 1 To 8
                    Input(ss, M(i, j))
                Next
            Next
            For i = 1 To 4
                Input(ss, a) : Input(ss, b)
                back(a)
                If ans = 3 Then
                    w = w & "有路徑"
                Else
                    w = w & "沒路徑"
                End If
                w = w & vbNewLine
                For j = 1 To 8
                    used(j) = 0
                Next
                ans = 0
            Next
            w = w & vbNewLine
        Next
        Print(3, w)
    End Sub
    Private Sub back(ByVal n As Integer)
        If n = b Then
            ans += 1
        Else
            For i = 1 To 8
                If M(n, i) = 1 And used(i) = 0 Then
                    used(i) = 1
                    back(i)
                    used(i) = 0
                End If
            Next
        End If
    End Sub
End Class
