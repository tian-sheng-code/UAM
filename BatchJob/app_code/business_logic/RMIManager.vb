Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Data.SqlClient.SqlTransaction
Imports System.IO
Imports System.Text

Public Class RMIManager
#Region "Constructors"

  Private Sub New()
  End Sub

#End Region

#Region "Public Methods"

  Public Shared Function GetUsers(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByVal rStrUserName As String, ByVal rStrEmail As String, ByVal rStrDepartment As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of RMI)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Server browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim lstRMI As List(Of RMI) = New List(Of RMI)

    Try

      rObjMessage = New MessageObject()
      lstRMI = RMIDB.GetUsers(rStrSystemCode, rStrSourceTableType, rStrUserID, rStrUserName, rStrEmail, rStrDepartment, rStrStatus, rObjMessage, rStrSort)
      Return lstRMI

    Catch ex As Exception
      Return lstRMI
      Throw
    End Try

  End Function

  Public Shared Function GetUser(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject) As RMI

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a Server record.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objRMI As RMI = Nothing

    Try

      rObjMessage = New MessageObject()
      objRMI = RMIDB.GetUser(rStrSystemCode, rStrSourceTableType, rStrUserID, rObjMessage)
      Return objRMI

    Catch ex As Exception
      Return objRMI
      Throw
    End Try

  End Function

  Public Shared Function GetNewPassword() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a Server record.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim strPassword As New System.Text.StringBuilder()
    strPassword.Append(RandomString(4, True))
    strPassword.Append(RandomNumber(1000, 9999))
    strPassword.Append(RandomString(2, False))
    Return strPassword.ToString()

  End Function

  Private Shared Function RandomNumber(ByVal rIntMin As Integer, ByVal rIntMax As Integer) As Integer
    Dim objRandom As New Random()
    Return objRandom.Next(rIntMin, rIntMax)
  End Function 'RandomNumber 

  Private Shared Function RandomString(ByVal rIntLength As Integer, ByVal rBlnLoweCase As Boolean) As String
    Dim strNewPassword As New System.Text.StringBuilder()
    Dim objRandom As New Random()
    Dim ch As Char
    Dim i As Integer

    For i = 0 To rIntLength - 1
      ch = Convert.ToChar(Convert.ToInt32((26 * objRandom.NextDouble() + 65)))
      strNewPassword.Append(ch)
    Next i
    If rBlnLoweCase Then
      Return strNewPassword.ToString().ToLower()
    End If
    Return strNewPassword.ToString()
  End Function 'RandomString

  Public Shared Function InsertUpdateUser(ByVal rObjRMI As RMI) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Server insertion/updating.                             ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing
    Dim objApproval As Approval = Nothing
    Dim objRMILive As RMI = Nothing
    Dim objRMITemp As RMI = Nothing

    Dim objUser As User = Nothing
    Dim strApprovalRequest As String = ""
    Dim blnReactivateUser As Boolean = False
    Dim strEmailFrom As String = ""
    Dim strEmailRecepient As String = ""
    Dim strEmailSubject As String = ""
    Dim strEmailMessage As String = ""
    Try

      objMessage = New MessageObject()
      rObjRMI.Created_By = GeneralManager.GetCurrentUserID
      rObjRMI.LastModified_By = GeneralManager.GetCurrentUserID
      objUser = UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupLimitedAdmin, objMessage)
      If objUser IsNot Nothing Then
        If objUser.Group_Code <> "" Then
          rObjRMI.User_Account = 3
        End If
      End If
      Dim objSystemAccess As SystemAccess
      objSystemAccess = SystemAccessManager.GetServer(rObjRMI.System_Code, objMessage)

      If rObjRMI.Action = "INSERT" Then
        '--- create new password
        rObjRMI.Password = GetNewPassword()
      ElseIf rObjRMI.Action = GeneralManager.GetRequestReactivate Then
        blnReactivateUser = True
        rObjRMI.Action = "UPDATE"
      End If
    
      'Insert/Update to Temp Table
      If rObjRMI.Action = "INSERT" Then
        'INSERT
        strApprovalRequest = GeneralManager.GetRequestNew
        rObjRMI.Source_Table_Type = GeneralManager.GetTemporaryTable
        objRMITemp = GetUser(rObjRMI.System_Code, GeneralManager.GetTemporaryTable, rObjRMI.User_ID, objMessage)
        objRMILive = GetUser(rObjRMI.System_Code, "", rObjRMI.User_ID, objMessage)
        If objRMILive IsNot Nothing Then
          If objRMILive.User_ID <> "" Then
            objMessage.MsgCode = "DuplicationRecordUser"
            objMessage.MsgType = "W"
            Return objMessage
          End If
        End If
        If objRMITemp IsNot Nothing Then
          If objRMITemp.User_ID <> "" Then
            objMessage.MsgCode = "DuplicationRecordUser"
            objMessage.MsgType = "W"
            Return objMessage
          End If
        End If
      Else
        strApprovalRequest = GeneralManager.GetRequestModify
        'UPDATE
        If rObjRMI.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          'UPDATE, from TEMP screen
          rObjRMI.Action = "UPDATE"
          rObjRMI.Source_Table_Type = GeneralManager.GetTemporaryTable
        Else
          'UPDATE, from Actual screen
          objRMITemp = GetUser(rObjRMI.System_Code, GeneralManager.GetTemporaryTable, rObjRMI.User_ID, objMessage)
          If objRMITemp.User_ID <> "" Then
            'User is already on TEMP TABLE
            rObjRMI.Action = "UPDATE"
            rObjRMI.Source_Table_Type = GeneralManager.GetTemporaryTable
          Else
            rObjRMI.Action = "INSERT"
            objRMILive = GetUser(rObjRMI.System_Code, "", rObjRMI.User_ID, objMessage)
            If objRMILive IsNot Nothing Then
              rObjRMI.Password = objRMILive.Password
              rObjRMI.Created_By = objRMILive.Created_By
              rObjRMI.Creation_Date = objRMILive.Creation_Date
            End If
            rObjRMI.Source_Table_Type = GeneralManager.GetTemporaryTable
          End If
        End If
      End If

      If rObjRMI.Department.ToLower.Contains("ladmin") = True Then
        rObjRMI.User_Account = 1
        rObjRMI.Claim_Bill_Edit = 3
        rObjRMI.Claim_Bill_Verify = 3
      ElseIf rObjRMI.Department.ToLower.Contains("admin") = False And rObjRMI.Department.ToLower.Contains("ladmin") = False Then
        rObjRMI.User_Account = 3
      End If
      Call RMIDB.InsertUpdateUser(rObjRMI, objMessage)
      If objMessage.MsgCode <> "" Then Return objMessage
      Dim strRequestID As String = ""
      If rObjRMI.Action = "INSERT" And rObjRMI.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        objSystemAccess.Employee_ID = rObjRMI.Employee_ID
        objSystemAccess.Request_Type = strApprovalRequest
        If blnReactivateUser = True Then
          objSystemAccess.Request_Type = GeneralManager.GetRequestReactivate
        End If
        objSystemAccess.Requested_Effective_Date = IIf(rObjRMI.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjRMI.Effective_Date & " " & rObjRMI.Effective_Time)
        objSystemAccess.Request_Status = GeneralManager.GetStatusActive
        objSystemAccess.Request_Remarks = rObjRMI.Request_Remarks
        objMessage = SystemAccessManager.InsertRequest(objSystemAccess)
        strRequestID = objMessage.ReturnKey
      ElseIf rObjRMI.Action = "UPDATE" And rObjRMI.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        If rObjRMI.Request_ID = "" Then
          Dim objLastRequest As SystemAccess = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, rObjRMI.Employee_ID, objSystemAccess.Request_Type, objMessage)
          If objLastRequest IsNot Nothing Then rObjRMI.Request_ID = objLastRequest.Request_ID
        End If
        objSystemAccess.Request_ID = rObjRMI.Request_ID
        objSystemAccess.Requested_Effective_Date = rObjRMI.Effective_Date & " " & rObjRMI.Effective_Time
        objSystemAccess.Request_Remarks = rObjRMI.Request_Remarks
        SystemAccessManager.UpdateRequestEffectiveDate(objSystemAccess)
      End If

      If objMessage.MsgCode <> "" Then Return objMessage
      If objSystemAccess.ApprovalCondition_Code <> GeneralManager.GetConditionNoApproval Then
        'Approval Table
        objApproval = ApprovalManager.GetApprovalStatus(rObjRMI.System_Code, rObjRMI.User_ID, objMessage)
        If objApproval.User_ID = "" Or objApproval.Status = GeneralManager.GetApprovalStatusApprovedWithEffectiveDate Then
          objApproval = New Approval
          objApproval.Company_Code = objSystemAccess.Company_Code
          objApproval.User_ID = rObjRMI.User_ID
          objApproval.User_Name = rObjRMI.User_Name
          objApproval.System_Code = objSystemAccess.System_Code
          objApproval.Request_Type = strApprovalRequest
          objApproval.Status = GeneralManager.GetApprovalStatusInactive
          If blnReactivateUser = True Then
            objApproval.Request_Type = GeneralManager.GetRequestReactivate
          End If

          objMessage = ApprovalManager.InsertApproval(objApproval)
        ElseIf objApproval.Status = GeneralManager.GetApprovalStatusRejected Then
          objMessage = ApprovalManager.InsertHistoryApproval(objApproval.Unikey, rObjRMI.Effective_Date, rObjRMI.Effective_Time, rObjRMI.Request_ID)
          'objMessage = DeleteUser(rObjExternal, False)
          objApproval.Unikey = 0
          objApproval.Status = GeneralManager.GetApprovalStatusInactive
          objMessage = ApprovalManager.InsertApproval(objApproval)
        End If

      ElseIf objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval And rObjRMI.Action = "INSERT" Then

        Dim objHistory As SystemAccess = New SystemAccess
        objHistory.Company_Code = rObjRMI.Company_Code
        objHistory.System_Code = rObjRMI.System_Code
        objHistory.User_ID_Value = rObjRMI.User_ID
        If strApprovalRequest = GeneralManager.GetRequestNew Then
          objHistory.Request_Type = GeneralManager.GetRequestNew

        ElseIf blnReactivateUser = True Then
          objHistory.Request_Type = GeneralManager.GetRequestReactivate
        Else
          objHistory.Request_Type = GeneralManager.GetRequestModify
        End If
        objHistory.Request_ID = strRequestID
        objHistory.Status_Value = rObjRMI.Status_User

        objMessage = SystemAccessManager.InsertHistory(objHistory, rObjRMI.Effective_Date, rObjRMI.Effective_Time)

      End If



      '--- release lock
      If (rObjRMI.Action = "UPDATE") Then
        objLocking = New Locking()
        objLocking.Company_Code = GeneralManager.GetCurrentCompanyCode
        objLocking.Section_ID = rObjRMI.Section_ID
        objLocking.Record_ID = rObjRMI.User_ID
        Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      End If

      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function SubmitUser(ByVal rObjRMI As RMI) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Server insertion/updating.                             ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing
    Dim objApproval As Approval = Nothing
    Dim objRMITemp As RMI = Nothing
    Dim objRMILive As RMI = Nothing
    Dim objUser As User = Nothing
    Dim strApprovalRequest As String = ""
    Dim strEmailFrom As String = ""
    Dim strEmailRecepient As String = ""
    Dim strEmailSubject As String = ""
    Dim strEmailMessage As String = ""
    Dim strEmailCC As String = ""

    Try

      objMessage = New MessageObject()
      rObjRMI.Created_By = GeneralManager.GetCurrentUserID
      rObjRMI.LastModified_By = GeneralManager.GetCurrentUserID
      objUser = UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupLimitedAdmin, objMessage)
      If objUser IsNot Nothing Then
        If objUser.Group_Code <> "" Then
          rObjRMI.User_Account = 3
        End If
      End If
      Dim objSystemAccess As SystemAccess
      objSystemAccess = SystemAccessManager.GetServer(rObjRMI.System_Code, objMessage)

      If rObjRMI.Action = "UPDATE" Then
        strApprovalRequest = GeneralManager.GetRequestModify
      Else
        strApprovalRequest = GeneralManager.GetRequestNew
      End If
      'UPDATE 
      If rObjRMI.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        'UPDATE, from TEMP screen
        rObjRMI.Action = "UPDATE"
        rObjRMI.Source_Table_Type = GeneralManager.GetTemporaryTable
      Else
        'UPDATE , from Actual screen
        objRMITemp = GetUser(rObjRMI.System_Code, GeneralManager.GetTemporaryTable, rObjRMI.User_ID, objMessage)
        If objRMITemp.User_ID <> "" Then
          'User is already on TEMP TABLE
          rObjRMI.Action = "UPDATE"
          rObjRMI.Source_Table_Type = GeneralManager.GetTemporaryTable
        Else
          rObjRMI.Action = "INSERT"
          objRMILive = GetUser(rObjRMI.System_Code, "", rObjRMI.User_ID, objMessage)
          If objRMILive IsNot Nothing Then
            rObjRMI.Password = objRMILive.Password
            rObjRMI.Created_By = objRMILive.Created_By
            rObjRMI.Creation_Date = objRMILive.Creation_Date
          End If
          rObjRMI.Source_Table_Type = GeneralManager.GetTemporaryTable
        End If
      End If
     
      Call RMIDB.InsertUpdateUser(rObjRMI, objMessage)

      'Approval Table
      objApproval = ApprovalManager.GetApprovalStatus(rObjRMI.System_Code, rObjRMI.User_ID, objMessage)
      If objApproval.User_ID = "" Then
        objApproval = New Approval
        objApproval.Company_Code = objSystemAccess.Company_Code
        objApproval.User_ID = rObjRMI.User_ID
        objApproval.User_Name = rObjRMI.User_Name
        objApproval.System_Code = objSystemAccess.System_Code
        objApproval.Request_Type = strApprovalRequest
        objApproval.Status = GeneralManager.GetApprovalStatusPending

        objMessage = ApprovalManager.InsertApproval(objApproval)
      Else
        If objApproval.Status = GeneralManager.GetApprovalStatusRejected Then
          objMessage = ApprovalManager.InsertHistoryApproval(objApproval.Unikey, rObjRMI.Effective_Date, rObjRMI.Effective_Time, rObjRMI.Request_ID)
          'objMessage = DeleteUser(rObjExternal, False)
          objApproval.Unikey = 0
          objApproval.Status = GeneralManager.GetApprovalStatusPending
          objMessage = ApprovalManager.InsertApproval(objApproval)
        Else
          objMessage = ApprovalManager.UpdateApproval(objApproval.Unikey, "", GeneralManager.GetApprovalStatusPending)
        End If
      End If

      If rObjRMI.Action = "INSERT" And rObjRMI.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        objSystemAccess.Employee_ID = rObjRMI.Employee_ID
        objSystemAccess.Request_Type = strApprovalRequest
        objSystemAccess.Requested_Effective_Date = IIf(rObjRMI.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjRMI.Effective_Date & " " & rObjRMI.Effective_Time)
        objSystemAccess.Request_Status = GeneralManager.GetStatusActive
        objSystemAccess.Request_Remarks = rObjRMI.Request_Remarks
        SystemAccessManager.InsertRequest(objSystemAccess)
      ElseIf rObjRMI.Action = "UPDATE" And rObjRMI.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        If rObjRMI.Request_ID = "" Then
          Dim objLastRequest As SystemAccess = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, rObjRMI.Employee_ID, objSystemAccess.Request_Type, objMessage)
          If objLastRequest IsNot Nothing Then rObjRMI.Request_ID = objLastRequest.Request_ID
        End If
        objSystemAccess.Request_ID = rObjRMI.Request_ID
        objSystemAccess.Requested_Effective_Date = rObjRMI.Effective_Date & " " & rObjRMI.Effective_Time
        objSystemAccess.Request_Remarks = rObjRMI.Request_Remarks
        SystemAccessManager.UpdateRequestEffectiveDate(objSystemAccess)
      End If
      '--- release lock
      'If (rObjRMI.Action = "UPDATE") Then
      objLocking = New Locking()
      objLocking.Company_Code = GeneralManager.GetCurrentCompanyCode
      objLocking.Section_ID = rObjRMI.Section_ID
      objLocking.Record_ID = rObjRMI.User_ID
      Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      'End If

      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function AcknowledgeUser(ByVal rObjRMI As RMI) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Server insertion/updating.                             ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing
    Dim objApproval As Approval = Nothing
    Dim objRMI As RMI = Nothing
    Dim objRMITemp As RMI = Nothing

    Dim objUser As User = Nothing
    Dim strApprovalRequest As String = ""
    Dim strEmailFrom As String = ""
    Dim strEmailRecepient As String = ""
    Dim strEmailSubject As String = ""
    Dim strEmailMessage As String = ""

    Dim blnCopyCompany As Boolean = False
    Try

      objMessage = New MessageObject()
      rObjRMI.Created_By = GeneralManager.GetCurrentUserID
      rObjRMI.LastModified_By = GeneralManager.GetCurrentUserID
      Dim objSystemAccess As SystemAccess
      objSystemAccess = SystemAccessManager.GetServer(rObjRMI.System_Code, objMessage)

      objApproval = ApprovalManager.GetApprovalStatus(rObjRMI.System_Code, rObjRMI.User_ID, objMessage)

      objMessage = ApprovalManager.InsertHistoryApproval(objApproval.Unikey, rObjRMI.Effective_Date, rObjRMI.Effective_Time, rObjRMI.Request_ID)
      'objMessage = DeleteUser(rObjRMI, False)
      objApproval.Unikey = 0
      objApproval.Status = GeneralManager.GetApprovalStatusInactive
      objMessage = ApprovalManager.InsertApproval(objApproval)

      Return objMessage

    Catch ex As SqlException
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
    Dim objRMI As RMI = Nothing

    Try

      rObjMessage = New MessageObject()
      objRMI = RMIDB.GetUser(rStrSystemCode, rStrSourceTableType, rStrUserID, rObjMessage)

      '--- create new password
      objRMI.Password = GetNewPassword()

      '--- Update User password
      objRMI.LastModified_By = GeneralManager.GetCurrentUserID

      Call RMIDB.UpdateUserPassword(objRMI, rObjMessage)
      If rBlnSendEmail = True Then

        Dim objHistory As SystemAccess = New SystemAccess
        objHistory.Company_Code = GeneralManager.GetCurrentCompanyCode
        objHistory.System_Code = objRMI.System_Code
        objHistory.User_ID_Value = objRMI.User_ID
        objHistory.Request_Type = GeneralManager.GetRequestResetPassword
        objHistory.Status_Value = objRMI.Status_User

        rObjMessage = SystemAccessManager.InsertHistory(objHistory, "", "")

        '--- Email password to user
        '--- Get the from
        strEmailFrom = GeneralManager.GetEmailAddress
        '--- Get the recepient
        strEmailRecepient = objRMI.Email
        '--- Get the subject
        strEmailSubject = My.Resources.Message_EmailResetPasswordSubjectApp
        '--- Get the content of the Email template.
        strEmailMessage = My.Resources.Message_EmailResetPasswordMessageApp


        'Replace the following with actual values
        strEmailSubject = strEmailSubject.Replace("<App>", objRMI.System_Description)
        strEmailMessage = strEmailMessage.Replace("<UserID>", objRMI.User_ID)
        strEmailMessage = strEmailMessage.Replace("<UserName>", objRMI.User_Name)
        strEmailMessage = strEmailMessage.Replace("<Password>", objRMI.Password)


        GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", "", strEmailSubject, strEmailMessage)
        '--- end of Email password to user
      End If
      Return objRMI.Password

    Catch ex As Exception
      Return objRMI.Password
      Throw
    End Try

  End Function

  Public Shared Function DeleteUser(ByVal rObjRMI As RMI, ByVal rMassDisabled As Boolean) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs user deletion.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing
    Dim objRMITemp As RMI = Nothing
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
      objRMITemp = GetUser(rObjRMI.System_Code, "", rObjRMI.User_ID, objMessage)
      objSystemAccess = SystemAccessManager.GetServer(rObjRMI.System_Code, objMessage)

      rObjRMI.Created_By = GeneralManager.GetCurrentUserID
      rObjRMI.LastModified_By = GeneralManager.GetCurrentUserID
      If objRMITemp IsNot Nothing Then
        rObjRMI.Password = objRMITemp.Password
        rObjRMI.Created_By = objRMITemp.Created_By
        rObjRMI.Creation_Date = objRMITemp.Creation_Date
      End If

      rObjRMI.Status_User = GeneralManager.GetStatusInactive
      Call RMIDB.DeleteUser(rObjRMI, rMassDisabled, objMessage)
      If rObjRMI.Source_Table_Type = GeneralManager.GetTemporaryTable Then

        ApprovalManager.DeleteApproval(rObjRMI.System_Code, rObjRMI.User_ID)

        Dim objLastRequest As SystemAccess = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, rObjRMI.Employee_ID, "", objMessage)
        objLastRequest.Request_Status = GeneralManager.GetStatusInactive
        SystemAccessManager.UpdateRequestStatus(objLastRequest)
      Else
        If objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval And rMassDisabled = False Then

          Dim objHistory As SystemAccess = New SystemAccess
          objHistory.Company_Code = rObjRMI.Company_Code
          objHistory.System_Code = rObjRMI.System_Code
          objHistory.User_ID_Value = rObjRMI.User_ID
          objHistory.Request_Type = GeneralManager.GetRequestDelete
          objHistory.Status_Value = rObjRMI.Status_User

          objMessage = SystemAccessManager.InsertHistory(objHistory, rObjRMI.Effective_Date, rObjRMI.Effective_Time)

        End If
        objSystemAccess.Employee_ID = rObjRMI.Employee_ID
        If rMassDisabled = True Then
          objSystemAccess.Request_Type = GeneralManager.GetRequestDisable
        Else
          objSystemAccess.Request_Type = GeneralManager.GetRequestDelete
        End If
        objSystemAccess.Requested_Effective_Date = IIf(rObjRMI.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjRMI.Effective_Date & " " & rObjRMI.Effective_Time)
        objSystemAccess.Request_Status = GeneralManager.GetStatusActive
        objSystemAccess.Request_Remarks = rObjRMI.Request_Remarks
        SystemAccessManager.InsertRequest(objSystemAccess)
      End If
      '--- release lock
      'If (rObjRMI.Action = "UPDATE") Then
      objLocking = New Locking()
      objLocking.Company_Code = GeneralManager.GetCurrentCompanyCode
      objLocking.Section_ID = rObjRMI.Section_ID
      objLocking.Record_ID = rObjRMI.User_ID
      Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      'End If

      Return objMessage
    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function ReactivateUser(ByVal rObjRMI As RMI) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs user deletion.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      rObjRMI.Status_User = GeneralManager.GetStatusActive
      rObjRMI.Company_Code = GeneralManager.GetCurrentCompanyCode
      rObjRMI.Action = GeneralManager.GetRequestReactivate
      'rObjRMI.Action = "UPDATE"
      'Call RMIDB.UpdateUserStatus(rObjRMI, objMessage)
      objMessage = RMIManager.InsertUpdateUser(rObjRMI)
      'Dim objHistory As SystemAccess = New SystemAccess
      'objHistory.Company_Code = rObjRMI.Company_Code
      'objHistory.System_Code = rObjRMI.System_Code
      'objHistory.User_ID_Value = rObjRMI.User_ID
      'objHistory.Request_Type = GeneralManager.GetRequestModify
      'objHistory.Status_Value = rObjRMI.Status_User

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

    dtsThis = RMIDB.GetUserListByReportingTo(rStrSystemCode, rStrRequesterID, objMessage)

    Return dtsThis

  End Function

  Public Shared Function TransferUser(ByVal rObjRMI As RMI) As MessageObject
    Dim objMessage As MessageObject = Nothing
    Dim objUser As RMI
    Try
      'Transfer RMI User
      rObjRMI.Action = "UPDATE"
      objUser = RMIManager.GetUser(rObjRMI.System_Code, "", rObjRMI.User_ID, objMessage)
      If objUser Is Nothing Then
        rObjRMI.Action = "INSERT"
      Else
        If objUser.User_ID = "" Then
          rObjRMI.Action = "INSERT"
        End If
      End If
      rObjRMI.Source_Table_Type = ""
      RMIDB.InsertUpdateUser(rObjRMI, objMessage)
      rObjRMI.Source_Table_Type = GeneralManager.GetTemporaryTable
      RMIDB.DeleteUser(rObjRMI, False, objMessage)
      objMessage = ApprovalManager.DeleteApproval(rObjRMI.System_Code, rObjRMI.User_ID)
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

  Public Shared Function GetAccessType(ByVal rStrSystemCode As String) As DataSet

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master list.                                               ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------

    Dim objSystemAccess As SystemAccess
    Dim objMessage As MessageObject = Nothing

    objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, objMessage)
    Dim strCacheList As String = objSystemAccess.System_Description & " " & "ACCESSTYPE"

    Dim dtsThis As DataSet = Nothing

    objMessage = New MessageObject()

    If (HttpContext.Current.Cache(strCacheList) IsNot Nothing) Then
      Return CType(HttpContext.Current.Cache(strCacheList), DataSet)
    Else
      dtsThis = RMIDB.GetAccessType(rStrSystemCode, objMessage)
      HttpContext.Current.Cache.Insert(strCacheList, dtsThis, Nothing, DateTime.Now.AddMinutes(GeneralManager.GetDropDownTimeSpanMinuteConfig), TimeSpan.Zero)
      Return dtsThis
    End If

  End Function
#End Region
End Class
