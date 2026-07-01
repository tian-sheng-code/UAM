
Partial Class MasterItemBrowse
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

        '--- Set Language

        lblSearchPanel.Text = Resources.Caption.SearchPanel
        lblCode.Text = Resources.Caption.Code
        lblDescription.Text = Resources.Caption.Description
        lblItemCategory.Text = Resources.Caption.ItemCategory
        lblStatus.Text = Resources.Caption.Status

        lblSearchPanel.Text = Resources.Caption.SearchPanel
        cpe.CollapsedText = Resources.Caption.SearchPanel & " [+]"
        cpe.ExpandedText = Resources.Caption.SearchPanel & " [-]"
        btnSearchMasterItem.Text = Resources.Caption.ButtonSearch
        btnAddNewMasterItem.Text = Resources.Caption.ButtonAddNew
        lblPageTitle.Text = Resources.Caption.ScreenItemBrowse

        gvwMasterItem.Columns(0).HeaderText = Resources.Caption.Code & " ▲"
        gvwMasterItem.Columns(1).HeaderText = Resources.Caption.Description
        gvwMasterItem.Columns(2).HeaderText = Resources.Caption.Remark_External
        gvwMasterItem.Columns(3).HeaderText = Resources.Caption.Remark_Internal
        gvwMasterItem.Columns(4).HeaderText = Resources.Caption.ItemCategory
        gvwMasterItem.Columns(5).HeaderText = Resources.Caption.ApprovalManager
        gvwMasterItem.Columns(6).HeaderText = Resources.Caption.TotalQuantity
        gvwMasterItem.Columns(7).HeaderText = Resources.Caption.SequenceNo
        gvwMasterItem.Columns(8).HeaderText = Resources.Caption.Status
        gvwMasterItem.EmptyDataText = Resources.Message.GridNoRecord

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
      gvwMasterItem.Sort("Code", SortDirection.Ascending)    'Set Default SortExpression & Sort Direction
    End If
  End Sub

#End Region

#Region "Button Action"

  Protected Sub btnSearchMasterItem_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    gvwMasterItem.Sort("Code", SortDirection.Ascending)    'Set Default SortExpression & Sort Direction
    gvwMasterItem.DataBind()
  End Sub

    Protected Sub btnAddNewMasterItem_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Response.Redirect("MasterItemEntry.aspx")
    End Sub
    Protected Sub btnMgmtApproveSetup_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Response.Redirect("TopManagementApprovalEntry.aspx")
    End Sub


#End Region

#Region "Sub / Function"

    Protected Sub gvwMasterItem_Sort(ByVal sender As Object, ByVal e As GridViewSortEventArgs) Handles gvwMasterItem.Sorting

    Dim strDirection As String

    Select Case e.SortDirection
      Case "1" 'desc
        strDirection = " ▼"
      Case Else 'asc
        strDirection = " ▲"
    End Select

    gvwMasterItem.Columns(0).HeaderText = gvwMasterItem.Columns(0).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
    gvwMasterItem.Columns(1).HeaderText = gvwMasterItem.Columns(1).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
    gvwMasterItem.Columns(2).HeaderText = gvwMasterItem.Columns(2).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
    gvwMasterItem.Columns(3).HeaderText = gvwMasterItem.Columns(3).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
    gvwMasterItem.Columns(4).HeaderText = gvwMasterItem.Columns(4).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
    gvwMasterItem.Columns(5).HeaderText = gvwMasterItem.Columns(5).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
    gvwMasterItem.Columns(6).HeaderText = gvwMasterItem.Columns(6).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
    gvwMasterItem.Columns(7).HeaderText = gvwMasterItem.Columns(7).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
    gvwMasterItem.Columns(8).HeaderText = gvwMasterItem.Columns(8).HeaderText.Replace(" ▼", "").Replace(" ▲", "")

    Select Case e.SortExpression
      Case "Description"
        gvwMasterItem.Columns(1).HeaderText = gvwMasterItem.Columns(1).HeaderText + strDirection
      Case "Remark_External"
        gvwMasterItem.Columns(2).HeaderText = gvwMasterItem.Columns(2).HeaderText + strDirection
      Case "Remark_Internal"
        gvwMasterItem.Columns(3).HeaderText = gvwMasterItem.Columns(3).HeaderText + strDirection
      Case "Category_Desc"
        gvwMasterItem.Columns(4).HeaderText = gvwMasterItem.Columns(4).HeaderText + strDirection
      Case "Approval_Manager"
        gvwMasterItem.Columns(5).HeaderText = gvwMasterItem.Columns(5).HeaderText + strDirection
      Case "Total_Quantity"
        gvwMasterItem.Columns(6).HeaderText = gvwMasterItem.Columns(6).HeaderText + strDirection
      Case "Sequence"
        gvwMasterItem.Columns(7).HeaderText = gvwMasterItem.Columns(7).HeaderText + strDirection
      Case "Status"
        gvwMasterItem.Columns(8).HeaderText = gvwMasterItem.Columns(8).HeaderText + strDirection
      Case Else
        gvwMasterItem.Columns(0).HeaderText = gvwMasterItem.Columns(0).HeaderText + strDirection
    End Select

  End Sub

  Protected Sub lstSearchStatus_DataBound(ByVal sender As Object, ByVal e As System.EventArgs) Handles lstSearchStatus.DataBound
    Call GeneralManager.AddBlankDropDownAll(lstSearchStatus, GeneralManager.GetMasterBrowseStatusDefault)
  End Sub

  Protected Sub lstSearchItemCategory_DataBound(ByVal sender As Object, ByVal e As System.EventArgs) Handles lstSearchItemCategory.DataBound
    Call GeneralManager.AddBlankDropDownAll(lstSearchItemCategory, "")
  End Sub

  Protected Sub dtsMasterItem_Selected(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsMasterItem.Selected

    If (e.OutputParameters("rObjMessage").MsgCode <> "") Then '--- Check For Error
      Response.Redirect("MessagePage.aspx?msgcode=" & e.OutputParameters("rObjMessage").MsgCode)
    End If

  End Sub

#End Region

#Region "Restricted Objects"

  Private Sub CheckRestriction_BrowseMode_Screen()

    Call UserManager.GetIsRestrictedAccess("ITHD001", False)

  End Sub

  Private Sub CheckRestriction_BrowseMode_AddNewMasterButton()

    If (UserManager.GetIsRestrictedAccess("ITHD004", True)) Then
      btnAddNewMasterItem.Visible = False
    End If

  End Sub

  Private Sub CheckRestriction_BrowseMode_EditMode_Screen()

    If (UserManager.GetIsRestrictedAccess("ITHD003", True)) Then
      gvwMasterItem.Visible = False
    End If

  End Sub

#End Region

End Class
