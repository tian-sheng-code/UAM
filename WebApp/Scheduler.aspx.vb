Imports System.Collections.Generic

Partial Class Scheduler
  Inherits System.Web.UI.Page

  Public Sub Page_Load() Handles Me.Load
    Response.BufferOutput = False 
    Response.Write("Starting..")

    Dim objTimer As System.Timers.Timer = New System.Timers.Timer()
    objTimer.Interval = 1000
    AddHandler objTimer.Elapsed, AddressOf Timer_Elapsed

    Dim objMessage As MessageObject = New MessageObject()

    Session("gSessionLogin") = UserManager.GetUser("ADMIN", Nothing)
    Session("gSessionLogin").Login = "Y"
    Session("gSessionLogin").Culture_Code = GeneralManager.GetCultureCode
    GeneralManager.SetCulture()
    'If txtDate.Text = "" Then txtDate.Text = DateTime.Now.ToString
    'Response.Write("<BR>Time: " & DateTime.Now.ToString & "<BR>")

    Try
      cexDate.Format = GeneralManager.GetDateTimeEntryFormatConfig


      If Request("syncappuser") = "1" Then
        SyncAppUser()

      ElseIf Request("scheduler") = "1" Or txtDate.Text <> "" Then
        txtTransferDate_OnTextChanged(Nothing, Nothing)
        Scheduler(objMessage, txtDate.Text)

      ElseIf Request("importemployee") = "1" Then
        Dim objImport As EmployeeImportManager = New EmployeeImportManager()
        Dim lstAllMsg As List(Of String) = New List(Of String)()
        Dim strError As String = ""

        objImport.ImportData(lstAllMsg)

        For Each strMsg In lstAllMsg
          strError = strError & strMsg
        Next
        Response.Write(strError)
      End If

      Response.Write("<BR>Done")

    Catch ex As Exception
      Response.Write("<BR>Error: " & ex.Message & "<BR>" & ex.StackTrace)
    End Try

    Session.Abandon()

  End Sub

  Protected Sub Scheduler(ByRef rObjMessage As MessageObject, ByVal rstrNow As String)
    Response.Write("<BR>Sending exit reminder email..") 

    Dim strValue As String = ConfigurationManager.AppSettings("DaysBeforeExit")
    rObjMessage = EmployeeManager.SendExitReminderEmail(Convert.ToInt32(strValue), rstrNow)

    Response.Write("<BR>Executing transfer department..")
    Dim strStart As String = ConfigurationManager.AppSettings("StartTime")
    Dim strEnd As String = ConfigurationManager.AppSettings("EndTime")

    Dim tsStart As TimeSpan = TimeSpan.FromHours(Convert.ToDouble(strStart))
    Dim tsEnd As TimeSpan = TimeSpan.FromHours(Convert.ToDouble(strEnd))
    'If (DateTime.Now.TimeOfDay.CompareTo(tsStart) >= 0 And DateTime.Now.TimeOfDay.CompareTo(tsEnd) < 0) Then  
    'rstrNow = Format(Convert.ToDateTime(rstrNow), GeneralManager.GetDateTimeEntryFormatConfig)

    'fransisca comment below checking for testing purpose
    'If (CDate(rstrNow).TimeOfDay.CompareTo(tsStart) >= 0) And (CDate(rstrNow).TimeOfDay.CompareTo(tsEnd) < 0) Then

    strValue = ConfigurationManager.AppSettings("DaysBeforeTransfer")
    rObjMessage = EmployeeTransferHistoryManager.ExecuteTransferDepartment(Convert.ToInt32(strValue), rstrNow)
    'End If

    '--- Transfer from User_Head_Temp tables
    Response.Write("<BR>Transferring effective user..<BR>")
    Dim strLog As String = ApprovalManager.TransferEffectiveUser(True, rObjMessage, rstrNow)
    Response.Write(strLog.Replace(vbNewLine, "<BR>"))
  End Sub


  Protected Sub Timer_Elapsed()
    Response.Write(".")
  End Sub

  Protected Sub SyncAppUser()
    Response.Write("<BR>Sync App Users")

    Dim objMessage As MessageObject = New MessageObject()
    Dim lstSystemAccess As List(Of SystemAccess) = SystemAccessManager.GetServers("", "", "", GeneralManager.GetStatusActive, objMessage, "")

    Dim strSystemCode As String = Request("S")
    If Not String.IsNullOrEmpty(strSystemCode) Then
      For i As Integer = lstSystemAccess.Count - 1 To 0 Step -1
        If Not lstSystemAccess(i).System_Code.ToUpper().Contains("," & strSystemCode.ToUpper() & ",") Then lstSystemAccess.RemoveAt(i)
      Next
    End If

    For Each objSystemAccess In lstSystemAccess
      If SystemAccessManager.TestDatabaseConnection(objSystemAccess) <> "OK" Then Continue For

      If objSystemAccess.Navigate_Url.Contains("IFUNDUserBrowse.aspx") Then
        Dim lstIFUNDUser As List(Of IFUND) = IFUNDManager.GetUsers(objSystemAccess.System_Code, "", "", "", "", "", objMessage, "")
        For Each Item In lstIFUNDUser
          Dim objIFUNDUser As IFUND = IFUNDManager.GetUser(objSystemAccess.System_Code, "", Item.User_ID, objMessage)
          objMessage = BaseUserManager.InsertUpdateApplicationUser(objIFUNDUser)
          Response.Write("<BR>" & objSystemAccess.System_Description & ": " & objIFUNDUser.User_Login_ID & " " & objMessage.MsgCode)
        Next

      ElseIf objSystemAccess.Navigate_Url.Contains("ACMSUserBrowse.aspx") Then
        Dim lstACMSUser As List(Of ACMS) = ACMSManager.GetUsers(objSystemAccess.System_Code, "", "", "", "", "", "", "", objMessage, "")
        For Each Item In lstACMSUser
          Dim objACMSUser As ACMS = ACMSManager.GetUser(objSystemAccess.System_Code, "", Item.User_ID, objMessage)
          objMessage = BaseUserManager.InsertUpdateApplicationUser(objACMSUser)
          Response.Write("<BR>" & objSystemAccess.System_Description & ": " & objACMSUser.User_Login_ID & " " & objMessage.MsgCode)
        Next

      ElseIf objSystemAccess.Navigate_Url.Contains("CFSUserBrowse.aspx") Then
        Dim lstCFSUser As List(Of CFS) = CFSManager.GetUsers(objSystemAccess.System_Code, "", "", "", "", "", objMessage, "")
        For Each Item In lstCFSUser
          Dim objCFSUser As CFS = CFSManager.GetUser(objSystemAccess.System_Code, "", Item.User_ID, objMessage)
          objCFSUser.Data = "1"
          objMessage = BaseUserManager.InsertUpdateApplicationUser(objCFSUser)
          Response.Write("<BR>" & objSystemAccess.System_Description & ": " & objCFSUser.User_Login_ID & " " & objMessage.MsgCode)
        Next

      ElseIf objSystemAccess.Navigate_Url.Contains("CLSUserBrowse.aspx") Then
        Dim lstCLSUser As List(Of CLS) = CLSManager.GetUsers(objSystemAccess.System_Code, "", "", "", "", "", objMessage, "")
        For Each Item In lstCLSUser
          Dim objCLSUser As CLS = CLSManager.GetUser(objSystemAccess.System_Code, "", Item.User_ID, objMessage)
          objMessage = BaseUserManager.InsertUpdateApplicationUser(objCLSUser)
          Response.Write("<BR>" & objSystemAccess.System_Description & ": " & objCLSUser.User_Login_ID & " " & objMessage.MsgCode)
        Next

      ElseIf objSystemAccess.Navigate_Url.Contains("CMSUserBrowse.aspx") Then
        Dim lstCMSUser As List(Of CMS) = CMSManager.GetUsers(objSystemAccess.System_Code, "", "", "", "", "", "", "", objMessage, "")
        For Each Item In lstCMSUser
          Dim objCMSUser As CMS = CMSManager.GetUser(objSystemAccess.System_Code, "", Item.User_ID, objMessage)
          objMessage = BaseUserManager.InsertUpdateApplicationUser(objCMSUser)
          Response.Write("<BR>" & objSystemAccess.System_Description & ": " & objCMSUser.User_Login_ID & " " & objMessage.MsgCode)
        Next

      ElseIf objSystemAccess.Navigate_Url.Contains("FPSUserBrowse.aspx") Then
        Dim lstFPSUser As List(Of FPS) = FPSManager.GetUsers(objSystemAccess.System_Code, "", "", "", "", "", "", objMessage, "")
        For Each Item In lstFPSUser
          Dim objFPSUser As FPS = FPSManager.GetUser(objSystemAccess.System_Code, "", Item.User_ID, objMessage)
          objMessage = BaseUserManager.InsertUpdateApplicationUser(objFPSUser)
          Response.Write("<BR>" & objSystemAccess.System_Description & ": " & objFPSUser.User_Login_ID & " " & objMessage.MsgCode)
        Next

      ElseIf objSystemAccess.Navigate_Url.Contains("ICPUserBrowse.aspx") Then
        Dim lstICPUser As List(Of ICP) = ICPManager.GetUsers(objSystemAccess.System_Code, "", "", "", "", "", objMessage, "")
        For Each Item In lstICPUser
          Dim objICPUser As ICP = ICPManager.GetUser(objSystemAccess.System_Code, "", Item.User_ID, objMessage)
          objMessage = BaseUserManager.InsertUpdateApplicationUser(objICPUser)
          Response.Write("<BR>" & objSystemAccess.System_Description & ": " & objICPUser.User_Login_ID & " " & objMessage.MsgCode)
        Next

      ElseIf objSystemAccess.Navigate_Url.Contains("RMIUserBrowse.aspx") Then
        Dim lstRMIUser As List(Of RMI) = RMIManager.GetUsers(objSystemAccess.System_Code, "", "", "", "", "", "", objMessage, "")
        For Each Item In lstRMIUser
          Dim objRMIUser As RMI = RMIManager.GetUser(objSystemAccess.System_Code, "", Item.User_ID, objMessage)
          objMessage = BaseUserManager.InsertUpdateApplicationUser(objRMIUser)
          Response.Write("<BR>" & objSystemAccess.System_Description & ": " & objRMIUser.User_Login_ID & " " & objMessage.MsgCode)
        Next

      ElseIf objSystemAccess.Navigate_Url.Contains("RCSUserBrowse.aspx") Then
        Dim lstRCSUser As List(Of RCS) = RCSManager.GetUsers(objSystemAccess.System_Code, "", "", "", "", "", "", "", "", "", "", objMessage, "")
        For Each Item In lstRCSUser
          Dim objRCSUser As RCS = RCSManager.GetUser(objSystemAccess.System_Code, "", Item.User_ID, objMessage)
          objMessage = BaseUserManager.InsertUpdateApplicationUser(objRCSUser)
          Response.Write("<BR>" & objSystemAccess.System_Description & ": " & objRCSUser.User_Login_ID & " " & objMessage.MsgCode)
        Next

      ElseIf objSystemAccess.Navigate_Url.Contains("HDPUserBrowse.aspx") Then
        Dim lstHDPUser As List(Of HDP) = HDPManager.GetUsers(objSystemAccess.System_Code, "", "", "", "", "", "", "", "", objMessage, "")
        For Each Item In lstHDPUser
          Dim objHDPUser As HDP = HDPManager.GetUser(objSystemAccess.System_Code, "", Item.User_ID, objMessage)
          objMessage = BaseUserManager.InsertUpdateApplicationUser(objHDPUser)
          Response.Write("<BR>" & objSystemAccess.System_Description & ": " & objHDPUser.User_Login_ID & " " & objMessage.MsgCode)
        Next

        lstHDPUser = HDPManager.GetTechnicians(objSystemAccess.System_Code, "", "", "", "", "", "", "", "", "", objMessage, "")
        For Each Item In lstHDPUser
          Dim objHDPUser As HDP = HDPManager.GetTechnician(objSystemAccess.System_Code, "", Item.User_ID, objMessage)
          objHDPUser.Data = "1"
          objMessage = BaseUserManager.InsertUpdateApplicationUser(objHDPUser)
          Response.Write("<BR>" & objSystemAccess.System_Description & ": " & objHDPUser.User_Login_ID & " " & objMessage.MsgCode)
        Next

      ElseIf objSystemAccess.Navigate_Url.Contains("ICTSUserBrowse.aspx") Then
        Dim lstICTSUser As List(Of ICTS) = ICTSManager.GetUsers(objSystemAccess.System_Code, "", "", "", "", objMessage, "")
        For Each Item In lstICTSUser
          Dim objICTSUser As ICTS = ICTSManager.GetUser(objSystemAccess.System_Code, "", Item.User_ID, objMessage)
          objICTSUser.Data = "1"
          objMessage = BaseUserManager.InsertUpdateApplicationUser(objICTSUser)
          Response.Write("<BR>" & objSystemAccess.System_Description & ": " & objICTSUser.User_Login_ID & " " & objMessage.MsgCode)
        Next

      ElseIf objSystemAccess.Navigate_Url.Contains("StandardUserBrowse.aspx") Then
        Dim lstStandardUser As List(Of StandardUser) = StandardUserManager.GetUsers(objSystemAccess.System_Code, "", "", "", "", objMessage, "")
        For Each Item In lstStandardUser
          Dim objStandardUser As StandardUser = StandardUserManager.GetUser(objSystemAccess.System_Code, "", Item.User_ID, objMessage)
          objStandardUser.Data = "1"
          objMessage = BaseUserManager.InsertUpdateApplicationUser(objStandardUser)
          Response.Write("<BR>" & objSystemAccess.System_Description & ": " & objStandardUser.User_Login_ID & " " & objMessage.MsgCode)
        Next

      End If
    Next

  End Sub

  Protected Sub btnStart_Click(sender As Object, e As EventArgs) Handles btnStart.Click
    Dim objMessage As MessageObject = New MessageObject()
    txtTransferDate_OnTextChanged(Nothing, Nothing)
    If txtDate.Text <> "" Then Scheduler(objMessage, txtDate.Text)
  End Sub


  Protected Sub txtTransferDate_OnTextChanged(ByVal sender As Object, ByVal e As EventArgs) 
    If IsDate(Trim(txtDate.Text)) Then
      txtDate.Text = Format(Convert.ToDateTime(txtDate.Text), GeneralManager.GetDateTimeEntryFormatConfig)
    Else
      txtDate.Text = ""
    End If
  End Sub
End Class
