Module Module1

    Sub Main()
        Dim data = Console.ReadLine
        Dim k = CreateObject("ScriptControl")
        k.language = "VBScript"
        While data <> ""
            'data = Replace(data, "＋", "+")
            'data = Replace(data, "－", "-")
            'data = Replace(data, "×", "*")    特殊符號 VB 無法讀取 請自行更改測資符號
            'data = Replace(data, "÷", "/")
            Console.WriteLine(k.Eval(data))
            data = Console.ReadLine
        End While
    End Sub

End Module
