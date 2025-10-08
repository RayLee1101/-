Public Class Form1
    Dim map(,)
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        'map = Nothing
        Dim OFD As OpenFileDialog = New OpenFileDialog
        If OFD.ShowDialog = DialogResult.OK Then
            T3.Text = OFD.FileName
            FileOpen(1, OFD.FileName, OpenMode.Input)
            ReDim map(Val(T1.Text), Val(T2.Text))
            Dim w = ""
            For i = 1 To Val(T1.Text)
                For j = 1 To Val(T2.Text)
                    Input(1, map(i, j))
                    w &= map(i, j)
                    If map(i, j) = 0 Then
                        w &= StrDup(10, " ")
                    Else
                        w &= StrDup(6, " ")
                    End If
                Next
                w &= vbNewLine
            Next
            R1.Text = w
            FileClose(1)
        End If
    End Sub
    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Dim s As Integer = 1
        For i = 1 To Val(T1.Text)
            For j = 1 To Val(T2.Text)
                If map(i, j) = 255 Then
                    Dim stack() As Point : Dim top = 1 : ReDim stack(top)
                    stack(top).X = i : stack(top).Y = j
                    While top > 0
                        Dim p As Point = stack(top)
                        top -= 1
                        ReDim Preserve stack(top)
                        map(p.X, p.Y) = s
                        Try
                            If map(p.X - 1, p.Y) = 255 Then
                                top += 1
                                ReDim Preserve stack(top)
                                stack(top).X = p.X - 1 : stack(top).Y = p.Y
                            End If
                        Catch ex As Exception
                        End Try
                        Try
                            If map(p.X, p.Y - 1) = 255 Then
                                top += 1
                                ReDim Preserve stack(top)
                                stack(top).X = p.X : stack(top).Y = p.Y - 1
                            End If
                        Catch ex As Exception
                        End Try
                        Try
                            If map(p.X + 1, p.Y) = 255 Then
                                top += 1
                                ReDim Preserve stack(top)
                                stack(top).X = p.X + 1 : stack(top).Y = p.Y
                            End If
                        Catch ex As Exception
                        End Try
                        Try
                            If map(p.X, p.Y + 1) = 255 Then
                                top += 1
                                ReDim Preserve stack(top)
                                stack(top).X = p.X : stack(top).Y = p.Y + 1
                            End If
                        Catch ex As Exception
                        End Try
                        Try
                            If map(p.X + 1, p.Y + 1) = 255 Then
                                top += 1
                                ReDim Preserve stack(top)
                                stack(top).X = p.X + 1 : stack(top).Y = p.Y + 1
                            End If
                        Catch ex As Exception
                        End Try

                        Try
                            If map(p.X + 1, p.Y - 1) = 255 Then
                                top += 1
                                ReDim Preserve stack(top)
                                stack(top).X = p.X + 1 : stack(top).Y = p.Y - 1
                            End If
                        Catch ex As Exception
                        End Try

                        Try
                            If map(p.X - 1, p.Y + 1) = 255 Then
                                top += 1
                                ReDim Preserve stack(top)
                                stack(top).X = p.X - 1 : stack(top).Y = p.Y + 1
                            End If
                        Catch ex As Exception
                        End Try
                        Try
                            If map(p.X - 1, p.Y - 1) = 255 Then
                                top += 1
                                ReDim Preserve stack(top)
                                stack(top).X = p.X - 1 : stack(top).Y = p.Y - 1
                            End If
                        Catch ex As Exception
                        End Try

                    End While
                    s += 1
                End If
            Next
        Next
        Dim w = ""
        For i = 1 To Val(T1.Text)
            For j = 1 To Val(T2.Text)
                w = w & map(i, j) & StrDup(10 - (Len(Str(map(i, j))) * 2), " ")
            Next
            w = w & vbNewLine
        Next
        R2.Text = w
        L1.Text = s - 1
    End Sub

    Private Sub L1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles L1.Click

    End Sub
End Class
