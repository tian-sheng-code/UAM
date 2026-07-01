Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Data.SqlClient.SqlTransaction
Imports System.IO
Imports System.Text
Imports System.Security.Cryptography

Public Class CFSManager
  Inherits BaseUserManager

#Region "Constructors"

  Public Sub New()
  End Sub

#End Region

#Region "Public Methods"

  Public Shared Function GetUsers(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByVal rStrUserName As String, ByVal rStrEmail As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of CFS)
    ', ByVal rStrNormalUser As String, ByVal rStrAdminRole As String, ByVal rStrLimitedAdmin As String, ByVal rStrUserAccessRole As String, ByVal rStrViewOnly As String, ByVal rStrToDoList As String, ByVal rStrBALess As String, ByVal rStrBAMore As String,

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Server browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim lstCFS As List(Of CFS) = New List(Of CFS)

    Try

      rObjMessage = New MessageObject()
      lstCFS = CFSDB.GetUsers(rStrSystemCode, rStrSourceTableType, rStrUserID, rStrUserName, rStrEmail, rStrStatus, rObjMessage, rStrSort)
      'rStrNormalUser, rStrAdminRole, rStrLimitedAdmin, rStrUserAccessRole, rStrViewOnly, rStrToDoList, rStrBALess, rStrBAMore
      Return lstCFS

    Catch ex As Exception
      Return lstCFS
      Throw
    End Try

  End Function

  Public Shared Function GetUser(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject) As CFS

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a Server record.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objCFS As CFS = Nothing

    Try

      rObjMessage = New MessageObject()
      objCFS = CFSDB.GetUser(rStrSystemCode, rStrSourceTableType, rStrUserID, rObjMessage)
      Return objCFS

    Catch ex As Exception
      Return objCFS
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
      CFSDB.UpdateEffectiveDate(rObjUser, rStrConnString, objMessage)

      Return objMessage
    Catch ex As Exception
      Return objMessage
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

  Public Shared Function InsertUpdateUser(ByVal rObjCFS As CFS) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Server insertion/updating.                             ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing
    Dim objApproval As Approval = Nothing
    Dim objCFSLive As CFS = Nothing
    Dim objCFSTemp As CFS = Nothing

    Dim objUser As User = Nothing
    Dim strApprovalRequest As String = ""
    Dim blnReactivateUser As Boolean = False
    Dim strEmailFrom As String = ""
    Dim strEmailRecepient As String = ""
    Dim strEmailSubject As String = ""
    Dim strEmailMessage As String = ""
    Dim rdmClass As New Random()
    Dim intNumber As Integer
    Dim blnCopyRoles As Boolean = False
    Try

      objMessage = New MessageObject()
      rObjCFS.Created_By = GeneralManager.GetCurrentUserID
      rObjCFS.LastUpdated_By = GeneralManager.GetCurrentUserID
      Dim objSystemAccess As SystemAccess
      objSystemAccess = SystemAccessManager.GetServer(rObjCFS.System_Code, objMessage)

      '--- create new password
      If rObjCFS.Action = "INSERT" Then
        intNumber = rdmClass.Next(1000, 9999)
        rObjCFS.Password = EncryptPassword(Trim(intNumber.ToString))
      ElseIf rObjCFS.Action = GeneralManager.GetRequestReactivate Then
        blnReactivateUser = True
        rObjCFS.Action = "UPDATE"
      End If
      ' Insert/Update to Temp Table
      If rObjCFS.Action = "INSERT" Then
        'INSERT 
        strApprovalRequest = GeneralManager.GetRequestNew
        rObjCFS.Source_Table_Type = GeneralManager.GetTemporaryTable
        objCFSTemp = GetUser(rObjCFS.System_Code, GeneralManager.GetTemporaryTable, rObjCFS.User_ID, objMessage)
        objCFSLive = GetUser(rObjCFS.System_Code, "", rObjCFS.User_ID, objMessage)
        If objCFSLive IsNot Nothing Then
          If objCFSLive.User_ID <> "" Then
            objMessage.MsgCode = "DuplicationRecordUser"
            objMessage.MsgType = "W"
            Return objMessage
          End If
        End If
        If objCFSTemp IsNot Nothing Then
          If objCFSTemp.User_ID <> "" Then
            objMessage.MsgCode = "DuplicationRecordUser"
            objMessage.MsgType = "W"
            Return objMessage
          End If
        End If
      Else
        strApprovalRequest = GeneralManager.GetRequestModify
        'UPDATE 
        If rObjCFS.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          'UPDATE, from TEMP screen
          rObjCFS.Action = "UPDATE"
          rObjCFS.Source_Table_Type = GeneralManager.GetTemporaryTable
        Else
          'UPDATE, from Actual screen
          objCFSTemp = GetUser(rObjCFS.System_Code, GeneralManager.GetTemporaryTable, rObjCFS.User_ID, objMessage)
          If objCFSTemp.User_ID <> "" Then
            'User is already on TEMP TABLE
            rObjCFS.Action = "UPDATE"
            rObjCFS.Source_Table_Type = GeneralManager.GetTemporaryTable
          Else
            rObjCFS.Action = "INSERT"
            objCFSLive = GetUser(rObjCFS.System_Code, "", rObjCFS.User_ID, objMessage)
            If objCFSLive IsNot Nothing Then
              rObjCFS.Password = objCFSLive.Password
              rObjCFS.Created_By = objCFSLive.Created_By
              rObjCFS.Creation_Date = objCFSLive.Creation_Date
            End If
            rObjCFS.Source_Table_Type = GeneralManager.GetTemporaryTable
            blnCopyRoles = True
          End If
        End If
      End If
      'End If

      Call CFSDB.InsertUpdateUser(rObjCFS, objMessage)
      If blnCopyRoles = True Then
        Dim lstUserRoles As List(Of CFS) = New List(Of CFS)
        Dim objUserRole As CFS = Nothing
        lstUserRoles = CFSManager.GetUserRoles(rObjCFS.System_Code, GeneralManager.GetTemporaryTable, rObjCFS.User_ID, objMessage)
        For Each objUserRole In lstUserRoles
          objUserRole.Source_Table_Type = GeneralManager.GetTemporaryTable
          objMessage = CFSManager.DeleteUserRole(objUserRole)
        Next

        lstUserRoles = CFSManager.GetUserRoles(rObjCFS.System_Code, "", rObjCFS.User_ID, objMessage)
        For Each objUserRole In lstUserRoles
          objUserRole.Source_Table_Type = GeneralManager.GetTemporaryTable
          objMessage = CFSManager.InsertUserRole(objUserRole)
        Next

      End If
      If objMessage.MsgCode <> "" Then Return objMessage


      Dim strEmpID As String
      Dim strUserID As String
      Dim strApprovalForm As String

      Dim objSystemUserManager As BaseUserManager = BaseUserManager.GetInstance(objSystemAccess)
      Dim objSystemUser As BaseUser = objSystemUserManager.GetSystemUser(GeneralManager.GetTemporaryTable, rObjCFS.User_ID, objMessage)

      strEmpID = objSystemUser.Employee_ID
      strUserID = objSystemUser.User_ID
      strApprovalForm = objSystemUser.Approval_Form

      Dim objRequest As SystemAccess = Nothing
      'save approval form
      If strApprovalForm <> "" And rObjCFS.Action <> "INSERT" Then
        objRequest = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, strEmpID, "", "", objMessage)
        If objRequest IsNot Nothing Then ReportManager.SaveSystemApprovalForm(objSystemAccess, strApprovalForm, objRequest.Request_ID, strEmpID, strUserID)
      End If

      objSystemAccess.User_ID = rObjCFS.User_ID
      Dim strRequestID As String = ""
      If rObjCFS.Action = "INSERT" And rObjCFS.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        objSystemAccess.Employee_ID = rObjCFS.Employee_ID
        objSystemAccess.Request_Type = strApprovalRequest
        If blnReactivateUser = True Then
          objSystemAccess.Request_Type = GeneralManager.GetRequestReactivate
        End If
        objSystemAccess.Requested_Effective_Date = IIf(rObjCFS.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjCFS.Effective_Date & " " & rObjCFS.Effective_Time)
        objSystemAccess.Request_Status = GeneralManager.GetRequestStatusNew
        objSystemAccess.Request_Remarks = rObjCFS.Request_Remarks
        objMessage = SystemAccessManager.InsertRequest(objSystemAccess)
        strRequestID = objMessage.ReturnKey
      ElseIf rObjCFS.Action = "UPDATE" And rObjCFS.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        If rObjCFS.Request_ID = "" Then
          Dim objLastRequest As SystemAccess = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, rObjCFS.Employee_ID, objSystemAccess.Request_Type, "", objMessage)
          If objLastRequest IsNot Nothing Then rObjCFS.Request_ID = objLastRequest.Request_ID
        End If
        objSystemAccess.Request_ID = rObjCFS.Request_ID
        objSystemAccess.Requested_Effective_Date = rObjCFS.Effective_Date & " " & rObjCFS.Effective_Time
        objSystemAccess.Request_Remarks = rObjCFS.Request_Remarks

        SystemAccessManager.UpdateRequestEffectiveDate(objSystemAccess)
        objSystemAccess.Status = GeneralManager.GetStatusActive
        objSystemAccess.Request_Status = GeneralManager.GetRequestStatusNew
        SystemAccessManager.UpdateRequestStatus(objSystemAccess, "")
      End If

      If objMessage.MsgCode <> "" Then Return objMessage
     If objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval And rObjCFS.Action = "INSERT" Then
        Dim objHistory As SystemAccess = New SystemAccess
        objHistory.Company_Code = rObjCFS.Company_Code
        objHistory.System_Code = rObjCFS.System_Code
        objHistory.User_ID_Value = rObjCFS.User_ID
        If strApprovalRequest = GeneralManager.GetRequestNew Then
          objHistory.Request_Type = GeneralManager.GetRequestNew
        ElseIf blnReactivateUser = True Then
          objHistory.Request_Type = GeneralManager.GetRequestReactivate
        Else
          objHistory.Request_Type = GeneralManager.GetRequestModify
        End If
        objHistory.Request_ID = strRequestID
        objHistory.Status_Value = rObjCFS.Status_User

        objMessage = SystemAccessManager.InsertHistory(objHistory, rObjCFS.Effective_Date, rObjCFS.Effective_Time)
      End If



      '--- release lock
      If (rObjCFS.Action = "UPDATE") Then
        objLocking = New Locking()
        objLocking.Company_Code = GeneralManager.GetCurrentCompanyCode
        objLocking.Section_ID = rObjCFS.Section_ID
        objLocking.Record_ID = rObjCFS.User_ID
        Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      End If

      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function SubmitUser(ByVal rObjCFS As CFS) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Server insertion/updating.                             ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing
    Dim objApproval As Approval = Nothing
    Dim objCFSTemp As CFS = Nothing
    Dim objCFSLive As CFS = Nothing
    Dim objUser As User = Nothing
    Dim strApprovalRequest As String = ""
    Dim strEmailFrom As String = ""
    Dim strEmailRecepient As String = ""
    Dim strEmailSubject As String = ""
    Dim strEmailMessage As String = ""
    Dim strEmailCC As String = ""
    Dim rdmClass As New Random()
    Dim intNumber As Integer
    Try

      objMessage = New MessageObject()
      rObjCFS.Created_By = GeneralManager.GetCurrentUserID
      rObjCFS.LastUpdated_By = GeneralManager.GetCurrentUserID
      Dim objSystemAccess As SystemAccess
      objSystemAccess = SystemAccessManager.GetServer(rObjCFS.System_Code, objMessage)
      If rObjCFS.Action = "INSERT" Then
        intNumber = rdmClass.Next(1000, 9999)
        rObjCFS.Password = EncryptPassword(Trim(intNumber.ToString))
      End If
      If rObjCFS.Action = "UPDATE" Then
        strApprovalRequest = GeneralManager.GetRequestModify
      Else
        strApprovalRequest = GeneralManager.GetRequestNew
      End If

      'UPDATE 
      If rObjCFS.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        'UPDATE, from TEMP screen
        rObjCFS.Action = "UPDATE"
        rObjCFS.Source_Table_Type = GeneralManager.GetTemporaryTable
      Else
        'UPDATE, from Actual screen
        objCFSTemp = GetUser(rObjCFS.System_Code, GeneralManager.GetTemporaryTable, rObjCFS.User_ID, objMessage)
        If objCFSTemp.User_ID <> "" Then
          'User is already on TEMP TABLE
          rObjCFS.Action = "UPDATE"
          rObjCFS.Source_Table_Type = GeneralManager.GetTemporaryTable
        Else
          rObjCFS.Action = "INSERT"
          objCFSLive = GetUser(rObjCFS.System_Code, "", rObjCFS.User_ID, objMessage)
          If objCFSLive IsNot Nothing Then
            rObjCFS.Password = objCFSLive.Password
            rObjCFS.Created_By = objCFSLive.Created_By
            rObjCFS.Creation_Date = objCFSLive.Creation_Date
          End If
          rObjCFS.Source_Table_Type = GeneralManager.GetTemporaryTable

        End If
      End If

      Call CFSDB.InsertUpdateUser(rObjCFS, objMessage)

      Dim strEmpID As String
      Dim strUserID As String
      Dim strApprovalForm As String

      Dim objSystemUserManager As BaseUserManager = BaseUserManager.GetInstance(objSystemAccess)
      Dim objSystemUser As BaseUser = objSystemUserManager.GetSystemUser(GeneralManager.GetTemporaryTable, rObjCFS.User_ID, objMessage)

      strEmpID = objSystemUser.Employee_ID
      strUserID = objSystemUser.User_ID
      strApprovalForm = objSystemUser.Approval_Form

      Dim objRequest As SystemAccess = Nothing
      'save approval form
      If strApprovalForm <> "" And rObjCFS.Action <> "INSERT" Then
        objRequest = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, strEmpID, "", "", objMessage)
        If objRequest IsNot Nothing Then
          objSystemAccess.OnBehalf_By = objRequest.OnBehalf_By
          ReportManager.SaveSystemApprovalForm(objSystemAccess, strApprovalForm, objRequest.Request_ID, strEmpID, strUserID)
        End If
      End If


      Dim strRequestID As String = ""
      objSystemAccess.User_ID = rObjCFS.User_ID
      objSystemAccess.Employee_ID = rObjCFS.Employee_ID

      If objMessage.MsgCode = "" Then
        If rObjCFS IsNot Nothing Then
          objSystemAccess.Previous_Status = rObjCFS.Approval_Status
        End If
        If rObjCFS.Action = "INSERT" And rObjCFS.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          objSystemAccess.Employee_ID = rObjCFS.Employee_ID
          objSystemAccess.Request_Type = strApprovalRequest
          objSystemAccess.Requested_Effective_Date = IIf(rObjCFS.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjCFS.Effective_Date & " " & rObjCFS.Effective_Time)
          objSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval
          objSystemAccess.Request_Remarks = rObjCFS.Request_Remarks
          SystemAccessManager.InsertRequest(objSystemAccess)
          rObjCFS.Request_ID = objSystemAccess.Request_ID
        ElseIf rObjCFS.Action = "UPDATE" And rObjCFS.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          If rObjCFS.Request_ID = "" Then
            Dim objLastRequest As SystemAccess = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, rObjCFS.Employee_ID, objSystemAccess.Request_Type, "", objMessage)
            If objLastRequest IsNot Nothing Then
              objSystemAccess.OnBehalf_By = objLastRequest.OnBehalf_By
              rObjCFS.Request_ID = objLastRequest.Request_ID
            End If
          End If
          objSystemAccess.Request_ID = rObjCFS.Request_ID
          objSystemAccess.Request_By = objRequest.Request_By
          objSystemAccess.OnBehalf_By = objRequest.OnBehalf_By
          SystemAccessManager.VerifyUpdateRequester(objSystemAccess)

          objSystemAccess.Requested_Effective_Date = rObjCFS.Effective_Date & " " & rObjCFS.Effective_Time
          objSystemAccess.Request_Remarks = rObjCFS.Request_Remarks
          SystemAccessManager.UpdateRequestEffectiveDate(objSystemAccess)

          objSystemAccess.Status = GeneralManager.GetStatusActive
          objSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval
          SystemAccessManager.UpdateRequestStatus(objSystemAccess, "")
        End If

        '--- Requester is both TopMgmt & AppOwner
        If objSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingEffectiveDate Then
          ApprovalManager.TransferCFSUsers(objSystemAccess, "", objMessage)
        End If

        BaseUserManager.InsertUpdateRequestUser(rObjCFS)

      End If

      '--- release lock
      'If (rObjCFS.Action = "UPDATE") Then
      objLocking = New Locking()
      objLocking.Company_Code = GeneralManager.GetCurrentCompanyCode
      objLocking.Section_ID = rObjCFS.Section_ID
      objLocking.Record_ID = rObjCFS.User_ID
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
    Dim objCFS As CFS = Nothing
    Dim rdmClass As New Random()
    Dim intNumber As Integer

    Try

      rObjMessage = New MessageObject()
      objCFS = CFSDB.GetUser(rStrSystemCode, rStrSourceTableType, rStrUserID, rObjMessage)

      '--- create new password
      intNumber = rdmClass.Next(1000, 9999)
      objCFS.Password = EncryptPassword(Trim(intNumber.ToString))

      '--- Update User password
      objCFS.LastUpdated_By = GeneralManager.GetCurrentUserID

      Call CFSDB.UpdateUserPassword(objCFS, rObjMessage, rBlnSendEmail)
      If rBlnSendEmail = True Then
        Dim objHistory As SystemAccess = New SystemAccess
        objHistory.Company_Code = GeneralManager.GetCurrentCompanyCode
        objHistory.System_Code = objCFS.System_Code
        objHistory.User_ID_Value = objCFS.User_ID
        objHistory.Request_Type = GeneralManager.GetRequestResetPassword
        objHistory.Status_Value = objCFS.Status_User

        rObjMessage = SystemAccessManager.InsertHistory(objHistory, "", "")

        '--- Email password to user
        '--- Get the from
        strEmailFrom = GeneralManager.GetEmailAddress
        '--- Get the recepient
        strEmailRecepient = objCFS.Email
        '--- Get the subject
        strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailResetPasswordSubjectApp")
        '--- Get the content of the Email template.
        strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailResetPasswordMessageApp")


        'Replace the following with actual values
        strEmailSubject = strEmailSubject.Replace("<App>", objCFS.System_Description)
        strEmailMessage = strEmailMessage.Replace("<UserID>", objCFS.User_ID)
        strEmailMessage = strEmailMessage.Replace("<UserName>", objCFS.User_Name)
        strEmailMessage = strEmailMessage.Replace("<Password>", intNumber.ToString)


        GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", "", strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeResetUserPassword, objCFS.System_Description & "(" & objCFS.User_ID & ")")
        '--- end of Email password to user
      End If
      Return intNumber.ToString

    Catch ex As Exception
      Return intNumber.ToString
      Throw
    End Try

  End Function

  Public Shared Function DeleteUser(ByVal rObjCFS As CFS, ByVal rMassDisabled As Boolean) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs user deletion.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing
    Dim objCFSTemp As CFS = Nothing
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

      objCFSTemp = GetUser(rObjCFS.System_Code, "", rObjCFS.User_ID, objMessage)
      objSystemAccess = SystemAccessManager.GetServer(rObjCFS.System_Code, objMessage)
      rObjCFS.Created_By = GeneralManager.GetCurrentUserID
      rObjCFS.LastUpdated_By = GeneralManager.GetCurrentUserID
      If objCFSTemp IsNot Nothing Then
        rObjCFS.Password = objCFSTemp.Password
        rObjCFS.Created_By = objCFSTemp.Created_By
        rObjCFS.Creation_Date = objCFSTemp.Creation_Date
      End If

      Call CFSDB.DeleteUser(rObjCFS, rMassDisabled, objMessage)
      If rObjCFS.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        'ApprovalManager.DeleteApproval(rObjCFS.System_Code, rObjCFS.User_ID)

        Dim objLastRequest As SystemAccess = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, rObjCFS.Employee_ID, "", "", objMessage)
        objLastRequest.Previous_Status = objLastRequest.Request_Status
        objLastRequest.Request_Status = GeneralManager.GetRequestStatusCancelled
        SystemAccessManager.UpdateRequestStatus(objLastRequest, "", rMassDisabled)
      Else
        If objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval And rMassDisabled = False Then

          Dim objHistory As SystemAccess = New SystemAccess
          objHistory.Company_Code = rObjCFS.Company_Code
          objHistory.System_Code = rObjCFS.System_Code
          objHistory.User_ID_Value = rObjCFS.User_ID
          objHistory.Request_Type = GeneralManager.GetRequestDelete
          objHistory.Status_Value = rObjCFS.Status_User

          objMessage = SystemAccessManager.InsertHistory(objHistory, rObjCFS.Effective_Date, rObjCFS.Effective_Time)
        End If
        objSystemAccess.Employee_ID = rObjCFS.Employee_ID
        objSystemAccess.Employee_ID = rObjCFS.Employee_ID
        If rMassDisabled = True Then
          objSystemAccess.Request_Type = GeneralManager.GetRequestDisable
          objSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingEffectiveDate
        Else
          objSystemAccess.Request_Type = GeneralManager.GetRequestDelete
          objSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval
        End If
        objSystemAccess.Requested_Effective_Date = IIf(rObjCFS.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjCFS.Effective_Date & " " & rObjCFS.Effective_Time)

        objSystemAccess.Request_Remarks = rObjCFS.Request_Remarks
        SystemAccessManager.InsertRequest(objSystemAccess)
      End If

      '--- release lock
      'If (rObjCFS.Action = "UPDATE") Then
      objLocking = New Locking()
      objLocking.Company_Code = GeneralManager.GetCurrentCompanyCode
      objLocking.Section_ID = rObjCFS.Section_ID
      objLocking.Record_ID = rObjCFS.User_ID
      Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      'End If

      Return objMessage
    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function ReactivateUser(ByVal rObjCFS As CFS) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs user deletion.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      rObjCFS.Company_Code = GeneralManager.GetCurrentCompanyCode
      rObjCFS.LastUpdated_By = GeneralManager.GetCurrentUserID
      'Call CFSDB.ReactivateUser(rObjCFS, objMessage)
      rObjCFS.Status_User = "Active"
      rObjCFS.Action = "UPDATE"
      rObjCFS.Action = GeneralManager.GetRequestReactivate
      objMessage = CFSManager.InsertUpdateUser(rObjCFS)

      'Dim objHistory As SystemAccess = New SystemAccess
      'objHistory.Company_Code = rObjCFS.Company_Code
      'objHistory.System_Code = rObjCFS.System_Code
      'objHistory.User_ID_Value = rObjCFS.User_ID
      'objHistory.Request_Type = GeneralManager.GetRequestModify
      'objHistory.Status_Value = rObjCFS.Status_User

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

    dtsThis = CFSDB.GetUserListByReportingTo(rStrSystemCode, rStrRequesterID, objMessage)

    Return dtsThis

  End Function

  Public Shared Function TransferUser(ByVal rObjCFS As CFS) As MessageObject
    Dim objMessage As MessageObject = Nothing
    Dim objUser As CFS
    Try
      'Transfer CFS User

      Dim lstCFSUserRoleTemp As List(Of CFS) = New List(Of CFS)
      Dim lstCFSUserRole As List(Of CFS) = New List(Of CFS)
      lstCFSUserRole = CFSManager.GetUserRoles(rObjCFS.System_Code, "", rObjCFS.User_ID, objMessage)
      lstCFSUserRoleTemp = CFSManager.GetUserRoles(rObjCFS.System_Code, GeneralManager.GetTemporaryTable, rObjCFS.User_ID, objMessage)
      Dim objUserRole As CFS

      For i = 0 To lstCFSUserRole.Count - 1
        objUserRole = lstCFSUserRole(i)
        CFSDB.DeleteUserRole(objUserRole, objMessage)
      Next

      rObjCFS.Action = "UPDATE"
      objUser = CFSManager.GetUser(rObjCFS.System_Code, "", rObjCFS.User_ID, objMessage)
      If objUser Is Nothing Then
        rObjCFS.Action = "INSERT"
      Else
        If objUser.User_ID = "" Then
          rObjCFS.Action = "INSERT"
        End If
      End If
      rObjCFS.Source_Table_Type = ""
      CFSDB.InsertUpdateUser(rObjCFS, objMessage)
      If objMessage.MsgCode <> "" Then Return objMessage
      For i = 0 To lstCFSUserRoleTemp.Count - 1
        objUserRole = lstCFSUserRoleTemp(i)
        objUserRole.Source_Table_Type = ""
        CFSDB.InsertUserRole(objUserRole, objMessage)
      Next
      rObjCFS.Source_Table_Type = GeneralManager.GetTemporaryTable
      CFSDB.DeleteUser(rObjCFS, False, objMessage)
      objMessage = ApprovalManager.DeleteApproval(rObjCFS.System_Code, rObjCFS.User_ID)
      Return objMessage
    Catch ex As Exception
      Return objMessage
      Throw
    End Try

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

#End Region


#Region "Public Methods (Role)"
  Public Shared Function GetRoleGroupNameList(ByVal rStrSystemCode As String) As DataSet

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master list.                                               ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------

    Dim objMessage As MessageObject = Nothing
    Dim dtsThis As DataSet = Nothing

    objMessage = New MessageObject()

    dtsThis = CFSDB.GetRoleGroupNameList(rStrSystemCode, objMessage)

    Return dtsThis

  End Function

  Public Shared Function GetUserRoles(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByVal rObjMessage As MessageObject) As List(Of CFS)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master list.                                               ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------

    Dim lstCFS As List(Of CFS) = New List(Of CFS)
    lstCFS = CFSDB.GetUserRoles(rStrSystemCode, rStrSourceTableType, rStrUserID, rObjMessage)

    Return lstCFS

  End Function

  Public Shared Function GetUserRoleList(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String) As DataSet

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master list.                                               ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------

    Dim objMessage As MessageObject = Nothing
    Dim dtsThis As DataSet = Nothing

    objMessage = New MessageObject()

    dtsThis = CFSDB.GetUserRoleList(rStrSystemCode, rStrSourceTableType, rStrUserID, objMessage)

    Return dtsThis

  End Function

  Public Shared Function InsertUserRole(ByVal rObjCFS As CFS) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Server insertion/updating.                             ---
    '-----------------------------------------------------------------------------------------


    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      rObjCFS.Created_By = GeneralManager.GetCurrentUserID
      rObjCFS.LastUpdated_By = GeneralManager.GetCurrentUserID
      rObjCFS.LastUpdated_Date = Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)

      Dim objSystemAccess As SystemAccess
      Dim objCFSTemp As CFS
      Dim lstCFS As List(Of CFS) = New List(Of CFS)
      objSystemAccess = SystemAccessManager.GetServer(rObjCFS.System_Code, objMessage)

      objCFSTemp = GetUser(rObjCFS.System_Code, GeneralManager.GetTemporaryTable, rObjCFS.User_ID, objMessage)
      If objCFSTemp.User_ID = "" Then
        'InsertUpdateUser(rObjCFS)
      End If
      rObjCFS.Source_Table_Type = GeneralManager.GetTemporaryTable

      lstCFS = CFSManager.GetUserRoles(rObjCFS.System_Code, GeneralManager.GetTemporaryTable, rObjCFS.User_ID, objMessage)
      For i = 0 To lstCFS.Count - 1
        If lstCFS.Item(i).User_Role_Id = rObjCFS.User_Role_Id Then
          objMessage = New MessageObject
          objMessage.MsgCode = "DuplicationRecordLink"
          objMessage.MsgType = "W"
          Return objMessage
        End If
      Next

      Call CFSDB.InsertUserRole(rObjCFS, objMessage)


      Dim strEmpID As String
      Dim strUserID As String
      Dim strApprovalForm As String

      Dim objSystemUserManager As BaseUserManager = BaseUserManager.GetInstance(objSystemAccess)
      Dim objSystemUser As BaseUser = objSystemUserManager.GetSystemUser(GeneralManager.GetTemporaryTable, rObjCFS.User_ID, objMessage)
      If objSystemUser Is Nothing Then Return objMessage
      strEmpID = objSystemUser.Employee_ID
      strUserID = objSystemUser.User_ID
      strApprovalForm = objSystemUser.Approval_Form

      Dim objRequest As SystemAccess = Nothing
      'save approval form
      If strApprovalForm <> "" Then
        objRequest = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, strEmpID, "", "", objMessage)
        If objRequest IsNot Nothing Then ReportManager.SaveSystemApprovalForm(objSystemAccess, strApprovalForm, objRequest.Request_ID, strEmpID, strUserID)
      End If

      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function


  Public Shared Function DeleteUserRoles(ByVal rStrSystemCode As String, ByVal rStrUserID As String, ByVal rStrSourceTableType As String, ByRef rObjMessage As MessageObject) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs externalapp user role deletion.                         ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      Call CFSDB.DeleteUserRoles(GeneralManager.GetCurrentCompanyCode, rStrSystemCode, rStrUserID, rStrSourceTableType, rObjMessage)

      Return objMessage

    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function DeleteUserRole(ByVal rObjCFS As CFS) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Server insertion/updating.                             ---
    '-----------------------------------------------------------------------------------------


    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      rObjCFS.Created_By = GeneralManager.GetCurrentUserID
      rObjCFS.LastUpdated_By = GeneralManager.GetCurrentUserID
      rObjCFS.LastUpdated_Date = Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)

      Dim objSystemAccess As SystemAccess
      Dim objCFSTemp As CFS
      objSystemAccess = SystemAccessManager.GetServer(rObjCFS.System_Code, objMessage)
      objCFSTemp = GetUser(rObjCFS.System_Code, GeneralManager.GetTemporaryTable, rObjCFS.User_ID, objMessage)
      If objCFSTemp.User_ID = "" Then
        InsertUpdateUser(rObjCFS)
      End If
      rObjCFS.Source_Table_Type = GeneralManager.GetTemporaryTable

      Call CFSDB.DeleteUserRole(rObjCFS, objMessage)


      Dim strEmpID As String
      Dim strUserID As String
      Dim strApprovalForm As String

      Dim objSystemUserManager As BaseUserManager = BaseUserManager.GetInstance(objSystemAccess)
      Dim objSystemUser As BaseUser = objSystemUserManager.GetSystemUser(GeneralManager.GetTemporaryTable, rObjCFS.User_ID, objMessage)

      strEmpID = objSystemUser.Employee_ID
      strUserID = objSystemUser.User_ID
      strApprovalForm = objSystemUser.Approval_Form

      Dim objRequest As SystemAccess = Nothing
      'save approval form
      If strApprovalForm <> "" Then
        objRequest = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, strEmpID, "", "", objMessage)
        If objRequest IsNot Nothing Then ReportManager.SaveSystemApprovalForm(objSystemAccess, strApprovalForm, objRequest.Request_ID, strEmpID, strUserID)
      End If

      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

#End Region
End Class
