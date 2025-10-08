Public Class Form1
    Dim data(30000000), ks, ip
    Dim ok() As Date
    Private Sub MonthCalendar1_DateChanged(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DateRangeEventArgs) Handles MonthCalendar1.DateChanged
        Dim k As Date = MonthCalendar1.SelectionRange.Start
        Dim t = k.ToString
        Dim r() = Split(t, " ")
        Dim ans = Replace(r(0), "/", "")
        TextBox1.Text = data(ans)
    End Sub

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            ip = 0
            FileOpen(1, "in1.txt", OpenMode.Input)
            While Not EOF(1)
                Dim g = LineInput(1)
                ks = ks & g & vbNewLine
                Dim r() = Split(g, " ")
                data(Val(r(0))) = r(1)
                ip += 1
                ReDim Preserve ok(ip)
                If r(1) = "" Then
                    r(0) = Mid(r(0), 1, 4) & "/" & Mid(r(0), 5, 2) & "/" & Mid(r(0), 7, 2)
                    Dim kp As Date = r(0)
                    For i = 1 To ip
                        If kp = ok(i) Then
                            ok(i) = Nothing
                        End If
                    Next
                Else
                    r(0) = Mid(r(0), 1, 4) & "/" & Mid(r(0), 5, 2) & "/" & Mid(r(0), 7, 2)
                    ok(ip) = r(0)
                End If
            End While
            FileClose(1)
            MonthCalendar1.AnnuallyBoldedDates = ok
            Dim k As Date = MonthCalendar1.SelectionRange.Start
            Dim t = k.ToString
            Dim ts() = Split(t, " ")
            Dim ans = Replace(ts(0), "/", "")
            TextBox1.Text = data(ans)
        Catch ex As Exception
            FileOpen(1, "in1.txt", OpenMode.Output)
            FileClose(1)
        End Try
    End Sub

    Private Sub TextBox1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextBox1.TextChanged

    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim k As Date = MonthCalendar1.SelectionRange.Start
        ip += 1 : ReDim Preserve ok(ip)
        ok(ip) = k
        MonthCalendar1.AnnuallyBoldedDates = ok
        Dim t = k.ToString
        Dim r() = Split(t, " ")
        Dim ans = Replace(r(0), "/", "")
        data(ans) = TextBox1.Text
        Call save(ans, data(ans))
    End Sub
    Sub save(ByVal a As Integer, ByVal b As String)
        FileOpen(1, "in1.txt", OpenMode.Output)
        ks = ks & a & " " & b & vbNewLine
        Print(1, ks)
        FileClose(1)
    End Sub
    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Dim k As Date = MonthCalendar1.SelectionRange.Start
        Dim t = k.ToString
        Dim r() = Split(t, " ")
        Dim ans = Replace(r(0), "/", "")
        data(ans) = ""
        TextBox1.Text = data(ans)
        Call save(ans, data(ans))
        Dim kp As Date = Mid(ans, 1, 4) & "/" & Mid(ans, 5, 2) & "/" & Mid(ans, 7, 2)
        For i = 1 To ip
            If kp = ok(i) Then
                ok(i) = Nothing
            End If
        Next
        MonthCalendar1.AnnuallyBoldedDates = ok
    End Sub
End Class
