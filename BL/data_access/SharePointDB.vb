Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Linq

Public Class SharePointDB
  Inherits BaseUserDB

#Region "Private Functions"

  Private Shared Function GetUserTableSortBy(ByVal rStrSort As String) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section sets sorting setting.                                             ---
    '-----------------------------------------------------------------------------------------

    Select Case rStrSort
      Case ""
        Return "User_Name"

      Case Else
        Return rStrSort
    End Select

  End Function

#End Region

#Region "User Public Functions"

  Public Shared Function GetUsers(ByVal rStrCompanyCode As String, ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByVal rStrUserName As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of SharePoint)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds user records.                                              ---
    '-----------------------------------------------------------------------------------------

    Dim objUser As SharePoint
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim lstUser As List(Of SharePoint) = New List(Of SharePoint)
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
      strSQL = strSQL & "From   SharePoint_User" & rStrSourceTableType & " as a "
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
      strSQL = strSQL & "Order  By " & SharePointDB.GetUserTableSortBy(rStrSort) & " "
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
        objUser = New SharePoint()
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

  Public Shared Function GetUser(ByVal rStrCompanyCode As String, ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject) As SharePoint

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a user record.                                             ---
    '-----------------------------------------------------------------------------------------

    Dim objUser As SharePoint = Nothing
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
      strSQL = strSQL & "From   SharePoint_User" & rStrSourceTableType & " "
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
        objUser = New SharePoint()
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
          select a.*, b.Description as AccessRight_Description, b.Group_Code, c.Description as Group_Description  
          FROM SharePoint_UserAccessRight<%= rStrSourceTableType %> a
         LEFT JOIN SharePoint_AccessRight b on b.Company_Code = a.Company_Code and b.System_Code = a.System_Code  and b.Code = a.AccessRight_Code 
         LEFT JOIN SharePoint_Group c on c.Company_Code = b.Company_Code  and c.System_Code = b.System_Code and c.Code = b.Group_Code 
           WHERE a.User_ID = @user_id 
                  and a.System_Code  = @system_code 
        ORDER by  c.Description, b.Description
        </string>.Value()
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.AddWithValue("@user_id", rStrUserID)
        sqlCmd.Parameters.AddWithValue("@system_code", rStrSystemCode)
        sqlReader = sqlCmd.ExecuteReader(CommandBehavior.Default)
        While sqlReader.Read()
          Dim objItem As SharePoint.UserDetail = New SharePoint.UserDetail()
          If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("AccessRight_Code")) Then objItem.AccessRight_ID = sqlReader.GetString(sqlReader.GetOrdinal("AccessRight_Code"))
          If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("AccessRight_Description")) Then objItem.AccessRight_Desc = sqlReader.GetString(sqlReader.GetOrdinal("AccessRight_Description"))
          If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Group_Code")) Then objItem.Group_ID = sqlReader.GetString(sqlReader.GetOrdinal("Group_Code"))
          If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Group_Description")) Then objItem.Group_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Group_Description"))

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


  Public Shared Function GetUserByEmployeeID(ByVal rStrCompanyCode As String, ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrEmpID As String, ByRef rObjMessage As MessageObject) As SharePoint

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a user record.                                             ---
    '-----------------------------------------------------------------------------------------

    Dim objUser As SharePoint = Nothing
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
      strSQL = strSQL & "From   SharePoint_User" & rStrSourceTableType & " "
      strSQL = strSQL & "Where  (Emp_ID      = @emp_id)     "
      strSQL = strSQL & "   and (System_Code  = @system_code) "
      strSQL = strSQL & "   and Company_Code  = @company_code "

      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@emp_id", rStrEmpID)
      sqlCmd.Parameters.AddWithValue("@system_code", rStrSystemCode)
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.Default)

      While sqlReader.Read()
        objUser = New SharePoint()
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
          select a.*, b.Description as AccessRight_Description, b.Group_Code, c.Description as Group_Description  
          FROM SharePoint_UserAccessRight<%= rStrSourceTableType %> a
         LEFT JOIN SharePoint_AccessRight b on b.Company_Code = a.Company_Code and b.Code = a.AccessRight_Code 
          LEFT JOIN SharePoint_Group c on c.Company_Code = b.Company_Code and c.Code = b.Group_Code 
           WHERE a.User_ID = @user_id
          and a.System_Code = @system_code 
        ORDER by  c.Description, b.Description
        </string>.Value()
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.AddWithValue("@user_id", objUser.User_ID)
        sqlCmd.Parameters.AddWithValue("@system_code", rStrSystemCode)
        sqlReader = sqlCmd.ExecuteReader(CommandBehavior.Default)
        While sqlReader.Read()
          Dim objItem As SharePoint.UserDetail = New SharePoint.UserDetail()
          If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("AccessRight_Code")) Then objItem.AccessRight_ID = sqlReader.GetString(sqlReader.GetOrdinal("AccessRight_Code"))
          If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("AccessRight_Description")) Then objItem.AccessRight_Desc = sqlReader.GetString(sqlReader.GetOrdinal("AccessRight_Description"))
          If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Group_Code")) Then objItem.Group_ID = sqlReader.GetString(sqlReader.GetOrdinal("Group_Code"))
          If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Group_Description")) Then objItem.Group_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Group_Description"))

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

                 UPDATE SharePoint_User<%= rObjUser.Source_Table_Type %>
                 SET User_ID = User_ID 
                    <%= IIf(rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable, ", Effective_Date = @Effective_Date", "") %>
                 WHERE User_ID = @user_id
                and System_Code = @system_code

               </string>.Value()
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@programid", objSystemAccess.Remark)
      sqlCmd.Parameters.AddWithValue("@user_id", rObjUser.User_ID)
      sqlCmd.Parameters.AddWithValue("@system_code", rObjUser.System_Code)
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

  Public Shared Sub InsertUpdateUser(ByVal rObjUser As SharePoint, ByRef rObjMessage As MessageObject)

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

                IF EXISTS(SELECT TOP 1 1 FROM SharePoint_User<%= rObjUser.Source_Table_Type %> WHERE User_ID = @user_id)
                BEGIN
                  UPDATE SharePoint_User<%= rObjUser.Source_Table_Type %>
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
                  INSERT INTO SharePoint_User<%= rObjUser.Source_Table_Type %>(Company_Code,  System_Code, User_ID, User_Name,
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
      For Each objItem As SharePoint.UserDetail In rObjUser.UserDetailList
        strSQL = <string>
        IF EXISTS(SELECT TOP 1 1 from SharePoint_UserAccessRight<%= rObjUser.Source_Table_Type %> WHERE System_Code = @system_code and User_ID = @user_id AND AccessRight_Code = @accessright_code) 
          UPDATE SharePoint_UserAccessRight<%= rObjUser.Source_Table_Type %> 
          SET  LastUpdated_By = @lastupdated_by, LastUpdated_Date = getdate() 
          WHERE System_Code = @system_code and User_ID = @user_id and AccessRight_Code = @accessright_code 
        ELSE 
          INSERT INTO SharePoint_UserAccessRight<%= rObjUser.Source_Table_Type %>
          ( 
            Company_Code, 
            System_Code , 
            User_ID, 
            AccessRight_Code, 
            Created_By,
            Creation_Date,
            LastUpdated_By,
            LastUpdated_Date
          ) VALUES ( 
            @company_code, 
            @system_code , 
            @user_id, 
            @accessright_code, 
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
        sqlCmd.Parameters.AddWithValue("@accessright_code", objItem.AccessRight_ID)
        sqlCmd.Parameters.AddWithValue("@created_by", rObjUser.Created_By)
        sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjUser.LastUpdated_By)
        sqlCmd.ExecuteNonQuery()

        lstExist.Add(objItem.AccessRight_ID)
      Next

      strSQL = <string>
        DELETE SharePoint_UserAccessRight<%= rObjUser.Source_Table_Type %>
        WHERE System_Code = @system_code
          AND User_ID = @user_id
          AND NOT AccessRight_Code IN (''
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

  Public Shared Sub DeleteUser(ByVal rObjUser As SharePoint, ByVal rMassDisabled As Boolean, ByRef rObjMessage As MessageObject)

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

          DELETE SharePoint_UserAccessRight<%= rObjUser.Source_Table_Type %>
          WHERE System_Code = @system_code
            AND User_ID = @user_id

          DELETE SharePoint_User<%= rObjUser.Source_Table_Type %>
          WHERE System_Code = @system_code
            AND User_ID = @user_id
   
        </string>.Value()

        sqlCmd.CommandText = strSQL
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.AddWithValue("@system_code", rObjUser.System_Code)
        sqlCmd.Parameters.AddWithValue("@user_id", rObjUser.User_ID)
        sqlCmd.ExecuteNonQuery()

      Else

        Dim objUserTemp As SharePoint = GetUser(GeneralManager.GetCurrentCompanyCode, rObjUser.System_Code, "", rObjUser.User_ID, Nothing)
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

  Public Shared Sub UpdateUserStatus(ByVal rObjUser As SharePoint, ByRef rObjMessage As MessageObject)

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

        UPDATE SharePoint_User
        SET Status = @status
        WHERE user_id = @user_id 
        and System_Code = @system_code 
      </string>.Value()
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@user_id", rObjUser.User_ID)
      sqlCmd.Parameters.AddWithValue("@system_code", rObjUser.System_Code)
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
                 From   SharePoint_User as a JOIN SharePoint_UserAccessRight b ON a.User_ID = b.User_ID and a.System_Code = b.System_Code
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

#End Region

#Region "Group Master Public Functions"

  Public Shared Function GetMasterGroups(ByVal rStrCompanyCode As String, ByVal rStrSystemCode As String, ByVal rStrCode As String, ByVal rStrDescription As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of SharePoint)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master user role records.                                  ---
    '-----------------------------------------------------------------------------------------

    Dim objMaster As SharePoint
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim lstMaster As List(Of SharePoint) = New List(Of SharePoint)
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
      strSQL = strSQL & "From   SharePoint_Group as a "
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
        objMaster = New SharePoint()
        objMaster.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
        objMaster.System_Code = sqlReader.GetString(sqlReader.GetOrdinal("System_Code"))
        objMaster.Group_ID = sqlReader.GetString(sqlReader.GetOrdinal("Code"))
        objMaster.Group_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Description"))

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

  Public Shared Function GetMasterGroup(ByVal rStrCompanyCode As String, ByVal rStrSystemCode As String, ByVal rStrCode As String, ByRef rObjMessage As MessageObject) As SharePoint

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master user role record.                                   ---
    '-----------------------------------------------------------------------------------------

    Dim objMaster As SharePoint = Nothing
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
      strSQL = strSQL & "From   SharePoint_Group as a "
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
        objMaster = New SharePoint
        objMaster.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
        objMaster.System_Code = sqlReader.GetString(sqlReader.GetOrdinal("System_Code"))
        objMaster.Group_ID = sqlReader.GetString(sqlReader.GetOrdinal("Code"))
        objMaster.Group_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Description"))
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

  Public Shared Function GetMasterGroupNewCode(ByVal rStrCompanyCode As String, ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master user role record.                                   ---
    '-----------------------------------------------------------------------------------------

    Dim objMaster As SharePoint = Nothing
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
      strSQL = strSQL & "From   SharePoint_Group as a "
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
      newCode = "SPG" & newNumber.ToString.PadLeft(3, "0")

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

  Public Shared Sub InsertUpdateMasterGroup(ByVal rObjMaster As SharePoint, ByRef rObjMessage As MessageObject)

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
        strSQL = strSQL & "Insert Into SharePoint_Group ( "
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
        strSQL = strSQL & "    From SharePoint_Group Where Company_Code = @company_code And System_Code = @system_code ), "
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
        strSQL = strSQL & "Update SharePoint_Group "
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
      sqlCmd.Parameters.AddWithValue("@code", rObjMaster.Group_ID)
      sqlCmd.Parameters.AddWithValue("@description", rObjMaster.Group_Desc)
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

  Public Shared Sub DeleteMasterGroup(ByVal rObjMaster As SharePoint, ByRef rObjMessage As MessageObject)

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

      strSQL = strSQL & "Update SharePoint_Group set Status = @status "
      strSQL = strSQL & "Where  Company_Code  = @company_code and "
      strSQL = strSQL & "       System_Code   = @system_code and "
      strSQL = strSQL & "       Code          = @code "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rObjMaster.Company_Code)
      sqlCmd.Parameters.AddWithValue("@system_code", rObjMaster.System_Code)
      sqlCmd.Parameters.AddWithValue("@code", rObjMaster.Group_ID)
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

  Public Shared Function GetMasterGroupList(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject) As DataSet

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
                FROM SharePoint_Group 
                WHERE Company_Code = @company_code
                  AND System_Code = @system_code 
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


#Region "Master AccessRight Public Functions"

  Public Shared Function GetMasterAccessRights(ByVal rStrCompanyCode As String, ByVal rStrSystemCode As String, ByVal rStrGroupCode As String, ByVal rStrCode As String, ByVal rStrDescription As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of SharePoint)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master user role records.                                  ---
    '-----------------------------------------------------------------------------------------

    Dim objMaster As SharePoint
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim lstMaster As List(Of SharePoint) = New List(Of SharePoint)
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
      strSQL = strSQL & "Select a.Company_Code, a.System_Code, a.Code, a.Description, a.Sequence, c.Code as Group_Code, c.Description as Group_Desc,  "
      strSQL = strSQL & "       a.Status, b.Description as xStatusDesc "
      strSQL = strSQL & "From   SharePoint_AccessRight as a "
      strSQL = strSQL & "         Left Join SYS_MasterStatus as b on a.Status = b.Code and a.Company_Code = b.Company_Code and b.Culture_Code = @culture_code "
      strSQL = strSQL & "         Left Join SharePoint_Group as c on a.Group_Code = c.Code  "
      strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
      strSQL = strSQL & "       (a.System_Code = @system_code) and "
      strSQL = strSQL & "       (a.Code like @code) and "
      strSQL = strSQL & "       (a.Description like @description) and "
      strSQL = strSQL & "       (a.Group_Code = @group_code or @group_code is null) and "
      strSQL = strSQL & "       (a.Status = @status or @status is null) "

      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@system_code", rStrSystemCode)
      sqlCmd.Parameters.AddWithValue("@code", "%" & rStrCode & "%")
      sqlCmd.Parameters.AddWithValue("@description", "%" & rStrDescription & "%")
      sqlCmd.Parameters.AddWithValue("@group_code", IIf(rStrGroupCode = "", DBNull.Value, rStrGroupCode))
      sqlCmd.Parameters.AddWithValue("@status", IIf(rStrStatus = "", DBNull.Value, rStrStatus))
      sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objMaster = New SharePoint()
        objMaster.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
        objMaster.System_Code = sqlReader.GetString(sqlReader.GetOrdinal("System_Code"))
        objMaster.AccessRight_ID = sqlReader.GetString(sqlReader.GetOrdinal("Code"))
        objMaster.AccessRight_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Description"))
        objMaster.Group_ID = sqlReader.GetString(sqlReader.GetOrdinal("Group_Code"))
        objMaster.Group_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Group_Desc"))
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

  Public Shared Function GetMasterAccessRight(ByVal rStrCompanyCode As String, ByVal rStrSystemCode As String, ByVal rStrCode As String, ByRef rObjMessage As MessageObject) As SharePoint

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master user role record.                                   ---
    '-----------------------------------------------------------------------------------------

    Dim objMaster As SharePoint = Nothing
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
      strSQL = strSQL & "Select a.*, b.Description as Group_desc "
      strSQL = strSQL & "From   SharePoint_AccessRight as a "
      strSQL = strSQL & "         Left Join SharePoint_Group as b on a.Group_Code = b.Code  "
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
        objMaster = New SharePoint
        objMaster.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
        objMaster.System_Code = sqlReader.GetString(sqlReader.GetOrdinal("System_Code"))
        objMaster.Group_ID = sqlReader.GetString(sqlReader.GetOrdinal("App_Code"))
        objMaster.Group_Desc = sqlReader.GetString(sqlReader.GetOrdinal("App_Desc"))
        objMaster.AccessRight_ID = sqlReader.GetString(sqlReader.GetOrdinal("Code"))
        objMaster.AccessRight_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Description"))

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

  Public Shared Function GetMasterAccessRightNewCode(ByVal rStrCompanyCode As String, ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master user role record.                                   ---
    '-----------------------------------------------------------------------------------------

    Dim objMaster As SharePoint = Nothing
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
      strSQL = strSQL & "From   SharePoint_AccessRight as a "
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
      newCode = "SPA" & newNumber.ToString.PadLeft(3, "0")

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


  Public Shared Sub InsertUpdateMasterAccessRight(ByVal rObjMaster As SharePoint, ByRef rObjMessage As MessageObject)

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
        strSQL = strSQL & "Insert Into SharePoint_AccessRight ( "
        strSQL = strSQL & "  Company_Code, "
        strSQL = strSQL & "  System_Code, "
        strSQL = strSQL & "  Code, "
        strSQL = strSQL & "  Group_Code, "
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
        strSQL = strSQL & "  @group_code, "
        strSQL = strSQL & "  @description, "
        strSQL = strSQL & "  ( Select IsNull(Max(Sequence) + 1, 1) "
        strSQL = strSQL & "    From SharePoint_AccessRight Where Company_Code = @company_code And System_Code = @system_code ), "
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
        strSQL = strSQL & "Update SharePoint_AccessRight "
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
      sqlCmd.Parameters.AddWithValue("@code", rObjMaster.AccessRight_ID)
      sqlCmd.Parameters.AddWithValue("@group_code", rObjMaster.Group_ID)
      sqlCmd.Parameters.AddWithValue("@description", rObjMaster.AccessRight_Desc)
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

  Public Shared Sub DeleteMasterAccessRight(ByVal rObjMaster As SharePoint, ByRef rObjMessage As MessageObject)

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
      strSQL = strSQL & "Update SharePoint_AccessRight set Status = @status "
      strSQL = strSQL & "Where  Company_Code  = @company_code and "
      strSQL = strSQL & "       System_Code   = @system_code and "
      strSQL = strSQL & "       Code          = @code "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rObjMaster.Company_Code)
      sqlCmd.Parameters.AddWithValue("@system_code", rObjMaster.System_Code)
      sqlCmd.Parameters.AddWithValue("@code", rObjMaster.AccessRight_ID)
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

  Public Shared Function GetMasterAccessRightList(ByVal rStrSystemCode As String, ByVal rStrGroupCode As String, ByRef rObjMessage As MessageObject) As DataSet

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
                FROM SharePoint_AccessRight  
                WHERE Company_Code = @company_code
                  AND System_Code = @system_code
                  AND Group_Code = @group_code
                ORDER BY [Description]
              </string>
      sqlCmd.CommandText = strSql
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", GeneralManager.GetCurrentCompanyCode)
      sqlCmd.Parameters.AddWithValue("@system_code", rStrSystemCode)
      sqlCmd.Parameters.AddWithValue("@group_code", rStrGroupCode)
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
