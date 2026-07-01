Imports Microsoft.VisualBasic
Imports System.Collections.Generic

<Serializable> Public Class ApprovalInfo

#Region "Constructors"
  Public Sub New()
  End Sub

#End Region

#Region "Public Variables"
  Public Requester As Approver
  Public Reviewer As Approver
  Public HOD As Approver
  Public TopManagement As Approver
#End Region
  Class Approver
    Public Status As String = "Pending"
    Public By As String = ""
    Public ApproveDate As String = ""
    Public Remark As String = ""
  End Class

End Class

