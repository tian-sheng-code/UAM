Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic

Public Class ApprovalDB

#Region "Private Functions"

  Private Shared Function GetApprovalTableSortBy(ByVal rStrSort As String) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section sets sorting setting for Approval List.                             ---
    '-----------------------------------------------------------------------------------------

    Select Case LCase(rStrSort)
      Case "system_description"
        Return "b.System_Description"
      Case "system_description desc"
        Return "b.System_Description DESC"
      Case "system_companyname"
        Return "b.System_CompanyName"
      Case "system_companyname desc"
        Return "b.System_CompanyName DESC"
      Case "system_owner"
        Return "b.System_Owner"
      Case "system_owner desc"
        Return "b.System_Owner DESC"
      Case "user_name"
        Return "a.User_Name"
      Case "user_name desc"
        Return "a.User_Name DESC"
      Case "request_type_desc"
        Return "a.Request_Type"
      Case "request_type_desc desc"
        Return "a.Request_Type DESC"
      Case Else
        Return "b.System_Description"
    End Select

  End Function

  Private Shared Function GetApprovalsSummaryTableSortBy(ByVal rStrSort As String) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section sets sorting setting for Approval List.                             ---
    '-----------------------------------------------------------------------------------------

    Select Case LCase(rStrSort)
      Case "system_description"
        Return "a.System_Description"
      Case "system_description desc"
        Return "a.System_Description DESC"
      Case "system_companyname"
        Return "a.System_CompanyName"
      Case "system_companyname desc"
        Return "a.System_CompanyName DESC"
      Case "system_owner"
        Return "a.System_Owner"
      Case "system_owner desc"
        Return "a.System_Owner DESC"
      Case "notsent_count"
        Return "NotSent"
      Case "notsent_count desc"
        Return "NotSent DESC"
      Case "pending_count"
        Return "Pending"
      Case "pending_count desc"
        Return "Pending DESC"
      Case "rejected_count"
        Return "Rejected"
      Case "rejected_count desc"
        Return "Rejected DESC"
      Case "approvalcondition_desc"
        Return "c.Description"
      Case "approvalcondition_desc desc"
        Return "c.Description DESC"
      Case "approver1_byname"
        Return "d.User_Name"
      Case "approver1_byname desc"
        Return "d.User_Name DESC"
      Case "approver2_byname"
        Return "e.User_Name"
      Case "approver2_byname desc"
        Return "e.User_Name DESC"
      Case Else
        Return "a.System_Description"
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

#Region "Public Functions (Approval)"

  Public Shared Function GetApprovals(ByVal rStrCompanyCode As String, ByVal rStrSystemDesc As String, ByVal rStrSystemCompanyName As String, ByVal rStrUserID As String, ByVal rStrUserName As String, ByVal rStrRequestType As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of Approval) 'ok

    '-----------------------------------------------------------------------------------------
    '---  1. This section bind users records.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim objApproval As Approval
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim lstApproval As List(Of Approval) = New List(Of Approval)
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
      strSQL = strSQL & "select DISTINCT a.Unikey, a.Company_Code, a.User_ID, a.User_Name, a.System_Code, b.System_Description , b.System_CompanyName, b.System_Owner, a.Request_Type, c.Description as Request_Type_Desc, a.Status, d.Description as Status_Desc, "
      strSQL = strSQL & "       a.HODApprover_By, p.User_Name as HODApprover_ByName, a.HODApprover_Date, a.HODApprover_Remark, "
      strSQL = strSQL & "       a.Approver1_By, e.User_Name as Approver1_ByName, a.Approver1_Date, a.Approver1_Remark, a.Approver2_By, f.User_Name as Approver2_ByName, a.Approver2_Date, a.Approver2_Remark, b.Navigate_URL, "
      strSQL = strSQL & "       q.HOD_ID as HODApprover, r.Delegatee_ID as HODDelegatee, "
      strSQL = strSQL & "       b.Approver1_By as Approver1, b.Approver2_By as Approver2, g.Delegatee_ID as Delegatee1, h.Delegatee_ID as Delegatee2, b.ApprovalCondition_Code, a.Request_SysNo "
      strSQL = strSQL & "From   Approval_Head a  "
      strSQL = strSQL & "         Inner Join Master_System b ON a.Company_Code = b.Company_Code AND a.System_Code = b.System_Code "
      strSQL = strSQL & "         Left Join SYS_RequestType c ON a.Company_Code = c.Company_Code AND a.Request_Type = c.Code "
      strSQL = strSQL & "         Left Join SYS_ApprovalStatus d ON d.Company_Code = a.Company_Code and d.Code = a.Status  "
      strSQL = strSQL & "         Left Join User_Head e ON e.Company_Code = a.Company_Code AND e.User_ID = a.Approver1_By "
      strSQL = strSQL & "         Left Join User_Head f ON f.Company_Code = a.Company_Code AND f.User_ID = a.Approver2_By "
      strSQL = strSQL & "         Left Join User_Head p on p.Company_Code = a.Company_Code and p.User_ID = a.HODApprover_By "
      strSQL = strSQL & "         Left Join Approval_Delegation g ON g.Company_Code = b.Company_Code and g.Approver_ID = b.Approver1_By and g.Delegatee_ID = @current_user_id and convert(varchar, GETDATE(), 112) between convert( varchar, g.Delegate_Period_From , 112) and convert( varchar,g.Delegate_Period_To, 112)"
      strSQL = strSQL & "         Left Join Approval_Delegation h ON h.Company_Code = b.Company_Code and h.Approver_ID = b.Approver2_By and h.Delegatee_ID = @current_user_id and convert(varchar, GETDATE(), 112) between convert( varchar, h.Delegate_Period_From , 112) and convert( varchar,h.Delegate_Period_To, 112)"
      strSQL = strSQL & "         Left Join Employee_Head q on q.Company_Code = a.Company_Code and q.Emp_ID = a.User_ID "
      strSQL = strSQL & "         Left Join Approval_Delegation r ON r.Company_Code = q.Company_Code and r.Approver_ID = q.HOD_ID and r.Delegatee_ID = @current_user_id and convert(varchar, GETDATE(), 112) between convert( varchar, r.Delegate_Period_From , 112) and convert( varchar,r.Delegate_Period_To, 112) "
      strSQL = strSQL & "Where  (a.User_ID = @user_id or @user_id is null) and "
      strSQL = strSQL & "       (a.User_Name like @user_name or @user_name is null) and "
      strSQL = strSQL & "       (b.System_Description like @system_desc or @system_desc is null) and "
      strSQL = strSQL & "       (b.System_Owner like @system_company_name or @system_company_name is null) and "
      strSQL = strSQL & "       (a.Request_Type like @request_type or @request_type is null) and "
      strSQL = strSQL & "       (b.Approver1_By = @current_user_id or b.Approver2_By = @current_user_id  or q.HOD_ID = @current_user_id or g.Approver_ID is not null or h.Approver_ID is not null or r.Approver_ID is not null) and "
      strSQL = strSQL & "       (a.Status = @pending_status) and "
      strSQL = strSQL & "       a.Company_Code = @company_code "

      strSQL = strSQL & " UNION "


      strSQL = strSQL & " select DISTINCT 0 as Unikey, a.Company_Code, a.User_ID, a.User_Name, a.Request_SysNo as System_Code, b.Request_RefNo as System_Description , '' as System_CompanyName, '-' as System_Owner, a.Request_Type, c.Description as Request_Type_Desc, a.Status, d.Description as Status_Desc, "
      strSQL = strSQL & "       a.HODApprover_By, p.User_Name as HODApprover_ByName, a.HODApprover_Date, a.HODApprover_Remark, "
      strSQL = strSQL & "       a.Approver1_By, e.User_Name as Approver1_ByName, a.Approver1_Date, a.Approver1_Remark, a.Approver2_By, f.User_Name as Approver2_ByName, a.Approver2_Date, a.Approver2_Remark, '' as Navigate_URL, "
      strSQL = strSQL & "       q.HOD_ID as HODApprover, r.Delegatee_ID as HODDelegatee, "
      strSQL = strSQL & "       i.User_ID as Approver1, '' as Approver2, g.Delegatee_ID as Delegatee1, '' as Delegatee2, '" & GeneralManager.GetConditionTwoLevelAnd & "' as ApprovalCondition_Code, a.Request_SysNo "
      strSQL = strSQL & "From   Approval_Head a  "
      strSQL = strSQL & "         Inner Join Request_Item_Head b ON a.Company_Code = b.Company_Code AND a.Request_SysNo = b.Request_SysNo "
      'strSQL = strSQL & "         Left Join Request_Item_Detail m ON m.Company_Code = b.Company_Code and m.Request_SysNO = b.Request_SysNo"
      strSQL = strSQL & "         Left Join Item_Head n on n.Company_Code = a.Company_Code and n.Code = a.System_Code "
      strSQL = strSQL & "         Left Join ItemApprovalMgt_Detail i on i.Company_Code = b.Company_Code AND i.ItemApprovalMgt_Code = n.ItemApprovalMgt_Code "
      strSQL = strSQL & "         Left Join SYS_RequestType c ON a.Company_Code = c.Company_Code AND a.Request_Type = c.Code "
      strSQL = strSQL & "         Left Join SYS_ApprovalStatus d ON d.Company_Code = a.Company_Code and d.Code = a.Status  "
      strSQL = strSQL & "         Left Join User_Head e ON e.Company_Code = a.Company_Code AND e.User_ID = a.Approver1_By "
      strSQL = strSQL & "         Left Join User_Head f ON f.Company_Code = a.Company_Code AND f.User_ID = a.Approver2_By "
      strSQL = strSQL & "         Left Join User_Head p on p.Company_Code = a.Company_Code and p.User_ID = a.HODApprover_By "
      strSQL = strSQL & "         Left Join Approval_Delegation g ON g.Company_Code = b.Company_Code AND g.Approver_ID = i.User_ID and g.Delegatee_ID = @current_user_id and convert(varchar, GETDATE(), 112) between convert( varchar, g.Delegate_Period_From , 112) and convert( varchar,g.Delegate_Period_To, 112) "
      strSQL = strSQL & "         Left Join Master_ItemCategory k ON k.Company_Code = b.Company_Code AND n.ItemCategory_Code = k.Code "
      strSQL = strSQL & "         Left Join SYS_ItemProvider l ON l.Company_Code = k.Company_Code AND l.Code = k.ItemProvider_Code "
      strSQL = strSQL & "         Left Join Employee_Head q on q.Company_Code = a.Company_Code and q.Emp_ID = a.User_ID "
      strSQL = strSQL & "         Left Join Approval_Delegation r ON r.Company_Code = q.Company_Code and r.Approver_ID = q.HOD_ID and r.Delegatee_ID = @current_user_id and convert(varchar, GETDATE(), 112) between convert( varchar, r.Delegate_Period_From , 112) and convert( varchar,r.Delegate_Period_To, 112) "
      strSQL = strSQL & "Where  (a.User_ID = @user_id or @user_id is null) and "
      strSQL = strSQL & "       (a.User_Name like @user_name or @user_name is null) and "
      strSQL = strSQL & "       (b.Request_RefNo like @system_desc or @system_desc is null) and "
      strSQL = strSQL & "       (a.Request_Type like @request_type or @request_type is null) and "
      strSQL = strSQL & "       (i.User_ID = @current_user_id or q.HOD_ID = @current_user_id or g.Approver_ID is not null or r.Approver_ID is not null) and "
      strSQL = strSQL & "       (a.Status = @pending_status) and "
      strSQL = strSQL & "       a.Company_Code = @company_code "

      strSQL = strSQL & "Order  By " & ApprovalDB.GetApprovalTableSortBy(rStrSort) & " "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@current_user_id", GeneralManager.GetCurrentUserID)
      sqlCmd.Parameters.AddWithValue("@pending_status", GeneralManager.GetApprovalStatusPending)
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@user_id", IIf(rStrUserID = "", DBNull.Value, rStrUserID))
      sqlCmd.Parameters.AddWithValue("@user_name", IIf(rStrUserName = "", DBNull.Value, "%" & rStrUserName & "%"))
      sqlCmd.Parameters.AddWithValue("@system_desc", IIf(rStrSystemDesc = "", DBNull.Value, "%" & rStrSystemDesc & "%"))
      sqlCmd.Parameters.AddWithValue("@system_company_name", IIf(rStrSystemCompanyName = "", DBNull.Value, "%" & rStrSystemCompanyName & "%"))
      sqlCmd.Parameters.AddWithValue("@request_type", IIf(rStrRequestType = "", DBNull.Value, "%" & rStrRequestType & "%"))
      sqlReader = sqlCmd.ExecuteReader()

      While sqlReader.Read()
        objApproval = New Approval()

        objApproval.Unikey = sqlReader.GetInt64(sqlReader.GetOrdinal("Unikey"))
        objApproval.Company_Code = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("Company_Code")))
        objApproval.System_Code = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("System_Code")))
        objApproval.User_ID = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("User_ID")))
        objApproval.User_Name = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("User_Name")))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("System_Description")).Equals(DBNull.Value)) Then
          objApproval.System_Description = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("System_Description")))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("System_CompanyName")).Equals(DBNull.Value)) Then
          objApproval.System_CompanyName = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("System_CompanyName")))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("System_Owner")).Equals(DBNull.Value)) Then
          objApproval.System_Owner = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("System_Owner")))
        End If
        objApproval.Request_Type = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("Request_Type")))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Request_Type_Desc")).Equals(DBNull.Value)) Then
          objApproval.Request_Type_Desc = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("Request_Type_Desc")))
        End If
        objApproval.Status = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("Status")))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Status_Desc")).Equals(DBNull.Value)) Then
          objApproval.Status_Desc = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("Status_Desc")))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver1_By")).Equals(DBNull.Value)) Then
          objApproval.Approver1_By = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("Approver1_By")))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver1_ByName")).Equals(DBNull.Value)) Then
          objApproval.Approver1_ByName = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("Approver1_ByName")))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver1_Date")).Equals(DBNull.Value)) Then
          objApproval.Approver1_Date = HttpUtility.HtmlEncode(Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Approver1_Date")), GeneralManager.GetDateTimeReadOnlyFormatConfig))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver1_Remark")).Equals(DBNull.Value)) Then
          objApproval.Approver1_Remark = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("Approver1_Remark")))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver2_By")).Equals(DBNull.Value)) Then
          objApproval.Approver2_By = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("Approver2_By")))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver2_ByName")).Equals(DBNull.Value)) Then
          objApproval.Approver2_ByName = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("Approver2_ByName")))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver2_Date")).Equals(DBNull.Value)) Then
          objApproval.Approver2_Date = HttpUtility.HtmlEncode(Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Approver2_Date")), GeneralManager.GetDateTimeReadOnlyFormatConfig))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver2_Remark")).Equals(DBNull.Value)) Then
          objApproval.Approver2_Remark = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("Approver2_Remark")))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("HODApprover_By")).Equals(DBNull.Value)) Then
          objApproval.HODApprover_By = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("HODApprover_By")))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("HODApprover_ByName")).Equals(DBNull.Value)) Then
          objApproval.HODApprover_ByName = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("HODApprover_ByName")))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("HODApprover_Date")).Equals(DBNull.Value)) Then
          objApproval.HODApprover_Date = HttpUtility.HtmlEncode(Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("HODApprover_Date")), GeneralManager.GetDateTimeReadOnlyFormatConfig))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("HODApprover_Remark")).Equals(DBNull.Value)) Then
          objApproval.HODApprover_Remark = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("HODApprover_Remark")))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Navigate_URL")).Equals(DBNull.Value)) Then
          objApproval.Navigate_Url = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("Navigate_URL")))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("HODApprover")).Equals(DBNull.Value)) Then
          objApproval.HODApprover_ID = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("HODApprover")))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver1")).Equals(DBNull.Value)) Then
          objApproval.Approver1_ID = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("Approver1")))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver2")).Equals(DBNull.Value)) Then
          objApproval.Approver2_ID = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("Approver2")))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("HODDelegatee")).Equals(DBNull.Value)) Then
          objApproval.HODDelegatee_ID = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("HODDelegatee")))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Delegatee1")).Equals(DBNull.Value)) Then
          objApproval.Delegatee1_ID = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("Delegatee1")))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Delegatee2")).Equals(DBNull.Value)) Then
          objApproval.Delegatee2_ID = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("Delegatee2")))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ApprovalCondition_Code")).Equals(DBNull.Value)) Then
          objApproval.Approval_Condition_Code = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("ApprovalCondition_Code")))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Request_SysNo")).Equals(DBNull.Value)) Then
          objApproval.Request_ID = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("Request_SysNo")))
        End If
        If objApproval.HODApprover_ID = GeneralManager.GetCurrentUserID And objApproval.HODApprover_By <> "" And objApproval.Approver1_ID <> GeneralManager.GetCurrentUserID And objApproval.Approver2_ID <> GeneralManager.GetCurrentUserID Then Continue While
        If (objApproval.Approver1_ID = GeneralManager.GetCurrentUserID Or objApproval.Approver2_ID = GeneralManager.GetCurrentUserID) And objApproval.HODApprover_By = "" And objApproval.HODApprover_ID <> GeneralManager.GetCurrentUserID Then Continue While

        If objApproval.Approval_Condition_Code = GeneralManager.GetConditionTwoLevelAnd Then
          If (objApproval.Approver1_ID = GeneralManager.GetCurrentUserID And objApproval.Approver1_By = "") Or (objApproval.Approver2_ID = GeneralManager.GetCurrentUserID And objApproval.Approver2_By = "" And objApproval.Approver1_By <> "") Or (objApproval.Delegatee1_ID = GeneralManager.GetCurrentUserID And objApproval.Approver1_By = "") Or (objApproval.Delegatee2_ID = GeneralManager.GetCurrentUserID And objApproval.Approver2_By = "" And objApproval.Approver1_By <> "") Then
            lstApproval.Add(objApproval)
            Continue While
          End If

          If objApproval.Approver1_ID = GeneralManager.GetCurrentUserID And objApproval.Approver1_By <> "" Then Continue While
          If objApproval.Approver2_ID = GeneralManager.GetCurrentUserID And objApproval.Approver1_By = "" Then Continue While
          If objApproval.Delegatee1_ID = GeneralManager.GetCurrentUserID And objApproval.Approver1_By <> "" Then Continue While
          If objApproval.Delegatee2_ID = GeneralManager.GetCurrentUserID And objApproval.Approver1_By = "" Then Continue While

          If objApproval.HODApprover_ID <> GeneralManager.GetCurrentUserID And objApproval.Approver1_ID <> GeneralManager.GetCurrentUserID And objApproval.Approver2_ID <> GeneralManager.GetCurrentUserID And objApproval.HODDelegatee_ID <> GeneralManager.GetCurrentUserID And objApproval.Delegatee1_ID <> GeneralManager.GetCurrentUserID And objApproval.Delegatee2_ID <> GeneralManager.GetCurrentUserID Then Continue While

          
        End If

         lstApproval.Add(objApproval)


      End While
      sqlReader.Close()

      For i = lstApproval.Count - 1 To 0 Step -1
        If lstApproval.Item(i).Request_ID <> "" And lstApproval.Item(i).HODApprover_By <> "" And (lstApproval.Item(i).Approver1_ID = GeneralManager.GetCurrentUserID Or lstApproval.Item(i).Approver2_ID = GeneralManager.GetCurrentUserID Or lstApproval.Item(i).Delegatee1_ID = GeneralManager.GetCurrentUserID Or lstApproval.Item(i).Delegatee2_ID = GeneralManager.GetCurrentUserID) Then
          sqlCmd = New SqlCommand()
          sqlCmd.Connection = conSQL

          '------------------------------------------------------------------------------------------------
          strSQL = "        "
          strSQL = strSQL & "SELECT ( "
          strSQL = strSQL & "SELECT  ', ' + cast(b.Description as varchar(max) )  "
          strSQL = strSQL & "FROM    Approval_Head a "
          strSQL = strSQL & "          Inner Join Item_Head b on a.Company_Code = b.Company_Code and a.System_Code = b.Code "
          strSQL = strSQL & "WHERE   a.Request_SysNo = @request_sysno "
          strSQL = strSQL & "            and b.ItemApprovalMgt_Code in "
          strSQL = strSQL & "            (select ItemApprovalMgt_Code from ItemApprovalMgt_Detail where Company_Code = @company_code and User_ID = @current_user_id) "
          strSQL = strSQL & "         and a.Company_Code = @company_code "
          strSQL = strSQL & "FOR XML PATH ('') "
          strSQL = strSQL & ") as Item_Description"
          '------------------------------------------------------------------------------------------------

          sqlCmd.CommandText = strSQL
          sqlCmd.Parameters.Clear()
          sqlCmd.Parameters.AddWithValue("@current_user_id", GeneralManager.GetCurrentUserID)
          sqlCmd.Parameters.AddWithValue("@request_sysno", lstApproval.Item(i).Request_ID)
          sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
          sqlReader = sqlCmd.ExecuteReader()

          If sqlReader.Read() Then
            lstApproval.Item(i).System_Description = lstApproval.Item(i).System_Description & " (" & sqlReader.GetString(sqlReader.GetOrdinal("Item_Description")).Remove(0, 1).Trim & ")"
          End If
          sqlReader.Close()
        ElseIf lstApproval.Item(i).Request_ID <> "" And lstApproval.Item(i).HODApprover_By = "" Then
          If i - 1 >= 0 Then
            If lstApproval.Item(i).Request_ID = lstApproval.Item(i - 1).Request_ID Then
              lstApproval.RemoveAt(i)

            End If
          End If
        End If
      Next

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingApprovals"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return lstApproval

  End Function

  Public Shared Function GetApprovalsSummary(ByVal rStrCompanyCode As String, ByVal rStrSystemDesc As String, ByVal rStrSystemCompanyName As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of Approval) 'ok

    '-----------------------------------------------------------------------------------------
    '---  1. This section bind users records.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim objApproval As Approval
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim lstApproval As List(Of Approval) = New List(Of Approval)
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
      strSQL = strSQL & "Select a.System_Code, a.System_Description, a.System_Owner, a.System_CompanyName, a.Navigate_Url, a.ApprovalCondition_Code, c.Description as ApprovalCondition_Desc, a.Approver1_By, d.User_Name as Approver1_ByName, a.Approver2_By, e.User_Name as Approver2_ByName, "
      strSQL = strSQL & "       count(Case when b.Status = @notsent_status Then 1 else null End) as NotSent, "
      strSQL = strSQL & "       count(Case when b.Status = @pending_status Then 1 else null End) as Pending, "
      strSQL = strSQL & "       count(Case when b.Status = @rejected_status Then 1 else null End) as Rejected "
      strSQL = strSQL & "From   Master_System a "
      strSQL = strSQL & "         Left Join Approval_Head b on a.Company_Code = b.Company_Code and a.System_Code = b.System_Code "
      strSQL = strSQL & "         Left Join SYS_ApprovalCondition c on c.Company_Code = a.Company_Code and a.ApprovalCondition_Code = c.Code "
      strSQL = strSQL & "         Left Join User_Head d on d.Company_Code = a.Company_Code and d.User_ID = a.Approver1_By  "
      strSQL = strSQL & "         Left Join User_Head e on e.Company_Code = a.Company_Code and e.User_ID = a.Approver2_By "
      strSQL = strSQL & "Where  a.Company_Code = @company_code and "
      strSQL = strSQL & "       a.Status = @status_active and "
      strSQL = strSQL & "       a.ApprovalCondition_Code <> @condition_noapproval and "
      strSQL = strSQL & "       (a.System_Description like @system_desc or @system_desc is null) and "
      strSQL = strSQL & "       (a.System_Owner like @system_company_name or @system_company_name is null) "
      strSQL = strSQL & "Group  By a.System_Code, a.System_Description, a.System_Owner, a.System_CompanyName, Navigate_Url, a.ApprovalCondition_Code, c.Description, a.Approver1_By, d.User_Name, a.Approver2_By, e.User_Name "
      strSQL = strSQL & "Order  By " & ApprovalDB.GetApprovalsSummaryTableSortBy(rStrSort) & " "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@notsent_status", GeneralManager.GetApprovalStatusInactive)
      sqlCmd.Parameters.AddWithValue("@pending_status", GeneralManager.GetApprovalStatusPending)
      sqlCmd.Parameters.AddWithValue("@rejected_status", GeneralManager.GetApprovalStatusRejected)

      sqlCmd.Parameters.AddWithValue("@status_active", GeneralManager.GetStatusActive)
      sqlCmd.Parameters.AddWithValue("@condition_noapproval", GeneralManager.GetConditionNoApproval)

      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@system_desc", IIf(rStrSystemDesc = "", DBNull.Value, "%" & rStrSystemDesc & "%"))
      sqlCmd.Parameters.AddWithValue("@system_company_name", IIf(rStrSystemCompanyName = "", DBNull.Value, "%" & rStrSystemCompanyName & "%"))
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objApproval = New Approval()
        objApproval.Company_Code = rStrCompanyCode
        objApproval.System_Code = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("System_Code")))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("System_Description")).Equals(DBNull.Value)) Then
          objApproval.System_Description = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("System_Description")))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("System_CompanyName")).Equals(DBNull.Value)) Then
          objApproval.System_CompanyName = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("System_CompanyName")))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("System_Owner")).Equals(DBNull.Value)) Then
          objApproval.System_Owner = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("System_Owner")))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Navigate_Url")).Equals(DBNull.Value)) Then
          objApproval.Navigate_Url = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("Navigate_Url")))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ApprovalCondition_Code")).Equals(DBNull.Value)) Then
          objApproval.Approval_Condition_Code = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("ApprovalCondition_Code")))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ApprovalCondition_Desc")).Equals(DBNull.Value)) Then
          objApproval.Approval_Condition_Description = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("ApprovalCondition_Desc")))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver1_By")).Equals(DBNull.Value)) Then
          objApproval.Approver1_By = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("Approver1_By")))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver1_ByName")).Equals(DBNull.Value)) Then
          objApproval.Approver1_ByName = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("Approver1_ByName")))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver2_By")).Equals(DBNull.Value)) Then
          objApproval.Approver2_By = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("Approver2_By")))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver2_ByName")).Equals(DBNull.Value)) Then
          objApproval.Approver2_ByName = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("Approver2_ByName")))
        End If

        objApproval.NotSent_Count = HttpUtility.HtmlEncode(sqlReader.GetInt32(sqlReader.GetOrdinal("NotSent")))
        objApproval.Pending_Count = HttpUtility.HtmlEncode(sqlReader.GetInt32(sqlReader.GetOrdinal("Pending")))
        objApproval.Rejected_Count = HttpUtility.HtmlEncode(sqlReader.GetInt32(sqlReader.GetOrdinal("Rejected")))

        lstApproval.Add(objApproval)
      End While
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingApprovalsSummary"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return lstApproval

  End Function

  Public Shared Function GetApproval(ByVal rStrCompanyCode As String, ByVal rLngUnikey As Long, ByRef rObjMessage As MessageObject) As Approval 'ok

    '-----------------------------------------------------------------------------------------
    '---  1. This section bind users records.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim objApproval As New Approval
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
      strSQL = strSQL & "select a.Unikey, a.Company_Code, a.User_ID, a.User_Name, a.System_Code, b.System_Description , b.System_CompanyName, a.Request_Type, c.Description as Request_Type_Desc, a.Status, d.Description as Status_Desc, "
      strSQL = strSQL & "       a.Approver1_By, e.User_Name as Approver1_ByName, a.Approver1_Date, a.Approver1_Remark, a.Approver2_By, f.User_Name as Approver2_ByName, a.Approver2_Date, a.Approver2_Remark, b.Navigate_URL, "
      strSQL = strSQL & "       a.HODApprover_By, i.User_Name as HODApprover_ByName, a.HODApprover_Date, a.HODApprover_Remark, "
      strSQL = strSQL & "       b.Approver1_By as Approver1, b.Approver2_By as Approver2, g.Delegatee_ID as Delegatee1, h.Delegatee_ID as Delegatee2, "
      strSQL = strSQL & "       b.ApprovalCondition_Code, a.Created_By  "
      strSQL = strSQL & "From   Approval_Head a "
      strSQL = strSQL & "         Left Join Master_System b on a.Company_Code = b.Company_Code and a.System_Code = b.System_Code "
      strSQL = strSQL & "         Left Join SYS_RequestType c on a.Company_Code = c.Company_Code and a.Request_Type = c.Code "
      strSQL = strSQL & "         Left Join SYS_ApprovalStatus d on d.Company_Code = a.Company_Code and d.Code = a.Status  "
      strSQL = strSQL & "         Left Join User_Head e on e.Company_Code = a.Company_Code and e.User_ID = a.Approver1_By "
      strSQL = strSQL & "         Left Join User_Head f on f.Company_Code = a.Company_Code and f.User_ID = a.Approver2_By "
      strSQL = strSQL & "         Left Join User_Head i on i.Company_Code = a.Company_Code and i.User_ID = a.HODApprover_By "
      strSQL = strSQL & "         Left Join Approval_Delegation g on g.Company_Code = b.Company_Code and g.Approver_ID = b.Approver1_By and g.Delegatee_ID = @current_user_id and convert(varchar, GETDATE(), 101) between convert( varchar, g.Delegate_Period_From , 101) and convert( varchar,g.Delegate_Period_To, 101) "
      strSQL = strSQL & "         Left Join Approval_Delegation h on h.Company_Code = b.Company_Code and h.Approver_ID = b.Approver2_By and h.Delegatee_ID = @current_user_id and convert(varchar, GETDATE(), 101) between convert( varchar, h.Delegate_Period_From , 101) and convert( varchar,h.Delegate_Period_To, 101) "
      strSQL = strSQL & "Where  (a.Unikey = @unikey) and "
      strSQL = strSQL & "       (a.Company_Code = @company_code) "

      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@current_user_id", GeneralManager.GetCurrentUserID)
      sqlCmd.Parameters.AddWithValue("@unikey", rLngUnikey)
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objApproval = New Approval()
        objApproval.Unikey = sqlReader.GetInt64(sqlReader.GetOrdinal("Unikey"))
        objApproval.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
        objApproval.System_Code = sqlReader.GetString(sqlReader.GetOrdinal("System_Code"))
        objApproval.User_ID = sqlReader.GetString(sqlReader.GetOrdinal("User_ID"))
        objApproval.User_Name = sqlReader.GetString(sqlReader.GetOrdinal("User_Name"))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("System_Description")).Equals(DBNull.Value)) Then
          objApproval.System_Description = sqlReader.GetString(sqlReader.GetOrdinal("System_Description"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("System_CompanyName")).Equals(DBNull.Value)) Then
          objApproval.System_CompanyName = sqlReader.GetString(sqlReader.GetOrdinal("System_CompanyName"))
        End If
        objApproval.Request_Type = sqlReader.GetString(sqlReader.GetOrdinal("Request_Type"))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Request_Type_Desc")).Equals(DBNull.Value)) Then
          objApproval.Request_Type_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Request_Type_Desc"))
        End If
        objApproval.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Status_Desc")).Equals(DBNull.Value)) Then
          objApproval.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Status_Desc"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver1_By")).Equals(DBNull.Value)) Then
          objApproval.Approver1_By = sqlReader.GetString(sqlReader.GetOrdinal("Approver1_By"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver1_ByName")).Equals(DBNull.Value)) Then
          objApproval.Approver1_ByName = sqlReader.GetString(sqlReader.GetOrdinal("Approver1_ByName"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver1_Date")).Equals(DBNull.Value)) Then
          objApproval.Approver1_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Approver1_Date")), GeneralManager.GetDateTimeFullFormatConfig)
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver1_Remark")).Equals(DBNull.Value)) Then
          objApproval.Approver1_Remark = sqlReader.GetString(sqlReader.GetOrdinal("Approver1_Remark"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver2_By")).Equals(DBNull.Value)) Then
          objApproval.Approver2_By = sqlReader.GetString(sqlReader.GetOrdinal("Approver2_By"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver2_ByName")).Equals(DBNull.Value)) Then
          objApproval.Approver2_ByName = sqlReader.GetString(sqlReader.GetOrdinal("Approver2_ByName"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver2_Date")).Equals(DBNull.Value)) Then
          objApproval.Approver2_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Approver2_Date")), GeneralManager.GetDateTimeFullFormatConfig)
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver2_Remark")).Equals(DBNull.Value)) Then
          objApproval.Approver2_Remark = sqlReader.GetString(sqlReader.GetOrdinal("Approver2_Remark"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("HODApprover_By")).Equals(DBNull.Value)) Then
          objApproval.HODApprover_By = sqlReader.GetString(sqlReader.GetOrdinal("HODApprover_By"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("HODApprover_ByName")).Equals(DBNull.Value)) Then
          objApproval.HODApprover_ByName = sqlReader.GetString(sqlReader.GetOrdinal("HODApprover_ByName"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("HODApprover_Date")).Equals(DBNull.Value)) Then
          objApproval.HODApprover_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("HODApprover_Date")), GeneralManager.GetDateTimeFullFormatConfig)
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("HODApprover_Remark")).Equals(DBNull.Value)) Then
          objApproval.HODApprover_Remark = sqlReader.GetString(sqlReader.GetOrdinal("HODApprover_Remark"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Navigate_URL")).Equals(DBNull.Value)) Then
          objApproval.Navigate_Url = sqlReader.GetString(sqlReader.GetOrdinal("Navigate_URL"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver1")).Equals(DBNull.Value)) Then
          objApproval.Approver1_ID = sqlReader.GetString(sqlReader.GetOrdinal("Approver1"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver2")).Equals(DBNull.Value)) Then
          objApproval.Approver2_ID = sqlReader.GetString(sqlReader.GetOrdinal("Approver2"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Delegatee1")).Equals(DBNull.Value)) Then
          objApproval.Delegatee1_ID = sqlReader.GetString(sqlReader.GetOrdinal("Delegatee1"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Delegatee2")).Equals(DBNull.Value)) Then
          objApproval.Delegatee2_ID = sqlReader.GetString(sqlReader.GetOrdinal("Delegatee2"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ApprovalCondition_Code")).Equals(DBNull.Value)) Then
          objApproval.Approval_Condition_Code = sqlReader.GetString(sqlReader.GetOrdinal("ApprovalCondition_Code"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Created_By")).Equals(DBNull.Value)) Then
          objApproval.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
        End If
      End While
      sqlReader.Close()
    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingApproval"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return objApproval

  End Function

  Public Shared Function GetApprovalStatus(ByVal rStrCompanyCode As String, ByVal rStrSystemCode As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject) As Approval 'ok

    '-----------------------------------------------------------------------------------------
    '---  1. This section bind users records.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim objApproval As New Approval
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
      strSQL = strSQL & "select a.Unikey, a.Company_Code, a.User_ID, a.User_Name, a.System_Code, b.System_Description , b.System_CompanyName, "
      strSQL = strSQL & "       a.Request_Type, h.Description as Request_Type_Desc, a.Status, d.Description as Status_Desc, "
      strSQL = strSQL & "       a.Created_By, g.User_Name as Created_ByName ,"
      strSQL = strSQL & "       a.HODApprover_By, i.User_Name as HODApprover_ByName, a.HODApprover_Date, a.HODApprover_Remark, "
      strSQL = strSQL & "       a.Approver1_By, e.User_Name as Approver1_ByName, a.Approver1_Date, a.Approver1_Remark, a.Approver2_By, f.User_Name as Approver2_ByName, a.Approver2_Date, a.Approver2_Remark "
      strSQL = strSQL & "From   Approval_Head a "
      strSQL = strSQL & "         Left Join Master_System b on a.Company_Code = b.Company_Code and a.System_Code = b.System_Code "
      strSQL = strSQL & "         Left Join SYS_ApprovalStatus d on d.Company_Code = a.Company_Code and d.Code = a.Status  "
      strSQL = strSQL & "         Left Join User_Head e on e.Company_Code = a.Company_Code and e.User_ID = a.Approver1_By "
      strSQL = strSQL & "         Left Join User_Head f on f.Company_Code = a.Company_Code and f.User_ID = a.Approver2_By "
      strSQL = strSQL & "         Left Join User_Head g on g.Company_Code = a.Company_Code and g.User_ID = a.Created_By "
      strSQL = strSQL & "         Left Join User_Head i on i.Company_Code = a.Company_Code and i.User_ID = a.HODApprover_By "
      strSQL = strSQL & "         Left Join SYS_RequestType h on a.Company_Code = h.Company_Code and a.Request_Type = h.Code "
      strSQL = strSQL & "Where  (a.System_Code = @system_code) and "
      strSQL = strSQL & "       (a.Company_Code = @company_code) and "
      strSQL = strSQL & "       (a.User_ID = @user_id) "

      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()

      sqlCmd.Parameters.AddWithValue("@system_code", rStrSystemCode)
      sqlCmd.Parameters.AddWithValue("@user_id", rStrUserID)
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objApproval = New Approval()
        objApproval.Unikey = sqlReader.GetInt64(sqlReader.GetOrdinal("Unikey"))
        objApproval.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
        objApproval.System_Code = sqlReader.GetString(sqlReader.GetOrdinal("System_Code"))
        objApproval.User_ID = sqlReader.GetString(sqlReader.GetOrdinal("User_ID"))
        objApproval.User_Name = sqlReader.GetString(sqlReader.GetOrdinal("User_Name"))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("System_Description")).Equals(DBNull.Value)) Then
          objApproval.System_Description = sqlReader.GetString(sqlReader.GetOrdinal("System_Description"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("System_CompanyName")).Equals(DBNull.Value)) Then
          objApproval.System_CompanyName = sqlReader.GetString(sqlReader.GetOrdinal("System_CompanyName"))
        End If
        objApproval.Request_Type = sqlReader.GetString(sqlReader.GetOrdinal("Request_Type"))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Request_Type_Desc")).Equals(DBNull.Value)) Then
          objApproval.Request_Type_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Request_Type_Desc"))
        End If
        objApproval.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Status_Desc")).Equals(DBNull.Value)) Then
          objApproval.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Status_Desc"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Created_By")).Equals(DBNull.Value)) Then
          objApproval.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Created_ByName")).Equals(DBNull.Value)) Then
          objApproval.Created_ByName = sqlReader.GetString(sqlReader.GetOrdinal("Created_ByName"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver1_By")).Equals(DBNull.Value)) Then
          objApproval.Approver1_By = sqlReader.GetString(sqlReader.GetOrdinal("Approver1_By"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver1_ByName")).Equals(DBNull.Value)) Then
          objApproval.Approver1_ByName = sqlReader.GetString(sqlReader.GetOrdinal("Approver1_ByName"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver1_Date")).Equals(DBNull.Value)) Then
          objApproval.Approver1_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Approver1_Date")), GeneralManager.GetDateTimeFullFormatConfig)
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver1_Remark")).Equals(DBNull.Value)) Then
          objApproval.Approver1_Remark = sqlReader.GetString(sqlReader.GetOrdinal("Approver1_Remark"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver2_By")).Equals(DBNull.Value)) Then
          objApproval.Approver2_By = sqlReader.GetString(sqlReader.GetOrdinal("Approver2_By"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver2_ByName")).Equals(DBNull.Value)) Then
          objApproval.Approver2_ByName = sqlReader.GetString(sqlReader.GetOrdinal("Approver2_ByName"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver2_Date")).Equals(DBNull.Value)) Then
          objApproval.Approver2_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Approver2_Date")), GeneralManager.GetDateTimeFullFormatConfig)
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver2_Remark")).Equals(DBNull.Value)) Then
          objApproval.Approver2_Remark = sqlReader.GetString(sqlReader.GetOrdinal("Approver2_Remark"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("HODApprover_By")).Equals(DBNull.Value)) Then
          objApproval.HODApprover_By = sqlReader.GetString(sqlReader.GetOrdinal("HODApprover_By"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("HODApprover_ByName")).Equals(DBNull.Value)) Then
          objApproval.HODApprover_ByName = sqlReader.GetString(sqlReader.GetOrdinal("HODApprover_ByName"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("HODApprover_Date")).Equals(DBNull.Value)) Then
          objApproval.HODApprover_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("HODApprover_Date")), GeneralManager.GetDateTimeFullFormatConfig)
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("HODApprover_Remark")).Equals(DBNull.Value)) Then
          objApproval.HODApprover_Remark = sqlReader.GetString(sqlReader.GetOrdinal("HODApprover_Remark"))
        End If

      End While
      sqlReader.Close()
    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingApproval"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return objApproval

  End Function

  Public Shared Function GetApprovalsCount(ByVal rStrCompanyCode As String, ByVal rStrSystemCode As String, ByVal rStrApprovalStatus As String, ByRef rObjMessage As MessageObject) As Integer 'ok

    '-----------------------------------------------------------------------------------------
    '---  1. This section bind users records.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim objApproval As New Approval
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim strSQL As String = ""
    Dim i As Integer = 0
    Dim intResult As Integer = 0
    conSQL = New SqlConnection(GeneralManager.GetConnectionString())
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "select count(*) as ApprovalCount "
      strSQL = strSQL & "from   Approval_Head "
      strSQL = strSQL & "Where  System_Code = @system_code and "
      strSQL = strSQL & "       Company_Code = @company_code and "
      strSQL = strSQL & "       Status = @status "

      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@system_code", rStrSystemCode)
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@status", rStrApprovalStatus)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        intResult = sqlReader.GetInt32(sqlReader.GetOrdinal("ApprovalCount"))
      End While
      sqlReader.Close()
    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingApprovalCount"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return intResult

  End Function

  Public Shared Sub InsertApproval(ByVal rObjApproval As Approval, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section inserts/updates Approval record.                                  ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand

    Dim strSQL As String = ""

    Dim strPrefix As String = ""
    Dim lngLastReadyNumber As Long = 0
    Dim strSuffix As String = ""
    Dim strFormat As String = ""

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL

      strSQL = ""
      strSQL = strSQL & "Insert Into Approval_Head ( "
      strSQL = strSQL & "  Unikey, "
      strSQL = strSQL & "  Company_Code, "
      strSQL = strSQL & "  User_ID, "
      strSQL = strSQL & "  User_Name, "
      strSQL = strSQL & "  System_Code, "
      strSQL = strSQL & "  Request_Type, "
      strSQL = strSQL & "  Status, "
      strSQL = strSQL & "  Request_SysNo, "
      strSQL = strSQL & "  Created_By, "
      strSQL = strSQL & "  Creation_Date, "
      strSQL = strSQL & "  LastUpdated_By, "
      strSQL = strSQL & "  LastUpdated_Date "
      strSQL = strSQL & " ) "
      strSQL = strSQL & "Values ( "
      strSQL = strSQL & "  (Select IsNull(Max(Unikey) + 1, 1) From Approval_Head), "
      strSQL = strSQL & "  @company_code, "
      strSQL = strSQL & "  @user_id, "
      strSQL = strSQL & "  @user_name, "
      strSQL = strSQL & "  @system_code, "
      strSQL = strSQL & "  @request_type, "
      strSQL = strSQL & "  @status, "
      strSQL = strSQL & "  @request_sysno, "
      strSQL = strSQL & "  @created_by, "
      strSQL = strSQL & "  getdate(), "
      strSQL = strSQL & "  @lastupdated_by, "
      strSQL = strSQL & "  getdate() "
      strSQL = strSQL & ") "


      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rObjApproval.Company_Code)
      sqlCmd.Parameters.AddWithValue("@user_id", rObjApproval.User_ID)
      sqlCmd.Parameters.AddWithValue("@user_name", rObjApproval.User_Name)
      sqlCmd.Parameters.AddWithValue("@system_code", rObjApproval.System_Code)
      sqlCmd.Parameters.AddWithValue("@request_type", rObjApproval.Request_Type)
      sqlCmd.Parameters.AddWithValue("@status", rObjApproval.Status)
      sqlCmd.Parameters.AddWithValue("@request_sysno", rObjApproval.Request_ID)
      sqlCmd.Parameters.AddWithValue("@created_by", rObjApproval.Created_By)
      sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjApproval.LastModified_By)
      sqlCmd.ExecuteNonQuery()

      trnSQL.Commit()

    Catch ex As SqlException
      trnSQL.Rollback()
      If (ex.Number = 2627 Or ex.Number = 2601) Then
        rObjMessage.MsgCode = "DuplicationRecordApproval"
        rObjMessage.MsgType = "W"
      Else
        rObjMessage.MsgCode = "InsertingUpdatingApproval"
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

  Public Shared Sub UpdateApproval(ByVal rStrCompanyCode As String, ByVal rLngUnikey As Long, ByVal rStrApprover As String, ByVal rStrRemark As String, ByVal rStrApprovalStatus As String, ByVal rStrEffectiveDate As String, ByVal rStrEffectiveTime As String, ByVal rStrEmpID As String, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section inserts/updates server record.                                  ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim strSQL As String = ""

    Dim conSQLApproval As SqlConnection
    Dim sqlCmdApproval As SqlCommand
    Dim blnCopyUser As Boolean = False

    Dim objApproval As Approval
    objApproval = GetApproval(rStrCompanyCode, rLngUnikey, rObjMessage)

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(objApproval.System_Code, rObjMessage)
    Dim objRequest As SystemAccess = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, rStrEmpID, objApproval.Request_Type, rObjMessage)
    If objRequest IsNot Nothing Then objApproval.Request_ID = objRequest.Request_ID
    If objSystemAccess.Navigate_Url.Contains("RCSUserBrowse.aspx") Then
      Dim objRCSUser As RCS = RCSManager.GetUser(objSystemAccess.System_Code, GeneralManager.GetTemporaryTable, objApproval.User_ID, rObjMessage)
      If Not objRCSUser Is Nothing Then
        objApproval.User_ID = objRCSUser.Account_Name
        If objSystemAccess.Remark.StartsWith("ADUser") Then
          objApproval.User_ID = objRCSUser.Account_Name
        ElseIf objSystemAccess.Remark.StartsWith("EmployeeID") Then
          objApproval.User_ID = objRCSUser.Employee_ID
        Else
          objApproval.User_ID = IIf(objRCSUser.User_Login_ID <> "", objRCSUser.User_Login_ID, objRCSUser.Employee_ID)
        End If
      End If
    ElseIf objSystemAccess.Navigate_Url.Contains("HDPUserBrowse.aspx") Then

      Dim objHDPUser As HDP
      If objApproval.User_ID.StartsWith("T") = True Then
        objHDPUser = HDPManager.GetTechnician(objSystemAccess.System_Code, GeneralManager.GetTemporaryTable, objApproval.User_ID.Replace("T", ""), rObjMessage)
      Else
        objHDPUser = HDPManager.GetUser(objSystemAccess.System_Code, GeneralManager.GetTemporaryTable, objApproval.User_ID, rObjMessage)
      
      End If

      If Not objHDPUser Is Nothing Then

        If objApproval.User_ID.StartsWith("T") = False And objSystemAccess.UserID_Format = "2" Then
          objApproval.User_ID = objHDPUser.Employee_ID
        Else
          objApproval.User_ID = objHDPUser.User_Login_ID
        End If
      End If


    End If


    conSQL = New SqlConnection(GeneralManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password))
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction()

    conSQLApproval = New SqlConnection(GeneralManager.GetConnectionString)
    conSQLApproval.Open()
    Dim trnSQLApproval = conSQLApproval.BeginTransaction()

    Try

      sqlCmdApproval = New SqlCommand()
      sqlCmdApproval.Connection = conSQLApproval
      sqlCmdApproval.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmdApproval.Transaction = trnSQLApproval

      If rStrApprovalStatus = GeneralManager.GetApprovalStatusApproved Then
        '------------------------------------------------------------------------------------------
        '-------------------------- for approval --------------------------------------------------
        '------------------------------------------------------------------------------------------
        If objApproval.HODApprover_By = "" Then

          '------------------------------------------------------------------------------------------------
          strSQL = ""
          strSQL = strSQL & "Update Approval_Head "
          strSQL = strSQL & "Set    HODApprover_By      = @approver1_by, "
          strSQL = strSQL & "       HODApprover_Date    = getdate(), "
          strSQL = strSQL & "       HODApprover_Remark  = @approver1_remark, "
          strSQL = strSQL & "       Status            = @status "
          strSQL = strSQL & "Where  (Unikey           = @unikey) and "
          strSQL = strSQL & "       (Company_Code     = @company_code) "
          '------------------------------------------------------------------------------------------------
          sqlCmdApproval.CommandText = strSQL
          sqlCmdApproval.Parameters.Clear()
          sqlCmdApproval.Parameters.AddWithValue("@approver1_by", rStrApprover)
          sqlCmdApproval.Parameters.AddWithValue("@approver1_remark", rStrRemark)
          sqlCmdApproval.Parameters.AddWithValue("@unikey", rLngUnikey)
          sqlCmdApproval.Parameters.AddWithValue("@status", GeneralManager.GetApprovalStatusPending)
          sqlCmdApproval.Parameters.AddWithValue("@company_code", rStrCompanyCode)
          sqlCmdApproval.ExecuteNonQuery()


        ElseIf objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionTwoLevelAnd And objApproval.Approver1_By <> "" Then
          'for two level approval - AND condition
          'Approved by the second approver
          'Copy data from Approval_Head to Approval_History and set Status = Approved, Approver2 = get current user 
          'Copy data from User_Head_Temp to User_Head
          strSQL = ""
          strSQL = strSQL & "Insert Into History_Head ( "
          strSQL = strSQL & "  Unikey, "
          strSQL = strSQL & "  Company_Code, "
          strSQL = strSQL & "  System_Code, "
          strSQL = strSQL & "  User_ID, "
          strSQL = strSQL & "  Request_Type, "
          strSQL = strSQL & "  Status, "
          strSQL = strSQL & "  Approver1_By, "
          strSQL = strSQL & "  Approver1_Date, "
          strSQL = strSQL & "  Approver1_Remark, "
          strSQL = strSQL & "  Approver2_By, "
          strSQL = strSQL & "  Approver2_Date, "
          strSQL = strSQL & "  Approver2_Remark, "
          strSQL = strSQL & "  Effective_Date, "
          strSQL = strSQL & "  Request_ID, "
          strSQL = strSQL & "  Created_By, "
          strSQL = strSQL & "  Creation_Date) "
          strSQL = strSQL & "Values ( "
          strSQL = strSQL & "  (Select IsNull(Max(Unikey) + 1, 1) From History_Head), "
          strSQL = strSQL & "  @company_code, "
          strSQL = strSQL & "  @system_code, "
          strSQL = strSQL & "  @user_id, "
          strSQL = strSQL & "  @request_type, "
          strSQL = strSQL & "  @status, "
          strSQL = strSQL & "  @approver1_by, "
          strSQL = strSQL & "  @approver1_date, "
          strSQL = strSQL & "  @approver1_remark, "
          strSQL = strSQL & "  @approver2_by, "
          strSQL = strSQL & "  getdate(), "
          strSQL = strSQL & "  @approver2_remark, "
          strSQL = strSQL & "  @effective_date, "
          strSQL = strSQL & "  @request_id, "
          strSQL = strSQL & "  @created_by, "
          strSQL = strSQL & "  getdate() "
          strSQL = strSQL & ") "

          sqlCmdApproval.CommandText = strSQL
          sqlCmdApproval.Parameters.Clear()
          sqlCmdApproval.Parameters.AddWithValue("@company_code", objApproval.Company_Code)
          sqlCmdApproval.Parameters.AddWithValue("@system_code", objApproval.System_Code)
          sqlCmdApproval.Parameters.AddWithValue("@user_id", objApproval.User_ID)
          sqlCmdApproval.Parameters.AddWithValue("@request_type", objApproval.Request_Type)
          sqlCmdApproval.Parameters.AddWithValue("@status", GeneralManager.GetApprovalStatusApproved)
          sqlCmdApproval.Parameters.AddWithValue("@approver1_by", objApproval.Approver1_By)
          sqlCmdApproval.Parameters.AddWithValue("@approver1_date", objApproval.Approver1_Date)
          sqlCmdApproval.Parameters.AddWithValue("@approver1_remark", objApproval.Approver1_Remark)
          sqlCmdApproval.Parameters.AddWithValue("@approver2_by", rStrApprover)
          sqlCmdApproval.Parameters.AddWithValue("@approver2_remark", rStrRemark)
          sqlCmdApproval.Parameters.AddWithValue("@created_by", objApproval.Created_By)
          sqlCmdApproval.Parameters.AddWithValue("@effective_date", IIf(rStrEffectiveDate = "", Format(Date.Now, GeneralManager.GetDateTimeFullFormatConfig), rStrEffectiveDate & " " & rStrEffectiveTime))
          sqlCmdApproval.Parameters.AddWithValue("@request_id", objApproval.Request_ID)
          sqlCmdApproval.ExecuteNonQuery()

          'strSQL = ""
          'strSQL = strSQL & "Delete Approval_Head "
          'strSQL = strSQL & "Where  (Unikey       = @unikey) and "
          'strSQL = strSQL & "       (Company_Code = @company_code) "
          ''------------------------------------------------------------------------------------------------
          'sqlCmdApproval.CommandText = strSQL
          'sqlCmdApproval.Parameters.Clear()
          'sqlCmdApproval.Parameters.AddWithValue("@unikey", rLngUnikey)
          'sqlCmdApproval.Parameters.AddWithValue("@company_code", rStrCompanyCode)
          'sqlCmdApproval.ExecuteNonQuery()

          'blnCopyUser = True

          '------------------------------------------------------------------------------------------------
          strSQL = ""
          strSQL = strSQL & "Update Approval_Head "
          strSQL = strSQL & "Set    Approver2_By      = @approver1_by, "
          strSQL = strSQL & "       Approver2_Date    = getdate(), "
          strSQL = strSQL & "       Approver2_Remark  = @approver1_remark, "
          strSQL = strSQL & "       Status            = @status "
          strSQL = strSQL & "Where  (Unikey           = @unikey) and "
          strSQL = strSQL & "       (Company_Code     = @company_code) "
          '------------------------------------------------------------------------------------------------
          sqlCmdApproval.CommandText = strSQL
          sqlCmdApproval.Parameters.Clear()
          sqlCmdApproval.Parameters.AddWithValue("@approver1_by", rStrApprover)
          sqlCmdApproval.Parameters.AddWithValue("@approver1_remark", rStrRemark)
          sqlCmdApproval.Parameters.AddWithValue("@unikey", rLngUnikey)
          sqlCmdApproval.Parameters.AddWithValue("@status", GeneralManager.GetApprovalStatusApprovedWithEffectiveDate)
          sqlCmdApproval.Parameters.AddWithValue("@company_code", rStrCompanyCode)
          sqlCmdApproval.ExecuteNonQuery()

          'Send email User Password

        ElseIf objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionTwoLevelAnd And objApproval.Approver1_By = "" Then
          'for two level approval - AND condition
          'Approved by the first approver
          'update ApproverHead  Approver1 = get current user 
          '------------------------------------------------------------------------------------------------
          strSQL = ""
          strSQL = strSQL & "Update Approval_Head "
          strSQL = strSQL & "Set    Approver1_By      = @approver1_by, "
          strSQL = strSQL & "       Approver1_Date    = getdate(), "
          strSQL = strSQL & "       Approver1_Remark  = @approver1_remark "
          strSQL = strSQL & "Where  (Unikey           = @unikey) and "
          strSQL = strSQL & "       (Company_Code     = @company_code) "
          '------------------------------------------------------------------------------------------------
          sqlCmdApproval.CommandText = strSQL
          sqlCmdApproval.Parameters.Clear()
          sqlCmdApproval.Parameters.AddWithValue("@approver1_by", rStrApprover)
          sqlCmdApproval.Parameters.AddWithValue("@approver1_remark", rStrRemark)
          sqlCmdApproval.Parameters.AddWithValue("@unikey", rLngUnikey)
          sqlCmdApproval.Parameters.AddWithValue("@company_code", rStrCompanyCode)
          sqlCmdApproval.ExecuteNonQuery()
          'Send e-Mail for second approver

        Else
          'For one level approval, or Two Level Approval - OR condition
          'Copy data from Approval_Head to Approval_History and set Status = Approved, Approver1 = get current user 
          'Copy data from User_Head_Temp to User_Head
          strSQL = ""
          strSQL = strSQL & "Insert Into History_Head ( "
          strSQL = strSQL & "  Unikey, "
          strSQL = strSQL & "  Company_Code, "
          strSQL = strSQL & "  System_Code, "
          strSQL = strSQL & "  User_ID, "
          strSQL = strSQL & "  Request_Type, "
          strSQL = strSQL & "  Status, "
          strSQL = strSQL & "  Approver1_By,"
          strSQL = strSQL & "  Approver1_Date,"
          strSQL = strSQL & "  Approver1_Remark,"
          strSQL = strSQL & "  Effective_Date, "
          strSQL = strSQL & "  Request_ID, "
          strSQL = strSQL & "  Created_By, "
          strSQL = strSQL & "  Creation_Date) "
          strSQL = strSQL & "Values ( "
          strSQL = strSQL & "  (Select IsNull(Max(Unikey) + 1, 1) From History_Head), "
          strSQL = strSQL & "  @company_code, "
          strSQL = strSQL & "  @system_code, "
          strSQL = strSQL & "  @user_id, "
          strSQL = strSQL & "  @request_type, "
          strSQL = strSQL & "  @status, "
          strSQL = strSQL & "  @approver1_by, "
          strSQL = strSQL & "  getdate(), "
          strSQL = strSQL & "  @approver1_remark, "
          strSQL = strSQL & "  @effective_date, "
          strSQL = strSQL & "  @request_id, "
          strSQL = strSQL & "  @created_by, "
          strSQL = strSQL & "  getdate() "
          strSQL = strSQL & ") "


          sqlCmdApproval.CommandText = strSQL
          sqlCmdApproval.Parameters.Clear()
          sqlCmdApproval.Parameters.AddWithValue("@company_code", objApproval.Company_Code)
          sqlCmdApproval.Parameters.AddWithValue("@system_code", objApproval.System_Code)
          sqlCmdApproval.Parameters.AddWithValue("@user_id", objApproval.User_ID)
          sqlCmdApproval.Parameters.AddWithValue("@request_type", objApproval.Request_Type)
          sqlCmdApproval.Parameters.AddWithValue("@status", GeneralManager.GetApprovalStatusApproved)
          sqlCmdApproval.Parameters.AddWithValue("@approver1_by", rStrApprover)
          sqlCmdApproval.Parameters.AddWithValue("@approver1_remark", rStrRemark)
          sqlCmdApproval.Parameters.AddWithValue("@created_by", objApproval.Created_By)
          sqlCmdApproval.Parameters.AddWithValue("@effective_date", IIf(rStrEffectiveDate = "", Format(Date.Now, GeneralManager.GetDateTimeFullFormatConfig), rStrEffectiveDate & " " & rStrEffectiveTime))
          sqlCmdApproval.Parameters.AddWithValue("@request_id", objApproval.Request_ID)
          sqlCmdApproval.ExecuteNonQuery()

          'strSQL = ""
          'strSQL = strSQL & "Delete Approval_Head "
          'strSQL = strSQL & "Where  (Unikey       = @unikey) and "
          'strSQL = strSQL & "       (Company_Code = @company_code) "
          ''------------------------------------------------------------------------------------------------
          'sqlCmdApproval.CommandText = strSQL
          'sqlCmdApproval.Parameters.Clear()
          'sqlCmdApproval.Parameters.AddWithValue("@unikey", rLngUnikey)
          'sqlCmdApproval.Parameters.AddWithValue("@company_code", rStrCompanyCode)
          'sqlCmdApproval.ExecuteNonQuery()

          strSQL = ""
          strSQL = strSQL & "Update Approval_Head "
          strSQL = strSQL & "Set    Approver1_By      = @approver1_by, "
          strSQL = strSQL & "       Approver1_Date    = getdate(), "
          strSQL = strSQL & "       Approver1_Remark  = @approver1_remark, "
          strSQL = strSQL & "       Status            = @status "
          strSQL = strSQL & "Where  (Unikey           = @unikey) and "
          strSQL = strSQL & "       (Company_Code     = @company_code) "
          '------------------------------------------------------------------------------------------------
          sqlCmdApproval.CommandText = strSQL
          sqlCmdApproval.Parameters.Clear()
          sqlCmdApproval.Parameters.AddWithValue("@approver1_by", rStrApprover)
          sqlCmdApproval.Parameters.AddWithValue("@approver1_remark", rStrRemark)
          sqlCmdApproval.Parameters.AddWithValue("@unikey", rLngUnikey)
          sqlCmdApproval.Parameters.AddWithValue("@status", GeneralManager.GetApprovalStatusApprovedWithEffectiveDate)
          sqlCmdApproval.Parameters.AddWithValue("@company_code", rStrCompanyCode)
          sqlCmdApproval.ExecuteNonQuery()

          blnCopyUser = True
          'Send email User Password
        End If
        '------------------------------------------------------------------------------------------
      ElseIf rStrApprovalStatus = GeneralManager.GetApprovalStatusPending Then
        '------------------------------------------------------------------------------------------
        '-------------------------- for pending -------------------------------------------------
        '------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "Update Approval_Head "
        strSQL = strSQL & "Set    Status        = @status "
        strSQL = strSQL & "Where  (Unikey       = @unikey) and "
        strSQL = strSQL & "       (Company_Code = @company_code) "
        '------------------------------------------------------------------------------------------------
        sqlCmdApproval.CommandText = strSQL
        sqlCmdApproval.Parameters.Clear()
        sqlCmdApproval.Parameters.AddWithValue("@status", GeneralManager.GetApprovalStatusPending)
        sqlCmdApproval.Parameters.AddWithValue("@unikey", rLngUnikey)
        sqlCmdApproval.Parameters.AddWithValue("@company_code", rStrCompanyCode)
        sqlCmdApproval.ExecuteNonQuery()

      ElseIf rStrApprovalStatus = GeneralManager.GetApprovalStatusRejected Then
        '------------------------------------------------------------------------------------------
        '-------------------------- for rejection -------------------------------------------------
        '------------------------------------------------------------------------------------------
        If objApproval.HODApprover_By = "" Then
          strSQL = ""
          strSQL = strSQL & "Update Approval_Head "
          strSQL = strSQL & "Set    HODApprover_By      = @hodapprover_by, "
          strSQL = strSQL & "       HODApprover_Date    = getdate(), "
          strSQL = strSQL & "       HODApprover_Remark  = @hodapprover_remark, "
          strSQL = strSQL & "       Status            = @status "
          strSQL = strSQL & "Where  (Unikey           = @unikey) and "
          strSQL = strSQL & "       (Company_Code     = @company_code) "
          '------------------------------------------------------------------------------------------------
          sqlCmdApproval.CommandText = strSQL
          sqlCmdApproval.Parameters.Clear()
          sqlCmdApproval.Parameters.AddWithValue("@hodapprover_by", rStrApprover)
          sqlCmdApproval.Parameters.AddWithValue("@hodapprover_remark", rStrRemark)
          sqlCmdApproval.Parameters.AddWithValue("@status", GeneralManager.GetApprovalStatusRejected)
          sqlCmdApproval.Parameters.AddWithValue("@unikey", rLngUnikey)
          sqlCmdApproval.Parameters.AddWithValue("@company_code", rStrCompanyCode)
          sqlCmdApproval.ExecuteNonQuery()
        ElseIf objApproval.Approver1_By <> "" Then
          'IF Approver 1 already approved
          strSQL = ""
          strSQL = strSQL & "Update Approval_Head "
          strSQL = strSQL & "Set    Approver2_By      = @approver2_by, "
          strSQL = strSQL & "       Approver2_Date    = getdate(), "
          strSQL = strSQL & "       Approver2_Remark  = @approver2_remark, "
          strSQL = strSQL & "       Status            = @status "
          strSQL = strSQL & "Where  (Unikey           = @unikey) and "
          strSQL = strSQL & "       (Company_Code     = @company_code) "
          '------------------------------------------------------------------------------------------------
          sqlCmdApproval.CommandText = strSQL
          sqlCmdApproval.Parameters.Clear()
          sqlCmdApproval.Parameters.AddWithValue("@approver2_by", rStrApprover)
          sqlCmdApproval.Parameters.AddWithValue("@approver2_remark", rStrRemark)
          sqlCmdApproval.Parameters.AddWithValue("@status", GeneralManager.GetApprovalStatusRejected)
          sqlCmdApproval.Parameters.AddWithValue("@unikey", rLngUnikey)
          sqlCmdApproval.Parameters.AddWithValue("@company_code", rStrCompanyCode)
          sqlCmdApproval.ExecuteNonQuery()
        Else
          strSQL = ""
          strSQL = strSQL & "Update Approval_Head "
          strSQL = strSQL & "Set    Approver1_By      = @approver1_by, "
          strSQL = strSQL & "       Approver1_Date    = getdate(), "
          strSQL = strSQL & "       Approver1_Remark  = @approver1_remark, "
          strSQL = strSQL & "       Status            = @status "
          strSQL = strSQL & "Where  (Unikey           = @unikey) and "
          strSQL = strSQL & "       (Company_Code     = @company_code) "
          '------------------------------------------------------------------------------------------------
          sqlCmdApproval.CommandText = strSQL
          sqlCmdApproval.Parameters.Clear()
          sqlCmdApproval.Parameters.AddWithValue("@approver1_by", rStrApprover)
          sqlCmdApproval.Parameters.AddWithValue("@approver1_remark", rStrRemark)
          sqlCmdApproval.Parameters.AddWithValue("@status", GeneralManager.GetApprovalStatusRejected)
          sqlCmdApproval.Parameters.AddWithValue("@unikey", rLngUnikey)
          sqlCmdApproval.Parameters.AddWithValue("@company_code", rStrCompanyCode)
          sqlCmdApproval.ExecuteNonQuery()


        End If
        '------------------------------------------------------------------------------------------

      End If

      If blnCopyUser = True Then

      End If

      trnSQL.Commit()
      trnSQLApproval.Commit()

    Catch ex As SqlException
      trnSQL.Rollback()
      trnSQLApproval.Rollback()
      rObjMessage.MsgCode = "UpdatingApproval"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      trnSQL.Dispose()
      conSQL.Close()
      conSQL.Dispose()
      trnSQLApproval.Dispose()
      conSQLApproval.Close()
      conSQLApproval.Dispose()
    End Try

  End Sub

  Public Shared Sub DeleteApproval(ByVal rStrCompanyCode As String, ByVal rStrSystemCode As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject)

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

      '------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Delete Approval_Head "
      strSQL = strSQL & "Where  (System_Code  = @system_code) and "
      strSQL = strSQL & "       (Company_Code = @company_code) and "
      strSQL = strSQL & "       ((User_ID      = @user_id) )"
      '------------------------------------------------------------------------------------------------
      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@system_code", rStrSystemCode)
      sqlCmd.Parameters.AddWithValue("@user_id", rStrUserID)
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.ExecuteNonQuery()

      trnSQL.Commit()

    Catch ex As SqlException
      trnSQL.Rollback()
      rObjMessage.MsgCode = "DeletingApproval"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      trnSQL.Dispose()
      conSQL.Close()
      conSQL.Dispose()

    End Try

  End Sub

 
  Public Shared Sub InsertHistoryApproval(ByVal rStrCompanyCode As String, ByVal rLngUnikey As Long, ByVal rStrEffectiveDate As String, ByVal rStrEffectiveTime As String, ByVal rStrRequestID As String, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section inserts/updates server record.                                  ---
    '-----------------------------------------------------------------------------------------

    Dim strSQL As String = ""
    Dim conSQLApproval As SqlConnection
    Dim sqlCmdApproval As SqlCommand
    Dim blnCopyUser As Boolean = False

    Dim objApproval As Approval
    objApproval = GetApproval(rStrCompanyCode, rLngUnikey, rObjMessage)

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(objApproval.System_Code, rObjMessage)
    If objSystemAccess.Navigate_Url.Contains("RCSUserBrowse.aspx") Then
      Dim objRCSUser As RCS = RCSManager.GetUser(objSystemAccess.System_Code, GeneralManager.GetTemporaryTable, objApproval.User_ID, rObjMessage)
      If Not objRCSUser Is Nothing Then
        If objSystemAccess.Remark.StartsWith("ADUser") Then
          objApproval.User_ID = objRCSUser.Account_Name
        ElseIf objSystemAccess.Remark.StartsWith("EmployeeID") Then
          objApproval.User_ID = objRCSUser.Employee_ID
        Else
          objApproval.User_ID = IIf(objRCSUser.User_Login_ID <> "", objRCSUser.User_Login_ID, objRCSUser.Employee_ID)
        End If
      End If
    ElseIf objSystemAccess.Navigate_Url.Contains("HDPUserBrowse.aspx") Then

      Dim objHDPUser As HDP
      If objApproval.User_ID.StartsWith("T") = True Then
        objHDPUser = HDPManager.GetTechnician(objSystemAccess.System_Code, GeneralManager.GetTemporaryTable, objApproval.User_ID.Replace("T", ""), rObjMessage)
      Else
        objHDPUser = HDPManager.GetUser(objSystemAccess.System_Code, GeneralManager.GetTemporaryTable, objApproval.User_ID, rObjMessage)
      End If

      If Not objHDPUser Is Nothing Then
        objApproval.User_ID = objHDPUser.User_Login_ID
      End If
    End If
    conSQLApproval = New SqlConnection(GeneralManager.GetConnectionString)
    conSQLApproval.Open()
    Dim trnSQLApproval = conSQLApproval.BeginTransaction()

    Try

      sqlCmdApproval = New SqlCommand()
      sqlCmdApproval.Connection = conSQLApproval
      sqlCmdApproval.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmdApproval.Transaction = trnSQLApproval

      If objApproval.Approver2_By <> "" Then
        strSQL = ""
        strSQL = strSQL & "Insert Into History_Head ( "
        strSQL = strSQL & "  Unikey, "
        strSQL = strSQL & "  Company_Code, "
        strSQL = strSQL & "  System_Code, "
        strSQL = strSQL & "  User_ID, "
        strSQL = strSQL & "  Request_Type, "
        strSQL = strSQL & "  Status, "
        strSQL = strSQL & "  Approver1_By, "
        strSQL = strSQL & "  Approver1_Date, "
        strSQL = strSQL & "  Approver1_Remark, "
        strSQL = strSQL & "  Approver2_By, "
        strSQL = strSQL & "  Approver2_Date, "
        strSQL = strSQL & "  Approver2_Remark, "
        strSQL = strSQL & "  HODApprover_By, "
        strSQL = strSQL & "  HODApprover_Date, "
        strSQL = strSQL & "  HODApprover_Remark, "
        strSQL = strSQL & "  Effective_Date, "
        strSQL = strSQL & "  Request_ID, "
        strSQL = strSQL & "  Created_By, "
        strSQL = strSQL & "  Creation_Date) "
        strSQL = strSQL & "Values ( "
        strSQL = strSQL & "  (Select IsNull(Max(Unikey) + 1, 1) From History_Head), "
        strSQL = strSQL & "  @company_code, "
        strSQL = strSQL & "  @system_code, "
        strSQL = strSQL & "  @user_id, "
        strSQL = strSQL & "  @request_type, "
        strSQL = strSQL & "  @status, "
        strSQL = strSQL & "  @approver1_by, "
        strSQL = strSQL & "  @approver1_date, "
        strSQL = strSQL & "  @approver1_remark, "
        strSQL = strSQL & "  @approver2_by, "
        strSQL = strSQL & "  @approver2_date, "
        strSQL = strSQL & "  @approver2_remark, "
        strSQL = strSQL & "  @hodapprover_by, "
        strSQL = strSQL & "  @hodapprover_date, "
        strSQL = strSQL & "  @hodapprover_remark, "
        strSQL = strSQL & "  @effective_date, "
        strSQL = strSQL & "  @request_id, "
        strSQL = strSQL & "  @created_by, "
        strSQL = strSQL & "  getdate() "
        strSQL = strSQL & ") "


        sqlCmdApproval.CommandText = strSQL
        sqlCmdApproval.Parameters.Clear()
        sqlCmdApproval.Parameters.AddWithValue("@company_code", objApproval.Company_Code)
        sqlCmdApproval.Parameters.AddWithValue("@system_code", objApproval.System_Code)
        sqlCmdApproval.Parameters.AddWithValue("@user_id", objApproval.User_ID)
        sqlCmdApproval.Parameters.AddWithValue("@request_type", objApproval.Request_Type)
        sqlCmdApproval.Parameters.AddWithValue("@status", objApproval.Status)
        sqlCmdApproval.Parameters.AddWithValue("@approver1_by", objApproval.Approver1_By)
        sqlCmdApproval.Parameters.AddWithValue("@approver1_date", objApproval.Approver1_Date)
        sqlCmdApproval.Parameters.AddWithValue("@approver1_remark", objApproval.Approver1_Remark)
        sqlCmdApproval.Parameters.AddWithValue("@approver2_by", objApproval.Approver2_By)
        sqlCmdApproval.Parameters.AddWithValue("@approver2_date", objApproval.Approver2_Date)
        sqlCmdApproval.Parameters.AddWithValue("@approver2_remark", objApproval.Approver2_Remark)
        sqlCmdApproval.Parameters.AddWithValue("@hodapprover_by", objApproval.HODApprover_By)
        sqlCmdApproval.Parameters.AddWithValue("@hodapprover_date", objApproval.HODApprover_Date)
        sqlCmdApproval.Parameters.AddWithValue("@hodapprover_remark", objApproval.HODApprover_Remark)
        sqlCmdApproval.Parameters.AddWithValue("@created_by", objApproval.Created_By)
        sqlCmdApproval.Parameters.AddWithValue("@effective_date", IIf(rStrEffectiveDate = "", Format(Date.Now, GeneralManager.GetDateTimeFullFormatConfig), rStrEffectiveDate & " " & rStrEffectiveTime))
        sqlCmdApproval.Parameters.AddWithValue("@request_id", rStrRequestID)
        sqlCmdApproval.ExecuteNonQuery()

        strSQL = ""
        strSQL = strSQL & "Delete Approval_Head "
        strSQL = strSQL & "Where  (Unikey       = @unikey) and "
        strSQL = strSQL & "       (Company_Code = @company_code) "
        '------------------------------------------------------------------------------------------------
        sqlCmdApproval.CommandText = strSQL
        sqlCmdApproval.Parameters.Clear()
        sqlCmdApproval.Parameters.AddWithValue("@unikey", rLngUnikey)
        sqlCmdApproval.Parameters.AddWithValue("@company_code", rStrCompanyCode)
        sqlCmdApproval.ExecuteNonQuery()

      Else

        strSQL = ""
        strSQL = strSQL & "Insert Into History_Head ( "
        strSQL = strSQL & "  Unikey, "
        strSQL = strSQL & "  Company_Code, "
        strSQL = strSQL & "  System_Code, "
        strSQL = strSQL & "  User_ID, "
        strSQL = strSQL & "  Request_Type, "
        strSQL = strSQL & "  Status, "
        strSQL = strSQL & "  Approver1_By, "
        strSQL = strSQL & "  Approver1_Date, "
        strSQL = strSQL & "  Approver1_Remark, "

        strSQL = strSQL & "  HODApprover_By, "
        strSQL = strSQL & "  HODApprover_Date, "
        strSQL = strSQL & "  HODApprover_Remark, "
        strSQL = strSQL & "  Effective_Date, "
        strSQL = strSQL & "  Request_ID, "
        strSQL = strSQL & "  Created_By, "
        strSQL = strSQL & "  Creation_Date) "
        strSQL = strSQL & "Values ( "
        strSQL = strSQL & "  (Select IsNull(Max(Unikey) + 1, 1) From History_Head), "
        strSQL = strSQL & "  @company_code, "
        strSQL = strSQL & "  @system_code, "
        strSQL = strSQL & "  @user_id, "
        strSQL = strSQL & "  @request_type, "
        strSQL = strSQL & "  @status, "
        strSQL = strSQL & "  @approver1_by, "
        strSQL = strSQL & "  @approver1_date, "
        strSQL = strSQL & "  @approver1_remark, "

        strSQL = strSQL & "  @hodapprover_by, "
        strSQL = strSQL & "  @hodapprover_date, "
        strSQL = strSQL & "  @hodapprover_remark, "
        strSQL = strSQL & "  @effective_date, "
        strSQL = strSQL & "  @request_id, "
        strSQL = strSQL & "  @created_by, "
        strSQL = strSQL & "  getdate() "
        strSQL = strSQL & ") "


        sqlCmdApproval.CommandText = strSQL
        sqlCmdApproval.Parameters.Clear()
        sqlCmdApproval.Parameters.AddWithValue("@company_code", objApproval.Company_Code)
        sqlCmdApproval.Parameters.AddWithValue("@system_code", objApproval.System_Code)
        sqlCmdApproval.Parameters.AddWithValue("@user_id", objApproval.User_ID)
        sqlCmdApproval.Parameters.AddWithValue("@request_type", objApproval.Request_Type)
        sqlCmdApproval.Parameters.AddWithValue("@status", objApproval.Status)
        sqlCmdApproval.Parameters.AddWithValue("@approver1_by", objApproval.Approver1_By)
        sqlCmdApproval.Parameters.AddWithValue("@approver1_date", objApproval.Approver1_Date)
        sqlCmdApproval.Parameters.AddWithValue("@approver1_remark", objApproval.Approver1_Remark)

        sqlCmdApproval.Parameters.AddWithValue("@hodapprover_by", objApproval.HODApprover_By)
        sqlCmdApproval.Parameters.AddWithValue("@hodapprover_date", objApproval.HODApprover_Date)
        sqlCmdApproval.Parameters.AddWithValue("@hodapprover_remark", objApproval.HODApprover_Remark)
        sqlCmdApproval.Parameters.AddWithValue("@created_by", objApproval.Created_By)
        sqlCmdApproval.Parameters.AddWithValue("@effective_date", IIf(rStrEffectiveDate = "", Format(Date.Now, GeneralManager.GetDateTimeFullFormatConfig), rStrEffectiveDate & " " & rStrEffectiveTime))
        sqlCmdApproval.Parameters.AddWithValue("@request_id", rStrRequestID)
        sqlCmdApproval.ExecuteNonQuery()

        strSQL = ""
        strSQL = strSQL & "Delete Approval_Head "
        strSQL = strSQL & "Where  (Unikey       = @unikey) and "
        strSQL = strSQL & "       (Company_Code = @company_code) "
        '------------------------------------------------------------------------------------------------
        sqlCmdApproval.CommandText = strSQL
        sqlCmdApproval.Parameters.Clear()
        sqlCmdApproval.Parameters.AddWithValue("@unikey", rLngUnikey)
        sqlCmdApproval.Parameters.AddWithValue("@company_code", rStrCompanyCode)
        sqlCmdApproval.ExecuteNonQuery()

        blnCopyUser = True

      End If
      '------------------------------------------------------------------------------------------
      trnSQLApproval.Commit()


    Catch ex As SqlException
      trnSQLApproval.Rollback()
      rObjMessage.MsgCode = "InsertingHistory"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      trnSQLApproval.Dispose()
      conSQLApproval.Close()
      conSQLApproval.Dispose()
    End Try

  End Sub

  Public Shared Function GetUserList(ByVal rStrCompanyCode As String, ByVal rStrUserGroupID As String, ByRef rObjMessage As MessageObject) As DataSet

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
      strSQL = strSQL & " Where   (a.Company_Code = @company_code) and "
      strSQL = strSQL & "         (b.Group_Code like @usergroup_id) and "
      strSQL = strSQL & "         (a.Status = @status or @status is null) "
      strSQL = strSQL & " Order   By User_Name "

      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@usergroup_id", "%" & rStrUserGroupID & "%")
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

  Public Shared Function GetOutstandingRequests(ByVal rStrCompanyCode As String, ByVal rStrRequesterID As String, ByVal rStrSystemDesc As String, ByVal rStrSystemCompanyName As String, ByVal rStrUserID As String, ByVal rStrUserName As String, ByVal rStrRequestType As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of Approval)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds list of temporary user for each apps                             ---
    '-----------------------------------------------------------------------------------------

    Dim lstApproval As List(Of Approval) = New List(Of Approval)
    Dim objApproval As Approval = New Approval
    Dim objSystemAccess As SystemAccess
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim strEmployeeChecking As String = ""
    Dim lstSystemAccess As List(Of SystemAccess) = New List(Of SystemAccess)
    Dim lstSystemAccessResult As List(Of SystemAccess) = New List(Of SystemAccess)
    Dim strSQL As String = ""
    Dim i As Integer = 0
    Dim j As Integer = 0
    Dim blnFound As Boolean = False
    Dim lstEmployee As List(Of Employee) = New List(Of Employee)


    lstEmployee = EmployeeManager.GetEmployees("", "", "", "", "", rStrRequesterID, "", "", "", rObjMessage, "")

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()

    Try
      strEmployeeChecking = " @emp_id "
      If lstEmployee.Count > 0 Then

        For i = 0 To lstEmployee.Count - 1
          strEmployeeChecking = strEmployeeChecking & " , "
          strEmployeeChecking = strEmployeeChecking & " @emp_id" & i
        Next
      End If


      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "SELECT DISTINCT a.Company_Code, a.System_Code, a.System_Description, a.System_CompanyName, a.System_Owner, a.Template_URL, "
      strSQL = strSQL & "       a.Conn_ServerName, a.Conn_DatabaseName, a.Conn_UserID, a.Conn_Password, "
      strSQL = strSQL & "       a.Access_TableName, a.Access_UserIDField, a.Access_StatusField, a.Access_StatusInactiveValue, "
      strSQL = strSQL & "       a.Navigate_Url, a.UserID_Format, f.Description as UserID_Format_Desc, a.Remark, a.Status, b.Description as Status_Description, "
      strSQL = strSQL & "       a.Approver1_By, a.Approver2_By, a.ApprovalCondition_Code, e.Description as ApprovalCondition_Description, "
      strSQL = strSQL & "       a.Created_By ,c.User_Name as Created_ByName, a.Creation_Date, a.LastUpdated_By, "
      strSQL = strSQL & "       d.User_Name as LastUpdated_ByName, a.LastUpdated_Date "
      strSQL = strSQL & "From   Master_System as a "
      strSQL = strSQL & "         left join SYS_MasterStatus b on b.Code = a.Status and a.Company_Code = b.Company_Code "
      strSQL = strSQL & "         left join User_Head c on c.user_ID = a.Created_By and c.Company_Code = a.Company_Code "
      strSQL = strSQL & "         left join User_Head d on d.user_ID = a.LastUpdated_By and d.Company_Code = a.Company_Code "
      strSQL = strSQL & "         left join SYS_ApprovalCondition e ON e.Code = a.ApprovalCondition_Code and e.Company_Code = a.Company_Code "
      strSQL = strSQL & "         left join SYS_UserIDFormat f ON f.Code = a.UserID_Format and f.Company_Code = a.Company_Code "
      strSQL = strSQL & "         left join System_Dept g on g.Company_Code = a.Company_Code and g.System_Code = a.System_Code "
      strSQL = strSQL & "Where  (a.System_Description   like @system_description) and "
      strSQL = strSQL & "       (a.System_CompanyName like @system_companyname) and "
      strSQL = strSQL & "       (a.Status = @status or @status is null) and "
      'strSQL = strSQL & "       (g.OrgStruct_Code+g.Dept_Code = @orgstructdept_code or @orgstructdept_code is null) and "
      strSQL = strSQL & "       (a.Company_Code = @company_code) "
      strSQL = strSQL & "Order  By  a.System_Description "
      'strSQL = strSQL & "Order  By " & SystemAccessDB.GetServerTableSortBy(rStrSort) & " "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      If rStrSystemDesc Is Nothing Then rStrSystemDesc = ""
      sqlCmd.Parameters.AddWithValue("@system_description", "%" & rStrSystemDesc.Trim & "%")
      If rStrSystemCompanyName Is Nothing Then rStrSystemCompanyName = ""
      sqlCmd.Parameters.AddWithValue("@system_companyname", "%" & rStrSystemCompanyName.Trim & "%")
      sqlCmd.Parameters.AddWithValue("@status", GeneralManager.GetStatusActive)
      'If rStrOrgStructDeptCode Is Nothing Then rStrSystemCompanyName = ""
      'sqlCmd.Parameters.AddWithValue("@orgstructdept_code", IIf(rStrOrgStructDeptCode = "", DBNull.Value, rStrOrgStructDeptCode))
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objSystemAccess = New SystemAccess()
        objSystemAccess.Company_Code = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("Company_Code")))
        objSystemAccess.System_Code = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("System_Code")))
        objSystemAccess.System_Description = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("System_Description")))
        objSystemAccess.System_CompanyName = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("System_CompanyName")))

        objSystemAccess.Conn_ServerName = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("Conn_ServerName")))
        objSystemAccess.Conn_DatabaseName = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("Conn_DatabaseName")))
        objSystemAccess.Conn_UserId = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("Conn_UserID")))
        objSystemAccess.Conn_Password = HttpUtility.HtmlEncode(SystemAccessManager.GetPasswordDecryption(sqlReader.GetString(sqlReader.GetOrdinal("Conn_Password")), "SAM@ICOF."))

        objSystemAccess.Access_TableName = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("Access_TableName")))
        objSystemAccess.Access_UserIDField = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("Access_UserIDField")))
        objSystemAccess.Access_StatusField = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("Access_StatusField")))
        objSystemAccess.Access_StatusInactiveValue = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("Access_StatusInactiveValue")))

        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Remark")).Equals(DBNull.Value)) Then
          objSystemAccess.Remark = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("Remark")))
        End If

        objSystemAccess.Status = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("Status")))

        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Status_Description")).Equals(DBNull.Value)) Then
          objSystemAccess.Status_Description = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("Status_Description")))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("System_Owner")).Equals(DBNull.Value)) Then
          objSystemAccess.System_Owner = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("System_Owner")))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Template_URL")).Equals(DBNull.Value)) Then
          objSystemAccess.Template_URL = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("Template_URL")))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Navigate_Url")).Equals(DBNull.Value)) Then
          objSystemAccess.Navigate_Url = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("Navigate_Url")))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("UserID_Format")).Equals(DBNull.Value)) Then
          objSystemAccess.UserID_Format = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("UserID_Format")))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("UserID_Format_Desc")).Equals(DBNull.Value)) Then
          objSystemAccess.UserID_Format_Desc = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("UserID_Format_Desc")))
        Else
          objSystemAccess.UserID_Format_Desc = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("UserID_Format")))
        End If
        objSystemAccess.Created_By = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("Created_By")))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Created_ByName")).Equals(DBNull.Value)) Then
          objSystemAccess.Created_ByName = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("Created_ByName")))
        Else
          objSystemAccess.Created_ByName = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("Created_By")))
        End If

        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Creation_Date")).Equals(DBNull.Value)) Then
          objSystemAccess.Creation_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date")), GeneralManager.GetDateTimeReadOnlyFormatConfig)
        End If
        objSystemAccess.LastUpdated_By = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By")))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("LastUpdated_ByName")).Equals(DBNull.Value)) Then
          objSystemAccess.LastUpdated_ByName = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_ByName")))
        Else
          objSystemAccess.LastUpdated_ByName = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By")))
        End If

        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("LastUpdated_Date")).Equals(DBNull.Value)) Then
          objSystemAccess.LastUpdated_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("LastUpdated_Date")), GeneralManager.GetDateTimeReadOnlyFormatConfig)
        End If
        If (sqlReader.GetValue(sqlReader.GetOrdinal("ApprovalCondition_Code")).Equals(DBNull.Value)) Then
          objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval
        Else
          objSystemAccess.ApprovalCondition_Code = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("ApprovalCondition_Code")))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ApprovalCondition_Description")).Equals(DBNull.Value)) Then
          objSystemAccess.ApprovalCondition_Description = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("ApprovalCondition_Description")))
        End If

        lstSystemAccess.Add(objSystemAccess)
      End While
      sqlReader.Close()



      For i = 0 To lstSystemAccess.Count - 1

        objSystemAccess = lstSystemAccess.Item(i)
        'objSystemAccess.Conn_Status = GetUserLoginExists(rStrUserID, strOtherUserID, objSystemAccess)
        Dim strResult As String = "NOT FOUND"
        Dim conSQLTest As SqlConnection
        Dim strConnection As String = ""
        Dim sqlCmdTest As SqlCommand
        Dim strSQLTest As String = ""
        Dim sqlReaderTest As SqlDataReader
        strConnection = SystemAccessManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password)
        If SystemAccessManager.TestDatabaseConnection(objSystemAccess) = My.Resources.Caption_Failed Then Continue For
        conSQLTest = New SqlConnection(strConnection)

        conSQLTest.Open()

        sqlCmdTest = New SqlCommand()
        sqlCmdTest.Connection = conSQLTest

        If objSystemAccess.Navigate_Url.Contains("IFUNDUserBrowse.aspx") Then
          strSQLTest = ""
          strSQLTest = strSQLTest & " Select " & objSystemAccess.Access_UserIDField & " as UserID, " & objSystemAccess.Access_StatusField & ", FullName as UserName from " & objSystemAccess.Access_TableName & GeneralManager.GetTemporaryTable
          strSQLTest = strSQLTest & " Where (Ltrim(Rtrim(" & objSystemAccess.Access_UserIDField & ")) in (" & strEmployeeChecking & ") or Ltrim(Rtrim(Emp_ID)) in (" & strEmployeeChecking & ") ) and "
          strSQLTest = strSQLTest & "       (FullName like @employeename or @employeename is null)  and "
          strSQLTest = strSQLTest & "       (Ltrim(Rtrim(" & objSystemAccess.Access_UserIDField & ")) like @userid or @userid is null)   "
          'strSQLTest = strSQLTest & "       " & objSystemAccess.Access_StatusField & " <> @inactivestatus "

        ElseIf objSystemAccess.Navigate_Url.Contains("ACMSUserBrowse.aspx") Then
          strSQLTest = ""
          strSQLTest = strSQLTest & " Select " & objSystemAccess.Access_UserIDField & " as UserID, " & objSystemAccess.Access_StatusField & ", [Name] as UserName from " & objSystemAccess.Access_TableName & GeneralManager.GetTemporaryTable
          strSQLTest = strSQLTest & " Where (Ltrim(Rtrim(" & objSystemAccess.Access_UserIDField & ")) in (" & strEmployeeChecking & ") or Ltrim(Rtrim(Emp_ID)) in (" & strEmployeeChecking & ")) and "
          strSQLTest = strSQLTest & "       (Name like @employeename or @employeename is null) and "
          strSQLTest = strSQLTest & "       (Ltrim(Rtrim(" & objSystemAccess.Access_UserIDField & ")) like @userid or @userid is null)   "
          'strSQLTest = strSQLTest & "       " & objSystemAccess.Access_StatusField & " <> @inactivestatus "
        ElseIf objSystemAccess.Navigate_Url.Contains("CFSUserBrowse.aspx") Then
          strSQLTest = ""
          strSQLTest = strSQLTest & " Select " & objSystemAccess.Access_UserIDField & " as UserID, " & objSystemAccess.Access_StatusField & ", FullName as UserName from " & objSystemAccess.Access_TableName & GeneralManager.GetTemporaryTable
          strSQLTest = strSQLTest & " Where (Ltrim(Rtrim(" & objSystemAccess.Access_UserIDField & ")) in (" & strEmployeeChecking & ") or Ltrim(Rtrim(Emp_ID)) in (" & strEmployeeChecking & ") ) and "
          strSQLTest = strSQLTest & "       (FullName like @employeename or @employeename is null)  and "
          strSQLTest = strSQLTest & "       (Ltrim(Rtrim(" & objSystemAccess.Access_UserIDField & ")) like @userid or @userid is null)   "
          'strSQLTest = strSQLTest & "       " & objSystemAccess.Access_StatusField & " <> @inactivestatus "
        ElseIf objSystemAccess.Navigate_Url.Contains("CLSUserBrowse.aspx") Then
          strSQLTest = ""
          strSQLTest = strSQLTest & " Select " & objSystemAccess.Access_UserIDField & " as UserID, " & objSystemAccess.Access_StatusField & ", FullName as UserName from " & objSystemAccess.Access_TableName & GeneralManager.GetTemporaryTable
          strSQLTest = strSQLTest & " Where (Ltrim(Rtrim(" & objSystemAccess.Access_UserIDField & ")) in (" & strEmployeeChecking & ") or Ltrim(Rtrim(Emp_ID)) in (" & strEmployeeChecking & ") ) and "
          strSQLTest = strSQLTest & "       (FullName like @employeename or @employeename is null)  and "
          strSQLTest = strSQLTest & "       (Ltrim(Rtrim(" & objSystemAccess.Access_UserIDField & ")) like @userid or @userid is null)   "
          'strSQLTest = strSQLTest & "       " & objSystemAccess.Access_StatusField & " <> @inactivestatus "
        ElseIf objSystemAccess.Navigate_Url.Contains("CMSUserBrowse.aspx") Then
          strSQLTest = ""
          strSQLTest = strSQLTest & " Select " & objSystemAccess.Access_UserIDField & " as UserID, " & objSystemAccess.Access_StatusField & ", [Name] as UserName from " & objSystemAccess.Access_TableName & GeneralManager.GetTemporaryTable
          strSQLTest = strSQLTest & " Where (Ltrim(Rtrim(" & objSystemAccess.Access_UserIDField & ")) in (" & strEmployeeChecking & ") or Ltrim(Rtrim(Emp_ID)) in (" & strEmployeeChecking & ") ) and "
          strSQLTest = strSQLTest & "       (Name like @employeename or @employeename is null)  and "
          strSQLTest = strSQLTest & "       (Ltrim(Rtrim(" & objSystemAccess.Access_UserIDField & ")) like @userid or @userid is null)   "
          'strSQLTest = strSQLTest & "       " & objSystemAccess.Access_StatusField & " <> @inactivestatus "
        ElseIf objSystemAccess.Navigate_Url.Contains("ExternalUserBrowse.aspx") Then
          strSQLTest = ""
          strSQLTest = strSQLTest & " Select " & objSystemAccess.Access_UserIDField & " as UserID, " & objSystemAccess.Access_StatusField & ", User_Name as UserName from " & objSystemAccess.Access_TableName & GeneralManager.GetTemporaryTable
          strSQLTest = strSQLTest & " Where (Ltrim(Rtrim(" & objSystemAccess.Access_UserIDField & ")) in (" & strEmployeeChecking & ") or Ltrim(Rtrim(Emp_ID)) in (" & strEmployeeChecking & ")) and System_Code = @system_code and "
          strSQLTest = strSQLTest & "       (User_Name like @employeename or @employeename is null)  and "
          strSQLTest = strSQLTest & "       (Ltrim(Rtrim(" & objSystemAccess.Access_UserIDField & ")) like @userid or @userid is null)   "
          'strSQLTest = strSQLTest & "       " & objSystemAccess.Access_StatusField & " <> @inactivestatus "
        ElseIf objSystemAccess.Navigate_Url.Contains("FPSUserBrowse.aspx") Then
          strSQLTest = ""
          strSQLTest = strSQLTest & " Select " & objSystemAccess.Access_UserIDField & " as UserID, " & objSystemAccess.Access_StatusField & ", DisplayName as UserName from " & objSystemAccess.Access_TableName & GeneralManager.GetTemporaryTable
          strSQLTest = strSQLTest & " Where (Ltrim(Rtrim(" & objSystemAccess.Access_UserIDField & ")) in (" & strEmployeeChecking & ") or Ltrim(Rtrim(Emp_ID)) in (" & strEmployeeChecking & ") ) and "
          strSQLTest = strSQLTest & "       (DisplayName like @employeename or @employeename is null)  and "
          strSQLTest = strSQLTest & "       (Ltrim(Rtrim(" & objSystemAccess.Access_UserIDField & ")) like @userid or @userid is null)   "
          'strSQLTest = strSQLTest & "       " & objSystemAccess.Access_StatusField & " <> @inactivestatus "
        ElseIf objSystemAccess.Navigate_Url.Contains("ICPUserBrowse.aspx") Then
          strSQLTest = ""
          strSQLTest = strSQLTest & " Select " & objSystemAccess.Access_UserIDField & " as UserID, " & objSystemAccess.Access_StatusField & ", nvarcharName as UserName from " & objSystemAccess.Access_TableName & GeneralManager.GetTemporaryTable
          strSQLTest = strSQLTest & " Where (Ltrim(Rtrim(" & objSystemAccess.Access_UserIDField & ")) in (" & strEmployeeChecking & ") or Ltrim(Rtrim(Emp_ID)) in (" & strEmployeeChecking & ") ) and "
          strSQLTest = strSQLTest & "       (nvarcharName like @employeename or @employeename is null)  and "
          strSQLTest = strSQLTest & "       (Ltrim(Rtrim(" & objSystemAccess.Access_UserIDField & ")) like @userid or @userid is null)   "
          'strSQLTest = strSQLTest & "       " & objSystemAccess.Access_StatusField & " <> @inactivestatus "
        ElseIf objSystemAccess.Navigate_Url.Contains("RMIUserBrowse.aspx") Then
          strSQLTest = ""
          strSQLTest = strSQLTest & " Select " & objSystemAccess.Access_UserIDField & " as UserID, " & objSystemAccess.Access_StatusField & ", DisplayName as UserName from " & objSystemAccess.Access_TableName & GeneralManager.GetTemporaryTable
          strSQLTest = strSQLTest & " Where (Ltrim(Rtrim(" & objSystemAccess.Access_UserIDField & ")) in (" & strEmployeeChecking & ") or Ltrim(Rtrim(Emp_ID)) in (" & strEmployeeChecking & ") ) and "
          strSQLTest = strSQLTest & "       (DisplayName like @employeename or @employeename is null)  and "
          strSQLTest = strSQLTest & "       (Ltrim(Rtrim(" & objSystemAccess.Access_UserIDField & ")) like @userid or @userid is null)   "
          'strSQLTest = strSQLTest & "       " & objSystemAccess.Access_StatusField & " <> @inactivestatus "
        ElseIf objSystemAccess.Navigate_Url.Contains("StandardUserBrowse.aspx") Or objSystemAccess.Navigate_Url.Contains("ICTSUserBrowse.aspx") Then
          strSQLTest = ""
          strSQLTest = strSQLTest & " Select " & objSystemAccess.Access_UserIDField & " as UserID, " & objSystemAccess.Access_StatusField & ", User_Name as UserName from " & objSystemAccess.Access_TableName & GeneralManager.GetTemporaryTable
          strSQLTest = strSQLTest & " Where (Ltrim(Rtrim(" & objSystemAccess.Access_UserIDField & ")) in (" & strEmployeeChecking & ") or Ltrim(Rtrim(Emp_ID)) in (" & strEmployeeChecking & ") ) and "
          strSQLTest = strSQLTest & "       (User_Name like @employeename or @employeename is null)  and "
          strSQLTest = strSQLTest & "       (Ltrim(Rtrim(" & objSystemAccess.Access_UserIDField & ")) like @userid or @userid is null)   "
          'strSQLTest = strSQLTest & "       " & objSystemAccess.Access_StatusField & " <> @inactivestatus "
        ElseIf objSystemAccess.Navigate_Url.Contains("RCSUserBrowse.aspx") Then
          strSQLTest = ""
          strSQLTest = strSQLTest & " Select a.intUserID as UserID, a.ncharAccountName, a.nvarcharUserID, b.ncharEmployeeID, a." & objSystemAccess.Access_StatusField & ", ncharName as UserName, 'RCS' as AppType from tblUserM" & GeneralManager.GetTemporaryTable & " as a"
          strSQLTest = strSQLTest & "     inner join tblUserD" & GeneralManager.GetTemporaryTable & " as b on a.intUserID = b.intUserID "
          strSQLTest = strSQLTest & " Where (Ltrim(Rtrim(b.ncharEmployeeID)) in (" & strEmployeeChecking & ") ) and "
          strSQLTest = strSQLTest & "       (a.ncharName like @employeename or @employeename is null)  and "
          strSQLTest = strSQLTest & "       (Ltrim(Rtrim(b.ncharEmployeeID)) like @userid or @userid is null)   "
          'strSQLTest = strSQLTest & "       " & objSystemAccess.Access_StatusField & " <> @inactivestatus "
        ElseIf objSystemAccess.Navigate_Url.Contains("HDPUserBrowse.aspx") Then
          strSQLTest = ""
          strSQLTest = strSQLTest & " Select a.intRequesterID as UserID, c.ncharLoginName, b.ncharEmployeeID, a." & objSystemAccess.Access_StatusField & ", ncharRequesterName as UserName, 'USER' as AppType from tblRequesterM" & GeneralManager.GetTemporaryTable & " as a "
          strSQLTest = strSQLTest & "     inner join tblRequesterD" & GeneralManager.GetTemporaryTable & " as b on a.intRequesterID = b.intRequesterID "
          strSQLTest = strSQLTest & "     inner join tblRequesterLogin" & GeneralManager.GetTemporaryTable & " as c on a.intRequesterID = c.intRequesterID "
          strSQLTest = strSQLTest & " Where (Ltrim(Rtrim(b.ncharEmployeeID)) in (" & strEmployeeChecking & ") ) and "
          strSQLTest = strSQLTest & "       (a.ncharRequesterName like @employeename or @employeename is null)  and "
          strSQLTest = strSQLTest & "       (Ltrim(Rtrim(c.ncharLoginName)) like @userid or @userid is null)   "
          'strSQLTest = strSQLTest & "       " & objSystemAccess.Access_StatusField & " <> @inactivestatus "
          strSQLTest = strSQLTest & " UNION "
          strSQLTest = strSQLTest & " Select a.intTechnicianID as UserID, c.ncharTechnicianName, b.ncharEmployeeID, a." & objSystemAccess.Access_StatusField & ", ncharName as UserName, 'T' as AppType from tblTechnicianM" & GeneralManager.GetTemporaryTable & " as a "
          strSQLTest = strSQLTest & "     inner join tblTechnicianD" & GeneralManager.GetTemporaryTable & " as b on a.intTechnicianID = b.intTechnicianID "
          strSQLTest = strSQLTest & "     inner join tblTechnicianLogin" & GeneralManager.GetTemporaryTable & " as c on a.intTechnicianID = c.intTechnicianID "
          strSQLTest = strSQLTest & " Where (Ltrim(Rtrim(b.ncharEmployeeID)) in (" & strEmployeeChecking & ") ) and "
          strSQLTest = strSQLTest & "       (a.ncharName like @employeename or @employeename is null)  and "
          strSQLTest = strSQLTest & "       (Ltrim(Rtrim(c.ncharTechnicianName)) like @userid or @userid is null)   "
          'strSQLTest = strSQLTest & "       " & objSystemAccess.Access_StatusField & " <> @inactivestatus "
        End If

        sqlCmdTest.CommandText = strSQLTest
        sqlCmdTest.Parameters.Clear()
        sqlCmdTest.Parameters.AddWithValue("@system_code", objSystemAccess.System_Code)
        sqlCmdTest.Parameters.AddWithValue("@userid", IIf(rStrUserID = "", DBNull.Value, rStrUserID))
        sqlCmdTest.Parameters.AddWithValue("@employeename", "%" & rStrUserName & "%")
        sqlCmdTest.Parameters.AddWithValue("@inactivestatus", objSystemAccess.Access_StatusInactiveValue)
        sqlCmdTest.Parameters.AddWithValue("@emp_id", "____")
        If lstEmployee.Count > 0 Then
          For j = 0 To lstEmployee.Count - 1
            sqlCmdTest.Parameters.AddWithValue("@emp_id" & j, lstEmployee(j).Employee_ID)
          Next
        End If
        sqlReaderTest = sqlCmdTest.ExecuteReader()

        While sqlReaderTest.Read()
          objApproval = New Approval
          blnFound = True
          If Not (sqlReaderTest.GetValue(sqlReaderTest.GetOrdinal("UserID")).Equals(DBNull.Value)) Then
            If sqlReaderTest.GetDataTypeName(0) = "int" Then
              If sqlReaderTest.GetString(sqlReaderTest.GetOrdinal("AppType")) = "T" Then
                objSystemAccess.User_ID_Value = sqlReaderTest.GetString(sqlReaderTest.GetOrdinal("AppType")) & sqlReaderTest.GetInt32(sqlReaderTest.GetOrdinal("UserID"))
              Else
                objSystemAccess.User_ID_Value = sqlReaderTest.GetInt32(sqlReaderTest.GetOrdinal("UserID"))
              End If

            Else
              objSystemAccess.User_ID_Value = sqlReaderTest.GetString(sqlReaderTest.GetOrdinal("UserID"))
            End If
            objApproval = ApprovalManager.GetApprovalStatus(objSystemAccess.System_Code, objSystemAccess.User_ID_Value, rObjMessage)
            If objApproval.User_ID <> "" Then
              objApproval.Navigate_Url = objSystemAccess.Navigate_Url
            Else
              objApproval = New Approval
              objApproval.Unikey = 0
              objApproval.Company_Code = objSystemAccess.Company_Code
              objApproval.System_Code = objSystemAccess.System_Code
              objApproval.User_ID = objSystemAccess.User_ID_Value.Trim

              If Not (sqlReaderTest.GetValue(sqlReaderTest.GetOrdinal("UserName")).Equals(DBNull.Value)) Then
                objApproval.User_Name = sqlReaderTest.GetString(sqlReaderTest.GetOrdinal("UserName"))
              End If
              objApproval.System_Description = objSystemAccess.System_Description
              objApproval.Navigate_Url = objSystemAccess.Navigate_Url
              objApproval.Status_Desc = GeneralManager.GetWaitForActivation



            End If
            lstApproval.Add(objApproval)
          End If
          lstSystemAccessResult.Add(objSystemAccess)
        End While
        sqlReaderTest.Close()

        conSQLTest.Close()
        conSQLTest.Dispose()
      Next
    



    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingOutstandingRequests"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try



    Return lstApproval

  End Function

 
  'Public Shared Function GetOutstandingRequests(ByVal rStrCompanyCode As String, ByVal rStrRequesterID As String, ByVal rStrSystemDesc As String, ByVal rStrSystemCompanyName As String, ByVal rStrUserID As String, ByVal rStrUserName As String, ByVal rStrRequestType As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of Approval)

  '  '-----------------------------------------------------------------------------------------
  '  '---  1. This section binds list of temporary user for each apps                             ---
  '  '-----------------------------------------------------------------------------------------

  '  Dim objApproval As Approval
  '  Dim conSQL As SqlConnection
  '  Dim sqlCmd As SqlCommand
  '  Dim sqlReader As SqlDataReader
  '  Dim lstApproval As List(Of Approval) = New List(Of Approval)
  '  Dim strSQL As String = ""
  '  Dim strEmployeeChecking As String = ""
  '  Dim i As Integer = 0
  '  Dim lstEmployee As List(Of Employee) = New List(Of Employee)

  '  Dim objSystemAccess As SystemAccess


  '  lstEmployee = EmployeeManager.GetEmployees("", "", "", "", "", rStrRequesterID, "", "", rObjMessage, "")

  '  conSQL = New SqlConnection(GeneralManager.GetConnectionString())
  '  conSQL.Open()

  '  Try

  '    If lstEmployee.Count > 0 Then
  '      For i = 0 To lstEmployee.Count - 1
  '        If strEmployeeChecking = "" Then
  '          strEmployeeChecking = " AND a.User_ID in ( "
  '        Else
  '          strEmployeeChecking = strEmployeeChecking & " , "
  '        End If
  '        strEmployeeChecking = strEmployeeChecking & " @emp_id" & i
  '      Next
  '      strEmployeeChecking = strEmployeeChecking & " ) "
  '    End If

  '    sqlCmd = New SqlCommand()
  '    sqlCmd.Connection = conSQL

  '    '------------------------------------------------------------------------------------------------
  '    strSQL = ""
  '    strSQL = strSQL & "select DISTINCT a.Unikey, a.Company_Code, a.User_ID, a.User_Name, a.System_Code, b.System_Description , b.System_CompanyName, a.Request_Type, c.Description as Request_Type_Desc, a.Status, d.Description as Status_Desc, "
  '    strSQL = strSQL & "       a.Approver1_By, e.User_Name as Approver1_ByName, a.Approver1_Date, a.Approver1_Remark, a.Approver2_By, f.User_Name as Approver2_ByName, a.Approver2_Date, a.Approver2_Remark, b.Navigate_URL, "
  '    strSQL = strSQL & "       b.Approver1_By as Approver1, b.Approver2_By as Approver2, b.ApprovalCondition_Code "
  '    strSQL = strSQL & "From   Approval_Head a  "
  '    strSQL = strSQL & "         Left Join Master_System b ON a.Company_Code = b.Company_Code AND a.System_Code = b.System_Code "
  '    strSQL = strSQL & "         Left Join SYS_RequestType c ON a.Company_Code = c.Company_Code AND a.Request_Type = c.Code "
  '    strSQL = strSQL & "         Left Join SYS_ApprovalStatus d ON d.Company_Code = a.Company_Code and d.Code = a.Status  "
  '    strSQL = strSQL & "         Left Join User_Head e ON e.Company_Code = a.Company_Code AND e.User_ID = a.Approver1_By "
  '    strSQL = strSQL & "         Left Join User_Head f ON f.Company_Code = a.Company_Code AND f.User_ID = a.Approver2_By "
  '    strSQL = strSQL & "         Left Join Requester_Delegation g ON g.Company_Code = a.Company_Code and g.Requester_ID = a.Created_By and g.Delegatee_ID = @created_by and  (convert(varchar,g.Delegate_Period_From,112)  <= convert(varchar,GETDATE(),112) ) and  (convert(varchar,g.Delegate_Period_To,112)  >= convert(varchar,GETDATE(),112) )  "
  '    strSQL = strSQL & "Where  a.Company_Code = @company_code and "
  '    strSQL = strSQL & "       (a.User_ID = @user_id or @user_id is null) and "
  '    strSQL = strSQL & "       (a.User_Name like @user_name or @user_name is null) and "
  '    strSQL = strSQL & "       (b.System_Description like @system_desc or @system_desc is null) and "
  '    strSQL = strSQL & "       (b.System_CompanyName like @system_company_name or @system_company_name is null) and "
  '    strSQL = strSQL & "       (a.Request_Type like @request_type or @request_type is null)  "
  '    strSQL = strSQL & "        " & strEmployeeChecking
  '    'strSQL = strSQL & "       (a.Created_By like @created_by or @created_by is null) "
  '    strSQL = strSQL & "       ((a.Created_By = @created_by or g.Delegatee_ID is not null ) or @created_by is null) "
  '    strSQL = strSQL & "Order  By " & ApprovalDB.GetApprovalTableSortBy(rStrSort) & " "
  '    '------------------------------------------------------------------------------------------------

  '    sqlCmd.CommandText = strSQL
  '    sqlCmd.Parameters.Clear()
  '    sqlCmd.Parameters.AddWithValue("@created_by", rStrRequesterID)
  '    sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
  '    sqlCmd.Parameters.AddWithValue("@user_id", IIf(rStrUserID = "", DBNull.Value, rStrUserID))
  '    sqlCmd.Parameters.AddWithValue("@user_name", IIf(rStrUserName = "", DBNull.Value, "%" & rStrUserName & "%"))
  '    sqlCmd.Parameters.AddWithValue("@system_desc", IIf(rStrSystemDesc = "", DBNull.Value, "%" & rStrSystemDesc & "%"))
  '    sqlCmd.Parameters.AddWithValue("@system_company_name", IIf(rStrSystemCompanyName = "", DBNull.Value, "%" & rStrSystemCompanyName & "%"))
  '    sqlCmd.Parameters.AddWithValue("@request_type", IIf(rStrRequestType = "", DBNull.Value, "%" & rStrRequestType & "%"))

  '    If lstEmployee.Count > 0 Then
  '      For i = 0 To lstEmployee.Count - 1
  '        sqlCmd.Parameters.AddWithValue("@emp_id" & i, lstEmployee(i).Employee_ID)
  '      Next
  '    End If
  '    sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

  '    While sqlReader.Read()
  '      objApproval = New Approval()

  '      objApproval.Unikey = sqlReader.GetInt64(sqlReader.GetOrdinal("Unikey"))
  '      objApproval.Company_Code = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("Company_Code")))
  '      objApproval.System_Code = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("System_Code")))
  '      objApproval.User_ID = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("User_ID")))
  '      objApproval.User_Name = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("User_Name")))
  '      If Not (sqlReader.GetValue(sqlReader.GetOrdinal("System_Description")).Equals(DBNull.Value)) Then
  '        objApproval.System_Description = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("System_Description")))
  '      End If
  '      If Not (sqlReader.GetValue(sqlReader.GetOrdinal("System_CompanyName")).Equals(DBNull.Value)) Then
  '        objApproval.System_CompanyName = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("System_CompanyName")))
  '      End If
  '      objApproval.Request_Type = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("Request_Type")))
  '      If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Request_Type_Desc")).Equals(DBNull.Value)) Then
  '        objApproval.Request_Type_Desc = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("Request_Type_Desc")))
  '      End If
  '      objApproval.Status = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("Status")))
  '      If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Status_Desc")).Equals(DBNull.Value)) Then
  '        objApproval.Status_Desc = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("Status_Desc")))
  '      End If
  '      If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver1_By")).Equals(DBNull.Value)) Then
  '        objApproval.Approver1_By = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("Approver1_By")))
  '      End If
  '      If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver1_ByName")).Equals(DBNull.Value)) Then
  '        objApproval.Approver1_ByName = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("Approver1_ByName")))
  '      End If
  '      If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver1_Date")).Equals(DBNull.Value)) Then
  '        objApproval.Approver1_Date = HttpUtility.HtmlEncode(Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Approver1_Date")), GeneralManager.GetDateTimeReadOnlyFormatConfig))
  '      End If
  '      If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver1_Remark")).Equals(DBNull.Value)) Then
  '        objApproval.Approver1_Remark = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("Approver1_Remark")))
  '      End If
  '      If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver2_By")).Equals(DBNull.Value)) Then
  '        objApproval.Approver2_By = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("Approver2_By")))
  '      End If
  '      If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver2_ByName")).Equals(DBNull.Value)) Then
  '        objApproval.Approver2_ByName = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("Approver2_ByName")))
  '      End If
  '      If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver2_Date")).Equals(DBNull.Value)) Then
  '        objApproval.Approver2_Date = HttpUtility.HtmlEncode(Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Approver2_Date")), GeneralManager.GetDateTimeReadOnlyFormatConfig))
  '      End If
  '      If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver2_Remark")).Equals(DBNull.Value)) Then
  '        objApproval.Approver2_Remark = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("Approver2_Remark")))
  '      End If
  '      If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Navigate_URL")).Equals(DBNull.Value)) Then
  '        objApproval.Navigate_Url = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("Navigate_URL")))
  '      End If
  '      If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver1")).Equals(DBNull.Value)) Then
  '        objApproval.Approver1_ID = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("Approver1")))
  '      End If
  '      If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver2")).Equals(DBNull.Value)) Then
  '        objApproval.Approver2_ID = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("Approver2")))
  '      End If

  '      If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ApprovalCondition_Code")).Equals(DBNull.Value)) Then
  '        objApproval.Approval_Condition_Code = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("ApprovalCondition_Code")))
  '      End If

  '      lstApproval.Add(objApproval)
  '    End While
  '    sqlReader.Close()


  '  Catch ex As SqlException
  '    rObjMessage.MsgCode = "GettingOutstandingRequests"
  '    rObjMessage.MsgType = "E"
  '    rObjMessage.MsgNumber = ex.Number
  '    Throw
  '  Finally
  '    conSQL.Close()
  '    conSQL.Dispose()
  '  End Try

  '  Return lstApproval

  'End Function


#End Region


#Region "Public Functions (Approval Item)"

  Public Shared Function GetApprovalItem(ByVal rStrCompanyCode As String, ByVal rStrRequestSysNo As String, ByVal rStrSystemCode As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject) As Approval 'ok

    '-----------------------------------------------------------------------------------------
    '---  1. This section bind users records.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim objApproval As New Approval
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
      strSQL = strSQL & "select a.Unikey, a.Company_Code, a.User_ID, a.User_Name, a.System_Code as System_Code, b.Request_RefNo as System_Description , '' as System_CompanyName, '' as System_Owner, a.Request_Type, c.Description as Request_Type_Desc, a.Status, d.Description as Status_Desc, "
      strSQL = strSQL & "       a.Approver1_By, e.User_Name as Approver1_ByName, a.Approver1_Date, a.Approver1_Remark, a.Approver2_By, f.User_Name as Approver2_ByName, a.Approver2_Date, a.Approver2_Remark, '' as Navigate_URL, "
      strSQL = strSQL & "       a.HODApprover_By, m.User_Name as HODApprover_ByName, a.HODApprover_Date, a.HODApprover_Remark, "
      strSQL = strSQL & "       i.User_ID as Approver1, '' as Approver2, g.Delegatee_ID as Delegatee1, '' as Delegatee2, '" & GeneralManager.GetConditionTwoLevelAnd & "' as ApprovalCondition_Code, a.Request_SysNo, a.Created_By, a.Creation_Date "

      strSQL = strSQL & "From   Approval_Head a "
      strSQL = strSQL & "         Left Join Request_Item_Head b ON a.Company_Code = b.Company_Code AND a.Request_SysNo = b.Request_SysNo "
      strSQL = strSQL & "         Left Join Item_Head n on n.Company_Code = a.Company_Code and n.Code = a.System_Code "
      strSQL = strSQL & "         Left Join ItemApprovalMgt_Detail i on i.Company_Code = b.Company_Code AND i.ItemApprovalMgt_Code = n.ItemApprovalMgt_Code "
      strSQL = strSQL & "         Left Join SYS_RequestType c on a.Company_Code = c.Company_Code and a.Request_Type = c.Code "
      strSQL = strSQL & "         Left Join SYS_ApprovalStatus d on d.Company_Code = a.Company_Code and d.Code = a.Status  "
      strSQL = strSQL & "         Left Join User_Head e on e.Company_Code = a.Company_Code and e.User_ID = a.Approver1_By "
      strSQL = strSQL & "         Left Join User_Head f on f.Company_Code = a.Company_Code and f.User_ID = a.Approver2_By "
      strSQL = strSQL & "         Left Join User_Head m on m.Company_Code = a.Company_Code and m.User_ID = a.HODApprover_By "
      strSQL = strSQL & "         Left Join Approval_Delegation g on g.Company_Code = b.Company_Code and g.Approver_ID = a.Approver1_By and g.Delegatee_ID = @current_user_id and convert(varchar, GETDATE(), 101) between convert( varchar, g.Delegate_Period_From , 101) and convert( varchar,g.Delegate_Period_To, 101) "
      strSQL = strSQL & "         Left Join Approval_Delegation h on h.Company_Code = b.Company_Code and h.Approver_ID = a.Approver2_By and h.Delegatee_ID = @current_user_id and convert(varchar, GETDATE(), 101) between convert( varchar, h.Delegate_Period_From , 101) and convert( varchar,h.Delegate_Period_To, 101) "
      strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
      strSQL = strSQL & "       (a.Request_SysNo = @request_sysno or @request_sysno is null) and "
      strSQL = strSQL & "       (a.User_ID = @user_id) and "
      strSQL = strSQL & "       (a.System_Code = @system_code) "

      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rStrCompanyCode
      sqlCmd.Parameters.Add("@request_sysno", SqlDbType.VarChar).Value = IIf(rStrRequestSysNo = "", DBNull.Value, rStrRequestSysNo)
      sqlCmd.Parameters.Add("@user_id", SqlDbType.VarChar).Value = rStrUserID
      sqlCmd.Parameters.Add("@current_user_id", SqlDbType.VarChar).Value = GeneralManager.GetCurrentUserID
      sqlCmd.Parameters.Add("@system_code", SqlDbType.VarChar).Value = rStrSystemCode
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objApproval = New Approval()
        objApproval.Unikey = sqlReader.GetInt64(sqlReader.GetOrdinal("Unikey"))
        objApproval.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
        objApproval.System_Code = sqlReader.GetString(sqlReader.GetOrdinal("System_Code"))
        objApproval.User_ID = sqlReader.GetString(sqlReader.GetOrdinal("User_ID"))
        objApproval.User_Name = sqlReader.GetString(sqlReader.GetOrdinal("User_Name"))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("System_Description")).Equals(DBNull.Value)) Then
          objApproval.System_Description = sqlReader.GetString(sqlReader.GetOrdinal("System_Description"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("System_CompanyName")).Equals(DBNull.Value)) Then
          objApproval.System_CompanyName = sqlReader.GetString(sqlReader.GetOrdinal("System_CompanyName"))
        End If
        objApproval.Request_Type = sqlReader.GetString(sqlReader.GetOrdinal("Request_Type"))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Request_Type_Desc")).Equals(DBNull.Value)) Then
          objApproval.Request_Type_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Request_Type_Desc"))
        End If
        objApproval.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Status_Desc")).Equals(DBNull.Value)) Then
          objApproval.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Status_Desc"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver1_By")).Equals(DBNull.Value)) Then
          objApproval.Approver1_By = sqlReader.GetString(sqlReader.GetOrdinal("Approver1_By"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver1_ByName")).Equals(DBNull.Value)) Then
          objApproval.Approver1_ByName = sqlReader.GetString(sqlReader.GetOrdinal("Approver1_ByName"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver1_Date")).Equals(DBNull.Value)) Then
          objApproval.Approver1_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Approver1_Date")), GeneralManager.GetDateTimeFullFormatConfig)
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver1_Remark")).Equals(DBNull.Value)) Then
          objApproval.Approver1_Remark = sqlReader.GetString(sqlReader.GetOrdinal("Approver1_Remark"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver2_By")).Equals(DBNull.Value)) Then
          objApproval.Approver2_By = sqlReader.GetString(sqlReader.GetOrdinal("Approver2_By"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver2_ByName")).Equals(DBNull.Value)) Then
          objApproval.Approver2_ByName = sqlReader.GetString(sqlReader.GetOrdinal("Approver2_ByName"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver2_Date")).Equals(DBNull.Value)) Then
          objApproval.Approver2_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Approver2_Date")), GeneralManager.GetDateTimeFullFormatConfig)
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver2_Remark")).Equals(DBNull.Value)) Then
          objApproval.Approver2_Remark = sqlReader.GetString(sqlReader.GetOrdinal("Approver2_Remark"))
        End If
        
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("HODApprover_By")).Equals(DBNull.Value)) Then
          objApproval.HODApprover_By = sqlReader.GetString(sqlReader.GetOrdinal("HODApprover_By"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("HODApprover_ByName")).Equals(DBNull.Value)) Then
          objApproval.HODApprover_ByName = sqlReader.GetString(sqlReader.GetOrdinal("HODApprover_ByName"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("HODApprover_Date")).Equals(DBNull.Value)) Then
          objApproval.HODApprover_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("HODApprover_Date")), GeneralManager.GetDateTimeFullFormatConfig)
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("HODApprover_Remark")).Equals(DBNull.Value)) Then
          objApproval.HODApprover_Remark = sqlReader.GetString(sqlReader.GetOrdinal("HODApprover_Remark"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Navigate_URL")).Equals(DBNull.Value)) Then
          objApproval.Navigate_Url = sqlReader.GetString(sqlReader.GetOrdinal("Navigate_URL"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver1")).Equals(DBNull.Value)) Then
          objApproval.Approver1_ID = sqlReader.GetString(sqlReader.GetOrdinal("Approver1"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver2")).Equals(DBNull.Value)) Then
          objApproval.Approver2_ID = sqlReader.GetString(sqlReader.GetOrdinal("Approver2"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Delegatee1")).Equals(DBNull.Value)) Then
          objApproval.Delegatee1_ID = sqlReader.GetString(sqlReader.GetOrdinal("Delegatee1"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Delegatee2")).Equals(DBNull.Value)) Then
          objApproval.Delegatee2_ID = sqlReader.GetString(sqlReader.GetOrdinal("Delegatee2"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ApprovalCondition_Code")).Equals(DBNull.Value)) Then
          objApproval.Approval_Condition_Code = sqlReader.GetString(sqlReader.GetOrdinal("ApprovalCondition_Code"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Created_By")).Equals(DBNull.Value)) Then
          objApproval.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Request_SysNo")).Equals(DBNull.Value)) Then
          objApproval.Request_ID = sqlReader.GetString(sqlReader.GetOrdinal("Request_SysNo"))
        End If
      End While
      sqlReader.Close()
    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingApprovalItem"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return objApproval

  End Function

  Public Shared Function GetApprovalItems(ByVal rStrCompanyCode As String, ByVal rStrRequestSysNo As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject) As List(Of Approval) 'ok

    '-----------------------------------------------------------------------------------------
    '---  1. This section bind users records.                                            ---
    '-----------------------------------------------------------------------------------------
    Dim lstApproval As List(Of Approval) = New List(Of Approval)
    Dim objApproval As New Approval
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
      strSQL = strSQL & "select a.Unikey, a.Company_Code, a.User_ID, a.User_Name, a.System_Code as System_Code, b.Request_RefNo as System_Description , '' as System_CompanyName, l.Description as System_Owner, a.Request_Type, c.Description as Request_Type_Desc, a.Status, d.Description as Status_Desc, "
      strSQL = strSQL & "       a.Approver1_By, e.User_Name as Approver1_ByName, a.Approver1_Date, a.Approver1_Remark, a.Approver2_By, f.User_Name as Approver2_ByName, a.Approver2_Date, a.Approver2_Remark, '' as Navigate_URL, "
      strSQL = strSQL & "       a.HODApprover_By, m.User_Name as HODApprover_ByName, a.HODApprover_Date, a.HODApprover_Remark, "
      strSQL = strSQL & "       q.HOD_ID as HODApprover, r.Delegatee_ID as HODDelegatee, "
      strSQL = strSQL & "       i.User_ID as Approver1, '' as Approver2, g.Delegatee_ID as Delegatee1, '' as Delegatee2, '" & GeneralManager.GetConditionTwoLevelAnd & "' as ApprovalCondition_Code, a.Request_SysNo, a.Created_By, a.Creation_Date "
      strSQL = strSQL & "From   Approval_Head a "
      strSQL = strSQL & "         Left Join Request_Item_Head b ON a.Company_Code = b.Company_Code AND a.Request_SysNo = b.Request_SysNo "
      strSQL = strSQL & "         Left Join Item_Head n on n.Company_Code = a.Company_Code and n.Code = a.System_Code "
      strSQL = strSQL & "         Left Join ItemApprovalMgt_Detail i on i.Company_Code = b.Company_Code AND i.ItemApprovalMgt_Code = n.ItemApprovalMgt_Code "
      strSQL = strSQL & "         Left Join SYS_RequestType c on a.Company_Code = c.Company_Code and a.Request_Type = c.Code "
      strSQL = strSQL & "         Left Join SYS_ApprovalStatus d on d.Company_Code = a.Company_Code and d.Code = a.Status  "
      strSQL = strSQL & "         Left Join User_Head e on e.Company_Code = a.Company_Code and e.User_ID = a.Approver1_By "
      strSQL = strSQL & "         Left Join User_Head f on f.Company_Code = a.Company_Code and f.User_ID = a.Approver2_By "
      strSQL = strSQL & "         Left Join User_Head m on m.Company_Code = a.Company_Code and m.User_ID = a.HODApprover_By "
      strSQL = strSQL & "         Left Join Approval_Delegation g ON g.Company_Code = b.Company_Code AND g.Approver_ID = i.User_ID and g.Delegatee_ID = @current_user_id and convert(varchar, GETDATE(), 112) between convert( varchar, g.Delegate_Period_From , 112) and convert( varchar,g.Delegate_Period_To, 112)  "
      strSQL = strSQL & "         Left Join Master_ItemCategory k ON k.Company_Code = b.Company_Code AND n.ItemCategory_Code = k.Code "
      strSQL = strSQL & "         Left Join SYS_ItemProvider l ON l.Company_Code = k.Company_Code AND l.Code = k.ItemProvider_Code "
      strSQL = strSQL & "         Left Join Employee_Head q on q.Company_Code = a.Company_Code and q.Emp_ID = a.User_ID "
      strSQL = strSQL & "         Left Join Approval_Delegation r ON r.Company_Code = q.Company_Code and r.Approver_ID = q.HOD_ID and r.Delegatee_ID = @current_user_id and convert(varchar, GETDATE(), 112) between convert( varchar, r.Delegate_Period_From , 112) and convert( varchar,r.Delegate_Period_To, 112) "
      strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
      strSQL = strSQL & "       (a.Request_SysNo = @request_sysno or @request_sysno is null) and "
      strSQL = strSQL & "       (a.User_ID = @user_id) " 'and "
      'strSQL = strSQL & "       (i.User_ID = @current_user_id) "

      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rStrCompanyCode
      sqlCmd.Parameters.Add("@request_sysno", SqlDbType.VarChar).Value = IIf(rStrRequestSysNo = "", DBNull.Value, rStrRequestSysNo)
      sqlCmd.Parameters.Add("@user_id", SqlDbType.VarChar).Value = rStrUserID
      sqlCmd.Parameters.Add("@current_user_id", SqlDbType.VarChar).Value = GeneralManager.GetCurrentUserID
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objApproval = New Approval()
        objApproval.Unikey = sqlReader.GetInt64(sqlReader.GetOrdinal("Unikey"))
        objApproval.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
        objApproval.System_Code = sqlReader.GetString(sqlReader.GetOrdinal("System_Code"))
        objApproval.User_ID = sqlReader.GetString(sqlReader.GetOrdinal("User_ID"))
        objApproval.User_Name = sqlReader.GetString(sqlReader.GetOrdinal("User_Name"))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("System_Description")).Equals(DBNull.Value)) Then
          objApproval.System_Description = sqlReader.GetString(sqlReader.GetOrdinal("System_Description"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("System_CompanyName")).Equals(DBNull.Value)) Then
          objApproval.System_CompanyName = sqlReader.GetString(sqlReader.GetOrdinal("System_CompanyName"))
        End If
        objApproval.Request_Type = sqlReader.GetString(sqlReader.GetOrdinal("Request_Type"))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Request_Type_Desc")).Equals(DBNull.Value)) Then
          objApproval.Request_Type_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Request_Type_Desc"))
        End If
        objApproval.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Status_Desc")).Equals(DBNull.Value)) Then
          objApproval.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Status_Desc"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver1_By")).Equals(DBNull.Value)) Then
          objApproval.Approver1_By = sqlReader.GetString(sqlReader.GetOrdinal("Approver1_By"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver1_ByName")).Equals(DBNull.Value)) Then
          objApproval.Approver1_ByName = sqlReader.GetString(sqlReader.GetOrdinal("Approver1_ByName"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver1_Date")).Equals(DBNull.Value)) Then
          objApproval.Approver1_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Approver1_Date")), GeneralManager.GetDateTimeFullFormatConfig)
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver1_Remark")).Equals(DBNull.Value)) Then
          objApproval.Approver1_Remark = sqlReader.GetString(sqlReader.GetOrdinal("Approver1_Remark"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver2_By")).Equals(DBNull.Value)) Then
          objApproval.Approver2_By = sqlReader.GetString(sqlReader.GetOrdinal("Approver2_By"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver2_ByName")).Equals(DBNull.Value)) Then
          objApproval.Approver2_ByName = sqlReader.GetString(sqlReader.GetOrdinal("Approver2_ByName"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver2_Date")).Equals(DBNull.Value)) Then
          objApproval.Approver2_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Approver2_Date")), GeneralManager.GetDateTimeFullFormatConfig)
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver2_Remark")).Equals(DBNull.Value)) Then
          objApproval.Approver2_Remark = sqlReader.GetString(sqlReader.GetOrdinal("Approver2_Remark"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("HODApprover_By")).Equals(DBNull.Value)) Then
          objApproval.HODApprover_By = sqlReader.GetString(sqlReader.GetOrdinal("HODApprover_By"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("HODApprover_ByName")).Equals(DBNull.Value)) Then
          objApproval.Approver1_ByName = sqlReader.GetString(sqlReader.GetOrdinal("HODApprover_ByName"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("HODApprover_Date")).Equals(DBNull.Value)) Then
          objApproval.Approver1_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("HODApprover_Date")), GeneralManager.GetDateTimeFullFormatConfig)
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("HODApprover_Remark")).Equals(DBNull.Value)) Then
          objApproval.Approver1_Remark = sqlReader.GetString(sqlReader.GetOrdinal("HODApprover_Remark"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Navigate_URL")).Equals(DBNull.Value)) Then
          objApproval.Navigate_Url = sqlReader.GetString(sqlReader.GetOrdinal("Navigate_URL"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("HODApprover")).Equals(DBNull.Value)) Then
          objApproval.HODApprover_ID = sqlReader.GetString(sqlReader.GetOrdinal("HODApprover"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("HODDelegatee")).Equals(DBNull.Value)) Then
          objApproval.HODDelegatee_ID = sqlReader.GetString(sqlReader.GetOrdinal("HODDelegatee"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver1")).Equals(DBNull.Value)) Then
          objApproval.Approver1_ID = sqlReader.GetString(sqlReader.GetOrdinal("Approver1"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver2")).Equals(DBNull.Value)) Then
          objApproval.Approver2_ID = sqlReader.GetString(sqlReader.GetOrdinal("Approver2"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Delegatee1")).Equals(DBNull.Value)) Then
          objApproval.Delegatee1_ID = sqlReader.GetString(sqlReader.GetOrdinal("Delegatee1"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Delegatee2")).Equals(DBNull.Value)) Then
          objApproval.Delegatee2_ID = sqlReader.GetString(sqlReader.GetOrdinal("Delegatee2"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ApprovalCondition_Code")).Equals(DBNull.Value)) Then
          objApproval.Approval_Condition_Code = sqlReader.GetString(sqlReader.GetOrdinal("ApprovalCondition_Code"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Created_By")).Equals(DBNull.Value)) Then
          objApproval.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Request_SysNo")).Equals(DBNull.Value)) Then
          objApproval.Request_ID = sqlReader.GetString(sqlReader.GetOrdinal("Request_SysNo"))
        End If
        lstApproval.Add(objApproval)
      End While
      sqlReader.Close()
    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingApprovalItems"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return lstApproval

  End Function

  Public Shared Function GetApprovalItemStatus(ByVal rStrCompanyCode As String, ByVal rStrRequestSysNo As String, ByVal rStrSystemCode As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject) As Approval 'ok

    '-----------------------------------------------------------------------------------------
    '---  1. This section bind users records.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim objApproval As New Approval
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
      strSQL = strSQL & "select a.Unikey, a.Company_Code, a.User_ID, a.User_Name, a.System_Code, b.System_Description , b.System_CompanyName, a.Request_SysNo, "
      strSQL = strSQL & "       a.Request_Type, h.Description as Request_Type_Desc, a.Status, d.Description as Status_Desc, "
      strSQL = strSQL & "       a.Created_By, g.User_Name as Created_ByName ,"
      strSQL = strSQL & "       a.HODApprover_By, i.User_Name as HODApprover_ByName, a.HODApprover_Date, a.HODApprover_Remark, "
      strSQL = strSQL & "       a.Approver1_By, e.User_Name as Approver1_ByName, a.Approver1_Date, a.Approver1_Remark, a.Approver2_By, f.User_Name as Approver2_ByName, a.Approver2_Date, a.Approver2_Remark "
      strSQL = strSQL & "From   Approval_Head a "
      strSQL = strSQL & "         Left Join Master_System b on a.Company_Code = b.Company_Code and a.System_Code = b.System_Code "
      strSQL = strSQL & "         Left Join SYS_ApprovalStatus d on d.Company_Code = a.Company_Code and d.Code = a.Status  "
      strSQL = strSQL & "         Left Join User_Head e on e.Company_Code = a.Company_Code and e.User_ID = a.Approver1_By "
      strSQL = strSQL & "         Left Join User_Head f on f.Company_Code = a.Company_Code and f.User_ID = a.Approver2_By "
      strSQL = strSQL & "         Left Join User_Head g on g.Company_Code = a.Company_Code and g.User_ID = a.Created_By "
      strSQL = strSQL & "         Left Join User_Head i on i.Company_Code = a.Company_Code and i.User_ID = a.HODApprover_By "
      strSQL = strSQL & "         Left Join SYS_RequestType h on a.Company_Code = h.Company_Code and a.Request_Type = h.Code "
      strSQL = strSQL & "Where  (a.System_Code = @system_code or @system_code is null) and "
      strSQL = strSQL & "       (a.Company_Code = @company_code) and "
      strSQL = strSQL & "       (a.Request_SysNo = @request_sysno or @request_sysno is null) and "
      strSQL = strSQL & "       (a.User_ID = @user_id) "

      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.Add("@request_sysno", SqlDbType.VarChar).Value = IIf(rStrRequestSysNo = "", DBNull.Value, rStrRequestSysNo)
      sqlCmd.Parameters.Add("@system_code", SqlDbType.VarChar).Value = IIf(rStrSystemCode = "", DBNull.Value, rStrSystemCode)
      sqlCmd.Parameters.Add("@user_id", SqlDbType.VarChar).Value = rStrUserID
      sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rStrCompanyCode

      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objApproval = New Approval()
        objApproval.Unikey = sqlReader.GetInt64(sqlReader.GetOrdinal("Unikey"))
        objApproval.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
        objApproval.System_Code = sqlReader.GetString(sqlReader.GetOrdinal("System_Code"))
        objApproval.User_ID = sqlReader.GetString(sqlReader.GetOrdinal("User_ID"))
        objApproval.User_Name = sqlReader.GetString(sqlReader.GetOrdinal("User_Name"))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("System_Description")).Equals(DBNull.Value)) Then
          objApproval.System_Description = sqlReader.GetString(sqlReader.GetOrdinal("System_Description"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("System_CompanyName")).Equals(DBNull.Value)) Then
          objApproval.System_CompanyName = sqlReader.GetString(sqlReader.GetOrdinal("System_CompanyName"))
        End If
        objApproval.Request_Type = sqlReader.GetString(sqlReader.GetOrdinal("Request_Type"))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Request_Type_Desc")).Equals(DBNull.Value)) Then
          objApproval.Request_Type_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Request_Type_Desc"))
        End If
        objApproval.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Status_Desc")).Equals(DBNull.Value)) Then
          objApproval.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Status_Desc"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Created_By")).Equals(DBNull.Value)) Then
          objApproval.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Created_ByName")).Equals(DBNull.Value)) Then
          objApproval.Created_ByName = sqlReader.GetString(sqlReader.GetOrdinal("Created_ByName"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver1_By")).Equals(DBNull.Value)) Then
          objApproval.Approver1_By = sqlReader.GetString(sqlReader.GetOrdinal("Approver1_By"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver1_ByName")).Equals(DBNull.Value)) Then
          objApproval.Approver1_ByName = sqlReader.GetString(sqlReader.GetOrdinal("Approver1_ByName"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver1_Date")).Equals(DBNull.Value)) Then
          objApproval.Approver1_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Approver1_Date")), GeneralManager.GetDateTimeFullFormatConfig)
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver1_Remark")).Equals(DBNull.Value)) Then
          objApproval.Approver1_Remark = sqlReader.GetString(sqlReader.GetOrdinal("Approver1_Remark"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver2_By")).Equals(DBNull.Value)) Then
          objApproval.Approver2_By = sqlReader.GetString(sqlReader.GetOrdinal("Approver2_By"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver2_ByName")).Equals(DBNull.Value)) Then
          objApproval.Approver2_ByName = sqlReader.GetString(sqlReader.GetOrdinal("Approver2_ByName"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver2_Date")).Equals(DBNull.Value)) Then
          objApproval.Approver2_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Approver2_Date")), GeneralManager.GetDateTimeFullFormatConfig)
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver2_Remark")).Equals(DBNull.Value)) Then
          objApproval.Approver2_Remark = sqlReader.GetString(sqlReader.GetOrdinal("Approver2_Remark"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("HODApprover_By")).Equals(DBNull.Value)) Then
          objApproval.HODApprover_By = sqlReader.GetString(sqlReader.GetOrdinal("HODApprover_By"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("HODApprover_ByName")).Equals(DBNull.Value)) Then
          objApproval.HODApprover_ByName = sqlReader.GetString(sqlReader.GetOrdinal("HODApprover_ByName"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("HODApprover_Date")).Equals(DBNull.Value)) Then
          objApproval.HODApprover_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("HODApprover_Date")), GeneralManager.GetDateTimeFullFormatConfig)
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("HODApprover_Remark")).Equals(DBNull.Value)) Then
          objApproval.HODApprover_Remark = sqlReader.GetString(sqlReader.GetOrdinal("HODApprover_Remark"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Request_SysNo")).Equals(DBNull.Value)) Then
          objApproval.Request_ID = sqlReader.GetString(sqlReader.GetOrdinal("Request_SysNo"))
        End If
      End While
      sqlReader.Close()
    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingApproval"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return objApproval

  End Function

  Public Shared Sub UpdateApprovalItem(ByVal rStrCompanyCode As String, ByVal rStrRequestSysNo As String, ByVal rStrSystemCode As String, ByVal rStrUserID As String, ByVal rStrApprover As String, ByVal rStrRemark As String, ByVal rStrApprovalStatus As String, ByVal rStrEffectiveDate As String, ByVal rStrEffectiveTime As String, ByVal rStrEmpID As String, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section inserts/updates server record.                                  ---
    '-----------------------------------------------------------------------------------------

    Dim strSQL As String = ""

    Dim conSQLApproval As SqlConnection
    Dim sqlCmdApproval As SqlCommand
    Dim blnCopyUser As Boolean = False

    Dim objApproval As Approval
    Dim lstApproval As List(Of Approval) = New List(Of Approval)
    'objApproval = GetApprovalItem(rStrCompanyCode, rStrRequestSysNo, rStrSystemCode, rStrUserID, rObjMessage)
    lstApproval = GetApprovalItems(rStrCompanyCode, rStrRequestSysNo, rStrUserID, rObjMessage)
    conSQLApproval = New SqlConnection(GeneralManager.GetConnectionString)
    conSQLApproval.Open()
    Dim trnSQLApproval = conSQLApproval.BeginTransaction()

    Try
      For Each objApproval In lstApproval

        sqlCmdApproval = New SqlCommand()
        sqlCmdApproval.Connection = conSQLApproval
        sqlCmdApproval.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
        sqlCmdApproval.Transaction = trnSQLApproval

        If rStrApprovalStatus = GeneralManager.GetApprovalStatusApproved Then
          '------------------------------------------------------------------------------------------
          '-------------------------- for approval --------------------------------------------------
          '------------------------------------------------------------------------------------------

          If objApproval.HODApprover_By = "" Then

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Update Approval_Head "
            strSQL = strSQL & "Set    HODApprover_By      = @approver1_by, "
            strSQL = strSQL & "       HODApprover_Date    = getdate(), "
            strSQL = strSQL & "       HODApprover_Remark  = @approver1_remark, "
            strSQL = strSQL & "       Status            = @status "
            strSQL = strSQL & "Where  (System_Code = @system_code) and "
            strSQL = strSQL & "       (Company_Code = @company_code) and "
            strSQL = strSQL & "       (Request_SysNo = @request_sysno or @request_sysno is null) and "
            strSQL = strSQL & "       (User_ID = @user_id) "
            '------------------------------------------------------------------------------------------------
            sqlCmdApproval.CommandText = strSQL
            sqlCmdApproval.Parameters.Clear()
            sqlCmdApproval.Parameters.AddWithValue("@approver1_by", rStrApprover)
            sqlCmdApproval.Parameters.AddWithValue("@approver1_remark", rStrRemark)
            sqlCmdApproval.Parameters.AddWithValue("@status", GeneralManager.GetApprovalStatusPending)

            sqlCmdApproval.Parameters.Add("@request_sysno", SqlDbType.VarChar).Value = IIf(rStrRequestSysNo = "", DBNull.Value, rStrRequestSysNo)
            sqlCmdApproval.Parameters.Add("@system_code", SqlDbType.VarChar).Value = objApproval.System_Code
            sqlCmdApproval.Parameters.Add("@user_id", SqlDbType.VarChar).Value = objApproval.User_ID
            sqlCmdApproval.Parameters.Add("@company_code", SqlDbType.VarChar).Value = objApproval.Company_Code
            sqlCmdApproval.ExecuteNonQuery()


          Else
            'For Item Approval
            strSQL = ""
            strSQL = strSQL & "Insert Into History_Head ( "
            strSQL = strSQL & "  Unikey, "
            strSQL = strSQL & "  Company_Code, "
            strSQL = strSQL & "  System_Code, "
            strSQL = strSQL & "  User_ID, "
            strSQL = strSQL & "  Request_Type, "
            strSQL = strSQL & "  Status, "
            strSQL = strSQL & "  Approver1_By,"
            strSQL = strSQL & "  Approver1_Date,"
            strSQL = strSQL & "  Approver1_Remark,"
            strSQL = strSQL & "  Effective_Date, "
            strSQL = strSQL & "  Request_ID, "
            strSQL = strSQL & "  Created_By, "
            strSQL = strSQL & "  Creation_Date) "
            strSQL = strSQL & "Values ( "
            strSQL = strSQL & "  (Select IsNull(Max(Unikey) + 1, 1) From History_Head), "
            strSQL = strSQL & "  @company_code, "
            strSQL = strSQL & "  @system_code, "
            strSQL = strSQL & "  @user_id, "
            strSQL = strSQL & "  @request_type, "
            strSQL = strSQL & "  @status, "
            strSQL = strSQL & "  @approver1_by, "
            strSQL = strSQL & "  getdate(), "
            strSQL = strSQL & "  @approver1_remark, "
            strSQL = strSQL & "  @effective_date, "
            strSQL = strSQL & "  @request_id, "
            strSQL = strSQL & "  @created_by, "
            strSQL = strSQL & "  getdate() "
            strSQL = strSQL & ") "


            sqlCmdApproval.CommandText = strSQL
            sqlCmdApproval.Parameters.Clear()
            sqlCmdApproval.Parameters.AddWithValue("@company_code", objApproval.Company_Code)
            sqlCmdApproval.Parameters.AddWithValue("@system_code", objApproval.System_Code)
            sqlCmdApproval.Parameters.AddWithValue("@user_id", objApproval.User_ID)
            sqlCmdApproval.Parameters.AddWithValue("@request_type", objApproval.Request_Type)
            sqlCmdApproval.Parameters.AddWithValue("@status", GeneralManager.GetApprovalStatusApproved)
            sqlCmdApproval.Parameters.AddWithValue("@approver1_by", rStrApprover)
            sqlCmdApproval.Parameters.AddWithValue("@approver1_remark", rStrRemark)
            sqlCmdApproval.Parameters.AddWithValue("@created_by", objApproval.Created_By)
            sqlCmdApproval.Parameters.AddWithValue("@effective_date", IIf(rStrEffectiveDate = "", Format(Date.Now, GeneralManager.GetDateTimeFullFormatConfig), rStrEffectiveDate & " " & rStrEffectiveTime))
            sqlCmdApproval.Parameters.AddWithValue("@request_id", objApproval.Request_ID)
            sqlCmdApproval.ExecuteNonQuery()


            strSQL = ""
            strSQL = strSQL & "Update Approval_Head "
            strSQL = strSQL & "Set    Approver1_By      = @approver1_by, "
            strSQL = strSQL & "       Approver1_Date    = getdate(), "
            strSQL = strSQL & "       Approver1_Remark  = @approver1_remark, "
            strSQL = strSQL & "       Status            = @status "
            strSQL = strSQL & "Where  (System_Code = @system_code) and "
            strSQL = strSQL & "       (Company_Code = @company_code) and "
            strSQL = strSQL & "       (Request_SysNo = @request_sysno or @request_sysno is null) and "
            strSQL = strSQL & "       (User_ID = @user_id) "

            '------------------------------------------------------------------------------------------------
            sqlCmdApproval.CommandText = strSQL
            sqlCmdApproval.Parameters.Clear()
            sqlCmdApproval.Parameters.AddWithValue("@approver1_by", rStrApprover)
            sqlCmdApproval.Parameters.AddWithValue("@approver1_remark", rStrRemark)
            sqlCmdApproval.Parameters.AddWithValue("@status", GeneralManager.GetApprovalStatusApprovedWithEffectiveDate)

            sqlCmdApproval.Parameters.Add("@request_sysno", SqlDbType.VarChar).Value = IIf(rStrRequestSysNo = "", DBNull.Value, rStrRequestSysNo)
            sqlCmdApproval.Parameters.Add("@system_code", SqlDbType.VarChar).Value = objApproval.System_Code
            sqlCmdApproval.Parameters.Add("@user_id", SqlDbType.VarChar).Value = objApproval.User_ID
            sqlCmdApproval.Parameters.Add("@company_code", SqlDbType.VarChar).Value = objApproval.Company_Code
            sqlCmdApproval.ExecuteNonQuery()

            blnCopyUser = True
            'Send email User Password
          End If
         

          '------------------------------------------------------------------------------------------
        ElseIf rStrApprovalStatus = GeneralManager.GetApprovalStatusPending Then
          '------------------------------------------------------------------------------------------
          '-------------------------- for pending -------------------------------------------------
          '------------------------------------------------------------------------------------------
          strSQL = ""
          strSQL = strSQL & "Update Approval_Head "
          strSQL = strSQL & "Set    Status        = @status "
          strSQL = strSQL & "Where  (System_Code = @system_code) and "
          strSQL = strSQL & "       (Company_Code = @company_code) and "
          strSQL = strSQL & "       (Request_SysNo = @request_sysno or @request_sysno is null) and "
          strSQL = strSQL & "       (User_ID = @user_id) "
          '------------------------------------------------------------------------------------------------
          sqlCmdApproval.CommandText = strSQL
          sqlCmdApproval.Parameters.Clear()
          sqlCmdApproval.Parameters.AddWithValue("@status", GeneralManager.GetApprovalStatusPending)
          sqlCmdApproval.Parameters.Add("@request_sysno", SqlDbType.VarChar).Value = IIf(rStrRequestSysNo = "", DBNull.Value, rStrRequestSysNo)
          sqlCmdApproval.Parameters.Add("@system_code", SqlDbType.VarChar).Value = objApproval.System_Code
          sqlCmdApproval.Parameters.Add("@user_id", SqlDbType.VarChar).Value = objApproval.User_ID
          sqlCmdApproval.Parameters.Add("@company_code", SqlDbType.VarChar).Value = objApproval.Company_Code
          sqlCmdApproval.ExecuteNonQuery()

        ElseIf rStrApprovalStatus = GeneralManager.GetApprovalStatusRejected Then
          '------------------------------------------------------------------------------------------
          '-------------------------- for rejection -------------------------------------------------
          '------------------------------------------------------------------------------------------

          If objApproval.HODApprover_By = "" Then
            strSQL = ""
            strSQL = strSQL & "Update Approval_Head "
            strSQL = strSQL & "Set    HODApprover_By      = @hodapprover_by, "
            strSQL = strSQL & "       HODApprover_Date    = getdate(), "
            strSQL = strSQL & "       HODApprover_Remark  = @hodapprover_remark, "
            strSQL = strSQL & "       Status            = @status "
            strSQL = strSQL & "Where  (System_Code = @system_code) and "
            strSQL = strSQL & "       (Company_Code = @company_code) and "
            strSQL = strSQL & "       (Request_SysNo = @request_sysno or @request_sysno is null) and "
            strSQL = strSQL & "       (User_ID = @user_id) "
            '------------------------------------------------------------------------------------------------
            sqlCmdApproval.CommandText = strSQL
            sqlCmdApproval.Parameters.Clear()
            sqlCmdApproval.Parameters.AddWithValue("@hodapprover_by", rStrApprover)
            sqlCmdApproval.Parameters.AddWithValue("@hodapprover_remark", rStrRemark)
            sqlCmdApproval.Parameters.AddWithValue("@status", GeneralManager.GetApprovalStatusRejected)
            sqlCmdApproval.Parameters.Add("@request_sysno", SqlDbType.VarChar).Value = IIf(rStrRequestSysNo = "", DBNull.Value, rStrRequestSysNo)
            sqlCmdApproval.Parameters.Add("@system_code", SqlDbType.VarChar).Value = objApproval.System_Code
            sqlCmdApproval.Parameters.Add("@user_id", SqlDbType.VarChar).Value = objApproval.User_ID
            sqlCmdApproval.Parameters.Add("@company_code", SqlDbType.VarChar).Value = objApproval.Company_Code
            sqlCmdApproval.ExecuteNonQuery()
          Else
            strSQL = ""
            strSQL = strSQL & "Update Approval_Head "
            strSQL = strSQL & "Set    Approver1_By      = @approver1_by, "
            strSQL = strSQL & "       Approver1_Date    = getdate(), "
            strSQL = strSQL & "       Approver1_Remark  = @approver1_remark, "
            strSQL = strSQL & "       Status            = @status "
            strSQL = strSQL & "Where  (System_Code = @system_code) and "
            strSQL = strSQL & "       (Company_Code = @company_code) and "
            strSQL = strSQL & "       (Request_SysNo = @request_sysno or @request_sysno is null) and "
            strSQL = strSQL & "       (User_ID = @user_id) "
            '------------------------------------------------------------------------------------------------
            sqlCmdApproval.CommandText = strSQL
            sqlCmdApproval.Parameters.Clear()
            sqlCmdApproval.Parameters.AddWithValue("@approver1_by", rStrApprover)
            sqlCmdApproval.Parameters.AddWithValue("@approver1_remark", rStrRemark)
            sqlCmdApproval.Parameters.AddWithValue("@status", GeneralManager.GetApprovalStatusRejected)
            sqlCmdApproval.Parameters.Add("@request_sysno", SqlDbType.VarChar).Value = IIf(rStrRequestSysNo = "", DBNull.Value, rStrRequestSysNo)
            sqlCmdApproval.Parameters.Add("@system_code", SqlDbType.VarChar).Value = objApproval.System_Code
            sqlCmdApproval.Parameters.Add("@user_id", SqlDbType.VarChar).Value = objApproval.User_ID
            sqlCmdApproval.Parameters.Add("@company_code", SqlDbType.VarChar).Value = objApproval.Company_Code
            sqlCmdApproval.ExecuteNonQuery()
          End If
          


          '------------------------------------------------------------------------------------------

          End If

          If blnCopyUser = True Then

          End If

      Next
      trnSQLApproval.Commit()

    Catch ex As SqlException
      trnSQLApproval.Rollback()
      rObjMessage.MsgCode = "UpdatingApprovalItem"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      trnSQLApproval.Dispose()
      conSQLApproval.Close()
      conSQLApproval.Dispose()
    End Try

  End Sub

  Public Shared Sub DeleteApprovalItem(ByVal rStrCompanyCode As String, ByVal rStrRequestSysNo As String, ByVal rStrSystemCode As String, ByVal rStrUserID As String, ByRef rObjMessage As MessageObject)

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

      '------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Delete Approval_Head "
      strSQL = strSQL & "Where  (System_Code = @system_code) and "
      strSQL = strSQL & "       (Company_Code = @company_code) and "
      strSQL = strSQL & "       (Request_SysNo = @request_sysno or @request_sysno is null) and "
      strSQL = strSQL & "       (User_ID = @user_id) "
      '------------------------------------------------------------------------------------------------
      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.Add("@request_sysno", SqlDbType.VarChar).Value = IIf(rStrRequestSysNo = "", DBNull.Value, rStrRequestSysNo)
      sqlCmd.Parameters.Add("@system_code", SqlDbType.VarChar).Value = rStrSystemCode
      sqlCmd.Parameters.Add("@user_id", SqlDbType.VarChar).Value = rStrUserID
      sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rStrCompanyCode
      sqlCmd.ExecuteNonQuery()

      trnSQL.Commit()

    Catch ex As SqlException
      trnSQL.Rollback()
      rObjMessage.MsgCode = "DeletingApprovalItem"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      trnSQL.Dispose()
      conSQL.Close()
      conSQL.Dispose()

    End Try

  End Sub

  Public Shared Sub DeleteApprovalItems(ByVal rStrCompanyCode As String, ByVal rStrRequestSysNo As String, ByRef rObjMessage As MessageObject)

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

      '------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Delete Approval_Head "
      strSQL = strSQL & "Where  (Company_Code = @company_code) and "
      strSQL = strSQL & "       (Request_SysNo = @request_sysno) "
      '------------------------------------------------------------------------------------------------
      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.Add("@request_sysno", SqlDbType.VarChar).Value = IIf(rStrRequestSysNo = "", DBNull.Value, rStrRequestSysNo)
      sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rStrCompanyCode
      sqlCmd.ExecuteNonQuery()

      trnSQL.Commit()

    Catch ex As SqlException
      trnSQL.Rollback()
      rObjMessage.MsgCode = "DeletingApprovalItems"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      trnSQL.Dispose()
      conSQL.Close()
      conSQL.Dispose()

    End Try

  End Sub

  Public Shared Sub InsertHistoryApprovalItem(ByVal rStrCompanyCode As String, ByVal rStrRequestSysNo As String, ByVal rStrSystemCode As String, ByVal rStrUserID As String, ByVal rStrEffectiveDate As String, ByVal rStrEffectiveTime As String, ByVal rStrRequestID As String, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section inserts/updates server record.                                  ---
    '-----------------------------------------------------------------------------------------

    Dim strSQL As String = ""
    Dim conSQLApproval As SqlConnection
    Dim sqlCmdApproval As SqlCommand
    Dim blnCopyUser As Boolean = False

    Dim objApproval As Approval
    objApproval = GetApprovalItem(rStrCompanyCode, rStrRequestSysNo, rStrSystemCode, rStrUserID, rObjMessage)

    
    conSQLApproval = New SqlConnection(GeneralManager.GetConnectionString)
    conSQLApproval.Open()
    Dim trnSQLApproval = conSQLApproval.BeginTransaction()

    Try

      sqlCmdApproval = New SqlCommand()
      sqlCmdApproval.Connection = conSQLApproval
      sqlCmdApproval.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmdApproval.Transaction = trnSQLApproval

      If objApproval.Approver2_By <> "" Then
        strSQL = ""
        strSQL = strSQL & "Insert Into History_Head ( "
        strSQL = strSQL & "  Unikey, "
        strSQL = strSQL & "  Company_Code, "
        strSQL = strSQL & "  System_Code, "
        strSQL = strSQL & "  User_ID, "
        strSQL = strSQL & "  Request_Type, "
        strSQL = strSQL & "  Status, "
        strSQL = strSQL & "  Approver1_By, "
        strSQL = strSQL & "  Approver1_Date, "
        strSQL = strSQL & "  Approver1_Remark, "
        strSQL = strSQL & "  Approver2_By, "
        strSQL = strSQL & "  Approver2_Date, "
        strSQL = strSQL & "  Approver2_Remark, "
        strSQL = strSQL & "  HODApprover_By, "
        strSQL = strSQL & "  HODApprover_Date, "
        strSQL = strSQL & "  HODApprover_Remark, "
        strSQL = strSQL & "  Effective_Date, "
        strSQL = strSQL & "  Request_ID, "
        strSQL = strSQL & "  Created_By, "
        strSQL = strSQL & "  Creation_Date) "
        strSQL = strSQL & "Values ( "
        strSQL = strSQL & "  (Select IsNull(Max(Unikey) + 1, 1) From History_Head), "
        strSQL = strSQL & "  @company_code, "
        strSQL = strSQL & "  @system_code, "
        strSQL = strSQL & "  @user_id, "
        strSQL = strSQL & "  @request_type, "
        strSQL = strSQL & "  @status, "
        strSQL = strSQL & "  @approver1_by, "
        strSQL = strSQL & "  @approver1_date, "
        strSQL = strSQL & "  @approver1_remark, "
        strSQL = strSQL & "  @approver2_by, "
        strSQL = strSQL & "  @approver2_date, "
        strSQL = strSQL & "  @approver2_remark, "
        strSQL = strSQL & "  @hodapprover_by, "
        strSQL = strSQL & "  @hodapprover_date, "
        strSQL = strSQL & "  @hodapprover_remark, "
        strSQL = strSQL & "  @effective_date, "
        strSQL = strSQL & "  @request_id, "
        strSQL = strSQL & "  @created_by, "
        strSQL = strSQL & "  getdate() "
        strSQL = strSQL & ") "


        sqlCmdApproval.CommandText = strSQL
        sqlCmdApproval.Parameters.Clear()
        sqlCmdApproval.Parameters.AddWithValue("@company_code", objApproval.Company_Code)
        sqlCmdApproval.Parameters.AddWithValue("@system_code", objApproval.System_Code)
        sqlCmdApproval.Parameters.AddWithValue("@user_id", objApproval.User_ID)
        sqlCmdApproval.Parameters.AddWithValue("@request_type", objApproval.Request_Type)
        sqlCmdApproval.Parameters.AddWithValue("@status", objApproval.Status)
        sqlCmdApproval.Parameters.AddWithValue("@approver1_by", objApproval.Approver1_By)
        sqlCmdApproval.Parameters.AddWithValue("@approver1_date", objApproval.Approver1_Date)
        sqlCmdApproval.Parameters.AddWithValue("@approver1_remark", objApproval.Approver1_Remark)
        sqlCmdApproval.Parameters.AddWithValue("@approver2_by", objApproval.Approver2_By)
        sqlCmdApproval.Parameters.AddWithValue("@approver2_date", objApproval.Approver2_Date)
        sqlCmdApproval.Parameters.AddWithValue("@approver2_remark", objApproval.Approver2_Remark)
        sqlCmdApproval.Parameters.AddWithValue("@hodapprover_by", objApproval.HODApprover_By)
        sqlCmdApproval.Parameters.AddWithValue("@hodapprover_date", objApproval.HODApprover_Date)
        sqlCmdApproval.Parameters.AddWithValue("@hodapprover_remark", objApproval.HODApprover_Remark)
        sqlCmdApproval.Parameters.AddWithValue("@created_by", objApproval.Created_By)
        sqlCmdApproval.Parameters.AddWithValue("@effective_date", IIf(rStrEffectiveDate = "", Format(Date.Now, GeneralManager.GetDateTimeFullFormatConfig), rStrEffectiveDate & " " & rStrEffectiveTime))
        sqlCmdApproval.Parameters.AddWithValue("@request_id", rStrRequestID)
        sqlCmdApproval.ExecuteNonQuery()

        strSQL = ""
        strSQL = strSQL & "Delete Approval_Head "
        strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
        strSQL = strSQL & "       (a.Request_SysNo = @request_sysno or @request_sysno is null) and "
        strSQL = strSQL & "       (a.User_ID = @user_id) and "
        strSQL = strSQL & "       (a.System_Code = @system_code) "
        '------------------------------------------------------------------------------------------------
        sqlCmdApproval.CommandText = strSQL
        sqlCmdApproval.Parameters.Clear()
        sqlCmdApproval.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rStrCompanyCode
        sqlCmdApproval.Parameters.Add("@request_sysno", SqlDbType.VarChar).Value = IIf(rStrRequestSysNo = "", DBNull.Value, rStrRequestSysNo)
        sqlCmdApproval.Parameters.Add("@user_id", SqlDbType.VarChar).Value = rStrUserID
        sqlCmdApproval.Parameters.Add("@system_code", SqlDbType.VarChar).Value = rStrSystemCode
        sqlCmdApproval.ExecuteNonQuery()

      Else

        strSQL = ""
        strSQL = strSQL & "Insert Into History_Head ( "
        strSQL = strSQL & "  Unikey, "
        strSQL = strSQL & "  Company_Code, "
        strSQL = strSQL & "  System_Code, "
        strSQL = strSQL & "  User_ID, "
        strSQL = strSQL & "  Request_Type, "
        strSQL = strSQL & "  Status, "
        strSQL = strSQL & "  Approver1_By, "
        strSQL = strSQL & "  Approver1_Date, "
        strSQL = strSQL & "  Approver1_Remark, "
        strSQL = strSQL & "  HODApprover_By, "
        strSQL = strSQL & "  HODApprover_Date, "
        strSQL = strSQL & "  HODApprover_Remark, "
        strSQL = strSQL & "  Effective_Date, "
        strSQL = strSQL & "  Request_ID, "
        strSQL = strSQL & "  Created_By, "
        strSQL = strSQL & "  Creation_Date) "
        strSQL = strSQL & "Values ( "
        strSQL = strSQL & "  (Select IsNull(Max(Unikey) + 1, 1) From History_Head), "
        strSQL = strSQL & "  @company_code, "
        strSQL = strSQL & "  @system_code, "
        strSQL = strSQL & "  @user_id, "
        strSQL = strSQL & "  @request_type, "
        strSQL = strSQL & "  @status, "
        strSQL = strSQL & "  @approver1_by, "
        strSQL = strSQL & "  @approver1_date, "
        strSQL = strSQL & "  @approver1_remark, "
        strSQL = strSQL & "  @hodapprover_by, "
        strSQL = strSQL & "  @hodapprover_date, "
        strSQL = strSQL & "  @hodapprover_remark, "
        strSQL = strSQL & "  @effective_date, "
        strSQL = strSQL & "  @request_id, "
        strSQL = strSQL & "  @created_by, "
        strSQL = strSQL & "  getdate() "
        strSQL = strSQL & ") "


        sqlCmdApproval.CommandText = strSQL
        sqlCmdApproval.Parameters.Clear()
        sqlCmdApproval.Parameters.AddWithValue("@company_code", objApproval.Company_Code)
        sqlCmdApproval.Parameters.AddWithValue("@system_code", objApproval.System_Code)
        sqlCmdApproval.Parameters.AddWithValue("@user_id", objApproval.User_ID)
        sqlCmdApproval.Parameters.AddWithValue("@request_type", objApproval.Request_Type)
        sqlCmdApproval.Parameters.AddWithValue("@status", objApproval.Status)
        sqlCmdApproval.Parameters.AddWithValue("@approver1_by", objApproval.Approver1_By)
        sqlCmdApproval.Parameters.AddWithValue("@approver1_date", objApproval.Approver1_Date)
        sqlCmdApproval.Parameters.AddWithValue("@approver1_remark", objApproval.Approver1_Remark)
        sqlCmdApproval.Parameters.AddWithValue("@hodapprover_by", objApproval.HODApprover_By)
        sqlCmdApproval.Parameters.AddWithValue("@hodapprover_date", objApproval.HODApprover_Date)
        sqlCmdApproval.Parameters.AddWithValue("@hodapprover_remark", objApproval.HODApprover_Remark)
        sqlCmdApproval.Parameters.AddWithValue("@created_by", objApproval.Created_By)
        sqlCmdApproval.Parameters.AddWithValue("@effective_date", IIf(rStrEffectiveDate = "", Format(Date.Now, GeneralManager.GetDateTimeFullFormatConfig), rStrEffectiveDate & " " & rStrEffectiveTime))
        sqlCmdApproval.Parameters.AddWithValue("@request_id", rStrRequestID)
        sqlCmdApproval.ExecuteNonQuery()

        strSQL = ""
        strSQL = ""
        strSQL = strSQL & "Delete Approval_Head "
        strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
        strSQL = strSQL & "       (a.Request_SysNo = @request_sysno or @request_sysno is null) and "
        strSQL = strSQL & "       (a.User_ID = @user_id) and "
        strSQL = strSQL & "       (a.System_Code = @system_code) "
        '------------------------------------------------------------------------------------------------
        sqlCmdApproval.CommandText = strSQL
        sqlCmdApproval.Parameters.Clear()
        sqlCmdApproval.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rStrCompanyCode
        sqlCmdApproval.Parameters.Add("@request_sysno", SqlDbType.VarChar).Value = IIf(rStrRequestSysNo = "", DBNull.Value, rStrRequestSysNo)
        sqlCmdApproval.Parameters.Add("@user_id", SqlDbType.VarChar).Value = rStrUserID
        sqlCmdApproval.Parameters.Add("@system_code", SqlDbType.VarChar).Value = rStrSystemCode
        sqlCmdApproval.ExecuteNonQuery()

        blnCopyUser = True

      End If
      '------------------------------------------------------------------------------------------
      trnSQLApproval.Commit()


    Catch ex As SqlException
      trnSQLApproval.Rollback()
      rObjMessage.MsgCode = "InsertingHistoryItem"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      trnSQLApproval.Dispose()
      conSQLApproval.Close()
      conSQLApproval.Dispose()
    End Try

  End Sub

#End Region

#Region "Public Functions (Delegation)"

  Public Shared Function GetDelegations(ByVal rStrCompanyCode As String, ByVal rStrApproverID As String, ByVal rStrApproverName As String, ByVal rStrDelegateeName As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of Approval) 'ok

    '-----------------------------------------------------------------------------------------
    '---  1. This section bind users records.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim objApproval As Approval
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim lstApproval As List(Of Approval) = New List(Of Approval)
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
      strSQL = strSQL & "select a.Unikey, a.Company_Code, a.Approver_ID, b.User_Name as Approver_Name, a.Delegatee_ID, c.User_Name as Delegatee_Name, a.Delegate_Period_From, a.Delegate_Period_To   "
      strSQL = strSQL & "FROM   Approval_Delegation a "
      strSQL = strSQL & "         Left Join User_Head b on a.Company_Code = b.Company_Code and a.Approver_ID = b.User_ID "
      strSQL = strSQL & "         Left Join User_Head c on a.Company_Code = c.Company_Code and a.Delegatee_ID = c.User_ID "
      strSQL = strSQL & "Where  (b.User_Name like @approver_name or @approver_name is null) and "
      strSQL = strSQL & "       (c.User_Name like @delegatee_name or @delegatee_name is null) and "
      strSQL = strSQL & "       (a.Approver_ID like @approver_id or @approver_id is null) and "
      strSQL = strSQL & "       a.Company_Code = @company_code "
      strSQL = strSQL & "Order  By " & ApprovalDB.GetDelegationTableSortBy(rStrSort) & " "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@current_user_id", GeneralManager.GetCurrentUserID)
      sqlCmd.Parameters.AddWithValue("@pending_status", GeneralManager.GetApprovalStatusPending)
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@approver_id", IIf(rStrApproverID = "", DBNull.Value, rStrApproverID))
      sqlCmd.Parameters.AddWithValue("@approver_name", IIf(rStrApproverName = "", DBNull.Value, "%" & rStrApproverName & "%"))
      sqlCmd.Parameters.AddWithValue("@delegatee_name", IIf(rStrDelegateeName = "", DBNull.Value, "%" & rStrDelegateeName & "%"))
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objApproval = New Approval()

        objApproval.Unikey = sqlReader.GetInt64(sqlReader.GetOrdinal("Unikey"))
        objApproval.Company_Code = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("Company_Code")))
        objApproval.Approver_ID = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("Approver_ID")))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver_Name")).Equals(DBNull.Value)) Then
          objApproval.Approver_Name = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("Approver_Name")))
        End If
        objApproval.Delegatee_ID = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("Delegatee_ID")))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Delegatee_Name")).Equals(DBNull.Value)) Then
          objApproval.Delegatee_Name = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("Delegatee_Name")))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Delegate_Period_From")).Equals(DBNull.Value)) Then
          objApproval.Delegate_Period_From = HttpUtility.HtmlEncode(Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Delegate_Period_From")), GeneralManager.GetDateTimeEntryFormatConfig))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Delegate_Period_To")).Equals(DBNull.Value)) Then
          objApproval.Delegate_Period_To = HttpUtility.HtmlEncode(Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Delegate_Period_To")), GeneralManager.GetDateTimeEntryFormatConfig))
        End If

        lstApproval.Add(objApproval)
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

    Return lstApproval

  End Function

  Public Shared Function GetDelegation(ByVal rStrCompanyCode As String, ByVal rStrUniKey As String, ByRef rObjMessage As MessageObject) As Approval 'ok

    '-----------------------------------------------------------------------------------------
    '---  1. This section bind users records.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim objApproval As Approval = New Approval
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
      strSQL = strSQL & "Select a.Unikey, a.Company_Code, a.Approver_ID, b.User_Name as Approver_Name, a.Delegatee_ID, c.User_Name as Delegatee_Name, a.Delegate_Period_From, a.Delegate_Period_To   "
      strSQL = strSQL & "From   Approval_Delegation a "
      strSQL = strSQL & "       Left Join User_Head b ON a.Company_Code = b.Company_Code and a.Approver_ID = b.User_ID "
      strSQL = strSQL & "       Left Join User_Head c ON a.Company_Code = c.Company_Code and a.Delegatee_ID = c.User_ID "
      strSQL = strSQL & "Where  (a.UniKey like @uni_key) and "
      strSQL = strSQL & "       (a.Company_Code = @company_code) "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@uni_key", rStrUniKey)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objApproval = New Approval()

        objApproval.Unikey = sqlReader.GetInt64(sqlReader.GetOrdinal("Unikey"))
        objApproval.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
        objApproval.Approver_ID = sqlReader.GetString(sqlReader.GetOrdinal("Approver_ID"))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver_Name")).Equals(DBNull.Value)) Then
          objApproval.Approver_Name = sqlReader.GetString(sqlReader.GetOrdinal("Approver_Name"))
        End If
        objApproval.Delegatee_ID = sqlReader.GetString(sqlReader.GetOrdinal("Delegatee_ID"))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Delegatee_Name")).Equals(DBNull.Value)) Then
          objApproval.Delegatee_Name = sqlReader.GetString(sqlReader.GetOrdinal("Delegatee_Name"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Delegate_Period_From")).Equals(DBNull.Value)) Then
          objApproval.Delegate_Period_From = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Delegate_Period_From")), GeneralManager.GetDateTimeEntryFormatConfig)
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Delegate_Period_To")).Equals(DBNull.Value)) Then
          objApproval.Delegate_Period_To = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Delegate_Period_To")), GeneralManager.GetDateTimeEntryFormatConfig)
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

    Return objApproval

  End Function

  Public Shared Sub InsertUpdateDelegation(ByVal rObjApproval As Approval, ByRef rObjMessage As MessageObject)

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

      If (rObjApproval.Action = "INSERT") Then 'INSERT
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "Insert Into Approval_Delegation ( "
        strSQL = strSQL & "  Unikey, "
        strSQL = strSQL & "  Company_Code, "
        strSQL = strSQL & "  Approver_ID, "
        strSQL = strSQL & "  Delegatee_ID, "
        strSQL = strSQL & "  Delegate_Period_From, "
        strSQL = strSQL & "  Delegate_Period_To, "
        strSQL = strSQL & "  Created_By, "
        strSQL = strSQL & "  Creation_Date, "
        strSQL = strSQL & "  LastUpdated_By, "
        strSQL = strSQL & "  LastUpdated_Date) "
        strSQL = strSQL & "Values ( "
        strSQL = strSQL & "  (Select IsNull(Max(Unikey) + 1, 1) From Approval_Delegation), "
        strSQL = strSQL & "  @company_code, "
        strSQL = strSQL & "  @approver_id, "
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
        strSQL = strSQL & "Update Approval_Delegation "
        strSQL = strSQL & "Set    Approver_ID           = @approver_id, "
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
      sqlCmd.Parameters.AddWithValue("@unikey", rObjApproval.Unikey)
      sqlCmd.Parameters.AddWithValue("@company_code", rObjApproval.Company_Code)
      sqlCmd.Parameters.AddWithValue("@getdate", rObjApproval.Unikey)
      sqlCmd.Parameters.AddWithValue("@approver_id", rObjApproval.Approver_ID)
      sqlCmd.Parameters.AddWithValue("@delegatee_id", rObjApproval.Delegatee_ID)
      sqlCmd.Parameters.AddWithValue("@delegate_period_from", rObjApproval.Delegate_Period_From)
      sqlCmd.Parameters.AddWithValue("@delegate_period_to", rObjApproval.Delegate_Period_To)
      sqlCmd.Parameters.AddWithValue("@created_by", rObjApproval.Created_By)
      sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjApproval.LastModified_By)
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

#End Region

End Class
