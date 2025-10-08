Public Class Form1
    Dim ar1 = {"957", "986"}
    Dim ar2 = {"157", "204", "421", "442", "7198", "7323", "8573"}
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim t = TextBox1.Text
        t = t.Replace("-", "")
        If t.Length <> 9 Then
            MsgBox("錯誤的輸入")
            Exit Sub
        End If
        Dim b = False
        For Each i In ar1
            b = b Or t.Contains(i)
        Next
        If Not b Then
            MsgBox("錯誤的輸入")
            Exit Sub
        End If
        For Each i In ar2
            b = b Or t.Contains(i)
        Next
        If Not b Then
            MsgBox("錯誤的輸入")
            Exit Sub
        End If
        TextBox2.Text = ISBN10(t)
        TextBox3.Text = ISBN13(t)
    End Sub
    Function ISBN10(ByVal s$)
        Dim c% = 0
        For i = 0 To s.Length - 1
            c += Val(s(i)) * (10 - i)
        Next
        c = c Mod 11
        c = 11 - c
        Select Case c
            Case 10
                s &= "-X"
            Case 11
                s &= "-0"
            Case Else
                s &= "-" & c
        End Select
        For Each i In ar1
            If s.Contains(i) Then
                s = s.Insert(s.IndexOf(i) + i.Length, "-")
                Exit For
            End If
        Next
        For Each i In ar2
            If s.Contains(i) Then
                s = s.Insert(s.IndexOf(i) + i.Length, "-")
                Exit For
            End If
        Next
        Return s
    End Function
    Function ISBN13(ByVal s$)
        s = "978" & s
        Dim ar = {1, 3}
        Dim c% = 0
        For i = 0 To s.Length - 1
            c += Val(s(i)) * ar(i Mod 2)
        Next
        c = c Mod 10
        c = 10 - c
        s &= "-" & c
        For Each i In ar1
            If s.Contains(i) Then
                s = s.Insert(s.IndexOf(i) + i.Length, "-")
                Exit For
            End If
        Next
        For Each i In ar2
            If s.Contains(i) Then
                s = s.Insert(s.IndexOf(i) + i.Length, "-")
                Exit For
            End If
        Next
        s = s.Insert(3, "-")
        Return s
    End Function
End Class
