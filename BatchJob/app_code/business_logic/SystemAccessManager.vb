Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Data.SqlClient.SqlTransaction

Public Class SystemAccessManager

#Region "Constructors"

  Private Sub New()
  End Sub

#End Region

#Region "Public Methods (Server)"

  Public Shared Function GetServers(ByVal rStrSystemDescription As String, ByVal rStrConnDatabaseName As String, ByVal rStrConnServerName As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of SystemAccess)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Server browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim lstSystemAccess As List(Of SystemAccess) = New List(Of SystemAccess)

    Try

      rObjMessage = New MessageObject()
      lstSystemAccess = SystemAccessDB.GetServers(GeneralManager.GetCurrentCompanyCode, rStrSystemDescription, rStrConnDatabaseName, rStrConnServerName, rStrStatus, rObjMessage, rStrSort)
      Return lstSystemAccess

    Catch ex As Exception
      Return lstSystemAccess
      Throw
    End Try

  End Function

  Public Shared Function TestDatabaseConnection(ByVal rObjSystemAccess As SystemAccess) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Server browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim strResult As String = String.Empty

    Try

      strResult = SystemAccessDB.GetDatabaseConnectionStatus(rObjSystemAccess)
      Return strResult

    Catch ex As Exception
      Return strResult
      Throw
    End Try

  End Function

  Public Shared Function TestUserConnection(ByVal rStrUserId As String, ByVal rObjSystemAccess As SystemAccess) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Server browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim strResult As String = String.Empty

    Try

      strResult = SystemAccessDB.GetUserConnectionStatus(rStrUserId, rObjSystemAccess)
      Return strResult

    Catch ex As Exception
      Return strResult
      Throw
    End Try

  End Function

  Public Shared Function GetServerConnectionString(ByVal rStrDBServer As String, ByVal rStrDBDatabase As String, ByVal rStrDBUserID As String, ByVal rStrDBPassword As String) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Server browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim strResult As String = String.Empty

    Try

      strResult = SystemAccessDB.GetServerConnectionString(rStrDBServer, rStrDBDatabase, rStrDBUserID, rStrDBPassword)
      Return strResult

    Catch ex As Exception
      Return strResult
      Throw
    End Try

  End Function

  Public Shared Function GetUserLoginExists(ByVal rStrUserId As String, ByVal rStrPseudoID As String, ByVal rObjSystemAccess As SystemAccess) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Server browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim strResult As String = String.Empty

    Try

      strResult = SystemAccessDB.GetUserLoginExists(rStrUserId, rStrPseudoID, rObjSystemAccess)
      Return strResult

    Catch ex As Exception
      Return strResult
      Throw
    End Try

  End Function

  Public Shared Function GetServer(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject) As SystemAccess

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a Server record.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objSystemAccess As SystemAccess = Nothing

    Try

      rObjMessage = New MessageObject()
      objSystemAccess = SystemAccessDB.GetServer(GeneralManager.GetCurrentCompanyCode, rStrSystemCode, rObjMessage)
      Return objSystemAccess

    Catch ex As Exception
      Return objSystemAccess
      Throw
    End Try

  End Function

  Public Shared Function InsertUpdateServer(ByVal rObjSystemAccess As SystemAccess) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Server insertion/updating.                             ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing
    Dim objUser As User = Nothing
    Try

      objMessage = New MessageObject()
      rObjSystemAccess.Created_By = GeneralManager.GetCurrentUserID
      objUser = UserManager.GetUser(rObjSystemAccess.Created_By, objMessage)
      rObjSystemAccess.Created_ByName = objUser.User_Name
      rObjSystemAccess.LastUpdated_By = GeneralManager.GetCurrentUserID
      objUser = UserManager.GetUser(rObjSystemAccess.LastUpdated_By, objMessage)
      rObjSystemAccess.LastUpdated_ByName = objUser.User_Name
      Call SystemAccessDB.InsertUpdateServer(rObjSystemAccess, objMessage)

      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function DeleteServer(ByVal rObjSystemAccess As SystemAccess) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Server deletion.                                       ---
    '-----------------------------------------------------------------------------------------

    Dim objMessage As MessageObject = Nothing
    Try
      objMessage = New MessageObject()
      rObjSystemAccess.Company_Code = GeneralManager.GetCurrentCompanyCode
      Call SystemAccessDB.DeleteServer(rObjSystemAccess, objMessage)

      Return objMessage
    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function GetDefaultSystemByType(ByVal rStrOrgStructCode As String, ByVal rStrNavigateURL As String, ByRef rObjMessage As MessageObject) As List(Of String)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a Server record.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim lstRCSSystemCode As List(Of String) = New List(Of String)
    Try

      rObjMessage = New MessageObject()
      lstRCSSystemCode = SystemAccessDB.GetDefaultSystemByType(GeneralManager.GetCurrentCompanyCode, rStrOrgStructCode, rStrNavigateURL, rObjMessage)
    Catch ex As Exception
      Throw
    End Try
    Return lstRCSSystemCode
  End Function

  Public Shared Function GetPasswordEncryption(ByVal rStrIn As String, ByVal rStrKey As String) As String
    Try
      Dim desCrypto As New System.Security.Cryptography.TripleDESCryptoServiceProvider
      Dim md5Hash As New System.Security.Cryptography.MD5CryptoServiceProvider

      ' scramble the key
      rStrKey = GetEncryptionKey(rStrKey)
      ' Compute the MD5 hash.
      desCrypto.Key = md5Hash.ComputeHash(System.Text.ASCIIEncoding.ASCII.GetBytes(rStrKey))
      ' Set the cipher mode.
      desCrypto.Mode = System.Security.Cryptography.CipherMode.ECB
      ' Create the encryptor.
      Dim desEncrypt As System.Security.Cryptography.ICryptoTransform = desCrypto.CreateEncryptor()
      ' Get a byte array of the string.
      Dim byteBuffer As Byte() = System.Text.ASCIIEncoding.ASCII.GetBytes(rStrIn)
      ' Transform and return the string.
      Return Convert.ToBase64String(desEncrypt.TransformFinalBlock(byteBuffer, 0, byteBuffer.Length))
    Catch ex As Exception
      Return rStrIn
    End Try

  End Function

  Public Shared Function GetPasswordDecryption(ByVal rStrOut As String, ByVal rStrKey As String) As String
    Try
      Dim desCrypto As New System.Security.Cryptography.TripleDESCryptoServiceProvider
      Dim md5Hash As New System.Security.Cryptography.MD5CryptoServiceProvider

      ' scramble the key
      rStrKey = GetEncryptionKey(rStrKey)
      ' Compute the MD5 hash.
      desCrypto.Key = md5Hash.ComputeHash(System.Text.ASCIIEncoding.ASCII.GetBytes(rStrKey))
      ' Set the cipher mode.
      desCrypto.Mode = System.Security.Cryptography.CipherMode.ECB
      ' Create the decryptor.
      Dim desDecrypt As System.Security.Cryptography.ICryptoTransform = desCrypto.CreateDecryptor()
      Dim byteBuffer As Byte() = Convert.FromBase64String(rStrOut)
      ' Transform and return the string.
      Return System.Text.ASCIIEncoding.ASCII.GetString(desDecrypt.TransformFinalBlock(byteBuffer, 0, byteBuffer.Length))
    Catch ex As Exception
      Return rStrOut
    End Try
  End Function

  Private Shared Function GetEncryptionKey(ByVal rStrKey As String) As String
    Dim sbKey As New System.Text.StringBuilder
    Dim intPtr As Integer
    For intPtr = 1 To rStrKey.Length
      Dim intIn As Integer = rStrKey.Length - intPtr + 1
      sbKey.Append(Mid(rStrKey, intIn, 1))
    Next
    Dim strResult As String = sbKey.ToString
    Return sbKey.ToString
  End Function

  Public Shared Function GetServersStatus() As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Server browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim lstSystemAccess As List(Of SystemAccess) = New List(Of SystemAccess)
    Dim objMessage As New MessageObject()
    Dim objSystemAccess As SystemAccess
    Dim i As Integer = 0
    Dim strResult As String = ""
    Try

      objMessage = New MessageObject()
      lstSystemAccess = SystemAccessDB.GetServers(GeneralManager.GetCurrentCompanyCode, "", "", "", "", objMessage, "")


      For i = 0 To lstSystemAccess.Count - 1
        objSystemAccess = lstSystemAccess(i)
        If objSystemAccess.Status = GeneralManager.GetStatusActive Then
          strResult = SystemAccessDB.GetDatabaseConnectionStatus(objSystemAccess)
          If strResult = My.Resources.Caption_Failed Then
            Return My.Resources.Message_FailedServer
          End If
        End If
      Next
      Return ""
    Catch ex As Exception
      Return ""
      Throw
    End Try

  End Function

  Public Shared Function GetSystemObjectProperty() As User

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs configuration/setting of user property.                 ---
    '-----------------------------------------------------------------------------------------

    Dim objUser As User = Nothing

    objUser = New User
    objUser.Section_ID = "MASTERSYSTEM"

    Return objUser

  End Function

#End Region

#Region "Public Methods (System Access)"

  Public Shared Function GetSystemUsers(ByVal rStrSearchType As String, ByVal rStrSystemDescription As String, _
                                          ByVal rStrSystemCompanyName As String, ByVal rStrEmployeeID As String, _
                                          ByVal rStrEmployeeName As String, ByVal rStrOrgStructDeptCode As String, _
                                          ByVal rStrSourceTable As String, ByRef rObjMessage As MessageObject, _
                                          ByVal rStrSort As String) As List(Of SystemAccess)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Server browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim lstHistory As List(Of SystemAccess) = New List(Of SystemAccess)

    Try

      rObjMessage = New MessageObject()
      lstHistory = SystemAccessDB.GetSystemUsers(GeneralManager.GetCurrentCompanyCode, rStrSearchType, rStrSystemDescription, rStrSystemCompanyName, rStrEmployeeID, rStrEmployeeName, rStrOrgStructDeptCode, rStrSourceTable, rObjMessage, rStrSort)
      Return lstHistory

    Catch ex As Exception
      Return lstHistory
      Throw
    End Try

  End Function

  Public Shared Function GetSystemAccessS(ByVal rStrUserID As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of SystemAccess)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Server browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim lstHistory As List(Of SystemAccess) = New List(Of SystemAccess)

    Try

      rObjMessage = New MessageObject()
      lstHistory = SystemAccessDB.GetSystemAccessS(GeneralManager.GetCurrentCompanyCode, rStrUserID, rObjMessage, rStrSort)
      Return lstHistory

    Catch ex As Exception
      Return lstHistory
      Throw
    End Try

  End Function

  Public Shared Function GetRemovingSystems(ByVal rStrOrgStructCode As String, ByVal rStrUserID As String, ByVal rStrCurrentDeptCode As String, ByVal rStrNewDeptCode As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of String)

    '------------------------------------------------------------------------------------------------------------------------------
    '---  1. This section returns the removing list of system access after comparing with the default system of new department. ---                                            ---
    '-------------------------------------------------------------------------------------------------------------------------------

    Dim lstSystemAccess As List(Of String) = New List(Of String)

    Try

      rObjMessage = New MessageObject()
      lstSystemAccess = SystemAccessDB.GetRemovingSystems(GeneralManager.GetCurrentCompanyCode, rStrOrgStructCode, rStrUserID, rStrCurrentDeptCode, rStrNewDeptCode, rObjMessage)

    Catch ex As Exception

      Throw
    End Try
    Return lstSystemAccess
  End Function

  Public Shared Function GetDefaultSystemsByDepartment(ByVal rStrOrgStructCode As String, ByVal rStrDeptCode As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of String)

    '------------------------------------------------------------------------------------------------------------------------------
    '---  1. This section returns the removing list of system access after comparing with the default system of new department. ---                                            ---
    '-------------------------------------------------------------------------------------------------------------------------------

    Dim lstSystemAccess As List(Of String) = New List(Of String)

    Try

      rObjMessage = New MessageObject()
      lstSystemAccess = SystemAccessDB.GetDefaultSystemsByDepartment(GeneralManager.GetCurrentCompanyCode, rStrOrgStructCode, rStrDeptCode, rObjMessage)

    Catch ex As Exception

      Throw
    End Try
    Return lstSystemAccess
  End Function

  Public Shared Function UpdateSystemAccess(ByVal rObjSystemAccess As SystemAccess, ByVal rStrEffectiveDate As String, ByVal rStrEffectiveTime As String) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs update system access.                                   ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing
    Dim objUser As User = Nothing
    Try

      objMessage = New MessageObject()
      rObjSystemAccess.Created_By = GeneralManager.GetCurrentUserID
      objUser = UserManager.GetUser(rObjSystemAccess.Created_By, objMessage)
      rObjSystemAccess.Created_ByName = objUser.User_Name

      Call SystemAccessDB.UpdateSystemAccess(rObjSystemAccess, rStrEffectiveDate, rStrEffectiveTime, objMessage)

      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function DeleteSystemAccess(ByVal rObjSystemAccess As SystemAccess) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Server insertion/updating.                             ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing
    Dim objUser As User = Nothing
    Dim strUserID As String = String.Empty
    Try

      objMessage = New MessageObject()
      rObjSystemAccess.Created_By = GeneralManager.GetCurrentUserID
      objUser = UserManager.GetUser(rObjSystemAccess.Created_By, objMessage)
      rObjSystemAccess.Created_ByName = objUser.User_Name
      strUserID = rObjSystemAccess.User_ID_Value
      If rObjSystemAccess.Navigate_Url.Contains("RCSUserBrowse.aspx") = True Then
        Dim objRCS As RCS = RCSManager.GetUser(rObjSystemAccess.System_Code, "", rObjSystemAccess.User_ID_Value, objMessage)
        If Not objRCS Is Nothing Then
          strUserID = objRCS.User_Login_ID
          If objRCS.User_Login_ID = "" Then strUserID = objRCS.Employee_ID
        End If
      End If

      Call SystemAccessDB.DeleteSystemAccess(rObjSystemAccess, objMessage)

      If objMessage.MsgCode = "" Then
        Dim objHistory As SystemAccess = New SystemAccess
        objHistory.Company_Code = rObjSystemAccess.Company_Code
        objHistory.System_Code = rObjSystemAccess.System_Code
        objHistory.User_ID_Value = strUserID

        objHistory.Request_Type = GeneralManager.GetRequestMassDelete
        objHistory.Status_Value = rObjSystemAccess.Status_Value

        objMessage = SystemAccessManager.InsertHistory(objHistory, "", "")
      End If

      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function
#End Region

#Region "Public Functions (History)"
  Public Shared Function GetHistorys(ByVal rStrUserID As String, ByVal rStrSystemDesc As String, ByVal rStrCompanyName As String, ByVal rStrDateFrom As String, ByVal rStrDateTo As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of SystemAccess)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Server browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim lstHistory As List(Of SystemAccess) = New List(Of SystemAccess)

    Try

      rObjMessage = New MessageObject()
      lstHistory = SystemAccessDB.GetHistorys(GeneralManager.GetCurrentCompanyCode, rStrUserID, rStrSystemDesc, rStrCompanyName, rStrDateFrom, rStrDateTo, rObjMessage, rStrSort)
      Return lstHistory

    Catch ex As Exception
      Return lstHistory
      Throw
    End Try

  End Function

  Public Shared Function GetLastHistory(ByVal rStrUserID As String, ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject) As SystemAccess

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds History browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim objHistory As SystemAccess = New SystemAccess

    Try

      rObjMessage = New MessageObject()
      objHistory = SystemAccessDB.GetLastHistory(GeneralManager.GetCurrentCompanyCode, rStrUserID, rStrSystemCode, rObjMessage)
      Return objHistory

    Catch ex As Exception
      Return objHistory
      Throw
    End Try

  End Function

  Public Shared Function InsertHistory(ByVal rObjHistory As SystemAccess, ByVal rStrEffectiveDate As String, ByVal rStrEffectiveTime As String) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs History insertion/updating.                             ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing
    Dim objUser As User = Nothing
    Try

      objMessage = New MessageObject()
      If rObjHistory.Created_By = "" Then
        rObjHistory.Created_By = GeneralManager.GetCurrentUserID
      End If

      Call SystemAccessDB.InsertHistory(rObjHistory, rStrEffectiveDate, rStrEffectiveTime, objMessage)

      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function UpdateHistory(ByVal rStrSystemCode As String, ByVal rStrExistingUserID As String, ByVal rStrNewUserID As String) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs History insertion/updating.                             ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing
    Dim objUser As User = Nothing
    Try

      objMessage = New MessageObject()

      Call SystemAccessDB.UpdateHistory(GeneralManager.GetCurrentCompanyCode, rStrSystemCode, rStrExistingUserID, rStrNewUserID, objMessage)

      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function


  Public Shared Function CheckVersion(ByVal rStrUserID As String, ByVal rStrEmployeeID As String, ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject) As Boolean

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds History browse.                                            ---
    '-----------------------------------------------------------------------------------------
    'if the employee is on correct instances, return TRUE
    'otherwise, return FALSE
    CheckVersion = True
    'CheckVersion = False
    'Dim objHistory As SystemAccess = New SystemAccess
    'Dim objRequest As SystemAccess = New SystemAccess
    'Try

    '  rObjMessage = New MessageObject()
    '  objHistory = SystemAccessDB.GetLastHistory(GeneralManager.GetCurrentCompanyCode, rStrUserID, rStrSystemCode, rObjMessage)
    '  objRequest = SystemAccessDB.GetLastRequest(GeneralManager.GetCurrentCompanyCode, rStrSystemCode, rStrEmployeeID, "", rObjMessage)

    '  If objHistory IsNot Nothing And objRequest IsNot Nothing Then
    '    If objHistory.Request_ID = objRequest.Request_ID Then
    '      CheckVersion = True
    '    End If
    '  End If
    'Catch ex As Exception

    '  Throw
    'End Try

  End Function
#End Region

#Region "Public Functions (System Department)"

  Public Shared Function UpdateServer(ByVal rObjSystemAccess As SystemAccess) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs updating on Server record.                              ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing
    Dim objUser As User = Nothing
    Try

      objMessage = New MessageObject()
      rObjSystemAccess.LastUpdated_By = GeneralManager.GetCurrentUserID
      Call SystemAccessDB.UpdateServer(rObjSystemAccess, objMessage)

      objLocking = New Locking()
      objLocking.Company_Code = rObjSystemAccess.Company_Code
      objLocking.Section_ID = rObjSystemAccess.Section_ID
      objLocking.Record_ID = rObjSystemAccess.System_Code
      Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)

      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function GetSystemDepts(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of SystemAccess)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds System Department browse.                                             ---
    '-----------------------------------------------------------------------------------------

    Dim lstSystemAccess As List(Of SystemAccess) = New List(Of SystemAccess)

    Try

      rObjMessage = New MessageObject()
      lstSystemAccess = SystemAccessDB.GetSystemDepts(GeneralManager.GetCurrentCompanyCode, rStrSystemCode, rObjMessage, rStrSort)
      Return lstSystemAccess

    Catch ex As Exception
      Return lstSystemAccess
      Throw
    End Try

  End Function

  Public Shared Function GetSystemDept(ByVal rStrSystemCode As String, ByVal rStrOrgStructCode As String, ByVal rStrDeptCode As String, ByRef rObjMessage As MessageObject) As SystemAccess

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a SystemAccess record.                                           ---
    '-----------------------------------------------------------------------------------------

    Dim objSystemAccess As SystemAccess = Nothing

    Try

      rObjMessage = New MessageObject()
      objSystemAccess = SystemAccessDB.GetSystemDept(GeneralManager.GetCurrentCompanyCode, rStrSystemCode, rStrOrgStructCode, rStrDeptCode, rObjMessage)
      Return objSystemAccess

    Catch ex As Exception
      Return objSystemAccess
      Throw
    End Try

  End Function

  Public Shared Function InsertSystemDept(ByVal rObjSystemAccess As SystemAccess) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs System Department insertion/updating.                              ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      'rObjSystemAccess.SystemAccess_Code = If(GeneralManager.GetIsUpperCaseCodeConfig, UCase(rObjSystemAccess.SystemAccess_Code), rObjSystemAccess.SystemAccess_Code)
      rObjSystemAccess.Created_By = GeneralManager.GetCurrentUserID
      rObjSystemAccess.LastUpdated_By = GeneralManager.GetCurrentUserID

      Call SystemAccessDB.InsertSystemDept(rObjSystemAccess, objMessage)

      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function DeleteSystemDept(ByVal rObjSystemAccess As SystemAccess) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs System Department deletion.                                        ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      Call SystemAccessDB.DeleteSystemDept(rObjSystemAccess, objMessage)

      Return objMessage

    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function DeleteSystemDepts(ByVal rStrSystemAccessCode As String) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs System Department deletion.                                        ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      Call SystemAccessDB.DeleteSystemDepts(GeneralManager.GetCurrentCompanyCode, rStrSystemAccessCode, objMessage)

      Return objMessage

    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

#End Region

#Region "Public Functions (Request)"

  Public Shared Function GetAutoRequestID(ByVal rStrPrefix As String, ByVal rLngLastReadyNumber As Long, ByVal rStrSuffix As String, ByVal rStrFormat As String) As String

    Return rStrPrefix & Year(Date.Now).ToString.Substring(2, 2) & "/" & Format(rLngLastReadyNumber, rStrFormat) & rStrSuffix

  End Function

  Public Shared Function GetRequest(ByVal rStrRequestID As String, ByRef rObjMessage As MessageObject) As SystemAccess

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Request insertion.                              ---
    '-----------------------------------------------------------------------------------------

    Dim objSystemAccess As SystemAccess = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()

      objSystemAccess = SystemAccessDB.GetRequest(GeneralManager.GetCurrentCompanyCode, rStrRequestID, objMessage)

      Return objSystemAccess

    Catch ex As SqlException
      Return objSystemAccess
      Throw
    End Try

  End Function

  Public Shared Function GetLastRequest(ByVal rStrSystemCode As String, ByVal rStrEmployeeID As String, ByVal rStrRequestType As String, ByRef rObjMessage As MessageObject) As SystemAccess

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Request insertion.                              ---
    '-----------------------------------------------------------------------------------------

    Dim objSystemAccess As SystemAccess = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()

      objSystemAccess = SystemAccessDB.GetLastRequest(GeneralManager.GetCurrentCompanyCode, rStrSystemCode, rStrEmployeeID, rStrRequestType, objMessage)

      Return objSystemAccess

    Catch ex As SqlException
      Return objSystemAccess
      Throw
    End Try

  End Function

  Public Shared Function GetPreviousRequest(ByVal rStrSystemCode As String, ByVal rStrEmployeeID As String, ByVal rStrRequestType As String, ByRef rObjMessage As MessageObject) As SystemAccess

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Request insertion.                              ---
    '-----------------------------------------------------------------------------------------
    Dim lstSystemAccess As List(Of SystemAccess) = New List(Of SystemAccess)
    Dim objSystemAccess As SystemAccess = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()

      lstSystemAccess = SystemAccessDB.GetRequests(GeneralManager.GetCurrentCompanyCode, rStrSystemCode, rStrEmployeeID, rStrRequestType, objMessage)
      If lstSystemAccess.Count > 1 Then
        objSystemAccess = lstSystemAccess.Item(1)
      End If

      Return objSystemAccess

    Catch ex As SqlException
      Return objSystemAccess
      Throw
    End Try

  End Function

  Public Shared Function InsertRequest(ByVal rObjSystemAccess As SystemAccess) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Request insertion.                              ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      rObjSystemAccess.Action = "INSERT"
      rObjSystemAccess.Company_Code = GeneralManager.GetCurrentCompanyCode
      rObjSystemAccess.Created_By = GeneralManager.GetCurrentUserID
      rObjSystemAccess.LastUpdated_By = GeneralManager.GetCurrentUserID
      rObjSystemAccess.Request_By = GeneralManager.GetCurrentUserID

      Call SystemAccessDB.InsertRequest(rObjSystemAccess, objMessage)

      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function UpdateRequestStatus(ByVal rObjSystemAccess As SystemAccess) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Request updating.                              ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      rObjSystemAccess.Action = "UPDATE"
      rObjSystemAccess.Company_Code = GeneralManager.GetCurrentCompanyCode
      rObjSystemAccess.Created_By = GeneralManager.GetCurrentUserID
      rObjSystemAccess.LastUpdated_By = GeneralManager.GetCurrentUserID
      rObjSystemAccess.Request_By = GeneralManager.GetCurrentUserID

      Call SystemAccessDB.UpdateRequestStatus(rObjSystemAccess, objMessage)

      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function UpdateRequestEffectiveDate(ByVal rObjSystemAccess As SystemAccess) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Request updating.                              ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      rObjSystemAccess.Action = "UPDATE"
      rObjSystemAccess.Company_Code = GeneralManager.GetCurrentCompanyCode
      rObjSystemAccess.Created_By = GeneralManager.GetCurrentUserID
      rObjSystemAccess.LastUpdated_By = GeneralManager.GetCurrentUserID
      rObjSystemAccess.Request_By = GeneralManager.GetCurrentUserID

      Call SystemAccessDB.UpdateRequestEffectiveDate(rObjSystemAccess, objMessage)

      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function
#End Region

#Region "Public Function (Request Item Apps)"
  Public Shared Function GetRequestItemApps(ByVal rStrRequestSysNo As String, ByRef rObjMessage As MessageObject) As List(Of SystemAccess)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Server browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim lstHistory As List(Of SystemAccess) = New List(Of SystemAccess)

    Try

      rObjMessage = New MessageObject()
      lstHistory = SystemAccessDB.GetRequestItemApps(GeneralManager.GetCurrentCompanyCode, rStrRequestSysNo, rObjMessage)
      Return lstHistory

    Catch ex As Exception
      Return lstHistory
      Throw
    End Try

  End Function

#End Region

End Class
