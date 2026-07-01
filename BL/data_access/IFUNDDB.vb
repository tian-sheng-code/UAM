Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Web

Public Class IFUNDDB
#Region "Private Functions"

  Private Shared Function GetUserTableSortBy(ByVal rStrSort As String) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section sets sorting setting for Server List.                             ---
    '-----------------------------------------------------------------------------------------

    Select Case LCase(rStrSort)
      Case "user_id"
        Return "a.UserID"
      Case "user_id desc"
        Return "a.UserID DESC"
      Case "user_name"
        Return "a.FullName"
      Case "user_name desc"
        Return "a.FullName DESC"
      Case "email"
        Return "a.EmailAdd"
      Case "email desc"
        Return "a.EmailAdd DESC"
      Case "status"
        Return "a.Status"
      Case "status desc"
        Return "a.Status DESC"
      Case Else
        Return "a.FullName"
    End Select

  End Function

#End Region

#Region "Public Functions"

    Public Shared Function GetUsers(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByVal rStrUserName As String, ByVal rStrEmail As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String, Optional objSystemAccess As SystemAccess = Nothing) As List(Of IFUND) 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. This section bind users records.                                            ---
        '-----------------------------------------------------------------------------------------

        Dim objIFUND As IFUND

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim lstIFUND As List(Of IFUND) = New List(Of IFUND)
        Dim strSQL As String = ""
        Dim i As Integer = 0
        Dim lstEmployeeMaster As List(Of Employee) = New List(Of Employee)
        If GeneralManager.GetFilterData = 1 Then
            lstEmployeeMaster = EmployeeManager.GetEmployees("", "", "", "", "", "", "", "", "", "", rObjMessage, "")
        End If

        If (objSystemAccess Is Nothing) Then
            objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)
        End If


        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select * "
            strSQL = strSQL & "From   tblUser" & rStrSourceTableType & " as a "
            strSQL = strSQL & "Where  (a.UserID = @user_id or @user_id is null) and "
            strSQL = strSQL & "       (a.FullName like @user_name or @user_name is null) and "
            strSQL = strSQL & "       (a.EmailAdd like @email or @email is null) and "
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
            strSQL = strSQL & "Order  By " & IFUNDDB.GetUserTableSortBy(rStrSort) & " "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@user_id", IIf(rStrUserID = "", DBNull.Value, rStrUserID))
            sqlCmd.Parameters.AddWithValue("@user_name", IIf(rStrUserName = "", DBNull.Value, "%" & rStrUserName & "%"))
            sqlCmd.Parameters.AddWithValue("@email", IIf(rStrEmail = "", DBNull.Value, "%" & rStrEmail & "%"))
            sqlCmd.Parameters.AddWithValue("@status", IIf(rStrStatus = "", DBNull.Value, rStrStatus))
            If lstEmployeeMaster.Count > 0 And GeneralManager.GetFilterData = 1 Then
                For i = 0 To lstEmployeeMaster.Count - 1
                    sqlCmd.Parameters.AddWithValue("@emp_id" & i.ToString, lstEmployeeMaster(i).Employee_ID)
                Next
            End If
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objIFUND = New IFUND()
                objIFUND.System_Code = rStrSystemCode
                objIFUND.System_Description = objSystemAccess.System_Description
                objIFUND.System_CompanyName = objSystemAccess.System_CompanyName
                objIFUND.User_ID = sqlReader.GetString(sqlReader.GetOrdinal("UserID")).Trim
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("FullName")).Equals(DBNull.Value)) Then
                    objIFUND.User_Name = sqlReader.GetString(sqlReader.GetOrdinal("FullName"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("EmailAdd")).Equals(DBNull.Value)) Then
                    objIFUND.Email = sqlReader.GetString(sqlReader.GetOrdinal("EmailAdd"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Emp_ID")).Equals(DBNull.Value)) Then
                    objIFUND.Employee_ID = sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Status")).Equals(DBNull.Value)) Then
                    objIFUND.Status_User = sqlReader.GetString(sqlReader.GetOrdinal("Status")).Trim
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("AdminCheck")).Equals(DBNull.Value)) Then
                    objIFUND.Admin_Check = sqlReader.GetBoolean(sqlReader.GetOrdinal("AdminCheck"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("LimitedAdmin")).Equals(DBNull.Value)) Then
                    objIFUND.Limited_Admin = sqlReader.GetBoolean(sqlReader.GetOrdinal("LimitedAdmin"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("UserRole")).Equals(DBNull.Value)) Then
                    objIFUND.User_Role = sqlReader.GetInt32(sqlReader.GetOrdinal("UserRole"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("OnlineCheck")).Equals(DBNull.Value)) Then
                    objIFUND.Online_Check = sqlReader.GetBoolean(sqlReader.GetOrdinal("OnlineCheck"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("FDCheck")).Equals(DBNull.Value)) Then
                    objIFUND.FD_Check = sqlReader.GetBoolean(sqlReader.GetOrdinal("FDCheck"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ContractCheck")).Equals(DBNull.Value)) Then
                    objIFUND.Contract_Check = sqlReader.GetBoolean(sqlReader.GetOrdinal("ContractCheck"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ContractAdminCheck")).Equals(DBNull.Value)) Then
                    objIFUND.ContractAdmin_Check = sqlReader.GetBoolean(sqlReader.GetOrdinal("ContractAdminCheck"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("CreateBy")).Equals(DBNull.Value)) Then
                    objIFUND.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("CreateBy"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("CreateDate")).Equals(DBNull.Value)) Then
                    objIFUND.Creation_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("CreateDate")), GeneralManager.GetDateTimeFullFormatConfig)
                End If
                If rStrSourceTableType = GeneralManager.GetTemporaryTable Then
                    If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Effective_Date")).Equals(DBNull.Value)) Then
                        objIFUND.Effective_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
                        objIFUND.Effective_Time = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetTimeEntryFormatConfig)
                    End If
                End If
                lstIFUND.Add(objIFUND)
            End While
            sqlReader.Close()

            If rStrSourceTableType = GeneralManager.GetTemporaryTable() Then
                'Dim objApproval As Approval
                For i = 0 To lstIFUND.Count - 1
                    objIFUND = lstIFUND(i)
                    'objApproval = ApprovalManager.GetApprovalStatus(rStrSystemCode, objIFUND.User_ID, rObjMessage)
                    'objIFUND.Approval_Status = objApproval.Status
                    'objIFUND.Approval_Status_Desc = objApproval.Status_Desc
                    'objIFUND.Approver1_Remark = ""
                    'If objApproval.Approver1_Remark <> "" Then
                    '  objIFUND.Approver1_Remark = objIFUND.Approver1_Remark & objApproval.Approver1_ByName & ": " & objApproval.Approver1_Remark & "<br />"
                    'End If
                    'If objApproval.Approver2_Remark <> "" Then
                    '  objIFUND.Approver1_Remark = objIFUND.Approver1_Remark & objApproval.Approver2_ByName & ": " & objApproval.Approver2_Remark & "<br />"
                    'End If
                    objIFUND.Source_Table_Type = GeneralManager.GetTemporaryTable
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

        Return lstIFUND

    End Function

    Public Shared Function GetUser(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject) As IFUND 'ok

    '-----------------------------------------------------------------------------------------
    '---  1. This section bind User records.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim objIFUND As IFUND = New IFUND()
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
            strSQL = strSQL & "Select u.*, "
            strSQL = strSQL & " ISNULL((SELECT STUFF("
            strSQL = strSQL & "( SELECT  ',' +  cast(r.RoleID as varchar)"
            strSQL = strSQL & " From tblRole As r"
            strSQL = strSQL & " Where r.roleType = 2"
            strSQL = strSQL & " And "
            strSQL = strSQL & "("
            strSQL = strSQL & " r.FieldName = (CASE WHEN u.AdminCheck = 1 THEN 'AdminCheck' ELSE '' END)"
            strSQL = strSQL & " Or r.FieldName = (CASE WHEN u.LimitedAdmin = 1 THEN 'LimitedAdmin' ELSE '' END)"
            strSQL = strSQL & " Or r.FieldName = (CASE WHEN u.FDCheck = 1 THEN 'FDCheck' ELSE '' END)"
            strSQL = strSQL & " Or r.FieldName = (CASE WHEN u.ContractCheck = 1 THEN 'ContractCheck' ELSE '' END)"
            strSQL = strSQL & " Or r.FieldName = (CASE WHEN u.ContractAdminCheck = 1 THEN 'ContractAdminCheck' ELSE '' END)"
            strSQL = strSQL & " )"
            strSQL = strSQL & " For Xml PATH ('')"
            strSQL = strSQL & " ), 1, 1, '')),'')  AS Privilege"
            strSQL = strSQL & " From   tblUser" & rStrSourceTableType & " As u "
            strSQL = strSQL & " Where  (u.UserID = @user_id) "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@user_id", rStrUserID)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objIFUND = New IFUND()
        objIFUND.System_Code = rStrSystemCode
        objIFUND.System_Description = objSystemAccess.System_Description
        objIFUND.System_CompanyName = objSystemAccess.System_CompanyName
        objIFUND.User_ID = sqlReader.GetString(sqlReader.GetOrdinal("UserID")).Trim
        objIFUND.Password = sqlReader.GetString(sqlReader.GetOrdinal("Password")).Trim
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("FullName")).Equals(DBNull.Value)) Then
                    objIFUND.User_Name = sqlReader.GetString(sqlReader.GetOrdinal("FullName"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Privilege")).Equals(DBNull.Value)) Then
                    objIFUND.Privilege = sqlReader.GetString(sqlReader.GetOrdinal("Privilege"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("EmailAdd")).Equals(DBNull.Value)) Then
          objIFUND.Email = sqlReader.GetString(sqlReader.GetOrdinal("EmailAdd"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Emp_ID")).Equals(DBNull.Value)) Then
          objIFUND.Employee_ID = sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Status")).Equals(DBNull.Value)) Then
          objIFUND.Status_User = sqlReader.GetString(sqlReader.GetOrdinal("Status")).Trim
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("AdminCheck")).Equals(DBNull.Value)) Then
          objIFUND.Admin_Check = sqlReader.GetBoolean(sqlReader.GetOrdinal("AdminCheck"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("LimitedAdmin")).Equals(DBNull.Value)) Then
          objIFUND.Limited_Admin = sqlReader.GetBoolean(sqlReader.GetOrdinal("LimitedAdmin"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("UserRole")).Equals(DBNull.Value)) Then
          objIFUND.User_Role = sqlReader.GetInt32(sqlReader.GetOrdinal("UserRole"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("OnlineCheck")).Equals(DBNull.Value)) Then
          objIFUND.Online_Check = sqlReader.GetBoolean(sqlReader.GetOrdinal("OnlineCheck"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("FDCheck")).Equals(DBNull.Value)) Then
          objIFUND.FD_Check = sqlReader.GetBoolean(sqlReader.GetOrdinal("FDCheck"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ContractCheck")).Equals(DBNull.Value)) Then
          objIFUND.Contract_Check = sqlReader.GetBoolean(sqlReader.GetOrdinal("ContractCheck"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ContractAdminCheck")).Equals(DBNull.Value)) Then
          objIFUND.ContractAdmin_Check = sqlReader.GetBoolean(sqlReader.GetOrdinal("ContractAdminCheck"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("CreateBy")).Equals(DBNull.Value)) Then
          objIFUND.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("CreateBy"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("CreateDate")).Equals(DBNull.Value)) Then
          objIFUND.Creation_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("CreateDate")), GeneralManager.GetDateTimeFullFormatConfig)
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("LastUpBy")).Equals(DBNull.Value)) Then
          objIFUND.LastUpdated_By = sqlReader.GetString(sqlReader.GetOrdinal("LastUpBy")).Trim
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("LastUpDate")).Equals(DBNull.Value)) Then
          objIFUND.LastUpdated_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("LastUpDate")), GeneralManager.GetDateTimeFullFormatConfig)
        End If
        If rStrSourceTableType = GeneralManager.GetTemporaryTable Then
          If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Effective_Date")).Equals(DBNull.Value)) Then
            objIFUND.Effective_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
            objIFUND.Effective_Time = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetTimeEntryFormatConfig)
          End If
        End If
      End While
      sqlReader.Close()

      ApprovalManager.FillApprovalStatus(objIFUND, rStrSourceTableType, rObjMessage)

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingUser"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return objIFUND

  End Function

  Public Shared Sub InsertUpdateUser(ByVal rObjIFUND As IFUND, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section inserts/updates server record.                                  ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""


    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rObjIFUND.System_Code, rObjMessage)
    rObjIFUND.System_Description = objSystemAccess.System_Description
    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction()

    Try
      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL


      '--- Insert / Update

      If (rObjIFUND.Action = "INSERT") Then 'INSERT

        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "	INSERT INTO tblUser" & rObjIFUND.Source_Table_Type & " ( "
        strSQL = strSQL & "	  UserID, "
        strSQL = strSQL & "	  Password, "
        strSQL = strSQL & "	  EmailAdd, "
        strSQL = strSQL & "   Emp_ID, "
        strSQL = strSQL & "	  UserRole, "
        strSQL = strSQL & "	  FullName, "
        strSQL = strSQL & "	  AdminCheck, "
        strSQL = strSQL & "	  CreateBy, "
        strSQL = strSQL & "	  CreateDate, "
        strSQL = strSQL & "	  LastUpBy, "
        strSQL = strSQL & "	  LastUpDate, "
        strSQL = strSQL & "	  FDCheck, "
        strSQL = strSQL & "	  ContractCheck, "
        strSQL = strSQL & "	  ContractAdminCheck, "
        strSQL = strSQL & "	  Status, "
        If rObjIFUND.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          strSQL = strSQL & "   Effective_Date, "
        End If
        strSQL = strSQL & "	  LimitedAdmin) "
        strSQL = strSQL & " VALUES ("
        strSQL = strSQL & "	  @UserID, "
        strSQL = strSQL & "	  @Password, "
        strSQL = strSQL & "	  @EmailAdd, "
        strSQL = strSQL & "   @emp_id, "
        strSQL = strSQL & "	  @UserRole, "
        strSQL = strSQL & "	  @FullName, "
        strSQL = strSQL & "	  @AdminCheck, "
        strSQL = strSQL & "	  @CreateBy, "
        strSQL = strSQL & "	  @CreateDate, "
        strSQL = strSQL & "	  @LastUpBy, "
        strSQL = strSQL & "	  @LastUpDate, "
        strSQL = strSQL & "	  @FDCheck, "
        strSQL = strSQL & "	  @ContractCheck, "
        strSQL = strSQL & "	  @ContractAdminCheck, "
        strSQL = strSQL & "	  @Status, "
        If rObjIFUND.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          strSQL = strSQL & "   @Effective_Date,"
        End If
        strSQL = strSQL & "	  @LimitedAdmin)"
        sqlCmd.CommandText = strSQL

        '------------------------------------------------------------------------------------------------
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.AddWithValue("@UserID", rObjIFUND.User_ID)
        sqlCmd.Parameters.AddWithValue("@Password", rObjIFUND.Password)
        sqlCmd.Parameters.AddWithValue("@FullName", rObjIFUND.User_Name)
        sqlCmd.Parameters.AddWithValue("@EmailAdd", rObjIFUND.Email)
        sqlCmd.Parameters.AddWithValue("@emp_id", rObjIFUND.Employee_ID)
        sqlCmd.Parameters.AddWithValue("@UserRole", rObjIFUND.User_Role)
        sqlCmd.Parameters.AddWithValue("@AdminCheck", rObjIFUND.Admin_Check)
        sqlCmd.Parameters.AddWithValue("@CreateBy", rObjIFUND.Created_By)
        sqlCmd.Parameters.AddWithValue("@CreateDate", rObjIFUND.Creation_Date)
        sqlCmd.Parameters.AddWithValue("@LastUpBy", rObjIFUND.LastUpdated_By)
        sqlCmd.Parameters.AddWithValue("@LastUpDate", Date.Now)
        sqlCmd.Parameters.AddWithValue("@FDCheck", rObjIFUND.FD_Check)
        sqlCmd.Parameters.AddWithValue("@ContractCheck", rObjIFUND.Contract_Check)
        sqlCmd.Parameters.AddWithValue("@ContractAdminCheck", rObjIFUND.ContractAdmin_Check)
        sqlCmd.Parameters.AddWithValue("@Status", rObjIFUND.Status_User)
        sqlCmd.Parameters.AddWithValue("@LimitedAdmin", rObjIFUND.Limited_Admin)
        sqlCmd.Parameters.AddWithValue("@Effective_Date", IIf(rObjIFUND.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjIFUND.Effective_Date & " " & rObjIFUND.Effective_Time))

        sqlCmd.ExecuteNonQuery()


      Else 'UPDATE
        '------------------------------------------------------------------------------------------------
        strSQL = strSQL & "Update tblUser" & rObjIFUND.Source_Table_Type & " "
        strSQL = strSQL & "Set    EmailAdd      = @EmailAdd, "
        strSQL = strSQL & "       Emp_ID        = @emp_id, "
        strSQL = strSQL & "		    UserRole      = @UserRole, "
        strSQL = strSQL & "		    FullName      = @FullName, "
        strSQL = strSQL & "		    AdminCheck    = @AdminCheck, "
        strSQL = strSQL & "	      LastUpBy      = @LastUpBy, "
        strSQL = strSQL & "	      LastUpDate    = getdate(), "
        strSQL = strSQL & "	      FDCheck       = @FDCheck, "
        strSQL = strSQL & "	      ContractCheck = @ContractCheck, "
        strSQL = strSQL & "	      ContractAdminCheck = @ContractAdminCheck, "
        strSQL = strSQL & "	      Status        = @Status, "
        If rObjIFUND.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          strSQL = strSQL & "       Effective_Date  = @Effective_Date, "
        End If
        strSQL = strSQL & "	      LimitedAdmin  = @LimitedAdmin "
        strSQL = strSQL & "Where  UserID        = @UserID "
        sqlCmd.CommandText = strSQL
        '------------------------------------------------------------------------------------------------
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.AddWithValue("@UserID", rObjIFUND.User_ID)
        sqlCmd.Parameters.AddWithValue("@FullName", rObjIFUND.User_Name)
        sqlCmd.Parameters.AddWithValue("@EmailAdd", rObjIFUND.Email)
        sqlCmd.Parameters.AddWithValue("@emp_id", rObjIFUND.Employee_ID)
        sqlCmd.Parameters.AddWithValue("@UserRole", rObjIFUND.User_Role)
        sqlCmd.Parameters.AddWithValue("@AdminCheck", rObjIFUND.Admin_Check)
        sqlCmd.Parameters.AddWithValue("@LastUpBy", rObjIFUND.LastUpdated_By)
        sqlCmd.Parameters.AddWithValue("@FDCheck", rObjIFUND.FD_Check)
        sqlCmd.Parameters.AddWithValue("@ContractCheck", rObjIFUND.Contract_Check)
        sqlCmd.Parameters.AddWithValue("@ContractAdminCheck", rObjIFUND.ContractAdmin_Check)
        sqlCmd.Parameters.AddWithValue("@Status", rObjIFUND.Status_User)
        sqlCmd.Parameters.AddWithValue("@LimitedAdmin", rObjIFUND.Limited_Admin)
        sqlCmd.Parameters.AddWithValue("@Effective_Date", IIf(rObjIFUND.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjIFUND.Effective_Date & " " & rObjIFUND.Effective_Time))
        sqlCmd.ExecuteNonQuery()

      End If

      If (rObjIFUND.Action = "INSERT") Then
        sqlCmd.CommandType = CommandType.StoredProcedure
        sqlCmd.CommandText = "InsertMasterAudit"
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.AddWithValue("@ModifiedDate", Date.Now)
        sqlCmd.Parameters.AddWithValue("@ModifiedUser", GeneralManager.GetCurrentUserID)
        sqlCmd.Parameters.AddWithValue("@ModifiedTable", "tblUser" & rObjIFUND.Source_Table_Type)
        sqlCmd.Parameters.AddWithValue("@Module", "Insert")
        sqlCmd.Parameters.AddWithValue("@Remarks", "Create New User - " & rObjIFUND.User_Name)
      Else
        sqlCmd.CommandType = CommandType.StoredProcedure
        sqlCmd.CommandText = "InsertMasterAudit"
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.AddWithValue("@ModifiedDate", Date.Now)
        sqlCmd.Parameters.AddWithValue("@ModifiedUser", GeneralManager.GetCurrentUserID)
        sqlCmd.Parameters.AddWithValue("@ModifiedTable", "tblUser" & rObjIFUND.Source_Table_Type)
        sqlCmd.Parameters.AddWithValue("@Module", "Edit")
        sqlCmd.Parameters.AddWithValue("@Remarks", "Update User - " & rObjIFUND.User_Name)
      End If
      sqlCmd.ExecuteNonQuery()

      trnSQL.Commit()

      BaseUserManager.InsertUpdateApplicationUser(rObjIFUND)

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
    Catch exMsg As Exception
      trnSQL.Rollback()
      rObjMessage.MsgCode = "InsertingUpdatingUser"
      rObjMessage.MsgType = "E"
      Throw
    Finally
      trnSQL.Dispose()
      conSQL.Close()
      conSQL.Dispose()
    End Try

  End Sub

  Public Shared Sub UpdateEffectiveDate(ByVal rObjIFUND As BaseUser, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section inserts/updates server record.                                  ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""


    Dim objSystemAccess As SystemAccess
    Dim strConnString As String = rStrConnString
    If String.IsNullOrEmpty(strConnString) Then strConnString = GeneralManager.GetConnectionString

    objSystemAccess = SystemAccessManager.GetServer(rObjIFUND.System_Code, strConnString, rObjMessage)
    rObjIFUND.System_Description = objSystemAccess.System_Description
    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction()

    Try
      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL

      strSQL = strSQL & "Update tblUser" & rObjIFUND.Source_Table_Type & " "
      strSQL = strSQL & "Set    LastUpDate    = getdate() , "
      strSQL = strSQL & "	      LastUpBy      = @LastUpBy, "
      If rObjIFUND.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        strSQL = strSQL & "       Effective_Date  = @Effective_Date, "
      End If
      strSQL = strSQL & "Where  Emp_ID        = @emp_id "
      sqlCmd.CommandText = strSQL
      '------------------------------------------------------------------------------------------------
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@emp_id", rObjIFUND.Employee_ID)
      sqlCmd.Parameters.AddWithValue("@LastUpBy", rObjIFUND.LastUpdated_By)
      sqlCmd.Parameters.AddWithValue("@Effective_Date", IIf(rObjIFUND.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjIFUND.Effective_Date & " " & rObjIFUND.Effective_Time))
      sqlCmd.ExecuteNonQuery()
      trnSQL.Commit()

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

  Public Shared Sub UpdateUserPassword(ByVal rObjIFUND As IFUND, ByRef rObjMessage As MessageObject, ByVal rBlnSendEmail As Boolean)

    '-----------------------------------------------------------------------------------------
    '---  1. This section inserts/updates server record.                                  ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rObjIFUND.System_Code, rObjMessage)

    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction()

    Try
      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL

      '--- Insert / Update
      'sqlCmd.CommandType = CommandType.StoredProcedure
      'sqlCmd.CommandText = "UpdateUserassword"
      If rBlnSendEmail = False Then
        strSQL = ""
        strSQL = strSQL & "Update tblUser "
        strSQL = strSQL & "Set    Password    = @password "
        strSQL = strSQL & "Where  UserID      = @user_id "
      Else
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "Update tblUser "
        strSQL = strSQL & "Set    Password    = @password, "
        strSQL = strSQL & "       LastUpBy    = @lastupdated_by, "
        strSQL = strSQL & "       LastUpDate  = getdate() "
        strSQL = strSQL & "Where  UserID      = @user_id "
        '------------------------------------------------------------------------------------------------
      End If
      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@password", rObjIFUND.Password)
      sqlCmd.Parameters.AddWithValue("@user_id", rObjIFUND.User_ID)
      sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjIFUND.LastUpdated_By)
      sqlCmd.ExecuteNonQuery()

      If rBlnSendEmail = True Then
        sqlCmd.CommandType = CommandType.StoredProcedure
        sqlCmd.CommandText = "InsertMasterAudit"
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.AddWithValue("@ModifiedDate", Date.Now)
        sqlCmd.Parameters.AddWithValue("@ModifiedUser", GeneralManager.GetCurrentUserID)
        sqlCmd.Parameters.AddWithValue("@ModifiedTable", "tblUser")
        sqlCmd.Parameters.AddWithValue("@Module", "Edit")
        sqlCmd.Parameters.AddWithValue("@Remarks", "Reset Password For User - " & rObjIFUND.User_Name)

        sqlCmd.ExecuteNonQuery()
      End If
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

  Public Shared Sub DeleteUser(ByVal rObjIFUND As IFUND, ByVal rMassDisabled As Boolean, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section deletes user record.                                             ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rObjIFUND.System_Code, rObjMessage)

    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL

      If rObjIFUND.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        '------------------------------------------------------------------------------------------------
        '--- Delete from temporary table
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "Delete tblUser" & rObjIFUND.Source_Table_Type & " "
        strSQL = strSQL & "Where  UserID      = @user_id "
        '------------------------------------------------------------------------------------------------
        sqlCmd.CommandText = strSQL
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.AddWithValue("@user_id", rObjIFUND.User_ID)
        sqlCmd.ExecuteNonQuery()

        strSQL = ""
        strSQL = strSQL & "Delete tblCompUser" & rObjIFUND.Source_Table_Type & " "
        strSQL = strSQL & "Where  UserID      = @user_id "
        '------------------------------------------------------------------------------------------------
        sqlCmd.CommandText = strSQL
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.AddWithValue("@user_id", rObjIFUND.User_ID)
        sqlCmd.ExecuteNonQuery()

      Else
        '------------------------------------------------------------------------------------------------
        '--- delete from Actual Table (Insert to Temp Table with inactive status)
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = "If exists(Select top 1 1 from tblUser" & GeneralManager.GetTemporaryTable & " where UserID = @UserID) "
        strSQL = strSQL & "Delete from tblUser" & GeneralManager.GetTemporaryTable & " where UserID = @UserID "
        strSQL = strSQL & "	INSERT INTO tblUser" & GeneralManager.GetTemporaryTable & " ( "
        strSQL = strSQL & "	  UserID, "
        strSQL = strSQL & "	  Password, "
        strSQL = strSQL & "	  EmailAdd, "
        strSQL = strSQL & "   Emp_ID, "
        strSQL = strSQL & "	  UserRole, "
        strSQL = strSQL & "	  FullName, "
        strSQL = strSQL & "	  AdminCheck, "
        strSQL = strSQL & "	  CreateBy, "
        strSQL = strSQL & "	  CreateDate, "
        strSQL = strSQL & "	  LastUpBy, "
        strSQL = strSQL & "	  LastUpDate, "
        strSQL = strSQL & "	  FDCheck,"
        strSQL = strSQL & "	  ContractCheck, "
        strSQL = strSQL & "	  ContractAdminCheck, "
        strSQL = strSQL & "	  Status, "
        'If rObjIFUND.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        strSQL = strSQL & "   Effective_Date, "
        'End If
        strSQL = strSQL & "	  LimitedAdmin ) "
        strSQL = strSQL & " VALUES ("
        strSQL = strSQL & "	  @UserID, "
        strSQL = strSQL & "	  @Password, "
        strSQL = strSQL & "	  @EmailAdd, "
        strSQL = strSQL & "   @emp_id, "
        strSQL = strSQL & "	  @UserRole, "
        strSQL = strSQL & "	  @FullName, "
        strSQL = strSQL & "	  @AdminCheck, "
        strSQL = strSQL & "	  @CreateBy, "
        strSQL = strSQL & "	  @CreateDate, "
        strSQL = strSQL & "	  @LastUpBy, "
        strSQL = strSQL & "	  @LastUpDate, "
        strSQL = strSQL & "	  @FDCheck, "
        strSQL = strSQL & "	  @ContractCheck, "
        strSQL = strSQL & "	  @ContractAdminCheck, "
        strSQL = strSQL & "	  @Status, "
        'If rObjIFUND.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        strSQL = strSQL & "   @Effective_Date,"
        'End If  
        strSQL = strSQL & "	  @LimitedAdmin) "
        sqlCmd.CommandText = strSQL

        '------------------------------------------------------------------------------------------------
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.AddWithValue("@UserID", rObjIFUND.User_ID)
        sqlCmd.Parameters.AddWithValue("@Password", rObjIFUND.Password)
        sqlCmd.Parameters.AddWithValue("@FullName", rObjIFUND.User_Name)
        sqlCmd.Parameters.AddWithValue("@EmailAdd", rObjIFUND.Email)
        sqlCmd.Parameters.AddWithValue("@emp_id", rObjIFUND.Employee_ID)
        sqlCmd.Parameters.AddWithValue("@UserRole", rObjIFUND.User_Role)
        sqlCmd.Parameters.AddWithValue("@AdminCheck", rObjIFUND.Admin_Check)
        sqlCmd.Parameters.AddWithValue("@CreateBy", rObjIFUND.Created_By)
        sqlCmd.Parameters.AddWithValue("@CreateDate", rObjIFUND.Creation_Date)
        sqlCmd.Parameters.AddWithValue("@LastUpBy", rObjIFUND.LastUpdated_By)
        sqlCmd.Parameters.AddWithValue("@LastUpDate", Date.Now)
        sqlCmd.Parameters.AddWithValue("@FDCheck", rObjIFUND.FD_Check)
        sqlCmd.Parameters.AddWithValue("@ContractCheck", rObjIFUND.Contract_Check)
        sqlCmd.Parameters.AddWithValue("@ContractAdminCheck", rObjIFUND.ContractAdmin_Check)
        sqlCmd.Parameters.AddWithValue("@Status", "Inactive")
        sqlCmd.Parameters.AddWithValue("@LimitedAdmin", rObjIFUND.Limited_Admin)
        sqlCmd.Parameters.AddWithValue("@Effective_Date", IIf(rObjIFUND.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjIFUND.Effective_Date & " " & rObjIFUND.Effective_Time))
        sqlCmd.ExecuteNonQuery()

        '------------------------------------------------------------------------------------------------
        '-----Delete User Group Temp table
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = "If exists(Select top 1 1 from tblCompUser" & GeneralManager.GetTemporaryTable & " where UserID = @UserID) "
        strSQL = strSQL & "Delete from tblCompUser" & GeneralManager.GetTemporaryTable & " where UserID = @UserID "
        sqlCmd.CommandText = strSQL
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.AddWithValue("@UserID", rObjIFUND.User_ID)
        sqlCmd.ExecuteNonQuery()


        Dim lstCompany As List(Of IFUND) = New List(Of IFUND)
        Dim objCompany As IFUND = Nothing
        lstCompany = IFUNDManager.GetGroupLinkCompUsers(rObjIFUND.System_Code, "", rObjIFUND.User_ID, rObjMessage)
        For Each objCompany In lstCompany
          objCompany.Source_Table_Type = GeneralManager.GetTemporaryTable
          'rObjMessage = IFUNDManager.InsertUserGroupLinkComp(objCompany)
          IFUNDDB.InsertUserGroupLinkComp(objCompany, rObjMessage)
        Next

      End If
      sqlCmd.CommandType = CommandType.StoredProcedure
      sqlCmd.CommandText = "InsertMasterAudit"
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@ModifiedDate", Date.Now)
      sqlCmd.Parameters.AddWithValue("@ModifiedUser", GeneralManager.GetCurrentUserID)
      sqlCmd.Parameters.AddWithValue("@ModifiedTable", "tblUser" & rObjIFUND.Source_Table_Type)
      sqlCmd.Parameters.AddWithValue("@Module", "Delete")
      sqlCmd.Parameters.AddWithValue("@Remarks", "Delete Existing User - " & rObjIFUND.User_ID)
      sqlCmd.ExecuteNonQuery()

      trnSQL.Commit()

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

  Public Shared Sub ReactivateUser(ByVal rObjIFUND As IFUND, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section deletes user record.                                             ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rObjIFUND.System_Code, rObjMessage)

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
      strSQL = strSQL & "Update tblUser "
      strSQL = strSQL & "Set    Status      = 'Active', "
      strSQL = strSQL & "       LastUpBy    = @lastupdated_by, "
      strSQL = strSQL & "       LastUpDate  = getdate() "
      strSQL = strSQL & "Where  UserID      = @user_id "
      '------------------------------------------------------------------------------------------------
      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@user_id", rObjIFUND.User_ID)
      sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjIFUND.LastUpdated_By)
      sqlCmd.ExecuteNonQuery()

      sqlCmd.CommandType = CommandType.StoredProcedure
      sqlCmd.CommandText = "InsertMasterAudit"
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@ModifiedDate", Date.Now)
      sqlCmd.Parameters.AddWithValue("@ModifiedUser", GeneralManager.GetCurrentUserID)
      sqlCmd.Parameters.AddWithValue("@ModifiedTable", "tblUser")
      sqlCmd.Parameters.AddWithValue("@Module", "Edit")
      sqlCmd.Parameters.AddWithValue("@Remarks", "Reactivate Existing User - " & rObjIFUND.User_ID)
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

    lstEmployee = EmployeeManager.GetEmployees("", "", "", "", "", "A", rStrRequesterID, "", "", "", rObjMessage, "")
    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL.Open()

    Try

      If lstEmployee.Count > 0 Then
        For i = 0 To lstEmployee.Count - 1
          If strEmployeeChecking = "" Then
            strEmployeeChecking = "Where Emp_ID in ( "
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
      strSQL = strSQL & "Select FullName + '(' + Emp_ID + ')' as Description, UserID as Code "
      strSQL = strSQL & "From   tblUser as a "
      strSQL = strSQL & strEmployeeChecking & " "
      strSQL = strSQL & "Order  By " & IFUNDDB.GetUserTableSortBy("") & " "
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

#End Region

#Region "Public Functions (Group Company)"

  Public Shared Function GetGroupNameList(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject) As DataSet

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
      strSQL = ""
      strSQL = strSQL & "Select CompGroupNameID as Code, CompGroupName as Description "
      strSQL = strSQL & "From   tblCompGroupName "
      strSQL = strSQL & "Order  By CompGroupName "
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


    Public Shared Function GetRoleList(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject, Optional roleID As Integer = Nothing) As DataSet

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
            strSQL = ""
            strSQL = strSQL & "select * from tblRole where RoleType = 1 and (roleID = @roleID or @roleID is null) order by RoleID "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL

            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@roleID", IIf(roleID = Nothing, DBNull.Value, roleID))

            sqlAdapter = New SqlDataAdapter(sqlCmd)
            sqlAdapter.Fill(dtsThis)

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingRoleList"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return dtsThis

    End Function

    Public Shared Function GetRolePrivList(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject, Optional roleID As String = "") As DataSet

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
            strSQL = ""
            If (roleID = "") Then
                strSQL = strSQL & "select * from tblRole where RoleType = 2 order by RoleID "
            Else
                strSQL = strSQL & "select * from tblRole where RoleType = 2 and roleID in (" + roleID + ") order by RoleID "
            End If

            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL

            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@roleID", roleID)

            sqlAdapter = New SqlDataAdapter(sqlCmd)
            sqlAdapter.Fill(dtsThis)

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingRolePrivList"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return dtsThis

    End Function
    Public Shared Function GetGroupCompanyNameList(ByVal rStrSystemCode As String, ByVal rIntGroupID As Integer, ByRef rObjMessage As MessageObject) As DataSet

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds company name list information based on group                ---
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
      strSQL = strSQL & "SELECT a.*, b.CompGroupName as GroupDescription, c.CompanyName "
      strSQL = strSQL & "From   tblCompGroup as a "
      strSQL = strSQL & "         Left Join tblCompGroupName as b on a.CompGroupNameID = b.CompGroupNameID "
      strSQL = strSQL & "         Left Join tblCompany as c on c.CompanyID = a.CompanyID "
      strSQL = strSQL & "Where  a.CompGroupNameID = @group_id "
      strSQL = strSQL & "Order  By c.CompanyName "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@group_id", rIntGroupID)

      sqlAdapter = New SqlDataAdapter(sqlCmd)
      sqlAdapter.Fill(dtsThis)

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingCompanies"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return dtsThis

  End Function


  Public Shared Function GetGroupCompanyName(ByVal rStrSystemCode As String, ByVal rIntGroupID As Integer, ByRef rObjMessage As MessageObject) As String


    '-----------------------------------------------------------------------------------------
    '---  1. This section bind users records.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim strCompanyName As String = ""
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim lstIFUND As List(Of IFUND) = New List(Of IFUND)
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
      strSQL = <string>
                  SELECT  ISNULL((SELECT STUFF(          
						          (	SELECT  '@@ ' +  c.CompanyName  
							          FROM   tblCompGroup as a  
									          LEFT JOIN tblCompGroupName as b on a.CompGroupNameID = b.CompGroupNameID  
									          LEFT JOIN tblCompany as c on c.CompanyID = a.CompanyID  
							          WHERE  a.CompGroupNameID = @group_id
							             FOR XML PATH ('')
								          ), 1, 2, '')),'')  AS CompanyName </string>.Value()
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@group_id", rIntGroupID)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      If sqlReader.Read() Then strCompanyName = HttpUtility.HtmlDecode(sqlReader.GetString(sqlReader.GetOrdinal("CompanyName")))

      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingCompanies"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return strCompanyName

  End Function


  Public Shared Function GetGroupLinkCompUsers(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject) As List(Of IFUND) 'ok

    '-----------------------------------------------------------------------------------------
    '---  1. This section bind users records.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim objIFUND As IFUND
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim lstIFUND As List(Of IFUND) = New List(Of IFUND)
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
      strSQL = strSQL & "SELECT b.CompGroupName as Description, a.CompGroupNameID as Code, "
      strSQL = strSQL & "       ISNULL((SELECT STUFF(          "
      strSQL = strSQL & "			(	SELECT  ', ' +  cc.CompanyName  "
      strSQL = strSQL & "				FROM   tblCompGroup as aa  "
      strSQL = strSQL & "						LEFT JOIN tblCompGroupName as bb on aa.CompGroupNameID = bb.CompGroupNameID  "
      strSQL = strSQL & "						LEFT JOIN tblCompany as cc on cc.CompanyID = aa.CompanyID  "
      strSQL = strSQL & " WHERE aa.CompGroupNameID = a.CompGroupNameID  "
      strSQL = strSQL & "				   FOR XML PATH ('') "
      strSQL = strSQL & "					), 1, 2, '')),'')  AS CompanyName "
      strSQL = strSQL & "From   tblCompUser" & rStrSourceTableType & " as a "
      strSQL = strSQL & "         Left Join tblCompGroupName as b on a.CompGroupNameID = b.CompGroupNameID "
      strSQL = strSQL & "Where  a.UserID = @user_id "
      strSQL = strSQL & "Order  By b.CompGroupName "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@user_id", rStrUserID)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objIFUND = New IFUND()
        objIFUND.System_Code = rStrSystemCode
        objIFUND.System_Description = objSystemAccess.System_Description
        objIFUND.System_CompanyName = objSystemAccess.System_CompanyName
        objIFUND.User_ID = rStrUserID
        objIFUND.Group_ID = sqlReader.GetInt32(sqlReader.GetOrdinal("Code"))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Description")).Equals(DBNull.Value)) Then
          objIFUND.Group_Name = sqlReader.GetString(sqlReader.GetOrdinal("Description"))
        Else
          objIFUND.Group_Name = sqlReader.GetInt32(sqlReader.GetOrdinal("Code"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("CompanyName")).Equals(DBNull.Value)) Then
          objIFUND.Company_Name = HttpUtility.HtmlDecode(sqlReader.GetString(sqlReader.GetOrdinal("CompanyName")))
        End If
        lstIFUND.Add(objIFUND)
      End While
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingCompanies"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return lstIFUND

  End Function

  Public Shared Function GetGroupLinkCompUserList(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject) As DataSet

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds group list information based on the User                   ---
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
      strSQL = strSQL & "SELECT b.CompGroupName as Description, a.CompGroupNameID as Code "
      strSQL = strSQL & "From   tblCompUser" & rStrSourceTableType & " as a "
      strSQL = strSQL & "         Left Join tblCompGroupName as b on a.CompGroupNameID = b.CompGroupNameID "
      strSQL = strSQL & "Where  a.UserID = @user_id "
      strSQL = strSQL & "Order  By b.CompGroupName "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@user_id", rStrUserID)

      sqlAdapter = New SqlDataAdapter(sqlCmd)
      sqlAdapter.Fill(dtsThis)

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingCompanies"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return dtsThis

  End Function

  Public Shared Sub InsertUserGroupLinkComp(ByVal rObjIFUND As IFUND, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section inserts/updates server record.                                  ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rObjIFUND.System_Code, rObjMessage)

    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction()

    Try

      'If objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval Then
      '  rObjIFUND.Source_Table_Type = ""
      'Else
      '  rObjIFUND.Source_Table_Type = GeneralManager.GetTemporaryTable
      'End If

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL

      '--- Insert / Update
      strSQL = ""
      strSQL = strSQL & " INSERT INTO tblCompUser" & rObjIFUND.Source_Table_Type & " ( "
      strSQL = strSQL & "	  UserID, "
      strSQL = strSQL & "	  CompGroupNameID, "
      strSQL = strSQL & "	  CreateBy, "
      strSQL = strSQL & "	  CreateDate, "
      strSQL = strSQL & "	  LastUpBy, "
      strSQL = strSQL & "	  LastUpDate) "
      strSQL = strSQL & " VALUES ( "
      strSQL = strSQL & "	  @UserID, "
      strSQL = strSQL & "	  @CompGroupNameID, "
      strSQL = strSQL & "	  @CreateBy, "
      strSQL = strSQL & "	  @CreateDate, "
      strSQL = strSQL & "	  @LastUpBy, "
      strSQL = strSQL & "	  @LastUpDate) "
      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@UserID", rObjIFUND.User_ID)
      sqlCmd.Parameters.AddWithValue("@CompGroupNameID", rObjIFUND.Group_ID)
      sqlCmd.Parameters.AddWithValue("@CreateBy", rObjIFUND.Created_By)
      sqlCmd.Parameters.AddWithValue("@CreateDate", Date.Now)
      sqlCmd.Parameters.AddWithValue("@LastUpBy", rObjIFUND.LastUpdated_By)
      sqlCmd.Parameters.AddWithValue("@LastUpDate", Date.Now)
      sqlCmd.ExecuteNonQuery()

      sqlCmd.CommandType = CommandType.StoredProcedure
      sqlCmd.CommandText = "InsertMasterAudit"
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@ModifiedDate", Date.Now)
      sqlCmd.Parameters.AddWithValue("@ModifiedUser", GeneralManager.GetCurrentUserID)
      sqlCmd.Parameters.AddWithValue("@ModifiedTable", "tblUser" & rObjIFUND.Source_Table_Type)
      sqlCmd.Parameters.AddWithValue("@Module", "Insert")
      sqlCmd.Parameters.AddWithValue("@Remarks", "Add New Group Link User - " & rObjIFUND.Group_Name & " - " & rObjIFUND.User_ID)

      sqlCmd.ExecuteNonQuery()

      trnSQL.Commit()

    Catch ex As SqlException
      trnSQL.Rollback()
      If (ex.Number = 2627 Or ex.Number = 2601) Then
        rObjMessage.MsgCode = "DuplicationRecordLink"
        rObjMessage.MsgType = "W"
      Else
        rObjMessage.MsgCode = "InsertingUpdatingCompany"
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

  Public Shared Sub DeleteUserGroupLinkComp(ByVal rObjIFUND As IFUND, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section delete link of User and GroupCompany record.                      ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rObjIFUND.System_Code, rObjMessage)

    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction()

    Try
      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL

      '--- Delete
      strSQL = strSQL & "Delete From tblCompUser" & rObjIFUND.Source_Table_Type & " "
      strSQL = strSQL & "Where  CompGroupNameID   = @group_id and "
      strSQL = strSQL & "       UserID            = @user_id "
      '------------------------------------------------------------------------------------------------
      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@group_id", rObjIFUND.Group_ID)
      sqlCmd.Parameters.AddWithValue("@user_id", rObjIFUND.User_ID)
      sqlCmd.ExecuteNonQuery()

      sqlCmd.CommandType = CommandType.StoredProcedure
      sqlCmd.CommandText = "InsertMasterAudit"
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@ModifiedDate", Date.Now)
      sqlCmd.Parameters.AddWithValue("@ModifiedUser", GeneralManager.GetCurrentUserID)
      sqlCmd.Parameters.AddWithValue("@ModifiedTable", "tblUser" & rObjIFUND.Source_Table_Type)
      sqlCmd.Parameters.AddWithValue("@Module", "Delete")
      sqlCmd.Parameters.AddWithValue("@Remarks", "Unlink Group from User - " & rObjIFUND.Group_ID & " - " & rObjIFUND.User_ID)
      sqlCmd.ExecuteNonQuery()

      trnSQL.Commit()
    Catch ex As SqlException
      trnSQL.Rollback()
      rObjMessage.MsgCode = "DeletingCompany"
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

  Protected Overrides Sub Finalize()
    MyBase.Finalize()
  End Sub
End Class
