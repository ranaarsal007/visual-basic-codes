Imports System.IO
Imports System.Console
Module Module1

    Sub Main()
        Dim currentfilewriter As StreamWriter
        Dim textstring As Double
        Dim count As Integer
        currentfilewriter = New StreamWriter("test.txt")
        WriteLine("file being created")
        WriteLine("file created on " & Now())
        currentfilewriter.WriteLine("file created on " & Now())
        Randomize()
        For count = 1 To 20
            textstring = Int(Rnd() * 100)
            WriteLine("random number " & count & " is " & textstring)
            currentfilewriter.WriteLine("random number " & count & " is " & textstring)
        Next
        currentfilewriter.Close()
        WriteLine("file saved ")
        ReadLine()

    End Sub

End Module
