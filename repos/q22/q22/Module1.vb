Imports System.Console
Module Module1
    'parta
    Class hiddenbox
        Private boxname As String
        Private creator As String
        Private datehidden As Date
        Private gamelocation As String
        Private lastfinds(9, 1) As String
        Private active As Boolean
        'partb
        Public Sub New(pboxname As String, pcreator As String, pgamelocation As String, pdatehidden As Date)
            boxname = pboxname
            creator = pcreator
            datehidden = pdatehidden
            gamelocation = pgamelocation
            active = False
            For i = 0 To 9
                For j = 0 To 1
                    lastfinds(i, j) = " "
                Next
            Next
        End Sub
        'partc
        Function getboxname() As String
            Return boxname
        End Function
        Function getgamelocation() As String
            Return gamelocation
        End Function
    End Class
    'part e 
    Class puzzlebox
        Inherits hiddenbox
        Private puzzletext As String
        Private solution As String
        Public Sub New(pboxname, pcreator, pdatehidden, pgamelocation, ppuzzletext, psolution)
            MyBase.New(pboxname, pcreator, pdatehidden, pgamelocation)
            puzzletext = ppuzzletext
            solution = psolution
        End Sub

    End Class

    'part d ii
    Sub newbox(theboxes() As hiddenbox)
        Dim boxcount As Integer
        Write("name: ")
        Dim name As String = ReadLine()
        Write("creator: ")
        Dim creator As String = ReadLine()
        Write("data hidden: ")
        Dim datahidden As Date = ReadLine()
        Write("game location: ")
        Dim gamelocation As String = ReadLine()
        Dim thisbox As New hiddenbox(name, creator, gamelocation, datahidden)
        theboxes(boxcount) = thisbox
        boxcount += 1
    End Sub
    Sub Main()
        'part d i
        Dim theboxes(9999) As hiddenbox
        'part d iii
        newbox(theboxes)
        ReadLine()

    End Sub

End Module
