Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic 


Public Class RequestLostDB

#Region "Private functions"

  Private Shared Function GetRequestLostSortBy(ByVal rStrSort As String) As String

    Select Case rStrSort
      Case "Company_Code"
        Return "a.Company_Code"
      Case "Company_Code DESC"
        Return "a.Company_Code DESC"
      Case "Lost_SysNo"
        Return "a.Lost_SysNo"
      Case "Lost_SysNo DESC"
        Return "a.Lost_SysNo DESC"
      Case "Request_SysNo"
        Return "a.Request_SysNo"
      Case "Request_SysNo DESC"
        Return "a.Request_SysNo DESC"
      Case "Handover_SysNo"
        Return "a.Handover_SysNo"
      Case "Handover_SysNo DESC"
        Return "a.Handover_SysNo DESC"
      Case "Emp_ID"
        Return "b.Emp_ID"
      Case "Emp_ID DESC"
        Return "b.Emp_ID DESC"
      Case "Emp_Name"
        Return "i.Emp_Name"
      Case "Emp_Name DESC"
        Return "i.Emp_Name DESC"
      Case "Item_Code"
        Return "a.Item_Code"
      Case "Item_Code DESC"
        Return "a.Item_Code DESC"
      Case "Item_Desc"
        Return "g.Description"
      Case "Item_Desc DESC"
        Return "g.Description DESC"
      Case "ItemStatus_Code"
        Return "a.ItemStatus"
      Case "ItemStatus_Code DESC"
        Return "a.ItemStatus DESC"
      Case "ItemStatus_Desc"
        Return "f.Description"
      Case "ItemStatus_Desc DESC"
        Return "f.Description DESC"
      Case "ItemStatus_Date"
        Return "a.ItemStatus_Date"
      Case "ItemStatus_Date DESC"
        Return "a.ItemStatus_Date DESC"
      Case "ItemStatus_Remarks"
        Return "a.ItemStatus_Remarks"
      Case "ItemStatus_Remarks DESC"
        Return "a.ItemStatus_Remarks DESC"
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

  Private Shared Function LoadRequestLost(ByRef rSqlReader As SqlDataReader) As RequestLost

    Dim objRequestLost As RequestLost = New RequestLost()
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("Company_Code")) Then objRequestLost.Company_Code = rSqlReader.GetString(rSqlReader.GetOrdinal("Company_Code"))

    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("Lost_SysNo")) Then objRequestLost.Lost_SysNo = rSqlReader.GetString(rSqlReader.GetOrdinal("Lost_SysNo"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("Request_SysNo")) Then objRequestLost.Request_SysNo = rSqlReader.GetString(rSqlReader.GetOrdinal("Request_SysNo"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("Handover_SysNo")) Then objRequestLost.Handover_SysNo = rSqlReader.GetString(rSqlReader.GetOrdinal("Handover_SysNo"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("Sequence")) Then objRequestLost.Sequence = rSqlReader.GetInt32(rSqlReader.GetOrdinal("Sequence"))

    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("Emp_ID")) Then objRequestLost.Emp_ID = rSqlReader.GetString(rSqlReader.GetOrdinal("Emp_ID"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("Emp_Name")) Then objRequestLost.Emp_Name = rSqlReader.GetString(rSqlReader.GetOrdinal("Emp_Name"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("Item_Code")) Then objRequestLost.Item_Code = rSqlReader.GetString(rSqlReader.GetOrdinal("Item_Code"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("Item_Desc")) Then objRequestLost.Item_Desc = rSqlReader.GetString(rSqlReader.GetOrdinal("Item_Desc"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("Item_Detail")) Then objRequestLost.Item_Detail = rSqlReader.GetString(rSqlReader.GetOrdinal("Item_Detail"))

    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("ItemStatus")) Then objRequestLost.ItemStatus_Code = rSqlReader.GetString(rSqlReader.GetOrdinal("ItemStatus"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("ItemStatus_Desc")) Then objRequestLost.ItemStatus_Desc = rSqlReader.GetString(rSqlReader.GetOrdinal("ItemStatus_Desc"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("Item_SysNo")) Then objRequestLost.Item_SysNo = rSqlReader.GetString(rSqlReader.GetOrdinal("Item_SysNo"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("ItemStatus_Date")) Then objRequestLost.ItemStatus_Date = rSqlReader.GetDateTime(rSqlReader.GetOrdinal("ItemStatus_Date")).ToString(GeneralManager.GetDateTimeEntryFormatConfig())
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("ItemStatus_Remarks")) Then objRequestLost.ItemStatus_Remarks = rSqlReader.GetString(rSqlReader.GetOrdinal("ItemStatus_Remarks"))
 
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("Status")) Then objRequestLost.Status = rSqlReader.GetString(rSqlReader.GetOrdinal("Status"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("Status_Desc")) Then objRequestLost.Status_Desc = rSqlReader.GetString(rSqlReader.GetOrdinal("Status_Desc"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("Created_By")) Then objRequestLost.Created_By = rSqlReader.GetString(rSqlReader.GetOrdinal("Created_By"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("Created_By_Name")) Then objRequestLost.Created_By_Name = rSqlReader.GetString(rSqlReader.GetOrdinal("Created_By_Name"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("Creation_Date")) Then objRequestLost.Creation_Date = rSqlReader.GetDateTime(rSqlReader.GetOrdinal("Creation_Date")).ToString(GeneralManager.GetDateTimeFullFormatConfig())
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("LastUpdated_By")) Then objRequestLost.LastUpdated_By = rSqlReader.GetString(rSqlReader.GetOrdinal("LastUpdated_By"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("LastUpdated_By_Name")) Then objRequestLost.LastUpdated_By_Name = rSqlReader.GetString(rSqlReader.GetOrdinal("LastUpdated_By_Name"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("LastUpdated_Date")) Then objRequestLost.LastUpdated_Date = rSqlReader.GetDateTime(rSqlReader.GetOrdinal("LastUpdated_Date")).ToString(GeneralManager.GetDateTimeFullFormatConfig())
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("Replacement_Required")) Then objRequestLost.Replacement_Required = rSqlReader.GetString(rSqlReader.GetOrdinal("Replacement_Required"))
    If Not rSqlReader.IsDBNull(rSqlReader.GetOrdinal("Replacement_Required_Desc")) Then objRequestLost.Replacement_Required_Desc = rSqlReader.GetString(rSqlReader.GetOrdinal("Replacement_Required_Desc"))

    Return objRequestLost

  End Function

  Private Shared Function GetSQLWhere(ByVal rStrCompanyCode As String, ByRef rSqlCmd As SqlCommand, ByVal rLstFilter As Dictionary(Of String, String)) As String
    Dim strSql As String = ""
    Dim strCurrentUserID As String = GeneralManager.GetCurrentUserID

    Dim isAdmin As Boolean = False
    Dim isLimitedAdmin As Boolean = False

    If UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupADMIN, New MessageObject) IsNot Nothing Then isAdmin = True
    If UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupLimitedAdmin, New MessageObject) IsNot Nothing Then isLimitedAdmin = True

    strSql = strSql & vbNewLine & " WHERE a.Company_Code = @company_code "
    rSqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rStrCompanyCode
    rSqlCmd.Parameters.Add("@culture_code", SqlDbType.VarChar).Value = GeneralManager.GetUserCulture

    Dim lstFilter As Dictionary(Of String, String) = New Dictionary(Of String, String)(StringComparer.CurrentCultureIgnoreCase)
    For Each strKey As String In rLstFilter.Keys
      If Not String.IsNullOrEmpty(rLstFilter(strKey)) Then lstFilter(strKey) = rLstFilter(strKey)
    Next


    If lstFilter.ContainsKey("ItemProvider_Code") Then
      strSql = strSql & vbNewLine & " AND h.ItemProvider_Code IN (SELECT ItemProvider_Code FROM User_ItemProvider WHERE User_ID = @current_user_id)"
      rSqlCmd.Parameters.Add("@current_user_id", SqlDbType.VarChar).Value = strCurrentUserID
    End If

    If lstFilter.ContainsKey("Emp_id") Then
      strSql = strSql & vbNewLine & " AND b.Emp_id LIKE '%' + @Emp_id + '%' "
      rSqlCmd.Parameters.Add("@Emp_id", SqlDbType.VarChar).Value = lstFilter("Emp_id")
    End If

    If lstFilter.ContainsKey("Emp_Name") Then
      strSql = strSql & vbNewLine & " AND i.Emp_Name LIKE '%' + @Emp_Name + '%' "
      rSqlCmd.Parameters.Add("@Emp_Name", SqlDbType.VarChar).Value = lstFilter("Emp_Name")
    End If

    ''''
    If Not isAdmin And Not isLimitedAdmin Then
      If lstFilter.ContainsKey("Reporting_To") And lstFilter.ContainsKey("HOD_ID") And lstFilter.ContainsKey("Created_By") Then
        strSql = strSql & vbNewLine & " AND (i.Reporting_To = @Reporting_To OR   i.HOD_ID = @HOD_ID OR   a.Created_By = @Created_By)  "
        rSqlCmd.Parameters.Add("@Reporting_To", SqlDbType.VarChar).Value = lstFilter("Reporting_To")
        rSqlCmd.Parameters.Add("@HOD_ID", SqlDbType.VarChar).Value = lstFilter("HOD_ID")
        rSqlCmd.Parameters.Add("@Created_By", SqlDbType.VarChar).Value = lstFilter("Created_By")
      End If
    End If
    ''''

    If lstFilter.ContainsKey("Lost_SysNo") Then
      strSql = strSql & vbNewLine & " AND a.Lost_SysNo = @lost_sysno "
      rSqlCmd.Parameters.Add("@lost_sysno", SqlDbType.VarChar).Value = lstFilter("Lost_SysNo")
    End If

    If lstFilter.ContainsKey("Request_SysNo") Then
      strSql = strSql & vbNewLine & " AND a.Request_SysNo = @request_sysno "
      rSqlCmd.Parameters.Add("@request_sysno", SqlDbType.VarChar).Value = lstFilter("Request_SysNo")
    End If

    If lstFilter.ContainsKey("Handover_SysNo") Then
      strSql = strSql & vbNewLine & " AND a.Handover_SysNo = @Handover_SysNo "
      rSqlCmd.Parameters.Add("@Handover_SysNo", SqlDbType.VarChar).Value = lstFilter("Handover_SysNo")
    End If

    If lstFilter.ContainsKey("Item_Code") Then
      strSql = strSql & vbNewLine & " AND a.Item_Code = @Item_Code"
      rSqlCmd.Parameters.Add("@Item_Code", SqlDbType.VarChar).Value = lstFilter("Item_Code")
    End If

    If lstFilter.ContainsKey("Item_Desc") Then
      strSql = strSql & vbNewLine & " AND g.Description LIKE '%' + @Item_Desc + '%' "
      rSqlCmd.Parameters.Add("@Item_Desc", SqlDbType.VarChar).Value = lstFilter("Item_Desc")
    End If

    If lstFilter.ContainsKey("ItemStatus") Then
      strSql = strSql & vbNewLine & " AND a.ItemStatus = @ItemStatus"
      rSqlCmd.Parameters.Add("@ItemStatus", SqlDbType.VarChar).Value = lstFilter("ItemStatus")
    End If

    If lstFilter.ContainsKey("Status") Then
      strSql = strSql & vbNewLine & " AND a.Status = @Status"
      rSqlCmd.Parameters.Add("@Status", SqlDbType.VarChar).Value = lstFilter("Status")
    End If

    '<put more filter here>
    '...
    '...        

    Return strSql

  End Function
#End Region
    
#Region "Public functions"

  Public Shared Function GetRequestLostList(ByVal rStrCompanyCode As String, ByVal rLstFilter As Dictionary(Of String, String), ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of RequestLost)

    Dim objRequestLost As RequestLost
    Dim lstRequestLost As List(Of RequestLost) = New List(Of RequestLost)()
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
                          ISNULL(f.Description, '') AS ItemStatus_Desc,
                          ISNULL(g.Description, '') AS Item_Desc,
                          i.Emp_ID,
                          i.Emp_Name,
                          ISNULL(j.Description,'') as Replacement_Required_Desc 
	                FROM  Request_Lost_Head AS a 
		                  LEFT JOIN Request_Item_Head b ON a.Company_Code = b.Company_Code AND a.Request_SysNo = b.Request_SysNo	
                      LEFT JOIN User_Head c ON a.Company_Code = c.Company_Code AND a.Created_By = c.User_ID 
                      LEFT JOIN User_Head d ON a.Company_Code = d.Company_Code AND a.LastUpdated_By = d.User_ID 
                      LEFT JOIN SYS_RequestLostHeadStatus  e ON a.Company_Code = e.Company_Code 
													            AND a.Status = e.Code 
													            AND e.Culture_Code = @culture_code 
                      LEFT JOIN SYS_RequestLostHeadItemStatus f ON a.Company_Code = f.Company_Code 
													            AND a.ItemStatus = f.Code  
													            AND f.Culture_Code = @culture_code 
                      LEFT JOIN Item_Head g ON a.Company_Code = g.Company_Code 
                                      AND a.Item_Code = g.Code 
                      LEFT JOIN Master_ItemCategory h ON a.Company_Code = h.Company_Code 
                                      AND g.ItemCategory_Code = h.Code 
                      LEFT JOIN Employee_Head i ON a.Company_Code = g.Company_Code 
                                      AND b.Emp_ID  = i.Emp_ID
                      LEFT JOIN SYS_YesNo j ON a.Company_Code = j.Company_Code 
                                      AND a.Replacement_Required  = j.Code 
                                      AND j.Culture_Code = @culture_code  
               </string>.Value
      '------------------------------------------------------------------------------------------------

      strSQL = strSQL & GetSQLWhere(rStrCompanyCode, sqlCmd, rLstFilter)

      If Not String.IsNullOrEmpty(rStrSort) Then strSQL = strSQL & " ORDER BY " & rStrSort

      sqlCmd.CommandText = strSQL
      sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

      While sqlReader.Read()
        objRequestLost = LoadRequestLost(sqlReader)
        lstRequestLost.Add(objRequestLost)
      End While

      sqlReader.Close()

    Catch ex As Exception
      rObjMessage.MsgCode = "GettingRequestLostList"
      rObjMessage.MsgType = "E"
      rObjMessage.MsgBody = ex.Message
      Throw
    Finally
      conSQL.Close()
      conSQL.Dispose()
    End Try

    Return lstRequestLost

  End Function

  Public Shared Sub InsertUpdateRequestLost(ByVal rObjRequestLost As RequestLost, ByRef rObjMessage As MessageObject)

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

      If (rObjRequestLost.Action = "INSERT") Then
        '------------------------------------------------------------------------------------------------
        '-- generate auto number
        '------------------------------------------------------------------------------------------------
        Dim strSQLNo As String = <string>
         Update SYS_AutoNumberRequestLostHead
         Set    LastReadyNumber = LastReadyNumber + 1 
         Where  Company_Code    = @company_code 
         Select * 
         From   SYS_AutoNumberRequestLostHead
         Where  Company_Code = @company_code 
          </string>.Value

        sqlCmdLocked.CommandText = strSQLNo
        sqlCmdLocked.Parameters.Clear()
        '------------------------------------------------------------------------------------------------

        sqlCmdLocked.Parameters.AddWithValue("@company_code", SqlDbType.VarChar).Value = rObjRequestLost.Company_Code

        sqlReaderLocked = sqlCmdLocked.ExecuteReader(CommandBehavior.Default)


        While sqlReaderLocked.Read()
          strPrefix = sqlReaderLocked.GetString(sqlReaderLocked.GetOrdinal("Prefix"))
          lngLastReadyNumber = sqlReaderLocked.GetInt64(sqlReaderLocked.GetOrdinal("LastReadyNumber")) - 1
          strSuffix = sqlReaderLocked.GetString(sqlReaderLocked.GetOrdinal("Suffix"))
          strFormat = sqlReaderLocked.GetString(sqlReaderLocked.GetOrdinal("Format"))
        End While
        sqlReaderLocked.Close()
        trnSQLLocked.Commit()


        rObjRequestLost.Lost_SysNo = RequestLostManager.GetAutoSysNo(strPrefix, lngLastReadyNumber, strSuffix, strFormat)

        strSQL = <string>
          IF NOT EXISTS( 
           SELECT * FROM  Request_Lost_Head 
           WHERE   [Request_SysNo] = @request_sysno
           AND [Handover_SysNo] = @handover_sysno
           AND [Sequence] = @sequence
           AND [Item_Code] = @item_code
           AND [Item_Detail] = @item_detail
           AND [ItemStatus] = @item_status
           AND [ItemStatus_Date] = @item_status_date
           AND [Item_SysNo] = @item_sysno
           AND [ItemStatus_Remarks] = @item_status_remarks
           AND [Status]  = @status )
           BEGIN           
					    INSERT INTO Request_Lost_Head( 
					       [Company_Code]
               ,[Lost_SysNo]
               ,[Request_SysNo]
               ,[Handover_SysNo]
               ,[Sequence]
               ,[Item_Code]
               ,[Item_Detail]
               ,[ItemStatus]
               ,[ItemStatus_Date]
               ,[Item_SysNo]
               ,[ItemStatus_Remarks]
               ,[Status]
               ,[Created_By]
               ,[Creation_Date]
               ,[LastUpdated_By]
               ,[LastUpdated_Date] 
               ,[Replacement_Required])
					    VALUES ( 
					      @company_code, 
					      @lost_sysno, 
					      @request_sysno, 
					      @handover_sysno, 
					      @sequence, 
					      @item_code,  
					      @item_detail, 
					      @item_status, 
					      @item_status_date, 
					      @item_sysno, 
					      @item_status_remarks,
					      @status, 
					      @created_by, 
					      GETDATE(), 
					      @lastupdated_by, 
					      GETDATE(),
                @replacement_required)
            END
				</string>.Value
      Else
        strSQL = <string>
					UPDATE Request_Lost_Head SET  
					  Status = @status, 
					  LastUpdated_By = @lastupdated_by, 
					  LastUpdated_Date = GETDATE() 
					WHERE 
					   Company_Code = @company_code AND 
					   lost_sysno = @lost_sysno
				</string>.Value
      End If

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", IIf(rObjRequestLost.Company_Code.Length <= 0, DBNull.Value, rObjRequestLost.Company_Code))
      sqlCmd.Parameters.AddWithValue("@lost_sysno", IIf(rObjRequestLost.Lost_SysNo.Length <= 0, DBNull.Value, rObjRequestLost.Lost_SysNo))
      sqlCmd.Parameters.AddWithValue("@request_sysno", IIf(rObjRequestLost.Request_SysNo.Length <= 0, DBNull.Value, rObjRequestLost.Request_SysNo))
      sqlCmd.Parameters.AddWithValue("@handover_sysno", IIf(rObjRequestLost.Handover_SysNo.Length <= 0, DBNull.Value, rObjRequestLost.Handover_SysNo))
      sqlCmd.Parameters.AddWithValue("@sequence", IIf(rObjRequestLost.Sequence.Length <= 0, 0, rObjRequestLost.Sequence))
      sqlCmd.Parameters.AddWithValue("@item_code", IIf(rObjRequestLost.Item_Code.Length <= 0, DBNull.Value, rObjRequestLost.Item_Code))
      sqlCmd.Parameters.AddWithValue("@item_detail", IIf(rObjRequestLost.Item_Detail.Length <= 0, DBNull.Value, rObjRequestLost.Item_Detail))
      sqlCmd.Parameters.AddWithValue("@item_sysno", IIf(rObjRequestLost.Item_SysNo.Length <= 0, DBNull.Value, rObjRequestLost.Item_SysNo))
      sqlCmd.Parameters.AddWithValue("@item_status", IIf(rObjRequestLost.ItemStatus_Code.Length <= 0, DBNull.Value, rObjRequestLost.ItemStatus_Code))
      sqlCmd.Parameters.AddWithValue("@item_status_date", IIf(rObjRequestLost.ItemStatus_Date.Length <= 0, DBNull.Value, rObjRequestLost.ItemStatus_Date))
      sqlCmd.Parameters.AddWithValue("@item_status_remarks", IIf(rObjRequestLost.ItemStatus_Remarks.Length <= 0, DBNull.Value, rObjRequestLost.ItemStatus_Remarks))
      sqlCmd.Parameters.AddWithValue("@status", IIf(rObjRequestLost.Status.Length <= 0, DBNull.Value, rObjRequestLost.Status))
      sqlCmd.Parameters.AddWithValue("@created_by", IIf(rObjRequestLost.Created_By.Length <= 0, DBNull.Value, rObjRequestLost.Created_By))
      sqlCmd.Parameters.AddWithValue("@lastupdated_by", IIf(rObjRequestLost.LastUpdated_By.Length <= 0, DBNull.Value, rObjRequestLost.LastUpdated_By))
      sqlCmd.Parameters.AddWithValue("@replacement_required", IIf(rObjRequestLost.Replacement_Required.Length <= 0, DBNull.Value, rObjRequestLost.Replacement_Required))
      sqlCmd.ExecuteNonQuery()
      trnSQL.Commit()

    Catch ex As SqlException
      trnSQL.Rollback()
      If (ex.Number = 2627 Or ex.Number = 2601) Then
        rObjMessage.MsgCode = "DuplicationRecordRequestLost"
        rObjMessage.MsgType = "W"
      Else
        rObjMessage.MsgCode = "InsertingUpdatingRequestLost"
        rObjMessage.MsgType = "E"
      End If
      rObjMessage.MsgBody = ex.Message
      Throw
    Catch ex As Exception
      trnSQL.Rollback()
      rObjMessage.MsgCode = "InsertingUpdatingRequestLost"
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

  Public Shared Sub DeleteRequestLost(ByVal rObjRequestLost As RequestLost, ByRef rObjMessage As MessageObject)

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
				   Lost_SysNo = @Lost_SysNo 
			]]>.Value()
      '------------------------------------------------------------------------------------------------

      sqlCmd.CommandText = strSQL
      sqlCmd.Parameters.Clear()
      sqlCmd.Parameters.AddWithValue("@company_code", rObjRequestLost.Company_Code)
      sqlCmd.Parameters.AddWithValue("@Lost_SysNo", rObjRequestLost.Lost_SysNo)
      sqlCmd.ExecuteNonQuery()


      trnSQL.Commit()

    Catch ex As Exception
      trnSQL.Rollback()
      rObjMessage.MsgCode = "DeletingRequestLost"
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
End Class
