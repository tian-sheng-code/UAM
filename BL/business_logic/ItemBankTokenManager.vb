Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic

Public Class ItemBankTokenManager

#Region "Private Methods (ItemBankToken)"

  Private Shared Function CacheSettingItemBankToken(ByVal rStrSection As String) As String
    Return GeneralManager.GetCurrentCompanyCode + " " + rStrSection
  End Function

#End Region


#Region "Public Methods (ItemBankToken)"

  Public Shared Function GetAutoSysNo(ByVal rStrPrefix As String, ByVal rLngLastReadyNumber As Long, ByVal rStrSuffix As String, ByVal rStrFormat As String) As String
    Return Trim(rStrPrefix & Format(rLngLastReadyNumber, rStrFormat) & rStrSuffix)
  End Function

  Public Shared Function GetItemBankToken(ByVal rStrCode As String, ByRef rObjMessage As MessageObject) As ItemBankToken
    Dim objItemBankToken As ItemBankToken = Nothing
    Try
      rObjMessage = New MessageObject()
      objItemBankToken = ItemBankTokenDB.GetItemBankToken(GeneralManager.GetCurrentCompanyCode, rStrCode, rObjMessage)
      If objItemBankToken Is Nothing Then
        rObjMessage.MsgCode = "NoDataIsRetrieved"
      End If
      Return objItemBankToken
    Catch ex As Exception
      Return objItemBankToken
    End Try
  End Function

  Public Shared Function GetItemBankTokenList(ByVal rStrBankCode As String, _
                                              ByVal rStrLocationCode As String, ByVal rStrOrgStructCode As String, _
                                              ByVal rStrEntityGroup As String, ByVal rStrBankTokenRefNo As String, _
                                              ByVal rStrEmpID As String, _
                                              ByVal rStrStatus As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of ItemBankToken)
    Dim lstItemBankToken As List(Of ItemBankToken) = New List(Of ItemBankToken)
    Try
      rObjMessage = New MessageObject()
            lstItemBankToken = ItemBankTokenDB.GetItemBankTokenList(GeneralManager.GetCurrentCompanyCode, rStrBankCode, rStrLocationCode, rStrOrgStructCode, rStrEntityGroup, rStrBankTokenRefNo, rStrEmpID, rStrStatus, rObjMessage, rStrSort)

            If (String.IsNullOrEmpty(rStrBankTokenRefNo)) Then

                Dim objGroupBTNPayroll As User = UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupBTNonePayroll, rObjMessage)
                Dim objGroupBTPayroll As User = UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupBTPayroll, rObjMessage)

                For Each bt As ItemBankToken In lstItemBankToken.ToList
                    If objGroupBTNPayroll IsNot Nothing And objGroupBTPayroll Is Nothing And bt.Banktoken_type = "Payroll" Then
                        lstItemBankToken.Remove(bt)
                    ElseIf objGroupBTNPayroll Is Nothing And objGroupBTPayroll IsNot Nothing And bt.Banktoken_type = "Non-Payroll" Then
                        lstItemBankToken.Remove(bt)
                    End If
                Next
            End If


            Return lstItemBankToken
    Catch ex As Exception
      Return lstItemBankToken
    End Try
  End Function

  Public Shared Function GetItemBankTokenDetailList(ByVal rStrSysNo As String, ByVal rStrEntityGroup As String, ByRef rObjMessage As MessageObject, _
                                                    ByVal rStrSort As String, Optional ByVal rblnCheckAccess As Boolean = False) As List(Of ItemBankTokenDetail)
    Dim lstItemBankTokenDetail As List(Of ItemBankTokenDetail) = New List(Of ItemBankTokenDetail)
    Try
      rObjMessage = New MessageObject()
      lstItemBankTokenDetail = ItemBankTokenDB.GetItemBankTokenDetailList(GeneralManager.GetCurrentCompanyCode, rStrSysNo, rStrEntityGroup, rObjMessage, rStrSort, rblnCheckAccess)
      Return lstItemBankTokenDetail
    Catch ex As Exception
      Return lstItemBankTokenDetail
    End Try
  End Function

    Public Shared Function GetRequestItemBankToken(ByVal rStrSysNo As String, ByVal rStrEntityGroup As String,
                                                 ByVal rStrEmployeeID As String, ByRef rObjMessage As MessageObject) As List(Of RequestItem)
        Dim lstRequestItem As List(Of RequestItem) = New List(Of RequestItem)
        Try
            rObjMessage = New MessageObject()
            lstRequestItem = ItemBankTokenDB.GetRequestItemBankToken(GeneralManager.GetCurrentCompanyCode, rStrSysNo, rStrEntityGroup, rStrEmployeeID, rObjMessage)
            Return lstRequestItem
        Catch ex As Exception
            Return lstRequestItem
        End Try
    End Function

    Public Shared Function GetRequestItemBankTokenType(ByVal rStrRequest_SysNo As String, ByRef rObjMessage As MessageObject) As String
        Dim lstRequestItem As List(Of RequestItem) = New List(Of RequestItem)
        Try
            lstRequestItem = ItemBankTokenDB.GetRequestTypeItemBankToken(rStrRequest_SysNo, rObjMessage)
            If (lstRequestItem.Count > 0) Then
                Return lstRequestItem(0).BankToken_Request_Type
            End If
            Return ""
        Catch ex As Exception
            Return ""
        End Try
    End Function



    Public Shared Function GetItemBankTokenDetailListForSelection(ByVal rStrEntityGroupCode As String, ByVal rStrBankCode As String, _
                                                                ByVal rStrLocationCode As String, ByVal rStrOrgStructCode As String, _
                                                                ByRef rObjMessage As MessageObject, ByVal rStrSort As String _
                                                                ) As List(Of RequestItem)
    Dim lstItemBankTokenDetail As List(Of RequestItem) = New List(Of RequestItem)
    Try
      rObjMessage = New MessageObject()
      lstItemBankTokenDetail = ItemBankTokenDB.GetItemBankTokenDetailListForSelection(GeneralManager.GetCurrentCompanyCode, rStrEntityGroupCode, rStrBankCode, rStrLocationCode, rStrOrgStructCode, rObjMessage, rStrSort)
      Return lstItemBankTokenDetail
    Catch ex As Exception
      Return lstItemBankTokenDetail
    End Try
  End Function

  Public Shared Function InsertUpdateItemBankToken(ByVal rObjItemBankToken As ItemBankToken) As MessageObject
    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing
    Try
      objMessage = New MessageObject()
      rObjItemBankToken.Item_Code = If(GeneralManager.GetIsUpperCaseCodeConfig, UCase(rObjItemBankToken.Item_Code), rObjItemBankToken.Item_Code)
      rObjItemBankToken.Created_By = GeneralManager.GetCurrentUserID
      rObjItemBankToken.LastUpdated_By = GeneralManager.GetCurrentUserID
      Call ItemBankTokenDB.InsertUpdateItemBankToken(rObjItemBankToken, objMessage)
      CacheManager.RemoveCache(ItemBankTokenManager.CacheSettingItemBankToken(ItemBankTokenManager.GetItemBankTokenObjectProperty().Section_ID))
      '--- release lock
      If (rObjItemBankToken.Action = "UPDATE") Then
        objLocking = New Locking()
        objLocking.Company_Code = rObjItemBankToken.Company_Code
        objLocking.Section_ID = rObjItemBankToken.Section_ID
        objLocking.Record_ID = rObjItemBankToken.BankToken_SysNo
        Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      End If
      '--- end of releasing lock
      Return objMessage
    Catch ex As Exception
      Return objMessage
    End Try
  End Function

  Public Shared Function DeleteItemBankToken(ByVal rObjItemBankToken As ItemBankToken) As MessageObject
    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing
    Try
      objMessage = New MessageObject()
      Call ItemBankTokenDB.DeleteItemBankToken(rObjItemBankToken, objMessage)
      CacheManager.RemoveCache(ItemBankTokenManager.CacheSettingItemBankToken(ItemBankTokenManager.GetItemBankTokenObjectProperty().Section_ID))
      '--- release lock
      objLocking = New Locking()
      objLocking.Company_Code = rObjItemBankToken.Company_Code
      objLocking.Section_ID = rObjItemBankToken.Section_ID
      objLocking.Record_ID = rObjItemBankToken.BankToken_SysNo
      Call LockingManager.DeleteLockingRegardlessUser(objLocking, objMessage)
      '--- end of releasing lock
      Return objMessage
    Catch ex As Exception
      Return objMessage
    End Try
  End Function

  Public Shared Function GetItemBankTokenObjectProperty() As ItemBankToken
    Dim obj As ItemBankToken = New ItemBankToken
    obj.Section_ID = "ITEMBANKTOKEN"
    Return obj
  End Function

#End Region


#Region "Public Methods (Item Bank Token Detail)"

  Public Shared Function InsertUpdateItemBankTokenDetailByRequestSysNo(ByVal rStrRequestSysNo As String) As MessageObject

    Dim objMessage As MessageObject = Nothing
    Try
      objMessage = New MessageObject()

      Call ItemBankTokenDB.InsertUpdateItemBankTokenDetailByRequestSysNo(rStrRequestSysNo, objMessage)
     
      Return objMessage
    Catch ex As Exception
      Return objMessage
    End Try
  End Function

#End Region

#Region "Public Methods (Employee)"

  Public Shared Function GetItemBankTokenListByEmployee(ByVal rStrEmpID As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of RequestItem)
    Dim lstItemBankTokenEmployeeList As List(Of RequestItem) = New List(Of RequestItem)
    Try
      rObjMessage = New MessageObject()
      lstItemBankTokenEmployeeList = ItemBankTokenDB.GetItemBankTokenListByEmployee(GeneralManager.GetCurrentCompanyCode, rStrEmpID, rObjMessage, rStrSort)
      Return lstItemBankTokenEmployeeList
    Catch ex As Exception
      Return lstItemBankTokenEmployeeList
    End Try
  End Function


  Public Shared Function GetItemBankTokenEmployeeList(ByVal rStrEntityGroupCode As String, ByVal rStrBankCode As String, ByVal rStrLocationCode As String, ByVal rStrOrgStructCode As String, ByRef rObjMessage As MessageObject, ByVal rStrSort As String) As List(Of RequestItem)
    Dim lstItemBankTokenEmployeeList As List(Of RequestItem) = New List(Of RequestItem)
    Try
      rObjMessage = New MessageObject()
      lstItemBankTokenEmployeeList = ItemBankTokenDB.GetItemBankTokenEmployeeList(GeneralManager.GetCurrentCompanyCode, rStrEntityGroupCode, rStrBankCode, rStrLocationCode, rStrOrgStructCode, rObjMessage, rStrSort)
      Return lstItemBankTokenEmployeeList
    Catch ex As Exception
      Return lstItemBankTokenEmployeeList
    End Try
  End Function

#End Region

End Class