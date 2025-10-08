Public Class Form1

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        H1.Value = 0
        H2.Value = 0
        H3.Value = 0
        L1.Text = H1.Value
        L2.Text = H2.Value
        L3.Text = H3.Value
        Dim bmp As Bitmap = New Bitmap(150, 136)
        Dim k As Brush = New SolidBrush(Color.FromArgb(Val(H1.Value), Val(H2.Value), Val(H3.Value)))
        Dim g As Graphics = System.Drawing.Graphics.FromImage(bmp)
        g.FillRectangle(k, 0, 0, 150, 136)
        P1.Image = bmp
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        H1.Value = 255
        H2.Value = 255
        H3.Value = 255
        L1.Text = H1.Value
        L2.Text = H2.Value
        L3.Text = H3.Value
        Dim bmp As Bitmap = New Bitmap(150, 136)
        Dim k As Brush = New SolidBrush(Color.FromArgb(Val(H1.Value), Val(H2.Value), Val(H3.Value)))
        Dim g As Graphics = System.Drawing.Graphics.FromImage(bmp)
        g.FillRectangle(k, 0, 0, 150, 136)
        P1.Image = bmp
    End Sub

    Private Sub H1_Scroll(ByVal sender As System.Object, ByVal e As System.Windows.Forms.ScrollEventArgs) Handles H1.Scroll
        L1.Text = H1.Value
        Dim bmp As Bitmap = New Bitmap(150, 136)
        Dim k As Brush = New SolidBrush(Color.FromArgb(Val(H1.Value), Val(H2.Value), Val(H3.Value)))
        Dim g As Graphics = System.Drawing.Graphics.FromImage(bmp)
        g.FillRectangle(k, 0, 0, 150, 136)
        P1.Image = bmp
    End Sub

    Private Sub H2_Scroll(ByVal sender As System.Object, ByVal e As System.Windows.Forms.ScrollEventArgs) Handles H2.Scroll
        L2.Text = H2.Value
        Dim bmp As Bitmap = New Bitmap(150, 136)
        Dim k As Brush = New SolidBrush(Color.FromArgb(Val(H1.Value), Val(H2.Value), Val(H3.Value)))
        Dim g As Graphics = System.Drawing.Graphics.FromImage(bmp)
        g.FillRectangle(k, 0, 0, 150, 136)
        P1.Image = bmp
    End Sub

    Private Sub H3_Scroll(ByVal sender As System.Object, ByVal e As System.Windows.Forms.ScrollEventArgs) Handles H3.Scroll
        L3.Text = H3.Value
        Dim bmp As Bitmap = New Bitmap(150, 136)
        Dim k As Brush = New SolidBrush(Color.FromArgb(Val(H1.Value), Val(H2.Value), Val(H3.Value)))
        Dim g As Graphics = System.Drawing.Graphics.FromImage(bmp)
        g.FillRectangle(k, 0, 0, 150, 136)
        P1.Image = bmp
    End Sub

    Private Sub H2_Validated(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles H2.Validated
        
    End Sub

    Private Sub H3_Validated(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles H3.Validated
        
    End Sub

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim bmp As Bitmap = New Bitmap(150, 136)
        Dim k As Brush = New SolidBrush(Color.FromArgb(Val(H1.Value), Val(H2.Value), Val(H3.Value)))
        Dim g As Graphics = System.Drawing.Graphics.FromImage(bmp)
        g.FillRectangle(k, 0, 0, 150, 136)
        P1.Image = bmp
    End Sub

    Private Sub TextBox2_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextBox2.TextChanged

    End Sub

    Private Sub TextBox3_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextBox3.TextChanged

    End Sub

    Private Sub TextBox1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextBox1.TextChanged

    End Sub
End Class
