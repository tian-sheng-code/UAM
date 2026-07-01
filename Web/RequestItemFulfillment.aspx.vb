Imports System.Collections.Generic
Imports System.Data

Partial Class RequestItemFulFillment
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
                lblSearchEmpID.Text = Resources.Caption.EmployeeID
                lblSearchEmpName.Text = Resources.Caption.EmployeeName
                lblSearchItemDesc.Text = Resources.Caption.Item
                lblConfirmFulfillment.Text = Resources.Caption.Information
                lblFulfillmentDoneTitle.Text = Resources.Caption.Information
                litConfirmFulfillment.Text = Resources.Message.ConfirmFulfillment
                litFulfillmentDone.Text = Resources.Message.FulfillmentDone

                lblSearchPanel.Text = Resources.Caption.SearchPanel
                cpe.CollapsedText = Resources.Caption.SearchPanel & " [+]"
                cpe.ExpandedText = Resources.Caption.SearchPanel & " [-]"
                btnSearch.Text = Resources.Caption.ButtonSearch
                btnConfirmFulfillmentOK.Text = Resources.Caption.ButtonOK
                btnConfirmFulfillmentCancel.Text = Resources.Caption.ButtonCancel
                btnFulfillmentDoneOK.Text = Resources.Caption.ButtonOK
                btnFulfillmentDoneCancel.Text = Resources.Caption.ButtonCancel

                lblPageTitle.Text = Resources.Caption.ScreenRequestFulfillmentBrowse
                Page.Title = Resources.Caption.ScreenRequestFulfillmentBrowse

                gvwFulfillment.Columns(0).HeaderText = Resources.Caption.RequestRefNo & " ▲"
                gvwFulfillment.Columns(1).HeaderText = Resources.Caption.EmployeeID
                gvwFulfillment.Columns(2).HeaderText = Resources.Caption.EmployeeName
                gvwFulfillment.Columns(3).HeaderText = Resources.Caption.Item
                gvwFulfillment.Columns(4).HeaderText = Resources.Caption.RequestAction
                gvwFulfillment.Columns(5).HeaderText = Resources.Caption.Details
                gvwFulfillment.Columns(6).HeaderText = Resources.Caption.View
                gvwFulfillment.Columns(7).HeaderText = Resources.Caption.Remarks
                gvwFulfillment.Columns(8).HeaderText = ""

                gvwFulfillment.EmptyDataText = Resources.Message.GridNoRecord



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
            txtRequestDetailStatus.Value = GeneralManager.GetRequestItemDetailStatusActive
            txtRequestStatus.Value = GeneralManager.GetRequestStatusPendingHandover
        End If

        If btnConfirmFulfillmentOK IsNot Nothing Then btnConfirmFulfillmentOK.Attributes.Add("onclick", " this.disabled = true; this.className='cssButtonDisabled'; " + ClientScript.GetPostBackEventReference(btnConfirmFulfillmentOK, Nothing) + "; document.getElementById('" & btnConfirmFulfillmentCancel.ClientID & "').disabled = true; document.getElementById('" & btnConfirmFulfillmentCancel.ClientID & "').className='cssButtonDisabled';")

    End Sub

#End Region

#Region "Button Action"

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        RefreshGridServer()
    End Sub

    Protected Sub btnDone_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim gvRow As GridViewRow = CType(CType(sender, Control).Parent.Parent, GridViewRow)
        Dim index As Integer = gvRow.RowIndex

        Dim lblRequestNo As Label = CType(gvwFulfillment.Rows(index).Cells(0).FindControl("lblRequestNo"), Label)
        Dim lblItem As Label = CType(gvwFulfillment.Rows(index).Cells(0).FindControl("lblItem"), Label)
        Dim txtItemSysNo As HiddenField = CType(gvwFulfillment.Rows(index).Cells(0).FindControl("txtItemSysNo"), HiddenField)
        Dim txtEntityGroupCode As HiddenField = CType(gvwFulfillment.Rows(index).Cells(0).FindControl("txtEntityGroupCode"), HiddenField)

        Dim txtItemCode As HiddenField = CType(gvwFulfillment.Rows(index).Cells(0).FindControl("txtItemCode"), HiddenField)
        Dim txtRequestSysNo As HiddenField = CType(gvwFulfillment.Rows(index).Cells(0).FindControl("txtRequestSysNo"), HiddenField)

        txtSelectedIndex.Value = index
        litConfirmFulfillment.Text = Resources.Message.ConfirmFulfillment
        litConfirmFulfillment.Text = litConfirmFulfillment.Text.Replace("<ItemDesc>", lblItem.Text)
        litConfirmFulfillment.Text = litConfirmFulfillment.Text.Replace("<RequestRefNo>", lblRequestNo.Text)

        txtItemCodePrint.Value = txtItemCode.Value
        txtRequestSysNoPrint.Value = txtRequestSysNo.Value
        txtItemSysNoPrint.Value = txtItemSysNo.Value
        mpeConfirmFulfillment.Show()
    End Sub

    Protected Sub btnConfirmFulfillmentOK_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        FulfilledItem(txtSelectedIndex.Value, True)
    End Sub

    Protected Sub btnFulfillmentDoneOK_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim strScript As String = "<script language='javascript'>" & vbCrLf & "window.open('CrystalReportView.aspx?id=REQUESTFULFILLMENT_FORM" & "&ParaRequestSysNo=" & txtRequestSysNoPrint.Value.Trim & "&ParaItemCode=" & txtItemCodePrint.Value.Trim & "&ParaItemSysNo=" & txtItemSysNoPrint.Value.Trim & "','Report','width=790, height=485, scrollbars=yes, menubar=no, toolbar=no, statusbar=no, resizable=yes');" & vbCrLf & "</script>" & vbCrLf
        ClientScript.RegisterStartupScript(Me.GetType, "Report", strScript)

    End Sub

#End Region

#Region "Sub / Function"

    Private Sub ShowPopupMessage(ByVal rStrMessage As String, ByVal rStrMsgType As String)
        Dim mstCommonPage As CommonMasterPage = Me.Master
        mstCommonPage.ShowPopup(rStrMessage, rStrMsgType)
    End Sub

    Protected Sub gvwFulfillment_Load(sender As Object, e As EventArgs) Handles gvwFulfillment.Load
        For intRow As Integer = 0 To gvwFulfillment.Rows.Count - 1
            Dim gppItem As TextBoxPopup = CType(gvwFulfillment.Rows(intRow).FindControl("gppItem"), TextBoxPopup)
            Dim txtRequestSysNo As HiddenField = CType(gvwFulfillment.Rows(intRow).FindControl("txtRequestSysNo"), HiddenField)
            Dim txtEmpID As HiddenField = CType(gvwFulfillment.Rows(intRow).FindControl("txtEmpID"), HiddenField)
            Dim txtItemCode As HiddenField = CType(gvwFulfillment.Rows(intRow).FindControl("txtItemCode"), HiddenField)
            Dim txtEntityGroupCode As HiddenField = CType(gvwFulfillment.Rows(intRow).FindControl("txtEntityGroupCode"), HiddenField)
            Dim strEntityGroupDesc As String = ""
            Dim txtItemSysNo As HiddenField = CType(gvwFulfillment.Rows(intRow).FindControl("txtItemSysNo"), HiddenField)
            Dim lblItemInfo As Label = CType(gvwFulfillment.Rows(intRow).FindControl("lblItemInfo"), Label)
            Dim lstGroup As List(Of String) = New List(Of String)
            Dim btnView As LinkButton = CType(gvwFulfillment.Rows(intRow).FindControl("btnView"), LinkButton)
            Dim btnDone As ImageButton = CType(gvwFulfillment.Rows(intRow).FindControl("btnDone"), ImageButton)
            Dim strScript As String = ""
            Dim lstBankToken As List(Of ItemBankToken) = New List(Of ItemBankToken)
            Dim objMessage As MessageObject = New MessageObject

            If txtItemCode.Value = GeneralManager.GetItemBankTokenPhysical Then
                If txtEntityGroupCode.Value = "" Then
                    gvwFulfillment.Rows(intRow).Visible = False
                    gvwFulfillment.AllowPaging = "False"
                End If
                If txtItemSysNo IsNot Nothing Then gppItem.TargetControlID = txtItemSysNo.ClientID
                gppItem.Popup_URL = "popup_pages/BankTokenList.aspx"
                gppItem.Parameter_Value1 = txtRequestSysNo.Value
                gppItem.Parameter_Value2 = txtEntityGroupCode.Value
                gppItem.Parameter_Value3 = txtEmpID.Value
                gppItem.AddOnClickScript()

                If txtItemSysNo.Value = "" Then
                    btnDone.Visible = False
                Else
                    btnDone.Visible = True
                End If
            Else
                gppItem.Visible = "False"
            End If

            strScript = ""
            strScript = strScript & "window.open("
            strScript = strScript & "'popup_pages/ViewRequestForm.aspx?"
            strScript = strScript & "reqid=" & txtRequestSysNo.Value & "&"
            strScript = strScript & "cat=" & "Item" & "&"
            strScript = strScript & "eid=" & txtEmpID.Value & "&"
            strScript = strScript & "sb=" & 1 & "',"
            strScript = strScript & "'Details',"
            strScript = strScript & "'width=800px,"
            strScript = strScript & "height=600px',"
            strScript = strScript & "'scrollbars=no, menubar=no, toolbar=no, statusbar=no, resizable=yes, location=no'); "
            btnView.Attributes.Add("OnClick", strScript)
            btnView.Visible = True

        Next
    End Sub

    Protected Sub gvwFulfillment_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvwFulfillment.RowDataBound
        If e.Row.RowType = DataControlRowType.DataRow Then
            Dim gppItem As TextBoxPopup = CType(e.Row.Cells(0).FindControl("gppItem"), TextBoxPopup)
            Dim txtRequestSysNo As HiddenField = CType(e.Row.Cells(0).FindControl("txtRequestSysNo"), HiddenField)
            Dim txtEmpID As HiddenField = CType(e.Row.Cells(0).FindControl("txtEmpID"), HiddenField)
            Dim txtItemCode As HiddenField = CType(e.Row.Cells(0).FindControl("txtItemCode"), HiddenField)
            Dim txtEntityGroupCode As HiddenField = CType(e.Row.Cells(0).FindControl("txtEntityGroupCode"), HiddenField)
            Dim strEntityGroupDesc As String = ""
            Dim txtItemSysNo As HiddenField = CType(e.Row.Cells(0).FindControl("txtItemSysNo"), HiddenField)
            Dim lblItemInfo As Label = CType(e.Row.Cells(0).FindControl("lblItemInfo"), Label)
            Dim lstGroup As List(Of String) = New List(Of String)
            Dim btnView As LinkButton = CType(e.Row.Cells(0).FindControl("btnView"), LinkButton)
            Dim btnDone As ImageButton = CType(e.Row.Cells(0).FindControl("btnDone"), ImageButton)
            Dim strScript As String = ""
            Dim lstBankToken As List(Of ItemBankToken) = New List(Of ItemBankToken)
            Dim objMessage As MessageObject = New MessageObject

            btnView.Text = Resources.Caption.ButtonView

            If txtItemCode.Value = GeneralManager.GetItemBankTokenPhysical Then
                If txtEntityGroupCode.Value = "" Then
                    e.Row.Visible = False
                    gvwFulfillment.AllowPaging = "False"
                End If

                If txtItemSysNo IsNot Nothing Then gppItem.TargetControlID = txtItemSysNo.ClientID
                gppItem.Popup_URL = "popup_pages/BankTokenList.aspx"
                gppItem.Parameter_Value1 = txtRequestSysNo.Value
                gppItem.Parameter_Value2 = txtEntityGroupCode.Value
                gppItem.Parameter_Value3 = txtEmpID.Value
                gppItem.AddOnClickScript()

                If txtItemSysNo.Value = "" Then
                    btnDone.Visible = False
                Else
                    btnDone.Visible = True
                End If
            Else
                gppItem.Visible = "False"
            End If

            strScript = ""
            strScript = strScript & "window.open("
            strScript = strScript & "'popup_pages/ViewRequestForm.aspx?"
            strScript = strScript & "reqid=" & txtRequestSysNo.Value & "&"
            strScript = strScript & "cat=" & "Item" & "&"
            strScript = strScript & "eid=" & txtEmpID.Value & "&"
            strScript = strScript & "sb=" & 1 & "',"
            strScript = strScript & "'Details',"
            strScript = strScript & "'width=800px,"
            strScript = strScript & "height=600px',"
            strScript = strScript & "'scrollbars=no, menubar=no, toolbar=no, statusbar=no, resizable=yes, location=no'); "
            btnView.Attributes.Add("OnClick", strScript)
            btnView.Visible = True
        End If

    End Sub

    Protected Sub gvwFulfillment_Sort(ByVal sender As Object, ByVal e As GridViewSortEventArgs) Handles gvwFulfillment.Sorting

        Dim strDirection As String

        Select Case e.SortDirection
            Case "1" 'desc
                strDirection = " ▼"
            Case Else 'asc
                strDirection = " ▲"
        End Select

        For i = 0 To gvwFulfillment.Columns.Count - 1
            gvwFulfillment.Columns(i).HeaderText =
        gvwFulfillment.Columns(i).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
        Next

        Select Case e.SortExpression
            Case "Emp_ID"
                gvwFulfillment.Columns(1).HeaderText = gvwFulfillment.Columns(1).HeaderText + strDirection
            Case "Emp_Name"
                gvwFulfillment.Columns(2).HeaderText = gvwFulfillment.Columns(2).HeaderText + strDirection
            Case "Item_Desc"
                gvwFulfillment.Columns(3).HeaderText = gvwFulfillment.Columns(3).HeaderText + strDirection
            Case "RequestItemAction_Desc"
                gvwFulfillment.Columns(4).HeaderText = gvwFulfillment.Columns(4).HeaderText + strDirection
            Case Else
                gvwFulfillment.Columns(0).HeaderText = gvwFulfillment.Columns(0).HeaderText + strDirection
        End Select
    End Sub


    Protected Sub txtItemSysNo_OnValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtItemSysNoPrint.ValueChanged
        Dim gvRow As GridViewRow = CType(CType(sender, Control).Parent.Parent, GridViewRow)
        Dim txtItemSysNo As HiddenField = CType(gvRow.FindControl("txtItemSysNo"), HiddenField)
        Dim gppItem As TextBoxPopup = CType(gvRow.FindControl("gppItem"), TextBoxPopup)
        Dim lblItemInfo As Label = CType(gvRow.FindControl("lblItemInfo"), Label)
        Dim btnDone As ImageButton = CType(gvRow.FindControl("btnDone"), ImageButton)
        Dim txtRequestSysNo As HiddenField = CType(gvRow.FindControl("txtRequestSysNo"), HiddenField)

        Dim lblRequestNo As Label = CType(gvRow.FindControl("lblRequestNo"), Label)
        Dim txtEmpID As HiddenField = CType(gvRow.FindControl("txtEmpID"), HiddenField)


        Dim objMessage As MessageObject = New MessageObject
        Dim dsHandover As DataSet

        If txtItemSysNo.Value <> "" And gppItem.SelectedEmail <> "" Then
            lblItemInfo.Text = gppItem.SelectedEmail
        End If

        If gppItem.SelectedDescription = Resources.Caption.HandoverItems Then
            dsHandover = HandoverItemManager.GetHandoverList(gppItem.SelectedCode, "", objMessage)
            If dsHandover.Tables.Count > 0 And gppItem.SelectedCode <> "" Then
                If dsHandover.Tables(0).Rows(0)("Handover_SysNo").ToString() <> "" Then
                    FulfilledItem(gvRow.RowIndex, False)
                    Response.Redirect("HandoverItemEntry.aspx?id=" & dsHandover.Tables(0).Rows(0)("Handover_SysNo").ToString() & "&f=f")
                End If
            Else
                'Dim lstHandoverItem As List(Of HandoverItem) = HandoverItemManager.GetHandoverItems(txtEmpID.Value, "", "", "", "", lblRequestNo.Text, "", "", "", GeneralManager.GetStatusActive, "", "", "", objMessage)
                'Dim strHandoverSysNo As String = ""
                'For i As Integer = 0 To lstHandoverItem.Count - 1
                '  If lstHandoverItem(i).Handover_SysNo <> "" Then
                '    strHandoverSysNo = lstHandoverItem(i).Handover_SysNo
                '    Exit For
                '  End If
                'Next
                'If strHandoverSysNo <> "" Then
                '  Response.Redirect("HandoverItemEntry.aspx?id=" & lstHandoverItem(0).Handover_SysNo & "&f=f")
                'Else
                Response.Redirect("HandoverItemEntry.aspx?rsn=" & txtRequestSysNo.Value & "&f=f")
                ' End If

            End If
        End If

        If txtItemSysNo.Value = "" Then
            btnDone.Visible = False
        Else
            btnDone.Visible = True
        End If

    End Sub

    Protected Sub RefreshGridServer()
        gvwFulfillment.DataBind()

    End Sub


    Protected Sub FulfilledItem(ByVal rIntIdx As Integer, ByVal blnShow As Boolean)




        Dim txtRequestSysNo As HiddenField = CType(gvwFulfillment.Rows(rIntIdx).Cells(0).FindControl("txtRequestSysNo"), HiddenField)
        Dim lblRequestNo As Label = CType(gvwFulfillment.Rows(rIntIdx).Cells(0).FindControl("lblRequestNo"), Label)
        Dim lblRequestAction As Label = CType(gvwFulfillment.Rows(rIntIdx).Cells(0).FindControl("lblRequestAction"), Label)
        Dim txtEmpID As HiddenField = CType(gvwFulfillment.Rows(rIntIdx).Cells(0).FindControl("txtEmpID"), HiddenField)
        Dim txtItemCode As HiddenField = CType(gvwFulfillment.Rows(rIntIdx).Cells(0).FindControl("txtItemCode"), HiddenField)
        Dim txtRemark As TextBox = CType(gvwFulfillment.Rows(rIntIdx).Cells(0).FindControl("txtRemark"), TextBox)
        Dim txtEntityGroupCode As HiddenField = CType(gvwFulfillment.Rows(rIntIdx).Cells(0).FindControl("txtEntityGroupCode"), HiddenField)
        Dim txtItemSysNo As HiddenField = CType(gvwFulfillment.Rows(rIntIdx).Cells(0).FindControl("txtItemSysNo"), HiddenField)
        Dim lblItemInfo As Label = CType(gvwFulfillment.Rows(rIntIdx).Cells(0).FindControl("lblItemInfo"), Label)

        Dim objApproval As Approval = New Approval
        Dim blnSystemUpdate As Boolean = False

        Dim objMessage As MessageObject = Nothing
        Dim strMessage As String = ""
        Dim objRequestItem As RequestItem = New RequestItem
        'Dim dsFulfillment As DataSet
        'Dim lstItemIT As List(Of HandoverItem) = New List(Of HandoverItem)
        'Dim lstItemHRAdmin As List(Of HandoverItem) = New List(Of HandoverItem)
        'Dim lstItemCS As List(Of HandoverItem) = New List(Of HandoverItem)
        Dim intTotalActiveITItem As Integer
        Dim intTotalActiveHRItem As Integer
        Dim intTotalActiveCSItem As Integer
        Dim lstRequestItem As List(Of RequestItem) = New List(Of RequestItem)
        Dim blnPending As Boolean = False

        Dim lstItemBankToken As List(Of ItemBankTokenDetail) = New List(Of ItemBankTokenDetail)

        objRequestItem = RequestItemManager.GetRequestItem(txtRequestSysNo.Value, objMessage)
        objRequestItem.Company_Code = GeneralManager.GetCurrentCompanyCode
        objRequestItem.Request_SysNo = txtRequestSysNo.Value
        objRequestItem.Item_Code = txtItemCode.Value
        objRequestItem.RequestItemAction_Desc = lblRequestAction.Text
        objRequestItem.Status = GeneralManager.GetRequestItemDetailStatusFulfilled
        objRequestItem.RequestItemDetail_Status = GeneralManager.GetRequestItemDetailStatusFulfilled
        objRequestItem.Fulfillment_Remark = txtRemark.Text
        objRequestItem.Employee_ID = txtEmpID.Value
        objRequestItem.BankToken_SysNo = txtItemSysNo.Value

        objRequestItem.Request_RefNo = lblRequestNo.Text
        objRequestItem.BankToken_Status_Code = GeneralManager.GetRequestItemDetailStatusFulfilled
        objRequestItem.BankToken_CompanyGroup_Code = txtEntityGroupCode.Value
        objRequestItem.LastUpdated_Date = Format(Date.Now, GeneralManager.GetDateTimeFullFormatConfig)


        ''''

        objMessage = RequestItemManager.InsertUpdateRequestItemBankToken(objRequestItem)

        strMessage = objMessage.MsgCode
        If strMessage <> "" Then Response.Redirect("MessagePage.aspx?msgcode=" & objMessage.MsgCode)

        'update item detail history

        objMessage = RequestItemManager.InsertRequestItemDetailHistory(objRequestItem)
        strMessage = objMessage.MsgCode
        If strMessage <> "" Then Response.Redirect("MessagePage.aspx?msgcode=" & objMessage.MsgCode)

        If RequestItemManager.CheckBankTokenRequestDetailFulfilled(objRequestItem.Request_SysNo, objRequestItem.BankToken_CompanyGroup_Code, objMessage) = True Then
            'update request item detail
            objMessage = RequestItemManager.UpdateRequestItemDetailStatus(objRequestItem)
            strMessage = objMessage.MsgCode
            If strMessage <> "" Then Response.Redirect("MessagePage.aspx?msgcode=" & objMessage.MsgCode)

            intTotalActiveITItem = RequestItemManager.GetTotalRequestItemDetailsForFulfillment(txtRequestSysNo.Value, GeneralManager.GetItemProviderITCode, objMessage)

            intTotalActiveHRItem = RequestItemManager.GetTotalRequestItemDetailsForFulfillment(txtRequestSysNo.Value, GeneralManager.GetItemProviderHRCode, objMessage)

            intTotalActiveCSItem = RequestItemManager.GetTotalRequestItemDetailsForFulfillment(txtRequestSysNo.Value, GeneralManager.GetItemProviderCorporateSecretaryCode, objMessage)

            'If lstActiveItemCS.Count > 0 Then
            '  For i = 0 To lstItemCS.Count - 1
            '    If lstItemCS.Item(i).Entity_Group_Code = "" Then lstItemCS.RemoveAt(i)
            '  Next
            'End If

            'If lstActiveItemIT.Count + lstActiveItemHRAdmin.Count + lstActiveItemCS.Count = 0 Then
            '  objRequestItem.Status = GeneralManager.GetRequestItemDetailStatusFulfilled
            'Else
            '  objRequestItem.Status = GeneralManager.GetRequestItemDetailStatusPartial
            'End If

            'update request item head
            If intTotalActiveITItem = 0 And intTotalActiveHRItem = 0 And intTotalActiveCSItem = 0 Then
                objRequestItem.Status = GeneralManager.GetRequestItemStatusFulfilled
                objRequestItem.Request_Status = GeneralManager.GetRequestStatusCompleted
                objRequestItem.Previous_Status = GeneralManager.GetRequestStatusPendingHandover
                objMessage = RequestItemManager.UpdateRequestStatus(objRequestItem)
            End If
        End If

        If (objMessage.MsgCode = "") Then '--- Check For Error  
            ItemBankTokenDB.InsertUpdateItemBankTokenDetailByRequestSysNo(txtRequestSysNo.Value, objMessage)

            Dim objBanktoken As ItemBankToken = Nothing
            objBanktoken = ItemBankTokenManager.GetItemBankToken(objRequestItem.BankToken_SysNo, objMessage)
            If objBanktoken IsNot Nothing Then objRequestItem.BankToken_RefNo = objBanktoken.BankToken_RefNo

        End If


        If (objMessage.MsgCode = "") Then '--- Check For Error  

            RequestItemManager.SendEmailRequestItemFulfillment(objRequestItem)

            RefreshGridServer()

            If blnShow Then mpeFulfillmentDone.Show()

        Else
            Response.Redirect("MessagePage.aspx?msgcode=" & objMessage.MsgCode)
        End If

        ''''
    End Sub


#End Region

#Region "Restricted Objects"

    Private Sub CheckRestriction_BrowseMode_Screen()

        Call UserManager.GetIsRestrictedAccess("RIFL001", False)

    End Sub

#End Region

End Class
