Imports System.Console
Module Module1

    Sub Main()
        Dim even As New List(Of Integer)
        Dim odd As New List(Of Integer)
        For i As Integer = 0 To 99
            If i Mod 2 = 0 Then
                even.Add(i)
            Else
                odd.Add(i)
            End If
        Next
        WriteLine("even numbers:")
        For Each num In even
            Write(num & " ")
        Next
        WriteLine(vbCrLf & "odd number")
        For Each num In odd
            Write(num & " ")
        Next
        ReadLine()

    End Sub

End Module
