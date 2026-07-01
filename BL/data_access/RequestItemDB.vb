
Imports System.Data.SqlClient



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
            Case "status_desc"
                Return "e.Description"
            Case "status_desc desc"
                Return "e.Description Desc"
            Case "creation_date"
                Return "a.Creation_Date"
            Case "creation_date desc"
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

    Private Shared Function GetBankTokenGroupListSortBy(ByVal rStrSort As String) As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section sets sorting setting for Server List.                             ---
        '-----------------------------------------------------------------------------------------

        Select Case LCase(rStrSort)
            Case "bank_name"
                Return "c.Description"
            Case "bank_name desc"
                Return "c.Description Desc"
            Case "bank_location"
                Return "c.Location"
            Case "bank_location desc"
                Return "c.Location Desc"
            Case "companygroup_name"
                Return "a.Description"
            Case "companygroup_name desc"
                Return "a.Description Desc"
            Case "company_name"
                Return "d.Description"
            Case "company_name desc"
                Return "d.Description Desc"
            Case Else
                Return "c.Description, c.Location, a.Description, d.Description"
        End Select

    End Function


    Private Shared Function GetRequestItemForProcessingSort(ByVal rStrSort As String) As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section sets sorting setting for Server List.                             ---
        '-----------------------------------------------------------------------------------------

        Select Case LCase(rStrSort)
            Case LCase("Request_RefNo")
                Return "x.Request_RefNo"
            Case LCase("Request_RefNo desc")
                Return "x.Request_RefNo Desc"

            Case LCase("Employee_ID")
                Return "x.Emp_ID"
            Case LCase("Employee_ID desc")
                Return "x.Emp_ID Desc"

            Case LCase("Employee_Name")
                Return "x.Emp_Name"
            Case LCase("Employee_Name desc")
                Return "x.Emp_Name Desc"

            Case LCase("ReportingTo_Name")
                Return "x.Reporting_Name"
            Case LCase("ReportingTo_Name desc")
                Return "x.Reporting_Name Desc"

            Case LCase("HOD_Name")
                Return "x.HOD_Name"
            Case LCase("HOD_Name desc")
                Return "x.HOD_Name Desc"

            Case LCase("Creation_Date")
                Return "x.Creation_Date"
            Case LCase("Creation_Date desc")
                Return "x.Creation_Date Desc"

            Case LCase("Item_Desc")
                Return "x.Item"
            Case LCase("Item_Desc desc")
                Return "x.Item Desc"

            Case Else
                Return "x.Creation_Date desc"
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
            strSQL = strSQL & "Select a.*, b.Description as Request_Status_Desc, c.User_Name as Request_By_Name, "
            strSQL = strSQL & "(select top 1 * from (select Emp_Name from Employee_Head where Emp_ID=a.Emp_ID union select User_Name from User_Head where User_ID=a.Emp_ID union select User_Name from User_Head_Temp where User_ID=a.Emp_ID) q)  as Emp_Name "
            strSQL = strSQL & "From   Request_Item_Head a "
            strSQL = strSQL & "LEFT JOIN SYS_RequestStatus b ON a.Company_Code = b.Company_Code and a.Request_Status = b.Code and b.Culture_Code = @culture_code "
            strSQL = strSQL & "LEFT JOIN User_Head c on a.Company_Code = c.Company_Code and a.Request_By = c.User_ID "
            strSQL = strSQL & "Where  (a.Company_Code   = @company_code) and "
            strSQL = strSQL & "       (a.Request_SysNo  = @request_sysno) "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rStrCompanyCode
            sqlCmd.Parameters.Add("@request_sysno", SqlDbType.VarChar).Value = rStrRequestSysNo
            sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)

            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objRequestItem = New RequestItem()
                objRequestItem.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objRequestItem.Request_SysNo = sqlReader.GetString(sqlReader.GetOrdinal("Request_SysNo"))
                objRequestItem.Request_RefNo = sqlReader.GetString(sqlReader.GetOrdinal("Request_RefNo"))
                objRequestItem.Employee_ID = sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Emp_Name")) Then objRequestItem.Employee_Name = sqlReader.GetString(sqlReader.GetOrdinal("Emp_Name"))

                objRequestItem.Request_By = sqlReader.GetString(sqlReader.GetOrdinal("Request_By"))
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Request_By_Name")).Equals(DBNull.Value)) Then

                    objRequestItem.Requester_ByName = sqlReader.GetString(sqlReader.GetOrdinal("Request_By_Name"))
                End If
                If (sqlReader.GetValue(sqlReader.GetOrdinal("Effective_Date")).Equals(DBNull.Value)) Then
                    objRequestItem.Effective_Date = ""
                Else
                    objRequestItem.Effective_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Effective_Date")), GeneralManager.GetDateTimeReadOnlyFormatConfig)
                End If
                If (sqlReader.GetValue(sqlReader.GetOrdinal("Status")).Equals(DBNull.Value)) Then
                Else
                    objRequestItem.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
                End If

                If (sqlReader.GetValue(sqlReader.GetOrdinal("Request_Status")).Equals(DBNull.Value)) Then
                Else
                    objRequestItem.Request_Status = sqlReader.GetString(sqlReader.GetOrdinal("Request_Status"))
                End If

                If (sqlReader.GetValue(sqlReader.GetOrdinal("OnBehalf_By")).Equals(DBNull.Value)) Then
                Else
                    objRequestItem.OnBehalf_By = sqlReader.GetString(sqlReader.GetOrdinal("OnBehalf_By"))
                End If

                If (sqlReader.GetValue(sqlReader.GetOrdinal("Request_Status_Desc")).Equals(DBNull.Value)) Then
                    objRequestItem.Request_Status_Desc = ""
                Else
                    objRequestItem.Request_Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Request_Status_Desc"))
                End If
                If (sqlReader.GetValue(sqlReader.GetOrdinal("Request_Category")).Equals(DBNull.Value)) Then

                Else
                    objRequestItem.Request_Category = sqlReader.GetString(sqlReader.GetOrdinal("Request_Category"))
                End If
                If (sqlReader.GetValue(sqlReader.GetOrdinal("Request_Type")).Equals(DBNull.Value)) Then

                Else
                    objRequestItem.Request_Type = sqlReader.GetString(sqlReader.GetOrdinal("Request_Type"))
                End If
                If (sqlReader.GetValue(sqlReader.GetOrdinal("Email_Key")).Equals(DBNull.Value)) Then

                Else
                    objRequestItem.Email_Key = sqlReader.GetString(sqlReader.GetOrdinal("Email_Key"))
                End If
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




        Return objRequestItem

    End Function

    Public Shared Function GetRequestItems(ByVal rStrCompanyCode As String, ByVal rStrEmployeeID As String, ByVal rStrEmployeeName As String,
                                            ByVal rStrCompanyName As String, ByVal rStrDepartmentName As String,
                                            ByVal rStrReportingToID As String, ByVal rStrReportingToName As String,
                                            ByVal rStrHODID As String, ByVal rStrHODName As String,
                                            ByVal rStrRequestRefNo As String, ByVal rStrStatusDesc As String,
                                            ByVal rStrDateFrom As String, ByVal rStrDateTo As String,
                                            ByVal rBlnNewEmployee As Boolean, ByVal rStrSort As String, ByRef rObjMessage As MessageObject, ByVal rBlnShowAll As Boolean) As List(Of RequestItem)

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds Requests.                                           ---
        '-----------------------------------------------------------------------------------------
        Dim lstRequestItems As List(Of RequestItem) = New List(Of RequestItem)
        Dim objRequestItem As RequestItem = Nothing
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim strSQL As String = ""

        Dim blnReportingTo As Boolean = False
        Dim objAllModules As User = Nothing
        Dim objLimitedAdmin As User = Nothing
        Dim objProviderIT As User = Nothing
        Dim objProviderHR As User = Nothing
        Dim objProviderCS As User = Nothing
        Dim i As Integer = 0
        objAllModules = UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupAllModules, rObjMessage)
        objLimitedAdmin = UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupLimitedAdmin, rObjMessage)
        objProviderIT = UserManager.GetUserItemProvider(GeneralManager.GetCurrentUserID, GeneralManager.GetItemProviderITCode)
        objProviderHR = UserManager.GetUserItemProvider(GeneralManager.GetCurrentUserID, GeneralManager.GetItemProviderHRCode)
        objProviderCS = UserManager.GetUserItemProvider(GeneralManager.GetCurrentUserID, GeneralManager.GetItemProviderCorporateSecretaryCode)

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""


            strSQL = strSQL & "Select b.Company_Code, a.Request_SysNo, a.Request_RefNo, a.Effective_Date, b.Emp_ID , "
            strSQL = strSQL & "       b.Emp_Name, c.Emp_Name as ReportingTo_Name, d.Emp_Name as HOD_Name, a.Request_Status as Form_Status, "
            strSQL = strSQL & "       e.Description as Form_Status_Desc, f.OrgStruct_Description, g.Dept_Description, "
            strSQL = strSQL & "       a.Created_By, a.Creation_Date, a.LastUpdated_By, a.LastUpdated_Date "
            strSQL = strSQL & "       , CORSEC = ISNULL(CASE WHEN isnull(CORSEC,0) = 0 THEN '-' ELSE CASE WHEN CORSEC= CORSECF THEN 'F' ELSE 'P' END END,'-') "
            strSQL = strSQL & "       , HRADM = ISNULL(CASE WHEN isnull(HRADM,0) = 0 THEN '-' ELSE CASE WHEN HRADM= HRADMF THEN 'F' ELSE 'P' END END,'-') "
            strSQL = strSQL & "       , ITHD = ISNULL(CASE WHEN isnull(ITHD,0) = 0 THEN '-' ELSE CASE WHEN ITHD= ITHDF THEN 'F' ELSE 'P' END END,'-')"
            strSQL = strSQL & "From   Employee_Head as b "
            strSQL = strSQL & "         Left Join Request_Item_Head as a on a.Company_Code = b.Company_Code and b.Emp_ID = a.Emp_ID "
            strSQL = strSQL & "         Left Join Employee_Head as c on c.Company_Code = b.Company_Code and b.Reporting_To = c.Emp_ID "
            strSQL = strSQL & "         Left Join Employee_Head as d on d.Company_Code = b.Company_Code and b.HOD_ID = d.Emp_ID "
            strSQL = strSQL & "         Left Join SYS_RequestStatus as e on e.Company_Code = a.Company_Code and a.Request_Status = e.Code and e.Culture_Code = @culture_code "
            strSQL = strSQL & "         Left Join OrgStruct_Head as f on f.Company_Code = b.Company_Code and b.OrgStruct_Code = f.OrgStruct_Code "
            strSQL = strSQL & "         Left Join OrgStruct_Dept as g on g.Company_Code = b.Company_Code and b.OrgStruct_Code = g.OrgStruct_Code and b.Dept_Code = g.Dept_Code "
            strSQL = strSQL & "         LEFT JOIN (	SELECT RID.Request_SysNo, "
            strSQL = strSQL & "								CORSEC = SUM(CASE WHEN ItemProvider_Code= 'CORSEC'  THEN 1 ELSE 0 END) ,"
            strSQL = strSQL & "								HRADM = SUM(CASE WHEN ItemProvider_Code= 'HRADM'  THEN 1 ELSE 0 END) ,"
            strSQL = strSQL & "								ITHD = SUM(CASE WHEN ItemProvider_Code= 'ITHD'  THEN 1 ELSE 0 END ), "
            strSQL = strSQL & "								CORSECF = SUM(CASE WHEN ItemProvider_Code= 'CORSEC' and ((ItemForm_Code = @itemform_physical and requestItemDetail_Status = @itemrequeststatus_fulfilled) or (ItemForm_Code = @itemform_nonphysical and requestItemDetail_Status = @itemrequeststatus_fulfilled and RIH.Status in (@itemrequeststatus_fulfilled, @itemrequeststatus_active))) THEN 1 ELSE 0 END) ,"
            strSQL = strSQL & "								HRADMF = SUM(CASE WHEN ItemProvider_Code= 'HRADM' and ((ItemForm_Code = @itemform_physical and requestItemDetail_Status = @itemrequeststatus_fulfilled) or (ItemForm_Code = @itemform_nonphysical and requestItemDetail_Status = @itemrequeststatus_fulfilled and RIH.Status in (@itemrequeststatus_fulfilled, @itemrequeststatus_active))) THEN 1 ELSE 0 END) ,"
            strSQL = strSQL & "								ITHDF = SUM(CASE WHEN ItemProvider_Code= 'ITHD' and ((ItemForm_Code = @itemform_physical and requestItemDetail_Status = @itemrequeststatus_fulfilled) or (ItemForm_Code = @itemform_nonphysical and requestItemDetail_Status = @itemrequeststatus_fulfilled and RIH.Status in (@itemrequeststatus_fulfilled, @itemrequeststatus_active))) THEN 1 ELSE 0 END ) "
            strSQL = strSQL & "						  FROM	Request_Item_Detail RID "
            strSQL = strSQL & "                JOIN Request_Item_Head RIH ON RID.Company_Code = RIH.Company_Code and RID.Request_SysNo = RIH.Request_SysNo "
            strSQL = strSQL & "								 JOIN Item_Head IH ON RID.Company_Code = IH.Company_Code and  RID.Item_Code = IH.Code "
            strSQL = strSQL & "								 JOIN  Master_ItemCategory MIC ON  RID.Company_Code = MIC.Company_Code and MIC.Code =IH.ItemCategory_Code " ' AND ItemForm_Code ='P'"
            strSQL = strSQL & "						  GROUP BY  RID.Request_SysNo )X ON X.Request_SysNo = a.Request_SysNo "
            strSQL = strSQL & "Where  (b.Company_Code             = @company_code) and "
            strSQL = strSQL & "       (b.Emp_ID                   like @emp_id or @emp_id is null) and "
            strSQL = strSQL & "       (b.Emp_Name                 like @emp_name or @emp_name is null) and "
            strSQL = strSQL & "       (f.OrgStruct_Description    like @orgstruct_desc or f.Short_Name like @orgstruct_desc or @orgstruct_desc is null) and "
            strSQL = strSQL & "       (g.Dept_Description         like @dep_desc or @dep_desc is null) and "
            strSQL = strSQL & "       (("
            strSQL = strSQL & "       (c.Emp_Name                 like @reportingto_name or @reportingto_name is null OR b.Emp_Name like @reportingto_name OR b.Reporting_To IN( SELECT Requester_ID FROM Requester_Delegation WHERE delegatee_ID = @reportingto_id AND CAST(getdate() AS DATE) BETWEEN Delegate_Period_From AND Delegate_Period_To)) and "
            strSQL = strSQL & "       (b.Reporting_To             = @reportingto_id or @reportingto_id is null OR b.Emp_ID = @reportingto_id or a.Created_By = @current_user_id OR b.Reporting_To IN( SELECT Requester_ID FROM Requester_Delegation WHERE delegatee_ID = @reportingto_id AND CAST(getdate() AS DATE) BETWEEN Delegate_Period_From AND Delegate_Period_To) ) and "
            strSQL = strSQL & "       ((d.Emp_Name                 like @hod_name or c.Emp_Name like @hod_name or a.Created_By = @current_user_id) or @hod_name is null) and "
            strSQL = strSQL & "       ((b.HOD_ID                  = @hod_id or b.Reporting_To = @hod_id or a.Created_By = @current_user_id) or @hod_id is null  OR b.hod_id IN( SELECT Requester_ID FROM Requester_Delegation WHERE delegatee_ID = @hod_id AND CAST(getdate() AS DATE) BETWEEN Delegate_Period_From AND Delegate_Period_To)) "
            strSQL = strSQL & "       ) or (@current_user_id in (select User_ID from User_Group where Group_Code = @group_viewallrequest) and @hod_name is null and @reportingto_name is null )) "
            strSQL = strSQL & "       and "

            strSQL = strSQL & "       (a.Request_RefNo            like @request_refno or @request_refno is null) and "
            strSQL = strSQL & "       (a.Created_By               >= @date_from or @date_from  is null) and "
            strSQL = strSQL & "       (a.Created_By               <= @date_to or @date_to  is null) and  "
            strSQL = strSQL & "       (a.Status                   = @status_active) and"
            If rBlnNewEmployee = False Then
                strSQL = strSQL & "     (a.Request_SysNo is not null) and "
                strSQL = strSQL & "       (a.Request_Status                   = @status or @status is null)  "
            Else
                strSQL = strSQL & "       (a.Request_Status                    is null)  "
            End If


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
            sqlCmd.Parameters.Add("@current_user_id", SqlDbType.VarChar).Value = GeneralManager.GetCurrentUserID
            sqlCmd.Parameters.Add("@request_refno", SqlDbType.VarChar).Value = IIf(rStrRequestRefNo = "", DBNull.Value, "%" & rStrRequestRefNo & "%")
            sqlCmd.Parameters.AddWithValue("@date_from", IIf(rStrDateFrom = "", DBNull.Value, rStrDateFrom))
            sqlCmd.Parameters.AddWithValue("@date_to", IIf(rStrDateTo = "", DBNull.Value, rStrDateTo))
            sqlCmd.Parameters.AddWithValue("@status_active", GeneralManager.GetStatusActive)
            sqlCmd.Parameters.AddWithValue("@status", IIf(rStrStatusDesc = "", DBNull.Value, rStrStatusDesc))
            sqlCmd.Parameters.Add("@itemform_physical", SqlDbType.VarChar).Value = GeneralManager.GetItemFormPhysical
            sqlCmd.Parameters.Add("@itemform_nonphysical", SqlDbType.VarChar).Value = GeneralManager.GetItemFormNonPhysical
            sqlCmd.Parameters.Add("@itemrequeststatus_fulfilled", SqlDbType.VarChar).Value = GeneralManager.GetRequestItemStatusFulfilled
            sqlCmd.Parameters.Add("@itemrequeststatus_active", SqlDbType.VarChar).Value = GeneralManager.GetRequestItemStatusActive
            sqlCmd.Parameters.Add("@group_viewallrequest", SqlDbType.VarChar).Value = GeneralManager.GetGroupViewAllRequest
            sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)


            Using AppMonLogging.StepWithProfiler("RequestItemManager", "GetRequestItem", sqlCmd.Parameters, strSQL)
                sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)
            End Using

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
                    objRequestItem.Request_Status = sqlReader.GetString(sqlReader.GetOrdinal("Form_Status"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Form_Status_Desc")).Equals(DBNull.Value)) Then
                    objRequestItem.Request_Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Form_Status_Desc"))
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
                    If objRequestItem.CorpSec_Status_Code = GeneralManager.GetRequestItemStatusPending Then
                        objRequestItem.CorpSec_Status_Desc = Resources.Caption.Pending
                    ElseIf objRequestItem.CorpSec_Status_Code = GeneralManager.GetRequestItemStatusFulfilled Then
                        objRequestItem.CorpSec_Status_Desc = Resources.Caption.Fulfilled
                    Else
                        objRequestItem.CorpSec_Status_Desc = "-"
                    End If
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("HRADM")).Equals(DBNull.Value)) Then
                    objRequestItem.Admin_Status_Code = sqlReader.GetString(sqlReader.GetOrdinal("HRADM"))
                    If objRequestItem.Admin_Status_Code = GeneralManager.GetRequestItemStatusPending Then
                        objRequestItem.Admin_Status_Desc = Resources.Caption.Pending
                    ElseIf objRequestItem.Admin_Status_Code = GeneralManager.GetRequestItemStatusFulfilled Then
                        objRequestItem.Admin_Status_Desc = Resources.Caption.Fulfilled
                    Else
                        objRequestItem.Admin_Status_Desc = "-"
                    End If
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ITHD")).Equals(DBNull.Value)) Then
                    objRequestItem.IT_Status_Code = sqlReader.GetString(sqlReader.GetOrdinal("ITHD"))
                    If objRequestItem.IT_Status_Code = GeneralManager.GetRequestItemStatusPending Then
                        objRequestItem.IT_Status_Desc = Resources.Caption.Pending
                    ElseIf objRequestItem.IT_Status_Code = GeneralManager.GetRequestItemStatusFulfilled Then
                        objRequestItem.IT_Status_Desc = Resources.Caption.Fulfilled
                    Else
                        objRequestItem.IT_Status_Desc = "-"
                    End If
                End If


                lstRequestItems.Add(objRequestItem)
            End While
            sqlReader.Close()

            If rBlnShowAll = True Then
            Else


                For i = lstRequestItems.Count - 1 To 0 Step -1
                    If lstRequestItems.Item(i).Created_By <> GeneralManager.GetCurrentUserID Then
                        blnReportingTo = EmployeeManager.GetEmployeeReportingTo(lstRequestItems(i).Employee_ID, GeneralManager.GetCurrentUserID, rObjMessage)
                        If Not blnReportingTo Then
                            Dim blnHOD = EmployeeManager.GetEmployeeHOD(lstRequestItems(i).Employee_ID, GeneralManager.GetCurrentUserID, rObjMessage)
                            If Not blnHOD Then

                                If UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupAllModules, rObjMessage) Is Nothing Then
                                    ' If UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupLimitedAdmin, rObjMessage) Is Nothing Then
                                    If UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupViewAllRequest, rObjMessage) Is Nothing Then


                                        Dim intDisplay As Integer = 0
                                        If objProviderIT IsNot Nothing And lstRequestItems(i).IT_Status_Desc <> "-" Then
                                            intDisplay = 1
                                        End If
                                        If objProviderHR IsNot Nothing And lstRequestItems(i).Admin_Status_Desc <> "-" Then
                                            intDisplay = 1
                                        End If
                                        If objProviderCS IsNot Nothing And lstRequestItems(i).CorpSec_Status_Desc <> "-" Then
                                            intDisplay = 1
                                        End If
                                        If intDisplay = 0 Then
                                            lstRequestItems.RemoveAt(i)
                                        Else
                                            If lstRequestItems(i).Request_Status = GeneralManager.GetRequestStatusNew Then
                                                lstRequestItems.RemoveAt(i)
                                            End If
                                        End If

                                    End If
                                    'End If
                                End If

                            End If
                        End If
                    End If

                Next
            End If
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

    Public Shared Function GetRequestItemList(ByVal rStrCompanyCode As String, ByVal rStrEmployeeID As String, ByVal rStrEmployeeName As String,
                                              ByVal rStrRequestRefNo As String, ByVal rStrDateFrom As String, ByVal rStrDateTo As String,
                                              ByVal rStrItemDetailStatus As String, ByVal rStrUserID As String,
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
            strSQL = strSQL & "         Left Join Employee_Head As b              On a.Company_Code = b.Company_Code And a.Emp_ID = b.Emp_ID  "
            strSQL = strSQL & "         Left Join OrgStruct_Head As c             On a.Company_Code = c.Company_Code And b.OrgStruct_Code = c.OrgStruct_Code "
            strSQL = strSQL & "         Left Join OrgStruct_Dept As d             On a.Company_Code = d.Company_Code And b.OrgStruct_Code = d.OrgStruct_Code and b.Dept_Code = d.Dept_Code "
            strSQL = strSQL & "         Left Join SYS_RequestItemHeadStatus As e  On a.Company_Code = e.Company_Code And a.Status = e.Code and e.Culture_Code = @culture_code "
            strSQL = strSQL & "Where  (a.Company_Code             = @company_code) "
            strSQL = strSQL & "And    (b.Emp_ID                   Like @emp_id Or @emp_id Is Null) "
            strSQL = strSQL & "And    (b.Emp_Name                 Like @emp_name Or @emp_name Is Null) "
            strSQL = strSQL & "And    (a.Request_RefNo            Like @request_refno or @request_refno Is Null) "
            strSQL = strSQL & "And    (a.Creation_Date            >= @date_from Or @date_from Is Null) "
            strSQL = strSQL & "And    (a.Creation_Date            <= @date_to Or @date_to Is Null) "
            strSQL = strSQL & "And    (b.Status                   <> @EmpStatus Or @EmpStatus Is Null) "
            strSQL = strSQL & "And    (a.Status                   = @RequestHeadStatus Or a.Status                   = @RequestHeadStatus2) "
            strSQL = strSQL & "And Exists "
            strSQL = strSQL & "    (Select Item_Code From Request_Item_Detail As z "
            strSQL = strSQL & "           Left Join Item_Head As y				   On z.Company_Code = y.Company_Code And z.Item_Code = y.Code"
            strSQL = strSQL & "           Left Join Master_ItemCategory As x On z.Company_Code = x.Company_Code And y.ItemCategory_Code = x.Code"
            strSQL = strSQL & "     Where a.Company_Code = z.Company_Code And a.Request_SysNo = z.Request_SysNo "

            If rStrItemDetailStatus = GeneralManager.GetStatusActiveOrPartial Then
                strSQL = strSQL & "     And	  (z.RequestItemDetail_Status  = @itemdetail_statusActive OR z.RequestItemDetail_Status  = @itemdetail_statusPartial) "
            Else
                strSQL = strSQL & "     And	  z.RequestItemDetail_Status  = @itemdetail_status "
            End If

            strSQL = strSQL & "     And   x.ItemForm_Code             = @itemform_code "
            strSQL = strSQL & "     And   x.ItemProvider_Code In "
            strSQL = strSQL & "               (Select ItemProvider_Code From User_ItemProvider "
            strSQL = strSQL & "                Where Company_Code  = a.Company_Code "
            strSQL = strSQL & "                And   User_ID       = @user_id) ) "

            If rStrItemDetailStatus = GeneralManager.GetStatusActiveOrPartial Then

                strSQL = strSQL & "     And   a.Request_SysNo     IN ("
                strSQL = strSQL & "            SELECT DISTINCT RID.Request_SysNo "
                strSQL = strSQL & "            FROM Request_Item_Detail RID"
                strSQL = strSQL & "             LEFT JOIN Handover_Item_Head HIH ON HIH.Request_SysNo = RID.Request_SysNo AND HIH.Company_Code = RID.Company_Code "
                strSQL = strSQL & "                                                 AND	HIH.Status <> @HandoverHeadStatusInactive "
                strSQL = strSQL & "             LEFT JOIN Handover_Item_Detail HID ON HIH.Handover_SysNo = HID.Handover_SysNo "
                strSQL = strSQL & "    									AND HID.Item_Code = RID.Item_Code "
                strSQL = strSQL & "    									AND HIH.Company_Code = HID.Company_Code "
                strSQL = strSQL & "    	        LEFT JOIN Item_Head As b		 On RID.Company_Code = b.Company_Code And RID.Item_Code = b.Code  "
                strSQL = strSQL & "             LEFT JOIN Master_ItemCategory As c	On RID.Company_Code = c.Company_Code and b.ItemCategory_Code = c.Code "
                strSQL = strSQL & "             WHERE	 "
                strSQL = strSQL & "    	                     ItemForm_Code = @ItemFormPhysical"
                strSQL = strSQL & "    	                   AND c.ItemProvider_Code In "
                strSQL = strSQL & "        	                   				(Select ItemProvider_Code From User_ItemProvider  "
                strSQL = strSQL & "        	                                    Where Company_Code  = @company_code"
                strSQL = strSQL & "        	                       	        		And   User_ID       = @user_id)  "
                strSQL = strSQL & "             GROUP BY RID.Request_SysNo ,RID.Item_code,RID.Quantity "
                strSQL = strSQL & "             HAVING RID.Quantity > COUNT(HID.Quantity))"
            End If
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
            sqlCmd.Parameters.Add("@itemdetail_statusPartial", SqlDbType.VarChar).Value = GeneralManager.GetRequestItemDetailStatusPartial
            sqlCmd.Parameters.Add("@itemdetail_statusActive", SqlDbType.VarChar).Value = GeneralManager.GetRequestItemDetailStatusActive
            sqlCmd.Parameters.Add("@itemform_code", SqlDbType.VarChar).Value = GeneralManager.GetItemFormPhysical
            sqlCmd.Parameters.Add("@user_id", SqlDbType.VarChar).Value = rStrUserID
            sqlCmd.Parameters.Add("@EmpStatus", SqlDbType.VarChar).Value = GeneralManager.GetStatusInactive
            sqlCmd.Parameters.Add("@RequestHeadStatus", SqlDbType.VarChar).Value = GeneralManager.GetRequestItemStatusFulfilled
            sqlCmd.Parameters.Add("@RequestHeadStatus2", SqlDbType.VarChar).Value = GeneralManager.GetRequestItemStatusActive
            sqlCmd.Parameters.Add("@HandoverHeadStatusInactive", SqlDbType.VarChar).Value = GeneralManager.GetRequestItemStatusInactive
            sqlCmd.Parameters.Add("@ItemFormPhysical", SqlDbType.VarChar).Value = GeneralManager.GetItemFormPhysical
            sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)

            Using AppMonLogging.StepWithProfiler("RequestItemManager", "GetRequestItemList", sqlCmd.Parameters, sqlCmd.CommandText)
                sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)
            End Using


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
                strSQL = strSQL & "  Request_Status,"
                strSQL = strSQL & "  Request_Type, "
                strSQL = strSQL & "  Request_Category, "
                strSQL = strSQL & "  OnBehalf_By, "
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
                strSQL = strSQL & "  @request_status, "
                strSQL = strSQL & "  @request_type, "
                strSQL = strSQL & "  @request_category, "
                strSQL = strSQL & "  @onbehalf_by, "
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
                strSQL = strSQL & "       Request_By        = @request_by, "
                strSQL = strSQL & "       Effective_Date    = @effective_date, "
                strSQL = strSQL & "       Request_Status    = @request_status, "
                strSQL = strSQL & "       OnBehalf_By       = @onbehalf_by, "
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
            sqlCmd.Parameters.AddWithValue("@request_status", rObjRequestItem.Request_Status)
            sqlCmd.Parameters.AddWithValue("@request_type", rObjRequestItem.Request_Type)
            sqlCmd.Parameters.AddWithValue("@request_category", rObjRequestItem.Request_Category)
            sqlCmd.Parameters.AddWithValue("@onbehalf_by", rObjRequestItem.OnBehalf_By)
            sqlCmd.Parameters.AddWithValue("@created_by", rObjRequestItem.Created_By)
            sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjRequestItem.LastUpdated_By)

            Using AppMonLogging.StepWithProfiler("RequestItemManager", "InsertUpdateRequestItem", sqlCmd.Parameters, sqlCmd.CommandText)
                sqlCmd.ExecuteNonQuery()
            End Using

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
            trnSQL.Dispose()
            conSQL.Close()
            conSQL.Dispose()
            trnSQLLocked.Dispose()
            conSQLLocked.Close()
            conSQLLocked.Dispose()
        End Try
        rObjMessage.ReturnKey = rObjRequestItem.Request_SysNo
    End Sub

    Public Shared Sub UpdateRequestItemStatus(ByVal rObjRequestItem As RequestItem, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section inserts request                                   ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        Dim conSQLLocked As SqlConnection
        'Dim sqlCmdLocked As SqlCommand
        'Dim sqlReaderLocked As SqlDataReader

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
            strSQL = strSQL & "Set     LastUpdated_Date  = getdate()  "
            strSQL = strSQL & "       ,LastUpdated_By    = @lastupdated_by  "
            'If Not String.IsNullOrEmpty(rObjRequestItem.Status) Then strSQL = strSQL & "       ,Status            = @Status  "
            strSQL = strSQL & "       ,Request_Status    = @Request_Status  "
            strSQL = strSQL & "Where  Company_Code      = @company_code and "
            strSQL = strSQL & "       Request_SysNo     = @request_sysno "

            sqlCmd.CommandText = strSQL

            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rObjRequestItem.Company_Code
            sqlCmd.Parameters.Add("@request_sysno", SqlDbType.VarChar).Value = rObjRequestItem.Request_SysNo
            sqlCmd.Parameters.AddWithValue("@Request_Status", rObjRequestItem.Request_Status)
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


    Public Shared Sub UpdateRequestEmailKey(ByVal rObjRequestItem As RequestItem, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section inserts request                                   ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        Dim conSQLLocked As SqlConnection
        'Dim sqlCmdLocked As SqlCommand
        'Dim sqlReaderLocked As SqlDataReader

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
            strSQL = strSQL & "Set    LastUpdated_Date  = getdate(),  "
            strSQL = strSQL & "       LastUpdated_By    = @lastupdated_by,  "
            strSQL = strSQL & "       Email_Key    = @email_key  "
            strSQL = strSQL & "Where  Company_Code      = @company_code and "
            strSQL = strSQL & "       Request_SysNo     = @request_sysno "

            sqlCmd.CommandText = strSQL

            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rObjRequestItem.Company_Code
            sqlCmd.Parameters.Add("@request_sysno", SqlDbType.VarChar).Value = rObjRequestItem.Request_SysNo
            sqlCmd.Parameters.AddWithValue("@email_key", rObjRequestItem.Email_Key)
            sqlCmd.Parameters.AddWithValue("@status", rObjRequestItem.Status)
            sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjRequestItem.LastUpdated_By)

            sqlCmd.ExecuteNonQuery()
            trnSQL.Commit()

        Catch ex As SqlException
            trnSQL.Rollback()
            trnSQLLocked.Rollback()
            rObjMessage.MsgCode = "UpdatingRequestItemEmailKey"
            rObjMessage.MsgType = "E"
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
            strSQL = strSQL & "Select a.Emp_ID, a.Created_By,     b.User_Name as xCreation_By_Name,    a.Creation_Date, "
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
                objRequestItem.Employee_ID = sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID"))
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

    Public Shared Function CheckIsOnlySUBSC(ByVal rStrCompanyCode As String, ByVal rStrRequestSysNo As String) As Boolean

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a Request                                           ---
        '-----------------------------------------------------------------------------------------

        Dim objRequestItem As RequestItem = Nothing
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
            strSQL = strSQL & "From   Request_Item_Detail "
            strSQL = strSQL & "Where  (Company_Code   = @company_code) and "
            strSQL = strSQL & "       (Request_SysNo  = @request_sysno) and "
            strSQL = strSQL & "       (item_code not like ('%subsc%')) "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rStrCompanyCode
            sqlCmd.Parameters.Add("@request_sysno", SqlDbType.VarChar).Value = rStrRequestSysNo

            Using sqlReader As SqlDataReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)
                If sqlReader.HasRows Then
                    Return False
                Else
                    Return True
                End If
            End Using

        Catch ex As SqlException
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return False

    End Function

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

    Public Shared Function GetSubscriptionItem(ByVal rStrCompanyCode As String, ByVal rStrRequestSysNo As String,
                                               ByRef rObjMessage As MessageObject, Optional ItemCode As String = "") As List(Of SubscriptionItem)



        Dim lstSubscriptionItem As List(Of SubscriptionItem) = New List(Of SubscriptionItem)
        Dim objSubscriptionItem As SubscriptionItem = Nothing
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim strSQL As String = ""
        Dim strFilter As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = <string>
                         select e.email,s.* from Request_Item_subscription s 
                                inner join Request_Item_Head i on s.Request_SysNo = i.Request_SysNo
                                left join Employee_Email e on e.Emp_ID = i.Emp_ID
                            where 
                                s.Company_Code = @company_code 
                                and s.Request_SysNo=@request_sysno
                                and (s.ItemCode = @ItemCode or @ItemCode = '')
                     </string>.Value()
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rStrCompanyCode
            sqlCmd.Parameters.Add("@request_sysno", SqlDbType.VarChar).Value = IIf(rStrRequestSysNo Is Nothing Or rStrRequestSysNo = "", "", rStrRequestSysNo)
            sqlCmd.Parameters.Add("@ItemCode", SqlDbType.VarChar).Value = IIf(ItemCode Is Nothing Or ItemCode = "", "", ItemCode)

            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objSubscriptionItem = New SubscriptionItem()
                objSubscriptionItem.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objSubscriptionItem.Request_SysNo = rStrRequestSysNo
                objSubscriptionItem.Subscription_Category_ID = (sqlReader.GetInt32(sqlReader.GetOrdinal("Subscription_Category_ID"))).ToString()
                objSubscriptionItem.Subscription_Subcategory_ID = (sqlReader.GetInt32(sqlReader.GetOrdinal("Subscription_Subcategory_ID"))).ToString()
                objSubscriptionItem.Subscription_ID = (sqlReader.GetInt32(sqlReader.GetOrdinal("Subscription_ID"))).ToString()
                objSubscriptionItem.Subscription_Category_Description = ""
                objSubscriptionItem.Subscription_Subcategory_Description = ""
                objSubscriptionItem.Subscription_Description = ""
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("email")) Then
                    objSubscriptionItem.Email = sqlReader.GetString(sqlReader.GetOrdinal("email"))
                Else
                    objSubscriptionItem.Email = ""
                End If

                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Action")) Then
                    objSubscriptionItem.Action = sqlReader.GetString(sqlReader.GetOrdinal("Action"))
                Else
                    objSubscriptionItem.Action = ""
                End If

                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("ResponseStatus")) Then
                    objSubscriptionItem.ResponseStatus = sqlReader.GetString(sqlReader.GetOrdinal("ResponseStatus"))
                Else
                    objSubscriptionItem.ResponseStatus = ""
                End If

                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("ItemCode")) Then
                    objSubscriptionItem.ItemCode = sqlReader.GetString(sqlReader.GetOrdinal("ItemCode"))

                Else
                    objSubscriptionItem.ItemCode = GeneralManager.getSubscriptionCategoryCode + objSubscriptionItem.Subscription_ID.ToString

                End If

                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("EMP_ID")) Then
                    objSubscriptionItem.Employee_ID = sqlReader.GetString(sqlReader.GetOrdinal("EMP_ID"))

                Else
                    objSubscriptionItem.Employee_ID = ""

                End If

                lstSubscriptionItem.Add(objSubscriptionItem)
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

        Return lstSubscriptionItem

    End Function

    Public Shared Sub UpdateSubscriptionItem(i As SubscriptionItem, ByRef rObjMessage As MessageObject, Optional sqlCmd As SqlCommand = Nothing)

        Dim strSQL As String = ""

        Using conSQL = New SqlConnection(GeneralManager.GetConnectionString)
            Try

                If (sqlCmd Is Nothing) Then

                    conSQL.Open()
                    sqlCmd = New SqlCommand()
                    sqlCmd.Connection = conSQL
                    sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()

                End If

                '------------------------------------------------------------------------------------------------
                strSQL = <string>
                         update Request_Item_subscription set
                                ResponseStatus = @ResponseStatus
                                ,ResponseMsg = @ResponseMsg
                            where 
                                Company_Code = @company_code 
                                and (Request_SysNo=@request_sysno or @request_sysno = '')
                                and (ItemCode = @ItemCode or @ItemCode = '')
                                and (EMP_ID = @EMP_ID or @EMP_ID = '')
                     </string>.Value()
                '------------------------------------------------------------------------------------------------

                sqlCmd.CommandText = strSQL
                sqlCmd.Parameters.Clear()
                sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = GeneralManager.GetCurrentCompanyCode
                sqlCmd.Parameters.Add("@request_sysno", SqlDbType.VarChar).Value = i.Request_SysNo
                sqlCmd.Parameters.Add("@ItemCode", SqlDbType.VarChar).Value = i.ItemCode
                sqlCmd.Parameters.Add("@ResponseStatus", SqlDbType.VarChar).Value = i.ResponseStatus
                sqlCmd.Parameters.Add("@ResponseMsg", SqlDbType.VarChar).Value = i.ResponseMsg
                sqlCmd.Parameters.Add("@EMP_ID", SqlDbType.VarChar).Value = i.Employee_ID

                sqlCmd.ExecuteNonQuery()

            Catch ex As SqlException

                rObjMessage.MsgCode = "UpdateSubscriptionItem"
                rObjMessage.MsgType = "E"
                rObjMessage.MsgNumber = ex.Number

                If (sqlCmd Is Nothing) Then
                    Throw
                End If

            End Try
        End Using

    End Sub

    Public Shared Sub InsertSubscriptionItem(ls As List(Of SubscriptionItem), rStrRequestSysNo As String, ByRef rObjMessage As MessageObject, Optional sqlCmd As SqlCommand = Nothing)

        Dim strSQL As String = ""

        Using conSQL = New SqlConnection(GeneralManager.GetConnectionString)
            Try

                If (sqlCmd Is Nothing) Then

                    conSQL.Open()
                    sqlCmd = New SqlCommand()
                    sqlCmd.Connection = conSQL
                    sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()

                End If

                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "delete from Request_Item_Subscription where Company_Code = @company_code and Request_SysNo=@request_sysno"

                sqlCmd.CommandText = strSQL

                sqlCmd.Parameters.Clear()
                sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = GeneralManager.GetCurrentCompanyCode
                sqlCmd.Parameters.Add("@request_sysno", SqlDbType.VarChar).Value = IIf(rStrRequestSysNo Is Nothing Or rStrRequestSysNo = "", "", rStrRequestSysNo)

                sqlCmd.ExecuteNonQuery()
                '------------------------------------------------------------------------------------------------

                For Each s As SubscriptionItem In ls

                    strSQL = ""
                    strSQL = strSQL & "INSERT INTO [Request_Item_Subscription] "
                    strSQL = strSQL & "([Company_Code] "
                    strSQL = strSQL & ",[Request_SysNo] "
                    strSQL = strSQL & ",[Subscription_Category_ID] "
                    strSQL = strSQL & ",[Subscription_Subcategory_ID] "
                    strSQL = strSQL & ",[Subscription_ID] "
                    strSQL = strSQL & ",[Remark] "
                    strSQL = strSQL & ",[Action] "
                    strSQL = strSQL & ",[UpdateDate] "
                    strSQL = strSQL & ",[ResponseStatus] "
                    strSQL = strSQL & ",[ResponseMsg] "
                    strSQL = strSQL & ",[EMP_ID] "
                    strSQL = strSQL & ",[ItemCode]) "
                    strSQL = strSQL & "VALUES "
                    strSQL = strSQL & "(@Company_Code "
                    strSQL = strSQL & ",@Request_SysNo "
                    strSQL = strSQL & ",@Subscription_Category_ID "
                    strSQL = strSQL & ",@Subscription_Subcategory_ID "
                    strSQL = strSQL & ",@Subscription_ID "
                    strSQL = strSQL & ",@Remark "
                    strSQL = strSQL & ",@Action "
                    strSQL = strSQL & ",getdate() "
                    strSQL = strSQL & ",@ResponseStatus "
                    strSQL = strSQL & ",'' "
                    strSQL = strSQL & ",@EMP_ID "
                    strSQL = strSQL & ",@ItemCode) "

                    sqlCmd.CommandText = strSQL

                    sqlCmd.Parameters.Clear()
                    sqlCmd.Parameters.Add("@Company_Code", SqlDbType.VarChar).Value = GeneralManager.GetCurrentCompanyCode
                    sqlCmd.Parameters.Add("@Request_SysNo", SqlDbType.VarChar).Value = IIf(rStrRequestSysNo Is Nothing Or rStrRequestSysNo = "", "", rStrRequestSysNo)
                    sqlCmd.Parameters.Add("@Subscription_Category_ID", SqlDbType.Int).Value = Integer.Parse(s.Subscription_Category_ID)
                    sqlCmd.Parameters.Add("@Subscription_Subcategory_ID", SqlDbType.Int).Value = Integer.Parse(s.Subscription_Subcategory_ID)
                    sqlCmd.Parameters.Add("@Subscription_ID", SqlDbType.Int).Value = Integer.Parse(s.Subscription_ID)
                    sqlCmd.Parameters.Add("@Remark", SqlDbType.VarChar).Value = IIf(s.Remark Is Nothing Or s.Remark = "", "", s.Remark)
                    sqlCmd.Parameters.Add("@Action", SqlDbType.VarChar).Value = IIf(s.Action Is Nothing Or s.Action = "", "Add", s.Action)
                    sqlCmd.Parameters.Add("@ResponseStatus", SqlDbType.VarChar).Value = GeneralManager.getSubscriptionAPIStatusPending
                    sqlCmd.Parameters.Add("@ItemCode", SqlDbType.VarChar).Value = IIf(s.ItemCode Is Nothing Or s.ItemCode = "", GeneralManager.getSubscriptionCategoryCode + s.Subscription_ID, s.ItemCode)
                    sqlCmd.Parameters.Add("@EMP_ID", SqlDbType.VarChar).Value = IIf(s.Employee_ID Is Nothing Or s.Employee_ID = "", "", s.Employee_ID)
                    sqlCmd.ExecuteNonQuery()

                Next

            Catch ex As SqlException

                If (ex.Number = 2627 Or ex.Number = 2601) Then
                    rObjMessage.MsgCode = "DuplicationRecordRequestSubscription"
                    rObjMessage.MsgType = "W"
                Else
                    rObjMessage.MsgCode = "InsertSubscriptionItem"
                    rObjMessage.MsgType = "E"
                End If
                rObjMessage.MsgNumber = ex.Number

                If (sqlCmd Is Nothing) Then
                    Throw
                End If

            End Try
        End Using


        rObjMessage.ReturnKey = rStrRequestSysNo
    End Sub

    Public Shared Sub InsertSubscriptionItemHead(ls As List(Of SubscriptionItem), ItemCategory_Code As String)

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


            For Each s As SubscriptionItem In ls
                strSQL = <string>
                             IF NOT EXISTS (SELECT Code FROM Item_Head WHERE Code = @Code AND Company_Code = @Company_Code)
                               BEGIN
                                  INSERT INTO [Item_Head]
                                       ([Company_Code]
                                       ,[Code]
                                       ,[Description]
                                       ,[Remark_External]
                                       ,[Remark_Internal]
                                       ,[ItemCategory_Code]
                                       ,[ItemApprovalMgt_Code]
                                       ,[System_Code]
                                       ,[Total_Quantity]
                                       ,[Sequence]
                                       ,[Note_Is_Mandatory]
                                       ,[Status]
                                       ,[Created_By]
                                       ,[Creation_Date]
                                       ,[LastUpdated_By]
                                       ,[LastUpdated_Date])
                                 VALUES
                                       (@Company_Code
                                       ,@Code
                                       ,@Description
                                       ,''
                                       ,''
                                       ,@ItemCategory_Code
                                       ,''
                                       ,''
                                       ,1
                                       ,999
                                       ,''
                                       ,'A'
                                       ,@Created_By
                                       ,getdate()
                                       ,@Created_By
                                       ,getdate())
                               END
                             else
							   BEGIN
                                  update [Item_Head] set [Description] = @Description ,[LastUpdated_Date] = getdate()
                                  WHERE Code = @Code AND Company_Code = @Company_Code
                               END                          
                         </string>.Value()

                sqlCmd.CommandText = strSQL

                sqlCmd.Parameters.Clear()
                sqlCmd.Parameters.Add("@Code", SqlDbType.VarChar).Value = ItemCategory_Code + s.Subscription_ID
                sqlCmd.Parameters.Add("@Company_Code", SqlDbType.VarChar).Value = GeneralManager.GetCurrentCompanyCode
                sqlCmd.Parameters.Add("@Description", SqlDbType.VarChar).Value = s.Subscription_Description
                sqlCmd.Parameters.Add("@ItemCategory_Code", SqlDbType.VarChar).Value = ItemCategory_Code
                sqlCmd.Parameters.Add("@Created_By", SqlDbType.VarChar).Value = GeneralManager.GetCurrentUserID

                sqlCmd.ExecuteNonQuery()

            Next



            trnSQL.Commit()

        Catch ex As SqlException
            trnSQL.Rollback()
            trnSQLLocked.Rollback()
        Finally
            trnSQL.Dispose()
            conSQL.Close()
            conSQL.Dispose()
            trnSQLLocked.Dispose()
            conSQLLocked.Close()
            conSQLLocked.Dispose()
        End Try
    End Sub

    Public Shared Function GetRequestItemDetails(ByVal rStrCompanyCode As String, ByVal rStrRequestSysNo As String,
                                               ByVal rStrItemProviderCode As String, ByVal rStrItemCategoryCode As String,
                                               ByVal rStrItemColumnCode As String, rLstFilter As List(Of String),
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
        Dim strFilter As String = ""
        Dim i As Integer

        If rLstFilter.Count > 0 Then
            For i = 0 To rLstFilter.Count - 1
                If strFilter = "" Then
                    strFilter = "@filter" & i
                Else
                    strFilter = strFilter & ", @filter" & i
                End If
            Next

        End If

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select a.Company_Code, a.Code, a.Description, Case When b.Request_SysNo Is null Then 0 Else 1 End As Selected, "
            strSQL = strSQL & "       isnull(b.RequestItemAction_Code, '') as RequestItemAction_Code, isnull(b.RequestItemDetail_Status, '') as RequestItemDetail_Status, "
            strSQL = strSQL & "       isnull(b.Quantity,0) as Quantity, c.ItemProvider_Code, c.ItemForm_Code, c.ItemColumn_Code, c.ControlType_Code, "
            strSQL = strSQL & "       b.Remark, "
            strSQL = strSQL & "       HasItemAttachment=  ISNULL((select top 1 1 from Item_Attachment x where x.Item_Code = a.Code ) ,0), "
            strSQL = strSQL & "       a.Remark_External "
            strSQL = strSQL & " from Item_Head a "
            strSQL = strSQL & "       LEFT JOIN Request_Item_Detail b on a.Company_Code = b.Company_Code and a.Code = b.Item_Code and (b.Request_SysNo  = @request_sysno ) "
            strSQL = strSQL & "       LEFT JOIN Master_ItemCategory c on c.Company_Code = a.Company_Code and c.Code = a.ItemCategory_Code "
            strSQL = strSQL & "Where  (a.Company_Code       = @company_code) and "
            strSQL = strSQL & "       (c.ItemProvider_Code  = @itemprovider_code or @itemprovider_code is null) and "
            strSQL = strSQL & "       (a.ItemCategory_Code  = @itemcategory_code or @itemcategory_code is null) and "
            strSQL = strSQL & "       (c.ItemColumn_Code    = @itemcolumn_code or @itemcolumn_code is null) and "
            If rLstFilter.Count > 0 Then
                strSQL = strSQL & "     (c.ItemRequest_Filter in (" & strFilter & ") or c.ItemRequest_Filter = @common_item or c.ItemRequest_Filter is null ) and "
            End If
            strSQL = strSQL & "       ((a.Status             = @item_status) or (not b.Request_SysNo is null))"
            strSQL = strSQL & "Order by  " & GetRequestItemDetailTableSortBy(rStrSort)
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rStrCompanyCode
            sqlCmd.Parameters.Add("@item_status", SqlDbType.VarChar).Value = GeneralManager.GetStatusActive
            sqlCmd.Parameters.Add("@common_item", SqlDbType.VarChar).Value = GeneralManager.GetItemFilterCommon
            sqlCmd.Parameters.Add("@request_sysno", SqlDbType.VarChar).Value = IIf(rStrRequestSysNo Is Nothing Or rStrRequestSysNo = "", "", rStrRequestSysNo)
            sqlCmd.Parameters.Add("@itemprovider_code", SqlDbType.VarChar).Value = IIf(rStrItemProviderCode Is Nothing Or rStrItemProviderCode = "", DBNull.Value, rStrItemProviderCode)
            sqlCmd.Parameters.Add("@itemcategory_code", SqlDbType.VarChar).Value = IIf(rStrItemCategoryCode Is Nothing Or rStrItemCategoryCode = "", DBNull.Value, rStrItemCategoryCode)
            sqlCmd.Parameters.Add("@itemcolumn_code", SqlDbType.VarChar).Value = IIf(rStrItemColumnCode Is Nothing, DBNull.Value, IIf(rStrItemColumnCode = "", DBNull.Value, rStrItemColumnCode))
            If rLstFilter.Count > 0 Then
                For i = 0 To rLstFilter.Count - 1
                    sqlCmd.Parameters.Add("@filter" & i, SqlDbType.VarChar).Value = rLstFilter.Item(i)
                Next

            End If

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

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Remark_External")).Equals(DBNull.Value)) Then
                    objRequestItem.Remark_External = sqlReader.GetString(sqlReader.GetOrdinal("Remark_External"))
                End If

                objRequestItem.HasItemAttachment = CType(sqlReader.GetInt32(sqlReader.GetOrdinal("HasItemAttachment")), Boolean)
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

    Public Shared Function GetRequestItemDetailHistorys(ByVal rStrCompanyCode As String, ByVal rStrEmployeeID As String,
                                                 ByVal rStrItemCode As String,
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

            strSQL = strSQL & " SELECT a.Company_Code, a.Request_SysNo, a.Request_RefNo, a.Effective_Date, a.Item_Code, "
            strSQL = strSQL & "       c.ItemCategory_Code,a.RequestItemAction_Code , d.Description as ItemCategory_Desc, "
            strSQL = strSQL & "       Quantity = CASE WHEN ItemForm_Code =@nonphysical_item THEN a.Quantity ELSE Qty END, "
            strSQL = strSQL & "       d.ItemForm_Code, a.Emp_ID, d.ItemProvider_Code, e.Description as ItemProvider_Desc, c.Description "
            strSQL = strSQL & " FROM	( "
            strSQL = strSQL & " 			SELECT	ROW_NUMBER ()OVER (PARTITION BY a.Item_Code ORDER BY b.LastUpdated_Date  DESC) ItemNo, "
            strSQL = strSQL & " 					a.Company_Code, a.Request_SysNo, a.Item_Code,  "
            strSQL = strSQL & " 					a.RequestItemAction_Code ,a.Quantity,a.RequestItemDetail_Status, "
            strSQL = strSQL & " 					b.Emp_ID  , b.Request_RefNo, b.Effective_Date "
            strSQL = strSQL & " 			FROM	Request_Item_Detail a "
            strSQL = strSQL & " 					INNER JOIN Request_Item_Head b on a.Company_Code = b.Company_Code and a.Request_SysNo = b.Request_SysNo "
            strSQL = strSQL & " 			WHERE	(a.Item_Code = @item_code or @item_code is null ) "
            strSQL = strSQL & " 					AND a.Company_Code = @company_code  "
            strSQL = strSQL & " 					AND a.RequestItemDetail_Status = @request_fulfilledstatus  "
            strSQL = strSQL & "        		AND b.Emp_ID = @employee_id  "
            strSQL = strSQL & " 					AND (b.Status = @request_activestatus   ) "
            strSQL = strSQL & " 		) a  "
            strSQL = strSQL & "        LEFT JOIN Item_Head c on c.Company_Code = a.Company_Code and c.Code = a.Item_Code "
            strSQL = strSQL & "        LEFT JOIN Master_ItemCategory d on d.Company_Code = a.Company_Code and d.Code = c.ItemCategory_Code "
            strSQL = strSQL & "        LEFT JOIN SYS_ItemProvider e on e.Company_Code = a.Company_code and e.Code = d.ItemProvider_Code and e.Culture_Code = @culture_code "
            strSQL = strSQL & "        LEFT JOIN User_ItemProvider f on f.Company_Code = a.Company_Code and f.ItemProvider_Code = d.ItemProvider_Code AND User_Id = @UserID "
            strSQL = strSQL & "        LEFT JOIN ( "
            strSQL = strSQL & "        	SELECT Request_SysNo , Item_Code ,COUNT(Quantity) Qty "
            strSQL = strSQL & "        	FROM Handover_Item_Head h  "
            strSQL = strSQL & "        		JOIN Handover_Item_Detail hd ON hd.Company_Code=h.Company_Code AND h.Handover_SysNo = hd.Handover_SysNo  "
            strSQL = strSQL & "        	WHERE	hd.HandoverItemDetail_Status = @HandoverItemDetail_StatusIssued "
            strSQL = strSQL & "        			AND h.Company_Code =@company_code "
            strSQL = strSQL & "       			AND h.status <> @HandoverItemHead_Status "
            strSQL = strSQL & "        	GROUP BY Request_SysNo , Item_Code  "
            strSQL = strSQL & "        	)x ON X.Item_Code = a.Item_Code AND x.Request_SysNo =a.Request_SysNo "
            strSQL = strSQL & " WHERE	( "
            strSQL = strSQL & " 			( "
            strSQL = strSQL & " 				(a.RequestItemDetail_Status = @requestitemdetail_statusfulfilled OR a.RequestItemDetail_Status = @requestitemdetail_statusPartial ) "
            strSQL = strSQL & " 				and QTY  IS NOT NULL "
            strSQL = strSQL & " 				and d.ItemForm_Code = @physical_item "
            strSQL = strSQL & " 			) "
            strSQL = strSQL & " 			or (a.RequestItemDetail_Status = @requestitemdetail_statusfulfilled "
            strSQL = strSQL & " 				AND d.ItemForm_Code = @nonphysical_item "
            strSQL = strSQL & " 				AND a.ItemNo=1 "
            strSQL = strSQL & " 				AND a.RequestItemAction_Code =@RequestItemAction_Request "
            strSQL = strSQL & " 				) "
            strSQL = strSQL & " 		)  "
            strSQL = strSQL & " 		AND ( "
            strSQL = strSQL & " 				f.ItemProvider_Code is not null "
            strSQL = strSQL & " 				OR EXISTS ( "
            strSQL = strSQL & " 					SELECT 1 FROM User_Group WHERE Group_Code IN (@ApproverGROUP,@ALLMODULES,@LIMITEDADMIN) AND User_ID = @UserID) "
            strSQL = strSQL & " 				OR a.Emp_ID in ( "
            strSQL = strSQL & " 					Select Emp_ID "
            strSQL = strSQL & " 					from Employee_Head "
            strSQL = strSQL & " 					where	 (Reporting_To = @UserID) "
            strSQL = strSQL & " 							OR (HOD_ID   = @UserID) "
            strSQL = strSQL & " 							OR (Emp_ID   = @UserID) "
            strSQL = strSQL & " 							OR Reporting_To IN( "
            strSQL = strSQL & " 								SELECT Requester_ID FROM Requester_Delegation WHERE delegatee_ID = @UserID AND CAST(getdate() AS DATE) BETWEEN Delegate_Period_From AND Delegate_Period_To)) "
            strSQL = strSQL & " 			) "
            strSQL = strSQL & " ORDER BY e.Sequence, d.Sequence, d.Description, c.Description, a.Effective_Date "

            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.Add("@requestitemdetail_statusfulfilled", SqlDbType.VarChar).Value = GeneralManager.GetRequestItemDetailStatusFulfilled
            sqlCmd.Parameters.Add("@requestitemdetail_statusactive", SqlDbType.VarChar).Value = GeneralManager.GetRequestItemDetailStatusActive
            sqlCmd.Parameters.Add("@requestitemdetail_statusPartial", SqlDbType.VarChar).Value = GeneralManager.GetRequestItemDetailStatusPartial
            sqlCmd.Parameters.Add("@HandoverItemDetail_StatusIssued", SqlDbType.VarChar).Value = GeneralManager.GetHandoverItemDetailStatusIssued
            sqlCmd.Parameters.Add("@HandoverItemHead_Status", SqlDbType.VarChar).Value = GeneralManager.GetHandoverItemStatusInactive
            sqlCmd.Parameters.Add("@physical_item", SqlDbType.VarChar).Value = GeneralManager.GetItemFormPhysical
            sqlCmd.Parameters.Add("@nonphysical_item", SqlDbType.VarChar).Value = GeneralManager.GetItemFormNonPhysical
            sqlCmd.Parameters.Add("@request_activestatus", SqlDbType.VarChar).Value = GeneralManager.GetRequestItemStatusActive
            sqlCmd.Parameters.Add("@request_fulfilledstatus", SqlDbType.VarChar).Value = GeneralManager.GetRequestItemStatusFulfilled
            sqlCmd.Parameters.Add("@RequestItemAction_Request", SqlDbType.VarChar).Value = GeneralManager.GetRequestItemActionRequest


            sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rStrCompanyCode
            sqlCmd.Parameters.Add("@employee_id", SqlDbType.VarChar).Value = rStrEmployeeID
            sqlCmd.Parameters.Add("@UserID", SqlDbType.VarChar).Value = GeneralManager.GetCurrentUserID
            sqlCmd.Parameters.Add("@item_code", SqlDbType.VarChar).Value = IIf(rStrItemCode Is Nothing Or rStrItemCode = "", DBNull.Value, rStrItemCode)

            sqlCmd.Parameters.AddWithValue("@ApproverGROUP", GeneralManager.GetGroupApprover)
            sqlCmd.Parameters.AddWithValue("@ALLMODULES", GeneralManager.GetGroupAllModules)
            sqlCmd.Parameters.AddWithValue("@LIMITEDADMIN", GeneralManager.GetGroupLimitedAdmin)
            sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)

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
                objRequestItem.ItemCategory_Code = sqlReader.GetString(sqlReader.GetOrdinal("ItemCategory_Code"))
                If (sqlReader.GetValue(sqlReader.GetOrdinal("ItemCategory_Desc")).Equals(DBNull.Value)) Then
                    objRequestItem.ItemCategory_Desc = ""
                Else
                    objRequestItem.ItemCategory_Desc = sqlReader.GetString(sqlReader.GetOrdinal("ItemCategory_Desc"))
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

    Public Shared Function GetRequestItemDetailsForNotification(ByVal rStrCompanyCode As String, ByVal rStrRequestSysNo As String,
                                                           ByVal rStrItemProvider As String,
                                                           ByRef rObjMessage As MessageObject) As List(Of RequestItem)

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds Request Item Details for Handover                          ---
        '-----------------------------------------------------------------------------------------

        Dim lstRequestItems As List(Of RequestItem) = New List(Of RequestItem)
        Dim objRequestItem As RequestItem = Nothing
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
            strSQL = strSQL & "Select	a.Item_Code, b.Description As Item_Description "
            strSQL = strSQL & "From Request_Item_Detail As a "
            strSQL = strSQL & "       Left Join Item_Head As b				On a.Company_Code = b.Company_Code And a.Item_Code = b.Code "
            strSQL = strSQL & "       Left Join Master_ItemCategory As c	On a.Company_Code = c.Company_Code and b.ItemCategory_Code = c.Code "
            strSQL = strSQL & "Where  (a.Company_Code               = @company_code) "
            strSQL = strSQL & "And		(a.Request_SysNo		          = @request_sysno) "
            strSQL = strSQL & "And		(c.ItemProvider_Code          = @itemprovider_code) "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rStrCompanyCode
            sqlCmd.Parameters.Add("@request_sysno", SqlDbType.VarChar).Value = rStrRequestSysNo
            sqlCmd.Parameters.Add("@itemprovider_code", SqlDbType.VarChar).Value = rStrItemProvider

            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objRequestItem = New RequestItem()

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Item_Code")).Equals(DBNull.Value)) Then
                    objRequestItem.Item_Code = sqlReader.GetString(sqlReader.GetOrdinal("Item_Code"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Item_Description")).Equals(DBNull.Value)) Then
                    objRequestItem.Item_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Item_Description"))
                End If

                lstRequestItems.Add(objRequestItem)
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

        Return lstRequestItems

    End Function

    Public Shared Function GetRequestItemDetailsByItemForm(ByVal rStrCompanyCode As String, ByVal rStrEmployeeID As String, ByVal rStrItemFormCode As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of RequestItem)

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
            strSQL = <string>
       SELECT Company_Code, '' Request_SysNo, Item_Code, 1 Quantity,  RequestItemAction_Code,  RequestItemDetail_Status 
  FROM	(  
  			SELECT	ROW_NUMBER ()OVER (PARTITION BY a.Item_Code,b.Emp_ID ORDER BY b.LastUpdated_Date  DESC) ItemNo,  
  					a.* 
  			FROM	Request_Item_Detail a  
   					INNER JOIN Request_Item_Head b on a.Company_Code = b.Company_Code and a.Request_SysNo = b.Request_SysNo  
   					LEFT JOIN Item_Head c on c.Company_Code = a.Company_Code and c.Code = a.Item_Code
   					LEFT JOIN Master_ItemCategory d on c.Company_Code = d.Company_Code and   c.ItemCategory_Code  = d.Code  
   			WHERE	a.Company_Code = @company_code 
  					and (d.ItemForm_Code  =@ItemForm_Code_NonPhysical) 
           	AND b.Emp_ID = @employee_id   
   					AND (b.Status = @request_activestatus   )     
   					AND (a.RequestItemDetail_Status = @request_fulfilledstatus )     
   		) a    
  WHERE a.ItemNo = 1 
  			and a.RequestItemAction_Code=@RequestItemRequestAction </string>.Value()


            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rStrCompanyCode
            sqlCmd.Parameters.Add("@requestitemdetail_statusfulfilled", SqlDbType.VarChar).Value = GeneralManager.GetRequestItemDetailStatusFulfilled
            sqlCmd.Parameters.Add("@requestitemdetail_statusactive", SqlDbType.VarChar).Value = GeneralManager.GetRequestItemDetailStatusActive
            sqlCmd.Parameters.Add("@request_fulfilledstatus", SqlDbType.VarChar).Value = GeneralManager.GetRequestItemStatusFulfilled
            sqlCmd.Parameters.Add("@request_activestatus", SqlDbType.VarChar).Value = GeneralManager.GetRequestItemStatusActive
            sqlCmd.Parameters.Add("@ItemCategoryBusinessApp", SqlDbType.VarChar).Value = GeneralManager.GetItemCategoryBusinessApplication + "%"
            sqlCmd.Parameters.Add("@ItemCategorySharedFolder", SqlDbType.VarChar).Value = GeneralManager.GetItemCategoryShareFolder
            sqlCmd.Parameters.Add("@RequestItemRequestAction", SqlDbType.VarChar).Value = GeneralManager.GetRequestItemActionRequest
            sqlCmd.Parameters.Add("@ItemForm_Code_NonPhysical", SqlDbType.VarChar).Value = rStrItemFormCode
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


    Public Shared Function GetRequestItemDetailsForHandover(ByVal rStrCompanyCode As String, ByVal rStrRequestSysNo As String,
                                                            ByVal rStrItemProvider As String, ByVal rStrItemDetailStatus As String,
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
        Dim strItemCode As String = ""
        Dim intQty As Integer
        Dim intI As Integer
        Dim intSeq As Integer

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = <string>
      
      Select	a.Item_Code, b.Description As Item_Description, '' As ItemSysNo, '' As Item_Remark , 
      		Quantity =  a.Quantity - ISNULL(x.HandoverItemCount,0)  - ISNULL(bk.HandoverItemCount,0) , 
          @HandoverItemDetail_Status As ItemDetail_Status, 
      	  getdate() As Status_Date, '' As Status_Remark , 
      		Item_Info = CASE WHEN ISNULL(a.Item_Code,'') = @bank_token_Physical THEN @group + bteg.description  ELSE '' END , 
      		bt.EntityGroup_Code, bteg.description EntityGroup_Desc 
      From Request_Item_Detail As a 
             Left Join  ( 
      			      SELECT DISTINCT EntityGroup_Code ,Company_Code ,Request_SysNo 
      			      FROM Request_Item_BankToken a  
      			      WHERE EntityGroup_Code NOT IN ( 
         			              Select EntityGroup_Code 
      					      			FROM Handover_Item_Head h  
      					      				    JOIN Handover_Item_Detail b ON h.Handover_SysNo = b.Handover_SysNo AND b.Company_Code = h.Company_Code 
      													                                	AND b.item_code = @bank_token_Physical 
      													                                	AND h.Request_SysNo = @request_sysno  
      													                                	AND h.Status != @HandoverItemHead_Status 
      						) AND Request_SysNo  = @request_sysno AND item_code = @bank_token_Physical AND a.status = 'A'  AND a.action_code  = 'A'
      			  )bt ON a.Company_Code = bt.Company_Code And a.Request_SysNo = bt.Request_SysNo  AND item_code = @bank_token_Physical 
             Left Join Master_BankTokenEntityGroup As bteg				On a.Company_Code = bteg.Company_Code And bteg.code = bt.EntityGroup_Code 
             Left Join Item_Head As b				On a.Company_Code = b.Company_Code And a.Item_Code = b.Code 
             Left Join Master_ItemCategory As c	On a.Company_Code = c.Company_Code and b.ItemCategory_Code = c.Code 
             LEFT JOIN ( 
             	SELECT E.Item_Code , COUNT(*) HandoverItemCount 
             	FROM Handover_Item_Head AS d  
             		 LEFT JOIN Handover_Item_Detail as E ON  d.Company_Code = e.Company_Code and E.Handover_SysNo =d.Handover_SysNo 
             	WHERE d.Company_Code                  =   @company_code	
             			  AND d.Request_SysNo             =   @request_sysno 
             			  AND d.status                    !=   @HandoverItemHead_Status 
      --       			  AND E.HandoverItemDetail_Status =   @HandoverItemDetail_Status 
             	GROUP BY  E.Item_Code 
             	) x ON x.Item_Code = a.Item_Code 
             LEFT JOIN ( 
             	SELECT d.Item_Code , COUNT(*) HandoverItemCount 
             	FROM Request_Item_BankToken AS d  
             	WHERE d.Company_Code                  =   @company_code	
             			  AND d.Request_SysNo             =   @request_sysno 
             			  AND d.status                    =  'F' 
             	GROUP BY  d.Item_Code 
             	) bk ON bk.Item_Code = a.Item_Code 
      Where  (a.Company_Code               = @company_code) 
      And		(a.Request_SysNo		          = @request_sysno) 
      And		(c.ItemProvider_Code          = @itemprovider_code) 
      And		(c.ItemForm_Code              = @itemform_code) 
      --And		(a.RequestItemDetail_Status		= @itemdetail_status) 

</string>.Value()
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rStrCompanyCode
            sqlCmd.Parameters.Add("@request_sysno", SqlDbType.VarChar).Value = rStrRequestSysNo
            sqlCmd.Parameters.Add("@itemprovider_code", SqlDbType.VarChar).Value = rStrItemProvider
            sqlCmd.Parameters.Add("@itemform_code", SqlDbType.VarChar).Value = GeneralManager.GetItemFormPhysical
            sqlCmd.Parameters.Add("@itemdetail_status", SqlDbType.VarChar).Value = rStrItemDetailStatus
            sqlCmd.Parameters.Add("@HandoverItemDetail_Status", SqlDbType.VarChar).Value = "" 'GeneralManager.GetHandoverItemDetailStatusIssued
            sqlCmd.Parameters.Add("@HandoverItemHead_Status", SqlDbType.VarChar).Value = GeneralManager.GetHandoverItemStatusInactive
            sqlCmd.Parameters.Add("@bank_token_Physical", SqlDbType.VarChar).Value = GeneralManager.GetItemBankTokenPhysical
            sqlCmd.Parameters.Add("@group", SqlDbType.VarChar).Value = Resources.Caption.CompanyGroup & ": "

            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)
            intSeq = 0
            While sqlReader.Read()

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Quantity")).Equals(DBNull.Value)) Then
                    intQty = sqlReader.GetInt32(sqlReader.GetOrdinal("Quantity"))
                End If

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Item_Code")).Equals(DBNull.Value)) Then
                    strItemCode = sqlReader.GetString(sqlReader.GetOrdinal("Item_Code"))
                End If

                If strItemCode = GeneralManager.GetItemBankTokenPhysical Then intQty = 1

                intI = 0
                While intI < intQty
                    intSeq = intSeq + 1
                    objHandoverItem = New HandoverItem()
                    objHandoverItem.Quantity = 1
                    objHandoverItem.Sequence = intSeq

                    If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Item_Code")).Equals(DBNull.Value)) Then
                        objHandoverItem.Item_Code = sqlReader.GetString(sqlReader.GetOrdinal("Item_Code"))
                    End If
                    If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Item_Description")).Equals(DBNull.Value)) Then
                        objHandoverItem.Item_Description = sqlReader.GetString(sqlReader.GetOrdinal("Item_Description"))
                    End If
                    If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Item_Info")).Equals(DBNull.Value)) Then
                        objHandoverItem.Item_Info = sqlReader.GetString(sqlReader.GetOrdinal("Item_Info"))
                    End If
                    If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Item_Remark")).Equals(DBNull.Value)) Then
                        objHandoverItem.Item_Remark = sqlReader.GetString(sqlReader.GetOrdinal("Item_Remark"))
                    End If

                    If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ItemDetail_Status")).Equals(DBNull.Value)) Then
                        objHandoverItem.ItemDetail_Status = sqlReader.GetString(sqlReader.GetOrdinal("ItemDetail_Status"))
                    End If
                    If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Status_Date")).Equals(DBNull.Value)) Then
                        objHandoverItem.Status_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Status_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
                    End If
                    If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Status_Remark")).Equals(DBNull.Value)) Then
                        objHandoverItem.Status_Remark = sqlReader.GetString(sqlReader.GetOrdinal("Status_Remark"))
                    End If
                    If Not (sqlReader.GetValue(sqlReader.GetOrdinal("EntityGroup_Code")).Equals(DBNull.Value)) Then
                        objHandoverItem.Entity_Group_Code = sqlReader.GetString(sqlReader.GetOrdinal("EntityGroup_Code"))
                    End If
                    If Not (sqlReader.GetValue(sqlReader.GetOrdinal("EntityGroup_Desc")).Equals(DBNull.Value)) Then
                        objHandoverItem.Entity_Group_Desc = sqlReader.GetString(sqlReader.GetOrdinal("EntityGroup_Desc"))
                    End If

                    lstHandoverItems.Add(objHandoverItem)
                    intI = intI + 1
                End While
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

    Public Shared Function GetTotalRequestItemDetailsForFulFillment(ByVal rStrCompanyCode As String, ByVal rStrRequestSysNo As String,
                                                                    ByVal rStrItemProviderCode As String, ByRef rObjMessage As MessageObject) As Integer

        '-------------------------------------------------------------------------------------------------
        '---  1. This section return total count of item details which are in Active or Partial status.---
        '-------------------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim intCount As Integer
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = <string>
                SELECT count(*) as count
                FROM Request_Item_Head a
                  LEFT JOIN Request_Item_Detail b   ON b.Company_Code = a.Company_Code AND a.Request_SysNo = b.Request_SysNo
                  LEFT JOIN Item_Head c             ON b.Company_Code = c.Company_Code AND b.Item_Code = c.Code
                  LEFT JOIN Master_ItemCategory d   ON d.Company_Code = c.Company_Code AND d.Code = c.ItemCategory_Code
                  LEFT JOIN SYS_RequestItemAction e ON a.Company_Code = e.Company_Code AND b.RequestItemAction_Code = e.Code AND e.Culture_Code = 'en-US' 
                  LEFT JOIN (SELECT EntityGroup_Code ,Request_SysNo,Company_Code FROM Request_Item_BankToken WHERE status= @bank_request_status GROUP BY  EntityGroup_Code ,Request_SysNo,Company_Code) f ON a.Company_Code =f.Company_Code AND a.Request_SysNo = f.Request_SysNo  
                  LEFT JOIN Master_BankTokenEntityGroup As bteg	ON a.Company_Code = bteg.Company_Code And bteg.code = f.EntityGroup_Code 
                WHERE a.Company_Code = @company_code 
                      AND a.Request_SysNo = @request_sysno
                      AND a.Request_Status != @request_status 
                      AND b.RequestItemDetail_Status in ('A','T') 
                      AND d.ItemProvider_Code = @itemprovider_code
               </string>.Value
            '------------------------------------------------------------------------------------------------
            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rStrCompanyCode
            sqlCmd.Parameters.Add("@request_sysno", SqlDbType.VarChar).Value = rStrRequestSysNo
            sqlCmd.Parameters.Add("@request_status", SqlDbType.VarChar).Value = GeneralManager.GetHandoverItemStatusInactive
            sqlCmd.Parameters.Add("@itemprovider_code", SqlDbType.VarChar).Value = rStrItemProviderCode
            sqlCmd.Parameters.Add("@bank_request_status", SqlDbType.VarChar).Value = GeneralManager.GetHandoverItemStatusActive
            intCount = Convert.ToInt32(sqlCmd.ExecuteScalar())

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingTotalRequestItemDetailsForFulFillment"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return intCount

    End Function

    Public Shared Function GetTotalRequestItemDetailsForHandover(ByVal rStrCompanyCode As String, ByVal rStrRequestSysNo As String,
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

    Public Shared Sub InsertUpdateRequestItemDetail(ByVal rObjRequestItem As RequestItem, ByRef rObjMessage As MessageObject, Optional sqlCmd As SqlCommand = Nothing)

        'Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        Using conSQL = New SqlConnection(GeneralManager.GetConnectionString)
            Try

                If (sqlCmd Is Nothing) Then

                    conSQL.Open()
                    sqlCmd = New SqlCommand()
                    sqlCmd.Connection = conSQL
                    sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()

                End If


                '------------------------------------------------------------------------------------------------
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

            Catch ex As SqlException

                If (ex.Number = 2627 Or ex.Number = 2601) Then
                    rObjMessage.MsgCode = "DuplicationRecordRequestItemDetail"
                    rObjMessage.MsgType = "W"
                Else
                    rObjMessage.MsgCode = "InsertingUpdatingRequestItemDetail"
                    rObjMessage.MsgType = "E"
                End If
                rObjMessage.MsgNumber = ex.Number

                If (sqlCmd Is Nothing) Then
                    Throw
                End If

            End Try
        End Using


        rObjMessage.ReturnKey = rObjRequestItem.Item_Code
    End Sub

    Public Shared Sub InsertRequestItemDetailHistory(ByVal rObjRequestItem As RequestItem, ByRef rObjMessage As MessageObject, Optional sqlCmd As SqlCommand = Nothing)

        '-----------------------------------------------------------------------------------------
        '---  1. This section inserts request                                   ---
        '-----------------------------------------------------------------------------------------
        Dim strSQL As String = ""

        Using conSQL = New SqlConnection(GeneralManager.GetConnectionString)

            Try
                If (sqlCmd Is Nothing) Then

                    conSQL.Open()
                    sqlCmd = New SqlCommand()
                    sqlCmd.Connection = conSQL
                    sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()

                End If


                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Insert Into Request_Item_Detail_History ( "
                strSQL = strSQL & "  Company_Code, "
                strSQL = strSQL & "  Request_SysNo, "
                strSQL = strSQL & "  Item_Code, "
                strSQL = strSQL & "  EntityGroup_Code, "
                strSQL = strSQL & "  Item_sysNo, "
                strSQL = strSQL & "  Action_Code, "
                strSQL = strSQL & "  Action_Date, "
                strSQL = strSQL & "  Action_Remark, "
                strSQL = strSQL & "  Action_By "
                strSQL = strSQL & ") "
                strSQL = strSQL & "Values ( "
                strSQL = strSQL & "  @company_code, "
                strSQL = strSQL & "  @request_sysno, "
                strSQL = strSQL & "  @item_code, "
                strSQL = strSQL & "  @entitygroup_code, "
                strSQL = strSQL & "  @item_sysno, "
                strSQL = strSQL & "  @action_code, "
                strSQL = strSQL & "  getdate(), "
                strSQL = strSQL & "  @action_remark, "
                strSQL = strSQL & "  @action_by "
                strSQL = strSQL & ") "



                sqlCmd.CommandText = strSQL

                sqlCmd.Parameters.Clear()
                sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rObjRequestItem.Company_Code
                sqlCmd.Parameters.Add("@request_sysno", SqlDbType.VarChar).Value = rObjRequestItem.Request_SysNo
                sqlCmd.Parameters.Add("@item_code", SqlDbType.VarChar).Value = rObjRequestItem.Item_Code
                sqlCmd.Parameters.Add("@entitygroup_code", SqlDbType.VarChar).Value = rObjRequestItem.BankToken_CompanyGroup_Code
                sqlCmd.Parameters.Add("@item_sysno", SqlDbType.VarChar).Value = rObjRequestItem.BankToken_SysNo
                sqlCmd.Parameters.AddWithValue("@action_code", rObjRequestItem.RequestItemDetail_Status)
                sqlCmd.Parameters.AddWithValue("@action_remark", rObjRequestItem.Fulfillment_Remark)
                sqlCmd.Parameters.AddWithValue("@action_by", GeneralManager.GetCurrentUserID)
                sqlCmd.ExecuteNonQuery()

            Catch ex As SqlException

                If (ex.Number = 2627 Or ex.Number = 2601) Then
                    rObjMessage.MsgCode = "DuplicationRecordRequestItemDetailHistory"
                    rObjMessage.MsgType = "W"
                Else
                    rObjMessage.MsgCode = "InsertingUpdatingRequestItemDetailHistory"
                    rObjMessage.MsgType = "E"
                End If
                rObjMessage.MsgNumber = ex.Number

                If (sqlCmd Is Nothing) Then
                    Throw
                End If

            End Try

        End Using

        rObjMessage.ReturnKey = rObjRequestItem.Item_Code
    End Sub

    Public Shared Sub UpdateRequestItemDetailStatus(ByVal rObjRequestItem As RequestItem, ByRef rObjMessage As MessageObject, Optional sqlCmd As SqlCommand = Nothing)

        '-----------------------------------------------------------------------------------------
        '---  1. This section update status of request item detail                             ---
        '-----------------------------------------------------------------------------------------

        'Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        Using conSQL = New SqlConnection(GeneralManager.GetConnectionString)
            Try

                If (sqlCmd Is Nothing) Then

                    conSQL.Open()
                    sqlCmd = New SqlCommand()
                    sqlCmd.Connection = conSQL
                    sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()

                End If


                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Update Request_Item_Detail  "
                strSQL = strSQL & "Set    RequestItemDetail_Status  = @status "
                strSQL = strSQL & "Where  Company_Code              = @company_code "
                strSQL = strSQL & "And    Request_SysNo             = @request_sysno "
                strSQL = strSQL & "And    Item_Code                 = @item_code "
                '------------------------------------------------------------------------------------------------

                sqlCmd.CommandText = strSQL
                sqlCmd.Parameters.Clear()
                sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rObjRequestItem.Company_Code
                sqlCmd.Parameters.Add("@request_sysno", SqlDbType.VarChar).Value = rObjRequestItem.Request_SysNo
                sqlCmd.Parameters.AddWithValue("@status", rObjRequestItem.RequestItemDetail_Status)
                sqlCmd.Parameters.AddWithValue("@item_code", rObjRequestItem.Item_Code)
                sqlCmd.ExecuteNonQuery()

            Catch ex As SqlException
                rObjMessage.MsgCode = "InsertingUpdatingRequestItemDetail"
                rObjMessage.MsgType = "E"
                rObjMessage.MsgNumber = ex.Number

                If (sqlCmd Is Nothing) Then
                    Throw
                End If

            End Try
        End Using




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

    Public Shared Function CheckBankTokenRequestDetailFulfilled(ByVal rStrCompanyCode As String, ByVal rStrRequestSysNo As String, ByVal rStrEntityGroupCode As String, ByRef rObjMessage As MessageObject) As Boolean

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds Request Items for popup.                                   ---
        '-----------------------------------------------------------------------------------------
        Dim lstRequestItems As List(Of RequestItem) = New List(Of RequestItem)
        Dim objRequestItem As RequestItem = Nothing
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim strSQL As String = ""
        CheckBankTokenRequestDetailFulfilled = True
        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & " Select * from Request_Item_BankToken a "
            strSQL = strSQL & " Where  a.Company_Code = @company_code "
            strSQL = strSQL & "    and a.Request_SysNo = @request_sysno "
            'strSQL = strSQL & "    and a.EntityGroup_Code = @EntityGroup_Code "
            strSQL = strSQL & "    and a.Status <> @fulfilled_status "

            '------------------------------------------------------------------------------------------------
            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()

            sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rStrCompanyCode
            sqlCmd.Parameters.Add("@request_sysno", SqlDbType.VarChar).Value = rStrRequestSysNo
            sqlCmd.Parameters.Add("@EntityGroup_Code", SqlDbType.VarChar).Value = rStrEntityGroupCode
            sqlCmd.Parameters.Add("@fulfilled_status", SqlDbType.VarChar).Value = GeneralManager.GetRequestItemStatusFulfilled

            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            If sqlReader.Read() Then
                CheckBankTokenRequestDetailFulfilled = False
            End If
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "CheckBankTokenRequestDetailFulfilled"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

    End Function

    Public Shared Function CheckItemUsedInRequest(ByVal rStrCompanyCode As String, ByVal rStrItemCode As String, ByRef rObjMessage As MessageObject) As Boolean

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds Request Items for popup.                                   ---
        '-----------------------------------------------------------------------------------------
        Dim lstRequestItems As List(Of RequestItem) = New List(Of RequestItem)
        Dim objRequestItem As RequestItem = Nothing
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim strSQL As String = ""
        CheckItemUsedInRequest = False
        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""

            strSQL = strSQL & "Select * from Request_Item_Head a "
            strSQL = strSQL & "LEFT JOIN Request_Item_Detail b on a.Company_Code = b.Company_Code and a.Request_SysNo = b.Request_SysNo "
            strSQL = strSQL & "where a.Company_Code = @company_code "
            strSQL = strSQL & "  and b.Item_Code = @item_code "
            strSQL = strSQL & "  and a.Status <> @inactive_status"

            '------------------------------------------------------------------------------------------------
            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()

            sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rStrCompanyCode
            sqlCmd.Parameters.Add("@item_code", SqlDbType.VarChar).Value = rStrItemCode
            sqlCmd.Parameters.Add("@inactive_status", SqlDbType.VarChar).Value = GeneralManager.GetRequestItemStatusInactive

            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            If sqlReader.Read() Then
                CheckItemUsedInRequest = True
            End If
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "CheckItemUsedInRequest"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

    End Function

    Public Shared Function CheckRequiredTopManagementApproval(ByVal rStrCompanyCode As String, ByVal rStrRequestSysNo As String, ByRef rObjMessage As MessageObject) As Boolean

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds Request Items for popup.                                   ---
        '-----------------------------------------------------------------------------------------
        Dim lstRequestItems As List(Of RequestItem) = New List(Of RequestItem)
        Dim objRequestItem As RequestItem = Nothing
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim strSQL As String = ""
        CheckRequiredTopManagementApproval = False
        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""

            strSQL = strSQL & "Select COUNT(*) as CountItem from Request_Item_Head a "
            strSQL = strSQL & "  LEFT JOIN Request_Item_Detail b on a.Company_Code = b.Company_Code and a.Request_SysNo = b.Request_SysNo "
            strSQL = strSQL & "  LEFT JOIN Item_Head c on c.Company_Code = a.Company_Code and c.Code = b.Item_Code "
            strSQL = strSQL & "where a.Company_Code = @company_code "
            strSQL = strSQL & "  and c.ItemApprovalMgt_Code <> '' "
            strSQL = strSQL & "  and a.Request_SysNo = @request_sysno "


            '------------------------------------------------------------------------------------------------
            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()

            sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rStrCompanyCode
            sqlCmd.Parameters.Add("@request_sysno", SqlDbType.VarChar).Value = rStrRequestSysNo

            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            If sqlReader.Read() Then
                If sqlReader.GetInt32(sqlReader.GetOrdinal("CountItem")) > 0 Then
                    CheckRequiredTopManagementApproval = True
                Else : CheckRequiredTopManagementApproval = False
                End If

            End If
            sqlReader.Close()
            Return CheckRequiredTopManagementApproval
        Catch ex As SqlException
            rObjMessage.MsgCode = "CheckItemUsedInRequest"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

    End Function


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
            strSQL = strSQL & "Select a.*,b.Description Reviewed_Status_Desc , EH.Emp_Name Reviewed_By_Name "
            strSQL = strSQL & "From   Request_Item_Remark a "
            strSQL = strSQL & "       LEFT JOIN SYS_ItemProviderReviewStatus b ON a.Reviewed_Status = b.Code and b.Culture_Code = @culture_code  "
            strSQL = strSQL & "       LEFT JOIN Employee_Head EH  on a.Reviewed_By = EH.Emp_id  "
            strSQL = strSQL & "Where  (a.Company_Code   = @company_code) and "
            strSQL = strSQL & "       (a.Request_SysNo  = @request_sysno) and "
            strSQL = strSQL & "       (a.Provider_Code  = @provider_code) "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rStrCompanyCode
            sqlCmd.Parameters.Add("@request_sysno", SqlDbType.VarChar).Value = rStrRequestSysNo
            sqlCmd.Parameters.Add("@provider_code", SqlDbType.VarChar).Value = rStrProviderCode
            sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)

            Using AppMonLogging.StepWithProfiler("RequestItemManager", "GetRequestItemRemark", rStrRequestSysNo, sqlCmd.CommandText)
                sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)
            End Using


            While sqlReader.Read()

                objRequestItem = New RequestItem()
                objRequestItem.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objRequestItem.Request_SysNo = sqlReader.GetString(sqlReader.GetOrdinal("Request_SysNo"))
                objRequestItem.Provider_Code = sqlReader.GetString(sqlReader.GetOrdinal("Provider_Code"))
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Remark")).Equals(DBNull.Value)) Then
                    objRequestItem.Remark = sqlReader.GetString(sqlReader.GetOrdinal("Remark"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Remark")).Equals(DBNull.Value)) Then
                    objRequestItem.Remark = sqlReader.GetString(sqlReader.GetOrdinal("Remark"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Reviewed_Comment")).Equals(DBNull.Value)) Then
                    objRequestItem.Provider_Comment = sqlReader.GetString(sqlReader.GetOrdinal("Reviewed_Comment"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Reviewed_Status")).Equals(DBNull.Value)) Then
                    objRequestItem.Provider_Review_Status = sqlReader.GetString(sqlReader.GetOrdinal("Reviewed_Status"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Reviewed_Status_Desc")).Equals(DBNull.Value)) Then
                    objRequestItem.Provider_Review_Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Reviewed_Status_Desc"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Reviewed_By")).Equals(DBNull.Value)) Then
                    objRequestItem.Provider_Review_By = sqlReader.GetString(sqlReader.GetOrdinal("Reviewed_By"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Reviewed_By_Name")).Equals(DBNull.Value)) Then
                    objRequestItem.Provider_Review_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("Reviewed_By_Name"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Reviewed_Date")).Equals(DBNull.Value)) Then
                    objRequestItem.Provider_Review_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Reviewed_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
                End If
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

    Public Shared Function GetRequestItemRemarks(ByVal rStrCompanyCode As String, ByVal rStrRequestSysNo As String, ByVal rStrReviewStatus As String, ByRef rObjMessage As MessageObject) As List(Of RequestItem)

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
            strSQL = strSQL & "From   Request_Item_Remark "
            strSQL = strSQL & "Where  (Company_Code   = @company_code) and "
            strSQL = strSQL & "       (Request_SysNo  = @request_sysno) and "
            strSQL = strSQL & "       (Reviewed_Status  = @Reviewed_Status OR @Reviewed_Status IS NULL) "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rStrCompanyCode
            sqlCmd.Parameters.Add("@request_sysno", SqlDbType.VarChar).Value = rStrRequestSysNo
            sqlCmd.Parameters.Add("@Reviewed_Status", SqlDbType.VarChar).Value = IIf(rStrReviewStatus = "", DBNull.Value, rStrReviewStatus)

            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objRequestItem = New RequestItem()
                objRequestItem.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objRequestItem.Request_SysNo = sqlReader.GetString(sqlReader.GetOrdinal("Request_SysNo"))
                objRequestItem.Provider_Code = sqlReader.GetString(sqlReader.GetOrdinal("Provider_Code"))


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

    'Public Shared Sub InsertUpdateRequestItemRemark(ByVal rObjRequestItem As RequestItem, ByRef rObjMessage As MessageObject, ByVal rObjApproval As Approval)

    '  '-----------------------------------------------------------------------------------------
    '  '---  1. This section inserts request                                   ---
    '  '-----------------------------------------------------------------------------------------

    '  Dim conSQL As SqlConnection
    '  Dim sqlCmd As SqlCommand
    '  Dim strSQL As String = ""

    '  conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    '  conSQL.Open()
    '  Dim trnSQL = conSQL.BeginTransaction()

    '  Try
    '    sqlCmd = New SqlCommand()
    '    sqlCmd.Connection = conSQL
    '    sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
    '    sqlCmd.Transaction = trnSQL


    '    If rObjRequestItem.Action = "INSERT" Then

    '      '------------------------------------------------------------------------------------------------
    '      strSQL = ""
    '      strSQL = strSQL & "Insert Into Request_Item_Remark ( "
    '      strSQL = strSQL & "  Company_Code, "
    '      strSQL = strSQL & "  Request_SysNo, "
    '      strSQL = strSQL & "  Provider_Code, "
    '      strSQL = strSQL & "  Remark, "
    '      strSQL = strSQL & "  Reviewed_Status, "
    '      strSQL = strSQL & "  Reviewed_Comment, "
    '      strSQL = strSQL & "  Reviewed_By, "
    '      strSQL = strSQL & "  Reviewed_Date "
    '      strSQL = strSQL & ") "
    '      strSQL = strSQL & "Values ( "
    '      strSQL = strSQL & "  @company_code, "
    '      strSQL = strSQL & "  @request_sysno, "
    '      strSQL = strSQL & "  @provider_code, "
    '      strSQL = strSQL & "  @remark, "
    '      strSQL = strSQL & "  @Reviewed_Status, "
    '      strSQL = strSQL & "  @Reviewed_Comment, "
    '      strSQL = strSQL & "  @Reviewed_By, "
    '      strSQL = strSQL & "  @Reviewed_Date "
    '      strSQL = strSQL & ") "

    '    Else
    '      strSQL = ""
    '      strSQL = strSQL & "Update Request_Item_Remark  "
    '      strSQL = strSQL & "Set    Remark                    = @remark, "
    '      strSQL = strSQL & "       Reviewed_Status           = @Reviewed_Status,"
    '      strSQL = strSQL & "       Reviewed_Comment          = @Reviewed_Comment, "
    '      strSQL = strSQL & "       Reviewed_By               = @Reviewed_By,"
    '      strSQL = strSQL & "       Reviewed_Date             = @Reviewed_Date "
    '      strSQL = strSQL & "Where  Company_Code              = @company_code and "
    '      strSQL = strSQL & "       Request_SysNo             = @request_sysno and "
    '      strSQL = strSQL & "       Provider_Code             = @provider_code "
    '    End If

    '    sqlCmd.CommandText = strSQL

    '    sqlCmd.Parameters.Clear()
    '    sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rObjRequestItem.Company_Code
    '    sqlCmd.Parameters.Add("@request_sysno", SqlDbType.VarChar).Value = rObjRequestItem.Request_SysNo
    '    sqlCmd.Parameters.Add("@provider_code", SqlDbType.VarChar).Value = rObjRequestItem.Provider_Code

    '    sqlCmd.Parameters.AddWithValue("@remark", IIf(rObjRequestItem.Remark = "", DBNull.Value, rObjRequestItem.Remark))
    '    sqlCmd.Parameters.AddWithValue("@Reviewed_Status", IIf(rObjRequestItem.Provider_Review_Status = "", DBNull.Value, rObjRequestItem.Provider_Review_Status))
    '    sqlCmd.Parameters.AddWithValue("@Reviewed_Comment", IIf(rObjRequestItem.Provider_Comment = "", DBNull.Value, rObjRequestItem.Provider_Comment))
    '    sqlCmd.Parameters.AddWithValue("@Reviewed_By", IIf(rObjRequestItem.Provider_Review_By = "", DBNull.Value, rObjRequestItem.Provider_Review_By))
    '    sqlCmd.Parameters.AddWithValue("@Reviewed_Date", IIf(rObjRequestItem.Provider_Review_Date = "", DBNull.Value, rObjRequestItem.Provider_Review_Date))

    '    sqlCmd.ExecuteNonQuery()

    '    If rObjApproval IsNot Nothing Then
    '      If rObjApproval.Action_Description.Trim <> "" Then

    '        '------------------------------------------------------------------------------------------------
    '        strSQL = ""
    '        strSQL = strSQL & "Insert Into Request_Action ( "
    '        strSQL = strSQL & "  Company_Code, "
    '        strSQL = strSQL & "  Request_ID, "
    '        strSQL = strSQL & "  Action_Date, "
    '        strSQL = strSQL & "  Action_By, "
    '        strSQL = strSQL & "  Description, "
    '        strSQL = strSQL & "  Remarks,"
    '        strSQL = strSQL & "  Previous_Status,"
    '        strSQL = strSQL & "  Next_Status "
    '        strSQL = strSQL & ") "
    '        strSQL = strSQL & "Values ( "
    '        strSQL = strSQL & "  @company_code, "
    '        strSQL = strSQL & "  @request_id, "
    '        strSQL = strSQL & "  @action_date, "
    '        strSQL = strSQL & "  @action_by, "
    '        strSQL = strSQL & "  @description, "
    '        strSQL = strSQL & "  @remarks, "
    '        strSQL = strSQL & "  @previous_status,"
    '        strSQL = strSQL & "  @next_status "
    '        strSQL = strSQL & ") "

    '        sqlCmd.CommandText = strSQL
    '        sqlCmd.Parameters.Clear()

    '        sqlCmd.Parameters.AddWithValue("@company_code", rObjApproval.Company_Code)
    '        sqlCmd.Parameters.AddWithValue("@request_id", rObjApproval.Request_ID)
    '        sqlCmd.Parameters.AddWithValue("@action_date", Format(Date.Now, GeneralManager.GetDateTimeSaveFormatConfig))
    '        sqlCmd.Parameters.AddWithValue("@action_by", rObjApproval.Action_By)
    '        sqlCmd.Parameters.AddWithValue("@description", rObjApproval.Action_Description)
    '        sqlCmd.Parameters.AddWithValue("@previous_status", rObjApproval.Previous_Status)
    '        sqlCmd.Parameters.AddWithValue("@next_status", rObjApproval.Next_Status)
    '        sqlCmd.Parameters.AddWithValue("@remarks", rObjApproval.Action_Remarks)
    '        sqlCmd.ExecuteNonQuery()

    '      End If
    '    End If


    '    trnSQL.Commit()

    '  Catch ex As SqlException
    '    trnSQL.Rollback()
    '    If (ex.Number = 2627 Or ex.Number = 2601) Then
    '      rObjMessage.MsgCode = "DuplicationRecordRequestItemRemark"
    '      rObjMessage.MsgType = "W"
    '    Else
    '      rObjMessage.MsgCode = "DuplicationRecordRequestItemRemark"
    '      rObjMessage.MsgType = "E"
    '    End If
    '    rObjMessage.MsgNumber = ex.Number
    '    Throw
    '  Finally
    '    trnSQL.Dispose()
    '    conSQL.Close()
    '    conSQL.Dispose()
    '  End Try
    '  rObjMessage.ReturnKey = rObjRequestItem.Provider_Code
    'End Sub

    Public Shared Sub InsertUpdateRequestItemRemarks(ByVal rLstRequestItem As List(Of RequestItem), ByRef rObjMessage As MessageObject, ByVal rObjApproval As Approval)

        '-----------------------------------------------------------------------------------------------------------
        '---  1. This section inserts remarks of IT item, Admin item. Also request action if there is an approval---
        '-----------------------------------------------------------------------------------------------------------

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

            For Each objRequestItem In rLstRequestItem

                If objRequestItem.Action = "INSERT" Then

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
                sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = objRequestItem.Company_Code
                sqlCmd.Parameters.Add("@request_sysno", SqlDbType.VarChar).Value = objRequestItem.Request_SysNo
                sqlCmd.Parameters.Add("@provider_code", SqlDbType.VarChar).Value = objRequestItem.Provider_Code
                sqlCmd.Parameters.AddWithValue("@remark", IIf(objRequestItem.Remark = "", DBNull.Value, objRequestItem.Remark))
                sqlCmd.Parameters.AddWithValue("@Reviewed_Status", IIf(objRequestItem.Provider_Review_Status = "", DBNull.Value, objRequestItem.Provider_Review_Status))
                sqlCmd.Parameters.AddWithValue("@Reviewed_Comment", IIf(objRequestItem.Provider_Comment = "", DBNull.Value, objRequestItem.Provider_Comment))
                sqlCmd.Parameters.AddWithValue("@Reviewed_By", IIf(objRequestItem.Provider_Review_By = "", DBNull.Value, objRequestItem.Provider_Review_By))
                sqlCmd.Parameters.AddWithValue("@Reviewed_Date", IIf(objRequestItem.Provider_Review_Date = "", DBNull.Value, objRequestItem.Provider_Review_Date))

                sqlCmd.ExecuteNonQuery()
            Next

            If rObjApproval IsNot Nothing Then
                If rObjApproval.Action_Description.Trim <> "" Then

                    '------------------------------------------------------------------------------------------------
                    strSQL = ""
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
                    sqlCmd.ExecuteNonQuery()

                End If
            End If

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


    Public Shared Sub UpdateRequestItemRemarksStatusByRequestSysNo(ByVal rStrCompanyCode As String, ByVal rStrRequestSysNo As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject)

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

            strSQL = ""
            strSQL = strSQL & "Update Request_Item_Remark "
            strSQL = strSQL & "Set    Reviewed_status     = @status, "
            strSQL = strSQL & "       Reviewed_comment    = @comment, "
            strSQL = strSQL & "       Reviewed_by         = @by, "
            strSQL = strSQL & "       Reviewed_date       = @date "
            strSQL = strSQL & "Where  Company_Code      =  @company_code and "
            'strSQL = strSQL & "       Reviewed_by       <> @system  and "
            strSQL = strSQL & "       Request_SysNo     =  @request_sysno "
            '------------------------------------------------------------------------------------------------
            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@request_sysno", rStrRequestSysNo)
            sqlCmd.Parameters.AddWithValue("@status", rStrStatus)
            sqlCmd.Parameters.AddWithValue("@comment", DBNull.Value)
            sqlCmd.Parameters.AddWithValue("@by", DBNull.Value)
            sqlCmd.Parameters.AddWithValue("@date", DBNull.Value)
            sqlCmd.Parameters.AddWithValue("@system", GeneralManager.GetSystemDesc)
            sqlCmd.ExecuteNonQuery()

            trnSQL.Commit()
        Catch ex As SqlException
            trnSQL.Rollback()
            rObjMessage.MsgCode = "UpdateRequestItemRemarksStatus"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            trnSQL.Dispose()
            conSQL.Close()
            conSQL.Dispose()
        End Try

    End Sub

    Public Shared Sub UpdateRequestItemRemarksStatus(ByVal rStrCompanyCode As String, ByVal rStrRequestSysNo As String, ByVal rStrProviderCode As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject)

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

            strSQL = ""
            strSQL = strSQL & "Update Request_Item_Remark "
            strSQL = strSQL & "Set    Reviewed_status     = @status, "
            strSQL = strSQL & "       Reviewed_comment    = @comment, "
            strSQL = strSQL & "       Reviewed_by         = @by, "
            strSQL = strSQL & "       Reviewed_date       = @date "
            strSQL = strSQL & "Where  Company_Code      =  @company_code and "
            strSQL = strSQL & "       Provider_Code     = @Provider_Code  and "
            strSQL = strSQL & "       Request_SysNo     =  @request_sysno "
            '------------------------------------------------------------------------------------------------
            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@request_sysno", rStrRequestSysNo)
            sqlCmd.Parameters.AddWithValue("@Provider_Code", rStrProviderCode)
            sqlCmd.Parameters.AddWithValue("@status", rStrStatus)
            sqlCmd.Parameters.AddWithValue("@comment", DBNull.Value)
            sqlCmd.Parameters.AddWithValue("@by", DBNull.Value)
            sqlCmd.Parameters.AddWithValue("@date", DBNull.Value)
            'sqlCmd.Parameters.AddWithValue("@system", GeneralManager.GetSystemDesc)
            sqlCmd.ExecuteNonQuery()

            trnSQL.Commit()
        Catch ex As SqlException
            trnSQL.Rollback()
            rObjMessage.MsgCode = "UpdateRequestItemRemarksStatus"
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

#Region "Public Functions (Request Item Bank Token)"

    Public Shared Function GetBankTokenGroupList(ByVal rStrCompanyCode As String, ByVal rStrBankCode As String,
                                                 ByVal rStrCompanyName As String, ByVal rStrSort As String,
                                                 ByRef rObjMessage As MessageObject) As List(Of RequestItem)

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds master list information.                                   ---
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


            strSQL = strSQL & " select  a.Company_Code, c.Code as Bank_Code, c.Description as Bank_Name, c.Location as Bank_Location, "
            strSQL = strSQL & "         a.Code as CompanyGroup_Code, a.Description as CompanyGroup_Name, d.Code as Company_Code, d.Description as Company_Name "
            strSQL = strSQL & " from Master_BankTokenEntityGroup a "
            strSQL = strSQL & "   INNER JOIN Master_BankTokenEntityDetail b on b.Company_Code = a.Company_Code and b.EntityGroup_Code = a.Code "
            strSQL = strSQL & "   INNER JOIN Master_BankTokenBank c on c.Company_Code = a.Company_Code and c.Code = a.Bank_Code "
            strSQL = strSQL & "   INNER JOIN Master_BankTokenEntity d on d.Company_Code = b.Company_Code and d.Code = b.Entity_Code "
            strSQL = strSQL & " WHERE a.Company_Code = @company_code and "
            strSQL = strSQL & "       (c.Code like @bank_code or @bank_code is null) and "
            strSQL = strSQL & "       (d.Description like @company_name or @company_name is null)  "
            strSQL = strSQL & " Order By " & GetBankTokenGroupListSortBy(rStrSort)

            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rStrCompanyCode
            sqlCmd.Parameters.AddWithValue("@bank_code", IIf(rStrBankCode = "", DBNull.Value, "%" & rStrBankCode & "%"))
            sqlCmd.Parameters.AddWithValue("@company_name", IIf(rStrCompanyName = "", DBNull.Value, "%" & rStrCompanyName & "%"))

            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()

                objRequestItem = New RequestItem()
                objRequestItem.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Bank_Code")).Equals(DBNull.Value)) Then
                    objRequestItem.BankToken_Bank_Code = sqlReader.GetString(sqlReader.GetOrdinal("Bank_Code"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Bank_Name")).Equals(DBNull.Value)) Then
                    objRequestItem.BankToken_Bank_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Bank_Name"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Bank_Location")).Equals(DBNull.Value)) Then
                    objRequestItem.BankToken_BankLocation_Code = sqlReader.GetString(sqlReader.GetOrdinal("Bank_Location"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("CompanyGroup_Code")).Equals(DBNull.Value)) Then
                    objRequestItem.BankToken_CompanyGroup_Code = sqlReader.GetString(sqlReader.GetOrdinal("CompanyGroup_Code"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("CompanyGroup_Name")).Equals(DBNull.Value)) Then
                    objRequestItem.BankToken_CompanyGroup_Desc = sqlReader.GetString(sqlReader.GetOrdinal("CompanyGroup_Name"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Company_Code")).Equals(DBNull.Value)) Then
                    objRequestItem.BankToken_Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Company_Name")).Equals(DBNull.Value)) Then
                    objRequestItem.BankToken_Company_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Company_Name"))
                End If

                lstRequestItems.Add(objRequestItem)
            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GetBankTokenRequestList"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return lstRequestItems

    End Function

    Public Shared Function GetBankTokenBankList(ByVal rStrCompanyCode As String, ByVal rStrOrgStructCode As String, ByRef rObjMessage As MessageObject) As DataSet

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
            strSQL = strSQL & "Select Code, Description  "
            strSQL = strSQL & "From   Master_BankTokenBank "
            strSQL = strSQL & "Where  Company_Code = @company_code "
            strSQL = strSQL & "and    Status       = @active_status "
            strSQL = strSQL & " and Code in "
            strSQL = strSQL & "(  select	Distinct Bank_Code from Master_BankTokenEntityGroupDetail "
            strSQL = strSQL & "   where OrgStruct_Code = @orgstruct_code or @orgstruct_code is null) "
            strSQL = strSQL & "Order  By Sequence "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rStrCompanyCode
            sqlCmd.Parameters.Add("@active_status", SqlDbType.VarChar).Value = GeneralManager.GetStatusActive
            sqlCmd.Parameters.Add("@orgstruct_code", SqlDbType.VarChar).Value = IIf(rStrOrgStructCode = "", DBNull.Value, rStrOrgStructCode)

            sqlAdapter = New SqlDataAdapter(sqlCmd)
            sqlAdapter.Fill(dtsThis)

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingBankTokenBankList"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return dtsThis

    End Function

    Public Shared Function GetBankTokenCompanyList(ByVal rStrCompanyCode As String, ByVal rStrRequestSysNo As String, ByVal rStrBankTokenBankCode As String,
                                                   ByVal rStrBankTokenCompanyGroup As String, ByRef rObjMessage As MessageObject) As DataSet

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

            'strSQL = strSQL & "Select b.EntityGroup_Code, b.Entity_Code, a.Description, c.AccessRight_Code, case when c.AccessRight_Code IS null then 0 else 1 end as Assigned, c.Remark, "
            'strSQL = strSQL & "       case when c.AccessRight_Code IS null then @banktoken_status_add else @banktoken_status_nochange end as Status_Code "
            'strSQL = strSQL & "FROM Master_BankTokenEntity a "
            'strSQL = strSQL & "INNER JOIN Master_BankTokenEntityDetail b ON a.Company_Code = b.Company_Code and a.Code = b.Entity_Code "
            'strSQL = strSQL & "LEFT JOIN Request_Item_BankToken c on b.Company_Code = c.Company_Code and c.EntityGroup_Code = b.EntityGroup_Code and c.Entity_Code = b.Entity_Code "
            'strSQL = strSQL & "WHERE	a.Company_Code = @company_code and "
            'strSQL = strSQL & "       (c.Request_SysNo = @request_sysno or @request_sysno is null) and "
            'strSQL = strSQL & "       (b.EntityGroup_Code = @entitygroup_code)  "

            strSQL = strSQL & "Select b.EntityGroup_Code, b.Entity_Code, a.Description, '' as AccessRight_Code, 0 as Assigned, '' as Remark, "
            strSQL = strSQL & "       'A' as Status_Code, '' as BankToken_SysNo "
            strSQL = strSQL & "FROM Master_BankTokenEntity a "
            strSQL = strSQL & "INNER JOIN Master_BankTokenEntityDetail b ON a.Company_Code = b.Company_Code and a.Code = b.Entity_Code "
            'strSQL = strSQL & "LEFT JOIN Request_Item_BankToken c on b.Company_Code = c.Company_Code and c.EntityGroup_Code = b.EntityGroup_Code and c.Entity_Code = b.Entity_Code "
            strSQL = strSQL & "WHERE	a.Company_Code = @company_code  "
            strSQL = strSQL & "and    a.Status       = @active_status "
            'strSQL = strSQL & "       (c.Request_SysNo = @request_sysno or @request_sysno is null) and "
            strSQL = strSQL & "and  (b.EntityGroup_Code = @entitygroup_code)  "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rStrCompanyCode
            sqlCmd.Parameters.Add("@active_status", SqlDbType.VarChar).Value = GeneralManager.GetStatusActive
            sqlCmd.Parameters.Add("@request_sysno", SqlDbType.VarChar).Value = IIf(rStrRequestSysNo = "", DBNull.Value, rStrRequestSysNo)
            sqlCmd.Parameters.Add("@entitygroup_code", SqlDbType.VarChar).Value = rStrBankTokenCompanyGroup
            sqlCmd.Parameters.Add("@banktoken_status_add", SqlDbType.VarChar).Value = GeneralManager.GetRequestItemBankTokenStatusAdd
            sqlCmd.Parameters.Add("@banktoken_status_nochange", SqlDbType.VarChar).Value = GeneralManager.GetRequestItemBankTokenStatusNoChange

            sqlAdapter = New SqlDataAdapter(sqlCmd)
            sqlAdapter.Fill(dtsThis)

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingBankTokenCompanyList"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return dtsThis

    End Function

    Public Shared Function GetBankTokenRequestList(ByVal rStrCompanyCode As String, ByVal rStrRequestSysNo As String, ByVal rStrBankTokenSysNo As String, ByRef rObjMessage As MessageObject) As List(Of RequestItem)

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds master list information.                                   ---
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
            strSQL = strSQL & "   select a.Company_Code, a.Request_SysNo, a.EntityGroup_Code, b.Description as EntityGroup_Desc, a.GroupDetail_SysNo, "
            strSQL = strSQL & "   c.OrgStruct_Code Entity_Code, h.OrgStruct_Description as Entity_Desc,  "
            strSQL = strSQL & "   a.AccessRight_Code, d.Description as AccessRight_Desc, "
            strSQL = strSQL & "   c.Bank_Code, e.Description as Bank_Desc,  c.Location_Code as Bank_Location, i.Description as Bank_Location_Desc,"
            strSQL = strSQL & "   a.Status, f.Description as Status_Desc, "
            strSQL = strSQL & "   a.Sequence,  a.Item_SysNo, a.Item_Code, "
            strSQL = strSQL & "   a.Action_Code, j.Description as Action_Desc, "
            strSQL = strSQL & "   a.Type, "
            strSQL = strSQL & "   case when a.Item_Code = @item_banktoken_physical and a.Item_SysNo <> '' then 1 when g.Action_Code is not null then 1 else 0 end Issued "
            strSQL = strSQL & "   from Request_Item_BankToken a "
            strSQL = strSQL & "     LEFT JOIN Master_BankTokenEntityGroup b on a.Company_Code = b.Company_Code and a.EntityGroup_Code = b.Code"
            strSQL = strSQL & "     LEFT JOIN Master_BankTokenEntityGroupDetail c on a.Company_Code = c.Company_Code and a.GroupDetail_SysNo = c.GroupDetail_SysNo and a.EntityGroup_Code = c.EntityGroup_Code "
            strSQL = strSQL & "     LEFT JOIN SYS_BankTokenAccessRight d on a.Company_Code = d.Company_Code and a.AccessRight_Code = d.Code  and d.Culture_Code = @culture_code"
            strSQL = strSQL & "     LEFT JOIN Master_BankTokenBank e on b.Company_Code = e.Company_Code and c.Bank_Code = e.Code "
            strSQL = strSQL & "     LEFT JOIN SYS_RequestItemDetailStatus f on a.Company_Code = f.Company_Code and a.Status = f.Code and f.Culture_Code = @culture_code "
            strSQL = strSQL & "     LEFT JOIN Request_Item_Detail_History g on g.Company_Code = a.Company_Code and g.Request_SysNo = a.Request_SysNo and g.Item_Code = a.Item_Code and g.Action_Code = @fulfilled_status and g.EntityGroup_Code = a.EntityGroup_Code "
            strSQL = strSQL & "     LEFT JOIN OrgStruct_Head h on h.Company_Code = c.Company_Code and h.OrgStruct_Code = c.OrgStruct_Code "
            strSQL = strSQL & "     LEFT JOIN Master_BankTokenBankLocation i on i.Company_Code = c.Company_Code and i.Code = c.Location_Code "
            strSQL = strSQL & "     LEFT JOIN SYS_RequestItemBankTokenStatus j on a.Company_Code = j.Company_Code and a.Action_Code = j.Code and j.Culture_Code = @culture_code "
            strSQL = strSQL & "   WHERE a.Company_Code = @company_code and"
            strSQL = strSQL & "         a.Request_SysNo = @request_sysno and "
            strSQL = strSQL & "         (a.Item_SysNo = @item_sysno or @item_sysno is null ) "
            strSQL = strSQL & "   Order By b.Description, e.Description, i.Description , h.OrgStruct_Description"

            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rStrCompanyCode
            sqlCmd.Parameters.Add("@request_sysno", SqlDbType.VarChar).Value = rStrRequestSysNo
            sqlCmd.Parameters.Add("@fulfilled_status", SqlDbType.VarChar).Value = GeneralManager.GetRequestItemDetailStatusFulfilled
            sqlCmd.Parameters.Add("@item_banktoken_physical", SqlDbType.VarChar).Value = GeneralManager.GetItemBankTokenPhysical
            sqlCmd.Parameters.Add("@item_sysno", SqlDbType.VarChar).Value = IIf(rStrBankTokenSysNo = "", DBNull.Value, rStrBankTokenSysNo)
            sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)

            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()

                objRequestItem = New RequestItem()
                objRequestItem.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Request_SysNo")).Equals(DBNull.Value)) Then
                    objRequestItem.Request_SysNo = sqlReader.GetString(sqlReader.GetOrdinal("Request_SysNo"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("EntityGroup_Code")).Equals(DBNull.Value)) Then
                    objRequestItem.BankToken_CompanyGroup_Code = sqlReader.GetString(sqlReader.GetOrdinal("EntityGroup_Code"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("EntityGroup_Desc")).Equals(DBNull.Value)) Then
                    objRequestItem.BankToken_CompanyGroup_Desc = sqlReader.GetString(sqlReader.GetOrdinal("EntityGroup_Desc"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("GroupDetail_SysNo")).Equals(DBNull.Value)) Then
                    objRequestItem.BankToken_GroupDetail_SysNo = sqlReader.GetString(sqlReader.GetOrdinal("GroupDetail_SysNo"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Entity_Code")).Equals(DBNull.Value)) Then
                    objRequestItem.BankToken_Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Entity_Code"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Entity_Desc")).Equals(DBNull.Value)) Then
                    objRequestItem.BankToken_Company_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Entity_Desc"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("AccessRight_Code")).Equals(DBNull.Value)) Then
                    objRequestItem.BankToken_AccessRight_Code = sqlReader.GetString(sqlReader.GetOrdinal("AccessRight_Code"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("AccessRight_Desc")).Equals(DBNull.Value)) Then
                    objRequestItem.BankToken_AccessRight_Desc = sqlReader.GetString(sqlReader.GetOrdinal("AccessRight_Desc"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Bank_Code")).Equals(DBNull.Value)) Then
                    objRequestItem.BankToken_Bank_Code = sqlReader.GetString(sqlReader.GetOrdinal("Bank_Code"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Bank_Desc")).Equals(DBNull.Value)) Then
                    objRequestItem.BankToken_Bank_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Bank_Desc"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Bank_Location")).Equals(DBNull.Value)) Then
                    objRequestItem.BankToken_BankLocation_Code = sqlReader.GetString(sqlReader.GetOrdinal("Bank_Location"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Bank_Location_Desc")).Equals(DBNull.Value)) Then
                    objRequestItem.BankToken_BankLocation_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Bank_Location_Desc"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Status")).Equals(DBNull.Value)) Then
                    objRequestItem.BankToken_Status_Code = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Status_Desc")).Equals(DBNull.Value)) Then
                    objRequestItem.BankToken_Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Status_Desc"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Action_Code")).Equals(DBNull.Value)) Then
                    objRequestItem.BankToken_Action_Code = sqlReader.GetString(sqlReader.GetOrdinal("Action_Code"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Action_Desc")).Equals(DBNull.Value)) Then
                    objRequestItem.BankToken_Action_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Action_Desc"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Sequence")).Equals(DBNull.Value)) Then
                    objRequestItem.BankToken_Sequence = sqlReader.GetInt32(sqlReader.GetOrdinal("Sequence"))
                End If

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Item_SysNo")).Equals(DBNull.Value)) Then
                    objRequestItem.BankToken_SysNo = sqlReader.GetString(sqlReader.GetOrdinal("Item_SysNo"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Issued")).Equals(DBNull.Value)) Then
                    objRequestItem.Status = sqlReader.GetInt32(sqlReader.GetOrdinal("Issued"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Type")).Equals(DBNull.Value)) Then
                    objRequestItem.BankToken_Request_Type = sqlReader.GetString(sqlReader.GetOrdinal("Type"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Item_Code")).Equals(DBNull.Value)) Then
                    If sqlReader.GetString(sqlReader.GetOrdinal("Item_Code")) = GeneralManager.GetItemBankTokenPhysical Then
                        objRequestItem.BankToken_NewToken = GeneralManager.GetYesCode
                    ElseIf sqlReader.GetString(sqlReader.GetOrdinal("Item_Code")) = GeneralManager.GetItemBankTokenNonPhysical Then
                        objRequestItem.BankToken_NewToken = GeneralManager.GetRequestItemBankTokenStatusUpdate
                    Else
                        objRequestItem.BankToken_NewToken = GeneralManager.GetNoCode

                    End If
                End If
                objRequestItem.Action = "INSERT"
                lstRequestItems.Add(objRequestItem)
            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GetBankTokenRequestList"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return lstRequestItems

    End Function

    Public Shared Function GetBankTokenGroupRequestList(ByVal rStrCompanyCode As String, ByVal rStrRequestSysNo As String, ByRef rObjMessage As MessageObject) As List(Of RequestItem)

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds list of bank token group request.                                   ---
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
            strSQL = strSQL & " select DISTINCT a.Company_Code, a.Request_SysNo, a.EntityGroup_Code, b.Description as EntityGroup_Desc,"
            strSQL = strSQL & " b.Bank_Code, e.Description as Bank_Desc, e.Location as Bank_Location, a.Item_SysNo "
            strSQL = strSQL & " from Request_Item_BankToken a"
            strSQL = strSQL & "   LEFT JOIN Master_BankTokenEntityGroup b on a.Company_Code = b.Company_Code and a.EntityGroup_Code = b.Code"
            strSQL = strSQL & "   LEFT JOIN Master_BankTokenBank e on b.Company_Code = e.Company_Code and b.Bank_Code = e.Code "
            strSQL = strSQL & " WHERE a.Company_Code = @company_code and"
            strSQL = strSQL & "       a.Request_SysNo = @request_sysno "
            strSQL = strSQL & " Order By e.Description, e.Location , b.Description "

            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rStrCompanyCode
            sqlCmd.Parameters.Add("@request_sysno", SqlDbType.VarChar).Value = rStrRequestSysNo

            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()

                objRequestItem = New RequestItem()
                objRequestItem.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Request_SysNo")).Equals(DBNull.Value)) Then
                    objRequestItem.Request_SysNo = sqlReader.GetString(sqlReader.GetOrdinal("Request_SysNo"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("EntityGroup_Code")).Equals(DBNull.Value)) Then
                    objRequestItem.BankToken_CompanyGroup_Code = sqlReader.GetString(sqlReader.GetOrdinal("EntityGroup_Code"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("EntityGroup_Desc")).Equals(DBNull.Value)) Then
                    objRequestItem.BankToken_CompanyGroup_Desc = sqlReader.GetString(sqlReader.GetOrdinal("EntityGroup_Desc"))
                End If

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Bank_Code")).Equals(DBNull.Value)) Then
                    objRequestItem.BankToken_Bank_Code = sqlReader.GetString(sqlReader.GetOrdinal("Bank_Code"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Bank_Desc")).Equals(DBNull.Value)) Then
                    objRequestItem.BankToken_Bank_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Bank_Desc"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Bank_Location")).Equals(DBNull.Value)) Then
                    objRequestItem.BankToken_BankLocation_Code = sqlReader.GetString(sqlReader.GetOrdinal("Bank_Location"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Item_SysNo")).Equals(DBNull.Value)) Then
                    objRequestItem.BankToken_SysNo = sqlReader.GetString(sqlReader.GetOrdinal("Item_SysNo"))
                End If

                objRequestItem.Action = "INSERT"
                lstRequestItems.Add(objRequestItem)
            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GetBankTokenRequestList"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return lstRequestItems

    End Function

    Public Shared Function GetHistoryBankTokenRequestList(ByVal rStrCompanyCode As String, ByVal rStrRequestSysNo As String, ByRef rObjMessage As MessageObject) As List(Of RequestItem)

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds master list information.                                   ---
        '-----------------------------------------------------------------------------------------

        Dim lstRequestItems As List(Of RequestItem) = New List(Of RequestItem)
        Dim objRequestItem As RequestItem = Nothing
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim strSQL As String = ""

        Dim objMaster As Master
        objMaster = MasterManager.GetMaster(GeneralManager.GetRequestItemBankTokenStatusNoChange, "SYSREQUESTITEMBANKTOKENSTATUS", rObjMessage)


        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            'strSQL = ""
            'strSQL = strSQL & " select a.Company_Code, a.Request_SysNo, a.EntityGroup_Code, b.Description as EntityGroup_Desc,"
            'strSQL = strSQL & " a.Entity_Code, c.Description as Entity_Desc,  "
            'strSQL = strSQL & " a.AccessRight_Code, d.Description as AccessRight_Desc,"
            'strSQL = strSQL & " b.Bank_Code, e.Description as Bank_Desc, e.Location as Bank_Location,"
            'strSQL = strSQL & " a.Status, f.Description as Status_Desc,"
            'strSQL = strSQL & " a.Sequence, a.Remark, a.Item_SysNo, a.Item_Code, "
            'strSQL = strSQL & " case when a.Item_Code = @item_banktoken_physical and a.Item_SysNo <> '' then 1 when g.Action_Code is not null then 1 else 0 end Issued "
            'strSQL = strSQL & " from Request_Item_BankToken a "
            'strSQL = strSQL & "   LEFT JOIN Master_BankTokenEntityGroup b on a.Company_Code = b.Company_Code and a.EntityGroup_Code = b.Code"
            'strSQL = strSQL & "   LEFT JOIN Master_BankTokenEntity c on a.Company_Code = c.Company_Code and a.Entity_Code = c.Code "
            'strSQL = strSQL & "   LEFT JOIN Master_BankTokenAccessRight d on a.Company_Code = d.Company_Code and a.AccessRight_Code = d.Code "
            'strSQL = strSQL & "   LEFT JOIN Master_BankTokenBank e on b.Company_Code = e.Company_Code and b.Bank_Code = e.Code "
            'strSQL = strSQL & "   LEFT JOIN SYS_RequestItemBankTokenStatus f on a.Company_Code = f.Company_Code and a.Status = f.Code and f.Culture_Code = @culture_code "
            'strSQL = strSQL & "   LEFT JOIN Request_Item_Detail_History g on g.Company_Code = a.Company_Code and g.Request_SysNo = a.Request_SysNo and g.Item_Code = a.Item_Code and g.Action_Code = @fulfilled_status "
            'strSQL = strSQL & "   LEFT JOIN Item_BankToken_Head h on h.Company_Code = a.Company_Code and h.BankToken_SysNo = a.Item_SysNo "
            'strSQL = strSQL & " WHERE a.Company_Code = @company_code and "

            'strSQL = strSQL & "       a.Request_SysNo = @request_sysno and "
            'strSQL = strSQL & "       (h.Status is null or h.Status not in(@banktoken_status_damage,@banktoken_status_lost,@banktoken_status_return,@banktoken_status_available)) "
            'strSQL = strSQL & " Order By e.Description, e.Location , b.Description, c.Description "

            strSQL = <string>
          select a.Company_Code, b.Request_SysNo, a.Emp_ID, a.Emp_Name, f.AccessRight_Code, h.Description as AccessRight_Desc,
		            g.Bank_Code, i.Description as Bank_Desc, g.Location_Code, j.Description as Location_Desc, 
		            g.OrgStruct_Code, k.OrgStruct_Description as OrgStruct_Desc,
                 d.Item_SysNo as BankToken_SysNo, f.GroupDetail_SysNo,
                g.EntityGroup_Code, m.Description as EntityGroup_Desc
            from Employee_Head a
	            JOIN Request_Item_Head b on b.Company_Code = a.Company_Code and b.Emp_ID = a.Emp_ID and b.Status = @status_active
	            JOIN Handover_Item_Head c on c.Company_Code = b.Company_Code and c.Request_SysNo = b.Request_SysNo and c.Status = @status_active
	            JOIN Handover_Item_Detail d on d.Company_Code = c.Company_Code and d.Handover_SysNo = c.Handover_SysNo
	            JOIN Item_BankToken_Head e on e.Company_Code = d.Company_Code and e.BankToken_SysNo = d.Item_SysNo
	            JOIN Item_BankToken_Detail f on f.Company_Code = e.Company_Code and f.BankToken_SysNo = e.BankToken_SysNo
	            JOIN Master_BankTokenEntityGroupDetail g on g.Company_Code = f.Company_Code and g.EntityGroup_Code = g.EntityGroup_Code and g.GroupDetail_SysNo = g.GroupDetail_SysNo 
	            JOIN SYS_BankTokenAccessRight h on h.Company_Code = g.Company_Code and h.Code = f.AccessRight_Code and h.Culture_Code = @culture_code 
			        JOIN Master_BankTokenBank i on i.Company_Code = g.Company_Code and i.Code = g.Bank_Code 
			        JOIN Master_BankTokenBankLocation j on j.Company_Code = g.Company_Code and j.Code = g.Location_Code
			        JOIN OrgStruct_Head k on k.Company_Code = g.Company_Code and k.OrgStruct_Code = g.OrgStruct_Code 
              JOIN Master_BankTokenEntityGroup m on m.Company_Code = g.Company_Code and m.Code = g.EntityGroup_Code             
	          WHERE a.Company_Code = @company_code
	          AND d.HandoverItemDetail_Status = @handoveritemstatus_issued
	          AND b.Request_SysNo = @request_sysno
        ORDER BY i.Description, j.Description, k.OrgStruct_Description, h.Description
    </string>.Value


            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rStrCompanyCode
            sqlCmd.Parameters.Add("@request_sysno", SqlDbType.VarChar).Value = rStrRequestSysNo

            sqlCmd.Parameters.AddWithValue("@status_active", GeneralManager.GetStatusActive)
            sqlCmd.Parameters.AddWithValue("@handoveritemstatus_issued", GeneralManager.GetHandoverItemDetailStatusIssued)
            sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)


            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()

                objRequestItem = New RequestItem()
                objRequestItem.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Request_SysNo")).Equals(DBNull.Value)) Then
                    objRequestItem.Request_SysNo = sqlReader.GetString(sqlReader.GetOrdinal("Request_SysNo"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("EntityGroup_Code")).Equals(DBNull.Value)) Then
                    objRequestItem.BankToken_CompanyGroup_Code = sqlReader.GetString(sqlReader.GetOrdinal("EntityGroup_Code"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("EntityGroup_Desc")).Equals(DBNull.Value)) Then
                    objRequestItem.BankToken_CompanyGroup_Desc = sqlReader.GetString(sqlReader.GetOrdinal("EntityGroup_Desc"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("OrgStruct_Code")).Equals(DBNull.Value)) Then
                    objRequestItem.BankToken_Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("OrgStruct_Code"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("OrgStruct_Desc")).Equals(DBNull.Value)) Then
                    objRequestItem.BankToken_Company_Desc = sqlReader.GetString(sqlReader.GetOrdinal("OrgStruct_Desc"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("AccessRight_Code")).Equals(DBNull.Value)) Then
                    objRequestItem.BankToken_AccessRight_Code = sqlReader.GetString(sqlReader.GetOrdinal("AccessRight_Code"))
                    objRequestItem.BankToken_AccessRight_Code_Original = sqlReader.GetString(sqlReader.GetOrdinal("AccessRight_Code"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("AccessRight_Desc")).Equals(DBNull.Value)) Then
                    objRequestItem.BankToken_AccessRight_Desc = sqlReader.GetString(sqlReader.GetOrdinal("AccessRight_Desc"))
                    objRequestItem.BankToken_AccessRight_Desc_Original = sqlReader.GetString(sqlReader.GetOrdinal("AccessRight_Desc"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Bank_Code")).Equals(DBNull.Value)) Then
                    objRequestItem.BankToken_Bank_Code = sqlReader.GetString(sqlReader.GetOrdinal("Bank_Code"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Bank_Desc")).Equals(DBNull.Value)) Then
                    objRequestItem.BankToken_Bank_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Bank_Desc"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Location_Code")).Equals(DBNull.Value)) Then
                    objRequestItem.BankToken_BankLocation_Code = sqlReader.GetString(sqlReader.GetOrdinal("Location_Code"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Location_Desc")).Equals(DBNull.Value)) Then
                    objRequestItem.BankToken_BankLocation_Code = sqlReader.GetString(sqlReader.GetOrdinal("Location_Desc"))
                End If

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("BankToken_SysNo")).Equals(DBNull.Value)) Then
                    objRequestItem.BankToken_SysNo = sqlReader.GetString(sqlReader.GetOrdinal("BankToken_SysNo"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("GroupDetail_SysNo")).Equals(DBNull.Value)) Then
                    objRequestItem.BankToken_GroupDetail_SysNo = sqlReader.GetString(sqlReader.GetOrdinal("GroupDetail_SysNo"))
                End If

                objRequestItem.BankToken_NewToken = GeneralManager.GetNoCode

                lstRequestItems.Add(objRequestItem)
            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GetBankTokenRequestList"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return lstRequestItems

    End Function



    Public Shared Function GetPreviousBankTokenRequestList(ByVal rStrCompanyCode As String, ByVal rStrRequestSysNo As String, ByRef rObjMessage As MessageObject) As List(Of RequestItem)

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds master list information.                                   ---
        '-----------------------------------------------------------------------------------------

        Dim lstRequestItems As List(Of RequestItem) = New List(Of RequestItem)
        Dim objRequestItem As RequestItem = Nothing
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim strSQL As String = ""

        Dim objMaster As Master
        objMaster = MasterManager.GetMaster(GeneralManager.GetRequestItemBankTokenStatusNoChange, "SYSREQUESTITEMBANKTOKENSTATUS", rObjMessage)


        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & " select a.Company_Code, a.Request_SysNo, a.EntityGroup_Code, b.Description as EntityGroup_Desc,"
            strSQL = strSQL & " a.Entity_Code, c.Description as Entity_Desc,  "
            strSQL = strSQL & " a.AccessRight_Code, d.Description as AccessRight_Desc,"
            strSQL = strSQL & " b.Bank_Code, e.Description as Bank_Desc, e.Location as Bank_Location,"
            strSQL = strSQL & " a.Status, f.Description as Status_Desc,"
            strSQL = strSQL & " a.Action_Code, i.Description as Action_Desc, "
            strSQL = strSQL & " a.Sequence, a.Remark, a.Item_SysNo, "
            strSQL = strSQL & " case when a.Item_Code = @item_banktoken_physical and a.Item_SysNo <> '' then 1 when g.Action_Code is not null then 1 else 0 end Issued "
            strSQL = strSQL & " from Request_Item_BankToken a"
            strSQL = strSQL & "   LEFT JOIN Master_BankTokenEntityGroup b on a.Company_Code = b.Company_Code and a.EntityGroup_Code = b.Code"
            strSQL = strSQL & "   LEFT JOIN Master_BankTokenEntity c on a.Company_Code = c.Company_Code and a.Entity_Code = c.Code "
            strSQL = strSQL & "   LEFT JOIN Master_BankTokenAccessRight d on a.Company_Code = d.Company_Code and a.AccessRight_Code = d.Code "
            strSQL = strSQL & "   LEFT JOIN Master_BankTokenBank e on b.Company_Code = e.Company_Code and b.Bank_Code = e.Code "
            strSQL = strSQL & "   LEFT JOIN SYS_RequestItemDetailStatus f on a.Company_Code = f.Company_Code and a.Status = f.Code and f.Culture_Code = @culture_code "
            strSQL = strSQL & "   LEFT JOIN Request_Item_Detail_History g on g.Company_Code = a.Company_Code and g.Request_SysNo = a.Request_SysNo and g.Item_Code = a.Item_Code and g.Action_Code = @fulfilled_status "
            strSQL = strSQL & "   LEFT JOIN Item_BankToken_Head h on h.Company_Code = a.Company_Code and h.BankToken_SysNo = a.Item_SysNo "
            strSQL = strSQL & "   LEFT JOIN SYS_RequestItemBankTokenStatus i on a.Company_Code = i.Company_Code and a.Status = i.Code and i.Culture_Code = @culture_code "
            strSQL = strSQL & " WHERE a.Company_Code = @company_code and "
            strSQL = strSQL & "       a.Status <> @revoke_status and "
            strSQL = strSQL & "       a.Request_SysNo = @request_sysno and "
            strSQL = strSQL & "       (h.Status is null or h.Status not in(@banktoken_status_damage,@banktoken_status_lost,@banktoken_status_return,@banktoken_status_available)) "
            strSQL = strSQL & " Order By e.Description, e.Location , b.Description, c.Description "

            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rStrCompanyCode
            sqlCmd.Parameters.Add("@request_sysno", SqlDbType.VarChar).Value = rStrRequestSysNo
            sqlCmd.Parameters.Add("@fulfilled_status", SqlDbType.VarChar).Value = GeneralManager.GetRequestItemDetailStatusFulfilled
            sqlCmd.Parameters.Add("@item_banktoken_physical", SqlDbType.VarChar).Value = GeneralManager.GetItemBankTokenPhysical

            sqlCmd.Parameters.Add("@banktoken_status_damage", SqlDbType.VarChar).Value = GeneralManager.GetHandoverItemDetailStatusDamaged
            sqlCmd.Parameters.Add("@banktoken_status_lost", SqlDbType.VarChar).Value = GeneralManager.GetHandoverItemDetailStatusLost
            sqlCmd.Parameters.Add("@banktoken_status_return", SqlDbType.VarChar).Value = GeneralManager.GetHandoverItemDetailStatusReturned
            sqlCmd.Parameters.Add("@banktoken_status_available", SqlDbType.VarChar).Value = GeneralManager.GetItemBankTokenStatusAvailable


            sqlCmd.Parameters.AddWithValue("@revoke_status", GeneralManager.GetRequestItemBankTokenStatusRevoke)
            sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()

                objRequestItem = New RequestItem()
                objRequestItem.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Request_SysNo")).Equals(DBNull.Value)) Then
                    objRequestItem.Request_SysNo = sqlReader.GetString(sqlReader.GetOrdinal("Request_SysNo"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("EntityGroup_Code")).Equals(DBNull.Value)) Then
                    objRequestItem.BankToken_CompanyGroup_Code = sqlReader.GetString(sqlReader.GetOrdinal("EntityGroup_Code"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("EntityGroup_Desc")).Equals(DBNull.Value)) Then
                    objRequestItem.BankToken_CompanyGroup_Desc = sqlReader.GetString(sqlReader.GetOrdinal("EntityGroup_Desc"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Entity_Code")).Equals(DBNull.Value)) Then
                    objRequestItem.BankToken_Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Entity_Code"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Entity_Desc")).Equals(DBNull.Value)) Then
                    objRequestItem.BankToken_Company_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Entity_Desc"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("AccessRight_Code")).Equals(DBNull.Value)) Then
                    objRequestItem.BankToken_AccessRight_Code = sqlReader.GetString(sqlReader.GetOrdinal("AccessRight_Code"))
                    objRequestItem.BankToken_AccessRight_Code_Original = sqlReader.GetString(sqlReader.GetOrdinal("AccessRight_Code"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("AccessRight_Desc")).Equals(DBNull.Value)) Then
                    objRequestItem.BankToken_AccessRight_Desc = sqlReader.GetString(sqlReader.GetOrdinal("AccessRight_Desc"))
                    objRequestItem.BankToken_AccessRight_Desc_Original = sqlReader.GetString(sqlReader.GetOrdinal("AccessRight_Desc"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Bank_Code")).Equals(DBNull.Value)) Then
                    objRequestItem.BankToken_Bank_Code = sqlReader.GetString(sqlReader.GetOrdinal("Bank_Code"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Bank_Desc")).Equals(DBNull.Value)) Then
                    objRequestItem.BankToken_Bank_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Bank_Desc"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Bank_Location")).Equals(DBNull.Value)) Then
                    objRequestItem.BankToken_BankLocation_Code = sqlReader.GetString(sqlReader.GetOrdinal("Bank_Location"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Status")).Equals(DBNull.Value)) Then
                    objRequestItem.BankToken_Status_Code = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Status_Desc")).Equals(DBNull.Value)) Then
                    objRequestItem.BankToken_Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Status_Desc"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Sequence")).Equals(DBNull.Value)) Then
                    objRequestItem.BankToken_Sequence = sqlReader.GetInt32(sqlReader.GetOrdinal("Sequence"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Remark")).Equals(DBNull.Value)) Then
                    objRequestItem.BankToken_Remark = sqlReader.GetString(sqlReader.GetOrdinal("Remark"))
                    objRequestItem.BankToken_Remark_Original = sqlReader.GetString(sqlReader.GetOrdinal("Remark"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Item_SysNo")).Equals(DBNull.Value)) Then
                    objRequestItem.BankToken_SysNo = sqlReader.GetString(sqlReader.GetOrdinal("Item_SysNo"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Issued")).Equals(DBNull.Value)) Then
                    objRequestItem.Status = sqlReader.GetInt32(sqlReader.GetOrdinal("Issued"))
                End If
                objRequestItem.BankToken_NewToken = GeneralManager.GetNoCode
                objRequestItem.BankToken_Status_Code = GeneralManager.GetRequestItemBankTokenStatusNoChange
                objRequestItem.BankToken_Status_Desc = objMaster.Description
                lstRequestItems.Add(objRequestItem)
            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GetBankTokenRequestList"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return lstRequestItems

    End Function

    Public Shared Function GetPreviousBankTokenRequestSysNo(ByVal rStrCompanyCode As String, rStrLastRequestSysNo As String, ByVal rStrEmpID As String, ByRef rObjMessage As MessageObject) As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds master list information.                                   ---
        '-----------------------------------------------------------------------------------------

        Dim strResult As String = ""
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
            strSQL = strSQL & " select * from Request_Item_Head "
            strSQL = strSQL & " where Request_SysNo in (Select Request_SysNo from Request_Item_BankToken)"
            strSQL = strSQL & "       and Emp_ID = @emp_id "
            strSQL = strSQL & "       and Company_Code = @company_code "
            strSQL = strSQL & "       and Status in (@approved_status, @fulfilled_status) "
            strSQL = strSQL & "       and (Request_SysNo < @last_requestsysno or @last_requestsysno is null)"
            strSQL = strSQL & " Order by Effective_Date desc, Creation_Date desc "

            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rStrCompanyCode
            sqlCmd.Parameters.Add("@emp_id", SqlDbType.VarChar).Value = rStrEmpID
            sqlCmd.Parameters.Add("@last_requestsysno", SqlDbType.VarChar).Value = IIf(rStrLastRequestSysNo = "", DBNull.Value, rStrLastRequestSysNo)
            sqlCmd.Parameters.AddWithValue("@approved_status", GeneralManager.GetRequestItemStatusActive)
            sqlCmd.Parameters.AddWithValue("@fulfilled_status", GeneralManager.GetRequestItemStatusFulfilled)

            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            If sqlReader.Read() Then

                strResult = sqlReader.GetString(sqlReader.GetOrdinal("Request_SysNo"))

            End If
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GetPreviousBankTokenRequestSysNo"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return strResult

    End Function

    Public Shared Function GetBankTokenBank(ByVal rStrCompanyCode As String, ByVal rStrCode As String, ByRef rObjMessage As MessageObject) As RequestItem

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a master record.                                           ---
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
            strSQL = strSQL & "From   Master_BankTokenBank "
            strSQL = strSQL & "Where  (Company_Code = @company_code) and "
            strSQL = strSQL & "       (Code = @code) "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@code", rStrCode)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objRequestItem = New RequestItem()
                '--- Standard
                objRequestItem.BankToken_Bank_Code = sqlReader.GetString(sqlReader.GetOrdinal("Code"))
                objRequestItem.BankToken_Bank_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Description"))
                objRequestItem.BankToken_BankLocation_Code = sqlReader.GetString(sqlReader.GetOrdinal("Location"))


            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingMaster"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return objRequestItem

    End Function

    Public Shared Function GetBankTokenRequestDetails(ByVal rStrCompanyCode As String, ByVal rStrRequestSysNo As String, ByVal rStrBankTokenSysNo As String, ByRef rObjMessage As MessageObject) As List(Of RequestItem)
        'update 31-jul-2015
        '-----------------------------------------------------------------------------------------
        '---  1. This section binds bank token request details                                  ---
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

            strSQL = strSQL & "  select a.Company_Code, a.Request_SysNo, a.EntityGroup_Code , b.Description as EntityGroup_Desc,"
            strSQL = strSQL & "   h.Bank_Code, c.Description as Bank_Desc, h.Location_Code, d.Description as Location_Desc,"
            strSQL = strSQL & "   h.OrgStruct_Code, e.OrgStruct_Description as OrgStruct_Desc, a.AccessRight_Code, f.Description as AccessRight_Desc,"
            strSQL = strSQL & "   a.Status, i.Description as Status_Desc, a.Sequence, a.Item_SysNo, a.Item_Code, a.Action_Code, g.Description as Action_Desc   "
            strSQL = strSQL & "  from Request_Item_BankToken a "
            strSQL = strSQL & "  LEFT JOIN Master_BankTokenEntityGroup b on a.Company_Code = b.Company_Code and a.EntityGroup_Code = b.Code "
            strSQL = strSQL & "  LEFT JOIN Master_BankTokenEntityGroupDetail h on h.Company_Code = b.Company_Code and h.EntityGroup_Code = b.Code "
            strSQL = strSQL & "  LEFT JOIN Master_BankTokenBank c on h.Company_Code = c.Company_Code and h.Bank_Code = c.Code "
            strSQL = strSQL & "  LEFT JOIN Master_BankTokenBankLocation d on h.Company_Code = d.Company_Code and h.Location_Code = d.Code "
            strSQL = strSQL & "  LEFT Join OrgStruct_Head e on h.Company_Code = b.Company_Code and h.OrgStruct_Code = e.OrgStruct_Code "
            strSQL = strSQL & "  LEFT JOIN SYS_BankTokenAccessRight f on a.Company_Code = f.Company_Code and a.AccessRight_Code = f.Code and f.Culture_Code = @culture_code "
            strSQL = strSQL & "   LEFT JOIN SYS_RequestItemBankTokenStatus g on a.Company_Code = g.Company_Code and a.Action_Code = g.Code and g.Culture_Code = @culture_code "
            strSQL = strSQL & "   LEFT JOIN SYS_RequestItemDetailStatus i on a.Company_Code = i.Company_Code and a.Status = i.Code and i.Culture_Code = @culture_code "
            strSQL = strSQL & " WHERE a.Company_Code = @company_code and "
            strSQL = strSQL & "       a.Request_SysNo = @request_sysno and "
            strSQL = strSQL & "       (a.Item_SysNo = @item_sysno or @item_sysno is null ) "
            strSQL = strSQL & " Order By b.Description, c.Description, e.OrgStruct_Description, d.Description "

            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rStrCompanyCode
            sqlCmd.Parameters.Add("@culture_code", SqlDbType.VarChar).Value = GeneralManager.GetUserCulture
            sqlCmd.Parameters.Add("@request_sysno", SqlDbType.VarChar).Value = rStrRequestSysNo
            sqlCmd.Parameters.Add("@item_sysno", SqlDbType.VarChar).Value = IIf(rStrBankTokenSysNo = "", DBNull.Value, rStrBankTokenSysNo)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()

                objRequestItem = New RequestItem()
                objRequestItem.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Request_SysNo")).Equals(DBNull.Value)) Then
                    objRequestItem.Request_SysNo = sqlReader.GetString(sqlReader.GetOrdinal("Request_SysNo"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("EntityGroup_Code")).Equals(DBNull.Value)) Then
                    objRequestItem.BankToken_CompanyGroup_Code = sqlReader.GetString(sqlReader.GetOrdinal("EntityGroup_Code"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("EntityGroup_Desc")).Equals(DBNull.Value)) Then
                    objRequestItem.BankToken_CompanyGroup_Desc = sqlReader.GetString(sqlReader.GetOrdinal("EntityGroup_Desc"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("OrgStruct_Code")).Equals(DBNull.Value)) Then
                    objRequestItem.BankToken_Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("OrgStruct_Code"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("OrgStruct_Desc")).Equals(DBNull.Value)) Then
                    objRequestItem.BankToken_Company_Desc = sqlReader.GetString(sqlReader.GetOrdinal("OrgStruct_Desc"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("AccessRight_Code")).Equals(DBNull.Value)) Then
                    objRequestItem.BankToken_AccessRight_Code = sqlReader.GetString(sqlReader.GetOrdinal("AccessRight_Code"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("AccessRight_Desc")).Equals(DBNull.Value)) Then
                    objRequestItem.BankToken_AccessRight_Desc = sqlReader.GetString(sqlReader.GetOrdinal("AccessRight_Desc"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Bank_Code")).Equals(DBNull.Value)) Then
                    objRequestItem.BankToken_Bank_Code = sqlReader.GetString(sqlReader.GetOrdinal("Bank_Code"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Bank_Desc")).Equals(DBNull.Value)) Then
                    objRequestItem.BankToken_Bank_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Bank_Desc"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Location_Code")).Equals(DBNull.Value)) Then
                    objRequestItem.BankToken_BankLocation_Code = sqlReader.GetString(sqlReader.GetOrdinal("Location_Code"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Location_Desc")).Equals(DBNull.Value)) Then
                    objRequestItem.BankToken_BankLocation_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Location_Desc"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Status")).Equals(DBNull.Value)) Then
                    objRequestItem.BankToken_Status_Code = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Status_Desc")).Equals(DBNull.Value)) Then
                    objRequestItem.BankToken_Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Status_Desc"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Action_Code")).Equals(DBNull.Value)) Then
                    objRequestItem.BankToken_Action_Code = sqlReader.GetString(sqlReader.GetOrdinal("Action_Code"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Action_Desc")).Equals(DBNull.Value)) Then
                    objRequestItem.BankToken_Action_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Action_Desc"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Sequence")).Equals(DBNull.Value)) Then
                    objRequestItem.BankToken_Sequence = sqlReader.GetInt32(sqlReader.GetOrdinal("Sequence"))
                End If
                'If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Remark")).Equals(DBNull.Value)) Then
                '  objRequestItem.BankToken_Remark = sqlReader.GetString(sqlReader.GetOrdinal("Remark"))
                'End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Item_SysNo")).Equals(DBNull.Value)) Then
                    objRequestItem.BankToken_SysNo = sqlReader.GetString(sqlReader.GetOrdinal("Item_SysNo"))
                End If

                objRequestItem.Action = "INSERT"
                lstRequestItems.Add(objRequestItem)
            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GetBankTokenRequestList"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return lstRequestItems

    End Function


    Public Shared Sub InsertUpdateRequestItemBankToken(ByVal rObjRequestItem As RequestItem, ByRef rObjMessage As MessageObject)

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
                strSQL = strSQL & "Insert Into Request_Item_BankToken ( "
                strSQL = strSQL & "  Company_Code, "
                strSQL = strSQL & "  Request_SysNo, "
                strSQL = strSQL & "  EntityGroup_Code, "
                strSQL = strSQL & "  GroupDetail_SysNo, "
                strSQL = strSQL & "  AccessRight_Code, "
                strSQL = strSQL & "  Status, "
                strSQL = strSQL & "  Sequence, "
                strSQL = strSQL & "  Item_SysNo, "
                strSQL = strSQL & "  Item_Code, "
                strSQL = strSQL & "  Action_Code, "
                strSQL = strSQL & "  Type "
                strSQL = strSQL & ") "
                strSQL = strSQL & "Values ( "
                strSQL = strSQL & "  @company_code, "
                strSQL = strSQL & "  @request_sysno, "
                strSQL = strSQL & "  @requestitem_banktoken_companygroup, "
                strSQL = strSQL & "  @requestitem_banktoken_groupdetail_sysno, "
                strSQL = strSQL & "  @requestitem_banktoken_accessright, "
                strSQL = strSQL & "  @requestitem_banktoken_status, "
                strSQL = strSQL & "  @sequence, "
                strSQL = strSQL & "  @item_sysno, "
                strSQL = strSQL & "  @item_code, "
                strSQL = strSQL & "  @action_code, "
                strSQL = strSQL & "  @type "
                strSQL = strSQL & ") "

            Else
                strSQL = ""
                strSQL = strSQL & "Update Request_Item_BankToken  "
                strSQL = strSQL & "Set    Status                    = @requestitem_banktoken_status "
                strSQL = strSQL & "       , Sequence                  = @sequence "
                If Not String.IsNullOrEmpty(rObjRequestItem.BankToken_SysNo) Then
                    strSQL = strSQL & "       , Item_SysNo             = @item_sysno "
                End If
                strSQL = strSQL & "Where  Company_Code              = @company_code and "
                strSQL = strSQL & "       Request_SysNo             = @request_sysno and "
                strSQL = strSQL & "       EntityGroup_Code          = @requestitem_banktoken_companygroup  "
                If Not String.IsNullOrEmpty(rObjRequestItem.BankToken_AccessRight_Code) Then
                    strSQL = strSQL & "     and  AccessRight_Code          = @requestitem_banktoken_accessright "
                End If
            End If


            sqlCmd.CommandText = strSQL

            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rObjRequestItem.Company_Code
            sqlCmd.Parameters.Add("@request_sysno", SqlDbType.VarChar).Value = rObjRequestItem.Request_SysNo
            sqlCmd.Parameters.Add("@requestitem_banktoken_companygroup", SqlDbType.VarChar).Value = rObjRequestItem.BankToken_CompanyGroup_Code
            sqlCmd.Parameters.Add("@requestitem_banktoken_groupdetail_sysno", SqlDbType.VarChar).Value = rObjRequestItem.BankToken_GroupDetail_SysNo
            sqlCmd.Parameters.Add("@requestitem_banktoken_accessright", SqlDbType.VarChar).Value = rObjRequestItem.BankToken_AccessRight_Code
            sqlCmd.Parameters.AddWithValue("@sequence", rObjRequestItem.BankToken_Sequence)
            sqlCmd.Parameters.AddWithValue("@requestitem_banktoken_status", rObjRequestItem.BankToken_Status_Code)
            sqlCmd.Parameters.AddWithValue("@item_sysno", rObjRequestItem.BankToken_SysNo)
            sqlCmd.Parameters.AddWithValue("@item_code", rObjRequestItem.Item_Code)
            sqlCmd.Parameters.AddWithValue("@action_code", rObjRequestItem.BankToken_Action_Code)
            sqlCmd.Parameters.AddWithValue("@type", rObjRequestItem.BankToken_Request_Type)
            sqlCmd.ExecuteNonQuery()
            trnSQL.Commit()

        Catch ex As SqlException
            trnSQL.Rollback()

            If (ex.Number = 2627 Or ex.Number = 2601) Then
                rObjMessage.MsgCode = "DuplicationRecordRequestItemBankToken"
                rObjMessage.MsgType = "W"
            Else
                rObjMessage.MsgCode = "InsertingUpdatingRequestItemBankToken"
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

    Public Shared Sub DeleteRequestItemBankTokens(ByVal rStrCompanyCode As String, ByVal rStrRequestSysNo As String, ByRef rObjMessage As MessageObject)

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
            strSQL = strSQL & "Delete FROM Request_Item_BankToken "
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

    Public Shared Function get_Request_Item_BankToken_Active(ByVal rStrEmp_Id As String, ByVal rStrGroupDetail_SysNo As String, ByVal rStrAccessRight_Code As String, ByVal rStrBank_Code As String, ByRef rObjMessage As MessageObject) As DataSet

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


            'strSQL = strSQL & "Select r.Emp_ID,r.Request_SysNo,r.Request_Status, r.Status, b.EntityGroup_Code,b.GroupDetail_SysNo,b.AccessRight_Code,b.Status As [FullfillmentStatus],  d.HandoverItemDetail_Status, d.Item_SysNo, d.Item_Info   "
            'strSQL = strSQL & "From Request_Item_BankToken b  "
            'strSQL = strSQL & "Left Join Request_Item_Head r on r.Request_SysNo = b.Request_SysNo  "
            'strSQL = strSQL & "Left Join Handover_Item_Head h on h.Request_SysNo = r.Request_SysNo  "
            'strSQL = strSQL & "Left Join Handover_Item_Detail d on d.Handover_SysNo = h.Handover_SysNo  "
            'strSQL = strSQL & "where r.Emp_ID = @Emp_ID  "
            'strSQL = strSQL & "And r.Status = 'A'  "
            'strSQL = strSQL & "And (d.HandoverItemDetail_Status Not in ('X','D','L') or isnull(d.HandoverItemDetail_Status,'') = '')  "
            'strSQL = strSQL & "And b.GroupDetail_SysNo = @GroupDetail_SysNo  "
            'strSQL = strSQL & " And b.AccessRight_Code = @AccessRight_Code"

            ''------------------------------------------------------------------------------------------------

            'sqlCmd.CommandText = strSQL
            'sqlCmd.Parameters.Clear()
            'sqlCmd.Parameters.Add("@Emp_ID", SqlDbType.VarChar).Value = rStrEmp_Id
            'sqlCmd.Parameters.Add("@GroupDetail_SysNo", SqlDbType.VarChar).Value = rStrGroupDetail_SysNo
            'sqlCmd.Parameters.Add("@AccessRight_Code", SqlDbType.VarChar).Value = rStrAccessRight_Code

            '------------------------------------------------------------------------------------------------
            strSQL = <string>
                  select DISTINCT a.Company_Code, a.Emp_ID, a.Emp_Name, f.AccessRight_Code, h.Description as AccessRight_Desc, g.EntityGroup_Code,
		                    g.Bank_Code, i.Description as Bank_Desc, g.Location_Code, j.Description as Location_Desc, 
		                    g.OrgStruct_Code, k.OrgStruct_Description as OrgStruct_Desc, 
                        m.Code as Action_Code, m.Description as Action_Desc, d.Item_SysNo as BankToken_SysNo, f.GroupDetail_SysNo,
                        e.BankToken_RefNo, rb.type as BankToken_Request_Type
                    from Employee_Head a
	                    JOIN Request_Item_Head b on b.Company_Code = a.Company_Code and b.Emp_ID = a.Emp_ID and b.Status = @status_active
	                    JOIN Handover_Item_Head c on c.Company_Code = b.Company_Code and c.Request_SysNo = b.Request_SysNo and c.Status = @status_active
	                    JOIN Handover_Item_Detail d on d.Company_Code = c.Company_Code and d.Handover_SysNo = c.Handover_SysNo
	                    JOIN Item_BankToken_Head e on e.Company_Code = d.Company_Code and e.BankToken_SysNo = d.Item_SysNo
	                    JOIN Item_BankToken_Detail f on f.Company_Code = e.Company_Code and f.BankToken_SysNo = e.BankToken_SysNo
	                    JOIN Master_BankTokenEntityGroupDetail g on g.Company_Code = f.Company_Code and g.EntityGroup_Code = e.EntityGroup_Code and g.GroupDetail_SysNo = f.GroupDetail_SysNo 
	                    JOIN SYS_BankTokenAccessRight h on h.Company_Code = g.Company_Code and h.Code = f.AccessRight_Code and h.Culture_Code = @culture_code 

			                JOIN Master_BankTokenBank i on i.Company_Code = g.Company_Code and i.Code = g.Bank_Code 
			                JOIN Master_BankTokenBankLocation j on j.Company_Code = g.Company_Code and j.Code = g.Location_Code
			                JOIN OrgStruct_Head k on k.Company_Code = g.Company_Code and k.OrgStruct_Code = g.OrgStruct_Code 
                     JOIN SYS_RequestItemBankTokenStatus m on m.Company_Code = a.Company_Code and m.Code = @banktoken_action_remove  and m.Culture_Code = @culture_code
                              LEFT JOIN Request_Item_BankToken rb on rb.Company_Code = b.Company_Code and rb.Request_SysNo = b.Request_SysNo 
	                  WHERE a.Company_Code = @company_code
	                  AND d.HandoverItemDetail_Status = @handoveritemstatus_issued
	                  AND a.Emp_ID = @emp_id
                      AND g.Bank_Code = @Bank_Code
                    AND rb.GroupDetail_SysNo = @GroupDetail_SysNo
                    AND rb.AccessRight_Code = @AccessRight_Code
                    AND g.Status = @status_active 
                ORDER BY  
        </string>.Value

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", GeneralManager.GetCurrentCompanyCode)
            sqlCmd.Parameters.AddWithValue("@status_active", GeneralManager.GetStatusActive)
            sqlCmd.Parameters.AddWithValue("@handoveritemstatus_issued", GeneralManager.GetHandoverItemDetailStatusIssued)
            sqlCmd.Parameters.AddWithValue("@emp_id", rStrEmp_Id)
            sqlCmd.Parameters.AddWithValue("@banktoken_action_remove", GeneralManager.GetRequestItemBankTokenStatusRevoke)
            sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
            sqlCmd.Parameters.Add("@GroupDetail_SysNo", SqlDbType.VarChar).Value = rStrGroupDetail_SysNo
            sqlCmd.Parameters.Add("@AccessRight_Code", SqlDbType.VarChar).Value = rStrAccessRight_Code
            sqlCmd.Parameters.Add("@Bank_Code", SqlDbType.VarChar).Value = rStrBank_Code

            sqlAdapter = New SqlDataAdapter(sqlCmd)
            sqlAdapter.Fill(dtsThis)

        Catch ex As SqlException
            rObjMessage.MsgCode = "get_Request_Item_BankToken_Active"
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

#Region "Public Functions (Request Fulfillment)"

    Public Shared Function GetRequestItemListForFulFillment(ByVal rStrCompanyCode As String, ByVal rStrEmployeeID As String, ByVal rStrEmployeeName As String,
                                                 ByVal rStrItemCode As String, ByVal rStrItemDesc As String,
                                                 ByVal rStrRequestStatus As String, ByVal rStrRequestDetailStatus As String,
                                                 ByVal rBlnFilterByItemProvider As Boolean, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As DataSet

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

            strSQL = strSQL & " select a.Company_Code, a.Request_SysNo, a.Request_RefNo, a.Emp_ID, b.Emp_Name, c.Item_Code, "
            'strSQL = strSQL & " d.Description as Item_Desc, "
            strSQL = strSQL & " Item_Desc = CASE WHEN d.ItemCategory_Code = 'SUBSC' THEN c.Remark  ELSE d.Description END, "
            strSQL = strSQL & " c.RequestItemAction_Code, f.Description RequestItemAction_Desc, g.EntityGroup_Code, "
            strSQL = strSQL & " Item_Info = CASE WHEN ISNULL(c.Item_Code,'') = @bank_token_Physical THEN @group + bteg.description WHEN d.ItemCategory_Code = 'SUBSC' THEN c.Remark ELSE '' END   "
            strSQL = strSQL & " from Request_Item_Head a"
            strSQL = strSQL & "   LEFT JOIN Employee_Head b on a.Company_Code = b.Company_Code and a.Emp_ID = b.Emp_ID "
            strSQL = strSQL & "   LEFT JOIN Request_Item_Detail c on c.Company_Code = a.Company_Code and a.Request_SysNo = c.Request_SysNo"
            strSQL = strSQL & "   LEFT JOIN Item_Head d on d.Company_Code = c.Company_Code and c.Item_Code = d.Code"
            strSQL = strSQL & "   LEFT JOIN Master_ItemCategory e on e.Company_Code = d.Company_Code and e.Code = d.ItemCategory_Code"
            strSQL = strSQL & "   LEFT JOIN SYS_RequestItemAction f on a.Company_Code = f.Company_Code and  c.RequestItemAction_Code = f.Code and f.Culture_Code = @culture_code "
            strSQL = strSQL & "   LEFT JOIN (SELECT EntityGroup_Code ,Request_SysNo,Company_Code FROM Request_Item_BankToken WHERE status in (@RequestItemDetailStatusActive,@RequestItemDetailStatusPartial) GROUP BY  EntityGroup_Code ,Request_SysNo,Company_Code) g ON a.Company_Code =g.Company_Code and a.Request_SysNo = g.Request_SysNo  "
            strSQL = strSQL & "   LEFT JOIN Master_BankTokenEntityGroup As bteg				On a.Company_Code = bteg.Company_Code And bteg.code = g.EntityGroup_Code "
            strSQL = strSQL & "   WHERE		a.Company_Code = @company_code "
            strSQL = strSQL & "       and (e.ItemForm_Code = @nonphysical_item OR a.Request_Category =@RequestCategoryBK)"
            strSQL = strSQL & "       and c.RequestItemDetail_Status in (@RequestItemDetailStatusActive,@RequestItemDetailStatusPartial) "
            strSQL = strSQL & "       and (a.Emp_ID like @emp_id or @emp_id is null) "
            strSQL = strSQL & "       and (b.Emp_Name like @emp_name or @emp_name is null) "
            strSQL = strSQL & "       and (d.Description like @item_desc or @item_desc is null) "
            If rBlnFilterByItemProvider = False Then

            Else
                strSQL = strSQL & "       and e.ItemProvider_Code in (select ItemProvider_Code from User_ItemProvider where User_ID = @currentuser_id)"
            End If
            strSQL = strSQL & "       and a.Request_Status = @requestitem_status "
            If String.IsNullOrEmpty(rStrSort) Then
                strSQL = strSQL & " ORDER BY a.Request_RefNo "
            Else
                strSQL = strSQL & " ORDER BY " & rStrSort
            End If
            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rStrCompanyCode
            sqlCmd.Parameters.Add("@currentuser_id", SqlDbType.VarChar).Value = GeneralManager.GetCurrentUserID
            sqlCmd.Parameters.Add("@emp_id", SqlDbType.VarChar).Value = IIf(rStrEmployeeID = "", DBNull.Value, "%" & rStrEmployeeID & "%")
            sqlCmd.Parameters.Add("@emp_name", SqlDbType.VarChar).Value = IIf(rStrEmployeeName = "", DBNull.Value, "%" & rStrEmployeeName & "%")
            sqlCmd.Parameters.Add("@item_desc", SqlDbType.VarChar).Value = IIf(rStrItemDesc = "", DBNull.Value, "%" & rStrItemDesc & "%")
            sqlCmd.Parameters.Add("@nonphysical_item", SqlDbType.VarChar).Value = GeneralManager.GetItemFormNonPhysical
            sqlCmd.Parameters.Add("@status_active", SqlDbType.VarChar).Value = rStrRequestDetailStatus
            sqlCmd.Parameters.Add("@requestitem_status", SqlDbType.VarChar).Value = rStrRequestStatus
            sqlCmd.Parameters.Add("@RequestCategoryBK", SqlDbType.VarChar).Value = GeneralManager.GetRequestCategoryBankToken
            sqlCmd.Parameters.Add("@bank_token_Physical", SqlDbType.VarChar).Value = GeneralManager.GetItemBankTokenPhysical
            sqlCmd.Parameters.Add("@RequestItemDetailStatusActive", SqlDbType.VarChar).Value = GeneralManager.GetRequestItemDetailStatusActive
            sqlCmd.Parameters.Add("@RequestItemDetailStatusPartial", SqlDbType.VarChar).Value = GeneralManager.GetRequestItemDetailStatusPartial
            sqlCmd.Parameters.Add("@group", SqlDbType.VarChar).Value = Resources.Caption.CompanyGroup & ": "
            sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)

            sqlAdapter = New SqlDataAdapter(sqlCmd)
            sqlAdapter.Fill(dtsThis)

            ' dtsThis.Relations.Add("innerLinkDetail", dtsThis.Tables(0).Columns("Request_SysNo"), dtsThis.Tables(1).Columns("Request_SysNo"))

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingRequestItemListForFulfillment"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return dtsThis

    End Function

    Public Shared Function GetItemFulFillment(ByVal rStrCompanyCode As String, ByVal rStrEmployeeID As String, ByVal rStrRequestDetailStatus As String,
                                                 ByVal rBlnFilterByItemProvider As Boolean, ByRef rObjMessage As MessageObject) As DataSet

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

            strSQL = <string>
          select	a.Company_Code,  
		              a.Emp_ID, 
		              b.Emp_Name, 
		              c.Item_Code, 
                      Item_Desc = CASE WHEN d.ItemCategory_Code = 'SUBSC' THEN c.Remark  ELSE d.Description END,
		              e.Description as ItemCategory_Desc ,
		              ip.Description as ItemProvider_Desc  
          FROM Request_Item_Head a 
                LEFT JOIN Employee_Head b on a.Company_Code = b.Company_Code and a.Emp_ID = b.Emp_ID  
                LEFT JOIN Request_Item_Detail c on c.Company_Code = a.Company_Code and a.Request_SysNo = c.Request_SysNo 
                LEFT JOIN Item_Head d on d.Company_Code = c.Company_Code and c.Item_Code = d.Code 
                LEFT JOIN Master_ItemCategory e on e.Company_Code = d.Company_Code and e.Code = d.ItemCategory_Code
                LEFT JOIN SYS_ItemProvider ip on ip.Company_Code = a.Company_Code and ip.Code = e.ItemProvider_Code and ip.Culture_Code = @culture_code  
          WHERE		a.Company_Code = @company_code
                    and e.ItemForm_Code = @nonphysical_item 
                    and c.RequestItemDetail_Status in (@status_detail)  
                    and (a.Emp_ID like @emp_id or @emp_id is null)   
          GROUP BY a.Company_Code,  
		              a.Emp_ID, 
		              b.Emp_Name, 
		              c.Item_Code, 
		              d.Description ,
		              e.Description ,
		              ip.Description  
          HAVING SUM(CASE WHEN c.RequestItemAction_Code  = @action THEN 1 ELSE -1 END) &gt; 0
        </string>.Value()

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rStrCompanyCode
            sqlCmd.Parameters.Add("@currentuser_id", SqlDbType.VarChar).Value = GeneralManager.GetCurrentUserID
            sqlCmd.Parameters.Add("@emp_id", SqlDbType.VarChar).Value = IIf(rStrEmployeeID = "", DBNull.Value, "%" & rStrEmployeeID & "%")
            sqlCmd.Parameters.Add("@nonphysical_item", SqlDbType.VarChar).Value = GeneralManager.GetItemFormNonPhysical
            sqlCmd.Parameters.Add("@action", SqlDbType.VarChar).Value = GeneralManager.GetRequestItemActionRequest
            sqlCmd.Parameters.Add("@status_detail", SqlDbType.VarChar).Value = rStrRequestDetailStatus
            sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)

            sqlAdapter = New SqlDataAdapter(sqlCmd)
            sqlAdapter.Fill(dtsThis)


        Catch ex As SqlException
            rObjMessage.MsgCode = "GetItemFulFillment"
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

#Region "Public Functions (Request Processing)"

    Public Shared Function GetRequestItemForProcessing(ByVal rStrCompanyCode As String, ByVal rStrEmployeeID As String, ByVal rStrEmployeeName As String,
                                              ByVal rStrReportingToName As String, ByVal rStrHODName As String, ByVal rStrItemProvider As String,
                                              ByVal rStrRequestRefNo As String, ByVal rStrDateFrom As String, ByVal rStrDateTo As String,
                                              ByVal rStrUserID As String, ByVal rStrSort As String, ByRef rObjMessage As MessageObject) As List(Of RequestItem)


        Dim lstRequestItems As List(Of RequestItem) = New List(Of RequestItem)
        Dim objRequestItem As RequestItem = Nothing
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim strSQL As String = ""

        Dim objGroupBTNPayroll As User = UserManager.GetUserGroup(rStrUserID, GeneralManager.GetGroupBTNonePayroll, rObjMessage)
        Dim objGroupBTPayroll As User = UserManager.GetUserGroup(rStrUserID, GeneralManager.GetGroupBTPayroll, rObjMessage)


        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = <string>
                   SELECT * FROM ( 
                    SELECT DISTINCT a.*, 
				                    ISNULL(b.Emp_Name,'') AS Emp_Name, 
				                    ISNULL(c.OrgStruct_Description,'') AS OrgStruct_Description, 
				                    ISNULL(d.Dept_Description,'') AS Dept_Description, 
				                    ISNULL(f.Emp_Name,'') AS Reporting_Name,
				                    ISNULL(g.Emp_Name,'') AS HOD_Name,

                            ISNULL((SELECT STUFF(
				                            (SELECT DISTINCT ',' + y.Description 
				                              FROM	Request_Item_Detail RID 
													              LEFT JOIN Request_Item_Head As z	On RID.Company_Code = z.Company_Code AND RID.Request_SysNo = z.Request_SysNo 
						                            LEFT JOIN Item_Head As y			On RID.Company_Code = y.Company_Code AND RID.Item_Code = y.Code
						                            LEFT JOIN Master_ItemCategory As x  On RID.Company_Code = x.Company_Code AND y.ItemCategory_Code = x.Code
				                              WHERE a.Request_SysNo = RID.Request_SysNo 
						                            AND RID.Company_Code = a.Company_Code 
						                            AND RID.RequestItemDetail_Status IN (@StatusActive,@StatusPartial) 
						                            AND		(x.ItemForm_Code				= @ItemFormPhysical OR z.Request_Category =@RequestCategoryBK)
						                            AND		x.ItemProvider_Code IN 
									                             (SELECT ItemProvider_Code FROM User_ItemProvider 
									                              WHERE Company_Code  = a.Company_Code 
									                              AND User_ID         = @user_id)  
				                              FOR XML PATH (''),type
				                            ).value('.','nvarchar(max)'), 1, 1, '')),'')  AS Item 

                    FROM    Request_Item_Head As a 
                            LEFT JOIN Employee_Head As b		On a.Company_Code = b.Company_Code AND a.Emp_ID = b.Emp_ID AND b.Status IN (@StatusActive,@StatusPending) 
                            LEFT JOIN OrgStruct_Head As c		On a.Company_Code = c.Company_Code AND b.OrgStruct_Code = c.OrgStruct_Code 
                            LEFT JOIN OrgStruct_Dept As d		On a.Company_Code = d.Company_Code AND b.OrgStruct_Code = d.OrgStruct_Code AND b.Dept_Code = d.Dept_Code  
		                        LEFT JOIN Employee_Head As f		On a.Company_Code = f.Company_Code AND b.Reporting_To = f.Emp_ID 
		                        LEFT JOIN Employee_Head As g		On a.Company_Code = g.Company_Code AND b.HOD_ID = g.Emp_ID 
		                        LEFT JOIN Request_Item_Detail As z	On a.Company_Code = z.Company_Code AND a.Request_SysNo = z.Request_SysNo 
                            LEFT JOIN Item_Head As y			On z.Company_Code = y.Company_Code AND z.Item_Code = y.Code
                            LEFT JOIN Master_ItemCategory As x  On z.Company_Code = x.Company_Code AND y.ItemCategory_Code = x.Code
                    WHERE  (a.Company_Code             = @company_code) 
                    AND    (b.Emp_ID                   LIKE @emp_id ) 
                    AND    (b.Emp_Name                 LIKE @emp_name ) 
                    AND    (f.Emp_Name                 LIKE @spv_name ) 
                    AND    (g.Emp_Name                 LIKE @hod_name ) 
                    AND    (a.Request_RefNo            LIKE @request_refno OR @request_refno IS NULL) 
                    AND    (a.Creation_Date            BETWEEN ISNULL(@date_from,'1900-01-01') AND ISNULL(@date_to,'2900-01-01'))   
                    AND     a.Status                    = @StatusActive  
                    AND     a.Request_Status            = 'H'  
                    AND		(x.ItemForm_Code				= @ItemFormPhysical /*AND a.Request_Category NOT IN (@RequestCategoryBK)*/ )
                    AND		 ( x.ItemProvider_Code = @ItemProviderCode OR @ItemProviderCode IS NULL) 
                    AND		  x.ItemProvider_Code IN 
                                 (SELECT ItemProvider_Code FROM User_ItemProvider 
                                  WHERE Company_Code  = a.Company_Code 
                                  AND User_ID         = @user_id)  
                    And    a.Request_SysNo     IN (
                                  SELECT DISTINCT RID.Request_SysNo 
                                  FROM Request_Item_Detail RID
									                  LEFT JOIN Request_Item_Head As z	On RID.Company_Code = z.Company_Code AND RID.Request_SysNo = z.Request_SysNo 
                                    LEFT JOIN Handover_Item_Head HIH ON HIH.Request_SysNo = RID.Request_SysNo AND HIH.Company_Code = RID.Company_Code 
                                                                        AND	HIH.Status NOT IN ( @HandoverHeadStatusInactive )
                                    LEFT JOIN Handover_Item_Detail HID ON HIH.Handover_SysNo = HID.Handover_SysNo 
            									              AND HID.Item_Code = RID.Item_Code 
            									              AND HIH.Company_Code = HID.Company_Code 
            	                      LEFT JOIN Item_Head As b		 On RID.Company_Code = b.Company_Code And RID.Item_Code = b.Code  
                                    LEFT JOIN Master_ItemCategory As c	On RID.Company_Code = c.Company_Code and b.ItemCategory_Code = c.Code 
                                    WHERE	 

            	                                   ( ItemForm_Code				= @ItemFormPhysical /*AND z.Request_Category  NOT IN (@RequestCategoryBK)*/)
            	                                  AND c.ItemProvider_Code In 
                	                   				              (Select ItemProvider_Code From User_ItemProvider  
                	                                                  Where Company_Code  = @company_code
                	                       	        		              And   User_ID       = @user_id)  
                                    GROUP BY RID.Request_SysNo ,RID.Item_code,RID.Quantity 
                                    HAVING RID.Quantity > COUNT(HID.Quantity))
               )x
               </string>.Value()
            strSQL = strSQL & " Order by  " & GetRequestItemForProcessingSort(rStrSort)

            '------------------------------------------------------------------------------------------------
            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()

            sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rStrCompanyCode
            sqlCmd.Parameters.Add("@emp_id", SqlDbType.VarChar).Value = IIf(String.IsNullOrEmpty(rStrEmployeeID), "%", "%" & rStrEmployeeID & "%")
            sqlCmd.Parameters.AddWithValue("@emp_name", IIf(String.IsNullOrEmpty(rStrEmployeeName), "%", "%" & rStrEmployeeName & "%"))
            sqlCmd.Parameters.AddWithValue("@spv_name", IIf(String.IsNullOrEmpty(rStrReportingToName), "%", "%" & rStrReportingToName & "%"))
            sqlCmd.Parameters.AddWithValue("@hod_name", IIf(String.IsNullOrEmpty(rStrHODName), "%", "%" & rStrHODName & "%"))
            sqlCmd.Parameters.Add("@request_refno", SqlDbType.VarChar).Value = IIf(String.IsNullOrEmpty(rStrRequestRefNo), "%", "%" & rStrRequestRefNo & "%")
            sqlCmd.Parameters.AddWithValue("@date_from", IIf(String.IsNullOrEmpty(rStrDateFrom), DBNull.Value, rStrDateFrom))
            sqlCmd.Parameters.AddWithValue("@date_to", IIf(String.IsNullOrEmpty(rStrDateTo), DBNull.Value, rStrDateTo))
            sqlCmd.Parameters.Add("@ItemFormPhysical", SqlDbType.VarChar).Value = GeneralManager.GetItemFormPhysical
            sqlCmd.Parameters.Add("@user_id", SqlDbType.VarChar).Value = rStrUserID
            sqlCmd.Parameters.Add("@RequestHeadStatus", SqlDbType.VarChar).Value = GeneralManager.GetRequestItemStatusFulfilled
            sqlCmd.Parameters.Add("@StatusActive", SqlDbType.VarChar).Value = GeneralManager.GetStatusActive
            sqlCmd.Parameters.Add("@StatusPending", SqlDbType.VarChar).Value = GeneralManager.GetStatusPending
            sqlCmd.Parameters.Add("@StatusPartial", SqlDbType.VarChar).Value = GeneralManager.GetRequestItemDetailStatusPartial
            sqlCmd.Parameters.Add("@HandoverHeadStatusInactive", SqlDbType.VarChar).Value = GeneralManager.GetHandoverItemStatusInactive
            sqlCmd.Parameters.Add("@RequestCategoryBK", SqlDbType.VarChar).Value = GeneralManager.GetRequestCategoryBankToken
            sqlCmd.Parameters.Add("@ItemProviderCode", SqlDbType.VarChar).Value = IIf(String.IsNullOrEmpty(rStrItemProvider), DBNull.Value, rStrItemProvider)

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
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Reporting_Name")).Equals(DBNull.Value)) Then
                    objRequestItem.ReportingTo_Name = sqlReader.GetString(sqlReader.GetOrdinal("Reporting_Name"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("HOD_Name")).Equals(DBNull.Value)) Then
                    objRequestItem.HOD_Name = sqlReader.GetString(sqlReader.GetOrdinal("HOD_Name"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Item")).Equals(DBNull.Value)) Then
                    objRequestItem.Item_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Item"))
                End If
                If (sqlReader.GetValue(sqlReader.GetOrdinal("Creation_Date")).Equals(DBNull.Value)) Then
                    objRequestItem.Creation_Date = ""
                Else
                    objRequestItem.Creation_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
                End If

                Dim BankTokenRequestType = ItemBankTokenManager.GetRequestItemBankTokenType(objRequestItem.Request_SysNo, rObjMessage)

                If (BankTokenRequestType = "Non-Payroll" And objGroupBTNPayroll IsNot Nothing) Then
                    lstRequestItems.Add(objRequestItem)
                ElseIf (BankTokenRequestType = "Payroll" And objGroupBTPayroll IsNot Nothing) Then
                    lstRequestItems.Add(objRequestItem)
                ElseIf (String.IsNullOrEmpty(BankTokenRequestType)) Then
                    lstRequestItems.Add(objRequestItem)
                End If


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
#End Region

#Region "Public Functions (Employee Item)"

    Public Shared Function GetEmployeeItemStatus(ByVal rStrCompanyCode As String, ByVal rStrEmployeeID As String, ByVal rStrItemProviderCode As String,
                                                 ByVal rStrSort As String, ByRef rObjMessage As MessageObject) As List(Of RequestItem)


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
            strSQL = <string>
                    SELECT x.*
                    FROM (
	                    SELECT  a.company_code,
			                    b.Request_SysNo,
			                    b.Request_RefNo,
			                    a.Item_Code ,
			                    c.Description as Item_Desc,
			                    d.code ItemCategory_Code,
			                    d.Description + CASE WHEN RequestItemAction_Code = @ActionRevoke THEN ' - ' + f.Description  ELSE '' END  ItemCategory_Desc,
			                    '' Item_Info,
			                    a.Quantity- ISNULL((SELECT count(*) 
								                    FROM	Handover_Item_Head AS x LEFT JOIN
										                    Handover_Item_Detail AS y ON x.HandOver_SysNo=y.Handover_SysNo AND x.Company_Code=y.Company_Code
								                    WHERE	x.Request_SysNo=a.Request_SysNo AND 
										                    y.Item_Code=a.Item_Code AND  
										                    x.Status NOT IN ('I') Group by y.Item_Code),0) as Quantity,

			                    CASE WHEN a.RequestItemDetail_Status ='F' THEN a.RequestItemDetail_Status ELSE  b.Request_Status END [Status],
			                    CASE WHEN a.RequestItemDetail_Status ='F' THEN h.Description ELSE  g.Description END [Status_Desc] , 
			                    b.LastUpdated_Date [Update_Date],   
			                    null [Issued_Date],
			                    null [Return_Date],
			                    b.Emp_ID ,
			                    EH.Emp_Name  ,
			                    ER.Emp_Name ReportingTo_Name ,
			                    ED.Emp_Name HOD_Name ,
			                    d.ItemProvider_Code,
			                    e.Description as ItemProvider_Desc  ,
			                    Dept_Description  
	                    FROM Request_Item_Detail a 
		                     INNER JOIN Request_Item_Head b on a.Company_Code = b.Company_Code and a.Request_SysNo = b.Request_SysNo and b.Request_Category = @Request_Category_Item_Common    
		                     LEFT JOIN Item_Head c on c.Company_Code = a.Company_Code and c.Code = a.Item_Code  AND C.Status = @StatusActive
		                     LEFT JOIN Master_ItemCategory d on d.Company_Code = a.Company_Code and d.Code = c.ItemCategory_Code  AND d.Status =@StatusActive
		                     LEFT JOIN SYS_RequestItemAction f on f.Company_Code = a.Company_Code and f.Code = a.RequestItemAction_Code and f.Culture_Code = @culture_code 
		                     LEFT JOIN SYS_RequestStatus g on g.Company_Code = a.Company_Code and g.Code = b.Request_Status and g.Culture_Code = @culture_code 
							           LEFT JOIN SYS_RequestItemDetailStatus h on h.Company_Code = a.Company_Code and h.Code = a.RequestItemDetail_Status and h.Culture_Code = @culture_code  
		                     LEFT JOIN Employee_Head EH  ON a.Company_Code = eh.Company_Code and EH.Emp_ID = b.Emp_ID 
		                     LEFT JOIN Employee_Head ER  ON a.Company_Code = ER.Company_Code and EH.Reporting_To  = ER.Emp_ID   
		                    LEFT JOIN Employee_Head ED  ON a.Company_Code = ED.Company_Code and EH.HOD_ID = ED.Emp_ID      
		                     LEFT JOIN SYS_ItemProvider e on e.Company_Code = a.Company_code and e.Code = d.ItemProvider_Code and e.Culture_Code = @culture_code  
                         LEFT JOIN OrgStruct_Dept Dep  ON a.Company_Code = Dep.Company_Code and EH.Dept_Code  = Dep.Dept_Code  AND EH.OrgStruct_Code  = Dep.OrgStruct_Code  
	                    WHERE  a.Company_Code = @company_code
			                    AND (d.ItemForm_Code =@ItemFormNonPhysical OR b.Request_Status NOT IN (@StatusFulfilled)  )
			                    AND b.Request_Status NOT IN (@StatusInactive)
			                    AND (b.Emp_ID LIKE @emp_id  OR @emp_id  IS NULL ) 
                          AND (d.ItemProvider_Code = @ItemProviderCode OR  @ItemProviderCode IS NULL)
                          And d.code not in ('SUBSC')
                        union
                        
                        Select  ris.company_code,
			                    ris.Request_SysNo,
			                    b.Request_RefNo,
			                    ris.ItemCode ,
			                    c.Description as Item_Desc,
			                    d.code ItemCategory_Code,
			                    d.Description as ItemCategory_Desc,
			                    '' as Item_Info,
			                    1 as Quantity,
			                    ris.ResponseStatus as [Status],
			                    [Status_Desc] = case when ris.ResponseStatus = 'SS' then 'Subscribed'  else  'Unsubscribed'  end, 
			                    ris.UpdateDate [Update_Date],   
			                    [Issued_Date] = case when ris.ResponseStatus = 'SS' then ris.UpdateDate  else  
									(select max(UpdateDate) from  Request_Item_Subscription where EMP_ID = ris.emp_id and ItemCode = ris.ItemCode and ResponseStatus = 'SS' and Company_Code = @company_code)
								end, 
			                    [Return_Date] = case when ris.ResponseStatus = 'SS' then null  else  ris.UpdateDate  end, 
			                    ris.Emp_ID ,
			                    EH.Emp_Name  ,
			                    ER.Emp_Name ReportingTo_Name ,
			                    ED.Emp_Name HOD_Name ,
			                    d.ItemProvider_Code,
			                    e.Description as ItemProvider_Desc,
			                    Dept_Description    
	                    FROM
								Request_Item_Subscription ris
                                INNER JOIN
                                    (SELECT EMP_ID,ItemCode, MAX(updatedate) AS MaxDateTime
                                    FROM Request_Item_Subscription
	                                where (Emp_ID LIKE @emp_id OR @emp_id IS NULL) 
                                    and Company_Code = @company_code
	                                and ResponseStatus in ('SS','SU','EC')
                                    GROUP BY EMP_ID,ItemCode) groupedtt 
                                ON ris.ItemCode = groupedtt.ItemCode AND ris.updatedate = groupedtt.MaxDateTime and ris.EMP_ID = groupedtt.EMP_ID	 
								left join Request_Item_Detail a on a.Company_Code = ris.Company_Code and a.Request_SysNo = ris.Request_SysNo and a.Item_Code = ris.ItemCode
								left JOIN Request_Item_Head b on a.Company_Code = b.Company_Code and a.Request_SysNo = b.Request_SysNo and b.Request_Category = @Request_Category_Item_Common 
								LEFT JOIN Item_Head c on c.Company_Code = ris.Company_Code and c.Code = ris.ItemCode AND C.Status = @StatusActive
								LEFT JOIN Master_ItemCategory d on d.Company_Code = ris.Company_Code and d.Code = c.ItemCategory_Code AND d.Status =@StatusActive
								LEFT JOIN Employee_Head EH  ON EH.Company_Code = ris.Company_Code and EH.Emp_ID = ris.Emp_ID 
								LEFT JOIN Employee_Head ER  ON ER.Company_Code = ris.Company_Code and EH.Reporting_To  = ER.Emp_ID   
								LEFT JOIN Employee_Head ED  ON ris.Company_Code = ED.Company_Code and EH.HOD_ID = ED.Emp_ID      
								LEFT JOIN SYS_ItemProvider e on e.Company_Code = ris.Company_code and e.Code = d.ItemProvider_Code and e.Culture_Code = @culture_code  
								LEFT JOIN OrgStruct_Dept Dep  ON ris.Company_Code = Dep.Company_Code and EH.Dept_Code  = Dep.Dept_Code  AND EH.OrgStruct_Code  = Dep.OrgStruct_Code   
	                    WHERE	ris.Company_Code = @company_code
			                    AND (ris.Emp_ID LIKE @emp_id OR @emp_id IS NULL) 
								AND (d.ItemProvider_Code = @ItemProviderCode OR  @ItemProviderCode IS NULL)
								AND ris.ResponseStatus in ('SS','SU','EC')

	                    UNION
	                    SELECT	HH.company_code,
			                    RH.Request_SysNo,
			                    RH.Request_RefNo,
			                    HD.Item_Code ,
			                    HD.Item_Description ,
			                    IC.Code ItemCategory_Code,
			                    IC.Description  ItemCategory_Description, 
			                    HD.Item_Info , 
			                    '1' AS Quantity,
			                    'H' + HD.HandoverItemDetail_Status,
			                    rs.Description   , 
			                    HD.Status_Date HandoverItemDetail_Date , 
			                    MAX(HDHI.Status_Date) [Issued_Date],
			                    MAX(HDHR.Status_Date) [Return_Date],
			                    RH.Emp_ID , 
			                    EH.Emp_Name  ,
			                    ER.Emp_Name ReportingTo_Name ,
			                    ED.Emp_Name HOD_Name ,
			                    IC.ItemProvider_Code,
			                    IP.Description as ItemProvider_Desc      ,
			                    Dept_Description       
	                    FROM Handover_Item_Head HH
		                    JOIN Handover_Item_Detail HD ON HD.Company_Code = HH.Company_Code and HH.Handover_SysNo = HD.Handover_SysNo
		                    JOIN Request_Item_Head  RH  ON RH.Company_Code = HH.Company_Code and RH.Request_SysNo = HH.Request_SysNo
		                    JOIN Item_Head IH ON IH.Company_Code = HH.Company_Code and IH.Code = HD.Item_Code  
		                    JOIN Master_ItemCategory IC ON IC.Company_Code = HH.Company_Code and IC.Code = IH.ItemCategory_Code 
		                    LEFT JOIN SYS_HandoverItemDetailStatus  rs on rs.Company_Code = HH.Company_Code and rs.Code = HD.HandoverItemDetail_Status and rs.Culture_Code = @culture_code 
		                    LEFT JOIN Employee_Head EH  ON EH.Company_Code = HH.Company_Code and EH.Emp_ID = RH.Emp_ID   	                    
		                    LEFT JOIN Employee_Head ER  ON EH.Company_Code = ER.Company_Code and EH.Reporting_To  = ER.Emp_ID   
		                    LEFT JOIN Employee_Head ED  ON EH.Company_Code = ED.Company_Code and EH.HOD_ID = ED.Emp_ID   
                        LEFT JOIN SYS_ItemProvider IP on IP.Company_Code = HH.Company_code and IP.Code = IC.ItemProvider_Code  and IP.Culture_Code = @culture_code  
		                    LEFT JOIN Handover_Item_Detail_History HDHI ON HD.Company_Code = HDHI.Company_Code  									
                                    AND HDHI.Handover_SysNo = HD.Handover_SysNo  												
                                    AND HDHI.Sequence = HD.Sequence  														
                                    AND HDHI.HandoverItemDetail_Status  = 'I' 													
                                    AND HDHI.isDeleted ='N'
		                    LEFT JOIN Handover_Item_Detail_History HDHR ON HD.Company_Code = HDHR.Company_Code  									
                                    AND HDHR.Handover_SysNo = HD.Handover_SysNo  												
                                    AND HDHR.Sequence = HD.Sequence  														
                                    AND HDHR.HandoverItemDetail_Status   IN ('R','D','L','X') 														
                                    AND HDHR.isDeleted ='N' 
                        LEFT JOIN OrgStruct_Dept Dep  ON eh.Company_Code = Dep.Company_Code and EH.Dept_Code  = Dep.Dept_Code  AND EH.OrgStruct_Code  = Dep.OrgStruct_Code   	
	                    WHERE HH.Company_Code = @company_code 
		                    AND HH.Status NOT IN (@StatusInactive)
		                    AND (RH.Emp_ID LIKE @emp_id  OR @emp_id  IS NULL ) 
                        AND (IC.ItemProvider_Code = @ItemProviderCode OR  @ItemProviderCode IS NULL)
		                 GROUP BY HH.company_code,
			                    RH.Request_SysNo,
			                    RH.Request_RefNo,
			                    HD.Item_Code ,
			                    HD.Item_Description ,
			                    IC.Code  ,
			                    IC.Description  , 
			                    HD.Item_Info ,  
			                    HD.HandoverItemDetail_Status,
			                    HD.Status_Date,
			                    rs.Description   ,
			                    RH.Emp_ID ,
			                    EH.Emp_Name, 
			                    ER.Emp_Name  ,
			                    ED.Emp_Name  ,
			                    IC.ItemProvider_Code,
			                    IP.Description ,
			                    Dept_Description       
                      UNION
                      SELECT  DISTINCT a.company_code,
			                                    b.Request_SysNo,
			                                    b.Request_RefNo,
			                                    a.Item_Code ,
			                                    c.Description Item_Desc,
			                                    d.code ItemCategory_Code,
			                                    d.Description ItemCategory_Desc,
			                                    Case WHEN j.BankToken_RefNo is null THEN i.Description
                                              ELSE Case WHEN j.IsPassword = 'Y' THEN 'Bank Access Code: ' ELSE 'Token Number: ' END 
                                                            + j.BankToken_RefNo + ' &lt;br&gt; Company Group: ' + i.Description  
                                          END [Item_Info],
			                                    1 as Quantity, 
			                                    CASE WHEN a.Status =@StatusFulfilled THEN a.Status ELSE  b.Request_Status END [Status],
			                                    CASE WHEN a.Status =@StatusFulfilled THEN h.Description ELSE  g.Description END [Status_Desc] , 
			                                    b.LastUpdated_Date [Update_Date],   
			                                    null [Issued_Date],
			                                    null [Return_Date],
			                                    b.Emp_ID ,
			                                    EH.Emp_Name  ,
			                                    ER.Emp_Name ReportingTo_Name ,
					                                ED.Emp_Name HOD_Name ,
			                                    d.ItemProvider_Code,
			                                    e.Description as ItemProvider_Desc ,
			                                    Dept_Description
	                                    FROM Request_Item_BankToken a 
		                                     INNER JOIN Request_Item_Head b on a.Company_Code = b.Company_Code and a.Request_SysNo = b.Request_SysNo   
		                                     LEFT JOIN Item_Head c on c.Company_Code = a.Company_Code and c.Code = a.Item_Code    
		                                     LEFT JOIN Master_ItemCategory d on d.Company_Code = a.Company_Code and d.Code = c.ItemCategory_Code    
							                           LEFT JOIN SYS_RequestItemAction f on f.Company_Code = a.Company_Code and f.Code = a.Action_Code and f.Culture_Code = @culture_code 
		                                     LEFT JOIN SYS_RequestStatus g on g.Company_Code = a.Company_Code and g.Code = b.Request_Status and g.Culture_Code = @culture_code 
							                           LEFT JOIN SYS_RequestItemDetailStatus h on h.Company_Code = a.Company_Code and h.Code = a.Status  and h.Culture_Code = @culture_code  
		                                     LEFT JOIN Employee_Head EH  ON a.Company_Code = eh.Company_Code and EH.Emp_ID = b.Emp_ID   
		                                     LEFT JOIN SYS_ItemProvider e on e.Company_Code = a.Company_code and e.Code = d.ItemProvider_Code and e.Culture_Code = @culture_code 
							                           LEFT JOIN Master_BankTokenEntityGroup i on i.Company_Code = a.Company_code and i.Code = a.EntityGroup_Code AND i.Status = @Statusactive
							                           LEFT JOIN Item_BankToken_Head j on j.Company_Code = a.Company_code and j.BankToken_SysNo = a.item_sysno
                                         LEFT JOIN Employee_Head ER  ON a.Company_Code = ER.Company_Code and EH.Reporting_To  = ER.Emp_ID   
											                   LEFT JOIN Employee_Head ED  ON a.Company_Code = ED.Company_Code and EH.HOD_ID = ED.Emp_ID    
											                   LEFT JOIN OrgStruct_Dept Dep  ON a.Company_Code = Dep.Company_Code and EH.Dept_Code  = Dep.Dept_Code  AND EH.OrgStruct_Code  = Dep.OrgStruct_Code
	                            WHERE  a.Company_Code = @company_code
			                            AND  ( a.Status   IN (@StatusActive) OR
                                         a.Status   IN (@StatusFulfilled) 
                                            and b.Request_SysNo NOT IN (
                                                select h.Request_SysNo  from Handover_Item_Detail d join Handover_Item_Head h ON d.Handover_SysNo =h.Handover_SysNo 
                                                  and h.Status IN ('A','C') 
                                                  and d.HandoverItemDetail_Status  ='I'
                                                  and d.Item_SysNo = a.item_sysno
                                                ) 
                                        ) 
			                            AND b.Request_Status NOT IN (@StatusInactive)
		                              AND (b.Emp_ID LIKE @emp_id  OR @emp_id  IS NULL ) 
                                  AND (d.ItemProvider_Code = @ItemProviderCode OR  @ItemProviderCode IS NULL)
                              UNION
                              SELECT  DISTINCT a.company_code,
			                                b.Request_SysNo,
			                                b.Request_RefNo,
			                                a.Item_Code ,
			                                c.Description Item_Desc,
			                                d.code + ' - ' +  f.Description     ItemCategory_Code,
			                                d.Description + ' - ' +  f.Description      ItemCategory_Desc,
			                                Item_Detail  Item_Info,
			                                1 as Quantity, 
			                                'R' + h.Code   [Status],
			                                h.Description   [Status_Desc] ,  
			                                a.LastUpdated_Date [Update_Date],   
			                                null [Issued_Date],
			                                null [Return_Date],
			                                b.Emp_ID ,
			                                EH.Emp_Name  ,
											                ER.Emp_Name  ,
											                ED.Emp_Name  ,
			                                d.ItemProvider_Code,
			                                e.Description as ItemProvider_Desc   ,
											                Dept_Description   
	                                FROM Request_Lost_Head  a 
		                                  INNER JOIN Request_Item_Head b on a.Company_Code = b.Company_Code and a.Request_SysNo = b.Request_SysNo   
		                                  LEFT JOIN Item_Head c on c.Company_Code = a.Company_Code and c.Code = a.Item_Code    
		                                  LEFT JOIN Master_ItemCategory d on d.Company_Code = a.Company_Code and d.Code = c.ItemCategory_Code    
							                        LEFT JOIN SYS_RequestLostHeadItemStatus f on f.Company_Code = a.Company_Code and f.Code = a.ItemStatus and f.Culture_Code = @culture_code 
		                                  LEFT JOIN SYS_RequestStatus g on g.Company_Code = a.Company_Code and g.Code = b.Request_Status and g.Culture_Code = @culture_code 
							                        LEFT JOIN SYS_RequestLostHeadStatus h on h.Company_Code = a.Company_Code and h.Code = a.Status and h.Culture_Code = @culture_code 
		                                  LEFT JOIN Employee_Head EH  ON a.Company_Code = eh.Company_Code and EH.Emp_ID = b.Emp_ID   
		                                  LEFT JOIN Employee_Head ER  ON a.Company_Code = ER.Company_Code and EH.Reporting_To  = ER.Emp_ID   
				                              LEFT JOIN Employee_Head ED  ON a.Company_Code = ED.Company_Code and EH.HOD_ID = ED.Emp_ID
		                                  LEFT JOIN SYS_ItemProvider e on e.Company_Code = a.Company_code and e.Code = d.ItemProvider_Code and e.Culture_Code = @culture_code 
                                      LEFT JOIN OrgStruct_Dept Dep  ON a.Company_Code = Dep.Company_Code and EH.Dept_Code  = Dep.Dept_Code  AND EH.OrgStruct_Code  = Dep.OrgStruct_Code	   
							                    WHERE  a.Company_Code = @company_code 
                                        AND a.status = 'P' 
		                                    AND (b.Emp_ID LIKE @emp_id  OR @emp_id  IS NULL ) 
                                        AND (d.ItemProvider_Code = @ItemProviderCode OR  @ItemProviderCode IS NULL)
                                    )x 
                    LEFT JOIN SYS_EmployeeItemStatus y ON x.Company_Code = y.Company_Code and x.Status = y.Code and y.Culture_Code = @culture_code 
                    WHERE	Quantity > 0 	
                    Order by  y.Sequence ASC, Item_Info,[Update_Date] Desc
               </string>.Value()
            'strSQL = strSQL & "Order by  " & GetRequestItemListTableSortBy(rStrSort)

            '------------------------------------------------------------------------------------------------
            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()

            sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rStrCompanyCode
            sqlCmd.Parameters.Add("@emp_id", SqlDbType.VarChar).Value = IIf(String.IsNullOrEmpty(rStrEmployeeID), "%", rStrEmployeeID)
            sqlCmd.Parameters.Add("@ItemProviderCode", SqlDbType.VarChar).Value = IIf(String.IsNullOrEmpty(rStrItemProviderCode), DBNull.Value, rStrItemProviderCode)
            sqlCmd.Parameters.Add("@ItemFormNonPhysical", SqlDbType.VarChar).Value = GeneralManager.GetItemFormNonPhysical
            sqlCmd.Parameters.Add("@StatusActive", SqlDbType.VarChar).Value = GeneralManager.GetStatusActive
            sqlCmd.Parameters.Add("@StatusInactive", SqlDbType.VarChar).Value = GeneralManager.GetStatusInactive
            sqlCmd.Parameters.Add("@ActionRevoke", SqlDbType.VarChar).Value = GeneralManager.GetRequestItemActionRevoke
            sqlCmd.Parameters.Add("@StatusFulfilled", SqlDbType.VarChar).Value = GeneralManager.GetRequestItemStatusFulfilled
            sqlCmd.Parameters.Add("@Request_Category_Item_Common", SqlDbType.VarChar).Value = GeneralManager.GetRequestITAdminCSItem
            sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)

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
                'If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Request_RefNo")).Equals(DBNull.Value)) Then
                '  objRequestItem.Request_RefNo = sqlReader.GetString(sqlReader.GetOrdinal("Request_RefNo"))
                'End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Item_Code")).Equals(DBNull.Value)) Then
                    objRequestItem.Item_Code = sqlReader.GetString(sqlReader.GetOrdinal("Item_Code"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Item_Desc")).Equals(DBNull.Value)) Then
                    objRequestItem.Item_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Item_Desc"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ItemCategory_Code")).Equals(DBNull.Value)) Then
                    objRequestItem.ItemCategory_Code = sqlReader.GetString(sqlReader.GetOrdinal("ItemCategory_Code"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ItemCategory_Desc")).Equals(DBNull.Value)) Then
                    objRequestItem.ItemCategory_Desc = sqlReader.GetString(sqlReader.GetOrdinal("ItemCategory_Desc"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Item_Info")).Equals(DBNull.Value)) Then
                    objRequestItem.Item_Info = sqlReader.GetString(sqlReader.GetOrdinal("Item_Info"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Quantity")).Equals(DBNull.Value)) Then
                    objRequestItem.Quantity = sqlReader.GetValue(sqlReader.GetOrdinal("Quantity"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Status")).Equals(DBNull.Value)) Then
                    objRequestItem.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Status_Desc")).Equals(DBNull.Value)) Then
                    objRequestItem.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Status_Desc"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ItemProvider_Code")).Equals(DBNull.Value)) Then
                    objRequestItem.ItemProvider_Code = sqlReader.GetString(sqlReader.GetOrdinal("ItemProvider_Code"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ItemProvider_Desc")).Equals(DBNull.Value)) Then
                    objRequestItem.ItemProvider_Desc = sqlReader.GetString(sqlReader.GetOrdinal("ItemProvider_Desc"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Emp_ID")).Equals(DBNull.Value)) Then
                    objRequestItem.Employee_ID = sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Emp_Name")).Equals(DBNull.Value)) Then
                    objRequestItem.Employee_Name = sqlReader.GetString(sqlReader.GetOrdinal("Emp_Name"))
                End If
                If (sqlReader.GetValue(sqlReader.GetOrdinal("Update_Date")).Equals(DBNull.Value)) Then
                    objRequestItem.LastUpdated_Date = ""
                Else
                    objRequestItem.LastUpdated_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Update_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
                End If

                If (sqlReader.GetValue(sqlReader.GetOrdinal("Issued_Date")).Equals(DBNull.Value)) Then
                    objRequestItem.Issued_Date = ""
                Else
                    objRequestItem.Issued_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Issued_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
                End If

                If (sqlReader.GetValue(sqlReader.GetOrdinal("Return_Date")).Equals(DBNull.Value)) Then
                    objRequestItem.Return_Date = ""
                Else
                    objRequestItem.Return_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Return_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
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

    Public Shared Function GetEmployeeItemStatusSummary(ByVal rStrCompanyCode As String, ByVal rStrEmployeeID As String, ByVal rStrItemProviderCode As String,
                                                 ByVal rStrSort As String, ByRef rObjMessage As MessageObject) As List(Of RequestItem)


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
            strSQL = <string>
                    SELECT x.*
                    FROM (
	                    SELECT  a.company_code,
			                    b.Request_SysNo,
			                    b.Request_RefNo,
			                    a.Item_Code ,
			                    c.Description Item_Desc,
			                    d.code ItemCategory_Code,
			                    d.Description + CASE WHEN RequestItemAction_Code = @ActionRevoke THEN ' - ' + f.Description  ELSE '' END as ItemCategory_Desc,
			                    '' Item_Info,
			                    a.Quantity- ISNULL((SELECT count(*) 
								                    FROM	Handover_Item_Head AS x LEFT JOIN
										                    Handover_Item_Detail AS y ON x.HandOver_SysNo=y.Handover_SysNo AND x.Company_Code=y.Company_Code
								                    WHERE	x.Request_SysNo=a.Request_SysNo AND 
										                    y.Item_Code=a.Item_Code AND  
										                    x.Status NOT IN ('I') Group by y.Item_Code),0) as Quantity,

			                    CASE WHEN a.RequestItemDetail_Status ='F' THEN a.RequestItemDetail_Status ELSE  b.Request_Status END [Status],
			                    CASE WHEN a.RequestItemDetail_Status ='F' THEN h.Description ELSE  g.Description END [Status_Desc] , 
			                    b.LastUpdated_Date [Update_Date],   
			                    null [Issued_Date],
			                    null [Return_Date],
			                    b.Emp_ID ,
			                    EH.Emp_Name  ,
			                    ER.Emp_Name ReportingTo_Name ,
			                    ED.Emp_Name HOD_Name ,
			                    d.ItemProvider_Code,
			                    e.Description as ItemProvider_Desc  ,
			                    Dept_Description  ,
                          '' Item_sysNo  
	                    FROM Request_Item_Detail a 
		                     INNER JOIN Request_Item_Head b on a.Company_Code = b.Company_Code and a.Request_SysNo = b.Request_SysNo and b.Request_Category = @Request_Category_Item_Common    
		                     LEFT JOIN Item_Head c on c.Company_Code = a.Company_Code and c.Code = a.Item_Code  AND C.Status = @StatusActive
		                     LEFT JOIN Master_ItemCategory d on d.Company_Code = a.Company_Code and d.Code = c.ItemCategory_Code  AND d.Status =@StatusActive
		                     LEFT JOIN SYS_RequestItemAction f on f.Company_Code = a.Company_Code and f.Code = a.RequestItemAction_Code and f.Culture_Code = @culture_code 
		                     LEFT JOIN SYS_RequestStatus g on g.Company_Code = a.Company_Code and g.Code = b.Request_Status and g.Culture_Code = @culture_code 
							           LEFT JOIN SYS_RequestItemDetailStatus h on h.Company_Code = a.Company_Code and h.Code = a.RequestItemDetail_Status and h.Culture_Code = @culture_code  
		                     LEFT JOIN Employee_Head EH  ON a.Company_Code = eh.Company_Code and EH.Emp_ID = b.Emp_ID 
		                     LEFT JOIN Employee_Head ER  ON a.Company_Code = ER.Company_Code and EH.Reporting_To  = ER.Emp_ID   
		                    LEFT JOIN Employee_Head ED  ON a.Company_Code = ED.Company_Code and EH.HOD_ID = ED.Emp_ID      
		                     LEFT JOIN SYS_ItemProvider e on e.Company_Code = a.Company_code and e.Code = d.ItemProvider_Code and e.Culture_Code = @culture_code  
                         LEFT JOIN OrgStruct_Dept Dep  ON a.Company_Code = Dep.Company_Code and EH.Dept_Code  = Dep.Dept_Code  AND EH.OrgStruct_Code  = Dep.OrgStruct_Code  
	                    WHERE  a.Company_Code = @company_code
			                    AND (d.ItemForm_Code =@ItemFormNonPhysical OR b.Request_Status NOT IN (@StatusFulfilled)  )
			                    AND b.Request_Status NOT IN (@StatusInactive)
			                    AND (b.Emp_ID LIKE @emp_id  OR @emp_id  IS NULL ) 
                          AND (d.ItemProvider_Code = @ItemProviderCode OR  @ItemProviderCode IS NULL)
	                    UNION
	                    SELECT	HH.company_code,
			                    RH.Request_SysNo,
			                    RH.Request_RefNo,
			                    HD.Item_Code ,
			                    HD.Item_Description ,
			                    IC.Code ItemCategory_Code,
			                    IC.Description  ItemCategory_Description, 
			                    HD.Item_Info , 
			                    '1' AS Quantity,
			                    'H' + HD.HandoverItemDetail_Status,
			                    rs.Description   , 
			                    HD.Status_Date HandoverItemDetail_Date , 
			                    MAX(HDHI.Status_Date) [Issued_Date],
			                    MAX(HDHR.Status_Date) [Return_Date],
			                    RH.Emp_ID , 
			                    EH.Emp_Name  ,
			                    ER.Emp_Name ReportingTo_Name ,
			                    ED.Emp_Name HOD_Name ,
			                    IC.ItemProvider_Code,
			                    IP.Description as ItemProvider_Desc      ,
			                    Dept_Description    ,
			                    HD.Item_SysNo     
	                    FROM Handover_Item_Head HH
		                    JOIN Handover_Item_Detail HD ON HD.Company_Code = HH.Company_Code and HH.Handover_SysNo = HD.Handover_SysNo
		                    JOIN Request_Item_Head  RH  ON RH.Company_Code = HH.Company_Code and RH.Request_SysNo = HH.Request_SysNo
		                    JOIN Item_Head IH ON IH.Company_Code = HH.Company_Code and IH.Code = HD.Item_Code  
		                    JOIN Master_ItemCategory IC ON IC.Company_Code = HH.Company_Code and IC.Code = IH.ItemCategory_Code 
		                    LEFT JOIN SYS_HandoverItemDetailStatus  rs on rs.Company_Code = HH.Company_Code and rs.Code = HD.HandoverItemDetail_Status and rs.Culture_Code = @culture_code 
		                    LEFT JOIN Employee_Head EH  ON EH.Company_Code = HH.Company_Code and EH.Emp_ID = RH.Emp_ID   	                    
		                    LEFT JOIN Employee_Head ER  ON EH.Company_Code = ER.Company_Code and EH.Reporting_To  = ER.Emp_ID   
		                    LEFT JOIN Employee_Head ED  ON EH.Company_Code = ED.Company_Code and EH.HOD_ID = ED.Emp_ID   
                        LEFT JOIN SYS_ItemProvider IP on IP.Company_Code = HH.Company_code and IP.Code = IC.ItemProvider_Code  and IP.Culture_Code = @culture_code  
		                    LEFT JOIN Handover_Item_Detail_History HDHI ON HD.Company_Code = HDHI.Company_Code  									
                                    AND HDHI.Handover_SysNo = HD.Handover_SysNo  												
                                    AND HDHI.Sequence = HD.Sequence  														
                                    AND HDHI.HandoverItemDetail_Status  = 'I' 													
                                    AND HDHI.isDeleted ='N'
		                    LEFT JOIN Handover_Item_Detail_History HDHR ON HD.Company_Code = HDHR.Company_Code  									
                                    AND HDHR.Handover_SysNo = HD.Handover_SysNo  												
                                    AND HDHR.Sequence = HD.Sequence  														
                                    AND HDHR.HandoverItemDetail_Status   IN ('R','D','L','X') 														
                                    AND HDHR.isDeleted ='N' 
                        LEFT JOIN OrgStruct_Dept Dep  ON eh.Company_Code = Dep.Company_Code and EH.Dept_Code  = Dep.Dept_Code  AND EH.OrgStruct_Code  = Dep.OrgStruct_Code   	
	                    WHERE HH.Company_Code = @company_code 
		                    AND HH.Status NOT IN (@StatusInactive)
		                    AND (RH.Emp_ID LIKE @emp_id  OR @emp_id  IS NULL ) 
                        AND (IC.ItemProvider_Code = @ItemProviderCode OR  @ItemProviderCode IS NULL)
		                 GROUP BY HH.company_code,
			                    RH.Request_SysNo,
			                    RH.Request_RefNo,
			                    HD.Item_Code ,
			                    HD.Item_Description ,
			                    IC.Code  ,
			                    IC.Description  , 
			                    HD.Item_Info ,  
			                    HD.HandoverItemDetail_Status,
			                    HD.Status_Date,
			                    rs.Description   ,
			                    RH.Emp_ID ,
			                    EH.Emp_Name, 
			                    ER.Emp_Name  ,
			                    ED.Emp_Name  ,
			                    IC.ItemProvider_Code,
			                    IP.Description ,
			                    Dept_Description       ,
			                    HD.Item_SysNo    
                      UNION
                      SELECT  DISTINCT a.company_code,
			                                    b.Request_SysNo,
			                                    b.Request_RefNo,
			                                    a.Item_Code ,
			                                    c.Description Item_Desc,
			                                    d.code ItemCategory_Code,
			                                    d.Description ItemCategory_Desc,
			                                    Case WHEN j.BankToken_RefNo is null THEN i.Description
                                              ELSE Case WHEN j.IsPassword = 'Y' THEN 'Bank Access Code: ' ELSE 'Token Number: ' END 
                                                            + j.BankToken_RefNo + ' &lt;br&gt; Company Group: ' + i.Description  
                                          END [Item_Info],
			                                    1 as Quantity, 
			                                    CASE WHEN a.Status =@StatusFulfilled THEN a.Status ELSE  b.Request_Status END [Status],
			                                    CASE WHEN a.Status =@StatusFulfilled THEN h.Description ELSE  g.Description END [Status_Desc] , 
			                                    b.LastUpdated_Date [Update_Date],   
			                                    null [Issued_Date],
			                                    null [Return_Date],
			                                    b.Emp_ID ,
			                                    EH.Emp_Name  ,
			                                    ER.Emp_Name ReportingTo_Name ,
					                                ED.Emp_Name HOD_Name ,
			                                    d.ItemProvider_Code,
			                                    e.Description as ItemProvider_Desc ,
			                                    Dept_Description,
			                                    a.Item_SysNo 
	                                    FROM Request_Item_BankToken a 
		                                     INNER JOIN Request_Item_Head b on a.Company_Code = b.Company_Code and a.Request_SysNo = b.Request_SysNo   
		                                     LEFT JOIN Item_Head c on c.Company_Code = a.Company_Code and c.Code = a.Item_Code    
		                                     LEFT JOIN Master_ItemCategory d on d.Company_Code = a.Company_Code and d.Code = c.ItemCategory_Code    
							                           LEFT JOIN SYS_RequestItemAction f on f.Company_Code = a.Company_Code and f.Code = a.Action_Code and f.Culture_Code = @culture_code 
		                                     LEFT JOIN SYS_RequestStatus g on g.Company_Code = a.Company_Code and g.Code = b.Request_Status and g.Culture_Code = @culture_code 
							                           LEFT JOIN SYS_RequestItemDetailStatus h on h.Company_Code = a.Company_Code and h.Code = a.Status  and h.Culture_Code = @culture_code  
		                                     LEFT JOIN Employee_Head EH  ON a.Company_Code = eh.Company_Code and EH.Emp_ID = b.Emp_ID   
		                                     LEFT JOIN SYS_ItemProvider e on e.Company_Code = a.Company_code and e.Code = d.ItemProvider_Code and e.Culture_Code = @culture_code 
							                           LEFT JOIN Master_BankTokenEntityGroup i on i.Company_Code = a.Company_code and i.Code = a.EntityGroup_Code AND i.Status = @Statusactive
							                           LEFT JOIN Item_BankToken_Head j on j.Company_Code = a.Company_code and j.BankToken_SysNo = a.item_sysno
                                         LEFT JOIN Employee_Head ER  ON a.Company_Code = ER.Company_Code and EH.Reporting_To  = ER.Emp_ID   
											                   LEFT JOIN Employee_Head ED  ON a.Company_Code = ED.Company_Code and EH.HOD_ID = ED.Emp_ID    
											                   LEFT JOIN OrgStruct_Dept Dep  ON a.Company_Code = Dep.Company_Code and EH.Dept_Code  = Dep.Dept_Code  AND EH.OrgStruct_Code  = Dep.OrgStruct_Code
	                            WHERE  a.Company_Code = @company_code
			                            AND  ( a.Status   IN (@StatusActive) OR
                                         a.Status   IN (@StatusFulfilled) 
                                            and b.Request_SysNo NOT IN (
                                                select h.Request_SysNo  from Handover_Item_Detail d join Handover_Item_Head h ON d.Handover_SysNo =h.Handover_SysNo 
                                                  and h.Status IN ('A','C') 
                                                  and d.HandoverItemDetail_Status  ='I'
                                                  and d.Item_SysNo = a.item_sysno
                                                ) 
 and a.Item_SysNo not in (
                                  SELECT	
			                    HD.Item_SysNo        
	                    FROM Handover_Item_Head HH
		                    JOIN Handover_Item_Detail HD ON HD.Company_Code = HH.Company_Code and HH.Handover_SysNo = HD.Handover_SysNo
		                    JOIN Request_Item_Head  RH  ON RH.Company_Code = HH.Company_Code and RH.Request_SysNo = HH.Request_SysNo
		                    JOIN Item_Head IH ON IH.Company_Code = HH.Company_Code and IH.Code = HD.Item_Code  
		                    JOIN Master_ItemCategory IC ON IC.Company_Code = HH.Company_Code and IC.Code = IH.ItemCategory_Code 
		                    LEFT JOIN SYS_HandoverItemDetailStatus  rs on rs.Company_Code = HH.Company_Code and rs.Code = HD.HandoverItemDetail_Status and rs.Culture_Code = @culture_code 
		                    LEFT JOIN Employee_Head EH  ON EH.Company_Code = HH.Company_Code and EH.Emp_ID = RH.Emp_ID   	                    
		                    LEFT JOIN Employee_Head ER  ON EH.Company_Code = ER.Company_Code and EH.Reporting_To  = ER.Emp_ID   
		                    LEFT JOIN Employee_Head ED  ON EH.Company_Code = ED.Company_Code and EH.HOD_ID = ED.Emp_ID   
                        LEFT JOIN SYS_ItemProvider IP on IP.Company_Code = HH.Company_code and IP.Code = IC.ItemProvider_Code  and IP.Culture_Code = @culture_code  
		                    LEFT JOIN Handover_Item_Detail_History HDHI ON HD.Company_Code = HDHI.Company_Code  									
                                    AND HDHI.Handover_SysNo = HD.Handover_SysNo  												
                                    AND HDHI.Sequence = HD.Sequence  														
                                    AND HDHI.HandoverItemDetail_Status  = 'I' 													
                                    AND HDHI.isDeleted ='N'
		                    LEFT JOIN Handover_Item_Detail_History HDHR ON HD.Company_Code = HDHR.Company_Code  									
                                    AND HDHR.Handover_SysNo = HD.Handover_SysNo  												
                                    AND HDHR.Sequence = HD.Sequence  														
                                    AND HDHR.HandoverItemDetail_Status   IN ('R','D','L','X') 														
                                    AND HDHR.isDeleted ='N' 
                        LEFT JOIN OrgStruct_Dept Dep  ON eh.Company_Code = Dep.Company_Code and EH.Dept_Code  = Dep.Dept_Code  AND EH.OrgStruct_Code  = Dep.OrgStruct_Code   	
	                    WHERE HH.Company_Code = @company_code 
		                    AND HH.Status NOT IN (@StatusInactive)
		                    AND (RH.Emp_ID LIKE @emp_id  OR @emp_id  IS NULL ) 
                        AND (IC.ItemProvider_Code = @ItemProviderCode OR  @ItemProviderCode IS NULL)
		                 GROUP BY 
			                      HD.Item_SysNo    )                                       
                                         ) 
			                            AND b.Request_Status NOT IN (@StatusInactive)
		                              AND (b.Emp_ID LIKE @emp_id  OR @emp_id  IS NULL ) 
                                  AND (d.ItemProvider_Code = @ItemProviderCode OR  @ItemProviderCode IS NULL)
                              UNION
                              SELECT  DISTINCT a.company_code,
			                                b.Request_SysNo,
			                                b.Request_RefNo,
			                                a.Item_Code ,
			                                c.Description Item_Desc,
			                                d.code + ' - ' +  f.Description     ItemCategory_Code,
			                                d.Description + ' - ' +  f.Description      ItemCategory_Desc,
			                                Item_Detail  Item_Info,
			                                1 as Quantity, 
			                                'R' + h.Code   [Status],
			                                h.Description   [Status_Desc] ,  
			                                a.LastUpdated_Date [Update_Date],   
			                                null [Issued_Date],
			                                null [Return_Date],
			                                b.Emp_ID ,
			                                EH.Emp_Name  ,
											                ER.Emp_Name  ,
											                ED.Emp_Name  ,
			                                d.ItemProvider_Code,
			                                e.Description as ItemProvider_Desc   ,
											                Dept_Description   ,
											                a.Item_SysNo
	                                FROM Request_Lost_Head  a 
		                                  INNER JOIN Request_Item_Head b on a.Company_Code = b.Company_Code and a.Request_SysNo = b.Request_SysNo   
		                                  LEFT JOIN Item_Head c on c.Company_Code = a.Company_Code and c.Code = a.Item_Code    
		                                  LEFT JOIN Master_ItemCategory d on d.Company_Code = a.Company_Code and d.Code = c.ItemCategory_Code    
							                        LEFT JOIN SYS_RequestLostHeadItemStatus f on f.Company_Code = a.Company_Code and f.Code = a.ItemStatus and f.Culture_Code = @culture_code 
		                                  LEFT JOIN SYS_RequestStatus g on g.Company_Code = a.Company_Code and g.Code = b.Request_Status and g.Culture_Code = @culture_code 
							                        LEFT JOIN SYS_RequestLostHeadStatus h on h.Company_Code = a.Company_Code and h.Code = a.Status and h.Culture_Code = @culture_code 
		                                  LEFT JOIN Employee_Head EH  ON a.Company_Code = eh.Company_Code and EH.Emp_ID = b.Emp_ID   
		                                  LEFT JOIN Employee_Head ER  ON a.Company_Code = ER.Company_Code and EH.Reporting_To  = ER.Emp_ID   
				                              LEFT JOIN Employee_Head ED  ON a.Company_Code = ED.Company_Code and EH.HOD_ID = ED.Emp_ID
		                                  LEFT JOIN SYS_ItemProvider e on e.Company_Code = a.Company_code and e.Code = d.ItemProvider_Code and e.Culture_Code = @culture_code 
                                      LEFT JOIN OrgStruct_Dept Dep  ON a.Company_Code = Dep.Company_Code and EH.Dept_Code  = Dep.Dept_Code  AND EH.OrgStruct_Code  = Dep.OrgStruct_Code	   
							                    WHERE  a.Company_Code = @company_code 
                                        AND a.status = 'P' 
		                                    AND (b.Emp_ID LIKE @emp_id  OR @emp_id  IS NULL ) 
                                        AND (d.ItemProvider_Code = @ItemProviderCode OR  @ItemProviderCode IS NULL)
                                    )x 
                    LEFT JOIN SYS_EmployeeItemStatus y ON x.Company_Code = y.Company_Code and x.Status = y.Code and y.Culture_Code = @culture_code 
                    WHERE	Quantity > 0 	
                    Order by  y.Sequence ASC, Item_Info,[Update_Date] Desc
               </string>.Value()
            'strSQL = strSQL & "Order by  " & GetRequestItemListTableSortBy(rStrSort)

            '------------------------------------------------------------------------------------------------
            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()

            sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rStrCompanyCode
            sqlCmd.Parameters.Add("@emp_id", SqlDbType.VarChar).Value = IIf(String.IsNullOrEmpty(rStrEmployeeID), "%", rStrEmployeeID)
            sqlCmd.Parameters.Add("@ItemProviderCode", SqlDbType.VarChar).Value = IIf(String.IsNullOrEmpty(rStrItemProviderCode), DBNull.Value, rStrItemProviderCode)
            sqlCmd.Parameters.Add("@ItemFormNonPhysical", SqlDbType.VarChar).Value = GeneralManager.GetItemFormNonPhysical
            sqlCmd.Parameters.Add("@StatusActive", SqlDbType.VarChar).Value = GeneralManager.GetStatusActive
            sqlCmd.Parameters.Add("@StatusInactive", SqlDbType.VarChar).Value = GeneralManager.GetStatusInactive
            sqlCmd.Parameters.Add("@ActionRevoke", SqlDbType.VarChar).Value = GeneralManager.GetRequestItemActionRevoke
            sqlCmd.Parameters.Add("@StatusFulfilled", SqlDbType.VarChar).Value = GeneralManager.GetRequestItemStatusFulfilled
            sqlCmd.Parameters.Add("@Request_Category_Item_Common", SqlDbType.VarChar).Value = GeneralManager.GetRequestITAdminCSItem
            sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)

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
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Item_SysNo")).Equals(DBNull.Value)) Then
                    objRequestItem.BankToken_SysNo = sqlReader.GetString(sqlReader.GetOrdinal("Item_SysNo"))
                End If
                'If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Request_RefNo")).Equals(DBNull.Value)) Then
                '  objRequestItem.Request_RefNo = sqlReader.GetString(sqlReader.GetOrdinal("Request_RefNo"))
                'End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Item_Code")).Equals(DBNull.Value)) Then
                    objRequestItem.Item_Code = sqlReader.GetString(sqlReader.GetOrdinal("Item_Code"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Item_Desc")).Equals(DBNull.Value)) Then
                    objRequestItem.Item_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Item_Desc"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ItemCategory_Code")).Equals(DBNull.Value)) Then
                    objRequestItem.ItemCategory_Code = sqlReader.GetString(sqlReader.GetOrdinal("ItemCategory_Code"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ItemCategory_Desc")).Equals(DBNull.Value)) Then
                    objRequestItem.ItemCategory_Desc = sqlReader.GetString(sqlReader.GetOrdinal("ItemCategory_Desc"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Item_Info")).Equals(DBNull.Value)) Then
                    objRequestItem.Item_Info = sqlReader.GetString(sqlReader.GetOrdinal("Item_Info"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Quantity")).Equals(DBNull.Value)) Then
                    objRequestItem.Quantity = sqlReader.GetValue(sqlReader.GetOrdinal("Quantity"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Status")).Equals(DBNull.Value)) Then
                    objRequestItem.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Status_Desc")).Equals(DBNull.Value)) Then
                    objRequestItem.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Status_Desc"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ItemProvider_Code")).Equals(DBNull.Value)) Then
                    objRequestItem.ItemProvider_Code = sqlReader.GetString(sqlReader.GetOrdinal("ItemProvider_Code"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ItemProvider_Desc")).Equals(DBNull.Value)) Then
                    objRequestItem.ItemProvider_Desc = sqlReader.GetString(sqlReader.GetOrdinal("ItemProvider_Desc"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Emp_ID")).Equals(DBNull.Value)) Then
                    objRequestItem.Employee_ID = sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Emp_Name")).Equals(DBNull.Value)) Then
                    objRequestItem.Employee_Name = sqlReader.GetString(sqlReader.GetOrdinal("Emp_Name"))
                End If
                If (sqlReader.GetValue(sqlReader.GetOrdinal("Update_Date")).Equals(DBNull.Value)) Then
                    objRequestItem.LastUpdated_Date = ""
                Else
                    objRequestItem.LastUpdated_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Update_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
                End If

                If (sqlReader.GetValue(sqlReader.GetOrdinal("Issued_Date")).Equals(DBNull.Value)) Then
                    objRequestItem.Issued_Date = ""
                Else
                    objRequestItem.Issued_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Issued_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
                End If

                If (sqlReader.GetValue(sqlReader.GetOrdinal("Return_Date")).Equals(DBNull.Value)) Then
                    objRequestItem.Return_Date = ""
                Else
                    objRequestItem.Return_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Return_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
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
#End Region


End Class
