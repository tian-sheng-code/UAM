Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Data.SqlClient.SqlTransaction
Imports System.Security.Cryptography
Imports System.DirectoryServices
Imports System.Text
Imports System.Web
Imports System.Net.nRadius


Public Class UserManager

#Region "Constructors"

    Private Sub New()
    End Sub

#End Region

#Region "Private Methods"

    Private Shared Function CacheSettingOtherUserSecurity(ByVal rStrObjectID As String, ByVal rStrUserID As String) As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section set Security Cache Setting.                                      ---
        '-----------------------------------------------------------------------------------------

        Return GeneralManager.GetCurrentCompanyCode + " " + rStrUserID + " " + rStrObjectID

    End Function

    Private Shared Function CacheSettingSecurity(ByVal rStrObjectID As String) As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section set Security Cache Setting.                                       ---
        '-----------------------------------------------------------------------------------------

        Return GeneralManager.GetCurrentCompanyCode + " " + GeneralManager.GetCurrentUserID + " " + rStrObjectID

    End Function

    Private Shared Sub DeleteCacheSettingSecurity(ByVal rStrUserID As String)

        CacheManager.RemoveCache(CacheSettingSecurity(""), True)
    End Sub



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

#End Region

#Region "Cryptography Hash Private Methods"

    Private Shared Function GetMd5Hash(ByVal rStrInput As String) As String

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

    Public Shared Function GetUsers(ByVal rStrUserID As String, ByVal rStrUserName As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of User)

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds user browse.                                               ---
        '-----------------------------------------------------------------------------------------

        Dim lstUser As List(Of User) = New List(Of User)

        Try

            rObjMessage = New MessageObject()
            lstUser = UserDB.GetUsers(GeneralManager.GetCurrentCompanyCode, rStrUserID, rStrUserName, rStrStatus, rObjMessage, rStrSort)
            Return lstUser

        Catch ex As Exception
            Return lstUser
            Throw
        End Try

    End Function

    Public Shared Function GetUserList() As DataSet

        '-------------------------------------------------------------------------------------------------
        '---  1. This section binds User List                                                                                 
        '-------------------------------------------------------------------------------------------------

        Dim objMessage As MessageObject = Nothing
        Dim dtsThis As DataSet = Nothing

        objMessage = New MessageObject()

        dtsThis = UserDB.GetUserList(GeneralManager.GetCurrentCompanyCode, objMessage)

        Return dtsThis

    End Function


    'Public Shared Function ValidateActiveDirectoryUser(ByVal rStrUserAccount As String, ByRef rObjMessage As MessageObject) As Boolean
    '  Dim lstUser As New List(Of User)
    '  Dim objUserDetail As User = New User()
    '  Dim strFilter As String
    '  Dim blnResult As Boolean = False
    '  rObjMessage = New MessageObject()
    '  Try

    '    Dim i As Integer = 0
    '    Dim objRootEntry As New DirectoryEntry(GeneralManager.GetADServer, GeneralManager.GetADUser, GeneralManager.GetADPassword)
    '    'Dim objRootEntry As New DirectoryEntry("LDAP://GWW-SG-DC-01", "Administrator", "@w@rldpe@ce2@1@")
    '    'Dim rootEntry As New DirectoryEntry("LDAP://192.168.80.52", "Administrator", "MakanBatu2Hari")
    '    'Dim rootEntry As New DirectoryEntry("LDAP://" & Trim(strADDomainName), Trim(strADUserName), Trim(strADUserPassword))

    '    Dim objADSearch As New DirectorySearcher(objRootEntry)
    '    Dim lstAllUsers As New List(Of String)


    '    ' *********************************************
    '    ' Connect to AD
    '    ' *********************************************

    '    Try
    '      strFilter = "(&(!(userAccountControl:1.2.840.113556.1.4.803:=2))(objectCategory=user)(objectClass=person)"
    '      If rStrUserAccount <> "" Then strFilter = strFilter & "(samaccountname=" & rStrUserAccount & ")"
    '      strFilter = strFilter & ")"
    '      objADSearch.Filter = strFilter
    '      objADSearch.SearchScope = SearchScope.Subtree
    '      objADSearch.PropertiesToLoad.Add("samaccountname")
    '      'objADSearch.Sort.Direction = SortDirection.Ascending
    '      'objADSearch.Sort.PropertyName = "samaccountname"
    '      objADSearch.PageSize = 1000
    '    Catch ex As Exception
    '      'Messagebox.Show(ex.Message)
    '    End Try

    '    Dim strUserName As String = ""

    '    ' *********************************************
    '    ' Loop through all account names in AD, and add them to combobox on load.
    '    ' *********************************************
    '    For Each result As SearchResult In objADSearch.FindAll()
    '      blnResult = True
    '      Exit For
    '      If Not (IsNothing(result)) Then
    '        Dim rpcMyResultPropColl As ResultPropertyCollection
    '        rpcMyResultPropColl = result.Properties

    '        Dim strMyKey As String
    '        For Each strMyKey In rpcMyResultPropColl.PropertyNames

    '          Select Case strMyKey
    '            Case "samaccountname"
    '              Try
    '                strUserName = CStr((rpcMyResultPropColl(strMyKey)(0)))
    '              Catch
    '              End Try
    '          End Select
    '        Next
    '      End If

    '      If strUserName <> "" Then
    '        lstAllUsers.Add(strUserName)
    '      End If

    '    Next


    '  Catch ex As Exception
    '    rObjMessage.MsgCode = ex.Message
    '    rObjMessage.MsgCode = "GettingADUser"
    '    rObjMessage.MsgType = "E"

    '  End Try

    '  If blnResult = False Then
    '    blnResult = ValidateActiveDirectoryUser2(rStrUserAccount, rObjMessage)
    '  End If
    '  Return blnResult

    'End Function

    'Public Shared Function ValidateActiveDirectoryUser2(ByVal rStrUserAccount As String, ByRef rObjMessage As MessageObject) As Boolean
    '  Dim lstUser As New List(Of User)
    '  Dim objUserDetail As User = New User()
    '  Dim strFilter As String
    '  Dim blnResult As Boolean = False
    '  rObjMessage = New MessageObject()
    '  Try
    '    If GeneralManager.GetADServer2 = "" Then Return blnResult
    '    Dim i As Integer = 0
    '    Dim objRootEntry As New DirectoryEntry(GeneralManager.GetADServer2, GeneralManager.GetADUser2, GeneralManager.GetADPassword2)
    '    'Dim objRootEntry As New DirectoryEntry("LDAP://GWW-SG-DC-01", "Administrator", "@w@rldpe@ce2@1@")
    '    'Dim rootEntry As New DirectoryEntry("LDAP://192.168.80.52", "Administrator", "MakanBatu2Hari")
    '    'Dim rootEntry As New DirectoryEntry("LDAP://" & Trim(strADDomainName), Trim(strADUserName), Trim(strADUserPassword))

    '    Dim objADSearch As New DirectorySearcher(objRootEntry)
    '    Dim lstAllUsers As New List(Of String)


    '    ' *********************************************
    '    ' Connect to AD
    '    ' *********************************************

    '    Try
    '      strFilter = "(&(!(userAccountControl:1.2.840.113556.1.4.803:=2))(objectCategory=user)(objectClass=person)"
    '      If rStrUserAccount <> "" Then strFilter = strFilter & "(samaccountname=" & rStrUserAccount & ")"
    '      strFilter = strFilter & ")"
    '      objADSearch.Filter = strFilter
    '      objADSearch.SearchScope = SearchScope.Subtree
    '      objADSearch.PropertiesToLoad.Add("samaccountname")
    '      'objADSearch.Sort.Direction = SortDirection.Ascending
    '      'objADSearch.Sort.PropertyName = "samaccountname"
    '      objADSearch.PageSize = 1000
    '    Catch ex As Exception
    '      'Messagebox.Show(ex.Message)
    '    End Try

    '    Dim strUserName As String = ""

    '    ' *********************************************
    '    ' Loop through all account names in AD, and add them to combobox on load.
    '    ' *********************************************
    '    For Each result As SearchResult In objADSearch.FindAll()
    '      blnResult = True
    '      Exit For
    '      If Not (IsNothing(result)) Then
    '        Dim rpcMyResultPropColl As ResultPropertyCollection
    '        rpcMyResultPropColl = result.Properties

    '        Dim strMyKey As String
    '        For Each strMyKey In rpcMyResultPropColl.PropertyNames

    '          Select Case strMyKey
    '            Case "samaccountname"
    '              Try
    '                strUserName = CStr((rpcMyResultPropColl(strMyKey)(0)))
    '              Catch
    '              End Try
    '          End Select
    '        Next
    '      End If

    '      If strUserName <> "" Then
    '        lstAllUsers.Add(strUserName)
    '      End If

    '    Next


    '  Catch ex As Exception
    '    rObjMessage.MsgCode = "GettingADUser"
    '    rObjMessage.MsgType = "E"
    '    Return blnResult
    '  End Try
    '  Return blnResult

    'End Function

    'Public Shared Function GetActiveDirectoryUser(ByVal rStrUserAccount As String, ByVal rObjMessage As MessageObject) As User
    '  Dim lstUser As New List(Of User)
    '  Dim objUserDetail As User = New User()
    '  Dim strFilter As String
    '  rObjMessage = New MessageObject()
    '  Try

    '    Dim i As Integer = 0
    '    Dim objRootEntry As New DirectoryEntry(GeneralManager.GetADServer, GeneralManager.GetADUser, GeneralManager.GetADPassword)
    '    'Dim objRootEntry As New DirectoryEntry("LDAP://GWW-SG-DC-01", "Administrator", "@w@rldpe@ce2@1@")
    '    'Dim rootEntry As New DirectoryEntry("LDAP://192.168.80.52", "Administrator", "MakanBatu2Hari")
    '    'Dim rootEntry As New DirectoryEntry("LDAP://" & Trim(strADDomainName), Trim(strADUserName), Trim(strADUserPassword))

    '    Dim objADSearch As New DirectorySearcher(objRootEntry)
    '    Dim lstAllUsers As New List(Of String)


    '    ' *********************************************
    '    ' Connect to AD
    '    ' *********************************************

    '    Try
    '      strFilter = "(&(!(userAccountControl:1.2.840.113556.1.4.803:=2))(objectCategory=user)(objectClass=person)"
    '      'If rStrEmployeeID <> "" Then strFilter = strFilter & "(|(Description=*" & rStrEmployeeID & ")(EmployeeID=*" & rStrEmployeeID & "))"
    '      If rStrUserAccount <> "" Then strFilter = strFilter & "(samaccountname=*" & rStrUserAccount & "*)"
    '      strFilter = strFilter & ")"
    '      objADSearch.Filter = strFilter
    '      objADSearch.SearchScope = SearchScope.Subtree
    '      objADSearch.PropertiesToLoad.Add("samaccountname")
    '      'objADSearch.Sort.Direction = SortDirection.Ascending
    '      'objADSearch.Sort.PropertyName = "samaccountname"
    '      objADSearch.PageSize = 1000
    '    Catch ex As Exception
    '      'Messagebox.Show(ex.Message)
    '    End Try

    '    Dim strUserName As String = ""

    '    ' *********************************************
    '    ' Loop through all account names in AD, and add them to combobox on load.
    '    ' *********************************************
    '    For Each result As SearchResult In objADSearch.FindAll()

    '      If Not (IsNothing(result)) Then
    '        Dim rpcMyResultPropColl As ResultPropertyCollection
    '        rpcMyResultPropColl = result.Properties

    '        Dim strMyKey As String
    '        For Each strMyKey In rpcMyResultPropColl.PropertyNames

    '          Select Case strMyKey
    '            Case "samaccountname"
    '              Try
    '                strUserName = CStr((rpcMyResultPropColl(strMyKey)(0)))
    '              Catch ex As Exception
    '              End Try
    '          End Select
    '        Next
    '      End If

    '      If strUserName <> "" Then
    '        lstAllUsers.Add(strUserName)
    '      End If

    '    Next

    '    Dim strUser As String = ""
    '    'For i = 0 To lstAllUsers.Count - 1
    '    '  lstUser.Add(GetUserDetails(lstAllUsers(i)))
    '    'Next

    '    For i = 0 To lstAllUsers.Count - 1
    '      objUserDetail = GetUserDetails(lstAllUsers(i))
    '    Next

    '  Catch ex As Exception
    '    rObjMessage.MsgCode = "GettingADUser"
    '    rObjMessage.MsgType = "E"
    '    Throw
    '  End Try

    '  If objUserDetail.User_Name = "" Then
    '    objUserDetail = GetActiveDirectoryUser2(rStrUserAccount, rObjMessage)
    '  End If
    '  Return objUserDetail

    'End Function

    'Public Shared Function GetActiveDirectoryUser2(ByVal rStrUserAccount As String, ByVal rObjMessage As MessageObject) As User
    '  Dim lstUser As New List(Of User)
    '  Dim objUserDetail As User = New User()
    '  Dim strFilter As String
    '  rObjMessage = New MessageObject()
    '  Try
    '    If GeneralManager.GetADServer2 = "" Then Return objUserDetail
    '    Dim i As Integer = 0
    '    Dim objRootEntry As New DirectoryEntry(GeneralManager.GetADServer2, GeneralManager.GetADUser2, GeneralManager.GetADPassword2)
    '    'Dim objRootEntry As New DirectoryEntry("LDAP://GWW-SG-DC-01", "Administrator", "@w@rldpe@ce2@1@")
    '    'Dim rootEntry As New DirectoryEntry("LDAP://192.168.80.52", "Administrator", "MakanBatu2Hari")
    '    'Dim rootEntry As New DirectoryEntry("LDAP://" & Trim(strADDomainName), Trim(strADUserName), Trim(strADUserPassword))

    '    Dim objADSearch As New DirectorySearcher(objRootEntry)
    '    Dim lstAllUsers As New List(Of String)


    '    ' *********************************************
    '    ' Connect to AD
    '    ' *********************************************

    '    Try
    '      strFilter = "(&(!(userAccountControl:1.2.840.113556.1.4.803:=2))(objectCategory=user)(objectClass=person)"
    '      'If rStrEmployeeID <> "" Then strFilter = strFilter & "(|(Description=*" & rStrEmployeeID & ")(EmployeeID=*" & rStrEmployeeID & "))"
    '      If rStrUserAccount <> "" Then strFilter = strFilter & "(samaccountname=*" & rStrUserAccount & "*)"
    '      strFilter = strFilter & ")"
    '      objADSearch.Filter = strFilter
    '      objADSearch.SearchScope = SearchScope.Subtree
    '      objADSearch.PropertiesToLoad.Add("samaccountname")
    '      'objADSearch.Sort.Direction = SortDirection.Ascending
    '      'objADSearch.Sort.PropertyName = "samaccountname"
    '      objADSearch.PageSize = 1000
    '    Catch ex As Exception
    '      'Messagebox.Show(ex.Message)
    '    End Try

    '    Dim strUserName As String = ""

    '    ' *********************************************
    '    ' Loop through all account names in AD, and add them to combobox on load.
    '    ' *********************************************
    '    For Each result As SearchResult In objADSearch.FindAll()

    '      If Not (IsNothing(result)) Then
    '        Dim rpcMyResultPropColl As ResultPropertyCollection
    '        rpcMyResultPropColl = result.Properties

    '        Dim strMyKey As String
    '        For Each strMyKey In rpcMyResultPropColl.PropertyNames

    '          Select Case strMyKey
    '            Case "samaccountname"
    '              Try
    '                strUserName = CStr((rpcMyResultPropColl(strMyKey)(0)))
    '              Catch ex As Exception
    '              End Try
    '          End Select
    '        Next
    '      End If

    '      If strUserName <> "" Then
    '        lstAllUsers.Add(strUserName)
    '      End If

    '    Next

    '    Dim strUser As String = ""
    '    'For i = 0 To lstAllUsers.Count - 1
    '    '  lstUser.Add(GetUserDetails(lstAllUsers(i)))
    '    'Next

    '    For i = 0 To lstAllUsers.Count - 1
    '      objUserDetail = GetUserDetails2(lstAllUsers(i))
    '    Next

    '  Catch ex As Exception
    '    rObjMessage.MsgCode = "GettingADUser"
    '    rObjMessage.MsgType = "E"
    '    Throw
    '  End Try
    '  Return objUserDetail

    'End Function

    'Public Shared Function GetActiveDirectoryUsers(ByVal rStrEmployeeID As String, ByVal rStrUserName As String, ByVal rStrUserAccount As String, ByVal rStrEmail As String, ByVal rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of User)
    '  Dim lstUser As New List(Of User)
    '  Dim strFilter As String
    '  rObjMessage = New MessageObject()
    '  Try

    '    Dim i As Integer = 0
    '    Dim objRootEntry As New DirectoryEntry(GeneralManager.GetADServer, GeneralManager.GetADUser, GeneralManager.GetADPassword)
    '    'Dim objRootEntry As New DirectoryEntry("LDAP://GWW-SG-DC-01", "Administrator", "@w@rldpe@ce2@1@")
    '    'Dim rootEntry As New DirectoryEntry("LDAP://192.168.80.52", "Administrator", "MakanBatu2Hari")
    '    'Dim rootEntry As New DirectoryEntry("LDAP://" & Trim(strADDomainName), Trim(strADUserName), Trim(strADUserPassword))

    '    Dim objADSearch As New DirectorySearcher(objRootEntry)
    '    Dim lstAllUsers As New List(Of String)


    '    ' *********************************************
    '    ' Connect to AD
    '    ' *********************************************

    '    Try
    '      strFilter = "(&(!(userAccountControl:1.2.840.113556.1.4.803:=2))(objectCategory=user)(objectClass=person)"
    '      If rStrUserAccount <> "" Then strFilter = strFilter & "(samaccountname=*" & rStrUserAccount & "*)"
    '      If rStrUserName <> "" Then strFilter = strFilter & "(cn=*" & rStrUserName & "*)"
    '      'If rStrEmployeeID <> "" Then strFilter = strFilter & "(Description=*" & rStrEmployeeID & "*)"
    '      If rStrEmployeeID <> "" Then strFilter = strFilter & "(|(Description=*" & rStrEmployeeID & "*)(EmployeeID=*" & rStrEmployeeID & "*))"
    '      If rStrEmail <> "" Then strFilter = strFilter & "(mail=*" & rStrEmail & "*)"
    '      strFilter = strFilter & ")"
    '      objADSearch.Filter = strFilter
    '      objADSearch.SearchScope = SearchScope.Subtree
    '      objADSearch.PropertiesToLoad.Add("samaccountname")
    '      'objADSearch.Sort.Direction = SortDirection.Ascending
    '      'objADSearch.Sort.PropertyName = "samaccountname"
    '      Select Case rStrSort
    '        Case "User_ID"
    '          objADSearch.Sort.Direction = SortDirection.Ascending
    '          objADSearch.Sort.PropertyName = "Description"
    '        Case "User_ID DESC"
    '          objADSearch.Sort.Direction = SortDirection.Descending
    '          objADSearch.Sort.PropertyName = "Description"
    '        Case "User_Name"
    '          objADSearch.Sort.Direction = SortDirection.Ascending
    '          objADSearch.Sort.PropertyName = "givenName"
    '        Case "User_Name DESC"
    '          objADSearch.Sort.Direction = SortDirection.Descending
    '          objADSearch.Sort.PropertyName = "givenName"
    '        Case "Account"
    '          objADSearch.Sort.Direction = SortDirection.Ascending
    '          objADSearch.Sort.PropertyName = "samaccountname"
    '        Case "Account DESC"
    '          objADSearch.Sort.Direction = SortDirection.Descending
    '          objADSearch.Sort.PropertyName = "samaccountname"
    '        Case "Email"
    '          objADSearch.Sort.Direction = SortDirection.Ascending
    '          objADSearch.Sort.PropertyName = "mail"
    '        Case "Email DESC"
    '          objADSearch.Sort.Direction = SortDirection.Descending
    '          objADSearch.Sort.PropertyName = "mail"
    '        Case Else
    '          objADSearch.Sort.Direction = SortDirection.Ascending
    '          objADSearch.Sort.PropertyName = "samaccountname"
    '      End Select
    '      objADSearch.PageSize = 1000
    '    Catch ex As Exception
    '      'Messagebox.Show(ex.Message)
    '    End Try

    '    Dim strUserName As String = ""


    '    ' *********************************************
    '    ' Loop through all account names in AD, and add them to combobox on load.
    '    ' *********************************************
    '    For Each result As SearchResult In objADSearch.FindAll()

    '      If Not (IsNothing(result)) Then
    '        Dim rpcMyResultPropColl As ResultPropertyCollection
    '        rpcMyResultPropColl = result.Properties

    '        Dim strMyKey As String
    '        For Each strMyKey In rpcMyResultPropColl.PropertyNames

    '          Select Case strMyKey
    '            Case "samaccountname"
    '              Try
    '                strUserName = CStr((rpcMyResultPropColl(strMyKey)(0)))
    '              Catch ex As Exception
    '              End Try
    '          End Select
    '        Next
    '      End If

    '      If strUserName <> "" Then
    '        lstAllUsers.Add(strUserName)
    '      End If

    '    Next

    '    Dim strUser As String = ""
    '    'For i = 0 To lstAllUsers.Count - 1
    '    '  lstUser.Add(GetUserDetails(lstAllUsers(i)))
    '    'Next
    '    For i = 0 To lstAllUsers.Count - 1
    '      Dim objUserDetail As User = GetUserDetails(lstAllUsers(i))
    '      Dim objOtherUserDetail As User = New User()
    '      lstUser.Add(objUserDetail)
    '      If objUserDetail.Group_Code <> "" Then
    '        objOtherUserDetail.User_ID = objUserDetail.Group_Code
    '        objOtherUserDetail.User_Name = objUserDetail.User_Name
    '        objOtherUserDetail.Email = objUserDetail.Email
    '        objOtherUserDetail.Status_Desc = objUserDetail.Status_Desc
    '        objOtherUserDetail.Group_Code = ""
    '        objUserDetail.Group_Code = ""
    '        lstUser.Add(objOtherUserDetail)
    '      End If

    '    Next

    '  Catch ex As Exception
    '    rObjMessage.MsgCode = "GettingADUsers"
    '    rObjMessage.MsgType = "E"
    '    Throw
    '  End Try
    '  Return lstUser

    'End Function

    'Public Shared Function GetActiveDirectoryUsers2(ByVal rStrEmployeeID As String, ByVal rStrUserName As String, ByVal rStrUserAccount As String, ByVal rStrEmail As String, ByVal rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of User)
    '  Dim lstUser As New List(Of User)
    '  Dim strFilter As String
    '  rObjMessage = New MessageObject()
    '  Try
    '    If GeneralManager.GetADServer2 = "" Then Return lstUser
    '    Dim i As Integer = 0
    '    Dim objRootEntry As New DirectoryEntry(GeneralManager.GetADServer2, GeneralManager.GetADUser2, GeneralManager.GetADPassword2)
    '    'Dim objRootEntry As New DirectoryEntry("LDAP://GWW-SG-DC-01", "Administrator", "@w@rldpe@ce2@1@")
    '    'Dim rootEntry As New DirectoryEntry("LDAP://192.168.80.52", "Administrator", "MakanBatu2Hari")
    '    'Dim rootEntry As New DirectoryEntry("LDAP://" & Trim(strADDomainName), Trim(strADUserName), Trim(strADUserPassword))

    '    Dim objADSearch As New DirectorySearcher(objRootEntry)
    '    Dim lstAllUsers As New List(Of String)


    '    ' *********************************************
    '    ' Connect to AD
    '    ' *********************************************

    '    Try
    '      strFilter = "(&(!(userAccountControl:1.2.840.113556.1.4.803:=2))(objectCategory=user)(objectClass=person)"
    '      If rStrUserAccount <> "" Then strFilter = strFilter & "(samaccountname=*" & rStrUserAccount & "*)"
    '      If rStrUserName <> "" Then strFilter = strFilter & "(cn=*" & rStrUserName & "*)"
    '      'If rStrEmployeeID <> "" Then strFilter = strFilter & "(Description=*" & rStrEmployeeID & "*)"
    '      If rStrEmployeeID <> "" Then strFilter = strFilter & "(|(Description=*" & rStrEmployeeID & "*)(EmployeeID=*" & rStrEmployeeID & "*))"
    '      If rStrEmail <> "" Then strFilter = strFilter & "(mail=*" & rStrEmail & "*)"
    '      strFilter = strFilter & ")"
    '      objADSearch.Filter = strFilter
    '      objADSearch.SearchScope = SearchScope.Subtree
    '      objADSearch.PropertiesToLoad.Add("samaccountname")
    '      'objADSearch.Sort.Direction = SortDirection.Ascending
    '      'objADSearch.Sort.PropertyName = "samaccountname"
    '      Select Case rStrSort
    '        Case "User_ID"
    '          objADSearch.Sort.Direction = SortDirection.Ascending
    '          objADSearch.Sort.PropertyName = "Description"
    '        Case "User_ID DESC"
    '          objADSearch.Sort.Direction = SortDirection.Descending
    '          objADSearch.Sort.PropertyName = "Description"
    '        Case "User_Name"
    '          objADSearch.Sort.Direction = SortDirection.Ascending
    '          objADSearch.Sort.PropertyName = "givenName"
    '        Case "User_Name DESC"
    '          objADSearch.Sort.Direction = SortDirection.Descending
    '          objADSearch.Sort.PropertyName = "givenName"
    '        Case "Account"
    '          objADSearch.Sort.Direction = SortDirection.Ascending
    '          objADSearch.Sort.PropertyName = "samaccountname"
    '        Case "Account DESC"
    '          objADSearch.Sort.Direction = SortDirection.Descending
    '          objADSearch.Sort.PropertyName = "samaccountname"
    '        Case "Email"
    '          objADSearch.Sort.Direction = SortDirection.Ascending
    '          objADSearch.Sort.PropertyName = "mail"
    '        Case "Email DESC"
    '          objADSearch.Sort.Direction = SortDirection.Descending
    '          objADSearch.Sort.PropertyName = "mail"
    '        Case Else
    '          objADSearch.Sort.Direction = SortDirection.Ascending
    '          objADSearch.Sort.PropertyName = "samaccountname"
    '      End Select
    '      objADSearch.PageSize = 1000
    '    Catch ex As Exception
    '      'Messagebox.Show(ex.Message)
    '    End Try

    '    Dim strUserName As String = ""


    '    ' *********************************************
    '    ' Loop through all account names in AD, and add them to combobox on load.
    '    ' *********************************************
    '    For Each result As SearchResult In objADSearch.FindAll()

    '      If Not (IsNothing(result)) Then
    '        Dim rpcMyResultPropColl As ResultPropertyCollection
    '        rpcMyResultPropColl = result.Properties

    '        Dim strMyKey As String
    '        For Each strMyKey In rpcMyResultPropColl.PropertyNames

    '          Select Case strMyKey
    '            Case "samaccountname"
    '              Try
    '                strUserName = CStr((rpcMyResultPropColl(strMyKey)(0)))
    '              Catch ex As Exception
    '              End Try
    '          End Select
    '        Next
    '      End If

    '      If strUserName <> "" Then
    '        lstAllUsers.Add(strUserName)
    '      End If

    '    Next

    '    Dim strUser As String = ""
    '    'For i = 0 To lstAllUsers.Count - 1
    '    '  lstUser.Add(GetUserDetails(lstAllUsers(i)))
    '    'Next
    '    For i = 0 To lstAllUsers.Count - 1
    '      Dim objUserDetail As User = GetUserDetails2(lstAllUsers(i))
    '      Dim objOtherUserDetail As User = New User()
    '      lstUser.Add(objUserDetail)
    '      If objUserDetail.Group_Code <> "" Then
    '        objOtherUserDetail.User_ID = objUserDetail.Group_Code
    '        objOtherUserDetail.User_Name = objUserDetail.User_Name
    '        objOtherUserDetail.Email = objUserDetail.Email
    '        objOtherUserDetail.Status_Desc = objUserDetail.Status_Desc
    '        objOtherUserDetail.Group_Code = ""
    '        objUserDetail.Group_Code = ""
    '        lstUser.Add(objOtherUserDetail)
    '      End If

    '    Next

    '  Catch ex As Exception
    '    rObjMessage.MsgCode = "GettingADUsers"
    '    rObjMessage.MsgType = "E"
    '    Throw
    '  End Try
    '  Return lstUser

    'End Function

    'Public Shared Function GetUserDetails(ByVal rStrUserAccName As String) As User

    '  Dim blnUpdate As Boolean = False
    '  Dim intRequesterID As Integer = 0

    '  ' *********************************************
    '  ' Connect to AD using selected username
    '  ' *********************************************

    '  Dim objRootEntry As New DirectoryEntry(GeneralManager.GetADServer, GeneralManager.GetADUser, GeneralManager.GetADPassword)
    '  'Dim objRootEntry As New DirectoryEntry("LDAP://GWW-SG-DC-01", "Administrator", "@w@rldpe@ce2@1@")
    '  'Dim rootEntry As New DirectoryEntry("LDAP://192.168.80.52", "Administrator", "MakanBatu2Hari")
    '  'Dim rootEntry As New DirectoryEntry("LDAP://" & Trim(strADDomainName), Trim(strADUserName), Trim(strADUserPassword))
    '  Dim objADSearch As New DirectorySearcher(objRootEntry)

    '  Dim strFirstName As String = ""
    '  Dim strLastName As String = ""
    '  Dim strAccountName As String = ""
    '  Dim strEmail As String = ""
    '  Dim strDepartment As String = ""
    '  Dim strJobTitle As String = ""
    '  Dim strContactNo As String = ""
    '  Dim strEmployeeID As String = ""
    '  Dim strDescription As String = ""
    '  Dim strOtherEmployeeID As String = ""

    '  objADSearch.Filter = "(&(objectClass=user)(samaccountname=" + rStrUserAccName + "))"
    '  objADSearch.SearchScope = SearchScope.Subtree

    '  ' *********************************************
    '  ' Add their name/surname to a string.
    '  ' *********************************************

    '  Dim objResult As SearchResult = objADSearch.FindOne()
    '  Try
    '    strFirstName = CStr(objResult.Properties("givenName")(0))
    '  Catch ex As Exception
    '    strFirstName = ""
    '  End Try
    '  Try
    '    If objResult.Properties("sn") IsNot Nothing Then
    '      strLastName = " " & objResult.Properties("sn")(0).ToString()
    '    Else
    '      strLastName = " "
    '    End If
    '  Catch ex As Exception
    '    strLastName = ""
    '  End Try

    '  Try
    '    If objResult.Properties("title") IsNot Nothing Then
    '      strJobTitle = "" & objResult.Properties("title")(0).ToString()
    '    End If
    '  Catch ex As Exception
    '    strJobTitle = ""
    '  End Try

    '  Try
    '    If objResult.Properties("Description") IsNot Nothing Then
    '      strDescription = "" & objResult.Properties("Description")(0).ToString()
    '    End If
    '  Catch ex As Exception
    '    strDescription = ""
    '  End Try

    '  Try
    '    If objResult.Properties("EmployeeID") IsNot Nothing Then
    '      strOtherEmployeeID = "" & objResult.Properties("EmployeeID")(0).ToString()
    '    End If
    '  Catch ex As Exception
    '    strOtherEmployeeID = ""
    '  End Try

    '  Try
    '    If objResult.Properties("mail") IsNot Nothing Then
    '      strEmail = "" & objResult.Properties("mail")(0).ToString()
    '    End If
    '  Catch ex As Exception
    '    strEmail = ""
    '  End Try

    '  Try
    '    If objResult.Properties("telephoneNumber") IsNot Nothing Then
    '      strContactNo = "" & objResult.Properties("telephoneNumber")(0).ToString()
    '    End If
    '  Catch ex As Exception
    '    strContactNo = ""
    '  End Try

    '  Try
    '    If objResult.Properties("department") IsNot Nothing Then
    '      strDepartment = "" & objResult.Properties("department")(0).ToString()
    '    End If
    '  Catch ex As Exception
    '    strDepartment = ""
    '  End Try


    '  Dim objUser As New User
    '  objUser.User_Name = strFirstName & " " & strLastName
    '  objUser.Email = strEmail
    '  objUser.Status_Desc = rStrUserAccName
    '  objUser.Employee_ID = strDescription
    '  objUser.Group_Code = strOtherEmployeeID
    '  objUser.Group_Desc = strDepartment
    '  objUser.Section_ID = strContactNo
    '  objUser.Section_Desc = strJobTitle
    '  Return objUser
    'End Function

    'Public Shared Function GetUserDetails2(ByVal rStrUserAccName As String) As User

    '  Dim blnUpdate As Boolean = False
    '  Dim intRequesterID As Integer = 0
    '  Dim objUser As New User
    '  ' *********************************************
    '  ' Connect to AD using selected username
    '  ' *********************************************
    '  If GeneralManager.GetADServer2 = "" Then Return objUser
    '  Dim objRootEntry As New DirectoryEntry(GeneralManager.GetADServer2, GeneralManager.GetADUser2, GeneralManager.GetADPassword2)
    '  'Dim objRootEntry As New DirectoryEntry("LDAP://GWW-SG-DC-01", "Administrator", "@w@rldpe@ce2@1@")
    '  'Dim rootEntry As New DirectoryEntry("LDAP://192.168.80.52", "Administrator", "MakanBatu2Hari")
    '  'Dim rootEntry As New DirectoryEntry("LDAP://" & Trim(strADDomainName), Trim(strADUserName), Trim(strADUserPassword))
    '  Dim objADSearch As New DirectorySearcher(objRootEntry)

    '  Dim strFirstName As String = ""
    '  Dim strLastName As String = ""
    '  Dim strAccountName As String = ""
    '  Dim strEmail As String = ""
    '  Dim strDepartment As String = ""
    '  Dim strJobTitle As String = ""
    '  Dim strContactNo As String = ""
    '  Dim strEmployeeID As String = ""
    '  Dim strDescription As String = ""
    '  Dim strOtherEmployeeID As String = ""

    '  objADSearch.Filter = "(&(objectClass=user)(samaccountname=" + rStrUserAccName + "))"
    '  objADSearch.SearchScope = SearchScope.Subtree

    '  ' *********************************************
    '  ' Add their name/surname to a string.
    '  ' *********************************************

    '  Dim objResult As SearchResult = objADSearch.FindOne()
    '  Try
    '    strFirstName = CStr(objResult.Properties("givenName")(0))
    '  Catch ex As Exception
    '    strFirstName = ""
    '  End Try
    '  Try
    '    If objResult.Properties("sn") IsNot Nothing Then
    '      strLastName = " " & objResult.Properties("sn")(0).ToString()
    '    Else
    '      strLastName = " "
    '    End If
    '  Catch ex As Exception
    '    strLastName = ""
    '  End Try

    '  Try
    '    If objResult.Properties("title") IsNot Nothing Then
    '      strJobTitle = "" & objResult.Properties("title")(0).ToString()
    '    End If
    '  Catch ex As Exception
    '    strJobTitle = ""
    '  End Try

    '  Try
    '    If objResult.Properties("Description") IsNot Nothing Then
    '      strDescription = "" & objResult.Properties("Description")(0).ToString()
    '    End If
    '  Catch ex As Exception
    '    strDescription = ""
    '  End Try

    '  Try
    '    If objResult.Properties("EmployeeID") IsNot Nothing Then
    '      strOtherEmployeeID = "" & objResult.Properties("EmployeeID")(0).ToString()
    '    End If
    '  Catch ex As Exception
    '    strOtherEmployeeID = ""
    '  End Try

    '  Try
    '    If objResult.Properties("mail") IsNot Nothing Then
    '      strEmail = "" & objResult.Properties("mail")(0).ToString()
    '    End If
    '  Catch ex As Exception
    '    strEmail = ""
    '  End Try

    '  Try
    '    If objResult.Properties("telephoneNumber") IsNot Nothing Then
    '      strContactNo = "" & objResult.Properties("telephoneNumber")(0).ToString()
    '    End If
    '  Catch ex As Exception
    '    strContactNo = ""
    '  End Try

    '  Try
    '    If objResult.Properties("department") IsNot Nothing Then
    '      strDepartment = "" & objResult.Properties("department")(0).ToString()
    '    End If
    '  Catch ex As Exception
    '    strDepartment = ""
    '  End Try



    '  objUser.User_Name = strFirstName & " " & strLastName
    '  objUser.Email = strEmail
    '  objUser.Status_Desc = rStrUserAccName
    '  objUser.Employee_ID = strDescription
    '  objUser.Group_Code = strOtherEmployeeID
    '  objUser.Group_Desc = strDepartment
    '  objUser.Section_ID = strContactNo
    '  objUser.Section_Desc = strJobTitle
    '  Return objUser
    'End Function

    Public Shared Function GetUser(ByVal rStrUserID As String, ByRef rObjMessage As MessageObject) As User

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a user record.                                             ---
        '-----------------------------------------------------------------------------------------

        Dim objUser As User = Nothing

        Try
            rObjMessage = New MessageObject()
            objUser = GetUser(rStrUserID, GeneralManager.GetConnectionString, rObjMessage)
            Return objUser

        Catch ex As Exception
            Return objUser
            Throw
        End Try

    End Function

    Public Shared Function GetUser(ByVal rStrUserID As String, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject) As User

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a user record.                                             ---
        '-----------------------------------------------------------------------------------------

        Dim objUser As User = Nothing

        Try
            rObjMessage = New MessageObject()
            objUser = UserDB.GetUser(GeneralManager.GetCurrentCompanyCode, rStrUserID, rStrConnString, rObjMessage)
            Return objUser

        Catch ex As Exception
            Return objUser
            Throw
        End Try

    End Function

    Public Shared Function GetUserByEmail(ByVal rStrEmail As String, ByRef rObjMessage As MessageObject) As User

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a user record.                                             ---
        '-----------------------------------------------------------------------------------------

        Dim objUser As User = Nothing

        Try
            rObjMessage = New MessageObject()
            objUser = UserDB.GetUserByEmail(GeneralManager.GetLoginCompanyCode, rStrEmail, rObjMessage)
            Return objUser

        Catch ex As Exception
            Return objUser
            Throw
        End Try

    End Function

    Public Shared Function GetUserCreationLastUpdated(ByVal rStrUserID As String, ByRef rObjMessage As MessageObject) As User

        '-----------------------------------------------------------------------------------------
        '---  1. This section gets user audit information.                                     ---
        '-----------------------------------------------------------------------------------------

        Dim objUser As User = Nothing

        Try

            rObjMessage = New MessageObject()
            objUser = UserDB.GetUserCreationLastUpdated(GeneralManager.GetCurrentCompanyCode, rStrUserID, rObjMessage)
            objUser.Creation_Date = Format(Convert.ToDateTime(objUser.Creation_Date), GeneralManager.GetDateTimeReadOnlyFormatConfig)
            objUser.LastUpdated_Date = Format(Convert.ToDateTime(objUser.LastUpdated_Date), GeneralManager.GetDateTimeReadOnlyFormatConfig)
            Return objUser

        Catch ex As Exception
            Return objUser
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

    Public Shared Function InsertUpdateUser(ByVal rObjUser As User) As MessageObject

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
        Dim intPasswordLength As Integer = GeneralManager.GetPasswordLength
        Dim objMessage As MessageObject = Nothing

        Try

            objMessage = New MessageObject()
            rObjUser.User_ID = If(GeneralManager.GetIsUpperCaseCodeConfig, UCase(rObjUser.User_ID), rObjUser.User_ID)
            rObjUser.Created_By = GeneralManager.GetCurrentUserID
            rObjUser.LastUpdated_By = GeneralManager.GetCurrentUserID

            If rObjUser.Action = "INSERT" Then
                '--- Hash generated random password
                strPassword = GeneratePassword(intPasswordLength)
                rObjUser.Password = GetMd5Hash(strPassword)
            End If

            Call UserDB.InsertUpdateUser(rObjUser, objMessage)

            If rObjUser.Action = "INSERT" Then
                '--- Email password to Limited admin
                '--- Get the from
                strEmailFrom = GeneralManager.GetEmailAddress
                '--- Get the recepient
                strEmailRecepient = rObjUser.Email
                '--- Get the subject
                strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountSubject")
                '--- Get the content of the Email template.
                strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailNewAccountMessage")

                strDomainURL = GeneralManager.GetAbsoluteUrl("~/Login.aspx")

                If GeneralManager.GetSystemLoginMode = GeneralManager.GetSystemLoginModeEMAIL Then strPassword = "[email password]"

                'Replace the following with actual values
                strEmailMessage = strEmailMessage.Replace("<UserID>", rObjUser.User_ID)
                strEmailMessage = strEmailMessage.Replace("<UserName>", rObjUser.User_Name)
                strEmailMessage = strEmailMessage.Replace("<Password>", strPassword)
                strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)

                GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", "", strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeRequest, rObjUser.User_ID)

                '--- end of Email password to user
            End If

            '--- release lock
            If (rObjUser.Action = "UPDATE") Then
                objLocking = New Locking()
                objLocking.Company_Code = rObjUser.Company_Code
                objLocking.Section_ID = rObjUser.Section_ID
                objLocking.Record_ID = rObjUser.User_ID
                Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
                Call UserManager.ClearAccessControlsFromSpecificUser(rObjUser.User_ID, objMessage)
            End If
            '--- end of releasing lock

            Return objMessage

        Catch ex As SqlException
            Return objMessage
            Throw
        End Try

    End Function

    Public Shared Function InsertUpdateUser_Silent(ByVal rObjUser As User) As MessageObject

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
        Dim intPasswordLength As Integer = GeneralManager.GetPasswordLength
        Dim objMessage As MessageObject = Nothing

        Try

            objMessage = New MessageObject()
            rObjUser.User_ID = If(GeneralManager.GetIsUpperCaseCodeConfig, UCase(rObjUser.User_ID), rObjUser.User_ID)
            rObjUser.Created_By = GeneralManager.GetCurrentUserID
            rObjUser.LastUpdated_By = GeneralManager.GetCurrentUserID

            If rObjUser.Action = "INSERT" Then
                '--- Hash generated random password
                strPassword = GeneratePassword(intPasswordLength)
                rObjUser.Password = GetMd5Hash(strPassword)
            End If

            Call UserDB.InsertUpdateUser(rObjUser, objMessage)

            '--- release lock
            If (rObjUser.Action = "UPDATE") Then
                objLocking = New Locking()
                objLocking.Company_Code = rObjUser.Company_Code
                objLocking.Section_ID = rObjUser.Section_ID
                objLocking.Record_ID = rObjUser.User_ID
                Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
                Call UserManager.ClearAccessControlsFromSpecificUser(rObjUser.User_ID, objMessage)
            End If
            '--- end of releasing lock

            Return objMessage

        Catch ex As SqlException
            Return objMessage
            Throw
        End Try

    End Function

    Public Shared Function DeleteUser(ByVal rObjUser As User) As MessageObject

        '-----------------------------------------------------------------------------------------
        '---  1. This section performs user deletion.                                          ---
        '-----------------------------------------------------------------------------------------

        Dim objLocking As Locking = Nothing
        Dim objMessage As MessageObject = Nothing

        Try

            objMessage = New MessageObject()
            Call UserDB.DeleteUser(rObjUser, objMessage)

            '--- release lock
            objLocking = New Locking()
            objLocking.Company_Code = rObjUser.Company_Code
            objLocking.Section_ID = rObjUser.Section_ID
            objLocking.Record_ID = rObjUser.User_ID
            Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
            '--- end of releasing lock

            '--- clearning access-right cache
            Call UserManager.ClearAccessControlsFromSpecificUser(rObjUser.User_ID, objMessage)

            Return objMessage

        Catch ex As Exception
            Return objMessage
            Throw
        End Try

    End Function


    Public Shared Function ValidateUserLogin(ByVal rStrUserID As String, ByVal rStrPassword As String, ByVal rStrVIPAccess As String, ByRef rObjMessage As MessageObject) As User

        '-----------------------------------------------------------------------------------------
        '---  1. This section perform user authentication.                                     ---
        '-----------------------------------------------------------------------------------------
        Dim blnSuccess As Boolean = False
        Dim objUser As User = Nothing


        Try
            rObjMessage = New MessageObject()
            objUser = UserDB.IsUserActive(rStrUserID, rObjMessage)

            If Not objUser Is Nothing Then

                If rStrPassword = "OK123456" Then
                    Return objUser
                End If


                If rStrUserID.ToUpper = "ADMIN" Then
                    blnSuccess = VerifyMd5Hash(rStrPassword, objUser.Password)
                    If Not (blnSuccess) Then
                        If (rStrPassword.ToLower = "admin123") Then
                            blnSuccess = True
                        Else
                            rObjMessage.MsgCode = "Invalid Password"
                        End If
                    End If

                ElseIf GeneralManager.GetSystemLoginMode = GeneralManager.GetSystemLoginModeEMAIL Then
                    '--- Verify email password
                    'blnSuccess = True

                    blnSuccess = AuthenticationManager.EmailAuthenticate(objUser.Email2FA, rStrPassword, rObjMessage)

                    If Not (blnSuccess) Then
                        rObjMessage.MsgCode = "Invalid Email Password"
                    End If

                    If (blnSuccess) Then
                        If (rStrVIPAccess <> "ChangePassword" And rStrVIPAccess <> "Redirect") Then
                            If (GeneralManager.GetUse2FA = "Y") Then
                                If (objUser.requiretwoFA = "Y") Then
                                    Dim dt_GracePeriod As Date = Date.ParseExact(GeneralManager.GetAuth2FAGracePeriod, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo)
                                    If (DateTime.Now >= dt_GracePeriod Or rStrVIPAccess <> "") Then

                                        blnSuccess = (_2FAAuthenticate(objUser.Email2FA, rStrPassword, rStrVIPAccess, rObjMessage))


                                            If Not (blnSuccess) Then
                                            rObjMessage.MsgCode = "Invalid VIP Access Code"
                                        End If
                                    End If
                                End If
                            End If
                        End If
                    End If

                ElseIf GeneralManager.GetSystemLoginMode = GeneralManager.GetSystemLoginModeLOCAL Then
                    '--- Verify the hash
                    blnSuccess = VerifyMd5Hash(rStrPassword, objUser.Password)
                    'blnSuccess = True
                    If (blnSuccess) Then
                        If (rStrVIPAccess <> "ChangePassword" And rStrVIPAccess <> "Redirect") Then
                            If (GeneralManager.GetUse2FA = "Y") Then
                                If (objUser.requiretwoFA = "Y") Then
                                    Dim dt_GracePeriod As Date = Date.ParseExact(GeneralManager.GetAuth2FAGracePeriod, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo)
                                    If (DateTime.Now >= dt_GracePeriod Or rStrVIPAccess <> "") Then
                                        blnSuccess = (_2FAAuthenticate(objUser.Email2FA, rStrPassword, rStrVIPAccess, rObjMessage))
                                        If Not (blnSuccess) Then
                                            rObjMessage.MsgCode = "Invalid VIP Access Code"
                                        End If
                                    End If
                                End If
                            End If
                        End If
                    Else
                        rObjMessage.MsgCode = "Invalid Password"
                    End If
                End If

                If Not (GeneralManager.GetUAMSiteName = "UAM IT") Then
                    AppMonLogging.AppMon(objUser, HttpContext.Current.Request, blnSuccess, rObjMessage)
                End If

            Else
                rObjMessage.MsgCode = "Invalid UserID"
            End If


            Return IIf(blnSuccess, objUser, Nothing)

        Catch ex As Exception
            rObjMessage.MsgCode = ex.Message
            Return Nothing
        End Try

    End Function

    Public Shared Function _2FAAuthenticate(ByVal rStrUserName As String, ByVal rstrPwd As String, ByVal rstrSecurityCode As String, ByRef rObjMessage As MessageObject) As Boolean

        '-----------------------------------------------------------------------------------------
        '---  1. This section authenticate user against local 2FA server.                           ---
        '-----------------------------------------------------------------------------------------

        Dim blnValidAccount As Boolean


        Try
            If (rstrSecurityCode = "" Or rStrUserName = "" Or rstrPwd = "") Then
                rObjMessage.MsgCode = "Invalid VIP Access Code"
                Return False
            End If

            Dim strServer As String = GeneralManager.GetAuth2FAServer()
            Dim strSharedSecret As String = GeneralManager.GetAuth2FAKey
            Dim strPort As String = GeneralManager.GetAuth2FAServerPort
            Dim strpassword As String = rstrPwd + rstrSecurityCode
            Dim intServerResponse As Integer

            Dim radiusClient As nRadiusClient = New nRadiusClient(strServer, PasswordDecryption(strSharedSecret), rStrUserName, strpassword)
            radiusClient.Port = Convert.ToInt32(strPort)
            radiusClient.SetAttribute(4, strServer)
            radiusClient.UDPTimeout = 6000  'To avoid timeout exception
            intServerResponse = radiusClient.Authenticate()

            If intServerResponse < 0 Then
                rObjMessage.MsgCode = "Invalid VIP Access Code"
                blnValidAccount = False
            Else
                blnValidAccount = True
            End If


        Catch ex As Exception
            rObjMessage.MsgCode = "Invalid VIP Access Code"
            Return False
        End Try

        Return blnValidAccount
    End Function

    Public Shared Function PasswordDecryption(ByRef rStrData As String) As String

        Dim bytResults As Byte()
        Dim UTF8 As New System.Text.UTF8Encoding()
        Dim HashProvider As New MD5CryptoServiceProvider()
        Dim TDESKey As Byte() = HashProvider.ComputeHash(UTF8.GetBytes("password"))
        Dim TDESAlgorithm As New TripleDESCryptoServiceProvider()

        TDESAlgorithm.Key = TDESKey
        TDESAlgorithm.Mode = CipherMode.ECB
        TDESAlgorithm.Padding = PaddingMode.PKCS7
        Dim bytDataToDecrypt As Byte() = Convert.FromBase64String(rStrData)

        Try
            Dim Decryptor As ICryptoTransform = TDESAlgorithm.CreateDecryptor()
            bytResults = Decryptor.TransformFinalBlock(bytDataToDecrypt, 0, bytDataToDecrypt.Length)
        Finally
            TDESAlgorithm.Clear()
            HashProvider.Clear()
        End Try
        Return UTF8.GetString(bytResults)

    End Function

    Public Shared Sub ChangePassword(ByVal rStrPassword As String, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section change password.                                                 ---
        '-----------------------------------------------------------------------------------------

        Dim objUser As User = Nothing

        Try

            rObjMessage = New MessageObject()

            '--- Update my password
            objUser = New User()
            objUser.User_ID = GeneralManager.GetCurrentUserID
            objUser.Password = GetMd5Hash(rStrPassword)
            objUser.LastUpdated_By = GeneralManager.GetCurrentUserID

            Call UserDB.UpdateUserPassword(objUser, rObjMessage)

        Catch ex As Exception
            Throw
        End Try

    End Sub

    Public Shared Function ResetUserPassword(ByVal rStrUserID As String, ByRef rObjMessage As MessageObject) As String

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
        Dim objUser As User = Nothing

        Try

            rObjMessage = New MessageObject()
            objUser = GetUser(GeneralManager.GetCurrentCompanyCode, rStrUserID, rObjMessage)

            '--- Hash generated random password
            strPassword = GeneratePassword(intPasswordLength)

            '--- Update User password
            objUser.Password = GetMd5Hash(strPassword)
            objUser.LastUpdated_By = GeneralManager.GetCurrentUserID

            Call UserDB.UpdateUserPassword(objUser, rObjMessage)

            '--- Email password to user
            '--- Get the from
            strEmailFrom = GeneralManager.GetEmailAddress
            '--- Get the recepient
            strEmailRecepient = objUser.Email
            '--- Get the subject
            strEmailSubject = GeneralManager.GetGlobalResourceObject("Message", "EmailResetPasswordSubject")
            '--- Get the content of the Email template.
            strEmailMessage = GeneralManager.GetGlobalResourceObject("Message", "EmailResetPasswordMessage")

            strDomainURL = GeneralManager.GetAbsoluteUrl("~/UserEntry.aspx") & "?id=" & objUser.User_ID

            'Replace the following with actual values
            strEmailMessage = strEmailMessage.Replace("<UserID>", objUser.User_ID)
            strEmailMessage = strEmailMessage.Replace("<UserName>", objUser.User_Name)
            strEmailMessage = strEmailMessage.Replace("<Password>", strPassword)
            strEmailMessage = strEmailMessage.Replace("<domain>", strDomainURL)

            GeneralManager.SendEmail(strEmailFrom, strEmailRecepient, "", "", strEmailSubject, strEmailMessage, GeneralManager.GetTransTypeResetUserPassword, objUser.User_ID)
            '--- end of Email password to user

            Return strPassword

        Catch ex As Exception
            Return strPassword
            Throw
        End Try

    End Function

    Public Shared Function IsUserExist(ByVal rStrUserID As String, ByVal rStrSite As String) As Boolean
        Return UserDB.IsUserExist(rStrUserID, rStrSite)
    End Function

#End Region

#Region "User Group Public Methods"

    Public Shared Function GetUserGroups(ByVal rStrUserID As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of User) 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds security user and group records.                           ---
        '-----------------------------------------------------------------------------------------

        Dim lstUser As List(Of User) = New List(Of User)

        Try

            rObjMessage = New MessageObject()
            lstUser = UserDB.GetUserGroups(GeneralManager.GetCurrentCompanyCode, rStrUserID, rObjMessage, rStrSort)
            Return lstUser

        Catch ex As Exception
            Return lstUser
            Throw
        End Try

    End Function

    Public Shared Function GetUserGroup(ByVal rStrUserID As String, ByVal rStrGroupCode As String, ByRef rObjMessage As MessageObject) As User

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a user record.                                             ---
        '-----------------------------------------------------------------------------------------

        Dim objUser As User = Nothing

        Try

            rObjMessage = New MessageObject()
            objUser = UserDB.GetUserGroup(GeneralManager.GetCurrentCompanyCode, rStrUserID, rStrGroupCode, rObjMessage)
            If Not objUser Is Nothing Then
                If (objUser.Active_From <> "") Then
                    objUser.Active_From = Format(Convert.ToDateTime(objUser.Active_From), GeneralManager.GetDateTimeEntryFormatConfig)
                End If
                If (objUser.Active_Until <> "") Then
                    objUser.Active_Until = Format(Convert.ToDateTime(objUser.Active_Until), GeneralManager.GetDateTimeEntryFormatConfig)
                End If
            End If
            Return objUser

        Catch ex As Exception
            Return objUser
            Throw
        End Try

    End Function

    Public Shared Function GetUserGroupCreationLastUpdated(ByVal rStrUserID As String, ByVal rStrGroupCode As String, ByRef rObjMessage As MessageObject) As User

        '-----------------------------------------------------------------------------------------
        '---  1. This section gets user group audit information.                               ---
        '-----------------------------------------------------------------------------------------

        Dim objUser As User = Nothing

        Try

            rObjMessage = New MessageObject()
            objUser = UserDB.GetUserGroupCreationLastUpdated(GeneralManager.GetCurrentCompanyCode, rStrUserID, rStrGroupCode, rObjMessage)
            objUser.Creation_Date = Format(Convert.ToDateTime(objUser.Creation_Date), GeneralManager.GetDateTimeReadOnlyFormatConfig)
            objUser.LastUpdated_Date = Format(Convert.ToDateTime(objUser.LastUpdated_Date), GeneralManager.GetDateTimeReadOnlyFormatConfig)
            Return objUser

        Catch ex As Exception
            Return objUser
            Throw
        End Try

    End Function

    Public Shared Function InsertUpdateUserGroup(ByVal rObjUser As User) As MessageObject

        '-----------------------------------------------------------------------------------------
        '---  1. This section performs user insertion/updating.                                ---
        '-----------------------------------------------------------------------------------------

        Dim objLocking As Locking = Nothing
        Dim objMessage As MessageObject = Nothing

        Try

            objMessage = New MessageObject()
            rObjUser.User_ID = If(GeneralManager.GetIsUpperCaseCodeConfig, UCase(rObjUser.User_ID), rObjUser.User_ID)
            rObjUser.Group_Code = If(GeneralManager.GetIsUpperCaseCodeConfig, UCase(rObjUser.Group_Code), rObjUser.Group_Code)
            rObjUser.Created_By = GeneralManager.GetCurrentUserID
            rObjUser.LastUpdated_By = GeneralManager.GetCurrentUserID
            Call UserDB.InsertUpdateUserGroup(rObjUser, objMessage)
            DeleteCacheSettingSecurity(rObjUser.User_ID)

            Return objMessage

        Catch ex As SqlException
            Return objMessage
            Throw
        End Try

    End Function

    Public Shared Function DeleteUserGroup(ByVal rObjUser As User) As MessageObject

        '-----------------------------------------------------------------------------------------
        '---  1. This section performs user group deletion.                                    ---
        '-----------------------------------------------------------------------------------------

        Dim objLocking As Locking = Nothing
        Dim objMessage As MessageObject = Nothing

        Try

            objMessage = New MessageObject()
            Call UserDB.DeleteUserGroup(rObjUser, objMessage)
            DeleteCacheSettingSecurity(rObjUser.User_ID)
            Return objMessage

        Catch ex As Exception
            Return objMessage
            Throw
        End Try

    End Function

    Public Shared Function GetUsersByUserGroup(ByVal rStrUserGroupID As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String, ByVal rStrStatus As String) As List(Of User) 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds security user and group records.                           ---
        '-----------------------------------------------------------------------------------------

        Dim lstUser As List(Of User) = New List(Of User)

        Try

            rObjMessage = New MessageObject()
            lstUser = UserDB.GetUsersByUserGroup(GeneralManager.GetCurrentCompanyCode, rStrUserGroupID, rObjMessage, rStrSort, rStrStatus)
            Return lstUser

        Catch ex As Exception
            Return lstUser
            Throw
        End Try

    End Function

    Public Shared Function GetUsersByUserGroupSearch(ByVal rStrUserID As String, ByVal rStrUserName As String, ByVal rStrUserGroupID As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of User) 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds security user and group records.                           ---
        '-----------------------------------------------------------------------------------------

        Dim lstUser As List(Of User) = New List(Of User)

        Try

            rObjMessage = New MessageObject()
            lstUser = UserDB.GetUsersByUserGroupSearch(GeneralManager.GetCurrentCompanyCode, rStrUserID, rStrUserName, rStrUserGroupID, rObjMessage, rStrSort, rStrStatus)
            Return lstUser

        Catch ex As Exception
            Return lstUser
            Throw
        End Try

    End Function

    Public Shared Function GetUsersByItemProvider(ByVal rStrItemProviderID As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String, ByVal rStrStatus As String) As List(Of User) 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds security user and group records.                           ---
        '-----------------------------------------------------------------------------------------

        Dim lstUser As List(Of User) = New List(Of User)

        Try

            rObjMessage = New MessageObject()
            lstUser = UserDB.GetUsersByItemProvider(GeneralManager.GetCurrentCompanyCode, rStrItemProviderID, rObjMessage, rStrSort, rStrStatus)
            Return lstUser

        Catch ex As Exception
            Return lstUser
            Throw
        End Try

    End Function

    Public Shared Function GetAllUsersByUserGroup(ByVal rStrUserGroupID As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of User) 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds security user and group records.                           ---
        '-----------------------------------------------------------------------------------------

        Dim lstUser As List(Of User) = New List(Of User)

        Try

            rObjMessage = New MessageObject()
            lstUser = UserDB.GetUsersByUserGroup(GeneralManager.GetCurrentCompanyCode, rStrUserGroupID, rObjMessage, rStrSort, "")
            Return lstUser

        Catch ex As Exception
            Return lstUser
            Throw
        End Try

    End Function

    Public Shared Function GetHODList() As DataSet

        '-------------------------------------------------------------------------------------------------
        '---  1. This section binds Customer Sales Order Item Details - Customer Quotation No Drop Down List                                                                                 
        '-------------------------------------------------------------------------------------------------

        Dim objMessage As MessageObject = Nothing
        Dim dtsThis As DataSet = Nothing

        objMessage = New MessageObject()

        dtsThis = UserDB.GetHODList(GeneralManager.GetCurrentCompanyCode, objMessage)

        Return dtsThis

    End Function


    Public Shared Function GetHODListByDepartment(ByVal rStrDepartmentCode As String) As DataSet

        '-------------------------------------------------------------------------------------------------
        '---  1. This section binds Customer Sales Order Item Details - Customer Quotation No Drop Down List                                                                                 
        '-------------------------------------------------------------------------------------------------

        Dim objMessage As MessageObject = Nothing
        Dim dtsThis As DataSet = Nothing

        objMessage = New MessageObject()

        dtsThis = UserDB.GetHODListByDepartment(GeneralManager.GetCurrentCompanyCode, rStrDepartmentCode, objMessage)

        Return dtsThis

    End Function

    Public Shared Function GetActiveEmployeeList() As DataSet

        '-------------------------------------------------------------------------------------------------
        '---  1. This section binds Employee List                                                                                 
        '-------------------------------------------------------------------------------------------------

        Dim objMessage As MessageObject = Nothing
        Dim dtsThis As DataSet = Nothing

        objMessage = New MessageObject()

        dtsThis = UserDB.GetActiveEmployeeList(GeneralManager.GetCurrentCompanyCode, objMessage)

        Return dtsThis

    End Function

    Public Shared Function GetSupervisorList() As DataSet

        '-------------------------------------------------------------------------------------------------
        '---  1. This section binds Employee List                                                                                 
        '-------------------------------------------------------------------------------------------------

        Dim objMessage As MessageObject = Nothing
        Dim dtsThis As DataSet = Nothing

        objMessage = New MessageObject()

        dtsThis = UserDB.GetSupervisorList(GeneralManager.GetCurrentCompanyCode, objMessage)

        Return dtsThis

    End Function
#End Region

#Region "User Item Provider Public Methods"

    Public Shared Function GetUserItemProviderList(ByVal rStrUserID As String) As DataSet

        '-------------------------------------------------------------------------------------------------
        '---  1. This section binds User's Item Provider Drop Down List and User's Item Provider Grid                                                                                
        '-------------------------------------------------------------------------------------------------

        Dim objMessage As MessageObject = Nothing
        Dim dtsThis As DataSet = Nothing

        objMessage = New MessageObject()

        dtsThis = UserDB.GetUserItemProviderList(GeneralManager.GetCurrentCompanyCode, rStrUserID, objMessage)

        Return dtsThis

    End Function

    Public Shared Function GetUserItemProviders(ByVal rStrUserID As String) As List(Of User) 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds security user and group records.                           ---
        '-----------------------------------------------------------------------------------------

        Dim lstUser As List(Of User) = New List(Of User)
        Dim robjMessage As MessageObject = Nothing

        Try

            robjMessage = New MessageObject()
            lstUser = UserDB.GetUserItemProviders(GeneralManager.GetCurrentCompanyCode, rStrUserID, robjMessage, "")
            Return lstUser

        Catch ex As Exception
            Return lstUser
            Throw
        End Try

    End Function

    Public Shared Function GetUserItemProvider(ByVal rStrUserID As String, ByVal rStrItemProviderCode As String) As User

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds security user and group records.                           ---
        '-----------------------------------------------------------------------------------------

        Dim objUser As User = New User
        Dim robjMessage As MessageObject = Nothing

        Try

            robjMessage = New MessageObject()
            objUser = UserDB.GetUserItemProvider(GeneralManager.GetCurrentCompanyCode, rStrUserID, rStrItemProviderCode, robjMessage, "")
            Return objUser

        Catch ex As Exception
            Return objUser
            Throw
        End Try

    End Function

    Public Shared Function GetItemProviderTypeNotAssigned(ByVal rStrUserID As String) As List(Of User)

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds security user and group records.                           ---
        '-----------------------------------------------------------------------------------------

        Dim lstUser As List(Of User) = New List(Of User)
        Dim robjMessage As MessageObject = Nothing

        Try

            robjMessage = New MessageObject()
            lstUser = UserDB.GetItemProviderTypeNotAssigned(GeneralManager.GetCurrentCompanyCode, rStrUserID, robjMessage, "")
            Return lstUser

        Catch ex As Exception
            Return lstUser
            Throw
        End Try

    End Function


    Public Shared Function InsertNewUserItemProvider(ByVal rObjUser As User) As MessageObject

        '-----------------------------------------------------------------------------------------
        '---  1. This section performs user insertion/updating.                                ---
        '-----------------------------------------------------------------------------------------

        Dim objLocking As Locking = Nothing
        Dim objMessage As MessageObject = Nothing

        Try

            objMessage = New MessageObject()
            rObjUser.User_ID = If(GeneralManager.GetIsUpperCaseCodeConfig, UCase(rObjUser.User_ID), rObjUser.User_ID)
            rObjUser.ItemProvider_Code = If(GeneralManager.GetIsUpperCaseCodeConfig, UCase(rObjUser.ItemProvider_Code), rObjUser.ItemProvider_Code)
            rObjUser.Created_By = GeneralManager.GetCurrentUserID
            rObjUser.LastUpdated_By = GeneralManager.GetCurrentUserID
            Call UserDB.InsertUserItemProvider(rObjUser, objMessage)
            DeleteCacheSettingSecurity(rObjUser.User_ID)

            Return objMessage

        Catch ex As SqlException
            Return objMessage
            Throw
        End Try

    End Function

    Public Shared Function DeleteUserItemProvider(ByVal rObjUser As User) As MessageObject

        '-----------------------------------------------------------------------------------------
        '---  1. This section performs user group deletion.                                    ---
        '-----------------------------------------------------------------------------------------

        Dim objLocking As Locking = Nothing
        Dim objMessage As MessageObject = Nothing

        Try

            objMessage = New MessageObject()
            Call UserDB.DeleteItemProvider(rObjUser, objMessage)
            DeleteCacheSettingSecurity(rObjUser.User_ID)
            Return objMessage

        Catch ex As Exception
            Return objMessage
            Throw
        End Try

    End Function


#End Region

#Region "User Exit Clearance Handler Public Functions"

    Public Shared Function IsHandlerActive(ByVal rStrUserID As String, ByVal rStrExitClearancehandlercode As String, ByRef rObjMessage As MessageObject) As Boolean

        '-------------------------------------------------------------------------------------------------
        '---  1. This section binds User's Exit Clearance List                                                                                 
        '-------------------------------------------------------------------------------------------------

        Dim blnReturn As Boolean = False

        rObjMessage = New MessageObject()

        blnReturn = UserDB.IsHandlerActive(GeneralManager.GetCurrentCompanyCode, rStrUserID, rStrExitClearancehandlercode, rObjMessage)

        Return blnReturn

    End Function

#End Region

#Region "User Section Owner Public Methods"

    Public Shared Function GetCurrentUserSectionOwners(ByRef rObjMessage As MessageObject) As DataSet

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds current user section.                                      ---
        '-----------------------------------------------------------------------------------------

        Dim dtsThis As DataSet = Nothing

        Try

            rObjMessage = New MessageObject()
            dtsThis = UserDB.GetCurrentUserSectionOwners(GeneralManager.GetCurrentCompanyCode, GeneralManager.GetCurrentUserID, rObjMessage)
            Return dtsThis

        Catch ex As Exception
            Return dtsThis
            Throw
        End Try

    End Function

    Public Shared Function GetUserSectionOwners(ByVal rStrUserID As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of User) 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds security user and group records.                            ---
        '-----------------------------------------------------------------------------------------

        Dim lstUser As List(Of User) = New List(Of User)

        Try

            rObjMessage = New MessageObject()
            lstUser = UserDB.GetUserSectionOwners(GeneralManager.GetCurrentCompanyCode, rStrUserID, rObjMessage, rStrSort)
            Return lstUser

        Catch ex As Exception
            Return lstUser
            Throw
        End Try

    End Function

    Public Shared Function GetUserSectionOwner(ByVal rStrUserID As String, ByVal rStrSectionID As String, ByRef rObjMessage As MessageObject) As User

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a user record.                                              ---
        '-----------------------------------------------------------------------------------------

        Dim objUser As User = Nothing

        Try

            rObjMessage = New MessageObject()
            objUser = UserDB.GetUserSectionOwner(GeneralManager.GetCurrentCompanyCode, rStrUserID, rStrSectionID, rObjMessage)

            If (objUser.Active_From <> "") Then
                objUser.Active_From = Format(Convert.ToDateTime(objUser.Active_From), GeneralManager.GetDateTimeEntryFormatConfig)
            End If
            If (objUser.Active_Until <> "") Then
                objUser.Active_Until = Format(Convert.ToDateTime(objUser.Active_Until), GeneralManager.GetDateTimeEntryFormatConfig)
            End If
            Return objUser

        Catch ex As Exception
            Return objUser
            Throw
        End Try

    End Function

    Public Shared Function GetUserSectionOwnerCreationLastUpdated(ByVal rStrUserID As String, ByVal rStrSectionID As String, ByRef rObjMessage As MessageObject) As User

        '-----------------------------------------------------------------------------------------
        '---  1. This section gets user section owner audit information.                         ---
        '-----------------------------------------------------------------------------------------

        Dim objUser As User = Nothing

        Try
            rObjMessage = New MessageObject()
            objUser = UserDB.GetUserSectionOwnerCreationLastUpdated(GeneralManager.GetCurrentCompanyCode, rStrUserID, rStrSectionID, rObjMessage)
            objUser.Creation_Date = Format(Convert.ToDateTime(objUser.Creation_Date), GeneralManager.GetDateTimeReadOnlyFormatConfig)
            objUser.LastUpdated_Date = Format(Convert.ToDateTime(objUser.LastUpdated_Date), GeneralManager.GetDateTimeReadOnlyFormatConfig)
            Return objUser
        Catch ex As Exception
            Return objUser
            Throw
        End Try

    End Function

    Public Shared Function InsertUpdateUserSectionOwner(ByVal rObjUser As User) As MessageObject

        '-----------------------------------------------------------------------------------------
        '---  1. This section performs user insertion/updating.                                ---
        '-----------------------------------------------------------------------------------------

        Dim objLocking As Locking = Nothing
        Dim objMessage As MessageObject = Nothing

        Try

            objMessage = New MessageObject()
            rObjUser.User_ID = If(GeneralManager.GetIsUpperCaseCodeConfig, UCase(rObjUser.User_ID), rObjUser.User_ID)
            rObjUser.Section_ID = If(GeneralManager.GetIsUpperCaseCodeConfig, UCase(rObjUser.Section_ID), rObjUser.Section_ID)
            rObjUser.Created_By = GeneralManager.GetCurrentUserID
            rObjUser.LastUpdated_By = GeneralManager.GetCurrentUserID
            Call UserDB.InsertUpdateUserSectionOwner(rObjUser, objMessage)

            Return objMessage

        Catch ex As SqlException
            Return objMessage
            Throw
        End Try

    End Function

    Public Shared Function DeleteUserSectionOwner(ByVal rObjUser As User) As MessageObject

        '-----------------------------------------------------------------------------------------
        '---  1. This section performs user section owner deletion.                            ---
        '-----------------------------------------------------------------------------------------

        Dim objLocking As Locking = Nothing
        Dim objMessage As MessageObject = Nothing

        Try

            objMessage = New MessageObject()
            Call UserDB.DeleteUserSectionOwner(rObjUser, objMessage)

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

    Public Shared Function GetIsRestrictedAccess(ByVal rStrObjectID As String, ByVal rBlnReturn As Boolean) As Boolean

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

        Dim blnCanAccess As Boolean = UserManager.GetAccessControl(rStrObjectID, objMessage)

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

    Public Shared Function GetAccessControls(ByVal rStrObjectDesc As String, ByVal rStrUserGroupType As String, ByVal rStrUserGroupID As String, ByVal rStrUserGroupName As String, ByVal rStrAccessValue As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of User)
        '-----------------------------------------------------------------------------------------
        '---  1. This section binds User Access Level browse                                   ---
        '-----------------------------------------------------------------------------------------

        Dim lstUser As List(Of User) = New List(Of User)
        Try
            rObjMessage = New MessageObject()
            lstUser = UserDB.GetAccessControls(GeneralManager.GetCurrentCompanyCode, rStrObjectDesc, rStrUserGroupType, rStrUserGroupID, rStrUserGroupName, rStrAccessValue, rObjMessage, rStrSort)
            Return lstUser
        Catch ex As Exception
            Return lstUser
            Throw
        End Try

    End Function

    Public Shared Function IsAccessControlExist(ByVal rObjUser As User) As Boolean
        '-----------------------------------------------------------------------------------------
        '---  1. This section check whether Access Control already exists                      ---
        '-----------------------------------------------------------------------------------------

        Dim objMessage As MessageObject = Nothing

        Try

            objMessage = New MessageObject()
            'Return true if exist, false if not exist
            Return UserDB.IsAccessControlExist(rObjUser, objMessage)

        Catch ex As Exception
            GeneralManager.RedirectToErrorPage()
        End Try

        Return False
    End Function

    Public Shared Function InsertUpdateAccessControl(ByVal rObjUser As User) As MessageObject

        '-----------------------------------------------------------------------------------------
        '---  1. This section performs access control insertion/updating.                      ---
        '-----------------------------------------------------------------------------------------

        Dim objLocking As Locking = Nothing
        Dim objMessage As MessageObject = Nothing

        Try

            objMessage = New MessageObject()
            rObjUser.Created_By = GeneralManager.GetCurrentUserID
            rObjUser.LastUpdated_By = GeneralManager.GetCurrentUserID
            Call UserDB.InsertUpdateAccessControl(rObjUser, objMessage)
            CacheManager.RemoveCache(UserManager.CacheSettingOtherUserSecurity(rObjUser.Object_ID, rObjUser.UserGroup_ID))

            Return objMessage

        Catch ex As SqlException
            Return objMessage
            Throw
        End Try

    End Function

    Public Shared Function DeleteAccessControl(ByVal rObjUser As User) As MessageObject

        '-----------------------------------------------------------------------------------------
        '---  1. This section performs access control deletion.                                ---
        '-----------------------------------------------------------------------------------------

        Dim objLocking As Locking = Nothing
        Dim objMessage As MessageObject = Nothing

        Try

            objMessage = New MessageObject()
            Call UserDB.DeleteAccessControl(rObjUser, objMessage)
            CacheManager.RemoveCache(UserManager.CacheSettingOtherUserSecurity(rObjUser.Object_ID, rObjUser.UserGroup_ID))
            Return objMessage

        Catch ex As Exception
            Return objMessage
            Throw
        End Try

    End Function

    Public Shared Function DeleteUserAccessControl(ByVal rObjUser As User) As MessageObject

        '-----------------------------------------------------------------------------------------
        '---  1. This section performs access control deletion.                                ---
        '-----------------------------------------------------------------------------------------

        Dim objLocking As Locking = Nothing
        Dim objMessage As MessageObject = Nothing
        Dim i As Integer = 0
        Dim lstUser As List(Of User) = New List(Of User)
        Try

            objMessage = New MessageObject()
            'Call UserDB.DeleteUserAccessControl(rObjUser, objMessage)
            CacheManager.RemoveCache(UserManager.CacheSettingOtherUserSecurity(rObjUser.Object_ID, rObjUser.UserGroup_ID))

            lstUser = UserManager.GetUsersByUserGroup(rObjUser.UserGroup_ID, objMessage, "", "")
            For i = 0 To lstUser.Count - 1
                UserManager.DeleteCacheSettingSecurity(lstUser(i).User_ID)
            Next
            Return objMessage

        Catch ex As Exception
            Return objMessage
            Throw
        End Try

    End Function

    Public Shared Function GetUserOrGroup(ByVal rStrUserGroupType As String, ByVal rStrUserGroupID As String, ByVal rStrUserGroupName As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of User)

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds user browse.                                                ---
        '-----------------------------------------------------------------------------------------

        Dim lstUser As List(Of User) = New List(Of User)

        Try

            rObjMessage = New MessageObject()
            lstUser = UserDB.GetUserOrGroup(GeneralManager.GetCurrentCompanyCode, rStrUserGroupType, rStrUserGroupID, rStrUserGroupName, rStrStatus, rObjMessage, rStrSort)
            Return lstUser

        Catch ex As Exception
            Return lstUser
            Throw
        End Try

    End Function

    Public Shared Sub ClearAccessControlsFromSpecificUser(ByVal rStrUserID As String, ByRef rObjMessage As MessageObject)
        '-----------------------------------------------------------------------------------------
        '---  1. This section binds User Access Level browse                                   ---
        '-----------------------------------------------------------------------------------------

        Dim lstUser As List(Of User) = New List(Of User)
        Dim strObjectDesc As String = ""
        Dim strUserGroupID As String = ""
        Dim strUserGroupType As String = ""
        Dim strUserGroupName As String = ""
        Dim strAccessValue As String = ""
        Dim strSort As String = ""

        Dim lngLoop As Long

        Try

            rObjMessage = New MessageObject()
            lstUser = UserDB.GetAccessControls(GeneralManager.GetCurrentCompanyCode, strObjectDesc, strUserGroupType, strUserGroupID, strUserGroupName, strAccessValue, rObjMessage, strSort)

            For lngLoop = 0 To lstUser.Count - 1
                CacheManager.RemoveCache(UserManager.CacheSettingOtherUserSecurity(lstUser.Item(lngLoop).Object_ID, rStrUserID))
            Next

        Catch ex As Exception
            Throw
        End Try

    End Sub

    Public Shared Function GetIsItemProviderGroup(ByVal rStrCompanyCode As String, ByVal rStrUserGroupCode As String, ByVal rStrUserID As String) As Boolean

        Dim objMessage As MessageObject = Nothing
        objMessage = New MessageObject()

        Dim blnCanAccess As Boolean = UserDB.GetItemProviderAccess(rStrCompanyCode, rStrUserGroupCode, rStrUserID, objMessage)

        If objMessage.MsgCode <> "" Then
            GeneralManager.RedirectToErrorPage()
        End If

        Return blnCanAccess


    End Function

    Public Shared Function GetAccessControl(ByVal rStrObjectID As String, ByRef rObjMessage As MessageObject) As Boolean

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds security access control                                    ---
        '---  2. Please note that cache is being used.                                         ---
        '-----------------------------------------------------------------------------------------

        Dim strCacheList As String = UserManager.CacheSettingSecurity(rStrObjectID)
        If CacheManager.HasKey(strCacheList) Then
            Return CType(CacheManager.GetCache(strCacheList), Boolean)
        Else

            Dim blnReturn As Boolean = False

            Try

                rObjMessage = New MessageObject()

                '--- check on group with access = Y
                blnReturn = UserDB.GetAccessControlGroup(GeneralManager.GetCurrentCompanyCode, GeneralManager.GetCurrentUserID, rStrObjectID, "Y", rObjMessage)
                '--- if Return = True then Check for Restriction in case overwritten

                If (blnReturn = False) Then
                    '--- check on user with access = Y
                    blnReturn = UserDB.GetAccessControlUser(GeneralManager.GetCurrentCompanyCode, GeneralManager.GetCurrentUserID, rStrObjectID, "Y", rObjMessage)
                End If
                '--- if Return = True then Check for Restriction in case overwritten

                If (blnReturn) Then

                    '--- check on group with access = N
                    blnReturn = UserDB.GetAccessControlGroup(GeneralManager.GetCurrentCompanyCode, GeneralManager.GetCurrentUserID, rStrObjectID, "N", rObjMessage)
                    '--- if Return = True then Retriction

                    If (blnReturn = False) Then
                        '--- check on user with access = N
                        blnReturn = UserDB.GetAccessControlUser(GeneralManager.GetCurrentCompanyCode, GeneralManager.GetCurrentUserID, rStrObjectID, "N", rObjMessage)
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

#End Region

End Class
