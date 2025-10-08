Public Class Form1
    Dim used(8) As Boolean
    Dim solution() As String = {"肉", "菜", "蛋", "果", "魚", "蝦", "豆", "菇"}
    Dim B() As String = {"14", "17", "18", "23", "25", "27", "28", "34", "36", "38", "45", "47", "48", "56", "57", "58", "67", "78"}
    Dim now(8) As Integer
    Dim r As Integer
    Dim w, p, no, ans
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim f
        no = 0
        FileOpen(1, "in1.txt", OpenMode.Input)
        FileOpen(2, "in2.txt", OpenMode.Input)
        FileOpen(3, "out.txt", OpenMode.Output)
        Input(1, f)
        r = f
        backstrack(1)
        ans = ans & no & vbNewLine & vbNewLine
        no = 0
        Input(2, f)
        r = f
        backstrack(1)
        ans = ans & no
        Print(3, ans)
    End Sub
    Private Sub backstrack(ByVal n As Integer)
        If n = r + 1 Then
            Call cheack()
        Else
            For i = 1 To r
                If used(i) = False Then
                    used(i) = True
                    now(n) = i
                    backstrack(n + 1)
                    used(i) = False
                End If
            Next
        End If
    End Sub
    Private Sub cheack()
        p = 0
        For i = 1 To r - 1
            For j = 0 To 17
                If (now(i) & now(i + 1)) = B(j) Then
                    p = 1
                    Exit For
                End If
            Next
            If p = 1 Then
                Exit For
            End If
        Next
        If p = 0 Then
            For i = r To 2 Step -1
                For j = 0 To 17
                    If (now(i) & now(i - 1)) = B(j) Then
                        p = 1
                        Exit For
                    End If
                Next
                If p = 1 Then
                    Exit For
                End If
            Next
        End If
        If p = 0 Then
            no += 1
            For i = 1 To r
                ans = ans & solution(now(i) - 1)
            Next
            ans = ans & vbNewLine
        End If
    End Sub
End Class
