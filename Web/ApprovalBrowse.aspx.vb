Imports System.Data
Imports System.Collections.Generic


Partial Class ApprovalBrowse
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

                lblSearchRequestCategory.Text = Resources.Caption.RequestCategory
                lblSearchDesc.Text = Resources.Caption.Description
                lblSearchAppOwner.Text = Resources.Caption.AppOwner
                lblSearchRequestType.Text = Resources.Caption.RequestType
                lblEmployeeID.Text = Resources.Caption.EmployeeID
                lblEmployeeName.Text = Resources.Caption.EmployeeName
                lblSearchStatus.Text = Resources.Caption.Status
                lblRequestDate.Text = Resources.Caption.RequestDate
                lblSearchDateTo.Text = Resources.Caption._To

                lblSearchPanel.Text = Resources.Caption.SearchPanel
                cpe.CollapsedText = Resources.Caption.SearchPanel & " [+]"
                cpe.ExpandedText = Resources.Caption.SearchPanel & " [-]"
                btnSearch.Text = Resources.Caption.ButtonSearch
                btnRejectAll.Text = Resources.Caption.ButtonRejectAll
                btnApproveAll.Text = Resources.Caption.ButtonApproveAll
                lblPageTitle.Text = Resources.Caption.ScreenApprovalBrowse
                Page.Title = Resources.Caption.ScreenApprovalBrowse

                gvwApproval.Columns(0).HeaderText = Resources.Caption.RequestCategory
                gvwApproval.Columns(1).HeaderText = Resources.Caption.Description
                gvwApproval.Columns(2).HeaderText = Resources.Caption.RequestDate & " ▲"
                gvwApproval.Columns(3).HeaderText = Resources.Caption.AppOwner
                gvwApproval.Columns(4).HeaderText = Resources.Caption.EmployeeID
                gvwApproval.Columns(5).HeaderText = Resources.Caption.EmployeeName
                gvwApproval.Columns(6).HeaderText = Resources.Caption.RequestType
                gvwApproval.Columns(7).HeaderText = Resources.Caption.Action
                gvwApproval.Columns(8).HeaderText = Resources.Caption.Remarks
                gvwApproval.Columns(10).HeaderText = Resources.Caption.CommentedByReviewer
                gvwApproval.EmptyDataText = Resources.Message.GridNoRecord

                SetEnableDisableButton()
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


        If btnApproveAll IsNot Nothing Then btnApproveAll.Attributes.Add("onclick", " this.disabled = true; " + ClientScript.GetPostBackEventReference(btnApproveAll, Nothing) + ";")

        If btnRejectAll IsNot Nothing Then btnRejectAll.Attributes.Add("onclick", " this.disabled = true; " + ClientScript.GetPostBackEventReference(btnRejectAll, Nothing) + ";")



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

        If Not IsPostBack Then
            lstSearchStatus.DataBind()
        End If

        If lstSearchStatus.SelectedValue = "0" Then
            gvwApproval.Columns(2).HeaderText = gvwApproval.Columns(2).HeaderText.Replace(Resources.Caption.ApprovedRejectedDate, Resources.Caption.RequestDate)
            gvwApproval.Columns(7).Visible = False
            gvwApproval.Columns(9).HeaderText = Resources.Caption.ApproveReject
        Else
            gvwApproval.Columns(2).HeaderText = gvwApproval.Columns(2).HeaderText.Replace(Resources.Caption.RequestDate, Resources.Caption.ApprovedRejectedDate)
            gvwApproval.Columns(7).Visible = True
            gvwApproval.Columns(9).HeaderText = Resources.Caption.View

        End If



    End Sub

#End Region

#Region "Button Action"

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        If lstSearchStatus.SelectedValue = "0" Then
            gvwApproval.Columns(2).HeaderText = gvwApproval.Columns(2).HeaderText.Replace(Resources.Caption.ApprovedRejectedDate, Resources.Caption.RequestDate)
            gvwApproval.Columns(7).Visible = False
            gvwApproval.Columns(9).HeaderText = Resources.Caption.ApproveReject
        Else
            gvwApproval.Columns(2).HeaderText = gvwApproval.Columns(2).HeaderText.Replace(Resources.Caption.RequestDate, Resources.Caption.ApprovedRejectedDate)
            gvwApproval.Columns(7).Visible = True
            gvwApproval.Columns(9).HeaderText = Resources.Caption.View
        End If
        lblWarning.Text = ""

        gvwApproval.DataBind()
        udpApproval.Update()
        btnRejectAll.Enabled = False
        btnRejectAll.CssClass = "cssButtonLongDisabled"
        btnApproveAll.Enabled = False
        btnApproveAll.CssClass = "cssButtonLongDisabled"
        SetEnableDisableButton()
    End Sub

    Protected Sub chkSelectAll_CheckedChanged()
        If Not gvwApproval.HeaderRow Is Nothing Then
            Dim i As Integer = 0
            Dim chkSelectAll As CheckBox = CType(gvwApproval.HeaderRow.FindControl("chkSelectAll"), CheckBox)
            If chkSelectAll.Checked = True Then
                For i = 0 To gvwApproval.Rows.Count - 1
                    Dim chkDefaultValue As CheckBox = CType(gvwApproval.Rows(i).Cells(7).FindControl("chkDefaultValue"), CheckBox)
                    If chkDefaultValue.Visible = True Then chkDefaultValue.Checked = True
                Next
            Else
                For i = 0 To gvwApproval.Rows.Count - 1
                    Dim chkDefaultValue As CheckBox = CType(gvwApproval.Rows(i).Cells(7).FindControl("chkDefaultValue"), CheckBox)
                    chkDefaultValue.Checked = False
                Next
            End If
            chkDefaultValue_CheckedChanged()
        End If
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

    Protected Sub lstSearchRequestType_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
        If (lstSearchRequestType.Items(0).Value <> "") Then
            Call GeneralManager.AddBlankDropDownAll(lstSearchRequestType, "")
        End If
        If lstSearchRequestType.Items.FindByValue(GeneralManager.GetRequestResetPassword) IsNot Nothing Then
            lstSearchRequestType.Items.Remove(lstSearchRequestType.Items.FindByValue(GeneralManager.GetRequestResetPassword))
        End If
        If lstSearchRequestType.Items.FindByValue(GeneralManager.GetRequestMassDelete) IsNot Nothing Then
            lstSearchRequestType.Items.Remove(lstSearchRequestType.Items.FindByValue(GeneralManager.GetRequestMassDelete))
        End If
        If lstSearchRequestType.Items.FindByValue(GeneralManager.GetRequestDisable) IsNot Nothing Then
            lstSearchRequestType.Items.Remove(lstSearchRequestType.Items.FindByValue(GeneralManager.GetRequestDisable))
        End If
    End Sub

    Protected Sub lstSearchSystemDescription_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
        If (lstSearchSystemDescription.Items(0).Value <> "") Then
            Call GeneralManager.AddBlankDropDownAll(lstSearchSystemDescription, "")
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
            'For System
            Dim objMessage As MessageObject = New MessageObject
            Dim txtRequestSysNo As HiddenField = CType(e.Row.Cells(0).FindControl("txtRequestSysNo"), HiddenField)
            Dim txtUserID As HiddenField = CType(e.Row.Cells(0).FindControl("txtUserID"), HiddenField)
            Dim txtReviewCommentCount As HiddenField = CType(e.Row.Cells(0).FindControl("txtReviewCommentCount"), HiddenField)
            Dim imgExclamation As Image = CType(e.Row.Cells(0).FindControl("imgExclamation"), Image)
            Dim lblRequestCategory As Label = CType(e.Row.Cells(0).FindControl("lblRequestCategory"), Label)

            Dim btnApprove As ImageButton = CType(e.Row.Cells(0).FindControl("btnApprove"), ImageButton)
            Dim btnReject As ImageButton = CType(e.Row.Cells(0).FindControl("btnReject"), ImageButton)
            btnApprove.Attributes.Add("onclick", " this.disabled = true; " + ClientScript.GetPostBackEventReference(btnApprove, Nothing) + ";")
            btnReject.Attributes.Add("onclick", " this.disabled = true; " + ClientScript.GetPostBackEventReference(btnReject, Nothing) + ";")

            Dim txtRequestStatus As HiddenField = CType(e.Row.Cells(0).FindControl("txtRequestStatus"), HiddenField)
            Dim lblRequestStatus As Label = CType(e.Row.Cells(0).FindControl("lblRequestStatus"), Label)

            If Request.QueryString("Type") = "C" Then
                If txtRequestStatus.Value <> GeneralManager.GetRequestStatusRejected Then
                    lblRequestStatus.Text = Resources.Caption.Approved
                End If
            End If

            If txtRequestSysNo.Value = "" Then
                Dim txtApprover1Name As HiddenField = CType(e.Row.Cells(0).FindControl("txtApprover1Name"), HiddenField)
                Dim txtApprover1Remark As HiddenField = CType(e.Row.Cells(0).FindControl("txtApprover1Remark"), HiddenField)
                Dim txtApprover1Date As HiddenField = CType(e.Row.Cells(0).FindControl("txtApprover1Date"), HiddenField)
                Dim lblSystemDesc As Label = CType(e.Row.Cells(0).FindControl("lblSystemDesc"), Label)
                Dim lblSystemCompany As Label = CType(e.Row.Cells(0).FindControl("lblSystemCompany"), Label)
                Dim lblRequestType As Label = CType(e.Row.Cells(0).FindControl("lblRequestType"), Label)
                Dim lblUserName As Label = CType(e.Row.Cells(0).FindControl("lblUserName"), Label)
                Dim lblConnStatus As Label = CType(e.Row.Cells(0).FindControl("lblConnStatus"), Label)
                Dim chkDefaultValue As CheckBox = CType(e.Row.Cells(0).FindControl("chkDefaultValue"), CheckBox)
                Dim btnView As LinkButton = CType(e.Row.Cells(0).FindControl("btnView"), LinkButton)

                Dim txtSystemCode As HiddenField = CType(e.Row.Cells(0).FindControl("txtSystemCode"), HiddenField)
                Dim txtNavigateUrl As HiddenField = CType(e.Row.Cells(0).FindControl("txtNavigateUrl"), HiddenField)

                Dim objSystemAccess As New SystemAccess

                Dim strResult As String = ""


                If txtApprover1Name.Value <> "" Then
                    lblSystemDesc.ToolTip = "Approver 1: " & txtApprover1Name.Value & vbCrLf & "Remark: " & txtApprover1Remark.Value & vbCrLf & "Date: " & txtApprover1Date.Value
                End If

                objSystemAccess = New SystemAccess

                objSystemAccess = SystemAccessManager.GetServer(txtSystemCode.Value, objMessage)
                strResult = SystemAccessManager.TestDatabaseConnection(objSystemAccess)
                If strResult <> Resources.Caption.OK Then
                    btnApprove.Visible = False
                    btnReject.Visible = False
                    lblConnStatus.Visible = True
                    lblConnStatus.Text = Resources.Caption.Failed
                    chkDefaultValue.Checked = False
                    chkDefaultValue.Visible = False
                    lblWarning.Text = Resources.Message.FailedServer
                End If
                objSystemAccess.Access_TableName = objSystemAccess.Access_TableName & GeneralManager.GetTemporaryTable
                If txtNavigateUrl.Value.Contains("RCSUserBrowse.aspx") Then
                    Dim objRCS As RCS = RCSManager.GetUser(txtSystemCode.Value, GeneralManager.GetTemporaryTable, txtUserID.Value, objMessage)
                    lblUserName.Text = objRCS.User_Name + " (" + objRCS.User_Login_ID + ")"
                    If strResult = Resources.Caption.OK Then strResult = SystemAccessManager.GetUserLoginExists(objRCS.User_Login_ID, "___", objSystemAccess)
                ElseIf txtNavigateUrl.Value.Contains("HDPUserBrowse.aspx") Then
                    Dim objHDP As HDP
                    Dim strTechnician As String = "___"
                    If txtUserID.Value.StartsWith("T") = True Then
                        objHDP = HDPManager.GetTechnician(txtSystemCode.Value, GeneralManager.GetTemporaryTable, txtUserID.Value.Substring(1), objMessage)
                        txtUserID.Value = txtUserID.Value.Substring(1)
                        txtNavigateUrl.Value = txtNavigateUrl.Value.Replace("User", "Technician")
                        strTechnician = "T"
                    Else
                        objHDP = HDPManager.GetUser(txtSystemCode.Value, GeneralManager.GetTemporaryTable, txtUserID.Value, objMessage)
                        If objSystemAccess.UserID_Format = "2" Then
                            objHDP.User_Login_ID = objHDP.Employee_ID
                        End If
                        strTechnician = "R"
                    End If

                    If Not objHDP Is Nothing Then
                        lblUserName.Text = objHDP.User_Name + " (" + objHDP.User_Login_ID + ")"

                    End If
                    If strResult = Resources.Caption.OK Then strResult = SystemAccessManager.GetUserLoginExists(objHDP.User_Login_ID, strTechnician, objSystemAccess)
                Else
                    If strResult = Resources.Caption.OK Then strResult = SystemAccessManager.GetUserLoginExists(txtUserID.Value, "___", objSystemAccess)
                End If
                If strResult <> Resources.Caption.OK Then
                    e.Row.Visible = False
                End If


                If txtNavigateUrl.Value <> "" Then

                    Dim strScript As String = ""

                    strScript = ""
                    strScript = strScript & "window.open("
                    strScript = strScript & "'popup_pages/ApprovalForm.aspx?"
                    strScript = strScript & "reqid=" & txtRequestSysNo.Value & "&"
                    strScript = strScript & "cat=" & lblRequestCategory.Text & "&"
                    strScript = strScript & "eid=" & txtUserID.Value & "&"
                    strScript = strScript & "stat=" & txtRequestStatus.Value & "&"
                    strScript = strScript & "sb=" & lstSearchStatus.SelectedValue & "',"
                    strScript = strScript & "'Details',"
                    strScript = strScript & "'width=800px,"
                    strScript = strScript & "height=600px,"
                    strScript = strScript & "scrollbars=yes, menubar=no, toolbar=no, statusbar=no, resizable=no, location=no, "
                    strScript = strScript & "left=100px,"
                    strScript = strScript & "top=100px');"


                    btnView.Attributes.Add("OnClick", strScript)

                    If Request.QueryString("Type") IsNot Nothing Then
                        If Request.QueryString("Type") = "C" Then
                            btnView.Text = Resources.Caption.View
                        End If
                    End If
                End If
            Else


                'For Item
                Dim lblDesc As Label = CType(e.Row.Cells(0).FindControl("lblDesc"), Label)
                Dim txtUserType As HiddenField = CType(e.Row.Cells(0).FindControl("txtUserType"), HiddenField)

                If txtUserType.Value = GeneralManager.GetRequestBankToken Then
                    lblDesc.Text = lblDesc.Text & " (Bank Token)"
                End If
                Dim btnView As Button = CType(e.Row.Cells(0).FindControl("btnView"), Button)
                If CInt(txtReviewCommentCount.Value) > 0 Then
                    imgExclamation.Visible = "true"
                Else
                    imgExclamation.Visible = "false"
                End If
                btnView.Text = Resources.Caption.ApproveReject
                If Request.QueryString("Type") IsNot Nothing Then
                    If Request.QueryString("Type") = "C" Then
                        btnView.Text = Resources.Caption.View
                    End If
                End If
                Dim strScript As String = ""


                strScript = ""
                strScript = strScript & "window.open("
                strScript = strScript & "'popup_pages/ApprovalForm.aspx?"
                strScript = strScript & "reqid=" & txtRequestSysNo.Value & "&"
                strScript = strScript & "cat=" & lblRequestCategory.Text & "&"
                strScript = strScript & "eid=" & txtUserID.Value & "&"
                strScript = strScript & "stat=" & txtRequestStatus.Value & "&"
                strScript = strScript & "sb=" & lstSearchStatus.SelectedValue & "',"
                strScript = strScript & "'Details',"
                strScript = strScript & "'width=800px,"
                strScript = strScript & "height=600px,"
                strScript = strScript & "scrollbars=yes, menubar=no, toolbar=no, statusbar=no, resizable=no, location=no,"
                strScript = strScript & "left=100px,"
                strScript = strScript & "top=100px');"

                btnView.Attributes.Add("OnClick", strScript)

            End If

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
            Case "System_Description"
                gvwApproval.Columns(0).HeaderText = gvwApproval.Columns(0).HeaderText + strDirection
            Case "System_Owner"
                gvwApproval.Columns(1).HeaderText = gvwApproval.Columns(1).HeaderText + strDirection
            Case "User_Name"
                gvwApproval.Columns(2).HeaderText = gvwApproval.Columns(2).HeaderText + strDirection
            Case "Request_Type_Desc"
                gvwApproval.Columns(3).HeaderText = gvwApproval.Columns(3).HeaderText + strDirection
            Case Else
                gvwApproval.Columns(0).HeaderText = gvwApproval.Columns(0).HeaderText + strDirection
        End Select
    End Sub

    Protected Sub dtsApprovals_Selected(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsApprovals.Selected
        chkDefaultValue_CheckedChanged()
        If (e.OutputParameters("rObjMessage").MsgCode <> "") Then '--- Check For Error
            Response.Redirect("MessagePage.aspx?msgcode=" & e.OutputParameters("rObjMessage").MsgCode)
        End If
    End Sub

    Protected Sub RefreshGridServer()
        gvwApproval.DataBind()
        udpApproval.Update()
        btnRejectAll.Enabled = False
        btnRejectAll.CssClass = "cssButtonLongDisabled"
        btnApproveAll.Enabled = False
        btnApproveAll.CssClass = "cssButtonLongDisabled"
    End Sub

    Protected Sub chkDefaultValue_CheckedChanged()
        Dim blnFound As Boolean = False
        Dim i As Integer = 0
        Dim intCnt As Integer = 0
        For i = 0 To gvwApproval.Rows.Count - 1
            Dim chkDefaultValue As CheckBox = CType(gvwApproval.Rows(i).Cells(3).FindControl("chkDefaultValue"), CheckBox)
            If chkDefaultValue.Checked = True Then
                blnFound = True
                intCnt = intCnt + 1
            End If
        Next
        btnRejectAll.Enabled = blnFound
        btnRejectAll.CssClass = IIf(blnFound, "cssButtonLong", "cssButtonLongDisabled")
        btnApproveAll.Enabled = blnFound
        btnApproveAll.CssClass = IIf(blnFound, "cssButtonLong", "cssButtonLongDisabled")

    End Sub

    Private Sub SetEnableDisableButton()

    End Sub

    Protected Sub lstSearchStatus_DataBound(sender As Object, e As EventArgs)
        Dim lst As DropDownList = DirectCast(sender, DropDownList)
        If Request.QueryString("Type") IsNot Nothing Then
            If Request.QueryString("Type") = "C" Then lst.Items.RemoveAt(0)
        Else
            lst.Items.RemoveAt(3)
            lst.Items.RemoveAt(2)
            lst.Items.RemoveAt(1)
        End If
    End Sub

    Protected Sub lstSearchRequestCategory_DataBound(sender As Object, e As EventArgs)
        Dim lst As DropDownList = DirectCast(sender, DropDownList)
        GeneralManager.AddBlankDropDownAll(lst, "")
    End Sub

#End Region

#Region "Restricted Objects"

    Private Sub CheckRestriction_BrowseMode_Screen()

        Call UserManager.GetIsRestrictedAccess("UAPP012", False)

    End Sub

#End Region

End Class

