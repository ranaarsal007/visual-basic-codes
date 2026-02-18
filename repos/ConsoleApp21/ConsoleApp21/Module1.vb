Imports System.Console
Module Module1

    Sub Main()
        Dim day, month, year As Integer
        WriteLine("enter day")
        day = ReadLine()
        WriteLine("enter month")
        month = ReadLine()
        WriteLine("enter year")
        year = ReadLine()
        If year < 100 Then
            If year >= 31 Then
                year += 1900
            Else
                year += 2000
            End If
        End If
        Dim months() As String = {"January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December"}
        Dim suffix As String
        If day Mod 10 = 1 And day <> 11 Then
            suffix = "st"
        ElseIf day Mod 10 = 2 And day <> 12 Then
            suffix = "nd"
        ElseIf day Mod 10 = 3 And day <> 13 Then
            suffix = "rd"
        Else
            suffix = "th"
        End If
        If month >= 1 And month <= 12 Then
            WriteLine($"{day}{suffix} {months(month - 1)} {year}")
        Else
            WriteLine("Invalid month.")
        End If
        ReadLine()

    End Sub

End Module
