Module Module1
    Dim ans(), ip, cash, map(,)
    Dim gst As ArrayList = New ArrayList
    Dim answ() As ArrayList
    Sub Main()
        While 1
            Dim n = ""
            While n = Nothing
                n = Val(Console.ReadLine)
            End While
            ReDim map(n, n)
            For i As Integer = 1 To n
                Dim r() = Split(Console.ReadLine, " ")
                For j = 0 To UBound(r)
                    map(i, j + 1) = Val(r(j))
                Next
            Next
            ip = 0
            ReDim ans(ip), answ(ip)
            cash = Val(map(1, 1))
            Call Go(1, 1)
            Dim max = 0
            Dim ot = 0
            For i = 1 To UBound(ans)
                If max < ans(i) Then
                    max = ans(i)
                    ot = i
                End If
            Next
            Console.WriteLine(max)
        End While
    End Sub
    Sub Go(ByVal x As Integer, ByVal y As Integer)
        If x = UBound(map, 1) And y = UBound(map, 2) Then
            ip += 1
            ReDim Preserve ans(ip), answ(ip)
            ans(ip) = cash
            answ(ip) = New ArrayList(gst)
        Else
            If x + 1 <= UBound(map, 1) Then
                cash += map(x + 1, y)
                gst.Add(x + 1 & " " & y)
                Call Go(x + 1, y)
                gst.Remove(x + 1 & " " & y)
                cash -= map(x + 1, y)
            End If
            If y + 1 <= UBound(map, 2) Then
                cash += map(x, y + 1)
                gst.Add(x & " " & y + 1)
                Call Go(x, y + 1)
                gst.Remove(x & " " & y + 1)
                cash -= map(x, y + 1)
            End If
        End If
    End Sub
End Module
