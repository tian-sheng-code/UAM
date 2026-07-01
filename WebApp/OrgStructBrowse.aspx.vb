
Partial Class OrgStructBrowse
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
      lblCode.Text = Resources.Caption.Code
      lblDescription.Text = Resources.Caption.Description
      lblSearchPanel.Text = Resources.Caption.SearchPanel
      lblStatus.Text = Resources.Caption.Status

      btnSearchOrgStruct.Text = Resources.Caption.ButtonSearch
      btnAddNewOrgStruct.Text = Resources.Caption.ButtonAddNew
      lblPageTitle.Text = Resources.Caption.ScreenMasterOrgStructBrowse
      Page.Title = Resources.Caption.ScreenMasterOrgStructBrowse
      gvwOrgStruct.Columns(0).HeaderText = Resources.Caption.Code
      gvwOrgStruct.Columns(1).HeaderText = Resources.Caption.ShortName & " ▲"
      gvwOrgStruct.Columns(2).HeaderText = Resources.Caption.Description
      gvwOrgStruct.Columns(3).HeaderText = Resources.Caption.Status
      gvwOrgStruct.EmptyDataText = Resources.Message.GridNoRecord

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
    Call CheckRestriction_BrowseMode_AddNewOrgStructButton()
    Call CheckRestriction_BrowseMode_EditMode_Screen()

  End Sub

  Private Sub ExecutePageLoad()

    '-----------------------------------------------------------------------------------------
    '---  1. Codes to be executed after page load.                                         ---
    '-----------------------------------------------------------------------------------------

  End Sub

#End Region

#Region "Button Action"

  Protected Sub btnSearchOrgStruct_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    gvwOrgStruct.DataBind()
  End Sub

  Protected Sub btnAddNewOrgStruct_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Response.Redirect("OrgStructEntry.aspx")
  End Sub

#End Region

#Region "Sub / Function"

  Protected Sub gvwOrgStruct_Sort(ByVal sender As Object, ByVal e As GridViewSortEventArgs) Handles gvwOrgStruct.Sorting

    Dim strDirection As String

    Select Case e.SortDirection
      Case "1" 'desc
        strDirection = " ▼"
      Case Else 'asc
        strDirection = " ▲"
    End Select

    gvwOrgStruct.Columns(0).HeaderText = gvwOrgStruct.Columns(0).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
    gvwOrgStruct.Columns(1).HeaderText = gvwOrgStruct.Columns(1).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
    gvwOrgStruct.Columns(2).HeaderText = gvwOrgStruct.Columns(2).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
    gvwOrgStruct.Columns(3).HeaderText = gvwOrgStruct.Columns(3).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
    
    Select Case e.SortExpression
      Case "OrgStruct_Code"
        gvwOrgStruct.Columns(0).HeaderText = gvwOrgStruct.Columns(0).HeaderText + strDirection
      Case "OrgStruct_Description"
        gvwOrgStruct.Columns(2).HeaderText = gvwOrgStruct.Columns(2).HeaderText + strDirection
      Case "Status_Desc"
        gvwOrgStruct.Columns(3).HeaderText = gvwOrgStruct.Columns(3).HeaderText + strDirection
      Case Else
        gvwOrgStruct.Columns(1).HeaderText = gvwOrgStruct.Columns(1).HeaderText + strDirection
    End Select

  End Sub

  Protected Sub lstSearchStatus_DataBound(ByVal sender As Object, ByVal e As System.EventArgs) Handles lstSearchStatus.DataBound
    Call GeneralManager.AddBlankDropDownAll(lstSearchStatus, GeneralManager.GetMasterBrowseStatusDefault)
  End Sub

  Protected Sub dtsOrgStructs_Selected(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsOrgStructs.Selected

    If (e.OutputParameters("rObjMessage").MsgCode <> "") Then '--- Check For Error
      Response.Redirect("MessagePage.aspx?msgcode=" & e.OutputParameters("rObjMessage").MsgCode)
    End If

  End Sub

#End Region

#Region "Restricted Objects"

  Private Sub CheckRestriction_BrowseMode_Screen()

    Call UserManager.GetIsRestrictedAccess("OSHD001", False)

  End Sub

  Private Sub CheckRestriction_BrowseMode_AddNewOrgStructButton()

    If (UserManager.GetIsRestrictedAccess("OSHD004", True)) Then
      btnAddNewOrgStruct.Enabled = False
      btnAddNewOrgStruct.CssClass = "cssButtonDisabled"
    End If

  End Sub

  Private Sub CheckRestriction_BrowseMode_EditMode_Screen()

    If (UserManager.GetIsRestrictedAccess("OSHD003", True)) Then
      gvwOrgStruct.Enabled = False
    End If

  End Sub

#End Region
End Class
