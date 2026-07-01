
Partial Class popup_pages_ADUserList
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
      lblPageTitle.Text = Resources.Caption.ScreenUserBrowse

      lblSearchPanel.Text = Resources.Caption.SearchPanel
      lblSearchEmail.Text = Resources.Caption.Email
      lblSearchEmployeeID.Text = Resources.Caption.EmployeeID
      lblSearchUserName.Text = Resources.Caption.UserName
      lblSearchUserAccount.Text = Resources.Caption.UserAccount

      gvwUsers.Columns(0).HeaderText = Resources.Caption.EmployeeID
      gvwUsers.Columns(1).HeaderText = Resources.Caption.EmployeeName
      gvwUsers.Columns(2).HeaderText = Resources.Caption.UserAccount
      gvwUsers.Columns(3).HeaderText = Resources.Caption.Email
      gvwUsers.EmptyDataText = Resources.Message.GridNoRecord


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
    If Not Page.IsPostBack Then
      If (Request.QueryString("t") Is Nothing) Then
        GeneralManager.RedirectToErrorPage()
      ElseIf (Request.QueryString("c") Is Nothing) Then
        GeneralManager.RedirectToErrorPage()
      ElseIf (Request.QueryString("d") Is Nothing) Then
        GeneralManager.RedirectToErrorPage()
      ElseIf (Request.QueryString("sourceTable") Is Nothing) Then
        GeneralManager.RedirectToErrorPage()
      ElseIf (Request.QueryString("pv1") Is Nothing) Then
        GeneralManager.RedirectToErrorPage()
      End If
    End If
    

  End Sub

#End Region

#Region "Button Action"

  Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    gvwUsers.DataBind()
  End Sub

#End Region

#Region "Sub / Function"

  Protected Sub gvwUsers_Sort(ByVal sender As Object, ByVal e As GridViewSortEventArgs) Handles gvwUsers.Sorting

    Dim strDirection As String

    Select Case e.SortDirection
      Case "1" 'desc
        strDirection = " ▼"
      Case Else 'asc
        strDirection = " ▲"
    End Select

    For i = 0 To gvwUsers.Columns.Count - 1
      gvwUsers.Columns(i).HeaderText = gvwUsers.Columns(i).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
    Next

    Select Case e.SortExpression
      Case "User_ID"
        gvwUsers.Columns(0).HeaderText = gvwUsers.Columns(0).HeaderText + strDirection
      Case "Account"
        gvwUsers.Columns(1).HeaderText = gvwUsers.Columns(1).HeaderText + strDirection
      Case "Email"
        gvwUsers.Columns(2).HeaderText = gvwUsers.Columns(2).HeaderText + strDirection
      Case Else
        gvwUsers.Columns(1).HeaderText = gvwUsers.Columns(1).HeaderText + strDirection
    End Select

  End Sub

  Protected Sub gvwUsers_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvwUsers.RowDataBound
    If e.Row.RowType = DataControlRowType.DataRow Then
      Dim objUser As User = e.Row.DataItem
      Dim btnSelect As Button = DirectCast(e.Row.FindControl("btnSelect"), Button)
      btnSelect.Attributes.Add("onclick", "javascript:setParentWindowValue('" & objUser.User_ID.ToString & "','" & objUser.User_Name & "','" & objUser.Email & "','" & objUser.Employee_ID & "')")
    End If
  End Sub

#End Region

#Region "Restricted Objects"

  Private Sub CheckRestriction_BrowseMode_Screen()

    'Call UserManager.GetIsRestrictedAccess("COHD001", False)

  End Sub

#End Region

End Class

