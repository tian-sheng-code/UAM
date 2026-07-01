Imports System.ServiceProcess
Imports System.Timers
Imports System.Collections.Generic
Imports System.Net
Imports System.Configuration
Imports System.IO


Public Class BackgroundTask
    Dim lstTasks As List(Of BackgroundTaskItem) = New List(Of BackgroundTaskItem)

#Region "Task implementation"


    'Function DoSomething() As String
    '  Utils.Log("perform A")
    '  Utils.Log("perform B")
    '  Return Nothing
    'End Function


    'Function DoOtherThing() As String
    '  Utils.Log("sleep 2000")
    '  System.Threading.Thread.Sleep(2000)
    '  If Rnd() < 0.1 Then
    '    Return "error encountered in DoOtherThing"
    '  End If
    '  Return Nothing
    'End Function


    Function ImportEmployee() As String
        Utils.Log("exec ImportEmployee")

        Dim objImport As EmployeeImportManager = New EmployeeImportManager()
        Dim lstAllMsg As List(Of String) = New List(Of String)()
        Dim strError As String = ""

        objImport.ImportData(lstAllMsg)

        Utils.Log("exec ImportEmployee finish")
        Return Nothing
    End Function

    Function SendReminderEmail() As String
        Utils.Log("exec SendReminderEmail")

        Dim objMessage As New MessageObject
        Dim objReminder As ReminderManager = New ReminderManager()
        Dim strError As String = ""

        objReminder.SendReminderEmail(objMessage)

        Utils.Log("exec SendReminderEmail finish")
        Return Nothing
    End Function

    Function MonitorEmailLog() As String
        Utils.Log("exec MonitorEmailLog")

        SchedulerManager.MonitorEmailLog()

        Utils.Log("exec MonitorEmailLog finish")
        Return Nothing
    End Function

    Function SendPendingRequestList() As String
        Utils.Log("exec SendPendingRequestList")

        Dim objMessage As New MessageObject
        Dim objOutstanding As OutstandingRequestManager = New OutstandingRequestManager(OutstandingListType.REQUEST)
        objOutstanding.SendPendingRequestList()

        Utils.Log("exec SendPendingRequestList finish")
        Return Nothing

    End Function


#End Region

#Region "Start and stop windows service"

    Public Sub StartTasks()
        Utils.Log("service is started...")
        GeneralManager.ServerConn_RetryAttempt(3)

        'add and start tasks
        lstTasks.Clear()
        'lstTasks.Add(New BackgroundTaskItem("DoSomething", New BackgroundTaskItem.TriggeredHandler(AddressOf DoSomething), True))
        'lstTasks.Add(New BackgroundTaskItem("DoOtherThing", New BackgroundTaskItem.TriggeredHandler(AddressOf DoOtherThing), True))

        lstTasks.Add(New BackgroundTaskItem("ImportEmployee", New BackgroundTaskItem.TriggeredHandler(AddressOf ImportEmployee), True))

        lstTasks.Add(New BackgroundTaskItem("SendReminderEmail", New BackgroundTaskItem.TriggeredHandler(AddressOf SendReminderEmail), True))

        lstTasks.Add(New BackgroundTaskItem("MonitorEmailLog", New BackgroundTaskItem.TriggeredHandler(AddressOf MonitorEmailLog), True))

        ' lstTasks.Add(New BackgroundTaskItem("SendPendingRequestList", New BackgroundTaskItem.TriggeredHandler(AddressOf SendPendingRequestList), True))

    End Sub

    Public Sub StopTasks()
        Utils.Log("service is stopped...")

        For Each objTask As BackgroundTaskItem In lstTasks
            objTask.StopTask()
        Next
    End Sub


#End Region

#Region "Testing"

    ''' <summary>
    ''' Open project properties.
    ''' Change application type from Windows Service to Console Application.
    ''' Change startup object from WindowsService to BackgroundTask.
    ''' Revert back for live deployment
    ''' </summary>
    ''' <param name="args"></param>
    ''' <remarks></remarks>
    Public Shared Sub Main(args As String())
        Console.WriteLine("Press any key to stop...")

        Dim obj As BackgroundTask = New BackgroundTask()
        obj.StartTasks()

        Console.ReadKey()
    End Sub
#End Region

End Class
