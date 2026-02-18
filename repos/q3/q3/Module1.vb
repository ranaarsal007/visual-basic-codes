Imports System.Console
Imports q3.character
Module Module1
    'q3ai
    Class character
        Private xposition As Integer
        Private yposition As Integer
        Private name As String
        Sub New(xpositiont, ypositiont, namet)
            xposition = xpositiont
            yposition = ypositiont
            name = namet
        End Sub
        'q3aii
        Function getxposition()
            Return xposition
        End Function
        Function getyposition()
            Return yposition
        End Function
        'q3aiii
        Function setxposition(value)
            xposition = xposition + value
            If xposition > 10000 Then
                xposition = 10000
            ElseIf xposition < 0 Then
                xposition = 0
            End If
        End Function
        Function setyposition(value)
            yposition = yposition + value
            If yposition > 10000 Then
                yposition = 10000
            ElseIf yposition < 0 Then
                yposition = 0
            End If
        End Function
        'q3iv
        Overridable Sub move(direction)
            If direction = "up" Then
                setyposition(10)
            ElseIf direction = "down" Then
                setyposition(-10)
            ElseIf direction = "right" Then
                setxposition(10)
            ElseIf direction = "left" Then
                setxposition(-10)
            End If
        End Sub
        'q3ci
        Class bikecharacter
            Inherits character
            Sub New(xpositiont, ypositiont, namet)
                MyBase.New(xpositiont, ypositiont, namet)
            End Sub
            'q3cii
            Overrides Sub move(direction)
                If direction = "up" Then
                    setyposition(20)
                ElseIf direction = "down" Then
                    setyposition(-20)
                ElseIf direction = "right" Then
                    setxposition(20)
                ElseIf direction = "left" Then
                    setxposition(-20)
                End If
            End Sub
        End Class
    End Class

    Sub Main()
        'q3b
        Dim karla As bikecharacter = New bikecharacter(100, 50, "karla")
        'q3d
        Dim jack As character = New character(50, 50, "jack")
        'q3ei
        Do
            Dim charactertomove, direction As String
            WriteLine("Would you like to move Jack or Karla?")
            charactertomove = ReadLine().ToLower()
            While charactertomove <> "jack" AndAlso charactertomove <> "karla"
                WriteLine("Invalid input. Try again.")
                charactertomove = ReadLine().ToLower()
            End While

            WriteLine("Which direction do you want to move? (up, down, right, left)")
            direction = ReadLine().ToLower()
            While direction <> "up" AndAlso direction <> "down" AndAlso direction <> "right" AndAlso direction <> "left"
                WriteLine("Invalid direction. Try again.")
                direction = ReadLine().ToLower()
            End While

            If charactertomove = "jack" Then
                jack.move(direction)
                WriteLine("Jack's new position is X =" & jack.getxposition() & "Y =" & jack.getyposition())
            Else
                karla.move(direction)
                WriteLine("Karla's new position is X =" & karla.getxposition() & "Y =" & karla.getyposition())
            End If

            WriteLine("Would you like to continue? Enter 'true' to continue, or anything else to quit.")
        Loop While ReadLine().ToLower() = "true"



    End Sub

End Module
