Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic


Public Class HandoverItemDB

#Region "Private Functions"

    Private Shared Function GetHandoverItemTableSortBy(ByVal rStrSort As String) As String
        '-----------------------------------------------------------------------------------------
        '---  1. This section sets sorting setting for Server List.                             ---
        '-----------------------------------------------------------------------------------------
        Select Case LCase(rStrSort)
            Case "handover_refno"
                Return "a.Handover_RefNo"
            Case "handover_refno desc"
                Return "a.Handover_RefNo Desc"
            Case "creation_date"
                Return "a.Creation_Date"
            Case "creation_date desc"
                Return "a.Creation_Date Desc"
            Case "request_refno"
                Return "b.Request_RefNo"
            Case "request_refno desc"
                Return "b.Request_RefNo Desc"
            Case "employee_id"
                Return "c.Emp_ID"
            Case "employee_id desc"
                Return "c.Emp_ID Desc"
            Case "employee_name"
                Return "c.Emp_Name"
            Case "employee_name desc"
                Return "c.Emp_Name Desc"
            Case "reportingto_name"
                Return "d.Emp_Name"
            Case "reportingto_name desc"
                Return "d.Emp_Name Desc"
            Case "hod_name"
                Return "e.Emp_Name"
            Case "hod_name desc"
                Return "e.Emp_Name Desc"
            Case "status_desc"
                Return "g.Description"
            Case "status_desc desc"
                Return "g.Description Desc"
            Case Else
                Return "a.Creation_Date desc"
        End Select

    End Function

    Private Shared Function GetHandoverItemDetailTableSortBy(ByVal rStrSort As String) As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section sets sorting setting for Server List.                             ---
        '-----------------------------------------------------------------------------------------
        Select Case LCase(rStrSort)
            Case "sequence"
                Return "a.Sequence"
            Case "sequence desc"
                Return "a.Sequence Desc"
            Case "item_description"
                Return "a.Item_Description"
            Case "item_description desc"
                Return "a.Item_Description Desc"
            Case "quantity"
                Return "a.Quantity"
            Case "quantity desc"
                Return "a.Quantity Desc"
            Case "itemdetail_status_desc"
                Return "b.Description"
            Case "itemdetail_status_desc desc"
                Return "b.Description Desc"
            Case "status_date"
                Return "a.Status_Date"
            Case "status_date desc"
                Return "a.Status_Date Desc"
            Case "remark"
                Return "a.Remark"
            Case "remark desc"
                Return "a.Remark Desc"
            Case Else
                Return "a.Sequence"
        End Select

    End Function

#End Region

#Region "Public Functions (Handover Item Head)"

    Public Shared Function GetHandoverItem(ByVal rStrCompanyCode As String, ByVal rStrHandoverSysNo As String, ByRef rObjMessage As MessageObject) As HandoverItem

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a Handover Item record                                     ---
        '-----------------------------------------------------------------------------------------

        Dim objHandoverItem As HandoverItem = Nothing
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
            strSQL = strSQL & "Select a.Company_Code, a.Handover_SysNo, a.Handover_RefNo, "
            strSQL = strSQL & "       a.Request_SysNo, b.Request_RefNo, c.Emp_ID, c.Emp_Name, "
            strSQL = strSQL & "       a.ItemProvider_Code, f.Description as ItemProvider_Desc,  "
            strSQL = strSQL & "       a.Status, g.Description as Status_Desc, a.ItemRequired_Date, a.PurchaseFormPrinted_Date, "
            strSQL = strSQL & "       a.Created_By, a.Creation_Date, a.LastUpdated_By, a.LastUpdated_Date "
            strSQL = strSQL & "From   Handover_Item_Head As a "
            strSQL = strSQL & "         Left Join Request_Item_Head As b            On a.Company_Code = b.Company_Code And a.Request_SysNo = b.Request_SysNo "
            strSQL = strSQL & "         Left Join Employee_Head As c                On a.Company_Code = c.Company_Code And b.Emp_ID = c.Emp_ID"
            strSQL = strSQL & "         Left Join SYS_ItemProvider As f             On a.Company_Code = f.Company_Code And a.ItemProvider_Code = f.Code and f.Culture_Code = @culture_code "
            strSQL = strSQL & "         Left Join SYS_HandoverItemHeadStatus As g   On a.Company_Code = g.Company_Code And a.Status = g.Code and g.Culture_Code = @culture_code "
            strSQL = strSQL & "Where  (a.Company_Code   = @company_code) "
            strSQL = strSQL & "And    (a.Handover_SysNo  = @handover_sysno) "
            If Not String.IsNullOrEmpty(GeneralManager.GetCurrentUserID) Then 'checking for ITHOD email approval
                strSQL = strSQL & "And    (a.ItemProvider_Code In "
                strSQL = strSQL & "            (Select ItemProvider_Code From User_ItemProvider "
                strSQL = strSQL & "               Where Company_Code  = a.Company_Code "
                strSQL = strSQL & "               And   User_ID       = @user_id) ) "
            End If
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rStrCompanyCode
            sqlCmd.Parameters.Add("@handover_sysno", SqlDbType.VarChar).Value = rStrHandoverSysNo
            sqlCmd.Parameters.Add("@user_id", SqlDbType.VarChar).Value = GeneralManager.GetCurrentUserID
            sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)


            Using AppMonLogging.StepWithProfiler("HandoverManager", "GetHandoverItem", sqlCmd.Parameters, sqlCmd.CommandText)
                sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)
            End Using


            While sqlReader.Read()
                objHandoverItem = New HandoverItem()
                objHandoverItem.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objHandoverItem.Handover_SysNo = sqlReader.GetString(sqlReader.GetOrdinal("Handover_SysNo"))
                objHandoverItem.Handover_RefNo = sqlReader.GetString(sqlReader.GetOrdinal("Handover_RefNo"))
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Request_SysNo")).Equals(DBNull.Value)) Then
                    objHandoverItem.Request_SysNo = sqlReader.GetString(sqlReader.GetOrdinal("Request_SysNo"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Request_RefNo")).Equals(DBNull.Value)) Then
                    objHandoverItem.Request_RefNo = sqlReader.GetString(sqlReader.GetOrdinal("Request_RefNo"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Emp_ID")).Equals(DBNull.Value)) Then
                    objHandoverItem.Employee_ID = sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Emp_Name")).Equals(DBNull.Value)) Then
                    objHandoverItem.Employee_Name = sqlReader.GetString(sqlReader.GetOrdinal("Emp_Name"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ItemProvider_Code")).Equals(DBNull.Value)) Then
                    objHandoverItem.ItemProvider_Code = sqlReader.GetString(sqlReader.GetOrdinal("ItemProvider_Code"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ItemProvider_Desc")).Equals(DBNull.Value)) Then
                    objHandoverItem.ItemProvider_Desc = sqlReader.GetString(sqlReader.GetOrdinal("ItemProvider_Desc"))
                End If
                objHandoverItem.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Status_Desc")).Equals(DBNull.Value)) Then
                    objHandoverItem.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Status_Desc"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ItemRequired_Date")).Equals(DBNull.Value)) Then
                    objHandoverItem.ItemRequired_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("ItemRequired_Date")).ToString(GeneralManager.GetDateTimeEntryFormatConfig)
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("PurchaseFormPrinted_Date")).Equals(DBNull.Value)) Then
                    objHandoverItem.PurchaseFormPrinted_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("PurchaseFormPrinted_Date")).ToString(GeneralManager.GetDateTimeEntryFormatConfig)
                End If
                objHandoverItem.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
                If (sqlReader.GetValue(sqlReader.GetOrdinal("Creation_Date")).Equals(DBNull.Value)) Then
                    objHandoverItem.Creation_Date = ""
                Else
                    objHandoverItem.Creation_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
                End If
                objHandoverItem.LastUpdated_By = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
                If (sqlReader.GetValue(sqlReader.GetOrdinal("LastUpdated_Date")).Equals(DBNull.Value)) Then
                    objHandoverItem.LastUpdated_Date = ""
                Else
                    objHandoverItem.LastUpdated_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("LastUpdated_Date")), GeneralManager.GetDateTimeReadOnlyFormatConfig)
                End If
                objHandoverItem.Section_ID = HandoverItemManager.GetHandoverItemObjectProperty().Section_ID
            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingHandoverItem"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return objHandoverItem

    End Function

    Public Shared Function GetHandoverItems(ByVal rStrCompanyCode As String, ByVal rStrEmployeeID As String, ByVal rStrEmployeeName As String,
                                            ByVal rStrReportingToName As String, ByVal rStrHODName As String,
                                            ByVal rStrHandoverRefNo As String, ByVal rStrRequestRefNo As String, ByVal rStrItemProvider As String,
                                            ByVal rStrDateFrom As String, ByVal rStrDateTo As String,
                                            ByVal rStrStatus As String, ByVal rStrItemStatus As String, ByVal rStrUserID As String,
                                            ByVal rStrSort As String, ByRef rObjMessage As MessageObject) As List(Of HandoverItem)

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds Handover Item records.                                     ---
        '-----------------------------------------------------------------------------------------
        Dim lstHandoverItems As List(Of HandoverItem) = New List(Of HandoverItem)
        Dim objHandoverItem As HandoverItem = Nothing
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim strSQL As String = ""

        'Dim blnFlag As Boolean
        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try



            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = <string>
       Select Row_Number() Over(Partition By a.Company_Code, a.Handover_SysNo Order By (isnull(a.sequence,1)) ) RowNo, a.* from
             (select distinct a.Company_Code, a.Handover_SysNo, a.Handover_RefNo, b.Request_RefNo, 
             c.Emp_ID, c.Emp_Name, d.Emp_Name as ReportingTo_Name, e.Emp_Name as HOD_Name, 
             a.ItemProvider_Code, f.Description as ItemProvider_Desc, 
             a.Status, g.Description as Status_Desc, a.ItemRequired_Date, a.PurchaseFormPrinted_Date, 
             a.Created_By, a.Creation_Date, a.LastUpdated_By, a.LastUpdated_Date, 
             h.Sequence,h.Item_Code, h.Item_Description + ISNULL(' - ' + k.Description, '') AS Item_Description, h.Quantity,
             i.description HandoverItemDetail_Status, h.Status_Date as HandoverItemDetail_Status_Date  ,b.Request_SysNo, r.Type as [BankToken_Type],h.HandoverItemDetail_Status as [HandoverItemDetail_Status_Code]
      From   Handover_Item_Head As a 
               Left Join Request_Item_Head As b            On a.Company_Code = b.Company_Code And a.Request_SysNo = b.Request_SysNo 
               Left Join Employee_Head As c                On a.Company_Code = c.Company_Code And b.Emp_ID = c.Emp_ID
               Left Join Employee_Head As d                On a.Company_Code = d.Company_Code And c.Reporting_To = d.Emp_ID 
               Left Join Employee_Head As e                On a.Company_Code = e.Company_Code And c.HOD_ID = e.Emp_ID 
               Left Join SYS_ItemProvider As f             On a.Company_Code = f.Company_Code And a.ItemProvider_Code = f.Code and f.Culture_Code = @culture_code 
               Left Join SYS_HandoverItemHeadStatus As g   On a.Company_Code = g.Company_Code And a.Status = g.Code and g.Culture_Code = @culture_code 
               LEFT JOIN Handover_Item_Detail h	          On a.Company_Code = h.Company_Code AND h.Handover_SysNo = a.Handover_SysNo 
               LEFT JOIN Request_Item_BankToken r on a.Company_Code = r.Company_Code and a.Request_SysNo = r.Request_SysNo  and h.Item_SysNo = r.Item_SysNo
               LEFT JOIN SYS_HandoverItemDetailStatus i 	  On a.Company_Code = i.Company_Code AND h.HandoverItemDetail_Status = i.code and i.Culture_Code = @culture_code 
               LEFT JOIN Item_BankToken_Head j ON a.Company_Code = j.Company_Code AND h.Item_SysNo = j.BankToken_SysNo
               LEFT JOIN Master_BankTokenEntityGroup k ON a.Company_Code = k.Company_Code AND j.EntityGroup_Code = k.Code
     
      Where  (a.Company_Code             = @company_code) 
      And    (c.Emp_ID                   Like '%' +RTRIM(@emp_id)+ '%' Or @emp_id Is Null) 
      And    (c.Emp_Name                 Like '%' +RTRIM(@emp_name)+ '%' Or @emp_name Is Null) 
      And    (d.Emp_Name                 Like '%' +RTRIM(@reportingto_name)+ '%' Or @reportingto_name Is Null) 
      And    (e.Emp_Name                 Like '%' +RTRIM(@hod_name)+ '%' Or @hod_name Is Null) 
      And    (a.Handover_RefNo           Like '%' +RTRIM(@handover_refno)+ '%' Or @handover_refno Is Null) 
      And    (b.Request_RefNo            Like '%' +RTRIM(@request_refno)+ '%'  Or @request_refno Is Null) 
      And    (a.ItemProvider_Code        = @itemprovider_code Or @itemprovider_code Is Null) 
      And    (a.Creation_Date            >= @date_from Or @date_from Is Null) 
      And    (a.Creation_Date            &lt;= @date_to Or @date_to Is Null) 
      And    (a.Status                   = @status Or @status Is Null) 
      And    (h.HandoverItemDetail_Status  = @ItemDetailStatus Or @ItemDetailStatus Is Null) 
                 </string>.Value()
            If Not String.IsNullOrEmpty(rStrUserID) Then
                strSQL = strSQL & "And    (a.ItemProvider_Code In "
                strSQL = strSQL & "            (Select ItemProvider_Code From User_ItemProvider "
                strSQL = strSQL & "               Where Company_Code  = a.Company_Code "
                strSQL = strSQL & "               And   User_ID       = @user_id) ) "
            End If
            strSQL = strSQL & ")a Order by  " & GetHandoverItemTableSortBy(rStrSort)

            '------------------------------------------------------------------------------------------------
            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()

            sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rStrCompanyCode
            sqlCmd.Parameters.Add("@emp_id", SqlDbType.VarChar).Value = IIf(String.IsNullOrEmpty(rStrEmployeeID), DBNull.Value, rStrEmployeeID)
            sqlCmd.Parameters.AddWithValue("@emp_name", IIf(String.IsNullOrEmpty(rStrEmployeeName), DBNull.Value, rStrEmployeeName))
            sqlCmd.Parameters.AddWithValue("@reportingto_name", IIf(String.IsNullOrEmpty(rStrReportingToName), DBNull.Value, rStrReportingToName))
            sqlCmd.Parameters.AddWithValue("@hod_name", IIf(String.IsNullOrEmpty(rStrHODName), DBNull.Value, rStrHODName))
            sqlCmd.Parameters.Add("@handover_refno", SqlDbType.VarChar).Value = IIf(String.IsNullOrEmpty(rStrHandoverRefNo), DBNull.Value, rStrHandoverRefNo)
            sqlCmd.Parameters.Add("@request_refno", SqlDbType.VarChar).Value = IIf(String.IsNullOrEmpty(rStrRequestRefNo), DBNull.Value, rStrRequestRefNo)
            sqlCmd.Parameters.Add("@itemprovider_code", SqlDbType.VarChar).Value = IIf(String.IsNullOrEmpty(rStrItemProvider), DBNull.Value, rStrItemProvider)
            sqlCmd.Parameters.AddWithValue("@date_from", IIf(String.IsNullOrEmpty(rStrDateFrom), DBNull.Value, rStrDateFrom))
            sqlCmd.Parameters.AddWithValue("@date_to", IIf(String.IsNullOrEmpty(rStrDateTo), DBNull.Value, rStrDateTo))
            sqlCmd.Parameters.Add("@status", SqlDbType.VarChar).Value = IIf(String.IsNullOrEmpty(rStrStatus), DBNull.Value, rStrStatus)
            sqlCmd.Parameters.Add("@ItemDetailStatus", SqlDbType.VarChar).Value = IIf(String.IsNullOrEmpty(rStrItemStatus), DBNull.Value, rStrItemStatus)
            sqlCmd.Parameters.Add("@user_id", SqlDbType.VarChar).Value = IIf(String.IsNullOrEmpty(rStrUserID), GeneralManager.GetCurrentUserID, rStrUserID)
            sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)

            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)


            While sqlReader.Read()

                objHandoverItem = New HandoverItem()
                objHandoverItem.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("RowNo")).Equals(DBNull.Value)) Then
                    objHandoverItem.Sequence = sqlReader.GetValue(sqlReader.GetOrdinal("RowNo"))
                End If


                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Handover_SysNo")).Equals(DBNull.Value)) Then
                    objHandoverItem.Handover_SysNo_hidden = sqlReader.GetString(sqlReader.GetOrdinal("Handover_SysNo"))
                End If

                If objHandoverItem.Sequence = "1" Then
                    If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Handover_SysNo")).Equals(DBNull.Value)) Then
                        objHandoverItem.Handover_SysNo = sqlReader.GetString(sqlReader.GetOrdinal("Handover_SysNo"))
                    End If
                    If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Handover_RefNo")).Equals(DBNull.Value)) Then
                        objHandoverItem.Handover_RefNo = sqlReader.GetString(sqlReader.GetOrdinal("Handover_RefNo"))
                    End If
                    If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Request_RefNo")).Equals(DBNull.Value)) Then
                        objHandoverItem.Request_RefNo = sqlReader.GetString(sqlReader.GetOrdinal("Request_RefNo"))
                    End If
                    If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Emp_ID")).Equals(DBNull.Value)) Then
                        objHandoverItem.Employee_ID = sqlReader.GetString(sqlReader.GetOrdinal("Emp_ID"))
                    End If
                    If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Emp_Name")).Equals(DBNull.Value)) Then
                        objHandoverItem.Employee_Name = sqlReader.GetString(sqlReader.GetOrdinal("Emp_Name"))
                    End If
                    If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ReportingTo_Name")).Equals(DBNull.Value)) Then
                        objHandoverItem.ReportingTo_Name = sqlReader.GetString(sqlReader.GetOrdinal("ReportingTo_Name"))
                    End If
                    If Not (sqlReader.GetValue(sqlReader.GetOrdinal("HOD_Name")).Equals(DBNull.Value)) Then
                        objHandoverItem.HOD_Name = sqlReader.GetString(sqlReader.GetOrdinal("HOD_Name"))
                    End If
                    If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ItemProvider_Desc")).Equals(DBNull.Value)) Then
                        objHandoverItem.ItemProvider_Desc = sqlReader.GetString(sqlReader.GetOrdinal("ItemProvider_Desc"))
                    End If
                    If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Status")).Equals(DBNull.Value)) Then
                        objHandoverItem.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
                    End If
                    If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Status_Desc")).Equals(DBNull.Value)) Then
                        objHandoverItem.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Status_Desc"))
                    End If
                    If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ItemRequired_Date")).Equals(DBNull.Value)) Then
                        objHandoverItem.ItemRequired_Date = sqlReader.GetValue(sqlReader.GetOrdinal("ItemRequired_Date"))
                    End If
                    If Not (sqlReader.GetValue(sqlReader.GetOrdinal("PurchaseFormPrinted_Date")).Equals(DBNull.Value)) Then
                        objHandoverItem.PurchaseFormPrinted_Date = sqlReader.GetValue(sqlReader.GetOrdinal("PurchaseFormPrinted_Date"))
                    End If
                    If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Created_By")).Equals(DBNull.Value)) Then
                        objHandoverItem.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
                    End If
                    If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Creation_Date")).Equals(DBNull.Value)) Then
                        objHandoverItem.Creation_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
                    End If
                    If Not (sqlReader.GetValue(sqlReader.GetOrdinal("LastUpdated_By")).Equals(DBNull.Value)) Then
                        objHandoverItem.LastUpdated_By = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
                    End If
                    If Not (sqlReader.GetValue(sqlReader.GetOrdinal("LastUpdated_Date")).Equals(DBNull.Value)) Then
                        objHandoverItem.LastUpdated_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("LastUpdated_Date")), GeneralManager.GetDateTimeReadOnlyFormatConfig)
                    End If

                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Item_Code")).Equals(DBNull.Value)) Then
                    objHandoverItem.Item_Code = sqlReader.GetString(sqlReader.GetOrdinal("Item_Code"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Item_Description")).Equals(DBNull.Value)) Then
                    objHandoverItem.Item_Description = sqlReader.GetString(sqlReader.GetOrdinal("Item_Description"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Quantity")).Equals(DBNull.Value)) Then
                    objHandoverItem.Quantity = sqlReader.GetInt32(sqlReader.GetOrdinal("Quantity"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("HandoverItemDetail_Status")).Equals(DBNull.Value)) Then
                    objHandoverItem.ItemDetail_Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("HandoverItemDetail_Status"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("HandoverItemDetail_Status_Code")).Equals(DBNull.Value)) Then
                    objHandoverItem.ItemDetail_Status = sqlReader.GetString(sqlReader.GetOrdinal("HandoverItemDetail_Status_Code"))
                End If

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("HandoverItemDetail_Status_Date")).Equals(DBNull.Value)) Then
                    objHandoverItem.Status_Date = Format(sqlReader.GetDateTime(sqlReader.GetOrdinal("HandoverItemDetail_Status_Date")), GeneralManager.GetDateTimeEntryFormatConfig)
                End If

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Request_SysNo")).Equals(DBNull.Value)) Then
                    objHandoverItem.Request_SysNo = sqlReader.GetString(sqlReader.GetOrdinal("Request_SysNo"))
                End If

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ItemProvider_Code")).Equals(DBNull.Value)) Then
                    objHandoverItem.ItemProvider_Code = sqlReader.GetString(sqlReader.GetOrdinal("ItemProvider_Code"))
                End If

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("BankToken_Type")).Equals(DBNull.Value)) Then
                    objHandoverItem.BankToken_Type = sqlReader.GetString(sqlReader.GetOrdinal("BankToken_Type"))
                End If

                lstHandoverItems.Add(objHandoverItem)

            End While
            sqlReader.Close()



        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingHandoverItems"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return lstHandoverItems

    End Function

    Public Shared Function GetHandoverList(ByVal rStrCompanyCode As String, ByVal rStrItemSysNo As String, ByVal rStrSort As String, ByRef rObjMessage As MessageObject) As DataSet
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""
        Dim sqlDa As SqlDataAdapter
        Dim objDs As DataSet = New DataSet()

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()
        Try
            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            If String.IsNullOrEmpty(rStrSort) Then rStrSort = "Status_Date"

            '------------------------------------------------------------------------------------------------
            strSQL = <string>
                select * from (
                select b.Status_Date, e.Description, d.Emp_ID, d.Emp_Name, a.Handover_RefNo, a.Handover_SysNo, b.HandoverItemDetail_Status 
                  from Handover_Item_Head a
	                  join Handover_Item_Detail b on a.Company_Code=b.Company_Code and a.Handover_SysNo=b.Handover_SysNo
	                  join Request_Item_Head c on a.Company_Code=c.Company_Code and a.Request_SysNo=c.Request_SysNo
	                  join Employee_Head d on c.Emp_ID = d.Emp_ID
	                  join SYS_HandoverItemDetailStatus e on b.HandoverItemDetail_Status = e.Code and e.Culture_Code = @culture_code 
                  where a.Company_Code = @company_code
	                  and b.Item_SysNo = @item_sysno
                    and a.Status &lt;&gt; 'I'
                ) x order by 
               </string>.Value() & rStrSort
            '------------------------------------------------------------------------------------------------


            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@item_sysno", rStrItemSysNo)
            sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)

            sqlDa = New SqlDataAdapter(sqlCmd)
            sqlDa.Fill(objDs)


        Catch ex As Exception
            rObjMessage.MsgCode = "GettingHandoverItemCreationLastUpdated"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.Message
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return objDs
    End Function

    Public Shared Function GetHandoverItemCreationLastUpdated(ByVal rStrCompanyCode As String, ByVal rStrHandoverSysNo As String, ByRef rObjMessage As MessageObject) As HandoverItem

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds handover item head audit information.                      ---
        '-----------------------------------------------------------------------------------------

        Dim objHandoverItem As HandoverItem = Nothing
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
            strSQL = strSQL & "From   Handover_Item_Head as a "
            strSQL = strSQL & "         Left Join User_Head as b on a.Created_By     = b.User_ID and a.Company_code = b.Company_Code "
            strSQL = strSQL & "         Left Join User_Head as c on a.LastUpdated_By = c.User_ID and a.Company_code = c.Company_Code "
            strSQL = strSQL & "Where  (a.Company_Code = @company_code) "
            strSQL = strSQL & "And    (a.Handover_SysNo = @handover_sysno) "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@handover_sysno", rStrHandoverSysNo)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objHandoverItem = New HandoverItem()
                objHandoverItem.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
                objHandoverItem.Creation_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date"))
                objHandoverItem.LastUpdated_By = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
                objHandoverItem.LastUpdated_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("LastUpdated_Date"))

                If (sqlReader.GetValue(sqlReader.GetOrdinal("xCreation_By_Name")).Equals(DBNull.Value)) Then
                    objHandoverItem.Created_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
                Else
                    objHandoverItem.Created_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("xCreation_By_Name"))
                End If

                If (sqlReader.GetValue(sqlReader.GetOrdinal("xLastUpdated_By_Name")).Equals(DBNull.Value)) Then
                    objHandoverItem.LastUpdated_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
                Else
                    objHandoverItem.LastUpdated_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("xLastUpdated_By_Name"))
                End If

            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingHandoverItemCreationLastUpdated"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return objHandoverItem

    End Function

    Public Shared Sub InsertUpdateHandoverItem(ByVal rObjHandoverItem As HandoverItem, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section insert / update Handover Item record(s)                          ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""
        Dim conSQLLocked As SqlConnection
        Dim sqlCmdLocked As SqlCommand
        Dim sqlReaderLocked As SqlDataReader

        Dim strPrefix As String = ""
        Dim lngLastReadyNumber As Long = 0
        Dim strSuffix As String = ""
        Dim strFormat As String = ""
        Dim objHandoverHistory As HandoverItem = Nothing
        Dim intI As Integer
        Dim blnflag As Boolean = False
        Dim lstHandoverItemDetail As List(Of HandoverItem)

        Dim blnHistory As Boolean = False
        Dim blnHandoverForm As Boolean = False
        Dim blnPurchaseForm As Boolean = False
        Dim blnRequestFulfilled As Boolean = False

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()
        Dim trnSQL = conSQL.BeginTransaction()

        Dim intCount As Integer

        conSQLLocked = New SqlConnection(GeneralManager.GetConnectionString)
        conSQLLocked.Open()
        Dim trnSQLLocked = conSQLLocked.BeginTransaction(GeneralManager.GetIsolationLevelLocked)

        Try
            '--------------------------------------------------------------------------------------------------
            '--- Begin Generate New Handover SysNo and RefNo
            '--------------------------------------------------------------------------------------------------
            If (rObjHandoverItem.Action = "INSERT") Then

                '--- Begin Handover SysNo
                '------------------------------------------------------------------------------------------------
                sqlCmdLocked = New SqlCommand()
                sqlCmdLocked.Connection = conSQLLocked
                sqlCmdLocked.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
                sqlCmdLocked.Transaction = trnSQLLocked

                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Update SYS_AutoNumberHandoverItemHead "
                strSQL = strSQL & "Set    LastReadyNumber = LastReadyNumber + 1 "
                strSQL = strSQL & "Where  Company_Code    = @company_code "
                '------------------------------------------------------------------------------------------------

                sqlCmdLocked.CommandText = strSQL
                sqlCmdLocked.Parameters.Clear()
                sqlCmdLocked.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rObjHandoverItem.Company_Code

                sqlCmdLocked.ExecuteNonQuery()

                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Select * "
                strSQL = strSQL & "From   SYS_AutoNumberHandoverItemHead "
                strSQL = strSQL & "Where  Company_Code = @company_code "
                '------------------------------------------------------------------------------------------------

                sqlCmdLocked.CommandText = strSQL
                sqlCmdLocked.Parameters.Clear()
                sqlCmdLocked.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rObjHandoverItem.Company_Code

                If trnSQLLocked Is Nothing Then
                    sqlReaderLocked = sqlCmdLocked.ExecuteReader(CommandBehavior.CloseConnection)
                Else
                    sqlReaderLocked = sqlCmdLocked.ExecuteReader(CommandBehavior.Default)
                End If

                While sqlReaderLocked.Read()
                    If Not (sqlReaderLocked.GetValue(sqlReaderLocked.GetOrdinal("Prefix")).Equals(DBNull.Value)) Then
                        strPrefix = sqlReaderLocked.GetString(sqlReaderLocked.GetOrdinal("Prefix"))
                    End If
                    lngLastReadyNumber = sqlReaderLocked.GetInt64(sqlReaderLocked.GetOrdinal("LastReadyNumber")) - 1
                    If Not (sqlReaderLocked.GetValue(sqlReaderLocked.GetOrdinal("Suffix")).Equals(DBNull.Value)) Then
                        strSuffix = sqlReaderLocked.GetString(sqlReaderLocked.GetOrdinal("Suffix"))
                    End If
                    If Not (sqlReaderLocked.GetValue(sqlReaderLocked.GetOrdinal("Format")).Equals(DBNull.Value)) Then
                        strFormat = sqlReaderLocked.GetString(sqlReaderLocked.GetOrdinal("Format"))
                    End If
                End While
                sqlReaderLocked.Close()

                rObjHandoverItem.Handover_SysNo = HandoverItemManager.GetAutoHandoverItemID(strPrefix, lngLastReadyNumber, strSuffix, strFormat)
                '------------------------------------------------------------------------------------------------
                '--- End Handover SysNo

                '--- Begin Handover RefNo
                '------------------------------------------------------------------------------------------------
                sqlCmdLocked = New SqlCommand()
                sqlCmdLocked.Connection = conSQLLocked
                sqlCmdLocked.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
                sqlCmdLocked.Transaction = trnSQLLocked

                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Update SYS_AutoNumberRefHandoverItemHead "
                strSQL = strSQL & "Set    LastReadyNumber     = LastReadyNumber + 1 "
                strSQL = strSQL & "Where  Company_Code        = @company_code "
                strSQL = strSQL & "And    Effective_Date      In (Select Max(Effective_Date) From SYS_AutoNumberRefHandoverItemHead Where Company_Code = @company_code And Effective_Date < GetDate()) "
                strSQL = strSQL & "And    ItemProvider_Code   = @itemprovider_code "
                '------------------------------------------------------------------------------------------------

                sqlCmdLocked.CommandText = strSQL
                sqlCmdLocked.Parameters.Clear()
                sqlCmdLocked.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rObjHandoverItem.Company_Code
                sqlCmdLocked.Parameters.Add("@itemprovider_code", SqlDbType.VarChar).Value = rObjHandoverItem.ItemProvider_Code
                sqlCmdLocked.ExecuteNonQuery()

                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Select * "
                strSQL = strSQL & "From   SYS_AutoNumberRefHandoverItemHead "
                strSQL = strSQL & "Where  Company_Code        = @company_code "
                strSQL = strSQL & "And    Effective_Date      In (Select Max(Effective_Date) From SYS_AutoNumberRefHandoverItemHead Where Company_Code = @company_code And Effective_Date < GetDate()) "
                strSQL = strSQL & "And    ItemProvider_Code   = @itemprovider_code "
                '------------------------------------------------------------------------------------------------

                sqlCmdLocked.CommandText = strSQL
                sqlCmdLocked.Parameters.Clear()
                sqlCmdLocked.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rObjHandoverItem.Company_Code
                sqlCmdLocked.Parameters.Add("@itemprovider_code", SqlDbType.VarChar).Value = rObjHandoverItem.ItemProvider_Code

                If trnSQLLocked Is Nothing Then
                    sqlReaderLocked = sqlCmdLocked.ExecuteReader(CommandBehavior.CloseConnection)
                Else
                    sqlReaderLocked = sqlCmdLocked.ExecuteReader(CommandBehavior.Default)
                End If

                While sqlReaderLocked.Read()
                    If Not (sqlReaderLocked.GetValue(sqlReaderLocked.GetOrdinal("Prefix")).Equals(DBNull.Value)) Then
                        strPrefix = sqlReaderLocked.GetString(sqlReaderLocked.GetOrdinal("Prefix"))
                    End If
                    lngLastReadyNumber = sqlReaderLocked.GetInt64(sqlReaderLocked.GetOrdinal("LastReadyNumber")) - 1
                    If Not (sqlReaderLocked.GetValue(sqlReaderLocked.GetOrdinal("Suffix")).Equals(DBNull.Value)) Then
                        strSuffix = sqlReaderLocked.GetString(sqlReaderLocked.GetOrdinal("Suffix"))
                    End If
                    If Not (sqlReaderLocked.GetValue(sqlReaderLocked.GetOrdinal("Format")).Equals(DBNull.Value)) Then
                        strFormat = sqlReaderLocked.GetString(sqlReaderLocked.GetOrdinal("Format"))
                    End If
                End While
                sqlReaderLocked.Close()

                rObjHandoverItem.Handover_RefNo = HandoverItemManager.GetAutoHandoverItemID(strPrefix, lngLastReadyNumber, strSuffix, strFormat)
                '------------------------------------------------------------------------------------------------
                '--- End Handover RefNo
            End If
            '--------------------------------------------------------------------------------------------------
            '--- End Generate New Handover SysNo and RefNo
            '--------------------------------------------------------------------------------------------------


            '--------------------------------------------------------------------------------------------------
            '--- Begin Insert / Update Handover_Item_Head
            '--------------------------------------------------------------------------------------------------
            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL
            sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
            sqlCmd.Transaction = trnSQL




            Using scope As New System.Transactions.TransactionScope()

                If rObjHandoverItem.Action = "INSERT" Then
                    '------------------------------------------------------------------------------------------------
                    strSQL = ""
                    strSQL = strSQL & "Insert Into Handover_Item_Head ( "
                    strSQL = strSQL & "  Company_Code, "
                    strSQL = strSQL & "  Handover_SysNo, "
                    strSQL = strSQL & "  Handover_RefNo, "
                    strSQL = strSQL & "  Request_SysNo, "
                    strSQL = strSQL & "  ItemProvider_Code, "
                    strSQL = strSQL & "  Status, "
                    strSQL = strSQL & "  ItemRequired_Date, "
                    strSQL = strSQL & "  Created_By, "
                    strSQL = strSQL & "  Creation_Date, "
                    strSQL = strSQL & "  LastUpdated_By, "
                    strSQL = strSQL & "  LastUpdated_Date  "
                    strSQL = strSQL & ") Values ( "
                    strSQL = strSQL & "  @company_code, "
                    strSQL = strSQL & "  @Handover_sysno, "
                    strSQL = strSQL & "  @Handover_refno, "
                    strSQL = strSQL & "  @request_sysno, "
                    strSQL = strSQL & "  @itemprovider_code, "
                    strSQL = strSQL & "  @status, "
                    strSQL = strSQL & "  @itemrequired_date, "
                    strSQL = strSQL & "  @created_by, "
                    strSQL = strSQL & "  getdate(), "
                    strSQL = strSQL & "  @lastupdated_by, "
                    strSQL = strSQL & "  getdate()  "
                    strSQL = strSQL & ") "
                    '------------------------------------------------------------------------------------------------
                Else
                    '------------------------------------------------------------------------------------------------
                    strSQL = ""
                    strSQL = strSQL & "Update Handover_Item_Head  "
                    strSQL = strSQL & "Set    Status            = @status, "
                    strSQL = strSQL & "       ItemRequired_Date = @itemrequired_date, "
                    strSQL = strSQL & "       LastUpdated_By    = @lastupdated_by, "
                    strSQL = strSQL & "       LastUpdated_Date  = getdate() "
                    strSQL = strSQL & "Where  Company_Code      = @company_code "
                    strSQL = strSQL & "And    Handover_SysNo    = @Handover_sysno "
                    '------------------------------------------------------------------------------------------------
                End If

                sqlCmd.CommandText = strSQL
                sqlCmd.Parameters.Clear()
                sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rObjHandoverItem.Company_Code
                sqlCmd.Parameters.Add("@handover_sysno", SqlDbType.VarChar).Value = rObjHandoverItem.Handover_SysNo
                sqlCmd.Parameters.AddWithValue("@handover_refno", rObjHandoverItem.Handover_RefNo)
                sqlCmd.Parameters.AddWithValue("@request_sysno", rObjHandoverItem.Request_SysNo)
                sqlCmd.Parameters.AddWithValue("@itemprovider_code", rObjHandoverItem.ItemProvider_Code)
                sqlCmd.Parameters.AddWithValue("@status", rObjHandoverItem.Status)
                sqlCmd.Parameters.AddWithValue("@itemrequired_date", IIf(rObjHandoverItem.ItemRequired_Date = "", DBNull.Value, rObjHandoverItem.ItemRequired_Date))
                sqlCmd.Parameters.AddWithValue("@created_by", rObjHandoverItem.Created_By)
                sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjHandoverItem.LastUpdated_By)


                sqlCmd.ExecuteNonQuery()


                '--------------------------------------------------------------------------------------------------
                '--- End Insert / Update Handover_Item_Head
                '--------------------------------------------------------------------------------------------------

                '--------------------------------------------------------------------------------------------------
                '--- Begin Insert / Update Handover_Item_Detail
                '--------------------------------------------------------------------------------------------------
                lstHandoverItemDetail = rObjHandoverItem.HandoverItem_Detail
                intI = 0
                For Each objHandoverItem As HandoverItem In lstHandoverItemDetail
                    intI = intI + 1
                    '--- Insert / Update Handover_Item_Detail
                    '--------------------------------------------------------------------------------------------------
                    If rObjHandoverItem.Action = "INSERT" Then
                        '------------------------------------------------------------------------------------------------
                        strSQL = ""
                        strSQL = strSQL & "Insert Into Handover_Item_Detail ( "
                        strSQL = strSQL & "  Company_Code, "
                        strSQL = strSQL & "  Handover_SysNo, "
                        strSQL = strSQL & "  Sequence, "
                        strSQL = strSQL & "  Item_Code, "
                        strSQL = strSQL & "  Item_Description, "
                        strSQL = strSQL & "  Item_Remark, "
                        strSQL = strSQL & "  Quantity, "
                        strSQL = strSQL & "  handoverItemDetail_Status, "
                        strSQL = strSQL & "  Status_Date, "
                        strSQL = strSQL & "  Item_SysNo, "
                        strSQL = strSQL & "  Item_Info ,"
                        strSQL = strSQL & "  EntityGroup_Code ,"
                        strSQL = strSQL & "  MobilePlan_SysNo ,"
                        strSQL = strSQL & "  Status_Remark, "
                        strSQL = strSQL & "  isDispose, "
                        strSQL = strSQL & "  Proc_Item_ID, "
                        strSQL = strSQL & "  Proc_PRNo "
                        strSQL = strSQL & ") Values ( "
                        strSQL = strSQL & "  @company_code, "
                        strSQL = strSQL & "  @handover_sysno, "
                        strSQL = strSQL & "  ( Select ISNULL(Max(Sequence),0) + 1 "
                        strSQL = strSQL & "    From   Handover_Item_Detail d "
                        strSQL = strSQL & "    Where  d.Company_Code = @company_code AND Handover_SysNo = @Handover_SysNo ),"
                        strSQL = strSQL & "  @item_code, "
                        strSQL = strSQL & "  @item_description, "
                        strSQL = strSQL & "  @item_remark, "
                        strSQL = strSQL & "  @quantity, "
                        strSQL = strSQL & "  @handoveritemdetail_status, "
                        strSQL = strSQL & "  @status_date, "
                        strSQL = strSQL & "  @Item_SysNo,  "
                        strSQL = strSQL & "  @Item_Info, "
                        strSQL = strSQL & "  @EntityGroup_Code, "
                        strSQL = strSQL & "  @MobilePlan_SysNo, "
                        strSQL = strSQL & "  @status_remark, "
                        strSQL = strSQL & "  @Is_Dispose, "
                        strSQL = strSQL & "  @proc_itemid, "
                        strSQL = strSQL & "  @proc_prno "
                        strSQL = strSQL & ") "
                        '------------------------------------------------------------------------------------------------
                    Else
                        '------------------------------------------------------------------------------------------------
                        strSQL = ""
                        strSQL = strSQL & "Update Handover_Item_Detail  "
                        strSQL = strSQL & "Set    HandoverItemDetail_Status   = @handoveritemdetail_status, "
                        strSQL = strSQL & "       Status_Date                 = @status_date, "
                        strSQL = strSQL & "       Item_SysNo                  = @Item_SysNo, "
                        strSQL = strSQL & "       Item_Info                   = @Item_Info, "
                        strSQL = strSQL & "       Status_Remark               = @Status_remark, "
                        strSQL = strSQL & "       Item_Remark                 = @Item_remark, "
                        strSQL = strSQL & "       isDispose                   = @Is_Dispose, "
                        strSQL = strSQL & "       Proc_Item_ID                = @proc_itemid, "
                        strSQL = strSQL & "       Proc_PRNo                   = @proc_prno "
                        strSQL = strSQL & "Where  Company_Code                = @company_code "
                        strSQL = strSQL & "And    Handover_SysNo              = @handover_sysno "
                        strSQL = strSQL & "And    Sequence                    = @sequence "
                        '------------------------------------------------------------------------------------------------
                    End If

                    sqlCmd.CommandText = strSQL
                    sqlCmd.Parameters.Clear()
                    sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rObjHandoverItem.Company_Code
                    sqlCmd.Parameters.Add("@handover_sysno", SqlDbType.VarChar).Value = rObjHandoverItem.Handover_SysNo
                    sqlCmd.Parameters.Add("@request_sysno", SqlDbType.VarChar).Value = rObjHandoverItem.Request_SysNo
                    sqlCmd.Parameters.AddWithValue("@sequence", objHandoverItem.Sequence)
                    sqlCmd.Parameters.AddWithValue("@item_code", objHandoverItem.Item_Code)
                    sqlCmd.Parameters.AddWithValue("@item_description", objHandoverItem.Item_Description)
                    sqlCmd.Parameters.AddWithValue("@Item_remark", objHandoverItem.Item_Remark)
                    sqlCmd.Parameters.AddWithValue("@quantity", objHandoverItem.Quantity)
                    sqlCmd.Parameters.AddWithValue("@Is_Dispose", objHandoverItem.Is_Dispose)
                    sqlCmd.Parameters.AddWithValue("@handoveritemdetail_status", objHandoverItem.ItemDetail_Status)
                    sqlCmd.Parameters.AddWithValue("@status_date", IIf(objHandoverItem.Status_Date = "", DBNull.Value, objHandoverItem.Status_Date))
                    sqlCmd.Parameters.AddWithValue("@Status_remark", objHandoverItem.Status_Remark)
                    sqlCmd.Parameters.AddWithValue("@Item_Info", IIf(objHandoverItem.Item_Info = "", DBNull.Value, Replace(objHandoverItem.Item_Info, " , ", " <br /> ")))
                    sqlCmd.Parameters.AddWithValue("@Item_SysNo", IIf(objHandoverItem.Item_SysNo = "", DBNull.Value, objHandoverItem.Item_SysNo))
                    sqlCmd.Parameters.AddWithValue("@EntityGroup_Code", IIf(objHandoverItem.Entity_Group_Code = "", DBNull.Value, objHandoverItem.Entity_Group_Code))
                    sqlCmd.Parameters.AddWithValue("@MobilePlan_SysNo", IIf(objHandoverItem.Item_SysNo = "", DBNull.Value, objHandoverItem.MobilePlan_SysNo))
                    sqlCmd.Parameters.AddWithValue("@proc_itemid", IIf(objHandoverItem.Proc_ItemID = "", DBNull.Value, objHandoverItem.Proc_ItemID))
                    sqlCmd.Parameters.AddWithValue("@Proc_PRNo", IIf(objHandoverItem.Proc_PRNo = "", DBNull.Value, objHandoverItem.Proc_PRNo))

                    Using AppMonLogging.StepWithProfiler("HandoverManager", "InsertUpdateHandover_Item_Detail", sqlCmd.Parameters, sqlCmd.CommandText)
                        sqlCmd.ExecuteNonQuery()
                    End Using


                    '--------------------------------------------------------------------------------------------------
                    '--------Handover Item history
                    '------------------------------------------------------------------------------------------------
                    strSQL = ""
                    strSQL = strSQL & " Select 1  "
                    strSQL = strSQL & " From Handover_Item_Detail_History As a "
                    strSQL = strSQL & "     Left Join SYS_HandoverItemDetailStatus As b On a.Company_Code = b.Company_Code And a.HandoverItemDetail_Status = b.Code and b.Culture_Code = @culture_code "
                    strSQL = strSQL & " Where  (a.Company_Code                      = @company_code) "
                    strSQL = strSQL & " And    (a.Handover_SysNo                    = @handover_sysno) "
                    strSQL = strSQL & " And    (a.Sequence                          = @Sequence) "
                    strSQL = strSQL & " And    (a.HandoverItemDetail_Status         = @ItemDetail_Status) "
                    strSQL = strSQL & " And    (a.Item_Remark                       = @Item_Remark) "
                    strSQL = strSQL & " And    (a.Status_Remark                     = @Status_Remark) "
                    strSQL = strSQL & " And    (CAST(a.Status_Date AS DATE)         = @Status_Date) "

                    strSQL = strSQL & "Order by a.creation_Date DESC "
                    '------------------------------------------------------------------------------------------------

                    sqlCmd.CommandText = strSQL
                    sqlCmd.Parameters.Clear()
                    sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rObjHandoverItem.Company_Code
                    sqlCmd.Parameters.Add("@handover_sysno", SqlDbType.VarChar).Value = rObjHandoverItem.Handover_SysNo
                    sqlCmd.Parameters.Add("@Sequence", SqlDbType.VarChar).Value = objHandoverItem.Sequence
                    sqlCmd.Parameters.Add("@ItemDetail_Status", SqlDbType.VarChar).Value = objHandoverItem.ItemDetail_Status
                    sqlCmd.Parameters.Add("@Status_Date", SqlDbType.VarChar).Value = objHandoverItem.Status_Date
                    sqlCmd.Parameters.Add("@Item_Remark", SqlDbType.VarChar).Value = objHandoverItem.Item_Remark
                    sqlCmd.Parameters.Add("@Status_Remark", SqlDbType.VarChar).Value = objHandoverItem.Status_Remark
                    sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)

                    intCount = sqlCmd.ExecuteScalar()

                    blnflag = False


                    If intCount = 0 Then
                        blnHistory = True

                        If objHandoverItem.ItemDetail_Status = GeneralManager.GetHandoverItemDetailStatusIssued _
                          Or objHandoverItem.ItemDetail_Status = GeneralManager.GetHandoverItemDetailStatusDamaged _
                          Or objHandoverItem.ItemDetail_Status = GeneralManager.GetHandoverItemDetailStatusLost _
                          Or objHandoverItem.ItemDetail_Status = GeneralManager.GetHandoverItemDetailStatusCancel _
                          Or objHandoverItem.ItemDetail_Status = GeneralManager.GetHandoverItemDetailStatusReturned Then
                            blnHandoverForm = True
                        End If
                        If objHandoverItem.ItemDetail_Status = GeneralManager.GetHandoverItemDetailStatusPurchasing Then
                            blnPurchaseForm = True
                        End If

                        strSQL = ""
                        strSQL = strSQL & "Insert Into Handover_Item_Detail_History ( "
                        strSQL = strSQL & "  Company_Code, "
                        strSQL = strSQL & "  Handover_SysNo, "
                        strSQL = strSQL & "  Sequence, "
                        strSQL = strSQL & "  Item_Code, "
                        strSQL = strSQL & "  Item_Description, "
                        strSQL = strSQL & "  Item_Remark, "
                        strSQL = strSQL & "  Quantity, "
                        strSQL = strSQL & "  handoverItemDetail_Status, "
                        strSQL = strSQL & "  Status_Date, "
                        strSQL = strSQL & "  Item_SysNo, "
                        strSQL = strSQL & "  Item_Info ,"
                        strSQL = strSQL & "  MobilePlan_SysNo ,"
                        strSQL = strSQL & "  Status_Remark ,"
                        strSQL = strSQL & "  isDispose ,"
                        strSQL = strSQL & "  isDeleted , "
                        strSQL = strSQL & "  Proc_Item_ID , "
                        strSQL = strSQL & "  Proc_PRNo , "
                        strSQL = strSQL & "  created_by, "
                        strSQL = strSQL & "  creation_Date, "
                        strSQL = strSQL & "  LastUpdated_By, "
                        strSQL = strSQL & "  LastUpdated_Date  "
                        strSQL = strSQL & ") "
                        strSQL = strSQL & "  Values ( "
                        strSQL = strSQL & "  @company_code, "
                        strSQL = strSQL & "  @handover_sysno, "
                        strSQL = strSQL & "  CASE WHEN ISNULL(@Sequence,0)>0 THEN @Sequence ELSE ( Select ISNULL(Max(Sequence),0)   "
                        strSQL = strSQL & "    From   Handover_Item_Detail d "
                        strSQL = strSQL & "    Where  d.Company_Code = @company_code AND Handover_SysNo = @Handover_SysNo ) END,"
                        strSQL = strSQL & "  @item_code, "
                        strSQL = strSQL & "  @item_description, "
                        strSQL = strSQL & "  @item_remark, "
                        strSQL = strSQL & "  @quantity, "
                        strSQL = strSQL & "  @handoveritemdetail_status, "
                        strSQL = strSQL & "  @status_date, "
                        strSQL = strSQL & "  @Item_SysNo,  "
                        strSQL = strSQL & "  @Item_Info, "
                        strSQL = strSQL & "  @MobilePlan_SysNo, "
                        strSQL = strSQL & "  @status_remark, "
                        strSQL = strSQL & "  @is_dispose, "
                        strSQL = strSQL & "  @No_code , "
                        strSQL = strSQL & "  @proc_itemid , "
                        strSQL = strSQL & "  @proc_prno , "
                        strSQL = strSQL & "  @created_by, "
                        strSQL = strSQL & "  getdate(), "
                        strSQL = strSQL & "  @created_by, "
                        strSQL = strSQL & "  getdate()  "
                        strSQL = strSQL & ") "
                        '------------------------------------------------------------------------------------------------

                        sqlCmd.CommandText = strSQL
                        sqlCmd.Parameters.Clear()
                        sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rObjHandoverItem.Company_Code
                        sqlCmd.Parameters.Add("@handover_sysno", SqlDbType.VarChar).Value = rObjHandoverItem.Handover_SysNo
                        sqlCmd.Parameters.Add("@request_sysno", SqlDbType.VarChar).Value = rObjHandoverItem.Request_SysNo
                        sqlCmd.Parameters.AddWithValue("@sequence", objHandoverItem.Sequence)
                        sqlCmd.Parameters.AddWithValue("@item_code", objHandoverItem.Item_Code)
                        sqlCmd.Parameters.AddWithValue("@item_description", objHandoverItem.Item_Description)
                        sqlCmd.Parameters.AddWithValue("@Item_remark", objHandoverItem.Item_Remark)
                        sqlCmd.Parameters.AddWithValue("@quantity", objHandoverItem.Quantity)
                        sqlCmd.Parameters.AddWithValue("@handoveritemdetail_status", objHandoverItem.ItemDetail_Status)
                        sqlCmd.Parameters.AddWithValue("@status_date", IIf(objHandoverItem.Status_Date = "", DBNull.Value, objHandoverItem.Status_Date))
                        sqlCmd.Parameters.AddWithValue("@Status_remark", objHandoverItem.Status_Remark)
                        sqlCmd.Parameters.AddWithValue("@is_dispose", objHandoverItem.Is_Dispose)
                        sqlCmd.Parameters.AddWithValue("@Item_Info", IIf(objHandoverItem.Item_Info = "", DBNull.Value, Replace(objHandoverItem.Item_Info, " , ", " <br /> ")))
                        sqlCmd.Parameters.AddWithValue("@Item_SysNo", IIf(objHandoverItem.Item_SysNo = "", DBNull.Value, objHandoverItem.Item_SysNo))
                        sqlCmd.Parameters.AddWithValue("@MobilePlan_SysNo", IIf(objHandoverItem.Item_SysNo = "", DBNull.Value, objHandoverItem.MobilePlan_SysNo))
                        sqlCmd.Parameters.AddWithValue("@No_code", GeneralManager.GetNoCode)
                        sqlCmd.Parameters.AddWithValue("@created_by", If(rObjHandoverItem.LastUpdated_By = "", rObjHandoverItem.Created_By, rObjHandoverItem.LastUpdated_By))
                        sqlCmd.Parameters.AddWithValue("@proc_itemid", rObjHandoverItem.Proc_ItemID)
                        sqlCmd.Parameters.AddWithValue("@proc_prno", rObjHandoverItem.Proc_PRNo)

                        Using AppMonLogging.StepWithProfiler("HandoverManager", "insert_Handover_Item_Detail_History", sqlCmd.Parameters, sqlCmd.CommandText)
                            intCount = sqlCmd.ExecuteScalar()
                        End Using



                        '--------------------------------------------------------------------------------------------------

                    End If

                    '--- Update Item Mobile Phone
                    '--------------------------------------------------------------------------------------------------
                    If objHandoverItem.Item_Code = GeneralManager.GetItemMobilePhone Then
                        strSQL = ""
                        strSQL = strSQL & "Update Item_MobilePhone_Head    "
                        strSQL = strSQL & "Set    Status                      = @status, "
                        If objHandoverItem.ItemDetail_Status = GeneralManager.GetHandoverItemDetailStatusIssued Then
                            strSQL = strSQL & "     Location                    = 'Item Issued to ' + @Issuedto + ' on ' + format(getdate(),'dd-MM-yyyy'), "
                        ElseIf objHandoverItem.ItemDetail_Status = GeneralManager.GetHandoverItemDetailStatusLost Then
                            strSQL = strSQL & "     Location                    = 'Item Lost', "
                        Else
                            strSQL = strSQL & "     Location              = @Location, "
                        End If

                        strSQL = strSQL & "       LastUpdated_By              = @LastUpdated_By, "
                        strSQL = strSQL & "       LastUpdated_Date            = getdate() "
                        strSQL = strSQL & "Where  Company_Code                = @company_code "
                        strSQL = strSQL & "And    MobilePhone_SysNo           = @Item_SysNo "
                        sqlCmd.CommandText = strSQL
                        sqlCmd.Parameters.Clear()
                        sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rObjHandoverItem.Company_Code
                        sqlCmd.Parameters.Add("@Item_SysNo", SqlDbType.VarChar).Value = objHandoverItem.Item_SysNo
                        sqlCmd.Parameters.Add("@LastUpdated_By", SqlDbType.VarChar).Value = rObjHandoverItem.LastUpdated_By
                        sqlCmd.Parameters.Add("@Location", SqlDbType.VarChar).Value = objHandoverItem.Item_Location
                        sqlCmd.Parameters.Add("@Issuedto", SqlDbType.VarChar).Value = rObjHandoverItem.Employee_ID

                        If objHandoverItem.ItemDetail_Status = GeneralManager.GetHandoverItemDetailStatusReturned Or objHandoverItem.ItemDetail_Status = GeneralManager.GetHandoverItemDetailStatusCancel Then

                            If objHandoverItem.Is_Dispose = GeneralManager.GetYesCode Then
                                'sqlCmd.Parameters.AddWithValue("@status", GeneralManager.GetItemMobilePhoneStatusDisposed)
                                'sqlCmd.Parameters.AddWithValue("@DisposalSource_Code", GeneralManager.GetDisposalSource_HandoverScreen)
                                'sqlCmd.Parameters.AddWithValue("@DisposalDate", objHandoverItem.Status_Date)
                                'sqlCmd.Parameters.AddWithValue("@DisposalRemark", objHandoverItem.Status_Remark)
                                sqlCmd.Parameters.AddWithValue("@status", GeneralManager.GetItemMobilePhoneStatusPendingDisposed)
                            Else
                                sqlCmd.Parameters.AddWithValue("@status", GeneralManager.GetItemMobilePhoneStatusAvailable)
                            End If

                        Else
                            sqlCmd.Parameters.AddWithValue("@status", objHandoverItem.ItemDetail_Status)
                        End If

                        sqlCmd.ExecuteNonQuery()

                        '--- Update Item Mobile Plan
                        '--------------------------------------------------------------------------------------------------
                    ElseIf objHandoverItem.Item_Code = GeneralManager.GetItemMobilePlan Then
                        strSQL = ""
                        strSQL = strSQL & "Update Item_MobilePlan_Head    "
                        strSQL = strSQL & "Set    Status                      = @status, "
                        If objHandoverItem.Is_Dispose = GeneralManager.GetYesCode Then
                            strSQL = strSQL & "     DisposalSource_Code         = @DisposalSource_Code, "
                            strSQL = strSQL & "     DisposalDate                = @DisposalDate, "
                            strSQL = strSQL & "     DisposalRemark              = @DisposalRemark, "
                        End If
                        strSQL = strSQL & "       LastUpdated_By              = @LastUpdated_By, "
                        strSQL = strSQL & "       LastUpdated_Date            = getdate() "
                        strSQL = strSQL & "Where  Company_Code                = @company_code "
                        strSQL = strSQL & "And    MobilePlan_SysNo            = @Item_SysNo "
                        sqlCmd.CommandText = strSQL
                        sqlCmd.Parameters.Clear()
                        sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rObjHandoverItem.Company_Code
                        sqlCmd.Parameters.Add("@Item_SysNo", SqlDbType.VarChar).Value = objHandoverItem.Item_SysNo
                        sqlCmd.Parameters.Add("@LastUpdated_By", SqlDbType.VarChar).Value = rObjHandoverItem.LastUpdated_By
                        If objHandoverItem.ItemDetail_Status = GeneralManager.GetHandoverItemDetailStatusReturned Or objHandoverItem.ItemDetail_Status = GeneralManager.GetHandoverItemDetailStatusCancel Then
                            If objHandoverItem.Is_Dispose = GeneralManager.GetYesCode Then
                                sqlCmd.Parameters.AddWithValue("@status", GeneralManager.GetItemMobilePlanStatusTeminated)
                                sqlCmd.Parameters.AddWithValue("@DisposalSource_Code", GeneralManager.GetDisposalSource_HandoverScreen)
                                sqlCmd.Parameters.AddWithValue("@DisposalDate", objHandoverItem.Status_Date)
                                sqlCmd.Parameters.AddWithValue("@DisposalRemark", objHandoverItem.Status_Remark)
                            Else
                                sqlCmd.Parameters.AddWithValue("@status", GeneralManager.GetItemMobilePlanStatusAvailable)
                            End If
                        Else
                            sqlCmd.Parameters.AddWithValue("@status", objHandoverItem.ItemDetail_Status)
                        End If

                        sqlCmd.ExecuteNonQuery()



                        '--- Update Item Corporate Card
                        '--------------------------------------------------------------------------------------------------
                    ElseIf objHandoverItem.Item_Code = GeneralManager.GetItemCorporateCard Then
                        strSQL = ""
                        strSQL = strSQL & "Update Item_CorporateCard_Head    "
                        strSQL = strSQL & "Set    Status                      = @status, "
                        If objHandoverItem.Is_Dispose = GeneralManager.GetYesCode Then
                            strSQL = strSQL & "     DisposalSource_Code         = @DisposalSource_Code, "
                            strSQL = strSQL & "     DisposalDate                = @DisposalDate, "
                            strSQL = strSQL & "     DisposalRemark              = @DisposalRemark, "
                        End If
                        strSQL = strSQL & "       LastUpdated_By              = @LastUpdated_By, "
                        strSQL = strSQL & "       LastUpdated_Date            = getdate() "
                        strSQL = strSQL & "Where  Company_Code                = @company_code "
                        strSQL = strSQL & "And    CorporateCard_SysNo         = @Item_SysNo "
                        sqlCmd.CommandText = strSQL
                        sqlCmd.Parameters.Clear()
                        sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rObjHandoverItem.Company_Code
                        sqlCmd.Parameters.Add("@Item_SysNo", SqlDbType.VarChar).Value = objHandoverItem.Item_SysNo
                        sqlCmd.Parameters.Add("@LastUpdated_By", SqlDbType.VarChar).Value = rObjHandoverItem.LastUpdated_By
                        If objHandoverItem.ItemDetail_Status = GeneralManager.GetHandoverItemDetailStatusReturned Or objHandoverItem.ItemDetail_Status = GeneralManager.GetHandoverItemDetailStatusCancel Then
                            If objHandoverItem.Is_Dispose = GeneralManager.GetYesCode Then
                                sqlCmd.Parameters.AddWithValue("@status", GeneralManager.GetItemCorporateCardStatusDisposed)
                                sqlCmd.Parameters.AddWithValue("@DisposalSource_Code", GeneralManager.GetDisposalSource_HandoverScreen)
                                sqlCmd.Parameters.AddWithValue("@DisposalDate", objHandoverItem.Status_Date)
                                sqlCmd.Parameters.AddWithValue("@DisposalRemark", objHandoverItem.Status_Remark)
                            Else
                                sqlCmd.Parameters.AddWithValue("@status", GeneralManager.GetItemCorporateCardStatusReturn)
                            End If
                        Else
                            sqlCmd.Parameters.AddWithValue("@status", objHandoverItem.ItemDetail_Status)
                        End If

                        sqlCmd.ExecuteNonQuery()


                        '--- Update Item Car Park 
                        '--------------------------------------------------------------------------------------------------
                    ElseIf objHandoverItem.Item_Code = GeneralManager.GetItemCarPark Then
                        If objHandoverItem.ItemDetail_Status = GeneralManager.GetHandoverItemDetailStatusReturned Then

                            '''''Insert Item_CarPark_Detail_History
                            strSQL = ""
                            strSQL = strSQL & " INSERT INTO Item_CarPark_Detail_History ([Company_Code],  [Handover_SysNo] ,[CarPark_SysNo] "
                            strSQL = strSQL & "	 ,[PeriodStart_Date] ,[PeriodEnd_Date] ,[CarPlate_No] ,[IU_Code] ,[Remark] ,[Created_By] "
                            strSQL = strSQL & "	 ,[Creation_Date] ,[LastUpdated_By], [LastUpdated_Date]  )"
                            strSQL = strSQL & " SELECT [Company_Code],@Handover_SysNo  ,[CarPark_SysNo] ,[PeriodStart_Date] ,[PeriodEnd_Date] "
                            strSQL = strSQL & " 	,[CarPlate_No] ,[IU_Code] ,[Remark] ,@LastUpdated_By ,getdate() ,@LastUpdated_By, getdate()  "
                            strSQL = strSQL & " FROM Item_CarPark_Detail"
                            strSQL = strSQL & " Where   Company_Code               = @company_code "
                            strSQL = strSQL & "         And    CarPark_SysNo       = @Item_SysNo "
                            sqlCmd.CommandText = strSQL
                            sqlCmd.Parameters.Clear()
                            sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rObjHandoverItem.Company_Code
                            sqlCmd.Parameters.Add("@Item_SysNo", SqlDbType.VarChar).Value = objHandoverItem.Item_SysNo
                            sqlCmd.Parameters.Add("@LastUpdated_By", SqlDbType.VarChar).Value = rObjHandoverItem.LastUpdated_By
                            sqlCmd.Parameters.Add("@Handover_SysNo", SqlDbType.VarChar).Value = rObjHandoverItem.Handover_SysNo


                            sqlCmd.ExecuteNonQuery()


                            '''''Insert Item_CarPark_Head_History
                            strSQL = ""
                            strSQL = strSQL & " INSERT INTO Item_CarPark_Head_History([Company_Code], [Handover_SysNo] ,[CarPark_SysNo] ,[Item_Code] "
                            strSQL = strSQL & " 	,[CarPlate_No] ,[IU_Code] ,[PeriodStart_Date] ,[PeriodEnd_Date]"
                            strSQL = strSQL & " 	,[OwnedCompany_Code] ,[Remark] ,[Status] ,[Created_By] ,[Creation_Date]"
                            strSQL = strSQL & " 	,[LastUpdated_By] ,[LastUpdated_Date]) "
                            strSQL = strSQL & " SELECT [Company_Code],@Handover_SysNo  ,[CarPark_SysNo] ,[Item_Code] "
                            strSQL = strSQL & " 	,[CarPlate_No] ,[IU_Code] ,[PeriodStart_Date] ,[PeriodEnd_Date]"
                            strSQL = strSQL & " 	,[OwnedCompany_Code] ,[Remark] ,@ItemDetail_Status  ,@LastUpdated_By ,getdate() ,@LastUpdated_By, getdate()"
                            strSQL = strSQL & " FROM Item_CarPark_Head"
                            strSQL = strSQL & " Where   Company_Code               = @company_code "
                            strSQL = strSQL & "         And    CarPark_SysNo       = @Item_SysNo "
                            sqlCmd.CommandText = strSQL
                            sqlCmd.Parameters.Clear()
                            sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rObjHandoverItem.Company_Code
                            sqlCmd.Parameters.Add("@Item_SysNo", SqlDbType.VarChar).Value = objHandoverItem.Item_SysNo
                            sqlCmd.Parameters.Add("@LastUpdated_By", SqlDbType.VarChar).Value = rObjHandoverItem.LastUpdated_By
                            sqlCmd.Parameters.Add("@Handover_SysNo", SqlDbType.VarChar).Value = rObjHandoverItem.Handover_SysNo
                            sqlCmd.Parameters.Add("@ItemDetail_Status", SqlDbType.VarChar).Value = objHandoverItem.ItemDetail_Status

                            sqlCmd.ExecuteNonQuery()

                            '''''Delete Item_CarPark_Detail
                            strSQL = ""
                            strSQL = strSQL & " DELETE "
                            strSQL = strSQL & " FROM Item_CarPark_Detail"
                            strSQL = strSQL & " Where   Company_Code               = @company_code "
                            strSQL = strSQL & "         And    CarPark_SysNo       = @Item_SysNo "
                            sqlCmd.CommandText = strSQL
                            sqlCmd.Parameters.Clear()
                            sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rObjHandoverItem.Company_Code
                            sqlCmd.Parameters.Add("@Item_SysNo", SqlDbType.VarChar).Value = objHandoverItem.Item_SysNo
                            sqlCmd.Parameters.Add("@LastUpdated_By", SqlDbType.VarChar).Value = rObjHandoverItem.LastUpdated_By
                            sqlCmd.Parameters.Add("@Handover_SysNo", SqlDbType.VarChar).Value = rObjHandoverItem.Handover_SysNo

                            sqlCmd.ExecuteNonQuery()

                        End If

                        '''''Updating Item_CarPark_Head 
                        strSQL = ""
                        strSQL = strSQL & "Update Item_CarPark_Head    "
                        strSQL = strSQL & "Set    Status                      = @status, "
                        If objHandoverItem.ItemDetail_Status = GeneralManager.GetHandoverItemDetailStatusReturned Then
                            strSQL = strSQL & "       CarPlate_No                 = '', "
                            strSQL = strSQL & "       IU_Code                     = '', "
                        End If

                        If objHandoverItem.Is_Dispose = GeneralManager.GetYesCode Then
                            strSQL = strSQL & "     DisposalSource_Code         = @DisposalSource_Code, "
                            strSQL = strSQL & "     DisposalDate                = @DisposalDate, "
                            strSQL = strSQL & "     DisposalRemark              = @DisposalRemark, "
                        End If
                        strSQL = strSQL & "       LastUpdated_By              = @LastUpdated_By, "
                        strSQL = strSQL & "       LastUpdated_Date            = getdate() "
                        strSQL = strSQL & "Where  Company_Code                = @company_code "
                        strSQL = strSQL & "And    CarPark_SysNo               = @Item_SysNo "
                        sqlCmd.CommandText = strSQL
                        sqlCmd.Parameters.Clear()
                        sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rObjHandoverItem.Company_Code
                        sqlCmd.Parameters.Add("@Item_SysNo", SqlDbType.VarChar).Value = objHandoverItem.Item_SysNo
                        sqlCmd.Parameters.Add("@LastUpdated_By", SqlDbType.VarChar).Value = rObjHandoverItem.LastUpdated_By
                        If objHandoverItem.ItemDetail_Status = GeneralManager.GetHandoverItemDetailStatusReturned Or objHandoverItem.ItemDetail_Status = GeneralManager.GetHandoverItemDetailStatusCancel Then
                            If objHandoverItem.Is_Dispose = GeneralManager.GetYesCode Then
                                sqlCmd.Parameters.AddWithValue("@status", GeneralManager.GetItemCarParkStatusDisposed)
                                sqlCmd.Parameters.AddWithValue("@DisposalSource_Code", GeneralManager.GetDisposalSource_HandoverScreen)
                                sqlCmd.Parameters.AddWithValue("@DisposalDate", objHandoverItem.Status_Date)
                                sqlCmd.Parameters.AddWithValue("@DisposalRemark", objHandoverItem.Status_Remark)
                            Else
                                sqlCmd.Parameters.AddWithValue("@status", GeneralManager.GetItemCarParkStatusAvailable)
                            End If
                        Else
                            sqlCmd.Parameters.AddWithValue("@status", objHandoverItem.ItemDetail_Status)
                        End If

                        sqlCmd.ExecuteNonQuery()




                        '--- Update Item Bank Token
                        '--------------------------------------------------------------------------------------------------
                    ElseIf objHandoverItem.Item_Code = GeneralManager.GetItemBankTokenPhysical Then
                        strSQL = ""
                        strSQL = strSQL & "Update Item_BankToken_Head    "
                        strSQL = strSQL & "Set    Status                      = @status, "
                        strSQL = strSQL & "       LastUpdated_By              = @LastUpdated_By, "
                        strSQL = strSQL & "       LastUpdated_Date            = getdate() "
                        strSQL = strSQL & "Where  Company_Code                = @company_code "
                        strSQL = strSQL & "And    BankToken_SysNo               = @Item_SysNo "
                        sqlCmd.CommandText = strSQL
                        sqlCmd.Parameters.Clear()
                        sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rObjHandoverItem.Company_Code
                        sqlCmd.Parameters.Add("@Item_SysNo", SqlDbType.VarChar).Value = IIf(objHandoverItem.Item_SysNo = "", DBNull.Value, objHandoverItem.Item_SysNo)
                        sqlCmd.Parameters.Add("@LastUpdated_By", SqlDbType.VarChar).Value = rObjHandoverItem.LastUpdated_By
                        If objHandoverItem.ItemDetail_Status = GeneralManager.GetHandoverItemDetailStatusReturned Or objHandoverItem.ItemDetail_Status = GeneralManager.GetHandoverItemDetailStatusCancel Then
                            If objHandoverItem.Is_Dispose = GeneralManager.GetYesCode Then
                                sqlCmd.Parameters.AddWithValue("@status", GeneralManager.GetItemBankTokenStatusReturn)
                            Else
                                sqlCmd.Parameters.AddWithValue("@status", GeneralManager.GetItemBankTokenStatusAvailable)
                            End If
                        Else
                            sqlCmd.Parameters.AddWithValue("@status", objHandoverItem.ItemDetail_Status)
                        End If


                        sqlCmd.ExecuteNonQuery()



                        '-------Update Request_Item_BankToken------------------------------------------------------------
                        strSQL = ""
                        strSQL = strSQL & "Update Request_Item_BankToken  "
                        strSQL = strSQL & "Set    Item_SysNo              = @item_sysno "
                        strSQL = strSQL & "       , Status                = @status "
                        strSQL = strSQL & "From Request_Item_BankToken a, Item_BankToken_Head b "
                        strSQL = strSQL & "Where  a.Company_Code            = @company_code "
                        strSQL = strSQL & "And    a.Request_SysNo           = @request_sysno "
                        strSQL = strSQL & "and	 a.Company_Code = b.Company_Code "
                        strSQL = strSQL & "and	 a.EntityGroup_Code = b.EntityGroup_Code "
                        strSQL = strSQL & "and	 a.EntityGroup_Code = @entitygroup_code"
                        '------------------------------------------------------------------------------------------------
                        sqlCmd.CommandText = strSQL
                        sqlCmd.Parameters.Clear()
                        sqlCmd.Parameters.Add("@item_sysno", SqlDbType.VarChar).Value = objHandoverItem.Item_SysNo
                        sqlCmd.Parameters.AddWithValue("@company_code", rObjHandoverItem.Company_Code)
                        sqlCmd.Parameters.AddWithValue("@entitygroup_code", objHandoverItem.Entity_Group_Code)
                        sqlCmd.Parameters.AddWithValue("@request_sysno", rObjHandoverItem.Request_SysNo)
                        If objHandoverItem.ItemDetail_Status = GeneralManager.GetHandoverItemDetailStatusIssued Or
                             objHandoverItem.ItemDetail_Status = GeneralManager.GetHandoverItemDetailStatusCancel Or
                          objHandoverItem.ItemDetail_Status = GeneralManager.GetHandoverItemDetailStatusReturned Or
                          objHandoverItem.ItemDetail_Status = GeneralManager.GetHandoverItemDetailStatusLost Or
                          objHandoverItem.ItemDetail_Status = GeneralManager.GetHandoverItemDetailStatusDamaged Then
                            sqlCmd.Parameters.AddWithValue("@status", GeneralManager.GetRequestItemDetailStatusFulfilled)
                        Else
                            sqlCmd.Parameters.AddWithValue("@status", GeneralManager.GetRequestItemDetailStatusPartial)
                        End If

                        sqlCmd.ExecuteNonQuery()


                        '-------End of Update Request_Item_BankToken------------------------------------------------------------
                    End If

                    '--- Update RequestItemDetail_Status
                    '--------------------------------------------------------------------------------------------------
                    'If rObjHandoverItem.Action = "INSERT" Then
                    If objHandoverItem.Item_Code <> "" Then
                        '------------------------------------------------------------------------------------------------
                        strSQL = ""
                        strSQL = strSQL & "SELECT COUNT(*) "
                        strSQL = strSQL & "FROM Handover_Item_Detail d "
                        strSQL = strSQL & "     JOIN Handover_Item_head h ON d.Company_Code = h.Company_Code AND d.Handover_SysNo = h.Handover_SysNo  "
                        strSQL = strSQL & "WHERE  d.Item_Code = @Item_Code "
                        strSQL = strSQL & "       AND h.request_sysno = @Request_SysNo "
                        strSQL = strSQL & "       AND h.Status NOT IN (@HandoverItemHead_Status) "
                        strSQL = strSQL & "       AND d.HandoverItemDetail_Status NOT IN (@HandoverItemDetail_StatusProcessing,@HandoverItemDetail_StatusPurchasing,@HandoverItemDetail_StatusPendingCol) "
                        strSQL = strSQL & "       AND ISNULL(d.MobilePlan_SysNo,'') = '' "
                        strSQL = strSQL & "       AND d.company_code = @company_code "
                        '------------------------------------------------------------------------------------------------
                        sqlCmd.CommandText = strSQL
                        sqlCmd.Parameters.Clear()
                        sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rObjHandoverItem.Company_Code
                        sqlCmd.Parameters.Add("@Request_SysNo", SqlDbType.VarChar).Value = rObjHandoverItem.Request_SysNo
                        'sqlCmd.Parameters.Add("@HandoverItemHead_StatusIssued", SqlDbType.VarChar).Value = GeneralManager.GetHandoverItemDetailStatusIssued
                        sqlCmd.Parameters.Add("@HandoverItemDetail_StatusProcessing", SqlDbType.VarChar).Value = GeneralManager.GetHandoverItemDetailStatusProcessing
                        sqlCmd.Parameters.Add("@HandoverItemDetail_StatusPendingCol", SqlDbType.VarChar).Value = GeneralManager.GetHandoverItemDetailStatusPendingCollection
                        sqlCmd.Parameters.Add("@HandoverItemDetail_StatusPurchasing", SqlDbType.VarChar).Value = GeneralManager.GetHandoverItemDetailStatusPurchasing
                        sqlCmd.Parameters.Add("@HandoverItemHead_Status", SqlDbType.VarChar).Value = GeneralManager.GetHandoverItemStatusInactive

                        sqlCmd.Parameters.Add("@Item_Code", SqlDbType.VarChar).Value = objHandoverItem.Item_Code

                        Dim intHandoverDetailCount As Integer = sqlCmd.ExecuteScalar()

                        If intHandoverDetailCount > 0 Then
                            '------------------------------------------------------------------------------------------------
                            strSQL = ""
                            strSQL = strSQL & "SELECT Quantity "
                            strSQL = strSQL & "FROM   Request_Item_Detail a "
                            strSQL = strSQL & "Where  Company_Code              = @company_code "
                            strSQL = strSQL & "And    Request_SysNo             = @request_sysno "
                            strSQL = strSQL & "And    Item_Code                 = @item_code "
                            '------------------------------------------------------------------------------------------------
                            sqlCmd.CommandText = strSQL
                            sqlCmd.Parameters.Clear()
                            sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rObjHandoverItem.Company_Code
                            sqlCmd.Parameters.Add("@request_sysno", SqlDbType.VarChar).Value = rObjHandoverItem.Request_SysNo
                            sqlCmd.Parameters.Add("@item_code", SqlDbType.VarChar).Value = objHandoverItem.Item_Code

                            Dim intRequestDetailCount As Integer = sqlCmd.ExecuteScalar()


                            Dim strRequestItemDetailStatus As String = ""

                            If intHandoverDetailCount = intRequestDetailCount Then
                                strRequestItemDetailStatus = GeneralManager.GetRequestItemDetailStatusFulfilled
                            Else
                                strRequestItemDetailStatus = GeneralManager.GetRequestItemDetailStatusPartial
                            End If

                            '------------------------------------------------------------------------------------------------
                            strSQL = ""
                            strSQL = strSQL & "Update Request_Item_Detail  "
                            strSQL = strSQL & "Set    RequestItemDetail_Status  = @requestitemdetail_status "
                            strSQL = strSQL & "Where  Company_Code              = @company_code "
                            strSQL = strSQL & "And    Request_SysNo             = @request_sysno "
                            strSQL = strSQL & "And    Item_Code                 = @item_code "
                            '------------------------------------------------------------------------------------------------

                            sqlCmd.CommandText = strSQL
                            sqlCmd.Parameters.Clear()
                            sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rObjHandoverItem.Company_Code
                            sqlCmd.Parameters.Add("@request_sysno", SqlDbType.VarChar).Value = rObjHandoverItem.Request_SysNo
                            sqlCmd.Parameters.Add("@item_code", SqlDbType.VarChar).Value = objHandoverItem.Item_Code
                            sqlCmd.Parameters.AddWithValue("@requestitemdetail_status", strRequestItemDetailStatus)
                            sqlCmd.ExecuteNonQuery()
                        End If
                    End If
                    'End If
                    '--------------------------------------------------------------------------------------------------

                Next
                '--------------------------------------------------------------------------------------------------
                '--- End Insert / Update Handover_Item_Detail
                '--------------------------------------------------------------------------------------------------

                '--------------------------------------------------------------------------------------------------
                '--- Begin Update Request_Item_Head_Status
                '--------------------------------------------------------------------------------------------------
                'If rObjHandoverItem.Action = "INSERT" Then
                strSQL = ""
                strSQL = strSQL & "Select Count(Distinct a.Item_Code) "
                strSQL = strSQL & "From Request_Item_Detail As a "
                strSQL = strSQL & "       Left Join Item_Head As b				    On a.Company_Code = b.Company_Code And a.Item_Code = b.Code "
                strSQL = strSQL & "       Left Join Master_ItemCategory As c	On a.Company_Code = c.Company_Code and b.ItemCategory_Code = c.Code "
                strSQL = strSQL & "Where  (a.Company_Code               = @company_code) "
                strSQL = strSQL & "And		(a.Request_SysNo		          = @request_sysno) "
                strSQL = strSQL & "And		(a.RequestItemDetail_Status		= @requestitemdetail_statusActive OR a.RequestItemDetail_Status		= @requestitemdetail_statusPartial) "
                'strSQL = strSQL & "And		(c.ItemForm_Code              = @itemform_code) "
                '------------------------------------------------------------------------------------------------

                sqlCmd.CommandText = strSQL
                sqlCmd.Parameters.Clear()
                sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rObjHandoverItem.Company_Code
                sqlCmd.Parameters.Add("@request_sysno", SqlDbType.VarChar).Value = rObjHandoverItem.Request_SysNo
                sqlCmd.Parameters.Add("@requestitemdetail_statusActive", SqlDbType.VarChar).Value = GeneralManager.GetRequestItemDetailStatusActive
                sqlCmd.Parameters.Add("@requestitemdetail_statusPartial", SqlDbType.VarChar).Value = GeneralManager.GetRequestItemDetailStatusPartial
                sqlCmd.Parameters.Add("@itemform_code", SqlDbType.VarChar).Value = GeneralManager.GetItemFormPhysical

                intCount = sqlCmd.ExecuteScalar()



                If intCount = 0 Then
                    '------------------------------------------------------------------------------------------------
                    strSQL = ""
                    strSQL = strSQL & "Update Request_Item_Head  "
                    strSQL = strSQL & "Set    Request_Status            = @status, "
                    strSQL = strSQL & "       LastUpdated_By    = @lastupdated_by, "
                    strSQL = strSQL & "       LastUpdated_Date  = getdate() "
                    strSQL = strSQL & "Where  Company_Code      = @company_code "
                    strSQL = strSQL & "And    Request_SysNo     = @request_sysno "
                    '------------------------------------------------------------------------------------------------

                    sqlCmd.CommandText = strSQL
                    sqlCmd.Parameters.Clear()
                    sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rObjHandoverItem.Company_Code
                    sqlCmd.Parameters.Add("@request_sysno", SqlDbType.VarChar).Value = rObjHandoverItem.Request_SysNo
                    sqlCmd.Parameters.AddWithValue("@status", GeneralManager.GetRequestItemStatusFulfilled)
                    sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjHandoverItem.LastUpdated_By)
                    sqlCmd.ExecuteNonQuery()
                    blnRequestFulfilled = True
                End If
                ' End If
                '--------------------------------------------------------------------------------------------------
                '--- End Update Request_Item_Head_Status
                '--------------------------------------------------------------------------------------------------


                trnSQL.Commit()
                trnSQLLocked.Commit()

                scope.Complete()
            End Using




            Dim lst As List(Of Approval) = ApprovalManager.GetRequestActions(rObjHandoverItem.Request_SysNo, rObjMessage, "")
            Dim objLastAction As Approval
            If lst.Count > 0 Then
                objLastAction = lst(0)
                If blnRequestFulfilled = True And objLastAction.Next_Status <> GeneralManager.GetRequestStatusCompleted Then
                    Dim objApproval2 As Approval = New Approval()
                    objApproval2.Request_ID = rObjHandoverItem.Request_SysNo
                    objApproval2.Company_Code = GeneralManager.GetCurrentCompanyCode
                    objApproval2.Action_By = GeneralManager.GetCurrentUserID

                    objApproval2.Action_Description = GeneralManager.GetHandoverCompleted  'Resources.Caption.HandoverDone
                    objApproval2.Previous_Status = GeneralManager.GetRequestStatusPendingHandover
                    objApproval2.Next_Status = GeneralManager.GetRequestStatusCompleted

                    ApprovalManager.InsertRequestAction(objApproval2)


                End If
            End If


        Catch ex As SqlException
            trnSQL.Rollback()
            trnSQLLocked.Rollback()
            If (ex.Number = 2627 Or ex.Number = 2601) Then
                rObjMessage.MsgCode = "DuplicationRecordHandoverItem"
                rObjMessage.MsgType = "W"
            Else
                rObjMessage.MsgCode = "InsertingUpdatingHandoverItem"
                rObjMessage.MsgType = "E"
            End If
            rObjMessage.MsgNumber = ex.Number
            rObjMessage.MsgBody = ex.Message
            Throw
        Finally
            trnSQL.Dispose()
            conSQL.Close()
            conSQL.Dispose()
            trnSQLLocked.Dispose()
            conSQLLocked.Close()
            conSQLLocked.Dispose()
        End Try

        Dim intPrint As Integer = 0
        If blnHistory Then
            If blnHandoverForm Then
                intPrint = 1
            ElseIf blnPurchaseForm Then
                intPrint = 2
            End If
        End If
        rObjMessage.MsgNumber = intPrint
        rObjMessage.ReturnKey = rObjHandoverItem.Handover_SysNo

    End Sub

    Public Shared Sub UpdateHandoverItemStatus(ByVal rObjHandoverItem As HandoverItem, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section update status of Handover Item                                   ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""
        Dim blnRequestPendingHandover As Boolean = False

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()
        Dim trnSQL = conSQL.BeginTransaction()

        Try

            '--- Begin Update Handover Item Status
            '------------------------------------------------------------------------------------------------
            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL
            sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
            sqlCmd.Transaction = trnSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Update Handover_Item_Head  "
            strSQL = strSQL & "Set    Status            = @status, "
            strSQL = strSQL & "       LastUpdated_By    = @lastupdated_by, "
            strSQL = strSQL & "       LastUpdated_Date  = getdate() "
            strSQL = strSQL & "Where  Company_Code      = @company_code "
            strSQL = strSQL & "And    Handover_SysNo    = @Handover_sysno "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rObjHandoverItem.Company_Code
            sqlCmd.Parameters.Add("@Handover_sysno", SqlDbType.VarChar).Value = rObjHandoverItem.Handover_SysNo
            sqlCmd.Parameters.AddWithValue("@status", rObjHandoverItem.Status)
            sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjHandoverItem.LastUpdated_By)

            sqlCmd.ExecuteNonQuery()
            '------------------------------------------------------------------------------------------------
            '--- End Update Handover Item Status

            'update handover_detail_history
            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Update Handover_Item_Detail_History  "
            strSQL = strSQL & "Set    isDeleted                 = @yes_code, "
            strSQL = strSQL & "       LastUpdated_By            = @lastupdated_by, "
            strSQL = strSQL & "       LastUpdated_Date          = getdate() "
            strSQL = strSQL & "Where  Company_Code              = @company_code "
            strSQL = strSQL & "And    Handover_sysno            = @Handover_sysno "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rObjHandoverItem.Company_Code
            sqlCmd.Parameters.Add("@Handover_sysno", SqlDbType.VarChar).Value = rObjHandoverItem.Handover_SysNo
            sqlCmd.Parameters.AddWithValue("@yes_code", GeneralManager.GetYesCode)
            sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjHandoverItem.LastUpdated_By)

            sqlCmd.ExecuteNonQuery()

            '------------------------------------------------------------------------------------------------



            '--- Begin Update Request Item & Details if Status = Inactive
            '--------------------------------------------------------------------------------------------------
            If rObjHandoverItem.Status = GeneralManager.GetHandoverItemStatusInactive Then

                'Begin Update Request Item Detail
                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Select a.Item_Code,Item_SysNo,MobilePlan_SysNo,EntityGroup_code "
                strSQL = strSQL & "From Handover_Item_Detail As a "
                strSQL = strSQL & "Where  (a.Company_Code         = @company_code) "
                strSQL = strSQL & "And		(a.Handover_SysNo       = @handover_sysno) "
                strSQL = strSQL & "And		(IsNull(a.Item_Code,'')	<> '') "
                '------------------------------------------------------------------------------------------------

                sqlCmd.CommandText = strSQL
                sqlCmd.Parameters.Clear()
                sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rObjHandoverItem.Company_Code
                sqlCmd.Parameters.Add("@handover_sysno", SqlDbType.VarChar).Value = rObjHandoverItem.Handover_SysNo

                Dim sqlReader As SqlDataReader = sqlCmd.ExecuteReader()


                Dim lstHandoverDetail As List(Of HandoverItem) = New List(Of HandoverItem)
                Dim objHandoverDetail As HandoverItem

                Dim strMobilePlan_SysNo As String = ""

                While sqlReader.Read()

                    objHandoverDetail = New HandoverItem()
                    If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Item_Code")).Equals(DBNull.Value)) Then
                        objHandoverDetail.Item_Code = sqlReader.GetString(sqlReader.GetOrdinal("Item_Code"))
                    End If
                    If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Item_SysNo")).Equals(DBNull.Value)) Then
                        objHandoverDetail.Item_SysNo = sqlReader.GetString(sqlReader.GetOrdinal("Item_SysNo"))
                    End If
                    If Not (sqlReader.GetValue(sqlReader.GetOrdinal("MobilePlan_SysNo")).Equals(DBNull.Value)) Then
                        objHandoverDetail.MobilePlan_SysNo = sqlReader.GetString(sqlReader.GetOrdinal("MobilePlan_SysNo"))
                    End If
                    If Not (sqlReader.GetValue(sqlReader.GetOrdinal("EntityGroup_code")).Equals(DBNull.Value)) Then
                        objHandoverDetail.Entity_Group_Code = sqlReader.GetString(sqlReader.GetOrdinal("EntityGroup_code"))
                    End If

                    lstHandoverDetail.Add(objHandoverDetail)
                End While


                sqlReader.Close()

                For Each objHandoverDetail In lstHandoverDetail

                    'free phone from recontract do not need update request item detail
                    If objHandoverDetail.MobilePlan_SysNo = "" Then
                        '------------------------------------------------------------------------------------------------
                        strSQL = ""
                        strSQL = strSQL & "Update Request_Item_Detail  "
                        strSQL = strSQL & "Set    RequestItemDetail_Status  = @requestitemdetail_status "
                        strSQL = strSQL & "Where  Company_Code              = @company_code "
                        strSQL = strSQL & "And    Request_SysNo             = @request_sysno "
                        strSQL = strSQL & "And    Item_Code                 = @item_code "
                        '------------------------------------------------------------------------------------------------

                        sqlCmd.CommandText = strSQL
                        sqlCmd.Parameters.Clear()
                        sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rObjHandoverItem.Company_Code
                        sqlCmd.Parameters.Add("@request_sysno", SqlDbType.VarChar).Value = rObjHandoverItem.Request_SysNo
                        sqlCmd.Parameters.Add("@item_code", SqlDbType.VarChar).Value = objHandoverDetail.Item_Code
                        sqlCmd.Parameters.AddWithValue("@requestitemdetail_status", GeneralManager.GetRequestItemDetailStatusActive)
                        sqlCmd.ExecuteNonQuery()

                    Else
                        strSQL = ""
                        strSQL = strSQL & " UPDATE Item_MobilePlan_Detail"
                        strSQL = strSQL & " SET MobilePhoneIssued = '' "
                        strSQL = strSQL & " WHERE ComeWithMobilePhone=@YesCode "
                        strSQL = strSQL & "   AND MobilePhoneIssued = @YesCode "
                        strSQL = strSQL & "   AND MobilePlan_SysNo  = @MobilePlan_SysNo "
                        strSQL = strSQL & "   AND Status = @status"
                        strSQL = strSQL & "   AND company_code = @company_code"
                        sqlCmd.CommandText = strSQL
                        sqlCmd.Parameters.Clear()
                        sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rObjHandoverItem.Company_Code
                        sqlCmd.Parameters.Add("@MobilePlan_SysNo", SqlDbType.VarChar).Value = objHandoverDetail.MobilePlan_SysNo
                        sqlCmd.Parameters.Add("@YesCode", SqlDbType.VarChar).Value = GeneralManager.GetYesCode
                        sqlCmd.Parameters.AddWithValue("@status", GeneralManager.GetItemMobilePlanStatusAvailable)
                        sqlCmd.ExecuteNonQuery()
                    End If

                    '--- Update Item Mobile Phone
                    '--------------------------------------------------------------------------------------------------
                    If objHandoverDetail.Item_Code = GeneralManager.GetItemMobilePhone Then
                        strSQL = ""
                        strSQL = strSQL & "Update Item_MobilePhone_Head    "
                        strSQL = strSQL & "Set    Status                      = @status, "
                        strSQL = strSQL & "       LastUpdated_By              = @LastUpdated_By, "
                        strSQL = strSQL & "       DisposalSource_Code         = '', "
                        strSQL = strSQL & "       DisposalDate                = '', "
                        strSQL = strSQL & "       DisposalRemark              = '', "
                        strSQL = strSQL & "       LastUpdated_Date            = getdate() "
                        strSQL = strSQL & "Where  Company_Code                = @company_code "
                        strSQL = strSQL & "And    MobilePhone_SysNo           = @Item_SysNo "
                        sqlCmd.CommandText = strSQL
                        sqlCmd.Parameters.Clear()
                        sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rObjHandoverItem.Company_Code
                        sqlCmd.Parameters.Add("@Item_SysNo", SqlDbType.VarChar).Value = objHandoverDetail.Item_SysNo
                        sqlCmd.Parameters.Add("@LastUpdated_By", SqlDbType.VarChar).Value = rObjHandoverItem.LastUpdated_By
                        sqlCmd.Parameters.AddWithValue("@status", GeneralManager.GetItemMobilePhoneStatusAvailable)

                        sqlCmd.ExecuteNonQuery()

                        '--- End Item Mobile Phone
                        '--------------------------------------------------------------------------------------------------

                        '--- Update Item Mobile Plan
                        '--------------------------------------------------------------------------------------------------
                    ElseIf objHandoverDetail.Item_Code = GeneralManager.GetItemMobilePlan Then
                        strSQL = ""
                        strSQL = strSQL & "Update Item_MobilePlan_Head    "
                        strSQL = strSQL & "Set    Status                      = @status, "
                        strSQL = strSQL & "       DisposalSource_Code         = '', "
                        strSQL = strSQL & "       DisposalDate                = '', "
                        strSQL = strSQL & "       DisposalRemark              = '', "
                        strSQL = strSQL & "       LastUpdated_By              = @LastUpdated_By, "
                        strSQL = strSQL & "       LastUpdated_Date            = getdate() "
                        strSQL = strSQL & "Where  Company_Code                = @company_code "
                        strSQL = strSQL & "And    MobilePlan_SysNo            = @Item_SysNo "
                        sqlCmd.CommandText = strSQL
                        sqlCmd.Parameters.Clear()
                        sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rObjHandoverItem.Company_Code
                        sqlCmd.Parameters.Add("@Item_SysNo", SqlDbType.VarChar).Value = objHandoverDetail.Item_SysNo
                        sqlCmd.Parameters.Add("@LastUpdated_By", SqlDbType.VarChar).Value = rObjHandoverItem.LastUpdated_By
                        sqlCmd.Parameters.AddWithValue("@status", GeneralManager.GetItemMobilePlanStatusAvailable)
                        sqlCmd.ExecuteNonQuery()

                        '---end Update Item Mobile Plan
                        '--------------------------------------------------------------------------------------------------


                        '--- Update Item Corporate Card
                        '--------------------------------------------------------------------------------------------------
                    ElseIf objHandoverDetail.Item_Code = GeneralManager.GetItemCorporateCard Then
                        strSQL = ""
                        strSQL = strSQL & "Update Item_CorporateCard_Head    "
                        strSQL = strSQL & "Set    Status                      = @status, "
                        strSQL = strSQL & "       DisposalSource_Code         = '', "
                        strSQL = strSQL & "       DisposalDate                = '', "
                        strSQL = strSQL & "       DisposalRemark              = '', "
                        strSQL = strSQL & "       LastUpdated_By              = @LastUpdated_By, "
                        strSQL = strSQL & "       LastUpdated_Date            = getdate() "
                        strSQL = strSQL & "Where  Company_Code                = @company_code "
                        strSQL = strSQL & "And    CorporateCard_SysNo         = @Item_SysNo "
                        sqlCmd.CommandText = strSQL
                        sqlCmd.Parameters.Clear()
                        sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rObjHandoverItem.Company_Code
                        sqlCmd.Parameters.Add("@Item_SysNo", SqlDbType.VarChar).Value = objHandoverDetail.Item_SysNo
                        sqlCmd.Parameters.Add("@LastUpdated_By", SqlDbType.VarChar).Value = rObjHandoverItem.LastUpdated_By
                        sqlCmd.Parameters.AddWithValue("@status", GeneralManager.GetItemCorporateCardStatusAvailable)
                        sqlCmd.ExecuteNonQuery()


                        '--- end Item Corporate Card
                        '--------------------------------------------------------------------------------------------------

                        '--- Update Item Car Park
                        '--------------------------------------------------------------------------------------------------
                    ElseIf objHandoverDetail.Item_Code = GeneralManager.GetItemCarPark Then

                        strSQL = ""
                        strSQL = strSQL & "Update Item_CarPark_Head    "
                        strSQL = strSQL & "Set    Status                      = @status, "
                        strSQL = strSQL & "       CarPlate_No                 = '', "
                        strSQL = strSQL & "       IU_Code                     = '', "
                        strSQL = strSQL & "       DisposalSource_Code         = '', "
                        strSQL = strSQL & "       DisposalDate                = '', "
                        strSQL = strSQL & "       DisposalRemark              = '', "
                        strSQL = strSQL & "       LastUpdated_By              = @LastUpdated_By, "
                        strSQL = strSQL & "       LastUpdated_Date            = getdate() "
                        strSQL = strSQL & "Where  Company_Code                = @company_code "
                        strSQL = strSQL & "And    CarPark_SysNo               = @Item_SysNo "
                        sqlCmd.CommandText = strSQL
                        sqlCmd.Parameters.Clear()
                        sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rObjHandoverItem.Company_Code
                        sqlCmd.Parameters.Add("@Item_SysNo", SqlDbType.VarChar).Value = objHandoverDetail.Item_SysNo
                        sqlCmd.Parameters.Add("@LastUpdated_By", SqlDbType.VarChar).Value = rObjHandoverItem.LastUpdated_By
                        sqlCmd.Parameters.AddWithValue("@status", GeneralManager.GetItemCarParkStatusAvailable)
                        sqlCmd.ExecuteNonQuery()

                        '--- end Item Car Park
                        '-------------------------------------------------------------------------------------------------- 


                        '--- Update Item Bank Token
                        '--------------------------------------------------------------------------------------------------
                    ElseIf objHandoverDetail.Item_Code = GeneralManager.GetItemBankTokenPhysical Then
                        strSQL = ""
                        strSQL = strSQL & "Update Item_BankToken_Head    "
                        strSQL = strSQL & "Set    Status                      = @status, "
                        strSQL = strSQL & "       LastUpdated_By              = @LastUpdated_By, "
                        strSQL = strSQL & "       LastUpdated_Date            = getdate() "
                        strSQL = strSQL & "Where  Company_Code                = @company_code "
                        strSQL = strSQL & "And    BankToken_SysNo               = @Item_SysNo "
                        sqlCmd.CommandText = strSQL
                        sqlCmd.Parameters.Clear()
                        sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rObjHandoverItem.Company_Code
                        sqlCmd.Parameters.Add("@Item_SysNo", SqlDbType.VarChar).Value = objHandoverDetail.Item_SysNo
                        sqlCmd.Parameters.Add("@LastUpdated_By", SqlDbType.VarChar).Value = rObjHandoverItem.LastUpdated_By
                        sqlCmd.Parameters.AddWithValue("@status", GeneralManager.GetItemBankTokenStatusAvailable)
                        sqlCmd.ExecuteNonQuery()


                        '-------Update Request_Item_BankToken------------------------------------------------------------
                        strSQL = ""
                        strSQL = strSQL & "Update Request_Item_BankToken  "
                        strSQL = strSQL & "Set    Item_SysNo              = @item_sysno "
                        strSQL = strSQL & "       , Status                = @status "
                        strSQL = strSQL & "From Request_Item_BankToken a, Item_BankToken_Head b "
                        strSQL = strSQL & "Where  a.Company_Code            = @company_code "
                        strSQL = strSQL & "And    a.Request_SysNo           = @request_sysno "
                        strSQL = strSQL & "and	 a.Company_Code = b.Company_Code "
                        strSQL = strSQL & "and	 a.EntityGroup_Code = b.EntityGroup_Code "
                        strSQL = strSQL & "and	 a.EntityGroup_Code =   @entitygroup_code"
                        '------------------------------------------------------------------------------------------------
                        sqlCmd.CommandText = strSQL
                        sqlCmd.Parameters.Clear()
                        sqlCmd.Parameters.Add("@item_sysno", SqlDbType.VarChar).Value = ""
                        sqlCmd.Parameters.AddWithValue("@company_code", rObjHandoverItem.Company_Code)
                        sqlCmd.Parameters.AddWithValue("@entitygroup_code", objHandoverDetail.Entity_Group_Code)
                        sqlCmd.Parameters.AddWithValue("@request_sysno", rObjHandoverItem.Request_SysNo)
                        sqlCmd.Parameters.AddWithValue("@status", GeneralManager.GetRequestItemDetailStatusActive)


                        sqlCmd.ExecuteNonQuery()




                        '--- end Item Bank Token
                        '-------------------------------------------------------------------------------------------------- 
                    End If
                Next
                '------------------------------------------------------------------------------------------------
                'End Update Request Item Detail

                'Begin Update Request Item 
                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Select Count(Distinct a.Item_Code) "
                strSQL = strSQL & "From Request_Item_Detail As a "
                strSQL = strSQL & "       Left Join Item_Head As b				    On a.Company_Code = b.Company_Code And a.Item_Code = b.Code "
                strSQL = strSQL & "       Left Join Master_ItemCategory As c	On a.Company_Code = c.Company_Code and b.ItemCategory_Code = c.Code "
                strSQL = strSQL & "Where  (a.Company_Code               = @company_code) "
                strSQL = strSQL & "And		(a.Request_SysNo		          = @request_sysno) "
                strSQL = strSQL & "And		((a.RequestItemDetail_Status	= @requestitemdetail_statusActive) OR (a.RequestItemDetail_Status		= @requestitemdetail_statusPartial) )"
                strSQL = strSQL & "And		(c.ItemForm_Code              = @itemform_code) "
                '------------------------------------------------------------------------------------------------

                sqlCmd.CommandText = strSQL
                sqlCmd.Parameters.Clear()
                sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rObjHandoverItem.Company_Code
                sqlCmd.Parameters.Add("@request_sysno", SqlDbType.VarChar).Value = rObjHandoverItem.Request_SysNo
                sqlCmd.Parameters.Add("@requestitemdetail_statusActive", SqlDbType.VarChar).Value = GeneralManager.GetRequestItemDetailStatusActive
                sqlCmd.Parameters.Add("@requestitemdetail_statusPartial", SqlDbType.VarChar).Value = GeneralManager.GetRequestItemDetailStatusPartial
                sqlCmd.Parameters.Add("@itemform_code", SqlDbType.VarChar).Value = GeneralManager.GetItemFormPhysical

                Dim intCount As Integer = sqlCmd.ExecuteScalar()

                If intCount > 0 Then
                    '------------------------------------------------------------------------------------------------
                    strSQL = ""
                    strSQL = strSQL & "Update Request_Item_Head  "
                    strSQL = strSQL & "Set    request_Status    = @status, "
                    strSQL = strSQL & "       LastUpdated_By    = @lastupdated_by, "
                    strSQL = strSQL & "       LastUpdated_Date  = getdate() "
                    strSQL = strSQL & "Where  Company_Code      = @company_code "
                    strSQL = strSQL & "And    Request_SysNo     = @request_sysno "
                    '------------------------------------------------------------------------------------------------

                    sqlCmd.CommandText = strSQL
                    sqlCmd.Parameters.Clear()
                    sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rObjHandoverItem.Company_Code
                    sqlCmd.Parameters.Add("@request_sysno", SqlDbType.VarChar).Value = rObjHandoverItem.Request_SysNo
                    sqlCmd.Parameters.AddWithValue("@status", GeneralManager.GetRequestStatusPendingHandover)
                    sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjHandoverItem.LastUpdated_By)

                    sqlCmd.ExecuteNonQuery()

                    blnRequestPendingHandover = True
                End If
                '--------------------------------------------------------------------------------------------------
                'End Update Request Item

                Dim lst As List(Of Approval) = ApprovalManager.GetRequestActions(rObjHandoverItem.Request_SysNo, rObjMessage, "")
                If lst.Count > 0 Then
                    Dim objLastAction As Approval = lst(0)
                    Dim objMessageAction As MessageObject = Nothing
                    Dim objApproval As Approval = New Approval
                    objApproval.Request_ID = rObjHandoverItem.Request_SysNo
                    objApproval.Company_Code = GeneralManager.GetCurrentCompanyCode
                    objApproval.Action_By = GeneralManager.GetCurrentUserID
                    objApproval.Action_Description = GeneralManager.GetHandoverCancelled  'Resources.Caption.HandoverDeleted

                    If blnRequestPendingHandover And objLastAction.Next_Status = GeneralManager.GetRequestStatusCompleted Then
                        objApproval.Previous_Status = objLastAction.Next_Status
                        objApproval.Next_Status = objLastAction.Previous_Status
                        ApprovalManager.InsertRequestAction(objApproval)
                        'Else
                        '  objApproval.Previous_Status = objLastAction.Next_Status
                        '  objApproval.Next_Status = objLastAction.Next_Status
                        '  ApprovalManager.InsertRequestAction(objApproval)
                    End If

                End If
            End If
            '--------------------------------------------------------------------------------------------------
            '--- End Update Request Item & Details if Status = Inactive

            trnSQL.Commit()

        Catch ex As SqlException
            trnSQL.Rollback()
            rObjMessage.MsgCode = "UpdatingHandoverItemStatus"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            trnSQL.Dispose()
            conSQL.Close()
            conSQL.Dispose()
        End Try

    End Sub

    Public Shared Sub UpdateHandoverPurchaseFormStatus(ByVal rStrCompanyCode As String, ByVal rStrHandoverSysNo As String, ByVal rBlnStatus As Boolean, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section update status of Handover Purchase Form                          ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()
        Dim trnSQL = conSQL.BeginTransaction()

        Try

            '--- Begin Update Handover Item Status
            '------------------------------------------------------------------------------------------------
            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL
            sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
            sqlCmd.Transaction = trnSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Update Handover_Item_Head  "
            strSQL = strSQL & "Set    PurchaseFormPrinted_Date = @status, "
            strSQL = strSQL & "       LastUpdated_By    = @lastupdated_by, "
            strSQL = strSQL & "       LastUpdated_Date  = GETDATE() "
            strSQL = strSQL & "Where  Company_Code      = @company_code "
            strSQL = strSQL & "And    Handover_SysNo    = @Handover_sysno "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@Handover_sysno", rStrHandoverSysNo)
            sqlCmd.Parameters.AddWithValue("@status", IIf(rBlnStatus, Now, DBNull.Value))
            sqlCmd.Parameters.AddWithValue("@lastupdated_by", GeneralManager.GetCurrentUserID)

            sqlCmd.ExecuteNonQuery()
            '------------------------------------------------------------------------------------------------
            '--- End Update Handover Item Status

            trnSQL.Commit()

        Catch ex As SqlException
            trnSQL.Rollback()
            rObjMessage.MsgCode = "UpdatingHandoverPurchaseFormStatus"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            trnSQL.Dispose()
            conSQL.Close()
            conSQL.Dispose()
        End Try

    End Sub

    Public Shared Sub UpdateHandoverItemInfo(ByVal rStrItem_Info As String, ByVal rStrItem_code As String, ByVal rStrsysNo As String, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section update status of Handover Purchase Form                          ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()
        Dim trnSQL = conSQL.BeginTransaction()

        Try

            '--- Begin Update Handover Item Status
            '------------------------------------------------------------------------------------------------
            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL
            sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
            sqlCmd.Transaction = trnSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = "
                UPDATE Handover_Item_Detail 
                SET Item_Info = @Item_Info
                WHERE Item_SysNo = @sysNo 
                  AND HandoverItemDetail_Status = @status 
                  And Item_code = @Item_code  
                  AND Status_Date = ( 
                      SELECT MAX(Status_Date) 
                      FROM Handover_Item_Detail 
                      WHERE Item_SysNo = @sysNo  
                        And Item_code = @Item_code  
                        AND HandoverItemDetail_Status = @status  
                  );
            "


            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@Item_Info", rStrItem_Info)
            sqlCmd.Parameters.AddWithValue("@sysNo", rStrsysNo)
            sqlCmd.Parameters.AddWithValue("@Item_code", rStrItem_code)
            sqlCmd.Parameters.AddWithValue("@status", GeneralManager.GetHandoverItemDetailStatusIssued)

            sqlCmd.ExecuteNonQuery()


            trnSQL.Commit()

        Catch ex As SqlException
            trnSQL.Rollback()
            rObjMessage.MsgCode = "UpdateHandoverItemInfo"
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

#Region "Public Functions (Handover Item Detail)"

    Public Shared Function GetHandoverItemDetail(ByVal rStrCompanyCode As String, ByVal rStrHandoverSysNo As String, ByVal rIntSequence As Integer, ByRef rObjMessage As MessageObject) As HandoverItem

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a Handover item detail                                     ---
        '-----------------------------------------------------------------------------------------

        Dim objHandoverItem As HandoverItem = Nothing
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
            strSQL = strSQL & "From   Handover_Item_Detail "
            strSQL = strSQL & "Where  (Company_Code     = @company_code) "
            strSQL = strSQL & "And    (Handover_SysNo   = @handover_sysno) "
            strSQL = strSQL & "And    (Sequence         = @sequence) "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rStrCompanyCode
            sqlCmd.Parameters.Add("@handover_sysno", SqlDbType.VarChar).Value = rStrHandoverSysNo
            sqlCmd.Parameters.AddWithValue("@sequence", rIntSequence)

            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objHandoverItem = New HandoverItem()
                objHandoverItem.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objHandoverItem.Handover_SysNo = sqlReader.GetString(sqlReader.GetOrdinal("Handover_SysNo"))
                objHandoverItem.Sequence = sqlReader.GetInt32(sqlReader.GetOrdinal("Sequence"))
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
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("HandoverItemDetail_Status")).Equals(DBNull.Value)) Then
                    objHandoverItem.ItemDetail_Status = sqlReader.GetString(sqlReader.GetOrdinal("HandoverItemDetail_Status"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Status_Date")).Equals(DBNull.Value)) Then
                    objHandoverItem.Status_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("Status_Date"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Status_Remark")).Equals(DBNull.Value)) Then
                    objHandoverItem.Status_Remark = sqlReader.GetString(sqlReader.GetOrdinal("Status_Remark"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("EntityGroup_Code")).Equals(DBNull.Value)) Then
                    objHandoverItem.Entity_Group_Code = sqlReader.GetString(sqlReader.GetOrdinal("EntityGroup_Code"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("IsDispose")).Equals(DBNull.Value)) Then
                    objHandoverItem.Is_Dispose = sqlReader.GetString(sqlReader.GetOrdinal("IsDispose"))
                End If
            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingHandoverItemDetail"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return objHandoverItem
    End Function

    Public Shared Function GetHandoverItemDetails(ByVal rStrCompanyCode As String, ByVal rStrHandoverSysNo As String, ByVal rStrRequestSysNo As String,
                                                  ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of HandoverItem)

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a handover item details                                    ---
        '-----------------------------------------------------------------------------------------

        'Dim dtsDataSet As New DataSet
        'Dim sqlAdapter As SqlDataAdapter
        Dim lstHandoverItems As List(Of HandoverItem) = New List(Of HandoverItem)
        Dim objHandoverItem As HandoverItem = Nothing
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
            strSQL = strSQL & " Select a.*, b.Description As ItemDetail_Status_Desc, m.defaultLocation,m.[Location] "
            strSQL = strSQL & " From Handover_Item_Detail As a "
            strSQL = strSQL & "     Left Join Handover_Item_Head As h On a.Company_Code = h.Company_Code And a.Handover_SysNo = h.Handover_SysNo  "
            strSQL = strSQL & "     Left Join SYS_HandoverItemDetailStatus As b On a.Company_Code = b.Company_Code And a.HandoverItemDetail_Status = b.Code and b.Culture_Code = @culture_code "
            strSQL = strSQL & "     Left Join Item_MobilePhone_Head m on (m.MobilePhone_SysNo = a.Item_SysNo And a.item_code = @GetItemMobilePhone ) "
            strSQL = strSQL & " Where  (a.Company_Code    = @company_code) "
            If Not String.IsNullOrEmpty(rStrHandoverSysNo) Then
                strSQL = strSQL & " And    (a.Handover_SysNo  = @Handover_SysNo) "
            ElseIf Not String.IsNullOrEmpty(rStrRequestSysNo) Then
                strSQL = strSQL & " And    (h.Request_SysNo   = @Request_SysNo) "
            End If
            strSQL = strSQL & "Order by  " & GetHandoverItemDetailTableSortBy(rStrSort)
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rStrCompanyCode
            sqlCmd.Parameters.Add("@GetItemMobilePhone", SqlDbType.VarChar).Value = GeneralManager.GetItemMobilePhone

            sqlCmd.Parameters.Add("@handover_sysno", SqlDbType.VarChar).Value = IIf(String.IsNullOrEmpty(rStrHandoverSysNo), String.Empty, rStrHandoverSysNo)
            sqlCmd.Parameters.Add("@Request_SysNo", SqlDbType.VarChar).Value = IIf(String.IsNullOrEmpty(rStrRequestSysNo), String.Empty, rStrRequestSysNo)
            sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)

            'sqlAdapter = New SqlDataAdapter(sqlCmd)
            'sqlAdapter.Fill(dtsDataSet)

            Using AppMonLogging.StepWithProfiler("HandoverManager", "GetHandoverItemDetails", sqlCmd.Parameters, sqlCmd.CommandText)
                sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)
            End Using



            While sqlReader.Read()
                objHandoverItem = New HandoverItem()
                objHandoverItem.Sequence = sqlReader.GetInt32(sqlReader.GetOrdinal("Sequence"))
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
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("HandoverItemDetail_Status")).Equals(DBNull.Value)) Then
                    objHandoverItem.ItemDetail_Status = sqlReader.GetString(sqlReader.GetOrdinal("HandoverItemDetail_Status"))

                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ItemDetail_Status_Desc")).Equals(DBNull.Value)) Then
                    objHandoverItem.ItemDetail_Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("ItemDetail_Status_Desc"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Status_Date")).Equals(DBNull.Value)) Then
                    objHandoverItem.Status_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("Status_Date")).ToString(GeneralManager.GetDateTimeEntryFormatConfig)
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Status_Remark")).Equals(DBNull.Value)) Then
                    objHandoverItem.Status_Remark = sqlReader.GetString(sqlReader.GetOrdinal("Status_Remark"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("item_SysNo")).Equals(DBNull.Value)) Then
                    objHandoverItem.Item_SysNo = sqlReader.GetString(sqlReader.GetOrdinal("item_SysNo"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("item_info")).Equals(DBNull.Value)) Then
                    objHandoverItem.Item_Info = sqlReader.GetString(sqlReader.GetOrdinal("item_info"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("mobileplan_sysNo")).Equals(DBNull.Value)) Then
                    objHandoverItem.MobilePlan_SysNo = sqlReader.GetString(sqlReader.GetOrdinal("MobilePlan_SysNo"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("EntityGroup_Code")).Equals(DBNull.Value)) Then
                    objHandoverItem.Entity_Group_Code = sqlReader.GetString(sqlReader.GetOrdinal("EntityGroup_Code"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("isDispose")).Equals(DBNull.Value)) Then
                    objHandoverItem.Is_Dispose = sqlReader.GetString(sqlReader.GetOrdinal("isDispose"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Proc_Item_ID")).Equals(DBNull.Value)) Then
                    objHandoverItem.Proc_ItemID = sqlReader.GetInt64(sqlReader.GetOrdinal("Proc_Item_ID")).ToString()
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Proc_PRNo")).Equals(DBNull.Value)) Then
                    objHandoverItem.Proc_PRNo = sqlReader.GetString(sqlReader.GetOrdinal("Proc_PRNo"))
                End If
                If Not String.IsNullOrEmpty(objHandoverItem.Proc_ItemID) And
                {GeneralManager.GetHandoverItemDetailStatusPurchasing, GeneralManager.GetHandoverItemDetailStatusCancel}.Contains(objHandoverItem.ItemDetail_Status) Then
                    objHandoverItem.Proc_RequiredApproval = False
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("defaultLocation")).Equals(DBNull.Value)) Then
                    objHandoverItem.Item_Location_Default = sqlReader.GetString(sqlReader.GetOrdinal("defaultLocation"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Location")).Equals(DBNull.Value)) Then
                    objHandoverItem.Item_Location = sqlReader.GetString(sqlReader.GetOrdinal("Location"))
                End If
                lstHandoverItems.Add(objHandoverItem)
            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingHandoverItemDetails"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return lstHandoverItems
        'Return dtsDataSet

    End Function

    Public Shared Sub InsertUpdateHandoverItemDetail(ByVal rObjHandoverItem As HandoverItem, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section insert / update Handover Item Detail                             ---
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

            If rObjHandoverItem.Action = "INSERT" Then
                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Insert Into Handover_Item_Detail ( "
                strSQL = strSQL & "  Company_Code, "
                strSQL = strSQL & "  Handover_SysNo, "
                strSQL = strSQL & "  Sequence, "
                strSQL = strSQL & "  Item_Code, "
                strSQL = strSQL & "  Item_Description, "
                strSQL = strSQL & "  Item_Remark, "
                strSQL = strSQL & "  Quantity, "
                strSQL = strSQL & "  handoverItemDetail_Status, "
                strSQL = strSQL & "  Status_Date, "
                strSQL = strSQL & "  isDispose, "
                strSQL = strSQL & "  Status_Remark, "
                strSQL = strSQL & "  Proc_Item_ID, "
                strSQL = strSQL & "  Proc_PRNo "
                strSQL = strSQL & ") Values ( "
                strSQL = strSQL & "  @company_code, "
                strSQL = strSQL & "  @handover_sysno, "
                strSQL = strSQL & "  @sequence, "
                strSQL = strSQL & "  @item_code, "
                strSQL = strSQL & "  @item_description, "
                strSQL = strSQL & "  @item_remark, "
                strSQL = strSQL & "  @quantity, "
                strSQL = strSQL & "  @handoveritemdetail_status, "
                strSQL = strSQL & "  @status_date, "
                strSQL = strSQL & "  @is_dispose, "
                strSQL = strSQL & "  @status_remark, "
                strSQL = strSQL & "  @proc_itemid, "
                strSQL = strSQL & "  @proc_prno "
                strSQL = strSQL & ") "
                '------------------------------------------------------------------------------------------------
            Else
                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Update Handover_Item_Detail  "
                strSQL = strSQL & "Set    HandoverItemDetail_Status   = @handoveritemdetail_status, "
                strSQL = strSQL & "       Status_Date                 = @status_date, "
                strSQL = strSQL & "       Remark                      = @remark, "
                strSQL = strSQL & "       isDispose                   = @is_dispose, "
                strSQL = strSQL & "       Proc_Item_ID                = @proc_itemid, "
                strSQL = strSQL & "       Proc_PRNo                   = @proc_prno "
                strSQL = strSQL & "Where  Company_Code                = @company_code "
                strSQL = strSQL & "And    Handover_SysNo              = @handover_sysno "
                strSQL = strSQL & "And    Sequence                    = @sequence "
                '------------------------------------------------------------------------------------------------
            End If

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rObjHandoverItem.Company_Code
            sqlCmd.Parameters.Add("@handover_sysno", SqlDbType.VarChar).Value = rObjHandoverItem.Handover_SysNo
            sqlCmd.Parameters.AddWithValue("@sequence", rObjHandoverItem.Sequence)
            sqlCmd.Parameters.AddWithValue("@item_code", rObjHandoverItem.Item_Code)
            sqlCmd.Parameters.AddWithValue("@item_description", rObjHandoverItem.Item_Description)
            sqlCmd.Parameters.AddWithValue("@item_remark", rObjHandoverItem.Item_Remark)
            sqlCmd.Parameters.AddWithValue("@quantity", rObjHandoverItem.Quantity)
            sqlCmd.Parameters.AddWithValue("@handoveritemdetail_status", rObjHandoverItem.ItemDetail_Status)
            sqlCmd.Parameters.AddWithValue("@status_date", IIf(rObjHandoverItem.Status_Date = "", DBNull.Value, rObjHandoverItem.Status_Date))
            sqlCmd.Parameters.AddWithValue("@status_remark", rObjHandoverItem.Status_Remark)
            sqlCmd.Parameters.AddWithValue("@is_dispose", rObjHandoverItem.Is_Dispose)
            sqlCmd.Parameters.AddWithValue("@proc_itemid", rObjHandoverItem.Proc_ItemID)
            sqlCmd.Parameters.AddWithValue("@proc_prno", rObjHandoverItem.Proc_PRNo)

            sqlCmd.ExecuteNonQuery()

        Catch ex As SqlException
            If (ex.Number = 2627 Or ex.Number = 2601) Then
                rObjMessage.MsgCode = "DuplicationRecordHandoverItemDetail"
                rObjMessage.MsgType = "W"
            Else
                rObjMessage.MsgCode = "InsertingUpdatingHandoverItemDetail"
                rObjMessage.MsgType = "E"
            End If
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

    End Sub

    Public Shared Sub DeleteHandoverItemDetails(ByVal rStrCompanyCode As String, ByVal rStrHandoverSysNo As String, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section deletes Handover item details.                                   ---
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
            strSQL = strSQL & "Delete FROM Handover_Item_Detail "
            strSQL = strSQL & "Where  Company_Code      = @company_code and "
            strSQL = strSQL & "       Handover_SysNo     = @handover_sysno "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@handover_sysno", rStrHandoverSysNo)
            sqlCmd.ExecuteNonQuery()

        Catch ex As SqlException
            rObjMessage.MsgCode = "DeletingHandoverItemDetails"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

    End Sub

    Public Shared Function CheckRequestItemIsHandover(ByVal rStrCompanyCode As String, ByVal rStrRequestSysNo As String, ByVal rStrItemCode As String, ByRef rObjMessage As MessageObject) As Boolean

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds if request item is already in handover
        '---     True: Item is already handover                               ---
        '---     False: Item is not yet handover                               ---
        '-----------------------------------------------------------------------------------------
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim strSQL As String = ""
        CheckRequestItemIsHandover = True
        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""

            strSQL = strSQL & " SELECT DISTINCT RID.Request_SysNo ,RID.Item_code,RID.Quantity "
            strSQL = strSQL & "              FROM Request_Item_Detail RID "
            strSQL = strSQL & "               LEFT JOIN Handover_Item_Head HIH ON HIH.Request_SysNo = RID.Request_SysNo AND HIH.Company_Code = RID.Company_Code "
            strSQL = strSQL & "                                                   AND	HIH.Status <> @HandoverHeadStatusInactive "
            strSQL = strSQL & "               LEFT JOIN Handover_Item_Detail HID ON HIH.Handover_SysNo = HID.Handover_SysNo "
            strSQL = strSQL & "      									AND HID.Item_Code = RID.Item_Code "
            strSQL = strSQL & "      									AND HIH.Company_Code = HID.Company_Code "
            strSQL = strSQL & "      	        LEFT JOIN Item_Head As b		 On RID.Company_Code = b.Company_Code And RID.Item_Code = b.Code  "
            strSQL = strSQL & "               LEFT JOIN Master_ItemCategory As c	On RID.Company_Code = c.Company_Code and b.ItemCategory_Code = c.Code "
            strSQL = strSQL & " WHERE   RID.Company_Code = @company_code "
            strSQL = strSQL & "     and ItemForm_Code = @ItemFormPhysical "
            strSQL = strSQL & "     and RID.Request_SysNo = @RequestSysNo "
            strSQL = strSQL & "     and RID.Item_Code = @RequestItemCode "
            strSQL = strSQL & " GROUP BY RID.Request_SysNo ,RID.Item_code,RID.Quantity "
            strSQL = strSQL & " HAVING RID.Quantity > ISNULL(SUM(HID.Quantity),0) "

            '------------------------------------------------------------------------------------------------
            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()

            sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rStrCompanyCode
            sqlCmd.Parameters.Add("@ItemFormPhysical", SqlDbType.VarChar).Value = GeneralManager.GetItemFormPhysical
            sqlCmd.Parameters.Add("@HandoverHeadStatusInactive", SqlDbType.VarChar).Value = GeneralManager.GetRequestItemStatusInactive
            sqlCmd.Parameters.Add("@RequestSysNo", SqlDbType.VarChar).Value = rStrRequestSysNo
            sqlCmd.Parameters.Add("@RequestItemCode", SqlDbType.VarChar).Value = rStrItemCode

            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            If sqlReader.Read() Then
                CheckRequestItemIsHandover = False
            End If
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "CheckRequestItemIsHandover"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

    End Function

    Public Shared Function CheckItemUsedInHandover(ByVal rStrCompanyCode As String, ByVal rStrItemSysNo As String, ByRef rObjMessage As MessageObject) As Boolean

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds Request Items for popup.                                   ---
        '-----------------------------------------------------------------------------------------
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim strSQL As String = ""
        CheckItemUsedInHandover = False
        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""

            strSQL = strSQL & "Select Top 1 1 from Handover_Item_Detail a "
            strSQL = strSQL & "where a.Company_Code = @company_code "
            strSQL = strSQL & "  and a.Item_SysNo = @item_sysno "

            '------------------------------------------------------------------------------------------------
            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()

            sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rStrCompanyCode
            sqlCmd.Parameters.Add("@item_sysno", SqlDbType.VarChar).Value = rStrItemSysNo

            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            If sqlReader.Read() Then
                CheckItemUsedInHandover = True
            End If
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "CheckItemUsedInHandover"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

    End Function

    Public Shared Function GetHandoverDetailsByRequestItem(ByVal rStrCompanyCode As String, ByVal rStrRequestSysNo As String, ByVal rStrItemCode As String, ByRef rObjMessage As MessageObject) As HandoverItem

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds if request item is already in handover
        '---     True: Item is already handover                               ---
        '---     False: Item is not yet handover                               ---
        '-----------------------------------------------------------------------------------------
        Dim objHandoverItem As HandoverItem = Nothing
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

            strSQL = strSQL & " SELECT DISTINCT HIH.Company_Code,HIH.Handover_SysNo, HIH.Handover_RefNo, HIH.Created_By, d.User_Name "
            strSQL = strSQL & "              FROM Request_Item_Detail RID "
            strSQL = strSQL & "               LEFT JOIN Handover_Item_Head HIH ON HIH.Request_SysNo = RID.Request_SysNo AND HIH.Company_Code = RID.Company_Code "
            strSQL = strSQL & "                                                   AND	HIH.Status <> @HandoverHeadStatusInactive "
            strSQL = strSQL & "               LEFT JOIN Handover_Item_Detail HID ON HIH.Handover_SysNo = HID.Handover_SysNo "
            strSQL = strSQL & "      									AND HID.Item_Code = RID.Item_Code "
            strSQL = strSQL & "      									AND HIH.Company_Code = HID.Company_Code "
            strSQL = strSQL & "      	        LEFT JOIN Item_Head As b		 On RID.Company_Code = b.Company_Code And RID.Item_Code = b.Code  "
            strSQL = strSQL & "               LEFT JOIN Master_ItemCategory As c	On RID.Company_Code = c.Company_Code and b.ItemCategory_Code = c.Code "
            strSQL = strSQL & "               LEFT JOIN User_Head d on d.Company_Code = hih.Company_Code and d.User_ID = hih.Created_By	"
            strSQL = strSQL & " WHERE   RID.Company_Code = @company_code "
            strSQL = strSQL & "     and ItemForm_Code = @ItemFormPhysical "
            strSQL = strSQL & "     and RID.Request_SysNo = @RequestSysNo "
            strSQL = strSQL & "     and RID.Item_Code = @RequestItemCode "

            '------------------------------------------------------------------------------------------------
            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()

            sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rStrCompanyCode
            sqlCmd.Parameters.Add("@ItemFormPhysical", SqlDbType.VarChar).Value = GeneralManager.GetItemFormPhysical
            sqlCmd.Parameters.Add("@HandoverHeadStatusInactive", SqlDbType.VarChar).Value = GeneralManager.GetRequestItemStatusInactive
            sqlCmd.Parameters.Add("@RequestSysNo", SqlDbType.VarChar).Value = rStrRequestSysNo
            sqlCmd.Parameters.Add("@RequestItemCode", SqlDbType.VarChar).Value = rStrItemCode

            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            If sqlReader.Read() Then
                objHandoverItem = New HandoverItem()
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Company_Code")).Equals(DBNull.Value)) Then
                    objHandoverItem.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                    objHandoverItem.Handover_SysNo = sqlReader.GetString(sqlReader.GetOrdinal("Handover_SysNo"))
                    objHandoverItem.Handover_RefNo = sqlReader.GetString(sqlReader.GetOrdinal("Handover_RefNo"))
                    objHandoverItem.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
                    If Not (sqlReader.GetValue(sqlReader.GetOrdinal("User_Name")).Equals(DBNull.Value)) Then
                        objHandoverItem.Created_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("User_Name"))
                    End If
                End If
            End If
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "CheckRequestItemIsHandover"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return objHandoverItem

    End Function



    Public Shared Function GetHandoverItemDetail_MobilePhone(ByVal rStrSeq As String, ByVal rStrCompanyCode As String, ByVal rStrEmpId As String, ByRef rObjMessage As MessageObject) As HandoverItem

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a Handover Item record                                     ---
        '-----------------------------------------------------------------------------------------

        Dim objHandoverItem As HandoverItem = Nothing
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
            strSQL = strSQL & " SELECT DISTINCT "
            strSQL = strSQL & "		IH.Code as Item_Code, IH.Description as Item_Description, '' As Item_Info, '' As Item_Remark , 1 AS Quantity, '' As ItemDetail_Status, getdate() As Status_Date, '' As Status_Remark , '' As ItemSysNo, X.MobilePlan_SysNo "
            strSQL = strSQL & " FROM Request_Item_Head RIH"
            strSQL = strSQL & "	JOIN Handover_Item_Head HIH ON RIH.Request_SysNo =HIH.Request_SysNo  "
            strSQL = strSQL & "	JOIN (	SELECT hd.Handover_SysNo, MPD.MobilePlan_SysNo "
            strSQL = strSQL & "		FROM	Request_Item_Head RIH "
            strSQL = strSQL & "					JOIN Handover_Item_Head HIH ON RIH.Request_SysNo =HIH.Request_SysNo		"
            strSQL = strSQL & "					JOIN Handover_Item_Detail HD  ON HD.Handover_SysNo =HIH.Handover_SysNo "
            strSQL = strSQL & "					JOIN Item_MobilePlan_Detail MPD ON MPD.MobilePlan_SysNo = HD.Item_SysNo "
            strSQL = strSQL & "			WHERE Emp_ID = @emp_id AND "
            strSQL = strSQL & "				HIH. Status <> @inactive_status AND  "
            strSQL = strSQL & "				RIH. Status <> @inactive_status  AND   "
            strSQL = strSQL & "				ComeWithMobilePhone = @yes_code AND "
            strSQL = strSQL & "				(ISNULL(MobilePhoneIssued,'') = '' OR MobilePhoneIssued = @no_code) AND "
            strSQL = strSQL & "				MPD.Status =@active_status AND  "
            strSQL = strSQL & "				HD.HandoverItemDetail_Status = @issued_status AND MPD.sequence<>'1'  "
            strSQL = strSQL & "		)X ON X.Handover_SysNo =HIH.Handover_SysNo "
            strSQL = strSQL & "	 JOIN	Handover_Item_Detail HD   ON X.Handover_SysNo =HIH.Handover_SysNo"
            strSQL = strSQL & "	 JOIN	Item_Head IH              ON IH.Code =HD.Item_Code"
            strSQL = strSQL & " WHERE	Emp_ID =@emp_id AND"
            strSQL = strSQL & "		HIH. Status <> @inactive_status AND   "
            strSQL = strSQL & "		RIH. Status <> @inactive_status  AND      "
            strSQL = strSQL & "		IH. Status <> @inactive_status  AND     "
            strSQL = strSQL & "		HD.Item_Code = @mobile_phone_code AND "
            strSQL = strSQL & "		HD.HandoverItemDetail_Status <> @issued_status   "
            strSQL = strSQL & "   And    (HIH.ItemProvider_Code In "
            strSQL = strSQL & "            (Select ItemProvider_Code From User_ItemProvider "
            strSQL = strSQL & "               Where Company_Code  = RIH.Company_Code "
            strSQL = strSQL & "               And   User_ID       = @user_id) ) "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rStrCompanyCode
            sqlCmd.Parameters.Add("@inactive_status", SqlDbType.VarChar).Value = GeneralManager.GetStatusInactive
            sqlCmd.Parameters.Add("@active_status", SqlDbType.VarChar).Value = GeneralManager.GetStatusActive
            sqlCmd.Parameters.Add("@issued_status", SqlDbType.VarChar).Value = GeneralManager.GetHandoverItemDetailStatusIssued
            sqlCmd.Parameters.Add("@mobile_phone_code", SqlDbType.VarChar).Value = GeneralManager.GetItemMobilePhone
            sqlCmd.Parameters.Add("@yes_code", SqlDbType.VarChar).Value = GeneralManager.GetYesCode
            sqlCmd.Parameters.Add("@no_code", SqlDbType.VarChar).Value = GeneralManager.GetNoCode
            sqlCmd.Parameters.Add("@emp_id", SqlDbType.VarChar).Value = rStrEmpId
            sqlCmd.Parameters.Add("@user_id", SqlDbType.VarChar).Value = GeneralManager.GetCurrentUserID

            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            If sqlReader.Read() Then
                objHandoverItem = New HandoverItem()
                objHandoverItem.Sequence = rStrSeq

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Quantity")).Equals(DBNull.Value)) Then
                    objHandoverItem.Quantity = sqlReader.GetInt32(sqlReader.GetOrdinal("Quantity"))
                End If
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
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("MobilePlan_SysNo")).Equals(DBNull.Value)) Then
                    objHandoverItem.MobilePlan_SysNo = sqlReader.GetString(sqlReader.GetOrdinal("MobilePlan_SysNo"))
                End If


            End If
            sqlReader.Close()
            Return objHandoverItem
        Catch ex As SqlException
            rObjMessage.MsgCode = "GetHandoverItemDetail_MobilePhone"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

    End Function

    Public Shared Function GetHandoverItemDetailsByEmployeeID(ByVal rStrCompanyCode As String, ByVal rStrEmployeeID As String,
                                                 ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of HandoverItem)

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a handover item details                                    ---
        '-----------------------------------------------------------------------------------------

        'Dim dtsDataSet As New DataSet
        'Dim sqlAdapter As SqlDataAdapter
        Dim lstHandoverItems As List(Of HandoverItem) = New List(Of HandoverItem)
        Dim objHandoverItem As HandoverItem = Nothing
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
            strSQL = strSQL & "SELECT  CASE WHEN No <> 1 THEN '' ELSE  Description END ItemProviderDesc,* FROM( "
            strSQL = strSQL & "Select ROW_NUMBER ()OVER(PARTITION BY  SIP.Description ORDER BY Item_Code) No, a.Sequence, HIH.Handover_SysNo ,  HIH.Request_SysNo , HIH.ItemProvider_Code, "
            strSQL = strSQL & "       a.Item_Code, a.Item_Description, a.Item_Info , a.item_Remark, a.Quantity,a.item_SysNo,  "
            strSQL = strSQL & "       a.HandoverItemDetail_Status, b.Description As ItemDetail_Status_Desc,  "
            strSQL = strSQL & "       a.Status_Date, a.status_Remark,SIP.Description  "
            strSQL = strSQL & "FROM Request_Item_Head RIH"
            strSQL = strSQL & "	  JOIN Handover_Item_Head HIH ON  RIH.Company_Code = HIH.Company_Code And RIH.Request_SysNo = HIH.Request_SysNo "
            strSQL = strSQL & "	  JOIN Handover_Item_Detail a ON  RIH.Company_Code = a.Company_Code And HIH.Handover_SysNo = a.Handover_SysNo "
            strSQL = strSQL & "	  Left Join SYS_HandoverItemDetailStatus As b On a.Company_Code = b.Company_Code And a.HandoverItemDetail_Status = b.Code	and b.Culture_Code = @culture_code "
            strSQL = strSQL & "	  LEFT JOIN SYS_ItemProvider SIP ON  RIH.Company_Code = SIP.Company_Code And SIP.Code = HIH.ItemProvider_Code and SIP.Culture_Code = @culture_code "
            strSQL = strSQL & "WHERE	a.HandoverItemDetail_Status   =   @HandoverItemDetailStatusIssued "
            strSQL = strSQL & "	    AND HIH.Status                  <>  @HandoverItemInactiveStatus "
            strSQL = strSQL & "	    AND RIH.Status                  <>  @RequestItemInactiveStatus "
            strSQL = strSQL & "	    AND Emp_ID                      =   ISNULL(@Emp_ID,'')  "
            strSQL = strSQL & ")X "
            'strSQL = strSQL & "Order by  " & GetHandoverItemDetailTableSortBy(rStrSort)
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rStrCompanyCode
            sqlCmd.Parameters.Add("@Emp_ID", SqlDbType.VarChar).Value = IIf(rStrEmployeeID = "", DBNull.Value, rStrEmployeeID)
            sqlCmd.Parameters.Add("@HandoverItemDetailStatusIssued", SqlDbType.VarChar).Value = GeneralManager.GetHandoverItemDetailStatusIssued
            sqlCmd.Parameters.Add("@HandoverItemInactiveStatus", SqlDbType.VarChar).Value = GeneralManager.GetHandoverItemStatusInactive
            sqlCmd.Parameters.Add("@RequestItemInactiveStatus", SqlDbType.VarChar).Value = GeneralManager.GetRequestItemStatusInactive
            sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)

            Using AppMonLogging.StepWithProfiler("HandoverManager", "GetHandoverItemDetailsByEmployeeID", sqlCmd.Parameters, sqlCmd.CommandText)
                sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)
            End Using



            While sqlReader.Read()
                objHandoverItem = New HandoverItem()
                objHandoverItem.Sequence = sqlReader.GetInt32(sqlReader.GetOrdinal("Sequence"))
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Item_Code")).Equals(DBNull.Value)) Then
                    objHandoverItem.Item_Code = sqlReader.GetString(sqlReader.GetOrdinal("Item_Code"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Request_SysNo")).Equals(DBNull.Value)) Then
                    objHandoverItem.Request_SysNo = sqlReader.GetString(sqlReader.GetOrdinal("Request_SysNo"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Handover_SysNo")).Equals(DBNull.Value)) Then
                    objHandoverItem.Handover_SysNo = sqlReader.GetString(sqlReader.GetOrdinal("Handover_SysNo"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Item_SysNo")).Equals(DBNull.Value)) Then
                    objHandoverItem.Item_SysNo = sqlReader.GetString(sqlReader.GetOrdinal("Item_SysNo"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Item_Description")).Equals(DBNull.Value)) Then
                    objHandoverItem.Item_Description = sqlReader.GetString(sqlReader.GetOrdinal("Item_Description"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Item_Remark")).Equals(DBNull.Value)) Then
                    objHandoverItem.Item_Remark = sqlReader.GetString(sqlReader.GetOrdinal("Item_Remark"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Item_Info")).Equals(DBNull.Value)) Then
                    objHandoverItem.Item_Info = sqlReader.GetString(sqlReader.GetOrdinal("Item_Info"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Quantity")).Equals(DBNull.Value)) Then
                    objHandoverItem.Quantity = sqlReader.GetInt32(sqlReader.GetOrdinal("Quantity"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("HandoverItemDetail_Status")).Equals(DBNull.Value)) Then
                    objHandoverItem.ItemDetail_Status = sqlReader.GetString(sqlReader.GetOrdinal("HandoverItemDetail_Status"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ItemDetail_Status_Desc")).Equals(DBNull.Value)) Then
                    objHandoverItem.ItemDetail_Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("ItemDetail_Status_Desc"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Status_Date")).Equals(DBNull.Value)) Then
                    objHandoverItem.Status_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("Status_Date")).ToString(GeneralManager.GetDateTimeEntryFormatConfig)
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Status_Remark")).Equals(DBNull.Value)) Then
                    objHandoverItem.Status_Remark = sqlReader.GetString(sqlReader.GetOrdinal("Status_Remark"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ItemProvider_Code")).Equals(DBNull.Value)) Then
                    objHandoverItem.ItemProvider_Code = sqlReader.GetString(sqlReader.GetOrdinal("ItemProvider_Code"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ItemProviderDesc")).Equals(DBNull.Value)) Then
                    objHandoverItem.ItemProvider_Desc = sqlReader.GetString(sqlReader.GetOrdinal("ItemProviderDesc"))
                End If

                lstHandoverItems.Add(objHandoverItem)
            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingHandoverItemDetails"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return lstHandoverItems
        'Return dtsDataSet

    End Function

    Public Shared Sub UpdateHandoverDetailStatus(ByVal rStrCompanyCode As String,
                                                 ByVal rStrItemSysNo As String, ByVal rStrStatus As String,
                                                 ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section update status of Handover Purchase Form                          ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""
        Dim sqlReader As SqlDataReader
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
            strSQL = <value>
                  UPDATE  Handover_Item_Detail
                  SET		HandoverItemDetail_Status = @Status,
		                    Status_Date = GETDATE() 
                  OUTPUT deleted.Handover_SysNo
                  WHERE	Company_Code  = @company_code
		                  AND Item_SysNo  = @Item_SysNo
		                  AND HandoverItemDetail_Status 
			                  NOT IN (SELECT Code FROM SYS_HandoverItemDetailStatus WHERE NextStatus = '' and Culture_Code = @culture_code )  
               </value>
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@Item_SysNo", rStrItemSysNo)
            sqlCmd.Parameters.AddWithValue("@Status", rStrStatus)
            sqlCmd.Parameters.AddWithValue("@lastupdated_by", GeneralManager.GetCurrentUserID)
            sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)

            sqlReader = sqlCmd.ExecuteReader()

            If sqlReader.Read() Then rObjMessage.ReturnKey = sqlReader.GetString(sqlReader.GetOrdinal("Handover_SysNo"))
            sqlReader.Close()
            trnSQL.Commit()
        Catch ex As SqlException
            trnSQL.Rollback()
            rObjMessage.MsgCode = "UpdateHandoverDetailStatus"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            trnSQL.Dispose()
            conSQL.Close()
            conSQL.Dispose()
        End Try

    End Sub

    Public Shared Sub UpdateHandoverEmailKey(ByVal rObjHandoverItem As HandoverItem, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section update email key                                                 ---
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
            strSQL = ""
            strSQL = strSQL & "Update Handover_Item_Head  "
            strSQL = strSQL & "Set    Email_Key    = @email_key, "
            strSQL = strSQL & "       LastUpdated_By    = @lastupdated_by, "
            strSQL = strSQL & "       LastUpdated_Date  = getdate() "
            strSQL = strSQL & "Where  Company_Code      = @company_code and "
            strSQL = strSQL & "       Handover_SysNo    = @handover_sysno "

            sqlCmd.CommandText = strSQL

            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rObjHandoverItem.Company_Code)
            sqlCmd.Parameters.AddWithValue("@handover_sysno", rObjHandoverItem.Handover_SysNo)
            sqlCmd.Parameters.AddWithValue("@email_key", rObjHandoverItem.Email_Key)
            sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjHandoverItem.LastUpdated_By)
            sqlCmd.ExecuteNonQuery()
            trnSQL.Commit()

        Catch ex As SqlException
            trnSQL.Rollback()
            rObjMessage.MsgCode = "UpdatingHandoverEmailKey"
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

#Region "Public Functions (Handover Item Detail History)"
    Public Shared Function GetHandoverItemDetails_History(ByVal rStrCompanyCode As String, ByVal rStrHandoverSysNo As String,
                                                    ByRef rObjMessage As MessageObject) As List(Of HandoverItem)

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a handover item details                                    ---
        '-----------------------------------------------------------------------------------------

        'Dim dtsDataSet As New DataSet
        'Dim sqlAdapter As SqlDataAdapter
        Dim lstHandoverItems As List(Of HandoverItem) = New List(Of HandoverItem)
        Dim objHandoverItem As HandoverItem = Nothing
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
		                Select		DISTINCT ROW_NUMBER() OVER(Partition BY a.Handover_SysNo,a.Company_Code, a.Sequence ORDER BY creation_date DESC ) AS Row, 
					                a.Handover_SysNo ,a.Sequence, a.Item_Code, a.Item_Description, a.item_Remark, a.Quantity, 
					                a.HandoverItemDetail_Status, b.Description As ItemDetail_Status_Desc, 
					                a.Status_Date, a.status_Remark , a.item_SysNo, a.item_info , a.mobileplan_SysNo
		                From	Handover_Item_Detail_History As a 
				                JOIN  Handover_Item_Detail hid on a.Handover_SysNo =hid.Handover_SysNo and a.Item_Code =hid.Item_Code and a.HandoverItemDetail_Status =hid.HandoverItemDetail_Status and ISNULL(a.Item_Info,'') = ISNULL(hid.Item_Info,'') AND hid.status_date=a.status_date 
				                Left Join SYS_HandoverItemDetailStatus As b On a.Company_Code = b.Company_Code And a.HandoverItemDetail_Status = b.Code and b.Culture_Code =  @culture_code
		                Where  (a.Company_Code    = @company_code) 
				                And    (a.Handover_SysNo  =  @handover_sysno) and CAST(creation_date as DATE) = CAST(getdate() as DATE) 
                  )x 
                  WHERE Row = 1 
               </string>.Value()

            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rStrCompanyCode
            sqlCmd.Parameters.Add("@handover_sysno", SqlDbType.VarChar).Value = rStrHandoverSysNo
            sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)

            'sqlAdapter = New SqlDataAdapter(sqlCmd)
            'sqlAdapter.Fill(dtsDataSet)

            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objHandoverItem = New HandoverItem()
                objHandoverItem.Sequence = sqlReader.GetInt32(sqlReader.GetOrdinal("Sequence"))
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
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("HandoverItemDetail_Status")).Equals(DBNull.Value)) Then
                    objHandoverItem.ItemDetail_Status = sqlReader.GetString(sqlReader.GetOrdinal("HandoverItemDetail_Status"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ItemDetail_Status_Desc")).Equals(DBNull.Value)) Then
                    objHandoverItem.ItemDetail_Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("ItemDetail_Status_Desc"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Status_Date")).Equals(DBNull.Value)) Then
                    objHandoverItem.Status_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("Status_Date")).ToString(GeneralManager.GetDateTimeEntryFormatConfig)
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Status_Remark")).Equals(DBNull.Value)) Then
                    objHandoverItem.Status_Remark = sqlReader.GetString(sqlReader.GetOrdinal("Status_Remark"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("item_SysNo")).Equals(DBNull.Value)) Then
                    objHandoverItem.Item_SysNo = sqlReader.GetString(sqlReader.GetOrdinal("item_SysNo"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("item_info")).Equals(DBNull.Value)) Then
                    objHandoverItem.Item_Info = sqlReader.GetString(sqlReader.GetOrdinal("item_info"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("mobileplan_sysNo")).Equals(DBNull.Value)) Then
                    objHandoverItem.MobilePlan_SysNo = sqlReader.GetString(sqlReader.GetOrdinal("MobilePlan_SysNo"))
                End If
                lstHandoverItems.Add(objHandoverItem)
            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingHandoverItemDetailsHistory"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return lstHandoverItems
        'Return dtsDataSet

    End Function
#End Region



End Class
