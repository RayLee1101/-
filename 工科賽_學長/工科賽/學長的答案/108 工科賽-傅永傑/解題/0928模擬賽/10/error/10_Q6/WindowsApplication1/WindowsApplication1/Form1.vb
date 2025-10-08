Public Class Form1
    Structure PX
        Dim X As Double
        Dim Y As Double
    End Structure

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim P(3) As PX
        P(1).X = Val(TextBox1.Text) : P(1).Y = Val(TextBox2.Text)
        P(2).X = Val(TextBox3.Text) : P(2).Y = Val(TextBox4.Text)
        P(3).X = Val(TextBox5.Text) : P(3).Y = Val(TextBox6.Text)
        Dim L(3) As Double

        L(1) = Format(Math.Sqrt((P(2).Y - P(1).Y) ^ 2 + (P(2).X - P(1).X) ^ 2), "0.000")
        L(2) = Format(Math.Sqrt((P(2).Y - P(3).Y) ^ 2 + (P(2).X - P(3).X) ^ 2), "0.000")
        L(3) = Format(Math.Sqrt((P(1).Y - P(3).Y) ^ 2 + (P(1).X - P(3).X) ^ 2), "0.000")

        Label7.Text = "座標1~座標2邊長=" & Format(L(1), "0.###")
        Label8.Text = "座標2~座標3邊長=" & Format(L(2), "0.###")
        Label9.Text = "座標3~座標1邊長=" & Format(L(3), "0.###")

        '如果有相同點座標
        For I = 1 To 3
            For J = 1 To 3
                If I <> J Then
                    If P(I).X = P(J).X And P(I).Y = P(J).Y Then
                        Label10.Text = "有相同點座標!"
                        Exit Sub
                    End If
                End If
            Next
        Next
        '三點一直線
        Dim T As Boolean = False
        For I = 1 To 3
            If P(I).X <> P(I).Y Then
                T = True
            End If
        Next
        If T = False Then
            Label10.Text = "此為三點一直線!"
            Exit Sub
        End If
        '正三角形
        T = False
        For I = 2 To 3
            If L(1) <> L(I) Then
                T = True
            End If
        Next
        If T = False Then
            Label10.Text = "此為正三角形!"
            Exit Sub
        End If
        Dim Min As Double
        Min = Math.Min(Math.Min(L(1), L(2)), L(3))
        '等腰直角三角形
        T = False
        For I = 1 To 3
            For J = 1 To 3
                If I <> J Then
                    If L(I) = L(J) Then
                        T = True
                    End If
                End If
            Next
        Next
        If T = True Then
            If L(2) > L(1) Then
                Label10.Text = "此為等腰直角三角形!"
                Exit Sub
            ElseIf L(2) < L(1) Then
                Label10.Text = "此為等腰三角形!"
                Exit Sub
            End If
        End If
        '直角
        Dim M As Integer = 0
        For i = L(3) To 2 Step -1
            If L(3) Mod i = 0 And L(2) Mod i = 0 And L(1) Mod i = 0 Then
                M = i
                Exit For
            End If
        Next
        If L(1) / M = 3 And L(2) / M = 4 And L(3) / M = 5 Then
            Label10.Text = "此為直角三角形!"
            Exit Sub
        End If
        '如果是銳角
        If L(3) < L(2) Then
            Label10.Text = "此為銳角三角形!"
            Exit Sub
        Else
            Label10.Text = "此為鈍角三角形!"
            Exit Sub
        End If


    End Sub
End Class
