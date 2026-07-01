Imports System.Data.Common
Imports System.Data.SqlClient


Public Class UserDB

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
            Case "User_Name DESC"
                Return "a.User_Name Desc"
            Case "Status_Desc"
                Return "b.Description"
            Case "Status_Desc DESC"
                Return "b.Description Desc"
            Case Else 'User_Name
                Return "a.User_Name"
        End Select

    End Function

    Private Shared Function GetUserGroupTableSortBy(ByVal rStrSort As String) As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section sets sorting setting.                                             ---
        '-----------------------------------------------------------------------------------------

        Select Case rStrSort
            Case "Group_Code"
                Return "a.Group_Code"
            Case "Group_Code DESC"
                Return "a.Group_Code Desc"
            Case "Group_Desc DESC"
                Return "b.Description Desc"
            Case Else 'Group_Desc
                Return "b.Description"
        End Select

    End Function

    Private Shared Function GetUserSectionOwnerTableSortBy(ByVal rStrSort As String) As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section sets sorting setting.                                             ---
        '-----------------------------------------------------------------------------------------

        Select Case rStrSort
            Case "Section_ID"
                Return "a.Section_ID"
            Case "Section_ID DESC"
                Return "a.Section_ID Desc"
            Case "Section_Desc DESC"
                Return "b.Description Desc"
            Case Else 'Section_Desc
                Return "b.Description"
        End Select

    End Function

    Private Shared Function GetUsersByUserGroupTableSortBy(ByVal rStrSort As String) As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section sets sorting setting.                                             ---
        '-----------------------------------------------------------------------------------------

        Select Case rStrSort
            Case "Status_Desc"
                Return "b.Status"
            Case "Status_Desc DESC"
                Return "b.Status Desc"
            Case "User_ID"
                Return "a.User_ID"
            Case "User_ID DESC"
                Return "a.User_ID Desc"
            Case "User_Name DESC"
                Return "b.User_Name Desc"
            Case Else 'Group_Desc
                Return "b.User_Name"
        End Select

    End Function

#End Region

#Region "User Public Functions"

    Public Shared Function GetUsers(ByVal rStrCompanyCode As String, ByVal rStrUserID As String, ByVal rStrUserName As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of User) 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds user records.                                              ---
        '-----------------------------------------------------------------------------------------

        Dim objUser As User
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim lstUser As List(Of User) = New List(Of User)
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)

        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select a.Company_Code, a.User_ID, a.User_Name, "
            strSQL = strSQL & "       a.Status, b.Description as xStatusDesc "
            strSQL = strSQL & "From   User_Head as a "
            strSQL = strSQL & "         Left Join SYS_UserHeadStatus as b on a.Status = b.Code and a.Company_Code = b.Company_Code and b.Culture_Code = @culture_code "
            strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
            strSQL = strSQL & "       (a.User_ID like @user_id) and "
            strSQL = strSQL & "       (a.User_Name like @user_name) and "
            strSQL = strSQL & "       (a.Status = @status or @status is null) "
            strSQL = strSQL & "Order  By " & UserDB.GetUserTableSortBy(rStrSort) & " "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@user_id", "%" & rStrUserID & "%")
            sqlCmd.Parameters.AddWithValue("@user_name", "%" & rStrUserName & "%")
            sqlCmd.Parameters.AddWithValue("@status", IIf(rStrStatus = "", DBNull.Value, rStrStatus))
            sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)

            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)


            While sqlReader.Read()
                objUser = New User(sqlReader.GetString(sqlReader.GetOrdinal("User_ID")))
                objUser.User_Name = sqlReader.GetString(sqlReader.GetOrdinal("User_Name"))
                objUser.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objUser.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))

                If (sqlReader.GetValue(sqlReader.GetOrdinal("xStatusDesc")).Equals(DBNull.Value)) Then
                    objUser.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
                Else
                    objUser.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("xStatusDesc"))
                End If

                lstUser.Add(objUser)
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

        Return lstUser

    End Function


    Public Shared Function GetUserList(ByVal rStrCompanyCode As String, ByRef rObjMessage As MessageObject) As DataSet

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds user records.                                      ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim dtsThis As DataSet = New DataSet
        Dim sqlAdapter As SqlDataAdapter
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL


            '------------------------------------------------------------------------------------------------
            strSQL = ""
            'strSQL = strSQL & " Select '' as User_ID, '' as User_Name "
            'strSQL = strSQL & " UNION "
            strSQL = strSQL & " select  distinct User_ID,  User_Name, User_Name + ' (' + User_ID + ')' as UserNameAndID from User_Head as b  "
            strSQL = strSQL & " Where   (b.Company_Code = @company_code) and "
            strSQL = strSQL & "         (b.Status = @status or @status is null) "
            strSQL = strSQL & " Order   By User_Name "

            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@status", GeneralManager.GetStatusActive)
            sqlAdapter = New SqlDataAdapter(sqlCmd)
            sqlAdapter.Fill(dtsThis)

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingUserList"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return dtsThis

    End Function

    Public Shared Function GetUser(ByVal rStrCompanyCode As String, ByVal rStrUserID As String, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject) As User

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a user record.                                             ---
        '-----------------------------------------------------------------------------------------

        Dim objUser As User = Nothing
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim strSQL As String = ""

        conSQL = New SqlConnection(rStrConnString)
        conSQL.Open()
        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select * "
            strSQL = strSQL & "From   User_Head "
            strSQL = strSQL & "Where  (Company_Code = @company_code) and "
            strSQL = strSQL & "       (User_ID = @user_id) "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@user_id", rStrUserID)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objUser = New User(sqlReader.GetString(sqlReader.GetOrdinal("User_ID")))
                objUser.User_Name = sqlReader.GetString(sqlReader.GetOrdinal("User_Name"))
                objUser.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objUser.Password = sqlReader.GetString(sqlReader.GetOrdinal("Password"))
                objUser.Email = sqlReader.GetString(sqlReader.GetOrdinal("Email"))

                If (sqlReader.GetValue(sqlReader.GetOrdinal("Emp_ID")).Equals(DBNull.Value)) Then
                    objUser.Employee_ID = ""
                Else
                    objUser.Employee_ID = sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID"))
                End If

                objUser.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))

                If (sqlReader.GetValue(sqlReader.GetOrdinal("Active_From")).Equals(DBNull.Value)) Then
                    objUser.Active_From = ""
                Else
                    objUser.Active_From = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Active_From")), GeneralManager.GetDateTimeEntryFormatConfig)
                End If

                If (sqlReader.GetValue(sqlReader.GetOrdinal("Active_Until")).Equals(DBNull.Value)) Then
                    objUser.Active_Until = ""
                Else
                    objUser.Active_Until = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Active_Until")), GeneralManager.GetDateTimeEntryFormatConfig)
                End If

                objUser.Section_ID = UserManager.GetUserObjectProperty().Section_ID
            End While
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

        Return objUser

    End Function

    Public Shared Function GetUserByEmail(ByVal rStrCompanyCode As String, ByVal rStrEmail As String, ByRef rObjMessage As MessageObject) As User

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a user record.                                             ---
        '-----------------------------------------------------------------------------------------
        Dim objUser As User = Nothing
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim strSQL As String

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = <string>
                 Select * from User_Head
                 WHERE  (Company_Code = @company_code) and
                        (Email = @email) and 
                        (Status = @status) 
               </string>.Value
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rStrCompanyCode
            sqlCmd.Parameters.Add("@email", SqlDbType.VarChar).Value = rStrEmail
            sqlCmd.Parameters.Add("@status", SqlDbType.VarChar).Value = GeneralManager.GetStatusActive
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            If sqlReader.Read() Then
                objUser = New User(sqlReader.GetString(sqlReader.GetOrdinal("User_ID")))
                objUser.User_Name = sqlReader.GetString(sqlReader.GetOrdinal("User_Name"))
                objUser.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objUser.Password = sqlReader.GetString(sqlReader.GetOrdinal("Password"))
                objUser.Email = sqlReader.GetString(sqlReader.GetOrdinal("Email"))
                If (sqlReader.GetValue(sqlReader.GetOrdinal("Emp_ID")).Equals(DBNull.Value)) Then
                    objUser.Employee_ID = ""
                Else
                    objUser.Employee_ID = sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID"))
                End If
                objUser.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
                If (sqlReader.GetValue(sqlReader.GetOrdinal("Active_From")).Equals(DBNull.Value)) Then
                    objUser.Active_From = ""
                Else
                    objUser.Active_From = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Active_From")), GeneralManager.GetDateTimeEntryFormatConfig)
                End If
                If (sqlReader.GetValue(sqlReader.GetOrdinal("Active_Until")).Equals(DBNull.Value)) Then
                    objUser.Active_Until = ""
                Else
                    objUser.Active_Until = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Active_Until")), GeneralManager.GetDateTimeEntryFormatConfig)
                End If
                objUser.Section_ID = UserManager.GetUserObjectProperty().Section_ID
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

        Return objUser

    End Function

    Public Shared Function GetUserCreationLastUpdated(ByVal rStrCompanyCode As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject) As User

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds user audit information.                                    ---
        '-----------------------------------------------------------------------------------------

        Dim objUser As User = Nothing
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select a.Created_By,     b.User_Name as xCreation_By_Name,    a.Creation_Date, "
            strSQL = strSQL & "       a.LastUpdated_By, c.User_Name as xLastUpdated_By_Name, a.LastUpdated_Date "
            strSQL = strSQL & "From   User_Head as a "
            strSQL = strSQL & "         Left Join User_Head as b on a.Created_By     = b.User_ID and a.Company_code = b.Company_Code "
            strSQL = strSQL & "         Left Join User_Head as c on a.LastUpdated_By = c.User_ID and a.Company_code = c.Company_Code "
            strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
            strSQL = strSQL & "       (a.User_ID = @user_id) "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@user_id", rStrUserID)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objUser = New User()
                objUser.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
                objUser.Creation_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date"))
                objUser.LastUpdated_By = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
                objUser.LastUpdated_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("LastUpdated_Date"))

                If (sqlReader.GetValue(sqlReader.GetOrdinal("xCreation_By_Name")).Equals(DBNull.Value)) Then
                    objUser.Created_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
                Else
                    objUser.Created_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("xCreation_By_Name"))
                End If

                If (sqlReader.GetValue(sqlReader.GetOrdinal("xLastUpdated_By_Name")).Equals(DBNull.Value)) Then
                    objUser.LastUpdated_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
                Else
                    objUser.LastUpdated_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("xLastUpdated_By_Name"))
                End If

            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingUserCreationLastUpdated"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return objUser
    End Function

    Public Shared Function IsUserActive(ByVal rStrUserID As String, ByRef rObjMessage As MessageObject) As User

        '-----------------------------------------------------------------------------------------
        '---  1. This section checks if user is active                                         ---
        '-----------------------------------------------------------------------------------------


        Dim objUser As User = Nothing
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim strSQL As String = ""
        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()



            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select * "
            strSQL = strSQL & "From   User_Head "
            strSQL = strSQL & "Where  (User_ID = @user_id) and "
            strSQL = strSQL & "       (Status = 'A') and "
            strSQL = strSQL & "       (convert(varchar,Active_From,112)  <= convert(varchar,GetDate(),112) or Active_From  is null) and "
            strSQL = strSQL & "       (convert(varchar,Active_Until,112) >= convert(varchar,GetDate(),112) or Active_Until is null) "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@user_id", rStrUserID)


            Using AppMonLogging.StepWithProfiler("UserMananager", "CheckLogin", rStrUserID, strSQL)
                sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)
            End Using



            While sqlReader.Read()
                    objUser = New User(sqlReader.GetString(sqlReader.GetOrdinal("User_ID")))
                    objUser.User_Name = sqlReader.GetString(sqlReader.GetOrdinal("User_Name"))
                    objUser.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                    objUser.Password = sqlReader.GetString(sqlReader.GetOrdinal("Password"))
                    objUser.Email = sqlReader.GetString(sqlReader.GetOrdinal("Email"))
                    objUser.Employee_ID = sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID"))

                    If (sqlReader.GetValue(sqlReader.GetOrdinal("requiretwoFA")).Equals(DBNull.Value)) Then
                        objUser.requiretwoFA = "N"
                    Else
                        objUser.requiretwoFA = sqlReader.GetString(sqlReader.GetOrdinal("requiretwoFA"))
                    End If

                    If (ColumnExists(sqlReader, "Email2FA")) Then
                        If (sqlReader.GetValue(sqlReader.GetOrdinal("Email2FA")).Equals(DBNull.Value)) Then
                            objUser.Email2FA = objUser.Email
                        Else
                            objUser.Email2FA = sqlReader.GetString(sqlReader.GetOrdinal("Email2FA"))
                            If (String.IsNullOrEmpty(objUser.Email2FA)) Then
                                objUser.Email2FA = objUser.Email
                            End If
                        End If
                    Else
                        objUser.Email2FA = objUser.Email
                    End If




                End While
                sqlReader.Close()




            Catch ex As SqlException
            rObjMessage.MsgCode = "IsUserActive"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try
        Return objUser
    End Function
    Public Shared Function ColumnExists(ByVal reader As IDataReader, ByVal columnName As String) As Boolean
        For i As Integer = 0 To reader.FieldCount - 1

            If reader.GetName(i).Equals(columnName, StringComparison.InvariantCultureIgnoreCase) Then
                Return True
            End If
        Next

        Return False
    End Function

    Public Shared Sub InsertUpdateUser(ByVal rObjUser As User, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section inserts/updates user record.                                     ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand

        Dim conSQLLocked As SqlConnection
        Dim sqlCmdLocked As SqlCommand
        Dim sqlReaderLocked As SqlDataReader

        Dim strSQL As String = ""

        Dim strPrefix As String = ""
        Dim lngLastReadyNumber As Long = 0
        Dim strSuffix As String = ""
        Dim strFormat As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()
        Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

        conSQLLocked = New SqlConnection(GeneralManager.GetConnectionString)
        conSQLLocked.Open()
        Dim trnSQLLocked = conSQLLocked.BeginTransaction(GeneralManager.GetIsolationLevelLocked)

        Try

            '--------------------------------------------------------------------------------------------------
            '--- Begin Generate New ID
            '--------------------------------------------------------------------------------------------------

            If (GeneralManager.GetIsAutoNumberUserHeadConfig And rObjUser.Action = "INSERT") Then

                sqlCmdLocked = New SqlCommand()
                sqlCmdLocked.Connection = conSQLLocked
                sqlCmdLocked.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
                sqlCmdLocked.Transaction = trnSQLLocked

                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Update SYS_AutoNumberUserHead "
                strSQL = strSQL & "Set    LastReadyNumber = LastReadyNumber + 1 "
                strSQL = strSQL & "Where  Company_Code    = @company_code "
                '------------------------------------------------------------------------------------------------
                sqlCmdLocked.CommandText = strSQL
                sqlCmdLocked.Parameters.Clear()
                sqlCmdLocked.Parameters.AddWithValue("@company_code", rObjUser.Company_Code)
                sqlCmdLocked.ExecuteNonQuery()

                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Select * "
                strSQL = strSQL & "From   SYS_AutoNumberUserHead "
                strSQL = strSQL & "Where  Company_Code = @company_code "
                '------------------------------------------------------------------------------------------------
                sqlCmdLocked.CommandText = strSQL
                sqlCmdLocked.Parameters.Clear()
                sqlCmdLocked.Parameters.AddWithValue("@company_code", rObjUser.Company_Code)

                If trnSQLLocked Is Nothing Then
                    sqlReaderLocked = sqlCmdLocked.ExecuteReader(CommandBehavior.CloseConnection)
                Else
                    sqlReaderLocked = sqlCmdLocked.ExecuteReader(CommandBehavior.Default)
                End If

                While sqlReaderLocked.Read()
                    strPrefix = sqlReaderLocked.GetString(sqlReaderLocked.GetOrdinal("Prefix"))
                    lngLastReadyNumber = sqlReaderLocked.GetInt64(sqlReaderLocked.GetOrdinal("LastReadyNumber")) - 1
                    strSuffix = sqlReaderLocked.GetString(sqlReaderLocked.GetOrdinal("Suffix"))
                    strFormat = sqlReaderLocked.GetString(sqlReaderLocked.GetOrdinal("Format"))
                End While
                sqlReaderLocked.Close()

                rObjUser.User_ID = UserManager.GetAutoUserID(strPrefix, lngLastReadyNumber, strSuffix, strFormat)

            End If

            '--------------------------------------------------------------------------------------------------
            '--- End Generate New ID
            '--------------------------------------------------------------------------------------------------

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL
            sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
            sqlCmd.Transaction = trnSQL

            '--- Insert / Update

            If (rObjUser.Action = "INSERT") Then 'INSERT
                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Insert Into User_Head ( "
                strSQL = strSQL & "  Company_Code, "
                strSQL = strSQL & "  User_ID, "
                strSQL = strSQL & "  User_Name, "
                strSQL = strSQL & "  Password, "
                strSQL = strSQL & "  Email, "
                strSQL = strSQL & "  Emp_ID, "
                strSQL = strSQL & "  Status, "
                strSQL = strSQL & "  Active_From, "
                strSQL = strSQL & "  Active_Until, "
                strSQL = strSQL & "  Created_By, "
                strSQL = strSQL & "  Creation_Date, "
                strSQL = strSQL & "  LastUpdated_By, "
                strSQL = strSQL & "  LastUpdated_Date) "
                strSQL = strSQL & "Values ( "
                strSQL = strSQL & "  @company_code, "
                strSQL = strSQL & "  @user_id, "
                strSQL = strSQL & "  @user_name, "
                strSQL = strSQL & "  @password, "
                strSQL = strSQL & "  @email, "
                strSQL = strSQL & "  @emp_id, "
                strSQL = strSQL & "  @status, "
                strSQL = strSQL & "  @active_from, "
                strSQL = strSQL & "  @active_until, "
                strSQL = strSQL & "  @created_by, "
                strSQL = strSQL & "  getdate(), "
                strSQL = strSQL & "  @lastupdated_by, "
                strSQL = strSQL & "  getdate() "
                strSQL = strSQL & ") "
                '------------------------------------------------------------------------------------------------
            Else 'UPDATE
                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Update User_Head "
                strSQL = strSQL & "Set    User_Name        = @user_name, "
                strSQL = strSQL & "       Email            = @email, "
                strSQL = strSQL & "       Emp_ID           = @emp_id, "
                strSQL = strSQL & "       Status           = @status, "
                strSQL = strSQL & "       Active_From      = @active_from, "
                strSQL = strSQL & "       Active_Until     = @active_until, "
                strSQL = strSQL & "       LastUpdated_By   = @lastupdated_by, "
                strSQL = strSQL & "       LastUpdated_Date = getdate() "
                strSQL = strSQL & "Where  Company_Code     = @company_code and "
                strSQL = strSQL & "       User_ID          = @user_id "
                '------------------------------------------------------------------------------------------------
            End If

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rObjUser.Company_Code)
            sqlCmd.Parameters.AddWithValue("@user_id", rObjUser.User_ID)
            sqlCmd.Parameters.AddWithValue("@user_name", rObjUser.User_Name)
            sqlCmd.Parameters.AddWithValue("@password", rObjUser.Password)
            sqlCmd.Parameters.AddWithValue("@email", rObjUser.Email)
            sqlCmd.Parameters.AddWithValue("@emp_id", rObjUser.Employee_ID)
            sqlCmd.Parameters.AddWithValue("@status", rObjUser.Status)
            sqlCmd.Parameters.AddWithValue("@active_from", IIf(rObjUser.Active_From = "", DBNull.Value, GeneralManager.GetFormattedDate(rObjUser.Active_From)))
            sqlCmd.Parameters.AddWithValue("@active_until", IIf(rObjUser.Active_Until = "", DBNull.Value, GeneralManager.GetFormattedDate(rObjUser.Active_Until)))
            sqlCmd.Parameters.AddWithValue("@created_by", rObjUser.Created_By)
            sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjUser.LastUpdated_By)


            sqlCmd.ExecuteNonQuery()

            trnSQL.Commit()

            If (GeneralManager.GetIsAutoNumberUserHeadConfig And rObjUser.Action = "INSERT") Then
                trnSQLLocked.Commit()
            End If

        Catch ex As SqlException
            trnSQL.Rollback()
            trnSQLLocked.Rollback()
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
            trnSQLLocked.Dispose()
            conSQLLocked.Close()
            conSQLLocked.Dispose()
            trnSQL.Dispose()
            conSQL.Close()
            conSQL.Dispose()
        End Try

        rObjMessage.ReturnKey = rObjUser.User_ID

    End Sub

    Public Shared Sub DeleteUser(ByVal rObjUser As User, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section deletes user record.                                             ---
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
            '--- Delete User Section Owner
            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Delete From User_SectionOwner "
            strSQL = strSQL & "Where  Company_Code = @company_code and "
            strSQL = strSQL & "       User_ID      = @user_id "
            '------------------------------------------------------------------------------------------------
            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rObjUser.Company_Code)
            sqlCmd.Parameters.AddWithValue("@user_id", rObjUser.User_ID)
            sqlCmd.ExecuteNonQuery()

            '------------------------------------------------------------------------------------------------
            '--- Delete User Access Control
            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Delete From User_AccessControl "
            strSQL = strSQL & "Where  Company_Code   = @company_code and "
            strSQL = strSQL & "       UserGroup_ID   = @user_id and "
            strSQL = strSQL & "       UserGroup_Type = 'U' "
            '------------------------------------------------------------------------------------------------
            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rObjUser.Company_Code)
            sqlCmd.Parameters.AddWithValue("@user_id", rObjUser.User_ID)
            sqlCmd.ExecuteNonQuery()


            '------------------------------------------------------------------------------------------------
            '--- Delete User Item Provider
            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Delete From User_ItemProvider "
            strSQL = strSQL & "Where  Company_Code = @company_code and "
            strSQL = strSQL & "       User_ID      = @user_id "
            '------------------------------------------------------------------------------------------------
            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rObjUser.Company_Code)
            sqlCmd.Parameters.AddWithValue("@user_id", rObjUser.User_ID)
            sqlCmd.ExecuteNonQuery()

            '------------------------------------------------------------------------------------------------
            '--- Delete User Group
            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Delete From User_Group "
            strSQL = strSQL & "Where  Company_Code = @company_code and "
            strSQL = strSQL & "       User_ID      = @user_id "
            '------------------------------------------------------------------------------------------------
            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rObjUser.Company_Code)
            sqlCmd.Parameters.AddWithValue("@user_id", rObjUser.User_ID)
            sqlCmd.ExecuteNonQuery()

            '------------------------------------------------------------------------------------------------
            '--- Delete User Head
            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Delete From User_Head "
            strSQL = strSQL & "Where  Company_Code = @company_code and "
            strSQL = strSQL & "       User_ID      = @user_id "
            '------------------------------------------------------------------------------------------------
            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rObjUser.Company_Code)
            sqlCmd.Parameters.AddWithValue("@user_id", rObjUser.User_ID)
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

    Public Shared Sub UpdateUserPassword(ByVal rObjUser As User, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section updates user password.                                           ---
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
            strSQL = strSQL & "Update User_Head "
            strSQL = strSQL & "Set    Password         = @password, "
            strSQL = strSQL & "       LastUpdated_By   = @lastupdated_by, "
            strSQL = strSQL & "       LastUpdated_Date = getdate() "
            strSQL = strSQL & "Where  User_ID          = @user_id "
            '------------------------------------------------------------------------------------------------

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

    Public Shared Function IsUserExist(ByVal rStrUserID As String, ByVal rStrSite As String) As Boolean
        Try
            Dim strCompanyCode As String = DeploymentManager.DeploymentConfiguration("LOGIN_COMPANYCODE", rStrSite)
            Dim strDBServer As String = DeploymentManager.DeploymentConfiguration("DB_SERVER", rStrSite)
            Dim strDBUserID As String = DeploymentManager.DeploymentConfiguration("DB_USERID", rStrSite)
            Dim strDBPassword As String = GeneralManager.PasswordDecryption(DeploymentManager.DeploymentConfiguration("DB_PASSWORD", rStrSite))
            Dim strDBDatabase As String = DeploymentManager.DeploymentConfiguration("DB_DATABASE", rStrSite)

            Dim strConn As String = GeneralManager.GetServerConnectionString(strDBServer, strDBDatabase, strDBUserID, strDBPassword)
            Dim conSQL As SqlConnection = New SqlConnection(strConn)
            conSQL.Open()
            Dim sqlCmd As SqlCommand = New SqlCommand()
            sqlCmd.Connection = conSQL

            sqlCmd.CommandText = "SELECT TOP 1 1 FROM User_Head WHERE Company_Code = @Company_Code AND User_ID = @User_ID AND Status = 'A' AND CAST(GETDATE() AS DATE) BETWEEN ISNULL(Active_From, '1-Jan-1900') AND ISNULL(Active_Until,'31-Dec-2099')"
            sqlCmd.Parameters.AddWithValue("@Company_Code", strCompanyCode)
            sqlCmd.Parameters.AddWithValue("@User_ID", rStrUserID)
            Dim strRet As String = sqlCmd.ExecuteScalar()
            If strRet = "1" Then Return True

        Catch ex As Exception
        End Try

        Return False
    End Function

#End Region

#Region "User Group Public Functions"

    Public Shared Function GetUserGroups(ByVal rStrCompanyCode As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of User) 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds user and group records.                                    ---
        '-----------------------------------------------------------------------------------------

        Dim objUser As User
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim lstUser As List(Of User) = New List(Of User)
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select a.*, b.Description as xGroupDesc "
            strSQL = strSQL & "From   User_Group as a "
            strSQL = strSQL & "         Left Join Master_UserGroup as b on a.Group_Code = b.Code and a.Company_Code = b.Company_Code "
            strSQL = strSQL & "Where  (a.Company_Code =  @company_code) and "
            strSQL = strSQL & "       (b.status       <> @inactive_status) and "
            strSQL = strSQL & "       (a.User_ID      =  @user_id) "
            strSQL = strSQL & "Order  By " & UserDB.GetUserGroupTableSortBy(rStrSort) & " "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()


            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@user_id", rStrUserID)
            sqlCmd.Parameters.AddWithValue("@inactive_status", GeneralManager.GetStatusInactive)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objUser = New User(sqlReader.GetString(sqlReader.GetOrdinal("User_ID")))
                objUser.Group_Code = sqlReader.GetString(sqlReader.GetOrdinal("Group_Code"))
                objUser.Section_ID = UserManager.GetUserObjectProperty().Section_ID
                If (sqlReader.GetValue(sqlReader.GetOrdinal("xGroupDesc")).Equals(DBNull.Value)) Then
                    objUser.Group_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Group_Code"))
                Else
                    objUser.Group_Desc = sqlReader.GetString(sqlReader.GetOrdinal("xGroupDesc"))
                End If

                If (sqlReader.GetValue(sqlReader.GetOrdinal("Active_From")).Equals(DBNull.Value)) Then
                    objUser.Active_From = ""
                Else
                    objUser.Active_From = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Active_From")), GeneralManager.GetDateTimeEntryFormatConfig)
                End If

                If (sqlReader.GetValue(sqlReader.GetOrdinal("Active_Until")).Equals(DBNull.Value)) Then
                    objUser.Active_Until = ""
                Else
                    objUser.Active_Until = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Active_Until")), GeneralManager.GetDateTimeEntryFormatConfig)
                End If

                lstUser.Add(objUser)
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

        Return lstUser

    End Function

    Public Shared Function GetUserGroup(ByVal rStrCompanyCode As String, ByVal rStrUserID As String, ByVal rStrGroupCode As String, ByRef rObjMessage As MessageObject) As User

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds user group record.                                         ---
        '-----------------------------------------------------------------------------------------

        Dim objUser As User = Nothing
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select a.*, b.Description as xGroupDesc "
            strSQL = strSQL & "From   User_Group as a "
            strSQL = strSQL & "       Left Join Master_UserGroup as b on a.Group_Code = b.Code and a.Company_Code = b.Company_Code "
            strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
            strSQL = strSQL & "       (a.User_ID      = @user_id) and "
            strSQL = strSQL & "       (a.Group_Code   = @group_code) "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@user_id", rStrUserID)
            sqlCmd.Parameters.AddWithValue("@group_code", rStrGroupCode)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objUser = New User(sqlReader.GetString(sqlReader.GetOrdinal("User_ID")))
                objUser.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objUser.Group_Code = sqlReader.GetString(sqlReader.GetOrdinal("Group_Code"))
                objUser.Section_ID = UserManager.GetUserObjectProperty().Section_ID

                If (sqlReader.GetValue(sqlReader.GetOrdinal("xGroupDesc")).Equals(DBNull.Value)) Then
                    objUser.Group_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Group_Code"))
                Else
                    objUser.Group_Desc = sqlReader.GetString(sqlReader.GetOrdinal("xGroupDesc"))
                End If

                If (sqlReader.GetValue(sqlReader.GetOrdinal("Active_From")).Equals(DBNull.Value)) Then
                    objUser.Active_From = ""
                Else
                    objUser.Active_From = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Active_From")), GeneralManager.GetDateTimeEntryFormatConfig)
                End If

                If (sqlReader.GetValue(sqlReader.GetOrdinal("Active_Until")).Equals(DBNull.Value)) Then
                    objUser.Active_Until = ""
                Else
                    objUser.Active_Until = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Active_Until")), GeneralManager.GetDateTimeEntryFormatConfig)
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

        Return objUser

    End Function

    Public Shared Function GetUserGroupCreationLastUpdated(ByVal rStrCompanyCode As String, ByVal rStrUserID As String, ByVal rStrGroupCode As String, ByRef rObjMessage As MessageObject) As User

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds user group audit information.                              ---
        '-----------------------------------------------------------------------------------------

        Dim objUser As User = Nothing
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select a.Created_By,     b.User_Name as xCreation_By_Name,    a.Creation_Date, "
            strSQL = strSQL & "       a.LastUpdated_By, c.User_Name as xLastUpdated_By_Name, a.LastUpdated_Date "
            strSQL = strSQL & "From   User_Group as a "
            strSQL = strSQL & "         Left Join User_Head as b on a.Created_By     = b.User_ID and a.Company_code = b.Company_Code "
            strSQL = strSQL & "         Left Join User_Head as c on a.LastUpdated_By = c.User_ID and a.Company_code = c.Company_Code "
            strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
            strSQL = strSQL & "       (a.User_ID      = @user_id) and "
            strSQL = strSQL & "       (a.Group_Code   = @group_code) "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@user_id", rStrUserID)
            sqlCmd.Parameters.AddWithValue("@group_code", rStrGroupCode)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objUser = New User()
                objUser.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
                objUser.Creation_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date"))
                objUser.LastUpdated_By = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
                objUser.LastUpdated_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("LastUpdated_Date"))

                If (sqlReader.GetValue(sqlReader.GetOrdinal("xCreation_By_Name")).Equals(DBNull.Value)) Then
                    objUser.Created_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
                Else
                    objUser.Created_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("xCreation_By_Name"))
                End If

                If (sqlReader.GetValue(sqlReader.GetOrdinal("xLastUpdated_By_Name")).Equals(DBNull.Value)) Then
                    objUser.LastUpdated_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
                Else
                    objUser.LastUpdated_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("xLastUpdated_By_Name"))
                End If

            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingUserGroupCreationLastUpdated"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return objUser

    End Function

    Public Shared Sub InsertUpdateUserGroup(ByVal rObjUser As User, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section inserts/updates user group record.                               ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""
        Dim strUserProvider As String = ""
        Dim sqlReader As SqlDataReader

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()
        Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL
            sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
            sqlCmd.Transaction = trnSQL

            '--- Insert / Update

            If (rObjUser.Action = "INSERT") Then 'INSERT
                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Insert Into User_Group ( "
                strSQL = strSQL & "  Company_Code, "
                strSQL = strSQL & "  User_ID, "
                strSQL = strSQL & "  Group_Code, "
                strSQL = strSQL & "  Active_From, "
                strSQL = strSQL & "  Active_Until, "
                strSQL = strSQL & "  Created_By, "
                strSQL = strSQL & "  Creation_Date, "
                strSQL = strSQL & "  LastUpdated_By, "
                strSQL = strSQL & "  LastUpdated_Date) "
                strSQL = strSQL & "Values ( "
                strSQL = strSQL & "  @company_code, "
                strSQL = strSQL & "  @user_id, "
                strSQL = strSQL & "  @group_code, "
                strSQL = strSQL & "  @active_from, "
                strSQL = strSQL & "  @active_until, "
                strSQL = strSQL & "  @created_by, "
                strSQL = strSQL & "  getdate(), "
                strSQL = strSQL & "  @lastupdated_by, "
                strSQL = strSQL & "  getdate() "
                strSQL = strSQL & ") "
                '------------------------------------------------------------------------------------------------
            Else 'UPDATE
                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Update User_Group "
                strSQL = strSQL & "Set    Active_From      = @active_from, "
                strSQL = strSQL & "       Active_Until     = @active_until, "
                strSQL = strSQL & "       LastUpdated_By   = @lastupdated_by, "
                strSQL = strSQL & "       LastUpdated_Date = getdate() "
                strSQL = strSQL & "Where  Company_Code     = @company_code and "
                strSQL = strSQL & "       User_ID          = @user_id and "
                strSQL = strSQL & "       Group_Code       = @group_code "
                '------------------------------------------------------------------------------------------------
            End If

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rObjUser.Company_Code)
            sqlCmd.Parameters.AddWithValue("@user_id", rObjUser.User_ID)
            sqlCmd.Parameters.AddWithValue("@group_code", rObjUser.Group_Code)
            sqlCmd.Parameters.AddWithValue("@active_from", IIf(rObjUser.Active_From = "", DBNull.Value, rObjUser.Active_From))
            sqlCmd.Parameters.AddWithValue("@active_until", IIf(rObjUser.Active_Until = "", DBNull.Value, rObjUser.Active_Until))
            sqlCmd.Parameters.AddWithValue("@created_by", rObjUser.Created_By)
            sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjUser.LastUpdated_By)
            sqlCmd.ExecuteNonQuery()


            strSQL = ""
            strSQL &= "DELETE FROM User_ItemProvider "
            strSQL &= "WHERE Company_Code = @company_code AND User_ID = @user_id"

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rObjUser.Company_Code)
            sqlCmd.Parameters.AddWithValue("@user_id", rObjUser.User_ID)
            sqlCmd.ExecuteNonQuery()

            Dim groupCodes As New List(Of String)

            strSQL = ""
            strSQL &= "SELECT Group_Code FROM User_Group "
            strSQL &= "WHERE Company_Code = @company_code AND User_ID = @user_id"

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rObjUser.Company_Code)
            sqlCmd.Parameters.AddWithValue("@user_id", rObjUser.User_ID)

            sqlReader = sqlCmd.ExecuteReader()

            While sqlReader.Read()
                groupCodes.Add(sqlReader("Group_Code").ToString())
            End While
            sqlReader.Close()

            For Each groupCode As String In groupCodes
                Select Case groupCode
                    Case GeneralManager.GetGroupItemProviderIT
                        strUserProvider = GeneralManager.GetItemProviderITCode
                    Case GeneralManager.GetGroupItemProviderHR
                        strUserProvider = GeneralManager.GetItemProviderHRCode
                    Case GeneralManager.GetGroupItemProviderCS
                        strUserProvider = GeneralManager.GetItemProviderCorporateSecretaryCode
                    Case Else
                        strUserProvider = ""
                End Select

                If strUserProvider <> "" Then
                    strSQL = ""
                    strSQL &= "IF NOT EXISTS ("
                    strSQL &= "  SELECT 1 FROM User_ItemProvider "
                    strSQL &= "  WHERE Company_Code = @company_code "
                    strSQL &= "    AND User_ID = @user_id "
                    strSQL &= "    AND ItemProvider_Code = @itemprovider_code"
                    strSQL &= ") "
                    strSQL &= "BEGIN "
                    strSQL &= "  INSERT INTO User_ItemProvider ("
                    strSQL &= "    Company_Code, User_ID, ItemProvider_Code, "
                    strSQL &= "    Created_By, Creation_Date, LastUpdated_By, LastUpdated_Date"
                    strSQL &= "  ) VALUES ("
                    strSQL &= "    @company_code, @user_id, @itemprovider_code, "
                    strSQL &= "    @created_by, GETDATE(), @lastupdated_by, GETDATE()"
                    strSQL &= "  ) "
                    strSQL &= "END "

                    sqlCmd.CommandText = strSQL
                    sqlCmd.Parameters.Clear()
                    sqlCmd.Parameters.AddWithValue("@company_code", rObjUser.Company_Code)
                    sqlCmd.Parameters.AddWithValue("@user_id", rObjUser.User_ID)
                    sqlCmd.Parameters.AddWithValue("@itemprovider_code", strUserProvider)
                    sqlCmd.Parameters.AddWithValue("@created_by", rObjUser.Created_By)
                    sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjUser.LastUpdated_By)

                    sqlCmd.ExecuteNonQuery()
                End If
            Next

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

    Public Shared Sub DeleteUserGroup(ByVal rObjUser As User, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section deletes user group record.                                       ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""
        Dim strUserProvider As String = ""
        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()
        Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL
            sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
            sqlCmd.Transaction = trnSQL

            If rObjUser.Group_Code = GeneralManager.GetGroupItemProvider Or rObjUser.Group_Code = GeneralManager.GetGroupItemProviderIT Or rObjUser.Group_Code = GeneralManager.GetGroupItemProviderHR Or rObjUser.Group_Code = GeneralManager.GetGroupItemProviderCS Then
                '------------------------------------------------------------------------------------------------
                '--- Delete User Item Provider
                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Delete From User_ItemProvider "
                strSQL = strSQL & "Where  Company_Code = @company_code and "
                strSQL = strSQL & "       User_ID      = @user_id "
                If rObjUser.Group_Code = GeneralManager.GetGroupItemProviderIT Or rObjUser.Group_Code = GeneralManager.GetGroupItemProviderHR Or rObjUser.Group_Code = GeneralManager.GetGroupItemProviderCS Then
                    strSQL = strSQL & "  and ItemProvider_Code = @itemprovider_code "
                End If
                '------------------------------------------------------------------------------------------------
                sqlCmd.CommandText = strSQL
                sqlCmd.Parameters.Clear()
                sqlCmd.Parameters.AddWithValue("@company_code", rObjUser.Company_Code)
                sqlCmd.Parameters.AddWithValue("@user_id", rObjUser.User_ID)
                If rObjUser.Group_Code = GeneralManager.GetGroupItemProviderIT Or rObjUser.Group_Code = GeneralManager.GetGroupItemProviderHR Or rObjUser.Group_Code = GeneralManager.GetGroupItemProviderCS Then
                    If rObjUser.Group_Code = GeneralManager.GetGroupItemProviderIT Then
                        strUserProvider = GeneralManager.GetItemProviderITCode
                    ElseIf rObjUser.Group_Code = GeneralManager.GetGroupItemProviderHR Then
                        strUserProvider = GeneralManager.GetItemProviderHRCode
                    ElseIf rObjUser.Group_Code = GeneralManager.GetGroupItemProviderCS Then
                        strUserProvider = GeneralManager.GetItemProviderCorporateSecretaryCode
                    End If
                    sqlCmd.Parameters.AddWithValue("@itemprovider_code", strUserProvider)
                End If
                sqlCmd.ExecuteNonQuery()

            End If

            '------------------------------------------------------------------------------------------------
            '--- Delete User Group
            '------------------------------------------------------------------------------------------------

            strSQL = ""
            strSQL = strSQL & "Delete From User_Group "
            strSQL = strSQL & "Where  Company_Code = @company_code and "
            strSQL = strSQL & "       User_ID      = @user_id and "
            strSQL = strSQL & "       Group_Code   = @group_code "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rObjUser.Company_Code)
            sqlCmd.Parameters.AddWithValue("@user_id", rObjUser.User_ID)
            sqlCmd.Parameters.AddWithValue("@group_code", rObjUser.Group_Code)
            sqlCmd.ExecuteNonQuery()

            trnSQL.Commit()

        Catch ex As SqlException
            trnSQL.Rollback()
            rObjMessage.MsgCode = "DeletingUserGroup"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            trnSQL.Dispose()
            conSQL.Close()
            conSQL.Dispose()
        End Try

    End Sub

    Public Shared Function GetUsersByUserGroup(ByVal rStrCompanyCode As String, ByVal rStrUserGroupID As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String, ByVal rStrStatus As String) As List(Of User) 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds user and group records.                                    ---
        '-----------------------------------------------------------------------------------------

        Dim objUser As User
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim lstUser As List(Of User) = New List(Of User)
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "select a.Group_Code, a.User_ID, b.User_Name as xUserName, b.Email  "
            strSQL = strSQL & "From   User_Group as a "
            strSQL = strSQL & "         Left Join User_Head as b on a.User_ID = b.User_ID and a.Company_Code = b.Company_Code "
            strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
            strSQL = strSQL & "       (a.Group_Code = @group_code) and "
            strSQL = strSQL & "       (b.Status = @status or @status is null) and "
            strSQL = strSQL & "       (convert(varchar,a.Active_From,112)  <= convert(varchar,GetDate(),112) or a.Active_From  is null) and "
            strSQL = strSQL & "       (convert(varchar,a.Active_Until,112) >= convert(varchar,GetDate(),112) or a.Active_Until is null) "
            strSQL = strSQL & "Order  By " & UserDB.GetUsersByUserGroupTableSortBy(rStrSort) & " "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@group_code", rStrUserGroupID)
            sqlCmd.Parameters.AddWithValue("@status", IIf(rStrStatus = "", DBNull.Value, rStrStatus))
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objUser = New User(sqlReader.GetString(sqlReader.GetOrdinal("User_ID")))
                objUser.Group_Code = sqlReader.GetString(sqlReader.GetOrdinal("Group_Code"))

                If (sqlReader.GetValue(sqlReader.GetOrdinal("xUserName")).Equals(DBNull.Value)) Then
                    objUser.User_Name = sqlReader.GetString(sqlReader.GetOrdinal("User_ID"))
                Else
                    objUser.User_Name = sqlReader.GetString(sqlReader.GetOrdinal("xUserName"))
                End If

                If (sqlReader.GetValue(sqlReader.GetOrdinal("Email")).Equals(DBNull.Value)) Then
                    objUser.Email = ""
                Else
                    objUser.Email = sqlReader.GetString(sqlReader.GetOrdinal("Email"))
                End If

                lstUser.Add(objUser)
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

        Return lstUser

    End Function


    Public Shared Function GetUsersByUserGroupSearch(ByVal rStrCompanyCode As String, ByVal rStrUserID As String, ByVal rStrUserName As String, ByVal rStrUserGroupID As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String, ByVal rStrStatus As String) As List(Of User) 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds user and group records.                                    ---
        '-----------------------------------------------------------------------------------------

        Dim objUser As User
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim lstUser As List(Of User) = New List(Of User)
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "select a.Group_Code, a.User_ID, b.User_Name as xUserName, b.Email , b.status,c.description Status_Desc "
            strSQL = strSQL & "From   User_Group as a "
            strSQL = strSQL & "         Left Join User_Head as b on a.User_ID = b.User_ID and a.Company_Code = b.Company_Code "
            strSQL = strSQL & "         Left Join SYS_UserHeadStatus as c on c.code = b.status and a.Company_Code = b.Company_Code and c.Culture_Code = @culture_code "
            strSQL = strSQL & "         Left Join Employee_Head e on b.Emp_ID =e.Emp_ID and a.Company_Code = b.Company_Code "
            strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
            strSQL = strSQL & "       (a.User_ID LIKE @user_id) and "
            strSQL = strSQL & "       (b.User_Name LIKE @user_name) and "
            strSQL = strSQL & "       (a.Group_Code = @group_code) and "
            strSQL = strSQL & "       (b.Status = @status or @status is null) and "
            strSQL = strSQL & "       (convert(varchar,a.Active_From,112)  <= convert(varchar,GetDate(),112) or a.Active_From  is null) and "
            strSQL = strSQL & "       (convert(varchar,a.Active_Until,112) >= convert(varchar,GetDate(),112) or a.Active_Until is null) "
            strSQL = strSQL & "       and ((e.Reporting_To   = @Reporting_To) OR (e.HOD_ID   = @Reporting_To) OR (e.Emp_ID   = @Reporting_To) OR EXISTS ( "
            strSQL = strSQL & "             SELECT 1 FROM User_Group WHERE Group_Code IN ( @ALLMODULES,@LIMITEDADMIN) AND User_ID = @Reporting_To) "
            strSQL = strSQL & "           OR e.Reporting_To IN( "
            strSQL = strSQL & "             SELECT Requester_ID FROM Requester_Delegation WHERE delegatee_ID = @Reporting_to AND CAST(getdate() AS DATE) BETWEEN Delegate_Period_From AND Delegate_Period_To)) "
            strSQL = strSQL & "Order  By " & UserDB.GetUsersByUserGroupTableSortBy(rStrSort) & " "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@group_code", rStrUserGroupID)
            sqlCmd.Parameters.AddWithValue("@status", IIf(rStrStatus = "", DBNull.Value, rStrStatus))
            sqlCmd.Parameters.AddWithValue("@user_id", "%" & rStrUserID & "%")
            sqlCmd.Parameters.AddWithValue("@user_name", "%" & rStrUserName & "%")
            sqlCmd.Parameters.AddWithValue("@Reporting_To", GeneralManager.GetCurrentUserID)
            sqlCmd.Parameters.AddWithValue("@ALLMODULES", GeneralManager.GetGroupAllModules)
            sqlCmd.Parameters.AddWithValue("@LIMITEDADMIN", GeneralManager.GetGroupLimitedAdmin)
            sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objUser = New User(sqlReader.GetString(sqlReader.GetOrdinal("User_ID")))
                objUser.Group_Code = sqlReader.GetString(sqlReader.GetOrdinal("Group_Code"))

                If (sqlReader.GetValue(sqlReader.GetOrdinal("xUserName")).Equals(DBNull.Value)) Then
                    objUser.User_Name = sqlReader.GetString(sqlReader.GetOrdinal("User_ID"))
                Else
                    objUser.User_Name = sqlReader.GetString(sqlReader.GetOrdinal("xUserName"))
                End If

                If (sqlReader.GetValue(sqlReader.GetOrdinal("Email")).Equals(DBNull.Value)) Then
                    objUser.Email = ""
                Else
                    objUser.Email = sqlReader.GetString(sqlReader.GetOrdinal("Email"))
                End If

                If (sqlReader.GetValue(sqlReader.GetOrdinal("status")).Equals(DBNull.Value)) Then
                    objUser.Status = ""
                Else
                    objUser.Status = sqlReader.GetString(sqlReader.GetOrdinal("status"))
                End If

                If (sqlReader.GetValue(sqlReader.GetOrdinal("Status_Desc")).Equals(DBNull.Value)) Then
                    objUser.Status_Desc = ""
                Else
                    objUser.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Status_Desc"))
                End If

                lstUser.Add(objUser)
            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GetUsersByUserGroupSearch"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return lstUser

    End Function

    Public Shared Function GetUsersByItemProvider(ByVal rStrCompanyCode As String, ByVal rStrItemProviderID As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String, ByVal rStrStatus As String) As List(Of User) 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds user and group records.                                    ---
        '-----------------------------------------------------------------------------------------

        Dim objUser As User
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim lstUser As List(Of User) = New List(Of User)
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "select a.ItemProvider_Code, a.User_ID, b.User_Name as xUserName, b.Email  "
            strSQL = strSQL & "From   User_ItemProvider as a "
            strSQL = strSQL & "         Left Join User_Head as b on a.User_ID = b.User_ID and a.Company_Code = b.Company_Code "
            strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
            strSQL = strSQL & "       (a.ItemProvider_Code = @itemprovider_code) and "
            strSQL = strSQL & "       (b.Status = @status or @status is null)  "
            strSQL = strSQL & "Order  By b.User_Name "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@itemprovider_code", rStrItemProviderID)
            sqlCmd.Parameters.AddWithValue("@status", IIf(rStrStatus = "", DBNull.Value, rStrStatus))
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objUser = New User(sqlReader.GetString(sqlReader.GetOrdinal("User_ID")))
                objUser.ItemProvider_Code = sqlReader.GetString(sqlReader.GetOrdinal("ItemProvider_Code"))

                If (sqlReader.GetValue(sqlReader.GetOrdinal("xUserName")).Equals(DBNull.Value)) Then
                    objUser.User_Name = sqlReader.GetString(sqlReader.GetOrdinal("User_ID"))
                Else
                    objUser.User_Name = sqlReader.GetString(sqlReader.GetOrdinal("xUserName"))
                End If

                If (sqlReader.GetValue(sqlReader.GetOrdinal("Email")).Equals(DBNull.Value)) Then
                    objUser.Email = ""
                Else
                    objUser.Email = sqlReader.GetString(sqlReader.GetOrdinal("Email"))
                End If

                lstUser.Add(objUser)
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

        Return lstUser

    End Function


    Public Shared Function GetHODList(ByVal rStrCompanyCode As String, ByRef rObjMessage As MessageObject) As DataSet

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds user records.                                      ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim dtsThis As DataSet = New DataSet
        Dim sqlAdapter As SqlDataAdapter
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL


            '------------------------------------------------------------------------------------------------
            strSQL = ""
            'strSQL = strSQL & " Select '' as User_ID, '' as User_Name "
            'strSQL = strSQL & " UNION "
            strSQL = strSQL & " select  distinct Emp_ID as User_ID, Emp_Name as User_Name,Emp_Name + ' / ' + Emp_ID + '' as UserNameAndID from Employee_Head as b  "
            strSQL = strSQL & " Where   (b.Company_Code = @company_code) and "
            strSQL = strSQL & "         (b.Position_Type = 'HOD') and "
            strSQL = strSQL & "         ((b.Status = @status or @status is null) or b.Emp_ID in (Select HOD_ID from Employee_Head where Status = 'A') ) "
            strSQL = strSQL & " Order   By User_Name "

            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@status", GeneralManager.GetStatusActive)
            sqlAdapter = New SqlDataAdapter(sqlCmd)
            sqlAdapter.Fill(dtsThis)

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingUserList"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return dtsThis

    End Function


    Public Shared Function GetHODListByDepartment(ByVal rStrCompanyCode As String, ByVal rStrDepartmentCode As String, ByRef rObjMessage As MessageObject) As DataSet

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds user records.                                      ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim dtsThis As DataSet = New DataSet
        Dim sqlAdapter As SqlDataAdapter
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL


            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & " select  distinct Emp_ID as User_ID, Emp_Name as User_Name,Emp_Name + ' / ' + Emp_ID + '' as UserNameAndID from Employee_Head as b  "
            strSQL = strSQL & " Where   (b.Company_Code  = @company_code) and "
            strSQL = strSQL & "         (b.Position_Type = 'HOD') and "
            strSQL = strSQL & "         (ISNULL(b.Dept_code,'')     LIKE @Dept_code) and "
            strSQL = strSQL & "         (b.Status = @status or @status is null) "
            strSQL = strSQL & " Order   By User_Name "

            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@Dept_code", IIf(rStrDepartmentCode Is Nothing, "%", "%" + rStrDepartmentCode + "%"))
            sqlCmd.Parameters.AddWithValue("@status", GeneralManager.GetStatusActive)
            sqlAdapter = New SqlDataAdapter(sqlCmd)
            sqlAdapter.Fill(dtsThis)

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingUserList"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return dtsThis

    End Function


    Public Shared Function GetActiveEmployeeList(ByVal rStrCompanyCode As String, ByRef rObjMessage As MessageObject) As DataSet

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds user records.                                      ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim dtsThis As DataSet = New DataSet
        Dim sqlAdapter As SqlDataAdapter
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL


            '------------------------------------------------------------------------------------------------
            strSQL = ""
            'strSQL = strSQL & " Select '' as User_ID, '' as User_Name "
            'strSQL = strSQL & " UNION "
            strSQL = strSQL & " select  distinct Emp_ID as User_ID, Emp_Name as User_Name, Emp_Name + ' / ' + Emp_ID + '' as UserNameAndID from Employee_Head as b  "
            strSQL = strSQL & " Where   (b.Company_Code = @company_code) and "
            'strSQL = strSQL & "         (b.Position_Type = 'HOD') and "
            strSQL = strSQL & "         (b.Status = @status or @status is null) "
            strSQL = strSQL & " Order   By User_Name "

            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@status", GeneralManager.GetStatusActive)
            sqlAdapter = New SqlDataAdapter(sqlCmd)
            sqlAdapter.Fill(dtsThis)

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingUserList"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return dtsThis

    End Function


    Public Shared Function GetSupervisorList(ByVal rStrCompanyCode As String, ByRef rObjMessage As MessageObject) As DataSet

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds user records.                                      ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim dtsThis As DataSet = New DataSet
        Dim sqlAdapter As SqlDataAdapter
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL


            '------------------------------------------------------------------------------------------------
            strSQL = ""
            'strSQL = strSQL & " Select '' as User_ID, '' as User_Name "
            'strSQL = strSQL & " UNION "
            strSQL = strSQL & " select  distinct Emp_ID as User_ID, Emp_Name as User_Name, Emp_Name + ' / ' + Emp_ID + '' as UserNameAndID from Employee_Head as b  "
            strSQL = strSQL & " Where   (b.Company_Code = @company_code) and "
            'strSQL = strSQL & "         (b.Position_Type = 'HOD') and "
            strSQL = strSQL & "         ((b.Status = @status or @status is null) or b.Emp_ID in (Select Reporting_To from Employee_Head where status = 'A' )) "
            strSQL = strSQL & " Order   By User_Name "

            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@status", GeneralManager.GetStatusActive)
            sqlAdapter = New SqlDataAdapter(sqlCmd)
            sqlAdapter.Fill(dtsThis)

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingUserList"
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

#Region "User Item Provider Public Functions"

    Public Shared Function GetUserItemProviderList(ByVal rStrCompanyCode As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject) As DataSet

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds User's Item Provider records.                              ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim dtsThis As DataSet = New DataSet
        Dim sqlAdapter As SqlDataAdapter
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & " Select  a.User_ID ,a.Company_Code, a.ItemProvider_Code, b.Description  as ItemProvider_Desc "
            strSQL = strSQL & " From User_ItemProvider As a "
            strSQL = strSQL & "         Left Join Sys_ItemProvider As b On a.Company_Code = b.Company_Code And a.ItemProvider_Code = b.Code and b.Culture_Code = @culture_code "
            strSQL = strSQL & " Where   (a.Company_Code = @company_code) "
            strSQL = strSQL & " And     (a.User_ID = @user_id) "
            strSQL = strSQL & " Order   By Sequence "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@user_id", rStrUserID)
            sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
            sqlAdapter = New SqlDataAdapter(sqlCmd)
            sqlAdapter.Fill(dtsThis)

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingUserList"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return dtsThis

    End Function

    Public Shared Function GetUserItemProviders(ByVal rStrCompanyCode As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of User)

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds user and group records.                                    ---
        '-----------------------------------------------------------------------------------------

        Dim objUser As User
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim lstUser As List(Of User) = New List(Of User)
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & " Select  a.User_ID ,a.Company_Code, a.ItemProvider_Code, b.Description  as ItemProvider_Desc "
            strSQL = strSQL & " From User_ItemProvider As a "
            strSQL = strSQL & "         Left Join Sys_ItemProvider As b On a.Company_Code = b.Company_Code And a.ItemProvider_Code = b.Code and b.Culture_Code = @culture_code "
            strSQL = strSQL & " Where   (a.Company_Code = @company_code) "
            strSQL = strSQL & " And     (a.User_ID = @user_id) "
            strSQL = strSQL & " Order   By Sequence "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@user_id", rStrUserID)
            sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objUser = New User(sqlReader.GetString(sqlReader.GetOrdinal("User_ID")))
                objUser.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objUser.ItemProvider_Code = sqlReader.GetString(sqlReader.GetOrdinal("ItemProvider_Code"))

                If (sqlReader.GetValue(sqlReader.GetOrdinal("ItemProvider_Desc")).Equals(DBNull.Value)) Then
                    objUser.ItemProvider_Desc = sqlReader.GetString(sqlReader.GetOrdinal("ItemProvider_Code"))
                Else
                    objUser.ItemProvider_Desc = sqlReader.GetString(sqlReader.GetOrdinal("ItemProvider_Desc"))
                End If

                lstUser.Add(objUser)
            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingUserItemProvider"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return lstUser

    End Function

    Public Shared Function GetUserItemProvider(ByVal rStrCompanyCode As String, ByVal rStrUserID As String, ByVal rStrItemProviderCode As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As User

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds user and group records.                                    ---
        '-----------------------------------------------------------------------------------------

        Dim objUser As User = Nothing
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & " Select  a.User_ID ,a.Company_Code, a.ItemProvider_Code, b.Description  as ItemProvider_Desc "
            strSQL = strSQL & " From User_ItemProvider As a "
            strSQL = strSQL & "         Left Join Sys_ItemProvider As b On a.Company_Code = b.Company_Code And a.ItemProvider_Code = b.Code and b.Culture_Code = @culture_code "
            strSQL = strSQL & " Where   (a.Company_Code = @company_code) "
            strSQL = strSQL & " And     (a.User_ID = @user_id) "
            strSQL = strSQL & " And     (a.ItemProvider_Code = @ItemProvider_Code OR ISNULL(@ItemProvider_Code,'') = '') "
            strSQL = strSQL & " Order   By Sequence "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@user_id", rStrUserID)
            sqlCmd.Parameters.AddWithValue("@ItemProvider_Code", rStrItemProviderCode)
            sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objUser = New User(sqlReader.GetString(sqlReader.GetOrdinal("User_ID")))
                objUser.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objUser.ItemProvider_Code = sqlReader.GetString(sqlReader.GetOrdinal("ItemProvider_Code"))

                If (sqlReader.GetValue(sqlReader.GetOrdinal("ItemProvider_Desc")).Equals(DBNull.Value)) Then
                    objUser.ItemProvider_Desc = sqlReader.GetString(sqlReader.GetOrdinal("ItemProvider_Code"))
                Else
                    objUser.ItemProvider_Desc = sqlReader.GetString(sqlReader.GetOrdinal("ItemProvider_Desc"))
                End If

            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingUserItemProvider"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return objUser

    End Function

    Public Shared Function GetItemProviderTypeNotAssigned(ByVal rStrCompanyCode As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of User)

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds user and group records.                                    ---
        '-----------------------------------------------------------------------------------------

        Dim objUser As User
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim lstUser As List(Of User) = New List(Of User)
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & " Select  Distinct Company_Code, a.code ,a.Company_Code, a.description "
            strSQL = strSQL & " From    Sys_ItemProvider a "
            strSQL = strSQL & " Where   a.Company_Code + a.code NOT IN  "
            strSQL = strSQL & "         (SELECT a.Company_Code + a.itemProvider_code FROM User_ItemProvider a WHERE user_id = @user_id AND a.company_code = @company_code ) "
            strSQL = strSQL & "         AND a.company_code = @company_code and "
            strSQL = strSQL & "         Culture_Code = @culture_code "
            strSQL = strSQL & " Order   By a.code "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@user_id", rStrUserID)
            sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objUser = New User()
                objUser.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objUser.ItemProvider_Code = sqlReader.GetString(sqlReader.GetOrdinal("Code"))

                If (sqlReader.GetValue(sqlReader.GetOrdinal("description")).Equals(DBNull.Value)) Then
                    objUser.ItemProvider_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Code"))
                Else
                    objUser.ItemProvider_Desc = sqlReader.GetString(sqlReader.GetOrdinal("description"))
                End If

                lstUser.Add(objUser)
            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingItemProvider"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return lstUser

    End Function

    Public Shared Sub InsertUserItemProvider(ByVal rObjUser As User, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section inserts/updates user item provider record.                               ---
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

            '--- Insert / Update

            If (rObjUser.Action = "INSERT") Then 'INSERT
                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Insert Into User_ItemProvider ( "
                strSQL = strSQL & "  Company_Code, "
                strSQL = strSQL & "  User_ID, "
                strSQL = strSQL & "  ItemProvider_Code, "
                strSQL = strSQL & "  Created_By, "
                strSQL = strSQL & "  Creation_Date, "
                strSQL = strSQL & "  LastUpdated_By, "
                strSQL = strSQL & "  LastUpdated_Date) "
                strSQL = strSQL & "Values ( "
                strSQL = strSQL & "  @company_code, "
                strSQL = strSQL & "  @user_id, "
                strSQL = strSQL & "  @ItemProvider_Code, "
                strSQL = strSQL & "  @created_by, "
                strSQL = strSQL & "  getdate(), "
                strSQL = strSQL & "  @lastupdated_by, "
                strSQL = strSQL & "  getdate() "
                strSQL = strSQL & ") "
                '------------------------------------------------------------------------------------------------

            End If

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rObjUser.Company_Code)
            sqlCmd.Parameters.AddWithValue("@user_id", rObjUser.User_ID)
            sqlCmd.Parameters.AddWithValue("@ItemProvider_Code", rObjUser.ItemProvider_Code)
            sqlCmd.Parameters.AddWithValue("@created_by", rObjUser.Created_By)
            sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjUser.LastUpdated_By)
            sqlCmd.ExecuteNonQuery()

            trnSQL.Commit()

        Catch ex As SqlException
            trnSQL.Rollback()
            If (ex.Number = 2627 Or ex.Number = 2601) Then
                rObjMessage.MsgCode = "DuplicationRecordUserItemProvider"
                rObjMessage.MsgType = "W"
            Else
                rObjMessage.MsgCode = "InsertingUpdatingUserItemProvider"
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

    Public Shared Sub DeleteItemProvider(ByVal rObjUser As User, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section deletes user group record.                                       ---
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
            strSQL = strSQL & "Delete From User_ItemProvider "
            strSQL = strSQL & "Where  Company_Code = @company_code and "
            strSQL = strSQL & "       User_ID      = @user_id and "
            strSQL = strSQL & "       ItemProvider_Code   = @ItemProvider_code "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rObjUser.Company_Code)
            sqlCmd.Parameters.AddWithValue("@user_id", rObjUser.User_ID)
            sqlCmd.Parameters.AddWithValue("@ItemProvider_code", rObjUser.ItemProvider_Code)
            sqlCmd.ExecuteNonQuery()

            trnSQL.Commit()

        Catch ex As SqlException
            trnSQL.Rollback()
            rObjMessage.MsgCode = "DeletingUserItemProvider"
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

#Region "User Exit Clearance Handler Public Functions"

    Public Shared Function IsHandlerActive(ByVal rStrCompanyCode As String, ByVal rStrUserID As String, ByVal rStrExitClearancehandlercode As String, ByRef rObjMessage As MessageObject) As Boolean
        '-----------------------------------------------------------------------------------------
        '---  1. This section check whether the user act as Handler
        '-----------------------------------------------------------------------------------------
        Dim blnExists As Boolean = False
        Dim dtsUser As DataSet = New DataSet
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
            strSQL = strSQL & " Select  b.Code, b.Description "
            strSQL = strSQL & " From User_ItemProvider As a "
            strSQL = strSQL & " Left Join SYS_ExitClearanceHandler As b On a.Company_Code = b.Company_Code And a.ItemProvider_Code = b.ItemProvider_Code and b.Culture_Code = @culture_code "
            strSQL = strSQL & " Where   (a.Company_Code = @company_code) "
            strSQL = strSQL & " And     (a.User_ID = @user_id) And (b.Code = @HandlerCode)"
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rStrCompanyCode
            sqlCmd.Parameters.Add("@user_id", SqlDbType.VarChar).Value = rStrUserID
            sqlCmd.Parameters.Add("@HandlerCode", SqlDbType.VarChar).Value = rStrExitClearancehandlercode
            sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
            sqlAdapter = New SqlDataAdapter(sqlCmd)
            sqlAdapter.Fill(dtsUser)

            If dtsUser.Tables(0).Rows.Count > 0 Then
                blnExists = True
            End If

        Catch ex As SqlException
            rObjMessage.MsgCode = "IsHandlerActive"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return blnExists
    End Function
#End Region

#Region "User Section Owner Public Functions"

    Public Shared Function GetCurrentUserSectionOwners(ByVal rStrCompanyCode As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject) As DataSet

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds current user and section owner records.                    ---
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
            strSQL = strSQL & "Select a.Section_ID, b.Description as xSectionDesc "
            strSQL = strSQL & "From   User_SectionOwner as a "
            strSQL = strSQL & "         Left Join SYS_AccessControlSection as b on a.Section_ID = b.Code and a.Company_Code = b.Company_Code and b.Culture_Code = @culture_code "
            strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
            strSQL = strSQL & "       (a.User_ID = @user_id) "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@user_id", rStrUserID)
            sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
            sqlAdapter = New SqlDataAdapter(sqlCmd)
            sqlAdapter.Fill(dtsThis)

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingCurrentUserSectionOwners"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return dtsThis

    End Function

    Public Shared Function GetUserSectionOwners(ByVal rStrCompanyCode As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of User) 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds user and section owner records.                            ---
        '-----------------------------------------------------------------------------------------

        Dim objUser As User
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim lstUser As List(Of User) = New List(Of User)
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select a.User_ID, a.Section_ID, b.Description as xSectionDesc "
            strSQL = strSQL & "From   User_SectionOwner as a "
            strSQL = strSQL & "         Left Join SYS_AccessControlSection as b on a.Section_ID = b.Code and a.Company_Code = b.Company_Code and b.Culture_Code = @culture_code "
            strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
            strSQL = strSQL & "       (a.User_ID = @user_id) "
            strSQL = strSQL & "Order  By " & UserDB.GetUserSectionOwnerTableSortBy(rStrSort) & " "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@user_id", rStrUserID)
            sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objUser = New User(sqlReader.GetString(sqlReader.GetOrdinal("User_ID")))
                objUser.Section_ID = sqlReader.GetString(sqlReader.GetOrdinal("Section_ID"))

                If (sqlReader.GetValue(sqlReader.GetOrdinal("xSectionDesc")).Equals(DBNull.Value)) Then
                    objUser.Section_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Section_ID"))
                Else
                    objUser.Section_Desc = sqlReader.GetString(sqlReader.GetOrdinal("xSectionDesc"))
                End If

                lstUser.Add(objUser)
            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingUserSectionOwners"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return lstUser

    End Function

    Public Shared Function GetUserSectionOwner(ByVal rStrCompanyCode As String, ByVal rStrUserID As String, ByVal rStrSectionID As String, ByRef rObjMessage As MessageObject) As User

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds user section owner record.                                 ---
        '-----------------------------------------------------------------------------------------

        Dim objUser As User = Nothing
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select a.*, b.Description as xSectionDesc "
            strSQL = strSQL & "From   User_SectionOwner as a "
            strSQL = strSQL & "       Left Join SYS_AccessControlSection as b on a.Section_ID = b.Code and a.Company_Code = b.Company_Code and b.Culture_Code = @culture_code "
            strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
            strSQL = strSQL & "       (a.User_ID      = @user_id) and "
            strSQL = strSQL & "       (a.Section_ID    = @section_id) "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@user_id", rStrUserID)
            sqlCmd.Parameters.AddWithValue("@section_id", rStrSectionID)
            sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objUser = New User(sqlReader.GetString(sqlReader.GetOrdinal("User_ID")))
                objUser.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objUser.MSection_ID = sqlReader.GetString(sqlReader.GetOrdinal("Section_ID"))
                objUser.Section_ID = UserManager.GetUserObjectProperty().Section_ID

                If (sqlReader.GetValue(sqlReader.GetOrdinal("xSectionDesc")).Equals(DBNull.Value)) Then
                    objUser.Section_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Section_ID"))
                Else
                    objUser.Section_Desc = sqlReader.GetString(sqlReader.GetOrdinal("xSectionDesc"))
                End If

                If (sqlReader.GetValue(sqlReader.GetOrdinal("Active_From")).Equals(DBNull.Value)) Then
                    objUser.Active_From = ""
                Else
                    objUser.Active_From = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Active_From")), GeneralManager.GetDateTimeEntryFormatConfig)
                End If

                If (sqlReader.GetValue(sqlReader.GetOrdinal("Active_Until")).Equals(DBNull.Value)) Then
                    objUser.Active_Until = ""
                Else
                    objUser.Active_Until = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Active_Until")), GeneralManager.GetDateTimeEntryFormatConfig)
                End If

            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingUserSectionOwner"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return objUser

    End Function

    Public Shared Function GetUserSectionOwnerCreationLastUpdated(ByVal rStrCompanyCode As String, ByVal rStrUserID As String, ByVal rStrSectionID As String, ByRef rObjMessage As MessageObject) As User

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds user section owner audit information.                      ---
        '-----------------------------------------------------------------------------------------

        Dim objUser As User = Nothing
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select a.Created_By,     b.User_Name as xCreation_By_Name,    a.Creation_Date, "
            strSQL = strSQL & "       a.LastUpdated_By, c.User_Name as xLastUpdated_By_Name, a.LastUpdated_Date "
            strSQL = strSQL & "From   User_SectionOwner as a "
            strSQL = strSQL & "         Left Join User_Head as b on a.Created_By     = b.User_ID and a.Company_code = b.Company_Code "
            strSQL = strSQL & "         Left Join User_Head as c on a.LastUpdated_By = c.User_ID and a.Company_code = c.Company_Code "
            strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
            strSQL = strSQL & "       (a.User_ID      = @user_id) and "
            strSQL = strSQL & "       (a.Section_ID    = @section_id) "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@user_id", rStrUserID)
            sqlCmd.Parameters.AddWithValue("@section_id", rStrSectionID)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objUser = New User()
                objUser.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
                objUser.Creation_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date"))
                objUser.LastUpdated_By = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
                objUser.LastUpdated_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("LastUpdated_Date"))

                If (sqlReader.GetValue(sqlReader.GetOrdinal("xCreation_By_Name")).Equals(DBNull.Value)) Then
                    objUser.Created_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
                Else
                    objUser.Created_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("xCreation_By_Name"))
                End If

                If (sqlReader.GetValue(sqlReader.GetOrdinal("xLastUpdated_By_Name")).Equals(DBNull.Value)) Then
                    objUser.LastUpdated_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
                Else
                    objUser.LastUpdated_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("xLastUpdated_By_Name"))
                End If

            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingUserSectionOwnerCreationLastUpdated"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return objUser

    End Function

    Public Shared Sub InsertUpdateUserSectionOwner(ByVal rObjUser As User, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section inserts/updates user section owner record.                       ---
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

            '--- Insert / Update

            If (rObjUser.Action = "INSERT") Then 'INSERT
                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Insert Into User_SectionOwner ( "
                strSQL = strSQL & "  Company_Code, "
                strSQL = strSQL & "  User_ID, "
                strSQL = strSQL & "  Section_ID, "
                strSQL = strSQL & "  Active_From, "
                strSQL = strSQL & "  Active_Until, "
                strSQL = strSQL & "  Created_By, "
                strSQL = strSQL & "  Creation_Date, "
                strSQL = strSQL & "  LastUpdated_By, "
                strSQL = strSQL & "  LastUpdated_Date) "
                strSQL = strSQL & "Values ( "
                strSQL = strSQL & "  @company_code, "
                strSQL = strSQL & "  @user_id, "
                strSQL = strSQL & "  @section_id, "
                strSQL = strSQL & "  @active_from, "
                strSQL = strSQL & "  @active_until, "
                strSQL = strSQL & "  @created_by, "
                strSQL = strSQL & "  getdate(), "
                strSQL = strSQL & "  @lastupdated_by, "
                strSQL = strSQL & "  getdate() "
                strSQL = strSQL & ") "
                '------------------------------------------------------------------------------------------------
            Else 'UPDATE
                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Update User_SectionOwner "
                strSQL = strSQL & "Set    Active_From      = @active_from, "
                strSQL = strSQL & "       Active_Until     = @active_until, "
                strSQL = strSQL & "       LastUpdated_By   = @lastupdated_by, "
                strSQL = strSQL & "       LastUpdated_Date = getdate() "
                strSQL = strSQL & "Where  Company_Code     = @company_code and "
                strSQL = strSQL & "       User_ID          = @user_id and "
                strSQL = strSQL & "       Section_ID        = @section_id "
                '------------------------------------------------------------------------------------------------
            End If

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rObjUser.Company_Code)
            sqlCmd.Parameters.AddWithValue("@user_id", rObjUser.User_ID)
            sqlCmd.Parameters.AddWithValue("@section_id", rObjUser.MSection_ID)
            sqlCmd.Parameters.AddWithValue("@active_from", IIf(rObjUser.Active_From = "", DBNull.Value, rObjUser.Active_From))
            sqlCmd.Parameters.AddWithValue("@active_until", IIf(rObjUser.Active_Until = "", DBNull.Value, rObjUser.Active_Until))
            sqlCmd.Parameters.AddWithValue("@created_by", rObjUser.Created_By)
            sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjUser.LastUpdated_By)
            sqlCmd.ExecuteNonQuery()

            trnSQL.Commit()

        Catch ex As SqlException
            trnSQL.Rollback()
            If (ex.Number = 2627 Or ex.Number = 2601) Then
                rObjMessage.MsgCode = "DuplicationRecordUserSectionOwner"
                rObjMessage.MsgType = "W"
            Else
                rObjMessage.MsgCode = "InsertingUpdatingUserSectionOwner"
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

    Public Shared Sub DeleteUserSectionOwner(ByVal rObjUser As User, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section deletes user section owner record.                               ---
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
            strSQL = strSQL & "Delete From User_SectionOwner "
            strSQL = strSQL & "Where  Company_Code = @company_code and "
            strSQL = strSQL & "       User_ID      = @user_id and "
            strSQL = strSQL & "       Section_ID   = @section_id "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rObjUser.Company_Code)
            sqlCmd.Parameters.AddWithValue("@user_id", rObjUser.User_ID)
            sqlCmd.Parameters.AddWithValue("@section_id", rObjUser.MSection_ID)
            sqlCmd.ExecuteNonQuery()

            trnSQL.Commit()

        Catch ex As SqlException
            trnSQL.Rollback()
            rObjMessage.MsgCode = "DeletingUserSectionOwner"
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

#Region "Access Control Public Functions"

    Public Shared Function GetAccessControlUser(ByVal rStrCompanyCode As String, ByVal rStrUserGroupID As String, ByVal rStrObjectID As String, ByVal rStrAccessValue As String, ByRef rObjMessage As MessageObject) As Boolean

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds user access control information.                           ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim strSQL As String = ""
        Dim blnReturn As Boolean = False

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select Count(*) as xCount "
            strSQL = strSQL & "From   User_AccessControl "
            strSQL = strSQL & "Where  (Company_Code   = @company_code) and "
            strSQL = strSQL & "       (Object_ID      = @object_id) and "
            strSQL = strSQL & "       (UserGroup_ID   = @usergroup_id) and "
            strSQL = strSQL & "       (UserGroup_Type = 'U') and "
            strSQL = strSQL & "       (Access_Value   = @access_value) and "
            strSQL = strSQL & "       (convert(varchar,Active_From,112)  <= convert(varchar,GetDate(),112) or Active_From  is null) and "
            strSQL = strSQL & "       (convert(varchar,Active_Until,112) >= convert(varchar,GetDate(),112) or Active_Until is null) "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@object_id", rStrObjectID)
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@usergroup_id", rStrUserGroupID)
            sqlCmd.Parameters.AddWithValue("@access_value", rStrAccessValue)

            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                If (sqlReader.GetInt32(sqlReader.GetOrdinal("xCount")) = 0) Then
                    blnReturn = False
                Else
                    blnReturn = True
                End If
            End While
            sqlReader.Close()

        Catch ex As SqlException
            Return blnReturn
            rObjMessage.MsgCode = "GettingAccessControlUser"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return blnReturn

    End Function

    Public Shared Function GetAccessControlGroup(ByVal rStrCompanyCode As String, ByVal rStrUserGroupID As String, ByVal rStrObjectID As String, ByVal rStrAccessValue As String, ByRef rObjMessage As MessageObject) As Boolean

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds group access control information.                          ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim strSQL As String = ""
        Dim blnReturn As Boolean = False

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select Count(*) as xCount "
            strSQL = strSQL & "From   User_Group as a, User_AccessControl as b "
            strSQL = strSQL & "Where  (a.User_ID        = @usergroup_id) and "
            strSQL = strSQL & "       (a.Company_Code   = @company_code) and "
            strSQL = strSQL & "       (convert(varchar, a.Active_From,112)  <= convert(varchar,GetDate(),112) or a.Active_From  is null) and "
            strSQL = strSQL & "       (convert(varchar, a.Active_Until,112) >= convert(varchar,GetDate(),112) or a.Active_Until is null) and "
            strSQL = strSQL & "       (a.Company_Code   = b.Company_Code) and "
            strSQL = strSQL & "       (a.Group_Code     = b.UserGroup_ID) and "
            strSQL = strSQL & "       (b.UserGroup_Type = 'G') and "
            strSQL = strSQL & "       (convert(varchar, b.Active_From,112)  <= convert(varchar,GetDate(),112) or b.Active_From  is null) and "
            strSQL = strSQL & "       (convert(varchar, b.Active_Until,112) >= convert(varchar,GetDate(),112) or b.Active_Until is null) and "
            strSQL = strSQL & "       (b.Object_ID      = @object_id) and "
            strSQL = strSQL & "       (b.Access_Value   = @access_value) "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@usergroup_id", rStrUserGroupID)
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@object_id", rStrObjectID)
            sqlCmd.Parameters.AddWithValue("@access_value", rStrAccessValue)

            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                If (sqlReader.GetInt32(sqlReader.GetOrdinal("xCount")) = 0) Then
                    blnReturn = False
                Else
                    blnReturn = True
                End If
            End While
            sqlReader.Close()

        Catch ex As SqlException
            Return blnReturn
            rObjMessage.MsgCode = "GettingAccessControlGroup"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return blnReturn

    End Function



    Public Shared Function GetAccessControls(ByVal rStrCompanyCode As String,
                                           ByVal rStrObjectDesc As String,
                                           ByVal rStrUserGroupType As String,
                                           ByVal rStrUserGroupID As String,
                                           ByVal rStrUserGroupName As String,
                                           ByVal rStrAccessValue As String,
                                           ByRef rObjMessage As MessageObject,
                                           ByVal rStrSort As String) As List(Of User)
        '-----------------------------------------------------------------------------------------
        '---  1. This section binds user/group access level records.                           ---
        '-----------------------------------------------------------------------------------------

        Dim objUser As User
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim lstUser As List(Of User) = New List(Of User)
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            Select Case rStrUserGroupType
                Case "U"
                    '------------------------------------------------------------------------------------------------
                    strSQL = ""
                    strSQL = strSQL & "Select a.Company_Code, a.UserGroup_ID, a.UserGroup_Type, a.Object_ID, "
                    strSQL = strSQL & "       a.Access_Value, a.Active_From, a.Active_Until,  "
                    strSQL = strSQL & "       b.User_Name As UserGroup_Name, "
                    strSQL = strSQL & "       c.description As UserGroup_Type_Desc, "
                    strSQL = strSQL & "       d.description As Access_Value_Desc, "
                    strSQL = strSQL & "       e.description As Object_Desc "
                    strSQL = strSQL & "From   User_AccessControl as a "
                    strSQL = strSQL & "         Left Join User_Head b                         on a.Company_Code = b.Company_Code and a.UserGroup_ID   = b.User_ID "
                    strSQL = strSQL & "         Left Join SYS_AccessControlUserGroupType as c on a.Company_Code = c.Company_Code and a.UserGroup_Type = c.Code and c.Culture_Code = @culture_code "
                    strSQL = strSQL & "         Left Join SYS_AccessControlValue as d         on a.Company_Code = d.Company_Code and a.Access_Value   = d.Code and d.Culture_Code = @culture_code "
                    strSQL = strSQL & "         Left Join (Select Code, Description From SYS_AccessControlObject "
                    strSQL = strSQL & "                    Union "
                    strSQL = strSQL & "                    Select Menu_ID as Code, 'Menu - ' + Description as Description From Menu_Head Where Company_Code = @company_code and Culture_Code = @culture_code "
                    strSQL = strSQL & "                   ) as e on a.Object_ID = e.Code "
                    strSQL = strSQL & "Where  (a.Company_Code      = @company_code)   and "
                    strSQL = strSQL & "       (a.UserGroup_Type    = @usergroup_type or @usergroup_type is null) and "
                    strSQL = strSQL & "       (a.Access_Value      = @access_value   or @access_value is null)   and "
                    strSQL = strSQL & "       (e.description    like @object_desc)    and "
                    strSQL = strSQL & "       (a.UserGroup_ID   like @usergroup_id)   and "
                    strSQL = strSQL & "       (b.User_Name      like @usergroup_name) "

                    If rStrSort <> "" Or rStrSort <> String.Empty Then
                        strSQL = strSQL & "Order  By " & rStrSort
                    End If
          '------------------------------------------------------------------------------------------------
                Case "G"
                    '------------------------------------------------------------------------------------------------
                    strSQL = ""
                    strSQL = strSQL & "Select a.Company_Code, a.UserGroup_ID, a.UserGroup_Type, a.Object_ID, "
                    strSQL = strSQL & "       a.Access_Value, a.Active_From, a.Active_Until,  "
                    strSQL = strSQL & "       b.description As UserGroup_Name, "
                    strSQL = strSQL & "       c.description As UserGroup_Type_Desc, "
                    strSQL = strSQL & "       d.description As Access_Value_Desc, "
                    strSQL = strSQL & "       e.description As Object_Desc "
                    strSQL = strSQL & "From   User_AccessControl as a "
                    strSQL = strSQL & "         Left Join Master_UserGroup b                  on a.Company_Code = b.Company_Code and a.UserGroup_ID   = b.Code "
                    strSQL = strSQL & "         Left Join SYS_AccessControlUserGroupType as c on a.Company_Code = c.Company_Code and a.UserGroup_Type = c.Code and c.Culture_Code = @culture_code "
                    strSQL = strSQL & "         Left Join SYS_AccessControlValue as d         on a.Company_Code = d.Company_Code and a.Access_Value   = d.Code and d.Culture_Code = @culture_code "
                    strSQL = strSQL & "         Left Join (Select Code, Description From SYS_AccessControlObject "
                    strSQL = strSQL & "                    Union "
                    strSQL = strSQL & "                    Select Menu_ID as Code, 'Menu - ' + Description as Description From Menu_Head Where Company_Code = @company_code and Culture_Code = @culture_code "
                    strSQL = strSQL & "                   ) as e on a.Object_ID = e.Code "
                    strSQL = strSQL & "Where  (a.Company_Code      = @company_code)   and "
                    strSQL = strSQL & "       (a.UserGroup_Type    = @usergroup_type or @usergroup_type is null) and "
                    strSQL = strSQL & "       (a.Access_Value      = @access_value   or @access_value is null)   and "
                    strSQL = strSQL & "       (e.description    like @object_desc)    and "
                    strSQL = strSQL & "       (a.UserGroup_ID   like @usergroup_id)   and "
                    strSQL = strSQL & "       (b.description    like @usergroup_name) "

                    If rStrSort <> "" Or rStrSort <> String.Empty Then
                        strSQL = strSQL & "Order  By " & rStrSort
                    End If
          '------------------------------------------------------------------------------------------------
                Case ""
                    '------------------------------------------------------------------------------------------------
                    strSQL = ""
                    strSQL = strSQL & "Select a.Company_Code, a.UserGroup_ID, a.UserGroup_Type, a.Object_ID, "
                    strSQL = strSQL & "       a.Access_Value, a.Active_From, a.Active_Until,  "
                    strSQL = strSQL & "       b.User_Name As UserGroup_Name, "
                    strSQL = strSQL & "       c.description As UserGroup_Type_Desc, "
                    strSQL = strSQL & "       d.description As Access_Value_Desc, "
                    strSQL = strSQL & "       e.description As Object_Desc "
                    strSQL = strSQL & "From   User_AccessControl as a "
                    strSQL = strSQL & "         Left Join User_Head b                         on a.Company_Code = b.Company_Code and a.UserGroup_ID   = b.User_ID "
                    strSQL = strSQL & "         Left Join SYS_AccessControlUserGroupType as c on a.Company_Code = c.Company_Code and a.UserGroup_Type = c.Code and c.Culture_Code = @culture_code "
                    strSQL = strSQL & "         Left Join SYS_AccessControlValue as d         on a.Company_Code = d.Company_Code and a.Access_Value   = d.Code and d.Culture_Code = @culture_code "
                    strSQL = strSQL & "         Left Join (Select Code, Description From SYS_AccessControlObject "
                    strSQL = strSQL & "                    Union "
                    strSQL = strSQL & "                    Select Menu_ID as Code, 'Menu - ' + Description as Description From Menu_Head Where Company_Code = @company_code and Culture_Code = @culture_code "
                    strSQL = strSQL & "                   ) as e on a.Object_ID = e.Code "
                    strSQL = strSQL & "Where  (a.Company_Code      = @company_code)   and "
                    strSQL = strSQL & "       (a.UserGroup_Type    = @usergroup_type or @usergroup_type is null) and "
                    strSQL = strSQL & "       (a.Access_Value      = @access_value   or @access_value is null)   and "
                    strSQL = strSQL & "       (e.description    like @object_desc)    and "
                    strSQL = strSQL & "       (a.UserGroup_ID   like @usergroup_id)   and "
                    strSQL = strSQL & "       (b.User_Name      like @usergroup_name) "
                    strSQL = strSQL & "Union "
                    strSQL = strSQL & "Select a.Company_Code, a.UserGroup_ID, a.UserGroup_Type, a.Object_ID, "
                    strSQL = strSQL & "       a.Access_Value, a.Active_From, a.Active_Until,  "
                    strSQL = strSQL & "       b.description As UserGroup_Name, "
                    strSQL = strSQL & "       c.description As UserGroup_Type_Desc, "
                    strSQL = strSQL & "       d.description As Access_Value_Desc, "
                    strSQL = strSQL & "       e.description As Object_Desc "
                    strSQL = strSQL & "From   User_AccessControl as a "
                    strSQL = strSQL & "         Left Join Master_UserGroup b                  on a.Company_Code = b.Company_Code and a.UserGroup_ID   = b.Code "
                    strSQL = strSQL & "         Left Join SYS_AccessControlUserGroupType as c on a.Company_Code = c.Company_Code and a.UserGroup_Type = c.Code and c.Culture_Code = @culture_code "
                    strSQL = strSQL & "         Left Join SYS_AccessControlValue as d         on a.Company_Code = d.Company_Code and a.Access_Value   = d.Code and d.Culture_Code = @culture_code "
                    strSQL = strSQL & "         Left Join (Select Code, Description From SYS_AccessControlObject "
                    strSQL = strSQL & "                    Union "
                    strSQL = strSQL & "                    Select Menu_ID as Code, 'Menu - ' + Description as Description From Menu_Head Where Company_Code = @company_code and Culture_Code = @culture_code "
                    strSQL = strSQL & "                   ) as e on a.Object_ID = e.Code "
                    strSQL = strSQL & "Where  (a.Company_Code      = @company_code)   and "
                    strSQL = strSQL & "       (a.UserGroup_Type    = @usergroup_type or @usergroup_type is null) and "
                    strSQL = strSQL & "       (a.Access_Value      = @access_value   or @access_value is null)   and "
                    strSQL = strSQL & "       (e.description    like @object_desc)    and "
                    strSQL = strSQL & "       (a.UserGroup_ID   like @usergroup_id)   and "
                    strSQL = strSQL & "       (b.description    like @usergroup_name) "
                    If rStrSort <> "" Or rStrSort <> String.Empty Then
                        strSQL = strSQL & "Order  By " & rStrSort
                    End If
            End Select

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()

            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@usergroup_type", IIf(rStrUserGroupType = "", DBNull.Value, rStrUserGroupType))
            sqlCmd.Parameters.AddWithValue("@access_value", IIf(rStrAccessValue = "", DBNull.Value, rStrAccessValue))
            sqlCmd.Parameters.AddWithValue("@object_desc", "%" & rStrObjectDesc & "%")
            sqlCmd.Parameters.AddWithValue("@usergroup_id", "%" & rStrUserGroupID & "%")
            sqlCmd.Parameters.AddWithValue("@usergroup_name", "%" & rStrUserGroupName & "%")
            sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objUser = New User()
                objUser.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objUser.UserGroup_ID = sqlReader.GetString(sqlReader.GetOrdinal("UserGroup_ID")) 'Refers to User ID or Group ID
                objUser.UserGroup_Type = sqlReader.GetString(sqlReader.GetOrdinal("UserGroup_Type"))
                objUser.Object_ID = sqlReader.GetString(sqlReader.GetOrdinal("Object_ID"))
                objUser.Access_Value = sqlReader.GetString(sqlReader.GetOrdinal("Access_Value"))

                If (sqlReader.GetValue(sqlReader.GetOrdinal("UserGroup_Type_Desc")).Equals(DBNull.Value)) Then
                    objUser.UserGroup_Type_Desc = sqlReader.GetString(sqlReader.GetOrdinal("UserGroup_Type"))
                Else
                    objUser.UserGroup_Type_Desc = sqlReader.GetString(sqlReader.GetOrdinal("UserGroup_Type_Desc"))
                End If

                If (sqlReader.GetValue(sqlReader.GetOrdinal("Object_Desc")).Equals(DBNull.Value)) Then
                    objUser.Object_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Object_ID"))
                Else
                    objUser.Object_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Object_Desc"))
                End If

                If (sqlReader.GetValue(sqlReader.GetOrdinal("UserGroup_Name")).Equals(DBNull.Value)) Then
                    objUser.UserGroup_Name = sqlReader.GetString(sqlReader.GetOrdinal("UserGroup_ID"))
                Else
                    objUser.UserGroup_Name = sqlReader.GetString(sqlReader.GetOrdinal("UserGroup_Name"))
                End If

                If (sqlReader.GetValue(sqlReader.GetOrdinal("Access_Value_Desc")).Equals(DBNull.Value)) Then
                    objUser.Access_Value_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Access_Value"))
                Else
                    objUser.Access_Value_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Access_Value_Desc"))
                End If

                If (sqlReader.GetValue(sqlReader.GetOrdinal("Active_From")).Equals(DBNull.Value)) Then
                    objUser.Active_From = ""
                Else
                    objUser.Active_From = sqlReader.GetDateTime(sqlReader.GetOrdinal("Active_From")).ToString(GeneralManager.GetDateTimeEntryFormatConfig())
                End If

                If (sqlReader.GetValue(sqlReader.GetOrdinal("Active_Until")).Equals(DBNull.Value)) Then
                    objUser.Active_Until = ""
                Else
                    objUser.Active_Until = sqlReader.GetDateTime(sqlReader.GetOrdinal("Active_Until")).ToString(GeneralManager.GetDateTimeEntryFormatConfig())
                End If
                lstUser.Add(objUser)
            End While

            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingAccessControls"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return lstUser

    End Function

    Public Shared Function GetUserOrGroup(ByVal rStrCompanyCode As String, ByVal rStrUserGroupType As String, ByVal rStrUserGroupID As String, ByVal rStrUserGroupName As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of User) 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds user / group records.                                      ---
        '-----------------------------------------------------------------------------------------

        Dim objUser As User
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim lstUser As List(Of User) = New List(Of User)
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            Select Case rStrUserGroupType
                Case "U"
                    '------------------------------------------------------------------------------------------------
                    strSQL = ""
                    strSQL = strSQL & "Select a.Company_Code,  "
                    strSQL = strSQL & "       a.User_ID as UserGroup_ID, "
                    strSQL = strSQL & "       a.User_Name as UserGroup_Name, "
                    strSQL = strSQL & "       a.Status,"
                    strSQL = strSQL & "       b.Description as Status_Desc, "
                    strSQL = strSQL & "       'U' as UserGroup_Type, "
                    strSQL = strSQL & "       (SELECT Description FROM SYS_AccessControlUserGroupType as c WHERE c.Company_Code = a.Company_Code AND c.Code = 'U') as UserGroup_Type_Desc "
                    strSQL = strSQL & "From   User_Head as a "
                    strSQL = strSQL & "         Left Join SYS_UserHeadStatus as b on a.Status = b.Code and a.Company_Code = b.Company_Code and b.Culture_Code = @culture_code "
                    strSQL = strSQL & "Where  (a.Company_Code   =    @company_code)     and "
                    strSQL = strSQL & "       (a.User_ID        like @usergroup_id)     and "
                    strSQL = strSQL & "       (a.User_Name      like @usergroup_name)   and "
                    strSQL = strSQL & "       (a.Status = @status or @status is null) "

                    If rStrSort <> "" Or rStrSort <> String.Empty Then
                        strSQL = strSQL & "Order  By " & rStrSort
                    End If
          '------------------------------------------------------------------------------------------------
                Case "G"
                    '------------------------------------------------------------------------------------------------
                    strSQL = ""
                    strSQL = strSQL & "Select a.Company_Code,  "
                    strSQL = strSQL & "       a.Code as UserGroup_ID, "
                    strSQL = strSQL & "       a.Description as UserGroup_Name, "
                    strSQL = strSQL & "       a.Status,"
                    strSQL = strSQL & "       b.Description as Status_Desc,  "
                    strSQL = strSQL & "       'G' as UserGroup_Type, "
                    strSQL = strSQL & "       (SELECT Description FROM SYS_AccessControlUserGroupType as c WHERE c.Company_Code = a.Company_Code AND c.Code = 'G') as UserGroup_Type_Desc "
                    strSQL = strSQL & "From   Master_UserGroup as a "
                    strSQL = strSQL & "         Left Join SYS_MasterStatus as b on a.Status = b.Code and a.Company_Code = b.Company_Code and b.Culture_Code = @culture_code "
                    strSQL = strSQL & "Where  (a.Company_Code =    @company_code)     and "
                    strSQL = strSQL & "       (a.Code         like @usergroup_id)     and "
                    strSQL = strSQL & "       (a.Description  like @usergroup_name)   and "
                    strSQL = strSQL & "       (a.Status = @status or @status is null) "

                    If rStrSort <> "" Or rStrSort <> String.Empty Then
                        strSQL = strSQL & "Order  By " & rStrSort
                    End If
          '------------------------------------------------------------------------------------------------
                Case ""
                    '------------------------------------------------------------------------------------------------
                    strSQL = ""
                    strSQL = strSQL & "Select a.Company_Code,  "
                    strSQL = strSQL & "       a.User_ID as UserGroup_ID, "
                    strSQL = strSQL & "       a.User_Name as UserGroup_Name, "
                    strSQL = strSQL & "       a.Status,"
                    strSQL = strSQL & "       b.Description as Status_Desc, "
                    strSQL = strSQL & "       'U' as UserGroup_Type, "
                    strSQL = strSQL & "       (SELECT Description FROM SYS_AccessControlUserGroupType as c WHERE c.Company_Code = a.Company_Code AND c.Code = 'U') as UserGroup_Type_Desc "
                    strSQL = strSQL & "From   User_Head as a "
                    strSQL = strSQL & "         Left Join SYS_UserHeadStatus as b on a.Status = b.Code and a.Company_Code = b.Company_Code and b.Culture_Code = @culture_code "
                    strSQL = strSQL & "Where  (a.Company_Code   =    @company_code)     and "
                    strSQL = strSQL & "       (a.User_ID        like @usergroup_id)     and "
                    strSQL = strSQL & "       (a.User_Name      like @usergroup_name)   and "
                    strSQL = strSQL & "       (a.Status = @status or @status is null) "
                    strSQL = strSQL & "UNION ALL "
                    strSQL = strSQL & "Select a1.Company_Code,  "
                    strSQL = strSQL & "       a1.Code as UserGroup_ID, "
                    strSQL = strSQL & "       a1.Description as UserGroup_Name, "
                    strSQL = strSQL & "       a1.Status,"
                    strSQL = strSQL & "       b1.Description as Status_Desc,  "
                    strSQL = strSQL & "       'G' as UserGroup_Type, "
                    strSQL = strSQL & "       (SELECT Description FROM SYS_AccessControlUserGroupType as c1 WHERE c1.Company_Code = a1.Company_Code AND c1.Code = 'G') as UserGroup_Type_Desc "
                    strSQL = strSQL & "From   Master_UserGroup as a1 "
                    strSQL = strSQL & "         Left Join SYS_MasterStatus as b1 on a1.Status = b1.Code and a1.Company_Code = b1.Company_Code and b1.Culture_Code = @culture_code "
                    strSQL = strSQL & "Where  (a1.Company_Code =    @company_code)     and "
                    strSQL = strSQL & "       (a1.Code         like @usergroup_id)     and "
                    strSQL = strSQL & "       (a1.Description  like @usergroup_name)   and "
                    strSQL = strSQL & "       (a1.Status = @status or @status is null) "

                    If rStrSort <> "" Or rStrSort <> String.Empty Then
                        strSQL = strSQL & "Order  By " & rStrSort
                    End If
                    '------------------------------------------------------------------------------------------------
            End Select

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@usergroup_id", "%" & rStrUserGroupID & "%")
            sqlCmd.Parameters.AddWithValue("@usergroup_name", "%" & rStrUserGroupName & "%")
            sqlCmd.Parameters.AddWithValue("@status", IIf(rStrStatus = "", DBNull.Value, rStrStatus))
            sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objUser = New User()
                objUser.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objUser.UserGroup_Type = sqlReader.GetString(sqlReader.GetOrdinal("UserGroup_Type"))
                objUser.UserGroup_Type_Desc = sqlReader.GetString(sqlReader.GetOrdinal("UserGroup_Type_Desc"))
                objUser.UserGroup_ID = sqlReader.GetString(sqlReader.GetOrdinal("UserGroup_ID"))
                objUser.UserGroup_Name = sqlReader.GetString(sqlReader.GetOrdinal("UserGroup_Name"))
                objUser.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
                If (sqlReader.GetValue(sqlReader.GetOrdinal("Status_Desc")).Equals(DBNull.Value)) Then
                    objUser.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
                Else
                    objUser.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Status_Desc"))
                End If
                lstUser.Add(objUser)
            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingUserOrGroup"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return lstUser

    End Function

    Public Shared Function IsAccessControlExist(ByVal rObjUser As User, ByRef rObjMessage As MessageObject) As Integer
        '-----------------------------------------------------------------------------------------
        '---  1. This section check whether Access Control already exists                      ---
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
            strSQL = strSQL & "Select Count(*) "
            strSQL = strSQL & "From   User_AccessControl "
            strSQL = strSQL & "Where  Company_Code     = @company_code and "
            strSQL = strSQL & "       UserGroup_ID     = @usergroup_id and "
            strSQL = strSQL & "       UserGroup_Type   = @usergroup_type and "
            strSQL = strSQL & "       Object_ID        = @object_id and "
            strSQL = strSQL & "       Access_Value     = @access_value "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rObjUser.Company_Code)
            sqlCmd.Parameters.AddWithValue("@usergroup_id", rObjUser.UserGroup_ID)
            sqlCmd.Parameters.AddWithValue("@usergroup_type", rObjUser.UserGroup_Type)
            sqlCmd.Parameters.AddWithValue("@object_id", rObjUser.Object_ID)
            sqlCmd.Parameters.AddWithValue("@access_value", rObjUser.Access_Value)

            'Return true if exist (>1), false if not exist (<0)
            Return (Convert.ToInt32(sqlCmd.ExecuteScalar) > 0)

            trnSQL.Commit()

        Catch ex As SqlException
            trnSQL.Rollback()
            rObjMessage.MsgCode = "GettingIsAccessControlExist"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            trnSQL.Dispose()
            conSQL.Close()
            conSQL.Dispose()
        End Try

    End Function

    Public Shared Sub InsertUpdateAccessControl(ByVal rObjUser As User, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section inserts/updates user/group access control.                       ---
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

            '--- Insert / Update

            If (rObjUser.Action = "INSERT") Then 'INSERT
                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Insert Into User_AccessControl ( "
                strSQL = strSQL & "  Company_Code, "
                strSQL = strSQL & "  UserGroup_ID, "
                strSQL = strSQL & "  UserGroup_Type, "
                strSQL = strSQL & "  Object_ID,"
                strSQL = strSQL & "  Access_Value,"
                strSQL = strSQL & "  Active_From,"
                strSQL = strSQL & "  Active_Until,"
                strSQL = strSQL & "  Created_By, "
                strSQL = strSQL & "  Creation_Date, "
                strSQL = strSQL & "  LastUpdated_By, "
                strSQL = strSQL & "  LastUpdated_Date) "
                strSQL = strSQL & "Values ( "
                strSQL = strSQL & "  @company_code, "
                strSQL = strSQL & "  @usergroup_id, "
                strSQL = strSQL & "  @usergroup_type, "
                strSQL = strSQL & "  @object_id,"
                strSQL = strSQL & "  @access_value,"
                strSQL = strSQL & "  @active_from,"
                strSQL = strSQL & "  @active_until,"
                strSQL = strSQL & "  @created_by, "
                strSQL = strSQL & "  getdate(), "
                strSQL = strSQL & "  @lastupdated_by, "
                strSQL = strSQL & "  getdate() "
                strSQL = strSQL & ") "
                '------------------------------------------------------------------------------------------------
            Else 'UPDATE
                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Update User_AccessControl "
                strSQL = strSQL & "Set    Active_From      = @active_from, "
                strSQL = strSQL & "       Active_Until     = @active_until, "
                strSQL = strSQL & "       LastUpdated_By   = @lastupdated_by, "
                strSQL = strSQL & "       LastUpdated_Date = getdate() "
                strSQL = strSQL & "Where  Company_Code     = @company_code and "
                strSQL = strSQL & "       UserGroup_ID     = @usergroup_id and "
                strSQL = strSQL & "       UserGroup_Type   = @usergroup_type and "
                strSQL = strSQL & "       Object_ID        = @object_id and "
                strSQL = strSQL & "       Access_Value     = @access_value "
                '------------------------------------------------------------------------------------------------
            End If

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rObjUser.Company_Code)
            sqlCmd.Parameters.AddWithValue("@usergroup_id", rObjUser.UserGroup_ID)
            sqlCmd.Parameters.AddWithValue("@usergroup_type", rObjUser.UserGroup_Type)
            sqlCmd.Parameters.AddWithValue("@object_id", rObjUser.Object_ID)
            sqlCmd.Parameters.AddWithValue("@access_value", rObjUser.Access_Value)
            sqlCmd.Parameters.AddWithValue("@active_from", IIf(rObjUser.Active_From = "", DBNull.Value, GeneralManager.GetFormattedDate(rObjUser.Active_From)))
            sqlCmd.Parameters.AddWithValue("@active_until", IIf(rObjUser.Active_Until = "", DBNull.Value, GeneralManager.GetFormattedDate(rObjUser.Active_Until)))
            sqlCmd.Parameters.AddWithValue("@created_by", rObjUser.Created_By)
            sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjUser.LastUpdated_By)
            sqlCmd.ExecuteNonQuery()

            trnSQL.Commit()

        Catch ex As SqlException
            trnSQL.Rollback()
            If (ex.Number = 2627 Or ex.Number = 2601) Then
                rObjMessage.MsgCode = "DuplicationRecordUserGroup"
                rObjMessage.MsgType = "W"
            Else
                rObjMessage.MsgCode = "InsertingUpdatingAccessControl"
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

    Public Shared Sub DeleteAccessControl(ByVal rObjUser As User, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section deletes user /group access control record.                       ---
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
            strSQL = strSQL & "Delete User_AccessControl "
            strSQL = strSQL & "Where  Company_Code     = @company_code and "
            strSQL = strSQL & "       UserGroup_ID     = @usergroup_id and "
            strSQL = strSQL & "       UserGroup_Type   = @usergroup_type and "
            strSQL = strSQL & "       Object_ID        = @object_id and "
            strSQL = strSQL & "       Access_Value     = @access_value "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rObjUser.Company_Code)
            sqlCmd.Parameters.AddWithValue("@usergroup_id", rObjUser.UserGroup_ID)
            sqlCmd.Parameters.AddWithValue("@usergroup_type", rObjUser.UserGroup_Type)
            sqlCmd.Parameters.AddWithValue("@object_id", rObjUser.Object_ID)
            sqlCmd.Parameters.AddWithValue("@access_value", rObjUser.Access_Value)
            sqlCmd.ExecuteNonQuery()

            trnSQL.Commit()

        Catch ex As SqlException
            trnSQL.Rollback()
            rObjMessage.MsgCode = "DeletingAccessControl"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            trnSQL.Dispose()
            conSQL.Close()
            conSQL.Dispose()
        End Try

    End Sub

    Public Shared Sub DeleteUserAccessControl(ByVal rObjUser As User, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section deletes user /group access control record.                       ---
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

            strSQL = strSQL & "Delete User_AccessControl "
            strSQL = strSQL & "Where  Company_Code     = @company_code and "
            strSQL = strSQL & "       UserGroup_ID     = @usergroup_id and "
            strSQL = strSQL & "       UserGroup_Type   = @usergroup_type "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rObjUser.Company_Code)
            sqlCmd.Parameters.AddWithValue("@usergroup_id", rObjUser.UserGroup_ID)
            sqlCmd.Parameters.AddWithValue("@usergroup_type", rObjUser.UserGroup_Type)
            sqlCmd.ExecuteNonQuery()

            trnSQL.Commit()

        Catch ex As SqlException
            trnSQL.Rollback()
            rObjMessage.MsgCode = "DeletingAccessControl"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            trnSQL.Dispose()
            conSQL.Close()
            conSQL.Dispose()
        End Try

    End Sub


    Public Shared Function GetItemProviderAccess(ByVal rStrCompanyCode As String, ByVal rStrGroupCode As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject) As Boolean
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim strSQL As String = ""
        Dim blnReturn As Boolean = False

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "select a.Group_Code   "
            strSQL = strSQL & "From   User_Group as a "
            strSQL = strSQL & "         Left Join User_Head as b on a.User_ID = b.User_ID and a.Company_Code = b.Company_Code "
            strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
            strSQL = strSQL & "       (a.User_ID = @User_ID) and "
            strSQL = strSQL & "       (a.Group_Code = @group_code) and "
            strSQL = strSQL & "       (b.Status = @status or @status is null) and "
            strSQL = strSQL & "       (convert(varchar,a.Active_From,112)  <= convert(varchar,GetDate(),112) or a.Active_From  is null) and "
            strSQL = strSQL & "       (convert(varchar,a.Active_Until,112) >= convert(varchar,GetDate(),112) or a.Active_Until is null) "

            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@group_code", rStrGroupCode)
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@User_ID", rStrUserID)
            sqlCmd.Parameters.AddWithValue("@status", "A")

            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            If (sqlReader.Read()) Then
                blnReturn = True
            Else
                blnReturn = False
            End If
            sqlReader.Close()

        Catch ex As SqlException
            Return blnReturn
            rObjMessage.MsgCode = "GettingItemProviderAccess"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return blnReturn

    End Function


    Public Shared Sub InsertUserRole_UAM(ByVal rObjUser As User, ByRef rObjMessage As MessageObject)
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""
        Dim i As Integer = 0

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()
        Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

        Try


            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = <string>
                         IF Not EXISTS (SELECT * FROM [User_Head] WHERE Emp_ID = @User_ID) 
Begin
	INSERT INTO [dbo].[User_Head]
           ([Company_Code]
           ,[User_ID]
           ,[User_Name]
           ,[Password]
           ,[Email]
           ,[Status]
           ,[Active_From]
           ,[Active_Until]
           ,[Created_By]
           ,[Creation_Date]
           ,[LastUpdated_By]
           ,[LastUpdated_Date]
           ,[Emp_ID]
           ,[requiretwoFA]
           ,[Email2FA])
     VALUES
           ('C001'
           ,@User_ID
           ,@User_Name
           ,@Password
           ,@Email
           ,'A'
           ,null
           ,null
           ,@Created_By
           ,getdate()
           ,@LastUpdated_By
           ,getdate()
           ,@User_ID
           ,'Y'
           ,null)
End

IF Not EXISTS (SELECT * FROM User_Group WHERE [User_ID] = @User_ID and [Group_Code] = @UserRole_Code) 
Begin
	
	INSERT INTO [dbo].[User_Group]
			   ([Company_Code]
			   ,[User_ID]
			   ,[Group_Code]
			   ,[Active_From]
			   ,[Active_Until]
			   ,[Created_By]
			   ,[Creation_Date]
			   ,[LastUpdated_By]
			   ,[LastUpdated_Date])
		 VALUES
			   ('C001'
			   ,@User_ID
			   ,@UserRole_Code
			   ,null
			   ,null
		       ,@Created_By
               ,getdate()
               ,@LastUpdated_By
               ,getdate())
End

IF EXISTS (SELECT * FROM Employee_Head WHERE Emp_ID = @User_ID and [Status] = 'A') 
Begin
	
	IF Not EXISTS (SELECT * FROM ExternalApp_User WHERE Emp_ID = @User_ID and System_Code = (select top 1 System_Code from ExternalApp_UserRole where UserRole_Code = 'REQUESTER')) 
	BEGIN
		INSERT INTO [dbo].[ExternalApp_User]
           ([Company_Code]
           ,[System_Code]
           ,[User_ID]
           ,[User_Name]
           ,[Emp_ID]
           ,[Email]
           ,[Status]
           ,[Created_By]
           ,[Creation_Date]
           ,[LastUpdated_By]
           ,[LastUpdated_Date]
           ,[Attributes]
           ,[Active_From]
           ,[Active_Until]
           ,[Login_User_ID])
		VALUES
           ('C001'
           ,(select top 1 System_Code from ExternalApp_UserRole where UserRole_Code = 'REQUESTER')
           ,@User_ID
           ,@User_Name
		   ,@User_ID
           ,@Email
           ,'A'
           ,@Created_By
           ,getdate()
           ,@LastUpdated_By
           ,getdate()
           ,null
           ,null
           ,null
           ,@User_ID)
	END

	IF not EXISTS (SELECT * FROM ExternalApp_UserRole WHERE User_ID = @User_ID and UserRole_Code= @UserRole_Code and System_Code = (select top 1 System_Code from ExternalApp_UserRole where UserRole_Code = 'REQUESTER')) 
	BEGIN
		INSERT INTO [dbo].[ExternalApp_UserRole]
           ([Company_Code]
           ,[System_Code]
           ,[User_ID]
           ,[UserRole_Code]
           ,[Created_By]
           ,[Creation_Date]
           ,[LastUpdated_By]
           ,[LastUpdated_Date]
           ,[Active_From]
           ,[Active_Until])
		VALUES
           ('C001'
           ,(select top 1 System_Code from ExternalApp_UserRole where UserRole_Code = 'REQUESTER')
           ,@User_ID
           ,@UserRole_Code
           ,@Created_By
           ,getdate()
           ,@LastUpdated_By
           ,getdate()
           ,null
           ,null)
	END
End
                     </string>.Value()
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Transaction = trnSQL
            sqlCmd.Parameters.Clear()

            sqlCmd.Parameters.AddWithValue("@User_ID", rObjUser.User_ID)
            sqlCmd.Parameters.AddWithValue("@User_Name", rObjUser.User_Name)
            sqlCmd.Parameters.AddWithValue("@Password", rObjUser.Password)
            sqlCmd.Parameters.AddWithValue("@Email", rObjUser.Email)
            sqlCmd.Parameters.AddWithValue("@Created_By", GeneralManager.GetCurrentUserID)
            sqlCmd.Parameters.AddWithValue("@LastUpdated_By", GeneralManager.GetCurrentUserID)
            sqlCmd.Parameters.AddWithValue("@UserRole_Code", rObjUser.Group_Code)


            sqlCmd.ExecuteNonQuery()

            trnSQL.Commit()


        Catch ex As SqlException
            trnSQL.Rollback()
            rObjMessage.MsgCode = "InsertUserRole_UAM"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            trnSQL.Dispose()
            conSQL.Close()
            conSQL.Dispose()
        End Try

    End Sub

    Public Shared Sub deleteUserRole_UAM(ByVal rObjUser As User, ByRef rObjMessage As MessageObject)
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""
        Dim i As Integer = 0

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()
        Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

        Try


            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = <string>          
        delete FROM ExternalApp_UserRole WHERE User_ID = @User_ID and UserRole_Code= @UserRole_Code and System_Code = (select top 1 System_Code from ExternalApp_UserRole where UserRole_Code = 'REQUESTER')
        delete FROM User_Group WHERE [User_ID] = @User_ID and [Group_Code] = @UserRole_Code

	    IF not EXISTS (SELECT * FROM ExternalApp_UserRole WHERE User_ID = @User_ID and System_Code = (select top 1 System_Code from ExternalApp_UserRole where UserRole_Code = 'REQUESTER')) 
	    BEGIN
		    delete FROM ExternalApp_User WHERE Emp_ID = @User_ID and System_Code = (select top 1 System_Code from ExternalApp_UserRole where UserRole_Code = 'REQUESTER')
	    END

	    IF Not EXISTS (SELECT * FROM User_Group WHERE [User_ID] = @User_ID) 
	    Begin
		    delete FROM [User_Head] WHERE Emp_ID = @User_ID	
	    End
                     </string>.Value()
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Transaction = trnSQL
            sqlCmd.Parameters.Clear()

            sqlCmd.Parameters.AddWithValue("@User_ID", rObjUser.User_ID)
            sqlCmd.Parameters.AddWithValue("@UserRole_Code", rObjUser.Group_Code)

            sqlCmd.ExecuteNonQuery()

            trnSQL.Commit()


        Catch ex As SqlException
            trnSQL.Rollback()
            rObjMessage.MsgCode = "DeleteUserRole_UAM"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            trnSQL.Dispose()
            conSQL.Close()
            conSQL.Dispose()
        End Try

    End Sub


    Public Shared Sub Bulk_Insert(ByVal connectionString As String, ByVal dt As DataTable, ByVal DestinationTableName As String)

        Try
            Using connection As New SqlConnection(connectionString)
                connection.Open()

                Using trnSQL As SqlTransaction = connection.BeginTransaction(GeneralManager.GetIsolationLevelNormal)
                    Try
                        Using clearTableCmd As New SqlCommand($"DELETE FROM {DestinationTableName}", connection, trnSQL)
                            clearTableCmd.ExecuteNonQuery()
                        End Using

                        Using bulkCopy As New SqlBulkCopy(connection, SqlBulkCopyOptions.Default, trnSQL)
                            bulkCopy.DestinationTableName = DestinationTableName
                            For Each column As DataColumn In dt.Columns
                                bulkCopy.ColumnMappings.Add(column.ColumnName, column.ColumnName)
                            Next
                            bulkCopy.WriteToServer(dt)
                        End Using

                        trnSQL.Commit()
                    Catch ex As SqlException
                        trnSQL.Rollback()

                        Dim SqlException As New Exception($"Bulk_Insert - {ex.ToString}")
                        Throw SqlException

                    End Try
                End Using
            End Using
        Catch ex As Exception
            Dim Exception As New Exception($"Bulk_Insert - {ex.ToString}")
            Throw Exception
        End Try

    End Sub



#End Region





End Class
