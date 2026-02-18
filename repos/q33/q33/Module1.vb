Imports System.Console
Imports System.IO
Imports System.Runtime.Remoting.Messaging
Module Module1
    'part a
    Dim queueData(19) As String
    Dim startpointer As Long = 0
    Dim endpointer As Long = -1
    'part b
    Function enqueue(item) As Boolean
        If endpointer = 19 Then
            Return False
        Else
            endpointer += 1
            queueData(endpointer) = item
            Return True
        End If
    End Function
    'part c
    Function readfile() As Integer
        WriteLine("enter file name: ")
        Dim filename As String = ReadLine()
        If Not File.Exists(filename) Then
            Return -1
        End If
        Dim thisfile As New StreamReader(filename)
        While Not thisfile.EndOfStream
            If Not enqueue(thisfile.ReadLine) Then
                Return 2
            End If

        End While
        thisfile.Close()
        Return 1
    End Function
    Function remove()
        Dim x As String = " "
        If startpointer < 19 Then
            x = queueData(startpointer) & " " & queueData(startpointer + 1)
            startpointer += 2
        End If
        If x = " " Then
            Return "No item"
        Else
            Return x
        End If
    End Function
    Sub Main()
        'part d i
        Dim result As Integer = readfile()
        If result = -1 Then
            Write("the text file could not be found")
        ElseIf result = 1 Then
            Write("all items were added to the queue")
        ElseIf result = 2 Then
            Write("the queue was full ")
        End If
        ReadLine()
    End Sub

End Module
