Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic

Public Class RequestItemDB

#Region "Private Functions"

  Private Shared Function GetRequestItemTableSortBy(ByVal rStrSort As String) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section sets sorting setting for Server List.                             ---
    '-----------------------------------------------------------------------------------------
    Select Case LCase(rStrSort)
      Case "request_refno"
        Return "a.Request_RefNo"
      Case "request_refno desc"
        Return "a.Request_RefNo Desc"
      Case "effective_date"
        Return "a.Effective_Date"
      Case "effective_date desc"
        Return "a.Effective_Date Desc"
      Case "employee_id"
        Return "a.Emp_ID"
      Case "employee_id desc"
        Return "a.Emp_ID Desc"
      Case "employee_name"
        Return "b.Emp_Name"
      Case "employee_name desc"
        Return "b.Emp_Name Desc"
      Case "reportingto_name"
        Return "c.Emp_Name"
      Case "reportingto_name desc"
        Return "c.Emp_Name Desc"
      Case "hod_name"
        Return "d.Emp_Name"
      Case "hod_name desc"
        Return "d.Emp_Name Desc"
      Case "it_status_desc"
        Return "a.Description"
      Case "it_status_desc desc"
        Return "a.Description Desc"
      Case "admin_status_desc"
        Return "a.Description"
      Case "admin_status_desc desc"
        Return "a.Description Desc"
      Case "corpsec_status_desc"
        Return "a.CorpSec_Status_Desc"
      Case "corpsec_status_desc desc"
        Return "a.CorpSec_Status_Desc Desc"
      Case "status"
        Return "e.Status"
      Case "status desc"
        Return "e.Status Desc"
      Case "creation_date"
        Return "a.Creation_Date"
      Case "creation_date"
        Return "a.Creation_Date Desc"
      Case Else
        Return "a.Request_RefNo desc"
    End Select

  End Function

  Private Shared Function GetRequestItemDetailTableSortBy(ByVal rStrSort As String) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section sets sorting setting for Server List.                             ---
    '-----------------------------------------------------------------------------------------
    Select Case LCase(rStrSort)
      Case "description"
        Return "a.Description"
      Case "description desc"
        Return "a.Description Desc"
      Case Else
        Return "a.Sequence asc, a.Description asc"
    End Select

  End Function

  Private Shared Function GetRequestItemListTableSortBy(ByVal rStrSort As String) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section sets sorting setting for Request Item List.                      ---
    '-----------------------------------------------------------------------------------------
    Select Case LCase(rStrSort)
      Case "request_refno"
        Return "a.Request_RefNo"
      Case "request_refno desc"
        Return "a.Request_RefNo Desc"
      Case "creation_date"
        Return "a.Creation_Date"
      Case "creation_date desc"
        Return "a.Creation_Date Desc"
      Case "employee_id"
        Return "a.Emp_ID"
      Case "employee_id desc"
        Return "a.Emp_ID Desc"
      Case "employee_name"
        Return "b.Emp_Name"
      Case "employee_name desc"
        Return "b.Emp_Name Desc"
      Case "status"
        Return "e.Status"
      Case "status desc"
        Return "e.Status Desc"
      Case Else
        Return "a.Request_RefNo desc"
    End Select

  End Function

#End Region

#Region "Public Functions (Request Item Head)"

  Public Shared Function GetRequestItem(ByVal rStrCompanyCode As String, ByVal rStrRequestSysNo As String, ByRef rObjMessage As MessageObject) As RequestItem

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a Request                                           ---
    '-----------------------------------------------------------------------------------------

    Dim objRequestItem As RequestItem = Nothing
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
      strSQL = strSQL & "From   Request_Item_Head "
      strSQL = strSQL & "Where  (Company_Code   = @company_code) and "
      strSQL = strSQL & "       (Request_SysNo  = @request_sysno) "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rStrCompanyCode
      sqlCmd.Parameters.Add("@request_sysno", SqlDbType.VarChar).Value = rStrRequestSysNo

      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objRequestItem = New RequestItem()
        objRequestItem.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
        objRequestItem.Request_SysNo = sqlReader.GetString(sqlReader.GetOrdinal("Request_SysNo"))
        objRequestItem.Request_RefNo = sqlReader.GetString(sqlReader.GetOrdinal("Request_RefNo"))
        objRequestItem.Employee_ID = sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID"))

        objRequestItem.Request_By = sqlReader.GetString(sqlReader.GetOrdinal("Request_By"))

        If (sqlReader.GetValue(sqlReader.GetOrdinal("Effective_Date")).Equals(DBNull.Value)) Then
          objRequestItem.Effective_Date = ""
        Else
          objRequestItem.Effective_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetDateTimeReadOnlyFormatConfig)
        End If
        objRequestItem.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))

        objRequestItem.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
        If (sqlReader.GetValue(sqlReader.GetOrdinal("Creation_Date")).Equals(DBNull.Value)) Then
          objRequestItem.Creation_Date = ""
        Else
          objRequestItem.Creation_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date")), GeneralManager.GetDateTimeReadOnlyFormatConfig)
        End If
        objRequestItem.LastUpdated_By = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
        If (sqlReader.GetValue(sqlReader.GetOrdinal("LastUpdated_Date")).Equals(DBNull.Value)) Then
          objRequestItem.LastUpdated_Date = ""
        Else
          objRequestItem.LastUpdated_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("LastUpdated_Date")), GeneralManager.GetDateTimeReadOnlyFormatConfig)
        End If
      End While
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingRequestItem"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try
    If objRequestItem.Status <> GeneralManager.GetRequestItemStatusActive And objRequestItem.Status <> GeneralManager.GetRequestItemStatusInactive And objRequestItem.Status <> GeneralManager.GetRequestItemStatusFulfilled Then
      Dim objApproval As Approval = ApprovalManager.GetApprovalItemStatus(rStrRequestSysNo, "", objRequestItem.Employee_ID, rObjMessage)
      If objApproval IsNot Nothing Then
        objRequestItem.Approver1_By = objApproval.Approver1_By
        objRequestItem.Approver1_ByName = objApproval.Approver1_ByName
        objRequestItem.Approver1_Date = objApproval.Approver1_Date
        objRequestItem.Approver2_By = objApproval.Approver2_By
        objRequestItem.Approver2_ByName = objApproval.Approver2_ByName
        objRequestItem.Approver2_Date = objApproval.Approver2_Date
        objRequestItem.Approval_Status = objApproval.Status
        objRequestItem.Approval_Status_Desc = objApproval.Status_Desc
        objRequestItem.Approver1_Remark = objApproval.Approver1_Remark
        objRequestItem.Approver2_Remark = objApproval.Approver2_Remark
        objRequestItem.Requester_By = objApproval.Created_By
        objRequestItem.Requester_ByName = objApproval.Created_ByName
        objRequestItem.HODApprover_By = objApproval.HODApprover_By
        objRequestItem.HODApprover_ByName = objApproval.HODApprover_ByName
        objRequestItem.HODApprover_Date = objApproval.HODApprover_Date
        objRequestItem.HODApprover_Remark = objApproval.HODApprover_Remark
      End If
    End If
   


    Return objRequestItem

  End Function

  Public Shared Function GetRequestItems(ByVal rStrCompanyCode As String, ByVal rStrEmployeeID As String, ByVal rStrEmployeeName As String, _
                                          ByVal rStrCompanyName As String, ByVal rStrDepartmentName As String, _
                                          ByVal rStrReportingToID As String, ByVal rStrReportingToName As String, _
                                          ByVal rStrHODID As String, ByVal rStrHODName As String, _
                                          ByVal rStrRequestRefNo As String, ByVal rStrStatusDesc As String, _
                                          ByVal rStrDateFrom As String, ByVal rStrDateTo As String, _
                                          ByVal rBlnNewEmployee As Boolean, ByVal rStrSort As String, ByRef rObjMessage As MessageObject) As List(Of RequestItem)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Requests.                                           ---
    '-----------------------------------------------------------------------------------------
    Dim lstRequestItems As List(Of RequestItem) = New List(Of RequestItem)
    Dim objRequestItem As RequestItem = Nothing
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


      strSQL = strSQL & "Select b.Company_Code, a.Request_SysNo, a.Request_RefNo, a.Effective_Date, b.Emp_ID , "
      strSQL = strSQL & "       b.Emp_Name, c.Emp_Name as ReportingTo_Name, d.Emp_Name as HOD_Name, a.Status as Form_Status, "
      strSQL = strSQL & "       e.Description as Form_Status_Desc, f.OrgStruct_Description, g.Dept_Description, "
      strSQL = strSQL & "       a.Created_By, a.Creation_Date, a.LastUpdated_By, a.LastUpdated_Date "
      strSQL = strSQL & "       , CORSEC = ISNULL(CASE WHEN CORSEC = 0 THEN '-' ELSE CASE WHEN CORSEC= CORSECF THEN 'F' ELSE 'P' END END,'-') "
      strSQL = strSQL & "       , HRADM = ISNULL(CASE WHEN HRADM = 0 THEN '-' ELSE CASE WHEN HRADM= HRADMF THEN 'F' ELSE 'P' END END,'-') "
      strSQL = strSQL & "       , ITHD = ISNULL(CASE WHEN ITHD = 0 THEN '-' ELSE CASE WHEN ITHD= ITHDF THEN 'F' ELSE 'P' END END,'-')"
      strSQL = strSQL & "From   Employee_Head as b "
      strSQL = strSQL & "         Left Join Request_Item_Head as a on a.Company_Code = b.Company_Code and b.Emp_ID = a.Emp_ID "
      strSQL = strSQL & "         Left Join Employee_Head as c on c.Company_Code = b.Company_Code and b.Reporting_To = c.Emp_ID "
      strSQL = strSQL & "         Left Join Employee_Head as d on d.Company_Code = b.Company_Code and b.HOD_ID = d.Emp_ID "
      strSQL = strSQL & "         Left Join SYS_RequestItemHeadStatus as e on e.Company_Code = a.Company_Code and a.Status = e.Code "
      strSQL = strSQL & "         Left Join OrgStruct_Head as f on f.Company_Code = b.Company_Code and b.OrgStruct_Code = f.OrgStruct_Code "
      strSQL = strSQL & "         Left Join OrgStruct_Dept as g on g.Company_Code = b.Company_Code and b.OrgStruct_Code = g.OrgStruct_Code and b.Dept_Code = g.Dept_Code "
      strSQL = strSQL & "         LEFT JOIN (	SELECT Request_SysNo, "
      strSQL = strSQL & "								CORSEC = SUM(CASE WHEN ItemProvider_Code= 'CORSEC' THEN 1 ELSE 0 END) ,"
      strSQL = strSQL & "								HRADM = SUM(CASE WHEN ItemProvider_Code= 'HRADM' THEN 1 ELSE 0 END) ,"
      strSQL = strSQL & "								ITHD = SUM(CASE WHEN ItemProvider_Code= 'ITHD' THEN 1 ELSE 0 END ), "
      strSQL = strSQL & "								CORSECF = SUM(CASE WHEN ItemProvider_Code= 'CORSEC' and requestItemDetail_Status = 'F' THEN 1 ELSE 0 END) ,"
      strSQL = strSQL & "								HRADMF = SUM(CASE WHEN ItemProvider_Code= 'HRADM' and requestItemDetail_Status = 'F' THEN 1 ELSE 0 END) ,"
      strSQL = strSQL & "								ITHDF = SUM(CASE WHEN ItemProvider_Code= 'ITHD' and requestItemDetail_Status = 'F' THEN 1 ELSE 0 END ) "
      strSQL = strSQL & "						  FROM	Request_Item_Detail RID"
      strSQL = strSQL & "								 JOIN Item_Head IH ON RID.Item_Code = IH.Code "
      strSQL = strSQL & "								 JOIN  Master_ItemCategory MIC ON MIC.Code =IH.ItemCategory_Code AND ItemForm_Code ='P'"
      strSQL = strSQL & "						  GROUP BY  Request_SysNo )X ON X.Request_SysNo = a.Request_SysNo "
      strSQL = strSQL & "Where  (b.Company_Code             = @company_code) and "
      strSQL = strSQL & "       (b.Emp_ID                   like @emp_id or @emp_id is null) and "
      strSQL = strSQL & "       (b.Emp_Name                 like @emp_name or @emp_name is null) and "
      strSQL = strSQL & "       (f.OrgStruct_Description    like @orgstruct_desc or f.Short_Name like @orgstruct_desc or @orgstruct_desc is null) and "
      strSQL = strSQL & "       (g.Dept_Description         like @dep_desc or @dep_desc is null) and "
      strSQL = strSQL & "       (c.Emp_Name                 like @reportingto_name or @reportingto_name is null) and "
      strSQL = strSQL & "       (b.Reporting_To             = @reportingto_id or @reportingto_id is null) and "
      strSQL = strSQL & "       (d.Emp_Name                 like @hod_name or @hod_name is null) and "
      strSQL = strSQL & "       (b.HOD_ID                   = @hod_id or @hod_id is null) and "
      strSQL = strSQL & "       (a.Request_RefNo            like @request_refno or @request_refno is null) and "
      strSQL = strSQL & "       (a.Created_By               >= @date_from or @date_from  is null) and "
      strSQL = strSQL & "       (a.Created_By               <= @date_to or @date_to  is null) and  "
      If rBlnNewEmployee = False Then
        strSQL = strSQL & "     (a.Request_SysNo is not null) and "
      End If
      strSQL = strSQL & "       (a.Status                   = @status or @status is null)  "

      strSQL = strSQL & "Order by  " & GetRequestItemTableSortBy(rStrSort)

      '------------------------------------------------------------------------------------------------
      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()

      sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rStrCompanyCode
      sqlCmd.Parameters.Add("@emp_id", SqlDbType.VarChar).Value = IIf(rStrEmployeeID = "", DBNull.Value, "%" & rStrEmployeeID & "%")
      sqlCmd.Parameters.AddWithValue("@emp_name", IIf(rStrEmployeeName = "", DBNull.Value, "%" & rStrEmployeeName & "%"))
      sqlCmd.Parameters.AddWithValue("@orgstruct_desc", IIf(rStrCompanyName = "", DBNull.Value, "%" & rStrCompanyName & "%"))
      sqlCmd.Parameters.AddWithValue("@dep_desc", IIf(rStrDepartmentName = "", DBNull.Value, "%" & rStrDepartmentName & "%"))
      sqlCmd.Parameters.AddWithValue("@reportingto_name", IIf(rStrReportingToName = "", DBNull.Value, "%" & rStrReportingToName & "%"))
      sqlCmd.Parameters.Add("@reportingto_id", SqlDbType.VarChar).Value = IIf(rStrReportingToID = "", DBNull.Value, rStrReportingToID)
      sqlCmd.Parameters.AddWithValue("@hod_name", IIf(rStrHODName = "", DBNull.Value, "%" & rStrHODName & "%"))
      sqlCmd.Parameters.Add("@hod_id", SqlDbType.VarChar).Value = IIf(rStrHODID = "", DBNull.Value, rStrHODID)
      sqlCmd.Parameters.Add("@request_refno", SqlDbType.VarChar).Value = IIf(rStrRequestRefNo = "", DBNull.Value, "%" & rStrRequestRefNo & "%")
      sqlCmd.Parameters.AddWithValue("@date_from", IIf(rStrDateFrom = "", DBNull.Value, rStrDateFrom))
      sqlCmd.Parameters.AddWithValue("@date_to", IIf(rStrDateTo = "", DBNull.Value, rStrDateTo))
      sqlCmd.Parameters.AddWithValue("@status", IIf(rStrStatusDesc = "", DBNull.Value, rStrStatusDesc))

      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()

        objRequestItem = New RequestItem()
        objRequestItem.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Request_SysNo")).Equals(DBNull.Value)) Then
          objRequestItem.Request_SysNo = sqlReader.GetString(sqlReader.GetOrdinal("Request_SysNo"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Request_RefNo")).Equals(DBNull.Value)) Then
          objRequestItem.Request_RefNo = sqlReader.GetString(sqlReader.GetOrdinal("Request_RefNo"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Effective_Date")).Equals(DBNull.Value)) Then
          objRequestItem.Effective_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Emp_ID")).Equals(DBNull.Value)) Then
          objRequestItem.Employee_ID = sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Emp_Name")).Equals(DBNull.Value)) Then
          objRequestItem.Employee_Name = sqlReader.GetString(sqlReader.GetOrdinal("Emp_Name"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ReportingTo_Name")).Equals(DBNull.Value)) Then
          objRequestItem.ReportingTo_Name = sqlReader.GetString(sqlReader.GetOrdinal("ReportingTo_Name"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("HOD_Name")).Equals(DBNull.Value)) Then
          objRequestItem.HOD_Name = sqlReader.GetString(sqlReader.GetOrdinal("HOD_Name"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Form_Status")).Equals(DBNull.Value)) Then
          objRequestItem.Status = sqlReader.GetString(sqlReader.GetOrdinal("Form_Status"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Form_Status_Desc")).Equals(DBNull.Value)) Then
          objRequestItem.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Form_Status_Desc"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Created_By")).Equals(DBNull.Value)) Then
          objRequestItem.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Creation_Date")).Equals(DBNull.Value)) Then
          objRequestItem.Creation_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("LastUpdated_By")).Equals(DBNull.Value)) Then
          objRequestItem.LastUpdated_By = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("LastUpdated_Date")).Equals(DBNull.Value)) Then
          objRequestItem.LastUpdated_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("LastUpdated_Date")), GeneralManager.GetDateTimeReadOnlyFormatConfig)
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("CORSEC")).Equals(DBNull.Value)) Then
          objRequestItem.CorpSec_Status_Code = sqlReader.GetString(sqlReader.GetOrdinal("CORSEC"))
          If objRequestItem.CorpSec_Status_Code = "P" Then
            objRequestItem.CorpSec_Status_Desc = My.Resources.Caption_Pending
          ElseIf objRequestItem.CorpSec_Status_Code = "F" Then
            objRequestItem.CorpSec_Status_Desc = My.Resources.Caption_Fulfilled
          Else
            objRequestItem.CorpSec_Status_Desc = "-"
          End If 
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("HRADM")).Equals(DBNull.Value)) Then
          objRequestItem.Admin_Status_Code = sqlReader.GetString(sqlReader.GetOrdinal("HRADM"))
          If objRequestItem.Admin_Status_Code = "P" Then
            objRequestItem.Admin_Status_Desc = My.Resources.Caption_Pending
          ElseIf objRequestItem.Admin_Status_Code = "F" Then
            objRequestItem.Admin_Status_Desc = My.Resources.Caption_Fulfilled
          Else
            objRequestItem.Admin_Status_Desc = "-"
          End If
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ITHD")).Equals(DBNull.Value)) Then
          objRequestItem.IT_Status_Code = sqlReader.GetString(sqlReader.GetOrdinal("ITHD"))
          If objRequestItem.IT_Status_Code = "P" Then
            objRequestItem.IT_Status_Desc = My.Resources.Caption_Pending
          ElseIf objRequestItem.IT_Status_Code = "F" Then
            objRequestItem.IT_Status_Desc = My.Resources.Caption_Fulfilled
          Else
            objRequestItem.IT_Status_Desc = "-"
          End If
        End If
        lstRequestItems.Add(objRequestItem)
      End While
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingRequests"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return lstRequestItems

  End Function

  Public Shared Function GetRequestItemList(ByVal rStrCompanyCode As String, ByVal rStrEmployeeID As String, ByVal rStrEmployeeName As String, _
                                            ByVal rStrRequestRefNo As String, ByVal rStrDateFrom As String, ByVal rStrDateTo As String, _
                                            ByVal rStrItemDetailStatus As String, ByVal rStrUserID As String, _
                                            ByVal rStrSort As String, ByRef rObjMessage As MessageObject) As List(Of RequestItem)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Request Items for popup.                                   ---
    '-----------------------------------------------------------------------------------------
    Dim lstRequestItems As List(Of RequestItem) = New List(Of RequestItem)
    Dim objRequestItem As RequestItem = Nothing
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
      strSQL = strSQL & "Select a.Company_Code, a.Request_SysNo, a.Request_RefNo, a.Creation_Date, "
      strSQL = strSQL & "       b.Emp_ID, b.Emp_Name, c.OrgStruct_Description, d.Dept_Description, "
      strSQL = strSQL & "       a.Status as Form_Status, e.Description as Form_Status_Desc "
      strSQL = strSQL & "From   Request_Item_Head As a "
      strSQL = strSQL & "         Left Join Employee_Head As b              On a.Company_Code = b.Company_Code And a.Emp_ID = b.Emp_ID "
      strSQL = strSQL & "         Left Join OrgStruct_Head As c             On a.Company_Code = c.Company_Code And b.OrgStruct_Code = c.OrgStruct_Code "
      strSQL = strSQL & "         Left Join OrgStruct_Dept As d             On a.Company_Code = d.Company_Code And b.OrgStruct_Code = d.OrgStruct_Code and b.Dept_Code = d.Dept_Code "
      strSQL = strSQL & "         Left Join SYS_RequestItemHeadStatus As e  On a.Company_Code = e.Company_Code And a.Status = e.Code "
      strSQL = strSQL & "Where  (a.Company_Code             = @company_code) "
      strSQL = strSQL & "And    (b.Emp_ID                   Like @emp_id Or @emp_id Is Null) "
      strSQL = strSQL & "And    (b.Emp_Name                 Like @emp_name Or @emp_name Is Null) "
      strSQL = strSQL & "And    (a.Request_RefNo            Like @request_refno or @request_refno Is Null) "
      strSQL = strSQL & "And    (a.Creation_Date            >= @date_from Or @date_from Is Null) "
      strSQL = strSQL & "And    (a.Creation_Date            <= @date_to Or @date_to Is Null) "
      strSQL = strSQL & "And Exists "
      strSQL = strSQL & "    (Select Item_Code From Request_Item_Detail As z "
      strSQL = strSQL & "           Left Join Item_Head As y				   On z.Company_Code = y.Company_Code And z.Item_Code = y.Code"
      strSQL = strSQL & "           Left Join Master_ItemCategory As x On z.Company_Code = x.Company_Code And y.ItemCategory_Code = x.Code"
      strSQL = strSQL & "     Where a.Company_Code = z.Company_Code And a.Request_SysNo = z.Request_SysNo "
      strSQL = strSQL & "     And	  z.RequestItemDetail_Status  = @itemdetail_status "
      strSQL = strSQL & "     And   x.ItemForm_Code             = @itemform_code "
      strSQL = strSQL & "     And   x.ItemProvider_Code In "
      strSQL = strSQL & "               (Select ItemProvider_Code From User_ItemProvider "
      strSQL = strSQL & "                Where Company_Code  = a.Company_Code "
      strSQL = strSQL & "                And   User_ID       = @user_id) ) "

      strSQL = strSQL & "Order by  " & GetRequestItemListTableSortBy(rStrSort)

      '------------------------------------------------------------------------------------------------
      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()

      sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rStrCompanyCode
      sqlCmd.Parameters.Add("@emp_id", SqlDbType.VarChar).Value = IIf(rStrEmployeeID = "", DBNull.Value, "%" & rStrEmployeeID & "%")
      sqlCmd.Parameters.AddWithValue("@emp_name", IIf(rStrEmployeeName = "", DBNull.Value, "%" & rStrEmployeeName & "%"))
      sqlCmd.Parameters.Add("@request_refno", SqlDbType.VarChar).Value = IIf(rStrRequestRefNo = "", DBNull.Value, "%" & rStrRequestRefNo & "%")
      sqlCmd.Parameters.AddWithValue("@date_from", IIf(rStrDateFrom = "", DBNull.Value, rStrDateFrom))
      sqlCmd.Parameters.AddWithValue("@date_to", IIf(rStrDateTo = "", DBNull.Value, rStrDateTo))
      sqlCmd.Parameters.Add("@itemdetail_status", SqlDbType.VarChar).Value = rStrItemDetailStatus
      sqlCmd.Parameters.Add("@itemform_code", SqlDbType.VarChar).Value = GeneralManager.GetItemFormPhysical
      sqlCmd.Parameters.Add("@user_id", SqlDbType.VarChar).Value = rStrUserID

      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()

        objRequestItem = New RequestItem()
        objRequestItem.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Request_SysNo")).Equals(DBNull.Value)) Then
          objRequestItem.Request_SysNo = sqlReader.GetString(sqlReader.GetOrdinal("Request_SysNo"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Request_RefNo")).Equals(DBNull.Value)) Then
          objRequestItem.Request_RefNo = sqlReader.GetString(sqlReader.GetOrdinal("Request_RefNo"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Emp_ID")).Equals(DBNull.Value)) Then
          objRequestItem.Employee_ID = sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Emp_Name")).Equals(DBNull.Value)) Then
          objRequestItem.Employee_Name = sqlReader.GetString(sqlReader.GetOrdinal("Emp_Name"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Form_Status")).Equals(DBNull.Value)) Then
          objRequestItem.Status = sqlReader.GetString(sqlReader.GetOrdinal("Form_Status"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Form_Status_Desc")).Equals(DBNull.Value)) Then
          objRequestItem.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Form_Status_Desc"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Creation_Date")).Equals(DBNull.Value)) Then
          objRequestItem.Creation_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
        End If
        lstRequestItems.Add(objRequestItem)
      End While
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingRequestItemList"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return lstRequestItems

  End Function

  Public Shared Sub InsertUpdateRequestItem(ByVal rObjRequestItem As RequestItem, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section inserts request                                   ---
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

      If (GeneralManager.GetIsAutoNumberMenuHeadConfig And rObjRequestItem.Action = "INSERT") Then
        '----------------Sys No
        sqlCmdLocked = New SqlCommand()
        sqlCmdLocked.Connection = conSQLLocked
        sqlCmdLocked.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
        sqlCmdLocked.Transaction = trnSQLLocked

        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "Update SYS_AutoNumberRefRequestItemHead "
        strSQL = strSQL & "Set    LastReadyNumber   = LastReadyNumber + 1 "
        strSQL = strSQL & "Where  Company_Code      = @company_code and "
        strSQL = strSQL & "       Effective_Date   in (Select max(Effective_Date) From   SYS_AutoNumberRefRequestItemHead Where  Company_Code = @company_code and  Effective_Date  < @date_today )  "


        '------------------------------------------------------------------------------------------------
        sqlCmdLocked.CommandText = strSQL
        sqlCmdLocked.Parameters.Clear()
        sqlCmdLocked.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rObjRequestItem.Company_Code
        sqlCmdLocked.Parameters.AddWithValue("@date_today", Format(dtNow, GeneralManager.GetDateTimeEntryFormatConfig))
        sqlCmdLocked.ExecuteNonQuery()

        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "Select * "
        strSQL = strSQL & "From   SYS_AutoNumberRefRequestItemHead "
        strSQL = strSQL & "Where  Company_Code = @company_code and "
        strSQL = strSQL & "       Effective_Date   in (Select max(Effective_Date) From   SYS_AutoNumberRefRequestItemHead Where  Company_Code = @company_code and  Effective_Date  < @date_today )  "

        '------------------------------------------------------------------------------------------------
        sqlCmdLocked.CommandText = strSQL
        sqlCmdLocked.Parameters.Clear()
        sqlCmdLocked.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rObjRequestItem.Company_Code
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

        rObjRequestItem.Request_RefNo = RequestItemManager.GetAutoRequestItemID(strPrefix, lngLastReadyNumber, strSuffix, strFormat)

        '----------------Ref No

        sqlCmdLocked = New SqlCommand()
        sqlCmdLocked.Connection = conSQLLocked
        sqlCmdLocked.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
        sqlCmdLocked.Transaction = trnSQLLocked

        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "Update SYS_AutoNumberRequestItemHead "
        strSQL = strSQL & "Set    LastReadyNumber = LastReadyNumber + 1 "
        strSQL = strSQL & "Where  Company_Code    = @company_code "
        '------------------------------------------------------------------------------------------------
        sqlCmdLocked.CommandText = strSQL
        sqlCmdLocked.Parameters.Clear()
        sqlCmdLocked.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rObjRequestItem.Company_Code

        sqlCmdLocked.ExecuteNonQuery()

        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "Select * "
        strSQL = strSQL & "From   SYS_AutoNumberRequestItemHead "
        strSQL = strSQL & "Where  Company_Code = @company_code "
        '------------------------------------------------------------------------------------------------
        sqlCmdLocked.CommandText = strSQL
        sqlCmdLocked.Parameters.Clear()
        sqlCmdLocked.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rObjRequestItem.Company_Code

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

        rObjRequestItem.Request_SysNo = RequestItemManager.GetAutoRequestItemID(strPrefix, lngLastReadyNumber, strSuffix, strFormat)


      End If

      '--------------------------------------------------------------------------------------------------
      '--- End Generate New ID
      '--------------------------------------------------------------------------------------------------



      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL


      If rObjRequestItem.Action = "INSERT" Then

        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "Insert Into Request_Item_Head ( "
        strSQL = strSQL & "  Company_Code, "
        strSQL = strSQL & "  Request_SysNo, "
        strSQL = strSQL & "  Request_RefNo, "
        strSQL = strSQL & "  Emp_ID, "
        strSQL = strSQL & "  Request_By, "
        strSQL = strSQL & "  Effective_Date, "
        strSQL = strSQL & "  Status, "
        strSQL = strSQL & "  Created_By, "
        strSQL = strSQL & "  Creation_Date, "
        strSQL = strSQL & "  LastUpdated_By, "
        strSQL = strSQL & "  LastUpdated_Date) "
        strSQL = strSQL & "Values ( "
        strSQL = strSQL & "  @company_code, "
        strSQL = strSQL & "  @request_sysno, "
        strSQL = strSQL & "  @request_refno, "
        strSQL = strSQL & "  @emp_id, "
        strSQL = strSQL & "  @request_by, "
        strSQL = strSQL & "  @effective_date, "
        strSQL = strSQL & "  @status, "
        strSQL = strSQL & "  @created_by, "
        strSQL = strSQL & "  getdate(), "
        strSQL = strSQL & "  @lastupdated_by, "
        strSQL = strSQL & "  getdate() "
        strSQL = strSQL & ") "

      Else
        strSQL = ""
        strSQL = strSQL & "Update Request_Item_Head  "
        strSQL = strSQL & "Set    Request_RefNo     = @request_refno, "
        strSQL = strSQL & "       Emp_ID            = @emp_id, "
        'strSQL = strSQL & "       Request_By        = @request_by, "
        strSQL = strSQL & "       Effective_Date    = @effective_date, "
        strSQL = strSQL & "       Status            = @status, "
        strSQL = strSQL & "       LastUpdated_By    = @lastupdated_by, "
        strSQL = strSQL & "       LastUpdated_Date  = getdate() "
        strSQL = strSQL & "Where  Company_Code      = @company_code and "
        strSQL = strSQL & "       Request_SysNo     = @request_sysno "
      End If

      sqlCmd.CommandText = strSQL

      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rObjRequestItem.Company_Code
      sqlCmd.Parameters.Add("@request_sysno", SqlDbType.VarChar).Value = rObjRequestItem.Request_SysNo
      sqlCmd.Parameters.AddWithValue("@request_refno", rObjRequestItem.Request_RefNo)
      sqlCmd.Parameters.AddWithValue("@emp_id", rObjRequestItem.Employee_ID)
      sqlCmd.Parameters.AddWithValue("@request_by", rObjRequestItem.Request_By)
      sqlCmd.Parameters.AddWithValue("@effective_date", rObjRequestItem.Effective_Date)
      sqlCmd.Parameters.AddWithValue("@status", rObjRequestItem.Status)
      sqlCmd.Parameters.AddWithValue("@created_by", rObjRequestItem.Created_By)
      sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjRequestItem.LastUpdated_By)
      sqlCmd.ExecuteNonQuery()
      trnSQL.Commit()

      If (GeneralManager.GetIsAutoNumberMenuHeadConfig And rObjRequestItem.Action = "INSERT") Then
        trnSQLLocked.Commit()
      End If
    Catch ex As SqlException
      trnSQL.Rollback()
      trnSQLLocked.Rollback()
      If (ex.Number = 2627 Or ex.Number = 2601) Then
        rObjMessage.MsgCode = "DuplicationRecordRequestItem"
        rObjMessage.MsgType = "W"
      Else
        rObjMessage.MsgCode = "InsertingUpdatingRequestItem"
        rObjMessage.MsgType = "E"
      End If
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      rObjMessage.ReturnKey = rObjRequestItem.Request_SysNo
      trnSQL.Dispose()
      conSQL.Close()
      conSQL.Dispose()
      trnSQLLocked.Dispose()
      conSQLLocked.Close()
      conSQLLocked.Dispose() 
    End Try

  End Sub

  Public Shared Sub UpdateRequestItemStatus(ByVal rObjRequestItem As RequestItem, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section inserts request                                   ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    Dim conSQLLocked As SqlConnection
    Dim dtNow As Date = Date.Now


    Dim strPrefix As String = ""
    Dim lngLastReadyNumber As Long = 0
    Dim strSuffix As String = ""
    Dim strFormat As String = ""

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction()

    conSQLLocked = New SqlConnection(GeneralManager.GetConnectionString)
    conSQLLocked.Open()
    Dim trnSQLLocked = conSQLLocked.BeginTransaction(GeneralManager.GetIsolationLevelLocked)

    Try
      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL


      strSQL = ""
      strSQL = strSQL & "Update Request_Item_Head  "
      strSQL = strSQL & "Set    Status            = @status, "
      strSQL = strSQL & "       LastUpdated_By    = @lastupdated_by, "
      strSQL = strSQL & "       LastUpdated_Date  = getdate() "
      strSQL = strSQL & "Where  Company_Code      = @company_code and "
      strSQL = strSQL & "       Request_SysNo     = @request_sysno "

      sqlCmd.CommandText = strSQL

      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rObjRequestItem.Company_Code
      sqlCmd.Parameters.Add("@request_sysno", SqlDbType.VarChar).Value = rObjRequestItem.Request_SysNo
      sqlCmd.Parameters.AddWithValue("@status", rObjRequestItem.Status)
      sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjRequestItem.LastUpdated_By)

      sqlCmd.ExecuteNonQuery()
      trnSQL.Commit()

    Catch ex As SqlException
      trnSQL.Rollback()
      trnSQLLocked.Rollback()
      If (ex.Number = 2627 Or ex.Number = 2601) Then
        rObjMessage.MsgCode = "DuplicationRecordRequestItemDetail"
        rObjMessage.MsgType = "W"
      Else
        rObjMessage.MsgCode = "InsertingUpdatingRequestItemDetail"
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
    rObjMessage.ReturnKey = rObjRequestItem.Request_SysNo
  End Sub

  Public Shared Function GetRequestItemCreationLastUpdated(ByVal rStrCompanyCode As String, ByVal rStrRequestSysNo As String, ByRef rObjMessage As MessageObject) As RequestItem

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds handover item head audit information.                      ---
    '-----------------------------------------------------------------------------------------

    Dim objRequestItem As RequestItem = Nothing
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
      strSQL = strSQL & "From   Request_Item_Head as a "
      strSQL = strSQL & "         Left Join User_Head as b on a.Created_By     = b.User_ID and a.Company_code = b.Company_Code "
      strSQL = strSQL & "         Left Join User_Head as c on a.LastUpdated_By = c.User_ID and a.Company_code = c.Company_Code "
      strSQL = strSQL & "Where  (a.Company_Code = @company_code) "
      strSQL = strSQL & "And    (a.Request_SysNo = @request_sysno) "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@request_sysno", rStrRequestSysNo)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objRequestItem = New RequestItem()
        objRequestItem.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
        objRequestItem.Creation_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date"))
        objRequestItem.LastUpdated_By = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
        objRequestItem.LastUpdated_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("LastUpdated_Date"))

        If (sqlReader.GetValue(sqlReader.GetOrdinal("xCreation_By_Name")).Equals(DBNull.Value)) Then
          objRequestItem.Created_ByName = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
        Else
          objRequestItem.Created_ByName = sqlReader.GetString(sqlReader.GetOrdinal("xCreation_By_Name"))
        End If

        If (sqlReader.GetValue(sqlReader.GetOrdinal("xLastUpdated_By_Name")).Equals(DBNull.Value)) Then
          objRequestItem.LastUpdated_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
        Else
          objRequestItem.LastUpdated_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("xLastUpdated_By_Name"))
        End If

      End While
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingRequestItemCreationLastUpdated"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return objRequestItem

  End Function

#End Region

#Region "Public Functions (Request Item Detail)"

  Public Shared Function GetRequestItemDetail(ByVal rStrCompanyCode As String, ByVal rStrRequestSysNo As String, ByVal rStrItemCode As String, ByRef rObjMessage As MessageObject) As RequestItem

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a Request                                           ---
    '-----------------------------------------------------------------------------------------

    Dim objRequestItem As RequestItem = Nothing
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
      strSQL = strSQL & "From   Request_Item_Detail "
      strSQL = strSQL & "Where  (Company_Code   = @company_code) and "
      strSQL = strSQL & "       (Request_SysNo  = @request_sysno) and "
      strSQL = strSQL & "       (Item_Code      = @item_code) "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rStrCompanyCode
      sqlCmd.Parameters.Add("@request_sysno", SqlDbType.VarChar).Value = rStrRequestSysNo
      sqlCmd.Parameters.Add("@item_code", SqlDbType.VarChar).Value = rStrItemCode

      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objRequestItem = New RequestItem()
        objRequestItem.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
        objRequestItem.Request_SysNo = sqlReader.GetString(sqlReader.GetOrdinal("Request_SysNo"))
        objRequestItem.Item_Code = sqlReader.GetString(sqlReader.GetOrdinal("Item_Code"))
        If (sqlReader.GetValue(sqlReader.GetOrdinal("Quantity")).Equals(DBNull.Value)) Then
          objRequestItem.Quantity = ""
        Else
          objRequestItem.Quantity = sqlReader.GetInt32(sqlReader.GetOrdinal("Quantity"))
        End If
        objRequestItem.RequestItemAction_Code = sqlReader.GetString(sqlReader.GetOrdinal("RequestItemAction_Code"))
        objRequestItem.RequestItemDetail_Status = sqlReader.GetString(sqlReader.GetOrdinal("RequestItemDetail_Status"))
        objRequestItem.Remark = sqlReader.GetString(sqlReader.GetOrdinal("Remark"))
      End While
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingRequestItemDetail"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return objRequestItem

  End Function

  Public Shared Function GetRequestItemDetails(ByVal rStrCompanyCode As String, ByVal rStrRequestSysNo As String, _
                                               ByVal rStrItemProviderCode As String, ByVal rStrItemCategoryCode As String, _
                                               ByVal rStrItemColumnCode As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of RequestItem)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a Request                                           ---
    '-----------------------------------------------------------------------------------------

    Dim lstRequestItem As List(Of RequestItem) = New List(Of RequestItem)
    Dim objRequestItem As RequestItem = Nothing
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
      strSQL = strSQL & "select a.Company_Code, a.Code, a.Description, case when b.Request_SysNo is null then 0 else 1 end as Selected, "
      strSQL = strSQL & "       isnull(b.RequestItemAction_Code, '') as RequestItemAction_Code, isnull(b.RequestItemDetail_Status, '') as RequestItemDetail_Status, "
      strSQL = strSQL & "       isnull(b.Quantity,0) as Quantity, c.ItemProvider_Code, c.ItemForm_Code, c.ItemColumn_Code, c.ControlType_Code, "
      strSQL = strSQL & "       b.Remark "
      strSQL = strSQL & " from Item_Head a "
      strSQL = strSQL & "       LEFT JOIN Request_Item_Detail b on a.Company_Code = b.Company_Code and a.Code = b.Item_Code and (b.Request_SysNo  = @request_sysno ) "
      strSQL = strSQL & "       LEFT JOIN Master_ItemCategory c on c.Company_Code = a.Company_Code and c.Code = a.ItemCategory_Code "
      strSQL = strSQL & "Where  (a.Company_Code       = @company_code) and "
      strSQL = strSQL & "       (c.ItemProvider_Code  = @itemprovider_code or @itemprovider_code is null) and "
      strSQL = strSQL & "       (a.ItemCategory_Code  = @itemcategory_code or @itemcategory_code is null) and "
      strSQL = strSQL & "       (c.ItemColumn_Code    = @itemcolumn_code or @itemcolumn_code is null) and "
      strSQL = strSQL & "       (a.Status             = @item_status) "
      strSQL = strSQL & "Order by  " & GetRequestItemDetailTableSortBy(rStrSort)
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rStrCompanyCode
      sqlCmd.Parameters.Add("@item_status", SqlDbType.VarChar).Value = GeneralManager.GetStatusActive
      sqlCmd.Parameters.Add("@request_sysno", SqlDbType.VarChar).Value = IIf(rStrRequestSysNo Is Nothing, "", rStrRequestSysNo)
      sqlCmd.Parameters.Add("@itemprovider_code", SqlDbType.VarChar).Value = IIf(rStrItemProviderCode Is Nothing, DBNull.Value, rStrItemProviderCode)
      sqlCmd.Parameters.Add("@itemcategory_code", SqlDbType.VarChar).Value = IIf(rStrItemCategoryCode Is Nothing, DBNull.Value, rStrItemCategoryCode)
      sqlCmd.Parameters.Add("@itemcolumn_code", SqlDbType.VarChar).Value = IIf(rStrItemColumnCode Is Nothing, DBNull.Value, IIf(rStrItemColumnCode = "", DBNull.Value, rStrItemColumnCode))


      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objRequestItem = New RequestItem()
        objRequestItem.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
        objRequestItem.Request_SysNo = rStrRequestSysNo
        objRequestItem.Item_Code = sqlReader.GetString(sqlReader.GetOrdinal("Code"))
        objRequestItem.Item_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Description"))
        objRequestItem.Selected = CType(sqlReader.GetInt32(sqlReader.GetOrdinal("Selected")), Boolean)
        If (sqlReader.GetValue(sqlReader.GetOrdinal("Quantity")).Equals(DBNull.Value)) Then
          objRequestItem.Quantity = ""
        Else
          objRequestItem.Quantity = sqlReader.GetInt32(sqlReader.GetOrdinal("Quantity"))
        End If
        objRequestItem.RequestItemAction_Code = sqlReader.GetString(sqlReader.GetOrdinal("RequestItemAction_Code"))
        objRequestItem.RequestItemDetail_Status = sqlReader.GetString(sqlReader.GetOrdinal("RequestItemDetail_Status"))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Remark")).Equals(DBNull.Value)) Then
          objRequestItem.Remark = sqlReader.GetString(sqlReader.GetOrdinal("Remark"))
        End If

        objRequestItem.ItemProvider_Code = sqlReader.GetString(sqlReader.GetOrdinal("ItemProvider_Code"))
        objRequestItem.ItemForm_Code = sqlReader.GetString(sqlReader.GetOrdinal("ItemForm_Code"))
        objRequestItem.ItemColumn_Code = sqlReader.GetString(sqlReader.GetOrdinal("ItemColumn_Code"))
        objRequestItem.ControlType_Code = sqlReader.GetString(sqlReader.GetOrdinal("ControlType_Code"))
        lstRequestItem.Add(objRequestItem)
      End While
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingRequestItemDetails"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return lstRequestItem

  End Function

  Public Shared Function GetRequestItemDetailHistorys(ByVal rStrCompanyCode As String, ByVal rStrEmployeeID As String, _
                                               ByVal rStrItemCode As String, _
                                               ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of RequestItem)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a Request                                           ---
    '-----------------------------------------------------------------------------------------

    Dim lstRequestItem As List(Of RequestItem) = New List(Of RequestItem)
    Dim objRequestItem As RequestItem = Nothing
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

      strSQL = strSQL & "SELECT a.Company_Code, a.Request_SysNo, b.Request_RefNo, b.Effective_Date, a.Item_Code, "
      strSQL = strSQL & "       a.Quantity, d.ItemForm_Code, b.Emp_ID, d.ItemProvider_Code, e.Description as ItemProvider_Desc, c.Description "
      strSQL = strSQL & "FROM Request_Item_Detail a "
      strSQL = strSQL & "       INNER JOIN Request_Item_Head b on a.Company_Code = b.Company_Code and a.Request_SysNo = b.Request_SysNo "
      strSQL = strSQL & "       LEFT JOIN Item_Head c on c.Company_Code = a.Company_Code and c.Code = a.Item_Code "
      strSQL = strSQL & "       LEFT JOIN Master_ItemCategory d on d.Company_Code = a.Company_Code and d.Code = c.ItemCategory_Code "
      strSQL = strSQL & "       LEFT JOIN SYS_ItemProvider e on e.Company_Code = a.Company_code and e.Code = d.ItemProvider_Code "
      strSQL = strSQL & "WHERE ((a.RequestItemDetail_Status = @requestitemdetail_statusfulfilled and d.ItemForm_Code = @physical_item) or (a.RequestItemDetail_Status = @requestitemdetail_statusactive and d.ItemForm_Code = @nonphysical_item)) and "
      strSQL = strSQL & "      b.Emp_ID = @employee_id and "
      strSQL = strSQL & "      (a.Item_Code = @item_code or @item_code is null ) and "
      strSQL = strSQL & "      a.Company_Code = @company_code "
      strSQL = strSQL & "ORDER BY e.Sequence, c.Description, b.Effective_Date "

      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.Add("@requestitemdetail_statusfulfilled", SqlDbType.VarChar).Value = GeneralManager.GetRequestItemStatusFulfilled
      sqlCmd.Parameters.Add("@requestitemdetail_statusactive", SqlDbType.VarChar).Value = GeneralManager.GetRequestItemStatusActive
      sqlCmd.Parameters.Add("@physical_item", SqlDbType.VarChar).Value = GeneralManager.GetItemFormPhysical
      sqlCmd.Parameters.Add("@nonphysical_item", SqlDbType.VarChar).Value = GeneralManager.GetItemFormNonPhysical

      sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rStrCompanyCode
      sqlCmd.Parameters.Add("@employee_id", SqlDbType.VarChar).Value = rStrEmployeeID
      sqlCmd.Parameters.Add("@item_code", SqlDbType.VarChar).Value = IIf(rStrItemCode Is Nothing Or rStrItemCode = "", DBNull.Value, rStrItemCode)

      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objRequestItem = New RequestItem()
        objRequestItem.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
        objRequestItem.Request_SysNo = sqlReader.GetString(sqlReader.GetOrdinal("Request_SysNo"))
        objRequestItem.Request_RefNo = sqlReader.GetString(sqlReader.GetOrdinal("Request_RefNo"))

        If (sqlReader.GetValue(sqlReader.GetOrdinal("Effective_Date")).Equals(DBNull.Value)) Then
          objRequestItem.Effective_Date = ""
        Else
          objRequestItem.Effective_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
        End If
        objRequestItem.Item_Code = sqlReader.GetString(sqlReader.GetOrdinal("Item_Code"))
        If (sqlReader.GetValue(sqlReader.GetOrdinal("Description")).Equals(DBNull.Value)) Then
          objRequestItem.Item_Desc = ""
        Else
          objRequestItem.Item_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Description"))
        End If
        If (sqlReader.GetValue(sqlReader.GetOrdinal("Quantity")).Equals(DBNull.Value)) Then
          objRequestItem.Quantity = ""
        Else
          objRequestItem.Quantity = sqlReader.GetInt32(sqlReader.GetOrdinal("Quantity"))
        End If
        objRequestItem.ItemForm_Code = sqlReader.GetString(sqlReader.GetOrdinal("ItemForm_Code"))
        objRequestItem.ItemProvider_Code = sqlReader.GetString(sqlReader.GetOrdinal("ItemProvider_Code"))
        If (sqlReader.GetValue(sqlReader.GetOrdinal("ItemProvider_Desc")).Equals(DBNull.Value)) Then
          objRequestItem.ItemProvider_Desc = ""
        Else
          objRequestItem.ItemProvider_Desc = sqlReader.GetString(sqlReader.GetOrdinal("ItemProvider_Desc"))
        End If
        lstRequestItem.Add(objRequestItem)
      End While
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingRequestItemDetails"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return lstRequestItem

  End Function


  Public Shared Function GetRequestItemDetailsByItemCategory(ByVal rStrCompanyCode As String, ByVal rStrEmployeeID As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of RequestItem)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a Request                                           ---
    '-----------------------------------------------------------------------------------------

    Dim lstRequestItem As List(Of RequestItem) = New List(Of RequestItem)
    Dim objRequestItem As RequestItem = Nothing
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
      strSQL = strSQL & " SELECT Company_Code, '' Request_SysNo, Item_Code, 1 Quantity,@RequestItemRevokeAction RequestItemAction_Code,@requestitemdetail_statusactive RequestItemDetail_Status, '' Remark"
      strSQL = strSQL & " FROM	( "
      strSQL = strSQL & " 			SELECT	ROW_NUMBER ()OVER (PARTITION BY a.Item_Code,b.Emp_ID ORDER BY b.LastUpdated_Date  DESC) ItemNo, "
      strSQL = strSQL & " 					a.*"
      strSQL = strSQL & " 			FROM	Request_Item_Detail a "
      strSQL = strSQL & "  					INNER JOIN Request_Item_Head b on a.Company_Code = b.Company_Code and a.Request_SysNo = b.Request_SysNo "
      strSQL = strSQL & "  					LEFT JOIN Item_Head c on c.Company_Code = a.Company_Code and c.Code = a.Item_Code "
      strSQL = strSQL & "  			WHERE	a.Company_Code = @company_code"
      strSQL = strSQL & " 					and (c.ItemCategory_Code  LIKE @ItemCategorySharedFolder or c.ItemCategory_Code LIKE @ItemCategoryBusinessApp)"
      strSQL = strSQL & "          	AND b.Emp_ID = @employee_id  "
      strSQL = strSQL & "  					AND (b.Status = @request_activestatus or b.Status = @request_fulfilledstatus )    "
      strSQL = strSQL & "  					AND (a.RequestItemDetail_Status = @requestitemdetail_statusactive )    "
      strSQL = strSQL & "  		) a   "
      strSQL = strSQL & " WHERE a.ItemNo = 1"
      strSQL = strSQL & " 			and a.RequestItemAction_Code=@RequestItemRequestAction"

      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rStrCompanyCode
      sqlCmd.Parameters.Add("@requestitemdetail_statusfulfilled", SqlDbType.VarChar).Value = GeneralManager.GetRequestItemDetailStatusFulfilled
      sqlCmd.Parameters.Add("@requestitemdetail_statusactive", SqlDbType.VarChar).Value = GeneralManager.GetRequestItemDetailStatusActive
      sqlCmd.Parameters.Add("@request_fulfilledstatus", SqlDbType.VarChar).Value = GeneralManager.GetRequestItemStatusFulfilled
      sqlCmd.Parameters.Add("@request_activestatus", SqlDbType.VarChar).Value = GeneralManager.GetRequestItemStatusActive
      sqlCmd.Parameters.Add("@ItemCategoryBusinessApp", SqlDbType.VarChar).Value = GeneralManager.GetItemCategoryBusinessApp + "%"
      sqlCmd.Parameters.Add("@ItemCategorySharedFolder", SqlDbType.VarChar).Value = GeneralManager.GetItemCategoryShareFolder
      sqlCmd.Parameters.Add("@RequestItemRequestAction", SqlDbType.VarChar).Value = GeneralManager.GetRequestItemActionRequest
      sqlCmd.Parameters.Add("@RequestItemRevokeAction", SqlDbType.VarChar).Value = GeneralManager.GetRequestItemActionRevoke
      sqlCmd.Parameters.Add("@employee_id", SqlDbType.VarChar).Value = rStrEmployeeID

      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objRequestItem = New RequestItem()
        objRequestItem.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
        objRequestItem.Request_SysNo = sqlReader.GetString(sqlReader.GetOrdinal("Request_SysNo"))
        objRequestItem.Item_Code = sqlReader.GetString(sqlReader.GetOrdinal("Item_Code"))
        'objRequestItem.Item_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Description"))
        ' objRequestItem.Selected = CType(sqlReader.GetInt32(sqlReader.GetOrdinal("Selected")), Boolean)
         objRequestItem.Quantity = sqlReader.GetInt32(sqlReader.GetOrdinal("Quantity"))

          objRequestItem.RequestItemAction_Code = sqlReader.GetString(sqlReader.GetOrdinal("RequestItemAction_Code"))
          objRequestItem.RequestItemDetail_Status = sqlReader.GetString(sqlReader.GetOrdinal("RequestItemDetail_Status"))
          If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Remark")).Equals(DBNull.Value)) Then
            objRequestItem.Remark = sqlReader.GetString(sqlReader.GetOrdinal("Remark"))
          End If
         
          lstRequestItem.Add(objRequestItem)
      End While
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingRequestItemDetails"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return lstRequestItem

  End Function

  Public Shared Function GetRequestItemDetailsForHandover(ByVal rStrCompanyCode As String, ByVal rStrRequestSysNo As String, _
                                                          ByVal rStrItemProvider As String, ByVal rStrItemDetailStatus As String, _
                                                          ByRef rObjMessage As MessageObject) As List(Of HandoverItem)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Request Item Details for Handover                          ---
    '-----------------------------------------------------------------------------------------

    Dim lstHandoverItems As List(Of HandoverItem) = New List(Of HandoverItem)
    Dim objHandoverItem As HandoverItem = Nothing
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim strSQL As String = ""
    Dim intSequence As Integer = 0

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Select	a.Item_Code, b.Description As Item_Description, '' As Item_Remark , a.Quantity, '' As ItemDetail_Status, '' As Status_Date, '' As Status_Remark "
      strSQL = strSQL & "From Request_Item_Detail As a "
      strSQL = strSQL & "       Left Join Item_Head As b				On a.Company_Code = b.Company_Code And a.Item_Code = b.Code "
      strSQL = strSQL & "       Left Join Master_ItemCategory As c	On a.Company_Code = c.Company_Code and b.ItemCategory_Code = c.Code "
      strSQL = strSQL & "Where  (a.Company_Code               = @company_code) "
      strSQL = strSQL & "And		(a.Request_SysNo		          = @request_sysno) "
      strSQL = strSQL & "And		(c.ItemProvider_Code          = @itemprovider_code) "
      strSQL = strSQL & "And		(c.ItemForm_Code              = @itemform_code) "
      strSQL = strSQL & "And		(a.RequestItemDetail_Status		Like @itemdetail_status) "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rStrCompanyCode
      sqlCmd.Parameters.Add("@request_sysno", SqlDbType.VarChar).Value = rStrRequestSysNo
      sqlCmd.Parameters.Add("@itemprovider_code", SqlDbType.VarChar).Value = rStrItemProvider
      sqlCmd.Parameters.Add("@itemform_code", SqlDbType.VarChar).Value = GeneralManager.GetItemFormPhysical
      sqlCmd.Parameters.Add("@itemdetail_status", SqlDbType.VarChar).Value = rStrItemDetailStatus

      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objHandoverItem = New HandoverItem()
        intSequence = intSequence + 1
        objHandoverItem.Sequence = intSequence
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Item_Code")).Equals(DBNull.Value)) Then
          objHandoverItem.Item_Code = sqlReader.GetString(sqlReader.GetOrdinal("Item_Code"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Item_Description")).Equals(DBNull.Value)) Then
          objHandoverItem.Item_Description = sqlReader.GetString(sqlReader.GetOrdinal("Item_Description"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Item_Remark")).Equals(DBNull.Value)) Then
          objHandoverItem.Item_Remark = sqlReader.GetString(sqlReader.GetOrdinal("Item_Remark"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Quantity")).Equals(DBNull.Value)) Then
          objHandoverItem.Quantity = sqlReader.GetInt32(sqlReader.GetOrdinal("Quantity"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ItemDetail_Status")).Equals(DBNull.Value)) Then
          objHandoverItem.ItemDetail_Status = sqlReader.GetString(sqlReader.GetOrdinal("ItemDetail_Status"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Status_Date")).Equals(DBNull.Value)) Then
          objHandoverItem.Status_Date = sqlReader.GetString(sqlReader.GetOrdinal("Status_Date"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Status_Remark")).Equals(DBNull.Value)) Then
          objHandoverItem.Status_Remark = sqlReader.GetString(sqlReader.GetOrdinal("Status_Remark"))
        End If
        lstHandoverItems.Add(objHandoverItem)
      End While
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingRequestItemDetailsForHandover"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return lstHandoverItems

  End Function

  Public Shared Function GetTotalRequestItemDetailsForHandover(ByVal rStrCompanyCode As String, ByVal rStrRequestSysNo As String, _
                                                               ByVal rStrItemProvider As String, ByRef rObjMessage As MessageObject) As Integer

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Request Item Details                                       ---
    '-----------------------------------------------------------------------------------------

    Dim intTotal As Integer = 0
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
      strSQL = strSQL & "Select	Count(*) "
      strSQL = strSQL & "From Request_Item_Detail As a "
      strSQL = strSQL & "       Left Join Item_Head As b				On a.Company_Code = b.Company_Code And a.Item_Code = b.Code "
      strSQL = strSQL & "       Left Join Master_ItemCategory As c	On a.Company_Code = c.Company_Code and b.ItemCategory_Code = c.Code "
      strSQL = strSQL & "Where  (a.Company_Code               = @company_code) "
      strSQL = strSQL & "And		(a.Request_SysNo		          = @request_sysno) "
      strSQL = strSQL & "And		(c.ItemProvider_Code          = @itemprovider_code) "
      strSQL = strSQL & "And		(c.ItemForm_Code              = @itemform_code) "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rStrCompanyCode
      sqlCmd.Parameters.Add("@request_sysno", SqlDbType.VarChar).Value = rStrRequestSysNo
      sqlCmd.Parameters.Add("@itemprovider_code", SqlDbType.VarChar).Value = rStrItemProvider
      sqlCmd.Parameters.Add("@itemform_code", SqlDbType.VarChar).Value = GeneralManager.GetItemFormPhysical

      intTotal = sqlCmd.ExecuteScalar

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingTotalRequestItemDetails"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return intTotal

  End Function

  Public Shared Sub InsertUpdateRequestItemDetail(ByVal rObjRequestItem As RequestItem, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section inserts request                                   ---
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


      If rObjRequestItem.Action = "INSERT" Then

        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "Insert Into Request_Item_Detail ( "
        strSQL = strSQL & "  Company_Code, "
        strSQL = strSQL & "  Request_SysNo, "
        strSQL = strSQL & "  Item_Code, "
        strSQL = strSQL & "  Quantity, "
        strSQL = strSQL & "  RequestItemAction_Code, "
        strSQL = strSQL & "  RequestItemDetail_Status, "
        strSQL = strSQL & "  Remark "
        strSQL = strSQL & ") "
        strSQL = strSQL & "Values ( "
        strSQL = strSQL & "  @company_code, "
        strSQL = strSQL & "  @request_sysno, "
        strSQL = strSQL & "  @item_code, "
        strSQL = strSQL & "  @quantity, "
        strSQL = strSQL & "  @requestitemaction_code, "
        strSQL = strSQL & "  @requestitemdetail_status, "
        strSQL = strSQL & "  @remark "
        strSQL = strSQL & ") "

      Else
        strSQL = ""
        strSQL = strSQL & "Update Request_Item_Detail  "
        strSQL = strSQL & "Set    Quantity                  = @quantity, "
        strSQL = strSQL & "       RequestItemAction_Code    = @requestitemaction_code, "
        strSQL = strSQL & "       RequestItemDetail_Status  = @requestitemdetail_status, "
        strSQL = strSQL & "       Remark                    = @remark "
        strSQL = strSQL & "Where  Company_Code              = @company_code and "
        strSQL = strSQL & "       Request_SysNo             = @request_sysno and "
        strSQL = strSQL & "       Item_Code                 = @item_code "
      End If

      sqlCmd.CommandText = strSQL

      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rObjRequestItem.Company_Code
      sqlCmd.Parameters.Add("@request_sysno", SqlDbType.VarChar).Value = rObjRequestItem.Request_SysNo
      sqlCmd.Parameters.Add("@item_code", SqlDbType.VarChar).Value = rObjRequestItem.Item_Code
      sqlCmd.Parameters.AddWithValue("@quantity", rObjRequestItem.Quantity)
      sqlCmd.Parameters.AddWithValue("@requestitemaction_code", rObjRequestItem.RequestItemAction_Code)
      sqlCmd.Parameters.AddWithValue("@requestitemdetail_status", rObjRequestItem.RequestItemDetail_Status)
      sqlCmd.Parameters.AddWithValue("@remark", rObjRequestItem.Remark)

      sqlCmd.ExecuteNonQuery()
      trnSQL.Commit()

    Catch ex As SqlException
      trnSQL.Rollback()

      If (ex.Number = 2627 Or ex.Number = 2601) Then
        rObjMessage.MsgCode = "DuplicationRecordRequestItemDetail"
        rObjMessage.MsgType = "W"
      Else
        rObjMessage.MsgCode = "InsertingUpdatingRequestItemDetail"
        rObjMessage.MsgType = "E"
      End If
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      trnSQL.Dispose()
      conSQL.Close()
      conSQL.Dispose()

    End Try
    rObjMessage.ReturnKey = rObjRequestItem.Item_Code
  End Sub

  Public Shared Sub UpdateRequestItemDetailStatus(ByVal rObjRequestItem As RequestItem, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section update status of request item detail                             ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()

    Try
      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Update Request_Item_Detail  "
      strSQL = strSQL & "Set    RequestItemDetail_Status  = @status, "
      strSQL = strSQL & "Where  Company_Code              = @company_code "
      strSQL = strSQL & "And    Request_SysNo             = @request_sysno "
      strSQL = strSQL & "And    Item_Code                 = @item_code "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rObjRequestItem.Company_Code
      sqlCmd.Parameters.Add("@request_sysno", SqlDbType.VarChar).Value = rObjRequestItem.Request_SysNo
      sqlCmd.Parameters.AddWithValue("@status", rObjRequestItem.Status)
      sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjRequestItem.LastUpdated_By)

      sqlCmd.ExecuteNonQuery()

    Catch ex As SqlException
      rObjMessage.MsgCode = "InsertingUpdatingRequestItemDetail"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

  End Sub

  Public Shared Sub DeleteRequestItemDetails(ByVal rStrCompanyCode As String, ByVal rStrRequestSysNo As String, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section deletes request item details.                                             ---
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

      '------------------------------------------------------------------------------------------------
      '--- Delete from temporary table
      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Delete FROM Request_Item_Detail "
      strSQL = strSQL & "Where  Company_Code      = @company_code and "
      strSQL = strSQL & "       Request_SysNo     = @request_sysno "
      '------------------------------------------------------------------------------------------------
      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@request_sysno", rStrRequestSysNo)
      sqlCmd.ExecuteNonQuery()

      trnSQL.Commit()
    Catch ex As SqlException
      trnSQL.Rollback()
      rObjMessage.MsgCode = "DeletingRequestItemDetails"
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

#Region "Public Functions (Request Item Remark)"

  Public Shared Function GetRequestItemRemark(ByVal rStrCompanyCode As String, ByVal rStrRequestSysNo As String, ByVal rStrProviderCode As String, ByRef rObjMessage As MessageObject) As RequestItem

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a Request                                           ---
    '-----------------------------------------------------------------------------------------

    Dim objRequestItem As RequestItem = Nothing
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
      strSQL = strSQL & "From   Request_Item_Remark "
      strSQL = strSQL & "Where  (Company_Code   = @company_code) and "
      strSQL = strSQL & "       (Request_SysNo  = @request_sysno) and "
      strSQL = strSQL & "       (Provider_Code  = @provider_code) "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rStrCompanyCode
      sqlCmd.Parameters.Add("@request_sysno", SqlDbType.VarChar).Value = rStrRequestSysNo
      sqlCmd.Parameters.Add("@provider_code", SqlDbType.VarChar).Value = rStrProviderCode

      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objRequestItem = New RequestItem()
        objRequestItem.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
        objRequestItem.Request_SysNo = sqlReader.GetString(sqlReader.GetOrdinal("Request_SysNo"))
        objRequestItem.Provider_Code = sqlReader.GetString(sqlReader.GetOrdinal("Provider_Code"))
        objRequestItem.Remark = sqlReader.GetString(sqlReader.GetOrdinal("Remark"))
      End While
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingRequestItemRemark"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return objRequestItem

  End Function

  Public Shared Function GetRequestItemRemarks(ByVal rStrCompanyCode As String, ByVal rStrRequestSysNo As String, ByRef rObjMessage As MessageObject) As List(Of RequestItem)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a Request                                           ---
    '-----------------------------------------------------------------------------------------

    Dim lstRequestItem As List(Of RequestItem) = New List(Of RequestItem)
    Dim objRequestItem As RequestItem = Nothing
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
      strSQL = strSQL & "From   Request_Item_Detail "
      strSQL = strSQL & "Where  (Company_Code   = @company_code) and "
      strSQL = strSQL & "       (Request_SysNo  = @request_sysno) "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rStrCompanyCode
      sqlCmd.Parameters.Add("@request_sysno", SqlDbType.VarChar).Value = rStrRequestSysNo

      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objRequestItem = New RequestItem()
        objRequestItem.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
        objRequestItem.Request_SysNo = sqlReader.GetString(sqlReader.GetOrdinal("Request_SysNo"))
        objRequestItem.Provider_Code = sqlReader.GetString(sqlReader.GetOrdinal("Provider_Code"))
        objRequestItem.Remark = sqlReader.GetString(sqlReader.GetOrdinal("Remark"))

        lstRequestItem.Add(objRequestItem)
      End While
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingRequestItemRemarks"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return lstRequestItem

  End Function

  Public Shared Sub InsertUpdateRequestItemRemark(ByVal rObjRequestItem As RequestItem, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section inserts request                                   ---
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


      If rObjRequestItem.Action = "INSERT" Then

        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "Insert Into Request_Item_Remark ( "
        strSQL = strSQL & "  Company_Code, "
        strSQL = strSQL & "  Request_SysNo, "
        strSQL = strSQL & "  Provider_Code, "
        strSQL = strSQL & "  Remark, "
        strSQL = strSQL & "  Reviewed_Status, "
        strSQL = strSQL & "  Reviewed_Comment, "
        strSQL = strSQL & "  Reviewed_By, "
        strSQL = strSQL & "  Reviewed_Date "
        strSQL = strSQL & ") "
        strSQL = strSQL & "Values ( "
        strSQL = strSQL & "  @company_code, "
        strSQL = strSQL & "  @request_sysno, "
        strSQL = strSQL & "  @provider_code, "
        strSQL = strSQL & "  @remark, "
        strSQL = strSQL & "  @Reviewed_Status, "
        strSQL = strSQL & "  @Reviewed_Comment, "
        strSQL = strSQL & "  @Reviewed_By, "
        strSQL = strSQL & "  @Reviewed_Date "
        strSQL = strSQL & ") "

      Else
        strSQL = ""
        strSQL = strSQL & "Update Request_Item_Remark  "
        strSQL = strSQL & "Set    Remark                    = @remark, "
        strSQL = strSQL & "       Reviewed_Status           = @Reviewed_Status,"
        strSQL = strSQL & "       Reviewed_Comment          = @Reviewed_Comment, "
        strSQL = strSQL & "       Reviewed_By               = @Reviewed_By,"
        strSQL = strSQL & "       Reviewed_Date             = @Reviewed_Date "
        strSQL = strSQL & "Where  Company_Code              = @company_code and "
        strSQL = strSQL & "       Request_SysNo             = @request_sysno and "
        strSQL = strSQL & "       Provider_Code             = @provider_code "
      End If

      sqlCmd.CommandText = strSQL

      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rObjRequestItem.Company_Code
      sqlCmd.Parameters.Add("@request_sysno", SqlDbType.VarChar).Value = rObjRequestItem.Request_SysNo
      sqlCmd.Parameters.Add("@provider_code", SqlDbType.VarChar).Value = rObjRequestItem.Provider_Code

      sqlCmd.Parameters.AddWithValue("@remark", IIf(rObjRequestItem.Remark = "", DBNull.Value, rObjRequestItem.Remark))
      sqlCmd.Parameters.AddWithValue("@Reviewed_Status", IIf(rObjRequestItem.Provider_Review_Status = "", DBNull.Value, rObjRequestItem.Provider_Review_Status))
      sqlCmd.Parameters.AddWithValue("@Reviewed_Comment", IIf(rObjRequestItem.Provider_Comment = "", DBNull.Value, rObjRequestItem.Provider_Comment))
      sqlCmd.Parameters.AddWithValue("@Reviewed_By", IIf(rObjRequestItem.Provider_Review_By = "", DBNull.Value, rObjRequestItem.Provider_Review_By))
      sqlCmd.Parameters.AddWithValue("@Reviewed_Date", IIf(rObjRequestItem.Provider_Review_Date = "", DBNull.Value, rObjRequestItem.Provider_Review_Date))

      sqlCmd.ExecuteNonQuery()
      trnSQL.Commit()

    Catch ex As SqlException
      trnSQL.Rollback()
      If (ex.Number = 2627 Or ex.Number = 2601) Then
        rObjMessage.MsgCode = "DuplicationRecordRequestItemRemark"
        rObjMessage.MsgType = "W"
      Else
        rObjMessage.MsgCode = "DuplicationRecordRequestItemRemark"
        rObjMessage.MsgType = "E"
      End If
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      trnSQL.Dispose()
      conSQL.Close()
      conSQL.Dispose()
    End Try
    rObjMessage.ReturnKey = rObjRequestItem.Provider_Code
  End Sub


  Public Shared Sub DeleteRequestItemRemarks(ByVal rStrCompanyCode As String, ByVal rStrRequestSysNo As String, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section deletes request item details.                                             ---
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

      '------------------------------------------------------------------------------------------------
      '--- Delete from temporary table
      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Delete FROM Request_Item_Remark "
      strSQL = strSQL & "Where  Company_Code      = @company_code and "
      strSQL = strSQL & "       Request_SysNo     = @request_sysno "
      '------------------------------------------------------------------------------------------------
      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@request_sysno", rStrRequestSysNo)
      sqlCmd.ExecuteNonQuery()

      trnSQL.Commit()
    Catch ex As SqlException
      trnSQL.Rollback()
      rObjMessage.MsgCode = "DeletingRequestItemDetails"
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
