Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Web

Public Class ItemBankTokenDB

#Region "Private functions"
  Private Shared Function GetItemBankTokenHeadSortBy(ByVal rStrSort As String) As String

    Select Case rStrSort
      Case "Company_Code"
        Return "a.Company_Code"
      Case "Company_Code DESC"
        Return "a.Company_Code DESC"
      Case "BankToken_SysNo"
        Return "a.BankToken_SysNo"
      Case "BankToken_SysNo DESC"
        Return "a.BankToken_SysNo DESC"
      Case "Item_Code"
        Return "a.Item_Code"
      Case "Item_Code DESC"
        Return "a.Item_Code DESC"
      Case "EntityGroup_Code"
        Return "a.EntityGroup_Code"
      Case "EntityGroup_Code DESC"
        Return "a.EntityGroup_Code DESC"
      Case "EntityGroup_Desc"
        Return "a.EntityGroup_Desc"
      Case "EntityGroup_Desc DESC"
        Return "a.EntityGroup_Desc DESC"
      Case "BankToken_RefNo"
        Return "a.BankToken_RefNo"
      Case "BankToken_RefNo DESC"
        Return "a.BankToken_RefNo DESC"
      Case "Remark"
        Return "a.Remark"
      Case "Remark DESC"
        Return "a.Remark DESC"
      Case "Status"
        Return "a.Status"
      Case "Status DESC"
        Return "a.Status DESC"
      Case "Status_Desc"
        Return "a.Status_Desc"
      Case "Status_Desc DESC"
        Return "a.Status_Desc DESC"
      Case "Created_By"
        Return "a.Created_By"
      Case "Created_By DESC"
        Return "a.Created_By DESC"
      Case "Created_By_Name"
        Return "d.User_Name"
      Case "Created_By_Name DESC"
        Return "d.User_Name DESC"
      Case "Creation_Date"
        Return "a.Creation_Date"
      Case "Creation_Date DESC"
        Return "a.Creation_Date DESC"
      Case "LastUpdated_By"
        Return "a.LastUpdated_By"
      Case "LastUpdated_By DESC"
        Return "a.LastUpdated_By DESC"
      Case "LastUpdated_By_Name"
        Return "e.User_Name"
      Case "LastUpdated_By_Name DESC"
        Return "e.User_Name DESC"
      Case "LastUpdated_Date"
        Return "a.LastUpdated_Date"
      Case "LastUpdated_Date DESC"
        Return "a.LastUpdated_Date DESC"
      Case "Bank_Desc"
        Return "a.Bank_Desc"
      Case "Bank_Desc DESC"
        Return "a.Bank_Desc DESC"
      Case "Location_Desc"
        Return "a.Location_Desc"
      Case "Location_Desc DESC"
        Return "a.Location_Desc DESC"
      Case "OrgStruct_Desc"
        Return "a.Bank_Desc"
      Case "OrgStruct_Desc DESC"
        Return "a.Bank_Desc DESC"
      Case Else
        Return "a.LastUpdated_Date DESC"

    End Select

  End Function

  Private Shared Function GetItemBankTokenDetailSortBy(ByVal rStrSort As String) As String

    Select Case rStrSort
      Case "Company_Code"
        Return "a.Company_Code"
      Case "Company_Code DESC"
        Return "a.Company_Code DESC"
      Case "BankToken_SysNo"
        Return "a.BankToken_SysNo"
      Case "BankToken_SysNo DESC"
        Return "a.BankToken_SysNo DESC"
      Case "Entity_Code"
        Return "a.Entity_Code"
      Case "Entity_Code DESC"
        Return "a.Entity_Code DESC"
      Case "Entity_Desc"
        Return "c.Description"
      Case "Entity_Desc DESC"
        Return "c.Description DESC"
      Case "AccessRight_Code"
        Return "a.AccessRight_Code"
      Case "AccessRight_Code DESC"
        Return "a.AccessRight_Code DESC"
      Case "AccessRight_Desc"
        Return "b.Description"
      Case "AccessRight_Desc DESC"
        Return "b.Description DESC"
      Case Else
        Return "c.Description"
    End Select

  End Function

  Private Shared Function GetIItemBankTokenListByEmployeeSortBy(ByVal rStrSort As String) As String

    Select Case rStrSort
      Case "Company_Code"
        Return "a.Company_Code"
      Case "Company_Code DESC"
        Return "a.Company_Code DESC"
      Case "BankToken_SysNo"
        Return "d.Item_SysNo"
      Case "BankToken_SysNo DESC"
        Return "d.Item_SysNo DESC"
      Case "BankToken_Company_Desc"
        Return "k.OrgStruct_Description"
      Case "BankToken_Company_Desc DESC"
        Return "k.OrgStruct_Description DESC"
      Case "BankToken_Bank_Desc"
        Return "i.Description"
      Case "BankToken_Bank_Desc DESC"
        Return "i.Description DESC"
      Case "BankToken_BankLocation_Desc"
        Return "j.Description"
      Case "BankToken_BankLocation_Desc DESC"
        Return "j.Description DESC"
      Case "BankToken_AccessRight_Desc"
        Return "h.Description"
      Case "BankToken_AccessRight_Desc DESC"
        Return "h.Description DESC"
      Case Else
        Return "i.Description, j.Description, k.OrgStruct_Description, h.Description"
    End Select

  End Function

  Private Shared Function LoadItemBankToken(ByRef rSqlReader As SqlDataReader) As ItemBankToken

    Dim objItemBankToken As ItemBankToken = New ItemBankToken()
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("Company_Code")) Then objItemBankToken.Company_Code = rSqlReader.GetString(rSqlReader.GetOrdinal("Company_Code"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("BankToken_SysNo")) Then objItemBankToken.BankToken_SysNo = rSqlReader.GetString(rSqlReader.GetOrdinal("BankToken_SysNo"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("Item_Code")) Then objItemBankToken.Item_Code = rSqlReader.GetString(rSqlReader.GetOrdinal("Item_Code"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("EntityGroup_Code")) Then objItemBankToken.EntityGroup_Code = rSqlReader.GetString(rSqlReader.GetOrdinal("EntityGroup_Code"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("EntityGroup_Desc")) Then objItemBankToken.EntityGroup_Desc = rSqlReader.GetString(rSqlReader.GetOrdinal("EntityGroup_Desc"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("Emp_ID")) Then objItemBankToken.Emp_ID = rSqlReader.GetString(rSqlReader.GetOrdinal("Emp_ID"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("Emp_Name")) Then objItemBankToken.Emp_Name = rSqlReader.GetString(rSqlReader.GetOrdinal("Emp_Name"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("Bank_Desc")) Then objItemBankToken.Bank_Desc = HttpUtility.HtmlDecode(rSqlReader.GetString(rSqlReader.GetOrdinal("Bank_Desc")))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("Location_Desc")) Then objItemBankToken.Location_Desc = HttpUtility.HtmlDecode(rSqlReader.GetString(rSqlReader.GetOrdinal("Location_Desc")))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("OrgStruct_Desc")) Then objItemBankToken.OrgStruct_Desc = HttpUtility.HtmlDecode(rSqlReader.GetString(rSqlReader.GetOrdinal("OrgStruct_Desc")))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("BankToken_RefNo")) Then objItemBankToken.BankToken_RefNo = rSqlReader.GetString(rSqlReader.GetOrdinal("BankToken_RefNo"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("Remark")) Then objItemBankToken.Remark = rSqlReader.GetString(rSqlReader.GetOrdinal("Remark"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("IsPassword")) Then objItemBankToken.IsPassword = rSqlReader.GetString(rSqlReader.GetOrdinal("IsPassword"))
        If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("Status")) Then objItemBankToken.Status = rSqlReader.GetString(rSqlReader.GetOrdinal("Status"))
        If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("Type")) Then objItemBankToken.Banktoken_type = rSqlReader.GetString(rSqlReader.GetOrdinal("Type"))

        If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("Status_Desc")) Then objItemBankToken.Status_Desc = rSqlReader.GetString(rSqlReader.GetOrdinal("Status_Desc"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("Created_By")) Then objItemBankToken.Created_By = rSqlReader.GetString(rSqlReader.GetOrdinal("Created_By"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("Created_By_Name")) Then objItemBankToken.Created_By_Name = rSqlReader.GetString(rSqlReader.GetOrdinal("Created_By_Name"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("Creation_Date")) Then objItemBankToken.Creation_Date = rSqlReader.GetDateTime(rSqlReader.GetOrdinal("Creation_Date")).ToString(GeneralManager.GetDateTimeFullFormatConfig())
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("LastUpdated_By")) Then objItemBankToken.LastUpdated_By = rSqlReader.GetString(rSqlReader.GetOrdinal("LastUpdated_By"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("LastUpdated_By_Name")) Then objItemBankToken.LastUpdated_By_Name = rSqlReader.GetString(rSqlReader.GetOrdinal("LastUpdated_By_Name"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("LastUpdated_Date")) Then objItemBankToken.LastUpdated_Date = rSqlReader.GetDateTime(rSqlReader.GetOrdinal("LastUpdated_Date")).ToString(GeneralManager.GetDateTimeFullFormatConfig())
    Return objItemBankToken

  End Function

  Private Shared Function LoadItemBankTokenDetail(ByRef rSqlReader As SqlDataReader) As ItemBankTokenDetail

    Dim objItemBankTokenDetail As ItemBankTokenDetail = New ItemBankTokenDetail()
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("Company_Code")) Then objItemBankTokenDetail.Company_Code = rSqlReader.GetString(rSqlReader.GetOrdinal("Company_Code"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("BankToken_SysNo")) Then objItemBankTokenDetail.BankToken_SysNo = rSqlReader.GetString(rSqlReader.GetOrdinal("BankToken_SysNo"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("GroupDetail_SysNo")) Then objItemBankTokenDetail.GroupDetail_SysNo = rSqlReader.GetString(rSqlReader.GetOrdinal("GroupDetail_SysNo"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("OrgStruct_Code")) Then objItemBankTokenDetail.OrgStruct_Code = rSqlReader.GetString(rSqlReader.GetOrdinal("OrgStruct_Code"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("OrgStruct_Desc")) Then objItemBankTokenDetail.OrgStruct_Desc = rSqlReader.GetString(rSqlReader.GetOrdinal("OrgStruct_Desc"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("Bank_Code")) Then objItemBankTokenDetail.Bank_Code = rSqlReader.GetString(rSqlReader.GetOrdinal("Bank_Code"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("Bank_Desc")) Then objItemBankTokenDetail.Bank_Desc = rSqlReader.GetString(rSqlReader.GetOrdinal("Bank_Desc"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("Location_Code")) Then objItemBankTokenDetail.Location_Code = rSqlReader.GetString(rSqlReader.GetOrdinal("Location_Code"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("Location_Desc")) Then objItemBankTokenDetail.Location_Desc = rSqlReader.GetString(rSqlReader.GetOrdinal("Location_Desc"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("AccessRight_Code")) Then objItemBankTokenDetail.AccessRight_Code = rSqlReader.GetString(rSqlReader.GetOrdinal("AccessRight_Code"))
        If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("AccessRight_Desc")) Then objItemBankTokenDetail.AccessRight_Desc = rSqlReader.GetString(rSqlReader.GetOrdinal("AccessRight_Desc"))
        If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("BankToken_Type")) Then objItemBankTokenDetail.BankToken_Type = rSqlReader.GetString(rSqlReader.GetOrdinal("BankToken_Type"))
        Return objItemBankTokenDetail

  End Function

  Private Shared Function LoadItemBankTokenEmployeeList(ByRef rSqlReader As SqlDataReader) As RequestItem

    Dim objRequestItem As RequestItem = New RequestItem()
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("Company_Code")) Then objRequestItem.Company_Code = rSqlReader.GetString(rSqlReader.GetOrdinal("Company_Code"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("Emp_ID")) Then objRequestItem.Employee_ID = rSqlReader.GetString(rSqlReader.GetOrdinal("Emp_ID"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("Emp_Name")) Then objRequestItem.Employee_Name = rSqlReader.GetString(rSqlReader.GetOrdinal("Emp_Name"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("AccessRight_Code")) Then objRequestItem.BankToken_AccessRight_Code = rSqlReader.GetString(rSqlReader.GetOrdinal("AccessRight_Code"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("AccessRight_Desc")) Then objRequestItem.BankToken_AccessRight_Desc = rSqlReader.GetString(rSqlReader.GetOrdinal("AccessRight_Desc"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("Action_Code")) Then objRequestItem.BankToken_Action_Code = rSqlReader.GetString(rSqlReader.GetOrdinal("Action_Code"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("Action_Desc")) Then objRequestItem.BankToken_Action_Desc = rSqlReader.GetString(rSqlReader.GetOrdinal("Action_Desc"))
    Return objRequestItem

  End Function

  Private Shared Function LoadItemBankTokenListByEmployee(ByRef rSqlReader As SqlDataReader) As RequestItem

    Dim objRequestItem As RequestItem = New RequestItem()
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("Company_Code")) Then objRequestItem.Company_Code = rSqlReader.GetString(rSqlReader.GetOrdinal("Company_Code"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("Emp_ID")) Then objRequestItem.Employee_ID = rSqlReader.GetString(rSqlReader.GetOrdinal("Emp_ID"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("Emp_Name")) Then objRequestItem.Employee_Name = rSqlReader.GetString(rSqlReader.GetOrdinal("Emp_Name"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("EntityGroup_Code")) Then objRequestItem.BankToken_CompanyGroup_Code = rSqlReader.GetString(rSqlReader.GetOrdinal("EntityGroup_Code"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("BankToken_RefNo")) Then objRequestItem.BankToken_RefNo = rSqlReader.GetString(rSqlReader.GetOrdinal("BankToken_RefNo"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("BankToken_SysNo")) Then objRequestItem.BankToken_SysNo = rSqlReader.GetString(rSqlReader.GetOrdinal("BankToken_SysNo"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("GroupDetail_SysNo")) Then objRequestItem.BankToken_GroupDetail_SysNo = rSqlReader.GetString(rSqlReader.GetOrdinal("GroupDetail_SysNo"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("OrgStruct_Code")) Then objRequestItem.BankToken_Company_Code = rSqlReader.GetString(rSqlReader.GetOrdinal("OrgStruct_Code"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("OrgStruct_Desc")) Then objRequestItem.BankToken_Company_Desc = rSqlReader.GetString(rSqlReader.GetOrdinal("OrgStruct_Desc"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("Bank_Code")) Then objRequestItem.BankToken_Bank_Code = rSqlReader.GetString(rSqlReader.GetOrdinal("Bank_Code"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("Bank_Desc")) Then objRequestItem.BankToken_Bank_Desc = rSqlReader.GetString(rSqlReader.GetOrdinal("Bank_Desc"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("Location_Code")) Then objRequestItem.BankToken_BankLocation_Code = rSqlReader.GetString(rSqlReader.GetOrdinal("Location_Code"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("Location_Desc")) Then objRequestItem.BankToken_BankLocation_Desc = rSqlReader.GetString(rSqlReader.GetOrdinal("Location_Desc"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("AccessRight_Code")) Then objRequestItem.BankToken_AccessRight_Code = rSqlReader.GetString(rSqlReader.GetOrdinal("AccessRight_Code"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("AccessRight_Desc")) Then objRequestItem.BankToken_AccessRight_Desc = rSqlReader.GetString(rSqlReader.GetOrdinal("AccessRight_Desc"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("Action_Code")) Then objRequestItem.BankToken_Status_Code = rSqlReader.GetString(rSqlReader.GetOrdinal("Action_Code"))
        If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("Action_Desc")) Then objRequestItem.BankToken_Status_Desc = rSqlReader.GetString(rSqlReader.GetOrdinal("Action_Desc"))
        If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("BankToken_Request_Type")) Then objRequestItem.BankToken_Request_Type = rSqlReader.GetString(rSqlReader.GetOrdinal("BankToken_Request_Type"))
        Return objRequestItem

  End Function


#End Region

#Region "Public functions (head)"

  Public Shared Function GetItemBankToken(ByVal rStrCompanyCode As String, ByVal rStrBankTokenSysNo As String, ByRef rObjMessage As MessageObject) As ItemBankToken

    Dim objItemBankToken As ItemBankToken = New ItemBankToken()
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
        SELECT a.*,
          ISNULL(b.Description, '') as EntityGroup_Desc, 
          ISNULL(d.User_Name, '') AS Created_By_Name,
          ISNULL(e.User_Name, '') AS LastUpdated_By_Name,
          ISNULL(f.Description, '') AS Status_Desc,
          '' AS Bank_Desc,
          '' AS Location_Desc,
          '' AS OrgStruct_Desc,
          ISNULL(j.Emp_ID, '') AS Emp_ID,
          ISNULL(j.Emp_Name, '') AS Emp_Name
        FROM Item_BankToken_Head AS a 
          LEFT JOIN Master_BankTokenEntityGroup AS b ON a.Company_Code = b.Company_Code AND a.EntityGroup_Code = b.Code  
          LEFT JOIN User_Head d ON a.Company_Code = d.Company_Code AND a.Created_By = d.User_ID 
          LEFT JOIN User_Head e ON a.Company_Code = e.Company_Code AND a.LastUpdated_By = e.User_ID 
          LEFT JOIN SYS_ItemBankTokenHeadStatus f ON a.Company_Code = f.Company_Code AND a.Status = f.Code  and f.Culture_Code = @culture_code
          LEFT JOIN Handover_Item_Detail g ON A.Company_Code = g.Company_Code AND g.Item_SysNo = a.BankToken_SysNo AND g.HandoverItemDetail_Status ='I'
          LEFT JOIN Handover_Item_Head h ON A.Company_Code = h.Company_Code AND h.Handover_SysNo = g.Handover_SysNo AND h.Status ='A'
          LEFT JOIN Request_Item_Head i ON  A.Company_Code = i.Company_Code AND h.Request_SysNo = i.Request_SysNo AND i.Status ='A'                
          LEFT JOIN Employee_Head j ON  A.Company_Code = j.Company_Code AND i.Emp_ID = j.Emp_ID    
        WHERE 
          a.Company_Code = @company_code AND 
          a.BankToken_SysNo = @banktoken_sysno AND
          (h.Status ='A' OR  a.Status not in ('I'))
			</string>.Value()
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@banktoken_sysno", rStrBankTokenSysNo)
      sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      If sqlReader.Read() Then objItemBankToken = LoadItemBankToken(sqlReader)

      sqlReader.Close()

    Catch ex As Exception
      rObjMessage.MsgCode = "GettingItemBankToken"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgBody = ex.Message
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return objItemBankToken

  End Function

  Public Shared Function GetItemBankTokenList(ByVal rStrCompanyCode As String, ByVal rStrBankCode As String, _
                                              ByVal rStrLocationCode As String, ByVal rStrOrgStructCode As String, _
                                              ByVal rStrEntityGroupDesc As String, ByVal rStrBankTokenRefNo As String, _
                                              ByVal rStrEmpID As String, _
                                              ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of ItemBankToken)

    Dim objItemBankToken As ItemBankToken
    Dim lstItemBankToken As List(Of ItemBankToken) = New List(Of ItemBankToken)()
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
				    SELECT a.*,
              ISNULL(b.Description, '') as EntityGroup_Desc, 
              ISNULL(d.User_Name, '') AS Created_By_Name,
              ISNULL(e.User_Name, '') AS LastUpdated_By_Name,
              ISNULL(f.Description, '') AS Status_Desc,
              ISNULL(j.Emp_ID, '') AS Emp_ID,
              ISNULL(j.Emp_Name, '') AS Emp_Name,
          
              STUFF((select distinct ', ' + l.Description AS [text()]
			            from Master_BankTokenEntityGroupDetail ad 
						    JOIN Item_BankToken_Detail b ON ad.Company_Code = b.Company_Code and ad.GroupDetail_SysNo= b.GroupDetail_SysNo
				            LEFT JOIN Master_BankTokenBankLocation l ON ad.Company_Code = l.Company_Code AND ad.Location_Code = l.Code
			            WHERE a.Company_Code = ad.Company_Code AND a.BankToken_SysNo = b.BankToken_SysNo 
                    For XML PATH (''), TYPE).value('.', 'VARCHAR(MAX)'),1,2,'')  AS Location_Desc,
          
              STUFF((select distinct ', ' + l.Description AS [text()]
			            from Master_BankTokenEntityGroupDetail ad
						    JOIN Item_BankToken_Detail b ON ad.Company_Code = b.Company_Code and ad.GroupDetail_SysNo= b.GroupDetail_SysNo
				            LEFT JOIN Master_BankTokenBank l ON ad.Company_Code = l.Company_Code AND ad.Bank_Code = l.Code
			            WHERE a.Company_Code = ad.Company_Code AND a.BankToken_SysNo = b.BankToken_SysNo 
                    For XML PATH (''), TYPE).value('.', 'VARCHAR(MAX)'),1,2,'')  AS Bank_Desc,

              STUFF((select distinct ', ' + l.OrgStruct_Description AS [text()]
			            from Master_BankTokenEntityGroupDetail ad
						    JOIN Item_BankToken_Detail b ON ad.Company_Code = b.Company_Code and ad.GroupDetail_SysNo= b.GroupDetail_SysNo
				            LEFT JOIN OrgStruct_Head  l ON ad.Company_Code = l.Company_Code AND ad.OrgStruct_Code = l.OrgStruct_Code
			            WHERE a.Company_Code = ad.Company_Code AND a.BankToken_SysNo = b.BankToken_SysNo 
                    For XML PATH (''), TYPE).value('.', 'VARCHAR(MAX)'),1,2,'')  AS OrgStruct_Desc
          FROM Item_BankToken_Head AS a 
            LEFT JOIN Master_BankTokenEntityGroup AS b ON a.Company_Code = b.Company_Code AND a.EntityGroup_Code = b.Code  
            LEFT JOIN User_Head d ON a.Company_Code = d.Company_Code AND a.Created_By = d.User_ID 
            LEFT JOIN User_Head e ON a.Company_Code = e.Company_Code AND a.LastUpdated_By = e.User_ID 
            LEFT JOIN SYS_ItemBankTokenHeadStatus f ON a.Company_Code = f.Company_Code AND a.Status = f.Code and f.Culture_Code = @culture_code
            LEFT JOIN Handover_Item_Detail g ON A.Company_Code = g.Company_Code AND g.Item_SysNo = a.BankToken_SysNo AND g.HandoverItemDetail_Status ='I'
            LEFT JOIN Handover_Item_Head h ON A.Company_Code = h.Company_Code AND h.Handover_SysNo = g.Handover_SysNo AND h.Status ='A'  
            LEFT JOIN Request_Item_Head i ON  A.Company_Code = i.Company_Code AND h.Request_SysNo = i.Request_SysNo AND i.Status ='A'                
            LEFT JOIN Employee_Head j ON  A.Company_Code = j.Company_Code AND i.Emp_ID = j.Emp_ID   
        WHERE	a.Company_Code = @company_code AND   
              (h.Status ='A' OR  a.Status not in ('I')) AND  
		          (@entity_group IS NULL or b.Description LIKE @entity_group) AND 
                  (@BankToken_RefNo IS NULL or a.BankToken_RefNo LIKE @BankToken_RefNo) AND
                  (@status IS NULL or @status = a.Status)  AND
                  (@bank_code IS NULL OR a.BankToken_SysNo  IN (
		                  SELECT b.BankToken_SysNo 
		                  FROM Master_BankTokenEntityGroupDetail a
					          JOIN Item_BankToken_Detail b ON a.Company_Code = b.Company_Code and a.GroupDetail_SysNo= b.GroupDetail_SysNo
		                  WHERE a.Company_Code = @company_code
		                  AND a.bank_Code = @bank_code
				          AND a.status = 'A'
	                  )) AND
                  (@Location_code IS NULL OR a.BankToken_SysNo  IN ( 
		                  SELECT b.BankToken_SysNo 
		                  FROM Master_BankTokenEntityGroupDetail a
					          JOIN Item_BankToken_Detail b ON a.Company_Code = b.Company_Code and a.GroupDetail_SysNo= b.GroupDetail_SysNo
		                  WHERE a.Company_Code = @company_code
		                  AND a.Location_Code = @Location_Code
				          AND a.status = 'A' 
	                  )) AND
                  (@OrgStruct_code IS NULL OR a.BankToken_SysNo  IN ( 
		                  SELECT b.BankToken_SysNo 
		                  FROM Master_BankTokenEntityGroupDetail a
					          JOIN Item_BankToken_Detail b ON a.Company_Code = b.Company_Code and a.GroupDetail_SysNo= b.GroupDetail_SysNo
		                  WHERE a.Company_Code = @company_code
		                  AND a.OrgStruct_Code = @OrgStruct_Code
				          AND a.status = 'A'  
	                  ))
          )a
				ORDER BY </string>.Value() & GetItemBankTokenHeadSortBy(rStrSort)
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@bank_code", IIf(rStrBankCode = "", DBNull.Value, rStrBankCode))
      sqlCmd.Parameters.AddWithValue("@Location_code", IIf(rStrLocationCode = "", DBNull.Value, rStrLocationCode))
      sqlCmd.Parameters.AddWithValue("@OrgStruct_code", IIf(rStrOrgStructCode = "", DBNull.Value, rStrOrgStructCode))
      sqlCmd.Parameters.AddWithValue("@entity_group", IIf(rStrEntityGroupDesc = "", DBNull.Value, "%" & rStrEntityGroupDesc & "%"))
      sqlCmd.Parameters.AddWithValue("@BankToken_RefNo", IIf(rStrBankTokenRefNo = "", DBNull.Value, "%" & rStrBankTokenRefNo & "%"))
      sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
      sqlCmd.Parameters.AddWithValue("@status", IIf(rStrStatus = "", DBNull.Value, rStrStatus))
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objItemBankToken = LoadItemBankToken(sqlReader)
                If rStrEmpID = "" Or objItemBankToken.Emp_ID = rStrEmpID Then
                    lstItemBankToken.Add(objItemBankToken)
                End If
            End While

      sqlReader.Close()

    Catch ex As Exception
      rObjMessage.MsgCode = "GettingItemBankTokenList"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgBody = ex.Message
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return lstItemBankToken

  End Function

  Public Shared Function GetItemBankTokenDetailListForSelection(ByVal rStrCompanyCode As String, ByVal rStrEntityGroupCode As String, ByVal rStrBankCode As String, _
                                                                ByVal rStrLocationCode As String, ByVal rStrOrgStructCode As String, _
                                                                 ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of RequestItem)

    Dim objItemBankTokenDetail As RequestItem
    Dim lstItemBankTokenDetail As List(Of RequestItem) = New List(Of RequestItem)()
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
				  SELECT a.*, g.Description as EntityGroup_Name,
				    ISNULL(b.User_Name, '') AS Created_By_Name,
				    ISNULL(c.User_Name, '') AS LastUpdated_By_Name,
				    ISNULL(d.OrgStruct_Description, '') AS OrgStruct_Desc,
				    ISNULL(f.Description, '') AS Bank_Desc,
				    ISNULL(l.Description, '') AS Location_Desc
		      FROM Master_BankTokenEntityGroupDetail AS a 
			     
			      LEFT JOIN User_Head b ON a.Company_Code = b.Company_Code AND a.Created_By = b.User_ID 
			      LEFT JOIN User_Head c ON a.Company_Code = c.Company_Code AND a.LastUpdated_By = c.User_ID 
			      LEFT JOIN OrgStruct_Head d ON a.Company_Code = d.Company_Code AND a.OrgStruct_Code = d.OrgStruct_Code
			      LEFT JOIN Master_BankTokenBank f ON a.Company_Code = f.Company_Code AND a.Bank_Code = f.Code
			      LEFT JOIN Master_BankTokenBankLocation l ON a.Company_Code = l.Company_Code AND a.Location_Code = l.Code 
            LEFT JOIN Master_BankTokenEntityGroup g on g.Company_Code = a.Company_Code and g.Code = a.EntityGroup_Code
          WHERE	a.Company_Code = @company_code AND 
				      a.status= 'A' AND 
              (a.EntityGroup_Code = @entitygroup OR ISNULL(@entitygroup,'')=  '') AND
              (a.Bank_Code = @bankcode OR ISNULL(@bankcode,'')=  '') AND
              (a.OrgStruct_Code = @orgstructcode OR ISNULL(@orgstructcode,'')=  '') AND
              (a.Location_Code = @locationcode OR ISNULL(@locationcode,'')=  '')
		       ORDER BY g.Description, f.Description, l.Description, d.OrgStruct_Description 
</string>.Value
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@bankcode", rStrBankCode)
      sqlCmd.Parameters.AddWithValue("@entitygroup", rStrEntityGroupCode)
      sqlCmd.Parameters.AddWithValue("@orgstructcode", rStrOrgStructCode)
      sqlCmd.Parameters.AddWithValue("@locationcode", rStrLocationCode)
      sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objItemBankTokenDetail = New RequestItem
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Company_Code")) Then objItemBankTokenDetail.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("GroupDetail_SysNo")) Then objItemBankTokenDetail.BankToken_GroupDetail_SysNo = sqlReader.GetString(sqlReader.GetOrdinal("GroupDetail_SysNo"))
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("EntityGroup_Code")) Then objItemBankTokenDetail.BankToken_CompanyGroup_Code = sqlReader.GetString(sqlReader.GetOrdinal("EntityGroup_Code"))
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("EntityGroup_Name")) Then objItemBankTokenDetail.BankToken_CompanyGroup_Desc = sqlReader.GetString(sqlReader.GetOrdinal("EntityGroup_Name"))
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("OrgStruct_Code")) Then objItemBankTokenDetail.BankToken_Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("OrgStruct_Code"))
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("OrgStruct_Desc")) Then objItemBankTokenDetail.BankToken_Company_Desc = sqlReader.GetString(sqlReader.GetOrdinal("OrgStruct_Desc"))
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Bank_Code")) Then objItemBankTokenDetail.BankToken_Bank_Code = sqlReader.GetString(sqlReader.GetOrdinal("Bank_Code"))
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Bank_Desc")) Then objItemBankTokenDetail.BankToken_Bank_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Bank_Desc"))
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Location_Code")) Then objItemBankTokenDetail.BankToken_BankLocation_Code = sqlReader.GetString(sqlReader.GetOrdinal("Location_Code"))
        If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Location_Desc")) Then objItemBankTokenDetail.BankToken_BankLocation_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Location_Desc"))

        lstItemBankTokenDetail.Add(objItemBankTokenDetail)
      End While

      sqlReader.Close()

    Catch ex As Exception
      rObjMessage.MsgCode = "GettingItemBankTokenDetailList"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgBody = ex.Message
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return lstItemBankTokenDetail

  End Function


    Public Shared Function GetRequestItemBankToken(ByVal rStrCompanyCode As String, ByVal rStrSysNo As String, ByVal rStrEntityGroup As String,
                                                    ByVal rStrEmployeeID As String, ByRef rObjMessage As MessageObject) As List(Of RequestItem)

        Dim objRequestItem As RequestItem
        Dim lstRequestItem As List(Of RequestItem) = New List(Of RequestItem)()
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
				 select distinct a.Company_Code,a.Request_RefNo, a.Request_SysNo from Request_Item_Head a
          LEFT JOIN Request_Item_BankToken b on a.Company_Code = b.Company_Code and a.Request_SysNo = b.Request_SysNo 
          WHERE ( b.Item_SysNo = @sys_no or @sys_no is null) 
          and (b.EntityGroup_Code = @entitygroup or @entitygroup is null)
          and a.Emp_ID = @emp_id
          Order by a.Request_RefNo desc
</string>.Value
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@sys_no", rStrSysNo)
            sqlCmd.Parameters.AddWithValue("@entitygroup", rStrEntityGroup)
            sqlCmd.Parameters.AddWithValue("@emp_id", rStrEmployeeID)
            sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objRequestItem = New RequestItem
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Company_Code")) Then objRequestItem.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Request_RefNo")) Then objRequestItem.Request_RefNo = sqlReader.GetString(sqlReader.GetOrdinal("Request_RefNo"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("Request_SysNo")) Then objRequestItem.Request_SysNo = sqlReader.GetString(sqlReader.GetOrdinal("Request_SysNo"))
                lstRequestItem.Add(objRequestItem)
            End While

            sqlReader.Close()

        Catch ex As Exception
            rObjMessage.MsgCode = "GettingItemBankTokenDetailList"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.Message
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return lstRequestItem

    End Function

    Public Shared Function GetRequestTypeItemBankToken(ByVal rStrRequest_SysNo As String, ByRef rObjMessage As MessageObject) As List(Of RequestItem)

        Dim objRequestItem As RequestItem
        Dim lstRequestItem As List(Of RequestItem) = New List(Of RequestItem)()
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
				 select Type as BankToken_Request_Type from Request_Item_BankToken WHERE Request_SysNo = @Request_SysNo </string>.Value
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()

            sqlCmd.Parameters.AddWithValue("@Request_SysNo", rStrRequest_SysNo)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objRequestItem = New RequestItem
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("BankToken_Request_Type")) Then objRequestItem.BankToken_Request_Type = sqlReader.GetString(sqlReader.GetOrdinal("BankToken_Request_Type"))
                lstRequestItem.Add(objRequestItem)
            End While

            sqlReader.Close()

        Catch ex As Exception
            rObjMessage.MsgCode = "GettingItemBankTokenDetailList"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.Message
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return lstRequestItem

    End Function

    Public Shared Function GetItemBankTokenDetailList(ByVal rStrCompanyCode As String, ByVal rStrSysNo As String, ByVal rStrEntityGroup As String, _
                                                    ByRef rObjMessage As MessageObject, ByVal rStrSort As String, _
                                                    Optional ByVal rblnCheckAccess As Boolean = False) As List(Of ItemBankTokenDetail)

    Dim objItemBankTokenDetail As ItemBankTokenDetail
    Dim lstItemBankTokenDetail As List(Of ItemBankTokenDetail) = New List(Of ItemBankTokenDetail)()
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
				  SELECT a.*,bd.*,
				    ISNULL(b.User_Name, '') AS Created_By_Name,
				    ISNULL(c.User_Name, '') AS LastUpdated_By_Name,
				    ISNULL(d.OrgStruct_Description, '') AS OrgStruct_Desc,
				    ISNULL(f.Description, '') AS Bank_Desc,
				    ISNULL(l.Description, '') AS Location_Desc ,
            ISNULL(r.Description, '-') as AccessRight_Desc,
      		(select top 1 type from Item_BankToken_Head where BankToken_SysNo = BD.BankToken_SysNo) as BankToken_Type
		      FROM Master_BankTokenEntityGroupDetail AS a 
			      LEFT JOIN Item_BankToken_Detail AS bd ON  a.Company_Code = bd.Company_Code AND a.GroupDetail_SysNo = bd.GroupDetail_SysNo 
                                                      AND (BD.BankToken_SysNo = @sys_no OR ISNULL(@sys_no,'')=  '') 
			      LEFT JOIN User_Head b ON a.Company_Code = b.Company_Code AND a.Created_By = b.User_ID 
			      LEFT JOIN User_Head c ON a.Company_Code = c.Company_Code AND a.LastUpdated_By = c.User_ID 
			      LEFT JOIN OrgStruct_Head d ON a.Company_Code = d.Company_Code AND a.OrgStruct_Code = d.OrgStruct_Code
			      LEFT JOIN Master_BankTokenBank f ON a.Company_Code = f.Company_Code AND a.Bank_Code = f.Code
			      LEFT JOIN Master_BankTokenBankLocation l ON a.Company_Code = l.Company_Code AND a.Location_Code = l.Code 
            LEFT JOIN  Sys_BankTokenAccessRight r on a.Company_Code = r.Company_Code AND bd.AccessRight_Code = r.Code and r.Culture_Code = @culture_code
          WHERE	a.Company_Code = @company_code AND 
				      a.status= 'A' AND 
              (a.EntityGroup_Code = @entitygroup OR ISNULL(@entitygroup,'')=  '')
		       ORDER BY OrgStruct_Desc,Bank_Desc, Location_Desc, AccessRight_Desc
</string>.Value
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@sys_no", rStrSysNo)
      sqlCmd.Parameters.AddWithValue("@entitygroup", rStrEntityGroup)
      sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objItemBankTokenDetail = LoadItemBankTokenDetail(sqlReader)
        If rblnCheckAccess = False Or (Not String.IsNullOrEmpty(objItemBankTokenDetail.AccessRight_Code)) Then lstItemBankTokenDetail.Add(objItemBankTokenDetail)
      End While

      sqlReader.Close()

    Catch ex As Exception
      rObjMessage.MsgCode = "GettingItemBankTokenDetailList"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgBody = ex.Message
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return lstItemBankTokenDetail

  End Function

  Public Shared Sub InsertUpdateItemBankToken(ByVal rObjItemBankToken As ItemBankToken, ByRef rObjMessage As MessageObject)

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlCmdLocked As SqlCommand
    Dim sqlReaderLocked As SqlDataReader
    Dim strSQL As String = ""

    Dim strPrefix As String = ""
    Dim strSuffix As String = ""
    Dim strFormat As String = ""
    Dim lngLastReadyNumber As Long = 0
    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction()

    Dim conSQLLocked = New SqlConnection(GeneralManager.GetConnectionString)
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

      If (rObjItemBankToken.Action = "INSERT") Then
        '------------------------------------------------------------------------------------------------
        '-- generate auto number
        '------------------------------------------------------------------------------------------------
        strSQL = <string>
					Update SYS_AutoNumberItemBankTokenHead
					Set    LastReadyNumber = LastReadyNumber + 1
					Where  Company_Code    = @company_code
					Select * 
					From   SYS_AutoNumberItemBankTokenHead
					Where  Company_Code = @company_code
				</string>.Value()
        '------------------------------------------------------------------------------------------------
        sqlCmdLocked.CommandText = strSQL
        sqlCmdLocked.Parameters.Clear()
        sqlCmdLocked.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rObjItemBankToken.Company_Code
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
        rObjItemBankToken.BankToken_SysNo = strPrefix & Format(lngLastReadyNumber, strFormat) & strSuffix
        rObjItemBankToken.Item_Code = rObjItemBankToken.BankToken_SysNo
        '------------------------------------------------------------------------------------------------
        '--- end auto number
        '------------------------------------------------------------------------------------------------

        strSQL = <string>
					INSERT INTO Item_BankToken_Head( 
					  Company_Code, 
					  BankToken_SysNo, 
					  Item_Code,
                      Type,
					  EntityGroup_Code, 
					  BankToken_RefNo, 
					  isPassword, 
					  Remark, 
					  Status, 
					  Created_By, 
					  Creation_Date, 
					  LastUpdated_By, 
					  LastUpdated_Date) 
					VALUES ( 
					  @company_code, 
					  @banktoken_sysno, 
					  @item_code, 
                      @type, 
					  @entitygroup_code, 
					  @BankToken_RefNo, 
					  @isPassword, 
					  @remark, 
					  @status, 
					  @created_by, 
					  GETDATE(), 
					  @lastupdated_by, 
					  GETDATE())
				</string>.Value()

      Else
        strSQL = <string>
					UPDATE Item_BankToken_Head SET 
					  EntityGroup_Code = @entitygroup_code, 
					  BankToken_RefNo = @BankToken_RefNo, 
					  isPassword = @isPassword, 
					  Remark = @remark, 
					  Status = @status, 
                      Type = @type, 
					  LastUpdated_By = @lastupdated_by, 
					  LastUpdated_Date = GETDATE() 
					WHERE 
					   Company_Code = @company_code AND 
					   BankToken_SysNo = @banktoken_sysno
				</string>.Value()
      End If

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", IIf(rObjItemBankToken.Company_Code.Length <= 0, DBNull.Value, rObjItemBankToken.Company_Code))
      sqlCmd.Parameters.AddWithValue("@banktoken_sysno", IIf(rObjItemBankToken.BankToken_SysNo.Length <= 0, DBNull.Value, rObjItemBankToken.BankToken_SysNo))
      sqlCmd.Parameters.AddWithValue("@item_code", IIf(rObjItemBankToken.Item_Code.Length <= 0, DBNull.Value, rObjItemBankToken.Item_Code))
            sqlCmd.Parameters.AddWithValue("@entitygroup_code", IIf(rObjItemBankToken.EntityGroup_Code.Length <= 0, DBNull.Value, rObjItemBankToken.EntityGroup_Code))
            sqlCmd.Parameters.AddWithValue("@type", IIf(rObjItemBankToken.Banktoken_type.Length <= 0, DBNull.Value, rObjItemBankToken.Banktoken_type))
            sqlCmd.Parameters.AddWithValue("@BankToken_RefNo", IIf(rObjItemBankToken.BankToken_RefNo.Length <= 0, DBNull.Value, rObjItemBankToken.BankToken_RefNo))
      sqlCmd.Parameters.AddWithValue("@isPassword", IIf(rObjItemBankToken.IsPassword.Length <= 0, DBNull.Value, rObjItemBankToken.IsPassword))
      sqlCmd.Parameters.AddWithValue("@remark", IIf(rObjItemBankToken.Remark.Length <= 0, DBNull.Value, rObjItemBankToken.Remark))
      sqlCmd.Parameters.AddWithValue("@status", IIf(rObjItemBankToken.Status.Length <= 0, DBNull.Value, rObjItemBankToken.Status))
      sqlCmd.Parameters.AddWithValue("@created_by", IIf(rObjItemBankToken.Created_By.Length <= 0, DBNull.Value, rObjItemBankToken.Created_By))
      sqlCmd.Parameters.AddWithValue("@lastupdated_by", IIf(rObjItemBankToken.LastUpdated_By.Length <= 0, DBNull.Value, rObjItemBankToken.LastUpdated_By))
      sqlCmd.ExecuteNonQuery()
      trnSQL.Commit()

    Catch ex As SqlException
      trnSQL.Rollback()
      If (ex.Number = 2627 Or ex.Number = 2601) Then
        rObjMessage.MsgCode = "DuplicationRecordItemBankToken"
        rObjMessage.MsgType = "W"
      Else
        rObjMessage.MsgCode = "InsertingUpdatingItemBankToken"
        rObjMessage.MsgType = "E"
      End If
      rObjMessage.MsgBody = ex.Message
      Throw
    Catch ex As Exception
      trnSQL.Rollback()
      rObjMessage.MsgCode = "InsertingUpdatingItemBankToken"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgBody = ex.Message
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

  Public Shared Sub DeleteItemBankToken(ByVal rObjItemBankToken As ItemBankToken, ByRef rObjMessage As MessageObject)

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
      strSQL = <![CDATA[
				 Delete From Item_BankToken_Head
				 Where 
				   Company_Code = @company_code AND 
				   BankToken_SysNo = @banktoken_sysno 
			]]>.Value()
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rObjItemBankToken.Company_Code)
      sqlCmd.Parameters.AddWithValue("@banktoken_sysno", rObjItemBankToken.BankToken_SysNo)
      sqlCmd.ExecuteNonQuery()
      trnSQL.Commit()

    Catch ex As Exception
      trnSQL.Rollback()
      rObjMessage.MsgCode = "DeletingItemBankToken"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgBody = ex.Message
      Throw
    Finally
      trnSQL.Dispose()
      conSQL.Close()
      conSQL.Dispose()
    End Try

  End Sub

#End Region

#Region "Public functions (Item Bank Token Detail)"

  Public Shared Sub InsertUpdateItemBankTokenDetailByHandoverSysNo(ByVal rStrHandoverSysNo As String, ByRef rObjMessage As MessageObject)

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlCmdLocked As SqlCommand
    'Dim sqlReaderLocked As SqlDataReader
    Dim strSQL As String = ""

    Dim strPrefix As String = ""
    Dim strSuffix As String = ""
    Dim strFormat As String = ""
    Dim lngLastReadyNumber As Long = 0
    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction()

    Dim conSQLLocked = New SqlConnection(GeneralManager.GetConnectionString)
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
      '------------------------------------------------------------------------------------------------
      'deleting
      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & " DELETE Item_BankToken_Detail "
      strSQL = strSQL & " WHERE BankToken_SysNo IN ( "
      strSQL = strSQL & "  Select DISTINCT IBH.BankToken_SysNo "
      strSQL = strSQL & "  FROM Handover_Item_Head HIH "
      strSQL = strSQL & "   JOIN Handover_Item_Detail HID ON HIH.Handover_SysNo = HID.Handover_SysNo AND HIH.Company_Code  = HID.Company_Code "
      strSQL = strSQL & "   JOIN Request_Item_BankToken RIB ON HIH.Request_SysNo = RIB.Request_SysNo  AND HID.EntityGroup_Code = RIB.EntityGroup_Code  AND HIH.Company_Code  = RIB.Company_Code "
      strSQL = strSQL & "   JOIN Item_BankToken_Head IBH ON IBH.BankToken_SysNo = HID.Item_SysNo and HID.EntityGroup_Code = IBH.EntityGroup_Code  AND HIH.Company_Code  = IBH.Company_Code "
      strSQL = strSQL & "  WHERE HIH.Handover_SysNo = @Handover_SysNo "
      strSQL = strSQL & " ) "
      '------------------------------------------------------------------------------------------------
      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@Handover_SysNo", rStrHandoverSysNo)
      sqlCmd.ExecuteNonQuery()
      '------------------------------------------------------------------------------------------------

      '------------------------------------------------------------------------------------------------
      'inserting
      '------------------------------------------------------------------------------------------------ 
      strSQL = <string> 
                  INSERT Item_BankToken_Detail(Company_Code, BankToken_SysNo, GroupDetail_SysNo, AccessRight_Code,Created_By ,Creation_Date ,LastUpdated_By ,LastUpdated_Date )  
                        SELECT HIH.Company_Code, HID.Item_SysNo, RIB.GroupDetail_SysNo ,RIB.AccessRight_Code ,@user_id, GETDATE(),@user_id, GETDATE() 
                        FROM Handover_Item_Head HIH 
                          JOIN Handover_Item_Detail HID ON HIH.Handover_SysNo = HID.Handover_SysNo 
					                AND HIH.Company_Code  = HID.Company_Code 
                          JOIN Request_Item_BankToken RIB ON HIH.Request_SysNo = RIB.Request_SysNo  
					                AND RIB.Item_SysNo = HID.Item_SysNo 
					                AND HIH.Company_Code  = RIB.Company_Code  
                        WHERE HIH.Handover_SysNo = @Handover_SysNo and HID.HandoverItemDetail_Status NOT IN (@ReturnStatus) 
        </string>.Value()
      '------------------------------------------------------------------------------------------------
      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@Handover_SysNo", rStrHandoverSysNo)
      sqlCmd.Parameters.AddWithValue("@ReturnStatus", GeneralManager.GetHandoverItemDetailStatusReturned)
      sqlCmd.Parameters.AddWithValue("@user_id", GeneralManager.GetCurrentUserID)
      sqlCmd.ExecuteNonQuery()
      '------------------------------------------------------------------------------------------------

      trnSQL.Commit()

    Catch ex As SqlException
      trnSQL.Rollback()
      If (ex.Number = 2627 Or ex.Number = 2601) Then
        rObjMessage.MsgCode = "DuplicationRecordItemBankToken"
        rObjMessage.MsgType = "W"
      Else
        rObjMessage.MsgCode = "InsertingUpdatingItemBankToken"
        rObjMessage.MsgType = "E"
      End If
      rObjMessage.MsgBody = ex.Message
      Throw
    Catch ex As Exception
      trnSQL.Rollback()
      rObjMessage.MsgCode = "InsertingUpdatingItemBankToken"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgBody = ex.Message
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

  Public Shared Sub DeleteItemBankTokenDetailByHandoverSysNo(ByVal rStrHandoverSysNo As String, ByRef rObjMessage As MessageObject)

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlCmdLocked As SqlCommand
    'Dim sqlReaderLocked As SqlDataReader
    Dim strSQL As String = ""

    Dim strPrefix As String = ""
    Dim strSuffix As String = ""
    Dim strFormat As String = ""
    Dim lngLastReadyNumber As Long = 0
    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction()

    Dim conSQLLocked = New SqlConnection(GeneralManager.GetConnectionString)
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
      '------------------------------------------------------------------------------------------------
      'deleting
      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & " DELETE Item_BankToken_Detail "
      strSQL = strSQL & " WHERE BankToken_SysNo IN ( "
      strSQL = strSQL & "  Select DISTINCT IBH.BankToken_SysNo "
      strSQL = strSQL & "  FROM Handover_Item_Head HIH "
      strSQL = strSQL & "   JOIN Handover_Item_Detail HID ON HIH.Handover_SysNo = HID.Handover_SysNo AND HIH.Company_Code  = HID.Company_Code "
      strSQL = strSQL & "   JOIN Request_Item_BankToken RIB ON HIH.Request_SysNo = RIB.Request_SysNo  AND HID.EntityGroup_Code = RIB.EntityGroup_Code  AND HIH.Company_Code  = RIB.Company_Code "
      strSQL = strSQL & "   JOIN Item_BankToken_Head IBH ON IBH.BankToken_SysNo = HID.Item_SysNo and HID.EntityGroup_Code = IBH.EntityGroup_Code  AND HIH.Company_Code  = IBH.Company_Code "
      strSQL = strSQL & "  WHERE HIH.Handover_SysNo = @Handover_SysNo "
      strSQL = strSQL & " ) "
      '------------------------------------------------------------------------------------------------
      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@Handover_SysNo", rStrHandoverSysNo)
      sqlCmd.ExecuteNonQuery()
      '------------------------------------------------------------------------------------------------


      trnSQL.Commit()

    Catch ex As SqlException
      trnSQL.Rollback()
      If (ex.Number = 2627 Or ex.Number = 2601) Then
        rObjMessage.MsgCode = "DuplicationRecordItemBankToken"
        rObjMessage.MsgType = "W"
      Else
        rObjMessage.MsgCode = "InsertingUpdatingItemBankToken"
        rObjMessage.MsgType = "E"
      End If
      rObjMessage.MsgBody = ex.Message
      Throw
    Catch ex As Exception
      trnSQL.Rollback()
      rObjMessage.MsgCode = "InsertingUpdatingItemBankToken"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgBody = ex.Message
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

  Public Shared Sub InsertUpdateItemBankTokenDetailByRequestSysNo(ByVal rStrRequestSysNo As String, ByRef rObjMessage As MessageObject)

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim sqlCmdLocked As SqlCommand
    'Dim sqlReaderLocked As SqlDataReader
    Dim strSQL As String = ""

    Dim strPrefix As String = ""
    Dim strSuffix As String = ""
    Dim strFormat As String = ""
    Dim lngLastReadyNumber As Long = 0
    'Dim lstBankTokenSysNo As List(Of String) = New List(Of String)
    Dim i As Integer = 0
    'Dim lstBankToken As List(Of RequestItem) = New List(Of RequestItem)
    'lstBankToken = RequestItemManager.GetBankTokenGroupRequestList(rStrRequestSysNo)
    'For i = 0 To lstBankToken.Count - 1
    '  lstBankTokenSysNo.Add(lstBankToken(i).BankToken_SysNo)
    'Next

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction()

    Dim conSQLLocked = New SqlConnection(GeneralManager.GetConnectionString)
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
      '------------------------------------------------------------------------------------------------
      'deleting
      '------------------------------------------------------------------------------------------------
      strSQL = ""
      strSQL = strSQL & " DELETE Item_BankToken_Detail "
      strSQL = strSQL & " WHERE BankToken_SysNo + GroupDetail_SysNo + AccessRight_Code IN ( "
      strSQL = strSQL & "  Select a.Item_SysNo  + GroupDetail_SysNo  + AccessRight_Code  "
      strSQL = strSQL & "  FROM Request_Item_BankToken a "
      strSQL = strSQL & "  WHERE a.Company_Code   = @company_code "
      strSQL = strSQL & "  and   a.Request_SysNo  = @request_sysno "
      strSQL = strSQL & "  and    a.action_code  in (@revoke_status) "
      strSQL = strSQL & " ) "
      '------------------------------------------------------------------------------------------------
      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", GeneralManager.GetCurrentCompanyCode)
      sqlCmd.Parameters.AddWithValue("@request_sysno", rStrRequestSysNo)
      sqlCmd.Parameters.AddWithValue("@revoke_status", GeneralManager.GetRequestItemBankTokenStatusRevoke)
      sqlCmd.ExecuteNonQuery()
      '------------------------------------------------------------------------------------------------

      '------------------------------------------------------------------------------------------------
      'inserting
      '------------------------------------------------------------------------------------------------ 
      strSQL = ""
      strSQL = strSQL & " INSERT Item_BankToken_Detail(Company_Code, BankToken_SysNo, GroupDetail_SysNo, AccessRight_Code) "
      strSQL = strSQL & " SELECT a.Company_Code, a.Item_SysNo, a.GroupDetail_SysNo ,a.AccessRight_Code "
      strSQL = strSQL & " FROM Request_Item_BankToken a"
      strSQL = strSQL & "  WHERE  a.Company_Code   = @company_code "
      strSQL = strSQL & "  and    a.Request_SysNo  = @request_sysno "
      strSQL = strSQL & "  and    (a.Item_SysNo is not null and Item_SysNo <> '') "
      strSQL = strSQL & "  and    a.action_code not in (@revoke_status) "

      '------------------------------------------------------------------------------------------------
      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", GeneralManager.GetCurrentCompanyCode)
      sqlCmd.Parameters.AddWithValue("@request_sysno", rStrRequestSysNo)
      sqlCmd.Parameters.AddWithValue("@revoke_status", GeneralManager.GetRequestItemBankTokenStatusRevoke)
      sqlCmd.ExecuteNonQuery()
      '------------------------------------------------------------------------------------------------

      trnSQL.Commit()

    Catch ex As SqlException
      trnSQL.Rollback()
      If (ex.Number = 2627 Or ex.Number = 2601) Then
        rObjMessage.MsgCode = "DuplicationRecordItemBankToken"
        rObjMessage.MsgType = "W"
      Else
        rObjMessage.MsgCode = "InsertingUpdatingItemBankToken"
        rObjMessage.MsgType = "E"
      End If
      rObjMessage.MsgBody = ex.Message
      Throw
    Catch ex As Exception
      trnSQL.Rollback()
      rObjMessage.MsgCode = "InsertingUpdatingItemBankToken"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgBody = ex.Message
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



#End Region

#Region "Public functions (Employee)"

  Public Shared Function GetItemBankTokenListByEmployee(ByVal rStrCompanyCode As String, ByVal rStrEmpID As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of RequestItem)

    Dim objItemBankTokenDetail As RequestItem
    Dim lstItemBankTokenDetail As List(Of RequestItem) = New List(Of RequestItem)()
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
            and g.Status = @status_active 
        ORDER BY  
</string>.Value & GetIItemBankTokenListByEmployeeSortBy(rStrSort)
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@status_active", GeneralManager.GetStatusActive)
      sqlCmd.Parameters.AddWithValue("@handoveritemstatus_issued", GeneralManager.GetHandoverItemDetailStatusIssued)
      sqlCmd.Parameters.AddWithValue("@emp_id", rStrEmpID)
      sqlCmd.Parameters.AddWithValue("@banktoken_action_remove", GeneralManager.GetRequestItemBankTokenStatusRevoke)
      sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objItemBankTokenDetail = LoadItemBankTokenListByEmployee(sqlReader)
        lstItemBankTokenDetail.Add(objItemBankTokenDetail)
      End While

      sqlReader.Close()

    Catch ex As Exception
      rObjMessage.MsgCode = "GetItemBankTokenEmployeeList"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgBody = ex.Message
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return lstItemBankTokenDetail

  End Function

  Public Shared Function GetItemBankTokenEmployeeList(ByVal rStrCompanyCode As String, ByVal rStrEntityGroupCode As String, ByVal rStrBankCode As String, ByVal rStrLocationCode As String, ByVal rStrOrgStructCode As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of RequestItem)

    Dim objItemBankTokenDetail As RequestItem
    Dim lstItemBankTokenDetail As List(Of RequestItem) = New List(Of RequestItem)()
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
        select  a.Company_Code, a.Emp_ID, a.Emp_Name, f.AccessRight_Code, h.Description as AccessRight_Desc, i.Code as Action_Code, i.Description as Action_Desc 
            from Employee_Head a
	           JOIN Request_Item_Head b on b.Company_Code = a.Company_Code and b.Emp_ID = a.Emp_ID and b.Status = @status_active
	           JOIN Handover_Item_Head c on c.Company_Code = b.Company_Code and c.Request_SysNo = b.Request_SysNo and c.Status = @status_active
	           JOIN Handover_Item_Detail d on d.Company_Code = c.Company_Code and d.Handover_SysNo = c.Handover_SysNo
	           JOIN Item_BankToken_Head e on e.Company_Code = d.Company_Code and e.BankToken_SysNo = d.Item_SysNo
	           JOIN Item_BankToken_Detail f on f.Company_Code = e.Company_Code and f.BankToken_SysNo = e.BankToken_SysNo
	           JOIN Master_BankTokenEntityGroupDetail g on g.Company_Code = f.Company_Code and g.EntityGroup_Code = e.EntityGroup_Code and g.GroupDetail_SysNo = f.GroupDetail_SysNo 
	           JOIN SYS_BankTokenAccessRight h on h.Company_Code = g.Company_Code and h.Code = f.AccessRight_Code and h.Culture_Code = @culture_code 
             JOIN SYS_RequestItemBankTokenStatus i on i.Company_Code = a.Company_Code and i.Code = @banktoken_action_nochange  and i.Culture_Code = @culture_code
	          WHERE a.Company_Code = @company_code
	          AND d.HandoverItemDetail_Status = @handoveritemstatus_issued
	          AND e.EntityGroup_Code = @entitygroup_code
	          AND g.Bank_Code = @bank_code
	          AND g.OrgStruct_Code = @rgstruct_code
	          AND g.Location_Code = @location_code
	          ORDER BY a.Emp_Name
</string>.Value
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@status_active", GeneralManager.GetStatusActive)
      sqlCmd.Parameters.AddWithValue("@handoveritemstatus_issued", GeneralManager.GetHandoverItemDetailStatusIssued)
      sqlCmd.Parameters.AddWithValue("@entitygroup_code", rStrEntityGroupCode)
      sqlCmd.Parameters.AddWithValue("@bank_code", rStrBankCode)
      sqlCmd.Parameters.AddWithValue("@rgstruct_code", rStrOrgStructCode)
      sqlCmd.Parameters.AddWithValue("@location_code", rStrLocationCode)
      sqlCmd.Parameters.AddWithValue("@banktoken_action_nochange", GeneralManager.GetRequestItemBankTokenStatusNoChange)
      sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objItemBankTokenDetail = LoadItemBankTokenEmployeeList(sqlReader)
        lstItemBankTokenDetail.Add(objItemBankTokenDetail)
      End While

      sqlReader.Close()

    Catch ex As Exception
      rObjMessage.MsgCode = "GetItemBankTokenEmployeeList"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgBody = ex.Message
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return lstItemBankTokenDetail

  End Function

#End Region
End Class
