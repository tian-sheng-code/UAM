Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Web


Public Class MasterBankTokenEntityGroupDB

#Region "Private functions"

  Private Shared Function GetMasterBankTokenEntityGroupSortBy(ByVal rStrSort As String) As String

    Select Case rStrSort
      Case "Company_Code"
        Return "a.Company_Code"
      Case "Company_Code DESC"
        Return "a.Company_Code DESC"
      Case "Code"
        Return "a.Code"
      Case "Code DESC"
        Return "a.Code DESC"
      Case "Description"
        Return "a.Description"
      Case "Description DESC"
        Return "a.Description DESC"
      Case "Description_Local"
        Return "a.Description_Local"
      Case "Description_Local DESC"
        Return "a.Description_Local DESC"
      Case "Bank_Code"
        Return "a.Bank_Code"
      Case "Bank_Code DESC"
        Return "a.Bank_Code DESC"
      Case "Bank_Desc"
        Return "b.Description"
      Case "Bank_Desc DESC"
        Return "b.Description DESC"
      Case "Location"
        Return "b.Location"
      Case "Location DESC"
        Return "b.Location DESC"
      Case "Bank_Location_Desc DESC"
        Return "b.Description + b.Location DESC"
      Case "Sequence"
        Return "a.Sequence"
      Case "Sequence DESC"
        Return "a.Sequence DESC"
      Case "Status"
        Return "a.Status"
      Case "Status DESC"
        Return "a.Status DESC"
      Case "Status_Desc"
        Return "e.Description"
      Case "Status_Desc DESC"
        Return "e.Description DESC"
      Case "Created_By"
        Return "a.Created_By"
      Case "Created_By DESC"
        Return "a.Created_By DESC"
      Case "Created_By_Name"
        Return "c.User_Name"
      Case "Created_By_Name DESC"
        Return "c.User_Name DESC"
      Case "Creation_Date"
        Return "a.Creation_Date"
      Case "Creation_Date DESC"
        Return "a.Creation_Date DESC"
      Case "LastUpdated_By"
        Return "a.LastUpdated_By"
      Case "LastUpdated_By DESC"
        Return "a.LastUpdated_By DESC"
      Case "LastUpdated_By_Name"
        Return "d.User_Name"
      Case "LastUpdated_By_Name DESC"
        Return "d.User_Name DESC"
      Case "LastUpdated_Date"
        Return "a.LastUpdated_Date"
      Case "LastUpdated_Date DESC"
        Return "a.LastUpdated_Date DESC"
      Case Else
        Return "1"
    End Select

  End Function

  Private Shared Function LoadMasterBankTokenEntityGroup(ByRef rSqlReader As SqlDataReader) As MasterBankTokenEntityGroup

    Dim objMasterBankTokenEntityGroup As MasterBankTokenEntityGroup = New MasterBankTokenEntityGroup()
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("Company_Code")) Then objMasterBankTokenEntityGroup.Company_Code = rSqlReader.GetString(rSqlReader.GetOrdinal("Company_Code"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("Code")) Then objMasterBankTokenEntityGroup.Code = rSqlReader.GetString(rSqlReader.GetOrdinal("Code"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("Description")) Then objMasterBankTokenEntityGroup.Description = rSqlReader.GetString(rSqlReader.GetOrdinal("Description"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("Description_Local")) Then objMasterBankTokenEntityGroup.Description_Local = rSqlReader.GetString(rSqlReader.GetOrdinal("Description_Local"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("Bank_Desc")) Then objMasterBankTokenEntityGroup.Bank_Desc = HttpUtility.HtmlDecode(rSqlReader.GetString(rSqlReader.GetOrdinal("Bank_Desc")).Replace("[,]", vbNewLine))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("Location_Desc")) Then objMasterBankTokenEntityGroup.Location_Desc = HttpUtility.HtmlDecode(rSqlReader.GetString(rSqlReader.GetOrdinal("Location_Desc")).Replace("[,]", vbNewLine))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("OrgStruct_Desc")) Then objMasterBankTokenEntityGroup.OrgStruct_Desc = HttpUtility.HtmlDecode(rSqlReader.GetString(rSqlReader.GetOrdinal("OrgStruct_Desc")).Replace("[,]", vbNewLine))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("Sequence")) Then objMasterBankTokenEntityGroup.Sequence = rSqlReader.GetInt32(rSqlReader.GetOrdinal("Sequence"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("Status")) Then objMasterBankTokenEntityGroup.Status = rSqlReader.GetString(rSqlReader.GetOrdinal("Status"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("Status_Desc")) Then objMasterBankTokenEntityGroup.Status_Desc = rSqlReader.GetString(rSqlReader.GetOrdinal("Status_Desc"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("Created_By")) Then objMasterBankTokenEntityGroup.Created_By = rSqlReader.GetString(rSqlReader.GetOrdinal("Created_By"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("Created_By_Name")) Then objMasterBankTokenEntityGroup.Created_By_Name = rSqlReader.GetString(rSqlReader.GetOrdinal("Created_By_Name"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("Creation_Date")) Then objMasterBankTokenEntityGroup.Creation_Date = rSqlReader.GetDateTime(rSqlReader.GetOrdinal("Creation_Date")).ToString(GeneralManager.GetDateTimeFullFormatConfig())
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("LastUpdated_By")) Then objMasterBankTokenEntityGroup.LastUpdated_By = rSqlReader.GetString(rSqlReader.GetOrdinal("LastUpdated_By"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("LastUpdated_By_Name")) Then objMasterBankTokenEntityGroup.LastUpdated_By_Name = rSqlReader.GetString(rSqlReader.GetOrdinal("LastUpdated_By_Name"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("LastUpdated_Date")) Then objMasterBankTokenEntityGroup.LastUpdated_Date = rSqlReader.GetDateTime(rSqlReader.GetOrdinal("LastUpdated_Date")).ToString(GeneralManager.GetDateTimeFullFormatConfig())
    Return objMasterBankTokenEntityGroup

  End Function

  Private Shared Function LoadMasterBankTokenEntityDetail(ByRef rSqlReader As SqlDataReader) As MasterBankTokenEntityGroup.EntityDetail

    Dim objMasterBankTokenEntityDetail As MasterBankTokenEntityGroup.EntityDetail = New MasterBankTokenEntityGroup.EntityDetail()
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("GroupDetail_SysNo")) Then objMasterBankTokenEntityDetail.GroupDetail_SysNo = rSqlReader.GetString(rSqlReader.GetOrdinal("GroupDetail_SysNo"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("OrgStruct_Code")) Then objMasterBankTokenEntityDetail.OrgStruct_Code = rSqlReader.GetString(rSqlReader.GetOrdinal("OrgStruct_Code"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("OrgStruct_Desc")) Then objMasterBankTokenEntityDetail.OrgStruct_Desc = rSqlReader.GetString(rSqlReader.GetOrdinal("OrgStruct_Desc"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("Bank_Code")) Then objMasterBankTokenEntityDetail.Bank_Code = rSqlReader.GetString(rSqlReader.GetOrdinal("Bank_Code"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("Bank_Desc")) Then objMasterBankTokenEntityDetail.Bank_Desc = rSqlReader.GetString(rSqlReader.GetOrdinal("Bank_Desc"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("Location_Code")) Then objMasterBankTokenEntityDetail.Location_Code = rSqlReader.GetString(rSqlReader.GetOrdinal("Location_Code"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("Location_Desc")) Then objMasterBankTokenEntityDetail.Location_Desc = rSqlReader.GetString(rSqlReader.GetOrdinal("Location_Desc"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("Status")) Then objMasterBankTokenEntityDetail.Status_Code = rSqlReader.GetString(rSqlReader.GetOrdinal("Status"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("Status_Desc")) Then objMasterBankTokenEntityDetail.Status_Desc = rSqlReader.GetString(rSqlReader.GetOrdinal("Status_Desc"))
    Return objMasterBankTokenEntityDetail

  End Function

  Private Shared Function LoadMasterBankTokenAccessRight(ByRef rSqlReader As SqlDataReader) As MasterBankTokenEntityGroup

    Dim objMasterBankTokenAccessRight As MasterBankTokenEntityGroup = New MasterBankTokenEntityGroup
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("Code")) Then objMasterBankTokenAccessRight.Access_Code = rSqlReader.GetString(rSqlReader.GetOrdinal("Code"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("Description")) Then objMasterBankTokenAccessRight.Access_Desc = rSqlReader.GetString(rSqlReader.GetOrdinal("Description"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("ItemRequestFilter_Code")) Then objMasterBankTokenAccessRight.Access_FilterCode = rSqlReader.GetString(rSqlReader.GetOrdinal("ItemRequestFilter_Code"))
    Return objMasterBankTokenAccessRight

  End Function

#End Region

#Region "Public functions (Department)"
  Public Shared Function GetMasterBankTokenDepts(ByVal rStrCompanyCode As String, ByRef rObjMessage As MessageObject, rStrSort As String) As List(Of MasterBankTokenEntityGroup)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master list information.                                   ---
    '-----------------------------------------------------------------------------------------

    Dim lstBankTokenDepts As List(Of MasterBankTokenEntityGroup) = New List(Of MasterBankTokenEntityGroup)
    Dim objBankTokenDept As MasterBankTokenEntityGroup = Nothing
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
            strSQL = strSQL & "Select Distinct a.Company_Code, a.Dept_Code as Code, b.Dept_Description as Description,  h.Short_Name "
            strSQL = strSQL & "From   Master_BankTokenDept as a "
            strSQL = strSQL & "  Left Join OrgStruct_Dept as b on a.Company_Code = b.Company_Code and a.Dept_Code = b.Dept_Code "
            strSQL = strSQL & "  Left Join OrgStruct_Head as h on a.Company_Code = h.Company_Code and h.OrgStruct_Code = b.OrgStruct_Code "
            strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
      strSQL = strSQL & "       (b.Status = @status or @status is null) "
      strSQL = strSQL & "Order  By b.Dept_Description "
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@status", GeneralManager.GetStatusActive)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objBankTokenDept = New MasterBankTokenEntityGroup()
        objBankTokenDept.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
        objBankTokenDept.Dept_Code = sqlReader.GetString(sqlReader.GetOrdinal("Code"))
                objBankTokenDept.Dept_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Description"))
                objBankTokenDept.OrgStruct_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Short_Name"))

                lstBankTokenDepts.Add(objBankTokenDept)
      End While

      sqlReader.Close()



    Catch ex As SqlException
      rObjMessage.MsgCode = "GettingBankTokenDepts"
      rObjMessage.MsgNumber = ex.Number
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return lstBankTokenDepts

  End Function

  Public Shared Sub InsertUpdateMasterBankTokenDept(ByVal rObjMasterBankTokenEntityGroup As MasterBankTokenEntityGroup, ByRef rObjMessage As MessageObject)

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    Dim strPrefix As String = ""
    Dim strSuffix As String = ""
    Dim strFormat As String = ""
    Dim lngLastReadyNumber As String = ""
    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()
    Dim trnSQL = conSQL.BeginTransaction()

    sqlCmd = New SqlCommand()
    sqlCmd.Connection = conSQL
    sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
    sqlCmd.Transaction = trnSQL

    Try


      strSQL = <string>
					INSERT INTO Master_BankTokenDept( 
					  Company_Code, 
					  Dept_Code, 
					  Status, 
					  Created_By, 
					  Creation_Date, 
					  LastUpdated_By, 
					  LastUpdated_Date) 
					VALUES ( 
					  @company_code, 
					  @dept_code, 
					  @status, 
					  @created_by, 
					  GETDATE(), 
					  @lastupdated_by, 
					  GETDATE())
				</string>.Value


      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", IIf(rObjMasterBankTokenEntityGroup.Company_Code.Length <= 0, DBNull.Value, rObjMasterBankTokenEntityGroup.Company_Code))
      sqlCmd.Parameters.AddWithValue("@dept_code", IIf(rObjMasterBankTokenEntityGroup.Dept_Code.Length <= 0, DBNull.Value, rObjMasterBankTokenEntityGroup.Dept_Code))
      sqlCmd.Parameters.AddWithValue("@status", IIf(rObjMasterBankTokenEntityGroup.Status.Length <= 0, DBNull.Value, rObjMasterBankTokenEntityGroup.Status))
      sqlCmd.Parameters.AddWithValue("@created_by", IIf(rObjMasterBankTokenEntityGroup.Created_By.Length <= 0, DBNull.Value, rObjMasterBankTokenEntityGroup.Created_By))
      sqlCmd.Parameters.AddWithValue("@lastupdated_by", IIf(rObjMasterBankTokenEntityGroup.LastUpdated_By.Length <= 0, DBNull.Value, rObjMasterBankTokenEntityGroup.LastUpdated_By))
      sqlCmd.ExecuteNonQuery()


      trnSQL.Commit()

    Catch ex As SqlException
      trnSQL.Rollback()
      If (ex.Number = 2627 Or ex.Number = 2601) Then
        rObjMessage.MsgCode = "DuplicationRecordMasterBankTokenDept"
        rObjMessage.MsgType = "W"
      Else
        rObjMessage.MsgCode = "InsertingUpdatingMasterBankTokenDept"
        rObjMessage.MsgType = "E"
      End If
      rObjMessage.MsgBody = ex.Message
      Throw
    Catch ex As Exception
      trnSQL.Rollback()
      rObjMessage.MsgCode = "InsertingUpdatingMasterBankTokenDept"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgBody = ex.Message
      Throw
    Finally
      trnSQL.Dispose()
      conSQL.Close()
      conSQL.Dispose()
    End Try

  End Sub


  Public Shared Sub DeleteMasterBankTokenDept(ByVal rObjMasterBankTokenEntityGroup As MasterBankTokenEntityGroup, ByRef rObjMessage As MessageObject)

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
				 Delete From Master_BankTokenDept
				 Where 
				   Company_Code = @company_code AND 
				   Dept_Code = @dept_code 
			]]>.Value()
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rObjMasterBankTokenEntityGroup.Company_Code)
      sqlCmd.Parameters.AddWithValue("@dept_code", rObjMasterBankTokenEntityGroup.Dept_Code)
      sqlCmd.ExecuteNonQuery()


      trnSQL.Commit()

    Catch ex As Exception
      trnSQL.Rollback()
      rObjMessage.MsgCode = "DeletingMasterBankTokenEntityGroup"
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

#Region "Public functions"

  Public Shared Function GetMasterBankTokenEntityGroup(ByVal rStrCompanyCode As String, ByVal rStrCode As String, ByRef rObjMessage As MessageObject) As MasterBankTokenEntityGroup

    Dim objMasterBankTokenEntityGroup As MasterBankTokenEntityGroup = New MasterBankTokenEntityGroup()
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
          ISNULL(c.User_Name, '') AS Created_By_Name,
          ISNULL(d.User_Name, '') AS LastUpdated_By_Name,
          ISNULL(e.Description, '') AS Status_Desc,
          '' AS Bank_Desc,
          '' AS Location_Desc,
          '' AS OrgStruct_Desc
				FROM Master_BankTokenEntityGroup AS a 
          LEFT JOIN User_Head c ON a.Company_Code = c.Company_Code AND a.Created_By = c.User_ID 
          LEFT JOIN User_Head d ON a.Company_Code = d.Company_Code AND a.LastUpdated_By = d.User_ID 
          LEFT JOIN SYS_MasterStatus e ON a.Company_Code = e.Company_Code AND a.Status = e.Code and e.Culture_Code = @culture_code 
				WHERE 
					a.Company_Code = @company_code AND 
					a.Code = @code
			</string>.Value
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@code", rStrCode)
      sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      If sqlReader.Read() Then
        objMasterBankTokenEntityGroup = LoadMasterBankTokenEntityGroup(sqlReader)
        objMasterBankTokenEntityGroup.EntityDetail_List = GetMasterBankTokenEntityDetailList(rStrCompanyCode, rStrCode, rObjMessage)
      End If

      sqlReader.Close()

    Catch ex As Exception
      rObjMessage.MsgCode = "GettingMasterBankTokenEntityGroup"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgBody = ex.Message
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return objMasterBankTokenEntityGroup

  End Function

  Public Shared Function GetMasterBankTokenEntityDetailList(ByVal rStrCompanyCode As String, ByVal rStrEntityGroupCode As String, ByRef rObjMessage As MessageObject) As List(Of MasterBankTokenEntityGroup.EntityDetail)

    Dim objMasterBankTokenEntityDetail As MasterBankTokenEntityGroup.EntityDetail
    Dim lstMasterBankTokenEntityDetail As List(Of MasterBankTokenEntityGroup.EntityDetail) = New List(Of MasterBankTokenEntityGroup.EntityDetail)()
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
					ISNULL(b.User_Name, '') AS Created_By_Name,
					ISNULL(c.User_Name, '') AS LastUpdated_By_Name,
          ISNULL(d.OrgStruct_Description, '') AS OrgStruct_Desc,
          ISNULL(f.Description, '') AS Bank_Desc,
          ISNULL(l.Description, '') AS Location_Desc,
          ISNULL(e.Description, '') AS EntityGroup_Desc, 
          ISNULL(s.Description, '') AS Status_Desc 
				FROM Master_BankTokenEntityGroupDetail AS a 
					LEFT JOIN User_Head b ON a.Company_Code = b.Company_Code AND a.Created_By = b.User_ID 
					LEFT JOIN User_Head c ON a.Company_Code = c.Company_Code AND a.LastUpdated_By = c.User_ID 
				  LEFT JOIN OrgStruct_Head d ON a.Company_Code = d.Company_Code AND a.OrgStruct_Code = d.OrgStruct_Code
          LEFT JOIN Master_BankTokenEntityGroup e ON a.Company_Code = e.Company_Code AND a.EntityGroup_Code = e.Code
          LEFT JOIN Master_BankTokenBank f ON a.Company_Code = f.Company_Code AND a.Bank_Code = f.Code
          LEFT JOIN Master_BankTokenBankLocation l ON a.Company_Code = l.Company_Code AND a.Location_Code = l.Code 
          LEFT JOIN SYS_MasterStatus s ON a.Company_Code = s.Company_Code AND a.Status = s.Code and s.Culture_Code = @culture_code 
        WHERE a.Company_Code = @company_code AND 
					a.EntityGroup_Code = @entity_group_code 
				ORDER BY Status_Desc, OrgStruct_Desc, Location_Desc 
      </string>.Value
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@entity_group_code", rStrEntityGroupCode)
      sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objMasterBankTokenEntityDetail = LoadMasterBankTokenEntityDetail(sqlReader)
        lstMasterBankTokenEntityDetail.Add(objMasterBankTokenEntityDetail)
      End While

      sqlReader.Close()

    Catch ex As Exception
      rObjMessage.MsgCode = "GettingMasterBankTokenEntityDetailList"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgBody = ex.Message
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return lstMasterBankTokenEntityDetail

  End Function

  Public Shared Function GetMasterBankTokenEntityDetailSet(ByVal rStrCompanyCode As String, ByVal rStrEntityGroupCode As String, ByRef rObjMessage As MessageObject) As DataSet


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
      strSQL = <string>
				SELECT a.*,
					ISNULL(b.User_Name, '') AS Created_By_Name,
					ISNULL(c.User_Name, '') AS LastUpdated_By_Name,
          ISNULL(d.OrgStruct_Description, '') AS OrgStruct_Desc,
          ISNULL(f.Description, '') AS Bank_Desc,
          ISNULL(l.Description, '') AS Location_Desc,
          ISNULL(e.Description, '') AS EntityGroup_Desc, 
          ISNULL(s.Description, '') AS Status_Desc 
				FROM Master_BankTokenEntityGroupDetail AS a 
					LEFT JOIN User_Head b ON a.Company_Code = b.Company_Code AND a.Created_By = b.User_ID 
					LEFT JOIN User_Head c ON a.Company_Code = c.Company_Code AND a.LastUpdated_By = c.User_ID 
				  LEFT JOIN OrgStruct_Head d ON a.Company_Code = d.Company_Code AND a.OrgStruct_Code = d.OrgStruct_Code
          LEFT JOIN Master_BankTokenEntityGroup e ON a.Company_Code = e.Company_Code AND a.EntityGroup_Code = e.Code
          LEFT JOIN Master_BankTokenBank f ON a.Company_Code = f.Company_Code AND a.Bank_Code = f.Code
          LEFT JOIN Master_BankTokenBankLocation l ON a.Company_Code = l.Company_Code AND a.Location_Code = l.Code 
          LEFT JOIN SYS_MasterStatus s ON a.Company_Code = s.Company_Code AND a.Status = s.Code and s.Culture_Code = @culture_code 
        WHERE a.Company_Code = @company_code AND 
					a.EntityGroup_Code = @entity_group_code 
				ORDER BY Status_Desc, OrgStruct_Desc, Location_Desc 
      </string>.Value
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetCultureCode)
      sqlCmd.Parameters.AddWithValue("@entity_group_code", rStrEntityGroupCode)
      sqlAdapter = New SqlDataAdapter(sqlCmd)
      sqlAdapter.Fill(dtsThis)

    Catch ex As Exception
      rObjMessage.MsgCode = "GettingMasterBankTokenEntityDetailList"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgBody = ex.Message
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return dtsThis

  End Function


  Public Shared Function GetMasterBankTokenEntityGroupList(ByVal rStrCompanyCode As String, ByVal rStrGroupCode As String, ByVal rStrGroupDescription As String, ByVal rStrBankCode As String, ByVal rStrLocationCode As String, ByVal rStrOrgStructCode As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of MasterBankTokenEntityGroup)

    Dim objMasterBankTokenEntityGroup As MasterBankTokenEntityGroup
    Dim lstMasterBankTokenEntityGroup As List(Of MasterBankTokenEntityGroup) = New List(Of MasterBankTokenEntityGroup)()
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
                  ISNULL(c.User_Name, '') AS Created_By_Name,
                  ISNULL(d.User_Name, '') AS LastUpdated_By_Name,
                  ISNULL(e.Description, '') AS Status_Desc,

                  STUFF((select distinct '[,] ' + l.Description AS [text()]
					        from Master_BankTokenEntityGroupDetail ad
						        LEFT JOIN Master_BankTokenBankLocation l ON ad.Company_Code = l.Company_Code AND ad.Location_Code = l.Code
					        WHERE a.Company_Code = ad.Company_Code AND a.Code = ad.EntityGroup_Code AND ad.status = 'A'
		                For XML PATH (''), TYPE).value('.', 'VARCHAR(MAX)'),1,4,'')  AS Location_Desc,

                  STUFF((select distinct '[,] ' + l.Description AS [text()]
					        from Master_BankTokenEntityGroupDetail ad
						        LEFT JOIN Master_BankTokenBank l ON ad.Company_Code = l.Company_Code AND ad.Bank_Code = l.Code
					        WHERE a.Company_Code = ad.Company_Code AND a.Code = ad.EntityGroup_Code AND ad.status = 'A' 
		                For XML PATH (''), TYPE).value('.', 'VARCHAR(MAX)'),1,4,'')  AS Bank_Desc,

                  STUFF((select distinct '[,] ' + l.OrgStruct_Description AS [text()]
					        from Master_BankTokenEntityGroupDetail ad
						        LEFT JOIN OrgStruct_Head  l ON ad.Company_Code = l.Company_Code AND ad.OrgStruct_Code = l.OrgStruct_Code
					        WHERE a.Company_Code = ad.Company_Code AND a.Code = ad.EntityGroup_Code AND ad.status = 'A' 
		                For XML PATH (''), TYPE).value('.', 'VARCHAR(MAX)'),1,4,'')  AS OrgStruct_Desc
         FROM Master_BankTokenEntityGroup AS a  
                  LEFT JOIN User_Head c ON a.Company_Code = c.Company_Code AND a.Created_By = c.User_ID 
                  LEFT JOIN User_Head d ON a.Company_Code = d.Company_Code AND a.LastUpdated_By = d.User_ID 
                  LEFT JOIN SYS_MasterStatus e ON a.Company_Code = e.Company_Code AND a.Status = e.Code and e.Culture_Code = @culture_code 

         WHERE 
		        a.Company_Code = @company_code AND 
		        (a.Code = @entityGroup_code OR @entityGroup_code IS NULL) AND
		        (@entityGroup_desc IS NULL OR a.Description LIKE @entityGroup_desc) AND  
		        (@status IS NULL OR a.Status = @status) AND
		        (@bank_code IS NULL OR a.Code  IN (
				        SELECT EntityGroup_Code 
				        FROM Master_BankTokenEntityGroupDetail 
				        WHERE Company_Code = @company_code
				        AND bank_Code = @bank_code
                AND status = 'A'
			        )) AND
		        (@Location_code IS NULL OR a.Code  IN (
				        SELECT EntityGroup_Code 
				        FROM Master_BankTokenEntityGroupDetail 
				        WHERE Company_Code = @company_code
				        AND Location_Code = @Location_code
                AND status = 'A'
			        )) AND
		        (@OrgStruct_code IS NULL OR a.Code  IN (
				        SELECT EntityGroup_Code 
				        FROM Master_BankTokenEntityGroupDetail 
				        WHERE Company_Code = @company_code
				        AND OrgStruct_Code = @OrgStruct_code
                AND status = 'A'
			        ))
          )a  
      ORDER BY a.Description
               </string>.Value
      '------------------------------------------------------------------------------------------------
      If Not String.IsNullOrEmpty(rStrSort) Then strSQL = strSQL & "ORDER BY " & rStrSort

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@entityGroup_code", IIf(rStrGroupCode = "", DBNull.Value, rStrGroupCode))
      sqlCmd.Parameters.AddWithValue("@entityGroup_desc", IIf(rStrGroupDescription = "", DBNull.Value, "%" & rStrGroupDescription & "%"))
      sqlCmd.Parameters.AddWithValue("@bank_code", IIf(rStrBankCode = "", DBNull.Value, rStrBankCode))
      sqlCmd.Parameters.AddWithValue("@Location_code", IIf(rStrLocationCode = "", DBNull.Value, rStrLocationCode))
      sqlCmd.Parameters.AddWithValue("@OrgStruct_code", IIf(rStrOrgStructCode = "", DBNull.Value, rStrOrgStructCode))
      sqlCmd.Parameters.AddWithValue("@status", IIf(rStrStatus = "", DBNull.Value, rStrStatus))
      sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objMasterBankTokenEntityGroup = LoadMasterBankTokenEntityGroup(sqlReader)
        lstMasterBankTokenEntityGroup.Add(objMasterBankTokenEntityGroup)
      End While

      sqlReader.Close()

    Catch ex As Exception
      rObjMessage.MsgCode = "GettingMasterBankTokenEntityGroupList"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgBody = ex.Message
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return lstMasterBankTokenEntityGroup

  End Function

  Public Shared Sub InsertUpdateMasterBankTokenEntityGroup(ByVal rObjMasterBankTokenEntityGroup As MasterBankTokenEntityGroup, ByRef rObjMessage As MessageObject)

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim strSQL As String = ""

    Dim conSQLLocked As SqlConnection
    Dim sqlCmdLocked As SqlCommand
    Dim sqlReaderLocked As SqlDataReader

    Dim strPrefix As String = ""
    Dim strSuffix As String = ""
    Dim strFormat As String = ""
    Dim lngLastReadyNumber As String = ""
    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()

    conSQLLocked = New SqlConnection(GeneralManager.GetConnectionString)
    conSQLLocked.Open()
    Dim trnSQLLocked = conSQLLocked.BeginTransaction(GeneralManager.GetIsolationLevelLocked)

    Dim trnSQL = conSQL.BeginTransaction()

    sqlCmd = New SqlCommand()
    sqlCmd.Connection = conSQL
    sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
    sqlCmd.Transaction = trnSQL

    sqlCmdLocked = New SqlCommand()
    sqlCmdLocked.Connection = conSQLLocked
    sqlCmdLocked.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
    sqlCmdLocked.Transaction = trnSQLLocked

    Try

      If (rObjMasterBankTokenEntityGroup.Action = "INSERT") Then
        '------------------------------------------------------------------------------------------------
        '-- generate auto number
        '------------------------------------------------------------------------------------------------
        Dim strSQLNo As String = <string>
         Update SYS_AutoNumberBankTokenGroupHead
         Set    LastReadyNumber = LastReadyNumber + 1 
         Where  Company_Code    = @company_code 
         Select * 
         From   SYS_AutoNumberBankTokenGroupHead
         Where  Company_Code = @company_code 
          </string>.Value

        sqlCmdLocked.CommandText = strSQLNo
        sqlCmdLocked.Parameters.Clear()
        '------------------------------------------------------------------------------------------------

        sqlCmdLocked.Parameters.AddWithValue("@company_code", SqlDbType.VarChar).Value = rObjMasterBankTokenEntityGroup.Company_Code

        sqlReaderLocked = sqlCmdLocked.ExecuteReader(CommandBehavior.Default)


        While sqlReaderLocked.Read()
          strPrefix = sqlReaderLocked.GetString(sqlReaderLocked.GetOrdinal("Prefix"))
          lngLastReadyNumber = sqlReaderLocked.GetInt64(sqlReaderLocked.GetOrdinal("LastReadyNumber")) - 1
          strSuffix = sqlReaderLocked.GetString(sqlReaderLocked.GetOrdinal("Suffix"))
          strFormat = sqlReaderLocked.GetString(sqlReaderLocked.GetOrdinal("Format"))
        End While
        sqlReaderLocked.Close()
        trnSQLLocked.Commit()


        rObjMasterBankTokenEntityGroup.Code = MasterBankTokenEntityGroupManager.GetAutoBankTokenGroupDetailNo(strPrefix, lngLastReadyNumber, strSuffix, strFormat)

        'If rObjMasterBankTokenEntityGroup.Code.Length <= 0 Then
        '  sqlCmd.CommandText = "select isnull(max(cast(right(Code,6) as int)),0)+1 from Master_BankTokenEntityGroup where Code like 'GROUP______'"
        '  rObjMasterBankTokenEntityGroup.Code = "GROUP" & Format(CType(sqlCmd.ExecuteScalar(), Integer), "000000")
        'End If

        strSQL = <string>
					INSERT INTO Master_BankTokenEntityGroup( 
					  Company_Code, 
					  Code, 
					  Description, 
					  Description_Local,  
					  Sequence, 
					  Status, 
					  Created_By, 
					  Creation_Date, 
					  LastUpdated_By, 
					  LastUpdated_Date) 
					VALUES ( 
					  @company_code, 
					  @code, 
					  @description, 
					  @description_local,  
					  @sequence, 
					  @status, 
					  @created_by, 
					  GETDATE(), 
					  @lastupdated_by, 
					  GETDATE())
				</string>.Value
      Else
        strSQL = <string>
					UPDATE Master_BankTokenEntityGroup SET 
					  Description = @description, 
					  Description_Local = @description_local,  
					  Sequence = @sequence, 
					  Status = @status, 
					  LastUpdated_By = @lastupdated_by, 
					  LastUpdated_Date = GETDATE() 
					WHERE 
					   Company_Code = @company_code AND 
					   Code = @code
				</string>.Value
      End If

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", IIf(rObjMasterBankTokenEntityGroup.Company_Code.Length <= 0, DBNull.Value, rObjMasterBankTokenEntityGroup.Company_Code))
      sqlCmd.Parameters.AddWithValue("@code", IIf(rObjMasterBankTokenEntityGroup.Code.Length <= 0, DBNull.Value, rObjMasterBankTokenEntityGroup.Code))
      sqlCmd.Parameters.AddWithValue("@description", IIf(rObjMasterBankTokenEntityGroup.Description.Length <= 0, DBNull.Value, rObjMasterBankTokenEntityGroup.Description))
      sqlCmd.Parameters.AddWithValue("@description_local", IIf(rObjMasterBankTokenEntityGroup.Description_Local.Length <= 0, DBNull.Value, rObjMasterBankTokenEntityGroup.Description_Local))
      sqlCmd.Parameters.AddWithValue("@sequence", IIf(rObjMasterBankTokenEntityGroup.Sequence.Length <= 0, DBNull.Value, rObjMasterBankTokenEntityGroup.Sequence))
      sqlCmd.Parameters.AddWithValue("@status", IIf(rObjMasterBankTokenEntityGroup.Status.Length <= 0, DBNull.Value, rObjMasterBankTokenEntityGroup.Status))
      sqlCmd.Parameters.AddWithValue("@created_by", IIf(rObjMasterBankTokenEntityGroup.Created_By.Length <= 0, DBNull.Value, rObjMasterBankTokenEntityGroup.Created_By))
      sqlCmd.Parameters.AddWithValue("@lastupdated_by", IIf(rObjMasterBankTokenEntityGroup.LastUpdated_By.Length <= 0, DBNull.Value, rObjMasterBankTokenEntityGroup.LastUpdated_By))
      sqlCmd.ExecuteNonQuery()

      'save entity/company detail
      DeleteMasterBankTokenEntityGroupDetail(sqlCmd, rObjMasterBankTokenEntityGroup.Company_Code, rObjMasterBankTokenEntityGroup.Code, rObjMessage)
      If Not IsNothing(rObjMasterBankTokenEntityGroup.EntityDetail_List) Then
        For Each objMasterBankTokenDetail As MasterBankTokenEntityGroup.EntityDetail In rObjMasterBankTokenEntityGroup.EntityDetail_List
          InsertMasterBankTokenEntityGroupDetail(sqlCmd, rObjMasterBankTokenEntityGroup, objMasterBankTokenDetail, rObjMessage)
        Next
      End If

      trnSQL.Commit()

    Catch ex As SqlException
      trnSQL.Rollback()
      If (ex.Number = 2627 Or ex.Number = 2601) Then
        rObjMessage.MsgCode = "DuplicationRecordMasterBankTokenEntityGroup"
        rObjMessage.MsgType = "W"
      Else
        rObjMessage.MsgCode = "InsertingUpdatingMasterBankTokenEntityGroup"
        rObjMessage.MsgType = "E"
      End If
      rObjMessage.MsgBody = ex.Message
      Throw
    Catch ex As Exception
      trnSQL.Rollback()
      rObjMessage.MsgCode = "InsertingUpdatingMasterBankTokenEntityGroup"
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

  Public Shared Sub InsertMasterBankTokenEntityGroupDetail(ByVal rSqlCmd As SqlCommand, ByVal rObjMasterBankTokenEntityGroup As MasterBankTokenEntityGroup, ByVal rObjMasterBankTokenEntityDetail As MasterBankTokenEntityGroup.EntityDetail, ByRef rObjMessage As MessageObject)

    Dim sqlReaderLocked As SqlDataReader
    Dim strPrefix As String = ""
    Dim lngLastReadyNumber As Long = 0
    Dim strSuffix As String = ""
    Dim strFormat As String = ""

    Try

      If String.IsNullOrEmpty(rObjMasterBankTokenEntityDetail.GroupDetail_SysNo) Then
        '------------------------------------------------------------------------------------------------
        '-- generate auto number
        '------------------------------------------------------------------------------------------------
        Dim strSQLNo As String = <string>
         Update SYS_AutoNumberBankTokenGroupDetail 
         Set    LastReadyNumber = LastReadyNumber + 1 
         Where  Company_Code    = @company_code 
         Select * 
         From   SYS_AutoNumberBankTokenGroupDetail 
         Where  Company_Code = @company_code 
          </string>.Value

        rSqlCmd.CommandText = strSQLNo
        rSqlCmd.Parameters.Clear()
        '------------------------------------------------------------------------------------------------

        rSqlCmd.Parameters.AddWithValue("@company_code", SqlDbType.VarChar).Value = rObjMasterBankTokenEntityGroup.Company_Code

        sqlReaderLocked = rSqlCmd.ExecuteReader(CommandBehavior.Default)


        While sqlReaderLocked.Read()
          strPrefix = sqlReaderLocked.GetString(sqlReaderLocked.GetOrdinal("Prefix"))
          lngLastReadyNumber = sqlReaderLocked.GetInt64(sqlReaderLocked.GetOrdinal("LastReadyNumber")) - 1
          strSuffix = sqlReaderLocked.GetString(sqlReaderLocked.GetOrdinal("Suffix"))
          strFormat = sqlReaderLocked.GetString(sqlReaderLocked.GetOrdinal("Format"))
        End While
        sqlReaderLocked.Close()


        rObjMasterBankTokenEntityDetail.GroupDetail_SysNo = MasterBankTokenEntityGroupManager.GetAutoBankTokenGroupDetailNo(strPrefix, lngLastReadyNumber, strSuffix, strFormat)
      End If

      Dim strSQL As String = <string>
          IF NOT EXISTS(SELECT TOP 1 1 FROM Master_BankTokenEntityGroupDetail WHERE Company_Code = @company_code AND EntityGroup_Code = @entitygroup_code AND Bank_Code = @Bank_Code AND Location_Code = @Location_Code AND OrgStruct_Code = @OrgStruct_Code)
					INSERT INTO Master_BankTokenEntityGroupDetail( 
					  Company_Code, 
            GroupDetail_SysNo,
					  EntityGroup_Code, 
					  Bank_Code,  
					  Location_Code,  
					  OrgStruct_Code, 
					  Status, 
					  Sequence, 
					  Created_By, 
					  Creation_Date, 
					  LastUpdated_By, 
					  LastUpdated_Date) 
					VALUES ( 
					  @company_code, 
					  @GroupDetail_SysNo, 
					  @entitygroup_code, 
					  @bank_code, 
					  @location_code, 
					  @orgStruct_code, 
					  @status,  
					  @sequence,  
					  @created_by, 
					  GETDATE(), 
					  @lastupdated_by, 
					  GETDATE())
				</string>.Value

      rSqlCmd.CommandText = strSQL
      rSqlCmd.Parameters.Clear()
      rSqlCmd.Parameters.AddWithValue("@company_code", IIf(rObjMasterBankTokenEntityGroup.Company_Code.Length <= 0, DBNull.Value, rObjMasterBankTokenEntityGroup.Company_Code))
      rSqlCmd.Parameters.AddWithValue("@GroupDetail_SysNo", IIf(rObjMasterBankTokenEntityDetail.GroupDetail_SysNo.Length <= 0, DBNull.Value, rObjMasterBankTokenEntityDetail.GroupDetail_SysNo))
      rSqlCmd.Parameters.AddWithValue("@entitygroup_code", IIf(rObjMasterBankTokenEntityGroup.Code.Length <= 0, DBNull.Value, rObjMasterBankTokenEntityGroup.Code))
      rSqlCmd.Parameters.AddWithValue("@bank_code", IIf(rObjMasterBankTokenEntityDetail.Bank_Code.Length <= 0, DBNull.Value, rObjMasterBankTokenEntityDetail.Bank_Code))
      rSqlCmd.Parameters.AddWithValue("@location_code", IIf(rObjMasterBankTokenEntityDetail.Location_Code.Length <= 0, DBNull.Value, rObjMasterBankTokenEntityDetail.Location_Code))
      rSqlCmd.Parameters.AddWithValue("@orgStruct_code", IIf(rObjMasterBankTokenEntityDetail.OrgStruct_Code.Length <= 0, DBNull.Value, rObjMasterBankTokenEntityDetail.OrgStruct_Code))
      rSqlCmd.Parameters.AddWithValue("@sequence", 999)
      rSqlCmd.Parameters.AddWithValue("@status", IIf(rObjMasterBankTokenEntityDetail.Status_Code.Length <= 0, DBNull.Value, rObjMasterBankTokenEntityDetail.Status_Code))
      rSqlCmd.Parameters.AddWithValue("@created_by", IIf(rObjMasterBankTokenEntityGroup.Created_By.Length <= 0, DBNull.Value, rObjMasterBankTokenEntityGroup.LastUpdated_By))
      rSqlCmd.Parameters.AddWithValue("@lastupdated_by", IIf(rObjMasterBankTokenEntityGroup.LastUpdated_By.Length <= 0, DBNull.Value, rObjMasterBankTokenEntityGroup.LastUpdated_By))
      rSqlCmd.ExecuteNonQuery()

    Catch ex As SqlException
      If (ex.Number = 2627 Or ex.Number = 2601) Then
        rObjMessage.MsgCode = "DuplicationRecordMasterBankTokenGroupDetail"
        rObjMessage.MsgType = "W"
      Else
        rObjMessage.MsgCode = "InsertingUpdatingMasterBankTokenGroupDetail"
        rObjMessage.MsgType = "E"
      End If
      rObjMessage.MsgBody = ex.Message
      Throw
    Catch ex As Exception
      rObjMessage.MsgCode = "InsertingUpdatingMasterBankTokenGroupDetail"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgBody = ex.Message
      Throw
    End Try

  End Sub

  Public Shared Sub DeleteMasterBankTokenEntityGroup(ByVal rObjMasterBankTokenEntityGroup As MasterBankTokenEntityGroup, ByRef rObjMessage As MessageObject)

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
				 Delete From Master_BankTokenEntityGroup
				 Where 
				   Company_Code = @company_code AND 
				   Code = @code 
			]]>.Value()
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rObjMasterBankTokenEntityGroup.Company_Code)
      sqlCmd.Parameters.AddWithValue("@code", rObjMasterBankTokenEntityGroup.Code)
      sqlCmd.ExecuteNonQuery()

      'remove entity/company detail
      DeleteMasterBankTokenEntityGroupDetail(sqlCmd, rObjMasterBankTokenEntityGroup.Company_Code, rObjMasterBankTokenEntityGroup.Code, rObjMessage)

      trnSQL.Commit()

    Catch ex As Exception
      trnSQL.Rollback()
      rObjMessage.MsgCode = "DeletingMasterBankTokenEntityGroup"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgBody = ex.Message
      Throw
    Finally
      trnSQL.Dispose()
      conSQL.Close()
      conSQL.Dispose()
    End Try

  End Sub

  Public Shared Sub DeleteMasterBankTokenEntityGroupDetail(ByVal rSqlCmd As SqlCommand, ByVal rStrCompanyCode As String, ByVal rStrEntityGroupCode As String, ByRef rObjMessage As MessageObject)

    Try
      '------------------------------------------------------------------------------------------------
      Dim strSQL = <![CDATA[
  		 Delete From Master_BankTokenEntityGroupDetail
  		 Where 
  		   Company_Code = @company_code AND 
  		   EntityGroup_Code = @entitygroup_code 
  	]]>.Value()
      '------------------------------------------------------------------------------------------------

      rSqlCmd.CommandText = strSQL
      rSqlCmd.Parameters.Clear()
      rSqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      rSqlCmd.Parameters.AddWithValue("@entitygroup_code", rStrEntityGroupCode)
      rSqlCmd.ExecuteNonQuery()

    Catch ex As Exception
      rObjMessage.MsgCode = "DeletingMasterBankTokenEntityGroupDetail"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgBody = ex.Message
      Throw
    End Try

  End Sub

  Public Shared Function CheckEntityGroupInUsed(ByVal rStrCompanyCode As String, ByVal rStrCode As String, ByRef rObjMessage As MessageObject) As Boolean

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim objResult As Object = Nothing
    Dim strSQL As String = ""

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()

    Try
      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = <string>
				SELECT TOP 1 1 
				FROM Item_BankToken_Head a
				WHERE 
					a.Company_Code = @company_code AND 
					a.EntityGroup_Code = @code
        UNION 
				SELECT TOP 1 1 
				FROM Request_Item_BankToken a
				WHERE 
					a.Company_Code = @company_code AND 
					a.EntityGroup_Code = @code
			</string>.Value
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@code", rStrCode)
      objResult = sqlCmd.ExecuteScalar()

    Catch ex As Exception
      rObjMessage.MsgCode = "CheckingEntityGroupInUsed"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgBody = ex.Message
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return Not IsNothing(objResult)

  End Function

  Public Shared Function CheckGroupDetailInUsed(ByVal rStrCompanyCode As String, ByVal rStrCode As String, ByRef rObjMessage As MessageObject) As Boolean

    Dim conSQL As SqlConnection
    Dim sqlCmd As SqlCommand
    Dim objResult As Object = Nothing
    Dim strSQL As String = ""

    conSQL = New SqlConnection(GeneralManager.GetConnectionString)
    conSQL.Open()

    Try
      sqlCmd = New SqlCommand()
      sqlCmd.Connection = conSQL

      '------------------------------------------------------------------------------------------------
      strSQL = <string>
				SELECT TOP 1 1 
				FROM Item_BankToken_Detail a
              JOIN Item_BankToken_Head b on a.Company_Code = b.Company_Code 
                                        and b.Status = @status_issued
				WHERE 
					a.Company_Code = @company_code AND 
					a.GroupDetail_SysNo = @code 
			</string>.Value
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@code", rStrCode)
      sqlCmd.Parameters.AddWithValue("@status_issued", GeneralManager.GetItemBankTokenStatusIssued)
      objResult = sqlCmd.ExecuteScalar()

    Catch ex As Exception
      rObjMessage.MsgCode = "CheckingEntityGroupInUsed"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgBody = ex.Message
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return Not IsNothing(objResult)

  End Function
#End Region

#Region "Bank Token Access Rights"
  Public Shared Function GetMasterBankTokenAccessRightList(ByVal rStrCompanyCode As String, ByRef rObjMessage As MessageObject) As List(Of MasterBankTokenEntityGroup)

    Dim objMasterBankTokenAccessRight As MasterBankTokenEntityGroup
    Dim lstMasterBankTokenAccessRight As List(Of MasterBankTokenEntityGroup) = New List(Of MasterBankTokenEntityGroup)()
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
				SELECT a.*
				FROM SYS_BankTokenAccessRight AS a 
        WHERE a.Company_Code = @company_code AND 
          a.Culture_Code = @culture_code
				ORDER BY a.Sequence
      </string>.Value
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
      sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetCultureCode)
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objMasterBankTokenAccessRight = LoadMasterBankTokenAccessRight(sqlReader)
        lstMasterBankTokenAccessRight.Add(objMasterBankTokenAccessRight)
      End While

      sqlReader.Close()

    Catch ex As Exception
      rObjMessage.MsgCode = "GettingMasterBankTokenAccessRight"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgBody = ex.Message
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return lstMasterBankTokenAccessRight

  End Function

#End Region

End Class
