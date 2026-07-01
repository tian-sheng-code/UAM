Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Data.SqlClient.SqlTransaction
Imports System.IO
Imports System.Net
Imports System.Text

Public Class ApprovalManager

#Region "Constructors"

  Private Sub New()
  End Sub

#End Region

#Region "Public Methods (Approval)"


  Public Shared Function GetOutstandingApproval(ByVal rStrRequestCategory As String, ByVal rStrRequestID As String,
                                     ByRef rObjMessage As MessageObject) As Approval

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Server browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim objApproval As Approval = New Approval
    Try

      rObjMessage = New MessageObject()

      objApproval = GetOutstandingApproval(rStrRequestCategory, rStrRequestID, GeneralManager.GetConnectionString, rObjMessage)
      Return objApproval

    Catch ex As Exception
      Return objApproval
      Throw
    End Try

  End Function

  Public Shared Function GetOutstandingApproval(ByVal rStrRequestCategory As String, ByVal rStrRequestID As String,
                                   ByVal rStrConnString As String, ByRef rObjMessage As MessageObject) As Approval

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Server browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim objApproval As Approval = New Approval
    Try

      rObjMessage = New MessageObject()

      objApproval = ApprovalDB.GetOutstandingApproval(GeneralManager.GetCurrentCompanyCode, rStrRequestCategory, rStrRequestID, rStrConnString, rObjMessage)
      Return objApproval

    Catch ex As Exception
      Return objApproval
      Throw
    End Try

  End Function


  Public Shared Function GetApprovals(ByVal rStrRequestCategory As String, ByVal rStrSystemDesc As String,
                                      ByVal rStrAppOwner As String, ByVal rStrRequestType As String,
                                      ByVal rStrEmployeeID As String, ByVal rStrEmployeeName As String,
                                      ByVal rStrFromDate As String, ByVal rStrToDate As String,
                                      ByVal rStrRequestStatus As String,
                                      ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of Approval)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Server browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim lstApproval As List(Of Approval) = New List(Of Approval)

    Try

      rObjMessage = New MessageObject()

      lstApproval = ApprovalDB.GetApprovals(GeneralManager.GetCurrentCompanyCode, rStrRequestCategory, rStrSystemDesc, rStrAppOwner, rStrRequestType, rStrEmployeeID, rStrEmployeeName, rStrFromDate, rStrToDate, rStrRequestStatus, rObjMessage, rStrSort)
      Return lstApproval

    Catch ex As Exception
      Return lstApproval
      Throw
    End Try

  End Function

  Public Shared Function GetApplicationOwnerList() As DataSet

    '-------------------------------------------------------------------------------------------------
    '---  1. This section binds Customer Sales Order Item Details - Customer Quotation No Drop Down List                                                                                 
    '-------------------------------------------------------------------------------------------------

    Dim objMessage As MessageObject = Nothing
    Dim dtsThis As DataSet = Nothing

    objMessage = New MessageObject()

    dtsThis = ApprovalDB.GetApplicationOwnerList(GeneralManager.GetCurrentCompanyCode, objMessage)

    Return dtsThis

  End Function

  Public Shared Function GetApprovalsSummary(ByVal rStrSystemDesc As String, ByVal rStrSystemCompanyName As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of Approval)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Server browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim lstApproval As List(Of Approval) = New List(Of Approval)

    Try

      rObjMessage = New MessageObject()
      lstApproval = ApprovalDB.GetApprovalsSummary(GeneralManager.GetCurrentCompanyCode, rStrSystemDesc, rStrSystemCompanyName, rObjMessage, rStrSort)
      Return lstApproval

    Catch ex As Exception
      Return lstApproval
      Throw
    End Try

  End Function

  Public Shared Function GetApproval(ByVal rLngUnikey As Long, rStrUserID As String, ByRef rObjMessage As MessageObject) As Approval

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a Server record.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objApproval As Approval = Nothing

    Try

      rObjMessage = New MessageObject()
      objApproval = ApprovalDB.GetApproval(GeneralManager.GetCurrentCompanyCode, rLngUnikey, rStrUserID, rObjMessage)
      Return objApproval

    Catch ex As Exception
      Return objApproval
      Throw
    End Try

  End Function

  Public Shared Function GetApprovalStatus(ByVal rStrSystemCode As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject) As Approval

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a Server record.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objApproval As Approval = Nothing

    Try

      rObjMessage = New MessageObject()
      objApproval = ApprovalDB.GetApprovalStatus(GeneralManager.GetCurrentCompanyCode, rStrSystemCode, rStrUserID, rObjMessage)
      Return objApproval

    Catch ex As Exception
      Return objApproval
      Throw
    End Try

  End Function

  Public Shared Sub FillApprovalStatus(ByRef rSystemUser As BaseUser, ByVal rStrSourceTableType As String, ByRef rObjMessage As MessageObject, Optional ByVal rStrUserType As String = "")
    Dim objRequest As SystemAccess
    If rStrSourceTableType = GeneralManager.GetTemporaryTable Then


      objRequest = SystemAccessManager.GetLastRequest(rSystemUser.System_Code, rSystemUser.Employee_ID, "", rStrUserType, rObjMessage)
      If objRequest IsNot Nothing Then
        rSystemUser.Request_ID = objRequest.Request_ID
        rSystemUser.Request_Remarks = objRequest.Request_Remarks
        rSystemUser.Requester_By = objRequest.LastUpdated_By
        rSystemUser.Requester_ByName = objRequest.LastUpdated_ByName
        rSystemUser.Request_Type = objRequest.Request_Type
        rSystemUser.Creation_Date = objRequest.Creation_Date
        rSystemUser.Approval_Status = objRequest.Request_Status
        rSystemUser.Approval_Status_Desc = objRequest.Request_Status_Desc
      End If

    End If
  End Sub

  Public Shared Function GetApprovalsCount(ByVal rStrSystemCode As String, ByVal rStrApprovalStatus As String, ByRef rObjMessage As MessageObject) As Integer

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a Server record.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim intResult As Integer = 0

    Try

      rObjMessage = New MessageObject()
      intResult = ApprovalDB.GetApprovalsCount(GeneralManager.GetCurrentCompanyCode, rStrSystemCode, rStrApprovalStatus, rObjMessage)
      Return intResult

    Catch ex As Exception
      Return intResult
      Throw
    End Try

  End Function

  ' Public Shared Function UpdateApprovalNotInUsed(ByVal rLngUnikey As Long, ByVal rStrRemark As String, ByVal rStrApprovalStatus As String) As MessageObject

  '-----------------------------------------------------------------------------------------
  '---  1. This section performs user deletion.                                          ---
  '-----------------------------------------------------------------------------------------

  'Dim objMessage As MessageObject = Nothing
  'Dim objSystemAccess As SystemAccess
  'Dim objApproval As Approval
  'Dim strEmailFrom As String
  'Dim strEmailRecipient As String = ""
  'Dim strEmailCC As String = ""
  'Dim strEmailSubject As String
  'Dim strEmailMessage As String
  'Dim objUser As New User
  'Dim objUser2 As New User
  'Dim strPassword As String = ""
  'Dim strDomainURL As String = ""
  'Dim rStrEffectiveDate As String = ""
  'Dim rStrEffectiveTime As String = ""
  'Dim strEmpID As String = ""
  'Dim strUserID As String = ""
  'Dim strLoginID As String = ""
  'Dim strEmailLimitedAdmin As String = ""
  'Dim strApprovalForm As String = ""
  'Dim objApprovalForm As Approval = New Approval()
  'Try

  '  objMessage = New MessageObject()

  '  Dim i As Integer = 0
  '  Dim lstUser As List(Of User) = UserManager.GetUsersByUserGroup(GeneralManager.GetGroupLimitedAdmin, objMessage, "", GeneralManager.GetStatusActive)
  '  For i = 0 To lstUser.Count - 1
  '    If strEmailLimitedAdmin = "" Then
  '      strEmailLimitedAdmin = lstUser(i).Email
  '    Else
  '      strEmailLimitedAdmin = strEmailLimitedAdmin & ";" & lstUser(i).Email
  '    End If
  '  Next

  '  objApproval = GetApproval(rLngUnikey, GeneralManager.GetCurrentUserID, objMessage)
  '  objSystemAccess = SystemAccessManager.GetServer(objApproval.System_Code, objMessage)

  '  Dim objSystemUserManager As BaseUserManager = BaseUserManager.GetInstance(objSystemAccess)
  '  Dim objSystemUser As BaseUser = objSystemUserManager.GetSystemUser(GeneralManager.GetTemporaryTable, objApproval.User_ID, objMessage)

  '  rStrEffectiveDate = objSystemUser.Effective_Date
  '  rStrEffectiveTime = objSystemUser.Effective_Time
  '  strEmpID = objSystemUser.Employee_ID
  '  strUserID = objSystemUser.User_ID
  '  strLoginID = objSystemUser.User_Login_ID
  '  strApprovalForm = objSystemUser.Approval_Form

  '  Call ApprovalDB.UpdateApproval(GeneralManager.GetCurrentCompanyCode, rLngUnikey, GeneralManager.GetCurrentUserID, rStrRemark, rStrApprovalStatus, rStrEffectiveDate, rStrEffectiveTime, strEmpID, objMessage)

  '  If rStrApprovalStatus = GeneralManager.GetApprovalStatusApproved Then
  '    If objApproval.HODApprover_By = "" Then
  '      If objApproval.Approver1_ID <> "" Then
  '        If objApproval.HODApprover_ID = objApproval.Approver1_ID Or objApproval.HODDelegatee_ID = objApproval.Approver1_ID Or objApproval.HODApprover_ID = objApproval.Delegatee1_ID Then
  '          Call ApprovalDB.UpdateApproval(GeneralManager.GetCurrentCompanyCode, rLngUnikey, GeneralManager.GetCurrentUserID, rStrRemark, rStrApprovalStatus, rStrEffectiveDate, rStrEffectiveTime, strEmpID, objMessage)
  '        End If
  '      End If
  '    ElseIf objApproval.Approver1_By = "" Then
  '      If objApproval.Approver1_ID <> "" Then
  '        If objApproval.Approver1_ID = objApproval.Approver2_ID Then
  '          Call ApprovalDB.UpdateApproval(GeneralManager.GetCurrentCompanyCode, rLngUnikey, GeneralManager.GetCurrentUserID, rStrRemark, rStrApprovalStatus, rStrEffectiveDate, rStrEffectiveTime, strEmpID, objMessage)
  '        End If
  '      End If

  '    End If
  '  End If

  '  Dim objRequest As SystemAccess = SystemAccessManager.GetLastRequest(objApproval.System_Code, strEmpID, objApproval.Request_Type, objMessage)
  '  If rStrApprovalStatus = GeneralManager.GetApprovalStatusPendingHOD Then
  '    SystemAccessManager.UpdateRequestBy(objRequest)
  '  End If
  '  'save approval form on every approval update
  '  If strApprovalForm <> "" Then
  '    ReportManager.SaveSystemApprovalForm(objSystemAccess, strApprovalForm, objRequest.Request_ID, strEmpID, strUserID)
  '  End If

  '  'objApproval = GetApproval(rLngUnikey, objMessage)
  '  Dim objEmployee As Employee = EmployeeManager.GetEmployee(objApproval.Created_By, objMessage)
  '  Dim objHODUser As User = UserManager.GetUser(objEmployee.HOD_ID, objMessage)

  '  Dim blnDelegate As Boolean = False
  '  Dim strDelegatees As String = ""

  '  '--- Prepare Delegatees & HOD
  '  Dim lstObjApproval As List(Of Approval) = GetActiveDelegations(objEmployee.HOD_ID, objMessage)
  '  blnDelegate = IIf(lstObjApproval.Count > 0, True, False)
  '  For i = 0 To lstObjApproval.Count - 1
  '    objUser = UserManager.GetUser(lstObjApproval(i).Delegatee_ID, objMessage)
  '    If strDelegatees = "" Then
  '      strDelegatees = objUser.Email.Trim
  '    Else
  '      strDelegatees = strDelegatees & ";" & objUser.Email.Trim
  '    End If
  '  Next


  '  If rStrApprovalStatus = GeneralManager.GetApprovalStatusPendingHOD Then

  '    Dim strApproverName As String = ""
  '    '--- Send email request for approval to the hod approver
  '    '--- Get the from
  '    strEmailFrom = GeneralManager.GetEmailAddress
  '    '--- Get Delegatees & HOD
  '    If (blnDelegate) Then strEmailCC = strDelegatees
  '    'If strEmailCC = "" Then
  '    '  strEmailCC = objHODUser.Email
  '    'Else
  '    '  strEmailCC = strEmailCC & ";" & objHODUser.Email
  '    'End If

  '    objUser = UserManager.GetUser(objEmployee.HOD_ID, objMessage)
  '    If objUser IsNot Nothing Then
  '      strEmailRecipient = objUser.Email
  '      strApproverName = objUser.User_Name

  '      '--- Get the subject
  '      strEmailSubject = GeneralManager.GetGlobalResourceObject("Message","EmailUserApprovalSubject")
  '      '--- Get the content of the Email template.
  '      strEmailMessage = GeneralManager.GetGlobalResourceObject("Message","EmailUserApprovalMessage")
  '      'strDomainURL = "http://" & HttpContext.Current.Request.ServerVariables("SERVER_NAME") & HttpContext.Current.Request.ServerVariables("URL").Remove(HttpContext.Current.Request.ServerVariables("URL").LastIndexOf("/") + 1) & "login.aspx"
  '      strDomainURL = GeneralManager.GetAbsoluteUrl("~/ApprovalBrowse.aspx")

  '      If objSystemAccess.Navigate_Url.Contains("RCSUserBrowse.aspx") Or objSystemAccess.Navigate_Url.Contains("HDPUserBrowse.aspx") Then
  '        objApproval.User_ID = strLoginID
  '      End If
  '      'Replace the following with actual values

  '      strEmailSubject = strEmailSubject.Replace("<App>", objSystemAccess.System_Description)
  '      strEmailSubject = strEmailSubject.Replace("<UserID>", objApproval.User_ID)
  '      strEmailSubject = strEmailSubject.Replace("<UserName>", objApproval.User_Name)
  '      strEmailMessage = strEmailMessage.Replace("<Approver>", strApproverName)
  '      strEmailMessage = strEmailMessage.Replace("<App>", objSystemAccess.System_Description)
  '      strEmailMessage = strEmailMessage.Replace("<UserID>", objApproval.User_ID)
  '      strEmailMessage = strEmailMessage.Replace("<UserName>", objApproval.User_Name)
  '      strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)
  '      strEmailMessage = strEmailMessage.Replace("<RequesterName>", objEmployee.Employee_Name)
  '      'strEmailCC = strEmailCC & ";" & strEmailLimitedAdmin

  '      'fransisca
  '      objApprovalForm = Nothing
  '      objApprovalForm = GetRequestForm(objRequest.Request_ID, objMessage)
  '      If objApprovalForm IsNot Nothing Then
  '        GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecipient, "", strEmailCC, strEmailSubject, strEmailMessage, objApprovalForm.File_Content, objApprovalForm.File_Name, objApprovalForm.Content_Type)
  '      Else
  '        GeneralManager.SendEmail(strEmailFrom, strEmailRecipient, "", strEmailCC, strEmailSubject, strEmailMessage)
  '      End If
  '    End If

  '    Dim objMessageAction As MessageObject = Nothing
  '    Dim objApprovalAction As Approval = New Approval
  '    objApprovalAction.Request_ID = objRequest.Request_ID
  '    objApprovalAction.Company_Code = GeneralManager.GetCurrentCompanyCode
  '    objApprovalAction.Action_Remarks = rStrRemark
  '    objApprovalAction.Action_By = GeneralManager.GetCurrentUserID
  '    objApprovalAction.Action_Description = Resources.Caption.RequestorSubmit
  '    objApproval.Previous_Status = GeneralManager.GetRequestStatusNew
  '    objApproval.Next_Status = GeneralManager.GetRequestStatusPendingItemProviderReview
  '    objMessageAction = ApprovalManager.InsertRequestAction(objApprovalAction)

  '  ElseIf rStrApprovalStatus = GeneralManager.GetApprovalStatusApproved Then
  '    'If objApproval.HODApprover_By = "" And objApproval.HODApprover_ID <> objApproval.Approver1_ID Then
  '    If objApproval.HODApprover_ID <> objApproval.Approver1_ID And objApproval.Approver1_ID <> "" And objApproval.HODApprover_By = "" And objApproval.Approver1_By = "" And Not (objApproval.HODApprover_ID = objApproval.Approver1_ID Or objApproval.HODDelegatee_ID = objApproval.Approver1_ID Or objApproval.HODApprover_ID = objApproval.Delegatee1_ID) Then

  '      Dim objMessageAction As MessageObject = Nothing
  '      Dim objApprovalAction As Approval = New Approval
  '      objApprovalAction.Request_ID = objRequest.Request_ID
  '      objApprovalAction.Company_Code = GeneralManager.GetCurrentCompanyCode
  '      objApprovalAction.Action_Remarks = rStrRemark
  '      objApprovalAction.Action_By = GeneralManager.GetCurrentUserID
  '      objApprovalAction.Action_Description = Resources.Caption.HODApprove

  '      objMessageAction = ApprovalManager.InsertRequestAction(objApprovalAction)

  '      'Send e-Mail for first Approver
  '      Dim strApproverName As String = ""
  '      '--- Send email request for approval to the first approver
  '      '--- Get the from
  '      strEmailFrom = GeneralManager.GetEmailAddress
  '      '--- CC Delegatees first approver
  '      Dim lstObjDelegateeApprover1 As List(Of Approval) = GetActiveDelegations(objApproval.Approver1_ID, objMessage)
  '      Dim strDelegateesApprover1 As String = ""
  '      For i = 0 To lstObjApproval.Count - 1
  '        objUser = UserManager.GetUser(lstObjApproval(i).Delegatee_ID, objMessage)
  '        If strDelegateesApprover1 = "" Then
  '          strDelegateesApprover1 = objUser.Email.Trim
  '        Else
  '          strDelegateesApprover1 = strDelegateesApprover1 & ";" & objUser.Email.Trim
  '        End If
  '      Next

  '      strEmailCC = strDelegateesApprover1

  '      Dim objRequester As Employee = EmployeeManager.GetEmployee(objApproval.Created_By, objMessage)
  '      objUser = UserManager.GetUser(objApproval.Approver1_ID, objMessage)
  '      If objUser IsNot Nothing Then
  '        strEmailRecipient = objUser.Email
  '        strApproverName = objUser.User_Name
  '        If objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionTwoLevelOr Then
  '          objUser = UserManager.GetUser(objApproval.Approver2_ID, objMessage)
  '          strEmailRecipient = strEmailRecipient & ";" & objUser.Email
  '          strApproverName = strApproverName & " / " & objUser.User_Name
  '          '--- CC Delegatees & HOD
  '          If (blnDelegate) Then strEmailCC = strDelegatees
  '          If strEmailCC = "" Then
  '            strEmailCC = objHODUser.Email
  '          Else
  '            strEmailCC = strEmailCC & ";" & objHODUser.Email
  '          End If

  '        End If

  '        '--- Get the subject
  '        strEmailSubject = GeneralManager.GetGlobalResourceObject("Message","EmailUserApprovalSubject")
  '        '--- Get the content of the Email template.
  '        strEmailMessage = GeneralManager.GetGlobalResourceObject("Message","EmailUserApprovalMessage")
  '        'strDomainURL = "http://" & HttpContext.Current.Request.ServerVariables("SERVER_NAME") & HttpContext.Current.Request.ServerVariables("URL").Remove(HttpContext.Current.Request.ServerVariables("URL").LastIndexOf("/") + 1) & "login.aspx"
  '        strDomainURL = GeneralManager.GetAbsoluteUrl("~/Login.aspx")
  '        If objSystemAccess.Navigate_Url.Contains("RCSUserBrowse.aspx") Or objSystemAccess.Navigate_Url.Contains("HDPUserBrowse.aspx") Then
  '          objApproval.User_ID = strLoginID
  '        End If
  '        'Replace the following with actual values
  '        strEmailSubject = strEmailSubject.Replace("<App>", objSystemAccess.System_Description)
  '        strEmailSubject = strEmailSubject.Replace("<UserID>", objApproval.User_ID)
  '        strEmailSubject = strEmailSubject.Replace("<UserName>", objApproval.User_Name)
  '        strEmailMessage = strEmailMessage.Replace("<Approver>", strApproverName)
  '        strEmailMessage = strEmailMessage.Replace("<App>", objSystemAccess.System_Description)
  '        strEmailMessage = strEmailMessage.Replace("<UserID>", objApproval.User_ID)
  '        strEmailMessage = strEmailMessage.Replace("<UserName>", objApproval.User_Name)
  '        strEmailMessage = strEmailMessage.Replace("<RequesterName>", objRequester.Employee_Name)
  '        strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)
  '        'strEmailCC = strEmailCC & ";" & strEmailLimitedAdmin

  '        'fransisca
  '        objApprovalForm = Nothing
  '        objApprovalForm = GetRequestForm(objRequest.Request_ID, objMessage)
  '        If objApprovalForm IsNot Nothing Then
  '          GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecipient, "", strEmailCC, strEmailSubject, strEmailMessage, objApprovalForm.File_Content, objApprovalForm.File_Name, objApprovalForm.Content_Type)
  '        Else
  '          GeneralManager.SendEmail(strEmailFrom, strEmailRecipient, "", strEmailCC, strEmailSubject, strEmailMessage)
  '        End If



  '      End If
  '    ElseIf objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionTwoLevelAnd And objApproval.Approver1_By = "" Then

  '      Dim objMessageAction As MessageObject = Nothing
  '      Dim objApprovalAction As Approval = New Approval
  '      objApprovalAction.Request_ID = objRequest.Request_ID
  '      objApprovalAction.Company_Code = GeneralManager.GetCurrentCompanyCode
  '      objApprovalAction.Action_Remarks = rStrRemark
  '      objApprovalAction.Action_By = GeneralManager.GetCurrentUserID
  '      objApprovalAction.Action_Description = Resources.Caption.AppOwnerApprove
  '      objMessageAction = ApprovalManager.InsertRequestAction(objApprovalAction)

  '      'Send e-Mail for second approver
  '      strEmailFrom = GeneralManager.GetEmailAddress
  '      '--- CC second approver
  '      Dim lstObjDelegateeApprover2 As List(Of Approval) = GetActiveDelegations(objApproval.Approver2_ID, objMessage)
  '      Dim strDelegateesApprover2 As String = ""
  '      For i = 0 To lstObjApproval.Count - 1
  '        objUser = UserManager.GetUser(lstObjApproval(i).Delegatee_ID, objMessage)
  '        If strDelegateesApprover2 = "" Then
  '          strDelegateesApprover2 = objUser.Email.Trim
  '        Else
  '          strDelegateesApprover2 = strDelegateesApprover2 & ";" & objUser.Email.Trim
  '        End If
  '      Next

  '      strEmailCC = strDelegateesApprover2


  '      Dim objRequester = EmployeeManager.GetEmployee(objApproval.Created_By, objMessage)

  '      objUser = UserManager.GetUser(objApproval.Approver2_ID, objMessage)
  '      strEmailRecipient = objUser.Email
  '      '--- Get the subject
  '      strEmailSubject = GeneralManager.GetGlobalResourceObject("Message","EmailUserApprovalTwoSubject")
  '      '--- Get the content of the Email template.
  '      strEmailMessage = GeneralManager.GetGlobalResourceObject("Message","EmailUserApprovalTwoMessage")
  '      'strDomainURL = "http://" & HttpContext.Current.Request.ServerVariables("SERVER_NAME") & HttpContext.Current.Request.ServerVariables("URL").Remove(HttpContext.Current.Request.ServerVariables("URL").LastIndexOf("/") + 1) & "login.aspx"
  '      strDomainURL = GeneralManager.GetAbsoluteUrl("~/Login.aspx")
  '      If objSystemAccess.Navigate_Url.Contains("RCSUserBrowse.aspx") Or objSystemAccess.Navigate_Url.Contains("HDPUserBrowse.aspx") Then
  '        objApproval.User_ID = strLoginID
  '      End If
  '      'Replace the following with actual values
  '      strEmailSubject = strEmailSubject.Replace("<App>", objApproval.System_Description)
  '      strEmailSubject = strEmailSubject.Replace("<UserID>", objApproval.User_ID)
  '      strEmailSubject = strEmailSubject.Replace("<UserName>", objApproval.User_Name)
  '      strEmailMessage = strEmailMessage.Replace("<Approver>", objUser.User_Name)
  '      strEmailMessage = strEmailMessage.Replace("<App>", objApproval.System_Description)
  '      strEmailMessage = strEmailMessage.Replace("<UserID>", objApproval.User_ID)
  '      strEmailMessage = strEmailMessage.Replace("<UserName>", objApproval.User_Name)
  '      objUser = UserManager.GetUser(GeneralManager.GetCurrentUserID, objMessage)
  '      strEmailMessage = strEmailMessage.Replace("<Approver1ID>", objUser.User_Name)
  '      strEmailMessage = strEmailMessage.Replace("<Approver1Date>", Format(Date.Now, GeneralManager.GetDateTimeReadOnlyFormatConfig))
  '      strEmailMessage = strEmailMessage.Replace("<Approver1Remark>", rStrRemark)
  '      strEmailMessage = strEmailMessage.Replace("<RequesterName>", objRequester.Employee_Name)
  '      strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)
  '      'If objSystemAccess.Navigate_Url.Contains("ICPUserBrowse.aspx") = False Then
  '      'strEmailCC = strEmailCC & ";" & strEmailLimitedAdmin

  '      'fransisca
  '      objApprovalForm = Nothing
  '      objApprovalForm = GetRequestForm(objRequest.Request_ID, objMessage)
  '      If objApprovalForm IsNot Nothing Then
  '        GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecipient, "", strEmailCC, strEmailSubject, strEmailMessage, objApprovalForm.File_Content, objApprovalForm.File_Name, objApprovalForm.Content_Type)
  '      Else
  '        GeneralManager.SendEmail(strEmailFrom, strEmailRecipient, "", strEmailCC, strEmailSubject, strEmailMessage)
  '      End If

  '      'End If




  '    End If

  '    'Send Email to Requester (Approved Request)

  '    Dim strHODApproverName As String = ""
  '    Dim strApprover1Name As String = ""
  '    Dim strApprover2Name As String = ""
  '    Dim strRequester As String = ""

  '    strEmailFrom = GeneralManager.GetEmailAddress
  '    '--- Get the recepient

  '    objUser = UserManager.GetUser(objApproval.Created_By, objMessage)
  '    strEmailRecipient = objUser.Email
  '    strRequester = objUser.User_Name

  '    '--- Get Delegatees & HOD
  '    'If (blnDelegate) Then strEmailCC = strDelegatees
  '    'If strEmailCC = "" Then
  '    '  strEmailCC = objHODUser.Email
  '    'Else
  '    '  strEmailCC = strEmailCC & ";" & objHODUser.Email
  '    'End If

  '    '--- Get the subject
  '    strEmailSubject = GeneralManager.GetGlobalResourceObject("Message","EmailRequesterApprovedSubject")
  '    '--- Get the content of the Email template.
  '    strEmailMessage = GeneralManager.GetGlobalResourceObject("Message","EmailRequesterApprovedMessage")

  '    If objSystemAccess.Navigate_Url.Contains("RCSUserBrowse.aspx") Or objSystemAccess.Navigate_Url.Contains("HDPUserBrowse.aspx") Then
  '      objApproval.User_ID = strLoginID
  '    End If


  '    'Replace the following with actual values
  '    strEmailSubject = strEmailSubject.Replace("<App>", objApproval.System_Description)
  '    strEmailSubject = strEmailSubject.Replace("<UserID>", objApproval.User_ID)
  '    strEmailSubject = strEmailSubject.Replace("<UserName>", objApproval.User_Name)
  '    strEmailMessage = strEmailMessage.Replace("<Requester>", strRequester)
  '    strEmailMessage = strEmailMessage.Replace("<App>", objApproval.System_Description)
  '    strEmailMessage = strEmailMessage.Replace("<UserID>", objApproval.User_ID)
  '    strEmailMessage = strEmailMessage.Replace("<UserName>", objApproval.User_Name)
  '    objUser = UserManager.GetUser(GeneralManager.GetCurrentUserID, objMessage)
  '    'strEmailMessage = strEmailMessage.Replace("<Approver>", objUser.User_Name)
  '    If objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionOneLevel And objApproval.HODApprover_By = "" And (objApproval.HODApprover_ID = objApproval.Approver1_ID Or objApproval.HODDelegatee_ID = objApproval.Approver1_ID Or objApproval.HODApprover_ID = objApproval.Delegatee1_ID) Then

  '      Dim objMessageAction As MessageObject = Nothing
  '      Dim objApprovalAction As Approval = New Approval
  '      objApprovalAction.Request_ID = objRequest.Request_ID
  '      objApprovalAction.Company_Code = GeneralManager.GetCurrentCompanyCode
  '      objApprovalAction.Action_Remarks = rStrRemark
  '      objApprovalAction.Action_By = GeneralManager.GetCurrentUserID
  '      objApprovalAction.Action_Description = Resources.Caption.HODAppOwnerApprove
  '      objMessageAction = ApprovalManager.InsertRequestAction(objApprovalAction)

  '      'HOD Approval + APplicaiton owner approval (same person)

  '      objUser = UserManager.GetUser(objApproval.HODApprover_ID, objMessage)
  '      objUser2 = UserManager.GetUser(objApproval.HODDelegatee_ID, objMessage)
  '      If objApproval.HODDelegatee_ID <> "" And objApproval.HODDelegatee_ID <> objApproval.HODApprover_ID Then
  '        strHODApproverName = objUser.User_Name + " (via " + objUser2.User_Name + ")"
  '      ElseIf objUser IsNot Nothing Then
  '        strHODApproverName = objUser.User_Name
  '      End If

  '      strEmailMessage = strEmailMessage.Replace("<ApproverInfo>", GeneralManager.GetGlobalResourceObject("Message","EmailHODApproverInfo") & GeneralManager.GetGlobalResourceObject("Message","EmailFirstLevelApproverInfo"))
  '      strEmailMessage = strEmailMessage.Replace("<HODApproverID>", strHODApproverName)
  '      strEmailMessage = strEmailMessage.Replace("<HODApproverDate>", Format(Date.Now, GeneralManager.GetDateTimeReadOnlyFormatConfig))
  '      strEmailMessage = strEmailMessage.Replace("<HODApproverRemark>", rStrRemark)

  '      objUser = UserManager.GetUser(objApproval.Approver1_ID, objMessage)
  '      objUser2 = UserManager.GetUser(objApproval.Delegatee1_ID, objMessage)
  '      If objApproval.Delegatee1_ID <> "" And objApproval.Delegatee1_ID <> objApproval.Approver1_ID Then
  '        strApprover1Name = objUser.User_Name + " (via " + objUser2.User_Name + ")"
  '      ElseIf objUser IsNot Nothing Then
  '        strApprover1Name = objUser.User_Name
  '      End If

  '      strEmailMessage = strEmailMessage.Replace("<Approver1ID>", strApprover1Name)
  '      strEmailMessage = strEmailMessage.Replace("<Approver1Date>", Format(Date.Now, GeneralManager.GetDateTimeReadOnlyFormatConfig))
  '      strEmailMessage = strEmailMessage.Replace("<Approver1Remark>", rStrRemark)

  '      'fransisca add notification to IT
  '      SendApprovedRequestEmailtoIT_LimitedAdmin(objApproval, objRequest, objMessage)

  '    ElseIf objApproval.HODApprover_By = "" And objApproval.HODApprover_ID <> objApproval.Approver1_ID Then
  '      Dim objMessageAction As MessageObject = Nothing
  '      Dim objApprovalAction As Approval = New Approval
  '      objApprovalAction.Request_ID = objRequest.Request_ID
  '      objApprovalAction.Company_Code = GeneralManager.GetCurrentCompanyCode
  '      objApprovalAction.Action_Remarks = rStrRemark
  '      objApprovalAction.Action_By = GeneralManager.GetCurrentUserID
  '      objApprovalAction.Action_Description = Resources.Caption.HODApprove
  '      objMessageAction = ApprovalManager.InsertRequestAction(objApprovalAction)

  '      'HOD Approval only  
  '      objUser = UserManager.GetUser(objApproval.HODApprover_ID, objMessage)
  '      objUser2 = UserManager.GetUser(objApproval.HODDelegatee_ID, objMessage)
  '      If objApproval.HODDelegatee_ID <> "" And objApproval.HODDelegatee_ID <> objApproval.HODApprover_ID Then
  '        strHODApproverName = objUser.User_Name + " (via " + objUser2.User_Name + ")"
  '      ElseIf objUser IsNot Nothing Then
  '        strHODApproverName = objUser.User_Name
  '      End If

  '      strEmailMessage = strEmailMessage.Replace("<ApproverInfo>", GeneralManager.GetGlobalResourceObject("Message","EmailHODApproverInfo") & GeneralManager.GetGlobalResourceObject("Message","EmailWaitSecondApprover"))
  '      strEmailMessage = strEmailMessage.Replace("<HODApproverID>", strHODApproverName)
  '      strEmailMessage = strEmailMessage.Replace("<HODApproverDate>", Format(Date.Now, GeneralManager.GetDateTimeReadOnlyFormatConfig))
  '      strEmailMessage = strEmailMessage.Replace("<HODApproverRemark>", rStrRemark)


  '    ElseIf objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionTwoLevelAnd And objApproval.Approver1_By = "" Then

  '      Dim objMessageAction As MessageObject = Nothing
  '      Dim objApprovalAction As Approval = New Approval
  '      objApprovalAction.Request_ID = objRequest.Request_ID
  '      objApprovalAction.Company_Code = GeneralManager.GetCurrentCompanyCode
  '      objApprovalAction.Action_Remarks = rStrRemark
  '      objApprovalAction.Action_By = GeneralManager.GetCurrentUserID
  '      objApprovalAction.Action_Description = Resources.Caption.AppOwnerApprove
  '      objMessageAction = ApprovalManager.InsertRequestAction(objApprovalAction)

  '      '2level approval - and, wait for second level
  '      objUser = UserManager.GetUser(objApproval.HODApprover_ID, objMessage)
  '      objUser2 = UserManager.GetUser(objApproval.HODDelegatee_ID, objMessage)
  '      If objApproval.HODDelegatee_ID <> "" And objApproval.HODDelegatee_ID <> objApproval.HODApprover_ID Then
  '        strHODApproverName = objUser.User_Name + " (via " + objUser2.User_Name + ")"
  '      ElseIf objUser IsNot Nothing Then
  '        strHODApproverName = objUser.User_Name
  '      End If
  '      strEmailMessage = strEmailMessage.Replace("<ApproverInfo>", GeneralManager.GetGlobalResourceObject("Message","EmailHODApproverInfo") & GeneralManager.GetGlobalResourceObject("Message","EmailFirstLevelApproverInfo") & GeneralManager.GetGlobalResourceObject("Message","EmailWaitSecondApprover"))
  '      strEmailMessage = strEmailMessage.Replace("<HODApproverID>", strHODApproverName)
  '      strEmailMessage = strEmailMessage.Replace("<HODApproverDate>", objApproval.HODApprover_Date)
  '      strEmailMessage = strEmailMessage.Replace("<HODApproverRemark>", objApproval.HODApprover_Remark)

  '      objUser = UserManager.GetUser(objApproval.Approver1_ID, objMessage)
  '      objUser2 = UserManager.GetUser(objApproval.Delegatee1_ID, objMessage)
  '      If objApproval.Delegatee1_ID <> "" And objApproval.Delegatee1_ID <> objApproval.Approver1_ID Then
  '        strApprover1Name = objUser.User_Name + " (via " + objUser2.User_Name + ")"
  '      ElseIf objUser IsNot Nothing Then
  '        strApprover1Name = objUser.User_Name
  '      End If
  '      strEmailMessage = strEmailMessage.Replace("<Approver1ID>", strApprover1Name)
  '      strEmailMessage = strEmailMessage.Replace("<Approver1Date>", Format(Date.Now, GeneralManager.GetDateTimeReadOnlyFormatConfig))
  '      strEmailMessage = strEmailMessage.Replace("<Approver1Remark>", rStrRemark)

  '      'fransisca add notification to IT
  '      SendApprovedRequestEmailtoIT_LimitedAdmin(objApproval, objRequest, objMessage)

  '    ElseIf objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionTwoLevelAnd And objApproval.Approver1_By <> "" Then

  '      Dim objMessageAction As MessageObject = Nothing
  '      Dim objApprovalAction As Approval = New Approval
  '      objApprovalAction.Request_ID = objRequest.Request_ID
  '      objApprovalAction.Company_Code = GeneralManager.GetCurrentCompanyCode
  '      objApprovalAction.Action_Remarks = rStrRemark
  '      objApprovalAction.Action_By = GeneralManager.GetCurrentUserID
  '      objApprovalAction.Action_Description = Resources.Caption.AppOwnerApprove
  '      objMessageAction = ApprovalManager.InsertRequestAction(objApprovalAction)

  '      '2level approval - and, finish for both level
  '      objUser = UserManager.GetUser(objApproval.HODApprover_ID, objMessage)
  '      objUser2 = UserManager.GetUser(objApproval.HODDelegatee_ID, objMessage)
  '      If objApproval.HODDelegatee_ID <> "" And objApproval.HODDelegatee_ID <> objApproval.HODApprover_ID Then
  '        strHODApproverName = objUser.User_Name + " (via " + objUser2.User_Name + ")"
  '      ElseIf objUser IsNot Nothing Then
  '        strHODApproverName = objUser.User_Name
  '      End If
  '      strEmailMessage = strEmailMessage.Replace("<ApproverInfo>", GeneralManager.GetGlobalResourceObject("EmailHODApproverInfo") & GeneralManager.GetGlobalResourceObject("Message","EmailFirstLevelApproverInfo") &GeneralManager.GetGlobalResourceObject("Message","EmailSecondLevelApproverInfo"))
  '      strEmailMessage = strEmailMessage.Replace("<HODApproverID>", strHODApproverName)
  '      strEmailMessage = strEmailMessage.Replace("<HODApproverDate>", objApproval.HODApprover_Date)
  '      strEmailMessage = strEmailMessage.Replace("<HODApproverRemark>", objApproval.HODApprover_Remark)

  '      objUser = UserManager.GetUser(objApproval.Approver1_ID, objMessage)
  '      objUser2 = UserManager.GetUser(objApproval.Delegatee1_ID, objMessage)
  '      If objApproval.Delegatee1_ID <> "" And objApproval.Delegatee1_ID <> objApproval.Approver1_ID Then
  '        strApprover1Name = objUser.User_Name + " (via " + objUser2.User_Name + ")"
  '      ElseIf objUser IsNot Nothing Then
  '        strApprover1Name = objUser.User_Name
  '      End If
  '      strEmailMessage = strEmailMessage.Replace("<Approver1ID>", strApprover1Name)
  '      strEmailMessage = strEmailMessage.Replace("<Approver1Date>", objApproval.Approver1_Date)
  '      strEmailMessage = strEmailMessage.Replace("<Approver1Remark>", objApproval.Approver1_Remark)

  '      objUser = UserManager.GetUser(objApproval.Approver2_ID, objMessage)
  '      objUser2 = UserManager.GetUser(objApproval.Delegatee2_ID, objMessage)
  '      If objApproval.Delegatee1_ID <> "" And objApproval.Delegatee1_ID <> objApproval.Approver1_ID Then
  '        strApprover2Name = objUser.User_Name + " (via " + objUser2.User_Name + ")"
  '      ElseIf objUser IsNot Nothing Then
  '        strApprover2Name = objUser.User_Name
  '      End If
  '      strEmailMessage = strEmailMessage.Replace("<Approver2ID>", strApprover2Name)
  '      strEmailMessage = strEmailMessage.Replace("<Approver2Date>", Format(Date.Now, GeneralManager.GetDateTimeReadOnlyFormatConfig))
  '      strEmailMessage = strEmailMessage.Replace("<Approver2Remark>", rStrRemark)

  '      'fransisca add notification to IT
  '      SendApprovedRequestEmailtoIT_LimitedAdmin(objApproval, objRequest, objMessage)

  '    Else
  '      '1 level approval or 2level approval - or
  '      '--- Approved by application owner
  '      If (objApproval.Approver1_ID <> "" And objApproval.HODApprover_By <> "") Then

  '        Dim objMessageAction As MessageObject = Nothing
  '        Dim objApprovalAction As Approval = New Approval
  '        objApprovalAction.Request_ID = objRequest.Request_ID
  '        objApprovalAction.Company_Code = GeneralManager.GetCurrentCompanyCode
  '        objApprovalAction.Action_Remarks = rStrRemark
  '        objApprovalAction.Action_By = GeneralManager.GetCurrentUserID
  '        objApprovalAction.Action_Description = Resources.Caption.AppOwnerApprove
  '        objMessageAction = ApprovalManager.InsertRequestAction(objApprovalAction)

  '        objEmployee = EmployeeManager.GetEmployee(objApproval.Created_By, objMessage)
  '        If objApproval.HODApprover_ByName <> objEmployee.HOD_Name Then
  '          strHODApproverName = objEmployee.HOD_Name + " (via " + objApproval.HODApprover_ByName + ")"
  '        Else
  '          strHODApproverName = objApproval.HODApprover_ByName
  '        End If
  '        strEmailMessage = strEmailMessage.Replace("<ApproverInfo>", GeneralManager.GetGlobalResourceObject("Message","EmailHODApproverInfo") & GeneralManager.GetGlobalResourceObject("Message","EmailFirstLevelApproverInfo"))
  '        strEmailMessage = strEmailMessage.Replace("<HODApproverID>", strHODApproverName)
  '        strEmailMessage = strEmailMessage.Replace("<HODApproverDate>", objApproval.HODApprover_Date)
  '        strEmailMessage = strEmailMessage.Replace("<HODApproverRemark>", objApproval.HODApprover_Remark)

  '        objUser = UserManager.GetUser(objApproval.Approver1_ID, objMessage)
  '        objUser2 = UserManager.GetUser(objApproval.Delegatee1_ID, objMessage)
  '        If objApproval.Delegatee1_ID <> "" And objApproval.Delegatee1_ID <> objApproval.Approver1_ID Then
  '          strApprover1Name = objUser.User_Name + " (via " + objUser2.User_Name + ")"
  '        ElseIf objUser IsNot Nothing Then
  '          strApprover1Name = objUser.User_Name
  '        End If
  '        strEmailMessage = strEmailMessage.Replace("<Approver1ID>", strApprover1Name)
  '        strEmailMessage = strEmailMessage.Replace("<Approver1Date>", Format(Date.Now, GeneralManager.GetDateTimeReadOnlyFormatConfig))
  '        strEmailMessage = strEmailMessage.Replace("<Approver1Remark>", rStrRemark)

  '        'fransisca add notification to IT
  '        SendApprovedRequestEmailtoIT_LimitedAdmin(objApproval, objRequest, objMessage)
  '      Else


  '        Dim objMessageAction As MessageObject = Nothing
  '        Dim objApprovalAction As Approval = New Approval
  '        objApprovalAction.Request_ID = objRequest.Request_ID
  '        objApprovalAction.Company_Code = GeneralManager.GetCurrentCompanyCode
  '        objApprovalAction.Action_Remarks = rStrRemark
  '        objApprovalAction.Action_By = GeneralManager.GetCurrentUserID
  '        objApprovalAction.Action_Description = Resources.Caption.HODApprove
  '        objMessageAction = ApprovalManager.InsertRequestAction(objApprovalAction)

  '        '--- Approved by HOD
  '        objUser = UserManager.GetUser(objApproval.HODApprover_ID, objMessage)
  '        objUser2 = UserManager.GetUser(objApproval.HODDelegatee_ID, objMessage)
  '        If objApproval.HODDelegatee_ID <> "" And objApproval.HODDelegatee_ID <> objApproval.HODApprover_ID Then
  '          strHODApproverName = objUser.User_Name + " (via " + objUser2.User_Name + ")"
  '        ElseIf objUser IsNot Nothing Then
  '          strHODApproverName = objUser.User_Name
  '        End If

  '        strEmailMessage = strEmailMessage.Replace("<ApproverInfo>", GeneralManager.GetGlobalResourceObject("Message","EmailHODApproverInfo") & GeneralManager.GetGlobalResourceObject("Message","EmailWaitSecondApprover"))
  '        strEmailMessage = strEmailMessage.Replace("<HODApproverID>", strHODApproverName)
  '        strEmailMessage = strEmailMessage.Replace("<HODApproverDate>", objApproval.HODApprover_Date)
  '        strEmailMessage = strEmailMessage.Replace("<HODApproverRemark>", objApproval.HODApprover_Remark)


  '      End If
  '    End If
  '    '--- CC List of LAdmin, Delegatees, HOD
  '    If strEmailCC = "" Then
  '      strEmailCC = strEmailLimitedAdmin
  '    Else
  '      strEmailCC = strEmailCC & ";" & strEmailLimitedAdmin
  '    End If

  '    'fransisca
  '    objApprovalForm = Nothing
  '    objApprovalForm = GetRequestForm(objRequest.Request_ID, objMessage)
  '    If objApprovalForm IsNot Nothing Then
  '      GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecipient, "", strEmailCC, strEmailSubject, strEmailMessage, objApprovalForm.File_Content, objApprovalForm.File_Name, objApprovalForm.Content_Type)
  '    Else
  '      GeneralManager.SendEmail(strEmailFrom, strEmailRecipient, "", strEmailCC, strEmailSubject, strEmailMessage)
  '    End If


  '  ElseIf rStrApprovalStatus = GeneralManager.GetApprovalStatusRejected Then
  '    Dim strApprover As String = ""
  '    'Send Email to Requester (Rejected Request)
  '    strEmailFrom = GeneralManager.GetEmailAddress

  '    '--- Get the recepient
  '    objUser = UserManager.GetUser(objApproval.Created_By, objMessage)
  '    strEmailRecipient = objUser.Email

  '    '--- CC Delegatees & HOD
  '    If (blnDelegate) Then strEmailCC = strDelegatees
  '    If strEmailCC = "" Then
  '      strEmailCC = objHODUser.Email
  '    Else
  '      strEmailCC = strEmailCC & ";" & objHODUser.Email
  '    End If

  '    '--- Get the subject
  '    strEmailSubject = GeneralManager.GetGlobalResourceObject("Message","EmailRequesterRejectedSubject")
  '    '--- Get the content of the Email template.
  '    strEmailMessage = GeneralManager.GetGlobalResourceObject("Message","EmailRequesterRejectedMessage")
  '    'strDomainURL = "http://" & HttpContext.Current.Request.ServerVariables("SERVER_NAME") & HttpContext.Current.Request.ServerVariables("URL").Remove(HttpContext.Current.Request.ServerVariables("URL").LastIndexOf("/") + 1) & "login.aspx"
  '    strDomainURL = GeneralManager.GetAbsoluteUrl("~/ApprovalList.aspx")

  '    If objSystemAccess.Navigate_Url.Contains("RCSUserBrowse.aspx") Or objSystemAccess.Navigate_Url.Contains("HDPUserBrowse.aspx") Then
  '      objApproval.User_ID = strLoginID
  '    End If
  '    'Replace the following with actual values
  '    strEmailSubject = strEmailSubject.Replace("<App>", objApproval.System_Description)
  '    strEmailSubject = strEmailSubject.Replace("<UserID>", objApproval.User_ID)
  '    strEmailSubject = strEmailSubject.Replace("<UserName>", objApproval.User_Name)
  '    strEmailMessage = strEmailMessage.Replace("<App>", objApproval.System_Description)
  '    strEmailMessage = strEmailMessage.Replace("<Creator>", objUser.User_Name)
  '    strEmailMessage = strEmailMessage.Replace("<UserID>", objApproval.User_ID)
  '    strEmailMessage = strEmailMessage.Replace("<UserName>", objApproval.User_Name)
  '    strEmailMessage = strEmailMessage.Replace("<Remark>", rStrRemark)
  '    objUser = UserManager.GetUser(GeneralManager.GetCurrentUserID, objMessage)

  '    If (objApproval.Approver1_ID <> "" And objApproval.HODApprover_By <> "") Then
  '      objUser = UserManager.GetUser(objApproval.Approver1_ID, objMessage)
  '      objUser2 = UserManager.GetUser(objApproval.Delegatee1_ID, objMessage)
  '      If objApproval.Delegatee1_ID <> "" And objApproval.Delegatee1_ID <> objApproval.Approver1_ID Then
  '        strApprover = objUser.User_Name + " (via " + objUser2.User_Name + ")"
  '      ElseIf objUser IsNot Nothing Then
  '        strApprover = objUser.User_Name
  '      End If
  '    Else
  '      objUser = UserManager.GetUser(objApproval.HODApprover_ID, objMessage)
  '      objUser2 = UserManager.GetUser(objApproval.HODDelegatee_ID, objMessage)
  '      If objApproval.HODDelegatee_ID <> "" And objApproval.HODDelegatee_ID <> objApproval.HODApprover_ID Then
  '        strApprover = objUser.User_Name + " (via " + objUser2.User_Name + ")"
  '      ElseIf objUser IsNot Nothing Then
  '        strApprover = objUser.User_Name
  '      End If
  '    End If

  '    strEmailMessage = strEmailMessage.Replace("<Approver>", strApprover)
  '    strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)
  '    '--- CC List of LAdmin, Delegatees, HOD
  '    'If strEmailCC = "" Then
  '    '  strEmailCC = strEmailLimitedAdmin
  '    'Else
  '    '  strEmailCC = strEmailCC & ";" & strEmailLimitedAdmin
  '    'End If

  '    'fransisca
  '    objApprovalForm = Nothing
  '    objApprovalForm = GetRequestForm(objRequest.Request_ID, objMessage)
  '    If objApprovalForm IsNot Nothing Then
  '      GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecipient, "", strEmailCC, strEmailSubject, strEmailMessage, objApprovalForm.File_Content, objApprovalForm.File_Name, objApprovalForm.Content_Type)
  '    Else
  '      GeneralManager.SendEmail(strEmailFrom, strEmailRecipient, "", strEmailCC, strEmailSubject, strEmailMessage)
  '    End If
  '    Dim objMessageAction As MessageObject = Nothing
  '    Dim objApprovalAction As Approval = New Approval
  '    objApprovalAction.Request_ID = objRequest.Request_ID
  '    objApprovalAction.Company_Code = GeneralManager.GetCurrentCompanyCode
  '    objApprovalAction.Action_Remarks = rStrRemark
  '    objApprovalAction.Action_By = GeneralManager.GetCurrentUserID
  '    If (objApproval.Approver1_ID <> "" And objApproval.HODApprover_By <> "") Then
  '      objApprovalAction.Action_Description = Resources.Caption.AppOwnerReject
  '    Else
  '      objApprovalAction.Action_Description = Resources.Caption.HODReject
  '    End If

  '    objMessageAction = ApprovalManager.InsertRequestAction(objApprovalAction)


  '  End If
  '  'TransferEffectiveUser(True, objMessage)

  '  'If (HttpContext.Current.Request.ServerVariables("SERVER_NAME") = "localhost") Then
  '  '  Call TransferEffectiveUser(True, objMessage)
  '  'Else
  '  '  Dim obj As New Threading.Thread(AddressOf TransferEffectiveUserWithThread)
  '  '  obj.IsBackground = True
  '  '  obj.Name = "TransferUser"
  '  '  obj.Start()
  '  'End If

  '  Return objMessage
  'Catch ex As Exception
  '  Return objMessage
  '  Throw
  'End Try

  '  End Function

  Public Shared Sub SendApprovedRequestEmailtoIT_LimitedAdmin(ByVal rObjApproval As Approval, ByVal rObjRequest As SystemAccess, ByRef rObjMessage As MessageObject, Optional rStrConnString As String = "", Optional rStrPrefixEmail As String = "")

    Dim strEmailFrom As String
    Dim strEmailRecipient As String = ""
    Dim strEmailCC As String = ""
    Dim strEmailSubject As String
    Dim strEmailMessage As String
    Dim strEmailLimitedAdmin As String = ""
    Dim strPrefixEmail As String = rStrPrefixEmail
    'If strPrefixEmail = "" Then strPrefixEmail = GeneralManager.GetEmailPrefix
    Dim strConnString As String = rStrConnString
    If strConnString = "" Then strConnString = GeneralManager.GetConnectionString

    strEmailFrom = GeneralManager.GetEmailAddress

    '--- Get the recepient  
    'strEmailRecipient = EmployeeManager.GetEmployeeEmailByUserGroup(GeneralManager.GetGroupLimitedAdmin, rObjMessage)

    Dim i As Integer = 0
    Dim lstUser As List(Of User) = UserManager.GetUsersByUserGroup(GeneralManager.GetGroupLimitedAdmin, rObjMessage, "", GeneralManager.GetStatusActive)
    strEmailLimitedAdmin = String.Join(";", (From obj In lstUser Select obj.Email).ToList())
    'For i = 0 To lstUser.Count - 1
    '  If strEmailLimitedAdmin = "" Then
    '    strEmailLimitedAdmin = lstUser(i).Email
    '  Else
    '    strEmailLimitedAdmin = strEmailLimitedAdmin & ";" & lstUser(i).Email
    '  End If
    'Next


    'UAM email notifcation for SAP application  
    Try
      Dim objServer As SystemAccess = SystemAccessManager.GetServer(rObjRequest.System_Code, strConnString, rObjMessage)
      If Not (String.IsNullOrEmpty(objServer.System_GroupCode)) Then
        If (objServer.System_GroupCode = "SAP") Then
          strEmailLimitedAdmin = strEmailLimitedAdmin & ";" & "sapsupport@mmh-global.com"
        End If
      Else
        If (objServer.System_Description.ToUpper.StartsWith("SAP-")) Then
          strEmailLimitedAdmin = strEmailLimitedAdmin & ";" & "sapsupport@mmh-global.com"
        End If
      End If

    Catch ex As Exception

    End Try
    'UAM email notifcation for SAP application 

    strEmailRecipient = strEmailLimitedAdmin

    '--- Get the subject
    strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailITApprovedSubject")
    '--- Get the content of the Email template.
    strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailITApprovedMessage")

    strEmailSubject = strEmailSubject.Replace("<App>", rObjApproval.System_Description)
    strEmailSubject = strEmailSubject.Replace("<UserID>", IIf(rObjApproval.User_ID = "", rObjApproval.Emp_ID, rObjApproval.User_ID))
    strEmailSubject = strEmailSubject.Replace("<UserName>", rObjApproval.User_Name)
    strEmailMessage = strEmailMessage.Replace("<App>", rObjApproval.System_Description)
    strEmailMessage = strEmailMessage.Replace("<UserID>", rObjApproval.User_ID)
    strEmailMessage = strEmailMessage.Replace("<UserName>", rObjApproval.User_Name)

    'GeneralManager.SendEmail(strEmailFrom, strEmailRecipient, "", strEmailCC, strEmailSubject, strEmailMessage)
    'fransisca
    Dim objApprovalForm As Approval = Nothing
    objApprovalForm = GetRequestForm(rObjRequest.Request_ID, strConnString, rObjMessage)
    If objApprovalForm IsNot Nothing Then
      GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecipient, "", strEmailCC, strEmailSubject, strEmailMessage, objApprovalForm.File_Content, objApprovalForm.File_Name, objApprovalForm.Content_Type, GeneralManager.GetTransTypeRequest, rObjRequest.Request_ID, strPrefixEmail)
    Else
      GeneralManager.SendEmail(strEmailFrom, strEmailRecipient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeRequest, rObjRequest.Request_ID, strPrefixEmail)
    End If
  End Sub


  Public Shared Sub TransferEffectiveUserWithThread()
    Dim objMessage As MessageObject = New MessageObject
    Call TransferEffectiveUser(True, objMessage)
  End Sub

  Public Shared Sub Cancel_Approval(ByVal Type As String, ByVal Request_ID As String)

    Dim objMessage As MessageObject = New MessageObject
    If Type = "I" Then
      Dim objRequestItem As RequestItem = RequestItemManager.GetRequestItem(Request_ID, objMessage)
      RequestItemManager.DeleteRequestItem(objRequestItem)

    Else
      Dim objRequest As SystemAccess = SystemAccessManager.GetRequest(Request_ID, objMessage)

      Dim objSystemAccess As SystemAccess = SystemAccessManager.GetServer(objRequest.System_Code, objMessage)
      objSystemAccess.User_ID_Value = objRequest.Employee_ID
      If objSystemAccess.Navigate_Url.Contains("IFUNDUserBrowse.aspx") Then
        Dim objIFUNDTemp As IFUND = New IFUND()
        objIFUNDTemp = IFUNDManager.GetUser(objSystemAccess.System_Code, GeneralManager.GetTemporaryTable, objSystemAccess.User_ID_Value, objMessage)
        If Not objIFUNDTemp Is Nothing Then
          If objIFUNDTemp.User_ID <> "" Then
            objIFUNDTemp.Source_Table_Type = GeneralManager.GetTemporaryTable
            IFUNDManager.DeleteUser(objIFUNDTemp, False)
          End If
        End If

      ElseIf objSystemAccess.Navigate_Url.Contains("ACMSUserBrowse.aspx") Then
        Dim objACMSTemp As ACMS = New ACMS()
        objACMSTemp = ACMSManager.GetUser(objSystemAccess.System_Code, GeneralManager.GetTemporaryTable, objSystemAccess.User_ID_Value, objMessage)
        If Not objACMSTemp Is Nothing Then
          If objACMSTemp.User_ID <> "" Then
            objACMSTemp.Source_Table_Type = GeneralManager.GetTemporaryTable
            ACMSManager.DeleteUser(objACMSTemp, False)
          End If
        End If

      ElseIf objSystemAccess.Navigate_Url.Contains("CFSUserBrowse.aspx") Then
        Dim objCFSTemp As CFS = New CFS()
        objCFSTemp = CFSManager.GetUser(objSystemAccess.System_Code, GeneralManager.GetTemporaryTable, objSystemAccess.User_ID_Value, objMessage)
        If Not objCFSTemp Is Nothing Then
          If objCFSTemp.User_ID <> "" Then
            objCFSTemp.Source_Table_Type = GeneralManager.GetTemporaryTable
            CFSManager.DeleteUser(objCFSTemp, False)
          End If
        End If

      ElseIf objSystemAccess.Navigate_Url.Contains("CLSUserBrowse.aspx") Then
        Dim objCLSTemp As CLS = New CLS()
        objCLSTemp = CLSManager.GetUser(objSystemAccess.System_Code, GeneralManager.GetTemporaryTable, objSystemAccess.User_ID_Value, objMessage)
        If Not objCLSTemp Is Nothing Then
          If objCLSTemp.User_ID <> "" Then
            objCLSTemp.Source_Table_Type = GeneralManager.GetTemporaryTable
            CLSManager.DeleteUser(objCLSTemp, False)
          End If
        End If

      ElseIf objSystemAccess.Navigate_Url.Contains("CMSUserBrowse.aspx") Then
        Dim objCMSTemp As CMS = New CMS()
        objCMSTemp = CMSManager.GetUser(objSystemAccess.System_Code, GeneralManager.GetTemporaryTable, objSystemAccess.User_ID_Value, objMessage)
        If Not objCMSTemp Is Nothing Then
          If objCMSTemp.User_ID <> "" Then
            objCMSTemp.Source_Table_Type = GeneralManager.GetTemporaryTable
            CMSManager.DeleteUser(objCMSTemp, False)
          End If
        End If

      ElseIf objSystemAccess.Navigate_Url.Contains("CorpPassUserBrowse.aspx") Then
        Dim objUserTemp As CorpPass = CorpPassManager.GetUser(objSystemAccess.System_Code, GeneralManager.GetTemporaryTable, objSystemAccess.User_ID_Value, objMessage)
        If Not objUserTemp Is Nothing Then
          If objUserTemp.User_ID <> "" Then
            objUserTemp.Source_Table_Type = GeneralManager.GetTemporaryTable
            CorpPassManager.DeleteUser(objUserTemp, False)
          End If
        End If

      ElseIf objSystemAccess.Navigate_Url.Contains("SharePointUserBrowse.aspx") Then
        Dim objUserTemp As SharePoint = SharePointManager.GetUser(objSystemAccess.System_Code, GeneralManager.GetTemporaryTable, objSystemAccess.User_ID_Value, objMessage)
        If Not objUserTemp Is Nothing Then
          If objUserTemp.User_ID <> "" Then
            objUserTemp.Source_Table_Type = GeneralManager.GetTemporaryTable
            SharePointManager.DeleteUser(objUserTemp, False)
          End If
        End If

      ElseIf objSystemAccess.Navigate_Url.Contains("ExternalUserBrowse.aspx") Then

        Dim objExternalUser As External = New External
        If objSystemAccess.UserID_Format = "2" Then
          objExternalUser = ExternalManager.GetUserByEmployeeID(objSystemAccess.System_Code, GeneralManager.GetTemporaryTable, objSystemAccess.User_ID_Value, objMessage)
          objSystemAccess.User_ID_Value = objExternalUser.User_ID
        End If
        Dim objExternalTemp As External = New External()
        objExternalTemp = ExternalManager.GetUser(objSystemAccess.System_Code, GeneralManager.GetTemporaryTable, objSystemAccess.User_ID_Value, objMessage)
        If Not objExternalTemp Is Nothing Then
          If objExternalTemp.User_ID <> "" Then
            objExternalTemp.Source_Table_Type = GeneralManager.GetTemporaryTable
            ExternalManager.DeleteUser(objExternalTemp, False)
          End If
        End If

      ElseIf objSystemAccess.Navigate_Url.Contains("FPSUserBrowse.aspx") Then
        Dim objFPSTemp As FPS = New FPS()
        objFPSTemp = FPSManager.GetUser(objSystemAccess.System_Code, GeneralManager.GetTemporaryTable, objSystemAccess.User_ID_Value, objMessage)
        If Not objFPSTemp Is Nothing Then
          If objFPSTemp.User_ID <> "" Then
            objFPSTemp.Source_Table_Type = GeneralManager.GetTemporaryTable
            FPSManager.DeleteUser(objFPSTemp, False)
          End If
        End If


      ElseIf objSystemAccess.Navigate_Url.Contains("ICPUserBrowse.aspx") Then
        Dim objICPTemp As ICP = New ICP()
        objICPTemp = ICPManager.GetUser(objSystemAccess.System_Code, GeneralManager.GetTemporaryTable, objSystemAccess.User_ID_Value, objMessage)
        If Not objICPTemp Is Nothing Then
          If objICPTemp.User_ID <> "" Then
            objICPTemp.Source_Table_Type = GeneralManager.GetTemporaryTable
            ICPManager.DeleteUser(objICPTemp, False)
          End If
        End If

      ElseIf objSystemAccess.Navigate_Url.Contains("RMIUserBrowse.aspx") Then
        Dim objRMITemp As RMI = New RMI()
        objRMITemp = RMIManager.GetUser(objSystemAccess.System_Code, GeneralManager.GetTemporaryTable, objSystemAccess.User_ID_Value, objMessage)
        If Not objRMITemp Is Nothing Then
          If objRMITemp.User_ID <> "" Then
            objRMITemp.Source_Table_Type = GeneralManager.GetTemporaryTable
            RMIManager.DeleteUser(objRMITemp, False)
          End If
        End If

      ElseIf objSystemAccess.Navigate_Url.Contains("ICTSUserBrowse.aspx") Then
        Dim objUserTemp As ICTS = New ICTS()
        objUserTemp = ICTSManager.GetUser(objSystemAccess.System_Code, GeneralManager.GetTemporaryTable, objSystemAccess.User_ID_Value, objMessage)
        If Not objUserTemp Is Nothing Then
          If objUserTemp.User_ID <> "" Then
            objUserTemp.Source_Table_Type = GeneralManager.GetTemporaryTable
            ICTSManager.DeleteUser(objUserTemp, False)
          End If
        End If


      ElseIf objSystemAccess.Navigate_Url.Contains("StandardUserBrowse.aspx") Then
        Dim objStandardTemp As StandardUser = New StandardUser()
        objStandardTemp = StandardUserManager.GetUser(objSystemAccess.System_Code, GeneralManager.GetTemporaryTable, objSystemAccess.User_ID_Value, objMessage)
        If Not objStandardTemp Is Nothing Then
          If objStandardTemp.User_ID <> "" Then
            objStandardTemp.Source_Table_Type = GeneralManager.GetTemporaryTable
            StandardUserManager.DeleteUser(objStandardTemp, False)
          End If
        End If

      ElseIf objSystemAccess.Navigate_Url.Contains("RCSUserBrowse.aspx") Then
        Dim objRCSTemp As RCS = New RCS()
        Dim intRCSUserID As Integer = 0
        intRCSUserID = RCSManager.GetUserIDByEmployeeID(objSystemAccess.System_Code, objSystemAccess.User_ID_Value, objMessage)

        objRCSTemp = RCSManager.GetUser(objSystemAccess.System_Code, GeneralManager.GetTemporaryTable, intRCSUserID, objMessage)
        If Not objRCSTemp Is Nothing Then
          If objRCSTemp.User_ID <> 0 Then
            objRCSTemp.Source_Table_Type = GeneralManager.GetTemporaryTable
            RCSManager.DeleteUser(objRCSTemp, False)
          End If
        End If


      ElseIf objSystemAccess.Navigate_Url.Contains("HDPUserBrowse.aspx") Then
        Dim strUserLoginID As String = objSystemAccess.User_ID_Value
        Dim objHDPTemp As HDP = New HDP()
        Dim intUserID As Integer = HDPManager.GetUserIDByLoginID(objSystemAccess.System_Code, objSystemAccess.User_ID_Value, objMessage)
        If objSystemAccess.UserID_Format = "2" Or intUserID = 0 Then
          intUserID = HDPManager.GetUserIDByEmployeeID(objSystemAccess.System_Code, objSystemAccess.User_ID_Value, objMessage)
        End If
        If intUserID <> 0 Then
          objHDPTemp = HDPManager.GetUser(objSystemAccess.System_Code, GeneralManager.GetTemporaryTable, intUserID, objMessage)
          If Not objHDPTemp Is Nothing Then
            If objHDPTemp.User_ID <> 0 Then
              objHDPTemp.Source_Table_Type = GeneralManager.GetTemporaryTable
              HDPManager.DeleteUser(objHDPTemp, False)
            End If
          End If


        End If

        intUserID = HDPManager.GetTechnicianIDByEmployeeID(objSystemAccess.System_Code, strUserLoginID, objMessage)
        If intUserID <> 0 Then
          objHDPTemp = HDPManager.GetTechnician(objSystemAccess.System_Code, GeneralManager.GetTemporaryTable, intUserID, objMessage)
          If Not objHDPTemp Is Nothing Then
            If objHDPTemp.User_ID <> 0 Then
              objHDPTemp.Source_Table_Type = GeneralManager.GetTemporaryTable
              HDPManager.DeleteTechnician(objHDPTemp, False)
            End If
          End If

        End If

      ElseIf objSystemAccess.Navigate_Url.Contains("NCTSUserBrowse.aspx") Then
        Dim objUserTemp As NCTS = NCTSManager.GetUser(objSystemAccess.System_Code, GeneralManager.GetTemporaryTable, objSystemAccess.User_ID_Value, objMessage)
        If Not objUserTemp Is Nothing Then
          If objUserTemp.User_ID <> "" Then
            objUserTemp.Source_Table_Type = GeneralManager.GetTemporaryTable
            NCTSManager.DeleteUser(objUserTemp, False)
          End If
        End If

      ElseIf objSystemAccess.Navigate_Url.Contains("Standard2UserBrowse.aspx") Then
        Dim objUserTemp As Standard2 = Standard2Manager.GetUser(objSystemAccess.System_Code, GeneralManager.GetTemporaryTable, objSystemAccess.User_ID_Value, objMessage)
        If Not objUserTemp Is Nothing Then
          If objUserTemp.User_ID <> "" Then
            objUserTemp.Source_Table_Type = GeneralManager.GetTemporaryTable
            Standard2Manager.DeleteUser(objUserTemp, False)
          End If
        End If

      ElseIf objSystemAccess.Navigate_Url.Contains("Standard3UserBrowse.aspx") Then
        Dim objUserTemp As Standard3 = Standard3Manager.GetUserByLoginID(objSystemAccess.System_Code, GeneralManager.GetTemporaryTable, objSystemAccess.User_ID_Value, objMessage)
        If Not objUserTemp Is Nothing Then
          If objUserTemp.User_ID <> "" Then
            objUserTemp.Source_Table_Type = GeneralManager.GetTemporaryTable
            Standard3Manager.DeleteUser(objUserTemp, False)
          End If
        End If

      ElseIf objSystemAccess.Navigate_Url.Contains("UMUserBrowse.aspx") Then
        Dim objUserTemp As UM = UMManager.GetUser(objSystemAccess.System_Code, GeneralManager.GetTemporaryTable, objSystemAccess.User_ID_Value, objMessage)
        If Not objUserTemp Is Nothing Then
          If objUserTemp.User_ID <> "" Then
            objUserTemp.Source_Table_Type = GeneralManager.GetTemporaryTable
            UMManager.DeleteUser(objUserTemp, False)
          End If
        End If

      ElseIf objSystemAccess.Navigate_Url.Contains("E1sysUserBrowse.aspx") Then
        Dim objEMSTemp As EMS = New EMS()
        objEMSTemp = EMSManager.GetUser(GeneralManager.GetCurrentCompanyCode, objSystemAccess.System_Code, GeneralManager.GetTemporaryTable, objSystemAccess.User_ID_Value, objMessage)
        If objEMSTemp.Status <> "" Then
          objEMSTemp.Source_Table_Type = GeneralManager.GetTemporaryTable
          EMSManager.DeleteUser(objEMSTemp, objSystemAccess, False, GeneralManager.GetTemporaryTable, "", "")
        End If

      ElseIf objSystemAccess.Navigate_Url.Contains("eIRUserBrowse.aspx") Then
        Dim objEMSTemp As eIR = New eIR()
        objEMSTemp = eIRManager.GetUser(objSystemAccess.System_Code, objSystemAccess.User_ID_Value, GeneralManager.GetTemporaryTable, objMessage)
        If objEMSTemp.Status <> "" Then
          objEMSTemp.Source_Table_Type = GeneralManager.GetTemporaryTable
          eIRManager.DeleteUser(objEMSTemp, objSystemAccess, False, GeneralManager.GetTemporaryTable, "", "")
        End If

      End If

    End If

  End Sub

  Public Shared Function DeleteApproval(ByVal rStrSystemCode As String, ByVal rStrUserID As String, Optional ByVal rStrUserType As String = "") As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs user deletion.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objMessage As MessageObject = Nothing
    Dim strUserID As String = ""
    Try

      objMessage = New MessageObject()
      'Call ApprovalDB.DeleteApproval(GeneralManager.GetCurrentCompanyCode, rStrSystemCode, rStrUserID, objMessage)
      If rStrUserType = "T" And rStrUserID.StartsWith("T") Then strUserID = rStrUserID.Substring(1) Else strUserID = rStrUserID

      Dim objRequest As SystemAccess = SystemAccessManager.GetLastRequest(rStrSystemCode, strUserID, "", rStrUserType, objMessage)
      objRequest.Previous_Status = objRequest.Request_Status
      objRequest.Request_Status = GeneralManager.GetRequestStatusCompleted

      SystemAccessManager.UpdateRequestStatus(objRequest, "")
      'Dim objMessageAction As MessageObject = Nothing
      'Dim objApproval As Approval = New Approval
      'objApproval.Request_ID = objRequest.Request_ID
      'objApproval.Company_Code = GeneralManager.GetCurrentCompanyCode
      'objApproval.Action_By = GeneralManager.GetCurrentUserID

      'objApproval.Action_Description = Resources.Caption.RequestorCancel

      'objMessageAction = ApprovalManager.InsertRequestAction(objApproval)


      Return objMessage
    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function


  Public Shared Function UpdateApprovalStatus(ByVal rStrRequestSysNo As String, ByVal rStrStatus As String, ByVal rStrComment As String) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs user deletion.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      Call ApprovalDB.UpdateApprovalStatus(GeneralManager.GetCurrentCompanyCode, rStrRequestSysNo, rStrStatus, objMessage)

      ReportManager.SaveItemApprovalForm(rStrRequestSysNo)

      Return objMessage
    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function GetUserList(ByVal rStrUserGroupID As String) As DataSet

    '-------------------------------------------------------------------------------------------------
    '---  1. This section binds Customer Sales Order Item Details - Customer Quotation No Drop Down List                                                                                 
    '-------------------------------------------------------------------------------------------------

    Dim objMessage As MessageObject = Nothing
    Dim dtsThis As DataSet = Nothing

    objMessage = New MessageObject()

    dtsThis = ApprovalDB.GetUserList(GeneralManager.GetCurrentCompanyCode, rStrUserGroupID, objMessage)

    Return dtsThis

  End Function

  'Public Shared Function InsertApprovalNotInUsed(ByVal rObjApproval As Approval) As MessageObject

  '-----------------------------------------------------------------------------------------
  '---  1. This section performs user deletion.                                          ---
  '-----------------------------------------------------------------------------------------

  'Dim objMessage As MessageObject = Nothing
  'Dim objSystemAccess As SystemAccess
  'Dim objUser As User
  'Dim strEmailFrom As String
  'Dim strEmailRecepient As String
  'Dim strEmailSubject As String
  'Dim strEmailMessage As String
  'Dim strEmailCC As String = ""
  'Dim strApproverName As String = ""
  'Dim strDomainURL As String = ""
  'Dim strEmpID As String = ""
  'Dim strUserID As String = ""
  'Dim strRequestRefNo As String = ""
  'Dim strApprovalForm As String = ""

  'Try
  '  rObjApproval.Created_By = GeneralManager.GetCurrentUserID
  '  rObjApproval.LastModified_By = GeneralManager.GetCurrentUserID
  '  objMessage = New MessageObject()
  '  Call ApprovalDB.InsertApproval(rObjApproval, objMessage)

  '  objSystemAccess = SystemAccessManager.GetServer(rObjApproval.System_Code, objMessage)
  '  If objSystemAccess Is Nothing Then
  '    strEmpID = rObjApproval.User_ID
  '  Else

  '    Dim objSystemUserManager As BaseUserManager = BaseUserManager.GetInstance(objSystemAccess)
  '    Dim objSystemUser As BaseUser = objSystemUserManager.GetSystemUser(GeneralManager.GetTemporaryTable, rObjApproval.User_ID, objMessage)

  '    strEmpID = objSystemUser.Employee_ID
  '    strUserID = objSystemUser.User_ID
  '    strApprovalForm = objSystemUser.Approval_Form
  '  End If
  '  Dim objRequest As SystemAccess = Nothing
  '  'save approval form
  '  If strApprovalForm <> "" Then
  '    objRequest = SystemAccessManager.GetLastRequest(rObjApproval.System_Code, strEmpID, rObjApproval.Request_Type, objMessage)
  '    If objRequest IsNot Nothing Then ReportManager.SaveSystemApprovalForm(objSystemAccess, strApprovalForm, objRequest.Request_ID, strEmpID, strUserID)
  '  End If

  '  Dim objEmployee As Employee = EmployeeManager.GetEmployee(GeneralManager.GetCurrentUserID, objMessage)


  '  If rObjApproval.Status = GeneralManager.GetApprovalStatusPending Or rObjApproval.Status = GeneralManager.GetApprovalStatusPendingHOD Then
  '    'Send email User Password
  '    strEmailFrom = GeneralManager.GetEmailAddress
  '    '--- Get the recepient
  '    Dim lstObjApproval As List(Of Approval) = GetActiveDelegations(objEmployee.HOD_ID, objMessage)
  '    Dim i As Integer
  '    For i = 0 To lstObjApproval.Count - 1
  '      objUser = UserManager.GetUser(lstObjApproval(i).Delegatee_ID, objMessage)
  '      If strEmailCC = "" Then
  '        strEmailCC = objUser.Email.Trim
  '      Else
  '        strEmailCC = strEmailCC & ";" & objUser.Email.Trim
  '      End If
  '    Next

  '    'objUser = UserManager.GetUser(objSystemAccess.Approver1_By, objMessage)
  '    objUser = UserManager.GetUser(objEmployee.HOD_ID, objMessage)
  '    If objUser IsNot Nothing Then
  '      strEmailRecepient = objUser.Email
  '      strApproverName = objUser.User_Name
  '      'If objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionTwoLevelOr Then
  '      '  objUser = UserManager.GetUser(objSystemAccess.Approver2_By, objMessage)
  '      '  strEmailRecepient = strEmailRecepient & ";" & objUser.Email
  '      '  strApproverName = strApproverName & " / " & objUser.User_Name
  '      '  objDelegation = GetDelegation(objSystemAccess.Approver2_By, objMessage)
  '      '  If objDelegation.Delegatee_ID <> "" Then
  '      '    objUser = UserManager.GetUser(objDelegation.Delegatee_ID, objMessage)
  '      '    strEmailCC = strEmailCC & ";" & objUser.Email
  '      '  End If
  '      'End If
  '      If objSystemAccess IsNot Nothing Then


  '        If objSystemAccess.Navigate_Url.Contains("RCSUserBrowse.aspx") Then
  '          Dim objRCSTemp As RCS = New RCS()
  '          objRCSTemp = RCSManager.GetUser(objSystemAccess.System_Code, GeneralManager.GetTemporaryTable, rObjApproval.User_ID, objMessage)
  '          If Not objRCSTemp Is Nothing Then
  '            rObjApproval.User_ID = objRCSTemp.User_Login_ID
  '          End If
  '        ElseIf objSystemAccess.Navigate_Url.Contains("HDPUserBrowse.aspx") Then

  '          Dim objHDPTemp As HDP
  '          If rObjApproval.User_ID.StartsWith("T") = True Then
  '            objHDPTemp = HDPManager.GetTechnician(objSystemAccess.System_Code, GeneralManager.GetTemporaryTable, rObjApproval.User_ID.Replace("T", ""), objMessage)
  '          Else
  '            objHDPTemp = HDPManager.GetUser(objSystemAccess.System_Code, GeneralManager.GetTemporaryTable, rObjApproval.User_ID, objMessage)
  '          End If

  '          If rObjApproval.User_ID.StartsWith("T") = False Then
  '            If objSystemAccess.UserID_Format = "2" Then
  '              rObjApproval.User_ID = objHDPTemp.Employee_ID
  '            End If
  '          Else
  '            rObjApproval.User_ID = objHDPTemp.User_Login_ID
  '          End If
  '          If objHDPTemp.User_Login_ID = "" Then rObjApproval.User_ID = objHDPTemp.Employee_ID

  '          'If Not objHDPTemp Is Nothing Then
  '          '  rObjApproval.User_ID = objHDPTemp.User_Login_ID
  '          'End If
  '        End If
  '      Else
  '        Dim lstApprovalItem As List(Of Approval)
  '        lstApprovalItem = ApprovalManager.GetApprovalItems(rObjApproval.Request_ID, rObjApproval.User_ID, objMessage, "")
  '        'If lstApprovalItem.Count > 1 Then Return objMessage
  '      End If

  '      If objSystemAccess IsNot Nothing Then
  '        '--- Get the subject
  '        strEmailSubject = GeneralManager.GetGlobalResourceObject("Message","EmailUserApprovalSubject")
  '        '--- Get the content of the Email template.
  '        strEmailMessage = GeneralManager.GetGlobalResourceObject("Message","EmailUserApprovalMessage")
  '      Else
  '        '--- Get the subject
  '        strEmailSubject = GeneralManager.GetGlobalResourceObject("Message","EmailItemApprovalSubject")
  '        '--- Get the content of the Email template.
  '        strEmailMessage = GeneralManager.GetGlobalResourceObject("Message","EmailItemApprovalMessage")
  '      End If


  '      'strDomainURL = "http://" & HttpContext.Current.Request.ServerVariables("SERVER_NAME") & HttpContext.Current.Request.ServerVariables("URL").Replace("ApprovalBrowse.aspx", "login.aspx")
  '      'strDomainURL = "http://" & HttpContext.Current.Request.ServerVariables("SERVER_NAME") & HttpContext.Current.Request.ServerVariables("URL").Remove(HttpContext.Current.Request.ServerVariables("URL").LastIndexOf("/") + 1) & "login.aspx"
  '      strDomainURL = GeneralManager.GetAbsoluteUrl("~/ApprovalBrowse.aspx")

  '      'Replace the following with actual values
  '      strEmailSubject = strEmailSubject.Replace("<UserID>", rObjApproval.User_ID)

  '      strEmailSubject = strEmailSubject.Replace("<UserName>", rObjApproval.User_Name)
  '      strEmailMessage = strEmailMessage.Replace("<Approver>", strApproverName)
  '      If objSystemAccess IsNot Nothing Then
  '        strEmailMessage = strEmailMessage.Replace("<App>", objSystemAccess.System_Description)
  '        strEmailSubject = strEmailSubject.Replace("<App>", objSystemAccess.System_Description)
  '      Else
  '        strEmailMessage = strEmailMessage.Replace("<App>", "On-Boarding Form")
  '        strEmailSubject = strEmailSubject.Replace("<App>", "On-Boarding Form")
  '      End If

  '      If objRequest IsNot Nothing Then strRequestRefNo = objRequest.Request_ID


  '      strEmailMessage = strEmailMessage.Replace("<UserID>", rObjApproval.User_ID)
  '      strEmailMessage = strEmailMessage.Replace("<RequestRefNo>", strRequestRefNo)
  '      strEmailMessage = strEmailMessage.Replace("<RequesterName>", objEmployee.Employee_Name)
  '      strEmailMessage = strEmailMessage.Replace("<UserName>", rObjApproval.User_Name)
  '      strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)


  '      'fransisca
  '      Dim objApproval As Approval = GetRequestForm(strRequestRefNo, objMessage)

  '      If objApproval IsNot Nothing Then
  '        GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage, objApproval.File_Content, objApproval.File_Name, objApproval.Content_Type)
  '      Else
  '        GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage)
  '      End If

  '    End If

  '  End If

  '  'save to request action
  '  Dim objMessageAction As MessageObject = Nothing
  '  Dim objApprovalAction As Approval = New Approval
  '  objApprovalAction.Request_ID = objRequest.Request_ID
  '  objApprovalAction.Company_Code = GeneralManager.GetCurrentCompanyCode
  '  objApprovalAction.Action_Remarks = rObjApproval.Action_Remarks
  '  objApprovalAction.Action_By = GeneralManager.GetCurrentUserID
  '  If rObjApproval.Status = GeneralManager.GetApprovalStatusPendingHOD Then
  '    objApprovalAction.Action_Description = Resources.Caption.RequestorSubmit
  '  ElseIf rObjApproval.Status = GeneralManager.GetApprovalStatusApprovedWithEffectiveDate Then
  '    objApprovalAction.Action_Description = Resources.Caption.AppOwnerApprove
  '  Else
  '    objApprovalAction.Action_Description = Resources.Caption.RequestorSave
  '  End If
  '  objMessageAction = ApprovalManager.InsertRequestAction(objApprovalAction)

  '  Return objMessage
  'Catch ex As Exception
  '  Return objMessage
  '  Throw
  'End Try

  'End Function

  Public Shared Function InsertApprovalItem(ByVal rObjApproval As Approval) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs insert approval for all items.                          ---
    '-----------------------------------------------------------------------------------------

    Dim objMessage As MessageObject = Nothing
    Try
      rObjApproval.Created_By = GeneralManager.GetCurrentUserID
      rObjApproval.LastModified_By = GeneralManager.GetCurrentUserID
      objMessage = New MessageObject()

      'Call ApprovalDB.InsertApproval(rObjApproval, objMessage)



      ReportManager.SaveItemApprovalForm(rObjApproval.Request_ID)

      Return objMessage
    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function InsertHistoryApproval(ByVal rLngUnikey As Long, ByVal rStrEffectiveDate As String, ByVal rStrEffectiveTime As String, ByVal rStrRequestID As String) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs user deletion.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objMessage As MessageObject = Nothing

    Try
      objMessage = New MessageObject()
      Call ApprovalDB.InsertHistoryApproval(GeneralManager.GetCurrentCompanyCode, rLngUnikey, rStrEffectiveDate, rStrEffectiveTime, rStrRequestID, objMessage)

      Return objMessage
    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function GetItemProviderApplicationList() As DataSet

    '-------------------------------------------------------------------------------------------------
    '---  1. This section binds Customer Sales Order Item Details - Customer Quotation No Drop Down List                                                                                 
    '-------------------------------------------------------------------------------------------------

    Dim objMessage As MessageObject = Nothing
    Dim dtsThis As DataSet = Nothing

    objMessage = New MessageObject()

    dtsThis = ApprovalDB.GetItemProviderApplicationList(GeneralManager.GetCurrentCompanyCode, objMessage)

    Return dtsThis

  End Function

  Public Shared Function GetOutstandingRequests(ByVal rStrRequestStatusType As String,
                                                ByVal rStrRequestCategory As String, ByVal rStrRequestRefNo As String,
                                                ByVal rStrItemProvider As String, ByVal rStrRequestType As String,
                                                ByVal rStrEmployeeName As String, ByVal rStrEmployeeID As String,
                                                ByVal rStrFromDate As String, ByVal rStrToDate As String,
                                                ByVal rStrRequestStatus As String,
                                                ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of Approval)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Server browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim lstApproval As List(Of Approval) = New List(Of Approval)

    Try

      rObjMessage = New MessageObject()
      lstApproval = ApprovalDB.GetOutstandingRequests(GeneralManager.GetCurrentCompanyCode, rStrRequestStatusType, rStrRequestCategory, rStrRequestRefNo, rStrItemProvider, rStrRequestType, rStrEmployeeName, rStrEmployeeID, rStrFromDate, rStrToDate, rStrRequestStatus, rObjMessage, rStrSort)
      Return lstApproval

    Catch ex As Exception
      Return lstApproval
      Throw
    End Try

  End Function

  Public Shared Function GetPendingTopMgtApproval(ByVal rStrItemCode As String, ByRef rObjMessage As MessageObject) As List(Of Approval)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Server browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim lstApproval As List(Of Approval) = New List(Of Approval)

    Try

      rObjMessage = New MessageObject()
      lstApproval = ApprovalDB.GetPendingTopMgtApproval(GeneralManager.GetCurrentCompanyCode, rStrItemCode, rObjMessage)
      Return lstApproval

    Catch ex As Exception
      Return lstApproval
      Throw
    End Try

  End Function

#End Region

#Region "Public Methods (Approval Item)"

  Public Shared Function GetApprovalItem(ByVal rStrRequestSysNo As String, ByVal rStrItemCode As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject) As Approval

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a Server record.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objApproval As Approval = Nothing

    Try

      rObjMessage = New MessageObject()
      objApproval = ApprovalDB.GetApprovalItem(GeneralManager.GetCurrentCompanyCode, rStrRequestSysNo, rStrItemCode, rStrUserID, rObjMessage)
      Return objApproval

    Catch ex As Exception
      Return objApproval
      Throw
    End Try

  End Function

  Public Shared Function GetApprovalItems(ByVal rStrRequestSysNo As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of Approval)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Server browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim lstApproval As List(Of Approval) = New List(Of Approval)

    Try

      rObjMessage = New MessageObject()
      lstApproval = ApprovalDB.GetApprovalItems(GeneralManager.GetCurrentCompanyCode, rStrRequestSysNo, rStrUserID, rObjMessage)
      Return lstApproval

    Catch ex As Exception
      Return lstApproval
      Throw
    End Try

  End Function

  Public Shared Function GetApprovalItemStatus(ByVal rStrRequestSysNo As String, ByVal rStrSystemCode As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject) As Approval

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a Server record.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objApproval As Approval = Nothing

    Try

      rObjMessage = New MessageObject()
      objApproval = ApprovalDB.GetApprovalItemStatus(GeneralManager.GetCurrentCompanyCode, rStrRequestSysNo, rStrSystemCode, rStrUserID, rObjMessage)
      Return objApproval

    Catch ex As Exception
      Return objApproval
      Throw
    End Try

  End Function


  'Public Shared Function UpdateApprovalItemNotInUsed(ByVal rStrRequestSysNo As String, ByVal rStrItemCode As String, ByVal rStrUserID As String, ByVal rStrRemark As String, ByVal rStrApprovalStatus As String) As MessageObject

  '-----------------------------------------------------------------------------------------
  '---  1. This section performs user deletion.                                          ---
  '-----------------------------------------------------------------------------------------

  'Dim objMessage As MessageObject = Nothing

  'Dim objApproval As Approval
  'Dim lstDelegation As List(Of Approval) = New List(Of Approval)
  'Dim lstItemRequest As List(Of Approval) = New List(Of Approval)

  'Dim strEmailFrom As String
  'Dim strEmailRecepient As String = ""
  'Dim strEmailCC As String = ""
  'Dim strEmailSubject As String
  'Dim strEmailMessage As String
  'Dim objUser As New User
  'Dim strPassword As String = ""
  'Dim strDomainURL As String = ""
  'Dim rStrEffectiveDate As String = ""
  'Dim rStrEffectiveTime As String = ""
  'Dim strEmpID As String = ""
  'Dim strUserID As String = ""
  'Dim strEmailLimitedAdmin As String = ""
  'Dim strRequestRefNo As String = ""
  'Dim objRequestItem As RequestItem = Nothing
  'Dim blnFound As Boolean = False
  'Dim blnTopManagement As Boolean = False
  'Dim blnIsTopManagementApproval As Boolean = False
  'Dim blnOneTimeApproval As Boolean = False
  'Dim objUser2 As User = Nothing
  'Dim strName2 As String = ""
  'Dim objApprovalForm As Approval = Nothing
  'Try

  '  objMessage = New MessageObject()

  '  Dim lstUser As List(Of User) = UserManager.GetUsersByUserGroup(GeneralManager.GetGroupLimitedAdmin, objMessage, "", GeneralManager.GetStatusActive)
  '  For i = 0 To lstUser.Count - 1
  '    If strEmailLimitedAdmin = "" Then
  '      strEmailLimitedAdmin = lstUser(i).Email
  '    Else
  '      strEmailLimitedAdmin = strEmailLimitedAdmin & ";" & lstUser(i).Email
  '    End If
  '  Next

  '  objRequestItem = RequestItemManager.GetRequestItem(rStrRequestSysNo, objMessage)
  '  If objRequestItem IsNot Nothing Then strRequestRefNo = objRequestItem.Request_RefNo
  '  lstItemRequest = GetApprovalItems(rStrRequestSysNo, rStrUserID, objMessage, "")
  '  For i = 0 To lstItemRequest.Count - 1
  '    If lstItemRequest.Item(i).Approver1_ID <> "" Then
  '      blnTopManagement = True
  '      If lstItemRequest.Item(i).HODApprover_By <> "" Then blnIsTopManagementApproval = True
  '      Exit For
  '    End If
  '  Next
  '  blnFound = False
  '  For i = 0 To lstItemRequest.Count - 1
  '    If lstItemRequest.Item(i).HODApprover_By <> "" Then
  '      objApproval = GetApprovalItem(rStrRequestSysNo, lstItemRequest.Item(i).System_Code, rStrUserID, objMessage)
  '      Call ApprovalDB.UpdateApprovalItem(GeneralManager.GetCurrentCompanyCode, rStrRequestSysNo, lstItemRequest.Item(i).System_Code, rStrUserID, GeneralManager.GetCurrentUserID, rStrRemark, rStrApprovalStatus, rStrEffectiveDate, rStrEffectiveTime, strEmpID, True, objMessage)
  '    Else
  '      Call ApprovalDB.UpdateApprovalItem(GeneralManager.GetCurrentCompanyCode, rStrRequestSysNo, rStrItemCode, rStrUserID, GeneralManager.GetCurrentUserID, rStrRemark, rStrApprovalStatus, rStrEffectiveDate, rStrEffectiveTime, strEmpID, blnTopManagement, objMessage)
  '      If lstItemRequest.Item(i).Approver1_ID <> "" Then
  '        If (lstItemRequest.Item(i).HODApprover_ID = lstItemRequest.Item(i).Approver1_ID Or lstItemRequest.Item(i).HODDelegatee_ID = lstItemRequest.Item(i).Approver1_ID Or lstItemRequest.Item(i).HODApprover_ID = lstItemRequest.Item(i).Delegatee1_ID) And lstItemRequest.Item(i).HODApprover_ID <> "" Then
  '          Call ApprovalDB.UpdateApprovalItem(GeneralManager.GetCurrentCompanyCode, rStrRequestSysNo, rStrItemCode, rStrUserID, GeneralManager.GetCurrentUserID, rStrRemark, rStrApprovalStatus, rStrEffectiveDate, rStrEffectiveTime, strEmpID, True, objMessage)
  '        End If
  '      End If
  '      blnFound = True
  '      Exit For
  '    End If
  '  Next

  '  ReportManager.SaveItemApprovalForm(rStrRequestSysNo)


  '  ' If objApproval.HODApprover_ID = objApproval.Approver1_ID Or objApproval.HODDelegatee_ID = objApproval.Approver1_ID Or objApproval.HODApprover_ID = objApproval.Delegatee1_ID Then

  '  If blnFound = True Then
  '    For i = 0 To lstItemRequest.Count - 1
  '      'If lstItemRequest.Item(i).HODApprover_ID = lstItemRequest.Item(i).Approver1_ID And lstItemRequest.Item(i).HODApprover_ID <> "" Then
  '      If lstItemRequest.Item(i).Approver1_ID <> "" Then
  '        If (lstItemRequest.Item(i).HODApprover_ID = lstItemRequest.Item(i).Approver1_ID Or lstItemRequest.Item(i).HODDelegatee_ID = lstItemRequest.Item(i).Approver1_ID Or lstItemRequest.Item(i).HODApprover_ID = lstItemRequest.Item(i).Delegatee1_ID) And lstItemRequest.Item(i).HODApprover_ID <> "" Then
  '          Call ApprovalDB.UpdateApprovalItem(GeneralManager.GetCurrentCompanyCode, rStrRequestSysNo, rStrItemCode, rStrUserID, GeneralManager.GetCurrentUserID, rStrRemark, rStrApprovalStatus, rStrEffectiveDate, rStrEffectiveTime, strEmpID, True, objMessage)
  '        End If
  '      End If
  '    Next
  '  End If

  '  '--- Checking HOD + TopMgmt same person when TopMgmt item are not requested
  '  If blnIsTopManagementApproval = False Then
  '    For i = 0 To lstItemRequest.Count - 1
  '      If lstItemRequest.Item(i).Approver1_ID <> "" Then
  '        If lstItemRequest.Item(i).HODApprover_ID = lstItemRequest.Item(i).Approver1_ID Or lstItemRequest.Item(i).HODDelegatee_ID = lstItemRequest.Item(i).Approver1_ID Or lstItemRequest.Item(i).HODApprover_ID = lstItemRequest.Item(i).Delegatee1_ID Then
  '          blnIsTopManagementApproval = True
  '          Exit For
  '        End If
  '      End If
  '    Next
  '  End If

  '  Dim objEmployee As Employee = EmployeeManager.GetEmployee(objRequestItem.Created_By, objMessage)
  '  Dim objHODUser As User = UserManager.GetUser(objEmployee.HOD_ID, objMessage)
  '  'Dim objEmployeeHOD As Employee = EmployeeManager.GetEmployee(objEmployee.HOD_ID, objMessage)
  '  Dim blnDelegate As Boolean = False
  '  Dim strEmailDelegatees As String = Nothing

  '  '--- Get delegatee's email
  '  lstDelegation = GetActiveDelegations(objEmployee.HOD_ID, objMessage)
  '  blnDelegate = IIf(lstDelegation.Count > 0, True, False)
  '  For d = 0 To lstDelegation.Count - 1
  '    If lstDelegation(d).Delegatee_ID <> "" Then
  '      objUser = UserManager.GetUser(lstDelegation(d).Delegatee_ID, objMessage)
  '      If strEmailDelegatees = "" Then
  '        strEmailDelegatees = objUser.Email
  '      Else
  '        strEmailDelegatees = strEmailDelegatees & ";" & objUser.Email
  '      End If
  '    End If
  '  Next

  '  If rStrApprovalStatus = GeneralManager.GetApprovalStatusPendingHOD Then
  '    Dim strApproverName As String = ""
  '    '--- Send email request for approval to the hod approver
  '    '--- Get the from
  '    strEmailFrom = GeneralManager.GetEmailAddress
  '    '--- Get the recepient
  '    'lstDelegation = GetActiveDelegations(objEmployee.HOD_ID, objMessage)
  '    strEmailCC = ""
  '    If (blnDelegate) Then strEmailCC = strEmailDelegatees

  '    objUser = UserManager.GetUser(objEmployee.HOD_ID, objMessage)
  '    If objUser IsNot Nothing Then
  '      strEmailRecepient = objUser.Email
  '      strApproverName = objUser.User_Name

  '      '--- Get the subject
  '      strEmailSubject = GeneralManager.GetGlobalResourceObject("Message","EmailItemApprovalSubject")
  '      '--- Get the content of the Email template.
  '      strEmailMessage = GeneralManager.GetGlobalResourceObject("Message","EmailItemApprovalMessage")
  '      'strDomainURL = "http://" & HttpContext.Current.Request.ServerVariables("SERVER_NAME") & HttpContext.Current.Request.ServerVariables("URL").Remove(HttpContext.Current.Request.ServerVariables("URL").LastIndexOf("/") + 1) & "login.aspx"
  '      strDomainURL = GeneralManager.GetAbsoluteUrl("~/ApprovalBrowse.aspx")
  '      'Replace the following with actual values


  '      strEmailSubject = strEmailSubject.Replace("<UserID>", objEmployee.Employee_ID)
  '      strEmailSubject = strEmailSubject.Replace("<UserName>", objEmployee.Employee_Name)
  '      strEmailMessage = strEmailMessage.Replace("<Approver>", strApproverName)

  '      strEmailMessage = strEmailMessage.Replace("<UserID>", objEmployee.Employee_ID)
  '      strEmailMessage = strEmailMessage.Replace("<UserName>", objEmployee.Employee_Name)
  '      strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)
  '      strEmailMessage = strEmailMessage.Replace("<RequestRefNo>", strRequestRefNo)
  '      strEmailMessage = strEmailMessage.Replace("<RequesterName>", objRequestItem.Requester_ByName)

  '      'strEmailCC = strEmailCC & ";" & strEmailLimitedAdmin
  '      objApprovalForm = Nothing
  '      objApprovalForm = GetRequestForm(rStrRequestSysNo, objMessage)
  '      If objApprovalForm IsNot Nothing Then
  '        GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage, objApprovalForm.File_Content, objApprovalForm.File_Name, objApprovalForm.Content_Type)
  '      Else
  '        GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage)
  '      End If

  '    End If

  '    Dim objMessageAction As MessageObject = Nothing
  '    Dim objApprovalAction As Approval = New Approval
  '    objApprovalAction.Request_ID = rStrRequestSysNo
  '    objApprovalAction.Company_Code = GeneralManager.GetCurrentCompanyCode
  '    objApprovalAction.Action_Remarks = rStrRemark
  '    objApprovalAction.Action_By = GeneralManager.GetCurrentUserID
  '    objApprovalAction.Action_Description = Resources.Caption.HODApprove
  '    objMessageAction = ApprovalManager.InsertRequestAction(objApprovalAction)

  '  ElseIf rStrApprovalStatus = GeneralManager.GetApprovalStatusApproved Then

  '    '--- Approved
  '    Dim lstApproverList As List(Of String) = New List(Of String)

  '    For i = 0 To lstItemRequest.Count - 1
  '      If lstItemRequest.Item(i).HODApprover_By = "" Then
  '        '--- Item Request + Admin Request
  '        'If lstItemRequest.Item(i).HODApprover_ID <> lstItemRequest.Item(i).Approver1_ID And lstItemRequest.Item(i).Approver1_ID <> "" Then
  '        If lstItemRequest.Item(i).Approver1_ID <> "" And Not (lstItemRequest.Item(i).HODApprover_ID = lstItemRequest.Item(i).Approver1_ID Or lstItemRequest.Item(i).HODDelegatee_ID = lstItemRequest.Item(i).Approver1_ID Or lstItemRequest.Item(i).HODApprover_ID = lstItemRequest.Item(i).Delegatee1_ID) Then
  '          blnFound = False
  '          For j = 0 To lstApproverList.Count - 1
  '            If lstApproverList(j) = lstItemRequest.Item(i).Approver1_ID Then
  '              blnFound = True
  '              Exit For
  '            End If
  '          Next

  '          If blnFound = True Then Continue For

  '          lstApproverList.Add(lstItemRequest.Item(i).Approver1_ID)

  '          objApproval = GetApprovalItem(rStrRequestSysNo, lstItemRequest.Item(i).System_Code, rStrUserID, objMessage)

  '          '--- Send e-Mail 'Approval to' to first approver (Top Mgmt)

  '          Dim strApproverName As String = ""
  '          '--- Send email request for approval to the approver
  '          '--- Get the from
  '          strEmailFrom = GeneralManager.GetEmailAddress
  '          '--- Get the recepient
  '          strEmailCC = ""
  '          If (blnDelegate) Then strEmailCC = strEmailDelegatees
  '          If strEmailCC = "" Then
  '            strEmailCC = objHODUser.Email
  '          Else
  '            strEmailCC = strEmailCC & ";" & objHODUser.Email
  '          End If
  '          'End If

  '          objUser = UserManager.GetUser(lstItemRequest.Item(i).Approver1_ID, objMessage)
  '          strEmailRecepient = objUser.Email
  '          strApproverName = objUser.User_Name


  '          '--- Get the subject
  '          strEmailSubject = GeneralManager.GetGlobalResourceObject("Message","EmailItemApprovalSubject")
  '          '--- Get the content of the Email template.
  '          strEmailMessage = GeneralManager.GetGlobalResourceObject("Message","EmailItemApprovalMessage")
  '          'strDomainURL = "http://" & HttpContext.Current.Request.ServerVariables("SERVER_NAME") & HttpContext.Current.Request.ServerVariables("URL").Remove(HttpContext.Current.Request.ServerVariables("URL").LastIndexOf("/") + 1) & "login.aspx"
  '          strDomainURL = GeneralManager.GetAbsoluteUrl("~/ApprovalBrowse.aspx")

  '          'Replace the following with actual values
  '          strEmailSubject = strEmailSubject.Replace("<App>", objApproval.System_Description)
  '          strEmailSubject = strEmailSubject.Replace("<UserID>", objApproval.User_ID)
  '          strEmailSubject = strEmailSubject.Replace("<UserName>", objApproval.User_Name)
  '          strEmailMessage = strEmailMessage.Replace("<Approver>", strApproverName)
  '          strEmailMessage = strEmailMessage.Replace("<App>", objApproval.System_Description)
  '          strEmailMessage = strEmailMessage.Replace("<UserID>", objApproval.User_ID)
  '          strEmailMessage = strEmailMessage.Replace("<UserName>", objApproval.User_Name)
  '          strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)
  '          strEmailMessage = strEmailMessage.Replace("<RequestRefNo>", strRequestRefNo)
  '          strEmailMessage = strEmailMessage.Replace("<RequesterName>", objRequestItem.Requester_ByName)
  '          'strEmailCC = strEmailCC & ";" & strEmailLimitedAdmin
  '          objApprovalForm = Nothing
  '          objApprovalForm = GetRequestForm(rStrRequestSysNo, objMessage)
  '          If objApprovalForm IsNot Nothing Then
  '            GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage, objApprovalForm.File_Content, objApprovalForm.File_Name, objApprovalForm.Content_Type)
  '          Else
  '            GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage)
  '          End If

  '          'Dim objMessageAction As MessageObject = Nothing
  '          'Dim objApprovalAction As Approval = New Approval
  '          'objApprovalAction.Request_ID = rStrRequestSysNo
  '          'objApprovalAction.Company_Code = GeneralManager.GetCurrentCompanyCode
  '          'objApprovalAction.Action_Remarks = rStrRemark
  '          'objApprovalAction.Action_By = GeneralManager.GetCurrentUserID
  '          'objApprovalAction.Action_Description = Resources.Caption.HODApprove
  '          'objMessageAction = ApprovalManager.InsertRequestAction(objApprovalAction)

  '        End If

  '      End If
  '    Next


  '    objApproval = GetApprovalItem(rStrRequestSysNo, lstItemRequest.Item(0).System_Code, rStrUserID, objMessage)


  '    '--- Send Email to Requester (Approved Request)

  '    strEmailFrom = GeneralManager.GetEmailAddress
  '    '--- Get the recepient
  '    objUser = UserManager.GetUser(objApproval.Created_By, objMessage)
  '    strEmailRecepient = objUser.Email

  '    '--- CC to delegatee & HOD
  '    'If (blnDelegate) Then strEmailCC = strEmailDelegatees
  '    'If strEmailCC = "" Then
  '    '  strEmailCC = objHODUser.Email
  '    'Else
  '    '  strEmailCC = strEmailCC & ";" & objHODUser.Email
  '    'End If

  '    '--- Get the subject
  '    strEmailSubject = GeneralManager.GetGlobalResourceObject("Message","EmailItemRequestApprovedSubject")
  '    '--- Get the content of the Email template.
  '    strEmailMessage = GeneralManager.GetGlobalResourceObject("Message","EmailItemRequestApprovedMessage")

  '    If objApproval.Approver1_ID <> "" Then objUser2 = UserManager.GetUser(objApproval.Approver1_ID, objMessage)

  '    'Replace the following with actual values 
  '    strEmailSubject = strEmailSubject.Replace("<App>", objApproval.System_Description)
  '    strEmailSubject = strEmailSubject.Replace("<UserID>", objApproval.User_ID)
  '    strEmailSubject = strEmailSubject.Replace("<UserName>", objApproval.User_Name)
  '    strEmailMessage = strEmailMessage.Replace("<Requester>", objUser.User_Name)
  '    strEmailMessage = strEmailMessage.Replace("<App>", objApproval.System_Description)
  '    strEmailMessage = strEmailMessage.Replace("<UserID>", objApproval.User_ID)
  '    strEmailMessage = strEmailMessage.Replace("<UserName>", objApproval.User_Name)
  '    strEmailMessage = strEmailMessage.Replace("<RequestRefNo>", strRequestRefNo)
  '    objUser = UserManager.GetUser(GeneralManager.GetCurrentUserID, objMessage)
  '    If lstApproverList.Count = 0 Then strEmailMessage = strEmailMessage.Replace("Request has been sent for the next level approval", "")
  '    'strEmailMessage = strEmailMessage.Replace("<Approver>", objUser.User_Name)
  '    '--- HOD Approval
  '    If blnIsTopManagementApproval = False Then
  '      strEmailMessage = strEmailMessage.Replace("<ApproverInfo>", GeneralManager.GetGlobalResourceObject("Message","EmailHODApproverInfo") & IIf(blnTopManagement, GeneralManager.GetGlobalResourceObject("Message","EmailWaitSecondApprover"), ""))
  '      strEmailMessage = strEmailMessage.Replace("<HODApproverID>", IIf(objEmployee.HOD_ID = objUser.User_ID, objUser.User_Name, objEmployee.HOD_Name & " (via " & objUser.User_Name & ")"))
  '      strEmailMessage = strEmailMessage.Replace("<HODApproverDate>", Format(Date.Now, GeneralManager.GetDateTimeReadOnlyFormatConfig))
  '      strEmailMessage = strEmailMessage.Replace("<HODApproverRemark>", rStrRemark)

  '      Dim objMessageAction As MessageObject = Nothing
  '      Dim objApprovalAction As Approval = New Approval
  '      objApprovalAction.Request_ID = rStrRequestSysNo
  '      objApprovalAction.Company_Code = GeneralManager.GetCurrentCompanyCode
  '      objApprovalAction.Action_Remarks = rStrRemark
  '      objApprovalAction.Action_By = GeneralManager.GetCurrentUserID
  '      objApprovalAction.Action_Description = Resources.Caption.HODApprove
  '      objMessageAction = ApprovalManager.InsertRequestAction(objApprovalAction)

  '    Else
  '      strEmailMessage = strEmailMessage.Replace("<ApproverInfo>", GeneralManager.GetGlobalResourceObject("Message","EmailHODApproverInfo") & GeneralManager.GetGlobalResourceObject("Message","EmailItemRequestFirstLevelApproverInfo"))
  '      strEmailMessage = strEmailMessage.Replace("<HODApproverID>", IIf(objEmployee.HOD_ID = objApproval.HODApprover_By, objApproval.HODApprover_ByName, objEmployee.HOD_Name & " (via " & objApproval.HODApprover_ByName & ")"))
  '      strEmailMessage = strEmailMessage.Replace("<HODApproverDate>", objApproval.HODApprover_Date)
  '      strEmailMessage = strEmailMessage.Replace("<HODApproverRemark>", objApproval.HODApprover_Remark)
  '      'strEmailMessage = strEmailMessage.Replace("<Approver1ID>", IIf(objApproval.Approver1_ID = objApproval.Approver1_By, objApproval.Approver1_ByName, objUser2.User_Name & " (via " & objApproval.Approver1_ByName & ")"))
  '      strName2 = objApproval.Approver1_ByName
  '      If objApproval.Approver1_ID <> objApproval.Approver1_By And objUser2 IsNot Nothing Then strName2 = objUser2.User_Name & " (via " & objApproval.Approver1_ByName & ")"
  '      strEmailMessage = strEmailMessage.Replace("<Approver1ID>", strName2)
  '      strEmailMessage = strEmailMessage.Replace("<Approver1Date>", Format(Date.Now, GeneralManager.GetDateTimeReadOnlyFormatConfig))
  '      strEmailMessage = strEmailMessage.Replace("<Approver1Remark>", rStrRemark)

  '      Dim objMessageAction As MessageObject = Nothing
  '      Dim objApprovalAction As Approval = New Approval
  '      objApprovalAction.Request_ID = rStrRequestSysNo
  '      objApprovalAction.Company_Code = GeneralManager.GetCurrentCompanyCode
  '      objApprovalAction.Action_Remarks = rStrRemark
  '      objApprovalAction.Action_By = GeneralManager.GetCurrentUserID
  '      If objApproval.Approver1_By = objApproval.HODApprover_By Then
  '        objApprovalAction.Action_Description = Resources.Caption.HODTopMgtApprove
  '      Else
  '        objApprovalAction.Action_Description = Resources.Caption.TopMgtApprove
  '      End If

  '      objMessageAction = ApprovalManager.InsertRequestAction(objApprovalAction)

  '    End If
  '    objApprovalForm = Nothing
  '    objApprovalForm = GetRequestForm(rStrRequestSysNo, objMessage)
  '    If objApprovalForm IsNot Nothing Then
  '      GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage, objApprovalForm.File_Content, objApprovalForm.File_Name, objApprovalForm.Content_Type)
  '    Else
  '      GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage)
  '    End If

  '    Dim objMaster As Master
  '    Dim intCheck1 As Integer = 0
  '    Dim intCheck2 As Integer = 0
  '    Dim intCheck3 As Integer = 0
  '    '--- To identify top management approval exists
  '    blnFound = False
  '    For i = 0 To lstItemRequest.Count - 1
  '      'IF HOD ALREADY APPROVED AND TOP MANAGEMENT ALREADY APPROVED 
  '      If lstItemRequest.Item(i).HODApprover_By <> "" Then
  '        If lstItemRequest.Item(i).HODApprover_ID <> lstItemRequest.Item(i).Approver1_ID And lstItemRequest.Item(i).Approver1_ID <> "" Then
  '          blnFound = True
  '          'Dim objMessageAction As MessageObject = Nothing
  '          'Dim objApprovalAction As Approval = New Approval
  '          'objApprovalAction.Request_ID = rStrRequestSysNo
  '          'objApprovalAction.Company_Code = GeneralManager.GetCurrentCompanyCode
  '          'objApprovalAction.Action_Remarks = rStrRemark
  '          'objApprovalAction.Action_By = GeneralManager.GetCurrentUserID
  '          'objApprovalAction.Action_Description = Resources.Caption.TopMgtApprove
  '          'objMessageAction = ApprovalManager.InsertRequestAction(objApprovalAction)


  '          Exit For
  '        End If
  '      End If
  '    Next

  '    If blnFound = False Then
  '      'IF HOD AND TOP MANAGEMENT SAME ACCOUNT and ALREADY APPROVED 
  '      blnFound = False
  '      For i = 0 To lstItemRequest.Count - 1
  '        'If lstItemRequest.Item(i).HODApprover_ID = lstItemRequest.Item(i).Approver1_ID And lstItemRequest.Item(i).Approver1_ID <> "" Then
  '        If lstItemRequest.Item(i).Approver1_ID <> "" And (lstItemRequest.Item(i).HODApprover_ID = lstItemRequest.Item(i).Approver1_ID Or lstItemRequest.Item(i).HODDelegatee_ID = lstItemRequest.Item(i).Approver1_ID Or lstItemRequest.Item(i).HODApprover_ID = lstItemRequest.Item(i).Delegatee1_ID) Then
  '          blnFound = True

  '          'Dim objMessageAction As MessageObject = Nothing
  '          'Dim objApprovalAction As Approval = New Approval
  '          'objApprovalAction.Request_ID = rStrRequestSysNo
  '          'objApprovalAction.Company_Code = GeneralManager.GetCurrentCompanyCode
  '          'objApprovalAction.Action_Remarks = rStrRemark
  '          'objApprovalAction.Action_By = GeneralManager.GetCurrentUserID
  '          'objApprovalAction.Action_Description = Resources.Caption.HODTopMgtApprove
  '          'objMessageAction = ApprovalManager.InsertRequestAction(objApprovalAction)

  '          Exit For
  '        End If
  '      Next
  '      If blnFound = False Then
  '        'IF NO ITEM NEED TOP MANAGEMENT APPROVAL AND HOD ALREADY APPROVED
  '        blnFound = True
  '        For i = 0 To lstItemRequest.Count - 1
  '          If lstItemRequest.Item(i).Approver1_ID <> "" Then
  '            blnFound = False

  '            'Dim objMessageAction As MessageObject = Nothing
  '            'Dim objApprovalAction As Approval = New Approval
  '            'objApprovalAction.Request_ID = rStrRequestSysNo
  '            'objApprovalAction.Company_Code = GeneralManager.GetCurrentCompanyCode
  '            'objApprovalAction.Action_Remarks = rStrRemark
  '            'objApprovalAction.Action_By = GeneralManager.GetCurrentUserID
  '            'objApprovalAction.Action_Description = Resources.Caption.HODApprove
  '            'objMessageAction = ApprovalManager.InsertRequestAction(objApprovalAction)

  '            Exit For
  '          End If
  '        Next
  '      End If
  '    End If

  '    '--- Send Email to Item Provider

  '    If blnFound = True Then
  '      Dim lstRequestItemDetails As List(Of RequestItem) = New List(Of RequestItem)
  '      '--- Check Corp Sec Items Included
  '      lstRequestItemDetails = RequestItemManager.GetRequestItemDetailsForNotification(rStrRequestSysNo, GeneralManager.GetItemProviderCorporateSecretaryCode, objMessage)

  '      '--- Get employee obj
  '      objEmployee = EmployeeManager.GetEmployee(objApproval.User_ID, objMessage)

  '      strDomainURL = GeneralManager.GetAbsoluteUrl("~/RequestItemEntry.aspx") & "?id=" & rStrRequestSysNo & "&eid=" & objApproval.User_ID

  '      If lstRequestItemDetails.Count > 0 Then

  '        '--- Send email 'Follow up' to Item provider (Corporate secretary)

  '        strEmailFrom = GeneralManager.GetEmailAddress
  '        '--- Get the recepient
  '        strEmailRecepient = ""
  '        lstUser = UserManager.GetUsersByItemProvider(GeneralManager.GetItemProviderCorporateSecretaryCode, objMessage, "", GeneralManager.GetStatusActive)
  '        For i = 0 To lstUser.Count - 1
  '          If strEmailRecepient = "" Then
  '            strEmailRecepient = lstUser(i).Email
  '          Else
  '            strEmailRecepient = strEmailRecepient & ";" & lstUser(i).Email
  '          End If
  '        Next

  '        '--- Get the subject
  '        strEmailSubject = GeneralManager.GetGlobalResourceObject("Message","EmailItemRequestItemProviderSubject")
  '        '--- Get the content of the Email template.
  '        strEmailMessage = GeneralManager.GetGlobalResourceObject("Message","EmailItemRequestItemProviderMessage")

  '        objMaster = MasterManager.GetMaster(GeneralManager.GetItemProviderCorporateSecretaryCode, "SYSITEMPROVIDER", objMessage)
  '        'Replace the following with actual values
  '        strEmailSubject = strEmailSubject.Replace("<UserID>", objApproval.User_ID)
  '        strEmailSubject = strEmailSubject.Replace("<UserName>", objApproval.User_Name)
  '        strEmailMessage = strEmailMessage.Replace("<Requester>", objUser.User_Name)
  '        strEmailMessage = strEmailMessage.Replace("<ItemProviderType>", objMaster.Description)
  '        strEmailMessage = strEmailMessage.Replace("<UserID>", objApproval.User_ID)
  '        strEmailMessage = strEmailMessage.Replace("<UserName>", objApproval.User_Name)
  '        strEmailMessage = strEmailMessage.Replace("<JoinedDate>", objEmployee.Joined_Date)
  '        strEmailMessage = strEmailMessage.Replace("<RequestRefNo>", strRequestRefNo)
  '        strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)
  '        objUser = UserManager.GetUser(GeneralManager.GetCurrentUserID, objMessage)

  '        objApprovalForm = Nothing
  '        objApprovalForm = GetRequestForm(rStrRequestSysNo, objMessage)
  '        If objApprovalForm IsNot Nothing Then
  '          GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage, objApprovalForm.File_Content, objApprovalForm.File_Name, objApprovalForm.Content_Type)
  '        Else
  '          GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage)
  '        End If

  '      End If

  '      '--- Check IT item included
  '      lstRequestItemDetails = RequestItemManager.GetRequestItemDetailsForNotification(rStrRequestSysNo, GeneralManager.GetItemProviderITCode, objMessage)
  '      If lstRequestItemDetails.Count > 0 Then

  '        '--- Send email 'Follow up' to Item provider (IT Helpdesk)
  '        strEmailFrom = GeneralManager.GetEmailAddress
  '        '--- Get the recepient
  '        strEmailRecepient = ""
  '        lstUser = UserManager.GetUsersByItemProvider(GeneralManager.GetItemProviderITCode, objMessage, "", GeneralManager.GetStatusActive)
  '        For i = 0 To lstUser.Count - 1
  '          If strEmailRecepient = "" Then
  '            strEmailRecepient = lstUser(i).Email
  '          Else
  '            strEmailRecepient = strEmailRecepient & ";" & lstUser(i).Email
  '          End If
  '        Next

  '        '--- Get the subject
  '        strEmailSubject = GeneralManager.GetGlobalResourceObject("Message","EmailItemRequestItemProviderSubject")
  '        '--- Get the content of the Email template.
  '        strEmailMessage = GeneralManager.GetGlobalResourceObject("Message","EmailItemRequestItemProviderMessage")
  '        objMaster = MasterManager.GetMaster(GeneralManager.GetItemProviderITCode, "SYSITEMPROVIDER", objMessage)
  '        'Replace the following with actual values

  '        strEmailSubject = strEmailSubject.Replace("<UserID>", objApproval.User_ID)
  '        strEmailSubject = strEmailSubject.Replace("<UserName>", objApproval.User_Name)
  '        strEmailMessage = strEmailMessage.Replace("<Requester>", objUser.User_Name)
  '        strEmailMessage = strEmailMessage.Replace("<ItemProviderType>", objMaster.Description)
  '        strEmailMessage = strEmailMessage.Replace("<UserID>", objApproval.User_ID)
  '        strEmailMessage = strEmailMessage.Replace("<UserName>", objApproval.User_Name)
  '        strEmailMessage = strEmailMessage.Replace("<JoinedDate>", objEmployee.Joined_Date)
  '        strEmailMessage = strEmailMessage.Replace("<RequestRefNo>", strRequestRefNo)
  '        strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)
  '        objUser = UserManager.GetUser(GeneralManager.GetCurrentUserID, objMessage)

  '        objApprovalForm = Nothing
  '        objApprovalForm = GetRequestForm(rStrRequestSysNo, objMessage)
  '        If objApprovalForm IsNot Nothing Then
  '          GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage, objApprovalForm.File_Content, objApprovalForm.File_Name, objApprovalForm.Content_Type)
  '        Else
  '          GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage)
  '        End If

  '      End If

  '      '--- Check Admin item include
  '      lstRequestItemDetails = RequestItemManager.GetRequestItemDetailsForNotification(rStrRequestSysNo, GeneralManager.GetItemProviderHRCode, objMessage)
  '      If lstRequestItemDetails.Count > 0 Then
  '        '--- Send email for Item provider HR Admin

  '        strEmailFrom = GeneralManager.GetEmailAddress
  '        '--- Get the recepient
  '        strEmailRecepient = ""
  '        lstUser = UserManager.GetUsersByItemProvider(GeneralManager.GetItemProviderHRCode, objMessage, "", GeneralManager.GetStatusActive)
  '        For i = 0 To lstUser.Count - 1
  '          If strEmailRecepient = "" Then
  '            strEmailRecepient = lstUser(i).Email
  '          Else
  '            strEmailRecepient = strEmailRecepient & ";" & lstUser(i).Email
  '          End If
  '        Next

  '        '--- Get the subject
  '        strEmailSubject = GeneralManager.GetGlobalResourceObject("Message","EmailItemRequestItemProviderSubject")
  '        '--- Get the content of the Email template.
  '        strEmailMessage = GeneralManager.GetGlobalResourceObject("Message","EmailItemRequestItemProviderMessage")
  '        objMaster = MasterManager.GetMaster(GeneralManager.GetItemProviderHRCode, "SYSITEMPROVIDER", objMessage)
  '        'Replace the following with actual values

  '        strEmailSubject = strEmailSubject.Replace("<UserID>", objApproval.User_ID)
  '        strEmailSubject = strEmailSubject.Replace("<UserName>", objApproval.User_Name)
  '        strEmailMessage = strEmailMessage.Replace("<Requester>", objUser.User_Name)
  '        strEmailMessage = strEmailMessage.Replace("<ItemProviderType>", objMaster.Description)
  '        strEmailMessage = strEmailMessage.Replace("<UserID>", objApproval.User_ID)
  '        strEmailMessage = strEmailMessage.Replace("<UserName>", objApproval.User_Name)
  '        strEmailMessage = strEmailMessage.Replace("<JoinedDate>", objEmployee.Joined_Date)
  '        strEmailMessage = strEmailMessage.Replace("<RequestRefNo>", strRequestRefNo)
  '        strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)
  '        objUser = UserManager.GetUser(GeneralManager.GetCurrentUserID, objMessage)

  '        objApprovalForm = Nothing
  '        objApprovalForm = GetRequestForm(rStrRequestSysNo, objMessage)
  '        If objApprovalForm IsNot Nothing Then
  '          GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage, objApprovalForm.File_Content, objApprovalForm.File_Name, objApprovalForm.Content_Type)
  '        Else
  '          GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage)
  '        End If

  '      End If
  '    End If

  '  ElseIf rStrApprovalStatus = GeneralManager.GetApprovalStatusRejected Then

  '    '--- Rejected

  '    'Send Email to Requester (Rejected Request)
  '    objApproval = GetApprovalItem(rStrRequestSysNo, lstItemRequest.Item(0).System_Code, rStrUserID, objMessage)

  '    If objApproval.Approver1_ID <> "" Then objUser2 = UserManager.GetUser(objApproval.Approver1_ID, objMessage)
  '    strEmailFrom = GeneralManager.GetEmailAddress
  '    '--- Get the recepient
  '    objUser = UserManager.GetUser(objApproval.Created_By, objMessage)
  '    strEmailRecepient = objUser.Email

  '    'lstDelegation = GetActiveDelegations(objApproval.HODApprover_ID, objMessage)
  '    strEmailCC = ""
  '    '--- CC to delegatee
  '    If (blnDelegate) Then strEmailCC = strEmailDelegatees
  '    '--- CC to HOD
  '    If strEmailCC = "" Then
  '      strEmailCC = objHODUser.Email
  '    Else
  '      strEmailCC = strEmailCC & ";" & objHODUser.Email
  '    End If

  '    '--- Get the subject
  '    strEmailSubject = GeneralManager.GetGlobalResourceObject("Message","EmailItemRequestRejectedSubject")
  '    '--- Get the content of the Email template.
  '    strEmailMessage = GeneralManager.GetGlobalResourceObject("Message","EmailItemRequestRejectedMessage")
  '    'strDomainURL = "http://" & HttpContext.Current.Request.ServerVariables("SERVER_NAME") & HttpContext.Current.Request.ServerVariables("URL").Remove(HttpContext.Current.Request.ServerVariables("URL").LastIndexOf("/") + 1) & "login.aspx"
  '    strDomainURL = GeneralManager.GetAbsoluteUrl("~/RequestItemEntry.aspx") & "?id=" & rStrRequestSysNo & "&eid=" & objApproval.User_ID

  '    'Replace the following with actual values
  '    strEmailSubject = strEmailSubject.Replace("<App>", objApproval.System_Description)
  '    strEmailSubject = strEmailSubject.Replace("<UserID>", objApproval.User_ID)
  '    strEmailSubject = strEmailSubject.Replace("<UserName>", objApproval.User_Name)

  '    strEmailMessage = strEmailMessage.Replace("<App>", objApproval.System_Description)
  '    strEmailMessage = strEmailMessage.Replace("<Creator>", objUser.User_Name)
  '    strEmailMessage = strEmailMessage.Replace("<UserID>", objApproval.User_ID)
  '    strEmailMessage = strEmailMessage.Replace("<UserName>", objApproval.User_Name)
  '    strEmailMessage = strEmailMessage.Replace("<Remark>", rStrRemark)
  '    strEmailMessage = strEmailMessage.Replace("<RequestRefNo>", strRequestRefNo)
  '    objUser = UserManager.GetUser(GeneralManager.GetCurrentUserID, objMessage)



  '    If blnIsTopManagementApproval Then
  '      'strEmailMessage = strEmailMessage.Replace("<Approver>", IIf(objApproval.Approver1_ID = objApproval.Approver1_By, objApproval.Approver1_ByName, objUser2.User_Name & " (via " & objApproval.Approver1_ByName & ")"))
  '      strName2 = objApproval.Approver1_ByName
  '      If objApproval.Approver1_ID <> objApproval.Approver1_By And objUser2 IsNot Nothing Then strName2 = objUser2.User_Name & " (via " & objApproval.Approver1_ByName & ")"
  '      strEmailMessage = strEmailMessage.Replace("<Approver>", strName2)

  '      Dim objMessageAction As MessageObject = Nothing
  '      Dim objApprovalAction As Approval = New Approval
  '      objApprovalAction.Request_ID = rStrRequestSysNo
  '      objApprovalAction.Company_Code = GeneralManager.GetCurrentCompanyCode
  '      objApprovalAction.Action_Remarks = rStrRemark
  '      objApprovalAction.Action_By = GeneralManager.GetCurrentUserID
  '      objApprovalAction.Action_Description = Resources.Caption.TopMgtReject
  '      objMessageAction = ApprovalManager.InsertRequestAction(objApprovalAction)


  '    Else
  '      strEmailMessage = strEmailMessage.Replace("<Approver>", IIf(objEmployee.HOD_ID = objApproval.HODApprover_By, objApproval.HODApprover_ByName, objEmployee.HOD_Name & " (via " & objApproval.HODApprover_ByName & ")"))

  '      Dim objMessageAction As MessageObject = Nothing
  '      Dim objApprovalAction As Approval = New Approval
  '      objApprovalAction.Request_ID = rStrRequestSysNo
  '      objApprovalAction.Company_Code = GeneralManager.GetCurrentCompanyCode
  '      objApprovalAction.Action_Remarks = rStrRemark
  '      objApprovalAction.Action_By = GeneralManager.GetCurrentUserID
  '      objApprovalAction.Action_Description = Resources.Caption.HODReject
  '      objMessageAction = ApprovalManager.InsertRequestAction(objApprovalAction)

  '    End If

  '    strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)
  '    'If strEmailCC = "" Then
  '    '  strEmailCC = strEmailLimitedAdmin
  '    'Else
  '    '  strEmailCC = strEmailCC & ";" & strEmailLimitedAdmin
  '    'End If


  '    objApprovalForm = Nothing
  '    objApprovalForm = GetRequestForm(rStrRequestSysNo, objMessage)
  '    If objApprovalForm IsNot Nothing Then
  '      GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage, objApprovalForm.File_Content, objApprovalForm.File_Name, objApprovalForm.Content_Type)
  '    Else
  '      GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage)
  '    End If

  '  End If

  'TransferEffectiveUser(True, objMessage)

  'Return objMessage
  'Catch ex As Exception
  '  Return objMessage
  '  Throw
  'End Try

  'End Function

  Public Shared Function DeleteApprovalItems(ByVal rStrRequestSysNo As String) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs user deletion.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      Call ApprovalDB.DeleteApprovalItems(GeneralManager.GetCurrentCompanyCode, rStrRequestSysNo, objMessage)

      'Dim objMessageAction As MessageObject = Nothing
      'Dim objApproval As Approval = New Approval
      'objApproval.Request_ID = rStrRequestSysNo
      'objApproval.Company_Code = GeneralManager.GetCurrentCompanyCode
      'objApproval.Action_By = GeneralManager.GetCurrentUserID

      'objApproval.Action_Description = Resources.Caption.RequestorCancel

      'objMessageAction = ApprovalManager.InsertRequestAction(objApproval)

      Return objMessage
    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function


  Public Shared Function GetTopManagementApprovers(ByVal Request_SysNo As String, ByRef rObjMessage As MessageObject) As List(Of User)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Server browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim objApproval As Approval = New Approval
    Dim lstUser As List(Of User) = New List(Of User)
    Try

      rObjMessage = New MessageObject()
      lstUser = ApprovalDB.GetTopManagementApprovers(GeneralManager.GetCurrentCompanyCode, Request_SysNo, rObjMessage)

      Return lstUser
    Catch ex As Exception
      Return lstUser
      Throw
    End Try

  End Function


#End Region

#Region "Public Methods (Delegation)"

  Public Shared Function GetDelegation(ByVal rStrUniKey As String, ByRef rObjMessage As MessageObject) As Approval

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Server browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim objApproval As Approval = New Approval

    Try

      rObjMessage = New MessageObject()
      objApproval = ApprovalDB.GetDelegation(GeneralManager.GetCurrentCompanyCode, rStrUniKey, rObjMessage)
      Return objApproval

    Catch ex As Exception
      Return objApproval
      Throw
    End Try

  End Function

  Public Shared Function GetDelegations(ByVal rStrApproverID As String, ByVal rStrApproverName As String, ByVal rStrDelegateeName As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of Approval)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Server browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim lstApproval As List(Of Approval) = New List(Of Approval)

    Try

      rObjMessage = New MessageObject()
      lstApproval = ApprovalDB.GetDelegations(GeneralManager.GetCurrentCompanyCode, rStrApproverID, rStrApproverName, rStrDelegateeName, rObjMessage, rStrSort)
      Return lstApproval

    Catch ex As Exception
      Return lstApproval
      Throw
    End Try

  End Function


  Public Shared Function GetActiveDelegations(ByVal rStrApproverID As String, ByRef rObjMessage As MessageObject) As List(Of Approval)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Server browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim lstApproval As List(Of Approval) = New List(Of Approval)

    Try

      rObjMessage = New MessageObject()
      lstApproval = ApprovalDB.GetActiveDelegations(GeneralManager.GetCurrentCompanyCode, rStrApproverID, rObjMessage)
      Return lstApproval

    Catch ex As Exception
      Return lstApproval
      Throw
    End Try

  End Function

  Public Shared Function InsertUpdateDelegation(ByVal rObjApproval As Approval) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs user deletion.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objMessage As MessageObject = Nothing
    Dim objApproval As List(Of Approval) = Nothing
    Dim objRequester As Employee
    Dim blnCheck As Boolean = True
    Dim strApproverID As String = ""
    Try
      rObjApproval.Created_By = GeneralManager.GetCurrentUserID
      rObjApproval.LastModified_By = GeneralManager.GetCurrentUserID

      objMessage = New MessageObject()
      objApproval = ApprovalDB.GetDelegationByCriteria(rObjApproval, objMessage)
      objRequester = EmployeeManager.GetEmployee(rObjApproval.Approver_ID, objMessage)


      If rObjApproval.Delegatee_ID = rObjApproval.Approver_ID Or rObjApproval.Delegatee_ID = "" Then
        objMessage.MsgCode = "CanNotAssignedSelectedDelegatee"

      ElseIf UserManager.GetAccessControl("DELS009", objMessage) AndAlso objRequester IsNot Nothing AndAlso (objRequester.Department_Code = GeneralManager.GetManagementDepartment Or objRequester.Department_Code = "MGMO") Then

        If rObjApproval.Action = "INSERT" Then
          For Each obj In objApproval
            If obj.Delegatee_ID = rObjApproval.Delegatee_ID And obj.Approver_ID = rObjApproval.Approver_ID Then
              objMessage.MsgCode = "DuplicationRecordDelegation"
              blnCheck = False
            End If
          Next
        End If

        If blnCheck Then
          Call ApprovalDB.InsertUpdateDelegation(rObjApproval, objMessage)
          strApproverID = rObjApproval.Approver_ID
          For Each objEmployee As Approval In objApproval
            If objEmployee.Delegatee_ID = strApproverID Then
              rObjApproval.Approver_ID = objEmployee.Approver_ID
              ApprovalDB.InsertUpdateDelegation(rObjApproval, objMessage)
            End If
          Next
        End If


      ElseIf objApproval.Count > 0 And rObjApproval.Action = "INSERT" Then
        If objApproval.Item(0).Delegatee_ID = rObjApproval.Approver_ID Then
          objMessage.MsgCode = "ApproverWasAssigned"
          objMessage.MsgBody = Resources.ErrorMsg.ResourceManager.GetString(objMessage.MsgCode).Replace("<FromSomeone>", objApproval.Item(0).Approver_Name).Replace("<ToSomeone>", rObjApproval.Delegatee_Name)
        ElseIf objApproval.Item(0).Approver_ID = rObjApproval.Delegatee_ID Then
          objMessage.MsgCode = "DelegateeWasAssigned"
          objMessage.MsgBody = Resources.ErrorMsg.ResourceManager.GetString(objMessage.MsgCode).Replace("<someone>", objApproval.Item(0).Delegatee_Name)
        ElseIf objApproval.Item(0).Delegatee_ID = rObjApproval.Delegatee_ID And objApproval.Item(0).Approver_ID = rObjApproval.Approver_ID Then
          objMessage.MsgCode = "DuplicationRecordDelegation"
        Else
          objMessage.MsgCode = "CanNotAssignedSelectedDelegatee"
        End If
      Else
        Call ApprovalDB.InsertUpdateDelegation(rObjApproval, objMessage)
      End If

      Return objMessage
    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function SendEmailAddNewDelegation(ByVal rObjDelegation As Approval) As MessageObject
    Dim strEmailFrom As String = ""
    Dim strEmailRecepient As String = ""
    Dim strEmailSubject As String = ""
    Dim strEmailMessage As String = ""
    Dim strDomainURL As String = ""
    Dim strEmailCC As String = ""

    Dim objMessage As MessageObject = New MessageObject
    strEmailFrom = GeneralManager.GetEmailAddress

    '--- Get the recepient
    Dim objDelegatee As User = Nothing
    objDelegatee = UserManager.GetUser(rObjDelegation.Delegatee_ID, objMessage)
    If objMessage.MsgCode <> "" Then Return objMessage

    strEmailRecepient = objDelegatee.Email
    strEmailCC = ""

    '--- Get the subject
    strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailNewDelegationSubject")
    '--- Get the content of the Email template.
    strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailNewDelegationMessage")

    strDomainURL = GeneralManager.GetAbsoluteUrl("~/Login.aspx")

    'Replace the following with actual values
    strEmailSubject = strEmailSubject.Replace("<DelegationType>", IIf(GeneralManager.GetCultureCode.ToLower() = GeneralManager.GetENLanguage().ToLower(), GeneralManager.GetGlobalResourceObject("Caption", "Approver", GeneralManager.GetENLanguage), GeneralManager.GetGlobalResourceObject("Caption", "Approver", GeneralManager.GetCultureCode)))
    strEmailMessage = strEmailMessage.Replace("<DelegationType>", GeneralManager.GetGlobalResourceObject("Caption", "Approver", GeneralManager.GetENLanguage).ToLower())
    strEmailMessage = strEmailMessage.Replace("<DelegationType2>", GeneralManager.GetGlobalResourceObject("Caption", "Approver", GeneralManager.GetCultureCode))
    strEmailMessage = strEmailMessage.Replace("<UserName>", rObjDelegation.Delegatee_Name)
    strEmailMessage = strEmailMessage.Replace("<RequesterName>", rObjDelegation.Approver_Name)
    strEmailMessage = strEmailMessage.Replace("<FromDate>", rObjDelegation.Delegate_Period_From)
    strEmailMessage = strEmailMessage.Replace("<ToDate>", rObjDelegation.Delegate_Period_To)
    strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)

    If strEmailRecepient <> "" Then GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeDelegation, rObjDelegation.Approver_Name)

    '--- end of Email  to limited admin

    Return objMessage
  End Function


  Public Shared Function DeleteApproverDelegation(ByVal rObjApproval As Approval) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs user deletion.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objMessage As MessageObject = Nothing
    Dim objApproval As List(Of Approval) = Nothing
    Try
      rObjApproval.Created_By = GeneralManager.GetCurrentUserID
      rObjApproval.LastModified_By = GeneralManager.GetCurrentUserID

      objMessage = New MessageObject()
      objApproval = ApprovalDB.GetDelegationByCriteria(rObjApproval, objMessage)

      Call ApprovalDB.DeleteApproverDelegation(rObjApproval, objMessage)

      Return objMessage
    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function SendEmailStopDelegation(ByVal rObjDelegation As Approval) As MessageObject

    '---- This function send out cancellation of delegation for Approver

    Dim strEmailFrom As String = ""
    Dim strEmailRecepient As String = ""
    Dim strEmailSubject As String = ""
    Dim strEmailMessage As String = ""
    Dim strDomainURL As String = ""
    Dim strEmailCC As String = ""

    Dim objMessage As MessageObject = New MessageObject
    strEmailFrom = GeneralManager.GetEmailAddress
    '--- Get the recepient
    Dim objDelegatee As User = Nothing
    objDelegatee = UserManager.GetUser(rObjDelegation.Delegatee_ID, objMessage)
    If objMessage.MsgCode <> "" Then Return objMessage

    strEmailRecepient = objDelegatee.Email
    strEmailCC = ""

    '--- Get the subject
    strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailStopDelegationSubject")
    '--- Get the content of the Email template.
    strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailStopDelegationMessage")

    'strDomainURL = "http://" & HttpContext.Current.Request.ServerVariables("SERVER_NAME") & HttpContext.Current.Request.ServerVariables("URL").Replace("EmployeeEntry.aspx", "login.aspx")
    strDomainURL = GeneralManager.GetAbsoluteUrl("~/Login.aspx")

    'Replace the following with actual values
    strEmailSubject = strEmailSubject.Replace("<DelegationType>", IIf(GeneralManager.GetCultureCode.ToLower() = GeneralManager.GetENLanguage().ToLower(), GeneralManager.GetGlobalResourceObject("Caption", "Approver", GeneralManager.GetENLanguage), GeneralManager.GetGlobalResourceObject("Caption", "Approver", GeneralManager.GetCultureCode)))
    strEmailMessage = strEmailMessage.Replace("<DelegationType>", GeneralManager.GetGlobalResourceObject("Caption", "Approver", GeneralManager.GetENLanguage).ToLower())
    strEmailMessage = strEmailMessage.Replace("<DelegationType2>", GeneralManager.GetGlobalResourceObject("Caption", "Approver", GeneralManager.GetCultureCode))
    strEmailMessage = strEmailMessage.Replace("<UserName>", rObjDelegation.Delegatee_Name)
    strEmailMessage = strEmailMessage.Replace("<RequesterName>", rObjDelegation.Approver_Name)
    strEmailMessage = strEmailMessage.Replace("<FromDate>", rObjDelegation.Delegate_Period_From)
    strEmailMessage = strEmailMessage.Replace("<ToDate>", rObjDelegation.Delegate_Period_To)
    strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)

    If strEmailRecepient <> "" Then GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeDelegation, rObjDelegation.Approver_Name)

    '--- end of Email  to limited admin

    Return objMessage
  End Function
  Public Shared Function SendEmailItemApprovalMessageToGroup(ByVal rStrGroup As String, ByVal rStrRequestSysNo As String, ByVal rStrEmpID As String,
                                                             ByVal rStrEmpName As String, Optional ByVal rStrEmailPrefix As String = "") As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs send item approval email to HOD.                        ---
    '-----------------------------------------------------------------------------------------

    Dim objMessage As MessageObject = Nothing

    Dim strEmailFrom As String
    Dim strEmailRecepient As String = ""
    Dim strEmailSubject As String
    Dim strEmailMessage As String
    Dim strEmailCC As String = ""
    Dim strApproverName As String = ""
    Dim strDomainURL As String = ""
    Dim strEmpID As String = ""
    Dim strRequestRefNo As String = ""
    Dim objItemRequest As RequestItem = New RequestItem
    Dim lstTopMgmt As List(Of User) = New List(Of User)
    Dim strRequesterName As String = ""
    Try
      objMessage = New MessageObject()

      objItemRequest = RequestItemManager.GetRequestItem(rStrRequestSysNo, objMessage)
      Dim objRequester As Employee = EmployeeManager.GetEmployee(objItemRequest.Request_By, objMessage)
      strRequesterName = objItemRequest.Requester_ByName
      If objItemRequest.OnBehalf_By <> "" Then
        Dim objOnBehalfUser As User = UserManager.GetUser(objItemRequest.OnBehalf_By, objMessage)
        strRequesterName = objOnBehalfUser.User_Name
      End If

      If (rStrGroup = GeneralManager.GetManagementDepartment Or rStrGroup = "MGMO") Then
        lstTopMgmt = ApprovalManager.GetTopManagementApprovers(objItemRequest.Request_SysNo, objMessage)

      ElseIf rStrGroup = GeneralManager.GetItemProviderCorporateSecretaryCode Then
        lstTopMgmt = UserManager.GetUsersByUserGroup(GeneralManager.GetGroupItemReviewerCS, objMessage, "", "A")

        Dim BankTokenRequestType = ItemBankTokenManager.GetRequestItemBankTokenType(rStrRequestSysNo, objMessage)

        If (BankTokenRequestType = "Non-Payroll") Then

          For Each objTopMgmt In lstTopMgmt.ToList
            Dim objGroupBTNPayroll As User = UserManager.GetUserGroup(objTopMgmt.User_ID, GeneralManager.GetGroupBTNonePayroll, objMessage)
            If (objGroupBTNPayroll Is Nothing) Then
              lstTopMgmt.Remove(objTopMgmt)
            End If
          Next


        ElseIf (BankTokenRequestType = "Payroll") Then

          For Each objTopMgmt In lstTopMgmt.ToList
            Dim objGroupBTPayroll As User = UserManager.GetUserGroup(objTopMgmt.User_ID, GeneralManager.GetGroupBTPayroll, objMessage)
            If (objGroupBTPayroll Is Nothing) Then
              lstTopMgmt.Remove(objTopMgmt)
            End If
          Next

        End If

      End If

      For Each objTopMgmt In lstTopMgmt
        Dim objUser As User = New User
        objUser = UserManager.GetUser(objTopMgmt.User_ID, objMessage)
        If strEmailRecepient = "" Then
          strEmailRecepient = objUser.Email.Trim
        Else
          strEmailRecepient = strEmailRecepient & ";" & objUser.Email.Trim
        End If
        strApproverName = objUser.User_Name

        Try
          If (rStrGroup = GeneralManager.GetManagementDepartment Or rStrGroup = "MGMO") Then
            Dim lstCC As New List(Of String)

            Dim lstDelegation As List(Of Approval) = ApprovalManager.GetActiveDelegations(objUser.User_ID, objMessage)
            If lstDelegation.Count > 0 Then
              lstCC.AddRange((From obj In lstDelegation Select obj.Delegatee_Email).ToList())
              strEmailCC = String.Join(";", lstCC)
            End If
          End If
        Catch ex As Exception

        End Try


      Next


      '--- Send email request for approval to the approver
      '--- Get the from
      strEmailFrom = GeneralManager.GetEmailAddress


      '--- Get the subject
      strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailItemApprovalSubject")



      'strDomainURL = "http://" & HttpContext.Current.Request.ServerVariables("SERVER_NAME") & HttpContext.Current.Request.ServerVariables("URL").Remove(HttpContext.Current.Request.ServerVariables("URL").LastIndexOf("/") + 1) & "login.aspx"
      strDomainURL = GeneralManager.GetAbsoluteUrl("~/ApprovalBrowse.aspx")

      'Replace the following with actual values 
      strEmailSubject = strEmailSubject.Replace("<UserID>", objItemRequest.Employee_ID)
      strEmailSubject = strEmailSubject.Replace("<UserName>", objItemRequest.Employee_Name)

      '--- Get the content of the Email template.
      If GeneralManager.GetApplyEPS Then
        strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailItemApprovalMessage_EPS")
        Dim objUAMRequest As New UAMRequestParameter
        With objUAMRequest
          .EmpID = objItemRequest.Employee_ID
          .EmpName = objItemRequest.Employee_Name
          .RequestNo = objItemRequest.Request_SysNo
          .RequestStatus = objItemRequest.Request_Status
          .RequestForm = objItemRequest.Request_RefNo
          .RequestCategory = objItemRequest.Request_Category
          .RequesterName = strRequesterName
        End With

        EPSManager.SetEPSEmailLink(strEmailMessage, rStrEmailPrefix, strEmailSubject, objUAMRequest, objMessage)
      Else
        strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailItemApprovalMessage")
      End If

      strEmailMessage = strEmailMessage.Replace("<Approver>", strApproverName)
      strEmailMessage = strEmailMessage.Replace("<UserID>", objItemRequest.Employee_ID)
      strEmailMessage = strEmailMessage.Replace("<UserName>", objItemRequest.Employee_Name)
      strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)
      strEmailMessage = strEmailMessage.Replace("<RequestRefNo>", objItemRequest.Request_RefNo)
      strEmailMessage = strEmailMessage.Replace("<ItemType>", GeneralManager.GetGlobalResourceObject("Caption", objItemRequest.Request_Category, GeneralManager.GetENLanguage))
      strEmailMessage = strEmailMessage.Replace("<ItemType2>", GeneralManager.GetGlobalResourceObject("Caption", objItemRequest.Request_Category))
      strEmailMessage = strEmailMessage.Replace("<RequesterName>", strRequesterName)



      'fransisca
      Dim objApproval As Approval = Nothing
      objApproval = GetRequestForm(rStrRequestSysNo, objMessage)
      If objApproval IsNot Nothing Then
        objMessage = GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecepient, "",
                                               strEmailCC, strEmailSubject, strEmailMessage,
                                               objApproval.File_Content, objApproval.File_Name, objApproval.Content_Type,
                                               GeneralManager.GetTransTypeRequest, objItemRequest.Request_RefNo, rStrEmailPrefix)
      Else
        objMessage = GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "",
                                 strEmailCC, strEmailSubject, strEmailMessage,
                                 GeneralManager.GetTransTypeRequest, objItemRequest.Request_RefNo, rStrEmailPrefix)
      End If
      Return objMessage
    Catch ex As Exception
      objMessage.MsgCode = "SendingEmail"
      objMessage.MsgType = "E"
      Return objMessage
      Throw
    End Try

  End Function


  Public Shared Function SendEmailItemApprovalMessageToHOD(ByVal rStrRequestSysNo As String, ByVal rStrEmpID As String, ByVal rStrEmpName As String, Optional ByVal rStrEmailPrefix As String = "") As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs send item approval email to HOD.                        ---
    '-----------------------------------------------------------------------------------------

    Dim objMessage As MessageObject = Nothing
    Dim objHODUser As User
    Dim strEmailFrom As String
    Dim strEmailRecepient As String = ""
    Dim strEmailSubject As String
    Dim strEmailMessage As String
    Dim strEmailCC As String = ""
    Dim strApproverName As String = ""
    Dim strDomainURL As String = ""
    Dim strEmpID As String = ""
    Dim strRequestRefNo As String = ""
    Dim strRequesterID As String = ""
    Dim strRequesterEmail As String = ""
    Dim strRequesterName As String = ""
    Dim strRequesterHOD As String = ""
    Dim blnRequesterItemProvider As Boolean = False

    Try
      objMessage = New MessageObject()

      Dim objRequestItem As RequestItem = RequestItemManager.GetRequestItem(rStrRequestSysNo, objMessage)
      If objRequestItem IsNot Nothing Then strRequestRefNo = objRequestItem.Request_RefNo

      '--- get Requester
      Dim objRequester As Employee = Nothing
      If Not String.IsNullOrEmpty(objRequestItem.OnBehalf_By) Then
        blnRequesterItemProvider = True
        strRequesterID = objRequestItem.OnBehalf_By
      Else
        strRequesterID = objRequestItem.Request_By
      End If
      objRequester = EmployeeManager.GetEmployee(strRequesterID, objMessage)
      If objRequester IsNot Nothing Then
        strRequesterName = objRequester.Employee_Name
        strRequesterHOD = objRequester.HOD_ID
        'TOCHECK: 2017.12.27 Fixing on Employee email
        'strRequesterEmail = objRequester.Employee_Email
        strRequesterEmail = EmployeeManager.GetEmployeeEmailRecipients(objRequester.Employee_ID, objMessage)
      Else
        Dim objRequesterUser = UserManager.GetUser(strRequesterID, objMessage)
        strRequesterName = objRequesterUser.User_Name
        strRequesterEmail = objRequesterUser.Email
      End If

      '--- get HOD
      Dim objEmployee As Employee = EmployeeManager.GetEmployee(objRequestItem.Employee_ID, objMessage)
      If blnRequesterItemProvider Then
        objHODUser = UserManager.GetUser(objEmployee.HOD_ID, objMessage)
      Else
        objHODUser = UserManager.GetUser(strRequesterHOD, objMessage)
      End If

      strEmailFrom = GeneralManager.GetEmailAddress
      '--- Get the recepient
      If objHODUser IsNot Nothing Then
        strEmailRecepient = objHODUser.Email
        strApproverName = objHODUser.User_Name
      End If

      Dim lstObjApproval As List(Of Approval) = GetActiveDelegations(objHODUser.User_ID, objMessage)
      Dim i As Integer
      For i = 0 To lstObjApproval.Count - 1
        Dim objUser As User = UserManager.GetUser(lstObjApproval(i).Delegatee_ID, objMessage)
        If strEmailCC = "" Then
          strEmailCC = objUser.Email.Trim
        Else
          strEmailCC = strEmailCC & ";" & objUser.Email.Trim
        End If
      Next

      '--- Get the subject
      strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailItemApprovalSubject")



      strDomainURL = GeneralManager.GetAbsoluteUrl("~/ApprovalBrowse.aspx")

      'Replace the following with actual values
      strEmailSubject = strEmailSubject.Replace("<UserID>", rStrEmpID)
      strEmailSubject = strEmailSubject.Replace("<UserName>", rStrEmpName)
      strEmailSubject = strEmailSubject.Replace("<App>", "On-Boarding Form")

      '--- Get the content of the Email template.
      If GeneralManager.GetApplyEPS Then
        strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailItemApprovalMessage_EPS")
        Dim objUAMRequest As New UAMRequestParameter
        With objUAMRequest
          .EmpID = rStrEmpID
          .EmpName = rStrEmpName
          .RequestNo = rStrRequestSysNo
          .RequestStatus = objRequestItem.Request_Status
          .RequestForm = strRequestRefNo
          .RequestCategory = objRequestItem.Request_Category
          .RequesterName = strRequesterName
        End With
        EPSManager.SetEPSEmailLink(strEmailMessage, rStrEmailPrefix, strEmailSubject, objUAMRequest, objMessage)
      Else
        strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailItemApprovalMessage")
      End If

      strEmailMessage = strEmailMessage.Replace("<Approver>", strApproverName)
      strEmailMessage = strEmailMessage.Replace("<App>", "On-Boarding Form")
      strEmailMessage = strEmailMessage.Replace("<UserID>", rStrEmpID)
      strEmailMessage = strEmailMessage.Replace("<UserName>", rStrEmpName)
      strEmailMessage = strEmailMessage.Replace("<RequestRefNo>", strRequestRefNo)
      strEmailMessage = strEmailMessage.Replace("<RequesterName>", strRequesterName)
      strEmailMessage = strEmailMessage.Replace("<ItemType>", GeneralManager.GetGlobalResourceObject("Caption", objRequestItem.Request_Category, GeneralManager.GetENLanguage))
      strEmailMessage = strEmailMessage.Replace("<ItemType2>", GeneralManager.GetGlobalResourceObject("Caption", objRequestItem.Request_Category))
      strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)

      'fransisca
      Dim objApproval As Approval = Nothing
      objApproval = GetRequestForm(rStrRequestSysNo, objMessage)
      If objApproval IsNot Nothing Then
        objMessage = GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecepient, "",
                                                            strEmailCC, strEmailSubject, strEmailMessage,
                                                            objApproval.File_Content, objApproval.File_Name, objApproval.Content_Type,
                                                            GeneralManager.GetTransTypeRequest, strRequestRefNo, rStrEmailPrefix)
      Else
        objMessage = GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "",
                                              strEmailCC, strEmailSubject, strEmailMessage,
                                              GeneralManager.GetTransTypeRequest, strRequestRefNo, rStrEmailPrefix)
      End If
      Return objMessage
    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function


  Public Shared Function SendEmailItemReviewToItemProvider(ByVal rStrRequestSysNo As String, ByVal rStrEmpID As String, ByVal rStrEmpName As String) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs send item approval email to HOD.                        ---
    '-----------------------------------------------------------------------------------------

    Dim objMessage As MessageObject = Nothing
    Dim objHODUser As User
    Dim strEmailFrom As String
    Dim strEmailRecepient As String = ""
    Dim strEmailSubject As String
    Dim strEmailMessage As String
    Dim strEmailCC As String = ""
    Dim strApproverName As String = ""
    Dim strDomainURL As String = ""
    Dim strEmpID As String = ""
    Dim strRequestRefNo As String = ""
    Try
      objMessage = New MessageObject()

      Dim objRequester As Employee = EmployeeManager.GetEmployee(RequestItemManager.GetRequestItem(rStrRequestSysNo, objMessage).Created_By, objMessage)

      strEmailFrom = GeneralManager.GetEmailAddress
      '--- Get the recepient
      objHODUser = UserManager.GetUser(objRequester.HOD_ID, objMessage)
      If objHODUser IsNot Nothing Then
        strEmailRecepient = objHODUser.Email
        strApproverName = objHODUser.User_Name
      End If

      Dim lstObjApproval As List(Of Approval) = GetActiveDelegations(objRequester.HOD_ID, objMessage)
      Dim i As Integer
      For i = 0 To lstObjApproval.Count - 1
        Dim objUser As User = UserManager.GetUser(lstObjApproval(i).Delegatee_ID, objMessage)
        If strEmailCC = "" Then
          strEmailCC = objUser.Email.Trim
        Else
          strEmailCC = strEmailCC & ";" & objUser.Email.Trim
        End If
      Next
      '--- Get the subject
      strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailItemApprovalSubject")
      '--- Get the content of the Email template.
      strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailItemApprovalMessage")

      strDomainURL = GeneralManager.GetAbsoluteUrl("~/ApprovalBrowse.aspx")

      'Replace the following with actual values
      strEmailSubject = strEmailSubject.Replace("<UserID>", rStrEmpID)
      strEmailSubject = strEmailSubject.Replace("<UserName>", rStrEmpName)
      strEmailSubject = strEmailSubject.Replace("<App>", "On-Boarding Form")

      Dim objRequestItem As RequestItem = New RequestItem
      objRequestItem = RequestItemManager.GetRequestItem(rStrRequestSysNo, objMessage)
      If objRequestItem IsNot Nothing Then strRequestRefNo = objRequestItem.Request_RefNo

      strEmailMessage = strEmailMessage.Replace("<Approver>", strApproverName)
      strEmailMessage = strEmailMessage.Replace("<App>", "On-Boarding Form")
      strEmailMessage = strEmailMessage.Replace("<UserID>", rStrEmpID)
      strEmailMessage = strEmailMessage.Replace("<UserName>", rStrEmpName)
      strEmailMessage = strEmailMessage.Replace("<RequestRefNo>", strRequestRefNo)
      strEmailMessage = strEmailMessage.Replace("<RequesterName>", objRequester.Employee_Name)
      strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)
      strEmailMessage = strEmailMessage.Replace("<EPS>", String.Empty)
      'fransisca
      Dim objApproval As Approval = Nothing
      objApproval = GetRequestForm(rStrRequestSysNo, objMessage)
      If objApproval IsNot Nothing Then
        GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage, objApproval.File_Content, objApproval.File_Name, objApproval.Content_Type, GeneralManager.GetTransTypeRequest, strRequestRefNo)
      Else
        GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeRequest, strRequestRefNo)
      End If



      Return objMessage
    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function SendEmailBankAccountRequestConfirmation(ByVal rStrEmpID As String, ByRef rStrTransSysNo As String, ByRef rObjMessage As MessageObject, Optional ByVal rStrEmailPrefix As String = "") As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs send Bank Account Request Confirmation to Employee            ---
    '-----------------------------------------------------------------------------------------

    Dim objMessage As MessageObject = Nothing

    Dim strEmailFrom As String
    Dim strEmailRecepient As String = ""
    Dim strEmailSubject As String
    Dim strEmailMessage As String
    Dim strEmailCC As String = ""
    Dim strApproverName As String = ""
    Dim strDomainURL As String = ""
    Dim strEmpID As String = ""
    Dim strRequestRefNo As String = ""
    Dim objItemRequest As RequestItem = New RequestItem
    Dim lstTopMgmt As List(Of User) = New List(Of User)
    Dim objEmailHistory As Email = Nothing
    Try
      objMessage = New MessageObject()

      objEmailHistory = EmailDB.GetLastEmailHistoryByrStrTransSysNo(GeneralManager.GetCurrentCompanyCode(), rStrTransSysNo, objMessage)
      If Not (objEmailHistory Is Nothing) Then
        objMessage = GeneralManager.SendEmailFromHistory(GeneralManager.GetEmailAddress, rStrTransSysNo, objEmailHistory, rStrEmailPrefix)
        Return objMessage
      End If


      Dim objUser As Employee = New Employee
      objUser = EmployeeManager.GetEmployee(rStrEmpID, objMessage)

      If (objUser.Employee_ID Is Nothing) Then
        Return objMessage
      End If

      Dim lstEmail = EmployeeManager.GetEmployeeEmails(rStrEmpID, objMessage, "")
      If lstEmail.Count > 0 Then
        strEmailRecepient = lstEmail.Item(0).Email.Trim
      Else
        Return objMessage
      End If

      '--- Get the from
      strEmailFrom = GeneralManager.GetEmailAddress

      '--- Get the subject
      strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailBankAccountConfirmationSubject")

      '--- Get the content of the Email template.

      strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailBankAccountConfirmationMessage")
      Dim strBankAccountDetail = GeneralManager.GetGlobalResourceObject("Message", "EmailBankAccountDetailMessage")

      strEmailMessage = strEmailMessage.Replace("<BankAccountDetail>", strBankAccountDetail)

      'Replace the following with actual values 
      strEmailSubject = strEmailSubject.Replace("<UserID>", objUser.Employee_ID)
      strEmailSubject = strEmailSubject.Replace("<UserName>", objUser.Employee_Name)

      If GeneralManager.GetApplyEPS Then

        Dim objUAMRequest As New UAMRequestParameter
        With objUAMRequest
          .EmpID = rStrEmpID
          .EmpName = objUser.Employee_Name
          .RequestNo = "BAC-" + rStrEmpID
          .RequestStatus = objUser.BankAccount_Status
          .RequestForm = rStrEmpID
          .RequestCategory = "BankAccountConfirmation"
          .RequesterName = "System"
        End With

        EPSManager.SetEPSEmailLink_BankAccountConfirmation(strEmailMessage, rStrEmailPrefix, strEmailSubject, 7, objUAMRequest, rStrTransSysNo, objMessage)
        strEmailMessage = strEmailMessage.Replace("Click here to Approve request", "Click to send CONFIRM email")
        strEmailMessage = strEmailMessage.Replace("Click here to Reject request", "Click to send REJECT email")
      Else
        strEmailMessage = strEmailMessage.Replace("Please respond To this email", "Please respond To HR")
      End If

      strEmailMessage = strEmailMessage.Replace("<UserID>", objUser.Employee_ID)
      strEmailMessage = strEmailMessage.Replace("<UserName>", objUser.Employee_Name)

      strEmailMessage = EmployeeManager.genEmailBankAccountDetailMessage_BankDetail(objUser, strEmailMessage, objMessage)

      'strEmailMessage = strEmailMessage.Replace("<Bank_Account_Name>", objUser.Bank_Account_Name)
      'strEmailMessage = strEmailMessage.Replace("<Bank_Name>", objUser.Bank_Account_BankName + " (" + objUser.Bank_Account_BankCode + ")")
      'strEmailMessage = strEmailMessage.Replace("<Branch_Name>", objUser.Bank_Account_BranchName + " (" + objUser.Bank_Account_BranchCode + ")")
      'strEmailMessage = strEmailMessage.Replace("<Bank_Account_No>", objUser.Bank_Account_No)


      objMessage = GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "",
                           strEmailCC, strEmailSubject, strEmailMessage,
                           GeneralManager.GetTransTypeRequest, rStrTransSysNo, rStrEmailPrefix)

      Return objMessage
    Catch ex As Exception
      objMessage.MsgCode = "SendingEmail"
      objMessage.MsgType = "E"
      Return objMessage
      Throw
    End Try

  End Function



#End Region

#Region "Public Methods (Request Action)"

  Public Shared Function GetRequestActions(ByVal rStrRequestID As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of Approval)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Server browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim lstApproval As List(Of Approval) = New List(Of Approval)

    Try

      rObjMessage = New MessageObject()
      lstApproval = GetRequestActions(rStrRequestID, GeneralManager.GetConnectionString, rObjMessage, rStrSort)
      Return lstApproval

    Catch ex As Exception
      Return lstApproval
      Throw
    End Try

  End Function

  Public Shared Function GetRequestActions(ByVal rStrRequestID As String, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of Approval)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Server browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim lstApproval As List(Of Approval) = New List(Of Approval)

    Try

      rObjMessage = New MessageObject()
      lstApproval = ApprovalDB.GetRequestActions(GeneralManager.GetCurrentCompanyCode, rStrRequestID, rStrConnString, rObjMessage, rStrSort)
      Return lstApproval

    Catch ex As Exception
      Return lstApproval
      Throw
    End Try

  End Function


  Public Shared Function GetRequestStatusFlow(ByVal rStrRequestCategory As String, ByVal rStrCultureCode As String, ByRef rObjMessage As MessageObject) As List(Of Approval)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Server browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim lstApproval As List(Of Approval) = New List(Of Approval)

    Try

      rObjMessage = New MessageObject()
      lstApproval = GetRequestStatusFlow(rStrRequestCategory, rStrCultureCode, GeneralManager.GetConnectionString, rObjMessage)
      Return lstApproval

    Catch ex As Exception
      Return lstApproval
      Throw
    End Try

  End Function

  Public Shared Function GetRequestStatusFlow(ByVal rStrRequestCategory As String, ByVal rStrCultureCode As String, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject) As List(Of Approval)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Server browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim lstApproval As List(Of Approval) = New List(Of Approval)

    Try

      rObjMessage = New MessageObject()
      lstApproval = ApprovalDB.GetRequestStatusFlow(GeneralManager.GetCurrentCompanyCode, rStrRequestCategory, rStrCultureCode, rStrConnString, rObjMessage)
      Return lstApproval

    Catch ex As Exception
      Return lstApproval
      Throw
    End Try

  End Function

  Public Shared Function GetRequestStatusFlowWithDetails(rStrRequestCategory As String, rStrRequestSysNo As String, rStrCultureCode As String, Optional ByVal rStrConnString As String = "") As List(Of Approval)
    Dim objMessage As MessageObject = New MessageObject
    Dim strCurrentStatus As String = ""
    Dim strConnString As String = IIf(rStrConnString = "", GeneralManager.GetConnectionString, rStrConnString)
    Dim lstFlow As List(Of Approval) = ApprovalManager.GetRequestStatusFlow(rStrRequestCategory, rStrCultureCode, strConnString, objMessage)
    Dim lstAction As List(Of Approval) = ApprovalManager.GetRequestActions(rStrRequestSysNo, strConnString, objMessage, "")
    Dim lstItemProvider As List(Of RequestItem) = New List(Of RequestItem)
    Dim blnShowTopManagement As Boolean = False
    Dim blnAppOwner As Boolean = False
    Dim blnSystemRequest As Boolean = False
    Dim strEmployeeID As String = ""
    Dim strRequestBy As String = ""
    Dim objRequestItem As RequestItem = RequestItemManager.GetRequestItem(rStrRequestSysNo, objMessage)
    Dim lstBanktoken As List(Of RequestItem)

    For Each objFlow In lstFlow

      If (objFlow.Status_Desc.ToLower.Contains("secretary")) Then
        objFlow.Status_Desc = "BankToken Admin Approval"

      ElseIf (objFlow.Status_Desc.ToLower.Contains("management")) Then
        If (rStrRequestCategory.ToUpper() = "ITEM") Then
          objFlow.Status_Desc = "IT Approval"
        Else
          objFlow.Status_Desc = "Management Approval"

        End If

      End If
    Next




    If objRequestItem IsNot Nothing Then
      strRequestBy = objRequestItem.Request_By
      strEmployeeID = objRequestItem.Employee_ID
    End If

    If rStrRequestCategory.ToUpper = "ITEM" Then
      '--- Item Request
      lstItemProvider = ItemProviderReviewManager.GetItemProviderList(rStrRequestSysNo, rStrCultureCode, objMessage)
      strCurrentStatus = objRequestItem.Request_Status
      'For i = 0 To lstFlow.Count - 1
      '  If objRequestItem.Request_Status = lstFlow(i).Status Then
      '    lstFlow(i).Action = "CURRENT"
      '    Exit For
      '  End If
      'Next
      Dim currentRow = lstFlow.Where(Function(a) a.Status = objRequestItem.Request_Status).FirstOrDefault()
      If currentRow IsNot Nothing Then currentRow.Action = "CURRENT"

      blnShowTopManagement = RequestItemManager.CheckRequiredTopManagementApproval(rStrRequestSysNo, objMessage)
      If blnShowTopManagement = False Then
        lstFlow.RemoveAll(Function(a) a.Status = GeneralManager.GetRequestStatusPendingTopManagementApproval)
      End If
    ElseIf rStrRequestCategory.ToUpper.StartsWith("ITEM_") Then
      If objRequestItem IsNot Nothing Then strCurrentStatus = objRequestItem.Request_Status
      Dim currentRow = lstFlow.Where(Function(a) a.Status = objRequestItem.Request_Status).FirstOrDefault()
      If currentRow IsNot Nothing Then currentRow.Action = "CURRENT"
      If objRequestItem.OnBehalf_By <> "" Then strRequestBy = objRequestItem.OnBehalf_By


      lstBanktoken = RequestItemDB.GetBankTokenRequestDetails(GeneralManager.GetCurrentCompanyCode, rStrRequestSysNo, "", objMessage)
      Dim objBanktoken = lstBanktoken.Where(Function(a) a.BankToken_AccessRight_Code = GeneralManager.GetBankTokenAccessAdministrator Or a.BankToken_AccessRight_Code = GeneralManager.GetBankTokenAccessApprover).FirstOrDefault()

      If objBanktoken IsNot Nothing Then
        'If UserManager.GetUserGroup(strRequestBy, GeneralManager.GetGroupItemProviderCS, objMessage) IsNot Nothing Or _
        '   UserManager.GetUserGroup(strRequestBy, GeneralManager.GetGroupLimitedAdmin, objMessage) IsNot Nothing Or _
        '   UserManager.GetUserGroup(strRequestBy, GeneralManager.GetGroupAllModules, objMessage) IsNot Nothing Then

        lstFlow.RemoveAll(Function(a) a.Status = GeneralManager.GetRequestStatusPendingHODApproval Or a.Status = GeneralManager.GetRequestStatusPendingCorpSecApproval)
      Else
        lstFlow.RemoveAll(Function(a) a.Status = GeneralManager.GetRequestStatusPendingTopManagementApproval)
      End If
    Else
      '--- System Request
      blnSystemRequest = True
      If rStrRequestSysNo = "" Then
        Return lstFlow
      End If
      Dim objRequestSystem As SystemAccess = SystemAccessManager.GetRequest(rStrRequestSysNo, strConnString, objMessage)
      If objRequestSystem IsNot Nothing Then

        If String.IsNullOrEmpty(objRequestSystem.Approver2_By) Then
          lstFlow.RemoveAll(Function(a) a.Status = GeneralManager.GetRequestStatusPendingAccountApproval)
        End If

        Dim objServer As SystemAccess = SystemAccessManager.GetServer(objRequestSystem.System_Code, strConnString, objMessage)
        blnAppOwner = String.Compare(objServer.Approver1_By, objRequestSystem.Request_By, True) = 0

        strEmployeeID = objRequestSystem.Employee_ID
        strRequestBy = objRequestSystem.Request_By
        strCurrentStatus = objRequestSystem.Request_Status
        'For i = 0 To lstFlow.Count - 1
        '  If objRequestSystem.Request_Status = lstFlow(i).Status Then
        '    lstFlow(i).Action = "CURRENT"
        '    Exit For
        '  End If
        'Next
        Dim currentRow = lstFlow.Where(Function(a) a.Status = objRequestSystem.Request_Status).FirstOrDefault()
        If currentRow IsNot Nothing Then currentRow.Action = "CURRENT"

      End If
    End If

    '--- skip HOD, Top Management,Corp. Sec. approvals for both Item,System requests
    Dim blnRequesterTopMgmt As Boolean = RequestItemManager.CheckTopMgmtGroup(strEmployeeID, strRequestBy)
    If blnRequesterTopMgmt Then
      If blnSystemRequest Then
        If blnAppOwner Then
          lstFlow.RemoveAll(Function(a) a.Status = GeneralManager.GetRequestStatusPendingHODApproval Or
                              a.Status = GeneralManager.GetRequestStatusPendingAccountApproval Or
                              a.Status = GeneralManager.GetRequestStatusPendingApplicationOwnerApproval)
        Else
          lstFlow.RemoveAll(Function(a) a.Status = GeneralManager.GetRequestStatusPendingHODApproval)
        End If
      Else
        lstFlow.RemoveAll(Function(a) a.Status = GeneralManager.GetRequestStatusPendingHODApproval Or
                              a.Status = GeneralManager.GetRequestStatusPendingTopManagementApproval Or
                              a.Status = GeneralManager.GetRequestStatusPendingCorpSecApproval)
      End If
    End If

    For Each objAction In lstAction
      For i = 0 To lstFlow.Count - 1
        If objAction.Unikey > 1 Then Continue For
        If objAction.Previous_Status = GeneralManager.GetRequestStatusRejected Then objAction.Previous_Status = GeneralManager.GetRequestStatusNew
        If objAction.Previous_Status = lstFlow(i).Status Then
          lstFlow(i).Action_By = objAction.Action_By
          lstFlow(i).Action_ByName = objAction.Action_ByName
          lstFlow(i).Action_Date = objAction.Action_Date
          lstFlow(i).Action_Remarks = objAction.Action_Remarks
          If objAction.Next_Status = GeneralManager.GetRequestStatusRejected Then
            lstFlow(i).Next_Status = GeneralManager.GetGlobalResourceObject("Caption", "Rejected", rStrCultureCode)
          ElseIf objAction.Next_Status = GeneralManager.GetRequestStatusCancelled Then
            lstFlow(i).Next_Status = GeneralManager.GetGlobalResourceObject("Caption", "Cancelled", rStrCultureCode)
          ElseIf objAction.Next_Status = GeneralManager.GetRequestStatusNew Then
            'Draft request, not show actionby
            lstFlow(i).Next_Status = lstFlow(i).Previous_Status
            lstFlow(i).Action_By = ""
            lstFlow(i).Action_ByName = ""
            lstFlow(i).Action_Date = ""
            lstFlow(i).Action_Remarks = ""
          End If

        ElseIf objAction.Action_Description <> Resources.Caption.HandoverDeleted And objAction.Previous_Status = GeneralManager.GetRequestStatusPendingHODApproval And
              (objAction.Next_Status = GeneralManager.GetRequestStatusPendingHandover Or objAction.Next_Status = GeneralManager.GetRequestStatusPendingEffectiveDate) Then
          If lstFlow(i).Status = GeneralManager.GetRequestStatusPendingTopManagementApproval Or
            lstFlow(i).Status = GeneralManager.GetRequestStatusPendingApplicationOwnerApproval Or
            lstFlow(i).Status = GeneralManager.GetRequestStatusPendingAccountApproval Then
            lstFlow(i).Action_By = objAction.Action_By
            lstFlow(i).Action_ByName = objAction.Action_ByName
            lstFlow(i).Action_Date = objAction.Action_Date
            lstFlow(i).Action_Remarks = objAction.Action_Remarks
          End If
        ElseIf objAction.Action_Description <> Resources.Caption.HandoverDeleted And objAction.Previous_Status = GeneralManager.GetRequestStatusPendingHODApproval And
               (objAction.Next_Status = GeneralManager.GetRequestStatusPendingApplicationOwnerApproval) Then
          If lstFlow(i).Status = GeneralManager.GetRequestStatusPendingAccountApproval Then
            lstFlow(i).Action_By = objAction.Action_By
            lstFlow(i).Action_ByName = objAction.Action_ByName
            lstFlow(i).Action_Date = objAction.Action_Date
            lstFlow(i).Action_Remarks = objAction.Action_Remarks
          End If

        ElseIf objAction.Action_Description <> Resources.Caption.HandoverDeleted And objAction.Previous_Status = GeneralManager.GetRequestStatusPendingAccountApproval And
               (objAction.Next_Status = GeneralManager.GetRequestStatusPendingHandover Or objAction.Next_Status = GeneralManager.GetRequestStatusPendingEffectiveDate) Then
          If lstFlow(i).Status = GeneralManager.GetRequestStatusPendingApplicationOwnerApproval Then
            lstFlow(i).Action_By = objAction.Action_By
            lstFlow(i).Action_ByName = objAction.Action_ByName
            lstFlow(i).Action_Date = objAction.Action_Date
            lstFlow(i).Action_Remarks = objAction.Action_Remarks
          End If

          'cancellation 
        ElseIf objAction.Next_Status = GeneralManager.GetRequestStatusCancelled Then
          lstFlow(i).Action_By = objAction.Action_By
          lstFlow(i).Action_ByName = objAction.Action_ByName
          lstFlow(i).Action_Date = objAction.Action_Date
          lstFlow(i).Action_Remarks = objAction.Action_Remarks


        End If
        If objAction.Next_Status = GeneralManager.GetRequestStatusCompleted And lstFlow(i).Status = GeneralManager.GetRequestStatusCompleted Then
          lstFlow(i).Action_By = "DONE"
          lstFlow(i).Action_Date = "" 'objAction.Action_Date
        End If
      Next

      If objAction.Previous_Status = GeneralManager.GetRequestStatusNew And objAction.Next_Status = GeneralManager.GetRequestStatusPendingEffectiveDate And String.Compare(rStrRequestCategory, Resources.Caption.System, True) = 0 Then
        lstFlow.RemoveAll(Function(a) a.Status = GeneralManager.GetRequestStatusPendingHODApproval Or a.Status = GeneralManager.GetRequestStatusPendingApplicationOwnerApproval)
      ElseIf objAction.Previous_Status = GeneralManager.GetRequestStatusNew And objAction.Next_Status = GeneralManager.GetRequestStatusPendingHandover Then
        lstFlow.RemoveAll(Function(a) a.Status = GeneralManager.GetRequestStatusPendingHODApproval Or a.Status = GeneralManager.GetRequestStatusPendingApplicationOwnerApproval Or a.Status = GeneralManager.GetRequestStatusPendingTopManagementApproval)
        lstFlow.Where(Function(a) a.Status = GeneralManager.GetRequestStatusNew).ToList().ForEach(Function(b) b.Next_Status = GeneralManager.GetGlobalResourceObject("Caption", "AutoCreatedRequest"))
        'ElseIf (objAction.Previous_Status = GeneralManager.GetRequestStatusPendingHODApproval Or objAction.Previous_Status = GeneralManager.GetRequestStatusPendingItemProviderReview) And _
        '  strCurrentStatus = GeneralManager.GetRequestStatusCancelled Then
        '  If objAction.Previous_Status = GeneralManager.GetRequestStatusPendingHODApproval Then
        '    lstFlow.RemoveAll(Function(a) a.Status = GeneralManager.GetRequestStatusPendingHODApproval)
        '  ElseIf objAction.Previous_Status = GeneralManager.GetRequestStatusPendingItemProviderReview Then
        '    lstFlow.RemoveAll(Function(a) a.Status = GeneralManager.GetRequestStatusPendingItemProviderReview)
        '  End If
      End If

      If objRequestItem IsNot Nothing Then
        If objRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingHandover And objAction.Next_Status = GeneralManager.GetRequestStatusCompleted Then
          For i = lstFlow.Count - 1 To 0 Step -1
            If lstFlow(i).Status = GeneralManager.GetRequestStatusPendingHandover Then
              lstFlow(i).Action_By = ""
              lstFlow(i).Action_ByName = ""
              lstFlow(i).Action_Date = ""
              lstFlow(i).Action = "CURRENT"
            ElseIf lstFlow(i).Status = GeneralManager.GetRequestStatusCompleted Then
              lstFlow(i).Action_By = ""
              lstFlow(i).Action_ByName = ""
            End If
          Next
        End If
      End If

      If ((objAction.Previous_Status = GeneralManager.GetRequestStatusNew And objAction.Next_Status = GeneralManager.GetRequestStatusPendingItemProviderReview) And rStrRequestCategory.ToUpper = "ITEM") Or (objAction.Next_Status = GeneralManager.GetRequestStatusNew) Or (objAction.Previous_Status = GeneralManager.GetRequestStatusNew) Then
        Exit For
      End If

    Next

    If strCurrentStatus <> GeneralManager.GetRequestStatusCompleted And strCurrentStatus <> GeneralManager.GetRequestStatusCancelled Then
      lstFlow.RemoveAll(Function(a) a.Status = GeneralManager.GetRequestStatusCompleted)
    End If

    If strCurrentStatus <> GeneralManager.GetRequestStatusCancelled Then
      lstFlow.RemoveAll(Function(a) a.Status = GeneralManager.GetRequestStatusCancelled)
    End If
    Return lstFlow
  End Function

  Public Shared Function InsertRequestAction(ByVal rObjApproval As Approval) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Server browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim objMessage As MessageObject = New MessageObject
    Try

      objMessage = New MessageObject()
      objMessage = InsertRequestAction(rObjApproval, GeneralManager.GetConnectionString)
      Return objMessage

    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function InsertRequestAction(ByVal rObjApproval As Approval, ByVal rStrConnString As String) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs user deletion.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objMessage As MessageObject = Nothing
    Dim objApproval As List(Of Approval) = Nothing
    Try
      rObjApproval.Created_By = GeneralManager.GetCurrentUserID
      rObjApproval.LastModified_By = GeneralManager.GetCurrentUserID

      objMessage = New MessageObject()
      If rObjApproval.Action_Description.Trim <> "" Then
        Call ApprovalDB.InsertRequestAction(rObjApproval, rStrConnString, objMessage)
      End If


      Return objMessage
    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function GetRequestList(ByVal rStrRequestType As String) As DataSet

    '-------------------------------------------------------------------------------------------------
    '---  1. This section binds Customer Sales Order Item Details - Customer Quotation No Drop Down List                                                                                 
    '-------------------------------------------------------------------------------------------------

    Dim objMessage As MessageObject = Nothing
    Dim dtsThis As DataSet = Nothing

    objMessage = New MessageObject()

    dtsThis = ApprovalDB.GetRequestList(GeneralManager.GetCurrentCompanyCode, rStrRequestType, objMessage)

    Return dtsThis

  End Function

#End Region

#Region "Public Methods (Request Form)"


  Public Shared Function GetRequestForm(ByVal rStrRequestID As String, ByRef rObjMessage As MessageObject, Optional ByVal rStrFileName As String = "") As Approval
    Try

      rObjMessage = New MessageObject()
      Dim objApproval As Approval = GetRequestForm(rStrRequestID, GeneralManager.GetConnectionString, rObjMessage, rStrFileName)
      Return objApproval

    Catch ex As Exception
      Return Nothing
    End Try

  End Function

  Public Shared Function GetRequestForm(ByVal rStrRequestID As String, ByVal rStrConnString As String,
                                        ByRef rObjMessage As MessageObject, Optional ByVal rStrFileName As String = "") As Approval
    Try

      rObjMessage = New MessageObject()
      Dim objApproval As Approval = ApprovalDB.GetRequestForm(GeneralManager.GetCurrentCompanyCode, rStrRequestID, rStrConnString, rObjMessage, rStrFileName)
      Return objApproval

    Catch ex As Exception
      Return Nothing
    End Try

  End Function
  Public Shared Function InsertOrUpdateRequestForm(ByVal rObjApproval As Approval) As MessageObject

    Dim objMessage As MessageObject = Nothing
    Try


      objMessage = New MessageObject()
      objMessage = InsertOrUpdateRequestForm(rObjApproval, GeneralManager.GetConnectionString)

      Return objMessage
    Catch ex As Exception
      Return objMessage
    End Try

  End Function



  Public Shared Function InsertOrUpdateRequestForm(ByVal rObjApproval As Approval, ByVal rStrConnString As String) As MessageObject

    Dim objMessage As MessageObject = Nothing
    Try
      rObjApproval.Created_By = GeneralManager.GetCurrentUserID
      rObjApproval.LastModified_By = GeneralManager.GetCurrentUserID

      objMessage = New MessageObject()
      Call ApprovalDB.InsertOrUpdateRequestForm(rObjApproval, rStrConnString, objMessage)

      Return objMessage
    Catch ex As Exception
      Return objMessage
    End Try

  End Function

#End Region

#Region "Public Methods (Request History)"
  Public Shared Function GetRequestHistoryList(ByVal rStrRequestType As String,
                             ByVal rStrRequestByName As String, ByVal rStrRequestRefNo As String,
                             ByVal rStrDateFrom As String, ByVal rStrDateTo As String,
                             ByVal rStrEmpID As String, ByVal rStrEmpName As String,
                             ByVal rStrDescription As String, ByVal rStrRequestCategory As String,
                             ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As DataSet
    Try

      rObjMessage = New MessageObject()
      Dim objDs As DataSet = ApprovalDB.GetRequestHistoryList(GeneralManager.GetCurrentCompanyCode(), rStrRequestType,
                             rStrRequestByName, rStrRequestRefNo,
                             rStrDateFrom, rStrDateTo,
                             rStrEmpID, rStrEmpName,
                             rStrDescription, rStrRequestCategory,
                             rObjMessage, rStrSort)
      Return objDs

    Catch ex As Exception
      Return Nothing
    End Try
  End Function

  Public Shared Function GetItemProviderApplicationNameList(ByVal rStrRequestCategory As String,
                            ByRef rObjMessage As MessageObject) As DataSet
    Try

      rObjMessage = New MessageObject()
      Dim objDs As DataSet = ApprovalDB.GetItemProviderApplicationNameList(GeneralManager.GetCurrentCompanyCode(), rStrRequestCategory,
                            rObjMessage)
      Return objDs

    Catch ex As Exception
      Return Nothing
    End Try
  End Function
#End Region

#Region "Transfer Effective User"

  Public Shared Function TransferEffectiveUser(ByVal rBlnSendEmail As Boolean, ByVal rObjMessage As MessageObject, Optional ByVal rStrNow As String = "", Optional ByVal System_Code As String = "") As String
    Dim strLog As StringBuilder = New StringBuilder()
    Dim i As Integer
    'Dim j As Integer
    'Dim strEmailSubject As String
    'Dim strEmailMessage As String
    'Dim strEmailFrom As String
    'Dim strEmailRecepient As String
    'Dim strPassword As String = ""
    'Dim strDomainURL As String
    'Dim strEmailNewAccountMessage As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountMessage")
    'Dim strEmailNewAccountMessageApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountMessageApp")
    'Dim strEmailNewAccountSubject As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountSubject")
    'Dim strEmailNewAccountSubjectApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountSubjectApp")
    'Dim strEmailUserUpdateMessageApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailUserUpdateMessageApp")
    'Dim strEmailUserUpdateSubjectApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailUserUpdateSubjectApp")

    'Dim dateNow As Date

    'If IsDate(rStrNow) Then
    '  dateNow = Convert.ToDateTime(rStrNow)
    'Else
    '  dateNow = Date.Now
    'End If

    Dim lstSystemAccess As List(Of SystemAccess) = New List(Of SystemAccess)
    rObjMessage = New MessageObject
    Try

      'strEmailFrom = GeneralManager.GetEmailAddress
      If (System_Code <> "") Then
        Dim objSystemAccess = SystemAccessManager.GetServer(System_Code, rObjMessage)
        If Not (objSystemAccess Is Nothing) Then
          lstSystemAccess.Add(objSystemAccess)
        End If
      Else
        lstSystemAccess = SystemAccessManager.GetServers("", "", "", GeneralManager.GetStatusActive, rObjMessage, "")
      End If


      For i = 0 To lstSystemAccess.Count - 1
        Dim objSystemAccess As SystemAccess = lstSystemAccess(i)
        If SystemAccessManager.TestDatabaseConnection(objSystemAccess) = "OK" Then

          Try

            If objSystemAccess.Navigate_Url.Contains("IFUNDUserBrowse.aspx") Then
              TransferIFUNDUsers(objSystemAccess, rStrNow, rObjMessage, rBlnSendEmail)

            ElseIf objSystemAccess.Navigate_Url.Contains("ACMSUserBrowse.aspx") Then
              TransferACMSUsers(objSystemAccess, rStrNow, rObjMessage, rBlnSendEmail)

            ElseIf objSystemAccess.Navigate_Url.Contains("CFSUserBrowse.aspx") Then
              TransferCFSUsers(objSystemAccess, rStrNow, rObjMessage, rBlnSendEmail)

            ElseIf objSystemAccess.Navigate_Url.Contains("CLSUserBrowse.aspx") Then
              TransferCLSUsers(objSystemAccess, rStrNow, rObjMessage, rBlnSendEmail)

            ElseIf objSystemAccess.Navigate_Url.Contains("CMSUserBrowse.aspx") Then
              TransferCMSUsers(objSystemAccess, rStrNow, rObjMessage, rBlnSendEmail)

            ElseIf objSystemAccess.Navigate_Url.Contains("CorpPassUserBrowse.aspx") Then
              TransferCorpPassUsers(objSystemAccess, rStrNow, rObjMessage, rBlnSendEmail)

            ElseIf objSystemAccess.Navigate_Url.Contains("SharePointUserBrowse.aspx") Then
              TransferSharePointUsers(objSystemAccess, rStrNow, rObjMessage, rBlnSendEmail)

            ElseIf objSystemAccess.Navigate_Url.Contains("ExternalUserBrowse.aspx") Then
              TransferExternalUsers(objSystemAccess, rStrNow, rObjMessage, rBlnSendEmail)

            ElseIf objSystemAccess.Navigate_Url.Contains("FPSUserBrowse.aspx") Then
              TransferFPSUsers(objSystemAccess, rStrNow, rObjMessage, rBlnSendEmail)

            ElseIf objSystemAccess.Navigate_Url.Contains("ICPUserBrowse.aspx") Then
              TransferICPUsers(objSystemAccess, rStrNow, rObjMessage, rBlnSendEmail)

            ElseIf objSystemAccess.Navigate_Url.Contains("RMIUserBrowse.aspx") Then
              TransferRMIUsers(objSystemAccess, rStrNow, rObjMessage, rBlnSendEmail)

            ElseIf objSystemAccess.Navigate_Url.Contains("RCSUserBrowse.aspx") Then
              TransferRCSUsers(objSystemAccess, rStrNow, rObjMessage, rBlnSendEmail)

            ElseIf objSystemAccess.Navigate_Url.Contains("HDPUserBrowse.aspx") Then
              TransferHDPUsers(objSystemAccess, rStrNow, rObjMessage, rBlnSendEmail)

            ElseIf objSystemAccess.Navigate_Url.Contains("ICTSUserBrowse.aspx") Then
              TransferICTSUsers(objSystemAccess, rStrNow, rObjMessage, rBlnSendEmail)

            ElseIf objSystemAccess.Navigate_Url.Contains("EPSUserBrowse.aspx") Then
              TransferEPSUsers(objSystemAccess, rStrNow, rObjMessage, rBlnSendEmail)

            ElseIf objSystemAccess.Navigate_Url.Contains("NCTSUserBrowse.aspx") Then
              TransferNCTSUsers(objSystemAccess, rStrNow, rObjMessage, rBlnSendEmail)

            ElseIf objSystemAccess.Navigate_Url.Contains("StandardUserBrowse.aspx") Then
              TransferStandardUsers(objSystemAccess, rStrNow, rObjMessage, rBlnSendEmail)

            ElseIf objSystemAccess.Navigate_Url.Contains("Standard2UserBrowse.aspx") Then
              TransferStandard2Users(objSystemAccess, rStrNow, rObjMessage, rBlnSendEmail)

            ElseIf objSystemAccess.Navigate_Url.Contains("Standard3UserBrowse.aspx") Then
              TransferStandard3Users(objSystemAccess, rStrNow, rObjMessage, rBlnSendEmail)

            ElseIf objSystemAccess.Navigate_Url.Contains("UMUserBrowse.aspx") Then
              TransferUMUsers(objSystemAccess, rStrNow, rObjMessage, rBlnSendEmail)

            ElseIf objSystemAccess.Navigate_Url.Contains("E1sysUserBrowse.aspx") Then
              TransferE1sysUsers(objSystemAccess, rStrNow, rObjMessage, rBlnSendEmail)

            ElseIf objSystemAccess.Navigate_Url.Contains("eIRUserBrowse.aspx") Then
              TransferEIRsysUsers(objSystemAccess, rStrNow, rObjMessage, rBlnSendEmail)

            End If
          Catch ex1 As Exception
            GeneralManager.LogError("ApprovalManager.TransferEffectiveUser " & objSystemAccess.Navigate_Url & vbNewLine & "source=" & GeneralManager.GetCompanyGroup() & vbNewLine & "Error=" & ex1.Message & vbNewLine & "stacktrace=" & ex1.StackTrace)

          End Try

        End If
      Next

    Catch ex As Exception
      rObjMessage.MsgType = "E"
      rObjMessage.MsgCode = "UpdatingApproval"
    End Try

    Return strLog.ToString()
  End Function

  Public Shared Function UpdateEmail_PendingApproval(ByVal rStrSystemCode As String, ByVal Emp_ID As String, ByVal strEmail As String, ByVal rStrSourceTableType As String, ByVal rObjMessage As MessageObject) As String
    Dim strSQL = ""
    Dim rObjUserTable = ""
    Dim rObjUserEmail = ""
    Dim rObjEmpID = ""
    Dim rObjSystemCode = ""
    Dim requireSystemCode = False

    rObjMessage = New MessageObject
    Try

      Dim objSystemAccess As SystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

      If (objSystemAccess IsNot Nothing) Then
        If SystemAccessManager.TestDatabaseConnection(objSystemAccess) = "OK" Then

          Dim rstrConnString = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))

          If objSystemAccess.Navigate_Url.Contains("IFUNDUserBrowse.aspx") _
                      Or objSystemAccess.Navigate_Url.Contains("CFSUserBrowse.aspx") Then

            rObjUserTable = "tblUser" & rStrSourceTableType
            rObjUserEmail = "EmailAdd"
            rObjEmpID = "Emp_ID"

          ElseIf objSystemAccess.Navigate_Url.Contains("ACMSUserBrowse.aspx") Or objSystemAccess.Navigate_Url.Contains("CMSUserBrowse.aspx") Then


            rObjUserTable = "cfwUser" & rStrSourceTableType
            rObjUserEmail = "Email"
            rObjEmpID = "Emp_ID"


          ElseIf objSystemAccess.Navigate_Url.Contains("CLSUserBrowse.aspx") Then

            rObjUserTable = "tblUser" & rStrSourceTableType
            rObjUserEmail = "Email"
            rObjEmpID = "Emp_ID"


          ElseIf objSystemAccess.Navigate_Url.Contains("SharePointUserBrowse.aspx") Then

            requireSystemCode = True
            rObjUserTable = "SharePoint_User" & rStrSourceTableType
            rObjUserEmail = "Email"
            rObjEmpID = "Emp_ID"
            rObjSystemCode = "System_Code"

          ElseIf objSystemAccess.Navigate_Url.Contains("ExternalUserBrowse.aspx") Then


            requireSystemCode = True
            rObjUserTable = "ExternalApp_User" & rStrSourceTableType
            rObjUserEmail = "Email"
            rObjEmpID = "Emp_ID"
            rObjSystemCode = "System_Code"

          ElseIf objSystemAccess.Navigate_Url.Contains("FPSUserBrowse.aspx") Or
                      objSystemAccess.Navigate_Url.Contains("RMIUserBrowse.aspx") Then

            rObjUserTable = "UserAccount" & rStrSourceTableType
            rObjUserEmail = "EmailAddress"
            rObjEmpID = "Emp_ID"

          ElseIf objSystemAccess.Navigate_Url.Contains("ICPUserBrowse.aspx") Then

            rObjUserTable = "icp_tbUsers" & rStrSourceTableType
            rObjUserEmail = "nvarcharEmail"
            rObjEmpID = "Emp_ID"

          ElseIf objSystemAccess.Navigate_Url.Contains("RCSUserBrowse.aspx") Then

            rObjUserTable = "tblUserD" & rStrSourceTableType
            rObjUserEmail = "ncharEmail"
            rObjEmpID = "ncharEmployeeID"

          ElseIf objSystemAccess.Navigate_Url.Contains("HDPUserBrowse.aspx") Then

            Dim intTravelUserID As Integer = 0

            intTravelUserID = HDPManager.GetUserIDByEmployeeID(rStrSystemCode, Emp_ID, rObjMessage, rstrConnString.ConnectionString)
            If intTravelUserID <> 0 Then
              Dim objHDPCheckUser As HDP = HDPManager.GetUser(rStrSystemCode, "", intTravelUserID, rObjMessage, rstrConnString.ConnectionString)
              If objHDPCheckUser.User_Name <> "" Then

                objHDPCheckUser.Action = "UPDATE"
                objHDPCheckUser.Email = strEmail
                objHDPCheckUser.Source_Table_Type = rStrSourceTableType

                HDPDB.InsertUpdateUser(objHDPCheckUser, rstrConnString.ConnectionString, rObjMessage)
                Return ""
              Else
                Return ""
              End If
            Else
              Return ""
            End If



          ElseIf objSystemAccess.Navigate_Url.Contains("ICTSUserBrowse.aspx") Then

            rObjUserTable = "User_Head" & rStrSourceTableType
            rObjUserEmail = "Email"
            rObjEmpID = "Emp_ID"

          ElseIf objSystemAccess.Navigate_Url.Contains("StandardUserBrowse.aspx") Or
                      objSystemAccess.Navigate_Url.Contains("Standard2UserBrowse.aspx") Or
                      objSystemAccess.Navigate_Url.Contains("NCTSUserBrowse.aspx") Or
                      objSystemAccess.Navigate_Url.Contains("EPSUserBrowse.aspx") Then

            rObjUserTable = "User_Head" & rStrSourceTableType
            rObjUserEmail = "Email"
            rObjEmpID = "Emp_ID"

          ElseIf objSystemAccess.Navigate_Url.Contains("Standard3UserBrowse.aspx") Then

            rObjUserTable = "User_Account" & rStrSourceTableType
            rObjUserEmail = "Email"
            rObjEmpID = "Emp_ID"

          ElseIf objSystemAccess.Navigate_Url.Contains("UMUserBrowse.aspx") Then

            rObjUserTable = "Sys_UserList" & rStrSourceTableType
            rObjUserEmail = "Email"
            rObjEmpID = "EmployeeID"

          ElseIf objSystemAccess.Navigate_Url.Contains("E1sysUserBrowse.aspx") Then


            requireSystemCode = True
            rObjUserTable = "Request_Head_E1_Temp"
            rObjUserEmail = "Email"
            rObjEmpID = "Emp_ID"
            rObjSystemCode = "System_Code"

          End If

          If Not (objSystemAccess.Navigate_Url.Contains("E1sysUserBrowse.aspx") AndAlso String.IsNullOrEmpty(rStrSourceTableType)) Then
            'don't need for activated E1 system access
            Try

              Using conSQL As New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))

                conSQL.Open()

                Using sqlCmd As New SqlCommand()

                  sqlCmd.Connection = conSQL

                  '------------------------------------------------------------------------------------------------
                  strSQL = ""
                  strSQL = strSQL & "Update " & rObjUserTable & " "
                  strSQL = strSQL & "Set " & rObjUserEmail & " = @email "
                  strSQL = strSQL & "where " & rObjEmpID & " = @EmpID "


                  If (requireSystemCode) Then
                    strSQL = strSQL & " and " & rObjSystemCode & " = @SystemCode "
                  End If

                  '------------------------------------------------------------------------------------------------

                  sqlCmd.CommandText = strSQL
                  sqlCmd.Parameters.Clear()
                  sqlCmd.Parameters.AddWithValue("@email", strEmail)
                  sqlCmd.Parameters.AddWithValue("@EmpID", Emp_ID)
                  If (requireSystemCode) Then
                    sqlCmd.Parameters.AddWithValue("@SystemCode", rStrSystemCode)
                  End If

                  sqlCmd.ExecuteNonQuery()


                End Using

              End Using


            Catch ex As SqlException
              GeneralManager.Log($"{GeneralManager.GetUAMSiteName} Err: Calling UpdateEmail_PendingApproval: {Emp_ID} {strEmail} {rStrSystemCode} {ex.ToString()}")
            End Try

          End If



          If (String.IsNullOrEmpty(rStrSourceTableType)) Then
            ' for UAM externaluser access
            Try

              Using conSQL As New SqlConnection(GeneralManager.GetConnectionString)

                conSQL.Open()

                Using sqlCmd As New SqlCommand()

                  sqlCmd.Connection = conSQL

                  '------------------------------------------------------------------------------------------------
                  strSQL = ""
                  strSQL = strSQL & "Update ExternalApp_User "
                  strSQL = strSQL & "Set Email = @email "
                  strSQL = strSQL & "where Emp_ID = @EmpID "
                  strSQL = strSQL & "And System_Code = @SystemCode "


                  '------------------------------------------------------------------------------------------------

                  sqlCmd.CommandText = strSQL
                  sqlCmd.Parameters.Clear()
                  sqlCmd.Parameters.AddWithValue("@email", strEmail)
                  sqlCmd.Parameters.AddWithValue("@EmpID", Emp_ID)
                  sqlCmd.Parameters.AddWithValue("@SystemCode", rStrSystemCode)

                  sqlCmd.ExecuteNonQuery()


                End Using

              End Using


            Catch ex As SqlException
              GeneralManager.Log("[" + GeneralManager.GetUAMSiteName + "] Err: Calling UpdateEmail_PendingApproval: " + Emp_ID + "[" + strEmail + "] [" + rStrSystemCode + "]" + ex.ToString)
            End Try
          End If

          Return ""

        End If
      End If

    Catch ex As Exception
      GeneralManager.Log("[" + GeneralManager.GetUAMSiteName + "] Err: Calling UpdateEmail_PendingApproval: " + Emp_ID + "[" + strEmail + "] [" + rStrSystemCode + "]" + ex.ToString)
    End Try

    Return ""
  End Function

  Public Shared Sub TransferIFUNDUsers(ByVal rObjSystemAccess As SystemAccess, ByVal rStrNow As String, ByRef rObjMessage As MessageObject, Optional ByVal rBlnSendEmail As Boolean = True)
    Dim blnReturn As Boolean = False
    Dim lstIFUNDUser As List(Of IFUND) = New List(Of IFUND)
    Dim strLog As StringBuilder = New StringBuilder()
    Dim strEmailSubject As String
    Dim strEmailMessage As String
    Dim strEmailFrom As String = GeneralManager.GetEmailAddress
    Dim strEmailRecepient As String
    Dim strEmailCC As String = ""
    Dim strPassword As String = ""
    Dim strEmailNewAccountMessage As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountMessage")
    Dim strEmailNewAccountMessageApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountMessageApp")
    Dim strEmailNewAccountSubject As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountSubject")
    Dim strEmailNewAccountSubjectApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountSubjectApp")
    Dim strEmailUserUpdateMessageApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailUserUpdateMessageApp")
    Dim strEmailUserUpdateSubjectApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailUserUpdateSubjectApp")

    Dim dateNow As Date
    If IsDate(rStrNow) Then
      dateNow = Convert.ToDateTime(rStrNow)
    Else
      dateNow = DateTime.Now
    End If

    lstIFUNDUser = IFUNDManager.GetUsers(rObjSystemAccess.System_Code, GeneralManager.GetTemporaryTable, "", "", "", "", rObjMessage, "")
    For j = 0 To lstIFUNDUser.Count - 1
      Dim objIFUNDUser As IFUND = lstIFUNDUser(j)
      objIFUNDUser = IFUNDManager.GetUser(rObjSystemAccess.System_Code, GeneralManager.GetTemporaryTable, objIFUNDUser.User_ID, rObjMessage)



      Dim dteEffective As Date = dateNow
      If objIFUNDUser.Effective_Date <> "" Then dteEffective = DateTime.Parse(objIFUNDUser.Effective_Date & " " & objIFUNDUser.Effective_Time)

      If DateDiff(DateInterval.Second, dateNow, dteEffective) <= 0 And objIFUNDUser.Approval_Status = GeneralManager.GetRequestStatusPendingEffectiveDate Then

        Dim objIFUNDHistory As SystemAccess = SystemAccessManager.GetLastHistory(objIFUNDUser.Employee_ID, rObjSystemAccess.System_Code, rObjMessage)
        strLog.AppendLine(rObjSystemAccess.System_Description & ": " & objIFUNDUser.User_Login_ID)
        IFUNDManager.TransferUser(objIFUNDUser)

        If objIFUNDHistory.Request_Type <> GeneralManager.GetRequestDelete And objIFUNDHistory.Request_Type <> GeneralManager.GetRequestDisable And objIFUNDHistory.Request_Type <> GeneralManager.GetRequestDisable And rBlnSendEmail = True Then
          Dim objAppOwner As User = UserManager.GetUser(rObjSystemAccess.Approver1_By, rObjMessage)
          If objAppOwner IsNot Nothing And GeneralManager.GetCCAppOwnerInEmailNewAccountSetting() Then strEmailCC = objAppOwner.Email
          If objIFUNDHistory.Request_Type = GeneralManager.GetRequestNew Then
            strEmailRecepient = getEmployeeEmail_bySystemUser(objIFUNDUser)
            strPassword = IFUNDManager.ResetUserPassword(objIFUNDUser.System_Code, "", objIFUNDUser.User_ID, rObjMessage, False)
            strEmailSubject = strEmailNewAccountSubjectApp
            '--- Get the content of the Email template.
            strEmailMessage = strEmailNewAccountMessageApp


          Else
            strEmailSubject = strEmailUserUpdateSubjectApp
            '--- Get the content of the Email template.
            strEmailMessage = strEmailUserUpdateMessageApp
            strEmailRecepient = getEmployeeEmail_bySystemUser(objIFUNDUser)
          End If

          'Replace the following with actual values
          strEmailSubject = strEmailSubject.Replace("<App>", rObjSystemAccess.System_Description)
          strEmailSubject = strEmailSubject.Replace("<UserID>", objIFUNDUser.User_ID)
          strEmailSubject = strEmailSubject.Replace("<UserName>", objIFUNDUser.User_Name)
          strEmailMessage = strEmailMessage.Replace("<App>", rObjSystemAccess.System_Description)
          If rObjSystemAccess.Summary <> "" Then
            strEmailMessage = strEmailMessage.Replace("<AppSummary>", "<br><br>" & rObjSystemAccess.Summary)
          Else
            strEmailMessage = strEmailMessage.Replace("<AppSummary>", rObjSystemAccess.Summary)
          End If

          strEmailMessage = strEmailMessage.Replace("<UserName>", objIFUNDUser.User_Name)
          strEmailMessage = strEmailMessage.Replace("<UserID>", objIFUNDUser.User_ID)
          If rObjSystemAccess.Password_Generate = GeneralManager.GetYesCode Then
            strEmailMessage = strEmailMessage.Replace("<Password>", strPassword)
          Else
            strEmailMessage = strEmailMessage.Replace("<Password>", rObjSystemAccess.Password_Type_Desc)
          End If

          'If objIFUNDUser.User_ID <> "" Then GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeRequest, objIFUNDHistory.Request_ID)
          If objIFUNDUser.User_ID <> "" Then
            Dim objApproval As Approval = ApprovalManager.GetRequestForm(objIFUNDHistory.Request_ID, rObjMessage)
            If objApproval IsNot Nothing Then
              GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage,
                                       objApproval.File_Content, objApproval.File_Name, objApproval.Content_Type,
                                       GeneralManager.GetTransTypeRequest, objIFUNDHistory.Request_ID)
            Else
              GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage,
                                       GeneralManager.GetTransTypeRequest, objIFUNDHistory.Request_ID)
            End If
          End If

        End If
      End If
    Next
  End Sub

  Public Shared Sub TransferRCSUsers(ByVal rObjSystemAccess As SystemAccess, ByVal rStrNow As String, ByRef rObjMessage As MessageObject, Optional ByVal rBlnSendEmail As Boolean = True)
    Dim blnReturn As Boolean = False
    Dim lstRCSUser As List(Of RCS) = New List(Of RCS)
    Dim strLog As StringBuilder = New StringBuilder()
    Dim dateNow As Date
    Dim strEmailSubject As String
    Dim strEmailMessage As String
    Dim strEmailFrom As String = GeneralManager.GetEmailAddress
    Dim strEmailRecepient As String
    Dim strEmailCC As String = ""
    Dim strPassword As String = ""
    Dim strURLLink As String = ""
    'Dim strUserIDType As String = ""
    Dim strEmailNewAccountMessage As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountMessage")
    Dim strEmailNewAccountMessageApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountMessageApp")
    Dim strEmailNewAccountSubject As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountSubject")
    Dim strEmailNewAccountSubjectApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountSubjectApp")
    Dim strEmailUserUpdateMessageApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailUserUpdateMessageApp")
    Dim strEmailUserUpdateSubjectApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailUserUpdateSubjectApp")

    If IsDate(rStrNow) Then
      dateNow = Convert.ToDateTime(rStrNow)
    Else
      dateNow = DateTime.Now
    End If

    'If rObjSystemAccess.Remark.StartsWith("ADUser") Then
    '  strUserIDType = "AD"
    'ElseIf rObjSystemAccess.Remark.StartsWith("EmployeeID") Then
    '  strUserIDType = "Employee"
    'End If
    strURLLink = rObjSystemAccess.Remark.Replace("ADUser ", "").Replace("UserID ", "").Replace("EmployeeID ", "")
    lstRCSUser = RCSManager.GetUsers(rObjSystemAccess.System_Code, GeneralManager.GetTemporaryTable, "", "", "", "", "", "", "", "", "", rObjMessage, "")
    For j = 0 To lstRCSUser.Count - 1
      Dim objRCSUser As RCS = lstRCSUser(j)
      objRCSUser = RCSManager.GetUser(rObjSystemAccess.System_Code, GeneralManager.GetTemporaryTable, objRCSUser.User_ID, rObjMessage)
      Dim dteEffective As Date = dateNow
      If objRCSUser.Effective_Date <> "" Then dteEffective = DateTime.Parse(objRCSUser.Effective_Date & " " & objRCSUser.Effective_Time)
      If DateDiff(DateInterval.Second, dateNow, dteEffective) <= 0 And objRCSUser.Approval_Status = GeneralManager.GetRequestStatusPendingEffectiveDate Then
        Dim strAccountID As String = ""

        'If rObjSystemAccess.Remark.StartsWith("ADUser") Then
        '  strAccountID = objRCSUser.Account_Name
        'ElseIf rObjSystemAccess.Remark.StartsWith("EmployeeID") Then
        '  strAccountID = objRCSUser.Employee_ID
        'Else
        '  strAccountID = IIf(objRCSUser.User_Login_ID <> "", objRCSUser.User_Login_ID, objRCSUser.Employee_ID)
        'End If
        If rObjSystemAccess.UserID_Format = "1" Then
          strAccountID = objRCSUser.Employee_ID
        ElseIf rObjSystemAccess.UserID_Format = "2" Then
          strAccountID = objRCSUser.Email
        Else
          strAccountID = IIf(objRCSUser.User_Login_ID <> "", objRCSUser.User_Login_ID, objRCSUser.Employee_ID)
        End If

        Dim objRCSHistory As SystemAccess = SystemAccessManager.GetLastHistory(objRCSUser.Employee_ID, rObjSystemAccess.System_Code, rObjMessage)
        strLog.AppendLine(rObjSystemAccess.System_Description & ": " & objRCSUser.User_Login_ID)

        RCSManager.TransferUser(objRCSUser)

        Dim objRCSUserExternal As RCS = RCSManager.GetUser(rObjSystemAccess.System_Code, "", objRCSUser.User_ID, rObjMessage)
        rObjMessage = BaseUserManager.InsertUpdateApplicationUser(objRCSUserExternal)
        If objRCSHistory.Request_Type <> GeneralManager.GetRequestDelete And objRCSHistory.Request_Type <> GeneralManager.GetRequestDisable And objRCSHistory.Request_Type <> GeneralManager.GetRequestDisable And rBlnSendEmail = True Then
          Dim objAppOwner As User = UserManager.GetUser(rObjSystemAccess.Approver1_By, rObjMessage)
          If objAppOwner IsNot Nothing And GeneralManager.GetCCAppOwnerInEmailNewAccountSetting() Then strEmailCC = objAppOwner.Email
          If objRCSHistory.Request_Type = GeneralManager.GetRequestNew Then
            strEmailRecepient = getEmployeeEmail_bySystemUser(objRCSUser)
            strEmailSubject = strEmailNewAccountSubjectApp
            '--- Get the content of the Email template.
            strEmailMessage = Resources.RCSMessage.EmailNewAccountMessageRCS

          Else
            strEmailSubject = strEmailUserUpdateSubjectApp
            '--- Get the content of the Email template.
            strEmailMessage = Resources.RCSMessage.EmailUserUpdateMessageRCS
            strEmailRecepient = getEmployeeEmail_bySystemUser(objRCSUser)
          End If

          'Replace the following with actual values
          strEmailSubject = strEmailSubject.Replace("<App>", rObjSystemAccess.System_Description)
          'If strUserIDType = "AD" Then
          '  strEmailSubject = strEmailSubject.Replace("<UserID>", objRCSUser.Account_Name)
          '  strEmailMessage = strEmailMessage.Replace("<UserID>", objRCSUser.Account_Name)
          'ElseIf strUserIDType = "Employee" Then
          '  strEmailSubject = strEmailSubject.Replace("<UserID>", objRCSUser.Employee_ID)
          '  strEmailMessage = strEmailMessage.Replace("<UserID>", objRCSUser.Employee_ID)
          'Else
          '  strEmailSubject = strEmailSubject.Replace("<UserID>", objRCSUser.User_Login_ID)
          '  strEmailMessage = strEmailMessage.Replace("<UserID>", objRCSUser.User_Login_ID)
          'End If
          strEmailSubject = strEmailSubject.Replace("<UserID>", strAccountID)
          strEmailSubject = strEmailSubject.Replace("<UserName>", objRCSUser.User_Name)

          strEmailMessage = strEmailMessage.Replace("<UserID>", strAccountID)
          strEmailMessage = strEmailMessage.Replace("<App>", rObjSystemAccess.System_Description)
          If rObjSystemAccess.Summary <> "" Then
            strEmailMessage = strEmailMessage.Replace("<AppSummary>", "<br><br>" & rObjSystemAccess.Summary)
          Else
            strEmailMessage = strEmailMessage.Replace("<AppSummary>", rObjSystemAccess.Summary)
          End If
          strEmailMessage = strEmailMessage.Replace("<UserName>", objRCSUser.User_Name)
          strEmailMessage = strEmailMessage.Replace("<URLLink>", strURLLink)
          If rObjSystemAccess.Password_Generate = GeneralManager.GetYesCode Then
            strEmailMessage = strEmailMessage.Replace("<Password>", "login computer password")
          Else
            strEmailMessage = strEmailMessage.Replace("<Password>", rObjSystemAccess.Password_Type_Desc)
          End If
          'If objRCSUser.User_ID <> 0 Then GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeRequest, objRCSHistory.Request_ID)
          If objRCSUser.User_ID <> 0 Then
            Dim objApproval As Approval = ApprovalManager.GetRequestForm(objRCSHistory.Request_ID, rObjMessage)
            If objApproval IsNot Nothing Then
              GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage,
                                       objApproval.File_Content, objApproval.File_Name, objApproval.Content_Type,
                                       GeneralManager.GetTransTypeRequest, objRCSHistory.Request_ID)
            Else
              GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage,
                                       GeneralManager.GetTransTypeRequest, objRCSHistory.Request_ID)
            End If
          End If
        ElseIf objRCSHistory.Request_Type = GeneralManager.GetRequestDisable Then
          'Dim objEmployee As Employee
          'objEmployee = EmployeeManager.GetEmployeeInformation(objRCSUser.Employee_ID, rObjMessage)

          'If Not objEmployee Is Nothing Then
          '  objEmployee.Action = "UPDATE"
          '  objEmployee.Status = GeneralManager.GetStatusInactive
          '  EmployeeManager.InsertUpdateEmployee(objEmployee)
          'End If
        End If
      End If
    Next

  End Sub

  Public Shared Sub TransferACMSUsers(ByVal rObjSystemAccess As SystemAccess, ByVal rStrNow As String, ByRef rObjMessage As MessageObject, Optional ByVal rBlnSendEmail As Boolean = True)
    Dim blnReturn As Boolean = False
    Dim lstACMSUser As List(Of ACMS) = New List(Of ACMS)
    Dim strLog As StringBuilder = New StringBuilder()
    Dim dateNow As Date
    Dim strEmailSubject As String
    Dim strEmailMessage As String
    Dim strEmailFrom As String = GeneralManager.GetEmailAddress
    Dim strEmailRecepient As String
    Dim strEmailCC As String = ""
    Dim strPassword As String = ""
    Dim strURLLink As String = ""
    Dim strUserIDType As String = ""
    Dim strEmailNewAccountMessage As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountMessage")
    Dim strEmailNewAccountMessageApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountMessageApp")
    Dim strEmailNewAccountSubject As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountSubject")
    Dim strEmailNewAccountSubjectApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountSubjectApp")
    Dim strEmailUserUpdateMessageApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailUserUpdateMessageApp")
    Dim strEmailUserUpdateSubjectApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailUserUpdateSubjectApp")

    If IsDate(rStrNow) Then
      dateNow = Convert.ToDateTime(rStrNow)
    Else
      dateNow = DateTime.Now
    End If

    lstACMSUser = ACMSManager.GetUsers(rObjSystemAccess.System_Code, GeneralManager.GetTemporaryTable, "", "", "", "", "", "", rObjMessage, "")
    For j = 0 To lstACMSUser.Count - 1
      Dim objACMSUser As ACMS = lstACMSUser(j)
      objACMSUser = ACMSManager.GetUser(rObjSystemAccess.System_Code, GeneralManager.GetTemporaryTable, objACMSUser.User_ID, rObjMessage)
      Dim dteEffective As Date = dateNow
      If objACMSUser.Effective_Date <> "" Then dteEffective = DateTime.Parse(objACMSUser.Effective_Date & " " & objACMSUser.Effective_Time)
      If DateDiff(DateInterval.Second, dateNow, dteEffective) <= 0 And objACMSUser.Approval_Status = GeneralManager.GetRequestStatusPendingEffectiveDate Then

        Dim objACMSHistory As SystemAccess = SystemAccessManager.GetLastHistory(objACMSUser.Employee_ID, rObjSystemAccess.System_Code, rObjMessage)
        strLog.AppendLine(rObjSystemAccess.System_Description & ": " & objACMSUser.User_Login_ID)
        ACMSManager.TransferUser(objACMSUser)
        If objACMSHistory.Request_Type <> GeneralManager.GetRequestDelete And objACMSHistory.Request_Type <> GeneralManager.GetRequestDisable And objACMSHistory.Request_Type <> GeneralManager.GetRequestDisable And rBlnSendEmail = True Then
          Dim objAppOwner As User = UserManager.GetUser(rObjSystemAccess.Approver1_By, rObjMessage)
          If objAppOwner IsNot Nothing And GeneralManager.GetCCAppOwnerInEmailNewAccountSetting() Then strEmailCC = objAppOwner.Email
          If objACMSHistory.Request_Type = GeneralManager.GetRequestNew Then
            strEmailRecepient = getEmployeeEmail_bySystemUser(objACMSUser)
            strPassword = ACMSManager.ResetUserPassword(objACMSUser.System_Code, "", objACMSUser.User_ID, rObjMessage, False)
            strEmailSubject = strEmailNewAccountSubjectApp
            '--- Get the content of the Email template.
            strEmailMessage = strEmailNewAccountMessageApp

          Else
            strEmailSubject = strEmailUserUpdateSubjectApp
            '--- Get the content of the Email template.
            strEmailMessage = strEmailUserUpdateMessageApp
            strEmailRecepient = getEmployeeEmail_bySystemUser(objACMSUser)
          End If

          'Replace the following with actual values
          strEmailSubject = strEmailSubject.Replace("<App>", rObjSystemAccess.System_Description)
          strEmailSubject = strEmailSubject.Replace("<UserID>", objACMSUser.User_ID)
          strEmailSubject = strEmailSubject.Replace("<UserName>", objACMSUser.User_Name)
          strEmailMessage = strEmailMessage.Replace("<App>", rObjSystemAccess.System_Description)
          If rObjSystemAccess.Summary <> "" Then
            strEmailMessage = strEmailMessage.Replace("<AppSummary>", "<br><br>" & rObjSystemAccess.Summary)
          Else
            strEmailMessage = strEmailMessage.Replace("<AppSummary>", rObjSystemAccess.Summary)
          End If
          strEmailMessage = strEmailMessage.Replace("<UserID>", objACMSUser.User_ID)
          strEmailMessage = strEmailMessage.Replace("<UserName>", objACMSUser.User_Name)
          If rObjSystemAccess.Password_Generate = GeneralManager.GetYesCode Then
            strEmailMessage = strEmailMessage.Replace("<Password>", strPassword)
          Else
            strEmailMessage = strEmailMessage.Replace("<Password>", rObjSystemAccess.Password_Type_Desc)
          End If

          If objACMSUser.User_ID <> "" Then
            Dim objApproval As Approval = ApprovalManager.GetRequestForm(objACMSHistory.Request_ID, rObjMessage)
            If objApproval IsNot Nothing Then
              GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage,
                                       objApproval.File_Content, objApproval.File_Name, objApproval.Content_Type,
                                       GeneralManager.GetTransTypeRequest, objACMSHistory.Request_ID)
            Else
              GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage,
                                       GeneralManager.GetTransTypeRequest, objACMSHistory.Request_ID)
            End If
          End If
        ElseIf objACMSHistory.Request_Type = GeneralManager.GetRequestDisable Then
          'Dim objEmployee As Employee
          'objEmployee = EmployeeManager.GetEmployeeInformation(objACMSUser.Employee_ID, rObjMessage)

          'If Not objEmployee Is Nothing Then
          '  objEmployee.Action = "UPDATE"
          '  objEmployee.Status = GeneralManager.GetStatusInactive
          '  EmployeeManager.InsertUpdateEmployee(objEmployee)
          'End If
        End If
      End If
    Next

  End Sub

  Public Shared Sub TransferCFSUsers(ByVal rObjSystemAccess As SystemAccess, ByVal rStrNow As String, ByRef rObjMessage As MessageObject, Optional ByVal rBlnSendEmail As Boolean = True)
    Dim blnReturn As Boolean = False
    Dim lstCFSUser As List(Of CFS) = New List(Of CFS)
    Dim strLog As StringBuilder = New StringBuilder()
    Dim dateNow As Date
    Dim strEmailSubject As String
    Dim strEmailMessage As String
    Dim strEmailFrom As String = GeneralManager.GetEmailAddress
    Dim strEmailRecepient As String
    Dim strEmailCC As String = ""
    Dim strPassword As String = ""
    Dim strURLLink As String = ""
    Dim strUserIDType As String = ""
    Dim strEmailNewAccountMessage As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountMessage")
    Dim strEmailNewAccountMessageApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountMessageApp")
    Dim strEmailNewAccountSubject As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountSubject")
    Dim strEmailNewAccountSubjectApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountSubjectApp")
    Dim strEmailUserUpdateMessageApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailUserUpdateMessageApp")
    Dim strEmailUserUpdateSubjectApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailUserUpdateSubjectApp")

    If IsDate(rStrNow) Then
      dateNow = Convert.ToDateTime(rStrNow)
    Else
      dateNow = DateTime.Now
    End If

    lstCFSUser = CFSManager.GetUsers(rObjSystemAccess.System_Code, GeneralManager.GetTemporaryTable, "", "", "", "", rObjMessage, "")
    For j = 0 To lstCFSUser.Count - 1
      Dim objCFSUser As CFS = lstCFSUser(j)
      objCFSUser = CFSManager.GetUser(rObjSystemAccess.System_Code, GeneralManager.GetTemporaryTable, objCFSUser.User_ID, rObjMessage)
      Dim dteEffective As Date = dateNow
      If objCFSUser.Effective_Date <> "" Then dteEffective = DateTime.Parse(objCFSUser.Effective_Date & " " & objCFSUser.Effective_Time)
      If DateDiff(DateInterval.Second, dateNow, dteEffective) <= 0 And objCFSUser.Approval_Status = GeneralManager.GetRequestStatusPendingEffectiveDate Then

        Dim objCFSHistory As SystemAccess = SystemAccessManager.GetLastHistory(objCFSUser.Employee_ID, rObjSystemAccess.System_Code, rObjMessage)
        strLog.AppendLine(rObjSystemAccess.System_Description & ": " & objCFSUser.User_Login_ID)
        CFSManager.TransferUser(objCFSUser)
        If objCFSHistory.Request_Type <> GeneralManager.GetRequestDelete And objCFSHistory.Request_Type <> GeneralManager.GetRequestDisable And objCFSHistory.Request_Type <> GeneralManager.GetRequestDisable And rBlnSendEmail = True Then
          Dim objAppOwner As User = UserManager.GetUser(rObjSystemAccess.Approver1_By, rObjMessage)
          If objAppOwner IsNot Nothing And GeneralManager.GetCCAppOwnerInEmailNewAccountSetting() Then strEmailCC = objAppOwner.Email
          If objCFSHistory.Request_Type = GeneralManager.GetRequestNew Then
            strEmailRecepient = getEmployeeEmail_bySystemUser(objCFSUser)
            strPassword = CFSManager.ResetUserPassword(objCFSUser.System_Code, "", objCFSUser.User_ID, rObjMessage, False)
            strEmailSubject = strEmailNewAccountSubjectApp
            '--- Get the content of the Email template.
            strEmailMessage = strEmailNewAccountMessageApp

          Else
            strEmailSubject = strEmailUserUpdateSubjectApp
            '--- Get the content of the Email template.
            strEmailMessage = strEmailUserUpdateMessageApp
            strEmailRecepient = getEmployeeEmail_bySystemUser(objCFSUser)
          End If

          'Replace the following with actual values
          strEmailSubject = strEmailSubject.Replace("<App>", rObjSystemAccess.System_Description)
          strEmailSubject = strEmailSubject.Replace("<UserID>", objCFSUser.User_ID)
          strEmailSubject = strEmailSubject.Replace("<UserName>", objCFSUser.User_Name)
          strEmailMessage = strEmailMessage.Replace("<App>", rObjSystemAccess.System_Description)
          If rObjSystemAccess.Summary <> "" Then
            strEmailMessage = strEmailMessage.Replace("<AppSummary>", "<br><br>" & rObjSystemAccess.Summary)
          Else
            strEmailMessage = strEmailMessage.Replace("<AppSummary>", rObjSystemAccess.Summary)
          End If
          strEmailMessage = strEmailMessage.Replace("<UserID>", objCFSUser.User_ID)
          strEmailMessage = strEmailMessage.Replace("<UserName>", objCFSUser.User_Name)
          If rObjSystemAccess.Password_Generate = GeneralManager.GetYesCode Then
            strEmailMessage = strEmailMessage.Replace("<Password>", strPassword)
          Else
            strEmailMessage = strEmailMessage.Replace("<Password>", rObjSystemAccess.Password_Type_Desc)
          End If

          'If objCFSUser.User_ID <> "" Then GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeRequest, objCFSHistory.Request_ID)
          If objCFSUser.User_ID <> "" Then
            Dim objApproval As Approval = ApprovalManager.GetRequestForm(objCFSHistory.Request_ID, rObjMessage)
            If objApproval IsNot Nothing Then
              GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage,
                                       objApproval.File_Content, objApproval.File_Name, objApproval.Content_Type,
                                       GeneralManager.GetTransTypeRequest, objCFSHistory.Request_ID)
            Else
              GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage,
                                       GeneralManager.GetTransTypeRequest, objCFSHistory.Request_ID)
            End If
          End If
        ElseIf objCFSHistory.Request_Type = GeneralManager.GetRequestDisable Then
          'Dim objEmployee As Employee
          'objEmployee = EmployeeManager.GetEmployeeInformation(objCFSUser.Employee_ID, rObjMessage)

          'If Not objEmployee Is Nothing Then
          '  objEmployee.Action = "UPDATE"
          '  objEmployee.Status = GeneralManager.GetStatusInactive
          '  EmployeeManager.InsertUpdateEmployee(objEmployee)
          'End If
        End If
      End If
    Next


  End Sub

  Public Shared Sub TransferCLSUsers(ByVal rObjSystemAccess As SystemAccess, ByVal rStrNow As String, ByRef rObjMessage As MessageObject, Optional ByVal rBlnSendEmail As Boolean = True)
    Dim blnReturn As Boolean = False
    Dim lstCLSUser As List(Of CLS) = New List(Of CLS)
    Dim strLog As StringBuilder = New StringBuilder()
    Dim dateNow As Date
    Dim strEmailSubject As String
    Dim strEmailMessage As String
    Dim strEmailFrom As String = GeneralManager.GetEmailAddress
    Dim strEmailRecepient As String
    Dim strEmailCC As String = ""
    Dim strPassword As String = ""
    Dim strURLLink As String = ""
    Dim strUserIDType As String = ""
    Dim strEmailNewAccountMessage As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountMessage")
    Dim strEmailNewAccountMessageApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountMessageApp")
    Dim strEmailNewAccountSubject As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountSubject")
    Dim strEmailNewAccountSubjectApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountSubjectApp")
    Dim strEmailUserUpdateMessageApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailUserUpdateMessageApp")
    Dim strEmailUserUpdateSubjectApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailUserUpdateSubjectApp")

    If IsDate(rStrNow) Then
      dateNow = Convert.ToDateTime(rStrNow)
    Else
      dateNow = DateTime.Now
    End If

    lstCLSUser = CLSManager.GetUsers(rObjSystemAccess.System_Code, GeneralManager.GetTemporaryTable, "", "", "", "", rObjMessage, "")
    For j = 0 To lstCLSUser.Count - 1
      Dim objCLSUser As CLS = lstCLSUser(j)
      objCLSUser = CLSManager.GetUser(rObjSystemAccess.System_Code, GeneralManager.GetTemporaryTable, objCLSUser.User_ID, rObjMessage)

      Dim dteEffective As Date = dateNow
      If objCLSUser.Effective_Date <> "" Then dteEffective = DateTime.Parse(objCLSUser.Effective_Date & " " & objCLSUser.Effective_Time)
      If DateDiff(DateInterval.Second, dateNow, dteEffective) <= 0 And objCLSUser.Approval_Status = GeneralManager.GetRequestStatusPendingEffectiveDate Then

        Dim objCLSHistory As SystemAccess = SystemAccessManager.GetLastHistory(objCLSUser.Employee_ID, rObjSystemAccess.System_Code, rObjMessage)
        strLog.AppendLine(rObjSystemAccess.System_Description & ": " & objCLSUser.User_Login_ID)
        CLSManager.TransferUser(objCLSUser)
        If objCLSHistory.Request_Type <> GeneralManager.GetRequestDelete And objCLSHistory.Request_Type <> GeneralManager.GetRequestDisable And objCLSHistory.Request_Type <> GeneralManager.GetRequestDisable And rBlnSendEmail = True Then
          Dim objAppOwner As User = UserManager.GetUser(rObjSystemAccess.Approver1_By, rObjMessage)
          If objAppOwner IsNot Nothing And GeneralManager.GetCCAppOwnerInEmailNewAccountSetting() Then strEmailCC = objAppOwner.Email
          If objCLSHistory.Request_Type = GeneralManager.GetRequestNew Then
            strEmailRecepient = getEmployeeEmail_bySystemUser(objCLSUser)
            strPassword = CLSManager.ResetUserPassword(objCLSUser.System_Code, "", objCLSUser.User_ID, rObjMessage, False)
            strEmailSubject = strEmailNewAccountSubjectApp
            '--- Get the content of the Email template.
            strEmailMessage = strEmailNewAccountMessageApp

          Else
            strEmailSubject = strEmailUserUpdateSubjectApp
            '--- Get the content of the Email template.
            strEmailMessage = strEmailUserUpdateMessageApp
            strEmailRecepient = getEmployeeEmail_bySystemUser(objCLSUser)
          End If

          'Replace the following with actual values
          strEmailSubject = strEmailSubject.Replace("<App>", rObjSystemAccess.System_Description)
          strEmailSubject = strEmailSubject.Replace("<UserID>", objCLSUser.User_ID)
          strEmailSubject = strEmailSubject.Replace("<UserName>", objCLSUser.User_Name)
          strEmailMessage = strEmailMessage.Replace("<App>", rObjSystemAccess.System_Description)
          If rObjSystemAccess.Summary <> "" Then
            strEmailMessage = strEmailMessage.Replace("<AppSummary>", "<br><br>" & rObjSystemAccess.Summary)
          Else
            strEmailMessage = strEmailMessage.Replace("<AppSummary>", rObjSystemAccess.Summary)
          End If
          strEmailMessage = strEmailMessage.Replace("<UserID>", objCLSUser.User_ID)
          strEmailMessage = strEmailMessage.Replace("<UserName>", objCLSUser.User_Name)
          If rObjSystemAccess.Password_Generate = GeneralManager.GetYesCode Then
            strEmailMessage = strEmailMessage.Replace("<Password>", strPassword)
          Else
            strEmailMessage = strEmailMessage.Replace("<Password>", rObjSystemAccess.Password_Type_Desc)
          End If

          'If objCLSUser.User_ID <> "" Then GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeRequest, objCLSHistory.Request_ID)
          If objCLSUser.User_ID <> "" Then
            Dim objApproval As Approval = ApprovalManager.GetRequestForm(objCLSHistory.Request_ID, rObjMessage)
            If objApproval IsNot Nothing Then
              GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage,
                                       objApproval.File_Content, objApproval.File_Name, objApproval.Content_Type,
                                       GeneralManager.GetTransTypeRequest, objCLSHistory.Request_ID)
            Else
              GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage,
                                       GeneralManager.GetTransTypeRequest, objCLSHistory.Request_ID)
            End If
          End If
        ElseIf objCLSHistory.Request_Type = GeneralManager.GetRequestDisable Then
          'Dim objEmployee As Employee
          'objEmployee = EmployeeManager.GetEmployeeInformation(objCLSUser.Employee_ID, rObjMessage)

          'If Not objEmployee Is Nothing Then
          '  objEmployee.Action = "UPDATE"
          '  objEmployee.Status = GeneralManager.GetStatusInactive
          '  EmployeeManager.InsertUpdateEmployee(objEmployee)
          'End If
        End If
      End If
    Next


  End Sub

  Public Shared Sub TransferCMSUsers(ByVal rObjSystemAccess As SystemAccess, ByVal rStrNow As String, ByRef rObjMessage As MessageObject, Optional ByVal rBlnSendEmail As Boolean = True)
    Dim blnReturn As Boolean = False
    Dim lstCMSUser As List(Of CMS) = New List(Of CMS)
    Dim strLog As StringBuilder = New StringBuilder()
    Dim dateNow As Date
    Dim strEmailSubject As String
    Dim strEmailMessage As String
    Dim strEmailFrom As String = GeneralManager.GetEmailAddress
    Dim strEmailRecepient As String
    Dim strEmailCC As String = ""
    Dim strPassword As String = ""
    Dim strURLLink As String = ""
    Dim strUserIDType As String = ""
    Dim strEmailNewAccountMessage As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountMessage")
    Dim strEmailNewAccountMessageApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountMessageApp")
    Dim strEmailNewAccountSubject As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountSubject")
    Dim strEmailNewAccountSubjectApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountSubjectApp")
    Dim strEmailUserUpdateMessageApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailUserUpdateMessageApp")
    Dim strEmailUserUpdateSubjectApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailUserUpdateSubjectApp")

    If IsDate(rStrNow) Then
      dateNow = Convert.ToDateTime(rStrNow)
    Else
      dateNow = DateTime.Now
    End If

    lstCMSUser = CMSManager.GetUsers(rObjSystemAccess.System_Code, GeneralManager.GetTemporaryTable, "", "", "", "", "", "", rObjMessage, "")
    For j = 0 To lstCMSUser.Count - 1
      Dim objCMSUser As CMS = lstCMSUser(j)
      objCMSUser = CMSManager.GetUser(rObjSystemAccess.System_Code, GeneralManager.GetTemporaryTable, objCMSUser.User_ID, rObjMessage)
      Dim dteEffective As Date = dateNow
      If objCMSUser.Effective_Date <> "" Then dteEffective = DateTime.Parse(objCMSUser.Effective_Date & " " & objCMSUser.Effective_Time)
      If DateDiff(DateInterval.Second, dateNow, dteEffective) <= 0 And objCMSUser.Approval_Status = GeneralManager.GetRequestStatusPendingEffectiveDate Then
        Dim objAppOwner As User = UserManager.GetUser(rObjSystemAccess.Approver1_By, rObjMessage)
        If objAppOwner IsNot Nothing And GeneralManager.GetCCAppOwnerInEmailNewAccountSetting() Then strEmailCC = objAppOwner.Email
        Dim objCMSHistory As SystemAccess = SystemAccessManager.GetLastHistory(objCMSUser.Employee_ID, rObjSystemAccess.System_Code, rObjMessage)
        strLog.AppendLine(rObjSystemAccess.System_Description & ": " & objCMSUser.User_Login_ID)
        CMSManager.TransferUser(objCMSUser)
        If objCMSHistory.Request_Type <> GeneralManager.GetRequestDelete And objCMSHistory.Request_Type <> GeneralManager.GetRequestDisable And objCMSHistory.Request_Type <> GeneralManager.GetRequestDisable And rBlnSendEmail = True Then

          If objCMSHistory.Request_Type = GeneralManager.GetRequestNew Then
            strEmailRecepient = getEmployeeEmail_bySystemUser(objCMSUser)
            strPassword = CMSManager.ResetUserPassword(objCMSUser.System_Code, "", objCMSUser.User_ID, rObjMessage, False)
            strEmailSubject = strEmailNewAccountSubjectApp
            '--- Get the content of the Email template.
            strEmailMessage = strEmailNewAccountMessageApp

          Else
            strEmailSubject = strEmailUserUpdateSubjectApp
            '--- Get the content of the Email template.
            strEmailMessage = strEmailUserUpdateMessageApp
            strEmailRecepient = getEmployeeEmail_bySystemUser(objCMSUser)
          End If

          'Replace the following with actual values
          strEmailSubject = strEmailSubject.Replace("<App>", rObjSystemAccess.System_Description)
          strEmailSubject = strEmailSubject.Replace("<UserID>", objCMSUser.User_ID)
          strEmailSubject = strEmailSubject.Replace("<UserName>", objCMSUser.User_Name)
          strEmailMessage = strEmailMessage.Replace("<App>", rObjSystemAccess.System_Description)
          If rObjSystemAccess.Summary <> "" Then
            strEmailMessage = strEmailMessage.Replace("<AppSummary>", "<br><br>" & rObjSystemAccess.Summary)
          Else
            strEmailMessage = strEmailMessage.Replace("<AppSummary>", rObjSystemAccess.Summary)
          End If
          strEmailMessage = strEmailMessage.Replace("<UserID>", objCMSUser.User_ID)
          strEmailMessage = strEmailMessage.Replace("<UserName>", objCMSUser.User_Name)
          If rObjSystemAccess.Password_Generate = GeneralManager.GetYesCode Then
            strEmailMessage = strEmailMessage.Replace("<Password>", strPassword)
          Else
            strEmailMessage = strEmailMessage.Replace("<Password>", rObjSystemAccess.Password_Type_Desc)
          End If

          'If objCMSUser.User_ID <> "" Then GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeRequest, objCMSHistory.Request_ID)
          If objCMSUser.User_ID <> "" Then
            Dim objApproval As Approval = ApprovalManager.GetRequestForm(objCMSHistory.Request_ID, rObjMessage)
            If objApproval IsNot Nothing Then
              GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage,
                                       objApproval.File_Content, objApproval.File_Name, objApproval.Content_Type,
                                       GeneralManager.GetTransTypeRequest, objCMSHistory.Request_ID)
            Else
              GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage,
                                       GeneralManager.GetTransTypeRequest, objCMSHistory.Request_ID)
            End If
          End If
        ElseIf objCMSHistory.Request_Type = GeneralManager.GetRequestDisable Then
          'Dim objEmployee As Employee
          'objEmployee = EmployeeManager.GetEmployeeInformation(objCMSUser.Employee_ID, rObjMessage)

          'If Not objEmployee Is Nothing Then
          '  objEmployee.Action = "UPDATE"
          '  objEmployee.Status = GeneralManager.GetStatusInactive
          '  EmployeeManager.InsertUpdateEmployee(objEmployee)
          'End If
        End If
      End If
    Next

  End Sub

  Public Shared Sub TransferExternalUsers(ByVal rObjSystemAccess As SystemAccess, ByVal rStrNow As String, ByRef rObjMessage As MessageObject, Optional ByVal rBlnSendEmail As Boolean = True)
    Dim blnReturn As Boolean = False
    Dim lstExternalUser As List(Of External) = New List(Of External)
    Dim strLog As StringBuilder = New StringBuilder()
    Dim dateNow As Date
    Dim strEmailSubject As String
    Dim strEmailMessage As String
    Dim strEmailFrom As String = GeneralManager.GetEmailAddress
    Dim strEmailRecepient As String
    Dim strEmailCC As String = ""
    Dim strPassword As String = ""
    Dim strURLLink As String = ""
    Dim strUserIDType As String = ""
    Dim strEmailNewAccountMessage As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountMessage")
    Dim strEmailNewAccountMessageApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountMessageApp")
    Dim strEmailNewAccountSubject As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountSubject")
    Dim strEmailNewAccountSubjectApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountSubjectApp")
    Dim strEmailUserUpdateMessageApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailUserUpdateMessageApp")
    Dim strEmailUserUpdateSubjectApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailUserUpdateSubjectApp")

    If IsDate(rStrNow) Then
      dateNow = Convert.ToDateTime(rStrNow)
    Else
      dateNow = DateTime.Now
    End If

    lstExternalUser = ExternalManager.GetUsers(rObjSystemAccess.System_Code, GeneralManager.GetTemporaryTable, "", "", "", "", rObjMessage, "")

    For j = 0 To lstExternalUser.Count - 1

      Dim objExternalUser As External = lstExternalUser(j)
      objExternalUser = ExternalManager.GetUser(rObjSystemAccess.System_Code, GeneralManager.GetTemporaryTable, objExternalUser.User_ID, rObjMessage)
      Dim dteEffective As Date = dateNow
      If objExternalUser.Effective_Date <> "" Then dteEffective = DateTime.Parse(objExternalUser.Effective_Date & " " & objExternalUser.Effective_Time)
      If DateDiff(DateInterval.Second, dateNow, dteEffective) <= 0 And objExternalUser.Approval_Status = GeneralManager.GetRequestStatusPendingEffectiveDate Then
        Dim objAppOwner As User = UserManager.GetUser(rObjSystemAccess.Approver1_By, rObjMessage)
        If objAppOwner IsNot Nothing And GeneralManager.GetCCAppOwnerInEmailNewAccountSetting() Then strEmailCC = objAppOwner.Email
        'Dim objExternalHistory As SystemAccess = SystemAccessManager.GetLastHistory(objExternalUser.User_ID, rObjSystemAccess.System_Code, rObjMessage)
        'If objExternalHistory Is Nothing Then objExternalHistory = SystemAccessManager.GetLastHistory(objExternalUser.Employee_ID, rObjSystemAccess.System_Code, rObjMessage)
        Dim objExternalHistory As SystemAccess = SystemAccessManager.GetLastHistory(objExternalUser.Employee_ID, rObjSystemAccess.System_Code, rObjMessage)
        If objExternalHistory Is Nothing Then objExternalHistory = SystemAccessManager.GetLastHistory(objExternalUser.User_ID, rObjSystemAccess.System_Code, rObjMessage)

        Dim objExternalRequestDisable As SystemAccess = SystemAccessManager.GetLastRequest(rObjSystemAccess.System_Code, objExternalUser.Employee_ID, "", "", rObjMessage)
        Dim strExternalRequestStatus As String = ""
        If objExternalRequestDisable IsNot Nothing Then
          strExternalRequestStatus = objExternalRequestDisable.Request_Type
        End If
        strLog.AppendLine(rObjSystemAccess.System_Description & ": " & objExternalUser.User_Login_ID)
        ExternalManager.TransferUser(objExternalUser)

        If objExternalHistory.Request_Type <> GeneralManager.GetRequestDelete And objExternalHistory.Request_Type <> GeneralManager.GetRequestDisable And Not (objExternalHistory.Request_Type = GeneralManager.GetRequestDelete And strExternalRequestStatus = GeneralManager.GetRequestDisable) And rBlnSendEmail = True Then

          If objExternalHistory.Request_Type = GeneralManager.GetRequestNew Or objExternalHistory.Request_Type = GeneralManager.GetRequestReactivate Then
            strEmailRecepient = getEmployeeEmail_bySystemUser(objExternalUser)
            strEmailSubject = strEmailNewAccountSubjectApp
            '--- Get the content of the Email template.
            'strEmailMessage = strEmailNewAccountMessageApp
            strEmailMessage = Resources.ExternalMessage.EmailNewAccountMessageApp

          Else
            strEmailSubject = strEmailUserUpdateSubjectApp
            '--- Get the content of the Email template.
            strEmailMessage = strEmailUserUpdateMessageApp
            strEmailRecepient = getEmployeeEmail_bySystemUser(objExternalUser)
          End If

          'Replace the following with actual values
          strEmailSubject = strEmailSubject.Replace("<App>", rObjSystemAccess.System_Description)
          strEmailSubject = strEmailSubject.Replace("<UserID>", objExternalUser.User_ID)
          strEmailSubject = strEmailSubject.Replace("<UserName>", objExternalUser.User_Name)
          strEmailMessage = strEmailMessage.Replace("<App>", rObjSystemAccess.System_Description)
          If rObjSystemAccess.Summary <> "" Then
            strEmailMessage = strEmailMessage.Replace("<AppSummary>", "<br><br>" & rObjSystemAccess.Summary)
          Else
            strEmailMessage = strEmailMessage.Replace("<AppSummary>", rObjSystemAccess.Summary)
          End If
          strEmailMessage = strEmailMessage.Replace("<UserName>", objExternalUser.User_Name)
          If rObjSystemAccess.System_Description.ToLower.Contains("net") Then
            strEmailMessage = strEmailMessage.Replace("<LoginInformation>", "Your User ID and Password are below.<br><br>User ID: <UserID><br>Password: <Password>")
            strEmailMessage = strEmailMessage.Replace("<UserID>", objExternalUser.User_ID)
            strEmailMessage = strEmailMessage.Replace("<Password>", IIf(String.IsNullOrEmpty(rObjSystemAccess.Password_Type_Desc), "Icof123456", rObjSystemAccess.Password_Type_Desc) & "<br><br>Please click <a href='" & rObjSystemAccess.Remark & "'>here</a> to login & refer <a href='<domain>'>here</a> for Netsuite Login User Guide.")
          ElseIf rObjSystemAccess.System_Description.ToLower.Contains("sap") Then
            strEmailMessage = strEmailMessage.Replace("<LoginInformation>", "Your User ID and Password are below.<br><br>User ID: <UserID><br>Password: <Password>")
            strEmailMessage = strEmailMessage.Replace("<UserID>", objExternalUser.User_ID)
            strEmailMessage = strEmailMessage.Replace("<Password>", IIf(String.IsNullOrEmpty(rObjSystemAccess.Password_Type_Desc), "@Icof1234", rObjSystemAccess.Password_Type_Desc))
          Else
            strEmailMessage = strEmailMessage.Replace("<LoginInformation>", "Your User ID and Password are below.<br><br>User ID: <UserID><br>Password: <Password>")
            strEmailMessage = strEmailMessage.Replace("<UserID>", objExternalUser.User_ID)
            If rObjSystemAccess.Password_Generate = GeneralManager.GetYesCode Then
              strEmailMessage = strEmailMessage.Replace("<Password>", "123456")
            Else
              strEmailMessage = strEmailMessage.Replace("<Password>", rObjSystemAccess.Password_Type_Desc)
            End If



          End If

          Dim strDomainURL As String = GeneralManager.GetAbsoluteUrl("~/reports/NetSuite Login User Guide.pdf")
          'strDomainURL = "http://sgdc2-icof-web1/uam/reports/NetSuite Login User Guide.pdf"
          strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)

          'If objExternalUser.User_ID <> "" Then GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeRequest, objExternalHistory.Request_ID)
          If objExternalUser.User_ID <> "" Then
            Dim objApproval As Approval = ApprovalManager.GetRequestForm(objExternalHistory.Request_ID, rObjMessage)
            If objApproval IsNot Nothing Then
              GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage,
                                       objApproval.File_Content, objApproval.File_Name, objApproval.Content_Type,
                                       GeneralManager.GetTransTypeRequest, objExternalHistory.Request_ID)
            Else
              GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage,
                                       GeneralManager.GetTransTypeRequest, objExternalHistory.Request_ID)
            End If
          End If
        ElseIf objExternalHistory.Request_Type = GeneralManager.GetRequestDisable Or (objExternalHistory.Request_Type = GeneralManager.GetRequestDelete And strExternalRequestStatus = GeneralManager.GetRequestDisable) Then
          Dim objEmployee As Employee
          objEmployee = EmployeeManager.GetEmployeeInformation(objExternalUser.Employee_ID, rObjMessage)

          ''If Not objEmployee Is Nothing And Not (objExternalHistory.Request_Type = GeneralManager.GetRequestDelete And strExternalRequestStatus = GeneralManager.GetRequestDisable) Then
          'If Not objEmployee Is Nothing And objExternalHistory.Request_Type = GeneralManager.GetRequestDisable Then
          '  objEmployee.Action = "UPDATE"
          '  objEmployee.Status = GeneralManager.GetStatusInactive
          '  EmployeeManager.InsertUpdateEmployee(objEmployee)
          'End If

          'SEND EMAIL TO APPROVER THAT THERE'S MASS DISABLE USER FOR EXTERNAL APP
          Dim objApprover As User = UserManager.GetUser(rObjSystemAccess.Approver1_By, rObjMessage)
          If objApprover IsNot Nothing Then
            Dim lstCC As New List(Of String)
            strEmailCC = ""
            Dim lstDelegatee1 As List(Of Approval) = ApprovalManager.GetActiveDelegations(rObjSystemAccess.Approver1_By, rObjMessage)
            lstCC.AddRange((From obj In lstDelegatee1 Select obj.Delegatee_Email.Trim).ToList())
            strEmailCC = String.Join(";", lstCC)


            strEmailSubject = Resources.ExternalMessage.EmailMassDisableSubjectExternal
            '--- Get the content of the Email template.
            strEmailMessage = Resources.ExternalMessage.EmailMassDisableMessageExternal
            strEmailRecepient = objApprover.Email

            'Replace the following with actual values
            strEmailSubject = strEmailSubject.Replace("<App>", rObjSystemAccess.System_Description)
            strEmailSubject = strEmailSubject.Replace("<UserID>", objExternalUser.User_ID)
            strEmailSubject = strEmailSubject.Replace("<UserName>", objExternalUser.User_Name)
            strEmailMessage = strEmailMessage.Replace("<App>", rObjSystemAccess.System_Description)
            strEmailMessage = strEmailMessage.Replace("<UserID>", objExternalUser.User_ID)
            strEmailMessage = strEmailMessage.Replace("<UserName>", objExternalUser.User_Name)
            strEmailMessage = strEmailMessage.Replace("<ApproverName>", objApprover.User_Name)
            If rObjSystemAccess.Password_Generate = GeneralManager.GetYesCode Then
              strEmailMessage = strEmailMessage.Replace("<Password>", strPassword)
            Else
              strEmailMessage = strEmailMessage.Replace("<Password>", rObjSystemAccess.Password_Type_Desc)
            End If

            strEmailMessage = strEmailMessage.Replace("<EffectiveDate>", Format(dteEffective, GeneralManager.GetDateTimeFullFormatConfig))
            If objEmployee IsNot Nothing Then
              If objEmployee.PhysicalLast_Date <> "" Then
                strEmailMessage = strEmailMessage.Replace("<LastWorkingInfo>", "<br>" & Resources.Caption.PhysicalLastDate & ": " & objEmployee.PhysicalLast_Date)
              End If
            End If
            strEmailMessage = strEmailMessage.Replace("<LastWorkingInfo>", "")
            'If objSystemAccess.System_Description.Contains("Net") Then
            '  strEmailMessage = strEmailMessage.Replace("<Domain>", "<br><br>Please click <a href='" & objSystemAccess.Remark & "'>here</a> to login.")
            'Else
            strEmailMessage = strEmailMessage.Replace("<Domain>", "")
            'End If

            If objExternalUser.User_ID <> "" Then GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeRequest, objExternalHistory.Request_ID)
          End If
        End If
      End If
    Next


  End Sub

  Public Shared Sub TransferFPSUsers(ByVal rObjSystemAccess As SystemAccess, ByVal rStrNow As String, ByRef rObjMessage As MessageObject, Optional ByVal rBlnSendEmail As Boolean = True)
    Dim blnReturn As Boolean = False
    Dim lstFPSUser As List(Of FPS) = New List(Of FPS)
    Dim strLog As StringBuilder = New StringBuilder()
    Dim dateNow As Date
    Dim strEmailSubject As String
    Dim strEmailMessage As String
    Dim strEmailFrom As String = GeneralManager.GetEmailAddress
    Dim strEmailRecepient As String
    Dim strEmailCC As String = ""
    Dim strPassword As String = ""
    Dim strURLLink As String = ""
    Dim strUserIDType As String = ""
    Dim strEmailNewAccountMessage As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountMessage")
    Dim strEmailNewAccountMessageApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountMessageApp")
    Dim strEmailNewAccountSubject As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountSubject")
    Dim strEmailNewAccountSubjectApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountSubjectApp")
    Dim strEmailUserUpdateMessageApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailUserUpdateMessageApp")
    Dim strEmailUserUpdateSubjectApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailUserUpdateSubjectApp")

    If IsDate(rStrNow) Then
      dateNow = Convert.ToDateTime(rStrNow)
    Else
      dateNow = DateTime.Now
    End If

    lstFPSUser = FPSManager.GetUsers(rObjSystemAccess.System_Code, GeneralManager.GetTemporaryTable, "", "", "", "", "", rObjMessage, "")
    For j = 0 To lstFPSUser.Count - 1
      Dim objFPSUser As FPS = lstFPSUser(j)
      objFPSUser = FPSManager.GetUser(rObjSystemAccess.System_Code, GeneralManager.GetTemporaryTable, objFPSUser.User_ID, rObjMessage)
      If SystemAccessManager.CheckVersion(objFPSUser.User_ID, objFPSUser.Employee_ID, rObjSystemAccess.System_Code, rObjMessage) = False Then
        Continue For
      End If
      Dim dteEffective As Date = dateNow
      If objFPSUser.Effective_Date <> "" Then dteEffective = DateTime.Parse(objFPSUser.Effective_Date & " " & objFPSUser.Effective_Time)
      If DateDiff(DateInterval.Second, dateNow, dteEffective) <= 0 And objFPSUser.Approval_Status = GeneralManager.GetRequestStatusPendingEffectiveDate Then

        Dim objFPSHistory As SystemAccess = SystemAccessManager.GetLastHistory(objFPSUser.Employee_ID, rObjSystemAccess.System_Code, rObjMessage)
        strLog.AppendLine(rObjSystemAccess.System_Description & ": " & objFPSUser.User_Login_ID)
        FPSManager.TransferUser(objFPSUser)
        If objFPSHistory.Request_Type <> GeneralManager.GetRequestDelete And objFPSHistory.Request_Type <> GeneralManager.GetRequestDisable And objFPSHistory.Request_Type <> GeneralManager.GetRequestDisable And rBlnSendEmail = True Then
          Dim objAppOwner As User = UserManager.GetUser(rObjSystemAccess.Approver1_By, rObjMessage)
          If objAppOwner IsNot Nothing And GeneralManager.GetCCAppOwnerInEmailNewAccountSetting() Then strEmailCC = objAppOwner.Email
          If objFPSHistory.Request_Type = GeneralManager.GetRequestNew Then
            strEmailRecepient = getEmployeeEmail_bySystemUser(objFPSUser)
            strPassword = FPSManager.ResetUserPassword(objFPSUser.System_Code, "", objFPSUser.User_ID, rObjMessage, False)
            strEmailSubject = strEmailNewAccountSubjectApp
            '--- Get the content of the Email template.
            strEmailMessage = strEmailNewAccountMessageApp

          Else
            strEmailSubject = strEmailUserUpdateSubjectApp
            '--- Get the content of the Email template.
            strEmailMessage = strEmailUserUpdateMessageApp
            strEmailRecepient = getEmployeeEmail_bySystemUser(objFPSUser)
          End If

          'Replace the following with actual values
          strEmailSubject = strEmailSubject.Replace("<App>", rObjSystemAccess.System_Description)
          strEmailSubject = strEmailSubject.Replace("<UserID>", objFPSUser.User_ID)
          strEmailSubject = strEmailSubject.Replace("<UserName>", objFPSUser.User_Name)
          strEmailMessage = strEmailMessage.Replace("<App>", rObjSystemAccess.System_Description)
          If rObjSystemAccess.Summary <> "" Then
            strEmailMessage = strEmailMessage.Replace("<AppSummary>", "<br><br>" & rObjSystemAccess.Summary)
          Else
            strEmailMessage = strEmailMessage.Replace("<AppSummary>", rObjSystemAccess.Summary)
          End If
          strEmailMessage = strEmailMessage.Replace("<UserID>", objFPSUser.User_ID)
          strEmailMessage = strEmailMessage.Replace("<UserName>", objFPSUser.User_Name)
          If rObjSystemAccess.Password_Generate = GeneralManager.GetYesCode Then
            strEmailMessage = strEmailMessage.Replace("<Password>", strPassword)
          Else
            strEmailMessage = strEmailMessage.Replace("<Password>", rObjSystemAccess.Password_Type_Desc)
          End If

          'If objFPSUser.User_ID <> "" Then GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeRequest, objFPSHistory.Request_ID)
          If objFPSUser.User_ID <> "" Then
            Dim objApproval As Approval = ApprovalManager.GetRequestForm(objFPSHistory.Request_ID, rObjMessage)
            If objApproval IsNot Nothing Then
              GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage,
                                       objApproval.File_Content, objApproval.File_Name, objApproval.Content_Type,
                                       GeneralManager.GetTransTypeRequest, objFPSHistory.Request_ID)
            Else
              GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage,
                                       GeneralManager.GetTransTypeRequest, objFPSHistory.Request_ID)
            End If
          End If
        ElseIf objFPSHistory.Request_Type = GeneralManager.GetRequestDisable Then
          'Dim objEmployee As Employee
          'objEmployee = EmployeeManager.GetEmployeeInformation(objFPSUser.Employee_ID, rObjMessage)

          'If Not objEmployee Is Nothing Then
          '  objEmployee.Action = "UPDATE"
          '  objEmployee.Status = GeneralManager.GetStatusInactive
          '  EmployeeManager.InsertUpdateEmployee(objEmployee)
          'End If
        End If
      End If
    Next

  End Sub

  Public Shared Sub TransferICPUsers(ByVal rObjSystemAccess As SystemAccess, ByVal rStrNow As String, ByRef rObjMessage As MessageObject, Optional ByVal rBlnSendEmail As Boolean = True)
    Dim blnReturn As Boolean = False
    Dim lstICPUser As List(Of ICP) = New List(Of ICP)
    Dim strLog As StringBuilder = New StringBuilder()
    Dim dateNow As Date
    Dim strEmailSubject As String
    Dim strEmailMessage As String
    Dim strEmailFrom As String = GeneralManager.GetEmailAddress
    Dim strEmailRecepient As String
    Dim strEmailCC As String = ""
    Dim strPassword As String = ""
    Dim strURLLink As String = ""
    Dim strUserIDType As String = ""
    Dim strEmailNewAccountMessage As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountMessage")
    Dim strEmailNewAccountMessageApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountMessageApp")
    Dim strEmailNewAccountSubject As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountSubject")
    Dim strEmailNewAccountSubjectApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountSubjectApp")
    Dim strEmailUserUpdateMessageApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailUserUpdateMessageApp")
    Dim strEmailUserUpdateSubjectApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailUserUpdateSubjectApp")

    If IsDate(rStrNow) Then
      dateNow = Convert.ToDateTime(rStrNow)
    Else
      dateNow = DateTime.Now
    End If

    lstICPUser = ICPManager.GetUsers(rObjSystemAccess.System_Code, GeneralManager.GetTemporaryTable, "", "", "", "", rObjMessage, "")
    For j = 0 To lstICPUser.Count - 1
      Dim objICPUser As ICP = lstICPUser(j)
      objICPUser = ICPManager.GetUser(rObjSystemAccess.System_Code, GeneralManager.GetTemporaryTable, objICPUser.User_ID, rObjMessage)
      Dim dteEffective As Date = dateNow
      If objICPUser.Effective_Date <> "" Then dteEffective = DateTime.Parse(objICPUser.Effective_Date & " " & objICPUser.Effective_Time)

      If DateDiff(DateInterval.Second, dateNow, dteEffective) <= 0 And objICPUser.Approval_Status = GeneralManager.GetRequestStatusPendingEffectiveDate Then

        Dim objICPHistory As SystemAccess = SystemAccessManager.GetLastHistory(objICPUser.Employee_ID, rObjSystemAccess.System_Code, rObjMessage)
        strLog.AppendLine(rObjSystemAccess.System_Description & ": " & objICPUser.User_Login_ID)
        ICPManager.TransferUser(objICPUser)
        If objICPHistory.Request_Type <> GeneralManager.GetRequestDelete And objICPHistory.Request_Type <> GeneralManager.GetRequestDisable And objICPHistory.Request_Type <> GeneralManager.GetRequestDisable And rBlnSendEmail = True Then
          Dim objAppOwner As User = UserManager.GetUser(rObjSystemAccess.Approver1_By, rObjMessage)
          If objAppOwner IsNot Nothing And GeneralManager.GetCCAppOwnerInEmailNewAccountSetting() Then strEmailCC = objAppOwner.Email
          If objICPHistory.Request_Type = GeneralManager.GetRequestNew Then
            strEmailRecepient = getEmployeeEmail_bySystemUser(objICPUser)
            strPassword = ICPManager.ResetUserPassword(objICPUser.System_Code, "", objICPUser.User_ID, rObjMessage, False, objICPHistory.Created_By)
            strEmailSubject = strEmailNewAccountSubjectApp
            '--- Get the content of the Email template.

            strEmailMessage = strEmailNewAccountMessageApp
            'Replace the following with actual values
            strEmailSubject = strEmailSubject.Replace("<App>", rObjSystemAccess.System_Description)
            strEmailSubject = strEmailSubject.Replace("<UserID>", objICPUser.User_ID)
            strEmailSubject = strEmailSubject.Replace("<UserName>", objICPUser.User_Name)
            strEmailMessage = strEmailMessage.Replace("<App>", rObjSystemAccess.System_Description)
            If rObjSystemAccess.Summary <> "" Then
              strEmailMessage = strEmailMessage.Replace("<AppSummary>", "<br><br>" & rObjSystemAccess.Summary)
            Else
              strEmailMessage = strEmailMessage.Replace("<AppSummary>", rObjSystemAccess.Summary)
            End If
            strEmailMessage = strEmailMessage.Replace("<UserName>", objICPUser.User_Name)
            strEmailMessage = strEmailMessage.Replace("<UserID>", objICPUser.User_ID)
            If rObjSystemAccess.Password_Generate = GeneralManager.GetYesCode Then
              strEmailMessage = strEmailMessage.Replace("<Password>", strPassword)
            Else
              strEmailMessage = strEmailMessage.Replace("<Password>", rObjSystemAccess.Password_Type_Desc)
            End If

            'If objICPUser.User_ID <> "" Then GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeRequest, objICPHistory.Request_ID)
            If objICPUser.User_ID <> "" Then
              Dim objApproval As Approval = ApprovalManager.GetRequestForm(objICPHistory.Request_ID, rObjMessage)
              If objApproval IsNot Nothing Then
                GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage,
                                         objApproval.File_Content, objApproval.File_Name, objApproval.Content_Type,
                                         GeneralManager.GetTransTypeRequest, objICPHistory.Request_ID)
              Else
                GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage,
                                         GeneralManager.GetTransTypeRequest, objICPHistory.Request_ID)
              End If
            End If
          Else
            strEmailSubject = strEmailUserUpdateSubjectApp
            '--- Get the content of the Email template.
            strEmailMessage = strEmailUserUpdateMessageApp
            strEmailRecepient = getEmployeeEmail_bySystemUser(objICPUser)
            strPassword = ICPManager.ResetUserPassword(objICPUser.System_Code, "", objICPUser.User_ID, rObjMessage, True, objICPHistory.Created_By)

          End If
        ElseIf objICPHistory.Request_Type = GeneralManager.GetRequestDisable Then
          'Dim objEmployee As Employee
          'objEmployee = EmployeeManager.GetEmployeeInformation(objICPUser.Employee_ID, rObjMessage)

          'If Not objEmployee Is Nothing Then
          '  objEmployee.Action = "UPDATE"
          '  objEmployee.Status = GeneralManager.GetStatusInactive
          '  EmployeeManager.InsertUpdateEmployee(objEmployee)
          'End If
        End If
      End If
    Next


  End Sub

  Public Shared Sub TransferRMIUsers(ByVal rObjSystemAccess As SystemAccess, ByVal rStrNow As String, ByRef rObjMessage As MessageObject, Optional ByVal rBlnSendEmail As Boolean = True)
    Dim blnReturn As Boolean = False
    Dim lstRMIUser As List(Of RMI) = New List(Of RMI)
    Dim strLog As StringBuilder = New StringBuilder()
    Dim dateNow As Date
    Dim strEmailSubject As String
    Dim strEmailMessage As String
    Dim strEmailFrom As String = GeneralManager.GetEmailAddress
    Dim strEmailRecepient As String
    Dim strEmailCC As String = ""
    Dim strPassword As String = ""
    Dim strURLLink As String = ""
    Dim strUserIDType As String = ""
    Dim strEmailNewAccountMessage As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountMessage")
    Dim strEmailNewAccountMessageApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountMessageApp")
    Dim strEmailNewAccountSubject As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountSubject")
    Dim strEmailNewAccountSubjectApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountSubjectApp")
    Dim strEmailUserUpdateMessageApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailUserUpdateMessageApp")
    Dim strEmailUserUpdateSubjectApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailUserUpdateSubjectApp")

    If IsDate(rStrNow) Then
      dateNow = Convert.ToDateTime(rStrNow)
    Else
      dateNow = DateTime.Now
    End If

    lstRMIUser = RMIManager.GetUsers(rObjSystemAccess.System_Code, GeneralManager.GetTemporaryTable, "", "", "", "", "", rObjMessage, "")
    For j = 0 To lstRMIUser.Count - 1
      Dim objRMIUser As RMI = lstRMIUser(j)
      objRMIUser = RMIManager.GetUser(rObjSystemAccess.System_Code, GeneralManager.GetTemporaryTable, objRMIUser.User_ID, rObjMessage)
      Dim dteEffective As Date = dateNow
      If objRMIUser.Effective_Date <> "" Then dteEffective = DateTime.Parse(objRMIUser.Effective_Date & " " & objRMIUser.Effective_Time)
      If DateDiff(DateInterval.Second, dateNow, dteEffective) <= 0 And objRMIUser.Approval_Status = GeneralManager.GetRequestStatusPendingEffectiveDate Then

        Dim objRMIHistory As SystemAccess = SystemAccessManager.GetLastHistory(objRMIUser.Employee_ID, rObjSystemAccess.System_Code, rObjMessage)
        strLog.AppendLine(rObjSystemAccess.System_Description & ": " & objRMIUser.User_Login_ID)
        RMIManager.TransferUser(objRMIUser)
        If objRMIHistory.Request_Type <> GeneralManager.GetRequestDelete And objRMIHistory.Request_Type <> GeneralManager.GetRequestDisable And objRMIHistory.Request_Type <> GeneralManager.GetRequestDisable And rBlnSendEmail = True Then
          Dim objAppOwner As User = UserManager.GetUser(rObjSystemAccess.Approver1_By, rObjMessage)
          If objAppOwner IsNot Nothing And GeneralManager.GetCCAppOwnerInEmailNewAccountSetting() Then strEmailCC = objAppOwner.Email
          If objRMIHistory.Request_Type = GeneralManager.GetRequestNew Then
            strEmailRecepient = getEmployeeEmail_bySystemUser(objRMIUser)
            strPassword = RMIManager.ResetUserPassword(objRMIUser.System_Code, "", objRMIUser.User_ID, rObjMessage, False)
            strEmailSubject = strEmailNewAccountSubjectApp
            '--- Get the content of the Email template.
            strEmailMessage = strEmailNewAccountMessageApp

          Else
            strEmailSubject = strEmailUserUpdateSubjectApp
            '--- Get the content of the Email template.
            strEmailMessage = strEmailUserUpdateMessageApp
            strEmailRecepient = getEmployeeEmail_bySystemUser(objRMIUser)
          End If

          'Replace the following with actual values
          strEmailSubject = strEmailSubject.Replace("<App>", rObjSystemAccess.System_Description)
          strEmailSubject = strEmailSubject.Replace("<UserID>", objRMIUser.User_ID)
          strEmailSubject = strEmailSubject.Replace("<UserName>", objRMIUser.User_Name)
          strEmailMessage = strEmailMessage.Replace("<App>", rObjSystemAccess.System_Description)
          If rObjSystemAccess.Summary <> "" Then
            strEmailMessage = strEmailMessage.Replace("<AppSummary>", "<br><br>" & rObjSystemAccess.Summary)
          Else
            strEmailMessage = strEmailMessage.Replace("<AppSummary>", rObjSystemAccess.Summary)
          End If
          strEmailMessage = strEmailMessage.Replace("<UserID>", objRMIUser.User_ID)
          strEmailMessage = strEmailMessage.Replace("<UserName>", objRMIUser.User_Name)
          If rObjSystemAccess.Password_Generate = GeneralManager.GetYesCode Then
            strEmailMessage = strEmailMessage.Replace("<Password>", strPassword)
          Else
            strEmailMessage = strEmailMessage.Replace("<Password>", rObjSystemAccess.Password_Type_Desc)
          End If

          'If objRMIUser.User_ID <> "" Then GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeRequest, objRMIHistory.Request_ID)
          If objRMIUser.User_ID <> "" Then
            Dim objApproval As Approval = ApprovalManager.GetRequestForm(objRMIHistory.Request_ID, rObjMessage)
            If objApproval IsNot Nothing Then
              GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage,
                                       objApproval.File_Content, objApproval.File_Name, objApproval.Content_Type,
                                       GeneralManager.GetTransTypeRequest, objRMIHistory.Request_ID)
            Else
              GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage,
                                       GeneralManager.GetTransTypeRequest, objRMIHistory.Request_ID)
            End If
          End If
        ElseIf objRMIHistory.Request_Type = GeneralManager.GetRequestDisable Then
          'Dim objEmployee As Employee
          'objEmployee = EmployeeManager.GetEmployeeInformation(objRMIUser.Employee_ID, rObjMessage)

          'If Not objEmployee Is Nothing Then
          '  objEmployee.Action = "UPDATE"
          '  objEmployee.Status = GeneralManager.GetStatusInactive
          '  EmployeeManager.InsertUpdateEmployee(objEmployee)
          'End If
        End If
      End If
    Next

  End Sub

  Public Shared Sub TransferHDPUsers(ByVal rObjSystemAccess As SystemAccess, ByVal rStrNow As String, ByRef rObjMessage As MessageObject, Optional ByVal rBlnSendEmail As Boolean = True)
    Dim blnReturn As Boolean = False
    Dim lstHDPUser As List(Of HDP) = New List(Of HDP)
    Dim strLog As StringBuilder = New StringBuilder()
    Dim dateNow As Date
    Dim strEmailSubject As String
    Dim strEmailMessage As String
    Dim strEmailFrom As String = GeneralManager.GetEmailAddress
    Dim strEmailRecepient As String
    Dim strEmailCC As String = ""
    Dim strPassword As String = ""
    Dim strURLLink As String = ""
    Dim strUserIDType As String = ""
    Dim strEmailNewAccountMessage As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountMessage")
    Dim strEmailNewAccountMessageApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountMessageApp")
    Dim strEmailNewAccountSubject As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountSubject")
    Dim strEmailNewAccountSubjectApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountSubjectApp")
    Dim strEmailUserUpdateMessageApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailUserUpdateMessageApp")
    Dim strEmailUserUpdateSubjectApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailUserUpdateSubjectApp")

    If IsDate(rStrNow) Then
      dateNow = Convert.ToDateTime(rStrNow)
    Else
      dateNow = DateTime.Now
    End If

    Dim blnHDPUserFound As Boolean = False
    strURLLink = rObjSystemAccess.Remark
    lstHDPUser = HDPManager.GetUsers(rObjSystemAccess.System_Code, GeneralManager.GetTemporaryTable, "", "", "", "", "", "", "", rObjMessage, "")
    For j = 0 To lstHDPUser.Count - 1
      blnHDPUserFound = True
      Dim objHDPUser As HDP = lstHDPUser(j)
      objHDPUser = HDPManager.GetUser(rObjSystemAccess.System_Code, GeneralManager.GetTemporaryTable, objHDPUser.Employee_ID, rObjMessage)
      Dim dteEffective As Date = dateNow
      If objHDPUser.Effective_Date <> "" Then dteEffective = DateTime.Parse(objHDPUser.Effective_Date & " " & objHDPUser.Effective_Time)
      If DateDiff(DateInterval.Second, dateNow, dteEffective) <= 0 And objHDPUser.Approval_Status = GeneralManager.GetRequestStatusPendingEffectiveDate Then

        Dim strAccountID As String = ""
        If rObjSystemAccess.UserID_Format = "1" Then
          strAccountID = objHDPUser.Employee_ID
        ElseIf rObjSystemAccess.UserID_Format = "2" Then
          strAccountID = objHDPUser.Email
        Else
          strAccountID = IIf(objHDPUser.User_Login_ID <> "", objHDPUser.User_Login_ID, objHDPUser.Employee_ID)
        End If

        Dim objHDPHistory As SystemAccess = SystemAccessManager.GetLastHistory(objHDPUser.Employee_ID, rObjSystemAccess.System_Code, rObjMessage)
        If rObjSystemAccess.UserID_Format = "2" Then
          objHDPHistory = SystemAccessManager.GetLastHistory(objHDPUser.Employee_ID, rObjSystemAccess.System_Code, rObjMessage)
        End If
        strLog.AppendLine(rObjSystemAccess.System_Description & ": " & objHDPUser.User_Login_ID)
        HDPManager.TransferUser(objHDPUser)

        If objHDPHistory.Request_Type <> GeneralManager.GetRequestDelete And objHDPHistory.Request_Type <> GeneralManager.GetRequestDisable And objHDPHistory.Request_Type <> GeneralManager.GetRequestDisable And rBlnSendEmail = True Then
          Dim objAppOwner As User = UserManager.GetUser(rObjSystemAccess.Approver1_By, rObjMessage)
          If objAppOwner IsNot Nothing And GeneralManager.GetCCAppOwnerInEmailNewAccountSetting() Then strEmailCC = objAppOwner.Email
          If objHDPHistory.Request_Type = GeneralManager.GetRequestNew Then
            strEmailRecepient = getEmployeeEmail_bySystemUser(objHDPUser)
            strEmailSubject = strEmailNewAccountSubjectApp
            '--- Get the content of the Email template.
            strEmailMessage = Resources.HDPMessage.EmailNewAccountMessageHDP
            If rObjSystemAccess.UserID_Format = "2" Then
              strPassword = "login computer password"
            Else
              strPassword = HDPManager.DecryptPassword(objHDPUser.Password)
            End If

          Else
            strEmailSubject = strEmailUserUpdateSubjectApp
            '--- Get the content of the Email template.
            strEmailMessage = Resources.HDPMessage.EmailUserUpdateMessageHDP
            strEmailRecepient = getEmployeeEmail_bySystemUser(objHDPUser)
          End If

          'Replace the following with actual values
          strEmailSubject = strEmailSubject.Replace("<App>", rObjSystemAccess.System_Description)
          strEmailSubject = strEmailSubject.Replace("<UserID>", strAccountID)
          strEmailSubject = strEmailSubject.Replace("<UserName>", objHDPUser.User_Name)

          strEmailMessage = strEmailMessage.Replace("<UserID>", strAccountID)
          strEmailMessage = strEmailMessage.Replace("<App>", rObjSystemAccess.System_Description)
          If rObjSystemAccess.Summary <> "" Then
            strEmailMessage = strEmailMessage.Replace("<AppSummary>", "<br><br>" & rObjSystemAccess.Summary)
          Else
            strEmailMessage = strEmailMessage.Replace("<AppSummary>", rObjSystemAccess.Summary)
          End If
          If rObjSystemAccess.Password_Generate = GeneralManager.GetYesCode Then
            strEmailMessage = strEmailMessage.Replace("<Password>", strPassword)
          Else
            strEmailMessage = strEmailMessage.Replace("<Password>", rObjSystemAccess.Password_Type_Desc)
          End If

          strEmailMessage = strEmailMessage.Replace("<UserName>", objHDPUser.User_Name)
          strEmailMessage = strEmailMessage.Replace("<URLLink>", strURLLink)
          'If objHDPUser.User_ID <> 0 Then GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeRequest, objHDPHistory.Request_ID)
          If objHDPUser.User_ID <> 0 Then
            Dim objApproval As Approval = ApprovalManager.GetRequestForm(objHDPHistory.Request_ID, rObjMessage)
            If objApproval IsNot Nothing Then
              GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage,
                                       objApproval.File_Content, objApproval.File_Name, objApproval.Content_Type,
                                       GeneralManager.GetTransTypeRequest, objHDPHistory.Request_ID)
            Else
              GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage,
                                       GeneralManager.GetTransTypeRequest, objHDPHistory.Request_ID)
            End If
          End If
        ElseIf objHDPHistory.Request_Type = GeneralManager.GetRequestDisable Then
          'Dim objEmployee As Employee
          'objEmployee = EmployeeManager.GetEmployeeInformation(objHDPUser.Employee_ID, rObjMessage)

          'If Not objEmployee Is Nothing Then
          '  objEmployee.Action = "UPDATE"
          '  objEmployee.Status = GeneralManager.GetStatusInactive
          '  EmployeeManager.InsertUpdateEmployee(objEmployee)
          'End If
        End If
      End If
    Next

    strEmailCC = ""
    'FOR TECHNICIAN
    lstHDPUser = HDPManager.GetTechnicians(rObjSystemAccess.System_Code, GeneralManager.GetTemporaryTable, "", "", "", "", "", "", "", "", rObjMessage, "")
    For j = 0 To lstHDPUser.Count - 1
      blnHDPUserFound = True
      Dim objHDPUser As HDP = lstHDPUser(j)
      objHDPUser = HDPManager.GetTechnician(rObjSystemAccess.System_Code, GeneralManager.GetTemporaryTable, objHDPUser.User_ID, rObjMessage)
      Dim dteEffective As Date = dateNow
      If objHDPUser.Effective_Date <> "" Then dteEffective = DateTime.Parse(objHDPUser.Effective_Date & " " & objHDPUser.Effective_Time)
      If DateDiff(DateInterval.Second, dateNow, dteEffective) <= 0 And objHDPUser.Approval_Status = GeneralManager.GetRequestStatusPendingEffectiveDate Then

        Dim objHDPHistory As SystemAccess = SystemAccessManager.GetLastHistory(objHDPUser.Employee_ID, rObjSystemAccess.System_Code, rObjMessage)
        strLog.AppendLine(rObjSystemAccess.System_Description & ": " & objHDPUser.User_Login_ID)
        HDPManager.TransferTechnician(objHDPUser)
        If objHDPHistory.Request_Type <> GeneralManager.GetRequestDelete And objHDPHistory.Request_Type <> GeneralManager.GetRequestDisable And objHDPHistory.Request_Type <> GeneralManager.GetRequestDisable Then 'And rBlnSendEmail = True Then
          Dim objAppOwner As User = UserManager.GetUser(rObjSystemAccess.Approver1_By, rObjMessage)
          If objAppOwner IsNot Nothing And GeneralManager.GetCCAppOwnerInEmailNewAccountSetting() Then strEmailCC = objAppOwner.Email
          If objHDPHistory.Request_Type = GeneralManager.GetRequestNew Then
            strEmailRecepient = getEmployeeEmail_bySystemUser(objHDPUser)
            strEmailSubject = strEmailNewAccountSubjectApp
            '--- Get the content of the Email template.
            strEmailMessage = Resources.HDPMessage.EmailNewTechnicianAccountMessageHDP
            strPassword = HDPManager.DecryptPassword(objHDPUser.Password)
          Else
            strEmailSubject = strEmailUserUpdateSubjectApp
            '--- Get the content of the Email template.
            strEmailMessage = Resources.HDPMessage.EmailTechnicianUpdateMessageHDP
            strEmailRecepient = getEmployeeEmail_bySystemUser(objHDPUser)
          End If

          Dim strLoginName As String = ""
          Dim objEmployee As Employee = Nothing
          objEmployee = EmployeeManager.GetEmployee(objHDPUser.User_Login_ID, rObjMessage)
          If objEmployee IsNot Nothing Then strLoginName = objHDPUser.Email.Substring(0, objHDPUser.Email.IndexOf("@"))

          'Replace the following with actual values
          strEmailSubject = strEmailSubject.Replace("<App>", rObjSystemAccess.System_Description)

          strEmailSubject = strEmailSubject.Replace("<UserID>", objHDPUser.User_Login_ID)
          strEmailMessage = strEmailMessage.Replace("<UserID>", IIf(strLoginName = "", objHDPUser.User_Login_ID, strLoginName))
          strEmailMessage = strEmailMessage.Replace("<Technician>", Resources.HDPCaption.Technician)

          strEmailSubject = strEmailSubject.Replace("<UserName>", objHDPUser.User_Name)
          strEmailMessage = strEmailMessage.Replace("<App>", rObjSystemAccess.System_Description)
          If rObjSystemAccess.Summary <> "" Then
            strEmailMessage = strEmailMessage.Replace("<AppSummary>", "<br><br>" & rObjSystemAccess.Summary)
          Else
            strEmailMessage = strEmailMessage.Replace("<AppSummary>", rObjSystemAccess.Summary)
          End If
          If rObjSystemAccess.Password_Generate = GeneralManager.GetYesCode Then
            strEmailMessage = strEmailMessage.Replace("<Password>", strPassword)
          Else
            strEmailMessage = strEmailMessage.Replace("<Password>", rObjSystemAccess.Password_Type_Desc)
          End If



          strEmailMessage = strEmailMessage.Replace("<UserName>", objHDPUser.User_Name)
          strEmailMessage = strEmailMessage.Replace("<URLLink>", strURLLink)
          'If objHDPUser.User_ID <> 0 Then GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeRequest, objHDPHistory.Request_ID)
          If objHDPUser.User_ID <> 0 Then
            Dim objApproval As Approval = ApprovalManager.GetRequestForm(objHDPHistory.Request_ID, rObjMessage)
            If objApproval IsNot Nothing Then
              GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage,
                                       objApproval.File_Content, objApproval.File_Name, objApproval.Content_Type,
                                       GeneralManager.GetTransTypeRequest, objHDPHistory.Request_ID)
            Else
              GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage,
                                       GeneralManager.GetTransTypeRequest, objHDPHistory.Request_ID)
            End If
          End If

        ElseIf objHDPHistory.Request_Type = GeneralManager.GetRequestDisable Then
          'Dim objEmployee As Employee
          'objEmployee = EmployeeManager.GetEmployeeInformation(objHDPUser.Employee_ID, rObjMessage)

          'If Not objEmployee Is Nothing Then
          '  objEmployee.Action = "UPDATE"
          '  objEmployee.Status = GeneralManager.GetStatusInactive
          '  EmployeeManager.InsertUpdateEmployee(objEmployee)
          'End If
        End If
      End If
    Next

    If blnHDPUserFound = True Then
      'Dim objWebRequest As HttpWebRequest = WebRequest.Create("http://192.168.42.231:6470/Admin/RefreshStaticData.aspx")
      Dim objWebRequest As HttpWebRequest = WebRequest.Create(rObjSystemAccess.Remark & "/Admin/RefreshStaticData.aspx")
      objWebRequest.GetResponse()
    End If

  End Sub

  Public Shared Sub TransferICTSUsers(ByVal rObjSystemAccess As SystemAccess, ByVal rStrNow As String, ByRef rObjMessage As MessageObject, Optional ByVal rBlnSendEmail As Boolean = True)
    Dim blnReturn As Boolean = False
    Dim lstICTSUser As List(Of ICTS) = New List(Of ICTS)
    Dim strLog As StringBuilder = New StringBuilder()
    Dim dateNow As Date
    Dim strEmailSubject As String
    Dim strEmailMessage As String
    Dim strEmailFrom As String = GeneralManager.GetEmailAddress
    Dim strEmailRecepient As String
    Dim strEmailCC As String = ""
    Dim strPassword As String = ""
    Dim strURLLink As String = ""
    Dim strUserIDType As String = ""
    Dim strDomainURL As String = ""
    Dim strEmailNewAccountMessage As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountMessage")
    Dim strEmailNewAccountMessageApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountMessageApp")
    Dim strEmailNewAccountSubject As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountSubject")
    Dim strEmailNewAccountSubjectApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountSubjectApp")
    Dim strEmailUserUpdateMessageApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailUserUpdateMessageApp")
    Dim strEmailUserUpdateSubjectApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailUserUpdateSubjectApp")

    If IsDate(rStrNow) Then
      dateNow = Convert.ToDateTime(rStrNow)
    Else
      dateNow = DateTime.Now
    End If

    lstICTSUser = ICTSManager.GetUsers(rObjSystemAccess.System_Code, GeneralManager.GetTemporaryTable, "", "", "", rObjMessage, "")
    For j = 0 To lstICTSUser.Count - 1
      Dim objUser As ICTS = lstICTSUser(j)
      objUser = ICTSManager.GetUser(rObjSystemAccess.System_Code, GeneralManager.GetTemporaryTable, objUser.User_ID, rObjMessage)

      Dim dteEffective As Date = dateNow
      If objUser.Effective_Date <> "" Then dteEffective = DateTime.Parse(objUser.Effective_Date & " " & objUser.Effective_Time)
      If DateDiff(DateInterval.Second, dateNow, dteEffective) <= 0 And objUser.Approval_Status = GeneralManager.GetRequestStatusPendingEffectiveDate Then

        Dim objUserHistory As SystemAccess = SystemAccessManager.GetLastHistory(objUser.Employee_ID, rObjSystemAccess.System_Code, rObjMessage)
        strLog.AppendLine(rObjSystemAccess.System_Description & ": " & objUser.User_Login_ID)
        ICTSManager.TransferUser(objUser)
        If objUserHistory.Request_Type <> GeneralManager.GetRequestDelete And objUserHistory.Request_Type <> GeneralManager.GetRequestDisable And objUserHistory.Request_Type <> GeneralManager.GetRequestDisable And rBlnSendEmail = True Then
          Dim objAppOwner As User = UserManager.GetUser(rObjSystemAccess.Approver1_By, rObjMessage)
          If objAppOwner IsNot Nothing And GeneralManager.GetCCAppOwnerInEmailNewAccountSetting() Then strEmailCC = objAppOwner.Email
          If objUserHistory.Request_Type = GeneralManager.GetRequestNew Then
            strEmailRecepient = getEmployeeEmail_bySystemUser(objUser)
            strPassword = "[email password]"
            strEmailSubject = strEmailNewAccountSubjectApp
            '--- Get the content of the Email template.
            strEmailMessage = strEmailNewAccountMessage
            strDomainURL = rObjSystemAccess.Remark
            strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)
          Else
            strEmailSubject = strEmailUserUpdateSubjectApp
            '--- Get the content of the Email template.
            strEmailMessage = strEmailUserUpdateMessageApp
            strEmailRecepient = getEmployeeEmail_bySystemUser(objUser)
          End If

          'Replace the following with actual values
          strEmailSubject = strEmailSubject.Replace("<App>", rObjSystemAccess.System_Description)
          strEmailSubject = strEmailSubject.Replace("<UserID>", objUser.User_ID)
          strEmailSubject = strEmailSubject.Replace("<UserName>", objUser.User_Name)
          strEmailMessage = strEmailMessage.Replace("<App>", rObjSystemAccess.System_Description)
          If rObjSystemAccess.Summary <> "" Then
            strEmailMessage = strEmailMessage.Replace("<AppSummary>", "<br><br>" & rObjSystemAccess.Summary)
          Else
            strEmailMessage = strEmailMessage.Replace("<AppSummary>", rObjSystemAccess.Summary)
          End If
          strEmailMessage = strEmailMessage.Replace("<UserID>", objUser.User_ID)
          strEmailMessage = strEmailMessage.Replace("<UserName>", objUser.User_Name)
          If rObjSystemAccess.Password_Generate = GeneralManager.GetYesCode Then
            strEmailMessage = strEmailMessage.Replace("<Password>", strPassword)
          Else
            strEmailMessage = strEmailMessage.Replace("<Password>", rObjSystemAccess.Password_Type_Desc)
          End If


          'If objUser.User_ID <> "" Then GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeRequest, objUserHistory.Request_ID)
          If objUser.User_ID <> "" Then
            Dim objApproval As Approval = ApprovalManager.GetRequestForm(objUserHistory.Request_ID, rObjMessage)
            If objApproval IsNot Nothing Then
              GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage,
                                       objApproval.File_Content, objApproval.File_Name, objApproval.Content_Type,
                                       GeneralManager.GetTransTypeRequest, objUserHistory.Request_ID)
            Else
              GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage,
                                       GeneralManager.GetTransTypeRequest, objUserHistory.Request_ID)
            End If
          End If

        ElseIf objUserHistory.Request_Type = GeneralManager.GetRequestDisable Then
          'Dim objEmployee As Employee
          'objEmployee = EmployeeManager.GetEmployeeInformation(objUser.Employee_ID, rObjMessage)

          'If Not objEmployee Is Nothing Then
          '  objEmployee.Action = "UPDATE"
          '  objEmployee.Status = GeneralManager.GetStatusInactive
          '  EmployeeManager.InsertUpdateEmployee(objEmployee)
          'End If
        End If
      End If
    Next



  End Sub

  Public Shared Sub TransferEPSUsers(ByVal rObjSystemAccess As SystemAccess, ByVal rStrNow As String, ByRef rObjMessage As MessageObject, Optional ByVal rBlnSendEmail As Boolean = True)
    Dim blnReturn As Boolean = False
    Dim lstEPSUser As List(Of EPS) = New List(Of EPS)
    Dim strLog As StringBuilder = New StringBuilder()
    Dim dateNow As Date
    Dim strEmailSubject As String
    Dim strEmailMessage As String
    Dim strEmailFrom As String = GeneralManager.GetEmailAddress
    Dim strEmailRecepient As String
    Dim strEmailCC As String = ""
    Dim strPassword As String = ""
    Dim strURLLink As String = ""
    Dim strUserIDType As String = ""
    Dim strDomainURL As String = ""
    Dim strEmailNewAccountMessage As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountMessage")
    Dim strEmailNewAccountMessageApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountMessageApp")
    Dim strEmailNewAccountSubject As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountSubject")
    Dim strEmailNewAccountSubjectApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountSubjectApp")
    Dim strEmailUserUpdateMessageApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailUserUpdateMessageApp")
    Dim strEmailUserUpdateSubjectApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailUserUpdateSubjectApp")

    If IsDate(rStrNow) Then
      dateNow = Convert.ToDateTime(rStrNow)
    Else
      dateNow = DateTime.Now
    End If

    lstEPSUser = EPSManager.GetUsers(rObjSystemAccess.System_Code, GeneralManager.GetTemporaryTable, "", "", "", rObjMessage, "")
    For j = 0 To lstEPSUser.Count - 1
      Dim objUser As EPS = lstEPSUser(j)
      objUser = EPSManager.GetUser(rObjSystemAccess.System_Code, GeneralManager.GetTemporaryTable, objUser.User_ID, rObjMessage)
      '--- check effective date
      Dim dteEffective As Date = dateNow
      If objUser.Effective_Date <> "" Then dteEffective = DateTime.Parse(objUser.Effective_Date & " " & objUser.Effective_Time)
      If DateDiff(DateInterval.Second, dateNow, dteEffective) <= 0 And objUser.Approval_Status = GeneralManager.GetRequestStatusPendingEffectiveDate Then

        '--- transfer from temp to user_head
        Dim objUserHistory As SystemAccess = SystemAccessManager.GetLastHistory(objUser.Employee_ID, rObjSystemAccess.System_Code, rObjMessage)
        strLog.AppendLine(rObjSystemAccess.System_Description & ": " & objUser.User_Login_ID)
        EPSManager.TransferUser(objUser)

        '--- send login details to user
        If objUserHistory.Request_Type <> GeneralManager.GetRequestDelete And objUserHistory.Request_Type <> GeneralManager.GetRequestDisable And objUserHistory.Request_Type <> GeneralManager.GetRequestDisable And rBlnSendEmail = True Then
          Dim objAppOwner As User = UserManager.GetUser(rObjSystemAccess.Approver1_By, rObjMessage)
          If objAppOwner IsNot Nothing And GeneralManager.GetCCAppOwnerInEmailNewAccountSetting() Then strEmailCC = objAppOwner.Email
          If objUserHistory.Request_Type = GeneralManager.GetRequestNew Then
            strEmailRecepient = getEmployeeEmail_bySystemUser(objUser)
            strPassword = "[email password]"
            strEmailSubject = strEmailNewAccountSubjectApp
            strEmailMessage = strEmailNewAccountMessage
            strDomainURL = rObjSystemAccess.Remark
            strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)
          Else
            strEmailSubject = strEmailUserUpdateSubjectApp
            strEmailMessage = strEmailUserUpdateMessageApp
            strEmailRecepient = getEmployeeEmail_bySystemUser(objUser)
          End If

          'Replace the following with actual values
          strEmailSubject = strEmailSubject.Replace("<App>", rObjSystemAccess.System_Description)
          strEmailSubject = strEmailSubject.Replace("<UserID>", objUser.User_Login_ID)
          strEmailSubject = strEmailSubject.Replace("<UserName>", objUser.User_Name)
          strEmailMessage = strEmailMessage.Replace("<App>", rObjSystemAccess.System_Description)
          If rObjSystemAccess.Summary <> "" Then
            strEmailMessage = strEmailMessage.Replace("<AppSummary>", "<br><br>" & rObjSystemAccess.Summary)
          Else
            strEmailMessage = strEmailMessage.Replace("<AppSummary>", rObjSystemAccess.Summary)
          End If
          strEmailMessage = strEmailMessage.Replace("<UserID>", objUser.User_Login_ID)
          strEmailMessage = strEmailMessage.Replace("<UserName>", objUser.User_Name)
          strEmailMessage = strEmailMessage.Replace("<Password>", strPassword)
          'If objUser.User_Login_ID <> "" Then GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeRequest, objUser.Request_ID)
          If objUser.User_Login_ID <> "" Then
            Dim objApproval As Approval = ApprovalManager.GetRequestForm(objUserHistory.Request_ID, rObjMessage)
            If objApproval IsNot Nothing Then
              GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage,
                                       objApproval.File_Content, objApproval.File_Name, objApproval.Content_Type,
                                       GeneralManager.GetTransTypeRequest, objUserHistory.Request_ID)
            Else
              GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage,
                                       GeneralManager.GetTransTypeRequest, objUserHistory.Request_ID)
            End If
          End If
        ElseIf objUser.Request_Type = GeneralManager.GetRequestDisable Then
          'Dim objEmployee As Employee
          'objEmployee = EmployeeManager.GetEmployeeInformation(objStandardUser.Employee_ID, rObjMessage)

          'If Not objEmployee Is Nothing Then
          '  objEmployee.Action = "UPDATE"
          '  objEmployee.Status = GeneralManager.GetStatusInactive
          '  EmployeeManager.InsertUpdateEmployee(objEmployee)
          'End If
        End If
      End If
    Next

  End Sub

  Public Shared Sub TransferStandardUsers(ByVal rObjSystemAccess As SystemAccess, ByVal rStrNow As String, ByRef rObjMessage As MessageObject, Optional ByVal rBlnSendEmail As Boolean = True)
    Dim blnReturn As Boolean = False
    Dim lstStandardUser As List(Of StandardUser) = New List(Of StandardUser)
    Dim strLog As StringBuilder = New StringBuilder()
    Dim dateNow As Date
    Dim strEmailSubject As String
    Dim strEmailMessage As String
    Dim strEmailFrom As String = GeneralManager.GetEmailAddress
    Dim strEmailRecepient As String
    Dim strEmailCC As String = ""
    Dim strPassword As String = ""
    Dim strURLLink As String = ""
    Dim strUserIDType As String = ""
    Dim strDomainURL As String = ""
    Dim strEmailNewAccountMessage As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountMessage")
    Dim strEmailNewAccountMessageApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountMessageApp")
    Dim strEmailNewAccountSubject As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountSubject")
    Dim strEmailNewAccountSubjectApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountSubjectApp")
    Dim strEmailUserUpdateMessageApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailUserUpdateMessageApp")
    Dim strEmailUserUpdateSubjectApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailUserUpdateSubjectApp")

    If IsDate(rStrNow) Then
      dateNow = Convert.ToDateTime(rStrNow)
    Else
      dateNow = DateTime.Now
    End If

    lstStandardUser = StandardUserManager.GetUsers(rObjSystemAccess.System_Code, GeneralManager.GetTemporaryTable, "", "", "", rObjMessage, "")
    For j = 0 To lstStandardUser.Count - 1
      Dim objStandardUser As StandardUser = lstStandardUser(j)
      objStandardUser = StandardUserManager.GetUser(rObjSystemAccess.System_Code, GeneralManager.GetTemporaryTable, objStandardUser.User_ID, rObjMessage)

      Dim dteEffective As Date = dateNow
      If objStandardUser.Effective_Date <> "" Then dteEffective = DateTime.Parse(objStandardUser.Effective_Date & " " & objStandardUser.Effective_Time)
      If DateDiff(DateInterval.Second, dateNow, dteEffective) <= 0 And objStandardUser.Approval_Status = GeneralManager.GetRequestStatusPendingEffectiveDate Then

        Dim objStandardUserHistory As SystemAccess = SystemAccessManager.GetLastHistory(objStandardUser.Employee_ID, rObjSystemAccess.System_Code, rObjMessage)
        strLog.AppendLine(rObjSystemAccess.System_Description & ": " & objStandardUser.User_Login_ID)
        StandardUserManager.TransferUser(objStandardUser)
        If objStandardUserHistory.Request_Type <> GeneralManager.GetRequestDelete And objStandardUserHistory.Request_Type <> GeneralManager.GetRequestDisable And objStandardUserHistory.Request_Type <> GeneralManager.GetRequestDisable And rBlnSendEmail = True Then
          Dim objAppOwner As User = UserManager.GetUser(rObjSystemAccess.Approver1_By, rObjMessage)
          If objAppOwner IsNot Nothing And GeneralManager.GetCCAppOwnerInEmailNewAccountSetting() Then strEmailCC = objAppOwner.Email
          If objStandardUserHistory.Request_Type = GeneralManager.GetRequestNew Then
            Dim blnUAM As Boolean = False
            If rObjSystemAccess.Conn_DatabaseName.Contains("UserAccessManagement") Then
              strDomainURL = GeneralManager.GetAbsoluteUrl("~/Login.aspx")
              blnUAM = True
            Else
              strDomainURL = rObjSystemAccess.Remark
            End If

            strEmailRecepient = getEmployeeEmail_bySystemUser(objStandardUser)
            If GeneralManager.GetSystemLoginMode = GeneralManager.GetSystemLoginModeEMAIL And blnUAM Then
              strPassword = "[email password]"
            Else
              strPassword = StandardUserManager.ResetUserPassword(objStandardUser.System_Code, "", objStandardUser.User_ID, rObjMessage, False)
            End If
            strEmailSubject = strEmailNewAccountSubjectApp
            '--- Get the content of the Email template.
            strEmailMessage = strEmailNewAccountMessage
            strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)
          Else
            strEmailSubject = strEmailUserUpdateSubjectApp
            '--- Get the content of the Email template.
            strEmailMessage = strEmailUserUpdateMessageApp
            strEmailRecepient = getEmployeeEmail_bySystemUser(objStandardUser)
            If rObjSystemAccess.Conn_DatabaseName.Contains("UserAccessManagement") Then
              strEmailMessage = strEmailUserUpdateMessageApp
            End If
          End If

          'Replace the following with actual values
          strEmailSubject = strEmailSubject.Replace("<App>", rObjSystemAccess.System_Description)
          strEmailSubject = strEmailSubject.Replace("<UserID>", objStandardUser.User_ID)
          strEmailSubject = strEmailSubject.Replace("<UserName>", objStandardUser.User_Name)
          strEmailMessage = strEmailMessage.Replace("<App>", rObjSystemAccess.System_Description)
          If rObjSystemAccess.Summary <> "" Then
            strEmailMessage = strEmailMessage.Replace("<AppSummary>", "<br><br>" & rObjSystemAccess.Summary)
          Else
            strEmailMessage = strEmailMessage.Replace("<AppSummary>", rObjSystemAccess.Summary)
          End If
          strEmailMessage = strEmailMessage.Replace("<UserID>", objStandardUser.User_ID)
          strEmailMessage = strEmailMessage.Replace("<UserName>", objStandardUser.User_Name)
          If rObjSystemAccess.Password_Generate = GeneralManager.GetYesCode Then
            strEmailMessage = strEmailMessage.Replace("<Password>", strPassword)
          Else
            strEmailMessage = strEmailMessage.Replace("<Password>", rObjSystemAccess.Password_Type_Desc)
          End If


          'If objStandardUser.User_ID <> "" Then GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeRequest, objStandardUserHistory.Request_ID)
          If objStandardUser.User_ID <> "" Then
            Dim objApproval As Approval = ApprovalManager.GetRequestForm(objStandardUserHistory.Request_ID, rObjMessage)
            If objApproval IsNot Nothing Then
              GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage,
                                       objApproval.File_Content, objApproval.File_Name, objApproval.Content_Type,
                                       GeneralManager.GetTransTypeRequest, objStandardUserHistory.Request_ID)
            Else
              GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage,
                                       GeneralManager.GetTransTypeRequest, objStandardUserHistory.Request_ID)
            End If
          End If
        ElseIf objStandardUserHistory.Request_Type = GeneralManager.GetRequestDisable Then
          'Dim objEmployee As Employee
          'objEmployee = EmployeeManager.GetEmployeeInformation(objStandardUser.Employee_ID, rObjMessage)

          'If Not objEmployee Is Nothing Then
          '  objEmployee.Action = "UPDATE"
          '  objEmployee.Status = GeneralManager.GetStatusInactive
          '  EmployeeManager.InsertUpdateEmployee(objEmployee)
          'End If
        End If
      End If
    Next

  End Sub

  Public Shared Sub TransferNCTSUsers(ByVal rObjSystemAccess As SystemAccess, ByVal rStrNow As String, ByRef rObjMessage As MessageObject, Optional ByVal rBlnSendEmail As Boolean = True)
    Dim blnReturn As Boolean = False
    Dim lstNCTSUser As List(Of NCTS) = New List(Of NCTS)
    Dim strLog As StringBuilder = New StringBuilder()
    Dim dateNow As Date
    Dim strEmailSubject As String
    Dim strEmailMessage As String
    Dim strEmailFrom As String = GeneralManager.GetEmailAddress
    Dim strEmailRecepient As String
    Dim strPassword As String = ""
    Dim strURLLink As String = ""
    Dim strUserIDType As String = ""
    Dim strDomainURL As String = ""
    Dim strEmailCC As String = ""
    Dim strEmailNewAccountMessage As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountMessage")
    Dim strEmailNewAccountMessageApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountMessageApp")
    Dim strEmailNewAccountSubject As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountSubject")
    Dim strEmailNewAccountSubjectApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountSubjectApp")
    Dim strEmailUserUpdateMessageApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailUserUpdateMessageApp")
    Dim strEmailUserUpdateSubjectApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailUserUpdateSubjectApp")

    If IsDate(rStrNow) Then
      dateNow = Convert.ToDateTime(rStrNow)
    Else
      dateNow = DateTime.Now
    End If

    lstNCTSUser = NCTSManager.GetUsers(rObjSystemAccess.System_Code, GeneralManager.GetTemporaryTable, "", "", "", rObjMessage, "")
    For j = 0 To lstNCTSUser.Count - 1
      Dim objUser As NCTS = lstNCTSUser(j)
      objUser = NCTSManager.GetUser(rObjSystemAccess.System_Code, GeneralManager.GetTemporaryTable, objUser.User_ID, rObjMessage)

      Dim dteEffective As Date = dateNow
      If objUser.Effective_Date <> "" Then dteEffective = DateTime.Parse(objUser.Effective_Date & " " & objUser.Effective_Time)
      If DateDiff(DateInterval.Second, dateNow, dteEffective) <= 0 And objUser.Approval_Status = GeneralManager.GetRequestStatusPendingEffectiveDate Then

        Dim objUserHistory As SystemAccess = SystemAccessManager.GetLastHistory(objUser.Employee_ID, rObjSystemAccess.System_Code, rObjMessage)
        strLog.AppendLine(rObjSystemAccess.System_Description & ": " & objUser.User_Login_ID)
        If (objUser.Action = "" And String.IsNullOrEmpty(objUser.Status)) Then
          objUser.Status = "A"
        End If
        NCTSManager.TransferUser(objUser)
        If objUserHistory.Request_Type <> GeneralManager.GetRequestDelete And objUserHistory.Request_Type <> GeneralManager.GetRequestDisable And objUserHistory.Request_Type <> GeneralManager.GetRequestDisable And rBlnSendEmail = True Then
          Dim objAppOwner As User = UserManager.GetUser(rObjSystemAccess.Approver1_By, rObjMessage)
          If objAppOwner IsNot Nothing And GeneralManager.GetCCAppOwnerInEmailNewAccountSetting() Then strEmailCC = objAppOwner.Email
          If objUserHistory.Request_Type = GeneralManager.GetRequestNew Then
            strDomainURL = rObjSystemAccess.Remark
            strEmailRecepient = getEmployeeEmail_bySystemUser(objUser)
            If GeneralManager.GetSystemLoginMode = GeneralManager.GetSystemLoginModeEMAIL Then
              strPassword = "[email password]"
            Else
              strPassword = NCTSManager.ResetUserPassword(objUser.System_Code, "", objUser.User_ID, rObjMessage, False)
            End If
            strEmailSubject = strEmailNewAccountSubjectApp
            '--- Get the content of the Email template.
            strEmailMessage = strEmailNewAccountMessage
            strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)
          Else
            strEmailSubject = strEmailUserUpdateSubjectApp
            '--- Get the content of the Email template.
            strEmailMessage = strEmailUserUpdateMessageApp
            strEmailRecepient = getEmployeeEmail_bySystemUser(objUser)
          End If

          'Replace the following with actual values
          strEmailSubject = strEmailSubject.Replace("<App>", rObjSystemAccess.System_Description)
          strEmailSubject = strEmailSubject.Replace("<UserID>", objUser.User_Login_ID)
          strEmailSubject = strEmailSubject.Replace("<UserName>", objUser.User_Name)
          strEmailMessage = strEmailMessage.Replace("<App>", rObjSystemAccess.System_Description)
          If rObjSystemAccess.Summary <> "" Then
            strEmailMessage = strEmailMessage.Replace("<AppSummary>", "<br><br>" & rObjSystemAccess.Summary)
          Else
            strEmailMessage = strEmailMessage.Replace("<AppSummary>", rObjSystemAccess.Summary)
          End If
          strEmailMessage = strEmailMessage.Replace("<UserID>", objUser.User_Login_ID)
          strEmailMessage = strEmailMessage.Replace("<UserName>", objUser.User_Name)
          If rObjSystemAccess.Password_Generate = GeneralManager.GetYesCode Then
            strEmailMessage = strEmailMessage.Replace("<Password>", strPassword)
          Else
            strEmailMessage = strEmailMessage.Replace("<Password>", rObjSystemAccess.Password_Type_Desc)
          End If

          'If objUser.User_ID <> "" Then GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeRequest, objUserHistory.Request_ID)
          If objUser.User_ID <> "" Then
            Dim objApproval As Approval = ApprovalManager.GetRequestForm(objUserHistory.Request_ID, rObjMessage)
            If objApproval IsNot Nothing Then
              GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage,
                                       objApproval.File_Content, objApproval.File_Name, objApproval.Content_Type,
                                       GeneralManager.GetTransTypeRequest, objUserHistory.Request_ID)
            Else
              GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage,
                                       GeneralManager.GetTransTypeRequest, objUserHistory.Request_ID)
            End If
          End If
        ElseIf objUserHistory.Request_Type = GeneralManager.GetRequestDisable Then
          'Dim objEmployee As Employee
          'objEmployee = EmployeeManager.GetEmployeeInformation(objStandardUser.Employee_ID, rObjMessage)

          'If Not objEmployee Is Nothing Then
          '  objEmployee.Action = "UPDATE"
          '  objEmployee.Status = GeneralManager.GetStatusInactive
          '  EmployeeManager.InsertUpdateEmployee(objEmployee)
          'End If
        End If
      End If
    Next

  End Sub


  Public Shared Sub TransferStandard2Users(ByVal rObjSystemAccess As SystemAccess, ByVal rStrNow As String, ByRef rObjMessage As MessageObject, Optional ByVal rBlnSendEmail As Boolean = True)
    Dim blnReturn As Boolean = False
    Dim lstStandard2User As List(Of Standard2) = New List(Of Standard2)
    Dim strLog As StringBuilder = New StringBuilder()
    Dim dateNow As Date
    Dim strEmailSubject As String
    Dim strEmailMessage As String
    Dim strEmailFrom As String = GeneralManager.GetEmailAddress
    Dim strEmailRecepient As String
    Dim strPassword As String = ""
    Dim strURLLink As String = ""
    Dim strUserIDType As String = ""
    Dim strDomainURL As String = ""
    Dim strEmailCC As String = ""
    Dim strEmailNewAccountMessage As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountMessage")
    Dim strEmailNewAccountMessageApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountMessageApp")
    Dim strEmailNewAccountSubject As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountSubject")
    Dim strEmailNewAccountSubjectApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountSubjectApp")
    Dim strEmailUserUpdateMessageApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailUserUpdateMessageApp")
    Dim strEmailUserUpdateSubjectApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailUserUpdateSubjectApp")

    If IsDate(rStrNow) Then
      dateNow = Convert.ToDateTime(rStrNow)
    Else
      dateNow = DateTime.Now
    End If

    lstStandard2User = Standard2Manager.GetUsers(rObjSystemAccess.System_Code, GeneralManager.GetTemporaryTable, "", "", "", rObjMessage, "")
    For j = 0 To lstStandard2User.Count - 1
      Dim objUser As Standard2 = lstStandard2User(j)
      objUser = Standard2Manager.GetUser(rObjSystemAccess.System_Code, GeneralManager.GetTemporaryTable, objUser.User_ID, rObjMessage)

      Dim dteEffective As Date = dateNow
      If objUser.Effective_Date <> "" Then dteEffective = DateTime.Parse(objUser.Effective_Date & " " & objUser.Effective_Time)
      If DateDiff(DateInterval.Second, dateNow, dteEffective) <= 0 And objUser.Approval_Status = GeneralManager.GetRequestStatusPendingEffectiveDate Then

        Dim objUserHistory As SystemAccess = SystemAccessManager.GetLastHistory(objUser.Employee_ID, rObjSystemAccess.System_Code, rObjMessage)
        strLog.AppendLine(rObjSystemAccess.System_Description & ": " & objUser.User_Login_ID)
        Standard2Manager.TransferUser(objUser)
        If objUserHistory.Request_Type <> GeneralManager.GetRequestDelete And objUserHistory.Request_Type <> GeneralManager.GetRequestDisable And objUserHistory.Request_Type <> GeneralManager.GetRequestDisable And rBlnSendEmail = True Then
          Dim objAppOwner As User = UserManager.GetUser(rObjSystemAccess.Approver1_By, rObjMessage)
          If objAppOwner IsNot Nothing And GeneralManager.GetCCAppOwnerInEmailNewAccountSetting() Then strEmailCC = objAppOwner.Email
          If objUserHistory.Request_Type = GeneralManager.GetRequestNew Then
            strDomainURL = rObjSystemAccess.Remark
            strEmailRecepient = getEmployeeEmail_bySystemUser(objUser)
            If GeneralManager.GetSystemLoginMode = GeneralManager.GetSystemLoginModeEMAIL Then
              strPassword = "[email password]"
            Else
              strPassword = Standard2Manager.ResetUserPassword(objUser.System_Code, "", objUser.User_ID, rObjMessage, False)
            End If
            strEmailSubject = strEmailNewAccountSubjectApp
            '--- Get the content of the Email template.
            strEmailMessage = strEmailNewAccountMessage
            strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)
          Else
            strEmailSubject = strEmailUserUpdateSubjectApp
            '--- Get the content of the Email template.
            strEmailMessage = strEmailUserUpdateMessageApp
            strEmailRecepient = getEmployeeEmail_bySystemUser(objUser)
          End If

          'Replace the following with actual values
          strEmailSubject = strEmailSubject.Replace("<App>", rObjSystemAccess.System_Description)
          strEmailSubject = strEmailSubject.Replace("<UserID>", objUser.User_Login_ID)
          strEmailSubject = strEmailSubject.Replace("<UserName>", objUser.User_Name)
          strEmailMessage = strEmailMessage.Replace("<App>", rObjSystemAccess.System_Description)
          If rObjSystemAccess.Summary <> "" Then
            strEmailMessage = strEmailMessage.Replace("<AppSummary>", "<br><br>" & rObjSystemAccess.Summary)
          Else
            strEmailMessage = strEmailMessage.Replace("<AppSummary>", rObjSystemAccess.Summary)
          End If
          strEmailMessage = strEmailMessage.Replace("<UserID>", objUser.User_Login_ID)
          strEmailMessage = strEmailMessage.Replace("<UserName>", objUser.User_Name)
          If rObjSystemAccess.Password_Generate = GeneralManager.GetYesCode Then
            strEmailMessage = strEmailMessage.Replace("<Password>", strPassword)
          Else
            strEmailMessage = strEmailMessage.Replace("<Password>", rObjSystemAccess.Password_Type_Desc)
          End If

          'If objUser.User_ID <> "" Then GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeRequest, objUserHistory.Request_ID)
          If objUser.User_ID <> "" Then
            Dim objApproval As Approval = ApprovalManager.GetRequestForm(objUserHistory.Request_ID, rObjMessage)
            If objApproval IsNot Nothing Then
              GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage,
                                       objApproval.File_Content, objApproval.File_Name, objApproval.Content_Type,
                                       GeneralManager.GetTransTypeRequest, objUserHistory.Request_ID)
            Else
              GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage,
                                       GeneralManager.GetTransTypeRequest, objUserHistory.Request_ID)
            End If
          End If
        ElseIf objUserHistory.Request_Type = GeneralManager.GetRequestDisable Then
          'Dim objEmployee As Employee
          'objEmployee = EmployeeManager.GetEmployeeInformation(objStandardUser.Employee_ID, rObjMessage)

          'If Not objEmployee Is Nothing Then
          '  objEmployee.Action = "UPDATE"
          '  objEmployee.Status = GeneralManager.GetStatusInactive
          '  EmployeeManager.InsertUpdateEmployee(objEmployee)
          'End If
        End If
      End If
    Next

  End Sub

  Public Shared Sub TransferStandard3Users(ByVal rObjSystemAccess As SystemAccess, ByVal rStrNow As String, ByRef rObjMessage As MessageObject, Optional ByVal rBlnSendEmail As Boolean = True)
    Dim blnReturn As Boolean = False
    Dim lstStandard3User As List(Of Standard3) = New List(Of Standard3)
    Dim strLog As StringBuilder = New StringBuilder()
    Dim dateNow As Date
    Dim strEmailSubject As String
    Dim strEmailMessage As String
    Dim strEmailFrom As String = GeneralManager.GetEmailAddress
    Dim strEmailRecepient As String
    Dim strPassword As String = ""
    Dim strURLLink As String = ""
    Dim strUserIDType As String = ""
    Dim strDomainURL As String = ""
    Dim strEmailCC As String = ""
    Dim strEmailNewAccountMessage As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountMessage")
    Dim strEmailNewAccountMessageApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountMessageApp")
    Dim strEmailNewAccountSubject As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountSubject")
    Dim strEmailNewAccountSubjectApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountSubjectApp")
    Dim strEmailUserUpdateMessageApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailUserUpdateMessageApp")
    Dim strEmailUserUpdateSubjectApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailUserUpdateSubjectApp")

    If IsDate(rStrNow) Then
      dateNow = Convert.ToDateTime(rStrNow)
    Else
      dateNow = DateTime.Now
    End If

    lstStandard3User = Standard3Manager.GetUsers(rObjSystemAccess.System_Code, GeneralManager.GetTemporaryTable, "", "", "", rObjMessage, "")
    For j = 0 To lstStandard3User.Count - 1
      Dim objUser As Standard3 = lstStandard3User(j)
      objUser = Standard3Manager.GetUser(rObjSystemAccess.System_Code, GeneralManager.GetTemporaryTable, objUser.User_ID, rObjMessage)

      Dim dteEffective As Date = dateNow
      If objUser.Effective_Date <> "" Then dteEffective = DateTime.Parse(objUser.Effective_Date & " " & objUser.Effective_Time)
      If DateDiff(DateInterval.Second, dateNow, dteEffective) <= 0 And objUser.Approval_Status = GeneralManager.GetRequestStatusPendingEffectiveDate Then

        Dim objUserHistory As SystemAccess = SystemAccessManager.GetLastHistory(objUser.Employee_ID, rObjSystemAccess.System_Code, rObjMessage)
        strLog.AppendLine(rObjSystemAccess.System_Description & ": " & objUser.User_Login_ID)
        Standard3Manager.TransferUser(objUser)
        If objUserHistory.Request_Type <> GeneralManager.GetRequestDelete And objUserHistory.Request_Type <> GeneralManager.GetRequestDisable And objUserHistory.Request_Type <> GeneralManager.GetRequestDisable And rBlnSendEmail = True Then
          Dim objAppOwner As User = UserManager.GetUser(rObjSystemAccess.Approver1_By, rObjMessage)
          If objAppOwner IsNot Nothing And GeneralManager.GetCCAppOwnerInEmailNewAccountSetting() Then strEmailCC = objAppOwner.Email
          If objUserHistory.Request_Type = GeneralManager.GetRequestNew Then
            strDomainURL = rObjSystemAccess.Remark
            strEmailRecepient = getEmployeeEmail_bySystemUser(objUser)
            If GeneralManager.GetSystemLoginMode = GeneralManager.GetSystemLoginModeEMAIL Then
              strPassword = "[email password]"
            Else
              strPassword = Standard3Manager.ResetUserPassword(objUser.System_Code, "", objUser.User_ID, rObjMessage, False)
            End If
            strEmailSubject = strEmailNewAccountSubjectApp
            '--- Get the content of the Email template.
            strEmailMessage = strEmailNewAccountMessage
            strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)
          Else
            strEmailSubject = strEmailUserUpdateSubjectApp
            '--- Get the content of the Email template.
            strEmailMessage = strEmailUserUpdateMessageApp
            strEmailRecepient = getEmployeeEmail_bySystemUser(objUser)
          End If

          'Replace the following with actual values
          strEmailSubject = strEmailSubject.Replace("<App>", rObjSystemAccess.System_Description)
          strEmailSubject = strEmailSubject.Replace("<UserID>", objUser.User_Login_ID)
          strEmailSubject = strEmailSubject.Replace("<UserName>", objUser.User_Name)
          strEmailMessage = strEmailMessage.Replace("<App>", rObjSystemAccess.System_Description)
          If rObjSystemAccess.Summary <> "" Then
            strEmailMessage = strEmailMessage.Replace("<AppSummary>", "<br><br>" & rObjSystemAccess.Summary)
          Else
            strEmailMessage = strEmailMessage.Replace("<AppSummary>", rObjSystemAccess.Summary)
          End If
          strEmailMessage = strEmailMessage.Replace("<UserID>", objUser.User_Login_ID)
          strEmailMessage = strEmailMessage.Replace("<UserName>", objUser.User_Name)
          If rObjSystemAccess.Password_Generate = GeneralManager.GetYesCode Then
            strEmailMessage = strEmailMessage.Replace("<Password>", strPassword)
          Else
            strEmailMessage = strEmailMessage.Replace("<Password>", rObjSystemAccess.Password_Type_Desc)
          End If

          'If objUser.User_ID <> "" Then GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeRequest, objUserHistory.Request_ID)
          If objUser.User_ID <> "" Then
            Dim objApproval As Approval = ApprovalManager.GetRequestForm(objUserHistory.Request_ID, rObjMessage)
            If objApproval IsNot Nothing Then
              GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage,
                                       objApproval.File_Content, objApproval.File_Name, objApproval.Content_Type,
                                       GeneralManager.GetTransTypeRequest, objUserHistory.Request_ID)
            Else
              GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage,
                                       GeneralManager.GetTransTypeRequest, objUserHistory.Request_ID)
            End If
          End If
        ElseIf objUserHistory.Request_Type = GeneralManager.GetRequestDisable Then
          'Dim objEmployee As Employee
          'objEmployee = EmployeeManager.GetEmployeeInformation(objStandardUser.Employee_ID, rObjMessage)

          'If Not objEmployee Is Nothing Then
          '  objEmployee.Action = "UPDATE"
          '  objEmployee.Status = GeneralManager.GetStatusInactive
          '  EmployeeManager.InsertUpdateEmployee(objEmployee)
          'End If
        End If
      End If
    Next

  End Sub


  Public Shared Sub TransferCorpPassUsers(ByVal rObjSystemAccess As SystemAccess, ByVal rStrNow As String, ByRef rObjMessage As MessageObject, Optional ByVal rBlnSendEmail As Boolean = True)
    Dim blnReturn As Boolean = False
    Dim lstCorpPassUser As List(Of CorpPass) = New List(Of CorpPass)
    Dim strLog As StringBuilder = New StringBuilder()
    Dim dateNow As Date
    Dim strEmailSubject As String
    Dim strEmailMessage As String
    Dim strEmailFrom As String = GeneralManager.GetEmailAddress
    Dim strEmailRecepient As String
    Dim strPassword As String = ""
    Dim strURLLink As String = ""
    Dim strUserIDType As String = ""
    Dim strDomainURL As String = ""
    Dim strEmailCC As String = ""
    Dim strEmailNewAccountMessage As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountMessage")
    Dim strEmailNewAccountMessageApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountMessageApp")
    Dim strEmailNewAccountSubject As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountSubject")
    Dim strEmailNewAccountSubjectApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountSubjectApp")
    Dim strEmailUserUpdateMessageApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailUserUpdateMessageApp")
    Dim strEmailUserUpdateSubjectApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailUserUpdateSubjectApp")

    If IsDate(rStrNow) Then
      dateNow = Convert.ToDateTime(rStrNow)
    Else
      dateNow = DateTime.Now
    End If

    lstCorpPassUser = CorpPassManager.GetUsers(rObjSystemAccess.System_Code, GeneralManager.GetTemporaryTable, "", "", "", rObjMessage, "")
    For j = 0 To lstCorpPassUser.Count - 1
      Dim objUser As CorpPass = lstCorpPassUser(j)
      objUser = CorpPassManager.GetUser(rObjSystemAccess.System_Code, GeneralManager.GetTemporaryTable, objUser.User_ID, rObjMessage)

      Dim dteEffective As Date = dateNow
      If objUser.Effective_Date <> "" Then dteEffective = DateTime.Parse(objUser.Effective_Date & " " & objUser.Effective_Time)
      If DateDiff(DateInterval.Second, dateNow, dteEffective) <= 0 And objUser.Approval_Status = GeneralManager.GetRequestStatusPendingEffectiveDate Then

        Dim objUserHistory As SystemAccess = SystemAccessManager.GetLastHistory(objUser.Employee_ID, rObjSystemAccess.System_Code, rObjMessage)
        Dim objExternalRequestDisable As SystemAccess = SystemAccessManager.GetLastRequest(rObjSystemAccess.System_Code, objUser.Employee_ID, "", "", rObjMessage)
        Dim strExternalRequestStatus As String = ""
        If objExternalRequestDisable IsNot Nothing Then
          strExternalRequestStatus = objExternalRequestDisable.Request_Type
        End If
        strLog.AppendLine(rObjSystemAccess.System_Description & ": " & objUser.User_Login_ID)
        CorpPassManager.TransferUser(objUser)
        If objUserHistory.Request_Type <> GeneralManager.GetRequestDelete And objUserHistory.Request_Type <> GeneralManager.GetRequestDisable And objUserHistory.Request_Type <> GeneralManager.GetRequestDisable And rBlnSendEmail = True Then
          Dim objAppOwner As User = UserManager.GetUser(rObjSystemAccess.Approver1_By, rObjMessage)
          If objAppOwner IsNot Nothing And GeneralManager.GetCCAppOwnerInEmailNewAccountSetting() Then strEmailCC = objAppOwner.Email
          If objUserHistory.Request_Type = GeneralManager.GetRequestNew Then
            strDomainURL = rObjSystemAccess.Remark
            strEmailRecepient = getEmployeeEmail_bySystemUser(objUser)
            'If GeneralManager.GetSystemLoginMode = GeneralManager.GetSystemLoginModeEMAIL Then
            '  strPassword = "[email password]"
            'Else
            '  strPassword = objUser.Employee_ID
            'End If
            strPassword = rObjSystemAccess.Password_Type_Desc
            strEmailSubject = strEmailNewAccountSubjectApp
            '--- Get the content of the Email template.
            'strEmailMessage = strEmailNewAccountMessage
            strEmailMessage = Resources.CorpPassMessage.EmailNewAccountMessageApp
            strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)
          Else
            strEmailSubject = strEmailUserUpdateSubjectApp
            '--- Get the content of the Email template.
            strEmailMessage = strEmailUserUpdateMessageApp
            strEmailRecepient = getEmployeeEmail_bySystemUser(objUser)
          End If

          'Replace the following with actual values
          strEmailSubject = strEmailSubject.Replace("<App>", rObjSystemAccess.System_Description)
          strEmailSubject = strEmailSubject.Replace("<UserID>", objUser.User_Login_ID)
          strEmailSubject = strEmailSubject.Replace("<UserName>", objUser.User_Name)
          strEmailMessage = strEmailMessage.Replace("<App>", rObjSystemAccess.System_Description)
          If rObjSystemAccess.Summary <> "" Then
            strEmailMessage = strEmailMessage.Replace("<AppSummary>", "<br><br>" & rObjSystemAccess.Summary)
          Else
            strEmailMessage = strEmailMessage.Replace("<AppSummary>", rObjSystemAccess.Summary)
          End If
          strEmailMessage = strEmailMessage.Replace("<UserID>", objUser.User_Login_ID)
          strEmailMessage = strEmailMessage.Replace("<UserName>", objUser.User_Name)
          If rObjSystemAccess.Password_Generate = GeneralManager.GetYesCode Then
            strEmailMessage = strEmailMessage.Replace("<Password>", strPassword)
          Else
            strEmailMessage = strEmailMessage.Replace("<Password>", rObjSystemAccess.Password_Type_Desc)
          End If

          'If objUser.User_ID <> "" Then GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeRequest, objUserHistory.Request_ID)
          If objUser.User_ID <> "" Then
            Dim objApproval As Approval = ApprovalManager.GetRequestForm(objUserHistory.Request_ID, rObjMessage)
            If objApproval IsNot Nothing Then
              GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage,
                                       objApproval.File_Content, objApproval.File_Name, objApproval.Content_Type,
                                       GeneralManager.GetTransTypeRequest, objUserHistory.Request_ID)
            Else
              GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage,
                                       GeneralManager.GetTransTypeRequest, objUserHistory.Request_ID)
            End If
          End If

        ElseIf objUserHistory.Request_Type = GeneralManager.GetRequestDisable Or (objUserHistory.Request_Type = GeneralManager.GetRequestDelete And strExternalRequestStatus = GeneralManager.GetRequestDisable) Then
          Dim objEmployee As Employee
          objEmployee = EmployeeManager.GetEmployeeInformation(objUserHistory.Employee_ID, rObjMessage)

          ''If Not objEmployee Is Nothing And Not (objExternalHistory.Request_Type = GeneralManager.GetRequestDelete And strExternalRequestStatus = GeneralManager.GetRequestDisable) Then
          'If Not objEmployee Is Nothing And objExternalHistory.Request_Type = GeneralManager.GetRequestDisable Then
          '  objEmployee.Action = "UPDATE"
          '  objEmployee.Status = GeneralManager.GetStatusInactive
          '  EmployeeManager.InsertUpdateEmployee(objEmployee)
          'End If

          'SEND EMAIL TO APPROVER THAT THERE'S MASS DISABLE USER FOR EXTERNAL APP
          Dim objApprover As User = UserManager.GetUser(rObjSystemAccess.Approver1_By, rObjMessage)
          If objApprover IsNot Nothing Then
            Dim lstCC As New List(Of String)
            strEmailCC = ""
            Dim lstDelegatee1 As List(Of Approval) = ApprovalManager.GetActiveDelegations(rObjSystemAccess.Approver1_By, rObjMessage)
            lstCC.AddRange((From obj In lstDelegatee1 Select obj.Delegatee_Email.Trim).ToList())
            strEmailCC = String.Join(";", lstCC)


            strEmailSubject = Resources.ExternalMessage.EmailMassDisableSubjectExternal
            '--- Get the content of the Email template.
            strEmailMessage = Resources.ExternalMessage.EmailMassDisableMessageExternal
            strEmailRecepient = objApprover.Email

            'Replace the following with actual values
            strEmailSubject = strEmailSubject.Replace("<App>", rObjSystemAccess.System_Description)
            strEmailSubject = strEmailSubject.Replace("<UserID>", objUser.User_ID)
            strEmailSubject = strEmailSubject.Replace("<UserName>", objUser.User_Name)
            strEmailMessage = strEmailMessage.Replace("<App>", rObjSystemAccess.System_Description)
            strEmailMessage = strEmailMessage.Replace("<UserID>", objUser.User_ID)
            strEmailMessage = strEmailMessage.Replace("<UserName>", objUser.User_Name)
            strEmailMessage = strEmailMessage.Replace("<ApproverName>", objApprover.User_Name)
            If rObjSystemAccess.Password_Generate = GeneralManager.GetYesCode Then
              strEmailMessage = strEmailMessage.Replace("<Password>", strPassword)
            Else
              strEmailMessage = strEmailMessage.Replace("<Password>", rObjSystemAccess.Password_Type_Desc)
            End If

            strEmailMessage = strEmailMessage.Replace("<EffectiveDate>", Format(dteEffective, GeneralManager.GetDateTimeFullFormatConfig))
            If objEmployee IsNot Nothing Then
              If objEmployee.PhysicalLast_Date <> "" Then
                strEmailMessage = strEmailMessage.Replace("<LastWorkingInfo>", "<br>" & Resources.Caption.PhysicalLastDate & ": " & objEmployee.PhysicalLast_Date & CorpPassManager.GetHTMLCorpPassAccessList(objUser))
              End If
            End If
            strEmailMessage = strEmailMessage.Replace("<LastWorkingInfo>", "" & CorpPassManager.GetHTMLCorpPassAccessList(objUser))
            'If objSystemAccess.System_Description.Contains("Net") Then
            '  strEmailMessage = strEmailMessage.Replace("<Domain>", "<br><br>Please click <a href='" & objSystemAccess.Remark & "'>here</a> to login.")
            'Else
            'strEmailMessage = strEmailMessage.Replace("<Domain>", "")
            'strEmailMessage = strEmailMessage.Replace("<br><br>Best Regards,<br>", CorpPassManager.GetHTMLCorpPassAccessList(objUser) & "<br><br>Best Regards,<br>")
            'End If

            If objUser.User_ID <> "" Then GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeRequest, objUser.Request_ID)
          End If
        End If


      End If

    Next

  End Sub

  Public Shared Sub TransferSharePointUsers(ByVal rObjSystemAccess As SystemAccess, ByVal rStrNow As String, ByRef rObjMessage As MessageObject, Optional ByVal rBlnSendEmail As Boolean = True)
    Dim blnReturn As Boolean = False
    Dim lstSharePointUser As List(Of SharePoint) = New List(Of SharePoint)
    Dim strLog As StringBuilder = New StringBuilder()
    Dim dateNow As Date
    Dim strEmailSubject As String
    Dim strEmailMessage As String
    Dim strEmailFrom As String = GeneralManager.GetEmailAddress
    Dim strEmailRecepient As String
    Dim strPassword As String = ""
    Dim strURLLink As String = ""
    Dim strUserIDType As String = ""
    Dim strDomainURL As String = ""
    Dim strEmailCC As String = ""
    Dim strEmailNewAccountMessage As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountMessage")
    Dim strEmailNewAccountMessageApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountMessageApp")
    Dim strEmailNewAccountSubject As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountSubject")
    Dim strEmailNewAccountSubjectApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountSubjectApp")
    Dim strEmailUserUpdateMessageApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailUserUpdateMessageApp")
    Dim strEmailUserUpdateSubjectApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailUserUpdateSubjectApp")

    If IsDate(rStrNow) Then
      dateNow = Convert.ToDateTime(rStrNow)
    Else
      dateNow = DateTime.Now
    End If

    lstSharePointUser = SharePointManager.GetUsers(rObjSystemAccess.System_Code, GeneralManager.GetTemporaryTable, "", "", "", rObjMessage, "")
    For j = 0 To lstSharePointUser.Count - 1
      Dim objUser As SharePoint = lstSharePointUser(j)
      objUser = SharePointManager.GetUser(rObjSystemAccess.System_Code, GeneralManager.GetTemporaryTable, objUser.User_ID, rObjMessage)

      Dim dteEffective As Date = dateNow
      If objUser.Effective_Date <> "" Then dteEffective = DateTime.Parse(objUser.Effective_Date & " " & objUser.Effective_Time)
      If DateDiff(DateInterval.Second, dateNow, dteEffective) <= 0 And objUser.Approval_Status = GeneralManager.GetRequestStatusPendingEffectiveDate Then

        Dim objUserHistory As SystemAccess = SystemAccessManager.GetLastHistory(objUser.Employee_ID, rObjSystemAccess.System_Code, rObjMessage)
        strLog.AppendLine(rObjSystemAccess.System_Description & ": " & objUser.User_Login_ID)

        Dim objSharePointRequestDisable As SystemAccess = SystemAccessManager.GetLastRequest(rObjSystemAccess.System_Code, objUser.Employee_ID, "", "", rObjMessage)
        Dim strSharePointRequestStatus As String = ""
        If objSharePointRequestDisable IsNot Nothing Then
          strSharePointRequestStatus = objSharePointRequestDisable.Request_Type
        End If

        SharePointManager.TransferUser(objUser)
        If objUserHistory.Request_Type <> GeneralManager.GetRequestDelete And objUserHistory.Request_Type <> GeneralManager.GetRequestDisable And objUserHistory.Request_Type <> GeneralManager.GetRequestDisable And rBlnSendEmail = True Then
          Dim objAppOwner As User = UserManager.GetUser(rObjSystemAccess.Approver1_By, rObjMessage)
          If objAppOwner IsNot Nothing And GeneralManager.GetCCAppOwnerInEmailNewAccountSetting() Then strEmailCC = objAppOwner.Email
          If objUserHistory.Request_Type = GeneralManager.GetRequestNew Then
            strDomainURL = rObjSystemAccess.Remark
            strEmailRecepient = getEmployeeEmail_bySystemUser(objUser)
            If GeneralManager.GetSystemLoginMode = GeneralManager.GetSystemLoginModeEMAIL Then
              strPassword = "[email password]"
            Else
              strPassword = objUser.Employee_ID
            End If
            strEmailSubject = strEmailNewAccountSubjectApp
            '--- Get the content of the Email template.
            strEmailMessage = strEmailNewAccountMessage
            strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)
          Else
            strEmailSubject = strEmailUserUpdateSubjectApp
            '--- Get the content of the Email template.
            strEmailMessage = strEmailUserUpdateMessageApp
            strEmailRecepient = getEmployeeEmail_bySystemUser(objUser)
          End If

          'Replace the following with actual values
          strEmailSubject = strEmailSubject.Replace("<App>", rObjSystemAccess.System_Description)
          strEmailSubject = strEmailSubject.Replace("<UserID>", objUser.User_Login_ID)
          strEmailSubject = strEmailSubject.Replace("<UserName>", objUser.User_Name)
          strEmailMessage = strEmailMessage.Replace("<App>", rObjSystemAccess.System_Description)
          If rObjSystemAccess.Summary <> "" Then
            strEmailMessage = strEmailMessage.Replace("<AppSummary>", "<br><br>" & rObjSystemAccess.Summary)
          Else
            strEmailMessage = strEmailMessage.Replace("<AppSummary>", rObjSystemAccess.Summary)
          End If
          strEmailMessage = strEmailMessage.Replace("<UserID>", objUser.User_Login_ID)
          strEmailMessage = strEmailMessage.Replace("<UserName>", objUser.User_Name)
          If rObjSystemAccess.Password_Generate = GeneralManager.GetYesCode Then
            strEmailMessage = strEmailMessage.Replace("<Password>", strPassword)
          Else
            strEmailMessage = strEmailMessage.Replace("<Password>", rObjSystemAccess.Password_Type_Desc)
          End If

          'If objUser.User_ID <> "" Then GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeRequest, objUserHistory.Request_ID)
          If objUser.User_ID <> "" Then
            Dim objApproval As Approval = ApprovalManager.GetRequestForm(objUserHistory.Request_ID, rObjMessage)
            If objApproval IsNot Nothing Then
              GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage,
                                       objApproval.File_Content, objApproval.File_Name, objApproval.Content_Type,
                                       GeneralManager.GetTransTypeRequest, objUserHistory.Request_ID)
            Else
              GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage,
                                       GeneralManager.GetTransTypeRequest, objUserHistory.Request_ID)
            End If
          End If
        ElseIf objUserHistory.Request_Type = GeneralManager.GetRequestDisable Or (objUserHistory.Request_Type = GeneralManager.GetRequestDelete And strSharePointRequestStatus = GeneralManager.GetRequestDisable) Then
          'Dim objEmployee As Employee
          'objEmployee = EmployeeManager.GetEmployeeInformation(objExternalUser.Employee_ID, rObjMessage)

          ''If Not objEmployee Is Nothing And Not (objExternalHistory.Request_Type = GeneralManager.GetRequestDelete And strExternalRequestStatus = GeneralManager.GetRequestDisable) Then
          'If Not objEmployee Is Nothing And objExternalHistory.Request_Type = GeneralManager.GetRequestDisable Then
          '  objEmployee.Action = "UPDATE"
          '  objEmployee.Status = GeneralManager.GetStatusInactive
          '  EmployeeManager.InsertUpdateEmployee(objEmployee)
          'End If

          'SEND EMAIL TO APPROVER THAT THERE'S MASS DISABLE USER FOR EXTERNAL APP
          Dim objApprover As User = UserManager.GetUser(rObjSystemAccess.Approver1_By, rObjMessage)
          If objApprover IsNot Nothing Then
            Dim lstCC As New List(Of String)
            strEmailCC = ""
            Dim lstDelegatee1 As List(Of Approval) = ApprovalManager.GetActiveDelegations(rObjSystemAccess.Approver1_By, rObjMessage)
            lstCC.AddRange((From obj In lstDelegatee1 Select obj.Delegatee_Email.Trim).ToList())
            strEmailCC = String.Join(";", lstCC)


            strEmailSubject = Resources.ExternalMessage.EmailMassDisableSubjectExternal
            '--- Get the content of the Email template.
            strEmailMessage = Resources.ExternalMessage.EmailMassDisableMessageExternal
            strEmailRecepient = objApprover.Email

            'Replace the following with actual values
            strEmailSubject = strEmailSubject.Replace("<App>", rObjSystemAccess.System_Description)
            strEmailSubject = strEmailSubject.Replace("<UserID>", objUser.User_ID)
            strEmailSubject = strEmailSubject.Replace("<UserName>", objUser.User_Name)
            strEmailMessage = strEmailMessage.Replace("<App>", rObjSystemAccess.System_Description)
            strEmailMessage = strEmailMessage.Replace("<UserID>", objUser.User_ID)
            strEmailMessage = strEmailMessage.Replace("<UserName>", objUser.User_Name)
            strEmailMessage = strEmailMessage.Replace("<ApproverName>", objApprover.User_Name)
            If rObjSystemAccess.Password_Generate = GeneralManager.GetYesCode Then
              strEmailMessage = strEmailMessage.Replace("<Password>", strPassword)
            Else
              strEmailMessage = strEmailMessage.Replace("<Password>", rObjSystemAccess.Password_Type_Desc)
            End If

            strEmailMessage = strEmailMessage.Replace("<EffectiveDate>", Format(dteEffective, GeneralManager.GetDateTimeFullFormatConfig))
            'If objSystemAccess.System_Description.Contains("Net") Then
            '  strEmailMessage = strEmailMessage.Replace("<Domain>", "<br><br>Please click <a href='" & objSystemAccess.Remark & "'>here</a> to login.")
            'Else
            strEmailMessage = strEmailMessage.Replace("<Domain>", "")
            'End If

            If objUser.User_ID <> "" Then GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeRequest, objUser.Request_ID)
          End If

          'ElseIf objUserHistory.Request_Type = GeneralManager.GetRequestDisable Then
          'Dim objEmployee As Employee
          'objEmployee = EmployeeManager.GetEmployeeInformation(objStandardUser.Employee_ID, rObjMessage)

          'If Not objEmployee Is Nothing Then
          '  objEmployee.Action = "UPDATE"
          '  objEmployee.Status = GeneralManager.GetStatusInactive
          '  EmployeeManager.InsertUpdateEmployee(objEmployee)
          'End If
        End If
      End If
    Next

  End Sub


  Public Shared Sub TransferUMUsers(ByVal rObjSystemAccess As SystemAccess, ByVal rStrNow As String, ByRef rObjMessage As MessageObject, Optional ByVal rBlnSendEmail As Boolean = True)
    Dim blnReturn As Boolean = False
    Dim lstUMUser As List(Of UM) = New List(Of UM)
    Dim strLog As StringBuilder = New StringBuilder()
    Dim dateNow As Date
    Dim strEmailSubject As String
    Dim strEmailMessage As String
    Dim strEmailFrom As String = GeneralManager.GetEmailAddress
    Dim strEmailRecepient As String
    Dim strPassword As String = ""
    Dim strURLLink As String = ""
    Dim strUserIDType As String = ""
    Dim strDomainURL As String = ""
    Dim strEmailCC As String = ""
    Dim strEmailNewAccountMessage As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountMessage")
    Dim strEmailNewAccountMessageApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountMessageApp")
    Dim strEmailNewAccountSubject As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountSubject")
    Dim strEmailNewAccountSubjectApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountSubjectApp")
    Dim strEmailUserUpdateMessageApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailUserUpdateMessageApp")
    Dim strEmailUserUpdateSubjectApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailUserUpdateSubjectApp")

    If IsDate(rStrNow) Then
      dateNow = Convert.ToDateTime(rStrNow)
    Else
      dateNow = DateTime.Now
    End If

    lstUMUser = UMManager.GetUsers(rObjSystemAccess.System_Code, GeneralManager.GetTemporaryTable, "", "", "", rObjMessage, "")
    For j = 0 To lstUMUser.Count - 1
      Dim objUser As UM = lstUMUser(j)
      objUser = UMManager.GetUser(rObjSystemAccess.System_Code, GeneralManager.GetTemporaryTable, objUser.User_ID, rObjMessage)

      Dim dteEffective As Date = dateNow
      If objUser.Effective_Date <> "" Then dteEffective = DateTime.Parse(objUser.Effective_Date & " " & objUser.Effective_Time)
      If DateDiff(DateInterval.Second, dateNow, dteEffective) <= 0 And objUser.Approval_Status = GeneralManager.GetRequestStatusPendingEffectiveDate Then

        Dim objUserHistory As SystemAccess = SystemAccessManager.GetLastHistory(objUser.Employee_ID, rObjSystemAccess.System_Code, rObjMessage)
        strLog.AppendLine(rObjSystemAccess.System_Description & ": " & objUser.User_Login_ID)
        UMManager.TransferUser(objUser)
        If objUserHistory.Request_Type <> GeneralManager.GetRequestDelete And objUserHistory.Request_Type <> GeneralManager.GetRequestDisable And objUserHistory.Request_Type <> GeneralManager.GetRequestDisable And rBlnSendEmail = True Then
          Dim objAppOwner As User = UserManager.GetUser(rObjSystemAccess.Approver1_By, rObjMessage)
          If objAppOwner IsNot Nothing And GeneralManager.GetCCAppOwnerInEmailNewAccountSetting() Then strEmailCC = objAppOwner.Email
          If objUserHistory.Request_Type = GeneralManager.GetRequestNew Then
            strDomainURL = rObjSystemAccess.Remark
            strEmailRecepient = getEmployeeEmail_bySystemUser(objUser)
            'If GeneralManager.GetSystemLoginMode = GeneralManager.GetSystemLoginModeEMAIL Then
            '  strPassword = "[email password]"
            'Else
            '  strPassword = objUser.Employee_ID
            'End If
            If rObjSystemAccess.Password_Type = "E" Then
              strPassword = "[email password]"
            Else
              strPassword = objUser.Employee_ID
            End If
            'strPassword = rObjSystemAccess.Password_Type_Desc
            strEmailSubject = strEmailNewAccountSubjectApp
            '--- Get the content of the Email template.
            strEmailMessage = strEmailNewAccountMessage
            strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)
          Else
            strEmailSubject = strEmailUserUpdateSubjectApp
            '--- Get the content of the Email template.
            strEmailMessage = strEmailUserUpdateMessageApp
            'strEmailRecepient = objUser.Email
            strEmailRecepient = getEmployeeEmail_bySystemUser(objUser)
          End If

          'Replace the following with actual values
          strEmailSubject = strEmailSubject.Replace("<App>", rObjSystemAccess.System_Description)
          strEmailSubject = strEmailSubject.Replace("<UserID>", objUser.User_Login_ID)
          strEmailSubject = strEmailSubject.Replace("<UserName>", objUser.User_Name)
          strEmailMessage = strEmailMessage.Replace("<App>", rObjSystemAccess.System_Description)
          If rObjSystemAccess.Summary <> "" Then
            strEmailMessage = strEmailMessage.Replace("<AppSummary>", "<br><br>" & rObjSystemAccess.Summary)
          Else
            strEmailMessage = strEmailMessage.Replace("<AppSummary>", rObjSystemAccess.Summary)
          End If
          strEmailMessage = strEmailMessage.Replace("<UserID>", objUser.User_Login_ID)
          strEmailMessage = strEmailMessage.Replace("<UserName>", objUser.User_Name)
          If rObjSystemAccess.Password_Generate = GeneralManager.GetYesCode Then
            strEmailMessage = strEmailMessage.Replace("<Password>", strPassword)
          Else
            strEmailMessage = strEmailMessage.Replace("<Password>", rObjSystemAccess.Password_Type_Desc)
          End If

          'If objUser.User_ID <> "" Then GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeRequest, objUserHistory.Request_ID)
          If objUser.User_ID <> "" Then
            Dim objApproval As Approval = ApprovalManager.GetRequestForm(objUserHistory.Request_ID, rObjMessage)
            If objApproval IsNot Nothing Then
              GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage,
                                       objApproval.File_Content, objApproval.File_Name, objApproval.Content_Type,
                                       GeneralManager.GetTransTypeRequest, objUserHistory.Request_ID)
            Else
              GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage,
                                       GeneralManager.GetTransTypeRequest, objUserHistory.Request_ID)
            End If
          End If
        ElseIf objUserHistory.Request_Type = GeneralManager.GetRequestDisable Then
          'Dim objEmployee As Employee
          'objEmployee = EmployeeManager.GetEmployeeInformation(objStandardUser.Employee_ID, rObjMessage)

          'If Not objEmployee Is Nothing Then
          '  objEmployee.Action = "UPDATE"
          '  objEmployee.Status = GeneralManager.GetStatusInactive
          '  EmployeeManager.InsertUpdateEmployee(objEmployee)
          'End If
        End If
      End If
    Next

  End Sub

  Public Shared Sub TransferE1sysUsers(ByVal rObjSystemAccess As SystemAccess, ByVal rStrNow As String, ByRef rObjMessage As MessageObject, Optional ByVal rBlnSendEmail As Boolean = True)
    Dim blnReturn As Boolean = False
    Dim lstEMSUser As List(Of EMS) = New List(Of EMS)
    Dim strLog As StringBuilder = New StringBuilder()
    Dim dateNow As Date
    Dim strEmailSubject As String
    Dim strEmailMessage As String
    Dim strEmailFrom As String = GeneralManager.GetEmailAddress
    Dim strEmailRecepient As String
    Dim strPassword As String = ""
    Dim strURLLink As String = ""
    Dim strUserIDType As String = ""
    Dim strDomainURL As String = ""
    Dim strEmailCC As String = ""
    Dim strEmailNewAccountMessage As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountMessage")
    Dim strEmailNewAccountMessageApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountMessageApp")
    Dim strEmailNewAccountSubject As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountSubject")
    Dim strEmailNewAccountSubjectApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountSubjectApp")
    Dim strEmailUserUpdateMessageApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailUserUpdateMessageApp")
    Dim strEmailUserUpdateSubjectApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailUserUpdateSubjectApp")

    If IsDate(rStrNow) Then
      dateNow = Convert.ToDateTime(rStrNow)
    Else
      dateNow = DateTime.Now
    End If

    lstEMSUser = EMSManager.GetUsers(rObjSystemAccess.System_Code, GeneralManager.GetTemporaryTable, "", "", "", "", rObjMessage, "")

    For j = 0 To lstEMSUser.Count - 1

      Dim objUser As EMS = lstEMSUser(j)

      'objUser = EMSManager.GetUser(GeneralManager.GetCurrentCompanyCode, rObjSystemAccess.System_Code, GeneralManager.GetTemporaryTable, objUser.StaffId, rObjMessage)

      Dim dteEffective As Date = dateNow
      If objUser.Effective_Date <> "" Then dteEffective = DateTime.Parse(objUser.Effective_Date)




      'Haven't complete, merge code
      If DateDiff(DateInterval.Second, dateNow, dteEffective) <= 0 And objUser.Approval_Status = GeneralManager.GetRequestStatusPendingEffectiveDate Then

        Dim objUserHistory As SystemAccess = SystemAccessManager.GetLastHistory(objUser.Employee_ID, rObjSystemAccess.System_Code, rObjMessage)
        strLog.AppendLine(rObjSystemAccess.System_Description & ": " & objUser.Employee_ID)

        EMSManager.TransferUser(objUser, rObjSystemAccess)
        If objUserHistory.Request_Type <> GeneralManager.GetRequestDelete And objUserHistory.Request_Type <> GeneralManager.GetRequestDisable And objUserHistory.Request_Type <> GeneralManager.GetRequestDisable And rBlnSendEmail = True Then
          Dim objAppOwner As User = UserManager.GetUser(rObjSystemAccess.Approver1_By, rObjMessage)
          Dim objUserEmail As New BaseUser
          objUserEmail.Employee_ID = objUser.Employee_ID
          If objAppOwner IsNot Nothing And GeneralManager.GetCCAppOwnerInEmailNewAccountSetting() Then strEmailCC = objAppOwner.Email
          If objUserHistory.Request_Type = GeneralManager.GetRequestNew Then
            strDomainURL = rObjSystemAccess.Remark
            strEmailRecepient = getEmployeeEmail_bySystemUser(objUserEmail)
            'If GeneralManager.GetSystemLoginMode = GeneralManager.GetSystemLoginModeEMAIL Then
            '    strPassword = "[email password]"
            'Else
            '    strPassword = EMSManager.ResetUserPassword(rObjSystemAccess.System_Code, "", objUser.StaffId, rObjMessage, False)
            'End If
            strEmailSubject = strEmailNewAccountSubjectApp
            '--- Get the content of the Email template.
            strEmailMessage = strEmailNewAccountMessage
            strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)
          Else
            strEmailSubject = strEmailUserUpdateSubjectApp
            '--- Get the content of the Email template.
            strEmailMessage = strEmailUserUpdateMessageApp
            strEmailRecepient = getEmployeeEmail_bySystemUser(objUserEmail)
          End If

          'Replace the following with actual values
          strEmailSubject = strEmailSubject.Replace("<App>", rObjSystemAccess.System_Description)
          strEmailSubject = strEmailSubject.Replace("<UserID>", objUser.Employee_ID)
          strEmailSubject = strEmailSubject.Replace("<UserName>", objUser.User_Name)
          strEmailMessage = strEmailMessage.Replace("<App>", rObjSystemAccess.System_Description)
          If rObjSystemAccess.Summary <> "" Then
            strEmailMessage = strEmailMessage.Replace("<AppSummary>", "<br><br>" & rObjSystemAccess.Summary)
          Else
            strEmailMessage = strEmailMessage.Replace("<AppSummary>", rObjSystemAccess.Summary)
          End If
          strEmailMessage = strEmailMessage.Replace("<UserID>", objUser.Employee_ID)
          strEmailMessage = strEmailMessage.Replace("<UserName>", objUser.User_Name)
          If rObjSystemAccess.Password_Generate = GeneralManager.GetYesCode Then
            strEmailMessage = strEmailMessage.Replace("<Password>", strPassword)
          Else
            strEmailMessage = strEmailMessage.Replace("<Password>", rObjSystemAccess.Password_Type_Desc)
          End If

          If objUser.Employee_ID <> "" Then
            Dim objApproval As Approval = ApprovalManager.GetRequestForm(objUserHistory.Request_ID, rObjMessage)
            If objApproval IsNot Nothing Then
              GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage,
                                       objApproval.File_Content, objApproval.File_Name, objApproval.Content_Type,
                                       GeneralManager.GetTransTypeRequest, objUserHistory.Request_ID)
            Else
              GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage,
                                       GeneralManager.GetTransTypeRequest, objUserHistory.Request_ID)
            End If
          End If
        End If
      End If
    Next

  End Sub

  Public Shared Sub TransferEIRsysUsers(ByVal rObjSystemAccess As SystemAccess, ByVal rStrNow As String, ByRef rObjMessage As MessageObject, Optional ByVal rBlnSendEmail As Boolean = True)
    Dim blnReturn As Boolean = False
    Dim lstEIRUser As List(Of eIR) = New List(Of eIR)
    Dim strLog As StringBuilder = New StringBuilder()
    Dim dateNow As Date
    Dim strEmailSubject As String
    Dim strEmailMessage As String
    Dim strEmailFrom As String = GeneralManager.GetEmailAddress
    Dim strEmailRecepient As String
    Dim strPassword As String = ""
    Dim strURLLink As String = ""
    Dim strUserIDType As String = ""
    Dim strDomainURL As String = ""
    Dim strEmailCC As String = ""
    Dim strEmailNewAccountMessage As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountMessage")
    Dim strEmailNewAccountMessageApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountMessageApp")
    Dim strEmailNewAccountSubject As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountSubject")
    Dim strEmailNewAccountSubjectApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountSubjectApp")
    Dim strEmailUserUpdateMessageApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailUserUpdateMessageApp")
    Dim strEmailUserUpdateSubjectApp As String = GeneralManager.GetGlobalResourceObject("Message", "EmailUserUpdateSubjectApp")

    If IsDate(rStrNow) Then
      dateNow = Convert.ToDateTime(rStrNow)
    Else
      dateNow = DateTime.Now
    End If

    lstEIRUser = eIRManager.GetUserList(rObjSystemAccess.System_Code, GeneralManager.GetTemporaryTable, "", "", "", "", rObjMessage, "")

    For j = 0 To lstEIRUser.Count - 1

      Dim objUser As eIR = lstEIRUser(j)

      'objUser = EMSManager.GetUser(GeneralManager.GetCurrentCompanyCode, rObjSystemAccess.System_Code, GeneralManager.GetTemporaryTable, objUser.StaffId, rObjMessage)

      Dim dteEffective As Date = dateNow
      If objUser.Effective_Date <> "" Then dteEffective = DateTime.Parse(objUser.Effective_Date)




      'Haven't complete, merge code
      If DateDiff(DateInterval.Second, dateNow, dteEffective) <= 0 And objUser.Approval_Status = GeneralManager.GetRequestStatusPendingEffectiveDate Then

        Dim objUserHistory As SystemAccess = SystemAccessManager.GetLastHistory(objUser.Employee_ID, rObjSystemAccess.System_Code, rObjMessage)
        strLog.AppendLine(rObjSystemAccess.System_Description & ": " & objUser.Employee_ID)

        eIRManager.TransferUser(objUser, rObjSystemAccess)
        If objUserHistory.Request_Type <> GeneralManager.GetRequestDelete And objUserHistory.Request_Type <> GeneralManager.GetRequestDisable And objUserHistory.Request_Type <> GeneralManager.GetRequestDisable And rBlnSendEmail = True Then
          Dim objAppOwner As User = UserManager.GetUser(rObjSystemAccess.Approver1_By, rObjMessage)
          Dim objUserEmail As New BaseUser
          objUserEmail.Employee_ID = objUser.Employee_ID
          If objAppOwner IsNot Nothing And GeneralManager.GetCCAppOwnerInEmailNewAccountSetting() Then strEmailCC = objAppOwner.Email
          If objUserHistory.Request_Type = GeneralManager.GetRequestNew Then
            strDomainURL = rObjSystemAccess.Remark
            strEmailRecepient = getEmployeeEmail_bySystemUser(objUserEmail)
            'If GeneralManager.GetSystemLoginMode = GeneralManager.GetSystemLoginModeEMAIL Then
            '    strPassword = "[email password]"
            'Else
            '    strPassword = EMSManager.ResetUserPassword(rObjSystemAccess.System_Code, "", objUser.StaffId, rObjMessage, False)
            'End If
            strEmailSubject = strEmailNewAccountSubjectApp
            '--- Get the content of the Email template.
            strEmailMessage = strEmailNewAccountMessage
            strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)
          Else
            strEmailSubject = strEmailUserUpdateSubjectApp
            '--- Get the content of the Email template.
            strEmailMessage = strEmailUserUpdateMessageApp
            strEmailRecepient = getEmployeeEmail_bySystemUser(objUserEmail)
          End If

          'Replace the following with actual values
          strEmailSubject = strEmailSubject.Replace("<App>", rObjSystemAccess.System_Description)
          strEmailSubject = strEmailSubject.Replace("<UserID>", objUser.Employee_ID)
          strEmailSubject = strEmailSubject.Replace("<UserName>", objUser.User_Name)
          strEmailMessage = strEmailMessage.Replace("<App>", rObjSystemAccess.System_Description)
          If rObjSystemAccess.Summary <> "" Then
            strEmailMessage = strEmailMessage.Replace("<AppSummary>", "<br><br>" & rObjSystemAccess.Summary)
          Else
            strEmailMessage = strEmailMessage.Replace("<AppSummary>", rObjSystemAccess.Summary)
          End If
          strEmailMessage = strEmailMessage.Replace("<UserID>", objUser.Employee_ID)
          strEmailMessage = strEmailMessage.Replace("<UserName>", objUser.User_Name)
          If rObjSystemAccess.Password_Generate = GeneralManager.GetYesCode Then
            strEmailMessage = strEmailMessage.Replace("<Password>", strPassword)
          Else
            strEmailMessage = strEmailMessage.Replace("<Password>", rObjSystemAccess.Password_Type_Desc)
          End If

          If objUser.Employee_ID <> "" Then
            Dim objApproval As Approval = ApprovalManager.GetRequestForm(objUserHistory.Request_ID, rObjMessage)
            If objApproval IsNot Nothing Then
              GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage,
                                       objApproval.File_Content, objApproval.File_Name, objApproval.Content_Type,
                                       GeneralManager.GetTransTypeRequest, objUserHistory.Request_ID)
            Else
              GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage,
                                       GeneralManager.GetTransTypeRequest, objUserHistory.Request_ID)
            End If
          End If
        End If
      End If
    Next

  End Sub
#End Region

  Private Shared Function getEmployeeEmail_bySystemUser(objUser As BaseUser) As String

    Dim objMessage As MessageObject = Nothing

    Try
      Dim lstEmail = EmployeeManager.GetEmployeeEmails(objUser.Employee_ID, objMessage, "")
      If lstEmail.Count > 0 Then
        Return lstEmail.Item(0).Email.Trim
      End If
    Catch ex As Exception
      Return objUser.Email
    End Try

    Return objUser.Email

  End Function


End Class
