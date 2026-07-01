Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Data.SqlClient.SqlTransaction

Public Class ItemManager

#Region "Constructors"

  Private Sub New()
  End Sub

#End Region

#Region "Public Methods (Item)"

  Private Shared Function CacheSettingItem(ByVal rStrSection As String) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section set OrgStruct Cache Setting.                                         ---
    '-----------------------------------------------------------------------------------------

    Return GeneralManager.GetCurrentCompanyCode + " " + rStrSection

  End Function

  Public Shared ReadOnly Property Get_Bank_Token_Item_Category() As String
    Get
      Return "CSBNKTOK"
    End Get
  End Property

  Public Shared ReadOnly Property Get_Key_Item_Category() As String
    Get
      Return "KEY"
    End Get
  End Property

  Public Shared Function GetMasterItemObjectProperty() As Item

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs configuration/setting of Item property.                 ---
    '-----------------------------------------------------------------------------------------

    Dim objItem As Item = Nothing

    objItem = New Item
    objItem.Section_ID = "MASTERITEM"

    Return objItem

  End Function

  Public Shared Function GetItem(ByVal rStrCode As String, _
                                        ByRef rObjMessage As MessageObject) As Item

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Item                                                       ---
    '-----------------------------------------------------------------------------------------

    Dim objItem As Item = Nothing

    Try

      rObjMessage = New MessageObject()
      objItem = ItemDB.GetItem(GeneralManager.GetCurrentCompanyCode, rStrCode, rObjMessage)

      If objItem Is Nothing Then
        rObjMessage.MsgCode = "NoDataIsRetrieved"
      End If

      Return objItem

    Catch ex As Exception
      Return objItem
      Throw
    End Try

  End Function

  Public Shared Function GetItems(ByVal rStrCode As String, ByVal rStrDescription As String, ByVal rStrItemCategory As String, ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of Item)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Item browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim lstItem As List(Of Item) = New List(Of Item)

    Try

      rObjMessage = New MessageObject()
      lstItem = ItemDB.GetItems(GeneralManager.GetCurrentCompanyCode, rStrCode, rStrDescription, rStrItemCategory, rStrStatus, rObjMessage, rStrSort)
      Return lstItem

    Catch ex As Exception
      Return lstItem
      Throw
    End Try

  End Function

  Public Shared Function InsertUpdateItem(ByVal rObjItem As Item) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs master insertion/updating.                              ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing 
    Try

      objMessage = New MessageObject()
      rObjItem.Code = If(GeneralManager.GetIsUpperCaseCodeConfig, UCase(rObjItem.Code), rObjItem.Code)
      rObjItem.Created_By = GeneralManager.GetCurrentUserID
      rObjItem.LastUpdated_By = GeneralManager.GetCurrentUserID 

      Call ItemDB.InsertUpdateItem(rObjItem, objMessage)

      CacheManager.RemoveCache(ItemManager.CacheSettingItemCategory(ItemManager.GetMasterItemObjectProperty().Section_ID))
      '--- release lock
      If (rObjItem.Action = "UPDATE") Then
        objLocking = New Locking()
        objLocking.Company_Code = rObjItem.Company_Code
        objLocking.Section_ID = rObjItem.Section_ID
        objLocking.Record_ID = rObjItem.Code
        Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      End If
      '--- end of releasing lock

      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function DeleteItem(ByVal rObjItem As Item) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs master deletion.                                        ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      Call ItemDB.DeleteItem(rObjItem, objMessage)
      CacheManager.RemoveCache(ItemManager.CacheSettingItem(ItemManager.GetMasterItemObjectProperty().Section_ID))

      '--- release lock
      objLocking = New Locking()
      objLocking.Company_Code = rObjItem.Company_Code
      objLocking.Section_ID = rObjItem.Section_ID
      objLocking.Record_ID = rObjItem.Code
      Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      '--- end of releasing lock

      Return objMessage

    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function GetItemForDropdown(ByVal rStrItemCategory As String) As DataSet
    Return ItemDB.GetItemForDropdown(rStrItemCategory)
  End Function

  Public Shared Function GetItemForDropdown_Issued(ByVal rStrItemCategory As String) As DataSet
    Return ItemDB.GetItemForDropdown_Issued(rStrItemCategory)
  End Function


#End Region

#Region "Public Methods (Item Category)"


  Private Shared Function CacheSettingItemCategory(ByVal rStrSection As String) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section set OrgStruct Cache Setting.                                         ---
    '-----------------------------------------------------------------------------------------

    Return GeneralManager.GetCurrentCompanyCode + " " + rStrSection

  End Function

  Public Shared Function GetMasterItemCategoryObjectProperty() As Item

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs configuration/setting of Item Category property.         ---
    '-----------------------------------------------------------------------------------------

    Dim objItemCategory As Item = Nothing

    objItemCategory = New Item
    objItemCategory.Section_ID = "MASTERITEMCATEGORY"

    Return objItemCategory

  End Function

  Public Shared Function GetItemCategoriesForDropdown_Issued() As DataSet
    Return ItemDB.GetItemCategoriesForDropdown_Issued
  End Function

  Public Shared Function GetItemCategoriesForDropdown() As DataSet
    Return ItemDB.GetItemCategoriesForDropdown
  End Function

  Public Shared Function GetItemCategoriesForRequest(ByVal rStrItemProviderCode As String, ByVal rStrItemColumnCode As String, ByVal rStrRequestSysNo As String, rBlnIsNewRequest As Boolean, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of Item)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Server browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim lstItemCategory As List(Of Item) = New List(Of Item)
    Dim lstFilter As List(Of String) = New List(Of String)
    Try

      rObjMessage = New MessageObject()

      If rStrRequestSysNo = "" Then 'NEW
        If UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupAllModules, rObjMessage) IsNot Nothing Or _
     UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupLimitedAdmin, rObjMessage) IsNot Nothing Or _
     UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupAllModules, rObjMessage) IsNot Nothing Then
          lstFilter.Add(GeneralManager.GetItemFilterCommon)
          lstFilter.Add(GeneralManager.GetItemFilterHR)
          lstFilter.Add(GeneralManager.GetItemFilterCS)
        End If
        If (UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupRequester, rObjMessage) IsNot Nothing Or _
          UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupRequesterCommon, rObjMessage) IsNot Nothing) And lstFilter.Contains(GeneralManager.GetItemFilterCommon) = False Then
          lstFilter.Add(GeneralManager.GetItemFilterCommon)
        End If
        If UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupRequesterHR, rObjMessage) IsNot Nothing And lstFilter.Contains(GeneralManager.GetItemFilterHR) = False Then
          lstFilter.Add(GeneralManager.GetItemFilterHR)
        End If
        If UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupRequesterCS, rObjMessage) IsNot Nothing And lstFilter.Contains(GeneralManager.GetItemFilterCS) = False Then
          lstFilter.Add(GeneralManager.GetItemFilterCS)
        End If
      Else 'EDIT

        If UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupLimitedAdmin, rObjMessage) IsNot Nothing Or _
            UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupAllModules, rObjMessage) IsNot Nothing Then
          'UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupRequester, rObjMessage) IsNot Nothing Or _
          lstFilter.Add(GeneralManager.GetItemFilterCommon)
          lstFilter.Add(GeneralManager.GetItemFilterHR)
          lstFilter.Add(GeneralManager.GetItemFilterCS)
        End If
        If (UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupRequester, rObjMessage) IsNot Nothing Or _
          UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupRequesterCommon, rObjMessage) IsNot Nothing) And lstFilter.Contains(GeneralManager.GetItemFilterCommon) = False Then
          lstFilter.Add(GeneralManager.GetItemFilterCommon)
        End If
        If UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupRequesterHR, rObjMessage) IsNot Nothing And lstFilter.Contains(GeneralManager.GetItemFilterHR) = False Then
          lstFilter.Add(GeneralManager.GetItemFilterHR)
        End If
        If UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupRequesterCS, rObjMessage) IsNot Nothing And lstFilter.Contains(GeneralManager.GetItemFilterCS) = False Then
          lstFilter.Add(GeneralManager.GetItemFilterCS)
        End If

      End If

      Dim strItemFilterRequest As String = ""

      lstItemCategory = ItemDB.GetItemCategoriesForRequest(GeneralManager.GetCurrentCompanyCode, rStrItemProviderCode, rStrItemColumnCode, rStrRequestSysNo, lstFilter, rObjMessage, rStrSort)


      Return lstItemCategory

    Catch ex As Exception
      Return lstItemCategory
      Throw
    End Try

  End Function


  Public Shared Function GetItemCategory(ByVal rStrCode As String, _
                                        ByRef rObjMessage As MessageObject) As Item

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds IMO                                                ---
    '-----------------------------------------------------------------------------------------

    Dim objItemCategory As Item = Nothing

    Try

      rObjMessage = New MessageObject()
      objItemCategory = ItemDB.GetItemCategory(GeneralManager.GetCurrentCompanyCode, rStrCode, rObjMessage)

      If objItemCategory Is Nothing Then
        rObjMessage.MsgCode = "NoDataIsRetrieved"
      End If
      Return objItemCategory

    Catch ex As Exception
      Return objItemCategory
      Throw
    End Try

  End Function

  Public Shared Function GetItemCategoryByItem(ByVal rStrItemCode As String, _
                                        ByRef rObjMessage As MessageObject) As Item

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds IMO                                                ---
    '-----------------------------------------------------------------------------------------

    Dim objItemCategory As Item = Nothing

    Try

      rObjMessage = New MessageObject()
      objItemCategory = ItemDB.GetItemCategoryByItem(GeneralManager.GetCurrentCompanyCode, rStrItemCode, rObjMessage)

      If objItemCategory Is Nothing Then
        rObjMessage.MsgCode = "NoDataIsRetrieved"
      End If
      Return objItemCategory

    Catch ex As Exception
      Return objItemCategory
      Throw
    End Try

  End Function


  Public Shared Function GetItemCategorys(ByVal rStrCode As String, ByVal rStrDescription As String, ByVal rStrProvider As String, _
                                          ByVal rStrForm As String, ByVal rStrColumn As String, ByVal rStrControlType As String, _
                                          ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of Item) 'ok

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Server browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim lstItemCategory As List(Of Item) = New List(Of Item)

    Try

      rObjMessage = New MessageObject()
      lstItemCategory = ItemDB.GetItemCategories(GeneralManager.GetCurrentCompanyCode, rStrCode, rStrDescription, rStrProvider, rStrForm, rStrColumn, rStrControlType, rStrStatus, rObjMessage, rStrSort, GeneralManager.GetCurrentUserID)
      Return lstItemCategory

    Catch ex As Exception
      Return lstItemCategory
      Throw
    End Try

  End Function


  Public Shared Function InsertUpdateItemCategory(ByVal rObjItemCategory As Item) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs master insertion/updating.                              ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      rObjItemCategory.Code = If(GeneralManager.GetIsUpperCaseCodeConfig, UCase(rObjItemCategory.Category_Code), rObjItemCategory.Category_Code)
      rObjItemCategory.Created_By = GeneralManager.GetCurrentUserID
      rObjItemCategory.LastUpdated_By = GeneralManager.GetCurrentUserID

      Call ItemDB.InsertUpdateItemCategory(rObjItemCategory, objMessage)
      CacheManager.RemoveCache(ItemManager.CacheSettingItemCategory(ItemManager.GetMasterItemCategoryObjectProperty().Section_ID))
      '--- release lock
      If (rObjItemCategory.Action = "UPDATE") Then
        objLocking = New Locking()
        objLocking.Company_Code = rObjItemCategory.Company_Code
        objLocking.Section_ID = rObjItemCategory.Section_ID
        objLocking.Record_ID = rObjItemCategory.Code
        Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      End If
      '--- end of releasing lock

      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function


  Public Shared Function DeleteItemCategory(ByVal rObjItemCategory As Item) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs master deletion.                                        ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      'If ItemDB.GetItemCountByItemCategory(rObjItemCategory, Nothing, objMessage) Then
      Call ItemDB.DeleteItemCategory(rObjItemCategory, objMessage)
      CacheManager.RemoveCache(ItemManager.CacheSettingItemCategory(ItemManager.GetMasterItemCategoryObjectProperty().Section_ID))

      '--- release lock
      objLocking = New Locking()
      objLocking.Company_Code = rObjItemCategory.Company_Code
      objLocking.Section_ID = rObjItemCategory.Section_ID
      objLocking.Record_ID = rObjItemCategory.Code
      Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      '--- end of releasing lock
      'Else
      'objMessage.MsgCode = "This Item Category is used in Item"
      'objMessage.MsgType = "E"
      'End If
      Return objMessage

    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function


  Public Shared Function GetMasterItemCategoryCreationLastUpdated(ByVal rStrCode As String, ByRef rObjMessage As MessageObject) As Item

    '-----------------------------------------------------------------------------------------
    '---  1. This section gets master audit information.                                    ---
    '-----------------------------------------------------------------------------------------

    Dim objMasterItemCategory As Item = Nothing

    Try

      rObjMessage = New MessageObject()
      objMasterItemCategory = ItemDB.GetMasterItemCategoryCreationLastUpdated(GeneralManager.GetCurrentCompanyCode, rStrCode, rObjMessage)
      objMasterItemCategory.Creation_Date = Format(Convert.ToDateTime(objMasterItemCategory.Creation_Date), GeneralManager.GetDateTimeReadOnlyFormatConfig)
      objMasterItemCategory.LastUpdated_Date = Format(Convert.ToDateTime(objMasterItemCategory.LastUpdated_Date), GeneralManager.GetDateTimeReadOnlyFormatConfig)

      Return objMasterItemCategory

    Catch ex As Exception
      Return objMasterItemCategory
      Throw
    End Try

  End Function

  Public Shared Function GetMasterItemCreationLastUpdated(ByVal rStrCode As String, ByRef rObjMessage As MessageObject) As Item

    '-----------------------------------------------------------------------------------------
    '---  1. This section gets master audit information.                                    ---
    '-----------------------------------------------------------------------------------------

    Dim objMasterItem As Item = Nothing

    Try

      rObjMessage = New MessageObject()
      objMasterItem = ItemDB.GetMasterItemCreationLastUpdated(GeneralManager.GetCurrentCompanyCode, rStrCode, rObjMessage)
      objMasterItem.Creation_Date = Format(Convert.ToDateTime(objMasterItem.Creation_Date), GeneralManager.GetDateTimeReadOnlyFormatConfig)
      objMasterItem.LastUpdated_Date = Format(Convert.ToDateTime(objMasterItem.LastUpdated_Date), GeneralManager.GetDateTimeReadOnlyFormatConfig)

      Return objMasterItem
    Catch ex As Exception
      Return objMasterItem
      Throw
    End Try

  End Function




#End Region

#Region "Public Methods (Item Custom)"


  Public Shared ReadOnly Property GetItem_CustomDropDown_Custom_Code_BANK() As String
    Get
      Return "BANK"
    End Get
  End Property

  Public Shared ReadOnly Property GetItem_CustomDropDown_Custom_Code_COMPANY() As String
    Get
      Return "COMPANY"
    End Get
  End Property

  Public Shared ReadOnly Property GetItem_CustomDropDown_Custom_Code_RIGHTS() As String
    Get
      Return "RIGHTS"
    End Get
  End Property

  Public Shared ReadOnly Property GetItem_CustomDropDown_Custom_Code_LOCATION() As String
    Get
      Return "LOC"
    End Get
  End Property

  Public Shared ReadOnly Property GetItem_CustomDropDown_Custom_Code_NAME() As String
    Get
      Return "NAME"
    End Get
  End Property

  Public Shared ReadOnly Property GetItem_CustomDropDown_Custom_Code_TYPE() As String
    Get
      Return "TYPE"
    End Get
  End Property

  Public Shared Function GetItemValueDropDownList(ByVal rStrItemCode As String, ByVal rStrCustomCode As String) As DataSet

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master list.                                               ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------

    Dim objMessage As MessageObject = Nothing
    Dim dtsThis As DataSet = Nothing

    objMessage = New MessageObject()

    dtsThis = ItemDB.GetItemValueDropDownList(GeneralManager.GetCurrentCompanyCode, rStrItemCode, rStrCustomCode, objMessage)

    Return dtsThis

  End Function

  Public Shared Function GetItemCustomDropDownList(ByVal rStrCustomCodeSelection As String, _
                                                   ByVal rStrCustomCodeFilter1 As String, ByVal rStrCustomValueFilter1 As String, _
                                                   ByVal rStrCustomCodeFilter2 As String, ByVal rStrCustomValueFilter2 As String) As DataSet

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds master list.                                               ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------

    Dim objMessage As MessageObject = Nothing
    Dim dtsThis As DataSet = Nothing

    objMessage = New MessageObject()

    dtsThis = ItemDB.GetItemCustomDropDownList(GeneralManager.GetCurrentCompanyCode, rStrCustomCodeSelection, rStrCustomCodeFilter1, rStrCustomValueFilter1, rStrCustomCodeFilter2, rStrCustomValueFilter2, objMessage)

    Return dtsThis

  End Function

  Public Shared Function GetItemCustomDropDownValue(ByVal rStrItemCode As String, ByVal rStrCustomCode As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As Item

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Server browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim objItemCustomDropDown As Item = Nothing

    Try

      rObjMessage = New MessageObject()
      objItemCustomDropDown = ItemDB.GetItemCustomDropDownValue(GeneralManager.GetCurrentCompanyCode, rStrItemCode, rStrCustomCode, rObjMessage)
      Return objItemCustomDropDown

    Catch ex As Exception
      Return objItemCustomDropDown
      Throw
    End Try

  End Function

  Public Shared Function GetItemCustomDropDownCode(ByVal rStrCustomCodeFilter1 As String, ByVal rStrCustomValueFilter1 As String, _
                                           ByVal rStrCustomCodeFilter2 As String, ByVal rStrCustomValueFilter2 As String, _
                                           ByVal rStrCustomCodeFilter3 As String, ByVal rStrCustomValueFilter3 As String, ByRef rObjMessage As MessageObject) As Item

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Server browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim objItemCustomDropDown As Item = Nothing

    Try

      rObjMessage = New MessageObject()
      objItemCustomDropDown = ItemDB.GetItemCustomDropDownCode(GeneralManager.GetCurrentCompanyCode, rStrCustomCodeFilter1, rStrCustomValueFilter1, rStrCustomCodeFilter2, rStrCustomValueFilter2, rStrCustomCodeFilter3, rStrCustomValueFilter3, rObjMessage)
      Return objItemCustomDropDown

    Catch ex As Exception
      Return objItemCustomDropDown
      Throw
    End Try

  End Function

#End Region

#Region "Public Methods (Item Attachment)"

  Public Shared Function GetItemAttachment(ByVal rStrItemCode As String,
                                        ByRef rObjMessage As MessageObject, Optional ByVal rStrFileName As String = "") As Item
    Try

      rObjMessage = New MessageObject()
      Dim objItem As Item = GetItemAttachment(rStrItemCode, GeneralManager.GetConnectionString, rObjMessage, rStrFileName)
      Return objItem

    Catch ex As Exception
      Return Nothing
    End Try

  End Function

  Public Shared Function GetItemAttachment(ByVal rStrItemCode As String, ByVal rStrConnString As String, _
                                        ByRef rObjMessage As MessageObject, Optional ByVal rStrFileName As String = "") As Item
    Try

      rObjMessage = New MessageObject()
      Dim objItem As Item = ItemDB.GetItemAttachment(GeneralManager.GetCurrentCompanyCode, rStrItemCode, rStrConnString, rObjMessage, rStrFileName)
      Return objItem

    Catch ex As Exception
      Return Nothing
    End Try

  End Function
   

  Public Shared Function InsertUpdateItemAttachment(ByVal rObjItem As Item, ByVal rStrConnString As String) As MessageObject

    Dim objMessage As MessageObject = Nothing
    Try
      rObjItem.Created_By = GeneralManager.GetCurrentUserID
      rObjItem.LastUpdated_By = GeneralManager.GetCurrentUserID
      rObjItem.Company_Code = GeneralManager.GetCurrentCompanyCode

      objMessage = New MessageObject()
      Call ItemDB.InsertUpdateItemAttachment(rObjItem, rStrConnString, objMessage)

      Return objMessage
    Catch ex As Exception
      Return objMessage
    End Try

  End Function


  Public Shared Function DeleteItemAttachment(ByVal rStrItemCode As String, ByVal rStrConnString As String) As MessageObject

    Dim objMessage As MessageObject = Nothing
    Try 
      objMessage = New MessageObject()
      Call ItemDB.DeleteItemAttachment(GeneralManager.GetCurrentCompanyCode, rStrItemCode, rStrConnString, objMessage)

      Return objMessage
    Catch ex As Exception
      Return objMessage
    End Try

  End Function

#End Region

End Class
