
Partial Class MasterUserItemProvider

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
      lblUserID.Text = Resources.Caption.UserID
      lblUserName.Text = Resources.Caption.UserName
      lblStatus.Text = Resources.Caption.Status

      lblSearchPanel.Text = Resources.Caption.SearchPanel
      btnSearchUser.Text = Resources.Caption.ButtonSearch
      lblPageTitle.Text = Resources.Caption.ScreenUserItemProviderBrowse
      Page.Title = Resources.Caption.ScreenUserItemProviderBrowse

      gvwUser.Columns(0).HeaderText = Resources.Caption.UserID
      gvwUser.Columns(1).HeaderText = Resources.Caption.UserName & " ▲"
      gvwUser.Columns(2).HeaderText = Resources.Caption.Status
      gvwUser.EmptyDataText = Resources.Message.GridNoRecord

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
    Call CheckRestriction_BrowseMode_EditMode_Screen()

  End Sub

  Private Sub ExecutePageLoad()

    '-----------------------------------------------------------------------------------------
    '---  1. Codes to be executed after page load.                                         ---
    '-----------------------------------------------------------------------------------------
    txtUserGroupID.Value = GeneralManager.GetGroupItemProvider
  End Sub

#End Region

#Region "Button Action"

  Protected Sub btnSearchUser_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    gvwUser.DataBind()
  End Sub

#End Region

#Region "Sub / Function"

  Protected Sub gvwUser_Sort(ByVal sender As Object, ByVal e As GridViewSortEventArgs) Handles gvwUser.Sorting

    Dim strDirection As String

    Select Case e.SortDirection
      Case "1" 'desc
        strDirection = " ▼"
      Case Else 'asc
        strDirection = " ▲"
    End Select

    gvwUser.Columns(0).HeaderText = gvwUser.Columns(0).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
    gvwUser.Columns(1).HeaderText = gvwUser.Columns(1).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
    gvwUser.Columns(2).HeaderText = gvwUser.Columns(2).HeaderText.Replace(" ▼", "").Replace(" ▲", "")

    Select Case e.SortExpression
      Case "User_ID"
        gvwUser.Columns(0).HeaderText = gvwUser.Columns(0).HeaderText + strDirection
      Case "Status_Desc"
        gvwUser.Columns(2).HeaderText = gvwUser.Columns(2).HeaderText + strDirection
      Case Else
        gvwUser.Columns(1).HeaderText = gvwUser.Columns(1).HeaderText + strDirection
    End Select

  End Sub

  Protected Sub lstSearchStatus_DataBound(ByVal sender As Object, ByVal e As System.EventArgs) Handles lstSearchStatus.DataBound
    Call GeneralManager.AddBlankDropDownAll(lstSearchStatus, GeneralManager.GetUserBrowseStatusDefault)
  End Sub

  Protected Sub dtsUsers_Selected(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsUsers.Selected

    If (e.OutputParameters("rObjMessage").MsgCode <> "") Then '--- Check For Error
      Response.Redirect("MessagePage.aspx?msgcode=" & e.OutputParameters("rObjMessage").MsgCode)
    End If

  End Sub

#End Region

#Region "Restricted Objects"

  Private Sub CheckRestriction_BrowseMode_Screen()

    Call UserManager.GetIsRestrictedAccess("UTMP001", False)

  End Sub

  Private Sub CheckRestriction_BrowseMode_EditMode_Screen()

    If (UserManager.GetIsRestrictedAccess("UTMP003", True)) Then
      gvwUser.Enabled = False
    End If

  End Sub

#End Region

End Class

