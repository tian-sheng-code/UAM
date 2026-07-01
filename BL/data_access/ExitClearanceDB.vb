Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Xml


Public Class ExitClearanceDB

#Region "Private Functions"

    Private Shared Function GetRequestExitClearanceSortBy(ByVal rStrSort As String) As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section sets sorting setting for Server List.                             ---
        '-----------------------------------------------------------------------------------------
        Select Case LCase(rStrSort)
            Case "exitclerance_refno"
                Return "a.ExitClearance_RefNo"
            Case "exitclerance_refno desc"
                Return "a.ExitClearance_RefNo Desc"
            Case "employee_id"
                Return "a.Emp_ID"
            Case "employee_id desc"
                Return "a.Emp_ID Desc"
            Case "employee_name"
                Return "b.Emp_Name"
            Case "employee_name desc"
                Return "b.Emp_Name Desc"
            Case "lastphysicalday_date"
                Return "a.lastphysicalday_date"
            Case "lastphysicalday_date desc"
                Return "a.lastphysicalday_date Desc"
            Case "reportingto_name"
                Return "c.Emp_Name"
            Case "reportingto_name desc"
                Return "c.Emp_Name Desc"
            Case "hod_name"
                Return "d.Emp_Name"
            Case "hod_name desc"
                Return "d.Emp_Name Desc"
            Case Else
                Return "a.Emp_ID Desc"
        End Select

    End Function


    'Private Shared Function GetRequestItemDetailTableSortBy(ByVal rStrSort As String) As String

    '  '-----------------------------------------------------------------------------------------
    '  '---  1. This section sets sorting setting for Server List.                             ---
    '  '-----------------------------------------------------------------------------------------
    '  Select Case LCase(rStrSort)
    '    Case "description"
    '      Return "a.Description"
    '    Case "description desc"
    '      Return "a.Description Desc"
    '    Case Else
    '      Return "a.Sequence asc, a.Description asc"
    '  End Select

    'End Function
#End Region
#Region "Public Functions (Exit Clearance Head)"

    Public Shared Function GetExitClearance(ByVal rStrCompanyCode As String, ByVal rStrExitClearanceSysNo As String, ByRef rObjMessage As MessageObject) As ExitClearance

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a Request                                           ---
        '-----------------------------------------------------------------------------------------

        Dim objExitClearance As ExitClearance = Nothing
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
            strSQL = strSQL & "Select a.*, b.Emp_Name, b.Reporting_To, c.Emp_Name as ReportingTo_Name, b.HOD_ID, d.Emp_Name as HOD_Name, f.OrgStruct_Description, g.Dept_Description "
            strSQL = strSQL & "From   ExitClearance_Head a "
            strSQL = strSQL & "Left Join Employee_Head as b on a.Company_Code = b.Company_Code and b.Emp_ID = a.Emp_ID "
            strSQL = strSQL & "Left Join Employee_Head as c on c.Company_Code = b.Company_Code and b.Reporting_To = c.Emp_ID "
            strSQL = strSQL & "Left Join Employee_Head as d on d.Company_Code = b.Company_Code and b.HOD_ID = d.Emp_ID "
            strSQL = strSQL & "Left Join OrgStruct_Head as f on f.Company_Code = b.Company_Code and b.OrgStruct_Code = f.OrgStruct_Code "
            strSQL = strSQL & "Left Join OrgStruct_Dept as g on g.Company_Code = b.Company_Code and b.OrgStruct_Code = g.OrgStruct_Code and b.Dept_Code = g.Dept_Code "
            strSQL = strSQL & "Where  (a.Company_Code   = @company_code) and "
            strSQL = strSQL & "       (a.ExitClearance_SysNo  = @exitclearance_sysno) "
            strSQL = strSQL & "       and (EXISTS(select 1 from User_ItemProvider where Company_Code = a.Company_Code and user_id = @userid) OR "
            strSQL = strSQL & "         (NOT EXISTS(select 1 from User_ItemProvider where Company_Code = a.Company_Code and user_id =@userid) "
            strSQL = strSQL & "           AND (b.Reporting_To =@userid or Exists (select 1 From Requester_Delegation  "
            strSQL = strSQL & "             Where Company_Code = a.Company_Code and Delegatee_ID = @userid and Requester_ID = b.Reporting_To "
            strSQL = strSQL & "                 and GETDATE()  between Delegate_Period_From and Delegate_Period_To ))) OR "
            strSQL = strSQL & "         (NOT EXISTS(select 1 from User_ItemProvider where Company_Code = a.Company_Code and user_id =@userid) "
            strSQL = strSQL & "           AND (b.HOD_ID =@userid or Exists (select 1 From Requester_Delegation  "
            strSQL = strSQL & "             Where Company_Code = a.Company_Code and Delegatee_ID = @userid and Requester_ID = b.HOD_ID "
            strSQL = strSQL & "                 and GETDATE()  between Delegate_Period_From and Delegate_Period_To ))) "
            strSQL = strSQL & "           OR EXISTS(Select 1 from User_Group where USER_ID = @userid and Group_Code = @HRGroup) "
            strSQL = strSQL & "          ) "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rStrCompanyCode
            sqlCmd.Parameters.Add("@exitclearance_sysno", SqlDbType.VarChar).Value = rStrExitClearanceSysNo
            sqlCmd.Parameters.Add("@userid", SqlDbType.VarChar).Value = GeneralManager.GetCurrentUserID
            sqlCmd.Parameters.Add("@HRGroup", SqlDbType.VarChar).Value = GeneralManager.GetGroupHR
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)
            'Using AppMonLogging.StepWithProfiler("ExitClearanceManager", "GetExitClearance", sqlCmd.Parameters, sqlCmd.CommandText)
            '    sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)
            'End Using



            While sqlReader.Read()
                objExitClearance = New ExitClearance()
                objExitClearance.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objExitClearance.ExitClearance_SysNo = sqlReader.GetString(sqlReader.GetOrdinal("ExitClearance_SysNo"))
                objExitClearance.ExitClearance_RefNo = sqlReader.GetString(sqlReader.GetOrdinal("ExitClearance_RefNo"))
                objExitClearance.Employee_ID = sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID"))
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Emp_Name")).Equals(DBNull.Value)) Then
                    objExitClearance.Employee_Name = sqlReader.GetString(sqlReader.GetOrdinal("Emp_Name"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ReportingTo_Name")).Equals(DBNull.Value)) Then
                    objExitClearance.ReportingTo_Name = sqlReader.GetString(sqlReader.GetOrdinal("ReportingTo_Name"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Reporting_To")).Equals(DBNull.Value)) Then
                    objExitClearance.ReportingTo_ID = sqlReader.GetString(sqlReader.GetOrdinal("Reporting_To"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("HOD_Name")).Equals(DBNull.Value)) Then
                    objExitClearance.HOD_Name = sqlReader.GetString(sqlReader.GetOrdinal("HOD_Name"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("HOD_ID")).Equals(DBNull.Value)) Then
                    objExitClearance.HOD_ID = sqlReader.GetString(sqlReader.GetOrdinal("HOD_ID"))
                End If

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("LastPhysicalDay_Date")).Equals(DBNull.Value)) Then
                    objExitClearance.LastPhysicalDay_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("LastPhysicalDay_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("LastOfficialDay_Date")).Equals(DBNull.Value)) Then
                    objExitClearance.LastOfficialDay_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("LastOfficialDay_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
                End If

                objExitClearance.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
                If objExitClearance.Status = GeneralManager.GetYesCode Then
                    objExitClearance.Status_Desc = Resources.Caption.Clear.ToUpper()
                Else
                    objExitClearance.Status_Desc = Resources.Caption.Pending.ToUpper()
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("OrgStruct_Description")).Equals(DBNull.Value)) Then
                    objExitClearance.Company_Name = sqlReader.GetString(sqlReader.GetOrdinal("OrgStruct_Description"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Dept_Description")).Equals(DBNull.Value)) Then
                    objExitClearance.Department = sqlReader.GetString(sqlReader.GetOrdinal("Dept_Description"))
                End If

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Forwarded_Email")).Equals(DBNull.Value)) Then
                    objExitClearance.Forwarded_Email = sqlReader.GetString(sqlReader.GetOrdinal("Forwarded_Email"))
                End If

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Forwarded_Until")).Equals(DBNull.Value)) Then
                    objExitClearance.Forwarded_Until = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Forwarded_Until")), GeneralManager.GetDateTimeEntryFormatConfig)
                End If

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Forwarded_From")).Equals(DBNull.Value)) Then
                    objExitClearance.Forwarded_From = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Forwarded_From")), GeneralManager.GetDateTimeEntryFormatConfig)
                End If

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("IT_Forwarded_Email")).Equals(DBNull.Value)) Then
                    objExitClearance.IT_Forwarded_Email = sqlReader.GetString(sqlReader.GetOrdinal("IT_Forwarded_Email"))
                End If

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("IT_Forwarded_Until")).Equals(DBNull.Value)) Then
                    objExitClearance.IT_Forwarded_Until = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("IT_Forwarded_Until")), GeneralManager.GetDateTimeEntryFormatConfig)
                End If

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("IT_Forwarded_From")).Equals(DBNull.Value)) Then
                    objExitClearance.IT_Forwarded_From = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("IT_Forwarded_From")), GeneralManager.GetDateTimeEntryFormatConfig)
                End If

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Replacement_ID")).Equals(DBNull.Value)) Then
                    objExitClearance.Replacement_ID = sqlReader.GetString(sqlReader.GetOrdinal("Replacement_ID"))
                End If

                objExitClearance.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
                If (sqlReader.GetValue(sqlReader.GetOrdinal("Creation_Date")).Equals(DBNull.Value)) Then
                    objExitClearance.Creation_Date = ""
                Else
                    objExitClearance.Creation_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date")), GeneralManager.GetDateTimeReadOnlyFormatConfig)
                End If
                objExitClearance.LastUpdated_By = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
                If (sqlReader.GetValue(sqlReader.GetOrdinal("LastUpdated_Date")).Equals(DBNull.Value)) Then
                    objExitClearance.LastUpdated_Date = ""
                Else
                    objExitClearance.LastUpdated_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("LastUpdated_Date")), GeneralManager.GetDateTimeReadOnlyFormatConfig)
                End If
            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GetExitClearance"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return objExitClearance

    End Function

    Public Shared Function GetExitClearances(ByVal rStrCompanyCode As String, ByVal rStrEmployeeID As String, ByVal rStrEmployeeName As String,
                                            ByVal rStrCompanyName As String, ByVal rStrDepartmentName As String,
                                            ByVal rStrReportingToName As String, ByVal rStrHODName As String,
                                            ByVal rStrStatusDesc As String, ByVal rStrDateFrom As String, ByVal rStrDateTo As String,
                                            ByVal rStrSort As String, ByRef rObjMessage As MessageObject, Optional connstr As String = "") As List(Of ExitClearance)

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds Exit Clearance.                                           ---
        '-----------------------------------------------------------------------------------------
        Dim lstExitClearance As List(Of ExitClearance) = New List(Of ExitClearance)
        Dim objExitClearance As ExitClearance = Nothing
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim strSQL As String = ""


        If (String.IsNullOrEmpty(connstr)) Then
            conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        Else
            conSQL = New SqlConnection(connstr)
        End If

        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = <string> 
      SELECT * FROM (
        Select a.Company_Code, a.ExitClearance_SysNo, a.ExitClearance_RefNo, a.LastPhysicalday_Date, a.LastOfficialday_Date,b.Joined_Date, b.Designation, a.Emp_ID, 
        b.Emp_Name, c.Emp_Name as ReportingTo_Name, d.Emp_Name as HOD_Name, a.Status as ExitClearance_Status, 
        e.Description as ExitClearance_Status_Desc, f.OrgStruct_Description, g.Dept_Description, 
        a.Created_By, a.Creation_Date, a.LastUpdated_By, a.LastUpdated_Date, b.ExitClearance_ReminderDate, 
        (Select ISNULL(status,'Y') From ExitClearance_Remark Where Company_code = a.Company_Code and ExitClearance_Sysno = a.ExitClearance_Sysno and ExitClearanceHandler_Code = @SupervisorCode) as SupervisorStatus,
        (Select ISNULL(status,'Y') From ExitClearance_Remark Where Company_code = a.Company_Code and ExitClearance_Sysno = a.ExitClearance_Sysno and ExitClearanceHandler_Code = @ITCode) as ITStatus, 
        CorsecStatus = CASE WHEN (Select count(ExitClearance_SysNo) From ExitClearance_Remark Where Company_code = a.Company_Code and ExitClearance_Sysno = a.ExitClearance_Sysno and ISNULL(status,'Y') = 'N' and ExitClearanceHandler_Code like @CorsecCode) > 0 THEN 'N' ELSE 'Y' END,
        (Select ISNULL(status,'Y') From ExitClearance_Remark Where Company_code = a.Company_Code and ExitClearance_Sysno = a.ExitClearance_Sysno and ExitClearanceHandler_Code = @AdminCode) as AdminStatus,
        (Select ISNULL(status,'Y') From ExitClearance_Remark Where Company_code = a.Company_Code and ExitClearance_Sysno = a.ExitClearance_Sysno and ExitClearanceHandler_Code = @HRCode) as HRStatus 
        From ExitClearance_Head as a 
          Left Join Employee_Head as b on a.Company_Code = b.Company_Code and b.Emp_ID = a.Emp_ID 
          Left Join Employee_Head as c on c.Company_Code = b.Company_Code and b.Reporting_To = c.Emp_ID 
          Left Join Employee_Head as d on d.Company_Code = b.Company_Code and b.HOD_ID = d.Emp_ID 
          Left Join SYS_ExitClearanceHeadStatus as e on e.Company_Code = a.Company_Code and a.Status = e.Code and e.Culture_Code = @culture_code 
          Left Join OrgStruct_Head as f on f.Company_Code = b.Company_Code and b.OrgStruct_Code = f.OrgStruct_Code 
          Left Join OrgStruct_Dept as g on g.Company_Code = b.Company_Code and b.OrgStruct_Code = g.OrgStruct_Code and b.Dept_Code = g.Dept_Code 
        Where  (a.Company_Code        = @company_code) and 
          (a.Emp_ID                   like @emp_id or @emp_id is null) and 
          (b.Emp_Name                 like @emp_name or @emp_name is null) and 
          (f.OrgStruct_Description    like @orgstruct_desc or @orgstruct_desc is null) and 
          (g.Dept_Description         like @dep_desc or @dep_desc is null) and 
          (c.Emp_Name                 like @reportingto_name or @reportingto_name is null) and 
          (d.Emp_Name                 like @hod_name or @hod_name is null) and 
          (a.LastPhysicalday_Date     >= @date_from or @date_from  is null) and 
          (@date_to >= a.LastPhysicalday_Date or @date_to  is null) and  
          (a.Status                   = @status or @status is null) and 
          (EXISTS(select 1 from User_ItemProvider where Company_Code = a.Company_Code and user_id = @userid)  
            OR (NOT EXISTS(select 1 from User_ItemProvider where Company_Code = a.Company_Code and user_id =@userid) AND 
				(b.Reporting_To =@userid OR EXISTS (select 1 From Requester_Delegation Where Company_Code = a.Company_Code And Delegatee_ID = @userid And Requester_ID = b.Reporting_To And GETDATE()  between Delegate_Period_From and Delegate_Period_To)))  
            OR (NOT EXISTS(select 1 from User_ItemProvider where Company_Code = a.Company_Code And user_id =@userid) AND 
				(b.HOD_ID =@userid OR EXISTS (select 1 From Requester_Delegation Where Company_Code = a.Company_Code And Delegatee_ID = @userid And Requester_ID = b.HOD_ID And GETDATE()  between Delegate_Period_From and Delegate_Period_To ))) 
            OR EXISTS(Select 1 from User_Group where USER_ID = @userid And Group_Code = @HRGroup) 
            OR EXISTS(Select 1 from User_Group where USER_ID = @userid and Group_Code = @AllModulesGroup) 
         ) 
      ) as a
      </string>.Value()
            strSQL = strSQL & "Order by  " & GetRequestExitClearanceSortBy(rStrSort)

            '------------------------------------------------------------------------------------------------
            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()

            sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rStrCompanyCode
            sqlCmd.Parameters.Add("@emp_id", SqlDbType.VarChar).Value = IIf(rStrEmployeeID = "", DBNull.Value, "%" & rStrEmployeeID & "%")
            sqlCmd.Parameters.AddWithValue("@emp_name", IIf(rStrEmployeeName = "", DBNull.Value, "%" & rStrEmployeeName & "%"))
            sqlCmd.Parameters.AddWithValue("@orgstruct_desc", IIf(rStrCompanyName = "", DBNull.Value, "%" & rStrCompanyName & "%"))
            sqlCmd.Parameters.AddWithValue("@dep_desc", IIf(rStrDepartmentName = "", DBNull.Value, "%" & rStrDepartmentName & "%"))
            sqlCmd.Parameters.AddWithValue("@reportingto_name", IIf(rStrReportingToName = "", DBNull.Value, "%" & rStrReportingToName & "%"))
            sqlCmd.Parameters.AddWithValue("@hod_name", IIf(rStrHODName = "", DBNull.Value, "%" & rStrHODName & "%"))
            sqlCmd.Parameters.AddWithValue("@date_from", IIf(rStrDateFrom = "", DBNull.Value, rStrDateFrom))
            sqlCmd.Parameters.AddWithValue("@date_to", IIf(rStrDateTo = "", DBNull.Value, rStrDateTo))
            sqlCmd.Parameters.AddWithValue("@status", IIf(rStrStatusDesc = "", DBNull.Value, rStrStatusDesc))
            sqlCmd.Parameters.Add("@SupervisorCode", SqlDbType.VarChar).Value = GeneralManager.GetExitClearanceHandlerSupervisor
            sqlCmd.Parameters.Add("@ITCode", SqlDbType.VarChar).Value = GeneralManager.GetItemProviderITCode

            sqlCmd.Parameters.AddWithValue("@CorsecCode", "%" & GeneralManager.GetItemProviderCorporateSecretaryCode & "%")
            sqlCmd.Parameters.Add("@AdminCode", SqlDbType.VarChar).Value = GeneralManager.GetExitClearanceHandlerAdmin
            sqlCmd.Parameters.Add("@HRCode", SqlDbType.VarChar).Value = GeneralManager.GetExitClearanceHandlerHR
            sqlCmd.Parameters.Add("@HRGroup", SqlDbType.VarChar).Value = GeneralManager.GetGroupHR
            sqlCmd.Parameters.Add("@AllModulesGroup", SqlDbType.VarChar).Value = GeneralManager.GetGroupAllModules
            sqlCmd.Parameters.Add("@userid", SqlDbType.VarChar).Value = GeneralManager.GetCurrentUserID
            sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()

                objExitClearance = New ExitClearance()
                objExitClearance.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ExitClearance_SysNo")).Equals(DBNull.Value)) Then
                    objExitClearance.ExitClearance_SysNo = sqlReader.GetString(sqlReader.GetOrdinal("ExitClearance_SysNo"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ExitClearance_RefNo")).Equals(DBNull.Value)) Then
                    objExitClearance.ExitClearance_RefNo = sqlReader.GetString(sqlReader.GetOrdinal("ExitClearance_RefNo"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("LastPhysicalDay_Date")).Equals(DBNull.Value)) Then
                    objExitClearance.LastPhysicalDay_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("LastPhysicalDay_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("LastOfficialDay_Date")).Equals(DBNull.Value)) Then
                    objExitClearance.LastOfficialDay_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("LastOfficialDay_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Joined_Date")).Equals(DBNull.Value)) Then
                    objExitClearance.Joined_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Joined_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Designation")).Equals(DBNull.Value)) Then
                    objExitClearance.Designation = sqlReader.GetString(sqlReader.GetOrdinal("Designation"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("OrgStruct_Description")).Equals(DBNull.Value)) Then
                    objExitClearance.Company_Name = sqlReader.GetString(sqlReader.GetOrdinal("OrgStruct_Description"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Emp_ID")).Equals(DBNull.Value)) Then
                    objExitClearance.Employee_ID = sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Emp_Name")).Equals(DBNull.Value)) Then
                    objExitClearance.Employee_Name = sqlReader.GetString(sqlReader.GetOrdinal("Emp_Name"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ReportingTo_Name")).Equals(DBNull.Value)) Then
                    objExitClearance.ReportingTo_Name = sqlReader.GetString(sqlReader.GetOrdinal("ReportingTo_Name"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("HOD_Name")).Equals(DBNull.Value)) Then
                    objExitClearance.HOD_Name = sqlReader.GetString(sqlReader.GetOrdinal("HOD_Name"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ExitClearance_Status")).Equals(DBNull.Value)) Then
                    objExitClearance.Status = sqlReader.GetString(sqlReader.GetOrdinal("ExitClearance_Status"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ExitClearance_Status_Desc")).Equals(DBNull.Value)) Then
                    objExitClearance.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("ExitClearance_Status_Desc"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Created_By")).Equals(DBNull.Value)) Then
                    objExitClearance.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Creation_Date")).Equals(DBNull.Value)) Then
                    objExitClearance.Creation_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date")), GeneralManager.GetDateTimeReadOnlyFormatConfig)
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("LastUpdated_By")).Equals(DBNull.Value)) Then
                    objExitClearance.LastUpdated_By = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("LastUpdated_Date")).Equals(DBNull.Value)) Then
                    objExitClearance.LastUpdated_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("LastUpdated_Date")), GeneralManager.GetDateTimeReadOnlyFormatConfig)
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("SupervisorStatus")).Equals(DBNull.Value)) Then
                    If sqlReader.GetString(sqlReader.GetOrdinal("SupervisorStatus")) = GeneralManager.GetYesCode Then
                        objExitClearance.Supervisor_Status = Resources.Caption.Clear.ToUpper()
                    Else
                        objExitClearance.Supervisor_Status = Resources.Caption.Pending.ToUpper()
                    End If
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ITStatus")).Equals(DBNull.Value)) Then
                    If sqlReader.GetString(sqlReader.GetOrdinal("ITStatus")) = GeneralManager.GetYesCode Then
                        objExitClearance.IT_Status = Resources.Caption.Clear.ToUpper()
                    Else
                        objExitClearance.IT_Status = Resources.Caption.Pending.ToUpper()
                    End If
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("CorsecStatus")).Equals(DBNull.Value)) Then
                    If sqlReader.GetString(sqlReader.GetOrdinal("CorsecStatus")) = GeneralManager.GetYesCode Then
                        objExitClearance.Corsec_Status = Resources.Caption.Clear.ToUpper()
                    Else
                        objExitClearance.Corsec_Status = Resources.Caption.Pending.ToUpper()
                    End If
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("AdminStatus")).Equals(DBNull.Value)) Then
                    If sqlReader.GetString(sqlReader.GetOrdinal("AdminStatus")) = GeneralManager.GetYesCode Then
                        objExitClearance.Admin_Status = Resources.Caption.Clear.ToUpper()
                    Else
                        objExitClearance.Admin_Status = Resources.Caption.Pending.ToUpper()
                    End If
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("HRStatus")).Equals(DBNull.Value)) Then
                    If sqlReader.GetString(sqlReader.GetOrdinal("HRStatus")) = GeneralManager.GetYesCode Then
                        objExitClearance.HR_Status = Resources.Caption.Clear.ToUpper()
                    Else
                        objExitClearance.HR_Status = Resources.Caption.Pending.ToUpper()
                    End If
                End If
                lstExitClearance.Add(objExitClearance)
            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GetExitClearances"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return lstExitClearance

    End Function

    Public Shared Function GetExitClearancesAfterPhysicalLastDate(ByVal rStrDate As String, ByRef rObjMessage As MessageObject) As List(Of ExitClearance)

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns pending Exit Clearances after employee's physical last date. 
        '-----------------------------------------------------------------------------------------
        Dim lstExitClearance As List(Of ExitClearance) = New List(Of ExitClearance)
        Dim objExitClearance As ExitClearance = Nothing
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
            strSQL = <string> 
      SELECT * FROM (
        Select a.Company_Code, a.ExitClearance_SysNo, a.ExitClearance_RefNo, a.LastPhysicalday_Date, a.LastOfficialday_Date, a.Emp_ID , 
        b.Emp_Name, c.Emp_Name as ReportingTo_Name, d.Emp_Name as HOD_Name, a.Status as ExitClearance_Status, 
        e.Description as ExitClearance_Status_Desc, f.OrgStruct_Description, g.Dept_Description, 
        a.Created_By, a.Creation_Date, a.LastUpdated_By, a.LastUpdated_Date, b.ExitClearance_ReminderDate, 
        (Select ISNULL(status,'Y') From ExitClearance_Remark Where Company_code = a.Company_Code and ExitClearance_Sysno = a.ExitClearance_Sysno and ExitClearanceHandler_Code = @SupervisorCode) as SupervisorStatus,
        (Select ISNULL(status,'Y') From ExitClearance_Remark Where Company_code = a.Company_Code and ExitClearance_Sysno = a.ExitClearance_Sysno and ExitClearanceHandler_Code = @ITCode) as ITStatus, 
        CorsecStatus = CASE WHEN (Select count(ExitClearance_SysNo) From ExitClearance_Remark Where Company_code = a.Company_Code and ExitClearance_Sysno = a.ExitClearance_Sysno and ISNULL(status,'Y') = 'N' and ExitClearanceHandler_Code like @CorsecCode) > 0 THEN 'N' ELSE 'Y' END,
        (Select ISNULL(status,'Y') From ExitClearance_Remark Where Company_code = a.Company_Code and ExitClearance_Sysno = a.ExitClearance_Sysno and ExitClearanceHandler_Code = @AdminCode) as AdminStatus,
        (Select ISNULL(status,'Y') From ExitClearance_Remark Where Company_code = a.Company_Code and ExitClearance_Sysno = a.ExitClearance_Sysno and ExitClearanceHandler_Code = @HRCode) as HRStatus 
        From ExitClearance_Head as a 
          Left Join Employee_Head as b on a.Company_Code = b.Company_Code and b.Emp_ID = a.Emp_ID 
          Left Join Employee_Head as c on c.Company_Code = b.Company_Code and b.Reporting_To = c.Emp_ID 
          Left Join Employee_Head as d on d.Company_Code = b.Company_Code and b.HOD_ID = d.Emp_ID 
          Left Join SYS_ExitClearanceHeadStatus as e on e.Company_Code = a.Company_Code and a.Status = e.Code and e.Culture_Code = @culture_code 
          Left Join OrgStruct_Head as f on f.Company_Code = b.Company_Code and b.OrgStruct_Code = f.OrgStruct_Code 
          Left Join OrgStruct_Dept as g on g.Company_Code = b.Company_Code and b.OrgStruct_Code = g.OrgStruct_Code and b.Dept_Code = g.Dept_Code 
        Where a.Status = @status_active 
      ) as a
        WHERE(a.SupervisorStatus =@no_code Or a.ITStatus=@no_code Or a.CorsecStatus=@no_code Or a.AdminStatus=@no_code Or a.HRStatus=@no_code) 
        AND (a.ExitClearance_ReminderDate Is NULL Or (a.ExitClearance_ReminderDate Is Not null And DATEDIFF(Day,a.ExitClearance_ReminderDate,@filtered_date) >=@days)) 
        AND DATEDIFF(Day,a.LastPhysicalday_Date,@filtered_date) > 0
        ORDER BY a.ExitClearance_SysNo
      </string>.Value()

            '------------------------------------------------------------------------------------------------
            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()

            sqlCmd.Parameters.Add("@status_active", SqlDbType.VarChar).Value = GeneralManager.GetStatusActive
            sqlCmd.Parameters.Add("@SupervisorCode", SqlDbType.VarChar).Value = GeneralManager.GetExitClearanceHandlerSupervisor
            sqlCmd.Parameters.Add("@ITCode", SqlDbType.VarChar).Value = GeneralManager.GetItemProviderITCode

            sqlCmd.Parameters.AddWithValue("@CorsecCode", "%" & GeneralManager.GetItemProviderCorporateSecretaryCode & "%")
            sqlCmd.Parameters.Add("@AdminCode", SqlDbType.VarChar).Value = GeneralManager.GetExitClearanceHandlerAdmin
            sqlCmd.Parameters.Add("@HRCode", SqlDbType.VarChar).Value = GeneralManager.GetExitClearanceHandlerHR
            sqlCmd.Parameters.Add("@HRGroup", SqlDbType.VarChar).Value = GeneralManager.GetGroupHR
            sqlCmd.Parameters.Add("@AllModulesGroup", SqlDbType.VarChar).Value = GeneralManager.GetGroupAllModules
            sqlCmd.Parameters.Add("@userid", SqlDbType.VarChar).Value = GeneralManager.GetCurrentUserID
            sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
            sqlCmd.Parameters.AddWithValue("@no_code", GeneralManager.GetNoCode)
            sqlCmd.Parameters.AddWithValue("@days", GeneralManager.ExitClearanceReminderPeriod)
            sqlCmd.Parameters.AddWithValue("@filtered_date", rStrDate)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()

                objExitClearance = New ExitClearance()
                objExitClearance.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ExitClearance_SysNo")).Equals(DBNull.Value)) Then
                    objExitClearance.ExitClearance_SysNo = sqlReader.GetString(sqlReader.GetOrdinal("ExitClearance_SysNo"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ExitClearance_RefNo")).Equals(DBNull.Value)) Then
                    objExitClearance.ExitClearance_RefNo = sqlReader.GetString(sqlReader.GetOrdinal("ExitClearance_RefNo"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("LastPhysicalDay_Date")).Equals(DBNull.Value)) Then
                    objExitClearance.LastPhysicalDay_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("LastPhysicalDay_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("LastOfficialDay_Date")).Equals(DBNull.Value)) Then
                    objExitClearance.LastOfficialDay_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("LastOfficialDay_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Emp_ID")).Equals(DBNull.Value)) Then
                    objExitClearance.Employee_ID = sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Emp_Name")).Equals(DBNull.Value)) Then
                    objExitClearance.Employee_Name = sqlReader.GetString(sqlReader.GetOrdinal("Emp_Name"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ReportingTo_Name")).Equals(DBNull.Value)) Then
                    objExitClearance.ReportingTo_Name = sqlReader.GetString(sqlReader.GetOrdinal("ReportingTo_Name"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("HOD_Name")).Equals(DBNull.Value)) Then
                    objExitClearance.HOD_Name = sqlReader.GetString(sqlReader.GetOrdinal("HOD_Name"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ExitClearance_Status")).Equals(DBNull.Value)) Then
                    objExitClearance.Status = sqlReader.GetString(sqlReader.GetOrdinal("ExitClearance_Status"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ExitClearance_Status_Desc")).Equals(DBNull.Value)) Then
                    objExitClearance.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("ExitClearance_Status_Desc"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Created_By")).Equals(DBNull.Value)) Then
                    objExitClearance.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Creation_Date")).Equals(DBNull.Value)) Then
                    objExitClearance.Creation_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date")), GeneralManager.GetDateTimeReadOnlyFormatConfig)
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("LastUpdated_By")).Equals(DBNull.Value)) Then
                    objExitClearance.LastUpdated_By = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("LastUpdated_Date")).Equals(DBNull.Value)) Then
                    objExitClearance.LastUpdated_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("LastUpdated_Date")), GeneralManager.GetDateTimeReadOnlyFormatConfig)
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("SupervisorStatus")).Equals(DBNull.Value)) Then
                    If sqlReader.GetString(sqlReader.GetOrdinal("SupervisorStatus")) = GeneralManager.GetYesCode Then
                        objExitClearance.Supervisor_Status = Resources.Caption.Clear.ToUpper()
                    Else
                        objExitClearance.Supervisor_Status = Resources.Caption.Pending.ToUpper()
                    End If
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ITStatus")).Equals(DBNull.Value)) Then
                    If sqlReader.GetString(sqlReader.GetOrdinal("ITStatus")) = GeneralManager.GetYesCode Then
                        objExitClearance.IT_Status = Resources.Caption.Clear.ToUpper()
                    Else
                        objExitClearance.IT_Status = Resources.Caption.Pending.ToUpper()
                    End If
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("CorsecStatus")).Equals(DBNull.Value)) Then
                    If sqlReader.GetString(sqlReader.GetOrdinal("CorsecStatus")) = GeneralManager.GetYesCode Then
                        objExitClearance.Corsec_Status = Resources.Caption.Clear.ToUpper()
                    Else
                        objExitClearance.Corsec_Status = Resources.Caption.Pending.ToUpper()
                    End If
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("AdminStatus")).Equals(DBNull.Value)) Then
                    If sqlReader.GetString(sqlReader.GetOrdinal("AdminStatus")) = GeneralManager.GetYesCode Then
                        objExitClearance.Admin_Status = Resources.Caption.Clear.ToUpper()
                    Else
                        objExitClearance.Admin_Status = Resources.Caption.Pending.ToUpper()
                    End If
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("HRStatus")).Equals(DBNull.Value)) Then
                    If sqlReader.GetString(sqlReader.GetOrdinal("HRStatus")) = GeneralManager.GetYesCode Then
                        objExitClearance.HR_Status = Resources.Caption.Clear.ToUpper()
                    Else
                        objExitClearance.HR_Status = Resources.Caption.Pending.ToUpper()
                    End If
                End If
                lstExitClearance.Add(objExitClearance)
            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GetExitClearances"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return lstExitClearance

    End Function

    Public Shared Function GetExitClearanceSysNo(ByVal rStrCompanyCode As String, ByVal rStrEmployeeID As String, ByRef rObjMessage As MessageObject) As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a master record.  (ei ei)                                  ---
        '-----------------------------------------------------------------------------------------

        Dim strExitClearanceSysNo As String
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
            strSQL = strSQL & "SELECT ExitClearance_SysNo "
            strSQL = strSQL & "FROM   ExitClearance_Head "
            strSQL = strSQL & "WHERE  (Company_Code = @company_code) AND "
            strSQL = strSQL & "       (Emp_ID = @emp_id) "
            strSQL = strSQL & "ORDER BY LastUpdated_Date desc "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@emp_id", rStrEmployeeID)
            Dim objScalar = sqlCmd.ExecuteScalar()
            If objScalar Is Nothing Then
                strExitClearanceSysNo = ""
            Else
                strExitClearanceSysNo = objScalar.ToString()
            End If

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingExitClearanceSysNo"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return strExitClearanceSysNo

    End Function


    Public Shared Sub UpdateExitClearance(ByVal rStrCompanyCode As String, ByVal rStrExitClearanceSysNo As String, ByVal rStrEmployeeID As String, ByVal rObjExitClearanceRemark As ExitClearanceRemark, ByVal rlstExitClearanceDetails As List(Of ExitClearanceDetail), ByRef robjMessage As MessageObject)
        '-----------------------------------------------------------------------------------------
        '---  1. This section update                            ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        Dim blnKeepEmailInDistributionList As Boolean = False
        Dim objExitClearance As ExitClearanceDetail = Nothing
        objExitClearance = ExitClearanceDetailManager.GetExitClearanceDetailKeepEmailDistributionList(rStrExitClearanceSysNo, Nothing)
        If objExitClearance Is Nothing Then
        Else
            If objExitClearance.ExitClearanceCheckList_Value = GeneralManager.GetYesCode Then
                blnKeepEmailInDistributionList = True
            Else

            End If
        End If

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()
        Dim trnSQL = conSQL.BeginTransaction()
        Dim blnReturn As Boolean = True
        Try
            robjMessage = ExitClearanceRemarkManager.UpdateExitClearanceRemark(rObjExitClearanceRemark, conSQL, trnSQL)
            If robjMessage.MsgCode = "" Then
                For Each objExitClearanceDetail As ExitClearanceDetail In rlstExitClearanceDetails
                    robjMessage = ExitClearanceDetailManager.UpdateExitClearanceDetail(objExitClearanceDetail, conSQL, trnSQL)
                    If robjMessage.MsgCode <> "" Then
                        blnReturn = False
                        Exit For
                    End If
                Next
            Else
                blnReturn = False
            End If


            If (blnReturn = True) Then
                'INDIA HR will not access UAM
                If (GeneralManager.GetDBDatabase.ToUpper.Contains("INDIA") Or rObjExitClearanceRemark.ExitClearanceHandler_Code = GeneralManager.GetExitClearanceHandlerHR) Then
                    sqlCmd = New SqlCommand()
                    sqlCmd.Connection = conSQL
                    sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
                    sqlCmd.Transaction = trnSQL

                    strSQL = ""
                    strSQL = strSQL & "Update ExitClearance_Head  "
                    strSQL = strSQL & "Set    Status              = @status "
                    strSQL = strSQL & "Where  Company_Code        = @company_code and "
                    strSQL = strSQL & "       ExitClearance_SysNo = @exitclearance_sysno  "
                    strSQL = strSQL & "       and Not Exists (Select 1 from ExitClearance_Remark b where b.Company_Code = ExitClearance_Head.Company_Code and "
                    strSQL = strSQL & "           b.ExitClearance_SysNo =ExitClearance_Head.ExitClearance_SysNo and b.Status = 'N') "

                    sqlCmd.CommandText = strSQL

                    sqlCmd.Parameters.Clear()
                    sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rStrCompanyCode
                    sqlCmd.Parameters.Add("@exitclearance_sysno", SqlDbType.VarChar).Value = rStrExitClearanceSysNo
                    sqlCmd.Parameters.Add("@status", SqlDbType.VarChar).Value = GeneralManager.GetExitClearanceStatusCompleted

                    Using AppMonLogging.StepWithProfiler("ExitClearanceManager", "UpdateExitClearance", sqlCmd.Parameters, sqlCmd.CommandText)
                        sqlCmd.ExecuteNonQuery()
                    End Using



                    Dim objEmployee As Employee
                    objEmployee = EmployeeManager.GetEmployee(rStrEmployeeID, robjMessage)
                    'objEmployee = EmployeeManager.GetEmployeeInformation(rStrEmployeeID, robjMessage)
                    If Not objEmployee Is Nothing Then
                        objEmployee.Action = "UPDATE"
                        objEmployee.Status = GeneralManager.GetStatusInactive
                        EmployeeManager.InsertUpdateEmployee(objEmployee, "Deactivation of Employee")
                        SystemDeactivateManager.DeactivateEmployeeSystemAccount(objEmployee.Employee_ID, blnKeepEmailInDistributionList)
                    End If
                    trnSQL.Commit()
                Else
                    trnSQL.Commit()
                End If
            Else
                trnSQL.Rollback()
            End If

        Catch ex As SqlException
            trnSQL.Rollback()

            robjMessage.MsgCode = "UpdatingExitClearance"
            robjMessage.MsgType = "E"
            robjMessage.MsgNumber = ex.Number
            Throw
        Finally
            trnSQL.Dispose()
            conSQL.Close()
            conSQL.Dispose()

        End Try
        robjMessage.ReturnKey = rStrExitClearanceSysNo
    End Sub


    Public Shared Sub UpdateExitClearanceReplacement(ByVal rStrCompanyCode As String, ByVal rObjExitClearance As ExitClearance, ByRef robjMessage As MessageObject)
        '-----------------------------------------------------------------------------------------
        '---  1. This section update                            ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()
        Dim trnSQL = conSQL.BeginTransaction()
        Dim blnReturn As Boolean = True
        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL
            sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
            sqlCmd.Transaction = trnSQL

            strSQL = ""
            strSQL = strSQL & "Update ExitClearance_Head  "
            strSQL = strSQL & "Set    Replacement_ID      = @replacement_id "
            strSQL = strSQL & "Where  Company_Code        = @company_code and "
            strSQL = strSQL & "       ExitClearance_SysNo = @exitclearance_sysno  "

            sqlCmd.CommandText = strSQL

            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rStrCompanyCode
            sqlCmd.Parameters.Add("@exitclearance_sysno", SqlDbType.VarChar).Value = rObjExitClearance.ExitClearance_SysNo
            sqlCmd.Parameters.Add("@replacement_id", SqlDbType.VarChar).Value = rObjExitClearance.Replacement_ID

            sqlCmd.ExecuteNonQuery()
            trnSQL.Commit()


        Catch ex As SqlException
            trnSQL.Rollback()

            robjMessage.MsgCode = "UpdatingExitClearance"
            robjMessage.MsgType = "E"
            robjMessage.MsgNumber = ex.Number
            Throw
        Finally
            trnSQL.Dispose()
            conSQL.Close()
            conSQL.Dispose()

        End Try
        robjMessage.ReturnKey = rObjExitClearance.ExitClearance_SysNo
    End Sub

    Public Shared Sub UpdateExitClearanceForwardedEmail(ByVal rStrCompanyCode As String, ByVal rObjExitClearance As ExitClearance, ByRef robjMessage As MessageObject)
        '-----------------------------------------------------------------------------------------
        '---  1. This section update                            ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()
        Dim trnSQL = conSQL.BeginTransaction()
        Dim blnReturn As Boolean = True
        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL
            sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
            sqlCmd.Transaction = trnSQL

            strSQL = ""
            strSQL = strSQL & "Update ExitClearance_Head  "
            strSQL = strSQL & "Set    Forwarded_Email     = @forwarded_email, "
            strSQL = strSQL & "       Forwarded_Until     = @forwarded_until, "
            strSQL = strSQL & "       Forwarded_From      = @forwarded_from "
            strSQL = strSQL & "Where  Company_Code        = @company_code and "
            strSQL = strSQL & "       ExitClearance_SysNo = @exitclearance_sysno  "

            sqlCmd.CommandText = strSQL

            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rStrCompanyCode
            sqlCmd.Parameters.Add("@exitclearance_sysno", SqlDbType.VarChar).Value = rObjExitClearance.ExitClearance_SysNo
            sqlCmd.Parameters.Add("@forwarded_email", SqlDbType.VarChar).Value = rObjExitClearance.Forwarded_Email
            sqlCmd.Parameters.AddWithValue("@forwarded_until", IIf(rObjExitClearance.Forwarded_Until = "", DBNull.Value, GeneralManager.GetFormattedDate(rObjExitClearance.Forwarded_Until)))
            sqlCmd.Parameters.AddWithValue("@forwarded_from", IIf(rObjExitClearance.Forwarded_From = "", DBNull.Value, GeneralManager.GetFormattedDate(rObjExitClearance.Forwarded_From)))

            sqlCmd.ExecuteNonQuery()
            trnSQL.Commit()


        Catch ex As SqlException
            trnSQL.Rollback()

            robjMessage.MsgCode = "UpdatingExitClearance"
            robjMessage.MsgType = "E"
            robjMessage.MsgNumber = ex.Number
            Throw
        Finally
            trnSQL.Dispose()
            conSQL.Close()
            conSQL.Dispose()

        End Try
        robjMessage.ReturnKey = rObjExitClearance.ExitClearance_SysNo
    End Sub

    Public Shared Sub UpdateExitClearanceITForwardedEmail(ByVal rStrCompanyCode As String, ByVal rObjExitClearance As ExitClearance, ByRef robjMessage As MessageObject)
        '-----------------------------------------------------------------------------------------
        '---  1. This section update                            ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()
        Dim trnSQL = conSQL.BeginTransaction()
        Dim blnReturn As Boolean = True
        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL
            sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
            sqlCmd.Transaction = trnSQL

            strSQL = ""
            strSQL = strSQL & "Update ExitClearance_Head  "
            strSQL = strSQL & "Set    IT_Forwarded_Email     = @it_forwarded_email, "
            strSQL = strSQL & "       IT_Forwarded_Until     = @it_forwarded_until, "
            strSQL = strSQL & "       IT_Forwarded_From      = @it_forwarded_from "
            strSQL = strSQL & "Where  Company_Code        = @company_code and "
            strSQL = strSQL & "       ExitClearance_SysNo = @exitclearance_sysno  "

            sqlCmd.CommandText = strSQL

            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rStrCompanyCode
            sqlCmd.Parameters.Add("@exitclearance_sysno", SqlDbType.VarChar).Value = rObjExitClearance.ExitClearance_SysNo
            sqlCmd.Parameters.Add("@it_forwarded_email", SqlDbType.VarChar).Value = rObjExitClearance.IT_Forwarded_Email
            sqlCmd.Parameters.AddWithValue("@it_forwarded_until", IIf(String.IsNullOrEmpty(rObjExitClearance.IT_Forwarded_Until), DBNull.Value, GeneralManager.GetFormattedDate(rObjExitClearance.IT_Forwarded_Until)))
            sqlCmd.Parameters.AddWithValue("@it_forwarded_from", IIf(String.IsNullOrEmpty(rObjExitClearance.IT_Forwarded_From), DBNull.Value, GeneralManager.GetFormattedDate(rObjExitClearance.IT_Forwarded_From)))

            sqlCmd.ExecuteNonQuery()
            trnSQL.Commit()


        Catch ex As SqlException
            trnSQL.Rollback()

            robjMessage.MsgCode = "UpdatingExitClearance"
            robjMessage.MsgType = "E"
            robjMessage.MsgNumber = ex.Number
            Throw
        Finally
            trnSQL.Dispose()
            conSQL.Close()
            conSQL.Dispose()

        End Try
        robjMessage.ReturnKey = rObjExitClearance.ExitClearance_SysNo
    End Sub

    Public Shared Sub InsertUpdateExitClearance(ByVal rObjEmployee As Employee, ByVal rstrAction As String, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section inserts exit clearance                                   ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        Dim conSQLLocked As SqlConnection
        Dim sqlCmdLocked As SqlCommand
        Dim sqlReaderLocked As SqlDataReader

        Dim dtNow As Date = Date.Now


        Dim strPrefix As String = ""
        Dim lngLastReadyNumber As Long = 0
        Dim strSuffix As String = ""
        Dim strFormat As String = ""
        Dim strExitClearance_RefNo As String = ""
        Dim strExitClearance_SysNo As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()
        Dim trnSQL = conSQL.BeginTransaction()

        conSQLLocked = New SqlConnection(GeneralManager.GetConnectionString)
        conSQLLocked.Open()
        Dim trnSQLLocked = conSQLLocked.BeginTransaction(GeneralManager.GetIsolationLevelLocked)

        Try

            '--------------------------------------------------------------------------------------------------
            '--- Begin Generate New ID
            '--------------------------------------------------------------------------------------------------

            If (GeneralManager.GetIsAutoNumberMenuHeadConfig And rstrAction = "INSERT") Then
                '----------------Ref No
                sqlCmdLocked = New SqlCommand()
                sqlCmdLocked.Connection = conSQLLocked
                sqlCmdLocked.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
                sqlCmdLocked.Transaction = trnSQLLocked

                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Update SYS_AutoNumberRefExitClearanceHead "
                strSQL = strSQL & "Set    LastReadyNumber   = LastReadyNumber + 1 "
                strSQL = strSQL & "Where  Company_Code      = @company_code and "
                strSQL = strSQL & "       Effective_Date   in (Select max(Effective_Date) From   SYS_AutoNumberRefExitClearanceHead Where  Company_Code = @company_code and  Effective_Date  < @date_today )  "


                '------------------------------------------------------------------------------------------------
                sqlCmdLocked.CommandText = strSQL
                sqlCmdLocked.Parameters.Clear()
                sqlCmdLocked.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rObjEmployee.Company_Code
                sqlCmdLocked.Parameters.AddWithValue("@date_today", Format(dtNow, GeneralManager.GetDateTimeEntryFormatConfig))
                sqlCmdLocked.ExecuteNonQuery()

                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Select * "
                strSQL = strSQL & "From   SYS_AutoNumberRefExitClearanceHead "
                strSQL = strSQL & "Where  Company_Code = @company_code and "
                strSQL = strSQL & "       Effective_Date   in (Select max(Effective_Date) From   SYS_AutoNumberRefExitClearanceHead Where  Company_Code = @company_code and  Effective_Date  < @date_today )  "

                '------------------------------------------------------------------------------------------------
                sqlCmdLocked.CommandText = strSQL
                sqlCmdLocked.Parameters.Clear()
                sqlCmdLocked.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rObjEmployee.Company_Code
                sqlCmdLocked.Parameters.AddWithValue("@date_today", Format(dtNow, GeneralManager.GetDateTimeEntryFormatConfig))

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

                strExitClearance_RefNo = ExitClearanceManager.GetAutoExitClearanceID(strPrefix, lngLastReadyNumber, strSuffix, strFormat)

                '----------------Sys No

                sqlCmdLocked = New SqlCommand()
                sqlCmdLocked.Connection = conSQLLocked
                sqlCmdLocked.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
                sqlCmdLocked.Transaction = trnSQLLocked

                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Update SYS_AutoNumberExitClearanceHead "
                strSQL = strSQL & "Set    LastReadyNumber = LastReadyNumber + 1 "
                strSQL = strSQL & "Where  Company_Code    = @company_code "
                '------------------------------------------------------------------------------------------------
                sqlCmdLocked.CommandText = strSQL
                sqlCmdLocked.Parameters.Clear()
                sqlCmdLocked.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rObjEmployee.Company_Code

                sqlCmdLocked.ExecuteNonQuery()

                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Select * "
                strSQL = strSQL & "From   SYS_AutoNumberExitClearanceHead "
                strSQL = strSQL & "Where  Company_Code = @company_code "
                '------------------------------------------------------------------------------------------------
                sqlCmdLocked.CommandText = strSQL
                sqlCmdLocked.Parameters.Clear()
                sqlCmdLocked.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rObjEmployee.Company_Code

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

                strExitClearance_SysNo = ExitClearanceManager.GetAutoExitClearanceID(strPrefix, lngLastReadyNumber, strSuffix, strFormat)

            End If

            '--------------------------------------------------------------------------------------------------
            '--- End Generate New ID
            '--------------------------------------------------------------------------------------------------



            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL
            sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
            sqlCmd.Transaction = trnSQL


            If rstrAction = "INSERT" Then

                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Insert Into ExitClearance_Head ( "
                strSQL = strSQL & "  Company_Code, "
                strSQL = strSQL & "  ExitClearance_SysNo, "
                strSQL = strSQL & "  ExitClearance_RefNo, "
                strSQL = strSQL & "  Emp_ID, "
                strSQL = strSQL & "  LastPhysicalday_Date, "
                strSQL = strSQL & "  LastOfficialday_Date, "
                strSQL = strSQL & "  Status, "
                strSQL = strSQL & "  Created_By, "
                strSQL = strSQL & "  Creation_Date, "
                strSQL = strSQL & "  LastUpdated_By, "
                strSQL = strSQL & "  LastUpdated_Date) "
                strSQL = strSQL & "Values ( "
                strSQL = strSQL & "  @company_code, "
                strSQL = strSQL & "  @exitclearance_sysno, "
                strSQL = strSQL & "  @exitclearance_refno, "
                strSQL = strSQL & "  @emp_id, "
                strSQL = strSQL & "  @lastphysicaldaydate, "
                strSQL = strSQL & "  @lastofficaldaydate, "
                strSQL = strSQL & "  @status, "
                strSQL = strSQL & "  @created_by, "
                strSQL = strSQL & "  getdate(), "
                strSQL = strSQL & "  @lastupdated_by, "
                strSQL = strSQL & "  getdate() "
                strSQL = strSQL & ") "

                sqlCmd.CommandText = strSQL
                sqlCmd.Parameters.Clear()
                sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rObjEmployee.Company_Code
                sqlCmd.Parameters.Add("@exitclearance_sysno", SqlDbType.VarChar).Value = strExitClearance_SysNo
                sqlCmd.Parameters.AddWithValue("@exitclearance_refno", strExitClearance_RefNo)
                sqlCmd.Parameters.AddWithValue("@emp_id", rObjEmployee.Employee_ID)
                sqlCmd.Parameters.AddWithValue("@lastphysicaldaydate", rObjEmployee.PhysicalLast_Date)
                sqlCmd.Parameters.AddWithValue("@lastofficaldaydate", rObjEmployee.OfficialLast_Date)
                sqlCmd.Parameters.AddWithValue("@status", GeneralManager.GetStatusActive) 'rObjEmployee.Status)
                sqlCmd.Parameters.AddWithValue("@created_by", GeneralManager.GetCurrentUserID)
                sqlCmd.Parameters.AddWithValue("@lastupdated_by", GeneralManager.GetCurrentUserID)

                Using AppMonLogging.StepWithProfiler("ExitClearanceManager", "InsertUpdateExitClearance", sqlCmd.Parameters, sqlCmd.CommandText)
                    sqlCmd.ExecuteNonQuery()
                End Using



                strSQL = ""
                strSQL = strSQL & "INSERT INTO ExitClearance_Remark(Company_Code, ExitClearance_SysNo, ExitClearanceHandler_Code, Remark, Status, Created_By, Creation_Date) "
                strSQL = strSQL & "SELECT @company_code, @exitclearance_sysno, code, '', 'N', @created_by, getdate() FROM SYS_ExitClearanceHandler "
                strSQL = strSQL & "WHERE Company_Code = @company_code and Status = 'A' and "
                strSQL = strSQL & "       Culture_Code = @culture_code "
                sqlCmd.CommandText = strSQL
                sqlCmd.Parameters.Clear()
                sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rObjEmployee.Company_Code
                sqlCmd.Parameters.Add("@exitclearance_sysno", SqlDbType.VarChar).Value = strExitClearance_SysNo
                sqlCmd.Parameters.AddWithValue("@created_by", GeneralManager.GetCurrentUserID)
                sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
                sqlCmd.ExecuteNonQuery()

                strSQL = ""
                strSQL = strSQL & "INSERT ExitClearance_Detail(Company_Code, ExitClearance_SysNo, ExitClearanceCheckList_Code, ExitClearanceCheckList_Value) "
                strSQL = strSQL & "SELECT @company_code, @exitclearance_sysno, code, 'N' FROM Master_ExitClearanceChecklist "
                strSQL = strSQL & "WHERE Company_Code = @company_code and Status = 'A' "
                sqlCmd.CommandText = strSQL
                sqlCmd.Parameters.Clear()
                sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rObjEmployee.Company_Code
                sqlCmd.Parameters.Add("@exitclearance_sysno", SqlDbType.VarChar).Value = strExitClearance_SysNo
                sqlCmd.ExecuteNonQuery()

            Else
                strSQL = ""
                strSQL = strSQL & "UPDATE ExitClearance_Head  "
                strSQL = strSQL & "SET LastPhysicalday_Date = @dtPhysicalLast_Date, "
                strSQL = strSQL & "    LastOfficialday_Date = @dtOfficialLast_Date, "
                strSQL = strSQL & "    LastUpdated_By       = @lastupdated_by, "
                strSQL = strSQL & "    LastUpdated_Date     = getdate() "
                strSQL = strSQL & "Where  Company_Code      = @company_code and "
                strSQL = strSQL & "       Emp_ID            = @Emp_ID and Status <> 'I' "

                sqlCmd.CommandText = strSQL

                sqlCmd.Parameters.Clear()
                sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rObjEmployee.Company_Code
                sqlCmd.Parameters.Add("@Emp_ID", SqlDbType.VarChar).Value = rObjEmployee.Employee_ID
                sqlCmd.Parameters.AddWithValue("@dtPhysicalLast_Date", rObjEmployee.PhysicalLast_Date)
                sqlCmd.Parameters.AddWithValue("@dtOfficialLast_Date", rObjEmployee.OfficialLast_Date)
                sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjEmployee.LastUpdated_By)
                sqlCmd.ExecuteNonQuery()
            End If

            trnSQL.Commit()

            If (GeneralManager.GetIsAutoNumberMenuHeadConfig And rstrAction = "INSERT") Then
                trnSQLLocked.Commit()
            End If
        Catch ex As SqlException
            trnSQL.Rollback()
            trnSQLLocked.Rollback()
            If (ex.Number = 2627 Or ex.Number = 2601) Then
                rObjMessage.MsgCode = "DuplicationRecordExitClearance"
                rObjMessage.MsgType = "W"
            Else
                rObjMessage.MsgCode = "InsertingUpdatingExitClearance"
                rObjMessage.MsgType = "E"
            End If
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            trnSQL.Dispose()
            conSQL.Close()
            conSQL.Dispose()
            trnSQLLocked.Dispose()
            conSQLLocked.Close()
            conSQLLocked.Dispose()
        End Try
        rObjMessage.ReturnKey = strExitClearance_SysNo
    End Sub

    Public Shared Sub DeleteExitClearance(ByVal rObjEmployee As Employee, ByVal rstrConnString As String, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section deletes master record.                                           ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        conSQL = New SqlConnection(rstrConnString)
        conSQL.Open()
        Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL
            sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
            sqlCmd.Transaction = trnSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "UPDATE ExitClearance_Head  "
            strSQL = strSQL & "SET Status               = @status, "
            strSQL = strSQL & "    LastUpdated_By       = @lastupdated_by, "
            strSQL = strSQL & "    LastUpdated_Date     = getdate() "
            strSQL = strSQL & "Where  Company_Code      = @company_code and "
            strSQL = strSQL & "       Emp_ID            = @Emp_ID and Status <> 'I' "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rObjEmployee.Company_Code
            sqlCmd.Parameters.Add("@Emp_ID", SqlDbType.VarChar).Value = rObjEmployee.Employee_ID
            sqlCmd.Parameters.AddWithValue("@status", GeneralManager.GetStatusInactive)
            sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjEmployee.LastUpdated_By)
            sqlCmd.ExecuteNonQuery()

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "UPDATE Employee_Head  "
            strSQL = strSQL & "SET PhysicalLast_Reminder = null, "
            strSQL = strSQL & "    LastUpdated_By        = @lastupdated_by, "
            strSQL = strSQL & "    LastUpdated_Date      = getdate() "
            strSQL = strSQL & "Where  Company_Code       = @company_code and "
            strSQL = strSQL & "       Emp_ID             = @Emp_ID  "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rObjEmployee.Company_Code
            sqlCmd.Parameters.Add("@Emp_ID", SqlDbType.VarChar).Value = rObjEmployee.Employee_ID
            sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjEmployee.LastUpdated_By)
            sqlCmd.ExecuteNonQuery()

            trnSQL.Commit()

        Catch ex As SqlException
            trnSQL.Rollback()
            rObjMessage.MsgCode = "DeleteExitClearance"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            trnSQL.Dispose()
            conSQL.Close()
            conSQL.Dispose()
        End Try

    End Sub


    Public Shared Function GetExitClearanceByEmployee(ByVal rStrCompanyCode As String, ByVal rStrStatus As String, ByVal rStrEmpID As String, ByRef rObjMessage As MessageObject) As List(Of ExitClearance)

        Dim objMaster As ExitClearanceDetail = Nothing
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim strSQL As String = ""
        Dim lstExitClearance As List(Of ExitClearance) = New List(Of ExitClearance)
        Dim objExitClearance As ExitClearance

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------

            strSQL = ""
            strSQL = strSQL & " SELECT ExitClearance_SysNo "
            strSQL = strSQL & " FROM ExitClearance_Head A "
            strSQL = strSQL & " WHERE A.Status  <> @status  "
            strSQL = strSQL & "      AND A.Company_Code =@company_code "
            strSQL = strSQL & "      AND A.Emp_ID = @EmpID "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@status", rStrStatus)
            sqlCmd.Parameters.AddWithValue("@EmpID", rStrEmpID)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objExitClearance = New ExitClearance()
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ExitClearance_SysNo")).Equals(DBNull.Value)) Then
                    objExitClearance.ExitClearance_SysNo = sqlReader.GetString(sqlReader.GetOrdinal("ExitClearance_SysNo"))
                End If
                lstExitClearance.Add(objExitClearance)
            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GetExitClearanceByEmployee"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return lstExitClearance

    End Function
#End Region

End Class
