
Partial Class SystemDeactivateBrowse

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
      lblSystemCode.Text = Resources.Caption.SystemCode
      lblSystemDescription.Text = Resources.Caption.SystemDesc
      lblStatus.Text = Resources.Caption.Status

      lblSearchPanel.Text = Resources.Caption.SearchPanel
      cpe.CollapsedText = Resources.Caption.SearchPanel & " [+]"
      cpe.ExpandedText = Resources.Caption.SearchPanel & " [-]"
      btnSearch.Text = Resources.Caption.ButtonSearch
      btnAddNew.Text = Resources.Caption.ButtonAddNew
      lblPageTitle.Text = Resources.Caption.ScreenMasterSystemDeactivateBrowse
      Page.Title = Resources.Caption.ScreenUserBrowse

      gvwList.Columns(0).HeaderText = Resources.Caption.SystemCode
      gvwList.Columns(1).HeaderText = Resources.Caption.SystemDescription & " ▲"
      gvwList.Columns(2).HeaderText = Resources.Caption.SystemTemplate
      gvwList.Columns(3).HeaderText = Resources.Caption.Status
      gvwList.EmptyDataText = Resources.Message.GridNoRecord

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
    Call CheckRestriction_BrowseMode_AddNewButton()
    Call CheckRestriction_BrowseMode_EditMode_Screen()

  End Sub

  Private Sub ExecutePageLoad()

    '-----------------------------------------------------------------------------------------
    '---  1. Codes to be executed after page load.                                         ---
    '-----------------------------------------------------------------------------------------

  End Sub

#End Region

#Region "Button Action"

  Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    gvwList.DataBind()
  End Sub

  Protected Sub btnAddNew_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Response.Redirect("SystemDeactivateEntry.aspx")
  End Sub

#End Region

#Region "Sub / Function"

  Protected Sub gvwUser_Sort(ByVal sender As Object, ByVal e As GridViewSortEventArgs) Handles gvwList.Sorting

    Dim strDirection As String

    Select Case e.SortDirection
      Case "1" 'desc
        strDirection = " ▼"
      Case Else 'asc
        strDirection = " ▲"
    End Select

    gvwList.Columns(0).HeaderText = gvwList.Columns(0).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
    gvwList.Columns(1).HeaderText = gvwList.Columns(1).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
    gvwList.Columns(2).HeaderText = gvwList.Columns(2).HeaderText.Replace(" ▼", "").Replace(" ▲", "")

    Select Case e.SortExpression
      Case "System_Description"
        gvwList.Columns(0).HeaderText = gvwList.Columns(0).HeaderText + strDirection
      Case "Status_Desc"
        gvwList.Columns(2).HeaderText = gvwList.Columns(2).HeaderText + strDirection
      Case Else
        gvwList.Columns(1).HeaderText = gvwList.Columns(1).HeaderText + strDirection
    End Select

  End Sub

  Protected Sub lstSearchStatus_DataBound(ByVal sender As Object, ByVal e As System.EventArgs) Handles lstSearchStatus.DataBound
    Call GeneralManager.AddBlankDropDownAll(lstSearchStatus, GeneralManager.GetUserBrowseStatusDefault)
  End Sub

  Protected Sub dtsUsers_Selected(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtslist.Selected

    If (e.OutputParameters("rObjMessage").MsgCode <> "") Then '--- Check For Error
      Response.Redirect("MessagePage.aspx?msgcode=" & e.OutputParameters("rObjMessage").MsgCode)
    End If

  End Sub

#End Region

#Region "Restricted Objects"

  Private Sub CheckRestriction_BrowseMode_Screen()

    Call UserManager.GetIsRestrictedAccess("MSDA001", False)

  End Sub

  Private Sub CheckRestriction_BrowseMode_AddNewButton()

    If (UserManager.GetIsRestrictedAccess("MSDA004", True)) Then
      btnAddNew.Enabled = False
      btnAddNew.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_BrowseMode_EditMode_Screen()

    If (UserManager.GetIsRestrictedAccess("MSDA003", True)) Then
      gvwList.Enabled = False
    End If

  End Sub

#End Region

End Class
