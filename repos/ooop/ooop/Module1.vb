Imports System.Console
Imports System.IO
Module Module1
    Dim employeearray(8) As employee
    Class employee
        Private hourlypay As Double
        Private employeenum As String
        Private jobtitle As String
        Private payyear2022(52) As Double
        Public Sub New(ByVal pHourlypay As Double, ByVal pemployeenum As String, ByVal pjobtitle As String)
            hourlypay = pHourlypay
            employeenum = pemployeenum
            jobtitle = pjobtitle
            For i = 0 To 51
                payyear2022(i) = 0.0
            Next i
        End Sub
        Public Function getemployeenum() As String
            Return employeenum
        End Function
        Overridable Sub setpay(pweeknum As Integer, ptotalhours As Double)
            payyear2022(pweeknum - 1) = hourlypay * ptotalhours
        End Sub
        Public Function gettotalpay() As Double
            Dim totalpay As Double = 0
            For i = 0 To 51
                totalpay = totalpay + payyear2022(i)
            Next i
            Return totalpay
        End Function
        Sub enterhours()
            Try
                Dim textfile As String = "Hoursweek1.txt"
                Dim filereader As New StreamReader(textfile)
                Dim employeeid As String
                For i = 0 To 7
                    employeeid = filereader.ReadLine()
                    For j = 0 To 7
                        If employeearray(j).getemployeenum = employeeid Then
                            employeearray(j).setpay(1, filereader.ReadLine())
                        End If
                    Next
                Next
                filereader.Close()
            Catch ex As Exception
                WriteLine("invalid file")
            End Try
        End Sub
    End Class
    Class manager
        Inherits employee
        Private bonuspay As Double
        Sub New(ByVal pHourlypay As Double, ByVal pemployeenum As String, ByVal pjobtitle As String, ByVal pbonuspay As Double)
            MyBase.New(pHourlypay, pemployeenum, pjobtitle)
            bonuspay = pbonuspay
        End Sub
        Overrides Sub setpay(pweeknum As Integer, ptotalhours As Double)
            ptotalhours = ptotalhours * (bonuspay / 100 + 1)
            MyBase.setpay(pweeknum, ptotalhours)
        End Sub
    End Class
    Sub Main()
        Dim pay, bonus As Single
        Dim title, id, temp As String
        Dim numemployee As Integer = 0
        Try
            Dim textfile As String = "Employees.txt"
            Dim filereader As New StreamReader(textfile)
            For i = 0 To 7
                pay = filereader.ReadLine()
                id = filereader.ReadLine()
                temp = filereader.ReadLine()
                If Single.Parse(temp, bonus) Then
                    bonus = temp
                    title = filereader.ReadLine
                    employeearray(numemployee) = New manager(id, pay, title, bonus)
                Else
                    title = temp
                    employeearray(numemployee) = New employee(id, pay, title)
                End If
                numemployee += 1
                EnterHours()
                For Y = 0 To 7
                    WriteLine(employee(Y).GetEmployeeNumber & " " & employee(Y).gettotalpay())
                Next

            Next
            filereader.Close()
        Catch ex As Exception
            WriteLine("invalid file")
        End Try
    End Sub

End Module
