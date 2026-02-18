Module Module1

    Sub Main()
        Dim array() As Integer = {12, 15, 209, 248, 1, 6, 90}
        Dim n As Integer = array.Length - 2
        Dim nomoreswaps As Boolean
        For i = 0 To array.Length - 1
            Console.WriteLine(array(i))
        Next
        Console.WriteLine("press any key to continue")
        Console.ReadKey()
        Do
            nomoreswaps = True

            For j = 0 To n
                If array(j) > array(j + 1) Then
                    Dim temp As Integer = array(j + 1)
                    array(j + 1) = array(j)
                    array(j) = temp
                    nomoreswaps = False
                End If
            Next
            n = n - 1
        Loop Until nomoreswaps = True
        For i = 0 To array.Length - 1
            Console.WriteLine(array(i))
        Next
        Console.ReadLine()
    End Sub


End Module