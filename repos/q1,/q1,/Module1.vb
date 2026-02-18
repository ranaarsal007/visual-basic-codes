Imports System.Console
Imports System.IO
Module Module1
    'part b
    Sub InsertionSort(ByRef pthedata() As Long)
        Dim DataToInsert, Inserted, NextValue As Long
        For count = 0 To pthedata.Length() - 1
            DataToInsert = pthedata(count)
            Inserted = 0
            NextValue = count - 1
            While (NextValue >= 0) And Inserted <> 1
                'While is the actual setter or sorter.
                If (DataToInsert < pthedata(NextValue)) Then
                    pthedata(NextValue + 1) = pthedata(NextValue)
                    NextValue = NextValue - 1
                    pthedata(NextValue + 1) = DataToInsert
                Else
                    Inserted = 1
                End If
            End While
        Next
    End Sub

    'part c
    Sub outputdata(pthedata() As Long)
        For i = 0 To pthedata.Length - 1
            WriteLine(pthedata(i))
        Next i
    End Sub
    Function binarysearch(pthedata() As Long) As Boolean
        WriteLine("enter a number to find: ")
        Dim x As Integer = ReadLine()
        Dim first, last, mid As Integer
        Dim found As Boolean
        found = False
        first = 0
        last = pthedata.Length - 1
        Do Until found = True Or first >= last
            mid = (first + last) / 2
            If pthedata(mid) = x Then
                found = True
                WriteLine(found)
                Return True
            Else
                If pthedata(mid) > x Then
                    last = mid - 1
                Else
                    first = mid + 1
                End If
            End If
        Loop
        If found = False Then
            WriteLine("value not found")
            Return False
        End If



    End Function
    Sub Main()
        'part a
        'initializing the array
        Dim thedata() As Long = {20, 3, 4, 8, 12, 99, 4, 26, 4}
        WriteLine("data before sorting: ")
        outputdata(thedata)
        insertionsort(thedata)
        WriteLine("data after sorting: ")
        outputdata(thedata)
        binarysearch(thedata)
        ReadLine()

    End Sub

End Module
