Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Data.SqlClient.SqlTransaction
Imports System.Security.Cryptography

Public Class CorpPassManager
  Inherits BaseUserManager

#Region "Constructors"

  Public Sub New()
  End Sub

#End Region

#Region "Private Methods"

#End Region

#Region "User Public Methods"

  Public Shared Function GetUsers(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByVal rStrUserName As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of CorpPass)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds user browse.                                               ---
    '-----------------------------------------------------------------------------------------

    Dim lstUser As List(Of CorpPass) = New List(Of CorpPass)

    Try

      rObjMessage = New MessageObject()
      lstUser = CorpPassDB.GetUsers(GeneralManager.GetCurrentCompanyCode, rStrSystemCode, rStrSourceTableType, rStrUserID, rStrUserName, rStrStatus, rObjMessage, rStrSort)
      Return lstUser

    Catch ex As Exception
      Return lstUser
    End Try

  End Function

  Public Shared Function GetUser(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject) As CorpPass

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a user record.                                             ---
    '-----------------------------------------------------------------------------------------

    Dim objUser As CorpPass = Nothing

    Try
      rObjMessage = New MessageObject()
      objUser = CorpPassDB.GetUser(GeneralManager.GetCurrentCompanyCode, rStrSystemCode, rStrSourceTableType, rStrUserID, rObjMessage)
      Return objUser

    Catch ex As Exception
      Return objUser
      Throw
    End Try

  End Function

  Public Shared Function GetHTMLCorpPassAccessRow(ByVal rObjDetail As CorpPass.UserDetail, ByVal rStrBackColor As String) As String
    'If blnShowPrev Then Return "<tr valign=top style ='background-color: " & rStrBackColor & ";'><td width=150>" & rStrLabel & "</td><td width=250>" & rStrOldValue & "</td><td width=250>" & rStrNewValue & "</td></tr>"
    Return "<tr valign=top style ='background-color: " & rStrBackColor & ";'><td width=150>" & rObjDetail.OrgStruct_Desc & "</td><td width=150>" & rObjDetail.Agency_Desc & "</td><td width=150>" & rObjDetail.App_Desc & "</td><td width=150>" & rObjDetail.Role_Desc & "</td></tr>"
  End Function

  Public Shared Function GetHTMLCorpPassAccessList(ByVal objUser As CorpPass) As String
    Dim strHtml As String = ""
    Dim strBackColor1 As String = "#fde783"
    Dim strBackColor2 As String = "white"
    Dim lstChanges As List(Of String) = Nothing

    If objUser Is Nothing Then Return strHtml.ToString()
    If objUser.UserDetailList.Count = 0 Then Return strHtml.ToString()

    strHtml = strHtml & "<br><br><b><u>Access List</u></b><br><br>"
    strHtml = strHtml & "<table border='1' bordercolor='BLACK' cellpadding='4' cellspacing='0'>"

    strHtml = strHtml & "<tr style ='background-color:#f4d028;' ><th width=150 > Company </th><th width=150 > Agency </th><th width=150 > Digital Service </th><th width=150 > Role </th></tr>"

    For Each objDetail As CorpPass.UserDetail In objUser.UserDetailList
      strHtml = strHtml & GetHTMLCorpPassAccessRow(objDetail, strBackColor2)

    Next

    strHtml = strHtml & "</table>"


    Return strHtml
  End Function


  Public Shared Function UpdateEffectiveDate(ByVal rObjUser As BaseUser, ByVal rStrConnString As String) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs user deletion.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      CorpPassDB.UpdateEffectiveDate(rObjUser, rStrConnString, objMessage)

      Return objMessage
    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function




  Public Shared Function InsertUpdateUser(ByVal rObjUser As CorpPass) As MessageObject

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
    Dim objUserLive As CorpPass = Nothing
    Dim objUserTemp As CorpPass = Nothing

    Dim objUser As User = Nothing
    Dim strApprovalRequest As String = ""
    Dim blnReactivateUser As Boolean = False
    Dim intPasswordLength As Integer = GeneralManager.GetPasswordLength
    Dim objMessage As MessageObject = Nothing
    Try

      objMessage = New MessageObject()
      Dim objSystemAccess As SystemAccess
      objSystemAccess = SystemAccessManager.GetServer(rObjUser.System_Code, objMessage)
      rObjUser.Company_Code = GeneralManager.GetCurrentCompanyCode
      rObjUser.Created_By = GeneralManager.GetCurrentUserID
      rObjUser.LastUpdated_By = GeneralManager.GetCurrentUserID
      If rObjUser.Action = "INSERT" Then
        '--- Hash generated random password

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
          Else
            rObjUser.Action = "INSERT"
            objUserLive = GetUser(rObjUser.System_Code, "", rObjUser.User_ID, objMessage)
            If objUserLive IsNot Nothing Then
              rObjUser.Password = objUserLive.Password
            End If

            rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable
          End If
        End If
      End If

      Call CorpPassDB.InsertUpdateUser(rObjUser, objMessage)
      If objMessage.MsgCode <> "" Then Return objMessage

      Dim strEmpID As String
      Dim strUserID As String
      Dim strApprovalForm As String

      Dim objSystemUserManager As BaseUserManager = BaseUserManager.GetInstance(objSystemAccess)
      Dim objSystemUser As BaseUser = objSystemUserManager.GetSystemUser(GeneralManager.GetTemporaryTable, rObjUser.User_ID, objMessage)

      strEmpID = objSystemUser.Employee_ID
      strUserID = objSystemUser.User_ID
      strApprovalForm = objSystemUser.Approval_Form

      Dim objRequest As SystemAccess = Nothing
      'save approval form
      If strApprovalForm <> "" And rObjUser.Action <> "INSERT" Then
        objRequest = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, strEmpID, "", "", objMessage)
        If objRequest IsNot Nothing Then ReportManager.SaveSystemApprovalForm(objSystemAccess, strApprovalForm, objRequest.Request_ID, strEmpID, strUserID)
      End If


      Dim strRequestID As String = ""
      objSystemAccess.User_ID = rObjUser.User_ID
      If rObjUser.Action = "INSERT" And rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        objSystemAccess.Employee_ID = rObjUser.Employee_ID
        objSystemAccess.Request_Type = strApprovalRequest
        If blnReactivateUser = True Then
          objSystemAccess.Request_Type = GeneralManager.GetRequestReactivate
        End If
        objSystemAccess.Requested_Effective_Date = IIf(rObjUser.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjUser.Effective_Date & " " & rObjUser.Effective_Time)
        objSystemAccess.Request_Status = GeneralManager.GetRequestStatusNew
        objSystemAccess.Request_Remarks = rObjUser.Request_Remarks
        objMessage = SystemAccessManager.InsertRequest(objSystemAccess)
        strRequestID = objMessage.ReturnKey
      ElseIf rObjUser.Action = "UPDATE" And rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        If rObjUser.Request_ID = "" Then
          Dim objLastRequest As SystemAccess = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, rObjUser.Employee_ID, objSystemAccess.Request_Type, "", objMessage)
          If objLastRequest IsNot Nothing Then rObjUser.Request_ID = objLastRequest.Request_ID
        End If
        objSystemAccess.Request_ID = rObjUser.Request_ID
        objSystemAccess.Requested_Effective_Date = rObjUser.Effective_Date & " " & rObjUser.Effective_Time
        objSystemAccess.Request_Remarks = rObjUser.Request_Remarks
        SystemAccessManager.UpdateRequestEffectiveDate(objSystemAccess)
        objSystemAccess.Status = GeneralManager.GetStatusActive
        objSystemAccess.Request_Status = GeneralManager.GetRequestStatusNew
        objSystemAccess.Employee_ID = rObjUser.Employee_ID
        SystemAccessManager.UpdateRequestStatus(objSystemAccess, "")
      End If

      If objMessage.MsgCode <> "" Then Return objMessage
      If objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval And rObjUser.Action = "INSERT" Then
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

      objMessage.ReturnKey = rObjUser.User_ID
      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Sub ValidateUserRole(ByRef rObjCorpPass As CorpPass, ByVal rObjMessage As MessageObject)

    Dim strAgencyCode As String = ""
    Dim strAppCode As String = ""
    Dim strRoleCode As String = ""

    Dim lstAgency As List(Of CorpPass) = CorpPassManager.GetMasterAgencys(rObjCorpPass.System_Code, "", GeneralManager.GetCorpPassApplication, "", rObjMessage, "")
    If lstAgency.Count = 0 Then Return
    strAgencyCode = lstAgency.Item(0).Agency_ID

    Dim lstApp As List(Of CorpPass) = CorpPassManager.GetMasterApplications(rObjCorpPass.System_Code, strAgencyCode, "", GeneralManager.GetCorpPassApplication, "", rObjMessage, "")
    If lstApp.Count = 0 Then Return
    strAppCode = lstApp.Item(0).App_ID

    Dim lstRole As List(Of CorpPass) = CorpPassManager.GetMasterRoles(rObjCorpPass.System_Code, strAgencyCode, strAppCode, "", "USER", "", rObjMessage, "")
    If lstRole.Count = 0 Then Return
    strRoleCode = lstRole.Item(0).Role_ID

    Dim lstCompany As ArrayList = New ArrayList

    For Each objCorpPassRole As CorpPass.UserDetail In rObjCorpPass.UserDetailList
      If lstCompany.Contains(objCorpPassRole.OrgStruct_ID) = False Then
        lstCompany.Add(objCorpPassRole.OrgStruct_ID)
      End If
    Next

    For Each objCorpPassRole As CorpPass.UserDetail In rObjCorpPass.UserDetailList
      If objCorpPassRole.App_ID = strAppCode Then
        lstCompany.Remove(objCorpPassRole.OrgStruct_ID)
      End If
    Next

    If lstCompany.Count > 0 Then
      For Each strCompanyCode In lstCompany
        Dim objUserDetail As CorpPass.UserDetail = New CorpPass.UserDetail
        objUserDetail.OrgStruct_ID = strCompanyCode
        objUserDetail.Agency_ID = strAgencyCode
        objUserDetail.App_ID = strAppCode
        objUserDetail.Role_ID = strRoleCode
        rObjCorpPass.UserDetailList.Add(objUserDetail)
      Next
    End If


  End Sub

  Public Shared Function SubmitUser(ByVal rObjUser As CorpPass) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Server insertion/updating.                             ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing
    Dim objApproval As Approval = Nothing
    Dim objUserTemp As CorpPass = Nothing
    Dim objUserLive As CorpPass = Nothing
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

      Dim objSystemAccess As SystemAccess
      objSystemAccess = SystemAccessManager.GetServer(rObjUser.System_Code, objMessage)
      If rObjUser.Action = "INSERT" Then
        '--- Hash generated random password
        'rObjUser.Password = Encrypt(rObjUser.Employee_ID)
      End If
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
          End If
          rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable
          blnCopyGroup = True
        End If
      End If

      ValidateUserRole(rObjUser, objMessage)

      Call CorpPassDB.InsertUpdateUser(rObjUser, objMessage)

      Dim strEmpID As String
      Dim strUserID As String
      Dim strApprovalForm As String

      Dim objSystemUserManager As BaseUserManager = BaseUserManager.GetInstance(objSystemAccess)
      Dim objSystemUser As BaseUser = objSystemUserManager.GetSystemUser(GeneralManager.GetTemporaryTable, rObjUser.User_ID, objMessage)

      strEmpID = objSystemUser.Employee_ID
      strUserID = objSystemUser.User_ID
      strApprovalForm = objSystemUser.Approval_Form

      Dim objRequest As SystemAccess = Nothing
      'save approval form
      If strApprovalForm <> "" And rObjUser.Action <> "INSERT" Then
        objRequest = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, strEmpID, "", "", objMessage)
        If objRequest IsNot Nothing Then
          objSystemAccess.OnBehalf_By = objRequest.OnBehalf_By
          ReportManager.SaveSystemApprovalForm(objSystemAccess, strApprovalForm, objRequest.Request_ID, strEmpID, strUserID)
        End If
      End If


      Dim strRequestID As String = ""
      objSystemAccess.User_ID = rObjUser.User_ID
      objSystemAccess.Employee_ID = rObjUser.Employee_ID

      If objMessage.MsgCode = "" Then
        If objUserTemp IsNot Nothing Then
          objSystemAccess.Previous_Status = objUserTemp.Approval_Status
        End If
        If rObjUser.Action = "INSERT" And rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          objSystemAccess.Employee_ID = rObjUser.Employee_ID
          objSystemAccess.Request_Type = strApprovalRequest
          objSystemAccess.Requested_Effective_Date = IIf(rObjUser.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjUser.Effective_Date & " " & rObjUser.Effective_Time)
          objSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval
          objSystemAccess.Request_Remarks = rObjUser.Request_Remarks
          SystemAccessManager.InsertRequest(objSystemAccess)
          rObjUser.Request_ID = objSystemAccess.Request_ID
        ElseIf rObjUser.Action = "UPDATE" And rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          If rObjUser.Request_ID = "" Then
            Dim objLastRequest As SystemAccess = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, rObjUser.Employee_ID, objSystemAccess.Request_Type, "", objMessage)
            If objLastRequest IsNot Nothing Then
              objSystemAccess.OnBehalf_By = objLastRequest.OnBehalf_By
              rObjUser.Request_ID = objLastRequest.Request_ID
            End If
          End If
          objSystemAccess.Request_ID = rObjUser.Request_ID
          objSystemAccess.Request_By = objRequest.Request_By
          objSystemAccess.OnBehalf_By = objRequest.OnBehalf_By
          SystemAccessManager.VerifyUpdateRequester(objSystemAccess)

          objSystemAccess.Requested_Effective_Date = rObjUser.Effective_Date & " " & rObjUser.Effective_Time
          objSystemAccess.Request_Remarks = rObjUser.Request_Remarks
          SystemAccessManager.UpdateRequestEffectiveDate(objSystemAccess)

          objSystemAccess.Status = GeneralManager.GetStatusActive
          objSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval
          SystemAccessManager.UpdateRequestStatus(objSystemAccess, "")

        End If

        '--- Requester is both TopMgmt & AppOwner
        If objSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingEffectiveDate Then
          ApprovalManager.TransferCorpPassUsers(objSystemAccess, "", objMessage)
        End If

        BaseUserManager.InsertUpdateRequestUser(rObjUser)
      End If

      Return objMessage

    Catch ex As SqlException
      'Return objMessage
      Throw
    Catch exMsg As Exception
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function DeleteUser(ByVal rObjUser As CorpPass, ByVal rMassDisabled As Boolean) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs user deletion.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing
    Dim objUserTemp As CorpPass = Nothing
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
      If objUserTemp IsNot Nothing Then
        rObjUser.Password = objUserTemp.Password
      End If

      Call CorpPassDB.DeleteUser(rObjUser, rMassDisabled, objMessage)

      If rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        'ApprovalManager.DeleteApproval(rObjUser.System_Code, rObjUser.User_ID)

        Dim objLastRequest As SystemAccess = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, rObjUser.Employee_ID, "", "", objMessage)
        objLastRequest.Previous_Status = objLastRequest.Request_Status
        objLastRequest.Request_Status = GeneralManager.GetRequestStatusCancelled
        SystemAccessManager.UpdateRequestStatus(objLastRequest, "", rMassDisabled)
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
        objSystemAccess.User_ID = rObjUser.User_ID
        objSystemAccess.Employee_ID = rObjUser.Employee_ID
        If rMassDisabled = True Then
          objSystemAccess.Request_Type = GeneralManager.GetRequestDisable
          objSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingEffectiveDate
        Else
          objSystemAccess.Request_Type = GeneralManager.GetRequestDelete
          objSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval
        End If
        objSystemAccess.Requested_Effective_Date = IIf(rObjUser.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjUser.Effective_Date & " " & rObjUser.Effective_Time)

        objSystemAccess.Request_Remarks = rObjUser.Request_Remarks
        SystemAccessManager.InsertRequest(objSystemAccess)
      End If

      Return objMessage

    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function UpdateUserStatus(ByVal rObjUser As CorpPass) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section update user status.                                                  ---
    '-----------------------------------------------------------------------------------------

    Dim objMessage As MessageObject

    objMessage = New MessageObject()
    Try
      rObjUser.Company_Code = GeneralManager.GetCurrentCompanyCode
      Call CorpPassDB.UpdateUserStatus(rObjUser, objMessage)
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

  Public Shared Function TransferUser(ByVal rObjUser As CorpPass) As MessageObject
    Dim objMessage As MessageObject = Nothing
    Dim objUser As CorpPass
    Try
      'Transfer UMUser User
      rObjUser.Action = "UPDATE"
      objUser = CorpPassManager.GetUser(rObjUser.System_Code, "", rObjUser.User_ID, objMessage)
      If objUser Is Nothing Then
        rObjUser.Action = "INSERT"
      Else
        If objUser.User_ID = "" Then
          rObjUser.Action = "INSERT"
        End If
      End If
      rObjUser.Source_Table_Type = ""
      CorpPassDB.InsertUpdateUser(rObjUser, objMessage)
      rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable
      CorpPassDB.DeleteUser(rObjUser, False, objMessage)
      objMessage = ApprovalManager.DeleteApproval(rObjUser.System_Code, rObjUser.Employee_ID)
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

        dtsThis = CorpPassDB.GetUserListByReportingTo(rStrSystemCode, rStrRequesterID, objMessage)

        Return dtsThis

    End Function

    Public Shared Function GetDSEmployeeList(ByVal rStrCode As String) As DataSet


        Dim objMessage As MessageObject = Nothing
        Dim dtsThis As DataSet = Nothing

        objMessage = New MessageObject()

        dtsThis = CorpPassDB.GetDSEmployeeList(rStrCode, objMessage)

        Return dtsThis

    End Function

    Public Shared Function GetUserObjectProperty() As User

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs configuration/setting of user property.                 ---
    '-----------------------------------------------------------------------------------------

    Dim objUser As User = Nothing

    objUser = New User
    objUser.Section_ID = "CORPPASSUSER"

    Return objUser

  End Function

#End Region

#Region "Public Method (Agency)"

  Public Shared Function GetMasterAgencys(ByVal rStrSystemCode As String, ByVal rStrCode As String, ByVal rStrDescription As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of CorpPass)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master user role browse.                                   ---
    '-----------------------------------------------------------------------------------------

    Dim lstMaster As List(Of CorpPass) = New List(Of CorpPass)

    Try

      rObjMessage = New MessageObject()
      lstMaster = CorpPassDB.GetMasterAgencys(GeneralManager.GetCurrentCompanyCode, rStrSystemCode, rStrCode, rStrDescription, rStrStatus, rObjMessage, rStrSort)
      Return lstMaster

    Catch ex As Exception
      Return lstMaster
      Throw
    End Try

  End Function

  Public Shared Function GetMasterAgency(ByVal rStrSystemCode As String, ByVal rStrCode As String, ByRef rObjMessage As MessageObject) As CorpPass

    Try
      rObjMessage = New MessageObject()
      Return CorpPassDB.GetMasterAgency(GeneralManager.GetCurrentCompanyCode, rStrSystemCode, rStrCode, rObjMessage)
    Catch ex As Exception
      Return New CorpPass
    End Try
  End Function

  Public Shared Function InsertUpdateMasterAgency(ByVal rObjMaster As CorpPass) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs master user role insertion/updating.                    ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      rObjMaster.Company_Code = GeneralManager.GetCurrentCompanyCode
      rObjMaster.Agency_ID = If(GeneralManager.GetIsUpperCaseCodeConfig, UCase(rObjMaster.Agency_ID), rObjMaster.Agency_ID)
      rObjMaster.Created_By = GeneralManager.GetCurrentUserID
      rObjMaster.LastUpdated_By = GeneralManager.GetCurrentUserID
      If rObjMaster.Action = "INSERT" Then rObjMaster.Agency_ID = CorpPassDB.GetMasterAgencyNewCode(rObjMaster.Company_Code, rObjMaster.System_Code, objMessage)

      Call CorpPassDB.InsertUpdateMasterAgency(rObjMaster, objMessage)

      '--- release lock
      If (rObjMaster.Action = "UPDATE") Then
        objLocking = New Locking()
        objLocking.Company_Code = rObjMaster.Company_Code
        objLocking.Section_ID = rObjMaster.Section_ID
        objLocking.Record_ID = rObjMaster.System_Code & "_" & rObjMaster.Agency_ID
        Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      End If
      '--- end of releasing lock

      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function DeleteMasterAgency(ByVal rObjMaster As CorpPass) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs user group deletion.                                    ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      rObjMaster.Company_Code = GeneralManager.GetCurrentCompanyCode
      Call CorpPassDB.DeleteMasterAgency(rObjMaster, objMessage)

      '--- release lock
      objLocking = New Locking()
      objLocking.Company_Code = rObjMaster.Company_Code
      objLocking.Section_ID = rObjMaster.Section_ID
      objLocking.Record_ID = rObjMaster.System_Code & "_" & rObjMaster.Agency_ID
      Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      '--- end of releasing lock

      Return objMessage

    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function GetMasterAgencyList(ByVal rStrSystemCode As String) As DataSet

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master list by parameter.                                  ---
    '-----------------------------------------------------------------------------------------

    Dim objMessage As MessageObject = New MessageObject()
    Try
      Return CorpPassDB.GetMasterAgencyList(rStrSystemCode, objMessage)
    Catch ex As Exception
      Return New DataSet()
    End Try

  End Function

#End Region

#Region "Public Method (Application)"

  Public Shared Function GetMasterApplications(ByVal rStrSystemCode As String, ByVal rStrAgencyCode As String, ByVal rStrCode As String, ByVal rStrDescription As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of CorpPass)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master user role browse.                                   ---
    '-----------------------------------------------------------------------------------------

    Dim lstMaster As List(Of CorpPass) = New List(Of CorpPass)

    Try

      rObjMessage = New MessageObject()
      lstMaster = CorpPassDB.GetMasterApplications(GeneralManager.GetCurrentCompanyCode, rStrSystemCode, rStrAgencyCode, rStrCode, rStrDescription, rStrStatus, rObjMessage, rStrSort)
      Return lstMaster

    Catch ex As Exception
      Return lstMaster
      Throw
    End Try

  End Function

  Public Shared Function GetMasterApplication(ByVal rStrSystemCode As String, ByVal rStrCode As String, ByRef rObjMessage As MessageObject) As CorpPass

    rObjMessage = New MessageObject()
    Try
      Return CorpPassDB.GetMasterApplication(GeneralManager.GetCurrentCompanyCode, rStrSystemCode, rStrCode, rObjMessage)
    Catch ex As Exception
      Return New CorpPass
    End Try
  End Function

  Public Shared Function InsertUpdateMasterApplication(ByVal rObjMaster As CorpPass) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs master user role insertion/updating.                    ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      rObjMaster.Company_Code = GeneralManager.GetCurrentCompanyCode
      rObjMaster.Agency_ID = If(GeneralManager.GetIsUpperCaseCodeConfig, UCase(rObjMaster.Agency_ID), rObjMaster.Agency_ID)
      rObjMaster.Created_By = GeneralManager.GetCurrentUserID
      rObjMaster.LastUpdated_By = GeneralManager.GetCurrentUserID
      If rObjMaster.Action = "INSERT" Then rObjMaster.App_ID = CorpPassDB.GetMasterApplicationNewCode(rObjMaster.Company_Code, rObjMaster.System_Code, objMessage)

      Call CorpPassDB.InsertUpdateMasterApplication(rObjMaster, objMessage)

      '--- release lock
      If (rObjMaster.Action = "UPDATE") Then
        objLocking = New Locking()
        objLocking.Company_Code = rObjMaster.Company_Code
        objLocking.Section_ID = rObjMaster.Section_ID
        objLocking.Record_ID = rObjMaster.System_Code & "_" & rObjMaster.App_ID
        Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      End If
      '--- end of releasing lock

      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function DeleteMasterApplication(ByVal rObjMaster As CorpPass) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs user group deletion.                                    ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      rObjMaster.Company_Code = GeneralManager.GetCurrentCompanyCode
      Call CorpPassDB.DeleteMasterApplication(rObjMaster, objMessage)

      '--- release lock
      objLocking = New Locking()
      objLocking.Company_Code = rObjMaster.Company_Code
      objLocking.Section_ID = rObjMaster.Section_ID
      objLocking.Record_ID = rObjMaster.System_Code & "_" & rObjMaster.App_ID
      Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      '--- end of releasing lock

      Return objMessage

    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function


  Public Shared Function GetMasterApplicationList(ByVal rStrSystemCode As String, ByVal rStrAgencyCode As String) As DataSet
    Dim objMessage As MessageObject = New MessageObject()
    Try
      Return CorpPassDB.GetMasterApplicationList(rStrSystemCode, rStrAgencyCode, objMessage)
    Catch ex As Exception
      Return New DataSet()
    End Try
  End Function


#End Region



#Region "Public Method (Role)"

  Public Shared Function GetMasterRoles(ByVal rStrSystemCode As String, ByVal rStrAgencyCode As String, ByVal rStrApplicationCode As String, ByVal rStrCode As String, ByVal rStrDescription As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of CorpPass)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master user role browse.                                   ---
    '-----------------------------------------------------------------------------------------

    Dim lstMaster As List(Of CorpPass) = New List(Of CorpPass)

    Try

      rObjMessage = New MessageObject()
      lstMaster = CorpPassDB.GetMasterRoles(GeneralManager.GetCurrentCompanyCode, rStrSystemCode, rStrAgencyCode, rStrApplicationCode, rStrCode, rStrDescription, rStrStatus, rObjMessage, rStrSort)
      Return lstMaster

    Catch ex As Exception
      Return lstMaster
      Throw
    End Try

  End Function

  Public Shared Function GetMasterRole(ByVal rStrSystemCode As String, ByVal rStrCode As String, ByRef rObjMessage As MessageObject) As CorpPass

    rObjMessage = New MessageObject()
    Try
      Return CorpPassDB.GetMasterRole(GeneralManager.GetCurrentCompanyCode, rStrSystemCode, rStrCode, rObjMessage)
    Catch ex As Exception
      Return New CorpPass
    End Try
  End Function

  Public Shared Function InsertUpdateMasterRole(ByVal rObjMaster As CorpPass) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs master user role insertion/updating.                    ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      rObjMaster.Company_Code = GeneralManager.GetCurrentCompanyCode
      rObjMaster.Agency_ID = If(GeneralManager.GetIsUpperCaseCodeConfig, UCase(rObjMaster.Agency_ID), rObjMaster.Agency_ID)
      rObjMaster.Created_By = GeneralManager.GetCurrentUserID
      rObjMaster.LastUpdated_By = GeneralManager.GetCurrentUserID
      If rObjMaster.Action = "INSERT" Then rObjMaster.Role_ID = CorpPassDB.GetMasterRoleNewCode(rObjMaster.Company_Code, rObjMaster.System_Code, objMessage)

      Call CorpPassDB.InsertUpdateMasterRole(rObjMaster, objMessage)

      '--- release lock
      If (rObjMaster.Action = "UPDATE") Then
        objLocking = New Locking()
        objLocking.Company_Code = rObjMaster.Company_Code
        objLocking.Section_ID = rObjMaster.Section_ID
        objLocking.Record_ID = rObjMaster.System_Code & "_" & rObjMaster.App_ID
        Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      End If
      '--- end of releasing lock

      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function DeleteMasterRole(ByVal rObjMaster As CorpPass) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs user group deletion.                                    ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      rObjMaster.Company_Code = GeneralManager.GetCurrentCompanyCode
      Call CorpPassDB.DeleteMasterRole(rObjMaster, objMessage)

      '--- release lock
      objLocking = New Locking()
      objLocking.Company_Code = rObjMaster.Company_Code
      objLocking.Section_ID = rObjMaster.Section_ID
      objLocking.Record_ID = rObjMaster.System_Code & "_" & rObjMaster.Role_ID
      Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      '--- end of releasing lock

      Return objMessage

    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function GetMasterRoleList(ByVal rStrSystemCode As String, ByVal rStrApplicationCode As String) As DataSet
    Dim objMessage As MessageObject = New MessageObject()
    Try
      Return CorpPassDB.GetMasterRoleList(rStrSystemCode, rStrApplicationCode, objMessage)
    Catch ex As Exception
      Return New DataSet()
    End Try
  End Function

#End Region
End Class
