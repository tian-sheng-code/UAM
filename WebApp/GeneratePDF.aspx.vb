
Partial Class GeneratePDF
    Inherits System.Web.UI.Page

  Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

    Session("gSessionLogin") = UserManager.GetUser("ADMIN", Nothing)
    Session("gSessionLogin").Login = "Y"
    Session("gSessionLogin").Culture_Code = "en-US"
    'For i As Integer = 1218 To 1227
    '  If i.ToString.Length = 3 Then
    '    ReportManager.SaveItemApprovalForm("REQ-000" & i.ToString)
    '  Else
    '    ReportManager.SaveItemApprovalForm("REQ-00" & i.ToString)
    '  End If
    'Next
    ReportManager.SaveItemApprovalForm("REQ-000555")
    'ReportManager.SaveSystemApprovalForm("MS0107", "STANDARD_APPROVALFORM", "WI-40", "WI-40")
    'ReportManager.SaveSystemApprovalForm("MS0060", "HDPT_APPROVALFORM", "MMH-98", "9060450")
    'ReportManager.SaveSystemApprovalForm("MS0001", "STANDARD_APPROVALFORM", "WI-40", "WI-40")
  End Sub
End Class
