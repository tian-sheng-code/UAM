Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic

Public Class CLSDB
  Inherits BaseUserDB

#Region "Private Functions"

  Private Shared Function GetUserTableSortBy(ByVal rStrSort As String) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section sets sorting setting for Server List.                             ---
    '-----------------------------------------------------------------------------------------

    Select Case LCase(rStrSort)
      Case "user_id"
        Return "a.UserName"
      Case "user_id desc"
        Return "a.UserName DESC"
      Case "user_name"
        Return "a.FullName"
      Case "user_name desc"
        Return "a.FullName DESC"
      Case "email"
        Return "a.Email"
      Case "email desc"
        Return "a.Email DESC"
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

    Public Shared Function GetUsers(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByVal rStrUserName As String, ByVal rStrEmail As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String, Optional objSystemAccess As SystemAccess = Nothing) As List(Of CLS) 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. This section bind users records.                                            ---
        '-----------------------------------------------------------------------------------------

        Dim objCLS As CLS
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim lstCLS As List(Of CLS) = New List(Of CLS)
        Dim strSQL As String = ""
        Dim i As Integer = 0
        Dim lstEmployeeMaster As List(Of Employee) = New List(Of Employee)
        If GeneralManager.GetFilterData = 1 Then
            lstEmployeeMaster = EmployeeManager.GetEmployees("", "", "", "", "", "", "", "", "", "", rObjMessage, "")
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
            strSQL = strSQL & "Select * "
            strSQL = strSQL & "From   tblUser" & rStrSourceTableType & " as a "
            strSQL = strSQL & "Where  (a.UserName = @user_id or @user_id is null) and "
            strSQL = strSQL & "       (a.FullName like @user_name or @user_name is null) and "
            strSQL = strSQL & "       (a.Email like @email or @email is null) and "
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
            strSQL = strSQL & "Order  By " & CLSDB.GetUserTableSortBy(rStrSort) & " "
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
                objCLS = New CLS()
                objCLS.System_Code = rStrSystemCode
                objCLS.System_Description = objSystemAccess.System_Description
                objCLS.System_CompanyName = objSystemAccess.System_CompanyName
                objCLS.User_ID = sqlReader.GetString(sqlReader.GetOrdinal("UserName")).Trim
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("FullName")).Equals(DBNull.Value)) Then
                    objCLS.User_Name = sqlReader.GetString(sqlReader.GetOrdinal("FullName"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Email")).Equals(DBNull.Value)) Then
                    objCLS.Email = sqlReader.GetString(sqlReader.GetOrdinal("Email"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Emp_ID")).Equals(DBNull.Value)) Then
                    objCLS.Employee_ID = sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Status")).Equals(DBNull.Value)) Then
                    objCLS.Status_User = sqlReader.GetString(sqlReader.GetOrdinal("Status")).Trim
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("AdminRole")).Equals(DBNull.Value)) Then
                    objCLS.Admin_Role = sqlReader.GetBoolean(sqlReader.GetOrdinal("AdminRole"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("EmailSent")).Equals(DBNull.Value)) Then
                    objCLS.Email_Sent = sqlReader.GetBoolean(sqlReader.GetOrdinal("EmailSent"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("LimitedAdmin")).Equals(DBNull.Value)) Then
                    objCLS.Email_Sent = sqlReader.GetBoolean(sqlReader.GetOrdinal("LimitedAdmin"))
                End If
                If rStrSourceTableType = GeneralManager.GetTemporaryTable Then
                    If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Effective_Date")).Equals(DBNull.Value)) Then
                        objCLS.Effective_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
                        objCLS.Effective_Time = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetTimeEntryFormatConfig)
                    End If
                End If
                lstCLS.Add(objCLS)
            End While
            sqlReader.Close()

            If rStrSourceTableType = GeneralManager.GetTemporaryTable() Then
                Dim objApproval As Approval
                For i = 0 To lstCLS.Count - 1
                    objCLS = lstCLS(i)
                    objApproval = ApprovalManager.GetApprovalStatus(rStrSystemCode, objCLS.User_ID, rObjMessage)
                    objCLS.Approval_Status = objApproval.Status
                    objCLS.Approval_Status_Desc = objApproval.Status_Desc
                    objCLS.Approver1_Remark = ""
                    If objApproval.Approver1_Remark <> "" Then
                        objCLS.Approver1_Remark = objCLS.Approver1_Remark & objApproval.Approver1_ByName & ": " & objApproval.Approver1_Remark & "<br />"
                    End If
                    If objApproval.Approver2_Remark <> "" Then
                        objCLS.Approver1_Remark = objCLS.Approver1_Remark & objApproval.Approver2_ByName & ": " & objApproval.Approver2_Remark & "<br />"
                    End If
                    objCLS.Source_Table_Type = GeneralManager.GetTemporaryTable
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

        Return lstCLS

    End Function

    Public Shared Function GetUser(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject) As CLS 'ok

    '-----------------------------------------------------------------------------------------
    '---  1. This section bind User records.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim objCLS As CLS = New CLS()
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
      strSQL = strSQL & "From   tblUser" & rStrSourceTableType & " "
      strSQL = strSQL & "Where  (UserName = @user_id) "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@user_id", rStrUserID)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objCLS = New CLS()
        objCLS.System_Code = rStrSystemCode
        objCLS.System_Description = objSystemAccess.System_Description
        objCLS.System_CompanyName = objSystemAccess.System_CompanyName
        objCLS.User_ID = sqlReader.GetString(sqlReader.GetOrdinal("UserName")).Trim
        objCLS.Password = sqlReader.GetString(sqlReader.GetOrdinal("Password")).Trim
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("FullName")).Equals(DBNull.Value)) Then
          objCLS.User_Name = sqlReader.GetString(sqlReader.GetOrdinal("FullName"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Email")).Equals(DBNull.Value)) Then
          objCLS.Email = sqlReader.GetString(sqlReader.GetOrdinal("Email"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Emp_ID")).Equals(DBNull.Value)) Then
          objCLS.Employee_ID = sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Status")).Equals(DBNull.Value)) Then
          objCLS.Status_User = sqlReader.GetString(sqlReader.GetOrdinal("Status")).Trim
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("AdminRole")).Equals(DBNull.Value)) Then
          objCLS.Admin_Role = sqlReader.GetBoolean(sqlReader.GetOrdinal("AdminRole"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("EmailSent")).Equals(DBNull.Value)) Then
          objCLS.Email_Sent = sqlReader.GetBoolean(sqlReader.GetOrdinal("EmailSent"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("LimitedAdmin")).Equals(DBNull.Value)) Then
          objCLS.Limited_Admin = sqlReader.GetBoolean(sqlReader.GetOrdinal("LimitedAdmin"))
        End If
        If rStrSourceTableType = GeneralManager.GetTemporaryTable Then
          If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Effective_Date")).Equals(DBNull.Value)) Then
            objCLS.Effective_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
            objCLS.Effective_Time = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetTimeEntryFormatConfig)
          End If
        End If
      End While
      sqlReader.Close()

      ApprovalManager.FillApprovalStatus(objCLS, rStrSourceTableType, rObjMessage)

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingUser"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return objCLS

  End Function

  Public Shared Sub InsertUpdateUser(ByVal rObjCLS As CLS, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section inserts/updates server record.                                  ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rObjCLS.System_Code, rObjMessage)
    rObjCLS.System_Description = objSystemAccess.System_Description
    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction()

    Try
      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL

      '--- Insert / Update

      If (rObjCLS.Action = "INSERT") Then 'INSERT
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "	INSERT INTO tblUser" & rObjCLS.Source_Table_Type & " ( "
        'strSQL = strSQL & "	INSERT INTO tblUser_Temp ( "
        strSQL = strSQL & "	  UserName, "
        strSQL = strSQL & "	  Password, "
        strSQL = strSQL & "	  Email, "
        strSQL = strSQL & "   Emp_ID, "
        strSQL = strSQL & "	  AdminRole, "
        strSQL = strSQL & "	  EmailSent, "
        strSQL = strSQL & "	  FullName,"
        strSQL = strSQL & "	  Status,"
        If rObjCLS.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          strSQL = strSQL & "   Effective_Date, "
        End If
        strSQL = strSQL & "	  LimitedAdmin)"
        strSQL = strSQL & " VALUES ("
        strSQL = strSQL & "	  @UserName,"
        strSQL = strSQL & "	  @Password,"
        strSQL = strSQL & "	  @Email,"
        strSQL = strSQL & "   @Emp_id, "
        strSQL = strSQL & "	  @AdminRole,"
        strSQL = strSQL & "	  @EmailSent,"
        strSQL = strSQL & "	  @FullName,"
        strSQL = strSQL & "	  @Status,"
        If rObjCLS.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          strSQL = strSQL & "   @Effective_Date,"
        End If
        strSQL = strSQL & "	  @LimitedAdmin)"

        sqlCmd.CommandText = strSQL

        '------------------------------------------------------------------------------------------------
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.AddWithValue("@UserName", rObjCLS.User_ID)
        sqlCmd.Parameters.AddWithValue("@Password", rObjCLS.Password)
        sqlCmd.Parameters.AddWithValue("@FullName", rObjCLS.User_Name)
        sqlCmd.Parameters.AddWithValue("@Email", rObjCLS.Email)
        sqlCmd.Parameters.AddWithValue("@Emp_id", rObjCLS.Employee_ID)
        sqlCmd.Parameters.AddWithValue("@AdminRole", rObjCLS.Admin_Role)
        sqlCmd.Parameters.AddWithValue("@EmailSent", rObjCLS.Email_Sent)
        sqlCmd.Parameters.AddWithValue("@Status", rObjCLS.Status_User)
        sqlCmd.Parameters.AddWithValue("@LimitedAdmin", rObjCLS.Limited_Admin)
        sqlCmd.Parameters.AddWithValue("@Effective_Date", IIf(rObjCLS.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjCLS.Effective_Date & " " & rObjCLS.Effective_Time))
      Else 'UPDATE
        '------------------------------------------------------------------------------------------------
        strSQL = strSQL & "Update tblUser" & rObjCLS.Source_Table_Type & " "
        strSQL = strSQL & "Set    Email           = @Email,"
        strSQL = strSQL & "       Emp_ID          = @Emp_id, "
        strSQL = strSQL & "       AdminRole       = @AdminRole,"
        strSQL = strSQL & "       EmailSent       = @EmailSent,"
        strSQL = strSQL & "       FullName        = @FullName,"
        strSQL = strSQL & "       Status          = @Status,"
        If rObjCLS.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          strSQL = strSQL & "       Effective_Date  = @Effective_Date, "
        End If
        strSQL = strSQL & "       LimitedAdmin    = @LimitedAdmin "
        strSQL = strSQL & "Where  UserName        = @UserName "
        sqlCmd.CommandText = strSQL
        '------------------------------------------------------------------------------------------------
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.AddWithValue("@UserName", rObjCLS.User_ID)
        sqlCmd.Parameters.AddWithValue("@FullName", rObjCLS.User_Name)
        sqlCmd.Parameters.AddWithValue("@Email", rObjCLS.Email)
        sqlCmd.Parameters.AddWithValue("@Emp_id", rObjCLS.Employee_ID)
        sqlCmd.Parameters.AddWithValue("@AdminRole", rObjCLS.Admin_Role)
        sqlCmd.Parameters.AddWithValue("@EmailSent", rObjCLS.Email_Sent)
        sqlCmd.Parameters.AddWithValue("@Status", rObjCLS.Status_User)
        sqlCmd.Parameters.AddWithValue("@LimitedAdmin", rObjCLS.Limited_Admin)
        sqlCmd.Parameters.AddWithValue("@Effective_Date", IIf(rObjCLS.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjCLS.Effective_Date & " " & rObjCLS.Effective_Time))
        End If

        sqlCmd.ExecuteNonQuery()
        If (rObjCLS.Action = "INSERT") Then
          sqlCmd.CommandType = CommandType.StoredProcedure
          sqlCmd.CommandText = "InsertMasterAudit"
          sqlCmd.Parameters.Clear()
          sqlCmd.Parameters.AddWithValue("@ModifiedDate", Date.Now)
          sqlCmd.Parameters.AddWithValue("@ModifiedUser", GeneralManager.GetCurrentUserID)
          sqlCmd.Parameters.AddWithValue("@ModifiedTable", "tblUser" & rObjCLS.Source_Table_Type)
          sqlCmd.Parameters.AddWithValue("@Module", "Insert")
          sqlCmd.Parameters.AddWithValue("@Remarks", "Add New User " & rObjCLS.User_Name)
        Else
          sqlCmd.CommandType = CommandType.StoredProcedure
          sqlCmd.CommandText = "InsertMasterAudit"
          sqlCmd.Parameters.Clear()
          sqlCmd.Parameters.AddWithValue("@ModifiedDate", Date.Now)
          sqlCmd.Parameters.AddWithValue("@ModifiedUser", GeneralManager.GetCurrentUserID)
          sqlCmd.Parameters.AddWithValue("@ModifiedTable", "tblUser" & rObjCLS.Source_Table_Type)
          sqlCmd.Parameters.AddWithValue("@Module", "Edit")
          sqlCmd.Parameters.AddWithValue("@Remarks", "Update Existing User " & rObjCLS.User_Name)
        End If
      sqlCmd.ExecuteNonQuery()

      trnSQL.Commit()

      BaseUserManager.InsertUpdateApplicationUser(rObjCLS)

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
      rObjMessage.MsgCode = "NoChangesFound"
      rObjMessage.MsgType = "E"
      Throw
    Finally
      trnSQL.Dispose()
      conSQL.Close()
      conSQL.Dispose()
    End Try

  End Sub

  Public Shared Sub UpdateEffectiveDate(ByVal rObjCLS As BaseUser, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section inserts/updates server record.                                  ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    Dim objSystemAccess As SystemAccess
    Dim strConnString As String = rStrConnString
    If String.IsNullOrEmpty(strConnString) Then strConnString = GeneralManager.GetConnectionString

    objSystemAccess = SystemAccessManager.GetServer(rObjCLS.System_Code, strConnString, rObjMessage)
    rObjCLS.System_Description = objSystemAccess.System_Description
    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction()

    Try
      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL

      '------------------------------------------------------------------------------------------------
      strSQL = strSQL & "Update tblUser" & rObjCLS.Source_Table_Type & " "
      strSQL = strSQL & "Set    Effective_Date  = @Effective_Date  "

      strSQL = strSQL & "Where  Emp_ID        = @Emp_ID "
      sqlCmd.CommandText = strSQL
      '------------------------------------------------------------------------------------------------
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@Emp_id", rObjCLS.Employee_ID)
      sqlCmd.Parameters.AddWithValue("@Effective_Date", IIf(rObjCLS.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjCLS.Effective_Date & " " & rObjCLS.Effective_Time))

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

  Public Shared Sub UpdateUserPassword(ByVal rObjCLS As CLS, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section inserts/updates server record.                                  ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rObjCLS.System_Code, rObjMessage)

    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction()

    Try
      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL

      '--- Insert / Update
      sqlCmd.CommandType = CommandType.StoredProcedure
      sqlCmd.CommandText = "UpdatePassword"

      'strSQL = ""
      'strSQL = strSQL & "Update tblUser "
      'strSQL = strSQL & "Set    Password        = @password "
      'strSQL = strSQL & "Where  UserName        = @user_id "


      'sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@Password", rObjCLS.Password)
      sqlCmd.Parameters.AddWithValue("@UserName", rObjCLS.User_ID)
      sqlCmd.ExecuteNonQuery()

      sqlCmd.CommandType = CommandType.StoredProcedure
      sqlCmd.CommandText = "InsertMasterAudit"
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@ModifiedDate", Date.Now)
      sqlCmd.Parameters.AddWithValue("@ModifiedUser", GeneralManager.GetCurrentUserID)
      sqlCmd.Parameters.AddWithValue("@ModifiedTable", "tblUser")
      sqlCmd.Parameters.AddWithValue("@Module", "Edit")
      sqlCmd.Parameters.AddWithValue("@Remarks", "Reset Password For User - " & rObjCLS.User_Name)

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

  Public Shared Sub DeleteUser(ByVal rObjCLS As CLS, ByVal rMassDisabled As Boolean, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section deletes user record.                                             ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rObjCLS.System_Code, rObjMessage)

    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL


      If rObjCLS.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        '------------------------------------------------------------------------------------------------
        '--- Delete from temporary table
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "Delete tblUser" & rObjCLS.Source_Table_Type & " "
        strSQL = strSQL & "Where  UserName      = @user_id "
        '------------------------------------------------------------------------------------------------
        sqlCmd.CommandText = strSQL
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.AddWithValue("@user_id", rObjCLS.User_ID)
        sqlCmd.ExecuteNonQuery()

        strSQL = ""
        strSQL = strSQL & "Delete tblGroupLinkCompUser" & rObjCLS.Source_Table_Type & " "
        strSQL = strSQL & "Where  UserName      = @user_id "
        '------------------------------------------------------------------------------------------------
        sqlCmd.CommandText = strSQL
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.AddWithValue("@user_id", rObjCLS.User_ID)
        sqlCmd.ExecuteNonQuery()

      Else
        '------------------------------------------------------------------------------------------------
        '--- delete from Actual Table (Insert to Temp Table with inactive status)
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = "if exists(select top 1 1 from tblUser" & GeneralManager.GetTemporaryTable & " where UserName = @UserName) "
        strSQL = strSQL & "Delete from tblUser" & GeneralManager.GetTemporaryTable & " where UserName = @UserName "
        strSQL = strSQL & "	Insert Into tblUser" & GeneralManager.GetTemporaryTable & " ( "
        strSQL = strSQL & "	  UserName, "
        strSQL = strSQL & "	  Password, "
        strSQL = strSQL & "	  Email, "
        strSQL = strSQL & "   Emp_ID, "
        strSQL = strSQL & "	  AdminRole, "
        strSQL = strSQL & "	  EmailSent, "
        strSQL = strSQL & "	  FullName,"
        strSQL = strSQL & "	  Status,"
        'If rObjCLS.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        strSQL = strSQL & "   Effective_Date, "
        'End If
        strSQL = strSQL & "	  LimitedAdmin) "
        strSQL = strSQL & " Values ("
        strSQL = strSQL & "	  @UserName,"
        strSQL = strSQL & "	  @Password,"
        strSQL = strSQL & "	  @Email,"
        strSQL = strSQL & "   @emp_id, "
        strSQL = strSQL & "	  @AdminRole,"
        strSQL = strSQL & "	  @EmailSent,"
        strSQL = strSQL & "	  @FullName,"
        strSQL = strSQL & "	  @Status,"
        'If rObjCLS.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        strSQL = strSQL & "   @Effective_Date,"
        'End If
        strSQL = strSQL & "	  @LimitedAdmin)"
        sqlCmd.CommandText = strSQL

        '------------------------------------------------------------------------------------------------
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.AddWithValue("@UserName", rObjCLS.User_ID)
        sqlCmd.Parameters.AddWithValue("@FullName", rObjCLS.User_Name)
        sqlCmd.Parameters.AddWithValue("@Email", rObjCLS.Email)
        sqlCmd.Parameters.AddWithValue("@emp_id", rObjCLS.Employee_ID)
        sqlCmd.Parameters.AddWithValue("@AdminRole", rObjCLS.Admin_Role)
        sqlCmd.Parameters.AddWithValue("@EmailSent", rObjCLS.Email_Sent)
        sqlCmd.Parameters.AddWithValue("@Status", "Inactive")
        sqlCmd.Parameters.AddWithValue("@LimitedAdmin", rObjCLS.Limited_Admin)
        sqlCmd.Parameters.AddWithValue("@Password", rObjCLS.Password)
        sqlCmd.Parameters.AddWithValue("@Effective_Date", IIf(rObjCLS.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjCLS.Effective_Date & " " & rObjCLS.Effective_Time))
        sqlCmd.ExecuteNonQuery()
        '------------------------------------------------------------------------------------------------
        '-----Delete User Group Temp table
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = "if exists(select top 1 1 from tblGroupLinkCompUser" & GeneralManager.GetTemporaryTable & " where UserName = @UserName) "
        strSQL = strSQL & "Delete from tblGroupLinkCompUser" & GeneralManager.GetTemporaryTable & " where UserName = @UserName "
        sqlCmd.CommandText = strSQL
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.AddWithValue("@UserName", rObjCLS.User_ID)
        sqlCmd.ExecuteNonQuery()

      End If

      '------------------------------------------------------------------------------------------------
      '--- Delete User Head
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandType = CommandType.StoredProcedure
      sqlCmd.CommandText = "InsertMasterAudit"
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@ModifiedDate", Date.Now)
      sqlCmd.Parameters.AddWithValue("@ModifiedUser", GeneralManager.GetCurrentUserID)
      sqlCmd.Parameters.AddWithValue("@ModifiedTable", "tblUser")
      sqlCmd.Parameters.AddWithValue("@Module", "Delete")
      sqlCmd.Parameters.AddWithValue("@Remarks", "Delete Existing User " & rObjCLS.User_ID)
      sqlCmd.ExecuteNonQuery()

      trnSQL.Commit()

      If rObjCLS.Source_Table_Type <> GeneralManager.GetTemporaryTable Then


        Dim lstCompany As List(Of CLS) = New List(Of CLS)
        Dim objCompany As CLS = Nothing
        lstCompany = CLSManager.GetGroupLinkCompUsers(rObjCLS.System_Code, "", rObjCLS.User_ID, rObjMessage)
        For Each objCompany In lstCompany
          objCompany.Source_Table_Type = GeneralManager.GetTemporaryTable
          'rObjMessage = CLSManager.InsertUserGroupLinkComp(objCompany)
          CLSDB.InsertUserGroupLinkComp(objCompany, rObjMessage)
        Next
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

  Public Shared Sub ReactivateUser(ByVal rObjCLS As CLS, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section deletes user record.                                             ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rObjCLS.System_Code, rObjMessage)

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
      strSQL = strSQL & "set    Status    = 'Active' "
      strSQL = strSQL & "Where  UserName  = @user_id "
      '------------------------------------------------------------------------------------------------
      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@user_id", rObjCLS.User_ID)
      sqlCmd.ExecuteNonQuery()

      sqlCmd.CommandType = CommandType.StoredProcedure
      sqlCmd.CommandText = "InsertMasterAudit"
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@ModifiedDate", Date.Now)
      sqlCmd.Parameters.AddWithValue("@ModifiedUser", GeneralManager.GetCurrentUserID)
      sqlCmd.Parameters.AddWithValue("@ModifiedTable", "tblUser")
      sqlCmd.Parameters.AddWithValue("@Module", "Edit")
      sqlCmd.Parameters.AddWithValue("@Remarks", "Reactivate Existing User " & rObjCLS.User_ID)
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
      strSQL = strSQL & "Select FullName + '(' + Emp_ID + ')' as Description, UserName as Code "
      strSQL = strSQL & "From   tblUser as a "
      strSQL = strSQL & strEmployeeChecking & " "
      strSQL = strSQL & "Order  By " & CLSDB.GetUserTableSortBy("") & " "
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
      strSQL = strSQL & "Select * "
      strSQL = strSQL & "From   tblGroupName "
      strSQL = strSQL & "Order  By GroupDscpt "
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
      strSQL = strSQL & "Select a.*, b.GroupDscpt, c.CompName "
      strSQL = strSQL & "From   tblGroupLinkComp as a "
      strSQL = strSQL & "         Left Join tblGroupName as b ON a.GroupID = b.GroupID "
      strSQL = strSQL & "         Left Join tblCompanies as c ON c.tblCompanies_Id = a.tblCompanies_Id "
      strSQL = strSQL & "Where  a.GroupID = @group_id "
      strSQL = strSQL & "Order  By c.CompName "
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

  Public Shared Function GetGroupLinkCompUsers(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject) As List(Of CLS) 'ok

    '-----------------------------------------------------------------------------------------
    '---  1. This section bind users records.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim objCLS As CLS
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim lstCLS As List(Of CLS) = New List(Of CLS)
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
      strSQL = strSQL & "Select b.GroupDscpt, a.GroupID, a.LastUpBy "
      strSQL = strSQL & "From   tblGroupLinkCompUser" & rStrSourceTableType & " as a "
      strSQL = strSQL & "         Left Join tblGroupName as b on a.GroupID = b.GroupID "
      strSQL = strSQL & "Where  a.UserName = @user_name "
      strSQL = strSQL & "Order  By b.GroupDscpt "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@user_name", rStrUserID)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objCLS = New CLS()
        objCLS.System_Code = rStrSystemCode
        objCLS.System_Description = objSystemAccess.System_Description
        objCLS.System_CompanyName = objSystemAccess.System_CompanyName
        objCLS.User_ID = rStrUserID
        objCLS.Group_ID = sqlReader.GetInt32(sqlReader.GetOrdinal("GroupID"))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("GroupDscpt")).Equals(DBNull.Value)) Then
          objCLS.Group_Name = sqlReader.GetString(sqlReader.GetOrdinal("GroupDscpt"))
        Else
          objCLS.Group_Name = sqlReader.GetInt32(sqlReader.GetOrdinal("GroupID"))
        End If
        objCLS.LastUpdated_By = sqlReader.GetString(sqlReader.GetOrdinal("LastUpBy"))
        lstCLS.Add(objCLS)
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

    Return lstCLS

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
      strSQL = strSQL & "Select b.GroupDscpt, a.GroupID "
      strSQL = strSQL & "From   tblGroupLinkCompUser" & rStrSourceTableType & " as a "
      strSQL = strSQL & "         Left Join tblGroupName as b on a.GroupID = b.GroupID "
      strSQL = strSQL & "Where  a.UserName = @user_name "
      strSQL = strSQL & "Order  By b.GroupDscpt "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@user_name", rStrUserID)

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

  Public Shared Sub InsertUserGroupLinkComp(ByVal rObjCLS As CLS, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section inserts/updates server record.                                  ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rObjCLS.System_Code, rObjMessage)

    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction()

    Try
      'If objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval Then
      '  rObjCLS.Source_Table_Type = ""
      'Else
      '  rObjCLS.Source_Table_Type = GeneralManager.GetTemporaryTable
      'End If

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL

      '--- Insert / Update

      strSQL = ""
      strSQL = strSQL & " Insert Into tblGroupLinkCompUser" & rObjCLS.Source_Table_Type & " ( "
      strSQL = strSQL & "	  GroupID, "
      strSQL = strSQL & "	  UserName, "
      strSQL = strSQL & "	  LastUpBy, "
      strSQL = strSQL & "	  LastUpDate) "
      strSQL = strSQL & " Values ( "
      strSQL = strSQL & "	  @GroupID, "
      strSQL = strSQL & "	  @UserName, "
      strSQL = strSQL & "	  @LastUpBy, "
      strSQL = strSQL & "	  getdate()) "
      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@GroupID", rObjCLS.Group_ID)
      sqlCmd.Parameters.AddWithValue("@UserName", rObjCLS.User_ID)
      sqlCmd.Parameters.AddWithValue("@LastUpBy", rObjCLS.LastUpdated_By)
      sqlCmd.ExecuteNonQuery()

      sqlCmd.CommandType = CommandType.StoredProcedure
      sqlCmd.CommandText = "InsertMasterAudit"
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@ModifiedDate", Date.Now)
      sqlCmd.Parameters.AddWithValue("@ModifiedUser", GeneralManager.GetCurrentUserID)
      sqlCmd.Parameters.AddWithValue("@ModifiedTable", "tblUser")
      sqlCmd.Parameters.AddWithValue("@Module", "Insert")
      sqlCmd.Parameters.AddWithValue("@Remarks", "Add New Group Link User " & rObjCLS.Group_Name & " - " & rObjCLS.User_ID)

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

  Public Shared Sub DeleteUserGroupLinkComp(ByVal rObjCLS As CLS, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section delete link of User and GroupCompany record.                      ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rObjCLS.System_Code, rObjMessage)

    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction()

    Try
      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL

      '--- Delete
      strSQL = strSQL & "Delete From tblGroupLinkCompUser" & rObjCLS.Source_Table_Type & " "
      strSQL = strSQL & "Where  GroupID   = @group_id and "
      strSQL = strSQL & "       UserName  = @user_name "
      '------------------------------------------------------------------------------------------------
      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@group_id", rObjCLS.Group_ID)
      sqlCmd.Parameters.AddWithValue("@user_name", rObjCLS.User_ID)
      sqlCmd.ExecuteNonQuery()

      sqlCmd.CommandType = CommandType.StoredProcedure
      sqlCmd.CommandText = "InsertMasterAudit"
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@ModifiedDate", Date.Now)
      sqlCmd.Parameters.AddWithValue("@ModifiedUser", GeneralManager.GetCurrentUserID)
      sqlCmd.Parameters.AddWithValue("@ModifiedTable", "tblUser")
      sqlCmd.Parameters.AddWithValue("@Module", "Delete")
      sqlCmd.Parameters.AddWithValue("@Remarks", "Unlink Group " & rObjCLS.Group_ID)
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

End Class
