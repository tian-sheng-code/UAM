Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Linq

Imports Microsoft.VisualBasic

Public Class UMDB
  Inherits BaseUserDB

#Region "Private Functions"

  Private Shared Function GetUserTableSortBy(ByVal rStrSort As String) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section sets sorting setting.                                             ---
    '-----------------------------------------------------------------------------------------

    Select Case rStrSort
      Case ""
        Return "UserName"

      Case Else
        Return rStrSort
    End Select

  End Function

#End Region

#Region "User Public Functions"

    Public Shared Function GetUsers(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrLoginUserID As String, ByVal rStrUserName As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String, Optional objSystemAccess As SystemAccess = Nothing) As List(Of UM)

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds user records.                                              ---
        '-----------------------------------------------------------------------------------------

        Dim objUser As UM
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim lstUser As List(Of UM) = New List(Of UM)
        Dim strSQL As String = ""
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
            strSQL = <string>
        
        SELECT DISTINCT a.*, ISNULL(c.Description, '') AS Status_Desc
        FROM Sys_UserList<%= rStrSourceTableType %> a
          JOIN Sys_UserListDtl<%= rStrSourceTableType %> b ON a.UserID = b.UserID AND b.ProgramID = @programid
          LEFT JOIN (SELECT 1 AS Code, 'Active' As Description UNION Select 0, 'Inactive') c ON a.Active = c.Code
        WHERE a.UserID LIKE @login_user_id
          AND a.UserName LIKE @user_name
          AND (a.Active = @status OR @status IS NULL)
        
      </string>.Value()

            If lstEmployeeMaster.Count > 0 And GeneralManager.GetFilterData = 1 Then
                strSQL = strSQL & "  AND (a.EmployeeID in ( "
                For i = 0 To lstEmployeeMaster.Count - 1
                    If i <> 0 Then
                        strSQL = strSQL & ","
                    End If
                    strSQL = strSQL & " @emp_id" & i.ToString & " "
                Next
                strSQL = strSQL & "   )) "
            End If

            strSQL = "SELECT * FROM (" & strSQL & ")x Order By " & UMDB.GetUserTableSortBy(rStrSort) & " "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@login_user_id", "%" & rStrLoginUserID & "%")
            sqlCmd.Parameters.AddWithValue("@user_name", "%" & rStrUserName & "%")
            sqlCmd.Parameters.AddWithValue("@status", IIf(rStrStatus = "", DBNull.Value, IIf(rStrStatus = GeneralManager.GetStatusActive, 1, 0)))
            sqlCmd.Parameters.AddWithValue("@programid", objSystemAccess.Remark)
            If lstEmployeeMaster.Count > 0 And GeneralManager.GetFilterData = 1 Then
                For i = 0 To lstEmployeeMaster.Count - 1
                    sqlCmd.Parameters.AddWithValue("@emp_id" & i.ToString, lstEmployeeMaster(i).Employee_ID)
                Next
            End If
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objUser = New UM()
                objUser.System_Code = rStrSystemCode
                objUser.Source_Table_Type = rStrSourceTableType
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("UserID")) Then objUser.User_ID = sqlReader.GetString(sqlReader.GetOrdinal("UserID"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("UserName")) Then objUser.User_Name = sqlReader.GetString(sqlReader.GetOrdinal("UserName"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Password")) Then objUser.Password = sqlReader.GetString(sqlReader.GetOrdinal("Password"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("UserPosition")) Then objUser.UserPosition = sqlReader.GetString(sqlReader.GetOrdinal("UserPosition"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Active")) Then objUser.Status = IIf(sqlReader.GetBoolean(sqlReader.GetOrdinal("Active")), GeneralManager.GetStatusActive, GeneralManager.GetStatusInactive)
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Email")) Then objUser.Email = sqlReader.GetString(sqlReader.GetOrdinal("Email"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("ExtNumber")) Then objUser.ExtNumber = sqlReader.GetString(sqlReader.GetOrdinal("ExtNumber"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("HeadID")) Then objUser.HeadID = sqlReader.GetString(sqlReader.GetOrdinal("HeadID"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("EmployeeID")) Then objUser.Employee_ID = sqlReader.GetString(sqlReader.GetOrdinal("EmployeeID"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("LegacyID")) Then objUser.LegacyID = sqlReader.GetString(sqlReader.GetOrdinal("LegacyID"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("PasswordNeverExpired")) Then objUser.PasswordNeverExpired = IIf(sqlReader.GetBoolean(sqlReader.GetOrdinal("PasswordNeverExpired")), GeneralManager.GetYesCode, GeneralManager.GetNoCode)
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("RequireChangeOnFirstLogin")) Then objUser.RequireChangeOnFirstLogin = IIf(sqlReader.GetBoolean(sqlReader.GetOrdinal("RequireChangeOnFirstLogin")), GeneralManager.GetYesCode, GeneralManager.GetNoCode)
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Status_Desc")) Then objUser.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Status_Desc"))
                lstUser.Add(objUser)
            End While
            sqlReader.Close()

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

    Public Shared Function GetUser(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject) As UM

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a user record.                                             ---
    '-----------------------------------------------------------------------------------------

    Dim objUser As UM = Nothing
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
      strSQL = <string>

        SELECT DISTINCT a.*, ISNULL(c.Description, '') AS Status_Desc
        FROM Sys_UserList<%= rStrSourceTableType %> a
          JOIN Sys_UserListDtl<%= rStrSourceTableType %> b ON a.UserID = b.UserID AND b.ProgramID = @programid
          LEFT JOIN (SELECT 1 AS Code, 'Active' As Description UNION Select 0, 'Inactive') c ON a.Active = c.Code
        WHERE a.UserID = @user_id

      </string>.Value()

      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@user_id", rStrUserID)
      sqlCmd.Parameters.AddWithValue("@programid", objSystemAccess.Remark)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.Default)

      While sqlReader.Read()
        objUser = New UM()
        objUser.System_Code = rStrSystemCode
        objUser.Source_Table_Type = rStrSourceTableType
        objUser.System_Code = rStrSystemCode
        objUser.Source_Table_Type = rStrSourceTableType
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("UserID")) Then objUser.User_ID = sqlReader.GetString(sqlReader.GetOrdinal("UserID"))
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("UserName")) Then objUser.User_Name = sqlReader.GetString(sqlReader.GetOrdinal("UserName"))
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Password")) Then objUser.Password = sqlReader.GetString(sqlReader.GetOrdinal("Password"))
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("UserPosition")) Then objUser.UserPosition = sqlReader.GetString(sqlReader.GetOrdinal("UserPosition"))
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Active")) Then objUser.Status = IIf(sqlReader.GetBoolean(sqlReader.GetOrdinal("Active")), GeneralManager.GetStatusActive, GeneralManager.GetStatusInactive)
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Email")) Then objUser.Email = sqlReader.GetString(sqlReader.GetOrdinal("Email"))
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("ExtNumber")) Then objUser.ExtNumber = sqlReader.GetString(sqlReader.GetOrdinal("ExtNumber"))
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("HeadID")) Then objUser.HeadID = sqlReader.GetString(sqlReader.GetOrdinal("HeadID"))
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("EmployeeID")) Then objUser.Employee_ID = sqlReader.GetString(sqlReader.GetOrdinal("EmployeeID"))
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("LegacyID")) Then objUser.LegacyID = sqlReader.GetString(sqlReader.GetOrdinal("LegacyID"))
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("PasswordNeverExpired")) Then objUser.PasswordNeverExpired = IIf(sqlReader.GetBoolean(sqlReader.GetOrdinal("PasswordNeverExpired")), GeneralManager.GetYesCode, GeneralManager.GetNoCode)
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("RequireChangeOnFirstLogin")) Then objUser.RequireChangeOnFirstLogin = IIf(sqlReader.GetBoolean(sqlReader.GetOrdinal("RequireChangeOnFirstLogin")), GeneralManager.GetYesCode, GeneralManager.GetNoCode)
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Status_Desc")) Then objUser.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Status_Desc"))

        objUser.Section_ID = UMManager.GetUserObjectProperty().Section_ID

      End While

      sqlReader.Close()

      '---user access
      If Not objUser Is Nothing Then
        sqlCmd.CommandText = <string>
          SELECT a.*,
            ISNULL(b.MenuName, '') as AccessDesc,
            ISNULL(c.Sub_Div_Name, '') as SubDivDesc
          FROM Sys_UserListDtl<%= rStrSourceTableType %> a
            LEFT JOIN Sys_ProgramMenu b ON a.UserMenu = b.MenuID AND a.ProgramId = b.ProgramID
            LEFT JOIN mm_sub_div c ON a.Sub_Div_ID = c.Sub_Div_ID AND a.Com_Loc_Div_Id = c.Com_Loc_Div_Id
          WHERE a.UserID = @user_id
            AND a.ProgramId = @programid
          ORDER by a.Com_Loc_Div_ID, a.Sub_Div_ID, b.MenuName
        </string>.Value()

        sqlReader = sqlCmd.ExecuteReader(CommandBehavior.Default)
        While sqlReader.Read()
          Dim objItem As UM.UserAccess = New UM.UserAccess()
          If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Sub_Div_ID")) Then objItem.Sub_Div_ID = sqlReader.GetString(sqlReader.GetOrdinal("Sub_Div_ID"))
          If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Com_Loc_Div_Id")) Then objItem.Com_Loc_Div_Id = sqlReader.GetString(sqlReader.GetOrdinal("Com_Loc_Div_Id"))
          If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("SubDivDesc")) Then objItem.SubDivDesc = sqlReader.GetString(sqlReader.GetOrdinal("SubDivDesc"))
          If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("UserMenu")) Then objItem.AccessCode = sqlReader.GetString(sqlReader.GetOrdinal("UserMenu"))
          If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("AccessDesc")) Then objItem.AccessDesc = sqlReader.GetString(sqlReader.GetOrdinal("AccessDesc"))
          objUser.UserAccessList.Add(objItem)

          If rStrSourceTableType = GeneralManager.GetTemporaryTable Then
            If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Effective_Date")).Equals(DBNull.Value)) Then
              objUser.Effective_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
              objUser.Effective_Time = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetTimeEntryFormatConfig)
            End If
          End If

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
      strSQL = <string>

                 UPDATE Sys_UserListDtl<%= rObjUser.Source_Table_Type %>
                 SET UserID = UserID 
                    <%= IIf(rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable, ", Effective_Date = @Effective_Date", "") %>
                 WHERE UserID = @user_id
                    AND ProgramId = @programid

               </string>.Value()
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@programid", objSystemAccess.Remark)
      sqlCmd.Parameters.AddWithValue("@user_id", rObjUser.User_ID)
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

  Public Shared Sub InsertUpdateUser(ByVal rObjUser As UM, ByRef rObjMessage As MessageObject)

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

      strSQL = <string>

IF EXISTS(SELECT TOP 1 1 FROM Sys_UserList<%= rObjUser.Source_Table_Type %> WHERE UserID = @UserID)
BEGIN
  UPDATE Sys_UserList<%= rObjUser.Source_Table_Type %>
  SET UserName = @UserName, Password = @Password, UserPosition = @UserPosition, Active = @Active, Email = @email,
    ExtNumber = @ExtNumber, HeadID = @HeadID, EmployeeID = @EmployeeID, LegacyID = @LegacyID, 
    PasswordNeverExpired = @PasswordNeverExpired, RequireChangeOnFirstLogin = @RequireChangeOnFirstLogin
  WHERE UserID = @UserID 
END
ELSE
BEGIN
  INSERT INTO Sys_UserList<%= rObjUser.Source_Table_Type %>(UserID, UserName, Password, UserPosition, Active, Email,
    ExtNumber, HeadID, EmployeeID, LegacyID, PasswordNeverExpired, RequireChangeOnFirstLogin) 
  VALUES (@UserID, @UserName, @Password, @UserPosition, @Active, @Email,
    @ExtNumber, @HeadID, @EmployeeID, @LegacyID, @PasswordNeverExpired, @RequireChangeOnFirstLogin )
END
               </string>.Value()

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@UserID", rObjUser.User_ID)
      sqlCmd.Parameters.AddWithValue("@UserName", rObjUser.User_Name)
      sqlCmd.Parameters.AddWithValue("@Password", rObjUser.Password)
      sqlCmd.Parameters.AddWithValue("@UserPosition", rObjUser.UserPosition)
      sqlCmd.Parameters.AddWithValue("@Active", (rObjUser.Status = GeneralManager.GetStatusActive))
      sqlCmd.Parameters.AddWithValue("@Email", rObjUser.Email)
      sqlCmd.Parameters.AddWithValue("@ExtNumber", rObjUser.ExtNumber)
      sqlCmd.Parameters.AddWithValue("@HeadID", rObjUser.HeadID)
      sqlCmd.Parameters.AddWithValue("@EmployeeID", rObjUser.Employee_ID)
      sqlCmd.Parameters.AddWithValue("@LegacyID", IIf(rObjUser.LegacyID = "", rObjUser.User_ID, rObjUser.LegacyID))
      sqlCmd.Parameters.AddWithValue("@PasswordNeverExpired", (rObjUser.PasswordNeverExpired = GeneralManager.GetYesCode))
      sqlCmd.Parameters.AddWithValue("@RequireChangeOnFirstLogin", (rObjUser.RequireChangeOnFirstLogin = GeneralManager.GetYesCode))
      sqlCmd.ExecuteNonQuery()

      '---------------------------------------------------------------------------------------------------
      ' save user group
      '---------------------------------------------------------------------------------------------------
      Dim lstExist As New List(Of String)
      For Each objItem As UM.UserAccess In rObjUser.UserAccessList
        strSQL = <string>
        IF EXISTS(SELECT TOP 1 1 from Sys_UserListDtl<%= rObjUser.Source_Table_Type %> WHERE UserID = @UserID AND Sub_Div_ID = @Sub_Div_ID AND Com_Loc_Div_Id = @Com_Loc_Div_Id AND ProgramId = @ProgramId) 
          UPDATE Sys_UserListDtl<%= rObjUser.Source_Table_Type %> 
          SET UserMenu = @UserMenu
            <%= IIf(rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable, ", Effective_Date = @Effective_Date", "") %>
          WHERE UserID = @UserID AND Sub_Div_ID = @Sub_Div_ID AND Com_Loc_Div_Id = @Com_Loc_Div_Id AND ProgramId = @ProgramId
        ELSE 
          INSERT INTO Sys_UserListDtl<%= rObjUser.Source_Table_Type %>
          ( 
            UserID, 
            Sub_Div_ID , 
            Com_Loc_Div_Id, 
            ProgramId, 
            UserMenu
            <%= IIf(rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable, ", Effective_Date", "") %>
          ) VALUES ( 
            @UserID, 
            @Sub_Div_ID, 
            @Com_Loc_Div_Id, 
            @ProgramId, 
            @UserMenu
            <%= IIf(rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable, ", @Effective_Date", "") %>
          )
        </string>.Value()

        sqlCmd.CommandText = strSQL
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.AddWithValue("@UserID", rObjUser.User_ID)
        sqlCmd.Parameters.AddWithValue("@Sub_Div_ID", objItem.Sub_Div_ID)
        sqlCmd.Parameters.AddWithValue("@Com_Loc_Div_Id", objItem.Com_Loc_Div_Id)
        sqlCmd.Parameters.AddWithValue("@ProgramId", objSystemAccess.Remark)
        sqlCmd.Parameters.AddWithValue("@UserMenu", objItem.AccessCode)
        sqlCmd.Parameters.AddWithValue("@Effective_Date", IIf(rObjUser.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjUser.Effective_Date & " " & rObjUser.Effective_Time))
        sqlCmd.ExecuteNonQuery()

        lstExist.Add(objItem.Sub_Div_ID & "/" & objItem.Com_Loc_Div_Id)
      Next

      strSQL = <string>
        DELETE Sys_UserListDtl<%= rObjUser.Source_Table_Type %>
        WHERE ProgramId = @ProgramId
          AND UserID = @UserID
          AND NOT Sub_Div_ID + '/' + Com_Loc_Div_Id IN (''
      </string>.Value()

      sqlCmd.Parameters.Clear()
      For i = 0 To lstExist.Count - 1
        sqlCmd.Parameters.AddWithValue("@subdiv" & i, lstExist(i))
        strSQL &= ",@subdiv" & i
      Next

      strSQL &= ")"

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.AddWithValue("@ProgramId", objSystemAccess.Remark)
      sqlCmd.Parameters.AddWithValue("@UserID", rObjUser.User_ID)
      sqlCmd.ExecuteNonQuery()

      trnSQL.Commit()

      BaseUserManager.InsertUpdateApplicationUser(rObjUser)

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

  Public Shared Sub DeleteUser(ByVal rObjUser As UM, ByVal rMassDisabled As Boolean, ByRef rObjMessage As MessageObject)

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

          DELETE Sys_UserListDtl<%= rObjUser.Source_Table_Type %>
          WHERE ProgramId = @ProgramId
            AND UserID = @UserID

          DELETE Sys_UserList<%= rObjUser.Source_Table_Type %>
          WHERE UserID = @UserID
            AND NOT UserID IN (SELECT UserID FROM Sys_UserListDtl WHERE ProgramID != @ProgramId)

        </string>.Value()

        sqlCmd.CommandText = strSQL
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.AddWithValue("@ProgramId", objSystemAccess.Remark)
        sqlCmd.Parameters.AddWithValue("@UserID", rObjUser.User_ID)
        sqlCmd.ExecuteNonQuery()

      Else

        Dim objUserTemp As UM = GetUser(rObjUser.System_Code, "", rObjUser.User_ID, Nothing)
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

  Public Shared Sub UpdateUserStatus(ByVal rObjUser As UM, ByRef rObjMessage As MessageObject)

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

        UPDATE Sys_UserList
        SET Active = @Active
        WHERE UserID = @UserID 

      </string>.Value()
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@UserID", rObjUser.User_ID)
      sqlCmd.Parameters.AddWithValue("@Active", rObjUser.Status = GeneralManager.GetStatusActive)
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

  Public Shared Function GetUserListByReportingTo(ByVal rStrSystemCode As String, ByVal rStrRequesterID As String, ByRef rObjMessage As MessageObject) As DataSet 'ok

    '-----------------------------------------------------------------------------------------
    '---  1. This section bind users records based on Requester.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim dtsThis As DataSet = New DataSet
    Dim sqlAdapter As SqlDataAdapter
    Dim strSQL As String = ""
    Dim strEmployee As String = ""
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
          strEmployee &= ", @emp_id" & i
        Next
        If strEmployee <> "" Then strEmployee = " AND a.EmployeeID IN (" & strEmployee.Substring(1) & ") "
      End If

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = <string>
                 Select DISTINCT a.UserName + '(' + a.EmployeeID + ')' as Description, a.UserID as Code 
                 From   Sys_UserList as a JOIN Sys_UserListDtl b ON a.UserID = b.UserID
                  WHERE b.ProgramId = @programid
                 <%= strEmployee %>
                 Order  By 1 

               </string>.Value()
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@programid", objSystemAccess.Remark)
      If lstEmployee.Count > 0 Then
        For i = 0 To lstEmployee.Count - 1
          sqlCmd.Parameters.AddWithValue("@emp_id" & i, lstEmployee(i).Employee_ID)
        Next
      End If
      sqlAdapter = New SqlDataAdapter(sqlCmd)
      sqlAdapter.Fill(dtsThis)


    Catch ex As SqlException
      rObjMessage.MsgCode = "GetUserListByReportingTo"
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

#Region "Master Public Functions"

  Public Shared Function GetSubDivs(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject) As DataSet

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
      strSql = <string>
                SELECT Sub_Div_ID + '/' + Com_Loc_Div_Id AS Code, 
                  Sub_Div_Name AS Description 
                FROM mm_sub_div 
       
                ORDER BY Sub_Div_Name
              </string>
      sqlCmd.CommandText = strSql
      sqlCmd.Parameters.Clear()
      sqlDa = New SqlDataAdapter(sqlCmd)
      sqlDa.Fill(ds)

    Catch ex As Exception
      rObjMessage.MsgCode = "GetSubDivs"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgBody = ex.Message
      Throw ex
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return ds
  End Function

  Public Shared Function GetProgramMenus(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject) As DataSet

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
      strSql = <string>
                SELECT MenuID AS Code, 
                  MenuName AS Description 
                FROM Sys_ProgramMenu 
                WHERE ProgramID = @programid 
                ORDER BY MenuName
              </string>
      sqlCmd.CommandText = strSql
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@programid", objSystemAccess.Remark)
      sqlDa = New SqlDataAdapter(sqlCmd)
      sqlDa.Fill(ds)

    Catch ex As Exception
      rObjMessage.MsgCode = "GetProgramMenus"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgBody = ex.Message
      Throw ex
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return ds
  End Function

#End Region


End Class