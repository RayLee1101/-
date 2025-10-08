Module Module1
    Dim ans(), ip
    Dim s() As String
    Dim visit() As Boolean
    Sub Main()
        Dim Data = Console.ReadLine()
        While Data <> ""
            Dim r() = Split(Data, " ")
            Dim N = Val(r(0))
            r(1) = Replace(r(1), "}", "") : r(1) = Replace(r(1), "{", "")
            s = Split(r(1), ",")
            ReDim visit(UBound(s))
            ip = 1 : ReDim ans(ip)
            ans(ip) = ""
            For i = 1 To N
                Call creat(i, 0)
            Next
            Dim w = ""
            For i = 1 To UBound(ans)
                w &= "{" & ans(i) & "}" & ","
            Next
            Console.WriteLine(Mid(w, 1, Len(w) - 1))
            Data = Console.ReadLine
        End While
    End Sub
    Sub creat(ByVal r As Integer, ByVal k As Integer)
        If r > 0 Then
            For i = k To UBound(visit)
                If visit(i) = False Then
                    visit(i) = True
                    Call creat(r - 1, i + 1)
                    visit(i) = False
                End If
            Next
        Else
            ip += 1
            ReDim Preserve ans(ip)
            For i = 0 To UBound(visit)
                If visit(i) = True Then
                    ans(ip) &= (s(i) & ",")
                End If
            Next
            ans(ip) = Mid(ans(ip), 1, Len(ans(ip)) - 1)
        End If
    End Sub

End Module
