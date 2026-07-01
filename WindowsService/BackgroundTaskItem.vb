Imports System.Timers

Public Class BackgroundTaskItem
    Inherits Timer

    Public Delegate Function TriggeredHandler() As String

    Public Name As String = ""
    Public Handler As TriggeredHandler = Nothing
    Public IsRunning As Boolean = False

    Public ReadOnly Property Timeout As Integer
        Get
            Return Val(AppConfig.Instance.GetProperty(Name & "TimeoutSeconds"))
        End Get
    End Property

    Public ReadOnly Property Hours As String
        Get
            Return AppConfig.Instance.GetProperty(Name & "Hours")
        End Get
    End Property

    Public Sub New(ByVal rStrName As String, ByVal rHandler As TriggeredHandler, ByVal rBlnInitStart As Boolean)
        Name = rStrName
        Handler = rHandler
        AddHandler Elapsed, AddressOf ExecuteTask

        Utils.Log("Task: " & ToString())

        'check if no timeout, do not start task
        If Timeout <= 0 Then Exit Sub

        'service is running
        If rBlnInitStart Then Me.Interval = 1000 Else Me.Interval = Timeout
        IsRunning = True

        'start timer, first execution will be triggered by timer
        Start()
    End Sub

    Sub ExecuteTask(ByVal sender As Object, ByVal e As ElapsedEventArgs)
        'stop the timer to prevent multiple execution
        Me.Stop()

        'check hours
        Dim dtLastExecuted As DateTime = CDate(AppConfig.Instance.GetProperty(Name & "LastExecuted"))
        Dim arrHours() As String = Hours.Split(";")
        Dim dtNow As DateTime = Now
        Dim lngTicks As Long = dtNow.Ticks
        Dim strHourMatch As String = String.Empty

        If String.IsNullOrEmpty(Hours) Then
            strHourMatch = dtNow.ToString("HHmmss")
        ElseIf arrHours.Contains(dtNow.ToString("HH")) And dtNow.ToString("yyyyMMddHH") <> dtLastExecuted.ToString("yyyyMMddHH") Then
            strHourMatch = dtNow.ToString("HH")
        ElseIf arrHours.Contains(dtNow.ToString("HHmm")) And dtNow.ToString("yyyyMMddHHmm") <> dtLastExecuted.ToString("yyyyMMddHHmm") Then
            strHourMatch = dtNow.ToString("HHmm")
        End If

        If Not String.IsNullOrEmpty(strHourMatch) And Timeout > 0 Then

            'update last execution time to db
            AppConfig.Instance.SetProperty(Name & "LastExecuted", dtNow.ToString("dd-MMM-yyyy HH:mm:ss"))

            Utils.Log(Name & " " & strHourMatch & " executing...")

            Try
                'invoke the task handler 
                Dim strResult As String = Handler.Invoke()
                If Not String.IsNullOrEmpty(strResult) Then Throw New Exception(strResult)
            Catch ex As Exception
                Utils.Log("*** " & Name & " error: " & ex.Message)
                Utils.SendEmailError("UAM-Sch " & Name & " Error", ex)
            End Try

            Dim ts As TimeSpan = New TimeSpan(Now.Ticks - lngTicks)
            Utils.Log(Name & " executed in " & ts.Milliseconds & " ms")

        End If

        'start the timer again
        If IsRunning Then
            Me.Interval = Timeout * 1000
            Me.Start()
        End If
    End Sub

    Public Sub StopTask()
        'stop the timer
        Me.Stop()

        'set service is not running
        Me.IsRunning = False
    End Sub

    Public Sub RefreshTask()
        If Timeout > 0 Then
            Me.Interval = Timeout
            Me.Start()
        Else
            Me.Stop()
        End If
        Utils.Log("Task: " & ToString())
    End Sub

    Public Overrides Function ToString() As String
        Return Name & " timeout:" & Timeout & " hours:" & Hours & " lastexecuted:" & CDate(AppConfig.Instance.GetProperty(Name & "LastExecuted")).ToString("dd-MMM-yyyy HH:mm:ss")
    End Function

End Class
