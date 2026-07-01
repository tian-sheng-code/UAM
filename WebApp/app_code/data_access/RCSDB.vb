Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic

Public Class RCSDB

#Region "Private Functions"

  Private Shared Function GetUserTableSortBy(ByVal rStrSort As String) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section sets sorting setting for Server List.                             ---
    '-----------------------------------------------------------------------------------------

    Select Case LCase(rStrSort)
      Case "account_name"
        Return "a.ncharAccountName"
      Case "account_name desc"
        Return "a.ncharAccountName DESC"
      Case "user_name"
        Return "a.ncharName"
      Case "user_name desc"
        Return "a.ncharName DESC"
      Case "user_login_id"
        Return "a.nvarcharUserID"
      Case "user_login_id desc"
        Return "a.nvarcharUserID DESC"
      Case "role_desc"
        Return "c.ncharRoleName"
      Case "role_desc desc"
        Return "c.ncharRoleName DESC"
      Case "department_desc"
        Return "d.ncharDepartmentName"
      Case "department_desc desc"
        Return "d.ncharDepartmentName DESC"
      Case "email"
        Return "b.ncharEmail"
      Case "email desc"
        Return "b.ncharEmail DESC"
      Case "status_user"
        Return "a.bitStatus"
      Case "status_user desc"
        Return "a.bitStatus DESC"
      Case "confirmation"
        Return "a.bitComfirm"
      Case "confirmation desc"
        Return "a.bitComfirm DESC"
      Case "allow_login"
        Return "a.bitLogin"
      Case "allow_login desc"
        Return "a.bitLogin DESC"
      Case "employee_id"
        Return "b.ncharEmployeeID"
      Case "employee_id desc"
        Return "b.ncharEmployeeID DESC"
      Case Else
        Return "a.ncharName"
    End Select

  End Function

  Private Shared Function GetRoleTableSortBy(ByVal rStrSort As String) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section sets sorting setting for Server List.                             ---
    '-----------------------------------------------------------------------------------------

    Select Case LCase(rStrSort)

      Case "role_name"
        Return "a.ncharRoleName"
      Case "role_name desc"
        Return "a.ncharRoleName DESC"
      Case "role_desc"
        Return "a.nvarcharDescription"
      Case "role_desc desc"
        Return "a.nvarcharDescription DESC"
      Case Else
        Return "a.ncharRoleName"
    End Select

  End Function

#End Region

#Region "Public Functions (User)"

  Public Shared Function GetUsers(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, _
                                  ByVal rStrAccountName As String, ByVal rStrUserID As String, ByVal rStrUserName As String, _
                                  ByVal rStrEmail As String, ByVal rStrDepartment As String, _
                                  ByVal rStrRole As String, ByVal rStrStatus As String, _
                                  ByVal rStrConfirm As String, ByVal rStrLogin As String, _
                                  ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of RCS) 'ok

    '-----------------------------------------------------------------------------------------
    '---  1. This section bind servers records.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim objRCS As RCS
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim lstRCS As List(Of RCS) = New List(Of RCS)
    Dim strSQL As String = ""
    Dim i As Integer = 0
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
      strSQL = ""
      strSQL = strSQL & "Select a.*, b.ncharEmail, b.ncharEmployeeID,b.intDepartmentID , c.ncharRoleName, d.ncharDepartmentName "
      strSQL = strSQL & "From   tblUserM" & rStrSourceTableType & " as a "
      strSQL = strSQL & "         Left Join tblUserD" & rStrSourceTableType & " as b on a.intUserID = b.intUserID "
      strSQL = strSQL & "         Left Join tblRole as c on c.intRoleID = a.intRoleID "
      strSQL = strSQL & "         Left Join tblDepartment as d on d.intDepartmentID = b.intDepartmentID "
      strSQL = strSQL & "Where  (a.ncharAccountName like @account_name or @account_name is null) and "
      strSQL = strSQL & "       (a.nvarcharUserID = @user_id or @user_id is null) and "
      strSQL = strSQL & "       (a.ncharName like @user_name or @user_name is null) and "
      strSQL = strSQL & "       (b.ncharEmail like @email or @email is null) and "
      strSQL = strSQL & "       (c.ncharRoleName like @role or @role is null) and "
      strSQL = strSQL & "       (d.ncharDepartmentName like @department or @department is null) and "
      strSQL = strSQL & "       (a.bitComfirm = @confirm or @confirm is null) and "
      strSQL = strSQL & "       (a.bitLogin = @login or @login is null) and "
      If lstEmployeeMaster.Count > 0 And GeneralManager.GetFilterData = 1 Then
        strSQL = strSQL & "  (b.ncharEmployeeID in ( "
        For i = 0 To lstEmployeeMaster.Count - 1
          If i <> 0 Then
            strSQL = strSQL & ","
          End If
          strSQL = strSQL & " @emp_id" & i.ToString & " "
        Next
        strSQL = strSQL & "   )) and "
      End If
      strSQL = strSQL & "       (a.bitStatus = @status or @status is null)  "
      strSQL = strSQL & "Order  By " & RCSDB.GetUserTableSortBy(rStrSort) & " "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@user_id", IIf(rStrUserID = "", DBNull.Value, rStrUserID))
      sqlCmd.Parameters.AddWithValue("@account_name", IIf(rStrAccountName = "", DBNull.Value, "%" & rStrAccountName & "%"))
      sqlCmd.Parameters.AddWithValue("@user_name", IIf(rStrUserName = "", DBNull.Value, "%" & rStrUserName & "%"))
      sqlCmd.Parameters.AddWithValue("@email", IIf(rStrEmail = "", DBNull.Value, "%" & rStrEmail & "%"))
      sqlCmd.Parameters.AddWithValue("@role", IIf(rStrRole = "", DBNull.Value, "%" & rStrRole & "%"))
      sqlCmd.Parameters.AddWithValue("@department", IIf(rStrDepartment = "", DBNull.Value, "%" & rStrDepartment & "%"))
      If rStrStatus = GeneralManager.GetYesCode Then
        sqlCmd.Parameters.AddWithValue("@status", "1")
      ElseIf rStrStatus = GeneralManager.GetNoCode Then
        sqlCmd.Parameters.AddWithValue("@status", "0")
      Else
        sqlCmd.Parameters.AddWithValue("@status", DBNull.Value)
      End If
      If rStrConfirm = GeneralManager.GetYesCode Then
        sqlCmd.Parameters.AddWithValue("@confirm", "1")
      ElseIf rStrConfirm = GeneralManager.GetNoCode Then
        sqlCmd.Parameters.AddWithValue("@confirm", "0")
      Else
        sqlCmd.Parameters.AddWithValue("@confirm", DBNull.Value)
      End If
      If rStrLogin = GeneralManager.GetYesCode Then
        sqlCmd.Parameters.AddWithValue("@login", "1")
      ElseIf rStrLogin = GeneralManager.GetNoCode Then
        sqlCmd.Parameters.AddWithValue("@login", "0")
      Else
        sqlCmd.Parameters.AddWithValue("@login", DBNull.Value)
      End If
      If lstEmployeeMaster.Count > 0 And GeneralManager.GetFilterData = 1 Then
        For i = 0 To lstEmployeeMaster.Count - 1
          sqlCmd.Parameters.AddWithValue("@emp_id" & i.ToString, lstEmployeeMaster(i).Employee_ID)
        Next
      End If
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objRCS = New RCS()
        objRCS.System_Code = rStrSystemCode
        objRCS.System_Description = objSystemAccess.System_Description
        objRCS.System_CompanyName = objSystemAccess.System_CompanyName
        objRCS.User_ID = sqlReader.GetInt32(sqlReader.GetOrdinal("intUserID"))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("nvarcharUserID")).Equals(DBNull.Value)) Then
          objRCS.User_Login_ID = sqlReader.GetString(sqlReader.GetOrdinal("nvarcharUserID")).Trim
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ncharName")).Equals(DBNull.Value)) Then
          objRCS.User_Name = sqlReader.GetString(sqlReader.GetOrdinal("ncharName"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("bitStatus")).Equals(DBNull.Value)) Then
          objRCS.Status_User = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitStatus"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("intRoleID")).Equals(DBNull.Value)) Then
          objRCS.Role_ID = sqlReader.GetInt32(sqlReader.GetOrdinal("intRoleID"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ncharRoleName")).Equals(DBNull.Value)) Then
          objRCS.Role_Desc = sqlReader.GetString(sqlReader.GetOrdinal("ncharRoleName"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("datetimeJoinedDate")).Equals(DBNull.Value)) Then
          objRCS.Joined_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("datetimeJoinedDate")), GeneralManager.GetDateTimeEntryFormatConfig)
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("bitComfirm")).Equals(DBNull.Value)) Then
          objRCS.Confirmation = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitComfirm"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("datetimeComfirmationDate")).Equals(DBNull.Value)) Then
          objRCS.Confirmation_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("datetimeComfirmationDate")), GeneralManager.GetDateTimeEntryFormatConfig)
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ncharAccountName")).Equals(DBNull.Value)) Then
          objRCS.Account_Name = sqlReader.GetString(sqlReader.GetOrdinal("ncharAccountName"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("bitLogin")).Equals(DBNull.Value)) Then
          objRCS.Allow_Login = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitLogin"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("intCompanyID")).Equals(DBNull.Value)) Then
          objRCS.Company_ID = sqlReader.GetInt32(sqlReader.GetOrdinal("intCompanyID"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("intnAttempt")).Equals(DBNull.Value)) Then
          objRCS.Attempt = sqlReader.GetInt16(sqlReader.GetOrdinal("intnAttempt"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("nvarcharFullName")).Equals(DBNull.Value)) Then
          objRCS.Full_Name = sqlReader.GetString(sqlReader.GetOrdinal("nvarcharFullName"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("datetimeResignationDate")).Equals(DBNull.Value)) Then
          objRCS.Resignation_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("datetimeResignationDate")), GeneralManager.GetDateTimeEntryFormatConfig)
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("intDepartmentID")).Equals(DBNull.Value)) Then
          objRCS.Department_ID = sqlReader.GetInt32(sqlReader.GetOrdinal("intDepartmentID"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ncharDepartmentName")).Equals(DBNull.Value)) Then
          objRCS.Department_Desc = sqlReader.GetString(sqlReader.GetOrdinal("ncharDepartmentName"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ncharEmail")).Equals(DBNull.Value)) Then
          objRCS.Email = sqlReader.GetString(sqlReader.GetOrdinal("ncharEmail"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ncharEmployeeID")).Equals(DBNull.Value)) Then
          objRCS.Employee_ID = sqlReader.GetString(sqlReader.GetOrdinal("ncharEmployeeID"))
        End If
        If rStrSourceTableType = GeneralManager.GetTemporaryTable Then
          If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Effective_Date")).Equals(DBNull.Value)) Then
            objRCS.Effective_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
            objRCS.Effective_Time = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetTimeEntryFormatConfig)
          End If
        End If
        lstRCS.Add(objRCS)
      End While
      sqlReader.Close()

      If rStrSourceTableType = GeneralManager.GetTemporaryTable() Then


        'Dim objApproval As Approval
        For i = 0 To lstRCS.Count - 1
          objRCS = lstRCS(i)
          ApprovalManager.FillApprovalStatus(objRCS, rStrSourceTableType, rObjMessage)
          'objApproval = ApprovalManager.GetApprovalStatus(rStrSystemCode, objRCS.User_ID, rObjMessage)
          'objRCS.Approval_Status = objApproval.Status
          'objRCS.Approval_Status_Desc = objApproval.Status_Desc
          'objRCS.Approver1_Remark = ""
          'If objApproval.Approver1_Remark <> "" Then
          '  objRCS.Approver1_Remark = objRCS.Approver1_Remark & objApproval.Approver1_ByName & ": " & objApproval.Approver1_Remark & "<br />"
          'End If
          'If objApproval.Approver2_Remark <> "" Then
          '  objRCS.Approver1_Remark = objRCS.Approver1_Remark & objApproval.Approver2_ByName & ": " & objApproval.Approver2_Remark & "<br />"
          'End If
          objRCS.Source_Table_Type = GeneralManager.GetTemporaryTable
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

    Return lstRCS

  End Function

  Public Shared Function GetAccessDataSet(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject) As DataSet

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Group Company list information.                                   ---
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

      strSQL = "Select * From ( "
      strSQL = strSQL & "select cast(a.intUserID as varchar) as UserID, b.ncharRoleName "
      strSQL = strSQL & " from tblUserM" & rStrSourceTableType & " a"
      strSQL = strSQL & "   LEFT JOIN tblRole as b on a.intRoleID = b.intRoleID"
      strSQL = strSQL & ") as Result "
      strSQL = strSQL & " Where UserID = @user_id "
      strSQL = strSQL & " order by UserID, ncharRoleName "

      sqlCmd.CommandType = CommandType.Text
      '------------------------------------------------------------------------------------------------
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@user_id", rStrUserID)

      sqlCmd.CommandText = strSQL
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

  Public Shared Function GetUser(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As Integer, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject) As RCS 'ok

    '-----------------------------------------------------------------------------------------
    '---  1. This section bind servers records.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim objRCS As RCS = New RCS()
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader

    Dim strSQL As String = ""
    Dim i As Integer = 0
    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rStrConnString, rObjMessage)

    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Select a.*, b.ncharEmail, b.intDepartmentID, b.ncharEmployeeID, b.ncharMobileNo, b.ncharPhoneNo, b.ncharJobTitle, b.nvarcharDescription, c.ncharRoleName, d.ncharDepartmentName, b.intDepartmentHeadID "
      strSQL = strSQL & "From   tblUserM" & rStrSourceTableType & " as a "
      strSQL = strSQL & "         Left Join tblUserD" & rStrSourceTableType & " as b on a.intUserID = b.intUserID "
      strSQL = strSQL & "         Left Join tblRole as c on c.intRoleID = a.intRoleID "
      strSQL = strSQL & "         Left Join tblDepartment as d on d.intDepartmentID = b.intDepartmentID "
      If IsNumeric(rStrUserID) Then
        strSQL = strSQL & "Where  (a.intUserID = @user_id) "
      Else
        strSQL = strSQL & "Where  (a.ncharEmployeeID = @user_id) "
      End If
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@user_id", rStrUserID)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objRCS = New RCS()
        objRCS.System_Code = rStrSystemCode
        objRCS.System_Description = objSystemAccess.System_Description
        objRCS.System_CompanyName = objSystemAccess.System_CompanyName
        objRCS.User_ID = sqlReader.GetInt32(sqlReader.GetOrdinal("intUserID"))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("nvarcharUserID")).Equals(DBNull.Value)) Then
          objRCS.User_Login_ID = sqlReader.GetString(sqlReader.GetOrdinal("nvarcharUserID")).Trim
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ncharName")).Equals(DBNull.Value)) Then
          objRCS.User_Name = sqlReader.GetString(sqlReader.GetOrdinal("ncharName")).Trim
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("bitStatus")).Equals(DBNull.Value)) Then
          objRCS.Status_User = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitStatus"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("intRoleID")).Equals(DBNull.Value)) Then
          objRCS.Role_ID = sqlReader.GetInt32(sqlReader.GetOrdinal("intRoleID"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ncharRoleName")).Equals(DBNull.Value)) Then
          objRCS.Role_Desc = sqlReader.GetString(sqlReader.GetOrdinal("ncharRoleName")).Trim
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("datetimeJoinedDate")).Equals(DBNull.Value)) Then
          objRCS.Joined_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("datetimeJoinedDate")), GeneralManager.GetDateTimeEntryFormatConfig)
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("bitComfirm")).Equals(DBNull.Value)) Then
          objRCS.Confirmation = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitComfirm"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("datetimeComfirmationDate")).Equals(DBNull.Value)) Then
          objRCS.Confirmation_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("datetimeComfirmationDate")), GeneralManager.GetDateTimeEntryFormatConfig)
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ncharAccountName")).Equals(DBNull.Value)) Then
          objRCS.Account_Name = sqlReader.GetString(sqlReader.GetOrdinal("ncharAccountName")).Trim
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("bitLogin")).Equals(DBNull.Value)) Then
          objRCS.Allow_Login = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitLogin"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("intCompanyID")).Equals(DBNull.Value)) Then
          objRCS.Company_ID = sqlReader.GetInt32(sqlReader.GetOrdinal("intCompanyID"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("intnAttempt")).Equals(DBNull.Value)) Then
          objRCS.Attempt = sqlReader.GetInt16(sqlReader.GetOrdinal("intnAttempt"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("nvarcharFullName")).Equals(DBNull.Value)) Then
          objRCS.Full_Name = sqlReader.GetString(sqlReader.GetOrdinal("nvarcharFullName")).Trim
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("datetimeResignationDate")).Equals(DBNull.Value)) Then
          objRCS.Resignation_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("datetimeResignationDate")), GeneralManager.GetDateTimeEntryFormatConfig)
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("intDepartmentID")).Equals(DBNull.Value)) Then
          objRCS.Department_ID = sqlReader.GetInt32(sqlReader.GetOrdinal("intDepartmentID"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ncharDepartmentName")).Equals(DBNull.Value)) Then
          objRCS.Department_Desc = sqlReader.GetString(sqlReader.GetOrdinal("ncharDepartmentName")).Trim
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("intDepartmentHeadID")).Equals(DBNull.Value)) Then
          objRCS.Department_Head_ID = sqlReader.GetInt32(sqlReader.GetOrdinal("intDepartmentHeadID"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ncharEmail")).Equals(DBNull.Value)) Then
          objRCS.Email = sqlReader.GetString(sqlReader.GetOrdinal("ncharEmail")).Trim
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ncharEmployeeID")).Equals(DBNull.Value)) Then
          objRCS.Employee_ID = sqlReader.GetString(sqlReader.GetOrdinal("ncharEmployeeID")).Trim
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ncharMobileNo")).Equals(DBNull.Value)) Then
          objRCS.Mobile_No = sqlReader.GetString(sqlReader.GetOrdinal("ncharMobileNo")).Trim
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ncharPhoneNo")).Equals(DBNull.Value)) Then
          objRCS.Phone_No = sqlReader.GetString(sqlReader.GetOrdinal("ncharPhoneNo")).Trim
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ncharJobTitle")).Equals(DBNull.Value)) Then
          objRCS.Job_Title = sqlReader.GetString(sqlReader.GetOrdinal("ncharJobTitle")).Trim
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("nvarcharDescription")).Equals(DBNull.Value)) Then
          objRCS.Description = sqlReader.GetString(sqlReader.GetOrdinal("nvarcharDescription"))
        End If
        If rStrSourceTableType = GeneralManager.GetTemporaryTable Then
          If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Effective_Date")).Equals(DBNull.Value)) Then
            objRCS.Effective_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
            objRCS.Effective_Time = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetTimeEntryFormatConfig)
          End If
        End If
      End While
      sqlReader.Close()

      ApprovalManager.FillApprovalStatus(objRCS, rStrSourceTableType, rObjMessage)

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingUser"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return objRCS

  End Function

  Public Shared Sub InsertUpdateUser(ByVal rObjRCS As RCS, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section inserts/updates server record.                                  ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""
    Dim sqlReader As SqlDataReader

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rObjRCS.System_Code, rStrConnString, rObjMessage)
    rObjRCS.System_Description = objSystemAccess.System_Description
    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction()

    Try
      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL

      '--- Insert / Update

      If (rObjRCS.Action = "INSERT") Then 'INSERT
        '------------------------------------------------------------------------------------------------
        If rObjRCS.User_ID = 0 Then
          strSQL = ""
          strSQL = " Select coalesce(MAX(intUserID), 0) as intUserID FROM tblUserM"
          sqlCmd.CommandText = strSQL
          sqlCmd.Parameters.Clear()
          sqlReader = sqlCmd.ExecuteReader()
          If sqlReader.Read = True Then
            rObjRCS.User_ID = sqlReader.GetInt32(sqlReader.GetOrdinal("intUserID")) + 1
          End If
          sqlReader.Close()
          strSQL = ""
          strSQL = " Select coalesce(MAX(intUserID), 0) as intUserID FROM tblUserM" & GeneralManager.GetTemporaryTable
          sqlCmd.CommandText = strSQL
          sqlCmd.Parameters.Clear()
          sqlReader = sqlCmd.ExecuteReader()
          If sqlReader.Read = True Then
            If sqlReader.GetInt32(sqlReader.GetOrdinal("intUserID")) + 1 > rObjRCS.User_ID Then
              rObjRCS.User_ID = sqlReader.GetInt32(sqlReader.GetOrdinal("intUserID")) + 1
            End If
          End If
          sqlReader.Close()
          If rObjRCS.Source_Table_Type = GeneralManager.GetTemporaryTable Then rObjRCS.User_ID = rObjRCS.User_ID + 1000
        End If

        strSQL = ""
        strSQL = strSQL & "INSERT INTO tblUserM" & rObjRCS.Source_Table_Type & " ( "
        If rObjRCS.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          strSQL = strSQL & "  intUserID, "
        End If
        strSQL = strSQL & "  nvarcharUserID,"
        strSQL = strSQL & "  ncharName, "
        strSQL = strSQL & "  nvarcharFullName, "
        strSQL = strSQL & "  intRoleID, "
        strSQL = strSQL & "  bitComfirm, "
        strSQL = strSQL & "  datetimeJoinedDate, "
        strSQL = strSQL & "  datetimeComfirmationDate, "
        strSQL = strSQL & "  datetimeResignationDate, "
        strSQL = strSQL & "  bitStatus, "
        strSQL = strSQL & "  ncharAccountName, "
        strSQL = strSQL & "  bitLogin, "
        strSQL = strSQL & "  intCompanyID, "
        If rObjRCS.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          strSQL = strSQL & "   Effective_Date, "
        End If
        strSQL = strSQL & "  nvarcharLastUserName, "
        strSQL = strSQL & "  intLastUserID, "
        strSQL = strSQL & "  smalldatetimeTimeStamp "
        strSQL = strSQL & "  ) "
        strSQL = strSQL & "Values ( "
        If rObjRCS.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          strSQL = strSQL & "   @user_id,"
        End If
        strSQL = strSQL & "  @user_login_id, "
        strSQL = strSQL & "  @user_name, "
        strSQL = strSQL & "  @full_name, "
        strSQL = strSQL & "  @role_id, "
        strSQL = strSQL & "  @confirm, "
        strSQL = strSQL & "  @joined_date, "
        strSQL = strSQL & "  @confirmation_date, "
        strSQL = strSQL & "  @resignation_date, "
        strSQL = strSQL & "  @status, "
        strSQL = strSQL & "  @account_name, "
        strSQL = strSQL & "  @login, "
        strSQL = strSQL & "  @company_id, "
        If rObjRCS.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          strSQL = strSQL & "   @Effective_Date,"
        End If
        strSQL = strSQL & "  @last_user_name, "
        strSQL = strSQL & "  @last_user_id, "
        strSQL = strSQL & "  getdate() "
        strSQL = strSQL & ") "
        '------------------------------------------------------------------------------------------------
      Else 'UPDATE
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "Update tblUserM" & rObjRCS.Source_Table_Type & " "
        strSQL = strSQL & "Set      ncharName                   = @user_name, "
        strSQL = strSQL & "         nvarcharFullName            = @full_name, "
        strSQL = strSQL & "         nvarcharUserID              = @user_login_id, "
        strSQL = strSQL & "         intRoleID                   = @role_id, "
        strSQL = strSQL & "         bitComfirm                  = @confirm, "
        strSQL = strSQL & "         datetimeJoinedDate          = @joined_date, "
        strSQL = strSQL & "         datetimeComfirmationDate    = @confirmation_date, "
        strSQL = strSQL & "         datetimeResignationDate     = @resignation_date, "
        strSQL = strSQL & "         bitStatus                   = @status, "
        strSQL = strSQL & "         bitLogin                    = @login, "
        strSQL = strSQL & "         intCompanyID                = @company_id, "
        strSQL = strSQL & "         intnAttempt                 = @attempt, "
        If rObjRCS.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          strSQL = strSQL & "       Effective_Date              = @Effective_Date, "
        End If
        strSQL = strSQL & "         nvarcharLastUserName        = @last_user_name, "
        strSQL = strSQL & "         intLastUserID               = @last_user_id, "
        strSQL = strSQL & "         smalldatetimeTimeStamp      = getdate() "
        strSQL = strSQL & "Where  intUserID                     = @user_id "
        '------------------------------------------------------------------------------------------------
      End If

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@user_id", rObjRCS.User_ID)
      sqlCmd.Parameters.AddWithValue("@user_login_id", rObjRCS.User_Login_ID)
      sqlCmd.Parameters.AddWithValue("@account_name", rObjRCS.Account_Name)
      sqlCmd.Parameters.AddWithValue("@user_name", rObjRCS.User_Name)

      sqlCmd.Parameters.AddWithValue("@full_name", rObjRCS.Full_Name)
      sqlCmd.Parameters.AddWithValue("@role_id", IIf(rObjRCS.Role_ID = 0, DBNull.Value, rObjRCS.Role_ID))
      sqlCmd.Parameters.AddWithValue("@confirm", rObjRCS.Confirmation)

      sqlCmd.Parameters.AddWithValue("@joined_date", IIf(rObjRCS.Joined_Date = "", DBNull.Value, rObjRCS.Joined_Date))
      sqlCmd.Parameters.AddWithValue("@confirmation_date", IIf(rObjRCS.Confirmation_Date = "", DBNull.Value, rObjRCS.Confirmation_Date))
      sqlCmd.Parameters.AddWithValue("@resignation_date", IIf(rObjRCS.Resignation_Date = "", DBNull.Value, rObjRCS.Resignation_Date))
      sqlCmd.Parameters.AddWithValue("@status", rObjRCS.Status_User)
      sqlCmd.Parameters.AddWithValue("@login", rObjRCS.Allow_Login)
      sqlCmd.Parameters.AddWithValue("@company_id", IIf(rObjRCS.Company_ID = 0, DBNull.Value, rObjRCS.Company_ID))
      If rObjRCS.Allow_Login = True Then rObjRCS.Attempt = 0
      sqlCmd.Parameters.AddWithValue("@attempt", rObjRCS.Attempt)
      sqlCmd.Parameters.AddWithValue("@last_user_name", rObjRCS.LastUpdated_ByName)
      sqlCmd.Parameters.AddWithValue("@last_user_id", rObjRCS.LastUpdated_By)
      sqlCmd.Parameters.AddWithValue("@Effective_Date", IIf(rObjRCS.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjRCS.Effective_Date & " " & rObjRCS.Effective_Time))

      sqlCmd.ExecuteNonQuery()


      If (rObjRCS.Action = "INSERT") Then 'INSERT
        If rObjRCS.Source_Table_Type = "" Then
          strSQL = ""
          strSQL = " Select coalesce(MAX(intUserID), 0) as intUserID FROM tblUserM"
          sqlCmd.CommandText = strSQL
          sqlCmd.Parameters.Clear()
          sqlReader = sqlCmd.ExecuteReader()
          If sqlReader.Read = True Then
            rObjRCS.User_ID = sqlReader.GetInt32(sqlReader.GetOrdinal("intUserID"))
          End If
          sqlReader.Close()
        End If

        If rObjRCS.User_ID <> 0 Then
          '------------------------------------------------------------------------------------------------
          strSQL = ""
          strSQL = strSQL & "INSERT INTO tblUserD" & rObjRCS.Source_Table_Type & " ( "
          strSQL = strSQL & "  intUserID, "
          strSQL = strSQL & "  ncharEmployeeID, "
          strSQL = strSQL & "  ncharEmail, "
          strSQL = strSQL & "  ncharMobileNo, "
          strSQL = strSQL & "  ncharPhoneNo, "
          strSQL = strSQL & "  ncharJobTitle, "
          strSQL = strSQL & "  nvarcharDescription, "
          strSQL = strSQL & "  intDepartmentID, "
          strSQL = strSQL & "  intDepartmentHeadID, "
          strSQL = strSQL & "  nvarcharLastUserName, "
          strSQL = strSQL & "  intLastUserID, "
          strSQL = strSQL & "  smalldatetimeTimeStamp "
          strSQL = strSQL & "  ) "
          strSQL = strSQL & "Values ( "
          strSQL = strSQL & "  @user_id, "
          strSQL = strSQL & "  @employee_id, "
          strSQL = strSQL & "  @email, "
          strSQL = strSQL & "  @mobile_no, "
          strSQL = strSQL & "  @phone_no, "
          strSQL = strSQL & "  @job_title, "
          strSQL = strSQL & "  @description, "
          strSQL = strSQL & "  @department_id, "
          strSQL = strSQL & "  @department_head_id, "
          strSQL = strSQL & "  @last_user_name, "
          strSQL = strSQL & "  @last_user_id, "
          strSQL = strSQL & "  getdate() "
          strSQL = strSQL & ") "
        End If

        '------------------------------------------------------------------------------------------------
      Else 'UPDATE
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "Update tblUserD" & rObjRCS.Source_Table_Type & " "
        strSQL = strSQL & "Set      ncharEmployeeID             = @employee_id, "
        strSQL = strSQL & "         ncharEmail                  = @email, "
        strSQL = strSQL & "         ncharMobileNo               = @mobile_no, "
        strSQL = strSQL & "         ncharPhoneNo                = @phone_no, "
        strSQL = strSQL & "         ncharJobTitle               = @job_title, "
        strSQL = strSQL & "         nvarcharDescription         = @description, "
        strSQL = strSQL & "         intDepartmentID             = @department_id, "
        strSQL = strSQL & "         intDepartmentHeadID         = @department_head_id, "
        strSQL = strSQL & "         nvarcharLastUserName        = @last_user_name, "
        strSQL = strSQL & "         intLastUserID               = @last_user_id, "
        strSQL = strSQL & "         smalldatetimeTimeStamp      = getdate() "
        strSQL = strSQL & "Where  intUserID                     = @user_id "
        '------------------------------------------------------------------------------------------------
      End If

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@user_id", rObjRCS.User_ID)
      sqlCmd.Parameters.AddWithValue("@employee_id", rObjRCS.Employee_ID)
      sqlCmd.Parameters.AddWithValue("@email", rObjRCS.Email)
      sqlCmd.Parameters.AddWithValue("@mobile_no", rObjRCS.Mobile_No)
      sqlCmd.Parameters.AddWithValue("@phone_no", rObjRCS.Phone_No)
      sqlCmd.Parameters.AddWithValue("@job_title", rObjRCS.Job_Title)
      sqlCmd.Parameters.AddWithValue("@description", rObjRCS.Description)
      sqlCmd.Parameters.AddWithValue("@department_id", IIf(rObjRCS.Department_ID = 0, DBNull.Value, rObjRCS.Department_ID))
      sqlCmd.Parameters.AddWithValue("@department_head_id", IIf(rObjRCS.Department_Head_ID = 0, DBNull.Value, rObjRCS.Department_Head_ID))
      sqlCmd.Parameters.AddWithValue("@last_user_name", rObjRCS.LastUpdated_ByName)
      sqlCmd.Parameters.AddWithValue("@last_user_id", rObjRCS.LastUpdated_By)
      sqlCmd.ExecuteNonQuery()

      trnSQL.Commit()

      BaseUserManager.InsertUpdateApplicationUser(rObjRCS)

      rObjMessage.ReturnKey = rObjRCS.User_ID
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

  End Sub


  Public Shared Sub UpdateEffectiveDate(ByVal rObjUser As BaseUser, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section inserts/updates server record.                                  ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""
    'Dim sqlReader As SqlDataReader

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rObjUser.System_Code, rStrConnString, rObjMessage)
    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction()

    Try
      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Update tblUserM" & rObjUser.Source_Table_Type & " "
      strSQL = strSQL & "Set  Effective_Date              = @Effective_Date,   "
      strSQL = strSQL & "     nvarcharLastUserName        = @last_user_name, "
      strSQL = strSQL & "     smalldatetimeTimeStamp      = getdate() "
      strSQL = strSQL & "Where  intUserID                 IN (select intUserID from  tblUserD" & rObjUser.Source_Table_Type & "   where ncharEmployeeID =  @emp_id )"
      '------------------------------------------------------------------------------------------------


      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@emp_id", rObjUser.Employee_ID)
      sqlCmd.Parameters.AddWithValue("@last_user_name", rObjUser.LastUpdated_ByName)
      sqlCmd.Parameters.AddWithValue("@last_user_id", rObjUser.LastUpdated_By)
      sqlCmd.Parameters.AddWithValue("@Effective_Date", IIf(rObjUser.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjUser.Effective_Date & " " & rObjUser.Effective_Time))

      sqlCmd.ExecuteNonQuery()
      trnSQL.Commit()


      rObjMessage.ReturnKey = rObjUser.User_ID
    Catch ex As SqlException
      trnSQL.Rollback()
      If (ex.Number = 2627 Or ex.Number = 2601) Then
        rObjMessage.MsgCode = "UpdateEffectiveDate"
        rObjMessage.MsgType = "W"
      Else
        rObjMessage.MsgCode = "UpdateEffectiveDate"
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

  Public Shared Sub UpdateUserHOD(ByVal rSystemCode As String, ByVal rIntDepartmentHeadID As Integer, ByVal rIntReplacementDepartmentHeadID As Integer, ByVal rStrLastUpdatedBy As String, ByVal rStrLastUpdatedByName As String, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section inserts/updates server record.                                  ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rSystemCode, rObjMessage)

    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction()

    Try
      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL


      strSQL = ""
      strSQL = strSQL & "Update tblUserD "
      strSQL = strSQL & "Set      intDepartmentHeadID         = @replacement_department_head_id, "
      strSQL = strSQL & "         nvarcharLastUserName        = @last_user_name, "
      strSQL = strSQL & "         intLastUserID               = @last_user_id, "
      strSQL = strSQL & "         smalldatetimeTimeStamp      = getdate() "
      strSQL = strSQL & "Where  intDepartmentHeadID           = @department_head_id "
      '------------------------------------------------------------------------------------------------


      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@replacement_department_head_id", rIntReplacementDepartmentHeadID)
      sqlCmd.Parameters.AddWithValue("@department_head_id", rIntDepartmentHeadID)
      sqlCmd.Parameters.AddWithValue("@last_user_name", rStrLastUpdatedByName)
      sqlCmd.Parameters.AddWithValue("@last_user_id", rStrLastUpdatedBy)

      sqlCmd.ExecuteNonQuery()


      strSQL = ""
      '------------------------------------------------------------------------------------------------
      strSQL = strSQL & "Update tblDeputyDepartmentHead "
      strSQL = strSQL & "Set      intDepartmentHeadID         = @replacement_department_head_id, "
      strSQL = strSQL & "         smalldatetimeUpdate      = getdate() "
      strSQL = strSQL & "Where  intDepartmentHeadID           = @department_head_id "
      '------------------------------------------------------------------------------------------------


      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@replacement_department_head_id", rIntReplacementDepartmentHeadID)
      sqlCmd.Parameters.AddWithValue("@department_head_id", rIntDepartmentHeadID)

      sqlCmd.ExecuteNonQuery()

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
    Finally
      trnSQL.Dispose()
      conSQL.Close()
      conSQL.Dispose()
    End Try

  End Sub

  Public Shared Function CheckActiveHODUser(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rIntUserID As Integer, ByRef rObjMessage As MessageObject) As Boolean 'ok

    '-----------------------------------------------------------------------------------------
    '---  1. This section bind servers records.                                            ---
    '-----------------------------------------------------------------------------------------


    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim blnResult As Boolean = False
    Dim strSQL As String = ""
    Dim i As Integer = 0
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
      strSQL = strSQL & "From   tblUserM as a "
      strSQL = strSQL & "         Inner Join tblUserD as b on a.intUserID = b.intDepartmentHeadID "
      strSQL = strSQL & "         Inner Join tblRole as c on c.intRoleID = a.intRoleID and c.bitDepartmentHeadRole = 1 "
      strSQL = strSQL & "Where  (a.intUserID = @user_id) "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@user_id", rIntUserID)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      If sqlReader.Read() Then
        blnResult = True
      End If
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingUser"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return blnResult

  End Function

  Public Shared Function GetUserIDByADAccount(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrADAccount As String, ByRef rObjMessage As MessageObject) As Integer 'ok

    '-----------------------------------------------------------------------------------------
    '---  1. This section bind servers records.                                            ---
    '-----------------------------------------------------------------------------------------


    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim intResult As Integer = 0
    Dim strSQL As String = ""
    Dim i As Integer = 0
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
      strSQL = strSQL & "From   tblUserM" & rStrSourceTableType & " as a "
      strSQL = strSQL & "Where  (a.ncharAccountName = @ad_account) "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@ad_account", rStrADAccount)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      If sqlReader.Read() Then
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("intUserID")).Equals(DBNull.Value)) Then
          intResult = sqlReader.GetInt32(sqlReader.GetOrdinal("intUserID"))
        End If
      End If
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingUser"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return intResult

  End Function

  Public Shared Function GetUserIDByLoginID(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserLoginID As String, ByRef rObjMessage As MessageObject) As Integer 'ok

    '-----------------------------------------------------------------------------------------
    '---  1. This section bind servers records.                                            ---
    '-----------------------------------------------------------------------------------------


    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim intResult As Integer = 0
    Dim strSQL As String = ""
    Dim i As Integer = 0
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
      strSQL = strSQL & "From   tblUserM" & rStrSourceTableType & " as a "
      strSQL = strSQL & "Where  (a.nvarcharUserID = @user_login_id) "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@user_login_id", rStrUserLoginID)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      If sqlReader.Read() Then
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("intUserID")).Equals(DBNull.Value)) Then
          intResult = sqlReader.GetInt32(sqlReader.GetOrdinal("intUserID"))
        End If
      End If
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingUser"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return intResult

  End Function

  Public Shared Function GetUserIDByEmployeeID(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserEmployeeID As String, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject) As Integer 'ok

    '-----------------------------------------------------------------------------------------
    '---  1. This section bind servers records.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim intResult As Integer = 0
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader

    Dim strSQL As String = ""
    Dim i As Integer = 0
    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rStrConnString, rObjMessage)

    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Select intUserID, ncharEmployeeID "
      strSQL = strSQL & "From    tblUserD" & rStrSourceTableType & "  "
      strSQL = strSQL & "Where  (ncharEmployeeID = @user_login_id) "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@user_login_id", rStrUserEmployeeID)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      If sqlReader.Read() Then
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("intUserID")).Equals(DBNull.Value)) Then
          intResult = sqlReader.GetInt32(sqlReader.GetOrdinal("intUserID"))
        End If
      End If
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingUser"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return intResult

  End Function

  Public Shared Sub DeleteUser(ByVal rObjRCS As RCS, ByVal rMassDisabled As Boolean, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section deletes user record.                                             ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rObjRCS.System_Code, rObjMessage)

    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL

      If rObjRCS.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        '------------------------------------------------------------------------------------------------
        '--- Delete from temporary table
        '------------------------------------------------------------------------------------------------

        strSQL = ""
        strSQL = strSQL & "Delete FROM tblUSERD" & rObjRCS.Source_Table_Type & " "
        strSQL = strSQL & "Where  intUserID      = @user_id "
        '------------------------------------------------------------------------------------------------
        sqlCmd.CommandText = strSQL
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.AddWithValue("@user_id", rObjRCS.User_ID)
        sqlCmd.ExecuteNonQuery()


        strSQL = ""
        strSQL = strSQL & "Delete FROM tblUserM" & rObjRCS.Source_Table_Type & " "
        strSQL = strSQL & "Where  intUserID      = @user_id "
        '------------------------------------------------------------------------------------------------
        sqlCmd.CommandText = strSQL
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.AddWithValue("@user_id", rObjRCS.User_ID)
        sqlCmd.ExecuteNonQuery()

      Else
        '------------------------------------------------------------------------------------------------
        '--- delete from Actual Table (Insert to Temp Table with inactive status)
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "INSERT INTO tblUserM" & GeneralManager.GetTemporaryTable & " ( "
        strSQL = strSQL & "  intUserID, "
        strSQL = strSQL & "  nvarcharUserID,"
        strSQL = strSQL & "  ncharName, "
        strSQL = strSQL & "  nvarcharFullName, "
        strSQL = strSQL & "  intRoleID, "
        strSQL = strSQL & "  bitComfirm, "
        strSQL = strSQL & "  datetimeJoinedDate, "
        strSQL = strSQL & "  datetimeComfirmationDate, "
        strSQL = strSQL & "  datetimeResignationDate, "
        strSQL = strSQL & "  bitStatus, "
        strSQL = strSQL & "  ncharAccountName, "
        strSQL = strSQL & "  bitLogin, "
        strSQL = strSQL & "  intCompanyID, "
        'If rObjRCS.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        strSQL = strSQL & "   Effective_Date, "
        'End If
        strSQL = strSQL & "  nvarcharLastUserName, "
        strSQL = strSQL & "  intLastUserID, "
        strSQL = strSQL & "  smalldatetimeTimeStamp "
        strSQL = strSQL & "  ) "
        strSQL = strSQL & "Values ( "
        strSQL = strSQL & "  @user_id, "
        strSQL = strSQL & "  @user_login_id, "
        strSQL = strSQL & "  @user_name, "
        strSQL = strSQL & "  @full_name, "
        strSQL = strSQL & "  @role_id, "
        strSQL = strSQL & "  @confirm, "
        strSQL = strSQL & "  @joined_date, "
        strSQL = strSQL & "  @confirmation_date, "
        strSQL = strSQL & "  @resignation_date, "
        strSQL = strSQL & "  @status, "
        strSQL = strSQL & "  @account_name, "
        strSQL = strSQL & "  @login, "
        strSQL = strSQL & "  @company_id, "
        'If rObjRCS.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        strSQL = strSQL & "   @Effective_Date,"
        'End If
        strSQL = strSQL & "  @last_user_name, "
        strSQL = strSQL & "  @last_user_id, "
        strSQL = strSQL & "  getdate() "
        strSQL = strSQL & ") "
        '------------------------------------------------------------------------------------------------
        sqlCmd.CommandText = strSQL
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.AddWithValue("@user_id", rObjRCS.User_ID)
        sqlCmd.Parameters.AddWithValue("@user_login_id", rObjRCS.User_Login_ID)
        sqlCmd.Parameters.AddWithValue("@account_name", rObjRCS.Account_Name)
        sqlCmd.Parameters.AddWithValue("@user_name", rObjRCS.User_Name)

        sqlCmd.Parameters.AddWithValue("@full_name", rObjRCS.Full_Name)
        sqlCmd.Parameters.AddWithValue("@role_id", rObjRCS.Role_ID)
        sqlCmd.Parameters.AddWithValue("@confirm", rObjRCS.Confirmation)

        sqlCmd.Parameters.AddWithValue("@joined_date", IIf(rObjRCS.Joined_Date = "", DBNull.Value, rObjRCS.Joined_Date))
        sqlCmd.Parameters.AddWithValue("@confirmation_date", IIf(rObjRCS.Confirmation_Date = "", DBNull.Value, rObjRCS.Confirmation_Date))
        sqlCmd.Parameters.AddWithValue("@resignation_date", IIf(rObjRCS.Resignation_Date = "", DBNull.Value, rObjRCS.Resignation_Date))
        sqlCmd.Parameters.AddWithValue("@status", False)
        sqlCmd.Parameters.AddWithValue("@login", rObjRCS.Allow_Login)
        sqlCmd.Parameters.AddWithValue("@company_id", IIf(rObjRCS.Company_ID = 0, DBNull.Value, rObjRCS.Company_ID))
        sqlCmd.Parameters.AddWithValue("@attempt", rObjRCS.Attempt)
        sqlCmd.Parameters.AddWithValue("@last_user_name", rObjRCS.LastUpdated_ByName)
        sqlCmd.Parameters.AddWithValue("@last_user_id", rObjRCS.LastUpdated_By)
        sqlCmd.Parameters.AddWithValue("@Effective_Date", IIf(rObjRCS.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjRCS.Effective_Date & " " & rObjRCS.Effective_Time))

        sqlCmd.ExecuteNonQuery()

        strSQL = ""
        strSQL = strSQL & "INSERT INTO tblUserD" & GeneralManager.GetTemporaryTable & " ( "
        strSQL = strSQL & "  intUserID, "
        strSQL = strSQL & "  ncharEmployeeID, "
        strSQL = strSQL & "  ncharEmail, "
        strSQL = strSQL & "  ncharMobileNo, "
        strSQL = strSQL & "  ncharPhoneNo, "
        strSQL = strSQL & "  ncharJobTitle, "
        strSQL = strSQL & "  nvarcharDescription, "
        strSQL = strSQL & "  intDepartmentID, "
        strSQL = strSQL & "  intDepartmentHeadID, "
        strSQL = strSQL & "  nvarcharLastUserName, "
        strSQL = strSQL & "  intLastUserID, "
        strSQL = strSQL & "  smalldatetimeTimeStamp "
        strSQL = strSQL & "  ) "
        strSQL = strSQL & "Values ( "
        strSQL = strSQL & "  @user_id, "
        strSQL = strSQL & "  @employee_id, "
        strSQL = strSQL & "  @email, "
        strSQL = strSQL & "  @mobile_no, "
        strSQL = strSQL & "  @phone_no, "
        strSQL = strSQL & "  @job_title, "
        strSQL = strSQL & "  @description, "
        strSQL = strSQL & "  @department_id, "
        strSQL = strSQL & "  @department_head_id, "
        strSQL = strSQL & "  @last_user_name, "
        strSQL = strSQL & "  @last_user_id, "
        strSQL = strSQL & "  getdate() "
        strSQL = strSQL & ") "
        sqlCmd.CommandText = strSQL
        sqlCmd.Parameters.Clear()

        sqlCmd.Parameters.AddWithValue("@user_id", rObjRCS.User_ID)
        sqlCmd.Parameters.AddWithValue("@employee_id", rObjRCS.Employee_ID)
        sqlCmd.Parameters.AddWithValue("@email", rObjRCS.Email)
        sqlCmd.Parameters.AddWithValue("@mobile_no", rObjRCS.Mobile_No)
        sqlCmd.Parameters.AddWithValue("@phone_no", rObjRCS.Phone_No)
        sqlCmd.Parameters.AddWithValue("@job_title", rObjRCS.Job_Title)
        sqlCmd.Parameters.AddWithValue("@description", rObjRCS.Description)
        sqlCmd.Parameters.AddWithValue("@department_id", IIf(rObjRCS.Department_ID = 0, DBNull.Value, rObjRCS.Department_ID))
        sqlCmd.Parameters.AddWithValue("@department_head_id", IIf(rObjRCS.Department_Head_ID = 0, DBNull.Value, rObjRCS.Department_Head_ID))

        sqlCmd.Parameters.AddWithValue("@last_user_name", rObjRCS.LastUpdated_ByName)
        sqlCmd.Parameters.AddWithValue("@last_user_id", rObjRCS.LastUpdated_By)
        sqlCmd.ExecuteNonQuery()


      End If

      trnSQL.Commit()
      If rObjRCS.Source_Table_Type <> GeneralManager.GetTemporaryTable Then

      End If

    Catch ex As SqlException
      trnSQL.Rollback()
      rObjMessage.MsgCode = "DeletingUser"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      trnSQL.Dispose()
      conSQL.Close()
      conSQL.Dispose()
    End Try

  End Sub

  Public Shared Sub UpdateUserStatus(ByVal rObjRCS As RCS, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section deletes user record.                                             ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rObjRCS.System_Code, rObjMessage)

    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL


      '------------------------------------------------------------------------------------------------
      '--- Delete User Head
      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Update tblUserM "
      strSQL = strSQL & "set    bitStatus     = @status "
      strSQL = strSQL & "Where  UserID     = @user_id "
      '------------------------------------------------------------------------------------------------
      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@status", rObjRCS.Status_User)
      sqlCmd.Parameters.AddWithValue("@user_id", rObjRCS.User_ID)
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

  Public Shared Function GetUserListByReportingTo(ByVal rStrSystemCode As String, ByVal rStrRequesterID As String, ByRef rObjMessage As MessageObject) As DataSet 'ok

    '-----------------------------------------------------------------------------------------
    '---  1. This section bind users records based on Requester.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim dtsThis As DataSet = New DataSet
    Dim sqlAdapter As SqlDataAdapter
    Dim strSQL As String = ""
    Dim strEmployeeChecking As String = ""
    Dim i As Integer = 0
    Dim lstEmployee As List(Of Employee) = New List(Of Employee)

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

    lstEmployee = EmployeeManager.GetEmployees("", "", "", "", "A", rStrRequesterID, "", "", "", rObjMessage, "")
    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL.Open()

    Try

      If lstEmployee.Count > 0 Then
        For i = 0 To lstEmployee.Count - 1
          If strEmployeeChecking = "" Then
            strEmployeeChecking = "Where b.ncharEmployeeID in ( "
          Else
            strEmployeeChecking = strEmployeeChecking & " , "
          End If
          strEmployeeChecking = strEmployeeChecking & " @emp_id" & i
        Next
        strEmployeeChecking = strEmployeeChecking & " )"
      End If

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Select a.ncharName + '(' + b.ncharEmployeeID + ')' as Description, a.intUserID as Code "
      strSQL = strSQL & "From   tblUserM as a "
      strSQL = strSQL & "         Left Join tblUserD as b on a.intUserID = b.intUserID "
      strSQL = strSQL & strEmployeeChecking & " "
      strSQL = strSQL & "Order  By " & RCSDB.GetUserTableSortBy("") & " "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()

      If lstEmployee.Count > 0 Then
        For i = 0 To lstEmployee.Count - 1
          sqlCmd.Parameters.AddWithValue("@emp_id" & i, lstEmployee(i).Employee_ID)
        Next
      End If
      sqlAdapter = New SqlDataAdapter(sqlCmd)
      sqlAdapter.Fill(dtsThis)


    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingUsers"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return dtsThis

  End Function

  Public Shared Function GetHODUserList(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject) As DataSet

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
    If Not objSystemAccess Is Nothing Then

      conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
      conSQL.Open()

      Try

        sqlCmd = New SqlCommand()
        sqlCmd.Connection = conSQL

        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "select a.intUserID as Code, a.ncharName as Description "
        strSQL = strSQL & "From   tblUserM a "
        strSQL = strSQL & "       INNER JOIN tblRole b on a.intRoleID = b.intRoleID and bitDepartmentHeadRole = 1 "
        strSQL = strSQL & " where a.bitStatus = 1 "
        '------------------------------------------------------------------------------------------------

        sqlCmd.CommandText = strSQL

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
    Else
      conSQL = New SqlConnection(GeneralManager.GetConnectionString)
      conSQL.Open()

      Try

        sqlCmd = New SqlCommand()
        sqlCmd.Connection = conSQL

        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "select '' Code, '' Description "
        '------------------------------------------------------------------------------------------------

        sqlCmd.CommandText = strSQL
        sqlCmd.Parameters.Clear()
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
    End If
    Return dtsThis

  End Function

#End Region

#Region "Public Functions (Department)"

  Public Shared Sub InsertUpdateDepartment(ByVal rObjRCS As RCS, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section inserts/updates server record.                                  ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""
    'Dim sqlReader As SqlDataReader

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rObjRCS.System_Code, rStrConnString, rObjMessage)
    rObjRCS.System_Description = objSystemAccess.System_Description
    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction()

    Try
      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL

      '--- Insert / Update
      If rObjRCS.Action = "INSERT" Then

        strSQL = ""
        strSQL = strSQL & "INSERT INTO tblDepartment ( "
        strSQL = strSQL & "  ncharDepartmentName,"
        strSQL = strSQL & "  nvarcharDepartmentDescription, "
        strSQL = strSQL & "  bitStatus, "
        strSQL = strSQL & "  nvarcharLastUserName, "
        strSQL = strSQL & "  intLastUserID, "
        strSQL = strSQL & "  smalldatetimeTimeStamp "
        strSQL = strSQL & "  ) "
        strSQL = strSQL & "Values ( "

        strSQL = strSQL & "  @department_name, "
        strSQL = strSQL & "  @department_description, "
        strSQL = strSQL & "  @status, "
        strSQL = strSQL & "  @last_user_name, "
        strSQL = strSQL & "  @last_user_id, "
        strSQL = strSQL & "  getdate() "
        strSQL = strSQL & ") "
        '------------------------------------------------------------------------------------------------
      Else 'UPDATE
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "Update tblDepartment"
        strSQL = strSQL & "Set      ncharDepartmentName             = @department_name, "
        strSQL = strSQL & "         nvarcharDepartmentDescription   = @department_description, "
        strSQL = strSQL & "         bitStatus                       = @status, "
        strSQL = strSQL & "         nvarcharLastUserName            = @last_user_name, "
        strSQL = strSQL & "         intLastUserID                   = @last_user_id, "
        strSQL = strSQL & "         smalldatetimeTimeStamp          = getdate() "
        strSQL = strSQL & "Where  intDepartmentID                         = @department_id "
        '------------------------------------------------------------------------------------------------
      End If

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@department_name", rObjRCS.Department_Desc)
      sqlCmd.Parameters.AddWithValue("@department_description", rObjRCS.Department_Desc)
      sqlCmd.Parameters.AddWithValue("@department_id", IIf(rObjRCS.Department_ID = 0, DBNull.Value, rObjRCS.Department_ID))

      sqlCmd.Parameters.AddWithValue("@status", rObjRCS.Status_User)

      sqlCmd.Parameters.AddWithValue("@last_user_name", rObjRCS.LastUpdated_ByName)
      sqlCmd.Parameters.AddWithValue("@last_user_id", rObjRCS.LastUpdated_By)

      sqlCmd.ExecuteNonQuery()

      trnSQL.Commit()

    Catch ex As SqlException
      trnSQL.Rollback()
      If (ex.Number = 2627 Or ex.Number = 2601) Then
        rObjMessage.MsgCode = "DuplicationRecordDepartment"
        rObjMessage.MsgType = "W"
      Else
        rObjMessage.MsgCode = "InsertingUpdatingDepartment"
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


  Public Shared Function GetDepartmentList(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject) As DataSet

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
      strSQL = strSQL & "Select intDepartmentID as Code, ncharDepartmentName as Description "
      strSQL = strSQL & "From   tblDepartment "
      strSQL = strSQL & "Where  bitStatus = 1 "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL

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

  

  Public Shared Function GetDepartments(ByVal rStrSystemCode As String, ByVal rStrDepartmentName As String, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of RCS)

    '-----------------------------------------------------------------------------------------
    '---  1. This section bind user group records.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim objRCS As RCS
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim lstRCS As List(Of RCS) = New List(Of RCS)
    Dim strSQL As String = ""
    Dim i As Integer = 0
    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rStrConnString, rObjMessage)

    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Select * "
      strSQL = strSQL & "From   tblDepartment as a "
      strSQL = strSQL & "Where  (LTRIM(RTRIM(a.ncharDepartmentName)) like @department_name or @department_name is null) "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@department_name", IIf(rStrDepartmentName = "", DBNull.Value, rStrDepartmentName))
      'sqlCmd.Parameters.AddWithValue("@department_name", IIf(rStrDepartmentName = "", DBNull.Value, rStrDepartmentName))
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objRCS = New RCS()
        objRCS.System_Code = rStrSystemCode
        objRCS.System_Description = objSystemAccess.System_Description
        objRCS.System_CompanyName = objSystemAccess.System_CompanyName
        objRCS.Department_ID = sqlReader.GetInt32(sqlReader.GetOrdinal("intDepartmentID"))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ncharDepartmentName")).Equals(DBNull.Value)) Then
          objRCS.Department_Desc = sqlReader.GetString(sqlReader.GetOrdinal("ncharDepartmentName"))
        End If

        lstRCS.Add(objRCS)
      End While
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingUserDepartments"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return lstRCS

  End Function
#End Region

#Region "Public Functions (Company)"

  Public Shared Function GetCompanyList(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject) As DataSet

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
      strSQL = strSQL & "Select intCompanyID as Code, ncharCompanyName as Description "
      strSQL = strSQL & "From   tblCompany "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL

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

  Public Shared Function GetCompanys(ByVal rStrSystemCode As String, ByVal rStrCompanyName As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of RCS) 'ok

    '-----------------------------------------------------------------------------------------
    '---  1. This section bind user group records.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim objRCS As RCS
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim lstRCS As List(Of RCS) = New List(Of RCS)
    Dim strSQL As String = ""
    Dim i As Integer = 0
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
      strSQL = strSQL & "From   tblCompany as a "
      strSQL = strSQL & "Where  (LTRIM(RTRIM(a.ncharCompanyName)) like @company_name or @company_name is null) "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_name", IIf(rStrCompanyName = "", DBNull.Value, "%" & rStrCompanyName & "%"))
      'sqlCmd.Parameters.AddWithValue("@company_name", IIf(rStrCompanyName = "", DBNull.Value, rStrCompanyName))
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objRCS = New RCS()
        objRCS.System_Code = rStrSystemCode
        objRCS.System_Description = objSystemAccess.System_Description
        objRCS.System_CompanyName = objSystemAccess.System_CompanyName
        objRCS.Company_ID = sqlReader.GetInt32(sqlReader.GetOrdinal("intCompanyID"))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ncharCompanyName")).Equals(DBNull.Value)) Then
          objRCS.Company_Desc = sqlReader.GetString(sqlReader.GetOrdinal("ncharCompanyName"))
        End If

        lstRCS.Add(objRCS)
      End While
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingUserCompanys"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return lstRCS

  End Function

#End Region

#Region "Public Functions (Role)"

  Public Shared Function GetRoleList(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject) As DataSet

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
      strSQL = strSQL & "Select intRoleID as Code, RTRIM(LTRIM(ncharRoleName)) as Description "
      strSQL = strSQL & "From   tblRole "
      strSQL = strSQL & "Where  bitStatus = 1 "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL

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

  Public Shared Function GetRoles(ByVal rStrSystemCode As String, ByVal rStrRoleName As String, ByVal rStrRoleDesc As String, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of RCS) 'ok

    '-----------------------------------------------------------------------------------------
    '---  1. This section bind user group records.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim objRCS As RCS
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim lstRCS As List(Of RCS) = New List(Of RCS)
    Dim strSQL As String = ""
    Dim i As Integer = 0
    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rStrConnString, rObjMessage)

    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Select * "
      strSQL = strSQL & "From   tblRole as a "
      strSQL = strSQL & "Where  (a.ncharRoleName like @role_name or @role_name is null) and "
      strSQL = strSQL & "       (a.nvarcharDescription like @role_desc or @role_desc is null) and "
      strSQL = strSQL & "       a.bitStatus = 1 "
      strSQL = strSQL & "Order  By " & RCSDB.GetRoleTableSortBy(rStrSort) & " "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@role_name", IIf(rStrRoleName = "", DBNull.Value, "%" & rStrRoleName & "%"))
      sqlCmd.Parameters.AddWithValue("@role_desc", IIf(rStrRoleDesc = "", DBNull.Value, "%" & rStrRoleDesc & "%"))
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objRCS = New RCS()
        objRCS.System_Code = rStrSystemCode
        objRCS.System_Description = objSystemAccess.System_Description
        objRCS.System_CompanyName = objSystemAccess.System_CompanyName
        objRCS.Role_ID = sqlReader.GetInt32(sqlReader.GetOrdinal("intRoleID"))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ncharRoleName")).Equals(DBNull.Value)) Then
          objRCS.Role_Name = sqlReader.GetString(sqlReader.GetOrdinal("ncharRoleName"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("nvarcharDescription")).Equals(DBNull.Value)) Then
          objRCS.Role_Desc = sqlReader.GetString(sqlReader.GetOrdinal("nvarcharDescription"))
        End If
        lstRCS.Add(objRCS)
      End While
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingUserRoles"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return lstRCS

  End Function

  Public Shared Function GetRole(ByVal rStrSystemCode As String, ByVal rIntRoleID As Integer, ByRef rObjMessage As MessageObject) As RCS

    '-----------------------------------------------------------------------------------------
    '---  1. This section bind user group record.                                         ---
    '-----------------------------------------------------------------------------------------

    Dim objRCS As RCS = New RCS()
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim strSQL As String = ""
    Dim i As Integer = 0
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
      strSQL = strSQL & "From   tblRole "
      strSQL = strSQL & "Where  (intRoleID = @role_id ) "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@role_id", rIntRoleID)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objRCS = New RCS()
        objRCS.System_Code = rStrSystemCode
        objRCS.System_Description = objSystemAccess.System_Description
        objRCS.System_CompanyName = objSystemAccess.System_CompanyName
        objRCS.Role_ID = sqlReader.GetInt32(sqlReader.GetOrdinal("intRoleID"))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("bitStatus")).Equals(DBNull.Value)) Then
          objRCS.Status_User = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitStatus"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ncharRoleName")).Equals(DBNull.Value)) Then
          objRCS.Role_Name = sqlReader.GetString(sqlReader.GetOrdinal("ncharRoleName")).Trim
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("nvarcharDescription")).Equals(DBNull.Value)) Then
          objRCS.Role_Desc = sqlReader.GetString(sqlReader.GetOrdinal("nvarcharDescription"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("bitAnnView")).Equals(DBNull.Value)) Then
          objRCS.Role_Announcement_View = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitAnnView"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("bitAnnAdd")).Equals(DBNull.Value)) Then
          objRCS.Role_Announcement_Add = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitAnnAdd"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("bitAnnEdit")).Equals(DBNull.Value)) Then
          objRCS.Role_Announcement_Edit = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitAnnEdit"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("bitAnnDelete")).Equals(DBNull.Value)) Then
          objRCS.Role_Announcement_Delete = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitAnnDelete"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("bitCVView")).Equals(DBNull.Value)) Then
          objRCS.Role_CashVoucher_View = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitCVView"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("bitCVAdd")).Equals(DBNull.Value)) Then
          objRCS.Role_CashVoucher_Add = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitCVAdd"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("bitCVEdit")).Equals(DBNull.Value)) Then
          objRCS.Role_CashVoucher_Edit = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitCVEdit"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("bitCVDelete")).Equals(DBNull.Value)) Then
          objRCS.Role_CashVoucher_Delete = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitCVDelete"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("bitTView")).Equals(DBNull.Value)) Then
          objRCS.Role_Transactions_View = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitTView"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("bitTAdd")).Equals(DBNull.Value)) Then
          objRCS.Role_Transactions_Add = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitTAdd"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("bitTEdit")).Equals(DBNull.Value)) Then
          objRCS.Role_Transactions_Edit = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitTEdit"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("bitTDelete")).Equals(DBNull.Value)) Then
          objRCS.Role_Transactions_Delete = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitTDelete"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("bitRView")).Equals(DBNull.Value)) Then
          objRCS.Role_Reports_View = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitRView"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("bitRAdd")).Equals(DBNull.Value)) Then
          objRCS.Role_Reports_Add = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitRAdd"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("bitREdit")).Equals(DBNull.Value)) Then
          objRCS.Role_Reports_Edit = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitREdit"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("bitRDelete")).Equals(DBNull.Value)) Then
          objRCS.Role_Reports_Delete = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitRDelete"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("bitAView")).Equals(DBNull.Value)) Then
          objRCS.Role_Administration_View = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitAView"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("bitAAdd")).Equals(DBNull.Value)) Then
          objRCS.Role_Administration_Add = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitAAdd"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("bitAEdit")).Equals(DBNull.Value)) Then
          objRCS.Role_Administration_Edit = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitAEdit"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("bitADelete")).Equals(DBNull.Value)) Then
          objRCS.Role_Administration_Delete = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitADelete"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("bitGlobalView")).Equals(DBNull.Value)) Then
          objRCS.Role_Global_View = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitGlobalView"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("bitUserRole")).Equals(DBNull.Value)) Then
          objRCS.Role_User = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitUserRole"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("bitDepartmentHeadRole")).Equals(DBNull.Value)) Then
          objRCS.Role_Department_Head = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitDepartmentHeadRole"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("bitAccountantRole")).Equals(DBNull.Value)) Then
          objRCS.Role_Accountant = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitAccountantRole"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("bitManagementRole")).Equals(DBNull.Value)) Then
          objRCS.Role_Management = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitManagementRole"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("bitAdminAccPanel")).Equals(DBNull.Value)) Then
          objRCS.Role_Custodian_Panel = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitAdminAccPanel"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("bitAdminHRPanel")).Equals(DBNull.Value)) Then
          objRCS.Role_HR_Panel = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitAdminHRPanel"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("bitAdminPanel")).Equals(DBNull.Value)) Then
          objRCS.Role_Admin_Panel = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitAdminPanel"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("bitAdminGeneral")).Equals(DBNull.Value)) Then
          objRCS.Role_Admin_General_Panel = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitAdminGeneral"))
        End If
      End While
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingUserRole"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return objRCS

  End Function

  Public Shared Sub InsertUpdateRole(ByVal rObjRCS As RCS, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section inserts/updates server record.                                  ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""
    Dim sqlReader As SqlDataReader

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rObjRCS.System_Code, rObjMessage)
    rObjRCS.System_Description = objSystemAccess.System_Description
    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction()

    Try
      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL


      '--- Insert / Update

      If (rObjRCS.Action = "INSERT") Then 'INSERT
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "INSERT INTO tblRole("
        strSQL = strSQL & "  ncharRoleName, "
        strSQL = strSQL & "  nvarcharDescription, "
        strSQL = strSQL & "  bitStatus, "
        strSQL = strSQL & "  bitCVView, "
        strSQL = strSQL & "  bitCVADD, "
        strSQL = strSQL & "  bitCVEdit, "
        strSQL = strSQL & "  bitCVDelete, "
        strSQL = strSQL & "  bitTView, "
        strSQL = strSQL & "  bitTAdd, "
        strSQL = strSQL & "  bitTEdit, "
        strSQL = strSQL & "  bitTDelete, "
        strSQL = strSQL & "  bitRView, "
        strSQL = strSQL & "  bitRAdd, "
        strSQL = strSQL & "  bitREdit, "
        strSQL = strSQL & "  bitRDelete, "
        strSQL = strSQL & "  bitGlobalView, "
        strSQL = strSQL & "  bitAccountantRole, "
        strSQL = strSQL & "  bitManagementRole, "
        strSQL = strSQL & "  bitDepartmentHeadRole, "
        strSQL = strSQL & "  bitUserRole, "
        strSQL = strSQL & "  bitAnnView, "
        strSQL = strSQL & "  bitAnnAdd, "
        strSQL = strSQL & "  bitAnnEdit, "
        strSQL = strSQL & "  bitAnnDelete, "
        strSQL = strSQL & "  bitAView, "
        strSQL = strSQL & "  bitAAdd, "
        strSQL = strSQL & "  bitAEdit, "
        strSQL = strSQL & "  bitADelete, "
        strSQL = strSQL & "  nvarcharLastUserName, "
        strSQL = strSQL & "  intLastUserID, "
        strSQL = strSQL & "  smalldatetimeTimeStamp, "
        strSQL = strSQL & "  bitAdminAccPanel, "
        strSQL = strSQL & "  bitAdminHRPanel, "
        strSQL = strSQL & "  bitAdminPanel, "
        strSQL = strSQL & "  bitAdminGeneral "
        strSQL = strSQL & ") "
        strSQL = strSQL & "VALUES ("
        strSQL = strSQL & "  @ncharRoleName, "
        strSQL = strSQL & "  @nvarcharDescription, "
        strSQL = strSQL & "  @bitStatus, "
        strSQL = strSQL & "  @bitCVView, "
        strSQL = strSQL & "  @bitCVADD, "
        strSQL = strSQL & "  @bitCVEdit, "
        strSQL = strSQL & "  @bitCVDelete, "
        strSQL = strSQL & "  @bitTView, "
        strSQL = strSQL & "  @bitTAdd, "
        strSQL = strSQL & "  @bitTEdit, "
        strSQL = strSQL & "  @bitTDelete, "
        strSQL = strSQL & "  @bitRView, "
        strSQL = strSQL & "  @bitRAdd, "
        strSQL = strSQL & "  @bitREdit, "
        strSQL = strSQL & "  @bitRDelete, "
        strSQL = strSQL & "  @bitGlobalView, "
        strSQL = strSQL & "  @bitAccountantRole, "
        strSQL = strSQL & "  @bitManagementRole, "
        strSQL = strSQL & "  @bitDepartmentHeadRole, "
        strSQL = strSQL & "  @bitUserRole, "
        strSQL = strSQL & "  @bitAnnView, "
        strSQL = strSQL & "  @bitAnnAdd, "
        strSQL = strSQL & "  @bitAnnEdit, "
        strSQL = strSQL & "  @bitAnnDelete, "
        strSQL = strSQL & "  @bitAView, "
        strSQL = strSQL & "  @bitAAdd, "
        strSQL = strSQL & "  @bitAEdit, "
        strSQL = strSQL & "  @bitADelete, "
        strSQL = strSQL & "  @nvarcharLastUserName, "
        strSQL = strSQL & "  @intLastUserID, "
        strSQL = strSQL & "  Getdate(), "
        strSQL = strSQL & "  @bitAdminAccPanel, "
        strSQL = strSQL & "  @bitAdminHRPanel,"
        strSQL = strSQL & "  @bitAdminPanel,"
        strSQL = strSQL & "  @bitAdminGeneral"
        strSQL = strSQL & ")"

        sqlCmd.CommandText = strSQL

        '------------------------------------------------------------------------------------------------

      Else 'UPDATE
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "UPDATE tblRole "
        strSQL = strSQL & "SET    ncharRoleName           = @ncharRoleName, "
        strSQL = strSQL & "       nvarcharDescription     = @nvarcharDescription, "
        strSQL = strSQL & "       bitStatus               = @bitStatus, "
        strSQL = strSQL & "       bitCVView               = @bitCVView, "
        strSQL = strSQL & "       bitCVAdd                = @bitCVAdd, "
        strSQL = strSQL & "       bitCVEdit               = @bitCVEdit, "
        strSQL = strSQL & "       bitCVDelete             = @bitCVDelete, "
        strSQL = strSQL & "       bitTView                = @bitTView, "
        strSQL = strSQL & "       bitTAdd                 = @bitTAdd, "
        strSQL = strSQL & "       bitTEdit                = @bitTEdit, "
        strSQL = strSQL & "       bitTDelete              = @bitTDelete, "
        strSQL = strSQL & "       bitRView                = @bitRView, "
        strSQL = strSQL & "       bitRAdd                 = @bitRAdd, "
        strSQL = strSQL & "       bitREdit                = @bitREdit, "
        strSQL = strSQL & "       bitRDelete              = @bitRDelete, "
        strSQL = strSQL & "       bitAnnView              = @bitAnnView, "
        strSQL = strSQL & "       bitAnnAdd               = @bitAnnAdd, "
        strSQL = strSQL & "       bitAnnEdit              = @bitAnnEdit, "
        strSQL = strSQL & "       bitAnnDelete            = @bitAnnDelete, "
        strSQL = strSQL & "       bitAView                = @bitAView, "
        strSQL = strSQL & "       bitAAdd                 = @bitAAdd, "
        strSQL = strSQL & "       bitAEdit                = @bitAEdit, "
        strSQL = strSQL & "       bitADelete              = @bitADelete, "
        strSQL = strSQL & "       bitGlobalView           = @bitGlobalView, "
        strSQL = strSQL & "       bitAccountantRole       = @bitAccountantRole, "
        strSQL = strSQL & "       bitManagementRole       = @bitManagementRole, "
        strSQL = strSQL & "       bitDepartmentHeadRole   = @bitDepartmentHeadRole, "
        strSQL = strSQL & "       bitUserRole             = @bitUserRole, "
        strSQL = strSQL & "       bitAdminAccPanel        = @bitAdminAccPanel, "
        strSQL = strSQL & "       bitAdminGeneral         = @bitAdminGeneral, "
        strSQL = strSQL & "       bitAdminPanel           = @bitAdminPanel, "
        strSQL = strSQL & "       bitAdminHRPanel         = @bitAdminHRPanel, "
        strSQL = strSQL & "       nvarcharLastUserName    = @nvarcharLastUserName, "
        strSQL = strSQL & "       intLastUserID           = @intLastUserID, "
        strSQL = strSQL & "       smalldatetimeTimeStamp  = GetDate() "
        strSQL = strSQL & "WHERE  intRoleID               = @intRoleID "

        sqlCmd.CommandText = strSQL
        '------------------------------------------------------------------------------------------------
      End If

      sqlCmd.Parameters.Clear()


      sqlCmd.Parameters.AddWithValue("@ncharRoleName", rObjRCS.Role_Name)
      If Trim(rObjRCS.Role_Desc).Length <= 0 Then
        sqlCmd.Parameters.AddWithValue("@nvarcharDescription", DBNull.Value)
      Else
        sqlCmd.Parameters.AddWithValue("@nvarcharDescription", rObjRCS.Role_Desc)
      End If
      sqlCmd.Parameters.AddWithValue("@bitStatus", rObjRCS.Status_User)
      ' Cash voucher excess limit
      sqlCmd.Parameters.AddWithValue("@bitCVView", rObjRCS.Role_CashVoucher_View)
      sqlCmd.Parameters.AddWithValue("@bitCVAdd", rObjRCS.Role_CashVoucher_Add)
      sqlCmd.Parameters.AddWithValue("@bitCVEdit", rObjRCS.Role_CashVoucher_Edit)
      sqlCmd.Parameters.AddWithValue("@bitCVDelete", rObjRCS.Role_CashVoucher_Delete)
      ' Transaction excess limit
      sqlCmd.Parameters.AddWithValue("@bitTView", rObjRCS.Role_Transactions_View)
      sqlCmd.Parameters.AddWithValue("@bitTAdd", rObjRCS.Role_Transactions_Add)
      sqlCmd.Parameters.AddWithValue("@bitTEdit", rObjRCS.Role_Transactions_Edit)
      sqlCmd.Parameters.AddWithValue("@bitTDelete", rObjRCS.Role_Transactions_Delete)
      ' Report Excess limit
      sqlCmd.Parameters.AddWithValue("@bitRView", rObjRCS.Role_Reports_View)
      sqlCmd.Parameters.AddWithValue("@bitRAdd", rObjRCS.Role_Reports_Add)
      sqlCmd.Parameters.AddWithValue("@bitREdit", rObjRCS.Role_Reports_Edit)
      sqlCmd.Parameters.AddWithValue("@bitRDelete", rObjRCS.Role_Reports_Delete)

      'Announcement excess limit
      sqlCmd.Parameters.AddWithValue("@bitAnnView", rObjRCS.Role_Announcement_View)
      sqlCmd.Parameters.AddWithValue("@bitAnnAdd", rObjRCS.Role_Announcement_Add)
      sqlCmd.Parameters.AddWithValue("@bitAnnEdit", rObjRCS.Role_Announcement_Edit)
      sqlCmd.Parameters.AddWithValue("@bitAnnDelete", rObjRCS.Role_Announcement_Delete)
      'Administration excess limit
      sqlCmd.Parameters.AddWithValue("@bitAView", rObjRCS.Role_Administration_View)
      sqlCmd.Parameters.AddWithValue("@bitAAdd", rObjRCS.Role_Administration_Add)
      sqlCmd.Parameters.AddWithValue("@bitAEdit", rObjRCS.Role_Administration_Edit)
      sqlCmd.Parameters.AddWithValue("@bitADelete", rObjRCS.Role_Administration_Delete)

      sqlCmd.Parameters.AddWithValue("@intRoleID", rObjRCS.Role_ID)
      ' 
      sqlCmd.Parameters.AddWithValue("@bitGlobalView", rObjRCS.Role_Global_View)
      sqlCmd.Parameters.AddWithValue("@bitAccountantRole", rObjRCS.Role_Accountant)
      sqlCmd.Parameters.AddWithValue("@bitManagementRole", rObjRCS.Role_Management)
      sqlCmd.Parameters.AddWithValue("@bitDepartmentHeadRole", rObjRCS.Role_Department_Head)
      sqlCmd.Parameters.AddWithValue("@bitUserRole", rObjRCS.Role_User)

      'Limitation group for administration excess
      sqlCmd.Parameters.AddWithValue("@bitAdminAccPanel", rObjRCS.Role_Custodian_Panel)
      sqlCmd.Parameters.AddWithValue("@bitAdminGeneral", rObjRCS.Role_Admin_General_Panel)
      sqlCmd.Parameters.AddWithValue("@bitAdminPanel", rObjRCS.Role_Admin_Panel)
      sqlCmd.Parameters.AddWithValue("@bitAdminHRPanel", rObjRCS.Role_HR_Panel)
      ' Audit purpose
      sqlCmd.Parameters.AddWithValue("nvarcharLastUserName", rObjRCS.LastUpdated_ByName)
      sqlCmd.Parameters.AddWithValue("intLastUserID", rObjRCS.LastUpdated_By)

      sqlCmd.ExecuteNonQuery()
      If (rObjRCS.Action = "INSERT") Then
        strSQL = ""
        strSQL = " Select coalesce(MAX(intRoleID), 0) as intRoleID FROM tblRole"
        sqlCmd.CommandText = strSQL
        sqlCmd.Parameters.Clear()
        sqlReader = sqlCmd.ExecuteReader()
        If sqlReader.Read = True Then
          rObjRCS.Role_ID = sqlReader.GetInt32(sqlReader.GetOrdinal("intRoleID"))
        End If
        sqlReader.Close()
      End If


      trnSQL.Commit()

    Catch ex As SqlException
      trnSQL.Rollback()
      If (ex.Number = 2627 Or ex.Number = 2601) Then
        rObjMessage.MsgCode = "DuplicationRecordUserGroup"
        rObjMessage.MsgType = "W"
      Else
        rObjMessage.MsgCode = "InsertingUpdatingUserGroup"
        rObjMessage.MsgType = "E"
      End If
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      trnSQL.Dispose()
      conSQL.Close()
      conSQL.Dispose()
    End Try
    rObjMessage.ReturnKey = rObjRCS.Role_ID
  End Sub

  Public Shared Sub DeleteRole(ByVal rObjRCS As RCS, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section inserts/updates server record.                                  ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rObjRCS.System_Code, rObjMessage)
    rObjRCS.System_Description = objSystemAccess.System_Description
    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction()

    Try
      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL



      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "UPDATE tblRole "
      strSQL = strSQL & "SET    bitStatus               = @bitStatus, "
      strSQL = strSQL & "       nvarcharLastUserName    = @nvarcharLastUserName, "
      strSQL = strSQL & "       intLastUserID           = @intLastUserID, "
      strSQL = strSQL & "       smalldatetimeTimeStamp  = GetDate() "
      strSQL = strSQL & "WHERE  intRoleID               = @intRoleID "

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()


      sqlCmd.Parameters.AddWithValue("@bitStatus", rObjRCS.Status_User)
      sqlCmd.Parameters.AddWithValue("@intRoleID", rObjRCS.Role_ID)
      sqlCmd.Parameters.AddWithValue("@nvarcharLastUserName", rObjRCS.LastUpdated_ByName)
      sqlCmd.Parameters.AddWithValue("@intLastUserID", rObjRCS.LastUpdated_By)

      sqlCmd.ExecuteNonQuery()
      trnSQL.Commit()

    Catch ex As SqlException
      trnSQL.Rollback()
      rObjMessage.MsgCode = "DeletingRole"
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

End Class
