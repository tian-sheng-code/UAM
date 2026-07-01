Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic

Public Class HDPDB

#Region "Private Functions"

  Private Shared Function GetUserTableSortBy(ByVal rStrSort As String) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section sets sorting setting for Server List.                             ---
    '-----------------------------------------------------------------------------------------

    Select Case LCase(rStrSort)
      Case "user_login"
        Return "c.ncharLoginName"
      Case "user_login desc"
        Return "c.ncharLoginName DESC"
      Case "user_name"
        Return "a.ncharRequesterName"
      Case "user_name desc"
        Return "a.ncharRequesterName DESC"
      Case "email"
        Return "a.ncharRequesterEmail"
      Case "email desc"
        Return "a.ncharRequesterEmail DESC"
      Case "employee_id"
        Return "b.ncharEmployeeID"
      Case "employee_id desc"
        Return "b.ncharEmployeeID DESC"
      Case "department_desc"
        Return "d.ncharDepartmentName"
      Case "department_desc desc"
        Return "d.ncharDepartmentName DESC"
      Case "contact_no"
        Return "a.intContactNo"
      Case "contact_no desc"
        Return "a.intContactNo DESC"
      Case "status_user"
        Return "a.bitStatus"
      Case "status_user desc"
        Return "a.bitStatus DESC"
      Case "job_title"
        Return "a.ncharJobTitle"
      Case "job_title desc"
        Return "a.ncharJobTitle DESC"
      Case "location_desc"
        Return "g.ncharLocationName"
      Case "location_desc desc"
        Return "g.ncharLocationName DESC"
      Case "ip_address"
        Return "a.ncharIPAddress"
      Case "ip_address desc"
        Return "a.ncharIPAddress DESC"
      Case Else
        Return "a.ncharRequesterName"
    End Select

  End Function

  Private Shared Function GetTechnicianTableSortBy(ByVal rStrSort As String) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section sets sorting setting for Server List.                             ---
    '-----------------------------------------------------------------------------------------

    Select Case LCase(rStrSort)
      Case "user_login"
        Return "c.ncharTechnicianName"
      Case "user_login desc"
        Return "c.ncharTechnicianName DESC"
      Case "user_name"
        Return "a.ncharName"
      Case "user_name desc"
        Return "a.ncharName DESC"
      Case "email"
        Return "d.ncharEmail"
      Case "email desc"
        Return "d.ncharEmail DESC"
      Case "employee_id"
        Return "b.ncharEmployeeID"
      Case "employee_id desc"
        Return "b.ncharEmployeeID DESC"
      Case "department_desc"
        Return "e.ncharDepartmentName"
      Case "department_desc desc"
        Return "e.ncharDepartmentName DESC"
      Case "contact_no"
        Return "d.intContactNo"
      Case "contact_no desc"
        Return "d.intContactNo DESC"
      Case "status_user"
        Return "a.bitStatus"
      Case "status_user desc"
        Return "a.bitStatus DESC"
      Case "location_desc"
        Return "g.ncharLocationName"
      Case "location_desc desc"
        Return "g.ncharLocationName DESC"
      Case "group_desc "
        Return "f.ncharGroupName"
      Case "group_desc desc"
        Return "f.ncharGroupName DESC"
      Case Else
        Return "a.ncharName"
    End Select

  End Function

  Private Shared Function GetRoleTableSortBy(ByVal rStrSort As String) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section sets sorting setting for Server List.                             ---
    '-----------------------------------------------------------------------------------------

    Select Case LCase(rStrSort)

      Case "role_name"
        Return "a.ncharRoleName"
      Case "role_name desc"
        Return "a.ncharRoleName DESC"
      Case "role_desc"
        Return "a.nvarcharDescRoles"
      Case "role_desc desc"
        Return "a.nvarcharDescRoles DESC"
      Case Else
        Return "a.ncharRoleName"
    End Select

  End Function

  Private Shared Function GetGroupTableSortBy(ByVal rStrSort As String) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section sets sorting setting for Server List.                             ---
    '-----------------------------------------------------------------------------------------

    Select Case LCase(rStrSort)

      Case "group_name"
        Return "a.ncharGroupName"
      Case "group_name desc"
        Return "a.ncharGroupName DESC"
      Case "group_desc"
        Return "a.nvarcharDescGroup"
      Case "group_desc desc"
        Return "a.nvarcharDescGroup DESC"
      Case Else
        Return "a.ncharGroupName"
    End Select

  End Function

#End Region

#Region "Public Functions (Requester)"

    Public Shared Function GetUsers(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String,
                                  ByVal rStrUserID As String, ByVal rStrUserName As String,
                                  ByVal rStrEmployeeID As String, ByVal rStrEmail As String,
                                  ByVal rStrDepartment As String, ByVal rStrLocation As String,
                                  ByVal rStrStatus As String,
                                  ByRef rObjMessage As MessageObject, ByVal rStrSort As String, Optional objSystemAccess As SystemAccess = Nothing) As List(Of HDP) 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. This section bind servers records.                                            ---
        '-----------------------------------------------------------------------------------------

        Dim objHDP As HDP
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim lstHDP As List(Of HDP) = New List(Of HDP)
        Dim strSQL As String = ""
        Dim i As Integer = 0
        Dim lstEmployeeMaster As List(Of Employee) = New List(Of Employee)
        If GeneralManager.GetFilterData = 1 Then
            lstEmployeeMaster = EmployeeManager.GetEmployees("", "", "", "", "", "", "", "", "", "", rObjMessage, "")
        End If

        If objSystemAccess Is Nothing Then
            objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)
        End If

        Dim objOptionalField As HDP = GetOptionalFieldStatus(rStrSystemCode, rObjMessage, objSystemAccess)

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select a.*, b.ncharEmployeeID, b.nvarcharDescRequester, c.ncharLoginName, d.ncharDepartmentName, g.ncharLocationName "
            strSQL = strSQL & "From   tblRequesterM" & rStrSourceTableType & " as a "
            strSQL = strSQL & "         Left Join tblRequesterD" & rStrSourceTableType & " as b on a.intRequesterID = b.intRequesterID "
            strSQL = strSQL & "         Left Join tblRequesterLogin" & rStrSourceTableType & " as c on a.intRequesterID = c.intRequesterID "
            strSQL = strSQL & "         Left Join tblDepartment as d on d.intDepartmentID = a.intDepartmentID "
            strSQL = strSQL & "         Left Join tblLocation as g on a.intLocationID = g.intLocationID "
            strSQL = strSQL & "Where  (c.ncharLoginName = @user_login_id or @user_login_id is null) and "
            strSQL = strSQL & "       (a.ncharRequesterName like @user_name or @user_name is null) and "
            strSQL = strSQL & "       (b.ncharEmployeeID like @employee_id or @employee_id is null) and "
            strSQL = strSQL & "       (a.ncharRequesterEmail like @email or @email is null) and "
            strSQL = strSQL & "       (d.ncharDepartmentName like @department or @department is null) and "
            strSQL = strSQL & "       (g.ncharLocationName like @location or @location is null) and "
            If lstEmployeeMaster.Count > 0 And GeneralManager.GetFilterData = 1 Then
                strSQL = strSQL & "  (b.ncharEmployeeID in ( "
                For i = 0 To lstEmployeeMaster.Count - 1
                    If i <> 0 Then
                        strSQL = strSQL & ","
                    End If
                    strSQL = strSQL & " @emp_id" & i.ToString & " "
                Next
                strSQL = strSQL & "   )) and "
            End If
            strSQL = strSQL & "       (a.bitStatus = @status or @status is null)  "
            strSQL = strSQL & "Order  By " & HDPDB.GetUserTableSortBy(rStrSort) & " "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@user_login_id", IIf(rStrUserID = "", DBNull.Value, rStrUserID))
            sqlCmd.Parameters.AddWithValue("@user_name", IIf(rStrUserName = "", DBNull.Value, "%" & rStrUserName & "%"))
            sqlCmd.Parameters.AddWithValue("@employee_id", IIf(rStrEmployeeID = "", DBNull.Value, "%" & rStrEmployeeID & "%"))
            sqlCmd.Parameters.AddWithValue("@email", IIf(rStrEmail = "", DBNull.Value, "%" & rStrEmail & "%"))
            sqlCmd.Parameters.AddWithValue("@department", IIf(rStrDepartment = "", DBNull.Value, "%" & rStrDepartment & "%"))
            sqlCmd.Parameters.AddWithValue("@location", IIf(rStrLocation = "", DBNull.Value, "%" & rStrLocation & "%"))
            If rStrStatus = GeneralManager.GetYesCode Then
                sqlCmd.Parameters.AddWithValue("@status", "1")
            ElseIf rStrStatus = GeneralManager.GetNoCode Then
                sqlCmd.Parameters.AddWithValue("@status", "0")
            Else
                sqlCmd.Parameters.AddWithValue("@status", DBNull.Value)
            End If
            If lstEmployeeMaster.Count > 0 And GeneralManager.GetFilterData = 1 Then
                For i = 0 To lstEmployeeMaster.Count - 1
                    sqlCmd.Parameters.AddWithValue("@emp_id" & i.ToString, lstEmployeeMaster(i).Employee_ID)
                Next
            End If
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objHDP = New HDP()
                objHDP.System_Code = rStrSystemCode
                objHDP.System_Description = objSystemAccess.System_Description
                objHDP.System_CompanyName = objSystemAccess.System_CompanyName
                objHDP.User_ID = sqlReader.GetInt32(sqlReader.GetOrdinal("intRequesterID"))
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ncharLoginName")).Equals(DBNull.Value)) Then
                    objHDP.User_Login_ID = sqlReader.GetString(sqlReader.GetOrdinal("ncharLoginName")).Trim
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ncharRequesterName")).Equals(DBNull.Value)) Then
                    objHDP.User_Name = sqlReader.GetString(sqlReader.GetOrdinal("ncharRequesterName")).Trim
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("bitStatus")).Equals(DBNull.Value)) Then
                    objHDP.Status_User = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitStatus"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ncharEmployeeID")).Equals(DBNull.Value)) Then
                    objHDP.Employee_ID = sqlReader.GetString(sqlReader.GetOrdinal("ncharEmployeeID")).Trim
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("nvarcharDescRequester")).Equals(DBNull.Value)) Then
                    objHDP.Requester_Desc = sqlReader.GetString(sqlReader.GetOrdinal("nvarcharDescRequester")).Trim
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("intContactNo")).Equals(DBNull.Value)) Then
                    objHDP.Contact_No = sqlReader.GetString(sqlReader.GetOrdinal("intContactNo")).Trim
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("intDepartmentID")).Equals(DBNull.Value)) Then
                    objHDP.Department_ID = sqlReader.GetInt32(sqlReader.GetOrdinal("intDepartmentID"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ncharDepartmentName")).Equals(DBNull.Value)) Then
                    objHDP.Department_Desc = sqlReader.GetString(sqlReader.GetOrdinal("ncharDepartmentName")).Trim
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ncharJobTitle")).Equals(DBNull.Value)) Then
                    objHDP.Job_Title = sqlReader.GetString(sqlReader.GetOrdinal("ncharJobTitle")).Trim
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ncharRequesterEmail")).Equals(DBNull.Value)) Then
                    objHDP.Email = sqlReader.GetString(sqlReader.GetOrdinal("ncharRequesterEmail")).Trim
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("intMobileNo")).Equals(DBNull.Value)) Then
                    objHDP.Mobile_No = sqlReader.GetString(sqlReader.GetOrdinal("intMobileNo")).Trim
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("intLocationID")).Equals(DBNull.Value)) Then
                    objHDP.Location_ID = sqlReader.GetInt32(sqlReader.GetOrdinal("intLocationID"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ncharLocationName")).Equals(DBNull.Value)) Then
                    objHDP.Location_Desc = sqlReader.GetString(sqlReader.GetOrdinal("ncharLocationName")).Trim
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ncharIPAddress")).Equals(DBNull.Value)) Then
                    objHDP.IP_Address = sqlReader.GetString(sqlReader.GetOrdinal("ncharIPAddress")).Trim
                End If

                If objOptionalField.Employee_Group_Exists Then
                    If Not (sqlReader.GetValue(sqlReader.GetOrdinal("nvarcharEmployeeGroup")).Equals(DBNull.Value)) Then
                        objHDP.Employee_Group = sqlReader.GetString(sqlReader.GetOrdinal("nvarcharEmployeeGroup")).Trim
                    End If
                End If

                If rStrSourceTableType = GeneralManager.GetTemporaryTable Then
                    If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Effective_Date")).Equals(DBNull.Value)) Then
                        objHDP.Effective_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
                        objHDP.Effective_Time = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetTimeEntryFormatConfig)
                    End If
                End If
                lstHDP.Add(objHDP)
            End While
            sqlReader.Close()

            If rStrSourceTableType = GeneralManager.GetTemporaryTable() Then
                'Dim objApproval As Approval
                For i = 0 To lstHDP.Count - 1
                    objHDP = lstHDP(i)
                    'objApproval = ApprovalManager.GetApprovalStatus(rStrSystemCode, objHDP.User_ID, rObjMessage)
                    'objHDP.Approval_Status = objApproval.Status
                    'objHDP.Approval_Status_Desc = objApproval.Status_Desc
                    'objHDP.Approver1_Remark = ""
                    'If objApproval.Approver1_Remark <> "" Then
                    '  objHDP.Approver1_Remark = objHDP.Approver1_Remark & objApproval.Approver1_ByName & ": " & objApproval.Approver1_Remark & "<br />"
                    'End If
                    'If objApproval.Approver2_Remark <> "" Then
                    '  objHDP.Approver1_Remark = objHDP.Approver1_Remark & objApproval.Approver2_ByName & ": " & objApproval.Approver2_Remark & "<br />"
                    'End If
                    objHDP.Source_Table_Type = GeneralManager.GetTemporaryTable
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

        Return lstHDP

    End Function

    Public Shared Function GetUser(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject) As HDP 'ok

    '-----------------------------------------------------------------------------------------
    '---  1. This section bind servers records.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim objHDP As HDP = New HDP()
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader

    Dim strSQL As String = ""
    Dim i As Integer = 0
    Dim objOptionalField As HDP = GetOptionalFieldStatus(rStrSystemCode, rObjMessage)

    Dim objSystemAccess As SystemAccess
        objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, GeneralManager.GetConnectionString, rObjMessage)

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Select a.*, b.ncharEmployeeID, b.nvarcharDescRequester, c.ncharLoginName, c.ncharPassword, d.ncharDepartmentName, e.ncharLocationName "
      strSQL = strSQL & "From   tblRequesterM" & rStrSourceTableType & " as a "
      strSQL = strSQL & "         Left Join tblRequesterD" & rStrSourceTableType & " as b on a.intRequesterID = b.intRequesterID "
      strSQL = strSQL & "         Left Join tblRequesterLogin" & rStrSourceTableType & " as c on a.intRequesterID = c.intRequesterID "
      strSQL = strSQL & "         Left Join tblDepartment as d on d.intDepartmentID = a.intDepartmentID "
      strSQL = strSQL & "         Left Join tblLocation as e on e.intLocationID = a.intLocationID "

      If IsNumeric(rStrUserID) Then
        strSQL = strSQL & "Where  (a.intRequesterID = @user_id) "
      Else
        strSQL = strSQL & "Where  (b.ncharEmployeeID = @user_id) "
      End If

      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@user_id", rStrUserID)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objHDP = New HDP()
        objHDP.System_Code = rStrSystemCode
        objHDP.System_Description = objSystemAccess.System_Description
        objHDP.System_CompanyName = objSystemAccess.System_CompanyName
        objHDP.User_ID = sqlReader.GetInt32(sqlReader.GetOrdinal("intRequesterID"))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ncharLoginName")).Equals(DBNull.Value)) Then
          objHDP.User_Login_ID = sqlReader.GetString(sqlReader.GetOrdinal("ncharLoginName")).Trim
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ncharPassword")).Equals(DBNull.Value)) Then
          objHDP.Password = sqlReader.GetString(sqlReader.GetOrdinal("ncharPassword")).Trim
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ncharRequesterName")).Equals(DBNull.Value)) Then
          objHDP.User_Name = sqlReader.GetString(sqlReader.GetOrdinal("ncharRequesterName")).Trim
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("bitStatus")).Equals(DBNull.Value)) Then
          objHDP.Status_User = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitStatus"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ncharEmployeeID")).Equals(DBNull.Value)) Then
          objHDP.Employee_ID = sqlReader.GetString(sqlReader.GetOrdinal("ncharEmployeeID")).Trim
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("nvarcharDescRequester")).Equals(DBNull.Value)) Then
          objHDP.Requester_Desc = sqlReader.GetString(sqlReader.GetOrdinal("nvarcharDescRequester")).Trim
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("intContactNo")).Equals(DBNull.Value)) Then
          objHDP.Contact_No = sqlReader.GetString(sqlReader.GetOrdinal("intContactNo")).Trim
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("intDepartmentID")).Equals(DBNull.Value)) Then
          objHDP.Department_ID = sqlReader.GetInt32(sqlReader.GetOrdinal("intDepartmentID"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ncharDepartmentName")).Equals(DBNull.Value)) Then
          objHDP.Department_Desc = sqlReader.GetString(sqlReader.GetOrdinal("ncharDepartmentName")).Trim
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ncharJobTitle")).Equals(DBNull.Value)) Then
          objHDP.Job_Title = sqlReader.GetString(sqlReader.GetOrdinal("ncharJobTitle")).Trim
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ncharRequesterEmail")).Equals(DBNull.Value)) Then
          objHDP.Email = sqlReader.GetString(sqlReader.GetOrdinal("ncharRequesterEmail")).Trim
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("intMobileNo")).Equals(DBNull.Value)) Then
          objHDP.Mobile_No = sqlReader.GetString(sqlReader.GetOrdinal("intMobileNo")).Trim
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("intLocationID")).Equals(DBNull.Value)) Then
          objHDP.Location_ID = sqlReader.GetInt32(sqlReader.GetOrdinal("intLocationID"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ncharIPAddress")).Equals(DBNull.Value)) Then
          objHDP.IP_Address = sqlReader.GetString(sqlReader.GetOrdinal("ncharIPAddress")).Trim
        End If
        If objOptionalField.Employee_Group_Exists Then
          If Not (sqlReader.GetValue(sqlReader.GetOrdinal("nvarcharEmployeeGroup")).Equals(DBNull.Value)) Then
            objHDP.Employee_Group = sqlReader.GetString(sqlReader.GetOrdinal("nvarcharEmployeeGroup")).Trim
          End If
        End If
        If rStrSourceTableType = GeneralManager.GetTemporaryTable Then
          If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Effective_Date")).Equals(DBNull.Value)) Then
            objHDP.Effective_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
            objHDP.Effective_Time = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetTimeEntryFormatConfig)
          End If
        End If
      End While
      sqlReader.Close()

      ApprovalManager.FillApprovalStatus(objHDP, rStrSourceTableType, rObjMessage)


    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingUser"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return objHDP

  End Function

  Public Shared Sub UpdateEffectiveDate(ByVal rObjUser As BaseUser, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject)

  
    '-----------------------------------------------------------------------------------------
    '---  1. This section inserts/updates server record.                                  ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = "" 

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rObjUser.System_Code, rStrConnString, rObjMessage)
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
      strSQL = strSQL & "Update tblRequesterM" & rObjUser.Source_Table_Type & " "
      strSQL = strSQL & "Set  Effective_Date              = @Effective_Date   " 
      strSQL = strSQL & "Where  intRequesterID                 IN (select intRequesterID from  tblRequesterD" & rObjUser.Source_Table_Type & "   where ncharEmployeeID =  @emp_id )"
      '------------------------------------------------------------------------------------------------


      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@emp_id", rObjUser.Employee_ID) 
      sqlCmd.Parameters.AddWithValue("@Effective_Date", IIf(rObjUser.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjUser.Effective_Date & " " & rObjUser.Effective_Time))

      sqlCmd.ExecuteNonQuery()
      trnSQL.Commit()


      rObjMessage.ReturnKey = rObjUser.User_ID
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

  Public Shared Sub InsertUpdateUser(ByVal rObjHDP As HDP, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section inserts/updates server record.                                  ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""
    Dim sqlReader As SqlDataReader

        Dim objOptionalField As HDP = GetOptionalFieldStatus(rObjHDP.System_Code, rObjMessage)

        Dim objSystemAccess As SystemAccess
        objSystemAccess = SystemAccessManager.GetServer(rObjHDP.System_Code, rObjMessage)

        rObjHDP.System_Description = objSystemAccess.System_Description
        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))



        conSQL.Open()
        Dim trnSQL = conSQL.BeginTransaction()

    Try
      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL

      '--- Insert / Update

      If (rObjHDP.Action = "INSERT") Then 'INSERT
        '------------------------------------------------------------------------------------------------
        If rObjHDP.User_ID = "0" Then
          strSQL = ""
          strSQL = " Select coalesce(MAX(intRequesterID), 0) as intRequesterID FROM tblRequesterM"
          sqlCmd.CommandText = strSQL
          sqlCmd.Parameters.Clear()
          sqlReader = sqlCmd.ExecuteReader()
          If sqlReader.Read = True Then
            rObjHDP.User_ID = sqlReader.GetInt32(sqlReader.GetOrdinal("intRequesterID")) + 1
          End If
          sqlReader.Close()
          strSQL = ""
          strSQL = " Select coalesce(MAX(intRequesterID), 0) as intRequesterID FROM tblRequesterM" & GeneralManager.GetTemporaryTable
          sqlCmd.CommandText = strSQL
          sqlCmd.Parameters.Clear()
          sqlReader = sqlCmd.ExecuteReader()
          If sqlReader.Read = True Then
            If sqlReader.GetInt32(sqlReader.GetOrdinal("intRequesterID")) + 1 > rObjHDP.User_ID Then
              rObjHDP.User_ID = sqlReader.GetInt32(sqlReader.GetOrdinal("intRequesterID")) + 1
            End If
          End If
          sqlReader.Close()
          If rObjHDP.Source_Table_Type = GeneralManager.GetTemporaryTable Then rObjHDP.User_ID = rObjHDP.User_ID + 1000
        End If

        strSQL = ""
        strSQL = strSQL & "INSERT INTO tblRequesterM" & rObjHDP.Source_Table_Type & " ( "
        If rObjHDP.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          strSQL = strSQL & "  intRequesterID, "
        End If
        strSQL = strSQL & "  ncharRequesterName,"
        strSQL = strSQL & "  intContactNo, "
        strSQL = strSQL & "  intDepartmentID, "
        strSQL = strSQL & "  ncharJobTitle, "
        strSQL = strSQL & "  ncharRequesterEmail, "
        strSQL = strSQL & "  intMobileNo, "
        strSQL = strSQL & "  bitStatus, "
        If rObjHDP.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          strSQL = strSQL & "   Effective_Date, "
        End If
        strSQL = strSQL & "  intLocationID, "
        If objOptionalField.Employee_Group_Exists Then
          strSQL &= " nvarcharEmployeeGroup, "
        End If
        strSQL = strSQL & "  ncharIPAddress "
        strSQL = strSQL & "  ) "
        strSQL = strSQL & "Values ( "
        If rObjHDP.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          strSQL = strSQL & "   @user_id,"
        End If
        strSQL = strSQL & "  @user_name, "
        strSQL = strSQL & "  @contact_no, "
        strSQL = strSQL & "  @department_id, "
        strSQL = strSQL & "  @job_title, "
        strSQL = strSQL & "  @requester_email, "
        strSQL = strSQL & "  @mobile_no, "
        strSQL = strSQL & "  @status, "
        If rObjHDP.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          strSQL = strSQL & "   @Effective_Date,"
        End If
        strSQL = strSQL & "  @location_id, "
        If objOptionalField.Employee_Group_Exists Then
          strSQL &= " @emp_group, "
        End If
        strSQL = strSQL & "  @ip_address "
        strSQL = strSQL & ") "
        '------------------------------------------------------------------------------------------------
      Else 'UPDATE
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "Update tblRequesterM" & rObjHDP.Source_Table_Type & " "
        strSQL = strSQL & "Set      ncharRequesterName    = @user_name, "
        strSQL = strSQL & "         intContactNo          = @contact_no, "
        strSQL = strSQL & "         intDepartmentID       = @department_id, "
        strSQL = strSQL & "         ncharJobTitle         = @job_title, "
        strSQL = strSQL & "         ncharRequesterEmail   = @requester_email, "
        strSQL = strSQL & "         intMobileNo           = @mobile_no, "
        strSQL = strSQL & "         bitStatus             = @status, "
        If rObjHDP.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          strSQL = strSQL & "       Effective_Date        = @Effective_Date, "
        End If
        strSQL = strSQL & "         intLocationID         = @location_id, "
        If objOptionalField.Employee_Group_Exists Then
          strSQL &= " nvarcharEmployeeGroup = @emp_group, "
        End If
        strSQL = strSQL & "         ncharIPAddress        = @ip_address "
        strSQL = strSQL & "Where    intRequesterID        = @user_id "
        '------------------------------------------------------------------------------------------------
      End If

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@user_id", rObjHDP.User_ID)
      sqlCmd.Parameters.AddWithValue("@user_name", rObjHDP.User_Name)
      sqlCmd.Parameters.AddWithValue("@contact_no", rObjHDP.Contact_No)
      sqlCmd.Parameters.AddWithValue("@department_id", rObjHDP.Department_ID)

      sqlCmd.Parameters.AddWithValue("@job_title", rObjHDP.Job_Title)
      sqlCmd.Parameters.AddWithValue("@requester_email", rObjHDP.Email)
      sqlCmd.Parameters.AddWithValue("@mobile_no", rObjHDP.Mobile_No)

      sqlCmd.Parameters.AddWithValue("@status", rObjHDP.Status_User)
      sqlCmd.Parameters.AddWithValue("@location_id", rObjHDP.Location_ID)
      sqlCmd.Parameters.AddWithValue("@emp_group", IIf(rObjHDP.Employee_Group = "", DBNull.Value, rObjHDP.Employee_Group))
      sqlCmd.Parameters.AddWithValue("@ip_address", rObjHDP.IP_Address)

      sqlCmd.Parameters.AddWithValue("@Effective_Date", IIf(rObjHDP.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjHDP.Effective_Date & " " & rObjHDP.Effective_Time))

      sqlCmd.ExecuteNonQuery()


      If (rObjHDP.Action = "INSERT") Then 'INSERT
        If rObjHDP.Source_Table_Type = "" Then
          strSQL = ""
          strSQL = " Select coalesce(MAX(intRequesterID), 0) as intRequesterID FROM tblRequesterM"
          sqlCmd.CommandText = strSQL
          sqlCmd.Parameters.Clear()
          sqlReader = sqlCmd.ExecuteReader()
          If sqlReader.Read = True Then
            rObjHDP.User_ID = sqlReader.GetInt32(sqlReader.GetOrdinal("intRequesterID"))
          End If
          sqlReader.Close()
        End If

        If rObjHDP.User_ID <> 0 Then
          '------------------------------------------------------------------------------------------------
          strSQL = ""
          strSQL = strSQL & "INSERT INTO tblRequesterD" & rObjHDP.Source_Table_Type & " ( "
          strSQL = strSQL & "  intRequesterID, "
          strSQL = strSQL & "  ncharEmployeeID, "
          strSQL = strSQL & "  nvarcharDescRequester "
          strSQL = strSQL & "  ) "
          strSQL = strSQL & "Values ( "
          strSQL = strSQL & "  @user_id, "
          strSQL = strSQL & "  @employee_id, "
          strSQL = strSQL & "  @requester_desc "
          strSQL = strSQL & ") "
        End If

        '------------------------------------------------------------------------------------------------
      Else 'UPDATE
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "Update tblRequesterD" & rObjHDP.Source_Table_Type & " "
        strSQL = strSQL & "Set      ncharEmployeeID             = @employee_id, "
        strSQL = strSQL & "         nvarcharDescRequester       = @requester_desc "
        strSQL = strSQL & "Where  intRequesterID                = @user_id "
        '------------------------------------------------------------------------------------------------
      End If

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@user_id", rObjHDP.User_ID)
      sqlCmd.Parameters.AddWithValue("@employee_id", rObjHDP.Employee_ID)
      sqlCmd.Parameters.AddWithValue("@email", rObjHDP.Email)
      sqlCmd.Parameters.AddWithValue("@requester_desc", rObjHDP.Requester_Desc)
      sqlCmd.ExecuteNonQuery()

      If (rObjHDP.Action = "INSERT") Then 'INSERT
        If rObjHDP.User_ID <> 0 Then
          '------------------------------------------------------------------------------------------------
          strSQL = ""
          strSQL = strSQL & "INSERT INTO tblRequesterLogin" & rObjHDP.Source_Table_Type & " ( "
          strSQL = strSQL & "  intRequesterID, "
          strSQL = strSQL & "  ncharLoginName, "
          strSQL = strSQL & "  ncharPassword "
          strSQL = strSQL & "  ) "
          strSQL = strSQL & "Values ( "
          strSQL = strSQL & "  @user_id, "
          strSQL = strSQL & "  @user_login_id, "
          strSQL = strSQL & "  @password "
          strSQL = strSQL & ") "
        End If

        '------------------------------------------------------------------------------------------------
      Else 'UPDATE
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "Update tblRequesterLogin" & rObjHDP.Source_Table_Type & " "
        strSQL = strSQL & "Set      ncharLoginName              = @user_login_id "
        strSQL = strSQL & "Where  intRequesterID                = @user_id "
        '------------------------------------------------------------------------------------------------
      End If

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@user_id", rObjHDP.User_ID)
      sqlCmd.Parameters.AddWithValue("@user_login_id", rObjHDP.User_Login_ID)
      If objSystemAccess.UserID_Format = "2" Then
        sqlCmd.Parameters.AddWithValue("@password", "")
      Else
        sqlCmd.Parameters.AddWithValue("@password", rObjHDP.Password)
      End If
      sqlCmd.ExecuteNonQuery()

      trnSQL.Commit()

      BaseUserManager.InsertUpdateApplicationUser(rObjHDP)

      rObjMessage.ReturnKey = rObjHDP.User_ID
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

  Public Shared Function GetUserIDByLoginID(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserLoginID As String, ByRef rObjMessage As MessageObject) As Integer 'ok

    '-----------------------------------------------------------------------------------------
    '---  1. This section bind servers records.                                            ---
    '-----------------------------------------------------------------------------------------


    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim intResult As Integer = 0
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
      strSQL = strSQL & "From   tblRequesterLogin" & rStrSourceTableType & " as a "
      strSQL = strSQL & "Where  (a.ncharLoginName = @user_login_id) "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@user_login_id", rStrUserLoginID)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      If sqlReader.Read() Then
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("intRequesterID")).Equals(DBNull.Value)) Then
          intResult = sqlReader.GetInt32(sqlReader.GetOrdinal("intRequesterID"))
        End If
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

    Return intResult

  End Function

  Public Shared Function GetUserIDByEmployeeID(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserEmployeeID As String, ByRef rObjMessage As MessageObject) As Integer 'ok

    '-----------------------------------------------------------------------------------------
    '---  1. This section bind servers records.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim intResult As Integer = 0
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
      strSQL = strSQL & "Select intRequesterID, ncharEmployeeID "
      strSQL = strSQL & "From    tblRequesterD" & rStrSourceTableType & "  "
      strSQL = strSQL & "Where  (ncharEmployeeID = @employee_id) "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@employee_id", rStrUserEmployeeID)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      If sqlReader.Read() Then
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("intRequesterID")).Equals(DBNull.Value)) Then
          intResult = sqlReader.GetInt32(sqlReader.GetOrdinal("intRequesterID"))
        End If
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

    Return intResult

  End Function

  Public Shared Sub UpdateUserPassword(ByVal rObjHDP As HDP, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section inserts/updates server record.                                  ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rObjHDP.System_Code, rObjMessage)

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
      strSQL = strSQL & "Update tblRequesterLogin "
      strSQL = strSQL & "set    ncharPassword           = @password "
      strSQL = strSQL & "Where  intRequesterID          = @user_id "

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@password", rObjHDP.Password)
      sqlCmd.Parameters.AddWithValue("@user_id", rObjHDP.User_ID)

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

  Public Shared Sub DeleteUser(ByVal rObjHDP As HDP, ByVal rMassDisabled As Boolean, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section deletes user record.                                             ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    Dim objOptionalField As HDP = GetOptionalFieldStatus(rObjHDP.System_Code, rObjMessage)

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rObjHDP.System_Code, rObjMessage)

    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL

      If rObjHDP.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        '------------------------------------------------------------------------------------------------
        '--- Delete from temporary table
        '------------------------------------------------------------------------------------------------

        strSQL = ""
        strSQL = strSQL & "Delete FROM tblRequesterD" & rObjHDP.Source_Table_Type & " "
        strSQL = strSQL & "Where  intRequesterID      = @user_id "
        '------------------------------------------------------------------------------------------------
        sqlCmd.CommandText = strSQL
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.AddWithValue("@user_id", rObjHDP.User_ID)
        sqlCmd.ExecuteNonQuery()


        strSQL = ""
        strSQL = strSQL & "Delete FROM tblRequesterLogin" & rObjHDP.Source_Table_Type & " "
        strSQL = strSQL & "Where  intRequesterID      = @user_id "
        '------------------------------------------------------------------------------------------------
        sqlCmd.CommandText = strSQL
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.AddWithValue("@user_id", rObjHDP.User_ID)
        sqlCmd.ExecuteNonQuery()

        strSQL = ""
        strSQL = strSQL & "Delete FROM tblRequesterM" & rObjHDP.Source_Table_Type & " "
        strSQL = strSQL & "Where  intRequesterID      = @user_id "
        '------------------------------------------------------------------------------------------------
        sqlCmd.CommandText = strSQL
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.AddWithValue("@user_id", rObjHDP.User_ID)
        sqlCmd.ExecuteNonQuery()

      Else
        '------------------------------------------------------------------------------------------------
        '--- delete from Actual Table (Insert to Temp Table with inactive status)
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = "If exists (Select Top 1 1 From tblRequesterM" & GeneralManager.GetTemporaryTable & " Where intRequesterID = @user_id) "
        strSQL = strSQL & "Delete from tblRequesterM" & GeneralManager.GetTemporaryTable & " Where intRequesterID = @user_id "
        strSQL = strSQL & "Insert into tblRequesterM" & GeneralManager.GetTemporaryTable & " ( "
        strSQL = strSQL & "  intRequesterID, "
        strSQL = strSQL & "  ncharRequesterName,"
        strSQL = strSQL & "  intContactNo, "
        strSQL = strSQL & "  intDepartmentID, "
        strSQL = strSQL & "  ncharJobTitle, "
        strSQL = strSQL & "  ncharRequesterEmail, "
        strSQL = strSQL & "  intMobileNo, "
        strSQL = strSQL & "  bitStatus, "
        strSQL = strSQL & "  Effective_Date, "
        strSQL = strSQL & "  intLocationID, "
        If objOptionalField.Employee_Group_Exists Then
          strSQL &= " nvarcharEmployeeGroup, "
        End If
        strSQL = strSQL & "  ncharIPAddress "
        strSQL = strSQL & "  ) "
        strSQL = strSQL & "Values ( "
        strSQL = strSQL & "  @user_id,"
        strSQL = strSQL & "  @user_name, "
        strSQL = strSQL & "  @contact_no, "
        strSQL = strSQL & "  @department_id, "
        strSQL = strSQL & "  @job_title, "
        strSQL = strSQL & "  @requester_email, "
        strSQL = strSQL & "  @mobile_no, "
        strSQL = strSQL & "  @status, "
        strSQL = strSQL & "  @Effective_Date,"
        strSQL = strSQL & "  @location_id, "
        If objOptionalField.Employee_Group_Exists Then
          strSQL &= " @emp_group, "
        End If
        strSQL = strSQL & "  @ip_address "
        strSQL = strSQL & ") "
        '------------------------------------------------------------------------------------------------
        sqlCmd.CommandText = strSQL
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.AddWithValue("@user_id", rObjHDP.User_ID)
        sqlCmd.Parameters.AddWithValue("@user_name", rObjHDP.User_Name)
        sqlCmd.Parameters.AddWithValue("@contact_no", rObjHDP.Contact_No)
        sqlCmd.Parameters.AddWithValue("@department_id", rObjHDP.Department_ID)

        sqlCmd.Parameters.AddWithValue("@job_title", rObjHDP.Job_Title)
        sqlCmd.Parameters.AddWithValue("@requester_email", rObjHDP.Email)
        sqlCmd.Parameters.AddWithValue("@mobile_no", rObjHDP.Mobile_No)

        sqlCmd.Parameters.AddWithValue("@status", False)
        sqlCmd.Parameters.AddWithValue("@location_id", rObjHDP.Location_ID)
        sqlCmd.Parameters.AddWithValue("@ip_address", rObjHDP.IP_Address)
        sqlCmd.Parameters.AddWithValue("@emp_group", IIf(rObjHDP.Employee_Group = "", DBNull.Value, rObjHDP.Employee_Group))

        sqlCmd.Parameters.AddWithValue("@Effective_Date", IIf(rObjHDP.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjHDP.Effective_Date & " " & rObjHDP.Effective_Time))

        sqlCmd.ExecuteNonQuery()

        strSQL = ""
        strSQL = "If Not exists (Select * From tblRequesterD" & GeneralManager.GetTemporaryTable & " Where intRequesterID = @user_id) "
        strSQL = strSQL & "INSERT INTO tblRequesterD" & GeneralManager.GetTemporaryTable & " ( "
        strSQL = strSQL & "  intRequesterID, "
        strSQL = strSQL & "  ncharEmployeeID, "
        strSQL = strSQL & "  nvarcharDescRequester "
        strSQL = strSQL & "  ) "
        strSQL = strSQL & "Values ( "
        strSQL = strSQL & "  @user_id, "
        strSQL = strSQL & "  @employee_id, "
        strSQL = strSQL & "  @requester_desc "
        strSQL = strSQL & ") "
        sqlCmd.CommandText = strSQL
        sqlCmd.Parameters.Clear()

        sqlCmd.Parameters.AddWithValue("@user_id", rObjHDP.User_ID)
        sqlCmd.Parameters.AddWithValue("@employee_id", rObjHDP.Employee_ID)
        sqlCmd.Parameters.AddWithValue("@email", rObjHDP.Email)
        sqlCmd.Parameters.AddWithValue("@requester_desc", rObjHDP.Requester_Desc)
        sqlCmd.ExecuteNonQuery()

        strSQL = ""
        strSQL = "If Not exists (Select * From tblRequesterLogin" & GeneralManager.GetTemporaryTable & " Where intRequesterID = @user_id) "
        strSQL = strSQL & "INSERT INTO tblRequesterLogin" & GeneralManager.GetTemporaryTable & " ( "
        strSQL = strSQL & "  intRequesterID, "
        strSQL = strSQL & "  ncharLoginName, "
        strSQL = strSQL & "  ncharPassword "
        strSQL = strSQL & "  ) "
        strSQL = strSQL & "Values ( "
        strSQL = strSQL & "  @user_id, "
        strSQL = strSQL & "  @user_login_id, "
        strSQL = strSQL & "  @password "
        strSQL = strSQL & ") "
        sqlCmd.CommandText = strSQL
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.AddWithValue("@user_id", rObjHDP.User_ID)
        sqlCmd.Parameters.AddWithValue("@user_login_id", rObjHDP.User_Login_ID)
        sqlCmd.Parameters.AddWithValue("@password", rObjHDP.Password)
        sqlCmd.ExecuteNonQuery()

      End If

      trnSQL.Commit()

      If rObjHDP.Source_Table_Type <> GeneralManager.GetTemporaryTable Then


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

  Public Shared Sub UpdateUserStatus(ByVal rObjHDP As HDP, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section deletes user record.                                             ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rObjHDP.System_Code, rObjMessage)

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
      strSQL = strSQL & "Update tblRequesterM "
      strSQL = strSQL & "set    bitStatus         = @status "
      strSQL = strSQL & "Where  intRequestID      = @user_id "
      '------------------------------------------------------------------------------------------------
      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@status", rObjHDP.Status_User)
      sqlCmd.Parameters.AddWithValue("@user_id", rObjHDP.User_ID)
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

    Public Shared Function GetOptionalFieldStatus(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject, Optional objSystemAccess As SystemAccess = Nothing) As HDP
        Dim objOptionField As HDP = New HDP

        objOptionField.Employee_Group_Exists = CheckEmployeeGroupColumnExists(rStrSystemCode, rObjMessage, objSystemAccess)

        Return objOptionField
    End Function

    Public Shared Function CheckEmployeeGroupColumnExists(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject, Optional objSystemAccess As SystemAccess = Nothing) As Boolean

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim strSQL As String = ""
        CheckEmployeeGroupColumnExists = False

        If objSystemAccess Is Nothing Then
            objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)
        End If

        conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
        conSQL.Open()
        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            strSQL = <string>

        SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'tblRequesterM' AND COLUMN_NAME = 'nvarcharEmployeeGroup'

      </string>.Value()

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()

            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.Default)

            If sqlReader.Read() Then
                CheckEmployeeGroupColumnExists = True

            End If

            sqlReader.Close()


        Catch ex As Exception
            rObjMessage.MsgCode = "CheckEmployeeGroupColumnExists"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.Message
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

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
            strEmployeeChecking = "Where b.ncharEmployeeID in ( "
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
      strSQL = strSQL & "Select a.ncharRequesterName + '(' + c.ncharLoginName + ')' as Description, a.intRequesterID  as Code "
      strSQL = strSQL & "From   tblRequesterM as a "
      strSQL = strSQL & "         Left Join tblRequesterD as b on a.intRequesterID = b.intRequesterID "
      strSQL = strSQL & "         Left Join tblRequesterLogin as c on a.intRequesterID = c.intRequesterID "
      strSQL = strSQL & strEmployeeChecking & " "
      strSQL = strSQL & "Order  By " & HDPDB.GetUserTableSortBy("") & " "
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

#Region "Public Functions (Technician)"

  Public Shared Function GetTechnicians(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, _
                                  ByVal rStrUserID As String, ByVal rStrUserName As String, _
                                  ByVal rStrEmployeeID As String, ByVal rStrEmail As String, _
                                  ByVal rStrDepartment As String, ByVal rStrLocation As String, _
                                  ByVal rStrGroup As String, ByVal rStrStatus As String, _
                                  ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of HDP) 'ok

    '-----------------------------------------------------------------------------------------
    '---  1. This section bind servers records.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim objHDP As HDP
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim lstHDP As List(Of HDP) = New List(Of HDP)
    Dim strSQL As String = ""
    Dim i As Integer = 0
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
      strSQL = strSQL & "Select a.*, b.ncharEmployeeID, b.intMobileNo, b.ncharJobTitle, c.ncharTechnicianName, "
      strSQL = strSQL & "       d.ncharEmail, d.intDepartmentID, d.intContactNo, d.intSubDepartmentID, d.intLocationID, d.intGroupID,"
      strSQL = strSQL & "       e.ncharDepartmentName, f.ncharGroupName, g.ncharLocationName "
      strSQL = strSQL & "From   tblTechnicianM" & rStrSourceTableType & " as a "
      strSQL = strSQL & "         Left Join tblTechnicianD" & rStrSourceTableType & " as b on a.intTechnicianID = b.intTechnicianID "
      strSQL = strSQL & "         Left Join tblTechnicianLogin" & rStrSourceTableType & " as c on a.intTechnicianID = c.intTechnicianID "
      strSQL = strSQL & "         Left Join tblTechnicianList" & rStrSourceTableType & " as d on a.intTechnicianID = d.intTechnicianID "
      strSQL = strSQL & "         Left Join tblDepartment as e on d.intDepartmentID = e.intDepartmentID "
      strSQL = strSQL & "         Left Join tblTechnicianGroupM as f on d.intGroupID = f.intGroupID "
      strSQL = strSQL & "         Left Join tblLocation as g on d.intLocationID = g.intLocationID "
      strSQL = strSQL & "Where  (c.ncharTechnicianName = @user_login_id or @user_login_id is null) and "
      strSQL = strSQL & "       (a.ncharName like @user_name or @user_name is null) and "
      strSQL = strSQL & "       (b.ncharEmployeeID like @employee_id or @employee_id is null) and "
      strSQL = strSQL & "       (d.ncharEmail like @email or @email is null) and "
      strSQL = strSQL & "       (e.ncharDepartmentName like @department or @department is null) and "
      strSQL = strSQL & "       (f.ncharGroupName like @group or @group is null) and "
      strSQL = strSQL & "       (g.ncharLocationName like @location or @location is null) and "
      If lstEmployeeMaster.Count > 0 And GeneralManager.GetFilterData = 1 Then
        strSQL = strSQL & "  (b.ncharEmployeeID in ( "
        For i = 0 To lstEmployeeMaster.Count - 1
          If i <> 0 Then
            strSQL = strSQL & ","
          End If
          strSQL = strSQL & " @emp_id" & i.ToString & " "
        Next
        strSQL = strSQL & "   )) and "
      End If
      strSQL = strSQL & "       (a.bitStatus = @status or @status is null)  "
      strSQL = strSQL & "Order  By " & HDPDB.GetTechnicianTableSortBy(rStrSort) & " "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@user_login_id", IIf(rStrUserID = "", DBNull.Value, rStrUserID))
      sqlCmd.Parameters.AddWithValue("@user_name", IIf(rStrUserName = "", DBNull.Value, "%" & rStrUserName & "%"))
      sqlCmd.Parameters.AddWithValue("@employee_id", IIf(rStrEmployeeID = "", DBNull.Value, "%" & rStrEmployeeID & "%"))
      sqlCmd.Parameters.AddWithValue("@email", IIf(rStrEmail = "", DBNull.Value, "%" & rStrEmail & "%"))
      sqlCmd.Parameters.AddWithValue("@department", IIf(rStrDepartment = "", DBNull.Value, "%" & rStrDepartment & "%"))
      sqlCmd.Parameters.AddWithValue("@group", IIf(rStrGroup = "", DBNull.Value, "%" & rStrGroup & "%"))
      sqlCmd.Parameters.AddWithValue("@location", IIf(rStrLocation = "", DBNull.Value, "%" & rStrLocation & "%"))
      If rStrStatus = GeneralManager.GetYesCode Then
        sqlCmd.Parameters.AddWithValue("@status", "1")
      ElseIf rStrStatus = GeneralManager.GetNoCode Then
        sqlCmd.Parameters.AddWithValue("@status", "0")
      Else
        sqlCmd.Parameters.AddWithValue("@status", DBNull.Value)
      End If
      If lstEmployeeMaster.Count > 0 And GeneralManager.GetFilterData = 1 Then
        For i = 0 To lstEmployeeMaster.Count - 1
          sqlCmd.Parameters.AddWithValue("@emp_id" & i.ToString, lstEmployeeMaster(i).Employee_ID)
        Next
      End If
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objHDP = New HDP()
        objHDP.Is_Technician = True
        objHDP.System_Code = rStrSystemCode
        objHDP.System_Description = objSystemAccess.System_Description
        objHDP.System_CompanyName = objSystemAccess.System_CompanyName
        objHDP.User_ID = sqlReader.GetInt32(sqlReader.GetOrdinal("intTechnicianID"))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ncharTechnicianName")).Equals(DBNull.Value)) Then
          objHDP.User_Login_ID = sqlReader.GetString(sqlReader.GetOrdinal("ncharTechnicianName")).Trim
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ncharName")).Equals(DBNull.Value)) Then
          objHDP.User_Name = sqlReader.GetString(sqlReader.GetOrdinal("ncharName"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("bitStatus")).Equals(DBNull.Value)) Then
          objHDP.Status_User = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitStatus"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ncharEmployeeID")).Equals(DBNull.Value)) Then
          objHDP.Employee_ID = sqlReader.GetString(sqlReader.GetOrdinal("ncharEmployeeID"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("intMobileNo")).Equals(DBNull.Value)) Then
          objHDP.Mobile_No = sqlReader.GetString(sqlReader.GetOrdinal("intMobileNo"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ncharJobTitle")).Equals(DBNull.Value)) Then
          objHDP.Job_Title = sqlReader.GetString(sqlReader.GetOrdinal("ncharJobTitle"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ncharEmail")).Equals(DBNull.Value)) Then
          objHDP.Email = sqlReader.GetString(sqlReader.GetOrdinal("ncharEmail"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("intDepartmentID")).Equals(DBNull.Value)) Then
          objHDP.Department_ID = sqlReader.GetInt32(sqlReader.GetOrdinal("intDepartmentID"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ncharDepartmentName")).Equals(DBNull.Value)) Then
          objHDP.Department_Desc = sqlReader.GetString(sqlReader.GetOrdinal("ncharDepartmentName"))
        End If

        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("intContactNo")).Equals(DBNull.Value)) Then
          objHDP.Contact_No = sqlReader.GetString(sqlReader.GetOrdinal("intContactNo"))
        End If

        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("intSubDepartmentID")).Equals(DBNull.Value)) Then
          objHDP.SubDepartment_ID = sqlReader.GetInt32(sqlReader.GetOrdinal("intSubDepartmentID"))
        End If

        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("intLocationID")).Equals(DBNull.Value)) Then
          objHDP.Location_ID = sqlReader.GetInt32(sqlReader.GetOrdinal("intLocationID"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ncharLocationName")).Equals(DBNull.Value)) Then
          objHDP.Location_Desc = sqlReader.GetString(sqlReader.GetOrdinal("ncharLocationName"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("intGroupID")).Equals(DBNull.Value)) Then
          objHDP.Group_ID = sqlReader.GetInt32(sqlReader.GetOrdinal("intGroupID"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ncharGroupName")).Equals(DBNull.Value)) Then
          objHDP.Group_Desc = sqlReader.GetString(sqlReader.GetOrdinal("ncharGroupName"))
        End If


        If rStrSourceTableType = GeneralManager.GetTemporaryTable Then
          If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Effective_Date")).Equals(DBNull.Value)) Then
            objHDP.Effective_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
            objHDP.Effective_Time = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetTimeEntryFormatConfig)
          End If
        End If
        lstHDP.Add(objHDP)
      End While
      sqlReader.Close()

      If rStrSourceTableType = GeneralManager.GetTemporaryTable() Then
        'Dim objApproval As Approval
        For i = 0 To lstHDP.Count - 1
          objHDP = lstHDP(i)
          'objApproval = ApprovalManager.GetApprovalStatus(rStrSystemCode, "T" & objHDP.User_ID, rObjMessage)
          'objHDP.Approval_Status = objApproval.Status
          'objHDP.Approval_Status_Desc = objApproval.Status_Desc
          'objHDP.Approver1_Remark = ""
          'If objApproval.Approver1_Remark <> "" Then
          '  objHDP.Approver1_Remark = objHDP.Approver1_Remark & objApproval.Approver1_ByName & ": " & objApproval.Approver1_Remark & "<br />"
          'End If
          'If objApproval.Approver2_Remark <> "" Then
          '  objHDP.Approver1_Remark = objHDP.Approver1_Remark & objApproval.Approver2_ByName & ": " & objApproval.Approver2_Remark & "<br />"
          'End If
          objHDP.Source_Table_Type = GeneralManager.GetTemporaryTable
        Next
      End If

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingTechnicians"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return lstHDP

  End Function

  Public Shared Function GetTechnician(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject) As HDP 'ok

    '-----------------------------------------------------------------------------------------
    '---  1. This section bind servers records.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim objHDP As HDP = New HDP()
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
      strSQL = strSQL & "Select a.*, b.ncharEmployeeID, b.intMobileNo, b.ncharJobTitle, c.ncharTechnicianName, c.ncharPasswordTechID, "
      strSQL = strSQL & "       d.ncharEmail, d.intDepartmentID, d.intContactNo, d.intSubDepartmentID, d.intLocationID, d.intGroupID, "
      strSQL = strSQL & "       e.ncharDepartmentName, f.ncharGroupName, g.ncharLocationName, h.nvarcharSubDeptName "
      strSQL = strSQL & "From   tblTechnicianM" & rStrSourceTableType & " as a "
      strSQL = strSQL & "         Left Join tblTechnicianD" & rStrSourceTableType & " as b on a.intTechnicianID = b.intTechnicianID "
      strSQL = strSQL & "         Left Join tblTechnicianLogin" & rStrSourceTableType & " as c on a.intTechnicianID = c.intTechnicianID "
      strSQL = strSQL & "         Left Join tblTechnicianList" & rStrSourceTableType & " as d on a.intTechnicianID = d.intTechnicianID "
      strSQL = strSQL & "         Left Join tblDepartment as e on d.intDepartmentID = e.intDepartmentID "
      strSQL = strSQL & "         Left Join tblTechnicianGroupM as f on d.intGroupID = f.intGroupID "
      strSQL = strSQL & "         Left Join tblLocation as g on d.intLocationID = g.intLocationID "
      strSQL = strSQL & "         Left Join tblSubDepartmentM as h on d.intSubDepartmentID = h.intSubDepartmentID "

      'strSQL = strSQL & "Where  (a.intTechnicianID = @user_id) "
      If IsNumeric(rStrUserID) Then
        strSQL = strSQL & "Where  (a.intTechnicianID = @user_id) "
      Else
        strSQL = strSQL & "Where  (b.ncharEmployeeID = @user_id) "
      End If
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@user_id", rStrUserID)

      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objHDP = New HDP()
        objHDP.Is_Technician = True
        objHDP.System_Code = rStrSystemCode
        objHDP.System_Description = objSystemAccess.System_Description
        objHDP.System_CompanyName = objSystemAccess.System_CompanyName
        objHDP.User_ID = sqlReader.GetInt32(sqlReader.GetOrdinal("intTechnicianID"))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ncharTechnicianName")).Equals(DBNull.Value)) Then
          objHDP.User_Login_ID = sqlReader.GetString(sqlReader.GetOrdinal("ncharTechnicianName")).Trim
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ncharPasswordTechID")).Equals(DBNull.Value)) Then
          objHDP.Password = sqlReader.GetString(sqlReader.GetOrdinal("ncharPasswordTechID")).Trim
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ncharName")).Equals(DBNull.Value)) Then
          objHDP.User_Name = sqlReader.GetString(sqlReader.GetOrdinal("ncharName")).Trim
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("bitStatus")).Equals(DBNull.Value)) Then
          objHDP.Status_User = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitStatus"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ncharEmployeeID")).Equals(DBNull.Value)) Then
          objHDP.Employee_ID = sqlReader.GetString(sqlReader.GetOrdinal("ncharEmployeeID")).Trim
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("intMobileNo")).Equals(DBNull.Value)) Then
          objHDP.Mobile_No = sqlReader.GetString(sqlReader.GetOrdinal("intMobileNo")).Trim
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ncharJobTitle")).Equals(DBNull.Value)) Then
          objHDP.Job_Title = sqlReader.GetString(sqlReader.GetOrdinal("ncharJobTitle")).Trim
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ncharEmail")).Equals(DBNull.Value)) Then
          objHDP.Email = sqlReader.GetString(sqlReader.GetOrdinal("ncharEmail")).Trim
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("intDepartmentID")).Equals(DBNull.Value)) Then
          objHDP.Department_ID = sqlReader.GetInt32(sqlReader.GetOrdinal("intDepartmentID"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ncharDepartmentName")).Equals(DBNull.Value)) Then
          objHDP.Department_Desc = sqlReader.GetString(sqlReader.GetOrdinal("ncharDepartmentName")).Trim
        End If

        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("intContactNo")).Equals(DBNull.Value)) Then
          objHDP.Contact_No = sqlReader.GetString(sqlReader.GetOrdinal("intContactNo"))
        End If

        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("intSubDepartmentID")).Equals(DBNull.Value)) Then
          objHDP.SubDepartment_ID = sqlReader.GetInt32(sqlReader.GetOrdinal("intSubDepartmentID"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("nvarcharSubDeptName")).Equals(DBNull.Value)) Then
          objHDP.SubDepartment_Desc = sqlReader.GetString(sqlReader.GetOrdinal("nvarcharSubDeptName")).Trim
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ncharLocationName")).Equals(DBNull.Value)) Then
          objHDP.Location_Desc = sqlReader.GetString(sqlReader.GetOrdinal("ncharLocationName"))
        End If

        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("intLocationID")).Equals(DBNull.Value)) Then
          objHDP.Location_ID = sqlReader.GetInt32(sqlReader.GetOrdinal("intLocationID"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ncharLocationName")).Equals(DBNull.Value)) Then
          objHDP.Location_Desc = sqlReader.GetString(sqlReader.GetOrdinal("ncharLocationName"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("intGroupID")).Equals(DBNull.Value)) Then
          objHDP.Group_ID = sqlReader.GetInt32(sqlReader.GetOrdinal("intGroupID"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ncharGroupName")).Equals(DBNull.Value)) Then
          objHDP.Group_Desc = sqlReader.GetString(sqlReader.GetOrdinal("ncharGroupName"))
        End If
        If rStrSourceTableType = GeneralManager.GetTemporaryTable Then
          If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Effective_Date")).Equals(DBNull.Value)) Then
            objHDP.Effective_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
            objHDP.Effective_Time = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetTimeEntryFormatConfig)
          End If
        End If
      End While
      sqlReader.Close()
      Dim strTechnicianID As String = objHDP.User_ID
      objHDP.User_ID = "T" + objHDP.User_ID
      ApprovalManager.FillApprovalStatus(objHDP, rStrSourceTableType, rObjMessage, "T")
      objHDP.User_ID = strTechnicianID
    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingTechnician"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return objHDP

  End Function

  Public Shared Sub UpdateTechnicianEffectiveDate(ByVal rObjUser As BaseUser, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject)


    '-----------------------------------------------------------------------------------------
    '---  1. This section inserts/updates server record.                                  ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rObjUser.System_Code, rStrConnString, rObjMessage)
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
      strSQL = strSQL & "Update tblTechnicianM" & rObjUser.Source_Table_Type & " "
      strSQL = strSQL & "Set  Effective_Date              = @Effective_Date   "
      strSQL = strSQL & "Where  intTechnicianID                 IN (select intTechnicianID from  tblTechnicianD" & rObjUser.Source_Table_Type & "   where ncharEmployeeID =  @emp_id )"
      '------------------------------------------------------------------------------------------------


      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@emp_id", rObjUser.Employee_ID)
      sqlCmd.Parameters.AddWithValue("@Effective_Date", IIf(rObjUser.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjUser.Effective_Date & " " & rObjUser.Effective_Time))

      sqlCmd.ExecuteNonQuery()
      trnSQL.Commit()


      rObjMessage.ReturnKey = rObjUser.User_ID
    Catch ex As SqlException
      trnSQL.Rollback()
      If (ex.Number = 2627 Or ex.Number = 2601) Then
        rObjMessage.MsgCode = "UpdateTechnicianEffectiveDate"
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


  Public Shared Sub InsertUpdateTechnician(ByVal rObjHDP As HDP, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    ''---  1. This section inserts/updates server record.                                  ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""
    Dim sqlReader As SqlDataReader
    Dim strOldUserID As String = rObjHDP.User_ID 'temp ID is different from ID from live, keep original ID first

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rObjHDP.System_Code, rObjMessage)
    rObjHDP.System_Description = objSystemAccess.System_Description
    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction()

    Try
      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL

      '--- Insert / Update

      If (rObjHDP.Action = "INSERT") Then 'INSERT
        '------------------------------------------------------------------------------------------------
        If rObjHDP.User_ID = 0 Then
          strSQL = ""
          strSQL = " Select coalesce(MAX(intTechnicianID), 0) as intTechnicianID FROM tblTechnicianM"
          sqlCmd.CommandText = strSQL
          sqlCmd.Parameters.Clear()
          sqlReader = sqlCmd.ExecuteReader()
          If sqlReader.Read = True Then
            rObjHDP.User_ID = sqlReader.GetInt32(sqlReader.GetOrdinal("intTechnicianID")) + 1
          End If
          sqlReader.Close()
          strSQL = ""
          strSQL = " Select coalesce(MAX(intTechnicianID), 0) as intTechnicianID FROM tblTechnicianM" & GeneralManager.GetTemporaryTable
          sqlCmd.CommandText = strSQL
          sqlCmd.Parameters.Clear()
          sqlReader = sqlCmd.ExecuteReader()
          If sqlReader.Read = True Then
            If sqlReader.GetInt32(sqlReader.GetOrdinal("intTechnicianID")) + 1 > CInt(rObjHDP.User_ID) Then
              rObjHDP.User_ID = sqlReader.GetInt32(sqlReader.GetOrdinal("intTechnicianID")) + 1
            End If
          End If
          sqlReader.Close()
          If rObjHDP.Source_Table_Type = GeneralManager.GetTemporaryTable Then rObjHDP.User_ID = rObjHDP.User_ID + 1000
        End If

        strSQL = ""
        strSQL = strSQL & "INSERT INTO tblTechnicianM" & rObjHDP.Source_Table_Type & " ( "
        If rObjHDP.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          strSQL = strSQL & "  intTechnicianID, "
        End If
        strSQL = strSQL & "  ncharName,"
        If rObjHDP.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          strSQL = strSQL & "   Effective_Date, "
        End If
        strSQL = strSQL & "  bitStatus "
        strSQL = strSQL & "  ) "
        strSQL = strSQL & "Values ( "
        If rObjHDP.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          strSQL = strSQL & "   @user_id,"
        End If
        strSQL = strSQL & "  @user_name, "
        If rObjHDP.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          strSQL = strSQL & "   @Effective_Date,"
        End If
        strSQL = strSQL & "  @status "
        strSQL = strSQL & ") "
        '------------------------------------------------------------------------------------------------
      Else 'UPDATE
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "Update tblTechnicianM" & rObjHDP.Source_Table_Type & " "
        strSQL = strSQL & "Set      ncharName             = @user_name, "
        If rObjHDP.Source_Table_Type = GeneralManager.GetTemporaryTable Then
          strSQL = strSQL & "       Effective_Date        = @Effective_Date, "
        End If
        strSQL = strSQL & "         bitStatus             = @status "
        strSQL = strSQL & "Where    intTechnicianID       = @user_id "
        '------------------------------------------------------------------------------------------------
      End If

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@user_id", rObjHDP.User_ID)
      sqlCmd.Parameters.AddWithValue("@user_name", rObjHDP.User_Name)

      sqlCmd.Parameters.AddWithValue("@status", rObjHDP.Status_User)

      sqlCmd.Parameters.AddWithValue("@Effective_Date", IIf(rObjHDP.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjHDP.Effective_Date & " " & rObjHDP.Effective_Time))

      sqlCmd.ExecuteNonQuery()


      If (rObjHDP.Action = "INSERT") Then 'INSERT
        If rObjHDP.Source_Table_Type = "" Then
          strSQL = ""
          strSQL = " Select coalesce(MAX(intTechnicianID), 0) as intTechnicianID FROM tblTechnicianM"
          sqlCmd.CommandText = strSQL
          sqlCmd.Parameters.Clear()
          sqlReader = sqlCmd.ExecuteReader()
          If sqlReader.Read = True Then
            rObjHDP.User_ID = sqlReader.GetInt32(sqlReader.GetOrdinal("intTechnicianID"))
          End If
          sqlReader.Close()
        End If

        If rObjHDP.User_ID <> 0 Then
          '------------------------------------------------------------------------------------------------
          strSQL = ""
          strSQL = strSQL & "INSERT INTO tblTechnicianList" & rObjHDP.Source_Table_Type & " ( "
          strSQL = strSQL & "  intTechnicianID, "
          strSQL = strSQL & "  ncharEmail, "
          strSQL = strSQL & "  intDepartmentID, "
          strSQL = strSQL & "  intContactNo, "
          strSQL = strSQL & "  intSubDepartmentID, "
          strSQL = strSQL & "  intLocationID, "
          strSQL = strSQL & "  intGroupID "
          strSQL = strSQL & "  ) "
          strSQL = strSQL & "Values ( "
          strSQL = strSQL & "  @technician_id, "
          strSQL = strSQL & "  @email, "
          strSQL = strSQL & "  @department_id, "
          strSQL = strSQL & "  @contact_no, "
          strSQL = strSQL & "  @subdepartment_id, "
          strSQL = strSQL & "  @location_id, "
          strSQL = strSQL & "  @group_id "
          strSQL = strSQL & ") "
        End If

        '------------------------------------------------------------------------------------------------
      Else 'UPDATE
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "Update tblTechnicianList" & rObjHDP.Source_Table_Type & " "
        strSQL = strSQL & "Set      ncharEmail          = @email, "
        strSQL = strSQL & "         intDepartmentID     = @department_id, "
        strSQL = strSQL & "         intContactNo        = @contact_no, "
        strSQL = strSQL & "         intSubDepartmentID  = @subdepartment_id, "
        strSQL = strSQL & "         intLocationID       = @location_id, "
        strSQL = strSQL & "         intGroupID          = @group_id "
        strSQL = strSQL & "Where  intTechnicianID       = @technician_id "
        '------------------------------------------------------------------------------------------------
      End If

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@technician_id", rObjHDP.User_ID)
      sqlCmd.Parameters.AddWithValue("@email", rObjHDP.Email)
      sqlCmd.Parameters.AddWithValue("@department_id", rObjHDP.Department_ID)
      sqlCmd.Parameters.AddWithValue("@contact_no", rObjHDP.Contact_No)
      sqlCmd.Parameters.AddWithValue("@subdepartment_id", IIf(rObjHDP.SubDepartment_ID = 0, DBNull.Value, rObjHDP.SubDepartment_ID))
      sqlCmd.Parameters.AddWithValue("@location_id", rObjHDP.Location_ID)
      sqlCmd.Parameters.AddWithValue("@group_id", rObjHDP.Group_ID)

      sqlCmd.ExecuteNonQuery()

      If (rObjHDP.Action = "INSERT") Then 'INSERT

        If rObjHDP.User_ID <> 0 Then
          '------------------------------------------------------------------------------------------------
          strSQL = ""
          strSQL = strSQL & "INSERT INTO tblTechnicianD" & rObjHDP.Source_Table_Type & " ( "
          strSQL = strSQL & "  intTechnicianID, "
          strSQL = strSQL & "  ncharEmployeeID, "
          strSQL = strSQL & "  intMobileNo, "
          strSQL = strSQL & "  ncharJobTitle "
          strSQL = strSQL & "  ) "
          strSQL = strSQL & "Values ( "
          strSQL = strSQL & "  @user_id, "
          strSQL = strSQL & "  @employee_id, "
          strSQL = strSQL & "  @mobile_no, "
          strSQL = strSQL & "  @job_title "
          strSQL = strSQL & ") "
        End If

        '------------------------------------------------------------------------------------------------
      Else 'UPDATE
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "Update tblTechnicianD" & rObjHDP.Source_Table_Type & " "
        strSQL = strSQL & "Set      ncharEmployeeID       = @employee_id, "
        strSQL = strSQL & "         intMobileNo           = @mobile_no, "
        strSQL = strSQL & "         ncharJobTitle         = @job_title "
        strSQL = strSQL & "Where  intTechnicianID          = @user_id "
        '------------------------------------------------------------------------------------------------
      End If

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@user_id", rObjHDP.User_ID)
      sqlCmd.Parameters.AddWithValue("@employee_id", rObjHDP.Employee_ID)
      sqlCmd.Parameters.AddWithValue("@mobile_no", rObjHDP.Mobile_No)
      sqlCmd.Parameters.AddWithValue("@job_title", rObjHDP.Job_Title)
      sqlCmd.ExecuteNonQuery()

      If (rObjHDP.Action = "INSERT") Then 'INSERT
        If rObjHDP.User_ID <> 0 Then
          '------------------------------------------------------------------------------------------------
          strSQL = ""
          strSQL = strSQL & "INSERT INTO tblTechnicianLogin" & rObjHDP.Source_Table_Type & " ( "
          strSQL = strSQL & "  intTechnicianID, "
          strSQL = strSQL & "  ncharTechnicianName, "
          strSQL = strSQL & "  ncharPasswordTechID "
          strSQL = strSQL & "  ) "
          strSQL = strSQL & "Values ( "
          strSQL = strSQL & "  @user_id, "
          strSQL = strSQL & "  @user_login_id, "
          strSQL = strSQL & "  @password "
          strSQL = strSQL & ") "
        End If

        '------------------------------------------------------------------------------------------------
      Else 'UPDATE
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "Update tblTechnicianLogin" & rObjHDP.Source_Table_Type & " "
        strSQL = strSQL & "Set      ncharTechnicianName      = @user_login_id "
        strSQL = strSQL & "Where  intTechnicianID            = @user_id "
        '------------------------------------------------------------------------------------------------
      End If

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@user_id", rObjHDP.User_ID)
      sqlCmd.Parameters.AddWithValue("@user_login_id", rObjHDP.User_Login_ID)
      sqlCmd.Parameters.AddWithValue("@password", rObjHDP.Password)
      sqlCmd.ExecuteNonQuery()

      trnSQL.Commit()

      'make sure insert application user using old user ID to retrieve group accordingly
      Dim strNewID As String = rObjHDP.User_ID
      'rObjHDP.User_ID = strOldUserID
      rObjHDP.Old_UserID = strOldUserID
      BaseUserManager.InsertUpdateApplicationUser(rObjHDP)
      'rObjHDP.User_ID = strNewID 'then revert back to the new ID

      rObjMessage.ReturnKey = rObjHDP.User_ID
    Catch ex As SqlException
      trnSQL.Rollback()
      If (ex.Number = 2627 Or ex.Number = 2601) Then
        rObjMessage.MsgCode = "DuplicationRecordTechnician"
        rObjMessage.MsgType = "W"
      Else
        rObjMessage.MsgCode = "InsertingUpdatingTechnician"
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

  Public Shared Function GetTechnicianIDByLoginID(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserLoginID As String, ByRef rObjMessage As MessageObject) As Integer 'ok

    '-----------------------------------------------------------------------------------------
    '---  1. This section bind servers records.                                            ---
    '-----------------------------------------------------------------------------------------


    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim intResult As Integer = 0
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
      strSQL = strSQL & "From   tblTechnicianLogin" & rStrSourceTableType & " as a "
      strSQL = strSQL & "Where  (a.ncharTechnicianName = @user_login_id) "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@user_login_id", rStrUserLoginID)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      If sqlReader.Read() Then
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("intTechnicianID")).Equals(DBNull.Value)) Then
          intResult = sqlReader.GetInt32(sqlReader.GetOrdinal("intTechnicianID"))
        End If
      End If
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingTechnician"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return intResult

  End Function

  Public Shared Function GetTechnicianIDByEmployeeID(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rStrUserEmployeeID As String, ByRef rObjMessage As MessageObject) As Integer 'ok

    '-----------------------------------------------------------------------------------------
    '---  1. This section bind servers records.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim intResult As Integer = 0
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
      strSQL = strSQL & "Select intTechnicianID, ncharEmployeeID "
      strSQL = strSQL & "From    tblTechnicianD" & rStrSourceTableType & "  "
      strSQL = strSQL & "Where  (ncharEmployeeID = @employee_id) "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@employee_id", rStrUserEmployeeID)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      If sqlReader.Read() Then
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("intTechnicianID")).Equals(DBNull.Value)) Then
          intResult = sqlReader.GetInt32(sqlReader.GetOrdinal("intTechnicianID"))
        End If
      End If
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingTechnician"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return intResult

  End Function

  Public Shared Sub UpdateTechnicianPassword(ByVal rObjHDP As HDP, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section inserts/updates server record.                                  ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rObjHDP.System_Code, rObjMessage)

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
      strSQL = strSQL & "Update tblTechnicianLogin "
      strSQL = strSQL & "set    ncharPasswordTechID       = @password "
      strSQL = strSQL & "Where  intTechnicianID        = @user_id "

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@password", rObjHDP.Password)
      sqlCmd.Parameters.AddWithValue("@user_id", rObjHDP.User_ID)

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

  Public Shared Sub DeleteTechnician(ByVal rObjHDP As HDP, ByVal rMassDisabled As Boolean, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section deletes user record.                                             ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rObjHDP.System_Code, rObjMessage)

    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL

      If rObjHDP.Source_Table_Type = GeneralManager.GetTemporaryTable Then
        '------------------------------------------------------------------------------------------------
        '--- Delete from temporary table
        '------------------------------------------------------------------------------------------------

        strSQL = ""
        strSQL = strSQL & "Delete FROM tblTechnicianGroupD" & rObjHDP.Source_Table_Type & " "
        strSQL = strSQL & "Where  intTechnicianID      = @user_id "
        '------------------------------------------------------------------------------------------------
        sqlCmd.CommandText = strSQL
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.AddWithValue("@user_id", rObjHDP.User_ID)
        sqlCmd.ExecuteNonQuery()

        strSQL = ""
        strSQL = strSQL & "Delete FROM tblTechnicianD" & rObjHDP.Source_Table_Type & " "
        strSQL = strSQL & "Where  intTechnicianID      = @user_id "
        '------------------------------------------------------------------------------------------------
        sqlCmd.CommandText = strSQL
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.AddWithValue("@user_id", rObjHDP.User_ID)
        sqlCmd.ExecuteNonQuery()

        strSQL = ""
        strSQL = strSQL & "Delete FROM tblTechnicianList" & rObjHDP.Source_Table_Type & " "
        strSQL = strSQL & "Where  intTechnicianID      = @user_id "
        '------------------------------------------------------------------------------------------------
        sqlCmd.CommandText = strSQL
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.AddWithValue("@user_id", rObjHDP.User_ID)
        sqlCmd.ExecuteNonQuery()

        strSQL = ""
        strSQL = strSQL & "Delete FROM tblTechnicianLogin" & rObjHDP.Source_Table_Type & " "
        strSQL = strSQL & "Where  intTechnicianID      = @user_id "
        '------------------------------------------------------------------------------------------------
        sqlCmd.CommandText = strSQL
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.AddWithValue("@user_id", rObjHDP.User_ID)
        sqlCmd.ExecuteNonQuery()

        strSQL = ""
        strSQL = strSQL & "Delete FROM tblTechnicianRole" & rObjHDP.Source_Table_Type & " "
        strSQL = strSQL & "Where  intTechnicianID      = @user_id "
        '------------------------------------------------------------------------------------------------
        sqlCmd.CommandText = strSQL
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.AddWithValue("@user_id", rObjHDP.User_ID)
        sqlCmd.ExecuteNonQuery()


        strSQL = ""
        strSQL = strSQL & "Delete FROM tblTechnicianM" & rObjHDP.Source_Table_Type & " "
        strSQL = strSQL & "Where  intTechnicianID      = @user_id "
        '------------------------------------------------------------------------------------------------
        sqlCmd.CommandText = strSQL
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.AddWithValue("@user_id", rObjHDP.User_ID)
        sqlCmd.ExecuteNonQuery()


      Else
        '------------------------------------------------------------------------------------------------
        '--- delete from Actual Table (Insert to Temp Table with inactive status)
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = "If exists (Select Top 1 1 From tblTechnicianM" & GeneralManager.GetTemporaryTable & " Where intTechnicianID = @user_id) "
        strSQL = strSQL & "Delete from tblTechnicianM" & GeneralManager.GetTemporaryTable & " Where intTechnicianID = @user_id "
        strSQL = strSQL & "Insert into tblTechnicianM" & GeneralManager.GetTemporaryTable & " ( "
        strSQL = strSQL & " intTechnicianID, "
        strSQL = strSQL & " ncharName,"
        strSQL = strSQL & " Effective_Date, "
        strSQL = strSQL & " bitStatus "
        strSQL = strSQL & "  ) "
        strSQL = strSQL & "Values ( "
        strSQL = strSQL & " @user_id,"
        strSQL = strSQL & " @user_name, "
        strSQL = strSQL & " @Effective_Date,"
        strSQL = strSQL & " @status "
        strSQL = strSQL & ") "

        sqlCmd.CommandText = strSQL
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.AddWithValue("@user_id", rObjHDP.User_ID)
        sqlCmd.Parameters.AddWithValue("@user_name", rObjHDP.User_Name)

        sqlCmd.Parameters.AddWithValue("@status", False)

        sqlCmd.Parameters.AddWithValue("@Effective_Date", IIf(rObjHDP.Effective_Date = "", Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig) & " " & Format(Date.Now, GeneralManager.GetTimeEntryFormatConfig), rObjHDP.Effective_Date & " " & rObjHDP.Effective_Time))

        sqlCmd.ExecuteNonQuery()


        strSQL = ""
        strSQL = "If Not exists (Select * From tblTechnicianList" & GeneralManager.GetTemporaryTable & " Where intTechnicianID = @user_id) "
        strSQL = strSQL & "INSERT INTO tblTechnicianList" & GeneralManager.GetTemporaryTable & " ( "
        strSQL = strSQL & "  intTechnicianID, "
        strSQL = strSQL & "  ncharEmail, "
        strSQL = strSQL & "  intDepartmentID, "
        strSQL = strSQL & "  intContactNo, "
        strSQL = strSQL & "  intSubDepartmentID, "
        strSQL = strSQL & "  intLocationID, "
        strSQL = strSQL & "  intGroupID "
        strSQL = strSQL & "  ) "
        strSQL = strSQL & "Values ( "
        strSQL = strSQL & "  @user_id, "
        strSQL = strSQL & "  @email, "
        strSQL = strSQL & "  @department_id, "
        strSQL = strSQL & "  @contact_no, "
        strSQL = strSQL & "  @subdepartment_id, "
        strSQL = strSQL & "  @location_id, "
        strSQL = strSQL & "  @group_id "
        strSQL = strSQL & ") "


        sqlCmd.CommandText = strSQL
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.AddWithValue("@user_id", rObjHDP.User_ID)
        sqlCmd.Parameters.AddWithValue("@email", rObjHDP.Email)
        sqlCmd.Parameters.AddWithValue("@department_id", rObjHDP.Department_ID)
        sqlCmd.Parameters.AddWithValue("@contact_no", rObjHDP.Contact_No)
        sqlCmd.Parameters.AddWithValue("@subdepartment_id", IIf(rObjHDP.SubDepartment_ID = 0, DBNull.Value, rObjHDP.SubDepartment_ID))
        sqlCmd.Parameters.AddWithValue("@location_id", rObjHDP.Location_ID)
        sqlCmd.Parameters.AddWithValue("@group_id", rObjHDP.Group_ID)

        sqlCmd.ExecuteNonQuery()


        strSQL = ""
        strSQL = "If Not exists (Select * From tblTechnicianD" & GeneralManager.GetTemporaryTable & " Where intTechnicianID = @user_id) "
        strSQL = strSQL & "INSERT INTO tblTechnicianD" & GeneralManager.GetTemporaryTable & " ( "
        strSQL = strSQL & "  intTechnicianID, "
        strSQL = strSQL & "  ncharEmployeeID, "
        strSQL = strSQL & "  intMobileNo, "
        strSQL = strSQL & "  ncharJobTitle "
        strSQL = strSQL & "  ) "
        strSQL = strSQL & "Values ( "
        strSQL = strSQL & "  @user_id, "
        strSQL = strSQL & "  @employee_id, "
        strSQL = strSQL & "  @mobile_no, "
        strSQL = strSQL & "  @job_title "
        strSQL = strSQL & ") "

        sqlCmd.CommandText = strSQL
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.AddWithValue("@user_id", rObjHDP.User_ID)
        sqlCmd.Parameters.AddWithValue("@employee_id", rObjHDP.Employee_ID)
        sqlCmd.Parameters.AddWithValue("@job_title", rObjHDP.Job_Title)
        sqlCmd.Parameters.AddWithValue("@mobile_no", rObjHDP.Mobile_No)
        sqlCmd.ExecuteNonQuery()


        strSQL = ""
        strSQL = "If Not exists (Select * From tblTechnicianLogin" & GeneralManager.GetTemporaryTable & " Where intTechnicianID = @user_id) "
        strSQL = strSQL & "INSERT INTO tblTechnicianLogin" & GeneralManager.GetTemporaryTable & " ( "
        strSQL = strSQL & "  intTechnicianID, "
        strSQL = strSQL & "  ncharTechnicianName, "
        strSQL = strSQL & "  ncharPasswordTechID "
        strSQL = strSQL & "  ) "
        strSQL = strSQL & "Values ( "
        strSQL = strSQL & "  @user_id, "
        strSQL = strSQL & "  @user_login_id, "
        strSQL = strSQL & "  @password "
        strSQL = strSQL & ") "

        sqlCmd.CommandText = strSQL
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.AddWithValue("@user_id", rObjHDP.User_ID)
        sqlCmd.Parameters.AddWithValue("@user_login_id", rObjHDP.User_Login_ID)
        sqlCmd.Parameters.AddWithValue("@password", rObjHDP.Password)
        sqlCmd.ExecuteNonQuery()

      End If

      trnSQL.Commit()

      If rObjHDP.Source_Table_Type <> GeneralManager.GetTemporaryTable Then
        Dim lstTechnicianRoles As List(Of HDP) = New List(Of HDP)
        Dim objTechnicianRole As HDP = Nothing
        Dim objTechnicianRoleInsert As HDP = Nothing
        lstTechnicianRoles = HDPDB.GetTechnicianRoles(rObjHDP.System_Code, rObjHDP.Source_Table_Type, rObjHDP.User_ID, rObjMessage, "")
        For Each objTechnicianRole In lstTechnicianRoles
          objTechnicianRoleInsert = HDPDB.GetTechnicianRole(objTechnicianRole.System_Code, "", objTechnicianRole.User_ID, objTechnicianRole.Role_ID, rObjMessage)
          objTechnicianRoleInsert.Source_Table_Type = GeneralManager.GetTemporaryTable
          objTechnicianRoleInsert.Action = "INSERT"
          HDPDB.InsertTechnicianRole(objTechnicianRoleInsert, rObjMessage)
        Next

        Dim lstTechnicianGroups As List(Of HDP) = New List(Of HDP)
        Dim objTechnicianGroup As HDP = Nothing
        Dim objTechnicianGroupInsert As HDP = Nothing
        lstTechnicianGroups = HDPDB.GetTechnicianGroups(rObjHDP.System_Code, rObjHDP.Source_Table_Type, rObjHDP.User_ID, rObjMessage, "")
        For Each objTechnicianGroup In lstTechnicianGroups
          objTechnicianGroupInsert = HDPDB.GetTechnicianGroup(objTechnicianGroup.System_Code, "", objTechnicianGroup.User_ID, objTechnicianGroup.Group_ID, rObjMessage)
          objTechnicianGroupInsert.Source_Table_Type = GeneralManager.GetTemporaryTable
          objTechnicianGroupInsert.Action = "INSERT"
          HDPDB.InsertTechnicianGroup(objTechnicianGroupInsert, rObjMessage)
        Next
      End If


    Catch ex As SqlException
      trnSQL.Rollback()
      rObjMessage.MsgCode = "DeletingTechnician"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      trnSQL.Dispose()
      conSQL.Close()
      conSQL.Dispose()
    End Try

  End Sub

  Public Shared Sub UpdateTechnicianStatus(ByVal rObjHDP As HDP, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section deletes user record.                                             ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rObjHDP.System_Code, rObjMessage)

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
      strSQL = strSQL & "Update tblTechnicianM "
      strSQL = strSQL & "set    bitStatus         = @status "
      strSQL = strSQL & "Where  intTechnicianID   = @user_id "
      '------------------------------------------------------------------------------------------------
      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@status", rObjHDP.Status_User)
      sqlCmd.Parameters.AddWithValue("@user_id", rObjHDP.User_ID)
      sqlCmd.ExecuteNonQuery()

      trnSQL.Commit()

    Catch ex As SqlException
      trnSQL.Rollback()
      rObjMessage.MsgCode = "UpdatingTechnicianStatus"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      trnSQL.Dispose()
      conSQL.Close()
      conSQL.Dispose()
    End Try

  End Sub

  Public Shared Function GetTechnicianListByReportingTo(ByVal rStrSystemCode As String, ByVal rStrRequesterID As String, ByRef rObjMessage As MessageObject) As DataSet 'ok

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

    lstEmployee = EmployeeManager.GetEmployees("", "", "", "", "", "", rStrRequesterID, "", "", "", rObjMessage, "")
    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL.Open()

    Try

      If lstEmployee.Count > 0 Then
        For i = 0 To lstEmployee.Count - 1
          If strEmployeeChecking = "" Then
            strEmployeeChecking = "Where b.ncharEmployeeID in ( "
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
            strSQL = strSQL & "Select a.ncharName + '(' + b.ncharEmployeeID + ')' as Description, a.intTechnicianID as Code "
            strSQL = strSQL & "From   tblTechnicianM as a "
      strSQL = strSQL & "         Left Join tblTechnicianD as b on a.intTechnicianID = b.intTechnicianID "
      strSQL = strSQL & "         Left Join tblTechnicianLogin as c on a.intTechnicianID = c.intTechnicianID "
      strSQL = strSQL & strEmployeeChecking & " "
      strSQL = strSQL & "Order  By " & HDPDB.GetTechnicianTableSortBy("") & " "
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

#Region "Public Functions (Technician Role)"

  Public Shared Function GetTechnicianRoles(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rIntUserID As Integer, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of HDP) 'ok

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds user and group records.                                    ---
    '-----------------------------------------------------------------------------------------

    Dim objHDP As HDP
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim lstHDP As List(Of HDP) = New List(Of HDP)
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
      strSQL = strSQL & "Select b.intTechnicianID, b.intRolesID, a.ncharRoleName, a.nvarcharDescRoles "
      strSQL = strSQL & "From   tblTechnicianRole" & rStrSourceTableType & " as b "
      strSQL = strSQL & "         Left Join tblRolesM as a on b.intRolesID = a.intRolesID "
      strSQL = strSQL & "Where  (b.intTechnicianID = @user_id) "
      strSQL = strSQL & "Order  By " & HDPDB.GetRoleTableSortBy(rStrSort) & " "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@user_id", rIntUserID)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objHDP = New HDP()
        objHDP.User_ID = sqlReader.GetInt32(sqlReader.GetOrdinal("intTechnicianID"))
        objHDP.System_Code = rStrSystemCode
        objHDP.Source_Table_Type = rStrSourceTableType
        objHDP.Role_ID = sqlReader.GetInt32(sqlReader.GetOrdinal("intRolesID"))
        If (sqlReader.GetValue(sqlReader.GetOrdinal("ncharRoleName")).Equals(DBNull.Value)) Then
          objHDP.Role_Name = sqlReader.GetInt32(sqlReader.GetOrdinal("intRolesID"))
        Else
          objHDP.Role_Name = sqlReader.GetString(sqlReader.GetOrdinal("ncharRoleName"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("nvarcharDescRoles")).Equals(DBNull.Value)) Then
          objHDP.Role_Desc = sqlReader.GetString(sqlReader.GetOrdinal("nvarcharDescRoles"))
        End If
        lstHDP.Add(objHDP)
      End While
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingTechnicianRoles"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return lstHDP

  End Function

  Public Shared Function GetTechnicianRole(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rIntUserID As String, ByVal rIntRoleID As String, ByRef rObjMessage As MessageObject) As HDP

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds user group record.                                         ---
    '-----------------------------------------------------------------------------------------

    Dim objHDP As HDP = Nothing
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
      strSQL = strSQL & "Select a.intTechnicianID, a.intRolesID, b.ncharRoleName "
      strSQL = strSQL & "From   tblTechnicianRole" & rStrSourceTableType & " as a "
      strSQL = strSQL & "         Left Join tblRolesM as b on a.intRolesID = b.intRolesID "
      strSQL = strSQL & "Where  (a.intTechnicianID = @user_id) and "
      strSQL = strSQL & "       (a.intRolesID = @role_id) "
      '------------------------------------------------------------------------------------------------
      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@user_id", rIntUserID)
      sqlCmd.Parameters.AddWithValue("@role_id", rIntRoleID)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objHDP = New HDP()
        objHDP.System_Code = rStrSystemCode
        objHDP.Source_Table_Type = rStrSourceTableType
        objHDP.System_Description = objSystemAccess.System_Description
        objHDP.System_CompanyName = objSystemAccess.System_CompanyName
        objHDP.User_ID = sqlReader.GetInt32(sqlReader.GetOrdinal("intTechnicianID"))
        objHDP.Role_ID = sqlReader.GetInt32(sqlReader.GetOrdinal("intRolesID"))
        If (sqlReader.GetValue(sqlReader.GetOrdinal("ncharRoleName")).Equals(DBNull.Value)) Then
          objHDP.Role_Name = sqlReader.GetInt32(sqlReader.GetOrdinal("intRolesID"))
        Else
          objHDP.Role_Name = sqlReader.GetString(sqlReader.GetOrdinal("ncharRoleName"))
        End If
      End While
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingTechnicianRole"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return objHDP

  End Function

  Public Shared Sub InsertTechnicianRole(ByVal rObjHDP As HDP, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section inserts/updates user group record.                               ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rObjHDP.System_Code, rObjMessage)

    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))

    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL

      '--- Insert / Update


      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Insert Into tblTechnicianRole" & rObjHDP.Source_Table_Type & " ( "
      strSQL = strSQL & "  intTechnicianID, "
      strSQL = strSQL & "  intRolesID) "
      strSQL = strSQL & "Values ( "
      strSQL = strSQL & "  @user_id, "
      strSQL = strSQL & "  @role_id "
      strSQL = strSQL & ") "
      '------------------------------------------------------------------------------------------------


      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()

      sqlCmd.Parameters.AddWithValue("@user_id", rObjHDP.User_ID)
      sqlCmd.Parameters.AddWithValue("@role_id", rObjHDP.Role_ID)
      sqlCmd.ExecuteNonQuery()

      trnSQL.Commit()

    Catch ex As SqlException
      trnSQL.Rollback()
      If (ex.Number = 2627 Or ex.Number = 2601) Then
        rObjMessage.MsgCode = "DuplicationRecordTechnicianRole"
        rObjMessage.MsgType = "W"
      Else
        rObjMessage.MsgCode = "InsertingUpdatingTechnicianRole"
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

  Public Shared Sub DeleteTechnicianRole(ByVal rObjHDP As HDP, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section deletes user group record.                                       ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rObjHDP.System_Code, rObjMessage)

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
      strSQL = strSQL & "Delete From tblTechnicianRole" & rObjHDP.Source_Table_Type & " "
      strSQL = strSQL & "Where  intTechnicianID      = @user_id   and "
      strSQL = strSQL & "       (intRolesID          = @role_id  or @role_id is null) "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rObjHDP.Company_Code)
      sqlCmd.Parameters.AddWithValue("@user_id", rObjHDP.User_ID)
      sqlCmd.Parameters.AddWithValue("@role_id", IIf(rObjHDP.Role_ID = 0, DBNull.Value, rObjHDP.Role_ID))
      sqlCmd.ExecuteNonQuery()

      trnSQL.Commit()

    Catch ex As SqlException
      trnSQL.Rollback()
      rObjMessage.MsgCode = "DeletingTechnicianRole"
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

#Region "Public Functions (Technician Group)"

  Public Shared Function GetTechnicianGroups(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rIntUserID As Integer, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of HDP) 'ok

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds user and group records.                                    ---
    '-----------------------------------------------------------------------------------------

    Dim objHDP As HDP
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim lstHDP As List(Of HDP) = New List(Of HDP)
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
      strSQL = strSQL & "Select b.intTechnicianID, b.intGroupID, a.ncharGroupName, a.nvarcharDescGroup "
      strSQL = strSQL & "From   tblTechnicianGroupD" & rStrSourceTableType & " as b "
      strSQL = strSQL & "         LEFT JOIN tblTechnicianGroupM as a on a.intGroupID = b.intGroupID "
      strSQL = strSQL & "Where  (b.intTechnicianID = @user_id) "
      strSQL = strSQL & "Order  By " & HDPDB.GetGroupTableSortBy(rStrSort) & " "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@user_id", rIntUserID)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objHDP = New HDP()
        objHDP.User_ID = sqlReader.GetInt32(sqlReader.GetOrdinal("intTechnicianID"))
        objHDP.System_Code = rStrSystemCode
        objHDP.Source_Table_Type = rStrSourceTableType
        objHDP.Group_ID = sqlReader.GetInt32(sqlReader.GetOrdinal("intGroupID"))
        If (sqlReader.GetValue(sqlReader.GetOrdinal("ncharGroupName")).Equals(DBNull.Value)) Then
          objHDP.Group_Name = sqlReader.GetInt32(sqlReader.GetOrdinal("intGroupID"))
        Else
          objHDP.Group_Name = sqlReader.GetString(sqlReader.GetOrdinal("ncharGroupName"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("nvarcharDescGroup")).Equals(DBNull.Value)) Then
          objHDP.Group_Desc = sqlReader.GetString(sqlReader.GetOrdinal("nvarcharDescGroup"))
        End If
        lstHDP.Add(objHDP)
      End While
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingTechnicianGroups"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return lstHDP

  End Function

  Public Shared Function GetTechnicianGroup(ByVal rStrSystemCode As String, ByVal rStrSourceTableType As String, ByVal rIntUserID As String, ByVal rIntGroupID As String, ByRef rObjMessage As MessageObject) As HDP

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds user group record.                                         ---
    '-----------------------------------------------------------------------------------------

    Dim objHDP As HDP = Nothing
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
      strSQL = strSQL & "Select b.intTechnicianID, b.intGroupID, a.ncharGroupName "
      strSQL = strSQL & "From   tblTechnicianGroupD" & rStrSourceTableType & " as b "
      strSQL = strSQL & "         LEFT JOIN tblTechnicianGroupM as a on a.intGroupID = b.intGroupID "
      strSQL = strSQL & "Where  (b.intTechnicianID = @user_id) and "
      strSQL = strSQL & "       (b.intGroupID      = @group_id) "
      '------------------------------------------------------------------------------------------------
      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@user_id", rIntUserID)
      sqlCmd.Parameters.AddWithValue("@group_id", rIntGroupID)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objHDP = New HDP()
        objHDP.System_Code = rStrSystemCode
        objHDP.Source_Table_Type = rStrSourceTableType
        objHDP.System_Description = objSystemAccess.System_Description
        objHDP.System_CompanyName = objSystemAccess.System_CompanyName
        objHDP.User_ID = sqlReader.GetInt32(sqlReader.GetOrdinal("intTechnicianID"))
        objHDP.Group_ID = sqlReader.GetInt32(sqlReader.GetOrdinal("intGroupID"))
        If (sqlReader.GetValue(sqlReader.GetOrdinal("ncharGroupName")).Equals(DBNull.Value)) Then
          objHDP.Group_Name = sqlReader.GetInt32(sqlReader.GetOrdinal("intGroupID"))
        Else
          objHDP.Group_Name = sqlReader.GetString(sqlReader.GetOrdinal("ncharGroupName"))
        End If
      End While
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingTechnicianRole"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return objHDP

  End Function

  Public Shared Sub InsertTechnicianGroup(ByVal rObjHDP As HDP, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section inserts/updates user group record.                               ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rObjHDP.System_Code, rObjMessage)

    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))

    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL

      '--- Insert / Update


      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Insert Into tblTechnicianGroupD" & rObjHDP.Source_Table_Type & " ( "
      strSQL = strSQL & "  intTechnicianID, "
      strSQL = strSQL & "  intGroupID) "
      strSQL = strSQL & "Values ( "
      strSQL = strSQL & "  @user_id, "
      strSQL = strSQL & "  @group_id "
      strSQL = strSQL & ") "
      '------------------------------------------------------------------------------------------------


      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()

      sqlCmd.Parameters.AddWithValue("@user_id", rObjHDP.User_ID)
      sqlCmd.Parameters.AddWithValue("@group_id", rObjHDP.Group_ID)
      sqlCmd.ExecuteNonQuery()

      If rObjHDP.Source_Table_Type = "" Then

        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "Insert Into tblTechnicianGroupRequestReceive" & rObjHDP.Source_Table_Type & " ( "
        strSQL = strSQL & "  intTechnicianID, "
        strSQL = strSQL & "  intGroupID) "
        strSQL = strSQL & "Values ( "
        strSQL = strSQL & "  @user_id, "
        strSQL = strSQL & "  @group_id "
        strSQL = strSQL & ") "
        '------------------------------------------------------------------------------------------------


        sqlCmd.CommandText = strSQL
        sqlCmd.Parameters.Clear()

        sqlCmd.Parameters.AddWithValue("@user_id", rObjHDP.User_ID)
        sqlCmd.Parameters.AddWithValue("@group_id", rObjHDP.Group_ID)
        sqlCmd.ExecuteNonQuery()
      End If

      trnSQL.Commit()

    Catch ex As SqlException
      trnSQL.Rollback()
      If (ex.Number = 2627 Or ex.Number = 2601) Then
        rObjMessage.MsgCode = "DuplicationRecordTechnicianGroup"
        rObjMessage.MsgType = "W"
      Else
        rObjMessage.MsgCode = "InsertingUpdatingTechnicianGroup"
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


  Public Shared Sub DeleteTechnicianGroup(ByVal rObjHDP As HDP, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section deletes user group record.                                       ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rObjHDP.System_Code, rObjMessage)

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
      strSQL = strSQL & "Delete From tblTechnicianGroupD" & rObjHDP.Source_Table_Type & " "
      strSQL = strSQL & "Where  intTechnicianID      = @user_id   and "
      strSQL = strSQL & "       (intGroupID          = @group_id  or @group_id is null) "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rObjHDP.Company_Code)
      sqlCmd.Parameters.AddWithValue("@user_id", rObjHDP.User_ID)
      sqlCmd.Parameters.AddWithValue("@group_id", IIf(rObjHDP.Group_ID = 0, DBNull.Value, rObjHDP.Group_ID))
      sqlCmd.ExecuteNonQuery()

      If rObjHDP.Source_Table_Type = "" Then
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "Delete From tblTechnicianGroupRequestReceive" & rObjHDP.Source_Table_Type & " "
        strSQL = strSQL & "Where  intTechnicianID      = @user_id   and "
        strSQL = strSQL & "       (intGroupID          = @group_id  or @group_id is null) "
        '------------------------------------------------------------------------------------------------

        sqlCmd.CommandText = strSQL
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.AddWithValue("@company_code", rObjHDP.Company_Code)
        sqlCmd.Parameters.AddWithValue("@user_id", rObjHDP.User_ID)
        sqlCmd.Parameters.AddWithValue("@group_id", IIf(rObjHDP.Group_ID = 0, DBNull.Value, rObjHDP.Group_ID))
        sqlCmd.ExecuteNonQuery()
      End If

      trnSQL.Commit()

    Catch ex As SqlException
      trnSQL.Rollback()
      rObjMessage.MsgCode = "DeletingTechnicianGroup"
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

#Region "Public Functions (Master List)"

  Public Shared Function GetDepartments(ByVal rStrSystemCode As String, ByVal rStrDepartmentName As String, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of HDP) 'ok

    '-----------------------------------------------------------------------------------------
    '---  1. This section bind user group records.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim objHDP As HDP
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim lstHDP As List(Of HDP) = New List(Of HDP)
    Dim strSQL As String = ""
    Dim i As Integer = 0
    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rStrConnString, rObjMessage)

    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Select intDepartmentID as Code, RTRIM(LTRIM(ncharDepartmentName)) as Description "
      strSQL = strSQL & "From   tblDepartment a "
      strSQL = strSQL & "Where  (ncharDepartmentName like @department_name ) "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@department_name", IIf(rStrDepartmentName = "", DBNull.Value, "%" & rStrDepartmentName & "%"))
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objHDP = New HDP()
        objHDP.System_Code = rStrSystemCode
        objHDP.System_Description = objSystemAccess.System_Description
        objHDP.System_CompanyName = objSystemAccess.System_CompanyName
        objHDP.Department_ID = sqlReader.GetInt32(sqlReader.GetOrdinal("Code"))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Description")).Equals(DBNull.Value)) Then
          objHDP.Department_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Description")).Trim
        End If

        lstHDP.Add(objHDP)
      End While
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingUserDepartments"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return lstHDP

  End Function

  Public Shared Function GetDepartmentList(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject) As DataSet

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
      strSQL = strSQL & "Select intDepartmentID as Code, RTRIM(LTRIM(ncharDepartmentName)) as Description "
      strSQL = strSQL & "From   tblDepartment "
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

  Public Shared Function GetDepartmentCode(ByVal rStrSystemCode As String, ByVal rStrDepartmentName As String, ByRef rObjMessage As MessageObject) As Integer

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master list information.                                   ---
    '-----------------------------------------------------------------------------------------

    Dim dtsThis As DataSet = New DataSet
    'Dim sqlAdapter As SqlDataAdapter
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim strSQL As String = ""
    Dim intDepartmentCode As Integer = 1

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rStrSystemCode, rObjMessage)

    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Select intDepartmentID as Code, RTRIM(LTRIM(ncharDepartmentName)) as Description "
      strSQL = strSQL & "From   tblDepartment "
      strSQL = strSQL & "Where  ncharDepartmentName like @department_name "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@department_name", "%" & rStrDepartmentName & "%")

      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()

        If (sqlReader.GetValue(sqlReader.GetOrdinal("Code")).Equals(DBNull.Value)) Then
          intDepartmentCode = 1
        Else
          intDepartmentCode = sqlReader.GetInt32(sqlReader.GetOrdinal("Code"))
        End If
      End While
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingMasterList"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return intDepartmentCode

  End Function

  Public Shared Function GetLocations(ByVal rStrSystemCode As String, ByVal rStrLocationName As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of HDP) 'ok

    '-----------------------------------------------------------------------------------------
    '---  1. This section bind user group records.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim objHDP As HDP
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim lstHDP As List(Of HDP) = New List(Of HDP)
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
      strSQL = strSQL & "Select intLocationID as Code, RTRIM(LTRIM(ncharLocationName)) as Description "
      strSQL = strSQL & "From   tblLocation as a "
      strSQL = strSQL & "Where  (ncharLocationName like @location_name ) "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@location_name", IIf(rStrLocationName = "", DBNull.Value, "%" & rStrLocationName & "%"))
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objHDP = New HDP()
        objHDP.System_Code = rStrSystemCode
        objHDP.System_Description = objSystemAccess.System_Description
        objHDP.System_CompanyName = objSystemAccess.System_CompanyName
        objHDP.Location_ID = sqlReader.GetInt32(sqlReader.GetOrdinal("Code"))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Description")).Equals(DBNull.Value)) Then
          objHDP.Location_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Description")).Trim
        End If
       
        lstHDP.Add(objHDP)
      End While
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingUserLocations"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return lstHDP

  End Function

  Public Shared Function GetLocationList(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject) As DataSet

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
      strSQL = strSQL & "Select intLocationID as Code, RTRIM(LTRIM(ncharLocationName)) as Description "
      strSQL = strSQL & "From   tblLocation "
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

  Public Shared Function GetSubDepartmentList(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject) As DataSet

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
      strSQL = strSQL & "Select intSubDepartmentID as Code, RTRIM(LTRIM(nvarcharSubDeptName)) as Description "
      strSQL = strSQL & "From   tblSubDepartmentM "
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

  Public Shared Function GetTechnicianGroupList(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject) As DataSet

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
      strSQL = strSQL & "Select intGroupID as Code, RTRIM(LTRIM(ncharGroupName)) as Description "
      strSQL = strSQL & "From   tblTechnicianGroupM "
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

  Public Shared Function GetTechnicianRoleList(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject) As DataSet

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
            strSQL = strSQL & "Select b.intRolesID as Code, RTRIM(LTRIM(b.ncharRoleName)) as Description ,RTRIM(LTRIM(b.nvarcharDescRoles)) as Remark "
            strSQL = strSQL & "From    tblRolesM as b  "
      strSQL = strSQL & "Order  By b.ncharRoleName "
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

#Region "Public Functions (Role)"

  Public Shared Function GetRoleList(ByVal rStrSystemCode As String, ByRef rObjMessage As MessageObject) As DataSet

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
            strSQL = strSQL & "Select intRolesID as Code, RTRIM(LTRIM(ncharRoleName)) as Description ,RTRIM(LTRIM(nvarcharDescRoles)) as Remark "
            strSQL = strSQL & "From   tblRolesM "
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

  Public Shared Function GetRoles(ByVal rStrSystemCode As String, ByVal rStrRoleName As String, ByVal rStrRoleDesc As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of HDP) 'ok

    '-----------------------------------------------------------------------------------------
    '---  1. This section bind user group records.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim objHDP As HDP
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim lstHDP As List(Of HDP) = New List(Of HDP)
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
      strSQL = strSQL & "From   tblRolesM as a "
      strSQL = strSQL & "Where  (a.ncharRoleName      like @role_name or @role_name is null) and "
      strSQL = strSQL & "       (a.nvarcharDescRoles  like @role_desc or @role_desc is null)  "
      strSQL = strSQL & "Order  By " & HDPDB.GetRoleTableSortBy(rStrSort) & " "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@role_name", IIf(rStrRoleName = "", DBNull.Value, "%" & rStrRoleName & "%"))
      sqlCmd.Parameters.AddWithValue("@role_desc", IIf(rStrRoleDesc = "", DBNull.Value, "%" & rStrRoleDesc & "%"))
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objHDP = New HDP()
        objHDP.System_Code = rStrSystemCode
        objHDP.System_Description = objSystemAccess.System_Description
        objHDP.System_CompanyName = objSystemAccess.System_CompanyName
        objHDP.Role_ID = sqlReader.GetInt32(sqlReader.GetOrdinal("intRolesID"))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ncharRoleName")).Equals(DBNull.Value)) Then
          objHDP.Role_Name = sqlReader.GetString(sqlReader.GetOrdinal("ncharRoleName")).Trim
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("nvarcharDescRoles")).Equals(DBNull.Value)) Then
          objHDP.Role_Desc = sqlReader.GetString(sqlReader.GetOrdinal("nvarcharDescRoles"))
        End If
        lstHDP.Add(objHDP)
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

    Return lstHDP

  End Function

  Public Shared Function GetRole(ByVal rStrSystemCode As String, ByVal rIntRoleID As Integer, ByRef rObjMessage As MessageObject) As HDP

    '-----------------------------------------------------------------------------------------
    '---  1. This section bind user group record.                                         ---
    '-----------------------------------------------------------------------------------------

    Dim objHDP As HDP = New HDP()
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
      strSQL = strSQL & "Select a.*, b.bitRequestView, b.bitRequestAdd, b.bitRequestEdit, b.bitRequestDelete,  "
      strSQL = strSQL & "       b.bitSolutionView, b.bitSolutionAdd, b.bitSolutionEdit, b.bitSolutionDelete,  "
      strSQL = strSQL & "       b.bitReportView, b.bitReportAdd, b.bitReportEdit, b.bitReportDelete,  "
      strSQL = strSQL & "       b.ncharTechnicianView, b.bitGlobalView, b.bitCoordinator "
      strSQL = strSQL & "From   tblRolesM as a "
      strSQL = strSQL & "         Left Join tblRolesD as b on a.intRolesID = b.intRoleID "
      strSQL = strSQL & "Where  (a.intRolesID = @role_id ) "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@role_id", rIntRoleID)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objHDP = New HDP()
        objHDP.System_Code = rStrSystemCode
        objHDP.System_Description = objSystemAccess.System_Description
        objHDP.System_CompanyName = objSystemAccess.System_CompanyName
        objHDP.Role_ID = sqlReader.GetInt32(sqlReader.GetOrdinal("intRolesID"))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ncharRoleName")).Equals(DBNull.Value)) Then
          objHDP.Role_Name = sqlReader.GetString(sqlReader.GetOrdinal("ncharRoleName")).Trim
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("nvarcharDescRoles")).Equals(DBNull.Value)) Then
          objHDP.Role_Desc = sqlReader.GetString(sqlReader.GetOrdinal("nvarcharDescRoles")).Trim
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("bitRequestView")).Equals(DBNull.Value)) Then
          objHDP.Role_Request_View = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitRequestView"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("bitRequestAdd")).Equals(DBNull.Value)) Then
          objHDP.Role_Request_Add = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitRequestAdd"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("bitRequestEdit")).Equals(DBNull.Value)) Then
          objHDP.Role_Request_Edit = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitRequestEdit"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("bitRequestDelete")).Equals(DBNull.Value)) Then
          objHDP.Role_Request_Delete = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitRequestDelete"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("bitSolutionView")).Equals(DBNull.Value)) Then
          objHDP.Role_Solution_View = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitSolutionView"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("bitRequestAdd")).Equals(DBNull.Value)) Then
          objHDP.Role_Solution_Add = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitSolutionAdd"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("bitSolutionEdit")).Equals(DBNull.Value)) Then
          objHDP.Role_Solution_Edit = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitSolutionEdit"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("bitSolutionDelete")).Equals(DBNull.Value)) Then
          objHDP.Role_Solution_Delete = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitSolutionDelete"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("bitReportView")).Equals(DBNull.Value)) Then
          objHDP.Role_Report_View = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitReportView"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("bitRequestAdd")).Equals(DBNull.Value)) Then
          objHDP.Role_Report_Add = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitReportAdd"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("bitReportEdit")).Equals(DBNull.Value)) Then
          objHDP.Role_Report_Edit = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitReportEdit"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("bitReportDelete")).Equals(DBNull.Value)) Then
          objHDP.Role_Report_Delete = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitReportDelete"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ncharTechnicianView")).Equals(DBNull.Value)) Then
          objHDP.Role_Technician_View = sqlReader.GetString(sqlReader.GetOrdinal("ncharTechnicianView")).Trim
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("bitGlobalView")).Equals(DBNull.Value)) Then
          objHDP.Role_Global_View = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitGlobalView"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("bitCoordinator")).Equals(DBNull.Value)) Then
          objHDP.Role_Coordinator = sqlReader.GetBoolean(sqlReader.GetOrdinal("bitCoordinator"))
        End If
      End While
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingUserRole"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return objHDP

  End Function

  Public Shared Sub InsertUpdateRole(ByVal rObjHDP As HDP, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section inserts/updates server record.                                  ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""
    Dim sqlReader As SqlDataReader

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rObjHDP.System_Code, rObjMessage)
    rObjHDP.System_Description = objSystemAccess.System_Description
    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction()

    Try
      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL


      '--- Insert / Update

      If (rObjHDP.Action = "INSERT") Then 'INSERT
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "INSERT INTO tblRolesM("
        strSQL = strSQL & "  ncharRoleName, "
        strSQL = strSQL & "  nvarcharDescRoles "
        strSQL = strSQL & ") "
        strSQL = strSQL & "VALUES ("
        strSQL = strSQL & "  @role_name, "
        strSQL = strSQL & "  @role_desc "
        strSQL = strSQL & ")"

        sqlCmd.CommandText = strSQL

        '------------------------------------------------------------------------------------------------

      Else 'UPDATE
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "UPDATE tblRolesM "
        strSQL = strSQL & "SET    ncharRoleName           = @role_name, "
        strSQL = strSQL & "       nvarcharDescRoles       = @role_desc "
        strSQL = strSQL & "WHERE  intRolesID               = @role_id "

        sqlCmd.CommandText = strSQL
        '------------------------------------------------------------------------------------------------
      End If

      sqlCmd.Parameters.Clear()

      sqlCmd.Parameters.AddWithValue("@role_id", rObjHDP.Role_ID)
      sqlCmd.Parameters.AddWithValue("@role_name", rObjHDP.Role_Name)
      If Trim(rObjHDP.Role_Desc).Length <= 0 Then
        sqlCmd.Parameters.AddWithValue("@role_desc", DBNull.Value)
      Else
        sqlCmd.Parameters.AddWithValue("@role_desc", rObjHDP.Role_Desc)
      End If

      sqlCmd.ExecuteNonQuery()


      If (rObjHDP.Action = "INSERT") Then 'INSERT

        strSQL = ""
        strSQL = " Select coalesce(MAX(intRolesID), 0) as intRolesID FROM tblRolesM"
        sqlCmd.CommandText = strSQL
        sqlCmd.Parameters.Clear()
        sqlReader = sqlCmd.ExecuteReader()
        If sqlReader.Read = True Then
          rObjHDP.Role_ID = sqlReader.GetInt32(sqlReader.GetOrdinal("intRolesID"))
        End If
        sqlReader.Close()

        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "INSERT INTO tblRolesD("
        strSQL = strSQL & "  intRoleID, "
        strSQL = strSQL & "  bitRequestView, "
        strSQL = strSQL & "  bitRequestAdd, "
        strSQL = strSQL & "  bitRequestEdit, "
        strSQL = strSQL & "  bitRequestDelete, "
        strSQL = strSQL & "  bitSolutionView, "
        strSQL = strSQL & "  bitSolutionAdd, "
        strSQL = strSQL & "  bitSolutionEdit, "
        strSQL = strSQL & "  bitSolutionDelete, "
        strSQL = strSQL & "  bitReportView, "
        strSQL = strSQL & "  bitReportAdd, "
        strSQL = strSQL & "  bitReportEdit, "
        strSQL = strSQL & "  bitReportDelete, "
        strSQL = strSQL & "  ncharTechnicianView, "
        strSQL = strSQL & "  bitGlobalView, "
        strSQL = strSQL & "  bitCoordinator "
        strSQL = strSQL & ") "
        strSQL = strSQL & "VALUES ("
        strSQL = strSQL & "  @role_id, "
        strSQL = strSQL & "  @request_view, "
        strSQL = strSQL & "  @request_add, "
        strSQL = strSQL & "  @request_edit, "
        strSQL = strSQL & "  @request_delete, "
        strSQL = strSQL & "  @solution_view, "
        strSQL = strSQL & "  @solution_add, "
        strSQL = strSQL & "  @solution_edit, "
        strSQL = strSQL & "  @solution_delete, "
        strSQL = strSQL & "  @report_view, "
        strSQL = strSQL & "  @report_add, "
        strSQL = strSQL & "  @report_edit, "
        strSQL = strSQL & "  @report_delete, "
        strSQL = strSQL & "  @technician_view, "
        strSQL = strSQL & "  @global_view, "
        strSQL = strSQL & "  @coordinator "
        strSQL = strSQL & ")"

        sqlCmd.CommandText = strSQL

        '------------------------------------------------------------------------------------------------

      Else 'UPDATE
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "UPDATE tblRolesD "
        strSQL = strSQL & "SET    bitRequestView               = @request_view, "
        strSQL = strSQL & "       bitRequestAdd                = @request_add, "
        strSQL = strSQL & "       bitRequestEdit               = @request_edit, "
        strSQL = strSQL & "       bitRequestDelete             = @request_delete, "
        strSQL = strSQL & "       bitSolutionView              = @solution_view, "
        strSQL = strSQL & "       bitSolutionAdd               = @solution_add, "
        strSQL = strSQL & "       bitSolutionEdit              = @solution_edit, "
        strSQL = strSQL & "       bitSolutionDelete            = @solution_delete, "
        strSQL = strSQL & "       bitReportView                = @report_view, "
        strSQL = strSQL & "       bitReportAdd                 = @report_add, "
        strSQL = strSQL & "       bitReportEdit                = @report_edit, "
        strSQL = strSQL & "       bitReportDelete              = @report_delete, "
        strSQL = strSQL & "       ncharTechnicianView          = @technician_view, "
        strSQL = strSQL & "       bitGlobalView                = @global_view, "
        strSQL = strSQL & "       bitCoordinator               = @coordinator "
        strSQL = strSQL & "WHERE  intRoleID                    = @role_id "

        sqlCmd.CommandText = strSQL
        '------------------------------------------------------------------------------------------------
      End If

      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@role_id", rObjHDP.Role_ID)
      ' Request
      sqlCmd.Parameters.AddWithValue("@request_view", rObjHDP.Role_Request_View)
      sqlCmd.Parameters.AddWithValue("@request_add", rObjHDP.Role_Request_Add)
      sqlCmd.Parameters.AddWithValue("@request_edit", rObjHDP.Role_Request_Edit)
      sqlCmd.Parameters.AddWithValue("@request_delete", rObjHDP.Role_Request_Delete)
      ' Solution
      sqlCmd.Parameters.AddWithValue("@solution_view", rObjHDP.Role_Solution_View)
      sqlCmd.Parameters.AddWithValue("@solution_add", rObjHDP.Role_Solution_Add)
      sqlCmd.Parameters.AddWithValue("@solution_edit", rObjHDP.Role_Solution_Edit)
      sqlCmd.Parameters.AddWithValue("@solution_delete", rObjHDP.Role_Solution_Delete)
      ' Report
      sqlCmd.Parameters.AddWithValue("@report_view", rObjHDP.Role_Report_View)
      sqlCmd.Parameters.AddWithValue("@report_add", rObjHDP.Role_Report_Add)
      sqlCmd.Parameters.AddWithValue("@report_edit", rObjHDP.Role_Report_Edit)
      sqlCmd.Parameters.AddWithValue("@report_delete", rObjHDP.Role_Report_Delete)

      sqlCmd.Parameters.AddWithValue("@technician_view", rObjHDP.Role_Technician_View)
      sqlCmd.Parameters.AddWithValue("@global_view", rObjHDP.Role_Global_View)
      sqlCmd.Parameters.AddWithValue("@coordinator", rObjHDP.Role_Coordinator)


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
    rObjMessage.ReturnKey = rObjHDP.Role_ID
  End Sub

  Public Shared Sub DeleteRole(ByVal rObjHDP As HDP, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section inserts/updates server record.                                  ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(rObjHDP.System_Code, rObjMessage)
    rObjHDP.System_Description = objSystemAccess.System_Description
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
      strSQL = strSQL & "DELETE tblRolesD "
      strSQL = strSQL & "WHERE  intRoleID               = @intRoleID "

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()

      sqlCmd.Parameters.AddWithValue("@intRoleID", rObjHDP.Role_ID)

      strSQL = ""
      strSQL = strSQL & "DELETE tblRolesM "
      strSQL = strSQL & "WHERE  intRolesID               = @intRoleID "

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()

      sqlCmd.Parameters.AddWithValue("@intRoleID", rObjHDP.Role_ID)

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

End Class
