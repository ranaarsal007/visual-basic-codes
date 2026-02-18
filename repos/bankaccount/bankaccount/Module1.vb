Imports System.Console
Public Class bankaccount
        Private customername As String
        Private customerbalance As Double
        Sub New()
            customerbalance = 0.0
        End Sub
        Sub New(ByVal amount As Double)
            customerbalance = amount
        End Sub
        Sub setname(ByVal newname As String)
            customername = newname
        End Sub
        Function getname() As String
            Return customername
        End Function
        Public Sub deposit(ByVal amount As Double)
            customerbalance += amount
        End Sub
        Function getbalance() As String
            Return customerbalance
        End Function
    End Class
Module bankaccounttest
    Sub Main()
        Dim account1 As bankaccount = New bankaccount(1501)
        Dim account2 As bankaccount = New bankaccount(5309)
        account1.setname("falak gujjar")
        account2.setname("tipu palwan")
        WriteLine(account1.getname() & "balance is : " & account1.getbalance & "$")
        WriteLine(account2.getname() & "balance is : " & account2.getbalance & "$")
        account1.deposit(699)
        account2.deposit(3700)
        WriteLine(account1.getname() & "new balance is : " & account1.getbalance & "$")
        WriteLine(account2.getname() & "new balance is : " & account2.getbalance & "$")
    End Sub

End Module
