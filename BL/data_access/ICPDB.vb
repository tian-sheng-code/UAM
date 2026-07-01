Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic

Public Class ICPDB

#Region "Private Functions"

    Private Shared Function GetUserTableSortBy(ByVal rStrSort As String) As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section sets sorting setting for Server List.                             ---
        '-----------------------------------------------------------------------------------------

        Select Case LCase(rStrSort)
            Case "user_id"
                Return "a.nvarcharUserID"
            Case "user_id desc"
                Return "a.nvarcharUserID DESC"
            Case "user_name"
                Return "a.nvarcharName"
            Case "user_name desc"
                Return "a.nvarcharName DESC"
            Case "email"
                Return "a.nvarcharEmail"
            Case "email desc"
                Return "a.nvarcharEmail DESC"
            Case "inactive"
                Return "a.bitInactive"
            Case "inactive desc"
                Return "a.bitInactive DESC"
            Case Else
                Return "a.nvarcharName"
        End Select

    End Function

#End Region

#Region "Public Functions"

    Public Shared Function GetUsers(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByVal rStrUserName As String, ByVal rStrEmail As String, ByVal rStrInactive As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String, Optional objSystemAccess As SystemAccess = Nothing) As List(Of ICP) 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. This section bind servers records.                                            ---
        '-----------------------------------------------------------------------------------------

        Dim objICP As ICP
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim lstICP As List(Of ICP) = New List(Of ICP)
        Dim strSQL As String = ""
        Dim i As Integer = 0
        Dim lstEmployeeMaster As List(Of Employee) = New List(Of Employee)
        If GeneralManager.GetFilterData = 1 Then
            lstEmployeeMaster = EmployeeManager.GetEmployees("", "", "", "", "", "", "", "", "", "", "", rObjMessage, "")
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
            strSQL = strSQL & "From   icp_tbUsers" & rStrSourceTableType & " as a "
            strSQL = strSQL & "Where  (a.nvarcharUserID = @user_id or @user_id is null) and "
            strSQL = strSQL & "       (a.nvarcharName like @user_name or @user_name is null) and  "
            strSQL = strSQL & "       (a.nvarcharEmail like @email or @email is null) and "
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
            strSQL = strSQL & "       (a.bitInactive = @inactive or @inactive is null)"
            strSQL = strSQL & "Order  By " & ICPDB.GetUserTableSortBy(rStrSort) & " "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@user_id", IIf(rStrUserID = "", DBNull.Value, rStrUserID))
            sqlCmd.Parameters.AddWithValue("@user_name", IIf(rStrUserName = "", DBNull.Value, "%" & rStrUserName & "%"))
            sqlCmd.Parameters.AddWithValue("@email", IIf(rStrEmail = "", DBNull.Value, "%" & rStrEmail & "%"))
            If rStrInactive = GeneralManager.GetYesCode Then
                sqlCmd.Parameters.AddWithValue("@inactive", "1")
            ElseIf rStrInactive = GeneralManager.GetNoCode Then
                sqlCmd.Parameters.AddWithValue("@inactive", "0")
            Else
                sqlCmd.Parameters.AddWithValue("@inactive", DBNull.Value)
            End If
            If lstEmployeeMaster.Count > 0 And GeneralManager.GetFilterData = 1 Then
                For i = 0 To lstEmployeeMaster.Count - 1
                    sqlCmd.Parameters.AddWithValue("@emp_id" & i.ToString, lstEmployeeMaster(i).Employee_ID)
                Next
            End If
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objICP = New ICP()
                objICP.System_Code = rStrSystemCode
                objICP.User_ID = sqlReader.GetString(sqlReader.GetOrdinal("nvarcharUserID"))
                objICP.User_Name = sqlReader.GetString(sqlReader.GetOrdinal("nvarcharName"))
                objICP.Email = sqlReader.GetString(sqlReader.GetOrdinal("nvarcharEmail"))
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Emp_ID")).Equals(DBNull.Value)) Then
                    objICP.Employee_ID = sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID"))
                End If
                If (sqlReader.GetValue(sqlReader.GetOrdinal("datetimeLastLogin")).Equals(DBNull.Value)) Then
                    objICP.Last_Login_Date = ""
                Else
                    objICP.Last_Login_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("datetimeLastLogin")), GeneralManager.GetDateTimeReadOnlyFormatConfig)
                End If
                objICP.Inactive = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitInactive"))

                If (sqlReader.GetValue(sqlReader.GetOrdinal("nvarcharCreatedBy")).Equals(DBNull.Value)) Then
                    objICP.Created_By = ""
                Else
                    objICP.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("nvarcharCreatedBy"))
                End If
                If (sqlReader.GetValue(sqlReader.GetOrdinal("nvarcharCreatedBy")).Equals(DBNull.Value)) Then
                    objICP.Created_ByName = ""
                Else
                    objICP.Created_ByName = sqlReader.GetString(sqlReader.GetOrdinal("nvarcharCreatedBy"))
                End If

                If (sqlReader.GetValue(sqlReader.GetOrdinal("datetimeCreated")).Equals(DBNull.Value)) Then
                    objICP.Creation_Date = ""
                Else
                    objICP.Creation_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("datetimeCreated")), GeneralManager.GetDateTimeReadOnlyFormatConfig)
                End If
                If (sqlReader.GetValue(sqlReader.GetOrdinal("nvarcharLastModifiedBy")).Equals(DBNull.Value)) Then
                    objICP.LastUpdated_By = ""
                Else
                    objICP.LastUpdated_By = sqlReader.GetString(sqlReader.GetOrdinal("nvarcharLastModifiedBy"))
                End If
                If (sqlReader.GetValue(sqlReader.GetOrdinal("nvarcharLastModifiedBy")).Equals(DBNull.Value)) Then
                    objICP.LastUpdated_ByName = ""
                Else
                    objICP.LastUpdated_ByName = sqlReader.GetString(sqlReader.GetOrdinal("nvarcharLastModifiedBy"))
                End If

                If (sqlReader.GetValue(sqlReader.GetOrdinal("datetimeLastModified")).Equals(DBNull.Value)) Then
                    objICP.LastUpdated_Date = ""
                Else
                    objICP.LastUpdated_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("datetimeLastModified")), GeneralManager.GetDateTimeReadOnlyFormatConfig)
                End If
                If rStrSourceTableType = GeneralManager.GetTemporaryTable Then
                    If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Effective_Date")).Equals(DBNull.Value)) Then
                        objICP.Effective_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
                        objICP.Effective_Time = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetTimeEntryFormatConfig)
                    End If
                End If

                If (sqlReader.GetValue(sqlReader.GetOrdinal("bitApprovalGroupingAccess")).Equals(DBNull.Value)) Then
                    objICP.ApprovalGroupingAccess = False
                Else
                    objICP.ApprovalGroupingAccess = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitApprovalGroupingAccess"))
                End If


                lstICP.Add(objICP)
            End While
            sqlReader.Close()

            If rStrSourceTableType = GeneralManager.GetTemporaryTable() Then
                'Dim objApproval As Approval
                For i = 0 To lstICP.Count - 1
                    objICP = lstICP(i)
                    'objApproval = ApprovalManager.GetApprovalStatus(rStrSystemCode, objICP.User_ID, rObjMessage)
                    'objICP.Approval_Status = objApproval.Status
                    'objICP.Approval_Status_Desc = objApproval.Status_Desc
                    'objICP.Approver1_Remark = ""
                    'If objApproval.Approver1_Remark <> "" Then
                    '  objICP.Approver1_Remark = objICP.Approver1_Remark & objApproval.Approver1_ByName & ": " & objApproval.Approver1_Remark & "<br />"
                    'End If
                    'If objApproval.Approver2_Remark <> "" Then
                    '  objICP.Approver1_Remark = objICP.Approver1_Remark & objApproval.Approver2_ByName & ": " & objApproval.Approver2_Remark & "<br />"
                    'End If
                    objICP.Source_Table_Type = GeneralManager.GetTemporaryTable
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

        Return lstICP

    End Function

    Public Shared Function GetUserList(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByRef rObjMessage As MessageObject) As DataSet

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
            strSQL = strSQL & "SELECT nvarcharUserID as Code, nvarcharName as Description "
            strSQL = strSQL & "From   icp_tbUsers" & rStrSourceTableType & " as a "
            strSQL = strSQL & "where  a.bitInactive = 0 "
            strSQL = strSQL & "Order  by a.nvarcharName "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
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

    Public Shared Function GetUser(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject) As ICP 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. This section bind servers records.                                            ---
        '-----------------------------------------------------------------------------------------

        Dim objICP As ICP = New ICP()
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim bolBitReport2 As Boolean = StandardUserDB.CheckOptionalColumnExists(rStrSystemCode, "icp_tbUsers" & rStrSourceTableType, "bitReport2", rObjMessage)
        Dim bolBitApprovalAccess As Boolean = StandardUserDB.CheckOptionalColumnExists(rStrSystemCode, "icp_tbUsers" & rStrSourceTableType, "bitApprovalAccess", rObjMessage)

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
            strSQL = strSQL & "From   icp_tbUsers" & rStrSourceTableType & " "
            strSQL = strSQL & "Where  (nvarcharUserID = @user_id) "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@user_id", rStrUserID)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objICP = New ICP()
                objICP.System_Code = rStrSystemCode
                objICP.System_Description = objSystemAccess.System_Description
                objICP.System_CompanyName = objSystemAccess.System_CompanyName
                objICP.User_ID = sqlReader.GetString(sqlReader.GetOrdinal("nvarcharUserID"))
                objICP.User_ID_Original = sqlReader.GetString(sqlReader.GetOrdinal("nvarcharUserID"))
                objICP.Password = sqlReader.GetString(sqlReader.GetOrdinal("nvarcharPassword")).Trim
                objICP.User_Name = sqlReader.GetString(sqlReader.GetOrdinal("nvarcharName"))
                objICP.Email = sqlReader.GetString(sqlReader.GetOrdinal("nvarcharEmail"))
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Emp_ID")).Equals(DBNull.Value)) Then
                    objICP.Employee_ID = sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID"))
                End If
                If (sqlReader.GetValue(sqlReader.GetOrdinal("datetimeLastLogin")).Equals(DBNull.Value)) Then
                    objICP.Last_Login_Date = ""
                Else
                    objICP.Last_Login_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("datetimeLastLogin")), GeneralManager.GetDateTimeFullFormatConfig)
                End If

                objICP.Import_Update = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitImportPrint"))
                objICP.Batch_Printing = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitBatchPrinting"))
                objICP.Report = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitReport"))
                objICP.Claim_Survey_By = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitClaimSurveyBy"))
                objICP.Brokers = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitBrokers"))
                objICP.Sellers = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitSellers"))
                If (sqlReader.GetValue(sqlReader.GetOrdinal("bitApprovalGroupingAccess")).Equals(DBNull.Value)) Then
                    objICP.ApprovalGroupingAccess = False
                Else
                    objICP.ApprovalGroupingAccess = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitApprovalGroupingAccess"))
                End If

                objICP.Insurance_Clauses = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitInsuranceClauses"))
                objICP.Reverse_Printing = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitReversePrinting"))
                objICP.System_Setup = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitSystemSetup"))
                objICP.Limited = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitLimited"))
                objICP.Inactive = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitInactive"))
                If bolBitReport2 Then
                    If (sqlReader.GetValue(sqlReader.GetOrdinal("bitReport2")).Equals(DBNull.Value)) Then
                        objICP.Report2 = False
                    Else
                        objICP.Report2 = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitReport2"))
                    End If
                End If

                If bolBitApprovalAccess Then
                    If (sqlReader.GetValue(sqlReader.GetOrdinal("bitApprovalAccess")).Equals(DBNull.Value)) Then
                        objICP.Approval_Access = False
                    Else
                        objICP.Approval_Access = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitApprovalAccess"))
                    End If
                End If
                If (sqlReader.GetValue(sqlReader.GetOrdinal("nvarcharCreatedBy")).Equals(DBNull.Value)) Then
                    objICP.Created_By = ""
                Else
                    objICP.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("nvarcharCreatedBy"))
                End If
                If (sqlReader.GetValue(sqlReader.GetOrdinal("nvarcharCreatedBy")).Equals(DBNull.Value)) Then
                    objICP.Created_ByName = ""
                Else
                    objICP.Created_ByName = sqlReader.GetString(sqlReader.GetOrdinal("nvarcharCreatedBy"))
                End If
                If (sqlReader.GetValue(sqlReader.GetOrdinal("datetimeCreated")).Equals(DBNull.Value)) Then
                    objICP.Creation_Date = ""
                Else
                    objICP.Creation_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("datetimeCreated")), GeneralManager.GetDateTimeFullFormatConfig)
                End If
                If (sqlReader.GetValue(sqlReader.GetOrdinal("nvarcharLastModifiedBy")).Equals(DBNull.Value)) Then
                    objICP.LastUpdated_By = ""
                Else
                    objICP.LastUpdated_By = sqlReader.GetString(sqlReader.GetOrdinal("nvarcharLastModifiedBy"))
                End If
                If (sqlReader.GetValue(sqlReader.GetOrdinal("nvarcharLastModifiedBy")).Equals(DBNull.Value)) Then
                    objICP.LastUpdated_ByName = ""
                Else
                    objICP.LastUpdated_ByName = sqlReader.GetString(sqlReader.GetOrdinal("nvarcharLastModifiedBy"))
                End If
                If (sqlReader.GetValue(sqlReader.GetOrdinal("datetimeLastModified")).Equals(DBNull.Value)) Then
                    objICP.LastUpdated_Date = ""
                Else
                    objICP.LastUpdated_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("datetimeLastModified")), GeneralManager.GetDateTimeFullFormatConfig)
                End If
                If rStrSourceTableType = GeneralManager.GetTemporaryTable Then
                    If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Effective_Date")).Equals(DBNull.Value)) Then
                        objICP.Effective_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
                        objICP.Effective_Time = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetTimeEntryFormatConfig)
                    End If
                End If
            End While
            sqlReader.Close()

            ApprovalManager.FillApprovalStatus(objICP, rStrSourceTableType, rObjMessage)

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingUser"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return objICP

    End Function

    Public Shared Sub InsertUpdateUser(ByVal rObjICP As ICP, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section inserts/updates server record.                                  ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        Dim bolBitReport2 As Boolean = StandardUserDB.CheckOptionalColumnExists(rObjICP.System_Code, "icp_tbUsers" & rObjICP.Source_Table_Type, "bitReport2", rObjMessage)
        Dim bolBitApprovalAccess As Boolean = StandardUserDB.CheckOptionalColumnExists(rObjICP.System_Code, "icp_tbUsers" & rObjICP.Source_Table_Type, "bitApprovalAccess", rObjMessage)
        Dim bolbitApprovalGroupingAccess As Boolean = StandardUserDB.CheckOptionalColumnExists(rObjICP.System_Code, "icp_tbUsers" & rObjICP.Source_Table_Type, "bitApprovalGroupingAccess", rObjMessage)

        Dim objSystemAccess As SystemAccess
        objSystemAccess = SystemAccessManager.GetServer(rObjICP.System_Code, rObjMessage)

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
        conSQL.Open()
        Dim trnSQL = conSQL.BeginTransaction()

        Try
            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL
            sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
            sqlCmd.Transaction = trnSQL

            '--- Insert / Update

            If (rObjICP.Action = "INSERT") Then 'INSERT
                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Insert Into icp_tbUsers" & rObjICP.Source_Table_Type & " ( "
                strSQL = strSQL & "  nvarcharUserID, "
                strSQL = strSQL & "  nvarcharPassword, "
                strSQL = strSQL & "  nvarcharName, "
                strSQL = strSQL & "  nvarcharEmail, "
                strSQL = strSQL & "  Emp_ID, "
                strSQL = strSQL & "  datetimeLastLogin, "
                strSQL = strSQL & "  bitImportPrint, "
                strSQL = strSQL & "  bitBatchPrinting, "
                strSQL = strSQL & "  bitReport, "
                strSQL = strSQL & "  bitClaimSurveyBy, "
                strSQL = strSQL & "  bitBrokers, "
                strSQL = strSQL & "  bitSellers, "
                strSQL = strSQL & "  bitInsuranceClauses, "
                strSQL = strSQL & "  bitReversePrinting, "
                strSQL = strSQL & "  bitSystemSetup, "
                strSQL = strSQL & "  bitLimited, "
                strSQL = strSQL & "  bitInactive, "
                If bolBitReport2 Then
                    strSQL = strSQL & "  bitReport2, "
                End If
                If bolBitApprovalAccess Then
                    strSQL = strSQL & "  bitApprovalAccess, "
                End If
                If bolbitApprovalGroupingAccess Then
                    strSQL = strSQL & "  bitApprovalGroupingAccess, "
                End If
                If rObjICP.Source_Table_Type = GeneralManager.GetTemporaryTable Then
                    strSQL = strSQL & "   Effective_Date, "
                End If
                strSQL = strSQL & "  datetimeLastModified, "
                strSQL = strSQL & "  nvarcharLastModifiedBy, "
                strSQL = strSQL & "  datetimeCreated, "
                strSQL = strSQL & "  nvarcharCreatedBy) "
                strSQL = strSQL & "Values ( "
                strSQL = strSQL & "  @user_id, "
                strSQL = strSQL & "  @password, "
                strSQL = strSQL & "  @user_name, "
                strSQL = strSQL & "  @email, "
                strSQL = strSQL & "  @emp_id, "
                strSQL = strSQL & "  @last_login_date, "
                strSQL = strSQL & "  @import_print, "
                strSQL = strSQL & "  @batch_printing, "
                strSQL = strSQL & "  @report, "
                strSQL = strSQL & "  @claim_survey_by, "
                strSQL = strSQL & "  @brokers, "
                strSQL = strSQL & "  @sellers, "
                strSQL = strSQL & "  @insurance_clauses, "
                strSQL = strSQL & "  @reverse_printing, "
                strSQL = strSQL & "  @system_setup, "
                strSQL = strSQL & "  @limited, "
                strSQL = strSQL & "  @inactive, "
                If bolBitReport2 Then
                    strSQL = strSQL & "  @report2, "
                End If
                If bolBitApprovalAccess Then
                    strSQL = strSQL & "  @approval_access, "
                End If
                If bolbitApprovalGroupingAccess Then
                    strSQL = strSQL & "  @ApprovalGroupingAccess, "
                End If
                If rObjICP.Source_Table_Type = GeneralManager.GetTemporaryTable Then
                    strSQL = strSQL & "   @Effective_Date,"
                End If
                strSQL = strSQL & "  getdate(), "
                strSQL = strSQL & "  @lastmodified_by,"
                strSQL = strSQL & "  @creation_date, "
                strSQL = strSQL & "  @created_by "
                strSQL = strSQL & ") "
                '------------------------------------------------------------------------------------------------
            Else 'UPDATE
                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Update icp_tbUsers" & rObjICP.Source_Table_Type & " "
                strSQL = strSQL & "Set    nvarcharUserID          = @user_id, "
                'strSQL = strSQL & "       nvarcharPassword        = @password, "
                strSQL = strSQL & "       nvarcharName            = @user_name, "
                strSQL = strSQL & "       nvarcharEmail           = @email, "
                strSQL = strSQL & "       Emp_ID                  = @emp_id, "
                strSQL = strSQL & "       datetimeLastLogin       = @last_login_date, "
                strSQL = strSQL & "       bitImportPrint          = @import_print, "
                strSQL = strSQL & "       bitBatchPrinting        = @batch_printing, "
                strSQL = strSQL & "       bitReport               = @report, "
                strSQL = strSQL & "       bitClaimSurveyBy        = @claim_survey_by, "
                strSQL = strSQL & "       bitBrokers              = @brokers, "
                strSQL = strSQL & "       bitSellers              = @sellers, "
                strSQL = strSQL & "       bitInsuranceClauses     = @insurance_clauses, "
                strSQL = strSQL & "       bitReversePrinting      = @reverse_printing, "
                strSQL = strSQL & "       bitSystemSetup          = @system_setup, "
                strSQL = strSQL & "       bitLimited              = @limited, "
                strSQL = strSQL & "       bitInactive             = @inactive, "
                If bolBitReport2 Then
                    strSQL = strSQL & "       bitReport2              = @report2, "
                End If
                If bolBitApprovalAccess Then
                    strSQL = strSQL & "       bitApprovalAccess       = @approval_access, "
                End If
                If bolbitApprovalGroupingAccess Then
                    strSQL = strSQL & "       bitApprovalGroupingAccess       = @ApprovalGroupingAccess, "
                End If
                If rObjICP.Source_Table_Type = GeneralManager.GetTemporaryTable Then
                    strSQL = strSQL & "       Effective_Date  = @Effective_Date, "
                End If
                strSQL = strSQL & "       datetimeLastModified    = getdate(), "
                strSQL = strSQL & "       nvarcharLastModifiedBy  = @lastmodified_by "
                strSQL = strSQL & "Where  nvarcharUserID          = @user_id_original "
                '------------------------------------------------------------------------------------------------
            End If

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@user_id", rObjICP.User_ID)
            sqlCmd.Parameters.AddWithValue("@password", rObjICP.Password)
            sqlCmd.Parameters.AddWithValue("@user_name", rObjICP.User_Name)
            sqlCmd.Parameters.AddWithValue("@email", rObjICP.Email)
            sqlCmd.Parameters.AddWithValue("@emp_id", rObjICP.Employee_ID)
            sqlCmd.Parameters.AddWithValue("@last_login_date", rObjICP.Last_Login_Date)
            sqlCmd.Parameters.AddWithValue("@import_print", rObjICP.Import_Update)
            sqlCmd.Parameters.AddWithValue("@batch_printing", rObjICP.Batch_Printing)
            sqlCmd.Parameters.AddWithValue("@report", rObjICP.Report)
            sqlCmd.Parameters.AddWithValue("@claim_survey_by", rObjICP.Claim_Survey_By)
            sqlCmd.Parameters.AddWithValue("@brokers", rObjICP.Brokers)
            sqlCmd.Parameters.AddWithValue("@sellers", rObjICP.Sellers)
            sqlCmd.Parameters.AddWithValue("@insurance_clauses", rObjICP.Insurance_Clauses)
            sqlCmd.Parameters.AddWithValue("@reverse_printing", rObjICP.Reverse_Printing)
            sqlCmd.Parameters.AddWithValue("@system_setup", rObjICP.System_Setup)
            sqlCmd.Parameters.AddWithValue("@limited", rObjICP.Limited)
            sqlCmd.Parameters.AddWithValue("@inactive", rObjICP.Inactive)
            sqlCmd.Parameters.AddWithValue("@report2", rObjICP.Report2)
            sqlCmd.Parameters.AddWithValue("@approval_access", rObjICP.Approval_Access)
            sqlCmd.Parameters.AddWithValue("@ApprovalGroupingAccess", rObjICP.ApprovalGroupingAccess)
            sqlCmd.Parameters.AddWithValue("@lastmodified_by", rObjICP.LastUpdated_By)
            sqlCmd.Parameters.AddWithValue("@created_by", rObjICP.Created_By)
            sqlCmd.Parameters.AddWithValue("@user_id_original", rObjICP.User_ID_Original)
            sqlCmd.Parameters.AddWithValue("@creation_date", rObjICP.Creation_Date)
            sqlCmd.Parameters.AddWithValue("@Effective_Date", IIf(rObjICP.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjICP.Effective_Date & " " & rObjICP.Effective_Time))

            sqlCmd.ExecuteNonQuery()

            trnSQL.Commit()

            BaseUserManager.InsertUpdateApplicationUser(rObjICP)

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

    Public Shared Sub UpdateEffectiveDate(ByVal rObjICP As BaseUser, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section inserts/updates server record.                                  ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        Dim objSystemAccess As SystemAccess
        Dim strConnString As String = rStrConnString
        If String.IsNullOrEmpty(strConnString) Then strConnString = GeneralManager.GetConnectionString

        objSystemAccess = SystemAccessManager.GetServer(rObjICP.System_Code, strConnString, rObjMessage)

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
        conSQL.Open()
        Dim trnSQL = conSQL.BeginTransaction()

        Try
            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL
            sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
            sqlCmd.Transaction = trnSQL
            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Update icp_tbUsers" & rObjICP.Source_Table_Type & " "
            strSQL = strSQL & "Set     "
            If rObjICP.Source_Table_Type = GeneralManager.GetTemporaryTable Then
                strSQL = strSQL & "       Effective_Date  = @Effective_Date "
            End If
            strSQL = strSQL & "Where  Emp_ID                  = @emp_id "
            '------------------------------------------------------------------------------------------------ 

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@emp_id", rObjICP.Employee_ID)
            sqlCmd.Parameters.AddWithValue("@Effective_Date", IIf(rObjICP.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjICP.Effective_Date & " " & rObjICP.Effective_Time))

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

    Public Shared Sub UpdateUserPassword(ByVal rObjICP As ICP, ByRef rObjMessage As MessageObject, ByVal rBlnSendEmail As Boolean)

        '-----------------------------------------------------------------------------------------
        '---  1. This section inserts/updates server record.                                  ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        Dim objSystemAccess As SystemAccess
        objSystemAccess = SystemAccessManager.GetServer(rObjICP.System_Code, rObjMessage)

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
        conSQL.Open()
        Dim trnSQL = conSQL.BeginTransaction()

        Try
            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL
            sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
            sqlCmd.Transaction = trnSQL

            '--- Insert / Update

            If rBlnSendEmail = False Then
                strSQL = ""
                strSQL = strSQL & "Update icp_tbUsers "
                strSQL = strSQL & "Set    nvarcharPassword        = @password "
                strSQL = strSQL & "Where  nvarcharUserID          = @user_id_original "
            Else
                strSQL = ""
                strSQL = strSQL & "Update icp_tbUsers "
                strSQL = strSQL & "Set    nvarcharPassword        = @password, "
                strSQL = strSQL & "       datetimeLastModified    = getdate(), "
                strSQL = strSQL & "       nvarcharLastModifiedBy  = @lastmodified_by "
                strSQL = strSQL & "Where  nvarcharUserID          = @user_id_original "
            End If

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@password", rObjICP.Password)
            sqlCmd.Parameters.AddWithValue("@lastmodified_by", rObjICP.LastUpdated_By)
            sqlCmd.Parameters.AddWithValue("@user_id_original", rObjICP.User_ID_Original)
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

    Public Shared Sub DeleteUser(ByVal rObjICP As ICP, ByVal rMassDisabled As Boolean, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section deletes user record.                                             ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        Dim bolBitReport2 As Boolean = StandardUserDB.CheckOptionalColumnExists(rObjICP.System_Code, "icp_tbUsers" & GeneralManager.GetTemporaryTable, "bitReport2", rObjMessage)
        Dim bolBitApprovalAccess As Boolean = StandardUserDB.CheckOptionalColumnExists(rObjICP.System_Code, "icp_tbUsers" & GeneralManager.GetTemporaryTable, "bitApprovalAccess", rObjMessage)
        Dim bolbitApprovalGroupingAccess As Boolean = StandardUserDB.CheckOptionalColumnExists(rObjICP.System_Code, "icp_tbUsers" & rObjICP.Source_Table_Type, "bitApprovalGroupingAccess", rObjMessage)


        Dim objSystemAccess As SystemAccess
        objSystemAccess = SystemAccessManager.GetServer(rObjICP.System_Code, rObjMessage)

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
        conSQL.Open()
        Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL
            sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
            sqlCmd.Transaction = trnSQL

            If rObjICP.Source_Table_Type = GeneralManager.GetTemporaryTable Then
                '------------------------------------------------------------------------------------------------
                '--- Delete from temporary table
                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Delete icp_tbusers" & rObjICP.Source_Table_Type & " "
                strSQL = strSQL & "Where  nvarcharUserID      = @user_id "
                '------------------------------------------------------------------------------------------------
                sqlCmd.CommandText = strSQL
                sqlCmd.Parameters.Clear()
                sqlCmd.Parameters.AddWithValue("@user_id", rObjICP.User_ID)
                sqlCmd.ExecuteNonQuery()

            Else
                '------------------------------------------------------------------------------------------------
                '--- delete from Actual Table (Insert to Temp Table with inactive status)
                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = "if exists(select top 1 1 from icp_tbUsers" & GeneralManager.GetTemporaryTable & " where nvarcharUserID = @user_id) "
                strSQL = strSQL & "Delete from icp_tbUsers" & GeneralManager.GetTemporaryTable & " where nvarcharUserID = @user_id "
                strSQL = strSQL & "Insert Into icp_tbUsers" & GeneralManager.GetTemporaryTable & " ( "
                strSQL = strSQL & "  nvarcharUserID, "
                strSQL = strSQL & "  nvarcharPassword, "
                strSQL = strSQL & "  nvarcharName, "
                strSQL = strSQL & "  nvarcharEmail, "
                strSQL = strSQL & "  Emp_ID, "
                strSQL = strSQL & "  datetimeLastLogin, "
                strSQL = strSQL & "  bitImportPrint, "
                strSQL = strSQL & "  bitBatchPrinting, "
                strSQL = strSQL & "  bitReport, "
                strSQL = strSQL & "  bitClaimSurveyBy, "
                strSQL = strSQL & "  bitBrokers, "
                strSQL = strSQL & "  bitSellers, "
                strSQL = strSQL & "  bitInsuranceClauses, "
                strSQL = strSQL & "  bitReversePrinting, "
                strSQL = strSQL & "  bitSystemSetup, "
                strSQL = strSQL & "  bitLimited, "
                strSQL = strSQL & "  bitInactive, "
                If bolBitReport2 Then
                    strSQL = strSQL & "  bitReport2, "
                End If
                If bolBitApprovalAccess Then
                    strSQL = strSQL & "  bitApprovalAccess, "
                End If
                If bolbitApprovalGroupingAccess Then
                    strSQL = strSQL & "  bitApprovalGroupingAccess, "
                End If
                'If rObjICP.Source_Table_Type = GeneralManager.GetTemporaryTable Then
                strSQL = strSQL & "   Effective_Date, "
                'End If       strSQL = strSQL & "  datetimeLastModified, "
                strSQL = strSQL & "  nvarcharLastModifiedBy, "
                strSQL = strSQL & "  datetimeCreated, "
                strSQL = strSQL & "  nvarcharCreatedBy) "
                strSQL = strSQL & "Values ( "
                strSQL = strSQL & "  @user_id, "
                strSQL = strSQL & "  @password, "
                strSQL = strSQL & "  @user_name, "
                strSQL = strSQL & "  @email, "
                strSQL = strSQL & "  @emp_id, "
                strSQL = strSQL & "  @last_login_date, "
                strSQL = strSQL & "  @import_print, "
                strSQL = strSQL & "  @batch_printing, "
                strSQL = strSQL & "  @report, "
                strSQL = strSQL & "  @claim_survey_by, "
                strSQL = strSQL & "  @brokers, "
                strSQL = strSQL & "  @sellers, "
                strSQL = strSQL & "  @insurance_clauses, "
                strSQL = strSQL & "  @reverse_printing, "
                strSQL = strSQL & "  @system_setup, "
                strSQL = strSQL & "  @limited, "
                strSQL = strSQL & "  @inactive, "
                If bolBitReport2 Then
                    strSQL = strSQL & "  @report2, "
                End If
                If bolBitApprovalAccess Then
                    strSQL = strSQL & "  @approval_access, "
                End If
                If bolbitApprovalGroupingAccess Then
                    strSQL = strSQL & "  @ApprovalGroupingAccess, "
                End If
                'If rObjICP.Source_Table_Type = GeneralManager.GetTemporaryTable Then
                strSQL = strSQL & "   @Effective_Date,"
                'End If       strSQL = strSQL & "  getdate(), "
                strSQL = strSQL & "  @lastmodified_by,"
                strSQL = strSQL & "  @creation_date, "
                strSQL = strSQL & "  @created_by "
                strSQL = strSQL & ") "
                '------------------------------------------------------------------------------------------------
                sqlCmd.CommandText = strSQL
                sqlCmd.Parameters.Clear()
                sqlCmd.Parameters.AddWithValue("@user_id", rObjICP.User_ID)
                sqlCmd.Parameters.AddWithValue("@password", rObjICP.Password)
                sqlCmd.Parameters.AddWithValue("@user_name", rObjICP.User_Name)
                sqlCmd.Parameters.AddWithValue("@email", rObjICP.Email)
                sqlCmd.Parameters.AddWithValue("@emp_id", rObjICP.Employee_ID)
                sqlCmd.Parameters.AddWithValue("@last_login_date", rObjICP.Last_Login_Date)
                sqlCmd.Parameters.AddWithValue("@import_print", rObjICP.Import_Update)
                sqlCmd.Parameters.AddWithValue("@batch_printing", rObjICP.Batch_Printing)
                sqlCmd.Parameters.AddWithValue("@report", rObjICP.Report)
                sqlCmd.Parameters.AddWithValue("@claim_survey_by", rObjICP.Claim_Survey_By)
                sqlCmd.Parameters.AddWithValue("@brokers", rObjICP.Brokers)
                sqlCmd.Parameters.AddWithValue("@sellers", rObjICP.Sellers)
                sqlCmd.Parameters.AddWithValue("@insurance_clauses", rObjICP.Insurance_Clauses)
                sqlCmd.Parameters.AddWithValue("@reverse_printing", rObjICP.Reverse_Printing)
                sqlCmd.Parameters.AddWithValue("@system_setup", rObjICP.System_Setup)
                sqlCmd.Parameters.AddWithValue("@limited", rObjICP.Limited)
                sqlCmd.Parameters.AddWithValue("@inactive", True)
                sqlCmd.Parameters.AddWithValue("@report2", rObjICP.Report2)
                sqlCmd.Parameters.AddWithValue("@approval_access", rObjICP.Approval_Access)
                sqlCmd.Parameters.AddWithValue("@ApprovalGroupingAccess", rObjICP.ApprovalGroupingAccess)
                sqlCmd.Parameters.AddWithValue("@lastmodified_by", rObjICP.LastUpdated_By)
                sqlCmd.Parameters.AddWithValue("@created_by", rObjICP.Created_By)
                sqlCmd.Parameters.AddWithValue("@user_id_original", rObjICP.User_ID_Original)
                sqlCmd.Parameters.AddWithValue("@creation_date", rObjICP.Creation_Date)
                sqlCmd.Parameters.AddWithValue("@Effective_Date", IIf(rObjICP.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjICP.Effective_Date & " " & rObjICP.Effective_Time))
                sqlCmd.ExecuteNonQuery()


            End If
            trnSQL.Commit()


            If rObjICP.Source_Table_Type <> GeneralManager.GetTemporaryTable Then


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

    Public Shared Sub ReactivateUser(ByVal rObjICP As ICP, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section deletes user record.                                             ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        Dim objSystemAccess As SystemAccess
        objSystemAccess = SystemAccessManager.GetServer(rObjICP.System_Code, rObjMessage)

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
            strSQL = strSQL & "Update icp_tbusers "
            strSQL = strSQL & "set    bitInactive             = 0, "
            strSQL = strSQL & "       datetimeLastModified    = getdate(), "
            strSQL = strSQL & "       nvarcharLastModifiedBy  = @lastmodified_by "
            strSQL = strSQL & "Where  nvarcharUserID          = @user_id "
            '------------------------------------------------------------------------------------------------
            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@user_id", rObjICP.User_ID)
            sqlCmd.Parameters.AddWithValue("@lastmodified_by", rObjICP.LastUpdated_By)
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
            strSQL = strSQL & "Select nvarcharName + '(' + Emp_ID + ')' as Description, nvarcharUserID as Code "
            strSQL = strSQL & "From   icp_tbUsers as a "
            strSQL = strSQL & strEmployeeChecking & " "
            strSQL = strSQL & "Order  By " & ICPDB.GetUserTableSortBy("") & " "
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

End Class
