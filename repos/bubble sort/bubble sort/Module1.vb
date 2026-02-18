Module Module1

    Sub Main()
        Dim array() As Integer = {12, 15, 20, 24, 1, 6, 9}
        Dim val, index As Integer
        Console.WriteLine("enter search value")
        val = Console.ReadLine()
        index = -1
        Dim found As Boolean = False
        Do
            index = index + 1
            If array(index) = val Then
                found = True
            End If
        Loop Until found = True Or index >= array.Length - 1
        If found = True Then
            Console.WriteLine("value found" & "at location" & index)
        Else
            Console.WriteLine("value not found")
        End If
        Console.ReadKey()
    End Sub

End Module
