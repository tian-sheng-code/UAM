Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Data.SqlClient.SqlTransaction

Public Class HandoverItemManager

#Region "Constructors"

  Private Sub New()
  End Sub

#End Region

#Region "Public Functions (Handover Item Head)"

  Public Shared Function GetAutoHandoverItemID(ByVal rStrPrefix As String, ByVal rLngLastReadyNumber As Long, ByVal rStrSuffix As String, ByVal rStrFormat As String) As String

    Return Trim(rStrPrefix & Format(rLngLastReadyNumber, rStrFormat) & rStrSuffix)

  End Function

  Public Shared Function GetHandoverItem(ByVal rStrHandoverSysNo As String, ByRef rObjMessage As MessageObject) As HandoverItem

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs get Handover Item record.                               ---
    '-----------------------------------------------------------------------------------------

    Dim objHandoverItem As HandoverItem = Nothing
    Try

      rObjMessage = New MessageObject()

      objHandoverItem = HandoverItemDB.GetHandoverItem(GeneralManager.GetCurrentCompanyCode, rStrHandoverSysNo, rObjMessage)

      Return objHandoverItem

    Catch ex As SqlException
      Return objHandoverItem
      Throw
    End Try

  End Function

  Public Shared Function GetHandoverItems(ByVal rStrEmployeeID As String, ByVal rStrEmployeeName As String, _
                                          ByVal rStrReportingToName As String, ByVal rStrHODName As String, _
                                          ByVal rStrHandoverRefNo As String, ByVal rStrRequestRefNo As String, ByVal rStrItemProvider As String, _
                                          ByVal rStrDateFrom As String, ByVal rStrDateTo As String, _
                                          ByVal rStrStatus As String, ByVal rStrUserID As String, _
                                          ByVal rStrSort As String, ByRef rObjMessage As MessageObject) As List(Of HandoverItem)

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs get Handover Item Records                               ---
    '-----------------------------------------------------------------------------------------
    Dim lstHandoverItems As List(Of HandoverItem) = New List(Of HandoverItem)
    Dim objSystemAccess As SystemAccess = Nothing
    Try

      rObjMessage = New MessageObject()

      lstHandoverItems = HandoverItemDB.GetHandoverItems(GeneralManager.GetCurrentCompanyCode, rStrEmployeeID, rStrEmployeeName, rStrReportingToName, rStrHODName, rStrHandoverRefNo, rStrRequestRefNo, rStrItemProvider, rStrDateFrom, rStrDateTo, rStrStatus, rStrUserID, rStrSort, rObjMessage)


      Return lstHandoverItems

    Catch ex As SqlException
      Return lstHandoverItems
      Throw
    End Try

  End Function

  Public Shared Function GetHandoverItemObjectProperty() As HandoverItem

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs configuration/setting of HandoverItem property.         ---
    '-----------------------------------------------------------------------------------------

    Dim objHandoverItem As HandoverItem = New HandoverItem()
    objHandoverItem.Section_ID = "HANDOVERITEMHEAD"

    Return objHandoverItem

  End Function

  Public Shared Function GetHandoverItemCreationLastUpdated(ByVal rStrHandoverSysNo As String, ByRef rObjMessage As MessageObject) As HandoverItem

    '-----------------------------------------------------------------------------------------
    '---  1. This section gets HandoverItem audit information.                             ---
    '-----------------------------------------------------------------------------------------

    Dim objHandoverItem As HandoverItem = Nothing

    Try

      rObjMessage = New MessageObject()
      objHandoverItem = HandoverItemDB.GetHandoverItemCreationLastUpdated(GeneralManager.GetCurrentCompanyCode, rStrHandoverSysNo, rObjMessage)
      objHandoverItem.Creation_Date = Format(Convert.ToDateTime(objHandoverItem.Creation_Date), GeneralManager.GetDateTimeReadOnlyFormatConfig)
      objHandoverItem.LastUpdated_Date = Format(Convert.ToDateTime(objHandoverItem.LastUpdated_Date), GeneralManager.GetDateTimeReadOnlyFormatConfig)

      Return objHandoverItem

    Catch ex As Exception
      Return objHandoverItem
      Throw
    End Try

  End Function

  Public Shared Function InsertUpdateHandoverItem(ByVal rObjHandoverItem As HandoverItem) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Handover insertion / updating.                          ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      rObjHandoverItem.Company_Code = GeneralManager.GetCurrentCompanyCode
      rObjHandoverItem.Created_By = GeneralManager.GetCurrentUserID
      rObjHandoverItem.LastUpdated_By = GeneralManager.GetCurrentUserID

      Call HandoverItemDB.InsertUpdateHandoverItem(rObjHandoverItem, objMessage)

      '--- release lock
      If (rObjHandoverItem.Action = "UPDATE") Then
        objLocking = New Locking()
        objLocking.Company_Code = rObjHandoverItem.Company_Code
        objLocking.Section_ID = rObjHandoverItem.Section_ID
        objLocking.Record_ID = rObjHandoverItem.Handover_SysNo
        Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      End If
      '--- end of releasing lock

      objMessage.ReturnKey = rObjHandoverItem.Handover_SysNo
      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function UpdateHandoverItemStatus(ByVal rObjHandoverItem As HandoverItem) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Handover Status updating.                               ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      rObjHandoverItem.LastUpdated_By = GeneralManager.GetCurrentUserID

      Call HandoverItemDB.UpdateHandoverItemStatus(rObjHandoverItem, objMessage)

      '--- release lock
      objLocking = New Locking()
      objLocking.Company_Code = rObjHandoverItem.Company_Code
      objLocking.Section_ID = rObjHandoverItem.Section_ID
      objLocking.Record_ID = rObjHandoverItem.Handover_SysNo
      Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      '--- end of releasing lock

      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

#End Region

#Region "Public Functions (Handover Item Detail)"

  Public Shared Function GetHandoverItemDetail(ByVal rStrHandoverSysNo As String, ByVal rIntSequence As Integer, ByRef rObjMessage As MessageObject) As HandoverItem

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs get Handover Item Detail record.                        ---
    '-----------------------------------------------------------------------------------------
    Dim objHandoverItem As HandoverItem = Nothing

    Try

      rObjMessage = New MessageObject()

      objHandoverItem = HandoverItemDB.GetHandoverItemDetail(GeneralManager.GetCurrentCompanyCode, rStrHandoverSysNo, rIntSequence, rObjMessage)

      Return objHandoverItem

    Catch ex As SqlException
      Return objHandoverItem
      Throw
    End Try

  End Function

  Public Shared Function GetHandoverItemDetails(ByVal rStrHandoverSysNo As String, ByRef rObjMessage As MessageObject, ByVal rstrSort As String) As List(Of HandoverItem)

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs get Handover Item Detail records                        ---
    '-----------------------------------------------------------------------------------------
    Dim lstHandoverItems As List(Of HandoverItem) = New List(Of HandoverItem)
    'Dim dtsDataSet As New DataSet

    Try

      rObjMessage = New MessageObject()

      lstHandoverItems = HandoverItemDB.GetHandoverItemDetails(GeneralManager.GetCurrentCompanyCode, rStrHandoverSysNo, rObjMessage, rstrSort)

      Return lstHandoverItems

    Catch ex As SqlException
      Return lstHandoverItems
      Throw
    End Try

  End Function

  Public Shared Function InsertUpdateHandoverItemDetail(ByVal rObjHandoverItem As HandoverItem) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Handover Item Detail insertion / updating.              ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      rObjHandoverItem.Company_Code = GeneralManager.GetCurrentCompanyCode

      Call HandoverItemDB.InsertUpdateHandoverItemDetail(rObjHandoverItem, objMessage)

      objMessage.ReturnKey = rObjHandoverItem.Item_Code
      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function DeleteHandoverItemDetails(ByVal rStrHandoverSysNo As String) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs delete Handover Item Detail records.                    ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()

      Call HandoverItemDB.DeleteHandoverItemDetails(GeneralManager.GetCurrentCompanyCode, rStrHandoverSysNo, objMessage)

      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function GetHandoverItemDetailsByEmployeeID(ByVal rStrEmployeeID As String, _
                                                ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of HandoverItem)

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs get Handover Item Detail records                        ---
    '-----------------------------------------------------------------------------------------
    Dim lstHandoverItems As List(Of HandoverItem) = New List(Of HandoverItem)
    'Dim dtsDataSet As New DataSet

    Try

      rObjMessage = New MessageObject()

      lstHandoverItems = HandoverItemDB.GetHandoverItemDetailsByEmployeeID(GeneralManager.GetCurrentCompanyCode, rStrEmployeeID, rObjMessage, rStrSort)

      Return lstHandoverItems

    Catch ex As SqlException
      Return lstHandoverItems
      Throw
    End Try

  End Function


#End Region

End Class
