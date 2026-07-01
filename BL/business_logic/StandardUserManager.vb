Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Data.SqlClient.SqlTransaction
Imports System.Security.Cryptography
Imports System.Text
Imports System.Web

Public Class StandardUserManager
  Inherits BaseUserManager

#Region "Constructors"

  Public Sub New()
  End Sub

#End Region

#Region "Private Methods"

  Private Shared Function CacheSettingOtherUserSecurity(ByVal rStrObjectID As String, ByVal rStrUserID As String, ByVal rStrSystemCode As String) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section set Security Cache Setting.                                      ---
    '-----------------------------------------------------------------------------------------
    Dim objMessage As MessageObject = New MessageObject()
    Return StandardUserDB.GetCurrentCompanyCode(rStrSystemCode, objMessage) + " " + rStrUserID + " " + rStrObjectID + " " + rStrSystemCode.ToString

  End Function

  Private Shared Function CacheSettingSecurity(ByVal rStrObjectID As String, ByVal rStrSystemCode As String) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section set Security Cache Setting.                                       ---
    '-----------------------------------------------------------------------------------------
    Dim objMessage As MessageObject = New MessageObject()
    Return StandardUserDB.GetCurrentCompanyCode(rStrSystemCode, objMessage) + " " + GeneralManager.GetCurrentUserID + " " + rStrObjectID + " " + rStrSystemCode.ToString

  End Function

  Private Shared Function GetAccessControl(ByVal rStrSystemCode As String, ByVal rStrObjectID As String, ByRef rObjMessage As MessageObject) As Boolean

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds security access control                                    ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------

    Dim strCacheList As String = StandardUserManager.CacheSettingSecurity(rStrObjectID, rStrSystemCode)

    If CacheManager.HasKey(strCacheList) Then
      Return CType(CacheManager.GetCache(strCacheList), Boolean)
    Else

      Dim blnReturn As Boolean = False

      Try

        rObjMessage = New MessageObject()

        '--- check on group with access = Y
        blnReturn = StandardUserDB.GetAccessControlGroup(rStrSystemCode, StandardUserDB.GetCurrentCompanyCode(rStrSystemCode, rObjMessage), GeneralManager.GetCurrentUserID, rStrObjectID, "Y", rObjMessage)
        '--- if Return = True then Check for Restriction in case overwritten

        If (blnReturn = False) Then
          '--- check on user with access = Y
          blnReturn = StandardUserDB.GetAccessControlUser(rStrSystemCode, StandardUserDB.GetCurrentCompanyCode(rStrSystemCode, rObjMessage), GeneralManager.GetCurrentUserID, rStrObjectID, "Y", rObjMessage)
        End If
        '--- if Return = True then Check for Restriction in case overwritten

        If (blnReturn) Then

          '--- check on group with access = N
          blnReturn = StandardUserDB.GetAccessControlGroup(rStrSystemCode, StandardUserDB.GetCurrentCompanyCode(rStrSystemCode, rObjMessage), GeneralManager.GetCurrentUserID, rStrObjectID, "N", rObjMessage)
          '--- if Return = True then Retriction

          If (blnReturn = False) Then
            '--- check on user with access = N
            blnReturn = StandardUserDB.GetAccessControlUser(rStrSystemCode, StandardUserDB.GetCurrentCompanyCode(rStrSystemCode, rObjMessage), GeneralManager.GetCurrentUserID, rStrObjectID, "N", rObjMessage)
          End If
          '--- if Return = True then Retriction

          blnReturn = Not blnReturn '--- to set when there is restriction, the return shall be False

        End If

        CacheManager.AddCache(strCacheList, blnReturn, GeneralManager.GetSecurityAccessControlTimeSpanMinuteConfig)
        Return blnReturn

      Catch ex As Exception
        Return blnReturn
        Throw
      End Try

    End If

  End Function

  Public Shared Function GeneratePassword(ByVal rIntPasswordLength As Integer) As String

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

  Private Shared Function CacheSettingMaster(ByVal rStrSection As String, ByVal rStrSystemCode As String) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section set Master Cache Setting.                                         ---
    '-----------------------------------------------------------------------------------------
    Dim objMessage As MessageObject = New MessageObject
    Return StandardUserDB.GetCurrentCompanyCode(rStrSystemCode, objMessage) + " " + rStrSection + " " + rStrSystemCode.ToString

  End Function

#End Region

#Region "Cryptography Hash Private Methods"

  Public Shared Function GetMd5Hash(ByVal rStrInput As String) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section makes use of MD5 hashing algorithm to hash an input              ---
    '---     string and return the hash as a 32 character hexadecimal string               ---
    '---  2. MD5 is a one-way procedure, you can only encrypt it.                          ---
    '-----------------------------------------------------------------------------------------

    '--- Create a new instance of the MD5 object.
    Dim md5Hasher As MD5 = MD5.Create()

    '--- Convert the input string to a byte array and compute the hash.
    Dim data As Byte() = md5Hasher.ComputeHash(Encoding.[Default].GetBytes(rStrInput))

    '--- Create a new Stringbuilder to collect the bytes and create a string.
    Dim sBuilder As New StringBuilder()

    '--- Loop through each byte of the hashed data and format each one as a hexadecimal string.
    For i As Integer = 0 To data.Length - 1
      sBuilder.Append(data(i).ToString("x2"))
    Next

    '--- Return the hexadecimal string.
    Return sBuilder.ToString()

  End Function

  Private Shared Function VerifyMd5Hash(ByVal rStrInput As String, ByVal rStrHash As String) As Boolean

    '-----------------------------------------------------------------------------------------
    '---  1. This section verifies a hash against a string                                 ---
    '-----------------------------------------------------------------------------------------

    '--- Hash the input.
    Dim strHashOfInput As String = GetMd5Hash(rStrInput)

    '--- Create a StringComparer and compare the hashes.
    Dim comparer As StringComparer = StringComparer.OrdinalIgnoreCase

    If 0 = comparer.Compare(strHashOfInput, rStrHash) Then
      Return True
    Else
      Return False
    End If

  End Function

#End Region

#Region "User Public Methods"

  Public Shared Function GetUsers(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByVal rStrUserName As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of StandardUser)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds user browse.                                               ---
    '-----------------------------------------------------------------------------------------

    Dim lstStandardUser As List(Of StandardUser) = New List(Of StandardUser)

    Try

      rObjMessage = New MessageObject()
      lstStandardUser = StandardUserDB.GetUsers(rStrSystemCode, rStrSourceTableType, StandardUserDB.GetCurrentCompanyCode(rStrSystemCode, rObjMessage), rStrUserID, rStrUserName, rStrStatus, rObjMessage, rStrSort)
      Return lstStandardUser

    Catch ex As Exception
      Return lstStandardUser
      Throw
    End Try

  End Function

  Public Shared Function GetUsersByUserGroup(ByVal rStrSystemCode As String, ByVal rStrUserGroupID As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of User) 'ok

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds security user and group records.                           ---
    '-----------------------------------------------------------------------------------------

    Dim lstUser As List(Of User) = New List(Of User)

    Try

      rObjMessage = New MessageObject()
      lstUser = StandardUserDB.GetUsersByUserGroup(rStrSystemCode, GeneralManager.GetCurrentCompanyCode, rStrUserGroupID, rObjMessage, rStrSort)
      Return lstUser

    Catch ex As Exception
      Return lstUser
      Throw
    End Try

  End Function


  'Public Overloads Shared Function GetUser(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject) As BaseUser

  '  '-----------------------------------------------------------------------------------------
  '  '---  1. This section binds a user record.                                             ---
  '  '-----------------------------------------------------------------------------------------

  '  Dim objStandardUser As StandardUser = Nothing

  '  Try
  '    rObjMessage = New MessageObject()
  '    objStandardUser = GetUser(rStrSystemCode, rStrSourceTableType, rStrUserID, GeneralManager.GetConnectionString, rObjMessage)
  '    Return objStandardUser

  '  Catch ex As Exception
  '    Return objStandardUser
  '    Throw
  '  End Try

  'End Function

  Public Overloads Shared Function GetUser(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject, Optional ByVal rStrConnString As String = "") As BaseUser

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a user record.                                             ---
    '-----------------------------------------------------------------------------------------

    Dim objStandardUser As StandardUser = Nothing

    Try
      rObjMessage = New MessageObject()
      objStandardUser = StandardUserDB.GetUser(rStrSystemCode, rStrSourceTableType, StandardUserDB.GetCurrentCompanyCode(rStrSystemCode, rObjMessage), rStrUserID, IIf(String.IsNullOrEmpty(rStrConnString), GeneralManager.GetConnectionString, rStrConnString), rObjMessage)
      Return objStandardUser

    Catch ex As Exception
      Return objStandardUser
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
      StandardUserDB.UpdateEffectiveDate(rObjUser, rStrConnString, objMessage)

      Return objMessage
    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function GetUserCreationLastUpdated(ByVal rStrSystemCode As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject) As StandardUser

    '-----------------------------------------------------------------------------------------
    '---  1. This section gets user audit information.                                     ---
    '-----------------------------------------------------------------------------------------

    Dim objStandardUser As StandardUser = Nothing

    Try

      rObjMessage = New MessageObject()
      objStandardUser = StandardUserDB.GetUserCreationLastUpdated(rStrSystemCode, StandardUserDB.GetCurrentCompanyCode(rStrSystemCode, rObjMessage), rStrUserID, rObjMessage)
      objStandardUser.Creation_Date = Format(Convert.ToDateTime(objStandardUser.Creation_Date), GeneralManager.GetDateTimeReadOnlyFormatConfig)
      objStandardUser.LastUpdated_Date = Format(Convert.ToDateTime(objStandardUser.LastUpdated_Date), GeneralManager.GetDateTimeReadOnlyFormatConfig)
      Return objStandardUser

    Catch ex As Exception
      Return objStandardUser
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

  Public Shared Function GetAutoUserID(ByVal rStrPrefix As String, ByVal rLngLastReadyNumber As Long, ByVal rStrSuffix As String, ByVal rStrFormat As String) As String

    Return rStrPrefix & Format(rLngLastReadyNumber, rStrFormat) & rStrSuffix

  End Function

  Public Shared Function InsertUpdateUser(ByVal rObjStandardUser As StandardUser) As MessageObject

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
    Dim objStandardUserLive As StandardUser = Nothing
    Dim objStandardUserTemp As StandardUser = Nothing

    Dim objUser As User = Nothing
    Dim strApprovalRequest As String = ""
    Dim blnReactivateUser As Boolean = False
    Dim intPasswordLength As Integer = GeneralManager.GetPasswordLength
    Dim objMessage As MessageObject = Nothing
    Dim blnCopyGroup As Boolean = False
    Try

      objMessage = New MessageObject()
      rObjStandardUser.User_ID = If(GeneralManager.GetIsUpperCaseCodeConfig, UCase(rObjStandardUser.User_ID), rObjStandardUser.User_ID)
      rObjStandardUser.Created_By = GeneralManager.GetCurrentUserID
      rObjStandardUser.Creation_Date = Format(Date.Now, GeneralManager.GetDateTimeFullFormatConfig)
      rObjStandardUser.LastUpdated_By = GeneralManager.GetCurrentUserID
      Dim objSystemAccess As SystemAccess
      objSystemAccess = SystemAccessManager.GetServer(rObjStandardUser.System_Code, objMessage)

      If rObjStandardUser.Action = "INSERT" Then
        '--- Hash generated random password
        If GeneralManager.GetSystemLoginMode = GeneralManager.GetSystemLoginModeEMAIL And objSystemAccess.Conn_DatabaseName.Contains("UserAccessManagement") Then
          rObjStandardUser.Password = "e10adc3949ba59abbe56e057f20f883e" '123456
        Else
          strPassword = GeneratePassword(intPasswordLength)
          rObjStandardUser.Password = GetMd5Hash(strPassword)
        End If
      ElseIf rObjStandardUser.Action = GeneralManager.GetRequestReactivate Then
        blnReactivateUser = True
        rObjStandardUser.Action = "UPDATE"
      End If
      'Insert/Update to Temp Table
      If rObjStandardUser.Action = "INSERT" Then
        'INSERT
        strApprovalRequest = GeneralManager.GetRequestNew
        rObjStandardUser.Source_Table_Type = GeneralManager.GetTemporaryTable
        objStandardUserTemp = GetUser(rObjStandardUser.System_Code, GeneralManager.GetTemporaryTable, rObjStandardUser.User_ID, objMessage)
        objStandardUserLive = GetUser(rObjStandardUser.System_Code, "", rObjStandardUser.User_ID, objMessage)
        If objStandardUserLive IsNot Nothing Then
          If objStandardUserLive.User_ID <> "" Then
            objMessage.MsgCode = "DuplicationRecordUser"
            objMessage.MsgType = "W"
            Return objMessage
          End If
        End If
        If objStandardUserTemp IsNot Nothing Then
          If objStandardUserTemp.User_ID <> "" Then
            objMessage.MsgCode = "DuplicationRecordUser"
            objMessage.MsgType = "W"
            Return objMessage
          End If
        End If
      Else
        strApprovalRequest = GeneralManager.GetRequestModify
        'UPDATE 
        If rObjStandardUser.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          'UPDATE, from TEMP screen
          rObjStandardUser.Action = "UPDATE"
          rObjStandardUser.Source_Table_Type = GeneralManager.GetTemporaryTable
        Else
          'UPDATE, from Actual screen
          objStandardUserTemp = GetUser(rObjStandardUser.System_Code, GeneralManager.GetTemporaryTable, rObjStandardUser.User_ID, objMessage)
          If objStandardUserTemp IsNot Nothing Then
            'User is already on TEMP TABLE
            rObjStandardUser.Action = "UPDATE"
            rObjStandardUser.Source_Table_Type = GeneralManager.GetTemporaryTable
            blnCopyGroup = True
          Else
            rObjStandardUser.Action = "INSERT"
            objStandardUserLive = GetUser(rObjStandardUser.System_Code, "", rObjStandardUser.User_ID, objMessage)
            If objStandardUserLive IsNot Nothing Then
              rObjStandardUser.Password = objStandardUserLive.Password
              rObjStandardUser.Created_By = objStandardUserLive.Created_By
              rObjStandardUser.Creation_Date = objStandardUserLive.Creation_Date
            End If

            rObjStandardUser.Source_Table_Type = GeneralManager.GetTemporaryTable
            blnCopyGroup = True
          End If
        End If
      End If

      Call StandardUserDB.InsertUpdateUser(rObjStandardUser, GeneralManager.GetConnectionString, objMessage)
      If objMessage.MsgCode <> "" Then Return objMessage
      If blnCopyGroup = True Then
        'Dim lstGroup As List(Of StandardUser) = New List(Of StandardUser)
        'Dim objGroup As StandardUser = Nothing
        'Dim objGroupInsert As StandardUser = Nothing
        'lstGroup = StandardUserManager.GetUserGroups(rObjStandardUser.System_Code, GeneralManager.GetTemporaryTable, rObjStandardUser.User_ID, objMessage, "")
        'For Each objGroup In lstGroup
        '  objGroup.Source_Table_Type = GeneralManager.GetTemporaryTable
        '  objMessage = StandardUserManager.DeleteUserGroup(objGroup)
        'Next
        'lstGroup = StandardUserManager.GetUserGroups(rObjStandardUser.System_Code, "", rObjStandardUser.User_ID, objMessage, "")
        'For Each objGroup In lstGroup
        '  objGroupInsert = StandardUserManager.GetUserGroup(rObjStandardUser.System_Code, "", rObjStandardUser.User_ID, objGroup.Group_Code, objMessage)
        '  objGroupInsert.Source_Table_Type = GeneralManager.GetTemporaryTable
        '  objGroupInsert.Action = "INSERT"
        '  objMessage = StandardUserManager.InsertUpdateUserGroup(objGroupInsert)
        'Next

        'Dim lstSection As List(Of StandardUser) = New List(Of StandardUser)
        'Dim objSection As StandardUser = Nothing
        'Dim objSectionInsert As StandardUser = Nothing
        'lstSection = StandardUserManager.GetUserSectionOwners(rObjStandardUser.System_Code, GeneralManager.GetTemporaryTable, rObjStandardUser.User_ID, objMessage, "")
        'For Each objSection In lstSection
        '  objSection.Source_Table_Type = GeneralManager.GetTemporaryTable
        '  objMessage = StandardUserManager.DeleteUserSectionOwner(objSection)
        'Next
        'lstSection = StandardUserManager.GetUserSectionOwners(rObjStandardUser.System_Code, "", rObjStandardUser.User_ID, objMessage, "")
        'For Each objSection In lstSection
        '  objSectionInsert = StandardUserManager.GetUserSectionOwner(rObjStandardUser.System_Code, "", rObjStandardUser.User_ID, objSection.Section_ID, objMessage)
        '  objSectionInsert.Source_Table_Type = GeneralManager.GetTemporaryTable
        '  objSectionInsert.Action = "INSERT"
        '  objMessage = StandardUserManager.InsertUpdateUserSectionOwner(objSectionInsert)
        'Next
      End If
      If objMessage.MsgCode <> "" Then Return objMessage

      Dim strEmpID As String
      Dim strUserID As String
      Dim strApprovalForm As String

      Dim objSystemUserManager As BaseUserManager = BaseUserManager.GetInstance(objSystemAccess)
      Dim objSystemUser As BaseUser = objSystemUserManager.GetSystemUser(GeneralManager.GetTemporaryTable, rObjStandardUser.User_ID, objMessage)

      strEmpID = objSystemUser.Employee_ID
      strUserID = objSystemUser.User_ID
      strApprovalForm = objSystemUser.Approval_Form

      Dim objRequest As SystemAccess = Nothing
      'save approval form
      If strApprovalForm <> "" And rObjStandardUser.Action <> "INSERT" Then
        objRequest = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, strEmpID, "", "", objMessage)
        If objRequest IsNot Nothing Then ReportManager.SaveSystemApprovalForm(objSystemAccess, strApprovalForm, objRequest.Request_ID, strEmpID, strUserID)
      End If


      Dim strRequestID As String = ""
      objSystemAccess.User_ID = rObjStandardUser.User_ID
      objSystemAccess.Employee_ID = rObjStandardUser.Employee_ID
      If rObjStandardUser.Action = "INSERT" And rObjStandardUser.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        objSystemAccess.Request_Type = strApprovalRequest
        If blnReactivateUser = True Then
          objSystemAccess.Request_Type = GeneralManager.GetRequestReactivate
        End If
        objSystemAccess.Requested_Effective_Date = IIf(rObjStandardUser.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjStandardUser.Effective_Date & " " & rObjStandardUser.Effective_Time)
        objSystemAccess.Request_Status = GeneralManager.GetRequestStatusNew
        objSystemAccess.Request_Remarks = rObjStandardUser.Request_Remarks
        objMessage = SystemAccessManager.InsertRequest(objSystemAccess)
        strRequestID = objMessage.ReturnKey
      ElseIf rObjStandardUser.Action = "UPDATE" And rObjStandardUser.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        If rObjStandardUser.Request_ID = "" Then
          Dim objLastRequest As SystemAccess = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, rObjStandardUser.Employee_ID, objSystemAccess.Request_Type, "", objMessage)
          If objLastRequest IsNot Nothing Then rObjStandardUser.Request_ID = objLastRequest.Request_ID
        End If
        objSystemAccess.Request_ID = rObjStandardUser.Request_ID
        objSystemAccess.Requested_Effective_Date = rObjStandardUser.Effective_Date & " " & rObjStandardUser.Effective_Time
        objSystemAccess.Request_Remarks = rObjStandardUser.Request_Remarks
        SystemAccessManager.UpdateRequestEffectiveDate(objSystemAccess)
        objSystemAccess.Status = GeneralManager.GetStatusActive
        objSystemAccess.Request_Status = GeneralManager.GetRequestStatusNew
        SystemAccessManager.UpdateRequestStatus(objSystemAccess, "")
      End If
      If objMessage.MsgCode <> "" Then Return objMessage
      If objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval And rObjStandardUser.Action = "INSERT" Then
        Dim objHistory As SystemAccess = New SystemAccess
        objHistory.Company_Code = rObjStandardUser.Company_Code
        objHistory.System_Code = rObjStandardUser.System_Code
        objHistory.User_ID_Value = rObjStandardUser.User_ID
        If strApprovalRequest = GeneralManager.GetRequestNew Then
          objHistory.Request_Type = GeneralManager.GetRequestNew
        ElseIf blnReactivateUser = True Then
          objHistory.Request_Type = GeneralManager.GetRequestReactivate
        Else
          objHistory.Request_Type = GeneralManager.GetRequestModify
        End If
        objHistory.Request_ID = strRequestID
        objHistory.Status_Value = rObjStandardUser.Status

        objMessage = SystemAccessManager.InsertHistory(objHistory, rObjStandardUser.Effective_Date, rObjStandardUser.Effective_Time)

      End If


      '--- release lock
      If (rObjStandardUser.Action = "UPDATE") Then
        objLocking = New Locking()
        objLocking.Company_Code = rObjStandardUser.Company_Code
        objLocking.Section_ID = rObjStandardUser.Section_ID
        objLocking.Record_ID = rObjStandardUser.User_ID
        Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      End If
      '--- end of releasing lock

      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function InsertUpdateUserWithoutApproval(ByVal rObjStandardUser As StandardUser) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Server browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim lstSystemAccess As List(Of SystemAccess) = New List(Of SystemAccess)
    Dim objMessage As MessageObject = New MessageObject
    Try

      objMessage = New MessageObject()
      objMessage = InsertUpdateUserWithoutApproval(rObjStandardUser, GeneralManager.GetConnectionString, "")
      Return objMessage

    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function


  Public Shared Function InsertUpdateUserWithoutApproval(ByVal rObjStandardUser As StandardUser, ByVal rStrConnString As String, ByVal rStrEmailPrefix As String) As MessageObject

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
    Dim objStandardUserLive As StandardUser = Nothing
    Dim objStandardUserTemp As StandardUser = Nothing

    Dim objUser As User = Nothing
    Dim strApprovalRequest As String = ""
    Dim blnReactivateUser As Boolean = False
    Dim intPasswordLength As Integer = GeneralManager.GetPasswordLength
    Dim objMessage As MessageObject = Nothing
    Dim blnCopyGroup As Boolean = False
    Try

      objMessage = New MessageObject()
      rObjStandardUser.User_ID = If(GeneralManager.GetIsUpperCaseCodeConfig, UCase(rObjStandardUser.User_ID), rObjStandardUser.User_ID)
      rObjStandardUser.Created_By = IIf(GeneralManager.GetCurrentUserID = "", GeneralManager.GetSystemDesc, GeneralManager.GetCurrentUserID)
      rObjStandardUser.Creation_Date = Format(Date.Now, GeneralManager.GetDateTimeFullFormatConfig)
      rObjStandardUser.LastUpdated_By = IIf(GeneralManager.GetCurrentUserID = "", GeneralManager.GetSystemDesc, GeneralManager.GetCurrentUserID)
      Dim objSystemAccess As SystemAccess
      objSystemAccess = SystemAccessManager.GetServer(rObjStandardUser.System_Code, rStrConnString, objMessage)

      If rObjStandardUser.Action = "INSERT" Then
        '--- Hash generated random password
        strPassword = GeneratePassword(intPasswordLength)
        rObjStandardUser.Password = GetMd5Hash(strPassword)
      ElseIf rObjStandardUser.Action = GeneralManager.GetRequestReactivate Then
        blnReactivateUser = True
        rObjStandardUser.Action = "UPDATE"
      End If
      'Insert/Update to Temp Table
      If rObjStandardUser.Action = "INSERT" Then
        'INSERT
        strApprovalRequest = GeneralManager.GetRequestNew
        rObjStandardUser.Source_Table_Type = GeneralManager.GetTemporaryTable
        objStandardUserTemp = GetUser(rObjStandardUser.System_Code, GeneralManager.GetTemporaryTable, rObjStandardUser.User_ID, objMessage, rStrConnString)
        objStandardUserLive = GetUser(rObjStandardUser.System_Code, "", rObjStandardUser.User_ID, objMessage, rStrConnString)
        'If objStandardUserLive IsNot Nothing Then
        '  If objStandardUserLive.User_ID <> "" Then
        '    objMessage.MsgCode = "DuplicationRecordUser"
        '    objMessage.MsgType = "W"
        '    Return objMessage
        '  End If
        'End If
        If objStandardUserTemp IsNot Nothing Then
          If objStandardUserTemp.User_ID <> "" Then
            objMessage.MsgCode = "DuplicationRecordUser"
            objMessage.MsgType = "W"
            Return objMessage
          End If
        End If
      Else
        strApprovalRequest = GeneralManager.GetRequestModify
        'UPDATE 
        If rObjStandardUser.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          'UPDATE, from TEMP screen
          rObjStandardUser.Action = "UPDATE"
          rObjStandardUser.Source_Table_Type = GeneralManager.GetTemporaryTable
        Else
          'UPDATE, from Actual screen
          objStandardUserTemp = GetUser(rObjStandardUser.System_Code, GeneralManager.GetTemporaryTable, rObjStandardUser.User_ID, objMessage, rStrConnString)
          If objStandardUserTemp IsNot Nothing Then
            'User is already on TEMP TABLE
            rObjStandardUser.Action = "UPDATE"
            rObjStandardUser.Source_Table_Type = GeneralManager.GetTemporaryTable
            'blnCopyGroup = True
          Else
            rObjStandardUser.Action = "INSERT"
            objStandardUserLive = GetUser(rObjStandardUser.System_Code, "", rObjStandardUser.User_ID, objMessage, rStrConnString)
            If objStandardUserLive IsNot Nothing Then
              rObjStandardUser.Password = objStandardUserLive.Password
              rObjStandardUser.Created_By = objStandardUserLive.Created_By
              rObjStandardUser.Creation_Date = objStandardUserLive.Creation_Date
            End If

            rObjStandardUser.Source_Table_Type = GeneralManager.GetTemporaryTable
            'blnCopyGroup = True
          End If
        End If
      End If

      Call StandardUserDB.InsertUpdateUser(rObjStandardUser, rStrConnString, objMessage)
      If objMessage.MsgCode <> "" Then Return objMessage
      If blnCopyGroup = True Then
        Dim lstGroup As List(Of StandardUser) = New List(Of StandardUser)
        Dim objGroup As StandardUser = Nothing
        Dim objGroupInsert As StandardUser = Nothing
        lstGroup = StandardUserManager.GetUserGroups(rObjStandardUser.System_Code, GeneralManager.GetTemporaryTable, rObjStandardUser.User_ID, objMessage, "")
        For Each objGroup In lstGroup
          objGroup.Source_Table_Type = GeneralManager.GetTemporaryTable
          objMessage = StandardUserManager.DeleteUserGroup(objGroup)
        Next
        lstGroup = StandardUserManager.GetUserGroups(rObjStandardUser.System_Code, "", rObjStandardUser.User_ID, objMessage, "")
        For Each objGroup In lstGroup
          objGroupInsert = StandardUserManager.GetUserGroup(rObjStandardUser.System_Code, "", rObjStandardUser.User_ID, objGroup.Group_Code, objMessage)
          objGroupInsert.Source_Table_Type = GeneralManager.GetTemporaryTable
          objGroupInsert.Action = "INSERT"
          objMessage = StandardUserManager.InsertUpdateUserGroup(objGroupInsert, rStrConnString)
        Next

        Dim lstSection As List(Of StandardUser) = New List(Of StandardUser)
        Dim objSection As StandardUser = Nothing
        Dim objSectionInsert As StandardUser = Nothing
        lstSection = StandardUserManager.GetUserSectionOwners(rObjStandardUser.System_Code, GeneralManager.GetTemporaryTable, rObjStandardUser.User_ID, objMessage, "")
        For Each objSection In lstSection
          objSection.Source_Table_Type = GeneralManager.GetTemporaryTable
          objMessage = StandardUserManager.DeleteUserSectionOwner(objSection)
        Next
        lstSection = StandardUserManager.GetUserSectionOwners(rObjStandardUser.System_Code, "", rObjStandardUser.User_ID, objMessage, "")
        For Each objSection In lstSection
          objSectionInsert = StandardUserManager.GetUserSectionOwner(rObjStandardUser.System_Code, "", rObjStandardUser.User_ID, objSection.Section_ID, objMessage)
          objSectionInsert.Source_Table_Type = GeneralManager.GetTemporaryTable
          objSectionInsert.Action = "INSERT"
          objMessage = StandardUserManager.InsertUpdateUserSectionOwner(objSectionInsert)
        Next
      End If
      If objMessage.MsgCode <> "" Then Return objMessage
      Dim strRequestID As String = ""
      objSystemAccess.User_ID = rObjStandardUser.User_ID
      objSystemAccess.Employee_ID = rObjStandardUser.Employee_ID
      If rObjStandardUser.Action = "INSERT" And rObjStandardUser.Source_Table_Type = GeneralManager.GetTemporaryTable Then

        objSystemAccess.Request_Type = strApprovalRequest
        If blnReactivateUser = True Then
          objSystemAccess.Request_Type = GeneralManager.GetRequestReactivate
        End If
        objSystemAccess.Requested_Effective_Date = IIf(rObjStandardUser.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjStandardUser.Effective_Date & " " & rObjStandardUser.Effective_Time)
        objSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingEffectiveDate
        objSystemAccess.Previous_Status = GeneralManager.GetRequestStatusNew
        objSystemAccess.Request_Remarks = rObjStandardUser.Request_Remarks
        objMessage = SystemAccessManager.InsertRequest(objSystemAccess, rStrConnString, rStrEmailPrefix)
        strRequestID = objMessage.ReturnKey
      ElseIf rObjStandardUser.Action = "UPDATE" And rObjStandardUser.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        If rObjStandardUser.Request_ID = "" Then
          Dim objLastRequest As SystemAccess = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, rObjStandardUser.Employee_ID, objSystemAccess.Request_Type, "", rStrConnString, objMessage)
                    If objLastRequest IsNot Nothing Then
                        rObjStandardUser.Request_ID = objLastRequest.Request_ID
                    Else

                        objSystemAccess.Requested_Effective_Date = IIf(rObjStandardUser.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjStandardUser.Effective_Date & " " & rObjStandardUser.Effective_Time)
                        objSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingEffectiveDate
                        objSystemAccess.Previous_Status = GeneralManager.GetRequestStatusNew
                        objSystemAccess.Request_Remarks = rObjStandardUser.Request_Remarks
                        objMessage = SystemAccessManager.InsertRequest(objSystemAccess, rStrConnString, rStrEmailPrefix)
                        strRequestID = objMessage.ReturnKey

                    End If

                End If
        objSystemAccess.Request_ID = rObjStandardUser.Request_ID
        objSystemAccess.Requested_Effective_Date = rObjStandardUser.Effective_Date & " " & rObjStandardUser.Effective_Time
        objSystemAccess.Request_Remarks = rObjStandardUser.Request_Remarks
        SystemAccessManager.UpdateRequestEffectiveDate(objSystemAccess, rStrConnString)
        objSystemAccess.Status = GeneralManager.GetStatusActive
        objSystemAccess.Request_Status = GeneralManager.GetRequestStatusNew
        SystemAccessManager.UpdateRequestStatus(objSystemAccess, "", rStrConnString, rStrEmailPrefix)
      End If
      If objMessage.MsgCode <> "" Then Return objMessage

      Dim objHistory As SystemAccess = New SystemAccess

      objHistory.Company_Code = rObjStandardUser.Company_Code
      objHistory.System_Code = rObjStandardUser.System_Code
      objHistory.User_ID_Value = rObjStandardUser.User_ID
      If strApprovalRequest = GeneralManager.GetRequestNew Then
        objHistory.Request_Type = GeneralManager.GetRequestNew
      ElseIf blnReactivateUser = True Then
        objHistory.Request_Type = GeneralManager.GetRequestReactivate
      Else
        objHistory.Request_Type = GeneralManager.GetRequestModify
      End If
      objHistory.Request_ID = strRequestID
      objHistory.Status_Value = rObjStandardUser.Status

      objMessage = SystemAccessManager.InsertHistory(objHistory, rObjStandardUser.Effective_Date, rObjStandardUser.Effective_Time, rStrConnString)



      '--- release lock
      If (rObjStandardUser.Action = "UPDATE") Then
        objLocking = New Locking()
        objLocking.Company_Code = rObjStandardUser.Company_Code
        objLocking.Section_ID = rObjStandardUser.Section_ID
        objLocking.Record_ID = rObjStandardUser.User_ID
        Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      End If
      '--- end of releasing lock

      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function SubmitUser(ByVal rObjStandardUser As StandardUser) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Server insertion/updating.                             ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing
    Dim objApproval As Approval = Nothing
    Dim objStandardUserTemp As StandardUser = Nothing
    Dim objStandardUserLive As StandardUser = Nothing
    Dim objUser As User = Nothing
    Dim strApprovalRequest As String = ""
    Dim strEmailFrom As String = ""
    Dim strEmailRecepient As String = ""
    Dim strEmailSubject As String = ""
    Dim strEmailMessage As String = ""
    Dim strEmailCC As String = ""
    Dim strPassword As String = ""
    Dim blnCopyGroup As Boolean = False
    Dim intPasswordLength As Integer = GeneralManager.GetPasswordLength
    Try

      objMessage = New MessageObject()

      rObjStandardUser.Created_By = GeneralManager.GetCurrentUserID
      rObjStandardUser.LastUpdated_By = GeneralManager.GetCurrentUserID
      Dim objSystemAccess As SystemAccess
      objSystemAccess = SystemAccessManager.GetServer(rObjStandardUser.System_Code, objMessage)
      If rObjStandardUser.Action = "INSERT" Then
        '--- Hash generated random password
        strPassword = GeneratePassword(intPasswordLength)
        rObjStandardUser.Password = GetMd5Hash(strPassword)
      End If
      If rObjStandardUser.Action = "UPDATE" Then
        strApprovalRequest = GeneralManager.GetRequestModify
      Else
        strApprovalRequest = GeneralManager.GetRequestNew
      End If

      'UPDATE
      If rObjStandardUser.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        'UPDATE, from TEMP screen
        rObjStandardUser.Action = "UPDATE"
        rObjStandardUser.Source_Table_Type = GeneralManager.GetTemporaryTable
      Else
        'UPDATE, from Actual screen
        objStandardUserTemp = GetUser(rObjStandardUser.System_Code, GeneralManager.GetTemporaryTable, rObjStandardUser.User_ID, objMessage)
        If objStandardUserTemp IsNot Nothing Then
          'User is already on TEMP TABLE
          rObjStandardUser.Action = "UPDATE"
          rObjStandardUser.Source_Table_Type = GeneralManager.GetTemporaryTable
        Else
          rObjStandardUser.Action = "INSERT"
          objStandardUserLive = GetUser(rObjStandardUser.System_Code, "", rObjStandardUser.User_ID, objMessage)
          If objStandardUserLive IsNot Nothing Then
            rObjStandardUser.Password = objStandardUserLive.Password
            rObjStandardUser.Created_By = objStandardUserLive.Created_By
            rObjStandardUser.Creation_Date = objStandardUserLive.Creation_Date
          End If
          rObjStandardUser.Source_Table_Type = GeneralManager.GetTemporaryTable
          blnCopyGroup = True
        End If
      End If

      Call StandardUserDB.InsertUpdateUser(rObjStandardUser, GeneralManager.GetConnectionString, objMessage)
      If blnCopyGroup = True Then
        'Dim lstGroup As List(Of StandardUser) = New List(Of StandardUser)
        'Dim objGroup As StandardUser = Nothing
        'Dim objGroupInsert As StandardUser = Nothing
        'lstGroup = StandardUserManager.GetUserGroups(rObjStandardUser.System_Code, GeneralManager.GetTemporaryTable, rObjStandardUser.User_ID, objMessage, "")
        'For Each objGroup In lstGroup
        '  objGroup.Source_Table_Type = GeneralManager.GetTemporaryTable
        '  objMessage = StandardUserManager.DeleteUserGroup(objGroup)
        'Next
        'lstGroup = StandardUserManager.GetUserGroups(rObjStandardUser.System_Code, "", rObjStandardUser.User_ID, objMessage, "")
        'For Each objGroup In lstGroup
        '  objGroupInsert = StandardUserManager.GetUserGroup(rObjStandardUser.System_Code, "", rObjStandardUser.User_ID, objGroup.Group_Code, objMessage)
        '  objGroupInsert.Source_Table_Type = GeneralManager.GetTemporaryTable
        '  objGroupInsert.Action = "INSERT"
        '  objMessage = StandardUserManager.InsertUpdateUserGroup(objGroupInsert)
        'Next

        'Dim lstSection As List(Of StandardUser) = New List(Of StandardUser)
        'Dim objSection As StandardUser = Nothing
        'Dim objSectionInsert As StandardUser = Nothing
        'lstSection = StandardUserManager.GetUserSectionOwners(rObjStandardUser.System_Code, GeneralManager.GetTemporaryTable, rObjStandardUser.User_ID, objMessage, "")
        'For Each objSection In lstSection
        '  objSection.Source_Table_Type = GeneralManager.GetTemporaryTable
        '  objMessage = StandardUserManager.DeleteUserSectionOwner(objSection)
        'Next
        'lstSection = StandardUserManager.GetUserSectionOwners(rObjStandardUser.System_Code, "", rObjStandardUser.User_ID, objMessage, "")
        'For Each objSection In lstSection
        '  objSectionInsert = StandardUserManager.GetUserSectionOwner(rObjStandardUser.System_Code, "", rObjStandardUser.User_ID, objSection.Section_ID, objMessage)
        '  objSectionInsert.Source_Table_Type = GeneralManager.GetTemporaryTable
        '  objSectionInsert.Action = "INSERT"
        '  objMessage = StandardUserManager.InsertUpdateUserSectionOwner(objSectionInsert)
        'Next
      End If
      Dim strEmpID As String
      Dim strUserID As String
      Dim strApprovalForm As String

      Dim objSystemUserManager As BaseUserManager = BaseUserManager.GetInstance(objSystemAccess)
      Dim objSystemUser As BaseUser = objSystemUserManager.GetSystemUser(GeneralManager.GetTemporaryTable, rObjStandardUser.User_ID, objMessage)

      strEmpID = objSystemUser.Employee_ID
      strUserID = objSystemUser.User_ID
      strApprovalForm = objSystemUser.Approval_Form

      Dim objRequest As SystemAccess = Nothing
      'save approval form
      If strApprovalForm <> "" And rObjStandardUser.Action <> "INSERT" Then
        objRequest = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, strEmpID, "", "", objMessage)
        If objRequest IsNot Nothing Then
          objSystemAccess.OnBehalf_By = objRequest.OnBehalf_By
          ReportManager.SaveSystemApprovalForm(objSystemAccess, strApprovalForm, objRequest.Request_ID, strEmpID, strUserID)
        End If
      End If


      Dim strRequestID As String = ""
      objSystemAccess.User_ID = rObjStandardUser.User_ID
      objSystemAccess.Employee_ID = rObjStandardUser.Employee_ID

      If objMessage.MsgCode = "" Then

        If objStandardUserTemp IsNot Nothing Then
          objSystemAccess.Previous_Status = objStandardUserTemp.Approval_Status
        End If

        If rObjStandardUser.Action = "INSERT" And rObjStandardUser.Source_Table_Type = GeneralManager.GetTemporaryTable Then

          objSystemAccess.Request_Type = strApprovalRequest
          objSystemAccess.Requested_Effective_Date = IIf(rObjStandardUser.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjStandardUser.Effective_Date & " " & rObjStandardUser.Effective_Time)
          objSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval
          objSystemAccess.Request_Remarks = rObjStandardUser.Request_Remarks
          SystemAccessManager.InsertRequest(objSystemAccess)
          rObjStandardUser.Request_ID = objSystemAccess.Request_ID
        ElseIf rObjStandardUser.Action = "UPDATE" And rObjStandardUser.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          If rObjStandardUser.Request_ID = "" Then
            Dim objLastRequest As SystemAccess = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, rObjStandardUser.Employee_ID, objSystemAccess.Request_Type, "", objMessage)
            If objLastRequest IsNot Nothing Then
              objSystemAccess.OnBehalf_By = objLastRequest.OnBehalf_By
              rObjStandardUser.Request_ID = objLastRequest.Request_ID
            End If
          End If
          objSystemAccess.Request_ID = rObjStandardUser.Request_ID
          objSystemAccess.Request_By = objRequest.Request_By
          objSystemAccess.OnBehalf_By = objRequest.OnBehalf_By
          SystemAccessManager.VerifyUpdateRequester(objSystemAccess)

          objSystemAccess.Requested_Effective_Date = rObjStandardUser.Effective_Date & " " & rObjStandardUser.Effective_Time
          objSystemAccess.Request_Remarks = rObjStandardUser.Request_Remarks
          SystemAccessManager.UpdateRequestEffectiveDate(objSystemAccess)

          objSystemAccess.Status = GeneralManager.GetStatusActive
          objSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval
          SystemAccessManager.UpdateRequestStatus(objSystemAccess, "")
        End If

        '--- Requester is both TopMgmt & AppOwner
        If objSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingEffectiveDate Then
          ApprovalManager.TransferStandardUsers(objSystemAccess, "", objMessage)
        End If

        BaseUserManager.InsertUpdateRequestUser(rObjStandardUser)
      End If

      '--- release lock
      'If (rObjStandardUser.Action = "UPDATE") Then
      objLocking = New Locking()
      objLocking.Company_Code = GeneralManager.GetCurrentCompanyCode
      objLocking.Section_ID = rObjStandardUser.Section_ID
      objLocking.Record_ID = rObjStandardUser.User_ID
      Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      ' End If

      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    Catch exMsg As Exception
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function DeleteUser(ByVal rObjStandardUser As StandardUser, ByVal rMassDisabled As Boolean) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs user deletion.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing
    Dim objStandardUserTemp As StandardUser = Nothing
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
      objStandardUserTemp = GetUser(rObjStandardUser.System_Code, "", rObjStandardUser.User_ID, objMessage)
      objSystemAccess = SystemAccessManager.GetServer(rObjStandardUser.System_Code, objMessage)
      rObjStandardUser.Created_By = GeneralManager.GetCurrentUserID
      rObjStandardUser.Creation_Date = Format(Date.Now, GeneralManager.GetDateTimeFullFormatConfig)
      rObjStandardUser.LastUpdated_By = GeneralManager.GetCurrentUserID
      If objStandardUserTemp IsNot Nothing Then
        rObjStandardUser.Password = objStandardUserTemp.Password
        rObjStandardUser.Created_By = objStandardUserTemp.Created_By
        rObjStandardUser.Creation_Date = objStandardUserTemp.Creation_Date
      End If
      ''
      Call StandardUserDB.DeleteUser(rObjStandardUser, rMassDisabled, objMessage)

      If rObjStandardUser.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        Dim lstGroup As List(Of StandardUser) = New List(Of StandardUser)
        Dim objGroup As StandardUser = Nothing
        lstGroup = StandardUserManager.GetUserGroups(rObjStandardUser.System_Code, GeneralManager.GetTemporaryTable, rObjStandardUser.User_ID, objMessage, "")
        For Each objGroup In lstGroup
          objGroup.Source_Table_Type = GeneralManager.GetTemporaryTable
          objMessage = StandardUserManager.DeleteUserGroup(objGroup)
        Next

        Dim lstSection As List(Of StandardUser) = New List(Of StandardUser)
        Dim objSection As StandardUser = Nothing
        lstSection = StandardUserManager.GetUserSectionOwners(rObjStandardUser.System_Code, GeneralManager.GetTemporaryTable, rObjStandardUser.User_ID, objMessage, "")
        For Each objSection In lstSection
          objSection.Source_Table_Type = GeneralManager.GetTemporaryTable
          objMessage = StandardUserManager.DeleteUserSectionOwner(objSection)
        Next

        'ApprovalManager.DeleteApproval(rObjStandardUser.System_Code, rObjStandardUser.User_ID)

        Dim objLastRequest As SystemAccess = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, rObjStandardUser.Employee_ID, "", "", objMessage)
        objLastRequest.Previous_Status = objLastRequest.Request_Status
        objLastRequest.Request_Status = GeneralManager.GetRequestStatusCancelled
        SystemAccessManager.UpdateRequestStatus(objLastRequest, "", rMassDisabled)
      Else
        If objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval And rMassDisabled = False Then

          Dim objHistory As SystemAccess = New SystemAccess
          objHistory.Company_Code = rObjStandardUser.Company_Code
          objHistory.System_Code = rObjStandardUser.System_Code
          objHistory.User_ID_Value = rObjStandardUser.User_ID
          objHistory.Request_Type = GeneralManager.GetRequestDelete
          objHistory.Status_Value = rObjStandardUser.Status

          objMessage = SystemAccessManager.InsertHistory(objHistory, rObjStandardUser.Effective_Date, rObjStandardUser.Effective_Time)

        End If
        objSystemAccess.User_ID = rObjStandardUser.User_ID
        objSystemAccess.Employee_ID = rObjStandardUser.Employee_ID
        If rMassDisabled = True Then
          objSystemAccess.Request_Type = GeneralManager.GetRequestDisable
          objSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingEffectiveDate
        Else
          objSystemAccess.Request_Type = GeneralManager.GetRequestDelete
          objSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval
        End If
        objSystemAccess.Requested_Effective_Date = IIf(rObjStandardUser.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjStandardUser.Effective_Date & " " & rObjStandardUser.Effective_Time)

        objSystemAccess.Request_Remarks = rObjStandardUser.Request_Remarks
        SystemAccessManager.InsertRequest(objSystemAccess)
      End If


      '--- release lock
      objLocking = New Locking()
      objLocking.Company_Code = rObjStandardUser.Company_Code
      objLocking.Section_ID = rObjStandardUser.Section_ID
      objLocking.Record_ID = rObjStandardUser.User_ID
      Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      '--- end of releasing lock

      '--- clearning access-right cache
      'Call StandardUserManager.ClearAccessControlsFromSpecificUser(rObjStandardUser.System_Code, rObjStandardUser.User_ID, objMessage)

      Return objMessage

    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function DeleteUserWithoutApproval(ByVal rObjStandardUser As StandardUser, ByVal rMassDisabled As Boolean) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs user deletion.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing
    Dim objStandardUserTemp As StandardUser = Nothing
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
      objStandardUserTemp = GetUser(rObjStandardUser.System_Code, "", rObjStandardUser.User_ID, objMessage)
      objSystemAccess = SystemAccessManager.GetServer(rObjStandardUser.System_Code, objMessage)
      rObjStandardUser.Created_By = GeneralManager.GetCurrentUserID
      rObjStandardUser.Creation_Date = Format(Date.Now, GeneralManager.GetDateTimeFullFormatConfig)
      rObjStandardUser.LastUpdated_By = GeneralManager.GetCurrentUserID
      If objStandardUserTemp IsNot Nothing Then
        rObjStandardUser.Password = objStandardUserTemp.Password
        rObjStandardUser.Created_By = objStandardUserTemp.Created_By
        rObjStandardUser.Creation_Date = objStandardUserTemp.Creation_Date
      End If

      Call StandardUserDB.DeleteUser(rObjStandardUser, rMassDisabled, objMessage)

      If rObjStandardUser.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        Dim lstGroup As List(Of StandardUser) = New List(Of StandardUser)
        Dim objGroup As StandardUser = Nothing
        lstGroup = StandardUserManager.GetUserGroups(rObjStandardUser.System_Code, GeneralManager.GetTemporaryTable, rObjStandardUser.User_ID, objMessage, "")
        For Each objGroup In lstGroup
          objGroup.Source_Table_Type = GeneralManager.GetTemporaryTable
          objMessage = StandardUserManager.DeleteUserGroup(objGroup)
        Next

        Dim lstSection As List(Of StandardUser) = New List(Of StandardUser)
        Dim objSection As StandardUser = Nothing
        lstSection = StandardUserManager.GetUserSectionOwners(rObjStandardUser.System_Code, GeneralManager.GetTemporaryTable, rObjStandardUser.User_ID, objMessage, "")
        For Each objSection In lstSection
          objSection.Source_Table_Type = GeneralManager.GetTemporaryTable
          objMessage = StandardUserManager.DeleteUserSectionOwner(objSection)
        Next

        ApprovalManager.DeleteApproval(rObjStandardUser.System_Code, rObjStandardUser.User_ID)

        Dim objLastRequest As SystemAccess = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, rObjStandardUser.Employee_ID, "", "", objMessage)
        objLastRequest.Previous_Status = objLastRequest.Request_Status
        objLastRequest.Request_Status = GeneralManager.GetRequestStatusCancelled
        SystemAccessManager.UpdateRequestStatus(objLastRequest, "")
      Else

        Dim objHistory As SystemAccess = New SystemAccess
        objHistory.Company_Code = rObjStandardUser.Company_Code
        objHistory.System_Code = rObjStandardUser.System_Code
        objHistory.User_ID_Value = rObjStandardUser.User_ID
        objHistory.Request_Type = GeneralManager.GetRequestDelete
        objHistory.Status_Value = rObjStandardUser.Status

        objMessage = SystemAccessManager.InsertHistory(objHistory, rObjStandardUser.Effective_Date, rObjStandardUser.Effective_Time)


        objSystemAccess.Employee_ID = rObjStandardUser.Employee_ID
        If rMassDisabled = True Then
          objSystemAccess.Request_Type = GeneralManager.GetRequestDisable
        Else
          objSystemAccess.Request_Type = GeneralManager.GetRequestDelete
        End If
        objSystemAccess.Requested_Effective_Date = IIf(rObjStandardUser.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjStandardUser.Effective_Date & " " & rObjStandardUser.Effective_Time)
        objSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingEffectiveDate
        objSystemAccess.Request_Remarks = rObjStandardUser.Request_Remarks
        SystemAccessManager.InsertRequest(objSystemAccess)
      End If

      '--- release lock
      objLocking = New Locking()
      objLocking.Company_Code = rObjStandardUser.Company_Code
      objLocking.Section_ID = rObjStandardUser.Section_ID
      objLocking.Record_ID = rObjStandardUser.User_ID
      Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      '--- end of releasing lock

      '--- clearning access-right cache
      'Call StandardUserManager.ClearAccessControlsFromSpecificUser(rObjStandardUser.System_Code, rObjStandardUser.User_ID, objMessage)

      Return objMessage

    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function


  Public Shared Function ValidateUserLogin(ByVal rStrSystemCode As String, ByVal rStrUserID As String, ByVal rStrPassword As String, ByRef rObjMessage As MessageObject) As StandardUser

    '-----------------------------------------------------------------------------------------
    '---  1. This section perform user authentication.                                     ---
    '-----------------------------------------------------------------------------------------

    Dim objStandardUser As StandardUser = Nothing

    Try

      rObjMessage = New MessageObject()
      objStandardUser = StandardUserDB.IsUserActive(rStrSystemCode, rStrUserID, rObjMessage)

      If Not objStandardUser Is Nothing Then
        '--- Verify the hash
        If VerifyMd5Hash(rStrPassword, objStandardUser.Password) = True Then
          Return objStandardUser
        Else
          objStandardUser = Nothing
        End If
      End If

      Return objStandardUser

    Catch ex As Exception
      Return objStandardUser
      Throw
    End Try

  End Function

  Public Shared Sub ChangePassword(ByVal rStrPassword As String, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section change password.                                                 ---
    '-----------------------------------------------------------------------------------------

    Dim objStandardUser As StandardUser = Nothing

    Try

      rObjMessage = New MessageObject()

      '--- Update my password
      objStandardUser = New StandardUser()
      objStandardUser.User_ID = GeneralManager.GetCurrentUserID
      objStandardUser.Password = GetMd5Hash(rStrPassword)
      objStandardUser.LastUpdated_By = GeneralManager.GetCurrentUserID

      Call StandardUserDB.UpdateUserPassword(objStandardUser, rObjMessage, True)

    Catch ex As Exception
      Throw
    End Try

  End Sub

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
    Dim objStandardUser As StandardUser = Nothing
    Dim objSystemAccess As SystemAccess
    Try

      rObjMessage = New MessageObject()

      objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)
      objStandardUser = GetUser(rStrSystemCode, rStrSourceTableType, rStrUserID, rObjMessage)

      '--- Hash generated random password
      strPassword = GeneratePassword(intPasswordLength)

      '--- Update User password
      objStandardUser.Password = GetMd5Hash(strPassword)
      objStandardUser.LastUpdated_By = GeneralManager.GetCurrentUserID

      Call StandardUserDB.UpdateUserPassword(objStandardUser, rObjMessage, rBlnSendEmail)
      If rBlnSendEmail = True Then
        Dim objHistory As SystemAccess = New SystemAccess
        objHistory.Company_Code = GeneralManager.GetCurrentCompanyCode
        objHistory.System_Code = objStandardUser.System_Code
        objHistory.User_ID_Value = objStandardUser.User_ID
        objHistory.Request_Type = GeneralManager.GetRequestResetPassword
        objHistory.Status_Value = objStandardUser.Status

        rObjMessage = SystemAccessManager.InsertHistory(objHistory, "", "")

        '--- Email password to user
        '--- Get the from
        strEmailFrom = GeneralManager.GetEmailAddress
        '--- Get the recepient
        strEmailRecepient = objStandardUser.Email
        '--- Get the subject
        strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailResetPasswordSubjectApp")
        '--- Get the content of the Email template.
        strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailResetPasswordMessage")

        'Replace the following with actual values
        strEmailSubject = strEmailSubject.Replace("<App>", objStandardUser.System_Description)
        strEmailMessage = strEmailMessage.Replace("<UserID>", objStandardUser.User_ID)
        strEmailMessage = strEmailMessage.Replace("<UserName>", objStandardUser.User_Name)
        strEmailMessage = strEmailMessage.Replace("<Password>", strPassword)
        strEmailMessage = strEmailMessage.Replace("<domain>", objSystemAccess.Remark)

        GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", "", strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeResetUserPassword, objStandardUser.System_Description & "(" & objStandardUser.User_ID & ")")
        '--- end of Email password to user

      End If
      Return strPassword

    Catch ex As Exception
      Return strPassword
      Throw
    End Try

  End Function

  Public Shared Function UpdateUserStatus(ByVal rObjStandardUser As StandardUser) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section reset password.                                                  ---
    '-----------------------------------------------------------------------------------------

    Dim objMessage As MessageObject

    objMessage = New MessageObject()
    Try
      rObjStandardUser.Company_Code = GeneralManager.GetCurrentCompanyCode
      rObjStandardUser.LastUpdated_By = GeneralManager.GetCurrentUserID
      Call StandardUserDB.UpdateUserStatus(rObjStandardUser, objMessage)
      Dim objHistory As SystemAccess = New SystemAccess
      objHistory.Company_Code = rObjStandardUser.Company_Code
      objHistory.System_Code = rObjStandardUser.System_Code
      objHistory.User_ID_Value = rObjStandardUser.User_ID
      objHistory.Request_Type = GeneralManager.GetRequestModify
      objHistory.Status_Value = rObjStandardUser.Status

      objMessage = SystemAccessManager.InsertHistory(objHistory, rObjStandardUser.Effective_Date, rObjStandardUser.Effective_Time)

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

    dtsThis = StandardUserDB.GetUserListByReportingTo(rStrSystemCode, rStrRequesterID, objMessage)

    Return dtsThis

  End Function

  Public Shared Function GetCurrentCompanyCode(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds current user section.                                      ---
    '-----------------------------------------------------------------------------------------
    Dim strCurrentCompanyCode As String = ""
    Try

      rObjMessage = New MessageObject()
      strCurrentCompanyCode = StandardUserDB.GetCurrentCompanyCode(rStrSystemCode, rObjMessage)
      Return strCurrentCompanyCode

    Catch ex As Exception
      Return strCurrentCompanyCode
      Throw
    End Try

  End Function

  Public Shared Function TransferUser(ByVal rObjStandardUser As StandardUser) As MessageObject
    Dim objMessage As MessageObject = Nothing
    Dim i As Integer
    Dim objUser As StandardUser
    Try
      'Transfer StandardUser User
      Dim lstUserGroupTemp As List(Of StandardUser) = New List(Of StandardUser)
      Dim lstUserGroup As List(Of StandardUser) = New List(Of StandardUser)
      lstUserGroup = StandardUserManager.GetUserGroups(rObjStandardUser.System_Code, "", rObjStandardUser.User_ID, objMessage, "")
      lstUserGroupTemp = StandardUserManager.GetUserGroups(rObjStandardUser.System_Code, GeneralManager.GetTemporaryTable, rObjStandardUser.User_ID, objMessage, "")
      Dim objUserGroup As StandardUser

      For i = 0 To lstUserGroup.Count - 1
        objUserGroup = lstUserGroup(i)
        StandardUserDB.DeleteUserGroup(objUserGroup, objMessage)
      Next
      rObjStandardUser.Action = "UPDATE"
      objUser = StandardUserManager.GetUser(rObjStandardUser.System_Code, "", rObjStandardUser.User_ID, objMessage)
      If objUser Is Nothing Then
        rObjStandardUser.Action = "INSERT"
      Else
        If objUser.User_ID = "" Then
          rObjStandardUser.Action = "INSERT"
        End If
      End If
      '---set default pwd for UAM user
      Dim objSystemAccess As SystemAccess = SystemAccessManager.GetServer(rObjStandardUser.System_Code, objMessage)
      If objSystemAccess IsNot Nothing Then
        If GeneralManager.GetSystemLoginMode = GeneralManager.GetSystemLoginModeEMAIL And _
           objSystemAccess.Conn_DatabaseName.Contains("UserAccessManagement") And _
           rObjStandardUser.Action = "INSERT" Then
          rObjStandardUser.Password = "e10adc3949ba59abbe56e057f20f883e" '123456
        End If
      End If
      rObjStandardUser.Source_Table_Type = ""
      StandardUserDB.InsertUpdateUser(rObjStandardUser, GeneralManager.GetConnectionString, objMessage)
      For i = 0 To lstUserGroupTemp.Count - 1
        objUserGroup = lstUserGroupTemp(i)
        objUserGroup = StandardUserManager.GetUserGroup(rObjStandardUser.System_Code, GeneralManager.GetTemporaryTable, rObjStandardUser.User_ID, objUserGroup.Group_Code, objMessage)
        objUserGroup.Source_Table_Type = ""
        objUserGroup.Action = "INSERT"
        StandardUserDB.InsertUpdateUserGroup(objUserGroup, objMessage)
      Next
      rObjStandardUser.Source_Table_Type = GeneralManager.GetTemporaryTable
      StandardUserDB.DeleteUser(rObjStandardUser, False, objMessage)
      objMessage = ApprovalManager.DeleteApproval(rObjStandardUser.System_Code, rObjStandardUser.User_ID)
      Return objMessage
    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function



  Public Shared Function GetOptionalFieldStatus(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject) As StandardUser

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds user browse.                                               ---
    '-----------------------------------------------------------------------------------------

    Dim objResult As StandardUser = New StandardUser

    Try

      rObjMessage = New MessageObject()
      objResult = StandardUserDB.GetOptionalFieldStatus(rStrSystemCode, rObjMessage)

    Catch ex As Exception

    End Try

    Return objResult

  End Function

#End Region

#Region "User Group Public Methods"


  Public Shared Function GetUserGroups(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of StandardUser) 'ok

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds security user and group records.                           ---
    '-----------------------------------------------------------------------------------------

    Dim lstStandardUser As List(Of StandardUser) = New List(Of StandardUser)

    Try

      rObjMessage = New MessageObject()
      lstStandardUser = GetUserGroups(rStrSystemCode, rStrSourceTableType, rStrUserID, GeneralManager.GetConnectionString, rObjMessage, rStrSort)
      Return lstStandardUser

    Catch ex As Exception
      Return lstStandardUser
      Throw
    End Try

  End Function


  Public Shared Function GetUserGroups(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of StandardUser) 'ok

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds security user and group records.                           ---
    '-----------------------------------------------------------------------------------------

    Dim lstStandardUser As List(Of StandardUser) = New List(Of StandardUser)

    Try

      rObjMessage = New MessageObject()
      lstStandardUser = StandardUserDB.GetUserGroups(rStrSystemCode, rStrSourceTableType, StandardUserDB.GetCurrentCompanyCode(rStrSystemCode, rObjMessage), rStrUserID, rStrConnString, rObjMessage, rStrSort)
      Return lstStandardUser

    Catch ex As Exception
      Return lstStandardUser
      Throw
    End Try

  End Function

    Public Shared Function GetUserGroup(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByVal rStrGroupCode As String, ByRef rObjMessage As MessageObject) As StandardUser

        '-----------------------------------------------------------------------------------------
        '---  1. This section performs user deletion.                                          ---
        '-----------------------------------------------------------------------------------------

        Dim objStandardUser As StandardUser = Nothing

        Try

            objStandardUser = New StandardUser()
            objStandardUser = GetUserGroup(rStrSystemCode, rStrSourceTableType, rStrUserID, rStrGroupCode, GeneralManager.GetConnectionString, rObjMessage)

            Return objStandardUser
        Catch ex As Exception
            Return objStandardUser
            Throw
        End Try

    End Function


    Public Shared Function GetUserGroup(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByVal rStrGroupCode As String, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject) As StandardUser

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a user record.                                             ---
        '-----------------------------------------------------------------------------------------

        Dim objStandardUser As StandardUser = Nothing

        Try

            rObjMessage = New MessageObject()
            objStandardUser = StandardUserDB.GetUserGroup(rStrSystemCode, rStrSourceTableType, StandardUserDB.GetCurrentCompanyCode(rStrSystemCode, rObjMessage), rStrUserID, rStrGroupCode, rStrConnString, rObjMessage)

            If (objStandardUser Is Nothing) Then
                Return objStandardUser
            End If

            If (objStandardUser.Active_From <> "") Then
                objStandardUser.Active_From = Format(Convert.ToDateTime(objStandardUser.Active_From), GeneralManager.GetDateTimeEntryFormatConfig)
            End If
            If (objStandardUser.Active_Until <> "") Then
                objStandardUser.Active_Until = Format(Convert.ToDateTime(objStandardUser.Active_Until), GeneralManager.GetDateTimeEntryFormatConfig)
            End If
            Return objStandardUser

        Catch ex As Exception
            Return objStandardUser
            Throw
        End Try

    End Function

  Public Shared Function GetUserGroupCreationLastUpdated(ByVal rStrSystemCode As String, ByVal rStrUserID As String, ByVal rStrGroupCode As String, ByRef rObjMessage As MessageObject) As StandardUser

    '-----------------------------------------------------------------------------------------
    '---  1. This section gets user group audit information.                               ---
    '-----------------------------------------------------------------------------------------

    Dim objStandardUser As StandardUser = Nothing

    Try

      rObjMessage = New MessageObject()
      objStandardUser = StandardUserDB.GetUserGroupCreationLastUpdated(rStrSystemCode, StandardUserDB.GetCurrentCompanyCode(rStrSystemCode, rObjMessage), rStrUserID, rStrGroupCode, rObjMessage)
      objStandardUser.Creation_Date = Format(Convert.ToDateTime(objStandardUser.Creation_Date), GeneralManager.GetDateTimeReadOnlyFormatConfig)
      objStandardUser.LastUpdated_Date = Format(Convert.ToDateTime(objStandardUser.LastUpdated_Date), GeneralManager.GetDateTimeReadOnlyFormatConfig)
      Return objStandardUser

    Catch ex As Exception
      Return objStandardUser
      Throw
    End Try

  End Function

    Public Shared Function InsertUpdateUserGroup(ByVal rObjStandardUser As StandardUser) As MessageObject

        '-----------------------------------------------------------------------------------------
        '---  1. This section performs user deletion.                                          ---
        '-----------------------------------------------------------------------------------------

        Dim objMessage As MessageObject = Nothing

        Try

            objMessage = New MessageObject()
            objMessage = InsertUpdateUserGroup(rObjStandardUser, GeneralManager.GetConnectionString)

            Return objMessage
        Catch ex As Exception
            Return objMessage
            Throw
        End Try

    End Function


    Public Shared Function InsertUpdateUserGroup(ByVal rObjStandardUser As StandardUser, ByVal rStrConnString As String) As MessageObject

        '-----------------------------------------------------------------------------------------
        '---  1. This section performs user insertion/updating.                                ---
        '-----------------------------------------------------------------------------------------

        Dim objLocking As Locking = Nothing
        Dim objMessage As MessageObject = Nothing

        Try

            objMessage = New MessageObject()
            rObjStandardUser.User_ID = If(GeneralManager.GetIsUpperCaseCodeConfig, UCase(rObjStandardUser.User_ID), rObjStandardUser.User_ID)
            rObjStandardUser.Group_Code = If(GeneralManager.GetIsUpperCaseCodeConfig, UCase(rObjStandardUser.Group_Code), rObjStandardUser.Group_Code)
            If rObjStandardUser.Created_By = "" Then
                rObjStandardUser.Created_By = GeneralManager.GetCurrentUserID
                rObjStandardUser.Creation_Date = Format(Date.Now, GeneralManager.GetDateTimeFullFormatConfig)
            End If
            rObjStandardUser.LastUpdated_By = GeneralManager.GetCurrentUserID
            Dim objSystemAccess As SystemAccess
            Dim objStandardUserTemp As StandardUser
            objSystemAccess = SystemAccessManager.GetServer(rObjStandardUser.System_Code, rStrConnString, objMessage)

            'objStandardUserTemp = GetUser(rObjStandardUser.System_Code, GeneralManager.GetTemporaryTable, rObjStandardUser.User_ID, objMessage)
            'If objStandardUserTemp Is Nothing Then
            If rObjStandardUser.Source_Table_Type <> GeneralManager.GetTemporaryTable Then
                objStandardUserTemp = GetUser(rObjStandardUser.System_Code, "", rObjStandardUser.User_ID, objMessage, rStrConnString)
                objStandardUserTemp.Action = "UPDATE"
                'objMessage = InsertUpdateUser(objStandardUserTemp)
                If objMessage.MsgCode <> "" Then
                    Return objMessage
                End If
            End If
            rObjStandardUser.Source_Table_Type = GeneralManager.GetTemporaryTable

            If rObjStandardUser.Action = "INSERT" Then
                objStandardUserTemp = StandardUserManager.GetUserGroup(rObjStandardUser.System_Code, GeneralManager.GetTemporaryTable, rObjStandardUser.User_ID, rObjStandardUser.Group_Code, rStrConnString, objMessage)
                If objStandardUserTemp IsNot Nothing Then
                    If objStandardUserTemp.Group_Code <> "" Then
                        objMessage = New MessageObject
                        objMessage.MsgCode = "DuplicationRecordUserGroup"
                        objMessage.MsgType = "W"
                        Return objMessage
                    End If
                End If
            End If

            Call StandardUserDB.InsertUpdateUserGroup(rObjStandardUser, objMessage, rStrConnString)



            Dim strEmpID As String
            Dim strUserID As String
            Dim strApprovalForm As String

            Dim objSystemUserManager As BaseUserManager = BaseUserManager.GetInstance(objSystemAccess)
            Dim objSystemUser As BaseUser = objSystemUserManager.GetSystemUser(GeneralManager.GetTemporaryTable, rObjStandardUser.User_ID, objMessage, rStrConnString)
            If objSystemUser Is Nothing Then Return objMessage
            strEmpID = objSystemUser.Employee_ID
            strUserID = objSystemUser.User_ID
            strApprovalForm = objSystemUser.Approval_Form

            Dim objRequest As SystemAccess = Nothing
            'save approval form
            If strApprovalForm <> "" Then
                objRequest = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, strEmpID, "", "", rStrConnString, objMessage)
                If objRequest IsNot Nothing Then ReportManager.SaveSystemApprovalForm(objSystemAccess, strApprovalForm, objRequest.Request_ID, strEmpID, strUserID, rStrConnString)
            End If


            Return objMessage

        Catch ex As SqlException
            Return objMessage
            Throw
        End Try

    End Function

  Public Shared Function DeleteUserGroup(ByVal rObjStandardUser As StandardUser) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs user group deletion.                                    ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      objMessage = DeleteUserGroup(rObjStandardUser, GeneralManager.GetConnectionString)
      Return objMessage

    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function
  Public Shared Function DeleteUserGroup(ByVal rObjStandardUser As StandardUser, ByVal rStrConnString As String) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs user group deletion.                                    ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      Dim objSystemAccess As SystemAccess
      Dim objStandardUserTemp As StandardUser
      objSystemAccess = SystemAccessManager.GetServer(rObjStandardUser.System_Code, rStrConnString, objMessage)
      'If objSystemAccess.ApprovalCondition_Code <> GeneralManager.GetConditionNoApproval Then
      'objStandardUserTemp = GetUser(rObjStandardUser.System_Code, GeneralManager.GetTemporaryTable, rObjStandardUser.User_ID, objMessage)
      'If objStandardUserTemp Is Nothing Then
      If rObjStandardUser.Source_Table_Type <> GeneralManager.GetTemporaryTable Then
        objStandardUserTemp = GetUser(rObjStandardUser.System_Code, "", rObjStandardUser.User_ID, objMessage, rStrConnString)
        objMessage = InsertUpdateUser(objStandardUserTemp)
        If objMessage.MsgCode <> "" Then
          Return objMessage
        End If
      End If
      rObjStandardUser.Source_Table_Type = GeneralManager.GetTemporaryTable
      'End If

      Call StandardUserDB.DeleteUserGroup(rObjStandardUser, objMessage)

      Dim strEmpID As String
      Dim strUserID As String
      Dim strApprovalForm As String = ""

      Dim objSystemUserManager As BaseUserManager = BaseUserManager.GetInstance(objSystemAccess)
      Dim objSystemUser As BaseUser = objSystemUserManager.GetSystemUser(GeneralManager.GetTemporaryTable, rObjStandardUser.User_ID, objMessage)
      If objSystemUser Is Nothing Then Return objMessage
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

#Region "User Section Owner Public Methods"

  Public Shared Function GetCurrentUserSectionOwners(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByRef rObjMessage As MessageObject) As DataSet

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds current user section.                                      ---
    '-----------------------------------------------------------------------------------------

    Dim dtsThis As DataSet = Nothing

    Try

      rObjMessage = New MessageObject()
      dtsThis = StandardUserDB.GetCurrentUserSectionOwners(rStrSystemCode, rStrSourceTableType, StandardUserDB.GetCurrentCompanyCode(rStrSystemCode, rObjMessage), GeneralManager.GetCurrentUserID, rObjMessage)
      Return dtsThis

    Catch ex As Exception
      Return dtsThis
      Throw
    End Try

  End Function

  Public Shared Function GetUserSectionOwners(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of StandardUser) 'ok

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds security user and group records.                            ---
    '-----------------------------------------------------------------------------------------

    Dim lstStandardUser As List(Of StandardUser) = New List(Of StandardUser)

    Try

      rObjMessage = New MessageObject()
      lstStandardUser = StandardUserDB.GetUserSectionOwners(rStrSystemCode, rStrSourceTableType, StandardUserDB.GetCurrentCompanyCode(rStrSystemCode, rObjMessage), rStrUserID, rObjMessage, rStrSort)
      Return lstStandardUser

    Catch ex As Exception
      Return lstStandardUser
      Throw
    End Try

  End Function

  Public Shared Function GetUserSectionOwner(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByVal rStrSectionID As String, ByRef rObjMessage As MessageObject) As StandardUser

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a user record.                                              ---
    '-----------------------------------------------------------------------------------------

    Dim objStandardUser As StandardUser = Nothing

    Try

      rObjMessage = New MessageObject()
      objStandardUser = StandardUserDB.GetUserSectionOwner(rStrSystemCode, rStrSourceTableType, StandardUserDB.GetCurrentCompanyCode(rStrSystemCode, rObjMessage), rStrUserID, rStrSectionID, rObjMessage)

      If (objStandardUser.Active_From <> "") Then
        objStandardUser.Active_From = Format(Convert.ToDateTime(objStandardUser.Active_From), GeneralManager.GetDateTimeEntryFormatConfig)
      End If
      If (objStandardUser.Active_Until <> "") Then
        objStandardUser.Active_Until = Format(Convert.ToDateTime(objStandardUser.Active_Until), GeneralManager.GetDateTimeEntryFormatConfig)
      End If
      Return objStandardUser

    Catch ex As Exception
      Return objStandardUser
      Throw
    End Try

  End Function

  Public Shared Function GetUserSectionOwnerCreationLastUpdated(ByVal rStrSystemCode As String, ByVal rStrUserID As String, ByVal rStrSectionID As String, ByRef rObjMessage As MessageObject) As StandardUser

    '-----------------------------------------------------------------------------------------
    '---  1. This section gets user section owner audit information.                         ---
    '-----------------------------------------------------------------------------------------

    Dim objStandardUser As StandardUser = Nothing

    Try
      rObjMessage = New MessageObject()
      objStandardUser = StandardUserDB.GetUserSectionOwnerCreationLastUpdated(rStrSystemCode, StandardUserDB.GetCurrentCompanyCode(rStrSystemCode, rObjMessage), rStrUserID, rStrSectionID, rObjMessage)
      objStandardUser.Creation_Date = Format(Convert.ToDateTime(objStandardUser.Creation_Date), GeneralManager.GetDateTimeReadOnlyFormatConfig)
      objStandardUser.LastUpdated_Date = Format(Convert.ToDateTime(objStandardUser.LastUpdated_Date), GeneralManager.GetDateTimeReadOnlyFormatConfig)
      Return objStandardUser
    Catch ex As Exception
      Return objStandardUser
      Throw
    End Try

  End Function

  Public Shared Function InsertUpdateUserSectionOwner(ByVal rObjStandardUser As StandardUser) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs user insertion/updating.                                ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      rObjStandardUser.User_ID = If(GeneralManager.GetIsUpperCaseCodeConfig, UCase(rObjStandardUser.User_ID), rObjStandardUser.User_ID)
      rObjStandardUser.Section_ID = If(GeneralManager.GetIsUpperCaseCodeConfig, UCase(rObjStandardUser.Section_ID), rObjStandardUser.Section_ID)
      If rObjStandardUser.Created_By = "" Then
        rObjStandardUser.Created_By = GeneralManager.GetCurrentUserID
        rObjStandardUser.Creation_Date = Format(Date.Now, GeneralManager.GetDateTimeFullFormatConfig)
      End If
      rObjStandardUser.LastUpdated_By = GeneralManager.GetCurrentUserID
      Dim objSystemAccess As SystemAccess
      Dim objStandardUserTemp As StandardUser
      objSystemAccess = SystemAccessManager.GetServer(rObjStandardUser.System_Code, objMessage)
      'If objSystemAccess.ApprovalCondition_Code <> GeneralManager.GetConditionNoApproval Then

      objStandardUserTemp = GetUser(rObjStandardUser.System_Code, GeneralManager.GetTemporaryTable, rObjStandardUser.User_ID, objMessage)
      If objStandardUserTemp Is Nothing Then
        objStandardUserTemp = GetUser(rObjStandardUser.System_Code, "", rObjStandardUser.User_ID, objMessage)
        objStandardUserTemp.Action = "UPDATE"
        objMessage = InsertUpdateUser(objStandardUserTemp)
        If objMessage.MsgCode <> "" Then
          Return objMessage
        End If
      End If
      rObjStandardUser.Source_Table_Type = GeneralManager.GetTemporaryTable
      'End If
      Call StandardUserDB.InsertUpdateUserSectionOwner(rObjStandardUser, objMessage)

      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function DeleteUserSectionOwner(ByVal rObjStandardUser As StandardUser) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs user section owner deletion.                            ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      Dim objSystemAccess As SystemAccess
      Dim objStandardUserTemp As StandardUser
      objSystemAccess = SystemAccessManager.GetServer(rObjStandardUser.System_Code, objMessage)
      If objSystemAccess.ApprovalCondition_Code <> GeneralManager.GetConditionNoApproval Then
        'If rObjStandardUser.Source_Table_Type <> GeneralManager.GetTemporaryTable Then
        '  Dim objApproval As Approval = Nothing
        '  objApproval = ApprovalManager.GetApprovalStatus(rObjStandardUser.System_Code, rObjStandardUser.User_ID, objMessage)
        '  If objApproval.User_ID <> "" Then
        '    If objApproval.Request_Type = GeneralManager.GetRequestDelete Or objApproval.Status <> GeneralManager.GetApprovalStatusInactive Then
        '      objMessage.MsgCode = "DuplicationRecordApproval"
        '      objMessage.MsgType = "W"
        '      Return objMessage
        '    End If
        '  End If
        'End If
        objStandardUserTemp = GetUser(rObjStandardUser.System_Code, GeneralManager.GetTemporaryTable, rObjStandardUser.User_ID, objMessage)
        If objStandardUserTemp Is Nothing Then
          objStandardUserTemp = GetUser(rObjStandardUser.System_Code, "", rObjStandardUser.User_ID, objMessage)
          objMessage = InsertUpdateUser(objStandardUserTemp)
          If objMessage.MsgCode <> "" Then
            Return objMessage
          End If
        End If
        rObjStandardUser.Source_Table_Type = GeneralManager.GetTemporaryTable
      End If
      Call StandardUserDB.DeleteUserSectionOwner(rObjStandardUser, objMessage)

      Return objMessage

    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

#End Region

#Region "Access Control Public Methods"

  Public Shared Sub CheckSecurity()

    '-----------------------------------------------------------------------------------------
    '---  1. This section checks security.                                                 ---
    '---  2. Please take note that this may be modified in the future.                     ---
    '-----------------------------------------------------------------------------------------

    If (HttpContext.Current.Session("gSessionLogin") Is Nothing) Then
      GeneralManager.RedirectToLoginPage()
    ElseIf (HttpContext.Current.Session("gSessionLogin").Login <> "Y") Then
      GeneralManager.RedirectToLoginPage()
    End If

  End Sub

  Public Shared Function GetIsRestrictedAccess(ByVal rStrSystemCode As String, ByVal rStrObjectID As String, ByVal rBlnReturn As Boolean) As Boolean

    '-----------------------------------------------------------------------------------------
    '---  1. This section checks whether or not a user is restricted to access             ---
    '---     specific function (e.g. page, button, field, etc).                            ---
    '---  2. Please note that this is RESTRICTED ACCESS. If the access is restricted,      ---
    '---     the function will return TRUE otherwise FALSE                                 ---
    '---  3. When rBlnReturn is TRUE, then there will be a return in Boolean otherwise     ---
    '---  4. When rBlnReturn is FALSE, then there will be a page redirection if the user   ---
    '---     has no access                                                                 ---
    '---  5. rStrObjectID = btnSaveMaster, btnSaveNewMaster                                ---
    '---     rBlnReturn = True, False                                                      ---
    '---  6. When the access-right is for global use, please empty the rStrScreenID        ---
    '-----------------------------------------------------------------------------------------

    Dim objMessage As MessageObject = Nothing
    objMessage = New MessageObject()

    Dim blnCanAccess As Boolean = StandardUserManager.GetAccessControl(rStrSystemCode, rStrObjectID, objMessage)

    If (Not rBlnReturn) Then '--- Expecting no return value
      If (blnCanAccess = False) Then
        GeneralManager.RedirectToErrorPage()
      End If
    End If

    If (blnCanAccess = False) Then
      Return True
    Else
      Return False
    End If

  End Function

  Public Shared Function GetAccessControls(ByVal rStrSystemCode As String, ByVal rStrObjectDesc As String, ByVal rStrUserGroupType As String, ByVal rStrUserGroupID As String, ByVal rStrUserGroupName As String, ByVal rStrAccessValue As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of StandardUser)
    '-----------------------------------------------------------------------------------------
    '---  1. This section binds User Access Level browse                                   ---
    '-----------------------------------------------------------------------------------------

    Dim lstStandardUser As List(Of StandardUser) = New List(Of StandardUser)
    Try
      rObjMessage = New MessageObject()
      lstStandardUser = StandardUserDB.GetAccessControls(rStrSystemCode, StandardUserDB.GetCurrentCompanyCode(rStrSystemCode, rObjMessage), rStrObjectDesc, rStrUserGroupType, rStrUserGroupID, rStrUserGroupName, rStrAccessValue, rObjMessage, rStrSort)
      Return lstStandardUser
    Catch ex As Exception
      Return lstStandardUser
      Throw
    End Try

  End Function

  Public Shared Function IsAccessControlExist(ByVal rObjStandardUser As StandardUser) As Boolean
    '-----------------------------------------------------------------------------------------
    '---  1. This section check whether Access Control already exists                      ---
    '-----------------------------------------------------------------------------------------

    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      'Return true if exist, false if not exist
      Return StandardUserDB.IsAccessControlExist(rObjStandardUser, objMessage)

    Catch ex As Exception
      GeneralManager.RedirectToErrorPage()
    End Try

    Return False
  End Function

  Public Shared Function InsertUpdateAccessControl(ByVal rObjStandardUser As StandardUser) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs access control insertion/updating.                      ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      rObjStandardUser.Created_By = GeneralManager.GetCurrentUserID
      rObjStandardUser.LastUpdated_By = GeneralManager.GetCurrentUserID
      Call StandardUserDB.InsertUpdateAccessControl(rObjStandardUser, objMessage)

      CacheManager.RemoveCache(StandardUserManager.CacheSettingOtherUserSecurity(rObjStandardUser.Object_ID, rObjStandardUser.UserGroup_ID, rObjStandardUser.System_Code))

      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function DeleteAccessControl(ByVal rObjStandardUser As StandardUser) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs access control deletion.                                ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      Call StandardUserDB.DeleteAccessControl(rObjStandardUser, objMessage)
      CacheManager.RemoveCache(StandardUserManager.CacheSettingOtherUserSecurity(rObjStandardUser.Object_ID, rObjStandardUser.UserGroup_ID, rObjStandardUser.System_Code))
      Return objMessage

    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function DeleteUserAccessControl(ByVal rObjStandardUser As StandardUser) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs access control deletion.                                ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      Call StandardUserDB.DeleteUserAccessControl(rObjStandardUser, objMessage)
      CacheManager.RemoveCache(StandardUserManager.CacheSettingOtherUserSecurity(rObjStandardUser.Object_ID, rObjStandardUser.UserGroup_ID, rObjStandardUser.System_Code))
      Return objMessage

    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function


  Public Shared Function GetUserOrGroup(ByVal rStrSystemCode As String, ByVal rStrUserGroupType As String, _
        ByVal rStrUserGroupID As String, ByVal rStrUserGroupName As String, ByVal rStrStatus As String, _
        ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of StandardUser)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds user browse.                                                ---
    '-----------------------------------------------------------------------------------------

    Dim lstUser As List(Of StandardUser) = New List(Of StandardUser)

    Try

      rObjMessage = New MessageObject()
      lstUser = StandardUserDB.GetUserOrGroup(rStrSystemCode, StandardUserDB.GetCurrentCompanyCode(rStrSystemCode, rObjMessage), rStrUserGroupType, rStrUserGroupID, rStrUserGroupName, rStrStatus, rObjMessage, rStrSort)
      Return lstUser

    Catch ex As Exception
      Return lstUser
      Throw
    End Try

  End Function

  Public Shared Sub ClearAccessControlsFromSpecificUser(ByVal rStrSystemCode As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject)
    '-----------------------------------------------------------------------------------------
    '---  1. This section binds User Access Level browse                                   ---
    '-----------------------------------------------------------------------------------------

    Dim lstStandardUser As List(Of StandardUser) = New List(Of StandardUser)
    Dim strObjectDesc As String = ""
    Dim strUserGroupID As String = ""
    Dim strUserGroupType As String = ""
    Dim strUserGroupName As String = ""
    Dim strAccessValue As String = ""
    Dim strSort As String = ""

    Dim lngLoop As Long

    Try

      rObjMessage = New MessageObject()
      lstStandardUser = StandardUserDB.GetAccessControls(rStrSystemCode, StandardUserDB.GetCurrentCompanyCode(rStrSystemCode, rObjMessage), strObjectDesc, strUserGroupType, strUserGroupID, strUserGroupName, strAccessValue, rObjMessage, strSort)

      For lngLoop = 0 To lstStandardUser.Count - 1
        CacheManager.RemoveCache(StandardUserManager.CacheSettingOtherUserSecurity(lstStandardUser.Item(lngLoop).Object_ID, rStrUserID, rStrSystemCode))
      Next

    Catch ex As Exception
      Throw
    End Try

  End Sub

  Public Shared Function GetMasterList(ByVal rStrSystemCode As String, ByVal rStrSourceTable As String) As DataSet

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master list.                                               ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------


    Dim strCacheList As String = StandardUserManager.CacheSettingMaster(MasterManager.GetMasterObjectProperty(rStrSourceTable).Section_ID, rStrSystemCode)

    Dim objMessage As MessageObject = Nothing
    Dim dtsThis As DataSet = Nothing

    objMessage = New MessageObject()

    If CacheManager.HasKey(strCacheList) Then
      Return CType(CacheManager.GetCache(strCacheList), DataSet)
    Else
      dtsThis = StandardUserDB.GetMasterList(rStrSystemCode, StandardUserDB.GetCurrentCompanyCode(rStrSystemCode, objMessage), rStrSourceTable, objMessage)
      CacheManager.AddCache(strCacheList, dtsThis, GeneralManager.GetDropDownTimeSpanMinuteConfig)
      Return dtsThis
    End If

  End Function

  Public Shared Function GetSYS_AccessControlList(ByVal rStrSystemCode As String, ByVal rStrObjectDesc As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As DataSet

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds SYS_AccessControl List.                                    ---
    '-----------------------------------------------------------------------------------------

    Dim dtsThis As DataSet = Nothing

    Try

      dtsThis = StandardUserDB.GetSYS_AccessControlList(rStrSystemCode, StandardUserDB.GetCurrentCompanyCode(rStrSystemCode, rObjMessage), rStrObjectDesc, rObjMessage, rStrSort)

    Catch ex As Exception
      Throw
    End Try

    Return dtsThis

  End Function

  Public Shared Function GetMasterUserGroups(ByVal rStrSystemCode As String, ByVal rStrCode As String, ByVal rStrDescription As String, ByVal rStrStatus As String, ByVal rStrSourceTable As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of StandardUser)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master browse.                                             ---
    '-----------------------------------------------------------------------------------------

    Dim lstMaster As List(Of StandardUser) = New List(Of StandardUser)

    Try

      rObjMessage = New MessageObject()
      lstMaster = StandardUserDB.GetMasterUserGroups(rStrSystemCode, StandardUserDB.GetCurrentCompanyCode(rStrSystemCode, rObjMessage), rStrCode, rStrDescription, rStrStatus, rStrSourceTable, rObjMessage, rStrSort)
      Return lstMaster

    Catch ex As Exception
      Return lstMaster
      Throw
    End Try

  End Function

  Public Shared Function GetSYS_UserHeadStatus(ByVal rStrSystemCode As String, ByVal rStrCode As String, ByRef rObjMessage As MessageObject) As StandardUser

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a master record.                                           ---
    '-----------------------------------------------------------------------------------------

    Dim objMaster As StandardUser = Nothing

    Try

      rObjMessage = New MessageObject()
      objMaster = StandardUserDB.GetSYS_UserHeadStatus(rStrSystemCode, GeneralManager.GetCurrentCompanyCode, rStrCode, rObjMessage)
      Return objMaster

    Catch ex As Exception
      Return objMaster
      Throw
    End Try

  End Function

  Public Shared Function GetMasterUserGroup(ByVal rStrSystemCode As String, ByVal rStrCode As String, ByVal rStrSourceTable As String, ByRef rObjMessage As MessageObject) As StandardUser

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a master record.                                           ---
    '-----------------------------------------------------------------------------------------

    Dim objMaster As StandardUser = Nothing

    Try

      rObjMessage = New MessageObject()
      objMaster = StandardUserDB.GetMasterUserGroup(rStrSystemCode, StandardUserDB.GetCurrentCompanyCode(rStrSystemCode, rObjMessage), rStrCode, rStrSourceTable, rObjMessage)
      Return objMaster

    Catch ex As Exception
      Return objMaster
      Throw
    End Try

  End Function

  Public Shared Function InsertUpdateMasterUserGroup(ByVal rObjMaster As StandardUser) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs master insertion/updating.                              ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      rObjMaster.Group_Code = If(GeneralManager.GetIsUpperCaseCodeConfig, UCase(rObjMaster.Group_Code), rObjMaster.Group_Code)
      rObjMaster.Created_By = GeneralManager.GetCurrentUserID
      rObjMaster.LastUpdated_By = GeneralManager.GetCurrentUserID

      Call StandardUserDB.InsertUpdateMasterUserGroup(rObjMaster, objMessage)

      '--- release lock
      If (rObjMaster.Action = "UPDATE") Then
        objLocking = New Locking()
        objLocking.Company_Code = rObjMaster.Company_Code
        objLocking.Section_ID = rObjMaster.Section_ID
        objLocking.Record_ID = rObjMaster.Group_Code
        Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      End If
      '--- end of releasing lock

      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function DeleteMasterUserGroup(ByVal rStrSystemCode As String, ByVal rObjMaster As StandardUser) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs master deletion.                                        ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      Call StandardUserDB.DeleteMasterUserGroup(rStrSystemCode, rObjMaster, objMessage)
      '--- release lock
      objLocking = New Locking()
      objLocking.Company_Code = rObjMaster.Company_Code
      objLocking.Section_ID = rObjMaster.Section_ID
      objLocking.Record_ID = rObjMaster.Group_Code
      Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      '--- end of releasing lock

      Return objMessage

    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

#End Region

End Class
