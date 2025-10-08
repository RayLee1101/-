Public Class Form1
    Dim b(50), Ans(1000), AnsS(1000), ip, w
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        FileOpen(1, "in1.txt", OpenMode.Input)
        FileOpen(2, "in2.txt", OpenMode.Input)
        FileOpen(3, "out.txt", OpenMode.Output)
        Dim a, max
        For ss = 1 To 2
            Input(ss, a)
            Call Clear()
            ip = 1 : max = 0
            For i = 1 To a
                b(i) = LineInput(ss)
                Call Str(i)
            Next
            For i = 1 To ip
                If Ans(i) > max Then
                    max = Ans(i)
                End If
            Next
            For i = 1 To ip
                If Ans(i) = max Then
                    w = w & AnsS(i) & "  " & max & vbNewLine
                End If
            Next
            w = w & vbNewLine
        Next
        Print(3, w)
    End Sub
    Private Sub Str(ByVal a As Integer)
        Dim k
        For i = 0 To Len(b(a)) - 1
            k = 0
            If b(a)(i) <> "，" And b(a)(i) <> "、" And b(a)(i) <> "；" And b(a)(i) <> "！" And b(a)(i) <> "?" And b(a)(i) <> "。" Then
                For j = 1 To ip
                    If AnsS(j) = b(a)(i) Then
                        k = j
                    End If
                Next
                If k = 0 Then
                    AnsS(ip) = b(a)(i)
                    Ans(ip) += 1
                    ip += 1
                Else
                    Ans(k) += 1
                End If
            End If
        Next
    End Sub
    Private Sub Clear()
        For i = 1 To 1000
            Ans(i) = 0
            AnsS(i) = ""
        Next
    End Sub
End Class
