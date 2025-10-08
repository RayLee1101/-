Module Module1

    Sub Main()
        While True
            Console.WriteLine("啟動功能(1or2)？")
            Dim c = Val(Console.ReadLine())
            If c = 1 Then
                Console.WriteLine("請依序輸入剛開始的存款、年利率(小數型態)、存款天數，並已空白隔開")
                Dim data() = Split(Console.ReadLine(), " ")
                Dim a = Val(data(0)) : Dim rate = Val(data(1)) : Dim n = Val(data(2))
                Console.WriteLine(a * ((1 + (rate / 365)) ^ n))
            ElseIf c = 2 Then
                Console.WriteLine("請依序N天後的存款、年利率(小數型態)、存款天數，並已空白隔開")
                Dim data() = Split(Console.ReadLine(), " ")
                Dim a = Val(data(0)) : Dim rate = Val(data(1)) : Dim n = Val(data(2))
                Console.WriteLine(a / ((1 + (rate / 365)) ^ n))
            End If
        End While
    End Sub

End Module
