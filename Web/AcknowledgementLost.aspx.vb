Imports System.Collections.Generic

Partial Class AcknowledgementLost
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
                lblSearchEmpName.Text = Resources.Caption.EmployeeName
                lblSearchEmpID.Text = Resources.Caption.EmployeeID
                lblSearchItemStatus.Text = Resources.Caption.ItemStatus
                lblSearchItemDesc.Text = Resources.Caption.Item
                lblSearchStatus.Text = Resources.Caption.ReportStatus
                lblSearchPanel.Text = Resources.Caption.SearchPanel
                cpe.CollapsedText = Resources.Caption.SearchPanel & " [+]"
                cpe.ExpandedText = Resources.Caption.SearchPanel & " [-]"

                btnSearch.Text = Resources.Caption.ButtonSearch
                btnConfirmAcknowledgementApprove.Text = Resources.Caption.ButtonOK
                btnConfirmAcknowledgementReject.Text = Resources.Caption.ButtonOK
                btnConfirmAcknowledgementCancel.Text = Resources.Caption.ButtonCancel

                If Request.QueryString("uid") = "" Then
                    lblPageTitle.Text = Resources.Caption.ScreenRequestLostAcknowledgement
                    Page.Title = Resources.Caption.ScreenRequestLostAcknowledgement
                Else
                    lblPageTitle.Text = Resources.Caption.ScreenRequestLostView
                    Page.Title = Resources.Caption.ScreenRequestLostView
                End If
                gvwAcknowledgement.Columns(1).HeaderText = Resources.Caption.EmployeeID
                gvwAcknowledgement.Columns(2).HeaderText = Resources.Caption.EmployeeName
                gvwAcknowledgement.Columns(3).HeaderText = Resources.Caption.Item
                gvwAcknowledgement.Columns(4).HeaderText = Resources.Caption.Details
                gvwAcknowledgement.Columns(5).HeaderText = Resources.Caption.ItemStatus
                gvwAcknowledgement.Columns(6).HeaderText = Resources.Caption.ReplacementRequired
                gvwAcknowledgement.Columns(7).HeaderText = Resources.Caption.StatusDate
                gvwAcknowledgement.Columns(8).HeaderText = Resources.Caption.Remarks
                gvwAcknowledgement.Columns(9).HeaderText = Resources.Caption.Action
                gvwAcknowledgement.EmptyDataText = Resources.Message.GridNoRecord

                lblConfirmAcknowledgement.Text = Resources.Caption.Confirmation
                litConfirmAcknowledgement.Text = Resources.Message.ContinueConfirmationMessage
                btnConfirmAcknowledgementApprove.Text = Resources.Caption.ButtonOK
                btnConfirmAcknowledgementReject.Text = Resources.Caption.ButtonOK
                btnConfirmAcknowledgementCancel.Text = Resources.Caption.ButtonCancel
                btnCompleteAcknowledgementOK.Text = Resources.Caption.ButtonOK

                lblAutoCreateRequestTitle.Text = Resources.Caption.Confirmation
                litAutoCreateRequest.Text = Resources.Message.ConfirmationReissueItemMessage
                btnAutoCreateRequestOK.Text = Resources.Caption.ButtonYes
                btnAutoCreateRequestCancel.Text = Resources.Caption.ButtonNo

                SetEnableDisableButton()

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

        If Not IsPostBack Then

            If Request.QueryString("uid") <> "" Then
                'If Request.QueryString("uid") <> GeneralManager.GetCurrentUserID Then
                '  GeneralManager.RedirectToErrorPage()
                'Else
                txtReportingTo.Value = GeneralManager.GetCurrentUserID
                txtHOD.Value = GeneralManager.GetCurrentUserID
                txtRequestBy.Value = GeneralManager.GetCurrentUserID
                txtCheckItemProvider.Value = ""
                gvwAcknowledgement.Columns(9).Visible = False

            Else
                txtReportingTo.Value = ""
                txtHOD.Value = ""
                txtRequestBy.Value = ""
                txtCheckItemProvider.Value = "1"
                gvwAcknowledgement.Columns(9).Visible = True
            End If

            If btnConfirmAcknowledgementApprove IsNot Nothing Then btnConfirmAcknowledgementApprove.Attributes.Add("onclick", " this.disabled = true; this.className='cssButtonDisabled'; " + ClientScript.GetPostBackEventReference(btnConfirmAcknowledgementApprove, Nothing) + "; document.getElementById('" & btnConfirmAcknowledgementApprove.ClientID & "').disabled = true; document.getElementById('" & btnConfirmAcknowledgementCancel.ClientID & "').className='cssButtonDisabled';")
            If btnConfirmAcknowledgementReject IsNot Nothing Then btnConfirmAcknowledgementReject.Attributes.Add("onclick", " this.disabled = true; this.className='cssButtonDisabled'; " + ClientScript.GetPostBackEventReference(btnConfirmAcknowledgementReject, Nothing) + "; document.getElementById('" & btnConfirmAcknowledgementReject.ClientID & "').disabled = true; ; document.getElementById('" & btnConfirmAcknowledgementCancel.ClientID & "').className='cssButtonDisabled';")

            If btnAutoCreateRequestOK IsNot Nothing Then btnAutoCreateRequestOK.Attributes.Add("onclick", " this.disabled = true; this.className='cssButtonDisabled'; " + ClientScript.GetPostBackEventReference(btnAutoCreateRequestOK, Nothing) + "; document.getElementById('" & btnAutoCreateRequestOK.ClientID & "').disabled = true; document.getElementById('" & btnAutoCreateRequestCancel.ClientID & "').className='cssButtonDisabled';")
            If btnAutoCreateRequestCancel IsNot Nothing Then btnAutoCreateRequestCancel.Attributes.Add("onclick", " this.disabled = true; this.className='cssButtonDisabled'; " + ClientScript.GetPostBackEventReference(btnAutoCreateRequestCancel, Nothing) + "; document.getElementById('" & btnAutoCreateRequestOK.ClientID & "').disabled = true; ; document.getElementById('" & btnAutoCreateRequestCancel.ClientID & "').className='cssButtonDisabled';")


        End If


    End Sub

#End Region

#Region "Button Action"

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs)

        gvwAcknowledgement.DataBind()
        udpAcknowledgement.Update()

        SetEnableDisableButton()
    End Sub

    Protected Sub btnApprove_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        isMobileDamaged = False
        txtitemLocation.Text = ""

        Dim gvRow As GridViewRow = CType(CType(sender, Control).Parent.Parent, GridViewRow)
        Dim index As Integer = gvRow.RowIndex
        Dim lblItem As Label = CType(gvwAcknowledgement.Rows(index).Cells(0).FindControl("lblItem"), Label)
        Dim lblItemStatusDesc As Label = CType(gvwAcknowledgement.Rows(index).Cells(0).FindControl("lblItemStatusDesc"), Label)

        txtConfirmSelectedIndex.Value = index
        litConfirmAcknowledgement.Text = Resources.Message.MessageReportLostApprove
        litConfirmAcknowledgement.Text = litConfirmAcknowledgement.Text.Replace("<ItemDesc>", lblItem.Text)
        litConfirmAcknowledgement.Text = litConfirmAcknowledgement.Text.Replace("<ItemStatus>", lblItemStatusDesc.Text)
        btnConfirmAcknowledgementApprove.Visible = True
        btnConfirmAcknowledgementReject.Visible = False

        If (lblItem.Text = "Mobile Phone/Tablet" And lblItemStatusDesc.Text = "Damaged") Then
            isMobileDamaged = True
        End If

        mpeConfirmAcknowledgement.Show()
    End Sub

    Protected Sub btnReject_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        isMobileDamaged = False
        txtitemLocation.Text = ""

        Dim gvRow As GridViewRow = CType(CType(sender, Control).Parent.Parent, GridViewRow)
        Dim index As Integer = gvRow.RowIndex
        Dim lblItem As Label = CType(gvwAcknowledgement.Rows(index).Cells(0).FindControl("lblItem"), Label)
        Dim lblItemStatusDesc As Label = CType(gvwAcknowledgement.Rows(index).Cells(0).FindControl("lblItemStatusDesc"), Label)

        txtConfirmSelectedIndex.Value = index
        litConfirmAcknowledgement.Text = Resources.Message.MessageReportLostReject
        litConfirmAcknowledgement.Text = litConfirmAcknowledgement.Text.Replace("<ItemDesc>", lblItem.Text)
        litConfirmAcknowledgement.Text = litConfirmAcknowledgement.Text.Replace("<ItemStatus>", lblItemStatusDesc.Text)
        btnConfirmAcknowledgementApprove.Visible = False
        btnConfirmAcknowledgementReject.Visible = True

        mpeConfirmAcknowledgement.Show()
    End Sub
    Protected Sub btnConfirmAcknowledgementApprove_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        txtConfirmStatus.Value = GeneralManager.GetRequestLostStatusAcknowledge

        If (txtitemLocation.Visible = True And txtitemLocation.Text.Trim() = "") Then
            ShowPopupMessage("Please provide item location", "W")
            Return
        End If

        AcknowledgeItem(txtConfirmSelectedIndex.Value)
    End Sub
    Protected Sub btnConfirmAcknowledgementReject_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        txtConfirmStatus.Value = GeneralManager.GetRequestLostStatusCancel
        AcknowledgeItem(txtConfirmSelectedIndex.Value)
    End Sub

    Protected Sub btnAutoCreateRequestOK_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim objMessage As MessageObject = New MessageObject
        If ViewState("objDetail") IsNot Nothing Then
            AutoCreateRequest(ViewState("objDetail"), objMessage)
        End If
        If (objMessage.MsgCode <> "") Then Response.Redirect("MessagePage.aspx?msgcode=" & objMessage.MsgCode)
    End Sub

#End Region

#Region "Sub / Function"

    Protected Sub lst_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim lst As DropDownList = CType(sender, DropDownList)
        GeneralManager.AddBlankDropDownAll(lst, "")
    End Sub

    Private Sub ShowPopupMessage(ByVal rStrMessage As String, ByVal rStrMsgType As String)
        Dim mstCommonPage As CommonMasterPage = Me.Master
        mstCommonPage.ShowPopup(rStrMessage, rStrMsgType)
    End Sub

    Protected Sub gvwAcknowledgement_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvwAcknowledgement.RowDataBound
        If e.Row.RowType = DataControlRowType.DataRow Then
            Dim btnApprove As ImageButton = CType(e.Row.FindControl("btnApprove"), ImageButton)
            Dim btnReject As ImageButton = CType(e.Row.FindControl("btnReject"), ImageButton)
            Dim txtStatus As HiddenField = CType(e.Row.FindControl("txtStatus"), HiddenField)
            Dim lblItemDetail As Label = CType(e.Row.FindControl("lblItemDetail"), Label)

            If txtStatus.Value = GeneralManager.GetRequestLostStatusPending And Request.QueryString("uid") = "" Then
                btnApprove.Visible = True
                btnReject.Visible = True
            Else
                btnApprove.Visible = False
                btnReject.Visible = False
            End If

            If lblItemDetail IsNot Nothing Then
                lblItemDetail.Text = GeneralManager.GetLocalizedItemInfo(lblItemDetail.Text, GeneralManager.GetUserCulture)
                lblItemDetail.Text = HttpUtility.HtmlDecode(lblItemDetail.Text) 'get <br> functionality
            End If
        End If

    End Sub

    Protected Sub gvwAcknowledgement_Sort(ByVal sender As Object, ByVal e As GridViewSortEventArgs) Handles gvwAcknowledgement.Sorting

        Dim strDirection As String

        Select Case e.SortDirection
            Case "1" 'desc
                strDirection = " ▼"
            Case Else 'asc
                strDirection = " ▲"
        End Select

        For i = 0 To gvwAcknowledgement.Columns.Count - 1
            gvwAcknowledgement.Columns(i).HeaderText =
              gvwAcknowledgement.Columns(i).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
        Next

        Select Case e.SortExpression
            Case "Emp_Name"
                gvwAcknowledgement.Columns(2).HeaderText = gvwAcknowledgement.Columns(2).HeaderText + strDirection
            Case "Item_Desc"
                gvwAcknowledgement.Columns(3).HeaderText = gvwAcknowledgement.Columns(3).HeaderText + strDirection
            Case "Item_Detail"
                gvwAcknowledgement.Columns(4).HeaderText = gvwAcknowledgement.Columns(4).HeaderText + strDirection
            Case "ItemStatus_Desc"
                gvwAcknowledgement.Columns(5).HeaderText = gvwAcknowledgement.Columns(5).HeaderText + strDirection
            Case "ItemStatus_Date"
                gvwAcknowledgement.Columns(6).HeaderText = gvwAcknowledgement.Columns(6).HeaderText + strDirection
            Case "ItemStatus_Remarks"
                gvwAcknowledgement.Columns(7).HeaderText = gvwAcknowledgement.Columns(7).HeaderText + strDirection
            Case Else
                gvwAcknowledgement.Columns(1).HeaderText = gvwAcknowledgement.Columns(1).HeaderText + strDirection
        End Select

    End Sub

    Protected Sub RefreshGridServer()
        gvwAcknowledgement.DataBind()

    End Sub

    Private Sub SetEnableDisableButton()

    End Sub

    Protected Sub AcknowledgeItem(ByVal rIntIdx As Integer)

        Dim txtLostSysNo As HiddenField = CType(gvwAcknowledgement.Rows(rIntIdx).Cells(0).FindControl("txtLostSysNo"), HiddenField)
        Dim txtCreatedBy As HiddenField = CType(gvwAcknowledgement.Rows(rIntIdx).Cells(0).FindControl("txtCreatedBy"), HiddenField)
        Dim lblEmployeeID As Label = CType(gvwAcknowledgement.Rows(rIntIdx).Cells(0).FindControl("lblEmployeeID"), Label)
        Dim lblEmployeeName As Label = CType(gvwAcknowledgement.Rows(rIntIdx).Cells(0).FindControl("lblEmployeeName"), Label)
        Dim txtItemCode As HiddenField = CType(gvwAcknowledgement.Rows(rIntIdx).Cells(0).FindControl("txtItemCode"), HiddenField)
        Dim txtHandoverSysNo As HiddenField = CType(gvwAcknowledgement.Rows(rIntIdx).Cells(0).FindControl("txtHandoverSysNo"), HiddenField)
        Dim txtItemSysNo As HiddenField = CType(gvwAcknowledgement.Rows(rIntIdx).Cells(0).FindControl("txtItemSysNo"), HiddenField)
        Dim txtRequestSysNo As HiddenField = CType(gvwAcknowledgement.Rows(rIntIdx).Cells(0).FindControl("txtRequestSysNo"), HiddenField)
        Dim txtSequence As HiddenField = CType(gvwAcknowledgement.Rows(rIntIdx).Cells(0).FindControl("txtSequence"), HiddenField)
        Dim lblItem As Label = CType(gvwAcknowledgement.Rows(rIntIdx).Cells(0).FindControl("lblItem"), Label)
        Dim lblItemDetail As Label = CType(gvwAcknowledgement.Rows(rIntIdx).Cells(0).FindControl("lblItemDetail"), Label)
        Dim lblItemStatusDesc As Label = CType(gvwAcknowledgement.Rows(rIntIdx).Cells(0).FindControl("lblItemStatusDesc"), Label)
        Dim txtItemStatusCode As HiddenField = CType(gvwAcknowledgement.Rows(rIntIdx).Cells(0).FindControl("txtItemStatusCode"), HiddenField)
        Dim lblStatusDate As Label = CType(gvwAcknowledgement.Rows(rIntIdx).Cells(0).FindControl("lblStatusDate"), Label)
        Dim lblRemarks As Label = CType(gvwAcknowledgement.Rows(rIntIdx).Cells(0).FindControl("lblRemarks"), Label)

        Dim objMessage As MessageObject = Nothing
        Dim objDetail As RequestLost
        Dim objEmployee As Employee = New Employee()

        objDetail = New RequestLost()
        objDetail.Action = "UPDATE"
        objDetail.Company_Code = GeneralManager.GetCurrentCompanyCode
        objDetail.Lost_SysNo = txtLostSysNo.Value
        objDetail.Item_Desc = lblItem.Text
        objDetail.Item_SysNo = txtItemSysNo.Value
        objDetail.Item_Detail = lblItemDetail.Text
        objDetail.Status = txtConfirmStatus.Value
        objDetail.Item_Code = txtItemCode.Value
        objDetail.ItemStatus_Code = txtItemStatusCode.Value
        objDetail.ItemStatus_Desc = lblItemStatusDesc.Text
        objDetail.ItemStatus_Date = lblStatusDate.Text
        objDetail.Created_By = txtCreatedBy.Value
        objDetail.ItemStatus_Remarks = lblRemarks.Text
        objDetail.Sequence = txtSequence.Value
        objDetail.Emp_ID = lblEmployeeID.Text
        objDetail.Handover_SysNo = txtHandoverSysNo.Value
        objDetail.Request_SysNo = txtRequestSysNo.Value
        objEmployee = EmployeeManager.GetEmployee(objDetail.Emp_ID, objMessage)
        objDetail.Emp_Name = objEmployee.Employee_Name

        If (txtitemLocation.Visible = True And txtitemLocation.Text.Trim() = "") Then
            ShowPopupMessage("Please provide item location", "W")
            Return
        End If

        objMessage = RequestLostManager.InsertUpdateRequestLost(objDetail)

        If objDetail.Status = GeneralManager.GetRequestLostStatusAcknowledge Then
            UpdateHandoverItem(objDetail, txtitemLocation.Text, objMessage)
        End If

        If (objMessage.MsgCode = "") Then '--- Check For Error     
            objMessage = RequestLostManager.SendEmailAcknowledgeRequestLost(objDetail)
            If objDetail.Status = GeneralManager.GetRequestLostStatusAcknowledge Then
                ViewState("objDetail") = objDetail
                mpeAutoCreateRequest.Show()
            End If
            RefreshGridServer()
        Else
            Response.Redirect("MessagePage.aspx?msgcode=" & objMessage.MsgCode)
        End If
    End Sub

    Public Sub UpdateHandoverItem(ByVal rObjRequestLost As RequestLost, ByVal strLocation As String, ByVal rObjMessage As MessageObject)
        Dim objHandoverItem As HandoverItem = New HandoverItem()
        objHandoverItem = HandoverItemManager.GetHandoverItem(rObjRequestLost.Handover_SysNo, rObjMessage)
        objHandoverItem.HandoverItem_Detail = HandoverItemManager.GetHandoverItemDetails(rObjRequestLost.Handover_SysNo, "", rObjMessage, "")
        objHandoverItem.Action = "UPDATE"
        objHandoverItem.Status = GeneralManager.GetHandoverItemStatusClosed

        Dim objItem As HandoverItem = objHandoverItem.HandoverItem_Detail.Where(Function(k) k.Sequence = rObjRequestLost.Sequence).SingleOrDefault
        If objItem IsNot Nothing Then
            objItem.ItemDetail_Status = rObjRequestLost.ItemStatus_Code
            objItem.Status_Date = rObjRequestLost.ItemStatus_Date
            objItem.Status_Remark = rObjRequestLost.ItemStatus_Remarks
            objItem.Send_Email = True
            objItem.Item_Location = strLocation
            If objItem.ItemDetail_Status = GeneralManager.GetHandoverItemDetailStatusPendingCollection Or
               objItem.ItemDetail_Status = GeneralManager.GetHandoverItemDetailStatusProcessing Or
               objItem.ItemDetail_Status = GeneralManager.GetHandoverItemDetailStatusIssued Then
                objHandoverItem.Status = GeneralManager.GetHandoverItemStatusActive
            End If
        End If
        rObjMessage = HandoverItemManager.InsertUpdateHandoverItem(objHandoverItem)
    End Sub


    Public Sub AutoCreateRequest(ByVal rObjRequestLost As RequestLost, ByVal rObjMessage As MessageObject)

        'auto create request item
        Dim objOldRequestItem As RequestItem = New RequestItem()
        Dim objRequestItem As RequestItem = New RequestItem()
        Dim objRequestItemBK As RequestItem = New RequestItem()

        Dim strRequestSysNo As String = ""
        Dim strRequestRefNo As String = ""

        Dim objItemBankToken As ItemBankToken = New ItemBankToken()
        Dim lstBankTokenDetail As List(Of ItemBankTokenDetail) = New List(Of ItemBankTokenDetail)

        objRequestItem.Employee_ID = rObjRequestLost.Emp_ID
        objRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingHandover
        objRequestItem.Item_Code = rObjRequestLost.Item_Code

        objOldRequestItem = RequestItemManager.GetRequestItem(rObjRequestLost.Request_SysNo, rObjMessage)
        If objOldRequestItem IsNot Nothing Then
            strRequestRefNo = objOldRequestItem.Request_RefNo
            objRequestItem.Request_Type = objOldRequestItem.Request_Type
            objRequestItem.Request_Category = objOldRequestItem.Request_Category
        End If

        objRequestItem.Remark = Resources.Message.AutoCreateRequestRemarkLostDamage & strRequestRefNo

        strRequestRefNo = ""
        rObjMessage = RequestItemManager.CreateRequestItem(objRequestItem)
        strRequestSysNo = rObjMessage.ReturnKey
        objRequestItem = RequestItemManager.GetRequestItem(strRequestSysNo, rObjMessage)
        If objRequestItem IsNot Nothing Then strRequestRefNo = objRequestItem.Request_RefNo


        If rObjRequestLost.Item_Code = GeneralManager.GetItemBankTokenPhysical Then
            lstBankTokenDetail = ItemBankTokenManager.GetItemBankTokenDetailList(rObjRequestLost.Item_SysNo, "", rObjMessage, "")
            If lstBankTokenDetail.Count > 0 Then
                For Each objBankTokenDetail In lstBankTokenDetail
                    objRequestItemBK = New RequestItem(objBankTokenDetail)
                    If objBankTokenDetail.AccessRight_Code = "" Then Continue For
                    objRequestItemBK.Request_SysNo = strRequestSysNo

                    Dim BankTokenRequestType = ItemBankTokenManager.GetRequestItemBankTokenType(rObjRequestLost.Request_SysNo, rObjMessage)
                    objRequestItemBK.BankToken_Request_Type = BankTokenRequestType

                    objItemBankToken = ItemBankTokenManager.GetItemBankToken(rObjRequestLost.Item_SysNo, rObjMessage)
                    If objItemBankToken IsNot Nothing Then
                        objRequestItemBK.BankToken_CompanyGroup_Code = objItemBankToken.EntityGroup_Code
                        objRequestItemBK.BankToken_Request_Type = objItemBankToken.Banktoken_type
                    End If
                    objRequestItemBK.Action = "INSERT"
                    objRequestItemBK.BankToken_Status_Code = GeneralManager.GetRequestItemDetailStatusActive
                    objRequestItemBK.BankToken_Action_Code = GeneralManager.GetRequestItemBankTokenStatusAdd
                    RequestItemManager.InsertUpdateRequestItemBankToken(objRequestItemBK)
                Next
                ReportManager.SaveItemApprovalForm(strRequestSysNo)
            End If
        End If

        If strRequestRefNo <> "" Then
            txtCompleteAcknowledgementRequestSysNo.Value = strRequestSysNo
            litCompleteAcknowledgement.Text = Resources.Message.AutoCreateRequestItem & " " & strRequestRefNo
            mpeCompleteAcknowledgement.Show()
        End If
    End Sub

#End Region

#Region "Restricted Objects"

    Private Sub CheckRestriction_BrowseMode_Screen()

        Call UserManager.GetIsRestrictedAccess("ALDB001", False)

    End Sub

#End Region

    Public Property isMobileDamaged() As Boolean
        Get
            Return CBool(ViewState("_isMobileDamaged"))
        End Get
        Set(ByVal rBlnValue As Boolean)
            ViewState("_isMobileDamaged") = rBlnValue
        End Set
    End Property
End Class
