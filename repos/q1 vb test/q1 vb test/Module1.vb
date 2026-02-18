Imports System.Console
Module Module1

    Sub Main()
        Dim values(49) As Integer
        Dim total As Integer = 0
        Dim largest As Integer
        Dim excludinglargestaverage As Double
        Dim excludinglargesttotal As Integer = 0
        For i As Integer = 0 To 49
            WriteLine("enter unique integers no." & i + 1 & ": ")
            values(i) = ReadLine()
        Next
        largest = values(0)
        For Each num In values
            If num > largest Then
                largest = num
            End If
            total += num
        Next
        excludinglargesttotal = total - largest
        excludinglargestaverage = excludinglargesttotal / 49

        WriteLine("the largest value is : " & largest)
        WriteLine("the average of values excluding largest is :" & excludinglargestaverage)
        ReadLine()
    End Sub

End Module
