
Partial Class RCSUserBrowse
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
        If (Request.QueryString("sourceTable") IsNot Nothing) Then
          lstSourceTableType.SelectedValue = Request.QueryString("sourceTable")
        End If
      End If
    End If

  End Sub

  Private Sub SetUserInterfaceLanguage()

    '-----------------------------------------------------------------------------------------
    '---  1. This section ensures all texts are properly set in proper language.            ---
    '-----------------------------------------------------------------------------------------

    If (GeneralManager.GetIsMultiLanguageStatusConfig) Then

      '--- Set Language
      lblUserID.Text = Resources.Caption.UserID
      lblUserName.Text = Resources.Caption.UserName
      lblEmail.Text = Resources.Caption.Email
      lblDepartment.Text = Resources.RCSCaption.Department
      lblRole.Text = Resources.RCSCaption.Role
      lblStatus.Text = Resources.Caption.Active
      lblConfirm.Text = Resources.RCSCaption.Confirm
      lblLogin.Text = Resources.RCSCaption.AllowLogin
      lblADAccount.Text = Resources.RCSCaption.ADAccount
      lblSearchPanel.Text = Resources.Caption.SearchPanel
      btnSearchUser.Text = Resources.Caption.ButtonSearch
      btnUserRole.Text = Resources.Caption.UserRole
      btnAddNewUser.Text = Resources.Caption.ButtonAddNew
      btnClose.Text = Resources.Caption.ButtonClose

      lblNotSent.Text = Resources.Caption.NotSent & ":"
      lblPending.Text = Resources.Caption.Pending & ":"
      lblRejected.Text = Resources.Caption.Rejected & ":"
      lblViewUserList.Text = Resources.Caption.ViewUserList

      Dim objSystemAccess As SystemAccess
      Dim objMessage As MessageObject = New MessageObject
      objSystemAccess = SystemAccessManager.GetServer(txtSourceTable.Value, objMessage)
      lblPageTitle.Text = Resources.Caption.SystemUserBrowse & " > " & objSystemAccess.System_Description & " " & Resources.Caption.ScreenUserBrowse
      lblSystemCompanyName.Text = Resources.Caption.CompanyName & " : " & objSystemAccess.System_CompanyName
      Page.Title = objSystemAccess.System_Description & " " & Resources.Caption.ScreenUserBrowse
      'If objSystemAccess.ApprovalCondition_Code = GeneralManager.GetConditionNoApproval Then
      '  pnlSummaryTop.Visible = False
      '  gvwUser.Columns(5).Visible = False
      '  gvwUser.Columns(6).Visible = False
      '  gvwUser.Columns(0).ControlStyle.Width = 210
      '  gvwUser.Columns(1).ControlStyle.Width = 260
      '  gvwUser.Columns(2).ControlStyle.Width = 160
      '  gvwUser.Columns(3).ControlStyle.Width = 260
      '  gvwUser.Columns(4).ControlStyle.Width = 180
      'End If
      gvwUser.Columns(0).HeaderText = Resources.Caption.UserID
      gvwUser.Columns(1).HeaderText = Resources.Caption.EmployeeID
      gvwUser.Columns(2).HeaderText = Resources.RCSCaption.ADAccount
      gvwUser.Columns(3).HeaderText = Resources.RCSCaption.Name & " ▲"
      gvwUser.Columns(4).HeaderText = Resources.RCSCaption.Role
      gvwUser.Columns(5).HeaderText = Resources.RCSCaption.Department
      gvwUser.Columns(6).HeaderText = Resources.Caption.Email
      gvwUser.Columns(7).HeaderText = Resources.Caption.Active
      gvwUser.Columns(8).HeaderText = Resources.RCSCaption.Confirmation
      gvwUser.Columns(9).HeaderText = Resources.RCSCaption.AllowLogin
      gvwUser.Columns(10).HeaderText = Resources.Caption.ApprovalStatus
      gvwUser.Columns(11).HeaderText = Resources.Caption.ApprovalRemark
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
    Call CheckRestriction_BrowseMode_AddNewUserButton()
    Call CheckRestriction_BrowseMode_EditMode_Screen()
    Call CheckRestriction_BrowseMode_UserGroupButton()

  End Sub

  Private Sub ExecutePageLoad()

    '-----------------------------------------------------------------------------------------
    '---  1. Codes to be executed after page load.                                         ---
    '-----------------------------------------------------------------------------------------
    Dim objMessage As New MessageObject
    'If Not Page.IsPostBack Then

    lblNotSentCount.Text = ApprovalManager.GetApprovalsCount(Request.QueryString("t"), GeneralManager.GetApprovalStatusInactive, objMessage)
    lblPendingCount.Text = ApprovalManager.GetApprovalsCount(Request.QueryString("t"), GeneralManager.GetApprovalStatusPending, objMessage)
    lblRejectedCount.Text = ApprovalManager.GetApprovalsCount(Request.QueryString("t"), GeneralManager.GetApprovalStatusRejected, objMessage)

    'End If

    Dim blnLimitedAdmin As Boolean = False
    Dim blnAllModules As Boolean = False
    If UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupLimitedAdmin, objMessage) IsNot Nothing Then
      blnLimitedAdmin = True
    End If
    If UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupAllModules, objMessage) IsNot Nothing Then
      blnAllModules = True
    End If
    If blnLimitedAdmin = False And blnAllModules = False Then
      btnUserRole.Visible = False
    End If
  End Sub

#End Region

#Region "Button Action"

  Protected Sub btnSearchUser_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    gvwUser.DataBind()
  End Sub

  Protected Sub btnAddNewUser_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Response.Redirect("RCSUserEntry.aspx?t=" & txtSourceTable.Value)
  End Sub

  Protected Sub btnClose_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Call BackToBrowsePage()
  End Sub

  Protected Sub lstSourceTableType_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)
    gvwUser.DataBind()
  End Sub

  Protected Sub btnUserRole_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Response.Redirect("RCSUserRoleBrowse.aspx?t=" & txtSourceTable.Value)
  End Sub

#End Region

#Region "Sub / Function"

  Private Sub BackToBrowsePage()

    '-----------------------------------------------------------------------------------------
    '---  1. This section returns to Browser Page.                                          ---
    '-----------------------------------------------------------------------------------------

    Response.Redirect("SystemUserBrowse.aspx")

  End Sub

  Protected Sub gvwUser_Sort(ByVal sender As Object, ByVal e As GridViewSortEventArgs) Handles gvwUser.Sorting

    Dim strDirection As String

    Select Case e.SortDirection
      Case "1" 'desc
        strDirection = " ▼"
      Case Else 'asc
        strDirection = " ▲"
    End Select

    For i = 0 To gvwUser.Columns.Count - 1
      gvwUser.Columns(i).HeaderText = gvwUser.Columns(i).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
    Next

    Select Case e.SortExpression
      Case "User_Login_ID"
        gvwUser.Columns(0).HeaderText = gvwUser.Columns(0).HeaderText + strDirection
      Case "Employee_ID"
        gvwUser.Columns(1).HeaderText = gvwUser.Columns(1).HeaderText + strDirection
      Case "Account_Name"
        gvwUser.Columns(2).HeaderText = gvwUser.Columns(2).HeaderText + strDirection
      Case "Role_Desc"
        gvwUser.Columns(4).HeaderText = gvwUser.Columns(4).HeaderText + strDirection
      Case "Department_Desc"
        gvwUser.Columns(5).HeaderText = gvwUser.Columns(5).HeaderText + strDirection
      Case "Email"
        gvwUser.Columns(6).HeaderText = gvwUser.Columns(6).HeaderText + strDirection
      Case "Status_User"
        gvwUser.Columns(7).HeaderText = gvwUser.Columns(7).HeaderText + strDirection
      Case "Confirmation"
        gvwUser.Columns(8).HeaderText = gvwUser.Columns(8).HeaderText + strDirection
      Case "Allow_Login"
        gvwUser.Columns(9).HeaderText = gvwUser.Columns(9).HeaderText + strDirection
      Case Else
        gvwUser.Columns(3).HeaderText = gvwUser.Columns(3).HeaderText + strDirection
    End Select

  End Sub

  Protected Sub dtsUsers_Selected(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsUsers.Selected

    If (e.OutputParameters("rObjMessage").MsgCode <> "") Then '--- Check For Error
      Response.Redirect("MessagePage.aspx?msgcode=" & e.OutputParameters("rObjMessage").MsgCode)
    End If

  End Sub

  Protected Sub lstSearchStatus_DataBound(ByVal sender As Object, ByVal e As System.EventArgs) Handles lstSearchStatus.DataBound
    'Call GeneralManager.AddBlankDropDownAll(lstSearchStatus, GeneralManager.GetUserBrowseStatusDefault)
    Call GeneralManager.AddBlankDropDownAll(lstSearchStatus, "")
    lstSearchStatus.SelectedValue = GeneralManager.GetYesCode
  End Sub

  Protected Sub lstSearchLogin_DataBound(ByVal sender As Object, ByVal e As System.EventArgs) Handles lstSearchLogin.DataBound
    Call GeneralManager.AddBlankDropDownAll(lstSearchLogin, "")
    lstSearchLogin.SelectedValue = ""
  End Sub

  Protected Sub lstSearchConfirm_DataBound(ByVal sender As Object, ByVal e As System.EventArgs) Handles lstSearchConfirm.DataBound
    Call GeneralManager.AddBlankDropDownAll(lstSearchConfirm, "")
    lstSearchConfirm.SelectedValue = ""
  End Sub

#End Region

#Region "Restricted Objects"

  Private Sub CheckRestriction_BrowseMode_Screen()

    Call UserManager.GetIsRestrictedAccess("RCUH001", False)

  End Sub

  Private Sub CheckRestriction_BrowseMode_AddNewUserButton()

    If (UserManager.GetIsRestrictedAccess("RCUH004", True)) Then
      btnAddNewUser.Enabled = False
      btnAddNewUser.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_BrowseMode_UserGroupButton()

    If (UserManager.GetIsRestrictedAccess("RCUH012", True)) Then
      btnUserRole.Enabled = False
      btnUserRole.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_BrowseMode_EditMode_Screen()

    'If (UserManager.GetIsRestrictedAccess("RCUH003", True)) Then
    '  gvwUser.Enabled = False
    'End If

  End Sub

#End Region


End Class
