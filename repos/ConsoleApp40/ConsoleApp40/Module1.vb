Imports System.Console

Module Module1
    Structure saledata
        Public saleid As String
        Public quantity As Integer
    End Structure
    Function enqueue(newrecord)
        If numberofitems = 5 Then
            Return -1
        Else
            circularqueue(tailptr) = newrecord
            If tailptr = 0 Then
                tailptr = 4
            Else
                tailptr += 1
            End If
            numberofitems += 1
            Return 1
        End If

    End Function
    Function dequeue()
        Dim removed As saledata
        removed.saleid = " "
        removed.quantity = -1

        If Not numberofitems = 5 Then
            removed = circularqueue(headptr)
            numberofitems -= 1
            If headptr = 4 Then
                headptr = 0
            Else
                headptr += 1
            End If
            Return removed
        Else
            Return Nothing
        End If
    End Function
    Sub enterrecord()
        Dim record As saledata
        WriteLine("enter id")
        record.saleid = ReadLine()
        WriteLine("enter quantity")
        record.quantity = ReadLine()
        If enqueue(record) = -1 Then
            WriteLine("full")
        Else writeline("stored")
        End If
    End Sub
    Dim circularqueue(5) As saledata
    Dim headptr, tailptr As Integer
    Dim numberofitems As Integer
    Sub Main()
        Dim returnvalue As saledata
        headptr = 0
        tailptr = 0
        numberofitems = 0
        For x = 0 To 4
            circularqueue(x).saleid = " "
            circularqueue(x).quantity = -1
        Next
        enterrecord()
        enterrecord()
        enterrecord()
        enterrecord()
        enterrecord()
        enterrecord()
        returnvalue = dequeue()
        If returnvalue.saleid = " " Then
            WriteLine("queue is empty")
        Else
            WriteLine(returnvalue.saleid & " " & returnvalue.quantity)
        End If
        enterrecord()
        For x = 0 To 4
            WriteLine(circularqueue(x).saleid & " " & circularqueue(x).quantity)
        Next
        ReadLine()
    End Sub

End Module
