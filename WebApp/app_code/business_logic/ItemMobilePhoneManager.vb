Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Data.SqlClient.SqlTransaction

Public Class ItemMobilePhoneManager

#Region "Constructors"

  Private Sub New()
  End Sub

#End Region

#Region "Public Methods (ItemMobilePhone)"

  Private Shared Function CacheSettingItemMobilePhone(ByVal rStrSection As String) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section set OrgStruct Cache Setting.                                         ---
    '-----------------------------------------------------------------------------------------

    Return GeneralManager.GetCurrentCompanyCode + " " + rStrSection

  End Function

  Public Shared Function GetAutoMobilePhoneSysNo(ByVal rStrPrefix As String, ByVal rLngLastReadyNumber As Long, ByVal rStrSuffix As String, ByVal rStrFormat As String) As String

    Return Trim(rStrPrefix & Format(rLngLastReadyNumber, rStrFormat) & rStrSuffix)

  End Function

  Public Shared Function GetItemMobilePhone(ByVal rStrCode As String, _
                                            ByRef rObjMessage As MessageObject) As ItemMobilePhone

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Item                                                       ---
    '-----------------------------------------------------------------------------------------

    Dim objItemMobilePhone As ItemMobilePhone = Nothing

    Try

      rObjMessage = New MessageObject()
      objItemMobilePhone = ItemMobilePhoneDB.GetItemMobilePhone(GeneralManager.GetCurrentCompanyCode, rStrCode, rObjMessage)

      If objItemMobilePhone Is Nothing Then
        rObjMessage.MsgCode = "NoDataIsRetrieved"
      End If

      Return objItemMobilePhone

    Catch ex As Exception
      Return objItemMobilePhone
      Throw
    End Try

  End Function

  Public Shared Function GetItemMobilePhoneList(ByVal rStrItemCode As String, ByVal rStrModel As String, ByVal rStrBrandCode As String, ByVal rStrProviderCode As String, ByVal rStrIMEINo As String, ByVal rStrStatus As String, ByVal rStrCompany As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of ItemMobilePhone)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Item browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim lstItem As List(Of ItemMobilePhone) = New List(Of ItemMobilePhone)

    Try

      rObjMessage = New MessageObject()
      lstItem = ItemMobilePhoneDB.GetItemMobilePhoneList(GeneralManager.GetCurrentCompanyCode, rStrItemCode, rStrModel, rStrBrandCode, rStrProviderCode, rStrIMEINo, rStrStatus, rStrCompany, rObjMessage, rStrSort)
      Return lstItem

    Catch ex As Exception
      Return lstItem
      Throw
    End Try

  End Function


  Public Shared Function InsertUpdateItemMobilePhone(ByVal rObjItemMobilePhone As ItemMobilePhone) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs master insertion/updating.                              ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      rObjItemMobilePhone.Item_Code = If(GeneralManager.GetIsUpperCaseCodeConfig, UCase(rObjItemMobilePhone.Item_Code), rObjItemMobilePhone.Item_Code)
      rObjItemMobilePhone.Created_By = GeneralManager.GetCurrentUserID
      rObjItemMobilePhone.LastUpdated_By = GeneralManager.GetCurrentUserID

      Call ItemMobilePhoneDB.InsertUpdateItemMobilePhone(rObjItemMobilePhone, objMessage)

      CacheManager.RemoveCache(ItemMobilePhoneManager.CacheSettingItemMobilePhone(ItemMobilePhoneManager.GetItemMobilePhoneObjectProperty().Section_ID))
      '--- release lock
      If (rObjItemMobilePhone.Action = "UPDATE") Then
        objLocking = New Locking()
        objLocking.Company_Code = rObjItemMobilePhone.Company_Code
        objLocking.Section_ID = rObjItemMobilePhone.Section_ID
        objLocking.Record_ID = rObjItemMobilePhone.Item_Code
        Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      End If
      '--- end of releasing lock

      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function DeleteItemMobilePhone(ByVal rObjItemMobilePhone As ItemMobilePhone) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs master deletion.                                        ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      Call ItemMobilePhoneDB.DeleteItemMobilePhone(rObjItemMobilePhone, objMessage)
      CacheManager.RemoveCache(ItemMobilePhoneManager.CacheSettingItemMobilePhone(ItemMobilePhoneManager.GetItemMobilePhoneObjectProperty().Section_ID))

      '--- release lock
      objLocking = New Locking()
      objLocking.Company_Code = rObjItemMobilePhone.Company_Code
      objLocking.Section_ID = rObjItemMobilePhone.Section_ID
      objLocking.Record_ID = rObjItemMobilePhone.Item_Code
      Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      '--- end of releasing lock

      Return objMessage

    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function 

  Public Shared Function GetItemMobilePhoneObjectProperty() As ItemMobilePhone

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs configuration/setting of Employee property.               ---
    '-----------------------------------------------------------------------------------------

    Dim obj As ItemMobilePhone = New ItemMobilePhone()
    obj.Section_ID = "ITEMMOBILEPHONEHEAD"

    Return obj

  End Function

  Public Shared Function GetItemMobilePhoneFromPlan(ByVal rStrItemSysNo As String, ByVal rStrSort As String, ByRef rObjMessage As MessageObject) As DataSet
    Try
      Return ItemMobilePhoneDB.GetItemMobilePhoneFromPlan(GeneralManager.GetCurrentCompanyCode, rStrItemSysNo, rStrSort, rObjMessage)

    Catch ex As Exception

    End Try

    Return Nothing
  End Function
#End Region


End Class
