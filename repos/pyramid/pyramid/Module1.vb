Imports System.Console
Module Module1

    Sub Main()
        Dim maxnum, maxspace, charnum As Integer
        Dim choice As Char
        Do
            WriteLine("enter the maximum number of charachters in the pyramid : ")
            maxnum = ReadLine()
            If maxnum Mod 2 = 0 Then
                WriteLine("Enter an odd number ")
            End If
        Loop Until maxnum Mod 2 = 1
        WriteLine("Enter the charachter for the pyramid : ")
        choice = ReadLine()
        maxspace = (maxnum - 1) / 2
        For i = 1 To (maxnum + 1) / 2
            For s = 1 To maxspace
                Write(" ")
            Next
            For c = 1 To charnum + 1
                Write(choice)
            Next
            charnum = charnum + 2
            maxspace = maxspace - 1
            WriteLine()
        Next
        ReadLine()
    End Sub

End Module
