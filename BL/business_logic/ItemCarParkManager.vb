Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Data.SqlClient.SqlTransaction

Public Class ItemCarParkManager

#Region "Constructors"

  Private Sub New()
  End Sub

#End Region

#Region "Public Methods (ItemCarPark)"

  Private Shared Function CacheSettingItemCarPark(ByVal rStrSection As String) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section set OrgStruct Cache Setting.                                         ---
    '-----------------------------------------------------------------------------------------

    Return GeneralManager.GetCurrentCompanyCode + " " + rStrSection

  End Function

  Public Shared Function GetAutoCarParkSysNo(ByVal rStrPrefix As String, ByVal rLngLastReadyNumber As Long, ByVal rStrSuffix As String, ByVal rStrFormat As String) As String

    Return Trim(rStrPrefix & Format(rLngLastReadyNumber, rStrFormat) & rStrSuffix)

  End Function

  Public Shared Function GetItemCarPark(ByVal rStrCode As String, _
                                            ByRef rObjMessage As MessageObject) As ItemCarPark

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Item                                                       ---
    '-----------------------------------------------------------------------------------------

    Dim objItemCarPark As ItemCarPark = Nothing

    Try

      rObjMessage = New MessageObject()
      objItemCarPark = ItemCarParkDB.GetItemCarPark(GeneralManager.GetCurrentCompanyCode, rStrCode, rObjMessage)

      If objItemCarPark Is Nothing Then
        rObjMessage.MsgCode = "NoDataIsRetrieved"
      End If

      Return objItemCarPark

    Catch ex As Exception
      Return objItemCarPark
      Throw
    End Try

  End Function

  Public Shared Function GetItemCarParkList(ByVal rStrItemCode As String, ByVal rStrIUCode As String, ByVal rStrCarPlateNo As String, ByVal rStrStatus As String, ByVal rStrCompany As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of ItemCarPark)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Item browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim lstItem As List(Of ItemCarPark) = New List(Of ItemCarPark)

    Try

      rObjMessage = New MessageObject()
      lstItem = ItemCarParkDB.GetItemCarParkList(GeneralManager.GetCurrentCompanyCode, rStrItemCode, rStrIUCode, rStrCarPlateNo, rStrStatus, rStrCompany, rObjMessage, rStrSort)
      Return lstItem

    Catch ex As Exception
      Return lstItem
      Throw
    End Try

  End Function


  Public Shared Function InsertUpdateItemCarPark(ByVal rObjItemCarPark As ItemCarPark) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs master insertion/updating.                              ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      rObjItemCarPark.Item_Code = If(GeneralManager.GetIsUpperCaseCodeConfig, UCase(rObjItemCarPark.Item_Code), rObjItemCarPark.Item_Code)
      rObjItemCarPark.Created_By = GeneralManager.GetCurrentUserID
      rObjItemCarPark.LastUpdated_By = GeneralManager.GetCurrentUserID

      Call ItemCarParkDB.InsertUpdateItemCarPark(rObjItemCarPark, objMessage)

      CacheManager.RemoveCache(ItemCarParkManager.CacheSettingItemCarPark(ItemCarParkManager.GetItemCarParkObjectProperty().Section_ID))
      '--- release lock
      If (rObjItemCarPark.Action = "UPDATE") Then
        objLocking = New Locking()
        objLocking.Company_Code = rObjItemCarPark.Company_Code
        objLocking.Section_ID = rObjItemCarPark.Section_ID
        objLocking.Record_ID = rObjItemCarPark.Item_Code
        Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      End If
      '--- end of releasing lock

      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function DeleteItemCarPark(ByVal rObjItemCarPark As ItemCarPark) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs master deletion.                                        ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      Call ItemCarParkDB.DeleteItemCarPark(rObjItemCarPark, objMessage)
      CacheManager.RemoveCache(ItemCarParkManager.CacheSettingItemCarPark(ItemCarParkManager.GetItemCarParkObjectProperty().Section_ID))

      '--- release lock
      objLocking = New Locking()
      objLocking.Company_Code = rObjItemCarPark.Company_Code
      objLocking.Section_ID = rObjItemCarPark.Section_ID
      objLocking.Record_ID = rObjItemCarPark.Item_Code
      Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      '--- end of releasing lock

      Return objMessage

    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function


  Public Shared Function GetItemCarParkObjectProperty() As ItemCarPark

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs configuration/setting of Employee property.               ---
    '-----------------------------------------------------------------------------------------

    Dim obj As ItemCarPark = New ItemCarPark()
    obj.Section_ID = "ITEMCARPARKHEAD"

    Return obj

  End Function

#End Region


End Class
