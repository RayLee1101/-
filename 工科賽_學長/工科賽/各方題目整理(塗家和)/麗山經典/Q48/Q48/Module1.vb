Module Module1

    Sub Main()
        Dim k1 = Console.ReadLine()
        While k1 <> ""
            Dim k2 = Console.ReadLine
            Dim a = cha(k1(0)) & cha(k1(1))
            Dim b = cha(k2(0)) & cha(k2(1))
            Dim c(4), o1, o2 : o1 = 0 : o2 = 0
            For i = 7 To 0 Step -1
                If a(i) = "1" And b(i) = "1" Then
                    c(1) = "1" & c(1)
                Else
                    c(1) = "0" & c(1)
                End If
                If a(i) = "1" Or b(i) = "1" Then
                    c(2) = "1" & c(2)
                Else
                    c(2) = "0" & c(2)
                End If
                If (o1 + Val(a(i)) + Val(b(i))) >= 2 Then
                    c(3) = (o1 + Val(a(i)) + Val(b(i))) - 2 & c(3)
                    o1 = 1
                Else
                    c(3) = (o1 + Val(a(i)) + Val(b(i))) & c(3)
                    o1 = 0
                End If
                If (Val(a(i)) - o2 - Val(b(i))) < 0 Then
                    c(4) = (Val(a(i)) - o2 - Val(b(i))) + 2 & c(4)
                    o2 = 1
                Else
                    c(4) = (Val(a(i)) - o2 - Val(b(i))) & c(4)
                    o2 = 0
                End If
            Next
            Dim w = "and=" & Val(c(1)) & vbNewLine
            w &= "or=" & Val(c(2)) & vbNewLine
            w &= "和=" & Val(c(3)) & vbNewLine
            w &= "差=" & Val(c(4)) & vbNewLine
            Console.Write(w)
            k1 = Console.ReadLine
        End While
    End Sub
    Function cha(ByVal s As Char)
        Dim kt, ans : ans = ""
        If IsNumeric(s) Then
            kt = Val(s)
        Else
            kt = Asc(s) - Asc("A") + 10
        End If
        While kt > 0
            ans = kt Mod 2 & ans
            kt = Fix(kt / 2)
        End While
        If Len(ans) < 4 Then
            ans = StrDup(4 - Len(ans), "0") & ans
        End If
        Return ans
    End Function
End Module
