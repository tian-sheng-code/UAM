
Partial Class ApprovalSummary
  Inherits BasePage

#Region "Page Standard"

  Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    '-----------------------------------------------------------------------------------------
    '---  1. Called when the page is being loaded.                                         ---
    '-----------------------------------------------------------------------------------------

    Call CheckSecurity()
    Call SetUserInterfaceLanguage()
    Call SetBrowserCompatibility()
    Call SetAuthorization()
    Call ExecutePageLoad()

  End Sub

  Private Sub CheckSecurity()

    '-----------------------------------------------------------------------------------------
    '---  1. This section ensures security is taken care.                                   ---
    '---  2. Object authorization will be handled by SetAuthorization sub.                 ---
    '-----------------------------------------------------------------------------------------

    Call UserManager.CheckSecurity()

  End Sub

  Private Sub SetUserInterfaceLanguage()

    '-----------------------------------------------------------------------------------------
    '---  1. This section ensures all texts are properly set in proper language.            ---
    '-----------------------------------------------------------------------------------------

    If (GeneralManager.GetIsMultiLanguageStatusConfig) Then

      '--- Set Language
      lblSearchSystemName.Text = Resources.Caption.SystemDesc
      lblSearchCompanyName.Text = Resources.Caption.SystemOwner

      lblSearchPanel.Text = Resources.Caption.SearchPanel
      cpe.CollapsedText = Resources.Caption.SearchPanel & " [+]"
      cpe.ExpandedText = Resources.Caption.SearchPanel & " [-]"

      lblPageTitle.Text = Resources.Caption.ScreenApprovalSummary
      Page.Title = Resources.Caption.ScreenApprovalSummary

      gvwSummary.Columns(0).HeaderText = Resources.Caption.SystemDesc & " ▲"
      gvwSummary.Columns(1).HeaderText = Resources.Caption.SystemOwner
      gvwSummary.Columns(2).HeaderText = Resources.Caption.NotSent
      gvwSummary.Columns(3).HeaderText = Resources.Caption.Pending
      gvwSummary.Columns(4).HeaderText = Resources.Caption.Rejected
      gvwSummary.Columns(5).HeaderText = Resources.Caption.ApprovalCondition
      gvwSummary.Columns(6).HeaderText = Resources.Caption.Approver1
      gvwSummary.Columns(7).HeaderText = Resources.Caption.Approver2
 
      gvwSummary.EmptyDataText = Resources.Message.GridNoRecord

    End If

  End Sub

  Private Sub SetBrowserCompatibility()

    '-----------------------------------------------------------------------------------------
    '---  1. This section ensures all objects are properly set nicely on browsers.          ---
    '-----------------------------------------------------------------------------------------

    If (GeneralManager.CheckBrowser(Request.Browser) = "IE") Then
      '--- Put special treatment for IE here
    Else
      '--- Put special treatment for Non-IE here
    End If

  End Sub

  Private Sub SetAuthorization()

    '-----------------------------------------------------------------------------------------
    '---  1. This section ensures enablement of objects are set properly.                   ---
    '-----------------------------------------------------------------------------------------

    Call CheckRestriction_BrowseMode_Screen()

  End Sub

  Private Sub ExecutePageLoad()

    '-----------------------------------------------------------------------------------------
    '---  1. Codes to be executed after page load.                                         ---
    '-----------------------------------------------------------------------------------------
  End Sub

#End Region

#Region "Button Action"

  Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    gvwSummary.DataBind()
  End Sub

#End Region

#Region "Sub / Function"

  Protected Sub gvwSummary_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvwSummary.RowDataBound
    If e.Row.RowType = DataControlRowType.DataRow Then
      Dim lnkSystemDesc As HyperLink = CType(e.Row.Cells(0).FindControl("lnkSystemDesc"), HyperLink)
      Dim lnkSystemCompany As HyperLink = CType(e.Row.Cells(0).FindControl("lnkSystemCompany"), HyperLink)
      Dim lnkNotSentCount As HyperLink = CType(e.Row.Cells(0).FindControl("lnkNotSentCount"), HyperLink)
      Dim lnkPendingCount As HyperLink = CType(e.Row.Cells(0).FindControl("lnkPendingCount"), HyperLink)
      Dim lnkRejectedCount As HyperLink = CType(e.Row.Cells(0).FindControl("lnkRejectedCount"), HyperLink)
      Dim lnkApprover1ByName As HyperLink = CType(e.Row.Cells(0).FindControl("lnkApprover1ByName"), HyperLink)
      Dim lnkCondition As HyperLink = CType(e.Row.Cells(5).FindControl("lnkCondition"), HyperLink)
      Dim lnkApprover2ByName As HyperLink = CType(e.Row.Cells(0).FindControl("lnkApprover2ByName"), HyperLink)

      Dim txtSystemCode As HiddenField = CType(e.Row.Cells(0).FindControl("txtSystemCode"), HiddenField)
      Dim txtNavigateUrl As HiddenField = CType(e.Row.Cells(0).FindControl("txtNavigateUrl"), HiddenField)
      If txtNavigateUrl.Value <> "" Then
        lnkSystemDesc.NavigateUrl = "~/" & txtNavigateUrl.Value & "?t=" & txtSystemCode.Value & "&sourceTable=" & GeneralManager.GetTemporaryTable
        lnkSystemCompany.NavigateUrl = "~/" & txtNavigateUrl.Value & "?t=" & txtSystemCode.Value & "&sourceTable=" & GeneralManager.GetTemporaryTable
        lnkNotSentCount.NavigateUrl = "~/" & txtNavigateUrl.Value & "?t=" & txtSystemCode.Value & "&sourceTable=" & GeneralManager.GetTemporaryTable
        lnkPendingCount.NavigateUrl = "~/" & txtNavigateUrl.Value & "?t=" & txtSystemCode.Value & "&sourceTable=" & GeneralManager.GetTemporaryTable
        lnkRejectedCount.NavigateUrl = "~/" & txtNavigateUrl.Value & "?t=" & txtSystemCode.Value & "&sourceTable=" & GeneralManager.GetTemporaryTable
        lnkCondition.NavigateUrl = "~/" & txtNavigateUrl.Value & "?t=" & txtSystemCode.Value & "&sourceTable=" & GeneralManager.GetTemporaryTable
        lnkApprover1ByName.NavigateUrl = "~/" & txtNavigateUrl.Value & "?t=" & txtSystemCode.Value & "&sourceTable=" & GeneralManager.GetTemporaryTable
        lnkApprover2ByName.NavigateUrl = "~/" & txtNavigateUrl.Value & "?t=" & txtSystemCode.Value & "&sourceTable=" & GeneralManager.GetTemporaryTable
      Else
        lnkSystemDesc.NavigateUrl = ""
        lnkSystemCompany.NavigateUrl = ""
        lnkNotSentCount.NavigateUrl = ""
        lnkPendingCount.NavigateUrl = ""
        lnkRejectedCount.NavigateUrl = ""
        lnkCondition.NavigateUrl = ""
        lnkApprover1ByName.NavigateUrl = ""
        lnkApprover2ByName.NavigateUrl = ""
      End If
    End If
  End Sub

  Protected Sub gvwSummary_Sort(ByVal sender As Object, ByVal e As GridViewSortEventArgs) Handles gvwSummary.Sorting
    Dim strDirection As String

    Select Case e.SortDirection
      Case "1" 'desc
        strDirection = " ▼"
      Case Else 'asc
        strDirection = " ▲"
    End Select

    For i = 0 To gvwSummary.Columns.Count - 1
      gvwSummary.Columns(i).HeaderText = _
        gvwSummary.Columns(i).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
    Next

    Select Case e.SortExpression
      Case "System_Description"
        gvwSummary.Columns(0).HeaderText = gvwSummary.Columns(0).HeaderText + strDirection
      Case "System_CompanyName"
        gvwSummary.Columns(1).HeaderText = gvwSummary.Columns(1).HeaderText + strDirection
      Case "NotSent_Count"
        gvwSummary.Columns(2).HeaderText = gvwSummary.Columns(2).HeaderText + strDirection
      Case "Pending_Count"
        gvwSummary.Columns(3).HeaderText = gvwSummary.Columns(3).HeaderText + strDirection
      Case "Rejected_Count"
        gvwSummary.Columns(4).HeaderText = gvwSummary.Columns(4).HeaderText + strDirection
      Case "ApprovalCondition_Desc"
        gvwSummary.Columns(5).HeaderText = gvwSummary.Columns(5).HeaderText + strDirection
      Case "Approver1_ByName"
        gvwSummary.Columns(6).HeaderText = gvwSummary.Columns(6).HeaderText + strDirection
      Case "Approver2_ByName"
        gvwSummary.Columns(7).HeaderText = gvwSummary.Columns(7).HeaderText + strDirection
      Case Else
        gvwSummary.Columns(0).HeaderText = gvwSummary.Columns(0).HeaderText + strDirection
    End Select
  End Sub

  Protected Sub dtsSummary_Selected(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsSummary.Selected
    If (e.OutputParameters("rObjMessage").MsgCode <> "") Then '--- Check For Error
      Response.Redirect("MessagePage.aspx?msgcode=" & e.OutputParameters("rObjMessage").MsgCode)
    End If
  End Sub

#End Region

#Region "Restricted Objects"

  Private Sub CheckRestriction_BrowseMode_Screen()

    Call UserManager.GetIsRestrictedAccess("ASUM001", False)

  End Sub


#End Region

End Class

