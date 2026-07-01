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


  Public Shared Function GetServers(ByVal rStrSystemDescription As String, ByVal rStrConnDatabaseName As String, ByVal rStrConnServerName As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String, Optional ByVal rStrApprover1_By As String = "") As List(Of SystemAccess)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Server browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim lstSystemAccess As List(Of SystemAccess) = New List(Of SystemAccess)

    Try

      rObjMessage = New MessageObject()
      lstSystemAccess = GetServers(rStrSystemDescription, rStrConnDatabaseName, rStrConnServerName, rStrStatus, GeneralManager.GetConnectionString, rObjMessage, rStrSort, rStrApprover1_By)
      Return lstSystemAccess

    Catch ex As Exception
      Return lstSystemAccess
      Throw
    End Try

  End Function

  Public Shared Function GetServers(ByVal rStrSystemDescription As String, ByVal rStrConnDatabaseName As String, ByVal rStrConnServerName As String, ByVal rStrStatus As String, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String, Optional ByVal rStrApprover1_By As String = "") As List(Of SystemAccess)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Server browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim lstSystemAccess As List(Of SystemAccess) = New List(Of SystemAccess)

    Try

      rObjMessage = New MessageObject()
      lstSystemAccess = SystemAccessDB.GetServers(GeneralManager.GetCurrentCompanyCode, rStrSystemDescription, rStrConnDatabaseName, rStrConnServerName, rStrStatus, rStrConnString, rObjMessage, rStrSort, rStrApprover1_By)
      Return lstSystemAccess

    Catch ex As Exception
      Return lstSystemAccess
      Throw
    End Try

  End Function

  Public Shared Function GetServerList() As DataSet

    '-------------------------------------------------------------------------------------------------
    '---  1. This section binds Application List                                                                                 
    '-------------------------------------------------------------------------------------------------

    Dim objMessage As MessageObject = Nothing
    Dim dtsThis As DataSet = Nothing

    objMessage = New MessageObject()

    dtsThis = SystemAccessDB.GetServerList(GeneralManager.GetCurrentCompanyCode, objMessage)

    Return dtsThis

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
      objSystemAccess = GetServer(rStrSystemCode, GeneralManager.GetConnectionString, rObjMessage)
      Return objSystemAccess

    Catch ex As Exception
      Return objSystemAccess
      Throw
    End Try

  End Function

  Public Shared Function GetServer(ByVal rStrSystemCode As String, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject) As SystemAccess

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a Server record.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objSystemAccess As SystemAccess = Nothing

    Try

      rObjMessage = New MessageObject()
      objSystemAccess = SystemAccessDB.GetServer(GeneralManager.GetCurrentCompanyCode, rStrSystemCode, rStrConnString, rObjMessage)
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
      lstRCSSystemCode = GetDefaultSystemByType(rStrOrgStructCode, rStrNavigateURL, GeneralManager.GetConnectionString, rObjMessage)
    Catch ex As Exception
      Throw
    End Try
    Return lstRCSSystemCode
  End Function

  Public Shared Function GetDefaultSystemByType(ByVal rStrOrgStructCode As String, ByVal rStrNavigateURL As String, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject) As List(Of String)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a Server record.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim lstRCSSystemCode As List(Of String) = New List(Of String)
    Try

      rObjMessage = New MessageObject()
      lstRCSSystemCode = SystemAccessDB.GetDefaultSystemByType(GeneralManager.GetCurrentCompanyCode, rStrOrgStructCode, rStrNavigateURL, rStrConnString, rObjMessage)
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
      lstSystemAccess = GetServers("", "", "", "", objMessage, "")


      For i = 0 To lstSystemAccess.Count - 1
        objSystemAccess = lstSystemAccess(i)
        If objSystemAccess.Status = GeneralManager.GetStatusActive Then
          strResult = SystemAccessDB.GetDatabaseConnectionStatus(objSystemAccess)
          If strResult = Resources.Caption.Failed Then
            Return Resources.Message.FailedServer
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

  Public Shared Function GetMasterSystemForDropdown() As DataSet
    Return SystemAccessDB.GetMasterSystemForDropdown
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

  Public Shared Function GetActiveSystemAccessS(ByVal rStrUserID As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of SystemAccess)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Server browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim lstActiveSystemAccess As List(Of SystemAccess) = New List(Of SystemAccess)

    Try

      rObjMessage = New MessageObject()
      lstActiveSystemAccess = SystemAccessDB.GetActiveSystemAccessS(GeneralManager.GetCurrentCompanyCode, rStrUserID, rObjMessage, rStrSort)
      Return lstActiveSystemAccess

    Catch ex As Exception
      Return lstActiveSystemAccess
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

  Public Shared Function GetLastHistoryByRequestID(ByVal rStrRequestID As String, ByRef rObjMessage As MessageObject) As SystemAccess

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds History browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim objHistory As SystemAccess = New SystemAccess

    Try

      rObjMessage = New MessageObject()
      objHistory = SystemAccessDB.GetLastHistoryByRequestID(GeneralManager.GetCurrentCompanyCode, rStrRequestID, rObjMessage)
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

      objSystemAccess = GetRequest(rStrRequestID, GeneralManager.GetConnectionString, objMessage)

      Return objSystemAccess

    Catch ex As SqlException
      Return objSystemAccess
      Throw
    End Try

  End Function

  Public Shared Function GetRequest(ByVal rStrRequestID As String, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject) As SystemAccess

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Request insertion.                              ---
    '-----------------------------------------------------------------------------------------

    Dim objSystemAccess As SystemAccess = Nothing


    Try

      rObjMessage = New MessageObject()

      objSystemAccess = SystemAccessDB.GetRequest(GeneralManager.GetCurrentCompanyCode, rStrRequestID, rStrConnString, rObjMessage)

      Return objSystemAccess

    Catch ex As SqlException
      Return objSystemAccess
      Throw
    End Try

  End Function

  Public Shared Function GetLastRequest(ByVal rStrSystemCode As String, ByVal rStrEmployeeID As String, ByVal rStrRequestType As String, rStrUserType As String, ByRef rObjMessage As MessageObject) As SystemAccess

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Request insertion.                              ---
    '-----------------------------------------------------------------------------------------

    Dim objSystemAccess As SystemAccess = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()

      objSystemAccess = SystemAccessDB.GetLastRequest(GeneralManager.GetCurrentCompanyCode, rStrSystemCode, rStrEmployeeID, rStrRequestType, rStrUserType, objMessage)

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
    Dim objUser As User
    Dim strEmailFrom As String
    Dim strEmailRecepient As String
    Dim strEmailSubject As String
    Dim strEmailMessage As String
    Dim strEmailCC As String = ""
    Dim strApproverName As String = ""
    Dim strDomainURL As String = ""


    Dim strEmpID As String = ""
    Dim strUserID As String = ""
    Dim strRequestRefNo As String = ""
    Dim strApprovalForm As String = ""
    Dim strUserType As String = ""
    Try

      objMessage = New MessageObject()
      rObjSystemAccess.Action = "INSERT"
      rObjSystemAccess.Company_Code = GeneralManager.GetCurrentCompanyCode
      rObjSystemAccess.Created_By = GeneralManager.GetCurrentUserID
      rObjSystemAccess.LastUpdated_By = GeneralManager.GetCurrentUserID
      rObjSystemAccess.Request_By = GeneralManager.GetCurrentUserID
      If (rObjSystemAccess.User_Type = "T" Or rObjSystemAccess.User_ID.StartsWith("T")) And rObjSystemAccess.Navigate_Url.Contains("HDPUserBrowse.aspx") = True Then
        strUserType = "T"
        rObjSystemAccess.User_ID = rObjSystemAccess.User_ID.Substring(1)
      End If
      Dim objEmployeeOnBehalf As Employee = EmployeeManager.GetEmployee(rObjSystemAccess.Employee_ID, objMessage)
      If objEmployeeOnBehalf IsNot Nothing Then
        If GeneralManager.GetCurrentUserID <> objEmployeeOnBehalf.ReportingTo_ID And GeneralManager.GetCurrentUserID <> objEmployeeOnBehalf.HOD_ID And GeneralManager.GetCurrentUserID <> rObjSystemAccess.Employee_ID Then
          'Dim objUserRequester As User = UserManager.GetUserGroup(rObjSystemAccess.Employee_ID, GeneralManager.GetGroupRequester, objMessage)
          'Dim lstSubordinate As List(Of Employee) = EmployeeManager.GetEmployees("", "", "", "", "", rObjSystemAccess.Employee_ID, "", "", "", objMessage, "")
          'If (objEmployeeOnBehalf.PositionType_Code = GeneralManager.GetPositionSupervisor Or lstSubordinate.Count > 1) And objUserRequester IsNot Nothing Then
          '  rObjSystemAccess.Request_By = rObjSystemAccess.Employee_ID
          'Else
          '  rObjSystemAccess.Request_By = objEmployeeOnBehalf.ReportingTo_ID
          'End If
          rObjSystemAccess.Request_By = rObjSystemAccess.Employee_ID
          rObjSystemAccess.OnBehalf_By = GeneralManager.GetCurrentUserID

        End If
      End If

      Call SystemAccessDB.InsertRequest(rObjSystemAccess, objMessage)

      Dim objMessageAction As MessageObject = Nothing
      Dim objApproval As Approval = New Approval
      objApproval.Request_ID = objMessage.ReturnKey
      objApproval.Company_Code = GeneralManager.GetCurrentCompanyCode
      objApproval.Action_By = GeneralManager.GetCurrentUserID
      If UCase(objApproval.Action_By) = "ADMIN" Then objApproval.Action_By = GeneralManager.GetSystemDesc
      objApproval.Action_Remarks = rObjSystemAccess.Request_Remarks

      If rObjSystemAccess.Previous_Status = GeneralManager.GetRequestStatusNew And rObjSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingEffectiveDate Then
        objApproval.Previous_Status = GeneralManager.GetRequestStatusNew
        objApproval.Next_Status = GeneralManager.GetRequestStatusPendingEffectiveDate
        objApproval.Action_Description = GeneralManager.GetAccountActivation  'Resources.Caption.AppOwnerApprove
        objMessageAction = ApprovalManager.InsertRequestAction(objApproval)
      ElseIf rObjSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval Then
        objApproval.Previous_Status = GeneralManager.GetRequestStatusNew
        objApproval.Next_Status = GeneralManager.GetRequestStatusPendingHODApproval
        objApproval.Action_Description = GeneralManager.GetRequestorSubmit  'Resources.Caption.RequestorSubmit
        objMessageAction = ApprovalManager.InsertRequestAction(objApproval)
      ElseIf rObjSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingEffectiveDate And rObjSystemAccess.Request_Type <> GeneralManager.GetRequestDisable Then
        objApproval.Previous_Status = GeneralManager.GetRequestStatusPendingHODApproval
        objApproval.Next_Status = GeneralManager.GetRequestStatusPendingEffectiveDate
        objApproval.Action_Description = GeneralManager.GetAccountActivation  'Resources.Caption.AppOwnerApprove
        objMessageAction = ApprovalManager.InsertRequestAction(objApproval)
      ElseIf rObjSystemAccess.Request_Status = GeneralManager.GetRequestStatusCancelled Then
        objApproval.Previous_Status = GeneralManager.GetRequestStatusNew
        objApproval.Next_Status = GeneralManager.GetRequestStatusCancelled
        objApproval.Action_Description = GeneralManager.GetRequestorCancelled  'Resources.Caption.RequestorCancel
        objMessageAction = ApprovalManager.InsertRequestAction(objApproval)
      Else
        objApproval.Next_Status = GeneralManager.GetRequestStatusNew
        objApproval.Action_Description = GeneralManager.GetRequestorSave  'Resources.Caption.RequestorSave
        objMessageAction = ApprovalManager.InsertRequestAction(objApproval)
      End If


      strUserID = ""
      strUserID = IIf(rObjSystemAccess.User_ID_Value = "", rObjSystemAccess.User_ID, rObjSystemAccess.User_ID_Value)
      If strUserID = "" Then strUserID = rObjSystemAccess.Employee_ID

      Dim objSystemUserManager As BaseUserManager = BaseUserManager.GetInstance(rObjSystemAccess)
      Dim objSystemUser As BaseUser = objSystemUserManager.GetSystemUser(GeneralManager.GetTemporaryTable, strUserType & IIf(rObjSystemAccess.User_ID_Value = "", rObjSystemAccess.User_ID, rObjSystemAccess.User_ID_Value), objMessage)

      strEmpID = objSystemUser.Employee_ID
      strUserID = objSystemUser.User_ID
      strApprovalForm = objSystemUser.Approval_Form
      If strUserType = "T" And rObjSystemAccess.Navigate_Url.Contains("HDPUserBrowse.aspx") Then strApprovalForm = "HDPT_APPROVALFORM"
      Dim objRequest As SystemAccess = Nothing
      'save approval form
      If strApprovalForm <> "" Then
        objRequest = SystemAccessManager.GetLastRequest(rObjSystemAccess.System_Code, strEmpID, rObjSystemAccess.Request_Type, strUserType, objMessage)
        If objRequest IsNot Nothing Then ReportManager.SaveSystemApprovalForm(rObjSystemAccess, strApprovalForm, objRequest.Request_ID, strEmpID, strUserID)
      End If

      Dim objEmployee As Employee = EmployeeManager.GetEmployee(rObjSystemAccess.Request_By, objMessage)


      If rObjSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval Or rObjSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingApplicationOwnerApproval Then
        'Send email User Password
        strEmailFrom = GeneralManager.GetEmailAddress
        '--- Get the recepient
        Dim lstObjApproval As List(Of Approval) = ApprovalManager.GetActiveDelegations(objEmployee.HOD_ID, objMessage)
        Dim i As Integer
        For i = 0 To lstObjApproval.Count - 1
          objUser = UserManager.GetUser(lstObjApproval(i).Delegatee_ID, objMessage)
          If strEmailCC = "" Then
            strEmailCC = objUser.Email.Trim
          Else
            strEmailCC = strEmailCC & ";" & objUser.Email.Trim
          End If
        Next

        'objUser = UserManager.GetUser(objSystemAccess.Approver1_By, objMessage)
        objUser = UserManager.GetUser(objEmployee.HOD_ID, objMessage)
        If objUser IsNot Nothing Then
          strEmailRecepient = objUser.Email
          strApproverName = objUser.User_Name
          'If objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionTwoLevelOr Then
          '  objUser = UserManager.GetUser(objSystemAccess.Approver2_By, objMessage)
          '  strEmailRecepient = strEmailRecepient & ";" & objUser.Email
          '  strApproverName = strApproverName & " / " & objUser.User_Name
          '  objDelegation = GetDelegation(objSystemAccess.Approver2_By, objMessage)
          '  If objDelegation.Delegatee_ID <> "" Then
          '    objUser = UserManager.GetUser(objDelegation.Delegatee_ID, objMessage)
          '    strEmailCC = strEmailCC & ";" & objUser.Email
          '  End If
          'End If
          If rObjSystemAccess IsNot Nothing Then


            If rObjSystemAccess.Navigate_Url.Contains("RCSUserBrowse.aspx") Then
              Dim objRCSTemp As RCS = New RCS()
              objRCSTemp = RCSManager.GetUser(rObjSystemAccess.System_Code, GeneralManager.GetTemporaryTable, rObjSystemAccess.User_ID, objMessage)
              If Not objRCSTemp Is Nothing Then
                rObjSystemAccess.User_ID = objRCSTemp.User_Login_ID
              End If
            ElseIf rObjSystemAccess.Navigate_Url.Contains("HDPUserBrowse.aspx") Then

              Dim objHDPTemp As HDP
              If rObjSystemAccess.User_ID.StartsWith("T") = True Then
                objHDPTemp = HDPManager.GetTechnician(rObjSystemAccess.System_Code, GeneralManager.GetTemporaryTable, rObjSystemAccess.User_ID.Substring(1), objMessage)
              Else
                objHDPTemp = HDPManager.GetUser(rObjSystemAccess.System_Code, GeneralManager.GetTemporaryTable, rObjSystemAccess.User_ID, objMessage)
              End If

              If rObjSystemAccess.User_ID.StartsWith("T") = False Then
                If rObjSystemAccess.UserID_Format = "2" Then
                  rObjSystemAccess.User_ID = objHDPTemp.Employee_ID
                End If
              Else
                rObjSystemAccess.User_ID = objHDPTemp.User_Login_ID
              End If
              If objHDPTemp.User_Login_ID = "" Then rObjSystemAccess.User_ID = objHDPTemp.Employee_ID

              'If Not objHDPTemp Is Nothing Then
              '  rObjApproval.User_ID = objHDPTemp.User_Login_ID
              'End If
            End If
          Else
            Dim lstApprovalItem As List(Of Approval)
            lstApprovalItem = ApprovalManager.GetApprovalItems(rObjSystemAccess.Request_ID, rObjSystemAccess.User_ID, objMessage, "")
            'If lstApprovalItem.Count > 1 Then Return objMessage
          End If

          '--- Get the subject
          strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailUserApprovalSubject")

          '--- Get the content of the Email template.
          If GeneralManager.GetApplyEPS Then
            strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailUserApprovalMessage_EPS")
            Dim objUAMRequest As New UAMRequestParameter
            With objUAMRequest
              .EmpID = objEmployeeOnBehalf.Employee_ID
              .EmpName = objEmployeeOnBehalf.Employee_Name
              .RequestNo = rObjSystemAccess.Request_ID
              .RequestStatus = rObjSystemAccess.Request_Status
              .RequestForm = rObjSystemAccess.Request_ID
              .SystemDescription = rObjSystemAccess.System_Description
              .RequesterName = objEmployee.Employee_Name
            End With
            EPSManager.SetEPSEmailLink(strEmailMessage, objUAMRequest, objMessage)
          Else
            strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailUserApprovalMessage")
          End If

          'strDomainURL = "http://" & HttpContext.Current.Request.ServerVariables("SERVER_NAME") & HttpContext.Current.Request.ServerVariables("URL").Replace("ApprovalBrowse.aspx", "login.aspx")
          'strDomainURL = "http://" & HttpContext.Current.Request.ServerVariables("SERVER_NAME") & HttpContext.Current.Request.ServerVariables("URL").Remove(HttpContext.Current.Request.ServerVariables("URL").LastIndexOf("/") + 1) & "login.aspx"
          strDomainURL = GeneralManager.GetAbsoluteUrl("~/ApprovalBrowse.aspx")

          'Replace the following with actual values
          strEmailSubject = strEmailSubject.Replace("<UserID>", objEmployeeOnBehalf.Employee_ID)
          strEmailSubject = strEmailSubject.Replace("<UserName>", objEmployeeOnBehalf.Employee_Name)
          strEmailMessage = strEmailMessage.Replace("<Approver>", strApproverName)
          strEmailMessage = strEmailMessage.Replace("<App>", rObjSystemAccess.System_Description)
          strEmailSubject = strEmailSubject.Replace("<App>", rObjSystemAccess.System_Description)


          If objRequest IsNot Nothing Then strRequestRefNo = objRequest.Request_ID


          strEmailMessage = strEmailMessage.Replace("<UserID>", objEmployeeOnBehalf.Employee_ID)
          strEmailMessage = strEmailMessage.Replace("<RequestRefNo>", strRequestRefNo)
          strEmailMessage = strEmailMessage.Replace("<RequesterName>", objEmployee.Employee_Name)
          strEmailMessage = strEmailMessage.Replace("<UserName>", objEmployeeOnBehalf.Employee_Name)
          strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)

          'fransisca
          objApproval = ApprovalManager.GetRequestForm(strRequestRefNo, objMessage)

          If objApproval IsNot Nothing Then
            GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage, objApproval.File_Content, objApproval.File_Name, objApproval.Content_Type, GeneralManager.GetTransTypeRequest, strRequestRefNo)
          Else
            GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeRequest, strRequestRefNo)
          End If

        End If

      End If
      If objApproval IsNot Nothing Then
        objMessage.ReturnKey = objApproval.Request_ID
      Else
        objMessage.ReturnKey = strRequestRefNo
      End If

      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function UpdateRequestStatus(ByVal rObjRequest As SystemAccess, ByVal rStrRemark As String) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Request updating.                              ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing
    Dim blnAppOwner As Boolean = False
    Dim objServer As SystemAccess
    Try

      objMessage = New MessageObject()
      rObjRequest.Action = "UPDATE"
      rObjRequest.Company_Code = GeneralManager.GetCurrentCompanyCode

      rObjRequest.LastUpdated_By = GeneralManager.GetCurrentUserID


      If rObjRequest.Request_Status = GeneralManager.GetRequestStatusPendingApplicationOwnerApproval Then
        Dim objSystem As SystemAccess = SystemAccessManager.GetServer(rObjRequest.System_Code, objMessage)
        If objSystem.Approver1_By = GeneralManager.GetCurrentUserID Then
          blnAppOwner = True
          rObjRequest.Request_Status = GeneralManager.GetRequestStatusPendingEffectiveDate
        End If
      End If

      Call SystemAccessDB.UpdateRequestStatus(rObjRequest, objMessage)

      Dim objMessageAction As MessageObject = Nothing
      Dim objApprovalAction As Approval = New Approval
      objApprovalAction.Request_ID = rObjRequest.Request_ID
      objApprovalAction.Company_Code = GeneralManager.GetCurrentCompanyCode
      objApprovalAction.Action_By = GeneralManager.GetCurrentUserID
      If UCase(objApprovalAction.Action_By) = "ADMIN" Then objApprovalAction.Action_By = GeneralManager.GetSystemDesc
      objApprovalAction.Action_Remarks = rObjRequest.Remark
      objApprovalAction.Next_Status = rObjRequest.Request_Status
      objApprovalAction.Previous_Status = rObjRequest.Previous_Status
      If rObjRequest.Previous_Status = GeneralManager.GetRequestStatusPendingHODApproval And rObjRequest.Request_Status = GeneralManager.GetRequestStatusPendingApplicationOwnerApproval Then
        objApprovalAction.Action_Description = GeneralManager.GetHODApprove  'Resources.Caption.HODApprove
      ElseIf rObjRequest.Previous_Status = GeneralManager.GetRequestStatusPendingHODApproval And rObjRequest.Request_Status = GeneralManager.GetRequestStatusPendingEffectiveDate And blnAppOwner = True Then
        objApprovalAction.Action_Description = GeneralManager.GetHODApproveAccountActivation  'Resources.Caption.HODAppOwnerApprove
      ElseIf rObjRequest.Previous_Status = GeneralManager.GetRequestStatusPendingHODApproval And rObjRequest.Request_Status = GeneralManager.GetRequestStatusPendingEffectiveDate And blnAppOwner = False Then
        objApprovalAction.Action_Description = GeneralManager.GetHODApprove  'Resources.Caption.HODApprove
      ElseIf rObjRequest.Previous_Status = GeneralManager.GetRequestStatusPendingApplicationOwnerApproval And rObjRequest.Request_Status = GeneralManager.GetRequestStatusPendingEffectiveDate Then
        objApprovalAction.Action_Description = GeneralManager.GetAccountActivation  'Resources.Caption.AppOwnerApprove
      ElseIf rObjRequest.Previous_Status = GeneralManager.GetRequestStatusPendingHODApproval And rObjRequest.Request_Status = GeneralManager.GetRequestStatusRejected Then
        objApprovalAction.Action_Description = GeneralManager.GetHODReject  'Resources.Caption.HODReject
      ElseIf rObjRequest.Previous_Status = GeneralManager.GetRequestStatusPendingApplicationOwnerApproval And rObjRequest.Request_Status = GeneralManager.GetRequestStatusRejected Then
        objApprovalAction.Action_Description = GeneralManager.GetAccountActivationRejected  'Resources.Caption.AppOwnerReject
      ElseIf rObjRequest.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval Then
        If objApprovalAction.Previous_Status = "" Then objApprovalAction.Previous_Status = GeneralManager.GetRequestNew
        objApprovalAction.Action_Description = GeneralManager.GetRequestorSubmit  'Resources.Caption.RequestorSubmit
      ElseIf rObjRequest.Request_Status = GeneralManager.GetRequestStatusCancelled Then
        objApprovalAction.Action_Description = GeneralManager.GetRequestorCancelled  'Resources.Caption.RequestorCancel
      ElseIf rObjRequest.Request_Status = GeneralManager.GetRequestStatusCompleted Then
        objApprovalAction.Action_Description = GeneralManager.GetRequestCompleted  'Resources.Caption.RequestCompleted
      ElseIf rObjRequest.Request_Status = GeneralManager.GetRequestStatusNew Then
        objApprovalAction.Action_Description = GeneralManager.GetRequestorSave  'Resources.Caption.RequestorSave
        objApprovalAction.Previous_Status = ""
      End If
      objMessageAction = ApprovalManager.InsertRequestAction(objApprovalAction)
      objServer = SystemAccessManager.GetServer(rObjRequest.System_Code, objMessage)

      Dim strEmailFrom As String
      Dim strEmailRecipient As String = ""
      Dim strEmailCC As String = ""
      Dim strEmailSubject As String
      Dim strEmailMessage As String
      Dim strPassword As String = ""
      Dim strDomainURL As String = ""
      Dim rStrEffectiveDate As String = ""
      Dim rStrEffectiveTime As String = ""
      Dim strEmpID As String = ""
      Dim strUserID As String = ""
      Dim strLoginID As String = ""
      Dim strEmailLimitedAdmin As String = ""

      Dim rStrRequestStatus As String = ""
      Dim objUser As User
      Dim objUser2 As User
      Dim objRequesterInfo As Employee

      Dim strApprovalForm As String = ""
      Dim objApprovalForm As Approval = New Approval()
      Dim objSystemUserManager As BaseUserManager = BaseUserManager.GetInstance(objServer)
      Dim strTech As String = IIf(rObjRequest.User_Type = "T", "T", "")
      Dim objSystemUser As BaseUser = objSystemUserManager.GetSystemUser(GeneralManager.GetTemporaryTable, strTech & rObjRequest.Employee_ID, objMessage)
      'If objSystemUser.Employee_ID = "" Then objSystemUser = objSystemUserManager.GetSystemUser(GeneralManager.GetTemporaryTable, rObjRequest.User_ID, objMessage)
      'If objSystemUser.Employee_ID = "" And objServer.Navigate_Url = "ExternalUserBrowse.aspx" Then objSystemUser = ExternalManager.GetUserByEmployeeID(objServer.System_Code, GeneralManager.GetTemporaryTable, rObjRequest.Employee_ID, objMessage)
      If objSystemUser Is Nothing And objServer.Navigate_Url = "EPSUserBrowse.aspx" Then
        Dim epsUserID As String = EPSManager.GetUserID(objServer.System_Code, GeneralManager.GetTemporaryTable, rObjRequest.Employee_ID, objMessage)
        rObjRequest.User_ID = epsUserID
      ElseIf objSystemUser Is Nothing And objServer.Navigate_Url = "RCSUserBrowse.aspx" Then
        Dim rcsUserID As String = RCSManager.GetUserIDByEmployeeID(objServer.System_Code, rObjRequest.Employee_ID, objMessage)
        rObjRequest.User_ID = rcsUserID
      End If
      If objSystemUser Is Nothing Then objSystemUser = objSystemUserManager.GetSystemUser(GeneralManager.GetTemporaryTable, strTech & rObjRequest.User_ID, objMessage)
      If objSystemUser Is Nothing And objServer.Navigate_Url = "ExternalUserBrowse.aspx" Then
        objSystemUser = ExternalManager.GetUserByEmployeeID(objServer.System_Code, GeneralManager.GetTemporaryTable, rObjRequest.Employee_ID, objMessage)
      ElseIf objSystemUser IsNot Nothing Then
        If objSystemUser.Employee_ID = "" And objServer.Navigate_Url = "ExternalUserBrowse.aspx" Then objSystemUser = ExternalManager.GetUserByEmployeeID(objServer.System_Code, GeneralManager.GetTemporaryTable, rObjRequest.Employee_ID, objMessage)
      End If
      If objSystemUser IsNot Nothing And rObjRequest.Request_Status <> GeneralManager.GetRequestStatusCompleted Then
        strApprovalForm = objSystemUser.Approval_Form
        ReportManager.SaveSystemApprovalForm(objServer, strApprovalForm, rObjRequest.Request_ID, objSystemUser.Employee_ID, objSystemUser.User_ID)
      End If

      rStrRequestStatus = rObjRequest.Request_Status

      Dim strHODID As String = "-"
      Dim strHODName As String = "-"
      Dim strHODDate As String = "-"
      Dim strHODRemark As String = "-"
      Dim strTopManagementID As String = "-"
      Dim strTopManagementName As String = "-"
      Dim strTopManagementDate As String = "-"
      Dim strTopManagementRemark As String = "-"

      Dim objApproval As Approval = ApprovalManager.GetOutstandingApproval("System", rObjRequest.Request_ID, objMessage)
      Dim lstApprovalAction As List(Of Approval) = ApprovalManager.GetRequestActions(rObjRequest.Request_ID, objMessage, "")
      For Each objApprovalAction In lstApprovalAction
        If rObjRequest.Request_Status = GeneralManager.GetRequestStatusNew Or rObjRequest.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval Then
          Exit For
        End If
        If objApprovalAction.Previous_Status = GeneralManager.GetRequestStatusPendingHODApproval Then
          If objApprovalAction.Next_Status = GeneralManager.GetRequestStatusPendingEffectiveDate Then
            strHODID = objApprovalAction.Action_By
            strHODName = objApprovalAction.Action_ByName
            strHODDate = objApprovalAction.Action_Date
            strHODRemark = objApprovalAction.Action_Remarks
            strTopManagementID = objApprovalAction.Action_By
            strTopManagementName = objApprovalAction.Action_ByName
            strTopManagementDate = objApprovalAction.Action_Date
            strTopManagementRemark = objApprovalAction.Action_Remarks
            Exit For
          Else
            strHODID = objApprovalAction.Action_By
            strHODName = objApprovalAction.Action_ByName
            strHODDate = objApprovalAction.Action_Date
            strHODRemark = objApprovalAction.Action_Remarks
          End If
        ElseIf objApprovalAction.Previous_Status = GeneralManager.GetRequestStatusPendingApplicationOwnerApproval And strHODID = "-" Then
          strTopManagementID = objApprovalAction.Action_By
          strTopManagementName = objApprovalAction.Action_ByName
          strTopManagementDate = objApprovalAction.Action_Date
          strTopManagementRemark = objApprovalAction.Action_Remarks
        End If
      Next

      'objApproval = GetApproval(rLngUnikey, objMessage)
      Dim objEmployeeInfo As Employee = EmployeeManager.GetEmployee(rObjRequest.Employee_ID, objMessage)
      Dim objEmployee As Employee = EmployeeManager.GetEmployee(rObjRequest.Request_By, objMessage)

      Dim objHODUser As User = UserManager.GetUser(objEmployee.HOD_ID, objMessage)
      If rObjRequest.Request_By <> objEmployeeInfo.ReportingTo_ID And rObjRequest.Request_By <> objEmployeeInfo.HOD_ID And rObjRequest.Request_By <> rObjRequest.Employee_ID Then
        objHODUser = UserManager.GetUser(objEmployeeInfo.Employee_ID, objMessage)
      End If
      If objHODUser Is Nothing Then objHODUser = New User()

      Dim blnDelegate As Boolean = False
      Dim strDelegatees As String = ""

      '--- Prepare Delegatees & HOD
      Dim lstObjApproval As List(Of Approval) = ApprovalManager.GetActiveDelegations(objEmployee.HOD_ID, objMessage)
      blnDelegate = IIf(lstObjApproval.Count > 0, True, False)
      For i = 0 To lstObjApproval.Count - 1
        objUser = UserManager.GetUser(lstObjApproval(i).Delegatee_ID, objMessage)
        If strDelegatees = "" Then
          strDelegatees = objUser.Email.Trim
        Else
          strDelegatees = strDelegatees & ";" & objUser.Email.Trim
        End If
      Next


      If rStrRequestStatus = GeneralManager.GetRequestStatusPendingHODApproval Then

        Dim strApproverName As String = ""
        '--- Send email request for approval to the hod approver
        '--- Get the from
        strEmailFrom = GeneralManager.GetEmailAddress
        '--- Get Delegatees & HOD
        If (blnDelegate) Then strEmailCC = strDelegatees
        'If strEmailCC = "" Then
        '  strEmailCC = objHODUser.Email
        'Else
        '  strEmailCC = strEmailCC & ";" & objHODUser.Email
        'End If
        Dim objEmployeeChecking As Employee = EmployeeManager.GetEmployee(objSystemUser.Employee_ID, objMessage)
        If objEmployeeChecking IsNot Nothing Then
          If objEmployee.Employee_ID <> objEmployee.ReportingTo_ID And objEmployee.Employee_ID = objEmployeeChecking.HOD_ID Then
            objUser = UserManager.GetUser(objEmployeeChecking.ReportingTo_ID, objMessage)
            If objUser IsNot Nothing Then
              If strEmailCC = "" Then
                strEmailCC = objUser.Email & ";" & objHODUser.Email
              Else
                strEmailCC = strEmailCC & ";" & objUser.Email & ";" & objHODUser.Email
              End If
            End If
          End If
        End If


        objUser = UserManager.GetUser(objEmployee.HOD_ID, objMessage)
        If objUser IsNot Nothing Then
          strEmailRecipient = objUser.Email
          strApproverName = objUser.User_Name

          '--- Get the subject
          strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailUserApprovalSubject")

          '--- Get the content of the Email template.
          If GeneralManager.GetApplyEPS Then
            strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailUserApprovalMessage_EPS")
            Dim objUAMRequest As New UAMRequestParameter
            With objUAMRequest
              .EmpID = objApproval.Emp_ID
              .EmpName = objApproval.Emp_Name
              .RequestNo = rObjRequest.Request_ID
              .RequestStatus = rStrRequestStatus
              .RequestForm = rObjRequest.Request_ID
              .SystemDescription = objServer.System_Description
              .RequesterName = objEmployee.Employee_Name
            End With
            EPSManager.SetEPSEmailLink(strEmailMessage, objUAMRequest, objMessage)
          Else
            strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailUserApprovalMessage")
          End If

          'strDomainURL = "http://" & HttpContext.Current.Request.ServerVariables("SERVER_NAME") & HttpContext.Current.Request.ServerVariables("URL").Remove(HttpContext.Current.Request.ServerVariables("URL").LastIndexOf("/") + 1) & "login.aspx"
          strDomainURL = GeneralManager.GetAbsoluteUrl("~/ApprovalBrowse.aspx")

          If objServer.Navigate_Url.Contains("RCSUserBrowse.aspx") Or objServer.Navigate_Url.Contains("HDPUserBrowse.aspx") Then
            objApproval.User_ID = strLoginID
          End If
          'Replace the following with actual values

          strEmailSubject = strEmailSubject.Replace("<App>", objServer.System_Description)
          strEmailSubject = strEmailSubject.Replace("<UserID>", objApproval.Emp_ID)
          strEmailSubject = strEmailSubject.Replace("<UserName>", objApproval.Emp_Name)
          strEmailMessage = strEmailMessage.Replace("<Approver>", strApproverName)
          strEmailMessage = strEmailMessage.Replace("<App>", objServer.System_Description)
          If objSystemUser IsNot Nothing And objServer.System_Description.ToLower.Contains("net") Then
            strEmailMessage = strEmailMessage.Replace("<UserID>", objSystemUser.User_ID)
          Else
            strEmailMessage = strEmailMessage.Replace("<UserID>", objApproval.Emp_ID)
          End If
          strEmailMessage = strEmailMessage.Replace("<UserName>", objApproval.Emp_Name)
          strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)
          strEmailMessage = strEmailMessage.Replace("<RequesterName>", objEmployee.Employee_Name)
          'strEmailCC = strEmailCC & ";" & strEmailLimitedAdmin

          'fransisca
          objApprovalForm = Nothing
          objApprovalForm = ApprovalManager.GetRequestForm(rObjRequest.Request_ID, objMessage)
          If objApprovalForm IsNot Nothing Then
            GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecipient, "", strEmailCC, strEmailSubject, strEmailMessage, objApprovalForm.File_Content, objApprovalForm.File_Name, objApprovalForm.Content_Type, GeneralManager.GetTransTypeRequest, rObjRequest.Request_ID)
          Else
            GeneralManager.SendEmail(strEmailFrom, strEmailRecipient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeRequest, rObjRequest.Request_ID)
          End If
        End If

      ElseIf rStrRequestStatus = GeneralManager.GetRequestStatusPendingApplicationOwnerApproval Or rStrRequestStatus = GeneralManager.GetRequestStatusPendingEffectiveDate Then
        'If objApproval.HODApprover_By = "" And objApproval.HODApprover_ID <> objApproval.Approver1_ID Then
        If blnAppOwner = False And rStrRequestStatus = GeneralManager.GetRequestStatusPendingApplicationOwnerApproval Then

          'Send e-Mail for first Approver
          Dim strApproverName As String = ""
          '--- Send email request for approval to the first approver
          '--- Get the from
          strEmailFrom = GeneralManager.GetEmailAddress
          '--- CC Delegatees first approver
          Dim lstObjDelegateeApprover1 As List(Of Approval) = ApprovalManager.GetActiveDelegations(objApproval.Approver1_ID, objMessage)
          Dim strDelegateesApprover1 As String = ""
          For i = 0 To lstObjDelegateeApprover1.Count - 1
            objUser = UserManager.GetUser(lstObjDelegateeApprover1(i).Delegatee_ID, objMessage)
            If strDelegateesApprover1 = "" Then
              strDelegateesApprover1 = objUser.Email.Trim
            Else
              strDelegateesApprover1 = strDelegateesApprover1 & ";" & objUser.Email.Trim
            End If
          Next
          strEmailCC = ""
          strEmailCC = strDelegateesApprover1

          Dim objRequester As Employee = EmployeeManager.GetEmployee(rObjRequest.Request_By, objMessage)
          objUser = UserManager.GetUser(objApproval.Approver1_ID, objMessage)
          If objUser IsNot Nothing Then
            strEmailRecipient = objUser.Email
            strApproverName = objUser.User_Name
            If objServer.ApprovalCondition_Code = GeneralManager.GetConditionTwoLevelOr Then
              objUser = UserManager.GetUser(objApproval.Approver2_ID, objMessage)
              strEmailRecipient = strEmailRecipient & ";" & objUser.Email
              strApproverName = strApproverName & " / " & objUser.User_Name
              '--- CC Delegatees & HOD
              If (blnDelegate) Then strEmailCC = strDelegatees
              If strEmailCC = "" Then
                strEmailCC = objHODUser.Email
              Else
                strEmailCC = strEmailCC & ";" & objHODUser.Email
              End If

            End If

            '--- Get the subject
            strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailUserApprovalSubject")

            '--- Get the content of the Email template.
            If GeneralManager.GetApplyEPS Then
              strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailUserApprovalMessage_EPS")
              Dim objUAMRequest As New UAMRequestParameter
              With objUAMRequest
                .EmpID = objApproval.Emp_ID
                .EmpName = objApproval.Emp_Name
                .RequestNo = rObjRequest.Request_ID
                .RequestStatus = rStrRequestStatus
                .RequestForm = rObjRequest.Request_ID
                .SystemDescription = objServer.System_Description
                .RequesterName = objRequester.Employee_Name
              End With
              EPSManager.SetEPSEmailLink(strEmailMessage, objUAMRequest, objMessage)
            Else
              strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailUserApprovalMessage")
            End If

            'strDomainURL = "http://" & HttpContext.Current.Request.ServerVariables("SERVER_NAME") & HttpContext.Current.Request.ServerVariables("URL").Remove(HttpContext.Current.Request.ServerVariables("URL").LastIndexOf("/") + 1) & "login.aspx"
            strDomainURL = GeneralManager.GetAbsoluteUrl("~/Login.aspx")
            If objServer.Navigate_Url.Contains("RCSUserBrowse.aspx") Or objServer.Navigate_Url.Contains("HDPUserBrowse.aspx") Then
              objApproval.User_ID = strLoginID
            End If

            'Replace the following with actual values
            strEmailSubject = strEmailSubject.Replace("<App>", objServer.System_Description)
            strEmailSubject = strEmailSubject.Replace("<UserID>", objApproval.Emp_ID)
            strEmailSubject = strEmailSubject.Replace("<UserName>", objApproval.Emp_Name)
            strEmailMessage = strEmailMessage.Replace("<Approver>", strApproverName)
            strEmailMessage = strEmailMessage.Replace("<App>", objServer.System_Description)
            If objSystemUser IsNot Nothing And objServer.System_Description.ToLower.Contains("net") Then
              strEmailMessage = strEmailMessage.Replace("<UserID>", objSystemUser.User_ID)
            Else
              strEmailMessage = strEmailMessage.Replace("<UserID>", objApproval.Emp_ID)
            End If
            strEmailMessage = strEmailMessage.Replace("<UserName>", objApproval.Emp_Name)
            strEmailMessage = strEmailMessage.Replace("<RequesterName>", objRequester.Employee_Name)
            strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)
            'strEmailCC = strEmailCC & ";" & strEmailLimitedAdmin

            'fransisca
            objApprovalForm = Nothing
            objApprovalForm = ApprovalManager.GetRequestForm(rObjRequest.Request_ID, objMessage)
            If objApprovalForm IsNot Nothing Then
              GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecipient, "", strEmailCC, strEmailSubject, strEmailMessage, objApprovalForm.File_Content, objApprovalForm.File_Name, objApprovalForm.Content_Type, GeneralManager.GetTransTypeRequest, rObjRequest.Request_ID)
            Else
              GeneralManager.SendEmail(strEmailFrom, strEmailRecipient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeRequest, rObjRequest.Request_ID)
            End If 
          End If
          strEmailCC = ""

        ElseIf objServer.ApprovalCondition_Code = GeneralManager.GetConditionTwoLevelAnd Then

          'Send e-Mail for second approver
          strEmailFrom = GeneralManager.GetEmailAddress
          '--- CC second approver
          Dim lstObjDelegateeApprover2 As List(Of Approval) = ApprovalManager.GetActiveDelegations(objApproval.Approver2_ID, objMessage)
          Dim strDelegateesApprover2 As String = ""
          For i = 0 To lstObjApproval.Count - 1
            objUser = UserManager.GetUser(lstObjApproval(i).Delegatee_ID, objMessage)
            If strDelegateesApprover2 = "" Then
              strDelegateesApprover2 = objUser.Email.Trim
            Else
              strDelegateesApprover2 = strDelegateesApprover2 & ";" & objUser.Email.Trim
            End If
          Next

          strEmailCC = ""
          strEmailCC = strDelegateesApprover2


          Dim objRequester = EmployeeManager.GetEmployee(rObjRequest.Request_By, objMessage)

          objUser = UserManager.GetUser(objApproval.Approver2_ID, objMessage)
          strEmailRecipient = objUser.Email

          '--- Get the subject
          strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailUserApprovalTwoSubject")

          '--- Get the content of the Email template.
          If GeneralManager.GetApplyEPS Then
            strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailUserApprovalTwoMessage_EPS")
            Dim objUAMRequest As New UAMRequestParameter
            With objUAMRequest
              .EmpID = objApproval.Emp_ID
              .EmpName = objApproval.Emp_Name
              .RequestNo = rObjRequest.Request_ID
              .RequestStatus = rStrRequestStatus
              .RequestForm = rObjRequest.Request_ID
              .SystemDescription = objServer.System_Description
              .RequesterName = objRequester.Employee_Name
            End With
            EPSManager.SetEPSEmailLink(strEmailMessage, objUAMRequest, objMessage)
          Else
            strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailUserApprovalTwoMessage")
          End If

          'strDomainURL = "http://" & HttpContext.Current.Request.ServerVariables("SERVER_NAME") & HttpContext.Current.Request.ServerVariables("URL").Remove(HttpContext.Current.Request.ServerVariables("URL").LastIndexOf("/") + 1) & "login.aspx"
          strDomainURL = GeneralManager.GetAbsoluteUrl("~/Login.aspx")
          If objServer.Navigate_Url.Contains("RCSUserBrowse.aspx") Or objServer.Navigate_Url.Contains("HDPUserBrowse.aspx") Then
            objApproval.User_ID = strLoginID
          End If

          'Replace the following with actual values
          strEmailSubject = strEmailSubject.Replace("<App>", objApproval.System_Description)
          strEmailSubject = strEmailSubject.Replace("<UserID>", objApproval.Emp_ID)
          strEmailSubject = strEmailSubject.Replace("<UserName>", objApproval.Emp_Name)
          strEmailMessage = strEmailMessage.Replace("<Approver>", objUser.User_Name)
          strEmailMessage = strEmailMessage.Replace("<App>", objApproval.System_Description)
          If objSystemUser IsNot Nothing And objServer.System_Description.ToLower.Contains("net") Then
            strEmailMessage = strEmailMessage.Replace("<UserID>", objSystemUser.User_ID)
          Else
            strEmailMessage = strEmailMessage.Replace("<UserID>", objApproval.User_ID)
          End If
          strEmailMessage = strEmailMessage.Replace("<UserName>", objApproval.Emp_Name)
          objUser = UserManager.GetUser(GeneralManager.GetCurrentUserID, objMessage)
          strEmailMessage = strEmailMessage.Replace("<Approver1ID>", objUser.User_Name)
          strEmailMessage = strEmailMessage.Replace("<Approver1Date>", Format(Date.Now, GeneralManager.GetDateTimeReadOnlyFormatConfig))
          strEmailMessage = strEmailMessage.Replace("<Approver1Remark>", rStrRemark)
          strEmailMessage = strEmailMessage.Replace("<RequesterName>", objRequester.Employee_Name)
          strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)
          'If objSystemAccess.Navigate_Url.Contains("ICPUserBrowse.aspx") = False Then
          'strEmailCC = strEmailCC & ";" & strEmailLimitedAdmin

          'fransisca
          objApprovalForm = Nothing
          objApprovalForm = ApprovalManager.GetRequestForm(rObjRequest.Request_ID, objMessage)
          If objApprovalForm IsNot Nothing Then
            GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecipient, "", strEmailCC, strEmailSubject, strEmailMessage, objApprovalForm.File_Content, objApprovalForm.File_Name, objApprovalForm.Content_Type, GeneralManager.GetTransTypeRequest, rObjRequest.Request_ID)
          Else
            GeneralManager.SendEmail(strEmailFrom, strEmailRecipient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeRequest, rObjRequest.Request_ID)
          End If

          'End If


        End If

        'Send Email to Requester (Approved Request)

        Dim strHODApproverName As String = ""
        Dim strApprover1Name As String = ""
        Dim strApprover2Name As String = ""
        Dim strRequester As String = ""

        strEmailFrom = GeneralManager.GetEmailAddress
        '--- Get the recepient

        objRequesterInfo = EmployeeManager.GetEmployee(rObjRequest.Request_By, objMessage)
        strEmailRecipient = objRequesterInfo.Email
        strRequester = objRequesterInfo.Employee_Name

        '--- Get Delegatees & HOD
        'If (blnDelegate) Then strEmailCC = strDelegatees
        'If strEmailCC = "" Then
        '  strEmailCC = objHODUser.Email
        'Else
        '  strEmailCC = strEmailCC & ";" & objHODUser.Email
        'End If
        If rObjRequest IsNot Nothing Then
          Dim objEmployeeChecking As Employee = EmployeeManager.GetEmployee(rObjRequest.Employee_ID, objMessage)
          If objEmployeeChecking IsNot Nothing Then
            If objEmployee.Employee_ID <> objEmployee.ReportingTo_ID And objEmployee.Employee_ID = objEmployeeChecking.HOD_ID Then
              objUser = UserManager.GetUser(objEmployeeChecking.ReportingTo_ID, objMessage)
              If objUser IsNot Nothing Then
                If strEmailCC = "" Then
                  strEmailCC = objUser.Email '& ";" & objHODUser.Email
                Else
                  strEmailCC = strEmailCC & ";" & objUser.Email '& ";" & objHODUser.Email
                End If
              End If
            End If
          End If
        End If


        '--- Get the subject
        strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailRequesterApprovedSubject")
        '--- Get the content of the Email template.
        strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailRequesterApprovedMessage")

        If objServer.Navigate_Url.Contains("RCSUserBrowse.aspx") Or objServer.Navigate_Url.Contains("HDPUserBrowse.aspx") Then
          objApproval.User_ID = strLoginID
        End If


        'Replace the following with actual values
        strEmailSubject = strEmailSubject.Replace("<App>", objApproval.System_Description)
        strEmailSubject = strEmailSubject.Replace("<UserID>", objApproval.Emp_ID)
        strEmailSubject = strEmailSubject.Replace("<UserName>", objApproval.Emp_Name)
        strEmailMessage = strEmailMessage.Replace("<Requester>", strRequester)
        strEmailMessage = strEmailMessage.Replace("<App>", objApproval.System_Description)
        If objSystemUser IsNot Nothing And objServer.System_Description.ToLower.Contains("net") Then
          strEmailMessage = strEmailMessage.Replace("<UserID>", objSystemUser.User_ID)
        Else
          strEmailMessage = strEmailMessage.Replace("<UserID>", objApproval.Emp_ID)
        End If
        strEmailMessage = strEmailMessage.Replace("<UserName>", objApproval.Emp_Name)
        objUser = UserManager.GetUser(GeneralManager.GetCurrentUserID, objMessage)
        'strEmailMessage = strEmailMessage.Replace("<Approver>", objUser.User_Name)
        If objServer.ApprovalCondition_Code = GeneralManager.GetConditionOneLevel And blnAppOwner = True Then



          'HOD Approval + APplicaiton owner approval (same person)

          objUser = UserManager.GetUser(objApproval.HODApprover_ID, objMessage)
          objUser2 = UserManager.GetUser(objApproval.HODDelegatee_ID, objMessage)
          If objApproval.HODDelegatee_ID <> "" And objApproval.HODDelegatee_ID <> objApproval.HODApprover_ID Then
            strHODApproverName = objUser.User_Name + " (via " + objUser2.User_Name + ")"
          ElseIf objUser IsNot Nothing Then
            strHODApproverName = objUser.User_Name
          End If

          strEmailMessage = strEmailMessage.Replace("<ApproverInfo>", GeneralManager.GetGlobalResourceObject("Message", "EmailHODApproverInfo", GeneralManager.GetENLanguage) & GeneralManager.GetGlobalResourceObject("Message", "EmailFirstLevelApproverInfo", GeneralManager.GetENLanguage))
          strEmailMessage = strEmailMessage.Replace("<ApproverInfo2>", GeneralManager.GetGlobalResourceObject("Message", "EmailHODApproverInfo") & GeneralManager.GetGlobalResourceObject("Message", "EmailFirstLevelApproverInfo"))
          strEmailMessage = strEmailMessage.Replace("<HODApproverID>", strHODApproverName)
          strEmailMessage = strEmailMessage.Replace("<HODApproverDate>", Format(Date.Now, GeneralManager.GetDateTimeReadOnlyFormatConfig))
          strEmailMessage = strEmailMessage.Replace("<HODApproverRemark>", rStrRemark)

          objUser = UserManager.GetUser(objApproval.Approver1_ID, objMessage)
          objUser2 = UserManager.GetUser(objApproval.Delegatee1_ID, objMessage)
          If objApproval.Delegatee1_ID <> "" And objApproval.Delegatee1_ID <> objApproval.Approver1_ID Then
            strApprover1Name = objUser.User_Name + " (via " + objUser2.User_Name + ")"
          ElseIf objUser IsNot Nothing Then
            strApprover1Name = objUser.User_Name
          End If

          strEmailMessage = strEmailMessage.Replace("<Approver1ID>", strApprover1Name)
          strEmailMessage = strEmailMessage.Replace("<Approver1Date>", Format(Date.Now, GeneralManager.GetDateTimeReadOnlyFormatConfig))
          strEmailMessage = strEmailMessage.Replace("<Approver1Remark>", rStrRemark)

          'fransisca add notification to IT
          ApprovalManager.SendApprovedRequestEmailtoIT_LimitedAdmin(objApproval, rObjRequest, objMessage)

        ElseIf rStrRequestStatus = GeneralManager.GetRequestStatusPendingApplicationOwnerApproval Then


          'HOD Approval only  
          objUser = UserManager.GetUser(objApproval.HODApprover_ID, objMessage)
          objUser2 = UserManager.GetUser(objApproval.HODDelegatee_ID, objMessage)
          If objApproval.HODDelegatee_ID <> "" And objApproval.HODDelegatee_ID <> objApproval.HODApprover_ID Then
            strHODApproverName = objUser.User_Name + " (via " + objUser2.User_Name + ")"
          ElseIf objUser IsNot Nothing Then
            strHODApproverName = objUser.User_Name
          End If

          strEmailMessage = strEmailMessage.Replace("<ApproverInfo>", GeneralManager.GetGlobalResourceObject("Message", "EmailHODApproverInfo", GeneralManager.GetENLanguage) & GeneralManager.GetGlobalResourceObject("Message", "EmailWaitSecondApprover", GeneralManager.GetENLanguage))
          strEmailMessage = strEmailMessage.Replace("<ApproverInfo2>", GeneralManager.GetGlobalResourceObject("Message", "EmailHODApproverInfo") & GeneralManager.GetGlobalResourceObject("Message", "EmailWaitSecondApprover"))
          strEmailMessage = strEmailMessage.Replace("<HODApproverID>", strHODApproverName)
          strEmailMessage = strEmailMessage.Replace("<HODApproverDate>", Format(Date.Now, GeneralManager.GetDateTimeReadOnlyFormatConfig))
          strEmailMessage = strEmailMessage.Replace("<HODApproverRemark>", rStrRemark)


          'ElseIf rStrRequestStatus = GeneralManager.GetRequestStatusPendingTopManagementApproval Then

          '  '2level approval - and, wait for second level
          '  objUser = UserManager.GetUser(objApproval.HODApprover_ID, objMessage)
          '  objUser2 = UserManager.GetUser(objApproval.HODDelegatee_ID, objMessage)
          '  If objApproval.HODDelegatee_ID <> "" And objApproval.HODDelegatee_ID <> objApproval.HODApprover_ID Then
          '    strHODApproverName = objUser.User_Name + " (via " + objUser2.User_Name + ")"
          '  ElseIf objUser IsNot Nothing Then
          '    strHODApproverName = objUser.User_Name
          '  End If
          '  strEmailMessage = strEmailMessage.Replace("<ApproverInfo>", GeneralManager.GetGlobalResourceObject("Message","EmailHODApproverInfo") & GeneralManager.GetGlobalResourceObject("Message","EmailFirstLevelApproverInfo") & GeneralManager.GetGlobalResourceObject("Message","EmailWaitSecondApprover"))
          '  strEmailMessage = strEmailMessage.Replace("<HODApproverID>", strHODApproverName)
          '  strEmailMessage = strEmailMessage.Replace("<HODApproverDate>", objApproval.HODApprover_Date)
          '  strEmailMessage = strEmailMessage.Replace("<HODApproverRemark>", objApproval.HODApprover_Remark)

          '  objUser = UserManager.GetUser(objApproval.Approver1_ID, objMessage)
          '  objUser2 = UserManager.GetUser(objApproval.Delegatee1_ID, objMessage)
          '  If objApproval.Delegatee1_ID <> "" And objApproval.Delegatee1_ID <> objApproval.Approver1_ID Then
          '    strApprover1Name = objUser.User_Name + " (via " + objUser2.User_Name + ")"
          '  ElseIf objUser IsNot Nothing Then
          '    strApprover1Name = objUser.User_Name
          '  End If
          '  strEmailMessage = strEmailMessage.Replace("<Approver1ID>", strApprover1Name)
          '  strEmailMessage = strEmailMessage.Replace("<Approver1Date>", Format(Date.Now, GeneralManager.GetDateTimeReadOnlyFormatConfig))
          '  strEmailMessage = strEmailMessage.Replace("<Approver1Remark>", rStrRemark)

          '  'fransisca add notification to IT
          '  ApprovalManager.SendApprovedRequestEmailtoIT_LimitedAdmin(objApproval, rObjRequest, objMessage)

          'ElseIf objServer.ApprovalCondition_Code = GeneralManager.GetConditionTwoLevelAnd And rStrRequestStatus = GeneralManager.GetRequestStatusPendingEffectiveDate Then


          '  '2level approval - and, finish for both level
          '  objUser = UserManager.GetUser(objApproval.HODApprover_ID, objMessage)
          '  objUser2 = UserManager.GetUser(objApproval.HODDelegatee_ID, objMessage)
          '  If objApproval.HODDelegatee_ID <> "" And objApproval.HODDelegatee_ID <> objApproval.HODApprover_ID Then
          '    strHODApproverName = objUser.User_Name + " (via " + objUser2.User_Name + ")"
          '  ElseIf objUser IsNot Nothing Then
          '    strHODApproverName = objUser.User_Name
          '  End If
          '  strEmailMessage = strEmailMessage.Replace("<ApproverInfo>", GeneralManager.GetGlobalResourceObject("Message","EmailHODApproverInfo") & GeneralManager.GetGlobalResourceObject("Message","EmailFirstLevelApproverInfo") & GeneralManager.GetGlobalResourceObject("Message","EmailSecondLevelApproverInfo"))
          '  strEmailMessage = strEmailMessage.Replace("<HODApproverID>", strHODApproverName)
          '  strEmailMessage = strEmailMessage.Replace("<HODApproverDate>", objApproval.HODApprover_Date)
          '  strEmailMessage = strEmailMessage.Replace("<HODApproverRemark>", objApproval.HODApprover_Remark)

          '  objUser = UserManager.GetUser(objApproval.Approver1_ID, objMessage)
          '  objUser2 = UserManager.GetUser(objApproval.Delegatee1_ID, objMessage)
          '  If objApproval.Delegatee1_ID <> "" And objApproval.Delegatee1_ID <> objApproval.Approver1_ID Then
          '    strApprover1Name = objUser.User_Name + " (via " + objUser2.User_Name + ")"
          '  ElseIf objUser IsNot Nothing Then
          '    strApprover1Name = objUser.User_Name
          '  End If
          '  strEmailMessage = strEmailMessage.Replace("<Approver1ID>", strApprover1Name)
          '  strEmailMessage = strEmailMessage.Replace("<Approver1Date>", objApproval.Approver1_Date)
          '  strEmailMessage = strEmailMessage.Replace("<Approver1Remark>", objApproval.Approver1_Remark)

          '  objUser = UserManager.GetUser(objApproval.Approver2_ID, objMessage)
          '  objUser2 = UserManager.GetUser(objApproval.Delegatee2_ID, objMessage)
          '  If objApproval.Delegatee1_ID <> "" And objApproval.Delegatee1_ID <> objApproval.Approver1_ID Then
          '    strApprover2Name = objUser.User_Name + " (via " + objUser2.User_Name + ")"
          '  ElseIf objUser IsNot Nothing Then
          '    strApprover2Name = objUser.User_Name
          '  End If
          '  strEmailMessage = strEmailMessage.Replace("<Approver2ID>", strApprover2Name)
          '  strEmailMessage = strEmailMessage.Replace("<Approver2Date>", Format(Date.Now, GeneralManager.GetDateTimeReadOnlyFormatConfig))
          '  strEmailMessage = strEmailMessage.Replace("<Approver2Remark>", rStrRemark)

          '  'fransisca add notification to IT
          '  ApprovalManager.SendApprovedRequestEmailtoIT_LimitedAdmin(objApproval, rObjRequest, objMessage)

        ElseIf rStrRequestStatus = GeneralManager.GetRequestStatusPendingEffectiveDate Then
          '1 level approval or 2level approval - or
          '--- Approved by application owner


          objEmployee = EmployeeManager.GetEmployee(rObjRequest.Request_By, objMessage)
          If strHODName <> objEmployee.HOD_Name Then
            strHODApproverName = objEmployee.HOD_Name + " (via " + objApproval.HODApprover_ByName + ")"
          Else
            strHODApproverName = objApproval.HODApprover_ByName
          End If
          strEmailMessage = strEmailMessage.Replace("<ApproverInfo>", GeneralManager.GetGlobalResourceObject("Message", "EmailHODApproverInfo", GeneralManager.GetENLanguage) & GeneralManager.GetGlobalResourceObject("Message", "EmailFirstLevelApproverInfo", GeneralManager.GetENLanguage))
          strEmailMessage = strEmailMessage.Replace("<ApproverInfo2>", GeneralManager.GetGlobalResourceObject("Message", "EmailHODApproverInfo") & GeneralManager.GetGlobalResourceObject("Message", "EmailFirstLevelApproverInfo"))
          strEmailMessage = strEmailMessage.Replace("<HODApproverID>", strHODName)
          strEmailMessage = strEmailMessage.Replace("<HODApproverDate>", strHODDate)
          strEmailMessage = strEmailMessage.Replace("<HODApproverRemark>", strHODRemark)

          objUser = UserManager.GetUser(objApproval.Approver1_ID, objMessage)
          objUser2 = UserManager.GetUser(objApproval.Delegatee1_ID, objMessage)
          If objApproval.Delegatee1_ID <> "" And objApproval.Delegatee1_ID <> objApproval.Approver1_ID Then
            strApprover1Name = objUser.User_Name + " (via " + objUser2.User_Name + ")"
          ElseIf objUser IsNot Nothing Then
            strApprover1Name = objUser.User_Name
          End If
          strEmailMessage = strEmailMessage.Replace("<Approver1ID>", strApprover1Name)
          strEmailMessage = strEmailMessage.Replace("<Approver1Date>", Format(Date.Now, GeneralManager.GetDateTimeReadOnlyFormatConfig))
          strEmailMessage = strEmailMessage.Replace("<Approver1Remark>", rStrRemark)

          'fransisca add notification to IT
          ApprovalManager.SendApprovedRequestEmailtoIT_LimitedAdmin(objApproval, rObjRequest, objMessage)
        Else


          '--- Approved by HOD
          objUser = UserManager.GetUser(objApproval.HODApprover_ID, objMessage)
          objUser2 = UserManager.GetUser(objApproval.HODDelegatee_ID, objMessage)
          If objApproval.HODDelegatee_ID <> "" And objApproval.HODDelegatee_ID <> objApproval.HODApprover_ID Then
            strHODApproverName = objUser.User_Name + " (via " + objUser2.User_Name + ")"
          ElseIf objUser IsNot Nothing Then
            strHODApproverName = objUser.User_Name
          End If

          strEmailMessage = strEmailMessage.Replace("<ApproverInfo>", GeneralManager.GetGlobalResourceObject("Message", "EmailHODApproverInfo", GeneralManager.GetENLanguage) & GeneralManager.GetGlobalResourceObject("Message", "EmailWaitSecondApprover", GeneralManager.GetENLanguage))
          strEmailMessage = strEmailMessage.Replace("<ApproverInfo2>", GeneralManager.GetGlobalResourceObject("Message", "EmailHODApproverInfo") & GeneralManager.GetGlobalResourceObject("Message", "EmailWaitSecondApprover"))
          strEmailMessage = strEmailMessage.Replace("<HODApproverID>", strHODApproverName)
          strEmailMessage = strEmailMessage.Replace("<HODApproverDate>", Format(Date.Now, GeneralManager.GetDateTimeReadOnlyFormatConfig))
          strEmailMessage = strEmailMessage.Replace("<HODApproverRemark>", IIf(String.IsNullOrEmpty(objApproval.HODApprover_Remark), rStrRemark, objApproval.HODApprover_Remark))



        End If
        '--- CC List of LAdmin, Delegatees, HOD
        If strEmailCC = "" Then
          strEmailCC = strEmailLimitedAdmin
        Else
          strEmailCC = strEmailCC & ";" & strEmailLimitedAdmin
        End If

        'fransisca
        objApprovalForm = Nothing
        objApprovalForm = ApprovalManager.GetRequestForm(rObjRequest.Request_ID, objMessage)
        If objApprovalForm IsNot Nothing Then
          GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecipient, "", strEmailCC, strEmailSubject, strEmailMessage, objApprovalForm.File_Content, objApprovalForm.File_Name, objApprovalForm.Content_Type, GeneralManager.GetTransTypeRequest, rObjRequest.Request_ID)
        Else
          GeneralManager.SendEmail(strEmailFrom, strEmailRecipient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeRequest, rObjRequest.Request_ID)
        End If


      ElseIf rStrRequestStatus = GeneralManager.GetRequestStatusRejected Then
        Dim strApprover As String = ""
        'Send Email to Requester (Rejected Request)
        strEmailFrom = GeneralManager.GetEmailAddress

        '--- Get the recepient
        objRequesterInfo = EmployeeManager.GetEmployee(rObjRequest.Request_By, objMessage)
        strEmailRecipient = objRequesterInfo.Email

        '--- CC Delegatees & HOD
        If (blnDelegate) Then strEmailCC = strDelegatees
        If strEmailCC = "" Then
          strEmailCC = objHODUser.Email
        Else
          strEmailCC = strEmailCC & ";" & objHODUser.Email
        End If

        '--- Get the subject
        strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailRequesterRejectedSubject")
        '--- Get the content of the Email template.
        strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailRequesterRejectedMessage")
        'strDomainURL = "http://" & HttpContext.Current.Request.ServerVariables("SERVER_NAME") & HttpContext.Current.Request.ServerVariables("URL").Remove(HttpContext.Current.Request.ServerVariables("URL").LastIndexOf("/") + 1) & "login.aspx"
        strDomainURL = GeneralManager.GetAbsoluteUrl("~/ApprovalList.aspx")

        If objServer.Navigate_Url.Contains("RCSUserBrowse.aspx") Or objServer.Navigate_Url.Contains("HDPUserBrowse.aspx") Then
          objApproval.User_ID = strLoginID
        End If
        'Replace the following with actual values
        strEmailSubject = strEmailSubject.Replace("<App>", objApproval.System_Description)
        strEmailSubject = strEmailSubject.Replace("<UserID>", objApproval.Emp_ID)
        strEmailSubject = strEmailSubject.Replace("<UserName>", objApproval.Emp_Name)
        strEmailMessage = strEmailMessage.Replace("<App>", objApproval.System_Description)
        strEmailMessage = strEmailMessage.Replace("<Creator>", objRequesterInfo.Employee_Name)
        If objSystemUser IsNot Nothing And objServer.System_Description.ToLower.Contains("net") Then
          strEmailMessage = strEmailMessage.Replace("<UserID>", objSystemUser.User_ID)
        Else
          strEmailMessage = strEmailMessage.Replace("<UserID>", objApproval.Emp_ID)
        End If
        strEmailMessage = strEmailMessage.Replace("<UserName>", objApproval.Emp_Name)
        strEmailMessage = strEmailMessage.Replace("<Remark>", rStrRemark)
        objUser = UserManager.GetUser(GeneralManager.GetCurrentUserID, objMessage)

        If rObjRequest.Previous_Status = GeneralManager.GetRequestStatusPendingApplicationOwnerApproval Then
          'If (objApproval.Approver1_ID <> "" And objApproval.HODApprover_By <> "") Then
          objUser = UserManager.GetUser(objApproval.Approver1_ID, objMessage)
          If objApproval.Delegatee1_ID <> "" And objApproval.Delegatee1_ID <> objApproval.Approver1_ID Then
            objUser2 = UserManager.GetUser(objApproval.Delegatee1_ID, objMessage)
            strApprover = objUser.User_Name + " (via " + objUser2.User_Name + ")"
          ElseIf objUser IsNot Nothing Then
            strApprover = objUser.User_Name
          End If
        Else
          objUser = UserManager.GetUser(objApproval.HODApprover_ID, objMessage)
          objUser2 = UserManager.GetUser(objApproval.HODDelegatee_ID, objMessage)
          If objApproval.HODDelegatee_ID <> "" And objApproval.HODDelegatee_ID <> objApproval.HODApprover_ID Then
            strApprover = objUser.User_Name + " (via " + objUser2.User_Name + ")"
          ElseIf objUser IsNot Nothing Then
            strApprover = objUser.User_Name
          End If
        End If

        strEmailMessage = strEmailMessage.Replace("<Approver>", strApprover)
        strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)
        '--- CC List of LAdmin, Delegatees, HOD
        'If strEmailCC = "" Then
        '  strEmailCC = strEmailLimitedAdmin
        'Else
        '  strEmailCC = strEmailCC & ";" & strEmailLimitedAdmin
        'End If

        'fransisca
        objApprovalForm = Nothing
        objApprovalForm = ApprovalManager.GetRequestForm(rObjRequest.Request_ID, objMessage)
        If objApprovalForm IsNot Nothing Then
          GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecipient, "", strEmailCC, strEmailSubject, strEmailMessage, objApprovalForm.File_Content, objApprovalForm.File_Name, objApprovalForm.Content_Type, GeneralManager.GetTransTypeRequest, rObjRequest.Request_ID)
        Else
          GeneralManager.SendEmail(strEmailFrom, strEmailRecipient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeRequest, rObjRequest.Request_ID)
        End If



      End If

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

      'Dim objMessageAction As MessageObject = Nothing
      'Dim objApproval As Approval = New Approval
      'objApproval.Request_ID = rObjSystemAccess.Request_ID
      'objApproval.Company_Code = GeneralManager.GetCurrentCompanyCode
      'objApproval.Action_By = GeneralManager.GetCurrentUserID
      'objApproval.Action_Remarks = rObjSystemAccess.Request_Remarks
      '   objApproval.Action_Description = Resources.Caption.RequestorSubmit

      'objMessageAction = ApprovalManager.InsertRequestAction(objApproval)


      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function UpdateRequestBy(ByVal rObjSystemAccess As SystemAccess) As MessageObject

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

      Call SystemAccessDB.UpdateRequestBy(rObjSystemAccess, objMessage)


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
