Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic

Public Class EmployeeDB

#Region "Private Functions"

  Private Shared Function GetEmployeeTableSortBy(ByVal rStrSort As String) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section sets sorting setting.                                             ---
    '-----------------------------------------------------------------------------------------

    Select Case rStrSort
      Case "Employee_ID"
        Return "a.Emp_ID"
      Case "Employee_ID DESC"
        Return "a.Emp_ID Desc"
      Case "Pseudo_ID"
        Return "a.Pseudo_ID"
      Case "Pseudo_ID DESC"
        Return "a.Pseudo_ID Desc"
      Case "Joined_Date"
        Return "a.Joined_Date"
      Case "Joined_Date DESC"
        Return "a.Joined_Date Desc"
      Case "Employee_Name DESC"
        Return "a.Emp_Name Desc"
      Case "Status_Desc"
        Return "b.Description"
      Case "Status_Desc DESC"
        Return "b.Description Desc"
      Case "OrgStruct_ShortName"
        Return "c.Short_Name"
      Case "OrgStruct_ShortName DESC"
        Return "c.Short_Name Desc"
      Case Else 'User_Name
        Return "a.Emp_Name"
    End Select

  End Function

  Private Shared Function GetEmployeeListTableSortBy(ByVal rStrSort As String) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section sets sorting setting.                                             ---
    '-----------------------------------------------------------------------------------------

    Select Case rStrSort
      Case "Employee_ID"
        Return "a.Emp_ID"
      Case "Employee_ID DESC"
        Return "a.Emp_ID Desc"
      Case "Pseudo_ID"
        Return "a.Pseudo_ID"
      Case "Pseudo_ID DESC"
        Return "a.Pseudo_ID Desc"
      Case "Employee_Name DESC"
        Return "a.Emp_Name Desc"
      Case "Status_Desc"
        Return "b.Description"
      Case "Status_Desc DESC"
        Return "b.Description Desc"
      Case "OrgStruct_Short_Name"
        Return "c.Short_Name"
      Case "OrgStruct_Short_Name DESC"
        Return "c.Short_Name Desc"
      Case "Email"
        Return "d.Email"
      Case "Email DESC"
        Return "d.Email Desc"
      Case Else 'User_Name
        Return "a.Emp_Name"
    End Select

  End Function

  Private Shared Function GetEmployeeEmailTableSortBy(ByVal rStrSort As String) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section sets sorting setting.                                             ---
    '-----------------------------------------------------------------------------------------

    Select Case rStrSort
      Case "Email"
        Return "a.Email"
      Case "Email DESC"
        Return "a.Email Desc"
      Case "Primary"
        Return "a.Primary"
      Case "Primary DESC"
        Return "a.Primary Desc"
      Case Else 'User_Name
        Return "a.Email"
    End Select

  End Function

  Private Shared Function GetDelegationTableSortBy(ByVal rStrSort As String) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section sets sorting setting for Delegation List.                        ---
    '-----------------------------------------------------------------------------------------

    Select Case LCase(rStrSort)
      Case "approver_name"
        Return "b.User_Name"
      Case "approver_name desc"
        Return "b.User_Name DESC"
      Case "delegatee_name"
        Return "c.User_Name"
      Case "delegatee_name desc"
        Return "c.User_Name DESC"
      Case "delegate_from"
        Return "a.Delegate_Period_From"
      Case "delegate_from desc"
        Return "a.Delegate_Period_From DESC"
      Case "delegate_to"
        Return "a.Delegate_Period_To"
      Case "delegate_to desc"
        Return "a.Delegate_Period_To DESC"
      Case Else
        Return "b.User_Name"
    End Select

  End Function


#End Region

#Region "Public Functions"

  Public Shared Function GetEmployees(ByVal rStrCompanyCode As String, ByVal rStrEmployeeID As String, ByVal rStrEmployeeName As String, ByVal rStrPseudoID As String, ByVal rStrOrgStructShortName As String, ByVal rStrStatus As String, ByVal rStrReportingTo As String, ByVal rStrHODID As String, ByVal rStrJoinedDateFrom As String, ByVal rStrJoinedDateTo As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of Employee) 'ok

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master records.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim objEmployee As Employee
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim lstEmployee As List(Of Employee) = New List(Of Employee)
    Dim strSQL As String = ""

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Select DISTINCT a.Company_Code, a.Emp_ID, a.Emp_Name, a.Pseudo_ID, "
      strSQL = strSQL & "       a.OrgStruct_Code, c.Short_Name, a.Status, b.Description as xStatusDesc, a.Joined_Date, "
      strSQL = strSQL & "       a.Reporting_To, a.OfficialLast_Date, a.PhysicalLast_Date "
      strSQL = strSQL & "From   Employee_Head as a "
      strSQL = strSQL & "         Left Join SYS_EmployeeHeadStatus as b on a.Status = b.Code and a.Company_Code = b.Company_Code "
      strSQL = strSQL & "         Left Join OrgStruct_Head as c on a.OrgStruct_Code = c.OrgStruct_Code and a.Company_Code = c.Company_Code "
      strSQL = strSQL & "         Left Join Requester_Delegation g ON g.Company_Code = a.Company_Code and g.Requester_ID = a.Reporting_To and g.Delegatee_ID = @reporting_to and  (convert(varchar,g.Delegate_Period_From,112)  <= convert(varchar,GETDATE(),112) ) and  (convert(varchar,g.Delegate_Period_To,112)  >= convert(varchar,GETDATE(),112) )  "
      strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
      strSQL = strSQL & "       (a.Emp_ID       like @emp_id) and "
      strSQL = strSQL & "       (a.Emp_Name     like @emp_name) and "
      strSQL = strSQL & "       (a.Pseudo_ID    like @pseudo_id) and "
      strSQL = strSQL & "       (convert(varchar,a.Joined_Date,112)  >= convert(varchar,@joined_date_from,112) or @joined_date_from  is null) and "
      strSQL = strSQL & "       (convert(varchar,a.Joined_Date,112)  <= convert(varchar,@joined_date_to,112) or @joined_date_to  is null) and "
      strSQL = strSQL & "       (c.Short_Name   like @orgstruct_short_name or @orgstruct_short_name is null) and "
      strSQL = strSQL & "       (a.Status       = @status or @status is null) and "
      strSQL = strSQL & "       (a.HOD_ID       = @hod_id or @hod_id is null) and "
      strSQL = strSQL & "       ((a.Reporting_To = @reporting_to or g.Delegatee_ID is not null or a.Emp_ID = @current_user_id ) or @reporting_to is null) "
      strSQL = strSQL & "Order  By " & EmployeeDB.GetEmployeeTableSortBy(rStrSort) & " "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@emp_id", "%" & rStrEmployeeID & "%")
      sqlCmd.Parameters.AddWithValue("@emp_name", "%" & rStrEmployeeName & "%")
      sqlCmd.Parameters.AddWithValue("@pseudo_id", "%" & rStrPseudoID & "%")
      ' Indri 2013.04.22 Add Joined Date parameter for search
      sqlCmd.Parameters.AddWithValue("@joined_date_from", IIf(rStrJoinedDateFrom = "", DBNull.Value, GeneralManager.GetFormattedDate(rStrJoinedDateFrom)))
      sqlCmd.Parameters.AddWithValue("@joined_date_to", IIf(rStrJoinedDateTo = "", DBNull.Value, GeneralManager.GetFormattedDate(rStrJoinedDateTo)))
      sqlCmd.Parameters.AddWithValue("@orgstruct_short_name", IIf(rStrOrgStructShortName = "", DBNull.Value, "%" & rStrOrgStructShortName & "%"))
      sqlCmd.Parameters.AddWithValue("@status", IIf(rStrStatus = "", DBNull.Value, rStrStatus))
      sqlCmd.Parameters.AddWithValue("@hod_id", IIf(rStrHODID = "", DBNull.Value, rStrHODID))
      sqlCmd.Parameters.AddWithValue("@reporting_to", IIf(rStrReportingTo = "", DBNull.Value, rStrReportingTo))
      sqlCmd.Parameters.AddWithValue("@current_user_id", GeneralManager.GetCurrentUserID)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objEmployee = New Employee(HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID"))))
        objEmployee.Employee_Name = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("Emp_Name")))
        objEmployee.Pseudo_ID = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("Pseudo_ID")))
        objEmployee.Company_Code = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("Company_Code")))
        objEmployee.OrgStruct_Code = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("OrgStruct_Code")))
        If (sqlReader.GetValue(sqlReader.GetOrdinal("Short_Name")).Equals(DBNull.Value)) Then
          objEmployee.OrgStruct_Short_Name = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("OrgStruct_Code")))
        Else
          objEmployee.OrgStruct_Short_Name = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("Short_Name")))
        End If
        If (sqlReader.GetValue(sqlReader.GetOrdinal("Joined_Date")).Equals(DBNull.Value)) Then
          objEmployee.Joined_Date = ""
        Else
          objEmployee.Joined_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Joined_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("OfficialLast_Date")).Equals(DBNull.Value)) Then
          objEmployee.OfficialLast_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("OfficialLast_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("PhysicalLast_Date")).Equals(DBNull.Value)) Then
          objEmployee.PhysicalLast_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("PhysicalLast_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
        End If
        objEmployee.Status = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("Status")))

        If (sqlReader.GetValue(sqlReader.GetOrdinal("xStatusDesc")).Equals(DBNull.Value)) Then
          objEmployee.Status_Desc = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("Status")))
        Else
          objEmployee.Status_Desc = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("xStatusDesc")))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Reporting_To")).Equals(DBNull.Value)) Then
          objEmployee.ReportingTo_ID = sqlReader.GetString(sqlReader.GetOrdinal("Reporting_To"))
        End If
        lstEmployee.Add(objEmployee)
      End While
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingEmployees"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return lstEmployee

  End Function

  'Public Shared Function GetEmployees(ByVal rStrCompanyCode As String, ByVal rStrEmployeeID As String, ByVal rStrEmployeeName As String, ByVal rStrPseudoID As String, ByVal rStrOrgStructShortName As String, ByVal rStrStatus As String, ByVal rStrReportingTo As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of Employee) 'ok

  '  '-----------------------------------------------------------------------------------------
  '  '---  1. This section binds master records.                                            ---
  '  '-----------------------------------------------------------------------------------------

  '  Dim objEmployee As Employee
  '  Dim conSQL As SqlConnection
  '  Dim sqlCmd As SqlCommand
  '  Dim sqlReader As SqlDataReader
  '  Dim lstEmployee As List(Of Employee) = New List(Of Employee)
  '  Dim strSQL As String = ""

  '  conSQL = New SqlConnection(GeneralManager.GetConnectionString)
  '  conSQL.Open()

  '  Try

  '    sqlCmd = New SqlCommand()
  '    sqlCmd.Connection = conSQL

  '    '------------------------------------------------------------------------------------------------
  '    strSQL = ""
  '    strSQL = strSQL & "Select a.Company_Code, a.Emp_ID, a.Emp_Name, a.Pseudo_ID, "
  '    strSQL = strSQL & "       a.OrgStruct_Code, c.Short_Name, a.Status, b.Description as xStatusDesc, a.Joined_Date, "
  '    strSQL = strSQL & "       a.Reporting_To "
  '    strSQL = strSQL & "From   Employee_Head as a "
  '    strSQL = strSQL & "         Left Join SYS_EmployeeHeadStatus as b on a.Status = b.Code and a.Company_Code = b.Company_Code "
  '    strSQL = strSQL & "         Left Join OrgStruct_Head as c on a.OrgStruct_Code = c.OrgStruct_Code and a.Company_Code = c.Company_Code "

  '    strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
  '    strSQL = strSQL & "       (a.Emp_ID       like @emp_id) and "
  '    strSQL = strSQL & "       (a.Emp_Name     like @emp_name) and "
  '    strSQL = strSQL & "       (a.Pseudo_ID    like @pseudo_id) and "
  '    strSQL = strSQL & "       (c.Short_Name   like @orgstruct_short_name or @orgstruct_short_name is null) and "
  '    strSQL = strSQL & "       (a.Status       = @status or @status is null) and "
  '    strSQL = strSQL & "       (a.Reporting_To = @reporting_to or @reporting_to is null) "
  '    strSQL = strSQL & "Order  By " & EmployeeDB.GetEmployeeTableSortBy(rStrSort) & " "
  '    '------------------------------------------------------------------------------------------------

  '    sqlCmd.CommandText = strSQL
  '    sqlCmd.Parameters.Clear()
  '    sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
  '    sqlCmd.Parameters.AddWithValue("@emp_id", "%" & rStrEmployeeID & "%")
  '    sqlCmd.Parameters.AddWithValue("@emp_name", "%" & rStrEmployeeName & "%")
  '    sqlCmd.Parameters.AddWithValue("@pseudo_id", "%" & rStrPseudoID & "%")
  '    sqlCmd.Parameters.AddWithValue("@orgstruct_short_name", IIf(rStrOrgStructShortName = "", DBNull.Value, "%" & rStrOrgStructShortName & "%"))
  '    sqlCmd.Parameters.AddWithValue("@status", IIf(rStrStatus = "", DBNull.Value, rStrStatus))
  '    sqlCmd.Parameters.AddWithValue("@reporting_to", IIf(rStrReportingTo = "", DBNull.Value, rStrReportingTo))
  '    sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

  '    While sqlReader.Read()
  '      objEmployee = New Employee(sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID")))
  '      objEmployee.Employee_Name = sqlReader.GetString(sqlReader.GetOrdinal("Emp_Name"))
  '      objEmployee.Pseudo_ID = sqlReader.GetString(sqlReader.GetOrdinal("Pseudo_ID"))
  '      objEmployee.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
  '      objEmployee.OrgStruct_Code = sqlReader.GetString(sqlReader.GetOrdinal("OrgStruct_Code"))
  '      If (sqlReader.GetValue(sqlReader.GetOrdinal("Short_Name")).Equals(DBNull.Value)) Then
  '        objEmployee.OrgStruct_Short_Name = sqlReader.GetString(sqlReader.GetOrdinal("OrgStruct_Code"))
  '      Else
  '        objEmployee.OrgStruct_Short_Name = sqlReader.GetString(sqlReader.GetOrdinal("Short_Name"))
  '      End If
  '      If (sqlReader.GetValue(sqlReader.GetOrdinal("Joined_Date")).Equals(DBNull.Value)) Then
  '        objEmployee.Joined_Date = ""
  '      Else
  '        objEmployee.Joined_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Joined_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
  '      End If
  '      objEmployee.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))

  '      If (sqlReader.GetValue(sqlReader.GetOrdinal("xStatusDesc")).Equals(DBNull.Value)) Then
  '        objEmployee.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
  '      Else
  '        objEmployee.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("xStatusDesc"))
  '      End If
  '      If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Reporting_To")).Equals(DBNull.Value)) Then
  '        objEmployee.ReportingTo_ID = sqlReader.GetString(sqlReader.GetOrdinal("Reporting_To"))
  '      End If
  '      lstEmployee.Add(objEmployee)
  '    End While
  '    sqlReader.Close()

  '  Catch ex As SqlException
  '    rObjMessage.MsgCode = "GettingEmployees"
  '    rObjMessage.MsgType = "E"
  '    rObjMessage.MsgNumber = ex.Number
  '    Throw
  '  Finally
  '    conSQL.Close()
  '    conSQL.Dispose()
  '  End Try

  '  Return lstEmployee

  'End Function

  Public Shared Function GetEmployeesByPseudoID(ByVal rStrCompanyCode As String, ByVal rStrPseudoID As String, ByRef rObjMessage As MessageObject) As List(Of Employee) 'ok

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master records.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim objEmployee As Employee
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim lstEmployee As List(Of Employee) = New List(Of Employee)
    Dim strSQL As String = ""

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Select a.Company_Code, a.Emp_ID, a.Emp_Name, a.Pseudo_ID, "
      strSQL = strSQL & "       a.OrgStruct_Code, c.Short_Name, a.Status, b.Description as xStatusDesc, a.Joined_Date "
      strSQL = strSQL & "From   Employee_Head as a "
      strSQL = strSQL & "         Left Join SYS_EmployeeHeadStatus as b on a.Status = b.Code and a.Company_Code = b.Company_Code "
      strSQL = strSQL & "         Left Join OrgStruct_Head as c on a.OrgStruct_Code = c.OrgStruct_Code and a.Company_Code = c.Company_Code "
      strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
      strSQL = strSQL & "       (a.Pseudo_ID    = @pseudo_id)  "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)

      sqlCmd.Parameters.AddWithValue("@pseudo_id", rStrPseudoID)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objEmployee = New Employee(sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID")))
        objEmployee.Employee_Name = sqlReader.GetString(sqlReader.GetOrdinal("Emp_Name"))
        objEmployee.Pseudo_ID = sqlReader.GetString(sqlReader.GetOrdinal("Pseudo_ID"))
        objEmployee.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
        objEmployee.OrgStruct_Code = sqlReader.GetString(sqlReader.GetOrdinal("OrgStruct_Code"))
        If (sqlReader.GetValue(sqlReader.GetOrdinal("Short_Name")).Equals(DBNull.Value)) Then
          objEmployee.OrgStruct_Short_Name = sqlReader.GetString(sqlReader.GetOrdinal("OrgStruct_Code"))
        Else
          objEmployee.OrgStruct_Short_Name = sqlReader.GetString(sqlReader.GetOrdinal("Short_Name"))
        End If
        objEmployee.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
        If (sqlReader.GetValue(sqlReader.GetOrdinal("Joined_Date")).Equals(DBNull.Value)) Then
          objEmployee.Joined_Date = ""
        Else
          objEmployee.Joined_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Joined_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
        End If
        If (sqlReader.GetValue(sqlReader.GetOrdinal("xStatusDesc")).Equals(DBNull.Value)) Then
          objEmployee.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
        Else
          objEmployee.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("xStatusDesc"))
        End If

        lstEmployee.Add(objEmployee)
      End While
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingEmployees"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return lstEmployee

  End Function

  Public Shared Function GetEmployeesByPhysicalLastDate(ByVal rStrCompanyCode As String, ByVal rIntDaysBefore As Integer, ByRef rObjMessage As MessageObject) As List(Of Employee) 'ok

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master records.  (ei ei)                                          ---
    '-----------------------------------------------------------------------------------------

    Dim objEmployee As Employee
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim lstEmployee As List(Of Employee) = New List(Of Employee)
    Dim strSQL As String = ""

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "SELECT a.Company_Code, a.Emp_ID, a.Emp_Name, a.Pseudo_ID, "
      strSQL = strSQL & "       a.OrgStruct_Code, c.Short_Name, a.Status, b.Description as xStatusDesc, a.Joined_Date, a.PhysicalLast_Date, "
      strSQL = strSQL & "       a.Reporting_To, a.HOD_ID, "
      strSQL = strSQL & "       d.Email, e.Email as ReportingTo_Email,f.Email as HOD_Email "
      strSQL = strSQL & "FROM   Employee_Head as a "
      strSQL = strSQL & "       LEFT JOIN SYS_EmployeeHeadStatus as b ON a.Status = b.Code AND a.Company_Code = b.Company_Code "
      strSQL = strSQL & "       LEFT JOIN OrgStruct_Head as c ON a.OrgStruct_Code = c.OrgStruct_Code AND a.Company_Code = c.Company_Code "
      strSQL = strSQL & "       LEFT JOIN Employee_Email as d ON a.Emp_ID=d.Emp_ID  AND d.[Primary] ='Y' "
      strSQL = strSQL & "       INNER JOIN Employee_Email e ON a.Reporting_To=e.Emp_ID  AND e.[Primary] ='Y' "
      strSQL = strSQL & "       INNER JOIN Employee_Email f ON a.HOD_ID=f.Emp_ID  AND f.[Primary] ='Y' "
      strSQL = strSQL & "WHERE  (a.Company_Code = @company_code) AND "
      strSQL = strSQL & "       (a.PhysicalLast_Date IS NOT NULL AND "
      'strSQL = strSQL & "       (DateDiff(d,GETDATE(),a.PhysicalLast_Date)= @daysBefore OR DateDiff(d,GETDATE(),a.PhysicalLast_Date)= 0)) AND "
      strSQL = strSQL & "       (DateDiff(d,GETDATE(),a.PhysicalLast_Date)between 0 and  @daysBefore ) ) AND "
      strSQL = strSQL & "       (a.PhysicalLast_Reminder IS NULL OR a.PhysicalLast_Reminder<>'Y')"
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)

      sqlCmd.Parameters.AddWithValue("@daysBefore", rIntDaysBefore)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objEmployee = New Employee(sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID")))
        objEmployee.Employee_Name = sqlReader.GetString(sqlReader.GetOrdinal("Emp_Name"))
        objEmployee.Pseudo_ID = sqlReader.GetString(sqlReader.GetOrdinal("Pseudo_ID"))
        objEmployee.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
        objEmployee.OrgStruct_Code = sqlReader.GetString(sqlReader.GetOrdinal("OrgStruct_Code"))
        If (sqlReader.GetValue(sqlReader.GetOrdinal("Short_Name")).Equals(DBNull.Value)) Then
          objEmployee.OrgStruct_Short_Name = sqlReader.GetString(sqlReader.GetOrdinal("OrgStruct_Code"))
        Else
          objEmployee.OrgStruct_Short_Name = sqlReader.GetString(sqlReader.GetOrdinal("Short_Name"))
        End If
        objEmployee.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
        If (sqlReader.GetValue(sqlReader.GetOrdinal("Joined_Date")).Equals(DBNull.Value)) Then
          objEmployee.Joined_Date = ""
        Else
          objEmployee.Joined_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Joined_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
        End If
        If (sqlReader.GetValue(sqlReader.GetOrdinal("xStatusDesc")).Equals(DBNull.Value)) Then
          objEmployee.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
        Else
          objEmployee.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("xStatusDesc"))
        End If
        If (sqlReader.GetValue(sqlReader.GetOrdinal("Email")).Equals(DBNull.Value)) Then
          objEmployee.Email = ""
        Else
          objEmployee.Email = sqlReader.GetString(sqlReader.GetOrdinal("Email"))
        End If
        If (sqlReader.GetValue(sqlReader.GetOrdinal("PhysicalLast_Date")).Equals(DBNull.Value)) Then
          objEmployee.PhysicalLast_Date = ""
        Else
          objEmployee.PhysicalLast_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("PhysicalLast_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
        End If

        If (sqlReader.GetValue(sqlReader.GetOrdinal("Reporting_To")).Equals(DBNull.Value)) Then
          objEmployee.ReportingTo_ID = ""
        Else
          objEmployee.ReportingTo_ID = sqlReader.GetString(sqlReader.GetOrdinal("Reporting_To"))
        End If

        If (sqlReader.GetValue(sqlReader.GetOrdinal("HOD_ID")).Equals(DBNull.Value)) Then
          objEmployee.HOD_ID = ""
        Else
          objEmployee.HOD_ID = sqlReader.GetString(sqlReader.GetOrdinal("HOD_ID"))
        End If
        If (sqlReader.GetValue(sqlReader.GetOrdinal("ReportingTo_Email")).Equals(DBNull.Value)) Then
          objEmployee.ReportingTo_Email = ""
        Else
          objEmployee.ReportingTo_Email = sqlReader.GetString(sqlReader.GetOrdinal("HOD_Email"))
        End If
        If (sqlReader.GetValue(sqlReader.GetOrdinal("HOD_Email")).Equals(DBNull.Value)) Then
          objEmployee.HOD_Email = ""
        Else
          objEmployee.HOD_Email = sqlReader.GetString(sqlReader.GetOrdinal("HOD_Email"))
        End If
        lstEmployee.Add(objEmployee)
      End While
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingEmployees"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return lstEmployee

  End Function

  Public Shared Function GetEmployeeList(ByVal rStrCompanyCode As String, ByVal rStrEmployeeID As String, ByVal rStrEmployeeName As String, ByVal rStrOrgStructShortName As String, ByVal rStrEmail As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of Employee) 'ok

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master records.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim objEmployee As Employee
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim lstEmployee As List(Of Employee) = New List(Of Employee)
    Dim strSQL As String = ""

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Select Distinct a.Company_Code, a.Emp_ID, a.Emp_Name, a.Emp_ID as Pseudo_ID, "
      strSQL = strSQL & "       a.OrgStruct_Code, c.Short_Name, a.Status, b.Description as xStatusDesc, "
      strSQL = strSQL & "       d.Email, d.[Primary] "
      strSQL = strSQL & "From   Employee_Head as a "
      strSQL = strSQL & "         Left Join SYS_EmployeeHeadStatus as b on a.Status = b.Code and a.Company_Code = b.Company_Code "
      strSQL = strSQL & "         Left Join OrgStruct_Head as c on a.OrgStruct_Code = c.OrgStruct_Code and a.Company_Code = c.Company_Code "
      strSQL = strSQL & "         Left Join Employee_Email d on a.Company_Code = d.Company_Code and a.Emp_ID = d.Emp_ID "
      strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
      strSQL = strSQL & "       (a.Emp_ID       like @emp_id) and "
      strSQL = strSQL & "       (a.Emp_Name     like @emp_name) and "
      strSQL = strSQL & "       (c.Short_Name   like @orgstruct_short_name ) and "
      strSQL = strSQL & "       (a.Status       = @status ) and "
      strSQL = strSQL & "       (c.Status       = @status) and "
      strSQL = strSQL & "       (d.Email        like @email) "
      strSQL = strSQL & "  UNION  "
      strSQL = strSQL & "Select a.Company_Code, a.Emp_ID, a.Emp_Name, a.Pseudo_ID as Pseudo_ID, "
      strSQL = strSQL & "       a.OrgStruct_Code, c.Short_Name, a.Status, b.Description as xStatusDesc, "
      strSQL = strSQL & "       d.Email, d.[Primary] "
      strSQL = strSQL & "From   Employee_Head as a "
      strSQL = strSQL & "         Left Join SYS_EmployeeHeadStatus as b on a.Status = b.Code and a.Company_Code = b.Company_Code "
      strSQL = strSQL & "         Left Join OrgStruct_Head as c on a.OrgStruct_Code = c.OrgStruct_Code and a.Company_Code = c.Company_Code "
      strSQL = strSQL & "         Left Join Employee_Email d on a.Company_Code = d.Company_Code and a.Emp_ID = d.Emp_ID "
      strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
      strSQL = strSQL & "       (a.Emp_Name     like @emp_name) and "
      strSQL = strSQL & "       (a.Pseudo_ID    like @emp_id) and a.Pseudo_ID <> '' and a.Pseudo_ID is not null and "
      strSQL = strSQL & "       (c.Short_Name   like @orgstruct_short_name) and "
      strSQL = strSQL & "       (a.Status       = @status) and "
      strSQL = strSQL & "       (c.Status       = @status) and "
      strSQL = strSQL & "       (d.Email        like @email) "
      strSQL = strSQL & "Order  By " & EmployeeDB.GetEmployeeListTableSortBy(rStrSort) & " "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@emp_id", "%" & rStrEmployeeID & "%")
      sqlCmd.Parameters.AddWithValue("@emp_name", "%" & rStrEmployeeName & "%")
      sqlCmd.Parameters.AddWithValue("@orgstruct_short_name", "%" & rStrOrgStructShortName & "%")
      sqlCmd.Parameters.AddWithValue("@status", GeneralManager.GetStatusActive)
      sqlCmd.Parameters.AddWithValue("@email", "%" & rStrEmail & "%")
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objEmployee = New Employee(sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID")))
        objEmployee.Employee_Name = sqlReader.GetString(sqlReader.GetOrdinal("Emp_Name"))
        objEmployee.Pseudo_ID = sqlReader.GetString(sqlReader.GetOrdinal("Pseudo_ID"))
        objEmployee.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
        objEmployee.OrgStruct_Code = sqlReader.GetString(sqlReader.GetOrdinal("OrgStruct_Code"))
        objEmployee.OrgStruct_Short_Name = sqlReader.GetString(sqlReader.GetOrdinal("Short_Name"))
        objEmployee.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
        objEmployee.Email = sqlReader.GetString(sqlReader.GetOrdinal("Email"))

        If (sqlReader.GetValue(sqlReader.GetOrdinal("xStatusDesc")).Equals(DBNull.Value)) Then
          objEmployee.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
        Else
          objEmployee.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("xStatusDesc"))
        End If


        lstEmployee.Add(objEmployee)
      End While
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingEmployees"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return lstEmployee

  End Function

  Public Shared Function GetEmployeeInformation(ByVal rStrCompanyCode As String, ByVal rStrEmpID As String, ByRef rObjMessage As MessageObject) As Employee

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a master record.                                           ---
    '-----------------------------------------------------------------------------------------

    Dim objEmployee As Employee = Nothing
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
      strSQL = strSQL & "From   Employee_Head "
      strSQL = strSQL & "Where  (Company_Code   = @company_code) and "
      strSQL = strSQL & "       (Emp_ID = @emp_id or Pseudo_ID = @emp_id) "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@emp_id", rStrEmpID)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objEmployee = New Employee(sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID")))
        objEmployee.Employee_Name = sqlReader.GetString(sqlReader.GetOrdinal("Emp_Name"))
        objEmployee.Pseudo_ID = sqlReader.GetString(sqlReader.GetOrdinal("Pseudo_ID"))
        objEmployee.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
        objEmployee.OrgStruct_Code = sqlReader.GetString(sqlReader.GetOrdinal("OrgStruct_Code"))
        objEmployee.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Dept_Code")).Equals(DBNull.Value)) Then
          objEmployee.Department_Code = sqlReader.GetString(sqlReader.GetOrdinal("Dept_Code"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Position_Type")).Equals(DBNull.Value)) Then
          objEmployee.PositionType_Code = sqlReader.GetString(sqlReader.GetOrdinal("Position_Type"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Designation")).Equals(DBNull.Value)) Then
          objEmployee.Designation = sqlReader.GetString(sqlReader.GetOrdinal("Designation"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Reporting_To")).Equals(DBNull.Value)) Then
          objEmployee.ReportingTo_ID = sqlReader.GetString(sqlReader.GetOrdinal("Reporting_To"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("HOD_ID")).Equals(DBNull.Value)) Then
          objEmployee.HOD_ID = sqlReader.GetString(sqlReader.GetOrdinal("HOD_ID"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Ext_Number")).Equals(DBNull.Value)) Then
          objEmployee.Ext_Number = sqlReader.GetString(sqlReader.GetOrdinal("Ext_Number"))
        End If

        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Location")).Equals(DBNull.Value)) Then
          objEmployee.Location = sqlReader.GetString(sqlReader.GetOrdinal("Location"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("AD_Acct")).Equals(DBNull.Value)) Then
          objEmployee.AD_Account = sqlReader.GetString(sqlReader.GetOrdinal("AD_Acct"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Remarks")).Equals(DBNull.Value)) Then
          objEmployee.Remarks = sqlReader.GetString(sqlReader.GetOrdinal("Remarks"))
        End If
        If (sqlReader.GetValue(sqlReader.GetOrdinal("Joined_Date")).Equals(DBNull.Value)) Then
          objEmployee.Joined_Date = ""
        Else
          objEmployee.Joined_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Joined_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
        End If
        objEmployee.Section_ID = EmployeeManager.GetEmployeeObjectProperty().Section_ID
      End While
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingEmployee"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return objEmployee

  End Function

  Public Shared Function GetEmployee(ByVal rStrCompanyCode As String, ByVal rStrEmpID As String, ByRef rObjMessage As MessageObject) As Employee

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a master record.                                           ---
    '-----------------------------------------------------------------------------------------

    Dim objEmployee As Employee = Nothing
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
      strSQL = strSQL & "From   Employee_Head "
      strSQL = strSQL & "Where  (Company_Code   = @company_code) and "
      strSQL = strSQL & "       (Emp_ID = @emp_id) "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@emp_id", rStrEmpID)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objEmployee = New Employee(sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID")))
        objEmployee.Employee_Name = sqlReader.GetString(sqlReader.GetOrdinal("Emp_Name"))
        objEmployee.Pseudo_ID = sqlReader.GetString(sqlReader.GetOrdinal("Pseudo_ID"))
        objEmployee.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
        objEmployee.OrgStruct_Code = sqlReader.GetString(sqlReader.GetOrdinal("OrgStruct_Code"))

        objEmployee.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Dept_Code")).Equals(DBNull.Value)) Then
          objEmployee.Department_Code = sqlReader.GetString(sqlReader.GetOrdinal("Dept_Code"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Position_Type")).Equals(DBNull.Value)) Then
          objEmployee.PositionType_Code = sqlReader.GetString(sqlReader.GetOrdinal("Position_Type"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Designation")).Equals(DBNull.Value)) Then
          objEmployee.Designation = sqlReader.GetString(sqlReader.GetOrdinal("Designation"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Reporting_To")).Equals(DBNull.Value)) Then
          objEmployee.ReportingTo_ID = sqlReader.GetString(sqlReader.GetOrdinal("Reporting_To"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("HOD_ID")).Equals(DBNull.Value)) Then
          objEmployee.HOD_ID = sqlReader.GetString(sqlReader.GetOrdinal("HOD_ID"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Ext_Number")).Equals(DBNull.Value)) Then
          objEmployee.Ext_Number = sqlReader.GetString(sqlReader.GetOrdinal("Ext_Number"))
        End If

        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Location")).Equals(DBNull.Value)) Then
          objEmployee.Location = sqlReader.GetString(sqlReader.GetOrdinal("Location"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("AD_Acct")).Equals(DBNull.Value)) Then
          objEmployee.AD_Account = sqlReader.GetString(sqlReader.GetOrdinal("AD_Acct"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Remarks")).Equals(DBNull.Value)) Then
          objEmployee.Remarks = sqlReader.GetString(sqlReader.GetOrdinal("Remarks"))
        End If

        If (sqlReader.GetValue(sqlReader.GetOrdinal("Joined_Date")).Equals(DBNull.Value)) Then
          objEmployee.Joined_Date = ""
        Else
          objEmployee.Joined_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Joined_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
        End If
        objEmployee.Section_ID = EmployeeManager.GetEmployeeObjectProperty().Section_ID
      End While
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingEmployee"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return objEmployee

  End Function

  Public Shared Function GetEmployeeCreationLastUpdated(ByVal rStrCompanyCode As String, ByVal rStrCode As String, ByRef rObjMessage As MessageObject) As Employee

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master audit information.                                  ---
    '-----------------------------------------------------------------------------------------

    Dim objEmployee As Employee = Nothing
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
      strSQL = strSQL & "From   Employee_Head as a "
      strSQL = strSQL & "         Left Join User_Head as b on a.Created_By     = b.User_ID and a.Company_code = b.Company_Code "
      strSQL = strSQL & "         Left Join User_Head as c on a.LastUpdated_By = c.User_ID and a.Company_code = c.Company_Code "
      strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
      strSQL = strSQL & "       (a.Emp_ID = @code) "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@code", rStrCode)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objEmployee = New Employee()
        objEmployee.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
        objEmployee.Creation_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date"))
        objEmployee.LastUpdated_By = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
        objEmployee.LastUpdated_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("LastUpdated_Date"))

        If (sqlReader.GetValue(sqlReader.GetOrdinal("xCreation_By_Name")).Equals(DBNull.Value)) Then
          objEmployee.Created_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
        Else
          objEmployee.Created_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("xCreation_By_Name"))
        End If

        If (sqlReader.GetValue(sqlReader.GetOrdinal("xLastUpdated_By_Name")).Equals(DBNull.Value)) Then
          objEmployee.LastUpdated_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
        Else
          objEmployee.LastUpdated_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("xLastUpdated_By_Name"))
        End If

      End While
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingEmployeeCreationLastUpdated"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return objEmployee

  End Function

  Public Shared Function GetSYS_EmployeeHeadStatusList(ByVal rStrCompanyCode As String, ByRef rObjMessage As MessageObject) As DataSet

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master list information.                                   ---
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
      strSQL = strSQL & "From   SYS_EmployeeHeadStatus "
      strSQL = strSQL & "Where  Company_Code = @company_code "
      strSQL = strSQL & "Order  By Sequence "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlAdapter = New SqlDataAdapter(sqlCmd)
      sqlAdapter.Fill(dtsThis)

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingEmployeeList"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return dtsThis

  End Function

  Public Shared Function GetSYS_EmployeeHeadStatus(ByVal rStrCompanyCode As String, ByVal rStrCode As String, ByRef rObjMessage As MessageObject) As Employee

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a master record.                                           ---
    '-----------------------------------------------------------------------------------------

    Dim objEmployee As Employee = Nothing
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
      strSQL = strSQL & "From   SYS_EmployeeHeadStatus "
      strSQL = strSQL & "Where  (Company_Code = @company_code) and "
      strSQL = strSQL & "       (Code = @code) "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@code", rStrCode)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objEmployee = New Employee(sqlReader.GetString(sqlReader.GetOrdinal("Code")))
        '--- Standard
        objEmployee.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Description"))
        objEmployee.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
      End While
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingEmployee"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return objEmployee

  End Function

  Public Shared Sub InsertUpdateEmployee(ByVal rObjEmployee As Employee, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section inserts/updates master record.                                   ---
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

      If (rObjEmployee.Action = "INSERT") Then 'INSERT
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "Insert Into Employee_Head ( "
        strSQL = strSQL & "  Company_Code, "
        strSQL = strSQL & "  Emp_ID, "
        strSQL = strSQL & "  Emp_Name, "
        strSQL = strSQL & "  Pseudo_ID, "
        strSQL = strSQL & "  OrgStruct_Code, "
        strSQL = strSQL & "  Joined_Date, "
        strSQL = strSQL & "  Designation, "
        strSQL = strSQL & "  Ext_Number, "
        strSQL = strSQL & "  DID_Number, "
        strSQL = strSQL & "  Location, "
        strSQL = strSQL & "  Remarks, "
        strSQL = strSQL & "  Dept_Code,"
        strSQL = strSQL & "  HOD_ID,"
        strSQL = strSQL & "  Position_Type,"
        strSQL = strSQL & "  AD_Acct,"
        strSQL = strSQL & "  Reporting_To,"
        strSQL = strSQL & "  Status, "
        strSQL = strSQL & "  Created_By, "
        strSQL = strSQL & "  Creation_Date, "
        strSQL = strSQL & "  LastUpdated_By, "
        strSQL = strSQL & "  LastUpdated_Date) "
        strSQL = strSQL & "Values ( "
        strSQL = strSQL & "  @company_code, "
        strSQL = strSQL & "  @emp_id, "
        strSQL = strSQL & "  @emp_name, "
        strSQL = strSQL & "  @pseudo_id, "
        strSQL = strSQL & "  @orgstruct_code, "
        strSQL = strSQL & "  @joined_date, "
        strSQL = strSQL & "  @designation, "
        strSQL = strSQL & "  @ext_number, "
        strSQL = strSQL & "  @did_number, "
        strSQL = strSQL & "  @location, "
        strSQL = strSQL & "  @remarks, "
        strSQL = strSQL & "  @dept_code, "
        strSQL = strSQL & "  @hod_id, "
        strSQL = strSQL & "  @position_type, "
        strSQL = strSQL & "  @ad_account, "
        strSQL = strSQL & "  @reporting_to, "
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
        strSQL = strSQL & "Update Employee_Head "
        strSQL = strSQL & "Set    Emp_Name          = @emp_name, "
        strSQL = strSQL & "       Pseudo_ID         = @pseudo_id, "
        strSQL = strSQL & "       OrgStruct_Code    = @orgstruct_code, "
        strSQL = strSQL & "       Joined_Date       = @joined_date, "
        strSQL = strSQL & "       Designation       = @designation, "
        strSQL = strSQL & "       Ext_Number        = @ext_number, "
        strSQL = strSQL & "       DID_Number        = @did_number, "
        strSQL = strSQL & "       Location          = @location, "
        strSQL = strSQL & "       Remarks           = @remarks, "
        strSQL = strSQL & "       Dept_Code         = @dept_code,"
        strSQL = strSQL & "       HOD_ID            = @hod_id,"
        strSQL = strSQL & "       Position_Type     = @position_type,"
        strSQL = strSQL & "       AD_Acct           = @ad_account,"
        strSQL = strSQL & "       Reporting_To      = @reporting_to,"
        strSQL = strSQL & "       Status            = @status, "
        strSQL = strSQL & "       LastUpdated_By    = @lastupdated_by, "
        strSQL = strSQL & "       LastUpdated_Date  = getdate() "
        strSQL = strSQL & "Where  Company_Code      = @company_code and "
        strSQL = strSQL & "       Emp_ID            = @emp_id "
        '------------------------------------------------------------------------------------------------
      End If

      sqlCmd.CommandText = strSQL

      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rObjEmployee.Company_Code)
      sqlCmd.Parameters.AddWithValue("@emp_id", rObjEmployee.Employee_ID.ToUpper)
      sqlCmd.Parameters.AddWithValue("@emp_name", rObjEmployee.Employee_Name)
      sqlCmd.Parameters.AddWithValue("@pseudo_id", rObjEmployee.Pseudo_ID.ToUpper)
      sqlCmd.Parameters.AddWithValue("@orgstruct_code", rObjEmployee.OrgStruct_Code)

      sqlCmd.Parameters.AddWithValue("@designation", rObjEmployee.Designation)

      sqlCmd.Parameters.AddWithValue("@ext_number", rObjEmployee.Ext_Number)
      sqlCmd.Parameters.AddWithValue("@did_number", rObjEmployee.DID_Number)

      sqlCmd.Parameters.AddWithValue("@dept_code", rObjEmployee.Department_Code)
      sqlCmd.Parameters.AddWithValue("@hod_id", rObjEmployee.HOD_ID)
      sqlCmd.Parameters.AddWithValue("@position_type", rObjEmployee.PositionType_Code)
      sqlCmd.Parameters.AddWithValue("@ad_account", rObjEmployee.AD_Account)
      sqlCmd.Parameters.AddWithValue("@reporting_to", rObjEmployee.ReportingTo_ID)

      sqlCmd.Parameters.AddWithValue("@location", rObjEmployee.Location)
      sqlCmd.Parameters.AddWithValue("@remarks", rObjEmployee.Remarks)
      sqlCmd.Parameters.AddWithValue("@status", rObjEmployee.Status)
      sqlCmd.Parameters.AddWithValue("@joined_date", IIf(rObjEmployee.Joined_Date = "", DBNull.Value, rObjEmployee.Joined_Date))
      sqlCmd.Parameters.AddWithValue("@created_by", rObjEmployee.Created_By)
      sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjEmployee.LastUpdated_By)
      sqlCmd.ExecuteNonQuery()
      trnSQL.Commit()

    Catch ex As SqlException
      trnSQL.Rollback()
      If (ex.Number = 2627 Or ex.Number = 2601) Then
        rObjMessage.MsgCode = "DuplicationRecordEmployee"
        rObjMessage.MsgType = "W"
      Else
        rObjMessage.MsgCode = "InsertingUpdatingEmployee"
        rObjMessage.MsgType = "E"
      End If
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      trnSQL.Dispose()
      conSQL.Close()
      conSQL.Dispose()
    End Try
    rObjMessage.ReturnKey = rObjEmployee.Employee_ID
  End Sub

  Public Shared Sub DeleteEmployee(ByVal rObjEmployee As Employee, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section deletes master record.                                           ---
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
      strSQL = strSQL & "Delete From Employee_Head "
      strSQL = strSQL & "Where  Company_Code  = @company_code and "
      strSQL = strSQL & "       Emp_ID        = @emp_id "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rObjEmployee.Company_Code)
      sqlCmd.Parameters.AddWithValue("@emp_id", rObjEmployee.Employee_ID)
      sqlCmd.ExecuteNonQuery()

      trnSQL.Commit()

    Catch ex As SqlException
      trnSQL.Rollback()
      rObjMessage.MsgCode = "DeletingEmployee"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      trnSQL.Dispose()
      conSQL.Close()
      conSQL.Dispose()
    End Try

  End Sub

  Public Shared Sub UpdatePhysicalLastReminder(ByVal rObjEmployee As Employee, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section update PhysicalLast_Reminder .                                   ---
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

      If (rObjEmployee.Action = "UPDATE") Then 'UPDATE       

        '------------------------------------------------------------------------------------------------
        'UPDATE
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "UPDATE Employee_Head "
        strSQL = strSQL & "SET    PhysicalLast_Reminder = @physicallst_reminder "
        strSQL = strSQL & "WHERE  Company_Code      = @company_code AND "
        strSQL = strSQL & "       Emp_ID            = @emp_id "
        '------------------------------------------------------------------------------------------------
      End If

      sqlCmd.CommandText = strSQL

      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rObjEmployee.Company_Code)
      sqlCmd.Parameters.AddWithValue("@emp_id", rObjEmployee.Employee_ID.ToUpper)
      sqlCmd.Parameters.AddWithValue("@physicallst_reminder", rObjEmployee.PhysicalLast_Reminder)
      sqlCmd.ExecuteNonQuery()
      trnSQL.Commit()

    Catch ex As SqlException
      trnSQL.Rollback()
      rObjMessage.MsgCode = "UpdatingPhysicalLastReminder"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      trnSQL.Dispose()
      conSQL.Close()
      conSQL.Dispose()
    End Try
    rObjMessage.ReturnKey = rObjEmployee.Employee_ID
  End Sub


  Public Shared Function GetEmployeeEmailByUserGroup(ByVal rStrCompanyCode As String, ByVal rStrUserGroupCode As String, ByRef rObjMessage As MessageObject) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master records.                                            ---
    '-----------------------------------------------------------------------------------------
     
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim StrEmail As String = ""
    Dim strSQL As String = ""

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & " SELECT EE.Email   "
      strSQL = strSQL & " FROM User_Group UG "
      strSQL = strSQL & " 	JOIN User_Head U ON UG.Company_Code = U.Company_Code AND UG.User_ID = U.User_ID  "
      strSQL = strSQL & " 	JOIN Employee_Head EH ON UG.Company_Code = EH.Company_Code AND  EH.Emp_ID = U.Emp_ID "
      strSQL = strSQL & " 	JOIN Employee_Email EE ON  UG.Company_Code = EE.Company_Code AND  EE.Emp_ID = EH.Emp_ID  "
      strSQL = strSQL & " WHERE UG.Company_Code = @Company_Code "
      strSQL = strSQL & " and UG.Group_Code = @Group_Code "
      strSQL = strSQL & " and [Primary] = @Yes "
      strSQL = strSQL & " and U.Status =  @ActiveStatus "
      strSQL = strSQL & " and EH.Status = @ActiveStatus "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@Group_Code", rStrUserGroupCode)
      sqlCmd.Parameters.AddWithValue("@Yes", GeneralManager.GetYesCode)
      sqlCmd.Parameters.AddWithValue("@ActiveStatus", GeneralManager.GetStatusActive)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      StrEmail = ""

      While sqlReader.Read()
        StrEmail = StrEmail + HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("Email"))) + ";"
      End While
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingEmployees"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return StrEmail

  End Function
#End Region

#Region "Public function Employee Email"

  Public Shared Function GetEmployeeEmails(ByVal rStrCompanyCode As String, ByVal rStrEmployeeID As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of Employee) 'ok

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master records.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim objEmployee As Employee
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim lstEmployee As List(Of Employee) = New List(Of Employee)
    Dim strSQL As String = ""

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Select a.* "
      strSQL = strSQL & "From   Employee_Email as a "
      'strSQL = strSQL & "         Left Join SYS_YesNo as b on a.Primary = b.Code and a.Company_Code = b.Company_Code "
      strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
      strSQL = strSQL & "       (a.Emp_ID       = @emp_id)  "
      strSQL = strSQL & "Order  By " & EmployeeDB.GetEmployeeEmailTableSortBy(rStrSort) & " "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@emp_id", rStrEmployeeID)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objEmployee = New Employee(sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID")))
        objEmployee.Email = sqlReader.GetString(sqlReader.GetOrdinal("Email"))
        objEmployee.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
        objEmployee.Primary = sqlReader.GetString(sqlReader.GetOrdinal("Primary"))
        lstEmployee.Add(objEmployee)
      End While
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingEmployees"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return lstEmployee

  End Function

  Public Shared Sub InsertEmployeeEmail(ByVal rObjEmployee As Employee, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section inserts Employee Email record.                                   ---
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
      strSQL = strSQL & "Insert Into Employee_Email ( "
      strSQL = strSQL & "  Company_Code, "
      strSQL = strSQL & "  Emp_ID, "
      strSQL = strSQL & "  Email, "
      strSQL = strSQL & "  [Primary] ) "
      strSQL = strSQL & "Values ( "
      strSQL = strSQL & "  @company_code, "
      strSQL = strSQL & "  @emp_id, "
      strSQL = strSQL & "  @email, "
      strSQL = strSQL & "  @primary "
      strSQL = strSQL & ") "

      sqlCmd.CommandText = strSQL

      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rObjEmployee.Company_Code)
      sqlCmd.Parameters.AddWithValue("@emp_id", rObjEmployee.Employee_ID)
      sqlCmd.Parameters.AddWithValue("@email", rObjEmployee.Email)
      sqlCmd.Parameters.AddWithValue("@primary", rObjEmployee.Primary)
      sqlCmd.ExecuteNonQuery()
      trnSQL.Commit()

    Catch ex As SqlException
      trnSQL.Rollback()
      If (ex.Number = 2627 Or ex.Number = 2601) Then
        rObjMessage.MsgCode = "DuplicationRecordEmployeeEmail"
        rObjMessage.MsgType = "W"
      Else
        rObjMessage.MsgCode = "InsertingUpdatingEmployeeEmail"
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

  Public Shared Sub DeleteEmployeeEmails(ByVal rStrCompanyCode As String, ByVal rStrEmployeeID As String, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section deletes Employee Email record.                                           ---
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
      strSQL = strSQL & "Delete From Employee_Email "
      strSQL = strSQL & "Where  Company_Code  = @company_code and "
      strSQL = strSQL & "       Emp_ID        = @emp_id "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@emp_id", rStrEmployeeID)
      sqlCmd.ExecuteNonQuery()

      trnSQL.Commit()

    Catch ex As SqlException
      trnSQL.Rollback()
      rObjMessage.MsgCode = "DeletingEmployeeEmail"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      trnSQL.Dispose()
      conSQL.Close()
      conSQL.Dispose()
    End Try

  End Sub

  Public Shared Sub DeleteEmployeeEmail(ByVal rObjEmployee As Employee, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section deletes Employee Email record.                                           ---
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
      strSQL = strSQL & "Delete From Employee_Email "
      strSQL = strSQL & "Where  Company_Code  = @company_code and "
      strSQL = strSQL & "       Emp_ID        = @emp_id and "
      strSQL = strSQL & "       Email         = @email "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rObjEmployee.Company_Code)
      sqlCmd.Parameters.AddWithValue("@emp_id", rObjEmployee.Employee_ID)
      sqlCmd.Parameters.AddWithValue("@email", rObjEmployee.Email)

      sqlCmd.ExecuteNonQuery()

      trnSQL.Commit()

    Catch ex As SqlException
      trnSQL.Rollback()
      rObjMessage.MsgCode = "DeletingEmployeeEmail"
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

#Region "Public Functions (Delegation)"

  Public Shared Function GetRequesterDelegations(ByVal rStrCompanyCode As String, ByVal rStrRequesterID As String, ByVal rStrRequesterName As String, ByVal rStrDelegateeName As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of Employee) 'ok

    '-----------------------------------------------------------------------------------------
    '---  1. This section bind users records.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim objEmployee As Employee
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim lstEmployee As List(Of Employee) = New List(Of Employee)
    Dim strSQL As String = ""
    Dim i As Integer = 0

    Dim lstSystemCode As List(Of String) = New List(Of String)


    conSQL = New SqlConnection(GeneralManager.GetConnectionString())
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "select a.Unikey, a.Company_Code, a.Requester_ID, b.User_Name as Requester_Name, a.Delegatee_ID, c.User_Name as Delegatee_Name, a.Delegate_Period_From, a.Delegate_Period_To   "
      strSQL = strSQL & "FROM   Requester_Delegation a "
      strSQL = strSQL & "         Left Join User_Head b on a.Company_Code = b.Company_Code and a.Requester_ID = b.User_ID "
      strSQL = strSQL & "         Left Join User_Head c on a.Company_Code = c.Company_Code and a.Delegatee_ID = c.User_ID "
      strSQL = strSQL & "Where  (b.User_Name like @requester_name or @requester_name is null) and "
      strSQL = strSQL & "       (c.User_Name like @delegatee_name or @delegatee_name is null) and "
      strSQL = strSQL & "       (a.Requester_ID like @requester_id or @requester_id is null) and "
      strSQL = strSQL & "       a.Company_Code = @company_code "
      strSQL = strSQL & "Order  By " & EmployeeDB.GetDelegationTableSortBy(rStrSort) & " "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@current_user_id", GeneralManager.GetCurrentUserID)
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@requester_id", IIf(rStrRequesterID = "", DBNull.Value, rStrRequesterID))
      sqlCmd.Parameters.AddWithValue("@requester_name", IIf(rStrRequesterName = "", DBNull.Value, "%" & rStrRequesterName & "%"))
      sqlCmd.Parameters.AddWithValue("@delegatee_name", IIf(rStrDelegateeName = "", DBNull.Value, "%" & rStrDelegateeName & "%"))
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objEmployee = New Employee()

        objEmployee.Unikey = sqlReader.GetInt64(sqlReader.GetOrdinal("Unikey"))
        objEmployee.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
        objEmployee.Requester_ID = sqlReader.GetString(sqlReader.GetOrdinal("Requester_ID"))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Requester_Name")).Equals(DBNull.Value)) Then
          objEmployee.Requester_Name = sqlReader.GetString(sqlReader.GetOrdinal("Requester_Name"))
        End If
        objEmployee.Delegatee_ID = sqlReader.GetString(sqlReader.GetOrdinal("Delegatee_ID"))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Delegatee_Name")).Equals(DBNull.Value)) Then
          objEmployee.Delegatee_Name = sqlReader.GetString(sqlReader.GetOrdinal("Delegatee_Name"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Delegate_Period_From")).Equals(DBNull.Value)) Then
          objEmployee.Delegate_Period_From = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Delegate_Period_From")), GeneralManager.GetDateTimeEntryFormatConfig)
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Delegate_Period_To")).Equals(DBNull.Value)) Then
          objEmployee.Delegate_Period_To = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Delegate_Period_To")), GeneralManager.GetDateTimeEntryFormatConfig)
        End If

        lstEmployee.Add(objEmployee)
      End While
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingDelegations"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return lstEmployee

  End Function

  Public Shared Function GetRequesterDelegation(ByVal rStrCompanyCode As String, ByVal rLngUnikey As Long, ByRef rObjMessage As MessageObject) As Employee 'ok

    '-----------------------------------------------------------------------------------------
    '---  1. This section bind users records.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim objEmployee As Employee = New Employee
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim strSQL As String = ""
    Dim i As Integer = 0

    Dim lstSystemCode As List(Of String) = New List(Of String)


    conSQL = New SqlConnection(GeneralManager.GetConnectionString())
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "select a.Unikey, a.Company_Code, a.Requester_ID, b.User_Name as Requester_Name, a.Delegatee_ID, c.User_Name as Delegatee_Name, a.Delegate_Period_From, a.Delegate_Period_To   "
      strSQL = strSQL & "From   Requester_Delegation a "
      strSQL = strSQL & "         Left Join User_Head b ON a.Company_Code = b.Company_Code and a.Requester_ID = b.User_ID "
      strSQL = strSQL & "         Left Join User_Head c ON a.Company_Code = c.Company_Code and a.Delegatee_ID = c.User_ID "
      strSQL = strSQL & "Where  (a.Unikey      = @unikey) and "
      strSQL = strSQL & "       a.Company_Code = @company_code "

      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@unikey", rLngUnikey)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objEmployee = New Employee()

        objEmployee.Unikey = sqlReader.GetInt64(sqlReader.GetOrdinal("Unikey"))
        objEmployee.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
        objEmployee.Requester_ID = sqlReader.GetString(sqlReader.GetOrdinal("Requester_ID"))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Requester_Name")).Equals(DBNull.Value)) Then
          objEmployee.Requester_Name = sqlReader.GetString(sqlReader.GetOrdinal("Requester_Name"))
        End If
        objEmployee.Delegatee_ID = sqlReader.GetString(sqlReader.GetOrdinal("Delegatee_ID"))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Delegatee_Name")).Equals(DBNull.Value)) Then
          objEmployee.Delegatee_Name = sqlReader.GetString(sqlReader.GetOrdinal("Delegatee_Name"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Delegate_Period_From")).Equals(DBNull.Value)) Then
          objEmployee.Delegate_Period_From = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Delegate_Period_From")), GeneralManager.GetDateTimeEntryFormatConfig)
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Delegate_Period_To")).Equals(DBNull.Value)) Then
          objEmployee.Delegate_Period_To = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Delegate_Period_To")), GeneralManager.GetDateTimeEntryFormatConfig)
        End If

      End While
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingDelegation"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return objEmployee

  End Function

  Public Shared Function GetActiveRequesterDelegation(ByVal rStrCompanyCode As String, ByVal rStrApproverID As String, ByRef rObjMessage As MessageObject) As List(Of Employee) 'ok

    '-----------------------------------------------------------------------------------------
    '---  1. This section bind users records.                                            ---
    '-----------------------------------------------------------------------------------------
    Dim lstEmployee As List(Of Employee) = New List(Of Employee)
    Dim objEmployee As Employee = New Employee
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim strSQL As String = ""
    Dim i As Integer = 0

    Dim lstSystemCode As List(Of String) = New List(Of String)


    conSQL = New SqlConnection(GeneralManager.GetConnectionString())
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "select a.Unikey, a.Company_Code, a.Requester_ID, b.User_Name as Requester_Name, a.Delegatee_ID, c.User_Name as Delegatee_Name, a.Delegate_Period_From, a.Delegate_Period_To   "
      strSQL = strSQL & "From   Requester_Delegation a "
      strSQL = strSQL & "         Left Join User_Head b ON a.Company_Code = b.Company_Code and a.Requester_ID = b.User_ID "
      strSQL = strSQL & "         Left Join User_Head c ON a.Company_Code = c.Company_Code and a.Delegatee_ID = c.User_ID "
      strSQL = strSQL & "Where  (a.Requester_ID = @requester_id) and "
      strSQL = strSQL & "       a.Company_Code = @company_code and "
      strSQL = strSQL & "        GETDATE()  between  a.Delegate_Period_From and a.Delegate_Period_To "
      'strSQL = strSQL & "       convert(varchar, GETDATE(), 101) between convert( varchar, a.Delegate_Period_From , 101) and convert( varchar,a.Delegate_Period_To, 101) "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@requester_id", rStrApproverID)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objEmployee = New Employee()

        objEmployee.Unikey = sqlReader.GetInt64(sqlReader.GetOrdinal("Unikey"))
        objEmployee.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
        objEmployee.Requester_ID = sqlReader.GetString(sqlReader.GetOrdinal("Requester_ID"))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Requester_Name")).Equals(DBNull.Value)) Then
          objEmployee.Requester_Name = sqlReader.GetString(sqlReader.GetOrdinal("Requester_Name"))
        End If
        objEmployee.Delegatee_ID = sqlReader.GetString(sqlReader.GetOrdinal("Delegatee_ID"))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Delegatee_Name")).Equals(DBNull.Value)) Then
          objEmployee.Delegatee_Name = sqlReader.GetString(sqlReader.GetOrdinal("Delegatee_Name"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Delegate_Period_From")).Equals(DBNull.Value)) Then
          objEmployee.Delegate_Period_From = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Delegate_Period_From")), GeneralManager.GetDateTimeEntryFormatConfig)
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Delegate_Period_To")).Equals(DBNull.Value)) Then
          objEmployee.Delegate_Period_To = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Delegate_Period_To")), GeneralManager.GetDateTimeEntryFormatConfig)
        End If
        lstEmployee.Add(objEmployee)
      End While
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingActiveDelegation"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return lstEmployee

  End Function

  Public Shared Function GetRequesterDelegationCreationLastUpdated(ByVal rStrCompanyCode As String, ByVal rLngUnikey As Long, ByRef rObjMessage As MessageObject) As Employee

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master audit information.                                  ---
    '-----------------------------------------------------------------------------------------

    Dim objEmployee As Employee = Nothing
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
      strSQL = strSQL & "select a.Unikey, a.Created_By, a.Creation_Date, a.LastUpdated_By, a.LastUpdated_Date, b.User_Name as xCreation_By_Name, c.User_Name as xLastUpdated_By_Name  "
      strSQL = strSQL & "From   Requester_Delegation a "
      strSQL = strSQL & "         Left Join User_Head b ON a.Company_Code = b.Company_Code and a.Created_By = b.User_ID "
      strSQL = strSQL & "         Left Join User_Head c ON a.Company_Code = c.Company_Code and a.LastUpdated_By = c.User_ID "
      strSQL = strSQL & "Where  (a.Unikey = @unikey) and "
      strSQL = strSQL & "       a.Company_Code = @company_code "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@unikey", rLngUnikey)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objEmployee = New Employee()
        objEmployee.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
        objEmployee.Creation_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date"))
        objEmployee.LastUpdated_By = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
        objEmployee.LastUpdated_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("LastUpdated_Date"))

        If (sqlReader.GetValue(sqlReader.GetOrdinal("xCreation_By_Name")).Equals(DBNull.Value)) Then
          objEmployee.Created_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
        Else
          objEmployee.Created_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("xCreation_By_Name"))
        End If

        If (sqlReader.GetValue(sqlReader.GetOrdinal("xLastUpdated_By_Name")).Equals(DBNull.Value)) Then
          objEmployee.LastUpdated_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
        Else
          objEmployee.LastUpdated_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("xLastUpdated_By_Name"))
        End If

      End While
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingEmployeeCreationLastUpdated"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return objEmployee

  End Function


  Public Shared Sub InsertUpdateRequesterDelegation(ByVal rObjEmployee As Employee, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section inserts/updates server record.                                  ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand

    Dim strSQL As String = ""

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL

      '--- Insert / Update

      If (rObjEmployee.Action = "INSERT") Then 'INSERT
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "Insert Into Requester_Delegation ( "
        strSQL = strSQL & "  Unikey, "
        strSQL = strSQL & "  Company_Code, "
        strSQL = strSQL & "  Requester_ID, "
        strSQL = strSQL & "  Delegatee_ID, "
        strSQL = strSQL & "  Delegate_Period_From, "
        strSQL = strSQL & "  Delegate_Period_To, "
        strSQL = strSQL & "  Created_By, "
        strSQL = strSQL & "  Creation_Date, "
        strSQL = strSQL & "  LastUpdated_By, "
        strSQL = strSQL & "  LastUpdated_Date) "
        strSQL = strSQL & "Values ( "
        strSQL = strSQL & "  (Select IsNull(Max(Unikey) + 1, 1) From Requester_Delegation), "
        strSQL = strSQL & "  @company_code, "
        strSQL = strSQL & "  @requester_id, "
        strSQL = strSQL & "  @delegatee_id, "
        strSQL = strSQL & "  @delegate_period_from, "
        strSQL = strSQL & "  @delegate_period_to, "
        strSQL = strSQL & "  @created_by, "
        strSQL = strSQL & "  getdate(), "
        strSQL = strSQL & "  @lastupdated_by, "
        strSQL = strSQL & "  getdate() "
        strSQL = strSQL & ") "
        '------------------------------------------------------------------------------------------------
      Else 'UPDATE
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "Update Requester_Delegation "
        strSQL = strSQL & "Set    Requester_ID           = @requester_id, "
        strSQL = strSQL & "       Delegatee_ID          = @delegatee_id, "
        strSQL = strSQL & "       Delegate_Period_From  = @delegate_period_from, "
        strSQL = strSQL & "       Delegate_Period_To    = @delegate_period_to, "
        strSQL = strSQL & "       LastUpdated_By        = @lastupdated_by, "
        strSQL = strSQL & "       LastUpdated_Date      = getdate() "
        strSQL = strSQL & "Where  Unikey                = @unikey and "
        strSQL = strSQL & "       Company_Code          = @company_code "
        '------------------------------------------------------------------------------------------------
      End If

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@unikey", rObjEmployee.Unikey)
      sqlCmd.Parameters.AddWithValue("@company_code", rObjEmployee.Company_Code)
      sqlCmd.Parameters.AddWithValue("@getdate", rObjEmployee.Unikey)
      sqlCmd.Parameters.AddWithValue("@requester_id", rObjEmployee.Requester_ID)
      sqlCmd.Parameters.AddWithValue("@delegatee_id", rObjEmployee.Delegatee_ID)
      sqlCmd.Parameters.AddWithValue("@delegate_period_from", rObjEmployee.Delegate_Period_From)
      sqlCmd.Parameters.AddWithValue("@delegate_period_to", rObjEmployee.Delegate_Period_To)
      sqlCmd.Parameters.AddWithValue("@created_by", rObjEmployee.Created_By)
      sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjEmployee.LastUpdated_By)
      sqlCmd.ExecuteNonQuery()

      trnSQL.Commit()

    Catch ex As SqlException
      trnSQL.Rollback()
      If (ex.Number = 2627 Or ex.Number = 2601) Then
        rObjMessage.MsgCode = "DuplicationRecordDelegation"
        rObjMessage.MsgType = "W"
      Else
        rObjMessage.MsgCode = "InsertingUpdatingDelegation"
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

  Public Shared Function GetDelegateeList(ByVal rStrCompanyCode As String, ByVal rStrUserGroupID As String, ByVal rStrOrgStructCode As String, ByVal rStrDepartmentCode As String, ByRef rObjMessage As MessageObject) As DataSet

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
      strSQL = strSQL & " Select '' as User_ID, '' as User_Name "
      strSQL = strSQL & " UNION "
      strSQL = strSQL & " select  distinct a.User_ID, a.User_Name "
      strSQL = strSQL & " From    User_Head as a "
      strSQL = strSQL & "           INNER Join User_Group as b ON a.Company_Code = b.Company_Code and a.User_ID = b.User_ID  "
      strSQL = strSQL & "           LEFT JOIN Employee_Head as c on c.Company_Code = a.Company_Code and c.Emp_ID = a.Emp_ID "
      strSQL = strSQL & " Where   (a.Company_Code = @company_code) and "
      strSQL = strSQL & "         (b.Group_Code like @usergroup_id) and "
      strSQL = strSQL & "         (a.Status = @status or @status is null) and "
      'strSQL = strSQL & "         (c.OrgStruct_Code = @orgstruct_code or @orgstruct_code is null) and "
      strSQL = strSQL & "         (c.Dept_Code = @department_code or @department_code is null) "
      strSQL = strSQL & " Order   By User_Name "

      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@usergroup_id", "%" & GeneralManager.GetGroupRequester & "%")
      sqlCmd.Parameters.AddWithValue("@status", GeneralManager.GetStatusActive)
      'sqlCmd.Parameters.AddWithValue("@orgstruct_code", IIf(rStrOrgStructCode = "", DBNull.Value, rStrOrgStructCode))
      sqlCmd.Parameters.AddWithValue("@department_code", IIf(rStrDepartmentCode = "", DBNull.Value, rStrDepartmentCode))

      sqlAdapter = New SqlDataAdapter(sqlCmd)
      sqlAdapter.Fill(dtsThis)

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingDelegateeList"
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
