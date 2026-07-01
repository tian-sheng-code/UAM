Imports Microsoft.VisualBasic
Imports System.Collections.Generic

Public Class EPSInputParameter
  Public ApproverEmail As String
  Public ApproverName As String
  Public RequestSysNo As String
  Public RequestStatus As String
  Public TransNo As String
  Public ApprovalStatus As String
  Public Remarks As String
  Public Files As Dictionary(Of String, Byte())
End Class

Public Enum EPSRequestType
  ITEM_REQUEST = 1
  SYSTEM_REQUEST = 2
    PURCHASE_REQUEST = 3
    BANKACCOUNT_CONFIRMATION = 4
End Enum