Public Class Form1
    Dim S(16) As TextBox
    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        S(1) = S1 : S(2) = S2 : S(3) = S3 : S(4) = S4 : S(5) = S5
        S(6) = S6 : S(7) = S7 : S(8) = S8 : S(9) = S9 : S(10) = S10
        S(11) = S11 : S(12) = S12 : S(13) = S13 : S(14) = S14 : S(15) = S15 : S(16) = S16
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim Data(16)
        For i = 1 To 16
            S(i).Visible = False
            S(i).Enabled = False
        Next
        L1.Visible = False
        Dim k = T1.Text
        If Len(k) < 5 Then
            L1.Visible = True
            L1.Text = "欲傳送的資料應長於5位元"
        ElseIf Len(k) > 8 Then
            L1.Visible = True
            L1.Text = "欲傳送的資料應短於8位元"
        Else
            Dim o As Boolean = False
            For i = 0 To Len(k) - 1
                If k(i) <> "1" And k(i) <> "0" Then
                    o = True
                    Exit For
                End If
            Next
            If o Then
                L1.Text = "欲傳送的資料應該是0或1"
                L1.Visible = True
            Else
                Data(1) = 1 : Data(2) = 1 : Data(3) = 1 : Data(4) = 1 : Data(5) = 0
                Dim no = 0 : Dim ip = 5
                For i = 0 To Len(k) - 1
                    ip += 1
                    Data(ip) = k(Len(k) - i - 1)
                    If k(Len(k) - i - 1) = "1" Then
                        no += 1
                    End If
                Next
                Select Case C1.Text
                    Case "奇同位"
                        ip += 1
                        If no Mod 2 = 0 Then
                            Data(ip) = 1
                        Else
                            Data(ip) = 0
                        End If
                    Case "偶同位"
                        ip += 1
                        If no Mod 2 <> 0 Then
                            Data(ip) = 1
                        Else
                            Data(ip) = 0
                        End If
                End Select
                For i = 1 To Val(C2.Text)
                    ip += 1
                    Data(ip) = 1
                Next
                For i = 1 To ip
                    S(i).Visible = True
                    If Val(Data(i)) = 1 Then
                        S(i).Top = 125
                    Else
                        S(i).Top = 145
                    End If
                Next
            End If
        End If
    End Sub
End Class
