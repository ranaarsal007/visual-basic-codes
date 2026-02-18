Imports System.Console
Module Module1
    Dim symbol As Char
    Dim numrows, numspace, numsymbol As Integer
    Sub setvalues()
        WriteLine("enter symbol")
        symbol = ReadLine()
        WriteLine("enter no of rows")
        numrows = ReadLine()
        numspace = numrows - 1
        numsymbol = 1
    End Sub
    Sub outputspaces()
        For s = 1 To numspace
            Write("_")
        Next s
    End Sub
    Sub outputsymbols()
        For n = 1 To numsymbol
            Write(symbol)
        Next n
    End Sub
    Sub adjustvalues()
        numspace = numspace - 1
        numsymbol = numsymbol + 2
        WriteLine()
    End Sub
    Sub Main()
        Call setvalues()
        For i = 1 To numrows
            Call outputspaces()
            Call outputsymbols()
            Call adjustvalues()

        Next i
        ReadLine()
    End Sub

End Module
