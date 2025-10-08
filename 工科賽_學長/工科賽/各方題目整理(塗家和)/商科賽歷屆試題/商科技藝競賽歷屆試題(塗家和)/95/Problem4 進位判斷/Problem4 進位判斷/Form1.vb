Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        FileOpen(1, "test4.txt", OpenMode.Input)
        FileOpen(2, "result.txt", OpenMode.Output)
        Dim a, b, c, d, ans, l, k, w
        Dim D1(10), D2(10), D3(10)
        While 1
            Input(1, a) : Input(1, b)
            If a = 0 And b = 0 Then
                Exit While
            Else
                ans = 0 : d = 0
                l = ilen(a)
                If l < ilen(b) Then
                    l = ilen(b)
                End If
                For i = 1 To 10
                    D1(i) = 0 : D2(i) = 0 : D3(i) = 0
                Next
                For i = 1 To ilen(a)
                    c = a Mod 10
                    a = Fix(a / 10)
                    D1(i) = c
                Next
                For i = 1 To ilen(b)
                    c = b Mod 10
                    b = Fix(b / 10)
                    D2(i) = c
                Next
                For i = 1 To l
                    k = D1(i) + D2(i) + D3(i)
                    If k >= 10 Then
                        D3(i + 1) = 1
                        ans += 1
                    End If
                Next
                w = w & ans & vbNewLine
            End If
        End While
        Print(2, w)
    End Sub
    Function ilen(ByVal a)
        For i = 1 To 1000
            a = a / 10
            If a < 1 Then
                Return i
            End If
        Next
    End Function
End Class
