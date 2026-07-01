Imports System.Data
Imports System.Collections.Generic

Partial Class PRApprovalBrowse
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
      If Not IsPostBack Then

        '--- Set Language

        lblEmployeeID.Text = Resources.Caption.EmployeeID
        lblEmployeeName.Text = Resources.Caption.EmployeeName
        lblSupervisor.Text = Resources.Caption.Supervisor
        lblHOD.Text = Resources.Caption.HOD
        lblRequestRefNo.Text = Resources.Caption.RequestRefNo
        lblRequestDate.Text = Resources.Caption.RequestDate
        lblSearchDateTo.Text = Resources.Caption._To
        lblItemProvider.Text = Resources.Caption.ItemProvider

        lblSearchPanel.Text = Resources.Caption.SearchPanel
        cpe.CollapsedText = Resources.Caption.SearchPanel & " [+]"
        cpe.ExpandedText = Resources.Caption.SearchPanel & " [-]"
        btnSearch.Text = Resources.Caption.ButtonSearch
        lblPageTitle.Text = Resources.Caption.ScreenApprovalBrowse
        Page.Title = Resources.Caption.ScreenApprovalBrowse

        gvwApproval.Columns(0).HeaderText = Resources.Caption.HandoverForm
        gvwApproval.Columns(1).HeaderText = Resources.Caption.HandoverDate & " ▲"
        gvwApproval.Columns(2).HeaderText = Resources.Caption.RequestRefNo
        gvwApproval.Columns(3).HeaderText = Resources.Caption.EmployeeName
        gvwApproval.Columns(4).HeaderText = Resources.Caption.Item
        gvwApproval.Columns(5).HeaderText = Resources.Caption.ItemInfo
        gvwApproval.Columns(6).HeaderText = Resources.Caption.ApproveReject
        gvwApproval.EmptyDataText = Resources.Message.GridNoRecord

        lblWarning.Text = ""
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

  End Sub

  Private Sub ExecutePageLoad()

    '-----------------------------------------------------------------------------------------
    '---  1. Codes to be executed after page load.                                         ---
    '-----------------------------------------------------------------------------------------
    If Request.QueryString("Type") IsNot Nothing Then
      If Request.QueryString("Type") = "C" Then
        'lstSearchStatus.SelectedValue = "1"
        lblPageTitle.Text = Resources.Caption.ApprovedRejectedList
        Page.Title = Resources.Caption.ApprovedRejectedList
        lblRequestDate.Text = Resources.Caption.ApprovedRejectedDate
      End If
    Else
      lblPageTitle.Text = Resources.Caption.PendingApproval
      Page.Title = Resources.Caption.PendingApproval
    End If
    'If lstSearchStatus.SelectedValue = "0" Then
    '  gvwApproval.Columns(2).HeaderText = gvwApproval.Columns(2).HeaderText.Replace(Resources.Caption.ApprovedRejectedDate, Resources.Caption.RequestDate)
    '  gvwApproval.Columns(7).Visible = False
    '  gvwApproval.Columns(9).HeaderText = Resources.Caption.ApproveReject
    'Else
    '  gvwApproval.Columns(2).HeaderText = gvwApproval.Columns(2).HeaderText.Replace(Resources.Caption.RequestDate, Resources.Caption.ApprovedRejectedDate)
    '  gvwApproval.Columns(7).Visible = True
    '  gvwApproval.Columns(9).HeaderText = Resources.Caption.View
    'End If

  End Sub

#End Region

#Region "Button Action"

  Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    'If lstSearchStatus.SelectedValue = "0" Then
    '  gvwApproval.Columns(2).HeaderText = gvwApproval.Columns(2).HeaderText.Replace(Resources.Caption.ApprovedRejectedDate, Resources.Caption.RequestDate)
    '  gvwApproval.Columns(7).Visible = False
    '  gvwApproval.Columns(9).HeaderText = Resources.Caption.ApproveReject
    'Else
    '  gvwApproval.Columns(2).HeaderText = gvwApproval.Columns(2).HeaderText.Replace(Resources.Caption.RequestDate, Resources.Caption.ApprovedRejectedDate)
    '  gvwApproval.Columns(7).Visible = True
    '  gvwApproval.Columns(9).HeaderText = Resources.Caption.View
    'End If
    lblWarning.Text = ""

    gvwApproval.DataBind()
    udpApproval.Update()
  End Sub

  Protected Sub btnReject_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    'Dim gvRow As GridViewRow = CType(CType(sender, Control).Parent.Parent, GridViewRow)
    'Dim index As Integer = gvRow.RowIndex
    'Dim i As Integer = 0

    'Dim txtUnikey As HiddenField = CType(gvwApproval.Rows(index).Cells(0).FindControl("txtUnikey"), HiddenField)
    'Dim txtRemark As TextBox = CType(gvwApproval.Rows(index).Cells(0).FindControl("txtRemark"), TextBox)
    'Dim txtSystemCode As HiddenField = CType(gvwApproval.Rows(index).Cells(0).FindControl("txtSystemCode"), HiddenField)
    'Dim txtRequestSysNo As HiddenField = CType(gvwApproval.Rows(index).Cells(0).FindControl("txtRequestSysNo"), HiddenField)
    'Dim txtUserID As HiddenField = CType(gvwApproval.Rows(index).Cells(0).FindControl("txtUserID"), HiddenField)

    'Dim objApproval As New Approval
    'Dim cvRemark As CustomValidator
    'Dim cvRemarkList As CustomValidator
    'Dim objMessage As MessageObject = Nothing
    'cvRemark = CType(gvwApproval.Rows(index).Cells(1).FindControl("cvRemark"), CustomValidator)
    'If txtRemark.Text.Trim = "" Then
    '  For i = 0 To gvwApproval.Rows.Count - 1
    '    cvRemarkList = CType(gvwApproval.Rows(i).Cells(1).FindControl("cvRemark"), CustomValidator)
    '    cvRemarkList.Enabled = False
    '  Next
    '  cvRemark.Enabled = True
    'Else
    '  'If cvRemark.IsValid = False Then
    '  '  Exit Sub
    '  'End If

    '  If txtRequestSysNo.Value = "" Then
    '    objMessage = ApprovalManager.UpdateApproval(txtUnikey.Value, txtRemark.Text, GeneralManager.GetApprovalStatusRejected)
    '  Else
    '    objMessage = ApprovalManager.UpdateApprovalItem(txtRequestSysNo.Value, txtSystemCode.Value, txtUserID.Value, txtRemark.Text, GeneralManager.GetApprovalStatusRejected)
    '    Dim objRequestItem As RequestItem = New RequestItem
    '    objRequestItem.Company_Code = GeneralManager.GetCurrentCompanyCode
    '    objRequestItem.Request_SysNo = txtRequestSysNo.Value
    '    objRequestItem.Status = GeneralManager.GetRequestStatusRejected
    '    'If objMessage.MsgCode = "" Then RequestItemManager.UpdateRequestStatus(objRequestItem)
    '    If objMessage.MsgCode = "" Then
    '      'RequestItemManager.DeleteRequestItemRemarks(objRequestItem.Request_SysNo)
    '      RequestItemManager.UpdateRequestItemRemarksStatus(objRequestItem.Request_SysNo, "")
    '      RequestItemManager.UpdateRequestStatus(objRequestItem)
    '    End If
    '  End If

    '  If (objMessage.MsgCode = "") Then '--- Check For Error      
    '    RefreshGridServer()
    '    mpeRejectDone.Show()
    '  Else
    '    Response.Redirect("MessagePage.aspx?msgcode=" & objMessage.MsgCode)
    '  End If
    'End If


  End Sub

  Protected Sub btnApprove_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    'Dim gvRow As GridViewRow = CType(CType(sender, Control).Parent.Parent, GridViewRow)
    'Dim index As Integer = gvRow.RowIndex

    'Dim txtUnikey As HiddenField = CType(gvwApproval.Rows(index).Cells(0).FindControl("txtUnikey"), HiddenField)
    'Dim txtSystemCode As HiddenField = CType(gvwApproval.Rows(index).Cells(0).FindControl("txtSystemCode"), HiddenField)
    'Dim txtRemark As TextBox = CType(gvwApproval.Rows(index).Cells(0).FindControl("txtRemark"), TextBox)
    'Dim txtRequestSysNo As HiddenField = CType(gvwApproval.Rows(index).Cells(0).FindControl("txtRequestSysNo"), HiddenField)
    'Dim txtUserID As HiddenField = CType(gvwApproval.Rows(index).Cells(0).FindControl("txtUserID"), HiddenField)
    'Dim objApproval As Approval = New Approval
    'Dim blnSystemUpdate As Boolean = False

    'Dim objMessage As MessageObject = Nothing
    'If txtRequestSysNo.Value = "" Then
    '  objMessage = ApprovalManager.UpdateApproval(txtUnikey.Value, txtRemark.Text, GeneralManager.GetApprovalStatusApproved)
    '  blnSystemUpdate = True
    'Else
    '  objMessage = ApprovalManager.UpdateApprovalItem(txtRequestSysNo.Value, txtSystemCode.Value, txtUserID.Value, txtRemark.Text, GeneralManager.GetApprovalStatusApproved)
    '  objApproval = ApprovalManager.GetApprovalItemStatus(txtRequestSysNo.Value, "", txtUserID.Value, objMessage)
    '  Dim objRequestItem As RequestItem = New RequestItem
    '  objRequestItem.Company_Code = GeneralManager.GetCurrentCompanyCode
    '  objRequestItem.Request_SysNo = txtRequestSysNo.Value
    '  objRequestItem.Status = objApproval.Status
    '  If objApproval.Status = GeneralManager.GetApprovalStatusApprovedWithEffectiveDate Then objRequestItem.Status = GeneralManager.GetRequestItemStatusActive
    '  If objMessage.MsgCode = "" Then objMessage = RequestItemManager.UpdateRequestStatus(objRequestItem)
    '  If objMessage.MsgCode = "" And objApproval.Status = GeneralManager.GetApprovalStatusApprovedWithEffectiveDate Then
    '    objMessage = ApprovalManager.DeleteApprovalItems(txtRequestSysNo.Value)
    '    If objMessage.MsgCode = "" Then
    '      Dim lstItemIT As List(Of HandoverItem) = New List(Of HandoverItem)
    '      Dim lstItemHRAdmin As List(Of HandoverItem) = New List(Of HandoverItem)
    '      Dim lstItemCS As List(Of HandoverItem) = New List(Of HandoverItem)
    '      Dim dsFulfillment As DataSet


    '      lstItemIT = RequestItemManager.GetRequestItemDetailsForHandover(txtRequestSysNo.Value, GeneralManager.GetItemProviderITCode, GeneralManager.GetRequestItemDetailStatusActive, "", objMessage)
    '      lstItemHRAdmin = RequestItemManager.GetRequestItemDetailsForHandover(txtRequestSysNo.Value, GeneralManager.GetItemProviderHRCode, GeneralManager.GetRequestItemDetailStatusActive, "", objMessage)
    '      lstItemCS = RequestItemManager.GetRequestItemDetailsForHandover(txtRequestSysNo.Value, GeneralManager.GetItemProviderCorporateSecretaryCode, GeneralManager.GetRequestItemDetailStatusActive, "", objMessage)

    '      dsFulfillment = RequestItemManager.GetRequestItemListForFulFillment("", "", "", False, objMessage)

    '      If lstItemIT.Count = 0 And lstItemHRAdmin.Count = 0 And lstItemCS.Count = 0 And dsFulfillment.Tables(0).Rows.Count = 0 Then
    '        objRequestItem.Status = GeneralManager.GetRequestItemStatusFulfilled
    '        objMessage = RequestItemManager.UpdateRequestStatus(objRequestItem)
    '      End If

    '    End If

    '  End If
    'End If


    'If (objMessage.MsgCode = "") Then '--- Check For Error 
    '  If blnSystemUpdate = True Then ApprovalManager.TransferEffectiveUser(True, objMessage)
    '  RefreshGridServer()
    '  mpeApproveDone.Show()
    'Else
    '  Response.Redirect("MessagePage.aspx?msgcode=" & objMessage.MsgCode)
    'End If
  End Sub

  Protected Sub btnRejectAll_Click()

    'Dim i As Integer = 0
    'Dim intSuccess As Integer = 0
    'Dim intFail As Integer = 0
    'Dim chkDefaultValue As CheckBox
    'Dim objApproval As New Approval
    'Dim objMessage As MessageObject = Nothing
    'Dim txtRemark As TextBox
    'Dim cvRemark As CustomValidator = CType(gvwApproval.Rows(i).Cells(1).FindControl("cvRemark"), CustomValidator)
    ''For i = 0 To gvwApproval.Rows.Count - 1
    ''  chkDefaultValue = CType(gvwApproval.Rows(i).Cells(3).FindControl("chkDefaultValue"), CheckBox)
    ''  If chkDefaultValue.Checked = True Then
    ''    Dim cvRemark As CustomValidator = CType(gvwApproval.Rows(i).Cells(1).FindControl("cvRemark"), CustomValidator)
    ''    If cvRemark.IsValid = False Then
    ''      udpApproval.Update()
    ''      cvRemark.Validate()
    ''      Exit Sub
    ''    End If
    ''  End If
    ''Next

    'For i = 0 To gvwApproval.Rows.Count - 1
    '  chkDefaultValue = CType(gvwApproval.Rows(i).Cells(3).FindControl("chkDefaultValue"), CheckBox)
    '  cvRemark = CType(gvwApproval.Rows(i).Cells(1).FindControl("cvRemark"), CustomValidator)
    '  txtRemark = CType(gvwApproval.Rows(i).Cells(0).FindControl("txtRemark"), TextBox)

    '  If chkDefaultValue.Checked = True Then
    '    If txtRemark.Text.Trim = "" Then
    '      cvRemark.Enabled = True
    '      udpApproval.Update()
    '      cvRemark.Validate()
    '      Exit Sub
    '    Else
    '      cvRemark.Enabled = False
    '    End If

    '  Else
    '    cvRemark.Enabled = False
    '  End If
    'Next


    'For i = 0 To gvwApproval.Rows.Count - 1
    '  chkDefaultValue = CType(gvwApproval.Rows(i).Cells(3).FindControl("chkDefaultValue"), CheckBox)
    '  If chkDefaultValue.Checked = True Then

    '    Dim txtUnikey As HiddenField = CType(gvwApproval.Rows(i).Cells(0).FindControl("txtUnikey"), HiddenField)
    '    Dim txtCompanyCode As HiddenField = CType(gvwApproval.Rows(i).Cells(0).FindControl("txtCompanyCode"), HiddenField)
    '    Dim txtSystemCode As HiddenField = CType(gvwApproval.Rows(i).Cells(0).FindControl("txtSystemCode"), HiddenField)
    '    Dim txtRequestSysNo As HiddenField = CType(gvwApproval.Rows(i).Cells(0).FindControl("txtRequestSysNo"), HiddenField)
    '    Dim txtUserID As HiddenField = CType(gvwApproval.Rows(i).Cells(0).FindControl("txtUserID"), HiddenField)

    '    txtRemark = CType(gvwApproval.Rows(i).Cells(0).FindControl("txtRemark"), TextBox)

    '    If txtRequestSysNo.Value = "" Then
    '      objMessage = ApprovalManager.UpdateApproval(txtUnikey.Value, txtRemark.Text, GeneralManager.GetApprovalStatusRejected)
    '    Else
    '      objMessage = ApprovalManager.UpdateApprovalItem(txtRequestSysNo.Value, txtSystemCode.Value, txtUserID.Value, txtRemark.Text, GeneralManager.GetApprovalStatusRejected)
    '      Dim objRequestItem As RequestItem = New RequestItem
    '      objRequestItem.Company_Code = GeneralManager.GetCurrentCompanyCode
    '      objRequestItem.Request_SysNo = txtRequestSysNo.Value
    '      objRequestItem.Status = GeneralManager.GetRequestItemStatusRejected
    '      If objMessage.MsgCode = "" Then
    '        'RequestItemManager.DeleteRequestItemRemarks(objRequestItem.Request_SysNo)
    '        RequestItemManager.UpdateRequestItemRemarksStatus(objRequestItem.Request_SysNo, "")
    '        RequestItemManager.UpdateRequestStatus(objRequestItem)
    '      End If
    '    End If
    '    If (objMessage.MsgCode = "") Then '--- Check For Error      
    '      intSuccess = intSuccess + 1
    '    Else
    '      intFail = intFail + 1
    '    End If

    '  End If
    'Next

    'If (intFail = 0) Then '--- Check For Error      
    '  RefreshGridServer()
    '  mpeRejectDone.Show()
    'Else
    '  Response.Redirect("MessagePage.aspx?msgcode=" & objMessage.MsgCode)
    'End If

  End Sub

  Protected Sub btnApproveAll_Click()

    'Dim i As Integer = 0
    'Dim intSuccess As Integer = 0
    'Dim intFail As Integer = 0

    'Dim objSystemAccess As New SystemAccess
    'Dim objMessage As MessageObject = Nothing
    'Dim objApproval As Approval = Nothing
    'Dim blnSystemUpdate As Boolean = False
    'For i = 0 To gvwApproval.Rows.Count - 1
    '  Dim chkDefaultValue As CheckBox = CType(gvwApproval.Rows(i).Cells(3).FindControl("chkDefaultValue"), CheckBox)
    '  If chkDefaultValue.Checked = True Then

    '    Dim txtUnikey As HiddenField = CType(gvwApproval.Rows(i).Cells(0).FindControl("txtUnikey"), HiddenField)
    '    Dim txtCompanyCode As HiddenField = CType(gvwApproval.Rows(i).Cells(0).FindControl("txtCompanyCode"), HiddenField)
    '    Dim txtRemark As TextBox = CType(gvwApproval.Rows(i).Cells(0).FindControl("txtRemark"), TextBox)
    '    Dim txtSystemCode As HiddenField = CType(gvwApproval.Rows(i).Cells(0).FindControl("txtSystemCode"), HiddenField)
    '    Dim txtRequestSysNo As HiddenField = CType(gvwApproval.Rows(i).Cells(0).FindControl("txtRequestSysNo"), HiddenField)
    '    Dim txtUserID As HiddenField = CType(gvwApproval.Rows(i).Cells(0).FindControl("txtUserID"), HiddenField)

    '    If txtRequestSysNo.Value = "" Then
    '      objMessage = ApprovalManager.UpdateApproval(txtUnikey.Value, txtRemark.Text, GeneralManager.GetApprovalStatusApproved)
    '      blnSystemUpdate = True
    '    Else
    '      objMessage = ApprovalManager.UpdateApprovalItem(txtRequestSysNo.Value, txtSystemCode.Value, txtUserID.Value, txtRemark.Text, GeneralManager.GetApprovalStatusApproved)
    '      objApproval = ApprovalManager.GetApprovalItemStatus(txtRequestSysNo.Value, "", txtUserID.Value, objMessage)
    '      Dim objRequestItem As RequestItem = New RequestItem
    '      objRequestItem.Company_Code = GeneralManager.GetCurrentCompanyCode
    '      objRequestItem.Request_SysNo = txtRequestSysNo.Value
    '      objRequestItem.Status = objApproval.Status
    '      If objApproval.Status = GeneralManager.GetApprovalStatusApprovedWithEffectiveDate Then objRequestItem.Status = GeneralManager.GetRequestItemStatusActive
    '      If objMessage.MsgCode = "" Then RequestItemManager.UpdateRequestStatus(objRequestItem)
    '      If objMessage.MsgCode = "" And objApproval.Status = GeneralManager.GetApprovalStatusApprovedWithEffectiveDate Then
    '        objMessage = ApprovalManager.DeleteApprovalItems(txtRequestSysNo.Value)
    '        If objMessage.MsgCode = "" Then
    '          Dim lstItemIT As List(Of HandoverItem) = New List(Of HandoverItem)
    '          Dim lstItemHRAdmin As List(Of HandoverItem) = New List(Of HandoverItem)
    '          Dim lstItemCS As List(Of HandoverItem) = New List(Of HandoverItem)
    '          Dim dsFulfillment As DataSet

    '          lstItemIT = RequestItemManager.GetRequestItemDetailsForHandover(txtRequestSysNo.Value, GeneralManager.GetItemProviderITCode, GeneralManager.GetRequestItemDetailStatusActive, "", objMessage)
    '          lstItemHRAdmin = RequestItemManager.GetRequestItemDetailsForHandover(txtRequestSysNo.Value, GeneralManager.GetItemProviderHRCode, GeneralManager.GetRequestItemDetailStatusActive, "", objMessage)
    '          lstItemCS = RequestItemManager.GetRequestItemDetailsForHandover(txtRequestSysNo.Value, GeneralManager.GetItemProviderCorporateSecretaryCode, GeneralManager.GetRequestItemDetailStatusActive, "", objMessage)
    '          dsFulfillment = RequestItemManager.GetRequestItemListForFulFillment("", "", "", False, objMessage)

    '          If lstItemIT.Count = 0 And lstItemHRAdmin.Count = 0 And lstItemCS.Count = 0 And dsFulfillment.Tables(0).Rows.Count = 0 Then
    '            objRequestItem.Status = GeneralManager.GetRequestItemStatusFulfilled
    '            objMessage = RequestItemManager.UpdateRequestStatus(objRequestItem)
    '          End If

    '        End If
    '      End If
    '    End If

    '    If (objMessage.MsgCode = "") Then '--- Check For Error      
    '      intSuccess = intSuccess + 1
    '    Else
    '      intFail = intFail + 1
    '    End If

    '  End If
    'Next

    'If (intFail = 0) Then '--- Check For Error  
    '  If blnSystemUpdate = True Then ApprovalManager.TransferEffectiveUser(True, objMessage)
    '  RefreshGridServer()
    '  mpeApproveDone.Show()
    'Else
    '  Response.Redirect("MessagePage.aspx?msgcode=" & objMessage.MsgCode)
    'End If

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

  Protected Sub cvRemark_OnServerValidate(ByVal source As Object, ByVal args As ServerValidateEventArgs)
    Dim gvRow As GridViewRow = CType(CType(source, Control).Parent.Parent, GridViewRow)
    Dim index As Integer = gvRow.RowIndex
    Dim txtRemark As TextBox = CType(gvwApproval.Rows(index).Cells(1).FindControl("txtRemark"), TextBox)
    If txtRemark.Text.Trim = "" Then
      args.IsValid = False
    Else
      args.IsValid = True
    End If
  End Sub

#End Region

#Region "Sub / Function"

  Private Sub ShowPopupMessage(ByVal rStrMessage As String, ByVal rStrMsgType As String)
    Dim mstCommonPage As CommonMasterPage = Me.Master
    mstCommonPage.ShowPopup(rStrMessage, rStrMsgType)
  End Sub

  Protected Sub gvwApproval_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvwApproval.RowDataBound
    If e.Row.RowType = DataControlRowType.DataRow Then
      Dim objApproval As Approval = e.Row.DataItem
      Dim btnView As Button = CType(e.Row.Cells(6).FindControl("btnView"), Button)
      btnView.Text = Resources.Caption.ApproveReject
      If Request.QueryString("Type") IsNot Nothing Then
        If Request.QueryString("Type") = "C" Then
          btnView.Text = Resources.Caption.View
        End If
      End If
      Dim strScript As String = ""
      strScript = strScript & "window.open("
      strScript = strScript & "'popup_pages/PRApprovalForm.aspx?"
      strScript = strScript & "hoid=" & objApproval.Handover_SysNo & "&"
      strScript = strScript & "reqid=" & objApproval.Request_Sys_No & "',"
      strScript = strScript & "'Details',"
      strScript = strScript & "'width=800px,"
      strScript = strScript & "height=600px,"
      strScript = strScript & "scrollbars=yes, menubar=no, toolbar=no, statusbar=no, resizable=no, location=no,"
      strScript = strScript & "left=100px,"
      strScript = strScript & "top=100px');"
      btnView.Attributes.Add("OnClick", strScript)

    End If
  End Sub

  Protected Sub gvwApproval_Sort(ByVal sender As Object, ByVal e As GridViewSortEventArgs) Handles gvwApproval.Sorting

    Dim strDirection As String

    Select Case e.SortDirection
      Case "1" 'desc
        strDirection = " ▼"
      Case Else 'asc
        strDirection = " ▲"
    End Select

    For i = 0 To gvwApproval.Columns.Count - 1
      gvwApproval.Columns(i).HeaderText =
        gvwApproval.Columns(i).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
    Next

    Select Case e.SortExpression
      Case "Handover_Form"
        gvwApproval.Columns(0).HeaderText = gvwApproval.Columns(0).HeaderText + strDirection
      Case "Handover_Date"
        gvwApproval.Columns(1).HeaderText = gvwApproval.Columns(1).HeaderText + strDirection
      Case "Request_RefNo"
        gvwApproval.Columns(2).HeaderText = gvwApproval.Columns(2).HeaderText + strDirection
      Case "Employee_Name"
        gvwApproval.Columns(3).HeaderText = gvwApproval.Columns(3).HeaderText + strDirection
      Case "Item"
        gvwApproval.Columns(4).HeaderText = gvwApproval.Columns(4).HeaderText + strDirection
      Case Else
        gvwApproval.Columns(1).HeaderText = gvwApproval.Columns(1).HeaderText + strDirection
    End Select
  End Sub

  Protected Sub dtsApprovals_Selected(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsApprovals.Selected
    If (e.OutputParameters("rObjMessage").MsgCode <> "") Then '--- Check For Error
      Response.Redirect("MessagePage.aspx?msgcode=" & e.OutputParameters("rObjMessage").MsgCode)
    End If
  End Sub

  Protected Sub dtsUserItemProviderList_Selecting(ByVal sender As Object, ByVal e As ObjectDataSourceSelectingEventArgs) Handles dtsUserItemProviderList.Selecting
    e.InputParameters("rStrUserID") = GeneralManager.GetCurrentUserID
  End Sub
  Protected Sub RefreshGridServer()
    gvwApproval.DataBind()
    udpApproval.Update()
  End Sub

  Protected Sub lstSearchItemProvider_DataBound(sender As Object, e As EventArgs)
    Dim lst As DropDownList = DirectCast(sender, DropDownList)
    GeneralManager.AddBlankDropDownAll(lst, "")
  End Sub

#End Region

#Region "Restricted Objects"

  Private Sub CheckRestriction_BrowseMode_Screen()

    Call UserManager.GetIsRestrictedAccess("PR00001", False)

  End Sub

#End Region

End Class

