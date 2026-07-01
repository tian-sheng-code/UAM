
Partial Class ProcessRequestBrowse 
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
      lblPageTitle.Text = Resources.Caption.ScreenProcessRequestBrowse

      lblSearchPanel.Text = Resources.Caption.SearchPanel
      cpe.CollapsedText = Resources.Caption.SearchPanel & " [+]"
      cpe.ExpandedText = Resources.Caption.SearchPanel & " [-]"
      lblSearchEmployeeID.Text = Resources.Caption.EmployeeID
      lblSearchEmployeeName.Text = Resources.Caption.EmployeeName
      lblSearchReportingToName.Text = Resources.Caption.Supervisor
      lblSearchHODName.Text = Resources.Caption.HOD
      lblSearchRequestRefNo.Text = Resources.Caption.RequestForm 
      lblSearchItemProvider.Text = Resources.Caption.ItemProvider
      lblSearchDate.Text = Resources.Caption.RequestDate
      lblSearchDateTo.Text = Resources.Caption._To

      gvwData.Columns(0).HeaderText = Resources.Caption.RequestForm & " ▼" 
      gvwData.Columns(1).HeaderText = Resources.Caption.EmployeeID
      gvwData.Columns(2).HeaderText = Resources.Caption.EmployeeName
      gvwData.Columns(3).HeaderText = Resources.Caption.Supervisor
      gvwData.Columns(4).HeaderText = Resources.Caption.HOD
      gvwData.Columns(5).HeaderText = Resources.Caption.Item
      gvwData.Columns(6).HeaderText = Resources.Caption.RequestDate
      gvwData.EmptyDataText = Resources.Message.GridNoRecord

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
    gvwData.DataBind()
  End Sub

#End Region

#Region "Sub / Function"

  Protected Sub gvwData_Sort(ByVal sender As Object, ByVal e As GridViewSortEventArgs) Handles gvwData.Sorting

    Dim strDirection As String

    Select Case e.SortDirection
      Case "1" 'desc
        strDirection = " ▼"
      Case Else 'asc
        strDirection = " ▲"
    End Select

    For i = 0 To gvwData.Columns.Count - 1
      gvwData.Columns(i).HeaderText = gvwData.Columns(i).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
    Next

    Select Case e.SortExpression
      Case "Request_RefNo"
        gvwData.Columns(0).HeaderText = gvwData.Columns(0).HeaderText + strDirection
      Case "Employee_ID"
        gvwData.Columns(1).HeaderText = gvwData.Columns(1).HeaderText + strDirection
      Case "Employee_Name"
        gvwData.Columns(2).HeaderText = gvwData.Columns(2).HeaderText + strDirection
      Case "ReportingTo_Name"
        gvwData.Columns(3).HeaderText = gvwData.Columns(3).HeaderText + strDirection
      Case "HOD_Name"
        gvwData.Columns(4).HeaderText = gvwData.Columns(4).HeaderText + strDirection
      Case "Item_Desc"
        gvwData.Columns(5).HeaderText = gvwData.Columns(5).HeaderText + strDirection
      Case "Creation_Date"
        gvwData.Columns(6).HeaderText = gvwData.Columns(6).HeaderText + strDirection
      Case Else
        gvwData.Columns(0).HeaderText = gvwData.Columns(0).HeaderText + strDirection
    End Select

  End Sub

  Protected Sub lst_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
    Call GeneralManager.AddBlankDropDownAll(CType(sender, DropDownList), "")
  End Sub

  Protected Sub gvwData_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvwData.RowDataBound
    If e.Row.RowType = DataControlRowType.DataRow Then
      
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
