
Partial Class HistoryBrowse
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

      lblSearchRequestCategory.Text = Resources.Caption.RequestCategory
      lblSearchRequestRefNo.Text = Resources.Caption.RequestRefNo
      lblSearchSubCategory.Text = Resources.Caption.ItemProvider & "/" & Resources.Caption.ApplicationName
      lblSearchRequestType.Text = Resources.Caption.RequestType
      lblSearchEmployeeID.Text = Resources.Caption.EmployeeID
      lblSearchEmployeeName.Text = Resources.Caption.EmployeeName
      'lblSearchSystemName.Text = Resources.Caption.SystemDesc
      'lblSearchCompanyName.Text = Resources.Caption.CompanyName
      lblSearchDateFrom.Text = Resources.Caption.DateFrom
      lblSearchDateTo.Text = Resources.Caption.DateTo
      lblSearchPanel.Text = Resources.Caption.SearchPanel
      btnSearchHistory.Text = Resources.Caption.ButtonSearch
      lblSearchPanel.Text = Resources.Caption.SearchPanel
      cpe.CollapsedText = Resources.Caption.SearchPanel & " [+]"
      cpe.ExpandedText = Resources.Caption.SearchPanel & " [-]"

      lblPageTitle.Text = Resources.Caption.ScreenHistory
      Page.Title = Resources.Caption.ScreenHistory

      gvwHistory.EmptyDataText = Resources.Message.GridNoRecord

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
    Call CheckRestriction_BrowseMode_PrintButton()

  End Sub

  Private Sub ExecutePageLoad()

    '-----------------------------------------------------------------------------------------
    '---  1. Codes to be executed after page load.                                         ---
    '-----------------------------------------------------------------------------------------
    cexSearchDateFrom.Format = GeneralManager.GetDateTimeEntryFormatConfig
    cexSearchDateTo.Format = GeneralManager.GetDateTimeEntryFormatConfig
  End Sub

#End Region

#Region "Button Action"

  Protected Sub btnSearchHistory_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    gvwHistory.DataBind()
  End Sub

  Protected Sub btnPrint_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    'Dim strPop As String = "<script language='javascript'>" & vbCrLf & "window.open('CrystalReportView.aspx?id=HISTORY_REPORT" & "&para1=" & txtSearchUserID.Text & "&para2=" & txtSearchSystemName.Text & "&para3=" & txtSearchCompanyName.Text & "&para4=" & txtSearchDateFrom.Text & "&para5=" & txtSearchDateTo.Text & "','Report','width=790, height=485, scrollbars=yes, menubar=no, toolbar=no, statusbar=no, resizable=yes');" & vbCrLf & "</script>" & vbCrLf
    'ClientScript.RegisterStartupScript(Me.GetType, "Report", strPop)
  End Sub

  Protected Sub btnRequestForm_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    Dim strRequestID As String = CType(sender, Button).CommandArgument
    Dim objApproval As Approval = ApprovalManager.GetRequestForm(strRequestID, Nothing)

    If Not objApproval Is Nothing AndAlso Not String.IsNullOrEmpty(objApproval.Content_Type) Then
      Response.Clear()
      Response.Buffer = True
      Response.ContentType = objApproval.Content_Type
      Response.AddHeader("Content-Disposition", "attachment; filename=""" & objApproval.File_Name & """")
      Response.OutputStream().Write(objApproval.File_Content, 0, objApproval.File_Content.Length)
      Response.Flush()
      Response.Close()
    Else
      Dim strPop As String = "<script type='text/javascript'>alert('" & Resources.Message.RecordNotFound & "')</script>"
      ClientScript.RegisterStartupScript(Me.GetType, "NotFound", strPop)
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

#Region "Sub / Function"

  Protected Sub gvwHistory_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvwHistory.RowDataBound
    If e.Row.RowType = DataControlRowType.DataRow Then
      Dim btnRequestForm As Button = CType(e.Row.FindControl("btnRequestForm"), Button)
      Dim btnRequestHistory As Button = CType(e.Row.FindControl("btnRequestHistory"), Button)

      btnRequestForm.Text = Resources.Caption.ButtonForm
      btnRequestHistory.Text = Resources.Caption.History
      btnRequestHistory.OnClientClick = "window.open('popup_pages/ApprovalHistoryList.aspx?id=" & DataBinder.Eval(e.Row.DataItem, "Request_ID") & "','Details','width=790, height=485, scrollbars=yes, menubar=no, toolbar=no, statusbar=no, resizable=yes'); "

      '  Dim txtApprover1Remark As HiddenField = CType(e.Row.Cells(6).FindControl("txtApprover1Remark"), HiddenField)
      '  Dim txtApprover2Remark As HiddenField = CType(e.Row.Cells(6).FindControl("txtApprover2Remark"), HiddenField)
      '  Dim lblRemark As Label = CType(e.Row.Cells(6).FindControl("lblRemark"), Label)
      '  If txtApprover1Remark.Value <> "" Then
      '    lblRemark.Text = e.Row.Cells(4).Text & " : " & txtApprover1Remark.Value
      '  End If
      '  If txtApprover2Remark.Value <> "" Then
      '    If lblRemark.Text <> "" Then lblRemark.Text = lblRemark.Text & "<br />"
      '    lblRemark.Text = lblRemark.Text & e.Row.Cells(5).Text & " : " & txtApprover2Remark.Value
      '  End If
    ElseIf e.Row.RowType = DataControlRowType.Header Then
      e.Row.Cells(0).Text = Resources.Caption.RequestRefNo & " ▲"
      e.Row.Cells(1).Text = Resources.Caption.RequestDate
      e.Row.Cells(2).Text = Resources.Caption.RequestBy
      e.Row.Cells(3).Text = Resources.Caption.EmployeeID
      e.Row.Cells(4).Text = Resources.Caption.EmployeeName
      e.Row.Cells(5).Text = Resources.Caption.RequestedEffectiveDate
      e.Row.Cells(6).Text = Resources.Caption.RequestType
      e.Row.Cells(7).Text = Resources.Caption.ItemProviderAppName
      e.Row.Cells(8).Text = Resources.Caption.Action
      e.Row.Cells(9).Text = Resources.Caption.LastUpdatedBy
      e.Row.Cells(10).Text = Resources.Caption.LastUpdatedDate
    End If
  End Sub

  Protected Sub gvwHistory_Sort(ByVal sender As Object, ByVal e As GridViewSortEventArgs) Handles gvwHistory.Sorting
    Dim strDirection As String

    Select Case e.SortDirection
      Case "1" 'desc
        strDirection = " ▼"
      Case Else 'asc
        strDirection = " ▲"
    End Select

    For i As Integer = 0 To gvwHistory.Columns.Count - 1
      Dim objColumn As DataControlField = gvwHistory.Columns(i)

      objColumn.HeaderText = objColumn.HeaderText.Replace(" ▼", "").Replace(" ▲", "")

      If objColumn.SortExpression = e.SortExpression Then objColumn.HeaderText = objColumn.HeaderText + strDirection
    Next
  End Sub

  Protected Sub dtsHistorys_Selected(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsHistorys.Selected
    If e.OutputParameters("rObjMessage").MsgCode <> "" Then '--- Check For Error
      Response.Redirect("MessagePage.aspx?msgcode=" & e.OutputParameters("rObjMessage").MsgCode)
    End If
  End Sub

  Protected Sub Dropdown_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)

    Dim lstDropDown As DropDownList = CType(sender, DropDownList)
    If lstDropDown.Items.Count > 0 Then
      If (lstDropDown.Items(0).Value <> "") Then
        lstDropDown.Items.Insert(0, New ListItem(Resources.Caption.DropdownAllRecords, ""))
      Else
        lstDropDown.Items(0).Text = Resources.Caption.DropdownAllRecords
      End If
    Else
      lstDropDown.Items.Insert(0, New ListItem(Resources.Caption.DropdownAllRecords, ""))
    End If
  End Sub

  Protected Sub lstSearchRequestType_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)

    Dim lstSearchRequestType As DropDownList = CType(sender, DropDownList)
    If lstSearchRequestType.Items.Count > 0 Then
      If (lstSearchRequestType.Items(0).Value <> "") Then
        lstSearchRequestType.Items.Insert(0, New ListItem(Resources.Caption.DropdownAllRecords, ""))
      Else
        lstSearchRequestType.Items(0).Text = Resources.Caption.DropdownAllRecords
      End If
    Else
      lstSearchRequestType.Items.Insert(0, New ListItem(Resources.Caption.DropdownAllRecords, ""))
    End If
    For i As Integer = lstSearchRequestType.Items.Count - 1 To 0 Step -1
      If lstSearchRequestType.Items(i).Value = GeneralManager.GetRequestResetPassword Then
        lstSearchRequestType.Items.Remove(lstSearchRequestType.Items(i))
      End If
    Next
  End Sub

  Protected Sub lstSearchRequestCategory_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstSearchRequestCategory.SelectedIndexChanged
    lstSearchSubCategory.DataBind()
  End Sub

  Protected Sub lstSearchRequestCategory_DataBound(sender As Object, e As EventArgs)
    Dim lst As DropDownList = DirectCast(sender, DropDownList)
    GeneralManager.AddBlankDropDownAll(lst, "")
  End Sub
#End Region

#Region "Restricted Objects"

  Private Sub CheckRestriction_BrowseMode_Screen()

    Call UserManager.GetIsRestrictedAccess("HHEA001", False)

  End Sub

  Private Sub CheckRestriction_BrowseMode_PrintButton()

    If (UserManager.GetIsRestrictedAccess("HHEA009", True)) Then
      btnPrint.Enabled = False
      btnPrint.CssClass = "cssButtonDisabled"
    End If

  End Sub

#End Region


End Class
