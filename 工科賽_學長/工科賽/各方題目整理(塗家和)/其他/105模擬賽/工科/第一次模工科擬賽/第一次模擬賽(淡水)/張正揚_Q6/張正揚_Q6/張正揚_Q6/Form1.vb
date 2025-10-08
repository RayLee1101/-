Public Class Form1
    Dim t(81) As TextBox
    Dim a(81)
    Dim op, ed, win, ans, ans2
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
       

       

        For i = 1 To 81
            t(i).Visible = True
            a(i) = 0
            t(i).Text = ""
            t(i).BackColor = Color.White
        Next
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        If Val(TextBox1.Text) >= 20 And Val(TextBox1.Text) <= 50 Then
            Dim n = Val(TextBox1.Text)
           
            For i = 1 To 81
                If a(i) = 1 Then a(i) = 0 : t(i).BackColor = Color.White
                If t(i).BackColor = Color.LightGray Then a(i) = 0 : t(i).BackColor = Color.White : t(i).Text = ""
            Next
            Dim x
            For i = 1 To n
                Randomize()
                Do
                    x = Int(Rnd() * 81) + 1
                Loop Until a(x) = 0
                a(x) = 1
            Next
            For i = 1 To 81
                If a(i) = 0 Then
                    t(i).BackColor = Color.White
                ElseIf a(i) = 1 Then
                    t(i).BackColor = Color.Black
                End If
            Next
        Else
            MsgBox("20~50")
        End If

    End Sub

   
    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        For i = 1 To 9
            For j = 1 To 9
                t((i - 1) * 9 + j) = New TextBox
                Me.Controls.Add(t((i - 1) * 9 + j))
                t((i - 1) * 9 + j).Multiline = True
                t((i - 1) * 9 + j).Height = 40
                t((i - 1) * 9 + j).Width = 40
                t((i - 1) * 9 + j).Left = 20 + (j - 1) * 40
                t((i - 1) * 9 + j).Top = 20 + (i - 1) * 40
                t((i - 1) * 9 + j).Visible = False
            Next
        Next
        For i = 1 To 81
            a(i) = 0
        Next

    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        Dim x
        For I = 1 To 81
            If a(I) = 2 Or a(I) = 3 Or t(I).Text = "S" Or t(I).Text = "T" Then a(I) = 0 : t(I).Text = ""
            If t(I).BackColor = Color.LightGray Then a(I) = 0 : t(I).BackColor = Color.White : t(I).Text = ""
        Next
        Randomize()
        Do
            x = Int(Rnd() * 81) + 1
        Loop Until a(x) = 0
        a(x) = 2
        t(x).Text = "S"
        op = x
        Randomize()
        Do
            x = Int(Rnd() * 81) + 1
        Loop Until a(x) = 0
        a(x) = 3
        t(x).Text = "T"
        ed = x

    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        win = 0
        one(op, ed, "", 0, "")
        Dim x, y
        x = op : y = ed
        t(ed).BackColor = Color.LightGray
        t(op).BackColor = Color.LightGray
        a(ed) = 3
        If win = 0 Then
            For i = 1 To 81
                If t(i).BackColor = Color.LightGray Then
                    t(i).BackColor = Color.White
                    If a(i) = 2 Or a(i) = 3 Then

                    Else
                        a(i) = 0
                    End If
                End If

            Next
            Label2.Text = "No"
        Else
            For i = 1 To Len(ans2) - 1
                Select Case Mid(ans2, i, 1)
                    Case "U"
                        x = x - 9
                        a(x) = 4 : t(x).BackColor = Color.LightGray
                    Case "D"
                        x = x + 9
                        a(x) = 4 : t(x).BackColor = Color.LightGray
                    Case "L"
                        x = x - 1
                        a(x) = 4 : t(x).BackColor = Color.LightGray
                    Case "R"
                        x = x + 1
                        a(x) = 4 : t(x).BackColor = Color.LightGray
                End Select
            Next
            Label2.Text = "Yes"
        End If


    End Sub

    Sub one(ByVal x, ByVal y, ByVal z, ByVal n, ByVal l)
        System.Windows.Forms.Application.DoEvents()

        If x = y Then
            If win = 0 Then
                win = 1
                ans = n
                ans2 = l
            Else
                If n < ans Then ans = n : ans2 = l

            End If

        Else

            If x - 9 >= 1 Then
                If a(x - 9) <> 1 And a(x - 9) <> 4 And z <> "D" Then
                    a(x - 9) = 4
                    t(x - 9).BackColor = Color.Gray
                    one(x - 9, y, "U", n + 1, l & "U")
                    a(x - 9) = 0 : t(x - 9).BackColor = Color.White
                End If
            End If

            If x + 9 <= 81 Then
                If a(x + 9) <> 1 And a(x + 9) <> 4 And z <> "U" Then
                    a(x + 9) = 4
                    t(x + 9).BackColor = Color.Gray
                    one(x + 9, y, "D", n + 1, l & "D")
                    a(x + 9) = 0 : t(x + 9).BackColor = Color.White
                End If
            End If

            If x Mod 9 <> 1 Then
                If a(x - 1) <> 1 And a(x - 1) <> 4 And z <> "R" Then
                    a(x - 1) = 4
                    t(x - 1).BackColor = Color.Gray
                    one(x - 1, y, "L", n + 1, l & "L")
                    a(x - 1) = 0 : t(x - 1).BackColor = Color.White
                End If
            End If

            If x Mod 9 <> 0 Then
                If a(x + 1) <> 1 And a(x + 1) <> 4 And z <> "L" Then
                    a(x + 1) = 4
                    t(x + 1).BackColor = Color.Gray
                    one(x + 1, y, "R", n + 1, l & "R")
                    a(x + 1) = 0 : t(x + 1).BackColor = Color.White
                End If
            End If
            If a(x) = 4 Then a(x) = 0 : t(x).BackColor = Color.White
        End If

    End Sub

    Private Sub Button5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button5.Click
        End
    End Sub
End Class
