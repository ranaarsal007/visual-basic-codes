Module Module1

    Sub Main()
        Dim grade As Integer
        Console.WriteLine("please enter your grade")
        grade = Console.ReadLine()
        If grade < 0 Or grade > 100 Then
            Console.WriteLine("error: grade must be between 0 to 100")
        ElseIf grade >= 80 Then
            Console.WriteLine("grade A ")
        ElseIf grade >= 70 Then
            Console.WriteLine("Grade B")
        ElseIf grade >= 60 Then
            Console.WriteLine("Grade C")
        ElseIf grade >= 50 Then
            Console.WriteLine("Grade D")
        ElseIf grade >= 45 Then
            Console.WriteLine("Grade E")
        Else
            Console.WriteLine("Grade U")
        End If

        Console.ReadLine()





    End Sub

End Module
