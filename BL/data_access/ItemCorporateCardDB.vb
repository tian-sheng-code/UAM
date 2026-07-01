Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic

Public Class ItemCorporateCardDB

#Region "Private Functions"

    Private Shared Function GetItemCorporateCardTableSortBy(ByVal rStrSort As String) As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section sets sorting setting.                                             ---
        '-----------------------------------------------------------------------------------------

        Select Case rStrSort
            Case "Item_Code"
                Return "a.Item_Code"
            Case "Item_Code DESC"
                Return "a.Item_Code DESC"
            Case "Bank"
                Return "a.Bank"
            Case "Bank DESC"
                Return "a.Bank DESC"
            Case "CardHolder_Name"
                Return "a.CardHolder_Name"
            Case "CardHolder_Name DESC"
                Return "a.CardHolder_Name DESC"
            Case "Card_Type"
                Return "a.Card_Type"
            Case "Card_Type DESC"
                Return "a.Card_Type DESC"
            Case "Card_No"
                Return "a.Card_No"
            Case "Card_No DESC"
                Return "a.Card_No DESC"
            Case "Expiry_Date"
                Return "a.Expiry_Date"
            Case "Expiry_Date DESC"
                Return "a.Expiry_Date DESC"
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

    Private Shared Function LoadItemCorporateCard(ByVal rSqlReader As SqlDataReader) As ItemCorporateCard
        Dim objItemCorporateCard As ItemCorporateCard = New ItemCorporateCard()

        objItemCorporateCard.CorporateCard_SysNo = rSqlReader.GetString(rSqlReader.GetOrdinal("CorporateCard_SysNo"))
        objItemCorporateCard.Company_Code = rSqlReader.GetString(rSqlReader.GetOrdinal("Company_Code"))
        objItemCorporateCard.Item_Code = rSqlReader.GetString(rSqlReader.GetOrdinal("Item_Code"))
        objItemCorporateCard.Bank = rSqlReader.GetString(rSqlReader.GetOrdinal("Bank"))
        objItemCorporateCard.Card_No = rSqlReader.GetString(rSqlReader.GetOrdinal("Card_No"))
        objItemCorporateCard.Card_Type = rSqlReader.GetString(rSqlReader.GetOrdinal("Card_Type"))
        objItemCorporateCard.Displayed_Name = rSqlReader.GetString(rSqlReader.GetOrdinal("Displayed_Name"))
        objItemCorporateCard.CardHolder_Name = rSqlReader.GetString(rSqlReader.GetOrdinal("CardHolder_Name"))
        objItemCorporateCard.Issued_From_Bank_Date = rSqlReader.GetDateTime(rSqlReader.GetOrdinal("IssuedFromBank_Date")).ToString(GeneralManager.GetDateTimeEntryFormatConfig)
        objItemCorporateCard.Expiry_Date = rSqlReader.GetDateTime(rSqlReader.GetOrdinal("Expiry_Date")).ToString(GeneralManager.GetDateTimeEntryFormatConfig)
        objItemCorporateCard.Expiry_Date_Display = rSqlReader.GetDateTime(rSqlReader.GetOrdinal("Expiry_Date")).ToString("MMM-yyyy")
        objItemCorporateCard.Remark = rSqlReader.GetString(rSqlReader.GetOrdinal("Remark"))
        objItemCorporateCard.Credit_Limit = rSqlReader.GetDecimal(rSqlReader.GetOrdinal("Credit_Limit")).ToString()
        objItemCorporateCard.Currency = rSqlReader.GetString(rSqlReader.GetOrdinal("Currency"))
        objItemCorporateCard.Created_By = rSqlReader.GetString(rSqlReader.GetOrdinal("Created_By"))
        objItemCorporateCard.Created_By_Name = rSqlReader.GetString(rSqlReader.GetOrdinal("Created_By_Name"))
        objItemCorporateCard.Creation_Date = rSqlReader.GetDateTime(rSqlReader.GetOrdinal("Creation_Date"))
        objItemCorporateCard.LastUpdated_By = rSqlReader.GetString(rSqlReader.GetOrdinal("LastUpdated_By"))
        objItemCorporateCard.LastUpdated_By_Name = rSqlReader.GetString(rSqlReader.GetOrdinal("LastUpdated_By_Name"))
        objItemCorporateCard.LastUpdated_Date = rSqlReader.GetDateTime(rSqlReader.GetOrdinal("LastUpdated_Date"))
        objItemCorporateCard.OwnedCompany_Code = rSqlReader.GetString(rSqlReader.GetOrdinal("OwnedCompany_Code"))
        objItemCorporateCard.OwnedCompany_Desc = rSqlReader.GetString(rSqlReader.GetOrdinal("OwnedCompany_Desc"))
        objItemCorporateCard.Status = rSqlReader.GetString(rSqlReader.GetOrdinal("Status"))
        objItemCorporateCard.Status_Desc = rSqlReader.GetString(rSqlReader.GetOrdinal("Status_Desc"))

        objItemCorporateCard.Section_ID = ItemCorporateCardManager.GetItemCorporateCardObjectProperty().Section_ID

        objItemCorporateCard.Disposal_Source_Code = rSqlReader.GetValue(rSqlReader.GetOrdinal("DisposalSource_Code")).ToString
        objItemCorporateCard.Disposal_Source_Desc = rSqlReader.GetValue(rSqlReader.GetOrdinal("DisposalSource_Desc")).ToString
        objItemCorporateCard.Disposal_Date = rSqlReader.GetValue(rSqlReader.GetOrdinal("DisposalDate")).ToString
        objItemCorporateCard.Disposal_Remark = rSqlReader.GetValue(rSqlReader.GetOrdinal("DisposalRemark")).ToString

        Return objItemCorporateCard

    End Function

#End Region

#Region "Public Functions (ItemCorporateCard)"


    Public Shared Function GetItemCorporateCard(ByVal rStrCompanyCode As String,
                                          ByVal rStrCode As String,
                                          ByRef rObjMessage As MessageObject) As ItemCorporateCard

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a master record.                                           ---
        '-----------------------------------------------------------------------------------------

        Dim objItemCorporateCard As ItemCorporateCard = Nothing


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
            strSQL = strSQL & "From   Item_CorporateCard_Head as a "
            strSQL = strSQL & "Left  Join OrgStruct_Head as b on a.OwnedCompany_Code = b.OrgStruct_Code and a.Company_Code = b.Company_Code "
            strSQL = strSQL & "Left  Join SYS_ItemCorporateCardHeadStatus as d on a.Status = d.Code and a.Company_Code = d.Company_Code and d.Culture_Code = @culture_code "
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

            objItemCorporateCard = New ItemCorporateCard()
            While sqlReader.Read()
                objItemCorporateCard = LoadItemCorporateCard(sqlReader)
            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GetItemCorporateCard"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgBody = ex.Message
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return objItemCorporateCard

    End Function

    Public Shared Function GetItemCorporateCardList(ByVal rStrCompanyCode As String, ByVal rStrItemCode As String, ByVal rStrBank As String,
                                                  ByVal rStrCardNo As String, ByVal rStrStatus As String, ByVal rStrCompany As String,
                                                  ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of ItemCorporateCard)


        '-----------------------------------------------------------------------------------------
        '---  1. This section binds master records. For Item Corporate Card Browse screen.                                           
        '-----------------------------------------------------------------------------------------

        Dim objItemCorporateCard As ItemCorporateCard
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim lstItem As List(Of ItemCorporateCard) = New List(Of ItemCorporateCard)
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
            strSQL = strSQL & "From   Item_CorporateCard_Head as a "
            strSQL = strSQL & "Left  Join OrgStruct_Head as b on a.OwnedCompany_Code = b.OrgStruct_Code and a.Company_Code = b.Company_Code "
            strSQL = strSQL & "Left  Join SYS_ItemCorporateCardHeadStatus as d on a.Status = d.Code and a.Company_Code = d.Company_Code and d.Culture_Code = @culture_code "
            strSQL = strSQL & "Left  Join User_Head as e on a.Created_By = e.User_ID and a.Company_Code = e.Company_Code "
            strSQL = strSQL & "Left  Join User_Head as f on a.LastUpdated_By = f.User_ID and a.Company_Code = f.Company_Code "
            strSQL = strSQL & "Left  Join SYS_DisposalSource as h on a.DisposalSource_Code = h.code and a.Company_Code = h.Company_Code  and h.Culture_Code = @culture_code  "
            strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
            strSQL = strSQL & "       (a.Item_Code like @code or @code is null) and "
            strSQL = strSQL & "       (a.Bank like @bank or @bank is null) and "
            strSQL = strSQL & "       (a.Status = @status or @status is null) and "
            strSQL = strSQL & "       (a.Card_No like @card_no or @card_no is null) and "
            strSQL = strSQL & "       (b.OrgStruct_Code = @ownedCompany or @ownedCompany is null) "

            strSQL = strSQL & "Order  By " & ItemCorporateCardDB.GetItemCorporateCardTableSortBy(rStrSort) & " "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = IIf(rStrCompanyCode Is Nothing, DBNull.Value, rStrCompanyCode)
            sqlCmd.Parameters.Add("@code", SqlDbType.VarChar).Value = IIf(rStrItemCode Is Nothing, DBNull.Value, rStrItemCode)
            sqlCmd.Parameters.Add("@bank", SqlDbType.VarChar).Value = IIf(rStrBank Is Nothing, DBNull.Value, "%" & Trim(rStrBank) & "%")
            sqlCmd.Parameters.Add("@card_no", SqlDbType.NVarChar).Value = IIf(rStrCardNo Is Nothing, DBNull.Value, "%" & Trim(rStrCardNo) & "%")
            sqlCmd.Parameters.Add("@ownedCompany", SqlDbType.VarChar).Value = IIf(rStrCompany Is Nothing, DBNull.Value, rStrCompany)
            sqlCmd.Parameters.Add("@status", SqlDbType.VarChar).Value = IIf(rStrStatus Is Nothing, DBNull.Value, rStrStatus)
            sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)

            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()

                objItemCorporateCard = LoadItemCorporateCard(sqlReader)
                lstItem.Add(objItemCorporateCard)

            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GetItemCorporateCardList"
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


    Public Shared Sub InsertUpdateItemCorporateCard(ByVal rObjItemCorporateCard As ItemCorporateCard, ByRef rObjMessage As MessageObject)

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

            If (rObjItemCorporateCard.Action = "INSERT") Then 'INSERT
                '------------------------------------------------------------------------------------------------
                '-- generate auto number
                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Update SYS_AutoNumberItemCorporateCardHead "
                strSQL = strSQL & "Set    LastReadyNumber = LastReadyNumber + 1 "
                strSQL = strSQL & "Where  Company_Code    = @company_code "
                strSQL = strSQL & "Select * "
                strSQL = strSQL & "From   SYS_AutoNumberItemCorporateCardHead "
                strSQL = strSQL & "Where  Company_Code = @company_code "
                '------------------------------------------------------------------------------------------------
                sqlCmdLocked.CommandText = strSQL
                sqlCmdLocked.Parameters.Clear()
                sqlCmdLocked.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rObjItemCorporateCard.Company_Code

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

                rObjItemCorporateCard.CorporateCard_SysNo = ItemCorporateCardManager.GetAutoCorporateCardSysNo(strPrefix, lngLastReadyNumber, strSuffix, strFormat)
                '------------------------------------------------------------------------------------------------
                '--- end auto number
                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Insert Into Item_CorporateCard_Head ( "
                strSQL = strSQL & "  Company_Code, "
                strSQL = strSQL & "  CorporateCard_SysNo, "
                strSQL = strSQL & "  Item_Code, "
                strSQL = strSQL & "  Bank, "
                strSQL = strSQL & "  Card_No, "
                strSQL = strSQL & "  Card_Type, "
                strSQL = strSQL & "  Displayed_Name, "
                strSQL = strSQL & "  CardHolder_Name, "
                strSQL = strSQL & "  Expiry_Date, "
                strSQL = strSQL & "  IssuedFromBank_Date, "
                strSQL = strSQL & "  Credit_Limit, "
                strSQL = strSQL & "  Currency, "
                strSQL = strSQL & "  Remark, "
                strSQL = strSQL & "  OwnedCompany_Code, "
                strSQL = strSQL & "  Status, "
                strSQL = strSQL & "  Created_By, "
                strSQL = strSQL & "  Creation_Date, "
                strSQL = strSQL & "  LastUpdated_By, "
                strSQL = strSQL & "  LastUpdated_Date) "
                strSQL = strSQL & "Values ( "

                strSQL = strSQL & "  @company_code, "
                strSQL = strSQL & "  @corporatecard_sysno, "
                strSQL = strSQL & "  @item_code, "
                strSQL = strSQL & "  @bank, "
                strSQL = strSQL & "  @card_no, "
                strSQL = strSQL & "  @card_type, "
                strSQL = strSQL & "  @displayed_name, "
                strSQL = strSQL & "  @cardholder_name, "
                strSQL = strSQL & "  @expiry_date, "
                strSQL = strSQL & "  @IssuedFromBank_Date, "
                strSQL = strSQL & "  @credit_limit, "
                strSQL = strSQL & "  @currency, "
                strSQL = strSQL & "  @remark, "
                strSQL = strSQL & "  @ownedcompany_code, "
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
                strSQL = strSQL & "Update Item_CorporateCard_Head "
                strSQL = strSQL & "Set    Bank                = @bank, "
                strSQL = strSQL & "       Card_No             = @card_no, "
                strSQL = strSQL & "       Card_Type           = @card_type, "
                strSQL = strSQL & "       Displayed_Name      = @displayed_name, "
                strSQL = strSQL & "       CardHolder_Name     = @cardholder_name, "
                strSQL = strSQL & "       Expiry_Date         = @expiry_date, "
                strSQL = strSQL & "       IssuedFromBank_Date = @IssuedFromBank_Date, "
                strSQL = strSQL & "       Credit_Limit        = @credit_limit, "
                strSQL = strSQL & "       Currency            = @currency, "
                strSQL = strSQL & "       Remark              = @remark, "
                strSQL = strSQL & "       OwnedCompany_Code   = @ownedcompany_code, "
                strSQL = strSQL & "       Status              = @status, "
                If rObjItemCorporateCard.Status = GeneralManager.GetItemCorporateCardStatusDisposed Then
                    strSQL = strSQL & "       DisposalSource_Code     = @DisposalSource_Code, "
                    strSQL = strSQL & "       DisposalDate            = @DisposalDate, "
                    strSQL = strSQL & "       DisposalRemark          = @DisposalRemark, "
                End If
                strSQL = strSQL & "       LastUpdated_By      = @lastupdated_by, "
                strSQL = strSQL & "       LastUpdated_Date    = getdate() "
                strSQL = strSQL & "Where  Company_Code        = @company_code and "
                strSQL = strSQL & "       Item_Code           = @item_code "

                '------------------------------------------------------------------------------------------------
            End If

            'get last date of the month for expiry date
            Dim dtExpiry As DateTime = CDate("01-" & rObjItemCorporateCard.Expiry_Date_Display)
            dtExpiry = dtExpiry.AddMonths(1).AddDays(-1)
            rObjItemCorporateCard.Expiry_Date = dtExpiry.ToString(GeneralManager.GetDateTimeEntryFormatConfig())

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rObjItemCorporateCard.Company_Code)
            sqlCmd.Parameters.AddWithValue("@corporatecard_sysno", rObjItemCorporateCard.CorporateCard_SysNo)
            sqlCmd.Parameters.AddWithValue("@item_code", rObjItemCorporateCard.Item_Code)
            sqlCmd.Parameters.AddWithValue("@bank", rObjItemCorporateCard.Bank)
            sqlCmd.Parameters.AddWithValue("@card_no", rObjItemCorporateCard.Card_No)
            sqlCmd.Parameters.AddWithValue("@card_type", rObjItemCorporateCard.Card_Type)
            sqlCmd.Parameters.AddWithValue("@displayed_name", rObjItemCorporateCard.Displayed_Name)
            sqlCmd.Parameters.AddWithValue("@cardholder_name", rObjItemCorporateCard.CardHolder_Name)
            sqlCmd.Parameters.AddWithValue("@expiry_date", rObjItemCorporateCard.Expiry_Date)
            sqlCmd.Parameters.AddWithValue("@IssuedFromBank_Date", rObjItemCorporateCard.Issued_From_Bank_Date)
            sqlCmd.Parameters.AddWithValue("@credit_limit", rObjItemCorporateCard.Credit_Limit)
            sqlCmd.Parameters.AddWithValue("@currency", rObjItemCorporateCard.Currency)
            sqlCmd.Parameters.AddWithValue("@remark", rObjItemCorporateCard.Remark)
            sqlCmd.Parameters.AddWithValue("@ownedcompany_code", rObjItemCorporateCard.OwnedCompany_Code)
            sqlCmd.Parameters.AddWithValue("@status", rObjItemCorporateCard.Status)
            sqlCmd.Parameters.AddWithValue("@created_by", rObjItemCorporateCard.Created_By)
            sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjItemCorporateCard.LastUpdated_By)
            sqlCmd.Parameters.AddWithValue("@DisposalSource_Code", IIf(String.IsNullOrEmpty(rObjItemCorporateCard.Disposal_Source_Code), DBNull.Value, rObjItemCorporateCard.Disposal_Source_Code))
            sqlCmd.Parameters.AddWithValue("@DisposalDate", IIf(String.IsNullOrEmpty(rObjItemCorporateCard.Disposal_Date), DBNull.Value, rObjItemCorporateCard.Disposal_Date))
            sqlCmd.Parameters.AddWithValue("@DisposalRemark", IIf(String.IsNullOrEmpty(rObjItemCorporateCard.Disposal_Remark), DBNull.Value, rObjItemCorporateCard.Disposal_Remark))


            sqlCmd.ExecuteNonQuery()
            trnSQL.Commit()

            If Not (rObjItemCorporateCard.Action = "INSERT") Then
                'update handover item info
                rObjItemCorporateCard = GetItemCorporateCard(GeneralManager.GetCurrentCompanyCode, rObjItemCorporateCard.Item_Code, rObjMessage)

                If Not (rObjItemCorporateCard Is Nothing) Then

                    Dim strDesc As String = ""
                    strDesc = strDesc + GeneralManager.GetGlobalResourceObject("Caption", "ItemCorporateCardCode", GeneralManager.GetENLanguage) + ": " & rObjItemCorporateCard.Item_Code + " , "
                    strDesc = strDesc + GeneralManager.GetGlobalResourceObject("Caption", "ItemCorporateCardCompany", GeneralManager.GetENLanguage) + ": " & rObjItemCorporateCard.OwnedCompany_Desc + " , "
                    strDesc = strDesc + GeneralManager.GetGlobalResourceObject("Caption", "ItemCorporateCardBank", GeneralManager.GetENLanguage) + ": " & rObjItemCorporateCard.Bank + " , "
                    strDesc = strDesc + GeneralManager.GetGlobalResourceObject("Caption", "ItemCorporateCardCardholderName", GeneralManager.GetENLanguage) + ": " & rObjItemCorporateCard.CardHolder_Name + " , "
                    strDesc = strDesc + GeneralManager.GetGlobalResourceObject("Caption", "ItemCorporateCardCardType", GeneralManager.GetENLanguage) + ": " & rObjItemCorporateCard.Card_Type + " , "
                    strDesc = strDesc + GeneralManager.GetGlobalResourceObject("Caption", "ItemCorporateCardCardNo", GeneralManager.GetENLanguage) + ": " & rObjItemCorporateCard.Card_No_Masked + " , "
                    strDesc = strDesc + GeneralManager.GetGlobalResourceObject("Caption", "ItemCorporateCardExpiryDate", GeneralManager.GetENLanguage) + ": " & CDate(rObjItemCorporateCard.Expiry_Date).ToString("MMM-yyyy")
                    strDesc = strDesc.Replace("'", "\'")

                    HandoverItemDB.UpdateHandoverItemInfo(strDesc, GeneralManager.GetItemCorporateCard, rObjItemCorporateCard.CorporateCard_SysNo, rObjMessage)

                End If

            End If

        Catch ex As SqlException
            trnSQL.Rollback()
            If (ex.Number = 2627 Or ex.Number = 2601) Then
                rObjMessage.MsgCode = "DuplicationRecordItemCorporateCard"
                rObjMessage.MsgType = "W"
            Else
                rObjMessage.MsgCode = "InsertingUpdatingItemCorporateCard"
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

    Public Shared Sub DeleteItemCorporateCard(ByVal rObjItemCorporateCard As ItemCorporateCard, ByRef rObjMessage As MessageObject)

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
            strSQL = strSQL & " Delete From Item_CorporateCard_Head "
            strSQL = strSQL & " Where Company_Code = @company_code and "
            strSQL = strSQL & "       Item_Code    = @item_code "
            '------------------------------------------------------------------------------------------------
            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rObjItemCorporateCard.Company_Code)
            sqlCmd.Parameters.AddWithValue("@item_code", rObjItemCorporateCard.Item_Code)

            sqlCmd.ExecuteNonQuery()

            trnSQL.Commit()

        Catch ex As SqlException
            trnSQL.Rollback()
            rObjMessage.MsgCode = "DeleteItemCorporateCard"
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
