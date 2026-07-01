Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Data.SqlClient.SqlTransaction
Imports System.IO
Imports System.Text

Public Class FPSManager

#Region "Constructors"

  Private Sub New()
  End Sub

#End Region

#Region "Public Methods"

  Public Shared Function GetUsers(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByVal rStrUserName As String, ByVal rStrEmail As String, ByVal rStrDepartment As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of FPS)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Server browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim lstFPS As List(Of FPS) = New List(Of FPS)

    Try

      rObjMessage = New MessageObject()
      lstFPS = FPSDB.GetUsers(rStrSystemCode, rStrSourceTableType, rStrUserID, rStrUserName, rStrEmail, rStrDepartment, rStrStatus, rObjMessage, rStrSort)
      Return lstFPS

    Catch ex As Exception
      Return lstFPS
      Throw
    End Try

  End Function

  Public Shared Function GetUser(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject) As FPS

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a Server record.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objFPS As FPS = Nothing

    Try

      rObjMessage = New MessageObject()
      objFPS = FPSDB.GetUser(rStrSystemCode, rStrSourceTableType, rStrUserID, rObjMessage)
      Return objFPS

    Catch ex As Exception
      Return objFPS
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


  Public Shared Function InsertUpdateUser(ByVal rObjFPS As FPS) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Server insertion/updating.                             ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing
    Dim objApproval As Approval = Nothing
    Dim objFPSLive As FPS = Nothing
    Dim objFPSTemp As FPS = Nothing

    Dim objUser As User = Nothing
    Dim strApprovalRequest As String = ""
    Dim blnReactivateUser As Boolean = False
    Dim strEmailFrom As String = ""
    Dim strEmailRecepient As String = ""
    Dim strEmailSubject As String = ""
    Dim strEmailMessage As String = ""
    Try

      objMessage = New MessageObject()
      rObjFPS.Created_By = GeneralManager.GetCurrentUserID
      rObjFPS.LastModified_By = GeneralManager.GetCurrentUserID
      objUser = UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupLimitedAdmin, objMessage)
      If objUser IsNot Nothing Then
        If objUser.Group_Code <> "" Then
          rObjFPS.User_Account = 3
        End If
      End If
      If rObjFPS.Action = "INSERT" Then
        '--- create new password
        rObjFPS.Password = GetNewPassword()
      ElseIf rObjFPS.Action = GeneralManager.GetRequestReactivate Then
        blnReactivateUser = True
        rObjFPS.Action = "UPDATE"
      End If
      Dim objSystemAccess As SystemAccess
      objSystemAccess = SystemAccessManager.GetServer(rObjFPS.System_Code, objMessage)

     'Insert/Update to Temp Table
      If rObjFPS.Action = "INSERT" Then
        'INSERT 
        strApprovalRequest = GeneralManager.GetRequestNew
        rObjFPS.Source_Table_Type = GeneralManager.GetTemporaryTable
        objFPSTemp = GetUser(rObjFPS.System_Code, GeneralManager.GetTemporaryTable, rObjFPS.User_ID, objMessage)
        objFPSLive = GetUser(rObjFPS.System_Code, "", rObjFPS.User_ID, objMessage)
        If objFPSLive IsNot Nothing Then
          If objFPSLive.User_ID <> "" Then
            objMessage.MsgCode = "DuplicationRecordUser"
            objMessage.MsgType = "W"
            Return objMessage
          End If
        End If
        If objFPSTemp IsNot Nothing Then
          If objFPSTemp.User_ID <> "" Then
            objMessage.MsgCode = "DuplicationRecordUser"
            objMessage.MsgType = "W"
            Return objMessage
          End If
        End If
      Else
        strApprovalRequest = GeneralManager.GetRequestModify
        'UPDATE 
        If rObjFPS.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          'UPDATE, from TEMP screen
          rObjFPS.Action = "UPDATE"
          rObjFPS.Source_Table_Type = GeneralManager.GetTemporaryTable
        Else
          'UPDATE, from Actual screen
          objFPSTemp = GetUser(rObjFPS.System_Code, GeneralManager.GetTemporaryTable, rObjFPS.User_ID, objMessage)
          If objFPSTemp.User_ID <> "" Then
            'User is already on TEMP TABLE
            rObjFPS.Action = "UPDATE"
            rObjFPS.Source_Table_Type = GeneralManager.GetTemporaryTable
          Else
            rObjFPS.Action = "INSERT"
            objFPSLive = GetUser(rObjFPS.System_Code, "", rObjFPS.User_ID, objMessage)
            If objFPSLive IsNot Nothing Then
              rObjFPS.Password = objFPSLive.Password
              rObjFPS.Created_By = objFPSLive.Created_By
              rObjFPS.Creation_Date = objFPSLive.Creation_Date
            End If
            rObjFPS.Source_Table_Type = GeneralManager.GetTemporaryTable
          End If
        End If
      End If

      If rObjFPS.Department.ToLower.Contains("ladmin") = True Then
        rObjFPS.Vessel = 3
        rObjFPS.Shipment_Supplier = 3
        rObjFPS.Shipment_Import_Export = 3
        rObjFPS.Provisional_Invoice = 3
        rObjFPS.Final_Invoice = 3
        rObjFPS.TR_Details = 3
        rObjFPS.TR_Redemption = 3
        rObjFPS.Export_Settlement = 3
        rObjFPS.Broker_Settlement = 3
        rObjFPS.Reverse_TR = 3
        rObjFPS.Bank_Master = 3
        rObjFPS.Shipment_Schedule = 3
        rObjFPS.Shipment_Schedule_3_Columns = 3
        rObjFPS.Outstanding_Receivable_Report = 3
        rObjFPS.Outstanding_Payable_Report = 3
        rObjFPS.ICOF_Position_Report = 3
        rObjFPS.Loan_Position_Report = 3
        rObjFPS.Monthly_Shipment_PL = 3
        rObjFPS.Daily_Transaction_Report = 3
        rObjFPS.Purchases_Report = 3
        rObjFPS.Monthly_Export_Report = 3
        rObjFPS.LC_Nego_Bank_Report = 3
        rObjFPS.Gold_Hill = 3
        rObjFPS.Claim_Bill_Edit = 3
        rObjFPS.Claim_Bill_Verify = 3
        rObjFPS.Budgeted_Freight_Report = 3
        rObjFPS.Insurance_Report = 3
        rObjFPS.Short_Weight_Claim_Report = 3
        rObjFPS.Import_Supplier = 3
        rObjFPS.User_Account = 1
        If objSystemAccess.System_Description.Contains("Other") = False Then
          rObjFPS.SIKOF_Receipt = 3
        End If
      ElseIf rObjFPS.Department.ToLower.Contains("ladmin") = False And rObjFPS.Department.ToLower.Contains("admin") = False Then
        rObjFPS.User_Account = 3
      End If
      Call FPSDB.InsertUpdateUser(rObjFPS, objMessage)
      If objMessage.MsgCode <> "" Then Return objMessage
      Dim strRequestID As String = ""
      If rObjFPS.Action = "INSERT" And rObjFPS.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        objSystemAccess.Employee_ID = rObjFPS.Employee_ID
        objSystemAccess.Request_Type = strApprovalRequest
        If blnReactivateUser = True Then
          objSystemAccess.Request_Type = GeneralManager.GetRequestReactivate
        End If
        objSystemAccess.Requested_Effective_Date = IIf(rObjFPS.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjFPS.Effective_Date & " " & rObjFPS.Effective_Time)
        objSystemAccess.Request_Status = GeneralManager.GetStatusActive
        objSystemAccess.Request_Remarks = rObjFPS.Request_Remarks
        objMessage = SystemAccessManager.InsertRequest(objSystemAccess)
        strRequestID = objMessage.ReturnKey
      ElseIf rObjFPS.Action = "UPDATE" And rObjFPS.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        If rObjFPS.Request_ID = "" Then
          Dim objLastRequest As SystemAccess = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, rObjFPS.Employee_ID, objSystemAccess.Request_Type, objMessage)
          If objLastRequest IsNot Nothing Then rObjFPS.Request_ID = objLastRequest.Request_ID
        End If
        objSystemAccess.Request_ID = rObjFPS.Request_ID
        objSystemAccess.Requested_Effective_Date = rObjFPS.Effective_Date & " " & rObjFPS.Effective_Time
        objSystemAccess.Request_Remarks = rObjFPS.Request_Remarks
        SystemAccessManager.UpdateRequestEffectiveDate(objSystemAccess)
      End If

      If objMessage.MsgCode <> "" Then Return objMessage
      If objSystemAccess.ApprovalCondition_Code <> GeneralManager.GetConditionNoApproval Then
        'Approval Table
        objApproval = ApprovalManager.GetApprovalStatus(rObjFPS.System_Code, rObjFPS.User_ID, objMessage)
        If objApproval.User_ID = "" Or objApproval.Status = GeneralManager.GetApprovalStatusApprovedWithEffectiveDate Then
          objApproval = New Approval
          objApproval.Company_Code = objSystemAccess.Company_Code
          objApproval.User_ID = rObjFPS.User_ID
          objApproval.User_Name = rObjFPS.User_Name
          objApproval.System_Code = objSystemAccess.System_Code
          objApproval.Request_Type = strApprovalRequest
          objApproval.Status = GeneralManager.GetApprovalStatusInactive
          If blnReactivateUser = True Then
            objApproval.Request_Type = GeneralManager.GetRequestReactivate
          End If
          objMessage = ApprovalManager.InsertApproval(objApproval)
        ElseIf objApproval.Status = GeneralManager.GetApprovalStatusRejected Then
          objMessage = ApprovalManager.InsertHistoryApproval(objApproval.Unikey, rObjFPS.Effective_Date, rObjFPS.Effective_Time, rObjFPS.Request_ID)
          'objMessage = DeleteUser(rObjExternal, False)
          objApproval.Unikey = 0
          objApproval.Status = GeneralManager.GetApprovalStatusInactive
          objMessage = ApprovalManager.InsertApproval(objApproval)
        End If
      ElseIf objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval And rObjFPS.Action = "INSERT" Then
        Dim objHistory As SystemAccess = New SystemAccess
        objHistory.Company_Code = rObjFPS.Company_Code
        objHistory.System_Code = rObjFPS.System_Code
        objHistory.User_ID_Value = rObjFPS.User_ID
        If strApprovalRequest = GeneralManager.GetRequestNew Then
          objHistory.Request_Type = GeneralManager.GetRequestNew
        ElseIf blnReactivateUser = True Then
          objHistory.Request_Type = GeneralManager.GetRequestReactivate
        Else
          objHistory.Request_Type = GeneralManager.GetRequestModify
        End If
        objHistory.Request_ID = strRequestID
        objHistory.Status_Value = rObjFPS.Status_User

        objMessage = SystemAccessManager.InsertHistory(objHistory, rObjFPS.Effective_Date, rObjFPS.Effective_Time)
      End If

      '--- release lock
      If (rObjFPS.Action = "UPDATE") Then
        objLocking = New Locking()
        objLocking.Company_Code = GeneralManager.GetCurrentCompanyCode
        objLocking.Section_ID = rObjFPS.Section_ID
        objLocking.Record_ID = rObjFPS.User_ID
        Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      End If

      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function SubmitUser(ByVal rObjFPS As FPS) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Server insertion/updating.                             ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing
    Dim objApproval As Approval = Nothing
    Dim objFPSTemp As FPS = Nothing
    Dim objFPSLive As FPS = Nothing
    Dim objUser As User = Nothing
    Dim strApprovalRequest As String = ""
    Dim strEmailFrom As String = ""
    Dim strEmailRecepient As String = ""
    Dim strEmailSubject As String = ""
    Dim strEmailMessage As String = ""
    Dim strEmailCC As String = ""

    Try

      objMessage = New MessageObject()
      rObjFPS.Created_By = GeneralManager.GetCurrentUserID
      rObjFPS.LastModified_By = GeneralManager.GetCurrentUserID
      objUser = UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupLimitedAdmin, objMessage)
      If objUser IsNot Nothing Then
        If objUser.Group_Code <> "" Then
          rObjFPS.User_Account = 3
        End If
      End If
      Dim objSystemAccess As SystemAccess
      objSystemAccess = SystemAccessManager.GetServer(rObjFPS.System_Code, objMessage)

      If rObjFPS.Action = "UPDATE" Then
        strApprovalRequest = GeneralManager.GetRequestModify
      Else
        strApprovalRequest = GeneralManager.GetRequestNew
      End If
      'UPDATE 
      If rObjFPS.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        'UPDATE, from TEMP screen
        rObjFPS.Action = "UPDATE"
        rObjFPS.Source_Table_Type = GeneralManager.GetTemporaryTable
      Else
        'UPDATE, from Actual screen
        objFPSTemp = GetUser(rObjFPS.System_Code, GeneralManager.GetTemporaryTable, rObjFPS.User_ID, objMessage)
        If objFPSTemp.User_ID <> "" Then
          'User is already on TEMP TABLE
          rObjFPS.Action = "UPDATE"
          rObjFPS.Source_Table_Type = GeneralManager.GetTemporaryTable
        Else
          rObjFPS.Action = "INSERT"
          objFPSLive = GetUser(rObjFPS.System_Code, "", rObjFPS.User_ID, objMessage)
          If objFPSLive IsNot Nothing Then
            rObjFPS.Password = objFPSLive.Password
            rObjFPS.Created_By = objFPSLive.Created_By
            rObjFPS.Creation_Date = objFPSLive.Creation_Date
          End If
          rObjFPS.Source_Table_Type = GeneralManager.GetTemporaryTable
        End If
      End If
      If rObjFPS.Department.ToLower.Contains("ladmin") = True Then
        rObjFPS.Vessel = 3
        rObjFPS.Shipment_Supplier = 3
        rObjFPS.Shipment_Import_Export = 3
        rObjFPS.Provisional_Invoice = 3
        rObjFPS.Final_Invoice = 3
        rObjFPS.TR_Details = 3
        rObjFPS.TR_Redemption = 3
        rObjFPS.Export_Settlement = 3
        rObjFPS.Broker_Settlement = 3
        rObjFPS.Reverse_TR = 3
        rObjFPS.Bank_Master = 3
        rObjFPS.Shipment_Schedule = 3
        rObjFPS.Shipment_Schedule_3_Columns = 3
        rObjFPS.Outstanding_Receivable_Report = 3
        rObjFPS.Outstanding_Payable_Report = 3
        rObjFPS.ICOF_Position_Report = 3
        rObjFPS.Loan_Position_Report = 3
        rObjFPS.Monthly_Shipment_PL = 3
        rObjFPS.Daily_Transaction_Report = 3
        rObjFPS.Purchases_Report = 3
        rObjFPS.Monthly_Export_Report = 3
        rObjFPS.LC_Nego_Bank_Report = 3
        rObjFPS.Gold_Hill = 3
        rObjFPS.Claim_Bill_Edit = 3
        rObjFPS.Claim_Bill_Verify = 3
        rObjFPS.Budgeted_Freight_Report = 3
        rObjFPS.Insurance_Report = 3
        rObjFPS.Short_Weight_Claim_Report = 3
        rObjFPS.Import_Supplier = 3
        rObjFPS.User_Account = 1
        If objSystemAccess.System_Description.Contains("Other") = False Then
          rObjFPS.SIKOF_Receipt = 3
        End If
      End If
      rObjFPS.Bank_Master = 3
      Call FPSDB.InsertUpdateUser(rObjFPS, objMessage)


      'Approval Table
      objApproval = ApprovalManager.GetApprovalStatus(rObjFPS.System_Code, rObjFPS.User_ID, objMessage)
      If objApproval.User_ID = "" Then
        objApproval = New Approval
        objApproval.Company_Code = objSystemAccess.Company_Code
        objApproval.User_ID = rObjFPS.User_ID
        objApproval.User_Name = rObjFPS.User_Name
        objApproval.System_Code = objSystemAccess.System_Code
        objApproval.Request_Type = strApprovalRequest
        objApproval.Status = GeneralManager.GetApprovalStatusPending

        objMessage = ApprovalManager.InsertApproval(objApproval)
      Else
        If objApproval.Status = GeneralManager.GetApprovalStatusRejected Then
          objMessage = ApprovalManager.InsertHistoryApproval(objApproval.Unikey, rObjFPS.Effective_Date, rObjFPS.Effective_Time, rObjFPS.Request_ID)
          'objMessage = DeleteUser(rObjExternal, False)
          objApproval.Unikey = 0
          objApproval.Status = GeneralManager.GetApprovalStatusPending
          objMessage = ApprovalManager.InsertApproval(objApproval)
        Else
          objMessage = ApprovalManager.UpdateApproval(objApproval.Unikey, "", GeneralManager.GetApprovalStatusPending)
        End If
      End If

      If objMessage.MsgCode = "" Then
        If rObjFPS.Action = "INSERT" And rObjFPS.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          objSystemAccess.Employee_ID = rObjFPS.Employee_ID
          objSystemAccess.Request_Type = strApprovalRequest
          objSystemAccess.Requested_Effective_Date = IIf(rObjFPS.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjFPS.Effective_Date & " " & rObjFPS.Effective_Time)
          objSystemAccess.Request_Status = GeneralManager.GetStatusActive
          objSystemAccess.Request_Remarks = rObjFPS.Request_Remarks
          SystemAccessManager.InsertRequest(objSystemAccess)
        ElseIf rObjFPS.Action = "UPDATE" And rObjFPS.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          If rObjFPS.Request_ID = "" Then
            Dim objLastRequest As SystemAccess = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, rObjFPS.Employee_ID, objSystemAccess.Request_Type, objMessage)
            If objLastRequest IsNot Nothing Then rObjFPS.Request_ID = objLastRequest.Request_ID
          End If
          objSystemAccess.Request_ID = rObjFPS.Request_ID
          objSystemAccess.Requested_Effective_Date = rObjFPS.Effective_Date & " " & rObjFPS.Effective_Time
          objSystemAccess.Request_Remarks = rObjFPS.Request_Remarks
          SystemAccessManager.UpdateRequestEffectiveDate(objSystemAccess)
        End If
      End If

      '--- release lock
      'If (rObjFPS.Action = "UPDATE") Then
      objLocking = New Locking()
      objLocking.Company_Code = GeneralManager.GetCurrentCompanyCode
      objLocking.Section_ID = rObjFPS.Section_ID
      objLocking.Record_ID = rObjFPS.User_ID
      Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      'End If

      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function AcknowledgeUser(ByVal rObjFPS As FPS) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Server insertion/updating.                             ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing
    Dim objApproval As Approval = Nothing
    Dim objFPS As FPS = Nothing
    Dim objFPSTemp As FPS = Nothing

    Dim objUser As User = Nothing
    Dim strApprovalRequest As String = ""
    Dim strEmailFrom As String = ""
    Dim strEmailRecepient As String = ""
    Dim strEmailSubject As String = ""
    Dim strEmailMessage As String = ""

    Dim blnCopyCompany As Boolean = False
    Try

      objMessage = New MessageObject()
      rObjFPS.Created_By = GeneralManager.GetCurrentUserID
      rObjFPS.LastModified_By = GeneralManager.GetCurrentUserID
      Dim objSystemAccess As SystemAccess
      objSystemAccess = SystemAccessManager.GetServer(rObjFPS.System_Code, objMessage)

      objApproval = ApprovalManager.GetApprovalStatus(rObjFPS.System_Code, rObjFPS.User_ID, objMessage)

      objMessage = ApprovalManager.InsertHistoryApproval(objApproval.Unikey, rObjFPS.Effective_Date, rObjFPS.Effective_Time, rObjFPS.Request_ID)
      'objMessage = DeleteUser(rObjFPS, False)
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
    Dim objFPS As FPS = Nothing

    Try

      rObjMessage = New MessageObject()
      objFPS = FPSDB.GetUser(rStrSystemCode, rStrSourceTableType, rStrUserID, rObjMessage)

      '--- create new password
      objFPS.Password = GetNewPassword()

      '--- Update User password
      objFPS.LastModified_By = GeneralManager.GetCurrentUserID

      Call FPSDB.UpdateUserPassword(objFPS, rObjMessage)
      If rBlnSendEmail = True Then
        Dim objHistory As SystemAccess = New SystemAccess
        objHistory.Company_Code = GeneralManager.GetCurrentCompanyCode
        objHistory.System_Code = objFPS.System_Code
        objHistory.User_ID_Value = objFPS.User_ID
        objHistory.Request_Type = GeneralManager.GetRequestResetPassword
        objHistory.Status_Value = objFPS.Status_User

        rObjMessage = SystemAccessManager.InsertHistory(objHistory, "", "")

        '--- Email password to user
        '--- Get the from
        strEmailFrom = GeneralManager.GetEmailAddress
        '--- Get the recepient
        strEmailRecepient = objFPS.Email
        '--- Get the subject
        strEmailSubject = My.Resources.Message_EmailResetPasswordSubjectApp
        '--- Get the content of the Email template.
        strEmailMessage = My.Resources.Message_EmailResetPasswordMessageApp


        'Replace the following with actual values
        strEmailSubject = strEmailSubject.Replace("<App>", objFPS.System_Description)
        strEmailMessage = strEmailMessage.Replace("<UserID>", objFPS.User_ID)
        strEmailMessage = strEmailMessage.Replace("<UserName>", objFPS.User_Name)
        strEmailMessage = strEmailMessage.Replace("<Password>", objFPS.Password)


        GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", "", strEmailSubject, strEmailMessage)
        '--- end of Email password to user
      End If
      Return objFPS.Password

    Catch ex As Exception
      Return objFPS.Password
      Throw
    End Try

  End Function

  Public Shared Function DeleteUser(ByVal rObjFPS As FPS, ByVal rMassDisabled As Boolean) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs user deletion.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing
    Dim objFPSTemp As FPS = Nothing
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

      objFPSTemp = GetUser(rObjFPS.System_Code, "", rObjFPS.User_ID, objMessage)
      objSystemAccess = SystemAccessManager.GetServer(rObjFPS.System_Code, objMessage)
      rObjFPS.Created_By = GeneralManager.GetCurrentUserID
      rObjFPS.LastModified_By = GeneralManager.GetCurrentUserID
      If objFPSTemp IsNot Nothing Then
        rObjFPS.Password = objFPSTemp.Password
        rObjFPS.Created_By = objFPSTemp.Created_By
        rObjFPS.Creation_Date = objFPSTemp.Creation_Date
      End If

      rObjFPS.Status_User = GeneralManager.GetStatusInactive
      Call FPSDB.DeleteUser(rObjFPS, rMassDisabled, objMessage)
      If rObjFPS.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        ApprovalManager.DeleteApproval(rObjFPS.System_Code, rObjFPS.User_ID)

        Dim objLastRequest As SystemAccess = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, rObjFPS.Employee_ID, "", objMessage)
        objLastRequest.Request_Status = GeneralManager.GetStatusInactive
        SystemAccessManager.UpdateRequestStatus(objLastRequest)
      Else
        If objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval And rMassDisabled = False Then

          Dim objHistory As SystemAccess = New SystemAccess
          objHistory.Company_Code = rObjFPS.Company_Code
          objHistory.System_Code = rObjFPS.System_Code
          objHistory.User_ID_Value = rObjFPS.User_ID
          objHistory.Request_Type = GeneralManager.GetRequestDelete
          objHistory.Status_Value = rObjFPS.Status_User

          objMessage = SystemAccessManager.InsertHistory(objHistory, rObjFPS.Effective_Date, rObjFPS.Effective_Time)
        End If
        objSystemAccess.Employee_ID = rObjFPS.Employee_ID
        If rMassDisabled = True Then
          objSystemAccess.Request_Type = GeneralManager.GetRequestDisable
        Else
          objSystemAccess.Request_Type = GeneralManager.GetRequestDelete
        End If
        objSystemAccess.Requested_Effective_Date = IIf(rObjFPS.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjFPS.Effective_Date & " " & rObjFPS.Effective_Time)
        objSystemAccess.Request_Status = GeneralManager.GetStatusActive
        objSystemAccess.Request_Remarks = rObjFPS.Request_Remarks
        SystemAccessManager.InsertRequest(objSystemAccess)
      End If

      '--- release lock
      'If (rObjFPS.Action = "UPDATE") Then
      objLocking = New Locking()
      objLocking.Company_Code = GeneralManager.GetCurrentCompanyCode
      objLocking.Section_ID = rObjFPS.Section_ID
      objLocking.Record_ID = rObjFPS.User_ID
      Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      'End If
      Return objMessage
    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function ReactivateUser(ByVal rObjFPS As FPS) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs user deletion.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      rObjFPS.Company_Code = GeneralManager.GetCurrentCompanyCode
      rObjFPS.Status_User = GeneralManager.GetStatusActive
      'rObjFPS.Action = "UPDATE"
      rObjFPS.Action = GeneralManager.GetRequestReactivate
      'Call FPSDB.UpdateUserStatus(rObjFPS, objMessage)
      objMessage = FPSManager.InsertUpdateUser(rObjFPS)

      'Dim objHistory As SystemAccess = New SystemAccess
      'objHistory.Company_Code = rObjFPS.Company_Code
      'objHistory.System_Code = rObjFPS.System_Code
      'objHistory.User_ID_Value = rObjFPS.User_ID
      'objHistory.Request_Type = GeneralManager.GetRequestModify
      'objHistory.Status_Value = rObjFPS.Status_User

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

    dtsThis = FPSDB.GetUserListByReportingTo(rStrSystemCode, rStrRequesterID, objMessage)

    Return dtsThis

  End Function


  Public Shared Function TransferUser(ByVal rObjFPS As FPS) As MessageObject
    Dim objMessage As MessageObject = Nothing
    Dim objUser As FPS
    Try
      'Transfer FPS User
      rObjFPS.Action = "UPDATE"
      objUser = FPSManager.GetUser(rObjFPS.System_Code, "", rObjFPS.User_ID, objMessage)
      If objUser Is Nothing Then
        rObjFPS.Action = "INSERT"
      Else
        If objUser.User_ID = "" Then
          rObjFPS.Action = "INSERT"
        End If
      End If
      rObjFPS.Source_Table_Type = ""
      FPSDB.InsertUpdateUser(rObjFPS, objMessage)
      rObjFPS.Source_Table_Type = GeneralManager.GetTemporaryTable
      FPSDB.DeleteUser(rObjFPS, False, objMessage)
      objMessage = ApprovalManager.DeleteApproval(rObjFPS.System_Code, rObjFPS.User_ID)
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
      dtsThis = FPSDB.GetAccessType(rStrSystemCode, objMessage)
      HttpContext.Current.Cache.Insert(strCacheList, dtsThis, Nothing, DateTime.Now.AddMinutes(GeneralManager.GetDropDownTimeSpanMinuteConfig), TimeSpan.Zero)
      Return dtsThis
    End If

  End Function
#End Region
End Class

