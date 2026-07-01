Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic

Public Class CMSDB
  Inherits BaseUserDB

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
        Return "a.[Name]"
      Case "user_name desc"
        Return "a.[Name] DESC"
      Case "email"
        Return "a.Email"
      Case "email desc"
        Return "a.Email DESC"
      Case "department"
        Return "a.Department"
      Case "department desc"
        Return "a.Department DESC"
      Case "user_group"
        Return "a.UserGroupName"
      Case "user_group desc"
        Return "a.UserGroupName DESC"
      Case Else
        Return "a.[Name]"
    End Select

  End Function

  Private Shared Function GetUserGroupTableSortBy(ByVal rStrSort As String) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section sets sorting setting for Server List.                             ---
    '-----------------------------------------------------------------------------------------

    Select Case LCase(rStrSort)
      Case "user_group_id"
        Return "UserGroupID"
      Case "user_group_id desc"
        Return "UserGroupID DESC"
      Case "user_group_name"
        Return "UserGroupName"
      Case "user_group_name desc"
        Return "UserGroupName DESC"
      Case Else
        Return "UserGroupName"
    End Select

  End Function

#End Region

#Region "Public Functions"

    Public Shared Function GetUsers(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByVal rStrUserName As String, ByVal rStrEmail As String, ByVal rStrDepartment As String, ByVal rStrUserGroup As String, ByVal rStrDeleted As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String, Optional objSystemAccess As SystemAccess = Nothing) As List(Of CMS) 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. This section bind users records.                                            ---
        '-----------------------------------------------------------------------------------------

        Dim objCMS As CMS
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim lstCMS As List(Of CMS) = New List(Of CMS)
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
            If rStrSourceTableType = GeneralManager.GetTemporaryTable Then
                strSQL = strSQL & "Select a.UserID, a.[Name], a.Email, a.Department, a.Deleted, a.UserGroupID, b.UserGroupName, a.CreatedBy, a.CreatedDate, a.ModifiedBy, a.ModifiedDate, a.Emp_ID, a.Effective_Date "
            Else
                strSQL = strSQL & "Select a.UserID, a.[Name], a.Email, a.Department, a.Deleted, a.UserGroupID, b.UserGroupName, a.CreatedBy, a.CreatedDate, a.ModifiedBy, a.ModifiedDate, a.Emp_ID "
            End If

            strSQL = strSQL & "       From cfwUser" & rStrSourceTableType & " a (NOLOCK) "
            strSQL = strSQL & "         Left Join cfwUserGroup b (NOLOCK) on a.UserGroupID = b.UserGroupID "
            strSQL = strSQL & "Where  (a.UserID = @user_id or @user_id is null) and "
            strSQL = strSQL & "       (a.[Name] like @user_name or @user_name is null) and "
            strSQL = strSQL & "       (a.Email like @email or @email is null) and "
            strSQL = strSQL & "       (a.Department like @department or @department is null) and "
            strSQL = strSQL & "       (b.UserGroupName like @user_group or @user_group is null) and "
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
            strSQL = strSQL & "       (a.Deleted = @deleted or @deleted is null) "
            strSQL = strSQL & "Order  By " & CMSDB.GetUserTableSortBy(rStrSort) & " "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@user_id", IIf(rStrUserID = "", DBNull.Value, rStrUserID))
            sqlCmd.Parameters.AddWithValue("@user_name", IIf(rStrUserName = "", DBNull.Value, "%" & rStrUserName & "%"))
            sqlCmd.Parameters.AddWithValue("@email", IIf(rStrEmail = "", DBNull.Value, "%" & rStrEmail & "%"))
            sqlCmd.Parameters.AddWithValue("@department", IIf(rStrDepartment = "", DBNull.Value, "%" & rStrDepartment & "%"))
            sqlCmd.Parameters.AddWithValue("@user_group", IIf(rStrUserGroup = "", DBNull.Value, "%" & rStrUserGroup & "%"))
            If rStrDeleted = GeneralManager.GetYesCode Then
                sqlCmd.Parameters.AddWithValue("@deleted", "1")
            ElseIf rStrDeleted = GeneralManager.GetNoCode Then
                sqlCmd.Parameters.AddWithValue("@deleted", "0")
            Else
                sqlCmd.Parameters.AddWithValue("@deleted", DBNull.Value)
            End If
            If lstEmployeeMaster.Count > 0 And GeneralManager.GetFilterData = 1 Then
                For i = 0 To lstEmployeeMaster.Count - 1
                    sqlCmd.Parameters.AddWithValue("@emp_id" & i.ToString, lstEmployeeMaster(i).Employee_ID)
                Next
            End If
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objCMS = New CMS()
                objCMS.System_Code = rStrSystemCode
                objCMS.System_Description = objSystemAccess.System_Description
                objCMS.System_CompanyName = objSystemAccess.System_CompanyName
                objCMS.User_ID = sqlReader.GetString(sqlReader.GetOrdinal("UserID"))
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Name")).Equals(DBNull.Value)) Then
                    objCMS.User_Name = sqlReader.GetString(sqlReader.GetOrdinal("Name"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Email")).Equals(DBNull.Value)) Then
                    objCMS.Email = sqlReader.GetString(sqlReader.GetOrdinal("Email"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Emp_ID")).Equals(DBNull.Value)) Then
                    objCMS.Employee_ID = sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Department")).Equals(DBNull.Value)) Then
                    objCMS.Department = sqlReader.GetString(sqlReader.GetOrdinal("Department"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Deleted")).Equals(DBNull.Value)) Then
                    objCMS.Deleted = sqlReader.GetBoolean(sqlReader.GetOrdinal("Deleted"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("UserGroupID")).Equals(DBNull.Value)) Then
                    objCMS.User_Group_ID = sqlReader.GetString(sqlReader.GetOrdinal("UserGroupID"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("UserGroupName")).Equals(DBNull.Value)) Then
                    objCMS.User_Group_Name = sqlReader.GetString(sqlReader.GetOrdinal("UserGroupName"))
                End If
                If rStrSourceTableType = GeneralManager.GetTemporaryTable Then
                    If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Effective_Date")).Equals(DBNull.Value)) Then
                        objCMS.Effective_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
                        objCMS.Effective_Time = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetTimeEntryFormatConfig)
                    End If
                End If
                lstCMS.Add(objCMS)
            End While
            sqlReader.Close()

            If rStrSourceTableType = GeneralManager.GetTemporaryTable() Then
                'Dim objApproval As Approval
                For i = 0 To lstCMS.Count - 1
                    objCMS = lstCMS(i)
                    'objApproval = ApprovalManager.GetApprovalStatus(rStrSystemCode, objCMS.User_ID, rObjMessage)
                    'objCMS.Approval_Status = objApproval.Status
                    'objCMS.Approval_Status_Desc = objApproval.Status_Desc
                    'objCMS.Approver1_Remark = ""
                    'If objApproval.Approver1_Remark <> "" Then
                    '  objCMS.Approver1_Remark = objCMS.Approver1_Remark & objApproval.Approver1_ByName & ": " & objApproval.Approver1_Remark & "<br />"
                    'End If
                    'If objApproval.Approver2_Remark <> "" Then
                    '  objCMS.Approver1_Remark = objCMS.Approver1_Remark & objApproval.Approver2_ByName & ": " & objApproval.Approver2_Remark & "<br />"
                    'End If
                    objCMS.Source_Table_Type = GeneralManager.GetTemporaryTable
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

        Return lstCMS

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
      strSQL = strSQL & "select a.UserGroupName, b.UserID, 1 as Selected "
      strSQL = strSQL & "     from cfwUserGroup  as a "
      strSQL = strSQL & "     LEFT OUTER JOIN cfwUser" & rStrSourceTableType & " as b on a.UserGroupID = b.UserGroupID "
      strSQL = strSQL & "UNION "
      strSQL = strSQL & "Select a.UserGroupName, b.UserID, 0 as Selected  "
      strSQL = strSQL & "     from cfwUserGroup  as a, cfwUser" & rStrSourceTableType & " as b "
      strSQL = strSQL & "     where a.UserGroupID not in (select UserGroupID from cfwUser" & rStrSourceTableType & " where UserID = @user_id) "
      strSQL = strSQL & ") as Result "
      strSQL = strSQL & " Where UserID = @user_id "
      strSQL = strSQL & " order by UserID, UserGroupName "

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

  Public Shared Function GetUser(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject) As CMS 'ok

    '-----------------------------------------------------------------------------------------
    '---  1. This section bind User records.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim objCMS As CMS = New CMS()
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
      If rStrSourceTableType = GeneralManager.GetTemporaryTable Then
        strSQL = strSQL & "Select a.UserID, a.Password, a.[Name], a.Email, a.Department, a.Deleted, a.UserGroupID, b.UserGroupName, a.CreatedBy, a.CreatedDate, a.ModifiedBy, a.ModifiedDate, a.Emp_ID, a.Effective_Date "
      Else
        strSQL = strSQL & "Select a.UserID, a.Password, a.[Name], a.Email, a.Department, a.Deleted, a.UserGroupID, b.UserGroupName, a.CreatedBy, a.CreatedDate, a.ModifiedBy, a.ModifiedDate, a.Emp_ID "
      End If

      strSQL = strSQL & "From   cfwUser" & rStrSourceTableType & " a (NOLOCK) "
      strSQL = strSQL & "         Left Join cfwUserGroup b (NOLOCK) ON a.UserGroupID = b.UserGroupID "
      strSQL = strSQL & "Where  (a.UserID = @user_id ) "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@user_id", rStrUserID)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objCMS = New CMS()
        objCMS.System_Code = rStrSystemCode
        objCMS.System_Description = objSystemAccess.System_Description
        objCMS.System_CompanyName = objSystemAccess.System_CompanyName
        objCMS.User_ID = sqlReader.GetString(sqlReader.GetOrdinal("UserID"))
        objCMS.Password = sqlReader.GetString(sqlReader.GetOrdinal("Password")).Trim
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Name")).Equals(DBNull.Value)) Then
          objCMS.User_Name = sqlReader.GetString(sqlReader.GetOrdinal("Name"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Password")).Equals(DBNull.Value)) Then
          objCMS.Password = sqlReader.GetString(sqlReader.GetOrdinal("Password"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Email")).Equals(DBNull.Value)) Then
          objCMS.Email = sqlReader.GetString(sqlReader.GetOrdinal("Email"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Emp_ID")).Equals(DBNull.Value)) Then
          objCMS.Employee_ID = sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Department")).Equals(DBNull.Value)) Then
          objCMS.Department = sqlReader.GetString(sqlReader.GetOrdinal("Department"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Deleted")).Equals(DBNull.Value)) Then
          objCMS.Deleted = sqlReader.GetBoolean(sqlReader.GetOrdinal("Deleted"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("UserGroupID")).Equals(DBNull.Value)) Then
          objCMS.User_Group_ID = sqlReader.GetString(sqlReader.GetOrdinal("UserGroupID"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("UserGroupName")).Equals(DBNull.Value)) Then
          objCMS.User_Group_Name = sqlReader.GetString(sqlReader.GetOrdinal("UserGroupName"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("CreatedBy")).Equals(DBNull.Value)) Then
          objCMS.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("CreatedBy"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("CreatedDate")).Equals(DBNull.Value)) Then
          objCMS.Creation_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("CreatedDate")), GeneralManager.GetDateTimeFullFormatConfig)
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ModifiedBy")).Equals(DBNull.Value)) Then
          objCMS.LastUpdated_By = sqlReader.GetString(sqlReader.GetOrdinal("ModifiedBy"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ModifiedDate")).Equals(DBNull.Value)) Then
          objCMS.LastUpdated_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("ModifiedDate")), GeneralManager.GetDateTimeFullFormatConfig)
        End If
        If rStrSourceTableType = GeneralManager.GetTemporaryTable Then
          If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Effective_Date")).Equals(DBNull.Value)) Then
            objCMS.Effective_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
            objCMS.Effective_Time = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetTimeEntryFormatConfig)
          End If
        End If
      End While
      sqlReader.Close()

      ApprovalManager.FillApprovalStatus(objCMS, rStrSourceTableType, rObjMessage)


    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingUser"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return objCMS

  End Function

  Public Shared Sub InsertUpdateUser(ByVal rObjCMS As CMS, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section inserts/updates server record.                                  ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rObjCMS.System_Code, rObjMessage)
    rObjCMS.System_Description = objSystemAccess.System_Description
    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction()

    Try
      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL


      '--- Insert / Update

      If (rObjCMS.Action = "INSERT") Then 'INSERT
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & " Insert Into cfwUser" & rObjCMS.Source_Table_Type & " ( "
        strSQL = strSQL & "	  UserID, "
        strSQL = strSQL & "	  Password, "
        strSQL = strSQL & "	  Name, "
        strSQL = strSQL & "	  Email, "
        strSQL = strSQL & "   Emp_ID, "
        strSQL = strSQL & "	  Department, "
        strSQL = strSQL & "	  UserGroupID, "
        strSQL = strSQL & "   Deleted, "
        If rObjCMS.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          strSQL = strSQL & "   Effective_Date, "
        End If
        strSQL = strSQL & "	  CreatedDate, "
        strSQL = strSQL & "	  CreatedBy, "
        strSQL = strSQL & "	  ModifiedDate, "
        strSQL = strSQL & "	  ModifiedBy) "
        strSQL = strSQL & "Values( "
        strSQL = strSQL & "	  @UserID, "
        strSQL = strSQL & "	  @Password, "
        strSQL = strSQL & "	  @Name, "
        strSQL = strSQL & "	  @Email, "
        strSQL = strSQL & "   @EmpID, "
        strSQL = strSQL & "	  @Department, "
        strSQL = strSQL & "	  @UserGroupID, "
        strSQL = strSQL & "   @Deleted, "
        If rObjCMS.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          strSQL = strSQL & "   @Effective_Date,"
        End If
        strSQL = strSQL & "   @CreatedDate, "
        strSQL = strSQL & "	  @CreatedBy, "
        strSQL = strSQL & "   getdate(), "
        strSQL = strSQL & "	  @ModifiedBy) "
        sqlCmd.CommandText = strSQL

        '------------------------------------------------------------------------------------------------
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.AddWithValue("@UserID", rObjCMS.User_ID)
        sqlCmd.Parameters.AddWithValue("@Password", rObjCMS.Password)
        sqlCmd.Parameters.AddWithValue("@Name", rObjCMS.User_Name)
        sqlCmd.Parameters.AddWithValue("@Email", rObjCMS.Email)
        sqlCmd.Parameters.AddWithValue("@EmpID", rObjCMS.Employee_ID)
        sqlCmd.Parameters.AddWithValue("@Department", rObjCMS.Department)
        sqlCmd.Parameters.AddWithValue("@UserGroupID", rObjCMS.User_Group_ID)
        sqlCmd.Parameters.AddWithValue("@Deleted", rObjCMS.Deleted)
        sqlCmd.Parameters.AddWithValue("@CreatedBy", rObjCMS.Created_By)
        sqlCmd.Parameters.AddWithValue("@ModifiedBy", rObjCMS.LastUpdated_By)
        sqlCmd.Parameters.AddWithValue("@CreatedDate", rObjCMS.Creation_Date)
        sqlCmd.Parameters.AddWithValue("@Effective_Date", IIf(rObjCMS.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjCMS.Effective_Date & " " & rObjCMS.Effective_Time))

      Else 'UPDATE
        '------------------------------------------------------------------------------------------------
        strSQL = strSQL & "Update cfwUser" & rObjCMS.Source_Table_Type & " "
        strSQL = strSQL & "Set    Name         = @Name, "
        strSQL = strSQL & "		    Email        = @Email, "
        strSQL = strSQL & "       Emp_ID       = @EmpID, "
        strSQL = strSQL & "		    Department   = @Department, "
        strSQL = strSQL & "		    UserGroupID  = @UserGroupID, "
        strSQL = strSQL & "		    Deleted      = @Deleted, "
        If rObjCMS.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          strSQL = strSQL & "       Effective_Date  = @Effective_Date, "
        End If
        strSQL = strSQL & "		    ModifiedBy   = @ModifiedBy, "
        strSQL = strSQL & "		    ModifiedDate = getdate() "
        strSQL = strSQL & "Where  UserID       = @UserID "
        sqlCmd.CommandText = strSQL
        '------------------------------------------------------------------------------------------------
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.AddWithValue("@UserID", rObjCMS.User_ID)
        sqlCmd.Parameters.AddWithValue("@Name", rObjCMS.User_Name)
        sqlCmd.Parameters.AddWithValue("@Email", rObjCMS.Email)
        sqlCmd.Parameters.AddWithValue("@EmpID", rObjCMS.Employee_ID)
        sqlCmd.Parameters.AddWithValue("@Department", rObjCMS.Department)
        sqlCmd.Parameters.AddWithValue("@UserGroupID", rObjCMS.User_Group_ID)
        sqlCmd.Parameters.AddWithValue("@Deleted", rObjCMS.Deleted)
        sqlCmd.Parameters.AddWithValue("@ModifiedBy", rObjCMS.LastUpdated_By)
        sqlCmd.Parameters.AddWithValue("@Effective_Date", IIf(rObjCMS.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjCMS.Effective_Date & " " & rObjCMS.Effective_Time))

      End If

      sqlCmd.ExecuteNonQuery()

      trnSQL.Commit()

      BaseUserManager.InsertUpdateApplicationUser(rObjCMS)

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

  Public Shared Sub UpdateEffectiveDate(ByVal rObjCMS As BaseUser, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section inserts/updates server record.                                  ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    Dim objSystemAccess As SystemAccess
    Dim strConnString As String = rStrConnString
    If String.IsNullOrEmpty(strConnString) Then strConnString = GeneralManager.GetConnectionString

    objSystemAccess = SystemAccessManager.GetServer(rObjCMS.System_Code, strConnString, rObjMessage)
    rObjCMS.System_Description = objSystemAccess.System_Description
    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction()

    Try
      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL

      '------------------------------------------------------------------------------------------------
      strSQL = strSQL & "Update cfwUser" & rObjCMS.Source_Table_Type & " "
      strSQL = strSQL & "Set      "
      If rObjCMS.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        strSQL = strSQL & "       Effective_Date  = @Effective_Date, "
      End If
      strSQL = strSQL & "		    ModifiedBy   = @ModifiedBy, "
      strSQL = strSQL & "		    ModifiedDate = getdate() "
      strSQL = strSQL & "Where  Emp_ID       = @Emp_ID "
      sqlCmd.CommandText = strSQL
      '------------------------------------------------------------------------------------------------
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@EmpID", rObjCMS.Employee_ID)
      sqlCmd.Parameters.AddWithValue("@ModifiedBy", rObjCMS.LastUpdated_By)
      sqlCmd.Parameters.AddWithValue("@Effective_Date", IIf(rObjCMS.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjCMS.Effective_Date & " " & rObjCMS.Effective_Time))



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

  Public Shared Sub UpdateUserPassword(ByVal rObjCMS As CMS, ByRef rObjMessage As MessageObject, ByVal rBlnSendEmail As Boolean)

    '-----------------------------------------------------------------------------------------
    '---  1. This section inserts/updates server record.                                  ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rObjCMS.System_Code, rObjMessage)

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
      'sqlCmd.CommandText = "sproc_UserUpdatePassword"
      If rBlnSendEmail = False Then
        strSQL = ""
        strSQL = strSQL & "Update cfwUser "
        strSQL = strSQL & "set    Password       = @password "
        strSQL = strSQL & "Where  UserID        = @user_id "

      Else
        strSQL = ""
        strSQL = strSQL & "Update cfwUser "
        strSQL = strSQL & "set    Password       = @password, "
        strSQL = strSQL & "	      ModifiedBy    = @modified_by, "
        strSQL = strSQL & "	      ModifiedDate  = getdate() "
        strSQL = strSQL & "Where  UserID        = @user_id "

      End If
      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@password", rObjCMS.Password)
      sqlCmd.Parameters.AddWithValue("@user_id", rObjCMS.User_ID)
      sqlCmd.Parameters.AddWithValue("@modified_by", rObjCMS.LastUpdated_By)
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

  Public Shared Sub DeleteUser(ByVal rObjCMS As CMS, ByVal rMassDisabled As Boolean, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section deletes user record.                                             ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rObjCMS.System_Code, rObjMessage)

    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL

      If rObjCMS.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        '------------------------------------------------------------------------------------------------
        '--- Delete from temporary table
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "Delete cfwUser" & rObjCMS.Source_Table_Type & " "
        strSQL = strSQL & "Where  UserID  = @user_id "
        '------------------------------------------------------------------------------------------------
        sqlCmd.CommandText = strSQL
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.AddWithValue("@user_id", rObjCMS.User_ID)
        sqlCmd.ExecuteNonQuery()

      Else
        '------------------------------------------------------------------------------------------------
        '--- delete from Actual Table (Insert to Temp Table with inactive status)
        '------------------------------------------------------------------------------------------------
        rObjCMS.Deleted = True
        strSQL = ""
        strSQL = "if exists(select top 1 1 from cfwUser" & GeneralManager.GetTemporaryTable & " where UserID = @UserID) "
        strSQL = strSQL & "Delete from cfwUser" & GeneralManager.GetTemporaryTable & " where UserID = @UserID "
        strSQL = strSQL & "	Insert Into cfwUser" & GeneralManager.GetTemporaryTable & " ( "
        strSQL = strSQL & "	  UserID, "
        strSQL = strSQL & "	  Password, "
        strSQL = strSQL & "	  Name, "
        strSQL = strSQL & "	  Email, "
        strSQL = strSQL & "   Emp_ID, "
        strSQL = strSQL & "	  Department, "
        strSQL = strSQL & "	  UserGroupID, "
        strSQL = strSQL & "	  Deleted, "
        'If rObjCMS.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        strSQL = strSQL & "   Effective_Date, "
        'End If
        strSQL = strSQL & "	  CreatedDate, "
        strSQL = strSQL & "	  CreatedBy, "
        strSQL = strSQL & "	  ModifiedDate, "
        strSQL = strSQL & "	  ModifiedBy) "
        strSQL = strSQL & " Values ( "
        strSQL = strSQL & "	  @UserID, "
        strSQL = strSQL & "	  @Password, "
        strSQL = strSQL & "	  @Name, "
        strSQL = strSQL & "	  @Email, "
        strSQL = strSQL & "   @emp_id, "
        strSQL = strSQL & "	  @Department, "
        strSQL = strSQL & "	  @UserGroupID, "
        strSQL = strSQL & "   @Deleted, "
        'If rObjCMS.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        strSQL = strSQL & "   @Effective_Date,"
        'End If
        strSQL = strSQL & "	  @CreatedDate, "
        strSQL = strSQL & "	  @CreatedBy, "
        strSQL = strSQL & "	  getdate(), "
        strSQL = strSQL & "	  @ModifiedBy) "
        sqlCmd.CommandText = strSQL

        '------------------------------------------------------------------------------------------------
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.AddWithValue("@UserID", rObjCMS.User_ID)
        sqlCmd.Parameters.AddWithValue("@Password", rObjCMS.Password)
        sqlCmd.Parameters.AddWithValue("@Name", rObjCMS.User_Name)
        sqlCmd.Parameters.AddWithValue("@Email", rObjCMS.Email)
        sqlCmd.Parameters.AddWithValue("@emp_id", rObjCMS.Employee_ID)
        sqlCmd.Parameters.AddWithValue("@Department", rObjCMS.Department)
        sqlCmd.Parameters.AddWithValue("@UserGroupID", rObjCMS.User_Group_ID)
        sqlCmd.Parameters.AddWithValue("@Deleted", rObjCMS.Deleted)
        sqlCmd.Parameters.AddWithValue("@CreatedBy", rObjCMS.Created_By)
        sqlCmd.Parameters.AddWithValue("@ModifiedBy", rObjCMS.LastUpdated_By)
        sqlCmd.Parameters.AddWithValue("@CreatedDate", rObjCMS.Creation_Date)
        sqlCmd.Parameters.AddWithValue("@Effective_Date", IIf(rObjCMS.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjCMS.Effective_Date & " " & rObjCMS.Effective_Time))

        sqlCmd.ExecuteNonQuery()


      End If

      trnSQL.Commit()

      If rObjCMS.Source_Table_Type <> GeneralManager.GetTemporaryTable Then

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

  Public Shared Sub ReactivateUser(ByVal rObjCMS As CMS, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section deletes user record.                                             ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rObjCMS.System_Code, rObjMessage)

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
      'strSQL = "sproc_UserDeactivateUser"
      'sqlCmd.CommandType = CommandType.StoredProcedure

      strSQL = ""
      strSQL = strSQL & "Update cfwUser "
      strSQL = strSQL & "set    Deleted       = @deleted, "
      strSQL = strSQL & "	      ModifiedBy    = @modified_by, "
      strSQL = strSQL & "	      ModifiedDate  = getdate() "
      strSQL = strSQL & "Where  UserID        = @user_id "
      '------------------------------------------------------------------------------------------------
      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@user_id", rObjCMS.User_ID)
      sqlCmd.Parameters.AddWithValue("@deleted", 0)
      sqlCmd.Parameters.AddWithValue("@modified_by", rObjCMS.LastUpdated_By)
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
      strSQL = strSQL & "Select [Name] + '(' + Emp_ID + ')' as Description, UserID as Code "
      strSQL = strSQL & "From   cfwUser as a "
      strSQL = strSQL & strEmployeeChecking & " "
      strSQL = strSQL & "Order  By " & CMSDB.GetUserTableSortBy("") & " "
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

#Region "Public Functions (User Group)"

  Public Shared Function GetUserGroupList(ByVal rStrSystemCode As String, ByVal rIntLimitedAdminAccess As Integer, ByRef rObjMessage As MessageObject) As DataSet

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
      strSQL = "sproc_UserGetUserGroupID"
      sqlCmd.CommandType = CommandType.StoredProcedure
      '------------------------------------------------------------------------------------------------
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@Deleted", 0)
      If rIntLimitedAdminAccess <> -1 Then
        sqlCmd.Parameters.AddWithValue("@FunctionAccessMode", rIntLimitedAdminAccess)
      End If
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

  Public Shared Function GetUserGroups(ByVal rStrSystemCode As String, ByVal rStrUserGroupID As String, ByVal rStrUserGroupName As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of CMS) 'ok

    '-----------------------------------------------------------------------------------------
    '---  1. This section bind user group records.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim objCMS As CMS
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim lstCMS As List(Of CMS) = New List(Of CMS)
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
      strSQL = strSQL & "From   cfwUserGroup (NOLOCK) "
      strSQL = strSQL & "Where  (UserGroupID = @user_group_id or @user_group_id is null) and "
      strSQL = strSQL & "       (UserGroupName like @user_group_name or @user_group_name is null) "
      strSQL = strSQL & "Order  By " & CMSDB.GetUserGroupTableSortBy(rStrSort) & " "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@user_group_id", IIf(rStrUserGroupID = "", DBNull.Value, rStrUserGroupID))
      sqlCmd.Parameters.AddWithValue("@user_group_name", IIf(rStrUserGroupName = "", DBNull.Value, "%" & rStrUserGroupName & "%"))
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objCMS = New CMS()
        objCMS.System_Code = rStrSystemCode
        objCMS.System_Description = objSystemAccess.System_Description
        objCMS.System_CompanyName = objSystemAccess.System_CompanyName
        objCMS.User_Group_ID = sqlReader.GetString(sqlReader.GetOrdinal("UserGroupID"))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("UserGroupName")).Equals(DBNull.Value)) Then
          objCMS.User_Group_Name = sqlReader.GetString(sqlReader.GetOrdinal("UserGroupName"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Deleted")).Equals(DBNull.Value)) Then
          objCMS.Deleted = sqlReader.GetBoolean(sqlReader.GetOrdinal("Deleted"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("MenuAccessMode")).Equals(DBNull.Value)) Then
          objCMS.Menu_Access_Mode = sqlReader.GetInt64(sqlReader.GetOrdinal("MenuAccessMode"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("FormAccessMode")).Equals(DBNull.Value)) Then
          objCMS.Form_Access_Mode = sqlReader.GetInt64(sqlReader.GetOrdinal("FormAccessMode"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("FunctionAccessMode")).Equals(DBNull.Value)) Then
          objCMS.Function_Access_Mode = sqlReader.GetInt64(sqlReader.GetOrdinal("FunctionAccessMode"))
        End If
        lstCMS.Add(objCMS)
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

    Return lstCMS

  End Function

  Public Shared Function GetUserGroupsByAccess(ByVal rStrSystemCode As String, ByVal rIntAccess As Integer, ByRef rObjMessage As MessageObject) As List(Of CMS) 'ok

    '-----------------------------------------------------------------------------------------
    '---  1. This section bind user group records.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim objCMS As CMS
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim lstCMS As List(Of CMS) = New List(Of CMS)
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
      strSQL = strSQL & "From   cfwUserGroup (NOLOCK) "
      strSQL = strSQL & "Where  (Deleted = @deleted or @deleted is null) and "
      strSQL = strSQL & "       (@function_access_mode IS NULL OR ((@function_access_mode & FunctionAccessMode) = @function_access_mode)) "
      strSQL = strSQL & "Order  By UserGroupID "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@deleted", 0)
      sqlCmd.Parameters.AddWithValue("@function_access_mode", rIntAccess)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objCMS = New CMS()
        objCMS.System_Code = rStrSystemCode
        objCMS.System_Description = objSystemAccess.System_Description
        objCMS.System_CompanyName = objSystemAccess.System_CompanyName
        objCMS.User_Group_ID = sqlReader.GetString(sqlReader.GetOrdinal("UserGroupID"))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("UserGroupName")).Equals(DBNull.Value)) Then
          objCMS.User_Group_Name = sqlReader.GetString(sqlReader.GetOrdinal("UserGroupName"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Deleted")).Equals(DBNull.Value)) Then
          objCMS.Deleted = sqlReader.GetBoolean(sqlReader.GetOrdinal("Deleted"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("MenuAccessMode")).Equals(DBNull.Value)) Then
          objCMS.Menu_Access_Mode = sqlReader.GetInt64(sqlReader.GetOrdinal("MenuAccessMode"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("FormAccessMode")).Equals(DBNull.Value)) Then
          objCMS.Form_Access_Mode = sqlReader.GetInt64(sqlReader.GetOrdinal("FormAccessMode"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("FunctionAccessMode")).Equals(DBNull.Value)) Then
          objCMS.Function_Access_Mode = sqlReader.GetInt64(sqlReader.GetOrdinal("FunctionAccessMode"))
        End If
        lstCMS.Add(objCMS)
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

    Return lstCMS

  End Function

  Public Shared Function GetUserGroup(ByVal rStrSystemCode As String, ByVal rStrUserGroupID As String, ByRef rObjMessage As MessageObject) As CMS

    '-----------------------------------------------------------------------------------------
    '---  1. This section bind user group record.                                         ---
    '-----------------------------------------------------------------------------------------

    Dim objCMS As CMS = New CMS()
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
      strSQL = strSQL & "From   cfwUserGroup (NOLOCK) "
      strSQL = strSQL & "Where  (UserGroupID = @user_group_id )"
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@user_group_id", rStrUserGroupID)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objCMS = New CMS()
        objCMS.System_Code = rStrSystemCode
        objCMS.System_Description = objSystemAccess.System_Description
        objCMS.System_CompanyName = objSystemAccess.System_CompanyName
        objCMS.User_Group_ID = sqlReader.GetString(sqlReader.GetOrdinal("UserGroupID"))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("UserGroupName")).Equals(DBNull.Value)) Then
          objCMS.User_Group_Name = sqlReader.GetString(sqlReader.GetOrdinal("UserGroupName"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Deleted")).Equals(DBNull.Value)) Then
          objCMS.Deleted = sqlReader.GetBoolean(sqlReader.GetOrdinal("Deleted"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("MenuAccessMode")).Equals(DBNull.Value)) Then
          objCMS.Menu_Access_Mode = sqlReader.GetInt64(sqlReader.GetOrdinal("MenuAccessMode"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("FormAccessMode")).Equals(DBNull.Value)) Then
          objCMS.Form_Access_Mode = sqlReader.GetInt64(sqlReader.GetOrdinal("FormAccessMode"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("FunctionAccessMode")).Equals(DBNull.Value)) Then
          objCMS.Function_Access_Mode = sqlReader.GetInt64(sqlReader.GetOrdinal("FunctionAccessMode"))
        End If

      End While
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingUserGroup"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return objCMS

  End Function

  Public Shared Sub InsertUpdateUserGroup(ByVal rObjCMS As CMS, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section inserts/updates server record.                                  ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rObjCMS.System_Code, rObjMessage)
    rObjCMS.System_Description = objSystemAccess.System_Description
    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction()

    Try
      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL


      '--- Insert / Update

      If (rObjCMS.Action = "INSERT") Then 'INSERT
        '------------------------------------------------------------------------------------------------
        sqlCmd.CommandType = CommandType.StoredProcedure
        sqlCmd.CommandText = "sproc_UserCreateUserGroup"

        '------------------------------------------------------------------------------------------------
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.AddWithValue("@UserGroupID", rObjCMS.User_Group_ID)
        sqlCmd.Parameters.AddWithValue("@UserGroupName", rObjCMS.User_Group_Name)
        sqlCmd.Parameters.AddWithValue("@MenuAccessMode", rObjCMS.Menu_Access_Mode)
        sqlCmd.Parameters.AddWithValue("@FormAccessMode", rObjCMS.Form_Access_Mode)
        sqlCmd.Parameters.AddWithValue("@FunctionAccessMode", rObjCMS.Function_Access_Mode)
        sqlCmd.Parameters.AddWithValue("@CreatedBy", rObjCMS.Created_By)
        sqlCmd.Parameters.AddWithValue("@CreatedDate", rObjCMS.Creation_Date)
        sqlCmd.Parameters.AddWithValue("@ModifiedBy", rObjCMS.LastUpdated_By)
        sqlCmd.Parameters.AddWithValue("@ModifiedDate", Date.Now)
      Else 'UPDATE
        '------------------------------------------------------------------------------------------------
        sqlCmd.CommandType = CommandType.StoredProcedure
        sqlCmd.CommandText = "sproc_UserUpdateUserGroup"
        '------------------------------------------------------------------------------------------------
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.AddWithValue("@UserGroupID", rObjCMS.User_Group_ID)
        sqlCmd.Parameters.AddWithValue("@UserGroupName", rObjCMS.User_Group_Name)
        sqlCmd.Parameters.AddWithValue("@MenuAccessMode", rObjCMS.Menu_Access_Mode)
        sqlCmd.Parameters.AddWithValue("@FormAccessMode", rObjCMS.Form_Access_Mode)
        sqlCmd.Parameters.AddWithValue("@FunctionAccessMode", rObjCMS.Function_Access_Mode)
        sqlCmd.Parameters.AddWithValue("@Deleted", rObjCMS.Deleted)
        sqlCmd.Parameters.AddWithValue("@ModifiedBy", rObjCMS.LastUpdated_By)
        sqlCmd.Parameters.AddWithValue("@ModifiedDate", Date.Now)

      End If

      sqlCmd.ExecuteNonQuery()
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

  End Sub

#End Region

End Class
