Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic

Public Class SystemAccessDB

#Region "Private Functions"

  Private Shared Function GetServerTableSortBy(ByVal rStrSort As String) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section sets sorting setting for Server List.                             ---
    '-----------------------------------------------------------------------------------------

    Select Case LCase(rStrSort)
      Case "system_description"
        Return "a.System_Description"
      Case "system_description desc"
        Return "a.System_Description Desc"
      Case "system_companyname"
        Return "a.System_CompanyName"
      Case "system_companyname desc"
        Return "a.System_CompanyName Desc"
      Case "system_owner"
        Return "a.System_Owner"
      Case "system_owner desc"
        Return "a.System_Owner Desc"
      Case "conn_servername"
        Return "a.Conn_ServerName"
      Case "conn_servername desc"
        Return "a.Conn_ServerName Desc"
      Case "conn_databasename"
        Return "a.Conn_DatabaseName"
      Case "conn_databasename desc"
        Return "a.Conn_DatabaseName Desc"
      Case "conn_userid"
        Return "a.Conn_UserId"
      Case "conn_userid desc"
        Return "a.Conn_UserId Desc"
      Case "conn_password"
        Return "a.Conn_Password"
      Case "conn_password desc"
        Return "a.Conn_Password Desc"
      Case "access_tablename"
        Return "a.Access_TableName"
      Case "access_tablename desc"
        Return "a.Access_TableName Desc"
      Case "access_useridfield"
        Return "a.Access_UserIdField"
      Case "access_useridfield desc"
        Return "a.Access_UserIdField Desc"
      Case "access_statusfield"
        Return "a.Access_StatusField"
      Case "access_statusfield desc"
        Return "a.Access_StatusField Desc"
      Case "access_statusinactivevalue"
        Return "a.Access_StatusInactiveValue"
      Case "access_statusinactivevalue desc"
        Return "a.Access_StatusInactiveValue Desc"
      Case "status_description"
        Return "b.Status_Description"
      Case "status_description desc"
        Return "b.Status_Description Desc"
      Case "navigate_url"
        Return "a.Navigate_Url"
      Case "navigate_url desc"
        Return "a.Navigate_Url Desc"
      Case "approval_condition"
        Return "e.Description"
      Case "approval_condition desc"
        Return "e.Description Desc"
      Case "approver1"
        Return "a.Approver1_By"
      Case "approver1 desc"
        Return "a.Approver1_By Desc"
      Case "approver2"
        Return "a.Approver2_By"
      Case "approver2 desc"
        Return "a.Approver2_By Desc"
      Case "userid_format"
        Return "f.Description"
      Case "userid_format desc"
        Return "f.Description Desc"
      Case Else
        Return "a.System_Description"
    End Select

  End Function

  Private Shared Function GetHistoryTableSortBy(ByVal rStrSort As String) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section sets sorting setting for History List.                            ---
    '-----------------------------------------------------------------------------------------

    Select Case LCase(rStrSort)
      Case "system_description"
        Return "c.System_Description"
      Case "system_description desc"
        Return "c.System_Description Desc"
      Case "system_companyname"
        Return "c.System_CompanyName"
      Case "system_companyname desc"
        Return "c.System_CompanyName Desc"
      Case "request_type_desc"
        Return "d.Description"
      Case "request_type_desc desc"
        Return "d.Description Desc"
      Case "status"
        Return "a.Status"
      Case "status desc"
        Return "a.Status Desc"
      Case "approver1_byname"
        Return "e.User_Name"
      Case "approver1_byname desc"
        Return "e.User_Name Desc"
      Case "approver2_byname"
        Return "f.User_Name"
      Case "approver2_byname desc"
        Return "f.User_Name Desc"
      Case "request_id desc"
        Return "a.Request_ID Desc"
      Case "requested_effective_date"
        Return "a.Effective_Date"
      Case "requested_effective_date desc"
        Return "a.Effective_Date Desc"
      Case "created_byname"
        Return "b.User_Name"
      Case "created_byname desc"
        Return "b.User_Name Desc"
      Case "creation_date"
        Return "a.Creation_Date"
      Case "creation_date desc"
        Return "a.Creation_Date Desc"
      Case Else
        Return "c.System_Description"
    End Select

  End Function

  Private Shared Function GetSystemAccessTableSortBy(ByVal rStrSort As String) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section sets sorting setting for System Access List.                       ---
    '-----------------------------------------------------------------------------------------

    Select Case LCase(rStrSort)
      Case "system_description"
        Return "a.System_Description"
      Case "system_description desc"
        Return "a.System_Description Desc"
      Case "system_companyname"
        Return "a.System_CompanyName"
      Case "system_companyname desc"
        Return "a.System_CompanyName Desc"
      Case Else
        Return "a.System_Description"
    End Select

  End Function

  Private Shared Function GetSystemDeptTableSortBy(ByVal rStrSort As String) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section sets sorting setting.                                             ---
    '-----------------------------------------------------------------------------------------

    Select Case rStrSort
      Case "OrgStruct_Description"
        Return "b.Short_Name"
      Case "OrgStruct_Description DESC"
        Return "b.Short_Name Desc"
      Case "Department_Description"
        Return "c.Dept_Description"
      Case "Department_Description DESC"
        Return "c.Dept_Description Desc"
      Case Else 'Description
        Return "b.Short_Name, c.Dept_Description"
    End Select

  End Function

#End Region

#Region "Public Functions (Server)"

  Public Shared Function GetServers(ByVal rStrCompanyCode As String, ByVal rStrSystemDescription As String, ByVal rStrConnDatabaseName As String, ByVal rStrConnServerName As String, ByVal rStrStatus As String, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String, Optional ByVal rStrApprover1_By As String = "") As List(Of SystemAccess) 'ok

    '-----------------------------------------------------------------------------------------
    '---  1. This section bind servers records.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim objSystemAccess As SystemAccess
    Dim objUser As User
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim lstSystemAccess As List(Of SystemAccess) = New List(Of SystemAccess)
    Dim strSQL As String = ""
    Dim i As Integer = 0

    conSQL = New SqlConnection(rStrConnString)
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "SELECT a.Company_Code, a.System_Code, a.System_Description, a.System_CompanyName, a.System_Owner, a.Template_URL, "
      strSQL = strSQL & "       a.Conn_ServerName, a.Conn_DatabaseName, a.Conn_UserID, a.Conn_Password, "
      strSQL = strSQL & "       a.Access_TableName, a.Access_UserIDField, a.Access_StatusField, a.Access_StatusInactiveValue, "
      strSQL = strSQL & "       a.Navigate_Url, a.UserID_Format, f.Description as UserID_Format_Desc, a.Remark, a.Status, b.Description as Status_Description, "
      strSQL = strSQL & "       a.Password_Type, g.Description as Password_Type_Desc, g.Generate_Password, "
      strSQL = strSQL & "       a.Approver1_By, a.Approver2_By, a.ApprovalCondition_Code, e.Description as ApprovalCondition_Description, "
      strSQL = strSQL & "       a.Created_By ,c.User_Name as Created_ByName, a.Creation_Date, a.LastUpdated_By, "
      strSQL = strSQL & "       d.User_Name as LastUpdated_ByName, a.LastUpdated_Date "
      strSQL = strSQL & "From   Master_System as a "
      strSQL = strSQL & "         left join SYS_MasterStatus b on b.Code = a.Status and a.Company_Code = b.Company_Code and b.Culture_Code = @culture_code "
      strSQL = strSQL & "         left join User_Head c on c.user_ID = a.Created_By and c.Company_Code = a.Company_Code "
      strSQL = strSQL & "         left join User_Head d on d.user_ID = a.LastUpdated_By and d.Company_Code = a.Company_Code "
      strSQL = strSQL & "         left join SYS_ApprovalCondition e ON e.Code = a.ApprovalCondition_Code and e.Company_Code = a.Company_Code and e.Culture_Code = @culture_code "
      strSQL = strSQL & "         left join SYS_UserIDFormat f ON f.Code = a.UserID_Format and f.Company_Code = a.Company_Code and f.Culture_Code = @culture_code "
      strSQL = strSQL & "         left join SYS_PasswordType g ON g.Code = a.Password_Type and g.Company_Code = a.Company_Code and g.Culture_Code = @culture_code "
      strSQL = strSQL & "Where  (a.System_Description   like @system_description) and "
      strSQL = strSQL & "       (a.Conn_DatabaseName like @conn_databasename) and "
      strSQL = strSQL & "       (a.Conn_ServerName like @conn_servername) and "
      strSQL = strSQL & "       (a.Status = @status or @status is null) and "
      strSQL = strSQL & "       (a.Approver1_By = @Approver1_By or @Approver1_By is null) and "
      strSQL = strSQL & "       (a.Company_Code = @company_code) "
      strSQL = strSQL & "Order  By " & SystemAccessDB.GetServerTableSortBy(rStrSort) & " "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      If rStrSystemDescription Is Nothing Then rStrSystemDescription = ""
      sqlCmd.Parameters.AddWithValue("@system_description", "%" & rStrSystemDescription.Trim & "%")
      If rStrConnDatabaseName Is Nothing Then rStrConnDatabaseName = ""
      sqlCmd.Parameters.AddWithValue("@conn_databasename", "%" & rStrConnDatabaseName.Trim & "%")
      If rStrConnServerName Is Nothing Then rStrConnServerName = ""
      sqlCmd.Parameters.AddWithValue("@conn_servername", "%" & rStrConnServerName.Trim & "%")
      sqlCmd.Parameters.AddWithValue("@status", IIf(rStrStatus = "", DBNull.Value, rStrStatus))
      sqlCmd.Parameters.AddWithValue("@Approver1_By", IIf(rStrApprover1_By = "", DBNull.Value, rStrApprover1_By))
      sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objSystemAccess = New SystemAccess()
        objSystemAccess.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
        objSystemAccess.System_Code = sqlReader.GetString(sqlReader.GetOrdinal("System_Code"))
        objSystemAccess.System_Description = sqlReader.GetString(sqlReader.GetOrdinal("System_Description"))
        objSystemAccess.System_CompanyName = sqlReader.GetString(sqlReader.GetOrdinal("System_CompanyName"))

        objSystemAccess.Conn_ServerName = sqlReader.GetString(sqlReader.GetOrdinal("Conn_ServerName"))
        objSystemAccess.Conn_DatabaseName = sqlReader.GetString(sqlReader.GetOrdinal("Conn_DatabaseName"))
        objSystemAccess.Conn_UserId = sqlReader.GetString(sqlReader.GetOrdinal("Conn_UserID"))
        objSystemAccess.Conn_Password = SystemAccessManager.GetPasswordDecryption(sqlReader.GetString(sqlReader.GetOrdinal("Conn_Password")), "SAM@ICOF.")

        objSystemAccess.Access_TableName = sqlReader.GetString(sqlReader.GetOrdinal("Access_TableName"))
        objSystemAccess.Access_UserIDField = sqlReader.GetString(sqlReader.GetOrdinal("Access_UserIDField"))
        objSystemAccess.Access_StatusField = sqlReader.GetString(sqlReader.GetOrdinal("Access_StatusField"))
        objSystemAccess.Access_StatusInactiveValue = sqlReader.GetString(sqlReader.GetOrdinal("Access_StatusInactiveValue"))

        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Remark")).Equals(DBNull.Value)) Then
          objSystemAccess.Remark = sqlReader.GetString(sqlReader.GetOrdinal("Remark"))
        End If

        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("System_Owner")).Equals(DBNull.Value)) Then
          objSystemAccess.System_Owner = sqlReader.GetString(sqlReader.GetOrdinal("System_Owner"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Template_URL")).Equals(DBNull.Value)) Then
          objSystemAccess.Template_URL = sqlReader.GetString(sqlReader.GetOrdinal("Template_URL"))
        End If

        objSystemAccess.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))

        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Status_Description")).Equals(DBNull.Value)) Then
          objSystemAccess.Status_Description = sqlReader.GetString(sqlReader.GetOrdinal("Status_Description"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Navigate_Url")).Equals(DBNull.Value)) Then
          objSystemAccess.Navigate_Url = sqlReader.GetString(sqlReader.GetOrdinal("Navigate_Url"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("UserID_Format")).Equals(DBNull.Value)) Then
          objSystemAccess.UserID_Format = sqlReader.GetString(sqlReader.GetOrdinal("UserID_Format"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("UserID_Format_Desc")).Equals(DBNull.Value)) Then
          objSystemAccess.UserID_Format_Desc = sqlReader.GetString(sqlReader.GetOrdinal("UserID_Format_Desc"))
        Else
          objSystemAccess.UserID_Format_Desc = sqlReader.GetString(sqlReader.GetOrdinal("UserID_Format"))
        End If

        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Password_Type")).Equals(DBNull.Value)) Then
          objSystemAccess.Password_Type = sqlReader.GetString(sqlReader.GetOrdinal("Password_Type"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Password_Type_Desc")).Equals(DBNull.Value)) Then
          objSystemAccess.Password_Type_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Password_Type_Desc"))
        Else
          objSystemAccess.Password_Type_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Password_Type"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Generate_Password")).Equals(DBNull.Value)) Then
          objSystemAccess.Password_Generate = sqlReader.GetString(sqlReader.GetOrdinal("Generate_Password"))
        End If

        objSystemAccess.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Created_ByName")).Equals(DBNull.Value)) Then
          objSystemAccess.Created_ByName = sqlReader.GetString(sqlReader.GetOrdinal("Created_ByName"))
        Else
          objSystemAccess.Created_ByName = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
        End If

        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Creation_Date")).Equals(DBNull.Value)) Then
          objSystemAccess.Creation_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date")), GeneralManager.GetDateTimeReadOnlyFormatConfig)
        End If
        objSystemAccess.LastUpdated_By = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("LastUpdated_ByName")).Equals(DBNull.Value)) Then
          objSystemAccess.LastUpdated_ByName = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_ByName"))
        Else
          objSystemAccess.LastUpdated_ByName = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("LastUpdated_Date")).Equals(DBNull.Value)) Then
          objSystemAccess.LastUpdated_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("LastUpdated_Date")), GeneralManager.GetDateTimeReadOnlyFormatConfig)
        End If
        If (sqlReader.GetValue(sqlReader.GetOrdinal("ApprovalCondition_Code")).Equals(DBNull.Value)) Then
          objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval
        Else
          objSystemAccess.ApprovalCondition_Code = sqlReader.GetString(sqlReader.GetOrdinal("ApprovalCondition_Code"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ApprovalCondition_Description")).Equals(DBNull.Value)) Then
          objSystemAccess.ApprovalCondition_Description = sqlReader.GetString(sqlReader.GetOrdinal("ApprovalCondition_Description"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver1_By")).Equals(DBNull.Value)) Then
          objSystemAccess.Approver1_By = sqlReader.GetString(sqlReader.GetOrdinal("Approver1_By"))
          objUser = UserManager.GetUser(objSystemAccess.Approver1_By, rObjMessage)
          If objUser IsNot Nothing Then
            objSystemAccess.Approver1_ByName = objUser.User_Name
          End If
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver2_By")).Equals(DBNull.Value)) Then
          objSystemAccess.Approver2_By = sqlReader.GetString(sqlReader.GetOrdinal("Approver2_By"))
          objUser = UserManager.GetUser(objSystemAccess.Approver2_By, rObjMessage)
          If objUser IsNot Nothing Then
            objSystemAccess.Approver2_ByName = objUser.User_Name
          End If
        End If

        lstSystemAccess.Add(objSystemAccess)
      End While
      sqlReader.Close()

      'For i = 0 To lstSystemAccess.Count - 1
      '  objSystemAccess = lstSystemAccess.Item(i)
      '  objSystemAccess.Conn_Status = TestDatabaseConnection(objSystemAccess)
      'Next

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingServers"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return lstSystemAccess

  End Function

  Public Shared Function GetServerList(ByVal rStrCompanyCode As String, ByRef rObjMessage As MessageObject) As DataSet
    '-----------------------------------------------------------------------------------------
    '---  1. This section binds user records.                                      ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim dtsThis As DataSet = New DataSet
    Dim sqlAdapter As SqlDataAdapter
    Dim strSQL As String = ""

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL


      '------------------------------------------------------------------------------------------------
      strSQL = ""

      strSQL = strSQL & " select  distinct System_Code as Code,  System_Description as Description from Master_System as b  "
      strSQL = strSQL & " Where   (b.Company_Code = @company_code) and "
      strSQL = strSQL & "         (b.Status = @status or @status is null) "
      strSQL = strSQL & " Order   By System_Description "

      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@status", GeneralManager.GetStatusActive)
      sqlAdapter = New SqlDataAdapter(sqlCmd)
      sqlAdapter.Fill(dtsThis)

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingServerList"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return dtsThis

  End Function

  Public Shared ReadOnly Property GetServerConnectionString(ByVal rStrDBServer As String, ByVal rStrDBDatabase As String, ByVal rStrDBUserID As String, ByVal rStrDBPassword As String) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns Connection String.                                        ---
    '-----------------------------------------------------------------------------------------

    Get
      Dim strConnection As String = ""
      strConnection = strConnection & "Server   = " & rStrDBServer & ";"
      strConnection = strConnection & "Database = " & rStrDBDatabase & ";"
      strConnection = strConnection & "User ID  = " & rStrDBUserID & ";"
      strConnection = strConnection & "Password = " & rStrDBPassword & ";"
      strConnection = strConnection & "Trusted_Connection=False; Connect Timeout=5  "
      Return strConnection
    End Get

  End Property

  Public Shared Function GetDatabaseConnectionStatus(ByVal rObjSystemAccess As SystemAccess) As String
    '-----------------------------------------------------------------------------------------
    '---  1. This section binds check database connection.                                 ---
    '-----------------------------------------------------------------------------------------

    Dim strResult As String = Resources.Caption.Failed
    Dim conSQLTest As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim strSQL As String = String.Empty
    Dim strConnection As String = GetServerConnectionString(rObjSystemAccess.Conn_ServerName, rObjSystemAccess.Conn_DatabaseName, rObjSystemAccess.Conn_UserId, rObjSystemAccess.Conn_Password)
    conSQLTest = New SqlConnection(strConnection)
    Try
      conSQLTest.Open()

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQLTest
      strSQL = ""
      strSQL = strSQL & " Select " & rObjSystemAccess.Access_UserIDField & ", " & rObjSystemAccess.Access_StatusField & " from " & rObjSystemAccess.Access_TableName
      sqlCmd.CommandText = strSQL
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      If sqlReader.Read() Then
        strResult = Resources.Caption.OK
      End If
      sqlReader.Close()
      strResult = Resources.Caption.OK
      conSQLTest.Close()
      conSQLTest.Dispose()
    Catch ex As Exception
      conSQLTest.Dispose()
      strResult = Resources.Caption.Failed
    End Try
    Return strResult
  End Function

  Public Shared Function GetUserLoginExists(ByVal rStrUserId As String, ByVal rStrPseudoId As String, ByVal rObjSystemAccess As SystemAccess) As String
    '-----------------------------------------------------------------------------------------
    '---  1. This section check database, table, and user data.                                     ---
    '---     > NOT FOUND for Connection cannot be opened
    '---     > FAILED for user does not exist in the database
    '---     > OK for user exist in the database
    '-----------------------------------------------------------------------------------------
    If rStrPseudoId = "" Then rStrPseudoId = "xxx"
    Dim strResult As String = "NOT FOUND"
    Dim conSQLTest As SqlConnection
    Dim strConnection As String = ""
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""
    Dim sqlReader As SqlDataReader
    Dim objMessage As MessageObject = New MessageObject
    strConnection = GetServerConnectionString(rObjSystemAccess.Conn_ServerName, rObjSystemAccess.Conn_DatabaseName, rObjSystemAccess.Conn_UserId, rObjSystemAccess.Conn_Password)
    conSQLTest = New SqlConnection(strConnection)
    Try
      conSQLTest.Open()

      If rObjSystemAccess.Navigate_Url.Contains("HDPUserBrowse.aspx") Then
        Dim objHDPTemp As HDP = New HDP()
        Dim intUserID As Integer
        intUserID = HDPManager.GetTechnicianIDByLoginID(rObjSystemAccess.System_Code, rStrUserId, objMessage)
        If intUserID = 0 Then intUserID = HDPManager.GetTechnicianIDByEmployeeID(rObjSystemAccess.System_Code, rStrUserId, objMessage)
        If intUserID <> 0 And rStrPseudoId = "T" Then
          If rObjSystemAccess.Access_TableName.EndsWith(GeneralManager.GetTemporaryTable) Then
            rObjSystemAccess.Access_TableName = "tblTechnicianM" & GeneralManager.GetTemporaryTable
          Else
            rObjSystemAccess.Access_TableName = "tblTechnicianM"
          End If
          rObjSystemAccess.Access_UserIDField = "intTechnicianID"
        Else
          intUserID = 0
        End If
        If intUserID = 0 Then intUserID = HDPManager.GetUserIDByLoginID(rObjSystemAccess.System_Code, rStrUserId, objMessage)
        If intUserID = 0 Then intUserID = HDPManager.GetUserIDByEmployeeID(rObjSystemAccess.System_Code, rStrUserId, objMessage)
        rStrUserId = intUserID
      ElseIf rObjSystemAccess.Navigate_Url.Contains("RCSUserBrowse.aspx") Then
        Dim intUserID As Integer = RCSManager.GetUserIDByLoginID(rObjSystemAccess.System_Code, rStrUserId, objMessage)
        If intUserID <> 0 Then
          rStrUserId = intUserID
        End If

      End If

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQLTest
      strSQL = ""
      strSQL = strSQL & " Select " & rObjSystemAccess.Access_UserIDField & ", " & rObjSystemAccess.Access_StatusField & " from " & rObjSystemAccess.Access_TableName
      strSQL = strSQL & " Where (Ltrim(Rtrim(" & rObjSystemAccess.Access_UserIDField & ")) in (@userid,@pseudoid) "
      If rObjSystemAccess.Navigate_Url.Contains("HDPUserBrowse.aspx") Or rObjSystemAccess.Navigate_Url.Contains("RCSUserBrowse.aspx") Then
        strSQL = strSQL & " ) "
      Else
        strSQL = strSQL & " or Ltrim(Rtrim(Emp_ID)) in (@userid,@pseudoid)) "
      End If
      If rObjSystemAccess.Navigate_Url.Contains("ExternalUserBrowse.aspx") Then
        strSQL = strSQL & " and System_Code = @system_code"
      End If
      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@userid", rStrUserId.Trim)
      sqlCmd.Parameters.AddWithValue("@pseudoid", rStrPseudoId.Trim)
      sqlCmd.Parameters.AddWithValue("@system_code", rObjSystemAccess.System_Code)
      sqlReader = sqlCmd.ExecuteReader()
      strResult = GeneralManager.GetGlobalResourceObject("Caption", "Failed", GeneralManager.GetENLanguage)
      While sqlReader.Read()
        'rObjSystemAccess.User_ID_Value = sqlReader.GetString(sqlReader.GetOrdinal(rObjSystemAccess.Access_UserIDField))

        strResult = GeneralManager.GetGlobalResourceObject("Caption", "OK", GeneralManager.GetENLanguage)
        If sqlReader.GetValue(1).GetTypecode = TypeCode.Int32 Then
          If rObjSystemAccess.Access_StatusInactiveValue = sqlReader.GetInt32(sqlReader.GetOrdinal(rObjSystemAccess.Access_StatusField)) Then
            strResult = GeneralManager.GetGlobalResourceObject("Caption", "Inactive", GeneralManager.GetENLanguage)
          End If
        ElseIf sqlReader.GetValue(1).GetTypecode = TypeCode.Boolean Then
          If rObjSystemAccess.Access_StatusInactiveValue = sqlReader.GetBoolean(sqlReader.GetOrdinal(rObjSystemAccess.Access_StatusField)) Then
            strResult = GeneralManager.GetGlobalResourceObject("Caption", "Inactive", GeneralManager.GetENLanguage)
          End If
        Else
          If rObjSystemAccess.Access_StatusInactiveValue = sqlReader.GetString(sqlReader.GetOrdinal(rObjSystemAccess.Access_StatusField)).Trim Then
            strResult = GeneralManager.GetGlobalResourceObject("Caption", "Inactive", GeneralManager.GetENLanguage)
          End If
        End If

      End While
      sqlReader.Close()

      conSQLTest.Close()
      conSQLTest.Dispose()
    Catch ex As Exception
      conSQLTest.Dispose()

    End Try
    Return strResult
  End Function

  Public Shared Function GetUserConnectionStatus(ByVal rStrUserId As String, ByVal rObjSystemAccess As SystemAccess) As String
    '-----------------------------------------------------------------------------------------
    '---  1. This section check database, table, and user data.                                     ---
    '---     > FAILED for user is not an active user
    '---     > OK for user is an active user
    '-----------------------------------------------------------------------------------------

    Dim strResult As String = Resources.Caption.Inactive
    Dim conSQLTest As SqlConnection
    Dim strConnection As String = ""
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""
    Dim sqlReader As SqlDataReader
    Dim objMessage As MessageObject = New MessageObject()
    strConnection = GetServerConnectionString(rObjSystemAccess.Conn_ServerName, rObjSystemAccess.Conn_DatabaseName, rObjSystemAccess.Conn_UserId, rObjSystemAccess.Conn_Password)
    conSQLTest = New SqlConnection(strConnection)
    Try
      conSQLTest.Open()

      If rObjSystemAccess.Navigate_Url.Contains("HDPUserBrowse.aspx") Then
        Dim objHDPTemp As HDP = New HDP()
        Dim intUserID As Integer '= HDPManager.GetUserIDByLoginID(rObjSystemAccess.System_Code, rStrUserId, objMessage)
        'If rObjSystemAccess.UserID_Format = "2" Then
        intUserID = HDPManager.GetUserIDByEmployeeID(rObjSystemAccess.System_Code, rStrUserId, objMessage)
        'End If
        If intUserID = 0 Then
          intUserID = HDPManager.GetTechnicianIDByLoginID(rObjSystemAccess.System_Code, rStrUserId, objMessage)
          If intUserID <> 0 Then
            rObjSystemAccess.Access_TableName = "tblTechnicianM"
            rObjSystemAccess.Access_UserIDField = "intTechnicianID"
          End If
        End If
        rStrUserId = intUserID
      ElseIf rObjSystemAccess.Navigate_Url.Contains("RCSUserBrowse.aspx") Then
        Dim intUserID As Integer = RCSManager.GetUserIDByLoginID(rObjSystemAccess.System_Code, rStrUserId, objMessage)
        If intUserID <> 0 Then
          rStrUserId = intUserID
        End If
      End If

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQLTest
      strSQL = ""
      strSQL = strSQL & " Select * from " & rObjSystemAccess.Access_TableName
      strSQL = strSQL & " Where Ltrim(Rtrim(" & rObjSystemAccess.Access_UserIDField & ")) = @userid and "
      strSQL = strSQL & "       " & rObjSystemAccess.Access_StatusField & " <> @inactive_status "
      If rObjSystemAccess.Navigate_Url.Contains("ExternalUserBrowse.aspx") Then
        strSQL = strSQL & " and System_Code = @system_code"
      End If
      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@userid", rStrUserId.Trim)
      sqlCmd.Parameters.AddWithValue("@inactive_status", rObjSystemAccess.Access_StatusInactiveValue)
      sqlCmd.Parameters.AddWithValue("@system_code", rObjSystemAccess.System_Code)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        strResult = Resources.Caption.Active
      End While
      sqlReader.Close()

      conSQLTest.Close()
      conSQLTest.Dispose()
    Catch ex As Exception
      conSQLTest.Dispose()

    End Try
    Return strResult
  End Function

  Public Shared Function GetServer(ByVal rStrCompanyCode As String, ByVal rStrSystemCode As String, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject) As SystemAccess

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a server record.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objSystemAccess As SystemAccess = Nothing
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim strSQL As String = ""

    conSQL = New SqlConnection(rStrConnString)
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & " Select a.*, b.User_Name as Created_ByName, c.User_Name as LastUpdated_ByName, d.Description as ApprovalCondition_Description, f.Description as UserID_Format_Desc, g.Description as Password_Type_Desc, g.Generate_Password   "
      strSQL = strSQL & " From   Master_System as a "
      strSQL = strSQL & "         left join User_Head b on a.Company_Code = b.Company_Code and b.user_ID = a.Created_By "
      strSQL = strSQL & "         left join User_Head c on a.Company_Code = c.Company_Code and c.user_ID = a.LastUpdated_By "
      strSQL = strSQL & "         left join SYS_ApprovalCondition d on a.Company_Code = d.Company_Code and d.Code = a.ApprovalCondition_Code and d.Culture_Code = @culture_code "
      strSQL = strSQL & "         left join SYS_UserIDFormat f ON f.Code = a.UserID_Format and f.Company_Code = a.Company_Code and f.Culture_Code = @culture_code "
      strSQL = strSQL & "         left join SYS_PasswordType g ON g.Code = a.Password_Type and g.Company_Code = a.Company_Code and g.Culture_Code = @culture_code "
      strSQL = strSQL & " Where  (a.System_Code   = @system_code) and "
      strSQL = strSQL & "        a.Company_Code   = @company_code "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@system_code", rStrSystemCode)
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objSystemAccess = New SystemAccess()
        objSystemAccess.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
        objSystemAccess.System_Code = sqlReader.GetString(sqlReader.GetOrdinal("System_Code"))
        objSystemAccess.System_Description = sqlReader.GetString(sqlReader.GetOrdinal("System_Description"))
        objSystemAccess.System_CompanyName = sqlReader.GetString(sqlReader.GetOrdinal("System_CompanyName"))

        objSystemAccess.Conn_ServerName = sqlReader.GetString(sqlReader.GetOrdinal("Conn_ServerName"))
        objSystemAccess.Conn_DatabaseName = sqlReader.GetString(sqlReader.GetOrdinal("Conn_DatabaseName"))
        objSystemAccess.Conn_UserId = sqlReader.GetString(sqlReader.GetOrdinal("Conn_UserId"))
        objSystemAccess.Conn_Password = SystemAccessManager.GetPasswordDecryption(sqlReader.GetString(sqlReader.GetOrdinal("Conn_Password")), "SAM@ICOF.")

        objSystemAccess.Access_TableName = sqlReader.GetString(sqlReader.GetOrdinal("Access_TableName"))
        objSystemAccess.Access_UserIDField = sqlReader.GetString(sqlReader.GetOrdinal("Access_UserIDField"))
        objSystemAccess.Access_StatusField = sqlReader.GetString(sqlReader.GetOrdinal("Access_StatusField"))
        objSystemAccess.Access_StatusInactiveValue = sqlReader.GetString(sqlReader.GetOrdinal("Access_StatusInactiveValue"))

        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Remark")).Equals(DBNull.Value)) Then
          objSystemAccess.Remark = sqlReader.GetString(sqlReader.GetOrdinal("Remark"))
        End If

        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("MultipleRole")).Equals(DBNull.Value)) Then
          objSystemAccess.MultipleRole = sqlReader.GetString(sqlReader.GetOrdinal("MultipleRole"))
        End If

        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("System_Owner")).Equals(DBNull.Value)) Then
          objSystemAccess.System_Owner = sqlReader.GetString(sqlReader.GetOrdinal("System_Owner"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Template_URL")).Equals(DBNull.Value)) Then
          objSystemAccess.Template_URL = sqlReader.GetString(sqlReader.GetOrdinal("Template_URL"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Navigate_Url")).Equals(DBNull.Value)) Then
          objSystemAccess.Navigate_Url = sqlReader.GetString(sqlReader.GetOrdinal("Navigate_Url"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("UserID_Format")).Equals(DBNull.Value)) Then
          objSystemAccess.UserID_Format = sqlReader.GetString(sqlReader.GetOrdinal("UserID_Format"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("UserID_Format_Desc")).Equals(DBNull.Value)) Then
          objSystemAccess.UserID_Format_Desc = sqlReader.GetString(sqlReader.GetOrdinal("UserID_Format_Desc"))
        Else
          objSystemAccess.UserID_Format_Desc = sqlReader.GetString(sqlReader.GetOrdinal("UserID_Format"))
        End If

        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Password_Type")).Equals(DBNull.Value)) Then
          objSystemAccess.Password_Type = sqlReader.GetString(sqlReader.GetOrdinal("Password_Type"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Password_Type_Desc")).Equals(DBNull.Value)) Then
          objSystemAccess.Password_Type_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Password_Type_Desc"))
        Else
          objSystemAccess.Password_Type_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Password_Type"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Generate_Password")).Equals(DBNull.Value)) Then
          objSystemAccess.Password_Generate = sqlReader.GetString(sqlReader.GetOrdinal("Generate_Password"))
        End If

        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver1_By")).Equals(DBNull.Value)) Then
          objSystemAccess.Approver1_By = sqlReader.GetString(sqlReader.GetOrdinal("Approver1_By"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver2_By")).Equals(DBNull.Value)) Then
          objSystemAccess.Approver2_By = sqlReader.GetString(sqlReader.GetOrdinal("Approver2_By"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ApprovalCondition_Code")).Equals(DBNull.Value)) Then
          objSystemAccess.ApprovalCondition_Code = sqlReader.GetString(sqlReader.GetOrdinal("ApprovalCondition_Code"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ApprovalCondition_Description")).Equals(DBNull.Value)) Then
          objSystemAccess.ApprovalCondition_Description = sqlReader.GetString(sqlReader.GetOrdinal("ApprovalCondition_Description"))
        End If

        objSystemAccess.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
        objSystemAccess.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Created_ByName")).Equals(DBNull.Value)) Then
          objSystemAccess.Created_ByName = sqlReader.GetString(sqlReader.GetOrdinal("Created_ByName"))
        End If
        objSystemAccess.Creation_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date")), GeneralManager.GetDateTimeReadOnlyFormatConfig)
        objSystemAccess.LastUpdated_By = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("LastUpdated_ByName")).Equals(DBNull.Value)) Then
          objSystemAccess.LastUpdated_ByName = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_ByName"))
        End If

        objSystemAccess.LastUpdated_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("LastUpdated_Date")), GeneralManager.GetDateTimeReadOnlyFormatConfig)
        objSystemAccess.Section_ID = SystemAccessManager.GetSystemObjectProperty().Section_ID
      End While
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingServer"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return objSystemAccess

  End Function

  Public Shared Function GetDefaultSystemByType(ByVal rStrCompanyCode As String, ByVal rStrOrgStructCode As String, ByVal rStrNavigateURL As String, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject) As List(Of String)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a defaultSytem.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objSystemAccess As SystemAccess = Nothing
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim strSQL As String = ""
    Dim lstRCSSystemCode As List(Of String) = New List(Of String)

    conSQL = New SqlConnection(rStrConnString)
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""

      strSQL = strSQL & " select distinct a.System_Code from OrgStruct_DefaultSys a "
      strSQL = strSQL & " Inner Join Master_System b on b.Company_Code = a.Company_Code and a.System_Code = b.System_Code "
      strSQL = strSQL & " where   a.Company_Code = @company_code and"
      strSQL = strSQL & "         a.OrgStruct_Code = @orgstruct_code and"
      strSQL = strSQL & "         b.Navigate_URL LIKE  @navigate_url "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@orgstruct_code", rStrOrgStructCode)
      sqlCmd.Parameters.AddWithValue("@navigate_url", IIf(String.IsNullOrEmpty(rStrNavigateURL), "%", "%" & rStrNavigateURL & "%"))
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        lstRCSSystemCode.Add(sqlReader.GetString(sqlReader.GetOrdinal("System_Code")))

      End While
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingServer"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return lstRCSSystemCode

  End Function

  Public Shared Sub InsertUpdateServer(ByVal rObjSystemAccess As SystemAccess, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section inserts/updates server record.                                  ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand

    Dim conSQLLocked As SqlConnection
    Dim sqlCmdLocked As SqlCommand
    Dim sqlReaderLocked As SqlDataReader
    Dim strSQL As String = ""

    Dim strPrefix As String = ""
    Dim lngLastReadyNumber As Long = 0
    Dim strSuffix As String = ""
    Dim strFormat As String = ""

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction()

    conSQLLocked = New SqlConnection(GeneralManager.GetConnectionString)
    conSQLLocked.Open()
    Dim trnSQLLocked = conSQLLocked.BeginTransaction(GeneralManager.GetIsolationLevelLocked)
    'Dim trnSQLLocked = conSQLLocked.BeginTransaction()

    Try

      '--------------------------------------------------------------------------------------------------
      '--- Begin Generate New ID
      '--------------------------------------------------------------------------------------------------

      If (GeneralManager.GetIsAutoNumberMenuHeadConfig And rObjSystemAccess.Action = "INSERT") Then

        sqlCmdLocked = New SqlCommand()
        sqlCmdLocked.Connection = conSQLLocked
        sqlCmdLocked.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
        sqlCmdLocked.Transaction = trnSQLLocked

        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "Update SYS_AutoNumberMasterSystem "
        strSQL = strSQL & "Set    LastReadyNumber = LastReadyNumber + 1 "
        strSQL = strSQL & "Where  Company_Code    = @company_code "
        '------------------------------------------------------------------------------------------------
        sqlCmdLocked.CommandText = strSQL
        sqlCmdLocked.Parameters.Clear()
        sqlCmdLocked.Parameters.AddWithValue("@company_code", rObjSystemAccess.Company_Code)
        sqlCmdLocked.ExecuteNonQuery()

        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "Select * "
        strSQL = strSQL & "From   SYS_AutoNumberMasterSystem "
        strSQL = strSQL & "Where  Company_Code = @company_code "
        '------------------------------------------------------------------------------------------------
        sqlCmdLocked.CommandText = strSQL
        sqlCmdLocked.Parameters.Clear()
        sqlCmdLocked.Parameters.AddWithValue("@company_code", rObjSystemAccess.Company_Code)

        If trnSQLLocked Is Nothing Then
          sqlReaderLocked = sqlCmdLocked.ExecuteReader(CommandBehavior.CloseConnection)
        Else
          sqlReaderLocked = sqlCmdLocked.ExecuteReader(CommandBehavior.Default)
        End If

        While sqlReaderLocked.Read()

          strPrefix = ""
          If (sqlReaderLocked.GetValue(sqlReaderLocked.GetOrdinal("Prefix")).Equals(DBNull.Value) = False) Then
            strPrefix = sqlReaderLocked.GetString(sqlReaderLocked.GetOrdinal("Prefix"))
          End If
          lngLastReadyNumber = sqlReaderLocked.GetInt64(sqlReaderLocked.GetOrdinal("LastReadyNumber")) - 1
          strSuffix = ""
          If (sqlReaderLocked.GetValue(sqlReaderLocked.GetOrdinal("Suffix")).Equals(DBNull.Value) = False) Then
            strSuffix = sqlReaderLocked.GetString(sqlReaderLocked.GetOrdinal("Suffix"))
          End If
          strFormat = sqlReaderLocked.GetString(sqlReaderLocked.GetOrdinal("Format"))
        End While
        sqlReaderLocked.Close()

        rObjSystemAccess.System_Code = MenuManager.GetAutoMenuID(strPrefix, lngLastReadyNumber, strSuffix, strFormat)

      End If

      '--------------------------------------------------------------------------------------------------
      '--- End Generate New ID
      '--------------------------------------------------------------------------------------------------


      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL

      '--- Insert / Update

      If (rObjSystemAccess.Action = "INSERT") Then 'INSERT
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "Insert Into Master_System ( "
        strSQL = strSQL & "  Company_Code, "
        strSQL = strSQL & "  System_Code, "
        strSQL = strSQL & "  System_Description, "
        strSQL = strSQL & "  System_CompanyName, "
        strSQL = strSQL & "  Conn_ServerName, "
        strSQL = strSQL & "  Conn_DatabaseName, "
        strSQL = strSQL & "  Conn_UserID, "
        strSQL = strSQL & "  Conn_Password, "
        strSQL = strSQL & "  Access_TableName, "
        strSQL = strSQL & "  Access_UserIDField, "
        strSQL = strSQL & "  Access_StatusField, "
        strSQL = strSQL & "  Access_StatusInactiveValue, "
        strSQL = strSQL & "  Remark, "
        strSQL = strSQL & "  MultipleRole, "
        strSQL = strSQL & "  Status, "
        strSQL = strSQL & "  Navigate_Url, "
        strSQL = strSQL & "  UserID_Format, "
        strSQL = strSQL & "  Password_Type, "
        strSQL = strSQL & "  ApprovalCondition_Code, "
        strSQL = strSQL & "  Approver1_By, "
        strSQL = strSQL & "  Approver2_By, "
        strSQL = strSQL & "  Created_By, "
        strSQL = strSQL & "  Creation_Date, "
        strSQL = strSQL & "  LastUpdated_By, "
        strSQL = strSQL & "  LastUpdated_Date) "
        strSQL = strSQL & "Values ( "
        strSQL = strSQL & "  @company_code, "
        strSQL = strSQL & "  @system_code, "
        strSQL = strSQL & "  @system_description, "
        strSQL = strSQL & "  @system_companyname, "
        strSQL = strSQL & "  @conn_servername, "
        strSQL = strSQL & "  @conn_databasename, "
        strSQL = strSQL & "  @conn_userid, "
        strSQL = strSQL & "  @conn_password, "
        strSQL = strSQL & "  @access_tablename, "
        strSQL = strSQL & "  @access_useridfield, "
        strSQL = strSQL & "  @access_statusfield, "
        strSQL = strSQL & "  @access_statusinactivevalue, "
        strSQL = strSQL & "  @remark, "
        strSQL = strSQL & "  @multiplerole, "
        strSQL = strSQL & "  @status, "
        strSQL = strSQL & "  @navigate_url, "
        strSQL = strSQL & "  @userid_format, "
        strSQL = strSQL & "  @password_type, "
        strSQL = strSQL & "  @approvalcondition_code, "
        strSQL = strSQL & "  @approver1_by, "
        strSQL = strSQL & "  @approver2_by, "
        strSQL = strSQL & "  @created_by, "
        strSQL = strSQL & "  getdate(), "
        strSQL = strSQL & "  @lastupdated_by, "
        strSQL = strSQL & "  getdate() "
        strSQL = strSQL & ") "
        '------------------------------------------------------------------------------------------------
      Else 'UPDATE
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "Update Master_System "
        strSQL = strSQL & "Set    System_Description          = @system_description, "
        strSQL = strSQL & "       System_CompanyName          = @system_companyname, "
        strSQL = strSQL & "       Conn_ServerName             = @conn_servername, "
        strSQL = strSQL & "       Conn_DatabaseName           = @conn_databasename, "
        strSQL = strSQL & "       Conn_UserID                 = @conn_userid, "
        strSQL = strSQL & "       Conn_Password               = @conn_password, "
        strSQL = strSQL & "       Access_TableName            = @access_tablename, "
        strSQL = strSQL & "       Access_UserIDField          = @access_useridfield, "
        strSQL = strSQL & "       Access_StatusField          = @access_statusfield, "
        strSQL = strSQL & "       Access_StatusInactiveValue  = @access_statusinactivevalue, "
        strSQL = strSQL & "       Remark                      = @remark, "
        strSQL = strSQL & "       Status                      = @status, "
        strSQL = strSQL & "       Navigate_Url                = @navigate_url, "
        strSQL = strSQL & "       UserID_Format               = @userid_format, "
        strSQL = strSQL & "       Password_Type               = @password_type, "
        strSQL = strSQL & "       ApprovalCondition_Code      = @approvalcondition_code, "
        strSQL = strSQL & "       Approver1_By                = @approver1_by, "
        strSQL = strSQL & "       Approver2_By                = @approver2_by, "
        strSQL = strSQL & "       LastUpdated_By              = @lastupdated_by, "
        strSQL = strSQL & "       LastUpdated_Date            = getdate() "
        strSQL = strSQL & "Where  System_Code                 = @system_code and "
        strSQL = strSQL & "       Company_Code                = @company_code "
        '------------------------------------------------------------------------------------------------
      End If

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rObjSystemAccess.Company_Code)
      sqlCmd.Parameters.AddWithValue("@system_code", rObjSystemAccess.System_Code)
      sqlCmd.Parameters.AddWithValue("@system_description", rObjSystemAccess.System_Description)
      sqlCmd.Parameters.AddWithValue("@system_companyname", rObjSystemAccess.System_CompanyName)
      sqlCmd.Parameters.AddWithValue("@conn_servername", rObjSystemAccess.Conn_ServerName)
      sqlCmd.Parameters.AddWithValue("@conn_databasename", rObjSystemAccess.Conn_DatabaseName)
      sqlCmd.Parameters.AddWithValue("@conn_userid", rObjSystemAccess.Conn_UserId)
      sqlCmd.Parameters.AddWithValue("@conn_password", SystemAccessManager.GetPasswordEncryption(rObjSystemAccess.Conn_Password, "SAM@ICOF."))
      sqlCmd.Parameters.AddWithValue("@access_tablename", rObjSystemAccess.Access_TableName)
      sqlCmd.Parameters.AddWithValue("@access_useridfield", rObjSystemAccess.Access_UserIDField)
      sqlCmd.Parameters.AddWithValue("@access_statusfield", rObjSystemAccess.Access_StatusField)
      sqlCmd.Parameters.AddWithValue("@access_statusinactivevalue", rObjSystemAccess.Access_StatusInactiveValue)
      sqlCmd.Parameters.AddWithValue("@remark", rObjSystemAccess.Remark)
      sqlCmd.Parameters.AddWithValue("@multiplerole", GeneralManager.GetYesCode)
      sqlCmd.Parameters.AddWithValue("@status", rObjSystemAccess.Status)
      sqlCmd.Parameters.AddWithValue("@navigate_url", rObjSystemAccess.Navigate_Url)
      sqlCmd.Parameters.AddWithValue("@userid_format", rObjSystemAccess.UserID_Format)
      sqlCmd.Parameters.AddWithValue("@password_type", rObjSystemAccess.Password_Type)
      sqlCmd.Parameters.AddWithValue("@approvalcondition_code", rObjSystemAccess.ApprovalCondition_Code)
      sqlCmd.Parameters.AddWithValue("@approver1_by", rObjSystemAccess.Approver1_By)
      sqlCmd.Parameters.AddWithValue("@approver2_by", rObjSystemAccess.Approver2_By)
      sqlCmd.Parameters.AddWithValue("@created_by", rObjSystemAccess.Created_By)
      sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjSystemAccess.LastUpdated_By)
      sqlCmd.ExecuteNonQuery()

      trnSQL.Commit()
      If (GeneralManager.GetIsAutoNumberMenuHeadConfig And rObjSystemAccess.Action = "INSERT") Then
        trnSQLLocked.Commit()
      End If

    Catch ex As SqlException
      trnSQL.Rollback()
      trnSQLLocked.Rollback()
      If (ex.Number = 2627 Or ex.Number = 2601) Then
        rObjMessage.MsgCode = "DuplicationRecordServer"
        rObjMessage.MsgType = "W"
      Else
        rObjMessage.MsgCode = "InsertingUpdatingServer"
        rObjMessage.MsgType = "E"
      End If
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      trnSQL.Dispose()
      conSQL.Close()
      conSQL.Dispose()
      trnSQLLocked.Dispose()
      conSQLLocked.Close()
      conSQLLocked.Dispose()

    End Try

  End Sub

  Public Shared Sub DeleteServer(ByVal rObjSystemAccess As SystemAccess, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section deletes server record.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Delete From Master_System "
      strSQL = strSQL & "Where  System_Code = @system_code and "
      strSQL = strSQL & "       Company_Code = @company_code "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@system_code", rObjSystemAccess.System_Code)
      sqlCmd.Parameters.AddWithValue("@company_code", rObjSystemAccess.Company_Code)
      sqlCmd.ExecuteNonQuery()

      trnSQL.Commit()

    Catch ex As SqlException
      trnSQL.Rollback()
      rObjMessage.MsgCode = "DeletingServer"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      trnSQL.Dispose()
      conSQL.Close()
      conSQL.Dispose()
    End Try

  End Sub

  Public Shared Sub UpdateServer(ByVal rObjSystemAccess As SystemAccess, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section update server record.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""
    Dim strConnection As String = ""

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL
      strSQL = ""

      '--- Insert / Update

      strSQL = ""
      strSQL = strSQL & "Update Master_System  "
      strSQL = strSQL & "Set    System_Owner        = @system_owner, "
      strSQL = strSQL & "       Template_URL        = @template_url, "
      strSQL = strSQL & "       multiplerole        = @multiplerole, "
      strSQL = strSQL & "       LastUpdated_By      = @lastupdated_by, "
      strSQL = strSQL & "       LastUpdated_Date    = getdate() "
      strSQL = strSQL & "Where  Company_Code = @company_code and "
      strSQL = strSQL & "       System_Code = @system_code  "

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rObjSystemAccess.Company_Code)
      sqlCmd.Parameters.AddWithValue("@system_code", rObjSystemAccess.System_Code)
      sqlCmd.Parameters.AddWithValue("@system_owner", rObjSystemAccess.System_Owner)
      sqlCmd.Parameters.AddWithValue("@template_url", rObjSystemAccess.Template_URL)
      sqlCmd.Parameters.AddWithValue("@multiplerole", rObjSystemAccess.MultipleRole)
      sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjSystemAccess.LastUpdated_By)
      sqlCmd.ExecuteNonQuery()
      trnSQL.Commit()

    Catch ex As SqlException
      trnSQL.Rollback()
      rObjMessage.MsgCode = "UpdatingServer"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      trnSQL.Dispose()
      conSQL.Close()
      conSQL.Dispose()
    End Try
  End Sub


  Public Shared Function GetMasterSystemForDropdown() As DataSet

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master list information.                                   ---
    '-----------------------------------------------------------------------------------------

    Dim dtsThis As DataSet = New DataSet
    Dim sqlAdapter As SqlDataAdapter
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & " SELECT System_Code, System_Description  "
      strSQL = strSQL & " FROM   Master_System a "
      strSQL = strSQL & " Where  a.Company_Code = @company_code "
      strSQL = strSQL & "        AND a.Status = @Status "
      strSQL = strSQL & " Order  By a.System_Description ASC "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", GeneralManager.GetCurrentCompanyCode)
      sqlCmd.Parameters.AddWithValue("@Status", GeneralManager.GetStatusActive)
      sqlAdapter = New SqlDataAdapter(sqlCmd)
      sqlAdapter.Fill(dtsThis)

    Catch ex As SqlException
      '---
    Catch ex2 As Exception
      '---
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return dtsThis

  End Function

#End Region

#Region "Public Functions (System Access)"
  Public Shared Function GetSystemUsers(ByVal rStrCompanyCode As String, ByVal rStrSearchType As String, ByVal rStrSystemDescription As String, _
                                          ByVal rStrSystemCompanyName As String, ByVal rStrEmployeeID As String, _
                                          ByVal rStrEmployeeName As String, ByVal rStrOrgStructDeptCode As String, _
                                          ByVal rStrSourceTable As String, ByRef rObjMessage As MessageObject, _
                                          ByVal rStrSort As String) As List(Of SystemAccess) 'ok

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds system access records.                                     ---
    '-----------------------------------------------------------------------------------------

    Dim objSystemAccess As SystemAccess
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim lstSystemAccess As List(Of SystemAccess) = New List(Of SystemAccess)
    Dim lstSystemAccessResult As List(Of SystemAccess) = New List(Of SystemAccess)
    Dim objEmployeeTransferHistory As EmployeeTransferHistory = Nothing
    Dim strSQL As String = ""
    Dim i As Integer = 0
    Dim blnFound As Boolean = False
    Dim rStrNewDepartment As String = ""


    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "SELECT DISTINCT a.Company_Code, a.System_Code, a.System_Description, a.System_CompanyName, a.System_Owner, a.Template_URL, "
      strSQL = strSQL & "       a.Conn_ServerName, a.Conn_DatabaseName, a.Conn_UserID, a.Conn_Password, "
      strSQL = strSQL & "       a.Access_TableName, a.Access_UserIDField, a.Access_StatusField, a.Access_StatusInactiveValue, "
      strSQL = strSQL & "       a.Navigate_Url, a.UserID_Format, f.Description as UserID_Format_Desc, a.Remark, a.Status, b.Description as Status_Description, "
      strSQL = strSQL & "       a.Approver1_By, a.Approver2_By, a.ApprovalCondition_Code, e.Description as ApprovalCondition_Description, "
      strSQL = strSQL & "       a.Created_By ,c.User_Name as Created_ByName, a.Creation_Date, a.LastUpdated_By, "
      strSQL = strSQL & "       d.User_Name as LastUpdated_ByName, a.LastUpdated_Date "
      strSQL = strSQL & "From   Master_System as a "
      strSQL = strSQL & "         left join SYS_MasterStatus b on b.Code = a.Status and a.Company_Code = b.Company_Code and b.Culture_Code = @culture_code "
      strSQL = strSQL & "         left join User_Head c on c.user_ID = a.Created_By and c.Company_Code = a.Company_Code "
      strSQL = strSQL & "         left join User_Head d on d.user_ID = a.LastUpdated_By and d.Company_Code = a.Company_Code "
      strSQL = strSQL & "         left join SYS_ApprovalCondition e ON e.Code = a.ApprovalCondition_Code and e.Company_Code = a.Company_Code and e.Culture_Code = @culture_code "
      strSQL = strSQL & "         left join SYS_UserIDFormat f ON f.Code = a.UserID_Format and f.Company_Code = a.Company_Code and f.Culture_Code = @culture_code "
      strSQL = strSQL & "         left join System_Dept g on g.Company_Code = a.Company_Code and g.System_Code = a.System_Code "
      strSQL = strSQL & "Where  (a.System_Description   like @system_description) and "
      strSQL = strSQL & "       (a.System_Owner like @system_companyname) and "
      strSQL = strSQL & "       (a.Status = @status or @status is null) and "

      strSQL = strSQL & "       (g.OrgStruct_Code+g.Dept_Code = @orgstructdept_code or @orgstructdept_code is null) and "

      strSQL = strSQL & "       (a.Company_Code = @company_code) "
      strSQL = strSQL & "Order  By " & SystemAccessDB.GetServerTableSortBy(rStrSort) & " "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      If rStrSystemDescription Is Nothing Then rStrSystemDescription = ""
      sqlCmd.Parameters.AddWithValue("@system_description", "%" & rStrSystemDescription.Trim & "%")
      If rStrSystemCompanyName Is Nothing Then rStrSystemCompanyName = ""
      sqlCmd.Parameters.AddWithValue("@system_companyname", "%" & rStrSystemCompanyName.Trim & "%")
      sqlCmd.Parameters.AddWithValue("@status", GeneralManager.GetStatusActive)
      If rStrOrgStructDeptCode Is Nothing Then rStrSystemCompanyName = ""
      sqlCmd.Parameters.AddWithValue("@orgstructdept_code", IIf(rStrOrgStructDeptCode = "", DBNull.Value, rStrOrgStructDeptCode))
      sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objSystemAccess = New SystemAccess()
        objSystemAccess.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
        objSystemAccess.System_Code = sqlReader.GetString(sqlReader.GetOrdinal("System_Code"))
        objSystemAccess.System_Description = sqlReader.GetString(sqlReader.GetOrdinal("System_Description"))
        objSystemAccess.System_CompanyName = sqlReader.GetString(sqlReader.GetOrdinal("System_CompanyName"))

        objSystemAccess.Conn_ServerName = sqlReader.GetString(sqlReader.GetOrdinal("Conn_ServerName"))
        objSystemAccess.Conn_DatabaseName = sqlReader.GetString(sqlReader.GetOrdinal("Conn_DatabaseName"))
        objSystemAccess.Conn_UserId = sqlReader.GetString(sqlReader.GetOrdinal("Conn_UserID"))
        objSystemAccess.Conn_Password = SystemAccessManager.GetPasswordDecryption(sqlReader.GetString(sqlReader.GetOrdinal("Conn_Password")), "SAM@ICOF.")

        objSystemAccess.Access_TableName = sqlReader.GetString(sqlReader.GetOrdinal("Access_TableName"))
        objSystemAccess.Access_UserIDField = sqlReader.GetString(sqlReader.GetOrdinal("Access_UserIDField"))
        objSystemAccess.Access_StatusField = sqlReader.GetString(sqlReader.GetOrdinal("Access_StatusField"))
        objSystemAccess.Access_StatusInactiveValue = sqlReader.GetString(sqlReader.GetOrdinal("Access_StatusInactiveValue"))

        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Remark")).Equals(DBNull.Value)) Then
          objSystemAccess.Remark = sqlReader.GetString(sqlReader.GetOrdinal("Remark"))
        End If

        objSystemAccess.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))

        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Status_Description")).Equals(DBNull.Value)) Then
          objSystemAccess.Status_Description = sqlReader.GetString(sqlReader.GetOrdinal("Status_Description"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("System_Owner")).Equals(DBNull.Value)) Then
          objSystemAccess.System_Owner = sqlReader.GetString(sqlReader.GetOrdinal("System_Owner"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Template_URL")).Equals(DBNull.Value)) Then
          objSystemAccess.Template_URL = sqlReader.GetString(sqlReader.GetOrdinal("Template_URL"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Navigate_Url")).Equals(DBNull.Value)) Then
          objSystemAccess.Navigate_Url = sqlReader.GetString(sqlReader.GetOrdinal("Navigate_Url"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("UserID_Format")).Equals(DBNull.Value)) Then
          objSystemAccess.UserID_Format = sqlReader.GetString(sqlReader.GetOrdinal("UserID_Format"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("UserID_Format_Desc")).Equals(DBNull.Value)) Then
          objSystemAccess.UserID_Format_Desc = sqlReader.GetString(sqlReader.GetOrdinal("UserID_Format_Desc"))
        Else
          objSystemAccess.UserID_Format_Desc = sqlReader.GetString(sqlReader.GetOrdinal("UserID_Format"))
        End If
        objSystemAccess.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Created_ByName")).Equals(DBNull.Value)) Then
          objSystemAccess.Created_ByName = sqlReader.GetString(sqlReader.GetOrdinal("Created_ByName"))
        Else
          objSystemAccess.Created_ByName = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
        End If

        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Creation_Date")).Equals(DBNull.Value)) Then
          objSystemAccess.Creation_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date")), GeneralManager.GetDateTimeReadOnlyFormatConfig)
        End If
        objSystemAccess.LastUpdated_By = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("LastUpdated_ByName")).Equals(DBNull.Value)) Then
          objSystemAccess.LastUpdated_ByName = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_ByName"))
        Else
          objSystemAccess.LastUpdated_ByName = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
        End If

        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("LastUpdated_Date")).Equals(DBNull.Value)) Then
          objSystemAccess.LastUpdated_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("LastUpdated_Date")), GeneralManager.GetDateTimeReadOnlyFormatConfig)
        End If
        If (sqlReader.GetValue(sqlReader.GetOrdinal("ApprovalCondition_Code")).Equals(DBNull.Value)) Then
          objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval
        Else
          objSystemAccess.ApprovalCondition_Code = sqlReader.GetString(sqlReader.GetOrdinal("ApprovalCondition_Code"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ApprovalCondition_Description")).Equals(DBNull.Value)) Then
          objSystemAccess.ApprovalCondition_Description = sqlReader.GetString(sqlReader.GetOrdinal("ApprovalCondition_Description"))
        End If

        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver1_By")).Equals(DBNull.Value)) Then
          objSystemAccess.Approver1_By = sqlReader.GetString(sqlReader.GetOrdinal("Approver1_By"))

        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver2_By")).Equals(DBNull.Value)) Then
          objSystemAccess.Approver2_By = sqlReader.GetString(sqlReader.GetOrdinal("Approver2_By"))

        End If

        lstSystemAccess.Add(objSystemAccess)
      End While
      sqlReader.Close()

      'IF Current user is only approver (not admin/limited admin), 
      '   display only the application belong to the approver

      If rStrSearchType = "" Then
        Dim blnLimitedAdmin As Boolean = False
        Dim blnAllModules As Boolean = False
        If UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupLimitedAdmin, rObjMessage) IsNot Nothing Then
          blnLimitedAdmin = True
        End If
        If UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupAllModules, rObjMessage) IsNot Nothing Then
          blnAllModules = True
        End If
        If blnLimitedAdmin = False And blnAllModules = False Then
          For i = lstSystemAccess.Count - 1 To 0 Step -1
            If lstSystemAccess(i).Approver1_By <> GeneralManager.GetCurrentUserID And lstSystemAccess(i).Approver2_By <> GeneralManager.GetCurrentUserID Then
              lstSystemAccess.RemoveAt(i)
            End If
          Next
        End If
      End If
      If rStrEmployeeID <> "" Or rStrEmployeeName <> "" Then
        lstSystemAccessResult = AssignUserID(lstSystemAccess, "", rStrEmployeeID, rStrEmployeeName)
        lstSystemAccessResult = AssignUserID(lstSystemAccessResult, GeneralManager.GetTemporaryTable, rStrEmployeeID, rStrEmployeeName)
      Else
        lstSystemAccessResult = lstSystemAccess
      End If


    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingSystemUsers"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return lstSystemAccessResult

  End Function

  Private Shared Function AssignUserID(rLstSystemAccess As List(Of SystemAccess), rStrSourceTable As String, rStrEmployeeID As String, rStrEmployeeName As String) As List(Of SystemAccess)

    Dim objSystemAccess As SystemAccess

    Dim lstSystemAccessResult As List(Of SystemAccess) = New List(Of SystemAccess)
    Dim i As Integer = 0
    Dim blnFound As Boolean = False


    'Combine Modify and New Access link into one gridview
    'If rStrEmployeeID = "" And rStrEmployeeName = "" Then
    '  lstSystemAccessResult = lstSystemAccess
    'Else

    For i = 0 To rLstSystemAccess.Count - 1


      objSystemAccess = rLstSystemAccess.Item(i)

      'objSystemAccess.Conn_Status = GetUserLoginExists(rStrUserID, strOtherUserID, objSystemAccess)
      Dim strResult As String = "NOT FOUND"
      Dim conSQLTest As SqlConnection
      Dim strConnection As String = ""
      Dim sqlCmdTest As SqlCommand
      Dim strSQLTest As String = ""
      Dim sqlReaderTest As SqlDataReader
      strConnection = GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password)
      If SystemAccessManager.TestDatabaseConnection(objSystemAccess) = Resources.Caption.Failed Then Continue For
      conSQLTest = New SqlConnection(strConnection)

      conSQLTest.Open()

      sqlCmdTest = New SqlCommand()
      sqlCmdTest.Connection = conSQLTest

      If objSystemAccess.Navigate_Url.Contains("IFUNDUserBrowse.aspx") Then
        strSQLTest = ""
        strSQLTest = strSQLTest & " Select " & objSystemAccess.Access_UserIDField & " as UserID, " & objSystemAccess.Access_StatusField & " from " & objSystemAccess.Access_TableName & rStrSourceTable
        strSQLTest = strSQLTest & " Where (Ltrim(Rtrim(" & objSystemAccess.Access_UserIDField & ")) in (@employeeid) or Ltrim(Rtrim(Emp_ID)) in (@employeeid) or @employeeid is null) and "
        strSQLTest = strSQLTest & "       (FullName like @employeename or @employeename is null)  " 'and "
        'strSQLTest = strSQLTest & "       " & objSystemAccess.Access_StatusField & " <> @inactivestatus "

      ElseIf objSystemAccess.Navigate_Url.Contains("ACMSUserBrowse.aspx") Then
        strSQLTest = ""
        strSQLTest = strSQLTest & " Select " & objSystemAccess.Access_UserIDField & " as UserID, " & objSystemAccess.Access_StatusField & " from " & objSystemAccess.Access_TableName & rStrSourceTable
        strSQLTest = strSQLTest & " Where (Ltrim(Rtrim(" & objSystemAccess.Access_UserIDField & ")) in (@employeeid) or Ltrim(Rtrim(Emp_ID)) in (@employeeid) or @employeeid is null) and "
        strSQLTest = strSQLTest & "       (Name like @employeename or @employeename is null)  " 'and "
        'strSQLTest = strSQLTest & "       " & objSystemAccess.Access_StatusField & " <> @inactivestatus "
      ElseIf objSystemAccess.Navigate_Url.Contains("CFSUserBrowse.aspx") Then
        strSQLTest = ""
        strSQLTest = strSQLTest & " Select " & objSystemAccess.Access_UserIDField & " as UserID, " & objSystemAccess.Access_StatusField & " from " & objSystemAccess.Access_TableName & rStrSourceTable
        strSQLTest = strSQLTest & " Where (Ltrim(Rtrim(" & objSystemAccess.Access_UserIDField & ")) in (@employeeid) or Ltrim(Rtrim(Emp_ID)) in (@employeeid) or @employeeid is null) and "
        strSQLTest = strSQLTest & "       (FullName like @employeename or @employeename is null)  " 'and "
        'strSQLTest = strSQLTest & "       " & objSystemAccess.Access_StatusField & " <> @inactivestatus "
      ElseIf objSystemAccess.Navigate_Url.Contains("CLSUserBrowse.aspx") Then
        strSQLTest = ""
        strSQLTest = strSQLTest & " Select " & objSystemAccess.Access_UserIDField & " as UserID, " & objSystemAccess.Access_StatusField & " from " & objSystemAccess.Access_TableName & rStrSourceTable
        strSQLTest = strSQLTest & " Where (Ltrim(Rtrim(" & objSystemAccess.Access_UserIDField & ")) in (@employeeid) or Ltrim(Rtrim(Emp_ID)) in (@employeeid) or @employeeid is null) and "
        strSQLTest = strSQLTest & "       (FullName like @employeename or @employeename is null)  " 'and "
        'strSQLTest = strSQLTest & "       " & objSystemAccess.Access_StatusField & " <> @inactivestatus "
      ElseIf objSystemAccess.Navigate_Url.Contains("CMSUserBrowse.aspx") Then
        strSQLTest = ""
        strSQLTest = strSQLTest & " Select " & objSystemAccess.Access_UserIDField & " as UserID, " & objSystemAccess.Access_StatusField & " from " & objSystemAccess.Access_TableName & rStrSourceTable
        strSQLTest = strSQLTest & " Where (Ltrim(Rtrim(" & objSystemAccess.Access_UserIDField & ")) in (@employeeid) or Ltrim(Rtrim(Emp_ID)) in (@employeeid) or @employeeid is null) and "
        strSQLTest = strSQLTest & "       (Name like @employeename or @employeename is null)  " 'and "
        'strSQLTest = strSQLTest & "       " & objSystemAccess.Access_StatusField & " <> @inactivestatus "
      ElseIf objSystemAccess.Navigate_Url.Contains("ExternalUserBrowse.aspx") Then
        strSQLTest = ""
        strSQLTest = strSQLTest & " Select " & objSystemAccess.Access_UserIDField & " as UserID, " & objSystemAccess.Access_StatusField & " from " & objSystemAccess.Access_TableName & rStrSourceTable
        strSQLTest = strSQLTest & " Where (Ltrim(Rtrim(" & objSystemAccess.Access_UserIDField & ")) in (@employeeid) or Ltrim(Rtrim(Emp_ID)) in (@employeeid)) and System_Code = @system_code and "
        strSQLTest = strSQLTest & "       (User_Name like @employeename or @employeename is null)  " 'and "
        'strSQLTest = strSQLTest & "       " & objSystemAccess.Access_StatusField & " <> @inactivestatus "
      ElseIf objSystemAccess.Navigate_Url.Contains("FPSUserBrowse.aspx") Then
        strSQLTest = ""
        strSQLTest = strSQLTest & " Select " & objSystemAccess.Access_UserIDField & " as UserID, " & objSystemAccess.Access_StatusField & " from " & objSystemAccess.Access_TableName & rStrSourceTable
        strSQLTest = strSQLTest & " Where (Ltrim(Rtrim(" & objSystemAccess.Access_UserIDField & ")) in (@employeeid) or Ltrim(Rtrim(Emp_ID)) in (@employeeid) or @employeeid is null) and "
        strSQLTest = strSQLTest & "       (DisplayName like @employeename or @employeename is null) " ' and "
        'strSQLTest = strSQLTest & "       " & objSystemAccess.Access_StatusField & " <> @inactivestatus "
      ElseIf objSystemAccess.Navigate_Url.Contains("ICPUserBrowse.aspx") Then
        strSQLTest = ""
        strSQLTest = strSQLTest & " Select " & objSystemAccess.Access_UserIDField & " as UserID, " & objSystemAccess.Access_StatusField & " from " & objSystemAccess.Access_TableName & rStrSourceTable
        strSQLTest = strSQLTest & " Where (Ltrim(Rtrim(" & objSystemAccess.Access_UserIDField & ")) in (@employeeid) or Ltrim(Rtrim(Emp_ID)) in (@employeeid) or @employeeid is null) and "
        strSQLTest = strSQLTest & "       (nvarcharName like @employeename or @employeename is null)  " 'and "
        'strSQLTest = strSQLTest & "       " & objSystemAccess.Access_StatusField & " <> @inactivestatus "
      ElseIf objSystemAccess.Navigate_Url.Contains("RMIUserBrowse.aspx") Then
        strSQLTest = ""
        strSQLTest = strSQLTest & " Select " & objSystemAccess.Access_UserIDField & " as UserID, " & objSystemAccess.Access_StatusField & " from " & objSystemAccess.Access_TableName & rStrSourceTable
        strSQLTest = strSQLTest & " Where (Ltrim(Rtrim(" & objSystemAccess.Access_UserIDField & ")) in (@employeeid) or Ltrim(Rtrim(Emp_ID)) in (@employeeid) or @employeeid is null) and "
        strSQLTest = strSQLTest & "       (DisplayName like @employeename or @employeename is null) " ' and "
        'strSQLTest = strSQLTest & "       " & objSystemAccess.Access_StatusField & " <> @inactivestatus "
      ElseIf objSystemAccess.Navigate_Url.Contains("StandardUserBrowse.aspx") Or objSystemAccess.Navigate_Url.Contains("ICTSUserBrowse.aspx") Or objSystemAccess.Navigate_Url.Contains("EPSUserBrowse.aspx") Or objSystemAccess.Navigate_Url.Contains("Standard2UserBrowse.aspx") Then
        strSQLTest = ""
        strSQLTest = strSQLTest & " Select " & objSystemAccess.Access_UserIDField & " as UserID, " & objSystemAccess.Access_StatusField & " from " & objSystemAccess.Access_TableName & rStrSourceTable
        strSQLTest = strSQLTest & " Where (Ltrim(Rtrim(" & objSystemAccess.Access_UserIDField & ")) in (@employeeid) or Ltrim(Rtrim(Emp_ID)) in (@employeeid) or @employeeid is null) and "
        strSQLTest = strSQLTest & "       (User_Name like @employeename or @employeename is null)  " 'and "
        'strSQLTest = strSQLTest & "       " & objSystemAccess.Access_StatusField & " <> @inactivestatus "
      ElseIf objSystemAccess.Navigate_Url.Contains("RCSUserBrowse.aspx") Then
        strSQLTest = ""
        strSQLTest = strSQLTest & " Select a.intUserID as UserID, a.ncharAccountName, a.nvarcharUserID, b.ncharEmployeeID, a." & objSystemAccess.Access_StatusField & " from tblUserM" & rStrSourceTable & " as a"
        strSQLTest = strSQLTest & "     inner join tblUserD" & rStrSourceTable & " as b on a.intUserID = b.intUserID "
        strSQLTest = strSQLTest & " Where (Ltrim(Rtrim(b.ncharEmployeeID)) in (@employeeid) or @employeeid is null) and "
        strSQLTest = strSQLTest & "       (a.ncharName like @employeename or @employeename is null)  " 'and "
        'strSQLTest = strSQLTest & "       " & objSystemAccess.Access_StatusField & " <> @inactivestatus "
      ElseIf objSystemAccess.Navigate_Url.Contains("HDPUserBrowse.aspx") Then
        strSQLTest = ""
        strSQLTest = strSQLTest & " Select a.intRequesterID as UserID, c.ncharLoginName, b.ncharEmployeeID, a." & objSystemAccess.Access_StatusField & " from tblRequesterM" & rStrSourceTable & " as a "
        strSQLTest = strSQLTest & "     inner join tblRequesterD" & rStrSourceTable & " as b on a.intRequesterID = b.intRequesterID "
        strSQLTest = strSQLTest & "     inner join tblRequesterLogin" & rStrSourceTable & " as c on a.intRequesterID = c.intRequesterID "
        strSQLTest = strSQLTest & " Where (Ltrim(Rtrim(b.ncharEmployeeID)) in (@employeeid) or @employeeid is null) and "
        strSQLTest = strSQLTest & "       (a.ncharRequesterName like @employeename or @employeename is null)  " 'and "
        'strSQLTest = strSQLTest & "       " & objSystemAccess.Access_StatusField & " <> @inactivestatus "
        strSQLTest = strSQLTest & " UNION "
        strSQLTest = strSQLTest & " Select a.intTechnicianID as UserID, c.ncharTechnicianName, b.ncharEmployeeID, a." & objSystemAccess.Access_StatusField & " from tblTechnicianM" & rStrSourceTable & " as a "
        strSQLTest = strSQLTest & "     inner join tblTechnicianD" & rStrSourceTable & " as b on a.intTechnicianID = b.intTechnicianID "
        strSQLTest = strSQLTest & "     inner join tblTechnicianLogin" & rStrSourceTable & " as c on a.intTechnicianID = c.intTechnicianID "
        strSQLTest = strSQLTest & " Where (Ltrim(Rtrim(b.ncharEmployeeID)) in (@employeeid) or @employeeid is null)and "
        strSQLTest = strSQLTest & "       (a.ncharName like @employeename or @employeename is null)  " 'and "
        'strSQLTest = strSQLTest & "       " & objSystemAccess.Access_StatusField & " <> @inactivestatus "
      Else
        Continue For
      End If

      sqlCmdTest.CommandText = strSQLTest
      sqlCmdTest.Parameters.Clear()
      sqlCmdTest.Parameters.AddWithValue("@system_code", objSystemAccess.System_Code)
      sqlCmdTest.Parameters.AddWithValue("@employeeid", IIf(rStrEmployeeID = "", DBNull.Value, rStrEmployeeID))
      sqlCmdTest.Parameters.AddWithValue("@employeename", "%" & rStrEmployeeName & "%")
      sqlCmdTest.Parameters.AddWithValue("@inactivestatus", objSystemAccess.Access_StatusInactiveValue)

      sqlReaderTest = sqlCmdTest.ExecuteReader()

      If sqlReaderTest.Read() Then

        blnFound = True
        If Not (sqlReaderTest.GetValue(sqlReaderTest.GetOrdinal("UserID")).Equals(DBNull.Value)) Then
          If sqlReaderTest.GetDataTypeName(0) = "int" Then
            objSystemAccess.User_ID_Value = sqlReaderTest.GetInt32(sqlReaderTest.GetOrdinal("UserID"))
          Else
            objSystemAccess.User_ID_Value = sqlReaderTest.GetString(sqlReaderTest.GetOrdinal("UserID"))
          End If

        End If
        If rStrSourceTable = GeneralManager.GetTemporaryTable Then
          If objSystemAccess.Access_TableName.Contains(GeneralManager.GetTemporaryTable) = False Then
            objSystemAccess.Access_TableName = objSystemAccess.Access_TableName + GeneralManager.GetTemporaryTable
          End If
        End If
        lstSystemAccessResult.Add(objSystemAccess)
      Else
        blnFound = True
        'objSystemAccess.User_ID_Value = ""
        lstSystemAccessResult.Add(objSystemAccess)
      End If
      sqlReaderTest.Close()

      conSQLTest.Close()
      conSQLTest.Dispose()
    Next
    If blnFound = False Then
      lstSystemAccessResult = New List(Of SystemAccess)
    End If
    'End If

    Return lstSystemAccessResult
  End Function

  Public Shared Function GetSystemAccessS(ByVal rStrCompanyCode As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of SystemAccess) 'ok

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds system access records.                                     ---
    '-----------------------------------------------------------------------------------------

    Dim objSystemAccess As SystemAccess
    Dim objSystemAccessResult As SystemAccess
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim lstSystemAccess As List(Of SystemAccess) = New List(Of SystemAccess)
    Dim lstSystemAccessResult As List(Of SystemAccess) = New List(Of SystemAccess)
    Dim strSQL As String = ""
    Dim i As Integer = 0
    Dim j As Integer = 0
    Dim blnFound As Boolean = False
    If rStrUserID = "" Then Return lstSystemAccessResult
    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "SELECT a.Company_Code, a.System_Code ,a.System_Description ,a.System_CompanyName,a.Conn_ServerName, a.System_Owner, "
      strSQL = strSQL & "       a.Conn_DatabaseName,a.Conn_UserID,a.Conn_Password,a.Access_TableName, "
      strSQL = strSQL & "       a.Access_UserIDField,a.Access_StatusField,a.Access_StatusInactiveValue, "
      strSQL = strSQL & "       a.Remark,a.Status, b.Description as Status_Description, a.UserID_Format, "
      strSQL = strSQL & "       a.Created_By,c.User_Name as Created_ByName,a.Creation_Date, "
      strSQL = strSQL & "       a.LastUpdated_By,d.User_Name as LastUpdated_ByName,a.LastUpdated_Date, a.Navigate_URL "
      strSQL = strSQL & "From   Master_System as a "
      strSQL = strSQL & "         left join SYS_MasterStatus b on b.Code = a.Status and b.Culture_Code = @culture_code "
      strSQL = strSQL & "         left join User_Head c on c.user_ID = a.Created_By "
      strSQL = strSQL & "         left join User_Head d on d.user_ID = a.LastUpdated_By "
      strSQL = strSQL & "Where  (a.Status = @status ) and "
      strSQL = strSQL & "       (a.Company_Code = @company_code) "
      strSQL = strSQL & "Order  By " & SystemAccessDB.GetSystemAccessTableSortBy(rStrSort) & " "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@status", GeneralManager.GetStatusActive)
      sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objSystemAccess = New SystemAccess()
        objSystemAccess.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
        objSystemAccess.System_Code = sqlReader.GetString(sqlReader.GetOrdinal("System_Code"))
        objSystemAccess.System_Description = sqlReader.GetString(sqlReader.GetOrdinal("System_Description"))
        'objSystemAccess.System_Description = sqlReader.GetString(sqlReader.GetOrdinal("System_Description"))
        objSystemAccess.System_CompanyName = sqlReader.GetString(sqlReader.GetOrdinal("System_CompanyName"))

        objSystemAccess.Conn_ServerName = sqlReader.GetString(sqlReader.GetOrdinal("Conn_ServerName"))
        objSystemAccess.Conn_DatabaseName = sqlReader.GetString(sqlReader.GetOrdinal("Conn_DatabaseName"))
        objSystemAccess.Conn_UserId = sqlReader.GetString(sqlReader.GetOrdinal("Conn_UserID"))
        objSystemAccess.Conn_Password = SystemAccessManager.GetPasswordDecryption(sqlReader.GetString(sqlReader.GetOrdinal("Conn_Password")), "SAM@ICOF.")

        objSystemAccess.Access_TableName = sqlReader.GetString(sqlReader.GetOrdinal("Access_TableName"))
        objSystemAccess.Access_UserIDField = sqlReader.GetString(sqlReader.GetOrdinal("Access_UserIDField"))
        objSystemAccess.Access_StatusField = sqlReader.GetString(sqlReader.GetOrdinal("Access_StatusField"))
        objSystemAccess.Access_StatusInactiveValue = sqlReader.GetString(sqlReader.GetOrdinal("Access_StatusInactiveValue"))
        objSystemAccess.Navigate_Url = sqlReader.GetString(sqlReader.GetOrdinal("Navigate_URL"))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Remark")).Equals(DBNull.Value)) Then
          objSystemAccess.Remark = sqlReader.GetString(sqlReader.GetOrdinal("Remark"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("System_Owner")).Equals(DBNull.Value)) Then
          objSystemAccess.System_Owner = sqlReader.GetString(sqlReader.GetOrdinal("System_Owner"))
        End If
        objSystemAccess.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))

        If (sqlReader.GetValue(sqlReader.GetOrdinal("Status_Description")).Equals(DBNull.Value)) Then
          objSystemAccess.Status_Description = ""
        Else
          objSystemAccess.Status_Description = sqlReader.GetString(sqlReader.GetOrdinal("Status_Description"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("UserID_Format")).Equals(DBNull.Value)) Then
          objSystemAccess.UserID_Format = sqlReader.GetString(sqlReader.GetOrdinal("UserID_Format"))
        End If
        objSystemAccess.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
        If (sqlReader.GetValue(sqlReader.GetOrdinal("Created_ByName")).Equals(DBNull.Value)) Then
          objSystemAccess.Created_ByName = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
        Else
          objSystemAccess.Created_ByName = sqlReader.GetString(sqlReader.GetOrdinal("Created_ByName"))
        End If
        If (sqlReader.GetValue(sqlReader.GetOrdinal("Creation_Date")).Equals(DBNull.Value)) Then
          objSystemAccess.Creation_Date = ""
        Else
          objSystemAccess.Creation_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
        End If
        objSystemAccess.LastUpdated_By = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
        If (sqlReader.GetValue(sqlReader.GetOrdinal("LastUpdated_ByName")).Equals(DBNull.Value)) Then
          objSystemAccess.LastUpdated_ByName = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
        Else
          objSystemAccess.LastUpdated_ByName = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_ByName"))
        End If

        If (sqlReader.GetValue(sqlReader.GetOrdinal("LastUpdated_Date")).Equals(DBNull.Value)) Then
          objSystemAccess.LastUpdated_Date = ""
        Else
          objSystemAccess.LastUpdated_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("LastUpdated_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
        End If

        lstSystemAccess.Add(objSystemAccess)
      End While
      sqlReader.Close()
      Dim strOtherUserID As String = ""

      Dim objEmployee As Employee = EmployeeManager.GetEmployeeInformation(rStrUserID, rObjMessage)
      If Not objEmployee Is Nothing Then
        If objEmployee.Pseudo_ID <> "" Then
          If objEmployee.Pseudo_ID.ToUpper = rStrUserID.ToUpper Then
            strOtherUserID = objEmployee.Employee_ID
          Else
            strOtherUserID = objEmployee.Pseudo_ID
          End If
        End If
      Else
        Return lstSystemAccessResult
      End If

      For i = 0 To lstSystemAccess.Count - 1

        objSystemAccess = lstSystemAccess.Item(i)
        'objSystemAccess.Conn_Status = GetUserLoginExists(rStrUserID, strOtherUserID, objSystemAccess)
        Dim strResult As String = "NOT FOUND"
        Dim conSQLTest As SqlConnection
        Dim strConnection As String = ""
        Dim sqlCmdTest As SqlCommand
        Dim strSQLTest As String = ""
        Dim sqlReaderTest As SqlDataReader
        strConnection = GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password)
        If SystemAccessManager.TestDatabaseConnection(objSystemAccess) = Resources.Caption.Failed Then Continue For
        conSQLTest = New SqlConnection(strConnection)

        conSQLTest.Open()

        sqlCmdTest = New SqlCommand()
        sqlCmdTest.Connection = conSQLTest
        If objSystemAccess.Navigate_Url.Contains("RCSUserBrowse.aspx") Then
          strSQLTest = ""
          strSQLTest = strSQLTest & " Select a.ncharAccountName, a.nvarcharUserID, b.ncharEmployeeID, a." & objSystemAccess.Access_StatusField & " from tblUserM a"
          strSQLTest = strSQLTest & "     inner join tblUserD as b on a.intUserID = b.intUserID "
          If strOtherUserID.Trim = "" Then
            strSQLTest = strSQLTest & " Where Ltrim(Rtrim(b.ncharEmployeeID)) in (@userid)"
          Else
            strSQLTest = strSQLTest & " Where Ltrim(Rtrim(b.ncharEmployeeID)) in (@userid,@pseudoid)"
          End If

        ElseIf objSystemAccess.Navigate_Url.Contains("ExternalUserBrowse.aspx") Then
          strSQLTest = ""
          strSQLTest = strSQLTest & " Select " & objSystemAccess.Access_UserIDField & ", " & objSystemAccess.Access_StatusField & " from " & objSystemAccess.Access_TableName
          If strOtherUserID.Trim = "" Then
            strSQLTest = strSQLTest & " Where (Ltrim(Rtrim(" & objSystemAccess.Access_UserIDField & ")) in (@userid) or Ltrim(Rtrim(Emp_ID)) in (@userid)) and System_Code = @system_code"
          Else
            strSQLTest = strSQLTest & " Where (Ltrim(Rtrim(" & objSystemAccess.Access_UserIDField & ")) in (@userid,@pseudoid) or Ltrim(Rtrim(Emp_ID)) in (@userid,@pseudoid)) and System_Code = @system_code"
          End If

        ElseIf objSystemAccess.Navigate_Url.Contains("HDPUserBrowse.aspx") Then
          strSQLTest = ""

          strSQLTest = strSQLTest & " Select c.ncharLoginName, b.ncharEmployeeID, a." & objSystemAccess.Access_StatusField & ", 'R' as LoginType from tblRequesterM a "

          strSQLTest = strSQLTest & "     inner join tblRequesterD as b on a.intRequesterID = b.intRequesterID "
          strSQLTest = strSQLTest & "     inner join tblRequesterLogin as c on a.intRequesterID = c.intRequesterID "
          If strOtherUserID.Trim = "" Then
            strSQLTest = strSQLTest & " Where Ltrim(Rtrim(b.ncharEmployeeID)) in (@userid)"
          Else
            strSQLTest = strSQLTest & " Where Ltrim(Rtrim(b.ncharEmployeeID)) in (@userid,@pseudoid)"
          End If
          strSQLTest = strSQLTest & " UNION "
          strSQLTest = strSQLTest & " Select c.ncharTechnicianName, b.ncharEmployeeID, a." & objSystemAccess.Access_StatusField & ", 'T' as LoginType from tblTechnicianM a "
          strSQLTest = strSQLTest & "     inner join tblTechnicianD as b on a.intTechnicianID = b.intTechnicianID "
          strSQLTest = strSQLTest & "     inner join tblTechnicianLogin as c on a.intTechnicianID = c.intTechnicianID "
          If strOtherUserID.Trim = "" Then
            strSQLTest = strSQLTest & " Where Ltrim(Rtrim(b.ncharEmployeeID)) in (@userid)"
          Else
            strSQLTest = strSQLTest & " Where Ltrim(Rtrim(b.ncharEmployeeID)) in (@userid,@pseudoid)"
          End If

        Else
          strSQLTest = ""
          strSQLTest = strSQLTest & " Select " & objSystemAccess.Access_UserIDField & ", " & objSystemAccess.Access_StatusField & " from " & objSystemAccess.Access_TableName
          If strOtherUserID.Trim = "" Then
            strSQLTest = strSQLTest & " Where (Ltrim(Rtrim(" & objSystemAccess.Access_UserIDField & ")) in (@userid) or Ltrim(Rtrim(Emp_ID)) in (@userid))"
          Else
            strSQLTest = strSQLTest & " Where (Ltrim(Rtrim(" & objSystemAccess.Access_UserIDField & ")) in (@userid,@pseudoid) or Ltrim(Rtrim(Emp_ID)) in (@userid,@pseudoid))"
          End If

        End If


        sqlCmdTest.CommandText = strSQLTest
        sqlCmdTest.Parameters.Clear()
        sqlCmdTest.Parameters.AddWithValue("@system_code", objSystemAccess.System_Code)
        sqlCmdTest.Parameters.AddWithValue("@userid", rStrUserID.Trim)
        sqlCmdTest.Parameters.AddWithValue("@pseudoid", strOtherUserID.Trim)

        sqlReaderTest = sqlCmdTest.ExecuteReader()

        While sqlReaderTest.Read()
          objSystemAccessResult = New SystemAccess(objSystemAccess)
          If objSystemAccess.Navigate_Url.Contains("RCSUserBrowse.aspx") Then
            If (sqlReaderTest.GetValue(sqlReaderTest.GetOrdinal("nvarcharUserID")).Equals(DBNull.Value)) Then
              objSystemAccessResult.User_ID_Value = sqlReaderTest.GetString(sqlReaderTest.GetOrdinal("ncharEmployeeID"))
            Else
              objSystemAccessResult.User_ID_Value = sqlReaderTest.GetString(sqlReaderTest.GetOrdinal("nvarcharUserID"))
              If objSystemAccessResult.User_ID_Value = "" Then
                objSystemAccessResult.User_ID_Value = sqlReaderTest.GetString(sqlReaderTest.GetOrdinal("ncharEmployeeID"))
              End If
            End If
          ElseIf objSystemAccess.Navigate_Url.Contains("HDPUserBrowse.aspx") Then
            objSystemAccessResult.User_ID_Value = sqlReaderTest.GetString(sqlReaderTest.GetOrdinal("ncharLoginName"))
            If sqlReaderTest.GetString(sqlReaderTest.GetOrdinal("LoginType")) = "R" Then
              If sqlReaderTest.GetString(sqlReaderTest.GetOrdinal("ncharEmployeeID")) <> sqlReaderTest.GetString(sqlReaderTest.GetOrdinal("ncharLoginName")) And sqlReaderTest.GetString(sqlReaderTest.GetOrdinal("ncharEmployeeID")).Trim <> "" Then
                objSystemAccessResult.User_ID_Value = sqlReaderTest.GetString(sqlReaderTest.GetOrdinal("ncharEmployeeID"))
              End If
            End If
            'If objSystemAccess.UserID_Format = "2" Then
            '  If sqlReaderTest.GetString(sqlReaderTest.GetOrdinal("ncharEmployeeID")) <> sqlReaderTest.GetString(sqlReaderTest.GetOrdinal("ncharLoginName")) Then
            '    objSystemAccessResult.User_ID_Value = sqlReaderTest.GetString(sqlReaderTest.GetOrdinal("ncharEmployeeID"))
            '    'objSystemAccessResult.System_Description = objSystemAccessResult.System_Description & " (handler)"

            '  End If
            '  For j = 0 To lstSystemAccessResult.Count - 1
            '    If lstSystemAccessResult(j).System_Code = objSystemAccess.System_Code And lstSystemAccessResult(j).Employee_ID.Trim = objSystemAccess.Employee_ID.Trim Then
            '      Continue While
            '    End If
            '  Next
            'End If
          Else
            objSystemAccessResult.User_ID_Value = sqlReaderTest.GetString(sqlReaderTest.GetOrdinal(objSystemAccess.Access_UserIDField))
          End If

          strResult = Resources.Caption.Failed
          blnFound = True
          lstSystemAccessResult.Add(objSystemAccessResult)
        End While
        sqlReaderTest.Close()

        conSQLTest.Close()
        conSQLTest.Dispose()
      Next
      If blnFound = False Then
        lstSystemAccessResult = New List(Of SystemAccess)
      End If
    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingSystemAccess"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return lstSystemAccessResult

  End Function

  Public Shared Sub UpdateSystemAccess(ByVal rObjSystemAccess As SystemAccess, ByVal rStrEffectiveDate As String, ByVal rStrEffectiveTime As String, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section update system access record.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim strSQL As String = ""
    Dim strConnection As String = ""

    Dim conSQLLocked As SqlConnection
    Dim sqlCmdLocked As SqlCommand

    conSQLLocked = New SqlConnection(GeneralManager.GetConnectionString)
    conSQLLocked.Open()
    Dim trnSQLLocked = conSQLLocked.BeginTransaction()

    strConnection = strConnection & "Server   =" & rObjSystemAccess.Conn_ServerName & ";"
    strConnection = strConnection & "Database =" & rObjSystemAccess.Conn_DatabaseName & ";"
    strConnection = strConnection & "User ID  =" & rObjSystemAccess.Conn_UserId & ";"
    strConnection = strConnection & "Password =" & rObjSystemAccess.Conn_Password & ";"
    strConnection = strConnection & "Trusted_Connection=False "


    conSQL = New SqlConnection(strConnection)
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      strSQL = ""
      strSQL = strSQL & " Select * from " & rObjSystemAccess.Access_TableName
      strSQL = strSQL & " Where Ltrim(Rtrim(" & rObjSystemAccess.Access_UserIDField & ")) = @userid "

      sqlCmd.CommandText = strSQL
      sqlCmd.Transaction = trnSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@userid", rObjSystemAccess.User_ID_Value)
      If trnSQL Is Nothing Then
        sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)
      Else
        sqlReader = sqlCmd.ExecuteReader(CommandBehavior.Default)
      End If

      While sqlReader.Read()
        rObjSystemAccess.Status_Value = sqlReader.GetValue(sqlReader.GetOrdinal(rObjSystemAccess.Access_StatusField))
      End While
      If rObjSystemAccess.Status_Value = "True" Then
        rObjSystemAccess.Status_Value = "1"
      ElseIf rObjSystemAccess.Status_Value = "False" Then
        rObjSystemAccess.Status_Value = "0"
      End If
      sqlReader.Close()


      'sqlCmd = New SqlCommand()
      'sqlCmd.Connection = conSQL
      'sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      'sqlCmd.Transaction = trnSQL

      ''------------------------------------------------------------------------------------------------
      'strSQL = ""
      'strSQL = strSQL & " Update " & rObjSystemAccess.Access_TableName
      'strSQL = strSQL & " Set " & rObjSystemAccess.Access_StatusField & " = @inactive_status"
      'strSQL = strSQL & " Where Ltrim(Rtrim(" & rObjSystemAccess.Access_UserIDField & ")) = @userid "

      ''------------------------------------------------------------------------------------------------

      'sqlCmd.CommandText = strSQL
      'sqlCmd.Parameters.Clear()
      'sqlCmd.Parameters.AddWithValue("@userid", rObjSystemAccess.User_ID_Value)
      'sqlCmd.Parameters.AddWithValue("@inactive_status", rObjSystemAccess.Access_StatusInactiveValue)
      'sqlCmd.ExecuteNonQuery()

      If rObjSystemAccess.Navigate_Url.Contains("IFUNDUserBrowse.aspx") Then
        Dim objIFUNDTemp As IFUND = New IFUND()
        objIFUNDTemp = IFUNDManager.GetUser(rObjSystemAccess.System_Code, GeneralManager.GetTemporaryTable, rObjSystemAccess.User_ID_Value, rObjMessage)
        If Not objIFUNDTemp Is Nothing Then
          If objIFUNDTemp.User_ID <> "" Then
            objIFUNDTemp.Source_Table_Type = GeneralManager.GetTemporaryTable
            IFUNDManager.DeleteUser(objIFUNDTemp, False)
          End If
        End If
        Dim objIFUND As IFUND
        objIFUND = IFUNDManager.GetUser(rObjSystemAccess.System_Code, "", rObjSystemAccess.User_ID_Value, rObjMessage)
        If Not objIFUND Is Nothing Then
          objIFUND.Status_User = rObjSystemAccess.Access_StatusInactiveValue
          objIFUND.Effective_Date = rStrEffectiveDate
          objIFUND.Effective_Time = rStrEffectiveTime
          objIFUND.Company_Code = GeneralManager.GetCurrentCompanyCode
          rObjMessage = IFUNDManager.DeleteUser(objIFUND, True)
        End If
      ElseIf rObjSystemAccess.Navigate_Url.Contains("ACMSUserBrowse.aspx") Then
        Dim objACMSTemp As ACMS = New ACMS()
        objACMSTemp = ACMSManager.GetUser(rObjSystemAccess.System_Code, GeneralManager.GetTemporaryTable, rObjSystemAccess.User_ID_Value, rObjMessage)
        If Not objACMSTemp Is Nothing Then
          If objACMSTemp.User_ID <> "" Then
            objACMSTemp.Source_Table_Type = GeneralManager.GetTemporaryTable
            ACMSManager.DeleteUser(objACMSTemp, False)
          End If
        End If
        Dim objACMS As ACMS
        objACMS = ACMSManager.GetUser(rObjSystemAccess.System_Code, "", rObjSystemAccess.User_ID_Value, rObjMessage)
        If Not objACMS Is Nothing Then
          objACMS.Deleted = rObjSystemAccess.Access_StatusInactiveValue
          objACMS.Effective_Date = rStrEffectiveDate
          objACMS.Effective_Time = rStrEffectiveTime
          objACMS.Company_Code = GeneralManager.GetCurrentCompanyCode
          rObjMessage = ACMSManager.DeleteUser(objACMS, True)
        End If
      ElseIf rObjSystemAccess.Navigate_Url.Contains("CFSUserBrowse.aspx") Then
        Dim objCFSTemp As CFS = New CFS()
        objCFSTemp = CFSManager.GetUser(rObjSystemAccess.System_Code, GeneralManager.GetTemporaryTable, rObjSystemAccess.User_ID_Value, rObjMessage)
        If Not objCFSTemp Is Nothing Then
          If objCFSTemp.User_ID <> "" Then
            objCFSTemp.Source_Table_Type = GeneralManager.GetTemporaryTable
            CFSManager.DeleteUser(objCFSTemp, False)
          End If
        End If
        Dim objCFS As CFS
        objCFS = CFSManager.GetUser(rObjSystemAccess.System_Code, "", rObjSystemAccess.User_ID_Value, rObjMessage)
        If Not objCFS Is Nothing Then
          objCFS.Status_User = rObjSystemAccess.Access_StatusInactiveValue
          objCFS.Effective_Date = rStrEffectiveDate
          objCFS.Effective_Time = rStrEffectiveTime
          objCFS.Company_Code = GeneralManager.GetCurrentCompanyCode
          rObjMessage = CFSManager.DeleteUser(objCFS, True)
        End If
      ElseIf rObjSystemAccess.Navigate_Url.Contains("CLSUserBrowse.aspx") Then
        Dim objCLSTemp As CLS = New CLS()
        objCLSTemp = CLSManager.GetUser(rObjSystemAccess.System_Code, GeneralManager.GetTemporaryTable, rObjSystemAccess.User_ID_Value, rObjMessage)
        If Not objCLSTemp Is Nothing Then
          If objCLSTemp.User_ID <> "" Then
            objCLSTemp.Source_Table_Type = GeneralManager.GetTemporaryTable
            CLSManager.DeleteUser(objCLSTemp, False)
          End If
        End If
        Dim objCLS As CLS
        objCLS = CLSManager.GetUser(rObjSystemAccess.System_Code, "", rObjSystemAccess.User_ID_Value, rObjMessage)
        If Not objCLS Is Nothing Then
          objCLS.Status_User = rObjSystemAccess.Access_StatusInactiveValue
          objCLS.Effective_Date = rStrEffectiveDate
          objCLS.Effective_Time = rStrEffectiveTime
          objCLS.Company_Code = GeneralManager.GetCurrentCompanyCode
          rObjMessage = CLSManager.DeleteUser(objCLS, True)
        End If
      ElseIf rObjSystemAccess.Navigate_Url.Contains("CMSUserBrowse.aspx") Then
        Dim objCMSTemp As CMS = New CMS()
        objCMSTemp = CMSManager.GetUser(rObjSystemAccess.System_Code, GeneralManager.GetTemporaryTable, rObjSystemAccess.User_ID_Value, rObjMessage)
        If Not objCMSTemp Is Nothing Then
          If objCMSTemp.User_ID <> "" Then
            objCMSTemp.Source_Table_Type = GeneralManager.GetTemporaryTable
            CMSManager.DeleteUser(objCMSTemp, False)
          End If
        End If
        Dim objCMS As CMS
        objCMS = CMSManager.GetUser(rObjSystemAccess.System_Code, "", rObjSystemAccess.User_ID_Value, rObjMessage)
        If Not objCMS Is Nothing Then
          objCMS.Deleted = rObjSystemAccess.Access_StatusInactiveValue
          objCMS.Effective_Date = rStrEffectiveDate
          objCMS.Effective_Time = rStrEffectiveTime
          objCMS.Company_Code = GeneralManager.GetCurrentCompanyCode
          rObjMessage = CMSManager.DeleteUser(objCMS, True)
        End If
      ElseIf rObjSystemAccess.Navigate_Url.Contains("ExternalUserBrowse.aspx") Then
        Dim objExternalTemp As External = New External()
        objExternalTemp = ExternalManager.GetUser(rObjSystemAccess.System_Code, GeneralManager.GetTemporaryTable, rObjSystemAccess.User_ID_Value, rObjMessage)
        If Not objExternalTemp Is Nothing Then
          If objExternalTemp.User_ID <> "" Then
            objExternalTemp.Source_Table_Type = GeneralManager.GetTemporaryTable
            ExternalManager.DeleteUser(objExternalTemp, False)
          End If
        End If
        Dim objExternal As External
        objExternal = ExternalManager.GetUser(rObjSystemAccess.System_Code, "", rObjSystemAccess.User_ID_Value, rObjMessage)
        If Not objExternal Is Nothing Then
          objExternal.Status_User = rObjSystemAccess.Access_StatusInactiveValue
          objExternal.Effective_Date = rStrEffectiveDate
          objExternal.Effective_Time = rStrEffectiveTime
          objExternal.Company_Code = GeneralManager.GetCurrentCompanyCode
          rObjMessage = ExternalManager.DeleteUser(objExternal, True)
        End If
      ElseIf rObjSystemAccess.Navigate_Url.Contains("FPSUserBrowse.aspx") Then
        Dim objFPSTemp As FPS = New FPS()
        objFPSTemp = FPSManager.GetUser(rObjSystemAccess.System_Code, GeneralManager.GetTemporaryTable, rObjSystemAccess.User_ID_Value, rObjMessage)
        If Not objFPSTemp Is Nothing Then
          If objFPSTemp.User_ID <> "" Then
            objFPSTemp.Source_Table_Type = GeneralManager.GetTemporaryTable
            FPSManager.DeleteUser(objFPSTemp, False)
          End If
        End If
        Dim objFPS As FPS
        objFPS = FPSManager.GetUser(rObjSystemAccess.System_Code, "", rObjSystemAccess.User_ID_Value, rObjMessage)
        If Not objFPS Is Nothing Then
          objFPS.Status_User = rObjSystemAccess.Access_StatusInactiveValue
          objFPS.Effective_Date = rStrEffectiveDate
          objFPS.Effective_Time = rStrEffectiveTime
          objFPS.Company_Code = GeneralManager.GetCurrentCompanyCode
          rObjMessage = FPSManager.DeleteUser(objFPS, True)
        End If

      ElseIf rObjSystemAccess.Navigate_Url.Contains("ICPUserBrowse.aspx") Then
        Dim objICPTemp As ICP = New ICP()
        objICPTemp = ICPManager.GetUser(rObjSystemAccess.System_Code, GeneralManager.GetTemporaryTable, rObjSystemAccess.User_ID_Value, rObjMessage)
        If Not objICPTemp Is Nothing Then
          If objICPTemp.User_ID <> "" Then
            objICPTemp.Source_Table_Type = GeneralManager.GetTemporaryTable
            ICPManager.DeleteUser(objICPTemp, False)
          End If
        End If
        Dim objICP As ICP
        objICP = ICPManager.GetUser(rObjSystemAccess.System_Code, "", rObjSystemAccess.User_ID_Value, rObjMessage)
        If Not objICP Is Nothing Then
          objICP.Inactive = rObjSystemAccess.Access_StatusInactiveValue
          objICP.Effective_Date = rStrEffectiveDate
          objICP.Effective_Time = rStrEffectiveTime
          objICP.Company_Code = GeneralManager.GetCurrentCompanyCode
          rObjMessage = ICPManager.DeleteUser(objICP, True)
        End If
      ElseIf rObjSystemAccess.Navigate_Url.Contains("RMIUserBrowse.aspx") Then
        Dim objRMITemp As RMI = New RMI()
        objRMITemp = RMIManager.GetUser(rObjSystemAccess.System_Code, GeneralManager.GetTemporaryTable, rObjSystemAccess.User_ID_Value, rObjMessage)
        If Not objRMITemp Is Nothing Then
          If objRMITemp.User_ID <> "" Then
            objRMITemp.Source_Table_Type = GeneralManager.GetTemporaryTable
            RMIManager.DeleteUser(objRMITemp, False)
          End If
        End If
        Dim objRMI As RMI
        objRMI = RMIManager.GetUser(rObjSystemAccess.System_Code, "", rObjSystemAccess.User_ID_Value, rObjMessage)
        If Not objRMI Is Nothing Then
          objRMI.Status_User = rObjSystemAccess.Access_StatusInactiveValue
          objRMI.Effective_Date = rStrEffectiveDate
          objRMI.Effective_Time = rStrEffectiveTime
          objRMI.Company_Code = GeneralManager.GetCurrentCompanyCode
          rObjMessage = RMIManager.DeleteUser(objRMI, True)
        End If
      ElseIf rObjSystemAccess.Navigate_Url.Contains("ICTSUserBrowse.aspx") Then
        Dim objUserTemp As ICTS = New ICTS()
        objUserTemp = ICTSManager.GetUser(rObjSystemAccess.System_Code, GeneralManager.GetTemporaryTable, rObjSystemAccess.User_ID_Value, rObjMessage)
        If Not objUserTemp Is Nothing Then
          If objUserTemp.User_ID <> "" Then
            objUserTemp.Source_Table_Type = GeneralManager.GetTemporaryTable
            ICTSManager.DeleteUser(objUserTemp, False)
          End If
        End If
        Dim objUser As ICTS = ICTSManager.GetUser(rObjSystemAccess.System_Code, "", rObjSystemAccess.User_ID_Value, rObjMessage)
        If Not objUser Is Nothing Then
          objUser.Status = rObjSystemAccess.Access_StatusInactiveValue
          objUser.Effective_Date = rStrEffectiveDate
          objUser.Effective_Time = rStrEffectiveTime
          objUser.Company_Code = GeneralManager.GetCurrentCompanyCode
          rObjMessage = ICTSManager.DeleteUser(objUser, True)
        End If

      ElseIf rObjSystemAccess.Navigate_Url.Contains("StandardUserBrowse.aspx") Then
        Dim objStandardTemp As StandardUser = New StandardUser()
        objStandardTemp = StandardUserManager.GetUser(rObjSystemAccess.System_Code, GeneralManager.GetTemporaryTable, rObjSystemAccess.User_ID_Value, rObjMessage)
        If Not objStandardTemp Is Nothing Then
          If objStandardTemp.User_ID <> "" Then
            objStandardTemp.Source_Table_Type = GeneralManager.GetTemporaryTable
            StandardUserManager.DeleteUser(objStandardTemp, False)
          End If
        End If
        Dim objStandard As StandardUser

        objStandard = StandardUserManager.GetUser(rObjSystemAccess.System_Code, "", rObjSystemAccess.User_ID_Value, rObjMessage)
        If Not objStandard Is Nothing Then
          objStandard.Status = rObjSystemAccess.Access_StatusInactiveValue
          objStandard.Effective_Date = rStrEffectiveDate
          objStandard.Effective_Time = rStrEffectiveTime
          objStandard.Company_Code = GeneralManager.GetCurrentCompanyCode
          rObjMessage = StandardUserManager.DeleteUser(objStandard, True)
        End If

      ElseIf rObjSystemAccess.Navigate_Url.Contains("RCSUserBrowse.aspx") Then
        Dim objRCSTemp As RCS = New RCS()
        objRCSTemp = RCSManager.GetUser(rObjSystemAccess.System_Code, GeneralManager.GetTemporaryTable, rObjSystemAccess.User_ID_Value, rObjMessage)
        If Not objRCSTemp Is Nothing Then
          If objRCSTemp.User_ID <> 0 Then
            objRCSTemp.Source_Table_Type = GeneralManager.GetTemporaryTable
            RCSManager.DeleteUser(objRCSTemp, False)
          End If
        End If
        Dim objRCS As RCS
        objRCS = RCSManager.GetUser(rObjSystemAccess.System_Code, "", rObjSystemAccess.User_ID_Value, rObjMessage)
        If Not objRCS Is Nothing Then
          objRCS.Status_User = False
          objRCS.Effective_Date = rStrEffectiveDate
          objRCS.Effective_Time = rStrEffectiveTime
          objRCS.Company_Code = GeneralManager.GetCurrentCompanyCode
          rObjMessage = RCSManager.DeleteUser(objRCS, True)
          rObjSystemAccess.User_ID_Value = objRCS.User_Login_ID
          If objRCS.User_Login_ID = "" Then rObjSystemAccess.User_ID_Value = objRCS.Employee_ID
          If rObjSystemAccess.Remark.StartsWith("ADUser") Then
            rObjSystemAccess.User_ID_Value = objRCS.Account_Name
          ElseIf rObjSystemAccess.Remark.StartsWith("EmployeeID") Then
            rObjSystemAccess.User_ID_Value = objRCS.Employee_ID
          Else
            rObjSystemAccess.User_ID_Value = IIf(objRCS.User_Login_ID <> "", objRCS.User_Login_ID, objRCS.Employee_ID)
          End If
        End If

      ElseIf rObjSystemAccess.Navigate_Url.Contains("HDPUserBrowse.aspx") Then
        Dim strUserLoginID As String = rObjSystemAccess.User_ID_Value
        Dim objHDPTemp As HDP = New HDP()
        Dim intUserID As Integer = HDPManager.GetUserIDByLoginID(rObjSystemAccess.System_Code, rObjSystemAccess.User_ID_Value, rObjMessage)
        If rObjSystemAccess.UserID_Format = "2" Or intUserID = 0 Then
          intUserID = HDPManager.GetUserIDByEmployeeID(rObjSystemAccess.System_Code, rObjSystemAccess.User_ID_Value, rObjMessage)
        End If
        If intUserID <> 0 Then
          objHDPTemp = HDPManager.GetUser(rObjSystemAccess.System_Code, GeneralManager.GetTemporaryTable, intUserID, rObjMessage)
          If Not objHDPTemp Is Nothing Then
            If objHDPTemp.User_ID <> 0 Then
              objHDPTemp.Source_Table_Type = GeneralManager.GetTemporaryTable
              HDPManager.DeleteUser(objHDPTemp, False)
            End If
          End If
          Dim objHDP As HDP
          objHDP = HDPManager.GetUser(rObjSystemAccess.System_Code, "", intUserID, rObjMessage)
          If Not objHDP Is Nothing Then
            objHDP.Status_User = False
            objHDP.Effective_Date = rStrEffectiveDate
            objHDP.Effective_Time = rStrEffectiveTime
            objHDP.Company_Code = GeneralManager.GetCurrentCompanyCode
            rObjMessage = HDPManager.DeleteUser(objHDP, True)
            rObjSystemAccess.User_ID_Value = objHDP.User_Login_ID
            If objHDP.User_Login_ID = "" Then rObjSystemAccess.User_ID_Value = objHDP.Employee_ID
            If rObjSystemAccess.UserID_Format = "2" Then rObjSystemAccess.User_ID_Value = objHDP.Employee_ID
          End If

        End If

        intUserID = HDPManager.GetTechnicianIDByLoginID(rObjSystemAccess.System_Code, strUserLoginID, rObjMessage)
        If intUserID <> 0 Then
          objHDPTemp = HDPManager.GetTechnician(rObjSystemAccess.System_Code, GeneralManager.GetTemporaryTable, intUserID, rObjMessage)
          If Not objHDPTemp Is Nothing Then
            If objHDPTemp.User_ID <> 0 Then
              objHDPTemp.Source_Table_Type = GeneralManager.GetTemporaryTable
              HDPManager.DeleteTechnician(objHDPTemp, False)
            End If
          End If
          Dim objHDP As HDP
          objHDP = HDPManager.GetTechnician(rObjSystemAccess.System_Code, "", intUserID, rObjMessage)
          If Not objHDP Is Nothing Then
            objHDP.Status_User = False
            objHDP.Effective_Date = rStrEffectiveDate
            objHDP.Effective_Time = rStrEffectiveTime
            objHDP.Company_Code = GeneralManager.GetCurrentCompanyCode
            rObjMessage = HDPManager.DeleteTechnician(objHDP, True)
            rObjSystemAccess.User_ID_Value = objHDP.User_Login_ID
            If objHDP.User_Login_ID = "" Then rObjSystemAccess.User_ID_Value = objHDP.Employee_ID
          End If
        End If

      ElseIf rObjSystemAccess.Navigate_Url.Contains("Standard2UserBrowse.aspx") Then
        Dim objUserTemp As Standard2 = Standard2Manager.GetUser(rObjSystemAccess.System_Code, GeneralManager.GetTemporaryTable, rObjSystemAccess.User_ID_Value, rObjMessage)
        If Not objUserTemp Is Nothing Then
          If objUserTemp.User_ID <> "" Then
            objUserTemp.Source_Table_Type = GeneralManager.GetTemporaryTable
            Standard2Manager.DeleteUser(objUserTemp, False)
          End If
        End If
        Dim objUser As Standard2 = Standard2Manager.GetUser(rObjSystemAccess.System_Code, "", rObjSystemAccess.User_ID_Value, rObjMessage)
        If Not objUser Is Nothing Then
          objUser.Status = rObjSystemAccess.Access_StatusInactiveValue
          objUser.Effective_Date = rStrEffectiveDate
          objUser.Effective_Time = rStrEffectiveTime
          rObjMessage = Standard2Manager.DeleteUser(objUser, True)
        End If
      End If

      'Dim lstApprovalItem As List(Of Approval) = New List(Of Approval)
      'lstApprovalItem = ApprovalManager.GetApprovalItems("", rObjSystemAccess.User_ID_Value, rObjMessage, "")
      'For i As Integer = 0 To lstApprovalItem.Count - 1
      '  ApprovalManager.DeleteApprovalItems(lstApprovalItem(i).Request_ID)
      'Next

      sqlCmdLocked = New SqlCommand()
      sqlCmdLocked.Connection = conSQLLocked
      sqlCmdLocked.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmdLocked.Transaction = trnSQLLocked

      '--- Insert / Update

      strSQL = ""
      strSQL = strSQL & "Insert Into History_Head ( "
      strSQL = strSQL & "  Unikey, "
      strSQL = strSQL & "  Company_Code, "
      strSQL = strSQL & "  System_Code, "
      strSQL = strSQL & "  Request_Type, "
      strSQL = strSQL & "  User_ID, "
      strSQL = strSQL & "  Status, "
      strSQL = strSQL & "  Effective_Date, "
      strSQL = strSQL & "  Request_ID, "
      strSQL = strSQL & "  Created_By, "
      strSQL = strSQL & "  Creation_Date) "
      strSQL = strSQL & "Values ( "
      strSQL = strSQL & "  (Select IsNull(Max(Unikey) + 1, 1) From History_Head), "
      strSQL = strSQL & "  @company_code, "
      strSQL = strSQL & "  @system_code, "
      strSQL = strSQL & "  @request_type, "
      strSQL = strSQL & "  @user_id, "
      strSQL = strSQL & "  @status, "
      strSQL = strSQL & "  @effective_date, "
      strSQL = strSQL & "  @request_id, "
      strSQL = strSQL & "  @created_by, "
      strSQL = strSQL & "  getdate() "
      strSQL = strSQL & ") "


      sqlCmdLocked.CommandText = strSQL
      sqlCmdLocked.Parameters.Clear()
      sqlCmdLocked.Parameters.AddWithValue("@company_code", rObjSystemAccess.Company_Code)
      sqlCmdLocked.Parameters.AddWithValue("@system_code", rObjSystemAccess.System_Code)
      sqlCmdLocked.Parameters.AddWithValue("@request_type", GeneralManager.GetRequestDisable)
      sqlCmdLocked.Parameters.AddWithValue("@user_id", rObjSystemAccess.User_ID_Value)
      sqlCmdLocked.Parameters.AddWithValue("@status", rObjSystemAccess.Status_Value)
      sqlCmdLocked.Parameters.AddWithValue("@request_id", rObjSystemAccess.Request_ID)
      sqlCmdLocked.Parameters.AddWithValue("@created_by", rObjSystemAccess.Created_By)
      sqlCmdLocked.Parameters.AddWithValue("@effective_date", rStrEffectiveDate & " " & rStrEffectiveTime)

      sqlCmdLocked.ExecuteNonQuery()
      trnSQLLocked.Commit()
      trnSQL.Commit()
    Catch ex As SqlException
      trnSQLLocked.Rollback()
      trnSQL.Rollback()
      If (ex.Number = 2627 Or ex.Number = 2601) Then
        rObjMessage.MsgCode = "DuplicationRecordServer"
        rObjMessage.MsgType = "W"
      Else
        rObjMessage.MsgCode = "UpdatingSystemAccess"
        rObjMessage.MsgType = "E"
      End If
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      trnSQLLocked.Dispose()
      conSQL.Close()
      conSQL.Dispose()
      trnSQL.Dispose()
      conSQL.Close()
      conSQL.Dispose()
    End Try
  End Sub

  Public Shared Sub DeleteSystemAccess(ByVal rObjSystemAccess As SystemAccess, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section update system access record.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""
    Dim strConnection As String = ""

    Dim conSQLLocked As SqlConnection
    Dim sqlCmdLocked As SqlCommand

    conSQLLocked = New SqlConnection(GeneralManager.GetConnectionString)
    conSQLLocked.Open()
    Dim trnSQLLocked = conSQLLocked.BeginTransaction()

    strConnection = strConnection & "Server   =" & rObjSystemAccess.Conn_ServerName & ";"
    strConnection = strConnection & "Database =" & rObjSystemAccess.Conn_DatabaseName & ";"
    strConnection = strConnection & "User ID  =" & rObjSystemAccess.Conn_UserId & ";"
    strConnection = strConnection & "Password =" & rObjSystemAccess.Conn_Password & ";"
    strConnection = strConnection & "Trusted_Connection=False "


    conSQL = New SqlConnection(strConnection)
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL

      '------------------------------------------------------------------------------------------------
      '---RELATED TABLE
      'IFUND
      'CLS
      'Standard

      If rObjSystemAccess.Navigate_Url.Contains("IFUNDUserBrowse.aspx") Then
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & " Delete tblCompUser "
        strSQL = strSQL & " Where UserID = @userid "

        sqlCmd.CommandText = strSQL
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.AddWithValue("@userid", rObjSystemAccess.User_ID_Value)
        sqlCmd.ExecuteNonQuery()
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & " Delete tblCompUser" & GeneralManager.GetTemporaryTable
        strSQL = strSQL & " Where UserID = @userid "

        sqlCmd.CommandText = strSQL
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.AddWithValue("@userid", rObjSystemAccess.User_ID_Value)
        sqlCmd.ExecuteNonQuery()
      ElseIf rObjSystemAccess.Navigate_Url.Contains("CLSUserBrowse.aspx") Then
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & " Delete tblGroupLinkCompUser "
        strSQL = strSQL & " Where UserName = @userid "

        sqlCmd.CommandText = strSQL
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.AddWithValue("@userid", rObjSystemAccess.User_ID_Value)
        sqlCmd.ExecuteNonQuery()

        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & " Delete tblGroupLinkCompUser" & GeneralManager.GetTemporaryTable
        strSQL = strSQL & " Where UserName = @userid "

        sqlCmd.CommandText = strSQL
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.AddWithValue("@userid", rObjSystemAccess.User_ID_Value)
        sqlCmd.ExecuteNonQuery()
      ElseIf rObjSystemAccess.Navigate_Url.Contains("StandardUserBrowse.aspx") Or rObjSystemAccess.Navigate_Url.Contains("ICTSUserBrowse.aspx") Then
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & " Delete User_Group "
        strSQL = strSQL & " Where User_ID = @userid "

        sqlCmd.CommandText = strSQL
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.AddWithValue("@userid", rObjSystemAccess.User_ID_Value)
        sqlCmd.ExecuteNonQuery()

        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & " Delete User_Group" & GeneralManager.GetTemporaryTable
        strSQL = strSQL & " Where User_ID = @userid "

        sqlCmd.CommandText = strSQL
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.AddWithValue("@userid", rObjSystemAccess.User_ID_Value)
        sqlCmd.ExecuteNonQuery()

        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & " Delete User_SectionOwner "
        strSQL = strSQL & " Where User_ID = @userid "

        sqlCmd.CommandText = strSQL
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.AddWithValue("@userid", rObjSystemAccess.User_ID_Value)
        sqlCmd.ExecuteNonQuery()

        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & " Delete User_SectionOwner" & GeneralManager.GetTemporaryTable
        strSQL = strSQL & " Where User_ID = @userid "

        sqlCmd.CommandText = strSQL
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.AddWithValue("@userid", rObjSystemAccess.User_ID_Value)
        sqlCmd.ExecuteNonQuery()

        If rObjSystemAccess.Navigate_Url.Contains("ICTSUserBrowse.aspx") Then
          '------------------------------------------------------------------------------------------------
          strSQL = ""
          strSQL = strSQL & " Delete User_InsuredEntity" & GeneralManager.GetTemporaryTable
          strSQL = strSQL & " Where User_ID = @userid "
          strSQL = strSQL & " Delete User_DepartmentGroup" & GeneralManager.GetTemporaryTable
          strSQL = strSQL & " Where User_ID = @userid "
          strSQL = strSQL & " Delete User_ClassOfInsurance" & GeneralManager.GetTemporaryTable
          strSQL = strSQL & " Where User_ID = @userid "

          sqlCmd.CommandText = strSQL
          sqlCmd.Parameters.Clear()
          sqlCmd.Parameters.AddWithValue("@userid", rObjSystemAccess.User_ID_Value)
          sqlCmd.ExecuteNonQuery()

        End If
      End If

      If rObjSystemAccess.Navigate_Url.Contains("HDPUserBrowse.aspx") Then
        Dim objHDPTemp As HDP = New HDP()
        Dim intUserID As Integer = HDPManager.GetUserIDByLoginID(rObjSystemAccess.System_Code, rObjSystemAccess.User_ID_Value, rObjMessage)
        If rObjSystemAccess.UserID_Format = "2" Then
          intUserID = HDPManager.GetUserIDByEmployeeID(rObjSystemAccess.System_Code, rObjSystemAccess.User_ID_Value, rObjMessage)
        End If
        If intUserID <> 0 Then
          '------------------------------------------------------------------------------------------------
          strSQL = ""
          strSQL = strSQL & " Delete tblRequesterM "
          strSQL = strSQL & " Where Ltrim(Rtrim(intRequesterID)) = @userid "

          '------------------------------------------------------------------------------------------------

          sqlCmd.CommandText = strSQL
          sqlCmd.Parameters.Clear()
          sqlCmd.Parameters.AddWithValue("@userid", intUserID)

          sqlCmd.ExecuteNonQuery()

          '------------------------------------------------------------------------------------------------
          strSQL = ""
          strSQL = strSQL & " Delete tblRequesterM" & GeneralManager.GetTemporaryTable
          strSQL = strSQL & " Where Ltrim(Rtrim(intRequesterID)) = @userid "
          '------------------------------------------------------------------------------------------------

          sqlCmd.CommandText = strSQL
          sqlCmd.Parameters.Clear()
          sqlCmd.Parameters.AddWithValue("@userid", rObjSystemAccess.User_ID_Value)
          sqlCmd.ExecuteNonQuery()

          sqlCmdLocked = New SqlCommand()
          sqlCmdLocked.Connection = conSQLLocked
          sqlCmdLocked.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
          sqlCmdLocked.Transaction = trnSQLLocked

        End If
        If intUserID = 0 Then
          intUserID = HDPManager.GetTechnicianIDByLoginID(rObjSystemAccess.System_Code, rObjSystemAccess.User_ID_Value, rObjMessage)
          If intUserID <> 0 Then
            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & " Delete tblTechnicianM "
            strSQL = strSQL & " Where Ltrim(Rtrim(intRequesterID)) = @userid "

            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@userid", intUserID)

            sqlCmd.ExecuteNonQuery()

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & " Delete tblTechnicianM" & GeneralManager.GetTemporaryTable
            strSQL = strSQL & " Where Ltrim(Rtrim(intRequesterID)) = @userid "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@userid", rObjSystemAccess.User_ID_Value)
            sqlCmd.ExecuteNonQuery()

            sqlCmdLocked = New SqlCommand()
            sqlCmdLocked.Connection = conSQLLocked
            sqlCmdLocked.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
            sqlCmdLocked.Transaction = trnSQLLocked
          End If
        End If
      Else


        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & " Delete " & rObjSystemAccess.Access_TableName
        strSQL = strSQL & " Where Ltrim(Rtrim(" & rObjSystemAccess.Access_UserIDField & ")) = @userid "
        If rObjSystemAccess.Navigate_Url.Contains("ExternalUserBrowse.aspx") Then
          strSQL = strSQL & " and System_Code = @system_code"
        End If
        '------------------------------------------------------------------------------------------------

        sqlCmd.CommandText = strSQL
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.AddWithValue("@userid", rObjSystemAccess.User_ID_Value)
        sqlCmd.Parameters.AddWithValue("@system_code", rObjSystemAccess.System_Code)
        sqlCmd.ExecuteNonQuery()

        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & " Delete " & rObjSystemAccess.Access_TableName & GeneralManager.GetTemporaryTable
        strSQL = strSQL & " Where Ltrim(Rtrim(" & rObjSystemAccess.Access_UserIDField & ")) = @userid "
        If rObjSystemAccess.Navigate_Url.Contains("ExternalUserBrowse.aspx") Then
          strSQL = strSQL & " and System_Code = @system_code"
        End If

        '------------------------------------------------------------------------------------------------

        sqlCmd.CommandText = strSQL
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.AddWithValue("@userid", rObjSystemAccess.User_ID_Value)
        sqlCmd.Parameters.AddWithValue("@system_code", rObjSystemAccess.System_Code)
        sqlCmd.ExecuteNonQuery()

        sqlCmdLocked = New SqlCommand()
        sqlCmdLocked.Connection = conSQLLocked
        sqlCmdLocked.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
        sqlCmdLocked.Transaction = trnSQLLocked


        ''--- Insert / Update


        strSQL = ""
        strSQL = strSQL & "Delete Approval_Head "
        strSQL = strSQL & "Where User_ID = @user_id "
        strSQL = strSQL & "  and Company_Code = @company_code "
        strSQL = strSQL & "  and System_Code = @system_code "

        sqlCmdLocked.CommandText = strSQL
        sqlCmdLocked.Parameters.Clear()
        sqlCmdLocked.Parameters.AddWithValue("@company_code", rObjSystemAccess.Company_Code)
        sqlCmdLocked.Parameters.AddWithValue("@system_code", rObjSystemAccess.System_Code)

        sqlCmdLocked.Parameters.AddWithValue("@user_id", rObjSystemAccess.User_ID_Value)
        sqlCmdLocked.Parameters.AddWithValue("@status", rObjSystemAccess.Status_Value)

        sqlCmdLocked.ExecuteNonQuery()
      End If
      trnSQLLocked.Commit()
      trnSQL.Commit()
    Catch ex As SqlException
      trnSQLLocked.Rollback()
      trnSQL.Rollback()
      rObjMessage.MsgCode = "DeletingSystemAccess"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      trnSQLLocked.Dispose()
      conSQL.Close()
      conSQL.Dispose()
      trnSQL.Dispose()
      conSQL.Close()
      conSQL.Dispose()
    End Try
  End Sub

  Public Shared Function GetActiveSystemAccessS(ByVal rStrCompanyCode As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of SystemAccess) 'ok

    '-----------------------------------------------------------------------------------------
    '---  1. This section return the active system access                                  ---
    '-----------------------------------------------------------------------------------------

    Dim objSystemAccess As SystemAccess
    Dim lstSystemAccess As List(Of SystemAccess) = New List(Of SystemAccess)
    Dim lstSystemAccessResult As List(Of SystemAccess) = New List(Of SystemAccess)
    Dim strSQL As String = ""
    Dim i As Integer = 0
    Dim j As Integer = 0
    Dim blnFound As Boolean = False
    If rStrUserID = "" Then Return lstSystemAccessResult

    Try
      lstSystemAccess = GetSystemAccessS(rStrCompanyCode, rStrUserID, rObjMessage, "")
      For i = 0 To lstSystemAccess.Count - 1
        objSystemAccess = lstSystemAccess(i)
        If GetUserConnectionStatus(rStrUserID, objSystemAccess) = Resources.Caption.Active Then
          lstSystemAccessResult.Add(objSystemAccess)
        End If
      Next

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingActiveSystemAccessS"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    End Try

    Return lstSystemAccessResult

  End Function

#End Region

#Region "Public Functions (History)"
  Public Shared Function GetHistorys(ByVal rStrCompanyCode As String, ByVal rStrUserID As String, ByVal rStrSystemDesc As String, ByVal rStrCompanyName As String, ByVal rStrDateFrom As String, ByVal rStrDateTo As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of SystemAccess) 'ok

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds history records.                                           ---
    '-----------------------------------------------------------------------------------------

    Dim objSystemAccess As SystemAccess
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim lstSystemAccess As List(Of SystemAccess) = New List(Of SystemAccess)
    Dim strSQL As String = String.Empty
    Dim i As Integer = 0


    rObjMessage = New MessageObject
    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "SELECT a.Unikey ,a.System_Code ,a.Company_Code, "
      strSQL = strSQL & "       a.User_ID, a.Status, a.Request_Type, a.Created_By,b.User_Name as Created_ByName,a.Creation_Date, "
      strSQL = strSQL & "       c.System_Description, C.System_CompanyName, c.Conn_ServerName, c.Conn_DatabaseName, "
      strSQL = strSQL & "       c.Conn_UserID, c.Conn_Password, c.Access_TableName, c.Access_UserIDField, c.System_Owner, "
      strSQL = strSQL & "       c.Access_StatusField, c.Access_StatusInactiveValue, d.Description as Request_Type_Desc, a.Effective_Date, a.Request_ID, "
      strSQL = strSQL & "       a.Approver1_By, a.Approver1_Remark, e.User_Name AS Approver1_ByName ,"
      strSQL = strSQL & "       a.Approver2_By, a.Approver2_Remark, f.User_Name AS Approver2_ByName "
      strSQL = strSQL & "From   History_Head as a "
      strSQL = strSQL & "       left join User_Head as b on a.Created_By = b.User_ID "
      strSQL = strSQL & "       inner join Master_System c ON c.Company_Code = a.Company_Code and c.System_Code = a.System_Code "
      strSQL = strSQL & "       left join SYS_RequestType d ON d.Company_Code = a.Company_Code and d.Code = a.Request_Type and d.Culture_Code = @culture_code  "
      strSQL = strSQL & "       left join User_Head AS e ON e.Company_Code = a.Company_Code and e.User_ID = a.Approver1_By "
      strSQL = strSQL & "       left join User_Head AS f ON f.Company_Code = a.Company_Code and f.User_ID = a.Approver2_By  "
      strSQL = strSQL & "Where  ((a.User_ID = @user_id) or (@user_id is null)) and "
      strSQL = strSQL & "       (a.Company_Code = @company_code) and "
      strSQL = strSQL & "       ((c.System_Description like @system_desc) or @system_desc is null) and "
      strSQL = strSQL & "       ((c.System_CompanyName like @company_name) or @company_name is null) and "
      strSQL = strSQL & "       ((convert(varchar,a.Creation_Date,112)  >= convert(varchar,@date_from,112) or @date_from  is null) and "
      strSQL = strSQL & "       (convert(varchar,a.Creation_Date,112)  <= convert(varchar,@date_to,112) or @date_to  is null))  "

      strSQL = strSQL & "Order  By " & SystemAccessDB.GetHistoryTableSortBy(rStrSort) & " "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@user_id", IIf(rStrUserID = "", DBNull.Value, rStrUserID))
      sqlCmd.Parameters.AddWithValue("@system_desc", IIf(rStrSystemDesc = "", DBNull.Value, "%" & rStrSystemDesc & "%"))
      sqlCmd.Parameters.AddWithValue("@company_name", IIf(rStrCompanyName = "", DBNull.Value, "%" & rStrCompanyName & "%"))
      sqlCmd.Parameters.AddWithValue("@date_from", IIf(rStrDateFrom = "", DBNull.Value, GeneralManager.GetFormattedDate(rStrDateFrom)))
      sqlCmd.Parameters.AddWithValue("@date_to", IIf(rStrDateTo = "", DBNull.Value, GeneralManager.GetFormattedDate(rStrDateTo)))
      sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objSystemAccess = New SystemAccess()

        objSystemAccess.Unikey = sqlReader.GetInt64(sqlReader.GetOrdinal("Unikey"))
        objSystemAccess.System_Code = sqlReader.GetString(sqlReader.GetOrdinal("System_Code"))
        objSystemAccess.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("System_Description")).Equals(DBNull.Value)) Then
          objSystemAccess.System_Description = sqlReader.GetString(sqlReader.GetOrdinal("System_Description"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("System_CompanyName")).Equals(DBNull.Value)) Then
          objSystemAccess.System_CompanyName = sqlReader.GetString(sqlReader.GetOrdinal("System_CompanyName"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Conn_ServerName")).Equals(DBNull.Value)) Then
          objSystemAccess.Conn_ServerName = sqlReader.GetString(sqlReader.GetOrdinal("Conn_ServerName"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Conn_DatabaseName")).Equals(DBNull.Value)) Then
          objSystemAccess.Conn_DatabaseName = sqlReader.GetString(sqlReader.GetOrdinal("Conn_DatabaseName"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Access_TableName")).Equals(DBNull.Value)) Then
          objSystemAccess.Access_TableName = sqlReader.GetString(sqlReader.GetOrdinal("Access_TableName"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Access_UserIDField")).Equals(DBNull.Value)) Then
          objSystemAccess.Access_UserIDField = sqlReader.GetString(sqlReader.GetOrdinal("Access_UserIDField"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Access_StatusField")).Equals(DBNull.Value)) Then
          objSystemAccess.Access_StatusField = sqlReader.GetString(sqlReader.GetOrdinal("Access_StatusField"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Access_StatusInactiveValue")).Equals(DBNull.Value)) Then
          objSystemAccess.Access_StatusInactiveValue = sqlReader.GetString(sqlReader.GetOrdinal("Access_StatusInactiveValue"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("User_ID")).Equals(DBNull.Value)) Then
          objSystemAccess.User_ID_Value = sqlReader.GetString(sqlReader.GetOrdinal("User_ID"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Status")).Equals(DBNull.Value)) Then
          objSystemAccess.Status_Value = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Request_Type_Desc")).Equals(DBNull.Value)) Then
          objSystemAccess.Request_Type_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Request_Type_Desc"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Request_Type")).Equals(DBNull.Value)) Then
          objSystemAccess.Request_Type = sqlReader.GetString(sqlReader.GetOrdinal("Request_Type"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver1_By")).Equals(DBNull.Value)) Then
          objSystemAccess.Approver1_By = sqlReader.GetString(sqlReader.GetOrdinal("Approver1_By"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver1_ByName")).Equals(DBNull.Value)) Then
          objSystemAccess.Approver1_ByName = sqlReader.GetString(sqlReader.GetOrdinal("Approver1_ByName"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver1_Remark")).Equals(DBNull.Value)) Then
          objSystemAccess.Approver1_Remark = sqlReader.GetString(sqlReader.GetOrdinal("Approver1_Remark"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver2_By")).Equals(DBNull.Value)) Then
          objSystemAccess.Approver2_By = sqlReader.GetString(sqlReader.GetOrdinal("Approver2_By"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver2_ByName")).Equals(DBNull.Value)) Then
          objSystemAccess.Approver2_ByName = sqlReader.GetString(sqlReader.GetOrdinal("Approver2_ByName"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver2_Remark")).Equals(DBNull.Value)) Then
          objSystemAccess.Approver2_Remark = sqlReader.GetString(sqlReader.GetOrdinal("Approver2_Remark"))
        End If
        If (sqlReader.GetValue(sqlReader.GetOrdinal("Effective_Date")).Equals(DBNull.Value)) Then
          objSystemAccess.Requested_Effective_Date = ""
        Else
          objSystemAccess.Requested_Effective_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetDateTimeReadOnlyFormatConfig)
        End If
        If (sqlReader.GetValue(sqlReader.GetOrdinal("Request_ID")).Equals(DBNull.Value)) Then
          objSystemAccess.Request_ID = ""
        Else
          objSystemAccess.Request_ID = sqlReader.GetString(sqlReader.GetOrdinal("Request_ID"))
        End If
        objSystemAccess.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
        objSystemAccess.Created_ByName = sqlReader.GetString(sqlReader.GetOrdinal("Created_ByName"))
        If (sqlReader.GetValue(sqlReader.GetOrdinal("Creation_Date")).Equals(DBNull.Value)) Then
          objSystemAccess.Creation_Date = ""
        Else
          objSystemAccess.Creation_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date")), GeneralManager.GetDateTimeReadOnlyFormatConfig)
        End If

        lstSystemAccess.Add(objSystemAccess)
      End While
      sqlReader.Close()


    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingHistory"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return lstSystemAccess

  End Function

  Public Shared Function GetLastHistory(ByVal rStrCompanyCode As String, ByVal rStrUserID As String, ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject) As SystemAccess 'ok

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds history records.                                           ---
    '-----------------------------------------------------------------------------------------

    Dim objSystemAccess As SystemAccess = Nothing
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim strSQL As String = ""
    Dim i As Integer = 0

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "SELECT a.Unikey ,a.System_Code ,a.Company_Code, "
      strSQL = strSQL & "       a.User_ID, a.Status, a.Request_Type, a.Created_By,b.User_Name as Created_ByName,a.Creation_Date, "
      strSQL = strSQL & "       c.System_Description, C.System_CompanyName, c.Conn_ServerName, c.Conn_DatabaseName, "
      strSQL = strSQL & "       c.Conn_UserID, c.Conn_Password, c.Access_TableName, c.Access_UserIDField, c.System_Owner, "
      strSQL = strSQL & "       c.Access_StatusField, c.Access_StatusInactiveValue, d.Description as Request_Type_Desc, a.Request_ID, "
      strSQL = strSQL & "       a.Approver1_By, a.Approver1_Remark, e.User_Name AS Approver1_ByName ,"
      strSQL = strSQL & "       a.Approver2_By, a.Approver2_Remark, f.User_Name AS Approver2_ByName "
      strSQL = strSQL & "From   History_Head as a "
      strSQL = strSQL & "         left join User_Head as b on a.Created_By = b.User_ID "
      strSQL = strSQL & "         left join Master_System c ON c.Company_Code = a.Company_Code and c.System_Code = a.System_Code "
      strSQL = strSQL & "         left join SYS_RequestType d ON d.Company_Code = a.Company_Code and d.Code = a.Request_Type and d.Culture_Code = @culture_code "
      strSQL = strSQL & "         left join User_Head AS e ON e.Company_Code = a.Company_Code and e.User_ID = a.Approver1_By "
      strSQL = strSQL & "         left join User_Head AS f ON f.Company_Code = a.Company_Code and f.User_ID = a.Approver2_By  "
      strSQL = strSQL & "Where  (a.User_ID = @user_id) and "
      strSQL = strSQL & "       a.Company_Code = @company_code and "
      strSQL = strSQL & "       (c.System_Code like @system_code)  "
      strSQL = strSQL & "Order  By a.Creation_Date DESC "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@user_id", IIf(rStrUserID = "", DBNull.Value, rStrUserID))
      sqlCmd.Parameters.AddWithValue("@system_code", IIf(rStrSystemCode = "", DBNull.Value, rStrSystemCode))
      sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      If sqlReader.Read() Then
        objSystemAccess = New SystemAccess()

        objSystemAccess.Unikey = sqlReader.GetInt64(sqlReader.GetOrdinal("Unikey"))
        objSystemAccess.System_Code = sqlReader.GetString(sqlReader.GetOrdinal("System_Code"))
        objSystemAccess.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))

        objSystemAccess.System_Description = sqlReader.GetString(sqlReader.GetOrdinal("System_Description"))
        objSystemAccess.System_CompanyName = sqlReader.GetString(sqlReader.GetOrdinal("System_CompanyName"))

        objSystemAccess.Conn_ServerName = sqlReader.GetString(sqlReader.GetOrdinal("Conn_ServerName"))
        objSystemAccess.Conn_DatabaseName = sqlReader.GetString(sqlReader.GetOrdinal("Conn_DatabaseName"))

        objSystemAccess.Access_TableName = sqlReader.GetString(sqlReader.GetOrdinal("Access_TableName"))
        objSystemAccess.Access_UserIDField = sqlReader.GetString(sqlReader.GetOrdinal("Access_UserIDField"))
        objSystemAccess.Access_StatusField = sqlReader.GetString(sqlReader.GetOrdinal("Access_StatusField"))
        objSystemAccess.Access_StatusInactiveValue = sqlReader.GetString(sqlReader.GetOrdinal("Access_StatusInactiveValue"))

        objSystemAccess.User_ID_Value = sqlReader.GetString(sqlReader.GetOrdinal("User_ID"))
        objSystemAccess.Status_Value = sqlReader.GetString(sqlReader.GetOrdinal("Status"))

        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Request_Type_Desc")).Equals(DBNull.Value)) Then
          objSystemAccess.Request_Type_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Request_Type_Desc"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Request_Type")).Equals(DBNull.Value)) Then
          objSystemAccess.Request_Type = sqlReader.GetString(sqlReader.GetOrdinal("Request_Type"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver1_By")).Equals(DBNull.Value)) Then
          objSystemAccess.Approver1_By = sqlReader.GetString(sqlReader.GetOrdinal("Approver1_By"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver1_ByName")).Equals(DBNull.Value)) Then
          objSystemAccess.Approver1_ByName = sqlReader.GetString(sqlReader.GetOrdinal("Approver1_ByName"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver1_Remark")).Equals(DBNull.Value)) Then
          objSystemAccess.Approver1_Remark = sqlReader.GetString(sqlReader.GetOrdinal("Approver1_Remark"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver2_By")).Equals(DBNull.Value)) Then
          objSystemAccess.Approver2_By = sqlReader.GetString(sqlReader.GetOrdinal("Approver2_By"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver2_ByName")).Equals(DBNull.Value)) Then
          objSystemAccess.Approver2_ByName = sqlReader.GetString(sqlReader.GetOrdinal("Approver2_ByName"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver2_Remark")).Equals(DBNull.Value)) Then
          objSystemAccess.Approver2_Remark = sqlReader.GetString(sqlReader.GetOrdinal("Approver2_Remark"))
        End If
        If (sqlReader.GetValue(sqlReader.GetOrdinal("Request_ID")).Equals(DBNull.Value)) Then
          objSystemAccess.Request_ID = ""
        Else
          objSystemAccess.Request_ID = sqlReader.GetString(sqlReader.GetOrdinal("Request_ID"))
        End If
        objSystemAccess.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
        objSystemAccess.Created_ByName = sqlReader.GetString(sqlReader.GetOrdinal("Created_ByName"))
        If (sqlReader.GetValue(sqlReader.GetOrdinal("Creation_Date")).Equals(DBNull.Value)) Then
          objSystemAccess.Creation_Date = ""
        Else
          objSystemAccess.Creation_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date")), GeneralManager.GetDateTimeReadOnlyFormatConfig)
        End If

      End If
      sqlReader.Close()


    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingHistory"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return objSystemAccess

  End Function

  Public Shared Function GetLastHistoryByRequestID(ByVal rStrCompanyCode As String, ByVal rStrRequestID As String, ByRef rObjMessage As MessageObject) As SystemAccess 'ok

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds history records.                                           ---
    '-----------------------------------------------------------------------------------------

    Dim objSystemAccess As SystemAccess = Nothing
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim strSQL As String = ""
    Dim i As Integer = 0

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "SELECT a.Unikey ,a.System_Code ,a.Company_Code, "
      strSQL = strSQL & "       a.User_ID, a.Status, a.Request_Type, a.Created_By,b.User_Name as Created_ByName,a.Creation_Date, "
      strSQL = strSQL & "       c.System_Description, C.System_CompanyName, c.Conn_ServerName, c.Conn_DatabaseName, "
      strSQL = strSQL & "       c.Conn_UserID, c.Conn_Password, c.Access_TableName, c.Access_UserIDField, c.System_Owner, "
      strSQL = strSQL & "       c.Access_StatusField, c.Access_StatusInactiveValue, d.Description as Request_Type_Desc, a.Request_ID, "
      strSQL = strSQL & "       a.HODApprover_By, a.HODApprover_Date, a.HODApprover_Remark, "
      strSQL = strSQL & "       HODApprover_ByName = CASE WHEN a.HODApprover_By = beh.Emp_id THEN g.User_Name ELSE  beh.Emp_Name + ' (via ' + g.User_Name + ')' END  , "
      strSQL = strSQL & "       a.Approver1_By, a.Approver1_Date, a.Approver1_Remark, "
      strSQL = strSQL & "       Approver1_ByName = CASE WHEN TM.User_ID = a.Approver1_By THEN e.User_Name ELSE TMU.User_Name + ' (via ' +  e.User_Name + ')' END , "
      strSQL = strSQL & "       a.Approver2_By, a.Approver2_Date, a.Approver2_Remark, f.User_Name AS Approver2_ByName "
      strSQL = strSQL & "From   History_Head as a "
      strSQL = strSQL & "         left join User_Head as b on a.Created_By = b.User_ID "
      strSQL = strSQL & "         left join Employee_Head be on be.emp_id = b.emp_id   "
      strSQL = strSQL & "         left join Employee_Head beh on beh.Company_Code = be.Company_Code and beh.emp_id = be.HOD_ID "
      strSQL = strSQL & "         left join Item_Head IH on IH.Company_Code = a.Company_Code and IH.Code = a.System_Code "
      strSQL = strSQL & "         left join dbo.ItemApprovalMgt_Detail TM on TM.Company_Code = a.Company_Code and TM.ItemApprovalMgt_Code  = IH.ItemApprovalMgt_Code "
      strSQL = strSQL & "         left join User_Head TMU on  TMU.Company_Code = TM.Company_Code and  TMU.User_ID = TM.User_ID    "
      strSQL = strSQL & "         left join Master_System c ON c.Company_Code = a.Company_Code and c.System_Code = a.System_Code "
      strSQL = strSQL & "         left join SYS_RequestType d ON d.Company_Code = a.Company_Code and d.Code = a.Request_Type and d.Culture_Code = @culture_code "
      strSQL = strSQL & "         left join User_Head AS e ON e.Company_Code = a.Company_Code and e.User_ID = a.Approver1_By "
      strSQL = strSQL & "         left join User_Head AS f ON f.Company_Code = a.Company_Code and f.User_ID = a.Approver2_By  "
      strSQL = strSQL & "         left join User_Head AS g ON g.Company_Code = a.Company_Code and g.User_ID = a.HODApprover_By  "
      strSQL = strSQL & "Where  (a.Request_ID = @request_id) and "
      strSQL = strSQL & "       a.Company_Code = @company_code "
      strSQL = strSQL & "Order  By TM.ItemApprovalMgt_Code DESC ,a.Creation_Date DESC "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@request_id", IIf(rStrRequestID = "", DBNull.Value, rStrRequestID))
      sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      If sqlReader.Read() Then
        objSystemAccess = New SystemAccess()

        objSystemAccess.Unikey = sqlReader.GetInt64(sqlReader.GetOrdinal("Unikey"))
        objSystemAccess.System_Code = sqlReader.GetString(sqlReader.GetOrdinal("System_Code"))
        objSystemAccess.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))

        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("System_Description")).Equals(DBNull.Value)) Then
          objSystemAccess.System_Description = sqlReader.GetString(sqlReader.GetOrdinal("System_Description"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("System_CompanyName")).Equals(DBNull.Value)) Then
          objSystemAccess.System_CompanyName = sqlReader.GetString(sqlReader.GetOrdinal("System_CompanyName"))
        End If

        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Conn_ServerName")).Equals(DBNull.Value)) Then
          objSystemAccess.Conn_ServerName = sqlReader.GetString(sqlReader.GetOrdinal("Conn_ServerName"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Conn_DatabaseName")).Equals(DBNull.Value)) Then
          objSystemAccess.Conn_DatabaseName = sqlReader.GetString(sqlReader.GetOrdinal("Conn_DatabaseName"))
        End If

        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Access_TableName")).Equals(DBNull.Value)) Then
          objSystemAccess.Access_TableName = sqlReader.GetString(sqlReader.GetOrdinal("Access_TableName"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Access_UserIDField")).Equals(DBNull.Value)) Then
          objSystemAccess.Access_UserIDField = sqlReader.GetString(sqlReader.GetOrdinal("Access_UserIDField"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Access_StatusField")).Equals(DBNull.Value)) Then
          objSystemAccess.Access_StatusField = sqlReader.GetString(sqlReader.GetOrdinal("Access_StatusField"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Access_StatusInactiveValue")).Equals(DBNull.Value)) Then
          objSystemAccess.Access_StatusInactiveValue = sqlReader.GetString(sqlReader.GetOrdinal("Access_StatusInactiveValue"))
        End If

        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("User_ID")).Equals(DBNull.Value)) Then
          objSystemAccess.User_ID_Value = sqlReader.GetString(sqlReader.GetOrdinal("User_ID"))
        End If

        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Status")).Equals(DBNull.Value)) Then
          objSystemAccess.Status_Value = sqlReader.GetString(sqlReader.GetOrdinal("Status"))

        End If

        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Request_Type_Desc")).Equals(DBNull.Value)) Then
          objSystemAccess.Request_Type_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Request_Type_Desc"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Request_Type")).Equals(DBNull.Value)) Then
          objSystemAccess.Request_Type = sqlReader.GetString(sqlReader.GetOrdinal("Request_Type"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("HODApprover_By")).Equals(DBNull.Value)) Then
          objSystemAccess.HODApprover_By = sqlReader.GetString(sqlReader.GetOrdinal("HODApprover_By"))
        End If
        If (sqlReader.GetValue(sqlReader.GetOrdinal("HODApprover_Date")).Equals(DBNull.Value)) Then
          objSystemAccess.HODApprover_Date = ""
        Else
          objSystemAccess.HODApprover_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("HODApprover_Date")), GeneralManager.GetDateTimeReadOnlyFormatConfig)
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("HODApprover_ByName")).Equals(DBNull.Value)) Then
          objSystemAccess.HODApprover_ByName = sqlReader.GetString(sqlReader.GetOrdinal("HODApprover_ByName"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("HODApprover_Remark")).Equals(DBNull.Value)) Then
          objSystemAccess.HODApprover_Remark = sqlReader.GetString(sqlReader.GetOrdinal("HODApprover_Remark"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver1_By")).Equals(DBNull.Value)) Then
          objSystemAccess.Approver1_By = sqlReader.GetString(sqlReader.GetOrdinal("Approver1_By"))
        End If
        If (sqlReader.GetValue(sqlReader.GetOrdinal("Approver1_Date")).Equals(DBNull.Value)) Then
          objSystemAccess.Approver1_Date = ""
        Else
          objSystemAccess.Approver1_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Approver1_Date")), GeneralManager.GetDateTimeReadOnlyFormatConfig)
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver1_ByName")).Equals(DBNull.Value)) Then
          objSystemAccess.Approver1_ByName = sqlReader.GetString(sqlReader.GetOrdinal("Approver1_ByName"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver1_Remark")).Equals(DBNull.Value)) Then
          objSystemAccess.Approver1_Remark = sqlReader.GetString(sqlReader.GetOrdinal("Approver1_Remark"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver2_By")).Equals(DBNull.Value)) Then
          objSystemAccess.Approver2_By = sqlReader.GetString(sqlReader.GetOrdinal("Approver2_By"))
        End If
        If (sqlReader.GetValue(sqlReader.GetOrdinal("Approver2_Date")).Equals(DBNull.Value)) Then
          objSystemAccess.Approver2_Date = ""
        Else
          objSystemAccess.Approver2_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Approver2_Date")), GeneralManager.GetDateTimeReadOnlyFormatConfig)
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver2_ByName")).Equals(DBNull.Value)) Then
          objSystemAccess.Approver2_ByName = sqlReader.GetString(sqlReader.GetOrdinal("Approver2_ByName"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver2_Remark")).Equals(DBNull.Value)) Then
          objSystemAccess.Approver2_Remark = sqlReader.GetString(sqlReader.GetOrdinal("Approver2_Remark"))
        End If
        If (sqlReader.GetValue(sqlReader.GetOrdinal("Request_ID")).Equals(DBNull.Value)) Then
          objSystemAccess.Request_ID = ""
        Else
          objSystemAccess.Request_ID = sqlReader.GetString(sqlReader.GetOrdinal("Request_ID"))
        End If
        objSystemAccess.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
        objSystemAccess.Created_ByName = sqlReader.GetString(sqlReader.GetOrdinal("Created_ByName"))
        If (sqlReader.GetValue(sqlReader.GetOrdinal("Creation_Date")).Equals(DBNull.Value)) Then
          objSystemAccess.Creation_Date = ""
        Else
          objSystemAccess.Creation_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date")), GeneralManager.GetDateTimeReadOnlyFormatConfig)
        End If

      End If
      sqlReader.Close()


    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingHistory"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return objSystemAccess

  End Function

  Public Shared Sub InsertHistory(ByVal rObjHistory As SystemAccess, ByVal rStrEffectiveDate As String, ByVal rStrEffectiveTime As String, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section update system access record.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""
    Dim strConnection As String = ""

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL
      strSQL = ""

      '--- Insert / Update


      strSQL = ""
      strSQL = strSQL & "Insert Into History_Head ( "
      strSQL = strSQL & "  Unikey, "
      strSQL = strSQL & "  Company_Code, "
      strSQL = strSQL & "  System_Code, "
      strSQL = strSQL & "  Request_Type, "
      strSQL = strSQL & "  User_ID, "
      strSQL = strSQL & "  Status, "
      strSQL = strSQL & "  Effective_Date, "
      strSQL = strSQL & "  Request_ID, "
      strSQL = strSQL & "  Created_By, "
      strSQL = strSQL & "  Creation_Date) "
      strSQL = strSQL & "Values ( "
      strSQL = strSQL & "  (Select IsNull(Max(Unikey) + 1, 1) From History_Head), "
      strSQL = strSQL & "  @company_code, "
      strSQL = strSQL & "  @system_code, "
      strSQL = strSQL & "  @request_type, "
      strSQL = strSQL & "  @user_id, "
      strSQL = strSQL & "  @status, "
      strSQL = strSQL & "  @effective_date, "
      strSQL = strSQL & "  @request_id, "
      strSQL = strSQL & "  @created_by, "
      strSQL = strSQL & "  getdate() "
      strSQL = strSQL & ") "


      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", IIf(rObjHistory.Company_Code = "", GeneralManager.GetCurrentCompanyCode, rObjHistory.Company_Code))
      sqlCmd.Parameters.AddWithValue("@system_code", rObjHistory.System_Code)
      sqlCmd.Parameters.AddWithValue("@request_type", rObjHistory.Request_Type)
      sqlCmd.Parameters.AddWithValue("@user_id", rObjHistory.User_ID_Value)
      sqlCmd.Parameters.AddWithValue("@status", rObjHistory.Status_Value)
      sqlCmd.Parameters.AddWithValue("@created_by", rObjHistory.Created_By)
      sqlCmd.Parameters.AddWithValue("@effective_date", IIf(rStrEffectiveDate = "", Format(Date.Now, GeneralManager.GetDateTimeFullFormatConfig), rStrEffectiveDate & " " & rStrEffectiveTime))
      sqlCmd.Parameters.AddWithValue("@request_id", rObjHistory.Request_ID)
      sqlCmd.ExecuteNonQuery()
      trnSQL.Commit()
    Catch ex As SqlException

      trnSQL.Rollback()
      If (ex.Number = 2627 Or ex.Number = 2601) Then
        rObjMessage.MsgCode = "DuplicationRecordHistory"
        rObjMessage.MsgType = "W"
      Else
        rObjMessage.MsgCode = "InsertingHistory"
        rObjMessage.MsgType = "E"
      End If
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      trnSQL.Dispose()
      conSQL.Close()
      conSQL.Dispose()
    End Try
  End Sub

  Public Shared Sub UpdateHistory(ByVal rStrCompanyCode As String, ByVal rStrSystemCode As String, ByVal rStrExistingUserID As String, ByVal rStrNewUserID As String, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section update system access record.                                          ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""
    Dim strConnection As String = ""

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL
      strSQL = ""

      '--- Insert / Update

      strSQL = ""
      strSQL = strSQL & "Update History_Head  "
      strSQL = strSQL & "Set User_ID = @new_user_id  "
      strSQL = strSQL & "Where  Company_Code = @company_code and "
      strSQL = strSQL & "  User_ID = @existing_user_id and "
      strSQL = strSQL & "  System_Code = @system_code  "

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@system_code", rStrSystemCode)
      sqlCmd.Parameters.AddWithValue("@new_user_id", rStrNewUserID)
      sqlCmd.Parameters.AddWithValue("@existing_user_id", rStrExistingUserID)

      sqlCmd.ExecuteNonQuery()
      trnSQL.Commit()
    Catch ex As SqlException

      trnSQL.Rollback()
      If (ex.Number = 2627 Or ex.Number = 2601) Then
        rObjMessage.MsgCode = "DuplicationRecordHistory"
        rObjMessage.MsgType = "W"
      Else
        rObjMessage.MsgCode = "UpdatingHistory"
        rObjMessage.MsgType = "E"
      End If
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      trnSQL.Dispose()
      conSQL.Close()
      conSQL.Dispose()
    End Try
  End Sub

#End Region

#Region "Public Functions (System Department)"

  Public Shared Function GetSystemDepts(ByVal rStrCompanyCode As String, ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of SystemAccess) 'ok

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds system department records.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim objSystemAccess As SystemAccess
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim lstSystemAccess As List(Of SystemAccess) = New List(Of SystemAccess)
    Dim strSQL As String = ""

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Select a.Company_Code, a.System_Code, a.OrgStruct_Code, a.Dept_Code, "
      strSQL = strSQL & "       b.Short_Name, c.Dept_Description "
      strSQL = strSQL & "From   System_Dept as a "
      strSQL = strSQL & "         Left Join OrgStruct_Head as b on a.OrgStruct_Code = b.OrgStruct_Code and a.Company_Code = b.Company_Code "
      strSQL = strSQL & "         Left Join OrgStruct_Dept as c on a.OrgStruct_Code = c.OrgStruct_Code and a.Dept_Code = c.Dept_Code and a.Company_Code = c.Company_Code "
      strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
      strSQL = strSQL & "       (a.System_Code = @system_code) and "
      strSQL = strSQL & "       (b.Status = @status) and "
      strSQL = strSQL & "       (c.Status = @status) "
      strSQL = strSQL & "Order  By " & SystemAccessDB.GetSystemDeptTableSortBy(rStrSort) & " "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@system_code", rStrSystemCode)
      sqlCmd.Parameters.AddWithValue("@status", GeneralManager.GetStatusActive)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objSystemAccess = New SystemAccess()
        objSystemAccess.System_Code = sqlReader.GetString(sqlReader.GetOrdinal("System_Code"))
        objSystemAccess.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))

        objSystemAccess.OrgStruct_Code = sqlReader.GetString(sqlReader.GetOrdinal("OrgStruct_Code"))
        objSystemAccess.OrgStruct_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Short_Name"))

        objSystemAccess.Department_Code = sqlReader.GetString(sqlReader.GetOrdinal("Dept_Code"))
        objSystemAccess.Department_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Dept_Description"))

        lstSystemAccess.Add(objSystemAccess)
      End While
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingSystemDepts"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return lstSystemAccess

  End Function

  Public Shared Function GetSystemDept(ByVal rStrCompanyCode As String, ByVal rStrSystemCode As String, ByVal rStrOrgStructCode As String, ByVal rStrDeptCode As String, ByRef rObjMessage As MessageObject) As SystemAccess

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a System Department.                                           ---
    '-----------------------------------------------------------------------------------------

    Dim objSystemAccess As SystemAccess = Nothing
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim strSQL As String = ""

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Select * "
      strSQL = strSQL & "From   System_Dept "
      strSQL = strSQL & "Where  (Company_Code   = @company_code) and "
      strSQL = strSQL & "       (System_Code    = @system_code) and "
      strSQL = strSQL & "       (OrgStruct_Code = @orgstruct_code) and "
      strSQL = strSQL & "       (Dept_Code      = @dept_code) "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@system_code", rStrSystemCode)
      sqlCmd.Parameters.AddWithValue("@orgstruct_code", rStrOrgStructCode)
      sqlCmd.Parameters.AddWithValue("@dept_code", rStrDeptCode)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objSystemAccess = New SystemAccess()
        objSystemAccess.System_Code = sqlReader.GetString(sqlReader.GetOrdinal("System_Code"))
        objSystemAccess.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))

        objSystemAccess.OrgStruct_Code = sqlReader.GetString(sqlReader.GetOrdinal("OrgStruct_Code"))
        'objSystemAccess.OrgStruct_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Short_Name"))

        objSystemAccess.Department_Code = sqlReader.GetString(sqlReader.GetOrdinal("Dept_Code"))
        'objSystemAccess.Department_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Dept_Description"))

      End While
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingSystemDept"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return objSystemAccess

  End Function

  Public Shared Function GetDefaultSystemsByDepartment(ByVal rStrCompanyCode As String, ByVal rStrOrgStructCode As String, ByVal rStrDeptCode As String, ByRef rObjMessage As MessageObject) As List(Of String)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a System Department.                                       ---
    '-----------------------------------------------------------------------------------------

    Dim objSystemAccess As SystemAccess = Nothing
    Dim lstSystemAccess As List(Of String) = New List(Of String)

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim strSQL As String = ""

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Select System_Code "
      strSQL = strSQL & "From   System_Dept "
      strSQL = strSQL & "Where  (Company_Code   = @company_code) and "
      strSQL = strSQL & "       (OrgStruct_Code = @orgstruct_code) and "
      strSQL = strSQL & "       (Dept_Code      = @dept_code) "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@orgstruct_code", rStrOrgStructCode)
      sqlCmd.Parameters.AddWithValue("@dept_code", rStrDeptCode)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        'objSystemAccess = New SystemAccess()
        'objSystemAccess.System_Code = sqlReader.GetString(sqlReader.GetOrdinal("System_Code"))
        'objSystemAccess.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))

        'objSystemAccess.OrgStruct_Code = sqlReader.GetString(sqlReader.GetOrdinal("OrgStruct_Code"))
        'objSystemAccess.OrgStruct_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Short_Name"))

        'objSystemAccess.Department_Code = sqlReader.GetString(sqlReader.GetOrdinal("Dept_Code"))
        'objSystemAccess.Department_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Dept_Description"))

        lstSystemAccess.Add(sqlReader.GetString(sqlReader.GetOrdinal("System_Code")))

      End While
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingSystemDept"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return lstSystemAccess

  End Function

  Public Shared Sub InsertSystemDept(ByVal rObjSystemAccess As SystemAccess, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section inserts System Department.                                   ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Insert Into System_Dept ( "
      strSQL = strSQL & "  Company_Code, "
      strSQL = strSQL & "  System_Code, "
      strSQL = strSQL & "  OrgStruct_Code, "
      strSQL = strSQL & "  Dept_Code, "
      strSQL = strSQL & "  Created_By, "
      strSQL = strSQL & "  Creation_Date, "
      strSQL = strSQL & "  LastUpdated_By, "
      strSQL = strSQL & "  LastUpdated_Date) "
      strSQL = strSQL & "Values ( "
      strSQL = strSQL & "  @company_code, "
      strSQL = strSQL & "  @system_code, "
      strSQL = strSQL & "  @orgstruct_code, "
      strSQL = strSQL & "  @dept_code, "
      strSQL = strSQL & "  @created_by, "
      strSQL = strSQL & "  getdate(), "
      strSQL = strSQL & "  @lastupdated_by, "
      strSQL = strSQL & "  getdate() "
      strSQL = strSQL & ") "

      sqlCmd.CommandText = strSQL

      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rObjSystemAccess.Company_Code)
      sqlCmd.Parameters.AddWithValue("@system_code", rObjSystemAccess.System_Code)
      sqlCmd.Parameters.AddWithValue("@orgstruct_code", rObjSystemAccess.OrgStruct_Code)
      sqlCmd.Parameters.AddWithValue("@dept_code", rObjSystemAccess.Department_Code)
      sqlCmd.Parameters.AddWithValue("@status", rObjSystemAccess.Status)
      sqlCmd.Parameters.AddWithValue("@created_by", rObjSystemAccess.Created_By)
      sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjSystemAccess.LastUpdated_By)
      sqlCmd.ExecuteNonQuery()
      trnSQL.Commit()

    Catch ex As SqlException
      trnSQL.Rollback()
      If (ex.Number = 2627 Or ex.Number = 2601) Then
        rObjMessage.MsgCode = "DuplicationRecordSystemDept"
        rObjMessage.MsgType = "W"
      Else
        rObjMessage.MsgCode = "InsertingUpdatingSystemDept"
        rObjMessage.MsgType = "E"
      End If
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      trnSQL.Dispose()
      conSQL.Close()
      conSQL.Dispose()
    End Try

  End Sub

  Public Shared Sub DeleteSystemDept(ByVal rObjSystemAccess As SystemAccess, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section deletes System Department record.                                           ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Delete From System_Dept "
      strSQL = strSQL & "Where  Company_Code    = @company_code and "
      strSQL = strSQL & "       (System_Code    = @system_code) and "
      strSQL = strSQL & "       (OrgStruct_Code = @orgstruct_code) and "
      strSQL = strSQL & "       (Dept_Code      = @dept_code) "

      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rObjSystemAccess.Company_Code)
      sqlCmd.Parameters.AddWithValue("@system_code", rObjSystemAccess.System_Code)
      sqlCmd.Parameters.AddWithValue("@orgstruct_code", rObjSystemAccess.OrgStruct_Code)
      sqlCmd.Parameters.AddWithValue("@dept_code", rObjSystemAccess.Department_Code)
      sqlCmd.Parameters.AddWithValue("@status", GeneralManager.GetStatusInactive)
      sqlCmd.ExecuteNonQuery()

      trnSQL.Commit()

    Catch ex As SqlException
      trnSQL.Rollback()
      rObjMessage.MsgCode = "DeletingSystemDept"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      trnSQL.Dispose()
      conSQL.Close()
      conSQL.Dispose()
    End Try

  End Sub

  Public Shared Sub DeleteSystemDepts(ByVal rStrCompanyCode As String, ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section deletes System Department based on System Code.                                           ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Delete From System_Dept "
      strSQL = strSQL & "Where  Company_Code    = @company_code and "
      strSQL = strSQL & "       (System_Code    = @system_code) "

      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@system_code", rStrSystemCode)
      sqlCmd.ExecuteNonQuery()

      trnSQL.Commit()

    Catch ex As SqlException
      trnSQL.Rollback()
      rObjMessage.MsgCode = "DeletingSystemDept"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      trnSQL.Dispose()
      conSQL.Close()
      conSQL.Dispose()
    End Try

  End Sub

#End Region

#Region "Public Functions (Request)"

  Public Shared Function GetRequest(ByVal rStrCompanyCode As String, ByVal rStrRequestID As String, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject) As SystemAccess

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a Request                                           ---
    '-----------------------------------------------------------------------------------------

    Dim objSystemAccess As SystemAccess = Nothing
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim strSQL As String = ""

    conSQL = New SqlConnection(rStrConnString)
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Select a.*,b.System_Description,b.Navigate_Url,c.User_Name as Request_By_Name,"
      strSQL = strSQL & "(select top 1 * from (select Emp_Name from Employee_Head where Emp_ID=a.Emp_ID union select User_Name from User_Head where User_ID=a.Emp_ID union select User_Name from User_Head_Temp where User_ID=a.Emp_ID) q)  as Emp_Name "
      strSQL = strSQL & "From   Request_Head a "
      strSQL = strSQL & "LEFT JOIN Master_System b on a.Company_Code = b.Company_Code and a.System_Code = b.System_Code "
      strSQL = strSQL & "LEFT JOIN User_Head c on a.Company_Code = c.Company_Code and a.Request_By = c.User_ID "
      strSQL = strSQL & "Where  (a.Company_Code   = @company_code) and "
      strSQL = strSQL & "       (a.Request_ID     = @request_id) "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@request_id", rStrRequestID)

      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objSystemAccess = New SystemAccess()
        objSystemAccess.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
        objSystemAccess.Request_ID = sqlReader.GetString(sqlReader.GetOrdinal("Request_ID"))
        objSystemAccess.Employee_ID = sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID"))
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Emp_Name")) Then objSystemAccess.Employee_Name = sqlReader.GetString(sqlReader.GetOrdinal("Emp_Name"))
        objSystemAccess.System_Code = sqlReader.GetString(sqlReader.GetOrdinal("System_Code"))
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("System_Description")) Then objSystemAccess.System_Description = sqlReader.GetString(sqlReader.GetOrdinal("System_Description"))
        objSystemAccess.Request_By = sqlReader.GetString(sqlReader.GetOrdinal("Request_By"))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Request_By_Name")).Equals(DBNull.Value)) Then
          objSystemAccess.Request_ByName = sqlReader.GetString(sqlReader.GetOrdinal("Request_By_Name"))
        End If
        objSystemAccess.Request_Type = sqlReader.GetString(sqlReader.GetOrdinal("Request_Type"))
        If (sqlReader.GetValue(sqlReader.GetOrdinal("Effective_Date")).Equals(DBNull.Value)) Then
          objSystemAccess.Requested_Effective_Date = ""
        Else
          objSystemAccess.Requested_Effective_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetDateTimeFullFormatConfig)
        End If
        objSystemAccess.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
        If (sqlReader.GetValue(sqlReader.GetOrdinal("Request_Status")).Equals(DBNull.Value)) Then
          objSystemAccess.Request_Status = ""
        Else
          objSystemAccess.Request_Status = sqlReader.GetString(sqlReader.GetOrdinal("Request_Status"))
        End If

        If (sqlReader.GetValue(sqlReader.GetOrdinal("User_Type")).Equals(DBNull.Value)) Then
          objSystemAccess.User_Type = ""
        Else
          objSystemAccess.User_Type = sqlReader.GetString(sqlReader.GetOrdinal("User_Type"))
        End If

        If (sqlReader.GetValue(sqlReader.GetOrdinal("OnBehalf_By")).Equals(DBNull.Value)) Then
          objSystemAccess.OnBehalf_By = ""
        Else
          objSystemAccess.OnBehalf_By = sqlReader.GetString(sqlReader.GetOrdinal("OnBehalf_By"))
        End If
        If (sqlReader.GetValue(sqlReader.GetOrdinal("Remarks")).Equals(DBNull.Value)) Then
          objSystemAccess.Request_Remarks = ""
        Else
          objSystemAccess.Request_Remarks = sqlReader.GetString(sqlReader.GetOrdinal("Remarks"))
        End If
        objSystemAccess.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
        If (sqlReader.GetValue(sqlReader.GetOrdinal("Creation_Date")).Equals(DBNull.Value)) Then
          objSystemAccess.Creation_Date = ""
        Else
          objSystemAccess.Creation_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date")), GeneralManager.GetDateTimeReadOnlyFormatConfig)
        End If
        objSystemAccess.LastUpdated_By = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
        If (sqlReader.GetValue(sqlReader.GetOrdinal("LastUpdated_Date")).Equals(DBNull.Value)) Then
          objSystemAccess.LastUpdated_Date = ""
        Else
          objSystemAccess.LastUpdated_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("LastUpdated_Date")), GeneralManager.GetDateTimeReadOnlyFormatConfig)
        End If

        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Navigate_Url")).Equals(DBNull.Value)) Then
          objSystemAccess.Navigate_Url = sqlReader.GetString(sqlReader.GetOrdinal("Navigate_Url"))
        End If
      End While
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingRequest"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return objSystemAccess

  End Function

  Public Shared Function GetLastRequest(ByVal rStrCompanyCode As String, ByVal rStrSystemCode As String, ByVal rStrEmployeeID As String, ByVal rStrRequestType As String, rStrUserType As String, ByRef rObjMessage As MessageObject) As SystemAccess

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds last request based on the user.                                           ---
    '-----------------------------------------------------------------------------------------

    Dim objSystemAccess As SystemAccess = Nothing
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim strSQL As String = ""

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Select a.*, b.User_Name as LastUpdated_ByName "
      strSQL = strSQL & "From   Request_Head a "
      strSQL = strSQL & "         Left Join User_Head b on b.Company_Code = a.Company_Code and b.User_ID = a.LastUpdated_By "
      strSQL = strSQL & "Where  (a.Company_Code   = @company_code) and "
      strSQL = strSQL & "       (a.System_Code    = @system_code) and "
      strSQL = strSQL & "       (a.Emp_ID         = @emp_id) and "
      strSQL = strSQL & "       (a.Request_Type   = @request_type or @request_type is null) and "
      strSQL = strSQL & "       (ISNULL(a.User_Type,'')   = @user_type  ) and "
      strSQL = strSQL & "       (a.Status         = @status) and a.Request_Status <> @request_status_cancelled "
      strSQL = strSQL & "Order by a.Creation_Date Desc "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@system_code", rStrSystemCode)
      sqlCmd.Parameters.AddWithValue("@emp_id", rStrEmployeeID)
      sqlCmd.Parameters.AddWithValue("@request_type", IIf(rStrRequestType = "", DBNull.Value, rStrRequestType))
      sqlCmd.Parameters.AddWithValue("@user_type", rStrUserType)
      sqlCmd.Parameters.AddWithValue("@status", GeneralManager.GetStatusActive)
      sqlCmd.Parameters.AddWithValue("@request_status_cancelled", GeneralManager.GetRequestStatusCancelled)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      If sqlReader.Read() Then

        objSystemAccess = New SystemAccess()
        objSystemAccess.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
        objSystemAccess.Request_ID = sqlReader.GetString(sqlReader.GetOrdinal("Request_ID"))
        objSystemAccess.Employee_ID = sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID"))
        objSystemAccess.System_Code = sqlReader.GetString(sqlReader.GetOrdinal("System_Code"))

        objSystemAccess.Request_By = sqlReader.GetString(sqlReader.GetOrdinal("Request_By"))
        objSystemAccess.Request_Type = sqlReader.GetString(sqlReader.GetOrdinal("Request_Type"))
        If (sqlReader.GetValue(sqlReader.GetOrdinal("Effective_Date")).Equals(DBNull.Value)) Then
          objSystemAccess.Requested_Effective_Date = ""
        Else
          objSystemAccess.Requested_Effective_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetDateTimeFullFormatConfig)
        End If
        objSystemAccess.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
        If (sqlReader.GetValue(sqlReader.GetOrdinal("Request_Status")).Equals(DBNull.Value)) Then
          objSystemAccess.Request_Status = ""
        Else
          objSystemAccess.Request_Status = sqlReader.GetString(sqlReader.GetOrdinal("Request_Status"))
        End If
        If (sqlReader.GetValue(sqlReader.GetOrdinal("OnBehalf_By")).Equals(DBNull.Value)) Then
          objSystemAccess.OnBehalf_By = ""
        Else
          objSystemAccess.OnBehalf_By = sqlReader.GetString(sqlReader.GetOrdinal("OnBehalf_By"))
        End If
        If (sqlReader.GetValue(sqlReader.GetOrdinal("Remarks")).Equals(DBNull.Value)) Then
          objSystemAccess.Request_Remarks = ""
        Else
          objSystemAccess.Request_Remarks = sqlReader.GetString(sqlReader.GetOrdinal("Remarks"))
        End If
        objSystemAccess.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
        If (sqlReader.GetValue(sqlReader.GetOrdinal("Creation_Date")).Equals(DBNull.Value)) Then
          objSystemAccess.Creation_Date = ""
        Else
          objSystemAccess.Creation_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date")), GeneralManager.GetDateTimeFullFormatConfig)
        End If
        objSystemAccess.LastUpdated_By = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("LastUpdated_By")).Equals(DBNull.Value)) Then
          objSystemAccess.LastUpdated_ByName = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_ByName"))
        End If
        If (sqlReader.GetValue(sqlReader.GetOrdinal("LastUpdated_Date")).Equals(DBNull.Value)) Then
          objSystemAccess.LastUpdated_Date = ""
        Else
          objSystemAccess.LastUpdated_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("LastUpdated_Date")), GeneralManager.GetDateTimeFullFormatConfig)
        End If
      End If
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingLastRequest"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return objSystemAccess

  End Function

  Public Shared Function GetRequests(ByVal rStrCompanyCode As String, ByVal rStrSystemCode As String, ByVal rStrEmployeeID As String, ByVal rStrRequestType As String, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject) As List(Of SystemAccess)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Requests.                                           ---
    '-----------------------------------------------------------------------------------------
    Dim lstSystemAccess As List(Of SystemAccess) = New List(Of SystemAccess)
    Dim objSystemAccess As SystemAccess = Nothing
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim strSQL As String = ""

    conSQL = New SqlConnection(rStrConnString)
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Select * "
      strSQL = strSQL & "From   Request_Head "
      strSQL = strSQL & "Where  (Company_Code   = @company_code) and "
      strSQL = strSQL & "       (System_Code    = @system_code or @system_code is null)  and "
      strSQL = strSQL & "       (Emp_ID         = @emp_id) and "
      strSQL = strSQL & "       (Request_Type   = @request_type or @request_type is null) and "
      strSQL = strSQL & "       (Status         = @status) and "
      strSQL = strSQL & "       (Request_Status <> @status_cancelled) "
      strSQL = strSQL & "Order by Creation_Date Desc "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@emp_id", rStrEmployeeID)
      sqlCmd.Parameters.AddWithValue("@system_code", IIf(rStrSystemCode = "", DBNull.Value, rStrSystemCode))
      sqlCmd.Parameters.AddWithValue("@request_type", IIf(rStrRequestType = "", DBNull.Value, rStrRequestType))
      sqlCmd.Parameters.AddWithValue("@status", GeneralManager.GetStatusActive)
      sqlCmd.Parameters.AddWithValue("@status_cancelled", GeneralManager.GetRequestStatusCancelled)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()

        objSystemAccess = New SystemAccess()
        objSystemAccess.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
        objSystemAccess.Request_ID = sqlReader.GetString(sqlReader.GetOrdinal("Request_ID"))
        objSystemAccess.Employee_ID = sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID"))
        objSystemAccess.System_Code = sqlReader.GetString(sqlReader.GetOrdinal("System_Code"))

        objSystemAccess.Request_By = sqlReader.GetString(sqlReader.GetOrdinal("Request_By"))
        objSystemAccess.Request_Type = sqlReader.GetString(sqlReader.GetOrdinal("Request_Type"))
        If (sqlReader.GetValue(sqlReader.GetOrdinal("Effective_Date")).Equals(DBNull.Value)) Then
          objSystemAccess.Requested_Effective_Date = ""
        Else
          objSystemAccess.Requested_Effective_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetDateTimeReadOnlyFormatConfig)
        End If
        objSystemAccess.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
        objSystemAccess.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
        If (sqlReader.GetValue(sqlReader.GetOrdinal("Creation_Date")).Equals(DBNull.Value)) Then
          objSystemAccess.Creation_Date = ""
        Else
          objSystemAccess.Creation_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date")), GeneralManager.GetDateTimeReadOnlyFormatConfig)
        End If
        objSystemAccess.LastUpdated_By = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
        If (sqlReader.GetValue(sqlReader.GetOrdinal("LastUpdated_Date")).Equals(DBNull.Value)) Then
          objSystemAccess.LastUpdated_Date = ""
        Else
          objSystemAccess.LastUpdated_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("LastUpdated_Date")), GeneralManager.GetDateTimeReadOnlyFormatConfig)
        End If
        lstSystemAccess.Add(objSystemAccess)
      End While
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingRequests"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return lstSystemAccess

  End Function

  Public Shared Function GetRequests(ByVal rStrCompanyCode As String, ByVal rStrSystemCode As String, ByVal rStrEmployeeID As String, ByVal rStrRequestType As String, ByRef rObjMessage As MessageObject) As List(Of SystemAccess)
    Dim lstSystemAccess As List(Of SystemAccess) = New List(Of SystemAccess)
    lstSystemAccess = GetRequests(rStrCompanyCode, rStrSystemCode, rStrEmployeeID, rStrRequestType, GeneralManager.GetConnectionString, rObjMessage)
    Return lstSystemAccess

  End Function

  Public Shared Sub InsertRequest(ByVal rObjSystemAccess As SystemAccess, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section inserts request                                   ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    Dim conSQLLocked As SqlConnection
    Dim sqlCmdLocked As SqlCommand
    Dim sqlReaderLocked As SqlDataReader

    Dim intYear As Integer = 0

    intYear = CDate(Date.Now).Year

    Dim strPrefix As String = ""
    Dim lngLastReadyNumber As Long = 0
    Dim strSuffix As String = ""
    Dim strFormat As String = ""

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction()

    conSQLLocked = New SqlConnection(GeneralManager.GetConnectionString)
    conSQLLocked.Open()
    Dim trnSQLLocked = conSQLLocked.BeginTransaction(GeneralManager.GetIsolationLevelLocked)

    Try

      '--------------------------------------------------------------------------------------------------
      '--- Begin Generate New ID
      '--------------------------------------------------------------------------------------------------

      If (GeneralManager.GetIsAutoNumberMenuHeadConfig And rObjSystemAccess.Action = "INSERT") Then

        sqlCmdLocked = New SqlCommand()
        sqlCmdLocked.Connection = conSQLLocked
        sqlCmdLocked.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
        sqlCmdLocked.Transaction = trnSQLLocked

        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "Update SYS_AutoNumberRequestHead "
        strSQL = strSQL & "Set    LastReadyNumber = LastReadyNumber + 1 "
        strSQL = strSQL & "Where  Company_Code    = @company_code and "
        strSQL = strSQL & "       Year            = @year   "
        '------------------------------------------------------------------------------------------------
        sqlCmdLocked.CommandText = strSQL
        sqlCmdLocked.Parameters.Clear()
        sqlCmdLocked.Parameters.AddWithValue("@company_code", rObjSystemAccess.Company_Code)
        sqlCmdLocked.Parameters.AddWithValue("@year", intYear)
        sqlCmdLocked.ExecuteNonQuery()

        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "Select * "
        strSQL = strSQL & "From   SYS_AutoNumberRequestHead "
        strSQL = strSQL & "Where  Company_Code = @company_code and "
        strSQL = strSQL & "       Year         = @year   "
        '------------------------------------------------------------------------------------------------
        sqlCmdLocked.CommandText = strSQL
        sqlCmdLocked.Parameters.Clear()
        sqlCmdLocked.Parameters.AddWithValue("@company_code", rObjSystemAccess.Company_Code)
        sqlCmdLocked.Parameters.AddWithValue("@year", intYear)

        If trnSQLLocked Is Nothing Then
          sqlReaderLocked = sqlCmdLocked.ExecuteReader(CommandBehavior.CloseConnection)
        Else
          sqlReaderLocked = sqlCmdLocked.ExecuteReader(CommandBehavior.Default)
        End If

        While sqlReaderLocked.Read()

          strPrefix = ""
          If (sqlReaderLocked.GetValue(sqlReaderLocked.GetOrdinal("Prefix")).Equals(DBNull.Value) = False) Then
            strPrefix = sqlReaderLocked.GetString(sqlReaderLocked.GetOrdinal("Prefix"))
          End If
          lngLastReadyNumber = sqlReaderLocked.GetInt64(sqlReaderLocked.GetOrdinal("LastReadyNumber")) - 1
          strSuffix = ""
          If (sqlReaderLocked.GetValue(sqlReaderLocked.GetOrdinal("Suffix")).Equals(DBNull.Value) = False) Then
            strSuffix = sqlReaderLocked.GetString(sqlReaderLocked.GetOrdinal("Suffix"))
          End If
          strFormat = sqlReaderLocked.GetString(sqlReaderLocked.GetOrdinal("Format"))
        End While
        sqlReaderLocked.Close()

        rObjSystemAccess.Request_ID = SystemAccessManager.GetAutoRequestID(strPrefix, lngLastReadyNumber, strSuffix, strFormat)

      End If

      '--------------------------------------------------------------------------------------------------
      '--- End Generate New ID
      '--------------------------------------------------------------------------------------------------

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Insert Into Request_Head ( "
      strSQL = strSQL & "  Company_Code, "
      strSQL = strSQL & "  Request_ID, "
      strSQL = strSQL & "  Emp_ID, "
      strSQL = strSQL & "  System_Code, "
      strSQL = strSQL & "  Request_By, "
      strSQL = strSQL & "  Request_Type, "
      strSQL = strSQL & "  Effective_Date, "
      strSQL = strSQL & "  Request_Status, "
      strSQL = strSQL & "  user_type, "
      strSQL = strSQL & "  Status, "
      strSQL = strSQL & "  Remarks, "
      strSQL = strSQL & "  OnBehalf_By, "
      strSQL = strSQL & "  Created_By, "
      strSQL = strSQL & "  Creation_Date, "
      strSQL = strSQL & "  LastUpdated_By, "
      strSQL = strSQL & "  LastUpdated_Date) "
      strSQL = strSQL & "Values ( "
      strSQL = strSQL & "  @company_code, "
      strSQL = strSQL & "  @request_id, "
      strSQL = strSQL & "  @emp_id, "
      strSQL = strSQL & "  @system_code, "
      strSQL = strSQL & "  @request_by, "
      strSQL = strSQL & "  @request_type, "
      strSQL = strSQL & "  @effective_date, "
      strSQL = strSQL & "  @request_status, "
      strSQL = strSQL & "  @user_type, "
      strSQL = strSQL & "  @status, "
      strSQL = strSQL & "  @remarks, "
      strSQL = strSQL & "  @onbehalf_by, "
      strSQL = strSQL & "  @created_by, "
      strSQL = strSQL & "  getdate(), "
      strSQL = strSQL & "  @lastupdated_by, "
      strSQL = strSQL & "  getdate() "
      strSQL = strSQL & ") "

      sqlCmd.CommandText = strSQL

      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rObjSystemAccess.Company_Code)
      sqlCmd.Parameters.AddWithValue("@request_id", rObjSystemAccess.Request_ID)
      sqlCmd.Parameters.AddWithValue("@emp_id", rObjSystemAccess.Employee_ID)
      sqlCmd.Parameters.AddWithValue("@system_code", rObjSystemAccess.System_Code)
      sqlCmd.Parameters.AddWithValue("@request_by", rObjSystemAccess.Request_By)
      sqlCmd.Parameters.AddWithValue("@request_type", rObjSystemAccess.Request_Type)
      sqlCmd.Parameters.AddWithValue("@effective_date", rObjSystemAccess.Requested_Effective_Date)
      sqlCmd.Parameters.AddWithValue("@request_status", rObjSystemAccess.Request_Status)
      sqlCmd.Parameters.AddWithValue("@user_type", rObjSystemAccess.User_Type)
      sqlCmd.Parameters.AddWithValue("@status", rObjSystemAccess.Status)
      sqlCmd.Parameters.AddWithValue("@remarks", rObjSystemAccess.Request_Remarks)
      sqlCmd.Parameters.AddWithValue("@onbehalf_by", rObjSystemAccess.OnBehalf_By)
      sqlCmd.Parameters.AddWithValue("@created_by", rObjSystemAccess.Created_By)
      sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjSystemAccess.LastUpdated_By)
      sqlCmd.ExecuteNonQuery()
      trnSQL.Commit()

      If (GeneralManager.GetIsAutoNumberMenuHeadConfig And rObjSystemAccess.Action = "INSERT") Then
        trnSQLLocked.Commit()
      End If
    Catch ex As SqlException
      trnSQL.Rollback()
      trnSQLLocked.Rollback()
      If (ex.Number = 2627 Or ex.Number = 2601) Then
        rObjMessage.MsgCode = "DuplicationRecordRequest"
        rObjMessage.MsgType = "W"
      Else
        rObjMessage.MsgCode = "InsertingUpdatingRequest"
        rObjMessage.MsgType = "E"
      End If
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      trnSQL.Dispose()
      conSQL.Close()
      conSQL.Dispose()
      trnSQLLocked.Dispose()
      conSQLLocked.Close()
      conSQLLocked.Dispose()
    End Try
    rObjMessage.ReturnKey = rObjSystemAccess.Request_ID
  End Sub

  Public Shared Sub UpdateRequestStatus(ByVal rObjSystemAccess As SystemAccess, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section update request status.                                   ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction()

    Try


      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Update Request_Head  "
      strSQL = strSQL & "Set    Status            = @status, "
      strSQL = strSQL & "       Request_Status    = @request_status, "
      strSQL = strSQL & "       LastUpdated_By    = @lastupdated_by, "
      strSQL = strSQL & "       LastUpdated_Date  = getdate() "
      strSQL = strSQL & "Where  Company_Code      = @company_code and "
      strSQL = strSQL & "       Request_ID        = @request_id "

      sqlCmd.CommandText = strSQL

      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rObjSystemAccess.Company_Code)
      sqlCmd.Parameters.AddWithValue("@request_id", rObjSystemAccess.Request_ID)
      sqlCmd.Parameters.AddWithValue("@status", rObjSystemAccess.Status)
      sqlCmd.Parameters.AddWithValue("@request_status", rObjSystemAccess.Request_Status)
      sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjSystemAccess.LastUpdated_By)
      sqlCmd.ExecuteNonQuery()

      If rObjSystemAccess.Request_Status = GeneralManager.GetRequestStatusPendingEffectiveDate Then
        strSQL = ""
        strSQL = strSQL & "Insert Into History_Head ( "
        strSQL = strSQL & "  Unikey, "
        strSQL = strSQL & "  Company_Code, "
        strSQL = strSQL & "  System_Code, "
        strSQL = strSQL & "  User_ID, "
        strSQL = strSQL & "  Request_Type, "
        strSQL = strSQL & "  Status, "
        strSQL = strSQL & "  HODApprover_By, "
        strSQL = strSQL & "  HODApprover_Date, "
        strSQL = strSQL & "  HODApprover_Remark, "
        strSQL = strSQL & "  Approver1_By,"
        strSQL = strSQL & "  Approver1_Date,"
        strSQL = strSQL & "  Approver1_Remark,"
        strSQL = strSQL & "  Effective_Date, "
        strSQL = strSQL & "  Request_ID, "
        strSQL = strSQL & "  Created_By, "
        strSQL = strSQL & "  Creation_Date) "
        strSQL = strSQL & "Values ( "
        strSQL = strSQL & "  (Select IsNull(Max(Unikey) + 1, 1) From History_Head), "
        strSQL = strSQL & "  @company_code, "
        strSQL = strSQL & "  @system_code, "
        strSQL = strSQL & "  @user_id, "
        strSQL = strSQL & "  @request_type, "
        strSQL = strSQL & "  @status, "
        strSQL = strSQL & "  @hodapprover_by, "
        strSQL = strSQL & "  @hodapprover_date, "
        strSQL = strSQL & "  @hodapprover_remark, "
        strSQL = strSQL & "  @approver1_by, "
        strSQL = strSQL & "  getdate(), "
        strSQL = strSQL & "  @approver1_remark, "
        strSQL = strSQL & "  @effective_date, "
        strSQL = strSQL & "  @request_id, "
        strSQL = strSQL & "  @created_by, "
        strSQL = strSQL & "  getdate() "
        strSQL = strSQL & ") "


        sqlCmd.CommandText = strSQL
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.AddWithValue("@company_code", rObjSystemAccess.Company_Code)
        sqlCmd.Parameters.AddWithValue("@system_code", rObjSystemAccess.System_Code)
        sqlCmd.Parameters.AddWithValue("@user_id", rObjSystemAccess.Employee_ID)
        sqlCmd.Parameters.AddWithValue("@request_type", rObjSystemAccess.Request_Type)
        sqlCmd.Parameters.AddWithValue("@status", GeneralManager.GetRequestStatusCompleted)
        sqlCmd.Parameters.AddWithValue("@hodapprover_by", rObjSystemAccess.HODApprover_By)
        sqlCmd.Parameters.AddWithValue("@hodapprover_date", rObjSystemAccess.HODApprover_Date)
        sqlCmd.Parameters.AddWithValue("@hodapprover_remark", rObjSystemAccess.HODApprover_Remark)
        sqlCmd.Parameters.AddWithValue("@approver1_by", rObjSystemAccess.LastUpdated_By)
        sqlCmd.Parameters.AddWithValue("@approver1_remark", rObjSystemAccess.Request_Remarks)
        sqlCmd.Parameters.AddWithValue("@created_by", rObjSystemAccess.Created_By)
        sqlCmd.Parameters.AddWithValue("@effective_date", IIf(rObjSystemAccess.Requested_Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeFullFormatConfig), rObjSystemAccess.Requested_Effective_Date))
        sqlCmd.Parameters.AddWithValue("@request_id", rObjSystemAccess.Request_ID)
        sqlCmd.ExecuteNonQuery()
      End If



      trnSQL.Commit()

    Catch ex As SqlException
      trnSQL.Rollback()
      rObjMessage.MsgCode = "UpdateRequestStatus"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      trnSQL.Dispose()
      conSQL.Close()
      conSQL.Dispose()
    End Try

  End Sub

  Public Shared Sub UpdateRequestEffectiveDate(ByVal rObjSystemAccess As SystemAccess, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section update request effective date                                   ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction()

    Try


      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Update Request_Head  "
      strSQL = strSQL & "Set    Effective_Date    = @effective_date, "
      strSQL = strSQL & "       Remarks           = @request_remarks, "
      strSQL = strSQL & "       LastUpdated_By    = @lastupdated_by, "
      strSQL = strSQL & "       LastUpdated_Date  = getdate() "
      strSQL = strSQL & "Where  Company_Code      = @company_code and "
      strSQL = strSQL & "       Request_ID        = @request_id "

      sqlCmd.CommandText = strSQL

      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rObjSystemAccess.Company_Code)
      sqlCmd.Parameters.AddWithValue("@request_id", rObjSystemAccess.Request_ID)
      sqlCmd.Parameters.AddWithValue("@request_remarks", rObjSystemAccess.Request_Remarks)
      sqlCmd.Parameters.AddWithValue("@effective_date", rObjSystemAccess.Requested_Effective_Date)
      sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjSystemAccess.LastUpdated_By)
      sqlCmd.ExecuteNonQuery()
      trnSQL.Commit()

    Catch ex As SqlException
      trnSQL.Rollback()
      rObjMessage.MsgCode = "UpdatingRequestEffectiveDate"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      trnSQL.Dispose()
      conSQL.Close()
      conSQL.Dispose()
    End Try

  End Sub


  Public Shared Sub UpdateRequestBy(ByVal rObjSystemAccess As SystemAccess, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section update request status.                                   ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction()

    Try


      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Update Request_Head  "
      strSQL = strSQL & "Set    Request_By        = @lastupdated_by, "
      strSQL = strSQL & "       LastUpdated_By    = @lastupdated_by, "
      strSQL = strSQL & "       LastUpdated_Date  = getdate() "
      strSQL = strSQL & "Where  Company_Code      = @company_code and "
      strSQL = strSQL & "       Request_ID        = @request_id "

      sqlCmd.CommandText = strSQL

      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rObjSystemAccess.Company_Code)
      sqlCmd.Parameters.AddWithValue("@request_id", rObjSystemAccess.Request_ID)
      sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjSystemAccess.LastUpdated_By)
      sqlCmd.ExecuteNonQuery()
      trnSQL.Commit()

    Catch ex As SqlException
      trnSQL.Rollback()
      rObjMessage.MsgCode = "UpdateRequestStatus"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      trnSQL.Dispose()
      conSQL.Close()
      conSQL.Dispose()
    End Try

  End Sub

#End Region

#Region "Public Functions (Request Item Apps)"
  Public Shared Function GetRequestItemApps(ByVal rStrCompanyCode As String, ByVal rStrRequestSysNo As String, ByRef rObjMessage As MessageObject) As List(Of SystemAccess)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Requests.                                           ---
    '-----------------------------------------------------------------------------------------
    Dim lstSystemAccess As List(Of SystemAccess) = New List(Of SystemAccess)
    Dim objSystemAccess As SystemAccess = Nothing
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim strSQL As String = ""

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""


      strSQL = strSQL & "Select a.Company_Code, b.System_Code, c.System_Description, c.System_CompanyName, c.System_Owner, c.Template_URL, "
      strSQL = strSQL & "       c.Conn_ServerName, c.Conn_DatabaseName, c.Conn_UserID, c.Conn_Password, "
      strSQL = strSQL & "       c.Access_TableName, c.Access_UserIDField, c.Access_StatusField, c.Access_StatusInactiveValue, "
      strSQL = strSQL & "       c.Navigate_Url, c.UserID_Format, c.Remark, c.Status, c.Approver1_By, c.Approver2_By, c.ApprovalCondition_Code "
      strSQL = strSQL & "From   Request_Item_Detail a "
      strSQL = strSQL & "         Inner Join Item_Head b ON a.Company_Code = b.Company_Code and a.Item_Code = b.Code and System_Code <> '' "
      strSQL = strSQL & "         Left Join Master_System c ON a.Company_Code = c.Company_Code and b.System_Code = c.System_Code "
      strSQL = strSQL & "Where  (a.Company_Code           = @company_code) and "
      strSQL = strSQL & "       a.RequestItemAction_Code  = @requestitemaction_code and "
      strSQL = strSQL & "       a.Request_SysNo           = @request_sysno "
      strSQL = strSQL & "Order by  c.System_Description "

      '------------------------------------------------------------------------------------------------
      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()

      sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rStrCompanyCode
      sqlCmd.Parameters.Add("@request_sysno", SqlDbType.VarChar).Value = rStrRequestSysNo
      sqlCmd.Parameters.Add("@RequestItemAction_Code", SqlDbType.VarChar).Value = GeneralManager.GetRequestItemActionRequest
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()

        objSystemAccess = New SystemAccess()
        objSystemAccess.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
        objSystemAccess.System_Code = sqlReader.GetString(sqlReader.GetOrdinal("System_Code"))
        objSystemAccess.System_Description = sqlReader.GetString(sqlReader.GetOrdinal("System_Description"))
        objSystemAccess.System_CompanyName = sqlReader.GetString(sqlReader.GetOrdinal("System_CompanyName"))

        objSystemAccess.Conn_ServerName = sqlReader.GetString(sqlReader.GetOrdinal("Conn_ServerName"))
        objSystemAccess.Conn_DatabaseName = sqlReader.GetString(sqlReader.GetOrdinal("Conn_DatabaseName"))
        objSystemAccess.Conn_UserId = sqlReader.GetString(sqlReader.GetOrdinal("Conn_UserID"))
        objSystemAccess.Conn_Password = SystemAccessManager.GetPasswordDecryption(sqlReader.GetString(sqlReader.GetOrdinal("Conn_Password")), "SAM@ICOF.")

        objSystemAccess.Access_TableName = sqlReader.GetString(sqlReader.GetOrdinal("Access_TableName"))
        objSystemAccess.Access_UserIDField = sqlReader.GetString(sqlReader.GetOrdinal("Access_UserIDField"))
        objSystemAccess.Access_StatusField = sqlReader.GetString(sqlReader.GetOrdinal("Access_StatusField"))
        objSystemAccess.Access_StatusInactiveValue = sqlReader.GetString(sqlReader.GetOrdinal("Access_StatusInactiveValue"))

        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Remark")).Equals(DBNull.Value)) Then
          objSystemAccess.Remark = sqlReader.GetString(sqlReader.GetOrdinal("Remark"))
        End If

        objSystemAccess.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))

        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("System_Owner")).Equals(DBNull.Value)) Then
          objSystemAccess.System_Owner = sqlReader.GetString(sqlReader.GetOrdinal("System_Owner"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Template_URL")).Equals(DBNull.Value)) Then
          objSystemAccess.Template_URL = sqlReader.GetString(sqlReader.GetOrdinal("Template_URL"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Navigate_Url")).Equals(DBNull.Value)) Then
          objSystemAccess.Navigate_Url = sqlReader.GetString(sqlReader.GetOrdinal("Navigate_Url"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("UserID_Format")).Equals(DBNull.Value)) Then
          objSystemAccess.UserID_Format = sqlReader.GetString(sqlReader.GetOrdinal("UserID_Format"))
        End If
        If (sqlReader.GetValue(sqlReader.GetOrdinal("ApprovalCondition_Code")).Equals(DBNull.Value)) Then
          objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval
        Else
          objSystemAccess.ApprovalCondition_Code = sqlReader.GetString(sqlReader.GetOrdinal("ApprovalCondition_Code"))
        End If


        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver1_By")).Equals(DBNull.Value)) Then
          objSystemAccess.Approver1_By = sqlReader.GetString(sqlReader.GetOrdinal("Approver1_By"))

        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver2_By")).Equals(DBNull.Value)) Then
          objSystemAccess.Approver2_By = sqlReader.GetString(sqlReader.GetOrdinal("Approver2_By"))

        End If
        lstSystemAccess.Add(objSystemAccess)
      End While
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingRequests"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return lstSystemAccess

  End Function
#End Region


End Class
