
Partial Class AccessControlBrowse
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
    Call SetObjectProperty()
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
    End If

  End Sub

  Private Sub SetUserInterfaceLanguage()

    '-----------------------------------------------------------------------------------------
    '---  1. This section ensures all texts are properly set in proper language.            ---
    '-----------------------------------------------------------------------------------------

    If (GeneralManager.GetIsMultiLanguageStatusConfig) Then

      '--- Set Language
      lblType.Text = Resources.Caption.UserGroupType
      lblUserGroupName.Text = Resources.Caption.User_GroupName
      lblSearchPanel.Text = Resources.Caption.SearchPanel

      btnSearchAccessControl.Text = Resources.Caption.ButtonSearch
      btnAddNewAccessControl.Text = Resources.Caption.ButtonAddNew
      lblPageTitle.Text = Resources.Caption.ScreenAccessControlBrowse

      gvwAccessControl.Columns(0).HeaderText = Resources.Caption.UserGroupType
      gvwAccessControl.Columns(1).HeaderText = Resources.Caption.User_GroupID
      gvwAccessControl.Columns(2).HeaderText = Resources.Caption.User_GroupName & " ▲"

      gvwAccessControl.EmptyDataText = Resources.Message.GridNoRecord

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

  Private Sub SetObjectProperty()

    '-----------------------------------------------------------------------------------------
    '---  1. This section ensures all objects are properly set nicely.                      ---
    '-----------------------------------------------------------------------------------------

    

  End Sub

  Private Sub SetAuthorization()

    '-----------------------------------------------------------------------------------------
    '---  1. This section ensures enablement of objects are set properly.                   ---
    '-----------------------------------------------------------------------------------------

    Call CheckRestriction_BrowseMode_Screen()
    Call CheckRestriction_BrowseMode_AddNewAccessControlButton()
    Call CheckRestriction_BrowseMode_EditMode_Screen()

  End Sub

  Private Sub ExecutePageLoad()

    '-----------------------------------------------------------------------------------------
    '---  1. Codes to be executed after page load.                                         ---
    '-----------------------------------------------------------------------------------------

    '--- Set regular expression validation 
    'revCode.ValidationExpression = GeneralManager.GetRegularExpressionValidatorURLConfig

  End Sub

#End Region

#Region "Button Action"

  Protected Sub btnSearchAccessControl_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    gvwAccessControl.DataBind()
  End Sub

  Protected Sub btnAddNewAccessControl_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Response.Redirect("AccessControlEntry.aspx")
  End Sub

#End Region

#Region "Sub / Function"

  Protected Sub gvwAccessControl_Sort(ByVal sender As Object, ByVal e As GridViewSortEventArgs) Handles gvwAccessControl.Sorting

    Dim strDirection As String

    Select Case e.SortDirection
      Case "1" 'desc
        strDirection = " ▼"
      Case Else 'asc
        strDirection = " ▲"
    End Select

    gvwAccessControl.Columns(0).HeaderText = gvwAccessControl.Columns(0).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
    gvwAccessControl.Columns(1).HeaderText = gvwAccessControl.Columns(1).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
    gvwAccessControl.Columns(2).HeaderText = gvwAccessControl.Columns(2).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
  
    Select Case e.SortExpression
      Case "UserGroup_Type"
        gvwAccessControl.Columns(0).HeaderText = gvwAccessControl.Columns(0).HeaderText + strDirection
      Case "UserGroup_Desc"
        gvwAccessControl.Columns(2).HeaderText = gvwAccessControl.Columns(2).HeaderText + strDirection
      Case Else
        gvwAccessControl.Columns(1).HeaderText = gvwAccessControl.Columns(1).HeaderText + strDirection
    End Select

  End Sub

  Protected Sub lstSearchType_DataBound(ByVal sender As Object, ByVal e As System.EventArgs) Handles lstSearchType.DataBound
    If lstSearchType.Items.Count > 1 Then
      If lstSearchType.Items(0).Value <> "" Then
        Call GeneralManager.AddBlankDropDownAll(lstSearchType, "")
      End If
    End If

  End Sub

  Protected Sub dtsAccessControl_Selected(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsAccessControl.Selected

    If (e.OutputParameters("rObjMessage").MsgCode <> "") Then '--- Check For Error
      Response.Redirect("MessagePage.aspx?msgcode=" & e.OutputParameters("rObjMessage").MsgCode)
    End If

  End Sub

#End Region

#Region "Restricted Objects"

  Private Sub CheckRestriction_BrowseMode_Screen()

    Call UserManager.GetIsRestrictedAccess("USAC001", False)

  End Sub

  Private Sub CheckRestriction_BrowseMode_AddNewAccessControlButton()

    If (UserManager.GetIsRestrictedAccess("USAC004", True)) Then
      btnAddNewAccessControl.Visible = False
    End If

  End Sub

  Private Sub CheckRestriction_BrowseMode_EditMode_Screen()

    If (UserManager.GetIsRestrictedAccess("USAC003", True)) Then
      gvwAccessControl.Enabled = False
    End If

  End Sub

#End Region
End Class
