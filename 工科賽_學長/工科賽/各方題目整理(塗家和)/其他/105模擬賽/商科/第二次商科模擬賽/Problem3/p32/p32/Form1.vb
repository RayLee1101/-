Public Class Form1

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim w = ""
        FileOpen(1, "in1.txt", OpenMode.Input)
        FileOpen(2, "in2.txt", OpenMode.Input)
        FileOpen(3, "out.txt", OpenMode.Output)
        For ss = 1 To 2
            Dim data = LineInput(ss)
            Dim gs = data
            Dim ans(), ip
            ip = 0 : ReDim ans(ip)
            For i = 1 To 5
                If Val(data(i - 1)) <> i Then
                    If data <> cha(data, data(0), i) Then
                        ip += 1 : ReDim Preserve ans(ip)
                        data = cha(data, data(0), i)
                        ans(ip) = data
                    End If
                    If data <> cha(data, data(0), data(i - 1)) Then
                        ip += 1 : ReDim Preserve ans(ip)
                        data = cha(data, data(0), data(i - 1))
                        ans(ip) = data
                    End If
                End If
            Next
            For i = UBound(ans) To 1 Step -1
                w = w & ans(i) & vbNewLine
            Next
            w = w & gs & vbNewLine & vbNewLine
        Next
        Print(3, w)
        FileClose(1)
        FileClose(2)
        FileClose(3)
        Close()
    End Sub
    Function cha(ByVal a As String, ByVal s1 As String, ByVal s2 As String)
        Dim k1, k2, ans : ans = ""
        If s1 = s2 Then
            Return a
        End If
        For i = 0 To Len(a) - 1
            If a(i) = s1 Then
                k1 = i + 1
            End If
            If a(i) = s2 Then
                k2 = i + 1
            End If
        Next
        Dim ks1 = k1 : Dim ks2 = k2
        k1 = Math.Max(ks1, ks2)
        k2 = Math.Min(ks1, ks2)
        If ks1 > ks2 Then
            ans = Mid(a, 1, k2 - 1) & a(ks1 - 1) & Mid(a, k2 + 1, k1 - k2 - 1) & a(ks2 - 1) & Mid(a, k1 + 1, Len(a) - k1)
        Else
            ans = Mid(a, 1, k2 - 1) & a(ks2 - 1) & Mid(a, k2 + 1, k1 - k2 - 1) & a(ks1 - 1) & Mid(a, k1 + 1, Len(a) - k1)
        End If
        Return ans
    End Function
End Class
