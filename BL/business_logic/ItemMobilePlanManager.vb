Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Data.SqlClient.SqlTransaction

Public Class ItemMobilePlanManager

#Region "Constructors"

  Private Sub New()
  End Sub

#End Region

#Region "Public Methods (ItemMobilePlan)"

  Private Shared Function CacheSettingItemMobilePlan(ByVal rStrSection As String) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section set OrgStruct Cache Setting.                                         ---
    '-----------------------------------------------------------------------------------------

    Return GeneralManager.GetCurrentCompanyCode + " " + rStrSection

  End Function

  Public Shared Function GetAutoMobilePlanSysNo(ByVal rStrPrefix As String, ByVal rLngLastReadyNumber As Long, ByVal rStrSuffix As String, ByVal rStrFormat As String) As String

    Return Trim(rStrPrefix & Format(rLngLastReadyNumber, rStrFormat) & rStrSuffix)

  End Function

  Public Shared Function GetItemMobilePlanCodeBySysNo(ByVal rStrMobilePlanSysNo As String, _
                                            ByRef rObjMessage As MessageObject) As String

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Item                                                       ---
    '-----------------------------------------------------------------------------------------
    GetItemMobilePlanCodeBySysNo = ""
    Try

      rObjMessage = New MessageObject()
      GetItemMobilePlanCodeBySysNo = ItemMobilePlanDB.GetItemMobilePlanCodeBySysNo(GeneralManager.GetCurrentCompanyCode, rStrMobilePlanSysNo, rObjMessage)

      If GetItemMobilePlanCodeBySysNo = "" Then
        rObjMessage.MsgCode = "NoDataIsRetrieved"
      End If

      Return GetItemMobilePlanCodeBySysNo

    Catch ex As Exception
      Return GetItemMobilePlanCodeBySysNo
      Throw
    End Try

  End Function

  Public Shared Function GetItemMobilePlan(ByVal rStrCode As String, _
                                            ByRef rObjMessage As MessageObject) As ItemMobilePlan

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Item                                                       ---
    '-----------------------------------------------------------------------------------------

    Dim objItemMobilePlan As ItemMobilePlan = Nothing

    Try

      rObjMessage = New MessageObject()
      objItemMobilePlan = ItemMobilePlanDB.GetItemMobilePlan(GeneralManager.GetCurrentCompanyCode, rStrCode, rObjMessage)

      If objItemMobilePlan Is Nothing Then
        rObjMessage.MsgCode = "NoDataIsRetrieved"
      End If

      Return objItemMobilePlan

    Catch ex As Exception
      Return objItemMobilePlan
      Throw
    End Try

  End Function

  Public Shared Sub UpdateMobilePlanDetailContractStatus(ByRef rObjItemMobilePlanDetail As ItemMobilePlanDetail)
    '----------------------------------------------------------------------------------------------
    '---  This section update Contract_Status and Contract_Status field based on specific logic ---
    '----------------------------------------------------------------------------------------------
    If rObjItemMobilePlanDetail.PeriodStart_Date.Length > 0 _
      AndAlso rObjItemMobilePlanDetail.PeriodEnd_Date.Length > 0 _
      AndAlso rObjItemMobilePlanDetail.Status = "A" _
      AndAlso Now.Date >= CDate(rObjItemMobilePlanDetail.PeriodStart_Date) _
      AndAlso Now.Date <= CDate(rObjItemMobilePlanDetail.PeriodEnd_Date) Then
      rObjItemMobilePlanDetail.Contract_Status = "Y"
      rObjItemMobilePlanDetail.Contract_Status_Desc = "Yes"
    Else
      rObjItemMobilePlanDetail.Contract_Status = "N"
      rObjItemMobilePlanDetail.Contract_Status_Desc = "No"
    End If
  End Sub

  Public Shared Function GetItemMobilePlanList(ByVal rStrItemCode As String, ByVal rStrAccountNo As String, ByVal rStrPhoneNo As String, ByVal rStrProviderCode As String, ByVal rStrStatus As String, ByVal rStrCompany As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of ItemMobilePlan)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Item browse.                                            ---
    '-----------------------------------------------------------------------------------------

    Dim lstItem As List(Of ItemMobilePlan) = New List(Of ItemMobilePlan)

    Try

      rObjMessage = New MessageObject()
      lstItem = ItemMobilePlanDB.GetItemMobilePlanList(GeneralManager.GetCurrentCompanyCode, rStrItemCode, rStrAccountNo, rStrPhoneNo, rStrProviderCode, rStrStatus, rStrCompany, rObjMessage, rStrSort)
      Return lstItem

    Catch ex As Exception
      Return lstItem
      Throw
    End Try

  End Function


  Public Shared Function InsertUpdateItemMobilePlan(ByVal rObjItemMobilePlan As ItemMobilePlan) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs master insertion/updating.                              ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      rObjItemMobilePlan.Item_Code = If(GeneralManager.GetIsUpperCaseCodeConfig, UCase(rObjItemMobilePlan.Item_Code), rObjItemMobilePlan.Item_Code)
      rObjItemMobilePlan.Created_By = GeneralManager.GetCurrentUserID
      rObjItemMobilePlan.LastUpdated_By = GeneralManager.GetCurrentUserID

      Call ItemMobilePlanDB.InsertUpdateItemMobilePlan(rObjItemMobilePlan, objMessage)

      CacheManager.RemoveCache(ItemMobilePlanManager.CacheSettingItemMobilePlan(ItemMobilePlanManager.GetItemMobilePlanObjectProperty().Section_ID))
      '--- release lock
      If (rObjItemMobilePlan.Action = "UPDATE") Then
        objLocking = New Locking()
        objLocking.Company_Code = rObjItemMobilePlan.Company_Code
        objLocking.Section_ID = rObjItemMobilePlan.Section_ID
        objLocking.Record_ID = rObjItemMobilePlan.Item_Code
        Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      End If
      '--- end of releasing lock

      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function

  Public Shared Function DeleteItemMobilePlan(ByVal rObjItemMobilePlan As ItemMobilePlan) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs master deletion.                                        ---
    '---  2. Please note that cache is being used.                                         ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      Call ItemMobilePlanDB.DeleteItemMobilePlan(rObjItemMobilePlan, objMessage)
      CacheManager.RemoveCache(ItemMobilePlanManager.CacheSettingItemMobilePlan(ItemMobilePlanManager.GetItemMobilePlanObjectProperty().Section_ID))

      '--- release lock
      objLocking = New Locking()
      objLocking.Company_Code = rObjItemMobilePlan.Company_Code
      objLocking.Section_ID = rObjItemMobilePlan.Section_ID
      objLocking.Record_ID = rObjItemMobilePlan.Item_Code
      Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      '--- end of releasing lock

      Return objMessage

    Catch ex As Exception
      Return objMessage
      Throw
    End Try

  End Function


  Public Shared Function GetItemMobilePlanObjectProperty() As ItemMobilePhone

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs configuration/setting of Employee property.               ---
    '-----------------------------------------------------------------------------------------

    Dim obj As ItemMobilePhone = New ItemMobilePhone()
    obj.Section_ID = "ITEMMOBILEPLANHEAD"

    Return obj

  End Function

  Public Shared Function UpdateMobilePlanDetail(ByVal rStrItemSysNo As String, ByVal rStrStatus As String) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs Handover Status updating.                               ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()

      Call ItemMobilePlanDB.UpdateMobilePlanDetail(GeneralManager.GetCurrentCompanyCode(), rStrItemSysNo, rStrStatus, objMessage)

      Return objMessage

    Catch ex As SqlException
      'Return objMessage
      Throw
    End Try

  End Function

#End Region

#Region "Public Methods (Mobile Plan Value Added Service)"

  Public Shared Function GetDefaultValueAddedServices( _
                                            ByRef rObjMessage As MessageObject) As List(Of ItemMobilePlanValueAdded)

    '-----------------------------------------------------------------------------------------
    '---  1. This section binds Item                                                       ---
    '-----------------------------------------------------------------------------------------

    Dim lstItemMobilePlanValueAdded As List(Of ItemMobilePlanValueAdded) = Nothing

    Try

      rObjMessage = New MessageObject()
      lstItemMobilePlanValueAdded = ItemMobilePlanDB.GetDefaultValueAddedServices(GeneralManager.GetCurrentCompanyCode, rObjMessage)


      Return lstItemMobilePlanValueAdded

    Catch ex As Exception
      Return lstItemMobilePlanValueAdded
      Throw
    End Try

  End Function
#End Region
End Class
