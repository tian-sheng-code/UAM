
Partial Class MasterEmployeeLocationBrowse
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


        lblDescription.Text = Resources.Caption.Description
        lblShortDescription.Text = Resources.Caption.ShortName
        lblParentLocation.Text = Resources.Caption.ParentLocation
        lblLocationType.Text = Resources.Caption.LocationType
        'lblProvider.Text = Resources.Caption.ItemProvider
        'lblDescription.Text = Resources.Caption.Description
        'lblForm.Text = Resources.Caption.ItemForm
        'lblColumn.Text = Resources.Caption.ItemColumn
        'lblControlType.Text = Resources.Caption.ItemControlType

        'lblStatus.Text = Resources.Caption.Status

        'lblSearchPanel.Text = Resources.Caption.SearchPanel
        'cpe.CollapsedText = Resources.Caption.SearchPanel & " [+]"
        'cpe.ExpandedText = Resources.Caption.SearchPanel & " [-]"
        'btnSearchMasterItemCategory.Text = Resources.Caption.ButtonSearch
        'btnAddNewMasterItemCategory.Text = Resources.Caption.ButtonAddNew
        'lblPageTitle.Text = Resources.Caption.ScreenItemCategoryBrowse

        gvwMasterEmployeeLocation.Columns(0).HeaderText = Resources.Caption.Description & " ▲"
        gvwMasterEmployeeLocation.Columns(1).HeaderText = Resources.Caption.ShortName
        gvwMasterEmployeeLocation.Columns(2).HeaderText = Resources.Caption.LocationType
        gvwMasterEmployeeLocation.Columns(3).HeaderText = Resources.Caption.ParentLocation
        gvwMasterEmployeeLocation.Columns(4).HeaderText = Resources.Caption.Active
        'gvwMasterEmployeeLocation.Columns(5).HeaderText = Resources.Caption.ItemForm
        'gvwMasterEmployeeLocation.Columns(6).HeaderText = Resources.Caption.ItemColumn
        'gvwMasterEmployeeLocation.Columns(7).HeaderText = Resources.Caption.ItemControlType
        'gvwMasterEmployeeLocation.Columns(8).HeaderText = Resources.Caption.SequenceNo
        'gvwMasterEmployeeLocation.Columns(9).HeaderText = Resources.Caption.Status
        gvwMasterEmployeeLocation.EmptyDataText = Resources.Message.GridNoRecord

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
      gvwMasterEmployeeLocation.Sort("Description", SortDirection.Ascending)    'Set Default SortExpression & Sort Direction
    End If
  End Sub

#End Region

#Region "Button Action"

  Protected Sub btnSearchMasterEmployeeLocation_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    gvwMasterEmployeeLocation.Sort("Description", SortDirection.Ascending)    'Set Default SortExpression & Sort Direction
    gvwMasterEmployeeLocation.DataBind()
  End Sub

  Protected Sub btnAddNewMasterItemCategory_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    'Response.Redirect("MasterItemCategoryEntry.aspx")
  End Sub

#End Region

#Region "Sub / Function"

  Protected Sub gvwMasterEmployeeLocation_Sort(ByVal sender As Object, ByVal e As GridViewSortEventArgs) Handles gvwMasterEmployeeLocation.Sorting

    Dim strDirection As String

    Select Case e.SortDirection
      Case "1" 'desc
        strDirection = " ▼"
      Case Else 'asc
        strDirection = " ▲"
    End Select

    gvwMasterEmployeeLocation.Columns(0).HeaderText = gvwMasterEmployeeLocation.Columns(0).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
    gvwMasterEmployeeLocation.Columns(1).HeaderText = gvwMasterEmployeeLocation.Columns(1).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
    gvwMasterEmployeeLocation.Columns(2).HeaderText = gvwMasterEmployeeLocation.Columns(2).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
    gvwMasterEmployeeLocation.Columns(3).HeaderText = gvwMasterEmployeeLocation.Columns(3).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
    gvwMasterEmployeeLocation.Columns(4).HeaderText = gvwMasterEmployeeLocation.Columns(4).HeaderText.Replace(" ▼", "").Replace(" ▲", "")


    Select Case e.SortExpression
      Case "Short_Description"
        gvwMasterEmployeeLocation.Columns(1).HeaderText = gvwMasterEmployeeLocation.Columns(1).HeaderText + strDirection
      Case "Location_Type"
        gvwMasterEmployeeLocation.Columns(2).HeaderText = gvwMasterEmployeeLocation.Columns(2).HeaderText + strDirection
      Case "Parent_Description"
        gvwMasterEmployeeLocation.Columns(3).HeaderText = gvwMasterEmployeeLocation.Columns(3).HeaderText + strDirection
      Case "Is_Active"
        gvwMasterEmployeeLocation.Columns(4).HeaderText = gvwMasterEmployeeLocation.Columns(4).HeaderText + strDirection

      Case Else
        gvwMasterEmployeeLocation.Columns(0).HeaderText = gvwMasterEmployeeLocation.Columns(0).HeaderText + strDirection
    End Select

  End Sub

  Protected Sub lstSearchStatus_DataBound(ByVal sender As Object, ByVal e As System.EventArgs) Handles lstSearchStatus.DataBound
    Call GeneralManager.AddBlankDropDownAll(lstSearchStatus, "") 'GeneralManager.GetMasterBrowseStatusDefault)
  End Sub

  Protected Sub lstLocationType_DataBound(ByVal sender As Object, ByVal e As System.EventArgs) Handles lstLocationType.DataBound
    Call GeneralManager.AddBlankDropDownAll(lstLocationType, "")
  End Sub

  Protected Sub lstParentLocation_DataBound(ByVal sender As Object, ByVal e As System.EventArgs) Handles lstParentLocation.DataBound
    Call GeneralManager.AddBlankDropDownAll(lstParentLocation, "")
  End Sub

  Protected Sub dtsMasterEmployeeLocation_Selected(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsMasterEmployeeLocation.Selected

    If (e.OutputParameters("rObjMessage").MsgCode <> "") Then '--- Check For Error
      Response.Redirect("MessagePage.aspx?msgcode=" & e.OutputParameters("rObjMessage").MsgCode)
    End If

  End Sub

#End Region

#Region "Restricted Objects"

  Private Sub CheckRestriction_BrowseMode_Screen()

    Call UserManager.GetIsRestrictedAccess("MELO001", False)

  End Sub

  Private Sub CheckRestriction_BrowseMode_AddNewMasterButton()

    'If (UserManager.GetIsRestrictedAccess("ICHD004", True)) Then
    '  btnAddNewMasterItemCategory.Visible = False
    'End If

  End Sub

  Private Sub CheckRestriction_BrowseMode_EditMode_Screen()

    'If (UserManager.GetIsRestrictedAccess("ICHD003", True)) Then
    '  gvwMasterEmployeeLocation.Visible = False
    'End If

  End Sub

#End Region

End Class
