Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Data.SqlClient.SqlTransaction
Imports System.Security.Cryptography

Public Class ICTSManager

#Region "Constructors"

  Private Sub New()
  End Sub

#End Region

#Region "Private Methods"

#End Region

#Region "User Public Methods"

  Public Shared Function GetUserList(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByVal rStrUserName As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of ICTS)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds user browse.                                               ---
    '-----------------------------------------------------------------------------------------

    Dim lstUser As List(Of ICTS) = New List(Of ICTS)

    Try

      rObjMessage = New MessageObject()
      lstUser = ICTSDB.GetUserList(rStrSystemCode, rStrSourceTableType, ICTSDB.GetCurrentCompanyCode(rStrSystemCode, rObjMessage), rStrUserID, rStrUserName, rStrStatus, rObjMessage, rStrSort)
      Return lstUser

    Catch ex As Exception
      Return lstUser
    End Try

  End Function

  Public Shared Function GetUser(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject) As ICTS

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a user record.                                             ---
    '-----------------------------------------------------------------------------------------

    Dim objUser As ICTS = Nothing

    Try
      rObjMessage = New MessageObject()
      objUser = ICTSDB.GetUser(rStrSystemCode, rStrSourceTableType, ICTSDB.GetCurrentCompanyCode(rStrSystemCode, rObjMessage), rStrUserID, rObjMessage)
      Return objUser

    Catch ex As Exception
      Return objUser
      Throw
    End Try

  End Function

  Public Shared Function GetMasterList(ByVal rStrSystemCode As String, ByVal rStrSourceTable As String) As DataSet
    Return GetMasterList(rStrSystemCode, rStrSourceTable, "A", "", "", "", "")
  End Function

  Public Shared Function GetMasterList(ByVal rStrSystemCode As String, ByVal rStrSourceTable As String, ByVal rStrStatus As String) As DataSet
    Return GetMasterList(rStrSystemCode, rStrSourceTable, rStrStatus, "", "", "", "")
  End Function

  Public Shared Function GetMasterList(ByVal rStrSystemCode As String, ByVal rStrSourceTable As String, ByVal rStrFilterField As String, ByVal rStrFilterValue As String) As DataSet
    Return GetMasterList(rStrSystemCode, rStrSourceTable, "A", rStrFilterField, rStrFilterValue, "", "")
  End Function

  Public Shared Function GetMasterList(ByVal rStrSystemCode As String, ByVal rStrSourceTable As String, ByVal rStrStatus As String, ByVal rStrFilterField As String, ByVal rStrFilterValue As String, ByVal rStrFilterField2 As String, ByVal rStrFilterValue2 As String) As DataSet
    Dim objMessage As MessageObject = New MessageObject()

    Try

      Return ICTSDB.GetMasterList(rStrSystemCode, ICTSDB.GetCurrentCompanyCode(rStrSystemCode, objMessage), rStrSourceTable, rStrStatus, rStrFilterField, rStrFilterValue, rStrFilterField2, rStrFilterValue2, objMessage)

    Catch ex As Exception
      Return New DataSet()

    End Try

  End Function

  Public Shared Function GetSupervisorList(ByVal rStrSystemCode As String, ByVal rStrStatus As String, ByVal rStrDepartmentCode As String) As DataSet
    Dim objMessage As MessageObject = New MessageObject()

    Try

      Return ICTSDB.GetSupervisorList(rStrSystemCode, ICTSDB.GetCurrentCompanyCode(rStrSystemCode, objMessage), rStrStatus, rStrDepartmentCode, objMessage)

    Catch ex As Exception

      Return New DataSet()

    End Try

  End Function

  Public Shared Function InsertUpdateUser(ByVal rObjUser As ICTS) As MessageObject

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
    Dim objUserLive As ICTS = Nothing
    Dim objUserTemp As ICTS = Nothing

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

      Call ICTSDB.InsertUpdateUser(rObjUser, objMessage)
      If objMessage.MsgCode <> "" Then Return objMessage
      If blnCopyGroup = True Then
        Dim lstGroup As List(Of ICTS) = New List(Of ICTS)
        Dim objGroup As ICTS = Nothing
        Dim objGroupInsert As ICTS = Nothing
      End If

      If objMessage.MsgCode <> "" Then Return objMessage
      Dim strRequestID As String = ""
      If rObjUser.Action = "INSERT" And rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        objSystemAccess.Employee_ID = rObjUser.Employee_ID
        objSystemAccess.Request_Type = strApprovalRequest
        If blnReactivateUser = True Then
          objSystemAccess.Request_Type = GeneralManager.GetRequestReactivate
        End If
        objSystemAccess.Requested_Effective_Date = IIf(rObjUser.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjUser.Effective_Date & " " & rObjUser.Effective_Time)
        objSystemAccess.Request_Status = GeneralManager.GetStatusActive
        objSystemAccess.Request_Remarks = rObjUser.Request_Remarks
        objMessage = SystemAccessManager.InsertRequest(objSystemAccess)
        strRequestID = objMessage.ReturnKey
      ElseIf rObjUser.Action = "UPDATE" And rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        If rObjUser.Request_ID = "" Then
          Dim objLastRequest As SystemAccess = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, rObjUser.Employee_ID, objSystemAccess.Request_Type, objMessage)
          If objLastRequest IsNot Nothing Then rObjUser.Request_ID = objLastRequest.Request_ID
        End If
        objSystemAccess.Request_ID = rObjUser.Request_ID
        objSystemAccess.Requested_Effective_Date = rObjUser.Effective_Date & " " & rObjUser.Effective_Time
        objSystemAccess.Request_Remarks = rObjUser.Request_Remarks
        SystemAccessManager.UpdateRequestEffectiveDate(objSystemAccess)
      End If
      If objMessage.MsgCode <> "" Then Return objMessage
      If objSystemAccess.ApprovalCondition_Code <> GeneralManager.GetConditionNoApproval Then
        'Approval Table
        objApproval = ApprovalManager.GetApprovalStatus(rObjUser.System_Code, rObjUser.User_ID, objMessage)
        If objApproval.User_ID = "" Or objApproval.Status = GeneralManager.GetApprovalStatusApprovedWithEffectiveDate Then
          objApproval = New Approval
          objApproval.Company_Code = objSystemAccess.Company_Code
          objApproval.User_ID = rObjUser.User_ID
          objApproval.User_Name = rObjUser.User_Name
          objApproval.System_Code = objSystemAccess.System_Code
          objApproval.Request_Type = strApprovalRequest
          objApproval.Status = GeneralManager.GetApprovalStatusInactive
          If blnReactivateUser = True Then
            objApproval.Request_Type = GeneralManager.GetRequestReactivate
          End If
          objMessage = ApprovalManager.InsertApproval(objApproval)
        ElseIf objApproval.Status = GeneralManager.GetApprovalStatusRejected Then
          objMessage = ApprovalManager.InsertHistoryApproval(objApproval.Unikey, rObjUser.Effective_Date, rObjUser.Effective_Time, rObjUser.Request_ID)
          'objMessage = DeleteUser(rObjExternal, False)
          objApproval.Unikey = 0
          objApproval.Status = GeneralManager.GetApprovalStatusInactive
          objMessage = ApprovalManager.InsertApproval(objApproval)
        End If
      ElseIf objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval And rObjUser.Action = "INSERT" Then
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
      'If (rObjUser.Action = "UPDATE") Then
      '  objLocking = New Locking()
      '  objLocking.Company_Code = rObjUser.Company_Code
      '  objLocking.Section_ID = UserManager.GetUserObjectProperty().Section_ID
      '  objLocking.Record_ID = rObjUser.User_ID
      '  Call StandardLockingManager.DeleteLockingRegardlessUser(objSystemAccess.System_Code, objLocking, objMessage)
      'End If
      '--- end of releasing lock

      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function SubmitUser(ByVal rObjUser As ICTS) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Server insertion/updating.                             ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing
    Dim objApproval As Approval = Nothing
    Dim objUserTemp As ICTS = Nothing
    Dim objUserLive As ICTS = Nothing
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

      Call ICTSDB.InsertUpdateUser(rObjUser, objMessage)

      'Approval Table
      objApproval = ApprovalManager.GetApprovalStatus(rObjUser.System_Code, rObjUser.User_ID, objMessage)
      If objApproval.User_ID = "" Then
        objApproval = New Approval
        objApproval.Company_Code = objSystemAccess.Company_Code
        objApproval.User_ID = rObjUser.User_ID
        objApproval.User_Name = rObjUser.User_Name
        objApproval.System_Code = objSystemAccess.System_Code
        objApproval.Request_Type = strApprovalRequest
        objApproval.Status = GeneralManager.GetApprovalStatusPending

        objMessage = ApprovalManager.InsertApproval(objApproval)
      Else
        If objApproval.Status = GeneralManager.GetApprovalStatusRejected Then
          objMessage = ApprovalManager.InsertHistoryApproval(objApproval.Unikey, rObjUser.Effective_Date, rObjUser.Effective_Time, rObjUser.Request_ID)
          'objMessage = DeleteUser(rObjExternal, False)
          objApproval.Unikey = 0
          objApproval.Status = GeneralManager.GetApprovalStatusPending
          objMessage = ApprovalManager.InsertApproval(objApproval)
        Else
          objMessage = ApprovalManager.UpdateApproval(objApproval.Unikey, "", GeneralManager.GetApprovalStatusPending)
        End If
      End If


      If objMessage.MsgCode = "" Then
        If rObjUser.Action = "INSERT" And rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          objSystemAccess.Employee_ID = rObjUser.Employee_ID
          objSystemAccess.Request_Type = strApprovalRequest
          objSystemAccess.Requested_Effective_Date = IIf(rObjUser.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjUser.Effective_Date & " " & rObjUser.Effective_Time)
          objSystemAccess.Request_Status = GeneralManager.GetStatusActive
          objSystemAccess.Request_Remarks = rObjUser.Request_Remarks
          SystemAccessManager.InsertRequest(objSystemAccess)
        ElseIf rObjUser.Action = "UPDATE" And rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          If rObjUser.Request_ID = "" Then
            Dim objLastRequest As SystemAccess = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, rObjUser.Employee_ID, objSystemAccess.Request_Type, objMessage)
            If objLastRequest IsNot Nothing Then rObjUser.Request_ID = objLastRequest.Request_ID
          End If
          objSystemAccess.Request_ID = rObjUser.Request_ID
          objSystemAccess.Requested_Effective_Date = rObjUser.Effective_Date & " " & rObjUser.Effective_Time
          objSystemAccess.Request_Remarks = rObjUser.Request_Remarks
          SystemAccessManager.UpdateRequestEffectiveDate(objSystemAccess)
        End If
      End If

      '--- release lock
      'If (rObjUser.Action = "UPDATE") Then
      'objLocking = New Locking()
      'objLocking.Company_Code = GeneralManager.GetCurrentCompanyCode
      'objLocking.Section_ID = UserManager.GetUserObjectProperty().Section_ID
      'objLocking.Record_ID = rObjUser.User_ID
      'Call StandardLockingManager.DeleteLockingRegardlessUser(objSystemAccess.System_Code, objLocking, objMessage)
      ' End If

      Return objMessage

    Catch ex As SqlException
      'Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function AcknowledgeUser(ByVal rObjUser As ICTS) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Server insertion/updating.                             ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing
    Dim objApproval As Approval = Nothing
    Dim objICTSUser As ICTS = Nothing
    Dim objUserTemp As ICTS = Nothing

    Dim objUser As User = Nothing
    Dim strApprovalRequest As String = ""
    Dim strEmailFrom As String = ""
    Dim strEmailRecepient As String = ""
    Dim strEmailSubject As String = ""
    Dim strEmailMessage As String = ""

    Dim blnCopyCompany As Boolean = False
    Try

      objMessage = New MessageObject()
      rObjUser.Created_By = GeneralManager.GetCurrentUserID
      rObjUser.LastUpdated_By = GeneralManager.GetCurrentUserID
      Dim objSystemAccess As SystemAccess
      objSystemAccess = SystemAccessManager.GetServer(rObjUser.System_Code, objMessage)

      objApproval = ApprovalManager.GetApprovalStatus(rObjUser.System_Code, rObjUser.User_ID, objMessage)

      objMessage = ApprovalManager.InsertHistoryApproval(objApproval.Unikey, rObjUser.Effective_Date, rObjUser.Effective_Time, rObjUser.Request_ID)
      'objMessage = DeleteUser(rObjUser, False)
      objApproval.Unikey = 0
      objApproval.Status = GeneralManager.GetApprovalStatusInactive
      objMessage = ApprovalManager.InsertApproval(objApproval)

      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function DeleteUser(ByVal rObjUser As ICTS, ByVal rMassDisabled As Boolean) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs user deletion.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing
    Dim objUserTemp As ICTS = Nothing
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

      Call ICTSDB.DeleteUser(rObjUser, rMassDisabled, objMessage)

      If rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        ApprovalManager.DeleteApproval(rObjUser.System_Code, rObjUser.User_ID)

        Dim objLastRequest As SystemAccess = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, rObjUser.Employee_ID, "", objMessage)
        objLastRequest.Request_Status = GeneralManager.GetStatusInactive
        SystemAccessManager.UpdateRequestStatus(objLastRequest)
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
        objSystemAccess.Employee_ID = rObjUser.Employee_ID
        If rMassDisabled = True Then
          objSystemAccess.Request_Type = GeneralManager.GetRequestDisable
        Else
          objSystemAccess.Request_Type = GeneralManager.GetRequestDelete
        End If
        objSystemAccess.Requested_Effective_Date = IIf(rObjUser.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjUser.Effective_Date & " " & rObjUser.Effective_Time)
        objSystemAccess.Request_Status = GeneralManager.GetStatusActive
        objSystemAccess.Request_Remarks = rObjUser.Request_Remarks
        SystemAccessManager.InsertRequest(objSystemAccess)
      End If

      '--- release lock
      'objLocking = New Locking()
      'objLocking.Company_Code = rObjUser.Company_Code
      'objLocking.Section_ID = UserManager.GetUserObjectProperty().Section_ID
      'objLocking.Record_ID = rObjUser.User_ID
      'Call StandardLockingManager.DeleteLockingRegardlessUser(objSystemAccess.System_Code, objLocking, objMessage)
      ''--- end of releasing lock

      Return objMessage

    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function UpdateUserStatus(ByVal rObjUser As ICTS) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section update user status.                                                  ---
    '-----------------------------------------------------------------------------------------

    Dim objMessage As MessageObject

    objMessage = New MessageObject()
    Try
      rObjUser.Company_Code = GeneralManager.GetCurrentCompanyCode
      rObjUser.LastUpdated_By = GeneralManager.GetCurrentUserID
      Call ICTSDB.UpdateUserStatus(rObjUser, objMessage)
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
      strCurrentCompanyCode = ICTSDB.GetCurrentCompanyCode(rStrSystemCode, rObjMessage)
      Return strCurrentCompanyCode

    Catch ex As Exception
      Return strCurrentCompanyCode
      Throw
    End Try

  End Function

  Public Shared Function TransferUser(ByVal rObjUser As ICTS) As MessageObject
    Dim objMessage As MessageObject = Nothing
    Dim objUser As ICTS
    Try
      'Transfer ICTSUser User
      rObjUser.Action = "UPDATE"
      objUser = ICTSManager.GetUser(rObjUser.System_Code, "", rObjUser.User_ID, objMessage)
      If objUser Is Nothing Then
        rObjUser.Action = "INSERT"
      Else
        If objUser.User_ID = "" Then
          rObjUser.Action = "INSERT"
        End If
      End If
      rObjUser.Source_Table_Type = ""
      ICTSDB.InsertUpdateUser(rObjUser, objMessage)
      rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable
      ICTSDB.DeleteUser(rObjUser, False, objMessage)
      objMessage = ApprovalManager.DeleteApproval(rObjUser.System_Code, rObjUser.User_ID)
      Return objMessage
    Catch ex As Exception
      Return objMessage
      Throw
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
