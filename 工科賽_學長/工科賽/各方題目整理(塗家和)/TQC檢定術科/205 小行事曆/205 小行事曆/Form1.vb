Imports System.IO
Public Class Form1
    Dim data(), ip, w
    Dim ndate() As DateTime
    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            FileOpen(1, "in1.txt", OpenMode.Input)
            ip = 0
            While Not EOF(1)
                ip += 1
                ReDim Preserve ndate(ip), data(ip)
                Dim r() = Split(LineInput(1), " ")
                ndate(ip) = r(0) : data(ip) = r(1)
                w = w & ndate(ip) & " " & data(ip) & vbNewLine
                If data(ip) = Nothing Then
                    For i = 1 To ip
                        If ndate(i) = ndate(ip) Then
                            ndate(i) = Nothing
                        End If
                    Next
                    ' ndate(ip) = Nothing
                End If
            End While
            M1.AnnuallyBoldedDates = ndate
            FileClose(1)
        Catch ex As Exception
            File.Create("in1.txt")
        End Try
        Dim g As DateTime = Mid(M1.SelectionRange.ToString, 24, 10)
        Dim ans = ""
        For i = 1 To ip
            If ndate(i) = g Then
                ans = data(i)
            End If
        Next
        ans = Replace(ans, "|", " ")
        ans = Replace(ans, "*", vbCrLf)
        T1.Text = ans
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim kt = T1.Text
        kt = Replace(kt, " ", "|")
        kt = Replace(kt, vbCrLf, "*")
        w = w & Mid(M1.SelectionRange.ToString, 24, 10) & " " & kt & vbNewLine
        ip += 1
        ReDim Preserve ndate(ip), data(ip)
        ndate(ip) = Mid(M1.SelectionRange.ToString, 24, 10)
        data(ip) = kt
        M1.AnnuallyBoldedDates = ndate
        Call save()
    End Sub

    Private Sub M1_DateChanged(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DateRangeEventArgs) Handles M1.DateChanged
        Dim g As DateTime = Mid(M1.SelectionRange.ToString, 24, 10)
        Dim ans = ""
        For i = 1 To ip
            If ndate(i) = g Then
                ans = data(i)
            End If
        Next
        ans = Replace(ans, "|", " ")
        ans = Replace(ans, "*", vbCrLf)
        T1.Text = ans
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        T1.Text = ""
        w = w & Mid(M1.SelectionRange.ToString, 24, 10) & " " & T1.Text & vbNewLine
        Dim kr As DateTime = Mid(M1.SelectionRange.ToString, 24, 10)
        For i = 1 To ip
            If ndate(i) = kr Then
                ndate(i) = Nothing
            End If
        Next
        Call save()
        M1.AnnuallyBoldedDates = ndate
    End Sub
    Sub save()
        FileOpen(1, "in1.txt", OpenMode.Output)
        Print(1, w)
        FileClose(1)
    End Sub
End Class
