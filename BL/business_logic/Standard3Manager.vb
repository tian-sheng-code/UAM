Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Data.SqlClient.SqlTransaction
Imports System.Security.Cryptography

Public Class Standard3Manager
  Inherits BaseUserManager

#Region "Constructors"

  Public Sub New()
  End Sub

#End Region

#Region "Private Methods"

#End Region

#Region "User Public Methods"

  Public Shared Function GetUsers(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrLoginUserID As String, ByVal rStrUserName As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of Standard3)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds user browse.                                               ---
    '-----------------------------------------------------------------------------------------

    Dim lstUser As List(Of Standard3) = New List(Of Standard3)

    Try

      rObjMessage = New MessageObject()
      lstUser = Standard3DB.GetUsers(rStrSystemCode, rStrSourceTableType, Standard3DB.GetCurrentCompanyCode(rStrSystemCode, rObjMessage), rStrLoginUserID, rStrUserName, rStrStatus, rObjMessage, rStrSort)
      Return lstUser

    Catch ex As Exception
      Return lstUser
    End Try

  End Function

  Public Shared Function GetUser(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject) As Standard3

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a user record.                                             ---
    '-----------------------------------------------------------------------------------------

    Dim objUser As Standard3 = Nothing

    Try
      rObjMessage = New MessageObject()
      objUser = Standard3DB.GetUser(rStrSystemCode, rStrSourceTableType, Standard3DB.GetCurrentCompanyCode(rStrSystemCode, rObjMessage), rStrUserID, rObjMessage)
      Return objUser

    Catch ex As Exception
      Return objUser
      Throw
    End Try

  End Function


  Public Shared Function GetUserByLoginID(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrLoginUserID As String, ByRef rObjMessage As MessageObject) As Standard3

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a user record.                                             ---
    '-----------------------------------------------------------------------------------------

    Dim objUser As Standard3 = Nothing

    Try
      rObjMessage = New MessageObject()
      objUser = Standard3DB.GetUserByLoginID(rStrSystemCode, rStrSourceTableType, Standard3DB.GetCurrentCompanyCode(rStrSystemCode, rObjMessage), rStrLoginUserID, rObjMessage)
      Return objUser

    Catch ex As Exception
      Return objUser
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

    dtsThis = Standard3DB.GetUserListByReportingTo(rStrSystemCode, rStrRequesterID, objMessage)

    Return dtsThis

  End Function


  Public Shared Function GetUserRoles(ByVal rStrSystemCode As String, ByVal rStrDescription As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of Standard3.UserGroup)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds user browse.                                               ---
    '-----------------------------------------------------------------------------------------

    Dim lstUser As List(Of Standard3.UserGroup) = New List(Of Standard3.UserGroup)

    Try

      rObjMessage = New MessageObject()
      lstUser = Standard3DB.GetUserRoles(rStrSystemCode, rStrDescription, rStrStatus, rObjMessage, rStrSort)
      Return lstUser

    Catch ex As Exception
      Return lstUser
    End Try

  End Function

  Public Shared Function GetItemGroups(ByVal rStrSystemCode As String, ByVal rStrDescription As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of Standard3.UserItemGroup)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds user browse.                                               ---
    '-----------------------------------------------------------------------------------------

    Dim lstUser As List(Of Standard3.UserItemGroup) = New List(Of Standard3.UserItemGroup)

    Try

      rObjMessage = New MessageObject()
      lstUser = Standard3DB.GetItemGroups(rStrSystemCode, rStrDescription, rStrStatus, rObjMessage, rStrSort)
      Return lstUser

    Catch ex As Exception
      Return lstUser
    End Try

  End Function


  Public Shared Function GetAssetGroups(ByVal rStrSystemCode As String, ByVal rStrDescription As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of Standard3.UserAssetGroup)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds user browse.                                               ---
    '-----------------------------------------------------------------------------------------

    Dim lstUser As List(Of Standard3.UserAssetGroup) = New List(Of Standard3.UserAssetGroup)

    Try

      rObjMessage = New MessageObject()
      lstUser = Standard3DB.GetAssetGroups(rStrSystemCode, rStrDescription, rStrStatus, rObjMessage, rStrSort)
      Return lstUser

    Catch ex As Exception
      Return lstUser
    End Try

  End Function


  Public Shared Function GetAssetCategories(ByVal rStrSystemCode As String, ByVal rStrDescription As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of Standard3.UserAssetCategory)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds user browse.                                               ---
    '-----------------------------------------------------------------------------------------

    Dim lstUser As List(Of Standard3.UserAssetCategory) = New List(Of Standard3.UserAssetCategory)

    Try

      rObjMessage = New MessageObject()
      lstUser = Standard3DB.GetAssetCategories(rStrSystemCode, rStrDescription, rStrStatus, rObjMessage, rStrSort)
      Return lstUser

    Catch ex As Exception
      Return lstUser
    End Try

  End Function



  Public Shared Function GetLocations(ByVal rStrSystemCode As String, ByVal rStrDescription As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of Standard3.UserLocation)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds user browse.                                               ---
    '-----------------------------------------------------------------------------------------

    Dim lstUser As List(Of Standard3.UserLocation) = New List(Of Standard3.UserLocation)

    Try

      rObjMessage = New MessageObject()
      lstUser = Standard3DB.GetLocations(rStrSystemCode, rStrDescription, rStrStatus, rObjMessage, rStrSort)
      Return lstUser

    Catch ex As Exception
      Return lstUser
    End Try

  End Function

  Public Shared Function GetCompanies(ByVal rStrSystemCode As String, ByVal rStrDescription As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of Standard3.UserCompany)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds user browse.                                               ---
    '-----------------------------------------------------------------------------------------

    Dim lstUser As List(Of Standard3.UserCompany) = New List(Of Standard3.UserCompany)

    Try

      rObjMessage = New MessageObject()
      lstUser = Standard3DB.GetCompanies(rStrSystemCode, rStrDescription, rStrStatus, rObjMessage, rStrSort)
      Return lstUser

    Catch ex As Exception
      Return lstUser
    End Try

  End Function


  Public Shared Function GetCompGroups(ByVal rStrSystemCode As String, ByVal rStrDescription As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of Standard3.UserCompGroup)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds user browse.                                               ---
    '-----------------------------------------------------------------------------------------

    Dim lstUser As List(Of Standard3.UserCompGroup) = New List(Of Standard3.UserCompGroup)

    Try

      rObjMessage = New MessageObject()
      lstUser = Standard3DB.GetCompGroups(rStrSystemCode, rStrDescription, rStrStatus, rObjMessage, rStrSort)
      Return lstUser

    Catch ex As Exception
      Return lstUser
    End Try

  End Function

  Public Shared Function GetUserSites(ByVal rStrSystemCode As String, ByVal rStrDescription As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of Standard3.UserSite)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds user browse.                                               ---
    '-----------------------------------------------------------------------------------------

    Dim lstUser As List(Of Standard3.UserSite) = New List(Of Standard3.UserSite)

    Try

      rObjMessage = New MessageObject()
      lstUser = Standard3DB.GetUserSites(rStrSystemCode, rStrDescription, rStrStatus, rObjMessage, rStrSort)
      Return lstUser

    Catch ex As Exception
      Return lstUser
    End Try

  End Function


  Public Shared Function GetMappingSites(ByVal rStrSystemCode As String, ByVal rStrEmpID As String, ByRef rObjMessage As MessageObject) As List(Of Standard3.UserSite)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds user browse.                                               ---
    '-----------------------------------------------------------------------------------------

    Dim lstUser As List(Of Standard3.UserSite) = New List(Of Standard3.UserSite)

    Try

      rObjMessage = New MessageObject()
      lstUser = Standard3DB.GetMappingSites(rStrSystemCode, rStrEmpID, rObjMessage)
      Return lstUser

    Catch ex As Exception
      Return lstUser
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
      Standard3DB.UpdateEffectiveDate(rObjUser, rStrConnString, objMessage)

      Return objMessage
    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function


  Public Shared Function GetMasterList(ByVal rStrSystemCode As String, ByVal rStrSourceTable As String, ByVal rStrSectionCode As String) As DataSet
    Dim objMessage As MessageObject = New MessageObject()
    Try
      Return Standard3DB.GetMasterList(rStrSystemCode, Standard3DB.GetCurrentCompanyCode(rStrSystemCode, objMessage), rStrSourceTable, rStrSectionCode, objMessage)
    Catch ex As Exception
      Return New DataSet()
    End Try
  End Function


  Public Shared Function InsertUpdateUser(ByVal rObjUser As Standard3) As MessageObject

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
    Dim objUserLive As Standard3 = Nothing
    Dim objUserTemp As Standard3 = Nothing

    Dim objUser As User = Nothing
    Dim strApprovalRequest As String = ""
    Dim blnReactivateUser As Boolean = False
    Dim intPasswordLength As Integer = GeneralManager.GetPasswordLength
    Dim objMessage As MessageObject = Nothing
    Dim blnCopyGroup As Boolean = False
    Try

      objMessage = New MessageObject()
      rObjUser.User_ID = If(GeneralManager.GetIsUpperCaseCodeConfig, UCase(rObjUser.User_ID), rObjUser.User_ID)

      rObjUser.Created_By = 1
      rObjUser.LastUpdated_By = 1

      Dim objStandard3User As Standard3 = Nothing
      objStandard3User = Standard3Manager.GetUserByLoginID(rObjUser.System_Code, "", GeneralManager.GetCurrentUserID, objMessage)
      If objStandard3User IsNot Nothing Then
        rObjUser.Created_By = objStandard3User.User_ID
        rObjUser.LastUpdated_By = objStandard3User.User_ID
      End If

      'rObjUser.Created_By = GeneralManager.GetCurrentUserID
      rObjUser.Creation_Date = Format(Date.Now, GeneralManager.GetDateTimeFullFormatConfig)
      'rObjUser.LastUpdated_By = GeneralManager.GetCurrentUserID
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


      'Dim lstUserSite As List(Of Standard3.UserSite) = New List(Of Standard3.UserSite)
      'Dim objOASSystemOption As Standard3 = Standard3Manager.GetOptionalFieldStatus(objSystemAccess.System_Code, objMessage)
      'If objOASSystemOption.User_Site_Exists = True Then
      '  lstUserSite = Standard3Manager.GetMappingSites(objSystemAccess.System_Code, rObjUser.Employee_ID, objMessage)
      'End If


      Call Standard3DB.InsertUpdateUser(rObjUser, objMessage)
      If objMessage.MsgCode <> "" Then Return objMessage
      If blnCopyGroup = True Then
        Dim lstGroup As List(Of Standard3) = New List(Of Standard3)
        Dim objGroup As Standard3 = Nothing
        Dim objGroupInsert As Standard3 = Nothing
      End If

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


      '--- release lock
      If (rObjUser.Action = "UPDATE") Then
        objLocking = New Locking()
        objLocking.Company_Code = rObjUser.Company_Code
        objLocking.Section_ID = UserManager.GetUserObjectProperty().Section_ID
        objLocking.Record_ID = rObjUser.User_ID
        Call Standard3LockingManager.DeleteLockingRegardlessUser(objSystemAccess.System_Code, objLocking, objMessage)
      End If
      '--- end of releasing lock

      objMessage.ReturnKey = rObjUser.User_ID
      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function


  Public Shared Function InsertUpdateUserWithoutApproval(ByVal rObjUser As Standard3) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Server browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim lstSystemAccess As List(Of SystemAccess) = New List(Of SystemAccess)
    Dim objMessage As MessageObject = New MessageObject
    Try

      objMessage = New MessageObject()
      objMessage = InsertUpdateUserWithoutApproval(rObjUser, GeneralManager.GetConnectionString)
      Return objMessage

    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function


  Public Shared Function InsertUpdateUserWithoutApproval(ByVal rObjUser As Standard3, ByVal rStrConnString As String) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Server insertion/updating.                             ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing
    Dim objMessageResult As MessageObject = Nothing
    Dim objApproval As Approval = Nothing
    Dim objUserLive As Standard3 = Nothing
    Dim objUserTemp As Standard3 = Nothing
    Dim blnCopyGroup As Boolean = False

    Dim objUser As User = Nothing
    Dim strApprovalRequest As String = ""
    Dim strEmailFrom As String = ""
    Dim strEmailRecepient As String = ""
    Dim strEmailSubject As String = ""
    Dim strEmailMessage As String = ""
    Try

      objMessage = New MessageObject()
      objMessageResult = New MessageObject()
      rObjUser.Created_By = 1
      rObjUser.LastUpdated_By = 1
      Dim objStandard3User As Standard3 = Nothing
      objStandard3User = Standard3Manager.GetUserByLoginID(rObjUser.System_Code, "", GeneralManager.GetCurrentUserID, objMessage)
      If objStandard3User IsNot Nothing Then
        rObjUser.Created_By = objStandard3User.User_ID
        rObjUser.LastUpdated_By = objStandard3User.User_ID
      End If

      Dim objSystemAccess As SystemAccess
      objSystemAccess = SystemAccessManager.GetServer(rObjUser.System_Code, objMessage)
      objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval


      If rObjUser.Action = "INSERT" Then
        '--- Hash generated random password
        rObjUser.Password = "e10adc3949ba59abbe56e057f20f883e" '123456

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



      Call Standard3DB.InsertUpdateUser(rObjUser, objMessage)


      If objMessageResult.MsgCode <> "" Then Return objMessageResult
      If objMessage.MsgCode <> "" Then Return objMessage
      If blnCopyGroup = True Then
        Dim lstGroup As List(Of Standard3) = New List(Of Standard3)
        Dim objGroup As Standard3 = Nothing
        Dim objGroupInsert As Standard3 = Nothing
      End If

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

        objSystemAccess.Requested_Effective_Date = IIf(rObjUser.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjUser.Effective_Date & " " & rObjUser.Effective_Time)
        objSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingEffectiveDate
        objSystemAccess.Previous_Status = GeneralManager.GetRequestStatusNew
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
      Dim objHistory As SystemAccess = New SystemAccess
      objHistory.Company_Code = rObjUser.Company_Code
      objHistory.System_Code = rObjUser.System_Code
      objHistory.User_ID_Value = rObjUser.User_ID
      If strApprovalRequest = GeneralManager.GetRequestNew Then
        objHistory.Request_Type = GeneralManager.GetRequestNew

      Else
        objHistory.Request_Type = GeneralManager.GetRequestModify
      End If
      objHistory.Request_ID = strRequestID
      objHistory.Status_Value = rObjUser.Status

      objMessage = SystemAccessManager.InsertHistory(objHistory, rObjUser.Effective_Date, rObjUser.Effective_Time)




      '--- release lock
      If (rObjUser.Action = "UPDATE") Then
        objLocking = New Locking()
        objLocking.Company_Code = rObjUser.Company_Code
        objLocking.Section_ID = UserManager.GetUserObjectProperty().Section_ID
        objLocking.Record_ID = rObjUser.User_ID
        Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      End If

      objMessage.ReturnKey = rObjUser.User_ID
      If objMessage.MsgCode = "" Then
        objMessage = objMessageResult
      End If
      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function SubmitUser(ByVal rObjUser As Standard3) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Server insertion/updating.                             ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing
    Dim objApproval As Approval = Nothing
    Dim objUserTemp As Standard3 = Nothing
    Dim objUserLive As Standard3 = Nothing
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
      rObjUser.Created_By = 1
      rObjUser.LastUpdated_By = 1

      Dim objStandard3User As Standard3 = Nothing
      objStandard3User = Standard3Manager.GetUserByLoginID(rObjUser.System_Code, "", GeneralManager.GetCurrentUserID, objMessage)
      If objStandard3User IsNot Nothing Then
        rObjUser.Created_By = objStandard3User.User_ID
        rObjUser.LastUpdated_By = objStandard3User.User_ID
      End If

       Dim objSystemAccess As SystemAccess
      objSystemAccess = SystemAccessManager.GetServer(rObjUser.System_Code, objMessage)
      If rObjUser.Action = "INSERT" Then
        '--- Hash generated random password
        rObjUser.Password = "e10adc3949ba59abbe56e057f20f883e" '123456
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
            rObjUser.Created_By = objUserLive.Created_By
            rObjUser.Creation_Date = objUserLive.Creation_Date
          End If
          rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable
          blnCopyGroup = True
        End If
      End If


      'Dim lstUserSite As List(Of Standard3.UserSite) = New List(Of Standard3.UserSite)
      'Dim objOASSystemOption As Standard3 = Standard3Manager.GetOptionalFieldStatus(objSystemAccess.System_Code, objMessage)
      'If objOASSystemOption.User_Site_Exists = True Then
      '  rObjUser.UserSiteList = Standard3Manager.GetMappingSites(objSystemAccess.System_Code, rObjUser.Employee_ID, objMessage)
      'End If
      Dim strExistingUserID As String
      strExistingUserID = rObjUser.User_ID

      Call Standard3DB.InsertUpdateUser(rObjUser, objMessage)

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
          ReportManager.SaveSystemApprovalForm(objSystemAccess, strApprovalForm, objRequest.Request_ID, strEmpID, strExistingUserID)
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
          ApprovalManager.TransferStandard3Users(objSystemAccess, "", objMessage)
        End If

        BaseUserManager.InsertUpdateRequestUser(rObjUser)
      End If

      '--- release lock
      'If (rObjUser.Action = "UPDATE") Then
      objLocking = New Locking()
      objLocking.Company_Code = GeneralManager.GetCurrentCompanyCode
      objLocking.Section_ID = UserManager.GetUserObjectProperty().Section_ID
      objLocking.Record_ID = rObjUser.User_ID
      Call Standard3LockingManager.DeleteLockingRegardlessUser(objSystemAccess.System_Code, objLocking, objMessage)
      ' End If

      Return objMessage

    Catch ex As SqlException
      'Return objMessage
      Throw
    Catch exMsg As Exception
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function DeleteUser(ByVal rObjUser As Standard3, ByVal rMassDisabled As Boolean) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs user deletion.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing
    Dim objUserTemp As Standard3 = Nothing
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
      rObjUser.Created_By = 1
      rObjUser.LastUpdated_By = 1

      Dim objStandard3User As Standard3 = Nothing
      objStandard3User = Standard3Manager.GetUserByLoginID(rObjUser.System_Code, "", GeneralManager.GetCurrentUserID, objMessage)
      If objStandard3User IsNot Nothing Then
        rObjUser.Created_By = objStandard3User.User_ID
        rObjUser.LastUpdated_By = objStandard3User.User_ID
      End If

      'ObjUser.Created_By = GeneralManager.GetCurrentUserID
      rObjUser.Creation_Date = Format(Date.Now, GeneralManager.GetDateTimeFullFormatConfig)
      'rObjUser.LastUpdated_By = GeneralManager.GetCurrentUserID
      If objUserTemp IsNot Nothing Then
        rObjUser.Password = objUserTemp.Password
        rObjUser.Created_By = objUserTemp.Created_By
        rObjUser.Creation_Date = objUserTemp.Creation_Date
      End If

      Call Standard3DB.DeleteUser(rObjUser, rMassDisabled, objMessage)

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

      '--- release lock
      objLocking = New Locking()
      objLocking.Company_Code = rObjUser.Company_Code
      objLocking.Section_ID = UserManager.GetUserObjectProperty().Section_ID
      objLocking.Record_ID = rObjUser.User_ID
      Call Standard3LockingManager.DeleteLockingRegardlessUser(objSystemAccess.System_Code, objLocking, objMessage)
      '--- end of releasing lock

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

    Dim strPassword As String = ""
    Dim strDomainURL As String = ""
    Dim strEmailFrom As String = ""
    Dim strEmailRecepient As String = ""
    Dim strEmailSubject As String = ""
    Dim strEmailMessage As String = ""
    Dim intPasswordLength As Integer = GeneralManager.GetPasswordLength
    Dim objUser As Standard3 = Nothing
    Dim objSystemAccess As SystemAccess
    Try

      rObjMessage = New MessageObject()

      objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)
      objUser = Standard3DB.GetUser(rStrSystemCode, rStrSourceTableType, Standard3DB.GetCurrentCompanyCode(rStrSystemCode, rObjMessage), rStrUserID, rObjMessage)

      '--- Hash generated random password
      strPassword = StandardUserManager.GeneratePassword(intPasswordLength)

      '--- Update User password
      objUser.Password = StandardUserManager.GetMd5Hash(strPassword)
      objUser.LastUpdated_By = GeneralManager.GetCurrentUserID

      Call Standard3DB.UpdateUserPassword(objUser, rObjMessage, rBlnSendEmail)
      If rBlnSendEmail = True Then
        Dim objHistory As SystemAccess = New SystemAccess
        objHistory.Company_Code = GeneralManager.GetCurrentCompanyCode
        objHistory.System_Code = objUser.System_Code
        objHistory.User_ID_Value = objUser.User_ID
        objHistory.Request_Type = GeneralManager.GetRequestResetPassword
        objHistory.Status_Value = objUser.Status

        rObjMessage = SystemAccessManager.InsertHistory(objHistory, "", "")

        '--- Email password to user
        '--- Get the from
        strEmailFrom = GeneralManager.GetEmailAddress
        '--- Get the recepient
        strEmailRecepient = objUser.Email
        '--- Get the subject
        strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailResetPasswordSubjectApp")
        '--- Get the content of the Email template.
        strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailResetPasswordMessage")

        'Replace the following with actual values
        strEmailSubject = strEmailSubject.Replace("<App>", objUser.System_Description)
        strEmailMessage = strEmailMessage.Replace("<UserID>", objUser.User_Login_ID)
        strEmailMessage = strEmailMessage.Replace("<UserName>", objUser.User_Name)
        strEmailMessage = strEmailMessage.Replace("<Password>", strPassword)
        strEmailMessage = strEmailMessage.Replace("<domain>", objSystemAccess.Remark)

        GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", "", strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeResetUserPassword, objUser.System_Description & "(" & objUser.User_ID & ")")
        '--- end of Email password to user

      End If
      Return strPassword

    Catch ex As Exception
      Return strPassword
      Throw
    End Try

  End Function

  Public Shared Function UpdateUserStatus(ByVal rObjUser As Standard3) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section update user status.                                                  ---
    '-----------------------------------------------------------------------------------------

    Dim objMessage As MessageObject

    objMessage = New MessageObject()
    Try
      rObjUser.Company_Code = GeneralManager.GetCurrentCompanyCode
      'rObjUser.LastUpdated_By = GeneralManager.GetCurrentUserID
      rObjUser.LastUpdated_By = 1

      Dim objStandard3User As Standard3 = Nothing
      objStandard3User = Standard3Manager.GetUserByLoginID(rObjUser.System_Code, "", GeneralManager.GetCurrentUserID, objMessage)
      If objStandard3User IsNot Nothing Then
        rObjUser.LastUpdated_By = objStandard3User.User_ID
      End If
      Call Standard3DB.UpdateUserStatus(rObjUser, objMessage)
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
      strCurrentCompanyCode = Standard3DB.GetCurrentCompanyCode(rStrSystemCode, rObjMessage)
      Return strCurrentCompanyCode

    Catch ex As Exception
      Return strCurrentCompanyCode
      Throw
    End Try

  End Function

  Public Shared Function TransferUser(ByVal rObjUser As Standard3) As MessageObject
    Dim objMessage As MessageObject = Nothing
    Dim objUser As Standard3
    Dim intUserID As Integer = rObjUser.User_ID
    Dim intLiveUserID As Integer = 0
    Try
      'Transfer Standard3User User
      rObjUser.Action = "UPDATE"
      'objUser = Standard3Manager.GetUser(rObjUser.System_Code, "", rObjUser.User_ID, objMessage)
      objUser = Standard3Manager.GetUserByLoginID(rObjUser.System_Code, "", rObjUser.User_Login_ID, objMessage)
      If objUser Is Nothing Then
        rObjUser.Action = "INSERT"
      Else
        If objUser.User_ID = "" Then
          rObjUser.Action = "INSERT"
        Else
          rObjUser.User_ID = objUser.User_ID

        End If
      End If
      rObjUser.Source_Table_Type = ""
      Standard3DB.InsertUpdateUser(rObjUser, objMessage)
      rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable
      rObjUser.User_ID = intUserID
      Standard3DB.DeleteUser(rObjUser, False, objMessage)
      objMessage = ApprovalManager.DeleteApproval(rObjUser.System_Code, rObjUser.Employee_ID)
      Return objMessage
    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function GetOptionalFieldStatus(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject) As Standard3

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds user browse.                                               ---
    '-----------------------------------------------------------------------------------------

    Dim objResult As Standard3 = New Standard3

    Try

      rObjMessage = New MessageObject()
      objResult = Standard3DB.GetOptionalFieldStatus(rStrSystemCode, rObjMessage)

    Catch ex As Exception

    End Try

    Return objResult

  End Function


  Public Shared Function CheckLoginUserIDColumnExists(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject) As Boolean

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds user browse.                                               ---
    '-----------------------------------------------------------------------------------------

    CheckLoginUserIDColumnExists = False

    Try

      rObjMessage = New MessageObject()
      CheckLoginUserIDColumnExists = Standard3DB.CheckLoginUserIDColumnExists(rStrSystemCode, rObjMessage)

    Catch ex As Exception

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
