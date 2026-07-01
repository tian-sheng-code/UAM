Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Data.SqlClient.SqlTransaction
Imports System.IO
Imports System.Text
Imports System.Security.Cryptography

Public Class CLSManager

#Region "Constructors"

  Private Sub New()
  End Sub

#End Region

#Region "Public Methods"

  Public Shared Function GetUsers(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByVal rStrUserName As String, ByVal rStrEmail As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of CLS)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Server browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim lstCLS As List(Of CLS) = New List(Of CLS)

    Try

      rObjMessage = New MessageObject()
      lstCLS = CLSDB.GetUsers(rStrSystemCode, rStrSourceTableType, rStrUserID, rStrUserName, rStrEmail, rStrStatus, rObjMessage, rStrSort)
      Return lstCLS

    Catch ex As Exception
      Return lstCLS
      Throw
    End Try

  End Function

  Public Shared Function GetUser(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject) As CLS

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a Server record.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objCLS As CLS = Nothing

    Try

      rObjMessage = New MessageObject()
      objCLS = CLSDB.GetUser(rStrSystemCode, rStrSourceTableType, rStrUserID, rObjMessage)
      Return objCLS

    Catch ex As Exception
      Return objCLS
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

  Public Shared Function InsertUpdateUser(ByVal rObjCLS As CLS) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Server insertion/updating.                             ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing
    Dim objApproval As Approval = Nothing
    Dim objCLSLive As CLS = Nothing
    Dim objCLSTemp As CLS = Nothing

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
      rObjCLS.Created_By = GeneralManager.GetCurrentUserID
      rObjCLS.LastModified_By = GeneralManager.GetCurrentUserID
      Dim objSystemAccess As SystemAccess
      objSystemAccess = SystemAccessManager.GetServer(rObjCLS.System_Code, objMessage)

      '--- create new password
      If rObjCLS.Action = "INSERT" Then
        intNumber = rdmClass.Next(1000, 9999)
        rObjCLS.Password = EncryptPassword(Trim(intNumber.ToString))
      ElseIf rObjCLS.Action = GeneralManager.GetRequestReactivate Then
        blnReactivateUser = True
        rObjCLS.Action = "UPDATE"
      End If
     ' Insert/Update to Temp Table
      If rObjCLS.Action = "INSERT" Then
        'INSERT 
        strApprovalRequest = GeneralManager.GetRequestNew
        rObjCLS.Source_Table_Type = GeneralManager.GetTemporaryTable
        objCLSTemp = GetUser(rObjCLS.System_Code, GeneralManager.GetTemporaryTable, rObjCLS.User_ID, objMessage)
        objCLSLive = GetUser(rObjCLS.System_Code, "", rObjCLS.User_ID, objMessage)
        If objCLSLive IsNot Nothing Then
          If objCLSLive.User_ID <> "" Then
            objMessage.MsgCode = "DuplicationRecordUser"
            objMessage.MsgType = "W"
            Return objMessage
          End If
        End If
        If objCLSTemp IsNot Nothing Then
          If objCLSTemp.User_ID <> "" Then
            objMessage.MsgCode = "DuplicationRecordUser"
            objMessage.MsgType = "W"
            Return objMessage
          End If
        End If
      Else
        strApprovalRequest = GeneralManager.GetRequestModify
        'UPDATE
        If rObjCLS.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          'UPDATE, from TEMP screen
          rObjCLS.Action = "UPDATE"
          rObjCLS.Source_Table_Type = GeneralManager.GetTemporaryTable
        Else
          'UPDATE, from Actual screen
          objCLSTemp = GetUser(rObjCLS.System_Code, GeneralManager.GetTemporaryTable, rObjCLS.User_ID, objMessage)
          If objCLSTemp.User_ID <> "" Then
            'User is already on TEMP TABLE
            rObjCLS.Action = "UPDATE"
            rObjCLS.Source_Table_Type = GeneralManager.GetTemporaryTable
          Else
            rObjCLS.Action = "INSERT"
            objCLSLive = GetUser(rObjCLS.System_Code, "", rObjCLS.User_ID, objMessage)
            If objCLSLive IsNot Nothing Then
              rObjCLS.Password = objCLSLive.Password
              rObjCLS.Created_By = objCLSLive.Created_By
              rObjCLS.Creation_Date = objCLSLive.Creation_Date
            End If
            rObjCLS.Source_Table_Type = GeneralManager.GetTemporaryTable
            blnCopyCompany = True
          End If
        End If
      End If
      
      Call CLSDB.InsertUpdateUser(rObjCLS, objMessage)
      If objMessage.MsgCode <> "" Then Return objMessage
      Dim strRequestID As String = ""
      If rObjCLS.Action = "INSERT" And rObjCLS.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        objSystemAccess.Employee_ID = rObjCLS.Employee_ID
        objSystemAccess.Request_Type = strApprovalRequest
        If blnReactivateUser = True Then
          objSystemAccess.Request_Type = GeneralManager.GetRequestReactivate
        End If
        objSystemAccess.Requested_Effective_Date = IIf(rObjCLS.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjCLS.Effective_Date & " " & rObjCLS.Effective_Time)
        objSystemAccess.Request_Status = GeneralManager.GetStatusActive
        objSystemAccess.Request_Remarks = rObjCLS.Request_Remarks
        objMessage = SystemAccessManager.InsertRequest(objSystemAccess)
        strRequestID = objMessage.ReturnKey
      ElseIf rObjCLS.Action = "UPDATE" And rObjCLS.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        If rObjCLS.Request_ID = "" Then
          Dim objLastRequest As SystemAccess = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, rObjCLS.Employee_ID, objSystemAccess.Request_Type, objMessage)
          If objLastRequest IsNot Nothing Then rObjCLS.Request_ID = objLastRequest.Request_ID
        End If
        objSystemAccess.Request_ID = rObjCLS.Request_ID
        objSystemAccess.Requested_Effective_Date = rObjCLS.Effective_Date & " " & rObjCLS.Effective_Time
        objSystemAccess.Request_Remarks = rObjCLS.Request_Remarks
        SystemAccessManager.UpdateRequestEffectiveDate(objSystemAccess)
      End If

      If objMessage.MsgCode <> "" Then Return objMessage
      If blnCopyCompany = True Then
        Dim lstCompany As List(Of CLS) = New List(Of CLS)
        Dim objCompany As CLS = Nothing
        lstCompany = CLSManager.GetGroupLinkCompUsers(rObjCLS.System_Code, GeneralManager.GetTemporaryTable, rObjCLS.User_ID, objMessage)
        For Each objCompany In lstCompany
          objCompany.Source_Table_Type = GeneralManager.GetTemporaryTable
          objMessage = CLSManager.DeleteUserGroupLinkComp(objCompany)
        Next
        lstCompany = CLSManager.GetGroupLinkCompUsers(rObjCLS.System_Code, "", rObjCLS.User_ID, objMessage)
        For Each objCompany In lstCompany
          objCompany.Source_Table_Type = GeneralManager.GetTemporaryTable
          objMessage = CLSManager.InsertUserGroupLinkComp(objCompany)
        Next
      End If

      If objSystemAccess.ApprovalCondition_Code <> GeneralManager.GetConditionNoApproval Then
        'Approval Table
        objApproval = ApprovalManager.GetApprovalStatus(rObjCLS.System_Code, rObjCLS.User_ID, objMessage)
        If objApproval.User_ID = "" Or objApproval.Status = GeneralManager.GetApprovalStatusApprovedWithEffectiveDate Then
          objApproval = New Approval
          objApproval.Company_Code = objSystemAccess.Company_Code
          objApproval.User_ID = rObjCLS.User_ID
          objApproval.User_Name = rObjCLS.User_Name
          objApproval.System_Code = objSystemAccess.System_Code
          objApproval.Request_Type = strApprovalRequest
          If blnReactivateUser = True Then
            objApproval.Request_Type = GeneralManager.GetRequestReactivate
          End If
          objApproval.Status = GeneralManager.GetApprovalStatusInactive

          objMessage = ApprovalManager.InsertApproval(objApproval)
        ElseIf objApproval.Status = GeneralManager.GetApprovalStatusRejected Then
          objMessage = ApprovalManager.InsertHistoryApproval(objApproval.Unikey, rObjCLS.Effective_Date, rObjCLS.Effective_Time, rObjCLS.Request_ID)
          'objMessage = DeleteUser(rObjExternal, False)
          objApproval.Unikey = 0
          objApproval.Status = GeneralManager.GetApprovalStatusInactive
          objMessage = ApprovalManager.InsertApproval(objApproval)
        End If
      End If
      If objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval And rObjCLS.Action = "INSERT" Then
        Dim objHistory As SystemAccess = New SystemAccess
        objHistory.Company_Code = rObjCLS.Company_Code
        objHistory.System_Code = rObjCLS.System_Code
        objHistory.User_ID_Value = rObjCLS.User_ID
        If strApprovalRequest = GeneralManager.GetRequestNew Then
          objHistory.Request_Type = GeneralManager.GetRequestNew
        ElseIf blnReactivateUser = True Then
          objHistory.Request_Type = GeneralManager.GetRequestReactivate
        Else
          objHistory.Request_Type = GeneralManager.GetRequestModify
        End If
        objHistory.Request_ID = strRequestID
        objHistory.Status_Value = rObjCLS.Status_User

        objMessage = SystemAccessManager.InsertHistory(objHistory, rObjCLS.Effective_Date, rObjCLS.Effective_Time)
      End If



      '--- release lock
      If (rObjCLS.Action = "UPDATE") Then
        objLocking = New Locking()
        objLocking.Company_Code = GeneralManager.GetCurrentCompanyCode
        objLocking.Section_ID = rObjCLS.Section_ID
        objLocking.Record_ID = rObjCLS.User_ID
        Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      End If

      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function SubmitUser(ByVal rObjCLS As CLS) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Server insertion/updating.                             ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing
    Dim objApproval As Approval = Nothing
    Dim objCLSTemp As CLS = Nothing
    Dim objCLSLive As CLS = Nothing
    Dim objUser As User = Nothing
    Dim strApprovalRequest As String = ""
    Dim strEmailFrom As String = ""
    Dim strEmailRecepient As String = ""
    Dim strEmailSubject As String = ""
    Dim strEmailMessage As String = ""
    Dim strEmailCC As String = ""

    Dim blnCopyCompany As Boolean = False
    Try

      objMessage = New MessageObject()
      rObjCLS.Created_By = GeneralManager.GetCurrentUserID
      rObjCLS.LastModified_By = GeneralManager.GetCurrentUserID
      Dim objSystemAccess As SystemAccess
      objSystemAccess = SystemAccessManager.GetServer(rObjCLS.System_Code, objMessage)

      If rObjCLS.Action = "UPDATE" Then
        strApprovalRequest = GeneralManager.GetRequestModify
      Else
        strApprovalRequest = GeneralManager.GetRequestNew
      End If
      'UPDATE
      If rObjCLS.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        'UPDATE with approval, from TEMP screen
        rObjCLS.Action = "UPDATE"
        rObjCLS.Source_Table_Type = GeneralManager.GetTemporaryTable
      Else
        'UPDATE with Approval, from Actual screen
        objCLSTemp = GetUser(rObjCLS.System_Code, GeneralManager.GetTemporaryTable, rObjCLS.User_ID, objMessage)
        If objCLSTemp.User_ID <> "" Then
          'User is already on TEMP TABLE
          rObjCLS.Action = "UPDATE"
          rObjCLS.Source_Table_Type = GeneralManager.GetTemporaryTable
        Else
          rObjCLS.Action = "INSERT"
          objCLSLive = GetUser(rObjCLS.System_Code, "", rObjCLS.User_ID, objMessage)
          If objCLSLive IsNot Nothing Then
            rObjCLS.Password = objCLSLive.Password
            rObjCLS.Created_By = objCLSLive.Created_By
            rObjCLS.Creation_Date = objCLSLive.Creation_Date
          End If
          rObjCLS.Source_Table_Type = GeneralManager.GetTemporaryTable
          blnCopyCompany = True
        End If
       
      End If
     
      Call CLSDB.InsertUpdateUser(rObjCLS, objMessage)
      If blnCopyCompany = True Then
        Dim lstCompany As List(Of CLS) = New List(Of CLS)
        Dim objCompany As CLS = Nothing
        lstCompany = CLSManager.GetGroupLinkCompUsers(rObjCLS.System_Code, GeneralManager.GetTemporaryTable, rObjCLS.User_ID, objMessage)
        For Each objCompany In lstCompany
          objCompany.Source_Table_Type = GeneralManager.GetTemporaryTable
          objMessage = CLSManager.DeleteUserGroupLinkComp(objCompany)
        Next
        lstCompany = CLSManager.GetGroupLinkCompUsers(rObjCLS.System_Code, "", rObjCLS.User_ID, objMessage)
        For Each objCompany In lstCompany
          objCompany.Source_Table_Type = GeneralManager.GetTemporaryTable
          objMessage = CLSManager.InsertUserGroupLinkComp(objCompany)
        Next
      End If

      'Approval Table
      objApproval = ApprovalManager.GetApprovalStatus(rObjCLS.System_Code, rObjCLS.User_ID, objMessage)
      If objApproval.User_ID = "" Then
        objApproval = New Approval
        objApproval.Company_Code = objSystemAccess.Company_Code
        objApproval.User_ID = rObjCLS.User_ID
        objApproval.User_Name = rObjCLS.User_Name
        objApproval.System_Code = objSystemAccess.System_Code
        objApproval.Request_Type = strApprovalRequest
        objApproval.Status = GeneralManager.GetApprovalStatusPending

        objMessage = ApprovalManager.InsertApproval(objApproval)
      Else
        If objApproval.Status = GeneralManager.GetApprovalStatusRejected Then
          objMessage = ApprovalManager.InsertHistoryApproval(objApproval.Unikey, rObjCLS.Effective_Date, rObjCLS.Effective_Time, rObjCLS.Request_ID)
          'objMessage = DeleteUser(rObjExternal, False)
          objApproval.Unikey = 0
          objApproval.Status = GeneralManager.GetApprovalStatusPending
          objMessage = ApprovalManager.InsertApproval(objApproval)
        Else
          objMessage = ApprovalManager.UpdateApproval(objApproval.Unikey, "", GeneralManager.GetApprovalStatusPending)
        End If
      End If

      objApproval = ApprovalManager.GetApproval(objApproval.Unikey, objMessage)


      If objMessage.MsgCode = "" Then
        If rObjCLS.Action = "INSERT" And rObjCLS.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          objSystemAccess.Employee_ID = rObjCLS.Employee_ID
          objSystemAccess.Request_Type = strApprovalRequest
          objSystemAccess.Requested_Effective_Date = IIf(rObjCLS.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjCLS.Effective_Date & " " & rObjCLS.Effective_Time)
          objSystemAccess.Request_Status = GeneralManager.GetStatusActive
          objSystemAccess.Request_Remarks = rObjCLS.Request_Remarks
          SystemAccessManager.InsertRequest(objSystemAccess)
        ElseIf rObjCLS.Action = "UPDATE" And rObjCLS.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          If rObjCLS.Request_ID = "" Then
            Dim objLastRequest As SystemAccess = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, rObjCLS.Employee_ID, objSystemAccess.Request_Type, objMessage)
            If objLastRequest IsNot Nothing Then rObjCLS.Request_ID = objLastRequest.Request_ID
          End If
          objSystemAccess.Request_ID = rObjCLS.Request_ID
          objSystemAccess.Requested_Effective_Date = rObjCLS.Effective_Date & " " & rObjCLS.Effective_Time
          objSystemAccess.Request_Remarks = rObjCLS.Request_Remarks
          SystemAccessManager.UpdateRequestEffectiveDate(objSystemAccess)
        End If
      End If


      '--- release lock
      'If (rObjCLS.Action = "UPDATE") Then
      objLocking = New Locking()
      objLocking.Company_Code = GeneralManager.GetCurrentCompanyCode
      objLocking.Section_ID = rObjCLS.Section_ID
      objLocking.Record_ID = rObjCLS.User_ID
      Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      'End If

      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function AcknowledgeUser(ByVal rObjCLS As CLS) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Server insertion/updating.                             ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing
    Dim objApproval As Approval = Nothing
    Dim objCLS As CLS = Nothing
    Dim objCLSTemp As CLS = Nothing

    Dim objUser As User = Nothing
    Dim strApprovalRequest As String = ""
    Dim strEmailFrom As String = ""
    Dim strEmailRecepient As String = ""
    Dim strEmailSubject As String = ""
    Dim strEmailMessage As String = ""

    Dim blnCopyCompany As Boolean = False
    Try

      objMessage = New MessageObject()
      rObjCLS.Created_By = GeneralManager.GetCurrentUserID
      rObjCLS.LastModified_By = GeneralManager.GetCurrentUserID
      Dim objSystemAccess As SystemAccess
      objSystemAccess = SystemAccessManager.GetServer(rObjCLS.System_Code, objMessage)

      objApproval = ApprovalManager.GetApprovalStatus(rObjCLS.System_Code, rObjCLS.User_ID, objMessage)

      objMessage = ApprovalManager.InsertHistoryApproval(objApproval.Unikey, rObjCLS.Effective_Date, rObjCLS.Effective_Time, rObjCLS.Request_ID)
      'objMessage = DeleteUser(rObjCLS, False)
      objApproval.Unikey = 0
      objApproval.Status = GeneralManager.GetApprovalStatusInactive
      objMessage = ApprovalManager.InsertApproval(objApproval)

      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function ResetUserPassword(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject, ByVal rStrSendEmail As String) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section reset password.                                                  ---
    '-----------------------------------------------------------------------------------------

    Dim strEmailFrom As String = ""
    Dim strEmailRecepient As String = ""
    Dim strEmailSubject As String = ""
    Dim strEmailMessage As String = ""
    Dim intPasswordLength As Integer = GeneralManager.GetPasswordLength
    Dim objCLS As CLS = Nothing
    Dim rdmClass As New Random()
    Dim intNumber As Integer

    Try

      rObjMessage = New MessageObject()
      objCLS = CLSDB.GetUser(rStrSystemCode, rStrSourceTableType, rStrUserID, rObjMessage)

      '--- create new password
      intNumber = rdmClass.Next(1000, 9999)
      objCLS.Password = EncryptPassword(Trim(intNumber.ToString))

      '--- Update User password
      objCLS.LastModified_By = GeneralManager.GetCurrentUserID

      Call CLSDB.UpdateUserPassword(objCLS, rObjMessage)
      If rStrSendEmail = True Then

        Dim objHistory As SystemAccess = New SystemAccess
        objHistory.Company_Code = GeneralManager.GetCurrentCompanyCode
        objHistory.System_Code = objCLS.System_Code
        objHistory.User_ID_Value = objCLS.User_ID
        objHistory.Request_Type = GeneralManager.GetRequestResetPassword
        objHistory.Status_Value = objCLS.Status_User

        rObjMessage = SystemAccessManager.InsertHistory(objHistory, "", "")

        '--- Email password to user
        '--- Get the from
        strEmailFrom = GeneralManager.GetEmailAddress
        '--- Get the recepient
        strEmailRecepient = objCLS.Email
        '--- Get the subject
        strEmailSubject = My.Resources.Message_EmailResetPasswordSubjectApp
        '--- Get the content of the Email template.
        strEmailMessage = My.Resources.Message_EmailResetPasswordMessageApp


        'Replace the following with actual values
        strEmailSubject = strEmailSubject.Replace("<App>", objCLS.System_Description)
        strEmailMessage = strEmailMessage.Replace("<UserID>", objCLS.User_ID)
        strEmailMessage = strEmailMessage.Replace("<UserName>", objCLS.User_Name)
        strEmailMessage = strEmailMessage.Replace("<Password>", intNumber.ToString)


        GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", "", strEmailSubject, strEmailMessage)
        '--- end of Email password to user
      End If
      Return intNumber.ToString

    Catch ex As Exception
      Return intNumber.ToString
      Throw
    End Try

  End Function

  Public Shared Function DeleteUser(ByVal rObjCLS As CLS, ByVal rMassDisabled As Boolean) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs user deletion.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing
    Dim objCLSTemp As CLS = Nothing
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

      objCLSTemp = GetUser(rObjCLS.System_Code, "", rObjCLS.User_ID, objMessage)
      objSystemAccess = SystemAccessManager.GetServer(rObjCLS.System_Code, objMessage)
      rObjCLS.Created_By = GeneralManager.GetCurrentUserID
      rObjCLS.LastModified_By = GeneralManager.GetCurrentUserID
      If objCLSTemp IsNot Nothing Then
        rObjCLS.Password = objCLSTemp.Password
        rObjCLS.Created_By = objCLSTemp.Created_By
        rObjCLS.Creation_Date = objCLSTemp.Creation_Date
      End If
      Call CLSDB.DeleteUser(rObjCLS, rMassDisabled, objMessage)
      If rObjCLS.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        Dim lstCompany As List(Of CLS) = New List(Of CLS)
        Dim objCompany As CLS = Nothing
        lstCompany = CLSManager.GetGroupLinkCompUsers(rObjCLS.System_Code, GeneralManager.GetTemporaryTable, rObjCLS.User_ID, objMessage)
        For Each objCompany In lstCompany
          objCompany.Source_Table_Type = GeneralManager.GetTemporaryTable
          objMessage = CLSManager.DeleteUserGroupLinkComp(objCompany)
        Next
        ApprovalManager.DeleteApproval(rObjCLS.System_Code, rObjCLS.User_ID)

        Dim objLastRequest As SystemAccess = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, rObjCLS.Employee_ID, "", objMessage)
        objLastRequest.Request_Status = GeneralManager.GetStatusInactive
        SystemAccessManager.UpdateRequestStatus(objLastRequest)
      Else
        If objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval And rMassDisabled = False Then

          Dim objHistory As SystemAccess = New SystemAccess
          objHistory.Company_Code = rObjCLS.Company_Code
          objHistory.System_Code = rObjCLS.System_Code
          objHistory.User_ID_Value = rObjCLS.User_ID
          objHistory.Request_Type = GeneralManager.GetRequestDelete
          objHistory.Status_Value = rObjCLS.Status_User

          objMessage = SystemAccessManager.InsertHistory(objHistory, rObjCLS.Effective_Date, rObjCLS.Effective_Time)

        End If
        objSystemAccess.Employee_ID = rObjCLS.Employee_ID
        If rMassDisabled = True Then
          objSystemAccess.Request_Type = GeneralManager.GetRequestDisable
        Else
          objSystemAccess.Request_Type = GeneralManager.GetRequestDelete
        End If
        objSystemAccess.Requested_Effective_Date = IIf(rObjCLS.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjCLS.Effective_Date & " " & rObjCLS.Effective_Time)
        objSystemAccess.Request_Status = GeneralManager.GetStatusActive
        objSystemAccess.Request_Remarks = rObjCLS.Request_Remarks
        SystemAccessManager.InsertRequest(objSystemAccess)
      End If

      '--- release lock
      'If (rObjCLS.Action = "UPDATE") Then
      objLocking = New Locking()
      objLocking.Company_Code = GeneralManager.GetCurrentCompanyCode
      objLocking.Section_ID = rObjCLS.Section_ID
      objLocking.Record_ID = rObjCLS.User_ID
      Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)

      'End If
      Return objMessage
    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function ReactivateUser(ByVal rObjCLS As CLS) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs user deletion.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      'rObjCLS = CLSManager.GetUser(rObjCLS.System_Code, "", rObjCLS.User_ID, objMessage)
      rObjCLS.Status_User = "Active"
      'rObjCLS.Action = "UPDATE"
      rObjCLS.Action = GeneralManager.GetRequestReactivate
      rObjCLS.Company_Code = GeneralManager.GetCurrentCompanyCode

      objMessage = CLSManager.InsertUpdateUser(rObjCLS)
      'Call CLSDB.ReactivateUser(rObjCLS, objMessage)

      'Dim objHistory As SystemAccess = New SystemAccess
      'objHistory.Company_Code = rObjCLS.Company_Code
      'objHistory.System_Code = rObjCLS.System_Code
      'objHistory.User_ID_Value = rObjCLS.User_ID
      ''objHistory.Request_Type = GeneralManager.GetRequestModify
      'objHistory.Request_Type = GeneralManager.GetRequestReactivate
      'objHistory.Status_Value = rObjCLS.Status_User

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

    dtsThis = CLSDB.GetUserListByReportingTo(rStrSystemCode, rStrRequesterID, objMessage)

    Return dtsThis

  End Function

  Public Shared Function TransferUser(ByVal rObjCLS As CLS) As MessageObject
    Dim objMessage As MessageObject = Nothing
    Dim i As Integer
    Dim objUser As CLS
    Try
      'Transfer CLS User
      Dim lstCLSCompanyTemp As List(Of CLS) = New List(Of CLS)
      Dim lstCLSCompany As List(Of CLS) = New List(Of CLS)
      lstCLSCompany = CLSManager.GetGroupLinkCompUsers(rObjCLS.System_Code, "", rObjCLS.User_ID, objMessage)
      lstCLSCompanyTemp = CLSManager.GetGroupLinkCompUsers(rObjCLS.System_Code, GeneralManager.GetTemporaryTable, rObjCLS.User_ID, objMessage)
      Dim objCompany As CLS

      For i = 0 To lstCLSCompany.Count - 1
        objCompany = lstCLSCompany(i)
        CLSDB.DeleteUserGroupLinkComp(objCompany, objMessage)
      Next
      rObjCLS.Action = "UPDATE"
      objUser = CLSManager.GetUser(rObjCLS.System_Code, "", rObjCLS.User_ID, objMessage)
      If objUser Is Nothing Then
        rObjCLS.Action = "INSERT"
      Else
        If objUser.User_ID = "" Then
          rObjCLS.Action = "INSERT"
        End If
      End If
      rObjCLS.Source_Table_Type = ""
      CLSDB.InsertUpdateUser(rObjCLS, objMessage)

      For i = 0 To lstCLSCompanyTemp.Count - 1
        objCompany = lstCLSCompanyTemp(i)
        objCompany.Source_Table_Type = ""
        CLSDB.InsertUserGroupLinkComp(objCompany, objMessage)
      Next
      rObjCLS.Source_Table_Type = GeneralManager.GetTemporaryTable
      CLSDB.DeleteUser(rObjCLS, False, objMessage)
      objMessage = ApprovalManager.DeleteApproval(rObjCLS.System_Code, rObjCLS.User_ID)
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

#Region "Public Functions (Group Company)"

  Public Shared Function GetGroupNameList(ByVal rStrSystemCode As String) As DataSet

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master list.                                               ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------

    Dim objMessage As MessageObject = Nothing
    Dim dtsThis As DataSet = Nothing

    objMessage = New MessageObject()

    dtsThis = CLSDB.GetGroupNameList(rStrSystemCode, objMessage)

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

    dtsThis = CLSDB.GetGroupCompanyNameList(rStrSystemCode, rIntGroupID, objMessage)

    Return dtsThis

  End Function

  Public Shared Function InsertUserGroupLinkComp(ByVal rObjCLS As CLS) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Server insertion/updating.                             ---
    '-----------------------------------------------------------------------------------------


    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      rObjCLS.Created_By = GeneralManager.GetCurrentUserID
      rObjCLS.LastModified_By = GeneralManager.GetCurrentUserID
      rObjCLS.LastModified_Date = Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)
      Dim objSystemAccess As SystemAccess
      Dim objCLSTemp As CLS
      Dim lstCLS As List(Of CLS) = New List(Of CLS)
      Dim i As Integer
      objSystemAccess = SystemAccessManager.GetServer(rObjCLS.System_Code, objMessage)
      objCLSTemp = GetUser(rObjCLS.System_Code, GeneralManager.GetTemporaryTable, rObjCLS.User_ID, objMessage)
      If objCLSTemp.User_ID = "" Then
        InsertUpdateUser(rObjCLS)
      End If
      rObjCLS.Source_Table_Type = GeneralManager.GetTemporaryTable

      lstCLS = CLSManager.GetGroupLinkCompUsers(rObjCLS.System_Code, GeneralManager.GetTemporaryTable, rObjCLS.User_ID, objMessage)
      For i = 0 To lstCLS.Count - 1
        If lstCLS.Item(i).Group_ID = rObjCLS.Group_ID Then
          objMessage = New MessageObject
          objMessage.MsgCode = "DuplicationRecordLink"
          objMessage.MsgType = "W"
          Return objMessage
        End If
      Next

      Call CLSDB.InsertUserGroupLinkComp(rObjCLS, objMessage)

      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function DeleteUserGroupLinkComp(ByVal rObjCLS As CLS) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Server insertion/updating.                             ---
    '-----------------------------------------------------------------------------------------


    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      rObjCLS.Created_By = GeneralManager.GetCurrentUserID
      rObjCLS.LastModified_By = GeneralManager.GetCurrentUserID
      rObjCLS.LastModified_Date = Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)

      Dim objSystemAccess As SystemAccess
      Dim objCLSTemp As CLS
      objSystemAccess = SystemAccessManager.GetServer(rObjCLS.System_Code, objMessage)
      ' If objSystemAccess.ApprovalCondition_Code <> GeneralManager.GetConditionNoApproval Then
      objCLSTemp = GetUser(rObjCLS.System_Code, GeneralManager.GetTemporaryTable, rObjCLS.User_ID, objMessage)
      If objCLSTemp.User_ID = "" Then
        InsertUpdateUser(rObjCLS)
      End If
      rObjCLS.Source_Table_Type = GeneralManager.GetTemporaryTable
      'End If

      Call CLSDB.DeleteUserGroupLinkComp(rObjCLS, objMessage)

      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function GetGroupLinkCompUsers(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject) As List(Of CLS)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Server browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim lstCLS As List(Of CLS) = New List(Of CLS)

    Try

      rObjMessage = New MessageObject()
      lstCLS = CLSDB.GetGroupLinkCompUsers(rStrSystemCode, rStrSourceTableType, rStrUserID, rObjMessage)
      Return lstCLS

    Catch ex As Exception
      Return lstCLS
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

    dtsThis = CLSDB.GetGroupLinkCompUserList(rStrSystemCode, rStrSourceTableType, rStrUserID, objMessage)

    Return dtsThis

  End Function

#End Region

End Class
