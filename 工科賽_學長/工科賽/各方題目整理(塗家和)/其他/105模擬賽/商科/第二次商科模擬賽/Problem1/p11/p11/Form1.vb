Public Class Form1

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim w = ""
        FileOpen(1, "in1.txt", OpenMode.Input)
        FileOpen(2, "in2.txt", OpenMode.Input)
        FileOpen(3, "out.txt", OpenMode.Output)
        For ss = 1 To 2
            Dim s = LineInput(ss)
            For k As Integer = 1 To s
                Dim data = LineInput(ss)
                Dim p() = Split(data, " ")
                Dim k1, k2 : k1 = 0 : k2 = 0
                Dim o1, o2 : o1 = 0 : o2 = 0
                For i = 0 To UBound(p)
                    If p(i) = "chi" Then
                        k1 += 1
                    ElseIf p(i) = "tu" Then
                        k2 += 1
                    End If
                    If k2 > k1 Then
                        o2 = 1
                    End If
                Next
                If k1 > k2 Then
                    o1 = 1
                End If
                If o1 = 1 And o2 = 0 Then
                    w = w & "chi pu tao bu tu pu tao pi"
                ElseIf o1 = 0 And o2 = 1 Then
                    w = w & "bu chi pu tao dao tu pu tao pi"
                ElseIf o1 = 1 And o2 = 1 Then
                    w = w & "chi pu tao bu tu pu tao pi,bu chi pu tao dao tu pu tao pi"
                ElseIf o1 = 0 And o2 = 0 Then
                    w = w & "chi pu tao tu pu tao pi"
                End If
                w = w & vbNewLine
            Next
            w = w & vbNewLine
        Next
        Print(3, w)
        FileClose(1)
        FileClose(2)
        FileClose(3)
        Close()
    End Sub
End Class
