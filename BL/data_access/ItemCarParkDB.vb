Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic

Public Class ItemCarParkDB

#Region "Private Functions"

    Private Shared Function GetItemCarParkTableSortBy(ByVal rStrSort As String) As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section sets sorting setting.                                             ---
        '-----------------------------------------------------------------------------------------

        Select Case rStrSort
            Case "Item_Code"
                Return "a.Item_Code"
            Case "Item_Code DESC"
                Return "a.Item_Code DESC"
            Case "IU_Code"
                Return "a.IU_Code"
            Case "IU_Code DESC"
                Return "a.IU_Code DESC"
            Case "CarPlate_No"
                Return "a.CarPlate_No"
            Case "CarPlate_No DESC"
                Return "a.CarPlate_No DESC"
            Case "OwnedCompany_Desc"
                Return "b.Short_Name"
            Case "OwnedCompany_Desc DESC"
                Return "b.Short_Name DESC"
            Case "Status_Desc"
                Return "d.Description"
            Case "Status_Desc DESC"
                Return "d.Description DESC"
            Case Else
                Return "a.Item_Code"
        End Select

    End Function

#End Region

#Region "Public Functions (ItemCarPark)"


    Public Shared Function GetItemCarPark(ByVal rStrCompanyCode As String,
                                          ByVal rStrCode As String,
                                          ByRef rObjMessage As MessageObject) As ItemCarPark

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a master record.                                           ---
        '-----------------------------------------------------------------------------------------

        Dim objItemCarPark As ItemCarPark = Nothing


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
            strSQL = strSQL & "       isnull(d.Description,'') as Status_Desc, "
            strSQL = strSQL & "       isnull(e.User_Name,'') as Created_By_Name, "
            strSQL = strSQL & "       isnull(f.User_Name,'') as LastUpdated_By_Name, "
            strSQL = strSQL & "       isnull(h.Description,'') as DisposalSource_Desc "
            strSQL = strSQL & "From   Item_CarPark_Head as a "
            strSQL = strSQL & "Left  Join OrgStruct_Head as b on a.OwnedCompany_Code = b.OrgStruct_Code and a.Company_Code = b.Company_Code "
            strSQL = strSQL & "Left  Join SYS_ItemCarParkHeadStatus as d on a.Status = d.Code and a.Company_Code = d.Company_Code and d.Culture_Code = @culture_code "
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

            objItemCarPark = New ItemCarPark()
            While sqlReader.Read()

                objItemCarPark.CarPark_SysNo = sqlReader.GetString(sqlReader.GetOrdinal("CarPark_SysNo"))
                objItemCarPark.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objItemCarPark.Item_Code = sqlReader.GetString(sqlReader.GetOrdinal("Item_Code"))
                objItemCarPark.CarPlate_No = sqlReader.GetString(sqlReader.GetOrdinal("CarPlate_No"))
                objItemCarPark.IU_Code = sqlReader.GetString(sqlReader.GetOrdinal("IU_Code"))
                objItemCarPark.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
                objItemCarPark.Created_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("Created_By_Name"))
                objItemCarPark.Creation_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("PeriodStart_Date")) Then
                    objItemCarPark.PeriodStart_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("PeriodStart_Date")).ToString(GeneralManager.GetDateTimeEntryFormatConfig)
                End If
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("PeriodEnd_Date")) Then
                    objItemCarPark.PeriodEnd_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("PeriodEnd_Date")).ToString(GeneralManager.GetDateTimeEntryFormatConfig)
                End If
                objItemCarPark.LastUpdated_By = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
                objItemCarPark.LastUpdated_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By_Name"))
                objItemCarPark.LastUpdated_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("LastUpdated_Date"))
                objItemCarPark.OwnedCompany_Code = sqlReader.GetString(sqlReader.GetOrdinal("OwnedCompany_Code"))
                objItemCarPark.OwnedCompany_Desc = sqlReader.GetString(sqlReader.GetOrdinal("OwnedCompany_Desc"))
                objItemCarPark.Remark = sqlReader.GetString(sqlReader.GetOrdinal("Remark"))
                objItemCarPark.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
                objItemCarPark.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Status_Desc"))

                objItemCarPark.Disposal_Source_Code = sqlReader.GetValue(sqlReader.GetOrdinal("DisposalSource_Code")).ToString
                objItemCarPark.Disposal_Source_Desc = sqlReader.GetValue(sqlReader.GetOrdinal("DisposalSource_Desc")).ToString
                objItemCarPark.Disposal_Date = sqlReader.GetValue(sqlReader.GetOrdinal("DisposalDate")).ToString
                objItemCarPark.Disposal_Remark = sqlReader.GetValue(sqlReader.GetOrdinal("DisposalRemark")).ToString

                objItemCarPark.Section_ID = ItemCarParkManager.GetItemCarParkObjectProperty().Section_ID

            End While
            sqlReader.Close()

            '------------------------------------------------------------------------------------------------
            'item car park detail
            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select a.*, "
            strSQL = strSQL & "       ISNULL(e.User_Name, '') as Created_By_Name, "
            strSQL = strSQL & "       ISNULL(f.User_Name, '') as LastUpdated_By_Name "
            strSQL = strSQL & "From   Item_CarPark_Detail as a "
            strSQL = strSQL & "Left  Join User_Head as e on a.Created_By = e.User_ID and a.Company_Code = e.Company_Code "
            strSQL = strSQL & "Left  Join User_Head as f on a.LastUpdated_By = f.User_ID and a.Company_Code = f.Company_Code "
            strSQL = strSQL & "Where  (a.CarPark_SysNo = @CarPark_sysno) "
            strSQL = strSQL & "Order By a.PeriodStart_Date"
            '------------------------------------------------------------------------------------------------
            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@CarPark_sysno", objItemCarPark.CarPark_SysNo)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()

                Dim objItemCarParkDetail As ItemCarParkDetail = New ItemCarParkDetail()

                objItemCarParkDetail.CarPark_SysNo = sqlReader.GetString(sqlReader.GetOrdinal("CarPark_SysNo"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("PeriodStart_Date")) Then
                    objItemCarParkDetail.PeriodStart_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("PeriodStart_Date")).ToString(GeneralManager.GetDateTimeEntryFormatConfig)
                End If
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("PeriodEnd_Date")) Then
                    objItemCarParkDetail.PeriodEnd_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("PeriodEnd_Date")).ToString(GeneralManager.GetDateTimeEntryFormatConfig)
                End If
                objItemCarParkDetail.CarPlate_No = sqlReader.GetString(sqlReader.GetOrdinal("CarPlate_No"))
                objItemCarParkDetail.IU_Code = sqlReader.GetString(sqlReader.GetOrdinal("IU_Code"))
                objItemCarParkDetail.Remark = sqlReader.GetString(sqlReader.GetOrdinal("Remark"))
                objItemCarParkDetail.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
                objItemCarParkDetail.Created_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("Created_By_Name"))
                objItemCarParkDetail.Creation_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date"))
                objItemCarParkDetail.LastUpdated_By = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
                objItemCarParkDetail.LastUpdated_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By_Name"))
                objItemCarParkDetail.LastUpdated_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("LastUpdated_Date"))

                objItemCarPark.ItemCarParkDetail_List.Add(objItemCarParkDetail)
            End While
            sqlReader.Close()
            '------------------------------------------------------------------------------------------------

        Catch ex As SqlException
            rObjMessage.MsgCode = "GetItemCarPark"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.Message
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return objItemCarPark

    End Function

    Public Shared Function GetItemCarParkList(ByVal rStrCompanyCode As String, ByVal rStrItemCode As String, ByVal rStrIUCode As String,
                                                  ByVal rStrCarPlateNo As String, ByVal rStrStatus As String, ByVal rStrCompany As String,
                                                  ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of ItemCarPark)


        '-----------------------------------------------------------------------------------------
        '---  1. This section binds master records. For Item Car Park Browse screen.                                           ---
        '-----------------------------------------------------------------------------------------

        Dim objItemCarPark As ItemCarPark
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim lstItem As List(Of ItemCarPark) = New List(Of ItemCarPark)
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select a.*, "
            strSQL = strSQL & "       ISNULL(b.Short_Name, '') as OwnedCompany_Desc, "
            strSQL = strSQL & "       ISNULL(d.Description, '') as Status_Desc, "
            strSQL = strSQL & "       ISNULL(e.User_Name, '') as Created_By_Name, "
            strSQL = strSQL & "       ISNULL(f.User_Name, '') as LastUpdated_By_Name "
            strSQL = strSQL & "From   Item_CarPark_Head as a "
            strSQL = strSQL & "Left  Join OrgStruct_Head as b on a.OwnedCompany_Code = b.OrgStruct_Code and a.Company_Code = b.Company_Code "
            strSQL = strSQL & "Left  Join SYS_ItemCarParkHeadStatus as d on a.Status = d.Code and a.Company_Code = d.Company_Code and d.Culture_Code = @culture_code "
            strSQL = strSQL & "Left  Join User_Head as e on a.Created_By = e.User_ID and a.Company_Code = e.Company_Code "
            strSQL = strSQL & "Left  Join User_Head as f on a.LastUpdated_By = f.User_ID and a.Company_Code = f.Company_Code "
            strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
            strSQL = strSQL & "       (a.Item_Code like @code or @code is null) and "
            strSQL = strSQL & "       (a.IU_Code like @iu_code or @iu_code is null) and "
            strSQL = strSQL & "       (a.Status = @status or @status is null) and "
            strSQL = strSQL & "       (a.CarPlate_No like @carplate_no or @carplate_no is null) and "
            strSQL = strSQL & "       (b.OrgStruct_Code = @ownedCompany or @ownedCompany is null) "

            strSQL = strSQL & "Order  By " & ItemCarParkDB.GetItemCarParkTableSortBy(rStrSort) & " "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = IIf(rStrCompanyCode Is Nothing, DBNull.Value, rStrCompanyCode)
            sqlCmd.Parameters.Add("@code", SqlDbType.VarChar).Value = IIf(rStrItemCode Is Nothing, DBNull.Value, rStrItemCode)
            sqlCmd.Parameters.Add("@iu_code", SqlDbType.VarChar).Value = IIf(rStrIUCode Is Nothing, DBNull.Value, "%" & Trim(rStrIUCode) & "%")
            sqlCmd.Parameters.Add("@carplate_no", SqlDbType.NVarChar).Value = IIf(rStrCarPlateNo Is Nothing, DBNull.Value, "%" & Trim(rStrCarPlateNo) & "%")
            sqlCmd.Parameters.Add("@ownedCompany", SqlDbType.VarChar).Value = IIf(rStrCompany Is Nothing, DBNull.Value, rStrCompany)
            sqlCmd.Parameters.Add("@status", SqlDbType.VarChar).Value = IIf(rStrStatus Is Nothing, DBNull.Value, rStrStatus)
            sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)

            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()

                objItemCarPark = New ItemCarPark()

                objItemCarPark.CarPark_SysNo = sqlReader.GetString(sqlReader.GetOrdinal("CarPark_SysNo"))
                objItemCarPark.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objItemCarPark.Item_Code = sqlReader.GetString(sqlReader.GetOrdinal("Item_Code"))
                objItemCarPark.CarPlate_No = sqlReader.GetString(sqlReader.GetOrdinal("CarPlate_No"))
                objItemCarPark.IU_Code = sqlReader.GetString(sqlReader.GetOrdinal("IU_Code"))
                objItemCarPark.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
                objItemCarPark.Created_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("Created_By_Name"))
                objItemCarPark.Creation_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date"))
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("PeriodStart_Date")) Then
                    objItemCarPark.PeriodStart_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("PeriodStart_Date")).ToString(GeneralManager.GetDateTimeEntryFormatConfig)
                End If
                If Not sqlReader.IsDBNull(sqlReader.GetOrdinal("PeriodEnd_Date")) Then
                    objItemCarPark.PeriodEnd_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("PeriodEnd_Date")).ToString(GeneralManager.GetDateTimeEntryFormatConfig)
                End If
                objItemCarPark.LastUpdated_By = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
                objItemCarPark.LastUpdated_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By_Name"))
                objItemCarPark.LastUpdated_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("LastUpdated_Date"))
                objItemCarPark.OwnedCompany_Code = sqlReader.GetString(sqlReader.GetOrdinal("OwnedCompany_Code"))
                objItemCarPark.OwnedCompany_Desc = sqlReader.GetString(sqlReader.GetOrdinal("OwnedCompany_Desc"))
                objItemCarPark.Remark = sqlReader.GetString(sqlReader.GetOrdinal("Remark"))
                objItemCarPark.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
                objItemCarPark.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Status_Desc"))

                objItemCarPark.Section_ID = ItemCarParkManager.GetItemCarParkObjectProperty().Section_ID

                lstItem.Add(objItemCarPark)

            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GetItemCarParkList"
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


    Public Shared Sub InsertUpdateItemCarPark(ByVal rObjItemCarPark As ItemCarPark, ByRef rObjMessage As MessageObject)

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

            If (rObjItemCarPark.Action = "INSERT") Then 'INSERT
                '------------------------------------------------------------------------------------------------
                '-- generate auto number
                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Update SYS_AutoNumberItemCarParkHead "
                strSQL = strSQL & "Set    LastReadyNumber = LastReadyNumber + 1 "
                strSQL = strSQL & "Where  Company_Code    = @company_code "
                strSQL = strSQL & "Select * "
                strSQL = strSQL & "From   SYS_AutoNumberItemCarParkHead "
                strSQL = strSQL & "Where  Company_Code = @company_code "
                '------------------------------------------------------------------------------------------------
                sqlCmdLocked.CommandText = strSQL
                sqlCmdLocked.Parameters.Clear()
                sqlCmdLocked.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rObjItemCarPark.Company_Code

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

                rObjItemCarPark.CarPark_SysNo = ItemCarParkManager.GetAutoCarParkSysNo(strPrefix, lngLastReadyNumber, strSuffix, strFormat)
                '------------------------------------------------------------------------------------------------
                '--- end auto number
                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Insert Into Item_CarPark_Head ( "
                strSQL = strSQL & "  Company_Code, "
                strSQL = strSQL & "  CarPark_SysNo, "
                strSQL = strSQL & "  Item_Code, "
                strSQL = strSQL & "  IU_Code, "
                strSQL = strSQL & "  CarPlate_No, "
                strSQL = strSQL & "  Remark, "
                strSQL = strSQL & "  OwnedCompany_Code, "
                strSQL = strSQL & "  PeriodStart_Date, "
                strSQL = strSQL & "  PeriodEnd_Date, "
                strSQL = strSQL & "  Status, "
                strSQL = strSQL & "  Created_By, "
                strSQL = strSQL & "  Creation_Date, "
                strSQL = strSQL & "  LastUpdated_By, "
                strSQL = strSQL & "  LastUpdated_Date) "
                strSQL = strSQL & "Values ( "

                strSQL = strSQL & "  @company_code, "
                strSQL = strSQL & "  @carpark_sysno, "
                strSQL = strSQL & "  @item_code, "
                strSQL = strSQL & "  @iu_code, "
                strSQL = strSQL & "  @carplate_no, "
                strSQL = strSQL & "  @remark, "
                strSQL = strSQL & "  @ownedcompany_code, "
                strSQL = strSQL & "  @periodstart_date, "
                strSQL = strSQL & "  @periodend_date, "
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
                strSQL = strSQL & "Update Item_CarPark_Head "
                strSQL = strSQL & "Set    IU_Code                 = @iu_code, "
                strSQL = strSQL & "       CarPlate_No             = @carplate_no, "
                strSQL = strSQL & "       Remark                  = @remark, "
                strSQL = strSQL & "       OwnedCompany_Code       = @ownedcompany_code, "
                strSQL = strSQL & "       PeriodStart_Date        = @periodstart_date, "
                strSQL = strSQL & "       PeriodEnd_Date          = @periodend_date, "
                strSQL = strSQL & "       Status                  = @status, "
                If rObjItemCarPark.Status = GeneralManager.GetItemCarParkStatusDisposed Then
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
            sqlCmd.Parameters.AddWithValue("@company_code", rObjItemCarPark.Company_Code)
            sqlCmd.Parameters.AddWithValue("@carpark_sysno", rObjItemCarPark.CarPark_SysNo)
            sqlCmd.Parameters.AddWithValue("@item_code", rObjItemCarPark.Item_Code)
            sqlCmd.Parameters.AddWithValue("@iu_code", rObjItemCarPark.IU_Code)
            sqlCmd.Parameters.AddWithValue("@carplate_no", rObjItemCarPark.CarPlate_No)
            sqlCmd.Parameters.AddWithValue("@remark", rObjItemCarPark.Remark)
            sqlCmd.Parameters.AddWithValue("@ownedcompany_code", rObjItemCarPark.OwnedCompany_Code)
            sqlCmd.Parameters.AddWithValue("@periodstart_date", IIf(String.IsNullOrEmpty(rObjItemCarPark.PeriodStart_Date), DBNull.Value, rObjItemCarPark.PeriodStart_Date))
            sqlCmd.Parameters.AddWithValue("@periodend_date", IIf(String.IsNullOrEmpty(rObjItemCarPark.PeriodEnd_Date), DBNull.Value, rObjItemCarPark.PeriodEnd_Date))
            sqlCmd.Parameters.AddWithValue("@status", rObjItemCarPark.Status)
            sqlCmd.Parameters.AddWithValue("@created_by", rObjItemCarPark.Created_By)
            sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjItemCarPark.LastUpdated_By)

            sqlCmd.Parameters.AddWithValue("@DisposalSource_Code", IIf(String.IsNullOrEmpty(rObjItemCarPark.Disposal_Source_Code), DBNull.Value, rObjItemCarPark.Disposal_Source_Code))
            sqlCmd.Parameters.AddWithValue("@DisposalDate", IIf(String.IsNullOrEmpty(rObjItemCarPark.Disposal_Date), DBNull.Value, rObjItemCarPark.Disposal_Date))
            sqlCmd.Parameters.AddWithValue("@DisposalRemark", IIf(String.IsNullOrEmpty(rObjItemCarPark.Disposal_Remark), DBNull.Value, rObjItemCarPark.Disposal_Remark))

            sqlCmd.ExecuteNonQuery()

            '------------------------------------------------------------------------------------------------
            'item car park detail
            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Delete Item_CarPark_Detail "
            strSQL = strSQL & "Where  CarPark_SysNo = @CarPark_sysno "
            '------------------------------------------------------------------------------------------------
            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@CarPark_sysno", rObjItemCarPark.CarPark_SysNo)
            sqlCmd.ExecuteNonQuery()
            '------------------------------------------------------------------------------------------------
            For Each objItemCarParkDetail As ItemCarParkDetail In rObjItemCarPark.ItemCarParkDetail_List
                strSQL = ""
                strSQL = strSQL & "Insert Into Item_CarPark_Detail ( "
                strSQL = strSQL & "  Company_Code, "
                strSQL = strSQL & "  CarPark_SysNo, "
                strSQL = strSQL & "  PeriodStart_Date, "
                strSQL = strSQL & "  PeriodEnd_Date, "
                strSQL = strSQL & "  IU_Code, "
                strSQL = strSQL & "  CarPlate_No, "
                strSQL = strSQL & "  Remark, "
                strSQL = strSQL & "  Created_By, "
                strSQL = strSQL & "  Creation_Date, "
                strSQL = strSQL & "  LastUpdated_By, "
                strSQL = strSQL & "  LastUpdated_Date) "
                strSQL = strSQL & "Values ( "
                strSQL = strSQL & "  @company_code, "
                strSQL = strSQL & "  @carpark_sysno, "
                strSQL = strSQL & "  @periodstart_date, "
                strSQL = strSQL & "  @periodend_date, "
                strSQL = strSQL & "  @iu_code, "
                strSQL = strSQL & "  @carplate_no, "
                strSQL = strSQL & "  @remark, "
                strSQL = strSQL & "  @created_by, "
                strSQL = strSQL & "  @creation_date, "
                strSQL = strSQL & "  @lastupdated_by, "
                strSQL = strSQL & "  @lastupdated_date "
                strSQL = strSQL & ") "

                objItemCarParkDetail.Company_Code = rObjItemCarPark.Company_Code
                objItemCarParkDetail.CarPark_SysNo = rObjItemCarPark.CarPark_SysNo
                If objItemCarParkDetail.Creation_Date.Length <= 0 Then strSQL = strSQL.Replace("@creation_date", "getdate()")
                If objItemCarParkDetail.LastUpdated_Date.Length <= 0 Then strSQL = strSQL.Replace("@lastupdated_date", "getdate()")

                sqlCmd.CommandText = strSQL
                sqlCmd.Parameters.Clear()
                sqlCmd.Parameters.AddWithValue("@company_code", objItemCarParkDetail.Company_Code)
                sqlCmd.Parameters.AddWithValue("@carpark_sysno", objItemCarParkDetail.CarPark_SysNo)
                sqlCmd.Parameters.AddWithValue("@periodstart_date", IIf(String.IsNullOrEmpty(objItemCarParkDetail.PeriodStart_Date), DBNull.Value, objItemCarParkDetail.PeriodStart_Date))
                sqlCmd.Parameters.AddWithValue("@periodend_date", IIf(String.IsNullOrEmpty(objItemCarParkDetail.PeriodEnd_Date), DBNull.Value, objItemCarParkDetail.PeriodEnd_Date))
                sqlCmd.Parameters.AddWithValue("@iu_code", objItemCarParkDetail.IU_Code)
                sqlCmd.Parameters.AddWithValue("@carplate_no", objItemCarParkDetail.CarPlate_No)
                sqlCmd.Parameters.AddWithValue("@remark", objItemCarParkDetail.Remark)
                sqlCmd.Parameters.AddWithValue("@created_by", objItemCarParkDetail.Created_By)
                If objItemCarParkDetail.Creation_Date.Length > 0 Then sqlCmd.Parameters.AddWithValue("@creation_date", CDate(objItemCarParkDetail.Creation_Date))
                sqlCmd.Parameters.AddWithValue("@lastupdated_by", objItemCarParkDetail.LastUpdated_By)
                If objItemCarParkDetail.LastUpdated_Date.Length > 0 Then sqlCmd.Parameters.AddWithValue("@lastupdated_date", CDate(objItemCarParkDetail.LastUpdated_Date))

                sqlCmd.ExecuteNonQuery()
            Next
            '------------------------------------------------------------------------------------------------
            trnSQL.Commit()

            If Not (rObjItemCarPark.Action = "INSERT") Then
                'update handover item info
                rObjItemCarPark = GetItemCarPark(GeneralManager.GetCurrentCompanyCode, rObjItemCarPark.Item_Code, rObjMessage)

                If not(rObjItemCarPark Is Nothing) Then

                    Dim strDesc As String = ""
                    strDesc = strDesc + GeneralManager.GetGlobalResourceObject("Caption", "ItemCarParkCode", GeneralManager.GetENLanguage) + ": " & rObjItemCarPark.Item_Code + " , "
                    strDesc = strDesc + GeneralManager.GetGlobalResourceObject("Caption", "ItemCarParkIUCode", GeneralManager.GetENLanguage) + ": " & rObjItemCarPark.IU_Code + " , "
                    strDesc = strDesc + GeneralManager.GetGlobalResourceObject("Caption", "ItemCarParkCarPlateNo", GeneralManager.GetENLanguage) + ": " & rObjItemCarPark.CarPlate_No + " , "
                    strDesc = strDesc + GeneralManager.GetGlobalResourceObject("Caption", "ItemCarParkCompany", GeneralManager.GetENLanguage) + ": " & rObjItemCarPark.OwnedCompany_Desc

                    HandoverItemDB.UpdateHandoverItemInfo(strDesc, GeneralManager.GetItemCarPark, rObjItemCarPark.CarPark_SysNo, rObjMessage)

                End If

            End If

        Catch ex As SqlException
            trnSQL.Rollback()
            If (ex.Number = 2627 Or ex.Number = 2601) Then
                rObjMessage.MsgCode = "DuplicationRecordItemCarPark"
                rObjMessage.MsgType = "W"
            Else
                rObjMessage.MsgCode = "InsertingUpdatingItemCarPark"
                rObjMessage.MsgType = "E"
            End If
            rObjMessage.MsgBody = ex.Message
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

    Public Shared Sub DeleteItemCarPark(ByVal rObjItemCarPark As ItemCarPark, ByRef rObjMessage As MessageObject)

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
            strSQL = strSQL & " Delete From Item_CarPark_Detail "
            strSQL = strSQL & " Where CarPark_SysNo In ( Select CarPark_SysNo From Item_CarPark_Head Where Company_Code = @company_code and Item_Code = @item_code ) "
            strSQL = strSQL & " Delete From Item_CarPark_Head "
            strSQL = strSQL & " Where Company_Code = @company_code and "
            strSQL = strSQL & "       Item_Code    = @item_code "
            '------------------------------------------------------------------------------------------------
            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rObjItemCarPark.Company_Code)
            sqlCmd.Parameters.AddWithValue("@item_code", rObjItemCarPark.Item_Code)

            sqlCmd.ExecuteNonQuery()

            trnSQL.Commit()

        Catch ex As SqlException
            trnSQL.Rollback()
            rObjMessage.MsgCode = "DeleteItemCarPark"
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

#End Region

End Class
