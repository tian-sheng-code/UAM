Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Web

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
        Return "a.[Primary]"
      Case "Primary DESC"
        Return "a.[Primary] Desc"
      Case Else 'User_Name
        Return "a.[Primary] Desc,a.Email"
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
        Return "a.Delegate_Period_From DESC"
    End Select

  End Function

#End Region

#Region "Public Functions"

  '--- updated by Ei Ei on 24/02/14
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
      '--- Own Department : employee list under own department and employee itself
      strSQL = ""
      strSQL = strSQL & "Select DISTINCT a.Company_Code, a.Emp_ID, a.Emp_Name, a.Pseudo_ID, "
      strSQL = strSQL & "       a.OrgStruct_Code, c.Short_Name, a.Status, b.Description as xStatusDesc, a.Joined_Date, "
      strSQL = strSQL & "       a.Reporting_To, a.OfficialLast_Date, a.PhysicalLast_Date "
      strSQL = strSQL & "       , ISNULL(a.Ext_Number,'') Ext_Number  "
      strSQL = strSQL & "       , ISNULL(a.AD_Acct,'') AD_Acct  "
      strSQL = strSQL & "       , (SELECT COUNT(*) FROM Employee_Email e WHERE e.emp_id = a.emp_id) Count_Email  "
      strSQL = strSQL & "From   Employee_Head as a "
      strSQL = strSQL & "         Left Join SYS_EmployeeHeadStatus as b on a.Status = b.Code and a.Company_Code = b.Company_Code and b.Culture_Code = @culture_code "
      strSQL = strSQL & "         Left Join OrgStruct_Head as c on a.OrgStruct_Code = c.OrgStruct_Code and a.Company_Code = c.Company_Code "
      strSQL = strSQL & "Where  (a.Company_Code = @company_code) "
      strSQL = strSQL & " and   (a.Emp_ID       like @emp_id) "
      strSQL = strSQL & " and   (a.Emp_Name     like @emp_name) "
      strSQL = strSQL & " and   (a.Pseudo_ID    like @pseudo_id) "
      strSQL = strSQL & " and   (convert(varchar,a.Joined_Date,112)  >= convert(varchar,@joined_date_from,112) or @joined_date_from  is null) "
      strSQL = strSQL & " and   (convert(varchar,a.Joined_Date,112)  <= convert(varchar,@joined_date_to,112) or @joined_date_to  is null) "
      strSQL = strSQL & " and  (c.Short_Name   like @orgstruct_short_name or @orgstruct_short_name is null)  "
      strSQL = strSQL & " and   (a.Status       = @status or @status is null) "
      If rStrReportingTo <> "" Or rStrHODID <> "" Then
        strSQL = strSQL & " and  (a.Emp_ID IN (@reporting_to,@hod_id) or a.Reporting_To IN (@reporting_to,@hod_id) or a.HOD_ID IN(@reporting_to,@hod_id)) "
      End If
      strSQL = strSQL & "  UNION  "

      '--- Delegatee Department : combine with delegated employee list
      strSQL = strSQL & "Select DISTINCT a.Company_Code, a.Emp_ID, a.Emp_Name, a.Pseudo_ID, "
      strSQL = strSQL & "       a.OrgStruct_Code, c.Short_Name, a.Status, b.Description as xStatusDesc, a.Joined_Date, "
      strSQL = strSQL & "       a.Reporting_To, a.OfficialLast_Date, a.PhysicalLast_Date "
      strSQL = strSQL & "       , ISNULL(a.Ext_Number,'') Ext_Number  "
      strSQL = strSQL & "       , ISNULL(a.AD_Acct,'') AD_Acct  "
      strSQL = strSQL & "       , (SELECT COUNT(*) FROM Employee_Email e WHERE e.emp_id = a.emp_id) Count_Email  "
      strSQL = strSQL & "From   Employee_Head as a "
      strSQL = strSQL & "         Left Join SYS_EmployeeHeadStatus as b on a.Status = b.Code and a.Company_Code = b.Company_Code and b.Culture_Code = @culture_code "
      strSQL = strSQL & "         Left Join OrgStruct_Head as c on a.OrgStruct_Code = c.OrgStruct_Code and a.Company_Code = c.Company_Code "
      strSQL = strSQL & "Where  (a.Company_Code = @company_code) "
      strSQL = strSQL & " and   (a.Emp_ID       like @emp_id) "
      strSQL = strSQL & " and   (a.Emp_Name     like @emp_name) "
      strSQL = strSQL & " and   (a.Pseudo_ID    like @pseudo_id) "
      strSQL = strSQL & " and   (convert(varchar,a.Joined_Date,112)  >= convert(varchar,@joined_date_from,112) or @joined_date_from  is null) "
      strSQL = strSQL & " and   (convert(varchar,a.Joined_Date,112)  <= convert(varchar,@joined_date_to,112) or @joined_date_to  is null) "
      strSQL = strSQL & " and   (c.Short_Name   like @orgstruct_short_name or @orgstruct_short_name is null) "
      strSQL = strSQL & " and   (a.Status       = @status or @status is null) "
      If rStrReportingTo <> "" Or rStrHODID <> "" Then
        strSQL = strSQL & " and   ((a.Reporting_To IN (select Requester_ID from Requester_Delegation where Delegatee_ID IN(@reporting_to,@hod_id) and convert(varchar,Delegate_Period_From,112)  <= convert(varchar,GETDATE(),112) and convert(varchar,Delegate_Period_To,112)  >= convert(varchar,GETDATE(),112))) or "
        strSQL = strSQL & "        (a.HOD_ID IN (select Requester_ID from Requester_Delegation where Delegatee_ID IN(@reporting_to,@hod_id) and convert(varchar,Delegate_Period_From,112)  <= convert(varchar,GETDATE(),112) and convert(varchar,Delegate_Period_To,112)  >= convert(varchar,GETDATE(),112)))) "
      End If

      If rStrReportingTo <> "" Or rStrHODID <> "" Then

        strSQL = strSQL & "  UNION  "

        '--- Own Department : combine with transfer employee which has 'P' status
        strSQL = strSQL & "Select DISTINCT a.Company_Code, a.Emp_ID, a.Emp_Name, a.Pseudo_ID, "
        strSQL = strSQL & "       a.OrgStruct_Code, c.Short_Name, a.Status, b.Description as xStatusDesc, a.Joined_Date, "
        strSQL = strSQL & "       h.Reporting_To, a.OfficialLast_Date, a.PhysicalLast_Date "
        strSQL = strSQL & "       , ISNULL(a.Ext_Number,'') Ext_Number  "
        strSQL = strSQL & "       , ISNULL(a.AD_Acct,'') AD_Acct  "
        strSQL = strSQL & "       , (SELECT COUNT(*) FROM Employee_Email e WHERE e.emp_id = a.emp_id) Count_Email  "
        strSQL = strSQL & "From   Employee_Head as a "
        strSQL = strSQL & "         INNER Join Employee_TransferHistory h on h.Company_Code = a.Company_Code and h.Emp_ID = a.Emp_ID and h.Status = @transfer_pendingstatus "
        strSQL = strSQL & "         Left Join SYS_EmployeeHeadStatus as b on a.Status = b.Code and a.Company_Code = b.Company_Code and b.Culture_Code = @culture_code "
        strSQL = strSQL & "         Left Join OrgStruct_Head as c on a.OrgStruct_Code = c.OrgStruct_Code and a.Company_Code = c.Company_Code "
        strSQL = strSQL & "Where  (a.Company_Code = @company_code)  "
        strSQL = strSQL & " and   (a.Emp_ID       like @emp_id)  "
        strSQL = strSQL & " and   (a.Emp_Name     like @emp_name)  "
        strSQL = strSQL & " and   (a.Pseudo_ID    like @pseudo_id)  "
        strSQL = strSQL & " and   (convert(varchar,a.Joined_Date,112)  >= convert(varchar,@joined_date_from,112) or @joined_date_from  is null)  "
        strSQL = strSQL & " and   (convert(varchar,a.Joined_Date,112)  <= convert(varchar,@joined_date_to,112) or @joined_date_to  is null)  "
        strSQL = strSQL & " and   (c.Short_Name   like @orgstruct_short_name or @orgstruct_short_name is null)  "
        strSQL = strSQL & " and   (a.Status       = @status or @status is null)  "
        If rStrReportingTo <> "" Or rStrHODID <> "" Then
          strSQL = strSQL & " and   (h.Reporting_To IN (@reporting_to,@hod_id) or h.HOD_ID IN(@reporting_to,@hod_id)) "
        End If


        strSQL = strSQL & "  UNION  "

        '--- Delegated Department : combine with transfer employee which has 'P' status
        strSQL = strSQL & "Select DISTINCT a.Company_Code, a.Emp_ID, a.Emp_Name, a.Pseudo_ID, "
        strSQL = strSQL & "       a.OrgStruct_Code, c.Short_Name, a.Status, b.Description as xStatusDesc, a.Joined_Date, "
        strSQL = strSQL & "       h.Reporting_To, a.OfficialLast_Date, a.PhysicalLast_Date "
        strSQL = strSQL & "       , ISNULL(a.Ext_Number,'') Ext_Number  "
        strSQL = strSQL & "       , ISNULL(a.AD_Acct,'') AD_Acct  "
        strSQL = strSQL & "       , (SELECT COUNT(*) FROM Employee_Email e WHERE e.emp_id = a.emp_id) Count_Email  "
        strSQL = strSQL & "From   Employee_Head as a "
        strSQL = strSQL & "         INNER Join Employee_TransferHistory h on h.Company_Code = a.Company_Code and h.Emp_ID = a.Emp_ID and h.Status = @transfer_pendingstatus "
        strSQL = strSQL & "         Left Join SYS_EmployeeHeadStatus as b on a.Status = b.Code and a.Company_Code = b.Company_Code and b.Culture_Code = @culture_code "
        strSQL = strSQL & "         Left Join OrgStruct_Head as c on a.OrgStruct_Code = c.OrgStruct_Code and a.Company_Code = c.Company_Code "
        strSQL = strSQL & "Where  (a.Company_Code = @company_code)  "
        strSQL = strSQL & " and   (a.Emp_ID       like @emp_id)  "
        strSQL = strSQL & " and   (a.Emp_Name     like @emp_name)  "
        strSQL = strSQL & " and   (a.Pseudo_ID    like @pseudo_id)  "
        strSQL = strSQL & " and   (convert(varchar,a.Joined_Date,112)  >= convert(varchar,@joined_date_from,112) or @joined_date_from  is null)  "
        strSQL = strSQL & " and   (convert(varchar,a.Joined_Date,112)  <= convert(varchar,@joined_date_to,112) or @joined_date_to  is null)  "
        strSQL = strSQL & " and   (c.Short_Name   like @orgstruct_short_name or @orgstruct_short_name is null)  "
        strSQL = strSQL & " and   (a.Status       = @status or @status is null)  "
        strSQL = strSQL & " and   ((h.Reporting_To IN (select Requester_ID from Requester_Delegation where Delegatee_ID IN(@reporting_to,@hod_id) and convert(varchar,Delegate_Period_From,112)  <= convert(varchar,GETDATE(),112) and convert(varchar,Delegate_Period_To,112)  >= convert(varchar,GETDATE(),112))) or "
        strSQL = strSQL & "        (h.HOD_ID IN (select Requester_ID from Requester_Delegation where Delegatee_ID IN(@reporting_to,@hod_id) and convert(varchar,Delegate_Period_From,112)  <= convert(varchar,GETDATE(),112) and convert(varchar,Delegate_Period_To,112)  >= convert(varchar,GETDATE(),112)))) "

      End If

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
      sqlCmd.Parameters.AddWithValue("@transfer_pendingstatus", GeneralManager.GetStatusPending)
      sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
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
        objEmployee.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))

        If (sqlReader.GetValue(sqlReader.GetOrdinal("xStatusDesc")).Equals(DBNull.Value)) Then
          objEmployee.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
        Else
          objEmployee.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("xStatusDesc"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Reporting_To")).Equals(DBNull.Value)) Then
          objEmployee.ReportingTo_ID = sqlReader.GetString(sqlReader.GetOrdinal("Reporting_To"))
        End If

        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Ext_Number")).Equals(DBNull.Value)) Then
          objEmployee.Ext_Number = sqlReader.GetString(sqlReader.GetOrdinal("Ext_Number"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("AD_Acct")).Equals(DBNull.Value)) Then
          objEmployee.AD_Account = sqlReader.GetString(sqlReader.GetOrdinal("AD_Acct"))
        End If
        objEmployee.EmailCount = 0
        objEmployee.EmailCount = sqlReader.GetValue(sqlReader.GetOrdinal("Count_Email"))

        objEmployee.StatusAdmin = Resources.Caption.Pending
        If objEmployee.Ext_Number <> "" Then objEmployee.StatusAdmin = Resources.Caption.Done
        objEmployee.StatusIT = Resources.Caption.Pending
        If objEmployee.AD_Account <> "" And objEmployee.EmailCount > 0 Then objEmployee.StatusIT = Resources.Caption.Done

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
  Public Shared Function GetEmployeesByDepartment(ByVal rStrCompanyCode As String, ByVal rStrOrgStructCode As String, ByVal rStrDepartmentCode As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of Employee) 'ok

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
      strSQL = strSQL & "       a.Reporting_To, a.Dept_Code "
      strSQL = strSQL & "From   Employee_Head as a "
      strSQL = strSQL & "         Left Join SYS_EmployeeHeadStatus as b on a.Status = b.Code and a.Company_Code = b.Company_Code and b.Culture_Code = @culture_code "
      strSQL = strSQL & "         Left Join OrgStruct_Head as c on a.OrgStruct_Code = c.OrgStruct_Code and a.Company_Code = c.Company_Code "
      'strSQL = strSQL & "         Left Join Requester_Delegation g ON g.Company_Code = a.Company_Code and g.Requester_ID = a.Reporting_To and g.Delegatee_ID = @reporting_to and  (convert(varchar,g.Delegate_Period_From,112)  <= convert(varchar,GETDATE(),112) ) and  (convert(varchar,g.Delegate_Period_To,112)  >= convert(varchar,GETDATE(),112) )  "
      strSQL = strSQL & "Where  (a.Company_Code   = @company_code) and "
      'strSQL = strSQL & "       (a.Status         = @status) and"
      strSQL = strSQL & "       (a.OrgStruct_Code like @orgstruct_code) and "
      strSQL = strSQL & "       (a.Dept_Code      like @dept_code)  "
      strSQL = strSQL & "Order  By " & EmployeeDB.GetEmployeeTableSortBy(rStrSort) & " "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@orgstruct_code", IIf(rStrOrgStructCode Is Nothing, "%", rStrOrgStructCode))
      sqlCmd.Parameters.AddWithValue("@dept_code", IIf(rStrDepartmentCode Is Nothing, "%", rStrDepartmentCode))
      sqlCmd.Parameters.AddWithValue("@status", GeneralManager.GetStatusActive)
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
        If (sqlReader.GetValue(sqlReader.GetOrdinal("Joined_Date")).Equals(DBNull.Value)) Then
          objEmployee.Joined_Date = ""
        Else
          objEmployee.Joined_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Joined_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
        End If
        objEmployee.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))

        If (sqlReader.GetValue(sqlReader.GetOrdinal("xStatusDesc")).Equals(DBNull.Value)) Then
          objEmployee.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
        Else
          objEmployee.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("xStatusDesc"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Reporting_To")).Equals(DBNull.Value)) Then
          objEmployee.ReportingTo_ID = sqlReader.GetString(sqlReader.GetOrdinal("Reporting_To"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Dept_Code")).Equals(DBNull.Value)) Then
          objEmployee.Department_Code = sqlReader.GetString(sqlReader.GetOrdinal("Dept_Code"))
        End If
        lstEmployee.Add(objEmployee)
      End While
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingEmployeesByDepartment"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return lstEmployee

  End Function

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
      strSQL = strSQL & "         Left Join SYS_EmployeeHeadStatus as b on a.Status = b.Code and a.Company_Code = b.Company_Code and b.Culture_Code = @culture_code "
      strSQL = strSQL & "         Left Join OrgStruct_Head as c on a.OrgStruct_Code = c.OrgStruct_Code and a.Company_Code = c.Company_Code "
      strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
      strSQL = strSQL & "       (a.Pseudo_ID    = @pseudo_id)  "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@pseudo_id", rStrPseudoID)
      sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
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

  Public Shared Function GetEmployeesByPhysicalLastDate(ByVal rStrCompanyCode As String, ByVal rIntDaysBefore As Integer, ByRef rObjMessage As MessageObject, Optional ByVal rStrNow As String = "") As List(Of Employee) 'ok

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
      strSQL = strSQL & "       d.Email, e.Email as ReportingTo_Email,f.Email as HOD_Email ,     isnull(a.enable_resignation_email,'')  enable_resignation_email "
      strSQL = strSQL & "FROM   Employee_Head as a "
      strSQL = strSQL & "       LEFT JOIN SYS_EmployeeHeadStatus as b ON a.Status = b.Code AND a.Company_Code = b.Company_Code and b.Culture_Code = @culture_code "
      strSQL = strSQL & "       LEFT JOIN OrgStruct_Head as c ON a.OrgStruct_Code = c.OrgStruct_Code AND a.Company_Code = c.Company_Code "
      strSQL = strSQL & "       LEFT JOIN Employee_Email as d ON a.Emp_ID=d.Emp_ID  AND d.[Primary] ='Y' "
      strSQL = strSQL & "       INNER JOIN Employee_Email e ON a.Reporting_To=e.Emp_ID  AND e.[Primary] ='Y' "
      strSQL = strSQL & "       INNER JOIN Employee_Email f ON a.HOD_ID=f.Emp_ID  AND f.[Primary] ='Y' "
      strSQL = strSQL & "WHERE  (a.Company_Code = @company_code) AND "
      strSQL = strSQL & "       (a.PhysicalLast_Date IS NOT NULL AND "
      'strSQL = strSQL & "       (DateDiff(d,GETDATE(),a.PhysicalLast_Date)= @daysBefore OR DateDiff(d,GETDATE(),a.PhysicalLast_Date)= 0)) AND "
      strSQL = strSQL & "       (DateDiff(d,@now,a.PhysicalLast_Date)between 0 and  @daysBefore ) ) AND "
      strSQL = strSQL & "       (a.PhysicalLast_Reminder IS NULL OR a.PhysicalLast_Reminder<>'Y') AND "
      strSQL = strSQL & "       (a.enable_resignation_email IS NULL OR a.enable_resignation_email='Y')"
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@now", IIf(String.IsNullOrEmpty(rStrNow), DateTime.Now.ToString, rStrNow))
      sqlCmd.Parameters.AddWithValue("@daysBefore", rIntDaysBefore)
      sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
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

        objEmployee.Enable_Resignation_Email = sqlReader.GetString(sqlReader.GetOrdinal("enable_resignation_email"))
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
      strSQL = strSQL & "         Left Join SYS_EmployeeHeadStatus as b on a.Status = b.Code and a.Company_Code = b.Company_Code and b.Culture_Code = @culture_code "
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
      strSQL = strSQL & "         Left Join SYS_EmployeeHeadStatus as b on a.Status = b.Code and a.Company_Code = b.Company_Code and b.Culture_Code = @culture_code "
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
      sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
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
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Alias_Name")).Equals(DBNull.Value)) Then
          objEmployee.Alias_Name = sqlReader.GetString(sqlReader.GetOrdinal("Alias_Name"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("BankAccount_Name")).Equals(DBNull.Value)) Then
          objEmployee.Bank_Account_Name = sqlReader.GetString(sqlReader.GetOrdinal("BankAccount_Name"))
        End If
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

        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("DID_Number")).Equals(DBNull.Value)) Then
          objEmployee.DID_Number = sqlReader.GetString(sqlReader.GetOrdinal("DID_Number"))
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
        If (sqlReader.GetValue(sqlReader.GetOrdinal("PhysicalLast_Date")).Equals(DBNull.Value)) Then
          objEmployee.PhysicalLast_Date = ""
        Else
          objEmployee.PhysicalLast_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("PhysicalLast_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
        End If
        If (sqlReader.GetValue(sqlReader.GetOrdinal("OfficialLast_Date")).Equals(DBNull.Value)) Then
          objEmployee.OfficialLast_Date = ""
        Else
          objEmployee.OfficialLast_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("OfficialLast_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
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

  Public Shared Function GetEmployee(ByVal rStrCompanyCode As String, ByVal rStrEmpID As String, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject) As Employee

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a master record.                                           ---
    '-----------------------------------------------------------------------------------------

    Dim objEmployee As Employee = Nothing
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim strSQL As String = ""

    conSQL = New SqlConnection(rStrConnString)
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      strSQL = <String>
                Select a.Company_Code, a.Emp_ID, a.Emp_Name,a.Alias_Name,a.BankAccount_Name, a.Pseudo_ID, a.OrgStruct_Code, b.Short_Name, b.OrgStruct_Description, a.Joined_Date, a.Designation, a.Ext_Number, 
                       a.Location, a.Remarks, a.Status, a.Created_By, a.Creation_Date , a.LastUpdated_By, a.LastUpdated_Date, a.Dept_Code, c.Dept_Description, a.DID_Number, 
                       a.HOD_ID, d.Emp_Name as HOD_Name, a.Position_Type, f.Description as Position_Type_Desc, g.Description as Status_Desc,
                       a.AD_Acct , a.Reporting_To , e.Emp_Name as Reporting_To_Name, 
                       a.OfficialLast_Date, a.PhysicalLast_Date, a.Commencement_Date ,   a.enable_resignation_email  enable_resignation_email
			                  ,  isnull((SELECT STUFF(
                              (SELECT   ', ' + ISNULL(b.Email , '')
                                FROM	 Employee_Email  b --ON rl.Company_Code = b.Company_Code AND rl.Emp_ID  = b.Emp_ID  
                                WHERE a.Company_Code = b.Company_Code AND a.Emp_ID  = b.Emp_ID    
                                ORDER BY [Primary] desc
                                FOR XML PATH ('') 
                              ), 1, 2, '')),'')  AS Email 
                From   Employee_Head as a 
                         LEFT JOIN OrgStruct_Head    as b on a.Company_Code = b.Company_Code and a.OrgStruct_Code = b.OrgStruct_Code 
                         LEFT JOIN OrgStruct_Dept    as c on a.Company_Code = c.Company_Code and a.Dept_Code = c.Dept_Code and a.OrgStruct_Code = c.OrgStruct_Code 
                         LEFT JOIN Employee_Head     as d on a.Company_Code = d.Company_Code and a.HOD_ID = d.Emp_ID 
                         LEFT JOIN Employee_Head     as e on a.Company_Code = e.Company_Code and a.Reporting_To = e.Emp_ID 
                         LEFT JOIN SYS_PositionType  as f on a.Company_Code = f.Company_Code and a.Position_Type = f.Code and f.Culture_Code = @culture_code 
                         LEFT JOIN SYS_EmployeeHeadStatus  as g on a.Company_Code = f.Company_Code and a.Status  = g.Code and g.Culture_Code = @culture_code 
                Where   (a.Company_Code   = @company_code) and 
                        (a.Emp_ID = @emp_id) 
              </String>.Value()

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@emp_id", rStrEmpID)
      sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objEmployee = New Employee(sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID")))
        objEmployee.Employee_Name = sqlReader.GetString(sqlReader.GetOrdinal("Emp_Name"))
        objEmployee.Pseudo_ID = sqlReader.GetString(sqlReader.GetOrdinal("Pseudo_ID"))
        objEmployee.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
        objEmployee.OrgStruct_Code = sqlReader.GetString(sqlReader.GetOrdinal("OrgStruct_Code"))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Alias_Name")).Equals(DBNull.Value)) Then
          objEmployee.Alias_Name = sqlReader.GetString(sqlReader.GetOrdinal("Alias_Name"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("BankAccount_Name")).Equals(DBNull.Value)) Then
          objEmployee.Bank_Account_Name = sqlReader.GetString(sqlReader.GetOrdinal("BankAccount_Name"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("OrgStruct_Description")).Equals(DBNull.Value)) Then
          objEmployee.OrgStruct_Short_Name = sqlReader.GetString(sqlReader.GetOrdinal("OrgStruct_Description"))
        Else
          objEmployee.OrgStruct_Short_Name = sqlReader.GetString(sqlReader.GetOrdinal("OrgStruct_Code"))
        End If
        objEmployee.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Status_desc")).Equals(DBNull.Value)) Then
          objEmployee.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Status_Desc"))
        Else
          objEmployee.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Dept_Code")).Equals(DBNull.Value)) Then
          objEmployee.Department_Code = sqlReader.GetString(sqlReader.GetOrdinal("Dept_Code"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Dept_Description")).Equals(DBNull.Value)) Then
          objEmployee.Department_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Dept_Description"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Position_Type")).Equals(DBNull.Value)) Then
          objEmployee.PositionType_Code = sqlReader.GetString(sqlReader.GetOrdinal("Position_Type"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Position_Type_Desc")).Equals(DBNull.Value)) Then
          objEmployee.PositionType_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Position_Type_Desc"))
        Else
          If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Position_Type")).Equals(DBNull.Value)) Then
            objEmployee.PositionType_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Position_Type"))
          End If
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Designation")).Equals(DBNull.Value)) Then
          objEmployee.Designation = sqlReader.GetString(sqlReader.GetOrdinal("Designation"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Reporting_To")).Equals(DBNull.Value)) Then
          objEmployee.ReportingTo_ID = sqlReader.GetString(sqlReader.GetOrdinal("Reporting_To"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Reporting_To_Name")).Equals(DBNull.Value)) Then
          objEmployee.ReportingTo_Name = sqlReader.GetString(sqlReader.GetOrdinal("Reporting_To_Name"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("HOD_ID")).Equals(DBNull.Value)) Then
          objEmployee.HOD_ID = sqlReader.GetString(sqlReader.GetOrdinal("HOD_ID"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("HOD_Name")).Equals(DBNull.Value)) Then
          objEmployee.HOD_Name = sqlReader.GetString(sqlReader.GetOrdinal("HOD_Name"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Ext_Number")).Equals(DBNull.Value)) Then
          objEmployee.Ext_Number = sqlReader.GetString(sqlReader.GetOrdinal("Ext_Number"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("DID_Number")).Equals(DBNull.Value)) Then
          objEmployee.DID_Number = sqlReader.GetString(sqlReader.GetOrdinal("DID_Number"))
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
        If (sqlReader.GetValue(sqlReader.GetOrdinal("Commencement_Date")).Equals(DBNull.Value)) Then
          objEmployee.Commencement_Date = ""
        Else
          objEmployee.Commencement_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Commencement_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("OfficialLast_Date")).Equals(DBNull.Value)) Then
          objEmployee.OfficialLast_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("OfficialLast_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("PhysicalLast_Date")).Equals(DBNull.Value)) Then
          objEmployee.PhysicalLast_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("PhysicalLast_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
        End If

        objEmployee.Section_ID = EmployeeManager.GetEmployeeObjectProperty().Section_ID

        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Email")).Equals(DBNull.Value)) Then
          objEmployee.Email = HttpUtility.HtmlDecode(sqlReader.GetString(sqlReader.GetOrdinal("Email")))
        End If

        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("enable_resignation_email")).Equals(DBNull.Value)) Then
          objEmployee.Enable_Resignation_Email = sqlReader.GetString(sqlReader.GetOrdinal("enable_resignation_email"))
        Else
          objEmployee.Enable_Resignation_Email = ""
        End If

        'cs:22 jan 2014 - Add for Transfer Department
        objEmployee.TransferHistory = EmployeeTransferHistoryManager.GetEmployeeTransferHistoryPendingStatus(rStrEmpID, rObjMessage)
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


  Public Shared Function GetEmployeeByReportingTo(ByVal rStrCompanyCode As String, ByVal rStrEmpID As String, ByRef rObjMessage As MessageObject) As Employee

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
      strSQL = strSQL & "Select a.Company_Code, a.Emp_ID, a.Emp_Name,a.Alias_Name,a.BankAccount_Name, a.Pseudo_ID, a.OrgStruct_Code, b.Short_Name, b.OrgStruct_Description, a.Joined_Date, a.Designation, a.Ext_Number, a.DID_Number, "
      strSQL = strSQL & "       a.Location, a.Remarks, a.Status, g.Description as Status_Desc, a.Created_By, a.Creation_Date , a.LastUpdated_By, a.LastUpdated_Date, a.Dept_Code, c.Dept_Description, "
      strSQL = strSQL & "       a.HOD_ID, d.Emp_Name as HOD_Name, a.Position_Type, f.Description as Position_Type_Desc, a.AD_Acct , a.Reporting_To , e.Emp_Name as Reporting_To_Name, a.OfficialLast_Date, a.PhysicalLast_Date, a.Commencement_Date,   a.enable_resignation_email  enable_resignation_email "
      strSQL = strSQL & "From   Employee_Head as a "
      strSQL = strSQL & "         LEFT JOIN OrgStruct_Head    as b on a.Company_Code = b.Company_Code and a.OrgStruct_Code = b.OrgStruct_Code "
      strSQL = strSQL & "         LEFT JOIN OrgStruct_Dept    as c on a.Company_Code = c.Company_Code and a.Dept_Code = c.Dept_Code and a.OrgStruct_Code = c.OrgStruct_Code "
      strSQL = strSQL & "         LEFT JOIN Employee_Head     as d on a.Company_Code = d.Company_Code and a.HOD_ID = d.Emp_ID "
      strSQL = strSQL & "         LEFT JOIN Employee_Head     as e on a.Company_Code = e.Company_Code and a.Reporting_To = e.Emp_ID "
      strSQL = strSQL & "         LEFT JOIN SYS_PositionType  as f on a.Company_Code = f.Company_Code and a.Position_Type = f.Code and f.Culture_Code = @culture_code "
      strSQL = strSQL & "         LEFT JOIN SYS_EmployeeHeadStatus  as g on a.Company_Code = g.Company_Code and a.Status = g.Code and g.Culture_Code = @culture_code "
      strSQL = strSQL & "Where  (a.Company_Code       = @company_code) "
      strSQL = strSQL & "       and (a.Emp_ID         = @emp_id)  "
      strSQL = strSQL & "       and ((a.Reporting_To   = @Reporting_To) OR (a.HOD_ID   = @Reporting_To) OR (a.Emp_ID   = @Reporting_To) OR EXISTS ( "
      'strSQL = strSQL & "             SELECT 1 FROM User_Group WHERE Group_Code IN (@ADMINGROUP,@ITGROUP,@HRGROUP,@ALLMODULES,@LIMITEDADMIN) AND User_ID = @Reporting_To) "
      strSQL = strSQL & "             SELECT TOP 1 1 FROM User_Group x, User_AccessControl y WHERE x.Group_Code = y.UserGroup_ID AND x.User_ID = @Reporting_To AND y.OBJECT_ID = 'EMHD024') "
      strSQL = strSQL & "           OR a.Reporting_To IN( "
      strSQL = strSQL & "             SELECT Requester_ID FROM Requester_Delegation WHERE delegatee_ID = @Reporting_to AND CAST(getdate() AS DATE) BETWEEN Delegate_Period_From AND Delegate_Period_To) "
      strSQL = strSQL & "           OR a.HOD_ID IN( "
      strSQL = strSQL & "             SELECT Requester_ID FROM Requester_Delegation WHERE delegatee_ID = @Reporting_to AND CAST(getdate() AS DATE) BETWEEN Delegate_Period_From AND Delegate_Period_To)) "

      strSQL = strSQL & "  UNION  "

      strSQL = strSQL & "Select a.Company_Code, a.Emp_ID, a.Emp_Name,a.Alias_Name,a.BankAccount_Name, a.Pseudo_ID, a.OrgStruct_Code, b.Short_Name, b.OrgStruct_Description, a.Joined_Date, a.Designation, a.Ext_Number, a.DID_Number,  "
      strSQL = strSQL & "       a.Location, a.Remarks, a.Status, g.Description as Status_Desc, a.Created_By, a.Creation_Date , a.LastUpdated_By, a.LastUpdated_Date, a.Dept_Code, c.Dept_Description, "
      strSQL = strSQL & "       a.HOD_ID, d.Emp_Name as HOD_Name, a.Position_Type, f.Description as Position_Type_Desc, a.AD_Acct , a.Reporting_To , e.Emp_Name as Reporting_To_Name, a.OfficialLast_Date, a.PhysicalLast_Date, a.Commencement_Date ,   a.enable_resignation_email  enable_resignation_email "
      strSQL = strSQL & "From   Employee_Head as a "
      strSQL = strSQL & "         INNER Join Employee_TransferHistory h on h.Company_Code = a.Company_Code and h.Emp_ID = a.Emp_ID and h.Status = @transfer_pendingstatus "
      strSQL = strSQL & "         LEFT JOIN OrgStruct_Head    as b on a.Company_Code = b.Company_Code and a.OrgStruct_Code = b.OrgStruct_Code "
      strSQL = strSQL & "         LEFT JOIN OrgStruct_Dept    as c on a.Company_Code = c.Company_Code and a.Dept_Code = c.Dept_Code and a.OrgStruct_Code = c.OrgStruct_Code "
      strSQL = strSQL & "         LEFT JOIN Employee_Head     as d on a.Company_Code = d.Company_Code and a.HOD_ID = d.Emp_ID "
      strSQL = strSQL & "         LEFT JOIN Employee_Head     as e on a.Company_Code = e.Company_Code and a.Reporting_To = e.Emp_ID "
      strSQL = strSQL & "         LEFT JOIN SYS_PositionType  as f on a.Company_Code = f.Company_Code and a.Position_Type = f.Code and f.Culture_Code = @culture_code "
      strSQL = strSQL & "         LEFT JOIN SYS_EmployeeHeadStatus  as g on a.Company_Code = g.Company_Code and a.Status = g.Code and g.Culture_Code = @culture_code "
      strSQL = strSQL & "Where  (a.Company_Code       = @company_code) "
      strSQL = strSQL & "       and (a.Emp_ID         = @emp_id)  "
      strSQL = strSQL & "       and ((h.Reporting_To   = @Reporting_To) OR (h.HOD_ID   = @Reporting_To) OR (a.Emp_ID   = @Reporting_To) OR EXISTS ( "
      'strSQL = strSQL & "             SELECT 1 FROM User_Group WHERE Group_Code IN (@ADMINGROUP,@ITGROUP,@HRGROUP,@ALLMODULES,@LIMITEDADMIN) AND User_ID = @Reporting_To) "
      strSQL = strSQL & "             SELECT TOP 1 1 FROM User_Group x, User_AccessControl y WHERE x.Group_Code = y.UserGroup_ID AND x.User_ID = @Reporting_To AND y.OBJECT_ID = 'EMHD024') "
      strSQL = strSQL & "           OR h.Reporting_To IN( "
      strSQL = strSQL & "             SELECT Requester_ID FROM Requester_Delegation WHERE delegatee_ID = @Reporting_to AND CAST(getdate() AS DATE) BETWEEN Delegate_Period_From AND Delegate_Period_To)) "

      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@emp_id", rStrEmpID)
      sqlCmd.Parameters.AddWithValue("@Reporting_To", GeneralManager.GetCurrentUserID)
      'sqlCmd.Parameters.AddWithValue("@ADMINGROUP", GeneralManager.GetGroupADMIN)
      'sqlCmd.Parameters.AddWithValue("@ITGROUP", GeneralManager.GetGroupIT)
      'sqlCmd.Parameters.AddWithValue("@HRGROUP", GeneralManager.GetGroupHR)
      'sqlCmd.Parameters.AddWithValue("@ALLMODULES", GeneralManager.GetGroupAllModules)
      'sqlCmd.Parameters.AddWithValue("@LIMITEDADMIN", GeneralManager.GetGroupLimitedAdmin)
      sqlCmd.Parameters.AddWithValue("@transfer_pendingstatus", GeneralManager.GetStatusPending)
      sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objEmployee = New Employee(sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID")))
        objEmployee.Employee_Name = sqlReader.GetString(sqlReader.GetOrdinal("Emp_Name"))
        objEmployee.Pseudo_ID = sqlReader.GetString(sqlReader.GetOrdinal("Pseudo_ID"))
        objEmployee.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
        objEmployee.OrgStruct_Code = sqlReader.GetString(sqlReader.GetOrdinal("OrgStruct_Code"))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Alias_Name")).Equals(DBNull.Value)) Then
          objEmployee.Alias_Name = sqlReader.GetString(sqlReader.GetOrdinal("Alias_Name"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("BankAccount_Name")).Equals(DBNull.Value)) Then
          objEmployee.Bank_Account_Name = sqlReader.GetString(sqlReader.GetOrdinal("BankAccount_Name"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("OrgStruct_Description")).Equals(DBNull.Value)) Then
          objEmployee.OrgStruct_Short_Name = sqlReader.GetString(sqlReader.GetOrdinal("OrgStruct_Description"))
        Else
          objEmployee.OrgStruct_Short_Name = sqlReader.GetString(sqlReader.GetOrdinal("OrgStruct_Code"))
        End If
        objEmployee.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Status_Desc")).Equals(DBNull.Value)) Then
          objEmployee.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Status_Desc"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Dept_Code")).Equals(DBNull.Value)) Then
          objEmployee.Department_Code = sqlReader.GetString(sqlReader.GetOrdinal("Dept_Code"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Dept_Description")).Equals(DBNull.Value)) Then
          objEmployee.Department_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Dept_Description"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Position_Type")).Equals(DBNull.Value)) Then
          objEmployee.PositionType_Code = sqlReader.GetString(sqlReader.GetOrdinal("Position_Type"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Position_Type_Desc")).Equals(DBNull.Value)) Then
          objEmployee.PositionType_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Position_Type_Desc"))
        Else
          If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Position_Type")).Equals(DBNull.Value)) Then
            objEmployee.PositionType_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Position_Type"))
          End If
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Designation")).Equals(DBNull.Value)) Then
          objEmployee.Designation = sqlReader.GetString(sqlReader.GetOrdinal("Designation"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Reporting_To")).Equals(DBNull.Value)) Then
          objEmployee.ReportingTo_ID = sqlReader.GetString(sqlReader.GetOrdinal("Reporting_To"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Reporting_To_Name")).Equals(DBNull.Value)) Then
          objEmployee.ReportingTo_Name = sqlReader.GetString(sqlReader.GetOrdinal("Reporting_To_Name"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("HOD_ID")).Equals(DBNull.Value)) Then
          objEmployee.HOD_ID = sqlReader.GetString(sqlReader.GetOrdinal("HOD_ID"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("HOD_Name")).Equals(DBNull.Value)) Then
          objEmployee.HOD_Name = sqlReader.GetString(sqlReader.GetOrdinal("HOD_Name"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Ext_Number")).Equals(DBNull.Value)) Then
          objEmployee.Ext_Number = sqlReader.GetString(sqlReader.GetOrdinal("Ext_Number"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("DID_Number")).Equals(DBNull.Value)) Then
          objEmployee.DID_Number = sqlReader.GetString(sqlReader.GetOrdinal("DID_Number"))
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
        If (sqlReader.GetValue(sqlReader.GetOrdinal("Commencement_Date")).Equals(DBNull.Value)) Then
          objEmployee.Commencement_Date = ""
        Else
          objEmployee.Commencement_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Commencement_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("OfficialLast_Date")).Equals(DBNull.Value)) Then
          objEmployee.OfficialLast_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("OfficialLast_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("PhysicalLast_Date")).Equals(DBNull.Value)) Then
          objEmployee.PhysicalLast_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("PhysicalLast_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
        End If
        objEmployee.Section_ID = EmployeeManager.GetEmployeeObjectProperty().Section_ID

        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("enable_resignation_email")).Equals(DBNull.Value)) Then
          objEmployee.Enable_Resignation_Email = sqlReader.GetString(sqlReader.GetOrdinal("enable_resignation_email"))
        End If


        'cs:22 jan 2014 - Add for Transfer Department
        objEmployee.TransferHistory = EmployeeTransferHistoryManager.GetEmployeeTransferHistoryPendingStatus(rStrEmpID, rObjMessage)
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

  Public Shared Function GetEmployeeReportingTo(ByVal rStrCompanyCode As String, ByVal rStrEmpID As String, ByVal rStrReportingToID As String, ByRef rObjMessage As MessageObject) As Boolean

    Dim blnFlag As Boolean = False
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
      strSQL = strSQL & "SELECT 1 "
      strSQL = strSQL & "FROM Employee_Head E "
      strSQL = strSQL & "     LEFT JOIN Requester_Delegation R "
      strSQL = strSQL & "     ON	E.Reporting_To = R.Requester_ID "
      strSQL = strSQL & "         AND ((CAST(GETDATE() AS DATE) BETWEEN Delegate_Period_From AND Delegate_Period_To ) "
      strSQL = strSQL & "         OR (Delegate_Period_From IS NULL) "
      strSQL = strSQL & "         OR (Delegate_Period_To IS NULL)) "
      strSQL = strSQL & "WHERE ( Reporting_To     = @ReportingToID OR Delegatee_ID = @ReportingToID OR E.EMP_ID = @ReportingToID)  "
      strSQL = strSQL & "       AND Emp_ID        = @emp_id  "
      strSQL = strSQL & "       AND E.Status      = @EmpStatus  "
      strSQL = strSQL & "       AND E.company_Code = @company_code  "

      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@emp_id", rStrEmpID)
      sqlCmd.Parameters.AddWithValue("@ReportingToID", rStrReportingToID)
      sqlCmd.Parameters.AddWithValue("@EmpStatus", GeneralManager.GetStatusActive)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)
      If sqlReader.Read() Then
        blnFlag = True
      Else
        blnFlag = False
      End If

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

    Return blnFlag

  End Function

  Public Shared Function GetEmployeeHOD(ByVal rStrCompanyCode As String, ByVal rStrEmpID As String, ByVal rStrHODID As String, ByRef rObjMessage As MessageObject) As Boolean

    Dim blnFlag As Boolean = False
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
      strSQL = strSQL & "SELECT 1 "
      strSQL = strSQL & "FROM Employee_Head E "
      strSQL = strSQL & "     LEFT JOIN Approval_Delegation R "
      strSQL = strSQL & "     ON	E.HOD_ID = R.Approver_ID "
      strSQL = strSQL & "         AND ((CAST(GETDATE() AS DATE) BETWEEN Delegate_Period_From AND Delegate_Period_To ) "
      strSQL = strSQL & "         OR (Delegate_Period_From IS NULL) "
      strSQL = strSQL & "         OR (Delegate_Period_To IS NULL)) "
      strSQL = strSQL & "WHERE ( E.HOD_ID     = @HODID OR Delegatee_ID = @HODID OR E.EMP_ID = @HODID)  "
      strSQL = strSQL & "       AND Emp_ID        = @emp_id  "
      strSQL = strSQL & "       AND E.Status      = @EmpStatus  "
      strSQL = strSQL & "       AND E.company_Code = @company_code  "

      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@emp_id", rStrEmpID)
      sqlCmd.Parameters.AddWithValue("@HODID", rStrHODID)
      sqlCmd.Parameters.AddWithValue("@EmpStatus", GeneralManager.GetStatusActive)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)
      If sqlReader.Read() Then
        blnFlag = True
      Else
        blnFlag = False
      End If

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

    Return blnFlag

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
      strSQL = strSQL & "Where  Company_Code = @company_code and "
      strSQL = strSQL & "       Culture_Code = @culture_code "
      strSQL = strSQL & "Order  By Sequence "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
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
      strSQL = strSQL & "       (Code = @code) and "
      strSQL = strSQL & "       Culture_Code = @culture_code "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@code", rStrCode)
      sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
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

  Public Shared Sub InsertUpdateEmployee(ByVal rObjEmployee As Employee, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section inserts/updates master record.                                   ---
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

      If (rObjEmployee.Action = "INSERT") Then 'INSERT
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "Insert Into Employee_Head ( "
        strSQL = strSQL & "  Company_Code, "
        strSQL = strSQL & "  Emp_ID, "
        strSQL = strSQL & "  Emp_Name, "
        strSQL = strSQL & "  Alias_Name, "
        strSQL = strSQL & "  BankAccount_Name, "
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
        strSQL = strSQL & "  @Alias_Name, "
        strSQL = strSQL & "  @bank_account_name, "
        strSQL = strSQL & "  @pseudo_id, "
        strSQL = strSQL & "  @orgstruct_code, "
        strSQL = strSQL & "  @joined_date, "
        strSQL = strSQL & "  @designation, "
        strSQL = strSQL & "  @ext_number, "
        strSQL = strSQL & "  @DID_number, "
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
        strSQL = strSQL & "Set    Emp_Name                  = @emp_name, "
        strSQL = strSQL & "       Alias_Name                   = @Alias_Name, "
        strSQL = strSQL & "       BankAccount_Name          = @bank_account_name, "
        strSQL = strSQL & "       Pseudo_ID                 = @pseudo_id, "
        strSQL = strSQL & "       OrgStruct_Code            = @orgstruct_code, "
        strSQL = strSQL & "       Joined_Date               = @joined_date, "
        strSQL = strSQL & "       Designation               = @designation, "
        strSQL = strSQL & "       Ext_Number                = @ext_number, "
        strSQL = strSQL & "       Did_Number                = @DID_number, "
        strSQL = strSQL & "       Location                  = @location, "
        strSQL = strSQL & "       Remarks                   = @remarks, "
        strSQL = strSQL & "       Dept_Code                 = @dept_code,"
        strSQL = strSQL & "       HOD_ID                    = @hod_id,"
        strSQL = strSQL & "       Position_Type             = @position_type,"
        strSQL = strSQL & "       AD_Acct                   = @ad_account,"
        strSQL = strSQL & "       Reporting_To              = @reporting_to,"
        strSQL = strSQL & "       Status                    = @status, "
        strSQL = strSQL & "       OfficialLast_Date         = @officiallast_date, "
        strSQL = strSQL & "       PhysicalLast_Date         = @physicallast_date, "
        strSQL = strSQL & "       enable_resignation_email  = @enable_resignation_email, "
        strSQL = strSQL & "       LastUpdated_By            = @lastupdated_by, "
        strSQL = strSQL & "       LastUpdated_Date          = getdate() "
        strSQL = strSQL & "Where  Company_Code              = @company_code and "
        strSQL = strSQL & "       Emp_ID                    = @emp_id "
        '------------------------------------------------------------------------------------------------
      End If

      sqlCmd.CommandText = strSQL

      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rObjEmployee.Company_Code)
      sqlCmd.Parameters.AddWithValue("@emp_id", rObjEmployee.Employee_ID.ToUpper)
      sqlCmd.Parameters.AddWithValue("@emp_name", rObjEmployee.Employee_Name)
      sqlCmd.Parameters.AddWithValue("@Alias_Name", rObjEmployee.Alias_Name)
      sqlCmd.Parameters.AddWithValue("@bank_account_name", rObjEmployee.Bank_Account_Name)
      sqlCmd.Parameters.AddWithValue("@pseudo_id", rObjEmployee.Pseudo_ID.ToUpper)
      sqlCmd.Parameters.AddWithValue("@orgstruct_code", rObjEmployee.OrgStruct_Code)

      sqlCmd.Parameters.AddWithValue("@designation", rObjEmployee.Designation)

      sqlCmd.Parameters.AddWithValue("@ext_number", rObjEmployee.Ext_Number)
      sqlCmd.Parameters.AddWithValue("@DID_number", rObjEmployee.DID_Number)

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

      If (rObjEmployee.Action = "UPDATE") Then
        sqlCmd.Parameters.AddWithValue("@physicallast_date", IIf(rObjEmployee.PhysicalLast_Date = "", DBNull.Value, rObjEmployee.PhysicalLast_Date))
        sqlCmd.Parameters.AddWithValue("@officiallast_date", IIf(rObjEmployee.OfficialLast_Date = "", DBNull.Value, rObjEmployee.OfficialLast_Date))
        sqlCmd.Parameters.AddWithValue("@enable_resignation_email", IIf(rObjEmployee.Enable_Resignation_Email = "", DBNull.Value, rObjEmployee.Enable_Resignation_Email))
      End If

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

  Public Shared Function IsHODInUsed(ByVal rStrEmployeeID As String, ByRef rObjMessage As MessageObject) As Boolean

    '-----------------------------------------------------------------------------------------
    '---  1. This section checks if user is active                                         ---
    '-----------------------------------------------------------------------------------------

    Dim objUser As User = Nothing
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim strSQL As String = ""
    IsHODInUsed = False
    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Select * "
      strSQL = strSQL & "From   Employee_Head "
      strSQL = strSQL & "Where  HOD_ID in (select User_ID from User_Head where Emp_ID = @employee_id) "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@employee_id", rStrEmployeeID)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      If sqlReader.Read() Then
        IsHODInUsed = True
      End If
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "IsHODInUsed"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

  End Function

  Public Shared Sub UpdateEmployeeHOD(ByVal rStrCompanyCode As String, ByVal rStrEmployeeID As String, ByVal rStrHODID As String, ByRef rObjMessage As MessageObject)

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


      strSQL = ""
      strSQL = strSQL & "Update Employee_Head "
      strSQL = strSQL & "Set    HOD_ID            = @hod_id "
      strSQL = strSQL & "Where  Company_Code      = @company_code and "
      strSQL = strSQL & "       HOD_ID            = @employee_id "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL

      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@hod_id", rStrHODID)
      sqlCmd.Parameters.AddWithValue("@employee_id", rStrEmployeeID)

      sqlCmd.ExecuteNonQuery()
      trnSQL.Commit()

    Catch ex As SqlException
      trnSQL.Rollback()
      rObjMessage.MsgCode = "UpdatingEmployeeHOD"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      trnSQL.Dispose()
      conSQL.Close()
      conSQL.Dispose()
    End Try
    rObjMessage.ReturnKey = rStrHODID
  End Sub

  Public Shared Sub UpdateEmployeeReportingTo(ByVal rStrCompanyCode As String, ByVal rStrEmployeeID As String, ByVal rStrReportingTo As String, ByRef rObjMessage As MessageObject)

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


      strSQL = ""
      strSQL = strSQL & "Update Employee_Head "
      strSQL = strSQL & "Set    Reporting_To      = @reporting_to "
      strSQL = strSQL & "Where  Company_Code      = @company_code and "
      strSQL = strSQL & "       Reporting_To      = @employee_id "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL

      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@reporting_to", rStrReportingTo)
      sqlCmd.Parameters.AddWithValue("@employee_id", rStrEmployeeID)

      sqlCmd.ExecuteNonQuery()
      trnSQL.Commit()

    Catch ex As SqlException
      trnSQL.Rollback()
      rObjMessage.MsgCode = "UpdatingEmployeeReportingTo"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      trnSQL.Dispose()
      conSQL.Close()
      conSQL.Dispose()
    End Try
    rObjMessage.ReturnKey = rStrReportingTo
  End Sub

#End Region

#Region "Public function Employee Email"

  Public Shared Function GetEmployeeEmails(ByVal rStrCompanyCode As String, ByVal rStrEmployeeID As String, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of Employee) 'ok

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master records.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim objEmployee As Employee
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim lstEmployee As List(Of Employee) = New List(Of Employee)
    Dim strSQL As String = ""

    conSQL = New SqlConnection(rStrConnString)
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

  Public Shared Sub InsertEmployeeEmail(ByVal rObjEmployee As Employee, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section inserts Employee Email record.                                   ---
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

  Public Shared Sub DeleteEmployeeEmails(ByVal rStrCompanyCode As String, ByVal rStrEmployeeID As String, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section deletes Employee Email record.                                           ---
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

    'Dim objEmployee As Employee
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
      strSQL = strSQL & " SELECT ISNULL(EE.Email,U.Email) Email  "
      strSQL = strSQL & " FROM User_Group UG "
      strSQL = strSQL & " 	JOIN User_Head U ON UG.Company_Code = U.Company_Code AND UG.User_ID = U.User_ID  "
      strSQL = strSQL & " 	LEFT JOIN Employee_Head EH ON UG.Company_Code = EH.Company_Code AND  EH.Emp_ID = U.Emp_ID "
      strSQL = strSQL & "                                 and EH.Status = @ActiveStatus "
      strSQL = strSQL & " 	LEFT JOIN Employee_Email EE ON  UG.Company_Code = EE.Company_Code AND  EE.Emp_ID = EH.Emp_ID  "
      strSQL = strSQL & "                                 and [Primary] = @Yes "
      strSQL = strSQL & " WHERE UG.Company_Code = @Company_Code "
      strSQL = strSQL & " and UG.Group_Code = @Group_Code "
      strSQL = strSQL & " and U.Status =  @ActiveStatus "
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
        StrEmail = StrEmail + sqlReader.GetString(sqlReader.GetOrdinal("Email")) + ";"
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

  Public Shared Function GetRequesterDelegationByCriteria(ByVal rObjRequester As Employee, ByRef rObjMessage As MessageObject) As List(Of Employee)
    Dim lstEmployee As List(Of Employee) = New List(Of Employee)
    Dim objEmployee As Employee = New Employee
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim strSQL As String = ""
    Dim i As Integer = 0
    conSQL = New SqlConnection(GeneralManager.GetConnectionString())
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""

      strSQL = ""
      strSQL = strSQL & "select a.Unikey, a.Company_Code, a.Requester_ID, b.User_Name as Requester_Name, a.Delegatee_ID,   "
      strSQL = strSQL & "       c.User_Name as Delegatee_Name, a.Delegate_Period_From, a.Delegate_Period_To "
      strSQL = strSQL & "From   Requester_Delegation a "
      strSQL = strSQL & "         Left Join User_Head b ON a.Company_Code = b.Company_Code and a.Requester_ID = b.User_ID "
      strSQL = strSQL & "         Left Join User_Head c ON a.Company_Code = c.Company_Code and a.Delegatee_ID = c.User_ID "
      strSQL = strSQL & "Where  (a.Delegatee_ID = @Requester_ID OR @Delegatee_ID = a.Requester_ID OR (@Requester_ID = a.Requester_ID AND @Delegatee_ID = a.Delegatee_ID)) and "
      strSQL = strSQL & "       ((@period_to BETWEEN a.Delegate_Period_From and a.Delegate_Period_To)  OR "
      strSQL = strSQL & "       (@period_from BETWEEN a.Delegate_Period_From and a.Delegate_Period_To))  and "
      strSQL = strSQL & "       (a.Company_Code = @company_code)  "

      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rObjRequester.Company_Code)
      sqlCmd.Parameters.AddWithValue("@Requester_ID", rObjRequester.Requester_ID)
      sqlCmd.Parameters.AddWithValue("@Delegatee_ID", rObjRequester.Delegatee_ID)
      sqlCmd.Parameters.AddWithValue("@period_to", rObjRequester.Delegate_Period_To)
      sqlCmd.Parameters.AddWithValue("@period_from", rObjRequester.Delegate_Period_From)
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
      rObjMessage.MsgCode = "GettingDelegation"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try
    Return lstEmployee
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
      sqlCmd.Parameters.AddWithValue("@delegate_period_to", rObjEmployee.Delegate_Period_To & " 23:59:59")
      sqlCmd.Parameters.AddWithValue("@created_by", rObjEmployee.Created_By)
      sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjEmployee.LastUpdated_By)
      sqlCmd.ExecuteNonQuery()


      '--- Insert/Update to History Table 
      If (rObjEmployee.Action = "INSERT") Then 'INSERT
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "Insert Into Requester_Delegation_History ( "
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

      End If

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rObjEmployee.Company_Code)
      sqlCmd.Parameters.AddWithValue("@getdate", rObjEmployee.Unikey)
      sqlCmd.Parameters.AddWithValue("@requester_id", rObjEmployee.Requester_ID)
      sqlCmd.Parameters.AddWithValue("@delegatee_id", rObjEmployee.Delegatee_ID)
      sqlCmd.Parameters.AddWithValue("@delegate_period_from", rObjEmployee.Delegate_Period_From)
      sqlCmd.Parameters.AddWithValue("@delegate_period_to", rObjEmployee.Delegate_Period_To & " 23:59:59")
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

  Public Shared Sub DeleteRequesterDelegation(ByVal rObjEmployee As Employee, ByRef rObjMessage As MessageObject)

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

      '------------------------------------------------------------------------------------------------

      strSQL = ""
      strSQL = strSQL & " DELETE FROM Requester_Delegation"
      strSQL = strSQL & " WHERE Unikey  IN"
      strSQL = strSQL & " ("
      strSQL = strSQL & "   Select Unikey"
      strSQL = strSQL & " 	FROM Requester_Delegation RD"
      strSQL = strSQL & " 	WHERE  RD.Delegatee_ID + CAST(RD.Delegate_Period_From as VARCHAR) + CAST(RD.Delegate_Period_To as VARCHAR) IN"
      strSQL = strSQL & "	("
      strSQL = strSQL & "		SELECT Delegatee_ID + CAST(Delegate_Period_From as VARCHAR) + CAST(Delegate_Period_To as VARCHAR) "
      strSQL = strSQL & "   FROM Requester_Delegation"
      strSQL = strSQL & "		WHERE Unikey = @unikey AND Company_Code =@Company_Code"
      strSQL = strSQL & "	)"

      If UserManager.GetAccessControl("RDEL009", rObjMessage) Then
        strSQL = strSQL & "	AND RD.Requester_ID  IN (select Emp_ID  from Employee_Head where Dept_Code =@Management_Department AND Status = @status_active)"
      Else
        strSQL = strSQL & "	AND Unikey = @unikey"
      End If

      strSQL = strSQL & " ) "
      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@unikey", rObjEmployee.Unikey)
      sqlCmd.Parameters.AddWithValue("@company_code", rObjEmployee.Company_Code)
      sqlCmd.Parameters.AddWithValue("@status_active", GeneralManager.GetStatusActive)
      sqlCmd.Parameters.AddWithValue("@Management_Department", GeneralManager.GetManagementDepartment)

      sqlCmd.ExecuteNonQuery()

      trnSQL.Commit()

    Catch ex As SqlException
      rObjMessage.MsgCode = "DeletingDelegation"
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
