Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Data.SqlClient.SqlTransaction
Imports System.IO
Imports System.Text

Public Class ExternalManager
  Inherits BaseUserManager

#Region "Constructors"

  Public Sub New()
  End Sub

#End Region

#Region "Public Methods (User)"

    Public Shared Function GetUsers(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByVal rStrUserName As String, ByVal rStrEmail As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String, Optional ByVal includeRole As Boolean = False) As List(Of External)

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds Server browse.                                            ---
        '-----------------------------------------------------------------------------------------

        Dim lstExternal As List(Of External) = New List(Of External)

        Try

            rObjMessage = New MessageObject()
            lstExternal = ExternalDB.GetUsers(GeneralManager.GetCurrentCompanyCode, rStrSystemCode, rStrSourceTableType, rStrUserID, rStrUserName, rStrEmail, rStrStatus, rObjMessage, rStrSort, includeRole)
            Return lstExternal

        Catch ex As Exception
            Return lstExternal
            Throw
        End Try

    End Function

    Public Shared Function GetUser(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject) As External

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a Server record.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objExternal As External = Nothing

    Try

      rObjMessage = New MessageObject()
      objExternal = ExternalDB.GetUser(GeneralManager.GetCurrentCompanyCode, rStrSystemCode, rStrSourceTableType, rStrUserID, rObjMessage)
      Return objExternal

    Catch ex As Exception
      Return objExternal
      Throw
    End Try

  End Function

  Public Shared Function GetUserByEmployeeID(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrEmpID As String, ByRef rObjMessage As MessageObject) As External

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a Server record.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objExternal As External = Nothing

    Try

      rObjMessage = New MessageObject()
      objExternal = ExternalDB.GetUserByEmployeeID(GeneralManager.GetCurrentCompanyCode, rStrSystemCode, rStrSourceTableType, rStrEmpID, rObjMessage)
      Return objExternal

    Catch ex As Exception
      Return objExternal
      Throw
    End Try

  End Function

  Public Shared Function InsertUpdateUser(ByVal rObjExternal As External) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Server insertion/updating.                             ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing
    Dim objApproval As Approval = Nothing
    Dim objExternalLive As External = Nothing
    Dim objExternalTemp As External = Nothing

    Dim objUser As User = Nothing
    Dim strApprovalRequest As String = ""
    Dim blnReactivateUser As Boolean = False
    Dim strEmailFrom As String = ""
    Dim strEmailRecepient As String = ""
    Dim strEmailSubject As String = ""
    Dim strEmailMessage As String = ""
    Dim rdmClass As New Random()
    Dim blnCopyGroup As Boolean = False
    Try

      objMessage = New MessageObject()
      rObjExternal.Created_By = GeneralManager.GetCurrentUserID
      rObjExternal.LastUpdated_By = GeneralManager.GetCurrentUserID
      rObjExternal.Company_Code = GeneralManager.GetCurrentCompanyCode
      Dim objSystemAccess As SystemAccess
      objSystemAccess = SystemAccessManager.GetServer(rObjExternal.System_Code, objMessage)


      If rObjExternal.Action = GeneralManager.GetRequestReactivate Then
        blnReactivateUser = True
        rObjExternal.Action = "UPDATE"
      End If


      ' Insert/Update to Temp Table
      If rObjExternal.Action = "INSERT" Then
        'INSERT 
        strApprovalRequest = GeneralManager.GetRequestNew
        rObjExternal.Source_Table_Type = GeneralManager.GetTemporaryTable
        objExternalTemp = GetUser(rObjExternal.System_Code, GeneralManager.GetTemporaryTable, rObjExternal.User_ID, objMessage)
        objExternalLive = GetUser(rObjExternal.System_Code, "", rObjExternal.User_ID, objMessage)
        If objExternalLive IsNot Nothing Then
          If objExternalLive.User_ID <> "" Then
            objMessage.MsgCode = "DuplicationRecordUser"
            objMessage.MsgType = "W"
            Return objMessage
          End If
        End If
        If objExternalTemp IsNot Nothing Then
          If objExternalTemp.User_ID <> "" Then
            objMessage.MsgCode = "DuplicationRecordUser"
            objMessage.MsgType = "W"
            Return objMessage
          End If
        End If
      Else
        strApprovalRequest = GeneralManager.GetRequestModify
        'UPDATE 
        If rObjExternal.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          'UPDATE, from TEMP screen
          rObjExternal.Action = "UPDATE"
          rObjExternal.Source_Table_Type = GeneralManager.GetTemporaryTable
        Else
          'UPDATE, from Actual screen
          objExternalTemp = GetUser(rObjExternal.System_Code, GeneralManager.GetTemporaryTable, rObjExternal.User_ID, objMessage)
          If objExternalTemp.User_ID <> "" Then
            'User is already on TEMP TABLE
            rObjExternal.Action = "UPDATE"
            rObjExternal.Source_Table_Type = GeneralManager.GetTemporaryTable
          Else
            rObjExternal.Action = "INSERT"
            objExternalLive = GetUser(rObjExternal.System_Code, "", rObjExternal.User_ID, objMessage)
            If objExternalLive IsNot Nothing Then
              rObjExternal.Created_By = objExternalLive.Created_By
              rObjExternal.Creation_Date = objExternalLive.Creation_Date
            End If
            rObjExternal.Source_Table_Type = GeneralManager.GetTemporaryTable
            blnCopyGroup = True
          End If
        End If
      End If
      'End If

      Call ExternalDB.InsertUpdateUser(rObjExternal, objMessage)
      If objMessage.MsgCode <> "" Then Return objMessage

      Dim strEmpID As String
      Dim strUserID As String
      Dim strApprovalForm As String

      Dim objSystemUserManager As BaseUserManager = BaseUserManager.GetInstance(objSystemAccess)
      Dim objSystemUser As BaseUser = objSystemUserManager.GetSystemUser(GeneralManager.GetTemporaryTable, rObjExternal.User_ID, objMessage)

      strEmpID = objSystemUser.Employee_ID
      strUserID = objSystemUser.User_ID
      strApprovalForm = objSystemUser.Approval_Form

      Dim objRequest As SystemAccess = Nothing
      'save approval form
      If strApprovalForm <> "" And rObjExternal.Action <> "INSERT" Then
        objRequest = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, strEmpID, "", "", objMessage)
        If objRequest IsNot Nothing Then ReportManager.SaveSystemApprovalForm(objSystemAccess, strApprovalForm, objRequest.Request_ID, strEmpID, strUserID)
      End If


      Dim strRequestID As String = ""
      objSystemAccess.User_ID = rObjExternal.User_ID
      If rObjExternal.Action = "INSERT" And rObjExternal.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        objSystemAccess.Employee_ID = rObjExternal.Employee_ID
        objSystemAccess.Request_Type = strApprovalRequest
        If blnReactivateUser = True Then
          objSystemAccess.Request_Type = GeneralManager.GetRequestReactivate
        End If
        objSystemAccess.Requested_Effective_Date = IIf(rObjExternal.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjExternal.Effective_Date & " " & rObjExternal.Effective_Time)
        objSystemAccess.Request_Status = GeneralManager.GetRequestStatusNew
        objSystemAccess.Request_Remarks = rObjExternal.Request_Remarks
        objMessage = SystemAccessManager.InsertRequest(objSystemAccess)
        strRequestID = objMessage.ReturnKey
      ElseIf rObjExternal.Action = "UPDATE" And rObjExternal.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        If rObjExternal.Request_ID = "" Then
          Dim objLastRequest As SystemAccess = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, rObjExternal.Employee_ID, objSystemAccess.Request_Type, "", objMessage)
          If objLastRequest IsNot Nothing Then rObjExternal.Request_ID = objLastRequest.Request_ID
        End If
        objSystemAccess.Request_ID = rObjExternal.Request_ID
        objSystemAccess.Requested_Effective_Date = rObjExternal.Effective_Date & " " & rObjExternal.Effective_Time
        objSystemAccess.Request_Remarks = rObjExternal.Request_Remarks

        SystemAccessManager.UpdateRequestEffectiveDate(objSystemAccess)
        objSystemAccess.Status = GeneralManager.GetStatusActive
        objSystemAccess.Request_Status = GeneralManager.GetRequestStatusNew
        SystemAccessManager.UpdateRequestStatus(objSystemAccess, "")
      End If
      If objMessage.MsgCode <> "" Then Return objMessage
      If objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval And rObjExternal.Action = "INSERT" Then
        Dim objHistory As SystemAccess = New SystemAccess
        objHistory.Company_Code = rObjExternal.Company_Code
        objHistory.System_Code = rObjExternal.System_Code
        objHistory.User_ID_Value = rObjExternal.User_ID
        If strApprovalRequest = GeneralManager.GetRequestNew Then
          objHistory.Request_Type = GeneralManager.GetRequestNew
        ElseIf blnReactivateUser = True Then
          objHistory.Request_Type = GeneralManager.GetRequestReactivate
        Else
          objHistory.Request_Type = GeneralManager.GetRequestModify
        End If
        objHistory.Status_Value = rObjExternal.Status_User

        objMessage = SystemAccessManager.InsertHistory(objHistory, rObjExternal.Effective_Date, rObjExternal.Effective_Time)
      End If

      '--- release lock
      If (rObjExternal.Action = "UPDATE") Then
        objLocking = New Locking()
        objLocking.Company_Code = GeneralManager.GetCurrentCompanyCode
        objLocking.Section_ID = rObjExternal.Section_ID
        objLocking.Record_ID = rObjExternal.User_ID
        Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      End If

      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function


  Public Shared Function InsertUpdateUserWithoutApproval(ByVal rObjExternal As External) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Server browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim lstSystemAccess As List(Of SystemAccess) = New List(Of SystemAccess)
    Dim objMessage As MessageObject = New MessageObject
    Try

      objMessage = New MessageObject()
      objMessage = InsertUpdateUserWithoutApproval(rObjExternal, GeneralManager.GetConnectionString, "")
      Return objMessage

    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function InsertUpdateUserWithoutApproval(ByVal rObjExternal As External, ByVal rStrConnString As String, ByVal rStrEmailPrefix As String) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Server insertion/updating.                             ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing
    Dim objApproval As Approval = Nothing
    Dim objExternalLive As External = Nothing
    Dim objExternalTemp As External = Nothing

    Dim objUser As User = Nothing
    Dim strApprovalRequest As String = ""
    Dim blnReactivateUser As Boolean = False
    Dim strEmailFrom As String = ""
    Dim strEmailRecepient As String = ""
    Dim strEmailSubject As String = ""
    Dim strEmailMessage As String = ""
    Dim rdmClass As New Random()
    Dim blnCopyGroup As Boolean = False
    Try

      objMessage = New MessageObject()
      rObjExternal.Created_By = GeneralManager.GetCurrentUserID
      rObjExternal.LastUpdated_By = GeneralManager.GetCurrentUserID
      rObjExternal.Company_Code = GeneralManager.GetCurrentCompanyCode
      Dim objSystemAccess As SystemAccess
      objSystemAccess = SystemAccessManager.GetServer(rObjExternal.System_Code, objMessage)


      If rObjExternal.Action = GeneralManager.GetRequestReactivate Then
        blnReactivateUser = True
        rObjExternal.Action = "UPDATE"
      End If


      ' Insert/Update to Temp Table
      If rObjExternal.Action = "INSERT" Then
        'INSERT 
        strApprovalRequest = GeneralManager.GetRequestNew
        rObjExternal.Source_Table_Type = GeneralManager.GetTemporaryTable
        objExternalTemp = GetUser(rObjExternal.System_Code, GeneralManager.GetTemporaryTable, rObjExternal.User_ID, objMessage)
        objExternalLive = GetUser(rObjExternal.System_Code, "", rObjExternal.User_ID, objMessage)
        If objExternalLive IsNot Nothing Then
          If objExternalLive.User_ID <> "" Then
            objMessage.MsgCode = "DuplicationRecordUser"
            objMessage.MsgType = "W"
            Return objMessage
          End If
        End If
        If objExternalTemp IsNot Nothing Then
          If objExternalTemp.User_ID <> "" Then
            objMessage.MsgCode = "DuplicationRecordUser"
            objMessage.MsgType = "W"
            Return objMessage
          End If
        End If
      Else
        strApprovalRequest = GeneralManager.GetRequestModify
        'UPDATE 
        If rObjExternal.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          'UPDATE, from TEMP screen
          rObjExternal.Action = "UPDATE"
          rObjExternal.Source_Table_Type = GeneralManager.GetTemporaryTable
        Else
          'UPDATE, from Actual screen
          objExternalTemp = GetUser(rObjExternal.System_Code, GeneralManager.GetTemporaryTable, rObjExternal.User_ID, objMessage)
          If objExternalTemp.User_ID <> "" Then
            'User is already on TEMP TABLE
            rObjExternal.Action = "UPDATE"
            rObjExternal.Source_Table_Type = GeneralManager.GetTemporaryTable
          Else
            rObjExternal.Action = "INSERT"
            objExternalLive = GetUser(rObjExternal.System_Code, "", rObjExternal.User_ID, objMessage)
            If objExternalLive IsNot Nothing Then
              rObjExternal.Created_By = objExternalLive.Created_By
              rObjExternal.Creation_Date = objExternalLive.Creation_Date
            End If
            rObjExternal.Source_Table_Type = GeneralManager.GetTemporaryTable
            blnCopyGroup = True
          End If
        End If
      End If
      'End If

      Call ExternalDB.InsertUpdateUser(rObjExternal, objMessage)
      If objMessage.MsgCode <> "" Then Return objMessage

      Dim strEmpID As String
      Dim strUserID As String
      Dim strApprovalForm As String

      Dim objSystemUserManager As BaseUserManager = BaseUserManager.GetInstance(objSystemAccess)
      Dim objSystemUser As BaseUser = objSystemUserManager.GetSystemUser(GeneralManager.GetTemporaryTable, rObjExternal.User_ID, objMessage)

      strEmpID = objSystemUser.Employee_ID
      strUserID = objSystemUser.User_ID
      strApprovalForm = objSystemUser.Approval_Form

      Dim objRequest As SystemAccess = Nothing
      'save approval form
      'If strApprovalForm <> "" And rObjExternal.Action <> "INSERT" Then
      '  objRequest = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, strEmpID, "", "", objMessage)
      '  If objRequest IsNot Nothing Then ReportManager.SaveSystemApprovalForm(objSystemAccess, strApprovalForm, objRequest.Request_ID, strEmpID, strUserID)
      'End If


      Dim strRequestID As String = ""
      objSystemAccess.User_ID = rObjExternal.User_ID
      objSystemAccess.Employee_ID = rObjExternal.Employee_ID
      objSystemAccess.Request_Type = strApprovalRequest
      If blnReactivateUser = True Then
        objSystemAccess.Request_Type = GeneralManager.GetRequestReactivate
      End If
      objSystemAccess.Requested_Effective_Date = IIf(rObjExternal.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjExternal.Effective_Date & " " & rObjExternal.Effective_Time)
      objSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingEffectiveDate
      objSystemAccess.Previous_Status = GeneralManager.GetRequestStatusNew
      objSystemAccess.Request_Remarks = rObjExternal.Request_Remarks
      objMessage = SystemAccessManager.InsertRequest(objSystemAccess)
      strRequestID = objMessage.ReturnKey

      If objMessage.MsgCode <> "" Then Return objMessage
      'If objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval And rObjExternal.Action = "INSERT" Then
      Dim objHistory As SystemAccess = New SystemAccess
      objHistory.Company_Code = rObjExternal.Company_Code
      objHistory.System_Code = rObjExternal.System_Code
      objHistory.User_ID_Value = rObjExternal.User_ID
      If strApprovalRequest = GeneralManager.GetRequestNew Then
        objHistory.Request_Type = GeneralManager.GetRequestNew
      Else
        objHistory.Request_Type = GeneralManager.GetRequestModify
      End If
      objHistory.Status_Value = rObjExternal.Status_User

      objMessage = SystemAccessManager.InsertHistory(objHistory, rObjExternal.Effective_Date, rObjExternal.Effective_Time)
      ' End If

      '--- release lock
      If (rObjExternal.Action = "UPDATE") Then
        objLocking = New Locking()
        objLocking.Company_Code = GeneralManager.GetCurrentCompanyCode
        objLocking.Section_ID = rObjExternal.Section_ID
        objLocking.Record_ID = rObjExternal.User_ID
        Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      End If

      Return objMessage

    Catch ex As SqlException
      Return objMessage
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
      ExternalDB.UpdateEffectiveDate(rObjUser, rStrConnString, objMessage)

      Return objMessage
    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function


  Public Shared Function SubmitUser(ByVal rObjExternal As External) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Server insertion/updating.                             ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing
    Dim objApproval As Approval = Nothing
    Dim objExternalTemp As External = Nothing
    Dim objExternalLive As External = Nothing
    Dim objUser As User = Nothing
    Dim strApprovalRequest As String = ""
    Dim strEmailFrom As String = ""
    Dim strEmailRecepient As String = ""
    Dim strEmailSubject As String = ""
    Dim strEmailMessage As String = ""
    Dim strEmailCC As String = ""

    Try

      objMessage = New MessageObject()
      rObjExternal.Created_By = GeneralManager.GetCurrentUserID
      rObjExternal.LastUpdated_By = GeneralManager.GetCurrentUserID
      rObjExternal.Company_Code = GeneralManager.GetCurrentCompanyCode
      Dim objSystemAccess As SystemAccess
      objSystemAccess = SystemAccessManager.GetServer(rObjExternal.System_Code, objMessage)

      If rObjExternal.Action = "UPDATE" Then
        strApprovalRequest = GeneralManager.GetRequestModify
      Else
        strApprovalRequest = GeneralManager.GetRequestNew
      End If

      'UPDATE 
      If rObjExternal.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        'UPDATE, from TEMP screen
        rObjExternal.Action = "UPDATE"
        rObjExternal.Source_Table_Type = GeneralManager.GetTemporaryTable
      Else
        'UPDATE, from Actual screen
        objExternalTemp = GetUser(rObjExternal.System_Code, GeneralManager.GetTemporaryTable, rObjExternal.User_ID, objMessage)
        If objExternalTemp.User_ID <> "" Then
          'User is already on TEMP TABLE
          rObjExternal.Action = "UPDATE"
          rObjExternal.Source_Table_Type = GeneralManager.GetTemporaryTable
        Else
          rObjExternal.Action = "INSERT"
          objExternalLive = GetUser(rObjExternal.System_Code, "", rObjExternal.User_ID, objMessage)
          If objExternalLive IsNot Nothing Then
            rObjExternal.Created_By = objExternalLive.Created_By
            rObjExternal.Creation_Date = objExternalLive.Creation_Date
          End If
          rObjExternal.Source_Table_Type = GeneralManager.GetTemporaryTable

        End If
      End If

      Call ExternalDB.InsertUpdateUser(rObjExternal, objMessage)

      Dim strEmpID As String
      Dim strUserID As String
      Dim strApprovalForm As String

      Dim objSystemUserManager As BaseUserManager = BaseUserManager.GetInstance(objSystemAccess)
      Dim objSystemUser As BaseUser = objSystemUserManager.GetSystemUser(GeneralManager.GetTemporaryTable, rObjExternal.User_ID, objMessage)

      strEmpID = objSystemUser.Employee_ID
      strUserID = objSystemUser.User_ID
      strApprovalForm = objSystemUser.Approval_Form

      Dim objRequest As SystemAccess = Nothing
      'save approval form
      If strApprovalForm <> "" And rObjExternal.Action <> "INSERT" Then
        objRequest = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, strEmpID, "", "", objMessage)
        If objRequest IsNot Nothing Then
          objSystemAccess.OnBehalf_By = objRequest.OnBehalf_By
          ReportManager.SaveSystemApprovalForm(objSystemAccess, strApprovalForm, objRequest.Request_ID, strEmpID, strUserID)
        End If
      End If


      Dim strRequestID As String = ""
      objSystemAccess.User_ID = rObjExternal.User_ID
      objSystemAccess.Employee_ID = rObjExternal.Employee_ID

      If objMessage.MsgCode = "" Then
        If objExternalTemp IsNot Nothing Then
          objSystemAccess.Previous_Status = objExternalTemp.Approval_Status
        End If

        If rObjExternal.Action = "INSERT" And rObjExternal.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          objSystemAccess.Employee_ID = rObjExternal.Employee_ID
          objSystemAccess.Request_Type = strApprovalRequest
          objSystemAccess.Requested_Effective_Date = IIf(rObjExternal.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjExternal.Effective_Date & " " & rObjExternal.Effective_Time)
          objSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval
          objSystemAccess.Request_Remarks = rObjExternal.Request_Remarks
          SystemAccessManager.InsertRequest(objSystemAccess)
          rObjExternal.Request_ID = objSystemAccess.Request_ID
        ElseIf rObjExternal.Action = "UPDATE" And rObjExternal.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          If rObjExternal.Request_ID = "" Then
            Dim objLastRequest As SystemAccess = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, rObjExternal.Employee_ID, objSystemAccess.Request_Type, "", objMessage)
            If objLastRequest IsNot Nothing Then
              objSystemAccess.OnBehalf_By = objLastRequest.OnBehalf_By
              rObjExternal.Request_ID = objLastRequest.Request_ID
            End If
          End If
          objSystemAccess.Request_ID = rObjExternal.Request_ID
          objSystemAccess.Request_By = objRequest.Request_By
          objSystemAccess.OnBehalf_By = objRequest.OnBehalf_By
          SystemAccessManager.VerifyUpdateRequester(objSystemAccess)

          objSystemAccess.Requested_Effective_Date = rObjExternal.Effective_Date & " " & rObjExternal.Effective_Time
          objSystemAccess.Request_Remarks = rObjExternal.Request_Remarks
          SystemAccessManager.UpdateRequestEffectiveDate(objSystemAccess)

          objSystemAccess.Status = GeneralManager.GetStatusActive
          objSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval
          SystemAccessManager.UpdateRequestStatus(objSystemAccess, "")
        End If



        BaseUserManager.InsertUpdateRequestUser(rObjExternal)
      End If

      '--- release lock
      'If (rObjExternal.Action = "UPDATE") Then
      objLocking = New Locking()
      objLocking.Company_Code = GeneralManager.GetCurrentCompanyCode
      objLocking.Section_ID = rObjExternal.Section_ID
      objLocking.Record_ID = rObjExternal.User_ID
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


  Public Shared Function DeleteUser(ByVal rObjExternal As External, ByVal rMassDisabled As Boolean) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs user deletion.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing
    Dim objExternalTemp As External = Nothing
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

      objExternalTemp = GetUser(rObjExternal.System_Code, "", rObjExternal.User_ID, objMessage)
      objSystemAccess = SystemAccessManager.GetServer(rObjExternal.System_Code, objMessage)
      rObjExternal.Created_By = GeneralManager.GetCurrentUserID
      rObjExternal.LastUpdated_By = GeneralManager.GetCurrentUserID
      rObjExternal.Company_Code = GeneralManager.GetCurrentCompanyCode
      If objExternalTemp IsNot Nothing Then
        rObjExternal.Created_By = objExternalTemp.Created_By
        rObjExternal.Creation_Date = objExternalTemp.Creation_Date
      End If


      Call ExternalDB.DeleteUser(rObjExternal, rMassDisabled, objMessage)

      If objMessage.MsgCode <> "" Then Return objMessage
      ' Delete User Roles
      objMessage = ExternalManager.DeleteUserRoles(rObjExternal.System_Code, rObjExternal.User_ID, rObjExternal.Source_Table_Type, objMessage)
      If objMessage.MsgCode <> "" Then Return objMessage
      ' Delete User Database
      objMessage = ExternalManager.DeleteUserDatabases(rObjExternal.System_Code, rObjExternal.User_ID, rObjExternal.Source_Table_Type, objMessage)

      If rObjExternal.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        'ApprovalManager.DeleteApproval(rObjExternal.System_Code, rObjExternal.User_ID)

        Dim objLastRequest As SystemAccess = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, rObjExternal.Employee_ID, "", "", objMessage)
        objLastRequest.Previous_Status = objLastRequest.Request_Status
        objLastRequest.Request_Status = GeneralManager.GetRequestStatusCancelled
        SystemAccessManager.UpdateRequestStatus(objLastRequest, "", rMassDisabled)

      Else
        If objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval And rMassDisabled = False Then

          Dim objHistory As SystemAccess = New SystemAccess
          objHistory.Company_Code = rObjExternal.Company_Code
          objHistory.System_Code = rObjExternal.System_Code
          objHistory.User_ID_Value = rObjExternal.User_ID
          objHistory.Request_Type = GeneralManager.GetRequestDelete
          objHistory.Status_Value = rObjExternal.Status_User

          objMessage = SystemAccessManager.InsertHistory(objHistory, rObjExternal.Effective_Date, rObjExternal.Effective_Time)
        End If
        objSystemAccess.User_ID = rObjExternal.User_ID
        objSystemAccess.Employee_ID = rObjExternal.Employee_ID
        If rMassDisabled = True Then
          objSystemAccess.Request_Type = GeneralManager.GetRequestDisable
          objSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingEffectiveDate
        Else
          objSystemAccess.Request_Type = GeneralManager.GetRequestDelete
          objSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval
        End If
        objSystemAccess.Requested_Effective_Date = IIf(rObjExternal.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjExternal.Effective_Date & " " & rObjExternal.Effective_Time)

        objSystemAccess.Request_Remarks = rObjExternal.Request_Remarks
        SystemAccessManager.InsertRequest(objSystemAccess)
      End If


      '--- release lock
      'If (rObjCMS.Action = "UPDATE") Then
      objLocking = New Locking()
      objLocking.Company_Code = GeneralManager.GetCurrentCompanyCode
      objLocking.Section_ID = rObjExternal.Section_ID
      objLocking.Record_ID = rObjExternal.User_ID
      Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      'End If
      Return objMessage
    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function ReactivateUser(ByVal rObjExternal As External) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs user deletion.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      rObjExternal.Company_Code = GeneralManager.GetCurrentCompanyCode
      rObjExternal.LastUpdated_By = GeneralManager.GetCurrentUserID
      rObjExternal.Status_User = GeneralManager.GetStatusActive
      'rObjExternal.Action = "UPDATE"
      rObjExternal.Action = GeneralManager.GetRequestReactivate
      objMessage = ExternalManager.InsertUpdateUser(rObjExternal)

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

    dtsThis = ExternalDB.GetUserListByReportingTo(rStrSystemCode, rStrRequesterID, objMessage)

    Return dtsThis

  End Function

  Public Shared Function TransferUser(ByVal rObjExternal As External) As MessageObject
    Dim objMessage As MessageObject = Nothing
    Dim objUser As External
    Try
      'Transfer External User
      Dim lstUserGroupTemp As List(Of External) = New List(Of External)
      Dim lstUserGroup As List(Of External) = New List(Of External)
      Dim objUserGroup As External
      lstUserGroup = ExternalManager.GetUserRoles(rObjExternal.System_Code, rObjExternal.User_ID, "", objMessage, "")
      lstUserGroupTemp = ExternalManager.GetUserRoles(rObjExternal.System_Code, rObjExternal.User_ID, GeneralManager.GetTemporaryTable, objMessage, "")
      For i = 0 To lstUserGroup.Count - 1
        objUserGroup = lstUserGroup(i)
        ExternalDB.DeleteUserRole(objUserGroup, objMessage)
      Next

      Dim lstUserDatabaseTemp As List(Of External) = New List(Of External)
      Dim lstUserDatabase As List(Of External) = New List(Of External)
      Dim objUserDatabase As External
      lstUserDatabase = ExternalManager.GetUserDatabases(rObjExternal.System_Code, rObjExternal.User_ID, "", objMessage, "")
      lstUserDatabaseTemp = ExternalManager.GetUserDatabases(rObjExternal.System_Code, rObjExternal.User_ID, GeneralManager.GetTemporaryTable, objMessage, "")
      For i = 0 To lstUserDatabase.Count - 1
        objUserDatabase = lstUserDatabase(i)
        ExternalDB.DeleteUserDatabase(objUserDatabase, objMessage)
      Next

      rObjExternal.Action = "UPDATE"
      objUser = ExternalManager.GetUser(rObjExternal.System_Code, "", rObjExternal.User_ID, objMessage)
      If objUser Is Nothing Then
        rObjExternal.Action = "INSERT"
      Else
        If objUser.User_ID = "" Then
          rObjExternal.Action = "INSERT"
        End If
      End If
      rObjExternal.Source_Table_Type = ""
      ExternalDB.InsertUpdateUser(rObjExternal, objMessage)
      For i = 0 To lstUserGroupTemp.Count - 1
        objUserGroup = lstUserGroupTemp(i)
        objUserGroup = ExternalManager.GetUserRole(rObjExternal.System_Code, objUserGroup.User_ID, objUserGroup.UserRole_Code, GeneralManager.GetTemporaryTable, objMessage)
        objUserGroup.Source_Table_Type = ""
        objUserGroup.Action = "INSERT"
        ExternalDB.InsertUserRole(objUserGroup, GeneralManager.GetConnectionString, objMessage)
      Next
      For i = 0 To lstUserDatabaseTemp.Count - 1
        objUserDatabase = lstUserDatabaseTemp(i)
        objUserDatabase = ExternalManager.GetUserDatabase(rObjExternal.System_Code, objUserDatabase.User_ID, objUserDatabase.UserDatabase_Code, GeneralManager.GetTemporaryTable, objMessage)
        objUserDatabase.Source_Table_Type = ""
        objUserDatabase.Action = "INSERT"
        ExternalDB.InsertUserDatabase(objUserDatabase, objMessage)
      Next
      rObjExternal.Source_Table_Type = GeneralManager.GetTemporaryTable
      ExternalDB.DeleteUser(rObjExternal, False, objMessage)
      For i = 0 To lstUserGroupTemp.Count - 1
        objUserGroup = lstUserGroupTemp(i)
        objUserGroup = ExternalManager.GetUserRole(rObjExternal.System_Code, objUserGroup.User_ID, objUserGroup.UserRole_Code, GeneralManager.GetTemporaryTable, objMessage)
        objUserGroup.Source_Table_Type = GeneralManager.GetTemporaryTable
        ExternalDB.DeleteUserRole(objUserGroup, objMessage)
      Next
      For i = 0 To lstUserDatabaseTemp.Count - 1
        objUserDatabase = lstUserDatabaseTemp(i)
        objUserDatabase = ExternalManager.GetUserDatabase(rObjExternal.System_Code, objUserDatabase.User_ID, objUserDatabase.UserDatabase_Code, GeneralManager.GetTemporaryTable, objMessage)
        objUserDatabase.Source_Table_Type = GeneralManager.GetTemporaryTable
        ExternalDB.DeleteUserDatabase(objUserDatabase, objMessage)
      Next
      objMessage = ApprovalManager.DeleteApproval(rObjExternal.System_Code, rObjExternal.Employee_ID)
      Return objMessage
    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

#End Region

#Region "Public Methods (User Role)"

  Public Shared Function GetUserRoles(ByVal rStrSystemCode As String, ByVal rStrUserID As String, ByVal rStrSourceTableType As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of External)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds externalapp user role browse.                              ---
    '-----------------------------------------------------------------------------------------

    Dim lstExternal As List(Of External) = New List(Of External)

    Try

      rObjMessage = New MessageObject()
      lstExternal = ExternalDB.GetUserRoles(GeneralManager.GetCurrentCompanyCode, rStrSystemCode, rStrUserID, rStrSourceTableType, rObjMessage, rStrSort)
      Return lstExternal

    Catch ex As Exception
      Return lstExternal
      Throw
    End Try

  End Function

  Public Shared Function GetUserRole(ByVal rStrSystemCode As String, ByVal rStrUserID As String, ByVal rStrRoleCode As String, ByVal rStrSourceTableType As String, ByRef rObjMessage As MessageObject) As External

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds externalapp user role browse.                              ---
    '-----------------------------------------------------------------------------------------

    Dim objExternal As External = New External

    Try

      rObjMessage = New MessageObject()
      objExternal = ExternalDB.GetUserRole(GeneralManager.GetCurrentCompanyCode, rStrSystemCode, rStrUserID, rStrRoleCode, rStrSourceTableType, rObjMessage)
      Return objExternal

    Catch ex As Exception
      Return objExternal
      Throw
    End Try

  End Function

  Public Shared Function InsertUserRole(ByVal rObjExternal As External) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Server browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim objMessage As MessageObject = New MessageObject
    Try

      objMessage = New MessageObject()
      objMessage = InsertUserRole(rObjExternal, GeneralManager.GetConnectionString)
      Return objMessage

    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function


  Public Shared Function InsertUserRole(ByVal rObjExternal As External, ByVal rStrConnString As String) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs externalapp user role insertion/updating.               ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      rObjExternal.Created_By = GeneralManager.GetCurrentUserID
      rObjExternal.LastUpdated_By = GeneralManager.GetCurrentUserID
      Call ExternalDB.InsertUserRole(rObjExternal, rStrConnString, objMessage)

      Dim objSystemAccess As SystemAccess
      objSystemAccess = SystemAccessManager.GetServer(rObjExternal.System_Code, rStrConnString, objMessage)


      Dim strEmpID As String
      Dim strUserID As String
      Dim strApprovalForm As String

      Dim objSystemUserManager As BaseUserManager = BaseUserManager.GetInstance(objSystemAccess)
      Dim objSystemUser As BaseUser = objSystemUserManager.GetSystemUser(GeneralManager.GetTemporaryTable, rObjExternal.User_ID, objMessage, rStrConnString)

      strEmpID = objSystemUser.Employee_ID
      strUserID = objSystemUser.User_ID
      strApprovalForm = objSystemUser.Approval_Form

      Dim objRequest As SystemAccess = Nothing
      'save approval form
      If strApprovalForm <> "" Then
        objRequest = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, strEmpID, "", "", rStrConnString, objMessage)
        'If objRequest IsNot Nothing Then ReportManager.SaveSystemApprovalForm(objSystemAccess, strApprovalForm, objRequest.Request_ID, strEmpID, strUserID)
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
      Call ExternalDB.DeleteUserRoles(GeneralManager.GetCurrentCompanyCode, rStrSystemCode, rStrUserID, rStrSourceTableType, rObjMessage)

      Return objMessage

    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function DeleteUserRole(ByVal rObjExternal As External) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs externalapp user role deletion.                         ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      Call ExternalDB.DeleteUserRole(rObjExternal, objMessage)


      Dim objSystemAccess As SystemAccess
      objSystemAccess = SystemAccessManager.GetServer(rObjExternal.System_Code, objMessage)


      Dim strEmpID As String
      Dim strUserID As String
      Dim strApprovalForm As String

      Dim objSystemUserManager As BaseUserManager = BaseUserManager.GetInstance(objSystemAccess)
      Dim objSystemUser As BaseUser = objSystemUserManager.GetSystemUser(GeneralManager.GetTemporaryTable, rObjExternal.User_ID, objMessage)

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

    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

#End Region

#Region "Public Methods (User Database)"

  Public Shared Function GetUserDatabases(ByVal rStrSystemCode As String, ByVal rStrUserID As String, ByVal rStrSourceTableType As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of External)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds externalapp user Database browse.                              ---
    '-----------------------------------------------------------------------------------------

    Dim lstExternal As List(Of External) = New List(Of External)

    Try

      rObjMessage = New MessageObject()
      lstExternal = ExternalDB.GetUserDatabases(GeneralManager.GetCurrentCompanyCode, rStrSystemCode, rStrUserID, rStrSourceTableType, rObjMessage, rStrSort)
      Return lstExternal

    Catch ex As Exception
      Return lstExternal
      Throw
    End Try

  End Function

  Public Shared Function GetUserDatabase(ByVal rStrSystemCode As String, ByVal rStrUserID As String, ByVal rStrDatabaseCode As String, ByVal rStrSourceTableType As String, ByRef rObjMessage As MessageObject) As External

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds externalapp user Database browse.                              ---
    '-----------------------------------------------------------------------------------------

    Dim objExternal As External = New External

    Try

      rObjMessage = New MessageObject()
      objExternal = ExternalDB.GetUserDatabase(GeneralManager.GetCurrentCompanyCode, rStrSystemCode, rStrUserID, rStrDatabaseCode, rStrSourceTableType, rObjMessage)
      Return objExternal

    Catch ex As Exception
      Return objExternal
      Throw
    End Try

  End Function

  Public Shared Function InsertUserDatabase(ByVal rObjExternal As External) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs externalapp user Database insertion/updating.               ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      rObjExternal.Created_By = GeneralManager.GetCurrentUserID
      rObjExternal.LastUpdated_By = GeneralManager.GetCurrentUserID
      Call ExternalDB.InsertUserDatabase(rObjExternal, objMessage)

      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function DeleteUserDatabases(ByVal rStrSystemCode As String, ByVal rStrUserID As String, ByVal rStrSourceTableType As String, ByRef rObjMessage As MessageObject) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs externalapp user Database deletion.                         ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      Call ExternalDB.DeleteUserDatabases(GeneralManager.GetCurrentCompanyCode, rStrSystemCode, rStrUserID, rStrSourceTableType, rObjMessage)

      Return objMessage

    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function DeleteUserDatabase(ByVal rObjExternal As External) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs externalapp user Database deletion.                         ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      Call ExternalDB.DeleteUserDatabase(rObjExternal, objMessage)

      Return objMessage

    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

#End Region

#Region "Public Methods (Master User Role)"

  Public Shared Function GetMasterUserRoles(ByVal rStrSystemCode As String, ByVal rStrCode As String, ByVal rStrDescription As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of External)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master user role browse.                                   ---
    '-----------------------------------------------------------------------------------------

    Dim lstMaster As List(Of External) = New List(Of External)

    Try

      rObjMessage = New MessageObject()
      lstMaster = ExternalDB.GetMasterUserRoles(GeneralManager.GetCurrentCompanyCode, rStrSystemCode, rStrCode, rStrDescription, rStrStatus, rObjMessage, rStrSort)
      Return lstMaster

    Catch ex As Exception
      Return lstMaster
      Throw
    End Try

  End Function

  Public Shared Function GetMasterUserRole(ByVal rStrSystemCode As String, ByVal rStrCode As String, ByVal rStrSourceTable As String, ByRef rObjMessage As MessageObject) As External

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a master user role record.                                 ---
    '-----------------------------------------------------------------------------------------

    Dim objMaster As External = Nothing

    Try

      rObjMessage = New MessageObject()
      objMaster = ExternalDB.GetMasterUserRole(GeneralManager.GetCurrentCompanyCode, rStrSystemCode, rStrCode, rStrSourceTable, rObjMessage)

      Return objMaster

    Catch ex As Exception
      Return objMaster
      Throw
    End Try

  End Function

  Public Shared Function IsUserRoleUsed(ByVal rStrSystemCode As String, ByVal rStrCode As String, ByRef rObjMessage As MessageObject) As Boolean

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a master user role record.                                 ---
    '-----------------------------------------------------------------------------------------
    IsUserRoleUsed = False

    Try
      rObjMessage = New MessageObject()
      IsUserRoleUsed = ExternalDB.IsUserRoleUsed(GeneralManager.GetCurrentCompanyCode, rStrSystemCode, rStrCode, "", rObjMessage)
      If IsUserRoleUsed = False Then
        IsUserRoleUsed = ExternalDB.IsUserRoleUsed(GeneralManager.GetCurrentCompanyCode, rStrSystemCode, rStrCode, GeneralManager.GetTemporaryTable, rObjMessage)
      End If
    Catch ex As Exception

      Throw
    End Try

  End Function

  Public Shared Function InsertUpdateMasterUserRole(ByVal rObjMaster As External) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs master user role insertion/updating.                    ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      rObjMaster.Company_Code = GeneralManager.GetCurrentCompanyCode
      rObjMaster.UserRole_Code = If(GeneralManager.GetIsUpperCaseCodeConfig, UCase(rObjMaster.UserRole_Code), rObjMaster.UserRole_Code)
      rObjMaster.Created_By = GeneralManager.GetCurrentUserID
      rObjMaster.LastUpdated_By = GeneralManager.GetCurrentUserID

      Call ExternalDB.InsertUpdateMasterUserRole(rObjMaster, objMessage)

      '--- release lock
      If (rObjMaster.Action = "UPDATE") Then
        objLocking = New Locking()
        objLocking.Company_Code = rObjMaster.Company_Code
        objLocking.Section_ID = rObjMaster.Section_ID
        objLocking.Record_ID = rObjMaster.System_Code & "_" & rObjMaster.UserRole_Code
        Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      End If
      '--- end of releasing lock

      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function DeleteMasterUserRole(ByVal rObjMaster As External) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs user group deletion.                                    ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      rObjMaster.Company_Code = GeneralManager.GetCurrentCompanyCode
      Call ExternalDB.DeleteMasterUserRole(rObjMaster, objMessage)

      '--- release lock
      objLocking = New Locking()
      objLocking.Company_Code = rObjMaster.Company_Code
      objLocking.Section_ID = rObjMaster.Section_ID
      objLocking.Record_ID = rObjMaster.System_Code & "_" & rObjMaster.UserRole_Code
      Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      '--- end of releasing lock

      Return objMessage

    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function GetMasterUserRoleList(ByVal rStrSystemCode As String) As DataSet

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master list by parameter.                                  ---
    '-----------------------------------------------------------------------------------------

    Dim objMessage As MessageObject = Nothing
    Dim dtsThis As DataSet = Nothing

    objMessage = New MessageObject()

    dtsThis = ExternalDB.GetMasterUserRoleList(GeneralManager.GetCurrentCompanyCode, rStrSystemCode, objMessage)
    Return dtsThis

  End Function

#End Region

#Region "Public Methods (Master User Database)"

  Public Shared Function GetMasterUserDatabases(ByVal rStrSystemCode As String, ByVal rStrCode As String, ByVal rStrDescription As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of External)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master user Database browse.                                   ---
    '-----------------------------------------------------------------------------------------

    Dim lstMaster As List(Of External) = New List(Of External)

    Try

      rObjMessage = New MessageObject()
      lstMaster = ExternalDB.GetMasterUserDatabases(GeneralManager.GetCurrentCompanyCode, rStrSystemCode, rStrCode, rStrDescription, rStrStatus, rObjMessage, rStrSort)
      Return lstMaster

    Catch ex As Exception
      Return lstMaster
      Throw
    End Try

  End Function

  Public Shared Function GetMasterUserDatabase(ByVal rStrSystemCode As String, ByVal rStrCode As String, ByVal rStrSourceTable As String, ByRef rObjMessage As MessageObject) As External

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a master user role record.                                 ---
    '-----------------------------------------------------------------------------------------

    Dim objMaster As External = Nothing

    Try

      rObjMessage = New MessageObject()
      objMaster = ExternalDB.GetMasterUserDatabase(GeneralManager.GetCurrentCompanyCode, rStrSystemCode, rStrCode, rStrSourceTable, rObjMessage)

      Return objMaster

    Catch ex As Exception
      Return objMaster
      Throw
    End Try

  End Function

  Public Shared Function IsUserDatabaseUsed(ByVal rStrSystemCode As String, ByVal rStrCode As String, ByRef rObjMessage As MessageObject) As Boolean

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a master user Database record.                                 ---
    '-----------------------------------------------------------------------------------------
    IsUserDatabaseUsed = False

    Try
      rObjMessage = New MessageObject()
      IsUserDatabaseUsed = ExternalDB.IsUserDatabaseUsed(GeneralManager.GetCurrentCompanyCode, rStrSystemCode, rStrCode, "", rObjMessage)
      If IsUserDatabaseUsed = False Then
        IsUserDatabaseUsed = ExternalDB.IsUserDatabaseUsed(GeneralManager.GetCurrentCompanyCode, rStrSystemCode, rStrCode, GeneralManager.GetTemporaryTable, rObjMessage)
      End If
    Catch ex As Exception

      Throw
    End Try

  End Function

  Public Shared Function InsertUpdateMasterUserDatabase(ByVal rObjMaster As External) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs master user role insertion/updating.                    ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      rObjMaster.Company_Code = GeneralManager.GetCurrentCompanyCode
      rObjMaster.UserDatabase_Code = If(GeneralManager.GetIsUpperCaseCodeConfig, UCase(rObjMaster.UserDatabase_Code), rObjMaster.UserDatabase_Code)
      rObjMaster.Created_By = GeneralManager.GetCurrentUserID
      rObjMaster.LastUpdated_By = GeneralManager.GetCurrentUserID

      Call ExternalDB.InsertUpdateMasterUserDatabase(rObjMaster, objMessage)

      '--- release lock
      If (rObjMaster.Action = "UPDATE") Then
        objLocking = New Locking()
        objLocking.Company_Code = rObjMaster.Company_Code
        objLocking.Section_ID = rObjMaster.Section_ID
        objLocking.Record_ID = rObjMaster.System_Code & "_" & rObjMaster.UserRole_Code
        Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      End If
      '--- end of releasing lock

      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function DeleteMasterUserDatabase(ByVal rObjMaster As External) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs user group deletion.                                    ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      rObjMaster.Company_Code = GeneralManager.GetCurrentCompanyCode
      Call ExternalDB.DeleteMasterUserDatabase(rObjMaster, objMessage)

      '--- release lock
      objLocking = New Locking()
      objLocking.Company_Code = rObjMaster.Company_Code
      objLocking.Section_ID = rObjMaster.Section_ID
      objLocking.Record_ID = rObjMaster.System_Code & "_" & rObjMaster.UserDatabase_Code
      Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      '--- end of releasing lock

      Return objMessage

    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function GetMasterUserDatabaseList(ByVal rStrSystemCode As String) As DataSet

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master list by parameter.                                  ---
    '-----------------------------------------------------------------------------------------

    Dim objMessage As MessageObject = Nothing
    Dim dtsThis As DataSet = Nothing

    objMessage = New MessageObject()

    dtsThis = ExternalDB.GetMasterUserDatabaseList(GeneralManager.GetCurrentCompanyCode, rStrSystemCode, objMessage)
    Return dtsThis

  End Function

#End Region

End Class
