
Partial Class RequestItemList
  Inherits BasePage

#Region "Page Standard"

  Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    '-----------------------------------------------------------------------------------------
    '---  1. Called when the page is being loaded.                                         ---
    '-----------------------------------------------------------------------------------------

    Call CheckSecurity()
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

  Private Sub SetUserInterfaceLanguage()

    '-----------------------------------------------------------------------------------------
    '---  1. This section ensures all texts are properly set in proper language.            ---
    '-----------------------------------------------------------------------------------------

    If (GeneralManager.GetIsMultiLanguageStatusConfig) Then

      '--- Set Language
      lblPageTitle.Text = Resources.Caption.ScreenRequestFormSelectionBrowse

      lblSearchPanel.Text = Resources.Caption.SearchPanel
      lblSearchEmployeeID.Text = Resources.Caption.EmployeeID
      lblSearchEmployeeName.Text = Resources.Caption.EmployeeName
      lblSearchRequestRefNo.Text = Resources.Caption.RequestForm
      lblSearchDate.Text = Resources.Caption.DateFrom
      lblSearchDateTo.Text = Resources.Caption.DateTo
      lblSearchStatus.Text = Resources.Caption.Status

      gvwRequestItems.Columns(0).HeaderText = Resources.Caption.RequestForm & " ▼"
      gvwRequestItems.Columns(1).HeaderText = Resources.Caption._Date
      gvwRequestItems.Columns(2).HeaderText = Resources.Caption.EmployeeID
      gvwRequestItems.Columns(3).HeaderText = Resources.Caption.EmployeeName
      gvwRequestItems.EmptyDataText = Resources.Message.GridNoRecord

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

  End Sub

  Private Sub ExecutePageLoad()

    '-----------------------------------------------------------------------------------------
    '---  1. Codes to be executed after page load.                                         ---
    '-----------------------------------------------------------------------------------------

    cexSearchDateFrom.Format = GeneralManager.GetDateTimeEntryFormatConfig
    cexSearchDateTo.Format = GeneralManager.GetDateTimeEntryFormatConfig

    If Not IsPostBack Then
      txtUserID.Value = GeneralManager.GetCurrentUserID
    End If

  End Sub

#End Region

#Region "Button Action"

  Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    gvwRequestItems.DataBind()
  End Sub

#End Region

#Region "Sub / Function"

  Protected Sub gvwRequestItems_Sort(ByVal sender As Object, ByVal e As GridViewSortEventArgs) Handles gvwRequestItems.Sorting

    Dim strDirection As String

    Select Case e.SortDirection
      Case "1" 'desc
        strDirection = " ▼"
      Case Else 'asc
        strDirection = " ▲"
    End Select

    For i = 0 To gvwRequestItems.Columns.Count - 1
      gvwRequestItems.Columns(i).HeaderText = gvwRequestItems.Columns(i).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
    Next

    Select Case e.SortExpression
      Case "Request_RefNo"
        gvwRequestItems.Columns(0).HeaderText = gvwRequestItems.Columns(0).HeaderText + strDirection
      Case "Creation_Date"
        gvwRequestItems.Columns(1).HeaderText = gvwRequestItems.Columns(1).HeaderText + strDirection
      Case "Employee_ID"
        gvwRequestItems.Columns(2).HeaderText = gvwRequestItems.Columns(2).HeaderText + strDirection
      Case "Employee_Name"
        gvwRequestItems.Columns(3).HeaderText = gvwRequestItems.Columns(3).HeaderText + strDirection
      Case Else
        gvwRequestItems.Columns(0).HeaderText = gvwRequestItems.Columns(0).HeaderText + strDirection
    End Select

  End Sub

  Protected Sub lstSearchStatus_DataBound(ByVal sender As Object, ByVal e As System.EventArgs) Handles lstSearchStatus.DataBound
    If lstSearchStatus.Items.Count > 0 Then
      GeneralManager.AddOptionDropDown(lstSearchStatus, GeneralManager.GetStatusActiveOrPartial, Resources.Caption.ActiveOrPartial, GeneralManager.GetStatusActiveOrPartial)
      'lstSearchStatus.SelectedValue = GeneralManager.GetStatusActive
    End If
  End Sub

  Protected Sub gvwRequestItems_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvwRequestItems.RowDataBound
    If e.Row.RowType = DataControlRowType.DataRow Then
      Dim objRequestItem As RequestItem = e.Row.DataItem
      Dim btnSelect As Button = DirectCast(e.Row.FindControl("btnSelect"), Button)
      btnSelect.Attributes.Add("onclick", "javascript:setParentWindowValue('" & objRequestItem.Request_SysNo.ToString & "','" & objRequestItem.Request_RefNo & "','" & lstSearchStatus.SelectedValue & "','" & objRequestItem.Employee_ID & "');")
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

#End Region

End Class

