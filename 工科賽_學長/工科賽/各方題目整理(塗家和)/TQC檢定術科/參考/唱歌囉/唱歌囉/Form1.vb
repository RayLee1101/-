Public Class Form1
    Dim k(), t(), ip
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        If Timer1.Enabled = False Then
            ReDim k(10), t(10)
            ip = 1
            k(1) = "新しい自分で踊れそう" : t(1) = 5
            k(2) = "くるりん! まわって飛び出せば" : t(2) = 4
            k(3) = "ゆれるスカート嬉しくなって" : t(3) = 3
            k(4) = "もう一度くるくるりん!" : t(4) = 2
            k(5) = "素直になれる 今だから" : t(5) = 5
            k(6) = "くるりん!まわって追いかけて" : t(6) = 5
            k(7) = "ちいさな勇気くれたキミたち" : t(7) = 4
            k(8) = "だいすきだと言いたいにゃ(にゃー！)" : t(8) = 3
            k(9) = "まだまだです" : t(9) = 2
            k(10) = "初心者マークで女子ロード走ったら走ったら" : t(10) = 5
            Call ktv()
        End If
    End Sub
    Private Sub ktv()
        Dim g As Graphics = P1.CreateGraphics
        g.DrawString(k(ip), Label1.Font, Brushes.Red, 10, 10)
        Timer1.Interval = (107 / t(ip))
        Timer1.Start()
    End Sub

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        P2.Width = P2.Width + 5
        Dim g As Graphics = P2.CreateGraphics
        g.DrawString(k(ip), Label1.Font, Brushes.Blue, 10, 10)
        If P2.Width >= P1.Width Then
            P2.Width = 10
            Timer1.Stop()
            If ip < UBound(k) Then
                ip += 1
                Call ktv()
            End If
        End If
    End Sub
End Class
