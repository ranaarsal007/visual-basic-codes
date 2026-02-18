Imports System.IO
Imports System.Console
Module Module1
    Structure Tbook
        Dim isbn As String
        Dim title As String
        Dim price As Double
        Dim yearofpublication As Integer
    End Structure
    Dim books(10) As Tbook
    Dim filename = "c:\icmss.txt"
    Sub createnewbookfile()
        Dim currentfile As FileStream
        currentfile = New FileStream(filename, FileMode.Create)
        WriteLine(" file created ")
        currentfile.Close()
        WriteLine("file is created on the given station ")
        ReadLine()
    End Sub
    Sub writebooks()
        Dim currentfile As FileStream
        Dim currentfilewriter As BinaryWriter
        Dim index As Integer
        Dim bookcount As Integer = 10
        currentfile = New FileStream(filename, FileMode.Create)
        currentfilewriter = New BinaryWriter(currentfile)
        For index = 0 To bookcount
            currentfilewriter.Write(books(index).isbn)
            currentfilewriter.Write(books(index).title)
            currentfilewriter.Write(books(index).price)
            currentfilewriter.Write(books(index).yearofpublication)
        Next
        currentfile.Close()
        currentfilewriter.Close()
        WriteLine("11 books written to file")
        ReadLine()

    End Sub

    Sub readbook()
        Dim currentfile As FileStream
        Dim currentfilereader As BinaryReader
        currentfile = New FileStream(filename, FileMode.Open)
        currentfilereader = New BinaryReader(currentfile)
        Dim book As Tbook
        Do While currentfile.Position < currentfile.Length
            book.isbn = currentfilereader.ReadString
            book.title = currentfilereader.ReadString
            book.price = currentfilereader.ReadDecimal
            book.yearofpublication = currentfilereader.ReadInt32

            printbooks(book)

        Loop
        currentfile.Close()
        currentfilereader.Close()
        ReadLine()
    End Sub
    Sub appendbook()
        Dim currentfile As FileStream
        Dim currentfilewriter As BinaryWriter
        Dim anwser As Char
        currentfile = New FileStream(filename, FileMode.Append)
        currentfilewriter = New BinaryWriter(currentfile)
        Dim book As Tbook
        book.isbn = "7789"
        book.title = "appended book 12"
        book.price = 2000
        book.yearofpublication = 2001
        WriteLine("add another book? Y/N")
        anwser = ReadLine()
        If anwser = "Y" Then
            currentfilewriter.Write(book.isbn)
            currentfilewriter.Write(book.title)
            currentfilewriter.Write(book.price)
            currentfilewriter.Write(book.yearofpublication)
        End If
        currentfile.Close()
        currentfilewriter.Close()
        WriteLine("book written to file")
        ReadLine()
    End Sub
    Sub fillbook()
        Dim rn As Random = New Random()
        For i = 0 To 10
            books(i).isbn = rn.Next(1000, 189900).ToString()
            books(i).price = rn.Next(100, 1000)
            books(i).title = "book NO. " + (i + 1).ToString()
            books(i).isbn = rn.Next(1950, 2024)
        Next
    End Sub
    Sub printbooks(ByVal book As Tbook)
        WriteLine()
        WriteLine(book.isbn)
        WriteLine(book.title)
        WriteLine(book.price)
        WriteLine(book.yearofpublication)


    End Sub
    Sub Main()
        fillbook()


        writebooks()
        appendbook()
        readbook()
    End Sub

End Module
