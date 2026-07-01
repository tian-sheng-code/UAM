Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Data.SqlClient.SqlTransaction
Imports System.Web
Imports System.Data.SqlTypes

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

    Public Shared Function GetRequestHead_Rpt(ByVal request_id As String) As DataSet

        '-------------------------------------------------------------------------------------------------
        '---  1. This section binds Application List                                                                                 
        '-------------------------------------------------------------------------------------------------

        Dim objMessage As MessageObject = Nothing
        Dim dtsThis As DataSet = Nothing

        objMessage = New MessageObject()

        dtsThis = SystemAccessDB.GetRequestHead_Rpt(request_id, objMessage)

        Return dtsThis

    End Function

    Public Shared Function TestDatabaseConnection(ByVal rObjSystemAccess As SystemAccess) As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds Server browse.                                            ---
        '-----------------------------------------------------------------------------------------

        Dim strResult As String = String.Empty

        Try

            strResult = SystemAccessDB.GetDatabaseConnectionStatus(rObjSystemAccess, "")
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

    Public Shared Function GetServer(ByVal rStrSystemCode As String, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject, Optional ByVal EMS_ProjectCode As String = Nothing) As SystemAccess

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a Server record.                                          ---
        '-----------------------------------------------------------------------------------------

        Dim objSystemAccess As SystemAccess = Nothing

        Try

            rObjMessage = New MessageObject()
            objSystemAccess = SystemAccessDB.GetServer(GeneralManager.GetCurrentCompanyCode, rStrSystemCode, rStrConnString, rObjMessage, EMS_ProjectCode)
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
            objUser = UserManager.GetUser(rObjSystemAccess.Approver1_By, objMessage)
            If objUser IsNot Nothing Then
                rObjSystemAccess.Approver1_ByName = objUser.User_Name
            Else
                rObjSystemAccess.Approver1_ByName = ""
            End If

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

            Dim strFailList As String = ""
            For i = 0 To lstSystemAccess.Count - 1
                objSystemAccess = lstSystemAccess(i)
                If objSystemAccess.Status = GeneralManager.GetStatusActive Then
                    Dim ErrMsg As String = ""
                    strResult = SystemAccessDB.GetDatabaseConnectionStatus(objSystemAccess, ErrMsg)
                    If strResult = Resources.Caption.Failed Then
                        strFailList = strFailList & objSystemAccess.System_Code & " (" & ErrMsg & ")" & vbNewLine
                    End If
                End If


            Next

            If (strFailList <> "") Then
                Return Resources.Message.FailedServer & strFailList
            End If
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

    Public Shared Function GetSystemUsers(ByVal rStrSearchType As String, ByVal rStrSystemDescription As String,
                                            ByVal rStrSystemCompanyName As String, ByVal rStrEmployeeID As String,
                                            ByVal rStrEmployeeName As String, ByVal rStrOrgStructDeptCode As String,
                                            ByVal rStrSourceTable As String, ByRef rObjMessage As MessageObject,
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

    Public Shared Function GetDefaultSystemsByOrgStruct(ByVal rStrOrgStructCode As String, ByVal rStrNavigateURL As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of SystemAccess)


        Dim lstSystemAccess As List(Of SystemAccess) = New List(Of SystemAccess)

        Try

            rObjMessage = New MessageObject()

            lstSystemAccess = SystemAccessDB.GetServers(GeneralManager.GetCurrentCompanyCode, "", "", "", GeneralManager.GetStatusActive, GeneralManager.GetConnectionString, rObjMessage, "")
            Dim lst_defaultSys = SystemAccessDB.GetDefaultSystemByType(GeneralManager.GetCurrentCompanyCode, rStrOrgStructCode, rStrNavigateURL, GeneralManager.GetConnectionString, rObjMessage)

            lstSystemAccess = lstSystemAccess.Where(Function(sys) lst_defaultSys.Contains(sys.System_Code)).ToList()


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
            rObjSystemAccess.Created_By = IIf(GeneralManager.GetCurrentUserID = "", GeneralManager.GetSystemDesc, GeneralManager.GetCurrentUserID)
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
        '---  1. This section binds Server browse.                                            ---
        '-----------------------------------------------------------------------------------------

        Dim lstSystemAccess As List(Of SystemAccess) = New List(Of SystemAccess)
        Dim objMessage As MessageObject = New MessageObject
        Try

            objMessage = New MessageObject()
            objMessage = InsertHistory(rObjHistory, rStrEffectiveDate, rStrEffectiveTime, GeneralManager.GetConnectionString)
            Return objMessage

        Catch ex As Exception
            Return objMessage
            Throw
        End Try

    End Function

    Public Shared Function InsertHistory(ByVal rObjHistory As SystemAccess, ByVal rStrEffectiveDate As String, ByVal rStrEffectiveTime As String, ByVal rStrConnString As String) As MessageObject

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

            Call SystemAccessDB.InsertHistory(rObjHistory, rStrEffectiveDate, rStrEffectiveTime, rStrConnString, objMessage)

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

    Public Shared Function GetSystemCompanys(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of SystemAccess)

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds System Department browse.                                             ---
        '-----------------------------------------------------------------------------------------

        Dim lstSystemAccess As List(Of SystemAccess) = New List(Of SystemAccess)

        Try

            rObjMessage = New MessageObject()
            lstSystemAccess = SystemAccessDB.GetSystemCompanys(GeneralManager.GetCurrentCompanyCode, rStrSystemCode, rObjMessage, rStrSort)
            Return lstSystemAccess

        Catch ex As Exception
            Return lstSystemAccess
            Throw
        End Try

    End Function

    Public Shared Function GetSystemDepts(ByVal rStrSystemCode As String, ByVal lsOrgStruct_Code As List(Of String), ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of SystemAccess) 'ok

        Dim lstSystemAccess As List(Of SystemAccess) = New List(Of SystemAccess)

        Try

            rObjMessage = New MessageObject()
            lstSystemAccess = SystemAccessDB.GetSystemDepts(GeneralManager.GetCurrentCompanyCode, rStrSystemCode, lsOrgStruct_Code, rObjMessage, rStrSort)
            Return lstSystemAccess

        Catch ex As Exception
            Return lstSystemAccess
            Throw
        End Try

    End Function

    Public Shared Function GetSystemDept(ByVal rStrSystemCode As String, ByVal rStrOrgStructCode As String, ByVal rStrDeptCode As String, ByRef rObjMessage As MessageObject) As SystemAccess

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a Employee record.                                           ---
        '-----------------------------------------------------------------------------------------

        Dim objSystemAccess As SystemAccess = Nothing

        Try

            rObjMessage = New MessageObject()
            objSystemAccess = GetSystemDept(rStrSystemCode, rStrOrgStructCode, rStrDeptCode, GeneralManager.GetConnectionString, rObjMessage)
            Return objSystemAccess

        Catch ex As Exception
            Return objSystemAccess
            Throw
        End Try

    End Function


    Public Shared Function GetSystemDept(ByVal rStrSystemCode As String, ByVal rStrOrgStructCode As String, ByVal rStrDeptCode As String, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject) As SystemAccess

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a SystemAccess record.                                           ---
        '-----------------------------------------------------------------------------------------

        Dim objSystemAccess As SystemAccess = Nothing

        Try

            rObjMessage = New MessageObject()
            objSystemAccess = SystemAccessDB.GetSystemDept(GeneralManager.GetCurrentCompanyCode, rStrSystemCode, rStrOrgStructCode, rStrDeptCode, rStrConnString, rObjMessage)
            Return objSystemAccess

        Catch ex As Exception
            Return objSystemAccess
            Throw
        End Try

    End Function



    Public Shared Function InsertSystemDept(ByVal rObjSystemAccess As SystemAccess) As MessageObject

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a Employee record.                                           ---
        '-----------------------------------------------------------------------------------------

        Dim objMessage As MessageObject = Nothing

        Try

            objMessage = New MessageObject()
            objMessage = InsertSystemDept(rObjSystemAccess, GeneralManager.GetConnectionString)
            Return objMessage

        Catch ex As Exception
            Return objMessage
            Throw
        End Try

    End Function

    Public Shared Function InsertSystemDept(ByVal rObjSystemAccess As SystemAccess, ByVal rStrConnString As String) As MessageObject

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

            Call SystemAccessDB.InsertSystemDept(rObjSystemAccess, rStrConnString, objMessage)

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

            objSystemAccess = GetLastRequest(rStrSystemCode, rStrEmployeeID, rStrRequestType, rStrUserType, GeneralManager.GetConnectionString, objMessage)

            Return objSystemAccess

        Catch ex As SqlException
            Return objSystemAccess
            Throw
        End Try

    End Function

    Public Shared Function GetLastRequest(ByVal rStrSystemCode As String, ByVal rStrEmployeeID As String, ByVal rStrRequestType As String, rStrUserType As String, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject) As SystemAccess

        '-----------------------------------------------------------------------------------------
        '---  1. This section performs Request insertion.                              ---
        '-----------------------------------------------------------------------------------------

        Dim objSystemAccess As SystemAccess = Nothing
        Dim objMessage As MessageObject = Nothing

        Try

            objMessage = New MessageObject()

            objSystemAccess = SystemAccessDB.GetLastRequest(GeneralManager.GetCurrentCompanyCode, rStrSystemCode, rStrEmployeeID, rStrRequestType, rStrUserType, rStrConnString, objMessage)

            Return objSystemAccess

        Catch ex As SqlException
            Return objSystemAccess
            Throw
        End Try

    End Function


    Public Shared Function GetPreviousRequest(ByVal rStrSystemCode As String, ByVal rStrEmployeeID As String, ByVal rStrRequestType As String, ByRef rObjMessage As MessageObject) As SystemAccess

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds Server browse.                                            ---
        '-----------------------------------------------------------------------------------------

        Dim objSystemAccess As SystemAccess = New SystemAccess
        Try

            objSystemAccess = GetPreviousRequest(rStrSystemCode, rStrEmployeeID, rStrRequestType, GeneralManager.GetConnectionString, rObjMessage)
            Return objSystemAccess

        Catch ex As Exception
            Return objSystemAccess
            Throw
        End Try

    End Function


    Public Shared Function GetPreviousRequest(ByVal rStrSystemCode As String, ByVal rStrEmployeeID As String, ByVal rStrRequestType As String, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject) As SystemAccess

        '-----------------------------------------------------------------------------------------
        '---  1. This section performs Request insertion.                              ---
        '-----------------------------------------------------------------------------------------
        Dim lstSystemAccess As List(Of SystemAccess) = New List(Of SystemAccess)
        Dim objSystemAccess As SystemAccess = Nothing
        Dim objMessage As MessageObject = Nothing

        Try

            objMessage = New MessageObject()

            lstSystemAccess = SystemAccessDB.GetRequests(GeneralManager.GetCurrentCompanyCode, rStrSystemCode, rStrEmployeeID, rStrRequestType, rStrConnString, objMessage)
            If lstSystemAccess.Count > 1 Then
                objSystemAccess = lstSystemAccess.Item(1)
            End If

            Return objSystemAccess

        Catch ex As SqlException
            Return objSystemAccess
            Throw
        End Try

    End Function

    Public Shared Function CheckIsRequestRequiredReminder(ByVal rStrRequestID As String, ByRef rObjMessage As MessageObject) As Boolean

        '-----------------------------------------------------------------------------------------
        '---  1. This section performs Request insertion.                              ---
        '-----------------------------------------------------------------------------------------
        Dim objRequest As SystemAccess = Nothing

        Try

            objRequest = SystemAccessDB.GetRequest(GeneralManager.GetCurrentCompanyCode, rStrRequestID, GeneralManager.GetConnectionString, rObjMessage)
            If objRequest IsNot Nothing Then
                Dim objServer As SystemAccess = SystemAccessManager.GetServer(objRequest.System_Code, rObjMessage)
                If objServer.Navigate_Url = "CorpPassUserBrowse.aspx" Or objServer.Navigate_Url = "ExternalUserBrowse.aspx" Or objServer.Navigate_Url = "SharePointUserBrowse.aspx" Then
                    If DateDiff(DateInterval.Day, CDate(objRequest.Requested_Effective_Date), CDate(Date.Now.ToString(GeneralManager.GetDateTimeEntryFormatConfig))) <= 0 Then
                        Return False
                    End If
                End If
            End If

            Return True

        Catch ex As SqlException
            Return True
            Throw
        End Try

    End Function


    Public Shared Function InsertRequest(ByVal rObjSystemAccess As SystemAccess) As MessageObject

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds Server browse.                                            ---
        '-----------------------------------------------------------------------------------------

        Dim lstSystemAccess As List(Of SystemAccess) = New List(Of SystemAccess)
        Dim objMessage As MessageObject = New MessageObject
        Try

            objMessage = New MessageObject()
            objMessage = InsertRequest(rObjSystemAccess, GeneralManager.GetConnectionString)
            Return objMessage

        Catch ex As Exception
            Return objMessage
            Throw
        End Try

    End Function

    Public Shared Function InsertRequest(ByVal rObjSystemAccess As SystemAccess, ByVal rStrConnString As String, Optional rStrPrefixEmail As String = "") As MessageObject

        '-----------------------------------------------------------------------------------------
        '---  1. This section performs Request insertion.                              ---
        '-----------------------------------------------------------------------------------------

        Dim objLocking As Locking = Nothing
        Dim objMessage As MessageObject = Nothing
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
            rObjSystemAccess.Created_By = IIf(GeneralManager.GetCurrentUserID = "", GeneralManager.GetSystemDesc, GeneralManager.GetCurrentUserID)
            rObjSystemAccess.LastUpdated_By = IIf(GeneralManager.GetCurrentUserID = "", GeneralManager.GetSystemDesc, GeneralManager.GetCurrentUserID)
            rObjSystemAccess.Request_By = IIf(GeneralManager.GetCurrentUserID = "", GeneralManager.GetSystemDesc, GeneralManager.GetCurrentUserID)
            If (rObjSystemAccess.User_Type = "T" Or rObjSystemAccess.User_ID.StartsWith("T")) And rObjSystemAccess.Navigate_Url.Contains("HDPUserBrowse.aspx") = True Then
                strUserType = "T"
                If rObjSystemAccess.User_ID.StartsWith("T") Then rObjSystemAccess.User_ID = rObjSystemAccess.User_ID.Substring(1)
            End If
            Dim objEmployeeOnBehalf As Employee = EmployeeManager.GetEmployee(rObjSystemAccess.Employee_ID, rStrConnString, objMessage)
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

            Dim objSystem As SystemAccess = SystemAccessManager.GetServer(rObjSystemAccess.System_Code, rStrConnString, objMessage)
            If rObjSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval Then
                '---check requester is top mgmt group and app owner
                Dim blnTopMgmtGroup As Boolean = RequestItemManager.CheckTopMgmtGroup(rObjSystemAccess.Employee_ID, GeneralManager.GetCurrentUserID)
                If blnTopMgmtGroup Then
                    If String.Compare(objSystem.Approver1_By, GeneralManager.GetCurrentUserID, True) = 0 Then
                        rObjSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingEffectiveDate            '---skip all approvals
                    Else
                        rObjSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingApplicationOwnerApproval '---skip HOD approval
                    End If
                End If
            End If

            Call SystemAccessDB.InsertRequest(rObjSystemAccess, rStrConnString, objMessage)


            Dim objMessageAction As MessageObject = Nothing
            Dim objApproval As Approval = New Approval

            objApproval.Request_ID = objMessage.ReturnKey
            objApproval.Company_Code = GeneralManager.GetCurrentCompanyCode
            objApproval.Action_By = IIf(GeneralManager.GetCurrentUserID = "", GeneralManager.GetSystemDesc, GeneralManager.GetCurrentUserID)
            If UCase(objApproval.Action_By) = "ADMIN" Then objApproval.Action_By = GeneralManager.GetSystemDesc
            objApproval.Action_Remarks = rObjSystemAccess.Request_Remarks
            objApproval.Emp_ID = rObjSystemAccess.Employee_ID
            If objEmployeeOnBehalf IsNot Nothing Then objApproval.Emp_Name = objEmployeeOnBehalf.Employee_Name
            objApproval.Approver1_ID = objSystem.Approver1_By

            '--- save to RequestAction
            If (String.IsNullOrEmpty(rObjSystemAccess.Previous_Status) Or rObjSystemAccess.Previous_Status = GeneralManager.GetRequestStatusNew) And
                rObjSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingApplicationOwnerApproval Then
                '--- skip HOD approval
                objApproval.Previous_Status = GeneralManager.GetRequestStatusNew
                objApproval.Next_Status = GeneralManager.GetRequestStatusPendingApplicationOwnerApproval
                objApproval.Action_Description = GeneralManager.GetRequestorSubmit  'Resources.Caption.RequestorSubmit
                objMessageAction = ApprovalManager.InsertRequestAction(objApproval, rStrConnString)

            ElseIf (String.IsNullOrEmpty(rObjSystemAccess.Previous_Status) Or rObjSystemAccess.Previous_Status = GeneralManager.GetRequestStatusNew) And
                rObjSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingEffectiveDate Then
                '--- skip HOD & App Owner approvals
                objApproval.Previous_Status = GeneralManager.GetRequestStatusNew
                objApproval.Next_Status = GeneralManager.GetRequestStatusPendingEffectiveDate
                objApproval.Action_Description = GeneralManager.GetRequestorSubmit  'Resources.Caption.RequestorSubmit
                objMessageAction = ApprovalManager.InsertRequestAction(objApproval, rStrConnString)

            ElseIf rObjSystemAccess.Previous_Status = GeneralManager.GetRequestStatusNew And rObjSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingEffectiveDate Then
                '--- HOD request
                objApproval.Previous_Status = GeneralManager.GetRequestStatusNew
                objApproval.Next_Status = GeneralManager.GetRequestStatusPendingEffectiveDate
                objApproval.Action_Description = GeneralManager.GetAccountActivation  'Resources.Caption.AppOwnerApprove
                objMessageAction = ApprovalManager.InsertRequestAction(objApproval, rStrConnString)

            ElseIf rObjSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval Then
                '--- pending HOD approval
                objApproval.Previous_Status = GeneralManager.GetRequestStatusNew
                objApproval.Next_Status = GeneralManager.GetRequestStatusPendingHODApproval
                objApproval.Action_Description = GeneralManager.GetRequestorSubmit  'Resources.Caption.RequestorSubmit
                objMessageAction = ApprovalManager.InsertRequestAction(objApproval, rStrConnString)

            ElseIf rObjSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingEffectiveDate And rObjSystemAccess.Request_Type <> GeneralManager.GetRequestDisable Then
                '--- pending effective date after HOD approved
                objApproval.Previous_Status = GeneralManager.GetRequestStatusPendingHODApproval
                objApproval.Next_Status = GeneralManager.GetRequestStatusPendingEffectiveDate
                objApproval.Action_Description = GeneralManager.GetAccountActivation  'Resources.Caption.AppOwnerApprove
                objMessageAction = ApprovalManager.InsertRequestAction(objApproval, rStrConnString)

            ElseIf rObjSystemAccess.Request_Status = GeneralManager.GetRequestStatusCancelled Then
                '--- requestor cancelled
                objApproval.Previous_Status = GeneralManager.GetRequestStatusNew
                objApproval.Next_Status = GeneralManager.GetRequestStatusCancelled
                objApproval.Action_Description = GeneralManager.GetRequestorCancelled  'Resources.Caption.RequestorCancel
                objMessageAction = ApprovalManager.InsertRequestAction(objApproval)
            Else
                '--- save as draft
                objApproval.Next_Status = GeneralManager.GetRequestStatusNew
                objApproval.Action_Description = GeneralManager.GetRequestorSave  'Resources.Caption.RequestorSave
                objMessageAction = ApprovalManager.InsertRequestAction(objApproval)
            End If


            strUserID = ""
            strUserID = IIf(rObjSystemAccess.User_ID_Value = "", rObjSystemAccess.User_ID, rObjSystemAccess.User_ID_Value)
            If strUserID = "" Then strUserID = rObjSystemAccess.Employee_ID

            Dim objSystemUserManager As BaseUserManager = BaseUserManager.GetInstance(rObjSystemAccess)
            Dim objSystemUser As BaseUser = objSystemUserManager.GetSystemUser(GeneralManager.GetTemporaryTable, strUserType & IIf(rObjSystemAccess.User_ID_Value = "", rObjSystemAccess.User_ID, rObjSystemAccess.User_ID_Value), objMessage, rStrConnString)

            strEmpID = objSystemUser.Employee_ID
            strUserID = objSystemUser.User_ID
            strApprovalForm = objSystemUser.Approval_Form
            If strUserType = "T" And rObjSystemAccess.Navigate_Url.Contains("HDPUserBrowse.aspx") Then strApprovalForm = "HDPT_APPROVALFORM"
            Dim objRequest As SystemAccess = Nothing
            'save approval form

            If (String.IsNullOrEmpty(strEmpID)) Then
                strEmpID = rObjSystemAccess.User_ID
                strUserID = rObjSystemAccess.User_ID
            End If

            If strApprovalForm <> "" Then
                objRequest = SystemAccessManager.GetLastRequest(rObjSystemAccess.System_Code, strEmpID, rObjSystemAccess.Request_Type, strUserType, rStrConnString, objMessage)

                If objRequest IsNot Nothing Then
                    If rObjSystemAccess.Navigate_Url.Contains("Standard3UserBrowse.aspx") Then
                        Dim objExistingUser As Standard3 = Standard3Manager.GetUserByLoginID(rObjSystemAccess.System_Code, "", strEmpID, objMessage)
                        Dim strExistingUserID As Integer = strUserID
                        If Not objExistingUser Is Nothing Then
                            strExistingUserID = objExistingUser.User_ID
                        End If
                        ReportManager.SaveSystemApprovalForm(rObjSystemAccess, strApprovalForm, objRequest.Request_ID, strEmpID, strExistingUserID, rStrConnString)
                    Else
                        ReportManager.SaveSystemApprovalForm(rObjSystemAccess, strApprovalForm, objRequest.Request_ID, strEmpID, strUserID, rStrConnString)
                    End If

                End If
            End If

            'Dim objEmployee As Employee = EmployeeManager.GetEmployee(rObjSystemAccess.Request_By, objMessage)

            '--- Email Notification
            'If rObjSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval Or rObjSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingApplicationOwnerApproval Then
            'Send email User Password
            'strEmailFrom = GeneralManager.GetEmailAddress
            ''--- Get the recepient
            'Dim lstObjApproval As List(Of Approval) = ApprovalManager.GetActiveDelegations(objEmployee.HOD_ID, objMessage)
            'Dim i As Integer
            'For i = 0 To lstObjApproval.Count - 1
            '  objUser = UserManager.GetUser(lstObjApproval(i).Delegatee_ID, objMessage)
            '  If strEmailCC = "" Then
            '    strEmailCC = objUser.Email.Trim
            '  Else
            '    strEmailCC = strEmailCC & ";" & objUser.Email.Trim
            '  End If
            'Next

            'objUser = UserManager.GetUser(objSystemAccess.Approver1_By, objMessage)
            'objUser = UserManager.GetUser(objEmployee.HOD_ID, objMessage)
            'If objUser IsNot Nothing Then
            '  strEmailRecepient = objUser.Email
            '  strApproverName = objUser.User_Name
            ''If objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionTwoLevelOr Then
            ''  objUser = UserManager.GetUser(objSystemAccess.Approver2_By, objMessage)
            ''  strEmailRecepient = strEmailRecepient & ";" & objUser.Email
            ''  strApproverName = strApproverName & " / " & objUser.User_Name
            ''  objDelegation = GetDelegation(objSystemAccess.Approver2_By, objMessage)
            ''  If objDelegation.Delegatee_ID <> "" Then
            ''    objUser = UserManager.GetUser(objDelegation.Delegatee_ID, objMessage)
            ''    strEmailCC = strEmailCC & ";" & objUser.Email
            ''  End If
            ''End If
            'If rObjSystemAccess IsNot Nothing Then


            '  If rObjSystemAccess.Navigate_Url.Contains("RCSUserBrowse.aspx") Then
            '    Dim objRCSTemp As RCS = New RCS()
            '    objRCSTemp = RCSManager.GetUser(rObjSystemAccess.System_Code, GeneralManager.GetTemporaryTable, rObjSystemAccess.User_ID, objMessage)
            '    If Not objRCSTemp Is Nothing Then
            '      rObjSystemAccess.User_ID = objRCSTemp.User_Login_ID
            '    End If
            '  ElseIf rObjSystemAccess.Navigate_Url.Contains("HDPUserBrowse.aspx") Then

            '    Dim objHDPTemp As HDP
            '    If rObjSystemAccess.User_ID.StartsWith("T") = True Then
            '      objHDPTemp = HDPManager.GetTechnician(rObjSystemAccess.System_Code, GeneralManager.GetTemporaryTable, rObjSystemAccess.User_ID.Substring(1), objMessage)
            '    Else
            '      objHDPTemp = HDPManager.GetUser(rObjSystemAccess.System_Code, GeneralManager.GetTemporaryTable, rObjSystemAccess.User_ID, objMessage)
            '    End If

            '    If rObjSystemAccess.User_ID.StartsWith("T") = False Then
            '      If rObjSystemAccess.UserID_Format = "2" Then
            '        rObjSystemAccess.User_ID = objHDPTemp.Employee_ID
            '      End If
            '    Else
            '      rObjSystemAccess.User_ID = objHDPTemp.User_Login_ID
            '    End If
            '    If objHDPTemp.User_Login_ID = "" Then rObjSystemAccess.User_ID = objHDPTemp.Employee_ID

            '    ''If Not objHDPTemp Is Nothing Then
            '    ''  rObjApproval.User_ID = objHDPTemp.User_Login_ID
            '    ''End If
            '  End If
            'Else
            '  'Dim lstApprovalItem As List(Of Approval)
            '  'lstApprovalItem = ApprovalManager.GetApprovalItems(rObjSystemAccess.Request_ID, rObjSystemAccess.User_ID, objMessage, "")
            '  ''If lstApprovalItem.Count > 1 Then Return objMessage
            'End If

            '--- Get the subject
            'strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailUserApprovalSubject")

            ''--- Get the content of the Email template.
            'If GeneralManager.GetApplyEPS Then
            '  strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailUserApprovalMessage_EPS")
            '  Dim objUAMRequest As New UAMRequestParameter
            '  With objUAMRequest
            '    .EmpID = objEmployeeOnBehalf.Employee_ID
            '    .EmpName = objEmployeeOnBehalf.Employee_Name
            '    .RequestNo = rObjSystemAccess.Request_ID
            '    .RequestStatus = rObjSystemAccess.Request_Status
            '    .RequestForm = rObjSystemAccess.Request_ID
            '    .SystemDescription = rObjSystemAccess.System_Description
            '    .RequesterName = objEmployee.Employee_Name
            '  End With
            '  EPSManager.SetEPSEmailLink(strEmailMessage, objUAMRequest, objMessage)
            'Else
            '  strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailUserApprovalMessage")
            'End If

            ''strDomainURL = "http://" & HttpContext.Current.Request.ServerVariables("SERVER_NAME") & HttpContext.Current.Request.ServerVariables("URL").Replace("ApprovalBrowse.aspx", "login.aspx")
            ''strDomainURL = "http://" & HttpContext.Current.Request.ServerVariables("SERVER_NAME") & HttpContext.Current.Request.ServerVariables("URL").Remove(HttpContext.Current.Request.ServerVariables("URL").LastIndexOf("/") + 1) & "login.aspx"
            'strDomainURL = GeneralManager.GetAbsoluteUrl("~/ApprovalBrowse.aspx")

            'Replace the following with actual values
            'strEmailSubject = strEmailSubject.Replace("<UserID>", objEmployeeOnBehalf.Employee_ID)
            'strEmailSubject = strEmailSubject.Replace("<UserName>", objEmployeeOnBehalf.Employee_Name)
            'strEmailMessage = strEmailMessage.Replace("<Approver>", strApproverName)
            'strEmailMessage = strEmailMessage.Replace("<App>", rObjSystemAccess.System_Description)
            'strEmailSubject = strEmailSubject.Replace("<App>", rObjSystemAccess.System_Description)


            'If objRequest IsNot Nothing Then strRequestRefNo = objRequest.Request_ID


            'strEmailMessage = strEmailMessage.Replace("<UserID>", objEmployeeOnBehalf.Employee_ID)
            'strEmailMessage = strEmailMessage.Replace("<RequestRefNo>", strRequestRefNo)
            'strEmailMessage = strEmailMessage.Replace("<RequesterName>", objEmployee.Employee_Name)
            'strEmailMessage = strEmailMessage.Replace("<UserName>", objEmployeeOnBehalf.Employee_Name)
            'strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)

            ''fransisca
            'objApproval = ApprovalManager.GetRequestForm(strRequestRefNo, objMessage)

            'If objApproval IsNot Nothing Then
            '  GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage, objApproval.File_Content, objApproval.File_Name, objApproval.Content_Type, GeneralManager.GetTransTypeRequest, strRequestRefNo)
            'Else
            '  GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeRequest, strRequestRefNo)
            'End If

            'End If

            'End If

            objApproval.User_ID = strUserID
            objApproval.User_Name = objSystemUser.User_Name
            objApproval.System_Description = objSystemUser.System_Description
            objApproval.Approval_Condition_Code = rObjSystemAccess.ApprovalCondition_Code

            If rObjSystemAccess IsNot Nothing Then
                If rObjSystemAccess.Navigate_Url.Contains("RCSUserBrowse.aspx") Then
                    Dim objRCSTemp As RCS = New RCS()
                    objRCSTemp = RCSManager.GetUser(rObjSystemAccess.System_Code, GeneralManager.GetTemporaryTable, rObjSystemAccess.User_ID, objMessage)
                    If Not objRCSTemp Is Nothing Then
                        If rObjSystemAccess.UserID_Format = "1" Then
                            objApproval.User_ID = objRCSTemp.Employee_ID
                        ElseIf rObjSystemAccess.UserID_Format = "2" Then
                            objApproval.User_ID = objRCSTemp.Email
                        Else
                            objApproval.User_ID = IIf(objRCSTemp.User_Login_ID <> "", objRCSTemp.User_Login_ID, objRCSTemp.Employee_ID)
                        End If
                    End If

                ElseIf rObjSystemAccess.Navigate_Url.Contains("HDPUserBrowse.aspx") Then
                    Dim objHDPTemp As HDP
                    Dim strTechID As String = ""
                    If (rObjSystemAccess.User_ID.StartsWith("T") = True Or strUserType = "T") Then
                        strTechID = rObjSystemAccess.User_ID
                        If rObjSystemAccess.User_ID.StartsWith("T") Then strTechID = rObjSystemAccess.User_ID.Substring(1)
                        objHDPTemp = HDPManager.GetTechnician(rObjSystemAccess.System_Code, GeneralManager.GetTemporaryTable, strTechID, objMessage)
                    Else
                        objHDPTemp = HDPManager.GetUser(rObjSystemAccess.System_Code, GeneralManager.GetTemporaryTable, rObjSystemAccess.User_ID, objMessage)
                    End If

                    If rObjSystemAccess.User_ID.StartsWith("T") = False And strUserType <> "T" Then
                        If rObjSystemAccess.UserID_Format = "1" Then
                            objApproval.User_ID = objHDPTemp.Employee_ID
                        ElseIf rObjSystemAccess.UserID_Format = "2" Then
                            objApproval.User_ID = objHDPTemp.Email
                        Else
                            objApproval.User_ID = IIf(objHDPTemp.User_Login_ID <> "", objHDPTemp.User_Login_ID, objHDPTemp.Employee_ID)
                        End If

                    ElseIf strUserType = "T" Then
                        objApproval.User_ID = objHDPTemp.User_Login_ID
                        objRequest.User_Type = strUserType
                    Else
                        objApproval.User_ID = objHDPTemp.User_Login_ID
                    End If
                ElseIf rObjSystemAccess.Navigate_Url.Contains("Standard3UserBrowse.aspx") Then
                    Dim objStandard3Temp As Standard3 = New Standard3()
                    objStandard3Temp = Standard3Manager.GetUser(rObjSystemAccess.System_Code, GeneralManager.GetTemporaryTable, rObjSystemAccess.User_ID, objMessage)
                    If Not objStandard3Temp Is Nothing Then
                        objApproval.User_ID = objStandard3Temp.User_Login_ID
                    End If

                ElseIf rObjSystemAccess.Navigate_Url.Contains("ExternalUserBrowse.aspx") And rObjSystemAccess.System_Description.Contains("Net") Then
                    objApproval.User_ID = objSystemUser.User_ID
                End If

            End If

            If Not (objRequest Is Nothing) Then
                objRequest.System_Description = rObjSystemAccess.System_Description

                If rObjSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval Then
                    SendEmailToHOD(objRequest, objApproval, String.Empty, objMessage)
                ElseIf rObjSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingApplicationOwnerApproval Then
                    SendEmailToApplicationOwner(objRequest, objApproval, String.Empty, objMessage)
                ElseIf rObjSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingEffectiveDate And rObjSystemAccess.Request_Type <> GeneralManager.GetRequestDisable Then
                    ApprovalManager.SendApprovedRequestEmailtoIT_LimitedAdmin(objApproval, objRequest, objMessage, rStrConnString, rStrPrefixEmail)
                End If
            End If



            'If objApproval IsNot Nothing Then
            objMessage.ReturnKey = objApproval.Request_ID
            'Else
            'objMessage.ReturnKey = strRequestRefNo
            'End If

            Return objMessage

        Catch ex As SqlException
            Return objMessage
            Throw
        End Try

    End Function

    'Public Shared Function UpdateRequestStatus(ByVal rObjRequest As SystemAccess, ByVal rStrRemark As String) As MessageObject

    '  '-----------------------------------------------------------------------------------------
    '  '---  1. This section performs Request updating.                              ---
    '  '-----------------------------------------------------------------------------------------

    '  Dim objLocking As Locking = Nothing
    '  Dim objMessage As MessageObject = Nothing
    '  Dim blnAppOwner As Boolean = False
    '  Dim objServer As SystemAccess
    '  Try

    '    objMessage = New MessageObject()
    '    rObjRequest.Action = "UPDATE"
    '    rObjRequest.Company_Code = GeneralManager.GetCurrentCompanyCode

    '    rObjRequest.LastUpdated_By = GeneralManager.GetCurrentUserID


    '    If rObjRequest.Request_Status = GeneralManager.GetRequestStatusPendingApplicationOwnerApproval Then
    '      Dim objSystem As SystemAccess = SystemAccessManager.GetServer(rObjRequest.System_Code, objMessage)
    '      If objSystem.Approver1_By = GeneralManager.GetCurrentUserID Then
    '        blnAppOwner = True
    '        rObjRequest.Request_Status = GeneralManager.GetRequestStatusPendingEffectiveDate
    '      End If
    '    End If

    '    Call SystemAccessDB.UpdateRequestStatus(rObjRequest, objMessage)

    '    Dim objMessageAction As MessageObject = Nothing
    '    Dim objApprovalAction As Approval = New Approval
    '    objApprovalAction.Request_ID = rObjRequest.Request_ID
    '    objApprovalAction.Company_Code = GeneralManager.GetCurrentCompanyCode
    '    objApprovalAction.Action_By = GeneralManager.GetCurrentUserID
    '    If UCase(objApprovalAction.Action_By) = "ADMIN" Then objApprovalAction.Action_By = GeneralManager.GetSystemDesc
    '    objApprovalAction.Action_Remarks = rObjRequest.Remark
    '    objApprovalAction.Next_Status = rObjRequest.Request_Status
    '    objApprovalAction.Previous_Status = rObjRequest.Previous_Status
    '    If rObjRequest.Previous_Status = GeneralManager.GetRequestStatusPendingHODApproval And rObjRequest.Request_Status = GeneralManager.GetRequestStatusPendingApplicationOwnerApproval Then
    '      objApprovalAction.Action_Description = GeneralManager.GetHODApprove  'Resources.Caption.HODApprove
    '    ElseIf rObjRequest.Previous_Status = GeneralManager.GetRequestStatusPendingHODApproval And rObjRequest.Request_Status = GeneralManager.GetRequestStatusPendingEffectiveDate And blnAppOwner = True Then
    '      objApprovalAction.Action_Description = GeneralManager.GetHODApproveAccountActivation  'Resources.Caption.HODAppOwnerApprove
    '    ElseIf rObjRequest.Previous_Status = GeneralManager.GetRequestStatusPendingHODApproval And rObjRequest.Request_Status = GeneralManager.GetRequestStatusPendingEffectiveDate And blnAppOwner = False Then
    '      objApprovalAction.Action_Description = GeneralManager.GetHODApprove  'Resources.Caption.HODApprove
    '    ElseIf rObjRequest.Previous_Status = GeneralManager.GetRequestStatusPendingApplicationOwnerApproval And rObjRequest.Request_Status = GeneralManager.GetRequestStatusPendingEffectiveDate Then
    '      objApprovalAction.Action_Description = GeneralManager.GetAccountActivation  'Resources.Caption.AppOwnerApprove
    '    ElseIf rObjRequest.Previous_Status = GeneralManager.GetRequestStatusPendingHODApproval And rObjRequest.Request_Status = GeneralManager.GetRequestStatusRejected Then
    '      objApprovalAction.Action_Description = GeneralManager.GetHODReject  'Resources.Caption.HODReject
    '    ElseIf rObjRequest.Previous_Status = GeneralManager.GetRequestStatusPendingApplicationOwnerApproval And rObjRequest.Request_Status = GeneralManager.GetRequestStatusRejected Then
    '      objApprovalAction.Action_Description = GeneralManager.GetAccountActivationRejected  'Resources.Caption.AppOwnerReject
    '    ElseIf rObjRequest.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval Then
    '      If objApprovalAction.Previous_Status = "" Then objApprovalAction.Previous_Status = GeneralManager.GetRequestNew
    '      objApprovalAction.Action_Description = GeneralManager.GetRequestorSubmit  'Resources.Caption.RequestorSubmit
    '    ElseIf rObjRequest.Request_Status = GeneralManager.GetRequestStatusCancelled Then
    '      objApprovalAction.Action_Description = GeneralManager.GetRequestorCancelled  'Resources.Caption.RequestorCancel
    '    ElseIf rObjRequest.Request_Status = GeneralManager.GetRequestStatusCompleted Then
    '      objApprovalAction.Action_Description = GeneralManager.GetRequestCompleted  'Resources.Caption.RequestCompleted
    '    ElseIf rObjRequest.Request_Status = GeneralManager.GetRequestStatusNew Then
    '      objApprovalAction.Action_Description = GeneralManager.GetRequestorSave  'Resources.Caption.RequestorSave
    '      objApprovalAction.Previous_Status = ""
    '    End If
    '    objMessageAction = ApprovalManager.InsertRequestAction(objApprovalAction)
    '    objServer = SystemAccessManager.GetServer(rObjRequest.System_Code, objMessage)

    '    Dim strEmailFrom As String
    '    Dim strEmailRecipient As String = ""
    '    Dim strEmailCC As String = ""
    '    Dim strEmailSubject As String
    '    Dim strEmailMessage As String
    '    Dim strPassword As String = ""
    '    Dim strDomainURL As String = ""
    '    Dim rStrEffectiveDate As String = ""
    '    Dim rStrEffectiveTime As String = ""
    '    Dim strEmpID As String = ""
    '    Dim strUserID As String = ""
    '    Dim strLoginID As String = ""
    '    Dim strEmailLimitedAdmin As String = ""

    '    Dim rStrRequestStatus As String = ""
    '    Dim objUser As User
    '    Dim objUser2 As User
    '    Dim objRequesterInfo As Employee

    '    Dim strApprovalForm As String = ""
    '    Dim objApprovalForm As Approval = New Approval()
    '    Dim objSystemUserManager As BaseUserManager = BaseUserManager.GetInstance(objServer)
    '    Dim strTech As String = IIf(rObjRequest.User_Type = "T", "T", "")
    '    Dim objSystemUser As BaseUser = objSystemUserManager.GetSystemUser(GeneralManager.GetTemporaryTable, strTech & rObjRequest.Employee_ID, objMessage)
    '    'If objSystemUser.Employee_ID = "" Then objSystemUser = objSystemUserManager.GetSystemUser(GeneralManager.GetTemporaryTable, rObjRequest.User_ID, objMessage)
    '    'If objSystemUser.Employee_ID = "" And objServer.Navigate_Url = "ExternalUserBrowse.aspx" Then objSystemUser = ExternalManager.GetUserByEmployeeID(objServer.System_Code, GeneralManager.GetTemporaryTable, rObjRequest.Employee_ID, objMessage)
    '    If objSystemUser Is Nothing And objServer.Navigate_Url = "EPSUserBrowse.aspx" Then
    '      Dim epsUserID As String = EPSManager.GetUserID(objServer.System_Code, GeneralManager.GetTemporaryTable, rObjRequest.Employee_ID, objMessage)
    '      rObjRequest.User_ID = epsUserID
    '    ElseIf objSystemUser Is Nothing And objServer.Navigate_Url = "RCSUserBrowse.aspx" Then
    '      Dim rcsUserID As String = RCSManager.GetUserIDByEmployeeID(objServer.System_Code, rObjRequest.Employee_ID, objMessage)
    '      rObjRequest.User_ID = rcsUserID
    '    End If
    '    If objSystemUser Is Nothing Then objSystemUser = objSystemUserManager.GetSystemUser(GeneralManager.GetTemporaryTable, strTech & rObjRequest.User_ID, objMessage)
    '    If objSystemUser Is Nothing And objServer.Navigate_Url = "ExternalUserBrowse.aspx" Then
    '      objSystemUser = ExternalManager.GetUserByEmployeeID(objServer.System_Code, GeneralManager.GetTemporaryTable, rObjRequest.Employee_ID, objMessage)
    '    ElseIf objSystemUser IsNot Nothing Then
    '      If objSystemUser.Employee_ID = "" And objServer.Navigate_Url = "ExternalUserBrowse.aspx" Then objSystemUser = ExternalManager.GetUserByEmployeeID(objServer.System_Code, GeneralManager.GetTemporaryTable, rObjRequest.Employee_ID, objMessage)
    '    End If
    '    If objSystemUser IsNot Nothing And rObjRequest.Request_Status <> GeneralManager.GetRequestStatusCompleted Then
    '      strApprovalForm = objSystemUser.Approval_Form
    '      ReportManager.SaveSystemApprovalForm(objServer, strApprovalForm, rObjRequest.Request_ID, objSystemUser.Employee_ID, objSystemUser.User_ID)
    '    End If

    '    rStrRequestStatus = rObjRequest.Request_Status

    '    Dim strHODID As String = "-"
    '    Dim strHODName As String = "-"
    '    Dim strHODDate As String = "-"
    '    Dim strHODRemark As String = "-"
    '    Dim strTopManagementID As String = "-"
    '    Dim strTopManagementName As String = "-"
    '    Dim strTopManagementDate As String = "-"
    '    Dim strTopManagementRemark As String = "-"

    '    Dim objApproval As Approval = ApprovalManager.GetOutstandingApproval("System", rObjRequest.Request_ID, objMessage)
    '    Dim lstApprovalAction As List(Of Approval) = ApprovalManager.GetRequestActions(rObjRequest.Request_ID, objMessage, "")
    '    For Each objApprovalAction In lstApprovalAction
    '      If rObjRequest.Request_Status = GeneralManager.GetRequestStatusNew Or rObjRequest.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval Then
    '        Exit For
    '      End If
    '      If objApprovalAction.Previous_Status = GeneralManager.GetRequestStatusPendingHODApproval Then
    '        If objApprovalAction.Next_Status = GeneralManager.GetRequestStatusPendingEffectiveDate Then
    '          strHODID = objApprovalAction.Action_By
    '          strHODName = objApprovalAction.Action_ByName
    '          strHODDate = objApprovalAction.Action_Date
    '          strHODRemark = objApprovalAction.Action_Remarks
    '          strTopManagementID = objApprovalAction.Action_By
    '          strTopManagementName = objApprovalAction.Action_ByName
    '          strTopManagementDate = objApprovalAction.Action_Date
    '          strTopManagementRemark = objApprovalAction.Action_Remarks
    '          Exit For
    '        Else
    '          strHODID = objApprovalAction.Action_By
    '          strHODName = objApprovalAction.Action_ByName
    '          strHODDate = objApprovalAction.Action_Date
    '          strHODRemark = objApprovalAction.Action_Remarks
    '        End If
    '      ElseIf objApprovalAction.Previous_Status = GeneralManager.GetRequestStatusPendingApplicationOwnerApproval And strHODID = "-" Then
    '        strTopManagementID = objApprovalAction.Action_By
    '        strTopManagementName = objApprovalAction.Action_ByName
    '        strTopManagementDate = objApprovalAction.Action_Date
    '        strTopManagementRemark = objApprovalAction.Action_Remarks
    '      End If
    '    Next

    '    'objApproval = GetApproval(rLngUnikey, objMessage)
    '    Dim objEmployeeInfo As Employee = EmployeeManager.GetEmployee(rObjRequest.Employee_ID, objMessage)
    '    Dim objEmployee As Employee = EmployeeManager.GetEmployee(rObjRequest.Request_By, objMessage)

    '    Dim objHODUser As User = UserManager.GetUser(objEmployee.HOD_ID, objMessage)
    '    If rObjRequest.Request_By <> objEmployeeInfo.ReportingTo_ID And rObjRequest.Request_By <> objEmployeeInfo.HOD_ID And rObjRequest.Request_By <> rObjRequest.Employee_ID Then
    '      objHODUser = UserManager.GetUser(objEmployeeInfo.Employee_ID, objMessage)
    '    End If
    '    If objHODUser Is Nothing Then objHODUser = New User()

    '    Dim blnDelegate As Boolean = False
    '    Dim strDelegatees As String = ""

    '    '--- Prepare Delegatees & HOD
    '    Dim lstObjApproval As List(Of Approval) = ApprovalManager.GetActiveDelegations(objEmployee.HOD_ID, objMessage)
    '    blnDelegate = IIf(lstObjApproval.Count > 0, True, False)
    '    For i = 0 To lstObjApproval.Count - 1
    '      objUser = UserManager.GetUser(lstObjApproval(i).Delegatee_ID, objMessage)
    '      If strDelegatees = "" Then
    '        strDelegatees = objUser.Email.Trim
    '      Else
    '        strDelegatees = strDelegatees & ";" & objUser.Email.Trim
    '      End If
    '    Next


    '    If rStrRequestStatus = GeneralManager.GetRequestStatusPendingHODApproval Then

    '      Dim strApproverName As String = ""
    '      '--- Send email request for approval to the hod approver
    '      '--- Get the from
    '      strEmailFrom = GeneralManager.GetEmailAddress
    '      '--- Get Delegatees & HOD
    '      If (blnDelegate) Then strEmailCC = strDelegatees
    '      'If strEmailCC = "" Then
    '      '  strEmailCC = objHODUser.Email
    '      'Else
    '      '  strEmailCC = strEmailCC & ";" & objHODUser.Email
    '      'End If
    '      Dim objEmployeeChecking As Employee = EmployeeManager.GetEmployee(objSystemUser.Employee_ID, objMessage)
    '      If objEmployeeChecking IsNot Nothing Then
    '        If objEmployee.Employee_ID <> objEmployee.ReportingTo_ID And objEmployee.Employee_ID = objEmployeeChecking.HOD_ID Then
    '          objUser = UserManager.GetUser(objEmployeeChecking.ReportingTo_ID, objMessage)
    '          If objUser IsNot Nothing Then
    '            If strEmailCC = "" Then
    '              strEmailCC = objUser.Email & ";" & objHODUser.Email
    '            Else
    '              strEmailCC = strEmailCC & ";" & objUser.Email & ";" & objHODUser.Email
    '            End If
    '          End If
    '        End If
    '      End If


    '      objUser = UserManager.GetUser(objEmployee.HOD_ID, objMessage)
    '      If objUser IsNot Nothing Then
    '        strEmailRecipient = objUser.Email
    '        strApproverName = objUser.User_Name

    '        '--- Get the subject
    '        strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailUserApprovalSubject")

    '        '--- Get the content of the Email template.
    '        If GeneralManager.GetApplyEPS Then
    '          strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailUserApprovalMessage_EPS")
    '          Dim objUAMRequest As New UAMRequestParameter
    '          With objUAMRequest
    '            .EmpID = objApproval.Emp_ID
    '            .EmpName = objApproval.Emp_Name
    '            .RequestNo = rObjRequest.Request_ID
    '            .RequestStatus = rStrRequestStatus
    '            .RequestForm = rObjRequest.Request_ID
    '            .SystemDescription = objServer.System_Description
    '            .RequesterName = objEmployee.Employee_Name
    '          End With
    '          EPSManager.SetEPSEmailLink(strEmailMessage, objUAMRequest, objMessage)
    '        Else
    '          strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailUserApprovalMessage")
    '        End If

    '        'strDomainURL = "http://" & HttpContext.Current.Request.ServerVariables("SERVER_NAME") & HttpContext.Current.Request.ServerVariables("URL").Remove(HttpContext.Current.Request.ServerVariables("URL").LastIndexOf("/") + 1) & "login.aspx"
    '        strDomainURL = GeneralManager.GetAbsoluteUrl("~/ApprovalBrowse.aspx")

    '        If objServer.Navigate_Url.Contains("RCSUserBrowse.aspx") Or objServer.Navigate_Url.Contains("HDPUserBrowse.aspx") Then
    '          objApproval.User_ID = strLoginID
    '        End If
    '        'Replace the following with actual values

    '        strEmailSubject = strEmailSubject.Replace("<App>", objServer.System_Description)
    '        strEmailSubject = strEmailSubject.Replace("<UserID>", objApproval.Emp_ID)
    '        strEmailSubject = strEmailSubject.Replace("<UserName>", objApproval.Emp_Name)
    '        strEmailMessage = strEmailMessage.Replace("<Approver>", strApproverName)
    '        strEmailMessage = strEmailMessage.Replace("<App>", objServer.System_Description)
    '        If objSystemUser IsNot Nothing And objServer.System_Description.ToLower.Contains("net") Then
    '          strEmailMessage = strEmailMessage.Replace("<UserID>", objSystemUser.User_ID)
    '        Else
    '          strEmailMessage = strEmailMessage.Replace("<UserID>", objApproval.Emp_ID)
    '        End If
    '        strEmailMessage = strEmailMessage.Replace("<UserName>", objApproval.Emp_Name)
    '        strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)
    '        strEmailMessage = strEmailMessage.Replace("<RequesterName>", objEmployee.Employee_Name)
    '        'strEmailCC = strEmailCC & ";" & strEmailLimitedAdmin

    '        'fransisca
    '        objApprovalForm = Nothing
    '        objApprovalForm = ApprovalManager.GetRequestForm(rObjRequest.Request_ID, objMessage)
    '        If objApprovalForm IsNot Nothing Then
    '          GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecipient, "", strEmailCC, strEmailSubject, strEmailMessage, objApprovalForm.File_Content, objApprovalForm.File_Name, objApprovalForm.Content_Type, GeneralManager.GetTransTypeRequest, rObjRequest.Request_ID)
    '        Else
    '          GeneralManager.SendEmail(strEmailFrom, strEmailRecipient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeRequest, rObjRequest.Request_ID)
    '        End If
    '      End If

    '    ElseIf rStrRequestStatus = GeneralManager.GetRequestStatusPendingApplicationOwnerApproval Or rStrRequestStatus = GeneralManager.GetRequestStatusPendingEffectiveDate Then
    '      'If objApproval.HODApprover_By = "" And objApproval.HODApprover_ID <> objApproval.Approver1_ID Then
    '      If blnAppOwner = False And rStrRequestStatus = GeneralManager.GetRequestStatusPendingApplicationOwnerApproval Then

    '        'Send e-Mail for first Approver
    '        Dim strApproverName As String = ""
    '        '--- Send email request for approval to the first approver
    '        '--- Get the from
    '        strEmailFrom = GeneralManager.GetEmailAddress
    '        '--- CC Delegatees first approver
    '        Dim lstObjDelegateeApprover1 As List(Of Approval) = ApprovalManager.GetActiveDelegations(objApproval.Approver1_ID, objMessage)
    '        Dim strDelegateesApprover1 As String = ""
    '        For i = 0 To lstObjDelegateeApprover1.Count - 1
    '          objUser = UserManager.GetUser(lstObjDelegateeApprover1(i).Delegatee_ID, objMessage)
    '          If strDelegateesApprover1 = "" Then
    '            strDelegateesApprover1 = objUser.Email.Trim
    '          Else
    '            strDelegateesApprover1 = strDelegateesApprover1 & ";" & objUser.Email.Trim
    '          End If
    '        Next
    '        strEmailCC = ""
    '        strEmailCC = strDelegateesApprover1
    '        strEmailCC = strEmailCC & ";" & objHODUser.Email
    '        Dim objRequester As Employee = EmployeeManager.GetEmployee(rObjRequest.Request_By, objMessage)
    '        objUser = UserManager.GetUser(objApproval.Approver1_ID, objMessage)
    '        If objUser IsNot Nothing Then
    '          strEmailRecipient = objUser.Email
    '          strApproverName = objUser.User_Name
    '          If objServer.ApprovalCondition_Code = GeneralManager.GetConditionTwoLevelOr Then
    '            objUser = UserManager.GetUser(objApproval.Approver2_ID, objMessage)
    '            strEmailRecipient = strEmailRecipient & ";" & objUser.Email
    '            strApproverName = strApproverName & " / " & objUser.User_Name
    '            '--- CC Delegatees & HOD
    '            If (blnDelegate) Then strEmailCC = strDelegatees
    '            If strEmailCC = "" Then
    '              strEmailCC = objHODUser.Email
    '            Else
    '              strEmailCC = strEmailCC & ";" & objHODUser.Email
    '            End If

    '          End If

    '          '--- Get the subject
    '          strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailUserApprovalSubject")

    '          '--- Get the content of the Email template.
    '          If GeneralManager.GetApplyEPS Then
    '            strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailUserApprovalMessage_EPS")
    '            Dim objUAMRequest As New UAMRequestParameter
    '            With objUAMRequest
    '              .EmpID = objApproval.Emp_ID
    '              .EmpName = objApproval.Emp_Name
    '              .RequestNo = rObjRequest.Request_ID
    '              .RequestStatus = rStrRequestStatus
    '              .RequestForm = rObjRequest.Request_ID
    '              .SystemDescription = objServer.System_Description
    '              .RequesterName = objRequester.Employee_Name
    '            End With
    '            EPSManager.SetEPSEmailLink(strEmailMessage, objUAMRequest, objMessage)
    '          Else
    '            strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailUserApprovalMessage")
    '          End If

    '          'strDomainURL = "http://" & HttpContext.Current.Request.ServerVariables("SERVER_NAME") & HttpContext.Current.Request.ServerVariables("URL").Remove(HttpContext.Current.Request.ServerVariables("URL").LastIndexOf("/") + 1) & "login.aspx"
    '          strDomainURL = GeneralManager.GetAbsoluteUrl("~/Login.aspx")
    '          If objServer.Navigate_Url.Contains("RCSUserBrowse.aspx") Or objServer.Navigate_Url.Contains("HDPUserBrowse.aspx") Then
    '            objApproval.User_ID = strLoginID
    '          End If

    '          'Replace the following with actual values
    '          strEmailSubject = strEmailSubject.Replace("<App>", objServer.System_Description)
    '          strEmailSubject = strEmailSubject.Replace("<UserID>", objApproval.Emp_ID)
    '          strEmailSubject = strEmailSubject.Replace("<UserName>", objApproval.Emp_Name)
    '          strEmailMessage = strEmailMessage.Replace("<Approver>", strApproverName)
    '          strEmailMessage = strEmailMessage.Replace("<App>", objServer.System_Description)
    '          If objSystemUser IsNot Nothing And objServer.System_Description.ToLower.Contains("net") Then
    '            strEmailMessage = strEmailMessage.Replace("<UserID>", objSystemUser.User_ID)
    '          Else
    '            strEmailMessage = strEmailMessage.Replace("<UserID>", objApproval.Emp_ID)
    '          End If
    '          strEmailMessage = strEmailMessage.Replace("<UserName>", objApproval.Emp_Name)
    '          strEmailMessage = strEmailMessage.Replace("<RequesterName>", objRequester.Employee_Name)
    '          strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)
    '          'strEmailCC = strEmailCC & ";" & strEmailLimitedAdmin

    '          'fransisca
    '          objApprovalForm = Nothing
    '          objApprovalForm = ApprovalManager.GetRequestForm(rObjRequest.Request_ID, objMessage)
    '          If objApprovalForm IsNot Nothing Then
    '            GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecipient, "", strEmailCC, strEmailSubject, strEmailMessage, objApprovalForm.File_Content, objApprovalForm.File_Name, objApprovalForm.Content_Type, GeneralManager.GetTransTypeRequest, rObjRequest.Request_ID)
    '          Else
    '            GeneralManager.SendEmail(strEmailFrom, strEmailRecipient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeRequest, rObjRequest.Request_ID)
    '          End If
    '        End If
    '        strEmailCC = ""

    '      ElseIf objServer.ApprovalCondition_Code = GeneralManager.GetConditionTwoLevelAnd Then

    '        'Send e-Mail for second approver
    '        strEmailFrom = GeneralManager.GetEmailAddress
    '        '--- CC second approver
    '        Dim lstObjDelegateeApprover2 As List(Of Approval) = ApprovalManager.GetActiveDelegations(objApproval.Approver2_ID, objMessage)
    '        Dim strDelegateesApprover2 As String = ""
    '        For i = 0 To lstObjApproval.Count - 1
    '          objUser = UserManager.GetUser(lstObjApproval(i).Delegatee_ID, objMessage)
    '          If strDelegateesApprover2 = "" Then
    '            strDelegateesApprover2 = objUser.Email.Trim
    '          Else
    '            strDelegateesApprover2 = strDelegateesApprover2 & ";" & objUser.Email.Trim
    '          End If
    '        Next

    '        strEmailCC = ""
    '        strEmailCC = strDelegateesApprover2


    '        Dim objRequester = EmployeeManager.GetEmployee(rObjRequest.Request_By, objMessage)

    '        objUser = UserManager.GetUser(objApproval.Approver2_ID, objMessage)
    '        strEmailRecipient = objUser.Email

    '        '--- Get the subject
    '        strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailUserApprovalTwoSubject")

    '        '--- Get the content of the Email template.
    '        If GeneralManager.GetApplyEPS Then
    '          strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailUserApprovalTwoMessage_EPS")
    '          Dim objUAMRequest As New UAMRequestParameter
    '          With objUAMRequest
    '            .EmpID = objApproval.Emp_ID
    '            .EmpName = objApproval.Emp_Name
    '            .RequestNo = rObjRequest.Request_ID
    '            .RequestStatus = rStrRequestStatus
    '            .RequestForm = rObjRequest.Request_ID
    '            .SystemDescription = objServer.System_Description
    '            .RequesterName = objRequester.Employee_Name
    '          End With
    '          EPSManager.SetEPSEmailLink(strEmailMessage, objUAMRequest, objMessage)
    '        Else
    '          strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailUserApprovalTwoMessage")
    '        End If

    '        'strDomainURL = "http://" & HttpContext.Current.Request.ServerVariables("SERVER_NAME") & HttpContext.Current.Request.ServerVariables("URL").Remove(HttpContext.Current.Request.ServerVariables("URL").LastIndexOf("/") + 1) & "login.aspx"
    '        strDomainURL = GeneralManager.GetAbsoluteUrl("~/Login.aspx")
    '        If objServer.Navigate_Url.Contains("RCSUserBrowse.aspx") Or objServer.Navigate_Url.Contains("HDPUserBrowse.aspx") Then
    '          objApproval.User_ID = strLoginID
    '        End If

    '        'Replace the following with actual values
    '        strEmailSubject = strEmailSubject.Replace("<App>", objApproval.System_Description)
    '        strEmailSubject = strEmailSubject.Replace("<UserID>", objApproval.Emp_ID)
    '        strEmailSubject = strEmailSubject.Replace("<UserName>", objApproval.Emp_Name)
    '        strEmailMessage = strEmailMessage.Replace("<Approver>", objUser.User_Name)
    '        strEmailMessage = strEmailMessage.Replace("<App>", objApproval.System_Description)
    '        If objSystemUser IsNot Nothing And objServer.System_Description.ToLower.Contains("net") Then
    '          strEmailMessage = strEmailMessage.Replace("<UserID>", objSystemUser.User_ID)
    '        Else
    '          strEmailMessage = strEmailMessage.Replace("<UserID>", objApproval.User_ID)
    '        End If
    '        strEmailMessage = strEmailMessage.Replace("<UserName>", objApproval.Emp_Name)
    '        objUser = UserManager.GetUser(GeneralManager.GetCurrentUserID, objMessage)
    '        strEmailMessage = strEmailMessage.Replace("<Approver1ID>", objUser.User_Name)
    '        strEmailMessage = strEmailMessage.Replace("<Approver1Date>", Format(Date.Now, GeneralManager.GetDateTimeReadOnlyFormatConfig))
    '        strEmailMessage = strEmailMessage.Replace("<Approver1Remark>", rStrRemark)
    '        strEmailMessage = strEmailMessage.Replace("<RequesterName>", objRequester.Employee_Name)
    '        strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)
    '        'If objSystemAccess.Navigate_Url.Contains("ICPUserBrowse.aspx") = False Then
    '        'strEmailCC = strEmailCC & ";" & strEmailLimitedAdmin

    '        'fransisca
    '        objApprovalForm = Nothing
    '        objApprovalForm = ApprovalManager.GetRequestForm(rObjRequest.Request_ID, objMessage)
    '        If objApprovalForm IsNot Nothing Then
    '          GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecipient, "", strEmailCC, strEmailSubject, strEmailMessage, objApprovalForm.File_Content, objApprovalForm.File_Name, objApprovalForm.Content_Type, GeneralManager.GetTransTypeRequest, rObjRequest.Request_ID)
    '        Else
    '          GeneralManager.SendEmail(strEmailFrom, strEmailRecipient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeRequest, rObjRequest.Request_ID)
    '        End If

    '        'End If


    '      End If

    '      'Send Email to Requester (Approved Request)

    '      Dim strHODApproverName As String = ""
    '      Dim strApprover1Name As String = ""
    '      Dim strApprover2Name As String = ""
    '      Dim strRequester As String = ""

    '      strEmailFrom = GeneralManager.GetEmailAddress
    '      '--- Get the recepient

    '      objRequesterInfo = EmployeeManager.GetEmployee(rObjRequest.Request_By, objMessage)
    '      strEmailRecipient = objRequesterInfo.Email
    '      strRequester = objRequesterInfo.Employee_Name

    '      '--- Get Delegatees & HOD
    '      'If (blnDelegate) Then strEmailCC = strDelegatees
    '      'If strEmailCC = "" Then
    '      '  strEmailCC = objHODUser.Email
    '      'Else
    '      '  strEmailCC = strEmailCC & ";" & objHODUser.Email
    '      'End If
    '      If rObjRequest IsNot Nothing Then
    '        Dim objEmployeeChecking As Employee = EmployeeManager.GetEmployee(rObjRequest.Employee_ID, objMessage)
    '        If objEmployeeChecking IsNot Nothing Then
    '          If objEmployee.Employee_ID <> objEmployee.ReportingTo_ID And objEmployee.Employee_ID = objEmployeeChecking.HOD_ID Then
    '            objUser = UserManager.GetUser(objEmployeeChecking.ReportingTo_ID, objMessage)
    '            If objUser IsNot Nothing Then
    '              If strEmailCC = "" Then
    '                strEmailCC = objUser.Email '& ";" & objHODUser.Email
    '              Else
    '                strEmailCC = strEmailCC & ";" & objUser.Email '& ";" & objHODUser.Email
    '              End If
    '            End If
    '          End If
    '        End If
    '      End If


    '      '--- Get the subject
    '      strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailRequesterApprovedSubject")
    '      '--- Get the content of the Email template.
    '      strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailRequesterApprovedMessage")

    '      If objServer.Navigate_Url.Contains("RCSUserBrowse.aspx") Or objServer.Navigate_Url.Contains("HDPUserBrowse.aspx") Then
    '        objApproval.User_ID = strLoginID
    '      End If


    '      'Replace the following with actual values
    '      strEmailSubject = strEmailSubject.Replace("<App>", objApproval.System_Description)
    '      strEmailSubject = strEmailSubject.Replace("<UserID>", objApproval.Emp_ID)
    '      strEmailSubject = strEmailSubject.Replace("<UserName>", objApproval.Emp_Name)
    '      strEmailMessage = strEmailMessage.Replace("<Requester>", strRequester)
    '      strEmailMessage = strEmailMessage.Replace("<App>", objApproval.System_Description)
    '      If objSystemUser IsNot Nothing And objServer.System_Description.ToLower.Contains("net") Then
    '        strEmailMessage = strEmailMessage.Replace("<UserID>", objSystemUser.User_ID)
    '      Else
    '        strEmailMessage = strEmailMessage.Replace("<UserID>", objApproval.Emp_ID)
    '      End If
    '      strEmailMessage = strEmailMessage.Replace("<UserName>", objApproval.Emp_Name)
    '      objUser = UserManager.GetUser(GeneralManager.GetCurrentUserID, objMessage)
    '      'strEmailMessage = strEmailMessage.Replace("<Approver>", objUser.User_Name)
    '      If objServer.ApprovalCondition_Code = GeneralManager.GetConditionOneLevel And blnAppOwner = True Then



    '        'HOD Approval + APplicaiton owner approval (same person)

    '        objUser = UserManager.GetUser(objApproval.HODApprover_ID, objMessage)
    '        objUser2 = UserManager.GetUser(objApproval.HODDelegatee_ID, objMessage)
    '        If objApproval.HODDelegatee_ID <> "" And objApproval.HODDelegatee_ID <> objApproval.HODApprover_ID Then
    '          strHODApproverName = objUser.User_Name + " (via " + objUser2.User_Name + ")"
    '        ElseIf objUser IsNot Nothing Then
    '          strHODApproverName = objUser.User_Name
    '        End If

    '        strEmailMessage = strEmailMessage.Replace("<ApproverInfo>", GeneralManager.GetGlobalResourceObject("Message", "EmailHODApproverInfo", GeneralManager.GetENLanguage) & GeneralManager.GetGlobalResourceObject("Message", "EmailFirstLevelApproverInfo", GeneralManager.GetENLanguage))
    '        strEmailMessage = strEmailMessage.Replace("<ApproverInfo2>", GeneralManager.GetGlobalResourceObject("Message", "EmailHODApproverInfo") & GeneralManager.GetGlobalResourceObject("Message", "EmailFirstLevelApproverInfo"))
    '        strEmailMessage = strEmailMessage.Replace("<HODApproverID>", strHODApproverName)
    '        strEmailMessage = strEmailMessage.Replace("<HODApproverDate>", Format(Date.Now, GeneralManager.GetDateTimeReadOnlyFormatConfig))
    '        strEmailMessage = strEmailMessage.Replace("<HODApproverRemark>", rStrRemark)

    '        objUser = UserManager.GetUser(objApproval.Approver1_ID, objMessage)
    '        objUser2 = UserManager.GetUser(objApproval.Delegatee1_ID, objMessage)
    '        If objApproval.Delegatee1_ID <> "" And objApproval.Delegatee1_ID <> objApproval.Approver1_ID Then
    '          strApprover1Name = objUser.User_Name + " (via " + objUser2.User_Name + ")"
    '        ElseIf objUser IsNot Nothing Then
    '          strApprover1Name = objUser.User_Name
    '        End If

    '        strEmailMessage = strEmailMessage.Replace("<Approver1ID>", strApprover1Name)
    '        strEmailMessage = strEmailMessage.Replace("<Approver1Date>", Format(Date.Now, GeneralManager.GetDateTimeReadOnlyFormatConfig))
    '        strEmailMessage = strEmailMessage.Replace("<Approver1Remark>", rStrRemark)

    '        'fransisca add notification to IT
    '        ApprovalManager.SendApprovedRequestEmailtoIT_LimitedAdmin(objApproval, rObjRequest, objMessage)

    '      ElseIf rStrRequestStatus = GeneralManager.GetRequestStatusPendingApplicationOwnerApproval Then


    '        'HOD Approval only  
    '        objUser = UserManager.GetUser(objApproval.HODApprover_ID, objMessage)
    '        objUser2 = UserManager.GetUser(objApproval.HODDelegatee_ID, objMessage)
    '        If objApproval.HODDelegatee_ID <> "" And objApproval.HODDelegatee_ID <> objApproval.HODApprover_ID Then
    '          strHODApproverName = objUser.User_Name + " (via " + objUser2.User_Name + ")"
    '        ElseIf objUser IsNot Nothing Then
    '          strHODApproverName = objUser.User_Name
    '        End If

    '        strEmailMessage = strEmailMessage.Replace("<ApproverInfo>", GeneralManager.GetGlobalResourceObject("Message", "EmailHODApproverInfo", GeneralManager.GetENLanguage) & GeneralManager.GetGlobalResourceObject("Message", "EmailWaitSecondApprover", GeneralManager.GetENLanguage))
    '        strEmailMessage = strEmailMessage.Replace("<ApproverInfo2>", GeneralManager.GetGlobalResourceObject("Message", "EmailHODApproverInfo") & GeneralManager.GetGlobalResourceObject("Message", "EmailWaitSecondApprover"))
    '        strEmailMessage = strEmailMessage.Replace("<HODApproverID>", strHODApproverName)
    '        strEmailMessage = strEmailMessage.Replace("<HODApproverDate>", Format(Date.Now, GeneralManager.GetDateTimeReadOnlyFormatConfig))
    '        strEmailMessage = strEmailMessage.Replace("<HODApproverRemark>", rStrRemark)


    '        'ElseIf rStrRequestStatus = GeneralManager.GetRequestStatusPendingTopManagementApproval Then

    '        '  '2level approval - and, wait for second level
    '        '  objUser = UserManager.GetUser(objApproval.HODApprover_ID, objMessage)
    '        '  objUser2 = UserManager.GetUser(objApproval.HODDelegatee_ID, objMessage)
    '        '  If objApproval.HODDelegatee_ID <> "" And objApproval.HODDelegatee_ID <> objApproval.HODApprover_ID Then
    '        '    strHODApproverName = objUser.User_Name + " (via " + objUser2.User_Name + ")"
    '        '  ElseIf objUser IsNot Nothing Then
    '        '    strHODApproverName = objUser.User_Name
    '        '  End If
    '        '  strEmailMessage = strEmailMessage.Replace("<ApproverInfo>", GeneralManager.GetGlobalResourceObject("Message","EmailHODApproverInfo") & GeneralManager.GetGlobalResourceObject("Message","EmailFirstLevelApproverInfo") & GeneralManager.GetGlobalResourceObject("Message","EmailWaitSecondApprover"))
    '        '  strEmailMessage = strEmailMessage.Replace("<HODApproverID>", strHODApproverName)
    '        '  strEmailMessage = strEmailMessage.Replace("<HODApproverDate>", objApproval.HODApprover_Date)
    '        '  strEmailMessage = strEmailMessage.Replace("<HODApproverRemark>", objApproval.HODApprover_Remark)

    '        '  objUser = UserManager.GetUser(objApproval.Approver1_ID, objMessage)
    '        '  objUser2 = UserManager.GetUser(objApproval.Delegatee1_ID, objMessage)
    '        '  If objApproval.Delegatee1_ID <> "" And objApproval.Delegatee1_ID <> objApproval.Approver1_ID Then
    '        '    strApprover1Name = objUser.User_Name + " (via " + objUser2.User_Name + ")"
    '        '  ElseIf objUser IsNot Nothing Then
    '        '    strApprover1Name = objUser.User_Name
    '        '  End If
    '        '  strEmailMessage = strEmailMessage.Replace("<Approver1ID>", strApprover1Name)
    '        '  strEmailMessage = strEmailMessage.Replace("<Approver1Date>", Format(Date.Now, GeneralManager.GetDateTimeReadOnlyFormatConfig))
    '        '  strEmailMessage = strEmailMessage.Replace("<Approver1Remark>", rStrRemark)

    '        '  'fransisca add notification to IT
    '        '  ApprovalManager.SendApprovedRequestEmailtoIT_LimitedAdmin(objApproval, rObjRequest, objMessage)

    '        'ElseIf objServer.ApprovalCondition_Code = GeneralManager.GetConditionTwoLevelAnd And rStrRequestStatus = GeneralManager.GetRequestStatusPendingEffectiveDate Then


    '        '  '2level approval - and, finish for both level
    '        '  objUser = UserManager.GetUser(objApproval.HODApprover_ID, objMessage)
    '        '  objUser2 = UserManager.GetUser(objApproval.HODDelegatee_ID, objMessage)
    '        '  If objApproval.HODDelegatee_ID <> "" And objApproval.HODDelegatee_ID <> objApproval.HODApprover_ID Then
    '        '    strHODApproverName = objUser.User_Name + " (via " + objUser2.User_Name + ")"
    '        '  ElseIf objUser IsNot Nothing Then
    '        '    strHODApproverName = objUser.User_Name
    '        '  End If
    '        '  strEmailMessage = strEmailMessage.Replace("<ApproverInfo>", GeneralManager.GetGlobalResourceObject("Message","EmailHODApproverInfo") & GeneralManager.GetGlobalResourceObject("Message","EmailFirstLevelApproverInfo") & GeneralManager.GetGlobalResourceObject("Message","EmailSecondLevelApproverInfo"))
    '        '  strEmailMessage = strEmailMessage.Replace("<HODApproverID>", strHODApproverName)
    '        '  strEmailMessage = strEmailMessage.Replace("<HODApproverDate>", objApproval.HODApprover_Date)
    '        '  strEmailMessage = strEmailMessage.Replace("<HODApproverRemark>", objApproval.HODApprover_Remark)

    '        '  objUser = UserManager.GetUser(objApproval.Approver1_ID, objMessage)
    '        '  objUser2 = UserManager.GetUser(objApproval.Delegatee1_ID, objMessage)
    '        '  If objApproval.Delegatee1_ID <> "" And objApproval.Delegatee1_ID <> objApproval.Approver1_ID Then
    '        '    strApprover1Name = objUser.User_Name + " (via " + objUser2.User_Name + ")"
    '        '  ElseIf objUser IsNot Nothing Then
    '        '    strApprover1Name = objUser.User_Name
    '        '  End If
    '        '  strEmailMessage = strEmailMessage.Replace("<Approver1ID>", strApprover1Name)
    '        '  strEmailMessage = strEmailMessage.Replace("<Approver1Date>", objApproval.Approver1_Date)
    '        '  strEmailMessage = strEmailMessage.Replace("<Approver1Remark>", objApproval.Approver1_Remark)

    '        '  objUser = UserManager.GetUser(objApproval.Approver2_ID, objMessage)
    '        '  objUser2 = UserManager.GetUser(objApproval.Delegatee2_ID, objMessage)
    '        '  If objApproval.Delegatee1_ID <> "" And objApproval.Delegatee1_ID <> objApproval.Approver1_ID Then
    '        '    strApprover2Name = objUser.User_Name + " (via " + objUser2.User_Name + ")"
    '        '  ElseIf objUser IsNot Nothing Then
    '        '    strApprover2Name = objUser.User_Name
    '        '  End If
    '        '  strEmailMessage = strEmailMessage.Replace("<Approver2ID>", strApprover2Name)
    '        '  strEmailMessage = strEmailMessage.Replace("<Approver2Date>", Format(Date.Now, GeneralManager.GetDateTimeReadOnlyFormatConfig))
    '        '  strEmailMessage = strEmailMessage.Replace("<Approver2Remark>", rStrRemark)

    '        '  'fransisca add notification to IT
    '        '  ApprovalManager.SendApprovedRequestEmailtoIT_LimitedAdmin(objApproval, rObjRequest, objMessage)

    '      ElseIf rStrRequestStatus = GeneralManager.GetRequestStatusPendingEffectiveDate Then
    '        '1 level approval or 2level approval - or
    '        '--- Approved by application owner


    '        objEmployee = EmployeeManager.GetEmployee(rObjRequest.Request_By, objMessage)
    '        If strHODName <> objEmployee.HOD_Name Then
    '          strHODApproverName = objEmployee.HOD_Name + " (via " + objApproval.HODApprover_ByName + ")"
    '        Else
    '          strHODApproverName = objApproval.HODApprover_ByName
    '        End If
    '        strEmailMessage = strEmailMessage.Replace("<ApproverInfo>", GeneralManager.GetGlobalResourceObject("Message", "EmailHODApproverInfo", GeneralManager.GetENLanguage) & GeneralManager.GetGlobalResourceObject("Message", "EmailFirstLevelApproverInfo", GeneralManager.GetENLanguage))
    '        strEmailMessage = strEmailMessage.Replace("<ApproverInfo2>", GeneralManager.GetGlobalResourceObject("Message", "EmailHODApproverInfo") & GeneralManager.GetGlobalResourceObject("Message", "EmailFirstLevelApproverInfo"))
    '        strEmailMessage = strEmailMessage.Replace("<HODApproverID>", strHODName)
    '        strEmailMessage = strEmailMessage.Replace("<HODApproverDate>", strHODDate)
    '        strEmailMessage = strEmailMessage.Replace("<HODApproverRemark>", strHODRemark)

    '        objUser = UserManager.GetUser(objApproval.Approver1_ID, objMessage)
    '        objUser2 = UserManager.GetUser(objApproval.Delegatee1_ID, objMessage)
    '        If objApproval.Delegatee1_ID <> "" And objApproval.Delegatee1_ID <> objApproval.Approver1_ID Then
    '          strApprover1Name = objUser.User_Name + " (via " + objUser2.User_Name + ")"
    '        ElseIf objUser IsNot Nothing Then
    '          strApprover1Name = objUser.User_Name
    '        End If
    '        strEmailMessage = strEmailMessage.Replace("<Approver1ID>", strApprover1Name)
    '        strEmailMessage = strEmailMessage.Replace("<Approver1Date>", Format(Date.Now, GeneralManager.GetDateTimeReadOnlyFormatConfig))
    '        strEmailMessage = strEmailMessage.Replace("<Approver1Remark>", rStrRemark)

    '        'fransisca add notification to IT
    '        ApprovalManager.SendApprovedRequestEmailtoIT_LimitedAdmin(objApproval, rObjRequest, objMessage)
    '      Else


    '        '--- Approved by HOD
    '        objUser = UserManager.GetUser(objApproval.HODApprover_ID, objMessage)
    '        objUser2 = UserManager.GetUser(objApproval.HODDelegatee_ID, objMessage)
    '        If objApproval.HODDelegatee_ID <> "" And objApproval.HODDelegatee_ID <> objApproval.HODApprover_ID Then
    '          strHODApproverName = objUser.User_Name + " (via " + objUser2.User_Name + ")"
    '        ElseIf objUser IsNot Nothing Then
    '          strHODApproverName = objUser.User_Name
    '        End If

    '        strEmailMessage = strEmailMessage.Replace("<ApproverInfo>", GeneralManager.GetGlobalResourceObject("Message", "EmailHODApproverInfo", GeneralManager.GetENLanguage) & GeneralManager.GetGlobalResourceObject("Message", "EmailWaitSecondApprover", GeneralManager.GetENLanguage))
    '        strEmailMessage = strEmailMessage.Replace("<ApproverInfo2>", GeneralManager.GetGlobalResourceObject("Message", "EmailHODApproverInfo") & GeneralManager.GetGlobalResourceObject("Message", "EmailWaitSecondApprover"))
    '        strEmailMessage = strEmailMessage.Replace("<HODApproverID>", strHODApproverName)
    '        strEmailMessage = strEmailMessage.Replace("<HODApproverDate>", Format(Date.Now, GeneralManager.GetDateTimeReadOnlyFormatConfig))
    '        strEmailMessage = strEmailMessage.Replace("<HODApproverRemark>", IIf(String.IsNullOrEmpty(objApproval.HODApprover_Remark), rStrRemark, objApproval.HODApprover_Remark))



    '      End If
    '      '--- CC List of LAdmin, Delegatees, HOD
    '      If strEmailCC = "" Then
    '        strEmailCC = strEmailLimitedAdmin
    '      Else
    '        strEmailCC = strEmailCC & ";" & strEmailLimitedAdmin
    '      End If

    '      'fransisca
    '      objApprovalForm = Nothing
    '      objApprovalForm = ApprovalManager.GetRequestForm(rObjRequest.Request_ID, objMessage)
    '      If objApprovalForm IsNot Nothing Then
    '        GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecipient, "", strEmailCC, strEmailSubject, strEmailMessage, objApprovalForm.File_Content, objApprovalForm.File_Name, objApprovalForm.Content_Type, GeneralManager.GetTransTypeRequest, rObjRequest.Request_ID)
    '      Else
    '        GeneralManager.SendEmail(strEmailFrom, strEmailRecipient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeRequest, rObjRequest.Request_ID)
    '      End If


    '    ElseIf rStrRequestStatus = GeneralManager.GetRequestStatusRejected Then
    '      Dim strApprover As String = ""
    '      'Send Email to Requester (Rejected Request)
    '      strEmailFrom = GeneralManager.GetEmailAddress

    '      '--- Get the recepient
    '      objRequesterInfo = EmployeeManager.GetEmployee(rObjRequest.Request_By, objMessage)
    '      strEmailRecipient = objRequesterInfo.Email

    '      '--- CC Delegatees & HOD
    '      If (blnDelegate) Then strEmailCC = strDelegatees
    '      If strEmailCC = "" Then
    '        strEmailCC = objHODUser.Email
    '      Else
    '        strEmailCC = strEmailCC & ";" & objHODUser.Email
    '      End If

    '      '--- Get the subject
    '      strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailRequesterRejectedSubject")
    '      '--- Get the content of the Email template.
    '      strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailRequesterRejectedMessage")
    '      'strDomainURL = "http://" & HttpContext.Current.Request.ServerVariables("SERVER_NAME") & HttpContext.Current.Request.ServerVariables("URL").Remove(HttpContext.Current.Request.ServerVariables("URL").LastIndexOf("/") + 1) & "login.aspx"
    '      strDomainURL = GeneralManager.GetAbsoluteUrl("~/ApprovalList.aspx")

    '      If objServer.Navigate_Url.Contains("RCSUserBrowse.aspx") Or objServer.Navigate_Url.Contains("HDPUserBrowse.aspx") Then
    '        objApproval.User_ID = strLoginID
    '      End If
    '      'Replace the following with actual values
    '      strEmailSubject = strEmailSubject.Replace("<App>", objApproval.System_Description)
    '      strEmailSubject = strEmailSubject.Replace("<UserID>", objApproval.Emp_ID)
    '      strEmailSubject = strEmailSubject.Replace("<UserName>", objApproval.Emp_Name)
    '      strEmailMessage = strEmailMessage.Replace("<App>", objApproval.System_Description)
    '      strEmailMessage = strEmailMessage.Replace("<Creator>", objRequesterInfo.Employee_Name)
    '      If objSystemUser IsNot Nothing And objServer.System_Description.ToLower.Contains("net") Then
    '        strEmailMessage = strEmailMessage.Replace("<UserID>", objSystemUser.User_ID)
    '      Else
    '        strEmailMessage = strEmailMessage.Replace("<UserID>", objApproval.Emp_ID)
    '      End If
    '      strEmailMessage = strEmailMessage.Replace("<UserName>", objApproval.Emp_Name)
    '      strEmailMessage = strEmailMessage.Replace("<Remark>", rStrRemark)
    '      objUser = UserManager.GetUser(GeneralManager.GetCurrentUserID, objMessage)

    '      If rObjRequest.Previous_Status = GeneralManager.GetRequestStatusPendingApplicationOwnerApproval Then
    '        'If (objApproval.Approver1_ID <> "" And objApproval.HODApprover_By <> "") Then
    '        objUser = UserManager.GetUser(objApproval.Approver1_ID, objMessage)
    '        If objApproval.Delegatee1_ID <> "" And objApproval.Delegatee1_ID <> objApproval.Approver1_ID Then
    '          objUser2 = UserManager.GetUser(objApproval.Delegatee1_ID, objMessage)
    '          strApprover = objUser.User_Name + " (via " + objUser2.User_Name + ")"
    '        ElseIf objUser IsNot Nothing Then
    '          strApprover = objUser.User_Name
    '        End If
    '      Else
    '        objUser = UserManager.GetUser(objApproval.HODApprover_ID, objMessage)
    '        objUser2 = UserManager.GetUser(objApproval.HODDelegatee_ID, objMessage)
    '        If objApproval.HODDelegatee_ID <> "" And objApproval.HODDelegatee_ID <> objApproval.HODApprover_ID Then
    '          strApprover = objUser.User_Name + " (via " + objUser2.User_Name + ")"
    '        ElseIf objUser IsNot Nothing Then
    '          strApprover = objUser.User_Name
    '        End If
    '      End If

    '      strEmailMessage = strEmailMessage.Replace("<Approver>", strApprover)
    '      strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)
    '      '--- CC List of LAdmin, Delegatees, HOD
    '      'If strEmailCC = "" Then
    '      '  strEmailCC = strEmailLimitedAdmin
    '      'Else
    '      '  strEmailCC = strEmailCC & ";" & strEmailLimitedAdmin
    '      'End If

    '      'fransisca
    '      objApprovalForm = Nothing
    '      objApprovalForm = ApprovalManager.GetRequestForm(rObjRequest.Request_ID, objMessage)
    '      If objApprovalForm IsNot Nothing Then
    '        GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecipient, "", strEmailCC, strEmailSubject, strEmailMessage, objApprovalForm.File_Content, objApprovalForm.File_Name, objApprovalForm.Content_Type, GeneralManager.GetTransTypeRequest, rObjRequest.Request_ID)
    '      Else
    '        GeneralManager.SendEmail(strEmailFrom, strEmailRecipient, "", strEmailCC, strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeRequest, rObjRequest.Request_ID)
    '      End If



    '    End If

    '    Return objMessage

    '  Catch ex As SqlException
    '    Return objMessage
    '    Throw
    '  End Try

    'End Function

    Public Shared Function UpdateRequestStatus(ByVal rObjRequest As SystemAccess, ByVal rStrRemark As String, Optional ByVal rBlnAutoAction As Boolean = False) As MessageObject

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds Server browse.                                            ---
        '-----------------------------------------------------------------------------------------

        Dim objMessage As MessageObject = New MessageObject
        Try

            objMessage = New MessageObject()
            objMessage = UpdateRequestStatus(rObjRequest, rStrRemark, GeneralManager.GetConnectionString, "", rBlnAutoAction)
            Return objMessage

        Catch ex As Exception
            Return objMessage
            Throw
        End Try

    End Function

    Public Shared Sub UpdateEffectiveDate(ByVal rObjEmployee As Employee, ByVal rStrConnString As String)
        Dim objMessage As MessageObject = New MessageObject()
        Dim lstSystemAccess As List(Of SystemAccess) = New List(Of SystemAccess)
        Dim objSystemUserManager As BaseUserManager
        Dim objSystemUser As BaseUser = New BaseUser()

        lstSystemAccess = SystemAccessDB.GetRequests(GeneralManager.GetCurrentCompanyCode, "", rObjEmployee.Employee_ID, "", rStrConnString, objMessage)
        For Each objSystemAccess As SystemAccess In lstSystemAccess
            objSystemUser = New BaseUser()
            objSystemUser.Company_Code = GeneralManager.GetCurrentCompanyCode
            objSystemUser.Employee_ID = rObjEmployee.Employee_ID
            objSystemUser.Effective_Date = rObjEmployee.Joined_Date
            objSystemUser.LastUpdated_ByName = GeneralManager.GetSystemDesc
            objSystemUser.Source_Table_Type = GeneralManager.GetTemporaryTable
            objSystemAccess = SystemAccessDB.GetRequest(GeneralManager.GetCurrentCompanyCode, objSystemAccess.Request_ID, rStrConnString, objMessage)
            objSystemAccess.Requested_Effective_Date = objSystemUser.Effective_Date
            objSystemUserManager = BaseUserManager.GetInstance(objSystemAccess)
            objSystemUserManager.UpdateSystemEffectiveDate(objSystemUser, rStrConnString, objMessage)

            SystemAccessManager.UpdateRequestEffectiveDate(objSystemAccess, rStrConnString)
            objSystemAccess.Status = objSystemAccess.Status
            objSystemAccess.Request_Status = objSystemAccess.Request_Status
            SystemAccessManager.UpdateRequestStatus(objSystemAccess, "")
        Next

    End Sub

    Public Shared Function UpdateRequestEmailKey(ByVal rObjSystemAccess As SystemAccess) As MessageObject

        Dim objMessage As MessageObject = New MessageObject()

        Try

            SystemAccessDB.UpdateRequestEmailKey(rObjSystemAccess, GeneralManager.GetConnectionString, objMessage)

            Return objMessage

        Catch ex As SqlException
            Return objMessage
            Throw
        End Try

    End Function

    Public Shared Function UpdateRequestEmailKey(ByVal rObjSystemAccess As SystemAccess, ByVal rStrConnString As String) As MessageObject

        Dim objMessage As MessageObject = New MessageObject()

        Try

            SystemAccessDB.UpdateRequestEmailKey(rObjSystemAccess, rStrConnString, objMessage)

            Return objMessage

        Catch ex As SqlException
            Return objMessage
            Throw
        End Try

    End Function


    Public Shared Function UpdateRequestStatus(ByVal rObjRequest As SystemAccess, ByVal rStrRemark As String, ByVal rStrConnString As String, Optional rStrPrefixEmail As String = "", Optional ByVal rBlnAutoAction As Boolean = False) As MessageObject

        '-----------------------------------------------------------------------------------------
        '---  1. This section performs Request updating.                              ---
        '-----------------------------------------------------------------------------------------

        Dim objLocking As Locking = Nothing
        Dim objMessage As MessageObject = Nothing
        Dim blnAppApp As Boolean = False
        Dim blnAppOwner As Boolean = False
        Dim blnRequesterTopMgmt As Boolean = False
        Dim objServer As SystemAccess
        Try

            objMessage = New MessageObject()
            rObjRequest.Action = "UPDATE"
            rObjRequest.Company_Code = GeneralManager.GetCurrentCompanyCode
            rObjRequest.LastUpdated_By = IIf(GeneralManager.GetCurrentUserID = "", GeneralManager.GetSystemDesc, GeneralManager.GetCurrentUserID)
            If rBlnAutoAction = True Then rObjRequest.LastUpdated_By = GeneralManager.GetSystemDesc
            '--- normal flow
            'If rObjRequest.Request_Status = GeneralManager.GetRequestStatusPendingApplicationOwnerApproval Then
            Dim objSystem As SystemAccess = SystemAccessManager.GetServer(rObjRequest.System_Code, objMessage)
            'End If

            objServer = SystemAccessManager.GetServer(rObjRequest.System_Code, objMessage)
            '--- skip HOD approval 
            blnRequesterTopMgmt = RequestItemManager.CheckTopMgmtGroup(rObjRequest.Employee_ID, rObjRequest.Request_By)
            If blnRequesterTopMgmt Then 'to check logic 
                If String.Compare(objSystem.Approver1_By, rObjRequest.Request_By, True) = 0 Then 'check requester is appowner
                    If rObjRequest.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval Then
                        rObjRequest.Request_Status = GeneralManager.GetRequestStatusPendingEffectiveDate
                    ElseIf rObjRequest.Request_Status = GeneralManager.GetRequestStatusPendingEffectiveDate Then
                        rObjRequest.Request_Status = GeneralManager.GetRequestStatusCompleted
                    End If
                Else
                    If rObjRequest.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval Then
                        rObjRequest.Request_Status = GeneralManager.GetRequestStatusPendingApplicationOwnerApproval
                    End If
                End If
            Else
                '--normal flow 

                If rObjRequest.Request_Status = GeneralManager.GetRequestStatusPendingAccountApproval Then
                    If String.Compare(objSystem.Approver2_By, GeneralManager.GetCurrentUserID, True) = 0 Then
                        blnAppApp = True
                        rObjRequest.Request_Status = GeneralManager.GetRequestStatusPendingApplicationOwnerApproval
                    Else
                        Dim lstObjApproval As List(Of Approval) = ApprovalManager.GetActiveDelegations(objSystem.Approver2_By, objMessage)
                        For Each objDel As Approval In lstObjApproval
                            If String.Compare(objDel.Delegatee_ID, GeneralManager.GetCurrentUserID, True) = 0 Then
                                blnAppApp = True
                                rObjRequest.Request_Status = GeneralManager.GetRequestStatusPendingApplicationOwnerApproval
                                Exit For
                            End If
                        Next
                    End If
                End If


                If rObjRequest.Request_Status = GeneralManager.GetRequestStatusPendingApplicationOwnerApproval Then
                    If String.Compare(objSystem.Approver1_By, GeneralManager.GetCurrentUserID, True) = 0 Then
                        blnAppOwner = True
                        rObjRequest.Request_Status = GeneralManager.GetRequestStatusPendingEffectiveDate
                    Else
                        Dim lstObjApproval As List(Of Approval) = ApprovalManager.GetActiveDelegations(objSystem.Approver1_By, objMessage)
                        For Each objDel As Approval In lstObjApproval
                            If String.Compare(objDel.Delegatee_ID, GeneralManager.GetCurrentUserID, True) = 0 Then
                                blnAppOwner = True
                                rObjRequest.Request_Status = GeneralManager.GetRequestStatusPendingEffectiveDate
                                Exit For
                            End If
                        Next
                    End If
                End If


            End If

            Call SystemAccessDB.UpdateRequestStatus(rObjRequest, rStrConnString, objMessage)

            '---Insert into request action
            Dim objMessageAction As MessageObject = Nothing
            Dim objApprovalAction As Approval = New Approval
            objApprovalAction.Request_ID = rObjRequest.Request_ID
            objApprovalAction.Company_Code = GeneralManager.GetCurrentCompanyCode
            objApprovalAction.Action_By = IIf(GeneralManager.GetCurrentUserID = "", GeneralManager.GetSystemDesc, GeneralManager.GetCurrentUserID)
            If UCase(objApprovalAction.Action_By) = "ADMIN" Then
                objApprovalAction.Action_By = GeneralManager.GetSystemDesc
            ElseIf blnRequesterTopMgmt And String.IsNullOrEmpty(objApprovalAction.Action_By) Then
                objApprovalAction.Action_By = rObjRequest.Request_By
            End If
            If rBlnAutoAction = True Then objApprovalAction.Action_By = GeneralManager.GetSystemDesc
            objApprovalAction.Action_Remarks = rObjRequest.Remark
            objApprovalAction.Next_Status = rObjRequest.Request_Status
            objApprovalAction.Previous_Status = rObjRequest.Previous_Status
            If String.IsNullOrEmpty(rObjRequest.Previous_Status) Then objApprovalAction.Previous_Status = GeneralManager.GetRequestStatusNew

            If (String.IsNullOrEmpty(rObjRequest.Previous_Status) Or rObjRequest.Previous_Status = GeneralManager.GetRequestStatusNew) _
              And (rObjRequest.Request_Status = GeneralManager.GetRequestStatusPendingEffectiveDate Or rObjRequest.Request_Status = GeneralManager.GetRequestStatusPendingApplicationOwnerApproval) Then
                '---Topmgmt or AppOwner submit
                objApprovalAction.Action_Description = GeneralManager.GetRequestorSubmit  'Resources.Caption.RequestorSubmit

            ElseIf rObjRequest.Previous_Status = GeneralManager.GetRequestStatusPendingHODApproval Then
                If rObjRequest.Request_Status = GeneralManager.GetRequestStatusPendingAccountApproval Then
                    objApprovalAction.Action_Description = GeneralManager.GetHODApprove  'Resources.Caption.HODApprove
                ElseIf rObjRequest.Request_Status = GeneralManager.GetRequestStatusPendingApplicationOwnerApproval Then
                    If blnAppApp Then
                        objApprovalAction.Action_Description = GeneralManager.GetHODApproveAccountApproval   'Resources.Caption.GetHODApproveAccountApproval
                    Else
                        objApprovalAction.Action_Description = GeneralManager.GetHODApprove  'Resources.Caption.HODApprove
                    End If
                ElseIf rObjRequest.Request_Status = GeneralManager.GetRequestStatusPendingEffectiveDate Then
                    If blnAppApp And blnAppOwner Then
                        objApprovalAction.Action_Description = GeneralManager.GetHODApproveAccountApprovalAccountActivation
                    ElseIf (Not blnAppApp) And blnAppOwner Then
                        objApprovalAction.Action_Description = GeneralManager.GetHODApproveAccountActivation
                    ElseIf blnAppApp And (Not blnAppOwner) Then
                        objApprovalAction.Action_Description = GeneralManager.GetHODApproveAccountApproval
                    Else
                        objApprovalAction.Action_Description = GeneralManager.GetHODApprove  'Resources.Caption.HODApprove
                    End If
                ElseIf rObjRequest.Request_Status = GeneralManager.GetRequestStatusCancelled Then
                    objApprovalAction.Action_Description = GeneralManager.GetRequestorCancelled
                ElseIf rObjRequest.Request_Status = GeneralManager.GetRequestStatusRejected Then
                    objApprovalAction.Action_Description = GeneralManager.GetHODReject  'Resources.Caption.HODReject
                End If


            ElseIf rObjRequest.Previous_Status = GeneralManager.GetRequestStatusPendingApplicationOwnerApproval And rObjRequest.Request_Status = GeneralManager.GetRequestStatusPendingEffectiveDate Then
                objApprovalAction.Action_Description = GeneralManager.GetAccountActivation 'Resources.Caption.AppOwnerApprove 
            ElseIf rObjRequest.Previous_Status = GeneralManager.GetRequestStatusPendingAccountApproval And rObjRequest.Request_Status = GeneralManager.GetRequestStatusPendingApplicationOwnerApproval Then
                objApprovalAction.Action_Description = GeneralManager.GetAccountApprovalApprove
            ElseIf rObjRequest.Previous_Status = GeneralManager.GetRequestStatusPendingAccountApproval And rObjRequest.Request_Status = GeneralManager.GetRequestStatusPendingEffectiveDate Then
                objApprovalAction.Action_Description = GeneralManager.GetAccountApprovalApprove
            ElseIf rObjRequest.Previous_Status = GeneralManager.GetRequestStatusPendingApplicationOwnerApproval And rObjRequest.Request_Status = GeneralManager.GetRequestStatusPendingEffectiveDate Then
                objApprovalAction.Action_Description = GeneralManager.GetAccountActivation  'Resources.Caption.AppOwnerApprove 
            ElseIf rObjRequest.Previous_Status = GeneralManager.GetRequestStatusPendingAccountApproval And rObjRequest.Request_Status = GeneralManager.GetRequestStatusRejected Then
                objApprovalAction.Action_Description = GeneralManager.GetAccountApprovalReject  'Resources.Caption.HODReject
            ElseIf rObjRequest.Previous_Status = GeneralManager.GetRequestStatusPendingApplicationOwnerApproval And rObjRequest.Request_Status = GeneralManager.GetRequestStatusRejected Then
                objApprovalAction.Action_Description = GeneralManager.GetAccountActivationRejected  'Resources.Caption.AppOwnerReject
            ElseIf rObjRequest.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval Then
                If objApprovalAction.Previous_Status = "" Then objApprovalAction.Previous_Status = GeneralManager.GetRequestNew
                objApprovalAction.Action_Description = GeneralManager.GetRequestorSubmit  'Resources.Caption.RequestorSubmit
            ElseIf rObjRequest.Request_Status = GeneralManager.GetRequestStatusCancelled Then
                objApprovalAction.Action_Description = GeneralManager.GetRequestorCancelled  'Resources.Caption.RequestorCancel
            ElseIf rObjRequest.Request_Status = GeneralManager.GetRequestStatusCompleted Then
                objApprovalAction.Action_Description = GeneralManager.GetRequestCompleted  'Resources.Caption.RequestCompleted
                If (rObjRequest.Previous_Status = GeneralManager.GetRequestStatusPendingEffectiveDate) Then
                    objApprovalAction.Action_By = "SYSTEM"
                End If

            ElseIf rObjRequest.Request_Status = GeneralManager.GetRequestStatusNew Then
                objApprovalAction.Action_Description = GeneralManager.GetRequestorSave  'Resources.Caption.RequestorSave
                objApprovalAction.Previous_Status = ""
                'ElseIf (rObjRequest.Previous_Status = GeneralManager.GetRequestStatusPendingHODApproval Or rObjRequest.Previous_Status = GeneralManager.GetRequestStatusPendingAccountApproval) _
                '        And rObjRequest.Request_Status = GeneralManager.GetRequestStatusPendingEffectiveDate And blnAppOwner = True Then
                '  objApprovalAction.Action_Description = GeneralManager.GetHODApproveAccountActivation  'Resources.Caption.HODAppOwnerApprove
                'ElseIf (rObjRequest.Previous_Status = GeneralManager.GetRequestStatusPendingHODApproval Or rObjRequest.Previous_Status = GeneralManager.GetRequestStatusPendingAccountApproval) _
                '         And rObjRequest.Request_Status = GeneralManager.GetRequestStatusPendingEffectiveDate And blnAppOwner = False Then
                '  objApprovalAction.Action_Description = GeneralManager.GetHODApprove  'Resources.Caption.HODApprove
            End If
            objMessageAction = ApprovalManager.InsertRequestAction(objApprovalAction, rStrConnString)

            '--- get UserID from respective system 
            Dim strPassword As String = ""
            Dim strDomainURL As String = ""
            Dim rStrEffectiveDate As String = ""
            Dim rStrEffectiveTime As String = ""
            Dim strEmpID As String = rObjRequest.Employee_ID
            Dim strUserID As String = ""
            Dim strLoginID As String = ""
            Dim strEmailLimitedAdmin As String = ""
            Dim rStrRequestStatus As String = rObjRequest.Request_Status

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
            ElseIf objSystemUser Is Nothing And objServer.Navigate_Url = "Standard3UserBrowse.aspx" Then
                Dim objUserStandard3 As Standard3 = Standard3Manager.GetUserByLoginID(objServer.System_Code, GeneralManager.GetTemporaryTable, rObjRequest.Employee_ID, objMessage)
                If objUserStandard3 IsNot Nothing Then rObjRequest.User_ID = objUserStandard3.User_ID
            ElseIf objSystemUser Is Nothing And objServer.Navigate_Url = "SharePointUserBrowse.aspx" Then
                Dim objUserSharePoint As SharePoint = SharePointManager.GetUserByEmployeeID(objServer.System_Code, GeneralManager.GetTemporaryTable, rObjRequest.Employee_ID, objMessage)
                If objUserSharePoint IsNot Nothing Then rObjRequest.User_ID = objUserSharePoint.User_ID
            End If
            If objSystemUser Is Nothing Then objSystemUser = objSystemUserManager.GetSystemUser(GeneralManager.GetTemporaryTable, strTech & rObjRequest.User_ID, objMessage)
            If objSystemUser Is Nothing And objServer.Navigate_Url = "ExternalUserBrowse.aspx" Then
                objSystemUser = ExternalManager.GetUserByEmployeeID(objServer.System_Code, GeneralManager.GetTemporaryTable, rObjRequest.Employee_ID, objMessage)
            ElseIf objSystemUser IsNot Nothing Then
                If objSystemUser.Employee_ID = "" And objServer.Navigate_Url = "ExternalUserBrowse.aspx" Then objSystemUser = ExternalManager.GetUserByEmployeeID(objServer.System_Code, GeneralManager.GetTemporaryTable, rObjRequest.Employee_ID, objMessage)
            End If

            If objSystemUser IsNot Nothing And rObjRequest.Request_Status <> GeneralManager.GetRequestStatusCompleted Then
                strLoginID = objSystemUser.User_Login_ID
                strApprovalForm = objSystemUser.Approval_Form
                ReportManager.SaveSystemApprovalForm(objServer, strApprovalForm, rObjRequest.Request_ID, objSystemUser.Employee_ID, objSystemUser.User_ID, rStrConnString)
            End If
            ReminderManager.DeleteReminderLog(rObjRequest.Request_ID, "SYSTEM", objMessage)
            '--- send email notification

            '--- special UserID for RCS,Travel, Net Suite
            Dim objApproval As Approval = ApprovalManager.GetOutstandingApproval("System", rObjRequest.Request_ID, objMessage)
            If objServer.Navigate_Url.Contains("RCSUserBrowse.aspx") Then
                If objServer.UserID_Format = "1" Then
                    objApproval.User_ID = strEmpID
                ElseIf objServer.UserID_Format = "2" Then
                    objApproval.User_ID = objSystemUser.Email
                Else
                    objApproval.User_ID = IIf(strLoginID <> "", strLoginID, strEmpID)
                End If

            ElseIf objServer.Navigate_Url.Contains("HDPUserBrowse.aspx") Then
                If rObjRequest.User_ID.StartsWith("T") Or rObjRequest.User_Type = "T" = True Then
                    objApproval.User_ID = strLoginID  'Travel Admin is Email Name / AD
                Else
                    If objServer.UserID_Format = "1" Then
                        objApproval.User_ID = strEmpID
                    ElseIf objServer.UserID_Format = "2" Then
                        objApproval.User_ID = objSystemUser.Email
                    Else
                        objApproval.User_ID = IIf(strLoginID <> "", strLoginID, strEmpID)
                    End If
                End If
            ElseIf objSystemUser IsNot Nothing And objServer.System_Description.ToLower.Contains("net") Then
                objApproval.User_ID = objSystemUser.User_ID
            End If

            'If rblnAllowSendEmail Then
            If rStrRequestStatus = GeneralManager.GetRequestStatusPendingHODApproval Then
                SendEmailToHOD(rObjRequest, objApproval, rStrRemark, objMessage)
                'SendEmailRequesterApprovedRequest(rObjRequest, objApproval, rStrRemark, blnRequesterTopMgmt, objMessage)
            ElseIf rStrRequestStatus = GeneralManager.GetRequestStatusPendingAccountApproval Then
                SendEmailToSecondApprover(rObjRequest, objApproval, rStrRemark, objMessage)
                SendEmailRequesterApprovedRequest(rObjRequest, objApproval, rStrRemark, blnRequesterTopMgmt, objMessage)
            ElseIf rStrRequestStatus = GeneralManager.GetRequestStatusPendingApplicationOwnerApproval Then
                SendEmailToApplicationOwner(rObjRequest, objApproval, rStrRemark, objMessage)
                SendEmailRequesterApprovedRequest(rObjRequest, objApproval, rStrRemark, blnRequesterTopMgmt, objMessage)
            ElseIf rStrRequestStatus = GeneralManager.GetRequestStatusPendingEffectiveDate Then
                If objApprovalAction.Action_Description = GeneralManager.GetRequestorSubmit Then
                    'Send follow-up Email to LimitedAdmin 
                    If rStrRequestStatus = GeneralManager.GetRequestStatusPendingEffectiveDate Then
                        ApprovalManager.SendApprovedRequestEmailtoIT_LimitedAdmin(objApproval, rObjRequest, objMessage, rStrConnString, rStrPrefixEmail)
                    End If
                Else
                    'Send Email to Requester except the time of topMgmt submitting request
                    SendEmailRequesterApprovedRequest(rObjRequest, objApproval, rStrRemark, blnRequesterTopMgmt, objMessage)
                End If
            ElseIf rStrRequestStatus = GeneralManager.GetRequestStatusRejected Then
                'Send Email to Requester (Rejected Request)
                SendEmailRequesterRejectedRequest(rObjRequest, objApproval, rStrRemark, objMessage)
            ElseIf rStrRequestStatus = GeneralManager.GetRequestStatusCancelled And rObjRequest.Previous_Status = GeneralManager.GetRequestStatusPendingHODApproval Then
                EPSManager.CancelEPSEmailLink(rObjRequest.Email_Key, objMessage)
                SendCancellationEmailToHOD(rObjRequest, objApproval, rStrRemark, objMessage)

            End If
            'End If
            Return objMessage

        Catch ex As SqlException
            Return objMessage
            Throw
        End Try

    End Function

    Public Shared Function VerifyUpdateRequester(ByRef rObjSystemAccess As SystemAccess) As MessageObject
        '-----------------------------------------------------------------------------------------
        '---  1. This section verifies to update Request_By, OnBehalf_By.                      ---
        '-----------------------------------------------------------------------------------------
        Dim objMessage As MessageObject = New MessageObject
        Dim strRequestBy As String = ""
        Dim strOnBehalfBy As String = ""

        strRequestBy = rObjSystemAccess.Request_By
        strOnBehalfBy = rObjSystemAccess.OnBehalf_By

        Dim objEmp As Employee = EmployeeManager.GetEmployee(rObjSystemAccess.Employee_ID, objMessage)
        Dim lstSPVDelegatees As List(Of Employee) = EmployeeManager.GetActiveRequesterDelegation(objEmp.ReportingTo_ID, objMessage)
        Dim lstHODDelegatees As List(Of Employee) = EmployeeManager.GetActiveRequesterDelegation(objEmp.HOD_ID, objMessage)
        Dim blnSPVDelegatee As Boolean = (From obj In lstSPVDelegatees Where obj.Delegatee_ID = GeneralManager.GetCurrentUserID).Any()
        Dim blnHODDelegatee As Boolean = (From obj In lstHODDelegatees Where obj.Delegatee_ID = GeneralManager.GetCurrentUserID).Any()

        Dim lstRequesterDelegatee As List(Of Employee) = EmployeeManager.GetActiveRequesterDelegation(rObjSystemAccess.Request_By, objMessage)
        Dim blnRequesterDelegatee As Boolean = (From obj In lstRequesterDelegatee Where obj.Delegatee_ID = GeneralManager.GetCurrentUserID).Any()

        If blnSPVDelegatee Or blnHODDelegatee Or blnRequesterDelegatee Then
            '--- if current user is any delegatee of Emp's SPV or HOD, Requester
            strRequestBy = rObjSystemAccess.Employee_ID
            strOnBehalfBy = GeneralManager.GetCurrentUserID
        Else
            strRequestBy = GeneralManager.GetCurrentUserID
            strOnBehalfBy = String.Empty
        End If

        '--- update only if there is any changes on Request_By, OnBehalf_By
        If String.Compare(rObjSystemAccess.Request_By, strRequestBy, True) <> 0 Or String.Compare(rObjSystemAccess.OnBehalf_By, strOnBehalfBy, True) <> 0 Then
            rObjSystemAccess.Request_By = strRequestBy
            rObjSystemAccess.OnBehalf_By = strOnBehalfBy
            objMessage = UpdateRequester(rObjSystemAccess)
        End If

        Return objMessage
    End Function

    Public Shared Function UpdateRequestEffectiveDate(ByVal rObjSystemAccess As SystemAccess) As MessageObject

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds Server browse.                                            ---
        '-----------------------------------------------------------------------------------------

        Dim lstSystemAccess As List(Of SystemAccess) = New List(Of SystemAccess)
        Dim objMessage As MessageObject = New MessageObject
        Try

            objMessage = New MessageObject()
            objMessage = UpdateRequestEffectiveDate(rObjSystemAccess, GeneralManager.GetConnectionString)
            Return objMessage

        Catch ex As Exception
            Return objMessage
            Throw
        End Try

    End Function

    Public Shared Function UpdateRequestEffectiveDate(ByVal rObjSystemAccess As SystemAccess, ByVal rStrConnString As String) As MessageObject

        '-----------------------------------------------------------------------------------------
        '---  1. This section performs Request updating.                              ---
        '-----------------------------------------------------------------------------------------

        Dim objLocking As Locking = Nothing
        Dim objMessage As MessageObject = Nothing

        Try

            objMessage = New MessageObject()
            rObjSystemAccess.Action = "UPDATE"
            rObjSystemAccess.Company_Code = GeneralManager.GetCurrentCompanyCode
            rObjSystemAccess.Created_By = IIf(GeneralManager.GetCurrentUserID = "", GeneralManager.GetSystemDesc, GeneralManager.GetCurrentUserID)
            rObjSystemAccess.LastUpdated_By = IIf(GeneralManager.GetCurrentUserID = "", GeneralManager.GetSystemDesc, GeneralManager.GetCurrentUserID)
            rObjSystemAccess.Request_By = IIf(GeneralManager.GetCurrentUserID = "", GeneralManager.GetSystemDesc, GeneralManager.GetCurrentUserID)

            Call SystemAccessDB.UpdateRequestEffectiveDate(rObjSystemAccess, rStrConnString, objMessage)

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

    Public Shared Function UpdateRequester(ByVal rObjSystemAccess As SystemAccess) As MessageObject

        '-----------------------------------------------------------------------------------------
        '---  1. This section performs Request updating.                              ---
        '-----------------------------------------------------------------------------------------

        Dim objLocking As Locking = Nothing
        Dim objMessage As MessageObject = Nothing

        Try

            objMessage = New MessageObject()
            rObjSystemAccess.Action = "UPDATE"
            rObjSystemAccess.Company_Code = GeneralManager.GetCurrentCompanyCode
            rObjSystemAccess.LastUpdated_By = GeneralManager.GetCurrentUserID

            Call SystemAccessDB.UpdateRequester(rObjSystemAccess, objMessage)


            Return objMessage

        Catch ex As SqlException
            Return objMessage
            Throw
        End Try

    End Function

    Public Shared Sub grantDefaultSys(ByVal rBlnSendEmail As Boolean, ByVal objEmployee As Employee, Optional ByVal obj_SingleSys As SystemAccess = Nothing)

        Dim objMessage As MessageObject = New MessageObject

        Dim dt As New DataTable()

        Try
            dt.Columns.Add("DefaultSystem", GetType(String))
            dt.Columns.Add("Remark", GetType(String))

            Dim ls_DefaultSys = SystemAccessManager.GetDefaultSystemsByOrgStruct(objEmployee.OrgStruct_Code, Nothing, objMessage, Nothing)

            If Not (obj_SingleSys Is Nothing) Then
                ls_DefaultSys = ls_DefaultSys.Where(Function(sys) sys.System_Code = obj_SingleSys.System_Code).ToList()
            End If

            For Each s In ls_DefaultSys

                Dim r As DataRow = dt.NewRow()
                r("DefaultSystem") = s.System_Code

                Dim rtn = ""

                If (EmployeeManager.validateDefaultSystem_byPosition(s, objEmployee.PositionType_Code, objMessage)) Then

                    If (s.Navigate_Url.Contains("RCSUserBrowse")) Then

                        rtn = AutoCreateRCSAccount(rBlnSendEmail, s, objEmployee)

                    ElseIf (s.Navigate_Url.Contains("HDPUserBrowse")) Then

                        rtn = AutoCreateTravelAccount(rBlnSendEmail, s, objEmployee)

                    ElseIf (s.Navigate_Url.Contains("SharePointUserBrowse")) Then

                        rtn = AutoCreateExternalAccount(rBlnSendEmail, s, objEmployee)

                    ElseIf (s.System_Description.ToUpper().Contains("UAM")) Then

                        rtn = AutoCreateUAMAccount(rBlnSendEmail, s, objEmployee)

                    ElseIf (s.System_Description.ToUpper().Contains("OAS")) Then

                        rtn = AutoCreateOASAccount(rBlnSendEmail, s, objEmployee)


                    ElseIf (s.EMS_Project_Code.Contains("E1-RCS")) Then

                        rtn = AutoCreateE1SysAccount(rBlnSendEmail, s, objEmployee)

                    End If

                    If (rtn = "S") Then
                        r("Remark") = "Created"
                    Else
                        r("Remark") = "Not Created"
                    End If

                Else
                    r("Remark") = "Not Require"
                End If

                dt.Rows.Add(r)

            Next

        Catch ex As Exception
            GeneralManager.sentEmail_direct(GeneralManager.GetTechnicalSupportEmail_Backup, "Err - GrantDefaultSys - " + objEmployee.Employee_ID, ex.ToString())
        End Try
    End Sub


    Public Shared Function AutoCreateRCSAccount(ByVal rBlnSendEmail As Boolean, ByVal objSystem As SystemAccess, ByVal objEmployee As Employee) As String
        'AUTO CREATE RCS ACCOUNT

        Dim rtn = ""
        Dim objMessage As MessageObject = New MessageObject



        Dim lstEmail As List(Of Employee) = New List(Of Employee)
        Dim strRCSSystemCode As String = ""

        Dim lstRoleMaster As List(Of RCS) = New List(Of RCS)
        Dim lstDepartmentMaster As List(Of RCS) = New List(Of RCS)
        Dim lstCompanyMaster As List(Of RCS) = New List(Of RCS)

        Dim lstRCSSystemCode As List(Of String) = New List(Of String)
        Dim intRole As Integer = 0
        Dim strEmail As String = ""
        Dim intRCSDepartment As Integer = 0
        Dim intCompany As Integer = 0

        Try
            lstEmail = EmployeeManager.GetEmployeeEmails(objEmployee.Employee_ID, objMessage, "")

            strRCSSystemCode = objSystem.System_Code

            lstCompanyMaster = RCSManager.GetCompanys(strRCSSystemCode, objEmployee.OrgStruct_Code, objMessage, "")
            If lstCompanyMaster.Count > 0 Then
                intCompany = lstCompanyMaster(0).Company_ID
            End If

            lstRoleMaster = RCSManager.GetRoles(strRCSSystemCode, "User", "", objMessage, "")
            For i = 0 To lstRoleMaster.Count - 1
                If lstRoleMaster(i).Role_Name.Trim().ToLower() = "user" Then
                    intRole = lstRoleMaster(i).Role_ID
                End If
            Next

            If lstEmail.Count > 0 Then
                strEmail = lstEmail(0).Email
            End If

            intRCSDepartment = RCSManager.UpdateRCSDepartment(strRCSSystemCode, objEmployee.Department_Desc)
            'lstDepartmentMaster = RCSManager.GetDepartments(strRCSSystemCode, lstDepartment.SelectedItem.Text, objMessage, "")
            'If lstDepartmentMaster.Count > 0 Then
            '  intDepartment = lstDepartmentMaster(0).Department_ID
            'Else
            '  Dim objDepartment As RCS = New RCS
            '  objDepartment.Department_Desc = lstDepartment.SelectedItem.Text
            '  objDepartment.System_Code = strRCSSystemCode
            '  objDepartment.Action = "INSERT"
            '  objDepartment.Status_User = True
            '  RCSManager.InsertUpdateDepartment(objDepartment, GeneralManager.GetConnectionString)
            '  lstDepartmentMaster = RCSManager.GetDepartments(strRCSSystemCode, lstDepartment.SelectedItem.Text, objMessage, "")
            '  If lstDepartmentMaster.Count > 0 Then intDepartment = lstDepartmentMaster(0).Department_ID
            'End If


            Dim objRCS As RCS = New RCS

            Dim intRCSUserID As Integer = 0
            intRCSUserID = RCSManager.GetUserIDByEmployeeID(strRCSSystemCode, objEmployee.Employee_ID, objMessage)
            'intRCSUserID = RCSManager.GetUserIDByADAccount(strRCSSystemCode, objEmployee.AD_Account, objMessage)
            If intRCSUserID <> 0 Then
                Dim objRCSCheckUser As RCS = RCSManager.GetUser(strRCSSystemCode, "", intRCSUserID, objMessage)
                Dim objRCSCheckUser_temp As RCS = RCSManager.GetUser(strRCSSystemCode, GeneralManager.GetTemporaryTable, intRCSUserID, objMessage)
                If objRCSCheckUser.User_Name <> "" Or objRCSCheckUser_temp.User_Name <> "" Then
                    'If objRCSCheckUser.Status_User = True Then
                    '  Continue For
                    'Else
                    objRCS.Action = "UPDATE"
                    objRCS.User_ID = intRCSUserID
                    'End If
                Else
                    objRCS.Action = "INSERT"
                End If
            Else
                objRCS.Action = "INSERT"
            End If

            objRCS.System_Code = strRCSSystemCode
            objRCS.User_Login_ID = objEmployee.Employee_ID
            objRCS.Account_Name = objEmployee.AD_Account
            objRCS.User_Name = objEmployee.Employee_Name

            objRCS.Full_Name = objEmployee.Bank_Account_Name
            objRCS.Bank_Account_No = objEmployee.Bank_Account_No
            objRCS.Bank_Code = objEmployee.Bank_Account_BankCode
            objRCS.Branch_Code = objEmployee.Bank_Account_BranchCode
            objRCS.Role_ID = intRole
            objRCS.Confirmation = False

            objRCS.Joined_Date = objEmployee.Joined_Date
            objRCS.Confirmation_Date = ""
            objRCS.Resignation_Date = ""
            objRCS.Status_User = True
            objRCS.Allow_Login = True
            objRCS.Company_ID = intCompany
            objRCS.Attempt = 0

            objRCS.Employee_ID = objEmployee.Employee_ID
            objRCS.Email = strEmail
            objRCS.Mobile_No = ""
            objRCS.Phone_No = objEmployee.Ext_Number
            objRCS.Job_Title = "" ' objEmployee.Designation
            objRCS.Description = ""
            objRCS.Department_ID = intRCSDepartment
            objRCS.Department_Head_ID = 0
            Dim dtJoinedDate As Date = Date.Parse(objEmployee.Joined_Date)
            If DateDiff(DateInterval.Day, Now.Date, dtJoinedDate) < 0 Then
                objRCS.Effective_Date = Now.ToString(GeneralManager.GetDateTimeEntryFormatConfig)
            Else
                objRCS.Effective_Date = objEmployee.Joined_Date
            End If
            objRCS.Employee_Group = objEmployee.Employee_Group

            objMessage = RCSManager.InsertUpdateUserWithoutApproval(objRCS)

            If (objMessage.MsgCode = "") Then
                ApprovalManager.TransferEffectiveUser(rBlnSendEmail, objMessage, "", objRCS.System_Code)
                rtn = "S"
                Return rtn
            Else
                Dim ex As New Exception(objMessage.MsgCode)
                Throw ex
            End If


        Catch ex As Exception
            GeneralManager.sentEmail_direct(GeneralManager.GetTechnicalSupportEmail_Backup, "AutoCreateRCS - " + objEmployee.Employee_ID, ex.ToString)
        End Try


        Return rtn


    End Function

    Public Shared Function AutoCreateTravelAccount(ByVal rBlnSendEmail As Boolean, ByVal objSystem As SystemAccess, ByVal objEmployee As Employee) As String

        Dim objMessage As MessageObject = New MessageObject

        Dim rtn = ""
        Dim lstEmail As List(Of Employee) = New List(Of Employee)
        Dim strTravelSystemCode As String = objSystem.System_Code
        Dim objEmployeeCompany As OrgStruct = New OrgStruct
        Dim strEmail As String = ""

        Dim lstDepartmentMaster As List(Of HDP) = New List(Of HDP)

        Try

            lstEmail = EmployeeManager.GetEmployeeEmails(objEmployee.Employee_ID, objMessage, "")
            objEmployeeCompany = OrgStructManager.GetOrgStruct(objEmployee.OrgStruct_Code, objMessage)

            If Not HDPManager.CheckEmpGroupColumnExists(strTravelSystemCode, objMessage) Then Return rtn

            Dim strSearchDepartmentName As String = objEmployee.Department_Desc
            If strSearchDepartmentName = "Admin" Then strSearchDepartmentName = "HR & Admin"

            If objEmployeeCompany IsNot Nothing Then
                strSearchDepartmentName = objEmployeeCompany.Short_Name & " - " & strSearchDepartmentName
            End If

            If objEmployee.PositionType_Code = GeneralManager.GetPositionHOD Then
                strSearchDepartmentName = strSearchDepartmentName & " Mgmt"
            End If

            Dim intLocation = 2
            Dim intDepartment = 1

            lstDepartmentMaster = HDPManager.GetDepartments(strTravelSystemCode, strSearchDepartmentName, objMessage, "")
            'lstLocationMaster = HDPManager.GetLocations(strTravelSystemCode, lstOrgStruct.Text, objMessage, "")

            If lstEmail.Count > 0 Then
                strEmail = lstEmail(0).Email
            End If
            If lstDepartmentMaster.Count > 0 Then
                intDepartment = lstDepartmentMaster(0).Department_ID
            End If


            Dim objHDP As HDP = New HDP

            Dim intTravelUserID As Integer = 0
            intTravelUserID = HDPManager.GetUserIDByEmployeeID(strTravelSystemCode, objEmployee.Employee_ID, objMessage)
            If intTravelUserID <> 0 Then
                Dim objHDPCheckUser As HDP = HDPManager.GetUser(strTravelSystemCode, "", intTravelUserID, objMessage)
                If objHDPCheckUser.User_Name <> "" Then
                    If objHDPCheckUser.Status_User = True Then
                        Return rtn
                    Else
                        objHDP.Action = "UPDATE"
                        objHDP.User_ID = intTravelUserID
                    End If
                Else
                    objHDP.Action = "INSERT"
                End If
            Else
                objHDP.Action = "INSERT"
            End If

            objHDP.System_Code = strTravelSystemCode
            objHDP.User_Login_ID = objEmployee.AD_Account
            objHDP.User_Name = objEmployee.Employee_Name

            objHDP.Contact_No = ""
            objHDP.Department_ID = intDepartment
            objHDP.Job_Title = IIf(objEmployee.Designation.Length > 50, Left(objEmployee.Designation, 50), objEmployee.Designation)
            objHDP.Mobile_No = ""
            objHDP.Status_User = True
            objHDP.Location_ID = intLocation
            objHDP.IP_Address = ""
            objHDP.Employee_ID = objEmployee.Employee_ID
            objHDP.Email = strEmail
            objHDP.Requester_Desc = objEmployee.Ext_Number
            Dim dtJoinedDate As Date = Date.Parse(objEmployee.Joined_Date)
            If DateDiff(DateInterval.Day, Now.Date, dtJoinedDate) < 0 Then
                objHDP.Effective_Date = Now.ToString(GeneralManager.GetDateTimeEntryFormatConfig)
            Else
                objHDP.Effective_Date = objEmployee.Joined_Date
            End If
            objHDP.Employee_Group = objEmployee.Employee_Group

            objMessage = HDPManager.InsertUpdateUserWithoutApproval(objHDP)

            If (objMessage.MsgCode = "") Then
                ApprovalManager.TransferEffectiveUser(rBlnSendEmail, objMessage, "", strTravelSystemCode)
                rtn = "S"
                Return rtn
            Else
                Dim ex As New Exception(objMessage.MsgCode)
                Throw ex
            End If

        Catch ex As Exception
            GeneralManager.sentEmail_direct(GeneralManager.GetTechnicalSupportEmail_Backup, "AutoCreateTravel - " + objEmployee.Employee_ID, ex.ToString)
        End Try

        Return rtn

    End Function

    Public Shared Function AutoCreateUAMAccount(ByVal rBlnSendEmail As Boolean, ByVal objSystem As SystemAccess, ByVal objEmployee As Employee, Optional ByVal btnTriggerType As String = "") As String

        Dim rtn = ""
        Dim objMessage As MessageObject = New MessageObject

        If (objSystem Is Nothing) Then
            Dim lstSystemAccess = SystemAccessManager.GetServers("UAM", "", "", GeneralManager.GetStatusActive, objMessage, "")
            If (lstSystemAccess IsNot Nothing And lstSystemAccess.Count > 0) Then
                objSystem = lstSystemAccess(0)
            Else
                Return rtn
            End If
        End If

        Dim lstEmail As List(Of Employee) = New List(Of Employee)
        Dim strUAMSystemCode As String = objSystem.System_Code
        Dim blnRequestCreated As Boolean = False

        Dim strEmail As String = ""
        Dim strRoles As String = ""

        Dim blnExistingRequester As Boolean = False
        Dim blnExistingApprover As Boolean = False

        Try

            lstEmail = EmployeeManager.GetEmployeeEmails(objEmployee.Employee_ID, objMessage, "")

            Dim objStandardUser As StandardUser = Nothing
            Dim objStandardUserTemp As StandardUser = Nothing
            objStandardUser = StandardUserManager.GetUser(strUAMSystemCode, "", objEmployee.Employee_ID, objMessage)
            objStandardUserTemp = StandardUserManager.GetUser(strUAMSystemCode, GeneralManager.GetTemporaryTable, objEmployee.Employee_ID, objMessage)


            If (btnTriggerType = "Revoke") Then

                If objStandardUser IsNot Nothing Or objStandardUserTemp IsNot Nothing Then
                    objStandardUser = New StandardUser
                    objStandardUser.Company_Code = GeneralManager.GetCurrentCompanyCode
                    objStandardUser.System_Code = strUAMSystemCode
                    objStandardUser.User_ID = objEmployee.Employee_ID
                    objStandardUser.User_Name = objEmployee.Employee_Name
                    objStandardUser.Employee_ID = objEmployee.Employee_ID
                    If lstEmail.Count > 0 Then
                        strEmail = lstEmail(0).Email
                    End If
                    objStandardUser.Email = strEmail
                    objStandardUser.Status = GeneralManager.GetStatusActive
                    objStandardUser.Action = "UPDATE"
                    If objStandardUserTemp Is Nothing Then
                        objStandardUser.Source_Table_Type = ""
                    Else
                        objStandardUser.Source_Table_Type = GeneralManager.GetTemporaryTable
                    End If

                    ''copy usergroup
                    Dim lstGroup As List(Of StandardUser) = New List(Of StandardUser)
                    Dim lstNewGroup As List(Of StandardUser) = New List(Of StandardUser)
                    Dim objGroup As StandardUser = Nothing
                    Dim objGroupInsert As StandardUser = Nothing
                    lstGroup = StandardUserManager.GetUserGroups(objStandardUser.System_Code, GeneralManager.GetTemporaryTable, objStandardUser.User_ID, objMessage, "")
                    For Each objGroup In lstGroup
                        objGroup.Source_Table_Type = GeneralManager.GetTemporaryTable
                        objMessage = StandardUserManager.DeleteUserGroup(objGroup)
                    Next
                    lstGroup = StandardUserManager.GetUserGroups(objStandardUser.System_Code, "", objStandardUser.User_ID, objMessage, "")
                    For Each objGroup In lstGroup
                        objGroupInsert = StandardUserManager.GetUserGroup(objStandardUser.System_Code, "", objStandardUser.User_ID, objGroup.Group_Code, objMessage)
                        objGroupInsert.Source_Table_Type = GeneralManager.GetTemporaryTable
                        objGroupInsert.Action = "INSERT"
                        objMessage = StandardUserManager.InsertUpdateUserGroup(objGroupInsert)
                    Next

                    ''checking
                    lstGroup = New List(Of StandardUser)
                    lstNewGroup = New List(Of StandardUser)
                    objGroup = Nothing
                    objGroupInsert = Nothing
                    lstGroup = StandardUserManager.GetUserGroups(objStandardUser.System_Code, GeneralManager.GetTemporaryTable, objStandardUser.User_ID, objMessage, "")
                    strRoles = ""
                    For Each objGroup In lstGroup
                        If objGroup.Group_Code = GeneralManager.GetGroupRequester Then
                            objGroup.Source_Table_Type = GeneralManager.GetTemporaryTable
                            objMessage = StandardUserManager.DeleteUserGroup(objGroup)
                            strRoles = IIf(strRoles = "", "", strRoles & ", ") & objGroup.Group_Code
                        ElseIf objGroup.Group_Code = GeneralManager.GetGroupApprover Then
                            If SystemAccessManager.GetServers(Nothing, Nothing, Nothing, Nothing, Nothing, "", objEmployee.Employee_ID).Count < 1 Then
                                objGroup.Source_Table_Type = GeneralManager.GetTemporaryTable
                                objMessage = StandardUserManager.DeleteUserGroup(objGroup)
                                strRoles = IIf(strRoles = "", "", strRoles & ", ") & objGroup.Group_Code
                            End If
                        End If
                    Next

                    objMessage = StandardUserManager.InsertUpdateUserWithoutApproval(objStandardUser)
                    objStandardUserTemp = objStandardUser

                    If objMessage.MsgCode = "" Then

                        blnRequestCreated = True
                        rtn = "S"

                        If strRoles <> "" Then
                            objStandardUser.Action = btnTriggerType
                            EmployeeManager.SendEmailAcknowledgementAccessUpdate(objStandardUser, strRoles)
                        End If

                    End If


                End If


            Else

                If objStandardUser Is Nothing And objStandardUserTemp Is Nothing Then
                    'CREATE UAM USER
                    objStandardUser = New StandardUser
                    objStandardUser.Company_Code = GeneralManager.GetCurrentCompanyCode
                    objStandardUser.System_Code = strUAMSystemCode
                    objStandardUser.User_ID = objEmployee.Employee_ID
                    objStandardUser.User_Name = objEmployee.Employee_Name
                    objStandardUser.Employee_ID = objEmployee.Employee_ID
                    If lstEmail.Count > 0 Then
                        strEmail = lstEmail(0).Email
                    End If
                    objStandardUser.Email = strEmail
                    objStandardUser.Status = GeneralManager.GetStatusActive
                    objStandardUser.Action = "INSERT"
                    Dim dtJoinedDate As Date = Date.Parse(objEmployee.Joined_Date)
                    If DateDiff(DateInterval.Day, Now.Date, dtJoinedDate) < 0 Then
                        objStandardUser.Effective_Date = Now.ToString(GeneralManager.GetDateTimeEntryFormatConfig)
                    Else
                        objStandardUser.Effective_Date = objEmployee.Joined_Date
                    End If

                    objStandardUserTemp = objStandardUser
                    If objMessage.MsgCode = "" Then
                        strRoles = ""

                        objStandardUser.Action = "INSERT"
                        objStandardUser.Source_Table_Type = GeneralManager.GetTemporaryTable
                        objStandardUser.Group_Code = GeneralManager.GetGroupRequester
                        objMessage = StandardUserManager.InsertUpdateUserGroup(objStandardUser)
                        strRoles = IIf(strRoles = "", "", strRoles & ", ") & objStandardUser.Group_Code

                        If objEmployee.PositionType_Code = GeneralManager.GetPositionHOD Then
                            objStandardUser.Group_Code = GeneralManager.GetGroupApprover
                            objMessage = StandardUserManager.InsertUpdateUserGroup(objStandardUser)
                            strRoles = IIf(strRoles = "", "", strRoles & ", ") & objStandardUser.Group_Code
                        End If

                        ''create request
                        objMessage = StandardUserManager.InsertUpdateUserWithoutApproval(objStandardUserTemp)
                        If (objMessage.MsgCode = "") Then
                            rtn = "S"
                            blnRequestCreated = True
                        End If

                    End If
                Else
                    'USER ALREADY EXIST

                    objStandardUser = New StandardUser
                    objStandardUser.Company_Code = GeneralManager.GetCurrentCompanyCode
                    objStandardUser.System_Code = strUAMSystemCode
                    objStandardUser.User_ID = objEmployee.Employee_ID
                    objStandardUser.User_Name = objEmployee.Employee_Name
                    objStandardUser.Employee_ID = objEmployee.Employee_ID
                    If lstEmail.Count > 0 Then
                        strEmail = lstEmail(0).Email
                    End If
                    objStandardUser.Email = strEmail
                    objStandardUser.Status = GeneralManager.GetStatusActive
                    objStandardUser.Action = "UPDATE"
                    If objStandardUserTemp Is Nothing Then
                        objStandardUser.Source_Table_Type = ""
                    Else
                        objStandardUser.Source_Table_Type = GeneralManager.GetTemporaryTable
                    End If

                    objStandardUserTemp = objStandardUser



                    ''copy usergroup
                    Dim lstGroup As List(Of StandardUser) = New List(Of StandardUser)
                    Dim lstNewGroup As List(Of StandardUser) = New List(Of StandardUser)
                    Dim objGroup As StandardUser = Nothing
                    Dim objGroupInsert As StandardUser = Nothing
                    lstGroup = StandardUserManager.GetUserGroups(objStandardUser.System_Code, GeneralManager.GetTemporaryTable, objStandardUser.User_ID, objMessage, "")
                    For Each objGroup In lstGroup
                        objGroup.Source_Table_Type = GeneralManager.GetTemporaryTable
                        objMessage = StandardUserManager.DeleteUserGroup(objGroup)
                    Next
                    lstGroup = StandardUserManager.GetUserGroups(objStandardUser.System_Code, "", objStandardUser.User_ID, objMessage, "")
                    For Each objGroup In lstGroup
                        objGroupInsert = StandardUserManager.GetUserGroup(objStandardUser.System_Code, "", objStandardUser.User_ID, objGroup.Group_Code, objMessage)
                        objGroupInsert.Source_Table_Type = GeneralManager.GetTemporaryTable
                        objGroupInsert.Action = "INSERT"
                        objMessage = StandardUserManager.InsertUpdateUserGroup(objGroupInsert)
                    Next

                    ''User Group
                    lstGroup = New List(Of StandardUser)
                    lstNewGroup = New List(Of StandardUser)
                    objGroup = Nothing
                    objGroupInsert = Nothing
                    lstGroup = StandardUserManager.GetUserGroups(objStandardUser.System_Code, GeneralManager.GetTemporaryTable, objStandardUser.User_ID, objMessage, "")

                    For Each objGroup In lstGroup
                        If objGroup.Group_Code <> GeneralManager.GetGroupRequester And objGroup.Group_Code <> GeneralManager.GetGroupApprover Then
                            lstNewGroup.Add(objGroup)
                        ElseIf objGroup.Group_Code = GeneralManager.GetGroupRequester Then
                            blnExistingRequester = True
                        ElseIf objGroup.Group_Code = GeneralManager.GetGroupApprover Then
                            blnExistingApprover = True
                        End If

                        objGroup.Source_Table_Type = GeneralManager.GetTemporaryTable
                        objMessage = StandardUserManager.DeleteUserGroup(objGroup)
                    Next

                    strRoles = ""
                    If objEmployee.PositionType_Code = GeneralManager.GetPositionHOD Or
                           objEmployee.PositionType_Code = GeneralManager.GetPositionSupervisor Or
                           objEmployee.PositionType_Code = GeneralManager.GetPositionRequester Or
                           Not (String.IsNullOrEmpty(btnTriggerType)) Or blnExistingRequester Then
                        objStandardUser = New StandardUser
                        objStandardUser.Company_Code = GeneralManager.GetCurrentCompanyCode
                        objStandardUser.System_Code = strUAMSystemCode
                        objStandardUser.User_ID = objEmployee.Employee_ID
                        objStandardUser.Group_Code = GeneralManager.GetGroupRequester
                        strRoles = IIf(strRoles = "", "", strRoles & ", ") & objStandardUser.Group_Code
                        lstNewGroup.Add(objStandardUser)
                    End If

                    If objEmployee.PositionType_Code = GeneralManager.GetPositionHOD Or
                           blnExistingApprover Or
                          SystemAccessManager.GetServers(Nothing, Nothing, Nothing, Nothing, Nothing, "", objEmployee.Employee_ID).Count > 0 Then
                        objStandardUser = New StandardUser
                        objStandardUser.Company_Code = GeneralManager.GetCurrentCompanyCode
                        objStandardUser.System_Code = strUAMSystemCode
                        objStandardUser.User_ID = objEmployee.Employee_ID
                        objStandardUser.Group_Code = GeneralManager.GetGroupApprover
                        strRoles = IIf(strRoles = "", "", strRoles & ", ") & objStandardUser.Group_Code
                        lstNewGroup.Add(objStandardUser)
                    End If

                    For Each objGroup In lstNewGroup
                        objGroup.Action = "INSERT"
                        objGroup.Source_Table_Type = GeneralManager.GetTemporaryTable
                        objMessage = StandardUserManager.InsertUpdateUserGroup(objGroup)
                    Next
                    ''end user group 

                    objMessage = StandardUserManager.InsertUpdateUserWithoutApproval(objStandardUserTemp)

                    If objMessage.MsgCode = "" Then
                        blnRequestCreated = True
                        rtn = "S"
                    End If
                End If



                If blnRequestCreated Then
                    rtn = "S"
                    If Not (String.IsNullOrEmpty(btnTriggerType)) And strRoles <> "" Then
                        objStandardUserTemp.Action = btnTriggerType
                        EmployeeManager.SendEmailAcknowledgementAccessUpdate(objStandardUserTemp, strRoles)
                    End If
                End If

            End If

            ApprovalManager.TransferEffectiveUser(rBlnSendEmail, objMessage, "", objSystem.System_Code)

        Catch ex As Exception
            GeneralManager.sentEmail_direct(GeneralManager.GetTechnicalSupportEmail_Backup, "AutoCreateUAM - " + objEmployee.Employee_ID, ex.ToString)
            Return rtn
        End Try


        Return rtn

    End Function


    Public Shared Function AutoCreateExternalAccount(ByVal rBlnSendEmail As Boolean, ByVal objSystem As SystemAccess, ByVal objEmployee As Employee) As String

        Dim rtn = ""
        Dim objMessage As MessageObject = New MessageObject
        Dim strUAMSystemCode As String = ""
        Dim blnRequestCreated As Boolean = False

        Dim strEmail As String = ""

        Dim strRoles As String = ""

        Dim blnExistingUserRole As Boolean = False

        Try

            Dim lstEmail = EmployeeManager.GetEmployeeEmails(objEmployee.Employee_ID, objMessage, "")

            strUAMSystemCode = objSystem.System_Code
            Dim objExternal As External = Nothing
            Dim objExternalTemp As External = Nothing
            objExternal = ExternalManager.GetUser(strUAMSystemCode, "", objEmployee.Employee_ID, objMessage)

            objExternalTemp = ExternalManager.GetUser(strUAMSystemCode, GeneralManager.GetTemporaryTable, objEmployee.Employee_ID, objMessage)

            If objExternal Is Nothing And objExternalTemp Is Nothing Then
                'CREATE UAM USER
                objExternal = New External
                objExternal.Company_Code = GeneralManager.GetCurrentCompanyCode
                objExternal.System_Code = strUAMSystemCode
                objExternal.User_ID = objEmployee.Employee_ID
                objExternal.User_Name = objEmployee.Employee_Name
                objExternal.Employee_ID = objEmployee.Employee_ID
                If lstEmail.Count > 0 Then
                    strEmail = lstEmail(0).Email
                End If
                objExternal.Email = strEmail
                objExternal.Status = GeneralManager.GetStatusActive
                objExternal.Action = "INSERT"
                Dim dtJoinedDate As Date = Date.Parse(objEmployee.Joined_Date)
                If DateDiff(DateInterval.Day, Now.Date, dtJoinedDate) < 0 Then
                    objExternal.Effective_Date = Now.ToString(GeneralManager.GetDateTimeEntryFormatConfig)
                Else
                    objExternal.Effective_Date = objEmployee.Joined_Date
                End If

                objExternalTemp = objExternal
                If objMessage.MsgCode = "" Then
                    strRoles = ""

                    objExternal.Action = "INSERT"
                    objExternal.Source_Table_Type = GeneralManager.GetTemporaryTable
                    objExternal.UserRole_Code = GeneralManager.GetExternalAppRoleUser
                    objMessage = ExternalManager.InsertUserRole(objExternal)
                    strRoles = IIf(strRoles = "", "", strRoles & ", ") & objExternal.UserRole_Code


                    ''create request
                    objMessage = ExternalManager.InsertUpdateUserWithoutApproval(objExternalTemp)

                    If objMessage.MsgCode = "" Then
                        blnRequestCreated = True
                    End If

                End If
            Else
                'USER ALREADY EXIST

                objExternal = New External
                objExternal.Company_Code = GeneralManager.GetCurrentCompanyCode
                objExternal.System_Code = strUAMSystemCode
                objExternal.User_ID = objEmployee.Employee_ID
                objExternal.User_Name = objEmployee.Employee_Name
                objExternal.Employee_ID = objEmployee.Employee_ID
                If lstEmail.Count > 0 Then
                    strEmail = lstEmail(0).Email
                End If
                objExternal.Email = strEmail
                objExternal.Status = GeneralManager.GetStatusActive
                objExternal.Action = "UPDATE"
                If objExternalTemp Is Nothing Then
                    objExternal.Source_Table_Type = ""
                Else
                    objExternal.Source_Table_Type = GeneralManager.GetTemporaryTable
                End If

                objExternalTemp = objExternal



                ''copy usergroup
                Dim lstGroup As List(Of External) = New List(Of External)
                Dim lstNewGroup As List(Of External) = New List(Of External)
                Dim objGroup As External = Nothing
                Dim objGroupInsert As External = Nothing
                lstGroup = ExternalManager.GetUserRoles(objExternal.System_Code, objExternal.User_ID, GeneralManager.GetTemporaryTable, objMessage, "")
                For Each objGroup In lstGroup
                    objGroup.Source_Table_Type = GeneralManager.GetTemporaryTable
                    objMessage = ExternalManager.DeleteUserRole(objGroup)
                Next
                lstGroup = ExternalManager.GetUserRoles(objExternal.System_Code, objExternal.User_ID, "", objMessage, "")
                For Each objGroup In lstGroup
                    objGroupInsert = ExternalManager.GetUserRole(objExternal.System_Code, objExternal.User_ID, objGroup.UserRole_Code, "", objMessage)
                    objGroupInsert.Source_Table_Type = GeneralManager.GetTemporaryTable
                    objGroupInsert.Action = "INSERT"
                    objMessage = ExternalManager.InsertUserRole(objGroupInsert)
                Next

                ''User Group
                lstGroup = New List(Of External)
                lstNewGroup = New List(Of External)
                objGroup = Nothing
                objGroupInsert = Nothing
                lstGroup = ExternalManager.GetUserRoles(objExternal.System_Code, GeneralManager.GetTemporaryTable, objExternal.User_ID, objMessage, "")

                For Each objGroup In lstGroup
                    If objGroup.UserRole_Code <> GeneralManager.GetExternalAppRoleUser Then
                        lstNewGroup.Add(objGroup)
                    ElseIf objGroup.UserRole_Code = GeneralManager.GetExternalAppRoleUser Then
                        blnExistingUserRole = True
                    End If

                    objGroup.Source_Table_Type = GeneralManager.GetTemporaryTable
                    objMessage = ExternalManager.DeleteUserRole(objGroup)
                Next

                strRoles = ""
                If blnExistingUserRole Then
                    objExternal = New External
                    objExternal.Company_Code = GeneralManager.GetCurrentCompanyCode
                    objExternal.System_Code = strUAMSystemCode
                    objExternal.User_ID = objEmployee.Employee_ID
                    objExternal.UserRole_Code = GeneralManager.GetExternalAppRoleUser
                    strRoles = IIf(strRoles = "", "", strRoles & ", ") & objExternal.UserRole_Code
                    lstNewGroup.Add(objExternal)
                End If

                For Each objGroup In lstNewGroup
                    objGroup.Action = "INSERT"
                    objGroup.Source_Table_Type = GeneralManager.GetTemporaryTable
                    objMessage = ExternalManager.InsertUserRole(objGroup)
                Next
                ''end user group 

                objMessage = ExternalManager.InsertUpdateUserWithoutApproval(objExternalTemp)

                If objMessage.MsgCode = "" Then
                    blnRequestCreated = True
                End If
            End If

            If blnRequestCreated Then
                rtn = "S"
                EmployeeManager.SendEmailAcknowledgementAccessUpdate(objExternalTemp, strRoles)
            End If
            ApprovalManager.TransferEffectiveUser(rBlnSendEmail, objMessage)
        Catch ex As Exception
            GeneralManager.sentEmail_direct(GeneralManager.GetTechnicalSupportEmail_Backup, "AutoCreateExternal - " + objEmployee.Employee_ID, ex.ToString)
        End Try


        Return rtn

    End Function


    Public Shared Function AutoCreateOASAccount(ByVal rBlnSendEmail As Boolean, ByVal objSystem As SystemAccess, ByVal objEmployee As Employee) As String

        Dim rtn = ""
        Dim objMessage As MessageObject = New MessageObject

        Dim lstEmail As List(Of Employee) = New List(Of Employee)
        Dim strOASSystemCode As String = ""

        Dim lstUserSite As List(Of Standard3.UserSite) = New List(Of Standard3.UserSite)

        Dim lstOASSystemCode As List(Of String) = New List(Of String)
        Dim intRole As Integer = 0
        Dim strEmail As String = ""
        Dim intRCSDepartment As Integer = 0
        Dim intCompany As Integer = 0


        Try


            strOASSystemCode = objSystem.System_Code
            'Dim objOASSystemOption As Standard3 = Standard3Manager.GetOptionalFieldStatus(strOASSystemCode, objMessage)
            'If objOASSystemOption.User_Site_Exists = True Then
            '  lstUserSite = Standard3Manager.GetMappingSites(strOASSystemCode, objEmployee.Employee_ID, objMessage)
            'End If

            lstEmail = EmployeeManager.GetEmployeeEmails(objEmployee.Employee_ID, objMessage, "")

            If lstEmail.Count > 0 Then
                strEmail = lstEmail(0).Email
            End If

            Dim objUser As Standard3 = New Standard3


            Dim intStandard3UserID As Integer = 0
            Dim objUserCheck As Standard3 = New Standard3
            Dim objUserCheck_temp As Standard3 = New Standard3

            Dim objStandard3CheckUser As Standard3 = New Standard3
            Dim objStandard3CheckUser_temp As Standard3 = New Standard3

            objUserCheck = Standard3Manager.GetUserByLoginID(strOASSystemCode, "", objEmployee.Employee_ID, objMessage)
            objUserCheck_temp = Standard3Manager.GetUserByLoginID(strOASSystemCode, GeneralManager.GetTemporaryTable, objEmployee.Employee_ID, objMessage)

            If Not objUserCheck Is Nothing Then
                objUser.Action = "UPDATE"
                objUser.User_ID = objUserCheck.User_ID
                objUser.Source_Table_Type = ""
                'objStandard3CheckUser = Standard3Manager.GetUser(strOASSystemCode, "", objUserCheck.User_ID, objMessage)
            ElseIf Not objUserCheck_temp Is Nothing Then
                objUser.Action = "UPDATE"
                objUser.User_ID = objStandard3CheckUser_temp.User_ID
                objUser.Source_Table_Type = GeneralManager.GetTemporaryTable
                'objStandard3CheckUser_temp = Standard3Manager.GetUser(strOASSystemCode, GeneralManager.GetTemporaryTable, objUserCheck_temp.User_ID, objMessage)
            Else
                objUser.Action = "INSERT"
                objUser.Source_Table_Type = GeneralManager.GetTemporaryTable
            End If


            objUser.System_Code = strOASSystemCode
            'objUser.User_ID = txtUserID.Value
            objUser.User_Login_ID = objEmployee.Employee_ID
            objUser.User_Name = objEmployee.Employee_Name
            objUser.Email = strEmail
            objUser.Email_Authentication = strEmail
            objUser.Employee_ID = objEmployee.Employee_ID
            objUser.Phone_No = objEmployee.Ext_Number
            objUser.Mobile_No = objEmployee.Phone_Number
            objUser.Job_Title = objEmployee.Designation
            objUser.Culture_Code = "en-US"

            objUser.Status = GeneralManager.GetStatusActive
            objUser.Is_Active = GeneralManager.GetTrueBoolean
            objUser.Company_Code = GeneralManager.GetCurrentCompanyCode
            objUser.Section_ID = UserManager.GetUserObjectProperty().Section_ID

            'If Request.QueryString("sourceTable") = GeneralManager.GetTemporaryTable Then
            '    objUser.Source_Table_Type = Request.QueryString("sourceTable")
            'Else
            '    objUser.Source_Table_Type = ""
            'End If
            Dim dtJoinedDate As Date = Date.Parse(objEmployee.Joined_Date)
            If DateDiff(DateInterval.Day, Now.Date, dtJoinedDate) < 0 Then
                objUser.Effective_Date = Now.ToString(GeneralManager.GetDateTimeEntryFormatConfig)
            Else
                objUser.Effective_Date = objEmployee.Joined_Date
            End If


            objUser.Dept_Approver_Emp_ID = objEmployee.ReportingTo_ID
            objUser.UserGroupList = Standard3Manager.GetUserRoles(strOASSystemCode, "NORMAL USER", "", objMessage, "")
            ' If objUser.User_Site_Exists = True Then objUser.UserSiteList = Standard3Manager.GetMappingSites(strOASSystemCode, objEmp.Employee_ID, objMessage)

            objMessage = Standard3Manager.InsertUpdateUserWithoutApproval(objUser)

            If (objMessage.MsgCode = "") Then
                ApprovalManager.TransferEffectiveUser(rBlnSendEmail, objMessage, "", strOASSystemCode)
                rtn = "S"
                Return rtn
            Else
                Dim ex As New Exception(objMessage.MsgCode)
                Throw ex
            End If



        Catch ex As Exception
            GeneralManager.sentEmail_direct(GeneralManager.GetTechnicalSupportEmail_Backup, "AutoCreateOAS - " + objEmployee.Employee_ID, ex.ToString)
        End Try


        Return rtn
    End Function

    Public Shared Function AutoCreateE1SysAccount(ByVal rBlnSendEmail As Boolean, ByVal objSystemAccess As SystemAccess, ByVal objEmployee As Employee) As String

        Dim rtn = ""
        Dim objMessage As MessageObject = New MessageObject

        Dim AccessValueDTO As New AccessValueDTO
        AccessValueDTO.RoleId = ""
        AccessValueDTO.BuDept = New List(Of AccessValueBuDeptDTO)
        AccessValueDTO.E1BuDept = New List(Of AccessValueBuDeptDTO)
        AccessValueDTO.AuthorisationCodeIndividualRoles = New List(Of String)
        AccessValueDTO.AuthoriserCodeIndividualRoles = New List(Of String)

        Dim AccessValueDTO_approver As New AccessValueDTO
        AccessValueDTO_approver.RoleId = ""
        AccessValueDTO_approver.BuDept = New List(Of AccessValueBuDeptDTO)
        AccessValueDTO_approver.E1BuDept = New List(Of AccessValueBuDeptDTO)
        AccessValueDTO_approver.AuthorisationCodeIndividualRoles = New List(Of String)
        AccessValueDTO_approver.AuthoriserCodeIndividualRoles = New List(Of String)

        Try

            Dim objUser As New EMS

            objUser = EMSManager.GetUser(GeneralManager.GetCurrentCompanyCode, objSystemAccess.System_Code, GeneralManager.GetTemporaryTable, objEmployee.Employee_ID, objMessage)
            If (String.IsNullOrEmpty(objUser.Status)) Then
                objUser = EMSManager.GetUser(GeneralManager.GetCurrentCompanyCode, objSystemAccess.System_Code, "", objEmployee.Employee_ID, objMessage)
            End If

            objUser.Action = "INSERT"
            objUser.Source_Table_Type = GeneralManager.GetTemporaryTable

            Dim EmployeeAccess As New EmployeeAccess
            EmployeeAccess.StaffId = objEmployee.Employee_ID
            EmployeeAccess.ProjectCode = objSystemAccess.EMS_Project_Code

            ''AccessValue''
            Dim lsAccessValueDTO As New List(Of AccessValueDTO)

            AccessValueDTO.RoleName = "ngAuthApp~E1-RCS~Claimant"
            AccessValueDTO.RoleCode = "Claimant"

            lsAccessValueDTO.Add(AccessValueDTO)

            If (objEmployee.PositionType_Code = GeneralManager.GetPositionHOD) Then

                AccessValueDTO_approver.RoleName = "ngAuthApp~E1-RCS~Approver"
                AccessValueDTO_approver.RoleCode = "Approver"

                lsAccessValueDTO.Add(AccessValueDTO_approver)

            End If

            EmployeeAccess.AccessValue = lsAccessValueDTO
            ''AccessValue''


            objUser.EmployeeAccess = EmployeeAccess



            objUser.User_ID = objEmployee.Employee_ID
            objUser.User_Login_ID = objEmployee.Employee_ID
            objUser.User_Name = objEmployee.Employee_Name
            objUser.Employee_ID = objEmployee.Employee_ID
            objUser.System_ID = objSystemAccess.System_Code
            objUser.Status_User = True
            objUser.Status = "A"

            Dim dtJoinedDate As Date = Date.Parse(objEmployee.Joined_Date)
            If DateDiff(DateInterval.Day, Now.Date, dtJoinedDate) < 0 Then
                objUser.Effective_Date = Now.ToString(GeneralManager.GetDateTimeEntryFormatConfig)
            Else
                objUser.Effective_Date = objEmployee.Joined_Date
            End If

            objMessage = EMSManager.InsertUpdateUserWithoutApproval(objUser)
            If (objMessage.MsgCode = "") Then
                ApprovalManager.TransferEffectiveUser(rBlnSendEmail, objMessage, "", objSystemAccess.System_Code)
                rtn = "S"
                Return rtn
            Else
                Dim ex As New Exception(objMessage.MsgCode)
                Throw ex
            End If

        Catch ex As Exception
            GeneralManager.sentEmail_direct(GeneralManager.GetTechnicalSupportEmail_Backup, "AutoCreateE1SysAccount - " + objEmployee.Employee_ID, ex.ToString)
        End Try


        Return rtn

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

#Region "Public Function (Email)"

    Public Shared Sub SendEmailToApplicationOwner(ByVal rObjSystemRequest As SystemAccess, ByVal rObjApproval As Approval,
                                                  ByVal rStrRemark As String, ByRef rObjMessage As MessageObject,
                                                  Optional ByVal rStrEmailPrefix As String = "")
        'Send e-Mail for first Approver
        If String.IsNullOrEmpty(rObjApproval.Approver1_ID) Then Exit Sub

        Dim strEmailFrom As String
        Dim strEmailRecipient As String = ""
        Dim strEmailCC As String = ""
        Dim strEmailSubject As String
        Dim strEmailMessage As String
        Dim objApprover As User
        Dim strApproverName As String = ""
        Dim strDelegatees As String = ""
        Dim lstCC As New List(Of String)
        Dim blnOnBehalf As Boolean = False
        Dim strEmployeeEmail As String = ""
        Try
            Dim objEmployee As Employee = EmployeeManager.GetEmployee(rObjSystemRequest.Employee_ID, rObjMessage)
            strEmployeeEmail = EmployeeManager.GetEmployeeEmailRecipients(objEmployee.Employee_ID, rObjMessage)
            Dim objRequester As Employee = Nothing
            If Not String.IsNullOrEmpty(rObjSystemRequest.OnBehalf_By) Then
                blnOnBehalf = True
                objRequester = EmployeeManager.GetEmployee(rObjSystemRequest.OnBehalf_By, rObjMessage)
            Else
                objRequester = EmployeeManager.GetEmployee(rObjSystemRequest.Request_By, rObjMessage)
            End If

            'User Story 5545, remove HOD from CC
            'Dim objHOD As User = Nothing
            'If blnOnBehalf Then
            '  objHOD = UserManager.GetUser(objEmployee.HOD_ID, rObjMessage)
            'Else
            '  objHOD = UserManager.GetUser(objRequester.HOD_ID, rObjMessage)
            'End If
            'lstCC.Add(objHOD.Email)

            '--- Get the from
            strEmailFrom = GeneralManager.GetEmailAddress

            objApprover = UserManager.GetUser(rObjApproval.Approver1_ID, rObjMessage)
            strEmailRecipient = objApprover.Email
            strApproverName = objApprover.User_Name

            'User Story 5545
            '--- Delegatees of HOD
            'Dim lstDelegateeHOD As List(Of Approval) = ApprovalManager.GetActiveDelegations(objHOD.User_ID, rObjMessage)
            'lstCC.AddRange((From obj In lstDelegateeHOD Select obj.Delegatee_Email.Trim).ToList())

            '--- Delegatees of first approver
            Dim lstDelegatee1 As List(Of Approval) = ApprovalManager.GetActiveDelegations(rObjApproval.Approver1_ID, rObjMessage)
            lstCC.AddRange((From obj In lstDelegatee1 Select obj.Delegatee_Email.Trim).ToList())

            '--- Delegatees of second approver
            If rObjApproval.Approval_Condition_Code = GeneralManager.GetConditionTwoLevelOr Then
                If Not String.IsNullOrEmpty(rObjApproval.Approver2_ID) Then
                    Dim objApprover2 As User = UserManager.GetUser(rObjApproval.Approver2_ID, rObjMessage)
                    strEmailRecipient = strEmailRecipient & ";" & objApprover2.Email
                    strApproverName = strApproverName & " / " & objApprover2.User_Name

                    Dim lstDelegatee2 As List(Of Approval) = ApprovalManager.GetActiveDelegations(rObjApproval.Approver2_ID, rObjMessage)
                    lstCC.AddRange((From obj In lstDelegatee2 Select obj.Delegatee_Email.Trim).ToList())
                End If
            End If
            'If rStrEmailPrefix = "[REMINDER]" Then
            '  lstCC = New List(Of String)
            'End If
            '--- CC
            strEmailCC = String.Join(";", lstCC)

            '--- Get the subject
            strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailUserApprovalSubject")

            'Replace the following with actual values
            strEmailSubject = strEmailSubject.Replace("<App>", rObjSystemRequest.System_Description)
            strEmailSubject = strEmailSubject.Replace("<UserID>", rObjApproval.Emp_ID)
            strEmailSubject = strEmailSubject.Replace("<UserName>", rObjApproval.Emp_Name)

            '--- Get the content of the Email template.
            If GeneralManager.GetApplyEPS Then
                strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailUserApprovalMessage_EPS")
                Dim objUAMRequest As New UAMRequestParameter
                With objUAMRequest
                    .EmpID = rObjApproval.Emp_ID
                    .EmpName = rObjApproval.Emp_Name
                    .RequestNo = rObjSystemRequest.Request_ID
                    .RequestStatus = rObjSystemRequest.Request_Status
                    .RequestForm = rObjSystemRequest.Request_ID
                    .SystemDescription = rObjSystemRequest.System_Description
                    .RequesterName = objRequester.Employee_Name
                End With
                EPSManager.SetEPSEmailLink(strEmailMessage, rStrEmailPrefix, strEmailSubject, objUAMRequest, rObjMessage)
            Else
                strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailUserApprovalMessage")
            End If


            strEmailMessage = strEmailMessage.Replace("<Approver>", strApproverName)
            strEmailMessage = strEmailMessage.Replace("<App>", rObjSystemRequest.System_Description)


            If Not String.IsNullOrEmpty(rObjApproval.User_ID) And
                (rObjSystemRequest.System_Description.ToLower.Contains("net")) Then
                '---net suite is using email account as User_ID
                strEmailMessage = strEmailMessage.Replace("<UserID>", rObjApproval.User_ID)
            ElseIf rObjSystemRequest.User_Type = "T" Then
                '---HDP Tech is using AD/Email Name as User_ID 
                'TOCHECK: 2017.12.27 Fixing on Employee email
                'strEmailMessage = strEmailMessage.Replace("<UserID>", objEmployee.Employee_Email.Substring(0, objEmployee.Employee_Email.IndexOf("@")))
                strEmailMessage = strEmailMessage.Replace("<UserID>", strEmployeeEmail.Substring(0, strEmployeeEmail.IndexOf("@")))
            Else
                strEmailMessage = strEmailMessage.Replace("<UserID>", rObjApproval.Emp_ID)
            End If

            strEmailMessage = strEmailMessage.Replace("<UserName>", rObjApproval.Emp_Name)
            If objRequester IsNot Nothing Then
                strEmailMessage = strEmailMessage.Replace("<RequesterName>", objRequester.Employee_Name)
            Else
                Dim rObjRequesterName As User
                If blnOnBehalf = True Then
                    rObjRequesterName = UserManager.GetUser(rObjSystemRequest.OnBehalf_By, rObjMessage)
                Else
                    rObjRequesterName = UserManager.GetUser(rObjSystemRequest.Request_By, rObjMessage)
                End If
                strEmailMessage = strEmailMessage.Replace("<RequesterName>", rObjRequesterName.User_Name)
            End If

            strEmailMessage = strEmailMessage.Replace("<domain>", GeneralManager.GetAbsoluteUrl("~/Login.aspx"))

            Dim objApprovalForm As Approval = Nothing
            objApprovalForm = ApprovalManager.GetRequestForm(rObjSystemRequest.Request_ID, rObjMessage)
            If objApprovalForm IsNot Nothing Then
                rObjMessage = GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecipient, "",
                                                                     strEmailCC, strEmailSubject, strEmailMessage,
                                                                     objApprovalForm.File_Content, objApprovalForm.File_Name, objApprovalForm.Content_Type,
                                                                     GeneralManager.GetTransTypeRequest, rObjSystemRequest.Request_ID, rStrEmailPrefix)
            Else
                rObjMessage = GeneralManager.SendEmail(strEmailFrom, strEmailRecipient, "",
                                                       strEmailCC, strEmailSubject, strEmailMessage,
                                                       GeneralManager.GetTransTypeRequest, rObjSystemRequest.Request_ID, rStrEmailPrefix)
            End If

        Catch ex As Exception
            rObjMessage.MsgCode = "SendingEmail"
            rObjMessage.MsgType = "E"
        End Try
    End Sub

    Public Shared Sub SendEmailToSecondApprover(ByVal rObjSystemRequest As SystemAccess, ByVal rObjApproval As Approval,
                                                ByVal rStrRemark As String, ByRef rObjMessage As MessageObject,
                                                  Optional ByVal rStrEmailPrefix As String = "")
        'Send e-Mail for second Approver
        If String.IsNullOrEmpty(rObjApproval.Approver2_ID) Then Exit Sub

        Dim strEmailFrom As String
        Dim strEmailRecipient As String = ""
        Dim strEmailCC As String = ""
        Dim strEmailSubject As String
        Dim strEmailMessage As String
        Dim objApprover2 As User
        Dim strApproverName As String = ""
        Dim lstCC As New List(Of String)
        Dim strEmployeeEmail As String = ""

        Dim objEmployee As Employee = EmployeeManager.GetEmployee(rObjSystemRequest.Employee_ID, rObjMessage)
        strEmployeeEmail = EmployeeManager.GetEmployeeEmailRecipients(objEmployee.Employee_ID, rObjMessage)
        Dim objRequester As New Employee
        If Not String.IsNullOrEmpty(rObjSystemRequest.OnBehalf_By) Then
            objRequester = EmployeeManager.GetEmployee(rObjSystemRequest.OnBehalf_By, rObjMessage)
        Else
            objRequester = EmployeeManager.GetEmployee(rObjSystemRequest.Request_By, rObjMessage)
        End If

        If String.IsNullOrEmpty(objRequester.Employee_Name) Then
            Dim rObjRequesterName As User
            If Not String.IsNullOrEmpty(rObjSystemRequest.OnBehalf_By) Then
                rObjRequesterName = UserManager.GetUser(rObjSystemRequest.OnBehalf_By, rObjMessage)
            Else
                rObjRequesterName = UserManager.GetUser(rObjSystemRequest.Request_By, rObjMessage)
            End If

            objRequester.Employee_Name = rObjRequesterName.User_Name
        End If

        '--- Get the from
        strEmailFrom = GeneralManager.GetEmailAddress



        '--- Get Recipient
        objApprover2 = UserManager.GetUser(rObjApproval.Approver2_ID, rObjMessage)
        strEmailRecipient = objApprover2.Email
        strApproverName = objApprover2.User_Name

        '--- Delegatees of second approver
        Dim lstDelegatee2 As List(Of Approval) = ApprovalManager.GetActiveDelegations(rObjApproval.Approver2_ID, rObjMessage)
        lstCC = (From obj In lstDelegatee2 Select obj.Delegatee_Email.Trim).ToList()


        '--- Get CC
        strEmailCC = String.Join(";", lstCC)

        Dim strHODID As String = "-"
        Dim strHODName As String = "-"
        Dim strHODDate As String = "-"
        Dim strHODRemark As String = "-"
        Dim strAccAppID As String = "-"
        Dim strAccAppName As String = "-"
        Dim strAccAppDate As String = "-"
        Dim strAccAppRemark As String = "-"
        Dim strTopManagementID As String = "-"
        Dim strTopManagementName As String = "-"
        Dim strTopManagementDate As String = "-"
        Dim strTopManagementRemark As String = "-"
        Dim strHODApproverName As String = ""


        Dim dictApproval As Dictionary(Of String, String) = GetApprovalInfo(rObjSystemRequest, rObjApproval, rObjMessage)
        If dictApproval IsNot Nothing Then
            dictApproval.TryGetValue("HODID", strHODID)
            dictApproval.TryGetValue("HODName", strHODName)
            dictApproval.TryGetValue("HODDate", strHODDate)
            dictApproval.TryGetValue("HODRemark", strHODRemark)
            dictApproval.TryGetValue("AccAppID", strAccAppID)
            dictApproval.TryGetValue("AccAppName", strAccAppName)
            dictApproval.TryGetValue("AccAppDate", strAccAppDate)
            dictApproval.TryGetValue("AccAppRemark", strAccAppRemark)
            dictApproval.TryGetValue("TopManagementID", strTopManagementID)
            dictApproval.TryGetValue("TopManagementName", strTopManagementName)
            dictApproval.TryGetValue("TopManagementDate", strTopManagementDate)
            dictApproval.TryGetValue("TopManagementRemark", strTopManagementRemark)
        End If

        '--- Get the subject
        strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailUserApprovalTwoSubject")



        'Replace the following with actual values
        strEmailSubject = strEmailSubject.Replace("<App>", rObjApproval.System_Description)
        strEmailSubject = strEmailSubject.Replace("<UserID>", rObjApproval.Emp_ID)
        strEmailSubject = strEmailSubject.Replace("<UserName>", rObjApproval.Emp_Name)

        '--- Get the content of the Email template.
        If GeneralManager.GetApplyEPS Then
            strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailUserApprovalTwoMessage_EPS")
            Dim objUAMRequest As New UAMRequestParameter
            With objUAMRequest
                .EmpID = rObjApproval.Emp_ID
                .EmpName = rObjApproval.Emp_Name
                .RequestNo = rObjSystemRequest.Request_ID
                .RequestStatus = rObjSystemRequest.Request_Status
                .RequestForm = rObjSystemRequest.Request_ID
                .SystemDescription = rObjSystemRequest.System_Description
                .RequesterName = objRequester.Employee_Name
            End With
            EPSManager.SetEPSEmailLink(strEmailMessage, rStrEmailPrefix, strEmailSubject, objUAMRequest, rObjMessage)
        Else
            strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailUserApprovalTwoMessage")
            'strEmailMessage = strEmailMessage.Replace("<ApproverInfo>", GeneralManager.GetGlobalResourceObject("Message", "EmailHODApproverInfo", GeneralManager.GetENLanguage))
        End If


        strEmailMessage = strEmailMessage.Replace("<Approver>", objApprover2.User_Name)
        strEmailMessage = strEmailMessage.Replace("<App>", rObjApproval.System_Description)


        If Not String.IsNullOrEmpty(rObjApproval.User_ID) And
        (rObjSystemRequest.System_Description.ToLower.Contains("net")) Then
            '---net suite is using email account as User_ID
            strEmailMessage = strEmailMessage.Replace("<UserID>", rObjApproval.User_ID)
        ElseIf rObjSystemRequest.User_Type = "T" Then
            '---HDP Tech is using AD/Email Name as User_ID 
            'TOCHECK: 2017.12.27 Fixing on Employee email
            'strEmailMessage = strEmailMessage.Replace("<UserID>", objEmployee.Employee_Email.Substring(0, objEmployee.Employee_Email.IndexOf("@")))
            strEmailMessage = strEmailMessage.Replace("<UserID>", strEmployeeEmail.Substring(0, strEmployeeEmail.IndexOf("@")))
        Else
            strEmailMessage = strEmailMessage.Replace("<UserID>", rObjApproval.Emp_ID)
        End If

        strEmailMessage = strEmailMessage.Replace("<UserName>", rObjApproval.Emp_Name)
        'strEmailMessage = strEmailMessage.Replace("<Approver1ID>", strHODName)
        'strEmailMessage = strEmailMessage.Replace("<Approver1Date>", Format(Date.Now, GeneralManager.GetDateTimeReadOnlyFormatConfig))
        'strEmailMessage = strEmailMessage.Replace("<Approver1Remark>", rStrRemark)
        strEmailMessage = strEmailMessage.Replace("<RequesterName>", objRequester.Employee_Name)
        strEmailMessage = strEmailMessage.Replace("<domain>", GeneralManager.GetAbsoluteUrl("~/Login.aspx"))

        Dim objApprovalForm As Approval = Nothing
        objApprovalForm = ApprovalManager.GetRequestForm(rObjSystemRequest.Request_ID, rObjMessage)
        If objApprovalForm IsNot Nothing Then
            rObjMessage = GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecipient, "",
                                                   strEmailCC, strEmailSubject, strEmailMessage,
                                                   objApprovalForm.File_Content, objApprovalForm.File_Name, objApprovalForm.Content_Type,
                                                   GeneralManager.GetTransTypeRequest, rObjSystemRequest.Request_ID, rStrEmailPrefix)
        Else
            rObjMessage = GeneralManager.SendEmail(strEmailFrom, strEmailRecipient, "",
                                     strEmailCC, strEmailSubject, strEmailMessage,
                                     GeneralManager.GetTransTypeRequest, rObjSystemRequest.Request_ID, rStrEmailPrefix)
        End If

    End Sub

    Public Shared Sub SendEmailToHOD(ByVal rObjSystemRequest As SystemAccess, ByVal rObjApproval As Approval,
                                     ByVal rStrRemark As String, ByRef rObjMessage As MessageObject,
                                     Optional ByVal rStrEmailPrefix As String = "")
        'Send e-Mail to HOD
        Dim strEmailFrom As String
        Dim strEmailRecipient As String = ""
        Dim strEmailCC As String = ""
        Dim strEmailSubject As String
        Dim strEmailMessage As String
        Dim rStrRequestStatus As String = ""
        Dim objHOD As User
        Dim strHODName As String = ""
        Dim strDelegatees As String = ""
        Dim lstCC As New List(Of String)
        Dim blnOnBehalf As Boolean = False
        Dim strEmployeeEmail As String = ""

        Dim objEmployee As Employee = EmployeeManager.GetEmployee(rObjSystemRequest.Employee_ID, rObjMessage)
        strEmployeeEmail = EmployeeManager.GetEmployeeEmailRecipients(objEmployee.Employee_ID, rObjMessage)
        Dim objRequester As Employee = Nothing
        Dim objRequesterUser As User = Nothing
        If Not String.IsNullOrEmpty(rObjSystemRequest.OnBehalf_By) Then
            blnOnBehalf = True
            objRequester = EmployeeManager.GetEmployee(rObjSystemRequest.OnBehalf_By, rObjMessage)
            If objRequester Is Nothing Then
                objRequesterUser = UserManager.GetUser(rObjSystemRequest.OnBehalf_By, rObjMessage)
            End If
        Else
            objRequester = EmployeeManager.GetEmployee(rObjSystemRequest.Request_By, rObjMessage)
        End If

        '--- Get the from
        strEmailFrom = GeneralManager.GetEmailAddress

        '--- Get the subject
        strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailUserApprovalSubject")

        'If rObjSystemRequest.Request_By <> objEmployee.ReportingTo_ID And rObjSystemRequest.Request_By <> objEmployee.HOD_ID And rObjSystemRequest.Request_By <> rObjSystemRequest.Employee_ID Then
        '  objHOD = UserManager.GetUser(objEmployee.Employee_ID, rObjMessage)
        'End If
        If blnOnBehalf Then
            objHOD = UserManager.GetUser(objEmployee.HOD_ID, rObjMessage)
        Else
            If objRequester Is Nothing Then
                objHOD = UserManager.GetUser(objEmployee.HOD_ID, rObjMessage)
            Else
                objHOD = UserManager.GetUser(objRequester.HOD_ID, rObjMessage)
            End If

        End If
        strEmailRecipient = objHOD.Email
        strHODName = objHOD.User_Name

        '--- Supervisor
        If rObjSystemRequest.Request_Status <> GeneralManager.GetRequestStatusPendingHODApproval Then
            If objEmployee.Employee_ID <> objEmployee.ReportingTo_ID And objEmployee.Employee_ID = objEmployee.HOD_ID Then
                Dim objSPV As User = UserManager.GetUser(objEmployee.ReportingTo_ID, rObjMessage)
                If objSPV IsNot Nothing Then lstCC.Add(objSPV.Email)
            End If
        End If

        '--- Delegatees of HOD
        Dim lstDelegatee As List(Of Approval) = ApprovalManager.GetActiveDelegations(objHOD.User_ID, rObjMessage)
        lstCC.AddRange((From obj In lstDelegatee Select obj.Delegatee_Email.Trim).ToList())

        '--- CC
        strEmailCC = String.Join(";", lstCC)



        'Replace the following with actual values
        strEmailSubject = strEmailSubject.Replace("<UserID>", objEmployee.Employee_ID)
        strEmailSubject = strEmailSubject.Replace("<UserName>", objEmployee.Employee_Name)
        strEmailSubject = strEmailSubject.Replace("<App>", rObjSystemRequest.System_Description)

        '--- Get the content of the Email template.
        If GeneralManager.GetApplyEPS Then
            strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailUserApprovalMessage_EPS")
            Dim objUAMRequest As New UAMRequestParameter
            With objUAMRequest
                .EmpID = objEmployee.Employee_ID
                .EmpName = objEmployee.Employee_Name
                .RequestNo = rObjSystemRequest.Request_ID
                .RequestStatus = rObjSystemRequest.Request_Status
                .RequestForm = rObjSystemRequest.Request_ID
                .SystemDescription = rObjSystemRequest.System_Description
                If objRequester Is Nothing Then
                    .RequesterName = objRequesterUser.User_Name
                Else
                    .RequesterName = objRequester.Employee_Name
                End If
            End With
            EPSManager.SetEPSEmailLink(strEmailMessage, rStrEmailPrefix, strEmailSubject, objUAMRequest, rObjMessage)
        Else
            strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailUserApprovalMessage")
        End If

        strEmailMessage = strEmailMessage.Replace("<Approver>", strHODName)
        strEmailMessage = strEmailMessage.Replace("<App>", rObjSystemRequest.System_Description)
        If Not String.IsNullOrEmpty(rObjApproval.User_ID) And
          (rObjSystemRequest.System_Description.ToLower.Contains("net")) Then
            '---net suite is using email account as User_ID
            strEmailMessage = strEmailMessage.Replace("<UserID>", rObjApproval.User_ID)
        ElseIf rObjSystemRequest.User_Type = "T" Then
            '---HDP Tech is using AD/Email Name as User_ID 
            'TOCHECK: 2017.12.27 Fixing on Employee email
            'strEmailMessage = strEmailMessage.Replace("<UserID>", objEmployee.Employee_Email.Substring(0, objEmployee.Employee_Email.IndexOf("@")))
            strEmailMessage = strEmailMessage.Replace("<UserID>", strEmployeeEmail.Substring(0, strEmployeeEmail.IndexOf("@")))
        Else
            strEmailMessage = strEmailMessage.Replace("<UserID>", rObjApproval.Emp_ID)
        End If
        strEmailMessage = strEmailMessage.Replace("<RequestRefNo>", rObjSystemRequest.Request_ID)
        If objRequester Is Nothing Then
            strEmailMessage = strEmailMessage.Replace("<RequesterName>", objRequesterUser.User_Name)
        Else
            strEmailMessage = strEmailMessage.Replace("<RequesterName>", objRequester.Employee_Name)
        End If
        strEmailMessage = strEmailMessage.Replace("<UserName>", objEmployee.Employee_Name)
        strEmailMessage = strEmailMessage.Replace("<domain>", GeneralManager.GetAbsoluteUrl("~/ApprovalBrowse.aspx"))

        Dim objApproval As Approval = ApprovalManager.GetRequestForm(rObjSystemRequest.Request_ID, rObjMessage)
        If objApproval IsNot Nothing Then
            rObjMessage = GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecipient, "",
                                                   strEmailCC, strEmailSubject, strEmailMessage,
                                                   objApproval.File_Content, objApproval.File_Name, objApproval.Content_Type,
                                                   GeneralManager.GetTransTypeRequest, rObjSystemRequest.Request_ID, rStrEmailPrefix)
        Else
            rObjMessage = GeneralManager.SendEmail(strEmailFrom, strEmailRecipient, "",
                                     strEmailCC, strEmailSubject, strEmailMessage,
                                     GeneralManager.GetTransTypeRequest, rObjSystemRequest.Request_ID, rStrEmailPrefix)
        End If

    End Sub

    Public Shared Sub SendCancellationEmailToHOD(ByVal rObjSystemRequest As SystemAccess, ByVal rObjApproval As Approval,
                                                 ByVal rStrRemark As String, ByRef rObjMessage As MessageObject,
                                                Optional ByVal rStrEmailPrefix As String = "")
        'Send e-Mail to HOD
        Dim strEmailFrom As String
        Dim strEmailRecipient As String = ""
        Dim strEmailCC As String = ""
        Dim strEmailSubject As String
        Dim strEmailMessage As String
        Dim rStrRequestStatus As String = ""
        Dim objHOD As User
        Dim strHODName As String = ""
        Dim strDelegatees As String = ""
        Dim lstCC As New List(Of String)
        Dim blnOnBehalf As Boolean = False
        Dim objServer As SystemAccess = SystemAccessManager.GetServer(rObjSystemRequest.System_Code, rObjMessage)
        Dim strEmployeeEmail As String = ""

        Dim objEmployee As Employee = EmployeeManager.GetEmployee(rObjSystemRequest.Employee_ID, rObjMessage)
        strEmployeeEmail = EmployeeManager.GetEmployeeEmailRecipients(objEmployee.Employee_ID, rObjMessage)
        Dim objRequester As Employee = Nothing
        If Not String.IsNullOrEmpty(rObjSystemRequest.OnBehalf_By) Then
            blnOnBehalf = True
            objRequester = EmployeeManager.GetEmployee(rObjSystemRequest.OnBehalf_By, rObjMessage)
        Else
            objRequester = EmployeeManager.GetEmployee(rObjSystemRequest.Request_By, rObjMessage)
        End If

        '--- Get the from
        strEmailFrom = GeneralManager.GetEmailAddress

        '--- Get the subject
        strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailSystemRequestCancelHODSubject")

        'If rObjSystemRequest.Request_By <> objEmployee.ReportingTo_ID And rObjSystemRequest.Request_By <> objEmployee.HOD_ID And rObjSystemRequest.Request_By <> rObjSystemRequest.Employee_ID Then
        '  objHOD = UserManager.GetUser(objEmployee.Employee_ID, rObjMessage)
        'End If
        If blnOnBehalf Then
            objHOD = UserManager.GetUser(objEmployee.HOD_ID, rObjMessage)
        Else
            objHOD = UserManager.GetUser(objRequester.HOD_ID, rObjMessage)
        End If
        strEmailRecipient = objHOD.Email
        strHODName = objHOD.User_Name

        '--- Supervisor
        If rObjSystemRequest.Request_Status <> GeneralManager.GetRequestStatusPendingHODApproval Then
            If objEmployee.Employee_ID <> objEmployee.ReportingTo_ID And objEmployee.Employee_ID = objEmployee.HOD_ID Then
                Dim objSPV As User = UserManager.GetUser(objEmployee.ReportingTo_ID, rObjMessage)
                If objSPV IsNot Nothing Then lstCC.Add(objSPV.Email)
            End If
        End If

        '--- Delegatees of HOD
        Dim lstDelegatee As List(Of Approval) = ApprovalManager.GetActiveDelegations(objHOD.User_ID, rObjMessage)
        lstCC.AddRange((From obj In lstDelegatee Select obj.Delegatee_Email.Trim).ToList())

        '--- CC
        strEmailCC = String.Join(";", lstCC)


        strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailSystemRequestCancelHODMessage")

        'Replace the following with actual values
        strEmailSubject = strEmailSubject.Replace("<UserID>", objEmployee.Employee_ID)
        strEmailSubject = strEmailSubject.Replace("<UserName>", objEmployee.Employee_Name)
        strEmailSubject = strEmailSubject.Replace("<App>", objServer.System_Description)

        strEmailMessage = strEmailMessage.Replace("<HODName>", strHODName)
        strEmailMessage = strEmailMessage.Replace("<App>", objServer.System_Description)
        If Not String.IsNullOrEmpty(rObjApproval.User_ID) And
          (rObjSystemRequest.System_Description.ToLower.Contains("net")) Then
            '---net suite is using email account as User_ID
            strEmailMessage = strEmailMessage.Replace("<UserID>", rObjApproval.User_ID)
        ElseIf rObjSystemRequest.User_Type = "T" Then
            '---HDP Tech is using AD/Email Name as User_ID 
            'TOCHECK: 2017.12.27 Fixing on Employee email
            'strEmailMessage = strEmailMessage.Replace("<UserID>", objEmployee.Employee_Email.Substring(0, objEmployee.Employee_Email.IndexOf("@")))
            strEmailMessage = strEmailMessage.Replace("<UserID>", strEmployeeEmail.Substring(0, strEmployeeEmail.IndexOf("@")))
        Else
            strEmailMessage = strEmailMessage.Replace("<UserID>", rObjApproval.Emp_ID)
        End If
        strEmailMessage = strEmailMessage.Replace("<RequestRefNo>", rObjSystemRequest.Request_ID)
        strEmailMessage = strEmailMessage.Replace("<RequesterName>", objRequester.Employee_Name)
        strEmailMessage = strEmailMessage.Replace("<UserName>", objEmployee.Employee_Name)

        'Dim objApproval As Approval = ApprovalManager.GetRequestForm(rObjSystemRequest.Request_ID, rObjMessage)
        'If objApproval IsNot Nothing Then
        '  rObjMessage = GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecipient, "", _
        '                                         strEmailCC, strEmailSubject, strEmailMessage, _
        '                                         objApproval.File_Content, objApproval.File_Name, objApproval.Content_Type, _
        '                                         GeneralManager.GetTransTypeRequest, rObjSystemRequest.Request_ID, rStrEmailPrefix)
        'Else
        rObjMessage = GeneralManager.SendEmail(strEmailFrom, strEmailRecipient, "",
                                 strEmailCC, strEmailSubject, strEmailMessage,
                                 GeneralManager.GetTransTypeRequest, rObjSystemRequest.Request_ID, rStrEmailPrefix)
        'End If

    End Sub


    Public Shared Sub SendEmailRequesterApprovedRequest(ByVal rObjSystemRequest As SystemAccess, ByVal rObjApproval As Approval, ByVal rStrRemark As String, ByVal rBlnTopMgmt As Boolean, ByRef rObjMessage As MessageObject)
        'Send Email to Requester (Approved Request)
        Dim strEmailFrom As String
        Dim strEmailRecipient As String = ""
        Dim strEmailCC As String = ""
        Dim strEmailSubject As String
        Dim strEmailMessage As String

        Dim strHODID As String = "-"
        Dim strHODName As String = "-"
        Dim strHODDate As String = "-"
        Dim strHODRemark As String = "-"
        Dim strAccAppID As String = "-"
        Dim strAccAppName As String = "-"
        Dim strAccAppDate As String = "-"
        Dim strAccAppRemark As String = "-"
        Dim strTopManagementID As String = "-"
        Dim strTopManagementName As String = "-"
        Dim strTopManagementDate As String = "-"
        Dim strTopManagementRemark As String = "-"
        Dim strHODApproverName As String = ""
        Dim strApprover1Name As String = ""
        Dim strApprover2Name As String = ""
        Dim strRequester As String = ""
        Dim blnAppOwner As Boolean = False
        Dim blnAccApp As Boolean = False
        Dim blnOnBehalf As Boolean = False
        Dim lstCC As New List(Of String)

        Dim strEmployeeEmail As String = ""

        If rObjSystemRequest.Request_Status = GeneralManager.GetRequestStatusPendingApplicationOwnerApproval Then
            If rObjSystemRequest.Approver1_By = GeneralManager.GetCurrentUserID Then
                blnAppOwner = True
                rObjSystemRequest.Request_Status = GeneralManager.GetRequestStatusPendingEffectiveDate
            End If
        End If

        Dim objApprover2 As User = UserManager.GetUser(rObjApproval.Approver2_ID, rObjMessage)
        If objApprover2 IsNot Nothing Then
            blnAccApp = True
        End If

        Dim dictApproval As Dictionary(Of String, String) = GetApprovalInfo(rObjSystemRequest, rObjApproval, rObjMessage)
        If dictApproval IsNot Nothing Then
            dictApproval.TryGetValue("HODID", strHODID)
            dictApproval.TryGetValue("HODName", strHODName)
            dictApproval.TryGetValue("HODDate", strHODDate)
            dictApproval.TryGetValue("HODRemark", strHODRemark)
            dictApproval.TryGetValue("AccAppID", strAccAppID)
            dictApproval.TryGetValue("AccAppName", strAccAppName)
            dictApproval.TryGetValue("AccAppDate", strAccAppDate)
            dictApproval.TryGetValue("AccAppRemark", strAccAppRemark)
            dictApproval.TryGetValue("TopManagementID", strTopManagementID)
            dictApproval.TryGetValue("TopManagementName", strTopManagementName)
            dictApproval.TryGetValue("TopManagementDate", strTopManagementDate)
            dictApproval.TryGetValue("TopManagementRemark", strTopManagementRemark)
        End If

        '--- Get From
        strEmailFrom = GeneralManager.GetEmailAddress

        'If rObjSystemRequest.Navigate_Url.Contains("RCSUserBrowse.aspx") Or objServer.Navigate_Url.Contains("HDPUserBrowse.aspx") Then
        '  objApproval.User_ID = strLoginID
        'End If

        '--- Get the recepient
        Dim objEmployee As Employee = EmployeeManager.GetEmployee(rObjSystemRequest.Employee_ID, rObjMessage)
        strEmployeeEmail = EmployeeManager.GetEmployeeEmailRecipients(objEmployee.Employee_ID, rObjMessage)
        Dim objRequester As Employee = EmployeeManager.GetEmployee(rObjSystemRequest.Request_By, rObjMessage)
        If Not String.IsNullOrEmpty(rObjSystemRequest.OnBehalf_By) Then
            blnOnBehalf = True
            objRequester = EmployeeManager.GetEmployee(rObjSystemRequest.OnBehalf_By, rObjMessage)
        Else
            objRequester = EmployeeManager.GetEmployee(rObjSystemRequest.Request_By, rObjMessage)
        End If
        'TOCHECK: 2017.12.27 Fixing on Employee email
        'strEmailRecipient = objRequester.Employee_Email
        strEmailRecipient = EmployeeManager.GetEmployeeEmailRecipients(objRequester.Employee_ID, rObjMessage)
        strRequester = objRequester.Employee_Name

        Dim objHOD As User = Nothing
        If blnOnBehalf Then
            objHOD = UserManager.GetUser(objEmployee.HOD_ID, rObjMessage)
        Else
            objHOD = UserManager.GetUser(objRequester.HOD_ID, rObjMessage)
        End If

        If objEmployee.Employee_ID <> objEmployee.ReportingTo_ID And objEmployee.Employee_ID = objHOD.User_ID Then
            Dim objRSV As User = UserManager.GetUser(objEmployee.ReportingTo_ID, rObjMessage)
            If objRSV IsNot Nothing Then lstCC.Add(objRSV.Email.Trim)
        End If

        '--- CC
        strEmailCC = String.Join(";", lstCC)

        '--- Get the subject
        strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailRequesterApprovedSubject")
        '--- Get the content of the Email template.
        strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailRequesterApprovedMessage")

        'Replace the following with actual values
        strEmailSubject = strEmailSubject.Replace("<App>", rObjApproval.System_Description)
        strEmailSubject = strEmailSubject.Replace("<UserID>", rObjApproval.Emp_ID)
        strEmailSubject = strEmailSubject.Replace("<UserName>", rObjApproval.Emp_Name)
        strEmailMessage = strEmailMessage.Replace("<Requester>", objRequester.Employee_Name)
        strEmailMessage = strEmailMessage.Replace("<App>", rObjApproval.System_Description)
        If Not String.IsNullOrEmpty(rObjApproval.User_ID) And
          (rObjSystemRequest.System_Description.ToLower.Contains("net")) Then
            '---net suite is using email account as User_ID
            strEmailMessage = strEmailMessage.Replace("<UserID>", rObjApproval.User_ID)
        ElseIf rObjSystemRequest.User_Type = "T" Then
            '---HDP Tech is using AD/Email Name as User_ID 
            'TOCHECK: 2017.12.27 Fixing on Employee email
            'strEmailMessage = strEmailMessage.Replace("<UserID>", objEmployee.Employee_Email.Substring(0, objEmployee.Employee_Email.IndexOf("@")))
            strEmailMessage = strEmailMessage.Replace("<UserID>", strEmployeeEmail.Substring(0, strEmployeeEmail.IndexOf("@")))
        Else
            strEmailMessage = strEmailMessage.Replace("<UserID>", rObjApproval.Emp_ID)
        End If
        strEmailMessage = strEmailMessage.Replace("<UserName>", rObjApproval.Emp_Name)

        If rObjSystemRequest.ApprovalCondition_Code = GeneralManager.GetConditionOneLevel And blnAppOwner = True Then
            'HOD Approval + APplicaiton owner approval (same person)
            Dim objHODApprover As User = UserManager.GetUser(rObjApproval.HODApprover_ID, rObjMessage)
            strHODApproverName = objHODApprover.User_Name
            If rObjApproval.HODDelegatee_ID <> "" And rObjApproval.HODDelegatee_ID <> rObjApproval.HODApprover_ID Then
                Dim objHODDelegatee As User = UserManager.GetUser(rObjApproval.HODDelegatee_ID, rObjMessage)
                strHODApproverName = strHODApproverName + " (via " + objHODDelegatee.User_Name + ")"
            End If
            strEmailMessage = strEmailMessage.Replace("<ApproverInfo>", GeneralManager.GetGlobalResourceObject("Message", "EmailHODApproverInfo", GeneralManager.GetENLanguage) & GeneralManager.GetGlobalResourceObject("Message", "EmailFirstLevelApproverInfo", GeneralManager.GetENLanguage))
            strEmailMessage = strEmailMessage.Replace("<ApproverInfo2>", GeneralManager.GetGlobalResourceObject("Message", "EmailHODApproverInfo") & GeneralManager.GetGlobalResourceObject("Message", "EmailFirstLevelApproverInfo"))
            strEmailMessage = strEmailMessage.Replace("<HODApproverID>", strHODApproverName)
            strEmailMessage = strEmailMessage.Replace("<HODApproverDate>", Format(Date.Now, GeneralManager.GetDateTimeReadOnlyFormatConfig))
            strEmailMessage = strEmailMessage.Replace("<HODApproverRemark>", rStrRemark)

            Dim objApprover1 As User = UserManager.GetUser(rObjApproval.Approver1_ID, rObjMessage)
            strApprover1Name = objApprover1.User_Name
            If rObjApproval.Delegatee1_ID <> "" And rObjApproval.Delegatee1_ID <> rObjApproval.Approver1_ID Then
                Dim objApprover1Delegatee As User = UserManager.GetUser(rObjApproval.Delegatee1_ID, rObjMessage)
                strApprover1Name = strApprover1Name + " (via " + objApprover1Delegatee.User_Name + ")"
            End If
            strEmailMessage = strEmailMessage.Replace("<Approver1ID>", strApprover1Name)
            strEmailMessage = strEmailMessage.Replace("<Approver1Date>", Format(Date.Now, GeneralManager.GetDateTimeReadOnlyFormatConfig))
            strEmailMessage = strEmailMessage.Replace("<Approver1Remark>", rStrRemark)

            'fransisca add notification to IT
            ApprovalManager.SendApprovedRequestEmailtoIT_LimitedAdmin(rObjApproval, rObjSystemRequest, rObjMessage)


        ElseIf rObjSystemRequest.Request_Status = GeneralManager.GetRequestStatusPendingAccountApproval Then
            'HOD Approval only  
            Dim objHODApprover As User = UserManager.GetUser(rObjApproval.HODApprover_ID, rObjMessage)
            strHODApproverName = objHODApprover.User_Name
            If rObjApproval.HODDelegatee_ID <> "" And rObjApproval.HODDelegatee_ID <> rObjApproval.HODApprover_ID Then
                Dim objHODDelegatee As User = UserManager.GetUser(rObjApproval.HODDelegatee_ID, rObjMessage)
                strHODApproverName = strHODApproverName + " (via " + objHODDelegatee.User_Name + ")"
            End If

            strEmailMessage = strEmailMessage.Replace("<ApproverInfo>", GeneralManager.GetGlobalResourceObject("Message", "EmailHODApproverInfo", GeneralManager.GetENLanguage) & GeneralManager.GetGlobalResourceObject("Message", "EmailWaitSecondApprover", GeneralManager.GetENLanguage))
            strEmailMessage = strEmailMessage.Replace("<ApproverInfo2>", GeneralManager.GetGlobalResourceObject("Message", "EmailHODApproverInfo") & GeneralManager.GetGlobalResourceObject("Message", "EmailWaitSecondApprover"))
            strEmailMessage = strEmailMessage.Replace("<HODApproverID>", strHODApproverName)
            strEmailMessage = strEmailMessage.Replace("<HODApproverDate>", Format(Date.Now, GeneralManager.GetDateTimeReadOnlyFormatConfig))
            strEmailMessage = strEmailMessage.Replace("<HODApproverRemark>", rStrRemark)

        ElseIf rObjSystemRequest.Request_Status = GeneralManager.GetRequestStatusPendingApplicationOwnerApproval Then
            'Pending ApplicationOwner Approval
            Dim objHODApprover As User = UserManager.GetUser(rObjApproval.HODApprover_ID, rObjMessage)
            strHODApproverName = objHODApprover.User_Name
            If rObjApproval.HODDelegatee_ID <> "" And rObjApproval.HODDelegatee_ID <> rObjApproval.HODApprover_ID Then
                Dim objHODDelegatee = UserManager.GetUser(rObjApproval.HODDelegatee_ID, rObjMessage)
                strHODApproverName = strHODApproverName + " (via " + objHODDelegatee.User_Name + ")"
            End If

            'strEmailMessage = strEmailMessage.Replace("<ApproverInfo>", GeneralManager.GetGlobalResourceObject("Message", "EmailHODApproverInfo", GeneralManager.GetENLanguage) & GeneralManager.GetGlobalResourceObject("Message", "EmailWaitSecondApprover", GeneralManager.GetENLanguage))
            'strEmailMessage = strEmailMessage.Replace("<ApproverInfo2>", GeneralManager.GetGlobalResourceObject("Message", "EmailHODApproverInfo") & GeneralManager.GetGlobalResourceObject("Message", "EmailWaitSecondApprover"))
            Dim strApprovalInfo As String = ""
            If blnAccApp Then
                strApprovalInfo = GeneralManager.GetGlobalResourceObject("Message", "EmailHODApproverInfo", GeneralManager.GetENLanguage) &
                                                        GeneralManager.GetGlobalResourceObject("Message", "EmailSecondLevelApproverInfo", GeneralManager.GetENLanguage) & GeneralManager.GetGlobalResourceObject("Message", "EmailWaitSecondApprover", GeneralManager.GetENLanguage)
            Else
                strApprovalInfo = GeneralManager.GetGlobalResourceObject("Message", "EmailHODApproverInfo", GeneralManager.GetENLanguage) & GeneralManager.GetGlobalResourceObject("Message", "EmailWaitSecondApprover", GeneralManager.GetENLanguage)

            End If
            strEmailMessage = strEmailMessage.Replace("<ApproverInfo>", strApprovalInfo)
            strEmailMessage = strEmailMessage.Replace("<ApproverInfo2>", strApprovalInfo)

            strEmailMessage = strEmailMessage.Replace("<HODApproverID>", strHODApproverName)
            strEmailMessage = strEmailMessage.Replace("<HODApproverDate>", Format(Date.Now, GeneralManager.GetDateTimeReadOnlyFormatConfig))
            strEmailMessage = strEmailMessage.Replace("<HODApproverRemark>", IIf(String.IsNullOrEmpty(rObjApproval.HODApprover_Remark), rStrRemark, rObjApproval.HODApprover_Remark))

            If blnAccApp Then
                strApprover2Name = objApprover2.User_Name
                If rObjApproval.Delegatee2_ID <> "" And rObjApproval.Delegatee2_ID <> rObjApproval.Approver2_ID Then
                    Dim objApproverDelegatee2 As User = UserManager.GetUser(rObjApproval.Delegatee2_ID, rObjMessage)
                    strApprover2Name = strApprover2Name + " (via " + objApproverDelegatee2.User_Name + ")"
                End If
                strEmailMessage = strEmailMessage.Replace("<Approver2ID>", strApprover2Name)
                strEmailMessage = strEmailMessage.Replace("<Approver2Date>", Format(Date.Now, GeneralManager.GetDateTimeReadOnlyFormatConfig))
                strEmailMessage = strEmailMessage.Replace("<Approver2Remark>", rStrRemark)
            End If
        ElseIf rObjSystemRequest.Request_Status = GeneralManager.GetRequestStatusPendingEffectiveDate Then
            '1 level approval or 2level approval - or
            '--- Approved by application owner

            If rBlnTopMgmt Then
                '--- skip adding HOD approval info
                strEmailMessage = strEmailMessage.Replace("<ApproverInfo>", GeneralManager.GetGlobalResourceObject("Message", "EmailFirstLevelApproverInfo", GeneralManager.GetENLanguage))
                strEmailMessage = strEmailMessage.Replace("<ApproverInfo2>", GeneralManager.GetGlobalResourceObject("Message", "EmailFirstLevelApproverInfo"))
            Else
                strHODApproverName = rObjApproval.HODApprover_ByName
                If strHODName <> objEmployee.HOD_Name Then
                    strHODApproverName = strHODApproverName + " (via " + rObjApproval.HODApprover_ByName + ")"
                End If

                Dim strApprovalInfo As String = ""
                If blnAccApp Then
                    strApprovalInfo = GeneralManager.GetGlobalResourceObject("Message", "EmailHODApproverInfo", GeneralManager.GetENLanguage) &
                                                            GeneralManager.GetGlobalResourceObject("Message", "EmailSecondLevelApproverInfo", GeneralManager.GetENLanguage) &
                                                            GeneralManager.GetGlobalResourceObject("Message", "EmailFirstLevelApproverInfo", GeneralManager.GetENLanguage)
                Else
                    strApprovalInfo = GeneralManager.GetGlobalResourceObject("Message", "EmailHODApproverInfo", GeneralManager.GetENLanguage) &
                                                            GeneralManager.GetGlobalResourceObject("Message", "EmailFirstLevelApproverInfo", GeneralManager.GetENLanguage)

                End If

                strEmailMessage = strEmailMessage.Replace("<ApproverInfo>", strApprovalInfo)
                strEmailMessage = strEmailMessage.Replace("<ApproverInfo2>", strApprovalInfo)
                strEmailMessage = strEmailMessage.Replace("<HODApproverID>", strHODName)
                strEmailMessage = strEmailMessage.Replace("<HODApproverDate>", strHODDate)
                strEmailMessage = strEmailMessage.Replace("<HODApproverRemark>", strHODRemark)
            End If


            If blnAccApp Then
                strApprover2Name = objApprover2.User_Name
                If rObjApproval.Delegatee2_ID <> "" And rObjApproval.Delegatee2_ID <> strAccAppName Then
                    Dim objApproverDelegatee2 As User = UserManager.GetUser(rObjApproval.Delegatee2_ID, rObjMessage)
                    strApprover2Name = strApprover2Name + " (via " + objApproverDelegatee2.User_Name + ")"
                End If
                strEmailMessage = strEmailMessage.Replace("<Approver2ID>", strAccAppName)
                strEmailMessage = strEmailMessage.Replace("<Approver2Date>", strAccAppDate)
                strEmailMessage = strEmailMessage.Replace("<Approver2Remark>", strAccAppRemark)
            End If

            Dim objApprover1 As User = UserManager.GetUser(rObjApproval.Approver1_ID, rObjMessage)
            strApprover1Name = objApprover1.User_Name
            If rObjApproval.Delegatee1_ID <> "" And rObjApproval.Delegatee1_ID <> rObjApproval.Approver1_ID Then
                Dim objApproverDelegatee As User = UserManager.GetUser(rObjApproval.Delegatee1_ID, rObjMessage)
                strApprover1Name = strApprover1Name + " (via " + objApproverDelegatee.User_Name + ")"
            End If
            strEmailMessage = strEmailMessage.Replace("<Approver1ID>", strApprover1Name)
            strEmailMessage = strEmailMessage.Replace("<Approver1Date>", Format(Date.Now, GeneralManager.GetDateTimeReadOnlyFormatConfig))
            strEmailMessage = strEmailMessage.Replace("<Approver1Remark>", rStrRemark)

            'fransisca notification to IT
            ApprovalManager.SendApprovedRequestEmailtoIT_LimitedAdmin(rObjApproval, rObjSystemRequest, rObjMessage)

        Else

            Dim objHODApprover As User = UserManager.GetUser(rObjApproval.HODApprover_ID, rObjMessage)
            strHODApproverName = objHODApprover.User_Name
            If rObjApproval.HODDelegatee_ID <> "" And rObjApproval.HODDelegatee_ID <> rObjApproval.HODApprover_ID Then
                Dim objHODDelegatee = UserManager.GetUser(rObjApproval.HODDelegatee_ID, rObjMessage)
                strHODApproverName = strHODApproverName + " (via " + objHODDelegatee.User_Name + ")"
            End If

            'strEmailMessage = strEmailMessage.Replace("<ApproverInfo>", GeneralManager.GetGlobalResourceObject("Message", "EmailHODApproverInfo", GeneralManager.GetENLanguage) & GeneralManager.GetGlobalResourceObject("Message", "EmailWaitSecondApprover", GeneralManager.GetENLanguage))
            'strEmailMessage = strEmailMessage.Replace("<ApproverInfo2>", GeneralManager.GetGlobalResourceObject("Message", "EmailHODApproverInfo") & GeneralManager.GetGlobalResourceObject("Message", "EmailWaitSecondApprover"))
            Dim strApprovalInfo As String = ""
            If blnAccApp Then
                strApprovalInfo = GeneralManager.GetGlobalResourceObject("Message", "EmailHODApproverInfo", GeneralManager.GetENLanguage) &
                                                        GeneralManager.GetGlobalResourceObject("Message", "EmailSecondLevelApproverInfo", GeneralManager.GetENLanguage) &
                                                        GeneralManager.GetGlobalResourceObject("Message", "EmailFirstLevelApproverInfo", GeneralManager.GetENLanguage)
            Else
                strApprovalInfo = GeneralManager.GetGlobalResourceObject("Message", "EmailHODApproverInfo", GeneralManager.GetENLanguage) &
                                                        GeneralManager.GetGlobalResourceObject("Message", "EmailFirstLevelApproverInfo", GeneralManager.GetENLanguage)

            End If
            strEmailMessage = strEmailMessage.Replace("<ApproverInfo>", strApprovalInfo)
            strEmailMessage = strEmailMessage.Replace("<ApproverInfo2>", strApprovalInfo)

            strEmailMessage = strEmailMessage.Replace("<HODApproverID>", strHODApproverName)
            strEmailMessage = strEmailMessage.Replace("<HODApproverDate>", Format(Date.Now, GeneralManager.GetDateTimeReadOnlyFormatConfig))
            strEmailMessage = strEmailMessage.Replace("<HODApproverRemark>", IIf(String.IsNullOrEmpty(rObjApproval.HODApprover_Remark), rStrRemark, rObjApproval.HODApprover_Remark))

            If blnAccApp Then
                strApprover2Name = objApprover2.User_Name
                If rObjApproval.Delegatee2_ID <> "" And rObjApproval.Delegatee2_ID <> rObjApproval.Approver2_ID Then
                    Dim objApproverDelegatee2 As User = UserManager.GetUser(rObjApproval.Delegatee2_ID, rObjMessage)
                    strApprover2Name = strApprover2Name + " (via " + objApproverDelegatee2.User_Name + ")"
                End If
                strEmailMessage = strEmailMessage.Replace("<Approver2ID>", strApprover2Name)
                strEmailMessage = strEmailMessage.Replace("<Approver2Date>", Format(Date.Now, GeneralManager.GetDateTimeReadOnlyFormatConfig))
                strEmailMessage = strEmailMessage.Replace("<Approver2Remark>", rStrRemark)
            End If


            Dim objApprover1 As User = UserManager.GetUser(rObjApproval.Approver1_ID, rObjMessage)
            strApprover1Name = objApprover1.User_Name
            If rObjApproval.Delegatee1_ID <> "" And rObjApproval.Delegatee1_ID <> rObjApproval.Approver1_ID Then
                Dim objApproverDelegatee As User = UserManager.GetUser(rObjApproval.Delegatee1_ID, rObjMessage)
                strApprover1Name = strApprover1Name + " (via " + objApproverDelegatee.User_Name + ")"
            End If
            strEmailMessage = strEmailMessage.Replace("<Approver1ID>", strApprover1Name)
            strEmailMessage = strEmailMessage.Replace("<Approver1Date>", Format(Date.Now, GeneralManager.GetDateTimeReadOnlyFormatConfig))
            strEmailMessage = strEmailMessage.Replace("<Approver1Remark>", rStrRemark)


        End If

        Dim objApprovalForm As Approval = Nothing
        objApprovalForm = ApprovalManager.GetRequestForm(rObjSystemRequest.Request_ID, rObjMessage)
        If objApprovalForm IsNot Nothing Then
            GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecipient, "",
                                                   strEmailCC, strEmailSubject, strEmailMessage,
                                                   objApprovalForm.File_Content, objApprovalForm.File_Name, objApprovalForm.Content_Type,
                                                   GeneralManager.GetTransTypeRequest, rObjSystemRequest.Request_ID)
        Else
            GeneralManager.SendEmail(strEmailFrom, strEmailRecipient, "",
                                     strEmailCC, strEmailSubject, strEmailMessage,
                                     GeneralManager.GetTransTypeRequest, rObjSystemRequest.Request_ID)
        End If

    End Sub

    Public Shared Sub SendEmailRequesterRejectedRequest(ByVal rObjSystemRequest As SystemAccess, ByVal rObjApproval As Approval, ByVal rStrRemark As String, ByVal rObjMessage As MessageObject)
        'Send Email to Requester (Rejected Request)
        Dim strEmailFrom As String
        Dim strEmailRecipient As String = ""
        Dim strEmailCC As String = ""
        Dim strEmailSubject As String
        Dim strEmailMessage As String
        Dim rStrRequestStatus As String = ""
        Dim strHODName As String = ""
        Dim strDelegatees As String = ""
        Dim lstCC As New List(Of String)
        Dim strApprover As String = ""
        Dim blnDelegate As Boolean = False
        Dim blnOnBehalf As Boolean = False
        Dim objUser As User
        Dim strEmployeeEmail As String = ""
        strEmailFrom = GeneralManager.GetEmailAddress

        Dim objEmployee As Employee = EmployeeManager.GetEmployee(rObjSystemRequest.Employee_ID, rObjMessage)
        strEmployeeEmail = EmployeeManager.GetEmployeeEmailRecipients(objEmployee.Employee_ID, rObjMessage)
        '--- Get the recepient
        Dim objRequester As Employee = Nothing
        If Not String.IsNullOrEmpty(rObjSystemRequest.OnBehalf_By) Then
            blnOnBehalf = True
            objRequester = EmployeeManager.GetEmployee(rObjSystemRequest.OnBehalf_By, rObjMessage)
        Else
            objRequester = EmployeeManager.GetEmployee(rObjSystemRequest.Request_By, rObjMessage)
        End If
        'TOCHECK: 2017.12.27 Fixing on Employee email
        'strEmailRecipient = objRequester.Employee_Email
        strEmailRecipient = EmployeeManager.GetEmployeeEmailRecipients(objRequester.Employee_ID, rObjMessage)
        '--- CC Delegatees & HOD
        Dim objHOD As User = Nothing
        If blnOnBehalf Then
            objHOD = UserManager.GetUser(objEmployee.HOD_ID, rObjMessage)
        Else
            objHOD = UserManager.GetUser(objRequester.HOD_ID, rObjMessage)
        End If
        lstCC.Add(objHOD.Email)
        Dim lstDelegatee As List(Of Approval) = ApprovalManager.GetActiveDelegations(objHOD.User_ID, rObjMessage)
        lstCC.AddRange((From obj In lstDelegatee Select obj.Delegatee_Email.Trim).ToList())

        '--- CC
        strEmailCC = String.Join(";", lstCC)

        objUser = UserManager.GetUser(GeneralManager.GetCurrentUserID, rObjMessage)
        If rObjSystemRequest.Previous_Status = GeneralManager.GetRequestStatusPendingApplicationOwnerApproval Then
            'If (objApproval.Approver1_ID <> "" And objApproval.HODApprover_By <> "") Then
            Dim objApprover1 As User = UserManager.GetUser(rObjApproval.Approver1_ID, rObjMessage)
            If objApprover1 IsNot Nothing Then strApprover = objApprover1.User_Name
            If rObjApproval.Delegatee1_ID <> "" And rObjApproval.Delegatee1_ID <> rObjApproval.Approver1_ID Then
                Dim objApprover1Delegatee As User = UserManager.GetUser(rObjApproval.Delegatee1_ID, rObjMessage)
                strApprover = strApprover + " (via " + objApprover1Delegatee.User_Name + ")"
            End If
        ElseIf rObjSystemRequest.Previous_Status = GeneralManager.GetRequestStatusPendingAccountApproval Then
            Dim objApprover2 As User = UserManager.GetUser(rObjApproval.Approver2_ID, rObjMessage)
            If objApprover2 IsNot Nothing Then strApprover = objApprover2.User_Name
            If rObjApproval.Delegatee2_ID <> "" And rObjApproval.Delegatee2_ID <> rObjApproval.Approver2_ID Then
                Dim objApprover2Delegatee As User = UserManager.GetUser(rObjApproval.Delegatee2_ID, rObjMessage)
                strApprover = strApprover + " (via " + objApprover2Delegatee.User_Name + ")"
            End If
        Else
            Dim objHODApprover As User = UserManager.GetUser(rObjApproval.HODApprover_ID, rObjMessage)
            If objHODApprover IsNot Nothing Then strApprover = objHODApprover.User_Name
            If rObjApproval.HODDelegatee_ID <> "" And rObjApproval.HODDelegatee_ID <> rObjApproval.HODApprover_ID Then
                Dim objHODDelegatee As User = UserManager.GetUser(rObjApproval.HODDelegatee_ID, rObjMessage)
                strApprover = strApprover + " (via " + objHODDelegatee.User_Name + ")"
            End If
        End If

        '--- Get the subject
        strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailRequesterRejectedSubject")
        '--- Get the content of the Email template.
        strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailRequesterRejectedMessage")

        'Replace the following with actual values
        strEmailSubject = strEmailSubject.Replace("<App>", rObjApproval.System_Description)
        strEmailSubject = strEmailSubject.Replace("<UserID>", rObjApproval.Emp_ID)
        strEmailSubject = strEmailSubject.Replace("<UserName>", rObjApproval.Emp_Name)
        strEmailMessage = strEmailMessage.Replace("<App>", rObjApproval.System_Description)
        strEmailMessage = strEmailMessage.Replace("<Creator>", objRequester.Employee_Name)
        If Not String.IsNullOrEmpty(rObjApproval.User_ID) And
          (rObjSystemRequest.System_Description.ToLower.Contains("net")) Then
            '---net suite is using email account as User_ID
            strEmailMessage = strEmailMessage.Replace("<UserID>", rObjApproval.User_ID)
        ElseIf (rObjSystemRequest.User_Type = "T") Then
            '---HDP Tech is using AD/Email Name as User_ID 
            'TOCHECK: 2017.12.27 Fixing on Employee email
            'strEmailMessage = strEmailMessage.Replace("<UserID>", objEmployee.Employee_Email.Substring(0, objEmployee.Employee_Email.IndexOf("@")))
            strEmailMessage = strEmailMessage.Replace("<UserID>", strEmployeeEmail.Substring(0, strEmployeeEmail.IndexOf("@")))
        Else
            strEmailMessage = strEmailMessage.Replace("<UserID>", rObjApproval.Emp_ID)
        End If
        strEmailMessage = strEmailMessage.Replace("<UserName>", rObjApproval.Emp_Name)
        strEmailMessage = strEmailMessage.Replace("<Remark>", rStrRemark)
        strEmailMessage = strEmailMessage.Replace("<Approver>", strApprover)
        strEmailMessage = strEmailMessage.Replace("<domain>", GeneralManager.GetAbsoluteUrl("~/ApprovalList.aspx"))

        Dim objApprovalForm As Approval = Nothing
        objApprovalForm = ApprovalManager.GetRequestForm(rObjSystemRequest.Request_ID, rObjMessage)
        If objApprovalForm IsNot Nothing Then
            GeneralManager.SendEmailWithAttachment(strEmailFrom, strEmailRecipient, "",
                                                   strEmailCC, strEmailSubject, strEmailMessage,
                                                   objApprovalForm.File_Content, objApprovalForm.File_Name, objApprovalForm.Content_Type,
                                                   GeneralManager.GetTransTypeRequest, rObjSystemRequest.Request_ID)
        Else
            GeneralManager.SendEmail(strEmailFrom, strEmailRecipient, "",
                                     strEmailCC, strEmailSubject, strEmailMessage,
                                     GeneralManager.GetTransTypeRequest, rObjSystemRequest.Request_ID)
        End If
    End Sub

    Public Shared Function GetApprovalInfo(ByVal rObjSystemRequest As SystemAccess, ByVal rObjApproval As Approval, ByRef rObjMessage As MessageObject, Optional ByVal rStrConnString As String = "") As Dictionary(Of String, String)
        If rObjSystemRequest Is Nothing Then Return Nothing

        Dim strConnString As String = ""
        strConnString = IIf(rStrConnString = "", GeneralManager.GetConnectionString, rStrConnString)

        Dim strHODID As String = "-"
        Dim strHODName As String = "-"
        Dim strHODDate As String = "-"
        Dim strHODRemark As String = "-"


        Dim strAccAppID As String = "-"
        Dim strAccAppName As String = "-"
        Dim strAccAppDate As String = "-"
        Dim strAccAppRemark As String = "-"

        Dim strTopManagementID As String = "-"
        Dim strTopManagementName As String = "-"
        Dim strTopManagementDate As String = "-"
        Dim strTopManagementRemark As String = "-"
        Dim dict As New Dictionary(Of String, String)

        Dim lstApprovalAction As List(Of Approval) = ApprovalManager.GetRequestActions(rObjSystemRequest.Request_ID, strConnString, rObjMessage, "")
        For Each objApprovalAction In lstApprovalAction
            If rObjSystemRequest.Request_Status = GeneralManager.GetRequestStatusNew Or rObjSystemRequest.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval Then
                Exit For
            End If
            If objApprovalAction.Previous_Status = GeneralManager.GetRequestStatusPendingHODApproval Then
                If objApprovalAction.Next_Status = GeneralManager.GetRequestStatusPendingEffectiveDate Then
                    strHODID = objApprovalAction.Action_By
                    strHODName = objApprovalAction.Action_ByName
                    strHODDate = objApprovalAction.Action_Date
                    strHODRemark = objApprovalAction.Action_Remarks

                    strAccAppID = objApprovalAction.Action_By
                    strAccAppName = objApprovalAction.Action_ByName
                    strAccAppDate = objApprovalAction.Action_Date
                    strAccAppRemark = objApprovalAction.Action_Remarks

                    strTopManagementID = objApprovalAction.Action_By
                    strTopManagementName = objApprovalAction.Action_ByName
                    strTopManagementDate = objApprovalAction.Action_Date
                    strTopManagementRemark = objApprovalAction.Action_Remarks
                    Exit For
                ElseIf objApprovalAction.Next_Status = GeneralManager.GetRequestStatusPendingApplicationOwnerApproval Then
                    strAccAppID = objApprovalAction.Action_By
                    strAccAppName = objApprovalAction.Action_ByName
                    strAccAppDate = objApprovalAction.Action_Date
                    strAccAppRemark = objApprovalAction.Action_Remarks

                    strHODID = objApprovalAction.Action_By
                    strHODName = objApprovalAction.Action_ByName
                    strHODDate = objApprovalAction.Action_Date
                    strHODRemark = objApprovalAction.Action_Remarks
                Else
                    strHODID = objApprovalAction.Action_By
                    strHODName = objApprovalAction.Action_ByName
                    strHODDate = objApprovalAction.Action_Date
                    strHODRemark = objApprovalAction.Action_Remarks
                    Exit For
                End If
            ElseIf (objApprovalAction.Previous_Status = GeneralManager.GetRequestStatusPendingAccountApproval) And
                  objApprovalAction.Unikey = 1 And strHODID = "-" Then
                If objApprovalAction.Next_Status = GeneralManager.GetRequestStatusPendingEffectiveDate Then

                    strAccAppID = objApprovalAction.Action_By
                    strAccAppName = objApprovalAction.Action_ByName
                    strAccAppDate = objApprovalAction.Action_Date
                    strAccAppRemark = objApprovalAction.Action_Remarks

                    strTopManagementID = objApprovalAction.Action_By
                    strTopManagementName = objApprovalAction.Action_ByName
                    strTopManagementDate = objApprovalAction.Action_Date
                    strTopManagementRemark = objApprovalAction.Action_Remarks
                    Exit For
                Else
                    strAccAppID = objApprovalAction.Action_By
                    strAccAppName = objApprovalAction.Action_ByName
                    strAccAppDate = objApprovalAction.Action_Date
                    strAccAppRemark = objApprovalAction.Action_Remarks
                End If
            ElseIf (objApprovalAction.Previous_Status = GeneralManager.GetRequestStatusPendingApplicationOwnerApproval) And
                  objApprovalAction.Unikey = 1 And strHODID = "-" And strAccAppID = "-" Then
                strTopManagementID = objApprovalAction.Action_By
                strTopManagementName = objApprovalAction.Action_ByName
                strTopManagementDate = objApprovalAction.Action_Date
                strTopManagementRemark = objApprovalAction.Action_Remarks
            End If
        Next

        Dim objEmployee As Employee = EmployeeManager.GetEmployee(rObjSystemRequest.Employee_ID, strConnString, rObjMessage)
        '--- check requester is HOD
        If objEmployee.HOD_ID = rObjSystemRequest.Request_By Then
            objEmployee = EmployeeManager.GetEmployee(rObjSystemRequest.Request_By, rObjMessage)
        ElseIf (rObjSystemRequest.Request_By = rObjSystemRequest.OnBehalf_By Or rObjSystemRequest.OnBehalf_By = "") Then
            objEmployee = EmployeeManager.GetEmployee(rObjSystemRequest.Request_By, rObjMessage)
        End If
        'strHODApprovalBy = objEmployee.HOD_Name
        If strHODID <> "-" Then
            If objEmployee.HOD_ID <> strHODID Then
                strHODName = objEmployee.HOD_Name & " (via " & strHODName & ")"
            End If
        End If

        Dim objSystemAccessAcc As SystemAccess = SystemAccessManager.GetServer(rObjSystemRequest.System_Code, strConnString, rObjMessage)
        Dim objAccApp As User = UserManager.GetUser(objSystemAccessAcc.Approver2_By, strConnString, rObjMessage)
        If objAccApp IsNot Nothing Then
            If strAccAppID <> "-" Then
                If objSystemAccessAcc.Approver2_By <> strAccAppID Then
                    strAccAppName = objAccApp.User_Name & " (via " & strAccAppName & ")"
                End If
            End If
        End If

        Dim objSystemAccess As SystemAccess = SystemAccessManager.GetServer(rObjSystemRequest.System_Code, strConnString, rObjMessage)
        Dim objTopManagement As User = UserManager.GetUser(objSystemAccess.Approver1_By, strConnString, rObjMessage)
        If objTopManagement IsNot Nothing Then
            If strTopManagementID <> "-" Then
                If objSystemAccess.Approver1_By <> strTopManagementID Then
                    strTopManagementName = objTopManagement.User_Name & " (via " & strTopManagementName & ")"
                End If
            End If
        End If
        'strTopManagementApprovalBy = objTopManagement.User_Name

        dict.Add("HODID", strHODID)
        dict.Add("HODName", strHODName)
        dict.Add("HODDate", strHODDate)
        dict.Add("HODRemark", strHODRemark)
        dict.Add("AccAppID", strAccAppID)
        dict.Add("AccAppName", strAccAppName)
        dict.Add("AccAppDate", strAccAppDate)
        dict.Add("AccAppRemark", strAccAppRemark)
        dict.Add("TopManagementID", strTopManagementID)
        dict.Add("TopManagementName", strTopManagementName)
        dict.Add("TopManagementDate", strTopManagementDate)
        dict.Add("TopManagementRemark", strTopManagementRemark)

        Return dict

    End Function

    Public Shared Sub DeactivateAccess(ByVal Employee_ID As String, ByRef objMessage As MessageObject)

        Dim strEffectiveDate = DateTime.Now.ToString(GeneralManager.GetDateTimeEntryFormatConfig)
        Dim strEffectiveTime = "00:00"
        Dim dteEffective = DateTime.Parse(strEffectiveDate & " " & strEffectiveTime)

        Dim dt As New DataTable()
        dt.Columns.Add("SystemAccess", GetType(String))
        dt.Columns.Add("Enviroment", GetType(String))
        dt.Columns.Add("Status", GetType(String))

        Dim lstCurrentSystemAccessS = SystemAccessManager.GetSystemAccessS(Employee_ID, objMessage, "")

        For j = 0 To lstCurrentSystemAccessS.Count - 1

            Dim r As DataRow = dt.NewRow()

            Try
                Dim objSystemAccess = lstCurrentSystemAccessS(j)

                r("SystemAccess") = $"{objSystemAccess.System_Code} ({objSystemAccess.System_Description})"
                r("Enviroment") = "Live"

                objSystemAccess.Action = "UPDATE"

                ' Handle specific system access for RCSUserBrowse.aspx
                If objSystemAccess.Navigate_Url.Contains("RCSUserBrowse.aspx") Then
                    Dim intUserID As Integer = RCSManager.GetUserIDByLoginID(objSystemAccess.System_Code, objSystemAccess.User_ID_Value, Nothing)
                    If intUserID = 0 Then
                        intUserID = RCSManager.GetUserIDByEmployeeID(objSystemAccess.System_Code, objSystemAccess.User_ID_Value, Nothing)
                        If intUserID <> 0 Then
                            objSystemAccess.User_ID_Value = intUserID
                        End If
                    Else
                        objSystemAccess.User_ID_Value = intUserID
                    End If
                End If

                objMessage = SystemAccessManager.UpdateSystemAccess(objSystemAccess, strEffectiveDate, strEffectiveTime)

                If Not String.IsNullOrEmpty(objMessage.MsgCode) Then
                    r("Status") = objMessage.MsgCode
                    dt.Rows.Add(r)
                    Continue For
                End If

                If DateDiff(DateInterval.Second, Date.Now, dteEffective) <= 0 Then
                    ApprovalManager.TransferEffectiveUser(False, objMessage, "", lstCurrentSystemAccessS(j).System_Code)

                    If Not String.IsNullOrEmpty(objMessage.MsgCode) Then
                        r("Status") = objMessage.MsgCode
                        dt.Rows.Add(r)
                        Continue For
                    End If
                End If

                r("Status") = "Deactivation Success"

            Catch ex As Exception
                r("Status") = ex.Message
            Finally
                dt.Rows.Add(r)
            End Try
        Next

        ' Process temp system requests for the user
        Dim lstUserTemp As List(Of SystemAccess) = SystemAccessManager.GetSystemUsers("E", "", "", Employee_ID, "", "", GeneralManager.GetTemporaryTable, objMessage, "")

        For i = 0 To lstUserTemp.Count - 1
            Dim r As DataRow = dt.NewRow()

            Try
                If lstUserTemp(i).Access_TableName.Contains(GeneralManager.GetTemporaryTable) Then
                    Dim objSystemAccess = lstUserTemp(i)
                    Dim isAlreadyProcessed = dt.AsEnumerable().Any(Function(row) row.Field(Of String)("SystemAccess").Contains(objSystemAccess.System_Code))

                    If Not isAlreadyProcessed Then
                        r("SystemAccess") = $"{objSystemAccess.System_Code} ({objSystemAccess.System_Description})"
                        r("Enviroment") = "Temp"

                        objMessage = SystemAccessManager.UpdateSystemAccess(objSystemAccess, strEffectiveDate, strEffectiveTime)
                        If Not String.IsNullOrEmpty(objMessage.MsgCode) Then
                            r("Status") = objMessage.MsgCode
                            dt.Rows.Add(r)
                            Continue For
                        End If

                        r("Status") = "Deactivation Success"
                    End If
                End If
            Catch ex As Exception
                r("Status") = ex.Message
            Finally
                dt.Rows.Add(r)
            End Try
        Next

        If dt.Rows.Count > 0 Then
            GeneralManager.sentEmail_direct(GeneralManager.GetTechnicalSupportEmail_Backup, $"DeactivateAccess ({Employee_ID}): ", GeneralManager.GenerateHtmlTableFromDataTable(dt))
        End If

    End Sub


#End Region

End Class
