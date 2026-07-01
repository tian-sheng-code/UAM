Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic

Public Class RMIDB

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
        Return "a.DisplayName"
      Case "user_name desc"
        Return "a.DisplayName DESC"
      Case "email"
        Return "a.EmailAddress"
      Case "email desc"
        Return "a.EmailAddress DESC"
      Case "status"
        Return "a.Status"
      Case "status desc"
        Return "a.Status DESC"
      Case "department"
        Return "a.Department"
      Case "department desc"
        Return "a.Department DESC"
      Case Else
        Return "a.DisplayName"
    End Select

  End Function

#End Region

#Region "Public Functions"

    Public Shared Function GetUsers(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByVal rStrUserName As String, ByVal rStrEmail As String, ByVal rStrDepartment As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String, Optional objSystemAccess As SystemAccess = Nothing) As List(Of RMI) 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. This section bind servers records.                                            ---
        '-----------------------------------------------------------------------------------------

        Dim objRMI As RMI
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim lstRMI As List(Of RMI) = New List(Of RMI)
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
            strSQL = strSQL & "From   UserAccount" & rStrSourceTableType & " as a "
            strSQL = strSQL & "Where  (a.UserID = @user_id or @user_id is null) and "
            strSQL = strSQL & "       (a.DisplayName like @user_name or @user_name is null) and "
            strSQL = strSQL & "       (a.EmailAddress like @email or @email is null ) and "
            strSQL = strSQL & "       (a.Department like @department or @department is null) and "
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
            strSQL = strSQL & "       (a.Status = @status or @status is null) "
            strSQL = strSQL & "Order  By " & RMIDB.GetUserTableSortBy(rStrSort) & " "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@user_id", IIf(rStrUserID = "", DBNull.Value, rStrUserID))
            sqlCmd.Parameters.AddWithValue("@user_name", IIf(rStrUserName = "", DBNull.Value, "%" & rStrUserName & "%"))
            sqlCmd.Parameters.AddWithValue("@email", IIf(rStrEmail = "", DBNull.Value, "%" & rStrEmail & "%"))
            sqlCmd.Parameters.AddWithValue("@department", IIf(rStrDepartment = "", DBNull.Value, "%" & rStrDepartment & "%"))
            sqlCmd.Parameters.AddWithValue("@status", IIf(rStrStatus = "", DBNull.Value, rStrStatus))
            If lstEmployeeMaster.Count > 0 And GeneralManager.GetFilterData = 1 Then
                For i = 0 To lstEmployeeMaster.Count - 1
                    sqlCmd.Parameters.AddWithValue("@emp_id" & i.ToString, lstEmployeeMaster(i).Employee_ID)
                Next
            End If
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objRMI = New RMI()
                objRMI.System_Code = rStrSystemCode
                objRMI.System_Description = objSystemAccess.System_Description
                objRMI.System_CompanyName = objSystemAccess.System_CompanyName
                objRMI.User_ID = sqlReader.GetString(sqlReader.GetOrdinal("UserID"))
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("DisplayName")).Equals(DBNull.Value)) Then
                    objRMI.User_Name = sqlReader.GetString(sqlReader.GetOrdinal("DisplayName"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Department")).Equals(DBNull.Value)) Then
                    objRMI.Department = sqlReader.GetString(sqlReader.GetOrdinal("Department"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("EmailAddress")).Equals(DBNull.Value)) Then
                    objRMI.Email = sqlReader.GetString(sqlReader.GetOrdinal("EmailAddress"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Emp_ID")).Equals(DBNull.Value)) Then
                    objRMI.Employee_ID = sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Status")).Equals(DBNull.Value)) Then
                    objRMI.Status_User = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("UserAccount")).Equals(DBNull.Value)) Then
                    objRMI.User_Account = sqlReader.GetInt32(sqlReader.GetOrdinal("UserAccount"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ShortWeightClaim_ClaimBill_Edit")).Equals(DBNull.Value)) Then
                    objRMI.Claim_Bill_Edit = sqlReader.GetInt32(sqlReader.GetOrdinal("ShortWeightClaim_ClaimBill_Edit"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ShortWeightClaim_ClaimBill_Verify")).Equals(DBNull.Value)) Then
                    objRMI.Claim_Bill_Verify = sqlReader.GetInt32(sqlReader.GetOrdinal("ShortWeightClaim_ClaimBill_Verify"))
                End If
                If rStrSourceTableType = GeneralManager.GetTemporaryTable Then
                    If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Effective_Date")).Equals(DBNull.Value)) Then
                        objRMI.Effective_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
                        objRMI.Effective_Time = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetTimeEntryFormatConfig)
                    End If
                End If
                lstRMI.Add(objRMI)
            End While
            sqlReader.Close()
            Dim objMaster As Master
            For i = 0 To lstRMI.Count - 1
                objRMI = lstRMI(i)
                objMaster = MasterManager.GetSYS_UserHeadStatus(objRMI.Status_User, rObjMessage)
                objRMI.Status_User_Desc = objMaster.Description
            Next
            If rStrSourceTableType = GeneralManager.GetTemporaryTable() Then
                'Dim objApproval As Approval
                For i = 0 To lstRMI.Count - 1
                    objRMI = lstRMI(i)
                    'objApproval = ApprovalManager.GetApprovalStatus(rStrSystemCode, objRMI.User_ID, rObjMessage)
                    'objRMI.Approval_Status = objApproval.Status
                    'objRMI.Approval_Status_Desc = objApproval.Status_Desc
                    'objRMI.Approver1_Remark = ""
                    'If objApproval.Approver1_Remark <> "" Then
                    '  objRMI.Approver1_Remark = objRMI.Approver1_Remark & objApproval.Approver1_ByName & ": " & objApproval.Approver1_Remark & "<br />"
                    'End If
                    'If objApproval.Approver2_Remark <> "" Then
                    '  objRMI.Approver1_Remark = objRMI.Approver1_Remark & objApproval.Approver2_ByName & ": " & objApproval.Approver2_Remark & "<br />"
                    'End If
                    objRMI.Source_Table_Type = GeneralManager.GetTemporaryTable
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

        Return lstRMI

    End Function

    Public Shared Function GetUser(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject) As RMI 'ok

    '-----------------------------------------------------------------------------------------
    '---  1. This section bind servers records.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim objRMI As RMI = New RMI()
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
      strSQL = strSQL & "SELECT * "
      strSQL = strSQL & "From   UserAccount" & rStrSourceTableType & " as a "
      strSQL = strSQL & "Where  (a.UserID = @user_id) "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@user_id", rStrUserID)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objRMI = New RMI()
        objRMI.System_Code = rStrSystemCode
        objRMI.System_Description = objSystemAccess.System_Description
        objRMI.System_CompanyName = objSystemAccess.System_CompanyName
        objRMI.User_ID = sqlReader.GetString(sqlReader.GetOrdinal("UserID"))
        objRMI.Password = sqlReader.GetString(sqlReader.GetOrdinal("Password")).Trim
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("DisplayName")).Equals(DBNull.Value)) Then
          objRMI.User_Name = sqlReader.GetString(sqlReader.GetOrdinal("DisplayName"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Department")).Equals(DBNull.Value)) Then
          objRMI.Department = sqlReader.GetString(sqlReader.GetOrdinal("Department"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("EmailAddress")).Equals(DBNull.Value)) Then
          objRMI.Email = sqlReader.GetString(sqlReader.GetOrdinal("EmailAddress"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Emp_ID")).Equals(DBNull.Value)) Then
          objRMI.Employee_ID = sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Status")).Equals(DBNull.Value)) Then
          objRMI.Status_User = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("UserAccount")).Equals(DBNull.Value)) Then
          objRMI.User_Account = sqlReader.GetInt32(sqlReader.GetOrdinal("UserAccount"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ShortWeightClaim_ClaimBill_Edit")).Equals(DBNull.Value)) Then
          objRMI.Claim_Bill_Edit = sqlReader.GetInt32(sqlReader.GetOrdinal("ShortWeightClaim_ClaimBill_Edit"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ShortWeightClaim_ClaimBill_Verify")).Equals(DBNull.Value)) Then
          objRMI.Claim_Bill_Verify = sqlReader.GetInt32(sqlReader.GetOrdinal("ShortWeightClaim_ClaimBill_Verify"))
        End If
        If rStrSourceTableType = GeneralManager.GetTemporaryTable Then
          If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Effective_Date")).Equals(DBNull.Value)) Then
            objRMI.Effective_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
            objRMI.Effective_Time = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetTimeEntryFormatConfig)
          End If
        End If
      End While
      sqlReader.Close()

      ApprovalManager.FillApprovalStatus(objRMI, rStrSourceTableType, rObjMessage)

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingUser"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return objRMI

  End Function

  Public Shared Sub InsertUpdateUser(ByVal rObjRMI As RMI, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section inserts/updates server record.                                  ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rObjRMI.System_Code, rObjMessage)
    rObjRMI.System_Description = objSystemAccess.System_Description
    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction()

    Try
      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL

      '--- Insert / Update

      If (rObjRMI.Action = "INSERT") Then 'INSERT
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "Insert Into UserAccount" & rObjRMI.Source_Table_Type & " ( "
        strSQL = strSQL & "  UserID, "
        strSQL = strSQL & "  Password, "
        strSQL = strSQL & "  Department, "
        strSQL = strSQL & "  UserAccount, "
        strSQL = strSQL & "  ShortWeightClaim_ClaimBill_Edit, "
        strSQL = strSQL & "  ShortWeightClaim_ClaimBill_Verify, "
        strSQL = strSQL & "  EmailAddress, "
        strSQL = strSQL & "  Emp_ID, "
        strSQL = strSQL & "  DisplayName, "
        If rObjRMI.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          strSQL = strSQL & "   Effective_Date, "
        End If
        strSQL = strSQL & "  Status) "
        strSQL = strSQL & "Values ( "
        strSQL = strSQL & "  @user_id, "
        strSQL = strSQL & "  @password, "
        strSQL = strSQL & "  @department, "
        strSQL = strSQL & "  @user_account, "
        strSQL = strSQL & "  @claim_bill_edit, "
        strSQL = strSQL & "  @claim_bill_verify, "
        strSQL = strSQL & "  @email_address, "
        strSQL = strSQL & "  @emp_id, "
        strSQL = strSQL & "  @display_name, "
        If rObjRMI.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          strSQL = strSQL & "   @Effective_Date,"
        End If
        strSQL = strSQL & "  @status "
        strSQL = strSQL & ") "
        '------------------------------------------------------------------------------------------------
      Else 'UPDATE
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "Update UserAccount" & rObjRMI.Source_Table_Type & " "
        strSQL = strSQL & "Set      UserID                            = @user_id, "
        'strSQL = strSQL & "         Password                          = @password, "
        strSQL = strSQL & "         Department                        = @department, "
        strSQL = strSQL & "         UserAccount                       = @user_account, "
        strSQL = strSQL & "         ShortWeightClaim_ClaimBill_Edit   = @claim_bill_edit, "
        strSQL = strSQL & "         ShortWeightClaim_ClaimBill_Verify = @claim_bill_verify, "
        strSQL = strSQL & "         EmailAddress                      = @email_address, "
        strSQL = strSQL & "         Emp_ID                            = @emp_id, "
        strSQL = strSQL & "         DisplayName                       = @display_name, "
        If rObjRMI.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          strSQL = strSQL & "       Effective_Date  = @Effective_Date, "
        End If
        strSQL = strSQL & "         Status                            = @status "
        strSQL = strSQL & "Where  UserID                              = @user_id "
        '------------------------------------------------------------------------------------------------
      End If

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@user_id", rObjRMI.User_ID)
      sqlCmd.Parameters.AddWithValue("@password", rObjRMI.Password)
      sqlCmd.Parameters.AddWithValue("@department", rObjRMI.Department)

      sqlCmd.Parameters.AddWithValue("@user_account", rObjRMI.User_Account)
      sqlCmd.Parameters.AddWithValue("@claim_bill_edit", rObjRMI.Claim_Bill_Edit)
      sqlCmd.Parameters.AddWithValue("@claim_bill_verify", rObjRMI.Claim_Bill_Verify)

      sqlCmd.Parameters.AddWithValue("@email_address", rObjRMI.Email)
      sqlCmd.Parameters.AddWithValue("@emp_id", rObjRMI.Employee_ID)
      sqlCmd.Parameters.AddWithValue("@display_name", rObjRMI.User_Name)
      sqlCmd.Parameters.AddWithValue("@status", rObjRMI.Status_User)
      sqlCmd.Parameters.AddWithValue("@Effective_Date", IIf(rObjRMI.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjRMI.Effective_Date & " " & rObjRMI.Effective_Time))

      sqlCmd.ExecuteNonQuery()

      trnSQL.Commit()

      BaseUserManager.InsertUpdateApplicationUser(rObjRMI)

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


  Public Shared Sub UpdateEffectiveDate(ByVal rObjRMI As BaseUser, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section inserts/updates server record.                                  ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    Dim objSystemAccess As SystemAccess

    Dim strConnString As String = rStrConnString
    If String.IsNullOrEmpty(strConnString) Then strConnString = GeneralManager.GetConnectionString

    objSystemAccess = SystemAccessManager.GetServer(rObjRMI.System_Code, strConnString, rObjMessage)
    rObjRMI.System_Description = objSystemAccess.System_Description
    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction()

    Try
      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL

      '--- Insert / Update


      strSQL = ""
      strSQL = strSQL & "Update UserAccount" & rObjRMI.Source_Table_Type & " "
      strSQL = strSQL & "Set        "
      If rObjRMI.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        strSQL = strSQL & "       Effective_Date  = @Effective_Date  "
      End If
      strSQL = strSQL & "Where  emp_id  = @emp_id "
      '------------------------------------------------------------------------------------------------


      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@emp_id", rObjRMI.Employee_ID)
      sqlCmd.Parameters.AddWithValue("@Effective_Date", IIf(rObjRMI.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjRMI.Effective_Date & " " & rObjRMI.Effective_Time))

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

  Public Shared Sub UpdateUserPassword(ByVal rObjRMI As RMI, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section inserts/updates server record.                                  ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rObjRMI.System_Code, rObjMessage)

    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction()

    Try
      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL

      '--- Insert / Update


      strSQL = ""
      strSQL = strSQL & "Update UserAccount "
      strSQL = strSQL & "Set    Password       = @password "
      strSQL = strSQL & "Where  UserID         = @user_id "


      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@password", rObjRMI.Password)
      sqlCmd.Parameters.AddWithValue("@user_id", rObjRMI.User_ID)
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

  Public Shared Sub DeleteUser(ByVal rObjRMI As RMI, ByVal rMassDisabled As Boolean, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section deletes user record.                                             ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rObjRMI.System_Code, rObjMessage)

    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL

      If rObjRMI.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        '------------------------------------------------------------------------------------------------
        '--- Delete from temporary table
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "Delete FROM UserAccount" & rObjRMI.Source_Table_Type & " "
        strSQL = strSQL & "Where  UserID      = @user_id "
        '------------------------------------------------------------------------------------------------
        sqlCmd.CommandText = strSQL
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.AddWithValue("@user_id", rObjRMI.User_ID)
        sqlCmd.ExecuteNonQuery()

      Else
        '------------------------------------------------------------------------------------------------
        '--- delete from Actual Table (Insert to Temp Table with inactive status)
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = "if exists(select top 1 1 from UserAccount" & GeneralManager.GetTemporaryTable & " where UserID = @User_ID) "
        strSQL = strSQL & "Delete from UserAccount" & GeneralManager.GetTemporaryTable & " where UserID = @User_ID "
        strSQL = strSQL & "Insert Into UserAccount" & GeneralManager.GetTemporaryTable & " ( "
        strSQL = strSQL & "  UserID, "
        strSQL = strSQL & "  Password, "
        strSQL = strSQL & "  Department, "
        strSQL = strSQL & "  Emp_ID, "
        strSQL = strSQL & "  UserAccount, "
        strSQL = strSQL & "  ShortWeightClaim_ClaimBill_Edit, "
        strSQL = strSQL & "  ShortWeightClaim_ClaimBill_Verify, "
        strSQL = strSQL & "  EmailAddress, "
        strSQL = strSQL & "  DisplayName, "
        'If rObjRMI.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        strSQL = strSQL & "   Effective_Date, "
        'End If
        strSQL = strSQL & "  Status) "
        strSQL = strSQL & "Values ( "
        strSQL = strSQL & "  @user_id, "
        strSQL = strSQL & "  @password, "
        strSQL = strSQL & "  @department, "
        strSQL = strSQL & "  @emp_id, "
        strSQL = strSQL & "  @user_account, "
        strSQL = strSQL & "  @claim_bill_edit, "
        strSQL = strSQL & "  @claim_bill_verify, "
        strSQL = strSQL & "  @email_address, "
        strSQL = strSQL & "  @display_name, "
        'If rObjRMI.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        strSQL = strSQL & "   @Effective_Date,"
        'End If
        strSQL = strSQL & "  @status "
        strSQL = strSQL & ") "
        '------------------------------------------------------------------------------------------------
        sqlCmd.CommandText = strSQL
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.AddWithValue("@user_id", rObjRMI.User_ID)
        sqlCmd.Parameters.AddWithValue("@password", rObjRMI.Password)
        sqlCmd.Parameters.AddWithValue("@department", rObjRMI.Department)
        sqlCmd.Parameters.AddWithValue("@emp_id", rObjRMI.Employee_ID)

        sqlCmd.Parameters.AddWithValue("@user_account", rObjRMI.User_Account)
        sqlCmd.Parameters.AddWithValue("@claim_bill_edit", rObjRMI.Claim_Bill_Edit)
        sqlCmd.Parameters.AddWithValue("@claim_bill_verify", rObjRMI.Claim_Bill_Verify)

        sqlCmd.Parameters.AddWithValue("@email_address", rObjRMI.Email)
        sqlCmd.Parameters.AddWithValue("@display_name", rObjRMI.User_Name)
        sqlCmd.Parameters.AddWithValue("@status", "I")

        sqlCmd.Parameters.AddWithValue("@Effective_Date", IIf(rObjRMI.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjRMI.Effective_Date & " " & rObjRMI.Effective_Time))
        sqlCmd.ExecuteNonQuery()

 
      End If

      trnSQL.Commit()

      If rObjRMI.Source_Table_Type <> GeneralManager.GetTemporaryTable Then
     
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

  Public Shared Sub UpdateUserStatus(ByVal rObjRMI As RMI, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section deletes user record.                                             ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rObjRMI.System_Code, rObjMessage)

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
      strSQL = strSQL & "Update UserAccount "
      strSQL = strSQL & "set    Status     = @status "
      strSQL = strSQL & "Where  UserID     = @user_id "
      '------------------------------------------------------------------------------------------------
      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@status", rObjRMI.Status_User)
      sqlCmd.Parameters.AddWithValue("@user_id", rObjRMI.User_ID)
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
      strSQL = strSQL & "Select DisplayName + '(' + Emp_ID + ')' as Description, UserID as Code "
      strSQL = strSQL & "From   UserAccount as a "
      strSQL = strSQL & strEmployeeChecking & " "
      strSQL = strSQL & "Order  By " & RMIDB.GetUserTableSortBy("") & " "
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

  Public Shared Function GetAccessType(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject) As DataSet

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master list information.                                   ---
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
      strSQL = strSQL & "Select * "
      strSQL = strSQL & "From   vwAccessType "
      '------------------------------------------------------------------------------------------------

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

#End Region
End Class
