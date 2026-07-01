Imports System.Collections.Generic
Imports System.IO
Imports System.IO.Compression
Imports System.Net
Imports System.Net.Http
Imports System.Net.Http.Headers
Imports System.Net.Security
Imports System.Security.Cryptography
Imports System.Threading
Imports System.Threading.Tasks
Imports AjaxControlToolkit.HTMLEditor.ToolbarButton
Imports CrystalDecisions.Web.Services
Imports Newtonsoft.Json
Imports Newtonsoft.Json.Linq
Imports WebApiUtilities
Imports WebApiUtilities.WebApiManager

Partial Class Scheduler
    Inherits System.Web.UI.Page

    Private Const AUTH_KEY As String = "icof@admin"

    Public Sub Page_Load() Handles Me.Load

        Dim Session As HttpSessionState = HttpContext.Current.Session
        Dim Response As HttpResponse = HttpContext.Current.Response
        Dim Request As HttpRequest = HttpContext.Current.Request

        divScheduler4.Visible = IsAuthorized(Request, "showDSS", AUTH_KEY)

        ' CRITICAL: Check for direct download requests BEFORE writing any content
        If Request("chkSystemReport") = "1" Then
            chkValidSystemReport()
            'chkValidSystemReport2()
        End If

        If Request("regenApprovalForm") = "1" Then
            regenApprovalForm()
        End If

        Response.BufferOutput = False
        Response.Write("Starting..")

        InitPage()
        InitSession(Session)

        Dim objMessage As MessageObject = New MessageObject()

        Try

      If Request("syncappuser") = "1" Then
        SyncAppUser()
      ElseIf Request("ImportEmployee") = "1" Then
        Import_Employee_UAM()
      ElseIf Request("reGenE1RequestAttribute") = "1" Then
        EMSDB.reGen_E1RequestAttribute()
      ElseIf Request("taskscheduler") = "1" Then
        RunTaskScheduler(Response, objMessage)
      ElseIf Request("scheduler") = "1" Or txtDate.Text <> "" Then
        SchedulerManager.Scheduler(objMessage, txtDate.Text)
      ElseIf Request("testRpt") = "1" Then
        testRpt()
      ElseIf Request("deactivationNoneUAM") = "1" Then
        HandleDeactivate()
      ElseIf Request("resendEmail") = "1" Then
        ResendEmail()
      ElseIf Request("System_CrossCheck") = "1" Then
        RunSystemCrossCheck()
      ElseIf Request("AgeingRptHandoverItem") = "1" Then
        RunAgeingReport()
      ElseIf Request("importemployeeByFile") = "1" Then
        ImportEmployeeByFile(Response)
      ElseIf Request("monitoremaillog") = "1" Then
        SchedulerManager.MonitorEmailLog()
      ElseIf Request("hrone") = "1" Then
        HandleHROne(Request, Response, objMessage)
      ElseIf Request("reloadconfig") = "1" Then
        ReloadConfig(Response)
      End If

      Response.Write("<BR>Done")

            If btnReminder IsNot Nothing Then btnReminder.Attributes.Add("onclick", " this.disabled = true; " + ClientScript.GetPostBackEventReference(btnReminder, Nothing) + "; ")

        Catch ex As Exception
            Response.Write("<BR>Error: " & ex.Message & "<BR>" & ex.StackTrace)
        End Try
        Session.Abandon()

    End Sub

#Region "Private Function"
    Private Sub InitPage()
        txtEffectiveTime.Text = "09:00"
        cexDate.Format = GeneralManager.GetDateTimeEntryFormatConfig
    End Sub

    Private Sub InitSession(session As HttpSessionState)
        session("gSessionLogin") = UserManager.GetUser("ADMIN", Nothing)

        If session("gSessionLogin") IsNot Nothing Then
            session("gSessionLogin").Login = "Y"
            session("gSessionLogin").Culture_Code = GeneralManager.GetCultureCode
        End If

        GeneralManager.SetCulture()
    End Sub
    Private Sub RunTaskScheduler(response As HttpResponse, objMessage As MessageObject)
        Try
            Task.Run(Sub()
                         SchedulerManager.Scheduler(objMessage,
                         Date.Now.ToString(GeneralManager.GetDateTimeEntryFormatConfig))
                     End Sub)

            response.Write("SUCCESS: Task started")
        Catch ex As Exception
            response.Write("ERROR: " & ex.Message)
        Finally
            response.Flush()
            response.End()
        End Try
    End Sub

    Private Sub HandleDeactivate()
        If GeneralManager.GetUAMSiteName = "UAM SG" Then
            GeneralManager.Log("DeactivateEmployeeSystemAccount_NoneUAM...")
            SystemDeactivateManager.DeactivateEmployeeSystemAccount_NoneUAM()
        End If
    End Sub

    Private Sub RunSystemCrossCheck()
        Task.Run(Sub()
                     Try
                         ADServerManager.GenADUserList(Nothing, False, "")
                         GeneralManager.System_CrossCheck(CancellationToken.None, False, "")
                     Catch
                         ' Log if needed
                     End Try
                 End Sub)
    End Sub

    Private Sub RunAgeingReport()
        Const CODE As String = "ITHD"
        Const DATE_FORMAT As String = "dd/MMM/yy"

        Try
            GeneralManager.Log("Starting Ageing Report...")

            ' Run both reports
            SchedulerManager.Send_AgeingRpt_HandoverItem(CODE, DATE_FORMAT)
            SchedulerManager.Send_AgeingRpt_ReturnItem(CODE, DATE_FORMAT)

            GeneralManager.Log("Ageing Report completed successfully.")

        Catch ex As Exception
            GeneralManager.Log("Ageing Report failed: " & ex.Message)
        End Try
    End Sub

    Private Sub ReloadConfig(response As HttpResponse)
        response.Write("reload sys_configuration")

        GeneralManager.AllItems = SysConfigurationDB.GetSysConfigurations(GeneralManager.GetCurrentCompanyCode(), Nothing)

        For Each entry As DictionaryEntry In HttpContext.Current.Cache
            HttpContext.Current.Cache.Remove(entry.Key.ToString())
        Next

        CacheManager.RemoveAllCache()
    End Sub

    Private Sub ImportEmployeeByFile(response As HttpResponse)
        Dim objImport As New EmployeeImportManager()
        Dim lstAllMsg As New List(Of String)

        objImport.ImportData(lstAllMsg)

        response.Write(String.Join("", lstAllMsg))
    End Sub

    Private Sub HandleHROne(request As HttpRequest, response As HttpResponse, objMessage As MessageObject)

        If Not IsHROneEnabled() Then Return

        If Not IsIndiaSite() Then Return

        Dim model As HROneRetrievalModel = BuildHROneModel(request)

        Try
            Dim result As String = EmployeeManager.HROneEmployeeAPI(model, objMessage)
            response.Write("<BR>" & result)
        Catch ex As Exception
            response.Write("<BR>HROne Error: " & ex.Message)
        End Try

    End Sub

    Private Function IsHROneEnabled() As Boolean
        Return String.Equals(GeneralManager.enable_HROne_API, "Y", StringComparison.OrdinalIgnoreCase)
    End Function

    Private Function IsIndiaSite() As Boolean
        Return String.Equals(GeneralManager.GetUAMSiteName(), "UAM INDIA", StringComparison.OrdinalIgnoreCase)
    End Function

    Private Function BuildHROneModel(request As HttpRequest) As HROneRetrievalModel

        Return New HROneRetrievalModel With {
        .Employee_ID = GetString(request, "EmpId"),
        .dt_ExtractFrom = GetString(request, "fr"),
        .dt_ExtractTo = GetString(request, "to"),
        .reProcess = GetBool(request, "Reprocess"),
        .byLastRun = GetBool(request, "LastRun")
    }

    End Function

    Private Function GetString(request As HttpRequest, key As String) As String
        Return If(request(key), "").Trim()
    End Function

    Private Function GetBool(request As HttpRequest, key As String) As Boolean
        Return request(key) = "1"
    End Function

    Private Function IsAuthorized(request As HttpRequest, key As String, expectedValue As String) As Boolean
        Dim encryptedValue As String = request(key)

        If String.IsNullOrEmpty(encryptedValue) Then Return False

        Dim decryptedValue As String = GetPasswordDecryption(encryptedValue, "SAM@ICOF.")

        Return String.Equals(decryptedValue, expectedValue, StringComparison.OrdinalIgnoreCase)
    End Function
    Private Shared Function GetPasswordDecryption(rStrOut As String, rStrKey As String) As String
        Try
            rStrKey = GetEncryptionKey(rStrKey)

            Using tdes As New TripleDESCryptoServiceProvider(),
              md5 As New MD5CryptoServiceProvider()

                tdes.Key = md5.ComputeHash(Text.Encoding.ASCII.GetBytes(rStrKey))
                tdes.Mode = CipherMode.ECB

                Dim decryptor As ICryptoTransform = tdes.CreateDecryptor()
                Dim inputBytes As Byte() = Convert.FromBase64String(rStrOut)

                Dim result As Byte() = decryptor.TransformFinalBlock(inputBytes, 0, inputBytes.Length)

                Return Text.Encoding.ASCII.GetString(result)
            End Using

        Catch ex As Exception
            ' Same behavior as original: return input if error
            Return rStrOut
        End Try
    End Function

    Private Shared Function GetEncryptionKey(rStrKey As String) As String
        Dim sb As New Text.StringBuilder()

        Dim length As Integer = rStrKey.Length

        For i As Integer = 1 To length
            Dim startIndex As Integer = rStrKey.Length - i + 1
            sb.Append(Microsoft.VisualBasic.Strings.Mid(rStrKey, startIndex, 1))
        Next

        Return sb.ToString()
    End Function
#End Region

    Protected Sub ResendEmail()
        Response.Write("<BR>Re-Send Email")

        Dim objMessage As MessageObject = New MessageObject()


        Dim strSyscode As String = If(Request("S"), "")
        If String.IsNullOrEmpty(strSyscode) Then Exit Sub

        Dim strgetNewAttachment As String = If(Request("Att"), "")
        Dim blNewAttachment As Boolean = False
        If strgetNewAttachment = "Y" Then
            blNewAttachment = True
        End If


        Dim emailManager As New EmailManager
        EmailManager.ReSendEmailbySysNo(strSyscode, blNewAttachment, objMessage)

        Response.Write("<BR>" & strSyscode & ": " + objMessage.MsgCode)


    End Sub

    Protected Sub Import_Employee_UAM()

        Response.Write("<BR>Import_Employee_UAM")

        Dim strEmpID As String = If(Request("S"), "")
        If String.IsNullOrEmpty(strEmpID) Then Exit Sub

        Dim instance As String = If(Request("i"), "")
        If String.IsNullOrEmpty(instance) Then Exit Sub

        EmployeeManager.Import_Employee_UAM(strEmpID, instance, Nothing)

    End Sub

  Protected Sub SyncAppUser()

    'scheduler.aspx?syncappuser=1&S=MS0200

    Response.Write("<BR>Sync App Users")

    Dim strSystemCode As String = If(Request("S"), "")
    If String.IsNullOrEmpty(strSystemCode) Then Exit Sub

    Dim objMessage As MessageObject = New MessageObject()
    'Dim lstSystemAccess As List(Of SystemAccess) = SystemAccessManager.GetServers(rStrDesc, "", "", GeneralManager.GetStatusActive, objMessage, "")
    Dim objSystemAccess As SystemAccess = SystemAccessManager.GetServer(strSystemCode, objMessage)
    Dim lstEmployee As List(Of Employee) = EmployeeManager.GetEmployees("", "", "", "", "", "", "", "", "", "", Nothing, "")
    Dim lstEmpID As List(Of String) = (From x In lstEmployee Select x.Employee_ID).ToList()

    'If strSystemCode <> "*" Then
    '  For i As Integer = lstSystemAccess.Count - 1 To 0 Step -1
    '    If Not lstSystemAccess(i).System_Code.ToUpper().Contains(strSystemCode.ToUpper()) Then lstSystemAccess.RemoveAt(i)
    '  Next
    'End If

    'For Each objSystemAccess In lstSystemAccess

    Dim ls_rtn = GeneralManager.SyncAppUser(objSystemAccess)
    For Each rtn As String In ls_rtn
      Response.Write("<BR>" & rtn)
    Next

    'Next

  End Sub

  Protected Sub testDSSAgent()

        Dim config = JsonConvert.DeserializeObject(Of OAuthApiConfig)(GeneralManager.GetOAuthApiConfig)
        Dim client = New OAuthApiClient(config.OAuthUrl, config.ClientId, config.ClientSecret, config.ClientHostName, config.DssAgentUrl)

        Dim requestObj = New With {
            .query = txtQuery.Text.Trim(),
            .connectionString = GeneralManager.Encrypt(txtConnection.Text.Trim()),
            .parameters = Nothing
        }

        'Dim parameters As New Dictionary(Of String, Object) From {
        '    {"EmpID", "QS456"},
        '    {"EmpEmail", If(String.IsNullOrEmpty(Nothing), Nothing, Nothing)}
        '}

        'Dim n As Integer = OAuthApiClient.ExecuteDssQuery(
        '        client, txtConnection.Text.Trim(),
        '        txtQuery.Text.Trim(),
        '        parameters)

        Dim result = client.PostAsync(requestObj).GetAwaiter().GetResult()
        Dim apiResponse As ApiResponse = JsonConvert.DeserializeObject(Of ApiResponse)(result)
        Dim strResult As String = GeneralManager.DecompressJson(apiResponse.Data)
        txtResult.Text = strResult
        GeneralManager.Log("[" + GeneralManager.GetUAMSiteName + "] " & Environment.NewLine & " Url: " & txtUrl.Text.Trim() & Environment.NewLine & " Body: " & JsonConvert.SerializeObject(requestObj) & Environment.NewLine & "Result: " & strResult)

    End Sub

    Protected Sub testRpt()
        Dim objMessage As New MessageObject()
        Dim rStrRCSSystemCode = "MS0073"

        'RCSManager.GetCompanyList(rStrRCSSystemCode)
        'RCSManager.GetCompanys(rStrRCSSystemCode, "", objMessage, "")

        'RCSManager.GetDepartments(rStrRCSSystemCode, "", objMessage, "")

        Dim objRCSTemp = RCSManager.GetUser(rStrRCSSystemCode, "", 9, objMessage)

        'If Not objRCSTemp Is Nothing Then
        '    If objRCSTemp.User_ID <> 0 And objRCSTemp.Status_User = True Then
        '        '  objRCSTemp.Source_Table_Type = GeneralManager.GetTemporaryTable
        '        RCSDB.DeleteUser(objRCSTemp, True, objMessage)
        '    End If
        'End If

        objRCSTemp.Effective_Date = "15-Mar-2026"
        objRCSTemp.Effective_Time = "08:15"
        RCSDB.UpdateEffectiveDate(objRCSTemp, GeneralManager.GetConnectionString, objMessage)

        Dim intUserID = RCSManager.GetUserIDByADAccount(rStrRCSSystemCode, "nicole.chua", objMessage)

        Dim intLiveUserID = RCSDB.GetUserIDByEmployeeID(rStrRCSSystemCode, "", "ICOF-001", GeneralManager.GetConnectionString, objMessage)

        'API GetUsers
        Dim lsSourceSystemUser = RCSDB.GetUsers(rStrRCSSystemCode, "", "", "", "", "", "", "", "", "", "", Nothing, "")

        'API Update Status
        objRCSTemp.Status_User = 0
        RCSDB.UpdateUserStatus(objRCSTemp, objMessage)

        objRCSTemp.Status_User = 1
        RCSDB.UpdateUserStatus(objRCSTemp, objMessage)

        'scheduler.aspx?testRpt=1&rStrReportID=EMPLOYEEINFO_REPORT&Email=vincentwh.law@icofgroup.com&Param=para1^ICOF-467
        'scheduler.aspx?testRpt=1&rStrReportID=CARPARK_LIST&Email=vincentwh.law@icofgroup.com&Param=para1^|para2^
        'scheduler.aspx?testRpt=1&rStrReportID=EXTERNAL_APPROVALFORM&Email=leonjc.lim@icofgroup.com&Param=para1^R26/000001

        'Dim rStrReportID As String = If(Request("rStrReportID"), "")
        'If String.IsNullOrEmpty(rStrReportID) Then Exit Sub

        'Dim strEmail As String = If(Request("Email"), "")
        'If String.IsNullOrEmpty(strEmail) Then Exit Sub

        'Dim strParam As String = If(Request("Param"), "")
        'If String.IsNullOrEmpty(strParam) Then Exit Sub

        'Dim lstParam As Dictionary(Of String, String) = New Dictionary(Of String, String)()

        'Dim lsItem As String() = strParam.Split("|"c)


        'For Each item In lsItem
        '    Dim lskey As String() = item.Split("^"c)
        '    lstParam.Add(lskey(0), lskey(1))
        'Next

        'Dim rObjMessage As New MessageObject

        'ReportManager.GenerateReport(Nothing, rStrReportID, lstParam, rObjMessage, Nothing, strEmail)

        'Response.Write("<BR>" + rObjMessage.MsgBody)
        'Response.Write("<BR>" + rObjMessage.MsgType)
        'Response.Write("<BR>" + rObjMessage.MsgCode)

    End Sub

  Protected Sub chkValidSystemReport()

    'scheduler.aspx?chkSystemReport=1&s=MS0166&EmpID=Icof-513&email=vincentwh.law@icofgroup.com
    Response.Write("<BR>chk system report")

    Dim strSystemCode As String = If(Request("S"), "")
    If String.IsNullOrEmpty(strSystemCode) Then Exit Sub

    Dim strEmp_ID As String = If(Request("EmpID"), "")
    If String.IsNullOrEmpty(strEmp_ID) Then Exit Sub

    Dim strEmail As String = If(Request("Email"), "")
    If String.IsNullOrEmpty(strEmail) Then Exit Sub

    Response.Write("<BR>Sending Email to " + strEmail)

    Dim objSystemAccess As SystemAccess
    'objSystemAccess = SystemAccessManager.GetServer("MS0118", Nothing)
    objSystemAccess = SystemAccessManager.GetServer(strSystemCode, Nothing)
    Dim strUserID As String
    Dim strApprovalForm As String

    Dim objSystemUserManager As BaseUserManager = BaseUserManager.GetInstance(objSystemAccess)
    'Dim objSystemUser As BaseUser = objSystemUserManager.GetSystemUser(GeneralManager.GetTemporaryTable, "ICOF-288", Nothing)

    Dim sysUserID As String = strEmp_ID 'others application use Employee ID as system user ID, only RCS and HDP use integer user ID
    If objSystemAccess.Navigate_Url.Contains("RCSUser") Then
      sysUserID = RCSManager.GetUserIDByEmployeeID(objSystemAccess.System_Code, strEmp_ID, Nothing)
    ElseIf objSystemAccess.Navigate_Url.Contains("HDPUser") Then
      sysUserID = HDPManager.GetUserIDByEmployeeID(objSystemAccess.System_Code, strEmp_ID, Nothing)
    End If

    'temp table
    Dim objSystemUser As BaseUser = objSystemUserManager.GetSystemUser(GeneralManager.GetTemporaryTable, sysUserID, Nothing)

    'main table
    If objSystemUser Is Nothing OrElse objSystemUser.User_Login_ID = "" Then
      objSystemUser = objSystemUserManager.GetSystemUser("", sysUserID, Nothing)
    End If
    strUserID = objSystemUser.User_Login_ID
    strApprovalForm = objSystemUser.Approval_Form

    Dim objRequest As SystemAccess = Nothing
    objRequest = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, strEmp_ID, "", "", Nothing)

    Response.Write("<BR>" + objRequest.Employee_ID + "|" + objRequest.Request_ID + "|" + objRequest.System_Description)

    Dim rObjMessage As New MessageObject

    If objRequest IsNot Nothing Then ReportManager.SaveSystemApprovalForm_Manual(objSystemAccess, strApprovalForm, objRequest.Request_ID, strEmp_ID, strUserID, rObjMessage, "", strEmail)

    Response.Write("<BR>" + rObjMessage.MsgBody)
    Response.Write("<BR>" + rObjMessage.MsgType)
    Response.Write("<BR>" + rObjMessage.MsgCode)
  End Sub

  Protected Sub chkValidSystemReport2()
        'scheduler.aspx?chkSystemReport=1&s=MS0166&EmpID=Icof-513

        Dim strSystemCode As String = If(Request("S"), "")
        If String.IsNullOrEmpty(strSystemCode) Then
            Response.Write("<BR>Error: System Code is missing")
            Exit Sub
        End If

        Dim strEmp_ID As String = If(Request("EmpID"), "")
        If String.IsNullOrEmpty(strEmp_ID) Then
            Response.Write("<BR>Error: Employee ID is missing")
            Exit Sub
        End If

        Dim strFileName = Date.Now.ToString("ddMMyyyy_HHmmss") & ".pdf"
        Dim rObjMessage As New MessageObject
        Dim fileBytes As Byte() = Nothing

        fileBytes = ReportManager.getSystemApprovalForm_byte(strEmp_ID, strSystemCode, rObjMessage, "")

        ' Check for errors first, before attempting download
        If Not String.IsNullOrEmpty(rObjMessage.MsgCode) Then
            Response.Write("<BR>Error occurred:")
            Response.Write("<BR>Message: " + rObjMessage.MsgBody)
            Response.Write("<BR>Type: " + rObjMessage.MsgType)
            Response.Write("<BR>Code: " + rObjMessage.MsgCode)
            Exit Sub
        End If

        ' If we have valid file data, serve it for download
        If fileBytes IsNot Nothing AndAlso fileBytes.Length > 0 Then

            Response.Clear()
            Response.ClearHeaders()
            Response.ClearContent()

            ' Set content type and filename
            Response.ContentType = "application/pdf"
            Response.AddHeader("Content-Disposition", String.Format("attachment; filename=""{0}""", strFileName))
            Response.AddHeader("Content-Length", fileBytes.Length.ToString())

            ' Write the file data directly
            Response.BinaryWrite(fileBytes)
            Response.Flush()
            Response.End() ' This terminates the response - nothing after this executes
        Else
            Response.Write("<BR>Error: No file data generated or file is empty")
        End If
    End Sub

  Protected Sub regenApprovalForm()

    'scheduler.aspx?regenApprovalForm=1&s=MS0003&EmpID=ICOF112
    Response.Write("<BR>Regen Sys Approval Form")

    Dim strSystemCode As String = If(Request("S"), "")
    If String.IsNullOrEmpty(strSystemCode) Then Exit Sub

    Dim strEmp_ID As String = If(Request("EmpID"), "")
    If String.IsNullOrEmpty(strEmp_ID) Then Exit Sub

    Dim objSystemAccess As SystemAccess
    'objSystemAccess = SystemAccessManager.GetServer("MS0118", Nothing)
    objSystemAccess = SystemAccessManager.GetServer(strSystemCode, Nothing)
    Dim strUserID As String
    Dim strApprovalForm As String

    Dim objSystemUserManager As BaseUserManager = BaseUserManager.GetInstance(objSystemAccess)
    'Dim objSystemUser As BaseUser = objSystemUserManager.GetSystemUser(GeneralManager.GetTemporaryTable, "ICOF-288", Nothing)

    strUserID = strEmp_ID 'others application use Employee ID as system user ID, only RCS and HDP use integer user ID
    If objSystemAccess.Navigate_Url.Contains("RCSUser") Then
      strUserID = RCSManager.GetUserIDByEmployeeID(objSystemAccess.System_Code, strEmp_ID, Nothing)
    ElseIf objSystemAccess.Navigate_Url.Contains("HDPUser") Then
      strUserID = HDPManager.GetUserIDByEmployeeID(objSystemAccess.System_Code, strEmp_ID, Nothing)
    End If
    'temp table
    Dim objSystemUser As BaseUser = objSystemUserManager.GetSystemUser(GeneralManager.GetTemporaryTable, strUserID, Nothing)

    'main table
    If objSystemUser Is Nothing OrElse objSystemUser.User_Login_ID = "" Then
      objSystemUser = objSystemUserManager.GetSystemUser("", strUserID, Nothing)
    End If
    strUserID = objSystemUser.User_Login_ID
    strApprovalForm = objSystemUser.Approval_Form

    Dim objRequest As SystemAccess = Nothing
    objRequest = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, strEmp_ID, "", "", Nothing)

    Response.Write("<BR>" + objRequest.Employee_ID + "|" + objRequest.Request_ID + "|" + objRequest.System_Description)

    Dim rObjMessage As New MessageObject

    If objRequest IsNot Nothing Then ReportManager.SaveSystemApprovalForm_Manual(objSystemAccess, strApprovalForm, objRequest.Request_ID, strEmp_ID, strUserID, rObjMessage, "")

    Response.Write("<BR>" + rObjMessage.MsgBody)
    Response.Write("<BR>" + rObjMessage.MsgType)
    Response.Write("<BR>" + rObjMessage.MsgCode)
  End Sub

  Protected Sub btnStart_Click(sender As Object, e As EventArgs) Handles btnStart.Click
        Dim objMessage As MessageObject = New MessageObject()
        txtTransferDate_OnTextChanged(Nothing, Nothing)
        If txtDate.Text <> "" Then SchedulerManager.Scheduler(objMessage, txtDate.Text & " " & txtEffectiveTime.Text)
    End Sub

    Protected Sub txtTransferDate_OnTextChanged(ByVal sender As Object, ByVal e As EventArgs)
        If IsDate(Trim(txtDate.Text)) Then
            txtDate.Text = Format(Convert.ToDateTime(txtDate.Text), GeneralManager.GetDateTimeEntryFormatConfig)
        Else
            txtDate.Text = ""
        End If
    End Sub

    Protected Sub btnReminder_Click(sender As Object, e As EventArgs)
        Dim objReminder As New ReminderManager()
        objReminder.SendReminderEmail(New MessageObject())

        litMessage.Text &= "<br/><b>.......Done sending reminder ........</b>"
    End Sub

    Private Sub SendReminder()
    End Sub

    Protected Sub btnSendPhysicalLastDate_Click(sender As Object, e As EventArgs)
        EmployeeManager.SendExitReminderEmailOnPhysicalLastDate(0, txtPhysicalLastDate.Text)
        litMessage2.Text &= "<br/><b>.......Done sending reminder email........</b>"
    End Sub

    Protected Sub txtPhysicalLastDate_OnTextChanged(ByVal sender As Object, ByVal e As EventArgs)
        If IsDate(Trim(txtPhysicalLastDate.Text)) Then
            txtPhysicalLastDate.Text = Format(Convert.ToDateTime(txtPhysicalLastDate.Text), GeneralManager.GetDateTimeEntryFormatConfig)
        Else
            txtPhysicalLastDate.Text = ""
        End If
    End Sub
    Protected Sub btnAfter_Click(sender As Object, e As EventArgs)
        EmployeeManager.SendExitReminderEmailAfterPhysicalLastDate(txtAfter.Text)
        litAfter.Text &= "<br/><b>.......Done sending reminder email after physical last date........</b>"
    End Sub

    Protected Sub btnExecute_Click(sender As Object, e As EventArgs)
        testDSSAgent()
        litExecute.Text &= "<br/><b>.......Done execute........</b>"
    End Sub

    Protected Sub UpdateRcsEmployeeDetails()
        Response.Write("<BR>UpdateRcsEmployeeDetails")

        Dim strEmp_ID As String = If(Request("EmpID"), "")
        If String.IsNullOrEmpty(strEmp_ID) Then Exit Sub

        Try
            GeneralManager.UpdateRcsEmployeeDetails(strEmp_ID)
        Catch ex As Exception
            Response.Write("<BR>Error: " & "[" & strEmp_ID & "] " & ex.Message & "<BR>" & ex.StackTrace)
        End Try
    End Sub

    Protected Sub UpdateTravelEmployeeDetails(ByVal empid As String)
        Try
            Dim emp_obj = EmployeeManager.GetEmployee(empid, Nothing)
            Dim objMessage As MessageObject = New MessageObject
            Dim strTravelSystemCode As String = ""

            Dim lstTravelSystemCode As List(Of String) = New List(Of String)
            Dim j As Integer = 0
            lstTravelSystemCode = SystemAccessManager.GetDefaultSystemByType(emp_obj.OrgStruct_Code, "HDPUserBrowse.aspx", objMessage)

            For j = 0 To lstTravelSystemCode.Count - 1
                strTravelSystemCode = lstTravelSystemCode.Item(j)

                If Not HDPManager.CheckEmpGroupColumnExists(strTravelSystemCode, objMessage) Then Continue For

                Dim objTravel As HDP = New HDP

                Dim intTravelUserID As Integer = HDPManager.GetUserIDByEmployeeID(strTravelSystemCode, empid, objMessage)

                If intTravelUserID <> 0 Then
                    'update temp table
                    objTravel = HDPManager.GetUser(strTravelSystemCode, GeneralManager.GetTemporaryTable, intTravelUserID, objMessage)
                    If objTravel.User_ID <> "0" Then
                        objTravel.Source_Table_Type = GeneralManager.GetTemporaryTable
                        objTravel.Employee_Group = emp_obj.Employee_Group
                        HDPManager.InsertUpdateUserOnly(objTravel, GeneralManager.GetConnectionString)
                    End If

                    'update live table
                    objTravel = HDPManager.GetUser(strTravelSystemCode, "", intTravelUserID, objMessage, GeneralManager.GetConnectionString)
                    If objTravel.User_ID <> "0" Then
                        objTravel.Source_Table_Type = ""
                        objTravel.Employee_Group = emp_obj.Employee_Group
                        HDPManager.InsertUpdateUserOnly(objTravel, GeneralManager.GetConnectionString)
                    End If
                End If
            Next
            Response.Write("<BR>Done: " & "[" & empid & "]")
        Catch ex As Exception
            Response.Write("<BR>Error: " & "[" & empid & "] " & ex.Message & "<BR>" & ex.StackTrace)
        End Try
    End Sub

End Class
