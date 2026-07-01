Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic

Public Class ItemDB

#Region "Private Functions"

    Private Shared Function GetItemTableSortBy(ByVal rStrSort As String) As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section sets sorting setting.                                             ---
        '-----------------------------------------------------------------------------------------

        Select Case rStrSort
            Case "Employee_ID"
                Return "a.Emp_ID"
            Case "Employee_ID DESC"
                Return "a.Emp_ID Desc"
            Case "Pseudo_ID"
                Return "a.Pseudo_ID"
            Case "Pseudo_ID DESC"
                Return "a.Pseudo_ID Desc"
            Case "Joined_Date"
                Return "a.Joined_Date"
            Case "Joined_Date DESC"
                Return "a.Joined_Date Desc"
            Case "Employee_Name DESC"
                Return "a.Emp_Name Desc"
            Case "Status_Desc"
                Return "b.Description"
            Case "Status_Desc DESC"
                Return "b.Description Desc"
            Case "OrgStruct_ShortName"
                Return "c.Short_Name"
            Case "OrgStruct_ShortName DESC"
                Return "c.Short_Name Desc"
            Case Else 'User_Name
                Return "a.Emp_Name"
        End Select

    End Function

    Private Shared Function GetItemCategoryTableSortBy(ByVal rStrSort As String) As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section sets sorting setting.                                             ---
        '-----------------------------------------------------------------------------------------

        Select Case LCase(rStrSort)
            Case "description"
                Return "a.Description"
            Case "description desc"
                Return "a.Description Desc"

            Case Else 'User_Name
                Return "a.Sequence, a.Description"
        End Select

    End Function

    Private Shared Function GetItemCategoriesTableSortBy(ByVal rStrSort As String) As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section sets sorting setting.                                             ---
        '-----------------------------------------------------------------------------------------

        Select Case rStrSort
            Case "Code DESC"
                Return "a.Code DESC"
            Case "Description"
                Return "a.Description"
            Case "Description DESC"
                Return "a.Description Desc"

            Case "Remark_External"
                Return "a.Remark_External"
            Case "Remark_External DESC"
                Return "a.Remark_External Desc"

            Case "Remark_Internal"
                Return "a.Remark_Internal"
            Case "Remark_Internal DESC"
                Return "a.Remark_Internal Desc"

            Case "Provider"
                Return "c.Description"
            Case "Provider DESC"
                Return "c.Description Desc"
            Case "Form"
                Return "d.Description"
            Case "Form DESC"
                Return "d.Description Desc"
            Case "Column"
                Return "e.Description"
            Case "Column DESC"
                Return "e.Description Desc"
            Case "ControlType"
                Return "f.Description"
            Case "ControlType DESC"
                Return "f.Description Desc"

            Case "Sequence"
                Return "a.Sequence"
            Case "Sequence DESC"
                Return "a.Sequence Desc"

            Case "Status"
                Return "a.Status"
            Case "Status DESC"
                Return "a.Status Desc"
            Case Else 'Code
                Return "a.Code"
        End Select

    End Function

    Private Shared Function GetItemsTableSortBy(ByVal rStrSort As String) As String

        '-----------------------------------------------------------------------------------------
        '---  1. This section sets sorting setting.                                             ---
        '-----------------------------------------------------------------------------------------

        Select Case rStrSort
            Case "Code DESC"
                Return "i.Code DESC"
            Case "Description"
                Return "i.Description"
            Case "Description DESC"
                Return "i.Description DESC"
            Case "Remark_External"
                Return "i.Remark_External"
            Case "Remark_External DESC"
                Return "i.Remark_External DESC"
            Case "Remark_Internal"
                Return "i.Remark_Internal"
            Case "Remark_Internal DESC"
                Return "i.Remark_Internal DESC"

            Case "Category_Desc"
                Return "c.Description"
            Case "Category_Desc DESC"
                Return "c.Description DESC"
            Case "Approval_Manager"
                Return "a.Description"
            Case "Approval_Manager DESC"
                Return "a.Description DESC"

            Case "Total_Quantity"
                Return "i.Total_Quantity"
            Case "Total_Quantity DESC"
                Return "i.Total_Quantity Desc"

            Case "Sequence"
                Return "i.Sequence"
            Case "Sequence DESC"
                Return "i.Sequence DESC"

            Case "Status"
                Return "i.Status"
            Case "Status DESC"
                Return "i.Status Desc"
            Case Else 'Code
                Return "i.Code"
        End Select

    End Function


#End Region

#Region "Public Functions (Item)"



    Public Shared Function GetItem(ByVal rStrCompanyCode As String,
                                          ByVal rStrCode As String,
                                          ByRef rObjMessage As MessageObject) As Item

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a master record.                                           ---
        '-----------------------------------------------------------------------------------------

        Dim objItem As Item = Nothing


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
            strSQL = strSQL & "Select *, c.Description as CategoryDesc, HasItemAttachment=  ISNULL((select top 1 1 from Item_Attachment x where x.Item_Code = a.Code ) ,0) "
            strSQL = strSQL & "From   Item_Head as a "
            strSQL = strSQL & "Left  Join Item_CustomDropDown as b on a.Code = b.Code "
            strSQL = strSQL & "Left  Join Master_ItemCategory as c on a.ItemCategory_Code = c.Code  "
            'strSQL = strSQL & "Inner Join User_ItemProvider as g on g.ItemProvider_Code = c.ItemProvider_Code and g.Company_Code = a.Company_Code "
            strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
            strSQL = strSQL & "       (a.Code         = @code)  " 'and "
            'strSQL = strSQL & "       (g.User_ID      = @User_ID ) "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@code", rStrCode)
            sqlCmd.Parameters.AddWithValue("@User_ID", GeneralManager.GetCurrentUserID)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            objItem = New Item()
            While sqlReader.Read()

                objItem.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objItem.Code = sqlReader.GetString(sqlReader.GetOrdinal("Code"))
                objItem.Desc = sqlReader.GetString(sqlReader.GetOrdinal("Description"))

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Remark_External")).Equals(DBNull.Value)) Then
                    objItem.Remark_External = sqlReader.GetString(sqlReader.GetOrdinal("Remark_External"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Remark_Internal")).Equals(DBNull.Value)) Then
                    objItem.Remark_Internal = sqlReader.GetString(sqlReader.GetOrdinal("Remark_Internal"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ItemCategory_Code")).Equals(DBNull.Value)) Then
                    objItem.Category_Code = sqlReader.GetString(sqlReader.GetOrdinal("ItemCategory_Code"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("CategoryDesc")).Equals(DBNull.Value)) Then
                    objItem.Category_Desc = sqlReader.GetString(sqlReader.GetOrdinal("CategoryDesc"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ItemApprovalMgt_Code")).Equals(DBNull.Value)) Then
                    objItem.ItemApprovalMgt_Code = sqlReader.GetString(sqlReader.GetOrdinal("ItemApprovalMgt_Code"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("System_Code")).Equals(DBNull.Value)) Then
                    objItem.System_Code = sqlReader.GetString(sqlReader.GetOrdinal("System_Code"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Total_Quantity")).Equals(DBNull.Value)) Then
                    objItem.Total_Quantity = sqlReader.GetInt32(sqlReader.GetOrdinal("Total_Quantity"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Sequence")).Equals(DBNull.Value)) Then
                    objItem.Sequence = sqlReader.GetInt32(sqlReader.GetOrdinal("Sequence"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Note_Is_Mandatory")).Equals(DBNull.Value)) Then
                    objItem.Note_Is_Manadatory = sqlReader.GetString(sqlReader.GetOrdinal("Note_Is_Mandatory"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Status")).Equals(DBNull.Value)) Then
                    objItem.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
                End If

                objItem.HasItemAttachment = CType(sqlReader.GetInt32(sqlReader.GetOrdinal("HasItemAttachment")), Boolean)

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Custom_Code")).Equals(DBNull.Value)) Then
                    If sqlReader.GetString(sqlReader.GetOrdinal("Custom_Code")) = ItemManager.GetItem_CustomDropDown_Custom_Code_COMPANY Then
                        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Custom_Value")).Equals(DBNull.Value)) Then
                            objItem.ItemCustom_Company_Value = sqlReader.GetString(sqlReader.GetOrdinal("Custom_Value"))
                        End If
                    End If
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Custom_Code")).Equals(DBNull.Value)) Then
                    If sqlReader.GetString(sqlReader.GetOrdinal("Custom_Code")) = ItemManager.GetItem_CustomDropDown_Custom_Code_BANK Then
                        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Custom_Value")).Equals(DBNull.Value)) Then
                            objItem.ItemCustom_Bank_Value = sqlReader.GetString(sqlReader.GetOrdinal("Custom_Value"))
                        End If
                    End If
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Custom_Code")).Equals(DBNull.Value)) Then
                    If sqlReader.GetString(sqlReader.GetOrdinal("Custom_Code")) = ItemManager.GetItem_CustomDropDown_Custom_Code_RIGHTS Then
                        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Custom_Value")).Equals(DBNull.Value)) Then
                            objItem.ItemCustom_Rights_Value = sqlReader.GetString(sqlReader.GetOrdinal("Custom_Value"))
                        End If
                    End If
                End If

                'key
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Custom_Code")).Equals(DBNull.Value)) Then
                    If sqlReader.GetString(sqlReader.GetOrdinal("Custom_Code")) = ItemManager.GetItem_CustomDropDown_Custom_Code_LOCATION Then
                        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Custom_Value")).Equals(DBNull.Value)) Then
                            objItem.ItemCustom_Location_Value = sqlReader.GetString(sqlReader.GetOrdinal("Custom_Value"))
                        End If
                    End If
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Custom_Code")).Equals(DBNull.Value)) Then
                    If sqlReader.GetString(sqlReader.GetOrdinal("Custom_Code")) = ItemManager.GetItem_CustomDropDown_Custom_Code_TYPE Then
                        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Custom_Value")).Equals(DBNull.Value)) Then
                            objItem.ItemCustom_Type_Value = sqlReader.GetString(sqlReader.GetOrdinal("Custom_Value"))
                        End If
                    End If
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Custom_Code")).Equals(DBNull.Value)) Then
                    If sqlReader.GetString(sqlReader.GetOrdinal("Custom_Code")) = ItemManager.GetItem_CustomDropDown_Custom_Code_NAME Then
                        If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Custom_Value")).Equals(DBNull.Value)) Then
                            objItem.ItemCustom_Name_Value = sqlReader.GetString(sqlReader.GetOrdinal("Custom_Value"))
                        End If
                    End If
                End If
                'end key

                objItem.Section_ID = ItemManager.GetMasterItemObjectProperty().Section_ID


            End While
            sqlReader.Close()


        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingMasterItem"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return objItem

    End Function

    Public Shared Function GetItems(ByVal rStrCompanyCode As String, ByVal rstrCode As String, ByVal rstrItemDesc As String,
                                    ByVal rStrItemCategory As String, ByVal rstrStatus As String,
                                    ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of Item) 'ok


        '-----------------------------------------------------------------------------------------
        '---  1. This section binds master records. For Item Category Browse screen.                                           ---
        '-----------------------------------------------------------------------------------------

        Dim objItem As Item
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim lstItem As List(Of Item) = New List(Of Item)
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "SELECT i.*, c.Description as 'ItemCategory_desc', "
            strSQL = strSQL & "       a.Description as 'ApprovalMgt', s.Description as 'StatusDesc', "
            strSQL = strSQL & "        HasItemAttachment =  ISNULL((select top 1 1 from Item_Attachment x where x.Item_Code = i.Code ) ,0) "
            strSQL = strSQL & "From   Item_Head as i "
            strSQL = strSQL & "Left  Join Master_ItemCategory as c on i.ItemCategory_Code = c.Code and i.Company_Code = C.Company_Code "
            strSQL = strSQL & "Left  Join SYS_MasterStatus as s on i.Status = s.Code and i.Company_Code = s.Company_Code and s.Culture_Code = @culture_code "
            strSQL = strSQL & "Left  Join SYS_ItemApprovalMgt as a on i.ItemApprovalMgt_Code = a.Code and i.Company_Code = a.Company_Code and a.Culture_Code = @culture_code "
            strSQL = strSQL & "Inner Join Master_ItemCategory f on f.Code =i.ItemCategory_Code and i.Company_Code = f.Company_Code "
            strSQL = strSQL & "Where  (i.Company_Code       = @company_code) and "
            strSQL = strSQL & "       (i.Code               like @code or @code is null) and "
            strSQL = strSQL & "       (i.Description        like @description or @description is null) and "
            strSQL = strSQL & "       (i.ItemCategory_Code  like @itemCategory_code or @itemCategory_code is null) and "
            strSQL = strSQL & "       (i.Status             = @status or @status is null)  and "
            strSQL = strSQL & "       (f.ItemProvider_Code IN (SELECT ItemProvider_Code FROM User_ItemProvider WHERE User_ID  = @User_ID) OR @User_ID IN (select USER_ID from User_Group WHERE Group_Code = @AllModules))"
            strSQL = strSQL & "Order  By " & ItemDB.GetItemsTableSortBy(rStrSort) & " "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = IIf(rStrCompanyCode Is Nothing, DBNull.Value, rStrCompanyCode)
            sqlCmd.Parameters.Add("@code", SqlDbType.VarChar).Value = IIf(rstrCode Is Nothing, DBNull.Value, "%" & Trim(rstrCode) & "%")
            sqlCmd.Parameters.Add("@description", SqlDbType.NVarChar).Value = IIf(rstrItemDesc Is Nothing, DBNull.Value, "%" & Trim(rstrItemDesc) & "%")
            sqlCmd.Parameters.Add("@itemCategory_code", SqlDbType.VarChar).Value = IIf(rStrItemCategory Is Nothing, DBNull.Value, rStrItemCategory)
            sqlCmd.Parameters.Add("@User_ID", SqlDbType.VarChar).Value = GeneralManager.GetCurrentUserID
            sqlCmd.Parameters.Add("@AllModules", SqlDbType.VarChar).Value = GeneralManager.GetGroupAllModules
            sqlCmd.Parameters.Add("@status", SqlDbType.VarChar).Value = IIf(rstrStatus Is Nothing, DBNull.Value, rstrStatus)
            sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)

            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()

                objItem = New Item()

                objItem.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objItem.Code = sqlReader.GetString(sqlReader.GetOrdinal("Code"))
                objItem.Desc = sqlReader.GetString(sqlReader.GetOrdinal("Description"))
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Remark_External")).Equals(DBNull.Value)) Then
                    objItem.Remark_External = sqlReader.GetString(sqlReader.GetOrdinal("Remark_External"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Remark_Internal")).Equals(DBNull.Value)) Then
                    objItem.Remark_Internal = sqlReader.GetString(sqlReader.GetOrdinal("Remark_Internal"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ItemCategory_Code")).Equals(DBNull.Value)) Then
                    objItem.Category_Code = sqlReader.GetString(sqlReader.GetOrdinal("ItemCategory_Code"))
                End If

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ItemCategory_desc")).Equals(DBNull.Value)) Then
                    objItem.Category_Desc = sqlReader.GetString(sqlReader.GetOrdinal("ItemCategory_desc"))
                End If '

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ItemApprovalMgt_Code")).Equals(DBNull.Value)) Then
                    objItem.ItemApprovalMgt_Code = sqlReader.GetString(sqlReader.GetOrdinal("ItemApprovalMgt_Code"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ApprovalMgt")).Equals(DBNull.Value)) Then
                    objItem.ItemApprovalMgt_Desc = sqlReader.GetString(sqlReader.GetOrdinal("ApprovalMgt"))
                End If

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("System_Code")).Equals(DBNull.Value)) Then
                    objItem.System_Code = sqlReader.GetString(sqlReader.GetOrdinal("System_Code"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Total_Quantity")).Equals(DBNull.Value)) Then
                    objItem.Total_Quantity = sqlReader.GetInt32(sqlReader.GetOrdinal("Total_Quantity"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Sequence")).Equals(DBNull.Value)) Then
                    objItem.Sequence = sqlReader.GetInt32(sqlReader.GetOrdinal("Sequence"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("StatusDesc")).Equals(DBNull.Value)) Then
                    objItem.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("StatusDesc"))
                End If

                objItem.HasItemAttachment = CType(sqlReader.GetInt32(sqlReader.GetOrdinal("HasItemAttachment")), Boolean)


                lstItem.Add(objItem)
            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingItems"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return lstItem

    End Function


    Public Shared Sub InsertUpdateItem(ByVal rObjItem As Item, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section inserts/updates master Item record.                              ---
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

            If (rObjItem.Action = "INSERT") Then 'INSERT
                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Insert Into Item_Head ( "
                strSQL = strSQL & "  Company_Code, "
                strSQL = strSQL & "  Code, "
                strSQL = strSQL & "  Description, "
                strSQL = strSQL & "  Remark_External, "
                strSQL = strSQL & "  Remark_Internal, "
                strSQL = strSQL & "  ItemCategory_Code, "
                strSQL = strSQL & "  ItemApprovalMgt_Code, "
                strSQL = strSQL & "  System_Code, "
                strSQL = strSQL & "  Total_Quantity, "
                strSQL = strSQL & "  Sequence, "
                strSQL = strSQL & "  Status, "
                strSQL = strSQL & "  Created_By, "
                strSQL = strSQL & "  Creation_Date, "
                strSQL = strSQL & "  LastUpdated_By, "
                strSQL = strSQL & "  LastUpdated_Date) "
                strSQL = strSQL & "Values ( "

                strSQL = strSQL & "  @company_code, "
                strSQL = strSQL & "  @code, "
                strSQL = strSQL & "  @description, "
                strSQL = strSQL & "  @remark_external, "
                strSQL = strSQL & "  @remark_internal, "
                strSQL = strSQL & "  @itemcategory_code, "
                strSQL = strSQL & "  @itemapprovalmgt_code, "
                strSQL = strSQL & "  @system_code, "
                strSQL = strSQL & "  @total_quantity, "
                'strSQL = strSQL & "  ( Select IsNull(Max(Sequence) + 1, 1) "
                'strSQL = strSQL & "    From   Item_Head "
                'strSQL = strSQL & "    Where  Company_Code = @company_code), "
                strSQL = strSQL & "  @sequence, "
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
                strSQL = strSQL & "Update Item_Head "
                strSQL = strSQL & "Set    Description          = @description, "
                strSQL = strSQL & "       Remark_External      = @remark_external, "
                strSQL = strSQL & "       Remark_Internal      = @remark_internal, "
                strSQL = strSQL & "       ItemApprovalMgt_Code = @itemapprovalmgt_code, "
                strSQL = strSQL & "       System_Code          = @system_code, "
                strSQL = strSQL & "       Total_Quantity       = @total_quantity, "
                strSQL = strSQL & "       Sequence             = @sequence, "
                'strSQL = strSQL & "      Note_Is_Mandatory    = @note_is_mandatory, "
                strSQL = strSQL & "       Status               = @status, "
                strSQL = strSQL & "       LastUpdated_By       = @lastupdated_by, "
                strSQL = strSQL & "       LastUpdated_Date     = getdate() "
                strSQL = strSQL & "Where  Company_Code         = @company_code and "
                strSQL = strSQL & "       Code                 = @code "

                '------------------------------------------------------------------------------------------------
            End If

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rObjItem.Company_Code)
            sqlCmd.Parameters.AddWithValue("@code", rObjItem.Code)
            sqlCmd.Parameters.AddWithValue("@description", rObjItem.Desc)
            sqlCmd.Parameters.AddWithValue("@remark_external", rObjItem.Remark_External)
            sqlCmd.Parameters.AddWithValue("@remark_internal", rObjItem.Remark_Internal)
            sqlCmd.Parameters.AddWithValue("@itemcategory_code", rObjItem.Category_Code)
            sqlCmd.Parameters.AddWithValue("@itemapprovalmgt_code", rObjItem.ItemApprovalMgt_Code)
            sqlCmd.Parameters.AddWithValue("@system_code", rObjItem.System_Code)
            sqlCmd.Parameters.AddWithValue("@total_quantity", rObjItem.Total_Quantity)
            sqlCmd.Parameters.AddWithValue("@sequence", IIf(rObjItem.Sequence = "0", "999", rObjItem.Sequence))
            sqlCmd.Parameters.AddWithValue("@status", rObjItem.Status)
            sqlCmd.Parameters.AddWithValue("@created_by", rObjItem.Created_By)
            sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjItem.LastUpdated_By)

            sqlCmd.ExecuteNonQuery()

            If rObjItem.Category_Code = ItemManager.Get_Bank_Token_Item_Category Then 'INSERT
                InsertUpdateItemCustomDropDown(rObjItem, ItemManager.GetItem_CustomDropDown_Custom_Code_BANK, rObjItem.ItemCustom_Bank_Value, rObjMessage)
                InsertUpdateItemCustomDropDown(rObjItem, ItemManager.GetItem_CustomDropDown_Custom_Code_COMPANY, rObjItem.ItemCustom_Company_Value, rObjMessage)
                InsertUpdateItemCustomDropDown(rObjItem, ItemManager.GetItem_CustomDropDown_Custom_Code_RIGHTS, rObjItem.ItemCustom_Rights_Value, rObjMessage)
            End If

            If rObjItem.Category_Code = ItemManager.Get_Key_Item_Category Then 'INSERT
                InsertUpdateItemCustomDropDown(rObjItem, ItemManager.GetItem_CustomDropDown_Custom_Code_LOCATION, rObjItem.ItemCustom_Location_Value, rObjMessage)
                InsertUpdateItemCustomDropDown(rObjItem, ItemManager.GetItem_CustomDropDown_Custom_Code_TYPE, rObjItem.ItemCustom_Type_Value, rObjMessage)
                InsertUpdateItemCustomDropDown(rObjItem, ItemManager.GetItem_CustomDropDown_Custom_Code_NAME, rObjItem.ItemCustom_Name_Value, rObjMessage)

            End If

            trnSQL.Commit()

        Catch ex As SqlException
            trnSQL.Rollback()
            If (ex.Number = 2627 Or ex.Number = 2601) Then
                rObjMessage.MsgCode = "DuplicationRecordMasterItem"
                rObjMessage.MsgType = "W"
            Else
                rObjMessage.MsgCode = "InsertingUpdatingMasterItem"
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

    Public Shared Sub DeleteItem(ByVal rObjItem As Item, ByRef rObjMessage As MessageObject)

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
            strSQL = strSQL & " Delete From Item_Head "
            strSQL = strSQL & " Where Company_Code = @company_code and "
            strSQL = strSQL & "       Code         = @code "

            strSQL = strSQL & " Delete From Item_CustomDropDown  "
            strSQL = strSQL & " Where Company_Code = @company_code and "
            strSQL = strSQL & "       Code         = @code "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rObjItem.Company_Code)
            sqlCmd.Parameters.AddWithValue("@code", rObjItem.Code)

            sqlCmd.ExecuteNonQuery()

            trnSQL.Commit()

        Catch ex As SqlException
            trnSQL.Rollback()
            rObjMessage.MsgCode = "DeletingItem"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            trnSQL.Dispose()
            conSQL.Close()
            conSQL.Dispose()
        End Try

    End Sub

    Public Shared Function GetItemCountByItemCategory(ByVal rObjItemCategory As Item, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject) As Boolean
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""
        Dim sqlReader As SqlDataReader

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
            strSQL = strSQL & "SELECT Code From Item_Head "
            strSQL = strSQL & "Where  Company_Code      = @company_code and "
            strSQL = strSQL & "       ItemCategoryCode  = @ItemCategoryCode and "
            strSQL = strSQL & "       status  = @status or @status is null "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rObjItemCategory.Company_Code)
            sqlCmd.Parameters.AddWithValue("@ItemCategoryCode", rObjItemCategory.Category_Code)
            sqlCmd.Parameters.Add("@status", SqlDbType.VarChar).Value = IIf(rStrStatus Is Nothing, DBNull.Value, rStrStatus)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            If sqlReader.Read() Then
                Return True
            Else
                Return False
            End If

        Catch ex As SqlException
            trnSQL.Rollback()
            rObjMessage.MsgCode = "GetItemCountByItemCategory"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            trnSQL.Dispose()
            conSQL.Close()
            conSQL.Dispose()
        End Try

    End Function



    Public Shared Function GetItemForDropdown(ByVal rStrItemCategory_Code As String) As DataSet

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
            strSQL = strSQL & "Select IH.Code, IH.Description  "
            strSQL = strSQL & "From   Item_Head IH   "
            strSQL = strSQL & "       Inner Join Master_ItemCategory a ON a.code= IH.itemcategory_code "
            strSQL = strSQL & "       Inner Join User_ItemProvider as b on b.ItemProvider_Code = a.ItemProvider_Code and b.Company_Code = a.Company_Code "
            strSQL = strSQL & "Where  a.Company_Code = @company_code "
            'strSQL = strSQL & "       AND a.Status = 'A' "
            strSQL = strSQL & "       AND b.User_ID = @User_ID "
            strSQL = strSQL & "       AND (a.Code = @ItemCategory_code OR ISNULL(@ItemCategory_code,'') ='') "
            strSQL = strSQL & "Order  By a.Description ASC "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", GeneralManager.GetCurrentCompanyCode)
            sqlCmd.Parameters.AddWithValue("@User_ID", GeneralManager.GetCurrentUserID)
            sqlCmd.Parameters.AddWithValue("@ItemCategory_code", rStrItemCategory_Code)
            sqlAdapter = New SqlDataAdapter(sqlCmd)
            sqlAdapter.Fill(dtsThis)

        Catch ex As SqlException
            '---
        Catch ex2 As Exception
            '---
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return dtsThis

    End Function



    Public Shared Function GetItemForDropdown_Issued(ByVal rStrItemCategory_Code As String) As DataSet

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
            strSQL = strSQL & " SELECT	DISTINCT  IH.Code ,IH.Description  "
            strSQL = strSQL & " FROM Handover_Item_Head HH"
            strSQL = strSQL & "	  JOIN Handover_Item_Detail HD ON HH.Handover_SysNo = HD.Handover_SysNo "
            strSQL = strSQL & "	  JOIN Item_Head IH ON IH.Code = HD.Item_Code"
            strSQL = strSQL & "	  JOIN Master_ItemCategory IC ON IC.Code = IH.ItemCategory_Code  "
            strSQL = strSQL & "   Join User_ItemProvider as b on b.ItemProvider_Code = IC.ItemProvider_Code and b.Company_Code = IC.Company_Code "
            strSQL = strSQL & " WHERE	HD.HandoverItemDetail_Status = @issued_status"
            strSQL = strSQL & "		AND HH.Status <> @inactive_status "
            strSQL = strSQL & "		AND (IC.Code = @ItemCategory_code OR ISNULL(@ItemCategory_code,'') ='') "
            strSQL = strSQL & "   AND b.User_ID = @User_ID "
            strSQL = strSQL & "	ORDER BY IH.Description "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", GeneralManager.GetCurrentCompanyCode)
            sqlCmd.Parameters.AddWithValue("@issued_status", GeneralManager.GetHandoverItemDetailStatusIssued)
            sqlCmd.Parameters.AddWithValue("@inactive_status", GeneralManager.GetHandoverItemStatusInactive)
            sqlCmd.Parameters.AddWithValue("@ItemCategory_code", IIf(rStrItemCategory_Code Is Nothing, DBNull.Value, rStrItemCategory_Code))
            sqlCmd.Parameters.AddWithValue("@User_ID", GeneralManager.GetCurrentUserID)
            sqlAdapter = New SqlDataAdapter(sqlCmd)
            sqlAdapter.Fill(dtsThis)

        Catch ex As SqlException
            '---
        Catch ex2 As Exception
            '---
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return dtsThis

    End Function

#End Region

#Region "Public Functions (Item Category)"

    Public Shared Function GetItemCategory(ByVal rStrCompanyCode As String,
                                          ByVal rStrCode As String,
                                          ByRef rObjMessage As MessageObject) As Item

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a master record.                                           ---
        '-----------------------------------------------------------------------------------------

        Dim objItemCategory As Item = Nothing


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
            strSQL = strSQL & "From   Master_ItemCategory a "
            strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
            strSQL = strSQL & "       (a.Code         = @code)  and "
            strSQL = strSQL & "       (a.ItemProvider_Code IN (SELECT ItemProvider_Code FROM User_ItemProvider WHERE User_ID  = @User_ID) OR @User_ID IN (select USER_ID from User_Group WHERE Group_Code = @AllModules))    "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@code", rStrCode)
            sqlCmd.Parameters.AddWithValue("@User_ID", GeneralManager.GetCurrentUserID)
            sqlCmd.Parameters.Add("@AllModules", SqlDbType.VarChar).Value = GeneralManager.GetGroupAllModules
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objItemCategory = New Item()
                objItemCategory.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objItemCategory.Category_Code = sqlReader.GetString(sqlReader.GetOrdinal("Code"))
                objItemCategory.Category_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Description"))

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Description_Local")).Equals(DBNull.Value)) Then
                    objItemCategory.Category_Desc_Local = sqlReader.GetString(sqlReader.GetOrdinal("Description_Local"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Remark_External")).Equals(DBNull.Value)) Then
                    objItemCategory.Category_Remark_External = sqlReader.GetString(sqlReader.GetOrdinal("Remark_External"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Remark_Internal")).Equals(DBNull.Value)) Then
                    objItemCategory.Category_Remark_Internal = sqlReader.GetString(sqlReader.GetOrdinal("Remark_Internal"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ItemProvider_Code")).Equals(DBNull.Value)) Then
                    objItemCategory.ItemProvider_Code = sqlReader.GetString(sqlReader.GetOrdinal("ItemProvider_Code"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ItemForm_Code")).Equals(DBNull.Value)) Then
                    objItemCategory.ItemForm_Code = sqlReader.GetString(sqlReader.GetOrdinal("ItemForm_Code"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ItemColumn_Code")).Equals(DBNull.Value)) Then
                    objItemCategory.ItemColumn_Code = sqlReader.GetString(sqlReader.GetOrdinal("ItemColumn_Code"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ControlType_Code")).Equals(DBNull.Value)) Then
                    objItemCategory.ControlType_Code = sqlReader.GetString(sqlReader.GetOrdinal("ControlType_Code"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ItemRequest_Filter")).Equals(DBNull.Value)) Then
                    objItemCategory.RequestFilter_Code = sqlReader.GetString(sqlReader.GetOrdinal("ItemRequest_Filter"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Sequence")).Equals(DBNull.Value)) Then
                    objItemCategory.Sequence = sqlReader.GetInt32(sqlReader.GetOrdinal("Sequence"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Status")).Equals(DBNull.Value)) Then
                    objItemCategory.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
                End If
                objItemCategory.Section_ID = ItemManager.GetMasterItemCategoryObjectProperty().Section_ID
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

        Return objItemCategory

    End Function

    Public Shared Function GetItemCategoryByItem(ByVal rStrCompanyCode As String,
                                          ByVal rStrItemCode As String,
                                          ByRef rObjMessage As MessageObject) As Item

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds a master record.                                           ---
        '-----------------------------------------------------------------------------------------

        Dim objItemCategory As Item = Nothing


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
            strSQL = <string>
                SELECT DISTINCT IC.* 
                FROM Master_ItemCategory ic
                JOIN Item_Head ih ON ic.Company_Code = ih.Company_Code AND ih.ItemCategory_Code = ic.Code 
                WHERE ih.Company_Code = @Company_Code
		                AND (ih.Code  = @Item_Code)
               </string>
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@Item_Code", rStrItemCode)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objItemCategory = New Item()
                objItemCategory.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objItemCategory.Category_Code = sqlReader.GetString(sqlReader.GetOrdinal("Code"))
                objItemCategory.Category_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Description"))

                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Description_Local")).Equals(DBNull.Value)) Then
                    objItemCategory.Category_Desc_Local = sqlReader.GetString(sqlReader.GetOrdinal("Description_Local"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Remark_External")).Equals(DBNull.Value)) Then
                    objItemCategory.Category_Remark_External = sqlReader.GetString(sqlReader.GetOrdinal("Remark_External"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Remark_Internal")).Equals(DBNull.Value)) Then
                    objItemCategory.Category_Remark_Internal = sqlReader.GetString(sqlReader.GetOrdinal("Remark_Internal"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ItemProvider_Code")).Equals(DBNull.Value)) Then
                    objItemCategory.ItemProvider_Code = sqlReader.GetString(sqlReader.GetOrdinal("ItemProvider_Code"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ItemForm_Code")).Equals(DBNull.Value)) Then
                    objItemCategory.ItemForm_Code = sqlReader.GetString(sqlReader.GetOrdinal("ItemForm_Code"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ItemColumn_Code")).Equals(DBNull.Value)) Then
                    objItemCategory.ItemColumn_Code = sqlReader.GetString(sqlReader.GetOrdinal("ItemColumn_Code"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ControlType_Code")).Equals(DBNull.Value)) Then
                    objItemCategory.ControlType_Code = sqlReader.GetString(sqlReader.GetOrdinal("ControlType_Code"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ItemRequest_Filter")).Equals(DBNull.Value)) Then
                    objItemCategory.RequestFilter_Code = sqlReader.GetString(sqlReader.GetOrdinal("ItemRequest_Filter"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Sequence")).Equals(DBNull.Value)) Then
                    objItemCategory.Sequence = sqlReader.GetInt32(sqlReader.GetOrdinal("Sequence"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Status")).Equals(DBNull.Value)) Then
                    objItemCategory.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
                End If
                objItemCategory.Section_ID = ItemManager.GetMasterItemCategoryObjectProperty().Section_ID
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

        Return objItemCategory

    End Function

    Public Shared Function GetItemCategoriesForDropdown() As DataSet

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
            strSQL = strSQL & "Select Code, Description "
            strSQL = strSQL & "From   Master_ItemCategory a "
            strSQL = strSQL & "Where  a.Company_Code = @company_code "
            strSQL = strSQL & "       AND a.Status = 'A' "
            strSQL = strSQL & "       AND (a.ItemProvider_Code IN (SELECT ItemProvider_Code FROM User_ItemProvider WHERE User_ID  = @User_ID) OR @User_ID IN (select USER_ID from User_Group WHERE Group_Code = @AllModules))"
            strSQL = strSQL & "Order  By a.Description ASC "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", GeneralManager.GetCurrentCompanyCode)
            sqlCmd.Parameters.AddWithValue("@User_ID", GeneralManager.GetCurrentUserID)
            sqlCmd.Parameters.Add("@AllModules", SqlDbType.VarChar).Value = GeneralManager.GetGroupAllModules
            sqlAdapter = New SqlDataAdapter(sqlCmd)
            sqlAdapter.Fill(dtsThis)

        Catch ex As SqlException
            '---
        Catch ex2 As Exception
            '---
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return dtsThis

    End Function


    Public Shared Function GetItemCategoriesForDropdown_Issued() As DataSet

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

            strSQL = strSQL & " SELECT DISTINCT IC.Code, IC.Description    "
            strSQL = strSQL & " FROM Handover_Item_Head HH"
            strSQL = strSQL & "	  JOIN Handover_Item_Detail HD ON HH.Handover_SysNo = HD.Handover_SysNo "
            strSQL = strSQL & "	  JOIN Item_Head IH ON IH.Code = HD.Item_Code "
            strSQL = strSQL & "	  JOIN Master_ItemCategory IC ON IC.Code = IH.ItemCategory_Code "
            strSQL = strSQL & "   Join User_ItemProvider as b on b.ItemProvider_Code = IC.ItemProvider_Code and b.Company_Code = IC.Company_Code "
            strSQL = strSQL & " WHERE	HD.HandoverItemDetail_Status  =  @issued_status "
            strSQL = strSQL & "		    AND HH.company_code           =  @company_code "
            strSQL = strSQL & "		    AND HH.Status                 <> @inactive_status "
            strSQL = strSQL & "       AND b.User_ID = @User_ID "
            strSQL = strSQL & " Order  By IC.Description ASC"
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", GeneralManager.GetCurrentCompanyCode)
            sqlCmd.Parameters.AddWithValue("@issued_status", GeneralManager.GetHandoverItemDetailStatusIssued)
            sqlCmd.Parameters.AddWithValue("@inactive_status", GeneralManager.GetHandoverItemStatusInactive)
            sqlCmd.Parameters.AddWithValue("@User_ID", GeneralManager.GetCurrentUserID)
            sqlAdapter = New SqlDataAdapter(sqlCmd)
            sqlAdapter.Fill(dtsThis)

        Catch ex As SqlException
            '---
        Catch ex2 As Exception
            '---
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return dtsThis

    End Function

    Public Shared Function GetItemCategoriesForRequest(ByVal rStrCompanyCode As String, ByVal rStrItemProviderCode As String,
                                             ByVal rStrItemColumnCode As String, ByVal rStrRequestSysNo As String,
                                             rLstFilter As List(Of String),
                                             ByRef rObjMessage As MessageObject,
                                             ByVal rStrSort As String) As List(Of Item) 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds master records.                                            ---
        '-----------------------------------------------------------------------------------------

        Dim objItemCategory As Item
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim lstItemCategory As List(Of Item) = New List(Of Item)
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
            strSQL = strSQL & "Select a.* "
            strSQL = strSQL & "From   Master_ItemCategory as a "
            strSQL = strSQL & "Where  (a.Company_Code       = @company_code) and "
            strSQL = strSQL & "       (a.ItemProvider_Code  = @itemprovider_code or @itemprovider_code is null) and "
            strSQL = strSQL & "       (a.ItemColumn_Code    = @itemcolumn_code or @itemcolumn_code is null) and "
            If rLstFilter.Count > 0 Then
                strSQL = strSQL & "     (a.ItemRequest_Filter in (" & strFilter & ") or a.ItemRequest_Filter = @common_item or a.ItemRequest_Filter is null ) and "
            End If
            strSQL = strSQL & "       ((a.Status             = @status) or a.Code in (select y.itemcategory_code from request_item_detail x join item_head y on x.company_code = y.company_code and x.item_code=y.code and x.request_sysno=isnull(@request_sysno,'')))"

            strSQL = strSQL & "Order  By " & ItemDB.GetItemCategoryTableSortBy(rStrSort) & " "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = IIf(rStrCompanyCode Is Nothing, DBNull.Value, rStrCompanyCode)
            sqlCmd.Parameters.Add("@itemprovider_code", SqlDbType.VarChar).Value = IIf(rStrItemProviderCode Is Nothing, DBNull.Value, rStrItemProviderCode)
            sqlCmd.Parameters.Add("@itemcolumn_code", SqlDbType.VarChar).Value = IIf(rStrItemColumnCode Is Nothing, DBNull.Value, rStrItemColumnCode)
            sqlCmd.Parameters.Add("@status", SqlDbType.VarChar).Value = GeneralManager.GetStatusActive
            sqlCmd.Parameters.Add("@request_sysno", SqlDbType.VarChar).Value = IIf(rStrRequestSysNo Is Nothing, DBNull.Value, rStrRequestSysNo)
            sqlCmd.Parameters.Add("@common_item", SqlDbType.VarChar).Value = GeneralManager.GetItemFilterCommon
            If rLstFilter.Count > 0 Then
                For i = 0 To rLstFilter.Count - 1
                    sqlCmd.Parameters.Add("@filter" & i, SqlDbType.VarChar).Value = rLstFilter.Item(i)
                Next

            End If

            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objItemCategory = New Item()
                objItemCategory.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objItemCategory.Category_Code = sqlReader.GetString(sqlReader.GetOrdinal("Code"))
                objItemCategory.Category_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Description"))
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Description_Local")).Equals(DBNull.Value)) Then
                    objItemCategory.Category_Desc_Local = sqlReader.GetString(sqlReader.GetOrdinal("Description_Local"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Remark_External")).Equals(DBNull.Value)) Then
                    objItemCategory.Category_Remark_External = sqlReader.GetString(sqlReader.GetOrdinal("Remark_External"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Remark_Internal")).Equals(DBNull.Value)) Then
                    objItemCategory.Category_Remark_Internal = sqlReader.GetString(sqlReader.GetOrdinal("Remark_Internal"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ItemProvider_Code")).Equals(DBNull.Value)) Then
                    objItemCategory.ItemProvider_Code = sqlReader.GetString(sqlReader.GetOrdinal("ItemProvider_Code"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ItemForm_Code")).Equals(DBNull.Value)) Then
                    objItemCategory.ItemForm_Code = sqlReader.GetString(sqlReader.GetOrdinal("ItemForm_Code"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ItemColumn_Code")).Equals(DBNull.Value)) Then
                    objItemCategory.ItemColumn_Code = sqlReader.GetString(sqlReader.GetOrdinal("ItemColumn_Code"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ControlType_Code")).Equals(DBNull.Value)) Then
                    objItemCategory.ControlType_Code = sqlReader.GetString(sqlReader.GetOrdinal("ControlType_Code"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Sequence")).Equals(DBNull.Value)) Then
                    objItemCategory.Sequence = sqlReader.GetInt32(sqlReader.GetOrdinal("Sequence"))
                End If
                lstItemCategory.Add(objItemCategory)
            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingItemCategories"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return lstItemCategory

    End Function

    Public Shared Function GetItemCategories(ByVal rStrCompanyCode As String, ByVal rstrCode As String, ByVal rstrItemDesc As String, ByVal rStrItemProviderCode As String,
                                             ByVal rStrItemFormCode As String, ByVal rStrItemColumnCode As String, ByVal rstrControlTypeCode As String,
                                             ByVal rstrStatus As String, ByRef rObjMessage As MessageObject,
                                             ByVal rStrSort As String, ByVal rstrUserID As String) As List(Of Item) 'ok

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds master records. For Item Category Browse screen.                                           ---
        '-----------------------------------------------------------------------------------------

        Dim objItemCategory As Item
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim lstItemCategory As List(Of Item) = New List(Of Item)
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL



            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select a.Company_Code, a.Code, a.Description, a.Remark_External, a.Remark_Internal, "
            strSQL = strSQL & "       a.ItemProvider_Code, a.ItemForm_Code, "
            strSQL = strSQL & "       a.ItemColumn_Code, a.ControlType_Code, a.Sequence, a.Status, "
            strSQL = strSQL & "       b.Description as 'StatusDesc', c.Description as 'Provider', "
            strSQL = strSQL & "       d.Description as 'Form', e.Description as 'Column', "
            strSQL = strSQL & "       f.Description as 'ControlType', a.ItemRequest_Filter  "
            strSQL = strSQL & "From   Master_ItemCategory as a "
            strSQL = strSQL & "Left Join SYS_MasterStatus as b on a.Status = b.Code and a.Company_Code = b.Company_Code and b.Culture_Code = @culture_code "
            strSQL = strSQL & "Left Join SYS_ItemProvider as c on a.ItemProvider_Code = c.Code and  a.Company_Code = c.Company_Code and c.Culture_Code = @culture_code "
            strSQL = strSQL & "Left Join SYS_ItemForm as d on a.ItemForm_Code = d.Code and a.Company_Code = d.Company_Code and d.Culture_Code = @culture_code "
            strSQL = strSQL & "Left Join SYS_ItemColumn as e on a.ItemColumn_Code = e.Code and a.Company_Code = e.Company_Code and e.Culture_Code = @culture_code "
            strSQL = strSQL & "Left Join SYS_ControlType as f on a.ControlType_Code = f.Code and a.Company_Code = e.Company_Code and f.Culture_Code = @culture_code "
            strSQL = strSQL & "Inner Join User_ItemProvider as g on g.ItemProvider_Code = a.ItemProvider_Code and g.Company_Code = a.Company_Code "
            strSQL = strSQL & "Where  (a.Company_Code       = @company_code) and "
            strSQL = strSQL & "       (a.Code               like @code or @code is null) and "
            strSQL = strSQL & "       (a.Description        like @description or @description is null) and "
            strSQL = strSQL & "       (a.ItemProvider_Code  like @itemprovider_code or @itemprovider_code is null) and "
            strSQL = strSQL & "       (a.ItemForm_Code      like @itemform_code or @itemform_code is null) and "
            strSQL = strSQL & "       (a.ItemColumn_Code    like @itemcolumn_code or @itemcolumn_code is null) and "
            strSQL = strSQL & "       (a.ControlType_Code   like @controlType_code or @controlType_code is null) and "
            strSQL = strSQL & "       (a.Status             = @status or @status is null) and "
            strSQL = strSQL & "       (g.User_ID            = @User_ID) "

            strSQL = strSQL & "Order  By " & ItemDB.GetItemCategoriesTableSortBy(rStrSort) & " "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = IIf(rStrCompanyCode Is Nothing, DBNull.Value, rStrCompanyCode)
            sqlCmd.Parameters.Add("@code", SqlDbType.VarChar).Value = IIf(rstrCode Is Nothing, DBNull.Value, "%" & Trim(rstrCode) & "%")
            sqlCmd.Parameters.Add("@description", SqlDbType.NVarChar).Value = IIf(rstrItemDesc Is Nothing, DBNull.Value, "%" & Trim(rstrItemDesc) & "%")
            sqlCmd.Parameters.Add("@itemprovider_code", SqlDbType.VarChar).Value = IIf(rStrItemProviderCode Is Nothing, DBNull.Value, rStrItemProviderCode)
            sqlCmd.Parameters.Add("@itemform_code", SqlDbType.VarChar).Value = IIf(rStrItemFormCode Is Nothing, DBNull.Value, rStrItemFormCode)
            sqlCmd.Parameters.Add("@itemcolumn_code", SqlDbType.VarChar).Value = IIf(rStrItemColumnCode Is Nothing, DBNull.Value, rStrItemColumnCode)
            sqlCmd.Parameters.Add("@controlType_code", SqlDbType.VarChar).Value = IIf(rstrControlTypeCode Is Nothing, DBNull.Value, rstrControlTypeCode)
            sqlCmd.Parameters.Add("@status", SqlDbType.VarChar).Value = IIf(rstrStatus Is Nothing, DBNull.Value, rstrStatus)
            sqlCmd.Parameters.Add("@User_ID", SqlDbType.VarChar).Value = IIf(rstrUserID Is Nothing, DBNull.Value, rstrUserID)
            sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)

            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()

                objItemCategory = New Item()

                objItemCategory.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objItemCategory.Category_Code = sqlReader.GetString(sqlReader.GetOrdinal("Code"))
                objItemCategory.Category_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Description"))
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Remark_External")).Equals(DBNull.Value)) Then
                    objItemCategory.Category_Remark_External = sqlReader.GetString(sqlReader.GetOrdinal("Remark_External"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Remark_Internal")).Equals(DBNull.Value)) Then
                    objItemCategory.Category_Remark_Internal = sqlReader.GetString(sqlReader.GetOrdinal("Remark_Internal"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ItemProvider_Code")).Equals(DBNull.Value)) Then
                    objItemCategory.ItemProvider_Code = sqlReader.GetString(sqlReader.GetOrdinal("ItemProvider_Code"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ItemForm_Code")).Equals(DBNull.Value)) Then
                    objItemCategory.ItemForm_Code = sqlReader.GetString(sqlReader.GetOrdinal("ItemForm_Code"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ItemColumn_Code")).Equals(DBNull.Value)) Then
                    objItemCategory.ItemColumn_Code = sqlReader.GetString(sqlReader.GetOrdinal("ItemColumn_Code"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ControlType_Code")).Equals(DBNull.Value)) Then
                    objItemCategory.ControlType_Code = sqlReader.GetString(sqlReader.GetOrdinal("ControlType_Code"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Provider")).Equals(DBNull.Value)) Then
                    objItemCategory.ItemProvider_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Provider"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Form")).Equals(DBNull.Value)) Then
                    objItemCategory.ItemForm_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Form"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Column")).Equals(DBNull.Value)) Then
                    objItemCategory.ItemColumn_Desc = sqlReader.GetString(sqlReader.GetOrdinal("Column"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ControlType")).Equals(DBNull.Value)) Then
                    objItemCategory.ControlType_Desc = sqlReader.GetString(sqlReader.GetOrdinal("ControlType"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Sequence")).Equals(DBNull.Value)) Then
                    objItemCategory.Sequence = sqlReader.GetInt32(sqlReader.GetOrdinal("Sequence"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("Status")).Equals(DBNull.Value)) Then
                    objItemCategory.Status = sqlReader.GetString(sqlReader.GetOrdinal("Status"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("StatusDesc")).Equals(DBNull.Value)) Then
                    objItemCategory.Status_Desc = sqlReader.GetString(sqlReader.GetOrdinal("StatusDesc"))
                End If
                If Not (sqlReader.GetValue(sqlReader.GetOrdinal("ItemRequest_Filter")).Equals(DBNull.Value)) Then
                    objItemCategory.RequestFilter_Code = sqlReader.GetString(sqlReader.GetOrdinal("ItemRequest_Filter"))
                End If

                lstItemCategory.Add(objItemCategory)
            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingItemCategories"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return lstItemCategory

    End Function

    Public Shared Sub InsertUpdateItemCategory(ByVal rObjItemCategory As Item, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section inserts/updates master Item Category record.                             ---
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

            If (rObjItemCategory.Action = "INSERT") Then 'INSERT
                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & "Insert Into Master_ItemCategory ( "
                strSQL = strSQL & "  Company_Code, "
                strSQL = strSQL & "  Code, "
                strSQL = strSQL & "  Description, "
                strSQL = strSQL & "  Description_Local, "
                strSQL = strSQL & "  Remark_External, "
                strSQL = strSQL & "  Remark_Internal, "
                strSQL = strSQL & "  ItemProvider_Code, "
                strSQL = strSQL & "  ItemForm_Code, "
                strSQL = strSQL & "  ItemColumn_Code, "
                strSQL = strSQL & "  ControlType_Code, "
                strSQL = strSQL & "  ItemRequest_Filter, "
                strSQL = strSQL & "  Sequence, "
                strSQL = strSQL & "  Status, "
                strSQL = strSQL & "  Created_By, "
                strSQL = strSQL & "  Creation_Date, "
                strSQL = strSQL & "  LastUpdated_By, "
                strSQL = strSQL & "  LastUpdated_Date) "
                strSQL = strSQL & "Values ( "
                strSQL = strSQL & "  @company_code, "
                strSQL = strSQL & "  @code, "
                strSQL = strSQL & "  @description, "
                strSQL = strSQL & "  @description_local, "
                strSQL = strSQL & "  @remark_external, "
                strSQL = strSQL & "  @remark_internal, "
                strSQL = strSQL & "  @itemprovider_code, "
                strSQL = strSQL & "  @itemform_code, "
                strSQL = strSQL & "  @itemcolumn_code, "
                strSQL = strSQL & "  @controltype_code, "
                strSQL = strSQL & "  @itemrequest_filter,"
                'strSQL = strSQL & "  @sequence, "
                strSQL = strSQL & "  ( Select IsNull(Max(Sequence) + 1, 1) "
                strSQL = strSQL & "    From   Master_ItemCategory "
                strSQL = strSQL & "    Where  Company_Code = @company_code), "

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
                strSQL = strSQL & "Update Master_ItemCategory "
                strSQL = strSQL & "Set    Description       = @description, "
                strSQL = strSQL & "       Description_Local = @description_local, "
                strSQL = strSQL & "       Remark_External   = @remark_external, "
                strSQL = strSQL & "       Remark_Internal   = @remark_internal, "
                strSQL = strSQL & "       ItemProvider_Code = @itemprovider_code, "
                strSQL = strSQL & "       ItemForm_Code     = @itemform_code, "
                strSQL = strSQL & "       ItemColumn_Code   = @itemcolumn_code, "
                strSQL = strSQL & "       ControlType_Code  = @controltype_code, "
                strSQL = strSQL & "       ItemRequest_Filter= @itemrequest_filter, "
                strSQL = strSQL & "       Sequence          = @sequence, "
                strSQL = strSQL & "       Status            = @status, "
                strSQL = strSQL & "       LastUpdated_By    = @lastupdated_by, "
                strSQL = strSQL & "       LastUpdated_Date  = getdate() "
                strSQL = strSQL & "Where  Company_Code      = @company_code and "
                strSQL = strSQL & "       Code              = @code "
                '------------------------------------------------------------------------------------------------
            End If

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rObjItemCategory.Company_Code)
            sqlCmd.Parameters.AddWithValue("@code", rObjItemCategory.Category_Code)
            sqlCmd.Parameters.AddWithValue("@description", rObjItemCategory.Category_Desc)
            sqlCmd.Parameters.AddWithValue("@description_local", rObjItemCategory.Category_Desc_Local)
            sqlCmd.Parameters.AddWithValue("@remark_external", rObjItemCategory.Category_Remark_External)
            sqlCmd.Parameters.AddWithValue("@remark_internal", rObjItemCategory.Category_Remark_Internal)
            sqlCmd.Parameters.AddWithValue("@itemprovider_code", rObjItemCategory.ItemProvider_Code)
            sqlCmd.Parameters.AddWithValue("@itemform_code", rObjItemCategory.ItemForm_Code)
            sqlCmd.Parameters.AddWithValue("@itemcolumn_code", rObjItemCategory.ItemColumn_Code)
            sqlCmd.Parameters.AddWithValue("@controltype_code", rObjItemCategory.ControlType_Code)
            sqlCmd.Parameters.AddWithValue("@itemrequest_filter", rObjItemCategory.RequestFilter_Code)
            sqlCmd.Parameters.AddWithValue("@sequence", rObjItemCategory.Sequence)
            sqlCmd.Parameters.AddWithValue("@status", rObjItemCategory.Status)
            sqlCmd.Parameters.AddWithValue("@created_by", rObjItemCategory.Created_By)
            sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjItemCategory.LastUpdated_By)

            sqlCmd.ExecuteNonQuery()
            trnSQL.Commit()

        Catch ex As SqlException
            trnSQL.Rollback()
            If (ex.Number = 2627 Or ex.Number = 2601) Then
                rObjMessage.MsgCode = "DuplicationRecordMasterItemCategory"
                rObjMessage.MsgType = "W"
            Else
                rObjMessage.MsgCode = "InsertingUpdatingMasterItemCategory"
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


    Public Shared Sub DeleteItemCategory(ByVal rObjItemCategory As Item, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section deletes master record.                                           ---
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
            strSQL = strSQL & "Delete From Master_ItemCategory "
            strSQL = strSQL & "Where  Company_Code = @company_code and "
            strSQL = strSQL & "       Code         = @code "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rObjItemCategory.Company_Code)
            sqlCmd.Parameters.AddWithValue("@code", rObjItemCategory.Category_Code)
            sqlCmd.ExecuteNonQuery()

            trnSQL.Commit()

        Catch ex As SqlException
            trnSQL.Rollback()
            rObjMessage.MsgCode = "DeletingItemCategory"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            trnSQL.Dispose()
            conSQL.Close()
            conSQL.Dispose()
        End Try

    End Sub

    Public Shared Function GetMasterItemCategoryCreationLastUpdated(ByVal rStrCompanyCode As String, ByVal rStrCode As String, ByRef rObjMessage As MessageObject) As Item

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds master audit information.                                  ---
        '-----------------------------------------------------------------------------------------

        Dim objMasterItemCategory As Item = Nothing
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
            strSQL = strSQL & "From   Master_ItemCategory as a "
            strSQL = strSQL & "         Left Join User_Head as b on a.Created_By     = b.User_ID and a.Company_code = b.Company_Code "
            strSQL = strSQL & "         Left Join User_Head as c on a.LastUpdated_By = c.User_ID and a.Company_code = c.Company_Code "
            strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
            strSQL = strSQL & "       (a.Code = @code) "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@code", rStrCode)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objMasterItemCategory = New Item()
                objMasterItemCategory.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
                objMasterItemCategory.Creation_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date"))
                objMasterItemCategory.LastUpdated_By = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
                objMasterItemCategory.LastUpdated_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("LastUpdated_Date"))

                If (sqlReader.GetValue(sqlReader.GetOrdinal("xCreation_By_Name")).Equals(DBNull.Value)) Then
                    objMasterItemCategory.Created_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
                Else
                    objMasterItemCategory.Created_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("xCreation_By_Name"))
                End If

                If (sqlReader.GetValue(sqlReader.GetOrdinal("xLastUpdated_By_Name")).Equals(DBNull.Value)) Then
                    objMasterItemCategory.LastUpdated_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
                Else
                    objMasterItemCategory.LastUpdated_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("xLastUpdated_By_Name"))
                End If

            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingMasterItemCategoryCreationLastUpdated"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return objMasterItemCategory

    End Function

    Public Shared Function GetMasterItemCreationLastUpdated(ByVal rStrCompanyCode As String, ByVal rStrCode As String, ByRef rObjMessage As MessageObject) As Item

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds master audit information.                                  ---
        '-----------------------------------------------------------------------------------------

        Dim objMasterItem As Item = Nothing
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
            strSQL = strSQL & "From   Item_Head as a "
            strSQL = strSQL & "         Left Join User_Head as b on a.Created_By     = b.User_ID and a.Company_code = b.Company_Code "
            strSQL = strSQL & "         Left Join User_Head as c on a.LastUpdated_By = c.User_ID and a.Company_code = c.Company_Code "
            strSQL = strSQL & "Where  (a.Company_Code = @company_code) and "
            strSQL = strSQL & "       (a.Code = @code) "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@code", rStrCode)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objMasterItem = New Item()
                objMasterItem.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
                objMasterItem.Creation_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date"))
                objMasterItem.LastUpdated_By = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
                objMasterItem.LastUpdated_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("LastUpdated_Date"))

                If (sqlReader.GetValue(sqlReader.GetOrdinal("xCreation_By_Name")).Equals(DBNull.Value)) Then
                    objMasterItem.Created_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
                Else
                    objMasterItem.Created_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("xCreation_By_Name"))
                End If

                If (sqlReader.GetValue(sqlReader.GetOrdinal("xLastUpdated_By_Name")).Equals(DBNull.Value)) Then
                    objMasterItem.LastUpdated_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
                Else
                    objMasterItem.LastUpdated_By_Name = sqlReader.GetString(sqlReader.GetOrdinal("xLastUpdated_By_Name"))
                End If

            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingMasterItemCreationLastUpdated"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return objMasterItem

    End Function



#End Region

#Region "Public Functions (Item Custom)"

    Public Shared Function GetItemValueDropDownList(ByVal rStrCompanyCode As String, ByVal rStrItemCode As String, ByVal rStrCustomCode As String, ByRef rObjMessage As MessageObject) As DataSet

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds Group Company list information.                                   ---
        '-----------------------------------------------------------------------------------------

        Dim dtsThis As DataSet = New DataSet
        Dim sqlAdapter As SqlDataAdapter
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""
        Dim strMasterTableName As String = ""
        Dim sqlReader As SqlDataReader
        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select a.* "
            strSQL = strSQL & "From   SYS_ItemCategoryCustomDropDown as a "
            strSQL = strSQL & "Where  (a.Company_Code   = @company_code) and "
            strSQL = strSQL & "       (a.Code           = @code or @code is null) and "
            strSQL = strSQL & "       (a.Custom_Code    = @custom_code or @custom_code is null) and "
            strSQL = strSQL & "       Culture_Code = @culture_code "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = IIf(rStrCompanyCode Is Nothing, DBNull.Value, rStrCompanyCode)
            sqlCmd.Parameters.Add("@code", SqlDbType.VarChar).Value = IIf(rStrItemCode Is Nothing, DBNull.Value, rStrItemCode)
            sqlCmd.Parameters.Add("@custom_code", SqlDbType.VarChar).Value = IIf(rStrCustomCode Is Nothing, DBNull.Value, rStrCustomCode)
            sqlCmd.Parameters.AddWithValue("@culture_code", GeneralManager.GetUserCulture)

            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()

                strMasterTableName = sqlReader.GetString(sqlReader.GetOrdinal("Custom_Table"))

            End While
            sqlReader.Close()

            '------------------------------------------------------------------------------------------------
            strSQL = ""
            strSQL = strSQL & "Select a.Code, a.Description "
            strSQL = strSQL & "From   " & strMasterTableName & " a "
            strSQL = strSQL & "WHERE  a.Company_Code = @company_code "
            strSQL = strSQL & "Order  By a.Description "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = IIf(rStrCompanyCode Is Nothing, DBNull.Value, rStrCompanyCode)

            sqlAdapter = New SqlDataAdapter(sqlCmd)

            sqlAdapter.Fill(dtsThis)

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingMasterList"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return dtsThis

    End Function

    Public Shared Function GetItemCustomDropDownList(ByVal rStrCompanyCode As String, ByVal rStrCustomCodeSelection As String,
                                                     ByVal rStrCustomCodeFilter1 As String, ByVal rStrCustomValueFilter1 As String,
                                                     ByVal rStrCustomCodeFilter2 As String, ByVal rStrCustomValueFilter2 As String,
                                                     ByRef rObjMessage As MessageObject) As DataSet

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds Group Company list information.                                   ---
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
            strSQL = strSQL & "Select Distinct a.Company_Code, a.Custom_Code, a.Custom_Value,b.Description "
            strSQL = strSQL & "From   Item_CustomDropDown a "
            If rStrCustomCodeSelection = "LOC" Then
                strSQL = strSQL & "left join Master_CustomKeyLocation as b on a.Custom_Value=b.Code "
            ElseIf rStrCustomCodeSelection = "NAME" Then
                strSQL = strSQL & "left join Master_CustomKeyName as b on a.Custom_Value=b.Code "
            ElseIf rStrCustomCodeSelection = "TYPE" Then
                strSQL = strSQL & "left join Master_CustomKeyType as b on a.Custom_Value=b.Code "
            ElseIf rStrCustomCodeSelection = "BANK" Then
                strSQL = strSQL & "left join Master_CustomCorpSecBank as b on a.Custom_Value=b.Code "
            ElseIf rStrCustomCodeSelection = "COMPANY" Then
                strSQL = strSQL & "left join Master_CustomCorpSecCompany as b on a.Custom_Value=b.Code "
            ElseIf rStrCustomCodeSelection = "RIGHTS" Then
                strSQL = strSQL & "left join Master_CustomCorpSecTokenRight as b on a.Custom_Value=b.Code "
            End If
            strSQL = strSQL & "WHERE  a.Company_Code = @company_code and "
            If rStrCustomCodeFilter1 <> "" And rStrCustomCodeFilter1 IsNot Nothing Then
                strSQL = strSQL & "    a.Code in ( Select Code from Item_CustomDropDown "
                strSQL = strSQL & "    where Custom_Code = @custom_code_filter1 "
                strSQL = strSQL & "    and Custom_Value = @custom_value_filter1 ) and "
            End If
            If rStrCustomCodeFilter2 <> "" And rStrCustomCodeFilter2 IsNot Nothing Then
                strSQL = strSQL & "    a.Code in ( Select Code from Item_CustomDropDown "
                strSQL = strSQL & "    where Custom_Code = @custom_code_filter2 "
                strSQL = strSQL & "    and Custom_Value = @custom_value_filter2 ) and "
            End If
            strSQL = strSQL & "       a.Custom_Code = @custom_code "
            strSQL = strSQL & "Order  By a.Custom_Value "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rStrCompanyCode
            sqlCmd.Parameters.Add("@custom_code", SqlDbType.VarChar).Value = rStrCustomCodeSelection
            If rStrCustomCodeFilter1 <> "" And rStrCustomCodeFilter1 IsNot Nothing Then
                sqlCmd.Parameters.Add("@custom_code_filter1", SqlDbType.VarChar).Value = rStrCustomCodeFilter1
                sqlCmd.Parameters.Add("@custom_value_filter1", SqlDbType.VarChar).Value = rStrCustomValueFilter1
            End If
            If rStrCustomCodeFilter2 <> "" And rStrCustomCodeFilter2 IsNot Nothing Then
                sqlCmd.Parameters.Add("@custom_code_filter2", SqlDbType.VarChar).Value = rStrCustomCodeFilter2
                sqlCmd.Parameters.Add("@custom_value_filter2", SqlDbType.VarChar).Value = rStrCustomValueFilter2
            End If
            sqlAdapter = New SqlDataAdapter(sqlCmd)

            sqlAdapter.Fill(dtsThis)

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingMasterList"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return dtsThis

    End Function

    Public Shared Function GetItemCustomDropDownValue(ByVal rStrCompanyCode As String,
                                             ByVal rStrItemCode As String, ByVal rStrCustomCode As String,
                                             ByRef rObjMessage As MessageObject) As Item

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds master records.                                            ---
        '-----------------------------------------------------------------------------------------

        Dim objItemCustomDropDown As Item = Nothing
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
            strSQL = strSQL & "From   Item_CustomDropDown as a "
            strSQL = strSQL & "Where  (a.Company_Code   = @company_code) and "
            strSQL = strSQL & "       (a.Code           = @item_code or @item_code is null) and "
            strSQL = strSQL & "       (a.Custom_Code    = @custom_code or @custom_code is null)  "
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = IIf(rStrCompanyCode Is Nothing, DBNull.Value, rStrCompanyCode)
            sqlCmd.Parameters.Add("@item_code", SqlDbType.VarChar).Value = IIf(rStrItemCode Is Nothing, DBNull.Value, rStrItemCode)
            sqlCmd.Parameters.Add("@custom_code", SqlDbType.VarChar).Value = IIf(rStrCustomCode Is Nothing, DBNull.Value, rStrCustomCode)

            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objItemCustomDropDown = New Item()
                objItemCustomDropDown.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objItemCustomDropDown.Code = sqlReader.GetString(sqlReader.GetOrdinal("Code"))
                objItemCustomDropDown.ItemCustom_Code = sqlReader.GetString(sqlReader.GetOrdinal("Custom_Code"))
                objItemCustomDropDown.ItemCustom_Value = sqlReader.GetString(sqlReader.GetOrdinal("Custom_Value"))

            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingItemCustomDropDown"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return objItemCustomDropDown

    End Function

    Public Shared Function GetItemCustomDropDownCode(ByVal rStrCompanyCode As String,
                                             ByVal rStrCustomCodeFilter1 As String, ByVal rStrCustomValueFilter1 As String,
                                             ByVal rStrCustomCodeFilter2 As String, ByVal rStrCustomValueFilter2 As String,
                                             ByVal rStrCustomCodeFilter3 As String, ByVal rStrCustomValueFilter3 As String,
                                             ByRef rObjMessage As MessageObject) As Item

        '-----------------------------------------------------------------------------------------
        '---  1. This section binds master records.                                            ---
        '-----------------------------------------------------------------------------------------

        Dim objItemCustomDropDown As Item = Nothing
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
            strSQL = strSQL & "From   Item_CustomDropDown as a "
            strSQL = strSQL & "Where  (a.Company_Code   = @company_code)  "
            If rStrCustomCodeFilter1 <> "" And rStrCustomCodeFilter1 IsNot Nothing Then
                strSQL = strSQL & "       and a.Code in (Select Code from Item_CustomDropDown b Where "
                strSQL = strSQL & "           (b.Custom_Code      = @custom_code_filter1 or @custom_code_filter1 is null)  "
                strSQL = strSQL & "           and (b.Custom_Value = @custom_value_filter1 or @custom_value_filter1 is null)  "
                strSQL = strSQL & "           and b.Company_Code  = @company_code ) "
            End If
            If rStrCustomCodeFilter2 <> "" And rStrCustomCodeFilter2 IsNot Nothing Then
                strSQL = strSQL & "       and a.Code in (Select Code from Item_CustomDropDown c Where "
                strSQL = strSQL & "           (c.Custom_Code      = @custom_code_filter2 or @custom_code_filter2 is null)  "
                strSQL = strSQL & "           and (c.Custom_Value = @custom_value_filter2 or @custom_value_filter2 is null)  "
                strSQL = strSQL & "           and c.Company_Code  = @company_code ) "
            End If
            If rStrCustomCodeFilter3 <> "" And rStrCustomCodeFilter3 IsNot Nothing Then
                strSQL = strSQL & "       and a.Code in (Select Code from Item_CustomDropDown d Where "
                strSQL = strSQL & "           (d.Custom_Code      = @custom_code_filter3 or @custom_code_filter3 is null)  "
                strSQL = strSQL & "           and (d.Custom_Value = @custom_value_filter3 or @custom_value_filter3 is null)  "
                strSQL = strSQL & "           and d.Company_Code  = @company_code ) "
            End If
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = IIf(rStrCompanyCode Is Nothing, DBNull.Value, rStrCompanyCode)
            sqlCmd.Parameters.Add("@custom_code_filter1", SqlDbType.VarChar).Value = IIf(rStrCustomCodeFilter1 Is Nothing, DBNull.Value, rStrCustomCodeFilter1)
            sqlCmd.Parameters.Add("@custom_value_filter1", SqlDbType.VarChar).Value = IIf(rStrCustomValueFilter1 Is Nothing, DBNull.Value, rStrCustomValueFilter1)
            sqlCmd.Parameters.Add("@custom_code_filter2", SqlDbType.VarChar).Value = IIf(rStrCustomCodeFilter2 Is Nothing, DBNull.Value, rStrCustomCodeFilter2)
            sqlCmd.Parameters.Add("@custom_value_filter2", SqlDbType.VarChar).Value = IIf(rStrCustomValueFilter2 Is Nothing, DBNull.Value, rStrCustomValueFilter2)
            sqlCmd.Parameters.Add("@custom_code_filter3", SqlDbType.VarChar).Value = IIf(rStrCustomCodeFilter3 Is Nothing, DBNull.Value, rStrCustomCodeFilter3)
            sqlCmd.Parameters.Add("@custom_value_filter3", SqlDbType.VarChar).Value = IIf(rStrCustomValueFilter3 Is Nothing, DBNull.Value, rStrCustomValueFilter3)
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objItemCustomDropDown = New Item()
                objItemCustomDropDown.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objItemCustomDropDown.Code = sqlReader.GetString(sqlReader.GetOrdinal("Code"))
                objItemCustomDropDown.ItemCustom_Code = sqlReader.GetString(sqlReader.GetOrdinal("Custom_Code"))
                objItemCustomDropDown.ItemCustom_Value = sqlReader.GetString(sqlReader.GetOrdinal("Custom_Value"))

            End While
            sqlReader.Close()

        Catch ex As SqlException
            rObjMessage.MsgCode = "GettingItemCustomDropDown"
            rObjMessage.MsgType = "E"
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return objItemCustomDropDown

    End Function



    Public Shared Sub InsertUpdateItemCustomDropDown(ByVal rObjItem As Item, ByVal rStrCustomCode As String, ByVal rStrCustomValue As String, ByRef rObjMessage As MessageObject)

        '-----------------------------------------------------------------------------------------
        '---  1. This section inserts/updates master Item record.                              ---
        '-----------------------------------------------------------------------------------------

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim strSQL As String = ""

        conSQL = New SqlConnection(GeneralManager.GetConnectionString)
        conSQL.Open()

        'Dim trnSQL = conSQL.BeginTransaction(GeneralManager.GetIsolationLevelNormal)

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL
            sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()

            If (rObjItem.Action = "INSERT") Then 'INSERT
                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & " INSERT INTO Item_CustomDropDown "
                strSQL = strSQL & "	( "
                strSQL = strSQL & "		 Company_Code, "
                strSQL = strSQL & " 	 Code,  "
                strSQL = strSQL & " 	 Custom_Code, "
                strSQL = strSQL & " 	 Custom_Value "
                strSQL = strSQL & "	)  "
                strSQL = strSQL & "	VALUES "
                strSQL = strSQL & " ( "
                strSQL = strSQL & " 	 @company_code, "
                strSQL = strSQL & "    @code, "
                strSQL = strSQL & "    @custom_code, "
                strSQL = strSQL & "	   @custom_value  "
                strSQL = strSQL & "	) "
                '------------------------------------------------------------------------------------------------

            Else 'UPDATE
                '------------------------------------------------------------------------------------------------
                strSQL = ""
                strSQL = strSQL & " UPDATE Item_CustomDropDown "
                strSQL = strSQL & "	SET Custom_Value = @custom_value "
                strSQL = strSQL & " WHERE Company_Code = @company_code "
                strSQL = strSQL & "		    And Code = @code  "
                strSQL = strSQL & "		    And Custom_Code = @custom_code"
                '------------------------------------------------------------------------------------------------

            End If

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.AddWithValue("@company_code", rObjItem.Company_Code)
            sqlCmd.Parameters.AddWithValue("@code", rObjItem.Code) 'Item Code
            sqlCmd.Parameters.AddWithValue("@custom_code", rStrCustomCode)
            sqlCmd.Parameters.AddWithValue("@custom_value", rStrCustomValue)

            sqlCmd.ExecuteNonQuery()


            'trnSQL.Commit()

        Catch ex As SqlException
            'trnSQL.Rollback()
            If (ex.Number = 2627 Or ex.Number = 2601) Then
                rObjMessage.MsgCode = "DuplicationRecordMasterItem"
                rObjMessage.MsgType = "W"
            Else
                rObjMessage.MsgCode = "InsertingUpdatingMasterItem"
                rObjMessage.MsgType = "E"
            End If
            rObjMessage.MsgNumber = ex.Number
            Throw
        Finally
            'trnSQL.Dispose()
            conSQL.Close()
            conSQL.Dispose()
        End Try

    End Sub

#End Region

#Region "Public Functions (Item Attachment)"
    Public Shared Function GetItemAttachment(ByVal rStrCompanyCode As String, ByVal rStrItemCode As String,
                                          ByVal rStrConnString As String, ByRef rObjMessage As MessageObject,
                                          ByVal rStrFileName As String) As Item

        Dim objItem As Item = Nothing
        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand
        Dim sqlReader As SqlDataReader
        Dim strSQL As String = ""

        conSQL = New SqlConnection(rStrConnString)
        conSQL.Open()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL

            '------------------------------------------------------------------------------------------------
            strSQL = <string>
        SELECT * 
        FROM Item_Attachment a 
        WHERE a.Company_Code = @company_code
          AND a.item_code = @item_code 
          AND (a.File_Name = @file_name or @file_name is null)
      </string>.Value()
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()

            sqlCmd.Parameters.AddWithValue("@company_code", rStrCompanyCode)
            sqlCmd.Parameters.AddWithValue("@item_code", rStrItemCode)
            sqlCmd.Parameters.AddWithValue("@file_name", IIf(String.IsNullOrEmpty(rStrFileName), DBNull.Value, rStrFileName))
            sqlReader = sqlCmd.ExecuteReader(CommandBehavior.CloseConnection)

            While sqlReader.Read()
                objItem = New Item()
                objItem.Company_Code = sqlReader.GetString(sqlReader.GetOrdinal("Company_Code"))
                objItem.Code = sqlReader.GetString(sqlReader.GetOrdinal("Item_Code"))
                objItem.File_Name = sqlReader.GetString(sqlReader.GetOrdinal("File_Name"))
                objItem.File_Content = sqlReader.GetSqlBytes(sqlReader.GetOrdinal("File_Content")).Buffer
                objItem.Content_Type = sqlReader.GetString(sqlReader.GetOrdinal("Content_Type"))
                objItem.Created_By = sqlReader.GetString(sqlReader.GetOrdinal("Created_By"))
                objItem.Creation_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("Creation_Date")).ToString(GeneralManager.GetDateTimeEntryFormatConfig())
                objItem.LastUpdated_By = sqlReader.GetString(sqlReader.GetOrdinal("LastUpdated_By"))
                objItem.LastUpdated_Date = sqlReader.GetDateTime(sqlReader.GetOrdinal("LastUpdated_Date")).ToString(GeneralManager.GetDateTimeEntryFormatConfig())
            End While
            sqlReader.Close()

        Catch ex As Exception
            rObjMessage.MsgCode = "GetItemAttachment"
            rObjMessage.MsgType = "E"
            Throw
        Finally
            conSQL.Close()
            conSQL.Dispose()
        End Try

        Return objItem
    End Function

    Public Shared Sub InsertUpdateItemAttachment(ByVal rObjItem As Item, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject)

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand

        Dim strSQL As String = ""

        conSQL = New SqlConnection(rStrConnString)
        conSQL.Open()
        Dim trnSQL = conSQL.BeginTransaction()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL
            sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
            sqlCmd.Transaction = trnSQL

            '--- Insert / Update

            strSQL = <string>
        if exists(select top 1 1 from Item_attachment where item_code = @item_code AND Company_Code = @company_code) 
          update Item_attachment 
          set File_Content = @file_content,
            File_Name = @file_name,
            Content_Type = @content_type,
            LastUpdated_By = @lastupdated_by,
            LastUpdated_Date = getdate()
          where item_code = @item_code AND Company_Code = @company_code
        else 
          Insert into Item_attachment (
            Company_Code, 
            Item_code, 
            File_Content, 
            File_Name, 
            Content_Type, 
            Created_By, 
            Creation_Date, 
            LastUpdated_By, 
            LastUpdated_Date
          ) values (
            @company_code, 
            @item_code, 
            @file_content, 
            @file_name, 
            @content_type, 
            @created_by, 
            getdate(), 
            @lastupdated_by, 
            getdate()
          )
      </string>.Value()
            '------------------------------------------------------------------------------------------------
            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()

            sqlCmd.Parameters.AddWithValue("@company_code", rObjItem.Company_Code)
            sqlCmd.Parameters.AddWithValue("@item_code", rObjItem.Code)
            sqlCmd.Parameters.AddWithValue("@file_content", rObjItem.File_Content)
            sqlCmd.Parameters.AddWithValue("@file_name", rObjItem.File_Name)
            sqlCmd.Parameters.AddWithValue("@content_type", rObjItem.Content_Type)
            sqlCmd.Parameters.AddWithValue("@created_by", rObjItem.Created_By)
            sqlCmd.Parameters.AddWithValue("@lastupdated_by", rObjItem.LastUpdated_By)
            sqlCmd.ExecuteNonQuery()

            trnSQL.Commit()

        Catch ex As Exception
            trnSQL.Rollback()
            rObjMessage.MsgCode = "InsertOrUpdateItemAttachment"
            rObjMessage.MsgType = "E"
            Throw
        Finally
            trnSQL.Dispose()
            conSQL.Close()
            conSQL.Dispose()
        End Try

    End Sub

    Public Shared Sub DeleteItemAttachment(ByVal rStrCompanyCode As String, ByVal rStrItemCode As String, ByVal rStrConnString As String, ByRef rObjMessage As MessageObject)

        Dim conSQL As SqlConnection
        Dim sqlCmd As SqlCommand

        Dim strSQL As String = ""

        conSQL = New SqlConnection(rStrConnString)
        conSQL.Open()
        Dim trnSQL = conSQL.BeginTransaction()

        Try

            sqlCmd = New SqlCommand()
            sqlCmd.Connection = conSQL
            sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
            sqlCmd.Transaction = trnSQL

            '------------------------------------------------------------------------------------------------
            strSQL = <string>
				 DELETE Item_Attachment 
         WHERE 
				   Company_Code = @company_code AND 
				   item_code = @item_code
			</string>.Value()
            '------------------------------------------------------------------------------------------------

            sqlCmd.CommandText = strSQL
            sqlCmd.Parameters.Clear()
            sqlCmd.Parameters.Add("@company_code", SqlDbType.VarChar).Value = rStrCompanyCode
            sqlCmd.Parameters.Add("@item_code", SqlDbType.VarChar).Value = rStrItemCode
            sqlCmd.ExecuteNonQuery()
            trnSQL.Commit()
        Catch ex As Exception
            trnSQL.Rollback()
            rObjMessage.MsgCode = "DeleteItemAttachment"
            rObjMessage.MsgType = "E"
            Throw
        Finally
            trnSQL.Dispose()
            conSQL.Close()
            conSQL.Dispose()
        End Try

    End Sub
#End Region
End Class
