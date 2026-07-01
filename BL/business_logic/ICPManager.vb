Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Data.SqlClient.SqlTransaction
Imports System.IO
Imports System.Text
Imports System.Security.Cryptography

Public Class ICPManager
  Inherits BaseUserManager

#Region "Constructors"

  Public Sub New()
  End Sub

#End Region

#Region "Public Methods"

  Public Shared Function GetUsers(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByVal rStrUserName As String, ByVal rStrEmail As String, ByVal rStrInactive As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of ICP)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Server browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim lstICP As List(Of ICP) = New List(Of ICP)

    Try

      rObjMessage = New MessageObject()
      lstICP = ICPDB.GetUsers(rStrSystemCode, rStrSourceTableType, rStrUserID, rStrUserName, rStrEmail, rStrInactive, rObjMessage, rStrSort)
      Return lstICP

    Catch ex As Exception
      Return lstICP
      Throw
    End Try

  End Function

  Public Shared Function GetUserList(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String) As DataSet

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master list.                                               ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------

    Dim objMessage As MessageObject = Nothing
    Dim dtsThis As DataSet = Nothing

    objMessage = New MessageObject()

    dtsThis = ICPDB.GetUserList(rStrSystemCode, rStrSourceTableType, objMessage)

    Return dtsThis

  End Function

  Public Shared Function GetUser(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject) As ICP

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a Server record.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objICP As ICP = Nothing

    Try

      rObjMessage = New MessageObject()
      objICP = ICPDB.GetUser(rStrSystemCode, rStrSourceTableType, rStrUserID, rObjMessage)
      Return objICP

    Catch ex As Exception
      Return objICP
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
      ICPDB.UpdateEffectiveDate(rObjUser, rStrConnString, objMessage)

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

    strValidatePass = EncryptString128Bit(Trim(intNumber.ToString), 128)
    Return strValidatePass
  End Function

  Public Shared Function InsertUpdateUser(ByVal rObjICP As ICP) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Server insertion/updating.                             ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing
    Dim objApproval As Approval = Nothing
    Dim objICPLive As ICP = Nothing
    Dim objICPTemp As ICP = Nothing

    Dim objUser As User = Nothing
    Dim strApprovalRequest As String = ""
    Dim blnReactivateUser As Boolean = False
    Dim strEmailFrom As String = ""
    Dim strEmailRecepient As String = ""
    Dim strEmailSubject As String = ""
    Dim strEmailMessage As String = ""
    Dim rdmClass As New Random()
    Dim intNumber As Integer
    Try

      objMessage = New MessageObject()
      rObjICP.Created_By = GeneralManager.GetCurrentUserID
      rObjICP.LastUpdated_By = GeneralManager.GetCurrentUserID
      Dim objSystemAccess As SystemAccess
      objSystemAccess = SystemAccessManager.GetServer(rObjICP.System_Code, objMessage)
      If rObjICP.Action = GeneralManager.GetRequestReactivate Then
        blnReactivateUser = True
        rObjICP.Action = "UPDATE"
      End If
      '--- create new password
      intNumber = rdmClass.Next(1000, 9999)
      rObjICP.Password = EncryptString128Bit(Trim(intNumber.ToString), 128)
      'Insert/Update to Temp Table
      If rObjICP.Action = "INSERT" Then
        'INSERT 
        strApprovalRequest = GeneralManager.GetRequestNew
        rObjICP.Source_Table_Type = GeneralManager.GetTemporaryTable
        objICPTemp = GetUser(rObjICP.System_Code, GeneralManager.GetTemporaryTable, rObjICP.User_ID, objMessage)
        objICPLive = GetUser(rObjICP.System_Code, "", rObjICP.User_ID, objMessage)
        If objICPLive IsNot Nothing Then
          If objICPLive.User_ID <> "" Then
            objMessage.MsgCode = "DuplicationRecordUser"
            objMessage.MsgType = "W"
            Return objMessage
          End If
        End If
        If objICPTemp IsNot Nothing Then
          If objICPTemp.User_ID <> "" Then
            objMessage.MsgCode = "DuplicationRecordUser"
            objMessage.MsgType = "W"
            Return objMessage
          End If
        End If
      Else
        strApprovalRequest = GeneralManager.GetRequestModify
        'UPDATE 
        If rObjICP.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          'UPDATE, from TEMP screen
          rObjICP.Action = "UPDATE"
          rObjICP.Source_Table_Type = GeneralManager.GetTemporaryTable
        Else
          'UPDATE, from Actual screen
          objICPTemp = GetUser(rObjICP.System_Code, GeneralManager.GetTemporaryTable, rObjICP.User_ID, objMessage)
          If objICPTemp.User_ID <> "" Then
            'User is already on TEMP TABLE
            rObjICP.Action = "UPDATE"
            rObjICP.Source_Table_Type = GeneralManager.GetTemporaryTable
          Else
            rObjICP.Action = "INSERT"
            objICPLive = GetUser(rObjICP.System_Code, "", rObjICP.User_ID, objMessage)
            If objICPLive IsNot Nothing Then
              rObjICP.Password = objICPLive.Password
              rObjICP.Created_By = objICPLive.Created_By
              rObjICP.Creation_Date = objICPLive.Creation_Date
            End If
            rObjICP.Source_Table_Type = GeneralManager.GetTemporaryTable
          End If
        End If
      End If

      Call ICPDB.InsertUpdateUser(rObjICP, objMessage)
      If objMessage.MsgCode <> "" Then Return objMessage

      Dim strEmpID As String
      Dim strUserID As String
      Dim strApprovalForm As String

      Dim objSystemUserManager As BaseUserManager = BaseUserManager.GetInstance(objSystemAccess)
      Dim objSystemUser As BaseUser = objSystemUserManager.GetSystemUser(GeneralManager.GetTemporaryTable, rObjICP.User_ID, objMessage)

      strEmpID = objSystemUser.Employee_ID
      strUserID = objSystemUser.User_ID
      strApprovalForm = objSystemUser.Approval_Form

      Dim objRequest As SystemAccess = Nothing
      'save approval form
      If strApprovalForm <> "" And rObjICP.Action <> "INSERT" Then
        objRequest = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, strEmpID, "", "", objMessage)
        If objRequest IsNot Nothing Then ReportManager.SaveSystemApprovalForm(objSystemAccess, strApprovalForm, objRequest.Request_ID, strEmpID, strUserID)
      End If


      Dim strRequestID As String = ""
      objSystemAccess.User_ID = rObjICP.User_ID
      If rObjICP.Action = "INSERT" And rObjICP.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        objSystemAccess.Employee_ID = rObjICP.Employee_ID
        objSystemAccess.Request_Type = strApprovalRequest
        If blnReactivateUser = True Then
          objSystemAccess.Request_Type = GeneralManager.GetRequestReactivate
        End If
        objSystemAccess.Requested_Effective_Date = IIf(rObjICP.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjICP.Effective_Date & " " & rObjICP.Effective_Time)
        objSystemAccess.Status = GeneralManager.GetStatusActive
        objSystemAccess.Request_Status = GeneralManager.GetRequestStatusNew
        objSystemAccess.Request_Remarks = rObjICP.Request_Remarks

        objMessage = SystemAccessManager.InsertRequest(objSystemAccess)
        strRequestID = objMessage.ReturnKey
      ElseIf rObjICP.Action = "UPDATE" And rObjICP.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        If rObjICP.Request_ID = "" Then
          Dim objLastRequest As SystemAccess = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, rObjICP.Employee_ID, objSystemAccess.Request_Type, "", objMessage)
          If objLastRequest IsNot Nothing Then rObjICP.Request_ID = objLastRequest.Request_ID
        End If
        objSystemAccess.Request_ID = rObjICP.Request_ID
        objSystemAccess.Requested_Effective_Date = rObjICP.Effective_Date & " " & rObjICP.Effective_Time
        objSystemAccess.Request_Remarks = rObjICP.Request_Remarks
        SystemAccessManager.UpdateRequestEffectiveDate(objSystemAccess)
        objSystemAccess.Status = GeneralManager.GetStatusActive
        objSystemAccess.Request_Status = GeneralManager.GetRequestStatusNew
        SystemAccessManager.UpdateRequestStatus(objSystemAccess, "")
      End If

      If objMessage.MsgCode <> "" Then Return objMessage
     If objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval And rObjICP.Action = "INSERT" Then
        Dim objHistory As SystemAccess = New SystemAccess
        objHistory.Company_Code = rObjICP.Company_Code
        objHistory.System_Code = rObjICP.System_Code
        objHistory.User_ID_Value = rObjICP.User_ID
        If strApprovalRequest = GeneralManager.GetRequestNew Then
          objHistory.Request_Type = GeneralManager.GetRequestNew
        ElseIf blnReactivateUser = True Then
          objHistory.Request_Type = GeneralManager.GetRequestReactivate
        Else
          objHistory.Request_Type = GeneralManager.GetRequestModify
        End If
        objHistory.Request_ID = strRequestID
        objHistory.Status_Value = rObjICP.Inactive.ToString

        objMessage = SystemAccessManager.InsertHistory(objHistory, rObjICP.Effective_Date, rObjICP.Effective_Time)
      End If



      '--- release lock
      If (rObjICP.Action = "UPDATE") Then
        objLocking = New Locking()
        objLocking.Company_Code = GeneralManager.GetCurrentCompanyCode
        objLocking.Section_ID = rObjICP.Section_ID
        objLocking.Record_ID = rObjICP.User_ID
        Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      End If

      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    Catch exMsg As Exception
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function SubmitUser(ByVal rObjICP As ICP) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Server insertion/updating.                             ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing
    Dim objApproval As Approval = Nothing
    Dim objICPTemp As ICP = Nothing
    Dim objICPLive As ICP = Nothing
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
      rObjICP.Created_By = GeneralManager.GetCurrentUserID
      rObjICP.LastUpdated_By = GeneralManager.GetCurrentUserID
      Dim objSystemAccess As SystemAccess
      objSystemAccess = SystemAccessManager.GetServer(rObjICP.System_Code, objMessage)
      intNumber = rdmClass.Next(1000, 9999)
      rObjICP.Password = EncryptString128Bit(Trim(intNumber.ToString), 128)
      If rObjICP.Action = "UPDATE" Then
        strApprovalRequest = GeneralManager.GetRequestModify
      Else
        strApprovalRequest = GeneralManager.GetRequestNew
      End If
      'UPDATE 
      If rObjICP.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        'UPDATE, from TEMP screen
        rObjICP.Action = "UPDATE"
        rObjICP.Source_Table_Type = GeneralManager.GetTemporaryTable
      Else
        'UPDATE, from Actual screen
        objICPTemp = GetUser(rObjICP.System_Code, GeneralManager.GetTemporaryTable, rObjICP.User_ID, objMessage)
        If objICPTemp.User_ID <> "" Then
          'User is already on TEMP TABLE
          rObjICP.Action = "UPDATE"
          rObjICP.Source_Table_Type = GeneralManager.GetTemporaryTable
        Else
          rObjICP.Action = "INSERT"
          objICPLive = GetUser(rObjICP.System_Code, "", rObjICP.User_ID, objMessage)
          If objICPLive IsNot Nothing Then
            rObjICP.Password = objICPLive.Password
            rObjICP.Created_By = objICPLive.Created_By
            rObjICP.Creation_Date = objICPLive.Creation_Date
          End If
          rObjICP.Source_Table_Type = GeneralManager.GetTemporaryTable

        End If
      End If

      Call ICPDB.InsertUpdateUser(rObjICP, objMessage)
     
      Dim strEmpID As String
      Dim strUserID As String
      Dim strApprovalForm As String

      Dim objSystemUserManager As BaseUserManager = BaseUserManager.GetInstance(objSystemAccess)
      Dim objSystemUser As BaseUser = objSystemUserManager.GetSystemUser(GeneralManager.GetTemporaryTable, rObjICP.User_ID, objMessage)

      strEmpID = objSystemUser.Employee_ID
      strUserID = objSystemUser.User_ID
      strApprovalForm = objSystemUser.Approval_Form

      Dim objRequest As SystemAccess = Nothing
      'save approval form
      If strApprovalForm <> "" And rObjICP.Action <> "INSERT" Then
        objRequest = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, strEmpID, "", "", objMessage)
        If objRequest IsNot Nothing Then
          objSystemAccess.OnBehalf_By = objRequest.OnBehalf_By
          ReportManager.SaveSystemApprovalForm(objSystemAccess, strApprovalForm, objRequest.Request_ID, strEmpID, strUserID)
        End If
      End If


      Dim strRequestID As String = ""
      objSystemAccess.User_ID = rObjICP.User_ID
      objSystemAccess.Employee_ID = rObjICP.Employee_ID

      If objMessage.MsgCode = "" Then
        If objICPTemp IsNot Nothing Then
          objSystemAccess.Previous_Status = objICPTemp.Approval_Status
        End If
        If rObjICP.Action = "INSERT" And rObjICP.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          objSystemAccess.Employee_ID = rObjICP.Employee_ID
          objSystemAccess.Request_Type = strApprovalRequest
          objSystemAccess.Requested_Effective_Date = IIf(rObjICP.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjICP.Effective_Date & " " & rObjICP.Effective_Time)
          objSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval
          objSystemAccess.Request_Remarks = rObjICP.Request_Remarks
          SystemAccessManager.InsertRequest(objSystemAccess)
          rObjICP.Request_ID = objSystemAccess.Request_ID
        ElseIf rObjICP.Action = "UPDATE" And rObjICP.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          If rObjICP.Request_ID = "" Then
            Dim objLastRequest As SystemAccess = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, rObjICP.Employee_ID, objSystemAccess.Request_Type, "", objMessage)
            If objLastRequest IsNot Nothing Then
              objSystemAccess.OnBehalf_By = objLastRequest.OnBehalf_By
              rObjICP.Request_ID = objLastRequest.Request_ID
            End If
          End If
          objSystemAccess.Request_ID = rObjICP.Request_ID
          objSystemAccess.Request_By = objRequest.Request_By
          objSystemAccess.OnBehalf_By = objRequest.OnBehalf_By
          SystemAccessManager.VerifyUpdateRequester(objSystemAccess)

          objSystemAccess.Requested_Effective_Date = rObjICP.Effective_Date & " " & rObjICP.Effective_Time
          objSystemAccess.Request_Remarks = rObjICP.Request_Remarks
          SystemAccessManager.UpdateRequestEffectiveDate(objSystemAccess)

          objSystemAccess.Status = GeneralManager.GetStatusActive
          objSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval
          SystemAccessManager.UpdateRequestStatus(objSystemAccess, "")
        End If

        '--- Requester is both TopMgmt & AppOwner
        If objSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingEffectiveDate Then
          ApprovalManager.TransferICPUsers(objSystemAccess, "", objMessage)
        End If

        BaseUserManager.InsertUpdateRequestUser(rObjICP)
      End If

      '--- release lock
      'If (rObjICP.Action = "UPDATE") Then
      objLocking = New Locking()
      objLocking.Company_Code = GeneralManager.GetCurrentCompanyCode
      objLocking.Section_ID = rObjICP.Section_ID
      objLocking.Record_ID = rObjICP.User_ID
      Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      'End If

      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function


  Public Shared Function ResetUserPassword(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject, ByVal rBlnSendEmail As Boolean, ByVal rStrCreatedBy As String) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section reset password.                                                  ---
    '-----------------------------------------------------------------------------------------

    Dim strEmailFrom As String = ""
    Dim strEmailRecepient As String = ""
    Dim strEmailSubject As String = ""
    Dim strEmailMessage As String = ""
    Dim intPasswordLength As Integer = GeneralManager.GetPasswordLength
    Dim objICP As ICP = Nothing
    Dim rdmClass As New Random()
    Dim intNumber As Integer

    Try

      rObjMessage = New MessageObject()
      objICP = ICPDB.GetUser(rStrSystemCode, rStrSourceTableType, rStrUserID, rObjMessage)

      '--- create new password
      intNumber = rdmClass.Next(1000, 9999)
      objICP.Password = EncryptString128Bit(Trim(intNumber.ToString), 128)

      '--- Update User password
      If rStrCreatedBy <> "" Then
        objICP.LastUpdated_By = rStrCreatedBy
      Else
        objICP.LastUpdated_By = GeneralManager.GetCurrentUserID
      End If

      Call ICPDB.UpdateUserPassword(objICP, rObjMessage, rBlnSendEmail)
      If rBlnSendEmail = True Then

        Dim objHistory As SystemAccess = New SystemAccess
        objHistory.Company_Code = GeneralManager.GetCurrentCompanyCode
        objHistory.System_Code = objICP.System_Code
        objHistory.User_ID_Value = objICP.User_ID
        objHistory.Request_Type = GeneralManager.GetRequestResetPassword
        objHistory.Status_Value = objICP.Inactive
        If rStrCreatedBy <> "" Then
          objHistory.Created_By = rStrCreatedBy
        End If
        rObjMessage = SystemAccessManager.InsertHistory(objHistory, "", "")

        '--- Email password to user
        '--- Get the from
        strEmailFrom = GeneralManager.GetEmailAddress
        '--- Get the recepient
        strEmailRecepient = objICP.Email
        '--- Get the subject
        strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailResetPasswordSubjectApp")
        '--- Get the content of the Email template.
        strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailResetPasswordMessageApp")


        'Replace the following with actual values
        strEmailSubject = strEmailSubject.Replace("<App>", "Insurance Certification Printout (ICP) System")
        strEmailMessage = strEmailMessage.Replace("<UserID>", objICP.User_ID)
        strEmailMessage = strEmailMessage.Replace("<UserName>", objICP.User_Name)
        strEmailMessage = strEmailMessage.Replace("<Password>", intNumber.ToString)


        GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", "", strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeResetUserPassword, objICP.System_Description & "(" & objICP.User_ID & ")")
        '--- end of Email password to user
      End If
      Return intNumber.ToString

    Catch ex As Exception
      Return intNumber.ToString
      Throw
    End Try

  End Function

  Public Shared Function DeleteUser(ByVal rObjICP As ICP, ByVal rMassDisabled As Boolean) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs user deletion.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing
    Dim objICPTemp As ICP = Nothing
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

      objICPTemp = GetUser(rObjICP.System_Code, "", rObjICP.User_ID, objMessage)
      objSystemAccess = SystemAccessManager.GetServer(rObjICP.System_Code, objMessage)
      rObjICP.Created_By = GeneralManager.GetCurrentUserID
      rObjICP.LastUpdated_By = GeneralManager.GetCurrentUserID
      If objICPTemp IsNot Nothing Then
        rObjICP.Password = objICPTemp.Password
        rObjICP.Created_By = objICPTemp.Created_By
        rObjICP.Creation_Date = objICPTemp.Creation_Date
      End If

      Call ICPDB.DeleteUser(rObjICP, rMassDisabled, objMessage)
      If rObjICP.Source_Table_Type = GeneralManager.GetTemporaryTable Then

        'ApprovalManager.DeleteApproval(rObjICP.System_Code, rObjICP.User_ID)

        Dim objLastRequest As SystemAccess = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, rObjICP.Employee_ID, "", "", objMessage)
        objLastRequest.Previous_Status = objLastRequest.Request_Status
        objLastRequest.Request_Status = GeneralManager.GetRequestStatusCancelled
        SystemAccessManager.UpdateRequestStatus(objLastRequest, "", rMassDisabled)

      Else
        If objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval And rMassDisabled = False Then

          Dim objHistory As SystemAccess = New SystemAccess
          objHistory.Company_Code = rObjICP.Company_Code
          objHistory.System_Code = rObjICP.System_Code
          objHistory.User_ID_Value = rObjICP.User_ID
          objHistory.Request_Type = GeneralManager.GetRequestDelete
          objHistory.Status_Value = rObjICP.Inactive.ToString

          objMessage = SystemAccessManager.InsertHistory(objHistory, rObjICP.Effective_Date, rObjICP.Effective_Time)
        End If
        objSystemAccess.User_ID = rObjICP.User_ID
        objSystemAccess.Employee_ID = rObjICP.Employee_ID
        If rMassDisabled = True Then
          objSystemAccess.Request_Type = GeneralManager.GetRequestDisable
          objSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingEffectiveDate
        Else
          objSystemAccess.Request_Type = GeneralManager.GetRequestDelete
          objSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval
        End If
        objSystemAccess.Requested_Effective_Date = IIf(rObjICP.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjICP.Effective_Date & " " & rObjICP.Effective_Time)

        objSystemAccess.Request_Remarks = rObjICP.Request_Remarks
        SystemAccessManager.InsertRequest(objSystemAccess)

      End If

      '--- release lock
      'If (rObjICP.Action = "UPDATE") Then
      objLocking = New Locking()
      objLocking.Company_Code = GeneralManager.GetCurrentCompanyCode
      objLocking.Section_ID = rObjICP.Section_ID
      objLocking.Record_ID = rObjICP.User_ID
      Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      'End If
      Return objMessage
    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function ReactivateUser(ByVal rObjICP As ICP) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs user deletion.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      rObjICP.Company_Code = GeneralManager.GetCurrentCompanyCode
      rObjICP.LastUpdated_By = GeneralManager.GetCurrentUserID
      rObjICP.Inactive = False
      'rObjICP.Action = "UPDATE"
      rObjICP.Action = GeneralManager.GetRequestReactivate
      objMessage = ICPManager.InsertUpdateUser(rObjICP)
      'Call ICPDB.ReactivateUser(rObjICP, objMessage)
      'Dim objHistory As SystemAccess = New SystemAccess
      'objHistory.Company_Code = rObjICP.Company_Code
      'objHistory.System_Code = rObjICP.System_Code
      'objHistory.User_ID_Value = rObjICP.User_ID
      'objHistory.Request_Type = GeneralManager.GetRequestModify
      'objHistory.Status_Value = rObjICP.Inactive.ToString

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

    dtsThis = ICPDB.GetUserListByReportingTo(rStrSystemCode, rStrRequesterID, objMessage)

    Return dtsThis

  End Function


  Public Shared Function EncryptString128Bit(ByVal rStrTextToBeEncrypted As String, _
                                    ByVal rStrEncryptionKey As String) As String

    Dim bytValue() As Byte
    Dim bytKey() As Byte
    Dim bytEncoded() As Byte = Nothing
    Dim bytIV() As Byte = {121, 241, 10, 1, 132, 74, 11, 39, 255, 91, 45, 78, 14, 211, 22, 62}
    Dim intLength As Integer
    Dim intRemaining As Integer
    Dim objMemoryStream As New MemoryStream
    Dim objCryptoStream As CryptoStream
    Dim objRijndaelManaged As RijndaelManaged
    Dim n As Integer
    Dim strMyEncKey As String = ""


    '   **********************************************************************
    '   ******  Strip any null character from string to be encrypted    ******
    '   **********************************************************************

    rStrTextToBeEncrypted = StripNullCharacters(rStrTextToBeEncrypted)

    '   **********************************************************************
    '   ******  Value must be within ASCII range (i.e., no DBCS chars)  ******
    '   **********************************************************************

    bytValue = Encoding.ASCII.GetBytes(rStrTextToBeEncrypted.ToCharArray)

    intLength = Len(rStrEncryptionKey)

    '   ********************************************************************
    '   ******   Encryption Key must be 256 bits long (32 bytes)      ******
    '   ******   If it is longer than 32 bytes it will be truncated.  ******
    '   ******   If it is shorter than 32 bytes it will be padded     ******
    '   ******   with upper-case Xs.                                  ****** 
    '   ********************************************************************

    If intLength >= 32 Then
      rStrEncryptionKey = Strings.Left(rStrEncryptionKey, 32)
    Else
      intLength = Len(rStrEncryptionKey)
      intRemaining = 32 - intLength
      rStrEncryptionKey = rStrEncryptionKey & Strings.StrDup(intRemaining, "X")
    End If

    bytKey = Encoding.ASCII.GetBytes(rStrEncryptionKey.ToCharArray)

    objRijndaelManaged = New RijndaelManaged

    '   ***********************************************************************
    '   ******  Create the encryptor and write value to it after it is   ******
    '   ******  converted into a byte array                              ******
    '   ***********************************************************************

    Try

      objCryptoStream = New CryptoStream(objMemoryStream, _
        objRijndaelManaged.CreateEncryptor(bytKey, bytIV), _
        CryptoStreamMode.Write)
      objCryptoStream.Write(bytValue, 0, bytValue.Length)

      objCryptoStream.FlushFinalBlock()

      bytEncoded = objMemoryStream.ToArray
      objMemoryStream.Close()
      objCryptoStream.Close()
    Catch



    End Try

    '   ***********************************************************************
    '   ******   Return encryptes value (converted from  byte Array to   ******
    '   ******   a base64 string).  Base64 is MIME encoding)             ******
    '   ***********************************************************************
    'Return Convert.ToBase64String(bytEncoded)


    For n = 0 To UBound(bytEncoded)
      strMyEncKey = strMyEncKey & Right("00" & Hex(bytEncoded(n)), 2)
    Next n
    Return strMyEncKey
  End Function


  Public Shared Function DecryptString128Bit(ByVal rStrStringToBeDecrypted As String, _
                                      ByVal rStrDecryptionKey As String) As String

    Dim bytDataToBeDecrypted() As Byte
    Dim bytTemp() As Byte
    Dim bytIV() As Byte = {121, 241, 10, 1, 132, 74, 11, 39, 255, 91, 45, 78, 14, 211, 22, 62}
    Dim objRijndaelManaged As New RijndaelManaged
    Dim objMemoryStream As MemoryStream
    Dim objCryptoStream As CryptoStream
    Dim bytDecryptionKey() As Byte

    Dim intLength As Integer
    Dim intRemaining As Integer
    'Dim intCtr As Integer
    Dim strReturnString As String = String.Empty
    'Dim achrCharacterArray() As Char
    'Dim intIndex As Integer

    '   *****************************************************************
    '   ******   Convert base64 encrypted value to byte array      ******
    '   *****************************************************************

    'bytDataToBeDecrypted = Convert.FromBase64String(vstrStringToBeDecrypted)

    Dim n As Integer

    Dim total As Integer = Strings.Len(rStrStringToBeDecrypted) / 2
    ReDim bytDataToBeDecrypted(total - 1)
    For n = 0 To total - 1
      bytDataToBeDecrypted(n) = Val("&H" & Mid(rStrStringToBeDecrypted, (n * 2) + 1, 2))
    Next n

    '   ********************************************************************
    '   ******   Encryption Key must be 256 bits long (32 bytes)      ******
    '   ******   If it is longer than 32 bytes it will be truncated.  ******
    '   ******   If it is shorter than 32 bytes it will be padded     ******
    '   ******   with upper-case Xs.                                  ****** 
    '   ********************************************************************

    intLength = Len(rStrDecryptionKey)

    If intLength >= 32 Then
      rStrDecryptionKey = Strings.Left(rStrDecryptionKey, 32)
    Else
      intLength = Len(rStrDecryptionKey)
      intRemaining = 32 - intLength
      rStrDecryptionKey = rStrDecryptionKey & Strings.StrDup(intRemaining, "X")
    End If

    bytDecryptionKey = Encoding.ASCII.GetBytes(rStrDecryptionKey.ToCharArray)

    ReDim bytTemp(bytDataToBeDecrypted.Length)

    objMemoryStream = New MemoryStream(bytDataToBeDecrypted)

    '   ***********************************************************************
    '   ******  Create the decryptor and write value to it after it is   ******
    '   ******  converted into a byte array                              ******
    '   ***********************************************************************

    Try

      objCryptoStream = New CryptoStream(objMemoryStream, _
         objRijndaelManaged.CreateDecryptor(bytDecryptionKey, bytIV), _
         CryptoStreamMode.Read)

      objCryptoStream.Read(bytTemp, 0, bytTemp.Length)

      objCryptoStream.FlushFinalBlock()
      objMemoryStream.Close()
      objCryptoStream.Close()

    Catch

    End Try
    '   *****************************************
    '   ******   Return decypted value     ******
    '   *****************************************
    Return StripNullCharacters(Encoding.ASCII.GetString(bytTemp))


  End Function

  Public Shared Function TransferUser(ByVal rObjICP As ICP) As MessageObject
    Dim objMessage As MessageObject = Nothing
    Dim objUser As ICP
    Try
      'Transfer ICP User
      rObjICP.Action = "UPDATE"
      objUser = ICPManager.GetUser(rObjICP.System_Code, "", rObjICP.User_ID, objMessage)
      If objUser Is Nothing Then
        rObjICP.Action = "INSERT"
      Else
        If objUser.User_ID = "" Then
          rObjICP.Action = "INSERT"
        End If
      End If
      rObjICP.Source_Table_Type = ""
      ICPDB.InsertUpdateUser(rObjICP, objMessage)
      rObjICP.Source_Table_Type = GeneralManager.GetTemporaryTable
      ICPDB.DeleteUser(rObjICP, False, objMessage)
      objMessage = ApprovalManager.DeleteApproval(rObjICP.System_Code, rObjICP.User_ID)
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

#End Region
End Class
