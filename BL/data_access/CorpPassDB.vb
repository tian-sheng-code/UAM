Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Linq

Public Class CorpPassDB
  Inherits BaseUserDB

#Region "Private Functions"

  Private Shared Function GetUserTableSortBy(ByVal rStrSort As String) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section sets sorting setting.                                             ---
    '-----------------------------------------------------------------------------------------

    Select Case rStrSort
      Case "UserID"
        Return "a.User_ID"
      Case "UserID DESC"
        Return "a.User_ID DESC "
      Case "UserName"
        Return "a.User_Name"
      Case "UserName DESC"
        Return "a.User_Name DESC "
      Case "Email"
        Return "a.Email"
      Case "Email DESC "
        Return "a.Email DESC "
      Case "Status_Desc"
        Return "a.Status"
      Case "Status_Desc DESC"
        Return "a.Status DESC "
      Case ""
        Return "a.User_Name"

      Case Else
        Return rStrSort
    End Select

  End Function

#End Region

#Region "User Public Functions"

  Public Shared Function GetUsers(ByVal rStrCompanyCode As String, ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByVal rStrUserName As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of CorpPass)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds user records.                                              ---
    '-----------------------------------------------------------------------------------------

    Dim objUser As CorpPass
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim lstUser As List(Of CorpPass) = New List(Of CorpPass)
    Dim strSQL As String = ""
    Dim lstEmployeeMaster As List(Of Employee) = New List(Of Employee)
    If GeneralManager.GetFilterData = 1 Then
      lstEmployeeMaster = EmployeeManager.GetEmployees("", "", "", "", "", "", "", "", "", "", rObjMessage, "")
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
      strSQL = strSQL & "Select * "
      strSQL = strSQL & "From   CorpPass_User" & rStrSourceTableType & " as a "
      strSQL = strSQL & "Where  (a.User_ID = @user_id or @user_id is null) "
      strSQL = strSQL & "   and (a.User_Name like @user_name or @user_name is null)"
      'strSQL = strSQL & "   and (a.Email like @email or @email is null)"
      strSQL = strSQL & "   and (a.Status = @status or @status is null)"
      strSQL = strSQL & "   and (a.System_Code = @system_code)"
      If lstEmployeeMaster.Count > 0 And GeneralManager.GetFilterData = 1 Then
        strSQL = strSQL & " and (a.Emp_ID in ( "
        For i = 0 To lstEmployeeMaster.Count - 1
          If i <> 0 Then
            strSQL = strSQL & ","
          End If
          strSQL = strSQL & " @emp_id" & i.ToString & " "
        Next
        strSQL = strSQL & "   )) "
      End If
      strSQL = strSQL & "   and (a.Company_Code = @company_code) "
      strSQL = strSQL & "Order  By " & CorpPassDB.GetUserTableSortBy(rStrSort) & " "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@system_code", rStrSystemCode)
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@user_id", IIf(rStrUserID = "", DBNull.Value, rStrUserID))
      sqlCmd.Parameters.AddWithValue("@user_name", IIf(rStrUserName = "", DBNull.Value, "%" & rStrUserName & "%"))

      sqlCmd.Parameters.AddWithValue("@status", IIf(rStrStatus = "", DBNull.Value, rStrStatus))
      If lstEmployeeMaster.Count > 0 And GeneralManager.GetFilterData = 1 Then
        For i = 0 To lstEmployeeMaster.Count - 1
          sqlCmd.Parameters.AddWithValue("@emp_id" & i.ToString, lstEmployeeMaster(i).Employee_ID)
        Next
      End If

      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objUser = New CorpPass()
        objUser.System_Code = rStrSystemCode
        objUser.Source_Table_Type = rStrSourceTableType
        objUser.System_Description = objSystemAccess.System_Description
        objUser.System_CompanyName = objSystemAccess.System_CompanyName
        objUser.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code")).Trim
        objUser.User_ID = sqlReader.GetString(sqlReader.GetOrdinal("User_ID")).Trim
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("User_Name")).Equals(DBNull.Value)) Then
          objUser.User_Name = sqlReader.GetString(sqlReader.GetOrdinal("User_Name"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Emp_ID")).Equals(DBNull.Value)) Then
          objUser.Employee_ID = sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Email")).Equals(DBNull.Value)) Then
          objUser.Email = sqlReader.GetString(sqlReader.GetOrdinal("Email"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Status")).Equals(DBNull.Value)) Then
          objUser.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status")).Trim
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Created_By")).Equals(DBNull.Value)) Then
          objUser.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("Created_By")).Trim
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Creation_Date")).Equals(DBNull.Value)) Then
          objUser.Creation_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("LastUpdated_By")).Equals(DBNull.Value)) Then
          objUser.LastUpdated_By = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By")).Trim
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("LastUpdated_Date")).Equals(DBNull.Value)) Then
          objUser.LastUpdated_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("LastUpdated_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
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

      Dim objMaster As Master
      For i = 0 To lstUser.Count - 1
        objUser = lstUser(i)
        objMaster = MasterManager.GetSYS_UserHeadStatus(objUser.Status, rObjMessage)
        objUser.Status_Desc = objMaster.Description
      Next
      If rStrSourceTableType = GeneralManager.GetTemporaryTable() Then
        'Dim objApproval As Approval
        For i = 0 To lstUser.Count - 1
          objUser = lstUser(i)
          objUser.Source_Table_Type = GeneralManager.GetTemporaryTable
        Next
      End If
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

  Public Shared Function GetUser(ByVal rStrCompanyCode As String, ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject) As CorpPass

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a user record.                                             ---
    '-----------------------------------------------------------------------------------------

    Dim objUser As CorpPass = Nothing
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
      strSQL = strSQL & "From   CorpPass_User" & rStrSourceTableType & " "
      strSQL = strSQL & "Where  (User_ID      = @user_id)     "
      strSQL = strSQL & "   and (System_Code  = @system_code) "
      strSQL = strSQL & "   and Company_Code  = @company_code "

      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@user_id", rStrUserID)
      sqlCmd.Parameters.AddWithValue("@system_code", rStrSystemCode)
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.Default)

      While sqlReader.Read()
        objUser = New CorpPass()
        objUser.System_Code = rStrSystemCode
        objUser.System_Code = rStrSystemCode
        objUser.Source_Table_Type = rStrSourceTableType
        objUser.System_Description = objSystemAccess.System_Description
        objUser.System_CompanyName = objSystemAccess.System_CompanyName
        objUser.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code")).Trim
        objUser.User_ID = sqlReader.GetString(sqlReader.GetOrdinal("User_ID")).Trim
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("User_Name")).Equals(DBNull.Value)) Then
          objUser.User_Name = sqlReader.GetString(sqlReader.GetOrdinal("User_Name"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Emp_ID")).Equals(DBNull.Value)) Then
          objUser.Employee_ID = sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Email")).Equals(DBNull.Value)) Then
          objUser.Email = sqlReader.GetString(sqlReader.GetOrdinal("Email"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Status")).Equals(DBNull.Value)) Then
          objUser.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status")).Trim
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Created_By")).Equals(DBNull.Value)) Then
          objUser.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("Created_By")).Trim
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Creation_Date")).Equals(DBNull.Value)) Then
          objUser.Creation_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("LastUpdated_By")).Equals(DBNull.Value)) Then
          objUser.LastUpdated_By = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By")).Trim
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("LastUpdated_Date")).Equals(DBNull.Value)) Then
          objUser.LastUpdated_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("LastUpdated_Date")), GeneralManager.GetDateTimeFullFormatConfig)
        End If
        If rStrSourceTableType = GeneralManager.GetTemporaryTable Then
          If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Effective_Date")).Equals(DBNull.Value)) Then
            objUser.Effective_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
            objUser.Effective_Time = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetTimeEntryFormatConfig)
          End If
        End If
        objUser.Section_ID = UMManager.GetUserObjectProperty().Section_ID

      End While

      sqlReader.Close()

      '---user access
      If Not objUser Is Nothing Then
        sqlCmd.CommandText = <string>
          select a.*, b.OrgStruct_Description, c.Description as Role_Description, c.App_Code, d.Description as App_Description, d.Agency_Code, e.Description as Agency_Description
          FROM CorpPass_UserRole<%= rStrSourceTableType %> a
          LEFT JOIN OrgStruct_Head b on a.Company_Code = b.Company_Code and a.OrgStruct_Code = b.OrgStruct_Code 
          LEFT JOIN CorpPass_Role c on c.Company_Code = a.Company_Code and c.Code = a.UserRole_Code and c.System_Code = a.System_Code 
          LEFT JOIN CorpPass_Application d on d.Company_Code = c.Company_Code and d.Code = c.App_Code and d.System_Code = c.System_Code 
          LEFT JOIN CorpPass_Agency e on e.Company_Code = d.Company_Code and e.Code = d.Agency_Code and e.System_Code = d.System_Code 
          WHERE a.User_ID = @user_id

          ORDER by  b.OrgStruct_Description, e.Description, d.Description, c.Description
        </string>.Value()
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.AddWithValue("@user_id", rStrUserID)
        sqlReader = sqlCmd.ExecuteReader(CommandBehavior.Default)
        While sqlReader.Read()
          Dim objItem As CorpPass.UserDetail = New CorpPass.UserDetail()
          If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("OrgStruct_Code")) Then objItem.OrgStruct_ID = sqlReader.GetString(sqlReader.GetOrdinal("OrgStruct_Code"))
          If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("OrgStruct_Description")) Then objItem.OrgStruct_Desc = sqlReader.GetString(sqlReader.GetOrdinal("OrgStruct_Description"))
          If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("UserRole_Code")) Then objItem.Role_ID = sqlReader.GetString(sqlReader.GetOrdinal("UserRole_Code"))
          If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Role_Description")) Then objItem.Role_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Role_Description"))
          If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("App_Code")) Then objItem.App_ID = sqlReader.GetString(sqlReader.GetOrdinal("App_Code"))
          If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("App_Description")) Then objItem.App_Desc = sqlReader.GetString(sqlReader.GetOrdinal("App_Description"))
          If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Agency_Code")) Then objItem.Agency_ID = sqlReader.GetString(sqlReader.GetOrdinal("Agency_Code"))
          If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Agency_Description")) Then objItem.Agency_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Agency_Description"))

          objUser.UserDetailList.Add(objItem)

          'If rStrSourceTableType = GeneralManager.GetTemporaryTable Then
          '  If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Effective_Date")).Equals(DBNull.Value)) Then
          '    objUser.Effective_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
          '    objUser.Effective_Time = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetTimeEntryFormatConfig)
          '  End If
          'End If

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

                 UPDATE CorpPass_User<%= rObjUser.Source_Table_Type %>
                 SET User_ID = User_ID 
                    <%= IIf(rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable, ", Effective_Date = @Effective_Date", "") %>
                 WHERE User_ID = @user_id
           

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

  Public Shared Sub InsertUpdateUser(ByVal rObjUser As CorpPass, ByRef rObjMessage As MessageObject)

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

                IF EXISTS(SELECT TOP 1 1 FROM CorpPass_User<%= rObjUser.Source_Table_Type %> WHERE User_ID = @user_id)
                BEGIN
                  UPDATE CorpPass_User<%= rObjUser.Source_Table_Type %>
                  SET           System_Code           = @system_code, 
        		                    User_ID               = @user_id, 
        		                    User_Name             = @user_name, 
        		                    Emp_ID                = @emp_id, 
        	                      Email                 = @email, 
        	                      Status                = @status, 
                                <%= IIf(rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable, "Effective_Date = @Effective_Date,", "") %>
        	                      LastUpdated_By        = @lastupdated_by, 
        	                      LastUpdated_Date      = getdate() 
                        Where  Company_Code          = @company_code 
                          and  User_ID               = @user_id 
                          and  System_Code           = @system_code 
                END
                ELSE
                BEGIN
                  INSERT INTO CorpPass_User<%= rObjUser.Source_Table_Type %>(Company_Code,  System_Code, User_ID, User_Name,
                    Emp_ID,Email, Status <%= IIf(rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable, ", Effective_Date", "") %>,
                    Created_By, Creation_Date,  LastUpdated_By,  LastUpdated_Date) 
                  VALUES (  @company_code, @system_code, @user_id, @user_name,
                    @emp_id, @email,  @status <%= IIf(rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable, ", @Effective_Date", "") %>, 
                    @created_by, getdate(), @lastupdated_by, getdate() )
                END
               </string>.Value()

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rObjUser.Company_Code)
      sqlCmd.Parameters.AddWithValue("@system_code", rObjUser.System_Code)
      sqlCmd.Parameters.AddWithValue("@user_id", rObjUser.User_ID)
      sqlCmd.Parameters.AddWithValue("@user_name", rObjUser.User_Name)
      sqlCmd.Parameters.AddWithValue("@emp_id", rObjUser.Employee_ID)
      sqlCmd.Parameters.AddWithValue("@email", rObjUser.Email)
      sqlCmd.Parameters.AddWithValue("@status", rObjUser.Status)
      sqlCmd.Parameters.AddWithValue("@effective_date", IIf(rObjUser.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjUser.Effective_Date & " " & rObjUser.Effective_Time))
      sqlCmd.Parameters.AddWithValue("@created_by", rObjUser.Created_By)
      sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjUser.LastUpdated_By)
      sqlCmd.ExecuteNonQuery()

      '---------------------------------------------------------------------------------------------------
      ' save user group
      '---------------------------------------------------------------------------------------------------
      Dim lstExist As New List(Of String)
      For Each objItem As CorpPass.UserDetail In rObjUser.UserDetailList
        strSQL = <string>
        IF EXISTS(SELECT TOP 1 1 from CorpPass_UserRole<%= rObjUser.Source_Table_Type %> WHERE System_Code = @system_code and User_ID = @user_id AND OrgStruct_Code = @orgstruct_code AND UserRole_Code = @userrole_code) 
          UPDATE CorpPass_UserRole<%= rObjUser.Source_Table_Type %> 
          SET  OrgStruct_Code = @orgstruct_code, UserRole_Code = @userrole_code, LastUpdated_By = @lastupdated_by, LastUpdated_Date = getdate() 
          WHERE System_Code = @system_code and User_ID = @user_id AND OrgStruct_Code = @orgstruct_code AND UserRole_Code = @userrole_code 
        ELSE 
          INSERT INTO CorpPass_UserRole<%= rObjUser.Source_Table_Type %>
          ( 
            Company_Code, 
            System_Code , 
            User_ID, 
            OrgStruct_Code, 
            UserRole_Code,
            Created_By,
            Creation_Date,
            LastUpdated_By,
            LastUpdated_Date
          ) VALUES ( 
            @company_code, 
            @system_code , 
            @user_id, 
            @orgstruct_code, 
            @userrole_code,
            @created_by,
            getdate(),
            @lastupdated_by,
            getdate()
           
          )
        </string>.Value()

        sqlCmd.CommandText = strSQL
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.AddWithValue("@company_code", rObjUser.Company_Code)
        sqlCmd.Parameters.AddWithValue("@system_code", rObjUser.System_Code)
        sqlCmd.Parameters.AddWithValue("@user_id", rObjUser.User_ID)
        sqlCmd.Parameters.AddWithValue("@orgstruct_code", objItem.OrgStruct_ID)
        sqlCmd.Parameters.AddWithValue("@userrole_code", objItem.Role_ID)
        sqlCmd.Parameters.AddWithValue("@created_by", rObjUser.Created_By)
        sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjUser.LastUpdated_By)
        sqlCmd.ExecuteNonQuery()

        lstExist.Add(objItem.OrgStruct_ID & "/" & objItem.Role_ID)
      Next

      strSQL = <string>
        DELETE CorpPass_UserRole<%= rObjUser.Source_Table_Type %>
        WHERE System_Code = @system_code
          AND User_ID = @user_id
          AND NOT OrgStruct_Code + '/' + UserRole_Code IN (''
      </string>.Value()

      sqlCmd.Parameters.Clear()
      For i = 0 To lstExist.Count - 1
        sqlCmd.Parameters.AddWithValue("@subdiv" & i, lstExist(i))
        strSQL &= ",@subdiv" & i
      Next

      strSQL &= ")"

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.AddWithValue("@system_code", rObjUser.System_Code)
      sqlCmd.Parameters.AddWithValue("@user_id", rObjUser.User_ID)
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

  Public Shared Sub DeleteUser(ByVal rObjUser As CorpPass, ByVal rMassDisabled As Boolean, ByRef rObjMessage As MessageObject)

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

          DELETE CorpPass_UserRole<%= rObjUser.Source_Table_Type %>
          WHERE System_Code = @system_code
            AND User_ID = @user_id

          DELETE CorpPass_User<%= rObjUser.Source_Table_Type %>
          WHERE System_Code = @system_code
            AND User_ID = @user_id
   
        </string>.Value()

        sqlCmd.CommandText = strSQL
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.AddWithValue("@system_code", rObjUser.System_Code)
        sqlCmd.Parameters.AddWithValue("@user_id", rObjUser.User_ID)
        sqlCmd.ExecuteNonQuery()

      Else

        Dim objUserTemp As CorpPass = GetUser(GeneralManager.GetCurrentCompanyCode, rObjUser.System_Code, "", rObjUser.User_ID, Nothing)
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

  Public Shared Sub UpdateUserStatus(ByVal rObjUser As CorpPass, ByRef rObjMessage As MessageObject)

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

        UPDATE CorpPass_User
        SET Status = @status
        WHERE user_id = @user_id 

      </string>.Value()
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@user_id", rObjUser.User_ID)
      sqlCmd.Parameters.AddWithValue("@status", rObjUser.Status = GeneralManager.GetStatusActive)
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
                If strEmployee <> "" Then strEmployee = " AND a.Emp_ID IN (" & strEmployee.Substring(1) & ") "
            End If

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = <string>
                 Select DISTINCT a.User_Name + '(' + a.Emp_ID + ')' as Description, a.user_id as Code 
                 From   CorpPass_User as a JOIN CorpPass_UserRole b ON a.User_ID = b.User_ID and a.System_Code = b.System_Code
                  WHERE a.system_code = @system_code
                 <%= strEmployee %>
                 Order  By 1 

               </string>.Value()
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@system_code", rStrSystemCode)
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


    Public Shared Function GetDSEmployeeList(ByVal rStrCode As String, ByRef rObjMessage As MessageObject) As DataSet 'ok

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim dtsThis As DataSet = New DataSet
        Dim sqlAdapter As SqlDataAdapter
        Dim strSQL As String = ""
        Dim i As Integer = 0

        If (String.IsNullOrEmpty(rStrCode)) Then
            rStrCode = ""
        End If
        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try



            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = <string>
                 select u.User_ID,u.User_Name,u.Email,rl.Description as role_desc, o.Short_Name as Company, a.Description as Digital_Services from CorpPass_User u
                    left join CorpPass_UserRole r on u.User_ID = r.User_ID
                    left join CorpPass_Role rl on rl.Code = r.UserRole_Code
                    left join CorpPass_Application a on a.Code = rl.App_Code
                    left join OrgStruct_Head o on r.OrgStruct_Code = o.OrgStruct_Code
                    left join employee_head e on e.emp_id = u.User_ID
                    where a.Code = @code 
                    and a.Status = @status
                    and e.Status = @emp_status
               </string>.Value()
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@code", rStrCode)
            sqlCmd.Parameters.AddWithValue("@status", GeneralManager.GetStatusActive)
            sqlCmd.Parameters.AddWithValue("@emp_status", GeneralManager.GetStatusActive)
            sqlAdapter = New SqlDataAdapter(sqlCmd)
            sqlAdapter.Fill(dtsThis)


        Catch ex As SqlException
            rObjMessage.MsgCode = "GetDSEmployeeList"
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

#Region "Agency Master Public Functions"

    Public Shared Function GetMasterAgencys(ByVal rStrCompanyCode As String, ByVal rStrSystemCode As String, ByVal rStrCode As String, ByVal rStrDescription As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of CorpPass)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master user role records.                                  ---
    '-----------------------------------------------------------------------------------------

    Dim objMaster As CorpPass
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim lstMaster As List(Of CorpPass) = New List(Of CorpPass)
    Dim strSQL As String = ""

    'Dim objSystemAccess As SystemAccess
    'objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

    'conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Select a.Company_Code, a.System_Code, a.Code, a.Description, a.Sequence, "
      strSQL = strSQL & "       a.Status, b.Description as xStatusDesc "
      strSQL = strSQL & "From   CorpPass_Agency as a "
      strSQL = strSQL & "         Left Join SYS_MasterStatus as b on a.Status = b.Code and a.Company_Code = b.Company_Code and b.Culture_Code = @culture_code "
      strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
      strSQL = strSQL & "       (a.System_Code = @system_code) and "
      strSQL = strSQL & "       (a.Code like @code) and "
      strSQL = strSQL & "       (a.Description like @description) and "
      strSQL = strSQL & "       (a.Status = @status or @status is null) "

      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@system_code", rStrSystemCode)
      sqlCmd.Parameters.AddWithValue("@code", "%" & rStrCode & "%")
      sqlCmd.Parameters.AddWithValue("@description", "%" & rStrDescription & "%")
      sqlCmd.Parameters.AddWithValue("@status", IIf(rStrStatus = "", DBNull.Value, rStrStatus))
      sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objMaster = New CorpPass()
        objMaster.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
        objMaster.System_Code = sqlReader.GetString(sqlReader.GetOrdinal("System_Code"))
        objMaster.Agency_ID = sqlReader.GetString(sqlReader.GetOrdinal("Code"))
        objMaster.Agency_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Description"))

        objMaster.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))

        If (sqlReader.GetValue(sqlReader.GetOrdinal("xStatusDesc")).Equals(DBNull.Value)) Then
          objMaster.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
        Else
          objMaster.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("xStatusDesc"))
        End If

        lstMaster.Add(objMaster)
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

    Return lstMaster

  End Function

  Public Shared Function GetMasterAgency(ByVal rStrCompanyCode As String, ByVal rStrSystemCode As String, ByVal rStrCode As String, ByRef rObjMessage As MessageObject) As CorpPass

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master user role record.                                   ---
    '-----------------------------------------------------------------------------------------

    Dim objMaster As CorpPass = Nothing
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim strSQL As String = ""

    'Dim objSystemAccess As SystemAccess
    'objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

    'conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Select a.* "
      strSQL = strSQL & "From   CorpPass_Agency as a "
      strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
      strSQL = strSQL & "       (a.System_Code = @system_code) and "
      strSQL = strSQL & "       (a.Code = @code) "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@system_code", rStrSystemCode)
      sqlCmd.Parameters.AddWithValue("@code", rStrCode)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objMaster = New CorpPass
        objMaster.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
        objMaster.System_Code = sqlReader.GetString(sqlReader.GetOrdinal("System_Code"))
        objMaster.Agency_ID = sqlReader.GetString(sqlReader.GetOrdinal("Code"))
        objMaster.Agency_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Description"))
        objMaster.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
        objMaster.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
        objMaster.Creation_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date")), GeneralManager.GetDateTimeFullFormatConfig)
        objMaster.LastUpdated_By = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
        objMaster.LastUpdated_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("LastUpdated_Date")), GeneralManager.GetDateTimeFullFormatConfig)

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

    Return objMaster

  End Function

  Public Shared Function GetMasterAgencyNewCode(ByVal rStrCompanyCode As String, ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master user role record.                                   ---
    '-----------------------------------------------------------------------------------------

    Dim objMaster As CorpPass = Nothing
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim strSQL As String = ""
    Dim newNumber As Integer = 1
    Dim newCode As String = ""
    'Dim objSystemAccess As SystemAccess
    'objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

    'conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Select isnull(MAX(RIGHT(Code,3)),0) + 1 as NewNumber "
      strSQL = strSQL & "From   CorpPass_Agency as a "
      strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
      strSQL = strSQL & "       (a.System_Code = @system_code)  "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@system_code", rStrSystemCode)

      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      If sqlReader.Read() Then
        newNumber = sqlReader.GetInt32(sqlReader.GetOrdinal("NewNumber"))
      End If
      sqlReader.Close()
      newCode = "CPA" & newNumber.ToString.PadLeft(3, "0")

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingMaster"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return newCode

  End Function

  Public Shared Sub InsertUpdateMasterAgency(ByVal rObjMaster As CorpPass, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section inserts/updates master user role record.                         ---
    '-----------------------------------------------------------------------------------------
  
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""
    'Dim objSystemAccess As SystemAccess
    'objSystemAccess = SystemAccessManager.GetServer(rObjMaster.System_Code, rObjMessage)

    'conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL

      '--- Insert / Update

      If (rObjMaster.Action = "INSERT") Then 'INSERT
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "Insert Into CorpPass_Agency ( "
        strSQL = strSQL & "  Company_Code, "
        strSQL = strSQL & "  System_Code, "
        strSQL = strSQL & "  Code, "
        strSQL = strSQL & "  Description, "
        strSQL = strSQL & "  Sequence, "
        strSQL = strSQL & "  Status, "
        strSQL = strSQL & "  Created_By, "
        strSQL = strSQL & "  Creation_Date, "
        strSQL = strSQL & "  LastUpdated_By, "
        strSQL = strSQL & "  LastUpdated_Date) "
        strSQL = strSQL & "Values ( "
        strSQL = strSQL & "  @company_code, "
        strSQL = strSQL & "  @system_code, "
        strSQL = strSQL & "  @code, "
        strSQL = strSQL & "  @description, "
        strSQL = strSQL & "  ( Select IsNull(Max(Sequence) + 1, 1) "
        strSQL = strSQL & "    From CorpPass_Agency Where Company_Code = @company_code And System_Code = @system_code ), "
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
        strSQL = strSQL & "Update CorpPass_Agency "
        strSQL = strSQL & "Set    Description         = @description, "
       strSQL = strSQL & "       Status              = @status, "
        strSQL = strSQL & "       LastUpdated_By      = @lastupdated_by, "
        strSQL = strSQL & "       LastUpdated_Date    = getdate() "
        strSQL = strSQL & "Where  Company_Code        = @company_code and "
        strSQL = strSQL & "       System_Code         = @system_code and "
        strSQL = strSQL & "       Code                = @code "
        '------------------------------------------------------------------------------------------------
      End If

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rObjMaster.Company_Code)
      sqlCmd.Parameters.AddWithValue("@system_code", rObjMaster.System_Code)
      sqlCmd.Parameters.AddWithValue("@code", rObjMaster.Agency_ID)
      sqlCmd.Parameters.AddWithValue("@description", rObjMaster.Agency_Desc)
      sqlCmd.Parameters.AddWithValue("@status", rObjMaster.Status)
      sqlCmd.Parameters.AddWithValue("@created_by", rObjMaster.Created_By)
      sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjMaster.LastUpdated_By)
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

  Public Shared Sub DeleteMasterAgency(ByVal rObjMaster As CorpPass, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section deletes master user role record.                                 ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    'Dim objSystemAccess As SystemAccess
    'objSystemAccess = SystemAccessManager.GetServer(rObjMaster.System_Code, rObjMessage)

    'conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))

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
      'strSQL = strSQL & "Delete From ExternalApp_Master_UserRole "
      strSQL = strSQL & "Update CorpPass_Agency set Status = @status "
      strSQL = strSQL & "Where  Company_Code  = @company_code and "
      strSQL = strSQL & "       System_Code   = @system_code and "
      strSQL = strSQL & "       Code          = @code "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rObjMaster.Company_Code)
      sqlCmd.Parameters.AddWithValue("@system_code", rObjMaster.System_Code)
      sqlCmd.Parameters.AddWithValue("@code", rObjMaster.Agency_ID)
      sqlCmd.Parameters.AddWithValue("@status", GeneralManager.GetStatusInactive)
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

  Public Shared Function GetMasterAgencyList(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject) As DataSet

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
                SELECT Code, 
                  [Description] 
                FROM CorpPass_Agency 
                WHERE Company_Code = @company_code
                  AND System_Code = @system_code 
                  AND Status = 'A'
                ORDER BY [Description]
              </string>
      sqlCmd.CommandText = strSql
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", GeneralManager.GetCurrentCompanyCode)
      sqlCmd.Parameters.AddWithValue("@system_code", rStrSystemCode)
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

#End Region

#Region "Master Application Public Functions"

  Public Shared Function GetMasterApplications(ByVal rStrCompanyCode As String, ByVal rStrSystemCode As String, ByVal rStrAgencyCode As String, ByVal rStrCode As String, ByVal rStrDescription As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of CorpPass)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master user role records.                                  ---
    '-----------------------------------------------------------------------------------------

    Dim objMaster As CorpPass
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim lstMaster As List(Of CorpPass) = New List(Of CorpPass)
    Dim strSQL As String = ""

    'Dim objSystemAccess As SystemAccess
    'objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

    'conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Select a.Company_Code, a.System_Code, a.Code, a.Description, a.Sequence, c.Code as Agency_Code, c.Description as Agency_Desc, "
      strSQL = strSQL & "       a.System_Type, a.System_Add, a.System_GroupCode, a.System_Icon, "
      strSQL = strSQL & "       a.Status, b.Description as xStatusDesc "
      strSQL = strSQL & "From   CorpPass_Application as a "
      strSQL = strSQL & "         Left Join SYS_MasterStatus as b on a.Status = b.Code and a.Company_Code = b.Company_Code and b.Culture_Code = @culture_code "
      strSQL = strSQL & "         Left Join CorpPass_Agency as c on a.Agency_Code = c.Code  and c.System_Code = a.System_Code "
      strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
      strSQL = strSQL & "       (a.System_Code = @system_code) and "
      strSQL = strSQL & "       (a.Agency_Code = @agency_code or @agency_code is null ) and "
      strSQL = strSQL & "       (a.Code like @code) and "
      strSQL = strSQL & "       (a.Description like @description) and "
      strSQL = strSQL & "       (a.Status = @status or @status is null) "

      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@system_code", rStrSystemCode)
      sqlCmd.Parameters.AddWithValue("@code", "%" & rStrCode & "%")
      sqlCmd.Parameters.AddWithValue("@description", "%" & rStrDescription & "%")
      sqlCmd.Parameters.AddWithValue("@agency_code", IIf(rStrAgencyCode = "", DBNull.Value, rStrAgencyCode))
      sqlCmd.Parameters.AddWithValue("@status", IIf(rStrStatus = "", DBNull.Value, rStrStatus))
      sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objMaster = New CorpPass()
        objMaster.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
        objMaster.System_Code = sqlReader.GetString(sqlReader.GetOrdinal("System_Code"))
        objMaster.App_ID = sqlReader.GetString(sqlReader.GetOrdinal("Code"))
        objMaster.App_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Description"))
        objMaster.Agency_ID = sqlReader.GetString(sqlReader.GetOrdinal("Agency_Code"))
        objMaster.Agency_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Agency_Desc"))
        objMaster.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))

        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("System_Type")).Equals(DBNull.Value)) Then
          objMaster.System_Type = sqlReader.GetString(sqlReader.GetOrdinal("System_Type"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("System_Add")).Equals(DBNull.Value)) Then
          objMaster.System_Address = sqlReader.GetString(sqlReader.GetOrdinal("System_Add"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("System_GroupCode")).Equals(DBNull.Value)) Then
          objMaster.System_GroupCode = sqlReader.GetString(sqlReader.GetOrdinal("System_GroupCode"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("System_Icon")).Equals(DBNull.Value)) Then
          objMaster.System_Icon = sqlReader.GetString(sqlReader.GetOrdinal("System_Icon"))
        End If
        If (sqlReader.GetValue(sqlReader.GetOrdinal("xStatusDesc")).Equals(DBNull.Value)) Then
          objMaster.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
        Else
          objMaster.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("xStatusDesc"))
        End If

        lstMaster.Add(objMaster)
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

    Return lstMaster

  End Function

  Public Shared Function GetMasterApplication(ByVal rStrCompanyCode As String, ByVal rStrSystemCode As String, ByVal rStrCode As String, ByRef rObjMessage As MessageObject) As CorpPass

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master user role record.                                   ---
    '-----------------------------------------------------------------------------------------

    Dim objMaster As CorpPass = Nothing
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim strSQL As String = ""

    'Dim objSystemAccess As SystemAccess
    'objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

    'conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Select a.*, b.Description as Agency_Desc "
      strSQL = strSQL & "From   CorpPass_Application as a "
      strSQL = strSQL & "         Left Join CorpPass_Agency as b on a.Agency_Code = b.Code  "
      strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
      strSQL = strSQL & "       (a.System_Code = @system_code) and "
      strSQL = strSQL & "       (a.Code = @code) "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@system_code", rStrSystemCode)
      sqlCmd.Parameters.AddWithValue("@code", rStrCode)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objMaster = New CorpPass
        objMaster.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
        objMaster.System_Code = sqlReader.GetString(sqlReader.GetOrdinal("System_Code"))
        objMaster.Agency_ID = sqlReader.GetString(sqlReader.GetOrdinal("Agency_Code"))
        objMaster.Agency_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Agency_Desc"))
        objMaster.App_ID = sqlReader.GetString(sqlReader.GetOrdinal("Code"))
        objMaster.App_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Description"))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Remarks")).Equals(DBNull.Value)) Then
          objMaster.App_Remarks = sqlReader.GetString(sqlReader.GetOrdinal("Remarks"))
        End If

        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("System_Type")).Equals(DBNull.Value)) Then
          objMaster.System_Type = sqlReader.GetString(sqlReader.GetOrdinal("System_Type"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("System_Add")).Equals(DBNull.Value)) Then
          objMaster.System_Address = sqlReader.GetString(sqlReader.GetOrdinal("System_Add"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("System_GroupCode")).Equals(DBNull.Value)) Then
          objMaster.System_GroupCode = sqlReader.GetString(sqlReader.GetOrdinal("System_GroupCode"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("System_Icon")).Equals(DBNull.Value)) Then
          objMaster.System_Icon = sqlReader.GetString(sqlReader.GetOrdinal("System_Icon"))
        End If
        objMaster.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
        objMaster.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
        objMaster.Creation_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date")), GeneralManager.GetDateTimeFullFormatConfig)
        objMaster.LastUpdated_By = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
        objMaster.LastUpdated_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("LastUpdated_Date")), GeneralManager.GetDateTimeFullFormatConfig)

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

    Return objMaster

  End Function


  Public Shared Function GetMasterApplicationNewCode(ByVal rStrCompanyCode As String, ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master user role record.                                   ---
    '-----------------------------------------------------------------------------------------

    Dim objMaster As CorpPass = Nothing
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim strSQL As String = ""
    Dim newNumber As Integer = 1
    Dim newCode As String = ""
    'Dim objSystemAccess As SystemAccess
    'objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

    'conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Select isnull(MAX(RIGHT(Code,3)),0) + 1 as NewNumber "
      strSQL = strSQL & "From   CorpPass_Application as a "
      strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
      strSQL = strSQL & "       (a.System_Code = @system_code)  "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@system_code", rStrSystemCode)

      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      If sqlReader.Read() Then
        newNumber = sqlReader.GetInt32(sqlReader.GetOrdinal("NewNumber"))
      End If
      sqlReader.Close()
      newCode = "CPD" & newNumber.ToString.PadLeft(3, "0")

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingMaster"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return newCode

  End Function


  Public Shared Sub InsertUpdateMasterApplication(ByVal rObjMaster As CorpPass, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section inserts/updates master user role record.                         ---
    '-----------------------------------------------------------------------------------------
  
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""
     'Dim objSystemAccess As SystemAccess
    'objSystemAccess = SystemAccessManager.GetServer(rObjMaster.System_Code, rObjMessage)

    'conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL

      '--- Insert / Update

      If (rObjMaster.Action = "INSERT") Then 'INSERT
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "Insert Into CorpPass_Application ( "
        strSQL = strSQL & "  Company_Code, "
        strSQL = strSQL & "  System_Code, "
        strSQL = strSQL & "  Code, "
        strSQL = strSQL & "  Agency_Code, "
        strSQL = strSQL & "  Description, "
        strSQL = strSQL & "  Sequence, "
        strSQL = strSQL & "  System_Type, "
        strSQL = strSQL & "  System_Add, "
        strSQL = strSQL & "  System_GroupCode, "
        strSQL = strSQL & "  System_Icon, "
        strSQL = strSQL & "  Remarks, "
        strSQL = strSQL & "  Status, "
        strSQL = strSQL & "  Created_By, "
        strSQL = strSQL & "  Creation_Date, "
        strSQL = strSQL & "  LastUpdated_By, "
        strSQL = strSQL & "  LastUpdated_Date) "
        strSQL = strSQL & "Values ( "
        strSQL = strSQL & "  @company_code, "
        strSQL = strSQL & "  @system_code, "
        strSQL = strSQL & "  @code, "
        strSQL = strSQL & "  @agency_code, "
        strSQL = strSQL & "  @description, "
        strSQL = strSQL & "  ( Select IsNull(Max(Sequence) + 1, 1) "
        strSQL = strSQL & "    From CorpPass_Agency Where Company_Code = @company_code And System_Code = @system_code ), "
        strSQL = strSQL & "  @system_type, "
        strSQL = strSQL & "  @system_add, "
        strSQL = strSQL & "  @system_groupcode, "
        strSQL = strSQL & "  @system_icon, "
        strSQL = strSQL & "  @remarks, "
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
        strSQL = strSQL & "Update CorpPass_Application "
        strSQL = strSQL & "Set    Description         = @description, "
        strSQL = strSQL & "       System_Type         = @system_type, "
        strSQL = strSQL & "       System_Add          = @system_add, "
        strSQL = strSQL & "       System_GroupCode    = @system_groupcode, "
        strSQL = strSQL & "       System_Icon         = @system_icon, "
        strSQL = strSQL & "       Remarks             = @remarks, "
        strSQL = strSQL & "       Status              = @status, "
        strSQL = strSQL & "       LastUpdated_By      = @lastupdated_by, "
        strSQL = strSQL & "       LastUpdated_Date    = getdate() "
        strSQL = strSQL & "Where  Company_Code        = @company_code and "
        strSQL = strSQL & "       System_Code         = @system_code and "
        strSQL = strSQL & "       Code                = @code and "
        strSQL = strSQL & "       Agency_Code         = @agency_code "
        '------------------------------------------------------------------------------------------------
      End If

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rObjMaster.Company_Code)
      sqlCmd.Parameters.AddWithValue("@system_code", rObjMaster.System_Code)
      sqlCmd.Parameters.AddWithValue("@code", rObjMaster.App_ID)
      sqlCmd.Parameters.AddWithValue("@agency_code", rObjMaster.Agency_ID)
      sqlCmd.Parameters.AddWithValue("@description", rObjMaster.App_Desc)
      sqlCmd.Parameters.AddWithValue("@system_type", rObjMaster.System_Type)
      sqlCmd.Parameters.AddWithValue("@system_add", rObjMaster.System_Address)
      sqlCmd.Parameters.AddWithValue("@system_groupcode", rObjMaster.System_GroupCode)
      sqlCmd.Parameters.AddWithValue("@system_icon", rObjMaster.System_Icon)
      sqlCmd.Parameters.AddWithValue("@remarks", rObjMaster.App_Remarks)
      sqlCmd.Parameters.AddWithValue("@status", rObjMaster.Status)
      sqlCmd.Parameters.AddWithValue("@created_by", rObjMaster.Created_By)
      sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjMaster.LastUpdated_By)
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

  Public Shared Sub DeleteMasterApplication(ByVal rObjMaster As CorpPass, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section deletes master user role record.                                 ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    'Dim objSystemAccess As SystemAccess
    'objSystemAccess = SystemAccessManager.GetServer(rObjMaster.System_Code, rObjMessage)

    'conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))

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
      'strSQL = strSQL & "Delete From ExternalApp_Master_UserRole "
      strSQL = strSQL & "Update CorpPass_Application set Status = @status "
      strSQL = strSQL & "Where  Company_Code  = @company_code and "
      strSQL = strSQL & "       System_Code   = @system_code and "
      strSQL = strSQL & "       Code          = @code "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rObjMaster.Company_Code)
      sqlCmd.Parameters.AddWithValue("@system_code", rObjMaster.System_Code)
      sqlCmd.Parameters.AddWithValue("@code", rObjMaster.Agency_ID)
      sqlCmd.Parameters.AddWithValue("@status", GeneralManager.GetStatusInactive)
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

  Public Shared Function GetMasterApplicationList(ByVal rStrSystemCode As String, ByVal rStrAgencyCode As String, ByRef rObjMessage As MessageObject) As DataSet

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
                SELECT Code, 
                  [Description] , Remarks
                FROM CorpPass_Application  
                WHERE Company_Code = @company_code
                  AND System_Code = @system_code
                  AND Agency_Code = @agency_code
                  AND Status = 'A'
                ORDER BY [Description]
              </string>
      sqlCmd.CommandText = strSql
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", GeneralManager.GetCurrentCompanyCode)
      sqlCmd.Parameters.AddWithValue("@system_code", rStrSystemCode)
      sqlCmd.Parameters.AddWithValue("@agency_code", rStrAgencyCode)
      sqlDa = New SqlDataAdapter(sqlCmd)
      sqlDa.Fill(ds)

    Catch ex As Exception
      rObjMessage.MsgCode = "GetApplications"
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

#Region "Master Role Public Functions"

  Public Shared Function GetMasterRoles(ByVal rStrCompanyCode As String, ByVal rStrSystemCode As String, ByVal rStrAgencyCode As String, ByVal rStrApplicationCode As String, ByVal rStrCode As String, ByVal rStrDescription As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of CorpPass)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master user role records.                                  ---
    '-----------------------------------------------------------------------------------------

    Dim objMaster As CorpPass
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim lstMaster As List(Of CorpPass) = New List(Of CorpPass)
    Dim strSQL As String = ""

    'Dim objSystemAccess As SystemAccess
    'objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

    'conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Select a.Company_Code, a.System_Code, a.Code, a.Description, a.Remarks, a.Sequence, c.Code as App_Code, c.Description as App_Desc, d.Code as Agency_Code, d.Description as Agency_Desc, "
      strSQL = strSQL & "       a.Status, b.Description as xStatusDesc "
      strSQL = strSQL & "From   CorpPass_Role as a "
      strSQL = strSQL & "         Left Join SYS_MasterStatus as b on a.Status = b.Code and a.Company_Code = b.Company_Code and b.Culture_Code = @culture_code "
      strSQL = strSQL & "         Left Join CorpPass_Application as c on a.App_Code = c.Code  and a.System_Code = c.System_Code "
      strSQL = strSQL & "         Left Join CorpPass_Agency as d on c.Agency_Code = d.Code  and d.System_Code = c.System_Code "
      strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
      strSQL = strSQL & "       (a.System_Code = @system_code) and "
      strSQL = strSQL & "       (a.Code like @code) and "
      strSQL = strSQL & "       (a.Description like @description) and "
      strSQL = strSQL & "       (a.App_Code = @app_code or @app_code is null) and "
      strSQL = strSQL & "       (c.Agency_Code = @agency_code or @agency_code is null) and "
      strSQL = strSQL & "       (a.Status = @status or @status is null) "

      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@system_code", rStrSystemCode)
      sqlCmd.Parameters.AddWithValue("@code", "%" & rStrCode & "%")
      sqlCmd.Parameters.AddWithValue("@description", "%" & rStrDescription & "%")
      sqlCmd.Parameters.AddWithValue("@app_code", IIf(rStrApplicationCode = "", DBNull.Value, rStrApplicationCode))
      sqlCmd.Parameters.AddWithValue("@agency_code", IIf(rStrAgencyCode = "", DBNull.Value, rStrAgencyCode))
      sqlCmd.Parameters.AddWithValue("@status", IIf(rStrStatus = "", DBNull.Value, rStrStatus))
      sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objMaster = New CorpPass()
        objMaster.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
        objMaster.System_Code = sqlReader.GetString(sqlReader.GetOrdinal("System_Code"))
        objMaster.Role_ID = sqlReader.GetString(sqlReader.GetOrdinal("Code"))
        objMaster.Role_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Description"))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Remarks")).Equals(DBNull.Value)) Then objMaster.Role_Remarks = sqlReader.GetString(sqlReader.GetOrdinal("Remarks"))
        objMaster.App_ID = sqlReader.GetString(sqlReader.GetOrdinal("App_Code"))
        objMaster.App_Desc = sqlReader.GetString(sqlReader.GetOrdinal("App_Desc"))
        objMaster.Agency_ID = sqlReader.GetString(sqlReader.GetOrdinal("Agency_Code"))
        objMaster.Agency_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Agency_Desc"))
        objMaster.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))

        If (sqlReader.GetValue(sqlReader.GetOrdinal("xStatusDesc")).Equals(DBNull.Value)) Then
          objMaster.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
        Else
          objMaster.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("xStatusDesc"))
        End If

        lstMaster.Add(objMaster)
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

    Return lstMaster

  End Function

  Public Shared Function GetMasterRole(ByVal rStrCompanyCode As String, ByVal rStrSystemCode As String, ByVal rStrCode As String, ByRef rObjMessage As MessageObject) As CorpPass

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master user role record.                                   ---
    '-----------------------------------------------------------------------------------------

    Dim objMaster As CorpPass = Nothing
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim strSQL As String = ""

    'Dim objSystemAccess As SystemAccess
    'objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

    'conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Select a.*, c.Description as Agency_Desc, b.Description as App_Desc, b.Agency_Code "
      strSQL = strSQL & "From   CorpPass_Role as a "
      strSQL = strSQL & "         Left Join CorpPass_Application as b on a.App_Code = b.Code  "
      strSQL = strSQL & "         Left Join CorpPass_Agency as c on b.Agency_Code = c.Code  "
      strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
      strSQL = strSQL & "       (a.System_Code = @system_code) and "
      strSQL = strSQL & "       (a.Code = @code) "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@system_code", rStrSystemCode)
      sqlCmd.Parameters.AddWithValue("@code", rStrCode)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objMaster = New CorpPass
        objMaster.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
        objMaster.System_Code = sqlReader.GetString(sqlReader.GetOrdinal("System_Code"))
        objMaster.App_ID = sqlReader.GetString(sqlReader.GetOrdinal("App_Code"))
        objMaster.App_Desc = sqlReader.GetString(sqlReader.GetOrdinal("App_Desc"))
        objMaster.Agency_ID = sqlReader.GetString(sqlReader.GetOrdinal("Agency_Code"))
        objMaster.Agency_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Agency_Desc"))
        objMaster.Role_ID = sqlReader.GetString(sqlReader.GetOrdinal("Code"))
        objMaster.Role_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Description"))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Remarks")).Equals(DBNull.Value)) Then objMaster.Role_Remarks = sqlReader.GetString(sqlReader.GetOrdinal("Remarks"))

        objMaster.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
        objMaster.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
        objMaster.Creation_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date")), GeneralManager.GetDateTimeFullFormatConfig)
        objMaster.LastUpdated_By = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
        objMaster.LastUpdated_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("LastUpdated_Date")), GeneralManager.GetDateTimeFullFormatConfig)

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

    Return objMaster

  End Function

  Public Shared Function GetMasterRoleNewCode(ByVal rStrCompanyCode As String, ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master user role record.                                   ---
    '-----------------------------------------------------------------------------------------

    Dim objMaster As CorpPass = Nothing
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim strSQL As String = ""
    Dim newNumber As Integer = 1
    Dim newCode As String = ""
    'Dim objSystemAccess As SystemAccess
    'objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

    'conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Select isnull(MAX(RIGHT(Code,3)),0) + 1 as NewNumber "
      strSQL = strSQL & "From   CorpPass_Role as a "
      strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
      strSQL = strSQL & "       (a.System_Code = @system_code)  "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@system_code", rStrSystemCode)

      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      If sqlReader.Read() Then
        newNumber = sqlReader.GetInt32(sqlReader.GetOrdinal("NewNumber"))
      End If
      sqlReader.Close()
      newCode = "CPR" & newNumber.ToString.PadLeft(3, "0")

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingMaster"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return newCode

  End Function


  Public Shared Sub InsertUpdateMasterRole(ByVal rObjMaster As CorpPass, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section inserts/updates master user role record.                         ---
    '-----------------------------------------------------------------------------------------
  
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""
    'Dim objSystemAccess As SystemAccess
    'objSystemAccess = SystemAccessManager.GetServer(rObjMaster.System_Code, rObjMessage)

    'conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL

      '--- Insert / Update

      If (rObjMaster.Action = "INSERT") Then 'INSERT
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "Insert Into CorpPass_Role ( "
        strSQL = strSQL & "  Company_Code, "
        strSQL = strSQL & "  System_Code, "
        strSQL = strSQL & "  Code, "
        strSQL = strSQL & "  App_Code, "
        strSQL = strSQL & "  Description, "
        strSQL = strSQL & "  Sequence, "
        strSQL = strSQL & "  Status, "
        strSQL = strSQL & "  Remarks, "
        strSQL = strSQL & "  Created_By, "
        strSQL = strSQL & "  Creation_Date, "
        strSQL = strSQL & "  LastUpdated_By, "
        strSQL = strSQL & "  LastUpdated_Date) "
        strSQL = strSQL & "Values ( "
        strSQL = strSQL & "  @company_code, "
        strSQL = strSQL & "  @system_code, "
        strSQL = strSQL & "  @code, "
        strSQL = strSQL & "  @app_code, "
        strSQL = strSQL & "  @description, "
        strSQL = strSQL & "  ( Select IsNull(Max(Sequence) + 1, 1) "
        strSQL = strSQL & "    From CorpPass_Application Where Company_Code = @company_code And System_Code = @system_code ), "
        strSQL = strSQL & "  @status, "
        strSQL = strSQL & "  @remarks, "
        strSQL = strSQL & "  @created_by, "
        strSQL = strSQL & "  getdate(), "
        strSQL = strSQL & "  @lastupdated_by, "
        strSQL = strSQL & "  getdate() "
        strSQL = strSQL & ") "
        '------------------------------------------------------------------------------------------------
      Else 'UPDATE
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "Update CorpPass_Role "
        strSQL = strSQL & "Set    Description         = @description, "
        strSQL = strSQL & "       Status              = @status, "
        strSQL = strSQL & "       Remarks              = @remarks, "
        strSQL = strSQL & "       LastUpdated_By      = @lastupdated_by, "
        strSQL = strSQL & "       LastUpdated_Date    = getdate() "
        strSQL = strSQL & "Where  Company_Code        = @company_code and "
        strSQL = strSQL & "       System_Code         = @system_code and "
        strSQL = strSQL & "       Code                = @code "

        '------------------------------------------------------------------------------------------------
      End If

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rObjMaster.Company_Code)
      sqlCmd.Parameters.AddWithValue("@system_code", rObjMaster.System_Code)
      sqlCmd.Parameters.AddWithValue("@code", rObjMaster.Role_ID)
      sqlCmd.Parameters.AddWithValue("@app_code", rObjMaster.App_ID)
      sqlCmd.Parameters.AddWithValue("@description", rObjMaster.Role_Desc)
      sqlCmd.Parameters.AddWithValue("@status", rObjMaster.Status)
      sqlCmd.Parameters.AddWithValue("@remarks", rObjMaster.Role_Remarks)
      sqlCmd.Parameters.AddWithValue("@created_by", rObjMaster.Created_By)
      sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjMaster.LastUpdated_By)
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

  Public Shared Sub DeleteMasterRole(ByVal rObjMaster As CorpPass, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section deletes master user role record.                                 ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    'Dim objSystemAccess As SystemAccess
    'objSystemAccess = SystemAccessManager.GetServer(rObjMaster.System_Code, rObjMessage)

    'conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))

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
      'strSQL = strSQL & "Delete From ExternalApp_Master_UserRole "
      strSQL = strSQL & "Update CorpPass_Role set Status = @status "
      strSQL = strSQL & "Where  Company_Code  = @company_code and "
      strSQL = strSQL & "       System_Code   = @system_code and "
      strSQL = strSQL & "       Code          = @code "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rObjMaster.Company_Code)
      sqlCmd.Parameters.AddWithValue("@system_code", rObjMaster.System_Code)
      sqlCmd.Parameters.AddWithValue("@code", rObjMaster.Agency_ID)
      sqlCmd.Parameters.AddWithValue("@status", GeneralManager.GetStatusInactive)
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

  Public Shared Function GetMasterRoleList(ByVal rStrSystemCode As String, ByVal rStrApplicationCode As String, ByRef rObjMessage As MessageObject) As DataSet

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
                SELECT Code, 
                  [Description] , Remarks 
                FROM CorpPass_Role  
                WHERE Company_Code = @company_code
                  AND System_Code = @system_code
                  AND App_Code = @app_code
                  AND Status = 'A'
                ORDER BY [Description]
              </string>
      sqlCmd.CommandText = strSql
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", GeneralManager.GetCurrentCompanyCode)
      sqlCmd.Parameters.AddWithValue("@system_code", rStrSystemCode)
      sqlCmd.Parameters.AddWithValue("@app_code", rStrApplicationCode)
      sqlDa = New SqlDataAdapter(sqlCmd)
      sqlDa.Fill(ds)

    Catch ex As Exception
      rObjMessage.MsgCode = "GetApplications"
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
