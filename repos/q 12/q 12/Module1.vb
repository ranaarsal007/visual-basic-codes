Imports System.Console
Module Module1
    Function Exists(ByVal str As String, ByVal ch As Char)
        Return str.Contains(ch)
    End Function
    Sub Main()
        WriteLine(Exists("Hello", "e"c))
        WriteLine(Exists("Hello", "x"c))
        ReadLine()
    End Sub

End Module
