Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic

Public Class ItemMobilePlanDB

#Region "Private Functions"

  Private Shared Function GetItemMobilePlanTableSortBy(ByVal rStrSort As String) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section sets sorting setting.                                             ---
    '-----------------------------------------------------------------------------------------

    Select Case rStrSort
      Case "Item_Code"
        Return "a.Item_Code"
      Case "Item_Code DESC"
        Return "a.Item_Code DESC"
      Case "Account_Number"
        Return "a.Account_Number"
      Case "Account_Number DESC"
        Return "a.Account_Number DESC"
      Case "Phone_Number"
        Return "a.Phone_Number"
      Case "Phone_Number DESC"
        Return "a.Phone_Number DESC"
      Case "OwnedCompany_Desc"
        Return "b.Short_Name"
      Case "OwnedCompany_Desc DESC"
        Return "b.Short_Name DESC"
      Case "ItemMobileProvider_Desc"
        Return "c.Description"
      Case "ItemMobileProvider_Desc DESC"
        Return "c.Description DESC"
      Case "Status_Desc"
        Return "d.Description"
      Case "Status_Desc DESC"
        Return "d.Description DESC"
      Case Else
        Return "a.Item_Code"
    End Select

  End Function

  Private Shared Function LoadItemMobilePlan(ByVal rSqlReader As SqlDataReader) As ItemMobilePlan
    '-----------------------------------------------------------------------------------------
    '---  This section load data from SqlDataReader.                                             ---
    '-----------------------------------------------------------------------------------------

    Dim objItemMobilePlan As ItemMobilePlan = New ItemMobilePlan()

    objItemMobilePlan.MobilePlan_SysNo = rSqlReader.GetString(rSqlReader.GetOrdinal("MobilePlan_SysNo"))
    objItemMobilePlan.Company_Code = rSqlReader.GetString(rSqlReader.GetOrdinal("Company_Code"))
    objItemMobilePlan.Item_Code = rSqlReader.GetString(rSqlReader.GetOrdinal("Item_Code"))
    objItemMobilePlan.Phone_Number = rSqlReader.GetString(rSqlReader.GetOrdinal("Phone_Number"))
    objItemMobilePlan.Account_Number = rSqlReader.GetString(rSqlReader.GetOrdinal("Account_Number"))
    objItemMobilePlan.Created_By = rSqlReader.GetString(rSqlReader.GetOrdinal("Created_By"))
    objItemMobilePlan.Created_By_Name = rSqlReader.GetString(rSqlReader.GetOrdinal("Created_By_Name"))
    objItemMobilePlan.Creation_Date = rSqlReader.GetDateTime(rSqlReader.GetOrdinal("Creation_Date"))
    objItemMobilePlan.ItemMobileProvider_Code = rSqlReader.GetString(rSqlReader.GetOrdinal("ItemMobileProvider_Code"))
    objItemMobilePlan.ItemMobileProvider_Desc = rSqlReader.GetString(rSqlReader.GetOrdinal("ItemMobileProvider_Desc"))
    objItemMobilePlan.LastUpdated_By = rSqlReader.GetString(rSqlReader.GetOrdinal("LastUpdated_By"))
    objItemMobilePlan.LastUpdated_By_Name = rSqlReader.GetString(rSqlReader.GetOrdinal("LastUpdated_By_Name"))
    objItemMobilePlan.LastUpdated_Date = rSqlReader.GetDateTime(rSqlReader.GetOrdinal("LastUpdated_Date"))
    objItemMobilePlan.OwnedCompany_Code = rSqlReader.GetString(rSqlReader.GetOrdinal("OwnedCompany_Code"))
    objItemMobilePlan.OwnedCompany_Desc = rSqlReader.GetString(rSqlReader.GetOrdinal("OwnedCompany_Desc"))
    objItemMobilePlan.Status = rSqlReader.GetString(rSqlReader.GetOrdinal("Status"))
    objItemMobilePlan.Status_Desc = rSqlReader.GetString(rSqlReader.GetOrdinal("Status_Desc"))

    objItemMobilePlan.Disposal_Source_Code = rSqlReader.GetValue(rSqlReader.GetOrdinal("DisposalSource_Code")).ToString
    objItemMobilePlan.Disposal_Source_Desc = rSqlReader.GetValue(rSqlReader.GetOrdinal("DisposalSource_Desc")).ToString
    objItemMobilePlan.Disposal_Date = rSqlReader.GetValue(rSqlReader.GetOrdinal("DisposalDate")).ToString
    objItemMobilePlan.Disposal_Remark = rSqlReader.GetValue(rSqlReader.GetOrdinal("DisposalRemark")).ToString
    objItemMobilePlan.Remark = rSqlReader.GetValue(rSqlReader.GetOrdinal("Remark")).ToString
    objItemMobilePlan.Section_ID = ItemMobilePhoneManager.GetItemMobilePhoneObjectProperty().Section_ID

    Return objItemMobilePlan
  End Function

  Private Shared Function LoadItemMobilePlanDetail(ByVal rSqlReader As SqlDataReader) As ItemMobilePlanDetail
    '-----------------------------------------------------------------------------------------
    '---  This section load data from SqlDataReader.                                             ---
    '-----------------------------------------------------------------------------------------

    Dim objItemMobilePlanDetail As ItemMobilePlanDetail = New ItemMobilePlanDetail()

    objItemMobilePlanDetail.MobilePlan_SysNo = rSqlReader.GetString(rSqlReader.GetOrdinal("MobilePlan_SysNo"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("PeriodStart_Date")) Then
      objItemMobilePlanDetail.PeriodStart_Date = rSqlReader.GetDateTime(rSqlReader.GetOrdinal("PeriodStart_Date")).ToString(GeneralManager.GetDateTimeEntryFormatConfig)
    End If
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("PeriodEnd_Date")) Then
      objItemMobilePlanDetail.PeriodEnd_Date = rSqlReader.GetDateTime(rSqlReader.GetOrdinal("PeriodEnd_Date")).ToString(GeneralManager.GetDateTimeEntryFormatConfig)
    End If
    'objItemMobilePlanDetail.Contract_Status = rSqlReader.GetString(rSqlReader.GetOrdinal("Contract_Status"))
    'objItemMobilePlanDetail.Contract_Status_Desc = rSqlReader.GetString(rSqlReader.GetOrdinal("Contract_Status_Desc"))

    objItemMobilePlanDetail.Status = rSqlReader.GetString(rSqlReader.GetOrdinal("Status"))
    objItemMobilePlanDetail.Status_Desc = rSqlReader.GetString(rSqlReader.GetOrdinal("Status_Desc"))
    objItemMobilePlanDetail.SimCard_Number = rSqlReader.GetString(rSqlReader.GetOrdinal("SimCard_Number"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("RecontractEligibility_Date")) Then
      objItemMobilePlanDetail.RecontractEligibility_Date = rSqlReader.GetDateTime(rSqlReader.GetOrdinal("RecontractEligibility_Date")).ToString(GeneralManager.GetDateTimeEntryFormatConfig)
    End If
    objItemMobilePlanDetail.Plan_Description = rSqlReader.GetString(rSqlReader.GetOrdinal("Plan_Description"))
    objItemMobilePlanDetail.Remark = rSqlReader.GetString(rSqlReader.GetOrdinal("Remark"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("ComeWithMobilePhone_Desc")) Then
      objItemMobilePlanDetail.ComeWithMobilePhone = rSqlReader.GetString(rSqlReader.GetOrdinal("ComeWithMobilePhone"))
      objItemMobilePlanDetail.ComeWithMobilePhone_Desc = rSqlReader.GetString(rSqlReader.GetOrdinal("ComeWithMobilePhone_Desc"))
    End If
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("MobilePhoneIssued_Desc")) Then
      objItemMobilePlanDetail.MobilePhoneIssued = rSqlReader.GetString(rSqlReader.GetOrdinal("MobilePhoneIssued"))
      objItemMobilePlanDetail.MobilePhoneIssued_Desc = rSqlReader.GetString(rSqlReader.GetOrdinal("MobilePhoneIssued_Desc"))
    End If
    objItemMobilePlanDetail.Created_By = rSqlReader.GetString(rSqlReader.GetOrdinal("Created_By"))
    objItemMobilePlanDetail.Created_By_Name = rSqlReader.GetString(rSqlReader.GetOrdinal("Created_By_Name"))
    objItemMobilePlanDetail.Creation_Date = rSqlReader.GetDateTime(rSqlReader.GetOrdinal("Creation_Date"))
    objItemMobilePlanDetail.LastUpdated_By = rSqlReader.GetString(rSqlReader.GetOrdinal("LastUpdated_By"))
    objItemMobilePlanDetail.LastUpdated_By_Name = rSqlReader.GetString(rSqlReader.GetOrdinal("LastUpdated_By_Name"))
    objItemMobilePlanDetail.LastUpdated_Date = rSqlReader.GetDateTime(rSqlReader.GetOrdinal("LastUpdated_Date"))

    ItemMobilePlanManager.UpdateMobilePlanDetailContractStatus(objItemMobilePlanDetail)

    Return objItemMobilePlanDetail
  End Function

  Private Shared Function LoadItemMobilePlanValueAdded(ByVal rSqlReader As SqlDataReader) As ItemMobilePlanValueAdded
    '-----------------------------------------------------------------------------------------
    '---  This section load data from SqlDataReader.                                             ---
    '-----------------------------------------------------------------------------------------

    Dim objItemMobilePlanValueAdded As ItemMobilePlanValueAdded = New ItemMobilePlanValueAdded()

    objItemMobilePlanValueAdded.MobilePlan_SysNo = rSqlReader.GetString(rSqlReader.GetOrdinal("MobilePlan_SysNo"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("PeriodStart_Date")) Then
      objItemMobilePlanValueAdded.PeriodStart_Date = rSqlReader.GetDateTime(rSqlReader.GetOrdinal("PeriodStart_Date")).ToString(GeneralManager.GetDateTimeEntryFormatConfig)
    End If
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("PeriodEnd_Date")) Then
      objItemMobilePlanValueAdded.PeriodEnd_Date = rSqlReader.GetDateTime(rSqlReader.GetOrdinal("PeriodEnd_Date")).ToString(GeneralManager.GetDateTimeEntryFormatConfig)
    End If
    objItemMobilePlanValueAdded.ValueAdded_Code = rSqlReader.GetString(rSqlReader.GetOrdinal("ValueAdded_Code"))
    objItemMobilePlanValueAdded.ValueAdded_Desc = rSqlReader.GetString(rSqlReader.GetOrdinal("ValueAdded_Desc"))
    objItemMobilePlanValueAdded.Created_By = rSqlReader.GetString(rSqlReader.GetOrdinal("Created_By"))
    objItemMobilePlanValueAdded.Created_By_Name = rSqlReader.GetString(rSqlReader.GetOrdinal("Created_By_Name"))
    objItemMobilePlanValueAdded.Creation_Date = rSqlReader.GetDateTime(rSqlReader.GetOrdinal("Creation_Date"))
    objItemMobilePlanValueAdded.LastUpdated_By = rSqlReader.GetString(rSqlReader.GetOrdinal("LastUpdated_By"))
    objItemMobilePlanValueAdded.LastUpdated_By_Name = rSqlReader.GetString(rSqlReader.GetOrdinal("LastUpdated_By_Name"))
    objItemMobilePlanValueAdded.LastUpdated_Date = rSqlReader.GetDateTime(rSqlReader.GetOrdinal("LastUpdated_Date"))

    Return objItemMobilePlanValueAdded
  End Function

#End Region

#Region "Public Functions (Item)"


  Public Shared Function GetItemMobilePlan(ByVal rStrCompanyCode As String, _
                                        ByVal rStrCode As String, _
                                        ByRef rObjMessage As MessageObject) As ItemMobilePlan

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a master record.                                           ---
    '-----------------------------------------------------------------------------------------

    Dim objItemMobilePlan As ItemMobilePlan = Nothing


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
      strSQL = strSQL & "Select a.*, "
      strSQL = strSQL & "       isnull(b.Short_Name,'') as OwnedCompany_Desc, "
      strSQL = strSQL & "       isnull(c.Description,'') as ItemMobileProvider_Desc, "
      strSQL = strSQL & "       isnull(d.Description,'') as Status_Desc, "
      strSQL = strSQL & "       isnull(e.User_Name,'') as Created_By_Name, "
      strSQL = strSQL & "       isnull(f.User_Name,'') as LastUpdated_By_Name, "
      strSQL = strSQL & "       isnull(h.Description,'') as DisposalSource_Desc "
      strSQL = strSQL & "From   Item_MobilePlan_Head as a "
      strSQL = strSQL & "Left  Join OrgStruct_Head as b on a.OwnedCompany_Code = b.OrgStruct_Code and a.Company_Code = b.Company_Code "
      strSQL = strSQL & "Left  Join Master_ItemMobileProvider as c on a.ItemMobileProvider_Code = c.Code and a.Company_Code = c.Company_Code "
      strSQL = strSQL & "Left  Join SYS_ItemMobilePlanHeadStatus as d on a.Status = d.Code and a.Company_Code = d.Company_Code and d.Culture_Code = @culture_code "
      strSQL = strSQL & "Left  Join User_Head as e on a.Created_By = e.User_ID and a.Company_Code = e.Company_Code "
      strSQL = strSQL & "Left  Join User_Head as f on a.LastUpdated_By = f.User_ID and a.Company_Code = f.Company_Code "
      strSQL = strSQL & "Left  Join SYS_DisposalSource as h on a.DisposalSource_Code = h.code and a.Company_Code = h.Company_Code  and h.Culture_Code = @culture_code  "
      strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
      strSQL = strSQL & "       (a.Item_Code = @code)  "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@code", rStrCode)
      sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.Default)

      objItemMobilePlan = New ItemMobilePlan()
      While sqlReader.Read()
        objItemMobilePlan = LoadItemMobilePlan(sqlReader)
      End While
      sqlReader.Close()

      '------------------------------------------------------------------------------------------------
      'item mobile plan detail
      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Select a.*, "
      strSQL = strSQL & "       isnull(b.Description,'') as Contract_Status_Desc, "
      strSQL = strSQL & "       isnull(c.Description,'') as ComeWithMobilePhone_Desc, "
      strSQL = strSQL & "       isnull(d.Description,'') as Status_Desc, "
      strSQL = strSQL & "       isnull(e.User_Name,'') as Created_By_Name, "
      strSQL = strSQL & "       isnull(f.User_Name,'') as LastUpdated_By_Name, "
      strSQL = strSQL & "       isnull(g.Description,'') as MobilePhoneIssued_Desc "
      strSQL = strSQL & "From   Item_MobilePlan_Detail as a "
      strSQL = strSQL & "Left  Join SYS_YesNo as b on a.Contract_Status = b.Code and a.Company_Code = b.Company_Code and b.Culture_Code = @culture_code "
      strSQL = strSQL & "Left  Join SYS_YesNo as c on a.ComeWithMobilePhone = c.Code and a.Company_Code = c.Company_Code and c.Culture_Code = @culture_code "
      strSQL = strSQL & "Left  Join SYS_ItemMobilePlanDetailStatus as d on a.Status = d.Code and a.Company_Code = d.Company_Code and d.Culture_Code = @culture_code "
      strSQL = strSQL & "Left  Join User_Head as e on a.Created_By = e.User_ID and a.Company_Code = e.Company_Code "
      strSQL = strSQL & "Left  Join User_Head as f on a.LastUpdated_By = f.User_ID and a.Company_Code = f.Company_Code "
      strSQL = strSQL & "Left  Join SYS_YesNo as g on a.MobilePhoneIssued = g.Code and a.Company_Code = g.Company_Code and g.Culture_Code = @culture_code "
      strSQL = strSQL & "Where  (a.MobilePlan_SysNo = @mobileplan_sysno) "
      strSQL = strSQL & "Order By a.PeriodStart_Date"
      '------------------------------------------------------------------------------------------------
      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@mobileplan_sysno", objItemMobilePlan.MobilePlan_SysNo)
      sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.Default)

      While sqlReader.Read()
        Dim objItemMobilePlanDetail As ItemMobilePlanDetail = LoadItemMobilePlanDetail(sqlReader)
        objItemMobilePlan.ItemMobilePlanDetail_List.Add(objItemMobilePlanDetail)
      End While
      sqlReader.Close()
      '------------------------------------------------------------------------------------------------

      '------------------------------------------------------------------------------------------------
      'item mobile plan value added
      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Select a.*, "
      strSQL = strSQL & "       isnull(b.Description,'') as ValueAdded_Desc, "
      strSQL = strSQL & "       isnull(e.User_Name,'') as Created_By_Name, "
      strSQL = strSQL & "       isnull(f.User_Name,'') as LastUpdated_By_Name "
      strSQL = strSQL & "From   Item_MobilePlan_ValueAdded as a "
      strSQL = strSQL & "Left  Join Master_ItemMobilePlanValueAdded as b on a.ValueAdded_Code = b.Code and a.Company_Code = b.Company_Code "
      strSQL = strSQL & "Left  Join User_Head as e on a.Created_By = e.User_ID and a.Company_Code = e.Company_Code "
      strSQL = strSQL & "Left  Join User_Head as f on a.LastUpdated_By = f.User_ID and a.Company_Code = f.Company_Code "
      strSQL = strSQL & "Where  (a.MobilePlan_SysNo = @mobileplan_sysno) "
      strSQL = strSQL & "Order By a.PeriodStart_Date, b.Description"
      '------------------------------------------------------------------------------------------------
      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@mobileplan_sysno", objItemMobilePlan.MobilePlan_SysNo)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        Dim objItemMobilePlanValueAdded As ItemMobilePlanValueAdded = LoadItemMobilePlanValueAdded(sqlReader)
        objItemMobilePlan.ItemMobilePlanValueAdded_List.Add(objItemMobilePlanValueAdded)
      End While
      sqlReader.Close()
      '------------------------------------------------------------------------------------------------

    Catch ex As SqlException
      rObjMessage.MsgCode = "GetItemMobilePlan"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgBody = ex.Message
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return objItemMobilePlan

  End Function

  Public Shared Function GetItemMobilePlanCodeBySysNo(ByVal rStrCompanyCode As String, _
                                      ByVal rStrMobilePlanSysNo As String, _
                                      ByRef rObjMessage As MessageObject) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a master record.                                           ---
    '-----------------------------------------------------------------------------------------

    Dim objItemMobilePlan As ItemMobilePlan = Nothing

    GetItemMobilePlanCodeBySysNo = ""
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
      strSQL = strSQL & "Select a.Item_Code "
      strSQL = strSQL & "From   Item_MobilePlan_Head as a "
      strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
      strSQL = strSQL & "       (a.MobilePlan_SysNo = @mobileplan_sysno)  "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@mobileplan_sysno", rStrMobilePlanSysNo)
      sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.Default)

      While sqlReader.Read()

        GetItemMobilePlanCodeBySysNo = sqlReader.GetString(sqlReader.GetOrdinal("Item_Code"))
      End While
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GetItemMobilePlanCodeBySysNo"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgBody = ex.Message
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return GetItemMobilePlanCodeBySysNo

  End Function


  Public Shared Function GetItemMobilePlanList(ByVal rStrCompanyCode As String, ByVal rStrItemCode As String, ByVal rStrAccountNo As String, _
                                                ByVal rStrPhoneNo As String, ByVal rStrProviderCode As String, ByVal rStrStatus As String, ByVal rStrCompany As String, _
                                                ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of ItemMobilePlan)


    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master records. For Item Mobile Plan Browse screen.                                           ---
    '-----------------------------------------------------------------------------------------

    Dim objItemMobilePlan As ItemMobilePlan
    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlReader As SqlDataReader
    Dim lstItem As List(Of ItemMobilePlan) = New List(Of ItemMobilePlan)
    Dim strSQL As String = ""

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()

    Try

      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Select a.*, "
      strSQL = strSQL & "       isnull(b.Short_Name,'') as OwnedCompany_Desc, "
      strSQL = strSQL & "       isnull(c.Description,'') as ItemMobileProvider_Desc, "
      strSQL = strSQL & "       isnull(d.Description,'') as Status_Desc, "
      strSQL = strSQL & "       isnull(e.User_Name,'') as Created_By_Name, "
      strSQL = strSQL & "       isnull(f.User_Name,'') as LastUpdated_By_Name, "
      strSQL = strSQL & "       isnull(h.Description,'') as DisposalSource_Desc "
      strSQL = strSQL & "From   Item_MobilePlan_Head as a "
      strSQL = strSQL & "Left  Join OrgStruct_Head as b on a.OwnedCompany_Code = b.OrgStruct_Code and a.Company_Code = b.Company_Code "
      strSQL = strSQL & "Left  Join Master_ItemMobileProvider as c on a.ItemMobileProvider_Code = c.Code and a.Company_Code = c.Company_Code "
      strSQL = strSQL & "Left  Join SYS_ItemMobilePlanHeadStatus as d on a.Status = d.Code and a.Company_Code = d.Company_Code and d.Culture_Code = @culture_code "
      strSQL = strSQL & "Left  Join User_Head as e on a.Created_By = e.User_ID and a.Company_Code = e.Company_Code "
      strSQL = strSQL & "Left  Join User_Head as f on a.LastUpdated_By = f.User_ID and a.Company_Code = f.Company_Code "
      strSQL = strSQL & "Left  Join SYS_DisposalSource as h on a.DisposalSource_Code = h.code and a.Company_Code = h.Company_Code  and h.Culture_Code = @culture_code  "
      strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
      strSQL = strSQL & "       (a.Item_Code like @code or @code is null) and "
      strSQL = strSQL & "       (a.Account_Number like @account_no or @account_no is null) and "
      strSQL = strSQL & "       (a.ItemMobileProvider_Code like @mProviderCode or @mProviderCode is null)  and "
      strSQL = strSQL & "       (a.Status = @status or @status is null) and "
      strSQL = strSQL & "       (a.Phone_Number like @phone_no or @phone_no is null) and "
      strSQL = strSQL & "       (b.OrgStruct_Code = @ownedCompany or @ownedCompany is null) "

      strSQL = strSQL & "Order  By " & ItemMobilePlanDB.GetItemMobilePlanTableSortBy(rStrSort) & " "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = IIf(rStrCompanyCode Is Nothing, DBNull.Value, rStrCompanyCode)
      sqlCmd.Parameters.Add("@code", SqlDbType.VarChar).Value = IIf(rStrItemCode Is Nothing, DBNull.Value, "%" & Trim(rStrItemCode) & "%")
      sqlCmd.Parameters.Add("@account_no", SqlDbType.VarChar).Value = IIf(rStrAccountNo Is Nothing, DBNull.Value, "%" & Trim(rStrAccountNo) & "%")
      sqlCmd.Parameters.Add("@mProviderCode", SqlDbType.VarChar).Value = IIf(rStrProviderCode Is Nothing, DBNull.Value, "%" & Trim(rStrProviderCode) & "%")
      sqlCmd.Parameters.Add("@phone_no", SqlDbType.NVarChar).Value = IIf(rStrPhoneNo Is Nothing, DBNull.Value, "%" & Trim(rStrPhoneNo) & "%")
      sqlCmd.Parameters.Add("@ownedCompany", SqlDbType.VarChar).Value = IIf(rStrCompany Is Nothing, DBNull.Value, "%" & Trim(rStrCompany) & "%")
      sqlCmd.Parameters.Add("@status", SqlDbType.VarChar).Value = IIf(rStrStatus Is Nothing, DBNull.Value, rStrStatus)
      sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)

      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objItemMobilePlan = LoadItemMobilePlan(sqlReader)
        lstItem.Add(objItemMobilePlan)
      End While
      sqlReader.Close()

    Catch ex As SqlException
      rObjMessage.MsgCode = "GetItemMobilePlanList"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgBody = ex.Message
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return lstItem

  End Function

  Public Shared Sub InsertUpdateItemMobilePlan(ByVal rObjItemMobilePlan As ItemMobilePlan, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section inserts/updates master Item record.                              ---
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

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction()

    conSQLLocked = New SqlConnection(GeneralManager.GetConnectionString)
    conSQLLocked.Open()
    Dim trnSQLLocked = conSQLLocked.BeginTransaction(GeneralManager.GetIsolationLevelLocked)

    sqlCmd = New SqlCommand()
    sqlCmd.Connection = conSQL
    sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
    sqlCmd.Transaction = trnSQL

    sqlCmdLocked = New SqlCommand()
    sqlCmdLocked.Connection = conSQLLocked
    sqlCmdLocked.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
    sqlCmdLocked.Transaction = trnSQLLocked

    Try

      If (rObjItemMobilePlan.Action = "INSERT") Then 'INSERT
        '------------------------------------------------------------------------------------------------
        '-- generate auto number
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "Update SYS_AutoNumberItemMobilePlanHead "
        strSQL = strSQL & "Set    LastReadyNumber = LastReadyNumber + 1 "
        strSQL = strSQL & "Where  Company_Code    = @company_code "
        strSQL = strSQL & "Select * "
        strSQL = strSQL & "From   SYS_AutoNumberItemMobilePlanHead "
        strSQL = strSQL & "Where  Company_Code = @company_code "
        '------------------------------------------------------------------------------------------------
        sqlCmdLocked.CommandText = strSQL
        sqlCmdLocked.Parameters.Clear()
        sqlCmdLocked.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rObjItemMobilePlan.Company_Code

        If trnSQLLocked Is Nothing Then
          sqlReaderLocked = sqlCmdLocked.ExecuteReader(CommandBehavior.CloseConnection)
        Else
          sqlReaderLocked = sqlCmdLocked.ExecuteReader(CommandBehavior.Default)
        End If

        While sqlReaderLocked.Read()
          strPrefix = sqlReaderLocked.GetString(sqlReaderLocked.GetOrdinal("Prefix"))
          lngLastReadyNumber = sqlReaderLocked.GetInt64(sqlReaderLocked.GetOrdinal("LastReadyNumber")) - 1
          strSuffix = sqlReaderLocked.GetString(sqlReaderLocked.GetOrdinal("Suffix"))
          strFormat = sqlReaderLocked.GetString(sqlReaderLocked.GetOrdinal("Format"))
        End While
        sqlReaderLocked.Close()

        trnSQLLocked.Commit()

        rObjItemMobilePlan.MobilePlan_SysNo = ItemMobilePlanManager.GetAutoMobilePlanSysNo(strPrefix, lngLastReadyNumber, strSuffix, strFormat)
        '------------------------------------------------------------------------------------------------
        '--- end auto number
        '------------------------------------------------------------------------------------------------
        strSQL = ""
        strSQL = strSQL & "Insert Into Item_MobilePlan_Head ( "
        strSQL = strSQL & "  Company_Code, "
        strSQL = strSQL & "  MobilePlan_SysNo, "
        strSQL = strSQL & "  Item_Code, "
        strSQL = strSQL & "  Account_Number, "
        strSQL = strSQL & "  Phone_Number, "
        strSQL = strSQL & "  ItemMobileProvider_Code, "
        strSQL = strSQL & "  OwnedCompany_Code, "
        strSQL = strSQL & "  Remark, "
        strSQL = strSQL & "  Status, "
        strSQL = strSQL & "  Created_By, "
        strSQL = strSQL & "  Creation_Date, "
        strSQL = strSQL & "  LastUpdated_By, "
        strSQL = strSQL & "  LastUpdated_Date) "
        strSQL = strSQL & "Values ( "

        strSQL = strSQL & "  @company_code, "
        strSQL = strSQL & "  @mobileplan_sysno, "
        strSQL = strSQL & "  @item_code, "
        strSQL = strSQL & "  @account_no, "
        strSQL = strSQL & "  @phone_no, "
        strSQL = strSQL & "  @itemmobileprovider_code, "
        strSQL = strSQL & "  @ownedcompany_code, "
        strSQL = strSQL & "  @remark, "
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
        strSQL = strSQL & "Update Item_MobilePlan_Head "
        strSQL = strSQL & "Set    Account_Number          = @account_no, "
        strSQL = strSQL & "       Phone_Number            = @phone_no, "
        strSQL = strSQL & "       ItemMobileProvider_Code = @itemmobileprovider_code, "
        strSQL = strSQL & "       OwnedCompany_Code       = @ownedcompany_code, "
        strSQL = strSQL & "       Remark                  = @remark, "
        strSQL = strSQL & "       Status                  = @status, "
        If rObjItemMobilePlan.Status = GeneralManager.GetItemMobilePlanStatusTeminated Then
          strSQL = strSQL & "       DisposalSource_Code     = @DisposalSource_Code, "
          strSQL = strSQL & "       DisposalDate            = @DisposalDate, "
          strSQL = strSQL & "       DisposalRemark          = @DisposalRemark, "
        End If
        strSQL = strSQL & "       LastUpdated_By          = @lastupdated_by, "
        strSQL = strSQL & "       LastUpdated_Date        = getdate() "
        strSQL = strSQL & "Where  Company_Code            = @company_code and "
        strSQL = strSQL & "       Item_Code               = @item_code "

        '------------------------------------------------------------------------------------------------
      End If

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rObjItemMobilePlan.Company_Code)
      sqlCmd.Parameters.AddWithValue("@mobileplan_sysno", rObjItemMobilePlan.MobilePlan_SysNo)
      sqlCmd.Parameters.AddWithValue("@item_code", rObjItemMobilePlan.Item_Code)
      sqlCmd.Parameters.AddWithValue("@account_no", rObjItemMobilePlan.Account_Number)
      sqlCmd.Parameters.AddWithValue("@phone_no", rObjItemMobilePlan.Phone_Number)
      sqlCmd.Parameters.AddWithValue("@itemmobileprovider_code", rObjItemMobilePlan.ItemMobileProvider_Code)
      sqlCmd.Parameters.AddWithValue("@ownedcompany_code", rObjItemMobilePlan.OwnedCompany_Code)
      sqlCmd.Parameters.AddWithValue("@status", rObjItemMobilePlan.Status)
      sqlCmd.Parameters.AddWithValue("@created_by", rObjItemMobilePlan.Created_By)
      sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjItemMobilePlan.LastUpdated_By)

      sqlCmd.Parameters.AddWithValue("@remark", rObjItemMobilePlan.Remark)

      sqlCmd.Parameters.AddWithValue("@DisposalSource_Code", IIf(String.IsNullOrEmpty(rObjItemMobilePlan.Disposal_Source_Code), DBNull.Value, rObjItemMobilePlan.Disposal_Source_Code))
      sqlCmd.Parameters.AddWithValue("@DisposalDate", IIf(String.IsNullOrEmpty(rObjItemMobilePlan.Disposal_Date), DBNull.Value, rObjItemMobilePlan.Disposal_Date))
      sqlCmd.Parameters.AddWithValue("@DisposalRemark", IIf(String.IsNullOrEmpty(rObjItemMobilePlan.Disposal_Remark), DBNull.Value, rObjItemMobilePlan.Disposal_Remark))

      sqlCmd.ExecuteNonQuery()

      '------------------------------------------------------------------------------------------------
      'item mobile plan detail
      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Delete Item_MobilePlan_Detail "
      strSQL = strSQL & "Where  MobilePlan_SysNo = @mobileplan_sysno "
      '------------------------------------------------------------------------------------------------
      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@mobileplan_sysno", rObjItemMobilePlan.MobilePlan_SysNo)
      sqlCmd.ExecuteNonQuery()
      '------------------------------------------------------------------------------------------------
      Dim i As Integer = 1 
      For Each objItemMobilePlanDetail As ItemMobilePlanDetail In rObjItemMobilePlan.ItemMobilePlanDetail_List
        strSQL = ""
        strSQL = strSQL & "Insert Into Item_MobilePlan_Detail ( "
        strSQL = strSQL & "  Company_Code, "
        strSQL = strSQL & "  MobilePlan_SysNo, "
        strSQL = strSQL & "  PeriodStart_Date, "
        strSQL = strSQL & "  PeriodEnd_Date, "
        strSQL = strSQL & "  Contract_Status, "
        strSQL = strSQL & "  Status, "
        strSQL = strSQL & "  SimCard_Number, "
        strSQL = strSQL & "  RecontractEligibility_Date, "
        strSQL = strSQL & "  Plan_Description, "
        strSQL = strSQL & "  Remark, "
        strSQL = strSQL & "  ComeWithMobilePhone, "
        strSQL = strSQL & "  MobilePhoneIssued, "
        strSQL = strSQL & "  Created_By, "
        strSQL = strSQL & "  Creation_Date, "
        strSQL = strSQL & "  LastUpdated_By, "
        strSQL = strSQL & "  LastUpdated_Date, "
        strSQL = strSQL & "  Sequence) "
        strSQL = strSQL & "Values ( "
        strSQL = strSQL & "  @company_code, "
        strSQL = strSQL & "  @mobileplan_sysno, "
        strSQL = strSQL & "  @periodstart_date, "
        strSQL = strSQL & "  @periodend_date, "
        strSQL = strSQL & "  @contract_status, "
        strSQL = strSQL & "  @status, "
        strSQL = strSQL & "  @simcard_number, "
        strSQL = strSQL & "  @recontracteligibility_date, "
        strSQL = strSQL & "  @plan_description, "
        strSQL = strSQL & "  @remark, "
        strSQL = strSQL & "  @comewithmobilephone, "
        strSQL = strSQL & "  @mobilephoneissued, "
        strSQL = strSQL & "  @created_by, "
        strSQL = strSQL & "  @creation_date, "
        strSQL = strSQL & "  @lastupdated_by, "
        strSQL = strSQL & "  @lastupdated_date, "
        strSQL = strSQL & "  @sequence "
        strSQL = strSQL & ") "
         
        objItemMobilePlanDetail.Company_Code = rObjItemMobilePlan.Company_Code
        objItemMobilePlanDetail.MobilePlan_SysNo = rObjItemMobilePlan.MobilePlan_SysNo
        If objItemMobilePlanDetail.Creation_Date.Length <= 0 Then strSQL = strSQL.Replace("@creation_date", "getdate()")
        If objItemMobilePlanDetail.LastUpdated_Date.Length <= 0 Then strSQL = strSQL.Replace("@lastupdated_date", "getdate()")

        sqlCmd.CommandText = strSQL
        sqlCmd.Parameters.Clear() 
        sqlCmd.Parameters.AddWithValue("@company_code", objItemMobilePlanDetail.Company_Code)
        sqlCmd.Parameters.AddWithValue("@mobileplan_sysno", objItemMobilePlanDetail.MobilePlan_SysNo)
        sqlCmd.Parameters.AddWithValue("@periodstart_date", IIf(String.IsNullOrEmpty(objItemMobilePlanDetail.PeriodStart_Date), DBNull.Value, objItemMobilePlanDetail.PeriodStart_Date))
        sqlCmd.Parameters.AddWithValue("@periodend_date", IIf(String.IsNullOrEmpty(objItemMobilePlanDetail.PeriodEnd_Date), DBNull.Value, objItemMobilePlanDetail.PeriodEnd_Date))
        sqlCmd.Parameters.AddWithValue("@contract_status", objItemMobilePlanDetail.Contract_Status)
        sqlCmd.Parameters.AddWithValue("@status", objItemMobilePlanDetail.Status)
        sqlCmd.Parameters.AddWithValue("@simcard_number", objItemMobilePlanDetail.SimCard_Number)
        sqlCmd.Parameters.AddWithValue("@recontracteligibility_date", IIf(String.IsNullOrEmpty(objItemMobilePlanDetail.RecontractEligibility_Date), DBNull.Value, objItemMobilePlanDetail.RecontractEligibility_Date))
        sqlCmd.Parameters.AddWithValue("@plan_description", objItemMobilePlanDetail.Plan_Description)
        sqlCmd.Parameters.AddWithValue("@remark", objItemMobilePlanDetail.Remark)
        sqlCmd.Parameters.AddWithValue("@comewithmobilephone", objItemMobilePlanDetail.ComeWithMobilePhone)
        sqlCmd.Parameters.AddWithValue("@mobilephoneissued", objItemMobilePlanDetail.MobilePhoneIssued)
        sqlCmd.Parameters.AddWithValue("@created_by", objItemMobilePlanDetail.Created_By)
        If objItemMobilePlanDetail.Creation_Date.Length > 0 Then sqlCmd.Parameters.AddWithValue("@creation_date", CDate(objItemMobilePlanDetail.Creation_Date))
        sqlCmd.Parameters.AddWithValue("@lastupdated_by", objItemMobilePlanDetail.LastUpdated_By)
        If objItemMobilePlanDetail.LastUpdated_Date.Length > 0 Then sqlCmd.Parameters.AddWithValue("@lastupdated_date", CDate(objItemMobilePlanDetail.LastUpdated_Date))
        sqlCmd.Parameters.AddWithValue("@sequence", i)
        sqlCmd.ExecuteNonQuery()
        i = i + 1
      Next
      '------------------------------------------------------------------------------------------------

      '------------------------------------------------------------------------------------------------
      'item mobile plan value added
      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & "Delete Item_MobilePlan_ValueAdded "
      strSQL = strSQL & "Where  MobilePlan_SysNo = @mobileplan_sysno "
      '------------------------------------------------------------------------------------------------
      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@mobileplan_sysno", rObjItemMobilePlan.MobilePlan_SysNo)
      sqlCmd.ExecuteNonQuery()
      '------------------------------------------------------------------------------------------------
      For Each objItemMobilePlanValueAdded As ItemMobilePlanValueAdded In rObjItemMobilePlan.ItemMobilePlanValueAdded_List
        strSQL = ""
        strSQL = strSQL & "Insert Into Item_MobilePlan_ValueAdded ( "
        strSQL = strSQL & "  Company_Code, "
        strSQL = strSQL & "  MobilePlan_SysNo, "
        strSQL = strSQL & "  PeriodStart_Date, "
        strSQL = strSQL & "  PeriodEnd_Date, "
        strSQL = strSQL & "  ValueAdded_Code, "
        strSQL = strSQL & "  Created_By, "
        strSQL = strSQL & "  Creation_Date, "
        strSQL = strSQL & "  LastUpdated_By, "
        strSQL = strSQL & "  LastUpdated_Date) "
        strSQL = strSQL & "Values ( "
        strSQL = strSQL & "  @company_code, "
        strSQL = strSQL & "  @mobileplan_sysno, "
        strSQL = strSQL & "  @periodstart_date, "
        strSQL = strSQL & "  @periodend_date, "
        strSQL = strSQL & "  @valueadded_code, "
        strSQL = strSQL & "  @created_by, "
        strSQL = strSQL & "  @creation_date, "
        strSQL = strSQL & "  @lastupdated_by, "
        strSQL = strSQL & "  @lastupdated_date "
        strSQL = strSQL & ") "

        objItemMobilePlanValueAdded.Company_Code = rObjItemMobilePlan.Company_Code
        objItemMobilePlanValueAdded.MobilePlan_SysNo = rObjItemMobilePlan.MobilePlan_SysNo
        If objItemMobilePlanValueAdded.Creation_Date.Length <= 0 Then strSQL = strSQL.Replace("@creation_date", "getdate()")
        If objItemMobilePlanValueAdded.LastUpdated_Date.Length <= 0 Then strSQL = strSQL.Replace("@lastupdated_date", "getdate()")

        sqlCmd.CommandText = strSQL
        sqlCmd.Parameters.Clear()
        sqlCmd.Parameters.AddWithValue("@company_code", objItemMobilePlanValueAdded.Company_Code)
        sqlCmd.Parameters.AddWithValue("@mobileplan_sysno", objItemMobilePlanValueAdded.MobilePlan_SysNo)
        sqlCmd.Parameters.AddWithValue("@periodstart_date", IIf(String.IsNullOrEmpty(objItemMobilePlanValueAdded.PeriodStart_Date), DBNull.Value, objItemMobilePlanValueAdded.PeriodStart_Date))
        sqlCmd.Parameters.AddWithValue("@periodend_date", IIf(String.IsNullOrEmpty(objItemMobilePlanValueAdded.PeriodEnd_Date), DBNull.Value, objItemMobilePlanValueAdded.PeriodEnd_Date))
        sqlCmd.Parameters.AddWithValue("@valueadded_code", objItemMobilePlanValueAdded.ValueAdded_Code)
        sqlCmd.Parameters.AddWithValue("@created_by", objItemMobilePlanValueAdded.Created_By)
        If objItemMobilePlanValueAdded.Creation_Date.Length > 0 Then sqlCmd.Parameters.AddWithValue("@creation_date", CDate(objItemMobilePlanValueAdded.Creation_Date))
        sqlCmd.Parameters.AddWithValue("@lastupdated_by", objItemMobilePlanValueAdded.LastUpdated_By)
        If objItemMobilePlanValueAdded.LastUpdated_Date.Length > 0 Then sqlCmd.Parameters.AddWithValue("@lastupdated_date", CDate(objItemMobilePlanValueAdded.LastUpdated_Date))
        sqlCmd.ExecuteNonQuery()
      Next
      '------------------------------------------------------------------------------------------------

      trnSQL.Commit()

    Catch ex As SqlException
      trnSQL.Rollback()
      If (ex.Number = 2627 Or ex.Number = 2601) Then
        rObjMessage.MsgCode = "DuplicationRecordItemMobilePlan"
        rObjMessage.MsgType = "W"
      Else
        rObjMessage.MsgCode = "InsertingUpdatingItemMobilePlan"
        rObjMessage.MsgType = "E"
      End If
      rObjMessage.MsgBody = ex.Message
      rObjMessage.MsgNumber = ex.Number
      Throw
    Catch ex1 As Exception
      rObjMessage.MsgCode = "InsertingUpdatingItemMobilePlan"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgBody = ex1.Message
      Throw
    Finally
      trnSQL.Dispose()
      trnSQLLocked.Dispose()
      conSQL.Close()
      conSQL.Dispose()
      conSQLLocked.Close()
      conSQLLocked.Dispose()
    End Try

  End Sub

  Public Shared Sub DeleteItemMobilePlan(ByVal rObjItemMobilePlan As ItemMobilePlan, ByRef rObjMessage As MessageObject)

    '-----------------------------------------------------------------------------------------
    '---  1. This section deletes Item record.                                           ---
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
      strSQL = strSQL & " Delete From Item_MobilePlan_Detail "
      strSQL = strSQL & " Where MobilePlan_SysNo In ( Select MobilePlan_SysNo From Item_MobilePlan_Head Where Company_Code = @company_code and Item_Code = @item_code ) "
      strSQL = strSQL & " Delete From Item_MobilePlan_ValueAdded "
      strSQL = strSQL & " Where MobilePlan_SysNo In ( Select MobilePlan_SysNo From Item_MobilePlan_Head Where Company_Code = @company_code and Item_Code = @item_code ) "
      strSQL = strSQL & " Delete From Item_MobilePlan_Head "
      strSQL = strSQL & " Where Company_Code = @company_code and "
      strSQL = strSQL & "       Item_Code    = @item_code "
      '------------------------------------------------------------------------------------------------
      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rObjItemMobilePlan.Company_Code)
      sqlCmd.Parameters.AddWithValue("@item_code", rObjItemMobilePlan.Item_Code)

      sqlCmd.ExecuteNonQuery()

      trnSQL.Commit()

    Catch ex As SqlException
      trnSQL.Rollback()
      rObjMessage.MsgCode = "DeleteItemMobilePlan"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      rObjMessage.MsgBody = ex.Message
      Throw
    Finally
      trnSQL.Dispose()
      conSQL.Close()
      conSQL.Dispose()
    End Try

  End Sub

  Public Shared Sub UpdateMobilePlanDetail(ByVal rStrCompanyCode As String, _
                                               ByVal rStrItemSysNo As String, ByVal rStrStatus As String, _
                                               ByRef rObjMessage As MessageObject)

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

      
      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL
      sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
      sqlCmd.Transaction = trnSQL

      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = <value>
                  UPDATE  Item_MobilePlan_Detail 
                  SET     MobilePhoneIssued = @YesCode 
                  WHERE   ComeWithMobilePhone =@YesCode  
                          AND ISNULL(MobilePhoneIssued,'') = ''  
                          AND MobilePlan_SysNo = @Item_SysNo  
                          AND Status = @status 
                          AND company_code = @company_code 
               </value>
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@Item_SysNo", rStrItemSysNo)
      sqlCmd.Parameters.AddWithValue("@Status", rStrStatus)
      sqlCmd.Parameters.AddWithValue("@lastupdated_by", GeneralManager.GetCurrentUserID)
      sqlCmd.Parameters.Add("@YesCode", SqlDbType.VarChar).Value = GeneralManager.GetYesCode

      sqlCmd.ExecuteNonQuery()
       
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
#End Region

#Region "Public Functions (Mobile Plan Value Added Service)"

  Public Shared Function GetDefaultValueAddedServices(ByVal rStrCompanyCode As String, _
                                      ByRef rObjMessage As MessageObject) As List(Of ItemMobilePlanValueAdded)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds a master record.                                           ---
    '-----------------------------------------------------------------------------------------

    Dim objItemMobilePlanValueAdded As ItemMobilePlanValueAdded = Nothing
    Dim lstItemMobilePlanValueAdded As List(Of ItemMobilePlanValueAdded) = New List(Of ItemMobilePlanValueAdded)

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
      strSQL = strSQL & "Select a.* "
      strSQL = strSQL & "From   Master_ItemMobilePlanValueAdded a "
      strSQL = strSQL & "Where  (a.Company_Code         = @company_code) and "
      strSQL = strSQL & "       (a.Default_ValueAdded   = @default_valueadded) and "
      strSQL = strSQL & "       (a.Status               = @active_status)  "
      strSQL = strSQL & "ORDER BY a.Sequence "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@default_valueadded", GeneralManager.GetYesCode)
      sqlCmd.Parameters.AddWithValue("@active_status", GeneralManager.GetStatusActive)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objItemMobilePlanValueAdded = New ItemMobilePlanValueAdded()
        objItemMobilePlanValueAdded.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
        objItemMobilePlanValueAdded.ValueAdded_Code = sqlReader.GetString(sqlReader.GetOrdinal("Code"))
        objItemMobilePlanValueAdded.ValueAdded_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Description"))

        lstItemMobilePlanValueAdded.Add(objItemMobilePlanValueAdded)
      End While
      sqlReader.Close()


    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingMasterIMO"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return lstItemMobilePlanValueAdded

  End Function



#End Region

End Class
