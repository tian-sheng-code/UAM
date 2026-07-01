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
      Case "status"
        Return "f.Status"
      Case "status desc"
        Return "f.Status Desc"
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
      strSQL = strSQL & "       a.Request_SysNo, b.Request_RefNo, c.Emp_ID, "
      strSQL = strSQL & "       a.ItemProvider_Code, f.Description as ItemProvider_Desc, "
      strSQL = strSQL & "       a.Status, g.Description as Status_Desc, "
      strSQL = strSQL & "       a.Created_By, a.Creation_Date, a.LastUpdated_By, a.LastUpdated_Date "
      strSQL = strSQL & "From   Handover_Item_Head As a "
      strSQL = strSQL & "         Left Join Request_Item_Head As b            On a.Company_Code = b.Company_Code And a.Request_SysNo = b.Request_SysNo "
      strSQL = strSQL & "         Left Join Employee_Head As c                On a.Company_Code = c.Company_Code And b.Emp_ID = c.Emp_ID"
      strSQL = strSQL & "         Left Join SYS_ItemProvider As f             On a.Company_Code = f.Company_Code And a.ItemProvider_Code = f.Code "
      strSQL = strSQL & "         Left Join SYS_HandoverItemHeadStatus As g   On a.Company_Code = g.Company_Code And a.Status = g.Code "
      strSQL = strSQL & "Where  (a.Company_Code   = @company_code) "
      strSQL = strSQL & "And    (a.Handover_SysNo  = @handover_sysno) "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rStrCompanyCode
      sqlCmd.Parameters.Add("@handover_sysno", SqlDbType.VarChar).Value = rStrHandoverSysNo

      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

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

  Public Shared Function GetHandoverItems(ByVal rStrCompanyCode As String, ByVal rStrEmployeeID As String, ByVal rStrEmployeeName As String, _
                                          ByVal rStrReportingToName As String, ByVal rStrHODName As String, _
                                          ByVal rStrHandoverRefNo As String, ByVal rStrRequestRefNo As String, ByVal rStrItemProvider As String, _
                                          ByVal rStrDateFrom As String, ByVal rStrDateTo As String, _
                                          ByVal rStrStatus As String, ByVal rStrUserID As String, _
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

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Select a.Company_Code, a.Handover_SysNo, a.Handover_RefNo, b.Request_RefNo, "
      strSQL = strSQL & "       c.Emp_ID, c.Emp_Name, d.Emp_Name as ReportingTo_Name, e.Emp_Name as HOD_Name, "
      strSQL = strSQL & "       a.ItemProvider_Code, f.Description as ItemProvider_Desc, "
      strSQL = strSQL & "       a.Status, g.Description as Status_Desc, "
      strSQL = strSQL & "       a.Created_By, a.Creation_Date, a.LastUpdated_By, a.LastUpdated_Date "
      strSQL = strSQL & "From   Handover_Item_Head As a "
      strSQL = strSQL & "         Left Join Request_Item_Head As b            On a.Company_Code = b.Company_Code And a.Request_SysNo = b.Request_SysNo "
      strSQL = strSQL & "         Left Join Employee_Head As c                On a.Company_Code = c.Company_Code And b.Emp_ID = c.Emp_ID"
      strSQL = strSQL & "         Left Join Employee_Head As d                On a.Company_Code = d.Company_Code And c.Reporting_To = d.Emp_ID "
      strSQL = strSQL & "         Left Join Employee_Head As e                On a.Company_Code = e.Company_Code And c.HOD_ID = e.Emp_ID "
      strSQL = strSQL & "         Left Join SYS_ItemProvider As f             On a.Company_Code = f.Company_Code And a.ItemProvider_Code = f.Code "
      strSQL = strSQL & "         Left Join SYS_HandoverItemHeadStatus As g   On a.Company_Code = g.Company_Code And a.Status = g.Code "
      strSQL = strSQL & "Where  (a.Company_Code             = @company_code) "
      strSQL = strSQL & "And    (c.Emp_ID                   Like '%' +RTRIM(@emp_id)+ '%' Or @emp_id Is Null) "
      strSQL = strSQL & "And    (c.Emp_Name                 Like '%' +RTRIM(@emp_name)+ '%' Or @emp_name Is Null) "
      strSQL = strSQL & "And    (d.Emp_Name                 Like '%' +RTRIM(@reportingto_name)+ '%' Or @reportingto_name Is Null) "
      strSQL = strSQL & "And    (e.Emp_Name                 Like '%' +RTRIM(@hod_name)+ '%' Or @hod_name Is Null) "
      strSQL = strSQL & "And    (a.Handover_RefNo           Like '%' +RTRIM(@handover_refno)+ '%' Or @handover_refno Is Null) "
      strSQL = strSQL & "And    (b.Request_RefNo            Like '%' +RTRIM(@request_refno)+ '%'  Or @request_refno Is Null) "
      strSQL = strSQL & "And    (a.ItemProvider_Code        = @itemprovider_code Or @itemprovider_code Is Null) "
      strSQL = strSQL & "And    (a.Creation_Date            >= @date_from Or @date_from Is Null) "
      strSQL = strSQL & "And    (a.Creation_Date            <= @date_to Or @date_to Is Null) "
      strSQL = strSQL & "And    (a.Status                   = @status Or @status Is Null) "
      strSQL = strSQL & "And    (a.ItemProvider_Code In "
      strSQL = strSQL & "            (Select ItemProvider_Code From User_ItemProvider "
      strSQL = strSQL & "               Where Company_Code  = a.Company_Code "
      strSQL = strSQL & "               And   User_ID       = @user_id) ) "

      strSQL = strSQL & "Order by  " & GetHandoverItemTableSortBy(rStrSort)

      '------------------------------------------------------------------------------------------------
      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()

      sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rStrCompanyCode
      sqlCmd.Parameters.Add("@emp_id", SqlDbType.VarChar).Value = IIf(rStrEmployeeID Is Nothing, DBNull.Value, rStrEmployeeID)
      sqlCmd.Parameters.AddWithValue("@emp_name", IIf(rStrEmployeeName Is Nothing, DBNull.Value, rStrEmployeeName))
      sqlCmd.Parameters.AddWithValue("@reportingto_name", IIf(rStrReportingToName Is Nothing, DBNull.Value, rStrReportingToName))
      sqlCmd.Parameters.AddWithValue("@hod_name", IIf(rStrHODName Is Nothing, DBNull.Value, rStrHODName))
      sqlCmd.Parameters.Add("@handover_refno", SqlDbType.VarChar).Value = IIf(rStrHandoverRefNo Is Nothing, DBNull.Value, rStrHandoverRefNo)
      sqlCmd.Parameters.Add("@request_refno", SqlDbType.VarChar).Value = IIf(rStrRequestRefNo Is Nothing, DBNull.Value, rStrRequestRefNo)
      sqlCmd.Parameters.Add("@itemprovider_code", SqlDbType.VarChar).Value = IIf(rStrItemProvider = "", DBNull.Value, rStrItemProvider)
      sqlCmd.Parameters.AddWithValue("@date_from", IIf(rStrDateFrom = "", DBNull.Value, rStrDateFrom))
      sqlCmd.Parameters.AddWithValue("@date_to", IIf(rStrDateTo = "", DBNull.Value, rStrDateTo))
      sqlCmd.Parameters.Add("@status", SqlDbType.VarChar).Value = IIf(rStrStatus = "", DBNull.Value, rStrStatus)
      sqlCmd.Parameters.Add("@user_id", SqlDbType.VarChar).Value = rStrUserID

      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()

        objHandoverItem = New HandoverItem()
        objHandoverItem.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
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

    Dim lstHandoverItemDetail As List(Of HandoverItem)

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction()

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
        strSQL = strSQL & "  Created_By, "
        strSQL = strSQL & "  Creation_Date, "
        strSQL = strSQL & "  LastUpdated_By, "
        strSQL = strSQL & "  LastUpdated_Date "
        strSQL = strSQL & ") Values ( "
        strSQL = strSQL & "  @company_code, "
        strSQL = strSQL & "  @Handover_sysno, "
        strSQL = strSQL & "  @Handover_refno, "
        strSQL = strSQL & "  @request_sysno, "
        strSQL = strSQL & "  @itemprovider_code, "
        strSQL = strSQL & "  @status, "
        strSQL = strSQL & "  @created_by, "
        strSQL = strSQL & "  getdate(), "
        strSQL = strSQL & "  @lastupdated_by, "
        strSQL = strSQL & "  getdate() "
        strSQL = strSQL & ") "
        '------------------------------------------------------------------------------------------------
      Else
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "Update Handover_Item_Head  "
        strSQL = strSQL & "Set    Status            = @status, "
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

      For Each objHandoverItem As HandoverItem In lstHandoverItemDetail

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
          strSQL = strSQL & "  Status_Remark "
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
          strSQL = strSQL & "  @status_remark "
          strSQL = strSQL & ") "
          '------------------------------------------------------------------------------------------------
        Else
          '------------------------------------------------------------------------------------------------
          strSQL = ""
          strSQL = strSQL & "Update Handover_Item_Detail  "
          strSQL = strSQL & "Set    HandoverItemDetail_Status   = @handoveritemdetail_status, "
          strSQL = strSQL & "       Status_Date                 = @status_date, "
          strSQL = strSQL & "       Status_Remark               = @Status_remark "
          strSQL = strSQL & "Where  Company_Code                = @company_code "
          strSQL = strSQL & "And    Handover_SysNo              = @handover_sysno "
          strSQL = strSQL & "And    Sequence                    = @sequence "
          '------------------------------------------------------------------------------------------------
        End If

        sqlCmd.CommandText = strSQL
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rObjHandoverItem.Company_Code
        sqlCmd.Parameters.Add("@handover_sysno", SqlDbType.VarChar).Value = rObjHandoverItem.Handover_SysNo
        sqlCmd.Parameters.AddWithValue("@sequence", objHandoverItem.Sequence)
        sqlCmd.Parameters.AddWithValue("@item_code", objHandoverItem.Item_Code)
        sqlCmd.Parameters.AddWithValue("@item_description", objHandoverItem.Item_Description)
        sqlCmd.Parameters.AddWithValue("@Item_remark", objHandoverItem.Item_Remark)
        sqlCmd.Parameters.AddWithValue("@quantity", objHandoverItem.Quantity)
        sqlCmd.Parameters.AddWithValue("@handoveritemdetail_status", objHandoverItem.ItemDetail_Status)
        sqlCmd.Parameters.AddWithValue("@status_date", IIf(objHandoverItem.Status_Date = "", DBNull.Value, objHandoverItem.Status_Date))
        sqlCmd.Parameters.AddWithValue("@Status_remark", objHandoverItem.Status_Remark)
        sqlCmd.ExecuteNonQuery()
        '--------------------------------------------------------------------------------------------------

        '--- Update RequestItemDetail_Status
        '--------------------------------------------------------------------------------------------------
        If rObjHandoverItem.Action = "INSERT" Then
          If objHandoverItem.Item_Code <> "" Then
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
            sqlCmd.Parameters.AddWithValue("@requestitemdetail_status", GeneralManager.GetRequestItemDetailStatusFulfilled)
            sqlCmd.ExecuteNonQuery()
          End If
        End If
        '--------------------------------------------------------------------------------------------------

      Next
      '--------------------------------------------------------------------------------------------------
      '--- End Insert / Update Handover_Item_Detail
      '--------------------------------------------------------------------------------------------------

      '--------------------------------------------------------------------------------------------------
      '--- Begin Update Request_Item_Head_Status
      '--------------------------------------------------------------------------------------------------
      If rObjHandoverItem.Action = "INSERT" Then
        strSQL = ""
        strSQL = strSQL & "Select Count(Distinct a.Item_Code) "
        strSQL = strSQL & "From Request_Item_Detail As a "
        strSQL = strSQL & "       Left Join Item_Head As b				    On a.Company_Code = b.Company_Code And a.Item_Code = b.Code "
        strSQL = strSQL & "       Left Join Master_ItemCategory As c	On a.Company_Code = c.Company_Code and b.ItemCategory_Code = c.Code "
        strSQL = strSQL & "Where  (a.Company_Code               = @company_code) "
        strSQL = strSQL & "And		(a.Request_SysNo		          = @request_sysno) "
        strSQL = strSQL & "And		(a.RequestItemDetail_Status		= @requestitemdetail_status) "
        strSQL = strSQL & "And		(c.ItemForm_Code              = @itemform_code) "
        '------------------------------------------------------------------------------------------------

        sqlCmd.CommandText = strSQL
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rObjHandoverItem.Company_Code
        sqlCmd.Parameters.Add("@request_sysno", SqlDbType.VarChar).Value = rObjHandoverItem.Request_SysNo
        sqlCmd.Parameters.Add("@requestitemdetail_status", SqlDbType.VarChar).Value = GeneralManager.GetRequestItemDetailStatusActive
        sqlCmd.Parameters.Add("@itemform_code", SqlDbType.VarChar).Value = GeneralManager.GetItemFormPhysical

        Dim intCount As Integer = sqlCmd.ExecuteScalar()

        If intCount = 0 Then
          '------------------------------------------------------------------------------------------------
          strSQL = ""
          strSQL = strSQL & "Update Request_Item_Head  "
          strSQL = strSQL & "Set    Status            = @status, "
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
        End If
      End If
      '--------------------------------------------------------------------------------------------------
      '--- End Update Request_Item_Head_Status
      '--------------------------------------------------------------------------------------------------

      trnSQL.Commit()
      trnSQLLocked.Commit()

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
      Throw
    Finally
      trnSQL.Dispose()
      conSQL.Close()
      conSQL.Dispose()
      trnSQLLocked.Dispose()
      conSQLLocked.Close()
      conSQLLocked.Dispose()
    End Try

    rObjMessage.ReturnKey = rObjHandoverItem.Handover_SysNo

  End Sub

  Public Shared Sub UpdateHandoverItemStatus(ByVal rObjHandoverItem As HandoverItem, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section update status of Handover Item                                   ---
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


      '--- Begin Update Request Item & Details if Status = Inactive
      '--------------------------------------------------------------------------------------------------
      If rObjHandoverItem.Status = GeneralManager.GetHandoverItemStatusInactive Then

        'Begin Update Request Item Detail
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "Select a.Item_Code "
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

        If sqlReader.HasRows Then
          Dim lstItemCode As New List(Of String)
          Dim strItemCode As String = ""

          While sqlReader.Read()
            strItemCode = sqlReader.GetString(sqlReader.GetOrdinal("Item_Code"))
            lstItemCode.Add(strItemCode)
          End While
          sqlReader.Close()

          For Each strItemCode In lstItemCode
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
            sqlCmd.Parameters.Add("@item_code", SqlDbType.VarChar).Value = strItemCode
            sqlCmd.Parameters.AddWithValue("@requestitemdetail_status", GeneralManager.GetRequestItemDetailStatusActive)
            sqlCmd.ExecuteNonQuery()
          Next
        End If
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
        strSQL = strSQL & "And		(a.RequestItemDetail_Status		= @requestitemdetail_status) "
        strSQL = strSQL & "And		(c.ItemForm_Code              = @itemform_code) "
        '------------------------------------------------------------------------------------------------

        sqlCmd.CommandText = strSQL
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rObjHandoverItem.Company_Code
        sqlCmd.Parameters.Add("@request_sysno", SqlDbType.VarChar).Value = rObjHandoverItem.Request_SysNo
        sqlCmd.Parameters.Add("@requestitemdetail_status", SqlDbType.VarChar).Value = GeneralManager.GetRequestItemDetailStatusActive
        sqlCmd.Parameters.Add("@itemform_code", SqlDbType.VarChar).Value = GeneralManager.GetItemFormPhysical

        Dim intCount As Integer = sqlCmd.ExecuteScalar()

        If intCount > 0 Then
          '------------------------------------------------------------------------------------------------
          strSQL = ""
          strSQL = strSQL & "Update Request_Item_Head  "
          strSQL = strSQL & "Set    Status            = @status, "
          strSQL = strSQL & "       LastUpdated_By    = @lastupdated_by, "
          strSQL = strSQL & "       LastUpdated_Date  = getdate() "
          strSQL = strSQL & "Where  Company_Code      = @company_code "
          strSQL = strSQL & "And    Request_SysNo     = @request_sysno "
          '------------------------------------------------------------------------------------------------

          sqlCmd.CommandText = strSQL
          sqlCmd.Parameters.Clear()
          sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rObjHandoverItem.Company_Code
          sqlCmd.Parameters.Add("@request_sysno", SqlDbType.VarChar).Value = rObjHandoverItem.Request_SysNo
          sqlCmd.Parameters.AddWithValue("@status", GeneralManager.GetRequestItemStatusActive)
          sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjHandoverItem.LastUpdated_By)
          sqlCmd.ExecuteNonQuery()
        End If
        '--------------------------------------------------------------------------------------------------
        'End Update Request Item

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

  Public Shared Function GetHandoverItemDetails(ByVal rStrCompanyCode As String, ByVal rStrHandoverSysNo As String, _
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
      strSQL = strSQL & "Select a.Sequence, a.Item_Code, a.Item_Description, a.item_Remark, a.Quantity, "
      strSQL = strSQL & "       a.HandoverItemDetail_Status, b.Description As ItemDetail_Status_Desc, "
      strSQL = strSQL & "       a.Status_Date, a.status_Remark "
      strSQL = strSQL & "From Handover_Item_Detail As a "
      strSQL = strSQL & "     Left Join SYS_HandoverItemDetailStatus As b On a.Company_Code = b.Company_Code And a.HandoverItemDetail_Status = b.Code "
      strSQL = strSQL & "Where  (a.Company_Code    = @company_code) "
      strSQL = strSQL & "And    (a.Handover_SysNo  = @handover_sysno) "

      strSQL = strSQL & "Order by  " & GetHandoverItemDetailTableSortBy(rStrSort)
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rStrCompanyCode
      sqlCmd.Parameters.Add("@handover_sysno", SqlDbType.VarChar).Value = rStrHandoverSysNo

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
        strSQL = strSQL & "  Remark "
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
        strSQL = strSQL & "  @status_remark "
        strSQL = strSQL & ") "
        '------------------------------------------------------------------------------------------------
      Else
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "Update Handover_Item_Detail  "
        strSQL = strSQL & "Set    HandoverItemDetail_Status   = @handoveritemdetail_status, "
        strSQL = strSQL & "       Status_Date                 = @status_date, "
        strSQL = strSQL & "       Remark                      = @remark "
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



  Public Shared Function GetHandoverItemDetailsByEmployeeID(ByVal rStrCompanyCode As String, ByVal rStrEmployeeID As String, _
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
      strSQL = strSQL & "SELECT  CASE WHEN No<> 1 THEN '' ELSE  Description END ItemProviderDesc,* FROM( "
      strSQL = strSQL & "Select ROW_NUMBER ()OVER(PARTITION BY  SIP.Description ORDER BY Item_Code) No, a.Sequence, a.Item_Code, a.Item_Description,a.Item_Info , a.item_Remark, a.Quantity,  "
      strSQL = strSQL & "       a.HandoverItemDetail_Status, b.Description As ItemDetail_Status_Desc,  "
      strSQL = strSQL & "       a.Status_Date, a.status_Remark,SIP.Description  "
      strSQL = strSQL & "FROM Request_Item_Head RIH"
      strSQL = strSQL & "	  JOIN Handover_Item_Head HIH ON  RIH.Company_Code = HIH.Company_Code And RIH.Request_SysNo = HIH.Request_SysNo "
      strSQL = strSQL & "	  JOIN Handover_Item_Detail a ON  RIH.Company_Code = a.Company_Code And HIH.Handover_SysNo = a.Handover_SysNo "
      strSQL = strSQL & "	  Left Join SYS_HandoverItemDetailStatus As b On a.Company_Code = b.Company_Code And a.HandoverItemDetail_Status = b.Code	"
      strSQL = strSQL & "	  LEFT JOIN SYS_ItemProvider SIP ON  RIH.Company_Code = SIP.Company_Code And SIP.Code = HIH.ItemProvider_Code 	"
      strSQL = strSQL & "WHERE	a.HandoverItemDetail_Status   =   @HandoverItemDetailStatusIssued "
      strSQL = strSQL & "	    AND HIH.Status                  <>  @HandoverItemInactiveStatus "
      strSQL = strSQL & "	    AND RIH.Status                  <>  @RequestItemInactiveStatus "
      strSQL = strSQL & "	    AND Emp_ID                      =   @Emp_ID  "
      strSQL = strSQL & ")X "
      'strSQL = strSQL & "Order by  " & GetHandoverItemDetailTableSortBy(rStrSort)
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rStrCompanyCode
      sqlCmd.Parameters.Add("@Emp_ID", SqlDbType.VarChar).Value = rStrEmployeeID
      sqlCmd.Parameters.Add("@HandoverItemDetailStatusIssued", SqlDbType.VarChar).Value = GeneralManager.GetHandoverItemDetailStatusIssued
      sqlCmd.Parameters.Add("@HandoverItemInactiveStatus", SqlDbType.VarChar).Value = GeneralManager.GetHandoverItemStatusInactive
      sqlCmd.Parameters.Add("@RequestItemInactiveStatus", SqlDbType.VarChar).Value = GeneralManager.GetRequestItemStatusInactive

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


#End Region

End Class
