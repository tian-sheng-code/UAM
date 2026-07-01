Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Linq
Imports System.Web


Public Class ApprovalDB

#Region "Private Functions"

  Private Shared Function GetApprovalTableSortBy(ByVal rStrSort As String) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section sets sorting setting for Approval List.                             ---
    '-----------------------------------------------------------------------------------------

    Select Case LCase(rStrSort)
      Case "request_category"
        Return "Result.Request_Category"
      Case "request_category desc"
        Return "Result.Request_Category DESC"
      Case "system_description"
        Return "Result.Request_RefNo"
      Case "system_description desc"
        Return "Result.Request_RefNo DESC"
      Case "request_date"
        Return "Result.Creation_Date"
      Case "request_date desc"
        Return "Result.Creation_Date DESC"
      Case "system_owner"
        Return "Result.System_Owner"
      Case "system_owner desc"
        Return "Result.System_Owner DESC"
      Case "employee_id"
        Return "Result.Emp_ID"
      Case "employee_id desc"
        Return "Result.Emp_ID DESC"
      Case "employee_name"
        Return "Result.Emp_Name"
      Case "user_name desc"
        Return "Result.Emp_Name DESC"
      Case "request_type_desc"
        Return "Result.Request_Type_Desc"
      Case "request_type_desc desc"
        Return "Result.Request_Type_Desc DESC"
      Case Else
        Return "Result.Creation_Date DESC"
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
        Return "a.Delegate_Period_From DESC"
    End Select

  End Function

  Private Shared Function GetRequestActionTableSortBy(ByVal rStrSort As String) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section sets sorting setting for Delegation List.                        ---
    '-----------------------------------------------------------------------------------------

    Select Case LCase(rStrSort)
      Case "action_date"
        Return "a.Action_Date"
      Case "action_date desc"
        Return "a.Action_Date DESC"
      Case "action_by_name"
        Return "b.User_Name"
      Case "action_by_name desc"
        Return "b.User_Name DESC"
      Case "action_description"
        Return "a.Description"
      Case "action_description desc"
        Return "a.Description DESC"
      Case Else
        Return "a.Request_ID, a.Action_Date DESC"
    End Select

  End Function

  Private Shared Function SortApprovalList(ByRef rLst As List(Of Approval), ByVal rstrSort As String) As List(Of Approval)
    If rstrSort = "Request_Category" Then
      rLst = rLst.OrderBy(Function(x) x.Request_Category).ToList()
    ElseIf rstrSort = "Request_Ref_No" Then
      rLst = rLst.OrderBy(Function(x) x.Request_ID).ToList()
    ElseIf rstrSort = "Request_Date" Then
      rLst = rLst.OrderBy(Function(x) x.Creation_Date_Data).ToList()
    ElseIf rstrSort = "Emp_ID" Then
      rLst = rLst.OrderBy(Function(x) x.Emp_ID).ToList()
    ElseIf rstrSort = "Emp_Name" Then
      rLst = rLst.OrderBy(Function(x) x.Emp_Name).ToList()
    ElseIf rstrSort = "Request_Type" Then
      rLst = rLst.OrderBy(Function(x) x.Request_Type_Desc).ToList()
    ElseIf rstrSort = "System_Description" Then
      rLst = rLst.OrderBy(Function(x) x.System_Description).ToList()
    ElseIf rstrSort = "Status" Then
      rLst = rLst.OrderBy(Function(x) x.Status_Desc).ToList()


    ElseIf rstrSort = "Request_Category DESC" Then
      rLst = rLst.OrderByDescending(Function(x) x.Request_Category).ToList()
    ElseIf rstrSort = "Request_Ref_No DESC" Then
      rLst = rLst.OrderByDescending(Function(x) x.Request_ID).ToList()
    ElseIf rstrSort = "Request_Date DESC" Then
      rLst = rLst.OrderByDescending(Function(x) x.Creation_Date_Data).ToList()
    ElseIf rstrSort = "Emp_ID DESC" Then
      rLst = rLst.OrderByDescending(Function(x) x.Emp_ID).ToList()
    ElseIf rstrSort = "Emp_Name DESC" Then
      rLst = rLst.OrderByDescending(Function(x) x.Emp_Name).ToList()
    ElseIf rstrSort = "Request_Type DESC" Then
      rLst = rLst.OrderByDescending(Function(x) x.Request_Type_Desc).ToList()
    ElseIf rstrSort = "System_Description DESC" Then
      rLst = rLst.OrderByDescending(Function(x) x.System_Description).ToList()
    ElseIf rstrSort = "Status DESC" Then
      rLst = rLst.OrderByDescending(Function(x) x.Status_Desc).ToList()




    Else 'If rstrSort = "Creation_Date" Then 'default
      rLst = rLst.OrderByDescending(Function(x) x.Creation_Date_Data).ToList()
    End If

    Return rLst
  End Function

#End Region

#Region "Public Functions (Approval)"

    Public Shared Function GetOutstandingApproval(ByVal rStrCompanyCode As String,
                                       ByVal rStrRequestCategory As String, ByVal rStrRequestID As String,
                                       ByVal rStrConnString As String, ByRef rObjMessage As MessageObject) As Approval 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. This section bind users records.                                            ---
        '-----------------------------------------------------------------------------------------

        Dim objApproval As Approval = New Approval
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim lstApproval As List(Of Approval) = New List(Of Approval)
        Dim strSQL As String = ""
        Dim i As Integer = 0

        Dim lstSystemCode As List(Of String) = New List(Of String)

        conSQL = New SqlConnection(rStrConnString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------

            strSQL = ""
            strSQL = strSQL & " Select * from ( "

            strSQL = strSQL & "   Select a.Company_Code,'System' Request_Category, d.System_Description as Request_RefNo, a.Request_ID as Request_SysNo, a.Creation_Date, "
            strSQL = strSQL & " 	  a.Emp_ID, b.Emp_Name, a.Request_Type, c.Description as Request_Type_Desc,"
            strSQL = strSQL & " 	  d.System_Description, a.Request_Status, e.Description as Request_Status_Desc, d.System_code, d.Navigate_URL, "
            strSQL = strSQL & "   a.User_Type, "
            strSQL = strSQL & "    0 as Reviewed_Comment_Count, d.System_Owner, "
            strSQL = strSQL & "            q.HOD_ID as HODApprover, r.Delegatee_ID as HODDelegatee, "
            strSQL = strSQL & "   d.Approver1_By as Approver1, d.Approver2_By as Approver2, g.Delegatee_ID as Delegatee1, h.Delegatee_ID as Delegatee2, d.ApprovalCondition_Code	"

            strSQL = strSQL & "  from Request_Head a"
            strSQL = strSQL & "   LEFT JOIN Employee_Head b ON a.Company_Code = b.Company_Code and a.Emp_ID = b.Emp_ID "
            strSQL = strSQL & "   LEFT JOIN SYS_RequestType c ON a.Company_Code = c.Company_Code and a.Request_Type = c.Code and c.Culture_Code = @culture_code "
            strSQL = strSQL & "   LEFT JOIN Master_System d ON a.Company_Code = d.Company_Code and d.System_Code = a.System_Code "
            strSQL = strSQL & "   LEFT JOIN SYS_RequestStatus e on a.Company_Code = e.Company_Code and a.Request_Status = e.Code and e.Culture_Code = @culture_code "


            strSQL = strSQL & "   Left Join Approval_Delegation g ON g.Company_Code = b.Company_Code and g.Approver_ID = d.Approver1_By and g.Delegatee_ID = @current_user_id and convert(varchar, GETDATE(), 112) between convert( varchar, g.Delegate_Period_From , 112) and convert( varchar,g.Delegate_Period_To, 112)"
            strSQL = strSQL & "   Left Join Approval_Delegation h ON h.Company_Code = b.Company_Code and h.Approver_ID = d.Approver2_By and h.Delegatee_ID = @current_user_id and convert(varchar, GETDATE(), 112) between convert( varchar, h.Delegate_Period_From , 112) and convert( varchar,h.Delegate_Period_To, 112)"
            strSQL = strSQL & "   Left Join Employee_Head q on q.Company_Code = a.Company_Code and q.Emp_ID = a.Request_By  "
            strSQL = strSQL & "   Left Join Approval_Delegation r ON r.Company_Code = q.Company_Code and r.Approver_ID = q.HOD_ID and r.Delegatee_ID = @current_user_id and convert(varchar, GETDATE(), 112) between convert( varchar, r.Delegate_Period_From , 112) and convert( varchar,r.Delegate_Period_To, 112) "

            strSQL = strSQL & "    WHERE a.Company_Code = @company_code "
            strSQL = strSQL & "		and a.Status = @status_active"

            strSQL = strSQL & "    UNION "

            strSQL = strSQL & "     select a.Company_Code,'Item' Request_Category,  a.Request_RefNo, a.Request_SysNo, a.Creation_Date, "
            strSQL = strSQL & "       a.Emp_ID, b.Emp_Name, 'N' as Request_Type, 'New' as Request_Type_Desc,"
            strSQL = strSQL & "       ISNULL((SELECT STUFF("
            strSQL = strSQL & "                           (SELECT DISTINCT ',' + z.Description "
            strSQL = strSQL & "                            FROM	Request_Item_Detail RID "
            strSQL = strSQL & "                             LEFT JOIN Item_Head As y			On RID.Company_Code = y.Company_Code AND RID.Item_Code = y.Code"
            strSQL = strSQL & "                          LEFT JOIN Master_ItemCategory As x  On RID.Company_Code = x.Company_Code AND y.ItemCategory_Code = x.Code"
            strSQL = strSQL & "                        LEFT JOIN SYS_ItemProvider as z     On RID.Company_Code = z.Company_Code and z.Code = x.ItemProvider_Code and z.Culture_Code = @culture_code "
            strSQL = strSQL & "    WHERE a.Request_SysNo = RID.Request_SysNo"
            strSQL = strSQL & "    		                            AND RID.Company_Code = a.Company_Code "
            strSQL = strSQL & "    	                            AND RID.RequestItemDetail_Status IN ('A','AT') "
            strSQL = strSQL & "    	                            AND		x.ItemForm_Code				= 'P' "

            strSQL = strSQL & "                           FOR XML PATH ('') "
            strSQL = strSQL & "                        ), 1, 1, '')),'')  AS Item , "
            strSQL = strSQL & "   	  a.Request_Status, e.Description as Request_Status_Desc, 'ITEM', 'RequestItemEntry.aspx', "
            strSQL = strSQL & "     'I' User_Type,  "
            strSQL = strSQL & "     (select count(distinct Request_Item_Remark.Reviewed_Comment + Request_Item_Remark.Provider_Code ) from Request_Item_Remark where a.Company_Code = Request_Item_Remark.Company_Code AND Request_Item_Remark.Request_SysNo = a.Request_SysNo AND LTRIM(RTRIM(ISNULL(Request_Item_Remark.Reviewed_Comment,''))) <> '' ) as Reviewed_Comment_Count, "
            strSQL = strSQL & "     '-' as System_Owner,"
            strSQL = strSQL & "     q.HOD_ID as HODApprover, r.Delegatee_ID as HODDelegatee, "
            strSQL = strSQL & "     i.User_ID as Approver1, '' as Approver2, g.Delegatee_ID as Delegatee1, '' as Delegatee2, '10' as ApprovalCondition_Code "

            strSQL = strSQL & "     from Request_Item_Head a "
            strSQL = strSQL & "      LEFT JOIN Employee_Head b ON a.Company_Code = b.Company_Code and a.Emp_ID = b.Emp_ID "
            strSQL = strSQL & "      LEFT JOIN Request_Item_Detail c ON c.Company_Code = a.Company_Code and c.Request_SysNo = a.Request_SysNo"
            strSQL = strSQL & "       LEFT JOIN SYS_RequestStatus e on a.Company_Code = e.Company_Code and a.Request_Status = e.Code and e.Culture_Code = @culture_code "

            strSQL = strSQL & "  LEFT JOIN Request_Item_Remark ir ON  a.Company_Code = ir.Company_Code AND ir.Request_SysNo = a.Request_SysNo AND LTRIM(RTRIM(ISNULL(ir.Reviewed_Comment,''))) <> ''"
            strSQL = strSQL & "    Left Join Item_Head n on n.Company_Code = a.Company_Code and n.Code = c.Item_Code  "
            'strSQL = strSQL & "    Left Join ItemApprovalMgt_Detail i on i.Company_Code = b.Company_Code AND i.ItemApprovalMgt_Code = n.ItemApprovalMgt_Code "
            strSQL = strSQL & "   OUTER APPLY  "
            strSQL = strSQL & "(select top 1 * from ItemApprovalMgt_Detail  "
            strSQL = strSQL & "   where ItemApprovalMgt_Code = n.ItemApprovalMgt_Code  "
            strSQL = strSQL & " And Company_Code = b.Company_Code "
            strSQL = strSQL & "   And (isnull([Type],'') = isnull((select top 1 [Type] from Request_Item_BankToken where Request_SysNo = a.Request_SysNo order by type desc),'') or   "
            strSQL = strSQL & "   isnull((Select top 1 [Type] from Request_Item_BankToken where Request_SysNo = a.Request_SysNo order by type desc),'') = '')  "
            strSQL = strSQL & "   order by Creation_Date desc  "
            strSQL = strSQL & "   ) As i "

            strSQL = strSQL & "       Left Join Approval_Delegation g ON g.Company_Code = b.Company_Code AND g.Approver_ID = i.User_ID and g.Delegatee_ID = @current_user_id and convert(varchar, GETDATE(), 112) between convert( varchar, g.Delegate_Period_From , 112) and convert( varchar,g.Delegate_Period_To, 112) "
            strSQL = strSQL & "	  Left Join Master_ItemCategory k ON k.Company_Code = b.Company_Code AND n.ItemCategory_Code = k.Code "
            strSQL = strSQL & "	  Left Join SYS_ItemProvider l ON l.Company_Code = k.Company_Code AND l.Code = k.ItemProvider_Code and l.Culture_Code = @culture_code "
            strSQL = strSQL & "	  Left Join Employee_Head q on q.Company_Code = a.Company_Code and q.Emp_ID = a.Request_By "
            strSQL = strSQL & "	  Left Join Approval_Delegation r ON r.Company_Code = q.Company_Code and r.Approver_ID = q.HOD_ID and r.Delegatee_ID = @current_user_id and convert(varchar, GETDATE(), 112) between convert( varchar, r.Delegate_Period_From , 112) and convert( varchar,r.Delegate_Period_To, 112) "



            strSQL = strSQL & "      WHERE a.Company_Code = @company_code "
            strSQL = strSQL & "          and a.Status = @status_active "

            strSQL = strSQL & " ) as Result "
            strSQL = strSQL & " WHERE (Result.Request_Category = @request_category or @request_category is null) "
            strSQL = strSQL & "     and (Result.Request_SysNo = @request_sysno or @request_sysno is null) "


            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", GeneralManager.GetCurrentCompanyCode)
            sqlCmd.Parameters.AddWithValue("@current_user_id", GeneralManager.GetCurrentUserID)
            sqlCmd.Parameters.AddWithValue("@status_active", GeneralManager.GetStatusActive)
            sqlCmd.Parameters.AddWithValue("@request_sysno", rStrRequestID)
            If rStrRequestCategory Is Nothing Then rStrRequestCategory = ""
            sqlCmd.Parameters.AddWithValue("@request_category", IIf(rStrRequestCategory = "", DBNull.Value, rStrRequestCategory))
            sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
            sqlReader = sqlCmd.ExecuteReader()

            While sqlReader.Read()
                objApproval = New Approval()

                objApproval.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objApproval.System_Code = sqlReader.GetString(sqlReader.GetOrdinal("System_Code"))

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Request_Category")).Equals(DBNull.Value)) Then
                    objApproval.Request_Category = sqlReader.GetString(sqlReader.GetOrdinal("Request_Category"))
                End If

                objApproval.System_Description = sqlReader.GetString(sqlReader.GetOrdinal("System_Description"))
                If objApproval.Request_Category = "Item" Then objApproval.System_Description = HttpUtility.HtmlDecode(objApproval.System_Description)

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Request_RefNo")).Equals(DBNull.Value)) Then
                    objApproval.Request_ID = sqlReader.GetString(sqlReader.GetOrdinal("Request_RefNo"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Request_SysNo")).Equals(DBNull.Value)) Then
                    objApproval.Request_Sys_No = sqlReader.GetString(sqlReader.GetOrdinal("Request_SysNo"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Creation_Date")).Equals(DBNull.Value)) Then
                    objApproval.Creation_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date")), GeneralManager.GetDateTimeReadOnlyFormatConfig)
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Emp_ID")).Equals(DBNull.Value)) Then
                    objApproval.Emp_ID = sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID"))
                    objApproval.User_ID = sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Emp_Name")).Equals(DBNull.Value)) Then
                    objApproval.Emp_Name = sqlReader.GetString(sqlReader.GetOrdinal("Emp_Name"))
                    objApproval.User_Name = sqlReader.GetString(sqlReader.GetOrdinal("Emp_Name"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Request_Type")).Equals(DBNull.Value)) Then
                    objApproval.Request_Type = sqlReader.GetString(sqlReader.GetOrdinal("Request_Type"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Request_Type_Desc")).Equals(DBNull.Value)) Then
                    objApproval.Request_Type_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Request_Type_Desc"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("System_Description")).Equals(DBNull.Value)) Then
                    objApproval.System_Description = sqlReader.GetString(sqlReader.GetOrdinal("System_Description"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Request_Status")).Equals(DBNull.Value)) Then
                    objApproval.Status = sqlReader.GetString(sqlReader.GetOrdinal("Request_Status"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Request_Status_Desc")).Equals(DBNull.Value)) Then
                    objApproval.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Request_Status_Desc"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("System_Code")).Equals(DBNull.Value)) Then
                    objApproval.System_Code = sqlReader.GetString(sqlReader.GetOrdinal("System_Code"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Navigate_URL")).Equals(DBNull.Value)) Then
                    objApproval.Navigate_Url = sqlReader.GetString(sqlReader.GetOrdinal("Navigate_URL"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("User_Type")).Equals(DBNull.Value)) Then
                    objApproval.User_Type = sqlReader.GetString(sqlReader.GetOrdinal("User_type"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Reviewed_Comment_Count")).Equals(DBNull.Value)) Then
                    objApproval.Provider_Comment_Count = sqlReader.GetInt32(sqlReader.GetOrdinal("Reviewed_Comment_Count"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("System_Owner")).Equals(DBNull.Value)) Then
                    objApproval.System_Owner = sqlReader.GetString(sqlReader.GetOrdinal("System_Owner"))
                End If

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("HODApprover")).Equals(DBNull.Value)) Then
                    objApproval.HODApprover_ID = sqlReader.GetString(sqlReader.GetOrdinal("HODApprover"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver1")).Equals(DBNull.Value)) Then
                    objApproval.Approver1_ID = sqlReader.GetString(sqlReader.GetOrdinal("Approver1"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver2")).Equals(DBNull.Value)) Then
                    objApproval.Approver2_ID = sqlReader.GetString(sqlReader.GetOrdinal("Approver2"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("HODDelegatee")).Equals(DBNull.Value)) Then
                    objApproval.HODDelegatee_ID = sqlReader.GetString(sqlReader.GetOrdinal("HODDelegatee"))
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


            End While
            sqlReader.Close()




        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingApprovals"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return objApproval

    End Function


    Public Shared Function GetApprovals2(ByVal conn As String, ByVal rStrCompanyCode As String,
                                      ByVal rStrRequestCategory As String, ByVal rStrSystemDesc As String,
                                      ByVal rStrAppOwner As String, ByVal rStrRequestType As String,
                                      ByVal rStrEmployeeID As String, ByVal rStrEmployeeName As String,
                                      ByVal rStrFromDate As String, ByVal rStrToDate As String,
                                      ByVal rStrRequestStatus As String,
                                      ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of Approval) 'ok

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

        conSQL = New SqlConnection(conn)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            If rStrRequestStatus = "0" Then
                strSQL = ""
                strSQL = strSQL & " Select * from ( "

                strSQL = strSQL & "   Select a.Company_Code,'System' Request_Category, a.Request_ID + '(' + d.System_Description + ')' as Request_RefNo, a.Request_ID as Request_SysNo, a.Creation_Date, "
                strSQL = strSQL & " 	  a.Emp_ID, b.Emp_Name, a.Request_Type, c.Description as Request_Type_Desc,"
                strSQL = strSQL & " 	  d.System_Description, a.Request_Status, e.Description as Request_Status_Desc, d.System_code, d.Navigate_URL, "
                strSQL = strSQL & "   a.User_Type, "
                strSQL = strSQL & "    0 as Reviewed_Comment_Count, d.System_Owner, "
                strSQL = strSQL & "            q.HOD_ID as HODApprover, r.Delegatee_ID as HODDelegatee, "
                strSQL = strSQL & "   d.Approver1_By as Approver1, d.Approver2_By as Approver2, g.Delegatee_ID as Delegatee1, h.Delegatee_ID as Delegatee2, d.ApprovalCondition_Code	"

                strSQL = strSQL & "  from Request_Head a"
                strSQL = strSQL & "   LEFT JOIN Employee_Head b ON a.Company_Code = b.Company_Code and a.Emp_ID = b.Emp_ID "
                strSQL = strSQL & "   LEFT JOIN SYS_RequestType c ON a.Company_Code = c.Company_Code and a.Request_Type = c.Code and c.Culture_Code = @culture_code "
                strSQL = strSQL & "   LEFT JOIN Master_System d ON a.Company_Code = d.Company_Code and d.System_Code = a.System_Code "
                strSQL = strSQL & "   LEFT JOIN SYS_RequestStatus e on a.Company_Code = e.Company_Code and a.Request_Status = e.Code and e.Culture_Code = @culture_code "


                strSQL = strSQL & "   Left Join Approval_Delegation g ON g.Company_Code = b.Company_Code and g.Approver_ID = d.Approver1_By and g.Delegatee_ID = @current_user_id and convert(varchar, GETDATE(), 112) between convert( varchar, g.Delegate_Period_From , 112) and convert( varchar,g.Delegate_Period_To, 112)"
                strSQL = strSQL & "   Left Join Approval_Delegation h ON h.Company_Code = b.Company_Code and h.Approver_ID = d.Approver2_By and h.Delegatee_ID = @current_user_id and convert(varchar, GETDATE(), 112) between convert( varchar, h.Delegate_Period_From , 112) and convert( varchar,h.Delegate_Period_To, 112)"
                strSQL = strSQL & "   Left Join Employee_Head q on q.Company_Code = a.Company_Code and q.Emp_ID = case when a.OnBehalf_By <> '' and a.OnBehalf_By = b.HOD_ID then a.OnBehalf_By else a.Request_By end	   "
                strSQL = strSQL & "   Left Join Approval_Delegation r ON r.Company_Code = q.Company_Code and r.Approver_ID = q.HOD_ID and r.Delegatee_ID = @current_user_id and convert(varchar, GETDATE(), 112) between convert( varchar, r.Delegate_Period_From , 112) and convert( varchar,r.Delegate_Period_To, 112) "

                strSQL = strSQL & "    WHERE a.Company_Code = @company_code "
                strSQL = strSQL & "		and a.Status = @status_active"
                strSQL = strSQL & "	  and (d.Approver1_By = @current_user_id or d.Approver2_By = @current_user_id  or q.HOD_ID = @current_user_id or q.HOD_ID is null or g.Approver_ID is not null or h.Approver_ID is not null or r.Approver_ID is not null)  "

                strSQL = strSQL & "    UNION "

                strSQL = strSQL & "     select a.Company_Code,'Item' Request_Category,  a.Request_RefNo, a.Request_SysNo, a.Creation_Date, "
                strSQL = strSQL & "       a.Emp_ID, b.Emp_Name, 'N' as Request_Type, 'New' as Request_Type_Desc,"
                strSQL = strSQL & "       ISNULL((SELECT STUFF("
                strSQL = strSQL & "                           (SELECT DISTINCT ',' + z.Description "
                strSQL = strSQL & "                            FROM	Request_Item_Detail RID "
                strSQL = strSQL & "                             LEFT JOIN Item_Head As y			On RID.Company_Code = y.Company_Code AND RID.Item_Code = y.Code"
                strSQL = strSQL & "                          LEFT JOIN Master_ItemCategory As x  On RID.Company_Code = x.Company_Code AND y.ItemCategory_Code = x.Code"
                strSQL = strSQL & "                        LEFT JOIN SYS_ItemProvider as z     On RID.Company_Code = z.Company_Code and z.Code = x.ItemProvider_Code and z.Culture_Code = @culture_code "
                strSQL = strSQL & "    WHERE a.Request_SysNo = RID.Request_SysNo"
                strSQL = strSQL & "    		                            AND RID.Company_Code = a.Company_Code "
                strSQL = strSQL & "    	                            AND RID.RequestItemDetail_Status IN ('A','AT') "
                strSQL = strSQL & "    	                            AND		x.ItemForm_Code				= 'P' "

                strSQL = strSQL & "                           FOR XML PATH ('') "
                strSQL = strSQL & "                        ), 1, 1, '')),'')  AS Item , "
                strSQL = strSQL & "   	  a.Request_Status, e.Description as Request_Status_Desc, 'ITEM', 'RequestItemEntry.aspx', "
                strSQL = strSQL & "     Request_Category as User_Type,  "
                strSQL = strSQL & "     (select count(distinct Request_Item_Remark.Reviewed_Comment + Request_Item_Remark.Provider_Code ) from Request_Item_Remark where a.Company_Code = Request_Item_Remark.Company_Code AND Request_Item_Remark.Request_SysNo = a.Request_SysNo AND LTRIM(RTRIM(ISNULL(Request_Item_Remark.Reviewed_Comment,''))) <> '' ) as Reviewed_Comment_Count, "
                strSQL = strSQL & "     '-' as System_Owner,"
                strSQL = strSQL & "     q.HOD_ID as HODApprover, r.Delegatee_ID as HODDelegatee, "
                strSQL = strSQL & "     i.User_ID as Approver1, '' as Approver2, g.Delegatee_ID as Delegatee1, '' as Delegatee2, '10' as ApprovalCondition_Code "

                strSQL = strSQL & "     from Request_Item_Head a "
                strSQL = strSQL & "      LEFT JOIN Employee_Head b ON a.Company_Code = b.Company_Code and a.Emp_ID = b.Emp_ID "
                strSQL = strSQL & "      LEFT JOIN Request_Item_Detail c ON c.Company_Code = a.Company_Code and c.Request_SysNo = a.Request_SysNo"
                strSQL = strSQL & "       LEFT JOIN SYS_RequestStatus e on a.Company_Code = e.Company_Code and a.Request_Status = e.Code and e.Culture_Code = @culture_code "

                strSQL = strSQL & "  LEFT JOIN Request_Item_Remark ir ON  a.Company_Code = ir.Company_Code AND ir.Request_SysNo = a.Request_SysNo AND LTRIM(RTRIM(ISNULL(ir.Reviewed_Comment,''))) <> ''"
                strSQL = strSQL & "    Left Join Item_Head n on n.Company_Code = a.Company_Code and n.Code = c.Item_Code  "
                'strSQL = strSQL & "    Left Join ItemApprovalMgt_Detail i on i.Company_Code = b.Company_Code AND i.ItemApprovalMgt_Code = n.ItemApprovalMgt_Code "
                strSQL = strSQL & "   OUTER APPLY  "
                strSQL = strSQL & "(select top 1 * from ItemApprovalMgt_Detail  "
                strSQL = strSQL & "   where ItemApprovalMgt_Code = n.ItemApprovalMgt_Code  "
                strSQL = strSQL & " And Company_Code = b.Company_Code "
                strSQL = strSQL & "   And (isnull([Type],'') = isnull((select top 1 [Type] from Request_Item_BankToken where Request_SysNo = a.Request_SysNo order by type desc),'') or   "
                strSQL = strSQL & "   isnull((Select top 1 [Type] from Request_Item_BankToken where Request_SysNo = a.Request_SysNo order by type desc),'') = '')  "
                strSQL = strSQL & "   order by Creation_Date desc  "
                strSQL = strSQL & "   ) As i "

                strSQL = strSQL & "       Left Join Approval_Delegation g ON g.Company_Code = b.Company_Code AND g.Approver_ID = i.User_ID and g.Delegatee_ID = @current_user_id and convert(varchar, GETDATE(), 112) between convert( varchar, g.Delegate_Period_From , 112) and convert( varchar,g.Delegate_Period_To, 112) "
                strSQL = strSQL & "	  Left Join Master_ItemCategory k ON k.Company_Code = b.Company_Code AND n.ItemCategory_Code = k.Code "
                strSQL = strSQL & "	  Left Join SYS_ItemProvider l ON l.Company_Code = k.Company_Code AND l.Code = k.ItemProvider_Code and l.Culture_Code = @culture_code "
                strSQL = strSQL & "	  Left Join Employee_Head q on q.Company_Code = a.Company_Code and q.Emp_ID = case when a.OnBehalf_By <> '' and a.OnBehalf_By = b.HOD_ID then a.OnBehalf_By else a.Request_By end	  "
                strSQL = strSQL & "	  Left Join Approval_Delegation r ON r.Company_Code = q.Company_Code and r.Approver_ID = q.HOD_ID and r.Delegatee_ID = @current_user_id and convert(varchar, GETDATE(), 112) between convert( varchar, r.Delegate_Period_From , 112) and convert( varchar,r.Delegate_Period_To, 112) "



                strSQL = strSQL & "      WHERE a.Company_Code = @company_code "
                strSQL = strSQL & "          and a.Status = @status_active "
                strSQL = strSQL & "              and (i.User_ID = @current_user_id or q.HOD_ID = @current_user_id or g.Approver_ID is not null or r.Approver_ID is not null or a.Request_Status = @request_status_pendingcorpsec) "

                strSQL = strSQL & " ) as Result "
                strSQL = strSQL & " WHERE (Result.Request_Category = @request_category or @request_category is null) "
                strSQL = strSQL & "     and (Result.Request_RefNo like @request_system_desc or @request_system_desc is null) "
                strSQL = strSQL & "     and (Result.System_Owner like @app_owner or @app_owner is null) "
                strSQL = strSQL & "     and (Result.Request_Type = @request_type or @request_type is null) "
                strSQL = strSQL & "     and (Result.Emp_Name like @request_emp_name or @request_emp_name is null) "
                strSQL = strSQL & "     and (Result.Emp_ID like @request_emp_id or @request_emp_id is null) "
                strSQL = strSQL & "     and (cast(CONVERT(varchar(10),Result.Creation_Date,120) as datetime) between isnull(@date_from,'1-Jan-1990') and isnull(@date_to,'31-Dec-2099'))"

                strSQL = strSQL & "   and Result.Request_status  in (@request_status_pendinghodapproval,@request_status_pendingAccApproval,@request_status_pendingtopmanagement,@request_status_pendingappowner, @request_status_pendingcorpsec) "



                strSQL = strSQL & "Order  By " & ApprovalDB.GetApprovalTableSortBy(rStrSort) & " "
            Else

                strSQL = ""
                strSQL = strSQL & " Select * from ( "

                strSQL = strSQL & "    Select a.Company_Code,'System' Request_Category, a.Request_ID + '(' + d.System_Description + ')' as Request_RefNo, a.Request_ID as Request_SysNo, f.Action_Date as Creation_Date, "
                strSQL = strSQL & "	  a.Emp_ID, b.Emp_Name, a.Request_Type, c.Description as Request_Type_Desc,"
                strSQL = strSQL & " 	  d.System_Description, f.Next_Status as Request_Status, f.Previous_Status, e.Description as Request_Status_Desc, d.System_code, d.Navigate_URL, "
                strSQL = strSQL & "   a.User_Type , 0 as Reviewed_Comment_Count, d.System_Owner, "
                strSQL = strSQL & "            q.HOD_ID as HODApprover, r.Delegatee_ID as HODDelegatee, "
                strSQL = strSQL & "   d.Approver1_By as Approver1, d.Approver2_By as Approver2, g.Delegatee_ID as Delegatee1, h.Delegatee_ID as Delegatee2, d.ApprovalCondition_Code	"

                strSQL = strSQL & "  from Request_Head a"
                strSQL = strSQL & "   LEFT JOIN Employee_Head b ON a.Company_Code = b.Company_Code and a.Emp_ID = b.Emp_ID "
                strSQL = strSQL & "   LEFT JOIN SYS_RequestType c ON a.Company_Code = c.Company_Code and a.Request_Type = c.Code and c.Culture_Code = @culture_code "
                strSQL = strSQL & "   LEFT JOIN Master_System d ON a.Company_Code = d.Company_Code and d.System_Code = a.System_Code "

                strSQL = strSQL & "  LEFT JOIN Request_Action f on a.Company_Code = a.Company_Code and a.Request_ID = f.Request_ID"
                strSQL = strSQL & "   LEFT JOIN SYS_RequestStatus e on a.Company_Code = e.Company_Code and f.Next_Status = e.Code and e.Culture_Code = @culture_code "

                strSQL = strSQL & "   Left Join Approval_Delegation g ON g.Company_Code = b.Company_Code and g.Approver_ID = d.Approver1_By and g.Delegatee_ID = @current_user_id and convert(varchar, GETDATE(), 112) between convert( varchar, g.Delegate_Period_From , 112) and convert( varchar,g.Delegate_Period_To, 112)"
                strSQL = strSQL & "   Left Join Approval_Delegation h ON h.Company_Code = b.Company_Code and h.Approver_ID = d.Approver2_By and h.Delegatee_ID = @current_user_id and convert(varchar, GETDATE(), 112) between convert( varchar, h.Delegate_Period_From , 112) and convert( varchar,h.Delegate_Period_To, 112)"
                strSQL = strSQL & "   Left Join Employee_Head q on q.Company_Code = a.Company_Code and q.Emp_ID = a.Request_By  "
                strSQL = strSQL & "   Left Join Approval_Delegation r ON r.Company_Code = q.Company_Code and r.Approver_ID = q.HOD_ID and r.Delegatee_ID = @current_user_id and convert(varchar, GETDATE(), 112) between convert( varchar, r.Delegate_Period_From , 112) and convert( varchar,r.Delegate_Period_To, 112) "

                strSQL = strSQL & "  WHERE a.Company_Code = @company_code "
                strSQL = strSQL & " 	and a.Status = @status_active "

                strSQL = strSQL & " 	and f.Action_By =  @current_user_id "

                strSQL = strSQL & "  union"

                strSQL = strSQL & "  select a.Company_Code,'Item' Request_Category,  a.Request_RefNo, a.Request_SysNo, f.Action_Date, "
                strSQL = strSQL & "   a.Emp_ID, b.Emp_Name, 'N' as Request_Type, 'New' as Request_Type_Desc,"
                strSQL = strSQL & "   ISNULL((SELECT STUFF("
                strSQL = strSQL & "     (SELECT DISTINCT ',' + z.Description "
                strSQL = strSQL & "      FROM	Request_Item_Detail RID "
                strSQL = strSQL & "       LEFT JOIN Item_Head As y			On RID.Company_Code = y.Company_Code AND RID.Item_Code = y.Code"
                strSQL = strSQL & "    LEFT JOIN Master_ItemCategory As x  On RID.Company_Code = x.Company_Code AND y.ItemCategory_Code = x.Code"
                strSQL = strSQL & "   LEFT JOIN SYS_ItemProvider as z     On RID.Company_Code = z.Company_Code and z.Code = x.ItemProvider_Code and z.Culture_Code = @culture_code "
                strSQL = strSQL & "   WHERE a.Request_SysNo = RID.Request_SysNo"
                strSQL = strSQL & "      AND RID.Company_Code = a.Company_Code "
                strSQL = strSQL & "    AND RID.RequestItemDetail_Status IN ('A','AT') "
                strSQL = strSQL & "           AND		x.ItemForm_Code				= 'P' "

                strSQL = strSQL & "        FOR XML PATH ('') "
                strSQL = strSQL & "      ), 1, 1, '')),'')  AS Item , "
                strSQL = strSQL & "   f.Next_Status as Request_Status, f.Previous_Status, e.Description as Request_Status_Desc, 'ITEM', 'RequestItemEntry.aspx', "
                strSQL = strSQL & "   'I' User_Type ,(select count(distinct Request_Item_Remark.Reviewed_Comment + Request_Item_Remark.Provider_Code ) from Request_Item_Remark where a.Company_Code = Request_Item_Remark.Company_Code AND Request_Item_Remark.Request_SysNo = a.Request_SysNo AND LTRIM(RTRIM(ISNULL(Request_Item_Remark.Reviewed_Comment,''))) <> '' )as Reviewed_Comment_Count,"
                strSQL = strSQL & "    '-' as System_Owner, "
                strSQL = strSQL & "     q.HOD_ID as HODApprover, r.Delegatee_ID as HODDelegatee, "
                strSQL = strSQL & "     i.User_ID as Approver1, '' as Approver2, g.Delegatee_ID as Delegatee1, '' as Delegatee2, '10' as ApprovalCondition_Code "

                strSQL = strSQL & "  from Request_Item_Head a "
                strSQL = strSQL & "  LEFT JOIN Employee_Head b ON a.Company_Code = b.Company_Code and a.Emp_ID = b.Emp_ID "
                strSQL = strSQL & "  LEFT JOIN Request_Item_Detail c ON c.Company_Code = a.Company_Code and c.Request_SysNo = a.Request_SysNo"

                strSQL = strSQL & "  LEFT JOIN Request_Item_Remark ir ON  a.Company_Code = ir.Company_Code AND ir.Request_SysNo = a.Request_SysNo AND LTRIM(RTRIM(ISNULL(ir.Reviewed_Comment,''))) <> ''"
                strSQL = strSQL & "   Left Join Item_Head n on n.Company_Code = a.Company_Code and n.Code = c.Item_Code  "
                'strSQL = strSQL & "  Left Join ItemApprovalMgt_Detail i on i.Company_Code = b.Company_Code AND i.ItemApprovalMgt_Code = n.ItemApprovalMgt_Code "
                strSQL = strSQL & "   OUTER APPLY  "
                strSQL = strSQL & "(select top 1 * from ItemApprovalMgt_Detail  "
                strSQL = strSQL & "   where ItemApprovalMgt_Code = n.ItemApprovalMgt_Code  "
                strSQL = strSQL & " And Company_Code = b.Company_Code "
                strSQL = strSQL & "   And (isnull([Type],'') = isnull((select top 1 [Type] from Request_Item_BankToken where Request_SysNo = a.Request_SysNo order by type desc),'') or   "
                strSQL = strSQL & "   isnull((Select top 1 [Type] from Request_Item_BankToken where Request_SysNo = a.Request_SysNo order by type desc),'') = '')  "
                strSQL = strSQL & "   order by Creation_Date desc  "
                strSQL = strSQL & "   ) As i "

                strSQL = strSQL & "   LEFT JOIN Request_Action f on a.Company_Code = a.Company_Code and a.Request_SysNo = f.Request_ID"
                strSQL = strSQL & "       Left Join Approval_Delegation g ON g.Company_Code = b.Company_Code AND g.Approver_ID = i.User_ID and g.Delegatee_ID = @current_user_id and convert(varchar, GETDATE(), 112) between convert( varchar, g.Delegate_Period_From , 112) and convert( varchar,g.Delegate_Period_To, 112) "

                strSQL = strSQL & "   LEFT JOIN SYS_RequestStatus e on a.Company_Code = e.Company_Code and f.Next_Status = e.Code and e.Culture_Code = @culture_code "
                strSQL = strSQL & "	  Left Join Employee_Head q on q.Company_Code = a.Company_Code and q.Emp_ID = a.Request_By "
                strSQL = strSQL & "	  Left Join Approval_Delegation r ON r.Company_Code = q.Company_Code and r.Approver_ID = q.HOD_ID and r.Delegatee_ID = @current_user_id and convert(varchar, GETDATE(), 112) between convert( varchar, r.Delegate_Period_From , 112) and convert( varchar,r.Delegate_Period_To, 112) "



                strSQL = strSQL & "   WHERE a.Company_Code = @company_code "
                strSQL = strSQL & "    and a.Status = @status_active "

                strSQL = strSQL & " 	and f.Action_By = @current_user_id "


                strSQL = strSQL & " ) as Result "
                strSQL = strSQL & " WHERE (Result.Request_Category = @request_category or @request_category is null) "
                strSQL = strSQL & "     and (Result.Request_RefNo like @request_system_desc or @request_system_desc is null) "
                strSQL = strSQL & "     and (Result.System_Owner like @app_owner or @app_owner is null) "
                strSQL = strSQL & "     and (Result.Request_Type = @request_type or @request_type is null) "
                strSQL = strSQL & "     and (Result.Emp_Name like @request_emp_name or @request_emp_name is null) "
                strSQL = strSQL & "     and (Result.Emp_ID like @request_emp_id or @request_emp_id is null) "
                strSQL = strSQL & "     and (cast(CONVERT(varchar(10),Result.Creation_Date,120) as datetime) between isnull(@date_from,'1-Jan-1990') and isnull(@date_to,'31-Dec-2099'))"

                strSQL = strSQL & "   and Result.Previous_Status  in (@request_status_pendinghodapproval,@request_status_pendingAccApproval,@request_status_pendingtopmanagement,@request_status_pendingappowner) "
                strSQL = strSQL & "   and Result.Request_Type not in (@request_type_massdisable, @request_type_resetpassword) "
                If rStrRequestStatus = "2" Then
                    strSQL = strSQL & "    and Result.Request_Status <> @request_status_rejected "
                ElseIf rStrRequestStatus = "3" Then
                    strSQL = strSQL & "    and Result.Request_Status = @request_status_rejected "
                End If

                strSQL = strSQL & "Order  By " & ApprovalDB.GetApprovalTableSortBy(rStrSort) & " "
            End If
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()

            sqlCmd.Parameters.AddWithValue("@current_user_id", GeneralManager.GetCurrentUserID)
            sqlCmd.Parameters.AddWithValue("@status_active", GeneralManager.GetStatusActive)

            sqlCmd.Parameters.AddWithValue("@request_type_massdisable", GeneralManager.GetRequestDisable)
            sqlCmd.Parameters.AddWithValue("@request_type_resetpassword", GeneralManager.GetRequestResetPassword)

            sqlCmd.Parameters.AddWithValue("@request_status_rejected", GeneralManager.GetRequestStatusRejected)
            sqlCmd.Parameters.AddWithValue("@request_status_pendinghodapproval", GeneralManager.GetRequestStatusPendingHODApproval)
            sqlCmd.Parameters.AddWithValue("@request_status_pendingAccApproval", GeneralManager.GetRequestStatusPendingAccountApproval)
            sqlCmd.Parameters.AddWithValue("@request_status_pendingtopmanagement", GeneralManager.GetRequestStatusPendingTopManagementApproval)
            sqlCmd.Parameters.AddWithValue("@request_status_pendingappowner", GeneralManager.GetRequestStatusPendingApplicationOwnerApproval)
            sqlCmd.Parameters.AddWithValue("@request_status_pendingcorpsec", GeneralManager.GetRequestStatusPendingCorpSecApproval)
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            If rStrRequestCategory Is Nothing Then rStrRequestCategory = ""
            sqlCmd.Parameters.AddWithValue("@request_category", IIf(rStrRequestCategory = "", DBNull.Value, rStrRequestCategory))
            If rStrSystemDesc Is Nothing Then rStrSystemDesc = ""
            sqlCmd.Parameters.AddWithValue("@request_system_desc", IIf(rStrSystemDesc = "", DBNull.Value, "%" & rStrSystemDesc & "%"))
            If rStrSystemDesc Is Nothing Then rStrAppOwner = ""
            sqlCmd.Parameters.AddWithValue("@app_owner", IIf(rStrAppOwner = "", DBNull.Value, "%" & rStrAppOwner & "%"))
            If rStrRequestType Is Nothing Then rStrRequestType = ""
            sqlCmd.Parameters.AddWithValue("@request_type", IIf(rStrRequestType = "", DBNull.Value, rStrRequestType))
            If rStrEmployeeName Is Nothing Then rStrEmployeeName = ""
            sqlCmd.Parameters.AddWithValue("@request_emp_name", IIf(rStrEmployeeName = "", DBNull.Value, "%" & rStrEmployeeName & "%"))
            If rStrEmployeeID Is Nothing Then rStrEmployeeID = ""
            sqlCmd.Parameters.AddWithValue("@request_emp_id", IIf(rStrEmployeeID = "", DBNull.Value, "%" & rStrEmployeeID & "%"))
            If rStrFromDate Is Nothing Then rStrFromDate = ""
            sqlCmd.Parameters.AddWithValue("@date_from", IIf(rStrFromDate = "", DBNull.Value, rStrFromDate))
            If rStrToDate Is Nothing Then rStrToDate = ""
            sqlCmd.Parameters.AddWithValue("@date_to", IIf(rStrToDate = "", DBNull.Value, rStrToDate))
            sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
            sqlReader = sqlCmd.ExecuteReader()

            While sqlReader.Read()
                objApproval = New Approval()


                objApproval.System_Code = sqlReader.GetString(sqlReader.GetOrdinal("System_Code"))
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Request_Category")).Equals(DBNull.Value)) Then
                    objApproval.Request_Category = sqlReader.GetString(sqlReader.GetOrdinal("Request_Category"))
                End If
                objApproval.System_Description = sqlReader.GetString(sqlReader.GetOrdinal("System_Description"))
                If objApproval.Request_Category = "Item" Then objApproval.System_Description = HttpUtility.HtmlDecode(objApproval.System_Description)

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Request_RefNo")).Equals(DBNull.Value)) Then
                    objApproval.Request_ID = sqlReader.GetString(sqlReader.GetOrdinal("Request_RefNo"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Request_SysNo")).Equals(DBNull.Value)) Then
                    objApproval.Request_Sys_No = sqlReader.GetString(sqlReader.GetOrdinal("Request_SysNo"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Creation_Date")).Equals(DBNull.Value)) Then
                    objApproval.Creation_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Emp_ID")).Equals(DBNull.Value)) Then
                    objApproval.Emp_ID = sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Emp_Name")).Equals(DBNull.Value)) Then
                    objApproval.Emp_Name = sqlReader.GetString(sqlReader.GetOrdinal("Emp_Name"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Request_Type")).Equals(DBNull.Value)) Then
                    objApproval.Request_Type = sqlReader.GetString(sqlReader.GetOrdinal("Request_Type"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Request_Type_Desc")).Equals(DBNull.Value)) Then
                    objApproval.Request_Type_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Request_Type_Desc"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("System_Description")).Equals(DBNull.Value)) Then
                    objApproval.System_Description = sqlReader.GetString(sqlReader.GetOrdinal("System_Description"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Request_Status")).Equals(DBNull.Value)) Then
                    objApproval.Status = sqlReader.GetString(sqlReader.GetOrdinal("Request_Status"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Request_Status_Desc")).Equals(DBNull.Value)) Then
                    objApproval.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Request_Status_Desc"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("System_Code")).Equals(DBNull.Value)) Then
                    objApproval.System_Code = sqlReader.GetString(sqlReader.GetOrdinal("System_Code"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Navigate_URL")).Equals(DBNull.Value)) Then
                    objApproval.Navigate_Url = sqlReader.GetString(sqlReader.GetOrdinal("Navigate_URL"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("User_Type")).Equals(DBNull.Value)) Then
                    objApproval.User_Type = sqlReader.GetString(sqlReader.GetOrdinal("User_type"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Reviewed_Comment_Count")).Equals(DBNull.Value)) Then
                    objApproval.Provider_Comment_Count = sqlReader.GetInt32(sqlReader.GetOrdinal("Reviewed_Comment_Count"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("System_Owner")).Equals(DBNull.Value)) Then
                    objApproval.System_Owner = sqlReader.GetString(sqlReader.GetOrdinal("System_Owner"))
                End If

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("HODApprover")).Equals(DBNull.Value)) Then
                    objApproval.HODApprover_ID = sqlReader.GetString(sqlReader.GetOrdinal("HODApprover"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver1")).Equals(DBNull.Value)) Then
                    objApproval.Approver1_ID = sqlReader.GetString(sqlReader.GetOrdinal("Approver1"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver2")).Equals(DBNull.Value)) Then
                    objApproval.Approver2_ID = sqlReader.GetString(sqlReader.GetOrdinal("Approver2"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("HODDelegatee")).Equals(DBNull.Value)) Then
                    objApproval.HODDelegatee_ID = sqlReader.GetString(sqlReader.GetOrdinal("HODDelegatee"))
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

                objApproval.Company_Code = GeneralManager.GetUAMSiteName
                If rStrRequestStatus = "0" Then
                    'PENDING FOR HOD APPROVAL
                    If objApproval.Status = GeneralManager.GetRequestStatusPendingHODApproval And (objApproval.HODApprover_ID = GeneralManager.GetCurrentUserID Or objApproval.HODDelegatee_ID = GeneralManager.GetCurrentUserID) Then
                        lstApproval.Add(objApproval)
                        Continue While
                    End If

                    'PENDING FOR ACCOUNT APPROVAL
                    If (objApproval.Status = GeneralManager.GetRequestStatusPendingAccountApproval) And (objApproval.Approver2_ID = GeneralManager.GetCurrentUserID Or objApproval.Delegatee2_ID = GeneralManager.GetCurrentUserID) Then
                        lstApproval.Add(objApproval)
                        Continue While
                    End If


                    'PENDING FOR APPLICATION OWNER APPROVAL
                    If (objApproval.Status = GeneralManager.GetRequestStatusPendingTopManagementApproval Or objApproval.Status = GeneralManager.GetRequestStatusPendingApplicationOwnerApproval) And (objApproval.Approver1_ID = GeneralManager.GetCurrentUserID Or objApproval.Delegatee1_ID = GeneralManager.GetCurrentUserID) Then
                        lstApproval.Add(objApproval)
                        Continue While
                    End If

                    'PENDING FOR CORP SEC APPROVAL
                    Dim objReviewerCS As User = UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupItemReviewerCS, rObjMessage)
                    If objApproval.Status = GeneralManager.GetRequestStatusPendingCorpSecApproval And objReviewerCS IsNot Nothing Then
                        Dim BankTokenRequestType = ItemBankTokenManager.GetRequestItemBankTokenType(objApproval.Request_Sys_No, rObjMessage)
                        If (BankTokenRequestType = "Non-Payroll") Then
                            Dim objGroupBTNPayroll As User = UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupBTNonePayroll, rObjMessage)
                            If (objGroupBTNPayroll IsNot Nothing) Then
                                lstApproval.Add(objApproval)
                            End If
                        ElseIf (BankTokenRequestType = "Payroll") Then
                            Dim objGroupBTPayroll As User = UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupBTPayroll, rObjMessage)
                            If (objGroupBTPayroll IsNot Nothing) Then
                                lstApproval.Add(objApproval)
                            End If
                        Else
                            lstApproval.Add(objApproval)
                        End If

                        Continue While
                    End If

                    'If objApproval.Approval_Condition_Code = GeneralManager.GetConditionTwoLevelAnd Then
                    '  If (objApproval.Approver1_ID = GeneralManager.GetCurrentUserID And objApproval.Approver1_By = "") Or (objApproval.Approver2_ID = GeneralManager.GetCurrentUserID And objApproval.Approver2_By = "" And objApproval.Approver1_By <> "") Or (objApproval.Delegatee1_ID = GeneralManager.GetCurrentUserID And objApproval.Approver1_By = "") Or (objApproval.Delegatee2_ID = GeneralManager.GetCurrentUserID And objApproval.Approver2_By = "" And objApproval.Approver1_By <> "") Then
                    '    lstApproval.Add(objApproval)
                    '    Continue While
                    '  End If

                    '  If objApproval.Approver1_ID = GeneralManager.GetCurrentUserID And objApproval.Approver1_By <> "" Then Continue While
                    '  If objApproval.Approver2_ID = GeneralManager.GetCurrentUserID And objApproval.Approver1_By = "" Then Continue While
                    '  If objApproval.Delegatee1_ID = GeneralManager.GetCurrentUserID And objApproval.Approver1_By <> "" Then Continue While
                    '  If objApproval.Delegatee2_ID = GeneralManager.GetCurrentUserID And objApproval.Approver1_By = "" Then Continue While

                    '  If objApproval.HODApprover_ID <> GeneralManager.GetCurrentUserID And objApproval.Approver1_ID <> GeneralManager.GetCurrentUserID And objApproval.Approver2_ID <> GeneralManager.GetCurrentUserID And objApproval.HODDelegatee_ID <> GeneralManager.GetCurrentUserID And objApproval.Delegatee1_ID <> GeneralManager.GetCurrentUserID And objApproval.Delegatee2_ID <> GeneralManager.GetCurrentUserID Then Continue While

                    'Else
                    '  Continue While
                    'End If
                Else
                    lstApproval.Add(objApproval)
                End If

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
                    'strSQL = strSQL & "            (select ItemApprovalMgt_Code from ItemApprovalMgt_Detail where Company_Code = @company_code and User_ID = @current_user_id) "
                    strSQL = strSQL & "            (	  select top 1 ItemApprovalMgt_Code from ItemApprovalMgt_Detail "
                    strSQL = strSQL & "            where User_ID = @current_user_id "
                    strSQL = strSQL & "            And Company_Code = @company_code "
                    strSQL = strSQL & " And (isnull([Type],'') = isnull((select top 1 [Type] from Request_Item_BankToken where Request_SysNo = @request_sysno order by type desc),'') or  "
                    strSQL = strSQL & "            isnull((Select top 1 [Type] from Request_Item_BankToken where Request_SysNo = @request_sysno order by type desc),'') = '') "
                    strSQL = strSQL & "            order by Creation_Date desc ) "
                    strSQL = strSQL & "         and a.Company_Code = @company_code "
                    strSQL = strSQL & "FOR XML PATH ('') "
                    strSQL = strSQL & ") as Item_Description"
                    '------------------------------------------------------------------------------------------------

                    sqlCmd.CommandText = strSQL
                    sqlCmd.Parameters.Clear()
                    sqlCmd.Parameters.AddWithValue("@current_user_id", lstApproval.Item(i).Approver1_ID)
                    sqlCmd.Parameters.AddWithValue("@request_sysno", lstApproval.Item(i).Request_Sys_No)
                    sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
                    sqlReader = sqlCmd.ExecuteReader()

                    If sqlReader.Read() Then
                        lstApproval.Item(i).System_Description = lstApproval.Item(i).System_Description & " (" & HttpUtility.HtmlDecode(sqlReader.GetString(sqlReader.GetOrdinal("Item_Description")).Remove(0, 1).Trim) & ")"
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

        'Return SortApprovalList(lstApproval, rStrSort)
        Return lstApproval

    End Function

    Public Shared Function GetApprovals(ByVal rStrCompanyCode As String, _
                                      ByVal rStrRequestCategory As String, ByVal rStrSystemDesc As String, _
                                      ByVal rStrAppOwner As String, ByVal rStrRequestType As String, _
                                      ByVal rStrEmployeeID As String, ByVal rStrEmployeeName As String, _
                                      ByVal rStrFromDate As String, ByVal rStrToDate As String, _
                                      ByVal rStrRequestStatus As String, _
                                      ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of Approval) 'ok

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
      If rStrRequestStatus = "0" Then
        strSQL = ""
        strSQL = strSQL & " Select * from ( "

        strSQL = strSQL & "   Select a.Company_Code,'System' Request_Category, a.Request_ID + '(' + d.System_Description + ')' as Request_RefNo, a.Request_ID as Request_SysNo, a.Creation_Date, "
        strSQL = strSQL & " 	  a.Emp_ID, b.Emp_Name, a.Request_Type, c.Description as Request_Type_Desc,"
        strSQL = strSQL & " 	  d.System_Description, a.Request_Status, e.Description as Request_Status_Desc, d.System_code, d.Navigate_URL, "
        strSQL = strSQL & "   a.User_Type, "
        strSQL = strSQL & "    0 as Reviewed_Comment_Count, d.System_Owner, "
        strSQL = strSQL & "            q.HOD_ID as HODApprover, r.Delegatee_ID as HODDelegatee, "
        strSQL = strSQL & "   d.Approver1_By as Approver1, d.Approver2_By as Approver2, g.Delegatee_ID as Delegatee1, h.Delegatee_ID as Delegatee2, d.ApprovalCondition_Code	"

        strSQL = strSQL & "  from Request_Head a"
        strSQL = strSQL & "   LEFT JOIN Employee_Head b ON a.Company_Code = b.Company_Code and a.Emp_ID = b.Emp_ID "
        strSQL = strSQL & "   LEFT JOIN SYS_RequestType c ON a.Company_Code = c.Company_Code and a.Request_Type = c.Code and c.Culture_Code = @culture_code "
        strSQL = strSQL & "   LEFT JOIN Master_System d ON a.Company_Code = d.Company_Code and d.System_Code = a.System_Code "
        strSQL = strSQL & "   LEFT JOIN SYS_RequestStatus e on a.Company_Code = e.Company_Code and a.Request_Status = e.Code and e.Culture_Code = @culture_code "


        strSQL = strSQL & "   Left Join Approval_Delegation g ON g.Company_Code = b.Company_Code and g.Approver_ID = d.Approver1_By and g.Delegatee_ID = @current_user_id and convert(varchar, GETDATE(), 112) between convert( varchar, g.Delegate_Period_From , 112) and convert( varchar,g.Delegate_Period_To, 112)"
        strSQL = strSQL & "   Left Join Approval_Delegation h ON h.Company_Code = b.Company_Code and h.Approver_ID = d.Approver2_By and h.Delegatee_ID = @current_user_id and convert(varchar, GETDATE(), 112) between convert( varchar, h.Delegate_Period_From , 112) and convert( varchar,h.Delegate_Period_To, 112)"
        strSQL = strSQL & "   Left Join Employee_Head q on q.Company_Code = a.Company_Code and q.Emp_ID = case when a.OnBehalf_By <> '' and a.OnBehalf_By = b.HOD_ID then a.OnBehalf_By else a.Request_By end	   "
        strSQL = strSQL & "   Left Join Approval_Delegation r ON r.Company_Code = q.Company_Code and r.Approver_ID = q.HOD_ID and r.Delegatee_ID = @current_user_id and convert(varchar, GETDATE(), 112) between convert( varchar, r.Delegate_Period_From , 112) and convert( varchar,r.Delegate_Period_To, 112) "

        strSQL = strSQL & "    WHERE a.Company_Code = @company_code "
        strSQL = strSQL & "		and a.Status = @status_active"
        strSQL = strSQL & "	  and (d.Approver1_By = @current_user_id or d.Approver2_By = @current_user_id  or q.HOD_ID = @current_user_id or q.HOD_ID is null or g.Approver_ID is not null or h.Approver_ID is not null or r.Approver_ID is not null)  "

        strSQL = strSQL & "    UNION "

        strSQL = strSQL & "     select a.Company_Code,'Item' Request_Category,  a.Request_RefNo, a.Request_SysNo, a.Creation_Date, "
        strSQL = strSQL & "       a.Emp_ID, b.Emp_Name, 'N' as Request_Type, 'New' as Request_Type_Desc,"
        strSQL = strSQL & "       ISNULL((SELECT STUFF("
        strSQL = strSQL & "                           (SELECT DISTINCT ',' + z.Description "
        strSQL = strSQL & "                            FROM	Request_Item_Detail RID "
        strSQL = strSQL & "                             LEFT JOIN Item_Head As y			On RID.Company_Code = y.Company_Code AND RID.Item_Code = y.Code"
        strSQL = strSQL & "                          LEFT JOIN Master_ItemCategory As x  On RID.Company_Code = x.Company_Code AND y.ItemCategory_Code = x.Code"
        strSQL = strSQL & "                        LEFT JOIN SYS_ItemProvider as z     On RID.Company_Code = z.Company_Code and z.Code = x.ItemProvider_Code and z.Culture_Code = @culture_code "
        strSQL = strSQL & "    WHERE a.Request_SysNo = RID.Request_SysNo"
        strSQL = strSQL & "    		                            AND RID.Company_Code = a.Company_Code "
        strSQL = strSQL & "    	                            AND RID.RequestItemDetail_Status IN ('A','AT') "
        strSQL = strSQL & "    	                            AND		x.ItemForm_Code				= 'P' "

        strSQL = strSQL & "                           FOR XML PATH ('') "
        strSQL = strSQL & "                        ), 1, 1, '')),'')  AS Item , "
        strSQL = strSQL & "   	  a.Request_Status, e.Description as Request_Status_Desc, 'ITEM', 'RequestItemEntry.aspx', "
        strSQL = strSQL & "     Request_Category as User_Type,  "
        strSQL = strSQL & "     (select count(distinct Request_Item_Remark.Reviewed_Comment + Request_Item_Remark.Provider_Code ) from Request_Item_Remark where a.Company_Code = Request_Item_Remark.Company_Code AND Request_Item_Remark.Request_SysNo = a.Request_SysNo AND LTRIM(RTRIM(ISNULL(Request_Item_Remark.Reviewed_Comment,''))) <> '' ) as Reviewed_Comment_Count, "
        strSQL = strSQL & "     '-' as System_Owner,"
        strSQL = strSQL & "     q.HOD_ID as HODApprover, r.Delegatee_ID as HODDelegatee, "
        strSQL = strSQL & "     i.User_ID as Approver1, '' as Approver2, g.Delegatee_ID as Delegatee1, '' as Delegatee2, '10' as ApprovalCondition_Code "

        strSQL = strSQL & "     from Request_Item_Head a "
        strSQL = strSQL & "      LEFT JOIN Employee_Head b ON a.Company_Code = b.Company_Code and a.Emp_ID = b.Emp_ID "
        strSQL = strSQL & "      LEFT JOIN Request_Item_Detail c ON c.Company_Code = a.Company_Code and c.Request_SysNo = a.Request_SysNo"
        strSQL = strSQL & "       LEFT JOIN SYS_RequestStatus e on a.Company_Code = e.Company_Code and a.Request_Status = e.Code and e.Culture_Code = @culture_code "

        strSQL = strSQL & "  LEFT JOIN Request_Item_Remark ir ON  a.Company_Code = ir.Company_Code AND ir.Request_SysNo = a.Request_SysNo AND LTRIM(RTRIM(ISNULL(ir.Reviewed_Comment,''))) <> ''"
        strSQL = strSQL & "    Left Join Item_Head n on n.Company_Code = a.Company_Code and n.Code = c.Item_Code  "
                'strSQL = strSQL & "    Left Join ItemApprovalMgt_Detail i on i.Company_Code = b.Company_Code AND i.ItemApprovalMgt_Code = n.ItemApprovalMgt_Code "
                strSQL = strSQL & "   OUTER APPLY  "
                strSQL = strSQL & "(select top 1 * from ItemApprovalMgt_Detail  "
                strSQL = strSQL & "   where ItemApprovalMgt_Code = n.ItemApprovalMgt_Code  "
                strSQL = strSQL & " And Company_Code = b.Company_Code "
                strSQL = strSQL & "   And (isnull([Type],'') = isnull((select top 1 [Type] from Request_Item_BankToken where Request_SysNo = a.Request_SysNo order by type desc),'') or   "
                strSQL = strSQL & "   isnull((Select top 1 [Type] from Request_Item_BankToken where Request_SysNo = a.Request_SysNo order by type desc),'') = '')  "
                strSQL = strSQL & "   order by Creation_Date desc  "
                strSQL = strSQL & "   ) As i "

                strSQL = strSQL & "       Left Join Approval_Delegation g ON g.Company_Code = b.Company_Code AND g.Approver_ID = i.User_ID and g.Delegatee_ID = @current_user_id and convert(varchar, GETDATE(), 112) between convert( varchar, g.Delegate_Period_From , 112) and convert( varchar,g.Delegate_Period_To, 112) "
        strSQL = strSQL & "	  Left Join Master_ItemCategory k ON k.Company_Code = b.Company_Code AND n.ItemCategory_Code = k.Code "
        strSQL = strSQL & "	  Left Join SYS_ItemProvider l ON l.Company_Code = k.Company_Code AND l.Code = k.ItemProvider_Code and l.Culture_Code = @culture_code "
        strSQL = strSQL & "	  Left Join Employee_Head q on q.Company_Code = a.Company_Code and q.Emp_ID = case when a.OnBehalf_By <> '' and a.OnBehalf_By = b.HOD_ID then a.OnBehalf_By else a.Request_By end	  "
        strSQL = strSQL & "	  Left Join Approval_Delegation r ON r.Company_Code = q.Company_Code and r.Approver_ID = q.HOD_ID and r.Delegatee_ID = @current_user_id and convert(varchar, GETDATE(), 112) between convert( varchar, r.Delegate_Period_From , 112) and convert( varchar,r.Delegate_Period_To, 112) "



        strSQL = strSQL & "      WHERE a.Company_Code = @company_code "
        strSQL = strSQL & "          and a.Status = @status_active "
        strSQL = strSQL & "              and (i.User_ID = @current_user_id or q.HOD_ID = @current_user_id or g.Approver_ID is not null or r.Approver_ID is not null or a.Request_Status = @request_status_pendingcorpsec) "

        strSQL = strSQL & " ) as Result "
        strSQL = strSQL & " WHERE (Result.Request_Category = @request_category or @request_category is null) "
        strSQL = strSQL & "     and (Result.Request_RefNo like @request_system_desc or @request_system_desc is null) "
        strSQL = strSQL & "     and (Result.System_Owner like @app_owner or @app_owner is null) "
        strSQL = strSQL & "     and (Result.Request_Type = @request_type or @request_type is null) "
        strSQL = strSQL & "     and (Result.Emp_Name like @request_emp_name or @request_emp_name is null) "
        strSQL = strSQL & "     and (Result.Emp_ID like @request_emp_id or @request_emp_id is null) "
        strSQL = strSQL & "     and (cast(CONVERT(varchar(10),Result.Creation_Date,120) as datetime) between isnull(@date_from,'1-Jan-1990') and isnull(@date_to,'31-Dec-2099'))"

        strSQL = strSQL & "   and Result.Request_status  in (@request_status_pendinghodapproval,@request_status_pendingAccApproval,@request_status_pendingtopmanagement,@request_status_pendingappowner, @request_status_pendingcorpsec) "



        strSQL = strSQL & "Order  By " & ApprovalDB.GetApprovalTableSortBy(rStrSort) & " "
      Else

        strSQL = ""
        strSQL = strSQL & " Select * from ( "

        strSQL = strSQL & "    Select a.Company_Code,'System' Request_Category, a.Request_ID + '(' + d.System_Description + ')' as Request_RefNo, a.Request_ID as Request_SysNo, f.Action_Date as Creation_Date, "
        strSQL = strSQL & "	  a.Emp_ID, b.Emp_Name, a.Request_Type, c.Description as Request_Type_Desc,"
        strSQL = strSQL & " 	  d.System_Description, f.Next_Status as Request_Status, f.Previous_Status, e.Description as Request_Status_Desc, d.System_code, d.Navigate_URL, "
        strSQL = strSQL & "   a.User_Type , 0 as Reviewed_Comment_Count, d.System_Owner, "
        strSQL = strSQL & "            q.HOD_ID as HODApprover, r.Delegatee_ID as HODDelegatee, "
        strSQL = strSQL & "   d.Approver1_By as Approver1, d.Approver2_By as Approver2, g.Delegatee_ID as Delegatee1, h.Delegatee_ID as Delegatee2, d.ApprovalCondition_Code	"

        strSQL = strSQL & "  from Request_Head a"
        strSQL = strSQL & "   LEFT JOIN Employee_Head b ON a.Company_Code = b.Company_Code and a.Emp_ID = b.Emp_ID "
        strSQL = strSQL & "   LEFT JOIN SYS_RequestType c ON a.Company_Code = c.Company_Code and a.Request_Type = c.Code and c.Culture_Code = @culture_code "
        strSQL = strSQL & "   LEFT JOIN Master_System d ON a.Company_Code = d.Company_Code and d.System_Code = a.System_Code "

        strSQL = strSQL & "  LEFT JOIN Request_Action f on a.Company_Code = a.Company_Code and a.Request_ID = f.Request_ID"
        strSQL = strSQL & "   LEFT JOIN SYS_RequestStatus e on a.Company_Code = e.Company_Code and f.Next_Status = e.Code and e.Culture_Code = @culture_code "

        strSQL = strSQL & "   Left Join Approval_Delegation g ON g.Company_Code = b.Company_Code and g.Approver_ID = d.Approver1_By and g.Delegatee_ID = @current_user_id and convert(varchar, GETDATE(), 112) between convert( varchar, g.Delegate_Period_From , 112) and convert( varchar,g.Delegate_Period_To, 112)"
        strSQL = strSQL & "   Left Join Approval_Delegation h ON h.Company_Code = b.Company_Code and h.Approver_ID = d.Approver2_By and h.Delegatee_ID = @current_user_id and convert(varchar, GETDATE(), 112) between convert( varchar, h.Delegate_Period_From , 112) and convert( varchar,h.Delegate_Period_To, 112)"
        strSQL = strSQL & "   Left Join Employee_Head q on q.Company_Code = a.Company_Code and q.Emp_ID = a.Request_By  "
        strSQL = strSQL & "   Left Join Approval_Delegation r ON r.Company_Code = q.Company_Code and r.Approver_ID = q.HOD_ID and r.Delegatee_ID = @current_user_id and convert(varchar, GETDATE(), 112) between convert( varchar, r.Delegate_Period_From , 112) and convert( varchar,r.Delegate_Period_To, 112) "

        strSQL = strSQL & "  WHERE a.Company_Code = @company_code "
        strSQL = strSQL & " 	and a.Status = @status_active "

        strSQL = strSQL & " 	and f.Action_By =  @current_user_id "

        strSQL = strSQL & "  union"

        strSQL = strSQL & "  select a.Company_Code,'Item' Request_Category,  a.Request_RefNo, a.Request_SysNo, f.Action_Date, "
        strSQL = strSQL & "   a.Emp_ID, b.Emp_Name, 'N' as Request_Type, 'New' as Request_Type_Desc,"
        strSQL = strSQL & "   ISNULL((SELECT STUFF("
        strSQL = strSQL & "     (SELECT DISTINCT ',' + z.Description "
        strSQL = strSQL & "      FROM	Request_Item_Detail RID "
        strSQL = strSQL & "       LEFT JOIN Item_Head As y			On RID.Company_Code = y.Company_Code AND RID.Item_Code = y.Code"
        strSQL = strSQL & "    LEFT JOIN Master_ItemCategory As x  On RID.Company_Code = x.Company_Code AND y.ItemCategory_Code = x.Code"
        strSQL = strSQL & "   LEFT JOIN SYS_ItemProvider as z     On RID.Company_Code = z.Company_Code and z.Code = x.ItemProvider_Code and z.Culture_Code = @culture_code "
        strSQL = strSQL & "   WHERE a.Request_SysNo = RID.Request_SysNo"
        strSQL = strSQL & "      AND RID.Company_Code = a.Company_Code "
        strSQL = strSQL & "    AND RID.RequestItemDetail_Status IN ('A','AT') "
        strSQL = strSQL & "           AND		x.ItemForm_Code				= 'P' "

        strSQL = strSQL & "        FOR XML PATH ('') "
        strSQL = strSQL & "      ), 1, 1, '')),'')  AS Item , "
        strSQL = strSQL & "   f.Next_Status as Request_Status, f.Previous_Status, e.Description as Request_Status_Desc, 'ITEM', 'RequestItemEntry.aspx', "
        strSQL = strSQL & "   'I' User_Type ,(select count(distinct Request_Item_Remark.Reviewed_Comment + Request_Item_Remark.Provider_Code ) from Request_Item_Remark where a.Company_Code = Request_Item_Remark.Company_Code AND Request_Item_Remark.Request_SysNo = a.Request_SysNo AND LTRIM(RTRIM(ISNULL(Request_Item_Remark.Reviewed_Comment,''))) <> '' )as Reviewed_Comment_Count,"
        strSQL = strSQL & "    '-' as System_Owner, "
        strSQL = strSQL & "     q.HOD_ID as HODApprover, r.Delegatee_ID as HODDelegatee, "
        strSQL = strSQL & "     i.User_ID as Approver1, '' as Approver2, g.Delegatee_ID as Delegatee1, '' as Delegatee2, '10' as ApprovalCondition_Code "

        strSQL = strSQL & "  from Request_Item_Head a "
        strSQL = strSQL & "  LEFT JOIN Employee_Head b ON a.Company_Code = b.Company_Code and a.Emp_ID = b.Emp_ID "
        strSQL = strSQL & "  LEFT JOIN Request_Item_Detail c ON c.Company_Code = a.Company_Code and c.Request_SysNo = a.Request_SysNo"

        strSQL = strSQL & "  LEFT JOIN Request_Item_Remark ir ON  a.Company_Code = ir.Company_Code AND ir.Request_SysNo = a.Request_SysNo AND LTRIM(RTRIM(ISNULL(ir.Reviewed_Comment,''))) <> ''"
        strSQL = strSQL & "   Left Join Item_Head n on n.Company_Code = a.Company_Code and n.Code = c.Item_Code  "
                'strSQL = strSQL & "  Left Join ItemApprovalMgt_Detail i on i.Company_Code = b.Company_Code AND i.ItemApprovalMgt_Code = n.ItemApprovalMgt_Code "
                strSQL = strSQL & "   OUTER APPLY  "
                strSQL = strSQL & "(select top 1 * from ItemApprovalMgt_Detail  "
                strSQL = strSQL & "   where ItemApprovalMgt_Code = n.ItemApprovalMgt_Code  "
                strSQL = strSQL & " And Company_Code = b.Company_Code "
                strSQL = strSQL & "   And (isnull([Type],'') = isnull((select top 1 [Type] from Request_Item_BankToken where Request_SysNo = a.Request_SysNo order by type desc),'') or   "
                strSQL = strSQL & "   isnull((Select top 1 [Type] from Request_Item_BankToken where Request_SysNo = a.Request_SysNo order by type desc),'') = '')  "
                strSQL = strSQL & "   order by Creation_Date desc  "
                strSQL = strSQL & "   ) As i "

                strSQL = strSQL & "   LEFT JOIN Request_Action f On a.Company_Code = a.Company_Code And a.Request_SysNo = f.Request_ID"
        strSQL = strSQL & "       Left Join Approval_Delegation g On g.Company_Code = b.Company_Code And g.Approver_ID = i.User_ID And g.Delegatee_ID = @current_user_id And convert(varchar, GETDATE(), 112) between convert( varchar, g.Delegate_Period_From , 112) And convert( varchar,g.Delegate_Period_To, 112) "

        strSQL = strSQL & "   LEFT JOIN SYS_RequestStatus e On a.Company_Code = e.Company_Code And f.Next_Status = e.Code And e.Culture_Code = @culture_code "
        strSQL = strSQL & "	  Left Join Employee_Head q On q.Company_Code = a.Company_Code And q.Emp_ID = a.Request_By "
        strSQL = strSQL & "	  Left Join Approval_Delegation r On r.Company_Code = q.Company_Code And r.Approver_ID = q.HOD_ID And r.Delegatee_ID = @current_user_id And convert(varchar, GETDATE(), 112) between convert( varchar, r.Delegate_Period_From , 112) And convert( varchar,r.Delegate_Period_To, 112) "



        strSQL = strSQL & "   WHERE a.Company_Code = @company_code "
        strSQL = strSQL & "    And a.Status = @status_active "

        strSQL = strSQL & " 	And f.Action_By = @current_user_id "


        strSQL = strSQL & " ) As Result "
        strSQL = strSQL & " WHERE (Result.Request_Category = @request_category Or @request_category Is null) "
        strSQL = strSQL & "     And (Result.Request_RefNo Like @request_system_desc Or @request_system_desc Is null) "
        strSQL = strSQL & "     And (Result.System_Owner Like @app_owner Or @app_owner Is null) "
        strSQL = strSQL & "     And (Result.Request_Type = @request_type Or @request_type Is null) "
        strSQL = strSQL & "     And (Result.Emp_Name Like @request_emp_name Or @request_emp_name Is null) "
        strSQL = strSQL & "     And (Result.Emp_ID Like @request_emp_id Or @request_emp_id Is null) "
        strSQL = strSQL & "     And (cast(CONVERT(varchar(10),Result.Creation_Date,120) As datetime) between isnull(@date_from,'1-Jan-1990') and isnull(@date_to,'31-Dec-2099'))"

        strSQL = strSQL & "   and Result.Previous_Status  in (@request_status_pendinghodapproval,@request_status_pendingAccApproval,@request_status_pendingtopmanagement,@request_status_pendingappowner) "
        strSQL = strSQL & "   and Result.Request_Type not in (@request_type_massdisable, @request_type_resetpassword) "
        If rStrRequestStatus = "2" Then
          strSQL = strSQL & "    and Result.Request_Status <> @request_status_rejected "
        ElseIf rStrRequestStatus = "3" Then
          strSQL = strSQL & "    and Result.Request_Status = @request_status_rejected "
        End If

        strSQL = strSQL & "Order  By " & ApprovalDB.GetApprovalTableSortBy(rStrSort) & " "
      End If
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()

      sqlCmd.Parameters.AddWithValue("@current_user_id", GeneralManager.GetCurrentUserID)
      sqlCmd.Parameters.AddWithValue("@status_active", GeneralManager.GetStatusActive)

      sqlCmd.Parameters.AddWithValue("@request_type_massdisable", GeneralManager.GetRequestDisable)
      sqlCmd.Parameters.AddWithValue("@request_type_resetpassword", GeneralManager.GetRequestResetPassword)

      sqlCmd.Parameters.AddWithValue("@request_status_rejected", GeneralManager.GetRequestStatusRejected)
      sqlCmd.Parameters.AddWithValue("@request_status_pendinghodapproval", GeneralManager.GetRequestStatusPendingHODApproval)
      sqlCmd.Parameters.AddWithValue("@request_status_pendingAccApproval", GeneralManager.GetRequestStatusPendingAccountApproval)
      sqlCmd.Parameters.AddWithValue("@request_status_pendingtopmanagement", GeneralManager.GetRequestStatusPendingTopManagementApproval)
      sqlCmd.Parameters.AddWithValue("@request_status_pendingappowner", GeneralManager.GetRequestStatusPendingApplicationOwnerApproval)
      sqlCmd.Parameters.AddWithValue("@request_status_pendingcorpsec", GeneralManager.GetRequestStatusPendingCorpSecApproval)
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      If rStrRequestCategory Is Nothing Then rStrRequestCategory = ""
      sqlCmd.Parameters.AddWithValue("@request_category", IIf(rStrRequestCategory = "", DBNull.Value, rStrRequestCategory))
      If rStrSystemDesc Is Nothing Then rStrSystemDesc = ""
      sqlCmd.Parameters.AddWithValue("@request_system_desc", IIf(rStrSystemDesc = "", DBNull.Value, "%" & rStrSystemDesc & "%"))
      If rStrSystemDesc Is Nothing Then rStrAppOwner = ""
      sqlCmd.Parameters.AddWithValue("@app_owner", IIf(rStrAppOwner = "", DBNull.Value, "%" & rStrAppOwner & "%"))
      If rStrRequestType Is Nothing Then rStrRequestType = ""
      sqlCmd.Parameters.AddWithValue("@request_type", IIf(rStrRequestType = "", DBNull.Value, rStrRequestType))
      If rStrEmployeeName Is Nothing Then rStrEmployeeName = ""
      sqlCmd.Parameters.AddWithValue("@request_emp_name", IIf(rStrEmployeeName = "", DBNull.Value, "%" & rStrEmployeeName & "%"))
      If rStrEmployeeID Is Nothing Then rStrEmployeeID = ""
      sqlCmd.Parameters.AddWithValue("@request_emp_id", IIf(rStrEmployeeID = "", DBNull.Value, "%" & rStrEmployeeID & "%"))
      If rStrFromDate Is Nothing Then rStrFromDate = ""
      sqlCmd.Parameters.AddWithValue("@date_from", IIf(rStrFromDate = "", DBNull.Value, rStrFromDate))
      If rStrToDate Is Nothing Then rStrToDate = ""
      sqlCmd.Parameters.AddWithValue("@date_to", IIf(rStrToDate = "", DBNull.Value, rStrToDate))
      sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
      sqlReader = sqlCmd.ExecuteReader()

      While sqlReader.Read()
        objApproval = New Approval()

        objApproval.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
        objApproval.System_Code = sqlReader.GetString(sqlReader.GetOrdinal("System_Code"))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Request_Category")).Equals(DBNull.Value)) Then
          objApproval.Request_Category = sqlReader.GetString(sqlReader.GetOrdinal("Request_Category"))
        End If
        objApproval.System_Description = sqlReader.GetString(sqlReader.GetOrdinal("System_Description"))
        If objApproval.Request_Category = "Item" Then objApproval.System_Description = HttpUtility.HtmlDecode(objApproval.System_Description)

        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Request_RefNo")).Equals(DBNull.Value)) Then
          objApproval.Request_ID = sqlReader.GetString(sqlReader.GetOrdinal("Request_RefNo"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Request_SysNo")).Equals(DBNull.Value)) Then
          objApproval.Request_Sys_No = sqlReader.GetString(sqlReader.GetOrdinal("Request_SysNo"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Creation_Date")).Equals(DBNull.Value)) Then
          objApproval.Creation_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Emp_ID")).Equals(DBNull.Value)) Then
          objApproval.Emp_ID = sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Emp_Name")).Equals(DBNull.Value)) Then
          objApproval.Emp_Name = sqlReader.GetString(sqlReader.GetOrdinal("Emp_Name"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Request_Type")).Equals(DBNull.Value)) Then
          objApproval.Request_Type = sqlReader.GetString(sqlReader.GetOrdinal("Request_Type"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Request_Type_Desc")).Equals(DBNull.Value)) Then
          objApproval.Request_Type_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Request_Type_Desc"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("System_Description")).Equals(DBNull.Value)) Then
          objApproval.System_Description = sqlReader.GetString(sqlReader.GetOrdinal("System_Description"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Request_Status")).Equals(DBNull.Value)) Then
          objApproval.Status = sqlReader.GetString(sqlReader.GetOrdinal("Request_Status"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Request_Status_Desc")).Equals(DBNull.Value)) Then
          objApproval.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Request_Status_Desc"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("System_Code")).Equals(DBNull.Value)) Then
          objApproval.System_Code = sqlReader.GetString(sqlReader.GetOrdinal("System_Code"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Navigate_URL")).Equals(DBNull.Value)) Then
          objApproval.Navigate_Url = sqlReader.GetString(sqlReader.GetOrdinal("Navigate_URL"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("User_Type")).Equals(DBNull.Value)) Then
          objApproval.User_Type = sqlReader.GetString(sqlReader.GetOrdinal("User_type"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Reviewed_Comment_Count")).Equals(DBNull.Value)) Then
          objApproval.Provider_Comment_Count = sqlReader.GetInt32(sqlReader.GetOrdinal("Reviewed_Comment_Count"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("System_Owner")).Equals(DBNull.Value)) Then
          objApproval.System_Owner = sqlReader.GetString(sqlReader.GetOrdinal("System_Owner"))
        End If

        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("HODApprover")).Equals(DBNull.Value)) Then
          objApproval.HODApprover_ID = sqlReader.GetString(sqlReader.GetOrdinal("HODApprover"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver1")).Equals(DBNull.Value)) Then
          objApproval.Approver1_ID = sqlReader.GetString(sqlReader.GetOrdinal("Approver1"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver2")).Equals(DBNull.Value)) Then
          objApproval.Approver2_ID = sqlReader.GetString(sqlReader.GetOrdinal("Approver2"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("HODDelegatee")).Equals(DBNull.Value)) Then
          objApproval.HODDelegatee_ID = sqlReader.GetString(sqlReader.GetOrdinal("HODDelegatee"))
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


                If rStrRequestStatus = "0" Then
          'PENDING FOR HOD APPROVAL
                If objApproval.Status = GeneralManager.GetRequestStatusPendingHODApproval And (objApproval.HODApprover_ID = GeneralManager.GetCurrentUserID Or objApproval.HODDelegatee_ID = GeneralManager.GetCurrentUserID) Then
            lstApproval.Add(objApproval)
            Continue While
          End If 

          'PENDING FOR ACCOUNT APPROVAL
          If (objApproval.Status = GeneralManager.GetRequestStatusPendingAccountApproval) And (objApproval.Approver2_ID = GeneralManager.GetCurrentUserID Or objApproval.Delegatee2_ID = GeneralManager.GetCurrentUserID) Then
            lstApproval.Add(objApproval)
            Continue While
          End If


          'PENDING FOR APPLICATION OWNER APPROVAL
          If (objApproval.Status = GeneralManager.GetRequestStatusPendingTopManagementApproval Or objApproval.Status = GeneralManager.GetRequestStatusPendingApplicationOwnerApproval) And (objApproval.Approver1_ID = GeneralManager.GetCurrentUserID Or objApproval.Delegatee1_ID = GeneralManager.GetCurrentUserID) Then
            lstApproval.Add(objApproval)
            Continue While
          End If

          'PENDING FOR CORP SEC APPROVAL
          Dim objReviewerCS As User = UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupItemReviewerCS, rObjMessage)
                    If objApproval.Status = GeneralManager.GetRequestStatusPendingCorpSecApproval And objReviewerCS IsNot Nothing Then
                        Dim BankTokenRequestType = ItemBankTokenManager.GetRequestItemBankTokenType(objApproval.Request_Sys_No, rObjMessage)
                        If (BankTokenRequestType = "Non-Payroll") Then
                            Dim objGroupBTNPayroll As User = UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupBTNonePayroll, rObjMessage)
                            If (objGroupBTNPayroll IsNot Nothing) Then
                                lstApproval.Add(objApproval)
                            End If
                        ElseIf (BankTokenRequestType = "Payroll") Then
                            Dim objGroupBTPayroll As User = UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupBTPayroll, rObjMessage)
                            If (objGroupBTPayroll IsNot Nothing) Then
                                lstApproval.Add(objApproval)
                            End If
                        Else
                            lstApproval.Add(objApproval)
                        End If

                        Continue While
                    End If

                    'If objApproval.Approval_Condition_Code = GeneralManager.GetConditionTwoLevelAnd Then
                    '  If (objApproval.Approver1_ID = GeneralManager.GetCurrentUserID And objApproval.Approver1_By = "") Or (objApproval.Approver2_ID = GeneralManager.GetCurrentUserID And objApproval.Approver2_By = "" And objApproval.Approver1_By <> "") Or (objApproval.Delegatee1_ID = GeneralManager.GetCurrentUserID And objApproval.Approver1_By = "") Or (objApproval.Delegatee2_ID = GeneralManager.GetCurrentUserID And objApproval.Approver2_By = "" And objApproval.Approver1_By <> "") Then
                    '    lstApproval.Add(objApproval)
                    '    Continue While
                    '  End If

                    '  If objApproval.Approver1_ID = GeneralManager.GetCurrentUserID And objApproval.Approver1_By <> "" Then Continue While
                    '  If objApproval.Approver2_ID = GeneralManager.GetCurrentUserID And objApproval.Approver1_By = "" Then Continue While
                    '  If objApproval.Delegatee1_ID = GeneralManager.GetCurrentUserID And objApproval.Approver1_By <> "" Then Continue While
                    '  If objApproval.Delegatee2_ID = GeneralManager.GetCurrentUserID And objApproval.Approver1_By = "" Then Continue While

                    '  If objApproval.HODApprover_ID <> GeneralManager.GetCurrentUserID And objApproval.Approver1_ID <> GeneralManager.GetCurrentUserID And objApproval.Approver2_ID <> GeneralManager.GetCurrentUserID And objApproval.HODDelegatee_ID <> GeneralManager.GetCurrentUserID And objApproval.Delegatee1_ID <> GeneralManager.GetCurrentUserID And objApproval.Delegatee2_ID <> GeneralManager.GetCurrentUserID Then Continue While

                    'Else
                    '  Continue While
                    'End If
                Else
          lstApproval.Add(objApproval)
        End If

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
                    'strSQL = strSQL & "            (select ItemApprovalMgt_Code from ItemApprovalMgt_Detail where Company_Code = @company_code and User_ID = @current_user_id) "
                    strSQL = strSQL & "            (	  select top 1 ItemApprovalMgt_Code from ItemApprovalMgt_Detail "
                    strSQL = strSQL & "            where User_ID = @current_user_id "
                    strSQL = strSQL & "            And Company_Code = @company_code "
                    strSQL = strSQL & " And (isnull([Type],'') = isnull((select top 1 [Type] from Request_Item_BankToken where Request_SysNo = @request_sysno order by type desc),'') or  "
                    strSQL = strSQL & "            isnull((Select top 1 [Type] from Request_Item_BankToken where Request_SysNo = @request_sysno order by type desc),'') = '') "
                    strSQL = strSQL & "            order by Creation_Date desc ) "
                    strSQL = strSQL & " And a.Company_Code = @company_code "
          strSQL = strSQL & "FOR XML PATH ('') "
          strSQL = strSQL & ") as Item_Description"
          '------------------------------------------------------------------------------------------------

          sqlCmd.CommandText = strSQL
          sqlCmd.Parameters.Clear()
          sqlCmd.Parameters.AddWithValue("@current_user_id", lstApproval.Item(i).Approver1_ID)
          sqlCmd.Parameters.AddWithValue("@request_sysno", lstApproval.Item(i).Request_Sys_No)
          sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
          sqlReader = sqlCmd.ExecuteReader()

          If sqlReader.Read() Then
            lstApproval.Item(i).System_Description = lstApproval.Item(i).System_Description & " (" & HttpUtility.HtmlDecode(sqlReader.GetString(sqlReader.GetOrdinal("Item_Description")).Remove(0, 1).Trim) & ")"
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

    'Return SortApprovalList(lstApproval, rStrSort)
    Return lstApproval

  End Function


  'Public Shared Function GetApprovals(ByVal rStrCompanyCode As String, ByVal rStrSystemDesc As String, ByVal rStrSystemCompanyName As String, ByVal rStrUserID As String, ByVal rStrUserName As String, ByVal rStrRequestType As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of Approval) 'ok

  '  '-----------------------------------------------------------------------------------------
  '  '---  1. This section bind users records.                                            ---
  '  '-----------------------------------------------------------------------------------------

  '  Dim objApproval As Approval
  '  Dim conSQL As SqlConnection
  '  Dim sqlCmd As SqlCommand
  '  Dim sqlReader As SqlDataReader
  '  Dim lstApproval As List(Of Approval) = New List(Of Approval)
  '  Dim strSQL As String = ""
  '  Dim i As Integer = 0

  '  Dim lstSystemCode As List(Of String) = New List(Of String)

  '  conSQL = New SqlConnection(GeneralManager.GetConnectionString())
  '  conSQL.Open()

  '  Try

  '    sqlCmd = New SqlCommand()
  '    sqlCmd.Connection = conSQL

  '    '------------------------------------------------------------------------------------------------
  '    strSQL = ""
  '    strSQL = strSQL & "select DISTINCT a.Unikey, a.Company_Code, a.User_ID, a.User_Name, a.System_Code, b.System_Description , b.System_CompanyName, b.System_Owner, a.Request_Type, c.Description as Request_Type_Desc, a.Status, d.Description as Status_Desc, "
  '    strSQL = strSQL & "       a.HODApprover_By, p.User_Name as HODApprover_ByName, a.HODApprover_Date, a.HODApprover_Remark, "
  '    strSQL = strSQL & "       a.Approver1_By, e.User_Name as Approver1_ByName, a.Approver1_Date, a.Approver1_Remark, a.Approver2_By, f.User_Name as Approver2_ByName, a.Approver2_Date, a.Approver2_Remark, b.Navigate_URL, "
  '    strSQL = strSQL & "       q.HOD_ID as HODApprover, r.Delegatee_ID as HODDelegatee, "
  '    strSQL = strSQL & "       b.Approver1_By as Approver1, b.Approver2_By as Approver2, g.Delegatee_ID as Delegatee1, h.Delegatee_ID as Delegatee2, b.ApprovalCondition_Code, a.Request_SysNo,'0' as Reviewed_Comment_Count "
  '    strSQL = strSQL & "From   Approval_Head a  "
  '    strSQL = strSQL & "         Inner Join Master_System b ON a.Company_Code = b.Company_Code AND a.System_Code = b.System_Code "
  '    strSQL = strSQL & "         Left Join SYS_RequestType c ON a.Company_Code = c.Company_Code AND a.Request_Type = c.Code "
  '    strSQL = strSQL & "         Left Join SYS_ApprovalStatus d ON d.Company_Code = a.Company_Code and d.Code = a.Status  "
  '    strSQL = strSQL & "         Left Join User_Head e ON e.Company_Code = a.Company_Code AND e.User_ID = a.Approver1_By "
  '    strSQL = strSQL & "         Left Join User_Head f ON f.Company_Code = a.Company_Code AND f.User_ID = a.Approver2_By "
  '    strSQL = strSQL & "         Left Join User_Head p on p.Company_Code = a.Company_Code and p.User_ID = a.HODApprover_By "
  '    strSQL = strSQL & "         Left Join Approval_Delegation g ON g.Company_Code = b.Company_Code and g.Approver_ID = b.Approver1_By and g.Delegatee_ID = @current_user_id and convert(varchar, GETDATE(), 112) between convert( varchar, g.Delegate_Period_From , 112) and convert( varchar,g.Delegate_Period_To, 112)"
  '    strSQL = strSQL & "         Left Join Approval_Delegation h ON h.Company_Code = b.Company_Code and h.Approver_ID = b.Approver2_By and h.Delegatee_ID = @current_user_id and convert(varchar, GETDATE(), 112) between convert( varchar, h.Delegate_Period_From , 112) and convert( varchar,h.Delegate_Period_To, 112)"
  '    strSQL = strSQL & "         Left Join Employee_Head q on q.Company_Code = a.Company_Code and q.Emp_ID = a.LastUpdated_By "
  '    strSQL = strSQL & "         Left Join Approval_Delegation r ON r.Company_Code = q.Company_Code and r.Approver_ID = q.HOD_ID and r.Delegatee_ID = @current_user_id and convert(varchar, GETDATE(), 112) between convert( varchar, r.Delegate_Period_From , 112) and convert( varchar,r.Delegate_Period_To, 112) "
  '    strSQL = strSQL & "Where  (a.User_ID = @user_id or @user_id is null) and "
  '    strSQL = strSQL & "       (a.User_Name like @user_name or @user_name is null) and "
  '    strSQL = strSQL & "       (b.System_Description like @system_desc or @system_desc is null) and "
  '    strSQL = strSQL & "       (b.System_Owner like @system_company_name or @system_company_name is null) and "
  '    strSQL = strSQL & "       (a.Request_Type like @request_type or @request_type is null) and "
  '    strSQL = strSQL & "       (b.Approver1_By = @current_user_id or b.Approver2_By = @current_user_id  or q.HOD_ID = @current_user_id or q.HOD_ID is null or g.Approver_ID is not null or h.Approver_ID is not null or r.Approver_ID is not null) and "
  '    strSQL = strSQL & "       (a.Status = @pending_status or a.Status = @pending_hod_status) and "
  '    strSQL = strSQL & "       a.Company_Code = @company_code  "

  '    strSQL = strSQL & " UNION "


  '    strSQL = strSQL & " select DISTINCT 0 as Unikey, a.Company_Code, a.User_ID, a.User_Name, a.Request_SysNo as System_Code, b.Request_RefNo as System_Description , '' as System_CompanyName, '-' as System_Owner, a.Request_Type, c.Description as Request_Type_Desc, a.Status, d.Description as Status_Desc, "
  '    strSQL = strSQL & "       a.HODApprover_By, p.User_Name as HODApprover_ByName, convert(datetime,CONVERT(nvarchar, a.HODApprover_Date,111)) as HODApprover_Date, a.HODApprover_Remark, "
  '    strSQL = strSQL & "       a.Approver1_By, e.User_Name as Approver1_ByName, a.Approver1_Date, a.Approver1_Remark, a.Approver2_By, f.User_Name as Approver2_ByName, a.Approver2_Date, a.Approver2_Remark, '' as Navigate_URL, "
  '    strSQL = strSQL & "       q.HOD_ID as HODApprover, r.Delegatee_ID as HODDelegatee, "
  '    strSQL = strSQL & "       i.User_ID as Approver1, '' as Approver2, g.Delegatee_ID as Delegatee1, '' as Delegatee2, '" & GeneralManager.GetConditionOneLevel & "' as ApprovalCondition_Code, a.Request_SysNo "
  '    strSQL = strSQL & "       ,count(distinct ir.Reviewed_Comment + ir.Provider_Code ) as Reviewed_Comment_Count "
  '    strSQL = strSQL & "From   Approval_Head a  "
  '    strSQL = strSQL & "         Inner Join Request_Item_Head b ON a.Company_Code = b.Company_Code AND a.Request_SysNo = b.Request_SysNo "
  '    strSQL = strSQL & "         LEFT JOIN Request_Item_Remark ir ON  a.Company_Code = ir.Company_Code AND ir.Request_SysNo = b.Request_SysNo AND LTRIM(RTRIM(ISNULL(ir.Reviewed_Comment,''))) <> ''"
  '    strSQL = strSQL & "         Left Join Item_Head n on n.Company_Code = a.Company_Code and n.Code = a.System_Code "
  '    strSQL = strSQL & "         Left Join ItemApprovalMgt_Detail i on i.Company_Code = b.Company_Code AND i.ItemApprovalMgt_Code = n.ItemApprovalMgt_Code "
  '    strSQL = strSQL & "         Left Join SYS_RequestType c ON a.Company_Code = c.Company_Code AND a.Request_Type = c.Code "
  '    strSQL = strSQL & "         Left Join SYS_ApprovalStatus d ON d.Company_Code = a.Company_Code and d.Code = a.Status  "
  '    strSQL = strSQL & "         Left Join User_Head e ON e.Company_Code = a.Company_Code AND e.User_ID = a.Approver1_By "
  '    strSQL = strSQL & "         Left Join User_Head f ON f.Company_Code = a.Company_Code AND f.User_ID = a.Approver2_By "
  '    strSQL = strSQL & "         Left Join User_Head p on p.Company_Code = a.Company_Code and p.User_ID = a.HODApprover_By "
  '    strSQL = strSQL & "         Left Join Approval_Delegation g ON g.Company_Code = b.Company_Code AND g.Approver_ID = i.User_ID and g.Delegatee_ID = @current_user_id and convert(varchar, GETDATE(), 112) between convert( varchar, g.Delegate_Period_From , 112) and convert( varchar,g.Delegate_Period_To, 112) "
  '    strSQL = strSQL & "         Left Join Master_ItemCategory k ON k.Company_Code = b.Company_Code AND n.ItemCategory_Code = k.Code "
  '    strSQL = strSQL & "         Left Join SYS_ItemProvider l ON l.Company_Code = k.Company_Code AND l.Code = k.ItemProvider_Code "
  '    strSQL = strSQL & "         Left Join Employee_Head q on q.Company_Code = a.Company_Code and q.Emp_ID = a.LastUpdated_By "
  '    strSQL = strSQL & "         Left Join Approval_Delegation r ON r.Company_Code = q.Company_Code and r.Approver_ID = q.HOD_ID and r.Delegatee_ID = @current_user_id and convert(varchar, GETDATE(), 112) between convert( varchar, r.Delegate_Period_From , 112) and convert( varchar,r.Delegate_Period_To, 112) "
  '    strSQL = strSQL & "Where  (a.User_ID = @user_id or @user_id is null) and "
  '    strSQL = strSQL & "       (a.User_Name like @user_name or @user_name is null) and "
  '    strSQL = strSQL & "       (b.Request_RefNo like @system_desc or @system_desc is null) and "
  '    strSQL = strSQL & "       (a.Request_Type like @request_type or @request_type is null) and "
  '    strSQL = strSQL & "       (i.User_ID = @current_user_id or q.HOD_ID = @current_user_id or g.Approver_ID is not null or r.Approver_ID is not null) and "
  '    strSQL = strSQL & "       (a.Status = @pending_status or a.Status = @pending_hod_status) and "
  '    strSQL = strSQL & "       a.Company_Code = @company_code "
  '    strSQL = strSQL & " GROUP BY a.Company_Code, a.User_ID, a.User_Name, a.Request_SysNo  , b.Request_RefNo  , a.Request_Type, c.Description  , a.Status, d.Description , "
  '    strSQL = strSQL & "          a.HODApprover_By, p.User_Name ,  a.HODApprover_Date, a.HODApprover_Remark, q.HOD_ID , r.Delegatee_ID , i.User_ID , g.Delegatee_ID , a.Request_SysNo, "
  '    strSQL = strSQL & "          a.Approver1_By, e.User_Name, a.Approver1_Date, a.Approver1_Remark, a.Approver2_By, f.User_Name, a.Approver2_Date, a.Approver2_Remark "


  '    strSQL = strSQL & "Order  By " & ApprovalDB.GetApprovalTableSortBy(rStrSort) & " "
  '    '------------------------------------------------------------------------------------------------

  '    sqlCmd.CommandText = strSQL
  '    sqlCmd.Parameters.Clear()
  '    sqlCmd.Parameters.AddWithValue("@current_user_id", GeneralManager.GetCurrentUserID)
  '    sqlCmd.Parameters.AddWithValue("@pending_status", GeneralManager.GetApprovalStatusPending)
  '    sqlCmd.Parameters.AddWithValue("@pending_hod_status", GeneralManager.GetApprovalStatusPendingHOD)
  '    sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
  '    sqlCmd.Parameters.AddWithValue("@user_id", IIf(rStrUserID = "", DBNull.Value, rStrUserID))
  '    sqlCmd.Parameters.AddWithValue("@user_name", IIf(rStrUserName = "", DBNull.Value, "%" & rStrUserName & "%"))
  '    sqlCmd.Parameters.AddWithValue("@system_desc", IIf(rStrSystemDesc = "", DBNull.Value, "%" & rStrSystemDesc & "%"))
  '    sqlCmd.Parameters.AddWithValue("@system_company_name", IIf(rStrSystemCompanyName = "", DBNull.Value, "%" & rStrSystemCompanyName & "%"))
  '    sqlCmd.Parameters.AddWithValue("@request_type", IIf(rStrRequestType = "", DBNull.Value, "%" & rStrRequestType & "%"))
  '    sqlReader = sqlCmd.ExecuteReader()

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
  '      If Not (sqlReader.GetValue(sqlReader.GetOrdinal("System_Owner")).Equals(DBNull.Value)) Then
  '        objApproval.System_Owner = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("System_Owner")))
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
  '      If Not (sqlReader.GetValue(sqlReader.GetOrdinal("HODApprover_By")).Equals(DBNull.Value)) Then
  '        objApproval.HODApprover_By = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("HODApprover_By")))
  '      End If
  '      If Not (sqlReader.GetValue(sqlReader.GetOrdinal("HODApprover_ByName")).Equals(DBNull.Value)) Then
  '        objApproval.HODApprover_ByName = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("HODApprover_ByName")))
  '      End If
  '      If Not (sqlReader.GetValue(sqlReader.GetOrdinal("HODApprover_Date")).Equals(DBNull.Value)) Then
  '        objApproval.HODApprover_Date = HttpUtility.HtmlEncode(Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("HODApprover_Date")), GeneralManager.GetDateTimeReadOnlyFormatConfig))
  '      End If
  '      If Not (sqlReader.GetValue(sqlReader.GetOrdinal("HODApprover_Remark")).Equals(DBNull.Value)) Then
  '        objApproval.HODApprover_Remark = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("HODApprover_Remark")))
  '      End If
  '      If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Navigate_URL")).Equals(DBNull.Value)) Then
  '        objApproval.Navigate_Url = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("Navigate_URL")))
  '      End If
  '      If Not (sqlReader.GetValue(sqlReader.GetOrdinal("HODApprover")).Equals(DBNull.Value)) Then
  '        objApproval.HODApprover_ID = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("HODApprover")))
  '      End If
  '      If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver1")).Equals(DBNull.Value)) Then
  '        objApproval.Approver1_ID = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("Approver1")))
  '      End If
  '      If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver2")).Equals(DBNull.Value)) Then
  '        objApproval.Approver2_ID = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("Approver2")))
  '      End If
  '      If Not (sqlReader.GetValue(sqlReader.GetOrdinal("HODDelegatee")).Equals(DBNull.Value)) Then
  '        objApproval.HODDelegatee_ID = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("HODDelegatee")))
  '      End If
  '      If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Delegatee1")).Equals(DBNull.Value)) Then
  '        objApproval.Delegatee1_ID = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("Delegatee1")))
  '      End If
  '      If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Delegatee2")).Equals(DBNull.Value)) Then
  '        objApproval.Delegatee2_ID = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("Delegatee2")))
  '      End If
  '      If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ApprovalCondition_Code")).Equals(DBNull.Value)) Then
  '        objApproval.Approval_Condition_Code = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("ApprovalCondition_Code")))
  '      End If
  '      If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Request_SysNo")).Equals(DBNull.Value)) Then
  '        objApproval.Request_ID = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("Request_SysNo")))
  '      End If
  '      If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Reviewed_Comment_Count")).Equals(DBNull.Value)) Then
  '        objApproval.Provider_Comment_Count = HttpUtility.HtmlEncode(sqlReader.GetInt32(sqlReader.GetOrdinal("Reviewed_Comment_Count")))
  '      End If

  '      If objApproval.HODApprover_By = "" And objApproval.HODApprover_ID = "" Then
  '        lstApproval.Add(objApproval)
  '        Continue While
  '      End If

  '      If objApproval.HODApprover_By = "" And (objApproval.HODApprover_ID = GeneralManager.GetCurrentUserID Or objApproval.HODDelegatee_ID = GeneralManager.GetCurrentUserID) Then
  '        lstApproval.Add(objApproval)
  '        Continue While
  '      End If

  '      If objApproval.HODApprover_By <> "" And (objApproval.Approver1_ID = GeneralManager.GetCurrentUserID Or objApproval.Delegatee1_ID = GeneralManager.GetCurrentUserID) Then
  '        lstApproval.Add(objApproval)
  '        Continue While
  '      End If


  '      'If (objApproval.HODApprover_ID = GeneralManager.GetCurrentUserID Or objApproval.HODDelegatee_ID = GeneralManager.GetCurrentUserID) And objApproval.HODApprover_By <> "" And objApproval.Approver1_ID <> GeneralManager.GetCurrentUserID And objApproval.Approver2_ID <> GeneralManager.GetCurrentUserID Then Continue While

  '      'If ((objApproval.Approver1_ID = GeneralManager.GetCurrentUserID And objApproval.HODDelegatee_ID <> objApproval.Approver1_ID) Or (objApproval.Approver2_ID = GeneralManager.GetCurrentUserID And objApproval.HODDelegatee_ID <> objApproval.Approver2_ID)) _
  '      '      And objApproval.HODApprover_By = "" _
  '      '      And objApproval.HODApprover_ID <> GeneralManager.GetCurrentUserID Then
  '      '  Continue While
  '      'End If


  '      If objApproval.Approval_Condition_Code = GeneralManager.GetConditionTwoLevelAnd Then
  '        If (objApproval.Approver1_ID = GeneralManager.GetCurrentUserID And objApproval.Approver1_By = "") Or (objApproval.Approver2_ID = GeneralManager.GetCurrentUserID And objApproval.Approver2_By = "" And objApproval.Approver1_By <> "") Or (objApproval.Delegatee1_ID = GeneralManager.GetCurrentUserID And objApproval.Approver1_By = "") Or (objApproval.Delegatee2_ID = GeneralManager.GetCurrentUserID And objApproval.Approver2_By = "" And objApproval.Approver1_By <> "") Then
  '          lstApproval.Add(objApproval)
  '          Continue While
  '        End If

  '        If objApproval.Approver1_ID = GeneralManager.GetCurrentUserID And objApproval.Approver1_By <> "" Then Continue While
  '        If objApproval.Approver2_ID = GeneralManager.GetCurrentUserID And objApproval.Approver1_By = "" Then Continue While
  '        If objApproval.Delegatee1_ID = GeneralManager.GetCurrentUserID And objApproval.Approver1_By <> "" Then Continue While
  '        If objApproval.Delegatee2_ID = GeneralManager.GetCurrentUserID And objApproval.Approver1_By = "" Then Continue While

  '        If objApproval.HODApprover_ID <> GeneralManager.GetCurrentUserID And objApproval.Approver1_ID <> GeneralManager.GetCurrentUserID And objApproval.Approver2_ID <> GeneralManager.GetCurrentUserID And objApproval.HODDelegatee_ID <> GeneralManager.GetCurrentUserID And objApproval.Delegatee1_ID <> GeneralManager.GetCurrentUserID And objApproval.Delegatee2_ID <> GeneralManager.GetCurrentUserID Then Continue While

  '      Else
  '        Continue While
  '      End If

  '      lstApproval.Add(objApproval)


  '    End While
  '    sqlReader.Close()

  '    For i = lstApproval.Count - 1 To 0 Step -1
  '      If lstApproval.Item(i).Request_ID <> "" And lstApproval.Item(i).HODApprover_By <> "" And (lstApproval.Item(i).Approver1_ID = GeneralManager.GetCurrentUserID Or lstApproval.Item(i).Approver2_ID = GeneralManager.GetCurrentUserID Or lstApproval.Item(i).Delegatee1_ID = GeneralManager.GetCurrentUserID Or lstApproval.Item(i).Delegatee2_ID = GeneralManager.GetCurrentUserID) Then
  '        sqlCmd = New SqlCommand()
  '        sqlCmd.Connection = conSQL

  '        '------------------------------------------------------------------------------------------------
  '        strSQL = "        "
  '        strSQL = strSQL & "SELECT ( "
  '        strSQL = strSQL & "SELECT  ', ' + cast(b.Description as varchar(max) )  "
  '        strSQL = strSQL & "FROM    Approval_Head a "
  '        strSQL = strSQL & "          Inner Join Item_Head b on a.Company_Code = b.Company_Code and a.System_Code = b.Code "
  '        strSQL = strSQL & "WHERE   a.Request_SysNo = @request_sysno "
  '        strSQL = strSQL & "            and b.ItemApprovalMgt_Code in "
  '        strSQL = strSQL & "            (select ItemApprovalMgt_Code from ItemApprovalMgt_Detail where Company_Code = @company_code and User_ID = @current_user_id) "
  '        strSQL = strSQL & "         and a.Company_Code = @company_code "
  '        strSQL = strSQL & "FOR XML PATH ('') "
  '        strSQL = strSQL & ") as Item_Description"
  '        '------------------------------------------------------------------------------------------------

  '        sqlCmd.CommandText = strSQL
  '        sqlCmd.Parameters.Clear()
  '        sqlCmd.Parameters.AddWithValue("@current_user_id", lstApproval.Item(i).Approver1_ID)
  '        sqlCmd.Parameters.AddWithValue("@request_sysno", lstApproval.Item(i).Request_ID)
  '        sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
  '        sqlReader = sqlCmd.ExecuteReader()

  '        If sqlReader.Read() Then
  '          lstApproval.Item(i).System_Description = lstApproval.Item(i).System_Description & " (" & sqlReader.GetString(sqlReader.GetOrdinal("Item_Description")).Remove(0, 1).Trim & ")"
  '        End If
  '        sqlReader.Close()
  '      ElseIf lstApproval.Item(i).Request_ID <> "" And lstApproval.Item(i).HODApprover_By = "" Then
  '        If i - 1 >= 0 Then
  '          If lstApproval.Item(i).Request_ID = lstApproval.Item(i - 1).Request_ID Then
  '            lstApproval.RemoveAt(i)

  '          End If
  '        End If
  '      End If
  '    Next
  '    'Dim objEmployeeChecking As Employee
  '    'For i = lstApproval.Count - 1 To 0 Step -1
  '    '  'CHECK HOD FOR RCS, NETSUITE
  '    '  If lstApproval.Item(i).HODApprover_ID = "" And lstApproval.Item(i).HODApprover_By = "" Then
  '    '    Dim objSystemAccess As SystemAccess

  '    '    objSystemAccess = SystemAccessManager.GetServer(lstApproval.Item(i).System_Code, rObjMessage)
  '    '    If objSystemAccess.Navigate_Url.Contains("ExternalUserBrowse.aspx") Then
  '    '      Dim objExternalTemp As External = New External()
  '    '      objExternalTemp = ExternalManager.GetUser(objSystemAccess.System_Code, GeneralManager.GetTemporaryTable, lstApproval.Item(i).User_ID, rObjMessage)
  '    '      If Not objExternalTemp Is Nothing Then
  '    '        objEmployeeChecking = EmployeeManager.GetEmployee(objExternalTemp.Employee_ID, rObjMessage)
  '    '        If objEmployeeChecking.HOD_ID = GeneralManager.GetCurrentUserID Then
  '    '          lstApproval.Item(i).HODApprover_ID = objEmployeeChecking.HOD_ID
  '    '        Else
  '    '          lstApproval.RemoveAt(i)
  '    '        End If
  '    '      End If
  '    '    ElseIf objSystemAccess.Navigate_Url.Contains("RCSUserBrowse.aspx") Then
  '    '      Dim objRCSTemp As RCS = New RCS()
  '    '      objRCSTemp = RCSManager.GetUser(objSystemAccess.System_Code, GeneralManager.GetTemporaryTable, lstApproval.Item(i).User_ID, rObjMessage)
  '    '      If Not objRCSTemp Is Nothing Then
  '    '        objEmployeeChecking = EmployeeManager.GetEmployee(objRCSTemp.User_ID, rObjMessage)
  '    '        If Not objEmployeeChecking Is Nothing Then
  '    '          If objEmployeeChecking.HOD_ID = GeneralManager.GetCurrentUserID Then
  '    '            lstApproval.Item(i).HODApprover_ID = objEmployeeChecking.HOD_ID
  '    '          Else
  '    '            lstApproval.RemoveAt(i)
  '    '          End If
  '    '        Else
  '    '          lstApproval.RemoveAt(i)
  '    '        End If
  '    '      End If
  '    '    End If

  '    '  End If
  '    'Next

  '  Catch ex As SqlException
  '    rObjMessage.MsgCode = "GettingApprovals"
  '    rObjMessage.MsgType = "E"
  '    rObjMessage.MsgNumber = ex.Number
  '    Throw
  '  Finally
  '    conSQL.Close()
  '    conSQL.Dispose()
  '  End Try

  '  Return SortApprovalList(lstApproval, rStrSort)

  'End Function


  Public Shared Function GetApplicationOwnerList(ByVal rStrCompanyCode As String, ByRef rObjMessage As MessageObject) As DataSet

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


      strSQL = strSQL & " select Distinct System_Owner as Code, System_Owner as Description from Master_System"
      strSQL = strSQL & " where Status = @status_active "
      strSQL = strSQL & " and Company_Code = @company_code "



      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)

      sqlCmd.Parameters.AddWithValue("@status_active", GeneralManager.GetStatusActive)
      sqlAdapter = New SqlDataAdapter(sqlCmd)
      sqlAdapter.Fill(dtsThis)

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingAppOwnerList"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return dtsThis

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
      strSQL = strSQL & "       count(Case when b.Status = @pending_status or b.Status = @pending_hod_status Then 1 else null End) as Pending, "
      strSQL = strSQL & "       count(Case when b.Status = @rejected_status Then 1 else null End) as Rejected "
      strSQL = strSQL & "From   Master_System a "
      strSQL = strSQL & "         Left Join Approval_Head b on a.Company_Code = b.Company_Code and a.System_Code = b.System_Code "
      strSQL = strSQL & "         Left Join SYS_ApprovalCondition c on c.Company_Code = a.Company_Code and a.ApprovalCondition_Code = c.Code and c.Culture_Code = @culture_code "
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
      sqlCmd.Parameters.AddWithValue("@pending_hod_status", GeneralManager.GetApprovalStatusPendingHOD)
      sqlCmd.Parameters.AddWithValue("@rejected_status", GeneralManager.GetApprovalStatusRejected)

      sqlCmd.Parameters.AddWithValue("@status_active", GeneralManager.GetStatusActive)
      sqlCmd.Parameters.AddWithValue("@condition_noapproval", GeneralManager.GetConditionNoApproval)

      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@system_desc", IIf(rStrSystemDesc = "", DBNull.Value, "%" & rStrSystemDesc & "%"))
      sqlCmd.Parameters.AddWithValue("@system_company_name", IIf(rStrSystemCompanyName = "", DBNull.Value, "%" & rStrSystemCompanyName & "%"))
      sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objApproval = New Approval()
        objApproval.Company_Code = rStrCompanyCode
        objApproval.System_Code = sqlReader.GetString(sqlReader.GetOrdinal("System_Code"))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("System_Description")).Equals(DBNull.Value)) Then
          objApproval.System_Description = sqlReader.GetString(sqlReader.GetOrdinal("System_Description"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("System_CompanyName")).Equals(DBNull.Value)) Then
          objApproval.System_CompanyName = sqlReader.GetString(sqlReader.GetOrdinal("System_CompanyName"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("System_Owner")).Equals(DBNull.Value)) Then
          objApproval.System_Owner = sqlReader.GetString(sqlReader.GetOrdinal("System_Owner"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Navigate_Url")).Equals(DBNull.Value)) Then
          objApproval.Navigate_Url = sqlReader.GetString(sqlReader.GetOrdinal("Navigate_Url"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ApprovalCondition_Code")).Equals(DBNull.Value)) Then
          objApproval.Approval_Condition_Code = sqlReader.GetString(sqlReader.GetOrdinal("ApprovalCondition_Code"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ApprovalCondition_Desc")).Equals(DBNull.Value)) Then
          objApproval.Approval_Condition_Description = sqlReader.GetString(sqlReader.GetOrdinal("ApprovalCondition_Desc"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver1_By")).Equals(DBNull.Value)) Then
          objApproval.Approver1_By = sqlReader.GetString(sqlReader.GetOrdinal("Approver1_By"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver1_ByName")).Equals(DBNull.Value)) Then
          objApproval.Approver1_ByName = sqlReader.GetString(sqlReader.GetOrdinal("Approver1_ByName"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver2_By")).Equals(DBNull.Value)) Then
          objApproval.Approver2_By = sqlReader.GetString(sqlReader.GetOrdinal("Approver2_By"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Approver2_ByName")).Equals(DBNull.Value)) Then
          objApproval.Approver2_ByName = sqlReader.GetString(sqlReader.GetOrdinal("Approver2_ByName"))
        End If

        objApproval.NotSent_Count = sqlReader.GetInt32(sqlReader.GetOrdinal("NotSent"))
        objApproval.Pending_Count = sqlReader.GetInt32(sqlReader.GetOrdinal("Pending"))
        objApproval.Rejected_Count = sqlReader.GetInt32(sqlReader.GetOrdinal("Rejected"))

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

    Return SortApprovalList(lstApproval, rStrSort)

  End Function

  Public Shared Function GetApproval(ByVal rStrCompanyCode As String, ByVal rLngUnikey As Long, rStrUserID As String, ByRef rObjMessage As MessageObject) As Approval 'ok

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
      strSQL = strSQL & "       q.HOD_ID as HODApprover, r.Delegatee_ID as HODDelegatee, "
      strSQL = strSQL & "       b.Approver1_By as Approver1, b.Approver2_By as Approver2, g.Delegatee_ID as Delegatee1, h.Delegatee_ID as Delegatee2, "
      strSQL = strSQL & "       b.ApprovalCondition_Code, a.Created_By ,a.LastUpdated_By, a.Request_SysNo "
      strSQL = strSQL & "From   Approval_Head a "
      strSQL = strSQL & "         Left Join Master_System b on a.Company_Code = b.Company_Code and a.System_Code = b.System_Code "
      strSQL = strSQL & "         Left Join SYS_RequestType c on a.Company_Code = c.Company_Code and a.Request_Type = c.Code and c.Culture_Code = @culture_code "
      strSQL = strSQL & "         Left Join SYS_ApprovalStatus d on d.Company_Code = a.Company_Code and d.Code = a.Status  and d.Culture_Code = @culture_code "
      strSQL = strSQL & "         Left Join User_Head e on e.Company_Code = a.Company_Code and e.User_ID = a.Approver1_By "
      strSQL = strSQL & "         Left Join User_Head f on f.Company_Code = a.Company_Code and f.User_ID = a.Approver2_By "
      strSQL = strSQL & "         Left Join User_Head i on i.Company_Code = a.Company_Code and i.User_ID = a.HODApprover_By "
      strSQL = strSQL & "         Left Join Approval_Delegation g on g.Company_Code = b.Company_Code and g.Approver_ID = b.Approver1_By and g.Delegatee_ID = @current_user_id and convert(varchar, GETDATE(), 101) between convert( varchar, g.Delegate_Period_From , 101) and convert( varchar,g.Delegate_Period_To, 101) "
      strSQL = strSQL & "         Left Join Approval_Delegation h on h.Company_Code = b.Company_Code and h.Approver_ID = b.Approver2_By and h.Delegatee_ID = @current_user_id and convert(varchar, GETDATE(), 101) between convert( varchar, h.Delegate_Period_From , 101) and convert( varchar,h.Delegate_Period_To, 101) "
      strSQL = strSQL & "         Left Join Employee_Head q on q.Company_Code = a.Company_Code and q.Emp_ID = a.Created_By "
      strSQL = strSQL & "         Left Join Approval_Delegation r ON r.Company_Code = q.Company_Code and r.Approver_ID = q.HOD_ID and r.Delegatee_ID = @current_user_id and convert(varchar, GETDATE(), 101) between convert( varchar, r.Delegate_Period_From , 101) and convert( varchar,r.Delegate_Period_To, 101) "
      strSQL = strSQL & "Where  (a.Unikey = @unikey) and "
      strSQL = strSQL & "       (a.Company_Code = @company_code) "

      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@current_user_id", rStrUserID)
      sqlCmd.Parameters.AddWithValue("@unikey", rLngUnikey)
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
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
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("LastUpdated_By")).Equals(DBNull.Value)) Then
          objApproval.LastModified_By = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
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
      strSQL = strSQL & "         Left Join SYS_ApprovalStatus d on d.Company_Code = a.Company_Code and d.Code = a.Status and d.Culture_Code = @culture_code "
      strSQL = strSQL & "         Left Join User_Head e on e.Company_Code = a.Company_Code and e.User_ID = a.Approver1_By "
      strSQL = strSQL & "         Left Join User_Head f on f.Company_Code = a.Company_Code and f.User_ID = a.Approver2_By "
      strSQL = strSQL & "         Left Join User_Head g on g.Company_Code = a.Company_Code and g.User_ID = a.Created_By "
      strSQL = strSQL & "         Left Join User_Head i on i.Company_Code = a.Company_Code and i.User_ID = a.HODApprover_By "
      strSQL = strSQL & "         Left Join SYS_RequestType h on a.Company_Code = h.Company_Code and a.Request_Type = h.Code and h.Culture_Code = @culture_code "
      strSQL = strSQL & "Where  (a.System_Code = @system_code) and "
      strSQL = strSQL & "       (a.Company_Code = @company_code) and "
      strSQL = strSQL & "       (a.User_ID = @user_id) "

      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()

      sqlCmd.Parameters.AddWithValue("@system_code", rStrSystemCode)
      sqlCmd.Parameters.AddWithValue("@user_id", rStrUserID)
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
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

      strSQL = ""
      strSQL = strSQL & "select count(*) as ApprovalCount "
      strSQL = strSQL & "from   Request_Head "
      strSQL = strSQL & "Where  System_Code = @system_code and "
      strSQL = strSQL & "       Company_Code = @company_code and "
      If rStrApprovalStatus = GeneralManager.GetApprovalStatusInactive Then
        strSQL = strSQL & "       Request_Status = @status_draft"
      ElseIf rStrApprovalStatus = GeneralManager.GetApprovalStatusPending Then
        strSQL = strSQL & "       Request_Status  in ( @status_pendinghod, @status_pendingappowner, @status_pendingdate)"
      ElseIf rStrApprovalStatus = GeneralManager.GetApprovalStatusRejected Then
        strSQL = strSQL & "       Request_Status = @status_rejected "
      End If


      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@system_code", rStrSystemCode)
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@status", rStrApprovalStatus)
      sqlCmd.Parameters.AddWithValue("@status_draft", GeneralManager.GetRequestStatusNew)
      sqlCmd.Parameters.AddWithValue("@status_pendinghod", GeneralManager.GetRequestStatusPendingHODApproval)
      sqlCmd.Parameters.AddWithValue("@status_pendingappowner", GeneralManager.GetRequestStatusPendingApplicationOwnerApproval)
      sqlCmd.Parameters.AddWithValue("@status_pendingdate", GeneralManager.GetRequestStatusPendingEffectiveDate)
      sqlCmd.Parameters.AddWithValue("@status_rejected", GeneralManager.GetRequestStatusRejected)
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

            Using AppMonLogging.StepWithProfiler("Approval", "InsertApproval", sqlCmd.Parameters, sqlCmd.CommandText)
                sqlCmd.ExecuteNonQuery()
            End Using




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
    objApproval = GetApproval(rStrCompanyCode, rLngUnikey, GeneralManager.GetCurrentUserID, rObjMessage)

    Dim objSystemAccess As SystemAccess
    objSystemAccess = SystemAccessManager.GetServer(objApproval.System_Code, rObjMessage)
    Dim objRequest As SystemAccess = SystemAccessManager.GetLastRequest(objSystemAccess.System_Code, rStrEmpID, objApproval.Request_Type, "", rObjMessage)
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
        objHDPUser = HDPManager.GetTechnician(objSystemAccess.System_Code, GeneralManager.GetTemporaryTable, objApproval.User_ID.Substring(1), rObjMessage)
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
          strSQL = strSQL & "       LastUpdated_By      = @LastUpdated_By, "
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
                    sqlCmdApproval.Parameters.AddWithValue("@LastUpdated_By", GeneralManager.GetCurrentUserID)

                    Using AppMonLogging.StepWithProfiler("Approval", "UpdateApproval", sqlCmdApproval.Parameters, sqlCmdApproval.CommandText)
                        sqlCmdApproval.ExecuteNonQuery()
                    End Using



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
          strSQL = strSQL & "  HODApprover_By, "
          strSQL = strSQL & "  HODApprover_Date, "
          strSQL = strSQL & "  HODApprover_Remark, "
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
          strSQL = strSQL & "  @hodapprover_by, "
          strSQL = strSQL & "  @hodapprover_date, "
          strSQL = strSQL & "  @hodapprover_remark, "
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
          sqlCmdApproval.Parameters.AddWithValue("@hodapprover_by", objApproval.HODApprover_By)
          sqlCmdApproval.Parameters.AddWithValue("@hodapprover_date", objApproval.HODApprover_Date)
          sqlCmdApproval.Parameters.AddWithValue("@hodapprover_remark", objApproval.HODApprover_Remark)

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
          strSQL = strSQL & "       LastUpdated_By    = @LastUpdated_By, "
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
          sqlCmdApproval.Parameters.AddWithValue("@LastUpdated_By", GeneralManager.GetCurrentUserID)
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
          strSQL = strSQL & "       LastUpdated_By    = @LastUpdated_By, "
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
          sqlCmdApproval.Parameters.AddWithValue("@LastUpdated_By", GeneralManager.GetCurrentUserID)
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
          strSQL = strSQL & "  HODApprover_By, "
          strSQL = strSQL & "  HODApprover_Date, "
          strSQL = strSQL & "  HODApprover_Remark, "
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
          strSQL = strSQL & "  @hodapprover_by, "
          strSQL = strSQL & "  @hodapprover_date, "
          strSQL = strSQL & "  @hodapprover_remark, "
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
          sqlCmdApproval.Parameters.AddWithValue("@hodapprover_by", objApproval.HODApprover_By)
          sqlCmdApproval.Parameters.AddWithValue("@hodapprover_date", objApproval.HODApprover_Date)
          sqlCmdApproval.Parameters.AddWithValue("@hodapprover_remark", objApproval.HODApprover_Remark)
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
          strSQL = strSQL & "       LastUpdated_By    = @LastUpdated_By, "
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
          sqlCmdApproval.Parameters.AddWithValue("@LastUpdated_By", GeneralManager.GetCurrentUserID)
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
        strSQL = strSQL & "Set    Status          = @status, "
        strSQL = strSQL & "       LastUpdated_By  = @LastUpdated_By "
        strSQL = strSQL & "Where  (Unikey       = @unikey) and "
        strSQL = strSQL & "       (Company_Code = @company_code) "
        '------------------------------------------------------------------------------------------------
        sqlCmdApproval.CommandText = strSQL
        sqlCmdApproval.Parameters.Clear()
        sqlCmdApproval.Parameters.AddWithValue("@status", rStrApprovalStatus)
        sqlCmdApproval.Parameters.AddWithValue("@unikey", rLngUnikey)
        sqlCmdApproval.Parameters.AddWithValue("@company_code", rStrCompanyCode)
        sqlCmdApproval.Parameters.AddWithValue("@LastUpdated_By", GeneralManager.GetCurrentUserID)
        sqlCmdApproval.ExecuteNonQuery()

      ElseIf rStrApprovalStatus = GeneralManager.GetApprovalStatusPendingHOD Then
        strSQL = ""
        strSQL = strSQL & "Update Approval_Head "
        strSQL = strSQL & "Set    Status          = @status, "
        strSQL = strSQL & "       Created_By      = @LastUpdated_By,"
        strSQL = strSQL & "       LastUpdated_By  = @LastUpdated_By "
        strSQL = strSQL & "Where  (Unikey       = @unikey) and "
        strSQL = strSQL & "       (Company_Code = @company_code) "
        '------------------------------------------------------------------------------------------------
        sqlCmdApproval.CommandText = strSQL
        sqlCmdApproval.Parameters.Clear()
        sqlCmdApproval.Parameters.AddWithValue("@status", rStrApprovalStatus)
        sqlCmdApproval.Parameters.AddWithValue("@unikey", rLngUnikey)
        sqlCmdApproval.Parameters.AddWithValue("@company_code", rStrCompanyCode)
        sqlCmdApproval.Parameters.AddWithValue("@LastUpdated_By", GeneralManager.GetCurrentUserID)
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
          strSQL = strSQL & "       LastUpdated_By      = @LastUpdated_By, "
          strSQL = strSQL & "       Status              = @status "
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
          sqlCmdApproval.Parameters.AddWithValue("@LastUpdated_By", GeneralManager.GetCurrentUserID)
          sqlCmdApproval.ExecuteNonQuery()
        ElseIf objApproval.Approver1_By <> "" Then
          'IF Approver 1 already approved
          strSQL = ""
          strSQL = strSQL & "Update Approval_Head "
          strSQL = strSQL & "Set    Approver2_By      = @approver2_by, "
          strSQL = strSQL & "       Approver2_Date    = getdate(), "
          strSQL = strSQL & "       Approver2_Remark  = @approver2_remark, "
          strSQL = strSQL & "       LastUpdated_By    = @LastUpdated_By, "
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
          sqlCmdApproval.Parameters.AddWithValue("@LastUpdated_By", GeneralManager.GetCurrentUserID)
          sqlCmdApproval.ExecuteNonQuery()
        Else
          strSQL = ""
          strSQL = strSQL & "Update Approval_Head "
          strSQL = strSQL & "Set    Approver1_By      = @approver1_by, "
          strSQL = strSQL & "       Approver1_Date    = getdate(), "
          strSQL = strSQL & "       Approver1_Remark  = @approver1_remark, "
          strSQL = strSQL & "       LastUpdated_By    = @LastUpdated_By, "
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
          sqlCmdApproval.Parameters.AddWithValue("@LastUpdated_By", GeneralManager.GetCurrentUserID)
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
      strSQL = strSQL & "       (User_ID      = @user_id) "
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

    Public Shared Sub UpdateApprovalStatus(ByVal rStrCompanyCode As String, ByVal rStrRequestSysNo As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject)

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
      strSQL = strSQL & "UPDATE Approval_Head "
      strSQL = strSQL & "SET    Status = @status "
      strSQL = strSQL & "Where  (Request_SysNo = @requestSysNo) and "
      strSQL = strSQL & "       (Company_Code  = @company_code) "
      '------------------------------------------------------------------------------------------------
      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@status", rStrStatus)
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@requestSysNo", rStrRequestSysNo)

            Using AppMonLogging.StepWithProfiler("Approval", "UpdateApprovalStatus", sqlCmd.Parameters, sqlCmd.CommandText)
                sqlCmd.ExecuteNonQuery()
            End Using


            trnSQL.Commit()

    Catch ex As SqlException
      trnSQL.Rollback()
      rObjMessage.MsgCode = "UpdateApprovalStatus"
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
    objApproval = GetApproval(rStrCompanyCode, rLngUnikey, GeneralManager.GetCurrentUserID, rObjMessage)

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
        objHDPUser = HDPManager.GetTechnician(objSystemAccess.System_Code, GeneralManager.GetTemporaryTable, objApproval.User_ID.Substring(1), rObjMessage)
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
      strSQL = strSQL & " Select '' as User_ID, '' as User_Name,'' as UserNameAndID "
      strSQL = strSQL & " UNION "
      strSQL = strSQL & " select  distinct a.User_ID, a.User_Name,a.User_Name + ' (' + a.User_ID + ')' as UserNameAndID "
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


  Public Shared Function GetItemProviderApplicationList(ByVal rStrCompanyCode As String, ByRef rObjMessage As MessageObject) As DataSet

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


      strSQL = strSQL & " select Code, Description, 1 as Sequence from SYS_ItemProvider"
      strSQL = strSQL & " where Status = @status_active "
      strSQL = strSQL & " and Company_Code = @company_code and "
      strSQL = strSQL & "     Culture_Code = @culture_code "
      strSQL = strSQL & " UNION "
      strSQL = strSQL & " select System_Code, System_Description, 2 as Sequence from Master_System"
      strSQL = strSQL & " where Status = @status_active "
      strSQL = strSQL & " and Company_Code = @company_code "
      strSQL = strSQL & " UNION "
      strSQL = strSQL & " Select ''  , '', 0  "
      strSQL = strSQL & " order by Sequence, Description"

      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@status_active", GeneralManager.GetStatusActive)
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

    Public Shared Function GetOutstandingRequests(ByVal rStrCompanyCode As String, ByVal rStrRequestStatusType As String,
                                                  ByVal rStrRequestCategory As String, ByVal rStrRequestRefNo As String,
                                                  ByVal rStrItemProvider As String, ByVal rStrRequestType As String,
                                                  ByVal rStrEmployeeName As String, ByVal rStrEmployeeID As String,
                                                  ByVal rStrFromDate As String, ByVal rStrToDate As String,
                                                  ByVal rStrRequestStatus As String,
                                                  ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of Approval)

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds list of temporary user for each apps                             ---
        '-----------------------------------------------------------------------------------------

        Dim lstApproval As List(Of Approval) = New List(Of Approval)
        Dim objApproval As Approval = New Approval
        Dim blnShowAllRequest As Boolean = False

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

        Dim objEmployee As Employee = EmployeeManager.GetEmployee(GeneralManager.GetCurrentUserID, rObjMessage)
        Dim objUserGroupAllModules As User = UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupAllModules, rObjMessage)
        Dim objUserGroupLimitedAdmin As User = UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupLimitedAdmin, rObjMessage)

        If objUserGroupAllModules Is Nothing And objUserGroupLimitedAdmin Is Nothing Then
            If objEmployee IsNot Nothing Then
                If objEmployee.PositionType_Code = "HOD" Then
                    lstEmployee = EmployeeManager.GetEmployees("", "", "", "", "", "", "", GeneralManager.GetCurrentUserID, "", "", rObjMessage, "")
                Else
                    lstEmployee = EmployeeManager.GetEmployees("", "", "", "", "", "", GeneralManager.GetCurrentUserID, "", "", "", rObjMessage, "")
                End If
            Else
                lstEmployee = EmployeeManager.GetEmployees("", "", "", "", "", "", GeneralManager.GetCurrentUserID, "", "", "", rObjMessage, "")
            End If

        End If



        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            If lstEmployee.Count > 0 Then

                For i = 0 To lstEmployee.Count - 1
                    If i > 0 Then strEmployeeChecking = strEmployeeChecking & " , "
                    strEmployeeChecking = strEmployeeChecking & " @emp_id" & i
                Next
            End If

            If UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupViewAllRequest, rObjMessage) IsNot Nothing Then
                blnShowAllRequest = True

            End If


            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""


            strSQL = strSQL & " select * from "
            strSQL = strSQL & " ( "
            strSQL = strSQL & " Select a.Company_Code,'System' Request_Category, a.Request_ID as Request_RefNo, a.Request_ID as Request_SysNo,  "
            strSQL = strSQL & "   case when EXISTS(select top 1 Action_Date from Request_Action where Request_Action.Company_Code = a.Company_Code and a.Request_ID = Request_Action.Request_ID and Request_Action.Description = 'RQSM'order by Action_Date desc)  then (select top 1  Action_Date from Request_Action where Request_Action.Company_Code = a.Company_Code and a.Request_ID = Request_Action.Request_ID and Request_Action.Description = 'RQSM'order by Action_Date desc)  else a.Creation_Date end as Creation_Date, "

            strSQL = strSQL & "	  a.Emp_ID, b.Emp_Name, a.Request_Type, c.Description as Request_Type_Desc,"
            strSQL = strSQL & "	  d.System_Description, a.Request_Status, e.Description as Request_Status_Desc, d.System_code, d.Navigate_URL, "
            strSQL = strSQL & "   a.User_Type, a.OnBehalf_By, a.Request_By, "
            strSQL = strSQL & "   case when a.Request_Status ='N' and d.UserID_Format = '2' then (select top 1 Email from employee_email e where e.emp_id = a.emp_id and e.[Primary] = 'Y')"
            strSQL = strSQL & "   when a.Request_Status ='N' and d.UserID_Format = '3' then (select top 1 LEFT(Email, CHARINDEX('@', Email) - 1) from employee_email e where e.emp_id = a.emp_id and e.[Primary] = 'Y')"
            strSQL = strSQL & "   else isnull(eu.User_ID,'') end as User_ID "
            strSQL = strSQL & "   from Request_Head a"
            strSQL = strSQL & "   LEFT JOIN Employee_Head b ON a.Company_Code = b.Company_Code and a.Emp_ID = b.Emp_ID "
            strSQL = strSQL & "   LEFT JOIN SYS_RequestType c ON a.Company_Code = c.Company_Code and a.Request_Type = c.Code and c.Culture_Code = @culture_code "
            strSQL = strSQL & "   LEFT JOIN Master_System d ON a.Company_Code = d.Company_Code and d.System_Code = a.System_Code "
            strSQL = strSQL & "   LEFT JOIN SYS_RequestStatus e on a.Company_Code = e.Company_Code and a.Request_Status = e.Code and e.Culture_Code = @culture_code "
      strSQL = strSQL & "   LEFT JOIN ExternalApp_User eu on a.Company_Code = eu.Company_Code and a.System_Code = eu.System_Code and a.Emp_ID = eu.Emp_ID And eu.Status='A'"
      strSQL = strSQL & " WHERE a.Company_Code = @company_code "
            strSQL = strSQL & "     and a.Status = @status "
            strSQL = strSQL & "     and (cast(CONVERT(varchar(10),a.Creation_Date,120) as datetime) between isnull(@date_from,'1-Jan-1990') and isnull(@date_to,'31-Dec-2099'))"
            strSQL = strSQL & "     and (b.Emp_Name like @request_emp_name or @request_emp_name is null) "
            strSQL = strSQL & "     and (a.Emp_ID like @request_emp_id or @request_emp_id is null) "
            strSQL = strSQL & " union "

            strSQL = strSQL & " select a.Company_Code,'Item' Request_Category,  a.Request_RefNo, a.Request_SysNo,  "
            strSQL = strSQL & "   case when EXISTS(select top 1 Action_Date from Request_Action where Request_Action.Company_Code = a.Company_Code and a.Request_SysNo = Request_Action.Request_ID and Request_Action.Description = 'RQSM'order by Action_Date desc)  then (select top 1  Action_Date from Request_Action where Request_Action.Company_Code = a.Company_Code and a.Request_SysNo = Request_Action.Request_ID and Request_Action.Description = 'RQSM'order by Action_Date desc)  else a.Creation_Date end as Creation_Date, "
            strSQL = strSQL & "   a.Emp_ID, b.Emp_Name, 'N' as Request_Type, (select description from SYS_RequestType where Code='N' and Culture_Code=@culture_code) as Request_Type_Desc,"
            strSQL = strSQL & "   ISNULL((SELECT STUFF("
            strSQL = strSQL & "                         (SELECT DISTINCT ',' + z.Description "
            strSQL = strSQL & "                          FROM	Request_Item_Detail RID "
            strSQL = strSQL & "                           LEFT JOIN Item_Head As y			On RID.Company_Code = y.Company_Code AND RID.Item_Code = y.Code"
            strSQL = strSQL & "                        LEFT JOIN Master_ItemCategory As x  On RID.Company_Code = x.Company_Code AND y.ItemCategory_Code = x.Code"
            strSQL = strSQL & "                      LEFT JOIN SYS_ItemProvider as z     On RID.Company_Code = z.Company_Code and z.Code = x.ItemProvider_Code and z.Culture_Code = @culture_code "
            strSQL = strSQL & "   WHERE a.Request_SysNo = RID.Request_SysNo"
            strSQL = strSQL & "		                            AND RID.Company_Code = a.Company_Code "
            'strSQL = strSQL & "	                            AND RID.RequestItemDetail_Status IN ('A','AT') "
            'strSQL = strSQL & "	                            AND		x.ItemForm_Code				= 'P' "

            strSQL = strSQL & "                        FOR XML PATH ('') "
            strSQL = strSQL & "                     ), 1, 1, '')),'')  AS Item , "
            strSQL = strSQL & "	  a.Request_Status, e.Description as Request_Status_Desc, 'ITEM', 'RequestItemEntry.aspx', "
            strSQL = strSQL & "   'I' User_Type, a.OnBehalf_By, a.Request_By, '' as User_ID "
            strSQL = strSQL & " from Request_Item_Head a "
            strSQL = strSQL & "   LEFT JOIN Employee_Head b ON a.Company_Code = b.Company_Code and a.Emp_ID = b.Emp_ID "
            strSQL = strSQL & "   LEFT JOIN SYS_RequestStatus e on a.Company_Code = e.Company_Code and a.Request_Status = e.Code and e.Culture_Code = @culture_code "
            strSQL = strSQL & "WHERE a.Company_Code = @company_code "
            strSQL = strSQL & "     and a.Status = @status "
            strSQL = strSQL & "     and (cast(CONVERT(varchar(10),a.Creation_Date,120) as datetime) between isnull(@date_from,'1-Jan-1990') and isnull(@date_to,'31-Dec-2099'))"
            strSQL = strSQL & "     and (b.Emp_Name like @request_emp_name or @request_emp_name is null) "
            strSQL = strSQL & "     and (a.Emp_ID like @request_emp_id or @request_emp_id is null) "
            strSQL = strSQL & " ) as Result "
            strSQL = strSQL & " WHERE (Result.Request_Category = @request_category or @request_category is null) "
            strSQL = strSQL & "     and (Result.Request_RefNo like @request_ref_no or @request_ref_no is null) "
            strSQL = strSQL & "     and (Result.System_Description like @item_provider or @item_provider is null) "
            strSQL = strSQL & "     and (Result.Request_Type = @request_type or @request_type is null) "
            strSQL = strSQL & "     and (Result.Request_Type not in (@request_type_resetpassword, @request_type_massdisable)) "
            ' strSQL = strSQL & "     and (Result.Emp_Name like @request_emp_name or @request_emp_name is null) "
            'strSQL = strSQL & "     and (Result.Emp_ID like @request_emp_id or @request_emp_id is null) "
            'strSQL = strSQL & "     and (cast(CONVERT(varchar(10),Result.Creation_Date,120) as datetime) between isnull(@date_from,'1-Jan-1990') and isnull(@date_to,'31-Dec-2099'))"
            strSQL = strSQL & "     and (Result.Request_Status = @request_status or @request_status is null) "
            If rStrRequestStatusType = GeneralManager.GetRequestStatusCompleted Then
                strSQL = strSQL & "   and Result.Request_status  in (@request_status_completed,@request_status_inactive)"
            ElseIf rStrRequestStatusType = GeneralManager.GetRequestStatusRejected Then
                strSQL = strSQL & "   and Result.Request_status  in (@request_status_rejected)"
            ElseIf rStrRequestStatusType = GeneralManager.GetRequestStatusNew Then
                strSQL = strSQL & "   and Result.Request_status  in (@request_status_new, @request_status_rejected)"
            Else
                strSQL = strSQL & "   and Result.Request_status  not in (@request_status_completed,@request_status_inactive, @request_status_rejected)"
            End If
            If blnShowAllRequest = True Then
            ElseIf lstEmployee.Count > 0 Then

                strSQL = strSQL & " and ( Result.Emp_ID in (" & strEmployeeChecking & ")  or Result.OnBehalf_by = @current_user_id or Result.Request_By = @current_user_id)"
            Else

                strSQL = strSQL & " and ( Result.OnBehalf_by = @current_user_id or Result.Request_By = @current_user_id)"
            End If
            strSQL = strSQL & " order by Creation_Date  desc "


            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@current_user_id", GeneralManager.GetCurrentUserID)
            sqlCmd.Parameters.AddWithValue("@request_status_completed", GeneralManager.GetRequestStatusCompleted)
            sqlCmd.Parameters.AddWithValue("@request_status_inactive", GeneralManager.GetRequestStatusCancelled)
            sqlCmd.Parameters.AddWithValue("@request_status_rejected", GeneralManager.GetRequestStatusRejected)
            sqlCmd.Parameters.AddWithValue("@request_status_new", GeneralManager.GetRequestStatusNew)
            sqlCmd.Parameters.AddWithValue("@request_type_resetpassword", GeneralManager.GetRequestResetPassword)
            sqlCmd.Parameters.AddWithValue("@request_type_massdisable", GeneralManager.GetRequestDisable)
            If rStrRequestCategory Is Nothing Then rStrRequestCategory = ""
            sqlCmd.Parameters.AddWithValue("@request_category", IIf(rStrRequestCategory = "", DBNull.Value, rStrRequestCategory))
            If rStrRequestRefNo Is Nothing Then rStrRequestRefNo = ""
            sqlCmd.Parameters.AddWithValue("@request_ref_no", IIf(rStrRequestRefNo = "", DBNull.Value, "%" & rStrRequestRefNo & "%"))
            If rStrItemProvider Is Nothing Then rStrItemProvider = ""
            sqlCmd.Parameters.AddWithValue("@item_provider", IIf(rStrItemProvider = "", DBNull.Value, "%" & rStrItemProvider & "%"))
            If rStrRequestType Is Nothing Then rStrRequestType = ""
            sqlCmd.Parameters.AddWithValue("@request_type", IIf(rStrRequestType = "", DBNull.Value, rStrRequestType))
            If rStrEmployeeName Is Nothing Then rStrEmployeeName = ""
            sqlCmd.Parameters.AddWithValue("@request_emp_name", IIf(rStrEmployeeName = "", DBNull.Value, "%" & rStrEmployeeName & "%"))
            If rStrEmployeeID Is Nothing Then rStrEmployeeID = ""
            sqlCmd.Parameters.AddWithValue("@request_emp_id", IIf(rStrEmployeeID = "", DBNull.Value, "%" & rStrEmployeeID & "%"))
            If rStrFromDate Is Nothing Then rStrFromDate = ""
            sqlCmd.Parameters.AddWithValue("@date_from", IIf(rStrFromDate = "", DBNull.Value, rStrFromDate))
            If rStrToDate Is Nothing Then rStrToDate = ""
            sqlCmd.Parameters.AddWithValue("@date_to", IIf(rStrToDate = "", DBNull.Value, rStrToDate))
            If rStrRequestStatus Is Nothing Then rStrRequestStatus = ""
            sqlCmd.Parameters.AddWithValue("@request_status", IIf(rStrRequestStatus = "", DBNull.Value, rStrRequestStatus))
            sqlCmd.Parameters.AddWithValue("@status", GeneralManager.GetStatusActive)
            If lstEmployee.Count > 0 Then
                For j = 0 To lstEmployee.Count - 1
                    sqlCmd.Parameters.AddWithValue("@emp_id" & j, lstEmployee(j).Employee_ID)
                Next
            End If
            sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
            If conSQL.State <> ConnectionState.Open Then
                conSQL.Open()
            End If
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objApproval = New Approval()
                objApproval.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objApproval.System_Code = sqlReader.GetString(sqlReader.GetOrdinal("System_Code"))
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Request_Category")).Equals(DBNull.Value)) Then
                    objApproval.Request_Category = sqlReader.GetString(sqlReader.GetOrdinal("Request_Category"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("System_Description")).Equals(DBNull.Value)) Then
                    objApproval.System_Description = sqlReader.GetString(sqlReader.GetOrdinal("System_Description"))
                End If
                If objApproval.Request_Category = "Item" Then objApproval.System_Description = HttpUtility.HtmlDecode(objApproval.System_Description)

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Request_RefNo")).Equals(DBNull.Value)) Then
                    objApproval.Request_ID = sqlReader.GetString(sqlReader.GetOrdinal("Request_RefNo"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Request_SysNo")).Equals(DBNull.Value)) Then
                    objApproval.Request_Sys_No = sqlReader.GetString(sqlReader.GetOrdinal("Request_SysNo"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Creation_Date")).Equals(DBNull.Value)) Then
                    objApproval.Creation_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
                    objApproval.Creation_Date_Data = sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date"))

                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Emp_ID")).Equals(DBNull.Value)) Then
                    objApproval.Emp_ID = sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Emp_Name")).Equals(DBNull.Value)) Then
                    objApproval.Emp_Name = sqlReader.GetString(sqlReader.GetOrdinal("Emp_Name"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Request_Type")).Equals(DBNull.Value)) Then
                    objApproval.Request_Type = sqlReader.GetString(sqlReader.GetOrdinal("Request_Type"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Request_Type_Desc")).Equals(DBNull.Value)) Then
                    objApproval.Request_Type_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Request_Type_Desc"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("System_Description")).Equals(DBNull.Value)) Then
                    objApproval.System_Description = sqlReader.GetString(sqlReader.GetOrdinal("System_Description"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Request_Status")).Equals(DBNull.Value)) Then
                    objApproval.Status = sqlReader.GetString(sqlReader.GetOrdinal("Request_Status"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Request_Status_Desc")).Equals(DBNull.Value)) Then
                    objApproval.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Request_Status_Desc"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("System_Code")).Equals(DBNull.Value)) Then
                    objApproval.System_Code = sqlReader.GetString(sqlReader.GetOrdinal("System_Code"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Navigate_URL")).Equals(DBNull.Value)) Then
                    objApproval.Navigate_Url = sqlReader.GetString(sqlReader.GetOrdinal("Navigate_URL"))
                    objApproval.Navigate_Url = objApproval.Navigate_Url.Replace("Browse", "Entry")
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("User_Type")).Equals(DBNull.Value)) Then
                    objApproval.User_Type = sqlReader.GetString(sqlReader.GetOrdinal("User_type"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Request_By")).Equals(DBNull.Value)) Then
                    objApproval.Request_By = sqlReader.GetString(sqlReader.GetOrdinal("Request_By"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("OnBehalf_By")).Equals(DBNull.Value)) Then
                    objApproval.OnBehalf_By = sqlReader.GetString(sqlReader.GetOrdinal("OnBehalf_By"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("User_ID")).Equals(DBNull.Value)) Then
                    objApproval.User_ID = sqlReader.GetString(sqlReader.GetOrdinal("User_ID"))
                End If
                lstApproval.Add(objApproval)
            End While
            sqlReader.Close()

            For Each objApproval In lstApproval
                If String.Compare(objApproval.Request_Category, "System", True) = 0 Then
                    If (String.IsNullOrEmpty(objApproval.User_ID)) Then
                        objApproval.User_ID = objApproval.Emp_ID
                    End If
                End If
            Next



#Region "check external connection"
            'Dim objSystemAccess As SystemAccess
            'strEmployeeChecking = " @emp_id "
            'For i = 0 To lstApproval.Count - 1
            '    objApproval = lstApproval.Item(i)
            '    If String.Compare(objApproval.Request_Category, "System", True) = 0 Then
            '        objSystemAccess = SystemAccessManager.GetServer(objApproval.System_Code, rObjMessage)
            '        Dim strResult As String = "NOT FOUND"
            '        Dim conSQLTest As SqlConnection
            '        Dim strConnection As String = ""
            '        Dim sqlCmdTest As SqlCommand
            '        Dim strSQLTest As String = ""
            '        Dim sqlReaderTest As SqlDataReader
            '        strConnection = SystemAccessManager.GetServerConnectionString(objSystemAccess.Conn_ServerName, objSystemAccess.Conn_DatabaseName, objSystemAccess.Conn_UserId, objSystemAccess.Conn_Password)
            '        If SystemAccessManager.TestDatabaseConnection(objSystemAccess) = Resources.Caption.Failed Then Continue For
            '        conSQLTest = New SqlConnection(strConnection)

            '        conSQLTest.Open()

            '        sqlCmdTest = New SqlCommand()
            '        sqlCmdTest.Connection = conSQLTest

            '        If objSystemAccess.Navigate_Url.Contains("IFUNDUserBrowse.aspx") Then
            '            strSQLTest = ""
            '            strSQLTest = strSQLTest & " Select " & objSystemAccess.Access_UserIDField & " as UserID, " & objSystemAccess.Access_StatusField & ", FullName as UserName from " & objSystemAccess.Access_TableName & GeneralManager.GetTemporaryTable
            '            strSQLTest = strSQLTest & " Where (Ltrim(Rtrim(" & objSystemAccess.Access_UserIDField & ")) in (" & strEmployeeChecking & ") or Ltrim(Rtrim(Emp_ID)) in (" & strEmployeeChecking & ") ) "
            '            'strSQLTest = strSQLTest & "       and  (FullName like @employeename or @employeename is null)  "
            '            'strSQLTest = strSQLTest & "        and (Ltrim(Rtrim(" & objSystemAccess.Access_UserIDField & ")) like @userid or @userid is null)   "
            '            'strSQLTest = strSQLTest & "       " & objSystemAccess.Access_StatusField & " <> @inactivestatus "

            '        ElseIf objSystemAccess.Navigate_Url.Contains("ACMSUserBrowse.aspx") Then
            '            strSQLTest = ""
            '            strSQLTest = strSQLTest & " Select " & objSystemAccess.Access_UserIDField & " as UserID, " & objSystemAccess.Access_StatusField & ", [Name] as UserName from " & objSystemAccess.Access_TableName & GeneralManager.GetTemporaryTable
            '            strSQLTest = strSQLTest & " Where (Ltrim(Rtrim(" & objSystemAccess.Access_UserIDField & ")) in (" & strEmployeeChecking & ") or Ltrim(Rtrim(Emp_ID)) in (" & strEmployeeChecking & ")) "
            '            'strSQLTest = strSQLTest & "      and  (Name like @employeename or @employeename is null) "
            '            'strSQLTest = strSQLTest & "       and (Ltrim(Rtrim(" & objSystemAccess.Access_UserIDField & ")) like @userid or @userid is null)   "
            '            'strSQLTest = strSQLTest & "       " & objSystemAccess.Access_StatusField & " <> @inactivestatus "
            '        ElseIf objSystemAccess.Navigate_Url.Contains("CFSUserBrowse.aspx") Then
            '            strSQLTest = ""
            '            strSQLTest = strSQLTest & " Select " & objSystemAccess.Access_UserIDField & " as UserID, " & objSystemAccess.Access_StatusField & ", FullName as UserName from " & objSystemAccess.Access_TableName & GeneralManager.GetTemporaryTable
            '            strSQLTest = strSQLTest & " Where (Ltrim(Rtrim(" & objSystemAccess.Access_UserIDField & ")) in (" & strEmployeeChecking & ") or Ltrim(Rtrim(Emp_ID)) in (" & strEmployeeChecking & ") ) "
            '            'strSQLTest = strSQLTest & "      and  (FullName like @employeename or @employeename is null)  "
            '            'strSQLTest = strSQLTest & "      and  (Ltrim(Rtrim(" & objSystemAccess.Access_UserIDField & ")) like @userid or @userid is null)   "
            '            'strSQLTest = strSQLTest & "       " & objSystemAccess.Access_StatusField & " <> @inactivestatus "
            '        ElseIf objSystemAccess.Navigate_Url.Contains("CLSUserBrowse.aspx") Then
            '            strSQLTest = ""
            '            strSQLTest = strSQLTest & " Select " & objSystemAccess.Access_UserIDField & " as UserID, " & objSystemAccess.Access_StatusField & ", FullName as UserName from " & objSystemAccess.Access_TableName & GeneralManager.GetTemporaryTable
            '            strSQLTest = strSQLTest & " Where (Ltrim(Rtrim(" & objSystemAccess.Access_UserIDField & ")) in (" & strEmployeeChecking & ") or Ltrim(Rtrim(Emp_ID)) in (" & strEmployeeChecking & ") ) "
            '            ' strSQLTest = strSQLTest & "     and   (FullName like @employeename or @employeename is null)  "
            '            'strSQLTest = strSQLTest & "      and  (Ltrim(Rtrim(" & objSystemAccess.Access_UserIDField & ")) like @userid or @userid is null)   "
            '            'strSQLTest = strSQLTest & "       " & objSystemAccess.Access_StatusField & " <> @inactivestatus "
            '        ElseIf objSystemAccess.Navigate_Url.Contains("CMSUserBrowse.aspx") Then
            '            strSQLTest = ""
            '            strSQLTest = strSQLTest & " Select " & objSystemAccess.Access_UserIDField & " as UserID, " & objSystemAccess.Access_StatusField & ", [Name] as UserName from " & objSystemAccess.Access_TableName & GeneralManager.GetTemporaryTable
            '            strSQLTest = strSQLTest & " Where (Ltrim(Rtrim(" & objSystemAccess.Access_UserIDField & ")) in (" & strEmployeeChecking & ") or Ltrim(Rtrim(Emp_ID)) in (" & strEmployeeChecking & ") ) "
            '            'strSQLTest = strSQLTest & "      and  (Name like @employeename or @employeename is null)  "
            '            ' strSQLTest = strSQLTest & "      and  (Ltrim(Rtrim(" & objSystemAccess.Access_UserIDField & ")) like @userid or @userid is null)   "
            '            'strSQLTest = strSQLTest & "       " & objSystemAccess.Access_StatusField & " <> @inactivestatus "
            '        ElseIf objSystemAccess.Navigate_Url.Contains("CorpPassUserBrowse.aspx") Then
            '            strSQLTest = ""
            '            strSQLTest = strSQLTest & " Select " & objSystemAccess.Access_UserIDField & " as UserID, " & objSystemAccess.Access_StatusField & ", User_Name as UserName from " & objSystemAccess.Access_TableName & GeneralManager.GetTemporaryTable
            '            strSQLTest = strSQLTest & " Where (Ltrim(Rtrim(" & objSystemAccess.Access_UserIDField & ")) in (" & strEmployeeChecking & ") or Ltrim(Rtrim(Emp_ID)) in (" & strEmployeeChecking & ")) and System_Code = @system_code "
            '            ' strSQLTest = strSQLTest & "       and (User_Name like @employeename or @employeename is null)  "
            '            ' strSQLTest = strSQLTest & "      and  (Ltrim(Rtrim(" & objSystemAccess.Access_UserIDField & ")) like @userid or @userid is null)   "
            '            'strSQLTest = strSQLTest & "       " & objSystemAccess.Access_StatusField & " <> @inactivestatus "
            '        ElseIf objSystemAccess.Navigate_Url.Contains("SharePointUserBrowse.aspx") Then
            '            strSQLTest = ""
            '            strSQLTest = strSQLTest & " Select " & objSystemAccess.Access_UserIDField & " as UserID, " & objSystemAccess.Access_StatusField & ", User_Name as UserName from " & objSystemAccess.Access_TableName & GeneralManager.GetTemporaryTable
            '            strSQLTest = strSQLTest & " Where (Ltrim(Rtrim(" & objSystemAccess.Access_UserIDField & ")) in (" & strEmployeeChecking & ") or Ltrim(Rtrim(Emp_ID)) in (" & strEmployeeChecking & ")) and System_Code = @system_code "
            '            ' strSQLTest = strSQLTest & "       and (User_Name like @employeename or @employeename is null)  "
            '            ' strSQLTest = strSQLTest & "      and  (Ltrim(Rtrim(" & objSystemAccess.Access_UserIDField & ")) like @userid or @userid is null)   "
            '            'strSQLTest = strSQLTest & "       " & objSystemAccess.Access_StatusField & " <> @inactivestatus "

            '        ElseIf objSystemAccess.Navigate_Url.Contains("ExternalUserBrowse.aspx") Then
            '            strSQLTest = ""
            '            strSQLTest = strSQLTest & " Select " & objSystemAccess.Access_UserIDField & " as UserID, " & objSystemAccess.Access_StatusField & ", User_Name as UserName from " & objSystemAccess.Access_TableName & GeneralManager.GetTemporaryTable
            '            strSQLTest = strSQLTest & " Where (Ltrim(Rtrim(" & objSystemAccess.Access_UserIDField & ")) in (" & strEmployeeChecking & ") or Ltrim(Rtrim(Emp_ID)) in (" & strEmployeeChecking & ")) and System_Code = @system_code "
            '            ' strSQLTest = strSQLTest & "       and (User_Name like @employeename or @employeename is null)  "
            '            ' strSQLTest = strSQLTest & "      and  (Ltrim(Rtrim(" & objSystemAccess.Access_UserIDField & ")) like @userid or @userid is null)   "
            '            'strSQLTest = strSQLTest & "       " & objSystemAccess.Access_StatusField & " <> @inactivestatus "
            '        ElseIf objSystemAccess.Navigate_Url.Contains("FPSUserBrowse.aspx") Then
            '            strSQLTest = ""
            '            strSQLTest = strSQLTest & " Select " & objSystemAccess.Access_UserIDField & " as UserID, " & objSystemAccess.Access_StatusField & ", DisplayName as UserName from " & objSystemAccess.Access_TableName & GeneralManager.GetTemporaryTable
            '            strSQLTest = strSQLTest & " Where (Ltrim(Rtrim(" & objSystemAccess.Access_UserIDField & ")) in (" & strEmployeeChecking & ") or Ltrim(Rtrim(Emp_ID)) in (" & strEmployeeChecking & ") ) "
            '            ' strSQLTest = strSQLTest & "      and  (DisplayName like @employeename or @employeename is null)  "
            '            ' strSQLTest = strSQLTest & "      and  (Ltrim(Rtrim(" & objSystemAccess.Access_UserIDField & ")) like @userid or @userid is null)   "
            '            'strSQLTest = strSQLTest & "       " & objSystemAccess.Access_StatusField & " <> @inactivestatus "
            '        ElseIf objSystemAccess.Navigate_Url.Contains("ICPUserBrowse.aspx") Then
            '            strSQLTest = ""
            '            strSQLTest = strSQLTest & " Select " & objSystemAccess.Access_UserIDField & " as UserID, " & objSystemAccess.Access_StatusField & ", nvarcharName as UserName from " & objSystemAccess.Access_TableName & GeneralManager.GetTemporaryTable
            '            strSQLTest = strSQLTest & " Where (Ltrim(Rtrim(" & objSystemAccess.Access_UserIDField & ")) in (" & strEmployeeChecking & ") or Ltrim(Rtrim(Emp_ID)) in (" & strEmployeeChecking & ") ) "
            '            ' strSQLTest = strSQLTest & "      and  (nvarcharName like @employeename or @employeename is null)  "
            '            'strSQLTest = strSQLTest & "      and  (Ltrim(Rtrim(" & objSystemAccess.Access_UserIDField & ")) like @userid or @userid is null)   "
            '            'strSQLTest = strSQLTest & "       " & objSystemAccess.Access_StatusField & " <> @inactivestatus "
            '        ElseIf objSystemAccess.Navigate_Url.Contains("RMIUserBrowse.aspx") Then
            '            strSQLTest = ""
            '            strSQLTest = strSQLTest & " Select " & objSystemAccess.Access_UserIDField & " as UserID, " & objSystemAccess.Access_StatusField & ", DisplayName as UserName from " & objSystemAccess.Access_TableName & GeneralManager.GetTemporaryTable
            '            strSQLTest = strSQLTest & " Where (Ltrim(Rtrim(" & objSystemAccess.Access_UserIDField & ")) in (" & strEmployeeChecking & ") or Ltrim(Rtrim(Emp_ID)) in (" & strEmployeeChecking & ") ) "
            '            'strSQLTest = strSQLTest & "       and (DisplayName like @employeename or @employeename is null)  "
            '            ' strSQLTest = strSQLTest & "      and  (Ltrim(Rtrim(" & objSystemAccess.Access_UserIDField & ")) like @userid or @userid is null)   "
            '            'strSQLTest = strSQLTest & "       " & objSystemAccess.Access_StatusField & " <> @inactivestatus "
            '        ElseIf objSystemAccess.Navigate_Url.Contains("StandardUserBrowse.aspx") Or objSystemAccess.Navigate_Url.Contains("ICTSUserBrowse.aspx") Then
            '            strSQLTest = ""
            '            strSQLTest = strSQLTest & " Select " & objSystemAccess.Access_UserIDField & " as UserID, " & objSystemAccess.Access_StatusField & ", User_Name as UserName from " & objSystemAccess.Access_TableName & GeneralManager.GetTemporaryTable
            '            strSQLTest = strSQLTest & " Where (Ltrim(Rtrim(" & objSystemAccess.Access_UserIDField & ")) in (" & strEmployeeChecking & ") or Ltrim(Rtrim(Emp_ID)) in (" & strEmployeeChecking & ") ) "
            '            ' strSQLTest = strSQLTest & "       and (User_Name like @employeename or @employeename is null) "
            '            ' strSQLTest = strSQLTest & "        and (Ltrim(Rtrim(" & objSystemAccess.Access_UserIDField & ")) like @userid or @userid is null)   "
            '            'strSQLTest = strSQLTest & "       " & objSystemAccess.Access_StatusField & " <> @inactivestatus "
            '        ElseIf objSystemAccess.Navigate_Url.Contains("RCSUserBrowse.aspx") Then
            '            strSQLTest = ""
            '            strSQLTest = strSQLTest & " Select a.intUserID as UserID, a.ncharAccountName, a.nvarcharUserID, b.ncharEmployeeID, a." & objSystemAccess.Access_StatusField & ", ncharName as UserName, 'RCS' as AppType from tblUserM" & GeneralManager.GetTemporaryTable & " as a"
            '            strSQLTest = strSQLTest & "     inner join tblUserD" & GeneralManager.GetTemporaryTable & " as b on a.intUserID = b.intUserID "
            '            strSQLTest = strSQLTest & " Where (Ltrim(Rtrim(b.ncharEmployeeID)) in (" & strEmployeeChecking & ") ) "
            '            'strSQLTest = strSQLTest & "        and (a.ncharName like @employeename or @employeename is null) "
            '            'strSQLTest = strSQLTest & "       and  (Ltrim(Rtrim(b.ncharEmployeeID)) like @userid or @userid is null)   "
            '            'strSQLTest = strSQLTest & "       " & objSystemAccess.Access_StatusField & " <> @inactivestatus "
            '        ElseIf objSystemAccess.Navigate_Url.Contains("HDPUserBrowse.aspx") Then
            '            strSQLTest = ""
            '            strSQLTest = strSQLTest & " Select a.intRequesterID as UserID, c.ncharLoginName, b.ncharEmployeeID, a." & objSystemAccess.Access_StatusField & ", ncharRequesterName as UserName, 'USER' as AppType from tblRequesterM" & GeneralManager.GetTemporaryTable & " as a "
            '            strSQLTest = strSQLTest & "     inner join tblRequesterD" & GeneralManager.GetTemporaryTable & " as b on a.intRequesterID = b.intRequesterID "
            '            strSQLTest = strSQLTest & "     inner join tblRequesterLogin" & GeneralManager.GetTemporaryTable & " as c on a.intRequesterID = c.intRequesterID "
            '            strSQLTest = strSQLTest & " Where (Ltrim(Rtrim(b.ncharEmployeeID)) in (" & strEmployeeChecking & ") ) "
            '            ' strSQLTest = strSQLTest & "      and  (a.ncharRequesterName like @employeename or @employeename is null) "
            '            ' strSQLTest = strSQLTest & "       and  (Ltrim(Rtrim(c.ncharLoginName)) like @userid or @userid is null)   "
            '            'strSQLTest = strSQLTest & "       " & objSystemAccess.Access_StatusField & " <> @inactivestatus "
            '            strSQLTest = strSQLTest & " UNION "
            '            strSQLTest = strSQLTest & " Select a.intTechnicianID as UserID, c.ncharTechnicianName, b.ncharEmployeeID, a." & objSystemAccess.Access_StatusField & ", ncharName as UserName, 'T' as AppType from tblTechnicianM" & GeneralManager.GetTemporaryTable & " as a "
            '            strSQLTest = strSQLTest & "     inner join tblTechnicianD" & GeneralManager.GetTemporaryTable & " as b on a.intTechnicianID = b.intTechnicianID "
            '            strSQLTest = strSQLTest & "     inner join tblTechnicianLogin" & GeneralManager.GetTemporaryTable & " as c on a.intTechnicianID = c.intTechnicianID "
            '            strSQLTest = strSQLTest & " Where (Ltrim(Rtrim(b.ncharEmployeeID)) in (" & strEmployeeChecking & ") ) "
            '            ' strSQLTest = strSQLTest & "      and  (a.ncharName like @employeename or @employeename is null)  "
            '            ' strSQLTest = strSQLTest & "      and  (Ltrim(Rtrim(c.ncharTechnicianName)) like @userid or @userid is null)   "
            '            'strSQLTest = strSQLTest & "       " & objSystemAccess.Access_StatusField & " <> @inactivestatus "
            '        ElseIf objSystemAccess.Navigate_Url.Contains("EPSUserBrowse.aspx") Then
            '            strSQLTest = ""
            '            strSQLTest = strSQLTest & " Select a.User_ID as UserID, a." & objSystemAccess.Access_StatusField & ", a.User_Name as UserName, 'EPS' as AppType from User_Head" & GeneralManager.GetTemporaryTable & " as a"
            '            strSQLTest = strSQLTest & " Where (Ltrim(Rtrim(a.Login_User_ID)) in (" & strEmployeeChecking & ") ) "
            '        ElseIf objSystemAccess.Navigate_Url.Contains("NCTSUserBrowse.aspx") Then
            '            strSQLTest = ""
            '            strSQLTest = strSQLTest & " Select " & objSystemAccess.Access_UserIDField & " as UserID, " & objSystemAccess.Access_StatusField & ", User_Name as UserName from " & objSystemAccess.Access_TableName & GeneralManager.GetTemporaryTable
            '            strSQLTest = strSQLTest & " Where Ltrim(Rtrim(Emp_ID)) in (" & strEmployeeChecking & ") "
            '        ElseIf objSystemAccess.Navigate_Url.Contains("Standard2UserBrowse.aspx") Then
            '            strSQLTest = ""
            '            strSQLTest = strSQLTest & " Select " & objSystemAccess.Access_UserIDField & " as UserID, " & objSystemAccess.Access_StatusField & ", User_Name as UserName from " & objSystemAccess.Access_TableName & GeneralManager.GetTemporaryTable
            '            strSQLTest = strSQLTest & " Where Ltrim(Rtrim(Emp_ID)) in (" & strEmployeeChecking & ") "
            '        ElseIf objSystemAccess.Navigate_Url.Contains("Standard3UserBrowse.aspx") Then
            '            strSQLTest = ""
            '            strSQLTest = strSQLTest & " Select " & objSystemAccess.Access_UserIDField & " as UserID, " & objSystemAccess.Access_StatusField & ", User_Name as UserName from " & objSystemAccess.Access_TableName & GeneralManager.GetTemporaryTable
            '            strSQLTest = strSQLTest & " Where Ltrim(Rtrim(Emp_ID)) in (" & strEmployeeChecking & ") "
            '        ElseIf objSystemAccess.Navigate_Url.Contains("UMUserBrowse.aspx") Then
            '            strSQLTest = ""
            '            strSQLTest = strSQLTest & " Select " & objSystemAccess.Access_UserIDField & " as UserID, " & objSystemAccess.Access_StatusField & ", UserName as UserName from " & objSystemAccess.Access_TableName & GeneralManager.GetTemporaryTable
            '            strSQLTest = strSQLTest & " Where Ltrim(Rtrim(EmployeeID)) in (" & strEmployeeChecking & ") "
            '        Else
            '            strSQLTest = ""
            '        End If

            '        If strSQLTest <> "" Then

            '            sqlCmdTest.CommandText = strSQLTest
            '            sqlCmdTest.Parameters.Clear()
            '            sqlCmdTest.Parameters.AddWithValue("@system_code", objSystemAccess.System_Code)

            '            sqlCmdTest.Parameters.AddWithValue("@emp_id", objApproval.Emp_ID)

            '            sqlReaderTest = sqlCmdTest.ExecuteReader()

            '            While sqlReaderTest.Read()

            '                blnFound = True
            '                If Not (sqlReaderTest.GetValue(sqlReaderTest.GetOrdinal("UserID")).Equals(DBNull.Value)) Then
            '                    If sqlReaderTest.GetDataTypeName(0) = "int" Then
            '                        If sqlReaderTest.GetString(sqlReaderTest.GetOrdinal("AppType")) = "T" Then
            '                            objSystemAccess.User_ID_Value = sqlReaderTest.GetString(sqlReaderTest.GetOrdinal("AppType")) & sqlReaderTest.GetInt32(sqlReaderTest.GetOrdinal("UserID"))
            '                        Else
            '                            objSystemAccess.User_ID_Value = sqlReaderTest.GetInt32(sqlReaderTest.GetOrdinal("UserID"))
            '                        End If

            '                    Else
            '                        objSystemAccess.User_ID_Value = sqlReaderTest.GetString(sqlReaderTest.GetOrdinal("UserID"))
            '                    End If
            '                    objApproval.User_ID = objSystemAccess.User_ID_Value

            '                End If
            '                lstSystemAccessResult.Add(objSystemAccess)
            '            End While
            '            sqlReaderTest.Close()

            '            conSQLTest.Close()
            '            conSQLTest.Dispose()
            '        ElseIf objSystemAccess.Navigate_Url.Contains("E1sysUserBrowse.aspx") Then
            '            objApproval.User_ID = objApproval.Emp_ID
            '            objSystemAccess.User_ID_Value = objApproval.Emp_ID

            '        End If
            '    End If

            'Next

#End Region


        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingOutstandingRequests"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try



        Return SortApprovalList(lstApproval, rStrSort)

    End Function

    Public Shared Function GetPendingTopMgtApproval(ByVal rStrCompanyCode As String, ByVal rStrItemCode As String, ByVal rObjMessage As MessageObject) As List(Of Approval)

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
      strSQL = strSQL & " SELECT b.Request_SysNo"
      strSQL = strSQL & " FROM    Approval_Head a  "
      strSQL = strSQL & "		Inner Join Request_Item_Head b ON a.Company_Code = b.Company_Code AND a.Request_SysNo = b.Request_SysNo "
      strSQL = strSQL & "		Left Join Item_Head n on n.Company_Code = a.Company_Code and n.Code = a.System_Code "
            'strSQL = strSQL & "		Left Join ItemApprovalMgt_Detail i on i.Company_Code = b.Company_Code AND i.ItemApprovalMgt_Code = n.ItemApprovalMgt_Code "
            strSQL = strSQL & "		OUTER APPLY "
            strSQL = strSQL & "(select top 1 * from ItemApprovalMgt_Detail "
            strSQL = strSQL & "		where ItemApprovalMgt_Code = n.ItemApprovalMgt_Code "
            strSQL = strSQL & " And Company_Code = a.Company_Code "
            strSQL = strSQL & "		And (isnull([Type],'') = isnull((select top 1 [Type] from Request_Item_BankToken where Request_SysNo = b.Request_SysNo order by type desc),'') or  "
            strSQL = strSQL & "		isnull((Select top 1 [Type] from Request_Item_BankToken where Request_SysNo = b.Request_SysNo order by type desc),'') = '') "
            strSQL = strSQL & "		order by Creation_Date desc "
            strSQL = strSQL & "		) As i "
            strSQL = strSQL & "		Left Join SYS_ApprovalStatus d On d.Company_Code = a.Company_Code And d.Code = a.Status And d.Culture_Code = @culture_code "
            strSQL = strSQL & " WHERE (a.Status = @pending_status) And "
      strSQL = strSQL & "		(a.Company_Code = @company_code) And"
      strSQL = strSQL & "		(HODApprover_By Is Not NULL) And "
      strSQL = strSQL & "		(i.User_ID Is Not NULL) "
      strSQL = strSQL & "   And (n.Code = @item_code Or @item_code Is NULL) "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@pending_status", GeneralManager.GetApprovalStatusPending)
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@item_code", rStrItemCode)
      sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objApproval = New Approval()
        objApproval.Company_Code = rStrCompanyCode

        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Request_SysNo")).Equals(DBNull.Value)) Then
          objApproval.Request_ID = sqlReader.GetString(sqlReader.GetOrdinal("Request_SysNo"))
        End If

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
      strSQL = strSQL & "Select a.Unikey, a.Company_Code, a.User_ID, a.User_Name, a.System_Code As System_Code, b.Request_RefNo As System_Description , '' as System_CompanyName, '' as System_Owner, a.Request_Type, c.Description as Request_Type_Desc, a.Status, d.Description as Status_Desc, "
      strSQL = strSQL & "       a.Approver1_By, e.User_Name as Approver1_ByName, a.Approver1_Date, a.Approver1_Remark, a.Approver2_By, f.User_Name as Approver2_ByName, a.Approver2_Date, a.Approver2_Remark, '' as Navigate_URL, "
      strSQL = strSQL & "       a.HODApprover_By, m.User_Name as HODApprover_ByName, a.HODApprover_Date, a.HODApprover_Remark, "
      strSQL = strSQL & "       i.User_ID as Approver1, '' as Approver2, g.Delegatee_ID as Delegatee1, '' as Delegatee2, '" & GeneralManager.GetConditionTwoLevelAnd & "' as ApprovalCondition_Code, a.Request_SysNo, a.Created_By, a.Creation_Date "

      strSQL = strSQL & "From   Approval_Head a "
      strSQL = strSQL & "         Left Join Request_Item_Head b ON a.Company_Code = b.Company_Code AND a.Request_SysNo = b.Request_SysNo "
      strSQL = strSQL & "         Left Join Item_Head n on n.Company_Code = a.Company_Code and n.Code = a.System_Code "
            'strSQL = strSQL & "         Left Join ItemApprovalMgt_Detail i on i.Company_Code = b.Company_Code AND i.ItemApprovalMgt_Code = n.ItemApprovalMgt_Code "
            strSQL = strSQL & "         OUTER APPLY  "
            strSQL = strSQL & "(select top 1 * from ItemApprovalMgt_Detail  "
            strSQL = strSQL & "         where ItemApprovalMgt_Code = n.ItemApprovalMgt_Code  "
            strSQL = strSQL & " And Company_Code = b.Company_Code "
            strSQL = strSQL & "         And (isnull([Type],'') = isnull((select top 1 [Type] from Request_Item_BankToken where Request_SysNo = a.Request_SysNo order by type desc),'') or  "
            strSQL = strSQL & "         isnull((Select top 1 [Type] from Request_Item_BankToken where Request_SysNo = a.Request_SysNo order by type desc),'') = '') "
            strSQL = strSQL & "         order by Creation_Date desc "
            strSQL = strSQL & "         ) AS i "
            strSQL = strSQL & "         Left Join SYS_RequestType c On a.Company_Code = c.Company_Code And a.Request_Type = c.Code And c.Culture_Code = @culture_code "
            strSQL = strSQL & "         Left Join SYS_ApprovalItemStatus d On d.Company_Code = a.Company_Code And d.Code = a.Status And d.Culture_Code = @culture_code "
      strSQL = strSQL & "         Left Join User_Head e On e.Company_Code = a.Company_Code And e.User_ID = a.Approver1_By "
      strSQL = strSQL & "         Left Join User_Head f On f.Company_Code = a.Company_Code And f.User_ID = a.Approver2_By "
      strSQL = strSQL & "         Left Join User_Head m On m.Company_Code = a.Company_Code And m.User_ID = a.HODApprover_By "
      strSQL = strSQL & "         Left Join Approval_Delegation g On g.Company_Code = b.Company_Code And g.Approver_ID = a.Approver1_By And g.Delegatee_ID = @current_user_id And convert(varchar, GETDATE(), 101) between convert( varchar, g.Delegate_Period_From , 101) And convert( varchar,g.Delegate_Period_To, 101) "
      strSQL = strSQL & "         Left Join Approval_Delegation h On h.Company_Code = b.Company_Code And h.Approver_ID = a.Approver2_By And h.Delegatee_ID = @current_user_id And convert(varchar, GETDATE(), 101) between convert( varchar, h.Delegate_Period_From , 101) And convert( varchar,h.Delegate_Period_To, 101) "
      strSQL = strSQL & "Where  (a.Company_Code = @company_code) And "
      strSQL = strSQL & "       (a.Request_SysNo = @request_sysno Or @request_sysno Is null) And "
      strSQL = strSQL & "       (a.User_ID = @user_id) And "
      strSQL = strSQL & "       (a.System_Code = @system_code) "
      strSQL = strSQL & " Order By  i.User_ID DESC "

      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rStrCompanyCode
      sqlCmd.Parameters.Add("@request_sysno", SqlDbType.VarChar).Value = IIf(rStrRequestSysNo = "", DBNull.Value, rStrRequestSysNo)
      sqlCmd.Parameters.Add("@user_id", SqlDbType.VarChar).Value = rStrUserID
      sqlCmd.Parameters.Add("@current_user_id", SqlDbType.VarChar).Value = GeneralManager.GetCurrentUserID
      sqlCmd.Parameters.Add("@system_code", SqlDbType.VarChar).Value = rStrSystemCode
      sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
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
      strSQL = strSQL & "Select a.Unikey, a.Company_Code, a.User_ID, a.User_Name, a.System_Code As System_Code, b.Request_RefNo As System_Description , '' as System_CompanyName, l.Description as System_Owner, a.Request_Type, c.Description as Request_Type_Desc, a.Status, d.Description as Status_Desc, "
      strSQL = strSQL & "       a.Approver1_By, e.User_Name as Approver1_ByName, a.Approver1_Date, a.Approver1_Remark, a.Approver2_By, f.User_Name as Approver2_ByName, a.Approver2_Date, a.Approver2_Remark, '' as Navigate_URL, "
      strSQL = strSQL & "       a.HODApprover_By, m.User_Name as HODApprover_ByName, a.HODApprover_Date, a.HODApprover_Remark, "
      strSQL = strSQL & "       q.HOD_ID as HODApprover, r.Delegatee_ID as HODDelegatee, "
      strSQL = strSQL & "       i.User_ID as Approver1, '' as Approver2, g.Delegatee_ID as Delegatee1, '' as Delegatee2, '" & GeneralManager.GetConditionTwoLevelAnd & "' as ApprovalCondition_Code, a.Request_SysNo, a.Created_By, a.Creation_Date "
      strSQL = strSQL & "From   Approval_Head a "
      strSQL = strSQL & "         Left Join Request_Item_Head b ON a.Company_Code = b.Company_Code AND a.Request_SysNo = b.Request_SysNo "
      strSQL = strSQL & "         Left Join Item_Head n on n.Company_Code = a.Company_Code and n.Code = a.System_Code "
            'strSQL = strSQL & "         Left Join ItemApprovalMgt_Detail i on i.Company_Code = b.Company_Code AND i.ItemApprovalMgt_Code = n.ItemApprovalMgt_Code "
            strSQL = strSQL & "         OUTER APPLY "
            strSQL = strSQL & "(select top 1 * from ItemApprovalMgt_Detail  "
            strSQL = strSQL & "         where ItemApprovalMgt_Code = n.ItemApprovalMgt_Code  "
            strSQL = strSQL & " And Company_Code = b.Company_Code "
            strSQL = strSQL & "         And (isnull([Type],'') = isnull((select top 1 [Type] from Request_Item_BankToken where Request_SysNo = a.Request_SysNo order by type desc),'') or  "
            strSQL = strSQL & "         isnull((Select top 1 [Type] from Request_Item_BankToken where Request_SysNo = a.Request_SysNo order by type desc),'') = '') "
            strSQL = strSQL & "         order by Creation_Date desc "
            strSQL = strSQL & "         ) As i "
            strSQL = strSQL & "         Left Join SYS_RequestType c On a.Company_Code = c.Company_Code And a.Request_Type = c.Code And c.Culture_Code = @culture_code "
            strSQL = strSQL & "         Left Join SYS_ApprovalItemStatus d On d.Company_Code = a.Company_Code And d.Code = a.Status And d.Culture_Code = @culture_code "
      strSQL = strSQL & "         Left Join User_Head e On e.Company_Code = a.Company_Code And e.User_ID = a.Approver1_By "
      strSQL = strSQL & "         Left Join User_Head f On f.Company_Code = a.Company_Code And f.User_ID = a.Approver2_By "
      strSQL = strSQL & "         Left Join User_Head m On m.Company_Code = a.Company_Code And m.User_ID = a.HODApprover_By "
      strSQL = strSQL & "         Left Join Approval_Delegation g On g.Company_Code = b.Company_Code And g.Approver_ID = i.User_ID And g.Delegatee_ID = @current_user_id And convert(varchar, GETDATE(), 112) between convert( varchar, g.Delegate_Period_From , 112) And convert( varchar,g.Delegate_Period_To, 112)  "
      strSQL = strSQL & "         Left Join Master_ItemCategory k On k.Company_Code = b.Company_Code And n.ItemCategory_Code = k.Code "
      strSQL = strSQL & "         Left Join SYS_ItemProvider l On l.Company_Code = k.Company_Code And l.Code = k.ItemProvider_Code And l.Culture_Code = @culture_code "
      strSQL = strSQL & "         Left Join Employee_Head q On q.Company_Code = a.Company_Code And q.Emp_ID = a.LastUpdated_By "
      strSQL = strSQL & "         Left Join Approval_Delegation r On r.Company_Code = q.Company_Code And r.Approver_ID = q.HOD_ID And r.Delegatee_ID = @current_user_id And convert(varchar, GETDATE(), 112) between convert( varchar, r.Delegate_Period_From , 112) And convert( varchar,r.Delegate_Period_To, 112) "
      strSQL = strSQL & "Where  (a.Company_Code = @company_code) And "
      strSQL = strSQL & "       (a.Request_SysNo = @request_sysno Or @request_sysno Is null) And "
      strSQL = strSQL & "       (a.User_ID = @user_id) " 'and "
      strSQL = strSQL & " Order by i.User_ID DESC"

      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rStrCompanyCode
      sqlCmd.Parameters.Add("@request_sysno", SqlDbType.VarChar).Value = IIf(rStrRequestSysNo = "", DBNull.Value, rStrRequestSysNo)
      sqlCmd.Parameters.Add("@user_id", SqlDbType.VarChar).Value = rStrUserID
      sqlCmd.Parameters.Add("@current_user_id", SqlDbType.VarChar).Value = GeneralManager.GetCurrentUserID
      sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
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
      strSQL = strSQL & "         Left Join SYS_ApprovalItemStatus d on d.Company_Code = a.Company_Code and d.Code = a.Status and d.Culture_Code = @culture_code "
      strSQL = strSQL & "         Left Join User_Head e on e.Company_Code = a.Company_Code and e.User_ID = a.Approver1_By "
      strSQL = strSQL & "         Left Join User_Head f on f.Company_Code = a.Company_Code and f.User_ID = a.Approver2_By "
      strSQL = strSQL & "         Left Join User_Head g on g.Company_Code = a.Company_Code and g.User_ID = a.Created_By "
      strSQL = strSQL & "         Left Join User_Head i on i.Company_Code = a.Company_Code and i.User_ID = a.HODApprover_By "
      strSQL = strSQL & "         Left Join SYS_RequestType h on a.Company_Code = h.Company_Code and a.Request_Type = h.Code and h.Culture_Code = @culture_code "
      strSQL = strSQL & "Where  (a.System_Code = @system_code or @system_code is null) and "
      strSQL = strSQL & "       (a.Company_Code = @company_code) and "
      strSQL = strSQL & "       (a.Request_SysNo = @request_sysno or @request_sysno is null) and "
      strSQL = strSQL & "       (a.User_ID = @user_id or @user_id is null) "

      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.Add("@request_sysno", SqlDbType.VarChar).Value = IIf(rStrRequestSysNo = "", DBNull.Value, rStrRequestSysNo)
      sqlCmd.Parameters.Add("@system_code", SqlDbType.VarChar).Value = IIf(rStrSystemCode = "", DBNull.Value, rStrSystemCode)
      sqlCmd.Parameters.Add("@user_id", SqlDbType.VarChar).Value = IIf(rStrUserID = "", DBNull.Value, rStrUserID)
      sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rStrCompanyCode
      sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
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
        If objApproval.Status = GeneralManager.GetApprovalStatusApprovedWithEffectiveDate Then
          objApproval.Status_Desc = Resources.Caption.ApprovedWaitForHandover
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

  Public Shared Sub UpdateApprovalItem(ByVal rStrCompanyCode As String, ByVal rStrRequestSysNo As String, ByVal rStrSystemCode As String, ByVal rStrUserID As String, ByVal rStrApprover As String, ByVal rStrRemark As String, ByVal rStrApprovalStatus As String, ByVal rStrEffectiveDate As String, ByVal rStrEffectiveTime As String, ByVal rStrEmpID As String, ByVal blnHasTopManagement As Boolean, ByRef rObjMessage As MessageObject)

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
            If blnHasTopManagement = False Then
              strSQL = ""
              strSQL = strSQL & "Insert Into History_Head ( "
              strSQL = strSQL & "  Unikey, "
              strSQL = strSQL & "  Company_Code, "
              strSQL = strSQL & "  System_Code, "
              strSQL = strSQL & "  User_ID, "
              strSQL = strSQL & "  Request_Type, "
              strSQL = strSQL & "  Status, "
              strSQL = strSQL & "  HODApprover_By, "
              strSQL = strSQL & "  HODApprover_Date, "
              strSQL = strSQL & "  HODApprover_Remark, "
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
              strSQL = strSQL & "  @hodapprover_by, "
              strSQL = strSQL & "  getdate(), "
              strSQL = strSQL & "  @hodapprover_remark, "
              strSQL = strSQL & "  @approver1_by, "
              strSQL = strSQL & "  null, "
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
              sqlCmdApproval.Parameters.AddWithValue("@hodapprover_by", rStrApprover)

              sqlCmdApproval.Parameters.AddWithValue("@hodapprover_remark", rStrRemark)

              sqlCmdApproval.Parameters.AddWithValue("@approver1_by", "")
              sqlCmdApproval.Parameters.AddWithValue("@approver1_remark", "")
              sqlCmdApproval.Parameters.AddWithValue("@created_by", objApproval.Created_By)
              sqlCmdApproval.Parameters.AddWithValue("@effective_date", IIf(rStrEffectiveDate = "", Format(Date.Now, GeneralManager.GetDateTimeFullFormatConfig), rStrEffectiveDate & " " & rStrEffectiveTime))
              sqlCmdApproval.Parameters.AddWithValue("@request_id", objApproval.Request_ID)
              sqlCmdApproval.ExecuteNonQuery()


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
              sqlCmdApproval.Parameters.AddWithValue("@status", GeneralManager.GetApprovalStatusApprovedWithEffectiveDate)

              sqlCmdApproval.Parameters.Add("@request_sysno", SqlDbType.VarChar).Value = IIf(rStrRequestSysNo = "", DBNull.Value, rStrRequestSysNo)
              sqlCmdApproval.Parameters.Add("@system_code", SqlDbType.VarChar).Value = objApproval.System_Code
              sqlCmdApproval.Parameters.Add("@user_id", SqlDbType.VarChar).Value = objApproval.User_ID
              sqlCmdApproval.Parameters.Add("@company_code", SqlDbType.VarChar).Value = objApproval.Company_Code
              sqlCmdApproval.ExecuteNonQuery()

            Else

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

            End If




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
            strSQL = strSQL & "  HODApprover_By, "
            strSQL = strSQL & "  HODApprover_Date, "
            strSQL = strSQL & "  HODApprover_Remark, "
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
            strSQL = strSQL & "  @hodapprover_by, "
            strSQL = strSQL & "  @hodapprover_date, "
            strSQL = strSQL & "  @hodapprover_remark, "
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
            sqlCmdApproval.Parameters.AddWithValue("@hodapprover_by", objApproval.HODApprover_By)
            sqlCmdApproval.Parameters.AddWithValue("@hodapprover_date", objApproval.HODApprover_Date)
            sqlCmdApproval.Parameters.AddWithValue("@hodapprover_remark", objApproval.HODApprover_Remark)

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

    Public Shared Function GetTopManagementApprovers(ByVal rStrCompanyCode As String, ByVal Request_SysNo As String, ByRef rObjMessage As MessageObject) As List(Of User)

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds user records.                                      ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand

        Dim sqlReader As SqlDataReader
        Dim strSQL As String = ""
        Dim lstUser As List(Of User) = New List(Of User)
        Dim objUser As User
        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL


            '------------------------------------------------------------------------------------------------
            strSQL = ""


            'strSQL = strSQL & " select a.User_ID, b.User_Name from ItemApprovalMgt_Detail a "
            'strSQL = strSQL & "  LEFT JOIN User_Head b on a.Company_Code = b.Company_Code and a.User_ID = b.User_ID "
            'strSQL = strSQL & "  LEFT JOIN Item_Head i on a.Company_Code = i.Company_Code and a.ItemApprovalMgt_Code = i.ItemApprovalMgt_Code "
            'strSQL = strSQL & " where  a.Company_Code = @company_code "
            'strSQL = strSQL & " and i.ItemCategory_Code = @ItemCategory_Code "

            strSQL = strSQL & " Select a.User_ID, b.User_Name,a.ItemApprovalMgt_Code from "
            strSQL = strSQL & " Request_Item_Detail RID  "
            strSQL = strSQL & " Left Join item_head ih on ih.Company_Code = RID.Company_Code And ih.Code = RID.Item_Code "
            'strSQL = strSQL & " Left Join ItemApprovalMgt_Detail a On a.Company_Code = ih.Company_Code And a.ItemApprovalMgt_Code = ih.ItemApprovalMgt_Code "
            strSQL = strSQL & " OUTER APPLY "
            strSQL = strSQL & "(select top 1 * from ItemApprovalMgt_Detail "
            strSQL = strSQL & " where ItemApprovalMgt_Code = ih.ItemApprovalMgt_Code "
            strSQL = strSQL & " And Company_Code = ih.Company_Code "
            strSQL = strSQL & " And (isnull([Type],'') = isnull((select top 1 [Type] from Request_Item_BankToken where Request_SysNo = rid.Request_SysNo order by type desc),'') or  "
            strSQL = strSQL & " isnull((Select top 1 [Type] from Request_Item_BankToken where Request_SysNo = rid.Request_SysNo order by type desc),'') = '') "
            strSQL = strSQL & " order by Creation_Date desc "
            strSQL = strSQL & " ) As a "
            strSQL = strSQL & " Left Join User_Head b On a.Company_Code = b.Company_Code And a.User_ID = b.User_ID  "
            strSQL = strSQL & " where  a.Company_Code = @company_code "
            strSQL = strSQL & " And RID.Request_SysNo = @Request_SysNo "



            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@Request_SysNo", Request_SysNo)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objUser = New User
                objUser.Company_Code = GeneralManager.GetCurrentCompanyCode
                objUser.User_ID = sqlReader.GetString(sqlReader.GetOrdinal("User_ID"))
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("User_Name")).Equals(DBNull.Value)) Then
                    objUser.User_Name = sqlReader.GetString(sqlReader.GetOrdinal("User_Name"))
                End If
                lstUser.Add(objUser)
            End While
            sqlReader.Close()
        Catch ex As SqlException
            rObjMessage.MsgCode = "IsTopManagementApprover"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try
        Return lstUser
    End Function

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
      strSQL = strSQL & "Select a.Unikey, a.Company_Code, a.Approver_ID, b.User_Name As Approver_Name, a.Delegatee_ID, c.User_Name As Delegatee_Name, a.Delegate_Period_From, a.Delegate_Period_To   "
      strSQL = strSQL & "FROM   Approval_Delegation a "
      strSQL = strSQL & "         Left Join User_Head b On a.Company_Code = b.Company_Code And a.Approver_ID = b.User_ID "
      strSQL = strSQL & "         Left Join User_Head c On a.Company_Code = c.Company_Code And a.Delegatee_ID = c.User_ID "
      strSQL = strSQL & "Where  (b.User_Name Like @approver_name Or @approver_name Is null) And "
      strSQL = strSQL & "       (c.User_Name Like @delegatee_name Or @delegatee_name Is null) And "
      strSQL = strSQL & "       (a.Approver_ID Like @approver_id Or @approver_id Is null) And "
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

    Return SortApprovalList(lstApproval, rStrSort)

  End Function

  Public Shared Function GetDelegation(ByVal rStrCompanyCode As String, ByVal rStrUnikey As String, ByRef rObjMessage As MessageObject) As Approval 'ok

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
      strSQL = strSQL & "Select a.Unikey, a.Company_Code, a.Approver_ID, b.User_Name As Approver_Name, a.Delegatee_ID, c.User_Name As Delegatee_Name, a.Delegate_Period_From, a.Delegate_Period_To   "
      strSQL = strSQL & "From   Approval_Delegation a "
      strSQL = strSQL & "       Left Join User_Head b On a.Company_Code = b.Company_Code And a.Approver_ID = b.User_ID "
      strSQL = strSQL & "       Left Join User_Head c On a.Company_Code = c.Company_Code And a.Delegatee_ID = c.User_ID "
      strSQL = strSQL & "Where  (a.Unikey Like @unikey) And "
      strSQL = strSQL & "       (a.Company_Code = @company_code) "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@unikey", rStrUnikey)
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

  Public Shared Function GetActiveDelegations(ByVal rStrCompanyCode As String, ByVal rStrApproverID As String, ByRef rObjMessage As MessageObject) As List(Of Approval) 'ok

    '-----------------------------------------------------------------------------------------
    '---  1. This section bind users records.                                            ---
    '-----------------------------------------------------------------------------------------
    Dim lstApproval As List(Of Approval) = New List(Of Approval)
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

      strSQL = ""
      strSQL = strSQL & "Select a.Unikey, a.Company_Code, a.Approver_ID, b.User_Name As Approver_Name, a.Delegatee_ID, c.User_Name As Delegatee_Name, c.Email As Delegatee_Email, a.Delegate_Period_From, a.Delegate_Period_To   "
      strSQL = strSQL & "From   Approval_Delegation a "
      strSQL = strSQL & "         Left Join User_Head b On a.Company_Code = b.Company_Code And a.Approver_ID = b.User_ID And b.Status = 'A' "
      strSQL = strSQL & "         Left Join User_Head c ON a.Company_Code = c.Company_Code and a.Delegatee_ID = c.User_ID and c.Status = 'A' "
      strSQL = strSQL & "Where  (a.Approver_ID = @approver_id) and "
      strSQL = strSQL & "       a.Company_Code = @company_code and "
      strSQL = strSQL & "        GETDATE()  between  a.Delegate_Period_From and a.Delegate_Period_To "

      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@approver_id", rStrApproverID)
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
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Delegatee_Email")).Equals(DBNull.Value)) Then
          objApproval.Delegatee_Email = sqlReader.GetString(sqlReader.GetOrdinal("Delegatee_Email"))
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Delegate_Period_From")).Equals(DBNull.Value)) Then
          objApproval.Delegate_Period_From = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Delegate_Period_From")), GeneralManager.GetDateTimeEntryFormatConfig)
        End If
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Delegate_Period_To")).Equals(DBNull.Value)) Then
          objApproval.Delegate_Period_To = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Delegate_Period_To")), GeneralManager.GetDateTimeEntryFormatConfig)
        End If

        lstApproval.Add(objApproval)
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

    Return lstApproval

  End Function

  Public Shared Function GetDelegationByCriteria(ByVal rObjApproval As Approval, ByRef rObjMessage As MessageObject) As List(Of Approval)
    Dim lstApproval As List(Of Approval) = New List(Of Approval)
    Dim objApproval As Approval = New Approval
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
      strSQL = strSQL & "select a.Unikey, a.Company_Code, a.Approver_ID, b.User_Name as Approver_Name, a.Delegatee_ID,   "
      strSQL = strSQL & "       c.User_Name as Delegatee_Name, a.Delegate_Period_From, a.Delegate_Period_To "
      strSQL = strSQL & "From   Approval_Delegation a "
      strSQL = strSQL & "         Left Join User_Head b ON a.Company_Code = b.Company_Code and a.Approver_ID = b.User_ID "
      strSQL = strSQL & "         Left Join User_Head c ON a.Company_Code = c.Company_Code and a.Delegatee_ID = c.User_ID "
      strSQL = strSQL & "Where  (a.Delegatee_ID = @Approver_ID OR @Delegatee_ID = a.Approver_ID OR (@Approver_ID = a.Approver_ID AND @Delegatee_ID = a.Delegatee_ID)) and "
      strSQL = strSQL & "       ((@period_to BETWEEN a.Delegate_Period_From and a.Delegate_Period_To)  OR "
      strSQL = strSQL & "       (@period_from BETWEEN a.Delegate_Period_From and a.Delegate_Period_To))  and "
      strSQL = strSQL & "       (a.Company_Code = @company_code)  "

      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rObjApproval.Company_Code)
      sqlCmd.Parameters.AddWithValue("@Approver_ID", rObjApproval.Approver_ID)
      sqlCmd.Parameters.AddWithValue("@Delegatee_ID", rObjApproval.Delegatee_ID)
      sqlCmd.Parameters.AddWithValue("@period_to", rObjApproval.Delegate_Period_To)
      sqlCmd.Parameters.AddWithValue("@period_from", rObjApproval.Delegate_Period_From)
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

        lstApproval.Add(objApproval)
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
    Return lstApproval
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
      sqlCmd.Parameters.AddWithValue("@delegate_period_to", rObjApproval.Delegate_Period_To & " 23:59:59")
      sqlCmd.Parameters.AddWithValue("@created_by", rObjApproval.Created_By)
      sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjApproval.LastModified_By)
      sqlCmd.ExecuteNonQuery()


      '--- Insert / Update to history table

      If (rObjApproval.Action = "INSERT") Then 'INSERT
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "Insert Into Approval_Delegation_history ( "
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


        sqlCmd.CommandText = strSQL
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.AddWithValue("@company_code", rObjApproval.Company_Code)
        sqlCmd.Parameters.AddWithValue("@getdate", rObjApproval.Unikey)
        sqlCmd.Parameters.AddWithValue("@approver_id", rObjApproval.Approver_ID)
        sqlCmd.Parameters.AddWithValue("@delegatee_id", rObjApproval.Delegatee_ID)
        sqlCmd.Parameters.AddWithValue("@delegate_period_from", rObjApproval.Delegate_Period_From)
        sqlCmd.Parameters.AddWithValue("@delegate_period_to", rObjApproval.Delegate_Period_To & " 23:59:59")
        sqlCmd.Parameters.AddWithValue("@created_by", rObjApproval.Created_By)
        sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjApproval.LastModified_By)
        sqlCmd.ExecuteNonQuery()
      End If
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

  Public Shared Sub DeleteApproverDelegation(ByVal rObjApproval As Approval, ByRef rObjMessage As MessageObject)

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
      strSQL = strSQL & " DELETE FROM Approval_Delegation"
      strSQL = strSQL & " WHERE Unikey  IN"
      strSQL = strSQL & " ("
      strSQL = strSQL & "   Select Unikey"
      strSQL = strSQL & " 	FROM Approval_Delegation RD"
      strSQL = strSQL & " 	WHERE  RD.Delegatee_ID + CAST(RD.Delegate_Period_From as VARCHAR) + CAST(RD.Delegate_Period_To as VARCHAR) IN"
      strSQL = strSQL & " ("
      strSQL = strSQL & " 		SELECT Delegatee_ID + CAST(Delegate_Period_From as VARCHAR) + CAST(Delegate_Period_To as VARCHAR) "
      strSQL = strSQL & " FROM Approval_Delegation"
      strSQL = strSQL & " 		WHERE Unikey = @unikey AND Company_Code = @Company_Code"
      strSQL = strSQL & " 	)"
      If UserManager.GetAccessControl("DELS009", rObjMessage) Then

                strSQL = strSQL & " 	AND RD.Approver_ID  IN (select Emp_ID  from Employee_Head where (Dept_Code =@Management_Department or Dept_Code =@Management_Department2) AND Status = @status_active)"
            Else
        strSQL = strSQL & " 	AND Unikey = @unikey"
      End If
      strSQL = strSQL & " ) "
      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@unikey", rObjApproval.Unikey)
      sqlCmd.Parameters.AddWithValue("@company_code", rObjApproval.Company_Code)
      sqlCmd.Parameters.AddWithValue("@status_active", GeneralManager.GetStatusActive)
            sqlCmd.Parameters.AddWithValue("@Management_Department", GeneralManager.GetManagementDepartment)
            sqlCmd.Parameters.AddWithValue("@Management_Department2", "MGMO")
            sqlCmd.ExecuteNonQuery()

      trnSQL.Commit()

    Catch ex As SqlException
      rObjMessage.MsgCode = "DeletingApprovalDelegation"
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

#Region "Public Functions (Request Action)"

    Public Shared Function GetRequestStatusFlow(ByVal rStrCompanyCode As String, ByVal rStrRequestCategory As String, ByVal rStrCultureCode As String, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject) As List(Of Approval) 'ok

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


        conSQL = New SqlConnection(rStrConnString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "select a.Company_Code, a.Category, a.Code, a.Description, a.Pending_Description, a.Fulfilled_Description   "
            strSQL = strSQL & "from  SYS_RequestStatusSequence a "
            strSQL = strSQL & "         LEFT JOIN SYS_RequestStatus b on a.Company_Code = b.Company_Code and a.Code = b.Code and a.Culture_Code = b.Culture_Code "
            strSQL = strSQL & "Where  (a.Category = @category) and "
            strSQL = strSQL & "       a.Company_Code = @company_code and "
            strSQL = strSQL & "       a.Culture_Code = @culture_code "
            strSQL = strSQL & "Order  By a.Sequence"
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()

            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@category", rStrRequestCategory)
            sqlCmd.Parameters.AddWithValue("@culture_code", rStrCultureCode)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objApproval = New Approval()

                objApproval.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Category")).Equals(DBNull.Value)) Then
                    objApproval.Request_Category = sqlReader.GetString(sqlReader.GetOrdinal("Category"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Code")).Equals(DBNull.Value)) Then
                    objApproval.Status = sqlReader.GetString(sqlReader.GetOrdinal("Code"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Description")).Equals(DBNull.Value)) Then
                    objApproval.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Description"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Pending_Description")).Equals(DBNull.Value)) Then
                    objApproval.Previous_Status = sqlReader.GetString(sqlReader.GetOrdinal("Pending_Description"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Fulfilled_Description")).Equals(DBNull.Value)) Then
                    objApproval.Next_Status = sqlReader.GetString(sqlReader.GetOrdinal("Fulfilled_Description"))
                End If
                lstApproval.Add(objApproval)
            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingRequestStatusFlow"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return lstApproval

    End Function


    Public Shared Function GetRequestActions(ByVal rStrCompanyCode As String, ByVal rStrRequestID As String, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of Approval) 'ok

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


        conSQL = New SqlConnection(rStrConnString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "select uni_key = Row_number() OVER( partition BY a.Description ORDER BY " & ApprovalDB.GetRequestActionTableSortBy(rStrSort) & " ) "
            strSQL = strSQL & "       , a.Company_Code, a.Request_ID, a.Action_Date, b.User_Name as Action_By_Name, a.Action_By,a.Description as Action_Code, sra.Description, a.Remarks, a.Previous_Status, a.Next_Status   "
            strSQL = strSQL & "FROM   Request_Action a "
            strSQL = strSQL & "       Left Join User_Head b on a.Company_Code = b.Company_Code and a.Action_By = b.User_ID "
            strSQL = strSQL & "       Left Join SYS_RequestAction sra on a.Company_Code = sra.Company_Code and a.Description=sra.Code and sra.Culture_Code=@culture_code "
            strSQL = strSQL & "Where  (a.Request_ID like @request_id or @request_id is null) "
            strSQL = strSQL & "  and  a.Company_Code = @company_code "
            strSQL = strSQL & "Order  By " & ApprovalDB.GetRequestActionTableSortBy(rStrSort) & " "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()

            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@request_id", IIf(rStrRequestID = "", DBNull.Value, rStrRequestID))
            sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objApproval = New Approval()

                objApproval.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objApproval.Request_ID = sqlReader.GetString(sqlReader.GetOrdinal("Request_ID"))
                objApproval.Unikey = sqlReader.GetInt64(sqlReader.GetOrdinal("uni_key"))
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Action_By")).Equals(DBNull.Value)) Then
                    objApproval.Action_By = sqlReader.GetString(sqlReader.GetOrdinal("Action_By"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Action_By_Name")).Equals(DBNull.Value)) Then
                    objApproval.Action_ByName = sqlReader.GetString(sqlReader.GetOrdinal("Action_By_Name"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Action_Code")).Equals(DBNull.Value)) Then
                    objApproval.Action_Code = HttpUtility.HtmlEncode(sqlReader.GetString(sqlReader.GetOrdinal("Action_Code")))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Description")).Equals(DBNull.Value)) Then
                    objApproval.Action_Description = sqlReader.GetString(sqlReader.GetOrdinal("Description"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Remarks")).Equals(DBNull.Value)) Then
                    objApproval.Action_Remarks = sqlReader.GetString(sqlReader.GetOrdinal("Remarks"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Action_Date")).Equals(DBNull.Value)) Then
                    objApproval.Action_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Action_Date")), GeneralManager.GetDateTimeFullFormatConfig)
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Previous_Status")).Equals(DBNull.Value)) Then
                    objApproval.Previous_Status = sqlReader.GetString(sqlReader.GetOrdinal("Previous_Status"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Next_Status")).Equals(DBNull.Value)) Then
                    objApproval.Next_Status = sqlReader.GetString(sqlReader.GetOrdinal("Next_Status"))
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

    Public Shared Sub InsertRequestAction(ByVal rObjApproval As Approval, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section inserts/updates server record.                                  ---
    '-----------------------------------------------------------------------------------------

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand

    Dim strSQL As String = ""

    conSQL = New SqlConnection(rStrConnString)
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL

            '--- Insert / Update

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            'strSQL = strSQL & "If Not EXISTS(SELECT * FROM Request_Action WHERE Request_ID = @request_id And Next_Status = @next_status ) "
            'strSQL = strSQL & " Begin  "
            strSQL = strSQL & "Insert Into Request_Action ( "
            strSQL = strSQL & "  Company_Code, "
      strSQL = strSQL & "  Request_ID, "
      strSQL = strSQL & "  Action_Date, "
      strSQL = strSQL & "  Action_By, "
      strSQL = strSQL & "  Description, "
      strSQL = strSQL & "  Remarks,"
      strSQL = strSQL & "  Previous_Status,"
      strSQL = strSQL & "  Next_Status "
      strSQL = strSQL & ") "
      strSQL = strSQL & "Values ( "
      strSQL = strSQL & "  @company_code, "
      strSQL = strSQL & "  @request_id, "
      strSQL = strSQL & "  @action_date, "
      strSQL = strSQL & "  @action_by, "
      strSQL = strSQL & "  @description, "
      strSQL = strSQL & "  @remarks, "
      strSQL = strSQL & "  @previous_status,"
      strSQL = strSQL & "  @next_status "
            strSQL = strSQL & ") "
            'strSQL = strSQL & " End  "

            sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()

      sqlCmd.Parameters.AddWithValue("@company_code", rObjApproval.Company_Code)
      sqlCmd.Parameters.AddWithValue("@request_id", rObjApproval.Request_ID)
      sqlCmd.Parameters.AddWithValue("@action_date", Format(Date.Now, GeneralManager.GetDateTimeSaveFormatConfig))
      sqlCmd.Parameters.AddWithValue("@action_by", rObjApproval.Action_By)
      sqlCmd.Parameters.AddWithValue("@description", rObjApproval.Action_Description)
      sqlCmd.Parameters.AddWithValue("@previous_status", rObjApproval.Previous_Status)
      sqlCmd.Parameters.AddWithValue("@next_status", rObjApproval.Next_Status)
            sqlCmd.Parameters.AddWithValue("@remarks", rObjApproval.Action_Remarks)

            Using AppMonLogging.StepWithProfiler("Approval", "InsertRequestAction", sqlCmd.Parameters, sqlCmd.CommandText)
                sqlCmd.ExecuteNonQuery()
            End Using


            trnSQL.Commit()

    Catch ex As SqlException
      trnSQL.Rollback()
      If (ex.Number = 2627 Or ex.Number = 2601) Then
        rObjMessage.MsgCode = "DuplicationRecordRequestAction"
        rObjMessage.MsgType = "W"
      Else
        rObjMessage.MsgCode = "InsertingRequestAction"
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

  Public Shared Function GetRequestList(ByVal rStrCompanyCode As String, ByVal rStrRequestType As String, ByRef rObjMessage As MessageObject) As DataSet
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
      If UCase(rStrRequestType) = "SYSTEM" Then
        strSQL = strSQL & " Select distinct a.Request_ID As Request_SysNo, a.Request_ID As Request_RefNo  "
        strSQL = strSQL & " from Request_Head a "
        strSQL = strSQL & " Where   (a.Company_Code = @company_code)  "
        strSQL = strSQL & "   And   a.Request_ID In (Select Request_ID from Request_Action) "
        strSQL = strSQL & " Order   By a.Request_ID "
      Else
        strSQL = strSQL & " Select distinct a.Request_SysNo, a.Request_RefNo   "
        strSQL = strSQL & " from Request_Item_Head a "
        strSQL = strSQL & " Where   (a.Company_Code = @company_code)  "
        strSQL = strSQL & "   And   a.Request_SysNo In (Select Request_ID from Request_Action) "
        strSQL = strSQL & " Order   By a.Request_RefNo "
      End If


      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)

      sqlAdapter = New SqlDataAdapter(sqlCmd)
      sqlAdapter.Fill(dtsThis)

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingRequestList"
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

#Region "Public Functions (Request Form)"
  Public Shared Function GetRequestForm(ByVal rStrCompanyCode As String, ByVal rStrRequestID As String, _
                                        ByVal rStrConnString As String, ByRef rObjMessage As MessageObject, _
                                        ByVal rStrFileName As String) As Approval

    Dim objApproval As Approval = Nothing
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
      strSQL = <string>
        SELECT * 
        FROM Request_Form a 
        WHERE a.Company_Code = @company_code
          AND a.Request_ID = @request_id 
          AND (a.File_Name = @file_name or @file_name is null)
      </string>.Value()
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()

      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@request_id", rStrRequestID)
      sqlCmd.Parameters.AddWithValue("@file_name", IIf(String.IsNullOrEmpty(rStrFileName), DBNull.Value, rStrFileName))
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objApproval = New Approval()

        objApproval.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
        objApproval.Request_ID = sqlReader.GetString(sqlReader.GetOrdinal("Request_ID"))
        objApproval.File_Name = sqlReader.GetString(sqlReader.GetOrdinal("File_Name"))
        objApproval.File_Content = sqlReader.GetSqlBytes(sqlReader.GetOrdinal("File_Content")).Buffer
        objApproval.Content_Type = sqlReader.GetString(sqlReader.GetOrdinal("Content_Type"))
        objApproval.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
        objApproval.Creation_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date")).ToString(GeneralManager.GetDateTimeEntryFormatConfig())
        objApproval.LastModified_By = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
                objApproval.LastModified_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("LastUpdated_Date")).ToString(GeneralManager.GetDateTimeEntryFormatConfig())
            End While

            sqlReader.Close()

            If (objApproval Is Nothing) Then

                objApproval = GetRequestForm_item(GeneralManager.GetCurrentCompanyCode, rStrRequestID, rStrConnString, rObjMessage, rStrFileName)

            End If

        Catch ex As Exception
      rObjMessage.MsgCode = "GettingRequestForm"
      rObjMessage.MsgType = "E"
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return objApproval
  End Function


    Public Shared Function GetRequestForm_item(ByVal rStrCompanyCode As String, ByVal rStrRequestID As String,
                                        ByVal rStrConnString As String, ByRef rObjMessage As MessageObject,
                                        ByVal rStrFileName As String) As Approval

        Dim objApproval As Approval = Nothing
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
            strSQL = <string>
        SELECT * 
        FROM Request_Form a 
        left join Request_Item_Head I on I.Request_SysNo = a.Request_ID
        WHERE I.Request_RefNo = @request_id 
            AND (a.File_Name = @file_name or @file_name is null)
      </string>.Value()
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()

            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@request_id", rStrRequestID)
            sqlCmd.Parameters.AddWithValue("@file_name", IIf(String.IsNullOrEmpty(rStrFileName), DBNull.Value, rStrFileName))
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objApproval = New Approval()

                objApproval.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objApproval.Request_ID = sqlReader.GetString(sqlReader.GetOrdinal("Request_ID"))
                objApproval.File_Name = sqlReader.GetString(sqlReader.GetOrdinal("File_Name"))
                objApproval.File_Content = sqlReader.GetSqlBytes(sqlReader.GetOrdinal("File_Content")).Buffer
                objApproval.Content_Type = sqlReader.GetString(sqlReader.GetOrdinal("Content_Type"))
                objApproval.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
                objApproval.Creation_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date")).ToString(GeneralManager.GetDateTimeEntryFormatConfig())
                objApproval.LastModified_By = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
                objApproval.LastModified_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("LastUpdated_Date")).ToString(GeneralManager.GetDateTimeEntryFormatConfig())
            End While

            sqlReader.Close()

        Catch ex As Exception
            rObjMessage.MsgCode = "GettingRequestForm"
            rObjMessage.MsgType = "E"
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return objApproval
    End Function

    Public Shared Sub InsertOrUpdateRequestForm(ByVal rObjApproval As Approval, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject)

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand

    Dim strSQL As String = ""

    conSQL = New SqlConnection(rStrConnString)
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL

      '--- Insert / Update

      strSQL = <string>
        if exists(select top 1 1 from Request_Form where Request_ID = @request_id AND Company_Code = @company_code) 
          update Request_Form 
          set File_Content = @file_content,
            File_Name = @file_name,
            Content_Type = @content_type,
            LastUpdated_By = @lastupdated_by,
            LastUpdated_Date = getdate()
          where Request_ID = @request_id AND Company_Code = @company_code
        else 
          Insert into Request_Form (
            Company_Code, 
            Request_ID, 
            File_Content, 
            File_Name, 
            Content_Type, 
            Created_By, 
            Creation_Date, 
            LastUpdated_By, 
            LastUpdated_Date
          ) values (
            @company_code, 
            @request_id, 
            @file_content, 
            @file_name, 
            @content_type, 
            @created_by, 
            getdate(), 
            @lastupdated_by, 
            getdate()
          )
      </string>.Value()
      '------------------------------------------------------------------------------------------------
      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()

      sqlCmd.Parameters.AddWithValue("@company_code", rObjApproval.Company_Code)
      sqlCmd.Parameters.AddWithValue("@request_id", rObjApproval.Request_ID)
      sqlCmd.Parameters.AddWithValue("@file_content", rObjApproval.File_Content)
      sqlCmd.Parameters.AddWithValue("@file_name", rObjApproval.File_Name)
      sqlCmd.Parameters.AddWithValue("@content_type", rObjApproval.Content_Type)
      sqlCmd.Parameters.AddWithValue("@created_by", rObjApproval.Created_By)
      sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjApproval.LastModified_By)
      sqlCmd.ExecuteNonQuery()

      trnSQL.Commit()

    Catch ex As Exception
      trnSQL.Rollback()
      rObjMessage.MsgCode = "InsertingUpdatingRequestForm"
      rObjMessage.MsgType = "E"
      Throw
    Finally
      trnSQL.Dispose()
      conSQL.Close()
      conSQL.Dispose()
    End Try

  End Sub
#End Region

#Region "Public Functions Request History"
  Public Shared Function GetRequestHistoryList(ByVal rStrCompanyCode As String, ByVal rStrRequestType As String, _
                               ByVal rStrRequestByName As String, ByVal rStrRequestRefNo As String, _
                               ByVal rStrDateFrom As String, ByVal rStrDateTo As String, _
                               ByVal rStrEmpID As String, ByVal rStrEmpName As String, _
                               ByVal rStrDescription As String, ByVal rStrRequestCategory As String, _
                               ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As DataSet
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim objDs As DataSet = New DataSet
    Dim sqlAdapter As SqlDataAdapter
    Dim strSQL As String = ""

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      If rStrSort = "" Then rStrSort = "Creation_Date DESC"
      If rStrSort = "Last_Action" Then
        rStrSort = "g.description"
      ElseIf rStrSort = "Last_Action DESC" Then
        rStrSort = "g.description DESC"
      ElseIf rStrSort = "Last_Action_By" Then
        rStrSort = "h.User_Name"
      ElseIf rStrSort = "Last_Action_By DESC" Then
        rStrSort = "h.User_Name DESC"
      ElseIf rStrSort = "Last_Action_Date" Then
        rStrSort = "g.Action_Date"
      ElseIf rStrSort = "Last_Action_Date DESC" Then
        rStrSort = "g.Action_Date DESC"
      Else
        rStrSort = "x." & rStrSort
      End If

      '------------------------------------------------------------------------------------------------
      strSQL = <string>
        select x.*,
	          IsNull(sra.Description,'') as Last_Action, h.User_Name as Last_Action_By, g.Action_Date as Last_Action_Date
        from (                 
          select a.Company_Code, a.Request_ID, a.Request_ID as Request_RefNo, a.Creation_Date, 
            Request_By = CASE WHEN ISNULL(dd.Emp_ID,'') = '' THEN d.User_ID  ELSE dd.User_ID END,
            Request_By_Name = CASE WHEN ISNULL(dd.Emp_ID,'') = '' THEN d.User_Name ELSE dd.User_Name END,
            b.Emp_ID, b.Emp_Name, 
	          a.Effective_Date, c.System_Description as Description, e.Description as Request_Type, c.System_Code, 1 as Type
          from Request_Head a
	          left join Employee_Head b on a.Company_Code = b.Company_Code and a.Emp_ID = b.Emp_ID
	          left join Master_System c on a.Company_Code = c.Company_Code and a.System_Code = c.System_Code
	          left join User_Head d on a.Company_Code = d.Company_Code and a.Request_By = d.User_ID
	          left join User_Head dd on a.Company_Code = dd.Company_Code and a.OnBehalf_By = dd.User_ID
	          left join SYS_RequestType e on a.Company_Code = e.Company_Code and a.Request_Type = e.Code and e.Culture_Code = @culture_code 
          WHERE @request_category in ('ALL','SYSTEM')
          union all
          select a.Company_Code, a.Request_SysNo, a.Request_RefNo, a.Creation_Date,  
            Request_By = CASE WHEN ISNULL(dd.Emp_ID,'') = '' THEN d.Emp_ID  ELSE dd.Emp_ID END,
            Request_By_Name = CASE WHEN ISNULL(dd.Emp_ID,'') = '' THEN d.User_Name ELSE dd.User_Name END, 
            b.Emp_ID, b.Emp_Name,
	          a.Effective_Date, substring(
	          isnull((select top 1 ', IT Helpdesk' 
		          from Request_Item_Detail x 
			          join Item_Head y on x.Company_Code = y.Company_Code and x.Item_Code = y.Code
			          join Master_ItemCategory z on x.Company_Code = z.Company_Code and y.ItemCategory_Code = z.Code			
		          where x.Company_Code=a.Company_Code 
			          and x.Request_SysNo=a.Request_SysNo 
			          and z.ItemProvider_Code='ITHD'),'')
	          +
	          isnull((select top 1 ', HR/Admin' 
		          from Request_Item_Detail x 
			          join Item_Head y on x.Company_Code = y.Company_Code and x.Item_Code = y.Code
			          join Master_ItemCategory z on x.Company_Code = z.Company_Code and y.ItemCategory_Code = z.Code			
		          where x.Company_Code=a.Company_Code 
			          and x.Request_SysNo=a.Request_SysNo 
			          and z.ItemProvider_Code='HRADM'),'')
	          +
	          isnull((select top 1 ', Corporate Secretary' 
		          from Request_Item_Detail x 
			          join Item_Head y on x.Company_Code = y.Company_Code and x.Item_Code = y.Code
			          join Master_ItemCategory z on x.Company_Code = z.Company_Code and y.ItemCategory_Code = z.Code			
		          where x.Company_Code=a.Company_Code 
			          and x.Request_SysNo=a.Request_SysNo 
			          and z.ItemProvider_Code='CORSEC'),'')
	          ,3,100)
	          , (select Description from SYS_RequestType where Code='N' and Culture_Code=@culture_code) as Request_Type, '' as System_Code, 2 as Type
          from Request_Item_Head a
	          left join Employee_Head b on a.Company_Code = b.Company_Code and a.Emp_ID = b.Emp_ID
	          left join User_Head d on a.Company_Code = d.Company_Code and a.Request_By = d.User_ID
	          left join User_Head dd on a.Company_Code = dd.Company_Code and a.OnBehalf_By = dd.User_ID
          WHERE @request_category in ('ALL','ITEM')
	      ) x
	        left join (select Company_Code, Request_ID, max(Action_date) as Action_Date from Request_Action group by Company_Code, Request_ID) f
		        on x.Company_Code = f.Company_Code and x.Request_ID = f.Request_ID
	        left join Request_Action g on x.Company_Code = g.Company_Code and x.Request_ID = g.Request_ID and f.Action_Date = g.Action_Date
          left join SYS_RequestAction sra on x.Company_Code = sra.Company_Code and g.Description=sra.Code and sra.Culture_Code=@culture_code
	        left join User_Head h on x.Company_Code = h.Company_Code and g.Action_By = h.User_ID

        where x.Company_Code = @company_code
          and (x.Request_Type like '%' + isnull(@request_type,'') + '%')
          and (x.Request_By_Name like '%' + isnull(@request_by_name,'') + '%')
          and (x.Request_RefNo like '%' + isnull(@request_refno,'') + '%')
          and (cast(CONVERT(varchar(10),x.Creation_Date,120) as datetime) between isnull(@date_from,'1-Jan-1990') and isnull(@date_to,'31-Dec-2099'))
          and (x.Emp_ID like '%' + isnull(@emp_id,'') + '%')
          and (x.Emp_Name like '%' + isnull(@emp_name,'') + '%')
          and 1 = (case when type = 2 and x.Description like '%' + isnull(@description,'') + '%' then 1 when type = 1 and x.System_Code = isnull(@description, x.System_Code) then 1 else 0 end)
          order by 

      </string>.Value() & rStrSort
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@request_category", IIf(rStrRequestCategory = "", DBNull.Value, rStrRequestCategory))
      sqlCmd.Parameters.AddWithValue("@request_type", IIf(rStrRequestType = "", DBNull.Value, rStrRequestType))
      sqlCmd.Parameters.AddWithValue("@request_by_name", IIf(rStrRequestByName = "", DBNull.Value, rStrRequestByName))
      sqlCmd.Parameters.AddWithValue("@request_refno", IIf(rStrRequestRefNo = "", DBNull.Value, rStrRequestRefNo))
      sqlCmd.Parameters.AddWithValue("@date_from", IIf(rStrDateFrom = "", DBNull.Value, rStrDateFrom))
      sqlCmd.Parameters.AddWithValue("@date_to", IIf(rStrDateTo = "", DBNull.Value, rStrDateTo))
      sqlCmd.Parameters.AddWithValue("@emp_id", IIf(rStrEmpID = "", DBNull.Value, rStrEmpID))
      sqlCmd.Parameters.AddWithValue("@emp_name", IIf(rStrEmpName = "", DBNull.Value, rStrEmpName))
      sqlCmd.Parameters.AddWithValue("@description", IIf(rStrDescription = "", DBNull.Value, rStrDescription))
      sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
      sqlAdapter = New SqlDataAdapter(sqlCmd)
      sqlAdapter.Fill(objDs)

    Catch ex As Exception
      rObjMessage.MsgCode = "GettingRequestHistoryList"
      rObjMessage.MsgType = "E"
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return objDs
  End Function

  Public Shared Function GetItemProviderApplicationNameList(ByVal rStrCompanyCode As String, rStrRequestCategory As String, ByRef rObjMessage As MessageObject) As DataSet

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
      strSQL = strSQL & "Select Description As Code, Description, 1 As Sequence from SYS_ItemProvider "
      strSQL = strSQL & "Where Company_Code = @company_code "
      strSQL = strSQL & "      And @request_category In ('ALL','ITEM') and "
      strSQL = strSQL & "       Culture_Code = @culture_code "
      'strSQL = strSQL & "      and (Description like @subCategoryItem or @subCategoryItem is null) "
      strSQL = strSQL & "UNION "
      strSQL = strSQL & "select System_Code, System_Description, 2 as Sequence from Master_System "
      strSQL = strSQL & "Where Company_Code = @company_code "
      strSQL = strSQL & "      and @request_category in ('ALL','SYSTEM') "
      'strSQL = strSQL & "      and (System_Code = @subCategorySystem or @subCategorySystem is null) "
      strSQL = strSQL & "order by Sequence, Description "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@request_category", rStrRequestCategory)
      'sqlCmd.Parameters.AddWithValue("@subCategoryItem", IIf(rStrRequestSubCategory = "", DBNull.Value, "%" & rStrRequestSubCategory & "%"))
      'sqlCmd.Parameters.AddWithValue("@subCategorySystem", IIf(rStrRequestSubCategory = "", DBNull.Value, rStrRequestSubCategory))
      sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
      sqlAdapter = New SqlDataAdapter(sqlCmd)
      sqlAdapter.Fill(dtsThis)

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingItemProviderApplicationNameList"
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

    Public Shared Function GetMgmtApproval(ByVal rStrConnString As String) As List(Of MgmtApproval) 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. This section bind users records.                                            ---
        '-----------------------------------------------------------------------------------------

        Dim objApproval As MgmtApproval
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim lstApproval As List(Of MgmtApproval) = New List(Of MgmtApproval)
        Dim strSQL As String = ""
        Dim i As Integer = 0

        conSQL = New SqlConnection(rStrConnString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "  select m.Description, d.ItemApprovalMgt_Code,d.User_ID,d.Type from ItemApprovalMgt_Detail d  "
            strSQL = strSQL & "   left join SYS_ItemApprovalMgt m on m.code = d.ItemApprovalMgt_Code and m.Culture_Code = 'en-US'  "

            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()


            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objApproval = New MgmtApproval()

                objApproval.Description = sqlReader.GetString(sqlReader.GetOrdinal("Description"))
                objApproval.ItemApprovalMgt_Code = sqlReader.GetString(sqlReader.GetOrdinal("ItemApprovalMgt_Code"))
                objApproval.User_ID = sqlReader.GetString(sqlReader.GetOrdinal("User_ID"))
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Type")).Equals(DBNull.Value)) Then
                    objApproval.Type = sqlReader.GetString(sqlReader.GetOrdinal("Type"))
                Else
                    objApproval.Type = ""
                End If



                lstApproval.Add(objApproval)
            End While
            sqlReader.Close()

        Catch ex As SqlException
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return lstApproval

    End Function

    Public Shared Sub InsertMgmtApproval(ByVal ls As List(Of MgmtApproval), ByRef rObjMessage As MessageObject)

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

            strSQL = strSQL & " delete From SYS_ItemApprovalMgt "
            strSQL = strSQL & " delete From ItemApprovalMgt_Detail "
            sqlCmd.CommandText = strSQL
            sqlCmd.ExecuteNonQuery()

            strSQL = ""
            strSQL = strSQL & " delete From SYS_ItemApprovalMgt Where code = @Code "
            strSQL = strSQL & " insert into SYS_ItemApprovalMgt (Company_Code, Code, Description, Description_Local, Sequence, Status, Culture_Code) "
            strSQL = strSQL & " values( @Company_Code,    @Code,  @Description,   @Description, 1,  @Status,'en-US') "
            strSQL = strSQL & " insert into SYS_ItemApprovalMgt (Company_Code, Code, Description, Description_Local, Sequence, Status, Culture_Code) "
            strSQL = strSQL & " values( @Company_Code,    @Code,  @Description,   @Description, 1,  @Status,'zh-CN') "


            strSQL = strSQL & " delete From ItemApprovalMgt_Detail Where ItemApprovalMgt_Code = @Code And [User_ID] = @User_ID And ISNULL([Type],'') = ISNULL(@Type,'') "
            strSQL = strSQL & " insert into ItemApprovalMgt_Detail (Company_Code, ItemApprovalMgt_Code, [User_ID], Created_By, Creation_Date, [Type]) "
            strSQL = strSQL & " values( @Company_Code,   @Code,  @User_ID,   @Created_By, getdate(),  @Type) "

            sqlCmd.CommandText = strSQL

            For Each mgmt In ls

                If (String.IsNullOrEmpty(mgmt.User_ID)) Then
                    Continue For
                End If

                sqlCmd.Parameters.Clear()
                sqlCmd.Parameters.AddWithValue("@Company_Code", GeneralManager.GetLoginCompanyCode)
                sqlCmd.Parameters.AddWithValue("@Code", mgmt.ItemApprovalMgt_Code)
                sqlCmd.Parameters.AddWithValue("@User_ID", mgmt.User_ID)
                sqlCmd.Parameters.AddWithValue("@Type", mgmt.Type)
                sqlCmd.Parameters.AddWithValue("@Created_By", GeneralManager.GetCurrentUserID)
                sqlCmd.Parameters.AddWithValue("@Description", mgmt.Description)
                sqlCmd.Parameters.AddWithValue("@Status", GeneralManager.GetStatusActive)
                sqlCmd.ExecuteNonQuery()

            Next


            trnSQL.Commit()

        Catch ex As SqlException
            trnSQL.Rollback()
            Throw
        Finally
            trnSQL.Dispose()
            conSQL.Close()
            conSQL.Dispose()
        End Try

    End Sub

    Public Shared Function GetItem_byMgmtCode(ByVal MgmtCode As String, ByVal type As String) As DataSet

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
            strSQL = strSQL & "   Select distinct h.ItemApprovalMgt_Code, d.User_ID, d.[type] from ItemApprovalMgt_Detail d "
            strSQL = strSQL & "   Left Join Item_Head h On h.ItemApprovalMgt_Code = d.ItemApprovalMgt_Code "
            strSQL = strSQL & "   where d.ItemApprovalMgt_Code = @code"
            strSQL = strSQL & "   and isnull(d.[Type],'') = isnull(@type,'')"

            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@code", MgmtCode)
            sqlCmd.Parameters.AddWithValue("@type", type)
            'sqlCmd.Parameters.AddWithValue("@status_active", GeneralManager.GetStatusActive)
            sqlAdapter = New SqlDataAdapter(sqlCmd)
            sqlAdapter.Fill(dtsThis)

        Catch ex As SqlException
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return dtsThis

    End Function
End Class
