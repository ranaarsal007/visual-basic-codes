Imports System.CodeDom
Imports System.Console
Module Module1
    Dim stack(9) As Integer
    Dim baseptr, topptr, newitem, item As Integer
    Sub initialisestack()
        For i = 0 To stack.Length - 1
            stack(i) = 0
        Next i
        baseptr = 0
        topptr = -1
    End Sub
    Sub push(newitem)
        If topptr = stack.Length - 1 Then
            WriteLine("stack is full")
        Else
            topptr = topptr + 1
            stack(topptr) = newitem
        End If
    End Sub
    Function pop() As Integer
        If topptr = -1 Then
            WriteLine("the stack is empty")
        Else
            item = stack(topptr)
            topptr = topptr - 1
        End If
        Return item
    End Function
    Sub outputstack()
        For i = 0 To topptr
            WriteLine(stack(i))
        Next i
    End Sub
    Sub Main()
        Dim x As String
        Call initialisestack()
        While x <> "end"
            WriteLine("enter you want to push or pop")
            x = ReadLine()
            If x = "push" Then
                WriteLine("enter a new item")
                newitem = ReadLine()
                Call push(newitem)
            ElseIf x = "pop" Then
                item = pop()
                WriteLine("The popped item is : " & item)
            End If
        End While

        Call outputstack()
        ReadLine()
    End Sub

End Module
