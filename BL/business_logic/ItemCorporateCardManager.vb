Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Data.SqlClient.SqlTransaction

Public Class ItemCorporateCardManager

#Region "Constructors"

  Private Sub New()
  End Sub

#End Region

#Region "Public Methods (ItemCorporateCard)"

  Private Shared Function CacheSettingItemCorporateCard(ByVal rStrSection As String) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section set OrgStruct Cache Setting.                                         ---
    '-----------------------------------------------------------------------------------------

    Return GeneralManager.GetCurrentCompanyCode + " " + rStrSection

  End Function

  Public Shared Function GetAutoCorporateCardSysNo(ByVal rStrPrefix As String, ByVal rLngLastReadyNumber As Long, ByVal rStrSuffix As String, ByVal rStrFormat As String) As String

    Return Trim(rStrPrefix & Format(rLngLastReadyNumber, rStrFormat) & rStrSuffix)

  End Function

  Public Shared Function GetItemCorporateCard(ByVal rStrCode As String, _
                                            ByRef rObjMessage As MessageObject) As ItemCorporateCard

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Item                                                       ---
    '-----------------------------------------------------------------------------------------

    Dim objItemCorporateCard As ItemCorporateCard = Nothing

    Try

      rObjMessage = New MessageObject()
      objItemCorporateCard = ItemCorporateCardDB.GetItemCorporateCard(GeneralManager.GetCurrentCompanyCode, rStrCode, rObjMessage)

      If objItemCorporateCard Is Nothing Then
        rObjMessage.MsgCode = "NoDataIsRetrieved"
      End If

      Return objItemCorporateCard

    Catch ex As Exception
      Return objItemCorporateCard
      Throw
    End Try

  End Function

  Public Shared Function GetItemCorporateCardList(ByVal rStrItemCode As String, ByVal rStrBank As String, ByVal rStrCardNo As String, ByVal rStrStatus As String, ByVal rStrCompany As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of ItemCorporateCard)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Item browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim lstItem As List(Of ItemCorporateCard) = New List(Of ItemCorporateCard)

    Try

      rObjMessage = New MessageObject()
      lstItem = ItemCorporateCardDB.GetItemCorporateCardList(GeneralManager.GetCurrentCompanyCode, rStrItemCode, rStrBank, rStrCardNo, rStrStatus, rStrCompany, rObjMessage, rStrSort)
      Return lstItem

    Catch ex As Exception
      Return lstItem
      Throw
    End Try

  End Function


  Public Shared Function InsertUpdateItemCorporateCard(ByVal rObjItemCorporateCard As ItemCorporateCard) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs master insertion/updating.                              ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      rObjItemCorporateCard.Item_Code = If(GeneralManager.GetIsUpperCaseCodeConfig, UCase(rObjItemCorporateCard.Item_Code), rObjItemCorporateCard.Item_Code)
      rObjItemCorporateCard.Created_By = GeneralManager.GetCurrentUserID
      rObjItemCorporateCard.LastUpdated_By = GeneralManager.GetCurrentUserID

      Call ItemCorporateCardDB.InsertUpdateItemCorporateCard(rObjItemCorporateCard, objMessage)

      CacheManager.RemoveCache(ItemCorporateCardManager.CacheSettingItemCorporateCard(ItemCorporateCardManager.GetItemCorporateCardObjectProperty().Section_ID))
      '--- release lock
      If (rObjItemCorporateCard.Action = "UPDATE") Then
        objLocking = New Locking()
        objLocking.Company_Code = rObjItemCorporateCard.Company_Code
        objLocking.Section_ID = rObjItemCorporateCard.Section_ID
        objLocking.Record_ID = rObjItemCorporateCard.Item_Code
        Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      End If
      '--- end of releasing lock

      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function DeleteItemCorporateCard(ByVal rObjItemCorporateCard As ItemCorporateCard) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs master deletion.                                        ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      Call ItemCorporateCardDB.DeleteItemCorporateCard(rObjItemCorporateCard, objMessage)
      CacheManager.RemoveCache(ItemCorporateCardManager.CacheSettingItemCorporateCard(ItemCorporateCardManager.GetItemCorporateCardObjectProperty().Section_ID))

      '--- release lock
      objLocking = New Locking()
      objLocking.Company_Code = rObjItemCorporateCard.Company_Code
      objLocking.Section_ID = rObjItemCorporateCard.Section_ID
      objLocking.Record_ID = rObjItemCorporateCard.Item_Code
      Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      '--- end of releasing lock

      Return objMessage

    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function


  Public Shared Function GetItemCorporateCardObjectProperty() As ItemCorporateCard

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs configuration/setting of Employee property.               ---
    '-----------------------------------------------------------------------------------------

    Dim obj As ItemCorporateCard = New ItemCorporateCard()
    obj.Section_ID = "ITEMCORPORATECARDHEAD"

    Return obj

  End Function

#End Region


End Class
