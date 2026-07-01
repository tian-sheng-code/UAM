
Partial Class UserGroupBrowse
  Inherits System.Web.UI.UserControl

#Region "Control Parameters"

  Dim _user_id As String = ""
  Dim _lock_mode As Boolean = False

  Public Property User_ID() As String
    Get
      Return _user_id
    End Get
    Set(ByVal value As String)
      _user_id = value
    End Set
  End Property

  Public Property Lock_Mode() As Boolean
    Get
      Return _lock_mode
    End Get
    Set(ByVal value As Boolean)
      _lock_mode = value
      btnAddNewUserGroup.Visible = Lock_Mode
      btnAddNewUserGroup.CssClass = IIf(Lock_Mode, "cssButtonLong", "cssButtonLongDisabled")
    End Set
  End Property

#End Region

#Region "Page Standard"

  Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    '-----------------------------------------------------------------------------------------
    '---  1. Called when the page is being loaded.                                         ---
    '-----------------------------------------------------------------------------------------

    Call SetUserInterfaceLanguage()
    Call SetBrowserCompatibility()
    Call SetAuthorization()
    Call ExecutePageLoad()

  End Sub

  Private Sub SetUserInterfaceLanguage()

    '-----------------------------------------------------------------------------------------
    '---  1. This section ensures all texts are properly set in proper language.            ---
    '-----------------------------------------------------------------------------------------

    If (GeneralManager.GetIsMultiLanguageStatusConfig) Then

      '--- Set Language
      lblPageTitle.Text = Resources.Caption.ScreenUserGroupBrowse
      btnAddNewUserGroup.Text = Resources.Caption.ButtonAddNew & " User group"
      gvwUserGroupBrowse.Columns(0).HeaderText = Resources.Caption.GroupCode
      gvwUserGroupBrowse.Columns(1).HeaderText = Resources.Caption.GroupDescription & " ▲"
      gvwUserGroupBrowse.EmptyDataText = Resources.Message.GridNoRecord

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
    Call CheckRestriction_BrowseMode_AddNewUserGroupButton()
    Call CheckRestriction_BrowseMode_EditMode_Screen()

  End Sub

  Private Sub ExecutePageLoad()

    '-----------------------------------------------------------------------------------------
    '---  1. Codes to be executed after page load.                                         ---
    '-----------------------------------------------------------------------------------------

    If Not Page.IsPostBack Then
      txtUserID.Value = User_ID
    End If

  End Sub

#End Region

#Region "Button Action"

  Protected Sub btnAddNewUserGroup_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Response.Redirect("UserGroupEntry.aspx?uid=" & txtUserID.Value)
  End Sub

#End Region

#Region "Sub / Function"

  Protected Sub gvwUserGroupBrowse_Sort(ByVal sender As Object, ByVal e As GridViewSortEventArgs) Handles gvwUserGroupBrowse.Sorting

    Dim strDirection As String

    Select Case e.SortDirection
      Case "1" 'desc
        strDirection = " ▼"
      Case Else 'asc
        strDirection = " ▲"
    End Select

    gvwUserGroupBrowse.Columns(0).HeaderText = gvwUserGroupBrowse.Columns(0).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
    gvwUserGroupBrowse.Columns(1).HeaderText = gvwUserGroupBrowse.Columns(1).HeaderText.Replace(" ▼", "").Replace(" ▲", "")

    Select Case e.SortExpression
      Case "Group_Code"
        gvwUserGroupBrowse.Columns(0).HeaderText = gvwUserGroupBrowse.Columns(0).HeaderText + strDirection
      Case "Group_Desc"
        gvwUserGroupBrowse.Columns(1).HeaderText = gvwUserGroupBrowse.Columns(1).HeaderText + strDirection
    End Select

  End Sub

  Protected Sub dtsUserGroupBrowse_Selected(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsUserGroupBrowse.Selected

    If (e.OutputParameters("rObjMessage").MsgCode <> "") Then '--- Check For Error
      Response.Redirect("MessagePage.aspx?msgcode=" & e.OutputParameters("rObjMessage").MsgCode)
    End If

  End Sub

#End Region

#Region "Restricted Objects"

  Private Sub CheckRestriction_BrowseMode_Screen()

    Call UserManager.GetIsRestrictedAccess("UGRP001", False)

  End Sub

  Private Sub CheckRestriction_BrowseMode_AddNewUserGroupButton()

    If (UserManager.GetIsRestrictedAccess("UGRP004", True)) Then
      btnAddNewUserGroup.Visible = False
      btnAddNewUserGroup.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_BrowseMode_EditMode_Screen()

    If (UserManager.GetIsRestrictedAccess("UGRP003", True)) Then
      gvwUserGroupBrowse.Visible = False
    End If

  End Sub

#End Region

End Class
