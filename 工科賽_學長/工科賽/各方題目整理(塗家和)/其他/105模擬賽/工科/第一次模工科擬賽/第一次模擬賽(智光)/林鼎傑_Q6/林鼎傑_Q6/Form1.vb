Public Class Form1
    Dim adj(8, 8) As Object
    Dim ar As New ArrayList
    Dim S, T As Integer
    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        For i = 0 To 8
            For j = 0 To 8
                Dim l As New Label()
                adj(i, j) = False
                l.AutoSize = False
                l.Size = New Size(50, 50)
                l.BackColor = Color.White
                l.Name = "R" & i & "_" & j
                l.Margin = New Padding(0)
                l.Font = New Font("arial", 30)
                l.Visible = False
                l.BorderStyle = BorderStyle.FixedSingle
                F.Controls.Add(l)
            Next
        Next
        ar.Clear()
        ar.AddRange(Enumerable.Range(0, 81).ToArray())
    End Sub

    Private Sub Button5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button5.Click
        End
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        re()
    End Sub
    Function C(ByVal x%, ByVal y%) As Control
        Return F.Controls("R" & x & "_" & y)
    End Function

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        re()
        ar.Clear()
        Dim n = Val(TextBox1.Text)
        If n < 20 Or n > 50 Then MsgBox("錯誤的輸入") : Exit Sub
        Dim r As New Random
        ar.AddRange(Enumerable.Range(0, 81).ToArray())
        For i = 0 To n - 1
            Dim tmpp = r.Next(0, ar.Count)
            Dim tmp = ar(tmpp)
            C(tmp Mod 9, tmp \ 9).BackColor = Color.Black
            adj(tmp Mod 9, tmp \ 9) = True
            ar.RemoveAt(tmpp)
        Next
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        Label3.Text = ""
        
        Dim r As New Random
        If CStr(adj(S Mod 9, S \ 9)) = "S" Then adj(S Mod 9, S \ 9) = False
        If CStr(adj(T Mod 9, T \ 9)) = "T" Then adj(T Mod 9, T \ 9) = False
        If C(S Mod 9, S \ 9).Text = "S" Then C(S Mod 9, S \ 9).Text = ""
        If C(T Mod 9, T \ 9).Text = "T" Then C(T Mod 9, T \ 9).Text = ""
        For i = 0 To 8
            For j = 0 To 8
                If C(i, j).BackColor = Color.Gray Then
                    C(i, j).BackColor = Color.White
                End If
                If C(i, j).BackColor = Color.Black Then
                    adj(i, j) = True
                End If
                If C(i, j).BackColor = Color.White Then
                    adj(i, j) = False
                End If
            Next
        Next
        S = ar(r.Next(0, ar.Count))
        adj(S Mod 9, S \ 9) = "S"
        C(S Mod 9, S \ 9).Text = "S"
        T = ar(r.Next(0, ar.Count))
        Do Until T <> S
            T = ar(r.Next(0, ar.Count))
        Loop
        
        adj(T Mod 9, T \ 9) = "T"
        C(T Mod 9, T \ 9).Text = "T"
    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        Dim rote As New Queue
        rote.Enqueue({adj(S Mod 9, S \ 9), S Mod 9, S \ 9})
        Do Until CStr(rote.Peek()(0)) = "T"
            Dim x = rote.Peek()(1)
            Dim y = rote.Peek()(2)
            'up
            Dim tx = x, ty = y
            tx -= 1
            If tx >= 0 Then
                If CStr(adj(tx, ty)) = "T" Then
                    C(tx, ty).Tag = "R" & x & "_" & y
                    Exit Do
                Else
                    If CStr(adj(tx, ty)) <> "S" AndAlso Not adj(tx, ty) Then
                        rote.Enqueue({adj(tx, ty), tx, ty})
                        adj(tx, ty) = True
                        C(tx, ty).Tag = "R" & x & "_" & y
                    End If
                End If
            End If
            'right
            tx = x : ty = y
            ty += 1
            If ty <= 8 Then
                If CStr(adj(tx, ty)) = "T" Then
                    C(tx, ty).Tag = "R" & x & "_" & y
                    Exit Do
                Else
                    If CStr(adj(tx, ty)) <> "S" AndAlso Not adj(tx, ty) Then
                        rote.Enqueue({adj(tx, ty), tx, ty})
                        adj(tx, ty) = True
                        C(tx, ty).Tag = "R" & x & "_" & y
                    End If
                End If
            End If
            'down
            tx = x : ty = y
            tx += 1
            If tx <= 8 Then
                If CStr(adj(tx, ty)) = "T" Then
                    C(tx, ty).Tag = "R" & x & "_" & y
                    Exit Do
                Else
                    If CStr(adj(tx, ty)) <> "S" AndAlso Not adj(tx, ty) Then
                        rote.Enqueue({adj(tx, ty), tx, ty})
                        adj(tx, ty) = True
                        C(tx, ty).Tag = "R" & x & "_" & y
                    End If
                End If
            End If
            'left
            tx = x : ty = y
            ty -= 1
            If ty >= 0 Then
                If CStr(adj(tx, ty)) = "T" Then
                    C(tx, ty).Tag = "R" & x & "_" & y
                    Exit Do
                Else
                    If CStr(adj(tx, ty)) <> "S" AndAlso Not adj(tx, ty) Then
                        rote.Enqueue({adj(tx, ty), tx, ty})
                        adj(tx, ty) = True
                        C(tx, ty).Tag = "R" & x & "_" & y
                    End If
                End If
            End If
            rote.Dequeue()
            If rote.Count = 0 Then Exit Do
        Loop
        If rote.Count = 0 Then Label3.Text = "No" : Exit Sub
        Dim con = C(T Mod 9, T \ 9)
        Do
            con.BackColor = Color.Gray
            con = F.Controls(con.Tag)
        Loop Until con.Text = "S"
        con.BackColor = Color.Gray
        Label3.Text = "Yes"
    End Sub
    Sub re()
        For i = 0 To 8
            For j = 0 To 8
                adj(i, j) = False
                C(i, j).Tag = ""
                C(i, j).Text = ""
                C(i, j).Visible = True
                C(i, j).BackColor = Color.White
            Next
        Next
        Label3.Text = ""
        ar.Clear()
        ar.AddRange(Enumerable.Range(0, 81).ToArray())
    End Sub
End Class
