Imports System.Console
Imports System.IO
Imports System.Net.Security
Imports System.Runtime.Serialization.Formatters
Module Module1
    Dim wordarray(100) As String
    Dim numwords As Integer
    Sub Readwords(ByVal x As String)
        Try
            Dim filereader As StreamReader = New StreamReader(x)
            numwords = 0
            While Not filereader.EndOfStream
                wordarray(numwords) = filereader.ReadLine()
                numwords = numwords + 1
            End While
            filereader.Close()
        Catch ex As Exception
            WriteLine("Invalid file")
        End Try
        Call PLay()
    End Sub

    Sub PLay()
        Dim found As Boolean
        Dim numanswers = 0
        Dim i As Integer = 0
        Dim ans As String
        ans = " "
        WriteLine("The word is : " & wordarray(0))
        WriteLine("The number of answers for this word are : " & numwords - 1)
        Do Until ans = "no"
            found = False
            WriteLine("Guess the answers (Enter no to stop)")
            ans = ReadLine()
            For i = 1 To numwords
                If ans = wordarray(i) Then
                    WriteLine("Correct answer")
                    numanswers = numanswers + 1
                    wordarray(i) = " "
                    found = True
                End If
            Next
            If found = False And ans <> "no" Then
                WriteLine("Try again")
            End If
        Loop
        WriteLine("You guessed " & (numanswers / (numwords - 1)) * 100 & "% of the answers")
        WriteLine("The answers you did not guess are : ")
        For i = 1 To numwords - 1
            If wordarray(i) <> " " Then
                WriteLine(wordarray(i))
            End If
        Next


    End Sub
    Sub Main()
        Dim filelevel As String
        filelevel = " "
        Do Until filelevel = "easy" Or filelevel = "hard" Or filelevel = "medium"
            WriteLine("enter difficulty(easy medium or hard) : ")
            filelevel = ReadLine()
        Loop
        If filelevel = "easy" Or filelevel = "Easy" Then
            Call Readwords("Easy.txt")
        ElseIf filelevel = "Medium" Or filelevel = "medium" Then
            Call Readwords("Medium.txt")
        ElseIf filelevel = "Hard" Or filelevel = "hard" Then
            Call Readwords("Hard.txt")
        End If
        'Dim i As Integer = 0
        'numwords = 3
        'For i = 0 To numwords - 1
        '    WriteLine("Enter word")
        '    wordarray(i) = ReadLine()
        'Next
        'Call PLay()
        ReadLine()
    End Sub

End Module
