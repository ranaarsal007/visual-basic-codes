Imports System.IO
Imports System.Console
Imports System.Security.Cryptography.X509Certificates
Module Module1
    'q1ai
    Dim dataarray(24) As Integer
    'q1bi
    Sub printarray(dataarray)
        Dim outputdata As String = ""
        For x = 0 To dataarray.length - 1
            outputdata = outputdata & dataarray(x) & ""
        Next
        WriteLine(outputdata)
    End Sub
    'q1c
    Function linearserch(dataarray, datatofind)
        Dim count As Integer = 0
        For x = 0 To dataarray.length - 1
            If dataarray(x) = datatofind Then
                count = count + 1
            End If
        Next
        Return count
    End Function
    Sub main()
        'q1aii
        Try
            Dim datareader As New StreamReader("data.txt")
            Dim x As Integer = 0
            Do Until datareader.EndOfStream
                dataarray(x) = datareader.ReadLine()
                x = x + 1
            Loop
            datareader.Close()
        Catch ex As Exception
            WriteLine("invalid file")
        End Try
        'q1bii
        printarray(dataarray)
        'q1d
        WriteLine("Enter a number to find.")
        Dim datatofind As Integer = -1
        Do Until datatofind >= 0 And datatofind <= 100
            datatofind = ReadLine()
        Loop
        Dim numbertimes = linearserch(dataarray, datatofind)
        WriteLine("the number " & datatofind & " is found " & numbertimes & " times.")
        ReadLine()
    End Sub


End Module
