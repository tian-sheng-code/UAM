Public Class SharePointMasterAccessRightBrowse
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
    txtSourceTable.Value = "SHAREPOINTMASTERACCESSRIGHT"

    If Not Page.IsPostBack Then
      If Request.QueryString("t") Is Nothing Then
        GeneralManager.RedirectToErrorPage()
      End If
    End If

  End Sub

  Private Sub SetUserInterfaceLanguage()

    '-----------------------------------------------------------------------------------------
    '---  1. This section ensures all texts are properly set in proper language.            ---
    '-----------------------------------------------------------------------------------------

    If (GeneralManager.GetIsMultiLanguageStatusConfig) Then

      '--- Set Language
      lblCode.Text = Resources.Caption.Code
      lblDescription.Text = Resources.Caption.Description
      lblSearchPanel.Text = Resources.Caption.SearchPanel
      lblStatus.Text = Resources.Caption.Status
      lblGroup.Text = Resources.SharePointCaption.Group

      btnSearchMaster.Text = Resources.Caption.ButtonSearch
      btnAddNewMaster.Text = Resources.Caption.ButtonAddNew
      btnClose.Text = Resources.Caption.ButtonClose
      Dim objSystemAccess As SystemAccess
      Dim objMessage As MessageObject = New MessageObject()
      objSystemAccess = SystemAccessManager.GetServer(Request.QueryString("t"), objMessage)
      lblPageTitle.Text = Resources.Caption.SystemUserBrowse & " > " & objSystemAccess.System_Description & " " & Resources.Caption.ScreenUserBrowse & " > " & objSystemAccess.System_Description & " " & Resources.SharePointCaption.ScreenMasterAccessRightBrowse
      lblSystemCompanyName.Text = Resources.Caption.CompanyName & " : " & objSystemAccess.System_CompanyName
      Page.Title = objSystemAccess.System_Description & " " & Resources.SharePointCaption.ScreenMasterAccessRightBrowse

      gvwMaster.Columns(0).HeaderText = Resources.SharePointCaption.Group
      gvwMaster.Columns(1).HeaderText = Resources.Caption.Code
      gvwMaster.Columns(2).HeaderText = Resources.Caption.Description & " ▲"
      gvwMaster.Columns(3).HeaderText = Resources.Caption.Status

      gvwMaster.EmptyDataText = Resources.Message.GridNoRecord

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

    Dim objMaster = MasterManager.GetMasterObjectProperty(txtSourceTable.Value)

    txtSearchCode.MaxLength = objMaster.Code_MaxLength
    txtSearchDescription.MaxLength = objMaster.Description_MaxLength

  End Sub

  Private Sub SetAuthorization()

    '-----------------------------------------------------------------------------------------
    '---  1. This section ensures enablement of objects are set properly.                   ---
    '-----------------------------------------------------------------------------------------

    Call CheckRestriction_BrowseMode_Screen()
    Call CheckRestriction_BrowseMode_AddNewMasterButton()
    Call CheckRestriction_BrowseMode_EditMode_Screen()

  End Sub

  Private Sub ExecutePageLoad()

    '-----------------------------------------------------------------------------------------
    '---  1. Codes to be executed after page load.                                         ---
    '-----------------------------------------------------------------------------------------

  End Sub

#End Region

#Region "Button Action"

  Protected Sub btnSearchMaster_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    gvwMaster.DataBind()
  End Sub

  Protected Sub btnAddNewMaster_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Response.Redirect("SharePointMasterAccessRightEntry.aspx?t=" & Request.QueryString("t"))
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

    Response.Redirect("SharePointUserBrowse.aspx?t=" & Request.QueryString("t"))

  End Sub

  Protected Sub gvwMaster_Sort(ByVal sender As Object, ByVal e As GridViewSortEventArgs) Handles gvwMaster.Sorting

    Dim strDirection As String

    Select Case e.SortDirection
      Case "1" 'desc
        strDirection = " ▼"
      Case Else 'asc
        strDirection = " ▲"
    End Select

    gvwMaster.Columns(0).HeaderText = gvwMaster.Columns(0).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
    gvwMaster.Columns(1).HeaderText = gvwMaster.Columns(1).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
    gvwMaster.Columns(2).HeaderText = gvwMaster.Columns(2).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
    gvwMaster.Columns(3).HeaderText = gvwMaster.Columns(3).HeaderText.Replace(" ▼", "").Replace(" ▲", "")

    Select Case e.SortExpression
      Case "Code"
        gvwMaster.Columns(1).HeaderText = gvwMaster.Columns(0).HeaderText + strDirection
      Case "Status_Desc"
        gvwMaster.Columns(3).HeaderText = gvwMaster.Columns(2).HeaderText + strDirection
      Case "Group"
        gvwMaster.Columns(1).HeaderText = gvwMaster.Columns(3).HeaderText + strDirection
      Case Else
        gvwMaster.Columns(2).HeaderText = gvwMaster.Columns(1).HeaderText + strDirection
    End Select

  End Sub

  Protected Sub lstSearchStatus_DataBound(ByVal sender As Object, ByVal e As System.EventArgs) Handles lstSearchStatus.DataBound
    Call GeneralManager.AddBlankDropDownAll(lstSearchStatus, GeneralManager.GetMasterBrowseStatusDefault)
  End Sub

  Protected Sub dtsMasters_Selected(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsMasterAccessRights.Selected

    If (e.OutputParameters("rObjMessage").MsgCode <> "") Then '--- Check For Error
      Response.Redirect("MessagePage.aspx?msgcode=" & e.OutputParameters("rObjMessage").MsgCode)
    End If

  End Sub

#End Region

#Region "Restricted Objects"

  Private Sub CheckRestriction_BrowseMode_Screen()

    Call UserManager.GetIsRestrictedAccess(MasterManager.GetMasterObjectProperty(txtSourceTable.Value).AccessControl_ScreenBrowse, False)

  End Sub

  Private Sub CheckRestriction_BrowseMode_AddNewMasterButton()

    If (UserManager.GetIsRestrictedAccess(MasterManager.GetMasterObjectProperty(txtSourceTable.Value).AccessControl_ButtonAddNew, True)) Then
      btnAddNewMaster.Visible = False
    End If

  End Sub

  Private Sub CheckRestriction_BrowseMode_EditMode_Screen()

    If (UserManager.GetIsRestrictedAccess(MasterManager.GetMasterObjectProperty(txtSourceTable.Value).AccessControl_ScreenEntryEdit, True)) Then
      gvwMaster.Enabled = False
    End If

  End Sub

#End Region

End Class

