Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Web
Public Class PRDB

#Region "Private Functions"
  Private Shared Function GetPRApprovalTableSortBy(ByVal rStrSort As String) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section sets sorting setting for PRApproval List.                          ---
    '-----------------------------------------------------------------------------------------
    Select Case LCase(rStrSort)
      Case "handover_form"
        Return "Result.Handover_Form"
      Case "handover_form desc"
        Return "Result.Handover_Form DESC"
      Case "handover_date"
        Return "Result.Handover_Date"
      Case "request_refno"
        Return "Result.Request_RefNo"
      Case "request_refno desc"
        Return "Result.Request_RefNo DESC"
      Case "employee_name"
        Return "Result.Emp_Name"
      Case "employee_name desc"
        Return "Result.Emp_Name DESC"
      Case "item"
        Return "Result.item"
      Case "item desc"
        Return "Result.Item DESC"
      Case "item_info"
        Return "Result.Item_Info"
      Case "item_info desc"
        Return "Result.Item_Info DESC"
      Case Else
        Return "Result.Handover_Date DESC"
    End Select

  End Function

  Private Shared Function GetApprovalActionTableSortBy(ByVal rStrSort As String) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section sets sorting for approval action.                                ---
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
        Return "a.Handover_SysNo, a.Action_Date DESC"
    End Select

  End Function
#End Region
#Region "Public Functions (Handover Approval Action)"
  Public Shared Function GetPRApprovals(ByVal rFilter As Dictionary(Of String, String), ByRef rObjMessage As MessageObject) As List(Of Approval) 'ok

    '-----------------------------------------------------------------------------------------
    '---  1. This section bind PR approval records.                                        ---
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
      strSQL =
       <string>
        SELECT * FROM (
	      (SELECT DISTINCT a.Handover_RefNo as Handover_Form,a.Handover_SysNo,a.LastUpdated_Date as Handover_Date,c.Request_SysNo, c.Request_RefNo,d.Emp_ID, d.Emp_Name,e.Emp_Name AS [Supervisor], f.Emp_Name AS [HOD],c.Creation_Date AS Request_Date,
		      ISNULL((SELECT STUFF(
                (SELECT DISTINCT ',' + y.Description 
                 FROM	Handover_Item_Detail HID 
                 LEFT JOIN Item_Head As y			On HID.Company_Code = y.Company_Code AND HID.Item_Code = y.Code
                 LEFT JOIN Master_ItemCategory As x  On HID.Company_Code = x.Company_Code AND y.ItemCategory_Code = x.Code
                 LEFT JOIN SYS_ItemProvider as z     On HID.Company_Code = z.Company_Code and z.Code = x.ItemProvider_Code and z.Culture_Code = 'en-us' 
                 WHERE HID.Handover_SysNo = a.Handover_SysNo 
                    AND HID.Company_Code = b.Company_Code 
                    AND HID.HandoverItemDetail_Status  IN ('V','W') 
                    AND x.ItemForm_Code				= 'P' 
                      FOR XML PATH ('') 
                ), 1, 1, '')),'')  AS Item ,
           ISNULL((SELECT STUFF(
                (SELECT DISTINCT ',' + HID.Item_Info 
                 FROM	Handover_Item_Detail HID 
                 LEFT JOIN Handover_Item_Head As y	 On HID.Handover_SysNo = y.Handover_SysNo 
                 WHERE HID.Handover_SysNo = b.Handover_SysNo 
                    AND HID.HandoverItemDetail_Status IN ('V','W')
                    FOR XML PATH ('') 
                ), 1, 1, '')),'')  AS Item_Info
		      FROM Handover_Item_Head a 
		      LEFT JOIN Handover_Item_Detail b ON a.Company_Code=b.Company_Code And a.Handover_SysNo=b.Handover_SysNo 
		      LEFT JOIN Request_Item_Head c ON a.Request_SysNo=c.Request_SysNo 
		      LEFT JOIN Employee_Head d ON c.Company_Code = d.Company_Code and c.Emp_ID  = d.Emp_ID 
		      INNER JOIN Employee_Head e ON d.Company_Code = e.Company_Code and d.Reporting_To = e.Emp_ID 
		      INNER JOIN Employee_Head f ON d.Company_Code = f.Company_Code and d.HOD_ID  = f.Emp_ID 
		      WHERE (a.Status=@status_active) And (b.HandoverItemDetail_Status = @status_pending_prreview Or b.HandoverItemDetail_Status =@status_pending_prapproval)
       )) AS Result 
          WHERE (Result.Emp_Name like @emp_name or @emp_name is null) 
          AND (Result.Emp_ID like @emp_id or @emp_id is null) 
          AND (Result.Supervisor like @supervisor_name or @supervisor_name is null) 
          AND (Result.HOD like @hod_name or @hod_name is null) 
          AND (Result.Request_RefNo like @request_refno or @request_refno is null) 
          AND (CAST(CONVERT(varchar(10),Result.Request_Date,120) as datetime) between isnull(@date_from,'1-Jan-1990') and isnull(@date_to,'31-Dec-2099'))
        </string>.Value

      strSQL = strSQL & "Order  By " & GetPRApprovalTableSortBy(rFilter("Sort")) & " "

      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()

      'sqlCmd.Parameters.AddWithValue("@current_user_id", GeneralManager.GetCurrentUserID)
      'sqlCmd.Parameters.AddWithValue("@status_active", GeneralManager.GetStatusActive)
      Dim strValue As String = ""

      If rFilter.TryGetValue("IsITReviewer", strValue) Then
        If CBool(strValue) Then
          sqlCmd.Parameters.AddWithValue("@status_pending_prreview", GeneralManager.GetHandoverItemDetailStatusPendingPRReview)
        Else
          sqlCmd.Parameters.AddWithValue("@status_pending_prreview", String.Empty)
        End If
      End If
      If rFilter.TryGetValue("IsITHOD", strValue) Then
        If CBool(strValue) Then
          sqlCmd.Parameters.AddWithValue("@status_pending_prapproval", GeneralManager.GetHandoverItemDetailStatusPendingPRApproval)
        Else
          sqlCmd.Parameters.AddWithValue("@status_pending_prapproval", String.Empty)
        End If
      End If
      If rFilter.TryGetValue("EmployeeName", strValue) Then
        sqlCmd.Parameters.AddWithValue("@emp_name", IIf(Not String.IsNullOrEmpty(strValue), "%" & strValue & "%", DBNull.Value))
      Else
        sqlCmd.Parameters.AddWithValue("@emp_name", DBNull.Value)
      End If
      If rFilter.TryGetValue("EmployeeID", strValue) Then
        sqlCmd.Parameters.AddWithValue("@emp_id", IIf(Not String.IsNullOrEmpty(strValue), "%" & strValue & "%", DBNull.Value))
      Else
        sqlCmd.Parameters.AddWithValue("@emp_id", DBNull.Value)
      End If
      If rFilter.TryGetValue("SupervisorName", strValue) Then
        sqlCmd.Parameters.AddWithValue("@supervisor_name", IIf(Not String.IsNullOrEmpty(strValue), "%" & strValue & "%", DBNull.Value))
      Else
        sqlCmd.Parameters.AddWithValue("@supervisor_name", DBNull.Value)
      End If
      If rFilter.TryGetValue("HODName", strValue) Then
        sqlCmd.Parameters.AddWithValue("@hod_name", IIf(Not String.IsNullOrEmpty(strValue), "%" & strValue & "%", DBNull.Value))
      Else
        sqlCmd.Parameters.AddWithValue("@hod_name", DBNull.Value)
      End If
      If rFilter.TryGetValue("RequestRefNo", strValue) Then
        sqlCmd.Parameters.AddWithValue("@request_refno", IIf(Not String.IsNullOrEmpty(strValue), "%" & strValue & "%", DBNull.Value))
      Else
        sqlCmd.Parameters.AddWithValue("@request_refno", DBNull.Value)
      End If
      If rFilter.TryGetValue("FromDate", strValue) Then
        sqlCmd.Parameters.AddWithValue("@date_from", IIf(Not String.IsNullOrEmpty(strValue), strValue, DBNull.Value))
      Else
        sqlCmd.Parameters.AddWithValue("@date_from", DBNull.Value)
      End If
      If rFilter.TryGetValue("ToDate", strValue) Then
        sqlCmd.Parameters.AddWithValue("@date_to", IIf(Not String.IsNullOrEmpty(strValue), strValue, DBNull.Value))
      Else
        sqlCmd.Parameters.AddWithValue("@date_to", DBNull.Value)
      End If
      If rFilter.TryGetValue("UserCulture", strValue) Then
        sqlCmd.Parameters.AddWithValue("@culture_code", IIf(Not String.IsNullOrEmpty(strValue), strValue, DBNull.Value))
      Else
        sqlCmd.Parameters.AddWithValue("@culture_code", DBNull.Value)
      End If
      sqlCmd.Parameters.AddWithValue("@status_active", GeneralManager.GetHandoverItemStatusActive)
      sqlReader = sqlCmd.ExecuteReader()

      While sqlReader.Read()
        objApproval = New Approval()
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Handover_Form")).Equals(DBNull.Value)) Then objApproval.Handover_Form = sqlReader.GetString(sqlReader.GetOrdinal("Handover_Form"))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Handover_SysNo")).Equals(DBNull.Value)) Then objApproval.Handover_SysNo = sqlReader.GetString(sqlReader.GetOrdinal("Handover_SysNo"))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Request_SysNo")).Equals(DBNull.Value)) Then objApproval.Request_Sys_No = sqlReader.GetString(sqlReader.GetOrdinal("Request_SysNo"))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Request_RefNo")).Equals(DBNull.Value)) Then objApproval.Request_ID = sqlReader.GetString(sqlReader.GetOrdinal("Request_RefNo"))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Handover_Date")).Equals(DBNull.Value)) Then objApproval.Creation_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Handover_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Emp_ID")).Equals(DBNull.Value)) Then objApproval.Emp_ID = sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID"))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Emp_Name")).Equals(DBNull.Value)) Then objApproval.Emp_Name = sqlReader.GetString(sqlReader.GetOrdinal("Emp_Name"))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Item")).Equals(DBNull.Value)) Then objApproval.Item = sqlReader.GetString(sqlReader.GetOrdinal("Item"))
        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Item_Info")).Equals(DBNull.Value)) Then objApproval.Item_Info = sqlReader.GetString(sqlReader.GetOrdinal("Item_Info"))
        lstApproval.Add(objApproval)
      End While
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingPRApprovals"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return lstApproval

  End Function

  Public Shared Function GetApprovalActions(ByVal rStrCompanyCode As String, ByVal rStrHandoverSysNo As String, ByVal rStrItemList As String, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of Approval) 'ok

    '-----------------------------------------------------------------------------------------
    '---  1. This section bind approval action records.                                    ---
    '-----------------------------------------------------------------------------------------

    Dim objApproval As Approval
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim lstApproval As List(Of Approval) = New List(Of Approval)
    Dim strSQL As String = ""
    Dim i As Integer = 0

    conSQL = New SqlConnection(rStrConnString)
    conSQL.Open()
    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      If String.IsNullOrEmpty(rStrItemList) Then
        strSQL =
      <string>
        SELECT * FROM 
           (SELECT Unikey = Row_number() OVER( PARTITION BY a.Action_Code ORDER BY a.Handover_SysNo, a.Action_Date) 
                 , a.Company_Code, a.Handover_SysNo, a.Action_Date, b.User_Name as Action_By_Name, a.Action_By,a.Action_Code, sra.Description, a.Remarks, a.Previous_Status, a.Next_Status, a.Item_List   
	           FROM   Handover_Approval_Action a 
		          LEFT JOIN User_Head b on a.Company_Code = b.Company_Code and a.Action_By = b.User_ID 
		          LEFT JOIN SYS_HandoverApprovalAction sra on a.Company_Code = sra.Company_Code and a.Action_Code=sra.Code and sra.Culture_Code=@culture_code  
	           WHERE  (a.Handover_SysNo like @handover_sysno or @handover_sysno is null) 
		          AND  a.Company_Code = @company_code
            ) AS result
          WHERE result.Action_Date >= (SELECT TOP 1 Action_Date FROM Handover_Approval_Action WHERE Handover_SysNo like @handover_sysno and Action_Code=@req_submitted_code ORDER BY Action_Date DESC)
          ORDER BY result.Handover_SysNo, result.Action_Date DESC
      </string>.Value
      Else
        strSQL =
      <string>
        SELECT * FROM 
           (SELECT Unikey = Row_number() OVER( PARTITION BY a.Action_Code ORDER BY a.Handover_SysNo, a.Action_Date) 
                 , a.Company_Code, a.Handover_SysNo, a.Action_Date, b.User_Name as Action_By_Name, a.Action_By,a.Action_Code, sra.Description, a.Remarks, a.Previous_Status, a.Next_Status, a.Item_List   
	           FROM   Handover_Approval_Action a 
		          LEFT JOIN User_Head b on a.Company_Code = b.Company_Code and a.Action_By = b.User_ID 
		          LEFT JOIN SYS_HandoverApprovalAction sra on a.Company_Code = sra.Company_Code and a.Action_Code=sra.Code and sra.Culture_Code=@culture_code 
	           WHERE  (a.Handover_SysNo like @handover_sysno or @handover_sysno is null) 
		          AND  a.Company_Code = @company_code
            ) AS result
          WHERE result.Action_Date >= (SELECT TOP 1 Action_Date FROM Handover_Approval_Action WHERE Handover_SysNo like @handover_sysno and Action_Code=@req_submitted_code And Item_List=@item_list ORDER BY Action_Date DESC)
            AND result.Item_List=@item_list
          ORDER BY result.Handover_SysNo, result.Action_Date DESC
      </string>.Value
      End If
      '------------------------------------------------------------------------------------------------
      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()

      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@handover_sysno", IIf(rStrHandoverSysNo = "", DBNull.Value, rStrHandoverSysNo))
      sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
      sqlCmd.Parameters.AddWithValue("@req_submitted_code", GeneralManager.GetApprovalActionRequestSubmitted)
      sqlCmd.Parameters.Add("@item_list", SqlDbType.VarChar).Value = IIf(String.IsNullOrEmpty(rStrItemList), DBNull.Value, rStrItemList)

      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objApproval = New Approval()
        objApproval.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
        objApproval.Handover_SysNo = sqlReader.GetString(sqlReader.GetOrdinal("Handover_SysNo"))
        objApproval.Unikey = sqlReader.GetInt64(sqlReader.GetOrdinal("Unikey"))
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
      rObjMessage.MsgCode = "GettingHandoverApprovalActions"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return lstApproval

  End Function

  Public Shared Sub InsertApprovalAction(ByVal rObjApproval As Approval, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section inserts/updates handover approval action.                        ---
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
      strSQL = strSQL & "Insert Into Handover_Approval_Action ( "
      strSQL = strSQL & "  Company_Code, "
      strSQL = strSQL & "  Handover_SysNo, "
      strSQL = strSQL & "  Action_Date, "
      strSQL = strSQL & "  Action_By, "
      strSQL = strSQL & "  Action_Code, "
      strSQL = strSQL & "  Remarks,"
      strSQL = strSQL & "  Previous_Status,"
      strSQL = strSQL & "  Next_Status, "
      strSQL = strSQL & "  Item_List "
      strSQL = strSQL & ") "
      strSQL = strSQL & "Values ( "
      strSQL = strSQL & "  @company_code, "
      strSQL = strSQL & "  @handover_sysno, "
      strSQL = strSQL & "  @action_date, "
      strSQL = strSQL & "  @action_by, "
      strSQL = strSQL & "  @action_code, "
      strSQL = strSQL & "  @remarks, "
      strSQL = strSQL & "  @previous_status,"
      strSQL = strSQL & "  @next_status, "
      strSQL = strSQL & "  @item_list "
      strSQL = strSQL & ") "

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()

      sqlCmd.Parameters.AddWithValue("@company_code", rObjApproval.Company_Code)
      sqlCmd.Parameters.AddWithValue("@handover_sysno", rObjApproval.Handover_SysNo)
      sqlCmd.Parameters.AddWithValue("@action_date", Format(Date.Now, GeneralManager.GetDateTimeSaveFormatConfig))
      sqlCmd.Parameters.AddWithValue("@action_by", rObjApproval.Action_By)
      sqlCmd.Parameters.AddWithValue("@action_code", rObjApproval.Action_Code)
      sqlCmd.Parameters.AddWithValue("@previous_status", rObjApproval.Previous_Status)
      sqlCmd.Parameters.AddWithValue("@next_status", rObjApproval.Next_Status)
      sqlCmd.Parameters.AddWithValue("@remarks", rObjApproval.Action_Remarks)
      sqlCmd.Parameters.AddWithValue("@item_list", rObjApproval.Item_List)
      sqlCmd.ExecuteNonQuery()

      trnSQL.Commit()

    Catch ex As SqlException
      trnSQL.Rollback()
      If (ex.Number = 2627 Or ex.Number = 2601) Then
        rObjMessage.MsgCode = "DuplicationRecordHandoverApprovalAction"
        rObjMessage.MsgType = "W"
      Else
        rObjMessage.MsgCode = "InsertingHandoverApprovalAction"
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
