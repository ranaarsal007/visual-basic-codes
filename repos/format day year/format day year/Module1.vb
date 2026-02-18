Imports System.Console
Module Module1

    Sub Main()
        Dim today, tomorrow, nextyear As Date
        today = Now()
        WriteLine(Now)
        WriteLine("date: " & Format(today, "dd/mm/yy"))
        WriteLine("time: " & Format(today, "hh:mm:ss"))

        tomorrow = today.AddDays(1)
        WriteLine("tomorrows date: " & Format(tomorrow, "dd/mm/yy"))
        nextyear = today.AddYears(1)
        WriteLine("Next Year: " & Format(nextyear, "dd/mm/yy"))
        ReadLine()

    End Sub

End Module
