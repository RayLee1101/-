Public Class Form1
    Class block
        Public active(9) As Point
        Public ori(9) As Point
        Public ip As Integer
        Sub Res()
            For i = 2 To 9
                If ori(i) = Nothing Then
                    ip = i - 1
                    Exit For
                End If
            Next
            active = ori.Clone
        End Sub
        Function move(ByVal k As Integer, ByVal b As block) '1左 2下 3右 0上
            Select Case k
                Case 1
                    For i = 1 To ip
                        active(i).X -= 1
                    Next
                Case 2
                    For i = 1 To ip
                        active(i).Y -= 1
                    Next
                Case 3
                    For i = 1 To ip
                        active(i).X += 1
                    Next
                Case 0
                    For i = 1 To ip
                        active(i).Y += 1
                    Next
            End Select
            For i = 1 To ip
                For j = 1 To b.ip
                    If active(i) = b.active(j) Then
                        Return False
                    End If
                Next
            Next
            Return True
        End Function
        Function count(ByVal b As block)
            Dim visit1(ip) As Boolean : Dim visit2(b.ip) As Boolean
            Dim o As Integer = 0
            For i = 1 To ip
                For j = 1 To b.ip
                    If active(i) = New Point(b.active(j).X + 1, b.active(j).Y) And visit2(j) = False Then
                        o += 1
                        visit2(j) = True
                    ElseIf active(i) = New Point(b.active(j).X - 1, b.active(j).Y) And visit2(j) = False Then
                        o += 1
                        visit2(j) = True
                    ElseIf active(i) = New Point(b.active(j).X, b.active(j).Y + 1) And visit2(j) = False Then
                        o += 1
                        visit2(j) = True
                    ElseIf active(i) = New Point(b.active(j).X, b.active(j).Y - 1) And visit2(j) = False Then
                        o += 1
                        visit2(j) = True
                    End If
                Next
            Next

            For i = 1 To b.ip
                For j = 1 To ip
                    If b.active(i) = New Point(active(j).X + 1, active(j).Y) And visit1(j) = False Then
                        o += 1
                        visit1(j) = True
                    ElseIf b.active(i) = New Point(active(j).X - 1, active(j).Y) And visit1(j) = False Then
                        o += 1
                        visit1(j) = True
                    ElseIf b.active(i) = New Point(active(j).X, active(j).Y + 1) And visit1(j) = False Then
                        o += 1
                        visit1(j) = True
                    ElseIf b.active(i) = New Point(active(j).X, active(j).Y - 1) And visit1(j) = False Then
                        o += 1
                        visit1(j) = True
                    End If
                Next
            Next
            Return o
        End Function
        Sub Re()
            For i = 1 To ip
                Dim k As Point = New Point(active(i))
                active(i).X = k.Y
                active(i).Y = -1 * k.X
            Next
        End Sub
        Sub fourmode(ByVal k As Integer)
            Select Case k
                Case 1
                    For i = 1 To ip
                        active(i).X += 3
                    Next
                Case 2
                    For i = 1 To ip
                        active(i).Y += 3
                    Next
                Case 3
                    For i = 1 To ip
                        active(i).X -= 3
                    Next
                Case 4
                    For i = 1 To ip
                        active(i).Y -= 3
                    Next
            End Select
        End Sub
    End Class
    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        FileOpen(1, "in1.txt", OpenMode.Input)
        FileOpen(2, "out.txt", OpenMode.Output)
        Dim b1 As block = New block : Dim b2 As block = New block
        Dim k1, k2
        Input(1, k1)
        For i = 1 To k1
            Input(1, b1.ori(i).X) : Input(1, b1.ori(i).Y)
        Next
        b1.Res()
        Input(1, k2)
        For i = 1 To k2
            Input(1, b2.ori(i).X) : Input(1, b2.ori(i).Y)
        Next
        b2.Res()
        Dim ans(), ip : ip = 0 : ReDim ans(ip)
        For s = 1 To 4
            b2.Res()
            b2.fourmode(s)
            For i = 1 To 4
                If i <> 1 Then
                    b2.Res()
                    For k = 1 To i - 1
                        b2.Re()
                    Next
                    b2.fourmode(s)
                End If
                Dim kip As Integer = 0
                While b2.move(s Mod 4, b1)
                    kip += 1
                End While
                b2.move(((s + 2) Mod 4), b2)
                ip += 1 : ReDim Preserve ans(ip)
                ans(ip) = b2.count(b1)
                For p = 1 To kip
                    b2.move(((s + 2) Mod 4), b2)
                Next
            Next
        Next
        Dim max = 0
        For i = 1 To UBound(ans)
            max = Math.Max(ans(i), max)
        Next
        Print(2, max)
        FileClose(1)
        FileClose(2)
        Close()
    End Sub
End Class
