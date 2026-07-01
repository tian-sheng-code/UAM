Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic

Public Class ExternalDB

#Region "Private Functions"

    Private Shared Function GetUserTableSortBy(ByVal rStrSort As String) As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section sets sorting setting for Server List.                             ---
        '-----------------------------------------------------------------------------------------

        Select Case LCase(rStrSort)
            Case "user_id"
                Return "a.User_ID"
            Case "user_id desc"
                Return "a.User_ID DESC"
            Case "user_name"
                Return "a.User_Name"
            Case "user_name desc"
                Return "a.User_Name DESC"
            Case "email"
                Return "a.Email"
            Case "email desc"
                Return "a.Email DESC"
            Case "status"
                Return "a.Status"
            Case "status desc"
                Return "a.Status DESC"
            Case Else
                Return "a.User_Name"
        End Select

    End Function

    Private Shared Function GetUserRoleTableSortBy(ByVal rStrSort As String) As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section sets sorting setting.                                             ---
        '-----------------------------------------------------------------------------------------

        Select Case rStrSort
            Case "UserRole_Code"
                Return "a.UserRole_Code"
            Case "UserRole_Desc"
                Return "b.Description"
            Case "UserRole_Code DESC"
                Return "a.UserRole_Code Desc"
            Case "UserRole_Desc DESC"
                Return "b.Description Desc"
            Case Else
                Return "a.UserRole_Code"
        End Select

    End Function

    Private Shared Function GetMasterUserRoleTableSortBy(ByVal rStrSort As String) As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section sets sorting setting.                                             ---
        '-----------------------------------------------------------------------------------------

        Select Case rStrSort
            Case "Code"
                Return "a.Code"
            Case "Code DESC"
                Return "a.Code Desc"
            Case "Description"
                Return "a.Description"
            Case "Description DESC"
                Return "a.Description Desc"
            Case "Status_Desc"
                Return "b.Description"
            Case "Status_Desc DESC"
                Return "b.Description Desc"
            Case "Sequence"
                Return "a.Sequence"
            Case "Sequence DESC"
                Return "a.Sequence Desc"
            Case Else 'Description
                Return "a.Description"
        End Select

    End Function

    Private Shared Function GetUserDatabaseTableSortBy(ByVal rStrSort As String) As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section sets sorting setting.                                             ---
        '-----------------------------------------------------------------------------------------

        Select Case rStrSort
            Case "UserDatabase_Code"
                Return "a.UserDatabase_Code"
            Case "UserDatabase_Desc"
                Return "b.Description"
            Case "UserDatabase_Code DESC"
                Return "a.UserDatabase_Code Desc"
            Case "UserDatabase_Desc DESC"
                Return "b.Description Desc"
            Case Else
                Return "a.UserDatabase_Code"
        End Select

    End Function

    Private Shared Function GetMasterUserDatabaseTableSortBy(ByVal rStrSort As String) As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section sets sorting setting.                                             ---
        '-----------------------------------------------------------------------------------------

        Select Case rStrSort
            Case "Code"
                Return "a.Code"
            Case "Code DESC"
                Return "a.Code Desc"
            Case "Description"
                Return "a.Description"
            Case "Description DESC"
                Return "a.Description Desc"
            Case "Status_Desc"
                Return "b.Description"
            Case "Status_Desc DESC"
                Return "b.Description Desc"
            Case "Sequence"
                Return "a.Sequence"
            Case "Sequence DESC"
                Return "a.Sequence Desc"
            Case Else 'Description
                Return "a.Description"
        End Select

    End Function

#End Region

#Region "Public Functions (User)"

    Public Shared Function GetUsers(ByVal rStrCompanyCode As String, ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByVal rStrUserName As String, ByVal rStrEmail As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String, Optional ByVal includeRole As Boolean = False) As List(Of External) 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. This section bind users records.                                            ---
        '-----------------------------------------------------------------------------------------

        Dim objExternal As External
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim lstExternal As List(Of External) = New List(Of External)
        Dim strSQL As String = ""
        Dim i As Integer = 0
        Dim lstEmployeeMaster As List(Of Employee) = New List(Of Employee)
        If GeneralManager.GetFilterData = 1 Then
            lstEmployeeMaster = EmployeeManager.GetEmployees("", "", "", "", "", "", "", "", "", "", "", rObjMessage, "")
        End If

        Dim objSystemAccess As SystemAccess
        objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

        'conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select * "
            strSQL = strSQL & "From   ExternalApp_User" & rStrSourceTableType & " as a "
            strSQL = strSQL & "Where  (a.User_ID = @user_id or @user_id is null) "
            strSQL = strSQL & "   and (a.User_Name like @user_name or @user_name is null)"
            strSQL = strSQL & "   and (a.Email like @email or @email is null)"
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
            strSQL = strSQL & "Order  By " & ExternalDB.GetUserTableSortBy(rStrSort) & " "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@system_code", rStrSystemCode)
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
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
                objExternal = New External()
                objExternal.System_Code = rStrSystemCode
                objExternal.System_Description = objSystemAccess.System_Description
                objExternal.System_CompanyName = objSystemAccess.System_CompanyName
                objExternal.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code")).Trim
                objExternal.User_ID = sqlReader.GetString(sqlReader.GetOrdinal("User_ID")).Trim
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("User_Name")).Equals(DBNull.Value)) Then
                    objExternal.User_Name = sqlReader.GetString(sqlReader.GetOrdinal("User_Name"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Emp_ID")).Equals(DBNull.Value)) Then
                    objExternal.Employee_ID = sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Email")).Equals(DBNull.Value)) Then
                    objExternal.Email = sqlReader.GetString(sqlReader.GetOrdinal("Email"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Status")).Equals(DBNull.Value)) Then
                    objExternal.Status_User = sqlReader.GetString(sqlReader.GetOrdinal("Status")).Trim
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Created_By")).Equals(DBNull.Value)) Then
                    objExternal.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("Created_By")).Trim
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Creation_Date")).Equals(DBNull.Value)) Then
                    objExternal.Creation_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("LastUpdated_By")).Equals(DBNull.Value)) Then
                    objExternal.LastUpdated_By = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By")).Trim
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("LastUpdated_Date")).Equals(DBNull.Value)) Then
                    objExternal.LastUpdated_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("LastUpdated_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
                End If
                If rStrSourceTableType = GeneralManager.GetTemporaryTable Then
                    If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Effective_Date")).Equals(DBNull.Value)) Then
                        objExternal.Effective_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
                        objExternal.Effective_Time = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetTimeEntryFormatConfig)
                    End If
                End If

                If (includeRole) Then
                    objExternal.Roles = GetUserRole(rStrCompanyCode, rStrSystemCode, objExternal.User_ID, rStrSourceTableType, rObjMessage)
                End If

                lstExternal.Add(objExternal)
            End While
            sqlReader.Close()
            Dim objMaster As Master
            For i = 0 To lstExternal.Count - 1
                objExternal = lstExternal(i)
                objMaster = MasterManager.GetSYS_UserHeadStatus(objExternal.Status_User, rObjMessage)
                objExternal.Status_User_Desc = objMaster.Description
            Next
            If rStrSourceTableType = GeneralManager.GetTemporaryTable() Then
                'Dim objApproval As Approval
                For i = 0 To lstExternal.Count - 1
                    objExternal = lstExternal(i)
                    'objApproval = ApprovalManager.GetApprovalStatus(rStrSystemCode, objExternal.User_ID, rObjMessage)
                    'objExternal.Approval_Status = objApproval.Status
                    'objExternal.Approval_Status_Desc = objApproval.Status_Desc
                    'objExternal.Approver1_Remark = ""
                    'If objApproval.Approver1_Remark <> "" Then
                    '  objExternal.Approver1_Remark = objExternal.Approver1_Remark & objApproval.Approver1_ByName & ": " & objApproval.Approver1_Remark & "<br />"
                    'End If
                    'If objApproval.Approver2_Remark <> "" Then
                    '  objExternal.Approver1_Remark = objExternal.Approver1_Remark & objApproval.Approver2_ByName & ": " & objApproval.Approver2_Remark & "<br />"
                    'End If
                    objExternal.Source_Table_Type = GeneralManager.GetTemporaryTable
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

        Return lstExternal

    End Function


    Public Shared Function GetUser(ByVal rStrCompanyCode As String, ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject) As External 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. This section bind User records.                                            ---
        '-----------------------------------------------------------------------------------------

        Dim objExternal As External = New External()
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader

        Dim strSQL As String = ""
        Dim i As Integer = 0
        Dim objSystemAccess As SystemAccess
        objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

        'conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select * "
            strSQL = strSQL & "From   ExternalApp_User" & rStrSourceTableType & " "
            strSQL = strSQL & "Where  (User_ID      = @user_id)     "
            strSQL = strSQL & "   and (System_Code  = @system_code) "
            strSQL = strSQL & "   and Company_Code  = @company_code "

            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@user_id", rStrUserID)
            sqlCmd.Parameters.AddWithValue("@system_code", rStrSystemCode)
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objExternal = New External()
                objExternal.System_Code = rStrSystemCode
                objExternal.System_Description = objSystemAccess.System_Description
                objExternal.System_CompanyName = objSystemAccess.System_CompanyName
                objExternal.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code")).Trim
                objExternal.User_ID = sqlReader.GetString(sqlReader.GetOrdinal("User_ID")).Trim
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("User_Name")).Equals(DBNull.Value)) Then
                    objExternal.User_Name = sqlReader.GetString(sqlReader.GetOrdinal("User_Name"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Emp_ID")).Equals(DBNull.Value)) Then
                    objExternal.Employee_ID = sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Email")).Equals(DBNull.Value)) Then
                    objExternal.Email = sqlReader.GetString(sqlReader.GetOrdinal("Email"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Status")).Equals(DBNull.Value)) Then
                    objExternal.Status_User = sqlReader.GetString(sqlReader.GetOrdinal("Status")).Trim
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Created_By")).Equals(DBNull.Value)) Then
                    objExternal.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("Created_By")).Trim
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Creation_Date")).Equals(DBNull.Value)) Then
                    objExternal.Creation_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("LastUpdated_By")).Equals(DBNull.Value)) Then
                    objExternal.LastUpdated_By = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By")).Trim
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("LastUpdated_Date")).Equals(DBNull.Value)) Then
                    objExternal.LastUpdated_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("LastUpdated_Date")), GeneralManager.GetDateTimeFullFormatConfig)
                End If
                If rStrSourceTableType = GeneralManager.GetTemporaryTable Then
                    If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Effective_Date")).Equals(DBNull.Value)) Then
                        objExternal.Effective_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
                        objExternal.Effective_Time = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetTimeEntryFormatConfig)
                    End If
                End If
            End While
            sqlReader.Close()

            ApprovalManager.FillApprovalStatus(objExternal, rStrSourceTableType, rObjMessage)

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingUser"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return objExternal

    End Function


    Public Shared Function GetUserByEmployeeID(ByVal rStrCompanyCode As String, ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrEmpID As String, ByRef rObjMessage As MessageObject) As External 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. This section bind User records.                                            ---
        '-----------------------------------------------------------------------------------------

        Dim objExternal As External = New External()
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader

        Dim strSQL As String = ""
        Dim i As Integer = 0
        Dim objSystemAccess As SystemAccess
        objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

        'conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select * "
            strSQL = strSQL & "From   ExternalApp_User" & rStrSourceTableType & " "
            strSQL = strSQL & "Where  (Emp_ID       = @emp_id)     "
            strSQL = strSQL & "   and (System_Code  = @system_code) "
            strSQL = strSQL & "   and Company_Code  = @company_code "

            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@emp_id", rStrEmpID)
            sqlCmd.Parameters.AddWithValue("@system_code", rStrSystemCode)
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objExternal = New External()
                objExternal.System_Code = rStrSystemCode
                objExternal.System_Description = objSystemAccess.System_Description
                objExternal.System_CompanyName = objSystemAccess.System_CompanyName
                objExternal.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code")).Trim
                objExternal.User_ID = sqlReader.GetString(sqlReader.GetOrdinal("User_ID")).Trim
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("User_Name")).Equals(DBNull.Value)) Then
                    objExternal.User_Name = sqlReader.GetString(sqlReader.GetOrdinal("User_Name"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Emp_ID")).Equals(DBNull.Value)) Then
                    objExternal.Employee_ID = sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Email")).Equals(DBNull.Value)) Then
                    objExternal.Email = sqlReader.GetString(sqlReader.GetOrdinal("Email"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Status")).Equals(DBNull.Value)) Then
                    objExternal.Status_User = sqlReader.GetString(sqlReader.GetOrdinal("Status")).Trim
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Created_By")).Equals(DBNull.Value)) Then
                    objExternal.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("Created_By")).Trim
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Creation_Date")).Equals(DBNull.Value)) Then
                    objExternal.Creation_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("LastUpdated_By")).Equals(DBNull.Value)) Then
                    objExternal.LastUpdated_By = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By")).Trim
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("LastUpdated_Date")).Equals(DBNull.Value)) Then
                    objExternal.LastUpdated_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("LastUpdated_Date")), GeneralManager.GetDateTimeFullFormatConfig)
                End If
                If rStrSourceTableType = GeneralManager.GetTemporaryTable Then
                    If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Effective_Date")).Equals(DBNull.Value)) Then
                        objExternal.Effective_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
                        objExternal.Effective_Time = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetTimeEntryFormatConfig)
                    End If
                End If
            End While
            sqlReader.Close()

            ApprovalManager.FillApprovalStatus(objExternal, rStrSourceTableType, rObjMessage)

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingUser"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return objExternal

    End Function


    Public Shared Sub InsertUpdateUser(ByVal rObjExternal As External, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section inserts/updates server record.                                  ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        'Dim objSystemAccess As SystemAccess
        'objSystemAccess = SystemAccessManager.GetServer(rObjExternal.System_Code, rObjMessage)
        'rObjExternal.System_Description = objSystemAccess.System_Description
        'conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()
        Dim trnSQL = conSQL.BeginTransaction()

        Try
            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL
            sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
            sqlCmd.Transaction = trnSQL


            '--- Insert / Update

            If (rObjExternal.Action = "INSERT") Then 'INSERT
                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "	Insert Into ExternalApp_User" & rObjExternal.Source_Table_Type & " ( "
                strSQL = strSQL & "	  Company_Code, "
                strSQL = strSQL & "	  System_Code, "
                strSQL = strSQL & "   User_ID, "
                strSQL = strSQL & "	  User_Name, "
                strSQL = strSQL & "	  Emp_ID, "
                strSQL = strSQL & "	  Email, "
                strSQL = strSQL & "	  Status, "
                If rObjExternal.Source_Table_Type = GeneralManager.GetTemporaryTable Then
                    strSQL = strSQL & "   Effective_Date,"
                End If
                strSQL = strSQL & "	  Created_By, "
                strSQL = strSQL & "	  Creation_Date, "
                strSQL = strSQL & "	  LastUpdated_By, "
                strSQL = strSQL & "	  LastUpdated_Date) "
                strSQL = strSQL & " Values ("
                strSQL = strSQL & "	  @company_code, "
                strSQL = strSQL & "	  @system_code, "
                strSQL = strSQL & "   @user_id, "
                strSQL = strSQL & "	  @user_name, "
                strSQL = strSQL & "	  @emp_id, "
                strSQL = strSQL & "	  @email, "
                strSQL = strSQL & "	  @status, "
                If rObjExternal.Source_Table_Type = GeneralManager.GetTemporaryTable Then
                    strSQL = strSQL & "   @effective_date,"
                End If
                strSQL = strSQL & "	  @created_by, "
                strSQL = strSQL & "	  getdate(), "
                strSQL = strSQL & "	  @lastupdated_by, "
                strSQL = strSQL & "	  getdate()) "

                sqlCmd.CommandText = strSQL

                '------------------------------------------------------------------------------------------------
                sqlCmd.Parameters.Clear()
                sqlCmd.Parameters.AddWithValue("@company_code", rObjExternal.Company_Code)
                sqlCmd.Parameters.AddWithValue("@system_code", rObjExternal.System_Code)
                sqlCmd.Parameters.AddWithValue("@user_id", rObjExternal.User_ID)
                sqlCmd.Parameters.AddWithValue("@user_name", rObjExternal.User_Name)
                sqlCmd.Parameters.AddWithValue("@emp_id", rObjExternal.Employee_ID)
                sqlCmd.Parameters.AddWithValue("@email", rObjExternal.Email)
                sqlCmd.Parameters.AddWithValue("@status", rObjExternal.Status_User)
                sqlCmd.Parameters.AddWithValue("@effective_date", IIf(rObjExternal.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjExternal.Effective_Date & " " & rObjExternal.Effective_Time))
                sqlCmd.Parameters.AddWithValue("@created_by", rObjExternal.Created_By)
                sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjExternal.LastUpdated_By)

            Else 'UPDATE
                '------------------------------------------------------------------------------------------------
                strSQL = strSQL & "Update ExternalApp_User" & rObjExternal.Source_Table_Type & " "
                strSQL = strSQL & "Set    Company_Code          = @company_code, "
                strSQL = strSQL & "       System_Code           = @system_code, "
                strSQL = strSQL & "		    User_ID               = @user_id, "
                strSQL = strSQL & "		    User_Name             = @user_name, "
                strSQL = strSQL & "		    Emp_ID                = @emp_id, "
                strSQL = strSQL & "	      Email                 = @email, "
                strSQL = strSQL & "	      Status                = @status, "
                If rObjExternal.Source_Table_Type = GeneralManager.GetTemporaryTable Then
                    strSQL = strSQL & "       Effective_Date      = @effective_date, "
                End If
                strSQL = strSQL & "	      LastUpdated_By        = @lastupdated_by, "
                strSQL = strSQL & "	      LastUpdated_Date      = getdate() "
                strSQL = strSQL & "Where  Company_Code          = @company_code "
                strSQL = strSQL & "  and  User_ID               = @user_id "
                strSQL = strSQL & "  and  System_Code           = @system_code "
                sqlCmd.CommandText = strSQL
                '------------------------------------------------------------------------------------------------
                sqlCmd.Parameters.Clear()
                sqlCmd.Parameters.AddWithValue("@company_code", rObjExternal.Company_Code)
                sqlCmd.Parameters.AddWithValue("@system_code", rObjExternal.System_Code)
                sqlCmd.Parameters.AddWithValue("@user_id", rObjExternal.User_ID)
                sqlCmd.Parameters.AddWithValue("@user_name", rObjExternal.User_Name)
                sqlCmd.Parameters.AddWithValue("@emp_id", rObjExternal.Employee_ID)
                sqlCmd.Parameters.AddWithValue("@email", rObjExternal.Email)
                sqlCmd.Parameters.AddWithValue("@status", rObjExternal.Status_User)
                sqlCmd.Parameters.AddWithValue("@effective_date", IIf(rObjExternal.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjExternal.Effective_Date & " " & rObjExternal.Effective_Time))
                sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjExternal.LastUpdated_By)
            End If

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

    Public Shared Sub UpdateEffectiveDate(ByVal rObjExternal As BaseUser, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section inserts/updates server record.                                  ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        conSQL = New SqlConnection(rStrConnString)
        conSQL.Open()
        Dim trnSQL = conSQL.BeginTransaction()

        Try
            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL
            sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
            sqlCmd.Transaction = trnSQL

            strSQL = strSQL & "Update ExternalApp_User" & rObjExternal.Source_Table_Type & " "
            strSQL = strSQL & "Set      "
            If rObjExternal.Source_Table_Type = GeneralManager.GetTemporaryTable Then
                strSQL = strSQL & "       Effective_Date      = @effective_date, "
            End If
            strSQL = strSQL & "	      LastUpdated_By        = @lastupdated_by, "
            strSQL = strSQL & "	      LastUpdated_Date      = getdate() "
            strSQL = strSQL & "Where  Company_Code          = @company_code "
            strSQL = strSQL & "  and  Emp_ID                = @emp_id "
            sqlCmd.CommandText = strSQL
            '------------------------------------------------------------------------------------------------
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rObjExternal.Company_Code)
            sqlCmd.Parameters.AddWithValue("@emp_id", rObjExternal.Employee_ID)
            sqlCmd.Parameters.AddWithValue("@effective_date", IIf(rObjExternal.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjExternal.Effective_Date & " " & rObjExternal.Effective_Time))
            sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjExternal.LastUpdated_By)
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


    Public Shared Sub DeleteUser(ByVal rObjExternal As External, ByVal rMassDisabled As Boolean, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section deletes user record.                                             ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        Dim objSystemAccess As SystemAccess
        objSystemAccess = SystemAccessManager.GetServer(rObjExternal.System_Code, rObjMessage)

        'conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()
        Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL
            sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
            sqlCmd.Transaction = trnSQL

            If rObjExternal.Source_Table_Type = GeneralManager.GetTemporaryTable Then

                '------------------------------------------------------------------------------------------------
                '--- Delete User Role
                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Delete ExternalApp_UserRole" & rObjExternal.Source_Table_Type & " "
                strSQL = strSQL & "Where  User_ID           = @user_id "
                strSQL = strSQL & "   and Company_Code      = @company_code "
                strSQL = strSQL & "   and System_Code       = @system_code "


                '------------------------------------------------------------------------------------------------
                sqlCmd.CommandText = strSQL
                sqlCmd.Parameters.Clear()
                sqlCmd.Parameters.AddWithValue("@user_id", rObjExternal.User_ID)
                sqlCmd.Parameters.AddWithValue("@company_code", rObjExternal.Company_Code)
                sqlCmd.Parameters.AddWithValue("@system_code", rObjExternal.System_Code)
                sqlCmd.ExecuteNonQuery()

                '------------------------------------------------------------------------------------------------
                '--- Delete User Head
                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Delete ExternalApp_User" & rObjExternal.Source_Table_Type & " "
                strSQL = strSQL & "Where  User_ID           = @user_id "
                strSQL = strSQL & "   and Company_Code      = @company_code "
                strSQL = strSQL & "   and System_Code       = @system_code "


                '------------------------------------------------------------------------------------------------
                sqlCmd.CommandText = strSQL
                sqlCmd.Parameters.Clear()
                sqlCmd.Parameters.AddWithValue("@user_id", rObjExternal.User_ID)
                sqlCmd.Parameters.AddWithValue("@company_code", rObjExternal.Company_Code)
                sqlCmd.Parameters.AddWithValue("@system_code", rObjExternal.System_Code)
                sqlCmd.ExecuteNonQuery()
            Else

                '------------------------------------------------------------------------------------------------
                '--- delete from Actual Table (Insert to Temp Table with inactive status)
                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = "if exists(select top 1 1 from ExternalApp_User" & GeneralManager.GetTemporaryTable & " where System_Code = @system_code And User_ID = @user_id) "
                strSQL = strSQL & "Delete from ExternalApp_User" & GeneralManager.GetTemporaryTable & " where System_Code = @system_code And User_ID = @user_id "
                strSQL = strSQL & "	Insert Into ExternalApp_User" & GeneralManager.GetTemporaryTable & " ( "
                strSQL = strSQL & "	  Company_Code, "
                strSQL = strSQL & "	  System_Code, "
                strSQL = strSQL & "   User_ID, "
                strSQL = strSQL & "	  User_Name, "
                strSQL = strSQL & "	  Emp_ID, "
                strSQL = strSQL & "	  Email, "
                strSQL = strSQL & "	  Status, "
                strSQL = strSQL & "   Effective_Date,"
                strSQL = strSQL & "	  Created_By, "
                strSQL = strSQL & "	  Creation_Date, "
                strSQL = strSQL & "	  LastUpdated_By, "
                strSQL = strSQL & "	  LastUpdated_Date) "
                strSQL = strSQL & " Values ("
                strSQL = strSQL & "	  @company_code, "
                strSQL = strSQL & "	  @system_code, "
                strSQL = strSQL & "   @user_id, "
                strSQL = strSQL & "	  @user_name, "
                strSQL = strSQL & "	  @emp_id, "
                strSQL = strSQL & "	  @email, "
                strSQL = strSQL & "	  @status, "
                strSQL = strSQL & "   @effective_date,"
                strSQL = strSQL & "	  @created_by, "
                strSQL = strSQL & "	  @creation_date, "
                strSQL = strSQL & "	  @lastupdated_by, "
                strSQL = strSQL & "	  getdate()) "

                sqlCmd.CommandText = strSQL

                '------------------------------------------------------------------------------------------------
                sqlCmd.Parameters.Clear()
                sqlCmd.Parameters.AddWithValue("@company_code", rObjExternal.Company_Code)
                sqlCmd.Parameters.AddWithValue("@system_code", rObjExternal.System_Code)
                sqlCmd.Parameters.AddWithValue("@user_id", rObjExternal.User_ID)
                sqlCmd.Parameters.AddWithValue("@user_name", rObjExternal.User_Name)
                sqlCmd.Parameters.AddWithValue("@emp_id", rObjExternal.Employee_ID)
                sqlCmd.Parameters.AddWithValue("@email", rObjExternal.Email)
                sqlCmd.Parameters.AddWithValue("@status", GeneralManager.GetStatusInactive)
                sqlCmd.Parameters.AddWithValue("@effective_date", IIf(rObjExternal.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjExternal.Effective_Date & " " & rObjExternal.Effective_Time))
                sqlCmd.Parameters.AddWithValue("@created_by", rObjExternal.Created_By)
                sqlCmd.Parameters.AddWithValue("@creation_date", rObjExternal.Creation_Date)
                sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjExternal.LastUpdated_By)

                sqlCmd.ExecuteNonQuery()

            End If

            trnSQL.Commit()

            If rObjExternal.Source_Table_Type <> GeneralManager.GetTemporaryTable Then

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

    Public Shared Sub ReactivateUser(ByVal rObjExternal As External, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section deletes user record.                                             ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        'Dim objSystemAccess As SystemAccess
        'objSystemAccess = SystemAccessManager.GetServer(rObjExternal.System_Code, rObjMessage)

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
            '--- Delete User Head
            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Update ExternalApp_User "
            strSQL = strSQL & "set    Status            = @status, "
            strSQL = strSQL & "       LastUpdated_By    = @lastupdated_by, "
            strSQL = strSQL & "       LastUpdated_Date  = getdate() "
            strSQL = strSQL & "Where  User_ID           = @user_id "
            strSQL = strSQL & "   and Company_Code      = @company_code "
            strSQL = strSQL & "   and System_Code       = @system_code "
            '------------------------------------------------------------------------------------------------
            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@status", GeneralManager.GetStatusActive)
            sqlCmd.Parameters.AddWithValue("@user_id", rObjExternal.User_ID)
            sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjExternal.LastUpdated_By)
            sqlCmd.Parameters.AddWithValue("@company_code", rObjExternal.Company_Code)
            sqlCmd.Parameters.AddWithValue("@system_code", rObjExternal.System_Code)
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

        'Dim objSystemAccess As SystemAccess
        'objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

        lstEmployee = EmployeeManager.GetEmployees("", "", "", "", "", "A", rStrRequesterID, "", "", "", rObjMessage, "")
        'conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            If lstEmployee.Count > 0 Then
                For i = 0 To lstEmployee.Count - 1
                    If strEmployeeChecking = "" Then
                        strEmployeeChecking = "AND Emp_ID in ( "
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
            strSQL = strSQL & "From   ExternalApp_User as a "
            strSQL = strSQL & "Where  System_Code = @system_code "
            strSQL = strSQL & strEmployeeChecking & " "
            strSQL = strSQL & "Order  By " & ExternalDB.GetUserTableSortBy("") & " "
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

#Region "Public Functions (User Role)"

    Public Shared Function GetUserRoles(ByVal rStrCompanyCode As String, ByVal rStrSystemCode As String, ByVal rStrUserID As String, ByVal rStrSourceTableType As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of External)

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds externalapp user role records.                             ---
        '-----------------------------------------------------------------------------------------

        Dim objExternal As External
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim lstExternal As List(Of External) = New List(Of External)
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select a.*, b.Description as UserRole_Desc "
            strSQL = strSQL & "From   ExternalApp_UserRole" & rStrSourceTableType & " as a "
            strSQL = strSQL & "       Left Join ExternalApp_Master_UserRole as b On "
            strSQL = strSQL & "           a.Company_Code  = b.Company_Code and "
            strSQL = strSQL & "           a.System_Code   = b.System_Code and "
            strSQL = strSQL & "           a.UserRole_Code = b.Code "
            strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
            strSQL = strSQL & "       (a.System_Code  = @system_code) and "
            strSQL = strSQL & "       (a.User_ID      = @user_id) "
            strSQL = strSQL & "Order  By " & GetUserRoleTableSortBy(rStrSort)
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@system_code", rStrSystemCode)
            sqlCmd.Parameters.AddWithValue("@user_id", rStrUserID)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objExternal = New External()
                objExternal.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objExternal.System_Code = sqlReader.GetString(sqlReader.GetOrdinal("System_Code"))
                objExternal.User_ID = sqlReader.GetString(sqlReader.GetOrdinal("User_ID"))
                objExternal.UserRole_Code = sqlReader.GetString(sqlReader.GetOrdinal("UserRole_Code"))
                If (sqlReader.GetValue(sqlReader.GetOrdinal("UserRole_Desc")).Equals(DBNull.Value)) Then
                    objExternal.UserRole_Desc = sqlReader.GetString(sqlReader.GetOrdinal("UserRole_Code"))

                Else
                    objExternal.UserRole_Desc = sqlReader.GetString(sqlReader.GetOrdinal("UserRole_Desc"))
                End If
                lstExternal.Add(objExternal)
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

        Return lstExternal

    End Function

    Public Shared Function GetUserRole(ByVal rStrCompanyCode As String, ByVal rStrSystemCode As String, ByVal rStrUserID As String, ByVal rStrRoleCode As String, ByVal rStrSourceTableType As String, ByRef rObjMessage As MessageObject) As External

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds externalapp user role records.                             ---
        '-----------------------------------------------------------------------------------------

        Dim objExternal As External = New External
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim lstExternal As List(Of External) = New List(Of External)
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select a.*, b.Description as UserRole_Desc "
            strSQL = strSQL & "From   ExternalApp_UserRole" & rStrSourceTableType & " as a "
            strSQL = strSQL & "       Left Join ExternalApp_Master_UserRole as b On "
            strSQL = strSQL & "           a.Company_Code  = b.Company_Code and "
            strSQL = strSQL & "           a.System_Code   = b.System_Code and "
            strSQL = strSQL & "           a.UserRole_Code = b.Code "
            strSQL = strSQL & "Where  (a.Company_Code  = @company_code) and "
            strSQL = strSQL & "       (a.System_Code   = @system_code) and "
            strSQL = strSQL & "       (a.User_ID       = @user_id) and "
            strSQL = strSQL & "       (a.UserRole_Code = @role_code)"
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@system_code", rStrSystemCode)
            sqlCmd.Parameters.AddWithValue("@user_id", rStrUserID)
            sqlCmd.Parameters.AddWithValue("@role_code", rStrRoleCode)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objExternal = New External()
                objExternal.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objExternal.System_Code = sqlReader.GetString(sqlReader.GetOrdinal("System_Code"))
                objExternal.User_ID = sqlReader.GetString(sqlReader.GetOrdinal("User_ID"))
                objExternal.UserRole_Code = sqlReader.GetString(sqlReader.GetOrdinal("UserRole_Code"))
                objExternal.UserRole_Desc = sqlReader.GetString(sqlReader.GetOrdinal("UserRole_Desc"))
                objExternal.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
                objExternal.Creation_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date")), GeneralManager.GetDateTimeFullFormatConfig)
                objExternal.LastUpdated_By = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
                objExternal.LastUpdated_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("LastUpdated_Date"))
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

        Return objExternal

    End Function

    Public Shared Function GetUserRole(ByVal rStrCompanyCode As String, ByVal rStrSystemCode As String, ByVal rStrUserID As String, ByVal rStrSourceTableType As String, ByRef rObjMessage As MessageObject) As List(Of External.Role)

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds externalapp user role records.                             ---
        '-----------------------------------------------------------------------------------------


        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim lstRole As List(Of External.Role) = New List(Of External.Role)
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select a.*, b.Description as UserRole_Desc "
            strSQL = strSQL & "From   ExternalApp_UserRole" & rStrSourceTableType & " as a "
            strSQL = strSQL & "       Left Join ExternalApp_Master_UserRole as b On "
            strSQL = strSQL & "           a.Company_Code  = b.Company_Code and "
            strSQL = strSQL & "           a.System_Code   = b.System_Code and "
            strSQL = strSQL & "           a.UserRole_Code = b.Code "
            strSQL = strSQL & "Where  (a.Company_Code  = @company_code) and "
            strSQL = strSQL & "       (a.System_Code   = @system_code) and "
            strSQL = strSQL & "       (a.User_ID       = @user_id)"
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@system_code", rStrSystemCode)
            sqlCmd.Parameters.AddWithValue("@user_id", rStrUserID)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                Dim role = New External.Role()
                role.Role_Code = sqlReader.GetString(sqlReader.GetOrdinal("UserRole_Code"))
                role.Role_Desc = sqlReader.GetString(sqlReader.GetOrdinal("UserRole_Desc"))
                lstRole.Add(role)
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

        Return lstRole

    End Function

    Public Shared Function IsUserRoleUsed(ByVal rStrCompanyCode As String, ByVal rStrSystemCode As String, ByVal rStrRoleCode As String, ByVal rStrSourceTableType As String, ByRef rObjMessage As MessageObject) As Boolean

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds externalapp user Role records.                             ---
        '-----------------------------------------------------------------------------------------

        Dim objExternal As External = New External
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim lstExternal As List(Of External) = New List(Of External)
        Dim strSQL As String = ""
        IsUserRoleUsed = False
        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            'strSQL = strSQL & "Select a.* "
            'strSQL = strSQL & "From   ExternalApp_UserRole" & rStrSourceTableType & " as a "
            'strSQL = strSQL & "Where  (a.Company_Code  = @company_code) and "
            '      strSQL = strSQL & "       (a.System_Code   = @company_code) and "

            '      strSQL = strSQL & "       (a.UserRole_Code = @company_code)"

            strSQL = strSQL & " Select a.* From "
            strSQL = strSQL & " ExternalApp_UserRole As a "
            strSQL = strSQL & " inner Join ExternalApp_User u On a.User_ID = u.User_ID And a.Company_Code = u.Company_Code And a.System_Code = u.System_Code "
            strSQL = strSQL & " Where(a.Company_Code = @company_code) "
            strSQL = strSQL & " And (a.System_Code = @company_code) "
            strSQL = strSQL & " And (a.UserRole_Code = @company_code) "
            strSQL = strSQL & " And u.Status = 'A' "
            strSQL = strSQL & " And ISNULL(u.Active_Until, DateAdd(Day, 1, GETDATE())) > getdate() "
            strSQL = strSQL & " And ISNULL(a.Active_Until,DATEADD(day, 1, GETDATE())) > getdate() "


            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@system_code", rStrSystemCode)

            sqlCmd.Parameters.AddWithValue("@Role_code", rStrRoleCode)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                IsUserRoleUsed = True
            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "IsUserRoleUsed"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

    End Function

    Public Shared Sub InsertUserRole(ByVal rObjExternal As External, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section inserts externalapp user role record.                            ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        conSQL = New SqlConnection(rStrConnString)
        conSQL.Open()
        Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL
            sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
            sqlCmd.Transaction = trnSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Insert Into ExternalApp_UserRole" & rObjExternal.Source_Table_Type & " ( "
            strSQL = strSQL & "  Company_Code, "
            strSQL = strSQL & "  System_Code, "
            strSQL = strSQL & "  User_ID, "
            strSQL = strSQL & "  UserRole_Code, "
            strSQL = strSQL & "  Created_By, "
            strSQL = strSQL & "  Creation_Date, "
            strSQL = strSQL & "  LastUpdated_By, "
            strSQL = strSQL & "  LastUpdated_Date ) "
            strSQL = strSQL & "Values ( "
            strSQL = strSQL & "  @company_code, "
            strSQL = strSQL & "  @system_code, "
            strSQL = strSQL & "  @user_id, "
            strSQL = strSQL & "  @userrole_code, "
            strSQL = strSQL & "  @created_by, "
            strSQL = strSQL & "  getdate(), "
            strSQL = strSQL & "  @lastupdated_by, "
            strSQL = strSQL & "  getdate() "
            strSQL = strSQL & ") "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rObjExternal.Company_Code)
            sqlCmd.Parameters.AddWithValue("@system_code", rObjExternal.System_Code)
            sqlCmd.Parameters.AddWithValue("@user_id", rObjExternal.User_ID)
            sqlCmd.Parameters.AddWithValue("@userrole_code", rObjExternal.UserRole_Code)
            sqlCmd.Parameters.AddWithValue("@created_by", rObjExternal.Created_By)
            sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjExternal.LastUpdated_By)
            sqlCmd.ExecuteNonQuery()
            trnSQL.Commit()

        Catch ex As SqlException
            trnSQL.Rollback()
            If (ex.Number = 2627 Or ex.Number = 2601) Then
                rObjMessage.MsgCode = "DuplicationRecordRole"
                rObjMessage.MsgType = "W"
            Else
                rObjMessage.MsgCode = "InsertingUpdatingRole"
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

    Public Shared Sub DeleteExternalUserRoles(ByVal rStrCompanyCode As String, ByVal rStrSystemCode As String, ByVal rStrUserID As String, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject)
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        conSQL = New SqlConnection(rStrConnString)
        conSQL.Open()
        Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL
            sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
            sqlCmd.Transaction = trnSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Delete From ExternalApp_UserRole "
            strSQL = strSQL & "Where  Company_Code    = @company_code and "
            strSQL = strSQL & "       System_Code     = @system_code and "
            strSQL = strSQL & "       User_ID         = @user_id "
            '------------------------------------------------------------------------------------------------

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


    Public Shared Sub DeleteUserRoles(ByVal rStrCompanyCode As String, ByVal rStrSystemCode As String, ByVal rStrUserID As String, ByVal rStrSourceTableType As String, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section deletes externalapp user role records by user id.                ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()
        Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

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
                strSQL = strSQL & "Delete From ExternalApp_UserRole" & GeneralManager.GetTemporaryTable & " "
                strSQL = strSQL & "Where  Company_Code    = @company_code and "
                strSQL = strSQL & "       System_Code     = @system_code and "
                strSQL = strSQL & "       User_ID         = @user_id "
                '------------------------------------------------------------------------------------------------
            Else
                '------------------------------------------------------------------------------------------------
                '--- Insert to Temp Table from Actual Table
                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = "if exists(select top 1 1 from ExternalApp_UserRole" & GeneralManager.GetTemporaryTable & " where System_Code = @system_code And User_ID = @user_id) "
                strSQL = strSQL & "Delete from ExternalApp_UserRole" & GeneralManager.GetTemporaryTable & " where System_Code = @system_code And User_ID = @user_id "
                strSQL = strSQL & "Insert Into ExternalApp_UserRole" & GeneralManager.GetTemporaryTable & " "
                strSQL = strSQL & "Select * From ExternalApp_UserRole "
                strSQL = strSQL & "Where  Company_Code    = @company_code and "
                strSQL = strSQL & "       System_Code     = @system_code and "
                strSQL = strSQL & "       User_ID         = @user_id "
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

    Public Shared Sub DeleteUserRole(ByVal rObjExternal As External, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section deletes externalapp user role record.                            ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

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
            strSQL = strSQL & "Delete From ExternalApp_UserRole" & rObjExternal.Source_Table_Type & " "
            strSQL = strSQL & "Where  Company_Code    = @company_code and "
            strSQL = strSQL & "       System_Code     = @system_code and "
            strSQL = strSQL & "       User_ID         = @user_id and "
            strSQL = strSQL & "       UserRole_Code   = @userrole_code "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rObjExternal.Company_Code)
            sqlCmd.Parameters.AddWithValue("@system_code", rObjExternal.System_Code)
            sqlCmd.Parameters.AddWithValue("@user_id", rObjExternal.User_ID)
            sqlCmd.Parameters.AddWithValue("@userrole_code", rObjExternal.UserRole_Code)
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

#Region "Public Functions (User Database)"

    Public Shared Function GetUserDatabases(ByVal rStrCompanyCode As String, ByVal rStrSystemCode As String, ByVal rStrUserID As String, ByVal rStrSourceTableType As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of External)

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds externalapp user Database records.                             ---
        '-----------------------------------------------------------------------------------------

        Dim objExternal As External
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim lstExternal As List(Of External) = New List(Of External)
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select a.*, b.Description as UserDatabase_Desc "
            strSQL = strSQL & "From   ExternalApp_UserDatabase" & rStrSourceTableType & " as a "
            strSQL = strSQL & "       Left Join ExternalApp_Master_UserDatabase as b On "
            strSQL = strSQL & "           a.Company_Code  = b.Company_Code and "
            strSQL = strSQL & "           a.System_Code   = b.System_Code and "
            strSQL = strSQL & "           a.UserDatabase_Code = b.Code "
            strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
            strSQL = strSQL & "       (a.System_Code  = @system_code) and "
            strSQL = strSQL & "       (a.User_ID      = @user_id) "
            strSQL = strSQL & "Order  By " & GetUserDatabaseTableSortBy(rStrSort)
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@system_code", rStrSystemCode)
            sqlCmd.Parameters.AddWithValue("@user_id", rStrUserID)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objExternal = New External()
                objExternal.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objExternal.System_Code = sqlReader.GetString(sqlReader.GetOrdinal("System_Code"))
                objExternal.User_ID = sqlReader.GetString(sqlReader.GetOrdinal("User_ID"))
                objExternal.UserDatabase_Code = sqlReader.GetString(sqlReader.GetOrdinal("UserDatabase_Code"))
                If (sqlReader.GetValue(sqlReader.GetOrdinal("UserDatabase_Desc")).Equals(DBNull.Value)) Then
                    objExternal.UserDatabase_Desc = sqlReader.GetString(sqlReader.GetOrdinal("UserDatabase_Code"))

                Else
                    objExternal.UserDatabase_Desc = sqlReader.GetString(sqlReader.GetOrdinal("UserDatabase_Desc"))
                End If
                lstExternal.Add(objExternal)
            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingUserDatabases"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return lstExternal

    End Function

    Public Shared Function GetUserDatabase(ByVal rStrCompanyCode As String, ByVal rStrSystemCode As String, ByVal rStrUserID As String, ByVal rStrDatabaseCode As String, ByVal rStrSourceTableType As String, ByRef rObjMessage As MessageObject) As External

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds externalapp user Database records.                             ---
        '-----------------------------------------------------------------------------------------

        Dim objExternal As External = New External
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim lstExternal As List(Of External) = New List(Of External)
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select a.*, b.Description as UserDatabase_Desc "
            strSQL = strSQL & "From   ExternalApp_UserDatabase" & rStrSourceTableType & " as a "
            strSQL = strSQL & "       Left Join ExternalApp_Master_UserDatabase as b On "
            strSQL = strSQL & "           a.Company_Code  = b.Company_Code and "
            strSQL = strSQL & "           a.System_Code   = b.System_Code and "
            strSQL = strSQL & "           a.UserDatabase_Code = b.Code "
            strSQL = strSQL & "Where  (a.Company_Code  = @company_code) and "
            strSQL = strSQL & "       (a.System_Code   = @system_code) and "
            strSQL = strSQL & "       (a.User_ID       = @user_id) and "
            strSQL = strSQL & "       (a.UserDatabase_Code = @Database_code)"
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@system_code", rStrSystemCode)
            sqlCmd.Parameters.AddWithValue("@user_id", rStrUserID)
            sqlCmd.Parameters.AddWithValue("@Database_code", rStrDatabaseCode)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objExternal = New External()
                objExternal.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objExternal.System_Code = sqlReader.GetString(sqlReader.GetOrdinal("System_Code"))
                objExternal.User_ID = sqlReader.GetString(sqlReader.GetOrdinal("User_ID"))
                objExternal.UserDatabase_Code = sqlReader.GetString(sqlReader.GetOrdinal("UserDatabase_Code"))
                objExternal.UserDatabase_Desc = sqlReader.GetString(sqlReader.GetOrdinal("UserDatabase_Desc"))
                objExternal.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
                objExternal.Creation_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date")), GeneralManager.GetDateTimeFullFormatConfig)
                objExternal.LastUpdated_By = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
                objExternal.LastUpdated_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("LastUpdated_Date"))
            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingUserDatabases"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return objExternal

    End Function

    Public Shared Function IsUserDatabaseUsed(ByVal rStrCompanyCode As String, ByVal rStrSystemCode As String, ByVal rStrDatabaseCode As String, ByVal rStrSourceTableType As String, ByRef rObjMessage As MessageObject) As Boolean

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds externalapp user Database records.                             ---
        '-----------------------------------------------------------------------------------------

        Dim objExternal As External = New External
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim lstExternal As List(Of External) = New List(Of External)
        Dim strSQL As String = ""
        IsUserDatabaseUsed = False
        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select a.* "
            strSQL = strSQL & "From   ExternalApp_UserDatabase" & rStrSourceTableType & " as a "
            strSQL = strSQL & "Where  (a.Company_Code  = @company_code) and "
            strSQL = strSQL & "       (a.System_Code   = @system_code) and "

            strSQL = strSQL & "       (a.UserDatabase_Code = @Database_code)"
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@system_code", rStrSystemCode)

            sqlCmd.Parameters.AddWithValue("@Database_code", rStrDatabaseCode)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                IsUserDatabaseUsed = True
            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "IsUserDatabaseUsed"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

    End Function

    Public Shared Sub InsertUserDatabase(ByVal rObjExternal As External, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section inserts externalapp user Database record.                            ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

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
            strSQL = strSQL & "Insert Into ExternalApp_UserDatabase" & rObjExternal.Source_Table_Type & " ( "
            strSQL = strSQL & "  Company_Code, "
            strSQL = strSQL & "  System_Code, "
            strSQL = strSQL & "  User_ID, "
            strSQL = strSQL & "  UserDatabase_Code, "
            strSQL = strSQL & "  Created_By, "
            strSQL = strSQL & "  Creation_Date, "
            strSQL = strSQL & "  LastUpdated_By, "
            strSQL = strSQL & "  LastUpdated_Date ) "
            strSQL = strSQL & "Values ( "
            strSQL = strSQL & "  @company_code, "
            strSQL = strSQL & "  @system_code, "
            strSQL = strSQL & "  @user_id, "
            strSQL = strSQL & "  @userDatabase_code, "
            strSQL = strSQL & "  @created_by, "
            strSQL = strSQL & "  getdate(), "
            strSQL = strSQL & "  @lastupdated_by, "
            strSQL = strSQL & "  getdate() "
            strSQL = strSQL & ") "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rObjExternal.Company_Code)
            sqlCmd.Parameters.AddWithValue("@system_code", rObjExternal.System_Code)
            sqlCmd.Parameters.AddWithValue("@user_id", rObjExternal.User_ID)
            sqlCmd.Parameters.AddWithValue("@userDatabase_code", rObjExternal.UserDatabase_Code)
            sqlCmd.Parameters.AddWithValue("@created_by", rObjExternal.Created_By)
            sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjExternal.LastUpdated_By)
            sqlCmd.ExecuteNonQuery()
            trnSQL.Commit()

        Catch ex As SqlException
            trnSQL.Rollback()
            If (ex.Number = 2627 Or ex.Number = 2601) Then
                rObjMessage.MsgCode = "DuplicationRecordDatabase"
                rObjMessage.MsgType = "W"
            Else
                rObjMessage.MsgCode = "InsertingUpdatingDatabase"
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

    Public Shared Sub DeleteUserDatabases(ByVal rStrCompanyCode As String, ByVal rStrSystemCode As String, ByVal rStrUserID As String, ByVal rStrSourceTableType As String, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section deletes externalapp user Database records by user id.                ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()
        Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL
            sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
            sqlCmd.Transaction = trnSQL

            If rStrSourceTableType = GeneralManager.GetTemporaryTable Then
                '------------------------------------------------------------------------------------------------
                '--- Delete User Database from Temp table
                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Delete From ExternalApp_UserDatabase" & GeneralManager.GetTemporaryTable & " "
                strSQL = strSQL & "Where  Company_Code    = @company_code and "
                strSQL = strSQL & "       System_Code     = @system_code and "
                strSQL = strSQL & "       User_ID         = @user_id "
                '------------------------------------------------------------------------------------------------
            Else
                '------------------------------------------------------------------------------------------------
                '--- Insert to Temp Table from Actual Table
                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Insert Into ExternalApp_UserDatabase" & GeneralManager.GetTemporaryTable & " "
                strSQL = strSQL & "Select * From ExternalApp_UserDatabase "
                strSQL = strSQL & "Where  Company_Code    = @company_code and "
                strSQL = strSQL & "       System_Code     = @system_code and "
                strSQL = strSQL & "       User_ID         = @user_id "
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
            rObjMessage.MsgCode = "DeletingDatabase"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            trnSQL.Dispose()
            conSQL.Close()
            conSQL.Dispose()
        End Try

    End Sub

    Public Shared Sub DeleteUserDatabase(ByVal rObjExternal As External, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section deletes externalapp user Database record.                            ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        'conSQL = New SqlConnection(GeneralManager.GetConnectionString)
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
            strSQL = strSQL & "Delete From ExternalApp_UserDatabase" & rObjExternal.Source_Table_Type & " "
            strSQL = strSQL & "Where  Company_Code    = @company_code and "
            strSQL = strSQL & "       System_Code     = @system_code and "
            strSQL = strSQL & "       User_ID         = @user_id and "
            strSQL = strSQL & "       UserDatabase_Code   = @userDatabase_code "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rObjExternal.Company_Code)
            sqlCmd.Parameters.AddWithValue("@system_code", rObjExternal.System_Code)
            sqlCmd.Parameters.AddWithValue("@user_id", rObjExternal.User_ID)
            sqlCmd.Parameters.AddWithValue("@userDatabase_code", rObjExternal.UserDatabase_Code)
            sqlCmd.ExecuteNonQuery()
            trnSQL.Commit()

        Catch ex As SqlException
            trnSQL.Rollback()
            rObjMessage.MsgCode = "DeletingDatabase"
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

#Region "Public Functions (Master User Role)"

    Public Shared Function GetMasterUserRoles(ByVal rStrCompanyCode As String, ByVal rStrSystemCode As String, ByVal rStrCode As String, ByVal rStrDescription As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of External)

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds master user role records.                                  ---
        '-----------------------------------------------------------------------------------------

        Dim objMaster As External
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim lstMaster As List(Of External) = New List(Of External)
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
            strSQL = strSQL & "From   ExternalApp_Master_UserRole as a "
            strSQL = strSQL & "         Left Join SYS_MasterStatus as b on a.Status = b.Code and a.Company_Code = b.Company_Code and b.Culture_Code = @culture_code "
            strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
            strSQL = strSQL & "       (a.System_Code = @system_code) and "
            strSQL = strSQL & "       (a.Code like @code) and "
            strSQL = strSQL & "       (a.Description like @description) and "
            strSQL = strSQL & "       (a.Status = @status or @status is null) "
            strSQL = strSQL & "Order  By " & ExternalDB.GetMasterUserRoleTableSortBy(rStrSort) & " "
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
                objMaster = New External()
                objMaster.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objMaster.System_Code = sqlReader.GetString(sqlReader.GetOrdinal("System_Code"))
                objMaster.UserRole_Code = sqlReader.GetString(sqlReader.GetOrdinal("Code"))
                objMaster.UserRole_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Description"))
                objMaster.UserRole_Sequence = sqlReader.GetInt32(sqlReader.GetOrdinal("Sequence"))
                objMaster.UserRole_Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))

                If (sqlReader.GetValue(sqlReader.GetOrdinal("xStatusDesc")).Equals(DBNull.Value)) Then
                    objMaster.UserRole_Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
                Else
                    objMaster.UserRole_Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("xStatusDesc"))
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

    Public Shared Function GetMasterUserRole(ByVal rStrCompanyCode As String, ByVal rStrSystemCode As String, ByVal rStrCode As String, ByVal rStrSourceTable As String, ByRef rObjMessage As MessageObject) As External

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds master user role record.                                   ---
        '-----------------------------------------------------------------------------------------

        Dim objMaster As External = Nothing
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
            strSQL = strSQL & "From   ExternalApp_Master_UserRole as a "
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
                objMaster = New External
                objMaster.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objMaster.System_Code = sqlReader.GetString(sqlReader.GetOrdinal("System_Code"))
                objMaster.UserRole_Code = sqlReader.GetString(sqlReader.GetOrdinal("Code"))
                objMaster.UserRole_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Description"))

                If (sqlReader.GetValue(sqlReader.GetOrdinal("Description_Local")).Equals(DBNull.Value)) Then
                    objMaster.UserRole_Desc_Local = ""
                Else
                    objMaster.UserRole_Desc_Local = sqlReader.GetString(sqlReader.GetOrdinal("Description_Local"))
                End If

                objMaster.UserRole_Sequence = sqlReader.GetInt32(sqlReader.GetOrdinal("Sequence"))
                objMaster.UserRole_Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
                objMaster.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
                objMaster.Creation_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date")), GeneralManager.GetDateTimeFullFormatConfig)
                objMaster.LastUpdated_By = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
                objMaster.LastUpdated_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("LastUpdated_Date")), GeneralManager.GetDateTimeFullFormatConfig)
                objMaster.Section_ID = MasterManager.GetMasterObjectProperty(rStrSourceTable).Section_ID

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

    Public Shared Sub InsertUpdateMasterUserRole(ByVal rObjMaster As External, ByRef rObjMessage As MessageObject)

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
                strSQL = strSQL & "Insert Into ExternalApp_Master_UserRole ( "
                strSQL = strSQL & "  Company_Code, "
                strSQL = strSQL & "  System_Code, "
                strSQL = strSQL & "  Code, "
                strSQL = strSQL & "  Description, "
                strSQL = strSQL & "  Description_Local, "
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
                strSQL = strSQL & "  @description_local, "
                strSQL = strSQL & "  ( Select IsNull(Max(Sequence) + 1, 1) "
                strSQL = strSQL & "    From ExternalApp_Master_UserRole Where Company_Code = @company_code And System_Code = @system_code ), "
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
                strSQL = strSQL & "Update ExternalApp_Master_UserRole "
                strSQL = strSQL & "Set    Description         = @description, "
                strSQL = strSQL & "       Description_Local   = @description_local, "
                strSQL = strSQL & "       Sequence            = @sequence, "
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
            sqlCmd.Parameters.AddWithValue("@code", rObjMaster.UserRole_Code)
            sqlCmd.Parameters.AddWithValue("@description", rObjMaster.UserRole_Desc)
            sqlCmd.Parameters.AddWithValue("@description_local", rObjMaster.UserRole_Desc_Local)
            sqlCmd.Parameters.AddWithValue("@sequence", rObjMaster.UserRole_Sequence)
            sqlCmd.Parameters.AddWithValue("@status", rObjMaster.UserRole_Status)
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

    Public Shared Sub DeleteMasterUserRole(ByVal rObjMaster As External, ByRef rObjMessage As MessageObject)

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
            strSQL = strSQL & "Update ExternalApp_Master_UserRole set Status = @status "
            strSQL = strSQL & "Where  Company_Code  = @company_code and "
            strSQL = strSQL & "       System_Code   = @system_code and "
            strSQL = strSQL & "       Code          = @code "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rObjMaster.Company_Code)
            sqlCmd.Parameters.AddWithValue("@system_code", rObjMaster.System_Code)
            sqlCmd.Parameters.AddWithValue("@code", rObjMaster.UserRole_Code)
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

    Public Shared Function GetMasterUserRoleList(ByVal rStrCompanyCode As String, ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject) As DataSet

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds master list information by parameter                      
        '-----------------------------------------------------------------------------------------

        Dim dtsThis As DataSet = New DataSet
        Dim sqlAdapter As SqlDataAdapter
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select * "
            strSQL = strSQL & "From   ExternalApp_Master_UserRole "
            strSQL = strSQL & "Where  Company_Code = @company_code and "
            strSQL = strSQL & "       (System_Code = @system_code ) and "
            strSQL = strSQL & "       (Status = @status or @status is null) "
            strSQL = strSQL & "Order  By Sequence, Description "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@system_code", rStrSystemCode)
            sqlCmd.Parameters.AddWithValue("@status", GeneralManager.GetStatusActive)
            sqlAdapter = New SqlDataAdapter(sqlCmd)
            sqlAdapter.Fill(dtsThis)

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingMasterUserRoleList"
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

#Region "Public Functions (Master User Database)"

    Public Shared Function GetMasterUserDatabases(ByVal rStrCompanyCode As String, ByVal rStrSystemCode As String, ByVal rStrCode As String, ByVal rStrDescription As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of External)

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds master user Database records.                                  ---
        '-----------------------------------------------------------------------------------------

        Dim objMaster As External
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim lstMaster As List(Of External) = New List(Of External)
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
            strSQL = strSQL & "From   ExternalApp_Master_UserDatabase as a "
            strSQL = strSQL & "         Left Join SYS_MasterStatus as b on a.Status = b.Code and a.Company_Code = b.Company_Code and b.Culture_Code = @culture_code "
            strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
            strSQL = strSQL & "       (a.System_Code = @system_code) and "
            strSQL = strSQL & "       (a.Code like @code) and "
            strSQL = strSQL & "       (a.Description like @description) and "
            strSQL = strSQL & "       (a.Status = @status or @status is null) "
            strSQL = strSQL & "Order  By " & ExternalDB.GetMasterUserDatabaseTableSortBy(rStrSort) & " "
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
                objMaster = New External()
                objMaster.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objMaster.System_Code = sqlReader.GetString(sqlReader.GetOrdinal("System_Code"))
                objMaster.UserDatabase_Code = sqlReader.GetString(sqlReader.GetOrdinal("Code"))
                objMaster.UserDatabase_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Description"))
                objMaster.UserDatabase_Sequence = sqlReader.GetInt32(sqlReader.GetOrdinal("Sequence"))
                objMaster.UserDatabase_Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))

                If (sqlReader.GetValue(sqlReader.GetOrdinal("xStatusDesc")).Equals(DBNull.Value)) Then
                    objMaster.UserDatabase_Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
                Else
                    objMaster.UserDatabase_Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("xStatusDesc"))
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

    Public Shared Function GetMasterUserDatabase(ByVal rStrCompanyCode As String, ByVal rStrSystemCode As String, ByVal rStrCode As String, ByVal rStrSourceTable As String, ByRef rObjMessage As MessageObject) As External

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds master user Database record.                                   ---
        '-----------------------------------------------------------------------------------------

        Dim objMaster As External = Nothing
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
            strSQL = strSQL & "From   ExternalApp_Master_UserDatabase as a "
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
                objMaster = New External
                objMaster.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objMaster.System_Code = sqlReader.GetString(sqlReader.GetOrdinal("System_Code"))
                objMaster.UserDatabase_Code = sqlReader.GetString(sqlReader.GetOrdinal("Code"))
                objMaster.UserDatabase_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Description"))

                If (sqlReader.GetValue(sqlReader.GetOrdinal("Description_Local")).Equals(DBNull.Value)) Then
                    objMaster.UserDatabase_Desc_Local = ""
                Else
                    objMaster.UserDatabase_Desc_Local = sqlReader.GetString(sqlReader.GetOrdinal("Description_Local"))
                End If

                objMaster.UserDatabase_Sequence = sqlReader.GetInt32(sqlReader.GetOrdinal("Sequence"))
                objMaster.UserDatabase_Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
                objMaster.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
                objMaster.Creation_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date")), GeneralManager.GetDateTimeFullFormatConfig)
                objMaster.LastUpdated_By = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
                objMaster.LastUpdated_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("LastUpdated_Date")), GeneralManager.GetDateTimeFullFormatConfig)
                objMaster.Section_ID = MasterManager.GetMasterObjectProperty(rStrSourceTable).Section_ID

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

    Public Shared Sub InsertUpdateMasterUserDatabase(ByVal rObjMaster As External, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section inserts/updates master user Database record.                         ---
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
                strSQL = strSQL & "Insert Into ExternalApp_Master_UserDatabase ( "
                strSQL = strSQL & "  Company_Code, "
                strSQL = strSQL & "  System_Code, "
                strSQL = strSQL & "  Code, "
                strSQL = strSQL & "  Description, "
                strSQL = strSQL & "  Description_Local, "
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
                strSQL = strSQL & "  @description_local, "
                strSQL = strSQL & "  ( Select IsNull(Max(Sequence) + 1, 1) "
                strSQL = strSQL & "    From ExternalApp_Master_UserDatabase Where Company_Code = @company_code And System_Code = @system_code ), "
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
                strSQL = strSQL & "Update ExternalApp_Master_UserDatabase "
                strSQL = strSQL & "Set    Description         = @description, "
                strSQL = strSQL & "       Description_Local   = @description_local, "
                strSQL = strSQL & "       Sequence            = @sequence, "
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
            sqlCmd.Parameters.AddWithValue("@code", rObjMaster.UserDatabase_Code)
            sqlCmd.Parameters.AddWithValue("@description", rObjMaster.UserDatabase_Desc)
            sqlCmd.Parameters.AddWithValue("@description_local", rObjMaster.UserDatabase_Desc_Local)
            sqlCmd.Parameters.AddWithValue("@sequence", rObjMaster.UserDatabase_Sequence)
            sqlCmd.Parameters.AddWithValue("@status", rObjMaster.UserDatabase_Status)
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

    Public Shared Sub DeleteMasterUserDatabase(ByVal rObjMaster As External, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section deletes master user Database record.                                 ---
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
            'strSQL = strSQL & "Delete From ExternalApp_Master_UserDatabase "
            strSQL = strSQL & "Update ExternalApp_Master_UserDatabase set Status = @status "
            strSQL = strSQL & "Where  Company_Code  = @company_code and "
            strSQL = strSQL & "       System_Code   = @system_code and "
            strSQL = strSQL & "       Code          = @code "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rObjMaster.Company_Code)
            sqlCmd.Parameters.AddWithValue("@system_code", rObjMaster.System_Code)
            sqlCmd.Parameters.AddWithValue("@code", rObjMaster.UserDatabase_Code)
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

    Public Shared Function GetMasterUserDatabaseList(ByVal rStrCompanyCode As String, ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject) As DataSet

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds master list information by parameter                      
        '-----------------------------------------------------------------------------------------

        Dim dtsThis As DataSet = New DataSet
        Dim sqlAdapter As SqlDataAdapter
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select * "
            strSQL = strSQL & "From   ExternalApp_Master_UserDatabase "
            strSQL = strSQL & "Where  Company_Code = @company_code and "
            strSQL = strSQL & "       (System_Code = @system_code ) and "
            strSQL = strSQL & "       (Status = @status or @status is null) "
            strSQL = strSQL & "Order  By Sequence "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@system_code", rStrSystemCode)
            sqlCmd.Parameters.AddWithValue("@status", GeneralManager.GetStatusActive)
            sqlAdapter = New SqlDataAdapter(sqlCmd)
            sqlAdapter.Fill(dtsThis)

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingMasterUserDatabaseList"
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


End Class