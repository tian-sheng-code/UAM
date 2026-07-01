Imports Microsoft.VisualBasic
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Data


Public Class EPSDB

#Region "Private Functions"

  Private Shared Function GetUserTableSortBy(ByVal rStrSort As String) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section sets sorting setting.                                             ---
    '-----------------------------------------------------------------------------------------

    Select Case rStrSort
      Case "User_ID"
        Return "a.User_ID"
      Case "User_ID DESC"
        Return "a.User_ID Desc"
      Case "User_Name DESC"
        Return "a.User_Name Desc"
      Case "Status_Desc"
        Return "b.Description"
      Case "Status_Desc DESC"
        Return "b.Description Desc"
      Case "Email"
        Return "a.Email"
      Case "Email DESC"
        Return "a.Email Desc"
      Case Else 'User_Name
        Return "a.User_Name"
    End Select

  End Function

  Private Shared Function GetMasterUserGroupTableSortBy(ByVal rStrSort As String) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section sets sorting setting.                                             ---
    '-----------------------------------------------------------------------------------------

    Select Case rStrSort
      Case "Code"
        Return "a.Code"
      Case "Code DESC"
        Return "a.Code Desc"
      Case "Description DESC"
        Return "a.Description Desc"
      Case "Status_Desc"
        Return "b.Description"
      Case "Status_Desc DESC"
        Return "b.Description Desc"
      Case "Sequence"
        Return "a.Sequence"
      Case "Sequence DESC"
        Return "a.Sequence Desc"
      Case Else 'Description
        Return "a.Description"
    End Select

  End Function

  Private Shared Function GetUsersByUserGroupTableSortBy(ByVal rStrSort As String) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section sets sorting setting.                                             ---
    '-----------------------------------------------------------------------------------------

    Select Case rStrSort
      Case "User_ID"
        Return "a.User_ID"
      Case "User_ID DESC"
        Return "a.User_ID Desc"
      Case "User_Name DESC"
        Return "b.User_Name Desc"
      Case Else 'Group_Desc
        Return "b.User_Name"
    End Select

  End Function

#End Region

#Region "Email Approval"

  Public Shared Function GenerateTransNo(ByRef rObjMessage As MessageObject) As String

    '--------------------------------------------------------------------------------------------------
    '--- Generate Transaction No
    '--------------------------------------------------------------------------------------------------
    Dim conSQLLocked As SqlConnection
    Dim sqlCmdLocked As SqlCommand
    Dim sqlReaderLocked As SqlDataReader

    Dim strSQL As String = ""
    Dim strPrefix As String = ""
    Dim strSuffix As String = ""
    Dim strFormat As String = ""
    Dim lngLastReadyNumber As Long

    conSQLLocked = New SqlConnection(GeneralManager.GetConnectionString)
    conSQLLocked.Open()
    Dim trnSQLLocked = conSQLLocked.BeginTransaction(GeneralManager.GetIsolationLevelLocked)

    Try

      sqlCmdLocked = New SqlCommand()
      sqlCmdLocked.Connection = conSQLLocked
      sqlCmdLocked.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmdLocked.Transaction = trnSQLLocked

      '------------------------------------------------------------------------------------------------
      strSQL = <string>
                 Update SYS_AutoNumberEPSTransaction 
                 SET LastReadyNumber = LastReadyNumber + 1
                 WHERE Company_Code = @Company_Code
               </string>.Value
      '------------------------------------------------------------------------------------------------
      sqlCmdLocked.CommandText = strSQL
      sqlCmdLocked.Parameters.Clear()
      sqlCmdLocked.Parameters.AddWithValue("@company_code", GeneralManager.GetCurrentCompanyCode)
      sqlCmdLocked.ExecuteNonQuery()
      '------------------------------------------------------------------------------------------------
      strSQL = <string>
                 SELECT *
                 FROM SYS_AutoNumberEPSTransaction 
                 WHERE Company_Code = @Company_Code
               </string>.Value
      '------------------------------------------------------------------------------------------------
      sqlCmdLocked.CommandText = strSQL
      sqlCmdLocked.Parameters.Clear()
      sqlCmdLocked.Parameters.AddWithValue("@company_code", GeneralManager.GetCurrentCompanyCode)

      If trnSQLLocked Is Nothing Then
        sqlReaderLocked = sqlCmdLocked.ExecuteReader(CommandBehavior.CloseConnection)
      Else
        sqlReaderLocked = sqlCmdLocked.ExecuteReader(CommandBehavior.Default)
      End If

      While sqlReaderLocked.Read()
        If Not sqlReaderLocked.IsDBNull(sqlReaderLocked.GetOrdinal("Prefix")) Then strPrefix = sqlReaderLocked.GetString(sqlReaderLocked.GetOrdinal("Prefix"))
        lngLastReadyNumber = sqlReaderLocked.GetInt64(sqlReaderLocked.GetOrdinal("LastReadyNumber")) - 1
        If Not sqlReaderLocked.IsDBNull(sqlReaderLocked.GetOrdinal("Suffix")) Then strSuffix = sqlReaderLocked.GetString(sqlReaderLocked.GetOrdinal("Suffix"))
        If Not sqlReaderLocked.IsDBNull(sqlReaderLocked.GetOrdinal("Format")) Then strFormat = sqlReaderLocked.GetString(sqlReaderLocked.GetOrdinal("Format"))
      End While

      sqlReaderLocked.Close()
      trnSQLLocked.Commit()

    Catch ex As SqlException
      trnSQLLocked.Rollback()
      rObjMessage.MsgCode = "GeneratingTransNo"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number

      Throw
    Finally

      trnSQLLocked.Dispose()
      conSQLLocked.Close()
      conSQLLocked.Dispose()
    End Try

    Return strPrefix & Format(lngLastReadyNumber, strFormat) & strSuffix
  End Function

  Public Shared Function ResetTransNo(ByRef rObjMessage As MessageObject) As Boolean

    '--------------------------------------------------------------------------------------------------
    '--- Reset TransNo
    '--------------------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""
    Dim blnSuccess As Boolean = False

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)

    Try

      conSQL.Open()

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      '------------------------------------------------------------------------------------------------
      strSQL = <string>
                 Update SYS_AutoNumberEPSTransaction 
                 SET LastReadyNumber = LastReadyNumber - 1
                 WHERE Company_Code = @Company_Code
               </string>.Value
      '------------------------------------------------------------------------------------------------
      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", GeneralManager.GetCurrentCompanyCode)
      sqlCmd.ExecuteNonQuery()
      blnSuccess = True

    Catch ex As SqlException
      rObjMessage.MsgCode = "ResettingTransNo"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return blnSuccess
  End Function

#End Region

#Region "User"

  Public Shared Function GetCurrentCompanyCode(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds user records.                                              ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim lstICTSUser As List(Of ICTS) = New List(Of ICTS)
    Dim strSQL As String = ""
    Dim strCurrentCompanyCode As String = ""


    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))

    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Select DISTINCT Company_Code  "
      strSQL = strSQL & "From   Company_Head as a Order by Company_Code"
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL

      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      If sqlReader.Read() Then
        strCurrentCompanyCode = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
      End If
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingCurrentCompanyCode"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return strCurrentCompanyCode

  End Function

  Public Shared Function GetCurrentCultureCode(ByVal rStrSystemCode As String, ByVal rStrCompanyCode As String, ByRef rObjMessage As MessageObject) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds user records.                                              ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim strSQL As String = ""
    Dim strCurrentCultureCode As String = ""


    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))

    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Select Value   "
      strSQL = strSQL & "From   SYS_Configuration "
      strSQL = strSQL & "Where  Company_Code = @company_code and "
      strSQL = strSQL & "       Code = @code "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@code", "EM_DEFAULT_CULTURE")

      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      If sqlReader.Read() Then
        strCurrentCultureCode = sqlReader.GetString(sqlReader.GetOrdinal("Value"))
      End If
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingCurrentCultureCode"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return strCurrentCultureCode

  End Function

    Public Shared Function GetUsers(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrCompanyCode As String, ByVal rStrUserID As String, ByVal rStrUserName As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String, Optional objSystemAccess As SystemAccess = Nothing) As List(Of EPS) 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds user records.                                              ---
        '-----------------------------------------------------------------------------------------

        Dim objUser As EPS
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim lstUser As List(Of EPS) = New List(Of EPS)
        Dim strSQL As String = ""
        Dim lstEmployeeMaster As List(Of Employee) = New List(Of Employee)
        If GeneralManager.GetFilterData = 1 Then
            lstEmployeeMaster = EmployeeManager.GetEmployees("", "", "", "", "", "", "", "", "", "", "", rObjMessage, "")
        End If

        If objSystemAccess Is Nothing Then
            objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)
        End If

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))

        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select a.Company_Code, a.User_ID, a.User_Name, "
            If rStrSourceTableType = GeneralManager.GetTemporaryTable Then
                strSQL = strSQL & "       a.Status, b.Description as xStatusDesc, a.Email, a.Emp_ID, a.Effective_Date "
            Else
                strSQL = strSQL & "       a.Status, b.Description as xStatusDesc, a.Email, a.Emp_ID "
            End If
            strSQL = strSQL & "From   User_Head" & rStrSourceTableType & " as a "
            strSQL = strSQL & "         Left Join SYS_UserHeadStatus as b on a.Status = b.Code and a.Company_Code = b.Company_Code "
            strSQL = strSQL & "Where  (a.User_ID like @user_id) and "
            strSQL = strSQL & "       (a.User_Name like @user_name) and "
            strSQL = strSQL & "       (a.Company_Code = @company_code) and "
            If lstEmployeeMaster.Count > 0 And GeneralManager.GetFilterData = 1 Then
                strSQL = strSQL & "  (a.Emp_ID in ( "
                For i = 0 To lstEmployeeMaster.Count - 1
                    If i <> 0 Then
                        strSQL = strSQL & ","
                    End If
                    strSQL = strSQL & " @emp_id" & i.ToString & " "
                Next
                strSQL = strSQL & "   )) and "
            End If
            strSQL = strSQL & "       (a.Status = @status or @status is null) "
            strSQL = strSQL & "Order  By " & GetUserTableSortBy(rStrSort) & " "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@user_id", "%" & rStrUserID & "%")
            sqlCmd.Parameters.AddWithValue("@user_name", "%" & rStrUserName & "%")
            sqlCmd.Parameters.AddWithValue("@status", IIf(rStrStatus = "", DBNull.Value, rStrStatus))
            If lstEmployeeMaster.Count > 0 And GeneralManager.GetFilterData = 1 Then
                For i = 0 To lstEmployeeMaster.Count - 1
                    sqlCmd.Parameters.AddWithValue("@emp_id" & i.ToString, lstEmployeeMaster(i).Employee_ID)
                Next
            End If
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objUser = New EPS()
                objUser.User_ID = sqlReader.GetString(sqlReader.GetOrdinal("User_ID"))
                objUser.System_Code = rStrSystemCode
                objUser.Source_Table_Type = rStrSourceTableType
                objUser.User_Name = sqlReader.GetString(sqlReader.GetOrdinal("User_Name"))
                objUser.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objUser.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))

                If (sqlReader.GetValue(sqlReader.GetOrdinal("xStatusDesc")).Equals(DBNull.Value)) Then
                    objUser.Status_Description = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
                Else
                    objUser.Status_Description = sqlReader.GetString(sqlReader.GetOrdinal("xStatusDesc"))
                End If
                If (sqlReader.GetValue(sqlReader.GetOrdinal("Email")).Equals(DBNull.Value)) Then
                    objUser.Email = ""
                Else
                    objUser.Email = sqlReader.GetString(sqlReader.GetOrdinal("Email"))
                End If
                If (sqlReader.GetValue(sqlReader.GetOrdinal("Emp_ID")).Equals(DBNull.Value)) Then
                    objUser.Employee_ID = ""
                Else
                    objUser.Employee_ID = sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID"))
                End If
                If rStrSourceTableType = GeneralManager.GetTemporaryTable Then
                    If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Effective_Date")).Equals(DBNull.Value)) Then
                        objUser.Effective_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
                        objUser.Effective_Time = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetTimeEntryFormatConfig)
                    End If
                End If
                lstUser.Add(objUser)
            End While
            sqlReader.Close()

            If rStrSourceTableType = GeneralManager.GetTemporaryTable() Then
                'Dim objApproval As Approval
                For i = 0 To lstUser.Count - 1
                    objUser = lstUser(i)
                    'objApproval = ApprovalManager.GetApprovalStatus(rStrSystemCode, objUser.User_ID, rObjMessage)
                    'objUser.Approval_Status = objApproval.Status
                    'objUser.Approval_Status_Desc = objApproval.Status_Desc
                    'objUser.Approver1_Remark = ""
                    'If objApproval.Approver1_Remark <> "" Then
                    '  objUser.Approver1_Remark = objUser.Approver1_Remark & objApproval.Approver1_ByName & ": " & objApproval.Approver1_Remark & "<br />"
                    'End If
                    'If objApproval.Approver2_Remark <> "" Then
                    '  objUser.Approver1_Remark = objUser.Approver1_Remark & objApproval.Approver2_ByName & ": " & objApproval.Approver2_Remark & "<br />"
                    'End If
                    objUser.Source_Table_Type = GeneralManager.GetTemporaryTable
                Next
            End If

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingUsers"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return lstUser

    End Function

    Public Shared Function GetUser(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrCompanyCode As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject) As EPS

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a user record.                                             ---
    '-----------------------------------------------------------------------------------------

    Dim objUser As EPS = Nothing
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim strSQL As String = ""

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL.Open()
    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Select * "
      strSQL = strSQL & "From   User_Head" & rStrSourceTableType & " "
      strSQL = strSQL & "Where  (Company_Code = @company_code) and "
      strSQL = strSQL & "       (User_ID = @user_id) "
      '------------------------------------------------------------------------------------------------
      ' user group
      '----------------------------------------------------------------------------------------------------
      strSQL = strSQL & ";select b.Code, b.Description, a.Active_From, a.Active_Until "
      strSQL = strSQL & "from User_Group" & rStrSourceTableType & " a "
      strSQL = strSQL & "  join Master_UserGroup b on a.Company_Code = b.Company_Code and a.Group_Code = b.Code "
      strSQL = strSQL & "where a.user_id = @user_id "
      strSQL = strSQL & "  and a.company_code = @company_code "
      strSQL = strSQL & "order by b.Description "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@user_id", rStrUserID)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objUser = New EPS()
        objUser.User_ID = sqlReader.GetString(sqlReader.GetOrdinal("User_ID"))
        objUser.System_Code = rStrSystemCode
        objUser.Source_Table_Type = rStrSourceTableType
        objUser.System_Description = objSystemAccess.System_Description
        objUser.System_CompanyName = objSystemAccess.System_CompanyName
        objUser.User_Login_ID = sqlReader.GetString(sqlReader.GetOrdinal("Login_User_ID"))
        objUser.User_Name = sqlReader.GetString(sqlReader.GetOrdinal("User_Name"))
        objUser.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
        objUser.Password = sqlReader.GetString(sqlReader.GetOrdinal("Password"))
        objUser.Email = sqlReader.GetString(sqlReader.GetOrdinal("Email"))
        If (sqlReader.GetValue(sqlReader.GetOrdinal("Emp_ID")).Equals(DBNull.Value)) Then
          objUser.Employee_ID = ""
        Else
          objUser.Employee_ID = sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID"))
        End If
        objUser.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))

        If (sqlReader.GetValue(sqlReader.GetOrdinal("Active_From")).Equals(DBNull.Value)) Then
          objUser.Active_From = ""
        Else
          objUser.Active_From = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Active_From")), GeneralManager.GetDateTimeEntryFormatConfig)
        End If

        If (sqlReader.GetValue(sqlReader.GetOrdinal("Active_Until")).Equals(DBNull.Value)) Then
          objUser.Active_Until = ""
        Else
          objUser.Active_Until = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Active_Until")), GeneralManager.GetDateTimeEntryFormatConfig)
        End If

        objUser.Section_ID = StandardUserManager.GetUserObjectProperty().Section_ID
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Created_By")) Then objUser.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Creation_Date")) Then objUser.Creation_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date")), GeneralManager.GetDateTimeFullFormatConfig)
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("LastUpdated_By")) Then objUser.LastUpdated_By = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("LastUpdated_Date")) Then objUser.LastUpdated_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("LastUpdated_Date")), GeneralManager.GetDateTimeFullFormatConfig)
        If rStrSourceTableType = GeneralManager.GetTemporaryTable Then
          If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Effective_Date")).Equals(DBNull.Value)) Then
            objUser.Effective_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
            objUser.Effective_Time = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetTimeEntryFormatConfig)
          End If
        End If
      End While

      '---user group
      sqlReader.NextResult()
      While sqlReader.Read()
        Dim objItem As EPS.UserGroup = New EPS.UserGroup()
        objItem.Code = sqlReader.GetString(sqlReader.GetOrdinal("Code"))
        objItem.Description = sqlReader.GetString(sqlReader.GetOrdinal("Description"))
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Active_From")) Then
          objItem.Active_From = sqlReader.GetDateTime(sqlReader.GetOrdinal("Active_From")).ToString(GeneralManager.GetDateTimeEntryFormatConfig)
        End If
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Active_Until")) Then
          objItem.Active_Until = sqlReader.GetDateTime(sqlReader.GetOrdinal("Active_Until")).ToString(GeneralManager.GetDateTimeEntryFormatConfig)
        End If
        objUser.UserGroupList.Add(objItem)
      End While

      sqlReader.Close()
      If objUser IsNot Nothing Then ApprovalManager.FillApprovalStatus(objUser, rStrSourceTableType, rObjMessage)

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingUser"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return objUser

  End Function

  Public Shared Function GetUserID(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrCompanyCode As String, ByVal rStrLoginID As String, ByRef rObjMessage As MessageObject) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section return auto-generated UserID for existing user                   ---
    '-----------------------------------------------------------------------------------------

    Dim userID As String = ""
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL.Open()
    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Select User_ID "
      strSQL = strSQL & "From   User_Head" & rStrSourceTableType & " "
      strSQL = strSQL & "Where  (Company_Code = @company_code) and "
      strSQL = strSQL & "       (Login_User_ID = @login_user_id) "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@login_user_id", rStrLoginID)
      userID = sqlCmd.ExecuteScalar()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GetUserID"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return userID

  End Function

  Public Shared Sub InsertUpdateUser(ByVal rObjUser As EPS, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section inserts/updates user record.                                     ---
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
    Dim strAutoUserID As String = ""
    Dim blnSetAutoUserID As Boolean = rObjUser.Action = "INSERT" And rObjUser.Source_Table_Type = ""

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rObjUser.System_Code, rObjMessage)
    rObjUser.System_Description = objSystemAccess.System_Description
    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))

    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

    conSQLLocked = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQLLocked.Open()
    Dim trnSQLLocked = conSQLLocked.BeginTransaction(GeneralManager.GetIsolationLevelLocked)

    Try

      '--------------------------------------------------------------------------------------------------
      '--- Begin Generate New ID
      '--------------------------------------------------------------------------------------------------
      '--- AutoID will be generated only when save to User_Head or AppOwner approved
      If (blnSetAutoUserID) Then

        sqlCmdLocked = New SqlCommand()
        sqlCmdLocked.Connection = conSQLLocked
        sqlCmdLocked.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
        sqlCmdLocked.Transaction = trnSQLLocked

        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "Update SYS_AutoNumber "
        strSQL = strSQL & "Set    LastReadyNumber = LastReadyNumber + 1 "
        strSQL = strSQL & "Where  Company_Code    = @company_code And "
        strSQL = strSQL & "       Section_Code    = @section_code "
        '------------------------------------------------------------------------------------------------
        sqlCmdLocked.CommandText = strSQL
        sqlCmdLocked.Parameters.Clear()
        sqlCmdLocked.Parameters.AddWithValue("@company_code", rObjUser.Company_Code)
        sqlCmdLocked.Parameters.AddWithValue("@section_code", "USERHEAD")
        sqlCmdLocked.ExecuteNonQuery()

        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "Select * "
        strSQL = strSQL & "From   SYS_AutoNumber "
        strSQL = strSQL & "Where  Company_Code = @company_code And "
        strSQL = strSQL & "       Section_Code = @section_code "
        '------------------------------------------------------------------------------------------------
        sqlCmdLocked.CommandText = strSQL
        sqlCmdLocked.Parameters.Clear()
        sqlCmdLocked.Parameters.AddWithValue("@company_code", rObjUser.Company_Code)
        sqlCmdLocked.Parameters.AddWithValue("@section_code", "USERHEAD")
        If trnSQLLocked Is Nothing Then
          sqlReaderLocked = sqlCmdLocked.ExecuteReader(CommandBehavior.CloseConnection)
        Else
          sqlReaderLocked = sqlCmdLocked.ExecuteReader(CommandBehavior.Default)
        End If

        While sqlReaderLocked.Read()
          If Not sqlReaderLocked.IsDBNull(sqlReaderLocked.GetOrdinal("Prefix")) Then strPrefix = sqlReaderLocked.GetString(sqlReaderLocked.GetOrdinal("Prefix"))
          '---EPS is last number, not ready number
          lngLastReadyNumber = sqlReaderLocked.GetInt64(sqlReaderLocked.GetOrdinal("LastReadyNumber"))
          If Not sqlReaderLocked.IsDBNull(sqlReaderLocked.GetOrdinal("Suffix")) Then strSuffix = sqlReaderLocked.GetString(sqlReaderLocked.GetOrdinal("Suffix"))
          If Not sqlReaderLocked.IsDBNull(sqlReaderLocked.GetOrdinal("Format")) Then strFormat = sqlReaderLocked.GetString(sqlReaderLocked.GetOrdinal("Format"))
        End While
        sqlReaderLocked.Close()

        strAutoUserID = StandardUserManager.GetAutoUserID(strPrefix, lngLastReadyNumber, strSuffix, strFormat)

      End If

      '--------------------------------------------------------------------------------------------------
      '--- End Generate New ID
      '--------------------------------------------------------------------------------------------------

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL

      '--- Insert / Update

      If (rObjUser.Action = "INSERT") Then 'INSERT
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        If rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          strSQL = "if exists(select top 1 1 from User_Head" & GeneralManager.GetTemporaryTable & " where User_ID = @user_id) "
          strSQL = strSQL & "Delete from User_Head" & GeneralManager.GetTemporaryTable & " where User_ID = @user_id "
        End If
        strSQL = strSQL & "Insert Into User_Head" & rObjUser.Source_Table_Type & " ( "
        strSQL = strSQL & "  Company_Code, "
        strSQL = strSQL & "  User_ID, "
        strSQL = strSQL & "  Login_User_ID, "
        strSQL = strSQL & "  User_Name, "
        strSQL = strSQL & "  Password, "
        strSQL = strSQL & "  Email, "
        strSQL = strSQL & "  Emp_ID, "
        strSQL = strSQL & "  Status, "
        If rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          strSQL = strSQL & "   Effective_Date, "
        End If
        strSQL = strSQL & "  Culture_Code, "
        strSQL = strSQL & "  Active_From, "
        strSQL = strSQL & "  Active_Until, "
        strSQL = strSQL & "  Created_By, "
        strSQL = strSQL & "  Creation_Date, "
        strSQL = strSQL & "  LastUpdated_By, "
        strSQL = strSQL & "  LastUpdated_Date) "
        strSQL = strSQL & "Values ( "
        strSQL = strSQL & "  @company_code, "
        strSQL = strSQL & "  @user_id, "
        strSQL = strSQL & "  @login_user_id, "
        strSQL = strSQL & "  @user_name, "
        strSQL = strSQL & "  @password, "
        strSQL = strSQL & "  @email, "
        strSQL = strSQL & "  @emp_id, "
        strSQL = strSQL & "  @status, "
        If rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          strSQL = strSQL & "   @Effective_Date,"
        End If
        strSQL = strSQL & "  @culture_code, "
        strSQL = strSQL & "  @active_from, "
        strSQL = strSQL & "  @active_until, "
        strSQL = strSQL & "  @created_by, "
        strSQL = strSQL & "  @creation_date, "
        strSQL = strSQL & "  @lastupdated_by, "
        strSQL = strSQL & "  getdate() "
        strSQL = strSQL & ") "
        '------------------------------------------------------------------------------------------------
      Else 'UPDATE
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "Update User_Head" & rObjUser.Source_Table_Type & " "
        strSQL = strSQL & "Set    User_Name        = @user_name, "
        strSQL = strSQL & "       Email            = @email, "
        strSQL = strSQL & "       Emp_ID           = @emp_id, "
        strSQL = strSQL & "       Status           = @status, "
        If rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          strSQL = strSQL & "       Effective_Date  = @Effective_Date, "
        End If
        strSQL = strSQL & "       Active_From      = @active_from, "
        strSQL = strSQL & "       Active_Until     = @active_until, "
        strSQL = strSQL & "       LastUpdated_By   = @lastupdated_by, "
        strSQL = strSQL & "       LastUpdated_Date = getdate() "
        strSQL = strSQL & "Where  Company_Code     = @company_code and "
        strSQL = strSQL & "       User_ID          = @user_id "
        '------------------------------------------------------------------------------------------------
      End If

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rObjUser.Company_Code)
      If blnSetAutoUserID Then
        sqlCmd.Parameters.AddWithValue("@user_id", strAutoUserID)
      Else
        sqlCmd.Parameters.AddWithValue("@user_id", rObjUser.User_ID)
      End If
      sqlCmd.Parameters.AddWithValue("@user_name", rObjUser.User_Name)
      sqlCmd.Parameters.AddWithValue("@password", rObjUser.Password)
      sqlCmd.Parameters.AddWithValue("@email", rObjUser.Email)
      sqlCmd.Parameters.AddWithValue("@emp_id", rObjUser.Employee_ID)
      sqlCmd.Parameters.AddWithValue("@status", rObjUser.Status)
      sqlCmd.Parameters.AddWithValue("@active_from", IIf(rObjUser.Active_From = "", DBNull.Value, GeneralManager.GetFormattedDate(rObjUser.Active_From)))
      sqlCmd.Parameters.AddWithValue("@active_until", IIf(rObjUser.Active_Until = "", DBNull.Value, GeneralManager.GetFormattedDate(rObjUser.Active_Until)))
      sqlCmd.Parameters.AddWithValue("@created_by", rObjUser.Created_By)
      sqlCmd.Parameters.AddWithValue("@creation_date", rObjUser.Creation_Date)
      sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjUser.LastUpdated_By)
      sqlCmd.Parameters.AddWithValue("@Effective_Date", IIf(rObjUser.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjUser.Effective_Date & " " & rObjUser.Effective_Time))
      sqlCmd.Parameters.AddWithValue("@login_user_id", rObjUser.Employee_ID)
      sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetENLanguage)
      sqlCmd.ExecuteNonQuery()

      '---------------------------------------------------------------------------------------------------
      ' save user group
      '---------------------------------------------------------------------------------------------------
      Dim strList As String = ""
      For Each objItem As EPS.UserGroup In rObjUser.UserGroupList
        strSQL = ""
        strSQL = strSQL & "if exists(select top 1 1 from user_group" & rObjUser.Source_Table_Type & " where Company_Code = @company_code and User_ID = @user_id and Group_Code = @code) "
        strSQL = strSQL & "update user_group" & rObjUser.Source_Table_Type & " set "
        strSQL = strSQL & "  active_from = @active_from, "
        strSQL = strSQL & "  active_until = @active_until, "
        strSQL = strSQL & "  lastUpdated_By = @created_by, "
        strSQL = strSQL & "  lastUpdated_Date = getdate() "
        strSQL = strSQL & "where Company_Code = @company_code "
        strSQL = strSQL & "  and User_ID = @user_id "
        strSQL = strSQL & "  and Group_Code = @code "
        strSQL = strSQL & "else "
        strSQL = strSQL & "insert into user_group" & rObjUser.Source_Table_Type & " ( "
        strSQL = strSQL & "  Company_Code, "
        strSQL = strSQL & "  User_ID, "
        strSQL = strSQL & "  Group_Code, "
        strSQL = strSQL & "  Active_From, "
        strSQL = strSQL & "  Active_Until, "
        strSQL = strSQL & "  Created_By, "
        strSQL = strSQL & "  Creation_Date, "
        strSQL = strSQL & "  LastUpdated_By, "
        strSQL = strSQL & "  LastUpdated_Date "
        strSQL = strSQL & ") values ( "
        strSQL = strSQL & "  @company_code, "
        strSQL = strSQL & "  @auto_user_id, "
        strSQL = strSQL & "  @code, "
        strSQL = strSQL & "  @active_from, "
        strSQL = strSQL & "  @active_until, "
        strSQL = strSQL & "  @created_by, "
        strSQL = strSQL & "  getdate(), "
        strSQL = strSQL & "  @created_by, "
        strSQL = strSQL & "  getdate() "
        strSQL = strSQL & ")"

        sqlCmd.CommandText = strSQL
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.AddWithValue("@company_code", rObjUser.Company_Code)
        If blnSetAutoUserID Then
          sqlCmd.Parameters.AddWithValue("@auto_user_id", strAutoUserID)
        Else
          sqlCmd.Parameters.AddWithValue("@auto_user_id", rObjUser.User_ID)
        End If
        sqlCmd.Parameters.AddWithValue("@user_id", rObjUser.User_ID)
        sqlCmd.Parameters.AddWithValue("@code", objItem.Code)
        sqlCmd.Parameters.AddWithValue("@active_from", IIf(String.IsNullOrEmpty(objItem.Active_From), DBNull.Value, objItem.Active_From))
        sqlCmd.Parameters.AddWithValue("@active_until", IIf(String.IsNullOrEmpty(objItem.Active_Until), DBNull.Value, objItem.Active_Until))
        sqlCmd.Parameters.AddWithValue("@created_by", rObjUser.LastUpdated_By)
        sqlCmd.ExecuteNonQuery()

        strList = strList & ",'" & objItem.Code.Replace("'", "''") & "'"
      Next

      strSQL = ""
      strSQL = strSQL & "delete user_group" & rObjUser.Source_Table_Type & " "
      strSQL = strSQL & "where Company_Code = @company_code "
      strSQL = strSQL & "  and User_ID = @user_id "
      strSQL = strSQL & "  and Group_Code not in (''" & strList & ")"
      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rObjUser.Company_Code)
      sqlCmd.Parameters.AddWithValue("@user_id", rObjUser.User_ID)
      sqlCmd.ExecuteNonQuery()

      'set auto user id
      If blnSetAutoUserID Then rObjUser.User_ID = strAutoUserID

      trnSQL.Commit()
      If blnSetAutoUserID Then trnSQLLocked.Commit()

      '---save one copy in UAM
      BaseUserManager.InsertUpdateApplicationUser(rObjUser)

    Catch ex As SqlException
      trnSQL.Rollback()
      trnSQLLocked.Rollback()
      If (ex.Number = 2627 Or ex.Number = 2601) Then
        rObjMessage.MsgCode = "DuplicationRecordUser"
        rObjMessage.MsgType = "W"
      Else
        rObjMessage.MsgCode = "InsertingUpdatingUser"
        rObjMessage.MsgType = "E"
      End If
      rObjMessage.MsgNumber = ex.Number
      Throw
    Catch exMsg As Exception
      trnSQL.Rollback()
      rObjMessage.MsgCode = "InsertingUpdatingUser"
      rObjMessage.MsgType = "E"
      Throw
    Finally
      trnSQLLocked.Dispose()
      conSQLLocked.Close()
      conSQLLocked.Dispose()
      trnSQL.Dispose()
      conSQL.Close()
      conSQL.Dispose()
    End Try

    rObjMessage.ReturnKey = rObjUser.User_ID

  End Sub

  Public Shared Sub UpdateEffectiveDate(ByVal rObjUser As BaseUser, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section inserts/updates user record.                                     ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand

    Dim strSQL As String = ""

    Dim strPrefix As String = ""
    Dim lngLastReadyNumber As Long = 0
    Dim strSuffix As String = ""
    Dim strFormat As String = ""
    Dim strAutoUserID As String = ""

    Dim objSystemAccess As SystemAccess
    Dim strConnString As String = rStrConnString
    If String.IsNullOrEmpty(strConnString) Then strConnString = GeneralManager.GetConnectionString

    objSystemAccess = SystemAccessManager.GetServer(rObjUser.System_Code, strConnString, rObjMessage)
    rObjUser.System_Description = objSystemAccess.System_Description
    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))

    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

    Try
      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL

      strSQL = ""
      strSQL = strSQL & "Update User_Head" & rObjUser.Source_Table_Type & " "
      strSQL = strSQL & "Set    Effective_Date  = @Effective_Date "
      strSQL = strSQL & "       LastUpdated_By   = @lastupdated_by, "
      strSQL = strSQL & "       LastUpdated_Date = getdate() "
      strSQL = strSQL & "Where  Company_Code     = @company_code and "
      strSQL = strSQL & "       Emp_ID           = @emp_id "
      '------------------- 
      sqlCmd.CommandText = strSQL
      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rObjUser.Company_Code)
      sqlCmd.Parameters.AddWithValue("@emp_id", rObjUser.Employee_ID)
      sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjUser.LastUpdated_By)
      sqlCmd.Parameters.AddWithValue("@Effective_Date", IIf(rObjUser.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjUser.Effective_Date & " " & rObjUser.Effective_Time))

      sqlCmd.ExecuteNonQuery()
    Catch ex As SqlException
      trnSQL.Rollback()
      If (ex.Number = 2627 Or ex.Number = 2601) Then
        rObjMessage.MsgCode = "DuplicationRecordUser"
        rObjMessage.MsgType = "W"
      Else
        rObjMessage.MsgCode = "InsertingUpdatingUser"
        rObjMessage.MsgType = "E"
      End If
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      trnSQL.Dispose()
      conSQL.Close()
      conSQL.Dispose()
    End Try

    rObjMessage.ReturnKey = rObjUser.User_ID

  End Sub


  Public Shared Sub DeleteUser(ByVal rObjUser As EPS, ByVal rMassDisabled As Boolean, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section deletes user record.                                             ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rObjUser.System_Code, rObjMessage)

    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))

    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL

      If rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        strSQL = ""
        strSQL = strSQL & "Delete User_Group" & rObjUser.Source_Table_Type & " "
        strSQL = strSQL & "Where  Company_Code = @company_code and "
        strSQL = strSQL & "       User_ID      = @user_id "
        strSQL = strSQL & "Delete User_Head" & rObjUser.Source_Table_Type & " "
        strSQL = strSQL & "Where  Company_Code = @company_code and "
        strSQL = strSQL & "       User_ID      = @user_id "
        '------------------------------------------------------------------------------------------------
        sqlCmd.CommandText = strSQL
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.AddWithValue("@company_code", rObjUser.Company_Code)
        If rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable And rObjUser.Request_Type = GeneralManager.GetRequestNew Then
          sqlCmd.Parameters.AddWithValue("@user_id", rObjUser.User_Login_ID)
        Else
          sqlCmd.Parameters.AddWithValue("@user_id", rObjUser.User_ID)
        End If
        sqlCmd.ExecuteNonQuery()

      Else

        Dim objUserTemp As EPS = GetUser(rObjUser.System_Code, "", rObjUser.Company_Code, rObjUser.User_ID, Nothing)
        objUserTemp.Action = "INSERT"
        objUserTemp.Status = rObjUser.Status
        objUserTemp.Source_Table_Type = GeneralManager.GetTemporaryTable()
        objUserTemp.Effective_Date = rObjUser.Effective_Date
        objUserTemp.Effective_Time = rObjUser.Effective_Time
        InsertUpdateUser(objUserTemp, Nothing)

      End If

      trnSQL.Commit()

      If rObjUser.Source_Table_Type <> GeneralManager.GetTemporaryTable Then


      End If

    Catch ex As Exception
      trnSQL.Rollback()
      rObjMessage.MsgCode = "DeletingUser"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgBody = ex.Message
      Throw
    Finally
      trnSQL.Dispose()
      conSQL.Close()
      conSQL.Dispose()
    End Try

  End Sub

  Public Shared Sub UpdateUserStatus(ByVal rObjUser As EPS, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section updates user password.                                           ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rObjUser.System_Code, rObjMessage)

    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))

    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Update User_Head "
      strSQL = strSQL & "Set    Status          = @status, "
      strSQL = strSQL & "       LastUpdated_By   = @lastupdated_by, "
      strSQL = strSQL & "       LastUpdated_Date = getdate() "
      strSQL = strSQL & "Where  User_ID          = @user_id "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@user_id", rObjUser.User_ID)
      sqlCmd.Parameters.AddWithValue("@status", rObjUser.Status)
      sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjUser.LastUpdated_By)
      sqlCmd.ExecuteNonQuery()

      trnSQL.Commit()

    Catch ex As SqlException
      trnSQL.Rollback()
      rObjMessage.MsgCode = "UpdatingUserStatus"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      trnSQL.Dispose()
      conSQL.Close()
      conSQL.Dispose()
    End Try

  End Sub

  Public Shared Function GetMasterList(ByVal rStrSystemCode As String, ByVal rStrCompanyCode As String, ByVal rStrSourceTable As String, ByRef rObjMessage As MessageObject) As DataSet

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master list information.                                   ---
    '-----------------------------------------------------------------------------------------

    Dim dtsThis As DataSet = New DataSet
    Dim sqlAdapter As SqlDataAdapter
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Select * "
      strSQL = strSQL & "From   " & rStrSourceTable & " "
      strSQL = strSQL & "Where  Company_Code = @company_code "
      strSQL = strSQL & "Order  By Sequence "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlAdapter = New SqlDataAdapter(sqlCmd)
      sqlAdapter.Fill(dtsThis)

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingMasterList"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return dtsThis

  End Function

  Public Shared Function GetSYSCodeList(ByVal rStrSystemCode As String, ByVal rStrCompanyCode As String, ByVal rStrSourceTable As String, ByRef rObjMessage As MessageObject) As DataSet

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master list information.                                   ---
    '-----------------------------------------------------------------------------------------

    Dim dtsThis As DataSet = New DataSet
    Dim sqlAdapter As SqlDataAdapter
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Select * "
      strSQL = strSQL & "From   SYS_Code "
      strSQL = strSQL & "Where  Company_Code = @company_code and "
      strSQL = strSQL & "       Section_Code = @section_code and "
      strSQL = strSQL & "       Culture_Code = @culture_code "
      strSQL = strSQL & "Order  By Sequence "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@section_code", rStrSourceTable)
      sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetENLanguage)
      sqlAdapter = New SqlDataAdapter(sqlCmd)
      sqlAdapter.Fill(dtsThis)

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingMasterList"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return dtsThis

  End Function

  Public Shared Function GetUsersByUserGroup(ByVal rStrSystemCode As String, ByVal rStrCompanyCode As String, ByVal rStrUserGroupID As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of User) 'ok

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds user and group records.                                    ---
    '-----------------------------------------------------------------------------------------

    Dim objUser As User
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim lstUser As List(Of User) = New List(Of User)
    Dim strSQL As String = ""

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "select a.Group_Code, a.User_ID, b.User_Name as xUserName, b.Email  "
      strSQL = strSQL & "From   User_Group as a "
      strSQL = strSQL & "         Left Join User_Head as b on a.User_ID = b.User_ID and a.Company_Code = b.Company_Code "
      strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
      strSQL = strSQL & "       (a.Group_Code = @group_code) and "
      strSQL = strSQL & "       (convert(varchar,a.Active_From,112)  <= convert(varchar,GetDate(),112) or a.Active_From  is null) and "
      strSQL = strSQL & "       (convert(varchar,a.Active_Until,112) >= convert(varchar,GetDate(),112) or a.Active_Until is null) "
      strSQL = strSQL & "Order  By " & GetUsersByUserGroupTableSortBy(rStrSort) & " "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@group_code", rStrUserGroupID)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objUser = New User(sqlReader.GetString(sqlReader.GetOrdinal("User_ID")))
        objUser.Group_Code = sqlReader.GetString(sqlReader.GetOrdinal("Group_Code"))

        If (sqlReader.GetValue(sqlReader.GetOrdinal("xUserName")).Equals(DBNull.Value)) Then
          objUser.User_Name = sqlReader.GetString(sqlReader.GetOrdinal("User_ID"))
        Else
          objUser.User_Name = sqlReader.GetString(sqlReader.GetOrdinal("xUserName"))
        End If

        If (sqlReader.GetValue(sqlReader.GetOrdinal("Email")).Equals(DBNull.Value)) Then
          objUser.Email = ""
        Else
          objUser.Email = sqlReader.GetString(sqlReader.GetOrdinal("Email"))
        End If

        lstUser.Add(objUser)
      End While
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingUserGroups"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return lstUser

  End Function
  
#End Region

#Region "User Group"

  Public Shared Function GetMasterUserGroups(ByVal rStrSystemCode As String, ByVal rStrCompanyCode As String, ByVal rStrCode As String, ByVal rStrDescription As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of EPS.UserGroup) 'ok

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master records.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim objUserGroup As EPS.UserGroup
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim lstMaster As List(Of EPS.UserGroup) = New List(Of EPS.UserGroup)
    Dim strSQL As String = ""
    Dim strCulture As String = GetCurrentCultureCode(rStrSystemCode, rStrCompanyCode, rObjMessage)

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Select a.Company_Code, a.Code, a.Description, a.Description_Local, a.Sequence, "
      strSQL = strSQL & "       a.Status, b.Description as xStatusDesc "
      strSQL = strSQL & "From   Master_UserGroup as a "
      strSQL = strSQL & "Left Join Sys_Code b on a.company_code = b.company_code and a.Status = b.Code and b.Section_code='Active_Inactive' and b.Culture_Code = @culture_code "
      strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
      strSQL = strSQL & "       (a.Code like @code) and "
      strSQL = strSQL & "       (a.Description like @description) and "
      strSQL = strSQL & "       (a.Status = @status or @status is null) "
      strSQL = strSQL & "Order  By " & GetMasterUserGroupTableSortBy(rStrSort) & " "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@code", "%" & rStrCode & "%")
      sqlCmd.Parameters.AddWithValue("@description", "%" & rStrDescription & "%")
      sqlCmd.Parameters.AddWithValue("@status", IIf(rStrStatus = "", DBNull.Value, rStrStatus))
      sqlCmd.Parameters.AddWithValue("@culture_code", strCulture)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objUserGroup = New EPS.UserGroup()
        objUserGroup.System_Code = rStrSystemCode
        objUserGroup.Code = sqlReader.GetString(sqlReader.GetOrdinal("Code"))
        objUserGroup.Description = sqlReader.GetString(sqlReader.GetOrdinal("Description"))
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Description_Local")) Then objUserGroup.Description_Local = sqlReader.GetString(sqlReader.GetOrdinal("Description_Local"))
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Sequence")) Then objUserGroup.Sequence = sqlReader.GetInt32(sqlReader.GetOrdinal("Sequence"))
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Status")) Then objUserGroup.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("xStatusDesc")) Then objUserGroup.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("xStatusDesc"))
        lstMaster.Add(objUserGroup)
      End While
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingMasters"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return lstMaster

  End Function

  Public Shared Function GetMasterUserGroup(ByVal rStrSystemCode As String, ByVal rStrCompanyCode As String, ByVal rStrCode As String, ByRef rObjMessage As MessageObject) As EPS.UserGroup

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a master record.                                           ---
    '-----------------------------------------------------------------------------------------

    Dim objUserGroup As EPS.UserGroup = Nothing
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim strSQL As String = ""

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL.Open()


    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Select * "
      strSQL = strSQL & "From   Master_UserGroup "
      strSQL = strSQL & "Where  (Company_Code = @company_code) and "
      strSQL = strSQL & "       (Code = @code) "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@code", rStrCode)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objUserGroup = New EPS.UserGroup()
        objUserGroup.System_Code = rStrSystemCode
        objUserGroup.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
        objUserGroup.Code = sqlReader.GetString(sqlReader.GetOrdinal("Code"))
        objUserGroup.Description = sqlReader.GetString(sqlReader.GetOrdinal("Description"))
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Description_Local")) Then objUserGroup.Description_Local = sqlReader.GetString(sqlReader.GetOrdinal("Description_Local"))
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Sequence")) Then objUserGroup.Sequence = sqlReader.GetInt32(sqlReader.GetOrdinal("Sequence"))
        objUserGroup.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
      End While
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingMaster"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return objUserGroup

  End Function

  Public Shared Sub InsertUpdateMasterUserGroup(ByVal rObjUserGroup As EPS.UserGroup, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section inserts/updates master record.                                   ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rObjUserGroup.System_Code, rObjMessage)

    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL.Open()

    Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL

      If (rObjUserGroup.Action = "INSERT") Then 'INSERT
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "Insert Into Master_UserGroup ( "
        strSQL = strSQL & "  Company_Code, "
        strSQL = strSQL & "  Code, "
        strSQL = strSQL & "  Description, "
        strSQL = strSQL & "  Description_Local, "
        strSQL = strSQL & "  Sequence, "
        strSQL = strSQL & "  Status, "
        strSQL = strSQL & "  Created_By, "
        strSQL = strSQL & "  Creation_Date, "
        strSQL = strSQL & "  LastUpdated_By, "
        strSQL = strSQL & "  LastUpdated_Date) "
        strSQL = strSQL & "Values ( "
        strSQL = strSQL & "  @company_code, "
        strSQL = strSQL & "  @code, "
        strSQL = strSQL & "  @description, "
        strSQL = strSQL & "  @description_local, "
        strSQL = strSQL & "  ( Select IsNull(Max(Sequence) + 1, 1) "
        strSQL = strSQL & "    From   Master_UserGroup"
        strSQL = strSQL & "    Where  Company_Code = @company_code "
        strSQL = strSQL & "  ), "
        strSQL = strSQL & "  @status, "
        strSQL = strSQL & "  @created_by, "
        strSQL = strSQL & "  getdate(), "
        strSQL = strSQL & "  @lastupdated_by, "
        strSQL = strSQL & "  getdate() "
        strSQL = strSQL & ") "

        '------------------------------------------------------------------------------------------------
      Else 'UPDATE
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "Update Master_UserGroup "
        strSQL = strSQL & "Set    Description       = @description, "
        strSQL = strSQL & "       Description_Local = @description_local, "
        strSQL = strSQL & "       Sequence          = @sequence, "
        strSQL = strSQL & "       Status            = @status, "
        strSQL = strSQL & "       LastUpdated_By    = @lastupdated_by, "
        strSQL = strSQL & "       LastUpdated_Date  = getdate() "
        strSQL = strSQL & "Where  Company_Code      = @company_code and "
        strSQL = strSQL & "       Code              = @code "
        '------------------------------------------------------------------------------------------------
      End If

      sqlCmd.CommandText = strSQL

      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rObjUserGroup.Company_Code)
      sqlCmd.Parameters.AddWithValue("@code", rObjUserGroup.Code)
      sqlCmd.Parameters.AddWithValue("@description", rObjUserGroup.Description)
      sqlCmd.Parameters.AddWithValue("@description_local", rObjUserGroup.Description)
      sqlCmd.Parameters.AddWithValue("@status", rObjUserGroup.Status)
      sqlCmd.Parameters.AddWithValue("@sequence", rObjUserGroup.Sequence)
      sqlCmd.Parameters.AddWithValue("@created_by", rObjUserGroup.Created_By)
      sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjUserGroup.LastUpdated_By)
      sqlCmd.ExecuteNonQuery()
      trnSQL.Commit()

    Catch ex As SqlException
      trnSQL.Rollback()
      If (ex.Number = 2627 Or ex.Number = 2601) Then
        rObjMessage.MsgCode = "DuplicationRecordMaster"
        rObjMessage.MsgType = "W"
      Else
        rObjMessage.MsgCode = "InsertingUpdatingMaster"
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

  Public Shared Sub DeleteMasterUserGroup(ByVal rObjUserGroup As EPS.UserGroup, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section deletes master record.                                           ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rObjUserGroup.System_Code, rObjMessage)

    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Delete From Master_UserGroup "
      strSQL = strSQL & "Where  Company_Code = @company_code and "
      strSQL = strSQL & "       Code         = @code "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rObjUserGroup.Company_Code)
      sqlCmd.Parameters.AddWithValue("@code", rObjUserGroup.Code)
      sqlCmd.ExecuteNonQuery()

      trnSQL.Commit()

    Catch ex As SqlException
      trnSQL.Rollback()
      rObjMessage.MsgCode = "DeletingMaster"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      trnSQL.Dispose()
      conSQL.Close()
      conSQL.Dispose()
    End Try

  End Sub

  Public Shared Sub DeleteUserAccessControl(ByVal rObjUserGroup As EPS.UserGroup, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section deletes user /group access control record.                       ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rObjUserGroup.System_Code, rObjMessage)

    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL

      '------------------------------------------------------------------------------------------------

      strSQL = ""

      strSQL = strSQL & "Delete User_AccessControl "
      strSQL = strSQL & "Where  Company_Code     = @company_code and "
      strSQL = strSQL & "       UserGroup_ID     = @usergroup_id and "
      strSQL = strSQL & "       UserGroup_Type   = @usergroup_type "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rObjUserGroup.Company_Code)
      sqlCmd.Parameters.AddWithValue("@usergroup_id", rObjUserGroup.Code)
      sqlCmd.Parameters.AddWithValue("@usergroup_type", "G")
      sqlCmd.ExecuteNonQuery()

      trnSQL.Commit()

    Catch ex As SqlException
      trnSQL.Rollback()
      rObjMessage.MsgCode = "DeletingAccessControl"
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

#Region "Access Control"

  Public Shared Function GetUserAccess(ByVal rStrSystemCode As String, _
                                       ByVal rStrCompanyCode As String, _
                                       ByVal rStrUserGroupType As String, _
                                       ByVal rStrUserGroupID As String, _
                                       ByRef rObjMessage As MessageObject) As EPS.UserAccessControl

    Dim dtsObjects As DataSet = New DataSet
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""
    Dim objUserAccessControl As EPS.UserAccessControl = New EPS.UserAccessControl
    Dim sqlReader As SqlDataReader
    Dim strCulture As String = GetCurrentCultureCode(rStrSystemCode, rStrCompanyCode, rObjMessage)

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      strSQL = ""
      strSQL = strSQL & "SELECT distinct a.Company_Code, UserGroup_Type, c.Description as UserGroup_Type_Desc, UserGroup_ID, b.Description as UserGroup_Name   "
      strSQL = strSQL & "FROM User_AccessControl a "
      strSQL = strSQL & "INNER JOIN Master_UserGroup as b on a.Company_Code = b.Company_Code and a.UserGroup_ID = b.Code "
      strSQL = strSQL & "LEFT JOIN Sys_Code c on a.company_code = c.company_code and a.UserGroup_Type = c.Code and c.Section_code='AccessControlUserGroupType' and c.Culture_Code = @culture_code "
      'strSQL = strSQL & "LEFT JOIN SYS_AccessControlUserGroupType c on a.UserGroup_Type = c.Code and c.Culture_Code = @culture_code "
      strSQL = strSQL & "WHERE  a.UserGroup_Type = 'G' and (a.UserGroup_Type = @usergroup_type ) "
      strSQL = strSQL & "       and a.UserGroup_ID like @usergroup_id "
      strSQL = strSQL & "UNION "
      strSQL = strSQL & "select distinct a.Company_Code, UserGroup_Type, c.Description as GroupType_Desc, UserGroup_ID, b.User_Name "
      strSQL = strSQL & "FROM User_AccessControl a "
      strSQL = strSQL & "INNER JOIN User_Head as b on a.Company_Code = b.Company_Code and a.UserGroup_ID = b.User_ID "
      strSQL = strSQL & "LEFT JOIN Sys_Code c on a.company_code = c.company_code and a.UserGroup_Type = c.Code and c.Section_code='AccessControlUserGroupType' and c.Culture_Code = @culture_code "
      'strSQL = strSQL & "LEFT JOIN SYS_AccessControlUserGroupType c on a.UserGroup_Type = c.Code and c.Culture_Code = @culture_code "
      strSQL = strSQL & "WHERE  a.UserGroup_Type = 'U' and (a.UserGroup_Type = @usergroup_type ) "
      strSQL = strSQL & "       and a.UserGroup_ID like @usergroup_id "

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@usergroup_type", rStrUserGroupType)
      sqlCmd.Parameters.AddWithValue("@usergroup_id", "%" & Trim(rStrUserGroupID) & "%")
      sqlCmd.Parameters.AddWithValue("@culture_code", strCulture)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objUserAccessControl = New EPS.UserAccessControl()
        objUserAccessControl.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
        objUserAccessControl.UserGroup_ID = sqlReader.GetString(sqlReader.GetOrdinal("UserGroup_ID"))
        objUserAccessControl.UserGroup_Type = sqlReader.GetString(sqlReader.GetOrdinal("UserGroup_Type"))
        objUserAccessControl.UserGroup_Name = sqlReader.GetString(sqlReader.GetOrdinal("UserGroup_Name"))
        If (sqlReader.GetValue(sqlReader.GetOrdinal("UserGroup_Type_Desc")).Equals(DBNull.Value)) Then
          objUserAccessControl.UserGroup_Type_Desc = sqlReader.GetString(sqlReader.GetOrdinal("UserGroup_Type"))
        Else
          objUserAccessControl.UserGroup_Type_Desc = sqlReader.GetString(sqlReader.GetOrdinal("UserGroup_Type_Desc"))
        End If
        objUserAccessControl.Section_ID = UserManager.GetUserObjectProperty().Section_ID
      End While

      sqlReader.Close()
    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingControlObjects"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return objUserAccessControl

  End Function

  Public Shared Sub InsertUpdateAccessControl(ByVal rObjAccess As EPS.UserAccessControl, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section inserts/updates user/group access control.                       ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rObjAccess.System_Code, rObjMessage)

    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL

      '--- Insert / Update

      If (rObjAccess.Action = "INSERT") Then 'INSERT
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "Insert Into User_AccessControl ( "
        strSQL = strSQL & "  Company_Code, "
        strSQL = strSQL & "  UserGroup_ID, "
        strSQL = strSQL & "  UserGroup_Type, "
        strSQL = strSQL & "  Object_ID,"
        strSQL = strSQL & "  Access_Value,"
        strSQL = strSQL & "  Active_From,"
        strSQL = strSQL & "  Active_Until,"
        strSQL = strSQL & "  Created_By, "
        strSQL = strSQL & "  Creation_Date, "
        strSQL = strSQL & "  LastUpdated_By, "
        strSQL = strSQL & "  LastUpdated_Date) "
        strSQL = strSQL & "Values ( "
        strSQL = strSQL & "  @company_code, "
        strSQL = strSQL & "  @usergroup_id, "
        strSQL = strSQL & "  @usergroup_type, "
        strSQL = strSQL & "  @object_id,"
        strSQL = strSQL & "  @access_value,"
        strSQL = strSQL & "  @active_from,"
        strSQL = strSQL & "  @active_until,"
        strSQL = strSQL & "  @created_by, "
        strSQL = strSQL & "  getdate(), "
        strSQL = strSQL & "  @lastupdated_by, "
        strSQL = strSQL & "  getdate() "
        strSQL = strSQL & ") "
        '------------------------------------------------------------------------------------------------
      Else 'UPDATE
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "Update User_AccessControl "
        strSQL = strSQL & "Set    Active_From      = @active_from, "
        strSQL = strSQL & "       Active_Until     = @active_until, "
        strSQL = strSQL & "       LastUpdated_By   = @lastupdated_by, "
        strSQL = strSQL & "       LastUpdated_Date = getdate() "
        strSQL = strSQL & "Where  Company_Code     = @company_code and "
        strSQL = strSQL & "       UserGroup_ID     = @usergroup_id and "
        strSQL = strSQL & "       UserGroup_Type   = @usergroup_type and "
        strSQL = strSQL & "       Object_ID        = @object_id and "
        strSQL = strSQL & "       Access_Value     = @access_value "
        '------------------------------------------------------------------------------------------------
      End If

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rObjAccess.Company_Code)
      sqlCmd.Parameters.AddWithValue("@usergroup_id", rObjAccess.UserGroup_ID)
      sqlCmd.Parameters.AddWithValue("@usergroup_type", rObjAccess.UserGroup_Type)
      sqlCmd.Parameters.AddWithValue("@object_id", rObjAccess.Object_ID)
      sqlCmd.Parameters.AddWithValue("@access_value", rObjAccess.Access_Value)
      sqlCmd.Parameters.AddWithValue("@active_from", IIf(rObjAccess.Active_From = "", DBNull.Value, GeneralManager.GetFormattedDate(rObjAccess.Active_From)))
      sqlCmd.Parameters.AddWithValue("@active_until", IIf(rObjAccess.Active_Until = "", DBNull.Value, GeneralManager.GetFormattedDate(rObjAccess.Active_Until)))
      sqlCmd.Parameters.AddWithValue("@created_by", rObjAccess.Created_By)
      sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjAccess.LastUpdated_By)
      sqlCmd.ExecuteNonQuery()

      trnSQL.Commit()

    Catch ex As SqlException
      trnSQL.Rollback()
      If (ex.Number = 2627 Or ex.Number = 2601) Then
        rObjMessage.MsgCode = "DuplicationRecordUserGroup"
        rObjMessage.MsgType = "W"
      Else
        rObjMessage.MsgCode = "InsertingUpdatingAccessControl"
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

  Public Shared Sub DeleteAccessControl(ByVal rObjAccess As EPS.UserAccessControl, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section deletes user /group access control record.                       ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rObjAccess.System_Code, rObjMessage)

    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Delete User_AccessControl "
      strSQL = strSQL & "Where  Company_Code     = @company_code and "
      strSQL = strSQL & "       UserGroup_ID     = @usergroup_id and "
      strSQL = strSQL & "       UserGroup_Type   = @usergroup_type and "
      strSQL = strSQL & "       Object_ID        = @object_id and "
      strSQL = strSQL & "       Access_Value     = @access_value "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rObjAccess.Company_Code)
      sqlCmd.Parameters.AddWithValue("@usergroup_id", rObjAccess.UserGroup_ID)
      sqlCmd.Parameters.AddWithValue("@usergroup_type", rObjAccess.UserGroup_Type)
      sqlCmd.Parameters.AddWithValue("@object_id", rObjAccess.Object_ID)
      sqlCmd.Parameters.AddWithValue("@access_value", rObjAccess.Access_Value)
      sqlCmd.ExecuteNonQuery()

      trnSQL.Commit()

    Catch ex As SqlException
      trnSQL.Rollback()
      rObjMessage.MsgCode = "DeletingAccessControl"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      trnSQL.Dispose()
      conSQL.Close()
      conSQL.Dispose()
    End Try

  End Sub

  Public Shared Sub DeleteUserAccessControl(ByVal rObjAccess As EPS.UserAccessControl, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section deletes user /group access control record.                       ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rObjAccess.System_Code, rObjMessage)

    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL

      '------------------------------------------------------------------------------------------------

      strSQL = ""

      strSQL = strSQL & "Delete User_AccessControl "
      strSQL = strSQL & "Where  Company_Code     = @company_code and "
      strSQL = strSQL & "       UserGroup_ID     = @usergroup_id and "
      strSQL = strSQL & "       UserGroup_Type   = @usergroup_type "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rObjAccess.Company_Code)
      sqlCmd.Parameters.AddWithValue("@usergroup_id", rObjAccess.UserGroup_ID)
      sqlCmd.Parameters.AddWithValue("@usergroup_type", rObjAccess.UserGroup_Type)
      sqlCmd.ExecuteNonQuery()

      trnSQL.Commit()

    Catch ex As SqlException
      trnSQL.Rollback()
      rObjMessage.MsgCode = "DeletingAccessControl"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      trnSQL.Dispose()
      conSQL.Close()
      conSQL.Dispose()
    End Try

  End Sub

  Public Shared Function GetParentControlObjectList(ByVal rStrSystemCode As String, _
                                                    ByVal rStrCompanyCode As String, _
                                                     ByVal rStrUserGroupID As String, _
                                                     ByVal rStrUserGroupType As String, _
                                                     ByRef rObjMessage As MessageObject) As List(Of User)
    '-----------------------------------------------------------------------------------------
    '---  1. This section binds user/group access level records.                           ---
    '-----------------------------------------------------------------------------------------

    Dim objUser As User
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim lstUser As List(Of User) = New List(Of User)
    Dim strSQL As String = ""

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      strSQL = <String>
                  Select DISTINCT a.Menu_ID, a.Description, a.Sequence, IsNull(b.Access_Value, 'N') as Access_Value   
                  From  Menu_Head a         
                        LEFT JOIN User_AccessControl b  on b.Object_ID = a.Menu_ID and b.Company_Code = a.Company_Code and b.UserGroup_ID = @usergroupid and b.UserGroup_Type = @usergrouptype 
                  Where a.Company_Code = @companycode 
                        and a.Status =  @objstatus 
                        and a.Parent_ID is null or a.Parent_ID=''
                  Union
                  Select a.Link_Code as Menu_ID, b.Description, b.Sequence, ISNULL(c.Access_Value,'N') as Access_Value 
                  From AccessControlObject_Link a 
                       Inner join SYS_AccessControlObject b on a.Code = b.Code 
                       Left join User_AccessControl c  on c.Object_ID = b.Code  and c.UserGroup_ID = @usergroupid and c.UserGroup_Type = @usergrouptype
                  order by Sequence 
               </String>.Value
      'strSQL = strSQL & "SELECT DISTINCT e.Menu_ID, e.Description, e.Sequence, IsNull(f.Access_Value, 'N') as Access_Value   "
      'strSQL = strSQL & "FROM  Menu_Head d  "
      'strSQL = strSQL & "       INNER JOIN Menu_Head e          on e.Menu_ID = d.Parent_ID and e.Company_Code = d.Company_Code "
      'strSQL = strSQL & "       LEFT JOIN User_AccessControl f  on f.Object_ID = e.Menu_ID and f.Company_Code = e.Company_Code and f.UserGroup_ID = @usergroupid and f.UserGroup_Type = @usergrouptype "
      'strSQL = strSQL & "WHERE    d.Company_Code = @companycode  "
      'strSQL = strSQL & "     and  e.Status =  @objstatus "
      'strSQL = strSQL & "ORDER By e.Sequence "

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@companycode", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@usergroupid", rStrUserGroupID)
      sqlCmd.Parameters.AddWithValue("@usergrouptype", rStrUserGroupType)
      sqlCmd.Parameters.AddWithValue("@objstatus", GeneralManager.GetStatusActive)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objUser = New User()
        objUser.Object_ID = sqlReader.GetString(sqlReader.GetOrdinal("Menu_ID"))

        If (sqlReader.GetValue(sqlReader.GetOrdinal("Description")).Equals(DBNull.Value)) Then
          objUser.Object_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Menu_ID"))
        Else
          objUser.Object_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Description"))
        End If
        If (sqlReader.GetValue(sqlReader.GetOrdinal("Access_Value")).Equals(DBNull.Value)) Then
          objUser.Access_Value = "N"
        Else
          objUser.Access_Value = sqlReader.GetString(sqlReader.GetOrdinal("Access_Value"))
        End If
        lstUser.Add(objUser)
      End While

      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingControlObjects"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return lstUser

  End Function

#End Region
End Class
