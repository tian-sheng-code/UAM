Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic

Public Class ItemMobilePhoneDB

#Region "Private Functions"

    Private Shared Function GetItemMobilePhoneTableSortBy(ByVal rStrSort As String) As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section sets sorting setting.                                             ---
        '-----------------------------------------------------------------------------------------

        Select Case rStrSort
            Case "Item_Code"
                Return "a.Item_Code"
            Case "Item_Code DESC"
                Return "a.Item_Code DESC"
            Case "Brand_Desc"
                Return "b.Description"
            Case "Brand_Desc DESC"
                Return "b.Description DESC"
            Case "Model"
                Return "a.Model"
            Case "Model DESC"
                Return "a.Model DESC"
            Case "OwnedCompany_Desc"
                Return "g.Short_Name"
            Case "OwnedCompany_Desc DESC"
                Return "g.Short_Name DESC"
            Case "ItemMobileProvider_Desc"
                Return "c.Description"
            Case "ItemMobileProvider_Desc DESC"
                Return "c.Description DESC"
            Case "IMEI_Number"
                Return "a.IMEI_Number"
            Case "IMEI_Number DESC"
                Return "a.IMEI_Number DESC"
            Case "Serial_Number"
                Return "a.Serial_Number"
            Case "Serial_Number DESC"
                Return "a.Serial_Number DESC"
            Case "PIN_Number"
                Return "a.PIN_Number"
            Case "PIN_Number DESC"
                Return "a.PIN_Number DESC"
            Case "Status_Desc"
                Return "d.Description"
            Case "Status_Desc DESC"
                Return "d.Description DESC"
            Case Else
                Return "a.Item_Code"
        End Select

    End Function

#End Region

#Region "Public Functions (Item)"


    Public Shared Function GetItemMobilePhone(ByVal rStrCompanyCode As String,
                                          ByVal rStrCode As String,
                                          ByRef rObjMessage As MessageObject) As ItemMobilePhone

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a master record.                                           ---
        '-----------------------------------------------------------------------------------------

        Dim objItemMobilePhone As ItemMobilePhone = Nothing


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
            strSQL = strSQL & "       isnull(b.Description,'') as Brand_Desc, "
            strSQL = strSQL & "       isnull(c.Description,'') as ItemMobileProvider_Desc, "
            strSQL = strSQL & "       isnull(d.Description,'') as Status_Desc, "
            strSQL = strSQL & "       isnull(e.User_Name,'') as Created_By_Name, "
            strSQL = strSQL & "       isnull(f.User_Name,'') as LastUpdated_By_Name, "
            strSQL = strSQL & "       isnull(g.Short_Name,'') as OwnedCompany_Desc, "
            strSQL = strSQL & "       isnull(h.Description,'') as DisposalSource_Desc "
            strSQL = strSQL & "From   Item_MobilePhone_Head as a "
            strSQL = strSQL & "Left  Join Master_ItemMobilePhone as b on a.Brand_Code = b.Code and a.Company_Code = b.Company_Code "
            strSQL = strSQL & "Left  Join Master_ItemMobileProvider as c on a.ItemMobileProvider_Code = c.Code and a.Company_Code = c.Company_Code "
            strSQL = strSQL & "Left  Join SYS_ItemMobilePhoneHeadStatus as d on a.Status = d.Code and a.Company_Code = d.Company_Code and d.Culture_Code = @culture_code "
            strSQL = strSQL & "Left  Join User_Head as e on a.Created_By = e.User_ID and a.Company_Code = e.Company_Code "
            strSQL = strSQL & "Left  Join User_Head as f on a.LastUpdated_By = f.User_ID and a.Company_Code = f.Company_Code "
            strSQL = strSQL & "Left  Join OrgStruct_Head as g on a.OwnedCompany_Code = g.OrgStruct_Code and a.Company_Code = g.Company_Code "
            strSQL = strSQL & "Left  Join SYS_DisposalSource as h on a.DisposalSource_Code = h.code and a.Company_Code = h.Company_Code  and h.Culture_Code = @culture_code  "
            strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
            strSQL = strSQL & "       (a.Item_Code = @code) "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@code", rStrCode)
            sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            objItemMobilePhone = New ItemMobilePhone()
            While sqlReader.Read()

                objItemMobilePhone.MobilePhone_SysNo = sqlReader.GetString(sqlReader.GetOrdinal("MobilePhone_SysNo"))
                objItemMobilePhone.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objItemMobilePhone.Item_Code = sqlReader.GetString(sqlReader.GetOrdinal("Item_Code"))
                objItemMobilePhone.Brand_Code = sqlReader.GetString(sqlReader.GetOrdinal("Brand_Code"))
                objItemMobilePhone.Brand_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Brand_Desc"))
                objItemMobilePhone.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
                objItemMobilePhone.Created_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("Created_By_Name"))
                objItemMobilePhone.Creation_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date"))
                objItemMobilePhone.IMEI_Number = sqlReader.GetString(sqlReader.GetOrdinal("IMEI_Number"))
                objItemMobilePhone.ItemMobileProvider_Code = sqlReader.GetString(sqlReader.GetOrdinal("ItemMobileProvider_Code"))
                objItemMobilePhone.ItemMobileProvider_Desc = sqlReader.GetString(sqlReader.GetOrdinal("ItemMobileProvider_Desc"))
                objItemMobilePhone.LastUpdated_By = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
                objItemMobilePhone.LastUpdated_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By_Name"))
                objItemMobilePhone.LastUpdated_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("LastUpdated_Date"))
                objItemMobilePhone.Model = sqlReader.GetString(sqlReader.GetOrdinal("Model"))
                objItemMobilePhone.OwnedCompany_Code = sqlReader.GetString(sqlReader.GetOrdinal("OwnedCompany_Code"))
                objItemMobilePhone.OwnedCompany_Desc = sqlReader.GetString(sqlReader.GetOrdinal("OwnedCompany_Desc"))
                objItemMobilePhone.PIN_Number = sqlReader.GetString(sqlReader.GetOrdinal("PIN_Number"))
                objItemMobilePhone.Remark = sqlReader.GetString(sqlReader.GetOrdinal("Remark"))
                objItemMobilePhone.Serial_Number = sqlReader.GetString(sqlReader.GetOrdinal("Serial_Number"))
                objItemMobilePhone.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
                objItemMobilePhone.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Status_Desc"))

                objItemMobilePhone.Disposal_Source_Code = sqlReader.GetValue(sqlReader.GetOrdinal("DisposalSource_Code")).ToString
                objItemMobilePhone.Disposal_Source_Desc = sqlReader.GetValue(sqlReader.GetOrdinal("DisposalSource_Desc")).ToString
                objItemMobilePhone.Disposal_Date = sqlReader.GetValue(sqlReader.GetOrdinal("DisposalDate")).ToString
                objItemMobilePhone.Disposal_Remark = sqlReader.GetValue(sqlReader.GetOrdinal("DisposalRemark")).ToString
                objItemMobilePhone.defaultLocation = sqlReader.GetValue(sqlReader.GetOrdinal("defaultLocation")).ToString
                objItemMobilePhone.Location = sqlReader.GetValue(sqlReader.GetOrdinal("Location")).ToString


                objItemMobilePhone.Section_ID = ItemMobilePhoneManager.GetItemMobilePhoneObjectProperty().Section_ID

            End While
            sqlReader.Close()


        Catch ex As SqlException
            rObjMessage.MsgCode = "GetItemMobilePhone"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return objItemMobilePhone

    End Function

    Public Shared Function GetItemMobilePhoneList(ByVal rStrCompanyCode As String, ByVal rStrItemCode As String, ByVal rStrModel As String,
                                                  ByVal rStrBrandCode As String, ByVal rStrProviderCode As String,
                                                  ByVal rStrIMEINo As String, ByVal rStrStatus As String, ByVal rStrCompany As String,
                                                  ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of ItemMobilePhone)


        '-----------------------------------------------------------------------------------------
        '---  1. This section binds master records. For Item Mobile Phone Browse screen.                                           ---
        '-----------------------------------------------------------------------------------------

        Dim objItemMobilePhone As ItemMobilePhone
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim lstItem As List(Of ItemMobilePhone) = New List(Of ItemMobilePhone)
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select a.*, "
            strSQL = strSQL & "       isnull(b.Description,'') as Brand_Desc, "
            strSQL = strSQL & "       isnull(c.Description,'') as ItemMobileProvider_Desc, "
            strSQL = strSQL & "       isnull(d.Description,'') as Status_Desc, "
            strSQL = strSQL & "       isnull(e.User_Name,'') as Created_By_Name, "
            strSQL = strSQL & "       isnull(f.User_Name,'') as LastUpdated_By_Name, "
            strSQL = strSQL & "       isnull(g.Short_Name,'') as OwnedCompany_Desc "
            strSQL = strSQL & "From   Item_MobilePhone_Head as a "
            strSQL = strSQL & "Left  Join Master_ItemMobilePhone as b on a.Brand_Code = b.Code and a.Company_Code = b.Company_Code "
            strSQL = strSQL & "Left  Join Master_ItemMobileProvider as c on a.ItemMobileProvider_Code = c.Code and a.Company_Code = c.Company_Code "
            strSQL = strSQL & "Left  Join SYS_ItemMobilePhoneHeadStatus as d on a.Status = d.Code and a.Company_Code = d.Company_Code and d.Culture_Code = @culture_code "
            strSQL = strSQL & "Left  Join User_Head as e on a.Created_By = e.User_ID and a.Company_Code = e.Company_Code "
            strSQL = strSQL & "Left  Join User_Head as f on a.LastUpdated_By = f.User_ID and a.Company_Code = f.Company_Code "
            strSQL = strSQL & "Left  Join OrgStruct_Head as g on a.OwnedCompany_Code = g.OrgStruct_Code and a.Company_Code = g.Company_Code "
            strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
            strSQL = strSQL & "       (a.Item_Code like @code or @code is null)  and "
            strSQL = strSQL & "       (a.Brand_Code like @mBrandCode or @mBrandCode is null)  and "
            strSQL = strSQL & "       (a.ItemMobileProvider_Code like @mProviderCode or @mProviderCode is null)  and "
            strSQL = strSQL & "       (a.Model like @model or @model is null)  and "
            strSQL = strSQL & "       (a.Status = @status or @status is null)  and "
            strSQL = strSQL & "       (a.IMEI_Number like @imei or @imei is null)  and "
            strSQL = strSQL & "       (g.OrgStruct_Code = @ownedCompany or @ownedCompany is null) "

            strSQL = strSQL & "Order  By " & ItemMobilePhoneDB.GetItemMobilePhoneTableSortBy(rStrSort) & " "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = IIf(rStrCompanyCode Is Nothing, DBNull.Value, rStrCompanyCode)
            sqlCmd.Parameters.Add("@code", SqlDbType.VarChar).Value = IIf(rStrItemCode Is Nothing, DBNull.Value, rStrItemCode)
            sqlCmd.Parameters.Add("@mBrandCode", SqlDbType.VarChar).Value = IIf(rStrBrandCode Is Nothing, DBNull.Value, rStrBrandCode)
            sqlCmd.Parameters.Add("@mProviderCode", SqlDbType.VarChar).Value = IIf(rStrProviderCode Is Nothing, DBNull.Value, rStrProviderCode)
            sqlCmd.Parameters.Add("@model", SqlDbType.VarChar).Value = IIf(rStrModel Is Nothing, DBNull.Value, "%" & Trim(rStrModel) & "%")
            sqlCmd.Parameters.Add("@imei", SqlDbType.NVarChar).Value = IIf(rStrIMEINo Is Nothing, DBNull.Value, "%" & Trim(rStrIMEINo) & "%")
            sqlCmd.Parameters.Add("@ownedCompany", SqlDbType.VarChar).Value = IIf(rStrCompany Is Nothing, DBNull.Value, rStrCompany)
            sqlCmd.Parameters.Add("@status", SqlDbType.VarChar).Value = IIf(rStrStatus Is Nothing, DBNull.Value, rStrStatus)
            sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)

            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()

                objItemMobilePhone = New ItemMobilePhone()

                objItemMobilePhone.MobilePhone_SysNo = sqlReader.GetString(sqlReader.GetOrdinal("MobilePhone_SysNo"))
                objItemMobilePhone.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objItemMobilePhone.Item_Code = sqlReader.GetString(sqlReader.GetOrdinal("Item_Code"))
                objItemMobilePhone.Brand_Code = sqlReader.GetString(sqlReader.GetOrdinal("Brand_Code"))
                objItemMobilePhone.Brand_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Brand_Desc"))
                objItemMobilePhone.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
                objItemMobilePhone.Created_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("Created_By_Name"))
                objItemMobilePhone.Creation_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date"))
                objItemMobilePhone.IMEI_Number = sqlReader.GetString(sqlReader.GetOrdinal("IMEI_Number"))
                objItemMobilePhone.ItemMobileProvider_Code = sqlReader.GetString(sqlReader.GetOrdinal("ItemMobileProvider_Code"))
                objItemMobilePhone.ItemMobileProvider_Desc = sqlReader.GetString(sqlReader.GetOrdinal("ItemMobileProvider_Desc"))
                objItemMobilePhone.LastUpdated_By = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
                objItemMobilePhone.LastUpdated_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By_Name"))
                objItemMobilePhone.LastUpdated_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("LastUpdated_Date"))
                objItemMobilePhone.Model = sqlReader.GetString(sqlReader.GetOrdinal("Model"))
                objItemMobilePhone.OwnedCompany_Code = sqlReader.GetString(sqlReader.GetOrdinal("OwnedCompany_Code"))
                objItemMobilePhone.OwnedCompany_Desc = sqlReader.GetString(sqlReader.GetOrdinal("OwnedCompany_Desc"))
                objItemMobilePhone.PIN_Number = sqlReader.GetString(sqlReader.GetOrdinal("PIN_Number"))
                objItemMobilePhone.Remark = sqlReader.GetString(sqlReader.GetOrdinal("Remark"))
                objItemMobilePhone.Serial_Number = sqlReader.GetString(sqlReader.GetOrdinal("Serial_Number"))
                objItemMobilePhone.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
                objItemMobilePhone.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Status_Desc"))
                objItemMobilePhone.defaultLocation = sqlReader.GetValue(sqlReader.GetOrdinal("defaultLocation")).ToString
                objItemMobilePhone.Location = sqlReader.GetValue(sqlReader.GetOrdinal("Location")).ToString


                objItemMobilePhone.Section_ID = ItemMobilePhoneManager.GetItemMobilePhoneObjectProperty().Section_ID

                lstItem.Add(objItemMobilePhone)

            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GetItemMobilePhoneList"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return lstItem

    End Function


    Public Shared Function GetItemMobilePhoneList_Report(ByVal rStrCompanyCode As String, ByVal rStrItemCode As String, ByVal rStrModel As String,
                                                  ByVal rStrBrandCode As String, ByVal rStrProviderCode As String,
                                                  ByVal rStrIMEINo As String, ByVal rStrStatus As String, ByVal rStrCompany As String,
                                                  ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As DataSet


        '-----------------------------------------------------------------------------------------
        '---  1. This section binds master records. For Item Mobile Phone Browse screen.                                           ---
        '-----------------------------------------------------------------------------------------


        Dim sqlAdapter As SqlDataAdapter
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim dtsThis As New DataSet
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = <string>
                         
            select 
			ff.Item_Code as [Code], 
                   ff.[Brand], 
				   ff.Model,
				   ff.[Company], 
                   ff.[Provider], 
				   ff.IMEI_Number,
				   ff.Serial_Number,
				   ff.PIN_Number,
				   ff.Location as [ITStoreLocation],			   
				   ff.[ItemStatus], 
				   ff.[ItemStatus_Date], 
                   ff.Remark,
                   ff.DisposalRemark,
				   case when ff.[ItemStatus] = 'Issued' then ff.Emp_ID else '' end as [Emp_ID],
				   case when ff.[ItemStatus] = 'Issued' then ff.Emp_Name else '' end as [Emp_Name]
			from ( select a.*, isnull(b.Description,'') as [Brand], 				   
				   isnull(g.Short_Name,'') as [Company], 
                   isnull(c.Description,'') as [Provider], 
				   --case when isnull(h.Status_Date,'') > a.LastUpdated_Date then i.Description else isnull(d.Description,'') end as [ItemStatus], 
				   --case when isnull(h.Status_Date,'') > a.LastUpdated_Date then h.Status_Date else a.LastUpdated_Date end as [ItemStatus_Date], 
				   isnull(d.Description,'') as [ItemStatus], 
				   a.LastUpdated_Date as [ItemStatus_Date], 
				   h.Emp_ID,
				   h.Emp_Name                
            From   Item_MobilePhone_Head as a 
            Left  Join Master_ItemMobilePhone as b on a.Brand_Code = b.Code and a.Company_Code = b.Company_Code 
            Left  Join Master_ItemMobileProvider as c on a.ItemMobileProvider_Code = c.Code and a.Company_Code = c.Company_Code 
            Left  Join SYS_ItemMobilePhoneHeadStatus as d on a.Status = d.Code and a.Company_Code = d.Company_Code and d.Culture_Code = @culture_code
            Left  Join User_Head as e on a.Created_By = e.User_ID and a.Company_Code = e.Company_Code 
            Left  Join User_Head as f on a.LastUpdated_By = f.User_ID and a.Company_Code = f.Company_Code 
            Left  Join OrgStruct_Head as g on a.OwnedCompany_Code = g.OrgStruct_Code and a.Company_Code = g.Company_Code 
			outer apply (select top 1
				case when isnull(HDHI.Status_Date,'') = '' then b.Status_Date else HDHI.Status_Date end as [Status_Date],
				case when isnull(HDHI.HandoverItemDetail_Status,'') = '' then b.HandoverItemDetail_Status else HDHI.HandoverItemDetail_Status end as HandoverItemDetail_Status ,
				d.Emp_ID, d.Emp_Name
                  from Handover_Item_Head h
	                  join Handover_Item_Detail b on h.Company_Code=b.Company_Code and h.Handover_SysNo=b.Handover_SysNo
	                  join Request_Item_Head c on h.Company_Code=c.Company_Code and h.Request_SysNo=c.Request_SysNo
	                  join Employee_Head d on c.Emp_ID = d.Emp_ID
	                  join SYS_HandoverItemDetailStatus e on b.HandoverItemDetail_Status = e.Code and e.Culture_Code = @culture_code 
					  LEFT JOIN Handover_Item_Detail_History HDHI ON HDHI.Handover_SysNo = H.Handover_SysNo  AND HDHI.Sequence = b.Sequence AND HDHI.isDeleted ='N'         
                  where b.Item_SysNo = a.MobilePhone_SysNo
				  order by b.Status_Date desc , h.Handover_RefNo desc, HDHI.Status_Date desc) h
				  left join SYS_HandoverItemDetailStatus i on i.Code = h.HandoverItemDetail_Status and i.Culture_Code = @culture_code
				   Where  (a.Company_Code = @company_code) and 
                   (a.Item_Code like @code or @code is null)  and 
                   (a.Brand_Code like @mBrandCode or @mBrandCode is null)  and 
                   (a.ItemMobileProvider_Code like @mProviderCode or @mProviderCode is null)  and 
                   (a.Model like @model or @model is null)  and 
                   (a.IMEI_Number like @imei or @imei is null)  and 
                   (g.OrgStruct_Code = @ownedCompany or @ownedCompany is null) 
				  ) ff
				  where (ff.ItemStatus = @status or @status is null) 
				  order by Code
			
                     </string>.Value()
            '------------------------------------------------------------------------------------------------


            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = IIf(String.IsNullOrEmpty(rStrCompanyCode), DBNull.Value, rStrCompanyCode)
            sqlCmd.Parameters.Add("@code", SqlDbType.VarChar).Value = IIf(String.IsNullOrEmpty(rStrItemCode), DBNull.Value, rStrItemCode)
            sqlCmd.Parameters.Add("@mBrandCode", SqlDbType.VarChar).Value = IIf(String.IsNullOrEmpty(rStrBrandCode), DBNull.Value, rStrBrandCode)
            sqlCmd.Parameters.Add("@mProviderCode", SqlDbType.VarChar).Value = IIf(String.IsNullOrEmpty(rStrProviderCode), DBNull.Value, rStrProviderCode)
            sqlCmd.Parameters.Add("@model", SqlDbType.VarChar).Value = IIf(String.IsNullOrEmpty(rStrModel), DBNull.Value, "%" & Trim(rStrModel) & "%")
            sqlCmd.Parameters.Add("@imei", SqlDbType.NVarChar).Value = IIf(String.IsNullOrEmpty(rStrIMEINo), DBNull.Value, "%" & Trim(rStrIMEINo) & "%")
            sqlCmd.Parameters.Add("@ownedCompany", SqlDbType.VarChar).Value = IIf(String.IsNullOrEmpty(rStrCompany), DBNull.Value, rStrCompany)
            sqlCmd.Parameters.Add("@status", SqlDbType.VarChar).Value = IIf(string.IsNullOrEmpty(rStrStatus), DBNull.Value, rStrStatus)
            sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)

            sqlAdapter = New SqlDataAdapter(sqlCmd)
            sqlAdapter.Fill(dtsThis)


        Catch ex As SqlException
            rObjMessage.MsgCode = "GetItemMobilePhoneList_Report"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Catch ex2 As Exception
            rObjMessage.MsgCode = "GetItemMobilePhoneList_Report"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgCode = ex2.ToString
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return dtsThis

    End Function

    Public Shared Sub InsertUpdateItemMobilePhone(ByVal rObjItemMobilePhone As ItemMobilePhone, ByRef rObjMessage As MessageObject)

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

            If (rObjItemMobilePhone.Action = "INSERT") Then 'INSERT
                '------------------------------------------------------------------------------------------------
                '-- generate auto number
                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Update SYS_AutoNumberItemMobilePhoneHead "
                strSQL = strSQL & "Set    LastReadyNumber = LastReadyNumber + 1 "
                strSQL = strSQL & "Where  Company_Code    = @company_code "
                strSQL = strSQL & "Select * "
                strSQL = strSQL & "From   SYS_AutoNumberItemMobilePhoneHead "
                strSQL = strSQL & "Where  Company_Code = @company_code "
                '------------------------------------------------------------------------------------------------
                sqlCmdLocked.CommandText = strSQL
                sqlCmdLocked.Parameters.Clear()
                sqlCmdLocked.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rObjItemMobilePhone.Company_Code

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

                rObjItemMobilePhone.MobilePhone_SysNo = ItemMobilePhoneManager.GetAutoMobilePhoneSysNo(strPrefix, lngLastReadyNumber, strSuffix, strFormat)
                '------------------------------------------------------------------------------------------------
                '--- end auto number

                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Insert Into Item_MobilePhone_Head ( "
                strSQL = strSQL & "  Company_Code, "
                strSQL = strSQL & "  MobilePhone_SysNo, "
                strSQL = strSQL & "  Item_Code, "
                strSQL = strSQL & "  Brand_Code, "
                strSQL = strSQL & "  Model, "
                strSQL = strSQL & "  Serial_Number, "
                strSQL = strSQL & "  IMEI_Number, "
                strSQL = strSQL & "  PIN_Number, "
                strSQL = strSQL & "  ItemMobileProvider_Code, "
                strSQL = strSQL & "  OwnedCompany_Code, "
                strSQL = strSQL & "  defaultLocation, "
                strSQL = strSQL & "  Location, "
                strSQL = strSQL & "  Remark, "
                strSQL = strSQL & "  Status, "
                strSQL = strSQL & "  Created_By, "
                strSQL = strSQL & "  Creation_Date, "
                strSQL = strSQL & "  LastUpdated_By, "
                strSQL = strSQL & "  LastUpdated_Date) "
                strSQL = strSQL & "Values ( "

                strSQL = strSQL & "  @company_code, "
                strSQL = strSQL & "  @mobilephone_sysno, "
                strSQL = strSQL & "  @item_code, "
                strSQL = strSQL & "  @brand_code, "
                strSQL = strSQL & "  @model, "
                strSQL = strSQL & "  @serial_number, "
                strSQL = strSQL & "  @imei_number, "
                strSQL = strSQL & "  @pin_number, "
                strSQL = strSQL & "  @itemmobileprovider_code, "
                strSQL = strSQL & "  @ownedcompany_code, "
                strSQL = strSQL & "  @defaultLocation, "
                strSQL = strSQL & "  @Location, "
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
                strSQL = strSQL & "Update Item_MobilePhone_Head "
                strSQL = strSQL & "Set    Brand_Code              = @brand_code, "
                strSQL = strSQL & "       Model                   = @model, "
                strSQL = strSQL & "       Serial_Number           = @serial_number, "
                strSQL = strSQL & "       IMEI_Number             = @imei_number, "
                strSQL = strSQL & "       PIN_Number              = @pin_number, "
                strSQL = strSQL & "       ItemMobileProvider_Code = @itemmobileprovider_code, "
                strSQL = strSQL & "       OwnedCompany_Code       = @ownedcompany_code, "
                strSQL = strSQL & "       defaultLocation                  = @defaultLocation, "
                strSQL = strSQL & "       Location                  = @Location, "
                strSQL = strSQL & "       Remark                  = @remark, "
                strSQL = strSQL & "       Status                  = @status, "
                If rObjItemMobilePhone.Status = GeneralManager.GetItemMobilePhoneStatusDisposed Then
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
            sqlCmd.Parameters.AddWithValue("@company_code", rObjItemMobilePhone.Company_Code)
            sqlCmd.Parameters.AddWithValue("@mobilephone_sysno", rObjItemMobilePhone.MobilePhone_SysNo)
            sqlCmd.Parameters.AddWithValue("@item_code", rObjItemMobilePhone.Item_Code)
            sqlCmd.Parameters.AddWithValue("@brand_code", rObjItemMobilePhone.Brand_Code)
            sqlCmd.Parameters.AddWithValue("@model", rObjItemMobilePhone.Model)
            sqlCmd.Parameters.AddWithValue("@serial_number", rObjItemMobilePhone.Serial_Number)
            sqlCmd.Parameters.AddWithValue("@imei_number", rObjItemMobilePhone.IMEI_Number)
            sqlCmd.Parameters.AddWithValue("@pin_number", rObjItemMobilePhone.PIN_Number)
            sqlCmd.Parameters.AddWithValue("@itemmobileprovider_code", rObjItemMobilePhone.ItemMobileProvider_Code)
            sqlCmd.Parameters.AddWithValue("@ownedcompany_code", rObjItemMobilePhone.OwnedCompany_Code)
            sqlCmd.Parameters.AddWithValue("@Location", rObjItemMobilePhone.Location)
            sqlCmd.Parameters.AddWithValue("@defaultLocation", rObjItemMobilePhone.defaultLocation)
            sqlCmd.Parameters.AddWithValue("@remark", rObjItemMobilePhone.Remark)
            sqlCmd.Parameters.AddWithValue("@status", rObjItemMobilePhone.Status)

            sqlCmd.Parameters.AddWithValue("@DisposalSource_Code", IIf(String.IsNullOrEmpty(rObjItemMobilePhone.Disposal_Source_Code), DBNull.Value, rObjItemMobilePhone.Disposal_Source_Code))
            sqlCmd.Parameters.AddWithValue("@DisposalDate", IIf(String.IsNullOrEmpty(rObjItemMobilePhone.Disposal_Date), DBNull.Value, rObjItemMobilePhone.Disposal_Date))
            sqlCmd.Parameters.AddWithValue("@DisposalRemark", IIf(String.IsNullOrEmpty(rObjItemMobilePhone.Disposal_Remark), DBNull.Value, rObjItemMobilePhone.Disposal_Remark))

            sqlCmd.Parameters.AddWithValue("@created_by", rObjItemMobilePhone.Created_By)
            sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjItemMobilePhone.LastUpdated_By)

            sqlCmd.ExecuteNonQuery()

            trnSQL.Commit()

        Catch ex As SqlException
            trnSQL.Rollback()
            If (ex.Number = 2627 Or ex.Number = 2601) Then
                rObjMessage.MsgCode = "DuplicationRecordItemMobilePhone"
                rObjMessage.MsgType = "W"
            Else
                rObjMessage.MsgCode = "InsertingUpdatingItemMobilePhone"
                rObjMessage.MsgType = "E"
            End If
            rObjMessage.MsgNumber = ex.Number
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

    Public Shared Sub DeleteItemMobilePhone(ByVal rObjItemMobilePhone As ItemMobilePhone, ByRef rObjMessage As MessageObject)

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
            strSQL = strSQL & " Delete From Item_MobilePhone_Head "
            strSQL = strSQL & " Where Company_Code = @company_code and "
            strSQL = strSQL & "       Item_Code    = @item_code "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rObjItemMobilePhone.Company_Code)
            sqlCmd.Parameters.AddWithValue("@item_code", rObjItemMobilePhone.Item_Code)

            sqlCmd.ExecuteNonQuery()

            trnSQL.Commit()

        Catch ex As SqlException
            trnSQL.Rollback()
            rObjMessage.MsgCode = "DeleteItemMobilePhone"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            trnSQL.Dispose()
            conSQL.Close()
            conSQL.Dispose()
        End Try

    End Sub


    Public Shared Function GetItemMobilePhoneFromPlan(ByVal rStrCompanyCode As String, ByVal rStrItemSysNo As String,
                                                      ByVal rStrSort As String, ByRef rObjMessage As MessageObject) As DataSet


        '-----------------------------------------------------------------------------------------
        '---  1. This section binds master records. For Item Mobile Phone Browse screen.                                         
        '-----------------------------------------------------------------------------------------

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

            If String.IsNullOrEmpty(rStrSort) Then rStrSort = "Model"

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = <string>
                 SELECT d.Item_SysNo code, PH.Model description 
                  FROM Handover_Item_Detail d
	                  JOIN  Handover_Item_Head h ON d.Company_Code = h.Company_Code AND d.Handover_SysNo = h.Handover_SysNo 
	                  JOIN Request_Item_Head r ON r.Company_Code = h.Company_Code AND  r.Request_SysNo = h.Request_SysNo
	                  JOIN Item_MobilePhone_Head PH ON  d.Company_Code = PH.Company_Code AND PH.MobilePhone_SysNo = d.Item_SysNo 
                  WHERE d.company_code = @company_code
                   AND Emp_ID IN ( 
	                  SELECT Emp_ID 
	                  FROM Handover_Item_Detail d
		                  JOIN  Handover_Item_Head h ON d.Company_Code = h.Company_Code AND d.Handover_SysNo = h.Handover_SysNo 
		                  JOIN Request_Item_Head r ON d.Company_Code = h.Company_Code AND  r.Request_SysNo = h.Request_SysNo
	                  WHERE	Item_SysNo  = @item_sysno
			                  AND h.Status &lt;&gt; @inactive 
			                  AND d.HandoverItemDetail_Status = @issued
                  )
                  AND  h.Status &lt;&gt; @inactive 
                  AND d.HandoverItemDetail_Status = @issued
                  AND d.Item_Code = @PhoneCode 
              ORDER BY  
               </string>.Value() & " " & rStrSort
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@item_sysno", rStrItemSysNo)
            sqlCmd.Parameters.AddWithValue("@inactive", GeneralManager.GetHandoverItemStatusInactive)
            sqlCmd.Parameters.AddWithValue("@issued", GeneralManager.GetHandoverItemDetailStatusIssued)
            sqlCmd.Parameters.AddWithValue("@PhoneCode", GeneralManager.GetItemMobilePhone)

            sqlDa = New SqlDataAdapter(sqlCmd)
            sqlDa.Fill(objDs)

        Catch ex As Exception
            rObjMessage.MsgCode = "GetItemMobilePhoneFromPlan"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.Message
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return objDs
    End Function

    Public Shared Function CheckColumnExists(ByVal StrTABLE_NAME As String, ByVal StrCOLUMN_NAME As String) As Boolean

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim strSQL As String = ""
        Dim rtn As Boolean = False

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()
        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            strSQL = <string>

        SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = @TABLE_NAME AND COLUMN_NAME = @COLUMN_NAME

      </string>.Value()

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@TABLE_NAME", StrTABLE_NAME)
            sqlCmd.Parameters.AddWithValue("@COLUMN_NAME", StrCOLUMN_NAME)

            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.Default)

            If sqlReader.Read() Then
                rtn = True

            End If

            sqlReader.Close()


        Catch ex As Exception
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return rtn

    End Function

#End Region

End Class
