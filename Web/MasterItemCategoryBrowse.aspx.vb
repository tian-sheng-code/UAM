
Partial Class MasterItemCategoryBrowse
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

  End Sub

  Private Sub SetUserInterfaceLanguage()

    '-----------------------------------------------------------------------------------------
    '---  1. This section ensures all texts are properly set in proper language.            ---
    '-----------------------------------------------------------------------------------------

    If (GeneralManager.GetIsMultiLanguageStatusConfig) Then
      If Not Page.IsPostBack Then
        txtUserID.Value = GeneralManager.GetCurrentUserID

        '--- Set Language

        lblSearchPanel.Text = Resources.Caption.SearchPanel

        lblCode.Text = Resources.Caption.Code
        lblDescription.Text = Resources.Caption.Description

        lblProvider.Text = Resources.Caption.ItemProvider
        lblDescription.Text = Resources.Caption.Description
        lblForm.Text = Resources.Caption.ItemForm
        lblColumn.Text = Resources.Caption.ItemColumn
        lblControlType.Text = Resources.Caption.ItemControlType

        lblStatus.Text = Resources.Caption.Status

        lblSearchPanel.Text = Resources.Caption.SearchPanel
        cpe.CollapsedText = Resources.Caption.SearchPanel & " [+]"
        cpe.ExpandedText = Resources.Caption.SearchPanel & " [-]"
        btnSearchMasterItemCategory.Text = Resources.Caption.ButtonSearch
        btnAddNewMasterItemCategory.Text = Resources.Caption.ButtonAddNew
        lblPageTitle.Text = Resources.Caption.ScreenItemCategoryBrowse

        gvwMasterItemCategory.Columns(0).HeaderText = Resources.Caption.Code & " ▲"
        gvwMasterItemCategory.Columns(1).HeaderText = Resources.Caption.Description
        gvwMasterItemCategory.Columns(2).HeaderText = Resources.Caption.Remark_External
        gvwMasterItemCategory.Columns(3).HeaderText = Resources.Caption.Remark_Internal
        gvwMasterItemCategory.Columns(4).HeaderText = Resources.Caption.ItemProvider
        gvwMasterItemCategory.Columns(5).HeaderText = Resources.Caption.ItemForm
        gvwMasterItemCategory.Columns(6).HeaderText = Resources.Caption.ItemColumn
        gvwMasterItemCategory.Columns(7).HeaderText = Resources.Caption.ItemControlType
        gvwMasterItemCategory.Columns(8).HeaderText = Resources.Caption.SequenceNo
        gvwMasterItemCategory.Columns(9).HeaderText = Resources.Caption.Status
        gvwMasterItemCategory.EmptyDataText = Resources.Message.GridNoRecord

      End If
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
    Call CheckRestriction_BrowseMode_AddNewMasterButton()
    Call CheckRestriction_BrowseMode_EditMode_Screen()

  End Sub

  Private Sub ExecutePageLoad()

    '-----------------------------------------------------------------------------------------
    '---  1. Codes to be executed after page load.                                         ---
    '-----------------------------------------------------------------------------------------

    '--- Set regular expression validation 
    If Not Page.IsPostBack Then
      gvwMasterItemCategory.Sort("Code", SortDirection.Ascending)    'Set Default SortExpression & Sort Direction
    End If
  End Sub

#End Region

#Region "Button Action"

  Protected Sub btnSearchMasterItemCategory_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    gvwMasterItemCategory.Sort("Code", SortDirection.Ascending)    'Set Default SortExpression & Sort Direction
    gvwMasterItemCategory.DataBind()
  End Sub

  Protected Sub btnAddNewMasterItemCategory_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Response.Redirect("MasterItemCategoryEntry.aspx")
  End Sub

#End Region

#Region "Sub / Function"

  Protected Sub gvwMasterItemCategory_Sort(ByVal sender As Object, ByVal e As GridViewSortEventArgs) Handles gvwMasterItemCategory.Sorting

    Dim strDirection As String

    Select Case e.SortDirection
      Case "1" 'desc
        strDirection = " ▼"
      Case Else 'asc
        strDirection = " ▲"
    End Select

    gvwMasterItemCategory.Columns(0).HeaderText = gvwMasterItemCategory.Columns(0).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
    gvwMasterItemCategory.Columns(1).HeaderText = gvwMasterItemCategory.Columns(1).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
    gvwMasterItemCategory.Columns(2).HeaderText = gvwMasterItemCategory.Columns(2).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
    gvwMasterItemCategory.Columns(3).HeaderText = gvwMasterItemCategory.Columns(3).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
    gvwMasterItemCategory.Columns(4).HeaderText = gvwMasterItemCategory.Columns(4).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
    gvwMasterItemCategory.Columns(5).HeaderText = gvwMasterItemCategory.Columns(5).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
    gvwMasterItemCategory.Columns(6).HeaderText = gvwMasterItemCategory.Columns(6).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
    gvwMasterItemCategory.Columns(7).HeaderText = gvwMasterItemCategory.Columns(7).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
    gvwMasterItemCategory.Columns(8).HeaderText = gvwMasterItemCategory.Columns(8).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
    gvwMasterItemCategory.Columns(9).HeaderText = gvwMasterItemCategory.Columns(9).HeaderText.Replace(" ▼", "").Replace(" ▲", "")

    Select Case e.SortExpression
      Case "Description"
        gvwMasterItemCategory.Columns(1).HeaderText = gvwMasterItemCategory.Columns(1).HeaderText + strDirection
      Case "Remark_External"
        gvwMasterItemCategory.Columns(2).HeaderText = gvwMasterItemCategory.Columns(2).HeaderText + strDirection
      Case "Remark_Internal"
        gvwMasterItemCategory.Columns(3).HeaderText = gvwMasterItemCategory.Columns(3).HeaderText + strDirection
      Case "Provider"
        gvwMasterItemCategory.Columns(4).HeaderText = gvwMasterItemCategory.Columns(4).HeaderText + strDirection
      Case "Form"
        gvwMasterItemCategory.Columns(5).HeaderText = gvwMasterItemCategory.Columns(5).HeaderText + strDirection
      Case "Column"
        gvwMasterItemCategory.Columns(6).HeaderText = gvwMasterItemCategory.Columns(6).HeaderText + strDirection
      Case "ControlType"
        gvwMasterItemCategory.Columns(7).HeaderText = gvwMasterItemCategory.Columns(7).HeaderText + strDirection
      Case "Sequence"
        gvwMasterItemCategory.Columns(8).HeaderText = gvwMasterItemCategory.Columns(8).HeaderText + strDirection
      Case "Status"
        gvwMasterItemCategory.Columns(9).HeaderText = gvwMasterItemCategory.Columns(9).HeaderText + strDirection

      Case Else
        gvwMasterItemCategory.Columns(0).HeaderText = gvwMasterItemCategory.Columns(0).HeaderText + strDirection
    End Select

  End Sub

  Protected Sub lstSearchStatus_DataBound(ByVal sender As Object, ByVal e As System.EventArgs) Handles lstSearchStatus.DataBound
    Call GeneralManager.AddBlankDropDownAll(lstSearchStatus, "") 'GeneralManager.GetMasterBrowseStatusDefault)
  End Sub

  Protected Sub lstSearchProvider_DataBound(ByVal sender As Object, ByVal e As System.EventArgs) Handles lstSearchProvider.DataBound
    Call GeneralManager.AddBlankDropDownAll(lstSearchProvider, "")
  End Sub

  Protected Sub lstSearchForm_DataBound(ByVal sender As Object, ByVal e As System.EventArgs) Handles lstSearchForm.DataBound
    Call GeneralManager.AddBlankDropDownAll(lstSearchForm, "")
  End Sub

  Protected Sub lstSearchColumn_DataBound(ByVal sender As Object, ByVal e As System.EventArgs) Handles lstSearchColumn.DataBound
    Call GeneralManager.AddBlankDropDownAll(lstSearchColumn, "")
  End Sub

  Protected Sub lstSearchControlType_DataBound(ByVal sender As Object, ByVal e As System.EventArgs) Handles lstSearchControlType.DataBound
    Call GeneralManager.AddBlankDropDownAll(lstSearchControlType, "")
  End Sub

  Protected Sub dtsMasterItemCategory_Selected(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsMasterItemCategory.Selected

    If (e.OutputParameters("rObjMessage").MsgCode <> "") Then '--- Check For Error
      Response.Redirect("MessagePage.aspx?msgcode=" & e.OutputParameters("rObjMessage").MsgCode)
    End If

  End Sub

#End Region

#Region "Restricted Objects"

  Private Sub CheckRestriction_BrowseMode_Screen()

    Call UserManager.GetIsRestrictedAccess("ICHD001", False)

  End Sub

  Private Sub CheckRestriction_BrowseMode_AddNewMasterButton()

    If (UserManager.GetIsRestrictedAccess("ICHD004", True)) Then
      btnAddNewMasterItemCategory.Visible = False
    End If

  End Sub

  Private Sub CheckRestriction_BrowseMode_EditMode_Screen()

    If (UserManager.GetIsRestrictedAccess("ICHD003", True)) Then
      gvwMasterItemCategory.Visible = False
    End If

  End Sub

#End Region

End Class
