Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Data.SqlClient.SqlTransaction
Imports System.IO
Imports System.Text
Imports System.Security.Cryptography

Public Class HDPManager
  Inherits BaseUserManager

#Region "Constructors"

  Public Sub New()
  End Sub

#End Region

#Region "Public Methods (Requester)"

  Public Shared Function GetUsers(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, _
                                  ByVal rStrUserID As String, ByVal rStrUserName As String, _
                                  ByVal rStrEmployeeID As String, ByVal rStrEmail As String, _
                                  ByVal rStrDepartment As String, ByVal rStrLocation As String, _
                                  ByVal rStrStatus As String, _
                                  ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of HDP)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Server browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim lstHDP As List(Of HDP) = New List(Of HDP)

    Try

      rObjMessage = New MessageObject()
      lstHDP = HDPDB.GetUsers(rStrSystemCode, rStrSourceTableType, rStrUserID, rStrUserName, rStrEmployeeID, rStrEmail, rStrDepartment, rStrLocation, rStrStatus, rObjMessage, rStrSort)
      Return lstHDP

    Catch ex As Exception
      Return lstHDP
      Throw
    End Try

  End Function

  Public Shared Function GetUser(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject, Optional ByVal rStrConnString As String = "") As HDP

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a Server record.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objHDP As HDP = Nothing

    Try

      rObjMessage = New MessageObject()
      objHDP = HDPDB.GetUser(rStrSystemCode, rStrSourceTableType, rStrUserID, IIf(String.IsNullOrEmpty(rStrConnString), GeneralManager.GetConnectionString, rStrConnString), rObjMessage)
      Return objHDP

    Catch ex As Exception
      Return objHDP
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
      HDPDB.UpdateEffectiveDate(rObjUser, rStrConnString, objMessage)

      Return objMessage
    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function


  Public Shared Function InsertUpdateUser(ByVal rObjHDP As HDP) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Server insertion/updating.                             ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing
    Dim objMessageResult As MessageObject = Nothing
    Dim objApproval As Approval = Nothing
    Dim objHDPLive As HDP = Nothing
    Dim objHDPTemp As HDP = Nothing


    Dim objUser As User = Nothing
    Dim intUserID As Integer = 1
    Dim intPasswordLength As Integer = GeneralManager.GetPasswordLength
    Dim strApprovalRequest As String = ""
    Dim blnReactivateUser As Boolean = False
    Dim strEmailFrom As String = ""
    Dim strEmailRecepient As String = ""
    Dim strEmailSubject As String = ""
    Dim strEmailMessage As String = ""
    Try

      objMessage = New MessageObject()
      objMessageResult = New MessageObject()
      rObjHDP.Is_Technician = False
      rObjHDP.Created_ByName = GeneralManager.GetCurrentUserID
      rObjHDP.LastUpdated_ByName = GeneralManager.GetCurrentUserID
      objUser = UserManager.GetUser(GeneralManager.GetCurrentUserID, objMessage)
      If objUser IsNot Nothing Then
        intUserID = GetUserIDByEmployeeID(rObjHDP.System_Code, objUser.Employee_ID, objMessage)
        rObjHDP.Created_By = intUserID
        rObjHDP.LastUpdated_By = intUserID
      End If
      If rObjHDP.Action = "INSERT" Then
        '--- create new password
        rObjHDP.Password = EncryptPassword(GeneratePassword(intPasswordLength))
      ElseIf rObjHDP.Action = GeneralManager.GetRequestReactivate Then
        blnReactivateUser = True
        rObjHDP.Action = "UPDATE"
      End If
      Dim objSystemAccess As SystemAccess
      objSystemAccess = SystemAccessManager.GetServer(rObjHDP.System_Code, objMessage)


      'Insert/Update to Temp Table
      If rObjHDP.Action = "INSERT" Then
        'INSERT
        strApprovalRequest = GeneralManager.GetRequestNew
        rObjHDP.Source_Table_Type = GeneralManager.GetTemporaryTable
        intUserID = 0

        intUserID = GetUserIDByLoginID(rObjHDP.System_Code, rObjHDP.User_Login_ID, objMessage)

        'If intUserID <> 0 Then
        '  objMessage.MsgCode = "DuplicationRecordUser"
        '  objMessage.MsgType = "W"
        '  Return objMessage
        'End If
      Else
        strApprovalRequest = GeneralManager.GetRequestModify
        'UPDATE
        If rObjHDP.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          'UPDATE, from TEMP screen
          rObjHDP.Action = "UPDATE"
          rObjHDP.Source_Table_Type = GeneralManager.GetTemporaryTable
        Else
          'UPDATE, from Actual screen
          objHDPTemp = GetUser(rObjHDP.System_Code, GeneralManager.GetTemporaryTable, rObjHDP.User_ID, objMessage)
          If objHDPTemp.User_ID <> 0 Then
            'User is already on TEMP TABLE
            rObjHDP.Action = "UPDATE"
            rObjHDP.Source_Table_Type = GeneralManager.GetTemporaryTable
          Else
            rObjHDP.Action = "INSERT"
            objHDPLive = GetUser(rObjHDP.System_Code, "", rObjHDP.User_ID, objMessage)
            If objHDPLive IsNot Nothing Then
              rObjHDP.Password = objHDPLive.Password
              rObjHDP.Created_By = objHDPLive.Created_By
              rObjHDP.Creation_Date = objHDPLive.Creation_Date
            End If
            rObjHDP.Source_Table_Type = GeneralManager.GetTemporaryTable
          End If
        End If
      End If


      Call HDPDB.InsertUpdateUser(rObjHDP, GeneralManager.GetConnectionString, objMessageResult)
      If objMessageResult.MsgCode <> "" Then Return objMessageResult

      Dim strEmpID As String
      Dim strUserID As String
      Dim strApprovalForm As String

      Dim objSystemUserManager As BaseUserManager = BaseUserManager.GetInstance(objSystemAccess)
      Dim objSystemUser As BaseUser = objSystemUserManager.GetSystemUser(GeneralManager.GetTemporaryTable, rObjHDP.User_ID, objMessage)

      strEmpID = objSystemUser.Employee_ID
      strUserID = objSystemUser.User_ID
      strApprovalForm = objSystemUser.Approval_Form

      Dim objRequest As SystemAccess = Nothing
      'save approval form
      If strApprovalForm <> "" And rObjHDP.Action <> "INSERT" Then
        objRequest = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, strEmpID, "", "", objMessage)
        If objRequest IsNot Nothing Then ReportManager.SaveSystemApprovalForm(objSystemAccess, strApprovalForm, objRequest.Request_ID, strEmpID, strUserID)
      End If



      Dim strRequestID As String = ""
      objSystemAccess.User_ID = rObjHDP.User_ID
      If rObjHDP.Action = "INSERT" And rObjHDP.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        objSystemAccess.Employee_ID = rObjHDP.Employee_ID
        objSystemAccess.Request_Type = strApprovalRequest
        If blnReactivateUser = True Then
          objSystemAccess.Request_Type = GeneralManager.GetRequestReactivate
        End If
        objSystemAccess.Requested_Effective_Date = IIf(rObjHDP.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjHDP.Effective_Date & " " & rObjHDP.Effective_Time)
        objSystemAccess.Request_Status = GeneralManager.GetRequestStatusNew
        objSystemAccess.Request_Remarks = rObjHDP.Request_Remarks
        objMessage = SystemAccessManager.InsertRequest(objSystemAccess)
        strRequestID = objMessage.ReturnKey
      ElseIf rObjHDP.Action = "UPDATE" And rObjHDP.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        If rObjHDP.Request_ID = "" Then
          Dim objLastRequest As SystemAccess = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, rObjHDP.Employee_ID, objSystemAccess.Request_Type, "", objMessage)
          If objLastRequest IsNot Nothing Then rObjHDP.Request_ID = objLastRequest.Request_ID
        End If
        objSystemAccess.Request_ID = rObjHDP.Request_ID
        objSystemAccess.Requested_Effective_Date = rObjHDP.Effective_Date & " " & rObjHDP.Effective_Time
        objSystemAccess.Request_Remarks = rObjHDP.Request_Remarks
        SystemAccessManager.UpdateRequestEffectiveDate(objSystemAccess)
        objSystemAccess.Status = GeneralManager.GetStatusActive
        objSystemAccess.Request_Status = GeneralManager.GetRequestStatusNew
        SystemAccessManager.UpdateRequestStatus(objSystemAccess, "")
      End If

      If objMessage.MsgCode <> "" Then Return objMessage
      If objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval And rObjHDP.Action = "INSERT" Then
        Dim objHistory As SystemAccess = New SystemAccess
        objHistory.Company_Code = GeneralManager.GetCurrentCompanyCode
        objHistory.System_Code = rObjHDP.System_Code
        If objSystemAccess.UserID_Format = "2" Then
          objHistory.User_ID_Value = rObjHDP.Employee_ID
        Else
          objHistory.User_ID_Value = rObjHDP.User_Login_ID
        End If

        If strApprovalRequest = GeneralManager.GetRequestNew Then
          objHistory.Request_Type = GeneralManager.GetRequestNew
        ElseIf blnReactivateUser = True Then
          objHistory.Request_Type = GeneralManager.GetRequestReactivate
        Else
          objHistory.Request_Type = GeneralManager.GetRequestModify
        End If
        objHistory.Request_ID = strRequestID
        objHistory.Status_Value = rObjHDP.Status_User

        objMessage = SystemAccessManager.InsertHistory(objHistory, rObjHDP.Effective_Date, rObjHDP.Effective_Time)

      End If

      '--- release lock
      If (rObjHDP.Action = "UPDATE") Then
        objLocking = New Locking()
        objLocking.Company_Code = GeneralManager.GetCurrentCompanyCode
        objLocking.Section_ID = UserManager.GetUserObjectProperty().Section_ID
        objLocking.Record_ID = rObjHDP.User_Login_ID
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

  Public Shared Function InsertUpdateUserOnly(ByVal rObjHDP As HDP, ByVal rStrConnString As String) As MessageObject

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
      rObjHDP.Created_By = 1
      rObjHDP.LastUpdated_By = 1

      Call HDPDB.InsertUpdateUser(rObjHDP, rStrConnString, objMessageResult)
      If objMessageResult.MsgCode <> "" Then Return objMessageResult

      '--- release lock
      If (rObjHDP.Action = "UPDATE") Then
        objLocking = New Locking()
        objLocking.Company_Code = GeneralManager.GetCurrentCompanyCode
        objLocking.Section_ID = rObjHDP.Section_ID
        objLocking.Record_ID = rObjHDP.User_ID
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

  Public Shared Function InsertUpdateUserWithoutApproval(ByVal rObjHDP As HDP) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Server browse.                                            ---
    '-----------------------------------------------------------------------------------------
     
    Dim objMessage As MessageObject = New MessageObject
    Try

      objMessage = New MessageObject()
      objMessage = InsertUpdateUserWithoutApproval(rObjHDP, GeneralManager.GetConnectionString)
      Return objMessage

    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function InsertUpdateUserWithoutApproval(ByVal rObjHDP As HDP, ByVal rStrConnString As String) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Server insertion/updating.                             ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing
    Dim objMessageResult As MessageObject = Nothing
    Dim objApproval As Approval = Nothing
    Dim objHDPLive As HDP = Nothing
    Dim objHDPTemp As HDP = Nothing


    Dim objUser As User = Nothing
    Dim intUserID As Integer = 1
    Dim intPasswordLength As Integer = GeneralManager.GetPasswordLength
    Dim strApprovalRequest As String = ""
    Dim blnReactivateUser As Boolean = False
    Dim strEmailFrom As String = ""
    Dim strEmailRecepient As String = ""
    Dim strEmailSubject As String = ""
    Dim strEmailMessage As String = ""
    Try

      objMessage = New MessageObject()
      objMessageResult = New MessageObject()
      rObjHDP.Created_ByName = GeneralManager.GetCurrentUserID
      rObjHDP.LastUpdated_ByName = GeneralManager.GetCurrentUserID
      objUser = UserManager.GetUser(GeneralManager.GetCurrentUserID, rStrConnString, objMessage)
      If objUser IsNot Nothing Then
        intUserID = GetUserIDByEmployeeID(rObjHDP.System_Code, objUser.Employee_ID, objMessage, rStrConnString)
        rObjHDP.Created_By = intUserID
        rObjHDP.LastUpdated_By = intUserID
      End If
      If rObjHDP.Action = "INSERT" Then
        '--- create new password
        rObjHDP.Password = EncryptPassword(GeneratePassword(intPasswordLength))
      ElseIf rObjHDP.Action = GeneralManager.GetRequestReactivate Then
        blnReactivateUser = True
        rObjHDP.Action = "UPDATE"
      End If
      Dim objSystemAccess As SystemAccess
      objSystemAccess = SystemAccessManager.GetServer(rObjHDP.System_Code, rStrConnString, objMessage)


      'Insert/Update to Temp Table
      If rObjHDP.Action = "INSERT" Then
        'INSERT
        strApprovalRequest = GeneralManager.GetRequestNew
        rObjHDP.Source_Table_Type = GeneralManager.GetTemporaryTable
        'intUserID = 0

        'intUserID = GetUserIDByLoginID(rObjHDP.System_Code, rObjHDP.User_Login_ID, objMessage)

        'If intUserID <> 0 Then
        '  objMessage.MsgCode = "DuplicationRecordUser"
        '  objMessage.MsgType = "W"
        '  Return objMessage
        'End If
      Else
        strApprovalRequest = GeneralManager.GetRequestModify
        'UPDATE
        If rObjHDP.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          'UPDATE, from TEMP screen
          rObjHDP.Action = "UPDATE"
          rObjHDP.Source_Table_Type = GeneralManager.GetTemporaryTable
        Else
          'UPDATE, from Actual screen
          objHDPTemp = GetUser(rObjHDP.System_Code, GeneralManager.GetTemporaryTable, rObjHDP.User_ID, objMessage, rStrConnString)
          If objHDPTemp.User_ID <> 0 Then
            'User is already on TEMP TABLE
            rObjHDP.Action = "UPDATE"
            rObjHDP.Source_Table_Type = GeneralManager.GetTemporaryTable
          Else
            rObjHDP.Action = "INSERT"
            objHDPLive = GetUser(rObjHDP.System_Code, "", rObjHDP.User_ID, objMessage, rStrConnString)
            If objHDPLive IsNot Nothing Then
              rObjHDP.Password = objHDPLive.Password
              rObjHDP.Created_By = objHDPLive.Created_By
              rObjHDP.Creation_Date = objHDPLive.Creation_Date
            End If
            rObjHDP.Source_Table_Type = GeneralManager.GetTemporaryTable
          End If
        End If
      End If

      Call HDPDB.InsertUpdateUser(rObjHDP, rStrConnString, objMessageResult)
      If objMessageResult.MsgCode <> "" Then Return objMessageResult
      Dim strRequestID As String = ""
      objSystemAccess.User_ID = rObjHDP.User_ID
      If rObjHDP.Action = "INSERT" And rObjHDP.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        objSystemAccess.Employee_ID = rObjHDP.Employee_ID
        objSystemAccess.Request_Type = strApprovalRequest
        If blnReactivateUser = True Then
          objSystemAccess.Request_Type = GeneralManager.GetRequestReactivate
        End If
        objSystemAccess.Requested_Effective_Date = IIf(rObjHDP.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjHDP.Effective_Date & " " & rObjHDP.Effective_Time)
        objSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingEffectiveDate
        objSystemAccess.Previous_Status = GeneralManager.GetRequestStatusNew
        objMessage = SystemAccessManager.InsertRequest(objSystemAccess, rStrConnString)
        strRequestID = objMessage.ReturnKey

      End If

      If objMessage.MsgCode <> "" Then Return objMessage

      Dim strEmpID As String
      Dim strUserID As String
      Dim strApprovalForm As String

      Dim objSystemUserManager As BaseUserManager = BaseUserManager.GetInstance(objSystemAccess)
      Dim objSystemUser As BaseUser = objSystemUserManager.GetSystemUser(GeneralManager.GetTemporaryTable, rObjHDP.User_ID, objMessage, rStrConnString)

      strEmpID = objSystemUser.Employee_ID
      strUserID = objSystemUser.User_ID
      strApprovalForm = objSystemUser.Approval_Form

      Dim objRequest As SystemAccess = Nothing
      'save approval form
      If strApprovalForm <> "" Then
        objRequest = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, strEmpID, "", "", rStrConnString, objMessage)
        If objRequest IsNot Nothing Then ReportManager.SaveSystemApprovalForm(objSystemAccess, strApprovalForm, objRequest.Request_ID, strEmpID, strUserID, rStrConnString)
      End If


      If objMessage.MsgCode <> "" Then Return objMessage
      Dim objHistory As SystemAccess = New SystemAccess
      objHistory.Company_Code = GeneralManager.GetCurrentCompanyCode
      objHistory.System_Code = rObjHDP.System_Code
      If objSystemAccess.UserID_Format = "2" Then
        objHistory.User_ID_Value = rObjHDP.Employee_ID
      Else
        objHistory.User_ID_Value = rObjHDP.User_Login_ID
      End If

      If strApprovalRequest = GeneralManager.GetRequestNew Then
        objHistory.Request_Type = GeneralManager.GetRequestNew
      ElseIf blnReactivateUser = True Then
        objHistory.Request_Type = GeneralManager.GetRequestReactivate
      Else
        objHistory.Request_Type = GeneralManager.GetRequestModify
      End If
      objHistory.Request_ID = strRequestID
      objHistory.Status_Value = rObjHDP.Status_User

      objMessage = SystemAccessManager.InsertHistory(objHistory, rObjHDP.Effective_Date, rObjHDP.Effective_Time, rStrConnString)

      '--- release lock
      If (rObjHDP.Action = "UPDATE") Then
        objLocking = New Locking()
        objLocking.Company_Code = GeneralManager.GetCurrentCompanyCode
        objLocking.Section_ID = UserManager.GetUserObjectProperty().Section_ID
        objLocking.Record_ID = rObjHDP.User_Login_ID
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

  Public Shared Function GetOptionalFieldStatus(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject) As HDP

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds user browse.                                               ---
    '-----------------------------------------------------------------------------------------

    Dim objResult As HDP = New HDP

    Try

      rObjMessage = New MessageObject()
      objResult = HDPDB.GetOptionalFieldStatus(rStrSystemCode, rObjMessage)

    Catch ex As Exception

    End Try

    Return objResult

  End Function

  Public Shared Function CheckEmpGroupColumnExists(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject) As Boolean

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds user browse.                                               ---
    '-----------------------------------------------------------------------------------------

    CheckEmpGroupColumnExists = False

    Try

      rObjMessage = New MessageObject()
      CheckEmpGroupColumnExists = HDPDB.CheckEmployeeGroupColumnExists(rStrSystemCode, rObjMessage)

    Catch ex As Exception

    End Try

  End Function

  Public Shared Function SubmitUser(ByVal rObjHDP As HDP) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Server insertion/updating.                             ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing
    Dim objApproval As Approval = Nothing
    Dim objHDPTemp As HDP = Nothing
    Dim objHDPLive As HDP = Nothing
    Dim objUser As User = Nothing
    Dim strApprovalRequest As String = ""
    Dim strEmailFrom As String = ""
    Dim strEmailRecepient As String = ""
    Dim strEmailSubject As String = ""
    Dim strEmailMessage As String = ""
    Dim strEmailCC As String = ""
    Dim intUserID As Integer
    Dim intPasswordLength As Integer = GeneralManager.GetPasswordLength
    Try

      objMessage = New MessageObject()
      rObjHDP.Created_By = 1 ' GeneralManager.GetCurrentUserID
      rObjHDP.LastUpdated_By = 1 'GeneralManager.GetCurrentUserID
      objUser = UserManager.GetUser(GeneralManager.GetCurrentUserID, objMessage)
      If objUser IsNot Nothing Then
        intUserID = GetUserIDByEmployeeID(rObjHDP.System_Code, objUser.Employee_ID, objMessage)
        rObjHDP.Created_By = intUserID
        rObjHDP.LastUpdated_By = intUserID
      End If
      Dim objSystemAccess As SystemAccess
      objSystemAccess = SystemAccessManager.GetServer(rObjHDP.System_Code, objMessage)
      If rObjHDP.Action = "INSERT" Then
        '--- create new password
        rObjHDP.Password = EncryptPassword(GeneratePassword(intPasswordLength))
      End If
      If rObjHDP.Action = "UPDATE" Then
        strApprovalRequest = GeneralManager.GetRequestModify
      Else
        strApprovalRequest = GeneralManager.GetRequestNew
      End If
      'UPDATE 
      If rObjHDP.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        'UPDATE, from TEMP screen
        rObjHDP.Action = "UPDATE"
        rObjHDP.Source_Table_Type = GeneralManager.GetTemporaryTable
      Else
        'UPDATE , from Actual screen
        objHDPTemp = GetUser(rObjHDP.System_Code, GeneralManager.GetTemporaryTable, rObjHDP.User_ID, objMessage)
        If objHDPTemp.User_ID <> 0 Then
          'User is already on TEMP TABLE
          rObjHDP.Action = "UPDATE"
          rObjHDP.Source_Table_Type = GeneralManager.GetTemporaryTable
        Else
          rObjHDP.Action = "INSERT"
          objHDPLive = GetUser(rObjHDP.System_Code, "", rObjHDP.User_ID, objMessage)
          If objHDPLive IsNot Nothing Then
            rObjHDP.Password = objHDPLive.Password
            rObjHDP.Created_By = objHDPLive.Created_By
            rObjHDP.Creation_Date = objHDPLive.Creation_Date
          End If
          rObjHDP.Source_Table_Type = GeneralManager.GetTemporaryTable
        End If
      End If

      Call HDPDB.InsertUpdateUser(rObjHDP, GeneralManager.GetConnectionString, objMessage)
      intUserID = objMessage.ReturnKey
      Dim strEmpID As String
      Dim strUserID As String
      Dim strApprovalForm As String

      Dim objSystemUserManager As BaseUserManager = BaseUserManager.GetInstance(objSystemAccess)
      Dim objSystemUser As BaseUser = objSystemUserManager.GetSystemUser(GeneralManager.GetTemporaryTable, rObjHDP.User_ID, objMessage)

      strEmpID = objSystemUser.Employee_ID
      strUserID = objSystemUser.User_ID
      strApprovalForm = objSystemUser.Approval_Form

      Dim objRequest As SystemAccess = Nothing
      'save approval form
      If strApprovalForm <> "" And rObjHDP.Action <> "INSERT" Then
        objRequest = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, strEmpID, "", "", objMessage)
        If objRequest IsNot Nothing Then
          objSystemAccess.OnBehalf_By = objRequest.OnBehalf_By
          ReportManager.SaveSystemApprovalForm(objSystemAccess, strApprovalForm, objRequest.Request_ID, strEmpID, strUserID)
        End If
      End If


      Dim strRequestID As String = ""
      objSystemAccess.User_ID = rObjHDP.User_ID
      objSystemAccess.Employee_ID = rObjHDP.Employee_ID

      If objMessage.MsgCode = "" Then

        If objHDPTemp IsNot Nothing Then
          objSystemAccess.Previous_Status = objHDPTemp.Approval_Status
        End If
        If rObjHDP.Action = "INSERT" And rObjHDP.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          objSystemAccess.Employee_ID = rObjHDP.Employee_ID
          objSystemAccess.Request_Type = strApprovalRequest
          objSystemAccess.Requested_Effective_Date = IIf(rObjHDP.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjHDP.Effective_Date & " " & rObjHDP.Effective_Time)
          objSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval
          objSystemAccess.Request_Remarks = rObjHDP.Request_Remarks
          SystemAccessManager.InsertRequest(objSystemAccess)
          rObjHDP.Request_ID = objSystemAccess.Request_ID
        ElseIf rObjHDP.Action = "UPDATE" And rObjHDP.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          If rObjHDP.Request_ID = "" Then
            Dim objLastRequest As SystemAccess = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, rObjHDP.Employee_ID, objSystemAccess.Request_Type, "", objMessage)
            If objLastRequest IsNot Nothing Then
              objSystemAccess.OnBehalf_By = objLastRequest.OnBehalf_By
              rObjHDP.Request_ID = objLastRequest.Request_ID
            End If
          End If
          objSystemAccess.Request_ID = rObjHDP.Request_ID
          objSystemAccess.Request_By = objRequest.Request_By
          objSystemAccess.OnBehalf_By = objRequest.OnBehalf_By
          SystemAccessManager.VerifyUpdateRequester(objSystemAccess)

          objSystemAccess.Requested_Effective_Date = rObjHDP.Effective_Date & " " & rObjHDP.Effective_Time
          objSystemAccess.Request_Remarks = rObjHDP.Request_Remarks
          SystemAccessManager.UpdateRequestEffectiveDate(objSystemAccess)

          objSystemAccess.Status = GeneralManager.GetStatusActive
          objSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval
          SystemAccessManager.UpdateRequestStatus(objSystemAccess, "")

        End If

        '--- Requester is both TopMgmt & AppOwner
        If objSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingEffectiveDate Then
          ApprovalManager.TransferHDPUsers(objSystemAccess, "", objMessage)
        End If

        BaseUserManager.InsertUpdateRequestUser(rObjHDP)
      End If

      '--- release lock
      'If (rObjHDP.Action = "UPDATE") Then
      objLocking = New Locking()
      objLocking.Company_Code = GeneralManager.GetCurrentCompanyCode
      objLocking.Section_ID = UserManager.GetUserObjectProperty().Section_ID
      objLocking.Record_ID = rObjHDP.User_Login_ID
      Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      'End If
      objMessage.ReturnKey = intUserID
      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    Catch exMsg As Exception
      Return objMessage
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
      intResult = HDPDB.GetUserIDByLoginID(rStrSystemCode, "", rStrUserLoginID, rObjMessage)
      If intResult = 0 Then
        intResult = HDPDB.GetUserIDByLoginID(rStrSystemCode, GeneralManager.GetTemporaryTable, rStrUserLoginID, rObjMessage)
      End If
      'If intResult = 0 Then
      '  intResult = HDPDB.GetUserIDByEmployeeID(rStrSystemCode, "", rStrUserLoginID, rObjMessage)
      '  If intResult = 0 Then
      '    intResult = HDPDB.GetUserIDByEmployeeID(rStrSystemCode, GeneralManager.GetTemporaryTable, rStrUserLoginID, rObjMessage)
      '  End If
      'End If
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
      intResult = HDPDB.GetUserIDByEmployeeID(rStrSystemCode, "", rStrUserEmployeeID, rObjMessage)
      If intResult = 0 Then
        intResult = HDPDB.GetUserIDByEmployeeID(rStrSystemCode, GeneralManager.GetTemporaryTable, rStrUserEmployeeID, rObjMessage)
      End If
      Return intResult

    Catch ex As Exception
      Return intResult
      Throw
    End Try

  End Function

  Public Shared Function DeleteUser(ByVal rObjHDP As HDP, ByVal rMassDisabled As Boolean) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs user deletion.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing
    Dim objHDPTemp As HDP = Nothing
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
    Dim intUserID As Integer = 1
    Try

      objMessage = New MessageObject()
      objHDPTemp = GetUser(rObjHDP.System_Code, "", rObjHDP.User_ID, objMessage)
      objSystemAccess = SystemAccessManager.GetServer(rObjHDP.System_Code, objMessage)

      rObjHDP.Created_By = GeneralManager.GetCurrentUserID
      rObjHDP.LastUpdated_By = GeneralManager.GetCurrentUserID

      objUser = UserManager.GetUser(GeneralManager.GetCurrentUserID, objMessage)
      If objUser IsNot Nothing Then
        intUserID = GetUserIDByEmployeeID(rObjHDP.System_Code, objUser.Employee_ID, objMessage)
        rObjHDP.Created_By = intUserID
        rObjHDP.LastUpdated_By = intUserID
      End If
      If objHDPTemp IsNot Nothing Then
        rObjHDP.Password = objHDPTemp.Password
        rObjHDP.Created_By = objHDPTemp.Created_By
        rObjHDP.Creation_Date = objHDPTemp.Creation_Date
      End If

      rObjHDP.Status_User = False
      Call HDPDB.DeleteUser(rObjHDP, rMassDisabled, objMessage)
      If rObjHDP.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        'ApprovalManager.DeleteApproval(rObjHDP.System_Code, rObjHDP.User_ID)

        Dim objLastRequest As SystemAccess = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, rObjHDP.Employee_ID, "", "", objMessage)
        objLastRequest.Previous_Status = objLastRequest.Request_Status
        objLastRequest.Request_Status = GeneralManager.GetRequestStatusCancelled
        SystemAccessManager.UpdateRequestStatus(objLastRequest, "", rMassDisabled)
      Else
        If objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval And rMassDisabled = False Then

          Dim objHistory As SystemAccess = New SystemAccess
          objHistory.Company_Code = GeneralManager.GetCurrentCompanyCode
          objHistory.System_Code = rObjHDP.System_Code
          If objSystemAccess.UserID_Format = "2" Then
            objHistory.User_ID_Value = rObjHDP.Employee_ID
          Else
            objHistory.User_ID_Value = rObjHDP.User_Login_ID
          End If
          objHistory.User_ID_Value = rObjHDP.User_Login_ID
          objHistory.Request_Type = GeneralManager.GetRequestDelete
          objHistory.Status_Value = rObjHDP.Status_User

          objMessage = SystemAccessManager.InsertHistory(objHistory, rObjHDP.Effective_Date, rObjHDP.Effective_Time)

        End If
        objSystemAccess.User_ID = rObjHDP.User_ID
        objSystemAccess.Employee_ID = rObjHDP.Employee_ID
        If rMassDisabled = True Then
          objSystemAccess.Request_Type = GeneralManager.GetRequestDisable
          objSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingEffectiveDate
        Else
          objSystemAccess.Request_Type = GeneralManager.GetRequestDelete
          objSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval
        End If
        objSystemAccess.Requested_Effective_Date = IIf(rObjHDP.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjHDP.Effective_Date & " " & rObjHDP.Effective_Time)

        objSystemAccess.Request_Remarks = rObjHDP.Request_Remarks
        SystemAccessManager.InsertRequest(objSystemAccess)
      End If


      '--- release lock
      'If (rObjHDP.Action = "UPDATE") Then
      objLocking = New Locking()
      objLocking.Company_Code = GeneralManager.GetCurrentCompanyCode
      objLocking.Section_ID = UserManager.GetUserObjectProperty().Section_ID
      objLocking.Record_ID = rObjHDP.User_Login_ID
      Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      'End If

      Return objMessage
    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function ReactivateUser(ByVal rObjHDP As HDP) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs user deletion.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      rObjHDP.Status_User = True
      rObjHDP.Company_Code = GeneralManager.GetCurrentCompanyCode
      'rObjHDP.Action = "UPDATE"
      rObjHDP.Action = GeneralManager.GetRequestReactivate
      'Call HDPDB.UpdateUserStatus(rObjHDP, objMessage)
      objMessage = HDPManager.InsertUpdateUser(rObjHDP)
      'Dim objHistory As SystemAccess = New SystemAccess
      'objHistory.Company_Code = rObjHDP.Company_Code
      'objHistory.System_Code = rObjHDP.System_Code
      'objHistory.User_ID_Value = rObjHDP.User_ID
      'objHistory.Request_Type = GeneralManager.GetRequestModify
      'objHistory.Status_Value = rObjHDP.Status_User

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

    dtsThis = HDPDB.GetUserListByReportingTo(rStrSystemCode, rStrRequesterID, objMessage)

    Return dtsThis

  End Function

  Public Shared Function TransferUser(ByVal rObjHDP As HDP) As MessageObject
    Dim objMessage As MessageObject = Nothing
    Dim intUserID As Integer = rObjHDP.User_ID
    Dim intLiveUserID As Integer = 0
    Try
      'Transfer HDP User
      rObjHDP.Action = "UPDATE"
      'intLiveUserID = HDPDB.GetUserIDByLoginID(rObjHDP.System_Code, "", rObjHDP.User_Login_ID, objMessage)
      intLiveUserID = HDPDB.GetUserIDByEmployeeID(rObjHDP.System_Code, "", rObjHDP.Employee_ID, objMessage)
      If intLiveUserID = 0 Then
        rObjHDP.Action = "INSERT"
      Else
        rObjHDP.User_ID = intLiveUserID
      End If
      rObjHDP.Source_Table_Type = ""
      HDPDB.InsertUpdateUser(rObjHDP, GeneralManager.GetConnectionString, objMessage)
      'If rObjHDP.User_ID <> intUserID Then
      '  SystemAccessManager.UpdateHistory(rObjHDP.System_Code, intUserID, rObjHDP.User_ID)
      'End If

      rObjHDP.Source_Table_Type = GeneralManager.GetTemporaryTable
      rObjHDP.User_ID = intUserID
      HDPDB.DeleteUser(rObjHDP, False, objMessage)
      objMessage = ApprovalManager.DeleteApproval(rObjHDP.System_Code, rObjHDP.Employee_ID)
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

    Dim strEmailFrom As String = ""
    Dim strEmailRecepient As String = ""
    Dim strEmailSubject As String = ""
    Dim strEmailMessage As String = ""
    Dim intPasswordLength As Integer = GeneralManager.GetPasswordLength
    Dim objHDP As HDP = Nothing
    Dim strPassword As String = ""
    Try

      rObjMessage = New MessageObject()
      objHDP = HDPDB.GetUser(rStrSystemCode, rStrSourceTableType, rStrUserID, GeneralManager.GetConnectionString, rObjMessage)


      '--- create new password
      strPassword = GeneratePassword(intPasswordLength)
      objHDP.Password = EncryptPassword(strPassword)

      '--- Update User password
      objHDP.LastUpdated_By = GeneralManager.GetCurrentUserID

      Call HDPDB.UpdateUserPassword(objHDP, rObjMessage)
      If rBlnSendEmail = True Then
        Dim objHistory As SystemAccess = New SystemAccess
        objHistory.Company_Code = GeneralManager.GetCurrentCompanyCode
        objHistory.System_Code = objHDP.System_Code
        objHistory.User_ID_Value = objHDP.User_Login_ID

        objHistory.Request_Type = GeneralManager.GetRequestResetPassword
        objHistory.Status_Value = objHDP.Status_User

        rObjMessage = SystemAccessManager.InsertHistory(objHistory, "", "")

        '--- Email password to user
        '--- Get the from
        strEmailFrom = GeneralManager.GetEmailAddress
        '--- Get the recepient
        strEmailRecepient = objHDP.Email
        '--- Get the subject
        strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailResetPasswordSubjectApp")
        '--- Get the content of the Email template.
        strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailResetPasswordMessageApp")


        'Replace the following with actual values
        strEmailSubject = strEmailSubject.Replace("<App>", objHDP.System_Description)
        strEmailMessage = strEmailMessage.Replace("<UserID>", objHDP.User_Login_ID)
        strEmailMessage = strEmailMessage.Replace("<UserName>", objHDP.User_Name)
        strEmailMessage = strEmailMessage.Replace("<Password>", strPassword)


        GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", "", strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeResetUserPassword, objHDP.System_Description & "(" & objHDP.User_Login_ID & ")")
        '--- end of Email password to user
      End If
      Return strPassword

    Catch ex As Exception
      Return strPassword
      Throw
    End Try

  End Function

#End Region

#Region "Public Methods (Technician)"

  Public Shared Function GetTechnicians(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, _
                                  ByVal rStrUserID As String, ByVal rStrUserName As String, _
                                  ByVal rStrEmployeeID As String, ByVal rStrEmail As String, _
                                  ByVal rStrDepartment As String, ByVal rStrLocation As String, _
                                  ByVal rStrGroup As String, ByVal rStrStatus As String, _
                                  ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of HDP)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Server browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim lstHDP As List(Of HDP) = New List(Of HDP)

    Try

      rObjMessage = New MessageObject()
      lstHDP = HDPDB.GetTechnicians(rStrSystemCode, rStrSourceTableType, rStrUserID, rStrUserName, rStrEmployeeID, rStrEmail, rStrDepartment, rStrLocation, rStrGroup, rStrStatus, rObjMessage, rStrSort)
      Return lstHDP

    Catch ex As Exception
      Return lstHDP
      Throw
    End Try

  End Function

  Public Shared Function GetTechnician(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject) As HDP

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a Server record.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objHDP As HDP = Nothing

    Try

      rObjMessage = New MessageObject()
      objHDP = HDPDB.GetTechnician(rStrSystemCode, rStrSourceTableType, rStrUserID, rObjMessage)
      Return objHDP

    Catch ex As Exception
      Return objHDP
      Throw
    End Try

  End Function

  Public Shared Function UpdateTechnicianEffectiveDate(ByVal rObjUser As BaseUser, ByVal rStrConnString As String) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs user deletion.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      HDPDB.UpdateTechnicianEffectiveDate(rObjUser, rStrConnString, objMessage)

      Return objMessage
    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function InsertUpdateTechnician(ByVal rObjHDP As HDP) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Server insertion/updating.                             ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing
    Dim objMessageResult As MessageObject = Nothing
    Dim objApproval As Approval = Nothing
    Dim objHDPLive As HDP = Nothing
    Dim objHDPTemp As HDP = Nothing

    Dim blnCopyRole As Boolean = False
    Dim objUser As User = Nothing
    Dim strApprovalRequest As String = ""
    Dim blnReactivateUser As Boolean = False
    Dim strEmailFrom As String = ""
    Dim strEmailRecepient As String = ""
    Dim strEmailSubject As String = ""
    Dim strEmailMessage As String = ""
    Dim intUserID As Integer = 1
    Dim intPasswordLength As Integer = GeneralManager.GetPasswordLength
    Try

      objMessage = New MessageObject()
      objMessageResult = New MessageObject()
      rObjHDP.Is_Technician = True
      rObjHDP.Created_ByName = GeneralManager.GetCurrentUserID
      rObjHDP.LastUpdated_ByName = GeneralManager.GetCurrentUserID
      objUser = UserManager.GetUser(GeneralManager.GetCurrentUserID, objMessage)
      If objUser IsNot Nothing Then
        intUserID = GetTechnicianIDByEmployeeID(rObjHDP.System_Code, objUser.Employee_ID, objMessage)
        rObjHDP.Created_By = intUserID
        rObjHDP.LastUpdated_By = intUserID
      End If
      If rObjHDP.Action = "INSERT" Then
        '--- create new password
        rObjHDP.Password = EncryptPassword(GeneratePassword(intPasswordLength))

      ElseIf rObjHDP.Action = GeneralManager.GetRequestReactivate Then
        blnReactivateUser = True
        rObjHDP.Action = "UPDATE"
      End If
      Dim objSystemAccess As SystemAccess
      objSystemAccess = SystemAccessManager.GetServer(rObjHDP.System_Code, objMessage)


      'Insert/Update to Temp Table
      If rObjHDP.Action = "INSERT" Then
        'INSERT
        strApprovalRequest = GeneralManager.GetRequestNew
        rObjHDP.Source_Table_Type = GeneralManager.GetTemporaryTable
        intUserID = 0

        intUserID = GetTechnicianIDByLoginID(rObjHDP.System_Code, rObjHDP.User_Login_ID, objMessage)

        'If intUserID <> 0 Then
        '  objMessage.MsgCode = "DuplicationRecordUser"
        '  objMessage.MsgType = "W"
        '  Return objMessage
        'End If
      Else
        strApprovalRequest = GeneralManager.GetRequestModify
        'UPDATE
        If rObjHDP.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          'UPDATE, from TEMP screen
          rObjHDP.Action = "UPDATE"
          rObjHDP.Source_Table_Type = GeneralManager.GetTemporaryTable
        Else
          'UPDATE, from Actual screen
          objHDPTemp = GetTechnician(rObjHDP.System_Code, GeneralManager.GetTemporaryTable, rObjHDP.User_ID, objMessage)
          If objHDPTemp.User_ID <> 0 Then
            'User is already on TEMP TABLE
            rObjHDP.Action = "UPDATE"
            rObjHDP.Source_Table_Type = GeneralManager.GetTemporaryTable
          Else
            rObjHDP.Action = "INSERT"
            objHDPLive = GetTechnician(rObjHDP.System_Code, "", rObjHDP.User_ID, objMessage)
            If objHDPLive IsNot Nothing Then
              If objHDPLive.User_ID <> "0" Then
                rObjHDP.Password = objHDPLive.Password
                rObjHDP.Created_By = objHDPLive.Created_By
                rObjHDP.Creation_Date = objHDPLive.Creation_Date
                'blnCopyRole = True
              End If
            End If
            rObjHDP.Source_Table_Type = GeneralManager.GetTemporaryTable

          End If
        End If
      End If


      Call HDPDB.InsertUpdateTechnician(rObjHDP, objMessageResult)

      If blnCopyRole = True Then
        'Technician Role
        Dim lstTechnicianRole As List(Of HDP) = New List(Of HDP)
        Dim objTechnicianRole As HDP = Nothing
        Dim objTechnicianRoleInsert As HDP = Nothing
        lstTechnicianRole = HDPManager.GetTechnicianRoles(rObjHDP.System_Code, GeneralManager.GetTemporaryTable, rObjHDP.User_ID, objMessage, "")
        For Each objTechnicianRole In lstTechnicianRole
          objTechnicianRole.Source_Table_Type = GeneralManager.GetTemporaryTable
          objMessage = HDPManager.DeleteTechnicianRole(objTechnicianRole)
        Next
        lstTechnicianRole = HDPManager.GetTechnicianRoles(rObjHDP.System_Code, "", rObjHDP.User_ID, objMessage, "")
        For Each objTechnicianRole In lstTechnicianRole
          objTechnicianRoleInsert = HDPManager.GetTechnicianRole(rObjHDP.System_Code, "", rObjHDP.User_ID, objTechnicianRole.Role_ID, objMessage)
          objTechnicianRoleInsert.Source_Table_Type = GeneralManager.GetTemporaryTable
          objTechnicianRoleInsert.Action = "INSERT"
          objMessage = HDPManager.InsertTechnicianRole(objTechnicianRole)
        Next

        'Technician Group
        Dim lstTechnicianGroup As List(Of HDP) = New List(Of HDP)
        Dim objTechnicianGroup As HDP = Nothing
        Dim objTechnicianGroupInsert As HDP = Nothing
        lstTechnicianGroup = HDPManager.GetTechnicianGroups(rObjHDP.System_Code, GeneralManager.GetTemporaryTable, rObjHDP.User_ID, objMessage, "")
        For Each objTechnicianGroup In lstTechnicianGroup
          objTechnicianGroup.Source_Table_Type = GeneralManager.GetTemporaryTable
          objMessage = HDPManager.DeleteTechnicianGroup(objTechnicianGroup)
        Next
        lstTechnicianGroup = HDPManager.GetTechnicianGroups(rObjHDP.System_Code, "", rObjHDP.User_ID, objMessage, "")
        For Each objTechnicianGroup In lstTechnicianGroup
          objTechnicianGroupInsert = HDPManager.GetTechnicianGroup(rObjHDP.System_Code, "", rObjHDP.User_ID, objTechnicianGroup.Group_ID, objMessage)
          objTechnicianGroupInsert.Source_Table_Type = GeneralManager.GetTemporaryTable
          objTechnicianGroupInsert.Action = "INSERT"
          objMessage = HDPManager.InsertTechnicianGroup(objTechnicianGroup)
        Next
      End If
      If objMessage.MsgCode <> "" Then Return objMessage

      Dim strEmpID As String
      Dim strUserID As String
      Dim strApprovalForm As String

      Dim objSystemUserManager As BaseUserManager = BaseUserManager.GetInstance(objSystemAccess)
      Dim objSystemUser As BaseUser = objSystemUserManager.GetSystemUser(GeneralManager.GetTemporaryTable, "T" + rObjHDP.User_ID, objMessage)

      strEmpID = objSystemUser.Employee_ID
      strUserID = objSystemUser.User_ID
      strApprovalForm = objSystemUser.Approval_Form


      Dim strRequestID As String = ""
      objSystemAccess.User_ID = "T" + rObjHDP.User_ID
      objSystemAccess.User_Type = "T"
      objSystemAccess.Employee_ID = rObjHDP.Employee_ID
      If rObjHDP.Action = "INSERT" And rObjHDP.Source_Table_Type = GeneralManager.GetTemporaryTable Then

        objSystemAccess.Request_Type = strApprovalRequest
        If blnReactivateUser = True Then
          objSystemAccess.Request_Type = GeneralManager.GetRequestReactivate
        End If
        objSystemAccess.Requested_Effective_Date = IIf(rObjHDP.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjHDP.Effective_Date & " " & rObjHDP.Effective_Time)
        objSystemAccess.Request_Status = GeneralManager.GetRequestStatusNew
        objSystemAccess.Request_Remarks = rObjHDP.Request_Remarks
        objMessage = SystemAccessManager.InsertRequest(objSystemAccess)
        strRequestID = objMessage.ReturnKey
      ElseIf rObjHDP.Action = "UPDATE" And rObjHDP.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        If rObjHDP.Request_ID = "" Then
          Dim objLastRequest As SystemAccess = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, rObjHDP.Employee_ID, objSystemAccess.Request_Type, "T", objMessage)
          If objLastRequest IsNot Nothing Then rObjHDP.Request_ID = objLastRequest.Request_ID
        End If
        objSystemAccess.Request_ID = rObjHDP.Request_ID
        objSystemAccess.Requested_Effective_Date = rObjHDP.Effective_Date & " " & rObjHDP.Effective_Time
        objSystemAccess.Request_Remarks = rObjHDP.Request_Remarks
        SystemAccessManager.UpdateRequestEffectiveDate(objSystemAccess)
        objSystemAccess.Status = GeneralManager.GetStatusActive
        objSystemAccess.Request_Status = GeneralManager.GetRequestStatusNew
        SystemAccessManager.UpdateRequestStatus(objSystemAccess, "")
      End If



      If objMessage.MsgCode <> "" Then Return objMessage
      If objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval And rObjHDP.Action = "INSERT" Then
        Dim objHistory As SystemAccess = New SystemAccess
        objHistory.Company_Code = GeneralManager.GetCurrentCompanyCode
        objHistory.System_Code = rObjHDP.System_Code
        objHistory.User_ID_Value = rObjHDP.User_Login_ID
        If strApprovalRequest = GeneralManager.GetRequestNew Then
          objHistory.Request_Type = GeneralManager.GetRequestNew
        ElseIf blnReactivateUser = True Then
          objHistory.Request_Type = GeneralManager.GetRequestReactivate
        Else
          objHistory.Request_Type = GeneralManager.GetRequestModify
        End If
        objHistory.Request_ID = strRequestID
        objHistory.Status_Value = rObjHDP.Status_User

        objMessage = SystemAccessManager.InsertHistory(objHistory, rObjHDP.Effective_Date, rObjHDP.Effective_Time)

      End If


      'Dim objRequest As SystemAccess = Nothing
      ''save approval form
      'If strApprovalForm <> "" Then
      '  objRequest = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, strEmpID, "", "T", objMessage)
      '  If objRequest IsNot Nothing Then ReportManager.SaveSystemApprovalForm(objSystemAccess, strApprovalForm, objRequest.Request_ID, strEmpID, strUserID)
      'End If




      '--- release lock
      If (rObjHDP.Action = "UPDATE") Then
        objLocking = New Locking()
        objLocking.Company_Code = GeneralManager.GetCurrentCompanyCode
        objLocking.Section_ID = UserManager.GetUserObjectProperty().Section_ID
        objLocking.Record_ID = rObjHDP.User_Login_ID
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

  Public Shared Function SubmitTechnician(ByVal rObjHDP As HDP) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Server insertion/updating.                             ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing
    Dim objApproval As Approval = Nothing
    Dim objHDPTemp As HDP = Nothing
    Dim objHDPLive As HDP = Nothing
    Dim objUser As User = Nothing
    Dim strApprovalRequest As String = ""
    Dim strEmailFrom As String = ""
    Dim strEmailRecepient As String = ""
    Dim strEmailSubject As String = ""
    Dim strEmailMessage As String = ""
    Dim strEmailCC As String = ""
    Dim intUserID As Integer = 1
    Dim blnCopyRole As Boolean = False
    Dim intPasswordLength As Integer = GeneralManager.GetPasswordLength
    Try

      objMessage = New MessageObject()
      rObjHDP.Created_By = 1 ' GeneralManager.GetCurrentUserID
      rObjHDP.LastUpdated_By = 1 'GeneralManager.GetCurrentUserID

      objUser = UserManager.GetUser(GeneralManager.GetCurrentUserID, objMessage)
      If objUser IsNot Nothing Then
        intUserID = GetUserIDByEmployeeID(rObjHDP.System_Code, objUser.Employee_ID, objMessage)
        rObjHDP.Created_By = intUserID
        rObjHDP.LastUpdated_By = intUserID
      End If

      Dim objSystemAccess As SystemAccess
      objSystemAccess = SystemAccessManager.GetServer(rObjHDP.System_Code, objMessage)
      If rObjHDP.Action = "INSERT" Then
        '--- create new password
        rObjHDP.Password = EncryptPassword(GeneratePassword(intPasswordLength))
      End If
      If rObjHDP.Action = "UPDATE" Then
        strApprovalRequest = GeneralManager.GetRequestModify
      Else
        strApprovalRequest = GeneralManager.GetRequestNew
      End If
      'UPDATE 
      If rObjHDP.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        'UPDATE, from TEMP screen
        rObjHDP.Action = "UPDATE"
        rObjHDP.Source_Table_Type = GeneralManager.GetTemporaryTable
      Else
        'UPDATE , from Actual screen
        objHDPTemp = GetTechnician(rObjHDP.System_Code, GeneralManager.GetTemporaryTable, rObjHDP.User_ID, objMessage)
        If objHDPTemp.User_ID <> 0 Then
          'User is already on TEMP TABLE
          rObjHDP.Action = "UPDATE"
          rObjHDP.Source_Table_Type = GeneralManager.GetTemporaryTable
        Else
          rObjHDP.Action = "INSERT"
          objHDPLive = GetTechnician(rObjHDP.System_Code, "", rObjHDP.User_ID, objMessage)
          If objHDPLive IsNot Nothing Then
            If objHDPLive.User_ID <> "0" Then
              rObjHDP.Password = objHDPLive.Password
              rObjHDP.Created_By = objHDPLive.Created_By
              rObjHDP.Creation_Date = objHDPLive.Creation_Date
              blnCopyRole = True
            End If
          End If
          rObjHDP.Source_Table_Type = GeneralManager.GetTemporaryTable

        End If
      End If

      Call HDPDB.InsertUpdateTechnician(rObjHDP, objMessage)
      intUserID = objMessage.ReturnKey
      If blnCopyRole = True Then
        Dim lstTechnicianRole As List(Of HDP) = New List(Of HDP)
        Dim objTechnicianRole As HDP = Nothing
        Dim objTechnicianRoleInsert As HDP = Nothing
        lstTechnicianRole = HDPManager.GetTechnicianRoles(rObjHDP.System_Code, GeneralManager.GetTemporaryTable, rObjHDP.User_ID, objMessage, "")
        For Each objTechnicianRole In lstTechnicianRole
          objTechnicianRole.Source_Table_Type = GeneralManager.GetTemporaryTable
          objMessage = HDPManager.DeleteTechnicianRole(objTechnicianRole)
        Next
        lstTechnicianRole = HDPManager.GetTechnicianRoles(rObjHDP.System_Code, "", rObjHDP.User_ID, objMessage, "")
        For Each objTechnicianRole In lstTechnicianRole
          objTechnicianRoleInsert = HDPManager.GetTechnicianRole(rObjHDP.System_Code, "", rObjHDP.User_ID, objTechnicianRole.Role_ID, objMessage)
          objTechnicianRoleInsert.Source_Table_Type = GeneralManager.GetTemporaryTable
          objTechnicianRoleInsert.Action = "INSERT"
          objMessage = HDPManager.InsertTechnicianRole(objTechnicianRole)
        Next

        'Technician Group
        Dim lstTechnicianGroup As List(Of HDP) = New List(Of HDP)
        Dim objTechnicianGroup As HDP = Nothing
        Dim objTechnicianGroupInsert As HDP = Nothing
        lstTechnicianGroup = HDPManager.GetTechnicianGroups(rObjHDP.System_Code, GeneralManager.GetTemporaryTable, rObjHDP.User_ID, objMessage, "")
        For Each objTechnicianGroup In lstTechnicianGroup
          objTechnicianGroup.Source_Table_Type = GeneralManager.GetTemporaryTable
          objMessage = HDPManager.DeleteTechnicianGroup(objTechnicianGroup)
        Next
        lstTechnicianGroup = HDPManager.GetTechnicianGroups(rObjHDP.System_Code, "", rObjHDP.User_ID, objMessage, "")
        For Each objTechnicianGroup In lstTechnicianGroup
          objTechnicianGroupInsert = HDPManager.GetTechnicianGroup(rObjHDP.System_Code, "", rObjHDP.User_ID, objTechnicianGroup.Group_ID, objMessage)
          objTechnicianGroupInsert.Source_Table_Type = GeneralManager.GetTemporaryTable
          objTechnicianGroupInsert.Action = "INSERT"
          objMessage = HDPManager.InsertTechnicianGroup(objTechnicianGroup)
        Next

      End If



      Dim strEmpID As String
      Dim strUserID As String
      Dim strApprovalForm As String

      Dim objSystemUserManager As BaseUserManager = BaseUserManager.GetInstance(objSystemAccess)
      Dim objSystemUser As BaseUser = objSystemUserManager.GetSystemUser(GeneralManager.GetTemporaryTable, "T" & rObjHDP.User_ID, objMessage)

      strEmpID = objSystemUser.Employee_ID
      strUserID = objSystemUser.User_ID
      strApprovalForm = objSystemUser.Approval_Form

      Dim objRequest As SystemAccess = Nothing
      'save approval form
      If strApprovalForm <> "" And rObjHDP.Action <> "INSERT" Then
        objRequest = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, strEmpID, "", "T", objMessage)
        If objRequest IsNot Nothing Then
          objSystemAccess.OnBehalf_By = objRequest.OnBehalf_By
          ReportManager.SaveSystemApprovalForm(objSystemAccess, strApprovalForm, objRequest.Request_ID, strEmpID, strUserID)
        End If
      End If


      Dim strRequestID As String = ""
      objSystemAccess.User_ID = "T" & rObjHDP.User_ID
      objSystemAccess.Employee_ID = rObjHDP.Employee_ID

      If objMessage.MsgCode = "" Then
        If objHDPTemp IsNot Nothing Then
          objSystemAccess.Previous_Status = objHDPTemp.Approval_Status
        End If
        If rObjHDP.Action = "INSERT" And rObjHDP.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          objSystemAccess.Employee_ID = rObjHDP.Employee_ID
          objSystemAccess.Request_Type = strApprovalRequest
          objSystemAccess.Requested_Effective_Date = IIf(rObjHDP.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjHDP.Effective_Date & " " & rObjHDP.Effective_Time)
          objSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval
          objSystemAccess.Request_Remarks = rObjHDP.Request_Remarks
          objSystemAccess.User_Type = "T"
          SystemAccessManager.InsertRequest(objSystemAccess)
          rObjHDP.Request_ID = objSystemAccess.Request_ID
        ElseIf rObjHDP.Action = "UPDATE" And rObjHDP.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          If rObjHDP.Request_ID = "" Then
            Dim objLastRequest As SystemAccess = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, rObjHDP.Employee_ID, objSystemAccess.Request_Type, "T", objMessage)
            If objLastRequest IsNot Nothing Then
              objSystemAccess.OnBehalf_By = objLastRequest.OnBehalf_By
              rObjHDP.Request_ID = objLastRequest.Request_ID
            End If
          End If
          objSystemAccess.Request_ID = rObjHDP.Request_ID
          objSystemAccess.Request_By = objRequest.Request_By
          objSystemAccess.OnBehalf_By = objRequest.OnBehalf_By
          SystemAccessManager.VerifyUpdateRequester(objSystemAccess)

          objSystemAccess.Requested_Effective_Date = rObjHDP.Effective_Date & " " & rObjHDP.Effective_Time
          objSystemAccess.Request_Remarks = rObjHDP.Request_Remarks
          objSystemAccess.User_Type = "T"
          SystemAccessManager.UpdateRequestEffectiveDate(objSystemAccess)

          objSystemAccess.Status = GeneralManager.GetStatusActive
          objSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval
          SystemAccessManager.UpdateRequestStatus(objSystemAccess, "")
        End If

        '--- Requester is both TopMgmt & AppOwner
        If objSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingEffectiveDate Then
          ApprovalManager.TransferHDPUsers(objSystemAccess, "", objMessage)
        End If

        BaseUserManager.InsertUpdateRequestUser(rObjHDP)
      End If

      '--- release lock
      'If (rObjHDP.Action = "UPDATE") Then
      objLocking = New Locking()
      objLocking.Company_Code = GeneralManager.GetCurrentCompanyCode
      objLocking.Section_ID = UserManager.GetUserObjectProperty().Section_ID
      objLocking.Record_ID = rObjHDP.User_Login_ID
      Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      'End If
      objMessage.ReturnKey = intUserID
      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    Catch exMsg As Exception
      Return objMessage
      Throw
    End Try

  End Function


  Public Shared Function GetTechnicianIDByLoginID(ByVal rStrSystemCode As String, ByVal rStrUserLoginID As String, ByRef rObjMessage As MessageObject) As Integer

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a Server record.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim intResult As Integer = 0

    Try

      rObjMessage = New MessageObject()
      intResult = HDPDB.GetTechnicianIDByLoginID(rStrSystemCode, "", rStrUserLoginID, rObjMessage)
      If intResult = 0 Then
        intResult = HDPDB.GetTechnicianIDByLoginID(rStrSystemCode, GeneralManager.GetTemporaryTable, rStrUserLoginID, rObjMessage)
      End If
      'If intResult = 0 Then
      '  intResult = HDPDB.GetTechnicianIDByEmployeeID(rStrSystemCode, "", rStrUserLoginID, rObjMessage)
      '  If intResult = 0 Then
      '    intResult = HDPDB.GetTechnicianIDByEmployeeID(rStrSystemCode, GeneralManager.GetTemporaryTable, rStrUserLoginID, rObjMessage)
      '  End If
      'End If
      Return intResult

    Catch ex As Exception
      Return intResult
      Throw
    End Try

  End Function

  Public Shared Function GetTechnicianIDByEmployeeID(ByVal rStrSystemCode As String, ByVal rStrUserEmployeeID As String, ByRef rObjMessage As MessageObject) As Integer

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a Server record.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim intResult As Integer = 0

    Try

      rObjMessage = New MessageObject()
      intResult = GetTechnicianIDByEmployeeID(rStrSystemCode, "", rStrUserEmployeeID, rObjMessage)
      If intResult = 0 Then
        intResult = GetTechnicianIDByEmployeeID(rStrSystemCode, GeneralManager.GetTemporaryTable, rStrUserEmployeeID, rObjMessage)
      End If
      Return intResult

    Catch ex As Exception
      Return intResult
      Throw
    End Try

  End Function

  Public Shared Function GetTechnicianIDByEmployeeID(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserEmployeeID As String, ByRef rObjMessage As MessageObject) As Integer

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a Server record.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim intResult As Integer = 0

    Try

      rObjMessage = New MessageObject()
      intResult = HDPDB.GetTechnicianIDByEmployeeID(rStrSystemCode, rStrSourceTableType, rStrUserEmployeeID, rObjMessage)
       
      Return intResult

    Catch ex As Exception
      Return intResult
      Throw
    End Try

  End Function

  Public Shared Function DeleteTechnician(ByVal rObjHDP As HDP, ByVal rMassDisabled As Boolean) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs user deletion.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing
    Dim objHDPTemp As HDP = Nothing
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
      objHDPTemp = GetTechnician(rObjHDP.System_Code, "", rObjHDP.User_ID, objMessage)
      objSystemAccess = SystemAccessManager.GetServer(rObjHDP.System_Code, objMessage)

      rObjHDP.Created_By = GeneralManager.GetCurrentUserID
      rObjHDP.LastUpdated_By = GeneralManager.GetCurrentUserID
      If objHDPTemp IsNot Nothing Then
        rObjHDP.Password = objHDPTemp.Password
        rObjHDP.Created_By = objHDPTemp.Created_By
        rObjHDP.Creation_Date = objHDPTemp.Creation_Date
      End If

      rObjHDP.Status_User = False
      Call HDPDB.DeleteTechnician(rObjHDP, rMassDisabled, objMessage)
      If rObjHDP.Source_Table_Type = GeneralManager.GetTemporaryTable Then

        'ApprovalManager.DeleteApproval(rObjHDP.System_Code, "T" & rObjHDP.User_ID)

        Dim objLastRequest As SystemAccess = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, rObjHDP.Employee_ID, "", "T", objMessage)
        objLastRequest.Previous_Status = objLastRequest.Request_Status
        objLastRequest.Request_Status = GeneralManager.GetRequestStatusCancelled
        SystemAccessManager.UpdateRequestStatus(objLastRequest, "", rMassDisabled)
      Else
        If objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval And rMassDisabled = False Then

          Dim objHistory As SystemAccess = New SystemAccess
          objHistory.Company_Code = GeneralManager.GetCurrentCompanyCode
          objHistory.System_Code = rObjHDP.System_Code
          objHistory.User_ID_Value = rObjHDP.User_Login_ID
          objHistory.Request_Type = GeneralManager.GetRequestDelete
          objHistory.Status_Value = rObjHDP.Status_User

          objMessage = SystemAccessManager.InsertHistory(objHistory, rObjHDP.Effective_Date, rObjHDP.Effective_Time)

        End If
        objSystemAccess.User_Type = "T"
        objSystemAccess.User_ID = "T" & rObjHDP.User_ID
        objSystemAccess.Employee_ID = rObjHDP.Employee_ID
        If rMassDisabled = True Then
          objSystemAccess.Request_Type = GeneralManager.GetRequestDisable
          objSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingEffectiveDate
        Else
          objSystemAccess.Request_Type = GeneralManager.GetRequestDelete
          objSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval
        End If
        objSystemAccess.Requested_Effective_Date = IIf(rObjHDP.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjHDP.Effective_Date & " " & rObjHDP.Effective_Time)

        objSystemAccess.Request_Remarks = rObjHDP.Request_Remarks
        SystemAccessManager.InsertRequest(objSystemAccess)

      End If

      '--- release lock
      'If (rObjHDP.Action = "UPDATE") Then
      objLocking = New Locking()
      objLocking.Company_Code = GeneralManager.GetCurrentCompanyCode
      objLocking.Section_ID = UserManager.GetUserObjectProperty().Section_ID
      objLocking.Record_ID = rObjHDP.User_Login_ID
      Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      'End If

      Return objMessage
    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function ReactivateTechnician(ByVal rObjHDP As HDP) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs user deletion.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      rObjHDP.Status_User = True
      rObjHDP.Company_Code = GeneralManager.GetCurrentCompanyCode
      'rObjHDP.Action = "UPDATE"
      rObjHDP.Action = GeneralManager.GetRequestReactivate
      'Call HDPDB.UpdateUserStatus(rObjHDP, objMessage)
      objMessage = HDPManager.InsertUpdateTechnician(rObjHDP)
      'Dim objHistory As SystemAccess = New SystemAccess
      'objHistory.Company_Code = rObjHDP.Company_Code
      'objHistory.System_Code = rObjHDP.System_Code
      'objHistory.User_ID_Value = rObjHDP.User_ID
      'objHistory.Request_Type = GeneralManager.GetRequestModify
      'objHistory.Status_Value = rObjHDP.Status_User

      'objMessage = SystemAccessManager.InsertHistory(objHistory)

      Return objMessage
    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function GetTechnicianListByReportingTo(ByVal rStrSystemCode As String, ByVal rStrRequesterID As String) As DataSet

    '-------------------------------------------------------------------------------------------------
    '---  1. This section binds Customer Sales Order Item Details - Customer Quotation No Drop Down List                                                                                 
    '-------------------------------------------------------------------------------------------------

    Dim objMessage As MessageObject = Nothing
    Dim dtsThis As DataSet = Nothing

    objMessage = New MessageObject()

    dtsThis = HDPDB.GetTechnicianListByReportingTo(rStrSystemCode, rStrRequesterID, objMessage)

    Return dtsThis

  End Function

  Public Shared Function TransferTechnician(ByVal rObjHDP As HDP) As MessageObject
    Dim objMessage As MessageObject = Nothing
    Dim intUserID As Integer = rObjHDP.User_ID
    Dim intLiveUserID As Integer = 0
    Try
      intLiveUserID = HDPDB.GetTechnicianIDByLoginID(rObjHDP.System_Code, "", rObjHDP.User_Login_ID, objMessage)
      Dim lstTechnicianRoleTemp As List(Of HDP) = New List(Of HDP)
      Dim lstTechnicianRole As List(Of HDP) = New List(Of HDP)
      If intLiveUserID <> 0 Then
        lstTechnicianRole = HDPManager.GetTechnicianRoles(rObjHDP.System_Code, "", intLiveUserID, objMessage, "")
      End If
      lstTechnicianRoleTemp = HDPManager.GetTechnicianRoles(rObjHDP.System_Code, GeneralManager.GetTemporaryTable, rObjHDP.User_ID, objMessage, "")
      Dim objTechnicianRole As HDP

      For i = 0 To lstTechnicianRole.Count - 1
        objTechnicianRole = lstTechnicianRole(i)
        HDPDB.DeleteTechnicianRole(objTechnicianRole, objMessage)
      Next

      Dim lstTechnicianGroupTemp As List(Of HDP) = New List(Of HDP)
      Dim lstTechnicianGroup As List(Of HDP) = New List(Of HDP)
      If intLiveUserID <> 0 Then
        lstTechnicianGroup = HDPManager.GetTechnicianGroups(rObjHDP.System_Code, "", intLiveUserID, objMessage, "")
      End If
      lstTechnicianGroupTemp = HDPManager.GetTechnicianGroups(rObjHDP.System_Code, GeneralManager.GetTemporaryTable, rObjHDP.User_ID, objMessage, "")
      Dim objTechnicianGroup As HDP

      For i = 0 To lstTechnicianGroup.Count - 1
        objTechnicianGroup = lstTechnicianGroup(i)
        HDPDB.DeleteTechnicianGroup(objTechnicianGroup, objMessage)
      Next
      'Transfer HDP User
      rObjHDP.Action = "UPDATE"
      If intLiveUserID = 0 Then
        rObjHDP.Action = "INSERT"
      Else
        rObjHDP.User_ID = intLiveUserID
      End If
      rObjHDP.Source_Table_Type = ""
      HDPDB.InsertUpdateTechnician(rObjHDP, objMessage)
      'If rObjHDP.User_ID <> intUserID Then
      '  SystemAccessManager.UpdateHistory(rObjHDP.System_Code, intUserID, rObjHDP.User_ID)
      'End If
      For i = 0 To lstTechnicianRoleTemp.Count - 1
        objTechnicianRole = lstTechnicianRoleTemp(i)
        objTechnicianRole = HDPManager.GetTechnicianRole(rObjHDP.System_Code, GeneralManager.GetTemporaryTable, intUserID, objTechnicianRole.Role_ID, objMessage)
        objTechnicianRole.Source_Table_Type = ""
        objTechnicianRole.Action = "INSERT"
        objTechnicianRole.User_ID = rObjHDP.User_ID
        HDPDB.InsertTechnicianRole(objTechnicianRole, objMessage)
      Next

      For i = 0 To lstTechnicianGroupTemp.Count - 1
        objTechnicianGroup = lstTechnicianGroupTemp(i)
        objTechnicianGroup = HDPManager.GetTechnicianGroup(rObjHDP.System_Code, GeneralManager.GetTemporaryTable, intUserID, objTechnicianGroup.Group_ID, objMessage)
        objTechnicianGroup.Source_Table_Type = ""
        objTechnicianGroup.Action = "INSERT"
        objTechnicianGroup.User_ID = rObjHDP.User_ID
        HDPDB.InsertTechnicianGroup(objTechnicianGroup, objMessage)
      Next

      rObjHDP.Source_Table_Type = GeneralManager.GetTemporaryTable
      rObjHDP.User_ID = intUserID
      HDPDB.DeleteTechnician(rObjHDP, False, objMessage)
      objMessage = ApprovalManager.DeleteApproval(rObjHDP.System_Code, "T" & rObjHDP.Employee_ID, "T")
      Return objMessage
    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function ResetTechnicianPassword(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject, ByVal rBlnSendEmail As Boolean) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section reset password.                                                  ---
    '-----------------------------------------------------------------------------------------

    Dim strEmailFrom As String = ""
    Dim strEmailRecepient As String = ""
    Dim strEmailSubject As String = ""
    Dim strEmailMessage As String = ""
    Dim intPasswordLength As Integer = GeneralManager.GetPasswordLength
    Dim objHDP As HDP = Nothing
    Dim strPassword As String = ""
    Try

      rObjMessage = New MessageObject()
      objHDP = HDPDB.GetTechnician(rStrSystemCode, rStrSourceTableType, rStrUserID, rObjMessage)


      '--- create new password
      strPassword = GeneratePassword(intPasswordLength)
      objHDP.Password = EncryptPassword(strPassword)

      '--- Update User password
      objHDP.LastUpdated_By = GeneralManager.GetCurrentUserID

      Call HDPDB.UpdateTechnicianPassword(objHDP, rObjMessage)
      If rBlnSendEmail = True Then
        Dim objHistory As SystemAccess = New SystemAccess
        objHistory.Company_Code = GeneralManager.GetCurrentCompanyCode
        objHistory.System_Code = objHDP.System_Code
        objHistory.User_ID_Value = objHDP.User_Login_ID
        objHistory.Request_Type = GeneralManager.GetRequestResetPassword
        objHistory.Status_Value = objHDP.Status_User

        rObjMessage = SystemAccessManager.InsertHistory(objHistory, "", "")

        '--- Email password to user
        '--- Get the from
        strEmailFrom = GeneralManager.GetEmailAddress
        '--- Get the recepient
        strEmailRecepient = objHDP.Email
        '--- Get the subject
        strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailResetPasswordSubjectApp")
        '--- Get the content of the Email template.
        strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailResetPasswordMessageApp")


        'Replace the following with actual values
        strEmailSubject = strEmailSubject.Replace("<App>", objHDP.System_Description)
        strEmailMessage = strEmailMessage.Replace("<UserID>", objHDP.User_Login_ID)
        strEmailMessage = strEmailMessage.Replace("<UserName>", objHDP.User_Name)
        strEmailMessage = strEmailMessage.Replace("<Password>", strPassword)


        GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", "", strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeResetUserPassword, objHDP.System_Description & "(" & objHDP.User_Login_ID & ")")
        '--- end of Email password to user
      End If
      Return strPassword

    Catch ex As Exception
      Return strPassword
      Throw
    End Try

  End Function

  Private Shared Function GeneratePassword(ByVal rIntPasswordLength As Integer) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section generates a random password with the specified length.           ---
    '---  2. The password will only contain digits and letters                             ---
    '---     (either lowercase or uppercase)                                               ---
    '---  3. Example: generating a password of 6 chars                                     ---
    '---     Dim password As String = GeneratePassword(6)                                  ---
    '-----------------------------------------------------------------------------------------

    Dim strPassword As String = String.Empty
    Dim rnd As New Random()

    While strPassword.Length < rIntPasswordLength
      Select Case rnd.Next(3)
        Case 0
          '--- Numeric Chars
          strPassword += Convert.ToChar(rnd.Next(48, 58))
        Case 1
          '--- Upper Chars
          strPassword += Convert.ToChar(rnd.Next(65, 91))
        Case 2
          '--- Lower Chars
          strPassword += Convert.ToChar(rnd.Next(97, 123))
      End Select
    End While

    Return Convert.ToString(strPassword)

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

#End Region

#Region "Public Functions (Technician Role)"

  Public Shared Function GetTechnicianRoles(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, _
                                     ByVal rStrUserID As String, ByRef rObjMessage As MessageObject, _
                                     ByVal rStrSort As String) As List(Of HDP)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Server browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim lstHDP As List(Of HDP) = New List(Of HDP)

    Try

      rObjMessage = New MessageObject()
      lstHDP = HDPDB.GetTechnicianRoles(rStrSystemCode, rStrSourceTableType, rStrUserID, rObjMessage, rStrSort)
      Return lstHDP

    Catch ex As Exception
      Return lstHDP
      Throw
    End Try

  End Function

  Public Shared Function GetTechnicianRole(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, _
                                     ByVal rStrUserID As String, ByVal rStrRoleID As String, _
                                     ByRef rObjMessage As MessageObject) As HDP

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a Server record.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objHDP As HDP = Nothing

    Try

      rObjMessage = New MessageObject()
      objHDP = HDPDB.GetTechnicianRole(rStrSystemCode, rStrSourceTableType, rStrUserID, rStrRoleID, rObjMessage)
      Return objHDP

    Catch ex As Exception
      Return objHDP
      Throw
    End Try

  End Function

  Public Shared Function InsertTechnicianRole(ByVal rObjHDP As HDP) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Server insertion/updating.                             ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing
    Dim objMessageResult As MessageObject = Nothing
    Dim objApproval As Approval = Nothing
    Dim objHDPLive As HDP = Nothing
    Dim objHDPTemp As HDP = Nothing

    Dim objUser As User = Nothing
    Dim strApprovalRequest As String = ""
    Dim strEmailFrom As String = ""
    Dim strEmailRecepient As String = ""
    Dim strEmailSubject As String = ""
    Dim strEmailMessage As String = ""
    Try

      objMessage = New MessageObject()
      objMessageResult = New MessageObject()
      rObjHDP.Created_ByName = GeneralManager.GetCurrentUserID
      rObjHDP.LastUpdated_ByName = GeneralManager.GetCurrentUserID
      objUser = UserManager.GetUser(GeneralManager.GetCurrentUserID, objMessage)
      If objUser IsNot Nothing Then
        rObjHDP.Created_By = 1
        rObjHDP.LastUpdated_By = 1
      End If

      Dim objSystemAccess As SystemAccess
      objSystemAccess = SystemAccessManager.GetServer(rObjHDP.System_Code, objMessage)

      objHDPTemp = GetTechnician(rObjHDP.System_Code, GeneralManager.GetTemporaryTable, rObjHDP.User_ID, objMessage)
      If objHDPTemp.User_Login_ID = "" Then
        objHDPTemp = GetTechnician(rObjHDP.System_Code, "", rObjHDP.User_ID, objMessage)
        objHDPTemp.Action = "UPDATE"
        'objMessage = InsertUpdateTechnician(objHDPTemp)
        If objMessage.MsgCode <> "" Then
          Return objMessage
        End If
      End If
      rObjHDP.Source_Table_Type = GeneralManager.GetTemporaryTable

      If rObjHDP.Action = "INSERT" Then
        objHDPTemp = HDPManager.GetTechnicianRole(rObjHDP.System_Code, GeneralManager.GetTemporaryTable, rObjHDP.User_ID, rObjHDP.Role_ID, objMessage)
        If objHDPTemp IsNot Nothing Then
          If objHDPTemp.Role_Name <> "" Then
            objMessage = New MessageObject
            objMessage.MsgCode = "DuplicationRecordUserGroup"
            objMessage.MsgType = "W"
            Return objMessage
          End If
        End If
      End If

      Call HDPDB.InsertTechnicianRole(rObjHDP, objMessageResult)

      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function DeleteTechnicianRole(ByVal rObjHDP As HDP) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs user deletion.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing
    Dim objHDPTemp As HDP = Nothing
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
      objSystemAccess = SystemAccessManager.GetServer(rObjHDP.System_Code, objMessage)

      objHDPTemp = GetTechnician(rObjHDP.System_Code, GeneralManager.GetTemporaryTable, rObjHDP.User_ID, objMessage)
      If objHDPTemp.User_ID = 0 Then
        objHDPTemp = GetTechnician(rObjHDP.System_Code, "", rObjHDP.User_ID, objMessage)
        objHDPTemp.System_Code = rObjHDP.System_Code
        objMessage = InsertUpdateTechnician(objHDPTemp)
        If objMessage.MsgCode <> "" Then
          Return objMessage
        End If
      End If
      rObjHDP.Source_Table_Type = GeneralManager.GetTemporaryTable


      Call HDPDB.DeleteTechnicianRole(rObjHDP, objMessage)

      Return objMessage
    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

#End Region

#Region "Public Functions (Technician Group)"

  Public Shared Function GetTechnicianGroups(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, _
                                     ByVal rStrUserID As String, ByRef rObjMessage As MessageObject, _
                                     ByVal rStrSort As String) As List(Of HDP)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Server browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim lstHDP As List(Of HDP) = New List(Of HDP)

    Try

      rObjMessage = New MessageObject()
      lstHDP = HDPDB.GetTechnicianGroups(rStrSystemCode, rStrSourceTableType, rStrUserID, rObjMessage, rStrSort)
      Return lstHDP

    Catch ex As Exception
      Return lstHDP
      Throw
    End Try

  End Function

  Public Shared Function GetTechnicianGroup(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, _
                                     ByVal rStrUserID As String, ByVal rStrGroupID As String, _
                                     ByRef rObjMessage As MessageObject) As HDP

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a Server record.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objHDP As HDP = Nothing

    Try

      rObjMessage = New MessageObject()
      objHDP = HDPDB.GetTechnicianGroup(rStrSystemCode, rStrSourceTableType, rStrUserID, rStrGroupID, rObjMessage)
      Return objHDP

    Catch ex As Exception
      Return objHDP
      Throw
    End Try

  End Function

  Public Shared Function InsertTechnicianGroup(ByVal rObjHDP As HDP) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Server insertion/updating.                             ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing
    Dim objMessageResult As MessageObject = Nothing
    Dim objApproval As Approval = Nothing
    Dim objHDPLive As HDP = Nothing
    Dim objHDPTemp As HDP = Nothing

    Dim objUser As User = Nothing
    Dim strApprovalRequest As String = ""
    Dim strEmailFrom As String = ""
    Dim strEmailRecepient As String = ""
    Dim strEmailSubject As String = ""
    Dim strEmailMessage As String = ""
    Try

      objMessage = New MessageObject()
      objMessageResult = New MessageObject()
      rObjHDP.Created_ByName = GeneralManager.GetCurrentUserID
      rObjHDP.LastUpdated_ByName = GeneralManager.GetCurrentUserID
      objUser = UserManager.GetUser(GeneralManager.GetCurrentUserID, objMessage)
      If objUser IsNot Nothing Then
        rObjHDP.Created_By = 1
        rObjHDP.LastUpdated_By = 1
      End If

      Dim objSystemAccess As SystemAccess
      objSystemAccess = SystemAccessManager.GetServer(rObjHDP.System_Code, objMessage)

      'objHDPTemp = GetTechnician(rObjHDP.System_Code, GeneralManager.GetTemporaryTable, rObjHDP.User_ID, objMessage)
      'If objHDPTemp.User_Login_ID = "" Then
      '  objHDPTemp = GetTechnician(rObjHDP.System_Code, "", rObjHDP.User_ID, objMessage)
      '  objHDPTemp.Action = "UPDATE"
      '  objMessage = InsertUpdateTechnician(objHDPTemp)
      '  If objMessage.MsgCode <> "" Then
      '    Return objMessage
      '  End If
      'End If
      rObjHDP.Source_Table_Type = GeneralManager.GetTemporaryTable

      If rObjHDP.Action = "INSERT" Then
        objHDPTemp = HDPManager.GetTechnicianGroup(rObjHDP.System_Code, GeneralManager.GetTemporaryTable, rObjHDP.User_ID, rObjHDP.Role_ID, objMessage)
        If objHDPTemp IsNot Nothing Then
          If objHDPTemp.Role_Name <> "" Then
            objMessage = New MessageObject
            objMessage.MsgCode = "DuplicationRecordUserGroup"
            objMessage.MsgType = "W"
            Return objMessage
          End If
        End If
      End If

      Call HDPDB.InsertTechnicianGroup(rObjHDP, objMessageResult)

      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function DeleteTechnicianGroup(ByVal rObjHDP As HDP) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs user deletion.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing
    Dim objHDPTemp As HDP = Nothing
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
      objSystemAccess = SystemAccessManager.GetServer(rObjHDP.System_Code, objMessage)

      objHDPTemp = GetTechnician(rObjHDP.System_Code, GeneralManager.GetTemporaryTable, rObjHDP.User_ID, objMessage)
      If objHDPTemp.User_ID = 0 Then
        objHDPTemp = GetTechnician(rObjHDP.System_Code, "", rObjHDP.User_ID, objMessage)
        objMessage = InsertUpdateTechnician(objHDPTemp)
        If objMessage.MsgCode <> "" Then
          Return objMessage
        End If
      End If
      rObjHDP.Source_Table_Type = GeneralManager.GetTemporaryTable


      Call HDPDB.DeleteTechnicianGroup(rObjHDP, objMessage)

      Return objMessage
    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

#End Region

#Region "Public Functions (Master List)"


  Public Shared Function GetDepartments(ByVal rStrSystemCode As String, ByVal rStrDepartmentName As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of HDP)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Server browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim lstHDP As List(Of HDP) = New List(Of HDP)

    Try

      rObjMessage = New MessageObject()
      lstHDP = GetDepartments(rStrSystemCode, rStrDepartmentName, GeneralManager.GetConnectionString, rObjMessage, rStrSort)
      Return lstHDP

    Catch ex As Exception
      Return lstHDP
      Throw
    End Try

  End Function

  Public Shared Function GetDepartments(ByVal rStrSystemCode As String, ByVal rStrDepartmentName As String, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of HDP)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Server browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim lstHDP As List(Of HDP) = New List(Of HDP)

    Try

      rObjMessage = New MessageObject()
      lstHDP = HDPDB.GetDepartments(rStrSystemCode, rStrDepartmentName, rStrConnString, rObjMessage, rStrSort)
      Return lstHDP

    Catch ex As Exception
      Return lstHDP
      Throw
    End Try

  End Function

  Public Shared Function GetDepartmentList(ByVal rStrSystemCode As String) As DataSet

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master list.                                               ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------


    Dim objMessage As MessageObject = Nothing

    Dim dtsThis As DataSet = Nothing

    objMessage = New MessageObject()

    dtsThis = HDPDB.GetDepartmentList(rStrSystemCode, objMessage)
    Return dtsThis

  End Function

  Public Shared Function GetDepartmentCode(ByVal rStrSystemCode As String, ByVal rStrDepartmentName As String, ByRef rObjMessage As MessageObject) As Integer

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a Server record.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim intDepartmentCode As Integer = 1

    Try

      rObjMessage = New MessageObject()
      intDepartmentCode = HDPDB.GetDepartmentCode(rStrSystemCode, rStrDepartmentName, rObjMessage)
      Return intDepartmentCode

    Catch ex As Exception
      Return intDepartmentCode
      Throw
    End Try

  End Function


  Public Shared Function GetLocations(ByVal rStrSystemCode As String, ByVal rStrLocationName As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of HDP)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Server browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim lstHDP As List(Of HDP) = New List(Of HDP)

    Try

      rObjMessage = New MessageObject()
      lstHDP = HDPDB.GetLocations(rStrSystemCode, rStrLocationName, rObjMessage, rStrSort)
      Return lstHDP

    Catch ex As Exception
      Return lstHDP
      Throw
    End Try

  End Function

  Public Shared Function GetLocationList(ByVal rStrSystemCode As String) As DataSet

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master list.                                               ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------


    Dim objMessage As MessageObject = Nothing

    Dim dtsThis As DataSet = Nothing

    objMessage = New MessageObject()

    dtsThis = HDPDB.GetLocationList(rStrSystemCode, objMessage)
    Return dtsThis

  End Function

  Public Shared Function GetSubDepartmentList(ByVal rStrSystemCode As String) As DataSet

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master list.                                               ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------


    Dim objMessage As MessageObject = Nothing

    Dim dtsThis As DataSet = Nothing

    objMessage = New MessageObject()

    dtsThis = HDPDB.GetSubDepartmentList(rStrSystemCode, objMessage)
    Return dtsThis

  End Function

  Public Shared Function GetTechnicianGroupList(ByVal rStrSystemCode As String) As DataSet

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master list.                                               ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------


    Dim objMessage As MessageObject = Nothing

    Dim dtsThis As DataSet = Nothing

    objMessage = New MessageObject()

    dtsThis = HDPDB.GetTechnicianGroupList(rStrSystemCode, objMessage)
    Return dtsThis

  End Function

  Public Shared Function GetTechnicianRoleList(ByVal rStrSystemCode As String) As DataSet

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master list.                                               ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------


    Dim objMessage As MessageObject = Nothing

    Dim dtsThis As DataSet = Nothing

    objMessage = New MessageObject()

    dtsThis = HDPDB.GetTechnicianRoleList(rStrSystemCode, objMessage)
    Return dtsThis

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

    dtsThis = HDPDB.GetRoleList(rStrSystemCode, objMessage)
    Return dtsThis

  End Function

  Public Shared Function GetRoles(ByVal rStrSystemCode As String, ByVal rStrRoleName As String, ByVal rStrRoleDesc As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of HDP)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Server browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim lstHDP As List(Of HDP) = New List(Of HDP)

    Try

      rObjMessage = New MessageObject()
      lstHDP = HDPDB.GetRoles(rStrSystemCode, rStrRoleName, rStrRoleDesc, rObjMessage, rStrSort)
      Return lstHDP

    Catch ex As Exception
      Return lstHDP
      Throw
    End Try

  End Function

  Public Shared Function GetRole(ByVal rStrSystemCode As String, ByVal rIntRoleID As Integer, ByRef rObjMessage As MessageObject) As HDP

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a Server record.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objHDP As HDP = Nothing

    Try

      rObjMessage = New MessageObject()
      objHDP = HDPDB.GetRole(rStrSystemCode, rIntRoleID, rObjMessage)
      Return objHDP

    Catch ex As Exception
      Return objHDP
      Throw
    End Try

  End Function

  Public Shared Function InsertUpdateRole(ByVal rObjHDP As HDP) As MessageObject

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
      rObjHDP.Created_ByName = GeneralManager.GetCurrentUserID
      rObjHDP.LastUpdated_ByName = GeneralManager.GetCurrentUserID
      objUser = UserManager.GetUser(GeneralManager.GetCurrentUserID, objMessage)
      If objUser IsNot Nothing Then
        rObjHDP.Created_By = 1
        rObjHDP.LastUpdated_By = 1
      End If
      Dim objSystemAccess As SystemAccess
      objSystemAccess = SystemAccessManager.GetServer(rObjHDP.System_Code, objMessage)

      Call HDPDB.InsertUpdateRole(rObjHDP, objMessageResult)


      Dim strEmpID As String
      Dim strUserID As String
      Dim strApprovalForm As String

      Dim objSystemUserManager As BaseUserManager = BaseUserManager.GetInstance(objSystemAccess)
      Dim objSystemUser As BaseUser = objSystemUserManager.GetSystemUser(GeneralManager.GetTemporaryTable, "T" & rObjHDP.User_ID, objMessage)

      strEmpID = objSystemUser.Employee_ID
      strUserID = objSystemUser.User_ID
      strApprovalForm = objSystemUser.Approval_Form

      Dim objRequest As SystemAccess = Nothing
      'save approval form
      If strApprovalForm <> "" Then
        objRequest = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, strEmpID, "", "T", objMessage)
        If objRequest IsNot Nothing Then ReportManager.SaveSystemApprovalForm(objSystemAccess, strApprovalForm, objRequest.Request_ID, strEmpID, strUserID)
      End If


      '--- release lock
      If (rObjHDP.Action = "UPDATE") Then
        objLocking = New Locking()
        objLocking.Company_Code = GeneralManager.GetCurrentCompanyCode
        objLocking.Section_ID = UserManager.GetUserObjectProperty().Section_ID
        objLocking.Record_ID = rObjHDP.Role_ID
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

  Public Shared Function DeleteRole(ByVal rObjHDP As HDP) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs user deletion.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing
    Dim objUser As User = Nothing

    Dim objSystemAccess As SystemAccess

    Try

      objMessage = New MessageObject()
      objSystemAccess = SystemAccessManager.GetServer(rObjHDP.System_Code, objMessage)

      rObjHDP.Created_ByName = GeneralManager.GetCurrentUserID
      rObjHDP.LastUpdated_ByName = GeneralManager.GetCurrentUserID
      objUser = UserManager.GetUser(GeneralManager.GetCurrentUserID, objMessage)
      If objUser IsNot Nothing Then
        rObjHDP.Created_By = 1
        rObjHDP.LastUpdated_By = 1
      End If
      rObjHDP.Status_User = False
      Call HDPDB.DeleteRole(rObjHDP, objMessage)

      Return objMessage
    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

#End Region

End Class
