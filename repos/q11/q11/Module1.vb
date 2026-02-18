Imports System.Console
Module Module1
    Sub Main()
        Dim inputString As String = "Your input string here"
        Dim counts(25) As Integer
        For Each ch As Char In inputString
            Dim uppercaseChar As Char = Char.ToUpper(ch)
            If Char.IsLetter(uppercaseChar) Then
                counts(Asc(uppercaseChar) - Asc("A"c)) += 1
            End If
        Next
        For i As Integer = 0 To 25
            If counts(i) > 0 Then
                Console.WriteLine(Chr(i + Asc("A"c)) & ": " & counts(i))
            End If
        Next
    End Sub
End Module
