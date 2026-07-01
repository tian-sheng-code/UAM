Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Data.SqlClient.SqlTransaction

Public Class RequestItemManager

#Region "Constructors"

  Private Sub New()
  End Sub

#End Region

#Region "Public Functions (Request Item Head)"

  Public Shared Function GetAutoRequestItemID(ByVal rStrPrefix As String, ByVal rLngLastReadyNumber As Long, ByVal rStrSuffix As String, ByVal rStrFormat As String) As String

    Return rStrPrefix & Format(rLngLastReadyNumber, rStrFormat) & rStrSuffix

  End Function

  Public Shared Function GetRequestItem(ByVal rStrRequestSysNo As String, ByRef rObjMessage As MessageObject) As RequestItem

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs get Request Item record.                              ---
    '-----------------------------------------------------------------------------------------

    Dim objRequestItem As RequestItem = Nothing
    Try

      rObjMessage = New MessageObject()

      objRequestItem = RequestItemDB.GetRequestItem(GeneralManager.GetCurrentCompanyCode, rStrRequestSysNo, rObjMessage)

      Return objRequestItem

    Catch ex As SqlException
      Return objRequestItem
      Throw
    End Try

  End Function

  Public Shared Function GetRequestItems(ByVal rStrEmployeeID As String, ByVal rStrEmployeeName As String, _
                                          ByVal rStrCompanyName As String, ByVal rStrDepartmentName As String, _
                                          ByVal rStrReportingToID As String, ByVal rStrReportingToName As String, _
                                          ByVal rStrHODID As String, ByVal rStrHODName As String, _
                                          ByVal rStrRequestRefNo As String, ByVal rStrStatusDesc As String, _
                                          ByVal rStrDateFrom As String, ByVal rStrDateTo As String, _
                                          ByVal rBlnNewEmployee As Boolean, ByVal rStrSort As String, ByRef rObjMessage As MessageObject) As List(Of RequestItem)

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs get Request Item Records                             ---
    '-----------------------------------------------------------------------------------------
    Dim lstRequestItems As List(Of RequestItem) = New List(Of RequestItem)
    Dim objSystemAccess As SystemAccess = Nothing
    Try

      rObjMessage = New MessageObject()

      lstRequestItems = RequestItemDB.GetRequestItems(GeneralManager.GetCurrentCompanyCode, rStrEmployeeID, rStrEmployeeName, rStrCompanyName, rStrDepartmentName, rStrReportingToID, rStrReportingToName, rStrHODID, rStrHODName, rStrRequestRefNo, rStrStatusDesc, rStrDateFrom, rStrDateTo, rBlnNewEmployee, rStrSort, rObjMessage)


      Return lstRequestItems

    Catch ex As SqlException
      Return lstRequestItems
      Throw
    End Try

  End Function

  Public Shared Function GetRequestItemList(ByVal rStrEmployeeID As String, ByVal rStrEmployeeName As String, _
                                            ByVal rStrRequestRefNo As String, ByVal rStrDateFrom As String, ByVal rStrDateTo As String, _
                                            ByVal rStrItemDetailStatus As String, ByVal rStrUserID As String, _
                                            ByVal rStrSort As String, ByRef rObjMessage As MessageObject) As List(Of RequestItem)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Request Item List for Popup.                               ---
    '-----------------------------------------------------------------------------------------
    Dim lstRequestItems As List(Of RequestItem) = New List(Of RequestItem)
    Dim objSystemAccess As SystemAccess = Nothing
    Try

      rObjMessage = New MessageObject()

      lstRequestItems = RequestItemDB.GetRequestItemList(GeneralManager.GetCurrentCompanyCode, rStrEmployeeID, rStrEmployeeName, rStrRequestRefNo, rStrDateFrom, rStrDateTo, rStrItemDetailStatus, rStrUserID, rStrSort, rObjMessage)

      Return lstRequestItems

    Catch ex As SqlException
      Return lstRequestItems
      Throw
    End Try

  End Function

  Public Shared Function InsertUpdateRequestItem(ByVal rObjRequestItem As RequestItem) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Request insertion.                              ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      rObjRequestItem.Company_Code = GeneralManager.GetCurrentCompanyCode
      rObjRequestItem.Created_By = GeneralManager.GetCurrentUserID
      rObjRequestItem.LastUpdated_By = GeneralManager.GetCurrentUserID
      rObjRequestItem.Request_By = GeneralManager.GetCurrentUserID

      Call RequestItemDB.InsertUpdateRequestItem(rObjRequestItem, objMessage)
      '--- release lock
      If (rObjRequestItem.Action = "UPDATE") Then
        objLocking = New Locking()
        objLocking.Company_Code = rObjRequestItem.Company_Code
        objLocking.Section_ID = rObjRequestItem.Section_ID
        objLocking.Record_ID = rObjRequestItem.Request_SysNo
        Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      End If
      '--- end of releasing lock
      'objMessage.ReturnKey = rObjRequestItem.Request_SysNo
      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function UpdateRequestStatus(ByVal rObjRequestItem As RequestItem) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Request updating.                              ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      rObjRequestItem.Action = "UPDATE"
      rObjRequestItem.Company_Code = GeneralManager.GetCurrentCompanyCode
      rObjRequestItem.Created_By = GeneralManager.GetCurrentUserID
      rObjRequestItem.LastUpdated_By = GeneralManager.GetCurrentUserID
      rObjRequestItem.Request_By = GeneralManager.GetCurrentUserID

      Call RequestItemDB.UpdateRequestItemStatus(rObjRequestItem, objMessage)

      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function GetRequestItemCreationLastUpdated(ByVal rStrRequestSysNo As String, ByRef rObjMessage As MessageObject) As RequestItem

    '-----------------------------------------------------------------------------------------
    '---  1. This section gets HandoverItem audit information.                             ---
    '-----------------------------------------------------------------------------------------

    Dim objRequestItem As RequestItem = Nothing

    Try

      rObjMessage = New MessageObject()
      objRequestItem = RequestItemDB.GetRequestItemCreationLastUpdated(GeneralManager.GetCurrentCompanyCode, rStrRequestSysNo, rObjMessage)
      objRequestItem.Creation_Date = Format(Convert.ToDateTime(objRequestItem.Creation_Date), GeneralManager.GetDateTimeReadOnlyFormatConfig)
      objRequestItem.LastUpdated_Date = Format(Convert.ToDateTime(objRequestItem.LastUpdated_Date), GeneralManager.GetDateTimeReadOnlyFormatConfig)

      Return objRequestItem

    Catch ex As Exception
      Return objRequestItem
      Throw
    End Try

  End Function

  Public Shared Function DeleteRequestItem(ByVal rObjRequestItem As RequestItem) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs delete request item details.                            ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      rObjRequestItem.Status = GeneralManager.GetRequestItemStatusInactive
      Call RequestItemManager.UpdateRequestStatus(rObjRequestItem)

      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

#End Region

#Region "Public Functions (Request Item Detail)"

  Public Shared Function GetRequestItemDetail(ByVal rStrRequestSysNo As String, ByVal rStrItemCode As String, ByRef rObjMessage As MessageObject) As RequestItem

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs get Request Item record.                              ---
    '-----------------------------------------------------------------------------------------

    Dim objRequestItem As RequestItem = Nothing
    Try

      rObjMessage = New MessageObject()

      objRequestItem = RequestItemDB.GetRequestItemDetail(GeneralManager.GetCurrentCompanyCode, rStrRequestSysNo, rStrItemCode, rObjMessage)

      Return objRequestItem

    Catch ex As SqlException
      Return objRequestItem
      Throw
    End Try

  End Function

  Public Shared Function GetRequestItemDetails(ByVal rStrRequestSysNo As String, ByVal rStrItemProviderCode As String, ByVal rStrItemCategoryCode As String, ByVal rStrItemColumnCode As String, ByRef rObjMessage As MessageObject, ByVal rstrSort As String) As List(Of RequestItem)

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs get Request Item Records                             ---
    '-----------------------------------------------------------------------------------------
    Dim lstRequestItems As List(Of RequestItem) = New List(Of RequestItem)
    Dim objSystemAccess As SystemAccess = Nothing
    Try

      rObjMessage = New MessageObject()

      lstRequestItems = RequestItemDB.GetRequestItemDetails(GeneralManager.GetCurrentCompanyCode, rStrRequestSysNo, rStrItemProviderCode, rStrItemCategoryCode, rStrItemColumnCode, rObjMessage, rstrSort)

      Return lstRequestItems

    Catch ex As SqlException
      Return lstRequestItems
      Throw
    End Try

  End Function

  Public Shared Function GetRequestItemDetailHistorys(ByVal rStrEmployeeID As String, ByVal rStrItemCode As String, ByRef rObjMessage As MessageObject, ByVal rstrSort As String) As List(Of RequestItem)

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs get Request Item Records                             ---
    '-----------------------------------------------------------------------------------------
    Dim lstRequestItems As List(Of RequestItem) = New List(Of RequestItem)
    Dim objSystemAccess As SystemAccess = Nothing
    Try

      rObjMessage = New MessageObject()

      lstRequestItems = RequestItemDB.GetRequestItemDetailHistorys(GeneralManager.GetCurrentCompanyCode, rStrEmployeeID, rStrItemCode, rObjMessage, rstrSort)

      Return lstRequestItems

    Catch ex As SqlException
      Return lstRequestItems
      Throw
    End Try

  End Function

  Public Shared Function GetRequestItemDetailsByItemCategory(ByVal rStrEmployeeID As String, ByRef rObjMessage As MessageObject, ByVal rstrSort As String) As List(Of RequestItem)

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs get Request Item Records                             ---
    '-----------------------------------------------------------------------------------------
    Dim lstRequestItems As List(Of RequestItem) = New List(Of RequestItem)
    Dim objSystemAccess As SystemAccess = Nothing
    Try

      rObjMessage = New MessageObject()

      lstRequestItems = RequestItemDB.GetRequestItemDetailsByItemCategory(GeneralManager.GetCurrentCompanyCode, rStrEmployeeID, rObjMessage, rstrSort)

      Return lstRequestItems

    Catch ex As SqlException
      Return lstRequestItems
      Throw
    End Try

  End Function

  Public Shared Function GetRequestItemDetailsForHandover(ByVal rStrRequestSysNo As String, ByVal rStrItemProvider As String, ByVal rStrItemDetailStatus As String, ByRef rObjMessage As MessageObject) As List(Of HandoverItem)

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs get Request Item Details Records                        ---
    '-----------------------------------------------------------------------------------------
    Dim lstHandoverItems As List(Of HandoverItem) = New List(Of HandoverItem)

    Try

      rObjMessage = New MessageObject()

      lstHandoverItems = RequestItemDB.GetRequestItemDetailsForHandover(GeneralManager.GetCurrentCompanyCode, rStrRequestSysNo, rStrItemProvider, rStrItemDetailStatus, rObjMessage)

      Return lstHandoverItems

    Catch ex As SqlException
      Return lstHandoverItems
      Throw
    End Try

  End Function

  Public Shared Function GetTotalRequestItemDetailsForHandover(ByVal rStrRequestSysNo As String, ByVal rStrItemProvider As String, ByRef rObjMessage As MessageObject) As Integer

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs get Request Item Details Records                        ---
    '-----------------------------------------------------------------------------------------
    Try

      rObjMessage = New MessageObject()

      Return RequestItemDB.GetTotalRequestItemDetailsForHandover(GeneralManager.GetCurrentCompanyCode, rStrRequestSysNo, rStrItemProvider, rObjMessage)

    Catch ex As SqlException
      Throw
    End Try

  End Function

  Public Shared Function InsertUpdateRequestItemDetail(ByVal rObjRequestItem As RequestItem) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Request insertion.                              ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      rObjRequestItem.Company_Code = GeneralManager.GetCurrentCompanyCode

      Call RequestItemDB.InsertUpdateRequestItemDetail(rObjRequestItem, objMessage)

      objMessage.ReturnKey = rObjRequestItem.Item_Code
      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function UpdateRequestItemDetailStatus(ByVal rObjRequestItem As RequestItem) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Request Item status updating.                           ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      rObjRequestItem.Company_Code = GeneralManager.GetCurrentCompanyCode

      Call RequestItemDB.UpdateRequestItemDetailStatus(rObjRequestItem, objMessage)

      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function


  Public Shared Function DeleteRequestItemDetails(ByVal rStrRequestSysNo As String) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs delete request item details.                            ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()

      Call RequestItemDB.DeleteRequestItemDetails(GeneralManager.GetCurrentCompanyCode, rStrRequestSysNo, objMessage)

      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

#End Region

#Region "Public Functions (Request Item Remark)"
  Public Shared Function GetRequestItemRemark(ByVal rStrRequestSysNo As String, ByVal rStrProviderCode As String, ByRef rObjMessage As MessageObject) As RequestItem

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs get Request Item record.                              ---
    '-----------------------------------------------------------------------------------------

    Dim objRequestItem As RequestItem = Nothing
    Try

      rObjMessage = New MessageObject()

      objRequestItem = RequestItemDB.GetRequestItemRemark(GeneralManager.GetCurrentCompanyCode, rStrRequestSysNo, rStrProviderCode, rObjMessage)

      Return objRequestItem

    Catch ex As SqlException
      Return objRequestItem
      Throw
    End Try

  End Function

  Public Shared Function GetRequestItemRemarks(ByVal rStrRequestSysNo As String, ByVal rStrProviderCode As String, ByRef rObjMessage As MessageObject) As List(Of RequestItem)

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs get Request Item Records                             ---
    '-----------------------------------------------------------------------------------------
    Dim lstRequestItems As List(Of RequestItem) = New List(Of RequestItem)
    Dim objSystemAccess As SystemAccess = Nothing
    Try

      rObjMessage = New MessageObject()

      lstRequestItems = RequestItemDB.GetRequestItemRemarks(GeneralManager.GetCurrentCompanyCode, rStrRequestSysNo, rObjMessage)

      Return lstRequestItems

    Catch ex As SqlException
      Return lstRequestItems
      Throw
    End Try

  End Function

  Public Shared Function InsertUpdateRequestItemRemark(ByVal rObjRequestItem As RequestItem) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Request insertion.                              ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      rObjRequestItem.Company_Code = GeneralManager.GetCurrentCompanyCode

      Call RequestItemDB.InsertUpdateRequestItemRemark(rObjRequestItem, objMessage)

      objMessage.ReturnKey = rObjRequestItem.Provider_Code
      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function DeleteRequestItemRemarks(ByVal rStrRequestSysNo As String) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs delete request item details.                            ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()

      Call RequestItemDB.DeleteRequestItemRemarks(GeneralManager.GetCurrentCompanyCode, rStrRequestSysNo, objMessage)

      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function
#End Region

End Class
