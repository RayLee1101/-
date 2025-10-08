Public Class Form1

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim data() = Split(T1.Text, " ")
        For i = 0 To UBound(data)
            data(i) = Val(data(i))
        Next
        Dim k = UBound(data) + 1
        For i = 0 To UBound(data)
            For j = i + 1 To UBound(data)
                If data(i) > data(j) Then
                    Dim r = data(i)
                    data(i) = data(j)
                    data(j) = r
                End If
            Next
        Next
        Dim midean
        If k Mod 2 = 0 Then
            midean = (data(k / 2) + data(k / 2 - 1)) / 2
        Else
            midean = data(Fix(k / 2))
        End If
        Dim r1, r2, q1, q3
        r1 = 0.25 * k
        r2 = 0.75 * k
        If r1 <> Fix(r1) Then
            q1 = data(Fix(r1))
        Else
            q1 = (data(r1) + data(r1 - 1)) / 2
        End If
        If r2 <> Fix(r2) Then
            q3 = data(Fix(r2))
        Else
            q3 = (data(r2) + data(r2 - 1)) / 2
        End If
        Dim IQR = q3 - q1
        Dim min, max, w
        min = q1 - IQR
        max = q3 + IQR
        Dim outlier(0)
        For i = 0 To UBound(data)
            If data(i) < min Or data(i) > max Then
                ReDim Preserve outlier(UBound(outlier) + 1)
                outlier(UBound(outlier)) = data(i)
                w = w & outlier(UBound(outlier)) & " "
            End If
        Next
        T2.Text = data(UBound(data)) : T3.Text = data(0) : T4.Text = max : T5.Text = IQR
        T6.Text = q3 : T7.Text = midean : T8.Text = q1 : T9.Text = min : T10.Text = w
        Dim g As Graphics = P1.CreateGraphics
        g.DrawLine(Pens.Black, 15, 0, 15, 299)
        For i = 0 To 10
            g.DrawLine(Pens.Black, 15, CInt(299 * i / 10), 20, CInt(299 * i / 10))
            g.DrawString(data(0) + ((data(UBound(data)) - data(0)) * (10 - i) / 10), Label1.Font, Brushes.Black, 0, CInt(290 * i / 10))
        Next
        Dim t = 1 - ((max - data(0))) / (data(UBound(data)) - data(0))
        g.DrawLine(Pens.Black, 140, CInt(t * 290), 160, CInt(t * 290))

        Dim ts2 = 1 - ((q3 - data(0))) / (data(UBound(data)) - data(0))
        g.DrawLine(Pens.Blue, 130, CInt(ts2 * 290), 170, CInt(ts2 * 290))

        Dim ts3 = 1 - ((q1 - data(0))) / (data(UBound(data)) - data(0))
        g.DrawLine(Pens.Blue, 130, CInt(ts3 * 290), 170, CInt(ts3 * 290))

        Dim ts4 = (data(0)) / (data(UBound(data)) - data(0))
        g.DrawLine(Pens.Black, 140, CInt(ts4 * 290), 160, CInt(ts4 * 290))

        Dim ts5 = 1 - ((midean - data(0))) / (data(UBound(data)) - data(0))
        g.DrawLine(Pens.Red, 130, CInt(ts5 * 290), 170, CInt(ts5 * 290))

        g.DrawLine(Pens.Blue, 130, CInt(ts2 * 290), 130, CInt(ts3 * 290))
        g.DrawLine(Pens.Blue, 170, CInt(ts2 * 290), 170, CInt(ts3 * 290))
        Dim pe As Pen = New Pen(Brushes.Black)
        pe.DashStyle = Drawing2D.DashStyle.Dash
        g.DrawLine(pe, 150, CInt(t * 290), 150, CInt(ts2 * 290))
        g.DrawLine(pe, 150, CInt(ts3 * 290), 150, CInt(ts4 * 290))

    End Sub

    Private Sub ToolStrip1_ItemClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.ToolStripItemClickedEventArgs)

    End Sub

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub
End Class
