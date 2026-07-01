Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Data.SqlClient.SqlTransaction
Imports System.IO
Imports System.Text

Public Class RCSManager
  Inherits BaseUserManager

#Region "Constructors"

  Public Sub New()
  End Sub

#End Region

#Region "Public Methods (User)"

  Public Shared Function GetUsers(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrAccountName As String, ByVal rStrUserID As String, ByVal rStrUserName As String, ByVal rStrEmail As String, ByVal rStrDepartment As String, ByVal rStrRole As String, ByVal rStrStatus As String, ByVal rStrConfirm As String, ByVal rStrLogin As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of RCS)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Server browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim lstRCS As List(Of RCS) = New List(Of RCS)

    Try

      rObjMessage = New MessageObject()
      lstRCS = RCSDB.GetUsers(rStrSystemCode, rStrSourceTableType, rStrAccountName, rStrUserID, rStrUserName, rStrEmail, rStrDepartment, rStrRole, rStrStatus, rStrConfirm, rStrLogin, rObjMessage, rStrSort)
      Return lstRCS

    Catch ex As Exception
      Return lstRCS
      Throw
    End Try

  End Function

  Public Shared Function GetAccessDataSet(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String) As DataSet

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master list.                                               ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------

    Dim objMessage As MessageObject = Nothing
    Dim dtsThis As DataSet = Nothing

    objMessage = New MessageObject()
    dtsThis = RCSDB.GetAccessDataSet(rStrSystemCode, rStrSourceTableType, rStrUserID, objMessage)

    Return dtsThis

  End Function


  'Public Shared Function GetUser(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject) As RCS

  '  '-----------------------------------------------------------------------------------------
  '  '---  1. This section binds a Server record.                                          ---
  '  '-----------------------------------------------------------------------------------------

  '  Dim objRCS As RCS = Nothing

  '  Try

  '    rObjMessage = New MessageObject()
  '    objRCS = GetUser(rStrSystemCode, rStrSourceTableType, rStrUserID, GeneralManager.GetConnectionString, rObjMessage)
  '    Return objRCS

  '  Catch ex As Exception
  '    Return objRCS
  '    Throw
  '  End Try

  'End Function

  Public Shared Function GetUser(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject, Optional ByVal rStrConnString As String = "") As RCS

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a Server record.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objRCS As RCS = Nothing

    Try

      rObjMessage = New MessageObject()
      objRCS = RCSDB.GetUser(rStrSystemCode, rStrSourceTableType, rStrUserID, IIf(String.IsNullOrEmpty(rStrConnString), GeneralManager.GetConnectionString, rStrConnString), rObjMessage)
      Return objRCS

    Catch ex As Exception
      Return objRCS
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
      RCSDB.UpdateEffectiveDate(rObjUser, rStrConnString, objMessage)

      Return objMessage
    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function


  Public Shared Function InsertUpdateUser(ByVal rObjRCS As RCS) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Server insertion/updating.                             ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing
    Dim objMessageResult As MessageObject = Nothing
    Dim objApproval As Approval = Nothing
    Dim objRCSLive As RCS = Nothing
    Dim objRCSTemp As RCS = Nothing

    Dim objUser As User = Nothing
    Dim strApprovalRequest As String = ""
    Dim blnReactivateUser As Boolean = False
    Dim strEmailFrom As String = ""
    Dim strEmailRecepient As String = ""
    Dim strEmailSubject As String = ""
    Dim strEmailMessage As String = ""
    Try

      objMessage = New MessageObject()
      objMessageResult = New MessageObject()
      rObjRCS.Created_ByName = GeneralManager.GetCurrentUserID
      rObjRCS.LastUpdated_ByName = GeneralManager.GetCurrentUserID
      objUser = UserManager.GetUser(GeneralManager.GetCurrentUserID, objMessage)
      If objUser IsNot Nothing Then
        rObjRCS.Created_By = 1
        rObjRCS.LastUpdated_By = 1
      End If
      Dim objSystemAccess As SystemAccess
      objSystemAccess = SystemAccessManager.GetServer(rObjRCS.System_Code, objMessage)
      If rObjRCS.Action = GeneralManager.GetRequestReactivate Then
        blnReactivateUser = True
        rObjRCS.Action = "UPDATE"
      End If
      'Insert/Update to Temp Table
      If rObjRCS.Action = "INSERT" Then
        'INSERT
        strApprovalRequest = GeneralManager.GetRequestNew
        rObjRCS.Source_Table_Type = GeneralManager.GetTemporaryTable
        Dim intUserID As Integer = 0

        intUserID = GetUserIDByADAccount(rObjRCS.System_Code, rObjRCS.Account_Name, objMessage)

        If intUserID <> 0 Then
          objMessage.MsgCode = "DuplicationRecordUser"
          objMessage.MsgType = "W"
          Return objMessage
        End If
      Else
        strApprovalRequest = GeneralManager.GetRequestModify
        'UPDATE
        If rObjRCS.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          'UPDATE, from TEMP screen
          rObjRCS.Action = "UPDATE"
          rObjRCS.Source_Table_Type = GeneralManager.GetTemporaryTable
        Else
          'UPDATE, from Actual screen
          objRCSTemp = GetUser(rObjRCS.System_Code, GeneralManager.GetTemporaryTable, rObjRCS.User_ID, objMessage)
          If objRCSTemp.User_ID <> 0 Then
            'User is already on TEMP TABLE
            rObjRCS.Action = "UPDATE"
            rObjRCS.Source_Table_Type = GeneralManager.GetTemporaryTable
          Else
            rObjRCS.Action = "INSERT"
            objRCSLive = GetUser(rObjRCS.System_Code, "", rObjRCS.User_ID, objMessage)
            If objRCSLive IsNot Nothing Then
              rObjRCS.User_ID = objRCSLive.User_ID  'Important to set the existing main Id for modificaiton request
              rObjRCS.Password = objRCSLive.Password
              rObjRCS.Created_By = objRCSLive.Created_By
              rObjRCS.Creation_Date = objRCSLive.Creation_Date
            End If
            rObjRCS.Source_Table_Type = GeneralManager.GetTemporaryTable
          End If
        End If
      End If


      Call RCSDB.InsertUpdateUser(rObjRCS, GeneralManager.GetConnectionString, objMessageResult)
      If objMessageResult.MsgCode <> "" Then Return objMessageResult

      Dim strEmpID As String
      Dim strUserID As String
      Dim strApprovalForm As String

      Dim objSystemUserManager As BaseUserManager = BaseUserManager.GetInstance(objSystemAccess)
      Dim objSystemUser As BaseUser = objSystemUserManager.GetSystemUser(GeneralManager.GetTemporaryTable, rObjRCS.User_ID, objMessage)

      strEmpID = objSystemUser.Employee_ID
      strUserID = objSystemUser.User_ID
      strApprovalForm = objSystemUser.Approval_Form

      Dim objRequest As SystemAccess = Nothing
      'save approval form
      If strApprovalForm <> "" And rObjRCS.Action <> "INSERT" Then
        objRequest = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, strEmpID, "", "", objMessage)
        If objRequest IsNot Nothing Then ReportManager.SaveSystemApprovalForm(objSystemAccess, strApprovalForm, objRequest.Request_ID, strEmpID, strUserID)
      End If


      Dim strRequestID As String = ""
      objSystemAccess.User_ID = rObjRCS.User_ID
      If rObjRCS.Action = "INSERT" And rObjRCS.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        objSystemAccess.Employee_ID = rObjRCS.Employee_ID
        objSystemAccess.Request_Type = strApprovalRequest
        objSystemAccess.Requested_Effective_Date = IIf(rObjRCS.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjRCS.Effective_Date & " " & rObjRCS.Effective_Time)
        objSystemAccess.Request_Status = GeneralManager.GetRequestStatusNew
        If blnReactivateUser = True Then
          objSystemAccess.Request_Type = GeneralManager.GetRequestReactivate
        End If
        objSystemAccess.Request_Remarks = rObjRCS.Request_Remarks
        objMessage = SystemAccessManager.InsertRequest(objSystemAccess)
        strRequestID = objMessage.ReturnKey
      ElseIf rObjRCS.Action = "UPDATE" And rObjRCS.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        If rObjRCS.Request_ID = "" Then
          Dim objLastRequest As SystemAccess = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, rObjRCS.Employee_ID, objSystemAccess.Request_Type, "", objMessage)
          If objLastRequest IsNot Nothing Then rObjRCS.Request_ID = objLastRequest.Request_ID
        End If
        objSystemAccess.Request_ID = rObjRCS.Request_ID
        objSystemAccess.Requested_Effective_Date = rObjRCS.Effective_Date & " " & rObjRCS.Effective_Time
        objSystemAccess.Request_Remarks = rObjRCS.Request_Remarks
        SystemAccessManager.UpdateRequestEffectiveDate(objSystemAccess)
        objSystemAccess.Status = GeneralManager.GetStatusActive
        objSystemAccess.Request_Status = GeneralManager.GetRequestStatusNew
        SystemAccessManager.UpdateRequestStatus(objSystemAccess, "")
      End If

      If objMessage.MsgCode <> "" Then Return objMessage
      If objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval And rObjRCS.Action = "INSERT" Then
        Dim objHistory As SystemAccess = New SystemAccess
        objHistory.Company_Code = GeneralManager.GetCurrentCompanyCode
        objHistory.System_Code = rObjRCS.System_Code
        objHistory.User_ID_Value = rObjRCS.Account_Name
        If objSystemAccess.Remark.StartsWith("ADUser") Then
          objHistory.User_ID_Value = rObjRCS.Account_Name
        ElseIf objSystemAccess.Remark.StartsWith("EmployeeID") Then
          objHistory.User_ID_Value = rObjRCS.Employee_ID
        Else
          objHistory.User_ID_Value = IIf(rObjRCS.User_Login_ID <> "", rObjRCS.User_Login_ID, rObjRCS.Employee_ID)
        End If
        If strApprovalRequest = GeneralManager.GetRequestNew Then
          objHistory.Request_Type = GeneralManager.GetRequestNew
        ElseIf blnReactivateUser = True Then
          objHistory.Request_Type = GeneralManager.GetRequestReactivate
        Else
          objHistory.Request_Type = GeneralManager.GetRequestModify
        End If
        objHistory.Request_ID = strRequestID
        objHistory.Status_Value = rObjRCS.Status_User

        objMessage = SystemAccessManager.InsertHistory(objHistory, rObjRCS.Effective_Date, rObjRCS.Effective_Time)

      End If

      '--- release lock
      If (rObjRCS.Action = "UPDATE") Then
        objLocking = New Locking()
        objLocking.Company_Code = GeneralManager.GetCurrentCompanyCode
        objLocking.Section_ID = rObjRCS.Section_ID
        objLocking.Record_ID = rObjRCS.User_ID
        Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      End If
      If objMessage.MsgCode = "" Then
        objMessage = objMessageResult
      End If
      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function


  Public Shared Function InsertUpdateUserWithoutApproval(ByVal rObjRCSUser As RCS) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Server browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim lstSystemAccess As List(Of SystemAccess) = New List(Of SystemAccess)
    Dim objMessage As MessageObject = New MessageObject
    Try

      objMessage = New MessageObject()
      objMessage = InsertUpdateUserWithoutApproval(rObjRCSUser, GeneralManager.GetConnectionString)
      Return objMessage

    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function


  Public Shared Function InsertUpdateUserWithoutApproval(ByVal rObjRCS As RCS, ByVal rStrConnString As String) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Server insertion/updating.                             ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing
    Dim objMessageResult As MessageObject = Nothing
    Dim objApproval As Approval = Nothing
    Dim objRCSLive As RCS = Nothing
    Dim objRCSTemp As RCS = Nothing

    Dim objUser As User = Nothing
    Dim strApprovalRequest As String = ""
    Dim strEmailFrom As String = ""
    Dim strEmailRecepient As String = ""
    Dim strEmailSubject As String = ""
    Dim strEmailMessage As String = ""
    Try

      objMessage = New MessageObject()
      objMessageResult = New MessageObject()
      rObjRCS.Created_ByName = GeneralManager.GetCurrentUserID
      rObjRCS.LastUpdated_ByName = GeneralManager.GetCurrentUserID
      objUser = UserManager.GetUser(GeneralManager.GetCurrentUserID, rStrConnString, objMessage)
      If objUser IsNot Nothing Then
        rObjRCS.Created_By = 1
        rObjRCS.LastUpdated_By = 1
      End If
      Dim objSystemAccess As SystemAccess
      objSystemAccess = SystemAccessManager.GetServer(rObjRCS.System_Code, rStrConnString, objMessage)
      objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval

      'Insert/Update to Temp Table
      If rObjRCS.Action = "INSERT" Then
        'INSERT
        strApprovalRequest = GeneralManager.GetRequestNew
        rObjRCS.Source_Table_Type = GeneralManager.GetTemporaryTable
        Dim intUserID As Integer = 0
        intUserID = RCSManager.GetUserIDByEmployeeID(rObjRCS.System_Code, rObjRCS.Employee_ID, objMessage, rStrConnString)

        'intUserID = GetUserIDByADAccount(rObjRCS.System_Code, rObjRCS.Account_Name, objMessage)

        If intUserID <> 0 Then
          'objMessage.MsgCode = "DuplicationRecordUser"
          'objMessage.MsgType = "W"
          'Return objMessage
          rObjRCS.Action = "UPDATE"
          rObjRCS.Source_Table_Type = GeneralManager.GetTemporaryTable
        Else
          rObjRCS.Action = "INSERT"
          rObjRCS.Source_Table_Type = GeneralManager.GetTemporaryTable
        End If

      Else
        strApprovalRequest = GeneralManager.GetRequestModify
        'UPDATE
        If rObjRCS.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          'UPDATE, from TEMP screen
          rObjRCS.Action = "UPDATE"
          rObjRCS.Source_Table_Type = GeneralManager.GetTemporaryTable
        Else
          'UPDATE, from Actual screen
          objRCSTemp = GetUser(rObjRCS.System_Code, GeneralManager.GetTemporaryTable, rObjRCS.User_ID, objMessage, rStrConnString)
          If objRCSTemp.User_ID <> 0 Then
            'User is already on TEMP TABLE
            rObjRCS.Action = "UPDATE"
            rObjRCS.Source_Table_Type = GeneralManager.GetTemporaryTable
          Else
            rObjRCS.Action = "INSERT"
            objRCSLive = GetUser(rObjRCS.System_Code, "", rObjRCS.User_ID, objMessage, rStrConnString)
            If objRCSLive IsNot Nothing Then
              rObjRCS.Password = objRCSLive.Password
              rObjRCS.Created_By = objRCSLive.Created_By
              rObjRCS.Creation_Date = objRCSLive.Creation_Date
            End If
            rObjRCS.Source_Table_Type = GeneralManager.GetTemporaryTable
          End If
        End If
      End If


      Call RCSDB.InsertUpdateUser(rObjRCS, rStrConnString, objMessageResult)
      If objMessageResult.MsgCode <> "" Then Return objMessageResult
      Dim strRequestID As String = ""
      objSystemAccess.User_ID = rObjRCS.User_ID
      If objMessage.MsgCode = "" Then
        If rObjRCS.Action = "INSERT" And rObjRCS.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          objSystemAccess.Employee_ID = rObjRCS.Employee_ID
          objSystemAccess.Request_Type = strApprovalRequest
          objSystemAccess.Requested_Effective_Date = IIf(rObjRCS.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjRCS.Effective_Date & " " & rObjRCS.Effective_Time)
          objSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingEffectiveDate
          objSystemAccess.Previous_Status = GeneralManager.GetRequestStatusNew
          objMessage = SystemAccessManager.InsertRequest(objSystemAccess, rStrConnString)
          strRequestID = objMessage.ReturnKey
        End If
      End If
      If objMessage.MsgCode <> "" Then Return objMessage

      If objMessage.MsgCode <> "" Then Return objMessage
      Dim objHistory As SystemAccess = New SystemAccess
      objHistory.Company_Code = GeneralManager.GetCurrentCompanyCode
      objHistory.System_Code = rObjRCS.System_Code
      objHistory.User_ID_Value = rObjRCS.Account_Name
      If objSystemAccess.Remark.StartsWith("ADUser") Then
        objHistory.User_ID_Value = rObjRCS.Account_Name
      ElseIf objSystemAccess.Remark.StartsWith("EmployeeID") Then
        objHistory.User_ID_Value = rObjRCS.Employee_ID
      Else
        objHistory.User_ID_Value = IIf(rObjRCS.User_Login_ID <> "", rObjRCS.User_Login_ID, rObjRCS.Employee_ID)
      End If
      If strApprovalRequest = GeneralManager.GetRequestNew Then
        objHistory.Request_Type = GeneralManager.GetRequestNew
      Else
        objHistory.Request_Type = GeneralManager.GetRequestModify
      End If
      objHistory.Request_ID = strRequestID
      objHistory.Status_Value = rObjRCS.Status_User

      objMessage = SystemAccessManager.InsertHistory(objHistory, rObjRCS.Effective_Date, rObjRCS.Effective_Time, rStrConnString)


      '--- release lock
      If (rObjRCS.Action = "UPDATE") Then
        objLocking = New Locking()
        objLocking.Company_Code = GeneralManager.GetCurrentCompanyCode
        objLocking.Section_ID = rObjRCS.Section_ID
        objLocking.Record_ID = rObjRCS.User_ID
        Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      End If
      If objMessage.MsgCode = "" Then
        objMessage = objMessageResult
      End If
      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function InsertUpdateUserOnly(ByVal rObjRCS As RCS, ByVal rStrConnString As String) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Server insertion/updating.                             ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing
    Dim objMessageResult As MessageObject = Nothing
    Dim objApproval As Approval = Nothing
    Dim objRCSLive As RCS = Nothing
    Dim objRCSTemp As RCS = Nothing

    Dim objUser As User = Nothing
    Dim strApprovalRequest As String = ""
    Dim strEmailFrom As String = ""
    Dim strEmailRecepient As String = ""
    Dim strEmailSubject As String = ""
    Dim strEmailMessage As String = ""
    Try

      objMessage = New MessageObject()
      objMessageResult = New MessageObject()
      rObjRCS.Created_ByName = GeneralManager.GetCurrentUserID
      rObjRCS.LastUpdated_ByName = GeneralManager.GetCurrentUserID
      objUser = UserManager.GetUser(GeneralManager.GetCurrentUserID, rStrConnString, objMessage)
      If objUser IsNot Nothing Then
        rObjRCS.Created_By = 1
        rObjRCS.LastUpdated_By = 1
      End If
      Dim objSystemAccess As SystemAccess = New SystemAccess
      objSystemAccess = SystemAccessManager.GetServer(rObjRCS.System_Code, rStrConnString, objMessage)
      objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval



      Call RCSDB.InsertUpdateUser(rObjRCS, rStrConnString, objMessageResult)
      If objMessageResult.MsgCode <> "" Then Return objMessageResult

      '--- release lock
      If (rObjRCS.Action = "UPDATE") Then
        objLocking = New Locking()
        objLocking.Company_Code = GeneralManager.GetCurrentCompanyCode
        objLocking.Section_ID = rObjRCS.Section_ID
        objLocking.Record_ID = rObjRCS.User_ID
        Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      End If
      If objMessage.MsgCode = "" Then
        objMessage = objMessageResult
      End If
      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function


  Public Shared Function UpdateUserHOD(ByVal rSystemCode As String, ByVal rIntDepartmentHeadID As Integer, ByVal rIntReplacementDepartmentHeadID As Integer) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Server insertion/updating.                             ---
    '-----------------------------------------------------------------------------------------
    Dim objMessage As MessageObject = Nothing
    Try

      objMessage = New MessageObject()


      'objUser = UserManager.GetUser(GeneralManager.GetCurrentUserID, objMessage)
      'If objUser IsNot Nothing Then
      '  rObjRCS.Created_By = 1
      '  rObjRCS.LastModified_By = 1
      'End If
      Dim objSystemAccess As SystemAccess
      objSystemAccess = SystemAccessManager.GetServer(rSystemCode, objMessage)

      RCSDB.UpdateUserHOD(rSystemCode, rIntDepartmentHeadID, rIntReplacementDepartmentHeadID, "1", GeneralManager.GetCurrentUserID, objMessage)

      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function SubmitUser(ByVal rObjRCS As RCS) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Server insertion/updating.                             ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing
    Dim objApproval As Approval = Nothing
    Dim objRCSTemp As RCS = Nothing
    Dim objRCSLive As RCS = Nothing
    Dim objUser As User = Nothing
    Dim strApprovalRequest As String = ""
    Dim strEmailFrom As String = ""
    Dim strEmailRecepient As String = ""
    Dim strEmailSubject As String = ""
    Dim strEmailMessage As String = ""
    Dim strEmailCC As String = ""

    Try

      objMessage = New MessageObject()
      rObjRCS.Created_By = 1 ' GeneralManager.GetCurrentUserID
      rObjRCS.LastUpdated_By = 1 'GeneralManager.GetCurrentUserID
      objUser = UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupLimitedAdmin, objMessage)
      If objUser IsNot Nothing Then
        rObjRCS.Created_By = 1
        rObjRCS.LastUpdated_By = 1
      End If
      Dim objSystemAccess As SystemAccess
      objSystemAccess = SystemAccessManager.GetServer(rObjRCS.System_Code, objMessage)

      If rObjRCS.Action = "UPDATE" Then
        strApprovalRequest = GeneralManager.GetRequestModify
      Else
        strApprovalRequest = GeneralManager.GetRequestNew
      End If
      'UPDATE 
      If rObjRCS.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        'UPDATE, from TEMP screen
        rObjRCS.Action = "UPDATE"
        rObjRCS.Source_Table_Type = GeneralManager.GetTemporaryTable
      Else
        'UPDATE , from Actual screen
        objRCSTemp = GetUser(rObjRCS.System_Code, GeneralManager.GetTemporaryTable, rObjRCS.User_ID, objMessage)
        If objRCSTemp IsNot Nothing Then
          If objRCSTemp.User_ID <> 0 Then
            'User is already on TEMP TABLE
            rObjRCS.Action = "UPDATE"
            rObjRCS.Source_Table_Type = GeneralManager.GetTemporaryTable
          Else
            rObjRCS.Action = "INSERT"
            objRCSLive = GetUser(rObjRCS.System_Code, "", rObjRCS.User_ID, objMessage)
            If objRCSLive IsNot Nothing Then
              rObjRCS.Password = objRCSLive.Password
              rObjRCS.Created_By = objRCSLive.Created_By
              rObjRCS.Creation_Date = objRCSLive.Creation_Date
            End If
            rObjRCS.Source_Table_Type = GeneralManager.GetTemporaryTable
          End If

        Else
          rObjRCS.Action = "INSERT"
          objRCSLive = GetUser(rObjRCS.System_Code, "", rObjRCS.User_ID, objMessage)
          If objRCSLive IsNot Nothing Then
            rObjRCS.Password = objRCSLive.Password
            rObjRCS.Created_By = objRCSLive.Created_By
            rObjRCS.Creation_Date = objRCSLive.Creation_Date
          End If
          rObjRCS.Source_Table_Type = GeneralManager.GetTemporaryTable
        End If
      End If

      Call RCSDB.InsertUpdateUser(rObjRCS, GeneralManager.GetConnectionString, objMessage)


      Dim strEmpID As String
      Dim strUserID As String
      Dim strApprovalForm As String

      Dim objSystemUserManager As BaseUserManager = BaseUserManager.GetInstance(objSystemAccess)
      Dim objSystemUser As BaseUser = objSystemUserManager.GetSystemUser(GeneralManager.GetTemporaryTable, rObjRCS.User_ID, objMessage)

      strEmpID = objSystemUser.Employee_ID
      strUserID = objSystemUser.User_ID
      strApprovalForm = objSystemUser.Approval_Form

      Dim objRequest As SystemAccess = Nothing
      'save approval form
      If strApprovalForm <> "" And rObjRCS.Action <> "INSERT" Then
        objRequest = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, strEmpID, "", "", objMessage)
        If objRequest IsNot Nothing Then
          objSystemAccess.OnBehalf_By = objRequest.OnBehalf_By
          ReportManager.SaveSystemApprovalForm(objSystemAccess, strApprovalForm, objRequest.Request_ID, strEmpID, strUserID)
        End If
      End If


      Dim strRequestID As String = ""
      objSystemAccess.User_ID = rObjRCS.User_ID
      objSystemAccess.Employee_ID = rObjRCS.Employee_ID

      If objMessage.MsgCode = "" Then
        If objRCSTemp IsNot Nothing Then
          objSystemAccess.Previous_Status = objRCSTemp.Approval_Status
        End If
        If rObjRCS.Action = "INSERT" And rObjRCS.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          objSystemAccess.Employee_ID = rObjRCS.Employee_ID
          objSystemAccess.Request_Type = strApprovalRequest
          objSystemAccess.Requested_Effective_Date = IIf(rObjRCS.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjRCS.Effective_Date & " " & rObjRCS.Effective_Time)
          objSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval
          objSystemAccess.Request_Remarks = rObjRCS.Request_Remarks
          SystemAccessManager.InsertRequest(objSystemAccess)
          rObjRCS.Request_ID = objSystemAccess.Request_ID
        ElseIf rObjRCS.Action = "UPDATE" And rObjRCS.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          If rObjRCS.Request_ID = "" Then
            Dim objLastRequest As SystemAccess = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, rObjRCS.Employee_ID, objSystemAccess.Request_Type, "", objMessage)
            If objLastRequest IsNot Nothing Then
              objSystemAccess.OnBehalf_By = objLastRequest.OnBehalf_By
              rObjRCS.Request_ID = objLastRequest.Request_ID
            End If
          End If
          objSystemAccess.Request_ID = rObjRCS.Request_ID
          objSystemAccess.Request_By = objRequest.Request_By
          objSystemAccess.OnBehalf_By = objRequest.OnBehalf_By
          SystemAccessManager.VerifyUpdateRequester(objSystemAccess)

          objSystemAccess.Requested_Effective_Date = rObjRCS.Effective_Date & " " & rObjRCS.Effective_Time
          objSystemAccess.Request_Remarks = rObjRCS.Request_Remarks
          SystemAccessManager.UpdateRequestEffectiveDate(objSystemAccess)

          objSystemAccess.Status = GeneralManager.GetStatusActive
          objSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval
          SystemAccessManager.UpdateRequestStatus(objSystemAccess, "")
        End If

        '--- Requester is both TopMgmt & AppOwner
        If objSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingEffectiveDate Then
          ApprovalManager.TransferRCSUsers(objSystemAccess, "", objMessage)
        End If

        BaseUserManager.InsertUpdateRequestUser(rObjRCS)
      End If

      '--- release lock
      'If (rObjRCS.Action = "UPDATE") Then
      objLocking = New Locking()
      objLocking.Company_Code = GeneralManager.GetCurrentCompanyCode
      objLocking.Section_ID = rObjRCS.Section_ID
      objLocking.Record_ID = rObjRCS.User_ID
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

  Public Shared Function CheckActiveHODUser(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject) As Boolean

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a Server record.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim blnResult As Boolean = False

    Try

      rObjMessage = New MessageObject()
      blnResult = RCSDB.CheckActiveHODUser(rStrSystemCode, rStrSourceTableType, rStrUserID, rObjMessage)
      Return blnResult

    Catch ex As Exception
      Return blnResult
      Throw
    End Try

  End Function

  Public Shared Function GetUserIDByADAccount(ByVal rStrSystemCode As String, ByVal rStrADAccount As String, ByRef rObjMessage As MessageObject) As Integer

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a Server record.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim intResult As Integer = 0

    Try

      rObjMessage = New MessageObject()
      intResult = RCSDB.GetUserIDByADAccount(rStrSystemCode, "", rStrADAccount, rObjMessage)
      If intResult = 0 Then
        intResult = RCSDB.GetUserIDByADAccount(rStrSystemCode, GeneralManager.GetTemporaryTable, rStrADAccount, rObjMessage)
      End If
      Return intResult

    Catch ex As Exception
      Return intResult
      Throw
    End Try

  End Function

  Public Shared Function GetUserIDByLoginID(ByVal rStrSystemCode As String, ByVal rStrUserLoginID As String, ByRef rObjMessage As MessageObject) As Integer

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a Server record.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim intResult As Integer = 0

    Try

      rObjMessage = New MessageObject()
      intResult = RCSDB.GetUserIDByLoginID(rStrSystemCode, "", rStrUserLoginID, rObjMessage)
      If intResult = 0 Then
        intResult = RCSDB.GetUserIDByLoginID(rStrSystemCode, GeneralManager.GetTemporaryTable, rStrUserLoginID, rObjMessage)
      End If
      If intResult = 0 Then
        intResult = GetUserIDByEmployeeID(rStrSystemCode, rStrUserLoginID, rObjMessage)
      End If
      Return intResult

    Catch ex As Exception
      Return intResult
      Throw
    End Try

  End Function

  Public Shared Function GetUserIDByEmployeeID(ByVal rStrSystemCode As String, ByVal rStrUserEmployeeID As String, ByRef rObjMessage As MessageObject, Optional ByVal rStrConnString As String = "") As Integer

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a Server record.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim intResult As Integer = 0

    Try

      rObjMessage = New MessageObject()
      intResult = RCSDB.GetUserIDByEmployeeID(rStrSystemCode, "", rStrUserEmployeeID, IIf(String.IsNullOrEmpty(rStrConnString), GeneralManager.GetConnectionString, rStrConnString), rObjMessage)
      If intResult = 0 Then
        intResult = RCSDB.GetUserIDByEmployeeID(rStrSystemCode, GeneralManager.GetTemporaryTable, rStrUserEmployeeID, IIf(String.IsNullOrEmpty(rStrConnString), GeneralManager.GetConnectionString, rStrConnString), rObjMessage)
      End If
      Return intResult

    Catch ex As Exception
      Return intResult
      Throw
    End Try

  End Function

  'Public Shared Function GetUserIDByEmployeeID(ByVal rStrSystemCode As String, ByVal rStrUserEmployeeID As String, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject) As Integer

  '  '-----------------------------------------------------------------------------------------
  '  '---  1. This section binds a Server record.                                          ---
  '  '-----------------------------------------------------------------------------------------

  '  Dim intResult As Integer = 0

  '  Try

  '    rObjMessage = New MessageObject()
  '    intResult = RCSDB.GetUserIDByEmployeeID(rStrSystemCode, "", rStrUserEmployeeID, rStrConnString, rObjMessage)
  '    If intResult = 0 Then
  '      intResult = RCSDB.GetUserIDByEmployeeID(rStrSystemCode, GeneralManager.GetTemporaryTable, rStrUserEmployeeID, rStrConnString, rObjMessage)
  '    End If
  '    Return intResult

  '  Catch ex As Exception
  '    Return intResult
  '    Throw
  '  End Try

  'End Function

  Public Shared Function DeleteUser(ByVal rObjRCS As RCS, ByVal rMassDisabled As Boolean) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs user deletion.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing
    Dim objRCSTemp As RCS = Nothing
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
      objRCSTemp = GetUser(rObjRCS.System_Code, "", rObjRCS.User_ID, objMessage)
      objSystemAccess = SystemAccessManager.GetServer(rObjRCS.System_Code, objMessage)

      rObjRCS.Created_By = "1" 'GeneralManager.GetCurrentUserID
      rObjRCS.LastUpdated_By = "1" 'GeneralManager.GetCurrentUserID
      If objRCSTemp IsNot Nothing Then
        rObjRCS.Password = objRCSTemp.Password
        rObjRCS.Created_By = "1" ' objRCSTemp.Created_By
        rObjRCS.Creation_Date = objRCSTemp.Creation_Date
      End If

      rObjRCS.Status_User = False
      Call RCSDB.DeleteUser(rObjRCS, rMassDisabled, objMessage)

      If rObjRCS.Source_Table_Type = GeneralManager.GetTemporaryTable Then

        'ApprovalManager.DeleteApproval(rObjRCS.System_Code, rObjRCS.User_ID)

        Dim objLastRequest As SystemAccess = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, rObjRCS.Employee_ID, "", "", objMessage)
        objLastRequest.Previous_Status = objLastRequest.Request_Status
        objLastRequest.Request_Status = GeneralManager.GetRequestStatusCancelled
        SystemAccessManager.UpdateRequestStatus(objLastRequest, "", rMassDisabled)
      Else
        If objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval And rMassDisabled = False Then

          Dim objHistory As SystemAccess = New SystemAccess
          objHistory.Company_Code = GeneralManager.GetCurrentCompanyCode
          objHistory.System_Code = rObjRCS.System_Code
          objHistory.User_ID_Value = rObjRCS.User_Login_ID
          If objSystemAccess.Remark.StartsWith("ADUser") Then
            objHistory.User_ID_Value = rObjRCS.Account_Name
          ElseIf objSystemAccess.Remark.StartsWith("EmployeeID") Then
            objHistory.User_ID_Value = rObjRCS.Employee_ID
          Else
            objHistory.User_ID_Value = IIf(rObjRCS.User_Login_ID <> "", rObjRCS.User_Login_ID, rObjRCS.Employee_ID)
          End If
          objHistory.Request_Type = GeneralManager.GetRequestDelete
          objHistory.Status_Value = rObjRCS.Status_User

          objMessage = SystemAccessManager.InsertHistory(objHistory, rObjRCS.Effective_Date, rObjRCS.Effective_Time)

        End If
        objSystemAccess.User_ID = robjRCS.User_ID
        objSystemAccess.Employee_ID = rObjRCS.Employee_ID
        If rMassDisabled = True Then
          objSystemAccess.Request_Type = GeneralManager.GetRequestDisable
          objSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingEffectiveDate
        Else
          objSystemAccess.Request_Type = GeneralManager.GetRequestDelete
          objSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval
        End If
        objSystemAccess.Requested_Effective_Date = IIf(rObjRCS.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjRCS.Effective_Date & " " & rObjRCS.Effective_Time)

        objSystemAccess.Request_Remarks = rObjRCS.Request_Remarks
        SystemAccessManager.InsertRequest(objSystemAccess)
      End If


      '--- release lock
      'If (rObjRCS.Action = "UPDATE") Then
      objLocking = New Locking()
      objLocking.Company_Code = GeneralManager.GetCurrentCompanyCode
      objLocking.Section_ID = rObjRCS.Section_ID
      objLocking.Record_ID = rObjRCS.User_ID
      Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      'End If

      Return objMessage
    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function ReactivateUser(ByVal rObjRCS As RCS) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs user deletion.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      rObjRCS.Status_User = True
      rObjRCS.Company_Code = GeneralManager.GetCurrentCompanyCode
      'rObjRCS.Action = "UPDATE"
      rObjRCS.Action = GeneralManager.GetRequestReactivate
      'Call RCSDB.UpdateUserStatus(rObjRCS, objMessage)
      objMessage = RCSManager.InsertUpdateUser(rObjRCS)
      'Dim objHistory As SystemAccess = New SystemAccess
      'objHistory.Company_Code = rObjRCS.Company_Code
      'objHistory.System_Code = rObjRCS.System_Code
      'objHistory.User_ID_Value = rObjRCS.User_ID
      'objHistory.Request_Type = GeneralManager.GetRequestModify
      'objHistory.Status_Value = rObjRCS.Status_User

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

    dtsThis = RCSDB.GetUserListByReportingTo(rStrSystemCode, rStrRequesterID, objMessage)

    Return dtsThis

  End Function

  Public Shared Function TransferUser(ByVal rObjRCS As RCS) As MessageObject
    Dim objMessage As MessageObject = Nothing
    'Dim objUser As RCS
    Dim intUserID As Integer = rObjRCS.User_ID
    Dim intLiveUserID As Integer = 0
    Try
      'Transfer RCS User
      rObjRCS.Action = "UPDATE"
      'intLiveUserID = RCSDB.GetUserIDByADAccount(rObjRCS.System_Code, "", rObjRCS.Account_Name, objMessage)
      'intLiveUserID = RCSManager.GetUserIDByEmployeeID(rObjRCS.System_Code, rObjRCS.Employee_ID, objMessage)
      intLiveUserID = RCSDB.GetUserIDByEmployeeID(rObjRCS.System_Code, "", rObjRCS.Employee_ID, GeneralManager.GetConnectionString, objMessage)
      If intLiveUserID = 0 Then
        rObjRCS.Action = "INSERT"
      Else
        rObjRCS.User_ID = intLiveUserID
      End If

      'objUser = RCSManager.GetUser(rObjRCS.System_Code, "", rObjRCS.User_ID, objMessage)
      'If objUser Is Nothing Then
      '  rObjRCS.Action = "INSERT"
      'Else
      '  If objUser.User_ID = 0 Then
      '    rObjRCS.Action = "INSERT"
      '  End If
      'End If
      rObjRCS.Source_Table_Type = ""
      RCSDB.InsertUpdateUser(rObjRCS, GeneralManager.GetConnectionString, objMessage)
      'If rObjRCS.User_ID <> intUserID Then
      '  SystemAccessManager.UpdateHistory(rObjRCS.System_Code, intUserID, rObjRCS.User_ID)
      'End If
      rObjRCS.Source_Table_Type = GeneralManager.GetTemporaryTable
      rObjRCS.User_ID = intUserID
      RCSDB.DeleteUser(rObjRCS, False, objMessage)
      objMessage = ApprovalManager.DeleteApproval(rObjRCS.System_Code, rObjRCS.Employee_ID)
      Return objMessage
    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function GetHODUserList(ByVal rStrSystemCode As String) As DataSet

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master list.                                               ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------

    Dim objMessage As MessageObject = Nothing

    Dim dtsThis As DataSet = Nothing
    objMessage = New MessageObject()
    dtsThis = RCSDB.GetHODUserList(rStrSystemCode, objMessage)
    Return dtsThis

  End Function

#End Region

#Region "Public Functions (Department)"

  Public Shared Function InsertUpdateDepartment(ByVal rObjRCS As RCS, ByVal rStrConnString As String) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Server insertion/updating.                             ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing
    Dim objMessageResult As MessageObject = Nothing
    Dim objApproval As Approval = Nothing
    Dim objRCSLive As RCS = Nothing
    Dim objRCSTemp As RCS = Nothing

    Dim objUser As User = Nothing
    Dim strApprovalRequest As String = ""
    Dim strEmailFrom As String = ""
    Dim strEmailRecepient As String = ""
    Dim strEmailSubject As String = ""
    Dim strEmailMessage As String = ""
    Try

      objMessage = New MessageObject()
      objMessageResult = New MessageObject()
      rObjRCS.Created_ByName = GeneralManager.GetCurrentUserID
      rObjRCS.LastUpdated_ByName = GeneralManager.GetCurrentUserID
      objUser = UserManager.GetUser(GeneralManager.GetCurrentUserID, rStrConnString, objMessage)
      If objUser IsNot Nothing Then
        rObjRCS.Created_By = 1
        rObjRCS.LastUpdated_By = 1
      End If
      Dim objSystemAccess As SystemAccess
      objSystemAccess = SystemAccessManager.GetServer(rObjRCS.System_Code, rStrConnString, objMessage)
      objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval



      Call RCSDB.InsertUpdateDepartment(rObjRCS, rStrConnString, objMessageResult)
      If objMessageResult.MsgCode <> "" Then Return objMessageResult


      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function UpdateRCSDepartment(ByVal rStrRCSSystemCode As String, ByVal rStrDepartmentText As String, Optional ByVal rIntDepartmentID As Integer = 0) As Integer
    Dim intDepartment As Integer = 0
    Dim lstDepartmentMaster As List(Of RCS) = New List(Of RCS)
    Dim objMessage As New MessageObject

    If rIntDepartmentID > 0 Then
      'update by id
      Dim objDepartment As RCS = New RCS
      objDepartment.Department_ID = rIntDepartmentID
      objDepartment.Department_Desc = rStrDepartmentText
      objDepartment.System_Code = rStrRCSSystemCode
      objDepartment.Action = "UPDATE"
      objDepartment.Status_User = True
      RCSManager.InsertUpdateDepartment(objDepartment, GeneralManager.GetConnectionString)
      intDepartment = rIntDepartmentID
    Else
      'update by text
      lstDepartmentMaster = RCSManager.GetDepartments(rStrRCSSystemCode, rStrDepartmentText, objMessage, "")
      If lstDepartmentMaster.Count > 0 Then
        intDepartment = lstDepartmentMaster(0).Department_ID
      Else
        Dim objDepartment As RCS = New RCS
        objDepartment.Department_Desc = rStrDepartmentText
        objDepartment.System_Code = rStrRCSSystemCode
        objDepartment.Action = "INSERT"
        objDepartment.Status_User = True
        RCSManager.InsertUpdateDepartment(objDepartment, GeneralManager.GetConnectionString)
        lstDepartmentMaster = RCSManager.GetDepartments(rStrRCSSystemCode, rStrDepartmentText, objMessage, "")
        If lstDepartmentMaster.Count > 0 Then intDepartment = lstDepartmentMaster(0).Department_ID
      End If
    End If
    Return intDepartment
  End Function

  Public Shared Function GetDepartmentList(ByVal rStrSystemCode As String) As DataSet

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master list.                                               ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------


    Dim objMessage As MessageObject = Nothing

    Dim dtsThis As DataSet = Nothing

    objMessage = New MessageObject()

    dtsThis = RCSDB.GetDepartmentList(rStrSystemCode, objMessage)
    Return dtsThis

  End Function

  Public Shared Function GetDepartments(ByVal rStrSystemCode As String, ByVal rStrDepartmentName As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of RCS)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Server browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim lstRCS As List(Of RCS) = New List(Of RCS)

    Try

      rObjMessage = New MessageObject()
      lstRCS = GetDepartments(rStrSystemCode, rStrDepartmentName, GeneralManager.GetConnectionString, rObjMessage, rStrSort)
      Return lstRCS

    Catch ex As Exception
      Return lstRCS
      Throw
    End Try

  End Function

  Public Shared Function GetDepartments(ByVal rStrSystemCode As String, ByVal rStrDepartmentName As String, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of RCS)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Server browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim lstRCS As List(Of RCS) = New List(Of RCS)

    Try

      rObjMessage = New MessageObject()
      lstRCS = RCSDB.GetDepartments(rStrSystemCode, rStrDepartmentName, rStrConnString, rObjMessage, rStrSort)
      Return lstRCS

    Catch ex As Exception
      Return lstRCS
      Throw
    End Try

  End Function

#End Region

#Region "Public Functions (Company)"

  Public Shared Function GetCompanyList(ByVal rStrSystemCode As String) As DataSet

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master list.                                               ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------


    Dim objMessage As MessageObject = Nothing

    Dim dtsThis As DataSet = Nothing

    objMessage = New MessageObject()

    dtsThis = RCSDB.GetCompanyList(rStrSystemCode, objMessage)
    Return dtsThis

  End Function

  Public Shared Function GetCompanys(ByVal rStrSystemCode As String, ByVal rStrCompanyName As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of RCS)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Server browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim lstRCS As List(Of RCS) = New List(Of RCS)

    Try

      rObjMessage = New MessageObject()
      lstRCS = RCSDB.GetCompanys(rStrSystemCode, rStrCompanyName, rObjMessage, rStrSort)
      Return lstRCS

    Catch ex As Exception
      Return lstRCS
      Throw
    End Try

  End Function

#End Region

#Region "Public Functions (Role)"

    Public Shared Function GetRoleList(ByVal rStrSystemCode As String) As DataSet

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds master list.                                               ---
        '---  2. Please note that cache is being used.                                         ---
        '-----------------------------------------------------------------------------------------

        Dim objMessage As MessageObject = Nothing

        Dim dtsThis As DataSet = Nothing

        objMessage = New MessageObject()

        dtsThis = RCSDB.GetRoleList(rStrSystemCode, objMessage)
        Return dtsThis

    End Function

    Public Shared Function GetRoleListItem(ByVal rStrSystemCode As String, ByVal rIntRoleID As Integer) As DataSet

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds master list.                                               ---
        '---  2. Please note that cache is being used.                                         ---
        '-----------------------------------------------------------------------------------------

        Dim objMessage As MessageObject = Nothing

        Dim dtsThis As DataSet = Nothing

        objMessage = New MessageObject()

        dtsThis = RCSDB.GetRoleListItem(rStrSystemCode, rIntRoleID, objMessage)
        Return dtsThis

    End Function

    Public Shared Function GetRoles(ByVal rStrSystemCode As String, ByVal rStrRoleName As String, ByVal rStrRoleDesc As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of RCS)

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds Server browse.                                            ---
        '-----------------------------------------------------------------------------------------

        Dim lstRCS As List(Of RCS) = New List(Of RCS)

        Try

            rObjMessage = New MessageObject()
            lstRCS = GetRoles(rStrSystemCode, rStrRoleName, rStrRoleDesc, GeneralManager.GetConnectionString, rObjMessage, rStrSort)
            Return lstRCS

        Catch ex As Exception
            Return lstRCS
            Throw
        End Try

    End Function


    Public Shared Function GetRoles(ByVal rStrSystemCode As String, ByVal rStrRoleName As String, ByVal rStrRoleDesc As String, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of RCS)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Server browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim lstRCS As List(Of RCS) = New List(Of RCS)

    Try

      rObjMessage = New MessageObject()
      lstRCS = RCSDB.GetRoles(rStrSystemCode, rStrRoleName, rStrRoleDesc, rStrConnString, rObjMessage, rStrSort)
      Return lstRCS

    Catch ex As Exception
      Return lstRCS
      Throw
    End Try

  End Function

  Public Shared Function GetRole(ByVal rStrSystemCode As String, ByVal rIntRoleID As Integer, ByRef rObjMessage As MessageObject) As RCS

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a Server record.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objRCS As RCS = Nothing

    Try

      rObjMessage = New MessageObject()
      objRCS = RCSDB.GetRole(rStrSystemCode, rIntRoleID, rObjMessage)
      Return objRCS

    Catch ex As Exception
      Return objRCS
      Throw
    End Try

  End Function

  Public Shared Function InsertUpdateRole(ByVal rObjRCS As RCS) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Server insertion/updating.                             ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing
    Dim objMessageResult As MessageObject = Nothing
    Dim objUser As User = Nothing

    Try

      objMessage = New MessageObject()
      objMessageResult = New MessageObject()
      rObjRCS.Created_ByName = GeneralManager.GetCurrentUserID
      rObjRCS.LastUpdated_ByName = GeneralManager.GetCurrentUserID
      objUser = UserManager.GetUser(GeneralManager.GetCurrentUserID, objMessage)
      If objUser IsNot Nothing Then
        rObjRCS.Created_By = 1
        rObjRCS.LastUpdated_By = 1
      End If
      Dim objSystemAccess As SystemAccess
      objSystemAccess = SystemAccessManager.GetServer(rObjRCS.System_Code, objMessage)

      Call RCSDB.InsertUpdateRole(rObjRCS, objMessageResult)

      '--- release lock
      If (rObjRCS.Action = "UPDATE") Then
        objLocking = New Locking()
        objLocking.Company_Code = GeneralManager.GetCurrentCompanyCode
        objLocking.Section_ID = rObjRCS.Section_ID
        objLocking.Record_ID = rObjRCS.User_ID
        Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      End If
      If objMessage.MsgCode = "" Then
        objMessage = objMessageResult
      End If
      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function DeleteRole(ByVal rObjRCS As RCS) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs user deletion.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing
    Dim objUser As User = Nothing

    Dim objSystemAccess As SystemAccess

    Try

      objMessage = New MessageObject()
      objSystemAccess = SystemAccessManager.GetServer(rObjRCS.System_Code, objMessage)

      rObjRCS.Created_ByName = GeneralManager.GetCurrentUserID
      rObjRCS.LastUpdated_ByName = GeneralManager.GetCurrentUserID
      objUser = UserManager.GetUser(GeneralManager.GetCurrentUserID, objMessage)
      If objUser IsNot Nothing Then
        rObjRCS.Created_By = 1
        rObjRCS.LastUpdated_By = 1
      End If
      rObjRCS.Status_User = False
      Call RCSDB.DeleteRole(rObjRCS, objMessage)

      Return objMessage
    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

#End Region

End Class
