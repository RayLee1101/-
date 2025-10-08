Public Class Form1

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim s1 = Val(T1.Text)
        Dim s2 = Val(T2.Text)
        Dim k = Val(T3.Text) - 1
        Dim a() : Dim b() : Dim c() : Dim ip = 0
        For i = 1 To k
            For j = 1 To k
                For z = 1 To k
                    If i + j = s1 And i + z = s2 Then
                        If i <> j And i <> z And z <> j Then
                            ip += 1
                            ReDim Preserve a(ip) : ReDim Preserve b(ip) : ReDim Preserve c(ip)
                            a(ip) = i : b(ip) = j : c(ip) = z
                        End If
                    End If
                Next
            Next
        Next
        T4.Text = ""
        If ip = 0 Then
            T4.Text &= "無解"
        End If
        For i = 1 To ip
            T4.Text &= ("A=" & a(i) & " B=" & b(i) & " C=" & c(i) & vbNewLine)
        Next
    End Sub
End Class
