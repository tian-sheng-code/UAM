Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Data.SqlClient.SqlTransaction

Public Class ExitClearanceRemarkManager

#Region "Constructors"

  Private Sub New()
  End Sub

#End Region

#Region "Public Functions (Exit Clearance Remark)"

  Public Shared Function GetExitClearanceRemarks(ByVal rStrExitClearanceSysNo As String, ByRef rObjMessage As MessageObject) As List(Of ExitClearanceRemark)
    Dim lstExitClearanceRemark As List(Of ExitClearanceRemark) = New List(Of ExitClearanceRemark)
    Dim objExitClearanceRemark As ExitClearanceRemark = Nothing
    Try

      rObjMessage = New MessageObject()

      lstExitClearanceRemark = ExitClearanceRemarkDB.GetExitClearanceRemarks(GeneralManager.GetCurrentCompanyCode, rStrExitClearanceSysNo, rObjMessage)

      Return lstExitClearanceRemark

    Catch ex As SqlException
      Return lstExitClearanceRemark
      Throw
    End Try
  End Function

  Public Shared Function UpdateExitClearanceRemark(ByVal rObjExitClearanceRemark As ExitClearanceRemark, ByVal rConSQL As SqlConnection, ByVal rTrnSQL As SqlTransaction) As MessageObject

    '-----------------------------------------------------------------------------------------
    '---  1. This section performs update                              ---
    '-----------------------------------------------------------------------------------------

    Dim objLocking As Locking = Nothing
    Dim objMessage As MessageObject = Nothing

    Try

      objMessage = New MessageObject()
      rObjExitClearanceRemark.Company_Code = GeneralManager.GetCurrentCompanyCode

      Call ExitClearanceRemarkDB.UpdateExitClearanceRemark(rObjExitClearanceRemark, rConSQL, rTrnSQL, objMessage)

      'DELETE REQUEST ITEM (Status: A (Active), P (Pending), R(Rejected), D(Draft)
      'Set Request Item as Inactive and Delete Approval
      Dim objExitClearance As ExitClearance = ExitClearanceManager.GetExitClearance(rObjExitClearanceRemark.ExitClearance_SysNo, objMessage)
      Dim lstRequestItem As List(Of RequestItem) = RequestItemManager.GetRequestItems(objExitClearance.Employee_ID, "", "", "", "", "", "", "", "", "", "", "", False, "", objMessage, True)
      For i = 0 To lstRequestItem.Count - 1
        If lstRequestItem(i).Request_Status = GeneralManager.GetRequestStatusNew Or _
          lstRequestItem(i).Request_Status = GeneralManager.GetRequestStatusPendingItemProviderReview Or _
          lstRequestItem(i).Request_Status = GeneralManager.GetRequestStatusPendingHODApproval Or _
          lstRequestItem(i).Request_Status = GeneralManager.GetRequestStatusPendingTopManagementApproval Or _
          lstRequestItem(i).Request_Status = GeneralManager.GetRequestStatusPendingHandover Or _
          lstRequestItem(i).Request_Status = GeneralManager.GetRequestStatusRejected Then
          Dim objRequestItem As RequestItem = RequestItemManager.GetRequestItem(lstRequestItem(i).Request_SysNo, objMessage)
          objRequestItem.Previous_Status = objRequestItem.Request_Status 
          objRequestItem.Request_Status = GeneralManager.GetRequestItemStatusInactive
          If lstRequestItem(i).Request_Status = GeneralManager.GetRequestStatusPendingHandover Then
            Dim lstHandover As List(Of HandoverItem) = HandoverItemManager.GetHandoverItems("", "", "", "", "", lstRequestItem(i).Request_RefNo, "", "", "", "", "", "", "", objMessage)
            For j = 0 To lstHandover.Count - 1
              If lstHandover(j).Status <> GeneralManager.GetHandoverItemStatusInactive Then
                objRequestItem.Request_Status = GeneralManager.GetRequestItemStatusFulfilled
                Exit For 
              End If 
            Next


          End If
          objMessage = RequestItemManager.UpdateRequestStatus(objRequestItem, True)

        End If
      Next

      objMessage.ReturnKey = rObjExitClearanceRemark.ExitClearanceHandler_Code
      Return objMessage

    Catch ex As SqlException
      Return objMessage
      Throw
    End Try

  End Function
#End Region
End Class
