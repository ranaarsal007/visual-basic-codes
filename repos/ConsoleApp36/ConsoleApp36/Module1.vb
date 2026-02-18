Imports System.IO
Imports System.Console
Module Module1

    Sub Main()
        Dim currentfilereader As StreamReader
        Dim textstring As String
        textstring = ""
        currentfilereader = New StreamReader("c:\icms.txt")
        textstring = currentfilereader.ReadToEnd
        currentfilereader.Close()
        WriteLine(textstring)
        ReadLine()


    End Sub

End Module
