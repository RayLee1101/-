Module Module1

    Sub Main()

        While 1
            Dim k = Val(Console.ReadLine)
            Dim X(), Y(), ip, w
            ip = 0
            w = ""
            w = w & "Count X Y" & vbNewLine
            For i = 1 To Math.Sqrt(k)
                If Math.Sqrt(k - i ^ 2) = Fix(Math.Sqrt(k - i ^ 2)) And Math.Sqrt(k - i ^ 2) <> 0 Then
                    ip += 1
                    ReDim X(ip) : ReDim Y(ip)
                    X(ip) = i : Y(ip) = Math.Sqrt(k - i ^ 2)
                    w = w & ip & " " & X(ip) & " " & Y(ip) & vbNewLine
                End If
            Next
            If ip > 0 Then
                w = w & "There are " & ip & " possible answers."
            Else
                w = w & "Sorry,No answer found."
            End If
            Console.WriteLine(w)
        End While
    End Sub

End Module
