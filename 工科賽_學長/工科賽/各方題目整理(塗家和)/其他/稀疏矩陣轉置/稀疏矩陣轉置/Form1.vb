Public Class Form1
    Dim Tb(,) As TextBox
    Dim T(3, 0) As TextBox
    Private Sub TextBox1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim n = 4
        ReDim Preserve Tb(n, n)
        For i = 1 To n
            For j = 1 To n
                Tb(i, j) = New TextBox
                Tb(i, j).Width = 20 : Tb(i, j).Height = 20
                Tb(i, j).Top = 100 + (30 * (i - 1))
                Tb(i, j).Left = 50 + (30 * (j - 1))
                Tb(i, j).BorderStyle = BorderStyle.FixedSingle
                Tb(i, j).TextAlign = HorizontalAlignment.Center
                Me.Controls.Add(Tb(i, j))
            Next
        Next
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        For i = 1 To UBound(Tb, 1)
            For j = 1 To UBound(Tb, 2)
                If Tb(i, j).Text = "" Then
                    Tb(i, j).Text = "0"
                End If
            Next
        Next
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Dim ark(3, 0), ip
        ip = 0
        For i = 1 To UBound(Tb, 1)
            For j = 1 To UBound(Tb, 2)
                If Not (Tb(i, j).Text = "0" Or Tb(i, j).Text = "") Then
                    ip += 1
                    ReDim Preserve ark(3, ip)
                    ark(1, ip) = i
                    ark(2, ip) = j
                    ark(3, ip) = Tb(i, j).Text
                End If
            Next
        Next
        For i = 1 To UBound(T, 2)
            Me.Controls.Remove(T(1, i))
            Me.Controls.Remove(T(2, i))
            Me.Controls.Remove(T(3, i))
        Next
        ReDim T(3, ip)
        For i = 1 To ip
            T(1, i) = New TextBox
            T(2, i) = New TextBox
            T(3, i) = New TextBox
            T(1, i).TextAlign = HorizontalAlignment.Center
            T(2, i).TextAlign = HorizontalAlignment.Center
            T(3, i).TextAlign = HorizontalAlignment.Center
            T(1, i).BorderStyle = BorderStyle.FixedSingle
            T(2, i).BorderStyle = BorderStyle.FixedSingle
            T(3, i).BorderStyle = BorderStyle.FixedSingle
            T(1, i).Width = 20 : T(2, i).Width = 20 : T(3, i).Width = 20
            T(1, i).Height = 20 : T(2, i).Height = 20 : T(3, i).Height = 20
            T(1, i).Left = 380 : T(2, i).Left = 410 : T(3, i).Left = 440
            T(1, i).Top = 100 + ((i - 1) * 30)
            T(2, i).Top = 100 + ((i - 1) * 30)
            T(3, i).Top = 100 + ((i - 1) * 30)
            T(1, i).Text = ark(1, i)
            T(2, i).Text = ark(2, i)
            T(3, i).Text = ark(3, i)
            Me.Controls.Add(T(1, i)) : Me.Controls.Add(T(2, i)) : Me.Controls.Add(T(3, i))
        Next
    End Sub
End Class
