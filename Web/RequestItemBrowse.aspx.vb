
Partial Class RequestItemBrowse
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

    If Not Page.IsPostBack Then

      If Request.QueryString("eid") IsNot Nothing Then
        
        SetEmployeeID()
      Else
        SetReportingTo()
        btnAddNewRequest.Enabled = False
        btnAddNewRequest.CssClass = "cssButtonDisabled"
        btnAddNewRequest.Visible = False
      End If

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
        lblSearchCompanyName.Text = Resources.Caption.Company
        lblSearchDepartmentName.Text = Resources.Caption.Department
        lblSearchReportingToName.Text = Resources.Caption.ReportingTo
        lblSearchHODName.Text = Resources.Caption.HOD
        lblSearchRequestRefNo.Text = Resources.Caption.RequestForm
        lblSearchDate.Text = Resources.Caption._Date
        lblSearchDateTo.Text = Resources.Caption._To
        lblSearchStatus.Text = Resources.Caption.Status
        chkNewEmployee.Text = Resources.Caption.NewEmployeeNoRequest

        lblSearchPanel.Text = Resources.Caption.SearchPanel
        cpe.CollapsedText = Resources.Caption.SearchPanel & " [+]"
        cpe.ExpandedText = Resources.Caption.SearchPanel & " [-]"
        btnSearchRequestItem.Text = Resources.Caption.ButtonSearch
        btnAddNewRequest.Text = Resources.Caption.ButtonAddNew
        lblPageTitle.Text = Resources.Caption.ScreenRequestItemBrowse
        Page.Title = Resources.Caption.ScreenRequestItemBrowse

        gvwRequestItem.Columns(0).HeaderText = Resources.Caption.RequestForm & " ▲"
        gvwRequestItem.Columns(1).HeaderText = Resources.Caption._Date
        gvwRequestItem.Columns(2).HeaderText = Resources.Caption.EmployeeID
        gvwRequestItem.Columns(3).HeaderText = Resources.Caption.EmployeeName
        gvwRequestItem.Columns(4).HeaderText = Resources.Caption.ReportingTo
        gvwRequestItem.Columns(5).HeaderText = Resources.Caption.HOD
        gvwRequestItem.Columns(6).HeaderText = Resources.Caption.ITStatus
        gvwRequestItem.Columns(7).HeaderText = Resources.Caption.AdminStatus
        gvwRequestItem.Columns(8).HeaderText = Resources.Caption.CorpSecStatus
        gvwRequestItem.Columns(9).HeaderText = Resources.Caption.FormStatus
        gvwRequestItem.EmptyDataText = Resources.Message.GridNoRecord


        'lblWarning.Text = SystemAccessManager.GetServersStatus()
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
    Call CheckRestriction_BrowseMode_AddNewRequestsButton()

  End Sub

  Private Sub ExecutePageLoad()

    '-----------------------------------------------------------------------------------------
    '---  1. Codes to be executed after page load.                                         ---
    '-----------------------------------------------------------------------------------------
    If Not IsPostBack Then

    End If

    cexSearchDateFrom.Format = GeneralManager.GetDateTimeEntryFormatConfig
    cexSearchDateTo.Format = GeneralManager.GetDateTimeEntryFormatConfig
  End Sub

#End Region

#Region "Button Action"

  Protected Sub btnSearchRequestItem_Click(ByVal sender As Object, ByVal e As System.EventArgs)

    gvwRequestItem.DataBind()
  End Sub

  Protected Sub btnAddNewRequest_Click(ByVal sender As Object, ByVal e As System.EventArgs)

    If Request.QueryString("eid") IsNot Nothing Then
      Response.Redirect("RequestItemEntry.aspx?id=&eid=" & Request.QueryString("eid") & "&type=eid")
    Else
      Response.Redirect("RequestItemEntry.aspx?id=&eid=" & Request.QueryString("eid"))
    End If

  End Sub

#End Region

#Region "Sub / Function"

  Protected Sub gvwRequestItem_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvwRequestItem.RowDataBound
    If e.Row.RowType = DataControlRowType.DataRow Then
      Dim lnkRequestRefNo As HyperLink = CType(e.Row.Cells(0).FindControl("lnkRequestRefNo"), HyperLink)
      Dim lnkEffectiveDate As HyperLink = CType(e.Row.Cells(0).FindControl("lnkEffectiveDate"), HyperLink)
      Dim lnkEmployeeID As HyperLink = CType(e.Row.Cells(0).FindControl("lnkEmployeeID"), HyperLink)
      Dim lnkEmployeeName As HyperLink = CType(e.Row.Cells(0).FindControl("lnkEmployeeName"), HyperLink)
      Dim lnkReportingTo As HyperLink = CType(e.Row.Cells(0).FindControl("lnkReportingTo"), HyperLink)
      Dim lnkHOD As HyperLink = CType(e.Row.Cells(0).FindControl("lnkHOD"), HyperLink)
      Dim lnkITStatus As HyperLink = CType(e.Row.Cells(0).FindControl("lnkITStatus"), HyperLink)
      Dim lnkAdminStatus As HyperLink = CType(e.Row.Cells(0).FindControl("lnkAdminStatus"), HyperLink)
      Dim lnkCorpSecStatus As HyperLink = CType(e.Row.Cells(0).FindControl("lnkCorpSecStatus"), HyperLink)
      Dim lnkFormStatus As HyperLink = CType(e.Row.Cells(0).FindControl("lnkFormStatus"), HyperLink)

      If Request.QueryString("eid") IsNot Nothing Then
        If lnkRequestRefNo.NavigateUrl.Contains("&type=eid") = False Then lnkRequestRefNo.NavigateUrl = lnkRequestRefNo.NavigateUrl & "&type=eid"
        If lnkEffectiveDate.NavigateUrl.Contains("&type=eid") = False Then lnkEffectiveDate.NavigateUrl = lnkEffectiveDate.NavigateUrl & "&type=eid"
        If lnkEmployeeID.NavigateUrl.Contains("&type=eid") = False Then lnkEmployeeID.NavigateUrl = lnkEmployeeID.NavigateUrl & "&type=eid"
        If lnkEmployeeName.NavigateUrl.Contains("&type=eid") = False Then lnkEmployeeName.NavigateUrl = lnkEmployeeName.NavigateUrl & "&type=eid"
        If lnkReportingTo.NavigateUrl.Contains("&type=eid") = False Then lnkReportingTo.NavigateUrl = lnkReportingTo.NavigateUrl & "&type=eid"
        If lnkHOD.NavigateUrl.Contains("&type=eid") = False Then lnkHOD.NavigateUrl = lnkHOD.NavigateUrl & "&type=eid"
        If lnkITStatus.NavigateUrl.Contains("&type=eid") = False Then lnkITStatus.NavigateUrl = lnkITStatus.NavigateUrl & "&type=eid"
        If lnkAdminStatus.NavigateUrl.Contains("&type=eid") = False Then lnkAdminStatus.NavigateUrl = lnkAdminStatus.NavigateUrl & "&type=eid"
        If lnkCorpSecStatus.NavigateUrl.Contains("&type=eid") = False Then lnkCorpSecStatus.NavigateUrl = lnkCorpSecStatus.NavigateUrl & "&type=eid"
        If lnkFormStatus.NavigateUrl.Contains("&type=eid") = False Then lnkFormStatus.NavigateUrl = lnkFormStatus.NavigateUrl & "&type=eid"
      End If


    End If
  End Sub


  Protected Sub gvwRequestItem_Sort(ByVal sender As Object, ByVal e As GridViewSortEventArgs) Handles gvwRequestItem.Sorting

    Dim strDirection As String

    Select Case e.SortDirection
      Case "1" 'desc
        strDirection = " ▼"
      Case Else 'asc
        strDirection = " ▲"
    End Select


    For i = 0 To gvwRequestItem.Columns.Count - 1
      gvwRequestItem.Columns(i).HeaderText = _
        gvwRequestItem.Columns(i).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
    Next


    Select Case e.SortExpression
      Case "Request_RefNo"
        gvwRequestItem.Columns(0).HeaderText = gvwRequestItem.Columns(0).HeaderText + strDirection
      Case "Creation_Date"
        gvwRequestItem.Columns(1).HeaderText = gvwRequestItem.Columns(1).HeaderText + strDirection
      Case "Employee_ID"
        gvwRequestItem.Columns(2).HeaderText = gvwRequestItem.Columns(2).HeaderText + strDirection
      Case "Employee_Name"
        gvwRequestItem.Columns(3).HeaderText = gvwRequestItem.Columns(3).HeaderText + strDirection
      Case "ReportingTo_Name"
        gvwRequestItem.Columns(4).HeaderText = gvwRequestItem.Columns(4).HeaderText + strDirection
      Case "HOD_Name"
        gvwRequestItem.Columns(5).HeaderText = gvwRequestItem.Columns(5).HeaderText + strDirection
      Case "IT_Status_Desc"
        gvwRequestItem.Columns(6).HeaderText = gvwRequestItem.Columns(6).HeaderText + strDirection
      Case "Admin_Status_Desc"
        gvwRequestItem.Columns(7).HeaderText = gvwRequestItem.Columns(7).HeaderText + strDirection
      Case "CorpSec_Status_Desc"
        gvwRequestItem.Columns(8).HeaderText = gvwRequestItem.Columns(8).HeaderText + strDirection
      Case "Status_Desc"
        gvwRequestItem.Columns(9).HeaderText = gvwRequestItem.Columns(9).HeaderText + strDirection
      Case Else
        gvwRequestItem.Columns(0).HeaderText = gvwRequestItem.Columns(0).HeaderText + strDirection
    End Select

  End Sub

  Protected Sub dtsRequestItems_Selected(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsRequestItems.Selected

    If (e.OutputParameters("rObjMessage").MsgCode <> "") Then '--- Check For Error
      Response.Redirect("MessagePage.aspx?msgcode=" & e.OutputParameters("rObjMessage").MsgCode)
    End If

  End Sub

  Protected Sub RefreshGridServer()
    gvwRequestItem.DataBind()
  End Sub

  Protected Sub lstSearchStatus_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
    If lstSearchStatus.Items.Count > 1 Then
      If lstSearchStatus.Items(0).Value <> "" Then
        Call GeneralManager.AddBlankDropDownAll(lstSearchStatus, "")
      End If
      If lstSearchStatus.Items.FindByValue(GeneralManager.GetStatusActive) IsNot Nothing Then
        lstSearchStatus.SelectedValue = ""
      End If
      If lstSearchStatus.Items.FindByValue(GeneralManager.GetRequestStatusPendingEffectiveDate) IsNot Nothing Then
        lstSearchStatus.Items.Remove(lstSearchStatus.Items.FindByValue(GeneralManager.GetRequestStatusPendingEffectiveDate))
      End If
      If lstSearchStatus.Items.FindByValue(GeneralManager.GetRequestStatusPendingApplicationOwnerApproval) IsNot Nothing Then
        lstSearchStatus.Items.Remove(lstSearchStatus.Items.FindByValue(GeneralManager.GetRequestStatusPendingApplicationOwnerApproval))
      End If
      'If lstSearchStatus.Items.FindByValue(GeneralManager.GetRequestStatusNew) IsNot Nothing Then
      '  lstSearchStatus.Items.Remove(lstSearchStatus.Items.FindByValue(GeneralManager.GetRequestStatusNew))
      'End If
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

  Protected Sub SetEmployeeID()
    txtSearchEmployeeID.Text = Request.QueryString("eid")
    txtSearchEmployeeID.ReadOnly = True
    txtSearchEmployeeID.CssClass = "cssTextBoxReadOnly"

  End Sub

  Protected Sub SetReportingTo()
    Dim blnLimitedAdmin As Boolean = False
    Dim blnAllModules As Boolean = False
    Dim blnItemProvider As Boolean = False
    Dim blnViewAllRequest As Boolean = False
    Dim objMessage As MessageObject = New MessageObject
    Dim objEmployee As Employee
    If UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupItemProvider, objMessage) IsNot Nothing Then
      blnItemProvider = True
    End If
    If (UserManager.GetIsItemProviderGroup(GeneralManager.GetCurrentCompanyCode, GeneralManager.GetGroupItemProviderIT, GeneralManager.GetCurrentUserID)) Or (UserManager.GetIsItemProviderGroup(GeneralManager.GetCurrentCompanyCode, GeneralManager.GetGroupItemProviderHR, GeneralManager.GetCurrentUserID)) Or (UserManager.GetIsItemProviderGroup(GeneralManager.GetCurrentCompanyCode, GeneralManager.GetGroupItemProviderCS, GeneralManager.GetCurrentUserID)) Then
      blnItemProvider = True
    End If
    If UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupLimitedAdmin, objMessage) IsNot Nothing Then
      blnLimitedAdmin = True
    End If
    If UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupAllModules, objMessage) IsNot Nothing Then
      blnAllModules = True
    End If
    If UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupViewAllRequest, objMessage) IsNot Nothing Then
      blnViewAllRequest = True
    End If
    If blnLimitedAdmin = False And blnAllModules = False And blnItemProvider = False And blnViewAllRequest = False Then
      'chkNewEmployee.Checked = True
      objEmployee = EmployeeManager.GetEmployee(GeneralManager.GetCurrentUserID, objMessage)
      If objEmployee IsNot Nothing Then
        If objEmployee.PositionType_Code = "HOD" Then
          txtSearchHODName.Text = objEmployee.Employee_Name
          txtSearchHODName.ReadOnly = True
          txtSearchHODName.CssClass = "cssTextBoxReadOnly"
          txtSearchHODID.Value = GeneralManager.GetCurrentUserID
        Else
          txtSearchReportingToName.Text = objEmployee.Employee_Name
          txtSearchReportingToName.ReadOnly = True
          txtSearchReportingToName.CssClass = "cssTextBoxReadOnly"
          txtSearchReportingToID.Value = GeneralManager.GetCurrentUserID
        End If
      Else

      End If

    End If
  End Sub


#End Region

#Region "Restricted Objects"

  Private Sub CheckRestriction_BrowseMode_Screen()

    Call UserManager.GetIsRestrictedAccess("IRHD001", False)

  End Sub

  Private Sub CheckRestriction_BrowseMode_AddNewRequestsButton()

    If (UserManager.GetIsRestrictedAccess("IRHD002", True)) Then
      btnAddNewRequest.Enabled = False
      btnAddNewRequest.CssClass = "cssButtonDisabled"
    End If

  End Sub



#End Region
End Class
