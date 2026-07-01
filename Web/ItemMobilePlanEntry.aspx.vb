Imports System.Data
Imports System.IO
Imports System.Collections.Generic

Partial Class ItemMobilePlanEntry

    Inherits BasePage

#Region "Page Standard"

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        '-----------------------------------------------------------------------------------------
        '---  1. Called when the page is being loaded.                                         ---
        '-----------------------------------------------------------------------------------------

        Call CheckSecurity()
        Call CheckParameter()
        Call SetHandler()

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
            If Request.QueryString("id") IsNot Nothing Then
                If (HttpUtility.UrlEncode(Request.QueryString("id")) = Request.QueryString("id")) Then
                    frmMaster.DefaultMode = FormViewMode.Edit
                    frmMaster.DataBind()
                Else
                    GeneralManager.RedirectToErrorPage()
                End If
            Else
                frmMaster.DefaultMode = FormViewMode.Insert
                LockingManager.SetEnableDisableMenu(Me.Master, False)

                'default status is available
                Dim lstStatus As DropDownList = CType(frmMaster.FindControl("lstStatus"), DropDownList)
                lstStatus.SelectedValue = "A"
                lstStatus.Enabled = False
                lstStatus.CssClass = "cssDropdownReadOnly"

            End If
            If (frmMaster.DefaultMode = FormViewMode.Edit) And (frmMaster.DataItemCount = 0) Then
                GeneralManager.RedirectToErrorPage()
            End If
        End If

    End Sub

    Private Sub SetHandler()

        '-----------------------------------------------------------------------------------------
        '---  1. This section loads init box.                                                  ---
        '-----------------------------------------------------------------------------------------

        If (frmMaster.CurrentMode = FormViewMode.Edit) Then
            AddHandler popShowSessionExpirationPopup.btnOK_Click, AddressOf SessionExpirationOK
            AddHandler popShowSessionExtensionPopup.btnOK_Click, AddressOf SessionExtensionOK
        End If

    End Sub

    Protected Sub frmMaster_DataBound() Handles frmMaster.DataBound

        Call SetUserInterfaceLanguage()
        Call SetBrowserCompatibility()
        Call SetAuthorization()
        Call ExecutePageLoad()

    End Sub

    Private Sub SetUserInterfaceLanguage()

        '-----------------------------------------------------------------------------------------
        '---  1. This section ensures all texts are properly set in proper language.            ---
        '-----------------------------------------------------------------------------------------

        If (GeneralManager.GetIsMultiLanguageStatusConfig) Then

            '--- Control Declarations
            Dim lblPageTitle As Label = CType(frmMaster.FindControl("lblPageTitle"), Label)
            Dim lblItem As Label = CType(frmMaster.FindControl("lblItem"), Label)
            Dim txtItem As TextBox = CType(frmMaster.FindControl("txtItem"), TextBox)
            Dim lblCode As Label = CType(frmMaster.FindControl("lblCode"), Label)
            Dim lblCompany As Label = CType(frmMaster.FindControl("lblCompany"), Label)
            Dim lblAccountNo As Label = CType(frmMaster.FindControl("lblAccountNo"), Label)
            Dim lblPhoneNo As Label = CType(frmMaster.FindControl("lblPhoneNo"), Label)
            Dim lblProvider As Label = CType(frmMaster.FindControl("lblProvider"), Label)
            Dim lblStatus As Label = CType(frmMaster.FindControl("lblStatus"), Label)

            Dim btnSave As Button = CType(frmMaster.FindControl("btnSave"), Button)
            Dim btnSaveNew As Button = CType(frmMaster.FindControl("btnSaveNew"), Button)
            Dim btnClose As Button = CType(frmMaster.FindControl("btnClose"), Button)

            Dim rfvAccountNo As RequiredFieldValidator = CType(frmMaster.FindControl("rfvAccountNo"), RequiredFieldValidator)
            Dim rfvPhoneNo As RequiredFieldValidator = CType(frmMaster.FindControl("rfvPhoneNo"), RequiredFieldValidator)
            Dim rfvProvider As RequiredFieldValidator = CType(frmMaster.FindControl("rfvProvider"), RequiredFieldValidator)
            Dim rfvStatus As RequiredFieldValidator = CType(frmMaster.FindControl("rfvStatus"), RequiredFieldValidator)
            Dim rfvCompany As RequiredFieldValidator = CType(frmMaster.FindControl("rfvCompany"), RequiredFieldValidator)
            Dim revPhoneNo As RegularExpressionValidator = CType(frmMaster.FindControl("revPhoneNo"), RegularExpressionValidator)

            '--- Set Language
            lblPageTitle.Text = Resources.Caption.ScreenItemMobilePlanEntry
            lblItem.Text = Resources.Caption.Item
            txtItem.Text = Resources.Caption.ItemMobilePlanDescription
            lblCode.Text = Resources.Caption.ItemMobilePlanCode
            lblCompany.Text = Resources.Caption.ItemMobilePlanCompany
            lblAccountNo.Text = Resources.Caption.ItemMobilePlanAccountNo
            lblPhoneNo.Text = Resources.Caption.ItemMobilePlanPhoneNo
            lblProvider.Text = Resources.Caption.ItemMobilePlanProvider
            lblStatus.Text = Resources.Caption.ItemMobilePlanStatus

            btnSave.Text = Resources.Caption.ButtonSave
            btnSaveNew.Text = Resources.Caption.ButtonSaveNew
            btnClose.Text = Resources.Caption.ButtonClose

            rfvAccountNo.ErrorMessage = Resources.Message.ItemMobilePlanAccountNoRequired
            rfvPhoneNo.ErrorMessage = Resources.Message.ItemMobilePlanPhoneNoRequired
            rfvProvider.ErrorMessage = Resources.Message.ItemMobilePlanProviderRequired
            rfvStatus.ErrorMessage = Resources.Message.ItemMobilePlanStatusRequired
            rfvCompany.ErrorMessage = Resources.Message.ItemMobilePlanCompanyRequired
            revPhoneNo.ErrorMessage = Resources.Message.ItemMobilePlanInvalidPhoneNo

            If (frmMaster.CurrentMode = FormViewMode.Edit) Then '--- EDIT

                '--- Control Declarations
                Dim litDeleteConfirmation As Literal = CType(frmMaster.FindControl("litDeleteConfirmation"), Literal)
                Dim btnDelete As Button = CType(frmMaster.FindControl("btnDelete"), Button)
                Dim btnAddNew As Button = CType(frmMaster.FindControl("btnAddNew"), Button)
                Dim btnDeleteOK As Button = CType(frmMaster.FindControl("btnDeleteOK"), Button)
                Dim btnDeleteCancel As Button = CType(frmMaster.FindControl("btnDeleteCancel"), Button)
                Dim btnAudit As Button = CType(frmMaster.FindControl("btnAudit"), Button)
                Dim btnPrint As Button = CType(frmMaster.FindControl("btnPrint"), Button)
                Dim lblDeleteTitle As Label = CType(frmMaster.FindControl("lblDeleteTitle"), Label)
                Dim LitRecontract As Literal = CType(frmMaster.FindControl("LitRecontract"), Literal)
                Dim LitExistingPhone As Literal = CType(frmMaster.FindControl("LitExistingPhone"), Literal)
                Dim lblRecontractTitle As Label = CType(frmMaster.FindControl("lblRecontractTitle"), Label)

                '--- Set Language
                litDeleteConfirmation.Text = Resources.Message.DeleteConfirmation
                btnDelete.Text = Resources.Caption.ButtonDelete
                btnAddNew.Text = Resources.Caption.ButtonAddNew
                btnDeleteOK.Text = Resources.Caption.ButtonDelete
                btnDeleteCancel.Text = Resources.Caption.ButtonCancel
                btnAudit.Text = Resources.Caption.ButtonAudit
                btnPrint.Text = Resources.Caption.ButtonPrint
                lblDeleteTitle.Text = Resources.Caption.Confirmation
                lblRecontractTitle.Text = Resources.Caption.Confirmation
                LitRecontract.Text = Resources.Message.RecontractMobileConfirmation
                LitExistingPhone.Text = Resources.Message.ChooseExistingMobile
            Else '--- NEW

                '--- Control Declarations
                Dim rfvCode As RequiredFieldValidator = CType(frmMaster.FindControl("rfvCode"), RequiredFieldValidator)
                Dim revCode As RegularExpressionValidator = CType(frmMaster.FindControl("revCode"), RegularExpressionValidator)

                '--- Set Language
                rfvCode.ErrorMessage = Resources.Message.ItemMobilePlanCodeRequired
                revCode.ErrorMessage = Resources.Message.ItemMobilePlanCodeInvalid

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
        '---  2. Please note that the rest of the Check Restriction are controlled in          ---
        '---     Sub btnLockModeMaster_Click                                                   ---
        '-----------------------------------------------------------------------------------------

        If (frmMaster.CurrentMode = FormViewMode.Edit) Then '--- EDIT

            Call CheckRestriction_EditMode_Screen()
            Call SetEnableLockUnlockButton(False) '--- this sub must be executed before CheckRestriction
            Call CheckRestriction_EditMode_LockModeButton()
            Call CheckRestriction_EditMode_AddNewButton()
            Call CheckRestriction_EditMode_AuditButton()
            Call CheckRestriction_EditMode_PrintButton()
            Call CheckRestriction_EditMode_SaveButton()
            Call CheckRestriction_EditMode_SaveNewButton()
            Call CheckRestriction_EditMode_DeleteButton()

        Else '--- NEW

            Call CheckRestriction_InsertMode_Screen()
            Call CheckRestriction_EditMode_SaveButton()
            Call CheckRestriction_EditMode_SaveNewButton()
        End If

    End Sub

    Private Sub ExecutePageLoad()

        '-----------------------------------------------------------------------------------------
        '---  1. Codes to be executed after page load.                                         ---
        '-----------------------------------------------------------------------------------------
        Dim objDetailList As List(Of ItemMobilePlanDetail) = Nothing
        Dim objValueAddedList As List(Of ItemMobilePlanValueAdded) = Nothing
        Dim objMessage As MessageObject = New MessageObject
        If (frmMaster.CurrentMode = FormViewMode.Edit) Then '--- EDIT

            '--- edit item mobile plan detail
            objDetailList = CType(frmMaster.DataItem(), ItemMobilePlan).ItemMobilePlanDetail_List

            '--- edit item mobile plan value added
            objValueAddedList = CType(frmMaster.DataItem(), ItemMobilePlan).ItemMobilePlanValueAdded_List

        Else '--- NEW

            '--- Control Declarations
            Dim revCode As RegularExpressionValidator = CType(frmMaster.FindControl("revCode"), RegularExpressionValidator)

            '--- Set expression
            revCode.ValidationExpression = GeneralManager.GetRegularExpressionValidatorURLConfig

            '--- new item mobile plan detail
            objDetailList = New List(Of ItemMobilePlanDetail)

            '--- new item mobile plan value added
            objValueAddedList = New List(Of ItemMobilePlanValueAdded)
            objValueAddedList = ItemMobilePlanManager.GetDefaultValueAddedServices(objMessage)
            For Each objValueAdded In objValueAddedList
                objValueAdded.PeriodStart_Date = Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)
                objValueAdded.LastUpdated_By = GeneralManager.GetCurrentUserID
                objValueAdded.LastUpdated_Date = String.Empty
                objValueAdded.Created_By = GeneralManager.GetCurrentUserID
            Next


        End If

        '--- child tables
        objDetailList.Add(New ItemMobilePlanDetail) 'insert empty row
        ViewState("detail") = objDetailList
        Call RefreshDetail()

        objValueAddedList.Add(New ItemMobilePlanValueAdded) 'insert empty row
        ViewState("valueAdded") = objValueAddedList
        Call RefreshValueAdded()

        'Dim revPhoneNo As RegularExpressionValidator = CType(frmMaster.FindControl("revPhoneNo"), RegularExpressionValidator)
        'revPhoneNo.ValidationExpression = GeneralManager.GetRegularExpressionValidatorNumbersConfig()
    End Sub

#End Region

#Region "Item Inserting, Updating, Deleting"

    Protected Sub frmMaster_ItemInserting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewInsertEventArgs) Handles frmMaster.ItemInserting

        Dim txtSaveNew As HiddenField = CType(frmMaster.FindControl("txtSaveNew"), HiddenField)
        txtSaveNew.Value = e.CommandArgument

        e.Values("Action") = "INSERT"
        e.Values("Company_Code") = GeneralManager.GetCurrentCompanyCode

        Dim objList As List(Of ItemMobilePlanDetail) = ViewState("detail")
        e.Values("ItemMobilePlanDetail_List") = objList.GetRange(0, objList.Count - 1)

        Dim objList2 As List(Of ItemMobilePlanValueAdded) = ViewState("valueAdded")
        e.Values("ItemMobilePlanValueAdded_List") = objList2.GetRange(0, objList2.Count - 1)

        If CheckDuplicateActive(objList) Then e.Cancel = True
    End Sub

    Protected Sub frmMaster_ItemUpdating(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewUpdateEventArgs) Handles frmMaster.ItemUpdating

        Dim txtSaveNew As HiddenField = CType(frmMaster.FindControl("txtSaveNew"), HiddenField)
        Dim lstCompany As DropDownList = CType(frmMaster.FindControl("lstCompany"), DropDownList)
        Dim lstProvider As DropDownList = CType(frmMaster.FindControl("lstProvider"), DropDownList)
        Dim lstStatus As DropDownList = CType(frmMaster.FindControl("lstStatus"), DropDownList)

        txtSaveNew.Value = e.CommandArgument


        Dim txtRemarks As TextBox = CType(frmMaster.FindControl("txtRemarks"), TextBox)
        Dim txtlstStatus As HiddenField = CType(frmMaster.FindControl("txtlstStatus"), HiddenField)
        Dim txtDisposalSourceCode As HiddenField = CType(frmMaster.FindControl("txtDisposalSourceCode"), HiddenField)
        Dim txtDisposalDate As HiddenField = CType(frmMaster.FindControl("txtDisposalDate"), HiddenField)
        Dim txtDisposalRemark As HiddenField = CType(frmMaster.FindControl("txtDisposalRemark"), HiddenField)

        If txtlstStatus.Value <> lstStatus.SelectedValue Then
            If lstStatus.SelectedValue = GeneralManager.GetItemMobilePhoneStatusDisposed Then
                e.NewValues("Disposal_Source_Code") = GeneralManager.GetDisposalSource_MasterScreen
                e.NewValues("Disposal_Date") = Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)
                e.NewValues("Disposal_Remark") = txtRemarks.Text
            Else
                e.NewValues("Disposal_Source_Code") = txtDisposalSourceCode.Value
                e.NewValues("Disposal_Date") = txtDisposalDate.Value
                e.NewValues("Disposal_Remark") = txtRemarks.Text
            End If
        End If

        e.NewValues("Action") = "UPDATE"
        e.NewValues("OwnedCompany_Code") = lstCompany.SelectedValue
        e.NewValues("ItemMobileProvider_Code") = lstProvider.SelectedValue
        e.NewValues("Status") = lstStatus.SelectedValue

        Dim objList As List(Of ItemMobilePlanDetail) = ViewState("detail")
        e.NewValues("ItemMobilePlanDetail_List") = objList.GetRange(0, objList.Count - 1)

        Dim objList2 As List(Of ItemMobilePlanValueAdded) = ViewState("valueAdded")
        e.NewValues("ItemMobilePlanValueAdded_List") = objList2.GetRange(0, objList2.Count - 1)

        If CheckDuplicateActive(objList) Then e.Cancel = True
    End Sub

    Protected Sub frmMaster_ItemDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewDeleteEventArgs) Handles frmMaster.ItemDeleting

        Dim txtSourceTable As HiddenField = CType(frmMaster.FindControl("txtSourceTable"), HiddenField)
        Dim txtCompanyCode As HiddenField = CType(frmMaster.FindControl("txtCompanyCode"), HiddenField)
        Dim txtSysNo As HiddenField = CType(frmMaster.FindControl("txtSysNo"), HiddenField)
        Dim txtCode As TextBox = CType(frmMaster.FindControl("txtCode"), TextBox)
        Dim txtSectionID As HiddenField = CType(frmMaster.FindControl("txtSectionID"), HiddenField)

        Dim objMessage As MessageObject = New MessageObject
        If HandoverItemManager.CheckItemUsedInHandover(txtSysNo.Value, objMessage) = True Then
            Call ShowPopupMessage(Resources.ErrorMsg.ItemIsInUsed, "E")
            e.Cancel = True
            Exit Sub
        End If

        e.Keys("Action") = "DELETE"
        e.Keys("Company_Code") = txtCompanyCode.Value
        e.Keys("Item_Code") = txtCode.Text
        e.Keys("Section_ID") = txtSectionID.Value

    End Sub

#End Region

#Region "Item Inserted, Updated, Deleted"

    Protected Sub frmMaster_ItemInserted(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewInsertedEventArgs) Handles frmMaster.ItemInserted

        GeneralManager.PreservedInsertedData(frmMaster, e)

    End Sub

    Protected Sub frmMaster_ItemUpdated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewUpdatedEventArgs) Handles frmMaster.ItemUpdated

        GeneralManager.PreservedUpdatedData(frmMaster, e)

    End Sub

    Protected Sub dtsMaster_Inserted(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsMaster.Inserted

        If (e.ReturnValue.MsgCode = "") Then '--- Check For Error
            Dim txtSaveNew As HiddenField = CType(frmMaster.FindControl("txtSaveNew"), HiddenField)
            Dim txtCode As TextBox = CType(frmMaster.FindControl("txtCode"), TextBox)
            Dim objMessage As MessageObject = New MessageObject()

            If (txtSaveNew.Value = "SaveNew") Then
                Call btnAddNew_Click()
            Else

                Call BackToBrowsePage()
            End If
        Else
            If (e.ReturnValue.MsgType = "W") Then '--- Duplication of Record
                Call ShowPopupMessage(Resources.Message.ResourceManager.GetString(e.ReturnValue.MsgCode), e.ReturnValue.MsgType)
            Else '--- Other Errors
                Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(e.ReturnValue.MsgCode), e.ReturnValue.MsgType)
            End If
        End If

    End Sub

    Protected Sub dtsMaster_Updated(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsMaster.Updated

        If (e.ReturnValue.MsgCode = "") Then '--- Check For Error      
            Dim txtSaveNew As HiddenField = CType(frmMaster.FindControl("txtSaveNew"), HiddenField)
            Dim txtSysNo As HiddenField = CType(frmMaster.FindControl("txtSysNo"), HiddenField)
            Dim objMessage As MessageObject = New MessageObject()
            Dim objList As List(Of ItemMobilePlanDetail) = ViewState("detail")
            Dim objDetail As ItemMobilePlanDetail = Nothing
            Dim dtHandover As DataSet = New DataSet()
            Dim strEmp_ID As String = ""
            Dim blnRedirect As Boolean = True


            If objList.Count > 1 Then
                objDetail = objList(objList.Count - 2)

                If objDetail.Status = GeneralManager.GetStatusActive And
                   objDetail.ComeWithMobilePhone = GeneralManager.GetYesCode And
                    objDetail.MobilePhoneIssued = "" Then

                    dtHandover = HandoverItemManager.GetHandoverList(txtSysNo.Value, "Handover_RefNo DESC", objMessage)
                    For Each drRow As DataRow In dtHandover.Tables(0).Rows
                        If drRow.Item("HandoverItemDetail_Status").ToString = GeneralManager.GetHandoverItemDetailStatusIssued Then
                            strEmp_ID = drRow.Item("Emp_ID").ToString()
                        End If
                    Next
                    'strEmp_ID = dtHandover.Tables(0).Rows(0).Item("Emp_ID").ToString()

                    If strEmp_ID <> "" Then
                        Dim mpeSaveRequestItem As AjaxControlToolkit.ModalPopupExtender = CType(frmMaster.FindControl("mpeConfirmRecontract"), AjaxControlToolkit.ModalPopupExtender)
                        Dim lstPhoneList As DropDownList = CType(frmMaster.FindControl("pnlRecontractPhone").FindControl("lstPhone"), DropDownList)
                        lstPhoneList.Enabled = True
                        mpeSaveRequestItem.Show()
                        blnRedirect = False
                        ViewState("Emp_ID") = strEmp_ID

                    End If
                End If
            End If

            If (txtSaveNew.Value = "SaveNew") Then
                Call btnAddNew_Click()
            ElseIf blnRedirect Then
                Call BackToBrowsePage()
            End If
        Else
            If (e.ReturnValue.MsgType = "W") Then '--- Duplication of Record
                Call ShowPopupMessage(Resources.Message.ResourceManager.GetString(e.ReturnValue.MsgCode), e.ReturnValue.MsgType)
            Else '--- Other Errors
                Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(e.ReturnValue.MsgCode) + e.ReturnValue.MsgBody, e.ReturnValue.MsgType)
            End If
        End If

    End Sub


    Protected Sub dtsMaster_Deleted(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsMaster.Deleted

        If (e.ReturnValue.MsgCode = "") Then '--- Check For Error      
            UnlockRecord()
            Call BackToBrowsePage()
        Else
            Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(e.ReturnValue.MsgCode), e.ReturnValue.MsgType)
        End If

    End Sub

    Protected Sub dtsMaster_Selected(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsMaster.Selected

        If e.OutputParameters("rObjMessage").MsgCode = "NoDataIsRetrieved" Then
            GeneralManager.RedirectToErrorPage()
        ElseIf (e.OutputParameters("rObjMessage").MsgCode <> "") Then '--- Check For Other Error
            Response.Redirect("MessagePage.aspx?msgcode=" & e.OutputParameters("rObjMessage").MsgCode)
        End If

    End Sub

#End Region

#Region "Button Action"

    Protected Sub btnClose_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Call BackToBrowsePage()
    End Sub

    Protected Sub btnAddNew_Click()
        Response.Redirect("ItemMobilePlanEntry.aspx")
    End Sub

    Protected Sub btnLockMode_Click()

        Dim btnLockMode As Button = CType(frmMaster.FindControl("btnLockMode"), Button)

        If (btnLockMode.CommandArgument = "View") Then

            Call SetEnableLockUnlockButton(False)
            Call UnlockRecord()
            Call CheckRestriction_EditMode_AddNewButton()
            Call CheckRestriction_EditMode_AuditButton()
            Call CheckRestriction_EditMode_PrintButton()
            frmMaster.DataBind()
        Else
            Call CheckLockedRecord()
            Call CheckRestriction_EditMode_SaveButton()
            Call CheckRestriction_EditMode_SaveNewButton()
            Call CheckRestriction_EditMode_DeleteButton()
        End If

    End Sub

    Protected Sub btnAudit_Click()

        Dim txtCode As TextBox = CType(frmMaster.FindControl("txtCode"), TextBox)

        Response.Redirect("ItemMobilePlanAudit.aspx?id=" & txtCode.Text)

    End Sub

    Protected Sub btnPrint_Click()

        Dim txtCode As TextBox = CType(frmMaster.FindControl("txtCode"), TextBox)

    End Sub

    Protected Sub btnRecontractOK_Click()

        RecontractPhone(ViewState("Emp_ID"))

    End Sub

    Protected Sub btnRecontractCancel_Click()

        Dim mpeSaveRequestItem As AjaxControlToolkit.ModalPopupExtender = CType(frmMaster.FindControl("mpeConfirmRecontract"), AjaxControlToolkit.ModalPopupExtender)
        mpeSaveRequestItem.Hide()
        btnLockMode_Click()
    End Sub


#End Region

#Region "Sub / Function"

    Private Sub RecontractPhone(ByVal rStrEmp_ID As String)
        Dim objRequestItem As RequestItem = New RequestItem()
        Dim txtSysNo As HiddenField = CType(frmMaster.FindControl("txtSysNo"), HiddenField)
        Dim lstPhone As DropDownList = CType(frmMaster.FindControl("pnlRecontractPhone").FindControl("lstPhone"), DropDownList)
        Dim objMessage As MessageObject = New MessageObject
        Dim objHandoverItem As HandoverItem
        Dim strHandoverSys_No As String = ""

        If lstPhone Is Nothing Then Exit Sub
        If lstPhone.SelectedValue <> "" Then
            objMessage = HandoverItemManager.UpdateHandoverDetailStatus(lstPhone.SelectedValue, GeneralManager.GetHandoverItemDetailStatusReturned)

            If objMessage.ReturnKey <> "" Then
                strHandoverSys_No = objMessage.ReturnKey
                objHandoverItem = HandoverItemManager.GetHandoverItem(strHandoverSys_No, objMessage)

                If (objHandoverItem IsNot Nothing) Then

                    objHandoverItem.Send_Email = True

                    objHandoverItem.HandoverItem_Detail = HandoverItemManager.GetHandoverItemDetails(strHandoverSys_No, "", objMessage, "")

                    If (objHandoverItem.HandoverItem_Detail IsNot Nothing) Then
                        For Each h In objHandoverItem.HandoverItem_Detail
                            'SR30150
                            If (h.Item_Code = "DEPTMPHONE" And h.ItemDetail_Status = GeneralManager.GetHandoverItemDetailStatusReturned) Then
                                h.Send_Email = True
                            End If
                        Next
                    End If

                    HandoverItemManager.InsertUpdateHandoverItem(objHandoverItem)
                End If


            End If
        End If


        objRequestItem.Employee_ID = rStrEmp_ID
        objRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingHandover
        objRequestItem.Item_Code = GeneralManager.GetItemMobilePhone
        RequestItemManager.CreateRequestItem(objRequestItem)
        ItemMobilePlanManager.UpdateMobilePlanDetail(txtSysNo.Value, GeneralManager.GetStatusActive)

        Response.Redirect("ProcessRequestBrowse.aspx")
    End Sub

    Private Sub BackToBrowsePage()

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns to Browser Page.                                          ---
        '-----------------------------------------------------------------------------------------

        Response.Redirect("ItemMobilePlanBrowse.aspx")

    End Sub

    Private Sub SetEnableLockUnlockButton(ByVal rBlnValue As Boolean)

        '-----------------------------------------------------------------------------------------
        '---  1. This section controls Lock Unlock Button Enablement.                           ---
        '-----------------------------------------------------------------------------------------

        Dim btnSave As Button = CType(frmMaster.FindControl("btnSave"), Button)
        Dim btnSaveNew As Button = CType(frmMaster.FindControl("btnSaveNew"), Button)
        Dim btnDelete As Button = CType(frmMaster.FindControl("btnDelete"), Button)
        Dim btnLockMode As Button = CType(frmMaster.FindControl("btnLockMode"), Button)
        Dim btnAddNew As Button = CType(frmMaster.FindControl("btnAddNew"), Button)
        Dim btnAudit As Button = CType(frmMaster.FindControl("btnAudit"), Button)
        Dim btnPrint As Button = CType(frmMaster.FindControl("btnPrint"), Button)
        Dim btnClose As Button = CType(frmMaster.FindControl("btnClose"), Button)
        Dim btnDetailAddNew As Button = CType(frmMaster.FindControl("btnDetailAddNew"), Button)
        Dim btnValueAddedAddNew As Button = CType(frmMaster.FindControl("btnValueAddedAddNew"), Button)

        btnSave.Visible = rBlnValue
        btnSaveNew.Visible = rBlnValue
        btnDelete.Visible = rBlnValue
        btnAddNew.Visible = Not rBlnValue
        btnAudit.Visible = Not rBlnValue
        btnPrint.Visible = Not rBlnValue
        btnClose.Visible = Not rBlnValue
        btnDetailAddNew.Visible = rBlnValue
        btnValueAddedAddNew.Visible = rBlnValue

        btnSave.CssClass = IIf(rBlnValue, "cssButton", "cssButtonDisabled")
        btnSaveNew.CssClass = IIf(rBlnValue, "cssButtonMid", "cssButtonMidDisabled")
        btnDelete.CssClass = IIf(rBlnValue, "cssButton", "cssButtonDisabled")
        btnAddNew.CssClass = IIf(rBlnValue, "cssButtonDisabled", "cssButton")
        btnAudit.CssClass = IIf(rBlnValue, "cssButtonDisabled", "cssButton")
        btnPrint.CssClass = IIf(rBlnValue, "cssButtonDisabled", "cssButton")
        btnClose.CssClass = IIf(rBlnValue, "cssButtonDisabled", "cssButton")
        btnDetailAddNew.CssClass = IIf(rBlnValue, "cssButtonSemiLong", "cssButtonSemiLongDisabled")
        btnValueAddedAddNew.CssClass = IIf(rBlnValue, "cssButtonLong", "cssButtonLongDisabled")

        If (rBlnValue) Then
            btnLockMode.CommandArgument = "View"
            btnLockMode.Text = Resources.Caption.ViewMode
            btnLockMode.CssClass = "cssButtonMid"
        Else
            btnLockMode.CommandArgument = "Edit"
            btnLockMode.Text = Resources.Caption.EditMode
            btnLockMode.CssClass = "cssButton"
        End If
        LockingManager.SetEnableDisableMenu(Me.Master, Not rBlnValue)
        LockingManager.SetEnableDisableObjectOnForm(Me.Controls(0), rBlnValue)

        'disable head if status is issued
        Dim lstStatus As DropDownList = CType(frmMaster.FindControl("lstStatus"), DropDownList)
        If rBlnValue And (lstStatus.SelectedValue = "P" Or lstStatus.SelectedValue = "C" Or lstStatus.SelectedValue = "I") Then _
           LockingManager.LockInput(Me.Master)

    End Sub

    Private Sub ShowPopupMessage(ByVal rStrMessage As String, ByVal rStrMsgType As String)
        Dim mstCommonPage As CommonMasterPage = Me.Master
        mstCommonPage.ShowPopup(rStrMessage, rStrMsgType)
    End Sub

    Private Function CheckDuplicateActive(ByRef rLst As List(Of ItemMobilePlanDetail)) As Boolean
        Dim intActive As Integer = 0

        For Each objItem In rLst
            If objItem.Status = GeneralManager.GetStatusActive() Then
                intActive = intActive + 1
                If intActive > 1 Then
                    Call ShowPopupMessage(Resources.Message.ItemMobilePlanDetailDuplicateActive, "I")
                    Return True
                End If
            End If
        Next

        Return False

    End Function

#End Region

#Region "Detail Grid"
    Protected Sub RefreshDetail(Optional ByVal rEditIndex As Integer = -1)
        Dim gvw As GridView = frmMaster.FindControl("gvwDetail")
        If rEditIndex = -2 Then rEditIndex = ViewState("detail").Count - 1
        gvw.EditIndex = rEditIndex
        gvw.DataSource = ViewState("detail")
        gvw.DataBind()
    End Sub

    Protected Sub btnDetailAddNew_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Call RefreshDetail(-2)
    End Sub

    Protected Sub btnDetailEdit_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Call RefreshDetail(Val(CType(sender, Button).CommandArgument))
    End Sub

    Protected Sub btnDetailDelete_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim intRowIndex = Val(CType(sender, Button).CommandArgument)

        Dim objList As List(Of ItemMobilePlanDetail) = ViewState("detail")
        objList.RemoveAt(intRowIndex)

        Call RefreshDetail()
    End Sub

    Protected Sub SaveDetail(ByRef rObjRow As GridViewRow, ByVal rBlnAddNew As Boolean)
        'Dim lstContract As DropDownList = CType(rObjRow.FindControl("lstContract"), DropDownList)
        Dim txtPlan As TextBox = CType(rObjRow.FindControl("txtPlan"), TextBox)
        Dim txtStart As TextBox = CType(rObjRow.FindControl("txtStart"), TextBox)
        Dim txtEnd As TextBox = CType(rObjRow.FindControl("txtEnd"), TextBox)
        Dim txtRecontract As TextBox = CType(rObjRow.FindControl("txtRecontract"), TextBox)
        Dim lstStatus As DropDownList = CType(rObjRow.FindControl("lstDetailStatus"), DropDownList)
        Dim txtSIM As TextBox = CType(rObjRow.FindControl("txtSIM"), TextBox)
        Dim txtRemark As TextBox = CType(rObjRow.FindControl("txtRemark"), TextBox)
        Dim lstPhone As DropDownList = CType(rObjRow.FindControl("lstPhone"), DropDownList)
        Dim lstIssued As DropDownList = CType(rObjRow.FindControl("lstIssued"), DropDownList)

        Dim objList As List(Of ItemMobilePlanDetail) = ViewState("detail")
        Dim objDetail As ItemMobilePlanDetail = IIf(rBlnAddNew, objList(objList.Count - 1), objList(rObjRow.RowIndex))

        'objDetail.Contract_Status = lstContract.SelectedValue
        'objDetail.Contract_Status_Desc = lstContract.SelectedItem.Text
        objDetail.Plan_Description = txtPlan.Text
        objDetail.PeriodStart_Date = txtStart.Text
        objDetail.PeriodEnd_Date = txtEnd.Text
        objDetail.RecontractEligibility_Date = txtRecontract.Text
        objDetail.Status = lstStatus.SelectedValue
        objDetail.Status_Desc = lstStatus.SelectedItem.Text
        objDetail.SimCard_Number = txtSIM.Text
        objDetail.Remark = txtRemark.Text
        objDetail.ComeWithMobilePhone = lstPhone.SelectedValue
        objDetail.ComeWithMobilePhone_Desc = lstPhone.SelectedItem.Text
        'objDetail.MobilePhoneIssued = lstIssued.SelectedValue
        'objDetail.MobilePhoneIssued_Desc = lstIssued.SelectedItem.Text
        objDetail.LastUpdated_By = GeneralManager.GetCurrentUserID
        objDetail.LastUpdated_Date = String.Empty
        ItemMobilePlanManager.UpdateMobilePlanDetailContractStatus(objDetail)

        If rBlnAddNew Then 'add empty item for new record
            objDetail.Created_By = GeneralManager.GetCurrentUserID
            objList.Add(New ItemMobilePlanDetail())
        End If

        Call RefreshDetail()
    End Sub

    Protected Sub btnDetailAdd_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim gvw As GridView = frmMaster.FindControl("gvwDetail")
        Call SaveDetail(gvw.Rows(gvw.EditIndex), True)
    End Sub

    Protected Sub btnDetailUpdate_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim gvw As GridView = frmMaster.FindControl("gvwDetail")
        Call SaveDetail(gvw.Rows(gvw.EditIndex), False)
    End Sub

    Protected Sub btnDetailCancel_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Call RefreshDetail()
    End Sub

    Protected Sub gvwDetail_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs)
        If e.Row.RowType <> DataControlRowType.DataRow Then Exit Sub

        Dim gvw As GridView = CType(sender, GridView)
        Dim intLastRowIndex = gvw.DataSource.Count - 1
        Dim blnLastRow As Boolean = (e.Row.RowIndex = intLastRowIndex)
        Dim blnEditLastRow As Boolean = (gvw.EditIndex = intLastRowIndex)
        Dim blnOnlyOneRecord As Boolean = (gvw.DataSource.Count = 1)
        Dim objItem As ItemMobilePlanDetail = CType(e.Row.DataItem, ItemMobilePlanDetail)

        e.Row.Visible = blnEditLastRow Or Not blnLastRow Or blnOnlyOneRecord

        If e.Row.RowIndex = gvw.EditIndex Then 'current edit row
            e.Row.FindControl("btnAdd").Visible = blnEditLastRow
            e.Row.FindControl("btnUpdate").Visible = Not blnEditLastRow

            'if phone is issued, cannot change value of "has phone" dropdown
            Dim lstPhone = CType(e.Row.FindControl("lstPhone"), DropDownList)
            If objItem.MobilePhoneIssued = "Y" Then
                lstPhone.Enabled = False
                lstPhone.CssClass = "cssDropdownReadOnly"
            End If
        Else 'static row
            Dim btnEdit As Button = CType(e.Row.FindControl("btnEdit"), Button)
            Dim btnDelete As Button = CType(e.Row.FindControl("btnDelete"), Button)
            btnEdit.CommandArgument = e.Row.RowIndex.ToString()
            btnEdit.Visible = Not blnOnlyOneRecord
            btnDelete.CommandArgument = e.Row.RowIndex.ToString()
            btnDelete.Visible = Not blnOnlyOneRecord

            If objItem.MobilePhoneIssued = "Y" Then btnDelete.Attributes.Add("issued", "Y")
        End If

    End Sub


#End Region

#Region "Value Added Grid"
    Protected Sub RefreshValueAdded(Optional ByVal rEditIndex As Integer = -1)
        Dim gvw As GridView = frmMaster.FindControl("gvwValueAdded")
        If rEditIndex = -2 Then rEditIndex = ViewState("valueAdded").Count - 1
        gvw.EditIndex = rEditIndex
        gvw.DataSource = ViewState("valueAdded")
        gvw.DataBind()
    End Sub

    Protected Sub btnValueAddedAddNew_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Call RefreshValueAdded(-2)
    End Sub

    Protected Sub btnValueAddedEdit_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Call RefreshValueAdded(Val(CType(sender, Button).CommandArgument))
    End Sub

    Protected Sub btnValueAddedDelete_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim intRowIndex = Val(CType(sender, Button).CommandArgument)

        Dim objList As List(Of ItemMobilePlanValueAdded) = ViewState("valueAdded")
        objList.RemoveAt(intRowIndex)

        Call RefreshValueAdded()
    End Sub

    Protected Sub SaveValueAdded(ByRef rObjRow As GridViewRow, ByVal rBlnAddNew As Boolean)
        Dim lstCode As DropDownList = CType(rObjRow.FindControl("lstCode"), DropDownList)
        Dim txtStart As TextBox = CType(rObjRow.FindControl("txtStart"), TextBox)
        Dim txtEnd As TextBox = CType(rObjRow.FindControl("txtEnd"), TextBox)

        Dim objList As List(Of ItemMobilePlanValueAdded) = ViewState("valueAdded")
        Dim objValueAdded As ItemMobilePlanValueAdded = IIf(rBlnAddNew, objList(objList.Count - 1), objList(rObjRow.RowIndex))

        objValueAdded.ValueAdded_Code = lstCode.SelectedValue
        objValueAdded.ValueAdded_Desc = lstCode.SelectedItem.Text
        objValueAdded.PeriodStart_Date = txtStart.Text
        objValueAdded.PeriodEnd_Date = txtEnd.Text
        objValueAdded.LastUpdated_By = GeneralManager.GetCurrentUserID
        objValueAdded.LastUpdated_Date = String.Empty

        If rBlnAddNew Then 'add empty item for new record
            objValueAdded.Created_By = GeneralManager.GetCurrentUserID
            objList.Add(New ItemMobilePlanValueAdded())
        End If

        Call RefreshValueAdded()
    End Sub

    Protected Sub btnValueAddedAdd_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim gvw As GridView = frmMaster.FindControl("gvwValueAdded")
        Call SaveValueAdded(gvw.Rows(gvw.EditIndex), True)
    End Sub

    Protected Sub btnValueAddedUpdate_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim gvw As GridView = frmMaster.FindControl("gvwValueAdded")
        Call SaveValueAdded(gvw.Rows(gvw.EditIndex), False)
    End Sub

    Protected Sub btnValueAddedCancel_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Call RefreshValueAdded()
    End Sub

    Protected Sub gvwValueAdded_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs)
        If e.Row.RowType <> DataControlRowType.DataRow Then Exit Sub

        Dim gvw As GridView = CType(sender, GridView)
        Dim intLastRowIndex = gvw.DataSource.Count - 1
        Dim blnLastRow As Boolean = (e.Row.RowIndex = intLastRowIndex)
        Dim blnEditLastRow As Boolean = (gvw.EditIndex = intLastRowIndex)
        Dim blnOnlyOneRecord As Boolean = (gvw.DataSource.Count = 1)

        e.Row.Visible = blnEditLastRow Or Not blnLastRow Or blnOnlyOneRecord

        If e.Row.RowIndex = gvw.EditIndex Then 'current edit row
            e.Row.FindControl("btnAdd").Visible = blnEditLastRow
            e.Row.FindControl("btnUpdate").Visible = Not blnEditLastRow
        Else 'static row
            Dim btnEdit As Button = CType(e.Row.FindControl("btnEdit"), Button)
            Dim btnDelete As Button = CType(e.Row.FindControl("btnDelete"), Button)
            btnEdit.CommandArgument = e.Row.RowIndex.ToString()
            btnEdit.Visible = Not blnOnlyOneRecord
            btnDelete.CommandArgument = e.Row.RowIndex.ToString()
            btnDelete.Visible = Not blnOnlyOneRecord
        End If

    End Sub
#End Region

#Region "Other Events"

    Protected Sub lst_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim lst As DropDownList = CType(sender, DropDownList)

        If frmMaster.CurrentMode = FormViewMode.Edit Then
            Dim txt As HiddenField = CType(lst.Parent.FindControl("txt" & lst.ID), HiddenField)
            If txt Is Nothing Then
                GeneralManager.AddBlankDropDown(lst, lst.SelectedValue)
            Else
                Try
                    GeneralManager.AddBlankDropDown(lst, txt.Value)
                Catch ex As Exception
                    Dim strDesc As String = String.Empty
                    If lst.ID = "lstCompany" Then strDesc = OrgStructManager.GetOrgStruct(txt.Value, Nothing).Short_Name
                    If lst.ID = "lstProvider" Then strDesc = MasterManager.GetMaster(txt.Value, "MASTERMOBILEPROVIDER", Nothing).Description
                    If lst.ID = "lstStatus" Then strDesc = MasterManager.GetMaster(txt.Value, "SYSITEMMOBILEPLANHEADSTATUS", Nothing).Description
                    If lst.ID = "lstDetailStatus" Then strDesc = MasterManager.GetMaster(txt.Value, "SYSITEMMOBILEPLANDETAILSTATUS", Nothing).Description
                    If lst.ID = "lstCode" Then strDesc = MasterManager.GetMaster(txt.Value, "MASTERMOBILEPLANVALUEADD", Nothing).Description
                    lst.Items.Add(New ListItem(strDesc, txt.Value))
                    lst.SelectedIndex = lst.Items.Count - 1
                End Try
            End If

        Else
            GeneralManager.AddBlankDropDown(lst, String.Empty)
        End If

    End Sub

    Protected Overrides Sub OnPreRender(ByVal e As System.EventArgs)
        Dim btnLockMode As Button = CType(frmMaster.FindControl("btnLockMode"), Button)
        If Not btnLockMode Is Nothing Then
            Dim lstGrid As String() = {"gvwDetail", "gvwValueAdded"}
            Dim blnValue As Boolean = btnLockMode.CommandArgument = "View"

            Dim blnAllowEditDetail As Boolean = Not (UserManager.GetIsRestrictedAccess("MPDT003", True))
            Dim blnAllowDeleteDetail As Boolean = Not (UserManager.GetIsRestrictedAccess("MPDT004", True))
            Dim blnAllowEditValueAdded As Boolean = Not (UserManager.GetIsRestrictedAccess("MPVA003", True))
            Dim blnAllowDeleteValueAdded As Boolean = Not (UserManager.GetIsRestrictedAccess("MPVA004", True))

            For Each strGrid As String In lstGrid
                Dim gvw As GridView = CType(frmMaster.FindControl(strGrid), GridView)

                For Each objRow As GridViewRow In gvw.Rows
                    If objRow.RowType = DataControlRowType.DataRow Then
                        Dim btnEditDetail As Button = CType(objRow.FindControl("btnEdit"), Button)
                        Dim btnDeleteDetail As Button = CType(objRow.FindControl("btnDelete"), Button)
                        If Not btnEditDetail Is Nothing And Not btnDeleteDetail Is Nothing Then
                            If strGrid = lstGrid(0) Then
                                Dim isIssued As Boolean = btnDeleteDetail.Attributes("issued") = "Y" 'cannot delete if phone has been issued
                                btnEditDetail.Visible = blnValue And blnAllowEditDetail
                                btnDeleteDetail.Visible = blnValue And blnAllowDeleteDetail And blnAllowDeleteDetail And Not isIssued
                            Else
                                btnEditDetail.Visible = blnValue And blnAllowEditValueAdded
                                btnDeleteDetail.Visible = blnValue And blnAllowDeleteValueAdded
                            End If
                            btnEditDetail.CssClass = IIf(btnEditDetail.Enabled, "cssButton", "cssButtonDisabled")
                            btnDeleteDetail.CssClass = IIf(btnDeleteDetail.Enabled, "cssButton", "cssButtonDisabled")
                        End If
                    End If
                Next
            Next
        End If

        MyBase.OnPreRender(e)
    End Sub
#End Region

#Region "Locking & Timers"

    Protected Sub tmrSessionExpiration_onTick(ByVal sender As System.Object, ByVal e As System.EventArgs)

        '-----------------------------------------------------------------------------------------
        '---  1. This section is triggered when session expiration timer is up.                 ---
        '-----------------------------------------------------------------------------------------

        tmrSessionExpiration.Enabled = False
        popShowSessionExtensionPopup.Hide()
        popShowSessionExpirationPopup.Show(Resources.Message.SessionExpiration, "I")
        Call UnlockRecord()

    End Sub

    Protected Sub tmrSessionExtension_onTick(ByVal sender As System.Object, ByVal e As System.EventArgs)

        '-----------------------------------------------------------------------------------------
        '---  1. This section is triggered when session extension / warning popup timer is up.  ---
        '-----------------------------------------------------------------------------------------

        tmrSessionExtension.Enabled = False
        popShowSessionExtensionPopup.Show(Resources.Message.SessionExtension, "C")

    End Sub

    Protected Sub SessionExpirationOK(ByVal sender As Object, ByVal e As System.EventArgs)

        '---------------------------------------------------------------------------------------------
        '---  1. This section will be triggered when user clicks on OK button (expiration prompt).  ---
        '---------------------------------------------------------------------------------------------

        Call BackToBrowsePage()

    End Sub

    Protected Sub SessionExtensionOK(ByVal sender As Object, ByVal e As System.EventArgs)

        '--------------------------------------------------------------------------------------------
        '---  1. This section will be triggered when user clicks on OK button (extension prompt).  ---
        '--------------------------------------------------------------------------------------------

        Dim txtCompanyCode As HiddenField = CType(frmMaster.FindControl("txtCompanyCode"), HiddenField)
        Dim txtSourceTable As HiddenField = CType(frmMaster.FindControl("txtSourceTable"), HiddenField)
        Dim txtCode As TextBox = CType(frmMaster.FindControl("txtCode"), TextBox)
        Dim objMessage As MessageObject = Nothing

        objMessage = New MessageObject()
        Call LockingManager.ExtendLockRecord(txtCompanyCode.Value, ItemMobilePlanManager.GetItemMobilePlanObjectProperty().Section_ID, txtCode.Text, tmrSessionExpiration, txtStartSessionExpiration, objMessage)

    End Sub

    Private Sub CheckLockedRecord()

        '--------------------------------------------------------------------------------------------
        '---  1. This section checks whether or not record is being locked.                       ---
        '---  2. If not locked, then lock the record now.                                         ---
        '---  3. If locked, check whether was it locked by the same user. if yes then reactivate. ---
        '---  4. If locked by other people then check the expiration, if expire then release.     ---
        '---  5. If locked by other people and not expire, then pop-up a message.                 ---
        '--------------------------------------------------------------------------------------------

        Dim objMessage As MessageObject = Nothing

        Try

            Dim objLocking As Locking = Nothing
            Dim txtCompanyCode As HiddenField = CType(frmMaster.FindControl("txtCompanyCode"), HiddenField)
            Dim txtSourceTable As HiddenField = CType(frmMaster.FindControl("txtSourceTable"), HiddenField)
            Dim txtCode As TextBox = CType(frmMaster.FindControl("txtCode"), TextBox)
            Dim strLockedMessage As String = ""

            Dim strSessionID As String = ItemMobilePlanManager.GetItemMobilePlanObjectProperty().Section_ID
            Dim strRecordID As String = txtCode.Text


            objLocking = LockingManager.GetLocking(strSessionID, strRecordID, objMessage)

            If (objLocking Is Nothing) Then '--- Lock the record
                Call SetEnableLockUnlockButton(True)
                Call LockingManager.LockRecord(txtCompanyCode.Value, strSessionID, txtCode.Text, tmrSessionExpiration, tmrSessionExtension, txtStartSessionExpiration, objMessage)
            Else '--- Reactivate previous locked-record
                If (objLocking.Using_Previous_Session = "Y") Then
                    Call SetEnableLockUnlockButton(True)
                    Call LockingManager.ReactivatePreviousLockRecord(objLocking.Company_Code, objLocking.Section_ID, objLocking.Record_ID, tmrSessionExpiration, tmrSessionExtension, txtStartSessionExpiration, objMessage)
                Else '--- Show locked-record message
                    strLockedMessage = strLockedMessage & Resources.Message.LockLine01 & " " & objLocking.User_Name & " " & Resources.Message.LockLine02 & " " & Format(Convert.ToDateTime(objLocking.Locked_Date), GeneralManager.GetDateTimeReadOnlyFormatConfig)
                    Call ShowPopupMessage(strLockedMessage, "I")
                End If
            End If

        Catch ex As Exception

            Response.Redirect("MessagePage.aspx?msgcode=" & objMessage.MsgCode)

        End Try

    End Sub

    Private Sub UnlockRecord()

        '--------------------------------------------------------------------------------------------
        '---  1. This section unlocks locked-record.                                               ---
        '--------------------------------------------------------------------------------------------

        Dim objMessage As MessageObject = Nothing

        Try

            Dim txtCompanyCode As HiddenField = CType(frmMaster.FindControl("txtCompanyCode"), HiddenField)
            Dim txtSourceTable As HiddenField = CType(frmMaster.FindControl("txtSourceTable"), HiddenField)
            Dim txtCode As TextBox = CType(frmMaster.FindControl("txtCode"), TextBox)

            Call LockingManager.UnlockRecord(txtCompanyCode.Value, ItemMobilePlanManager.GetItemMobilePlanObjectProperty().Section_ID, txtCode.Text, tmrSessionExpiration, tmrSessionExtension, objMessage)
        Catch ex As Exception

            Response.Redirect("MessagePage.aspx?msgcode=" & objMessage.MsgCode)

        End Try

    End Sub

#End Region

#Region "Restricted Objects"

    Private Sub CheckRestriction_InsertMode_Screen()

        Call UserManager.GetIsRestrictedAccess("MPHD002", False)

    End Sub

    Private Sub CheckRestriction_EditMode_Screen()

        Call UserManager.GetIsRestrictedAccess("MPHD003", False)

    End Sub

    Private Sub CheckRestriction_EditMode_LockModeButton()

        Dim btnLockMode As Button = CType(frmMaster.FindControl("btnLockMode"), Button)

        If (UserManager.GetIsRestrictedAccess("MPHD007", True)) Then
            btnLockMode.Visible = False
            btnLockMode.CssClass = "cssButtonDisabledMid"
        End If

    End Sub

    Private Sub CheckRestriction_EditMode_SaveButton()

        Dim btnSave As Button = CType(frmMaster.FindControl("btnSave"), Button)

        If (UserManager.GetIsRestrictedAccess("MPHD005", True)) Then
            btnSave.Visible = False
            btnSave.CssClass = "cssButtonDisabled"
        End If

    End Sub

    Private Sub CheckRestriction_EditMode_SaveNewButton()

        '-----------------------------------------------------------------------------------------
        '---  1. Combination of AddNewMasterButton and SaveMasterButton.                       ---
        '-----------------------------------------------------------------------------------------

        Dim btnSaveNew As Button = CType(frmMaster.FindControl("btnSaveNew"), Button)

        If (UserManager.GetIsRestrictedAccess("MPHD004", True)) Or (UserManager.GetIsRestrictedAccess("MPHD005", True)) Then
            btnSaveNew.Visible = False
            btnSaveNew.CssClass = "cssButtonMidDisabled"
        End If

    End Sub

    Private Sub CheckRestriction_EditMode_DeleteButton()

        Dim btnDelete As Button = CType(frmMaster.FindControl("btnDelete"), Button)

        If (UserManager.GetIsRestrictedAccess("MPHD006", True)) Then
            btnDelete.Visible = False
            btnDelete.CssClass = "cssButtonDisabled"
        End If

    End Sub

    Private Sub CheckRestriction_EditMode_AddNewButton()

        Dim btnAddNew As Button = CType(frmMaster.FindControl("btnAddNew"), Button)

        If (UserManager.GetIsRestrictedAccess("MPHD004", True)) Then
            btnAddNew.Visible = False
            btnAddNew.CssClass = "cssButtonDisabled"
        End If

    End Sub

    Private Sub CheckRestriction_EditMode_AuditButton()

        Dim btnAudit As Button = CType(frmMaster.FindControl("btnAudit"), Button)

        If (UserManager.GetIsRestrictedAccess("MPHD008", True)) Then
            btnAudit.Visible = False
            btnAudit.CssClass = "cssButtonDisabled"
        End If

    End Sub

    Private Sub CheckRestriction_EditMode_PrintButton()

        Dim btnPrint As Button = CType(frmMaster.FindControl("btnPrint"), Button)

        If (UserManager.GetIsRestrictedAccess("MPHD009", True)) Then
            btnPrint.Visible = False
            btnPrint.CssClass = "cssButtonDisabled"
        End If

    End Sub

    Private Sub CheckRestriction_EditMode_DetailScreen()

        frmMaster.FindControl("gvwDetail").Visible = Not (UserManager.GetIsRestrictedAccess("MPDT001", True))

    End Sub

    Private Sub CheckRestriction_EditMode_AddNewDetailButton()

        frmMaster.FindControl("btnDetailAddNew").Visible = Not (UserManager.GetIsRestrictedAccess("MPDT001", True)) And Not (UserManager.GetIsRestrictedAccess("MPDT002", True))

    End Sub

    Private Sub CheckRestriction_EditMode_ValueAddedScreen()

        frmMaster.FindControl("gvwValueAdded").Visible = Not (UserManager.GetIsRestrictedAccess("MPVA001", True))

    End Sub

    Private Sub CheckRestriction_ItemMobilePlanValueAdded()

        frmMaster.FindControl("btnValueAddedAddNew").Visible = Not (UserManager.GetIsRestrictedAccess("MPVA001", True)) And Not (UserManager.GetIsRestrictedAccess("MPVA002", True))

    End Sub

#End Region

End Class

