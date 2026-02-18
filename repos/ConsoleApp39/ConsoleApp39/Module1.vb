Imports System.IO

Module Module1
    Function recursiveinsertion(integerarray() As Integer, numberelements As Integer)
        Dim lastitem, checkitem As Integer
        Dim loopagain As Boolean
        If numberelements <= 1 Then
            Return integerarray
        Else
            Call recursiveinsertion(integerarray, numberelements - 1)
            lastitem = integerarray(numberelements - 1)
            checkitem = numberelements - 2
        End If
        loopagain = True
        If checkitem < 0 Then
            loopagain = False
        ElseIf integerarray(checkitem) < lastitem Then
            loopagain = False
        End If
        While loopagain
            integerarray(checkitem + 1) = integerarray(checkitem)
            checkitem = checkitem - 1
            If checkitem < 0 Then
                loopagain = False
            ElseIf integerarray(checkitem) < lastitem Then
                loopagain = False
            End If
        End While
        integerarray(checkitem + 1) = lastitem
        Return integerarray
    End Function
    Sub Main()
        Dim numberarray() As Integer = {100, 85, 644, 22, 15, 8, 1}

        Call recursiveinsertion(numberarray, 7)
        WriteLine("recursive")
        For x = 0 To 6
            WriteLine(numberarray(x))
        Next

    End Sub

End Module
