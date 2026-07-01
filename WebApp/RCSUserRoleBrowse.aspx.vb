
Partial Class RCSUserRoleBrowse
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
    '---  1. This section ensures parameters are correctly passed.                          ---
    '-----------------------------------------------------------------------------------------

    If Not Page.IsPostBack Then
      If (Request.QueryString("t") Is Nothing) Then
        GeneralManager.RedirectToErrorPage()
      Else
        txtSourceTable.Value = Request.QueryString("t")

      End If
    End If

  End Sub

  Private Sub SetUserInterfaceLanguage()

    '-----------------------------------------------------------------------------------------
    '---  1. This section ensures all texts are properly set in proper language.            ---
    '-----------------------------------------------------------------------------------------

    If (GeneralManager.GetIsMultiLanguageStatusConfig) Then

      '--- Set Language
      lblRoleName.Text = Resources.RCSCaption.RoleName
      lblRoleDesc.Text = Resources.RCSCaption.RoleDesc

      lblSearchPanel.Text = Resources.Caption.SearchPanel
      btnSearchUserRole.Text = Resources.Caption.ButtonSearch
      btnAddNewUserRole.Text = Resources.Caption.ButtonAddNew
      btnClose.Text = Resources.Caption.ButtonClose
      lblPageTitle.Text = Resources.Caption.ScreenUserBrowse
      Dim objSystemAccess As SystemAccess
      Dim objMessage As MessageObject = New MessageObject
      objSystemAccess = SystemAccessManager.GetServer(txtSourceTable.Value, objMessage)
      lblPageTitle.Text = Resources.Caption.SystemUserBrowse & " > " & objSystemAccess.System_Description & " " & Resources.Caption.ScreenUserBrowse & " > " & objSystemAccess.System_Description & " " & Resources.RCSCaption.ScreenMasterUserRoleBrowse
      lblSystemCompanyName.Text = Resources.Caption.CompanyName & " : " & objSystemAccess.System_CompanyName
      Page.Title = objSystemAccess.System_Description & " " & Resources.RCSCaption.ScreenMasterUserRoleBrowse

      gvwUserRole.Columns(0).HeaderText = Resources.RCSCaption.RoleName & " ▲"
      gvwUserRole.Columns(1).HeaderText = Resources.RCSCaption.RoleDesc

      gvwUserRole.EmptyDataText = Resources.Message.GridNoRecord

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
    Call CheckRestriction_BrowseMode_AddNewUserButton()
    Call CheckRestriction_BrowseMode_EditMode_Screen()

  End Sub

  Private Sub ExecutePageLoad()

    '-----------------------------------------------------------------------------------------
    '---  1. Codes to be executed after page load.                                         ---
    '-----------------------------------------------------------------------------------------

  End Sub

#End Region

#Region "Button Action"

  Protected Sub btnSearchUserRole_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    gvwUserRole.DataBind()
  End Sub

  Protected Sub btnAddNewUserRole_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Response.Redirect("RCSUserRoleEntry.aspx?t=" & txtSourceTable.Value)
  End Sub

  Protected Sub btnClose_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Call BackToBrowsePage()
  End Sub

#End Region

#Region "Sub / Function"

  Private Sub BackToBrowsePage()

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns to Browser Page.                                          ---
    '-----------------------------------------------------------------------------------------

    Response.Redirect("RCSUserBrowse.aspx?t=" & txtSourceTable.Value)

  End Sub

  Protected Sub gvwUserRole_Sort(ByVal sender As Object, ByVal e As GridViewSortEventArgs) Handles gvwUserRole.Sorting

    Dim strDirection As String

    Select Case e.SortDirection
      Case "1" 'desc
        strDirection = " ▼"
      Case Else 'asc
        strDirection = " ▲"
    End Select

    For i = 0 To gvwUserRole.Columns.Count - 1
      gvwUserRole.Columns(i).HeaderText = gvwUserRole.Columns(i).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
    Next

    Select Case e.SortExpression
      Case "Role_Name"
        gvwUserRole.Columns(0).HeaderText = gvwUserRole.Columns(0).HeaderText + strDirection
      Case Else
        gvwUserRole.Columns(1).HeaderText = gvwUserRole.Columns(1).HeaderText + strDirection
    End Select

  End Sub

  Protected Sub dtsUsers_Selected(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsUserRoles.Selected

    If (e.OutputParameters("rObjMessage").MsgCode <> "") Then '--- Check For Error
      Response.Redirect("MessagePage.aspx?msgcode=" & e.OutputParameters("rObjMessage").MsgCode)
    End If

  End Sub

#End Region

#Region "Restricted Objects"

  Private Sub CheckRestriction_BrowseMode_Screen()

    Call UserManager.GetIsRestrictedAccess("RCUG001", False)

  End Sub

  Private Sub CheckRestriction_BrowseMode_AddNewUserButton()

    'If (UserManager.GetIsRestrictedAccess("RCUG004", True)) Then
    '  btnAddNewUser.Enabled = False
    '  btnAddNewUser.CssClass = "cssButtonDisabled"
    'End If

  End Sub

  Private Sub CheckRestriction_BrowseMode_EditMode_Screen()

    'If (UserManager.GetIsRestrictedAccess("CMUG003", True)) Then
    '  gvwUser.Enabled = False
    'End If

  End Sub

#End Region

End Class
