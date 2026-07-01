
Partial Class HandoverItemBrowse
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
    '---  1. This section ensures parameters are correctly passed.                        ---
    '-----------------------------------------------------------------------------------------

    If Not Page.IsPostBack Then
      txtUserID.Value = GeneralManager.GetCurrentUserID
    End If

  End Sub

  Private Sub SetUserInterfaceLanguage()

    '-----------------------------------------------------------------------------------------
    '---  1. This section ensures all texts are properly set in proper language.            ---
    '-----------------------------------------------------------------------------------------

    If (GeneralManager.GetIsMultiLanguageStatusConfig) Then
      If Not IsPostBack Then

        '--- Set Language

        lblSearchEmployeeID.Text = Resources.Caption.EmployeeID
        lblSearchEmployeeName.Text = Resources.Caption.EmployeeName
        lblSearchReportingToName.Text = Resources.Caption.ReportingTo
        lblSearchHODName.Text = Resources.Caption.HOD
        lblSearchHandoverRefNo.Text = Resources.Caption.HandoverForm
        lblSearchRequestRefNo.Text = Resources.Caption.RequestForm
        lblSearchItemProvider.Text = Resources.Caption.ItemProvider
        lblSearchDate.Text = Resources.Caption._Date
        lblSearchDateTo.Text = Resources.Caption._To
        lblSearchStatus.Text = Resources.Caption.HandoverItemStatus
        lblItemStatus.Text = Resources.Caption.ItemStatus

        lblSearchPanel.Text = Resources.Caption.SearchPanel
        cpe.CollapsedText = Resources.Caption.SearchPanel & " [+]"
        cpe.ExpandedText = Resources.Caption.SearchPanel & " [-]"
        btnSearchHandoverItem.Text = Resources.Caption.ButtonSearch
        btnAddNewHandover.Text = Resources.Caption.ButtonAddNew
        lblPageTitle.Text = Resources.Caption.ScreenHandoverItemBrowse
        Page.Title = Resources.Caption.ScreenHandoverItemBrowse

       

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
    Call CheckRestriction_BrowseMode_AddNewHandoverButton()

  End Sub

  Private Sub ExecutePageLoad()

    '-----------------------------------------------------------------------------------------
    '---  1. Codes to be executed after page load.                                         ---
    '-----------------------------------------------------------------------------------------

    cexSearchDateFrom.Format = GeneralManager.GetDateTimeEntryFormatConfig
    cexSearchDateTo.Format = GeneralManager.GetDateTimeEntryFormatConfig

    'lstSearchItemProvider.DataBind() 
    RefreshGrid()
  End Sub

#End Region

#Region "Button Action"
      
  Protected Sub btnSearchHandoverItem_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    'gvwHandoverItem.DataBind() 
   RefreshGrid()
  End Sub

  Protected Sub btnAddNewHandover_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Response.Redirect("HandoverItemEntry.aspx")
  End Sub

#End Region

#Region "Sub / Function"

  Protected Sub RefreshGrid() 
    ctrHandoverItem.EmployeeID = txtSearchEmployeeID.Text
    ctrHandoverItem.EmployeeName = txtSearchEmployeeName.Text
    ctrHandoverItem.ReportingToName = txtSearchReportingToName.Text
    ctrHandoverItem.HODName = txtSearchHODName.Text
    ctrHandoverItem.HandoverRefNo = txtSearchHandoverRefNo.Text
    ctrHandoverItem.RequestRefNo = txtSearchRequestRefNo.Text
    ctrHandoverItem.ItemProvider = lstSearchItemProvider.SelectedValue
    ctrHandoverItem.DateFrom = txtSearchDateFrom.Text
    ctrHandoverItem.DateTo = txtSearchDateTo.Text
    ctrHandoverItem.Status = lstSearchStatus.SelectedValue
    ctrHandoverItem.ItemStatus = lstItemStatus.SelectedValue
    ctrHandoverItem.UserID = txtUserID.Value
    ctrHandoverItem.RefreshParameter()
  End Sub

  Protected Sub lstSearchStatus_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
    If lstSearchStatus.Items.Count > 0 Then
      If lstSearchStatus.Items(0).Value <> "" Then
        Call GeneralManager.AddBlankDropDownAll(lstSearchStatus, "")
      End If
      lstSearchStatus.SelectedValue = GeneralManager.GetHandoverItemStatusActive
    End If
    If lstItemStatus.Items.Count > 0 Then
      If lstItemStatus.Items(0).Value <> "" Then
        Call GeneralManager.AddBlankDropDownAll(lstItemStatus, "")
      End If

    End If
    RefreshGrid()
  End Sub

  Protected Sub lstSearchItemProvider_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
    If lstSearchItemProvider.Items.Count > 1 Then 'Add '(all)' only if more than 1 
      If lstSearchItemProvider.Items(0).Value <> "" Then
        Call GeneralManager.AddBlankDropDownAll(lstSearchItemProvider, "")
      End If
    End If
  End Sub

  Protected Sub cvSearchDateFrom_OnServerValidate(ByVal source As Object, ByVal args As ServerValidateEventArgs)
    If IsDate(txtSearchDateFrom.Text) Then
      args.IsValid = True
    Else
      args.IsValid = False
    End If
  End Sub

  Protected Sub cvSearchDateTo_OnServerValidate(ByVal source As Object, ByVal args As ServerValidateEventArgs)
    If IsDate(txtSearchDateTo.Text) Then
      args.IsValid = True
    Else
      args.IsValid = False
    End If
  End Sub

  'Private Sub DefaultItemProvider()
  '  Dim objMessage As MessageObject = New MessageObject
  '  Dim objUser As User = UserManager.GetUser(GeneralManager.GetCurrentUserID, objMessage)
  '  If objUser IsNot Nothing Then
  '    lstSearchItemProvider.SelectedValue = objUser.ItemProvider_Code
  '  End If
  'End Sub

#End Region

#Region "Restricted Objects"

  Private Sub CheckRestriction_BrowseMode_Screen()

    Call UserManager.GetIsRestrictedAccess("IHHD001", False)

  End Sub

  Private Sub CheckRestriction_BrowseMode_AddNewHandoverButton()

    If (UserManager.GetIsRestrictedAccess("IHHD002", True)) Then
      btnAddNewHandover.Visible = False
      btnAddNewHandover.CssClass = "cssButtonDisabled"
    End If

  End Sub

#End Region

End Class
