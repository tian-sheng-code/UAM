Imports System.Collections.Generic
Imports System.Data
Imports System.Data.SqlClient
Imports System.Data.SqlTypes
Imports System.DirectoryServices
Imports System.Xml
Imports Newtonsoft.Json

Public Class SystemDeactivateDB
#Region "Private Functions"

    Private Shared Function GetSystemDeactivateTableSortBy(ByVal rStrSort As String) As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section sets sorting setting.                                             ---
        '-----------------------------------------------------------------------------------------

        Select Case rStrSort
            Case ""
                Return "a.System_Description"
            Case Else
                Return rStrSort
        End Select
    End Function
#End Region

#Region "Public Functions "

    Public Shared Function GetSystemDeactivate(ByVal rStrCompanyCode As String,
                                        ByVal rStrSystemCode As String,
                                        ByRef rObjMessage As MessageObject) As SystemDeactivate

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a master record.                                           ---
        '-----------------------------------------------------------------------------------------

        Dim objSystemDeactivate As SystemDeactivate = Nothing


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
            strSQL = strSQL & "Select a.*, "
            strSQL = strSQL & "       isnull(d.Description,'') as Status_Desc, "
            strSQL = strSQL & "       isnull(e.User_Name,'') as Created_By_Name, "
            strSQL = strSQL & "       isnull(f.User_Name,'') as LastUpdated_By_Name "
            strSQL = strSQL & "From   Master_System_Deactivate as a "
            strSQL = strSQL & "Left  Join SYS_MasterStatus as d on a.Status = d.Code and a.Company_Code = d.Company_Code and d.Culture_Code = @culture_code "
            strSQL = strSQL & "Left  Join User_Head as e on a.Created_By = e.User_ID and a.Company_Code = e.Company_Code "
            strSQL = strSQL & "Left  Join User_Head as f on a.LastUpdated_By = f.User_ID and a.Company_Code = f.Company_Code "
            strSQL = strSQL & "Where  (a.Company_Code = @Company_Code) and "
            strSQL = strSQL & "       (a.System_Code  = @System_Code)  "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@Company_Code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@System_Code", rStrSystemCode)
            sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            objSystemDeactivate = New SystemDeactivate()
            While sqlReader.Read()

                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Company_Code")) Then objSystemDeactivate.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("System_Code")) Then objSystemDeactivate.System_Code = sqlReader.GetString(sqlReader.GetOrdinal("System_Code"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("System_Description")) Then objSystemDeactivate.System_Description = sqlReader.GetString(sqlReader.GetOrdinal("System_Description"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Conn_ServerName")) Then objSystemDeactivate.Conn_ServerName = sqlReader.GetString(sqlReader.GetOrdinal("Conn_ServerName"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Conn_DatabaseName")) Then objSystemDeactivate.Conn_DatabaseName = sqlReader.GetString(sqlReader.GetOrdinal("Conn_DatabaseName"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Conn_UserID")) Then objSystemDeactivate.Conn_UserID = sqlReader.GetString(sqlReader.GetOrdinal("Conn_UserID"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Conn_Password")) Then objSystemDeactivate.Conn_Password = SystemAccessManager.GetPasswordDecryption(objSystemDeactivate.Conn_Password, "SAM@ICOF.")
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("System_Template")) Then objSystemDeactivate.System_Template = sqlReader.GetString(sqlReader.GetOrdinal("System_Template"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Remark")) Then objSystemDeactivate.Remark = sqlReader.GetString(sqlReader.GetOrdinal("Remark"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Status")) Then objSystemDeactivate.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Created_By")) Then objSystemDeactivate.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Creation_Date")) Then objSystemDeactivate.Creation_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date")).ToString(GeneralManager.GetDateTimeEntryFormatConfig)
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("LastUpdated_By")) Then objSystemDeactivate.LastUpdated_By = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("LastUpdated_Date")) Then objSystemDeactivate.LastUpdated_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("LastUpdated_Date")).ToString(GeneralManager.GetDateTimeEntryFormatConfig)
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Status_Desc")) Then objSystemDeactivate.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Status_Desc"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Created_By_Name")) Then objSystemDeactivate.Created_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("Created_By_Name"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("LastUpdated_By_Name")) Then objSystemDeactivate.LastUpdated_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By_Name"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Use_DSS_Agent")) Then objSystemDeactivate.Use_DSS_Agent = sqlReader.GetBoolean(sqlReader.GetOrdinal("Use_DSS_Agent"))
            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingSystemDeactivate"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return objSystemDeactivate

    End Function

    Public Shared Function GetSystemDeactivates(ByVal rStrConnString As String, ByVal rStrCompanyCode As String,
                                                ByVal rStrSystemCode As String,
                                                ByVal rStrSystemDescription As String,
                                                ByVal rStrSystemTemplate As String,
                                                ByVal rStrStatus As String,
                                                ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of SystemDeactivate)

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a master record.                                           ---
        '-----------------------------------------------------------------------------------------

        Dim objSystemDeactivate As SystemDeactivate
        Dim lstSystemDeactivate As List(Of SystemDeactivate) = New List(Of SystemDeactivate)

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
            strSQL = strSQL & "Select a.*, "
            strSQL = strSQL & "       isnull(d.Description,'') as Status_Desc, "
            strSQL = strSQL & "       isnull(e.User_Name,'') as Created_By_Name, "
            strSQL = strSQL & "       isnull(f.User_Name,'') as LastUpdated_By_Name "
            strSQL = strSQL & "From   Master_System_Deactivate as a "
            strSQL = strSQL & "Left  Join SYS_MasterStatus as d on a.Status = d.Code and a.Company_Code = d.Company_Code and d.Culture_Code = @culture_code "
            strSQL = strSQL & "Left  Join User_Head as e on a.Created_By = e.User_ID and a.Company_Code = e.Company_Code "
            strSQL = strSQL & "Left  Join User_Head as f on a.LastUpdated_By = f.User_ID and a.Company_Code = f.Company_Code "
            strSQL = strSQL & "Where  (a.Company_Code = @Company_Code) and "
            strSQL = strSQL & "       (a.System_Code LIKE @System_Code)  and "
            strSQL = strSQL & "       (a.System_Description LIKE @System_Description)  and "
            strSQL = strSQL & "       (a.System_Template LIKE @System_Template)  and "
            strSQL = strSQL & "       (@Status IS NULL OR a.Status = @Status)  "
            strSQL = strSQL & "Order  By " & SystemDeactivateDB.GetSystemDeactivateTableSortBy(rStrSort)
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@Company_Code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@System_Code", "%" & rStrSystemCode & "%")
            sqlCmd.Parameters.AddWithValue("@System_Description", "%" & rStrSystemDescription & "%")
            sqlCmd.Parameters.AddWithValue("@System_Template", "%" & rStrSystemTemplate & "%")
            sqlCmd.Parameters.AddWithValue("@Status", IIf(rStrStatus = Nothing, DBNull.Value, rStrStatus))
            sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()

                objSystemDeactivate = New SystemDeactivate()
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Company_Code")) Then objSystemDeactivate.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("System_Code")) Then objSystemDeactivate.System_Code = sqlReader.GetString(sqlReader.GetOrdinal("System_Code"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("System_Description")) Then objSystemDeactivate.System_Description = sqlReader.GetString(sqlReader.GetOrdinal("System_Description"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Conn_ServerName")) Then objSystemDeactivate.Conn_ServerName = sqlReader.GetString(sqlReader.GetOrdinal("Conn_ServerName"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Conn_DatabaseName")) Then objSystemDeactivate.Conn_DatabaseName = sqlReader.GetString(sqlReader.GetOrdinal("Conn_DatabaseName"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Conn_UserID")) Then objSystemDeactivate.Conn_UserID = sqlReader.GetString(sqlReader.GetOrdinal("Conn_UserID"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Conn_Password")) Then objSystemDeactivate.Conn_Password = SystemAccessManager.GetPasswordDecryption(sqlReader.GetString(sqlReader.GetOrdinal("Conn_Password")), "SAM@ICOF.")
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("System_Template")) Then objSystemDeactivate.System_Template = sqlReader.GetString(sqlReader.GetOrdinal("System_Template"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Remark")) Then objSystemDeactivate.Remark = sqlReader.GetString(sqlReader.GetOrdinal("Remark"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Status")) Then objSystemDeactivate.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Created_By")) Then objSystemDeactivate.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Creation_Date")) Then objSystemDeactivate.Creation_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date")).ToString(GeneralManager.GetDateTimeEntryFormatConfig)
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("LastUpdated_By")) Then objSystemDeactivate.LastUpdated_By = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("LastUpdated_Date")) Then objSystemDeactivate.LastUpdated_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("LastUpdated_Date")).ToString(GeneralManager.GetDateTimeEntryFormatConfig)
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Status_Desc")) Then objSystemDeactivate.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Status_Desc"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Created_By_Name")) Then objSystemDeactivate.Created_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("Created_By_Name"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("LastUpdated_By_Name")) Then objSystemDeactivate.LastUpdated_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By_Name"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("System_Type")) Then objSystemDeactivate.System_Type = sqlReader.GetString(sqlReader.GetOrdinal("System_Type"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("System_Add")) Then objSystemDeactivate.System_Add = sqlReader.GetString(sqlReader.GetOrdinal("System_Add"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("System_GroupCode")) Then objSystemDeactivate.System_GroupCode = sqlReader.GetString(sqlReader.GetOrdinal("System_GroupCode"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("System_Icon")) Then objSystemDeactivate.System_Icon = sqlReader.GetString(sqlReader.GetOrdinal("System_Icon"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Use_DSS_Agent")) Then objSystemDeactivate.Use_DSS_Agent = sqlReader.GetBoolean(sqlReader.GetOrdinal("Use_DSS_Agent"))
                lstSystemDeactivate.Add(objSystemDeactivate)

            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingSystemDeactivates"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return lstSystemDeactivate

    End Function

    Public Shared Sub InsertUpdateSystemDeactivate(ByVal rObjSystemDeactivate As SystemDeactivate, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section inserts/updates master Item record.                              ---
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

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL
            sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
            sqlCmd.Transaction = trnSQL
            '--------------------------------------------------------------------------------------------------
            '--- Begin Generate New ID
            '--------------------------------------------------------------------------------------------------

            If rObjSystemDeactivate.Action = "INSERT" Then

                sqlCmdLocked = New SqlCommand()
                sqlCmdLocked.Connection = conSQLLocked
                sqlCmdLocked.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
                sqlCmdLocked.Transaction = trnSQLLocked

                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Update SYS_AutoNumberMasterSystemDeactivate "
                strSQL = strSQL & "Set    LastReadyNumber = LastReadyNumber + 1 "
                strSQL = strSQL & "Where  Company_Code    = @company_code "
                '------------------------------------------------------------------------------------------------
                sqlCmdLocked.CommandText = strSQL
                sqlCmdLocked.Parameters.Clear()
                sqlCmdLocked.Parameters.AddWithValue("@company_code", rObjSystemDeactivate.Company_Code)
                sqlCmdLocked.ExecuteNonQuery()

                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Select * "
                strSQL = strSQL & "From   SYS_AutoNumberMasterSystemDeactivate "
                strSQL = strSQL & "Where  Company_Code = @company_code "
                '------------------------------------------------------------------------------------------------
                sqlCmdLocked.CommandText = strSQL
                sqlCmdLocked.Parameters.Clear()
                sqlCmdLocked.Parameters.AddWithValue("@company_code", rObjSystemDeactivate.Company_Code)

                If trnSQLLocked Is Nothing Then
                    sqlReaderLocked = sqlCmdLocked.ExecuteReader(CommandBehavior.CloseConnection)
                Else
                    sqlReaderLocked = sqlCmdLocked.ExecuteReader(CommandBehavior.Default)
                End If

                While sqlReaderLocked.Read()

                    strPrefix = ""
                    If (sqlReaderLocked.GetValue(sqlReaderLocked.GetOrdinal("Prefix")).Equals(DBNull.Value) = False) Then
                        strPrefix = sqlReaderLocked.GetString(sqlReaderLocked.GetOrdinal("Prefix"))
                    End If
                    lngLastReadyNumber = sqlReaderLocked.GetInt64(sqlReaderLocked.GetOrdinal("LastReadyNumber")) - 1
                    strSuffix = ""
                    If (sqlReaderLocked.GetValue(sqlReaderLocked.GetOrdinal("Suffix")).Equals(DBNull.Value) = False) Then
                        strSuffix = sqlReaderLocked.GetString(sqlReaderLocked.GetOrdinal("Suffix"))
                    End If
                    strFormat = sqlReaderLocked.GetString(sqlReaderLocked.GetOrdinal("Format"))
                End While
                sqlReaderLocked.Close()

                rObjSystemDeactivate.System_Code = SystemDeactivateManager.GetAutoSystemDeactivateCode(strPrefix, lngLastReadyNumber, strSuffix, strFormat)

            End If

            If (rObjSystemDeactivate.Action = "INSERT") Then 'INSERT

                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Insert Into Master_System_Deactivate ( "
                strSQL = strSQL & "  Company_Code, "
                strSQL = strSQL & "  System_Code, "
                strSQL = strSQL & "  System_Description, "
                strSQL = strSQL & "  Conn_ServerName, "
                strSQL = strSQL & "  Conn_DatabaseName, "
                strSQL = strSQL & "  Conn_UserID, "
                strSQL = strSQL & "  Conn_Password, "
                strSQL = strSQL & "  System_Template, "
                strSQL = strSQL & "  Remark, "
                strSQL = strSQL & "  Status, "
                strSQL = strSQL & "  Created_By, "
                strSQL = strSQL & "  Creation_Date, "
                strSQL = strSQL & "  LastUpdated_By, "
                strSQL = strSQL & "  LastUpdated_Date) "
                strSQL = strSQL & "Values ( "
                strSQL = strSQL & "  @Company_Code, "
                strSQL = strSQL & "  @System_Code, "
                strSQL = strSQL & "  @System_Description, "
                strSQL = strSQL & "  @Conn_ServerName, "
                strSQL = strSQL & "  @Conn_DatabaseName, "
                strSQL = strSQL & "  @Conn_UserID, "
                strSQL = strSQL & "  @Conn_Password, "
                strSQL = strSQL & "  @System_Template, "
                strSQL = strSQL & "  @Remark, "
                strSQL = strSQL & "  @Status, "
                strSQL = strSQL & "  @Created_By, "
                strSQL = strSQL & "  getdate(), "
                strSQL = strSQL & "  @LastUpdated_By, "
                strSQL = strSQL & "  getdate() "
                strSQL = strSQL & ") "
                '------------------------------------------------------------------------------------------------
            Else 'UPDATE
                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Update Master_System_Deactivate "
                strSQL = strSQL & "Set    System_Description   = @System_Description, "
                strSQL = strSQL & "       Conn_ServerName      = @Conn_ServerName, "
                strSQL = strSQL & "       Conn_DatabaseName    = @Conn_DatabaseName, "
                strSQL = strSQL & "       Conn_UserID          = @Conn_UserID, "
                If Not String.IsNullOrEmpty(rObjSystemDeactivate.Conn_Password) Then
                    strSQL = strSQL & "       Conn_Password        = @Conn_Password, "
                End If
                strSQL = strSQL & "       System_Template      = @System_Template, "
                strSQL = strSQL & "       Remark               = @Remark, "
                strSQL = strSQL & "       Status               = @Status, "
                strSQL = strSQL & "       LastUpdated_By       = @LastUpdated_By, "
                strSQL = strSQL & "       LastUpdated_Date     = getdate() "
                strSQL = strSQL & "Where  Company_Code         = @Company_Code and "
                strSQL = strSQL & "       System_Code          = @System_Code "
                '------------------------------------------------------------------------------------------------
            End If

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@Company_Code", rObjSystemDeactivate.Company_Code)
            sqlCmd.Parameters.AddWithValue("@System_Code", rObjSystemDeactivate.System_Code)
            sqlCmd.Parameters.AddWithValue("@System_Description", rObjSystemDeactivate.System_Description)
            sqlCmd.Parameters.AddWithValue("@Conn_ServerName", rObjSystemDeactivate.Conn_ServerName)
            sqlCmd.Parameters.AddWithValue("@Conn_DatabaseName", rObjSystemDeactivate.Conn_DatabaseName)
            sqlCmd.Parameters.AddWithValue("@Conn_UserID", rObjSystemDeactivate.Conn_UserID)
            sqlCmd.Parameters.AddWithValue("@Conn_Password", SystemAccessManager.GetPasswordEncryption(rObjSystemDeactivate.Conn_Password, "SAM@ICOF."))
            sqlCmd.Parameters.AddWithValue("@System_Template", rObjSystemDeactivate.System_Template)
            sqlCmd.Parameters.AddWithValue("@Remark", rObjSystemDeactivate.Remark)
            sqlCmd.Parameters.AddWithValue("@Status", rObjSystemDeactivate.Status)
            sqlCmd.Parameters.AddWithValue("@Created_By", rObjSystemDeactivate.Created_By)
            sqlCmd.Parameters.AddWithValue("@LastUpdated_By", rObjSystemDeactivate.LastUpdated_By)

            sqlCmd.ExecuteNonQuery()

            trnSQL.Commit()
            trnSQLLocked.Commit()

            rObjMessage.ReturnKey = rObjSystemDeactivate.System_Code

        Catch ex As SqlException
            trnSQL.Rollback()
            trnSQLLocked.Rollback()
            If (ex.Number = 2627 Or ex.Number = 2601) Then
                rObjMessage.MsgCode = "DuplicationRecordSystemDeactivate"
                rObjMessage.MsgType = "W"
            Else
                rObjMessage.MsgCode = "InsertingUpdatingSystemDeactivate"
                rObjMessage.MsgType = "E"
            End If
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            trnSQL.Dispose()
            trnSQLLocked.Dispose()
            conSQL.Close()
            conSQL.Dispose()
        End Try

    End Sub

    Public Shared Function getExternalApp_ExternalUserDeactivation(ByVal rStrConnString As String) As List(Of UserDeactivate)

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a master record.                                           ---
        '-----------------------------------------------------------------------------------------

        Dim lstUserDeactivate As List(Of UserDeactivate) = New List(Of UserDeactivate)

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
            strSQL = strSQL & "Select * from ExternalApp_ExternalUserDeactivation where Status not in ('S')"

            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()

                Dim UserDeactivate = New UserDeactivate()
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Emp_ID")) Then UserDeactivate.Emp_ID = sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Emp_Name")) Then UserDeactivate.Emp_Name = sqlReader.GetString(sqlReader.GetOrdinal("Emp_Name"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Emp_Email")) Then UserDeactivate.Emp_Email = sqlReader.GetString(sqlReader.GetOrdinal("Emp_Email"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Remark")) Then UserDeactivate.Remark = sqlReader.GetString(sqlReader.GetOrdinal("Remark"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Status")) Then UserDeactivate.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Creation_Date")) Then UserDeactivate.Creation_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date")).ToString(GeneralManager.GetDateTimeEntryFormatConfig)

                lstUserDeactivate.Add(UserDeactivate)

            End While
            sqlReader.Close()

        Catch ex As SqlException
            Return lstUserDeactivate
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return lstUserDeactivate

    End Function

    Public Shared Sub InsertUpdateExternalApp_ExternalUserDeactivation(ByVal ls_rObjUser As List(Of UserDeactivate), ByRef rObjMessage As MessageObject)
        Dim conSQL As SqlConnection = Nothing
        Dim sqlCmdLocked As SqlCommand = Nothing
        Dim trnSQLLocked As SqlTransaction = Nothing

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)



        Try

            conSQL.Open()
            trnSQLLocked = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelLocked)
            sqlCmdLocked = New SqlCommand()
            sqlCmdLocked.Connection = conSQL
            sqlCmdLocked.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
            sqlCmdLocked.Transaction = trnSQLLocked

            For Each rObjUser As UserDeactivate In ls_rObjUser
                Dim strSQL As String = "MERGE INTO [dbo].[ExternalApp_ExternalUserDeactivation] AS Target " &
                                   "Using (VALUES(@Emp_ID, @Emp_Name, @Emp_Email, @Status, @Remark)) As Source (Emp_ID, Emp_Name, Emp_Email, Status, Remark) " &
                                   "On Target.Emp_ID = Source.Emp_ID " &
                                   "When MATCHED Then " &
                                   "UPDATE SET " &
                                   "Target.Processed_Date = getdate(), " &
                                   "Target.Status = Source.Status, " &
                                   "Target.Remark = Source.Remark " &
                                   "When Not MATCHED Then " &
                                   "INSERT(Emp_ID, Emp_Name, Emp_Email, Creation_Date, Status, Remark) " &
                                   "VALUES(Source.Emp_ID, Source.Emp_Name, Source.Emp_Email, getdate(), 'P', ''); "

                sqlCmdLocked.CommandText = strSQL


                sqlCmdLocked.Parameters.Clear()
                sqlCmdLocked.Parameters.AddWithValue("@Emp_ID", rObjUser.Emp_ID)
                sqlCmdLocked.Parameters.AddWithValue("@Emp_Name", rObjUser.Emp_Name)
                sqlCmdLocked.Parameters.AddWithValue("@Emp_Email", rObjUser.Emp_Email)
                sqlCmdLocked.Parameters.AddWithValue("@Status", rObjUser.Status)
                sqlCmdLocked.Parameters.AddWithValue("@Remark", rObjUser.Remark)

                sqlCmdLocked.ExecuteNonQuery()
            Next

            trnSQLLocked.Commit()
        Catch ex As SqlException

            trnSQLLocked.Rollback()

            If (ex.Number = 2627 Or ex.Number = 2601) Then
                rObjMessage.MsgCode = "DuplicationRecordSystemDeactivate"
                rObjMessage.MsgType = "W"
            Else
                rObjMessage.MsgCode = ex.ToString()
                rObjMessage.MsgType = "E"
            End If
        Finally
            If conSQL IsNot Nothing Then
                conSQL.Close()
                conSQL.Dispose()
            End If

            If sqlCmdLocked IsNot Nothing Then
                sqlCmdLocked.Dispose()
            End If
        End Try
    End Sub

    Public Shared Sub DeleteSystemDeactivate(ByVal rObjSystemDeactivate As SystemDeactivate, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section deletes record.                                           ---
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
            strSQL = strSQL & " Delete From Master_System_Deactivate "
            strSQL = strSQL & " Where Company_Code  = @Company_Code And "
            strSQL = strSQL & "       System_Code   = @System_Code "
            '------------------------------------------------------------------------------------------------
            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@Company_Code", rObjSystemDeactivate.Company_Code)
            sqlCmd.Parameters.AddWithValue("@System_Code", rObjSystemDeactivate.System_Code)

            sqlCmd.ExecuteNonQuery()

            trnSQL.Commit()

        Catch ex As SqlException
            trnSQL.Rollback()
            rObjMessage.MsgCode = "DeletingSystemDeactivate"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            rObjMessage.MsgBody = ex.Message
            Throw
        Finally
            trnSQL.Dispose()
            conSQL.Close()
            conSQL.Dispose()
        End Try

    End Sub

#End Region

#Region "account deactivation"

    Public Shared Sub DeactivateEmployeeSystemAccount(ByVal rObjSystemDeactivate As SystemDeactivate, ByVal rStrEmpID As String, ByVal rStrEmpEmail As String, ByVal rBlnKeepEmailInDistributionList As Boolean, ByRef rObjMessage As MessageObject)
        Try
            Dim strMessage As String

            If rObjSystemDeactivate.Use_DSS_Agent Then
                strMessage = HandleDssAgentDeactivation(rObjSystemDeactivate, rStrEmpID, rStrEmpEmail)
            Else
                strMessage = HandleSqlDeactivation(rObjSystemDeactivate, rStrEmpID, rStrEmpEmail, rBlnKeepEmailInDistributionList)
            End If

            rObjMessage.MsgBody = If(String.IsNullOrEmpty(strMessage), "No record found", strMessage)

        Catch ex As Exception
            rObjMessage.MsgCode = "DeactivateEmployeeSystemAccount"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = "Error deleting access: " & ex.Message
            GeneralManager.Log(ex)
        End Try

    End Sub

    Private Shared Function HandleDssAgentDeactivation(ByVal rObjSD As SystemDeactivate, ByVal rStrEmpID As String, ByVal rStrEmpEmail As String) As String

        Dim strConn As String = GeneralManager.GetServerConnectionString(rObjSD.Conn_ServerName, rObjSD.Conn_DatabaseName, rObjSD.Conn_UserID, rObjSD.Conn_Password)
        Dim config = JsonConvert.DeserializeObject(Of OAuthApiConfig)(GeneralManager.GetOAuthApiConfig)
        Dim client As New OAuthApiClient(config.OAuthUrl, config.ClientId, config.ClientSecret, config.ClientHostName, config.DssAgentUrl)

        Dim parameters As New Dictionary(Of String, Object) From {
            {"EmpID", rStrEmpID},
            {"EmpEmail", If(String.IsNullOrEmpty(rStrEmpEmail), Nothing, rStrEmpEmail)}
        }

        Dim strTemplate As String = rObjSD.System_Template.ToUpper()
        Dim msg As New List(Of String)

        Select Case strTemplate

            Case "HDP"

                Dim n As Integer = OAuthApiClient.ExecuteDssQuery(
                client, strConn,
                "UPDATE tblRequesterM SET bitStatus = 0 WHERE (intRequesterID IN (SELECT intRequesterID FROM tblRequesterD WHERE RTRIM(ncharEmployeeID) = @EmpID) OR ncharRequesterEmail = isnull(@EmpEmail,'NotAvailable')) AND bitStatus != 0",
                parameters)

                Dim m As Integer = OAuthApiClient.ExecuteDssQuery(
                client, strConn,
                "UPDATE tblTechnicianM SET bitStatus = 0 WHERE (intTechnicianID IN (SELECT intTechnicianID FROM tblTechnicianD WHERE RTRIM(ncharEmployeeID) = @EmpID)) AND bitStatus != 0",
                parameters)

                If n = 1 Then msg.Add("1 User - Successfully Deleted Access")
                If n > 1 Then msg.Add(n & " Users - Successfully Deleted Access")

                If m = 1 Then msg.Add("1 Technician - Successfully Deleted Access")
                If m > 1 Then msg.Add(m & " Technicians - Successfully Deleted Access")

            Case "UM"

                Dim n As Integer = OAuthApiClient.ExecuteDssQuery(
                client, strConn,
                "UPDATE Sys_UserList SET Active = 0 WHERE EmployeeID = @EmpID AND Active != 0",
                parameters)

                If n > 0 Then msg.Add("Access Deactivated Successfully")

            Case "CCTS"

                Dim n As Integer = OAuthApiClient.ExecuteDssQuery(
                client, strConn,
                "UPDATE User_Account SET Is_Active = 0 WHERE (Emp_ID = @EmpID OR Email = isnull(@EmpEmail,'NotAvailable')) AND Is_Active != 0",
                parameters)

                If n > 0 Then msg.Add("Access Deactivated Successfully")

        End Select

        If msg.Count > 0 Then
            Return String.Join(vbNewLine, msg)
        End If

        Return Nothing

    End Function

    Private Shared Function HandleSqlDeactivation(ByVal rObjSystemDeactivate As SystemDeactivate, ByVal rStrEmpID As String, ByVal rStrEmpEmail As String, ByVal rBlnKeepEmailInDistributionList As Boolean) As String

        Dim strConn As String = Nothing
        Dim conSQL As SqlConnection = Nothing
        Dim sqlCmd As SqlCommand = Nothing
        Dim trnSQL As SqlTransaction = Nothing
        Dim blnHasConn As Boolean = False
        Dim strTemplate As String = rObjSystemDeactivate.System_Template.ToUpper()
        Dim strMessage As String = Nothing

        Try
            If Not String.IsNullOrEmpty(rObjSystemDeactivate.Conn_DatabaseName) Then
                blnHasConn = True

                strConn = GeneralManager.GetServerConnectionString(rObjSystemDeactivate.Conn_ServerName, rObjSystemDeactivate.Conn_DatabaseName, rObjSystemDeactivate.Conn_UserID, rObjSystemDeactivate.Conn_Password)

                conSQL = New SqlConnection(strConn)
                conSQL.Open()

                trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

                sqlCmd = New SqlCommand()
                sqlCmd.Connection = conSQL
                sqlCmd.Transaction = trnSQL
                sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()

                sqlCmd.Parameters.Add("@EmpID", SqlDbType.VarChar).Value = rStrEmpID
                sqlCmd.Parameters.Add("@EmpEmail", SqlDbType.VarChar).Value =
                If(String.IsNullOrEmpty(rStrEmpEmail), DBNull.Value, rStrEmpEmail)
            End If

            Select Case strTemplate

                Case "STANDARD"
                    strMessage = DeactivateStandardSystemAccount(rObjSystemDeactivate, sqlCmd, rStrEmpID)

                Case "CLS"
                    strMessage = DeactivateCLSSystemAccount(rObjSystemDeactivate, sqlCmd, rStrEmpID)

                Case "HDP"
                    strMessage = DeactivateHDPSystemAccount(rObjSystemDeactivate, sqlCmd, rStrEmpID)

                Case "DISTRIBUTIONLIST"
                    If rBlnKeepEmailInDistributionList Then
                        strMessage = GeneralManager.GetExitClearanceKeepEmailInDistributionListDesc
                    Else
                        strMessage = DeactivateDistributionListAccount(rObjSystemDeactivate, rStrEmpID)
                    End If

                Case "ICTS"
                    strMessage = DeactivateICTSSystemAccount(rObjSystemDeactivate, sqlCmd, rStrEmpID)

                Case "UM"
                    strMessage = DeactivateUMSystemAccount(rObjSystemDeactivate, sqlCmd, rStrEmpID)

                Case "CCTS"
                    strMessage = DeactivateCCTSSystemAccount(rObjSystemDeactivate, sqlCmd, rStrEmpID)

                Case "ICP"
                    strMessage = DeactivateICPSystemAccount(rObjSystemDeactivate, sqlCmd, rStrEmpID)

            End Select

            If trnSQL IsNot Nothing Then trnSQL.Commit()

            Return strMessage

        Catch ex As Exception

            If trnSQL IsNot Nothing Then trnSQL.Rollback()
            GeneralManager.Log(ex)
            Throw

        Finally

            If blnHasConn AndAlso conSQL IsNot Nothing Then
                If trnSQL IsNot Nothing Then trnSQL.Dispose()
                If conSQL.State = ConnectionState.Open Then conSQL.Close()
                conSQL.Dispose()
            End If

        End Try

    End Function

    Public Shared Function DeactivateStandardSystemAccount(ByVal rObjSystem As SystemDeactivate, ByVal rSqlCmd As SqlCommand, ByVal rStrEmpID As String) As String
        rSqlCmd.CommandText = "update User_Head set [Status] = 'I',LastUpdated_By = 'UAM', LastUpdated_Date = GETDATE() where (Emp_ID = @EmpID or Email = isnull(@EmpEmail,'NotAvailable')) and [Status] != 'I'"
        Dim n As Integer = rSqlCmd.ExecuteNonQuery()
        If n > 0 Then Return "Successfully Deleted Access"
        Return Nothing
    End Function
    Public Shared Function GetEmployeeSystemList(ByVal rObjSystemDeactivate As SystemDeactivate, ByRef rObjMessage As MessageObject) As List(Of BaseUser)
        Dim strConn As String = Nothing
        Dim conSQL As SqlConnection = Nothing
        Dim sqlCmd As SqlCommand = Nothing
        Dim trnSQL As SqlTransaction = Nothing
        Dim blnHasConn As Boolean = False
        Dim strSystem As String = rObjSystemDeactivate.System_Description
        Dim strTemplate As String = rObjSystemDeactivate.System_Template.ToUpper()
        Dim ls_user As New List(Of BaseUser)

        Try
            ' Open database connection
            If Not String.IsNullOrEmpty(rObjSystemDeactivate.Conn_DatabaseName) Then
                blnHasConn = True
                strConn = GeneralManager.GetServerConnectionString(rObjSystemDeactivate.Conn_ServerName, rObjSystemDeactivate.Conn_DatabaseName, rObjSystemDeactivate.Conn_UserID, rObjSystemDeactivate.Conn_Password)
                conSQL = New SqlConnection(strConn)
                conSQL.Open()

                sqlCmd = New SqlCommand()
                sqlCmd.Connection = conSQL
                sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
            End If

            ' Execute deactivation according to system template
            Select Case strTemplate
                Case "STANDARD"
                    ls_user = GetStandardSystemAccount(sqlCmd, rObjSystemDeactivate.System_Description)
                Case "HDP"
                    ls_user = GetHDPSystemAccount(sqlCmd, rObjSystemDeactivate.System_Description)
                Case "ICTS"
                    ls_user = GetICTSSystemAccount(sqlCmd, rObjSystemDeactivate.System_Description)
                Case "CCTS"
                    ls_user = GetCCTSSystemAccount(sqlCmd, rObjSystemDeactivate.System_Description)
                Case "ICP"
                    ls_user = GetICPSystemAccount(sqlCmd, rObjSystemDeactivate.System_Description)
                Case "UM"
                    ls_user = GetUMAccount(sqlCmd, rObjSystemDeactivate.System_Description)
            End Select

        Catch ex As Exception
            rObjMessage.MsgCode = "GetEmployeeSystemList"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = "GetEmployeeSystemList: " & ex.Message
            GeneralManager.Log(ex)

        Finally
            If blnHasConn Then
                If conSQL.State = ConnectionState.Open Then conSQL.Close()
                conSQL.Dispose()
            End If
        End Try

        Return ls_user

    End Function


    Public Shared Function GetICPSystemAccount(ByVal rSqlCmd As SqlCommand, ByVal System_Description As String) As List(Of BaseUser)
        Dim ls_user As New List(Of BaseUser)

        Try
            Dim sqlReader As SqlDataReader
            rSqlCmd.CommandText = "SELECT [nvarcharUserID], [nvarcharName], [nvarcharEmail], [Emp_ID], [bitInactive] FROM [icp_tbUsers]"
            sqlReader = rSqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                Dim u As New BaseUser
                u.Employee_ID = GetColumnValueAsString(sqlReader, "Emp_ID")
                u.User_ID = GetColumnValueAsString(sqlReader, "nvarcharUserID")
                u.User_Name = GetColumnValueAsString(sqlReader, "nvarcharName")
                u.Email = GetColumnValueAsString(sqlReader, "nvarcharEmail")
                u.Status = If(GetColumnValueAsString(sqlReader, "bitInactive") = "True", "I", "A")
                u.System_Description = System_Description

                ls_user.Add(u)
            End While

            sqlReader.Close()
        Catch ex As Exception
            Throw New ApplicationException("Error in GetICPSystemAccount.", ex)
        End Try

        Return ls_user
    End Function


    Public Shared Function GetCCTSSystemAccount(ByVal rSqlCmd As SqlCommand, ByVal System_Description As String) As List(Of BaseUser)
        Dim ls_user As New List(Of BaseUser)

        Try
            Dim sqlReader As SqlDataReader
            rSqlCmd.CommandText = "SELECT User_ID, Emp_ID, User_Name, Email, Is_Active FROM [User_Account]"
            sqlReader = rSqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                Dim u As New BaseUser
                u.Employee_ID = GetColumnValueAsString(sqlReader, "Emp_ID")
                u.User_ID = GetColumnValueAsString(sqlReader, "User_ID")
                u.User_Name = GetColumnValueAsString(sqlReader, "User_Name")
                u.Email = GetColumnValueAsString(sqlReader, "Email")
                u.Status = If(GetColumnValueAsString(sqlReader, "Is_Active") = "True", "A", "I")
                u.System_Description = System_Description

                ls_user.Add(u)
            End While

            sqlReader.Close()
        Catch ex As Exception
            Throw New ApplicationException("Error in GetCCTSSystemAccount.", ex)
        End Try

        Return ls_user
    End Function


    Public Shared Function GetICTSSystemAccount(ByVal rSqlCmd As SqlCommand, ByVal System_Description As String) As List(Of BaseUser)
        Dim ls_user As New List(Of BaseUser)

        Try
            Dim sqlReader As SqlDataReader
            rSqlCmd.CommandText = "SELECT User_ID, Emp_ID, User_Name, Email, Status FROM [User_Head]"
            sqlReader = rSqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                Dim u As New BaseUser
                u.Employee_ID = GetColumnValueAsString(sqlReader, "Emp_ID")
                u.User_ID = GetColumnValueAsString(sqlReader, "User_ID")
                u.User_Name = GetColumnValueAsString(sqlReader, "User_Name")
                u.Email = GetColumnValueAsString(sqlReader, "Email")
                u.Status = GetColumnValueAsString(sqlReader, "Status")
                u.System_Description = System_Description

                ls_user.Add(u)
            End While

            sqlReader.Close()
        Catch ex As Exception
            Throw New ApplicationException("Error in GetICTSSystemAccount.", ex)
        End Try

        Return ls_user
    End Function


    Public Shared Function GetHDPSystemAccount(ByVal rSqlCmd As SqlCommand, ByVal System_Description As String) As List(Of BaseUser)
        Dim ls_user As New List(Of BaseUser)

        Try
            Dim sqlReader As SqlDataReader
            rSqlCmd.CommandText = "SELECT ncharRequesterName, ncharRequesterEmail, m.intRequesterID, d.ncharEmployeeID, m.bitStatus 
                               FROM [tblRequesterM] m
                               LEFT JOIN [tblRequesterD] d ON d.intRequesterID = m.intRequesterID"
            sqlReader = rSqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                Dim u As New BaseUser
                u.Employee_ID = GetColumnValueAsString(sqlReader, "ncharEmployeeID")
                u.User_ID = GetColumnValueAsString(sqlReader, "intRequesterID")
                u.User_Name = GetColumnValueAsString(sqlReader, "ncharRequesterName")
                u.Email = GetColumnValueAsString(sqlReader, "ncharRequesterEmail")
                u.Status = If(GetColumnValueAsString(sqlReader, "bitStatus") = "True", "A", "I")
                u.System_Description = System_Description

                ls_user.Add(u)
            End While

            sqlReader.Close()
        Catch ex As Exception
            Throw New ApplicationException("Error In GetHDPSystemAccount.", ex)
        End Try

        Return ls_user
    End Function


    Public Shared Function GetStandardSystemAccount(ByVal rSqlCmd As SqlCommand, ByVal System_Description As String) As List(Of BaseUser)
        Dim ls_user As New List(Of BaseUser)

        Try
            Dim sqlReader As SqlDataReader
            rSqlCmd.CommandText = "Select User_ID, Emp_ID, User_Name, Email, Status FROM [User_Head]"
            sqlReader = rSqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                Dim u As New BaseUser
                u.Employee_ID = GetColumnValueAsString(sqlReader, "Emp_ID")
                u.User_ID = GetColumnValueAsString(sqlReader, "User_ID")
                u.User_Name = GetColumnValueAsString(sqlReader, "User_Name")
                u.Email = GetColumnValueAsString(sqlReader, "Email")
                u.Status = GetColumnValueAsString(sqlReader, "Status")
                u.System_Description = System_Description

                ls_user.Add(u)
            End While

            sqlReader.Close()
        Catch ex As Exception
            Throw New ApplicationException("Error in GetStandardSystemAccount.", ex)
        End Try

        Return ls_user
    End Function

    Public Shared Function GetUMAccount(ByVal rSqlCmd As SqlCommand, ByVal System_Description As String) As List(Of BaseUser)
        Dim ls_user As New List(Of BaseUser)

        Try
            Dim sqlReader As SqlDataReader
            rSqlCmd.CommandText = "select UserID,UserName,EmployeeID,Email,Active from Sys_UserList"
            sqlReader = rSqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                Dim u As New BaseUser
                u.Employee_ID = GetColumnValueAsString(sqlReader, "EmployeeID")
                u.User_ID = GetColumnValueAsString(sqlReader, "UserID")
                u.User_Name = GetColumnValueAsString(sqlReader, "UserName")
                u.Email = GetColumnValueAsString(sqlReader, "Email")
                u.Status = If(GetColumnValueAsString(sqlReader, "Active") = "True", "A", "I")
                u.System_Description = System_Description

                ls_user.Add(u)
            End While

            sqlReader.Close()
        Catch ex As Exception
            Throw New ApplicationException("Error in GetStandardSystemAccount.", ex)
        End Try

        Return ls_user
    End Function



    Public Shared Function GetColumnValueAsString(sqlReader As SqlDataReader, columnName As String) As String
        If Not IsDBNull(sqlReader(columnName)) Then
            Try
                Return Convert.ToString(sqlReader(columnName))
            Catch ex As Exception
                Return String.Empty
            End Try
        Else
            Return String.Empty
        End If
    End Function



    Public Shared Function DeactivateCLSSystemAccount(ByVal rObjSystem As SystemDeactivate, ByVal rSqlCmd As SqlCommand, ByVal rStrEmpID As String) As String
        rSqlCmd.CommandText = "UPDATE tblUser SET Status = 'Inactive' WHERE Emp_ID = @EmpID AND Status != 'Inactive'"
        Dim n As Integer = rSqlCmd.ExecuteNonQuery()
        If n > 0 Then Return "Successfully Deleted Access"
        Return Nothing
    End Function

    Public Shared Function DeactivateHDPSystemAccount(ByVal rObjSystem As SystemDeactivate, ByVal rSqlCmd As SqlCommand, ByVal rStrEmpID As String) As String
        rSqlCmd.CommandText = "UPDATE tblRequesterM SET bitStatus = 0 WHERE (intRequesterID IN (SELECT intRequesterID FROM tblRequesterD WHERE RTRIM(ncharEmployeeID) = @EmpID) or ncharRequesterEmail = isnull(@EmpEmail,'NotAvailable')) AND bitStatus != 0"
        Dim n As Integer = rSqlCmd.ExecuteNonQuery()

        rSqlCmd.CommandText = "UPDATE tblTechnicianM SET bitStatus = 0 WHERE (intTechnicianID IN (SELECT intTechnicianID FROM tblTechnicianD WHERE RTRIM(ncharEmployeeID) = @EmpID)) AND bitStatus != 0"
        Dim m As Integer = rSqlCmd.ExecuteNonQuery()

        Dim msg As List(Of String) = New List(Of String)

        If n = 1 Then msg.Add(n & " User - Successfully Deleted Access")
        If n > 1 Then msg.Add(n & " Users - Successfully Deleted Access")
        If m = 1 Then msg.Add(m & " Technician - Successfully Deleted Access")
        If m > 1 Then msg.Add(m & " Technicians - Successfully Deleted Access")

        If msg.Count <= 0 Then Return Nothing
        Return String.Join(vbNewLine, msg)
    End Function

    Public Shared Function DeactivateICTSSystemAccount(ByVal rObjSystem As SystemDeactivate, ByVal rSqlCmd As SqlCommand, ByVal rStrEmpID As String) As String
        'this will send email to ICTS system owner if user is supervisor
        rSqlCmd.CommandText = <string>
        SELECT TOP 1 c.User_Name
        FROM User_Head a 
          JOIN User_Department b ON a.User_ID = b.User_ID
          JOIN User_Head c ON ISNULL(b.Supervisor_ID,'') = c.User_ID
        WHERE a.Status='A' AND c.Emp_ID = @EmpID
    </string>

        Dim strName As String = rSqlCmd.ExecuteScalar()
        If Not strName Is Nothing Then
            Dim strSubject As String = "Deactivation of " & rStrEmpID & " - " & strName & " as Supervisor in " & rObjSystem.System_Description
            Dim strMsg As String = "Dear All,<BR><BR>" _
                                   & "Please provide supervisor replacement in " & rObjSystem.System_Description & " for following staff:" _
                                   & "<BR><BR>Employee ID: " & rStrEmpID _
                                   & "<BR>Employee Name: " & strName _
                                   & "<BR><BR>" _
                                   & "Best Regards,<BR>Administrator<BR><BR>This is system generated e-mail.<BR>Please do not reply to this e-mail address."
            GeneralManager.SendEmail(GeneralManager.GetEmailAddress, rObjSystem.Remark, GeneralManager.GetTechnicalSupportEmail, "", strSubject, strMsg, "X", rStrEmpID)

            Return strName & " is supervisor, replacement staff will be required"
        Else

            Return DeactivateStandardSystemAccount(rObjSystem, rSqlCmd, rStrEmpID)

        End If

        Return Nothing
    End Function

    Public Shared Function DeactivateDistributionListAccount(ByVal rObjSystem As SystemDeactivate, ByVal rStrEmpID As String) As String
        Dim lstEmail As List(Of Employee) = EmployeeManager.GetEmployeeEmails(rStrEmpID, Nothing, "")

        Dim lstError As New List(Of String)
        Dim lstOK As New List(Of String)

        For Each objEmail As Employee In lstEmail
            Dim strEmail As String = objEmail.Email

            Using root As DirectoryEntry = New DirectoryEntry(rObjSystem.Conn_ServerName, rObjSystem.Conn_UserID, rObjSystem.Conn_Password)
                Using searcher As DirectorySearcher = New DirectorySearcher(root)
                    searcher.Filter = "(&(mail=" & strEmail & "))"
                    Try
                        Using user As DirectoryEntry = searcher.FindOne().GetDirectoryEntry()

                            'get all groups of the user
                            Dim lst As PropertyValueCollection = user.Properties("memberOf")
                            For Each itm In lst

                                'get each group
                                searcher.Filter = "(&(distinguishedName=" & itm.ToString() & "))"
                                Using grp As DirectoryEntry = searcher.FindOne().GetDirectoryEntry()

                                    'check if group has proxyAddresses (for distribution list)
                                    If grp.Properties.Contains("proxyAddresses") AndAlso grp.Properties("proxyAddresses").Count > 0 Then
                                        grp.Invoke("Remove", user.Path)
                                        lstOK.Add(strEmail & " - " & grp.Properties("mail").Value())
                                    End If
                                End Using
                            Next
                        End Using
                    Catch ex As Exception
                        lstError.Add("Error removing " & strEmail & " from distribution list: " & ex.Message)
                    End Try
                End Using
            End Using
        Next

        If lstOK.Count + lstError.Count <= 0 Then Return Nothing

        Dim lstLog As New List(Of String)
        lstLog.AddRange(lstError)

        If lstOK.Count > 0 Then
            lstLog.Add("Successfully Deleted Access:")
            lstLog.AddRange(lstOK)
        End If

        Return String.Join(vbNewLine, lstLog)
    End Function

    Public Shared Function DeactivateUMSystemAccount(ByVal rObjSystem As SystemDeactivate, ByVal rSqlCmd As SqlCommand, ByVal rStrEmpID As String) As String
        rSqlCmd.CommandText = "UPDATE Sys_UserList SET Active = 0 WHERE EmployeeID = @EmpID AND Active != 0"
        Dim n As Integer = rSqlCmd.ExecuteNonQuery()
        If n > 0 Then Return "Access Deactivated Successfully"
        Return Nothing
    End Function

    Public Shared Function DeactivateCCTSSystemAccount(ByVal rObjSystem As SystemDeactivate, ByVal rSqlCmd As SqlCommand, ByVal rStrEmpID As String) As String
        rSqlCmd.CommandText = "UPDATE User_Account SET Is_Active = 0 WHERE (Emp_ID = @EmpID or Email=isnull(@EmpEmail,'NotAvailable')) AND Is_Active != 0"
        Dim n As Integer = rSqlCmd.ExecuteNonQuery()
        If n > 0 Then Return "Access Deactivated Successfully"
        Return Nothing
    End Function

    Public Shared Function DeactivateICPSystemAccount(ByVal rObjSystem As SystemDeactivate, ByVal rSqlCmd As SqlCommand, ByVal rStrEmpID As String) As String
        rSqlCmd.CommandText = "UPDATE [icp_tbUsers] SET bitInactive = 1 WHERE (Emp_ID = @EmpID or nvarcharEmail = isnull(@EmpEmail,'NotAvailable')) AND bitInactive != 1"
        Dim n As Integer = rSqlCmd.ExecuteNonQuery()
        If n > 0 Then Return "Access Deactivated Successfully"
        Return Nothing
    End Function



#End Region

#Region "account checking"

    Public Shared Function CheckEmployeeSystemAccount(ByVal rObjSystemDeactivate As SystemDeactivate, ByVal rStrEmpID As String, ByRef rObjMessage As MessageObject) As Boolean
        Dim strConn As String = Nothing
        Dim conSQL As SqlConnection = Nothing
        Dim sqlCmd As SqlCommand = Nothing
        Dim trnSQL As SqlTransaction = Nothing
        Dim blnHasConn As Boolean = False
        Dim strSystem As String = rObjSystemDeactivate.System_Description
        Dim strTemplate As String = rObjSystemDeactivate.System_Template.ToUpper()
        Dim strMessage As String = ""
        Dim blnFoundEmp As Boolean = False
        Try
            'open database connection
            If Not String.IsNullOrEmpty(rObjSystemDeactivate.Conn_DatabaseName) Then
                blnHasConn = True
                strConn = GeneralManager.GetServerConnectionString(rObjSystemDeactivate.Conn_ServerName, rObjSystemDeactivate.Conn_DatabaseName, rObjSystemDeactivate.Conn_UserID, rObjSystemDeactivate.Conn_Password)
                conSQL = New SqlConnection(strConn)
                conSQL.Open()

                trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

                sqlCmd = New SqlCommand()
                sqlCmd.Connection = conSQL
                sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
                sqlCmd.Transaction = trnSQL
                sqlCmd.Parameters.Add("@EmpID", SqlDbType.VarChar).Value = rStrEmpID
            End If

            'execute account checking according to system template
            If strTemplate = "STANDARD" Then
                blnFoundEmp = CheckStandardSystemAccount(rObjSystemDeactivate, sqlCmd, rStrEmpID)
            ElseIf strTemplate = "CLS" Then
                blnFoundEmp = CheckCLSSystemAccount(rObjSystemDeactivate, sqlCmd, rStrEmpID)
            ElseIf strTemplate = "HDP" Then
                blnFoundEmp = CheckHDPSystemAccount(rObjSystemDeactivate, sqlCmd, rStrEmpID)
            ElseIf strTemplate = "DISTRIBUTIONLIST" Then
                blnFoundEmp = CheckDistributionListAccount(rObjSystemDeactivate, rStrEmpID)
            ElseIf strTemplate = "ICTS" Then
                blnFoundEmp = CheckICTSSystemAccount(rObjSystemDeactivate, sqlCmd, rStrEmpID)
            ElseIf strTemplate = "UM" Then
                blnFoundEmp = CheckUMSystemAccount(rObjSystemDeactivate, sqlCmd, rStrEmpID)
            End If

            If trnSQL IsNot Nothing Then trnSQL.Commit()
        Catch ex As Exception
            If trnSQL IsNot Nothing Then trnSQL.Rollback()

            rObjMessage.MsgCode = "CheckEmployeeSystemAccount"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = "Error checking account: " & ex.Message
            GeneralManager.Log(ex)

        Finally
            If blnHasConn Then
                If trnSQL IsNot Nothing Then trnSQL.Dispose()
                If conSQL.State = ConnectionState.Open Then conSQL.Close()
                conSQL.Dispose()
            End If
        End Try

        Return blnFoundEmp

    End Function

    Public Shared Function CheckStandardSystemAccount(ByVal rObjSystem As SystemDeactivate, ByVal rSqlCmd As SqlCommand, ByVal rStrEmpID As String) As Boolean
        rSqlCmd.CommandText = "SELECT COUNT(*) FROM User_Head WHERE Emp_ID = @EmpID AND Status != 'I'"
        Dim cnt As Integer = CInt(rSqlCmd.ExecuteScalar())
        If cnt > 0 Then
            Return True
        Else
            Return False
        End If
    End Function

    Public Shared Function CheckCLSSystemAccount(ByVal rObjSystem As SystemDeactivate, ByVal rSqlCmd As SqlCommand, ByVal rStrEmpID As String) As Boolean
        rSqlCmd.CommandText = "SELECT COUNT(*) FROM tblUser WHERE Emp_ID = @EmpID AND Status != 'Inactive'"
        Dim cnt As Integer = CInt(rSqlCmd.ExecuteScalar())
        If cnt > 0 Then
            Return True
        Else
            Return False
        End If
    End Function

    Public Shared Function CheckHDPSystemAccount(ByVal rObjSystem As SystemDeactivate, ByVal rSqlCmd As SqlCommand, ByVal rStrEmpID As String) As Boolean
        rSqlCmd.CommandText = "SELECT COUNT(*) FROM tblRequesterM WHERE intRequesterID IN (SELECT intRequesterID FROM tblRequesterD WHERE RTRIM(ncharEmployeeID) = @EmpID) AND bitStatus != 0"
        Dim cnt1 As Integer = CInt(rSqlCmd.ExecuteScalar())

        rSqlCmd.CommandText = "SELECT COUNT(*) FROM tblTechnicianM WHERE intTechnicianID IN (SELECT intTechnicianID FROM tblTechnicianD WHERE RTRIM(ncharEmployeeID) = @EmpID) AND bitStatus != 0"
        Dim cnt2 As Integer = CInt(rSqlCmd.ExecuteScalar())

        If cnt1 > 0 Or cnt2 > 0 Then
            Return True
        Else
            Return False
        End If
    End Function

    Public Shared Function CheckICTSSystemAccount(ByVal rObjSystem As SystemDeactivate, ByVal rSqlCmd As SqlCommand, ByVal rStrEmpID As String) As Boolean
        'this will send email to ICTS system owner if user is supervisor
        rSqlCmd.CommandText = <string>SELECT COUNT(*) FROM User_Head a WHERE Status='A' AND Emp_ID = @EmpID</string>
        Dim cnt As Integer = CInt(rSqlCmd.ExecuteScalar())
        If cnt > 0 Then
            Return True
        Else
            Return False
        End If
    End Function

    Public Shared Function CheckDistributionListAccount(ByVal rObjSystem As SystemDeactivate, ByVal rStrEmpID As String) As Boolean
        Dim lstEmail As List(Of Employee) = EmployeeManager.GetEmployeeEmails(rStrEmpID, Nothing, "")

        Dim lstError As New List(Of String)
        Dim lstOK As New List(Of String)

        For Each objEmail As Employee In lstEmail
            Dim strEmail As String = objEmail.Email

            Using root As DirectoryEntry = New DirectoryEntry(rObjSystem.Conn_ServerName, rObjSystem.Conn_UserID, rObjSystem.Conn_Password)
                Using searcher As DirectorySearcher = New DirectorySearcher(root)
                    searcher.Filter = "(&(mail=" & strEmail & "))"
                    Try
                        Using user As DirectoryEntry = searcher.FindOne().GetDirectoryEntry()

                            'get all groups of the user
                            Dim lst As PropertyValueCollection = user.Properties("memberOf")
                            For Each itm In lst

                                'get each group
                                searcher.Filter = "(&(distinguishedName=" & itm.ToString() & "))"
                                Using grp As DirectoryEntry = searcher.FindOne().GetDirectoryEntry()

                                    'check if group has proxyAddresses (for distribution list)
                                    If grp.Properties.Contains("proxyAddresses") AndAlso grp.Properties("proxyAddresses").Count > 0 Then
                                        'grp.Invoke("Remove", user.Path)
                                        lstOK.Add(strEmail & " - " & grp.Properties("mail").Value())
                                    End If
                                End Using
                            Next
                        End Using
                    Catch ex As Exception
                        lstError.Add("Error checking " & strEmail & " in distribution list: " & ex.Message)
                    End Try
                End Using
            End Using
        Next

        If lstOK.Count > 0 Then
            Return True
        Else
            Return False
        End If

    End Function

    Public Shared Function CheckUMSystemAccount(ByVal rObjSystem As SystemDeactivate, ByVal rSqlCmd As SqlCommand, ByVal rStrEmpID As String) As Boolean
        rSqlCmd.CommandText = "SELECT COUNT(*) FROM Sys_UserList WHERE EmployeeID = @EmpID AND Active != 0"
        Dim cnt As Integer = CInt(rSqlCmd.ExecuteScalar())
        If cnt > 0 Then
            Return True
        Else
            Return False
        End If
    End Function

#End Region
End Class
