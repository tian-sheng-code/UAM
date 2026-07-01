
Partial Class ReviewList
  Inherits BasePage


#Region "Page Standard"

  Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    '-----------------------------------------------------------------------------------------
    '---  1. Called when the page is being loaded.                                         ---
    '-----------------------------------------------------------------------------------------

    Call CheckSecurity()
    Call CheckParameter()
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

  Private Sub CheckParameter()

    '-----------------------------------------------------------------------------------------
    '---  1. This section ensures parameters are correctly passed.                        ---
    '-----------------------------------------------------------------------------------------

    If Not Page.IsPostBack Then
      txtUserID.Value = GeneralManager.GetCurrentUserID
    End If

  End Sub

  Private Sub SetUserInterfaceLanguage()

    '-----------------------------------------------------------------------------------------
    '---  1. This section ensures all texts are properly set in proper language.            ---
    '-----------------------------------------------------------------------------------------

    If (GeneralManager.GetIsMultiLanguageStatusConfig) Then
      If Not IsPostBack Then

        '--- Set Language

        lblSearchEmployeeID.Text = Resources.Caption.EmployeeID
        lblSearchEmployeeName.Text = Resources.Caption.EmployeeName
        lblSearchReportingToName.Text = Resources.Caption.ReportingTo 
        lblSearchRequestRefNo.Text = Resources.Caption.RequestForm
        lblSearchItemProvider.Text = Resources.Caption.ItemProvider
        lblSearchReviewStatus.Text = Resources.Caption.Status
        btnSearchReviewItem.Text = Resources.Caption.ButtonSearch

        lblSearchPanel.Text = Resources.Caption.SearchPanel
        cpe.CollapsedText = Resources.Caption.SearchPanel & " [+]"
        cpe.ExpandedText = Resources.Caption.SearchPanel & " [-]"
        lblPageTitle.Text = Resources.Caption.ScreenReviewItemBrowse
        Page.Title = Resources.Caption.ScreenReviewItemBrowse

        gvwReviewItem.Columns(0).HeaderText = Resources.Caption.RequestForm
        gvwReviewItem.Columns(1).HeaderText = Resources.Caption.EmployeeID
        gvwReviewItem.Columns(2).HeaderText = Resources.Caption.EmployeeName
        gvwReviewItem.Columns(3).HeaderText = Resources.Caption.Requester
        gvwReviewItem.Columns(4).HeaderText = Resources.Caption.Item
        gvwReviewItem.Columns(5).HeaderText = Resources.Caption.ReportingTo
        gvwReviewItem.Columns(6).HeaderText = Resources.Caption.HOD
        gvwReviewItem.EmptyDataText = Resources.Message.GridNoRecord

      End If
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

  Protected Sub btnSearchReviewItem_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    gvwReviewItem.DataBind()
  End Sub



#End Region

#Region "Sub / Function"

  Protected Sub gvwReviewItem_RowDataBound(sender As Object, e As GridViewRowEventArgs) Handles gvwReviewItem.RowDataBound
    If e.Row.RowType <> DataControlRowType.DataRow Then Exit Sub
    Dim gvwRow As GridViewRow = CType(e.Row, GridViewRow)
    Dim lnkRequest_By As HyperLink = CType(gvwRow.FindControl("lnkRequest_By"), HyperLink)
    Dim txtRequest_ByName As HiddenField = CType(gvwRow.FindControl("txtRequest_ByName"), HiddenField)
    Dim txtOnBehalf_ByName As HiddenField = CType(gvwRow.FindControl("txtOnBehalf_ByName"), HiddenField)

    lnkRequest_By.Text = IIf(txtOnBehalf_ByName.Value = "", txtRequest_ByName.Value, txtOnBehalf_ByName.Value)
  End Sub

  Protected Sub gvwReviewItem_Sort(ByVal sender As Object, ByVal e As GridViewSortEventArgs) Handles gvwReviewItem.Sorting

    Dim strDirection As String

    Select Case e.SortDirection
      Case "1" 'desc
        strDirection = " ▼"
      Case Else 'asc
        strDirection = " ▲"
    End Select

    For i = 0 To gvwReviewItem.Columns.Count - 1
      gvwReviewItem.Columns(i).HeaderText = _
        gvwReviewItem.Columns(i).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
    Next

    Select Case e.SortExpression
      Case "Request_RefNo"
        gvwReviewItem.Columns(0).HeaderText = gvwReviewItem.Columns(0).HeaderText + strDirection
      Case "Employee_ID"
        gvwReviewItem.Columns(1).HeaderText = gvwReviewItem.Columns(1).HeaderText + strDirection
      Case "Employee_Name"
        gvwReviewItem.Columns(2).HeaderText = gvwReviewItem.Columns(2).HeaderText + strDirection
      Case "Request_By"
        gvwReviewItem.Columns(3).HeaderText = gvwReviewItem.Columns(3).HeaderText + strDirection 
      Case "ReportingTo_Name"
        gvwReviewItem.Columns(5).HeaderText = gvwReviewItem.Columns(5).HeaderText + strDirection
      Case "HOD_Name"
        gvwReviewItem.Columns(6).HeaderText = gvwReviewItem.Columns(6).HeaderText + strDirection
      Case Else
        gvwReviewItem.Columns(0).HeaderText = gvwReviewItem.Columns(0).HeaderText + strDirection
    End Select

  End Sub

  Protected Sub dtsReviewItems_Selected(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsReviewItems.Selected
    If e.OutputParameters("rObjMessage") IsNot Nothing Then
      If (e.OutputParameters("rObjMessage").MsgCode <> "") Then '--- Check For Error
        Response.Redirect("MessagePage.aspx?msgcode=" & e.OutputParameters("rObjMessage").MsgCode)
      End If
    End If
  End Sub

  Protected Sub lstSearchReviewStatus_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
    If lstSearchReviewStatus.Items.Count > 0 Then
      If lstSearchReviewStatus.Items(0).Value <> "" Then
        Call GeneralManager.AddBlankDropDownAll(lstSearchReviewStatus, "")
      End If
      lstSearchReviewStatus.SelectedValue = GeneralManager.GetItemProviderReviewStatusPending
    End If
  End Sub

  Protected Sub lstSearchItemProvider_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
    If lstSearchItemProvider.Items.Count > 1 Then 'Add '(all)' only if more than 1 
      If lstSearchItemProvider.Items(0).Value <> "" Then
        Call GeneralManager.AddBlankDropDownAll(lstSearchItemProvider, "")
      End If
    End If
  End Sub


#End Region

#Region "Restricted Objects"

  Private Sub CheckRestriction_BrowseMode_Screen()

    Call UserManager.GetIsRestrictedAccess("IPRH001", False)

  End Sub



#End Region

End Class
