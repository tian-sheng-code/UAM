Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Data.SqlClient.SqlTransaction
Imports System.IO
Imports System.Text
Imports System.Security.Cryptography

Public Class IFUNDManager
  Inherits BaseUserManager

#Region "Constructors"

  Public Sub New()
  End Sub

#End Region

#Region "Public Methods"

  Public Shared Function GetUsers(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByVal rStrUserName As String, ByVal rStrEmail As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of IFUND)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Server browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim lstIFUND As List(Of IFUND) = New List(Of IFUND)

    Try

      rObjMessage = New MessageObject()
      lstIFUND = IFUNDDB.GetUsers(rStrSystemCode, rStrSourceTableType, rStrUserID, rStrUserName, rStrEmail, rStrStatus, rObjMessage, rStrSort)
      Return lstIFUND

    Catch ex As Exception
      Return lstIFUND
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
      IFUNDDB.UpdateEffectiveDate(rObjUser, rStrConnString, objMessage)

      Return objMessage
    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function



  Public Shared Function GetUser(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject) As IFUND

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a Server record.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objIFUND As IFUND = Nothing

    Try

      rObjMessage = New MessageObject()
      objIFUND = IFUNDDB.GetUser(rStrSystemCode, rStrSourceTableType, rStrUserID, rObjMessage)
      Return objIFUND

    Catch ex As Exception
      Return objIFUND
      Throw
    End Try

  End Function

  Public Shared Function GetNewPassword() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a Server record.                                          ---
    '-----------------------------------------------------------------------------------------


    Dim rdmClass As New Random()
    Dim intNumber As Integer
    Dim strValidatePass As String
    intNumber = rdmClass.Next(1000, 9999)
    strValidatePass = intNumber.ToString
    Return strValidatePass
  End Function

  Public Shared Function InsertUpdateUser(ByVal rObjIFUND As IFUND) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Server insertion/updating.                             ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing
    Dim objApproval As Approval = Nothing
    Dim objIFUNDLive As IFUND = Nothing
    Dim objIFUNDTemp As IFUND = Nothing

    Dim objUser As User = Nothing
    Dim strApprovalRequest As String = ""
    Dim blnReactivateUser As Boolean = False
    Dim strEmailFrom As String = ""
    Dim strEmailRecepient As String = ""
    Dim strEmailSubject As String = ""
    Dim strEmailMessage As String = ""
    Dim rdmClass As New Random()
    Dim intNumber As Integer
    Dim blnCopyCompany As Boolean = False
    Try

      objMessage = New MessageObject()
      rObjIFUND.Created_By = GeneralManager.GetCurrentUserID
      rObjIFUND.LastUpdated_By = GeneralManager.GetCurrentUserID
      Dim objSystemAccess As SystemAccess
      objSystemAccess = SystemAccessManager.GetServer(rObjIFUND.System_Code, objMessage)

      '--- create new password
      If rObjIFUND.Action = "INSERT" Then
        intNumber = rdmClass.Next(1000, 9999)
        rObjIFUND.Password = EncryptPassword(Trim(intNumber.ToString))
      ElseIf rObjIFUND.Action = GeneralManager.GetRequestReactivate Then
        blnReactivateUser = True
        rObjIFUND.Action = "UPDATE"
      End If
      'Insert/Update to Temp Table
      If rObjIFUND.Action = "INSERT" Then
        'INSERT 
        strApprovalRequest = GeneralManager.GetRequestNew
        rObjIFUND.Source_Table_Type = GeneralManager.GetTemporaryTable
        objIFUNDTemp = GetUser(rObjIFUND.System_Code, GeneralManager.GetTemporaryTable, rObjIFUND.User_ID, objMessage)
        objIFUNDLive = GetUser(rObjIFUND.System_Code, "", rObjIFUND.User_ID, objMessage)
        If objIFUNDLive IsNot Nothing Then
          If objIFUNDLive.User_ID <> "" Then
            objMessage.MsgCode = "DuplicationRecordUser"
            objMessage.MsgType = "W"
            Return objMessage
          End If
        End If
        If objIFUNDTemp IsNot Nothing Then
          If objIFUNDTemp.User_ID <> "" Then
            objMessage.MsgCode = "DuplicationRecordUser"
            objMessage.MsgType = "W"
            Return objMessage
          End If
        End If
      Else
        strApprovalRequest = GeneralManager.GetRequestModify
        'UPDATE
        If rObjIFUND.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          'UPDATE, from TEMP screen
          rObjIFUND.Action = "UPDATE"
          rObjIFUND.Source_Table_Type = GeneralManager.GetTemporaryTable
        Else
          'UPDATE, from Actual screen
          objIFUNDTemp = GetUser(rObjIFUND.System_Code, GeneralManager.GetTemporaryTable, rObjIFUND.User_ID, objMessage)
          If objIFUNDTemp.User_ID <> "" Then
            'User is already on TEMP TABLE
            rObjIFUND.Action = "UPDATE"
            rObjIFUND.Source_Table_Type = GeneralManager.GetTemporaryTable
          Else
            rObjIFUND.Action = "INSERT"
            objIFUNDLive = GetUser(rObjIFUND.System_Code, "", rObjIFUND.User_ID, objMessage)
            If objIFUNDLive IsNot Nothing Then
              rObjIFUND.Password = objIFUNDLive.Password
              rObjIFUND.Created_By = objIFUNDLive.Created_By
              rObjIFUND.Creation_Date = objIFUNDLive.Creation_Date
            End If
            rObjIFUND.Source_Table_Type = GeneralManager.GetTemporaryTable
            blnCopyCompany = True
          End If
        End If
      End If

      ' End If

      Call IFUNDDB.InsertUpdateUser(rObjIFUND, objMessage)
      If blnCopyCompany = True Then
        Dim lstCompany As List(Of IFUND) = New List(Of IFUND)
        Dim objCompany As IFUND = Nothing
        lstCompany = IFUNDManager.GetGroupLinkCompUsers(rObjIFUND.System_Code, GeneralManager.GetTemporaryTable, rObjIFUND.User_ID, objMessage)
        For Each objCompany In lstCompany
          objCompany.Source_Table_Type = GeneralManager.GetTemporaryTable
          objMessage = IFUNDManager.DeleteUserGroupLinkComp(objCompany)
        Next
        If rObjIFUND.Limited_Admin = False Then
          lstCompany = IFUNDManager.GetGroupLinkCompUsers(rObjIFUND.System_Code, "", rObjIFUND.User_ID, objMessage)
          For Each objCompany In lstCompany
            objCompany.Source_Table_Type = GeneralManager.GetTemporaryTable
            objMessage = IFUNDManager.InsertUserGroupLinkComp(objCompany)
          Next
        End If
      End If
      If objMessage.MsgCode <> "" Then Return objMessage

      Dim strEmpID As String
      Dim strUserID As String
      Dim strApprovalForm As String

      Dim objSystemUserManager As BaseUserManager = BaseUserManager.GetInstance(objSystemAccess)
      Dim objSystemUser As BaseUser = objSystemUserManager.GetSystemUser(GeneralManager.GetTemporaryTable, rObjIFUND.User_ID, objMessage)

      strEmpID = objSystemUser.Employee_ID
      strUserID = objSystemUser.User_ID
      strApprovalForm = objSystemUser.Approval_Form

      Dim objRequest As SystemAccess = Nothing
      'save approval form
      If strApprovalForm <> "" And rObjIFUND.Action <> "INSERT" Then
        objRequest = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, strEmpID, "", "", objMessage)
        If objRequest IsNot Nothing Then ReportManager.SaveSystemApprovalForm(objSystemAccess, strApprovalForm, objRequest.Request_ID, strEmpID, strUserID)
      End If

      Dim strRequestID As String = ""
      objSystemAccess.User_ID = rObjIFUND.User_ID
      If rObjIFUND.Action = "INSERT" And rObjIFUND.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        objSystemAccess.Employee_ID = rObjIFUND.Employee_ID
        objSystemAccess.Request_Type = strApprovalRequest
        If blnReactivateUser = True Then
          objSystemAccess.Request_Type = GeneralManager.GetRequestReactivate
        End If
        objSystemAccess.Requested_Effective_Date = IIf(rObjIFUND.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjIFUND.Effective_Date & " " & rObjIFUND.Effective_Time)
        objSystemAccess.Request_Status = GeneralManager.GetRequestStatusNew
        objSystemAccess.Request_Remarks = rObjIFUND.Request_Remarks
        objMessage = SystemAccessManager.InsertRequest(objSystemAccess)
        strRequestID = objMessage.ReturnKey
      ElseIf rObjIFUND.Action = "UPDATE" And rObjIFUND.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        If rObjIFUND.Request_ID = "" Then
          Dim objLastRequest As SystemAccess = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, rObjIFUND.Employee_ID, objSystemAccess.Request_Type, "", objMessage)
          If objLastRequest IsNot Nothing Then rObjIFUND.Request_ID = objLastRequest.Request_ID
        End If
        objSystemAccess.Request_ID = rObjIFUND.Request_ID
        objSystemAccess.Requested_Effective_Date = rObjIFUND.Effective_Date & " " & rObjIFUND.Effective_Time
        objSystemAccess.Request_Remarks = rObjIFUND.Request_Remarks
        SystemAccessManager.UpdateRequestEffectiveDate(objSystemAccess)
        objSystemAccess.Status = GeneralManager.GetStatusActive
        objSystemAccess.Request_Status = GeneralManager.GetRequestStatusNew
        SystemAccessManager.UpdateRequestStatus(objSystemAccess, "")
        strRequestID = rObjIFUND.Request_ID
      End If

      If objMessage.MsgCode <> "" Then Return objMessage
      If objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval And rObjIFUND.Action = "INSERT" Then
        If rObjIFUND.Limited_Admin = True Then
          Dim lstCompany As List(Of IFUND) = New List(Of IFUND)
          Dim objCompany As IFUND = Nothing
          lstCompany = IFUNDManager.GetGroupLinkCompUsers(rObjIFUND.System_Code, "", rObjIFUND.User_ID, objMessage)
          For Each objCompany In lstCompany
            objCompany.Source_Table_Type = ""
            objMessage = IFUNDManager.DeleteUserGroupLinkComp(objCompany)
          Next
        End If

        Dim objHistory As SystemAccess = New SystemAccess
        objHistory.Company_Code = rObjIFUND.Company_Code
        objHistory.System_Code = rObjIFUND.System_Code
        objHistory.User_ID_Value = rObjIFUND.User_ID
        If strApprovalRequest = GeneralManager.GetRequestNew Then
          objHistory.Request_Type = GeneralManager.GetRequestNew
        ElseIf blnReactivateUser = True Then
          objHistory.Request_Type = GeneralManager.GetRequestReactivate
        Else
          objHistory.Request_Type = GeneralManager.GetRequestModify
        End If
        objHistory.Request_ID = strRequestID
        objHistory.Status_Value = rObjIFUND.Status_User

        objMessage = SystemAccessManager.InsertHistory(objHistory, rObjIFUND.Effective_Date, rObjIFUND.Effective_Time)
      End If

      '--- release lock
      If (rObjIFUND.Action = "UPDATE") Then
        objLocking = New Locking()
        objLocking.Company_Code = GeneralManager.GetCurrentCompanyCode
        objLocking.Section_ID = rObjIFUND.Section_ID
        objLocking.Record_ID = rObjIFUND.User_ID
        Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      End If

      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function SubmitUser(ByVal rObjIFUND As IFUND) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Server insertion/updating.                             ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing
    Dim objApproval As Approval = Nothing
    Dim objIFUNDTemp As IFUND = Nothing
    Dim objIFUNDLive As IFUND = Nothing
    Dim objUser As User = Nothing
    Dim strApprovalRequest As String = ""
    Dim strEmailFrom As String = ""
    Dim strEmailRecepient As String = ""
    Dim strEmailSubject As String = ""
    Dim strEmailMessage As String = ""
    Dim strEmailCC As String = ""
    Dim rdmClass As New Random()
    Dim intNumber As Integer
    Dim blnCopyCompany As Boolean = False
    Try

      objMessage = New MessageObject()
      rObjIFUND.Created_By = GeneralManager.GetCurrentUserID
      rObjIFUND.LastUpdated_By = GeneralManager.GetCurrentUserID
      Dim objSystemAccess As SystemAccess
      objSystemAccess = SystemAccessManager.GetServer(rObjIFUND.System_Code, objMessage)
      If rObjIFUND.Action = "INSERT" Then
        intNumber = rdmClass.Next(1000, 9999)
        rObjIFUND.Password = EncryptPassword(Trim(intNumber.ToString))
      End If
      If rObjIFUND.Action = "UPDATE" Then
        strApprovalRequest = GeneralManager.GetRequestModify
      Else
        strApprovalRequest = GeneralManager.GetRequestNew
      End If
      'UPDATE 
      If rObjIFUND.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        'UPDATE, from TEMP screen
        rObjIFUND.Action = "UPDATE"
        rObjIFUND.Source_Table_Type = GeneralManager.GetTemporaryTable
      Else
        'UPDATE, from Actual screen
        objIFUNDTemp = GetUser(rObjIFUND.System_Code, GeneralManager.GetTemporaryTable, rObjIFUND.User_ID, objMessage)
        If objIFUNDTemp.User_ID <> "" Then
          'User is already on TEMP TABLE
          rObjIFUND.Action = "UPDATE"
          rObjIFUND.Source_Table_Type = GeneralManager.GetTemporaryTable
        Else
          rObjIFUND.Action = "INSERT"
          objIFUNDLive = GetUser(rObjIFUND.System_Code, "", rObjIFUND.User_ID, objMessage)
          If objIFUNDLive IsNot Nothing Then
            rObjIFUND.Password = objIFUNDLive.Password
            rObjIFUND.Created_By = objIFUNDLive.Created_By
            rObjIFUND.Creation_Date = objIFUNDLive.Creation_Date
          End If
          rObjIFUND.Source_Table_Type = GeneralManager.GetTemporaryTable
          blnCopyCompany = True
        End If

      End If

      Call IFUNDDB.InsertUpdateUser(rObjIFUND, objMessage)
      'If blnCopyCompany = True Then
      '  Dim lstCompany As List(Of IFUND) = New List(Of IFUND)
      '  Dim objCompany As IFUND = Nothing
      '  lstCompany = IFUNDManager.GetGroupLinkCompUsers(rObjIFUND.System_Code, GeneralManager.GetTemporaryTable, rObjIFUND.User_ID, objMessage)
      '  For Each objCompany In lstCompany
      '    objCompany.Source_Table_Type = GeneralManager.GetTemporaryTable
      '    objMessage = IFUNDManager.DeleteUserGroupLinkComp(objCompany)
      '  Next
      '  lstCompany = IFUNDManager.GetGroupLinkCompUsers(rObjIFUND.System_Code, "", rObjIFUND.User_ID, objMessage)
      '  For Each objCompany In lstCompany
      '    objCompany.Source_Table_Type = GeneralManager.GetTemporaryTable
      '    objMessage = IFUNDManager.InsertUserGroupLinkComp(objCompany)
      '  Next
      'End If

      Dim strEmpID As String
      Dim strUserID As String
      Dim strApprovalForm As String

      Dim objSystemUserManager As BaseUserManager = BaseUserManager.GetInstance(objSystemAccess)
      Dim objSystemUser As BaseUser = objSystemUserManager.GetSystemUser(GeneralManager.GetTemporaryTable, rObjIFUND.User_ID, objMessage)

      strEmpID = objSystemUser.Employee_ID
      strUserID = objSystemUser.User_ID
      strApprovalForm = objSystemUser.Approval_Form

      Dim objRequest As SystemAccess = Nothing
      'save approval form
      If strApprovalForm <> "" And rObjIFUND.Action <> "INSERT" Then
        objRequest = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, strEmpID, "", "", objMessage)
        If objRequest IsNot Nothing Then
          objSystemAccess.OnBehalf_By = objRequest.OnBehalf_By
          ReportManager.SaveSystemApprovalForm(objSystemAccess, strApprovalForm, objRequest.Request_ID, strEmpID, strUserID)
        End If
      End If


      Dim strRequestID As String = ""
      objSystemAccess.User_ID = rObjIFUND.User_ID
      objSystemAccess.Employee_ID = rObjIFUND.Employee_ID

      If objMessage.MsgCode = "" Then
        If objIFUNDTemp IsNot Nothing Then
          objSystemAccess.Previous_Status = objIFUNDTemp.Approval_Status
        End If
        If rObjIFUND.Action = "INSERT" And rObjIFUND.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          objSystemAccess.Employee_ID = rObjIFUND.Employee_ID
          objSystemAccess.Request_Type = strApprovalRequest
          objSystemAccess.Requested_Effective_Date = IIf(rObjIFUND.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjIFUND.Effective_Date & " " & rObjIFUND.Effective_Time)
          objSystemAccess.Previous_Status = GeneralManager.GetRequestStatusNew
          objSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval
          objSystemAccess.Request_Remarks = rObjIFUND.Request_Remarks
          SystemAccessManager.InsertRequest(objSystemAccess)
          rObjIFUND.Request_ID = objSystemAccess.Request_ID
        ElseIf rObjIFUND.Action = "UPDATE" And rObjIFUND.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          If rObjIFUND.Request_ID = "" Then
            Dim objLastRequest As SystemAccess = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, rObjIFUND.Employee_ID, objSystemAccess.Request_Type, "", objMessage)
            If objLastRequest IsNot Nothing Then
              objSystemAccess.OnBehalf_By = objLastRequest.OnBehalf_By
              rObjIFUND.Request_ID = objLastRequest.Request_ID
            End If
          End If
          objSystemAccess.Request_ID = rObjIFUND.Request_ID
          objSystemAccess.Request_By = objRequest.Request_By
          objSystemAccess.OnBehalf_By = objRequest.OnBehalf_By
          SystemAccessManager.VerifyUpdateRequester(objSystemAccess)

          objSystemAccess.Requested_Effective_Date = rObjIFUND.Effective_Date & " " & rObjIFUND.Effective_Time
          objSystemAccess.Request_Remarks = rObjIFUND.Request_Remarks
          SystemAccessManager.UpdateRequestEffectiveDate(objSystemAccess)

          objSystemAccess.Status = GeneralManager.GetStatusActive
          objSystemAccess.Previous_Status = GeneralManager.GetRequestStatusNew
          objSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval
          SystemAccessManager.UpdateRequestStatus(objSystemAccess, "")
        End If

        '--- Requester is both TopMgmt & AppOwner
        If objSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingEffectiveDate Then
          ApprovalManager.TransferIFUNDUsers(objSystemAccess, "", objMessage)
        End If

        BaseUserManager.InsertUpdateRequestUser(rObjIFUND)
      End If
      '--- release lock
      'If (rObjIFUND.Action = "UPDATE") Then
      objLocking = New Locking()
      objLocking.Company_Code = GeneralManager.GetCurrentCompanyCode
      objLocking.Section_ID = rObjIFUND.Section_ID
      objLocking.Record_ID = rObjIFUND.User_ID
      Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      'End If

      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    Catch exMsg As Exception
      Return objMessage
      Throw
    End Try

  End Function


  Public Shared Function ResetUserPassword(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject, ByVal rBlnSendEmail As Boolean) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section reset password.                                                  ---
    '-----------------------------------------------------------------------------------------

    Dim strEmailFrom As String = ""
    Dim strEmailRecepient As String = ""
    Dim strEmailSubject As String = ""
    Dim strEmailMessage As String = ""
    Dim intPasswordLength As Integer = GeneralManager.GetPasswordLength
    Dim objIFUND As IFUND = Nothing
    Dim rdmClass As New Random()
    Dim intNumber As Integer

    Try

      rObjMessage = New MessageObject()
      objIFUND = IFUNDDB.GetUser(rStrSystemCode, rStrSourceTableType, rStrUserID, rObjMessage)

      '--- create new password
      intNumber = rdmClass.Next(1000, 9999)
      objIFUND.Password = EncryptPassword(Trim(intNumber.ToString))

      '--- Update User password
      objIFUND.LastUpdated_By = GeneralManager.GetCurrentUserID

      Call IFUNDDB.UpdateUserPassword(objIFUND, rObjMessage, rBlnSendEmail)
      If rBlnSendEmail = True Then

        Dim objHistory As SystemAccess = New SystemAccess
        objHistory.Company_Code = GeneralManager.GetCurrentCompanyCode
        objHistory.System_Code = objIFUND.System_Code
        objHistory.User_ID_Value = objIFUND.User_ID
        objHistory.Request_Type = GeneralManager.GetRequestResetPassword
        objHistory.Status_Value = objIFUND.Status_User

        rObjMessage = SystemAccessManager.InsertHistory(objHistory, "", "")

        '--- Email password to user
        '--- Get the from
        strEmailFrom = GeneralManager.GetEmailAddress
        '--- Get the recepient
        strEmailRecepient = objIFUND.Email
        '--- Get the subject
        strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailResetPasswordSubjectApp")
        '--- Get the content of the Email template.
        strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailResetPasswordMessageApp")


        'Replace the following with actual values
        strEmailSubject = strEmailSubject.Replace("<App>", objIFUND.System_Description)
        strEmailMessage = strEmailMessage.Replace("<UserID>", objIFUND.User_ID)
        strEmailMessage = strEmailMessage.Replace("<UserName>", objIFUND.User_Name)
        strEmailMessage = strEmailMessage.Replace("<Password>", intNumber.ToString)


        GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", "", strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeResetUserPassword, objIFUND.System_Description & "(" & objIFUND.User_ID & ")")
        '--- end of Email password to user
      End If
      Return intNumber.ToString

    Catch ex As Exception
      Return intNumber.ToString
      Throw
    End Try

  End Function

  Public Shared Function DeleteUser(ByVal rObjIFUND As IFUND, ByVal rMassDisabled As Boolean) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs user deletion.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing
    Dim objIFUNDTemp As IFUND = Nothing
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

      objIFUNDTemp = GetUser(rObjIFUND.System_Code, "", rObjIFUND.User_ID, objMessage)
      objSystemAccess = SystemAccessManager.GetServer(rObjIFUND.System_Code, objMessage)
      rObjIFUND.Created_By = GeneralManager.GetCurrentUserID
      rObjIFUND.LastUpdated_By = GeneralManager.GetCurrentUserID
      If objIFUNDTemp IsNot Nothing Then
        rObjIFUND.Password = objIFUNDTemp.Password
        rObjIFUND.Created_By = objIFUNDTemp.Created_By
        rObjIFUND.Creation_Date = objIFUNDTemp.Creation_Date
      End If

	Call IFUNDDB.DeleteUser(rObjIFUND, rMassDisabled, objMessage)

      If rObjIFUND.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        Dim lstCompany As List(Of IFUND) = New List(Of IFUND)
        Dim objCompany As IFUND = Nothing
        lstCompany = IFUNDManager.GetGroupLinkCompUsers(rObjIFUND.System_Code, GeneralManager.GetTemporaryTable, rObjIFUND.User_ID, objMessage)
        For Each objCompany In lstCompany
          objCompany.Source_Table_Type = GeneralManager.GetTemporaryTable
          objMessage = IFUNDManager.DeleteUserGroupLinkComp(objCompany)
        Next
        'ApprovalManager.DeleteApproval(rObjIFUND.System_Code, rObjIFUND.User_ID)

        Dim objLastRequest As SystemAccess = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, rObjIFUND.Employee_ID, "", "", objMessage)
        objLastRequest.Previous_Status = objLastRequest.Request_Status
        objLastRequest.Request_Status = GeneralManager.GetRequestStatusCancelled
        SystemAccessManager.UpdateRequestStatus(objLastRequest, "", rMassDisabled)
      Else
        If objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval And rMassDisabled = False Then

          Dim objHistory As SystemAccess = New SystemAccess
          objHistory.Company_Code = rObjIFUND.Company_Code
          objHistory.System_Code = rObjIFUND.System_Code
          objHistory.User_ID_Value = rObjIFUND.User_ID
          objHistory.Request_Type = GeneralManager.GetRequestDelete
          objHistory.Status_Value = rObjIFUND.Status_User

          objMessage = SystemAccessManager.InsertHistory(objHistory, rObjIFUND.Effective_Date, rObjIFUND.Effective_Time)

        End If
        objSystemAccess.User_ID = rObjIFUND.User_ID
        objSystemAccess.Employee_ID = rObjIFUND.Employee_ID
        If rMassDisabled = True Then
          objSystemAccess.Request_Type = GeneralManager.GetRequestDisable
          objSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingEffectiveDate
        Else
          objSystemAccess.Request_Type = GeneralManager.GetRequestDelete
          objSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval
        End If
        objSystemAccess.Requested_Effective_Date = IIf(rObjIFUND.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjIFUND.Effective_Date & " " & rObjIFUND.Effective_Time)

        objSystemAccess.Request_Remarks = rObjIFUND.Request_Remarks
        SystemAccessManager.InsertRequest(objSystemAccess)
      End If

     
      '--- release lock
      'If (rObjIFUND.Action = "UPDATE") Then
      objLocking = New Locking()
      objLocking.Company_Code = GeneralManager.GetCurrentCompanyCode
      objLocking.Section_ID = rObjIFUND.Section_ID
      objLocking.Record_ID = rObjIFUND.User_ID
      Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      'End If


      Return objMessage
    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function ReactivateUser(ByVal rObjIFUND As IFUND) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs user deletion.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      rObjIFUND.Company_Code = GeneralManager.GetCurrentCompanyCode
      rObjIFUND.LastUpdated_By = GeneralManager.GetCurrentUserID
      rObjIFUND.Status_User = "Active"
      rObjIFUND.Action = GeneralManager.GetRequestReactivate
      'rObjIFUND.Action = "UPDATE"

      objMessage = IFUNDManager.InsertUpdateUser(rObjIFUND)
      'Call IFUNDDB.ReactivateUser(rObjIFUND, objMessage)
      'Dim objHistory As SystemAccess = New SystemAccess
      'objHistory.Company_Code = rObjIFUND.Company_Code
      'objHistory.System_Code = rObjIFUND.System_Code
      'objHistory.User_ID_Value = rObjIFUND.User_ID
      'objHistory.Request_Type = GeneralManager.GetRequestModify
      'objHistory.Status_Value = rObjIFUND.Status_User

      'objMessage = SystemAccessManager.InsertHistory(objHistory)

      Return objMessage
    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function GetUserListByReportingTo(ByVal rStrSystemCode As String, ByVal rStrRequesterID As String) As DataSet

    '-------------------------------------------------------------------------------------------------
    '---  1. This section binds Customer Sales Order Item Details - Customer Quotation No Drop Down List                                                                                 
    '-------------------------------------------------------------------------------------------------

    Dim objMessage As MessageObject = Nothing
    Dim dtsThis As DataSet = Nothing

    objMessage = New MessageObject()

    dtsThis = IFUNDDB.GetUserListByReportingTo(rStrSystemCode, rStrRequesterID, objMessage)

    Return dtsThis

  End Function

  Public Shared Function EncryptPassword(ByVal rStrTextToBeEncrypted As String) As String
    Dim strValue As String
    Dim strHex As String = ""
    While rStrTextToBeEncrypted.Length > 0
      strValue = Conversion.Hex(Strings.Asc(rStrTextToBeEncrypted.Substring(0, 1).ToString()))
      rStrTextToBeEncrypted = rStrTextToBeEncrypted.Substring(1, rStrTextToBeEncrypted.Length - 1)
      strHex = strHex + strValue
    End While
    Return strHex
  End Function


  Public Shared Function DecryptPassword(ByVal rStrTextToBeDecrypted As String) As String
    Dim strData1 As String = ""
    Dim strData As String = ""

    While rStrTextToBeDecrypted.Length > 0
      strData1 = System.Convert.ToChar(System.Convert.ToUInt32(rStrTextToBeDecrypted.Substring(0, 2), 16)).ToString()
      strData = strData + strData1
      rStrTextToBeDecrypted = rStrTextToBeDecrypted.Substring(2, rStrTextToBeDecrypted.Length - 2)
    End While
    Return strData
  End Function

  Public Shared Function TransferUser(ByVal rObjIFUND As IFUND) As MessageObject
    Dim objMessage As MessageObject = Nothing
    Dim i As Integer
    Dim objUser As IFUND
    Try
      'Transfer IFUND User
      Dim lstIFUNDCompanyTemp As List(Of IFUND) = New List(Of IFUND)
      Dim lstIFUNDCompany As List(Of IFUND) = New List(Of IFUND)
      lstIFUNDCompany = IFUNDManager.GetGroupLinkCompUsers(rObjIFUND.System_Code, "", rObjIFUND.User_ID, objMessage)
      lstIFUNDCompanyTemp = IFUNDManager.GetGroupLinkCompUsers(rObjIFUND.System_Code, GeneralManager.GetTemporaryTable, rObjIFUND.User_ID, objMessage)
      Dim objCompany As IFUND

      For i = 0 To lstIFUNDCompany.Count - 1
        objCompany = lstIFUNDCompany(i)
        IFUNDDB.DeleteUserGroupLinkComp(objCompany, objMessage)
      Next
      rObjIFUND.Action = "UPDATE"
      objUser = IFUNDManager.GetUser(rObjIFUND.System_Code, "", rObjIFUND.User_ID, objMessage)
      If objUser Is Nothing Then
        rObjIFUND.Action = "INSERT"
      Else
        If objUser.User_ID = "" Then
          rObjIFUND.Action = "INSERT"
        End If
      End If
      rObjIFUND.Source_Table_Type = ""
      IFUNDDB.InsertUpdateUser(rObjIFUND, objMessage)
      If objMessage.MsgCode <> "" Then Return objMessage
      For i = 0 To lstIFUNDCompanyTemp.Count - 1
        objCompany = lstIFUNDCompanyTemp(i)
        objCompany.Source_Table_Type = ""
        IFUNDDB.InsertUserGroupLinkComp(objCompany, objMessage)
      Next
      rObjIFUND.Source_Table_Type = GeneralManager.GetTemporaryTable
      IFUNDDB.DeleteUser(rObjIFUND, False, objMessage)
      objMessage = ApprovalManager.DeleteApproval(rObjIFUND.System_Code, rObjIFUND.User_ID)
      Return objMessage
    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function StripNullCharacters(ByVal rStrStringWithNulls As String) As String

    Dim intPosition As Integer
    Dim strStringWithOutNulls As String

    intPosition = 1
    strStringWithOutNulls = rStrStringWithNulls

    Do While intPosition > 0
      intPosition = InStr(intPosition, rStrStringWithNulls, vbNullChar)
      If intPosition > 0 Then
        strStringWithOutNulls = Left$(strStringWithOutNulls, intPosition - 1) & _
                          Right$(strStringWithOutNulls, Len(strStringWithOutNulls) - intPosition)
      End If
      If intPosition > strStringWithOutNulls.Length Then
        Exit Do
      End If
    Loop
    Return strStringWithOutNulls
  End Function

    Public Shared Function GetGroupNameList(ByVal rStrSystemCode As String) As DataSet

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds master list.                                               ---
        '---  2. Please note that cache is being used.                                         ---
        '-----------------------------------------------------------------------------------------

        Dim objMessage As MessageObject = Nothing
        Dim dtsThis As DataSet = Nothing

        objMessage = New MessageObject()

        Try
            dtsThis = IFUNDDB.GetGroupNameList(rStrSystemCode, objMessage)
        Catch ex As Exception

        End Try



        Return dtsThis

    End Function



    Public Shared Function GetRoleList(ByVal rStrSystemCode As String, Optional roleID As Integer = Nothing) As DataSet

        Dim objMessage As MessageObject = Nothing
        Dim dtsThis As DataSet = Nothing

        objMessage = New MessageObject()

        Try
            dtsThis = IFUNDDB.GetRoleList(rStrSystemCode, objMessage, roleID)
        Catch ex As Exception

        End Try



        Return dtsThis

    End Function

    Public Shared Function GetRoleList(ByVal rStrSystemCode As String) As DataSet

        Dim objMessage As MessageObject = Nothing
        Dim dtsThis As DataSet = Nothing

        objMessage = New MessageObject()

        Try
            dtsThis = IFUNDDB.GetRoleList(rStrSystemCode, objMessage, Nothing)
        Catch ex As Exception

        End Try



        Return dtsThis

    End Function

    Public Shared Function GetRolePrivList(ByVal rStrSystemCode As String) As DataSet

        Dim objMessage As MessageObject = Nothing
        Dim dtsThis As DataSet = Nothing

        objMessage = New MessageObject()

        Try
            dtsThis = IFUNDDB.GetRolePrivList(rStrSystemCode, objMessage, "")
        Catch ex As Exception

        End Try



        Return dtsThis

    End Function

    Public Shared Function GetRolePrivList(ByVal rStrSystemCode As String, Optional roleID As String = "") As DataSet

        Dim objMessage As MessageObject = Nothing
        Dim dtsThis As DataSet = Nothing

        objMessage = New MessageObject()

        Try
            dtsThis = IFUNDDB.GetRolePrivList(rStrSystemCode, objMessage, roleID)
        Catch ex As Exception

        End Try



        Return dtsThis

    End Function

    Public Shared Function GetGroupCompanyNameList(ByVal rStrSystemCode As String, ByVal rIntGroupID As Integer) As DataSet

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master list.                                               ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------

    Dim objMessage As MessageObject = Nothing
    Dim dtsThis As DataSet = Nothing

    objMessage = New MessageObject()

    dtsThis = IFUNDDB.GetGroupCompanyNameList(rStrSystemCode, rIntGroupID, objMessage)

    Return dtsThis

  End Function

  Public Shared Function GetGroupCompanyName(ByVal rStrSystemCode As String, ByVal rIntGroupID As Integer) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master list.                                               ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------

    Dim objMessage As MessageObject = Nothing
    Dim strResult As String = Nothing

    objMessage = New MessageObject()
        strResult = IFUNDDB.GetGroupCompanyName(rStrSystemCode, rIntGroupID, objMessage)


        Return strResult

  End Function


  Public Shared Function InsertUserGroupLinkComp(ByVal rObjIFUND As IFUND) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Server insertion/updating.                             ---
    '-----------------------------------------------------------------------------------------


    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      rObjIFUND.Created_By = GeneralManager.GetCurrentUserID
      rObjIFUND.LastUpdated_By = GeneralManager.GetCurrentUserID
      rObjIFUND.LastUpdated_Date = Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)

      Dim objSystemAccess As SystemAccess
      Dim objIFUNDTemp As IFUND
      Dim lstIFUND As List(Of IFUND) = New List(Of IFUND)
      objSystemAccess = SystemAccessManager.GetServer(rObjIFUND.System_Code, objMessage)

      objIFUNDTemp = GetUser(rObjIFUND.System_Code, GeneralManager.GetTemporaryTable, rObjIFUND.User_ID, objMessage)
      If objIFUNDTemp.User_ID = "" Then
        'InsertUpdateUser(rObjIFUND)
      End If
      rObjIFUND.Source_Table_Type = GeneralManager.GetTemporaryTable

      'lstIFUND = IFUNDManager.GetGroupLinkCompUsers(rObjIFUND.System_Code, GeneralManager.GetTemporaryTable, rObjIFUND.User_ID, objMessage)
      'For i = 0 To lstIFUND.Count - 1
      '  If lstIFUND.Item(i).Group_ID = rObjIFUND.Group_ID Then
      '    objMessage = New MessageObject
      '    objMessage.MsgCode = "DuplicationRecordLink"
      '    objMessage.MsgType = "W"
      '    Return objMessage
      '  End If
      'Next

      Call IFUNDDB.InsertUserGroupLinkComp(rObjIFUND, objMessage)

      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function DeleteUserGroupLinkComp(ByVal rObjIFUND As IFUND) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Server insertion/updating.                             ---
    '-----------------------------------------------------------------------------------------


    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      rObjIFUND.Created_By = GeneralManager.GetCurrentUserID
      rObjIFUND.LastUpdated_By = GeneralManager.GetCurrentUserID
      rObjIFUND.LastUpdated_Date = Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)

      Dim objSystemAccess As SystemAccess
      Dim objIFUNDTemp As IFUND
      objSystemAccess = SystemAccessManager.GetServer(rObjIFUND.System_Code, objMessage)
      objIFUNDTemp = GetUser(rObjIFUND.System_Code, GeneralManager.GetTemporaryTable, rObjIFUND.User_ID, objMessage)
      If objIFUNDTemp.User_ID = "" Then
        InsertUpdateUser(rObjIFUND)
      End If
      rObjIFUND.Source_Table_Type = GeneralManager.GetTemporaryTable

      Call IFUNDDB.DeleteUserGroupLinkComp(rObjIFUND, objMessage)

      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function GetGroupLinkCompUsers(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject) As List(Of IFUND)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Server browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim lstIFUND As List(Of IFUND) = New List(Of IFUND)

    Try

      rObjMessage = New MessageObject()
      lstIFUND = IFUNDDB.GetGroupLinkCompUsers(rStrSystemCode, rStrSourceTableType, rStrUserID, rObjMessage)
      Return lstIFUND

    Catch ex As Exception
      Return lstIFUND
      Throw
    End Try

  End Function

  Public Shared Function GetGroupLinkCompUserList(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String) As DataSet

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master list.                                               ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------

    Dim objMessage As MessageObject = Nothing
    Dim dtsThis As DataSet = Nothing

    objMessage = New MessageObject()

    dtsThis = IFUNDDB.GetGroupLinkCompUserList(rStrSystemCode, rStrSourceTableType, rStrUserID, objMessage)

    Return dtsThis

  End Function

#End Region

End Class

