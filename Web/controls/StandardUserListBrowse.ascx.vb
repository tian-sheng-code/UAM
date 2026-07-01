
Partial Class StandardUserListBrowse
  Inherits System.Web.UI.UserControl

#Region "Control Parameters"

  Dim _usergroup_id As String = ""
  Dim _lock_mode As Boolean = False

  Public Property UserGroup_ID() As String
    Get
      Return _usergroup_id
    End Get
    Set(ByVal value As String)
      _usergroup_id = value
    End Set
  End Property

  Public Property Lock_Mode() As Boolean
    Get
      Return _lock_mode
    End Get
    Set(ByVal value As Boolean)
      _lock_mode = value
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
      lblPageTitle.Text = Resources.Caption.ScreenUserBrowse
      gvwUserBrowse.Columns(0).HeaderText = Resources.Caption.UserID
      gvwUserBrowse.Columns(1).HeaderText = Resources.Caption.UserName & " ▲"
      gvwUserBrowse.EmptyDataText = Resources.Message.GridNoRecord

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

    If Not Page.IsPostBack Then
      txtUserGroupID.Value = UserGroup_ID
    End If

  End Sub

#End Region

#Region "Sub / Function"

  Protected Sub gvwUserGroupBrowse_Sort(ByVal sender As Object, ByVal e As GridViewSortEventArgs) Handles gvwUserBrowse.Sorting

    Dim strDirection As String

    Select Case e.SortDirection
      Case "1" 'desc
        strDirection = " ▼"
      Case Else 'asc
        strDirection = " ▲"
    End Select

    gvwUserBrowse.Columns(0).HeaderText = gvwUserBrowse.Columns(0).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
    gvwUserBrowse.Columns(1).HeaderText = gvwUserBrowse.Columns(1).HeaderText.Replace(" ▼", "").Replace(" ▲", "")

    Select Case e.SortExpression
      Case "User_ID"
        gvwUserBrowse.Columns(0).HeaderText = gvwUserBrowse.Columns(0).HeaderText + strDirection
      Case "User_Name"
        gvwUserBrowse.Columns(1).HeaderText = gvwUserBrowse.Columns(1).HeaderText + strDirection
    End Select

  End Sub

  Protected Sub dtsUserBrowse_Selected(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsUserBrowse.Selected

    If (e.OutputParameters("rObjMessage").MsgCode <> "") Then '--- Check For Error
      Response.Redirect("MessagePage.aspx?msgcode=" & e.OutputParameters("rObjMessage").MsgCode)
    End If

  End Sub

#End Region

#Region "Restricted Objects"

  Private Sub CheckRestriction_BrowseMode_Screen()

    Call UserManager.GetIsRestrictedAccess("UGRP001", False)

  End Sub

  Private Sub CheckRestriction_BrowseMode_EditMode_Screen()

    If (UserManager.GetIsRestrictedAccess("UGRP003", True)) Then
      gvwUserBrowse.Enabled = False
    End If

  End Sub

#End Region

End Class
