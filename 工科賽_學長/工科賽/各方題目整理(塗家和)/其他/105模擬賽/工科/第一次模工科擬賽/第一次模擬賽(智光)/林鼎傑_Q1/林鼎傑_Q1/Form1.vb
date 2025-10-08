Public Class Form1

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim t = TextBox1.Text.Replace(",", "")
        Dim ar As New ArrayList
        ar.Add("")
        For Each i In t
            If pri(i) > 0 Then
                ar.Add(i)
                ar.Add("")
            Else
                ar(ar.Count - 1) &= i
            End If
        Next
        '900,800,500,400-700,600,300*1,200,000+5,000,000,000

        Do Until ar.Count = 1
            Dim a = Math.Max(Math.Max(Math.Max(ar.IndexOf(CChar("+")), ar.IndexOf(CChar("-"))), ar.IndexOf(CChar("*"))), ar.IndexOf(CChar("/")))
            Select Case ar(a)
                Case "+"
                    ar(a) = add(ar(a - 1), ar(a - 2))
                    ar.Remove(ar(a - 2)) : ar.Remove(ar(a - 1))
                Case "-"
                    ar(a) = cc(ar(a - 1), ar(a - 2))
                    ar.Remove(ar(a - 2)) : ar.Remove(ar(a - 1))
                Case "*"
                    ar(a) = x(ar(a - 1), ar(a - 2))
                    ar.Remove(ar(a - 2)) : ar.Remove(ar(a - 1))
            End Select
        Loop
        TextBox2.Text = fmt(ar(0))
    End Sub
    Function fmt(ByVal s$)
        Dim t = s.Split(".")
        t(0) = StrReverse(t(0))
        For i = 0 To t(0).Length - 1
            If i Mod 4 = 0 Then
                t(0) = t(0).Insert(i, " ")
            End If
        Next
        t(0) = Trim(t(0))
        t(0) = t(0).Replace(" ", ",")
        t(0) = StrReverse(t(0))
        Return Join(t, ".")
    End Function
    Function RPN(ByVal s As Array)
        Dim st As New Stack
        Dim opt As New ArrayList
        For Each i In s
            Select Case i
                Case "("
                    st.Push("(")
                Case ")"
                    While st.Count <> 0 AndAlso st.Peek() <> "("
                        opt.Add(st.Pop())
                    End While
                    st.Pop()
                Case "+", "-", "*", "/"
                    While st.Count <> 0 AndAlso pri(st.Peek()) >= pri(i)
                        opt.Add(st.Pop())
                    End While
                    st.Push(i)
                Case Else
                    opt.Add(i)
            End Select
        Next
        While st.Count > 0
            opt.Add(st.Pop())
        End While
        Return Join(opt.ToArray(), " ")
    End Function
    Function pri(ByVal a$)
        Select Case a
            Case "+", "-"
                Return 1
            Case "*", "/"
                Return 2
            Case Else
                Return 0
        End Select
    End Function
    Function add(ByVal a$, ByVal b$)
        Dim l = Math.Max(a.Length, b.Length)
        a = StrReverse(a.PadLeft(l, "0"))
        b = StrReverse(b.PadLeft(l, "0"))
        Dim ar As New ArrayList
        For i = 0 To l - 1
            ar.Add(Val(a(i)) + Val(b(i)))
        Next
        For i = 0 To ar.Count - 2
            Dim c = ar(i) \ 10
            ar(i + 1) += c
            ar(i) = ar(i) Mod 10
        Next
        ar.Reverse()
        Return Join(ar.ToArray, "")
    End Function
    Function cc(ByVal a$, ByVal b$)
        Dim l = Math.Max(a.Length, b.Length)
        a = (a.PadLeft(l, "0"))
        b = (b.PadLeft(l, "0"))
        Dim s = ""
        If b > a Then
            Dim tmp = a
            a = b
            b = tmp
            s = "-"
        End If
        Dim ar As New ArrayList
        a = StrReverse(a)
        b = StrReverse(b)
        For i = 0 To l - 1
            ar.Add(Val(a(i)) - Val(b(i)))
        Next
        For i = 0 To ar.Count - 2
            Dim c = 0
            If ar(i) < 0 Then
                ar(i) = 10 + ar(i)
                c = -1
            End If
            ar(i + 1) += c
        Next
        ar.Reverse()
        While ar.Count > 1 And ar(0) = 0
            ar.RemoveAt(0)
        End While
        Return s & Join(ar.ToArray(), "")
    End Function
    Function x(ByVal a$, ByVal b$)
        a = StrReverse(a)
        b = StrReverse(b)
        Dim ar As New ArrayList
        For i = 0 To a.Length - 1
            For j = 0 To b.Length - 1
                If i + j >= ar.Count Then
                    ar.Add(0)
                End If
                ar(i + j) += Val(a(i)) * Val(b(j))
            Next
        Next
        For i = 0 To ar.Count - 2
            Dim c = ar(i) \ 10
            ar(i + 1) += c
            ar(i) = ar(i) Mod 10
        Next
        ar.Reverse()
        Return Join(ar.ToArray, "")
    End Function
    Function dev(ByVal a$, ByVal b$)

    End Function

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub
End Class
