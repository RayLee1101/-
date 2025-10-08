Public Class Form1
    Dim b(50), Ans(1000), Anss(1000), ip, a
    Dim r As String
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        FileOpen(1, "in1.txt", OpenMode.Input)
        FileOpen(2, "in2.txt", OpenMode.Input)
        FileOpen(3, "out.txt", OpenMode.Output)
        Dim max, w
        For ss = 1 To 2
            Input(ss, a)
            r = "" : ip = 1 : max = 0
            For i = 1 To a
                b(i) = LineInput(ss)
            Next
            Call Str()
            For i = 1 To ip
                If Ans(i) > max Then
                    max = Ans(i)
                End If
            Next
            For i = 1 To ip
                If Ans(i) = max Then
                    w = w & Anss(i) & " " & max & vbNewLine
                End If
                w = w & vbNewLine
            Next
            w = w & vbNewLine
            Call Clear()
        Next
        TextBox1.Text = w
    End Sub
    Private Sub Str()
        Dim g, k
        For i = 1 To a
            r = r & b(i)
        Next
        For i = 0 To Len(r) - 2
            k = 0
            If r(i) <> "，" And r(i) <> "。" And r(i) <> "；" And r(i) <> "、" And r(i) <> "！" And r(i) <> "？" And r(i + 1) <> "，" And r(i + 1) <> "。" And r(i + 1) <> "；" And r(i + 1) <> "、" And r(i + 1) <> "！" And r(i + 1) <> "？" Then
                g = r(i) & r(i + 1)
                For j = 1 To ip
                    If AnsS(j) = g Then
                        k = j
                    End If
                Next
                If k = 0 Then
                    AnsS(ip) = g
                    Ans(ip) += 1
                    ip += 1
                Else
                    Ans(k) += 1
                End If
            End If
        Next
    End Sub
    Private Sub Clear()
        For i = 0 To 1000
            Ans(i) = 0
            AnsS(i) = ""
        Next
    End Sub
End Class
