Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Linq

Imports Microsoft.VisualBasic

Public Class NCTSDB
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
            Case "Login_User_ID"
                Return "Login_User_ID"
            Case "Login_User_ID DESC"
                Return "Login_User_ID Desc"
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

    Public Shared Function GetOptionalFieldStatus(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject, Optional objSystemAccess As SystemAccess = Nothing) As NCTS
        Dim objOptionField As NCTS = New NCTS

        Dim blnLoginUserIDColumnExists As Boolean = True
        Dim blnEmailAuthenticationColumnExists As Boolean = True

        objOptionField.Login_User_ID_Exists = CheckLoginUserIDColumnExists(rStrSystemCode, rObjMessage, objSystemAccess)
        objOptionField.Email_Authentication_Exists = CheckEmailAuthenticationColumnExists(rStrSystemCode, rObjMessage, objSystemAccess)
        Return objOptionField

    End Function

    Public Shared Function GetUsers(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrLoginUserID As String, ByVal rStrUserName As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String, Optional objSystemAccess As SystemAccess = Nothing) As List(Of NCTS) 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds user records.                                              ---
        '-----------------------------------------------------------------------------------------

        Dim objUser As NCTS
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim lstUser As List(Of NCTS) = New List(Of NCTS)
        Dim strSQL As String = ""
        Dim lstEmployeeMaster As List(Of Employee) = New List(Of Employee)
        If GeneralManager.GetFilterData = 1 Then
            lstEmployeeMaster = EmployeeManager.GetEmployees("", "", "", "", "", "", "", "", "", "", rObjMessage, "")
        End If



        If objSystemAccess Is Nothing Then
            objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)
        End If

        Dim objOptionalField As NCTS
        objOptionalField = GetOptionalFieldStatus(rStrSystemCode, rObjMessage, objSystemAccess)

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))

        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            strSQL = <string>

        SELECT a.User_ID,<%= IIf(objOptionalField.Login_User_ID_Exists = True, "a.Login_User_ID", "a.User_ID") %>  AS Login_User_ID, 
          a.Password, a.User_Name,
          a.Email, <%= IIf(objOptionalField.Email_Authentication_Exists = True, "a.Email_Authentication", "''") %>  AS Email_Authentication, 
          a.ReplacementEmail, 
          a.Status, a.Active_From, a.Active_Until, a.Created_By, a.Creation_Date, a.LastUpdated_By, a.LastUpdated_Date, a.Emp_ID, 
          b.Name AS Status_Desc
        FROM User_Head<%= rStrSourceTableType %> a
          LEFT JOIN SYS_Code b ON b.SectionCode = 'ActiveInactive'  AND a.Status = b.Code AND b.CultureCode = @culture_code  
        WHERE <%= IIf(objOptionalField.Login_User_ID_Exists = True, "a.Login_User_ID", "a.User_ID") %> LIKE @login_user_id
          AND a.User_Name LIKE @user_name
          AND (a.Status = @status OR @status IS NULL)

      </string>.Value()



            If lstEmployeeMaster.Count > 0 And GeneralManager.GetFilterData = 1 Then
                strSQL = strSQL & " and (a.Emp_ID in ( "
                For i = 0 To lstEmployeeMaster.Count - 1
                    If i <> 0 Then
                        strSQL = strSQL & ","
                    End If
                    strSQL = strSQL & " @emp_id" & i.ToString & " "
                Next
                strSQL = strSQL & "   ))  "
            End If

            strSQL &= "Order By " & NCTSDB.GetUserTableSortBy(rStrSort) & " "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()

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
                objUser = New NCTS()
                objUser.System_Code = rStrSystemCode
                objUser.Source_Table_Type = rStrSourceTableType
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("User_ID")) Then objUser.User_ID = sqlReader.GetString(sqlReader.GetOrdinal("User_ID"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Login_User_ID")) Then objUser.User_Login_ID = sqlReader.GetString(sqlReader.GetOrdinal("Login_User_ID"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Password")) Then objUser.Password = sqlReader.GetString(sqlReader.GetOrdinal("Password"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("User_Name")) Then objUser.User_Name = sqlReader.GetString(sqlReader.GetOrdinal("User_Name"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Email")) Then objUser.Email = sqlReader.GetString(sqlReader.GetOrdinal("Email"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Email_Authentication")) Then objUser.Email_Authentication = sqlReader.GetString(sqlReader.GetOrdinal("Email_Authentication"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("ReplacementEmail")) Then objUser.ReplacementEmail = sqlReader.GetString(sqlReader.GetOrdinal("ReplacementEmail"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Status")) Then objUser.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Status_Desc")) Then objUser.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Status_Desc"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Active_From")) Then objUser.Active_From = sqlReader.GetDateTime(sqlReader.GetOrdinal("Active_From")).ToString(GeneralManager.GetDateTimeEntryFormatConfig)
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Active_Until")) Then objUser.Active_Until = sqlReader.GetDateTime(sqlReader.GetOrdinal("Active_Until")).ToString(GeneralManager.GetDateTimeEntryFormatConfig)
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Created_By")) Then objUser.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Creation_Date")) Then objUser.Creation_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date")).ToString(GeneralManager.GetDateTimeFullFormatConfig)
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("LastUpdated_By")) Then objUser.LastUpdated_By = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("LastUpdated_Date")) Then objUser.LastUpdated_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("LastUpdated_Date")).ToString(GeneralManager.GetDateTimeFullFormatConfig)
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Emp_ID")) Then objUser.Employee_ID = sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID"))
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

    Public Shared Function GetUser(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject) As NCTS

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a user record.                                             ---
        '-----------------------------------------------------------------------------------------

        Dim objUser As NCTS = Nothing
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim strSQL As String = ""
        Dim blnLoginUserIDColumnExists As Boolean = True
        blnLoginUserIDColumnExists = CheckLoginUserIDColumnExists(rStrSystemCode, rObjMessage)

        Dim objOptionalField As NCTS
        objOptionalField = GetOptionalFieldStatus(rStrSystemCode, rObjMessage)

        Dim objSystemAccess As SystemAccess
        objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
        conSQL.Open()
        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL


            strSQL = <string>

      SELECT  a.User_ID,<%= IIf(objOptionalField.Login_User_ID_Exists = True, "a.Login_User_ID", "a.User_ID") %>  AS Login_User_ID, 
          a.Password, a.User_Name,
          a.Email, <%= IIf(objOptionalField.Email_Authentication_Exists = True, "a.Email_Authentication", "''") %>  AS Email_Authentication, 
          a.ReplacementEmail, a.Location as Employee_Location, c.Name as [Employee_Location_Desc], 
          a.RowReadAccessDivisionOption, a.RowReadAccessDivisionIDs, a.RowWriteAccessDivisionOption, a.RowWriteAccessDivisionIDs , 
          a.Status, a.Active_From, a.Active_Until, a.Created_By, a.Creation_Date, a.LastUpdated_By, a.LastUpdated_Date, a.Emp_ID, 
          <%= IIf(rStrSourceTableType = GeneralManager.GetTemporaryTable, "a.Effective_Date,", "") %>
            b.Name AS Status_Desc
           FROM User_Head<%= rStrSourceTableType %> a
            LEFT JOIN SYS_Code b ON b.SectionCode = 'ActiveInactiveStatus'  AND a.Status = b.Code AND b.CultureCode = @culture_code  
           LEFT JOIN SYS_Code c ON c.SectionCode = 'UserLocation'  AND a.Status = c.Code AND c.CultureCode = @culture_code  
           WHERE @user_id IN (a.User_ID, a.Emp_ID)


      </string>.Value()

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()

            sqlCmd.Parameters.AddWithValue("@user_id", rStrUserID)
            sqlCmd.Parameters.AddWithValue("@culture_code", "en-us")
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.Default)

            While sqlReader.Read()
                objUser = New NCTS()
                objUser.System_Code = rStrSystemCode
                objUser.Source_Table_Type = rStrSourceTableType
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("User_ID")) Then objUser.User_ID = sqlReader.GetString(sqlReader.GetOrdinal("User_ID"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Login_User_ID")) Then objUser.User_Login_ID = sqlReader.GetString(sqlReader.GetOrdinal("Login_User_ID"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Password")) Then objUser.Password = sqlReader.GetString(sqlReader.GetOrdinal("Password"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("User_Name")) Then objUser.User_Name = sqlReader.GetString(sqlReader.GetOrdinal("User_Name"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Email")) Then objUser.Email = sqlReader.GetString(sqlReader.GetOrdinal("Email"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Email_Authentication")) Then objUser.Email_Authentication = sqlReader.GetString(sqlReader.GetOrdinal("Email_Authentication"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("ReplacementEmail")) Then objUser.ReplacementEmail = sqlReader.GetString(sqlReader.GetOrdinal("ReplacementEmail"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Employee_Location")) Then objUser.Employee_Location = sqlReader.GetString(sqlReader.GetOrdinal("Employee_Location"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Employee_Location_Desc")) Then objUser.Employee_Location_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Employee_Location_Desc"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("RowReadAccessDivisionOption")) Then objUser.Read_Division_Option = sqlReader.GetString(sqlReader.GetOrdinal("RowReadAccessDivisionOption"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("RowReadAccessDivisionIDs")) Then objUser.Read_Division_Code = sqlReader.GetString(sqlReader.GetOrdinal("RowReadAccessDivisionIDs"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("RowWriteAccessDivisionOption")) Then objUser.Write_Division_Option = sqlReader.GetString(sqlReader.GetOrdinal("RowWriteAccessDivisionOption"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("RowWriteAccessDivisionIDs")) Then objUser.Write_Division_Code = sqlReader.GetString(sqlReader.GetOrdinal("RowWriteAccessDivisionIDs"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Status")) Then objUser.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Status_Desc")) Then objUser.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Status_Desc"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Active_From")) Then objUser.Active_From = sqlReader.GetDateTime(sqlReader.GetOrdinal("Active_From")).ToString(GeneralManager.GetDateTimeEntryFormatConfig)
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Active_Until")) Then objUser.Active_Until = sqlReader.GetDateTime(sqlReader.GetOrdinal("Active_Until")).ToString(GeneralManager.GetDateTimeEntryFormatConfig)
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Created_By")) Then objUser.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Creation_Date")) Then objUser.Creation_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date")).ToString(GeneralManager.GetDateTimeFullFormatConfig)
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("LastUpdated_By")) Then objUser.LastUpdated_By = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("LastUpdated_Date")) Then objUser.LastUpdated_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("LastUpdated_Date")).ToString(GeneralManager.GetDateTimeFullFormatConfig)
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Emp_ID")) Then objUser.Employee_ID = sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID"))

                objUser.Section_ID = NCTSManager.GetUserObjectProperty().Section_ID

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
            b.Description, 
            <%= IIf(StandardUserDB.CheckColumnExists(rStrSystemCode, "Master_UserGroup", "Remarks", rObjMessage), "b.Remarks", "b.Description") %> as Remark ,
            <%= IIf(StandardUserDB.CheckColumnExists(rStrSystemCode, "Master_UserGroup", "IsRequireBrokerAssignment", rObjMessage), "b.IsRequireBrokerAssignment", "'N'") %> as IsRequireBrokerAssignment
          FROM User_Group<%= rStrSourceTableType %> a
            LEFT JOIN Master_UserGroup b ON a.Group_Code = b.Code 
          WHERE a.User_ID = @user_id
           
          ORDER by b.Description
        </string>.Value()
                sqlCmd.Parameters("@user_id").Value = objUser.User_ID


                sqlReader = sqlCmd.ExecuteReader(CommandBehavior.Default)
                While sqlReader.Read()
                    Dim objItem As NCTS.UserGroup = New NCTS.UserGroup()
                    If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Group_Code")) Then objItem.Code = sqlReader.GetString(sqlReader.GetOrdinal("Group_Code"))
                    If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Description")) Then objItem.Description = sqlReader.GetString(sqlReader.GetOrdinal("Description"))
                    If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Remark")) Then objItem.Remark = sqlReader.GetString(sqlReader.GetOrdinal("Remark"))
                    If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Active_From")) Then objItem.Active_From = sqlReader.GetDateTime(sqlReader.GetOrdinal("Active_From")).ToString(GeneralManager.GetDateTimeEntryFormatConfig())
                    If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Active_Until")) Then objItem.Active_Until = sqlReader.GetDateTime(sqlReader.GetOrdinal("Active_Until")).ToString(GeneralManager.GetDateTimeEntryFormatConfig())
                    If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("IsRequireBrokerAssignment")) Then objItem.IsRequireBrokerAssignment = sqlReader.GetString(sqlReader.GetOrdinal("IsRequireBrokerAssignment"))
                    objUser.UserGroupList.Add(objItem)
                End While
            End If

            sqlReader.Close()


            '---user Broker
            If Not objUser Is Nothing Then

                If (StandardUserDB.CheckColumnExists(rStrSystemCode, "Master_UserGroup", "IsRequireBrokerAssignment", rObjMessage)) Then

                    sqlCmd.CommandText = <string>
          SELECT a.BrokerID FROM User_Broker<%= rStrSourceTableType %> a 
          WHERE a.User_ID = @user_id 
        </string>.Value()
                    sqlCmd.Parameters("@user_id").Value = objUser.User_ID


                    sqlReader = sqlCmd.ExecuteReader(CommandBehavior.Default)
                    While sqlReader.Read()
                        Dim objItem As NCTS.UserBroker = New NCTS.UserBroker()
                        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("BrokerID")) Then objItem.ID = sqlReader.GetInt32(sqlReader.GetOrdinal("BrokerID")).ToString()
                        objUser.UserBrokerList.Add(objItem)
                    End While

                End If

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
            strSQL = strSQL & "Where  emp_id          = @emp_id "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()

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

    Public Shared Sub InsertUpdateUser(ByVal rObjUser As NCTS, ByRef rObjMessage As MessageObject)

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
        Dim strMappedCompanyCode As String = ""

        Dim objOptionalField As NCTS
        objOptionalField = GetOptionalFieldStatus(rObjUser.System_Code, rObjMessage)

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

                'If objOptionalField.Login_User_ID_Exists = False Then
                If String.IsNullOrEmpty(rObjUser.User_ID) Then rObjUser.User_ID = rObjUser.Employee_ID
                'Else
                '  If String.IsNullOrEmpty(rObjUser.User_ID) Then rObjUser.User_ID = GenerateNewID(rObjUser.System_Code, rObjUser.Company_Code, "USERHEAD")
                'End If

                strSQL = ""
                If rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable Then
                    strSQL = "if exists(select top 1 1 from User_Head" & GeneralManager.GetTemporaryTable & " where User_ID = @user_id) "
                    strSQL = strSQL & "Delete from User_Head" & GeneralManager.GetTemporaryTable & " where User_ID = @user_id "
                End If

                strSQL = strSQL & <string>

          INSERT INTO User_Head<%= rObjUser.Source_Table_Type %> 
          (
            User_ID, <%= IIf(objOptionalField.Login_User_ID_Exists = True, "Login_User_ID,", "") %> 
            User_Name, Password, 
            Email,  <%= IIf(objOptionalField.Email_Authentication_Exists = True, "Email_Authentication,", "") %>
            ReplacementEmail,Location, Status, Emp_ID, 
            RowReadAccessDivisionOption, RowReadAccessDivisionIDs, RowWriteAccessDivisionOption, RowWriteAccessDivisionIDs,
            Active_From, Active_Until, Created_By, Creation_Date, LastUpdated_By, LastUpdated_Date
            <%= IIf(rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable(), ", Effective_Date", "") %>
          ) VALUES (
            @user_id, <%= IIf(objOptionalField.Login_User_ID_Exists = True, "@login_user_id,", "") %> 
            @user_name, @password, 
            @email,  <%= IIf(objOptionalField.Email_Authentication_Exists = True, "@email_authentication,", "") %>
            @replacementemail, @location, @status, @emp_id, 
            @rowreadaccessdivisionoption, @rowreadaccessdivisionids, @rowwriteacessdivisionoption, @rowwriteaccessdivisionids,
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
          SET <%= IIf(objOptionalField.Login_User_ID_Exists = True, "Login_User_ID = @login_user_id,", "") %>  
            User_Name = @user_name, 
            Email = @email, 
            <%= IIf(objOptionalField.Email_Authentication_Exists = True, "Email_Authentication = @email_authentication,", "") %>
            ReplacementEmail = @replacementemail,
            Status = @status,
            Emp_ID = @emp_id,
            Location = @location,
            RowReadAccessDivisionOption = @rowreadaccessdivisionoption, 
            RowReadAccessDivisionIDs = @rowreadaccessdivisionids, 
            RowWriteAccessDivisionOption = @rowwriteacessdivisionoption, 
            RowWriteAccessDivisionIDs = @rowwriteaccessdivisionids,
            Active_From = CASE WHEN IsNull(Active_From, '') = '' THEN @active_from ELSE Active_From END, 
            Active_Until = @active_until,
            LastUpdated_By = @lastupdated_by,
            LastUpdated_Date = GETDATE()
            <%= IIf(rObjUser.Source_Table_Type = GeneralManager.GetTemporaryTable(), ", Effective_Date = @effective_date", "") %>
          WHERE User_ID = @user_id


        </string>.Value()


            End If

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@user_id", rObjUser.User_ID)
            sqlCmd.Parameters.AddWithValue("@login_user_id", rObjUser.User_Login_ID)
            sqlCmd.Parameters.AddWithValue("@user_name", rObjUser.User_Name)
            sqlCmd.Parameters.AddWithValue("@password", rObjUser.Password)
            sqlCmd.Parameters.AddWithValue("@email", rObjUser.Email)
            sqlCmd.Parameters.AddWithValue("@email_authentication", rObjUser.Email_Authentication)
            sqlCmd.Parameters.AddWithValue("@replacementemail", rObjUser.ReplacementEmail)
            sqlCmd.Parameters.AddWithValue("@location", rObjUser.Employee_Location)
            sqlCmd.Parameters.AddWithValue("@emp_id", rObjUser.Employee_ID)



            If (rObjUser.Read_Division_Option = "F") Then
                rObjUser.Read_Division_Code = ""
            End If

            If (rObjUser.Write_Division_Option = "F") Then
                rObjUser.Write_Division_Code = ""
            End If

            If (String.IsNullOrEmpty(rObjUser.Read_Division_Code) And rObjUser.Read_Division_Option <> "F") Then
                rObjUser.Read_Division_Option = ""
            End If

            If (String.IsNullOrEmpty(rObjUser.Write_Division_Code) And rObjUser.Write_Division_Option <> "F") Then
                rObjUser.Write_Division_Option = ""
            End If

            sqlCmd.Parameters.AddWithValue("@rowreadaccessdivisionoption", rObjUser.Read_Division_Option)
            sqlCmd.Parameters.AddWithValue("@rowreadaccessdivisionids", rObjUser.Read_Division_Code)
            sqlCmd.Parameters.AddWithValue("@rowwriteacessdivisionoption", rObjUser.Write_Division_Option)
            sqlCmd.Parameters.AddWithValue("@rowwriteaccessdivisionids", rObjUser.Write_Division_Code)
            sqlCmd.Parameters.AddWithValue("@status", rObjUser.Status)
            sqlCmd.Parameters.AddWithValue("@active_from", IIf(rObjUser.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig), rObjUser.Effective_Date))
            sqlCmd.Parameters.AddWithValue("@active_until", IIf(rObjUser.Active_Until = "", DBNull.Value, GeneralManager.GetFormattedDate(rObjUser.Active_Until)))
            sqlCmd.Parameters.AddWithValue("@created_by", rObjUser.Created_By)
            sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjUser.LastUpdated_By)
            sqlCmd.Parameters.AddWithValue("@effective_date", IIf(rObjUser.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjUser.Effective_Date & " " & rObjUser.Effective_Time))

            sqlCmd.ExecuteNonQuery()

            '---------------------------------------------------------------------------------------------------
            ' save user group
            '---------------------------------------------------------------------------------------------------
            strList = ""
            For Each objItem As NCTS.UserGroup In rObjUser.UserGroupList
                strSQL = <string>
        IF EXISTS(SELECT TOP 1 1 from User_Group<%= rObjUser.Source_Table_Type %> WHERE User_ID = @user_id AND Group_Code = @code) 
          UPDATE User_Group<%= rObjUser.Source_Table_Type %> 
          SET Active_From = CASE WHEN IsNull(Active_From, '') = '' THEN @active_from ELSE Active_From END, 
            Active_Until = @active_until, 
            LastUpdated_By = @created_by, 
            LastUpdated_Date = GETDATE() 
          WHERE User_ID = @user_id 
            AND Group_Code = @code 
        ELSE 
          INSERT INTO User_Group<%= rObjUser.Source_Table_Type %>
          ( 
            
            User_ID, 
            Group_Code, 
            Active_From, 
            Active_Until, 
            Created_By, 
            Creation_Date, 
            LastUpdated_By, 
            LastUpdated_Date 
          ) VALUES ( 
      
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
        WHERE User_ID = @user_id 
          AND Group_Code NOT IN(''<%= strList %>)
      </string>.Value()

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@user_id", rObjUser.User_ID)
            sqlCmd.ExecuteNonQuery()

            If (StandardUserDB.CheckColumnExists(rObjUser.System_Code, "Master_UserGroup", "IsRequireBrokerAssignment", rObjMessage)) Then

                '---------------------------------------------------------------------------------------------------
                ' save user Broker
                '---------------------------------------------------------------------------------------------------
                strSQL = <string>
                    DELETE User_Broker<%= rObjUser.Source_Table_Type %>  
                    WHERE User_ID = @user_id
                  </string>.Value()

                sqlCmd.CommandText = strSQL
                sqlCmd.Parameters.Clear()
                sqlCmd.Parameters.AddWithValue("@user_id", rObjUser.User_ID)
                sqlCmd.ExecuteNonQuery()

                For Each objItem As NCTS.UserBroker In rObjUser.UserBrokerList
                    strSQL = <string>
                        insert into User_Broker<%= rObjUser.Source_Table_Type %>  
                          (User_ID,BrokerID) 
                          VALUES ( 
      
                            @user_id, 
                            @brokerID
                          )
                      </string>.Value()

                    sqlCmd.CommandText = strSQL
                    sqlCmd.Parameters.Clear()
                    sqlCmd.Parameters.AddWithValue("@user_id", rObjUser.User_ID)
                    sqlCmd.Parameters.AddWithValue("@brokerID", CType(objItem.ID, Integer))
                    sqlCmd.ExecuteNonQuery()


                Next

            End If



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

    Public Shared Sub DeleteUser(ByVal rObjUser As NCTS, ByVal rMassDisabled As Boolean, ByRef rObjMessage As MessageObject)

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
          WHERE User_ID = @user_id
          DELETE User_Head<%= rObjUser.Source_Table_Type %>
          WHERE User_ID = @user_id

        </string>.Value()

                If (StandardUserDB.CheckColumnExists(rObjUser.System_Code, "Master_UserGroup", "IsRequireBrokerAssignment", rObjMessage)) Then
                    Dim strSQL2 = <string>
                      DELETE User_Broker<%= rObjUser.Source_Table_Type %>
                      WHERE User_ID = @user_id

                    </string>.Value()

                    strSQL = strSQL + " " + strSQL2
                End If

                sqlCmd.CommandText = strSQL
                sqlCmd.Parameters.Clear()
                sqlCmd.Parameters.AddWithValue("@user_id", rObjUser.User_ID)
                sqlCmd.ExecuteNonQuery()

            Else

                Dim objUserTemp As NCTS = GetUser(rObjUser.System_Code, "", rObjUser.User_ID, Nothing)
                objUserTemp.Action = "INSERT"
                objUserTemp.Status = rObjUser.Status
                objUserTemp.Source_Table_Type = GeneralManager.GetTemporaryTable()
                objUserTemp.Effective_Date = rObjUser.Effective_Date
                objUserTemp.Effective_Time = rObjUser.Effective_Time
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

    Public Shared Sub UpdateUserPassword(ByVal rObjUser As NCTS, ByRef rObjMessage As MessageObject, ByVal rBlnSendEmail As Boolean)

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

    Public Shared Sub UpdateUserStatus(ByVal rObjUser As NCTS, ByRef rObjMessage As MessageObject)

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
       
      </string>.Value()
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@user_id", rObjUser.User_ID)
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

    Public Shared Function CheckLoginUserIDColumnExists(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject, Optional objSystemAccess As SystemAccess = Nothing) As Boolean

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a user record.                                             ---
        '-----------------------------------------------------------------------------------------

        Dim objUser As NCTS = Nothing
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim strSQL As String = ""
        CheckLoginUserIDColumnExists = False

        If objSystemAccess Is Nothing Then
            objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)
        End If

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
        conSQL.Open()
        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            strSQL = <string>

        SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'User_Head' AND COLUMN_NAME = 'Login_User_ID'

      </string>.Value()

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()

            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.Default)

            If sqlReader.Read() Then
                CheckLoginUserIDColumnExists = True

            End If

            sqlReader.Close()


        Catch ex As Exception
            rObjMessage.MsgCode = "GettingUser"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.Message
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return CheckLoginUserIDColumnExists

    End Function


    Public Shared Function CheckEmailAuthenticationColumnExists(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject, Optional objSystemAccess As SystemAccess = Nothing) As Boolean

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a user record.                                             ---
        '-----------------------------------------------------------------------------------------

        Dim objUser As NCTS = Nothing
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim strSQL As String = ""
        CheckEmailAuthenticationColumnExists = False
        If objSystemAccess Is Nothing Then
            objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)
        End If

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
        conSQL.Open()
        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            strSQL = <string>

        SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'User_Head' AND COLUMN_NAME = 'Email_Authentication'

      </string>.Value()

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()

            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.Default)

            If sqlReader.Read() Then
                CheckEmailAuthenticationColumnExists = True

            End If

            sqlReader.Close()


        Catch ex As Exception
            rObjMessage.MsgCode = "GettingUser"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.Message
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return CheckEmailAuthenticationColumnExists

    End Function

    Public Shared Function CheckMobileNoColumnExists(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject) As Boolean

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a user record.                                             ---
        '-----------------------------------------------------------------------------------------

        Dim objUser As NCTS = Nothing
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim strSQL As String = ""
        CheckMobileNoColumnExists = False
        Dim objSystemAccess As SystemAccess
        objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
        conSQL.Open()
        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            strSQL = <string>

        SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'User_Head' AND COLUMN_NAME = 'Mobile_No'

      </string>.Value()

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()

            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.Default)

            If sqlReader.Read() Then
                CheckMobileNoColumnExists = True

            End If

            sqlReader.Close()


        Catch ex As Exception
            rObjMessage.MsgCode = "GettingUser"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.Message
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return CheckMobileNoColumnExists

    End Function

#End Region

#Region "Master Public Functions"

    Public Shared Function GetMasterList(ByVal rStrSystemCode As String, ByVal rStrSourceTable As String, ByVal rStrSectionCode As String, ByRef rObjMessage As MessageObject) As DataSet

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlDa As SqlDataAdapter
        Dim ds As DataSet = New DataSet()
        Dim strSql As String

        Dim blnLoginUserIDColumnExists As Boolean = True
        blnLoginUserIDColumnExists = CheckLoginUserIDColumnExists(rStrSystemCode, rObjMessage)

        Dim objSystemAccess As SystemAccess
        objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))

        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            If rStrSourceTable.ToUpper() = "SYS_CODE" Then

                '------------------------------------------------------------------------------------------------
                strSql = <string>
        SELECT '' as Code, <%= IIf(rStrSectionCode = "RowLevelAccessControlOption", "'No Access'", "''") %>  as Description , 0 as Sequence, '' as Remark, 'N' as IsRequireBrokerAssignment 
        WHERE 1 = 1
        UNION
        SELECT a.Code, a.Name , a.Sequence ,
        <%= IIf(StandardUserDB.CheckColumnExists(rStrSystemCode, rStrSourceTable, "Remarks", rObjMessage), "a.Remarks", "a.Name") %> as Remark , 
        <%= IIf(StandardUserDB.CheckColumnExists(rStrSystemCode, rStrSourceTable, "IsRequireBrokerAssignment", rObjMessage), "a.IsRequireBrokerAssignment", "'N'") %> as IsRequireBrokerAssignment 
        FROM <%= rStrSourceTable %> AS a 
        WHERE a.SectionCode = @section_code 
          AND a.Status = 'A'
        ORDER by 3,2

      </string>.Value()
                '------------------------------------------------------------------------------------------------


            Else
                '------------------------------------------------------------------------------------------------
                strSql = <string>
        SELECT '' as Code, ''  as Description ,'' as Remark, 'N' as IsRequireBrokerAssignment 
        WHERE 1 = 0
        UNION
        SELECT a.Code, a.Description , 
        <%= IIf(StandardUserDB.CheckColumnExists(rStrSystemCode, rStrSourceTable, "Remarks", rObjMessage), "a.Remarks", "a.Description") %> as Remark , 
        <%= IIf(StandardUserDB.CheckColumnExists(rStrSystemCode, rStrSourceTable, "IsRequireBrokerAssignment", rObjMessage), "a.IsRequireBrokerAssignment", "'N'") %> as IsRequireBrokerAssignment 
        FROM <%= rStrSourceTable %> AS a 
        WHERE a.Status = 'A'
        ORDER by 2 

      </string>.Value()
            End If

            sqlCmd.CommandText = strSql
            sqlCmd.Parameters.Clear()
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
            strSQL = strSQL & "Select User_Name + '(' + Emp_ID + ')' as Description, User_ID as Code "
            strSQL = strSQL & "From   User_Head as a "
            strSQL = strSQL & strEmployeeChecking & " "
            strSQL = strSQL & "Order  By " & NCTSDB.GetUserTableSortBy("") & " "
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

    Public Shared Function GetDefaultCultureCode(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject) As String

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim strSql As String

        Dim strDefaultCultureCode As String = GeneralManager.GetCultureCode

        Dim blnLoginUserIDColumnExists As Boolean = True
        blnLoginUserIDColumnExists = CheckLoginUserIDColumnExists(rStrSystemCode, rObjMessage)

        Dim objSystemAccess As SystemAccess
        objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))

        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL


            strSql = <string>
        SELECT a.CultureCode from SYS_Code a where a.Status = 'A'

      </string>.Value()



            sqlCmd.CommandText = strSql
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@section_code", "CULTURECODE")
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.Default)

            If sqlReader.Read() Then
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Code")) Then strDefaultCultureCode = sqlReader.GetString(sqlReader.GetOrdinal("Code"))

            End If

            sqlReader.Close()
        Catch ex As Exception
            rObjMessage.MsgCode = "GettingMasterList"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.Message
            Throw ex
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return strDefaultCultureCode
    End Function

    Public Shared Function GetMasterUserGroup(ByVal rStrSystemCode As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of NCTS.UserGroup) 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds user records.                                              ---
        '-----------------------------------------------------------------------------------------

        Dim objUser As NCTS.UserGroup
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim lstUser As List(Of NCTS.UserGroup) = New List(Of NCTS.UserGroup)
        Dim strSQL As String = ""

        Dim objSystemAccess As SystemAccess
        objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))

        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            strSQL = <string>

        SELECT Code, Description, 
        <%= IIf(StandardUserDB.CheckColumnExists(rStrSystemCode, "Master_UserGroup", "IsRequireBrokerAssignment", rObjMessage), "IsRequireBrokerAssignment", "'N'") %> as IsRequireBrokerAssignment 
        FROM [Master_UserGroup] a
        WHERE (a.status = @status OR @status IS NULL)
      Order by a.Name
      </string>.Value()

            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()

            sqlCmd.Parameters.AddWithValue("@status", IIf(rStrStatus = "", DBNull.Value, rStrStatus))

            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objUser = New NCTS.UserGroup()

                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Code")) Then objUser.Code = sqlReader.GetString(sqlReader.GetOrdinal("Code"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Description")) Then objUser.Description = sqlReader.GetString(sqlReader.GetOrdinal("Description"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("IsRequireBrokerAssignment")) Then objUser.IsRequireBrokerAssignment = sqlReader.GetString(sqlReader.GetOrdinal("IsRequireBrokerAssignment"))
                lstUser.Add(objUser)

            End While
            sqlReader.Close()

        Catch ex As Exception
            rObjMessage.MsgCode = "GettingUserGroupSite"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.Message
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return lstUser

    End Function


    Public Shared Function GetMasterDivision(ByVal rStrSystemCode As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of NCTS.Division) 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds user records.                                              ---
        '-----------------------------------------------------------------------------------------

        Dim objUser As NCTS.Division
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim lstUser As List(Of NCTS.Division) = New List(Of NCTS.Division)
        Dim strSQL As String = ""

        Dim objSystemAccess As SystemAccess
        objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))

        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            strSQL = <string>

        SELECT a.[Id] , a.[Name] 
        FROM [Division] a
        WHERE (a.status = @status OR @status IS NULL)
      Order by a.Name
      </string>.Value()

            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()

            sqlCmd.Parameters.AddWithValue("@status", IIf(rStrStatus = "", DBNull.Value, rStrStatus))

            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objUser = New NCTS.Division()

                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("ID")) Then objUser.ID = sqlReader.GetInt32(sqlReader.GetOrdinal("ID"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Name")) Then objUser.Name = sqlReader.GetString(sqlReader.GetOrdinal("Name"))

                lstUser.Add(objUser)

            End While
            sqlReader.Close()

        Catch ex As Exception
            rObjMessage.MsgCode = "GettingUserGroupSite"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.Message
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return lstUser

    End Function

    Public Shared Function GetBroker(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject) As DataSet

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds user records.                                              ---
        '-----------------------------------------------------------------------------------------
        Dim dtsThis As New DataSet


        Dim conSQL As SqlConnection
            Dim sqlCmd As SqlCommand

            Dim lstUser As List(Of NCTS.Division) = New List(Of NCTS.Division)
            Dim strSQL As String = ""

            Dim objSystemAccess As SystemAccess
            objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

            conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))

            conSQL.Open()

            Try

                sqlCmd = New SqlCommand()
                sqlCmd.Connection = conSQL



                If (StandardUserDB.CheckColumnExists(rStrSystemCode, "Master_UserGroup", "IsRequireBrokerAssignment", rObjMessage)) Then

                    strSQL = <string>
select 0 as ID, '' as Name 
            union  
        SELECT bp.ID, bp.Name  FROM BusinessPartnerRole bpr INNER JOIN
CompanyGroupBusinessPartner cgbp ON bpr.BusinessPartnerID = cgbp.BusinessPartnerID INNER JOIN
BusinessPartner bp ON bp.ID = bpr.BusinessPartnerID INNER JOIN
CompanyGroup cg on cg.ID = cgbp.CompanyGroupID
WHERE bpr.Role = 'BROKER' AND bpr.Status = 'A' AND bp.Status = 'A' AND cg.IsOwnGroup = 'Y'

      </string>.Value()

                Else

                    strSQL = <string>
select 0 as ID, '' as Name 
      </string>.Value()

                End If

                '------------------------------------------------------------------------------------------------

                sqlCmd.CommandText = strSQL
                sqlCmd.Parameters.Clear()

                Dim sqlAdapter = New SqlDataAdapter(sqlCmd)
                sqlAdapter.Fill(dtsThis)


            Catch ex As Exception
                rObjMessage.MsgCode = "GetBroker"
                rObjMessage.MsgType = "E"
                rObjMessage.MsgBody = ex.Message
                Throw
            Finally
                conSQL.Close()
                conSQL.Dispose()
            End Try



        Return dtsThis

    End Function

#End Region


End Class