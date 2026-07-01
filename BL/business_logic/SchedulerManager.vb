Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Data.SqlClient.SqlTransaction
Imports System.Threading
Imports System.Net

Public Class SchedulerManager

#Region "Constructors"

    Private Sub New()
    End Sub

#End Region

    Public Shared Sub Scheduler(ByRef rObjMessage As MessageObject, ByVal rstrNow As String)

        Try
            GeneralManager.Log("Scheduler Start...")
            'Work item Changed: Bug 13147 - Task Scheduler : System access request which have effective time are not activated correctly
            Dim dt_rstrNow = CDate(rstrNow)

            If (dt_rstrNow.TimeOfDay.TotalSeconds = 0) Then
                'no time, force to set
                Dim timespan = DateTime.Now.TimeOfDay
                dt_rstrNow = dt_rstrNow.Add(timespan)
                rstrNow = Format(dt_rstrNow, GeneralManager.GetDateTimeSaveFormatConfig)
            End If
            'Work item Changed: Bug 13147 - Task Scheduler : System access request which have effective time are not activated correctly


            Dim objReminder As ReminderManager = New ReminderManager()
            objReminder.SendReminderEmail(rObjMessage)


            Try
                GeneralManager.Log("TransferEffectiveUser...")
                Dim strLog As String = ApprovalManager.TransferEffectiveUser(True, rObjMessage, rstrNow)
            Catch ex As Exception
                GeneralManager.sentEmail_direct(GeneralManager.GetTechnicalSupportEmail_Backup(), "[" + GeneralManager.GetUAMSiteName + "] TransferEffectiveUser", ex.ToString())
            End Try

            Try
                GeneralManager.Log("ExecuteTransferDepartment...")
                rObjMessage = EmployeeTransferHistoryManager.ExecuteTransferDepartment(GeneralManager.GetDaysBeforeTransfer(), rstrNow)
            Catch ex As Exception
                GeneralManager.sentEmail_direct(GeneralManager.GetTechnicalSupportEmail_Backup(), "[" + GeneralManager.GetUAMSiteName + "] ExecuteTransferDepartment", ex.ToString())
            End Try

            If Not (GeneralManager.GetUAMSiteName = "UAM IT") Then

                Try
                    Dim intOutstandingPeriod As Integer = 7
                    intOutstandingPeriod = GeneralManager.SendReminderOutstandingPeriod
                    Dim dtOutsandingLastSend As Date = Date.Now
                    dtOutsandingLastSend = GeneralManager.SendReminderOutstandingLastExecuted
                    If DateDiff(DateInterval.Day, CDate(Format(dtOutsandingLastSend, "dd-MMM-yyyy")), CDate(rstrNow)) >= intOutstandingPeriod Then
                        Dim requestManager As OutstandingRequestManager = New OutstandingRequestManager(OutstandingListType.REQUEST)
                        requestManager.AutoSizeColumn = False
                        requestManager.SendPendingRequestList()


                        Dim exitClearanceManager As OutstandingRequestManager = New OutstandingRequestManager(OutstandingListType.EXIT_CLEARANCE)
                        exitClearanceManager.AutoSizeColumn = False
                        exitClearanceManager.SendPendingRequestList()

                        GeneralManager.SetConfig("SEND_REMINDER_OUTSTANDING_LAST_EXECUTED", Date.Now.ToString("dd-MMM-yyyy HH:mm:ss"))
                    End If
                Catch ex As Exception
                    GeneralManager.sentEmail_direct(GeneralManager.GetTechnicalSupportEmail_Backup(), "[" + GeneralManager.GetUAMSiteName + "] SEND_REMINDER_OUTSTANDING_LAST_EXECUTED", ex.ToString())
                End Try


                SendEmailOutstandingToProvider(rObjMessage, rstrNow)


                Try
                    rObjMessage = EmployeeManager.SendExitReminderEmailBeforePhysicalLastDate(GeneralManager.GetDaysBeforeExit(), rstrNow)
                Catch ex As Exception
                    GeneralManager.sentEmail_direct(GeneralManager.GetTechnicalSupportEmail_Backup(), "[" + GeneralManager.GetUAMSiteName + "] SendExitReminderEmailBeforePhysicalLastDate", ex.ToString())
                End Try

                Try
                    rObjMessage = EmployeeManager.SendExitReminderEmailOnPhysicalLastDate(0, rstrNow) '0 means current date
                Catch ex As Exception
                    GeneralManager.sentEmail_direct(GeneralManager.GetTechnicalSupportEmail_Backup(), "[" + GeneralManager.GetUAMSiteName + "] SendExitReminderEmailOnPhysicalLastDate", ex.ToString())
                End Try

                Try
                    rObjMessage = EmployeeManager.SendExitReminderEmailAfterPhysicalLastDate(rstrNow)
                Catch ex As Exception
                    GeneralManager.sentEmail_direct(GeneralManager.GetTechnicalSupportEmail_Backup(), "[" + GeneralManager.GetUAMSiteName + "] SendExitReminderEmailAfterPhysicalLastDate", ex.ToString())
                End Try


                If (GeneralManager.GetRequest_HouseKeeping = "Y") Then
                    Monitor_Pending_Request(GeneralManager.GetRequest_HouseKeeping_Reminder)
                    Cancel_Expired_Request(GeneralManager.GetRequest_HouseKeeping_Days)
                End If

                If (GeneralManager.Getscheduler_update_EAS_EmployeeStatus = "Y") Then
                    scheduler_update_EAS_EmployeeStatus(GeneralManager.GetStatusInactive)
                    scheduler_update_EAS_EmployeeStatus(GeneralManager.GetStatusActive)
                End If

            End If

            If (GeneralManager.GetUAMSiteName = "UAM SG") Then

                GeneralManager.Log("DeactivateEmployeeSystemAccount_NoneUAM...")
                SystemDeactivateManager.DeactivateEmployeeSystemAccount_NoneUAM()

                If (Date.Now.Day = 1) Then
                    GeneralManager.Log("Send_IT_Employee...")
                    Send_IT_Employee()
                End If

                If ((Date.Now.Day = 15) Or (Date.Now.Day = 1)) Then
                    GeneralManager.Log("Send_AgeingRpt_HandoverItem...")
                    Send_AgeingRpt_HandoverItem("ITHD", "dd/MMM/yy")
                    Send_AgeingRpt_ReturnItem("ITHD", "dd/MMM/yy")
                End If

                If (GeneralManager.enable_SystemCrossCheck = "Y") Then
                    Try
                        If DateTime.Now.DayOfWeek = DayOfWeek.Saturday Then

                            Dim cancellationTokenSource As New CancellationTokenSource(TimeSpan.FromHours(2))

                            Try
                                ' Create and run the long task
                                Dim longTask As Task = Task.Run(
                                Sub()
                                    Try
                                        GeneralManager.Log("System_CrossCheck Start...")
                                        GeneralManager.System_CrossCheck(cancellationTokenSource.Token, False, "")
                                        GeneralManager.Log("System_CrossCheck End...")
                                    Catch ex As OperationCanceledException
                                        GeneralManager.Log(
                                            "ExternalApp_CrossCheck - Canceled" +
                                            $"Task was canceled after exceeding the timeout: {ex}")
                                    Catch ex As Exception
                                        GeneralManager.Log(
                                            "ExternalApp_CrossCheck - Exception" +
                                            ex.ToString())
                                    Finally
                                        GeneralManager.Log("System_CrossCheck process completed.")
                                    End Try
                                End Sub)

                                longTask.Wait()
                            Catch ex As Exception
                                GeneralManager.Log($"ExternalApp_CrossCheck Unexpected error occurred: {ex}")
                            Finally
                                cancellationTokenSource.Dispose()
                            End Try


                            GeneralManager.System_CrossCheck(CancellationToken.None, True, GeneralManager.GetTechnicalSupportEmail_Backup)

                            GeneralManager.Log("GenADUserList Start...")
                            ADServerManager.GenADUserList(Nothing, False, "")
                            GeneralManager.Log("GenADUserList End...")

                            ADServerManager.GenADUserList(Nothing, True, GeneralManager.GetTechnicalSupportEmail_Backup)
                        End If

                        ' Check if it's the monthly operation day
                        If DateTime.Now.Day = Integer.Parse(GeneralManager.SystemCrossCheck_DayofMonth) AndAlso GeneralManager.GetUAMSiteName = "UAM SG" Then
                            GeneralManager.Log("System_CrossCheck Start...")
                            GeneralManager.System_CrossCheck(CancellationToken.None, True, GeneralManager.GetTechnicalSupportEmail)
                            GeneralManager.Log("System_CrossCheck End...")

                            GeneralManager.Log("GenADUserList Start...")
                            ADServerManager.GenADUserList(Nothing, True, GeneralManager.GetTechnicalSupportEmail)
                            GeneralManager.Log("GenADUserList End...")
                        End If

                    Catch ex As Exception
                        ' Handle any unhandled exceptions
                        GeneralManager.Log("ExternalApp_CrossCheck - Fatal Error" +
                        ex.ToString())
                    End Try
                End If


            End If


            If (GeneralManager.enable_HROne_API = "Y") Then
                If (GeneralManager.GetUAMSiteName = "UAM INDIA") Then
                    GeneralManager.Log("HROneEmployeeAPI...")

                    Dim s As New HROneRetrievalModel
                    s.byLastRun = True

                    EmployeeManager.HROneEmployeeAPI(s, rObjMessage)
                    GeneralManager.Log("HROneEmployeeAPI Completed...")
                End If

            End If

            MonitorEmailLog()
            MonitorSystemDBAccess()

            GeneralManager.Log("Scheduler End...")
            'End If

            '--- Transfer from User_Head_Temp tables



            'Dim strStart As String = ConfigurationManager.AppSettings("StartTime")
            'Dim strEnd As String = ConfigurationManager.AppSettings("EndTime")

            'Dim tsStart As TimeSpan = TimeSpan.FromHours(Convert.ToDouble(strStart))
            'Dim tsEnd As TimeSpan = TimeSpan.FromHours(Convert.ToDouble(strEnd))
            'If (DateTime.Now.TimeOfDay.CompareTo(tsStart) >= 0 And DateTime.Now.TimeOfDay.CompareTo(tsEnd) <0) Then  
            'rstrNow = Format(Convert.ToDateTime(rstrNow), GeneralManager.GetDateTimeEntryFormatConfig)

            'fransisca comment below checking for testing purpose
            'If (CDate(rstrNow).TimeOfDay.CompareTo(tsStart) >= 0) And (CDate(rstrNow).TimeOfDay.CompareTo(tsEnd) < 0) Then

        Catch ex As Exception
            GeneralManager.Log("[" + GeneralManager.GetUAMSiteName + "] Scheduler" + ex.ToString())

        End Try


    End Sub


    Public Shared Sub MonitorSystemDBAccess()




        Try
            GeneralManager.Log("Checking master systems db status...")

            Dim rObjMessage = New MessageObject()

            Dim strServerDown = SystemAccessManager.GetServersStatus()

            If (strServerDown <> "") Then
                Dim strMsgSys As String = "Dear All,<BR><BR>Following system in UAM is having connection issue.<BR>&nbsp;" + strServerDown
                strMsgSys &= "<BR>Best Regards,<BR>Administrator<BR><BR>This is system generated e-mail.<BR>Please do not reply to this e-mail address."

                GeneralManager.Log("[" + GeneralManager.GetUAMSiteName + "] Master Systems DB Status" + strMsgSys)

            End If
        Catch ex As Exception
            GeneralManager.Log("[" + GeneralManager.GetUAMSiteName + "] Master Systems DB Status" + ex.ToString)
        End Try


    End Sub

    Public Shared Sub Monitor_Pending_Request(ByVal strDays As Integer)

        Dim rObjMessage = New MessageObject()

        GeneralManager.Log("Monitor_Pending_Request...")

        Try

            Dim lsApproval As New List(Of Approval)
            lsApproval = ExportDataDB.GetOutstandingRequestbyDays(GeneralManager.GetConnectionString, strDays, rObjMessage)

            For Each objApproval As Approval In lsApproval

                Dim strEmailSubject As String = GeneralManager.GetGlobalResourceObject("Message", "EmailExpiredPendingRequestSubject")
                Dim strEmailMessage As String = GeneralManager.GetGlobalResourceObject("Message", "EmailExpiredPendingRequest")

                strEmailSubject = strEmailSubject.Replace("<RequestId>", objApproval.Request_Sys_No)
                strEmailSubject = strEmailSubject.Replace("<EmployeeID>", objApproval.Emp_ID)

                strEmailMessage = strEmailMessage.Replace("<strDays>", strDays.ToString())
                strEmailMessage = strEmailMessage.Replace("<ExpiredDate>", objApproval.Action_Date)

                GeneralManager.SendEmailWithAttachment(GeneralManager.GetEmailAddress, objApproval.Request_By, "", "", strEmailSubject, strEmailMessage,
                                          objApproval.File_Content, objApproval.File_Name, objApproval.Content_Type,
                                          GeneralManager.GetTransTypeRequest, objApproval.Request_ID)
            Next


        Catch ex As Exception

            GeneralManager.Log("[" + GeneralManager.GetUAMSiteName + "] Monitor_Pending_Request " + ex.ToString)
        End Try



    End Sub

    Public Shared Sub Cancel_Expired_Request(ByVal strDays As Integer)

        Dim rObjMessage = New MessageObject()

        Try
            GeneralManager.Log("Cancel_Expired_Request...")

            Dim lsApproval As New List(Of Approval)
            lsApproval = ExportDataDB.GetOutstandingRequestbyDays(GeneralManager.GetConnectionString, strDays, rObjMessage)

            For Each objApproval As Approval In lsApproval
                ApprovalManager.Cancel_Approval(objApproval.Request_Type, objApproval.Request_ID)
            Next


        Catch ex As Exception
            GeneralManager.Log("[" + GeneralManager.GetUAMSiteName + "] Monitor_Pending_Request " + ex.ToString)
        End Try



    End Sub

    Public Shared Sub scheduler_update_EAS_EmployeeStatus(ByVal type As String)

        Try
            GeneralManager.Log("scheduler_update_EAS_EmployeeStatus...")

            Dim dtsResult As DataSet = Nothing
            Dim rObjMessage = New MessageObject()

            If (type = GeneralManager.GetStatusInactive) Then
                dtsResult = BaseUserDB.get_EAS_RequestUser_Inactive()
            Else
                dtsResult = BaseUserDB.get_EAS_RequestUser_Active()
            End If

            If dtsResult IsNot Nothing Then

                If dtsResult.Tables(0).Rows.Count > 0 Then

                    For i As Integer = 0 To dtsResult.Tables(0).Rows().Count - 1
                        Dim dr As DataRow = dtsResult.Tables(0).Rows(i)

                        If (type = GeneralManager.GetStatusInactive) Then
                            EMSDB.EAS_EmployeeStatus(dr("Emp_ID").ToString(), True, rObjMessage)
                        Else
                            EMSDB.EAS_EmployeeStatus(dr("Emp_ID").ToString(), False, rObjMessage)
                        End If

                    Next

                End If

            End If


        Catch ex As Exception

        End Try


    End Sub


    Public Shared Sub Send_IT_Employee()

        Dim rObjMessage = New MessageObject()

        Try

            Dim strHOD = ""
            Dim lsHOD As List(Of User) = UserManager.GetUsersByUserGroup("HODIT", rObjMessage, "", GeneralManager.GetStatusActive)
            For i = 0 To lsHOD.Count - 1
                strHOD = lsHOD(i).User_ID
                Exit For
            Next

            If (strHOD = "") Then
                GeneralManager.Log("[" + GeneralManager.GetUAMSiteName + "] Send_IT_Employee " + "HODIT not found")
                Return
            End If

            Dim dsResult = EmployeeDB.GetEmployeeIT_AllInstance(strHOD, rObjMessage)


            If (dsResult IsNot Nothing) Then

                Dim strRecipients As String = ""

                Dim lstUser As List(Of User) = UserManager.GetUsersByUserGroup("ViewITRpt", rObjMessage, "", GeneralManager.GetStatusActive)
                For i = 0 To lstUser.Count - 1
                    strRecipients = strRecipients & ";" & lstUser(i).Email
                Next

                GeneralManager.GenerateExcel_byDt(dsResult.Tables(0), "UAM IT Employee List", strRecipients)
            End If

        Catch ex As Exception
            GeneralManager.Log("[" + GeneralManager.GetUAMSiteName + "] Send_IT_Employee" + ex.ToString())
        End Try
    End Sub

    Public Shared Sub Send_AgeingRpt_HandoverItem(ByVal strProviderCode As String, ByVal strDateFormat As String)

        Dim rObjMessage = New MessageObject()

        Try

            Dim objMessage = New MessageObject()
            Dim dt_excel As DataTable = Nothing


            Dim dsResult = ExportDataDB.AgeingRpt_HandoverItem(GeneralManager.GetConnectionString, strProviderCode, strDateFormat, objMessage)



            dt_excel = dsResult.Tables(0)

            If (dt_excel IsNot Nothing) Then

                Dim strRecipients As String = ""

                Dim lstUser As List(Of User) = UserManager.GetUsersByUserGroup("ITRptViewer", rObjMessage, "", GeneralManager.GetStatusActive)
                For i = 0 To lstUser.Count - 1
                    strRecipients = strRecipients & ";" & lstUser(i).Email
                Next

                GeneralManager.GenerateExcel_byDt(dt_excel, "ItemHandoverReport", strRecipients)
            End If


        Catch ex As Exception
            GeneralManager.Log("[" + GeneralManager.GetUAMSiteName + "] Send_IT_Employee" + ex.ToString())
        End Try
    End Sub

    Public Shared Sub Send_AgeingRpt_ReturnItem(ByVal strProviderCode As String, ByVal strDateFormat As String)

        Dim rObjMessage = New MessageObject()

        Try

            Dim objMessage = New MessageObject()
            Dim dt_excel As DataTable = Nothing


            Dim dsResult = ExportDataDB.AgeingRpt_ReturnItem(GeneralManager.GetConnectionString, strProviderCode, strDateFormat, objMessage)

            dt_excel = dsResult.Tables(0)

            If (dt_excel IsNot Nothing) Then

                Dim strRecipients As String = ""

                Dim lstUser As List(Of User) = UserManager.GetUsersByUserGroup("ITRptViewer", rObjMessage, "", GeneralManager.GetStatusActive)
                For i = 0 To lstUser.Count - 1
                    strRecipients = strRecipients & ";" & lstUser(i).Email
                Next

                GeneralManager.GenerateExcel_byDt(dt_excel, "ItemReturnReport", strRecipients)
            End If


        Catch ex As Exception
            GeneralManager.Log("[" + GeneralManager.GetUAMSiteName + "] Send_IT_Employee" + ex.ToString())
        End Try
    End Sub


    Public Shared Sub SendEmailOutstandingToProvider(ByRef rObjMessage As MessageObject, ByVal rstrNow As String)

        Try
            Dim intOutstandingPeriod As Integer = 7
            intOutstandingPeriod = GeneralManager.SendReminderOutstandingPeriod
            Dim dtOutsandingLastSend As Date = Date.Now
            dtOutsandingLastSend = GeneralManager.SendReminderOutstandingToProviderLastExecuted
            If DateDiff(DateInterval.Day, CDate(Format(dtOutsandingLastSend, "dd-MMM-yyyy")), CDate(rstrNow)) >= intOutstandingPeriod Then
                Dim requestManager As OutstandingRequestManager = New OutstandingRequestManager(OutstandingListType.REQUEST_TOPROVIDER)
                requestManager.AutoSizeColumn = False
                requestManager.SendPendingRequestList()

                GeneralManager.SetConfig("SEND_REMINDER_OUTSTANDING_TOPROVIDER_LAST_EXECUTED", Date.Now.ToString("dd-MMM-yyyy HH:mm:ss"))
            End If
        Catch ex As Exception

            GeneralManager.Log("[" + GeneralManager.GetUAMSiteName + "] SendEmailOutstandingToProvider" + ex.ToString())

        End Try

    End Sub

    Public Shared Sub MonitorEmailLog()

        Dim rObjMessage = New MessageObject()


        Try
            GeneralManager.Log("Checking email log...")

            Dim strDate As String = Now.AddDays(-1).ToString(GeneralManager.GetDateTimeEntryFormatConfig) 'yesterday
            Dim ds As DataSet = EmailManager.GetEmailHistoryList("", "", "", strDate, strDate, True, Nothing, "")

            If ds.Tables(0).Rows.Count > 0 Then
                Dim strMsg As String = "Dear All,<BR><BR>Following emails on " & strDate & " were not sent. Please inform respected staff/employee accordingly.<BR>&nbsp;"
                strMsg &= "<TABLE BORDER=1 CELLPADDING=2 CELLSPACING=0><TR STYLE='background-color:#bbbbbb'><TD>No.</TD><TD>Email Log No</TD><TD>Email Subject</TD><TD>Transaction Type</TD><TD>Ref No</TD></TR>"

                For i As Integer = 0 To ds.Tables(0).Rows().Count - 1
                    Dim dr As DataRow = ds.Tables(0).Rows(i)
                    strMsg &= "<TR>"
                    strMsg &= "<TD>" & (i + 1) & "</TD>"
                    strMsg &= "<TD>" & WebUtility.HtmlEncode(dr("Email_LogSysNo")) & "</TD>"
                    strMsg &= "<TD>" & WebUtility.HtmlEncode(dr("Email_Subject")) & "</TD>"
                    strMsg &= "<TD>" & WebUtility.HtmlEncode(dr("Trans_Type")) & "</TD>"
                    strMsg &= "<TD>" & WebUtility.HtmlEncode(dr("Trans_SysNo")) & "</TD>"
                    strMsg &= "</TR>"
                Next

                strMsg &= "</TABLE>"
                strMsg &= "<BR>Best Regards,<BR>Administrator<BR><BR>This is system generated e-mail.<BR>Please do not reply to this e-mail address."

                GeneralManager.SendEmail(GeneralManager.GetEmailAddress(), GeneralManager.GetTechnicalSupportEmail_Backup(), "", "", "Email Log Error", strMsg, "M", "")
            End If
        Catch ex As Exception
            GeneralManager.Log(ex.ToString())
        End Try



    End Sub

End Class
