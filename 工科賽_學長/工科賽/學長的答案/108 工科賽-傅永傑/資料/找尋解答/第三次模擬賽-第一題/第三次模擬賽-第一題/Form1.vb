Public Class Form1

    Private Sub Button比對_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button比對.Click
        Dim S輸入, P輸入2 As String
        Dim P輸入(Len(TextBoxP.Text)) As String
        S輸入 = TextBoxS.Text
        P輸入2 = ""
        TextBox輸出.Text = ""
        For i = 1 To Len(TextBoxP.Text)
            P輸入(i) = Mid(TextBoxP.Text, i, 1)
            Select Case P輸入(i)
                Case "!"
                    If Mid(TextBoxP.Text, i, 1) = "!" Then
                        P輸入2 &= P輸入(i - 1)
                    Else
                        P輸入2 &= P輸入(i)
                    End If
                Case "%"

                Case Else
                    P輸入2 &= P輸入(i)
            End Select

        Next
        If S輸入.IndexOf(P輸入2) = -1 And P輸入2.IndexOf(S輸入) = -1 Then
            TextBox輸出.Text = "不相符"
        Else
            TextBox輸出.Text = "相符"
        End If
    End Sub

    Private Sub NumericUpDown1_ValueChanged(sender As Object, e As EventArgs) Handles NumericUpDown1.ValueChanged
        Select Case sender.value
            Case 1
                TextBoxS.Text = "aa"
                TextBoxP.Text = "a"
            Case 2
                TextBoxS.Text = "aa"
                TextBoxP.Text = "a!"
            Case 3
                TextBoxS.Text = "abdfdsgthjyrheffddvnhhmu"
                TextBoxP.Text = "%!"
            Case 4
                TextBoxS.Text = "aab"
                TextBoxP.Text = "c!a!b"
            Case 5
                TextBoxS.Text = "mississippi"
                TextBoxP.Text = "mis!is!p!%"
        End Select
    End Sub
End Class
