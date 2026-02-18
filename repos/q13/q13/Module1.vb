Imports System.Console
Module Module1
    Function validatepassword(ByVal pass As String) As Boolean
        If pass.Length = 0 OrElse pass.Any(Function(c) Not Char.IsLetterOrDigit(c)) Then Return False
        Dim lowerCount As Integer = pass.Count(Function(c) Char.IsLower(c))
        Dim upperCount As Integer = pass.Count(Function(c) Char.IsUpper(c))
        Dim digitCount As Integer = pass.Count(Function(c) Char.IsDigit(c))
        Return lowerCount >= 2 AndAlso upperCount >= 2 AndAlso digitCount >= 3
    End Function
    Sub Main()
        WriteLine(validatepassword("aA1bB2c3"))
        WriteLine(validatepassword("aA1"))
        ReadLine()
    End Sub

End Module
