Imports System.Console
Imports System.Net.Security
Module Module1
    Dim enternum, maxnum, headptr, tailptr, item, x As Integer
    Dim queue(8) As Integer
    Sub initialize()
        maxnum = queue.Length
        For i = 0 To maxnum - 1
            queue(i) = 0
        Next i
        tailptr = -1
        headptr = 0
        enternum = 0
    End Sub
    Sub inputqueue()
        WriteLine("enter the value you want to add")
        item = ReadLine()
        If enternum < maxnum Then
            If tailptr = maxnum - 1 Then
                tailptr = 0
            Else tailptr = tailptr + 1
                enternum = enternum + 1
                queue(tailptr) = item
            End If
        Else WriteLine("the queue is full")

        End If
    End Sub
    Function dequeue()
        If enternum = 0 Then
            WriteLine("the queue is empty")
        Else
            If headptr = maxnum - 1 Then
                x = queue(headptr)
                headptr = 0
                enternum = enternum - 1
            Else x = queue(headptr)
                headptr = headptr + 1
                enternum = enternum - 1
            End If
        End If
    End Function
    Sub outputqueue()
        If headptr < tailptr Then
            While headptr <= tailptr
                WriteLine(queue(headptr))
                headptr = headptr + 1
            End While
        Else While headptr <= maxnum - 1
                WriteLine(queue(headptr))
                headptr = headptr + 1
            End While
            headptr = 0
            While headptr <= tailptr
                WriteLine(queue(headptr))
                headptr = headptr + 1
            End While
        End If
    End Sub

    Sub Main()

        Call initialize()

        Call inputqueue()
        Call inputqueue()
        Call inputqueue()
        Call inputqueue()
        Call inputqueue()
        Call inputqueue()
        Call inputqueue()
        Call inputqueue()
        Call dequeue()
        Call dequeue()
        Call dequeue()
        Call dequeue()
        Call outputqueue()
        ReadLine()
    End Sub

End Module
