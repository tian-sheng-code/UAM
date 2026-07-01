Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Data.SqlClient.SqlTransaction
Imports System.IO
Imports System.Net

Public Class ApprovalManager

#Region "Constructors"

  Private Sub New()
  End Sub

#End Region

#Region "Public Methods (Approval)"

  Public Shared Function GetApprovals(ByVal rStrSystemDesc As String, ByVal rStrSystemCompanyName As String, ByVal rStrUserID As String, ByVal rStrUserName As String, ByVal rStrRequestType As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of Approval)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Server browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim lstApproval As List(Of Approval) = New List(Of Approval)

    Try

      rObjMessage = New MessageObject()
      lstApproval = ApprovalDB.GetApprovals(GeneralManager.GetCurrentCompanyCode, rStrSystemDesc, rStrSystemCompanyName, rStrUserID, rStrUserName, rStrRequestType, rObjMessage, rStrSort)
      Return lstApproval

    Catch ex As Exception
      Return lstApproval
      Throw
    End Try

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

  Public Shared Function GetApproval(ByVal rLngUnikey As Long, ByRef rObjMessage As MessageObject) As Approval

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a Server record.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objApproval As Approval = Nothing

    Try

      rObjMessage = New MessageObject()
      objApproval = ApprovalDB.GetApproval(GeneralManager.GetCurrentCompanyCode, rLngUnikey, rObjMessage)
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

  Public Shared Function UpdateApproval(ByVal rLngUnikey As Long, ByVal rStrRemark As String, ByVal rStrApprovalStatus As String) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs user deletion.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objMessage As MessageObject = Nothing
    Dim objSystemAccess As SystemAccess
    Dim objApproval As Approval
    Dim objDelegation As Approval

    Dim strEmailFrom As String
    Dim strEmailRecipient As String = ""
    Dim strEmailCC As String = ""
    Dim strEmailSubject As String
    Dim strEmailMessage As String
    Dim objUser As New User
    Dim strPassword As String = ""
    Dim strDomainURL As String = ""
    Dim rStrEffectiveDate As String = ""
    Dim rStrEffectiveTime As String = ""
    Dim strEmpID As String = ""
    Dim strUserID As String = ""
    Dim strEmailLimitedAdmin As String = ""
    Try

      objMessage = New MessageObject()

      Dim lstUser As List(Of User) = UserManager.GetUsersByUserGroup(GeneralManager.GetGroupLimitedAdmin, objMessage, "", GeneralManager.GetStatusActive)
      For i = 0 To lstUser.Count - 1
        If strEmailLimitedAdmin = "" Then
          strEmailLimitedAdmin = lstUser(i).Email
        Else
          strEmailLimitedAdmin = strEmailLimitedAdmin & ";" & lstUser(i).Email
        End If
      Next

      objApproval = GetApproval(rLngUnikey, objMessage)
      objSystemAccess = SystemAccessManager.GetServer(objApproval.System_Code, objMessage)

      If objSystemAccess.Navigate_Url.Contains("IFUNDUserBrowse.aspx") Then
        Dim objIFUNDUser As IFUND
        objIFUNDUser = IFUNDManager.GetUser(objApproval.System_Code, GeneralManager.GetTemporaryTable, objApproval.User_ID, objMessage)
        rStrEffectiveDate = objIFUNDUser.Effective_Date
        rStrEffectiveTime = objIFUNDUser.Effective_Time
        strEmpID = objIFUNDUser.Employee_ID
      ElseIf objSystemAccess.Navigate_Url.Contains("ACMSUserBrowse.aspx") Then
        Dim objACMSUser As ACMS
        objACMSUser = ACMSManager.GetUser(objApproval.System_Code, GeneralManager.GetTemporaryTable, objApproval.User_ID, objMessage)
        rStrEffectiveDate = objACMSUser.Effective_Date
        rStrEffectiveTime = objACMSUser.Effective_Time
        strEmpID = objACMSUser.Employee_ID
      ElseIf objSystemAccess.Navigate_Url.Contains("CFSUserBrowse.aspx") Then
        Dim objCFSUser As CFS
        objCFSUser = CFSManager.GetUser(objApproval.System_Code, GeneralManager.GetTemporaryTable, objApproval.User_ID, objMessage)
        rStrEffectiveDate = objCFSUser.Effective_Date
        rStrEffectiveTime = objCFSUser.Effective_Time
        strEmpID = objCFSUser.Employee_ID
      ElseIf objSystemAccess.Navigate_Url.Contains("CLSUserBrowse.aspx") Then
        Dim objCLSUser As CLS
        objCLSUser = CLSManager.GetUser(objApproval.System_Code, GeneralManager.GetTemporaryTable, objApproval.User_ID, objMessage)
        rStrEffectiveDate = objCLSUser.Effective_Date
        rStrEffectiveTime = objCLSUser.Effective_Time
        strEmpID = objCLSUser.Employee_ID
      ElseIf objSystemAccess.Navigate_Url.Contains("CMSUserBrowse.aspx") Then
        Dim objCMSUser As CMS
        objCMSUser = CMSManager.GetUser(objApproval.System_Code, GeneralManager.GetTemporaryTable, objApproval.User_ID, objMessage)
        rStrEffectiveDate = objCMSUser.Effective_Date
        rStrEffectiveTime = objCMSUser.Effective_Time
        strEmpID = objCMSUser.Employee_ID
      ElseIf objSystemAccess.Navigate_Url.Contains("ExternalUserBrowse.aspx") Then
        Dim objExternalUser As External
        objExternalUser = ExternalManager.GetUser(objApproval.System_Code, GeneralManager.GetTemporaryTable, objApproval.User_ID, objMessage)
        rStrEffectiveDate = objExternalUser.Effective_Date
        rStrEffectiveTime = objExternalUser.Effective_Time
        strEmpID = objExternalUser.Employee_ID
      ElseIf objSystemAccess.Navigate_Url.Contains("FPSUserBrowse.aspx") Then
        Dim objFPSUser As FPS
        objFPSUser = FPSManager.GetUser(objApproval.System_Code, GeneralManager.GetTemporaryTable, objApproval.User_ID, objMessage)
        rStrEffectiveDate = objFPSUser.Effective_Date
        rStrEffectiveTime = objFPSUser.Effective_Time
        strEmpID = objFPSUser.Employee_ID
      ElseIf objSystemAccess.Navigate_Url.Contains("ICPUserBrowse.aspx") Then
        Dim objICPUser As ICP
        objICPUser = ICPManager.GetUser(objApproval.System_Code, GeneralManager.GetTemporaryTable, objApproval.User_ID, objMessage)
        rStrEffectiveDate = objICPUser.Effective_Date
        rStrEffectiveTime = objICPUser.Effective_Time
        strEmpID = objICPUser.Employee_ID
      ElseIf objSystemAccess.Navigate_Url.Contains("RMIUserBrowse.aspx") Then
        Dim objRMIUser As RMI
        objRMIUser = RMIManager.GetUser(objApproval.System_Code, GeneralManager.GetTemporaryTable, objApproval.User_ID, objMessage)
        rStrEffectiveDate = objRMIUser.Effective_Date
        rStrEffectiveTime = objRMIUser.Effective_Time
        strEmpID = objRMIUser.Employee_ID
      ElseIf objSystemAccess.Navigate_Url.Contains("StandardUserBrowse.aspx") Or objSystemAccess.Navigate_Url.Contains("ICTSUserBrowse.aspx") Then
        Dim objStandardUser As StandardUser
        objStandardUser = StandardUserManager.GetUser(objApproval.System_Code, GeneralManager.GetTemporaryTable, objApproval.User_ID, objMessage)
        rStrEffectiveDate = objStandardUser.Effective_Date
        rStrEffectiveTime = objStandardUser.Effective_Time
        strEmpID = objStandardUser.Employee_ID
      ElseIf objSystemAccess.Navigate_Url.Contains("RCSUserBrowse.aspx") Then
        Dim objRCS As RCS
        objRCS = RCSManager.GetUser(objApproval.System_Code, GeneralManager.GetTemporaryTable, objApproval.User_ID, objMessage)
        rStrEffectiveDate = objRCS.Effective_Date
        rStrEffectiveTime = objRCS.Effective_Time
        strUserID = objRCS.User_Login_ID
        If objRCS.User_Login_ID = "" Then strUserID = objRCS.Employee_ID
        strEmpID = objRCS.Employee_ID
      ElseIf objSystemAccess.Navigate_Url.Contains("HDPUserBrowse.aspx") Then
        Dim objHDP As HDP
        If objApproval.User_ID.StartsWith("T") = True Then
          objHDP = HDPManager.GetTechnician(objApproval.System_Code, GeneralManager.GetTemporaryTable, objApproval.User_ID.Replace("T", ""), objMessage)
        Else
          objHDP = HDPManager.GetUser(objApproval.System_Code, GeneralManager.GetTemporaryTable, objApproval.User_ID, objMessage)
        End If
        rStrEffectiveDate = objHDP.Effective_Date
        rStrEffectiveTime = objHDP.Effective_Time
        strUserID = objHDP.User_Login_ID
        If objApproval.User_ID.StartsWith("T") = False Then
          If objSystemAccess.UserID_Format = "2" Then
            strUserID = objHDP.Employee_ID
          End If
        End If
        If objHDP.User_Login_ID = "" Then strUserID = objHDP.Employee_ID
        strEmpID = objHDP.Employee_ID
      End If
      Call ApprovalDB.UpdateApproval(GeneralManager.GetCurrentCompanyCode, rLngUnikey, GeneralManager.GetCurrentUserID, rStrRemark, rStrApprovalStatus, rStrEffectiveDate, rStrEffectiveTime, strEmpID, objMessage)

      If rStrApprovalStatus = GeneralManager.GetApprovalStatusApproved Then
        If objApproval.HODApprover_By = "" Then
          If objApproval.HODApprover_ID = objApproval.Approver1_ID Then
            Call ApprovalDB.UpdateApproval(GeneralManager.GetCurrentCompanyCode, rLngUnikey, GeneralManager.GetCurrentUserID, rStrRemark, rStrApprovalStatus, rStrEffectiveDate, rStrEffectiveTime, strEmpID, objMessage)
          End If
        ElseIf objApproval.Approver1_By = "" Then
          If objApproval.Approver1_ID = objApproval.Approver2_ID Then
            Call ApprovalDB.UpdateApproval(GeneralManager.GetCurrentCompanyCode, rLngUnikey, GeneralManager.GetCurrentUserID, rStrRemark, rStrApprovalStatus, rStrEffectiveDate, rStrEffectiveTime, strEmpID, objMessage)
          End If
        End If
      End If

      Dim objEmployee As Employee = EmployeeManager.GetEmployee(strEmpID, objMessage)

      If rStrApprovalStatus = GeneralManager.GetApprovalStatusPending Then
        Dim strApproverName As String = ""
        '--- Send email request for approval to the hod approver
        '--- Get the from
        strEmailFrom = GeneralManager.GetEmailAddress
        '--- Get the recipient
        'objDelegation = GetDelegation(objApproval.Approver1_ID, objMessage)
        objDelegation = GetDelegation(objEmployee.HOD_ID, objMessage)
        If objDelegation.Delegatee_ID <> "" Then
          objUser = UserManager.GetUser(objDelegation.Delegatee_ID, objMessage)
          strEmailCC = objUser.Email

        End If

        objUser = UserManager.GetUser(objEmployee.HOD_ID, objMessage)
        If objUser IsNot Nothing Then
          strEmailRecipient = objUser.Email
          strApproverName = objUser.User_Name


          '--- Get the subject
          strEmailSubject = My.Resources.Message_EmailUserApprovalSubject
          '--- Get the content of the Email template.
          strEmailMessage = My.Resources.Message_EmailUserApprovalMessage
          'strDomainURL = "http://" & HttpContext.Current.Request.ServerVariables("SERVER_NAME") & HttpContext.Current.Request.ServerVariables("URL").Remove(HttpContext.Current.Request.ServerVariables("URL").LastIndexOf("/") + 1) & "login.aspx"
          strDomainURL = GeneralManager.GetSystemPath() & "login.aspx"

          If objSystemAccess.Navigate_Url.Contains("RCSUserBrowse.aspx") Or objSystemAccess.Navigate_Url.Contains("HDPUserBrowse.aspx") Then
            objApproval.User_ID = strUserID
          End If
          'Replace the following with actual values

          strEmailSubject = strEmailSubject.Replace("<App>", objSystemAccess.System_Description)
          strEmailSubject = strEmailSubject.Replace("<UserID>", objApproval.User_ID)
          strEmailSubject = strEmailSubject.Replace("<UserName>", objApproval.User_Name)
          strEmailMessage = strEmailMessage.Replace("<Approver>", strApproverName)
          strEmailMessage = strEmailMessage.Replace("<App>", objSystemAccess.System_Description)
          strEmailMessage = strEmailMessage.Replace("<UserID>", objApproval.User_ID)
          strEmailMessage = strEmailMessage.Replace("<UserName>", objApproval.User_Name)
          strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)
          'strEmailCC = strEmailCC & ";" & strEmailLimitedAdmin
          GeneralManager.SendEmail(strEmailFrom, strEmailRecipient, "", strEmailCC, strEmailSubject, strEmailMessage)

        End If

      ElseIf rStrApprovalStatus = GeneralManager.GetApprovalStatusApproved Then
        If objApproval.HODApprover_By = "" Then
          'Send e-Mail for first Approver
          Dim strApproverName As String = ""
          '--- Send email request for approval to the first approver
          '--- Get the from
          strEmailFrom = GeneralManager.GetEmailAddress
          '--- Get the recipient
          objDelegation = GetDelegation(objApproval.Approver1_ID, objMessage)

          If objDelegation.Delegatee_ID <> "" Then
            objUser = UserManager.GetUser(objDelegation.Delegatee_ID, objMessage)
            strEmailCC = objUser.Email

          End If

          objUser = UserManager.GetUser(objApproval.Approver1_ID, objMessage)
          If objUser IsNot Nothing Then
            strEmailRecipient = objUser.Email
            strApproverName = objUser.User_Name
            If objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionTwoLevelOr Then
              objUser = UserManager.GetUser(objApproval.Approver2_ID, objMessage)
              strEmailRecipient = strEmailRecipient & ";" & objUser.Email
              strApproverName = strApproverName & " / " & objUser.User_Name
              objDelegation = GetDelegation(objSystemAccess.Approver2_By, objMessage)
              If objDelegation.Delegatee_ID <> "" Then
                objUser = UserManager.GetUser(objDelegation.Delegatee_ID, objMessage)
                strEmailCC = strEmailCC & ";" & objUser.Email
              End If
            End If

            '--- Get the subject
            strEmailSubject = My.Resources.Message_EmailUserApprovalSubject
            '--- Get the content of the Email template.
            strEmailMessage = My.Resources.Message_EmailUserApprovalMessage
            'strDomainURL = "http://" & HttpContext.Current.Request.ServerVariables("SERVER_NAME") & HttpContext.Current.Request.ServerVariables("URL").Remove(HttpContext.Current.Request.ServerVariables("URL").LastIndexOf("/") + 1) & "login.aspx"
            strDomainURL = GeneralManager.GetSystemPath() & "login.aspx"

            If objSystemAccess.Navigate_Url.Contains("RCSUserBrowse.aspx") Or objSystemAccess.Navigate_Url.Contains("HDPUserBrowse.aspx") Then
              objApproval.User_ID = strUserID
            End If
            'Replace the following with actual values

            strEmailSubject = strEmailSubject.Replace("<App>", objSystemAccess.System_Description)
            strEmailSubject = strEmailSubject.Replace("<UserID>", objApproval.User_ID)
            strEmailSubject = strEmailSubject.Replace("<UserName>", objApproval.User_Name)
            strEmailMessage = strEmailMessage.Replace("<Approver>", strApproverName)
            strEmailMessage = strEmailMessage.Replace("<App>", objSystemAccess.System_Description)
            strEmailMessage = strEmailMessage.Replace("<UserID>", objApproval.User_ID)
            strEmailMessage = strEmailMessage.Replace("<UserName>", objApproval.User_Name)
            strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)
            'strEmailCC = strEmailCC & ";" & strEmailLimitedAdmin
            GeneralManager.SendEmail(strEmailFrom, strEmailRecipient, "", strEmailCC, strEmailSubject, strEmailMessage)

          End If
        ElseIf objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionTwoLevelAnd And objApproval.Approver1_By = "" Then
          'Send e-Mail for second approver
          strEmailFrom = GeneralManager.GetEmailAddress
          '--- Get the recepient
          objDelegation = GetDelegation(objApproval.Approver2_ID, objMessage)
          If objDelegation.Delegatee_ID <> "" Then
            objUser = UserManager.GetUser(objDelegation.Delegatee_ID, objMessage)
            strEmailCC = objUser.Email
          End If

          objUser = UserManager.GetUser(objApproval.Approver2_ID, objMessage)
          strEmailRecipient = objUser.Email
          '--- Get the subject
          strEmailSubject = My.Resources.Message_EmailUserApproval2Subject
          '--- Get the content of the Email template.
          strEmailMessage = My.Resources.Message_EmailUserApproval2Message
          'strDomainURL = "http://" & HttpContext.Current.Request.ServerVariables("SERVER_NAME") & HttpContext.Current.Request.ServerVariables("URL").Remove(HttpContext.Current.Request.ServerVariables("URL").LastIndexOf("/") + 1) & "login.aspx"
          strDomainURL = GeneralManager.GetSystemPath() & "login.aspx"

          If objSystemAccess.Navigate_Url.Contains("RCSUserBrowse.aspx") Or objSystemAccess.Navigate_Url.Contains("HDPUserBrowse.aspx") Then
            objApproval.User_ID = strUserID


          End If
          'Replace the following with actual values
          strEmailSubject = strEmailSubject.Replace("<App>", objApproval.System_Description)
          strEmailSubject = strEmailSubject.Replace("<UserID>", objApproval.User_ID)
          strEmailSubject = strEmailSubject.Replace("<UserName>", objApproval.User_Name)
          strEmailMessage = strEmailMessage.Replace("<Approver>", objUser.User_Name)
          strEmailMessage = strEmailMessage.Replace("<App>", objApproval.System_Description)
          strEmailMessage = strEmailMessage.Replace("<UserID>", objApproval.User_ID)
          strEmailMessage = strEmailMessage.Replace("<UserName>", objApproval.User_Name)
          objUser = UserManager.GetUser(GeneralManager.GetCurrentUserID, objMessage)
          strEmailMessage = strEmailMessage.Replace("<Approver1ID>", objUser.User_Name)
          strEmailMessage = strEmailMessage.Replace("<Approver1Date>", Format(Date.Now, GeneralManager.GetDateTimeReadOnlyFormatConfig))
          strEmailMessage = strEmailMessage.Replace("<Approver1Remark>", rStrRemark)
          strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)
          'If objSystemAccess.Navigate_Url.Contains("ICPUserBrowse.aspx") = False Then
          'strEmailCC = strEmailCC & ";" & strEmailLimitedAdmin
          GeneralManager.SendEmail(strEmailFrom, strEmailRecipient, "", strEmailCC, strEmailSubject, strEmailMessage)
          'End If

        End If

        'Send Email to Requester (Approved Request)

        strEmailFrom = GeneralManager.GetEmailAddress
        '--- Get the recepient
        objUser = UserManager.GetUser(objApproval.Created_By, objMessage)
        strEmailRecipient = objUser.Email
        '--- Get the subject
        strEmailSubject = My.Resources.Message_EmailRequesterApprovedSubject
        '--- Get the content of the Email template.
        strEmailMessage = My.Resources.Message_EmailRequesterApprovedMessage

        If objSystemAccess.Navigate_Url.Contains("RCSUserBrowse.aspx") Or objSystemAccess.Navigate_Url.Contains("HDPUserBrowse.aspx") Then
          objApproval.User_ID = strUserID
        End If
        'Replace the following with actual values
        strEmailSubject = strEmailSubject.Replace("<App>", objApproval.System_Description)
        strEmailSubject = strEmailSubject.Replace("<UserID>", objApproval.User_ID)
        strEmailSubject = strEmailSubject.Replace("<UserName>", objApproval.User_Name)
        strEmailMessage = strEmailMessage.Replace("<Requester>", objUser.User_Name)
        strEmailMessage = strEmailMessage.Replace("<App>", objApproval.System_Description)
        strEmailMessage = strEmailMessage.Replace("<UserID>", objApproval.User_ID)
        strEmailMessage = strEmailMessage.Replace("<UserName>", objApproval.User_Name)
        objUser = UserManager.GetUser(GeneralManager.GetCurrentUserID, objMessage)
        'strEmailMessage = strEmailMessage.Replace("<Approver>", objUser.User_Name)
        If objApproval.HODApprover_By = "" Then
          strEmailMessage = strEmailMessage.Replace("<ApproverInfo>", My.Resources.Message_EmailHODApproverInfo & My.Resources.Message_EmailWaitSecondApprover)
          strEmailMessage = strEmailMessage.Replace("<HODApproverID>", objUser.User_Name)
          strEmailMessage = strEmailMessage.Replace("<HODApproverDate>", Format(Date.Now, GeneralManager.GetDateTimeReadOnlyFormatConfig))
          strEmailMessage = strEmailMessage.Replace("<HODApproverRemark>", rStrRemark)
        ElseIf objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionTwoLevelAnd And objApproval.Approver1_By = "" Then
          '2level approval - and, wait for second level
          strEmailMessage = strEmailMessage.Replace("<ApproverInfo>", My.Resources.Message_EmailHODApproverInfo & My.Resources.Message_EmailFirstLevelApproverInfo & My.Resources.Message_EmailWaitSecondApprover)
          strEmailMessage = strEmailMessage.Replace("<HODApproverID>", objApproval.HODApprover_ByName)
          strEmailMessage = strEmailMessage.Replace("<HODApproverDate>", objApproval.HODApprover_Date)
          strEmailMessage = strEmailMessage.Replace("<HODApproverRemark>", objApproval.HODApprover_Remark)
          strEmailMessage = strEmailMessage.Replace("<Approver1ID>", objUser.User_Name)
          strEmailMessage = strEmailMessage.Replace("<Approver1Date>", Format(Date.Now, GeneralManager.GetDateTimeReadOnlyFormatConfig))
          strEmailMessage = strEmailMessage.Replace("<Approver1Remark>", rStrRemark)
        ElseIf objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionTwoLevelAnd And objApproval.Approver1_By <> "" Then
          '2level approval - and, finish for both level
          strEmailMessage = strEmailMessage.Replace("<ApproverInfo>", My.Resources.Message_EmailHODApproverInfo & My.Resources.Message_EmailFirstLevelApproverInfo & My.Resources.Message_EmailSecondLevelApproverInfo)
          strEmailMessage = strEmailMessage.Replace("<HODApproverID>", objApproval.HODApprover_ByName)
          strEmailMessage = strEmailMessage.Replace("<HODApproverDate>", objApproval.HODApprover_Date)
          strEmailMessage = strEmailMessage.Replace("<HODApproverRemark>", objApproval.HODApprover_Remark)
          strEmailMessage = strEmailMessage.Replace("<Approver1ID>", objApproval.Approver1_ByName)
          strEmailMessage = strEmailMessage.Replace("<Approver1Date>", objApproval.Approver1_Date)
          strEmailMessage = strEmailMessage.Replace("<Approver1Remark>", objApproval.Approver1_Remark)
          strEmailMessage = strEmailMessage.Replace("<Approver2ID>", objUser.User_Name)
          strEmailMessage = strEmailMessage.Replace("<Approver2Date>", Format(Date.Now, GeneralManager.GetDateTimeReadOnlyFormatConfig))
          strEmailMessage = strEmailMessage.Replace("<Approver2Remark>", rStrRemark)
        Else
          '1 level approval or 2level approval - or
          strEmailMessage = strEmailMessage.Replace("<ApproverInfo>", My.Resources.Message_EmailHODApproverInfo & My.Resources.Message_EmailFirstLevelApproverInfo)
          strEmailMessage = strEmailMessage.Replace("<HODApproverID>", objApproval.HODApprover_ByName)
          strEmailMessage = strEmailMessage.Replace("<HODApproverDate>", objApproval.HODApprover_Date)
          strEmailMessage = strEmailMessage.Replace("<HODApproverRemark>", objApproval.HODApprover_Remark)
          strEmailMessage = strEmailMessage.Replace("<Approver1ID>", objUser.User_Name)
          strEmailMessage = strEmailMessage.Replace("<Approver1Date>", Format(Date.Now, GeneralManager.GetDateTimeReadOnlyFormatConfig))
          strEmailMessage = strEmailMessage.Replace("<Approver1Remark>", rStrRemark)
        End If
        GeneralManager.SendEmail(strEmailFrom, strEmailRecipient, "", strEmailLimitedAdmin, strEmailSubject, strEmailMessage)

      ElseIf rStrApprovalStatus = GeneralManager.GetApprovalStatusRejected Then
        'Send Email to Requester (Rejected Request)

        strEmailFrom = GeneralManager.GetEmailAddress
        '--- Get the recepient
        objUser = UserManager.GetUser(objApproval.Created_By, objMessage)
        strEmailRecipient = objUser.Email
        '--- Get the subject
        strEmailSubject = My.Resources.Message_EmailRequesterRejectedSubject
        '--- Get the content of the Email template.
        strEmailMessage = My.Resources.Message_EmailRequesterRejectedMessage
        'strDomainURL = "http://" & HttpContext.Current.Request.ServerVariables("SERVER_NAME") & HttpContext.Current.Request.ServerVariables("URL").Remove(HttpContext.Current.Request.ServerVariables("URL").LastIndexOf("/") + 1) & "login.aspx"
        strDomainURL = GeneralManager.GetSystemPath() & "login.aspx"

        If objSystemAccess.Navigate_Url.Contains("RCSUserBrowse.aspx") Or objSystemAccess.Navigate_Url.Contains("HDPUserBrowse.aspx") Then
          objApproval.User_ID = strUserID
        End If
        'Replace the following with actual values
        strEmailSubject = strEmailSubject.Replace("<App>", objApproval.System_Description)
        strEmailSubject = strEmailSubject.Replace("<UserID>", objApproval.User_ID)
        strEmailSubject = strEmailSubject.Replace("<UserName>", objApproval.User_Name)
        strEmailMessage = strEmailMessage.Replace("<App>", objApproval.System_Description)
        strEmailMessage = strEmailMessage.Replace("<Creator>", objUser.User_Name)
        strEmailMessage = strEmailMessage.Replace("<UserID>", objApproval.User_ID)
        strEmailMessage = strEmailMessage.Replace("<UserName>", objApproval.User_Name)
        strEmailMessage = strEmailMessage.Replace("<Remark>", rStrRemark)
        objUser = UserManager.GetUser(GeneralManager.GetCurrentUserID, objMessage)
        strEmailMessage = strEmailMessage.Replace("<Approver>", objUser.User_Name)
        strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)
        GeneralManager.SendEmail(strEmailFrom, strEmailRecipient, "", strEmailLimitedAdmin, strEmailSubject, strEmailMessage)
      End If
      TransferEffectiveUser(True, objMessage)
      Return objMessage
    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function DeleteApproval(ByVal rStrSystemCode As String, ByVal rStrUserID As String) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs user deletion.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      Call ApprovalDB.DeleteApproval(GeneralManager.GetCurrentCompanyCode, rStrSystemCode, rStrUserID, objMessage)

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

  Public Shared Function InsertApproval(ByVal rObjApproval As Approval) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs user deletion.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objMessage As MessageObject = Nothing
    Dim objSystemAccess As SystemAccess
    Dim objDelegation As Approval
    Dim objUser As User
    Dim strEmailFrom As String
    Dim strEmailRecepient As String
    Dim strEmailSubject As String
    Dim strEmailMessage As String
    Dim strEmailCC As String = ""
    Dim strApproverName As String = ""
    Dim strDomainURL As String = ""
    Dim strEmpID As String = ""
    Dim strRequestRefNo As String = ""
    Try
      rObjApproval.Created_By = GeneralManager.GetCurrentUserID
      rObjApproval.LastModified_By = GeneralManager.GetCurrentUserID
      objMessage = New MessageObject()
      Call ApprovalDB.InsertApproval(rObjApproval, objMessage)

      objSystemAccess = SystemAccessManager.GetServer(rObjApproval.System_Code, objMessage)
      If objSystemAccess Is Nothing Then
        strEmpID = rObjApproval.User_ID
      Else
        If objSystemAccess.Navigate_Url.Contains("IFUNDUserBrowse.aspx") Then
          Dim objIFUNDUser As IFUND
          objIFUNDUser = IFUNDManager.GetUser(rObjApproval.System_Code, GeneralManager.GetTemporaryTable, rObjApproval.User_ID, objMessage)
          strEmpID = objIFUNDUser.Employee_ID
        ElseIf objSystemAccess.Navigate_Url.Contains("ACMSUserBrowse.aspx") Then
          Dim objACMSUser As ACMS
          objACMSUser = ACMSManager.GetUser(rObjApproval.System_Code, GeneralManager.GetTemporaryTable, rObjApproval.User_ID, objMessage)
          strEmpID = objACMSUser.Employee_ID
        ElseIf objSystemAccess.Navigate_Url.Contains("CFSUserBrowse.aspx") Then
          Dim objCFSUser As CFS
          objCFSUser = CFSManager.GetUser(rObjApproval.System_Code, GeneralManager.GetTemporaryTable, rObjApproval.User_ID, objMessage)
          strEmpID = objCFSUser.Employee_ID
        ElseIf objSystemAccess.Navigate_Url.Contains("CLSUserBrowse.aspx") Then
          Dim objCLSUser As CLS
          objCLSUser = CLSManager.GetUser(rObjApproval.System_Code, GeneralManager.GetTemporaryTable, rObjApproval.User_ID, objMessage)
          strEmpID = objCLSUser.Employee_ID
        ElseIf objSystemAccess.Navigate_Url.Contains("CMSUserBrowse.aspx") Then
          Dim objCMSUser As CMS
          objCMSUser = CMSManager.GetUser(rObjApproval.System_Code, GeneralManager.GetTemporaryTable, rObjApproval.User_ID, objMessage)
          strEmpID = objCMSUser.Employee_ID
        ElseIf objSystemAccess.Navigate_Url.Contains("ExternalUserBrowse.aspx") Then
          Dim objExternalUser As External
          objExternalUser = ExternalManager.GetUser(rObjApproval.System_Code, GeneralManager.GetTemporaryTable, rObjApproval.User_ID, objMessage)
          strEmpID = objExternalUser.Employee_ID
        ElseIf objSystemAccess.Navigate_Url.Contains("FPSUserBrowse.aspx") Then
          Dim objFPSUser As FPS
          objFPSUser = FPSManager.GetUser(rObjApproval.System_Code, GeneralManager.GetTemporaryTable, rObjApproval.User_ID, objMessage)
          strEmpID = objFPSUser.Employee_ID
        ElseIf objSystemAccess.Navigate_Url.Contains("ICPUserBrowse.aspx") Then
          Dim objICPUser As ICP
          objICPUser = ICPManager.GetUser(rObjApproval.System_Code, GeneralManager.GetTemporaryTable, rObjApproval.User_ID, objMessage)
          strEmpID = objICPUser.Employee_ID
        ElseIf objSystemAccess.Navigate_Url.Contains("RMIUserBrowse.aspx") Then
          Dim objRMIUser As RMI
          objRMIUser = RMIManager.GetUser(rObjApproval.System_Code, GeneralManager.GetTemporaryTable, rObjApproval.User_ID, objMessage)
          strEmpID = objRMIUser.Employee_ID
        ElseIf objSystemAccess.Navigate_Url.Contains("StandardUserBrowse.aspx") Or objSystemAccess.Navigate_Url.Contains("ICTSUserBrowse.aspx") Then
          Dim objStandardUser As StandardUser
          objStandardUser = StandardUserManager.GetUser(rObjApproval.System_Code, GeneralManager.GetTemporaryTable, rObjApproval.User_ID, objMessage)
          strEmpID = objStandardUser.Employee_ID
        ElseIf objSystemAccess.Navigate_Url.Contains("RCSUserBrowse.aspx") Then
          Dim objRCS As RCS
          objRCS = RCSManager.GetUser(rObjApproval.System_Code, GeneralManager.GetTemporaryTable, rObjApproval.User_ID, objMessage)
          strEmpID = objRCS.Employee_ID
        ElseIf objSystemAccess.Navigate_Url.Contains("HDPUserBrowse.aspx") Then
          Dim objHDP As HDP
          If rObjApproval.User_ID.StartsWith("T") = True Then
            objHDP = HDPManager.GetTechnician(rObjApproval.System_Code, GeneralManager.GetTemporaryTable, rObjApproval.User_ID.Replace("T", ""), objMessage)
          Else
            objHDP = HDPManager.GetUser(rObjApproval.System_Code, GeneralManager.GetTemporaryTable, rObjApproval.User_ID, objMessage)
          End If
          strEmpID = objHDP.Employee_ID
        End If
      End If

      Dim objEmployee As Employee = EmployeeManager.GetEmployee(strEmpID, objMessage)


      If rObjApproval.Status = GeneralManager.GetApprovalStatusPending Then
        'Send email User Password
        strEmailFrom = GeneralManager.GetEmailAddress
        '--- Get the recepient
        'objDelegation = GetDelegation(objSystemAccess.Approver1_By, objMessage)
        objDelegation = GetDelegation(objEmployee.HOD_ID, objMessage)

        If objDelegation.Delegatee_ID <> "" Then
          objUser = UserManager.GetUser(objDelegation.Delegatee_ID, objMessage)
          strEmailCC = objUser.Email
        End If

        'objUser = UserManager.GetUser(objSystemAccess.Approver1_By, objMessage)
        objUser = UserManager.GetUser(objEmployee.HOD_ID, objMessage)
        If objUser IsNot Nothing Then
          strEmailRecepient = objUser.Email
          strApproverName = objUser.User_Name
          'If objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionTwoLevelOr Then
          '  objUser = UserManager.GetUser(objSystemAccess.Approver2_By, objMessage)
          '  strEmailRecepient = strEmailRecepient & ";" & objUser.Email
          '  strApproverName = strApproverName & " / " & objUser.User_Name
          '  objDelegation = GetDelegation(objSystemAccess.Approver2_By, objMessage)
          '  If objDelegation.Delegatee_ID <> "" Then
          '    objUser = UserManager.GetUser(objDelegation.Delegatee_ID, objMessage)
          '    strEmailCC = strEmailCC & ";" & objUser.Email
          '  End If
          'End If
          If objSystemAccess IsNot Nothing Then


            If objSystemAccess.Navigate_Url.Contains("RCSUserBrowse.aspx") Then
              Dim objRCSTemp As RCS = New RCS()
              objRCSTemp = RCSManager.GetUser(objSystemAccess.System_Code, GeneralManager.GetTemporaryTable, rObjApproval.User_ID, objMessage)
              If Not objRCSTemp Is Nothing Then
                rObjApproval.User_ID = objRCSTemp.User_Login_ID
              End If
            ElseIf objSystemAccess.Navigate_Url.Contains("HDPUserBrowse.aspx") Then

              Dim objHDPTemp As HDP
              If rObjApproval.User_ID.StartsWith("T") = True Then
                objHDPTemp = HDPManager.GetTechnician(objSystemAccess.System_Code, GeneralManager.GetTemporaryTable, rObjApproval.User_ID.Replace("T", ""), objMessage)
              Else
                objHDPTemp = HDPManager.GetUser(objSystemAccess.System_Code, GeneralManager.GetTemporaryTable, rObjApproval.User_ID, objMessage)
              End If

              If rObjApproval.User_ID.StartsWith("T") = False Then
                If objSystemAccess.UserID_Format = "2" Then
                  rObjApproval.User_ID = objHDPTemp.Employee_ID
                End If
              Else
                rObjApproval.User_ID = objHDPTemp.User_Login_ID
              End If
              If objHDPTemp.User_Login_ID = "" Then rObjApproval.User_ID = objHDPTemp.Employee_ID

              'If Not objHDPTemp Is Nothing Then
              '  rObjApproval.User_ID = objHDPTemp.User_Login_ID
              'End If
            End If
          Else
            Dim lstApprovalItem As List(Of Approval)
            lstApprovalItem = ApprovalManager.GetApprovalItems(rObjApproval.Request_ID, rObjApproval.User_ID, objMessage, "")
            If lstApprovalItem.Count > 1 Then Return objMessage
          End If

          If objSystemAccess IsNot Nothing Then
            '--- Get the subject
            strEmailSubject = My.Resources.Message_EmailUserApprovalSubject
            '--- Get the content of the Email template.
            strEmailMessage = My.Resources.Message_EmailUserApprovalMessage
          Else
            '--- Get the subject
            strEmailSubject = My.Resources.Message_EmailItemApprovalSubject
            '--- Get the content of the Email template.
            strEmailMessage = My.Resources.Message_EmailItemApprovalMessage
          End If


          'strDomainURL = "http://" & HttpContext.Current.Request.ServerVariables("SERVER_NAME") & HttpContext.Current.Request.ServerVariables("URL").Replace("ApprovalBrowse.aspx", "login.aspx")
          'strDomainURL = "http://" & HttpContext.Current.Request.ServerVariables("SERVER_NAME") & HttpContext.Current.Request.ServerVariables("URL").Remove(HttpContext.Current.Request.ServerVariables("URL").LastIndexOf("/") + 1) & "login.aspx"
          strDomainURL = GeneralManager.GetSystemPath() & "login.aspx"

          'Replace the following with actual values


          strEmailSubject = strEmailSubject.Replace("<UserID>", rObjApproval.User_ID)

          strEmailSubject = strEmailSubject.Replace("<UserName>", rObjApproval.User_Name)
          strEmailMessage = strEmailMessage.Replace("<Approver>", strApproverName)
          If objSystemAccess IsNot Nothing Then
            strEmailMessage = strEmailMessage.Replace("<App>", objSystemAccess.System_Description)
            strEmailSubject = strEmailSubject.Replace("<App>", objSystemAccess.System_Description)
          Else
            strEmailMessage = strEmailMessage.Replace("<App>", "On-Boarding Form")
            strEmailSubject = strEmailSubject.Replace("<App>", "On-Boarding Form")
          End If
          Dim objRequestItem As RequestItem = New RequestItem
          objRequestItem = RequestItemManager.GetRequestItem(rObjApproval.Request_ID, objMessage)
          If objRequestItem IsNot Nothing Then strRequestRefNo = objRequestItem.Request_RefNo
          strEmailMessage = strEmailMessage.Replace("<UserID>", rObjApproval.User_ID)
          strEmailMessage = strEmailMessage.Replace("<RequestRefNo>", strRequestRefNo)
          strEmailMessage = strEmailMessage.Replace("<UserName>", rObjApproval.User_Name)
          strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)
          GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage)
        End If

      End If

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

  Public Shared Function GetOutstandingRequests(ByVal rStrRequesterID As String, ByVal rStrSystemDesc As String, ByVal rStrSystemCompanyName As String, ByVal rStrUserID As String, ByVal rStrUserName As String, ByVal rStrRequestType As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of Approval)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Server browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim lstApproval As List(Of Approval) = New List(Of Approval)

    Try

      rObjMessage = New MessageObject()
      lstApproval = ApprovalDB.GetOutstandingRequests(GeneralManager.GetCurrentCompanyCode, rStrRequesterID, rStrSystemDesc, rStrSystemCompanyName, rStrUserID, rStrUserName, rStrRequestType, rObjMessage, rStrSort)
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


  Public Shared Function UpdateApprovalItem(ByVal rStrRequestSysNo As String, ByVal rStrItemCode As String, ByVal rStrUserID As String, ByVal rStrRemark As String, ByVal rStrApprovalStatus As String) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs user deletion.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objMessage As MessageObject = Nothing

    Dim objApproval As Approval
    Dim objDelegation As Approval
    Dim lstItemRequest As List(Of Approval) = New List(Of Approval)

    Dim strEmailFrom As String
    Dim strEmailRecepient As String = ""
    Dim strEmailCC As String = ""
    Dim strEmailSubject As String
    Dim strEmailMessage As String
    Dim objUser As New User
    Dim strPassword As String = ""
    Dim strDomainURL As String = ""
    Dim rStrEffectiveDate As String = ""
    Dim rStrEffectiveTime As String = ""
    Dim strEmpID As String = ""
    Dim strUserID As String = ""
    Dim strEmailLimitedAdmin As String = ""
    Dim strRequestRefNo As String = ""
    Dim objRequestItem As RequestItem = Nothing
    Try

      objMessage = New MessageObject()

      Dim lstUser As List(Of User) = UserManager.GetUsersByUserGroup(GeneralManager.GetGroupLimitedAdmin, objMessage, "", GeneralManager.GetStatusActive)
      For i = 0 To lstUser.Count - 1
        If strEmailLimitedAdmin = "" Then
          strEmailLimitedAdmin = lstUser(i).Email
        Else
          strEmailLimitedAdmin = strEmailLimitedAdmin & ";" & lstUser(i).Email
        End If
      Next

      objRequestItem = RequestItemManager.GetRequestItem(rStrRequestSysNo, objMessage)
      If objRequestItem IsNot Nothing Then strRequestRefNo = objRequestItem.Request_RefNo
      lstItemRequest = GetApprovalItems(rStrRequestSysNo, rStrUserID, objMessage, "")
      For i = 0 To lstItemRequest.Count - 1
        If lstItemRequest.Item(i).HODApprover_By <> "" Then
          objApproval = GetApprovalItem(rStrRequestSysNo, lstItemRequest.Item(i).System_Code, rStrUserID, objMessage)
          Call ApprovalDB.UpdateApprovalItem(GeneralManager.GetCurrentCompanyCode, rStrRequestSysNo, lstItemRequest.Item(i).System_Code, rStrUserID, GeneralManager.GetCurrentUserID, rStrRemark, rStrApprovalStatus, rStrEffectiveDate, rStrEffectiveTime, strEmpID, objMessage)
        Else
          Call ApprovalDB.UpdateApprovalItem(GeneralManager.GetCurrentCompanyCode, rStrRequestSysNo, rStrItemCode, rStrUserID, GeneralManager.GetCurrentUserID, rStrRemark, rStrApprovalStatus, rStrEffectiveDate, rStrEffectiveTime, strEmpID, objMessage)
          If lstItemRequest.Item(i).HODApprover_ID = lstItemRequest.Item(i).Approver1_ID And lstItemRequest.Item(i).HODApprover_ID <> "" Then
            Call ApprovalDB.UpdateApprovalItem(GeneralManager.GetCurrentCompanyCode, rStrRequestSysNo, rStrItemCode, rStrUserID, GeneralManager.GetCurrentUserID, rStrRemark, rStrApprovalStatus, rStrEffectiveDate, rStrEffectiveTime, strEmpID, objMessage)
          End If
          Exit For
        End If
      Next

      Dim objEmployee As Employee = EmployeeManager.GetEmployee(rStrUserID, objMessage)

      If rStrApprovalStatus = GeneralManager.GetApprovalStatusPending Then
        Dim strApproverName As String = ""
        '--- Send email request for approval to the hod approver
        '--- Get the from
        strEmailFrom = GeneralManager.GetEmailAddress
        '--- Get the recepient
        objDelegation = GetDelegation(objEmployee.HOD_ID, objMessage)
        If objDelegation.Delegatee_ID <> "" Then
          objUser = UserManager.GetUser(objDelegation.Delegatee_ID, objMessage)
          strEmailCC = objUser.Email

        End If

        objUser = UserManager.GetUser(objEmployee.HOD_ID, objMessage)
        If objUser IsNot Nothing Then
          strEmailRecepient = objUser.Email
          strApproverName = objUser.User_Name


          '--- Get the subject
          strEmailSubject = My.Resources.Message_EmailItemApprovalSubject
          '--- Get the content of the Email template.
          strEmailMessage = My.Resources.Message_EmailItemApprovalMessage
          'strDomainURL = "http://" & HttpContext.Current.Request.ServerVariables("SERVER_NAME") & HttpContext.Current.Request.ServerVariables("URL").Remove(HttpContext.Current.Request.ServerVariables("URL").LastIndexOf("/") + 1) & "login.aspx"
          strDomainURL = GeneralManager.GetSystemPath() & "login.aspx"
          'Replace the following with actual values


          strEmailSubject = strEmailSubject.Replace("<UserID>", objEmployee.Employee_ID)
          strEmailSubject = strEmailSubject.Replace("<UserName>", objEmployee.Employee_Name)
          strEmailMessage = strEmailMessage.Replace("<Approver>", strApproverName)

          strEmailMessage = strEmailMessage.Replace("<UserID>", objEmployee.Employee_ID)
          strEmailMessage = strEmailMessage.Replace("<UserName>", objEmployee.Employee_Name)
          strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)
          strEmailMessage = strEmailMessage.Replace("<RequestRefNo>", strRequestRefNo)
          'strEmailCC = strEmailCC & ";" & strEmailLimitedAdmin
          GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage)

        End If
        
      ElseIf rStrApprovalStatus = GeneralManager.GetApprovalStatusApproved Then
        Dim lstApproverList As List(Of String) = New List(Of String)

        For i = 0 To lstItemRequest.Count - 1
          If lstItemRequest.Item(i).HODApprover_By = "" Then
            If lstItemRequest.Item(i).HODApprover_ID <> lstItemRequest.Item(i).Approver1_ID Then

              For j = 0 To lstApproverList.Count - 1
                If lstApproverList(j) = lstItemRequest.Item(i).Approver1_ID Then
                  Continue For
                End If
              Next

              lstApproverList.Add(lstItemRequest.Item(i).Approver1_ID)
              objApproval = GetApprovalItem(rStrRequestSysNo, lstItemRequest.Item(i).System_Code, rStrUserID, objMessage)
              'Send e-Mail for first approver
              Dim strApproverName As String = ""
              '--- Send email request for approval to the approver
              '--- Get the from
              strEmailFrom = GeneralManager.GetEmailAddress
              '--- Get the recepient
              objDelegation = GetDelegation(objApproval.Approver1_ID, objMessage)
              If objDelegation.Delegatee_ID <> "" Then
                objUser = UserManager.GetUser(objDelegation.Delegatee_ID, objMessage)
                strEmailCC = objUser.Email

              End If

              objUser = UserManager.GetUser(objApproval.Approver1_ID, objMessage)
              strEmailRecepient = objUser.Email
              strApproverName = objUser.User_Name


              '--- Get the subject
              strEmailSubject = My.Resources.Message_EmailItemApprovalSubject
              '--- Get the content of the Email template.
              strEmailMessage = My.Resources.Message_EmailItemApprovalMessage
              'strDomainURL = "http://" & HttpContext.Current.Request.ServerVariables("SERVER_NAME") & HttpContext.Current.Request.ServerVariables("URL").Remove(HttpContext.Current.Request.ServerVariables("URL").LastIndexOf("/") + 1) & "login.aspx"
              strDomainURL = GeneralManager.GetSystemPath() & "login.aspx"
              'Replace the following with actual values

              strEmailSubject = strEmailSubject.Replace("<App>", objApproval.System_Description)
              strEmailSubject = strEmailSubject.Replace("<UserID>", objApproval.User_ID)
              strEmailSubject = strEmailSubject.Replace("<UserName>", objApproval.User_Name)
              strEmailMessage = strEmailMessage.Replace("<Approver>", strApproverName)
              strEmailMessage = strEmailMessage.Replace("<App>", objApproval.System_Description)
              strEmailMessage = strEmailMessage.Replace("<UserID>", objApproval.User_ID)
              strEmailMessage = strEmailMessage.Replace("<UserName>", objApproval.User_Name)
              strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)
              strEmailMessage = strEmailMessage.Replace("<RequestRefNo>", strRequestRefNo)
              'strEmailCC = strEmailCC & ";" & strEmailLimitedAdmin
              GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage)

            End If
          End If
        Next



        objApproval = GetApprovalItem(rStrRequestSysNo, lstItemRequest.Item(0).System_Code, rStrUserID, objMessage)
        'Send Email to Requester (Approved Request)

        strEmailFrom = GeneralManager.GetEmailAddress
        '--- Get the recepient
        objUser = UserManager.GetUser(objApproval.Created_By, objMessage)
        strEmailRecepient = objUser.Email
        '--- Get the subject
        strEmailSubject = My.Resources.Message_EmailItemRequestApprovedSubject
        '--- Get the content of the Email template.
        strEmailMessage = My.Resources.Message_EmailItemRequestApprovedMessage

        'Replace the following with actual values
        strEmailSubject = strEmailSubject.Replace("<App>", objApproval.System_Description)
        strEmailSubject = strEmailSubject.Replace("<UserID>", objApproval.User_ID)
        strEmailSubject = strEmailSubject.Replace("<UserName>", objApproval.User_Name)
        strEmailMessage = strEmailMessage.Replace("<Requester>", objUser.User_Name)
        strEmailMessage = strEmailMessage.Replace("<App>", objApproval.System_Description)
        strEmailMessage = strEmailMessage.Replace("<UserID>", objApproval.User_ID)
        strEmailMessage = strEmailMessage.Replace("<UserName>", objApproval.User_Name)
        strEmailMessage = strEmailMessage.Replace("<RequestRefNo>", strRequestRefNo)
        objUser = UserManager.GetUser(GeneralManager.GetCurrentUserID, objMessage)
        'strEmailMessage = strEmailMessage.Replace("<Approver>", objUser.User_Name)

        If objApproval.Approver1_By = "" Then
          strEmailMessage = strEmailMessage.Replace("<ApproverInfo>", My.Resources.Message_EmailHODApproverInfo & My.Resources.Message_EmailWaitSecondApprover)
          strEmailMessage = strEmailMessage.Replace("<HODApproverID>", objUser.User_Name)
          strEmailMessage = strEmailMessage.Replace("<HODApproverDate>", Format(Date.Now, GeneralManager.GetDateTimeReadOnlyFormatConfig))
          strEmailMessage = strEmailMessage.Replace("<HODApproverRemark>", rStrRemark)
        Else
          '1 level approval or 2level approval - or
          strEmailMessage = strEmailMessage.Replace("<ApproverInfo>", My.Resources.Message_EmailHODApproverInfo & My.Resources.Message_EmailFirstLevelApproverInfo)
          strEmailMessage = strEmailMessage.Replace("<HODApproverID>", objApproval.HODApprover_ByName)
          strEmailMessage = strEmailMessage.Replace("<HODApproverDate>", objApproval.HODApprover_Date)
          strEmailMessage = strEmailMessage.Replace("<HODApproverRemark>", objApproval.HODApprover_Remark)
          strEmailMessage = strEmailMessage.Replace("<Approver1ID>", objUser.User_Name)
          strEmailMessage = strEmailMessage.Replace("<Approver1Date>", Format(Date.Now, GeneralManager.GetDateTimeReadOnlyFormatConfig))
          strEmailMessage = strEmailMessage.Replace("<Approver1Remark>", rStrRemark)
        End If


        GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailLimitedAdmin, strEmailSubject, strEmailMessage)
        Dim objMaster As Master
        'Send Email to Item Provider
        If objApproval.Approver1_By <> "" Or (objApproval.HODApprover_By <> "" And objApproval.Approver1_ID = "") Then
          Dim lstRequestItemDetails As List(Of RequestItem) = New List(Of RequestItem)
          lstRequestItemDetails = RequestItemManager.GetRequestItemDetails(rStrRequestSysNo, GeneralManager.GetItemProviderCorporateSecretaryCode, "", "", objMessage, "")
          If lstRequestItemDetails.Count > 0 Then
            'Send email for Item provider Corporate secretary

            strEmailFrom = GeneralManager.GetEmailAddress
            '--- Get the recepient
            strEmailRecepient = ""
            lstUser = UserManager.GetUsersByItemProvider(GeneralManager.GetItemProviderCorporateSecretaryCode, objMessage, "", GeneralManager.GetStatusActive)
            For i = 0 To lstUser.Count - 1
              If strEmailRecepient = "" Then
                strEmailRecepient = lstUser(i).Email
              Else
                strEmailRecepient = strEmailRecepient & ";" & lstUser(i).Email
              End If
            Next

            '--- Get the subject
            strEmailSubject = My.Resources.Message_EmailItemRequestItemProviderSubject
            '--- Get the content of the Email template.
            strEmailMessage = My.Resources.Message_EmailItemRequestItemProviderMessage
            objMaster = MasterManager.GetMaster(GeneralManager.GetItemProviderCorporateSecretaryCode, "SYSITEMPROVIDER", objMessage)
            'Replace the following with actual values

            strEmailSubject = strEmailSubject.Replace("<UserID>", objApproval.User_ID)
            strEmailSubject = strEmailSubject.Replace("<UserName>", objApproval.User_Name)
            strEmailMessage = strEmailMessage.Replace("<Requester>", objUser.User_Name)
            strEmailMessage = strEmailMessage.Replace("<ItemProviderType>", objMaster.Description)
            strEmailMessage = strEmailMessage.Replace("<UserID>", objApproval.User_ID)
            strEmailMessage = strEmailMessage.Replace("<UserName>", objApproval.User_Name)
            strEmailMessage = strEmailMessage.Replace("<RequestRefNo>", strRequestRefNo)
            objUser = UserManager.GetUser(GeneralManager.GetCurrentUserID, objMessage)

            GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", "", strEmailSubject, strEmailMessage)


          End If
          lstRequestItemDetails = RequestItemManager.GetRequestItemDetails(rStrRequestSysNo, GeneralManager.GetItemProviderITCode, "", "", objMessage, "")
          If lstRequestItemDetails.Count > 0 Then
            'Send email for Item provider IT Helpdesk

            strEmailFrom = GeneralManager.GetEmailAddress
            '--- Get the recepient
            strEmailRecepient = ""
            lstUser = UserManager.GetUsersByItemProvider(GeneralManager.GetItemProviderITCode, objMessage, "", GeneralManager.GetStatusActive)
            For i = 0 To lstUser.Count - 1
              If strEmailRecepient = "" Then
                strEmailRecepient = lstUser(i).Email
              Else
                strEmailRecepient = strEmailRecepient & ";" & lstUser(i).Email
              End If
            Next

            '--- Get the subject
            strEmailSubject = My.Resources.Message_EmailItemRequestItemProviderSubject
            '--- Get the content of the Email template.
            strEmailMessage = My.Resources.Message_EmailItemRequestItemProviderMessage
            objMaster = MasterManager.GetMaster(GeneralManager.GetItemProviderCorporateSecretaryCode, "SYSITEMPROVIDER", objMessage)
            'Replace the following with actual values

            strEmailSubject = strEmailSubject.Replace("<UserID>", objApproval.User_ID)
            strEmailSubject = strEmailSubject.Replace("<UserName>", objApproval.User_Name)
            strEmailMessage = strEmailMessage.Replace("<Requester>", objUser.User_Name)
            strEmailMessage = strEmailMessage.Replace("<ItemProviderType>", objMaster.Description)
            strEmailMessage = strEmailMessage.Replace("<UserID>", objApproval.User_ID)
            strEmailMessage = strEmailMessage.Replace("<UserName>", objApproval.User_Name)
            strEmailMessage = strEmailMessage.Replace("<RequestRefNo>", strRequestRefNo)
            objUser = UserManager.GetUser(GeneralManager.GetCurrentUserID, objMessage)

            GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", "", strEmailSubject, strEmailMessage)


          End If
          lstRequestItemDetails = RequestItemManager.GetRequestItemDetails(rStrRequestSysNo, GeneralManager.GetItemProviderHRCode, "", "", objMessage, "")
          If lstRequestItemDetails.Count > 0 Then
            'Send email for Item provider HR Admin

            strEmailFrom = GeneralManager.GetEmailAddress
            '--- Get the recepient
            strEmailRecepient = ""
            lstUser = UserManager.GetUsersByItemProvider(GeneralManager.GetItemProviderHRCode, objMessage, "", GeneralManager.GetStatusActive)
            For i = 0 To lstUser.Count - 1
              If strEmailRecepient = "" Then
                strEmailRecepient = lstUser(i).Email
              Else
                strEmailRecepient = strEmailRecepient & ";" & lstUser(i).Email
              End If
            Next

            '--- Get the subject
            strEmailSubject = My.Resources.Message_EmailItemRequestItemProviderSubject
            '--- Get the content of the Email template.
            strEmailMessage = My.Resources.Message_EmailItemRequestItemProviderMessage
            objMaster = MasterManager.GetMaster(GeneralManager.GetItemProviderCorporateSecretaryCode, "SYSITEMPROVIDER", objMessage)
            'Replace the following with actual values

            strEmailSubject = strEmailSubject.Replace("<UserID>", objApproval.User_ID)
            strEmailSubject = strEmailSubject.Replace("<UserName>", objApproval.User_Name)
            strEmailMessage = strEmailMessage.Replace("<Requester>", objUser.User_Name)
            strEmailMessage = strEmailMessage.Replace("<ItemProviderType>", objMaster.Description)
            strEmailMessage = strEmailMessage.Replace("<UserID>", objApproval.User_ID)
            strEmailMessage = strEmailMessage.Replace("<UserName>", objApproval.User_Name)
            strEmailMessage = strEmailMessage.Replace("<RequestRefNo>", strRequestRefNo)
            objUser = UserManager.GetUser(GeneralManager.GetCurrentUserID, objMessage)

            GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", "", strEmailSubject, strEmailMessage)


          End If
        End If

      ElseIf rStrApprovalStatus = GeneralManager.GetApprovalStatusRejected Then
        'Send Email to Requester (Rejected Request)
        objApproval = GetApprovalItem(rStrRequestSysNo, lstItemRequest.Item(0).System_Code, rStrUserID, objMessage)
        strEmailFrom = GeneralManager.GetEmailAddress
        '--- Get the recepient
        objUser = UserManager.GetUser(objApproval.Created_By, objMessage)
        strEmailRecepient = objUser.Email
        '--- Get the subject
        strEmailSubject = My.Resources.Message_EmailItemRequestRejectedSubject
        '--- Get the content of the Email template.
        strEmailMessage = My.Resources.Message_EmailItemRequestRejectedMessage
        'strDomainURL = "http://" & HttpContext.Current.Request.ServerVariables("SERVER_NAME") & HttpContext.Current.Request.ServerVariables("URL").Remove(HttpContext.Current.Request.ServerVariables("URL").LastIndexOf("/") + 1) & "login.aspx"
        strDomainURL = GeneralManager.GetSystemPath() & "login.aspx"

        'Replace the following with actual values
        strEmailSubject = strEmailSubject.Replace("<App>", objApproval.System_Description)
        strEmailSubject = strEmailSubject.Replace("<UserID>", objApproval.User_ID)
        strEmailSubject = strEmailSubject.Replace("<UserName>", objApproval.User_Name)
        strEmailMessage = strEmailMessage.Replace("<App>", objApproval.System_Description)
        strEmailMessage = strEmailMessage.Replace("<Creator>", objUser.User_Name)
        strEmailMessage = strEmailMessage.Replace("<UserID>", objApproval.User_ID)
        strEmailMessage = strEmailMessage.Replace("<UserName>", objApproval.User_Name)
        strEmailMessage = strEmailMessage.Replace("<Remark>", rStrRemark)
        strEmailMessage = strEmailMessage.Replace("<RequestRefNo>", strRequestRefNo)
        objUser = UserManager.GetUser(GeneralManager.GetCurrentUserID, objMessage)
        strEmailMessage = strEmailMessage.Replace("<Approver>", objUser.User_Name)
        strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)
        GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailLimitedAdmin, strEmailSubject, strEmailMessage)
      End If
      TransferEffectiveUser(True, objMessage)
      Return objMessage
    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function DeleteApprovalItems(ByVal rStrRequestSysNo As String) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs user deletion.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      Call ApprovalDB.DeleteApprovalItems(GeneralManager.GetCurrentCompanyCode, rStrRequestSysNo, objMessage)

      Return objMessage
    Catch ex As Exception
      Return objMessage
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

  Public Shared Function InsertUpdateDelegation(ByVal rObjApproval As Approval) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs user deletion.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objMessage As MessageObject = Nothing

    Try
      rObjApproval.Created_By = GeneralManager.GetCurrentUserID
      rObjApproval.LastModified_By = GeneralManager.GetCurrentUserID
      objMessage = New MessageObject()
      Call ApprovalDB.InsertUpdateDelegation(rObjApproval, objMessage)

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
    strEmailSubject = My.Resources.Message_EmailNewDelegationSubject
    '--- Get the content of the Email template.
    strEmailMessage = My.Resources.Message_EmailNewDelegationMessage

    'strDomainURL = "http://" & HttpContext.Current.Request.ServerVariables("SERVER_NAME") & HttpContext.Current.Request.ServerVariables("URL").Replace("EmployeeEntry.aspx", "login.aspx")
    strDomainURL = GeneralManager.GetSystemPath() & "login.aspx"

    'Replace the following with actual values
    strEmailSubject = strEmailSubject.Replace("<DelegationType>", "Approver")
    strEmailMessage = strEmailMessage.Replace("<DelegationType>", "Approver")
    strEmailMessage = strEmailMessage.Replace("<UserName>", rObjDelegation.Delegatee_Name)
    strEmailMessage = strEmailMessage.Replace("<RequesterName>", rObjDelegation.Approver_Name)
    strEmailMessage = strEmailMessage.Replace("<FromDate>", rObjDelegation.Delegate_Period_From)
    strEmailMessage = strEmailMessage.Replace("<ToDate>", rObjDelegation.Delegate_Period_To)
    strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)

    If strEmailRecepient <> "" Then GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage)

    '--- end of Email  to limited admin

    Return objMessage
  End Function

  Public Shared Function SendEmailStopDelegation(ByVal rObjDelegation As Approval) As MessageObject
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
    strEmailSubject = My.Resources.Message_EmailStopDelegationSubject
    '--- Get the content of the Email template.
    strEmailMessage = My.Resources.Message_EmailStopDelegationMessage

    'strDomainURL = "http://" & HttpContext.Current.Request.ServerVariables("SERVER_NAME") & HttpContext.Current.Request.ServerVariables("URL").Replace("EmployeeEntry.aspx", "login.aspx")
    strDomainURL = GeneralManager.GetSystemPath() & "login.aspx"

    'Replace the following with actual values
    strEmailSubject = strEmailSubject.Replace("<DelegationType>", "Approver")
    strEmailMessage = strEmailMessage.Replace("<DelegationType>", "Approver")
    strEmailMessage = strEmailMessage.Replace("<UserName>", rObjDelegation.Delegatee_Name)
    strEmailMessage = strEmailMessage.Replace("<RequesterName>", rObjDelegation.Approver_Name)
    strEmailMessage = strEmailMessage.Replace("<FromDate>", rObjDelegation.Delegate_Period_From)
    strEmailMessage = strEmailMessage.Replace("<ToDate>", rObjDelegation.Delegate_Period_To)
    strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)

    If strEmailRecepient <> "" Then GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage)

    '--- end of Email  to limited admin

    Return objMessage
  End Function

#End Region

#Region "Transfer Effective User"
  Public Shared Sub TransferEffectiveUser(ByVal rBlnSendEmail As Boolean, ByVal rObjMessage As MessageObject)
    Dim i As Integer
    Dim j As Integer
    Dim strEmailSubject As String
    Dim strEmailMessage As String
    Dim strEmailFrom As String
    Dim strEmailRecepient As String
    Dim strPassword As String = ""
    Dim strDomainURL As String
    Dim strEmailNewAccountMessage As String = My.Resources.Message_EmailNewAccountMessage
    Dim strEmailNewAccountMessageApp As String = My.Resources.Message_EmailNewAccountMessageApp
    Dim strEmailNewAccountSubject As String = My.Resources.Message_EmailNewAccountSubject
    Dim strEmailNewAccountSubjectApp As String = My.Resources.Message_EmailNewAccountSubjectApp
    Dim strEmailUserUpdateMessageApp As String = My.Resources.Message_EmailUserUpdateMessageApp
    Dim strEmailUserUpdateSubjectApp As String = My.Resources.Message_EmailUserUpdateSubjectApp

    Dim lstSystemAccess As List(Of SystemAccess) = New List(Of SystemAccess)
    rObjMessage = New MessageObject
    Try

      strEmailFrom = GeneralManager.GetEmailAddress
      lstSystemAccess = SystemAccessManager.GetServers("", "", "", GeneralManager.GetStatusActive, rObjMessage, "")
      For i = 0 To lstSystemAccess.Count - 1 
        Dim objSystemAccess As SystemAccess = lstSystemAccess(i)



        If SystemAccessManager.TestDatabaseConnection(objSystemAccess) = "OK" Then
          If objSystemAccess.Navigate_Url.Contains("IFUNDUserBrowse.aspx") Then
            Dim lstIFUNDUser As List(Of IFUND) = New List(Of IFUND)
            lstIFUNDUser = IFUNDManager.GetUsers(objSystemAccess.System_Code, GeneralManager.GetTemporaryTable, "", "", "", "", rObjMessage, "")
            For j = 0 To lstIFUNDUser.Count - 1
              Dim objIFUNDUser As IFUND = lstIFUNDUser(j)
              objIFUNDUser = IFUNDManager.GetUser(objSystemAccess.System_Code, GeneralManager.GetTemporaryTable, objIFUNDUser.User_ID, rObjMessage)
              Dim dteEffective As Date = Date.Now
              If objIFUNDUser.Effective_Date <> "" Then dteEffective = DateTime.Parse(objIFUNDUser.Effective_Date & " " & objIFUNDUser.Effective_Time)
              If DateDiff(DateInterval.Second, Date.Now, dteEffective) <= 0 And objIFUNDUser.Approval_Status = GeneralManager.GetApprovalStatusApprovedWithEffectiveDate Then

                Dim objIFUNDHistory As SystemAccess = SystemAccessManager.GetLastHistory(objIFUNDUser.User_ID, objSystemAccess.System_Code, rObjMessage)
                IFUNDManager.TransferUser(objIFUNDUser)
                If objIFUNDHistory.Request_Type <> GeneralManager.GetRequestDelete And objIFUNDHistory.Request_Type <> GeneralManager.GetRequestDisable And objIFUNDHistory.Request_Type <> GeneralManager.GetRequestMassDelete And rBlnSendEmail = True Then

                  If objIFUNDHistory.Request_Type = GeneralManager.GetRequestNew Then
                    strEmailRecepient = objIFUNDUser.Email
                    strPassword = IFUNDManager.ResetUserPassword(objIFUNDUser.System_Code, "", objIFUNDUser.User_ID, rObjMessage, False)
                    strEmailSubject = strEmailNewAccountSubjectApp
                    '--- Get the content of the Email template.
                    strEmailMessage = strEmailNewAccountMessageApp

                  Else
                    strEmailSubject = strEmailUserUpdateSubjectApp
                    '--- Get the content of the Email template.
                    strEmailMessage = strEmailUserUpdateMessageApp
                    strEmailRecepient = objIFUNDUser.Email
                  End If

                  'Replace the following with actual values
                  strEmailSubject = strEmailSubject.Replace("<App>", objSystemAccess.System_Description)
                  strEmailSubject = strEmailSubject.Replace("<UserID>", objIFUNDUser.User_ID)
                  strEmailSubject = strEmailSubject.Replace("<UserName>", objIFUNDUser.User_Name)
                  strEmailMessage = strEmailMessage.Replace("<App>", objSystemAccess.System_Description)
                  strEmailMessage = strEmailMessage.Replace("<UserName>", objIFUNDUser.User_Name)
                  strEmailMessage = strEmailMessage.Replace("<UserID>", objIFUNDUser.User_ID)
                  If objSystemAccess.Password_Generate = GeneralManager.GetYesCode Then
                    strEmailMessage = strEmailMessage.Replace("<Password>", strPassword)
                  Else
                    strEmailMessage = strEmailMessage.Replace("<Password>", objSystemAccess.Password_Type_Desc)
                  End If
                  If objIFUNDUser.User_ID <> "" Then GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", "", strEmailSubject, strEmailMessage)
                ElseIf objIFUNDHistory.Request_Type = GeneralManager.GetRequestDisable Then
                  Dim objEmployee As Employee
                  objEmployee = EmployeeManager.GetEmployeeInformation(objIFUNDUser.Employee_ID, rObjMessage)

                  If Not objEmployee Is Nothing Then
                    objEmployee.Action = "UPDATE"
                    objEmployee.Status = GeneralManager.GetStatusInactive
                    EmployeeManager.InsertUpdateEmployee(objEmployee)
                  End If
                End If
              End If
            Next

             
          ElseIf objSystemAccess.Navigate_Url.Contains("ACMSUserBrowse.aspx") Then
            Dim lstACMSUser As List(Of ACMS) = New List(Of ACMS)
            lstACMSUser = ACMSManager.GetUsers(objSystemAccess.System_Code, GeneralManager.GetTemporaryTable, "", "", "", "", "", "", rObjMessage, "")
            For j = 0 To lstACMSUser.Count - 1
              Dim objACMSUser As ACMS = lstACMSUser(j)
              objACMSUser = ACMSManager.GetUser(objSystemAccess.System_Code, GeneralManager.GetTemporaryTable, objACMSUser.User_ID, rObjMessage)
              Dim dteEffective As Date = Date.Now
              If objACMSUser.Effective_Date <> "" Then dteEffective = DateTime.Parse(objACMSUser.Effective_Date & " " & objACMSUser.Effective_Time)
              If DateDiff(DateInterval.Second, Date.Now, dteEffective) <= 0 And objACMSUser.Approval_Status = GeneralManager.GetApprovalStatusApprovedWithEffectiveDate Then

                Dim objACMSHistory As SystemAccess = SystemAccessManager.GetLastHistory(objACMSUser.User_ID, objSystemAccess.System_Code, rObjMessage)
                ACMSManager.TransferUser(objACMSUser)
                If objACMSHistory.Request_Type <> GeneralManager.GetRequestDelete And objACMSHistory.Request_Type <> GeneralManager.GetRequestDisable And objACMSHistory.Request_Type <> GeneralManager.GetRequestMassDelete And rBlnSendEmail = True Then

                  If objACMSHistory.Request_Type = GeneralManager.GetRequestNew Then
                    strEmailRecepient = objACMSUser.Email
                    strPassword = ACMSManager.ResetUserPassword(objACMSUser.System_Code, "", objACMSUser.User_ID, rObjMessage, False)
                    strEmailSubject = strEmailNewAccountSubjectApp
                    '--- Get the content of the Email template.
                    strEmailMessage = strEmailNewAccountMessageApp

                  Else
                    strEmailSubject = strEmailUserUpdateSubjectApp
                    '--- Get the content of the Email template.
                    strEmailMessage = strEmailUserUpdateMessageApp
                    strEmailRecepient = objACMSUser.Email
                  End If

                  'Replace the following with actual values
                  strEmailSubject = strEmailSubject.Replace("<App>", objSystemAccess.System_Description)
                  strEmailSubject = strEmailSubject.Replace("<UserID>", objACMSUser.User_ID)
                  strEmailSubject = strEmailSubject.Replace("<UserName>", objACMSUser.User_Name)
                  strEmailMessage = strEmailMessage.Replace("<App>", objSystemAccess.System_Description)
                  strEmailMessage = strEmailMessage.Replace("<UserID>", objACMSUser.User_ID)
                  strEmailMessage = strEmailMessage.Replace("<UserName>", objACMSUser.User_Name)
                  If objSystemAccess.Password_Generate = GeneralManager.GetYesCode Then
                    strEmailMessage = strEmailMessage.Replace("<Password>", strPassword)
                  Else
                    strEmailMessage = strEmailMessage.Replace("<Password>", objSystemAccess.Password_Type_Desc)
                  End If
                  If objACMSUser.User_ID <> "" Then GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", "", strEmailSubject, strEmailMessage)
                ElseIf objACMSHistory.Request_Type = GeneralManager.GetRequestDisable Then
                  Dim objEmployee As Employee
                  objEmployee = EmployeeManager.GetEmployeeInformation(objACMSUser.Employee_ID, rObjMessage)

                  If Not objEmployee Is Nothing Then
                    objEmployee.Action = "UPDATE"
                    objEmployee.Status = GeneralManager.GetStatusInactive
                    EmployeeManager.InsertUpdateEmployee(objEmployee)
                  End If
                End If
              End If
            Next

            
          ElseIf objSystemAccess.Navigate_Url.Contains("CFSUserBrowse.aspx") Then
            Dim lstCFSUser As List(Of CFS) = New List(Of CFS)
            lstCFSUser = CFSManager.GetUsers(objSystemAccess.System_Code, GeneralManager.GetTemporaryTable, "", "", "", "", rObjMessage, "")
            For j = 0 To lstCFSUser.Count - 1
              Dim objCFSUser As CFS = lstCFSUser(j)
              objCFSUser = CFSManager.GetUser(objSystemAccess.System_Code, GeneralManager.GetTemporaryTable, objCFSUser.User_ID, rObjMessage)
              Dim dteEffective As Date = Date.Now
              If objCFSUser.Effective_Date <> "" Then dteEffective = DateTime.Parse(objCFSUser.Effective_Date & " " & objCFSUser.Effective_Time)
              If DateDiff(DateInterval.Second, Date.Now, dteEffective) <= 0 And objCFSUser.Approval_Status = GeneralManager.GetApprovalStatusApprovedWithEffectiveDate Then

                Dim objCFSHistory As SystemAccess = SystemAccessManager.GetLastHistory(objCFSUser.User_ID, objSystemAccess.System_Code, rObjMessage)
                CFSManager.TransferUser(objCFSUser)
                If objCFSHistory.Request_Type <> GeneralManager.GetRequestDelete And objCFSHistory.Request_Type <> GeneralManager.GetRequestDisable And objCFSHistory.Request_Type <> GeneralManager.GetRequestMassDelete And rBlnSendEmail = True Then

                  If objCFSHistory.Request_Type = GeneralManager.GetRequestNew Then
                    strEmailRecepient = objCFSUser.Email
                    strPassword = CFSManager.ResetUserPassword(objCFSUser.System_Code, "", objCFSUser.User_ID, rObjMessage, False)
                    strEmailSubject = strEmailNewAccountSubjectApp
                    '--- Get the content of the Email template.
                    strEmailMessage = strEmailNewAccountMessageApp

                  Else
                    strEmailSubject = strEmailUserUpdateSubjectApp
                    '--- Get the content of the Email template.
                    strEmailMessage = strEmailUserUpdateMessageApp
                    strEmailRecepient = objCFSUser.Email
                  End If

                  'Replace the following with actual values
                  strEmailSubject = strEmailSubject.Replace("<App>", objSystemAccess.System_Description)
                  strEmailSubject = strEmailSubject.Replace("<UserID>", objCFSUser.User_ID)
                  strEmailSubject = strEmailSubject.Replace("<UserName>", objCFSUser.User_Name)
                  strEmailMessage = strEmailMessage.Replace("<App>", objSystemAccess.System_Description)
                  strEmailMessage = strEmailMessage.Replace("<UserID>", objCFSUser.User_ID)
                  strEmailMessage = strEmailMessage.Replace("<UserName>", objCFSUser.User_Name)
                  If objSystemAccess.Password_Generate = GeneralManager.GetYesCode Then
                    strEmailMessage = strEmailMessage.Replace("<Password>", strPassword)
                  Else
                    strEmailMessage = strEmailMessage.Replace("<Password>", objSystemAccess.Password_Type_Desc)
                  End If
                  If objCFSUser.User_ID <> "" Then GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", "", strEmailSubject, strEmailMessage)
                ElseIf objCFSHistory.Request_Type = GeneralManager.GetRequestDisable Then
                  Dim objEmployee As Employee
                  objEmployee = EmployeeManager.GetEmployeeInformation(objCFSUser.Employee_ID, rObjMessage)

                  If Not objEmployee Is Nothing Then
                    objEmployee.Action = "UPDATE"
                    objEmployee.Status = GeneralManager.GetStatusInactive
                    EmployeeManager.InsertUpdateEmployee(objEmployee)
                  End If
                End If
              End If
            Next

 
          ElseIf objSystemAccess.Navigate_Url.Contains("CLSUserBrowse.aspx") Then
            Dim lstCLSUser As List(Of CLS) = New List(Of CLS)
            lstCLSUser = CLSManager.GetUsers(objSystemAccess.System_Code, GeneralManager.GetTemporaryTable, "", "", "", "", rObjMessage, "")
            For j = 0 To lstCLSUser.Count - 1
              Dim objCLSUser As CLS = lstCLSUser(j)
              objCLSUser = CLSManager.GetUser(objSystemAccess.System_Code, GeneralManager.GetTemporaryTable, objCLSUser.User_ID, rObjMessage)

              Dim dteEffective As Date = Date.Now
              If objCLSUser.Effective_Date <> "" Then dteEffective = DateTime.Parse(objCLSUser.Effective_Date & " " & objCLSUser.Effective_Time)
              If DateDiff(DateInterval.Second, Date.Now, dteEffective) <= 0 And objCLSUser.Approval_Status = GeneralManager.GetApprovalStatusApprovedWithEffectiveDate Then

                Dim objCLSHistory As SystemAccess = SystemAccessManager.GetLastHistory(objCLSUser.User_ID, objSystemAccess.System_Code, rObjMessage)
                CLSManager.TransferUser(objCLSUser)
                If objCLSHistory.Request_Type <> GeneralManager.GetRequestDelete And objCLSHistory.Request_Type <> GeneralManager.GetRequestDisable And objCLSHistory.Request_Type <> GeneralManager.GetRequestMassDelete And rBlnSendEmail = True Then

                  If objCLSHistory.Request_Type = GeneralManager.GetRequestNew Then
                    strEmailRecepient = objCLSUser.Email
                    strPassword = CLSManager.ResetUserPassword(objCLSUser.System_Code, "", objCLSUser.User_ID, rObjMessage, False)
                    strEmailSubject = strEmailNewAccountSubjectApp
                    '--- Get the content of the Email template.
                    strEmailMessage = strEmailNewAccountMessageApp

                  Else
                    strEmailSubject = strEmailUserUpdateSubjectApp
                    '--- Get the content of the Email template.
                    strEmailMessage = strEmailUserUpdateMessageApp
                    strEmailRecepient = objCLSUser.Email
                  End If

                  'Replace the following with actual values
                  strEmailSubject = strEmailSubject.Replace("<App>", objSystemAccess.System_Description)
                  strEmailSubject = strEmailSubject.Replace("<UserID>", objCLSUser.User_ID)
                  strEmailSubject = strEmailSubject.Replace("<UserName>", objCLSUser.User_Name)
                  strEmailMessage = strEmailMessage.Replace("<App>", objSystemAccess.System_Description)
                  strEmailMessage = strEmailMessage.Replace("<UserID>", objCLSUser.User_ID)
                  strEmailMessage = strEmailMessage.Replace("<UserName>", objCLSUser.User_Name)
                  If objSystemAccess.Password_Generate = GeneralManager.GetYesCode Then
                    strEmailMessage = strEmailMessage.Replace("<Password>", strPassword)
                  Else
                    strEmailMessage = strEmailMessage.Replace("<Password>", objSystemAccess.Password_Type_Desc)
                  End If
                  If objCLSUser.User_ID <> "" Then GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", "", strEmailSubject, strEmailMessage)
                ElseIf objCLSHistory.Request_Type = GeneralManager.GetRequestDisable Then
                  Dim objEmployee As Employee
                  objEmployee = EmployeeManager.GetEmployeeInformation(objCLSUser.Employee_ID, rObjMessage)

                  If Not objEmployee Is Nothing Then
                    objEmployee.Action = "UPDATE"
                    objEmployee.Status = GeneralManager.GetStatusInactive
                    EmployeeManager.InsertUpdateEmployee(objEmployee)
                  End If
                End If
              End If
            Next


          ElseIf objSystemAccess.Navigate_Url.Contains("CMSUserBrowse.aspx") Then
            Dim lstCMSUser As List(Of CMS) = New List(Of CMS)
            lstCMSUser = CMSManager.GetUsers(objSystemAccess.System_Code, GeneralManager.GetTemporaryTable, "", "", "", "", "", "", rObjMessage, "")
            For j = 0 To lstCMSUser.Count - 1
              Dim objCMSUser As CMS = lstCMSUser(j)
              objCMSUser = CMSManager.GetUser(objSystemAccess.System_Code, GeneralManager.GetTemporaryTable, objCMSUser.User_ID, rObjMessage)
              Dim dteEffective As Date = Date.Now
              If objCMSUser.Effective_Date <> "" Then dteEffective = DateTime.Parse(objCMSUser.Effective_Date & " " & objCMSUser.Effective_Time)
              If DateDiff(DateInterval.Second, Date.Now, dteEffective) <= 0 And objCMSUser.Approval_Status = GeneralManager.GetApprovalStatusApprovedWithEffectiveDate Then

                Dim objCMSHistory As SystemAccess = SystemAccessManager.GetLastHistory(objCMSUser.User_ID, objSystemAccess.System_Code, rObjMessage)
                CMSManager.TransferUser(objCMSUser)
                If objCMSHistory.Request_Type <> GeneralManager.GetRequestDelete And objCMSHistory.Request_Type <> GeneralManager.GetRequestDisable And objCMSHistory.Request_Type <> GeneralManager.GetRequestMassDelete And rBlnSendEmail = True Then

                  If objCMSHistory.Request_Type = GeneralManager.GetRequestNew Then
                    strEmailRecepient = objCMSUser.Email
                    strPassword = CMSManager.ResetUserPassword(objCMSUser.System_Code, "", objCMSUser.User_ID, rObjMessage, False)
                    strEmailSubject = strEmailNewAccountSubjectApp
                    '--- Get the content of the Email template.
                    strEmailMessage = strEmailNewAccountMessageApp

                  Else
                    strEmailSubject = strEmailUserUpdateSubjectApp
                    '--- Get the content of the Email template.
                    strEmailMessage = strEmailUserUpdateMessageApp
                    strEmailRecepient = objCMSUser.Email
                  End If

                  'Replace the following with actual values
                  strEmailSubject = strEmailSubject.Replace("<App>", objSystemAccess.System_Description)
                  strEmailSubject = strEmailSubject.Replace("<UserID>", objCMSUser.User_ID)
                  strEmailSubject = strEmailSubject.Replace("<UserName>", objCMSUser.User_Name)
                  strEmailMessage = strEmailMessage.Replace("<App>", objSystemAccess.System_Description)
                  strEmailMessage = strEmailMessage.Replace("<UserID>", objCMSUser.User_ID)
                  strEmailMessage = strEmailMessage.Replace("<UserName>", objCMSUser.User_Name)
                  If objSystemAccess.Password_Generate = GeneralManager.GetYesCode Then
                    strEmailMessage = strEmailMessage.Replace("<Password>", strPassword)
                  Else
                    strEmailMessage = strEmailMessage.Replace("<Password>", objSystemAccess.Password_Type_Desc)
                  End If
                  If objCMSUser.User_ID <> "" Then GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", "", strEmailSubject, strEmailMessage)
                ElseIf objCMSHistory.Request_Type = GeneralManager.GetRequestDisable Then
                  Dim objEmployee As Employee
                  objEmployee = EmployeeManager.GetEmployeeInformation(objCMSUser.Employee_ID, rObjMessage)

                  If Not objEmployee Is Nothing Then
                    objEmployee.Action = "UPDATE"
                    objEmployee.Status = GeneralManager.GetStatusInactive
                    EmployeeManager.InsertUpdateEmployee(objEmployee)
                  End If
                End If
              End If
            Next
 

          ElseIf objSystemAccess.Navigate_Url.Contains("ExternalUserBrowse.aspx") Then
            Dim lstExternalUser As List(Of External) = New List(Of External)
            lstExternalUser = ExternalManager.GetUsers(objSystemAccess.System_Code, GeneralManager.GetTemporaryTable, "", "", "", "", rObjMessage, "")
            For j = 0 To lstExternalUser.Count - 1
              Dim objExternalUser As External = lstExternalUser(j)
              objExternalUser = ExternalManager.GetUser(objSystemAccess.System_Code, GeneralManager.GetTemporaryTable, objExternalUser.User_ID, rObjMessage)
              Dim dteEffective As Date = Date.Now
              If objExternalUser.Effective_Date <> "" Then dteEffective = DateTime.Parse(objExternalUser.Effective_Date & " " & objExternalUser.Effective_Time)
              If DateDiff(DateInterval.Second, Date.Now, dteEffective) <= 0 And objExternalUser.Approval_Status = GeneralManager.GetApprovalStatusApprovedWithEffectiveDate Then

                Dim objExternalHistory As SystemAccess = SystemAccessManager.GetLastHistory(objExternalUser.User_ID, objSystemAccess.System_Code, rObjMessage)
                Dim objExternalRequestDisable As SystemAccess = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, objExternalUser.Employee_ID, "", rObjMessage)
                Dim strExternalRequestStatus As String = ""
                If objExternalRequestDisable IsNot Nothing Then
                  strExternalRequestStatus = objExternalRequestDisable.Request_Type
                End If
                ExternalManager.TransferUser(objExternalUser)
                If objExternalHistory.Request_Type <> GeneralManager.GetRequestDelete And objExternalHistory.Request_Type <> GeneralManager.GetRequestDisable And objExternalHistory.Request_Type <> GeneralManager.GetRequestMassDelete And rBlnSendEmail = True Then

                  If objExternalHistory.Request_Type = GeneralManager.GetRequestNew Then
                    strEmailRecepient = objExternalUser.Email
                    strEmailSubject = strEmailNewAccountSubjectApp
                    '--- Get the content of the Email template.
                    'strEmailMessage = strEmailNewAccountMessageApp
                    strEmailMessage = My.Resources.ExternalMessage_EmailNewAccountMessageApp

                  Else
                    strEmailSubject = strEmailUserUpdateSubjectApp
                    '--- Get the content of the Email template.
                    strEmailMessage = strEmailUserUpdateMessageApp
                    strEmailRecepient = objExternalUser.Email
                  End If

                  'Replace the following with actual values
                  strEmailSubject = strEmailSubject.Replace("<App>", objSystemAccess.System_Description)
                  strEmailSubject = strEmailSubject.Replace("<UserID>", objExternalUser.User_ID)
                  strEmailSubject = strEmailSubject.Replace("<UserName>", objExternalUser.User_Name)
                  strEmailMessage = strEmailMessage.Replace("<App>", objSystemAccess.System_Description)

                  strEmailMessage = strEmailMessage.Replace("<UserName>", objExternalUser.User_Name)
                  If objSystemAccess.System_Description.ToLower.Contains("net") Then
                    strEmailMessage = strEmailMessage.Replace("<LoginInformation>", "Your User ID and Password are below.<br><br>User ID: <UserID><br>Password: <Password><br><br>")
                    strEmailMessage = strEmailMessage.Replace("<UserID>", objExternalUser.User_ID)
                    strEmailMessage = strEmailMessage.Replace("<Password>", "Icof1234" & "<br><br>Please click <a href='" & objSystemAccess.Remark & "'>here</a> to login & refer <a href='<domain>'>here</a> for Netsuite Login User Guide.")
                  ElseIf objSystemAccess.System_Description.ToLower.Contains("sap") Then
                    strEmailMessage = strEmailMessage.Replace("<LoginInformation>", "Your User ID and Password are below.<br><br>User ID: <UserID><br>Password: <Password><br><br>")
                    strEmailMessage = strEmailMessage.Replace("<UserID>", objExternalUser.User_ID)
                    strEmailMessage = strEmailMessage.Replace("<Password>", "Icof1234")
                  Else
                    strEmailMessage = strEmailMessage.Replace("<LoginInformation>", "Your User ID and Password are below.<br><br>User ID: <UserID><br>Password: <Password><br><br>")
                    strEmailMessage = strEmailMessage.Replace("<UserID>", objExternalUser.User_ID)
                    If objSystemAccess.Password_Generate = GeneralManager.GetYesCode Then
                      strEmailMessage = strEmailMessage.Replace("<Password>", "123456")
                    Else
                      strEmailMessage = strEmailMessage.Replace("<Password>", objSystemAccess.Password_Type_Desc)
                    End If
                  End If

                  strDomainURL = GeneralManager.GetSystemPath & "reports/NetSuite Login User Guide.pdf"
                  'strDomainURL = "http://sgdc2-icof-web1/uam/reports/NetSuite Login User Guide.pdf"
                  strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)

                  If objExternalUser.User_ID <> "" Then GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", "", strEmailSubject, strEmailMessage)
                ElseIf objExternalHistory.Request_Type = GeneralManager.GetRequestDisable Or (objExternalHistory.Request_Type = GeneralManager.GetRequestDelete And strExternalRequestStatus = GeneralManager.GetRequestDisable) Then
                  Dim objEmployee As Employee
                  objEmployee = EmployeeManager.GetEmployeeInformation(objExternalUser.Employee_ID, rObjMessage)

                  If Not objEmployee Is Nothing And Not (objExternalHistory.Request_Type = GeneralManager.GetRequestDelete And strExternalRequestStatus = GeneralManager.GetRequestDisable) Then
                    objEmployee.Action = "UPDATE"
                    objEmployee.Status = GeneralManager.GetStatusInactive
                    EmployeeManager.InsertUpdateEmployee(objEmployee)
                  End If

                  'SEND EMAIL TO APPROVER THAT THERE'S MASS DISABLE USER FOR EXTERNAL APP
                  Dim objApprover As User = UserManager.GetUser(objSystemAccess.Approver1_By, rObjMessage)
                  If objApprover IsNot Nothing Then

                    strEmailSubject = My.Resources.ExternalMessage_EmailMassDisableSubjectExternal
                    '--- Get the content of the Email template.
                    strEmailMessage = My.Resources.ExternalMessage_EmailMassDisableMessageExternal
                    strEmailRecepient = objApprover.Email

                    'Replace the following with actual values
                    strEmailSubject = strEmailSubject.Replace("<App>", objSystemAccess.System_Description)
                    strEmailSubject = strEmailSubject.Replace("<UserID>", objExternalUser.User_ID)
                    strEmailSubject = strEmailSubject.Replace("<UserName>", objExternalUser.User_Name)
                    strEmailMessage = strEmailMessage.Replace("<App>", objSystemAccess.System_Description)
                    strEmailMessage = strEmailMessage.Replace("<UserID>", objExternalUser.User_ID)
                    strEmailMessage = strEmailMessage.Replace("<UserName>", objExternalUser.User_Name)
                    strEmailMessage = strEmailMessage.Replace("<ApproverName>", objApprover.User_Name)
                    If objSystemAccess.Password_Generate = GeneralManager.GetYesCode Then
                      strEmailMessage = strEmailMessage.Replace("<Password>", strPassword)
                    Else
                      strEmailMessage = strEmailMessage.Replace("<Password>", objSystemAccess.Password_Type_Desc)
                    End If
                    strEmailMessage = strEmailMessage.Replace("<EffectiveDate>", Format(dteEffective, GeneralManager.GetDateTimeFullFormatConfig))
                    'If objSystemAccess.System_Description.Contains("Net") Then
                    '  strEmailMessage = strEmailMessage.Replace("<Domain>", "<br><br>Please click <a href='" & objSystemAccess.Remark & "'>here</a> to login.")
                    'Else
                    strEmailMessage = strEmailMessage.Replace("<Domain>", "")
                    'End If

                    If objExternalUser.User_ID <> "" Then GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", "", strEmailSubject, strEmailMessage)
                  End If
                End If
              End If
            Next
 
          ElseIf objSystemAccess.Navigate_Url.Contains("FPSUserBrowse.aspx") Then
            Dim lstFPSUser As List(Of FPS) = New List(Of FPS)
            lstFPSUser = FPSManager.GetUsers(objSystemAccess.System_Code, GeneralManager.GetTemporaryTable, "", "", "", "", "", rObjMessage, "")
            For j = 0 To lstFPSUser.Count - 1
              Dim objFPSUser As FPS = lstFPSUser(j)
              objFPSUser = FPSManager.GetUser(objSystemAccess.System_Code, GeneralManager.GetTemporaryTable, objFPSUser.User_ID, rObjMessage)
              If SystemAccessManager.CheckVersion(objFPSUser.User_ID, objFPSUser.Employee_ID, objSystemAccess.System_Code, rObjMessage) = False Then
                Continue For
              End If
              Dim dteEffective As Date = Date.Now
              If objFPSUser.Effective_Date <> "" Then dteEffective = DateTime.Parse(objFPSUser.Effective_Date & " " & objFPSUser.Effective_Time)
              If DateDiff(DateInterval.Second, Date.Now, dteEffective) <= 0 And objFPSUser.Approval_Status = GeneralManager.GetApprovalStatusApprovedWithEffectiveDate Then

                Dim objFPSHistory As SystemAccess = SystemAccessManager.GetLastHistory(objFPSUser.User_ID, objSystemAccess.System_Code, rObjMessage)
                FPSManager.TransferUser(objFPSUser)
                If objFPSHistory.Request_Type <> GeneralManager.GetRequestDelete And objFPSHistory.Request_Type <> GeneralManager.GetRequestDisable And objFPSHistory.Request_Type <> GeneralManager.GetRequestMassDelete And rBlnSendEmail = True Then

                  If objFPSHistory.Request_Type = GeneralManager.GetRequestNew Then
                    strEmailRecepient = objFPSUser.Email
                    strPassword = FPSManager.ResetUserPassword(objFPSUser.System_Code, "", objFPSUser.User_ID, rObjMessage, False)
                    strEmailSubject = strEmailNewAccountSubjectApp
                    '--- Get the content of the Email template.
                    strEmailMessage = strEmailNewAccountMessageApp

                  Else
                    strEmailSubject = strEmailUserUpdateSubjectApp
                    '--- Get the content of the Email template.
                    strEmailMessage = strEmailUserUpdateMessageApp
                    strEmailRecepient = objFPSUser.Email
                  End If

                  'Replace the following with actual values
                  strEmailSubject = strEmailSubject.Replace("<App>", objSystemAccess.System_Description)
                  strEmailSubject = strEmailSubject.Replace("<UserID>", objFPSUser.User_ID)
                  strEmailSubject = strEmailSubject.Replace("<UserName>", objFPSUser.User_Name)
                  strEmailMessage = strEmailMessage.Replace("<App>", objSystemAccess.System_Description)
                  strEmailMessage = strEmailMessage.Replace("<UserID>", objFPSUser.User_ID)
                  strEmailMessage = strEmailMessage.Replace("<UserName>", objFPSUser.User_Name)
                  If objSystemAccess.Password_Generate = GeneralManager.GetYesCode Then
                    strEmailMessage = strEmailMessage.Replace("<Password>", strPassword)
                  Else
                    strEmailMessage = strEmailMessage.Replace("<Password>", objSystemAccess.Password_Type_Desc)
                  End If
                  If objFPSUser.User_ID <> "" Then GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", "", strEmailSubject, strEmailMessage)
                ElseIf objFPSHistory.Request_Type = GeneralManager.GetRequestDisable Then
                  Dim objEmployee As Employee
                  objEmployee = EmployeeManager.GetEmployeeInformation(objFPSUser.Employee_ID, rObjMessage)

                  If Not objEmployee Is Nothing Then
                    objEmployee.Action = "UPDATE"
                    objEmployee.Status = GeneralManager.GetStatusInactive
                    EmployeeManager.InsertUpdateEmployee(objEmployee)
                  End If
                End If
              End If
            Next
 
          ElseIf objSystemAccess.Navigate_Url.Contains("ICPUserBrowse.aspx") Then
            Dim lstICPUser As List(Of ICP) = New List(Of ICP)
            lstICPUser = ICPManager.GetUsers(objSystemAccess.System_Code, GeneralManager.GetTemporaryTable, "", "", "", "", rObjMessage, "")
            For j = 0 To lstICPUser.Count - 1
              Dim objICPUser As ICP = lstICPUser(j)
              objICPUser = ICPManager.GetUser(objSystemAccess.System_Code, GeneralManager.GetTemporaryTable, objICPUser.User_ID, rObjMessage)
              Dim dteEffective As Date = Date.Now
              If objICPUser.Effective_Date <> "" Then dteEffective = DateTime.Parse(objICPUser.Effective_Date & " " & objICPUser.Effective_Time)

              If DateDiff(DateInterval.Second, Date.Now, dteEffective) <= 0 And objICPUser.Approval_Status = GeneralManager.GetApprovalStatusApprovedWithEffectiveDate Then

                Dim objICPHistory As SystemAccess = SystemAccessManager.GetLastHistory(objICPUser.User_ID, objSystemAccess.System_Code, rObjMessage)
                ICPManager.TransferUser(objICPUser)
                If objICPHistory.Request_Type <> GeneralManager.GetRequestDelete And objICPHistory.Request_Type <> GeneralManager.GetRequestDisable And objICPHistory.Request_Type <> GeneralManager.GetRequestMassDelete And rBlnSendEmail = True Then
                  If objICPHistory.Request_Type = GeneralManager.GetRequestNew Then
                    strEmailRecepient = objICPUser.Email
                    strPassword = ICPManager.ResetUserPassword(objICPUser.System_Code, "", objICPUser.User_ID, rObjMessage, False, objICPHistory.Created_By)
                    strEmailSubject = strEmailNewAccountSubjectApp
                    '--- Get the content of the Email template.

                    strEmailMessage = strEmailNewAccountMessageApp
                    'Replace the following with actual values
                    strEmailSubject = strEmailSubject.Replace("<App>", objSystemAccess.System_Description)
                    strEmailSubject = strEmailSubject.Replace("<UserID>", objICPUser.User_ID)
                    strEmailSubject = strEmailSubject.Replace("<UserName>", objICPUser.User_Name)
                    strEmailMessage = strEmailMessage.Replace("<App>", objSystemAccess.System_Description)
                    strEmailMessage = strEmailMessage.Replace("<UserName>", objICPUser.User_Name)
                    strEmailMessage = strEmailMessage.Replace("<UserID>", objICPUser.User_ID)
                    If objSystemAccess.Password_Generate = GeneralManager.GetYesCode Then
                      strEmailMessage = strEmailMessage.Replace("<Password>", strPassword)
                    Else
                      strEmailMessage = strEmailMessage.Replace("<Password>", objSystemAccess.Password_Type_Desc)
                    End If
                    If objICPUser.User_ID <> "" Then GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", "", strEmailSubject, strEmailMessage)

                  Else
                    strEmailSubject = strEmailUserUpdateSubjectApp
                    '--- Get the content of the Email template.
                    strEmailMessage = strEmailUserUpdateMessageApp
                    strEmailRecepient = objICPUser.Email
                    strPassword = ICPManager.ResetUserPassword(objICPUser.System_Code, "", objICPUser.User_ID, rObjMessage, True, objICPHistory.Created_By)

                  End If
                ElseIf objICPHistory.Request_Type = GeneralManager.GetRequestDisable Then
                  Dim objEmployee As Employee
                  objEmployee = EmployeeManager.GetEmployeeInformation(objICPUser.Employee_ID, rObjMessage)

                  If Not objEmployee Is Nothing Then
                    objEmployee.Action = "UPDATE"
                    objEmployee.Status = GeneralManager.GetStatusInactive
                    EmployeeManager.InsertUpdateEmployee(objEmployee)
                  End If
                End If
              End If
            Next
 
          ElseIf objSystemAccess.Navigate_Url.Contains("RMIUserBrowse.aspx") Then
            Dim lstRMIUser As List(Of RMI) = New List(Of RMI)
            lstRMIUser = RMIManager.GetUsers(objSystemAccess.System_Code, GeneralManager.GetTemporaryTable, "", "", "", "", "", rObjMessage, "")
            For j = 0 To lstRMIUser.Count - 1
              Dim objRMIUser As RMI = lstRMIUser(j)
              objRMIUser = RMIManager.GetUser(objSystemAccess.System_Code, GeneralManager.GetTemporaryTable, objRMIUser.User_ID, rObjMessage)
              Dim dteEffective As Date = Date.Now
              If objRMIUser.Effective_Date <> "" Then dteEffective = DateTime.Parse(objRMIUser.Effective_Date & " " & objRMIUser.Effective_Time)
              If DateDiff(DateInterval.Second, Date.Now, dteEffective) <= 0 And objRMIUser.Approval_Status = GeneralManager.GetApprovalStatusApprovedWithEffectiveDate Then

                Dim objRMIHistory As SystemAccess = SystemAccessManager.GetLastHistory(objRMIUser.User_ID, objSystemAccess.System_Code, rObjMessage)
                RMIManager.TransferUser(objRMIUser)
                If objRMIHistory.Request_Type <> GeneralManager.GetRequestDelete And objRMIHistory.Request_Type <> GeneralManager.GetRequestDisable And objRMIHistory.Request_Type <> GeneralManager.GetRequestMassDelete And rBlnSendEmail = True Then
                  If objRMIHistory.Request_Type = GeneralManager.GetRequestNew Then
                    strEmailRecepient = objRMIUser.Email
                    strPassword = RMIManager.ResetUserPassword(objRMIUser.System_Code, "", objRMIUser.User_ID, rObjMessage, False)
                    strEmailSubject = strEmailNewAccountSubjectApp
                    '--- Get the content of the Email template.
                    strEmailMessage = strEmailNewAccountMessageApp

                  Else
                    strEmailSubject = strEmailUserUpdateSubjectApp
                    '--- Get the content of the Email template.
                    strEmailMessage = strEmailUserUpdateMessageApp
                    strEmailRecepient = objRMIUser.Email
                  End If

                  'Replace the following with actual values
                  strEmailSubject = strEmailSubject.Replace("<App>", objSystemAccess.System_Description)
                  strEmailSubject = strEmailSubject.Replace("<UserID>", objRMIUser.User_ID)
                  strEmailSubject = strEmailSubject.Replace("<UserName>", objRMIUser.User_Name)
                  strEmailMessage = strEmailMessage.Replace("<App>", objSystemAccess.System_Description)
                  strEmailMessage = strEmailMessage.Replace("<UserID>", objRMIUser.User_ID)
                  strEmailMessage = strEmailMessage.Replace("<UserName>", objRMIUser.User_Name)
                  If objSystemAccess.Password_Generate = GeneralManager.GetYesCode Then
                    strEmailMessage = strEmailMessage.Replace("<Password>", strPassword)
                  Else
                    strEmailMessage = strEmailMessage.Replace("<Password>", objSystemAccess.Password_Type_Desc)
                  End If
                  If objRMIUser.User_ID <> "" Then GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", "", strEmailSubject, strEmailMessage)
                ElseIf objRMIHistory.Request_Type = GeneralManager.GetRequestDisable Then
                  Dim objEmployee As Employee
                  objEmployee = EmployeeManager.GetEmployeeInformation(objRMIUser.Employee_ID, rObjMessage)

                  If Not objEmployee Is Nothing Then
                    objEmployee.Action = "UPDATE"
                    objEmployee.Status = GeneralManager.GetStatusInactive
                    EmployeeManager.InsertUpdateEmployee(objEmployee)
                  End If
                End If
              End If
            Next
 

          ElseIf objSystemAccess.Navigate_Url.Contains("RCSUserBrowse.aspx") Then
            Dim lstRCSUser As List(Of RCS) = New List(Of RCS)
            Dim strURLLink As String = ""
            Dim strUserIDType As String = ""
            If objSystemAccess.Remark.StartsWith("ADUser") Then
              strUserIDType = "AD"
            ElseIf objSystemAccess.Remark.StartsWith("EmployeeID") Then
              strUserIDType = "Employee"
            End If
            strURLLink = objSystemAccess.Remark.Replace("ADUser ", "").Replace("UserID ", "").Replace("EmployeeID ", "")
            lstRCSUser = RCSManager.GetUsers(objSystemAccess.System_Code, GeneralManager.GetTemporaryTable, "", "", "", "", "", "", "", "", "", rObjMessage, "")
            For j = 0 To lstRCSUser.Count - 1
              Dim objRCSUser As RCS = lstRCSUser(j)
              objRCSUser = RCSManager.GetUser(objSystemAccess.System_Code, GeneralManager.GetTemporaryTable, objRCSUser.User_ID, rObjMessage)
              Dim dteEffective As Date = Date.Now
              If objRCSUser.Effective_Date <> "" Then dteEffective = DateTime.Parse(objRCSUser.Effective_Date & " " & objRCSUser.Effective_Time)
              If DateDiff(DateInterval.Second, Date.Now, dteEffective) <= 0 And objRCSUser.Approval_Status = GeneralManager.GetApprovalStatusApprovedWithEffectiveDate Then
                Dim strAccountID As String = objRCSUser.Account_Name
                If objSystemAccess.Remark.StartsWith("ADUser") Then
                  strAccountID = objRCSUser.Account_Name
                ElseIf objSystemAccess.Remark.StartsWith("EmployeeID") Then
                  strAccountID = objRCSUser.Employee_ID
                Else
                  strAccountID = IIf(objRCSUser.User_Login_ID <> "", objRCSUser.User_Login_ID, objRCSUser.Employee_ID)
                End If
                Dim objRCSHistory As SystemAccess = SystemAccessManager.GetLastHistory(strAccountID, objSystemAccess.System_Code, rObjMessage)
                RCSManager.TransferUser(objRCSUser)
                If objRCSHistory.Request_Type <> GeneralManager.GetRequestDelete And objRCSHistory.Request_Type <> GeneralManager.GetRequestDisable And objRCSHistory.Request_Type <> GeneralManager.GetRequestMassDelete And rBlnSendEmail = True Then
                  If objRCSHistory.Request_Type = GeneralManager.GetRequestNew Then
                    strEmailRecepient = objRCSUser.Email
                    strEmailSubject = strEmailNewAccountSubjectApp
                    '--- Get the content of the Email template.
                    strEmailMessage = My.Resources.RCSMessage_EmailNewAccountMessageRCS

                  Else
                    strEmailSubject = strEmailUserUpdateSubjectApp
                    '--- Get the content of the Email template.
                    strEmailMessage = My.Resources.RCSMessage_EmailUserUpdateMessageRCS
                    strEmailRecepient = objRCSUser.Email
                  End If

                  'Replace the following with actual values
                  strEmailSubject = strEmailSubject.Replace("<App>", objSystemAccess.System_Description)
                  If strUserIDType = "AD" Then
                    strEmailSubject = strEmailSubject.Replace("<UserID>", objRCSUser.Account_Name)
                    strEmailMessage = strEmailMessage.Replace("<UserID>", objRCSUser.Account_Name)
                  ElseIf strUserIDType = "Employee" Then
                    strEmailSubject = strEmailSubject.Replace("<UserID>", objRCSUser.Employee_ID)
                    strEmailMessage = strEmailMessage.Replace("<UserID>", objRCSUser.Employee_ID)
                  Else
                    strEmailSubject = strEmailSubject.Replace("<UserID>", objRCSUser.User_Login_ID)
                    strEmailMessage = strEmailMessage.Replace("<UserID>", objRCSUser.User_Login_ID)
                  End If

                  strEmailSubject = strEmailSubject.Replace("<UserName>", objRCSUser.User_Name)
                  strEmailMessage = strEmailMessage.Replace("<App>", objSystemAccess.System_Description)

                  strEmailMessage = strEmailMessage.Replace("<UserName>", objRCSUser.User_Name)
                  strEmailMessage = strEmailMessage.Replace("<URLLink>", strURLLink)
                  If objRCSUser.User_ID <> 0 Then GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", "", strEmailSubject, strEmailMessage)
                ElseIf objRCSHistory.Request_Type = GeneralManager.GetRequestDisable Then
                  Dim objEmployee As Employee
                  objEmployee = EmployeeManager.GetEmployeeInformation(objRCSUser.Employee_ID, rObjMessage)

                  If Not objEmployee Is Nothing Then
                    objEmployee.Action = "UPDATE"
                    objEmployee.Status = GeneralManager.GetStatusInactive
                    EmployeeManager.InsertUpdateEmployee(objEmployee)
                  End If
                End If
              End If
            Next

 
          ElseIf objSystemAccess.Navigate_Url.Contains("HDPUserBrowse.aspx") Then
            Dim lstHDPUser As List(Of HDP) = New List(Of HDP)
            Dim strURLLink As String = ""
            Dim strUserIDType As String = ""
            Dim blnHDPUserFound As Boolean = False
            strURLLink = objSystemAccess.Remark
            lstHDPUser = HDPManager.GetUsers(objSystemAccess.System_Code, GeneralManager.GetTemporaryTable, "", "", "", "", "", "", "", rObjMessage, "")
            For j = 0 To lstHDPUser.Count - 1
              blnHDPUserFound = True
              Dim objHDPUser As HDP = lstHDPUser(j)
              objHDPUser = HDPManager.GetUser(objSystemAccess.System_Code, GeneralManager.GetTemporaryTable, objHDPUser.User_ID, rObjMessage)
              Dim dteEffective As Date = Date.Now
              If objHDPUser.Effective_Date <> "" Then dteEffective = DateTime.Parse(objHDPUser.Effective_Date & " " & objHDPUser.Effective_Time)
              If DateDiff(DateInterval.Second, Date.Now, dteEffective) <= 0 And objHDPUser.Approval_Status = GeneralManager.GetApprovalStatusApprovedWithEffectiveDate Then

                Dim objHDPHistory As SystemAccess = SystemAccessManager.GetLastHistory(objHDPUser.User_Login_ID, objSystemAccess.System_Code, rObjMessage)
                If objSystemAccess.UserID_Format = "2" Then
                  objHDPHistory = SystemAccessManager.GetLastHistory(objHDPUser.Employee_ID, objSystemAccess.System_Code, rObjMessage)
                End If
                HDPManager.TransferUser(objHDPUser)
                If objHDPHistory.Request_Type <> GeneralManager.GetRequestDelete And objHDPHistory.Request_Type <> GeneralManager.GetRequestDisable And objHDPHistory.Request_Type <> GeneralManager.GetRequestMassDelete And rBlnSendEmail = True Then
                  If objHDPHistory.Request_Type = GeneralManager.GetRequestNew Then
                    strEmailRecepient = objHDPUser.Email
                    strEmailSubject = strEmailNewAccountSubjectApp
                    '--- Get the content of the Email template.
                    strEmailMessage = My.Resources.HDPMessage_EmailNewAccountMessageHDP
                    If objSystemAccess.UserID_Format = "2" Then
                      strPassword = "login computer password"
                    Else
                      strPassword = HDPManager.DecryptPassword(objHDPUser.Password)
                    End If

                  Else
                    strEmailSubject = strEmailUserUpdateSubjectApp
                    '--- Get the content of the Email template.
                    strEmailMessage = My.Resources.HDPMessage_EmailUserUpdateMessageHDP
                    strEmailRecepient = objHDPUser.Email
                  End If

                  'Replace the following with actual values
                  strEmailSubject = strEmailSubject.Replace("<App>", objSystemAccess.System_Description)

                  If objSystemAccess.UserID_Format = "2" Then
                    strEmailMessage = strEmailMessage.Replace("<UserID>", objHDPUser.Employee_ID)
                    strEmailSubject = strEmailSubject.Replace("<UserID>", objHDPUser.Employee_ID)
                  Else
                    strEmailMessage = strEmailMessage.Replace("<UserID>", objHDPUser.User_Login_ID)
                    strEmailSubject = strEmailSubject.Replace("<UserID>", objHDPUser.User_Login_ID)
                  End If

                  strEmailSubject = strEmailSubject.Replace("<UserName>", objHDPUser.User_Name)
                  strEmailMessage = strEmailMessage.Replace("<App>", objSystemAccess.System_Description)

                  If objSystemAccess.Password_Generate = GeneralManager.GetYesCode Then
                    strEmailMessage = strEmailMessage.Replace("<Password>", strPassword)
                  Else
                    strEmailMessage = strEmailMessage.Replace("<Password>", objSystemAccess.Password_Type_Desc)
                  End If

                  strEmailMessage = strEmailMessage.Replace("<UserName>", objHDPUser.User_Name)
                  strEmailMessage = strEmailMessage.Replace("<URLLink>", strURLLink)
                  If objHDPUser.User_ID <> 0 Then GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", "", strEmailSubject, strEmailMessage)
                ElseIf objHDPHistory.Request_Type = GeneralManager.GetRequestDisable Then
                  Dim objEmployee As Employee
                  objEmployee = EmployeeManager.GetEmployeeInformation(objHDPUser.Employee_ID, rObjMessage)

                  If Not objEmployee Is Nothing Then
                    objEmployee.Action = "UPDATE"
                    objEmployee.Status = GeneralManager.GetStatusInactive
                    EmployeeManager.InsertUpdateEmployee(objEmployee)
                  End If
                End If
              End If
            Next
 
            'FOR TECHNICIAN
            lstHDPUser = HDPManager.GetTechnicians(objSystemAccess.System_Code, GeneralManager.GetTemporaryTable, "", "", "", "", "", "", "", "", rObjMessage, "")
            For j = 0 To lstHDPUser.Count - 1
              blnHDPUserFound = True
              Dim objHDPUser As HDP = lstHDPUser(j)
              objHDPUser = HDPManager.GetTechnician(objSystemAccess.System_Code, GeneralManager.GetTemporaryTable, objHDPUser.User_ID, rObjMessage)
              Dim dteEffective As Date = Date.Now
              If objHDPUser.Effective_Date <> "" Then dteEffective = DateTime.Parse(objHDPUser.Effective_Date & " " & objHDPUser.Effective_Time)
              If DateDiff(DateInterval.Second, Date.Now, dteEffective) <= 0 And objHDPUser.Approval_Status = GeneralManager.GetApprovalStatusApprovedWithEffectiveDate Then

                Dim objHDPHistory As SystemAccess = SystemAccessManager.GetLastHistory(objHDPUser.Employee_ID, objSystemAccess.System_Code, rObjMessage)
                HDPManager.TransferTechnician(objHDPUser)
                If objHDPHistory.Request_Type <> GeneralManager.GetRequestDelete And objHDPHistory.Request_Type <> GeneralManager.GetRequestDisable And objHDPHistory.Request_Type <> GeneralManager.GetRequestMassDelete And rBlnSendEmail = True Then
                  If objHDPHistory.Request_Type = GeneralManager.GetRequestNew Then
                    strEmailRecepient = objHDPUser.Email
                    strEmailSubject = strEmailNewAccountSubjectApp
                    '--- Get the content of the Email template.
                    strEmailMessage = My.Resources.HDPMessage_EmailNewTechnicianAccountMessageHDP
                    strPassword = HDPManager.DecryptPassword(objHDPUser.Password)
                  Else
                    strEmailSubject = strEmailUserUpdateSubjectApp
                    '--- Get the content of the Email template.
                    strEmailMessage = My.Resources.HDPMessage_EmailTechnicianUpdateMessageHDP
                    strEmailRecepient = objHDPUser.Email
                  End If

                  'Replace the following with actual values
                  strEmailSubject = strEmailSubject.Replace("<App>", objSystemAccess.System_Description)

                  strEmailSubject = strEmailSubject.Replace("<UserID>", objHDPUser.User_Login_ID)
                  strEmailMessage = strEmailMessage.Replace("<UserID>", objHDPUser.User_Login_ID)
                  strEmailMessage = strEmailMessage.Replace("<Technician>", My.Resources.HDPCaption_Technician)

                  strEmailSubject = strEmailSubject.Replace("<UserName>", objHDPUser.User_Name)
                  strEmailMessage = strEmailMessage.Replace("<App>", objSystemAccess.System_Description)
                  strEmailMessage = strEmailMessage.Replace("<Password>", strPassword)
                  strEmailMessage = strEmailMessage.Replace("<UserName>", objHDPUser.User_Name)
                  strEmailMessage = strEmailMessage.Replace("<URLLink>", strURLLink)
                  If objHDPUser.User_ID <> 0 Then GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", "", strEmailSubject, strEmailMessage)

                ElseIf objHDPHistory.Request_Type = GeneralManager.GetRequestDisable Then
                  Dim objEmployee As Employee
                  objEmployee = EmployeeManager.GetEmployeeInformation(objHDPUser.Employee_ID, rObjMessage)

                  If Not objEmployee Is Nothing Then
                    objEmployee.Action = "UPDATE"
                    objEmployee.Status = GeneralManager.GetStatusInactive
                    EmployeeManager.InsertUpdateEmployee(objEmployee)
                  End If
                End If
              End If
            Next

            If blnHDPUserFound = True Then
              Dim objWebRequest As HttpWebRequest = WebRequest.Create("http://gww-sg-aps-02:6420/Admin/RefreshStaticData.aspx")
              'Dim objWebRequest As HttpWebRequest = WebRequest.Create(objSystemAccess.Remark & "Admin/RefreshStaticData.aspx")
              objWebRequest.GetResponse()
            End If
          ElseIf objSystemAccess.Navigate_Url.Contains("ICTSUserBrowse.aspx") Then
            Dim lstUser As List(Of ICTS) = New List(Of ICTS)
            lstUser = ICTSManager.GetUserList(objSystemAccess.System_Code, GeneralManager.GetTemporaryTable, "", "", "", rObjMessage, "")
            For j = 0 To lstUser.Count - 1
              Dim objUser As ICTS = lstUser(j)
              objUser = ICTSManager.GetUser(objSystemAccess.System_Code, GeneralManager.GetTemporaryTable, objUser.User_ID, rObjMessage)

              Dim dteEffective As Date = Date.Now
              If objUser.Effective_Date <> "" Then dteEffective = DateTime.Parse(objUser.Effective_Date & " " & objUser.Effective_Time)
              If DateDiff(DateInterval.Second, Date.Now, dteEffective) <= 0 And objUser.Approval_Status = GeneralManager.GetApprovalStatusApprovedWithEffectiveDate Then

                Dim objUserHistory As SystemAccess = SystemAccessManager.GetLastHistory(objUser.User_ID, objSystemAccess.System_Code, rObjMessage)
                ICTSManager.TransferUser(objUser)
                If objUserHistory.Request_Type <> GeneralManager.GetRequestDelete And objUserHistory.Request_Type <> GeneralManager.GetRequestDisable And objUserHistory.Request_Type <> GeneralManager.GetRequestMassDelete And rBlnSendEmail = True Then
                  If objUserHistory.Request_Type = GeneralManager.GetRequestNew Then
                    strEmailRecepient = objUser.Email
                    strPassword = "[email password]"
                    strEmailSubject = strEmailNewAccountSubjectApp
                    '--- Get the content of the Email template.
                    strEmailMessage = strEmailNewAccountMessage
                    strDomainURL = objSystemAccess.Remark
                    strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)
                  Else
                    strEmailSubject = strEmailUserUpdateSubjectApp
                    '--- Get the content of the Email template.
                    strEmailMessage = strEmailUserUpdateMessageApp
                    strEmailRecepient = objUser.Email
                  End If

                  'Replace the following with actual values
                  strEmailSubject = strEmailSubject.Replace("<App>", objSystemAccess.System_Description)
                  strEmailSubject = strEmailSubject.Replace("<UserID>", objUser.User_ID)
                  strEmailSubject = strEmailSubject.Replace("<UserName>", objUser.User_Name)
                  strEmailMessage = strEmailMessage.Replace("<App>", objSystemAccess.System_Description)
                  strEmailMessage = strEmailMessage.Replace("<UserID>", objUser.User_ID)
                  strEmailMessage = strEmailMessage.Replace("<UserName>", objUser.User_Name)
                  strEmailMessage = strEmailMessage.Replace("<Password>", strPassword)
                  If objUser.User_ID <> "" Then GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", "", strEmailSubject, strEmailMessage)

                ElseIf objUserHistory.Request_Type = GeneralManager.GetRequestDisable Then
                  Dim objEmployee As Employee
                  objEmployee = EmployeeManager.GetEmployeeInformation(objUser.Employee_ID, rObjMessage)

                  If Not objEmployee Is Nothing Then
                    objEmployee.Action = "UPDATE"
                    objEmployee.Status = GeneralManager.GetStatusInactive
                    EmployeeManager.InsertUpdateEmployee(objEmployee)
                  End If
                End If
              End If
            Next
          ElseIf objSystemAccess.Navigate_Url.Contains("StandardUserBrowse.aspx") Or objSystemAccess.Navigate_Url.Contains("ICTSUserBrowse.aspx") Then
            Dim lstStandardUser As List(Of StandardUser) = New List(Of StandardUser)
            lstStandardUser = StandardUserManager.GetUsers(objSystemAccess.System_Code, GeneralManager.GetTemporaryTable, "", "", "", rObjMessage, "")
            For j = 0 To lstStandardUser.Count - 1
              Dim objStandardUser As StandardUser = lstStandardUser(j)
              objStandardUser = StandardUserManager.GetUser(objSystemAccess.System_Code, GeneralManager.GetTemporaryTable, objStandardUser.User_ID, rObjMessage)

              Dim dteEffective As Date = Date.Now
              If objStandardUser.Effective_Date <> "" Then dteEffective = DateTime.Parse(objStandardUser.Effective_Date & " " & objStandardUser.Effective_Time)
              If DateDiff(DateInterval.Second, Date.Now, dteEffective) <= 0 And objStandardUser.Approval_Status = GeneralManager.GetApprovalStatusApprovedWithEffectiveDate Then

                Dim objStandardUserHistory As SystemAccess = SystemAccessManager.GetLastHistory(objStandardUser.User_ID, objSystemAccess.System_Code, rObjMessage)
                StandardUserManager.TransferUser(objStandardUser)
                If objStandardUserHistory.Request_Type <> GeneralManager.GetRequestDelete And objStandardUserHistory.Request_Type <> GeneralManager.GetRequestDisable And objStandardUserHistory.Request_Type <> GeneralManager.GetRequestMassDelete And rBlnSendEmail = True Then
                  If objStandardUserHistory.Request_Type = GeneralManager.GetRequestNew Then
                    strEmailRecepient = objStandardUser.Email
                    strPassword = StandardUserManager.ResetUserPassword(objStandardUser.System_Code, "", objStandardUser.User_ID, rObjMessage, False)
                    strEmailSubject = strEmailNewAccountSubjectApp
                    '--- Get the content of the Email template.
                    strEmailMessage = strEmailNewAccountMessage
                    If objSystemAccess.Conn_DatabaseName.Contains("UserAccessManagement") Then
                      strDomainURL = GeneralManager.GetSystemPath() & "login.aspx"
                    Else
                      strDomainURL = objSystemAccess.Remark
                    End If
                    strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)
                  Else
                    strEmailSubject = strEmailUserUpdateSubjectApp
                    '--- Get the content of the Email template.
                    strEmailMessage = strEmailUserUpdateMessageApp
                    strEmailRecepient = objStandardUser.Email
                    If objSystemAccess.Conn_DatabaseName.Contains("UserAccessManagement") Then
                      strEmailMessage = strEmailUserUpdateMessageApp
                    End If
                  End If

                  'Replace the following with actual values
                  strEmailSubject = strEmailSubject.Replace("<App>", objSystemAccess.System_Description)
                  strEmailSubject = strEmailSubject.Replace("<UserID>", objStandardUser.User_ID)
                  strEmailSubject = strEmailSubject.Replace("<UserName>", objStandardUser.User_Name)
                  strEmailMessage = strEmailMessage.Replace("<App>", objSystemAccess.System_Description)
                  strEmailMessage = strEmailMessage.Replace("<UserID>", objStandardUser.User_ID)
                  strEmailMessage = strEmailMessage.Replace("<UserName>", objStandardUser.User_Name)
                  If objSystemAccess.Password_Generate = GeneralManager.GetYesCode Then
                    strEmailMessage = strEmailMessage.Replace("<Password>", strPassword)
                  Else
                    strEmailMessage = strEmailMessage.Replace("<Password>", objSystemAccess.Password_Type_Desc)
                  End If
                  If objStandardUser.User_ID <> "" Then GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", "", strEmailSubject, strEmailMessage)
                ElseIf objStandardUserHistory.Request_Type = GeneralManager.GetRequestDisable Then
                  Dim objEmployee As Employee
                  objEmployee = EmployeeManager.GetEmployeeInformation(objStandardUser.Employee_ID, rObjMessage)

                  If Not objEmployee Is Nothing Then
                    objEmployee.Action = "UPDATE"
                    objEmployee.Status = GeneralManager.GetStatusInactive
                    EmployeeManager.InsertUpdateEmployee(objEmployee)
                  End If
                End If
              End If
            Next
          End If

           

        End If
      Next

    Catch ex As Exception
      rObjMessage.MsgType = "E"
      rObjMessage.MsgCode = "UpdatingApproval"
    End Try
  End Sub
#End Region
End Class
