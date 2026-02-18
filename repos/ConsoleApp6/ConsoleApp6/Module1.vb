Module Module1

    Sub Main()
        Console.WriteLine("please enter your first name: ")
        Dim firstname As String = Console.ReadLine()
        Dim message As String = "hello " & firstname & " how are you"
        Console.WriteLine(message)
        Console.ReadLine()
    End Sub

End Module
