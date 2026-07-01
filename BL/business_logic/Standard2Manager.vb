Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Data.SqlClient.SqlTransaction
Imports System.Security.Cryptography

Public Class Standard2Manager
  Inherits BaseUserManager

#Region "Constructors"

  Public Sub New()
  End Sub

#End Region

#Region "Private Methods"

#End Region

#Region "User Public Methods"

  Public Shared Function GetUsers(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrLoginUserID As String, ByVal rStrUserName As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of Standard2)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds user browse.                                               ---
    '-----------------------------------------------------------------------------------------

    Dim lstUser As List(Of Standard2) = New List(Of Standard2)

    Try

      rObjMessage = New MessageObject()
      lstUser = Standard2DB.GetUsers(rStrSystemCode, rStrSourceTableType, Standard2DB.GetCurrentCompanyCode(rStrSystemCode, rObjMessage), rStrLoginUserID, rStrUserName, rStrStatus, rObjMessage, rStrSort)
      Return lstUser

    Catch ex As Exception
      Return lstUser
    End Try

  End Function

  Public Shared Function GetUser(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject) As Standard2

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a user record.                                             ---
    '-----------------------------------------------------------------------------------------

    Dim objUser As Standard2 = Nothing

    Try
      rObjMessage = New MessageObject()
      objUser = Standard2DB.GetUser(rStrSystemCode, rStrSourceTableType, Standard2DB.GetCurrentCompanyCode(rStrSystemCode, rObjMessage), rStrUserID, rObjMessage)
      Return objUser

    Catch ex As Exception
      Return objUser
      Throw
    End Try

  End Function


  Public Shared Function UpdateEffectiveDate(ByVal rObjUser As BaseUser, ByVal rStrConnString As String) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs user deletion.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      Standard2DB.UpdateEffectiveDate(rObjUser, rStrConnString, objMessage)

      Return objMessage
    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function


  Public Shared Function GetMasterList(ByVal rStrSystemCode As String, ByVal rStrSourceTable As String, ByVal rStrSectionCode As String) As DataSet
    Dim objMessage As MessageObject = New MessageObject()
    Try
      Return Standard2DB.GetMasterList(rStrSystemCode, Standard2DB.GetCurrentCompanyCode(rStrSystemCode, objMessage), rStrSourceTable, rStrSectionCode, objMessage)
    Catch ex As Exception
      Return New DataSet()
    End Try
  End Function

  Public Shared Function GetDefaultCultureCode(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a user record.                                             ---
    '-----------------------------------------------------------------------------------------

    Dim strDefaultCultureCode As String = ""

    Try
      rObjMessage = New MessageObject()
      strDefaultCultureCode = Standard2DB.GetDefaultCultureCode(rStrSystemCode, Standard2DB.GetCurrentCompanyCode(rStrSystemCode, rObjMessage), rObjMessage)
      Return strDefaultCultureCode

    Catch ex As Exception
      Return strDefaultCultureCode
      Throw
    End Try

  End Function


  Public Shared Function GetMasterSeller(ByVal rStrSystemCode As String, ByVal rStrDescription As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of Standard2.AccessSeller)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds user browse.                                               ---
    '-----------------------------------------------------------------------------------------

    Dim lstUser As List(Of Standard2.AccessSeller) = New List(Of Standard2.AccessSeller)

    Try

      rObjMessage = New MessageObject()
      lstUser = Standard2DB.GetMasterSeller(rStrSystemCode, rStrStatus, rObjMessage, rStrSort)
      Return lstUser

    Catch ex As Exception
      Return lstUser
    End Try

  End Function


  Public Shared Function InsertUpdateUser(ByVal rObjUser As Standard2) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs user insertion/updating.                                ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim strPassword As String = ""
    Dim strDomainURL As String = ""
    Dim strEmailFrom As String = ""
    Dim strEmailRecepient As String = ""
    Dim strEmailSubject As String = ""
    Dim strEmailMessage As String = ""
    Dim objApproval As Approval = Nothing
    Dim objUserLive As Standard2 = Nothing
    Dim objUserTemp As Standard2 = Nothing

    Dim objUser As User = Nothing
    Dim strApprovalRequest As String = ""
    Dim blnReactivateUser As Boolean = False
    Dim intPasswordLength As Integer = GeneralManager.GetPasswordLength
    Dim objMessage As MessageObject = Nothing
    Dim blnCopyGroup As Boolean = False
    Try

      objMessage = New MessageObject()
      rObjUser.User_ID = If(GeneralManager.GetIsUpperCaseCodeConfig, UCase(rObjUser.User_ID), rObjUser.User_ID)
      rObjUser.Created_By = GeneralManager.GetCurrentUserID
      rObjUser.Creation_Date = Format(Date.Now, GeneralManager.GetDateTimeFullFormatConfig)
      rObjUser.LastUpdated_By = GeneralManager.GetCurrentUserID
      Dim objSystemAccess As SystemAccess
      objSystemAccess = SystemAccessManager.GetServer(rObjUser.System_Code, objMessage)

      If rObjUser.Action = "INSERT" Then
        '--- Hash generated random password
        rObjUser.Password = "e10adc3949ba59abbe56e057f20f883e" '123456
      ElseIf rObjUser.Action = GeneralManager.GetRequestReactivate Then
        blnReactivateUser = True
        rObjUser.Action = "UPDATE"
      End If
      'Insert/Update to Temp Table
      If rObjUser.Action = "INSERT" Then
        'INSERT
        strApprovalRequest = GeneralManager.GetRequestNew
        rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable
        objUserTemp = GetUser(rObjUser.System_Code, GeneralManager.GetTemporaryTable, rObjUser.User_ID, objMessage)
        objUserLive = GetUser(rObjUser.System_Code, "", rObjUser.User_ID, objMessage)
        If objUserLive IsNot Nothing Then
          If objUserLive.User_ID <> "" Then
            objMessage.MsgCode = "DuplicationRecordUser"
            objMessage.MsgType = "W"
            Return objMessage
          End If
        End If
        If objUserTemp IsNot Nothing Then
          If objUserTemp.User_ID <> "" Then
            objMessage.MsgCode = "DuplicationRecordUser"
            objMessage.MsgType = "W"
            Return objMessage
          End If
        End If
      Else
        strApprovalRequest = GeneralManager.GetRequestModify
        'UPDATE 
        If rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          'UPDATE, from TEMP screen
          rObjUser.Action = "UPDATE"
          rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable
        Else
          'UPDATE, from Actual screen
          objUserTemp = GetUser(rObjUser.System_Code, GeneralManager.GetTemporaryTable, rObjUser.User_ID, objMessage)
          If objUserTemp IsNot Nothing Then
            'User is already on TEMP TABLE
            rObjUser.Action = "UPDATE"
            rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable
            blnCopyGroup = True
          Else
            rObjUser.Action = "INSERT"
            objUserLive = GetUser(rObjUser.System_Code, "", rObjUser.User_ID, objMessage)
            If objUserLive IsNot Nothing Then
              rObjUser.Password = objUserLive.Password
              rObjUser.Created_By = objUserLive.Created_By
              rObjUser.Creation_Date = objUserLive.Creation_Date
            End If

            rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable
            blnCopyGroup = True
          End If
        End If
      End If

      Call Standard2DB.InsertUpdateUser(rObjUser, objMessage)
      If objMessage.MsgCode <> "" Then Return objMessage
      If blnCopyGroup = True Then
        Dim lstGroup As List(Of Standard2) = New List(Of Standard2)
        Dim objGroup As Standard2 = Nothing
        Dim objGroupInsert As Standard2 = Nothing
      End If

      If objMessage.MsgCode <> "" Then Return objMessage

      Dim strEmpID As String
      Dim strUserID As String
      Dim strApprovalForm As String

      Dim objSystemUserManager As BaseUserManager = BaseUserManager.GetInstance(objSystemAccess)
      Dim objSystemUser As BaseUser = objSystemUserManager.GetSystemUser(GeneralManager.GetTemporaryTable, rObjUser.User_ID, objMessage)

      strEmpID = objSystemUser.Employee_ID
      strUserID = objSystemUser.User_ID
      strApprovalForm = objSystemUser.Approval_Form

      Dim objRequest As SystemAccess = Nothing
      'save approval form
      If strApprovalForm <> "" And rObjUser.Action <> "INSERT" Then
        objRequest = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, strEmpID, "", "", objMessage)
        If objRequest IsNot Nothing Then ReportManager.SaveSystemApprovalForm(objSystemAccess, strApprovalForm, objRequest.Request_ID, strEmpID, strUserID)
      End If


      Dim strRequestID As String = ""
      objSystemAccess.User_ID = rObjUser.User_ID
      If rObjUser.Action = "INSERT" And rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        objSystemAccess.Employee_ID = rObjUser.Employee_ID
        objSystemAccess.Request_Type = strApprovalRequest
        If blnReactivateUser = True Then
          objSystemAccess.Request_Type = GeneralManager.GetRequestReactivate
        End If
        objSystemAccess.Requested_Effective_Date = IIf(rObjUser.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjUser.Effective_Date & " " & rObjUser.Effective_Time)
        objSystemAccess.Request_Status = GeneralManager.GetRequestStatusNew
        objSystemAccess.Request_Remarks = rObjUser.Request_Remarks
        objMessage = SystemAccessManager.InsertRequest(objSystemAccess)
        strRequestID = objMessage.ReturnKey
      ElseIf rObjUser.Action = "UPDATE" And rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        If rObjUser.Request_ID = "" Then
          Dim objLastRequest As SystemAccess = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, rObjUser.Employee_ID, objSystemAccess.Request_Type, "", objMessage)
          If objLastRequest IsNot Nothing Then rObjUser.Request_ID = objLastRequest.Request_ID
        End If
        objSystemAccess.Request_ID = rObjUser.Request_ID
        objSystemAccess.Requested_Effective_Date = rObjUser.Effective_Date & " " & rObjUser.Effective_Time
        objSystemAccess.Request_Remarks = rObjUser.Request_Remarks
        SystemAccessManager.UpdateRequestEffectiveDate(objSystemAccess)
        objSystemAccess.Status = GeneralManager.GetStatusActive
        objSystemAccess.Request_Status = GeneralManager.GetRequestStatusNew
        objSystemAccess.Employee_ID = rObjUser.Employee_ID
        SystemAccessManager.UpdateRequestStatus(objSystemAccess, "")
      End If

      If objMessage.MsgCode <> "" Then Return objMessage
      If objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval And rObjUser.Action = "INSERT" Then
        Dim objHistory As SystemAccess = New SystemAccess
        objHistory.Company_Code = rObjUser.Company_Code
        objHistory.System_Code = rObjUser.System_Code
        objHistory.User_ID_Value = rObjUser.User_ID
        If strApprovalRequest = GeneralManager.GetRequestNew Then
          objHistory.Request_Type = GeneralManager.GetRequestNew
        ElseIf blnReactivateUser = True Then
          objHistory.Request_Type = GeneralManager.GetRequestReactivate
        Else
          objHistory.Request_Type = GeneralManager.GetRequestModify
        End If
        objHistory.Request_ID = strRequestID
        objHistory.Status_Value = rObjUser.Status

        objMessage = SystemAccessManager.InsertHistory(objHistory, rObjUser.Effective_Date, rObjUser.Effective_Time)

      End If


      '--- release lock
      If (rObjUser.Action = "UPDATE") Then
        objLocking = New Locking()
        objLocking.Company_Code = rObjUser.Company_Code
        objLocking.Section_ID = UserManager.GetUserObjectProperty().Section_ID
        objLocking.Record_ID = rObjUser.User_ID
        Call StandardLockingManager.DeleteLockingRegardlessUser(objSystemAccess.System_Code, objLocking, objMessage)
      End If
      '--- end of releasing lock

      objMessage.ReturnKey = rObjUser.User_ID
      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function SubmitUser(ByVal rObjUser As Standard2) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Server insertion/updating.                             ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing
    Dim objApproval As Approval = Nothing
    Dim objUserTemp As Standard2 = Nothing
    Dim objUserLive As Standard2 = Nothing
    Dim objUser As User = Nothing
    Dim strApprovalRequest As String = ""
    Dim strEmailFrom As String = ""
    Dim strEmailRecepient As String = ""
    Dim strEmailSubject As String = ""
    Dim strEmailMessage As String = ""
    Dim strEmailCC As String = ""

    Dim blnCopyGroup As Boolean = False
    Try

      objMessage = New MessageObject()

      rObjUser.Created_By = GeneralManager.GetCurrentUserID
      rObjUser.LastUpdated_By = GeneralManager.GetCurrentUserID
      Dim objSystemAccess As SystemAccess
      objSystemAccess = SystemAccessManager.GetServer(rObjUser.System_Code, objMessage)
      If rObjUser.Action = "INSERT" Then
        '--- Hash generated random password
        rObjUser.Password = "e10adc3949ba59abbe56e057f20f883e" '123456
      End If
      If rObjUser.Action = "UPDATE" Then
        strApprovalRequest = GeneralManager.GetRequestModify
      Else
        strApprovalRequest = GeneralManager.GetRequestNew
      End If

      'UPDATE
      If rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        'UPDATE, from TEMP screen
        rObjUser.Action = "UPDATE"
        rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable
      Else
        'UPDATE, from Actual screen
        objUserTemp = GetUser(rObjUser.System_Code, GeneralManager.GetTemporaryTable, rObjUser.User_ID, objMessage)
        If objUserTemp IsNot Nothing Then
          'User is already on TEMP TABLE
          rObjUser.Action = "UPDATE"
          rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable
        Else
          rObjUser.Action = "INSERT"
          objUserLive = GetUser(rObjUser.System_Code, "", rObjUser.User_ID, objMessage)
          If objUserLive IsNot Nothing Then
            rObjUser.Password = objUserLive.Password
            rObjUser.Created_By = objUserLive.Created_By
            rObjUser.Creation_Date = objUserLive.Creation_Date
          End If
          rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable
          blnCopyGroup = True
        End If
      End If

      Call Standard2DB.InsertUpdateUser(rObjUser, objMessage)

      Dim strEmpID As String
      Dim strUserID As String
      Dim strApprovalForm As String

      Dim objSystemUserManager As BaseUserManager = BaseUserManager.GetInstance(objSystemAccess)
      Dim objSystemUser As BaseUser = objSystemUserManager.GetSystemUser(GeneralManager.GetTemporaryTable, rObjUser.User_ID, objMessage)

      strEmpID = objSystemUser.Employee_ID
      strUserID = objSystemUser.User_ID
      strApprovalForm = objSystemUser.Approval_Form

      Dim objRequest As SystemAccess = Nothing
      'save approval form
      If strApprovalForm <> "" And rObjUser.Action <> "INSERT" Then
        objRequest = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, strEmpID, "", "", objMessage)
        If objRequest IsNot Nothing Then
          objSystemAccess.OnBehalf_By = objRequest.OnBehalf_By
          ReportManager.SaveSystemApprovalForm(objSystemAccess, strApprovalForm, objRequest.Request_ID, strEmpID, strUserID)
        End If
      End If


      Dim strRequestID As String = ""
      objSystemAccess.User_ID = rObjUser.User_ID
      objSystemAccess.Employee_ID = rObjUser.Employee_ID

      If objMessage.MsgCode = "" Then
        If objUserTemp IsNot Nothing Then
          objSystemAccess.Previous_Status = objUserTemp.Approval_Status
        End If
        If rObjUser.Action = "INSERT" And rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          objSystemAccess.Employee_ID = rObjUser.Employee_ID
          objSystemAccess.Request_Type = strApprovalRequest
          objSystemAccess.Requested_Effective_Date = IIf(rObjUser.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjUser.Effective_Date & " " & rObjUser.Effective_Time)
          objSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval
          objSystemAccess.Request_Remarks = rObjUser.Request_Remarks
          SystemAccessManager.InsertRequest(objSystemAccess)
          rObjUser.Request_ID = objSystemAccess.Request_ID
        ElseIf rObjUser.Action = "UPDATE" And rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          If rObjUser.Request_ID = "" Then
            Dim objLastRequest As SystemAccess = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, rObjUser.Employee_ID, objSystemAccess.Request_Type, "", objMessage)
            If objLastRequest IsNot Nothing Then
              objSystemAccess.OnBehalf_By = objLastRequest.OnBehalf_By
              rObjUser.Request_ID = objLastRequest.Request_ID
            End If
          End If
          objSystemAccess.Request_ID = rObjUser.Request_ID
          objSystemAccess.Request_By = objRequest.Request_By
          objSystemAccess.OnBehalf_By = objRequest.OnBehalf_By
          SystemAccessManager.VerifyUpdateRequester(objSystemAccess)

          objSystemAccess.Requested_Effective_Date = rObjUser.Effective_Date & " " & rObjUser.Effective_Time
          objSystemAccess.Request_Remarks = rObjUser.Request_Remarks
          SystemAccessManager.UpdateRequestEffectiveDate(objSystemAccess)

          objSystemAccess.Status = GeneralManager.GetStatusActive
          objSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval
          SystemAccessManager.UpdateRequestStatus(objSystemAccess, "")

        End If

        '--- Requester is both TopMgmt & AppOwner
        If objSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingEffectiveDate Then
          ApprovalManager.TransferStandard2Users(objSystemAccess, "", objMessage)
        End If

        BaseUserManager.InsertUpdateRequestUser(rObjUser)
      End If

      '--- release lock
      'If (rObjUser.Action = "UPDATE") Then
      objLocking = New Locking()
      objLocking.Company_Code = GeneralManager.GetCurrentCompanyCode
      objLocking.Section_ID = UserManager.GetUserObjectProperty().Section_ID
      objLocking.Record_ID = rObjUser.User_ID
      Call StandardLockingManager.DeleteLockingRegardlessUser(objSystemAccess.System_Code, objLocking, objMessage)
      ' End If

      Return objMessage

    Catch ex As SqlException
      'Return objMessage
      Throw
    Catch exMsg As Exception
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function DeleteUser(ByVal rObjUser As Standard2, ByVal rMassDisabled As Boolean) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs user deletion.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing
    Dim objUserTemp As Standard2 = Nothing
    Dim objApproval As Approval = Nothing
    Dim objUser As User = Nothing

    Dim objSystemAccess As SystemAccess
    Dim strEmailFrom As String = ""
    Dim strEmailRecepient As String = ""
    Dim strEmailSubject As String = ""
    Dim strEmailMessage As String = ""
    Dim strEmailCC As String = ""
    Dim strDomainURL As String = ""
    Dim strApproverName As String = ""
    Try
      objMessage = New MessageObject()
      objUserTemp = GetUser(rObjUser.System_Code, "", rObjUser.User_ID, objMessage)
      objSystemAccess = SystemAccessManager.GetServer(rObjUser.System_Code, objMessage)
      rObjUser.Created_By = GeneralManager.GetCurrentUserID
      rObjUser.Creation_Date = Format(Date.Now, GeneralManager.GetDateTimeFullFormatConfig)
      rObjUser.LastUpdated_By = GeneralManager.GetCurrentUserID
      If objUserTemp IsNot Nothing Then
        rObjUser.Password = objUserTemp.Password
        rObjUser.Created_By = objUserTemp.Created_By
        rObjUser.Creation_Date = objUserTemp.Creation_Date
      End If

      Call Standard2DB.DeleteUser(rObjUser, rMassDisabled, objMessage)

      If rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        'ApprovalManager.DeleteApproval(rObjUser.System_Code, rObjUser.User_ID)

        Dim objLastRequest As SystemAccess = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, rObjUser.Employee_ID, "", "", objMessage)
        objLastRequest.Previous_Status = objLastRequest.Request_Status
        objLastRequest.Request_Status = GeneralManager.GetRequestStatusCancelled
        SystemAccessManager.UpdateRequestStatus(objLastRequest, "", rMassDisabled)
      Else
        If objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval And rMassDisabled = False Then

          Dim objHistory As SystemAccess = New SystemAccess
          objHistory.Company_Code = rObjUser.Company_Code
          objHistory.System_Code = rObjUser.System_Code
          objHistory.User_ID_Value = rObjUser.User_ID
          objHistory.Request_Type = GeneralManager.GetRequestDelete
          objHistory.Status_Value = rObjUser.Status

          objMessage = SystemAccessManager.InsertHistory(objHistory, rObjUser.Effective_Date, rObjUser.Effective_Time)

        End If
        objSystemAccess.User_ID = rObjUser.User_ID
        objSystemAccess.Employee_ID = rObjUser.Employee_ID
        If rMassDisabled = True Then
          objSystemAccess.Request_Type = GeneralManager.GetRequestDisable
          objSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingEffectiveDate
        Else
          objSystemAccess.Request_Type = GeneralManager.GetRequestDelete
          objSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval
        End If
        objSystemAccess.Requested_Effective_Date = IIf(rObjUser.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjUser.Effective_Date & " " & rObjUser.Effective_Time)

        objSystemAccess.Request_Remarks = rObjUser.Request_Remarks
        SystemAccessManager.InsertRequest(objSystemAccess)
      End If

      '--- release lock
      objLocking = New Locking()
      objLocking.Company_Code = rObjUser.Company_Code
      objLocking.Section_ID = UserManager.GetUserObjectProperty().Section_ID
      objLocking.Record_ID = rObjUser.User_ID
      Call StandardLockingManager.DeleteLockingRegardlessUser(objSystemAccess.System_Code, objLocking, objMessage)
      '--- end of releasing lock

      Return objMessage

    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function ResetUserPassword(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject, ByVal rBlnSendEmail As Boolean) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section reset password.                                                  ---
    '-----------------------------------------------------------------------------------------

    Dim strPassword As String = ""
    Dim strDomainURL As String = ""
    Dim strEmailFrom As String = ""
    Dim strEmailRecepient As String = ""
    Dim strEmailSubject As String = ""
    Dim strEmailMessage As String = ""
    Dim intPasswordLength As Integer = GeneralManager.GetPasswordLength
    Dim objUser As Standard2 = Nothing
    Dim objSystemAccess As SystemAccess
    Try

      rObjMessage = New MessageObject()

      objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)
      objUser = Standard2DB.GetUser(rStrSystemCode, rStrSourceTableType, Standard2DB.GetCurrentCompanyCode(rStrSystemCode, rObjMessage), rStrUserID, rObjMessage)

      '--- Hash generated random password
      strPassword = StandardUserManager.GeneratePassword(intPasswordLength)

      '--- Update User password
      objUser.Password = StandardUserManager.GetMd5Hash(strPassword)
      objUser.LastUpdated_By = GeneralManager.GetCurrentUserID

      Call Standard2DB.UpdateUserPassword(objUser, rObjMessage, rBlnSendEmail)
      If rBlnSendEmail = True Then
        Dim objHistory As SystemAccess = New SystemAccess
        objHistory.Company_Code = GeneralManager.GetCurrentCompanyCode
        objHistory.System_Code = objUser.System_Code
        objHistory.User_ID_Value = objUser.User_ID
        objHistory.Request_Type = GeneralManager.GetRequestResetPassword
        objHistory.Status_Value = objUser.Status

        rObjMessage = SystemAccessManager.InsertHistory(objHistory, "", "")

        '--- Email password to user
        '--- Get the from
        strEmailFrom = GeneralManager.GetEmailAddress
        '--- Get the recepient
        strEmailRecepient = objUser.Email
        '--- Get the subject
        strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailResetPasswordSubjectApp")
        '--- Get the content of the Email template.
        strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailResetPasswordMessage")

        'Replace the following with actual values
        strEmailSubject = strEmailSubject.Replace("<App>", objUser.System_Description)
        strEmailMessage = strEmailMessage.Replace("<UserID>", objUser.User_Login_ID)
        strEmailMessage = strEmailMessage.Replace("<UserName>", objUser.User_Name)
        strEmailMessage = strEmailMessage.Replace("<Password>", strPassword)
        strEmailMessage = strEmailMessage.Replace("<domain>", objSystemAccess.Remark)

        GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", "", strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeResetUserPassword, objUser.System_Description & "(" & objUser.User_ID & ")")
        '--- end of Email password to user

      End If
      Return strPassword

    Catch ex As Exception
      Return strPassword
      Throw
    End Try

  End Function

  Public Shared Function UpdateUserStatus(ByVal rObjUser As Standard2) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section update user status.                                                  ---
    '-----------------------------------------------------------------------------------------

    Dim objMessage As MessageObject

    objMessage = New MessageObject()
    Try
      rObjUser.Company_Code = GeneralManager.GetCurrentCompanyCode
      rObjUser.LastUpdated_By = GeneralManager.GetCurrentUserID
      Call Standard2DB.UpdateUserStatus(rObjUser, objMessage)
      Dim objHistory As SystemAccess = New SystemAccess
      objHistory.Company_Code = rObjUser.Company_Code
      objHistory.System_Code = rObjUser.System_Code
      objHistory.User_ID_Value = rObjUser.User_ID
      objHistory.Request_Type = GeneralManager.GetRequestModify
      objHistory.Status_Value = rObjUser.Status

      objMessage = SystemAccessManager.InsertHistory(objHistory, rObjUser.Effective_Date, rObjUser.Effective_Time)

      Return objMessage
    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function GetCurrentCompanyCode(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds current user section.                                      ---
    '-----------------------------------------------------------------------------------------
    Dim strCurrentCompanyCode As String = ""
    Try

      rObjMessage = New MessageObject()
      strCurrentCompanyCode = Standard2DB.GetCurrentCompanyCode(rStrSystemCode, rObjMessage)
      Return strCurrentCompanyCode

    Catch ex As Exception
      Return strCurrentCompanyCode
      Throw
    End Try

  End Function

  Public Shared Function TransferUser(ByVal rObjUser As Standard2) As MessageObject
    Dim objMessage As MessageObject = Nothing
    Dim objUser As Standard2
    Try
      'Transfer Standard2User User
      rObjUser.Action = "UPDATE"
      objUser = Standard2Manager.GetUser(rObjUser.System_Code, "", rObjUser.User_ID, objMessage)
      If objUser Is Nothing Then
        rObjUser.Action = "INSERT"
      Else
        If objUser.User_ID = "" Then
          rObjUser.Action = "INSERT"
        End If
      End If
      rObjUser.Source_Table_Type = ""
      Standard2DB.InsertUpdateUser(rObjUser, objMessage)
      rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable
      Standard2DB.DeleteUser(rObjUser, False, objMessage)
      objMessage = ApprovalManager.DeleteApproval(rObjUser.System_Code, rObjUser.Employee_ID)
      Return objMessage
    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function GetOptionalFieldStatus(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject) As Standard2

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds user browse.                                               ---
    '-----------------------------------------------------------------------------------------

    Dim objResult As Standard2 = New Standard2

    Try

      rObjMessage = New MessageObject()
      objResult = Standard2DB.GetOptionalFieldStatus(rStrSystemCode, rObjMessage)

    Catch ex As Exception

    End Try

    Return objResult

  End Function


  Public Shared Function CheckLoginUserIDColumnExists(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject) As Boolean

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds user browse.                                               ---
    '-----------------------------------------------------------------------------------------

    CheckLoginUserIDColumnExists = False

    Try

      rObjMessage = New MessageObject()
      CheckLoginUserIDColumnExists = Standard2DB.CheckLoginUserIDColumnExists(rStrSystemCode, rObjMessage)

    Catch ex As Exception

    End Try

  End Function

  Public Shared Function GetUserObjectProperty() As User

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs configuration/setting of user property.                 ---
    '-----------------------------------------------------------------------------------------

    Dim objUser As User = Nothing

    objUser = New User
    objUser.Section_ID = "USERHEAD"

    Return objUser

  End Function

#End Region

End Class
