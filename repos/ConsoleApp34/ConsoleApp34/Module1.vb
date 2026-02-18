Imports System.Console
Module Module1

    Sub Main()
        Dim array(10) As Integer
        WriteLine("enter 10 numbers to be sorted ")
        For index = 1 To 10
            Try
                array(index) = ReadLine()
            Catch ex As Exception
                WriteLine(ex.Message)
            End Try
        Next
        Dim itemtobeinserted, currentitem As Integer
        For pointer = 2 To 10
            itemtobeinserted = array(pointer)
            currentitem = pointer - 1
            While (itemtobeinserted < array(currentitem) And currentitem >= 1)
                array(currentitem + 1) = array(currentitem)
                currentitem = currentitem - 1
            End While
            array(currentitem + 1) = itemtobeinserted
        Next
        For i = 1 To 10
            WriteLine("{0} element is {1}", i, array(i))
        Next
        ReadKey()

    End Sub

End Module
