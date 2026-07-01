Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Linq

Imports Microsoft.VisualBasic

Public Class Standard2DB
  Inherits BaseUserDB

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

  Public Shared Function GenerateNewID(ByVal rStrSystemCode As String, ByVal rstrCompanyCode As String, ByVal rstrSectionID As String) As String
    Dim strSql As String
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand = New SqlCommand()
    Dim objMessage As New MessageObject()

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, objMessage)

    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))

    conSQL.Open()

    '------------------------------------------------------------------------------------------------
    strSql = <string>
    UPDATE SYS_AutoNumber
        SET    LastReadyNumber =
	            (CASE WHEN IsNull(ResetMonthly,'N')='Y' AND ISNULL(LastUsedMonth,0) + ISNULL(LastUsedYear,0) * 100 != Month(GETDATE()) + YEAR(GETDATE()) * 100 THEN 2
	                  WHEN IsNull(ResetYearly,'N')='Y' AND ISNULL(LastUsedYear,0) != YEAR(GETDATE()) THEN 2 
			              ELSE ISNULL(LastReadyNumber,0)  + 1 
		           END)
	            ,LastUsedMonth =(CASE WHEN IsNull(ResetMonthly,'N')='Y' AND ISNULL(LastUsedMonth,0) != Month(GETDATE()) THEN Month(GETDATE()) ELSE ISNULL(LastUsedMonth,0) END)
	            ,LastUsedYear = (CASE WHEN IsNull(ResetYearly,'N')='Y' AND ISNULL(LastUsedYear,0) != YEAR(GETDATE()) THEN YEAR(GETDATE()) ELSE ISNULL(LastUsedYear,0) END)
        WHERE  Company_Code    = @company_code 
               AND Section_Code = @table_name 
        SELECT ISNULL(LastReadyNumber,0) AS LastReadyNumber, 
               ISNULL(Format,'') as Format, 
               IsNull(Prefix,'') as Prefix,                
               IsNull(Suffix,'') as Suffix,                
               IsNull(ResetMonthly,'N') as ResetMonthly, 
               IsNull(ResetYearly,'N') as ResetYearly, 
               IsNull(LastUsedMonth,0) as LastUsedMonth, 
               IsNull(LastUsedYear,0) as LastUsedYear
        FROM   SYS_AutoNumber
        WHERE  Company_Code = @company_code 
               AND Section_Code = @table_name
      </string>.Value()
    '------------------------------------------------------------------------------------------------
    sqlCmd.Connection = conSQL
    sqlCmd.CommandText = strSql
    sqlCmd.Parameters.Clear()
    sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rstrCompanyCode
    sqlCmd.Parameters.Add("@table_name", SqlDbType.VarChar).Value = rstrSectionID

    Dim sqlReader As SqlDataReader = sqlCmd.ExecuteReader(CommandBehavior.Default)
    If Not sqlReader.Read() Then Throw New Exception("generate new id record not found")

    Dim intLastReadyNumber As Integer = sqlReader.GetValue(sqlReader.GetOrdinal("LastReadyNumber"))
    Dim intLastUsedMonth As Integer = sqlReader.GetInt32(sqlReader.GetOrdinal("LastUsedMonth"))
    Dim intLastUsedYear As Integer = sqlReader.GetInt32(sqlReader.GetOrdinal("LastUsedYear"))
    Dim strPrefix As String = sqlReader.GetString(sqlReader.GetOrdinal("Prefix"))
    Dim strSuffix As String = sqlReader.GetString(sqlReader.GetOrdinal("Suffix"))
    Dim strFormat As String = sqlReader.GetString(sqlReader.GetOrdinal("Format"))

    If intLastUsedMonth > 0 And intLastUsedYear > 0 Then
      strPrefix = strPrefix.Replace("<mm>", intLastUsedMonth.ToString("00")).Replace("<mmm>", MonthName(intLastUsedMonth, True).ToUpper()).Replace("<yy>", Right(intLastUsedYear.ToString("0000"), 2)).Replace("<yyyy>", intLastUsedYear.ToString("0000"))
      strSuffix = strSuffix.Replace("<mm>", intLastUsedMonth.ToString("00")).Replace("<mmm>", MonthName(intLastUsedMonth, True).ToUpper()).Replace("<yy>", Right(intLastUsedYear.ToString("0000"), 2)).Replace("<yyyy>", intLastUsedYear.ToString("0000"))
    End If

    Return strPrefix & intLastReadyNumber.ToString(strFormat) & strSuffix

  End Function
#End Region

#Region "User Public Functions"

  Public Shared Function GetUsers(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrCompanyCode As String, ByVal rStrLoginUserID As String, ByVal rStrUserName As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of Standard2) 'ok

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds user records.                                              ---
    '-----------------------------------------------------------------------------------------

    Dim objUser As Standard2
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim lstUser As List(Of Standard2) = New List(Of Standard2)
    Dim strSQL As String = ""
    Dim lstEmployeeMaster As List(Of Employee) = New List(Of Employee)
    If GeneralManager.GetFilterData = 1 Then
      lstEmployeeMaster = EmployeeManager.GetEmployees("", "", "", "", "", "", "", "", "", rObjMessage, "")
    End If

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))

    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = <string>

        SELECT a.*, 
          b.Description AS Status_Desc, 
          c.Description AS Dept_Desc
        FROM User_Head<%= rStrSourceTableType %> a
          LEFT JOIN SYS_Code b ON b.Section_Code = 'ACTIVE_INACTIVE' AND a.Company_Code = b.Company_Code AND a.Status = b.Code AND b.Culture_Code = @culture_code
          LEFT JOIN Master_Code C ON b.Section_Code = 'DEPARTMENT' AND a.Company_Code = b.Company_Code AND a.Dept_Code = b.Code AND b.Culture_Code = @culture_code
        WHERE a.Login_User_ID LIKE @login_user_id
          AND a.User_Name LIKE @user_name
          AND a.Company_Code = @company_code
          AND (a.Status = @status OR @status IS NULL)

      </string>.Value()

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

      strSQL &= "Order By " & Standard2DB.GetUserTableSortBy(rStrSort) & " "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@login_user_id", "%" & rStrLoginUserID & "%")
      sqlCmd.Parameters.AddWithValue("@user_name", "%" & rStrUserName & "%")
      sqlCmd.Parameters.AddWithValue("@status", IIf(rStrStatus = "", DBNull.Value, rStrStatus))
      sqlCmd.Parameters.AddWithValue("@culture_code", "en-us")
      If lstEmployeeMaster.Count > 0 And GeneralManager.GetFilterData = 1 Then
        For i = 0 To lstEmployeeMaster.Count - 1
          sqlCmd.Parameters.AddWithValue("@emp_id" & i.ToString, lstEmployeeMaster(i).Employee_ID)
        Next
      End If
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objUser = New Standard2()
        objUser.System_Code = rStrSystemCode
        objUser.Source_Table_Type = rStrSourceTableType
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Company_Code")) Then objUser.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("User_ID")) Then objUser.User_ID = sqlReader.GetString(sqlReader.GetOrdinal("User_ID"))
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Login_User_ID")) Then objUser.Login_User_ID = sqlReader.GetString(sqlReader.GetOrdinal("Login_User_ID"))
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Password")) Then objUser.Password = sqlReader.GetString(sqlReader.GetOrdinal("Password"))
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("User_Name")) Then objUser.User_Name = sqlReader.GetString(sqlReader.GetOrdinal("User_Name"))
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Dept_Code")) Then objUser.Department_Code = sqlReader.GetString(sqlReader.GetOrdinal("Dept_Code"))
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Dept_Desc")) Then objUser.Department_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Dept_Desc"))
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Job_Title")) Then objUser.Job_Title = sqlReader.GetString(sqlReader.GetOrdinal("Job_Title"))
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Email")) Then objUser.Email = sqlReader.GetString(sqlReader.GetOrdinal("Email"))
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Email_Authentication")) Then objUser.Email_Authentication = sqlReader.GetString(sqlReader.GetOrdinal("Email_Authentication"))
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Mobile_No")) Then objUser.Mobile_No = sqlReader.GetString(sqlReader.GetOrdinal("Mobile_No"))
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Phone_No")) Then objUser.Phone_No = sqlReader.GetString(sqlReader.GetOrdinal("Phone_No"))
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Status")) Then objUser.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Status_Desc")) Then objUser.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Status_Desc"))
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Active_From")) Then objUser.Active_From = sqlReader.GetDateTime(sqlReader.GetOrdinal("Active_From")).ToString(GeneralManager.GetDateTimeEntryFormatConfig)
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Active_Until")) Then objUser.Active_Until = sqlReader.GetDateTime(sqlReader.GetOrdinal("Active_Until")).ToString(GeneralManager.GetDateTimeEntryFormatConfig)
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Created_By")) Then objUser.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Creation_Date")) Then objUser.Creation_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date")).ToString(GeneralManager.GetDateTimeFullFormatConfig)
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("LastUpdated_By")) Then objUser.LastUpdated_By = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("LastUpdated_Date")) Then objUser.LastUpdated_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("LastUpdated_Date")).ToString(GeneralManager.GetDateTimeFullFormatConfig)
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Emp_ID")) Then objUser.Employee_ID = sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID"))
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Culture_Code")) Then objUser.Culture_Code = sqlReader.GetString(sqlReader.GetOrdinal("Culture_Code"))
        lstUser.Add(objUser)
      End While
      sqlReader.Close()

      'If rStrSourceTableType = GeneralManager.GetTemporaryTable() Then
      '  Dim objApproval As Approval
      '  For i = 0 To lstUser.Count - 1
      '    objUser = lstUser(i)
      '    'objApproval = ApprovalManager.GetApprovalStatus(rStrSystemCode, objUser.User_ID, rObjMessage)
      '    'objUser.Approval_Status = objApproval.Status
      '    'objUser.Approval_Status_Desc = objApproval.Status_Desc
      '    'objUser.Approver1_Remark = ""
      '    'If objApproval.Approver1_Remark <> "" Then
      '    '  objUser.Approver1_Remark = objUser.Approver1_Remark & objApproval.Approver1_ByName & ": " & objApproval.Approver1_Remark & "<br />"
      '    'End If
      '    'If objApproval.Approver2_Remark <> "" Then
      '    '  objUser.Approver1_Remark = objUser.Approver1_Remark & objApproval.Approver2_ByName & ": " & objApproval.Approver2_Remark & "<br />"
      '    'End If
      '    objUser.Source_Table_Type = GeneralManager.GetTemporaryTable
      '  Next
      'End If

    Catch ex As Exception
      rObjMessage.MsgCode = "GettingUserList"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgBody = ex.Message
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return lstUser

  End Function

  Public Shared Function GetUser(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrCompanyCode As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject) As Standard2

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a user record.                                             ---
    '-----------------------------------------------------------------------------------------

    Dim objUser As Standard2 = Nothing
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

      strSQL = <string>

        SELECT a.*, 
          b.Description AS Status_Desc, 
          c.Description AS Dept_Desc
        FROM User_Head<%= rStrSourceTableType %> a
          LEFT JOIN SYS_Code b ON b.Section_Code = 'ACTIVE_INACTIVE' AND a.Company_Code = b.Company_Code AND a.Status = b.Code AND b.Culture_Code = @culture_code
          LEFT JOIN Master_Code C ON b.Section_Code = 'DEPARTMENT' AND a.Company_Code = b.Company_Code AND a.Dept_Code = b.Code AND b.Culture_Code = @culture_code
        WHERE @user_id IN (a.User_ID, a.Emp_ID)
          AND a.Company_Code = @company_code

      </string>.Value()

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@user_id", rStrUserID)
      sqlCmd.Parameters.AddWithValue("@culture_code", "en-us")
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.Default)

      While sqlReader.Read()
        objUser = New Standard2()
        objUser.System_Code = rStrSystemCode
        objUser.Source_Table_Type = rStrSourceTableType
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Company_Code")) Then objUser.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("User_ID")) Then objUser.User_ID = sqlReader.GetString(sqlReader.GetOrdinal("User_ID"))
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Login_User_ID")) Then objUser.Login_User_ID = sqlReader.GetString(sqlReader.GetOrdinal("Login_User_ID"))
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Password")) Then objUser.Password = sqlReader.GetString(sqlReader.GetOrdinal("Password"))
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("User_Name")) Then objUser.User_Name = sqlReader.GetString(sqlReader.GetOrdinal("User_Name"))
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Dept_Code")) Then objUser.Department_Code = sqlReader.GetString(sqlReader.GetOrdinal("Dept_Code"))
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Dept_Desc")) Then objUser.Department_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Dept_Desc"))
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Job_Title")) Then objUser.Job_Title = sqlReader.GetString(sqlReader.GetOrdinal("Job_Title"))
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Email")) Then objUser.Email = sqlReader.GetString(sqlReader.GetOrdinal("Email"))
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Email_Authentication")) Then objUser.Email_Authentication = sqlReader.GetString(sqlReader.GetOrdinal("Email_Authentication"))
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Mobile_No")) Then objUser.Mobile_No = sqlReader.GetString(sqlReader.GetOrdinal("Mobile_No"))
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Phone_No")) Then objUser.Phone_No = sqlReader.GetString(sqlReader.GetOrdinal("Phone_No"))
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Status")) Then objUser.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Status_Desc")) Then objUser.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Status_Desc"))
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Active_From")) Then objUser.Active_From = sqlReader.GetDateTime(sqlReader.GetOrdinal("Active_From")).ToString(GeneralManager.GetDateTimeEntryFormatConfig)
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Active_Until")) Then objUser.Active_Until = sqlReader.GetDateTime(sqlReader.GetOrdinal("Active_Until")).ToString(GeneralManager.GetDateTimeEntryFormatConfig)
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Created_By")) Then objUser.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Creation_Date")) Then objUser.Creation_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date")).ToString(GeneralManager.GetDateTimeFullFormatConfig)
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("LastUpdated_By")) Then objUser.LastUpdated_By = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("LastUpdated_Date")) Then objUser.LastUpdated_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("LastUpdated_Date")).ToString(GeneralManager.GetDateTimeFullFormatConfig)
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Emp_ID")) Then objUser.Employee_ID = sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID"))
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Culture_Code")) Then objUser.Culture_Code = sqlReader.GetString(sqlReader.GetOrdinal("Culture_Code"))

        objUser.Section_ID = Standard2Manager.GetUserObjectProperty().Section_ID

        If rStrSourceTableType = GeneralManager.GetTemporaryTable Then
          If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Effective_Date")).Equals(DBNull.Value)) Then
            objUser.Effective_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
            objUser.Effective_Time = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetTimeEntryFormatConfig)
          End If
        End If

      End While

      sqlReader.Close()

      '---user group
      If Not objUser Is Nothing Then
        sqlCmd.CommandText = <string>
          SELECT a.*,
            b.Description          
          FROM User_Group<%= rStrSourceTableType %> a
            LEFT JOIN Master_UserGroup b ON a.Group_Code = b.Code AND a.Company_Code = b.Company_Code
          WHERE a.User_ID = @user_id
            AND a.Company_Code = @company_code
          ORDER by b.Description
        </string>.Value()
        sqlCmd.Parameters("@user_id").Value = objUser.User_ID

        sqlReader = sqlCmd.ExecuteReader(CommandBehavior.Default)
        While sqlReader.Read()
          Dim objItem As Standard2.UserGroup = New Standard2.UserGroup()
          If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Group_Code")) Then objItem.Code = sqlReader.GetString(sqlReader.GetOrdinal("Group_Code"))
          If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Description")) Then objItem.Description = sqlReader.GetString(sqlReader.GetOrdinal("Description"))
          If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Active_From")) Then objItem.Active_From = sqlReader.GetDateTime(sqlReader.GetOrdinal("Active_From")).ToString(GeneralManager.GetDateTimeEntryFormatConfig())
          If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Active_Until")) Then objItem.Active_Until = sqlReader.GetDateTime(sqlReader.GetOrdinal("Active_Until")).ToString(GeneralManager.GetDateTimeEntryFormatConfig())
          objUser.UserGroupList.Add(objItem)
        End While
      End If

      sqlReader.Close()

      If Not objUser Is Nothing Then
        ApprovalManager.FillApprovalStatus(objUser, rStrSourceTableType, rObjMessage)
      End If
    Catch ex As Exception
      rObjMessage.MsgCode = "GettingUser"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgBody = ex.Message
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return objUser

  End Function


  Public Shared Sub UpdateEffectiveDate(ByVal rObjUser As BaseUser, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section updates user password.                                           ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rObjUser.System_Code, rStrConnString, rObjMessage)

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
      strSQL = strSQL & "Update User_Head" & rObjUser.Source_Table_Type & " "
      strSQL = strSQL & "Set     "
      If rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        strSQL = strSQL & "       Effective_Date  = @Effective_Date, "
      End If
      strSQL = strSQL & "       LastUpdated_By   = @lastupdated_by, "
      strSQL = strSQL & "       LastUpdated_Date = getdate() "
      strSQL = strSQL & "Where  Company_Code     = @company_code and "
      strSQL = strSQL & "       emp_id          = @emp_id "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rObjUser.Company_Code)
      sqlCmd.Parameters.AddWithValue("@emp_id", rObjUser.Employee_ID)
      sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjUser.LastUpdated_By)
      sqlCmd.Parameters.AddWithValue("@Effective_Date", IIf(rObjUser.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjUser.Effective_Date & " " & rObjUser.Effective_Time))

      sqlCmd.ExecuteNonQuery()

      trnSQL.Commit()

    Catch ex As SqlException
      trnSQL.Rollback()
      rObjMessage.MsgCode = "UpdateEffectiveDate"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      trnSQL.Dispose()
      conSQL.Close()
      conSQL.Dispose()
    End Try

  End Sub

  Public Shared Sub InsertUpdateUser(ByVal rObjUser As Standard2, ByRef rObjMessage As MessageObject)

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
    Dim strList As String

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rObjUser.System_Code, rObjMessage)
    rObjUser.System_Description = objSystemAccess.System_Description
    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))

    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL

      '--- Insert / Update

      If (rObjUser.Action = "INSERT") Then
        '------------------------------------------------------------------------------------------------
        ' INSERT
        '------------------------------------------------------------------------------------------------

        If String.IsNullOrEmpty(rObjUser.User_ID) Then rObjUser.User_ID = GenerateNewID(rObjUser.System_Code, rObjUser.Company_Code, "USERHEAD")

        strSQL = <string>

          INSERT INTO User_Head<%= rObjUser.Source_Table_Type %> 
          (
            Company_Code, User_ID, Login_User_ID, User_Name, Password, 
            Dept_Code, Job_Title, Email, Email_Authentication, Mobile_No, Phone_No, Status, Emp_ID, Culture_Code,
            Active_From, Active_Until, Created_By, Creation_Date, LastUpdated_By, LastUpdated_Date
            <%= IIf(rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable(), ", Effective_Date", "") %>
          ) VALUES (
            @company_code, @user_id, @login_user_id, @user_name, @password, 
            @dept_code, @job_title, @email, @email_authentication, @mobile_no, @phone_no, @status, @emp_id, @culture_code,
            @active_from, @active_until, @created_by, GETDATE(), @lastupdated_by, GETDATE()
            <%= IIf(rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable(), ", @effective_date", "") %>
          )

        </string>.Value()

      Else
        '------------------------------------------------------------------------------------------------
        ' UPDATE
        '------------------------------------------------------------------------------------------------
        strSQL = <string>

          UPDATE User_Head<%= rObjUser.Source_Table_Type %> 
          SET Login_User_ID = @login_user_id, 
            User_Name = @user_name, 
            Dept_Code = @dept_code, 
            Job_Title = @job_title,
            Email = @email, 
            Email_Authentication = @email_authentication,
            Mobile_No = @mobile_no,
            Phone_No = @phone_no,
            Status = @status,
            Emp_ID = @emp_id,
            Culture_Code = @culture_code,
            Active_From = @active_from,
            Active_Until = @active_until,
            LastUpdated_By = @lastupdated_by,
            LastUpdated_Date = GETDATE()
            <%= IIf(rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable(), ", Effective_Date = @effective_date", "") %>
          WHERE User_ID = @user_id
            AND Company_Code = @company_code

        </string>.Value()
      End If

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rObjUser.Company_Code)
      sqlCmd.Parameters.AddWithValue("@user_id", rObjUser.User_ID)
      sqlCmd.Parameters.AddWithValue("@login_user_id", rObjUser.Login_User_ID)
      sqlCmd.Parameters.AddWithValue("@user_name", rObjUser.User_Name)
      sqlCmd.Parameters.AddWithValue("@password", rObjUser.Password)
      sqlCmd.Parameters.AddWithValue("@dept_code", rObjUser.Department_Code)
      sqlCmd.Parameters.AddWithValue("@job_title", rObjUser.Job_Title)
      sqlCmd.Parameters.AddWithValue("@email", rObjUser.Email)
      sqlCmd.Parameters.AddWithValue("@email_authentication", rObjUser.Email_Authentication)
      sqlCmd.Parameters.AddWithValue("@mobile_no", rObjUser.Mobile_No)
      sqlCmd.Parameters.AddWithValue("@phone_no", rObjUser.Phone_No)
      sqlCmd.Parameters.AddWithValue("@emp_id", rObjUser.Employee_ID)
      sqlCmd.Parameters.AddWithValue("@culture_code", rObjUser.Culture_Code)
      sqlCmd.Parameters.AddWithValue("@status", rObjUser.Status)
      sqlCmd.Parameters.AddWithValue("@active_from", IIf(rObjUser.Active_From = "", DBNull.Value, GeneralManager.GetFormattedDate(rObjUser.Active_From)))
      sqlCmd.Parameters.AddWithValue("@active_until", IIf(rObjUser.Active_Until = "", DBNull.Value, GeneralManager.GetFormattedDate(rObjUser.Active_Until)))
      sqlCmd.Parameters.AddWithValue("@created_by", rObjUser.Created_By)
      sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjUser.LastUpdated_By)
      sqlCmd.Parameters.AddWithValue("@effective_date", IIf(rObjUser.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjUser.Effective_Date & " " & rObjUser.Effective_Time))

      sqlCmd.ExecuteNonQuery()

      '---------------------------------------------------------------------------------------------------
      ' save user group
      '---------------------------------------------------------------------------------------------------
      strList = ""
      For Each objItem As Standard2.UserGroup In rObjUser.UserGroupList
        strSQL = <string>
        IF EXISTS(SELECT TOP 1 1 from User_Group<%= rObjUser.Source_Table_Type %> WHERE Company_Code = @company_code AND User_ID = @user_id AND Group_Code = @code) 
          UPDATE User_Group<%= rObjUser.Source_Table_Type %> 
          SET Active_From = @active_from, 
            Active_Until = @active_until, 
            LastUpdated_By = @created_by, 
            LastUpdated_Date = GETDATE() 
          WHERE Company_Code = @company_code 
            AND User_ID = @user_id 
            AND Group_Code = @code 
        ELSE 
          INSERT INTO User_Group<%= rObjUser.Source_Table_Type %>
          ( 
            Company_Code, 
            User_ID, 
            Group_Code, 
            Active_From, 
            Active_Until, 
            Created_By, 
            Creation_Date, 
            LastUpdated_By, 
            LastUpdated_Date 
          ) VALUES ( 
            @company_code, 
            @user_id, 
            @code, 
            @active_from, 
            @active_until, 
            @created_by, 
            getdate(), 
            @created_by, 
            GETDATE() 
          )
        </string>.Value()

        sqlCmd.CommandText = strSQL
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.AddWithValue("@company_code", rObjUser.Company_Code)
        sqlCmd.Parameters.AddWithValue("@user_id", rObjUser.User_ID)
        sqlCmd.Parameters.AddWithValue("@code", objItem.Code)
        sqlCmd.Parameters.AddWithValue("@active_from", IIf(String.IsNullOrEmpty(objItem.Active_From), DBNull.Value, objItem.Active_From))
        sqlCmd.Parameters.AddWithValue("@active_until", IIf(String.IsNullOrEmpty(objItem.Active_Until), DBNull.Value, objItem.Active_Until))
        sqlCmd.Parameters.AddWithValue("@created_by", rObjUser.LastUpdated_By)
        sqlCmd.ExecuteNonQuery()

        strList &= ",'" & objItem.Code.Replace("'", "''") & "'"
      Next

      strSQL = <string>
        DELETE User_Group<%= rObjUser.Source_Table_Type %>  
        WHERE Company_Code = @company_code 
          AND User_ID = @user_id 
          AND Group_Code NOT IN(''<%= strList %>)
      </string>.Value()

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rObjUser.Company_Code)
      sqlCmd.Parameters.AddWithValue("@user_id", rObjUser.User_ID)
      sqlCmd.ExecuteNonQuery()

      BaseUserManager.InsertUpdateApplicationUser(rObjUser)

      trnSQL.Commit()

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
    Catch ex As Exception
      rObjMessage.MsgCode = "InsertingUpdatingUser"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgBody = ex.Message
      Throw
    Finally
      trnSQL.Dispose()
      conSQL.Close()
      conSQL.Dispose()
    End Try

    rObjMessage.ReturnKey = rObjUser.User_ID

  End Sub

  Public Shared Sub DeleteUser(ByVal rObjUser As Standard2, ByVal rMassDisabled As Boolean, ByRef rObjMessage As MessageObject)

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

        strSQL = <string>

          DELETE User_Group<%= rObjUser.Source_Table_Type %>
          WHERE Company_Code = @company_code 
            AND User_ID = @user_id
          DELETE User_Head<%= rObjUser.Source_Table_Type %>
          WHERE Company_Code = @company_code 
            AND User_ID = @user_id

        </string>.Value()

        sqlCmd.CommandText = strSQL
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.AddWithValue("@company_code", rObjUser.Company_Code)
        sqlCmd.Parameters.AddWithValue("@user_id", rObjUser.User_ID)
        sqlCmd.ExecuteNonQuery()

      Else

        Dim objUserTemp As Standard2 = GetUser(rObjUser.System_Code, "", rObjUser.Company_Code, rObjUser.User_ID, Nothing)
        objUserTemp.Action = "INSERT"
        objUserTemp.Status = rObjUser.Status
        objUserTemp.Source_Table_Type = GeneralManager.GetTemporaryTable()
        InsertUpdateUser(objUserTemp, Nothing)

      End If

      trnSQL.Commit()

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

  Public Shared Sub UpdateUserPassword(ByVal rObjUser As Standard2, ByRef rObjMessage As MessageObject, ByVal rBlnSendEmail As Boolean)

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

      If rBlnSendEmail = False Then
        strSQL = ""
        strSQL = strSQL & "Update User_Head "
        strSQL = strSQL & "Set    Password         = @password "
        strSQL = strSQL & "Where  User_ID          = @user_id "
      Else
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "Update User_Head "
        strSQL = strSQL & "Set    Password         = @password, "
        strSQL = strSQL & "       LastUpdated_By   = @lastupdated_by, "
        strSQL = strSQL & "       LastUpdated_Date = getdate() "
        strSQL = strSQL & "Where  User_ID          = @user_id "
        '------------------------------------------------------------------------------------------------
      End If

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@user_id", rObjUser.User_ID)
      sqlCmd.Parameters.AddWithValue("@password", rObjUser.Password)
      sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjUser.LastUpdated_By)
      sqlCmd.ExecuteNonQuery()

      trnSQL.Commit()

    Catch ex As SqlException
      trnSQL.Rollback()
      rObjMessage.MsgCode = "UpdatingUserPassword"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      trnSQL.Dispose()
      conSQL.Close()
      conSQL.Dispose()
    End Try

  End Sub

  Public Shared Sub UpdateUserStatus(ByVal rObjUser As Standard2, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section updates user status.                                           ---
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
      strSQL = <string>

        UPDATE User_Head
        SET Status = @status,
        LastUpdated_By = @lastupdated_by
        LastUpdated_Date = GETDATE()
        WHERE User_ID = @user_id
        AND Company_Code = @company_code 

      </string>.Value()
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@user_id", rObjUser.User_ID)
      sqlCmd.Parameters.AddWithValue("@company_code", rObjUser.Company_Code)
      sqlCmd.Parameters.AddWithValue("@status", rObjUser.Status)
      sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjUser.LastUpdated_By)
      sqlCmd.ExecuteNonQuery()

      trnSQL.Commit()

    Catch ex As Exception
      trnSQL.Rollback()
      rObjMessage.MsgCode = "UpdatingUserStatus"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgBody = ex.Message
      Throw
    Finally
      trnSQL.Dispose()
      conSQL.Close()
      conSQL.Dispose()
    End Try

  End Sub

#End Region

#Region "Master Public Functions"

  Public Shared Function GetMasterList(ByVal rStrSystemCode As String, ByVal rStrCompanyCode As String, ByVal rStrSourceTable As String, ByVal rStrSectionCode As String, ByRef rObjMessage As MessageObject) As DataSet

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlDa As SqlDataAdapter
    Dim ds As DataSet = New DataSet()
    Dim strSql As String

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))

    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSql = <string>
        SELECT a.Code, a.Description 
        FROM <%= rStrSourceTable %> AS a 
        WHERE a.Company_Code = @company_code 
          <%= IIf(rStrSectionCode = "MASTERUSERGROUP", "", " AND a.Section_Code = @section_code ") %>
          AND a.Status = 'A'
        ORDER by 2 

      </string>.Value()
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSql
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@section_code", rStrSectionCode)
      sqlDa = New SqlDataAdapter(sqlCmd)
      sqlDa.Fill(ds)

    Catch ex As Exception
      rObjMessage.MsgCode = "GettingMasterList"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgBody = ex.Message
      Throw ex
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return ds
  End Function

  Public Shared Function GetCurrentCompanyCode(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds user records.                                              ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim lstStandard2User As List(Of Standard2) = New List(Of Standard2)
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

#End Region


End Class