Public Class Form1

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim B(7)
        B(1) = "157" : B(2) = "204" : B(3) = "421" : B(4) = "442" : B(5) = "7198" : B(6) = "7323" : B(7) = "8573"
        Dim data = Replace(TextBox1.Text, "-", "")
        Dim rst
        Dim o As Boolean = False
        Dim k As Boolean = True
        If Len(data) <> 9 Then
            k = False
        Else
            Dim s1 = Mid(data, 4, 3)
            For i = 1 To 4
                If B(i) = s1 Then
                    o = True
                    rst = 1
                End If
            Next
            If o = False Then
                s1 = Mid(data, 4, 4)
                For i = 5 To 7
                    If B(i) = s1 Then
                        o = True
                        rst = 2
                    End If
                Next
                If o = False Then
                    k = False
                End If
            End If
        End If
        For i = 0 To 8
            If data(i) < "0" Or data(i) > "9" Then
                k = False
            End If
        Next
        If k = False Then
            TextBox2.Text = "輸入號碼不對"
            TextBox3.Text = "輸入號碼不對"
        Else
            Dim t1, t2
            Dim o1, o2
            t1 = 0 : t2 = 0
            For i = 0 To 8
                t1 += (Val(data(i)) * (10 - i))
            Next
            t1 = t1 Mod 11
            t1 = 11 - t1
            If t1 = 10 Then
                o1 = "X"
            ElseIf t1 = 11 Then
                o1 = "0"
            Else
                o1 = t1
            End If
            If rst = 1 Then
                TextBox2.Text = Mid(data, 1, 3) & "-" & Mid(data, 4, 3) & "-" & Mid(data, 7, 3) & "-" & o1
            Else
                TextBox2.Text = Mid(data, 1, 3) & "-" & Mid(data, 4, 4) & "-" & Mid(data, 8, 2) & "-" & o1
            End If
            data = "978" & data
            For i = 0 To 11
                If i Mod 2 = 0 Then
                    t2 += Val(data(i)) * 1
                Else
                    t2 += Val(data(i)) * 3
                End If
            Next
            t2 = t2 Mod 10
            If t2 = 0 Then
                o2 = 0
            Else
                o2 = 10 - t2
            End If
            data = Mid(data, 4, 9)
            If rst = 1 Then
                TextBox3.Text = "978" & Mid(data, 1, 3) & "-" & Mid(data, 4, 3) & "-" & Mid(data, 7, 3) & "-" & o2
            Else
                TextBox3.Text = "978" & Mid(data, 1, 3) & "-" & Mid(data, 4, 4) & "-" & Mid(data, 8, 2) & "-" & o2
            End If
        End If
    End Sub
End Class
