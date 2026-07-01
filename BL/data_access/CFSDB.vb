Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic

Public Class CFSDB
  Inherits BaseUserDB

#Region "Private Functions"

  Private Shared Function GetUserTableSortBy(ByVal rStrSort As String) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section sets sorting setting for Server List.                             ---
    '-----------------------------------------------------------------------------------------

    Select Case LCase(rStrSort)
      Case "user_id"
        Return "a.UserId"
      Case "user_id desc"
        Return "a.UserId DESC"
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

    Public Shared Function GetUsers(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByVal rStrUserName As String, ByVal rStrEmail As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String, Optional objSystemAccess As SystemAccess = Nothing) As List(Of CFS) 'ok
        ', ByVal rStrNormalUser As String, ByVal rStrAdminRole As String, ByVal rStrLimitedAdmin As String, ByVal rStrUserAccessRole As String, ByVal rStrViewOnly As String, ByVal rStrToDoList As String, ByVal rStrBALess As String, ByVal rStrBAMore As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section bind users records.                                            ---
        '-----------------------------------------------------------------------------------------

        Dim objCFS As CFS
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim lstCFS As List(Of CFS) = New List(Of CFS)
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
            strSQL = strSQL & "Where  (a.UserId = @user_id or @user_id is null) and "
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
            strSQL = strSQL & "       (a.Status = @status or @status is null)  "
            'strSQL = strSQL & "       (a.DeleteRole = @admin_role or @admin_role is null) and "
            'strSQL = strSQL & "       (a.LimitedAdmin = @limited_admin or @limited_admin is null) and "
            'strSQL = strSQL & "       (a.AdminRole = @user_access_role or @user_access_role is null) and "
            'strSQL = strSQL & "       (a.ViewOnly = @view_only or @view_only is null) and "
            'strSQL = strSQL & "       (a.ToDoListCheck = @to_do_list or @to_do_list is null) and "
            'strSQL = strSQL & "       (a.BALess = @ba_less or @ba_less is null) and "
            'strSQL = strSQL & "       (a.BAMore = @ba_more or @ba_more is null) "
            strSQL = strSQL & "Order  By " & CFSDB.GetUserTableSortBy(rStrSort) & " "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@user_id", IIf(rStrUserID = "", DBNull.Value, rStrUserID))
            sqlCmd.Parameters.AddWithValue("@user_name", IIf(rStrUserName = "", DBNull.Value, "%" & rStrUserName & "%"))
            sqlCmd.Parameters.AddWithValue("@email", IIf(rStrEmail = "", DBNull.Value, "%" & rStrEmail & "%"))
            sqlCmd.Parameters.AddWithValue("@status", IIf(rStrStatus = "", DBNull.Value, rStrStatus))
            'sqlCmd.Parameters.AddWithValue("@admin_role", IIf(rStrAdminRole = "", DBNull.Value, IIf(rStrAdminRole = GeneralManager.GetYesCode, 1, 0)))
            'sqlCmd.Parameters.AddWithValue("@limited_admin", IIf(rStrLimitedAdmin = "", DBNull.Value, IIf(rStrLimitedAdmin = GeneralManager.GetYesCode, 1, 0)))
            'sqlCmd.Parameters.AddWithValue("@user_access_role", IIf(rStrUserAccessRole = "", DBNull.Value, IIf(rStrUserAccessRole = GeneralManager.GetYesCode, 1, 0)))
            'sqlCmd.Parameters.AddWithValue("@view_only", IIf(rStrViewOnly = "", DBNull.Value, IIf(rStrViewOnly = GeneralManager.GetYesCode, 1, 0)))
            'sqlCmd.Parameters.AddWithValue("@to_do_list", IIf(rStrToDoList = "", DBNull.Value, IIf(rStrToDoList = GeneralManager.GetYesCode, 1, 0)))
            'sqlCmd.Parameters.AddWithValue("@ba_less", IIf(rStrBALess = "", DBNull.Value, IIf(rStrBALess = GeneralManager.GetYesCode, 1, 0)))
            'sqlCmd.Parameters.AddWithValue("@ba_more", IIf(rStrBAMore = "", DBNull.Value, IIf(rStrBAMore = GeneralManager.GetYesCode, 1, 0)))
            If lstEmployeeMaster.Count > 0 And GeneralManager.GetFilterData = 1 Then
                For i = 0 To lstEmployeeMaster.Count - 1
                    sqlCmd.Parameters.AddWithValue("@emp_id" & i.ToString, lstEmployeeMaster(i).Employee_ID)
                Next
            End If
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objCFS = New CFS()
                objCFS.System_Code = rStrSystemCode
                objCFS.System_Description = objSystemAccess.System_Description
                objCFS.System_CompanyName = objSystemAccess.System_CompanyName
                objCFS.User_ID = sqlReader.GetString(sqlReader.GetOrdinal("UserId")).Trim
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("FullName")).Equals(DBNull.Value)) Then
                    objCFS.User_Name = sqlReader.GetString(sqlReader.GetOrdinal("FullName"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("EmailAdd")).Equals(DBNull.Value)) Then
                    objCFS.Email = sqlReader.GetString(sqlReader.GetOrdinal("EmailAdd"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Emp_ID")).Equals(DBNull.Value)) Then
                    objCFS.Employee_ID = sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Status")).Equals(DBNull.Value)) Then
                    objCFS.Status_User = sqlReader.GetString(sqlReader.GetOrdinal("Status")).Trim
                End If
                'If Not (sqlReader.GetValue(sqlReader.GetOrdinal("DeleteRole")).Equals(DBNull.Value)) Then
                '  objCFS.Delete_Role = sqlReader.GetBoolean(sqlReader.GetOrdinal("DeleteRole")))
                'End If
                'If Not (sqlReader.GetValue(sqlReader.GetOrdinal("AdminRole")).Equals(DBNull.Value)) Then
                '  objCFS.Admin_Role = sqlReader.GetBoolean(sqlReader.GetOrdinal("AdminRole")))
                'End If
                'If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ViewOnly")).Equals(DBNull.Value)) Then
                '  objCFS.View_Only = sqlReader.GetBoolean(sqlReader.GetOrdinal("ViewOnly")))
                'End If
                'If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ToDoListCheck")).Equals(DBNull.Value)) Then
                '  objCFS.To_Do_List_Check = sqlReader.GetBoolean(sqlReader.GetOrdinal("ToDoListCheck")))
                'End If
                'If Not (sqlReader.GetValue(sqlReader.GetOrdinal("BALess")).Equals(DBNull.Value)) Then
                '  objCFS.Ba_Less = sqlReader.GetBoolean(sqlReader.GetOrdinal("BALess")))
                'End If
                'If Not (sqlReader.GetValue(sqlReader.GetOrdinal("BAMore")).Equals(DBNull.Value)) Then
                '  objCFS.Ba_More = sqlReader.GetBoolean(sqlReader.GetOrdinal("BAMore")))
                'End If
                'If Not (sqlReader.GetValue(sqlReader.GetOrdinal("LimitedAdmin")).Equals(DBNull.Value)) Then
                '  objCFS.Limited_Admin = sqlReader.GetBoolean(sqlReader.GetOrdinal("LimitedAdmin")))
                'End If
                'If objCFS.Delete_Role = False And objCFS.Admin_Role = False And objCFS.Limited_Admin = False Then
                '  objCFS.Normal_Role = True
                'Else
                '  objCFS.Normal_Role = False
                'End If
                'If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ToDoListCheck")).Equals(DBNull.Value)) Then
                '  objCFS.To_Do_List_Check = sqlReader.GetBoolean(sqlReader.GetOrdinal("ToDoListCheck")))
                'End If
                'If Not (sqlReader.GetValue(sqlReader.GetOrdinal("BALess")).Equals(DBNull.Value)) Then
                '  objCFS.Ba_Less = sqlReader.GetBoolean(sqlReader.GetOrdinal("BALess")))
                'End If
                'If Not (sqlReader.GetValue(sqlReader.GetOrdinal("BAMore")).Equals(DBNull.Value)) Then
                '  objCFS.Ba_More = sqlReader.GetBoolean(sqlReader.GetOrdinal("BAMore")))
                'End If
                If rStrSourceTableType = GeneralManager.GetTemporaryTable Then
                    If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Effective_Date")).Equals(DBNull.Value)) Then
                        objCFS.Effective_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
                        objCFS.Effective_Time = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetTimeEntryFormatConfig)
                    End If
                End If
                'If rStrNormalUser <> "" Then
                '  If IIf(rStrNormalUser = GeneralManager.GetYesCode, True, False) = objCFS.Normal_Role Then
                '    lstCFS.Add(objCFS)
                '  End If
                'Else
                '  lstCFS.Add(objCFS)
                'End If
                lstCFS.Add(objCFS)
            End While
            sqlReader.Close()

            If rStrSourceTableType = GeneralManager.GetTemporaryTable() Then
                'Dim objApproval As Approval
                For i = 0 To lstCFS.Count - 1
                    objCFS = lstCFS(i)
                    'objApproval = ApprovalManager.GetApprovalStatus(rStrSystemCode, objCFS.User_ID, rObjMessage)
                    'objCFS.Approval_Status = objApproval.Status
                    'objCFS.Approval_Status_Desc = objApproval.Status_Desc
                    'objCFS.Approver1_Remark = ""
                    'If objApproval.Approver1_Remark <> "" Then
                    '  objCFS.Approver1_Remark = objCFS.Approver1_Remark & objApproval.Approver1_ByName & ": " & objApproval.Approver1_Remark & "<br />"
                    'End If
                    'If objApproval.Approver2_Remark <> "" Then
                    '  objCFS.Approver1_Remark = objCFS.Approver1_Remark & objApproval.Approver2_ByName & ": " & objApproval.Approver2_Remark & "<br />"
                    'End If
                    objCFS.Source_Table_Type = GeneralManager.GetTemporaryTable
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

        Return lstCFS

    End Function

    Public Shared Function GetUser(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject) As CFS 'ok

    '-----------------------------------------------------------------------------------------
    '---  1. This section bind User records.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim objCFS As CFS = New CFS()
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
      strSQL = strSQL & "Where  (UserId = @user_id) "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@user_id", rStrUserID)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objCFS = New CFS()
        objCFS.System_Code = rStrSystemCode
        objCFS.System_Description = objSystemAccess.System_Description
        objCFS.System_CompanyName = objSystemAccess.System_CompanyName
        objCFS.User_ID = sqlReader.GetString(sqlReader.GetOrdinal("UserId")).Trim
        objCFS.Password = sqlReader.GetString(sqlReader.GetOrdinal("Password")).Trim
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("FullName")).Equals(DBNull.Value)) Then
          objCFS.User_Name = sqlReader.GetString(sqlReader.GetOrdinal("FullName"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("EmailAdd")).Equals(DBNull.Value)) Then
          objCFS.Email = sqlReader.GetString(sqlReader.GetOrdinal("EmailAdd"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Emp_ID")).Equals(DBNull.Value)) Then
          objCFS.Employee_ID = sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Status")).Equals(DBNull.Value)) Then
          objCFS.Status_User = sqlReader.GetString(sqlReader.GetOrdinal("Status")).Trim
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("LastUserMaintenanced")).Equals(DBNull.Value)) Then
          objCFS.LastUpdated_By = sqlReader.GetString(sqlReader.GetOrdinal("LastUserMaintenanced")).Trim
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("LastDateMaintenanced")).Equals(DBNull.Value)) Then
          objCFS.LastUpdated_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("LastDateMaintenanced")), GeneralManager.GetDateTimeFullFormatConfig)
        End If
        'If Not (sqlReader.GetValue(sqlReader.GetOrdinal("DeleteRole")).Equals(DBNull.Value)) Then
        '  objCFS.Delete_Role = sqlReader.GetBoolean(sqlReader.GetOrdinal("DeleteRole"))
        'End If
        'If Not (sqlReader.GetValue(sqlReader.GetOrdinal("AdminRole")).Equals(DBNull.Value)) Then
        '  objCFS.Admin_Role = sqlReader.GetBoolean(sqlReader.GetOrdinal("AdminRole"))
        'End If
        'If Not (sqlReader.GetValue(sqlReader.GetOrdinal("LimitedAdmin")).Equals(DBNull.Value)) Then
        '  objCFS.Limited_Admin = sqlReader.GetBoolean(sqlReader.GetOrdinal("LimitedAdmin"))
        'End If
        'If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ViewOnly")).Equals(DBNull.Value)) Then
        '  objCFS.View_Only = sqlReader.GetBoolean(sqlReader.GetOrdinal("ViewOnly"))
        'End If
        'If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ToDoListCheck")).Equals(DBNull.Value)) Then
        '  objCFS.To_Do_List_Check = sqlReader.GetBoolean(sqlReader.GetOrdinal("ToDoListCheck"))
        'End If
        'If Not (sqlReader.GetValue(sqlReader.GetOrdinal("BALess")).Equals(DBNull.Value)) Then
        '  objCFS.Ba_Less = sqlReader.GetBoolean(sqlReader.GetOrdinal("BALess"))
        'End If
        'If Not (sqlReader.GetValue(sqlReader.GetOrdinal("BAMore")).Equals(DBNull.Value)) Then
        '  objCFS.Ba_More = sqlReader.GetBoolean(sqlReader.GetOrdinal("BAMore"))
        'End If
        If rStrSourceTableType = GeneralManager.GetTemporaryTable Then
          If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Effective_Date")).Equals(DBNull.Value)) Then
            objCFS.Effective_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
            objCFS.Effective_Time = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetTimeEntryFormatConfig)
          End If
        End If
      End While
      sqlReader.Close()

      ApprovalManager.FillApprovalStatus(objCFS, rStrSourceTableType, rObjMessage)

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingUser"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return objCFS

  End Function

  Public Shared Sub InsertUpdateUser(ByVal rObjCFS As CFS, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section inserts/updates server record.                                  ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rObjCFS.System_Code, rObjMessage)
    rObjCFS.System_Description = objSystemAccess.System_Description
    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction()

    Try
      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL


      '--- Insert / Update

      If (rObjCFS.Action = "INSERT") Then 'INSERT
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "	Insert Into tblUser" & rObjCFS.Source_Table_Type & " ( "
        strSQL = strSQL & "	  UserId, "
        strSQL = strSQL & "	  Password, "
        strSQL = strSQL & "	  EmailAdd, "
        strSQL = strSQL & "   Emp_ID, "
        'strSQL = strSQL & "	  AdminRole, "
        strSQL = strSQL & "	  FullName, "
        'strSQL = strSQL & "	  ViewOnly, "
        strSQL = strSQL & "	  LastDateMaintenanced, "
        strSQL = strSQL & "	  LastUserMaintenanced, "
        strSQL = strSQL & "	  OnlineCheck, "
        ' strSQL = strSQL & "	  DeleteRole, "
        ' strSQL = strSQL & "	  ToDoListCheck, "
        'strSQL = strSQL & "	  BALess, "
        ' strSQL = strSQL & "	  BAMore, "
        If rObjCFS.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          strSQL = strSQL & "   Effective_Date, "
        End If
        strSQL = strSQL & "	  Status) "
        'strSQL = strSQL & "	  LimitedAdmin) "
        strSQL = strSQL & " Values ("
        strSQL = strSQL & "	  @UserId,"
        strSQL = strSQL & "	  @Password, "
        strSQL = strSQL & "	  @EmailAdd, "
        strSQL = strSQL & "   @Emp_id, "
        'strSQL = strSQL & "	  @AdminRole, "
        strSQL = strSQL & "	  @FullName, "
        'strSQL = strSQL & "	  @ViewOnly, "
        strSQL = strSQL & "	  getdate(), "
        strSQL = strSQL & "	  @LastUserMaintenanced, "
        strSQL = strSQL & "	  @OnlineCheck, "
        'strSQL = strSQL & "	  @DeleteRole, "
        'strSQL = strSQL & "	  @ToDoListCheck, "
        'strSQL = strSQL & "	  @BALess, "
        'strSQL = strSQL & "	  @BAMore, "
        If rObjCFS.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          strSQL = strSQL & "   @Effective_Date,"
        End If
        strSQL = strSQL & "	  @Status) "

        'strSQL = strSQL & "	  @LimitedAdmin) "
        sqlCmd.CommandText = strSQL

        '------------------------------------------------------------------------------------------------
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.AddWithValue("@UserId", rObjCFS.User_ID)
        sqlCmd.Parameters.AddWithValue("@Password", rObjCFS.Password)
        sqlCmd.Parameters.AddWithValue("@FullName", rObjCFS.User_Name)
        sqlCmd.Parameters.AddWithValue("@EmailAdd", rObjCFS.Email)
        sqlCmd.Parameters.AddWithValue("@Emp_id", rObjCFS.Employee_ID)
        'sqlCmd.Parameters.AddWithValue("@AdminRole", rObjCFS.Admin_Role)
        sqlCmd.Parameters.AddWithValue("@OnlineCheck", False)
        sqlCmd.Parameters.AddWithValue("@LastUserMaintenanced", rObjCFS.LastUpdated_By)
        'sqlCmd.Parameters.AddWithValue("@ViewOnly", rObjCFS.View_Only)
        'sqlCmd.Parameters.AddWithValue("@DeleteRole", rObjCFS.Delete_Role)
        'sqlCmd.Parameters.AddWithValue("@ToDoListCheck", rObjCFS.To_Do_List_Check)
        'sqlCmd.Parameters.AddWithValue("@BALess", rObjCFS.Ba_Less)
        'sqlCmd.Parameters.AddWithValue("@BAMore", rObjCFS.Ba_More)
        sqlCmd.Parameters.AddWithValue("@Status", rObjCFS.Status_User)
        sqlCmd.Parameters.AddWithValue("@Effective_Date", IIf(rObjCFS.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjCFS.Effective_Date & " " & rObjCFS.Effective_Time))
        'sqlCmd.Parameters.AddWithValue("@LimitedAdmin", rObjCFS.Limited_Admin)
      Else 'UPDATE
        '------------------------------------------------------------------------------------------------
        strSQL = strSQL & "Update tblUser" & rObjCFS.Source_Table_Type & " "
        strSQL = strSQL & "Set    EmailAdd              = @EmailAdd, "
        strSQL = strSQL & "       Emp_ID                = @Emp_id, "
        'strSQL = strSQL & "		    DeleteRole            = @DeleteRole, "
        'strSQL = strSQL & "		    AdminRole             = @AdminRole, "
        strSQL = strSQL & "		    FullName              = @FullName, "
        'strSQL = strSQL & "		    ViewOnly              = @ViewOnly, "
        strSQL = strSQL & "	      LastUserMaintenanced  = @LastUpBy, "
        strSQL = strSQL & "	      LastDateMaintenanced  = getdate(), "
        'strSQL = strSQL & "	      ToDoListCheck         = @ToDoListCheck, "
        ' strSQL = strSQL & "	      BALess                = @BALess, "
        'strSQL = strSQL & "	      BAMore                = @BAMore, "
        If rObjCFS.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          strSQL = strSQL & "       Effective_Date  = @Effective_Date, "
        End If
        strSQL = strSQL & "	      Status                = @Status "
        'strSQL = strSQL & "	      LimitedAdmin          = @LimitedAdmin "
        strSQL = strSQL & "Where  UserID                = @UserID "
        sqlCmd.CommandText = strSQL
        '------------------------------------------------------------------------------------------------
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.AddWithValue("@UserId", rObjCFS.User_ID)
        sqlCmd.Parameters.AddWithValue("@FullName", rObjCFS.User_Name)
        sqlCmd.Parameters.AddWithValue("@EmailAdd", rObjCFS.Email)
        sqlCmd.Parameters.AddWithValue("@Emp_id", rObjCFS.Employee_ID)
        sqlCmd.Parameters.AddWithValue("@LastUpBy", rObjCFS.LastUpdated_By)
        'sqlCmd.Parameters.AddWithValue("@ViewOnly", rObjCFS.View_Only)
        'sqlCmd.Parameters.AddWithValue("@DeleteRole", rObjCFS.Delete_Role)
        'sqlCmd.Parameters.AddWithValue("@AdminRole", rObjCFS.Admin_Role)
        'sqlCmd.Parameters.AddWithValue("@ToDoListCheck", rObjCFS.To_Do_List_Check)
        'sqlCmd.Parameters.AddWithValue("@BALess", rObjCFS.Ba_Less)
        'sqlCmd.Parameters.AddWithValue("@BAMore", rObjCFS.Ba_More)
        sqlCmd.Parameters.AddWithValue("@Status", rObjCFS.Status_User)
        sqlCmd.Parameters.AddWithValue("@Effective_Date", IIf(rObjCFS.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjCFS.Effective_Date & " " & rObjCFS.Effective_Time))
        'sqlCmd.Parameters.AddWithValue("@LimitedAdmin", rObjCFS.Limited_Admin)
      End If

      sqlCmd.ExecuteNonQuery()

      If rObjCFS.Source_Table_Type = "" Then
        If (rObjCFS.Action = "INSERT") Then
          sqlCmd.CommandType = CommandType.StoredProcedure
          sqlCmd.CommandText = "InsertMasterAudit"
          sqlCmd.Parameters.Clear()
          sqlCmd.Parameters.AddWithValue("@ModifiedDate", Date.Now)
          sqlCmd.Parameters.AddWithValue("@ModifiedUser", GeneralManager.GetCurrentUserID)
          sqlCmd.Parameters.AddWithValue("@ModifiedTable", "tblUser")
          sqlCmd.Parameters.AddWithValue("@Module", "Insert")
          sqlCmd.Parameters.AddWithValue("@Remarks", "Create New User - " & rObjCFS.User_Name)
        Else
          sqlCmd.CommandType = CommandType.StoredProcedure
          sqlCmd.CommandText = "InsertMasterAudit"
          sqlCmd.Parameters.Clear()
          sqlCmd.Parameters.AddWithValue("@ModifiedDate", Date.Now)
          sqlCmd.Parameters.AddWithValue("@ModifiedUser", GeneralManager.GetCurrentUserID)
          sqlCmd.Parameters.AddWithValue("@ModifiedTable", "tblUser")
          sqlCmd.Parameters.AddWithValue("@Module", "Edit")
          sqlCmd.Parameters.AddWithValue("@Remarks", "Update User - " & rObjCFS.User_Name)
        End If
        sqlCmd.ExecuteNonQuery()
      End If

      trnSQL.Commit()

      BaseUserManager.InsertUpdateApplicationUser(rObjCFS)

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

  Public Shared Sub UpdateEffectiveDate(ByVal rObjCFS As BaseUser, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section inserts/updates server record.                                  ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    Dim objSystemAccess As SystemAccess
    Dim strConnString As String = rStrConnString
    If String.IsNullOrEmpty(strConnString) Then strConnString = GeneralManager.GetConnectionString

    objSystemAccess = SystemAccessManager.GetServer(rObjCFS.System_Code, strConnString, rObjMessage)
    rObjCFS.System_Description = objSystemAccess.System_Description
    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction()

    Try
      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL


      strSQL = strSQL & "Update tblUser" & rObjCFS.Source_Table_Type & " "
      strSQL = strSQL & "Set    LastDateMaintenanced  = getdate(), "
      strSQL = strSQL & "	      LastUserMaintenanced  = @LastUpBy, "
      If rObjCFS.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        strSQL = strSQL & "       Effective_Date  = @Effective_Date "
      End If
      strSQL = strSQL & "Where  Emp_ID                = @Emp_id "
      sqlCmd.CommandText = strSQL
      '------------------------------------------------------------------------------------------------
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@Emp_id", rObjCFS.Employee_ID)
      sqlCmd.Parameters.AddWithValue("@LastUpBy", rObjCFS.LastUpdated_By)
      sqlCmd.Parameters.AddWithValue("@Effective_Date", IIf(rObjCFS.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjCFS.Effective_Date & " " & rObjCFS.Effective_Time))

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

  Public Shared Sub UpdateUserPassword(ByVal rObjCFS As CFS, ByRef rObjMessage As MessageObject, ByVal rBlnSendEmail As Boolean)

    '-----------------------------------------------------------------------------------------
    '---  1. This section inserts/updates server record.                                  ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rObjCFS.System_Code, rObjMessage)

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
        strSQL = strSQL & "Set    Password          = @password "
        strSQL = strSQL & "Where  UserID            = @user_id "
      Else
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "Update tblUser "
        strSQL = strSQL & "Set    Password              = @password, "
        strSQL = strSQL & "       LastUserMaintenanced  = @lastupdated_by, "
        strSQL = strSQL & "       LastDateMaintenanced  = getdate() "
        strSQL = strSQL & "Where  UserID                = @user_id "
        '------------------------------------------------------------------------------------------------

      End If
      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@password", rObjCFS.Password)
      sqlCmd.Parameters.AddWithValue("@user_id", rObjCFS.User_ID)
      sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjCFS.LastUpdated_By)
      sqlCmd.ExecuteNonQuery()

      If rBlnSendEmail = True Then
        sqlCmd.CommandType = CommandType.StoredProcedure
        sqlCmd.CommandText = "InsertMasterAudit"
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.AddWithValue("@ModifiedDate", Date.Now)
        sqlCmd.Parameters.AddWithValue("@ModifiedUser", GeneralManager.GetCurrentUserID)
        sqlCmd.Parameters.AddWithValue("@ModifiedTable", "tblUser")
        sqlCmd.Parameters.AddWithValue("@Module", "Edit")
        sqlCmd.Parameters.AddWithValue("@Remarks", "Reset Password For User - " & rObjCFS.User_Name)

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

  Public Shared Sub DeleteUser(ByVal rObjCFS As CFS, ByVal rMassDisabled As Boolean, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section deletes user record.                                             ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rObjCFS.System_Code, rObjMessage)

    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL

      If rObjCFS.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        '------------------------------------------------------------------------------------------------
        '--- Delete User Head
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "Delete tblUser" & rObjCFS.Source_Table_Type & " "
        strSQL = strSQL & "Where  UserId   = @user_id "
        '------------------------------------------------------------------------------------------------
        sqlCmd.CommandText = strSQL
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.AddWithValue("@user_id", rObjCFS.User_ID)
        sqlCmd.ExecuteNonQuery()

        strSQL = ""
        strSQL = strSQL & "Delete tblRoleUser" & rObjCFS.Source_Table_Type & " "
        strSQL = strSQL & "Where  UserId   = @user_id "
        '------------------------------------------------------------------------------------------------
        sqlCmd.CommandText = strSQL
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.AddWithValue("@user_id", rObjCFS.User_ID)
        sqlCmd.ExecuteNonQuery()
      Else

        '------------------------------------------------------------------------------------------------
        '--- delete from Actual Table (Insert to Temp Table with inactive status)
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = "if exists(select top 1 1 from tblUser" & GeneralManager.GetTemporaryTable & " where UserId = @UserId) "
        strSQL = strSQL & "Delete from tblUser" & GeneralManager.GetTemporaryTable & " where UserId = @UserId "
        strSQL = strSQL & "	Insert Into tblUser" & GeneralManager.GetTemporaryTable & " ( "
        strSQL = strSQL & "	  UserId, "
        strSQL = strSQL & "	  Password, "
        strSQL = strSQL & "	  EmailAdd, "
        strSQL = strSQL & "   Emp_ID, "
        'strSQL = strSQL & "	  AdminRole, "
        strSQL = strSQL & "	  FullName, "
        'strSQL = strSQL & "	  ViewOnly, "
        strSQL = strSQL & "	  LastDateMaintenanced, "
        strSQL = strSQL & "	  LastUserMaintenanced, "
        strSQL = strSQL & "	  OnlineCheck, "
        'strSQL = strSQL & "	  DeleteRole, "
        'strSQL = strSQL & "	  ToDoListCheck, "
        'strSQL = strSQL & "	  BALess, "
        'strSQL = strSQL & "	  BAMore, "
        'If rObjCFS.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        strSQL = strSQL & "   Effective_Date, "
        'End If
        strSQL = strSQL & "	  Status) "
        'strSQL = strSQL & "	  LimitedAdmin) "
        strSQL = strSQL & " Values ( "
        strSQL = strSQL & "	  @UserId, "
        strSQL = strSQL & "	  @Password, "
        strSQL = strSQL & "	  @EmailAdd, "
        strSQL = strSQL & "   @emp_id, "
        'strSQL = strSQL & "	  @AdminRole, "
        strSQL = strSQL & "	  @FullName, "
        'strSQL = strSQL & "	  @ViewOnly, "
        strSQL = strSQL & "	  getdate(), "
        strSQL = strSQL & "	  @LastUserMaintenanced, "
        strSQL = strSQL & "	  @OnlineCheck, "
        'strSQL = strSQL & "	  @DeleteRole, "
        'strSQL = strSQL & "	  @ToDoListCheck,"
        'strSQL = strSQL & "	  @BALess, "
        'strSQL = strSQL & "	  @BAMore, "
        'If rObjCFS.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        strSQL = strSQL & "   @Effective_Date,"
        'End If
        strSQL = strSQL & "	  @Status) "
        'strSQL = strSQL & "	  @LimitedAdmin)"
        sqlCmd.CommandText = strSQL

        '------------------------------------------------------------------------------------------------
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.AddWithValue("@UserId", rObjCFS.User_ID)
        sqlCmd.Parameters.AddWithValue("@Password", rObjCFS.Password)
        sqlCmd.Parameters.AddWithValue("@FullName", rObjCFS.User_Name)
        sqlCmd.Parameters.AddWithValue("@EmailAdd", rObjCFS.Email)
        sqlCmd.Parameters.AddWithValue("@emp_id", rObjCFS.Employee_ID)
        'sqlCmd.Parameters.AddWithValue("@AdminRole", rObjCFS.Admin_Role)
        sqlCmd.Parameters.AddWithValue("@OnlineCheck", False)
        sqlCmd.Parameters.AddWithValue("@LastUserMaintenanced", rObjCFS.LastUpdated_By)
        'sqlCmd.Parameters.AddWithValue("@ViewOnly", rObjCFS.View_Only)
        'sqlCmd.Parameters.AddWithValue("@DeleteRole", rObjCFS.Delete_Role)
        'sqlCmd.Parameters.AddWithValue("@ToDoListCheck", rObjCFS.To_Do_List_Check)
        'sqlCmd.Parameters.AddWithValue("@BALess", rObjCFS.Ba_Less)
        'sqlCmd.Parameters.AddWithValue("@BAMore", rObjCFS.Ba_More)
        sqlCmd.Parameters.AddWithValue("@Status", "Inactive")
        'sqlCmd.Parameters.AddWithValue("@LimitedAdmin", rObjCFS.Limited_Admin)
        sqlCmd.Parameters.AddWithValue("@Effective_Date", IIf(rObjCFS.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjCFS.Effective_Date & " " & rObjCFS.Effective_Time))
        sqlCmd.ExecuteNonQuery()

        '------------------------------------------------------------------------------------------------
        '-----Delete User Group Temp table
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = "if exists(select top 1 1 from tblRoleUser" & GeneralManager.GetTemporaryTable & " where UserID = @UserID) "
        strSQL = strSQL & "Delete from tblRoleUser" & GeneralManager.GetTemporaryTable & " where UserID = @UserID "
        sqlCmd.CommandText = strSQL
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.AddWithValue("@UserID", rObjCFS.User_ID)
        sqlCmd.ExecuteNonQuery()
        
      End If

      sqlCmd.CommandType = CommandType.StoredProcedure
      sqlCmd.CommandText = "InsertMasterAudit"
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@ModifiedDate", Date.Now)
      sqlCmd.Parameters.AddWithValue("@ModifiedUser", GeneralManager.GetCurrentUserID)
      sqlCmd.Parameters.AddWithValue("@ModifiedTable", "tblUser")
      sqlCmd.Parameters.AddWithValue("@Module", "Delete")
      sqlCmd.Parameters.AddWithValue("@Remarks", "Delete User - " & rObjCFS.User_ID)
      sqlCmd.ExecuteNonQuery()

      trnSQL.Commit()
      If rObjCFS.Source_Table_Type <> GeneralManager.GetTemporaryTable Then


        Dim lstCFSRole As List(Of CFS) = New List(Of CFS)
        Dim objCFSRole As CFS = Nothing
        lstCFSRole = CFSManager.GetUserRoles(rObjCFS.System_Code, "", rObjCFS.User_ID, rObjMessage)
        For Each objCFSRole In lstCFSRole
          objCFSRole.Source_Table_Type = GeneralManager.GetTemporaryTable
          'rObjMessage = IFUNDManager.InsertUserGroupLinkComp(objCompany)
          CFSDB.InsertUserRole(objCFSRole, rObjMessage)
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

  Public Shared Sub ReactivateUser(ByVal rObjCFS As CFS, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section deletes user record.                                             ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rObjCFS.System_Code, rObjMessage)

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
      strSQL = strSQL & "set    Status  = 'Active', "
      strSQL = strSQL & "       LastUserMaintenanced  = @lastupdated_by, "
      strSQL = strSQL & "       LastDateMaintenanced  = getdate() "
      strSQL = strSQL & "Where  UserId  = @user_id "
      '------------------------------------------------------------------------------------------------
      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@user_id", rObjCFS.User_ID)
      sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjCFS.LastUpdated_By)
      sqlCmd.ExecuteNonQuery()

      sqlCmd.CommandType = CommandType.StoredProcedure
      sqlCmd.CommandText = "InsertMasterAudit"
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@ModifiedDate", Date.Now)
      sqlCmd.Parameters.AddWithValue("@ModifiedUser", GeneralManager.GetCurrentUserID)
      sqlCmd.Parameters.AddWithValue("@ModifiedTable", "tblUser")
      sqlCmd.Parameters.AddWithValue("@Module", "Edit")
      sqlCmd.Parameters.AddWithValue("@Remarks", "Reactivate User - " & rObjCFS.User_ID)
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
      strSQL = strSQL & "Order  By " & CFSDB.GetUserTableSortBy("") & " "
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

#Region "Public Methods (Role)"
  Public Shared Function GetRoleGroupNameList(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject) As DataSet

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
            'strSQL = ""
            'strSQL = strSQL & "Select RoleGroupNameID as Code, RoleGroupName as Description "
            'strSQL = strSQL & "From   tblRoleGroupName "
            'strSQL = strSQL & "Order  By RoleGroupName "
            '------------------------------------------------------------------------------------------------


            strSQL = <string>
        Select RoleGroupNameID as Code, RoleGroupName as Description,
        <%= IIf(StandardUserDB.CheckColumnExists(rStrSystemCode, "tblRoleGroupName", "Description_Local", rObjMessage), "Description_Local", "''") %> as Remark
        FROM tblRoleGroupName
        Order  By RoleGroupName

      </string>.Value()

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

  Public Shared Function GetUserRoles(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject) As List(Of CFS) 'ok
    '
    '-----------------------------------------------------------------------------------------
    '---  1. This section bind users records.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim objCFS As CFS
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim lstCFS As List(Of CFS) = New List(Of CFS)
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
            strSQL = strSQL & "Select a.RoleGroupNameID as Code, b.RoleGroupName as Description, b.Description_Local AS Remark "
            strSQL = strSQL & "From   tblRoleUser" & rStrSourceTableType & " a "
      strSQL = strSQL & "        Left Join tblRoleGroupName b on a.RoleGroupNameID = b.RoleGroupNameID "
      strSQL = strSQL & "WHERE  a.UserID = @user_id "
      strSQL = strSQL & "Order  By b.RoleGroupName "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@user_id", rStrUserID)

      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objCFS = New CFS()
        objCFS.System_Code = rStrSystemCode
        objCFS.User_ID = rStrUserID
        objCFS.User_Role_Id = sqlReader.GetInt32(sqlReader.GetOrdinal("Code"))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Description")).Equals(DBNull.Value)) Then
            objCFS.User_Role_Name = sqlReader.GetString(sqlReader.GetOrdinal("Description"))
        End If

        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Remark")).Equals(DBNull.Value)) Then
            objCFS.User_Role_Remark = sqlReader.GetString(sqlReader.GetOrdinal("Remark"))
        End If

        lstCFS.Add(objCFS)
      End While
      sqlReader.Close()



    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingUsers"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return lstCFS

  End Function

  Public Shared Function GetUserRoleList(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject) As DataSet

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
      strSQL = strSQL & "Select a.RoleGroupNameID as Code, b.RoleGroupName as Description, b.Description_Local AS Remark "
      strSQL = strSQL & "From   tblRoleUser" & rStrSourceTableType & " a "
      strSQL = strSQL & "        Left Join tblRoleGroupName b on a.RoleGroupNameID = b.RoleGroupNameID "
      strSQL = strSQL & "WHERE  a.UserID = @user_id "
      strSQL = strSQL & "Order  By b.RoleGroupName "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@user_id", rStrUserID)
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

  Public Shared Sub InsertUserRole(ByVal rObjCFS As CFS, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section inserts/updates server record.                                  ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rObjCFS.System_Code, rObjMessage)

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
      strSQL = strSQL & " INSERT INTO tblRoleUser" & rObjCFS.Source_Table_Type & " ( "
      strSQL = strSQL & "	  UserID, "
      strSQL = strSQL & "	  RoleGroupNameID, "
      strSQL = strSQL & "	  CreateBy, "
      strSQL = strSQL & "	  CreateDate, "
      strSQL = strSQL & "	  LastUpBy, "
      strSQL = strSQL & "	  LastUpDate) "
      strSQL = strSQL & " VALUES ( "
      strSQL = strSQL & "	  @UserID, "
      strSQL = strSQL & "	  @RoleGroupNameID, "
      strSQL = strSQL & "	  @CreateBy, "
      strSQL = strSQL & "	  @CreateDate, "
      strSQL = strSQL & "	  @LastUpBy, "
      strSQL = strSQL & "	  @LastUpDate) "
      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@UserID", rObjCFS.User_ID)
      sqlCmd.Parameters.AddWithValue("@RoleGroupNameID", rObjCFS.User_Role_Id)
      sqlCmd.Parameters.AddWithValue("@CreateBy", rObjCFS.Created_By)
      sqlCmd.Parameters.AddWithValue("@CreateDate", Date.Now)
      sqlCmd.Parameters.AddWithValue("@LastUpBy", rObjCFS.LastUpdated_By)
      sqlCmd.Parameters.AddWithValue("@LastUpDate", Date.Now)
      sqlCmd.ExecuteNonQuery()

      sqlCmd.CommandType = CommandType.StoredProcedure
      sqlCmd.CommandText = "InsertMasterAudit"
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@ModifiedDate", Date.Now)
      sqlCmd.Parameters.AddWithValue("@ModifiedUser", GeneralManager.GetCurrentUserID)
      sqlCmd.Parameters.AddWithValue("@ModifiedTable", "tblUser" & rObjCFS.Source_Table_Type)
      sqlCmd.Parameters.AddWithValue("@Module", "Insert")
      sqlCmd.Parameters.AddWithValue("@Remarks", "Add New Group Link User - " & rObjCFS.User_Role_Name & " - " & rObjCFS.User_ID)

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

  Public Shared Sub DeleteUserRoles(ByVal rStrCompanyCode As String, ByVal rStrSystemCode As String, ByVal rStrUserID As String, ByVal rStrSourceTableType As String, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section deletes externalapp user role records by user id.                ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""
    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL

      If rStrSourceTableType = GeneralManager.GetTemporaryTable Then
        '------------------------------------------------------------------------------------------------
        '--- Delete User Role from Temp table
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "Delete From tblRoleUser" & GeneralManager.GetTemporaryTable & " "
        strSQL = strSQL & "Where  UserID            = @user_id "

        '------------------------------------------------------------------------------------------------
      Else
        '------------------------------------------------------------------------------------------------
        '--- Insert to Temp Table from Actual Table
        '------------------------------------------------------------------------------------------------


        strSQL = ""
        strSQL = strSQL & "Insert Into tblRoleUser" & GeneralManager.GetTemporaryTable & " "
        strSQL = strSQL & "Select * From tblRoleUser "
        strSQL = strSQL & "Where UserID         = @user_id "
        '------------------------------------------------------------------------------------------------
      End If

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@system_code", rStrSystemCode)
      sqlCmd.Parameters.AddWithValue("@user_id", rStrUserID)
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


  Public Shared Sub DeleteUserRole(ByVal rObjCFS As CFS, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section delete link of User and GroupCompany record.                      ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rObjCFS.System_Code, rObjMessage)

    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction()

    Try
      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL

      '--- Delete
      strSQL = strSQL & "Delete From tblRoleUser" & rObjCFS.Source_Table_Type & " "
      strSQL = strSQL & "Where  RoleGroupNameID   = @group_id and "
      strSQL = strSQL & "       UserID            = @user_id "
      '------------------------------------------------------------------------------------------------
      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@group_id", rObjCFS.User_Role_Id)
      sqlCmd.Parameters.AddWithValue("@user_id", rObjCFS.User_ID)
      sqlCmd.ExecuteNonQuery()

      sqlCmd.CommandType = CommandType.StoredProcedure
      sqlCmd.CommandText = "InsertMasterAudit"
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@ModifiedDate", Date.Now)
      sqlCmd.Parameters.AddWithValue("@ModifiedUser", GeneralManager.GetCurrentUserID)
      sqlCmd.Parameters.AddWithValue("@ModifiedTable", "tblUser" & rObjCFS.Source_Table_Type)
      sqlCmd.Parameters.AddWithValue("@Module", "Delete")
      sqlCmd.Parameters.AddWithValue("@Remarks", "Unlink Group from User - " & rObjCFS.User_Role_Name & " - " & rObjCFS.User_ID)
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
