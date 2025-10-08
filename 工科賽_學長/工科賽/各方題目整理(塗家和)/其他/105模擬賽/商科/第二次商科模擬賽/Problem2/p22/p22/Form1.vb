Public Class Form1
    Dim map(8, 8), road, ans(4), rpt, ok
    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim w = ""
        FileOpen(1, "in1.txt", OpenMode.Input)
        FileOpen(2, "in2.txt", OpenMode.Input)
        FileOpen(3, "out.txt", OpenMode.Output)
        For ss = 1 To 2
            ReDim map(8, 8)
            For i = 1 To 8
                For j = 1 To 8
                    Input(ss, map(i, j))
                Next
            Next
            For i = 1 To 4
                ans(i) = Nothing
            Next
            For r = 1 To 4
                Dim st, en
                road = 0 : rpt = r
                Input(ss, st) : Input(ss, en)
                Call search(st, en)
                If ans(r) = Nothing Then
                    ans(r) = "沒路徑"
                End If
                w = w & ans(r) & vbNewLine
            Next
            w = w & vbNewLine
        Next
        Print(3, w)
        FileClose(1)
        FileClose(2)
        FileClose(3)
        Close()
    End Sub
    Sub search(ByVal st As Integer, ByVal en As Integer)
        If st = en And road = 3 Then
            ans(rpt) = "有路徑"
        Else
            For j = 1 To 8
                If map(st, j) = 1 And road < 3 Then
                    road += 1
                    Call search(j, en)
                    road -= 1
                End If
            Next
        End If
    End Sub
End Class
