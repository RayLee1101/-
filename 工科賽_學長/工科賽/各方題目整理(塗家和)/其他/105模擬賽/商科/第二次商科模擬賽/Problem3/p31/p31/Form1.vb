Public Class Form1

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim w = ""
        FileOpen(1, "in1.txt", OpenMode.Input)
        FileOpen(2, "in2.txt", OpenMode.Input)
        FileOpen(3, "out.txt", OpenMode.Output)
        For ss = 1 To 2
            Dim data As String = LineInput(ss)
            Dim ans(8)
            ans(8) = data
            For i = 7 To 1 Step -1
                data = mov(data, i)
                ans(i) = data
            Next
            For i = 1 To 7
                For j = i + 1 To 7
                    If ans(i) = ans(j) Then
                        ans(j) = Nothing
                    End If
                Next
            Next
            For i = 1 To 8
                If ans(i) <> Nothing Then
                    w = w & ans(i) & vbNewLine
                End If
            Next
            w = w & vbNewLine
        Next
        Print(3, w)
        FileClose(1)
        FileClose(2)
        FileClose(3)
        Close()
    End Sub
    Function mov(ByVal a As String, ByVal k As String)
        Dim p, ans
        For i = 0 To Len(a) - 1
            If a(i) = k Then
                p = i + 1
            End If
        Next
        ans = Mid(a, p, 1) & Mid(a, 1, p - 1) & Mid(a, p + 1, Len(a) - p)
        Return ans
    End Function
End Class
