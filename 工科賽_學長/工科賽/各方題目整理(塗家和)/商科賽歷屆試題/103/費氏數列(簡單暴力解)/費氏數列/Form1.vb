Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim a(4180), count, b, c
        count = 1
        For i = 1 To 4180
            c = 1
            While c = 1
                b = change(count)
                c = cheack(b)
                count += 1
            End While
            a(i) = b
        Next
        Dim r, s, t
        FileOpen(1, "in1.txt", OpenMode.Input)
        FileOpen(2, "in2.txt", OpenMode.Input)
        FileOpen(3, "out.txt", OpenMode.Output)
        For ss = 1 To 2
            Input(ss, r)
            For i = 1 To r
                Input(ss, s)
                t = t & s & "=" & a(s) & vbNewLine
            Next
            t = t & vbNewLine
        Next
        Print(3, t)
    End Sub
    Function change(ByVal a As Integer) ' 反向輸出二進制!
        Dim ans, ip, ans2
        While a <> 0
            ans = ans & (a Mod 2)
            a = Fix(a / 2)
        End While
        For i = (Len(ans) - 1) To 0 Step -1
            ans2 = ans2 & ans(i)
        Next
        Return ans2
    End Function
    Function cheack(ByVal a As Object)
        Dim b As Integer = Len(a)
        Dim c, ans
        c = 0
        ans = 0
        For i = 0 To Len(a) - 1
            If a(i) = "0" Then
                c = 0
            Else
                c += 1
            End If
            If c = 2 Then
                ans = 1
                Exit For
            End If
        Next
        Return ans
    End Function
End Class
