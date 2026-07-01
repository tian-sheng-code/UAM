Imports Microsoft.VisualBasic

Public Class UAMRequestParameter
  Public RequestNo As String = String.Empty
  Public RequestForm As String = String.Empty
  Public EmpID As String = String.Empty
  Public EmpName As String = String.Empty
  Public SystemCode As String = String.Empty
  Public SystemDescription As String = String.Empty
  Public RequestStatus As String = String.Empty
  Public RequestCategory As String = String.Empty
  Public RequesterName As String = String.Empty
  Public RequestType As EPSRequestType = -1
  'to send email for item details, know when passed from ProcessedEmailHandler only
  Public HandoverItem As HandoverItem = Nothing
End Class
