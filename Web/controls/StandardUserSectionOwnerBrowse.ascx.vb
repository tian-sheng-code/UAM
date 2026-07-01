Imports System.Collections.Generic
Partial Class StandardUserSectionOwnerBrowse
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
      btnAddNewUserSectionOwner.Enabled = Lock_Mode
      btnAddNewUserSectionOwner.CssClass = IIf(Lock_Mode, "cssButton", "cssButtonDisabled")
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
      lblPageTitle.Text = Resources.Caption.ScreenUserSectionOwnerBrowse
      btnAddNewUserSectionOwner.Text = Resources.Caption.ButtonAddNew
      gvwUserSectionOwnerBrowse.Columns(0).HeaderText = Resources.Caption.SectionID
      gvwUserSectionOwnerBrowse.Columns(1).HeaderText = Resources.Caption.SectionDescription & " ▲"
      gvwUserSectionOwnerBrowse.EmptyDataText = Resources.Message.GridNoRecord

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
    Call CheckRestriction_BrowseMode_AddNewUserSectionOwnerButton()
    Call CheckRestriction_BrowseMode_EditMode_Screen()

  End Sub

  Private Sub ExecutePageLoad()

    '-----------------------------------------------------------------------------------------
    '---  1. Codes to be executed after page load.                                         ---
    '-----------------------------------------------------------------------------------------

    If Not Page.IsPostBack Then
      txtUserID.Value = User_ID
      If Request.QueryString("sb") IsNot Nothing Then
        If Request.QueryString("sb") = "false" Then
          Dim objCLS As CLS = Nothing
          Dim lstStandardGroupLive As List(Of StandardUser) = New List(Of StandardUser)
          Dim lstStandardGroupTemp As List(Of StandardUser) = New List(Of StandardUser)
          Dim objMessage As MessageObject = Nothing
          Dim i As Integer = 0
          lstStandardGroupLive = StandardUserManager.GetUserSectionOwners(Request.QueryString("t"), "", txtUserID.Value, objMessage, "")
          lstStandardGroupTemp = StandardUserManager.GetUserSectionOwners(Request.QueryString("t"), GeneralManager.GetTemporaryTable, txtUserID.Value, objMessage, "")
          If lstStandardGroupTemp.Count <> lstStandardGroupLive.Count Then
            lblUserSectionOwnerValueChanged.Visible = True
          Else
            For i = 0 To lstStandardGroupLive.Count - 1
              If lstStandardGroupLive.Item(i).Section_ID <> lstStandardGroupTemp.Item(i).Section_ID Then
                lblUserSectionOwnerValueChanged.Visible = True
              End If
            Next
          End If
        End If
      End If
    End If

  End Sub

#End Region

#Region "Button Action"

  Protected Sub btnAddNewUserSectionOwner_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Response.Redirect("StandardUserSectionOwnerEntry.aspx?t=" & Request.QueryString("t") & "&uid=" & txtUserID.Value & "&sourceTable=" & Request.QueryString("sourceTable"))
  End Sub

#End Region

#Region "Sub / Function"

  Protected Sub gvwUserSectionOwnerBrowse_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvwUserSectionOwnerBrowse.RowDataBound
    If e.Row.RowType = DataControlRowType.DataRow Then
      If Request.QueryString("sb") IsNot Nothing Then
        If Request.QueryString("sb") = "false" Then
          e.Row.Enabled = False
        End If
      End If
    End If
  End Sub

  Protected Sub gvwUserSectionOwnerBrowse_Sort(ByVal sender As Object, ByVal e As GridViewSortEventArgs) Handles gvwUserSectionOwnerBrowse.Sorting

    Dim strDirection As String

    Select Case e.SortDirection
      Case "1" 'desc
        strDirection = " ▼"
      Case Else 'asc
        strDirection = " ▲"
    End Select

    gvwUserSectionOwnerBrowse.Columns(0).HeaderText = gvwUserSectionOwnerBrowse.Columns(0).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
    gvwUserSectionOwnerBrowse.Columns(1).HeaderText = gvwUserSectionOwnerBrowse.Columns(1).HeaderText.Replace(" ▼", "").Replace(" ▲", "")

    Select Case e.SortExpression
      Case "Section_ID"
        gvwUserSectionOwnerBrowse.Columns(0).HeaderText = gvwUserSectionOwnerBrowse.Columns(0).HeaderText + strDirection
      Case "Section_Desc"
        gvwUserSectionOwnerBrowse.Columns(1).HeaderText = gvwUserSectionOwnerBrowse.Columns(1).HeaderText + strDirection
    End Select

  End Sub

  Protected Sub dtsUserSectionOwnerBrowse_Selected(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsUserSectionOwnerBrowse.Selected

    If (e.OutputParameters("rObjMessage").MsgCode <> "") Then '--- Check For Error
      Response.Redirect("MessagePage.aspx?msgcode=" & e.OutputParameters("rObjMessage").MsgCode)
    End If

  End Sub

#End Region

#Region "Restricted Objects"

  Private Sub CheckRestriction_BrowseMode_Screen()

    Call UserManager.GetIsRestrictedAccess("SDUS001", False)

  End Sub

  Private Sub CheckRestriction_BrowseMode_AddNewUserSectionOwnerButton()

    'If (UserManager.GetIsRestrictedAccess("USOW004", True)) Then
    '  btnAddNewUserSectionOwner.Enabled = False
    '  btnAddNewUserSectionOwner.CssClass = "cssButtonDisabled"
    'End If

  End Sub

  Private Sub CheckRestriction_BrowseMode_EditMode_Screen()

    'If (UserManager.GetIsRestrictedAccess("USOW003", True)) Then
    '  gvwUserSectionOwnerBrowse.Enabled = False
    'End If

  End Sub

#End Region

End Class
