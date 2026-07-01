

Partial Class HandoverItemEntry
    Inherits BasePage

#Region "Page Standard"
    Dim lsUserList As List(Of User) = Nothing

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
            txtUserID.Value = GeneralManager.GetCurrentUserID
            Dim objMessage As MessageObject = Nothing
            lsUserList = UserManager.GetUserGroups(GeneralManager.GetCurrentUserID, objMessage, "")

            GridInEditMode = False
            If Request.QueryString("id") IsNot Nothing Then
                If (HttpUtility.UrlEncode(Request.QueryString("id")) = Request.QueryString("id")) Then
                    'frmHandoverItem.DefaultMode = FormViewMode.Edit
                    IsInsertForm = False
                    GridInEditMode = False
                    'frmHandoverItem.DataSourceID = "dtsHandoverItem"
                    frmHandoverItem.DataBind()
                Else
                    GeneralManager.RedirectToErrorPage()
                End If
            ElseIf Request.QueryString("rsn") IsNot Nothing Then
                If (HttpUtility.UrlEncode(Request.QueryString("rsn")) = Request.QueryString("rsn")) Then
                    'frmHandoverItem.DefaultMode = FormViewMode.Insert 
                    IsInsertForm = True
                    GridInEditMode = True
                    frmHandoverItem.DataBind()
                Else
                    GeneralManager.RedirectToErrorPage()
                End If
            Else
                GeneralManager.RedirectToErrorPage()
            End If
            'If (frmHandoverItem.DefaultMode = FormViewMode.Edit) And (frmHandoverItem.DataItemCount = 0) Then
            'GeneralManager.RedirectToErrorPage()
            'End If
        End If

    End Sub

    Private Sub SetHandler()
        'If (frmHandoverItem.CurrentMode = FormViewMode.Edit) Then
        If (Not IsInsertForm) Then
            AddHandler popShowSessionExpirationPopup.btnOK_Click, AddressOf SessionExpirationOK
            AddHandler popShowSessionExtensionPopup.btnOK_Click, AddressOf SessionExtensionOK
        End If
    End Sub

    Protected Sub frmHandoverItem_DataBound() Handles frmHandoverItem.DataBound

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
            Dim lblPageTitle As Label = CType(frmHandoverItem.FindControl("lblPageTitle"), Label)
            Dim lblHandoverRefNo As Label = CType(frmHandoverItem.FindControl("lblHandoverRefNo"), Label)
            Dim lblDate As Label = CType(frmHandoverItem.FindControl("lblDate"), Label)
            Dim lblItemDetailsEdit As Label = CType(frmHandoverItem.FindControl("lblItemDetailsEdit"), Label)
            Dim lblStatus As Label = CType(frmHandoverItem.FindControl("lblStatus"), Label)
            Dim lblRequestRefNo As Label = CType(frmHandoverItem.FindControl("lblRequestRefNo"), Label)
            Dim lblItemProvider As Label = CType(frmHandoverItem.FindControl("lblItemProvider"), Label)
            Dim lblEmployeeID As Label = CType(frmHandoverItem.FindControl("lblEmployeeID"), Label)
            Dim lblEmployeeName As Label = CType(frmHandoverItem.FindControl("lblEmployeeName"), Label)
            Dim lblCompany As Label = CType(frmHandoverItem.FindControl("lblCompany"), Label)
            Dim lblDepartment As Label = CType(frmHandoverItem.FindControl("lblDepartment"), Label)
            Dim lblReportingTo As Label = CType(frmHandoverItem.FindControl("lblReportingTo"), Label)
            Dim lblHOD As Label = CType(frmHandoverItem.FindControl("lblHOD"), Label)
            Dim lblItemRequiredDate As Label = CType(frmHandoverItem.FindControl("lblItemRequiredDate"), Label)
            Dim lblPurchaseFormPrintedDate As Label = CType(frmHandoverItem.FindControl("lblPurchaseFormPrintedDate"), Label)
            Dim btnCloseHandoverItem As Button = CType(frmHandoverItem.FindControl("btnCloseHandoverItem"), Button)
            Dim btnViewApprovalHistory As Button = CType(frmHandoverItem.FindControl("btnViewApprovalHistory"), Button)
            Dim btnViewRequest As Button = CType(frmHandoverItem.FindControl("btnViewRequest"), Button)

            '--- Set Language
            If Request.QueryString("rsn") IsNot Nothing Then
                lblPageTitle.Text = Resources.Caption.ScreenProcessRequestEntry
            Else
                lblPageTitle.Text = Resources.Caption.ScreenHandoverItemEntry
            End If
            Page.Title = Resources.Caption.ScreenHandoverItemEntry
            lblRequestRefNo.Text = Resources.Caption.RequestForm
            lblItemProvider.Text = Resources.Caption.ItemProvider
            lblEmployeeID.Text = Resources.Caption.EmployeeID
            lblEmployeeName.Text = Resources.Caption.EmployeeName
            lblCompany.Text = Resources.Caption.CompanyName
            lblDepartment.Text = Resources.Caption.Department
            lblReportingTo.Text = Resources.Caption.ReportingTo
            lblHOD.Text = Resources.Caption.HOD
            lblItemRequiredDate.Text = Resources.Caption.ItemRequiredDate
            lblPurchaseFormPrintedDate.Text = Resources.Caption.PurchaseFormPrintedDate

            btnCloseHandoverItem.Text = Resources.Caption.ButtonClose
            btnViewApprovalHistory.Text = Resources.Caption.ButtonViewRequestFlow
            btnViewRequest.Text = Resources.Caption.ButtonViewRequest

            'If (frmHandoverItem.CurrentMode = FormViewMode.Edit) Then '--- EDIT
            Dim btnSaveHandoverItem As Button = CType(frmHandoverItem.FindControl("btnSaveHandoverItem"), Button)
            Dim btnSaveNewHandoverItem As Button = CType(frmHandoverItem.FindControl("btnSaveNewHandoverItem"), Button)
            Dim btnDeleteHandoverItem As Button = CType(frmHandoverItem.FindControl("btnDeleteHandoverItem"), Button)
            Dim btnAddNewHandoverItem As Button = CType(frmHandoverItem.FindControl("btnAddNewHandoverItem"), Button)
            Dim btnAuditHandoverItem As Button = CType(frmHandoverItem.FindControl("btnAuditHandoverItem"), Button)
            Dim lblDeleteHandoverItemTitle As Label = CType(frmHandoverItem.FindControl("lblDeleteHandoverItemTitle"), Label)
            Dim litDeleteEmployeeConfirmation As Literal = CType(frmHandoverItem.FindControl("litDeleteHandoverItemConfirmation"), Literal)
            Dim btnDeleteHandoverItemOK As Button = CType(frmHandoverItem.FindControl("btnDeleteHandoverItemOK"), Button)
            Dim btnDeleteHandoverItemCancel As Button = CType(frmHandoverItem.FindControl("btnDeleteHandoverItemCancel"), Button)
            Dim btnPrintHandoverForm As Button = CType(frmHandoverItem.FindControl("btnPrintHandoverForm"), Button)

            lblHandoverRefNo.Text = Resources.Caption.HandoverForm
            lblDate.Text = Resources.Caption._Date
            lblItemDetailsEdit.Text = Resources.Caption.ItemDetails
            lblStatus.Text = Resources.Caption.Status
            btnDeleteHandoverItem.Text = Resources.Caption.ButtonDelete
            btnAddNewHandoverItem.Text = Resources.Caption.ButtonAddNew
            btnAuditHandoverItem.Text = Resources.Caption.ButtonAudit

            btnSaveHandoverItem.Text = Resources.Caption.ButtonSave
            btnSaveNewHandoverItem.Text = Resources.Caption.ButtonSaveNew

            lblDeleteHandoverItemTitle.Text = Resources.Caption.Confirmation
            litDeleteEmployeeConfirmation.Text = Resources.Message.DeleteConfirmation
            btnDeleteHandoverItemOK.Text = Resources.Caption.ButtonDelete
            btnDeleteHandoverItemCancel.Text = Resources.Caption.ButtonCancel
            btnPrintHandoverForm.Text = Resources.Caption.ButtonPrintHandoverForm

            Dim btnPrintPurchaseForm As Button = CType(frmHandoverItem.FindControl("btnPrintPurchaseForm"), Button)
            Dim btnUnlockPurchaseForm As Button = CType(frmHandoverItem.FindControl("btnUnlockPurchaseForm"), Button)

            btnPrintPurchaseForm.Text = Resources.Caption.PrintPurchaseForm
            btnUnlockPurchaseForm.Text = Resources.Caption.UnlockPurchaseForm

            'Else '--- NEW

            'Dim btnSaveHandoverItem As Button = CType(frmHandoverItem.FindControl("btnSaveHandoverItem"), Button)
            'Dim btnSaveNewHandoverItem As Button = CType(frmHandoverItem.FindControl("btnSaveNewHandoverItem"), Button)
            'Dim lblChangeItemProviderTitle As Label = CType(frmHandoverItem.FindControl("lblChangeItemProviderTitle"), Label)
            'Dim lblItemDetails As Label = CType(frmHandoverItem.FindControl("lblItemDetails"), Label)
            Dim litChangeItemProviderConfirmation As Literal = CType(frmHandoverItem.FindControl("litChangeItemProviderConfirmation"), Literal)
            Dim btnChangeItemProviderOK As Button = CType(frmHandoverItem.FindControl("btnChangeItemProviderOK"), Button)
            Dim btnChangeItemProviderCancel As Button = CType(frmHandoverItem.FindControl("btnChangeItemProviderCancel"), Button)

            Dim lblMultipleDeleteTitle As Label = CType(frmHandoverItem.FindControl("lblMultipleDeleteTitle"), Label)
            Dim litMultipleDeleteConfirmation As Literal = CType(frmHandoverItem.FindControl("litMultipleDeleteConfirmation"), Literal)
            Dim btnMultipleDeleteOK As Button = CType(frmHandoverItem.FindControl("btnMultipleDeleteOK"), Button)
            Dim btnMultipleDeleteCancel As Button = CType(frmHandoverItem.FindControl("btnMultipleDeleteCancel"), Button)

            'btnSaveHandoverItem.Text = Resources.Caption.ButtonSave
            'btnSaveNewHandoverItem.Text = Resources.Caption.ButtonSaveNew

            'lblChangeItemProviderTitle.Text = Resources.Caption.Confirmation
            'lblItemDetails.Text = Resources.Caption.ItemDetails
            litChangeItemProviderConfirmation.Text = Resources.Message.ChangeItemProviderConfirmation
            btnChangeItemProviderOK.Text = Resources.Caption.ButtonOK
            btnChangeItemProviderCancel.Text = Resources.Caption.ButtonCancel

            lblMultipleDeleteTitle.Text = Resources.Caption.Confirmation
            litMultipleDeleteConfirmation.Text = Resources.Message.MultipleDeleteConfirmation
            btnMultipleDeleteOK.Text = Resources.Caption.ButtonOK
            btnMultipleDeleteCancel.Text = Resources.Caption.ButtonCancel

            'End If
            Dim lblPopupUpdateMobilePhoneNumberTitle As Label = CType(frmHandoverItem.FindControl("lblPopupUpdateMobilePhoneNumberTitle"), Label)
            lblPopupUpdateMobilePhoneNumberTitle.Text = Resources.Caption.Confirmation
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
        '---     Sub btnLockModeUser_Click                                                     ---
        '-----------------------------------------------------------------------------------------

        'If (frmHandoverItem.CurrentMode = FormViewMode.Edit) Then '--- EDIT
        If Not IsInsertForm Then '--- EDIT

            GridInEditMode = IIf(Session("gSessionLogin").LockedSection_ID = "", False, True)

            Call CheckRestriction_EditMode_Screen()
            Call SetEnableLockUnlockButton(GridInEditMode) '--- this sub must be executed before CheckRestriction
            Call CheckRestriction_EditMode_LockModeHandoverItemButton()
            Call CheckRestriction_EditMode_AddNewHandoverItemButton()
            Call CheckRestriction_EditMode_AuditHandoverItemButton()
            Call CheckRestriction_EditMode_PrintPurchaseFormButton()
            Call CheckRestriction_EditMode_UnlockPurchaseFormButton()

            If GridInEditMode Then
                Call CheckLockedRecord()
            End If

        Else '--- NEW
            Call SetEnableLockUnlockButton(GridInEditMode) '--- this sub must be executed before CheckRestriction
            Call CheckRestriction_EditMode_LockModeHandoverItemButton()
        End If
    End Sub

    Private Sub ExecutePageLoad()

        '-----------------------------------------------------------------------------------------
        '---  1. Codes to be executed after page load.                                         ---
        '-----------------------------------------------------------------------------------------


        If Not Page.IsPostBack Then

            'If (frmHandoverItem.CurrentMode = FormViewMode.Edit) Then
            If Not IsInsertForm Then
                '--- EDIT
                GetEmployeeInformation()
                SetViewStateVars()
                BindHandoverItemDetails()
            Else
                '--- NEW
                '--- set popup
                Dim txtRequestSysNo As HiddenField = CType(frmHandoverItem.FindControl("txtRequestSysNo"), HiddenField)
                txtRequestSysNo.Value = Request.QueryString("rsn")
                GetRequestItem()

            End If

        End If

        ShowHideGridColumn()
        CheckRestriction_EditMode_PrintHandoverFormButton()
        CheckRestriction_RaisePRButton()
        CheckRestriction_SubmitforApprovalButton()
        CheckRestriction_bankTokenType()


    End Sub

    Protected Sub Page_PreRender(sender As Object, e As EventArgs) Handles Me.PreRender
        Dim btnSaveHandoverItem As Button = CType(frmHandoverItem.FindControl("btnSaveHandoverItem"), Button)
        Dim btnSaveNewHandoverItem As Button = CType(frmHandoverItem.FindControl("btnSaveNewHandoverItem"), Button)

        If btnSaveHandoverItem IsNot Nothing Then btnSaveHandoverItem.Attributes.Add("onclick", "this.disabled=true; this.className='cssButtonDisabled';" + ClientScript.GetPostBackEventReference(btnSaveHandoverItem, btnSaveHandoverItem.ClientID) + ";")
        'If btnSaveNewHandoverItem IsNot Nothing Then btnSaveNewHandoverItem.Attributes.Add("onclick", "this.disabled=true; this.className='cssButtonMidDisabled';" + ClientScript.GetPostBackEventReference(btnSaveNewHandoverItem, btnSaveNewHandoverItem.ClientID) + ";")

    End Sub
#End Region

#Region "Item Inserting, Updating, Deleting"

    'Protected Sub frmHandoverItem_ItemInserting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewInsertEventArgs) Handles frmHandoverItem.ItemInserting
    '  Dim txtRequestSysNo As HiddenField = CType(frmHandoverItem.FindControl("txtRequestSysNo"), HiddenField)
    '  Dim objMessage As MessageObject = New MessageObject
    '  'Item Validation
    '  If gvwHandoverItemDetails.Rows.Count <= 0 Then
    '    e.Cancel = True
    '    ShowPopupMessage(Resources.Message.HandoverItemRequired, "W")
    '    Exit Sub
    '  End If

    '  For intRow As Integer = 0 To gvwHandoverItemDetails.Rows.Count - 1
    '    Dim txtItemCode As HiddenField = CType(gvwHandoverItemDetails.Rows(intRow).FindControl("txtItemCode"), HiddenField)
    '    Dim txtItemSysNo As HiddenField = CType(gvwHandoverItemDetails.Rows(intRow).FindControl("txtItemSysNo"), HiddenField)
    '    Dim txtMobilePlanSysNo As HiddenField = CType(gvwHandoverItemDetails.Rows(intRow).FindControl("txtMobilePlanSysNo"), HiddenField) 
    '    Dim lstItemDetailStatus As DropDownList = CType(gvwHandoverItemDetails.Rows(intRow).FindControl("lstItemDetailStatus"), DropDownList)

    '    'Check if Item need an asset and has been selected based on the HandoverItemDetailStatus
    '    'Processing and Cancel status doesnt require asset
    '    If (txtItemCode.Value = GeneralManager.GetItemMobilePhone Or _
    '         txtItemCode.Value = GeneralManager.GetItemMobilePlan Or _
    '         txtItemCode.Value = GeneralManager.GetItemCorporateCard Or _
    '         txtItemCode.Value = GeneralManager.GetItemCarPark Or _
    '         txtItemCode.Value = GeneralManager.GetItemBankTokenPhysical) And _
    '         txtItemSysNo.Value = "" And _
    '         lstItemDetailStatus.SelectedValue <> GeneralManager.GetHandoverItemDetailStatusProcessing And _
    '         lstItemDetailStatus.SelectedValue <> GeneralManager.GetHandoverItemDetailStatusPurchasing And _
    '         lstItemDetailStatus.SelectedValue <> GeneralManager.GetHandoverItemDetailStatusCancel Then
    '      e.Cancel = True
    '      ShowPopupMessage(Resources.Message.AssetRequired, "W")
    '      Exit Sub
    '    End If

    '    'Check if the item from this request has been used in other handover
    '    'Check the quantity too
    '    If HandoverItemManager.CheckRequestItemIsHandover(txtRequestSysNo.Value, txtItemCode.Value, objMessage) = True Then
    '      Dim objHandoverItemCheck As HandoverItem = HandoverItemManager.GetHandoverDetailsByRequestItem(txtRequestSysNo.Value, txtItemCode.Value, objMessage)
    '      e.Cancel = True
    '      ShowPopupMessage(Resources.Message.ItemRequestHasBeenHandover.Replace("<UserName>", objHandoverItemCheck.Created_By_Name), "W")
    '      Exit Sub
    '    End If
    '  Next

    '  Dim txtSaveNew As HiddenField = CType(frmHandoverItem.FindControl("txtSaveNew"), HiddenField)

    '  Dim txtEmployeeID As TextBox = CType(frmHandoverItem.FindControl("txtEmployeeID"), TextBox)
    '  Dim txtEmployeeName As TextBox = CType(frmHandoverItem.FindControl("txtEmployeeName"), TextBox)
    '  Dim txtRequestRefNo As TextBox = CType(frmHandoverItem.FindControl("txtRequestRefNo"), TextBox)
    '  Dim lstItemProvider As DropDownList = CType(frmHandoverItem.FindControl("lstItemProvider"), DropDownList)

    '  Dim lstHandoverItemDetails As List(Of HandoverItem) = SaveGridviewItemDetailsData()

    '  txtSaveNew.Value = e.CommandArgument

    '  e.Values("Action") = "INSERT"
    '  e.Values("Request_SysNo") = txtRequestSysNo.Value
    '  e.Values("ItemProvider_Code") = lstItemProvider.SelectedValue
    '  e.Values("ItemProvider_Desc") = lstItemProvider.Items(lstItemProvider.SelectedIndex).ToString
    '  e.Values("Status") = GeneralManager.GetHandoverItemStatusActive
    '  e.Values("HandoverItem_Detail") = lstHandoverItemDetails
    '  e.Values("Employee_ID") = txtEmployeeID.Text
    '  e.Values("Employee_Name") = txtEmployeeName.Text
    '  e.Values("Request_RefNo") = txtRequestRefNo.Text
    '  e.Values("LastUpdated_Date") = Format(Convert.ToDateTime(Now), GeneralManager.GetDateTimeEntryFormatConfig)

    'End Sub

    'Protected Sub frmHandoverItem_ItemUpdating(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewUpdateEventArgs) Handles frmHandoverItem.ItemUpdating

    '  For intRow As Integer = 0 To gvwHandoverItemDetailsEdit.Rows.Count - 1
    '    Dim txtItemCode As HiddenField = CType(gvwHandoverItemDetailsEdit.Rows(intRow).FindControl("txtItemCode"), HiddenField)
    '    Dim txtItemSysNo As HiddenField = CType(gvwHandoverItemDetailsEdit.Rows(intRow).FindControl("txtItemSysNo"), HiddenField)
    '    Dim txtMobilePlanSysNo As HiddenField = CType(gvwHandoverItemDetailsEdit.Rows(intRow).FindControl("txtMobilePlanSysNo"), HiddenField)
    '    Dim lstItemDetailStatus As DropDownList = CType(gvwHandoverItemDetailsEdit.Rows(intRow).FindControl("lstItemDetailStatus"), DropDownList)

    '    If (txtItemCode.Value = GeneralManager.GetItemMobilePhone Or _
    '         txtItemCode.Value = GeneralManager.GetItemMobilePlan Or _
    '         txtItemCode.Value = GeneralManager.GetItemCorporateCard Or _
    '         txtItemCode.Value = GeneralManager.GetItemCarPark Or _
    '         txtItemCode.Value = GeneralManager.GetItemBankTokenPhysical) And _
    '         txtItemSysNo.Value = "" And _
    '         lstItemDetailStatus.SelectedValue <> GeneralManager.GetHandoverItemDetailStatusProcessing And _
    '         lstItemDetailStatus.SelectedValue <> GeneralManager.GetHandoverItemDetailStatusPurchasing And _
    '         lstItemDetailStatus.SelectedValue <> GeneralManager.GetHandoverItemDetailStatusCancel Then
    '      e.Cancel = True
    '      ShowPopupMessage(Resources.Message.AssetRequired, "W")
    '      Exit Sub
    '    End If
    '  Next


    '  Dim txtSaveNew As HiddenField = CType(frmHandoverItem.FindControl("txtSaveNew"), HiddenField)

    '  txtSaveNew.Value = e.CommandArgument

    '  Dim lstHandoverItemDetails As List(Of HandoverItem) = SaveGridviewItemDetailsData()
    '  Dim objHandoverItem As HandoverItem = Nothing
    '  Dim blnNoStatusFound As Boolean = False
    '  Dim blnRequiredApproval As Boolean = False

    '  For Each objItem In lstHandoverItemDetails
    '    If objItem.ItemDetail_Status = GeneralManager.GetHandoverItemDetailStatusPendingCollection Or
    '        objItem.ItemDetail_Status = GeneralManager.GetHandoverItemDetailStatusProcessing Or
    '         objItem.ItemDetail_Status = GeneralManager.GetHandoverItemDetailStatusPurchasing Or
    '         objItem.ItemDetail_Status = GeneralManager.GetHandoverItemDetailStatusIssued Then
    '      blnNoStatusFound = True
    '    End If
    '  Next

    '  e.NewValues("Action") = "UPDATE"
    '  e.NewValues("HandoverItem_Detail") = lstHandoverItemDetails
    '  e.NewValues("LastUpdated_Date") = Format(Convert.ToDateTime(Now), GeneralManager.GetDateTimeEntryFormatConfig)
    '  If blnNoStatusFound Then
    '    e.NewValues("Status") = GeneralManager.GetHandoverItemStatusActive
    '  Else
    '    e.NewValues("Status") = GeneralManager.GetHandoverItemStatusClosed
    '  End If

    'End Sub

    'Protected Sub frmHandoverItem_ItemDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewDeleteEventArgs) Handles frmHandoverItem.ItemDeleting

    '  Dim txtCompanyCode As HiddenField = CType(frmHandoverItem.FindControl("txtCompanyCode"), HiddenField)
    '  Dim txtHandoverSysNo As HiddenField = CType(frmHandoverItem.FindControl("txtHandoverSysNo"), HiddenField)
    '  Dim txtHandoverRefNo As TextBox = CType(frmHandoverItem.FindControl("txtHandoverRefNo"), TextBox)
    '  Dim txtRequestSysNo As HiddenField = CType(frmHandoverItem.FindControl("txtRequestSysNo"), HiddenField)
    '  Dim txtSectionID As HiddenField = CType(frmHandoverItem.FindControl("txtSectionID"), HiddenField)
    '  Dim txtRequestRefNo As TextBox = CType(frmHandoverItem.FindControl("txtRequestRefNo"), TextBox)
    '  Dim txtItemProviderCode As HiddenField = CType(frmHandoverItem.FindControl("txtItemProviderCode"), HiddenField)
    '  Dim txtItemProvider As TextBox = CType(frmHandoverItem.FindControl("txtItemProvider"), TextBox)
    '  Dim txtEmployeeID As TextBox = CType(frmHandoverItem.FindControl("txtEmployeeID"), TextBox)
    '  Dim txtEmployeeName As TextBox = CType(frmHandoverItem.FindControl("txtEmployeeName"), TextBox)
    '  Dim txtCreationDate As TextBox = CType(frmHandoverItem.FindControl("txtCreationDate"), TextBox)
    '  Dim lstHandoverItemDetails As List(Of HandoverItem) = SaveGridviewItemDetailsData()

    '  e.Keys("Company_Code") = txtCompanyCode.Value
    '  e.Keys("Handover_SysNo") = txtHandoverSysNo.Value
    '  e.Keys("Handover_RefNo") = txtHandoverRefNo.Text
    '  e.Keys("Request_SysNo") = txtRequestSysNo.Value
    '  e.Keys("Status") = GeneralManager.GetHandoverItemStatusInactive
    '  e.Keys("Section_ID") = txtSectionID.Value
    '  e.Keys("Employee_ID") = txtEmployeeID.Text
    '  e.Keys("Employee_Name") = txtEmployeeName.Text
    '  e.Keys("Request_RefNo") = txtRequestRefNo.Text
    '  e.Keys("ItemProvider_Code") = txtItemProviderCode.Value
    '  e.Keys("ItemProvider_Desc") = txtItemProvider.Text
    '  e.Keys("LastUpdated_Date") = txtCreationDate.Text

    '  e.Keys("HandoverItem_Detail") = lstHandoverItemDetails

    'End Sub

#End Region

#Region "Item Inserted, Updated, Deleted"

    'Protected Sub frmHandoverItem_ItemInserted(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewInsertedEventArgs) Handles frmHandoverItem.ItemInserted

    '  GeneralManager.PreservedInsertedData(frmHandoverItem, e)

    'End Sub

    'Protected Sub frmHandoverItem_ItemUpdated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewUpdatedEventArgs) Handles frmHandoverItem.ItemUpdated

    '  GeneralManager.PreservedUpdatedData(frmHandoverItem, e)
    'End Sub

    'Protected Sub dtsHandoverItem_Inserted(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsHandoverItem.Inserted

    '  If (e.ReturnValue.MsgCode = "") Then '--- Check For Error

    '    'Popup Handover Form
    '    Dim txtHandoverSysNo As HiddenField = CType(frmHandoverItem.FindControl("txtHandoverSysNo"), HiddenField)
    '    Dim txtItemProviderCode As HiddenField = CType(frmHandoverItem.FindControl("txtItemProviderCode"), HiddenField)
    '    Dim txtCanPrint As HiddenField = CType(frmHandoverItem.FindControl("txtCanPrint"), HiddenField)
    '    Dim lstItemProvider As DropDownList = CType(frmHandoverItem.FindControl("lstItemProvider"), DropDownList)
    '    txtHandoverSysNo.Value = e.ReturnValue.ReturnKey
    '    txtItemProviderCode.Value = lstItemProvider.SelectedValue


    '    If (e.ReturnValue.MsgNumber = "1") Then
    '      btnPrintHandoverForm_Click(Me, Nothing)
    '    ElseIf (e.ReturnValue.MsgNumber = "2") And txtItemProviderCode.Value = GeneralManager.GetItemProviderITCode And GeneralManager.GetPurchaseRequestAutoPreview = GeneralManager.GetYesCode Then
    '      PrintPurchaseForm_show()
    '    End If

    '    Dim txtSaveNew As HiddenField = CType(frmHandoverItem.FindControl("txtSaveNew"), HiddenField)
    '    If (txtSaveNew.Value = "SaveNew") Then
    '      Response.AddHeader("REFRESH", "2;URL=HandoverItemEntry.aspx")
    '      Call btnAddNewHandoverItem_Click()
    '    Else
    '      Response.AddHeader("REFRESH", "1;URL=HandoverItemEntry.aspx?id=" & txtHandoverSysNo.Value)
    '      'Call BackToBrowsePage()
    '      'BindHandoverItemDetails()
    '    End If

    '  Else
    '    If (e.ReturnValue.MsgType = "W") Then '--- Duplication of Record
    '      Call ShowPopupMessage(Resources.Message.ResourceManager.GetString(e.ReturnValue.MsgCode), e.ReturnValue.MsgType)
    '    Else '--- Other Errors
    '      Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(e.ReturnValue.MsgCode), e.ReturnValue.MsgType)
    '    End If
    '  End If

    'End Sub

    'Protected Sub dtsHandoverItem_Updated(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsHandoverItem.Updated

    '  If (e.ReturnValue.MsgCode = "") Then '--- Check For Error      
    '    Dim txtSaveNew As HiddenField = CType(frmHandoverItem.FindControl("txtSaveNew"), HiddenField)

    '    If (e.ReturnValue.MsgNumber = "1") Then
    '      btnPrintHandoverForm_Click(Me, Nothing)
    '    ElseIf (e.ReturnValue.MsgNumber = "2") And UserManager.GetIsRestrictedAccess("IHHD006", True) And GeneralManager.GetPurchaseRequestAutoPreview = GeneralManager.GetYesCode Then
    '      PrintPurchaseForm_show()
    '    End If

    '    If (HttpUtility.UrlEncode(Request.QueryString("s")) = Request.QueryString("s")) And Request.QueryString("s") IsNot Nothing Then
    '      Response.Redirect("ExitClearanceEntry.aspx?id=" & Request.QueryString("s"))
    '    ElseIf (txtSaveNew.Value = "SaveNew") Then
    '      Response.AddHeader("REFRESH", "2;URL=HandoverItemEntry.aspx")
    '      Call btnAddNewHandoverItem_Click()
    '    Else
    '      Response.AddHeader("REFRESH", "1;URL=HandoverItemEntry.aspx?id=" & e.ReturnValue.ReturnKey)
    '      Call UnlockRecord()

    '      'Dim updMain As UpdatePanel = CType(frmHandoverItem.FindControl("updMain"), UpdatePanel)
    '      'updMain.Update()

    '      'BindHandoverItemDetails()
    '    End If
    '  Else
    '    Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(e.ReturnValue.MsgCode), e.ReturnValue.MsgType)
    '  End If

    'End Sub

    'Protected Sub dtsHandoverItem_Deleted(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsHandoverItem.Deleted

    '  If (e.ReturnValue.MsgCode = "") Then '--- Check For Error      
    '    Call BackToBrowsePage()
    '  Else
    '    Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(e.ReturnValue.MsgCode), e.ReturnValue.MsgType)
    '  End If

    'End Sub

    Protected Sub dtsHandoverItem_Selected(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsHandoverItem.Selected
        If e.OutputParameters("rObjMessage").MsgCode = "NoDataIsRetrieved" Then
            GeneralManager.RedirectToErrorPage()
        ElseIf (e.OutputParameters("rObjMessage").MsgCode <> "") Then '--- Check For Error
            Response.Redirect("MessagePage.aspx?msgcode=" & e.OutputParameters("rObjMessage").MsgCode)
        End If

    End Sub

#End Region

#Region "Button Action"
    Protected Sub btnCloseHandoverItem_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        GridInEditMode = False
        Call BackToBrowsePage()
    End Sub

    Protected Sub btnAddNewHandoverItem_Click()
        Response.Redirect("HandoverItemEntry.aspx")
    End Sub

    Protected Sub btnLockModeHandoverItem_Click()

        Dim btnLockModeHandoverItem As Button = CType(frmHandoverItem.FindControl("btnLockModeHandoverItem"), Button)

        If (btnLockModeHandoverItem.CommandArgument = "View") Then
            GridInEditMode = False
            SetViewStateVars()
            Call SetEnableLockUnlockButton(False)
            Call UnlockRecord()
            Call CheckRestriction_EditMode_AddNewHandoverItemButton()
            Call CheckRestriction_EditMode_AuditHandoverItemButton()
            Call CheckRestriction_EditMode_PrintHandoverFormButton()
            Call CheckRestriction_EditMode_PrintPurchaseFormButton()
            Call CheckRestriction_EditMode_UnlockPurchaseFormButton()
            Call CheckRestriction_RaisePRButton()
        Else
            GridInEditMode = True
            Call CheckLockedRecord()
            Call CheckRestriction_EditMode_SaveHandoverItemButton()
            Call CheckRestriction_EditMode_SaveNewHandoverItemButton()
            Call CheckRestriction_EditMode_DeleteHandoverItemButton()
        End If
        BindHandoverItemDetails()

    End Sub

    Protected Sub btnAuditHandoverItem_Click()

        Dim txtHandoverSysNo As HiddenField = CType(frmHandoverItem.FindControl("txtHandoverSysNo"), HiddenField)
        Response.Redirect("HandoverItemAudit.aspx?id=" & txtHandoverSysNo.Value)

    End Sub

    Protected Sub btnPrintHandoverForm_Click(ByVal sender As Object, ByVal e As System.EventArgs)

        Dim txtHandoverSysNo As HiddenField = CType(frmHandoverItem.FindControl("txtHandoverSysNo"), HiddenField)
        Dim txtItemProviderCode As HiddenField = CType(frmHandoverItem.FindControl("txtItemProviderCode"), HiddenField)
        Dim txtRequestSysNo As HiddenField = CType(frmHandoverItem.FindControl("txtRequestSysNo"), HiddenField)

        'Dim strScript As String = "<script language='javascript'>" & vbCrLf & "window.open('CrystalReportView.aspx?id=HANDOVERITEM_FORM" & "&para1=" & txtHandoverSysNo.Value.Trim & "&para2=" & GeneralManager.GetItemMobilePhone & "&para3=" & GeneralManager.GetItemProviderHRCode & "&RequestSysNo=" & txtRequestSysNo.Value & "','Report','width=790, height=485, scrollbars=yes, menubar=no, toolbar=no, statusbar=no, resizable=yes');" & vbCrLf & "</script>" & vbCrLf
        Dim strScript As String = "window.open('CrystalReportView.aspx?id=HANDOVERITEM_FORM" & "&para1=" & txtHandoverSysNo.Value.Trim & "&para2=" & GeneralManager.GetItemMobilePhone & "&para3=" & GeneralManager.GetItemProviderHRCode & "&RequestSysNo=" & txtRequestSysNo.Value & "','Report','width=790, height=485, scrollbars=yes, menubar=no, toolbar=no, statusbar=no, resizable=yes');" & vbCrLf


        'ClientScript.RegisterStartupScript(Me.GetType, "Report", strScript)
        ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "Report", strScript, True)
    End Sub

    Protected Sub btnPrintPurchaseForm_Click(sender As Object, e As EventArgs)
        'If Not CheckPurchasing() Then Exit Sub
        If Not CheckItemStatus({GeneralManager.GetHandoverItemDetailStatusPurchasing}.ToList()) Then
            ShowPopupMessage(Resources.Message.PurchaseFormItemInvalid, "W")
            Exit Sub
        End If

        CheckLockedRecord()

        PrintPurchaseForm_show()

        frmHandoverItem.DataBind()
        GetEmployeeInformation()
        BindHandoverItemDetails()
    End Sub
    Protected Sub btnViewRequest_Click()
        Dim txtRequestSysNo As HiddenField = CType(frmHandoverItem.FindControl("txtRequestSysNo"), HiddenField)
        Dim txtEmployeeID As TextBox = CType(frmHandoverItem.FindControl("txtEmployeeID"), TextBox)
        Dim btnViewRequest As Button = CType(frmHandoverItem.FindControl("btnViewRequest"), Button)
        Dim strScript As String = ""
        strScript = "window.open("
        strScript = strScript & "'RequestItemEntry.aspx?"
        strScript = strScript & "id=" & txtRequestSysNo.Value & "&"
        strScript = strScript & "eid=" & txtEmployeeID.Text & "&"
        strScript = strScript & "sb=false',"
        strScript = strScript & "'Details',"
        strScript = strScript & "'width=800px,"
        strScript = strScript & "height=600px,"
        strScript = strScript & "scrollbars=yes, menubar=no, toolbar=no, statusbar=no, resizable=yes, location=no,"
        strScript = strScript & "left=100px,"
        strScript = strScript & "top=100px');"

        btnViewRequest.Attributes.Add("onClick", strScript)
        ScriptManager.RegisterClientScriptBlock(Me.Page, Page.GetType, "ViewRequest", strScript, True)

    End Sub

    Protected Sub btnViewHistory_Click()
        Dim txtRequestSysNo As HiddenField = CType(frmHandoverItem.FindControl("txtRequestSysNo"), HiddenField)

        Dim btnViewApprovalHistory As Button = CType(frmHandoverItem.FindControl("btnViewApprovalHistory"), Button)
        Dim strScript As String = ""
        strScript = "window.open("
        strScript = strScript & "'popup_pages/ApprovalHistoryList.aspx?"
        strScript = strScript & "id=" & txtRequestSysNo.Value & "',"
        strScript = strScript & "'Details',"
        strScript = strScript & "'width=800px,"
        strScript = strScript & "height=600px,"
        strScript = strScript & "scrollbars=yes, menubar=no, toolbar=no, statusbar=no, resizable=yes, location=no,"
        strScript = strScript & "left=100px,"
        strScript = strScript & "top=100px');"

        btnViewApprovalHistory.Attributes.Add("onClick", strScript)
        ScriptManager.RegisterClientScriptBlock(Me.Page, Me.GetType, "ViewHistory", strScript, True)

    End Sub

    Protected Sub PrintPurchaseForm_show()
        Dim txtHandoverSysNo As HiddenField = CType(frmHandoverItem.FindControl("txtHandoverSysNo"), HiddenField)
        Dim txtRequestSysNo As HiddenField = CType(frmHandoverItem.FindControl("txtRequestSysNo"), HiddenField)

        Dim strScript As String = "window.open('CrystalReportView.aspx?id=PURCHASE_FORM" & "&para1=" & txtHandoverSysNo.Value.Trim & "&RequestSysNo=" & txtRequestSysNo.Value & "','Report','width=790, height=485, scrollbars=yes, menubar=no, toolbar=no, statusbar=no, resizable=yes');" & vbCrLf

        HandoverItemManager.UpdateHandoverPurchaseFormStatus(txtHandoverSysNo.Value, True)

        ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "Report", strScript, True)
    End Sub


    Protected Sub btnUnlockPurchaseForm_Click(sender As Object, e As EventArgs)
        'If Not CheckPurchasing() Then Exit Sub
        If Not CheckItemStatus({GeneralManager.GetHandoverItemDetailStatusPurchasing}.ToList()) Then
            ShowPopupMessage(Resources.Message.PurchaseFormItemInvalid, "W")
            Exit Sub
        End If

        CheckLockedRecord()

        Dim txtHandoverSysNo As HiddenField = CType(frmHandoverItem.FindControl("txtHandoverSysNo"), HiddenField)

        HandoverItemManager.UpdateHandoverPurchaseFormStatus(txtHandoverSysNo.Value, False)

        frmHandoverItem.DataBind()
        GetEmployeeInformation()
        BindHandoverItemDetails()
    End Sub

    Protected Sub btnAddNewItemDetails_Click(ByVal sender As Object, ByVal e As System.EventArgs)

        Dim lstHandoverItemDetails As List(Of HandoverItem) = SaveGridviewItemDetailsData()

        'Insert new item / row
        Dim objHandoverItem As New HandoverItem
        objHandoverItem.Sequence = lstHandoverItemDetails.Count + 1
        objHandoverItem.Quantity = 1
        lstHandoverItemDetails.Add(objHandoverItem)

        ViewState("lstHandoverItemDetails") = lstHandoverItemDetails
        BindHandoverItemDetails()
    End Sub

    Protected Sub btnMultipleDeleteItem_Click()

        '-----------------------------------------------------------------------------------------
        '---  1. Check if there is any record being selected.                                  ---
        '---  2. If there is, prompt for confirmation.                                         ---
        '---  3. If there isn't, prompt to select at least one record.                         ---
        '-----------------------------------------------------------------------------------------

        Dim blnDeleteSelected As Boolean = False
        Dim mpeMultipleDeleteConfirmation As AjaxControlToolkit.ModalPopupExtender = CType(frmHandoverItem.FindControl("mpeMultipleDeleteConfirmation"), AjaxControlToolkit.ModalPopupExtender)

        For intRow = 0 To gvwHandoverItemDetails.Rows.Count - 1
            Dim chkDeleteSelected As CheckBox = CType(gvwHandoverItemDetails.Rows(intRow).FindControl("chkDeleteSelected"), CheckBox)
            If chkDeleteSelected.Checked = True Then
                blnDeleteSelected = True
                Exit For
            End If
        Next

        If Not blnDeleteSelected Then
            ShowPopupMessage(Resources.Message.SelectOneRecord.Replace("(action)", "delete"), "W")
        Else
            mpeMultipleDeleteConfirmation.Show()
        End If

    End Sub

    Protected Sub btnMultipleDeleteOK_Click(ByVal sender As Object, ByVal e As System.EventArgs)

        Dim lstHandoverItemDetails As List(Of HandoverItem) = SaveGridviewItemDetailsData()
        Dim objHandoverItem As HandoverItem = Nothing
        Dim intDeletedCount As Integer = 0

        'Delete selected rows
        For intRow As Integer = 0 To gvwHandoverItemDetails.Rows.Count - 1
            Dim chkDeleteSelected As CheckBox = CType(gvwHandoverItemDetails.Rows(intRow).FindControl("chkDeleteSelected"), CheckBox)

            If chkDeleteSelected.Checked = True Then
                lstHandoverItemDetails.RemoveAt(intRow - intDeletedCount)
                intDeletedCount += 1
            End If
        Next

        'Re-assign Sequence
        For intRow As Integer = 0 To lstHandoverItemDetails.Count - 1
            objHandoverItem = lstHandoverItemDetails.Item(intRow)
            objHandoverItem.Sequence = intRow + 1
        Next

        ViewState("lstHandoverItemDetails") = lstHandoverItemDetails
        BindHandoverItemDetails()

    End Sub

    Protected Sub btnChangeItemProviderOK_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        GetRequestItemDetails()
    End Sub

    Protected Sub btnChangeItemProviderCancel_Click(ByVal sender As Object, ByVal e As System.EventArgs)

        Dim lstItemProvider As DropDownList = CType(frmHandoverItem.FindControl("lstItemProvider"), DropDownList)
        lstItemProvider.SelectedValue = ViewState("ItemProvider")

    End Sub

    Protected Sub btnSaveHandoverItem_Click(ByVal sender As Object, ByVal e As System.EventArgs)




        Dim txtHandoverSysNo As HiddenField = CType(frmHandoverItem.FindControl("txtHandoverSysNo"), HiddenField)
        Dim txtRequestSysNo As HiddenField = CType(frmHandoverItem.FindControl("txtRequestSysNo"), HiddenField)
        Dim txtItemRequiredDate As TextBox = frmHandoverItem.FindControl("txtItemRequiredDate")
        Dim objMessage As MessageObject = New MessageObject
        Dim strMobilePlanSysNo As String = ""
        Dim strMobilePhoneNumber As String = ""
        'Item Validation
        If gvwHandoverItemDetails.Rows.Count <= 0 Then
            ShowPopupMessage(Resources.Message.HandoverItemRequired, "W")
            Exit Sub
        End If

        Dim intCurrPage As Integer = gvwHandoverItemDetails.PageIndex
        For intPage As Integer = 0 To gvwHandoverItemDetails.PageCount - 1
            gvwHandoverItemDetails.SetPageIndex(intPage)

            For intRow As Integer = 0 To gvwHandoverItemDetails.Rows.Count - 1
                Dim txtItemCode As HiddenField = CType(gvwHandoverItemDetails.Rows(intRow).FindControl("txtItemCode"), HiddenField)
                Dim txtItemSysNo As HiddenField = CType(gvwHandoverItemDetails.Rows(intRow).FindControl("txtItemSysNo"), HiddenField)
                Dim txtMobilePlanSysNo As HiddenField = CType(gvwHandoverItemDetails.Rows(intRow).FindControl("txtMobilePlanSysNo"), HiddenField)
                Dim lstItemDetailStatus As DropDownList = CType(gvwHandoverItemDetails.Rows(intRow).FindControl("lstItemDetailStatus"), DropDownList)
                Dim txtitemLocation As TextBox = CType(gvwHandoverItemDetails.Rows(intRow).FindControl("txtitemLocation"), TextBox)
                Dim pnlItemLocation As Panel = CType(gvwHandoverItemDetails.Rows(intRow).FindControl("pnlItemLocation"), Panel)

                'Dim lstHandoverItemDetails = CType(ViewState("lstHandoverItemDetails"), List(Of HandoverItem))

                If String.IsNullOrEmpty(lstItemDetailStatus.SelectedValue) Then
                    ShowPopupMessage(Resources.Message.MessageSelectItemStatus, "W")
                    Exit Sub
                End If
                'Check if Item need an asset and has been selected based on the HandoverItemDetailStatus
                'Issued status require asset
                If (txtItemCode.Value = GeneralManager.GetItemMobilePhone Or
             txtItemCode.Value = GeneralManager.GetItemMobilePlan Or
             txtItemCode.Value = GeneralManager.GetItemCorporateCard Or
             txtItemCode.Value = GeneralManager.GetItemCarPark Or
             txtItemCode.Value = GeneralManager.GetItemBankTokenPhysical) And
             txtItemSysNo.Value = "" And
             lstItemDetailStatus.SelectedValue = GeneralManager.GetHandoverItemDetailStatusIssued Then
                    ShowPopupMessage(Resources.Message.AssetRequired, "W")
                    Exit Sub

                End If

                'Check if the item from this request has been used in other handover
                'Check the quantity too
                If IsInsertForm Then
                    If HandoverItemManager.CheckRequestItemIsHandover(txtRequestSysNo.Value, txtItemCode.Value, objMessage) = True Then
                        Dim objHandoverItemCheck As HandoverItem = HandoverItemManager.GetHandoverDetailsByRequestItem(txtRequestSysNo.Value, txtItemCode.Value, objMessage)
                        ShowPopupMessage(Resources.Message.ItemRequestHasBeenHandover.Replace("<UserName>", objHandoverItemCheck.Created_By_Name), "W")
                        Exit Sub
                    End If
                End If

                If txtItemCode.Value = GeneralManager.GetItemMobilePlan And lstItemDetailStatus.SelectedValue = GeneralManager.GetHandoverItemDetailStatusIssued Then
                    'Issuing Mobile Plan for employee. Need to confirm if this Phone Number will be registered under employee details
                    strMobilePlanSysNo = txtItemSysNo.Value

                    Dim objMobilePlan As ItemMobilePlan = ItemMobilePlanManager.GetItemMobilePlan(ItemMobilePlanManager.GetItemMobilePlanCodeBySysNo(strMobilePlanSysNo, objMessage), objMessage)
                    strMobilePhoneNumber = objMobilePlan.Phone_Number
                End If

                If (pnlItemLocation.Visible = True) And String.IsNullOrEmpty(txtitemLocation.Text.Trim()) Then
                    ShowPopupMessage("Please input the Item Location", "W")
                    Exit Sub
                End If


            Next
        Next
        gvwHandoverItemDetails.SetPageIndex(intCurrPage)

        Dim txtSaveNew As HiddenField = CType(frmHandoverItem.FindControl("txtSaveNew"), HiddenField)
        Dim txtEmployeeID As TextBox = CType(frmHandoverItem.FindControl("txtEmployeeID"), TextBox)
        Dim txtEmployeeName As TextBox = CType(frmHandoverItem.FindControl("txtEmployeeName"), TextBox)
        Dim txtRequestRefNo As TextBox = CType(frmHandoverItem.FindControl("txtRequestRefNo"), TextBox)
        Dim lstItemProvider As DropDownList = CType(frmHandoverItem.FindControl("lstItemProvider"), DropDownList)
        Dim txtItemProviderCode As HiddenField = CType(frmHandoverItem.FindControl("txtItemProviderCode"), HiddenField)

        txtItemProviderCode.Value = lstItemProvider.SelectedValue

        Dim lstHandoverItemDetails As New List(Of HandoverItem)
        For intIndex = 0 To gvwHandoverItemDetails.PageCount - 1
            gvwHandoverItemDetails.SetPageIndex(intIndex)
            lstHandoverItemDetails.AddRange(SaveGridviewItemDetailsData())
        Next
        gvwHandoverItemDetails.SetPageIndex(intCurrPage)

        Dim objHandoverItem As HandoverItem = Nothing
        'txtSaveNew.Value = e.CommandArgument
        If IsInsertForm Then
            objHandoverItem = New HandoverItem()
            objHandoverItem.Action = "INSERT"
            objHandoverItem.Request_SysNo = txtRequestSysNo.Value
            objHandoverItem.ItemProvider_Code = lstItemProvider.SelectedValue
            objHandoverItem.ItemProvider_Desc = lstItemProvider.Items(lstItemProvider.SelectedIndex).ToString
            objHandoverItem.Status = GeneralManager.GetHandoverItemStatusActive
            objHandoverItem.Employee_ID = txtEmployeeID.Text
            objHandoverItem.Employee_Name = txtEmployeeName.Text
            objHandoverItem.Request_RefNo = txtRequestRefNo.Text
            objHandoverItem.ItemRequired_Date = txtItemRequiredDate.Text

        Else
            objHandoverItem = HandoverItemManager.GetHandoverItem(Request.QueryString("id"), objMessage)
            objHandoverItem.ItemRequired_Date = txtItemRequiredDate.Text
            objHandoverItem.Action = "UPDATE"
            Dim blnActiveStatus As Boolean = False
            For Each objItem In lstHandoverItemDetails
                ''objItem.ItemDetail_Status = "G" Orcr19:003
                If objItem.ItemDetail_Status = GeneralManager.GetHandoverItemDetailStatusPendingCollection Or
          objItem.ItemDetail_Status = GeneralManager.GetHandoverItemDetailStatusProcessing Or
           objItem.ItemDetail_Status = GeneralManager.GetHandoverItemDetailStatusPurchasing Or
           objItem.ItemDetail_Status = GeneralManager.GetHandoverItemDetailStatusIssued Or
                    objItem.ItemDetail_Status = GeneralManager.GetHandoverItemDetailStatusPendingPRReview Then
                    blnActiveStatus = blnActiveStatus Or True
                End If
            Next
            If blnActiveStatus Then
                objHandoverItem.Status = GeneralManager.GetHandoverItemStatusActive
            Else
                objHandoverItem.Status = GeneralManager.GetHandoverItemStatusClosed
            End If
        End If
        objHandoverItem.HandoverItem_Detail = lstHandoverItemDetails
        objHandoverItem.LastUpdated_Date = Format(Convert.ToDateTime(Now), GeneralManager.GetDateTimeEntryFormatConfig)
        objMessage = HandoverItemManager.InsertUpdateHandoverItem(objHandoverItem)

        If (objMessage.MsgCode = "") Then '--- Check For Error 


            IsInsertForm = False
            txtHandoverSysNo.Value = objMessage.ReturnKey 'important
            btnLockModeHandoverItem_Click()

            If (objMessage.MsgNumber = "1") Then
                btnPrintHandoverForm_Click(Me, Nothing)
            ElseIf (objMessage.MsgNumber = "2") And Not UserManager.GetIsRestrictedAccess("IHHD006", True) And GeneralManager.GetPurchaseRequestAutoPreview = GeneralManager.GetYesCode Then
                PrintPurchaseForm_show()
            End If
            If strMobilePlanSysNo <> "" Then

                Dim litUpdateMobilePhoneNumber As Literal = CType(frmHandoverItem.FindControl("litUpdateMobilePhoneNumber"), Literal)
                litUpdateMobilePhoneNumber.Text = Resources.Message.UpdateMobilePhoneNumberConfirmation.Replace("<MobilePhoneNumber>", strMobilePhoneNumber)
                Dim txtMobilePhoneNumberConfirmation As HiddenField = CType(frmHandoverItem.FindControl("txtMobilePhoneNumberConfirmation"), HiddenField)
                txtMobilePhoneNumberConfirmation.Value = strMobilePhoneNumber
                Dim mpeUpdateMobilePhoneNumber As AjaxControlToolkit.ModalPopupExtender = CType(frmHandoverItem.FindControl("mpeUpdateMobilePhoneNumber"), AjaxControlToolkit.ModalPopupExtender)
                mpeUpdateMobilePhoneNumber.Show()
            End If
            If (HttpUtility.UrlEncode(Request.QueryString("s")) = Request.QueryString("s")) And Request.QueryString("s") IsNot Nothing Then
                Response.Redirect("ExitClearanceEntry.aspx?id=" & Request.QueryString("s"))
            ElseIf (txtSaveNew.Value = "SaveNew") Then
                'Response.AddHeader("REFRESH", "2;URL=HandoverItemEntry.aspx")
                Call btnAddNewHandoverItem_Click()
            Else
                'to refresh page with newly generated HandoverNo in INSERT mode only
                If objHandoverItem.Action = "INSERT" Then Response.AddHeader("REFRESH", "1;URL=HandoverItemEntry.aspx?id=" & objMessage.ReturnKey)

            End If

        Else
            Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(objMessage.MsgCode), objMessage.MsgType)
        End If


    End Sub

    Protected Sub btnUpdateMobilePhoneNumberOK_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim txtEmployeeID As TextBox = CType(frmHandoverItem.FindControl("txtEmployeeID"), TextBox)
        Dim txtMobilePhoneNumberConfirmation As HiddenField = CType(frmHandoverItem.FindControl("txtMobilePhoneNumberConfirmation"), HiddenField)

        EmployeeManager.UpdateEmployeeMobilePhoneNumber(txtEmployeeID.Text, txtMobilePhoneNumberConfirmation.Value)
    End Sub

    Protected Sub btnSaveNewHandoverItem_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        btnSaveHandoverItem_Click(sender, e)
    End Sub
    Protected Sub btnDeleteHandoverItem_Click(ByVal sender As Object, ByVal e As System.EventArgs)

        Dim txtCompanyCode As HiddenField = CType(frmHandoverItem.FindControl("txtCompanyCode"), HiddenField)
        Dim txtHandoverSysNo As HiddenField = CType(frmHandoverItem.FindControl("txtHandoverSysNo"), HiddenField)
        Dim txtHandoverRefNo As TextBox = CType(frmHandoverItem.FindControl("txtHandoverRefNo"), TextBox)
        Dim txtRequestSysNo As HiddenField = CType(frmHandoverItem.FindControl("txtRequestSysNo"), HiddenField)
        Dim txtSectionID As HiddenField = CType(frmHandoverItem.FindControl("txtSectionID"), HiddenField)
        Dim txtRequestRefNo As TextBox = CType(frmHandoverItem.FindControl("txtRequestRefNo"), TextBox)
        Dim txtItemProviderCode As HiddenField = CType(frmHandoverItem.FindControl("txtItemProviderCode"), HiddenField)
        Dim txtItemProvider As TextBox = CType(frmHandoverItem.FindControl("txtItemProvider"), TextBox)
        Dim txtEmployeeID As TextBox = CType(frmHandoverItem.FindControl("txtEmployeeID"), TextBox)
        Dim txtEmployeeName As TextBox = CType(frmHandoverItem.FindControl("txtEmployeeName"), TextBox)
        Dim txtCreationDate As TextBox = CType(frmHandoverItem.FindControl("txtCreationDate"), TextBox)

        Dim objMessage As New MessageObject
        Dim objHandoverItem As HandoverItem = HandoverItemManager.GetHandoverItem(txtHandoverSysNo.Value, objMessage, txtRequestSysNo.Value)
        objHandoverItem.HandoverItem_Detail = SaveGridviewItemDetailsData()
        objHandoverItem.Status = GeneralManager.GetHandoverItemStatusInactive
        objHandoverItem.Section_ID = txtSectionID.Value
        objMessage = HandoverItemManager.UpdateHandoverItemStatus(objHandoverItem)
        If (objMessage.MsgCode = "") Then '--- Check For Error      
            Call BackToBrowsePage()
        Else
            Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(objMessage.MsgCode), objMessage.MsgType)
        End If
    End Sub
    Protected Sub btnRaisePR_Click(ByVal sender As Object, ByVal e As System.EventArgs)

        Dim gvw As GridView = CType(frmHandoverItem.FindControl("gvwHandoverItemDetails"), GridView)
        gvw.Columns(2).Visible = True 'select Item'
        gvw.Columns(4).Visible = False 'Item Remarks
        gvw.Columns(7).Visible = False 'Status
        gvw.Columns(10).Visible = False 'Select Asset

        Dim lstHandoverItemDetails As List(Of HandoverItem) = ViewState("lstHandoverItemDetails")
        Dim lstProcessing As List(Of HandoverItem) = lstHandoverItemDetails.Where(Function(k) k.ItemDetail_Status = GeneralManager.GetHandoverItemDetailStatusProcessing).ToList()
        For Each itm In lstProcessing
            itm.Status_Date = Format(DateTime.Today, GeneralManager.GetDateTimeEntryFormatConfig)
        Next
        ViewState("lstHandoverItemDetails") = lstHandoverItemDetails
        BindHandoverItemDetails()

        ViewState("ClickRaisePR") = True
        CheckRestriction_SubmitforApprovalButton()
        CheckRestriction_RaisePRButton()
    End Sub

    Protected Sub btnSubmitforApproval_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        'submit for approval
        Dim txtEmployeeID As TextBox = CType(frmHandoverItem.FindControl("txtEmployeeID"), TextBox)
        Dim txtEmployeeName As TextBox = CType(frmHandoverItem.FindControl("txtEmployeeName"), TextBox)
        Dim txtRequestRefNo As TextBox = CType(frmHandoverItem.FindControl("txtRequestRefNo"), TextBox)
        Dim lstItemProvider As DropDownList = CType(frmHandoverItem.FindControl("lstItemProvider"), DropDownList)
        Dim txtRequestSysNo As HiddenField = CType(frmHandoverItem.FindControl("txtRequestSysNo"), HiddenField)

        Dim lstHandoverItemDetails As List(Of HandoverItem) = SaveGridviewItemDetailsData()
        For Each item In lstHandoverItemDetails

            If String.IsNullOrEmpty(item.Proc_ItemID) Then
                Call ShowPopupMessage(Resources.Message.SelectProcItem, "W")
                Exit Sub
            End If

            'exclude already purchase/cancel item
            If Not {GeneralManager.GetHandoverItemDetailStatusPurchasing, GeneralManager.GetHandoverItemDetailStatusCancel}.Contains(item.ItemDetail_Status) Then
                item.ItemDetail_Status = GeneralManager.GetHandoverItemDetailStatusPendingPRReview
                item.Proc_RequiredApproval = True
                item.Send_Email = True
            End If
        Next

        ViewState("lstHandoverItemDetails") = lstHandoverItemDetails

        Dim objHandover As HandoverItem
        Dim objMessage As MessageObject
        If IsInsertForm Then
            objHandover = New HandoverItem()
            objHandover.Action = "INSERT"
            objHandover.Request_SysNo = txtRequestSysNo.Value
            objHandover.Request_RefNo = txtRequestRefNo.Text
            objHandover.ItemProvider_Code = lstItemProvider.SelectedValue
            objHandover.ItemProvider_Desc = lstItemProvider.Items(lstItemProvider.SelectedIndex).ToString
            objHandover.Status = GeneralManager.GetHandoverItemStatusActive
            objHandover.Employee_ID = txtEmployeeID.Text
            objHandover.Employee_Name = txtEmployeeName.Text
        Else
            objHandover = HandoverItemManager.GetHandoverItem(Request.QueryString("id"), Nothing)
            objHandover.Action = "UPDATE"
        End If
        objHandover.LastUpdated_Date = Format(Convert.ToDateTime(Now), GeneralManager.GetDateTimeEntryFormatConfig)
        objHandover.HandoverItem_Detail = lstHandoverItemDetails
        objMessage = HandoverItemManager.InsertUpdateHandoverItem(objHandover)
        If objMessage.MsgType <> "" Then
            Call ShowPopupMessage(Resources.Message.ResourceManager.GetString(objMessage.MsgCode), objMessage.MsgType)
        Else
            objHandover.Handover_SysNo = objMessage.ReturnKey
            SubmitForApproval(objHandover)
        End If

        BackToBrowsePage()

    End Sub

    Protected Sub btnCancelPurchasePopup_Click(sender As Object, e As EventArgs)
        Dim gvw As GridViewRow = CType(sender, DropDownList).NamingContainer
        Dim mpeConfirmCancellation As AjaxControlToolkit.ModalPopupExtender = CType(frmHandoverItem.FindControl("mpeConfirmCancellation"), AjaxControlToolkit.ModalPopupExtender)
        Dim txtReason As TextBox = CType(frmHandoverItem.FindControl("txtReason"), TextBox)
        Dim litCancelMsg As Literal = CType(frmHandoverItem.FindControl("litCancelMsg"), Literal)
        Dim btnCancelPurchaseYes As Button = CType(frmHandoverItem.FindControl("btnCancelPurchaseYes"), Button)
        Dim btnCancelPurchaseNo As Button = CType(frmHandoverItem.FindControl("btnCancelPurchaseNo"), Button)

        Dim objHandoverItem As HandoverItem = GetHandoverItemFromViewstate(gvw)
        If objHandoverItem Is Nothing Then Exit Sub

        txtReason.Text = String.Empty
        If objHandoverItem.Proc_ProcessFlag = GeneralManager.GetDraftPRStatus Then
            litCancelMsg.Text = Resources.Message.CancelDraftItem
        Else
            litCancelMsg.Text = Resources.Message.CancelPurchaseItem
        End If
        'passing the selected row to the Yes button 
        btnCancelPurchaseYes.Attributes.Add("data-row-no", gvw.RowIndex)
        btnCancelPurchaseNo.Attributes.Add("data-row-no", gvw.RowIndex)
        btnCancelPurchaseNo.Attributes.Add("data-item-status", objHandoverItem.ItemDetail_Status)
        mpeConfirmCancellation.Show()

    End Sub
    Protected Sub btnUseDefaultLocation_Click(sender As Object, e As EventArgs)

        Dim btn As Button = DirectCast(sender, Button)
        Dim gvrRow As GridViewRow = CType(btn.NamingContainer, GridViewRow)
        Dim hditemLocationDefault As HiddenField = CType(gvrRow.FindControl("hditemLocationDefault"), HiddenField)
        Dim txtitemLocation As TextBox = CType(gvrRow.FindControl("txtitemLocation"), TextBox)

        txtitemLocation.Text = hditemLocationDefault.Value

    End Sub
    Protected Sub btnCancelPurchaseYes_Click(sender As Object, e As EventArgs)
        Dim btn As Button = DirectCast(sender, Button)
        Dim txtReason As TextBox = CType(frmHandoverItem.FindControl("txtReason"), TextBox)
        Dim intRowNo As Integer = CInt(btn.Attributes("data-row-no"))
        Dim strSeq As String = gvwHandoverItemDetails.DataKeys(intRowNo).Values(0)
        Dim strItemCode As String = gvwHandoverItemDetails.DataKeys(intRowNo).Values(1)

        Dim objHandoverItem As HandoverItem = GetHandoverItemFromViewstate(Nothing, strSeq, strItemCode)
        If objHandoverItem IsNot Nothing Then
            If objHandoverItem.Proc_ProcessFlag = GeneralManager.GetDraftPRStatus Then
                objHandoverItem.ItemDetail_Status = GeneralManager.GetHandoverItemDetailStatusCancel
            Else
                objHandoverItem.ItemDetail_Status = GeneralManager.GetHandoverItemDetailStatusPendingCancel
            End If
            objHandoverItem.Proc_CancelReason = txtReason.Text
            objHandoverItem.Proc_RequiredApproval = True 'important
            objHandoverItem.Send_Email = True
            UpdateHandoverItemInViewstate(objHandoverItem)
        End If

    End Sub

    Protected Sub btnCancelPurchaseNo_Click(sender As Object, e As EventArgs)
        Dim btn As Button = DirectCast(sender, Button)
        Dim intRowNo As Integer = CInt(btn.Attributes("data-row-no"))
        Dim strItemStatus As String = btn.Attributes("data-item-status")
        Dim strSeq As String = gvwHandoverItemDetails.DataKeys(intRowNo).Values(0)
        Dim strItemCode As String = gvwHandoverItemDetails.DataKeys(intRowNo).Values(1)

        Dim lstItemDetailStatus As DropDownList = CType(gvwHandoverItemDetails.Rows(intRowNo).FindControl("lstItemDetailStatus"), DropDownList)
        lstItemDetailStatus.SelectedIndex = lstItemDetailStatus.Items.IndexOf(lstItemDetailStatus.Items.FindByValue(strItemStatus))

        Dim objHandoverItem As HandoverItem = GetHandoverItemFromViewstate(Nothing, strSeq, strItemCode)
        If objHandoverItem IsNot Nothing Then
            objHandoverItem.ItemDetail_Status = GeneralManager.GetHandoverItemDetailStatusPurchasing
            objHandoverItem.Proc_CancelReason = String.Empty
            objHandoverItem.Proc_RequiredApproval = False 'important
            objHandoverItem.Send_Email = False
            UpdateHandoverItemInViewstate(objHandoverItem)
        End If
    End Sub
    Protected Sub btnRepurchasePopup_Click(sender As Object, e As EventArgs)
        Dim gvw As GridViewRow = CType(sender, DropDownList).NamingContainer
        Dim mpeConfirmRepurchase As AjaxControlToolkit.ModalPopupExtender = CType(frmHandoverItem.FindControl("mpeConfirmRepurchase"), AjaxControlToolkit.ModalPopupExtender)
        Dim litRepurchaseMsg As Literal = CType(frmHandoverItem.FindControl("litRepurchaseMsg"), Literal)
        Dim btnRepurchaseYes As Button = CType(frmHandoverItem.FindControl("btnRepurchaseYes"), Button)
        Dim btnRepurchaseNo As Button = CType(frmHandoverItem.FindControl("btnRepurchaseNo"), Button)

        Dim objHandoverItem As HandoverItem = GetHandoverItemFromViewstate(gvw)
        If objHandoverItem Is Nothing Then Exit Sub

        litRepurchaseMsg.Text = Resources.Message.ConfirmRepurchase

        'passing values of the selected row to the Yes/No button 
        btnRepurchaseYes.Attributes.Add("data-row-no", gvw.RowIndex)
        btnRepurchaseNo.Attributes.Add("data-row-no", gvw.RowIndex)
        btnRepurchaseNo.Attributes.Add("data-item-status", objHandoverItem.ItemDetail_Status)

        mpeConfirmRepurchase.Show()

    End Sub

    Protected Sub btnRepurchaseYes_Click(sender As Object, e As EventArgs)
        Dim btn As Button = DirectCast(sender, Button)
        Dim intRowNo As Integer = CInt(btn.Attributes("data-row-no"))
        Dim strSeq As String = gvwHandoverItemDetails.DataKeys(intRowNo).Values(0)
        Dim strItemCode As String = gvwHandoverItemDetails.DataKeys(intRowNo).Values(1)

        Dim objHandoverItem As HandoverItem = GetHandoverItemFromViewstate(Nothing, strSeq, strItemCode)
        If objHandoverItem IsNot Nothing Then
            objHandoverItem.Proc_IsRePurchase = True
            UpdateHandoverItemInViewstate(objHandoverItem)
        End If
    End Sub

    Protected Sub btnRepurchaseNo_Click(sender As Object, e As EventArgs)
        Dim btn As Button = DirectCast(sender, Button)
        Dim intRowNo As Integer = CInt(btn.Attributes("data-row-no"))
        Dim strItemStatus As String = btn.Attributes("data-item-status")
        Dim strSeq As String = gvwHandoverItemDetails.DataKeys(intRowNo).Values(0)
        Dim strItemCode As String = gvwHandoverItemDetails.DataKeys(intRowNo).Values(1)

        Dim lstItemDetailStatus As DropDownList = CType(gvwHandoverItemDetails.Rows(intRowNo).FindControl("lstItemDetailStatus"), DropDownList)
        lstItemDetailStatus.SelectedIndex = lstItemDetailStatus.Items.IndexOf(lstItemDetailStatus.Items.FindByValue(strItemStatus))

        Dim objHandoverItem As HandoverItem = GetHandoverItemFromViewstate(Nothing, strSeq, strItemCode)
        If objHandoverItem IsNot Nothing Then
            objHandoverItem.Proc_IsRePurchase = False
            UpdateHandoverItemInViewstate(objHandoverItem)
        End If

    End Sub

#End Region

#Region "Sub / Function"

    Private Sub BackToBrowsePage()

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns to Browser Page.                                          ---
        '-----------------------------------------------------------------------------------------
        If Request.QueryString("f") IsNot Nothing Then
            Response.Redirect("RequestItemFulFillment.aspx")
        ElseIf Request.QueryString("rsn") IsNot Nothing Then
            Response.Redirect("ProcessRequestBrowse.aspx")
        Else : Response.Redirect("HandoverItemBrowse.aspx")
        End If

    End Sub

    Private Sub SetEnableLockUnlockButton(ByVal rBlnValue As Boolean)

        '-----------------------------------------------------------------------------------------
        '---  1. This section controls Lock Unlock Button Enablement.                           ---
        '-----------------------------------------------------------------------------------------
        Dim gppRequestItem As TextBoxPopup = CType(frmHandoverItem.FindControl("gppRequestItem"), TextBoxPopup)
        Dim btnSaveHandoverItem As Button = CType(frmHandoverItem.FindControl("btnSaveHandoverItem"), Button)
        Dim btnSaveNewHandoverItem As Button = CType(frmHandoverItem.FindControl("btnSaveNewHandoverItem"), Button)
        Dim btnDeleteHandoverItem As Button = CType(frmHandoverItem.FindControl("btnDeleteHandoverItem"), Button)
        Dim btnLockModeHandoverItem As Button = CType(frmHandoverItem.FindControl("btnLockModeHandoverItem"), Button)
        Dim btnAddNewHandoverItem As Button = CType(frmHandoverItem.FindControl("btnAddNewHandoverItem"), Button)
        Dim btnAuditHandoverItem As Button = CType(frmHandoverItem.FindControl("btnAuditHandoverItem"), Button)
        Dim btnCloseHandoverItem As Button = CType(frmHandoverItem.FindControl("btnCloseHandoverItem"), Button)
        Dim btnPrintHandoverForm As Button = CType(frmHandoverItem.FindControl("btnPrintHandoverForm"), Button)
        Dim btnPrintPurchaseForm As Button = CType(frmHandoverItem.FindControl("btnPrintPurchaseForm"), Button)
        Dim btnUnlockPurchaseForm As Button = CType(frmHandoverItem.FindControl("btnUnlockPurchaseForm"), Button)

        btnSaveHandoverItem.Visible = rBlnValue
        btnSaveNewHandoverItem.Visible = rBlnValue
        btnDeleteHandoverItem.Visible = rBlnValue
        btnAddNewHandoverItem.Visible = Not rBlnValue
        btnAuditHandoverItem.Visible = Not rBlnValue
        If IsInsertForm Then
            btnCloseHandoverItem.Visible = True
            btnCloseHandoverItem.Enabled = True
        Else
            btnCloseHandoverItem.Visible = Not rBlnValue
            btnCloseHandoverItem.CssClass = IIf(rBlnValue, "cssButtonDisabled", "cssButton")
        End If
        btnPrintHandoverForm.Visible = Not rBlnValue
        btnPrintPurchaseForm.Visible = Not rBlnValue
        btnUnlockPurchaseForm.Visible = Not rBlnValue
        btnSaveHandoverItem.Enabled = rBlnValue
        btnSaveNewHandoverItem.Enabled = rBlnValue

        btnSaveHandoverItem.CssClass = IIf(rBlnValue, "cssButton", "cssButtonDisabled")
        btnSaveNewHandoverItem.CssClass = IIf(rBlnValue, "cssButtonMid", "cssButtonMidDisabled")
        btnDeleteHandoverItem.CssClass = IIf(rBlnValue, "cssButton", "cssButtonDisabled")
        btnAddNewHandoverItem.CssClass = IIf(rBlnValue, "cssButtonDisabled", "cssButton")
        btnAuditHandoverItem.CssClass = IIf(rBlnValue, "cssButtonDisabled", "cssButton")
        btnPrintHandoverForm.CssClass = IIf(rBlnValue, "cssButtonLongDisabled", "cssButtonLong")
        btnPrintPurchaseForm.CssClass = IIf(rBlnValue, "cssButtonLongDisabled", "cssButtonLong")
        btnUnlockPurchaseForm.CssClass = IIf(rBlnValue, "cssButtonLongDisabled", "cssButtonLong")

        If (rBlnValue) Then
            btnLockModeHandoverItem.CommandArgument = "View"
            btnLockModeHandoverItem.Text = Resources.Caption.ViewMode
            btnLockModeHandoverItem.CssClass = "cssButtonMid"
        Else
            btnLockModeHandoverItem.CommandArgument = "Edit"
            btnLockModeHandoverItem.Text = Resources.Caption.EditMode
            btnLockModeHandoverItem.CssClass = "cssButton"
        End If

        LockingManager.SetEnableDisableObjectOnForm(Me.Controls(0), rBlnValue)
        LockingManager.SetEnableDisableMenu(Me.Master, Not rBlnValue)

        GridInEditMode = rBlnValue
        gppRequestItem.Visible = False 'hide 

        gvwHandoverItemDetails.Enabled = True
        gvwHandoverItemDetails.AllowSorting = Not rBlnValue

        If rBlnValue Then
            For i = 0 To gvwHandoverItemDetails.Columns.Count - 1
                gvwHandoverItemDetails.Columns(i).HeaderText =
          gvwHandoverItemDetails.Columns(i).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
            Next
        End If

        Dim txtPurchaseFormPrintedDate As TextBox = frmHandoverItem.FindControl("txtPurchaseFormPrintedDate")
        Dim txtItemRequiredDate As TextBox = frmHandoverItem.FindControl("txtItemRequiredDate")
        Dim cexItemRequiredDate As AjaxControlToolkit.CalendarExtender = frmHandoverItem.FindControl("cexItemRequiredDate")
        txtItemRequiredDate.Enabled = txtPurchaseFormPrintedDate.Text.Length <= 0
        cexItemRequiredDate.Enabled = txtPurchaseFormPrintedDate.Text.Length <= 0

    End Sub

    Private Sub ShowPopupMessage(ByVal rStrMessage As String, ByVal rStrMsgType As String)
        Dim mstCommonPage As CommonMasterPage = Me.Master
        mstCommonPage.ShowPopup(rStrMessage, rStrMsgType)
    End Sub

    Private Sub GetHandoverItem()

        Dim objMessage As New MessageObject
        Dim objHandoverItem As HandoverItem = HandoverItemManager.GetHandoverItem(Request.QueryString("id"), objMessage)

        Dim txtCompanyCode As HiddenField = CType(frmHandoverItem.FindControl("txtCompanyCode"), HiddenField)
        Dim txtSectionID As HiddenField = CType(frmHandoverItem.FindControl("txtSectionID"), HiddenField)
        Dim txtHandoverSysNo As HiddenField = CType(frmHandoverItem.FindControl("txtHandoverSysNo"), HiddenField)
        Dim txtRequestSysNo As HiddenField = CType(frmHandoverItem.FindControl("txtRequestSysNo"), HiddenField)
        Dim txtItemProviderCode As HiddenField = CType(frmHandoverItem.FindControl("txtItemProviderCode"), HiddenField)
        Dim txtStatus As HiddenField = CType(frmHandoverItem.FindControl("txtStatus"), HiddenField)

        Dim txtHandoverRefNo As TextBox = CType(frmHandoverItem.FindControl("txtHandoverRefNo"), TextBox)
        Dim txtCreationDate As TextBox = CType(frmHandoverItem.FindControl("txtCreationDate"), TextBox)
        Dim txtStatusDesc As TextBox = CType(frmHandoverItem.FindControl("txtStatusDesc"), TextBox)
        Dim txtRequestRefNo As TextBox = CType(frmHandoverItem.FindControl("txtRequestRefNo"), TextBox)
        Dim txtItemProvider As TextBox = CType(frmHandoverItem.FindControl("txtItemProvider"), TextBox)
        Dim txtEmployeeName As TextBox = CType(frmHandoverItem.FindControl("txtEmployeeName"), TextBox)
        Dim txtEmployeeID As TextBox = CType(frmHandoverItem.FindControl("txtEmployeeID"), TextBox)
        Dim txtItemRequiredDate As TextBox = CType(frmHandoverItem.FindControl("txtItemRequiredDate"), TextBox)
        Dim txtPurchaseFormPrintedDate As TextBox = CType(frmHandoverItem.FindControl("txtPurchaseFormPrintedDate"), TextBox)


        txtCompanyCode.Value = objHandoverItem.Company_Code
        txtSectionID.Value = objHandoverItem.Section_ID
        txtHandoverSysNo.Value = objHandoverItem.Handover_SysNo
        txtRequestSysNo.Value = objHandoverItem.Request_SysNo
        txtItemProviderCode.Value = objHandoverItem.ItemProvider_Code
        txtStatus.Value = objHandoverItem.Status
        txtHandoverRefNo.Text = objHandoverItem.Handover_RefNo
        txtCreationDate.Text = objHandoverItem.Creation_Date
        txtStatusDesc.Text = objHandoverItem.Status_Desc
        txtRequestRefNo.Text = objHandoverItem.Request_RefNo
        txtItemProvider.Text = objHandoverItem.ItemProvider_Desc
        txtEmployeeName.Text = objHandoverItem.Employee_Name
        txtEmployeeID.Text = objHandoverItem.Employee_ID
        txtItemRequiredDate.Text = objHandoverItem.ItemRequired_Date
        txtPurchaseFormPrintedDate.Text = objHandoverItem.PurchaseFormPrinted_Date

        SetViewStateVars()
        BindHandoverItemDetails()

    End Sub
    Private Sub GetEmployeeInformation()

        Dim txtEmployeeID As TextBox = CType(frmHandoverItem.FindControl("txtEmployeeID"), TextBox)
        Dim txtEmployeeName As TextBox = CType(frmHandoverItem.FindControl("txtEmployeeName"), TextBox)
        Dim txtCompanyName As TextBox = CType(frmHandoverItem.FindControl("txtCompanyName"), TextBox)
        Dim txtDepartmentName As TextBox = CType(frmHandoverItem.FindControl("txtDepartmentName"), TextBox)
        Dim txtReportingToName As TextBox = CType(frmHandoverItem.FindControl("txtReportingToName"), TextBox)
        Dim txtHODName As TextBox = CType(frmHandoverItem.FindControl("txtHODName"), TextBox)

        Dim objMessage As MessageObject = New MessageObject
        Dim objEmployee As Employee = EmployeeManager.GetEmployee(txtEmployeeID.Text, objMessage)

        If objMessage.MsgType <> "" Then
            Call ShowPopupMessage(Resources.Message.ResourceManager.GetString(objMessage.MsgCode), objMessage.MsgType)
        Else
            If objEmployee IsNot Nothing Then
                txtEmployeeName.Text = objEmployee.Employee_Name
                txtCompanyName.Text = objEmployee.OrgStruct_Short_Name
                txtDepartmentName.Text = objEmployee.Department_Desc
                txtReportingToName.Text = objEmployee.ReportingTo_Name
                txtHODName.Text = objEmployee.HOD_Name
            End If
        End If

    End Sub
    Private Sub SetViewStateVars()
        Dim txtHandoverSysNo As HiddenField = CType(frmHandoverItem.FindControl("txtHandoverSysNo"), HiddenField)
        Dim txtRequestSysNo As HiddenField = CType(frmHandoverItem.FindControl("txtRequestSysNo"), HiddenField)
        Dim lstHandoverItemDetails As List(Of HandoverItem) = HandoverItemManager.GetHandoverItemDetails(txtHandoverSysNo.Value, txtRequestSysNo.Value, Nothing, "")
        ViewState("lstHandoverItemDetails") = lstHandoverItemDetails
        ViewState("lstOriginalHandoverItemDetails") = lstHandoverItemDetails 'keep original data
    End Sub
    Private Sub GetRequestItemDetails()

        Dim txtRequestSysNo As HiddenField = CType(frmHandoverItem.FindControl("txtRequestSysNo"), HiddenField)
        Dim lstItemProvider As DropDownList = CType(frmHandoverItem.FindControl("lstItemProvider"), DropDownList)
        Dim txtRequestItemStatus As HiddenField = CType(frmHandoverItem.FindControl("txtRequestItemStatus"), HiddenField)
        Dim txtEmployeeID As TextBox = CType(frmHandoverItem.FindControl("txtEmployeeID"), TextBox)
        Dim btnAddNewItemDetails As Button = CType(frmHandoverItem.FindControl("btnAddNewItemDetails"), Button)

        Dim objMessage As MessageObject = New MessageObject
        Dim lstHandoverItemDetails As List(Of HandoverItem) = RequestItemManager.GetRequestItemDetailsForHandover(txtRequestSysNo.Value, lstItemProvider.SelectedValue, txtRequestItemStatus.Value, txtEmployeeID.Text, objMessage)
        If objMessage.MsgType <> "" Then
            Call ShowPopupMessage(Resources.Message.ResourceManager.GetString(objMessage.MsgCode), objMessage.MsgType)
        Else
            ViewState("ItemProvider") = lstItemProvider.SelectedValue
            ViewState("lstHandoverItemDetails") = lstHandoverItemDetails
            BindHandoverItemDetails()
        End If

        Dim intTotalItem As Integer = 0
        intTotalItem = RequestItemManager.GetTotalRequestItemDetailsForHandover(txtRequestSysNo.Value, lstItemProvider.SelectedValue, objMessage)
        If objMessage.MsgType <> "" Then
            Call ShowPopupMessage(Resources.Message.ResourceManager.GetString(objMessage.MsgCode), objMessage.MsgType)
            'Else
            '  If intTotalItem > 0 Then
            '    btnAddNewItemDetails.Visible = True
            '  Else
            '    btnAddNewItemDetails.Visible = False
            '  End If
        End If

    End Sub

    Private Function SaveGridviewItemDetailsData() As List(Of HandoverItem)

        Dim lstHandoverItemDetails As New List(Of HandoverItem)
        Dim objHandoverItem As HandoverItem = Nothing
        Dim lstItemProvider As DropDownList = CType(frmHandoverItem.FindControl("lstItemProvider"), DropDownList)

        lstHandoverItemDetails = CType(ViewState("lstHandoverItemDetails"), List(Of HandoverItem))
        For Each row As GridViewRow In gvwHandoverItemDetails.Rows
            Dim lblSequence As Label = CType(row.FindControl("lblSequence"), Label)
            Dim txtItemCode As HiddenField = CType(row.FindControl("txtItemCode"), HiddenField)
            Dim lblItemDescription As Label = CType(row.FindControl("lblItemDescription"), Label)
            Dim txtItemRemarks As TextBox = CType(row.FindControl("txtItemRemarks"), TextBox)
            Dim txtQuantity As TextBox = CType(row.FindControl("txtQuantity"), TextBox)
            Dim lblQuantity As Label = CType(row.FindControl("lblQuantity"), Label)
            Dim lstItemDetailStatus As DropDownList = CType(row.FindControl("lstItemDetailStatus"), DropDownList)
            Dim txtStatusDate As TextBox = CType(row.FindControl("txtStatusDate"), TextBox)
            Dim txtStatusRemarks As TextBox = CType(row.FindControl("txtStatusRemarks"), TextBox)
            'Dim lblItemInfo As Label = CType(gvwHandoverItemDetails.Rows(intRow).FindControl("lblItemInfo"), Label)
            Dim hdnItemInfo As HiddenField = CType(row.FindControl("hdnItemInfo"), HiddenField)
            Dim txtItemSysNo As HiddenField = CType(row.FindControl("txtItemSysNo"), HiddenField)
            Dim txtMobilePlanSysNo As HiddenField = CType(row.FindControl("txtMobilePlanSysNo"), HiddenField)
            Dim txtEntityGroupCode As HiddenField = CType(row.FindControl("txtEntityGroupCode"), HiddenField)
            Dim chkDispose As CheckBox = CType(row.FindControl("chkDispose"), CheckBox)

            Dim txtitemLocation As TextBox = CType(row.FindControl("txtitemLocation"), TextBox)
            Dim pnlItemLocation As Panel = CType(row.FindControl("pnlItemLocation"), Panel)
            Dim hditemLocationDefault As HiddenField = CType(row.FindControl("hditemLocationDefault"), HiddenField)
            Dim lblitemLocation As Label = CType(row.FindControl("lblitemLocation"), Label)


            objHandoverItem = lstHandoverItemDetails.Where(Function(k) k.Sequence = lblSequence.Text And k.Item_Code = txtItemCode.Value.Trim).FirstOrDefault()
            If objHandoverItem Is Nothing Then Return lstHandoverItemDetails

            If IsInsertForm Then
                objHandoverItem.Send_Email = True
            Else
                'check require approval for re-purchase procurement item
                If objHandoverItem.Proc_IsRePurchase Then
                    objHandoverItem.Proc_RequiredApproval = True 'important
                End If
            End If

            objHandoverItem.Sequence = Convert.ToInt32(lblSequence.Text)
            objHandoverItem.Item_Code = txtItemCode.Value.Trim
            objHandoverItem.Item_Info = hdnItemInfo.Value
            objHandoverItem.Item_Description = lblItemDescription.Text.Trim
            objHandoverItem.Item_Remark = txtItemRemarks.Text.Trim
            If Not IsInsertForm Then
                objHandoverItem.Quantity = Convert.ToInt32(lblQuantity.Text)
            Else
                objHandoverItem.Quantity = Convert.ToInt32(txtQuantity.Text)
            End If
            If chkDispose.Checked Then
                objHandoverItem.Is_Dispose = GeneralManager.GetYesCode
            End If
            objHandoverItem.ItemDetail_Status = lstItemDetailStatus.SelectedValue
            objHandoverItem.ItemDetail_Status_Desc = lstItemDetailStatus.Items(lstItemDetailStatus.SelectedIndex).ToString
            objHandoverItem.Status_Date = txtStatusDate.Text
            objHandoverItem.Status_Remark = txtStatusRemarks.Text.Trim
            objHandoverItem.Item_Info = hdnItemInfo.Value
            objHandoverItem.Item_SysNo = txtItemSysNo.Value
            objHandoverItem.MobilePlan_SysNo = txtMobilePlanSysNo.Value
            objHandoverItem.Entity_Group_Code = txtEntityGroupCode.Value
            If lstItemProvider.SelectedValue = GeneralManager.GetItemProviderITCode And objHandoverItem.Item_Info = "" Then objHandoverItem.Item_Info = objHandoverItem.Item_Remark

            objHandoverItem.Item_Location_Default = hditemLocationDefault.Value
            If (pnlItemLocation.Visible = True) Then
                objHandoverItem.Item_Location = txtitemLocation.Text
            End If

        Next

        Return lstHandoverItemDetails

        'If frmHandoverItem.CurrentMode = FormViewMode.Insert Then
        '  For intRow As Integer = 0 To gvwHandoverItemDetails.Rows.Count - 1
        '    Dim lblSequence As Label = CType(gvwHandoverItemDetails.Rows(intRow).FindControl("lblSequence"), Label)
        '    Dim txtItemCode As HiddenField = CType(gvwHandoverItemDetails.Rows(intRow).FindControl("txtItemCode"), HiddenField)
        '    Dim lblItemDescription As Label = CType(gvwHandoverItemDetails.Rows(intRow).FindControl("lblItemDescription"), Label)
        '    Dim txtItemRemarks As TextBox = CType(gvwHandoverItemDetails.Rows(intRow).FindControl("txtItemRemarks"), TextBox)
        '    Dim txtQuantity As TextBox = CType(gvwHandoverItemDetails.Rows(intRow).FindControl("txtQuantity"), TextBox)
        '    Dim lstItemDetailStatus As DropDownList = CType(gvwHandoverItemDetails.Rows(intRow).FindControl("lstItemDetailStatus"), DropDownList)
        '    Dim txtStatusDate As TextBox = CType(gvwHandoverItemDetails.Rows(intRow).FindControl("txtStatusDate"), TextBox)
        '    Dim txtStatusRemarks As TextBox = CType(gvwHandoverItemDetails.Rows(intRow).FindControl("txtStatusRemarks"), TextBox)
        '    'Dim lblItemInfo As Label = CType(gvwHandoverItemDetails.Rows(intRow).FindControl("lblItemInfo"), Label)
        '    Dim hdnItemInfo As HiddenField = CType(gvwHandoverItemDetails.Rows(intRow).FindControl("hdnItemInfo"), HiddenField)
        '    Dim txtItemSysNo As HiddenField = CType(gvwHandoverItemDetails.Rows(intRow).FindControl("txtItemSysNo"), HiddenField)
        '    Dim txtMobilePlanSysNo As HiddenField = CType(gvwHandoverItemDetails.Rows(intRow).FindControl("txtMobilePlanSysNo"), HiddenField)
        '    Dim txtEntityGroupCode As HiddenField = CType(gvwHandoverItemDetails.Rows(intRow).FindControl("txtEntityGroupCode"), HiddenField)

        '    objHandoverItem = lstHandoverItemDetails.Item(intRow)
        '    objHandoverItem.Sequence = Convert.ToInt32(lblSequence.Text)
        '    objHandoverItem.Item_Code = txtItemCode.Value.Trim
        '    objHandoverItem.Item_Description = lblItemDescription.Text.Trim
        '    objHandoverItem.Item_Remark = txtItemRemarks.Text.Trim
        '    objHandoverItem.Quantity = Convert.ToInt32(txtQuantity.Text.Trim)
        '    objHandoverItem.Is_Dispose = ""
        '    objHandoverItem.ItemDetail_Status = lstItemDetailStatus.SelectedValue
        '    objHandoverItem.ItemDetail_Status_Desc = lstItemDetailStatus.Items(lstItemDetailStatus.SelectedIndex).ToString
        '    objHandoverItem.Status_Date = txtStatusDate.Text
        '    objHandoverItem.Status_Remark = txtStatusRemarks.Text.Trim
        '    objHandoverItem.Item_Info = hdnItemInfo.Value
        '    objHandoverItem.Item_SysNo = txtItemSysNo.Value
        '    objHandoverItem.MobilePlan_SysNo = txtMobilePlanSysNo.Value
        '    objHandoverItem.Entity_Group_Code = txtEntityGroupCode.Value
        '    If lstItemProvider.SelectedValue = GeneralManager.GetItemProviderITCode And objHandoverItem.Item_Info = "" Then objHandoverItem.Item_Info = objHandoverItem.Item_Remark
        '  Next
        'Else
        '  For intRow As Integer = 0 To gvwHandoverItemDetailsEdit.Rows.Count - 1

        '    Dim lblSequence As Label = CType(gvwHandoverItemDetailsEdit.Rows(intRow).FindControl("lblSequence"), Label)
        '    Dim txtItemCode As HiddenField = CType(gvwHandoverItemDetailsEdit.Rows(intRow).FindControl("txtItemCode"), HiddenField)
        '    Dim lblItemDescription As Label = CType(gvwHandoverItemDetailsEdit.Rows(intRow).FindControl("lblItemDescription"), Label)
        '    Dim txtItemRemarks As TextBox = CType(gvwHandoverItemDetailsEdit.Rows(intRow).FindControl("txtItemRemarks"), TextBox)
        '    Dim lblQuantity As Label = CType(gvwHandoverItemDetailsEdit.Rows(intRow).FindControl("lblQuantity"), Label)
        '    Dim lstItemDetailStatus As DropDownList = CType(gvwHandoverItemDetailsEdit.Rows(intRow).FindControl("lstItemDetailStatus"), DropDownList)
        '    Dim txtStatusDate As TextBox = CType(gvwHandoverItemDetailsEdit.Rows(intRow).FindControl("txtStatusDate"), TextBox)
        '    Dim txtStatusRemarks As TextBox = CType(gvwHandoverItemDetailsEdit.Rows(intRow).FindControl("txtStatusRemarks"), TextBox)
        '    'Dim lblItemInfo As Label = CType(gvwHandoverItemDetailsEdit.Rows(intRow).FindControl("lblItemInfo"), Label)
        '    Dim hdnItemInfo As HiddenField = CType(gvwHandoverItemDetailsEdit.Rows(intRow).FindControl("hdnItemInfo"), HiddenField)
        '    Dim txtItemSysNo As HiddenField = CType(gvwHandoverItemDetailsEdit.Rows(intRow).FindControl("txtItemSysNo"), HiddenField)
        '    Dim txtMobilePlanSysNo As HiddenField = CType(gvwHandoverItemDetailsEdit.Rows(intRow).FindControl("txtMobilePlanSysNo"), HiddenField)
        '    Dim txtEntityGroupCode As HiddenField = CType(gvwHandoverItemDetailsEdit.Rows(intRow).FindControl("txtEntityGroupCode"), HiddenField)
        '    Dim chkDispose As CheckBox = CType(gvwHandoverItemDetailsEdit.Rows(intRow).FindControl("chkDispose"), CheckBox)

        '    objHandoverItem = lstHandoverItemDetails.Where(Function(k) k.Sequence = lblSequence.Text And k.Item_Code = txtItemCode.Value.Trim).FirstOrDefault()
        '    If objHandoverItem Is Nothing Then Return lstHandoverItemDetails

        '    'check require approval for procurement item
        '    If Not String.IsNullOrEmpty(objHandoverItem.Proc_ItemID) Then
        '      If objHandoverItem.ItemDetail_Status = GeneralManager.GetHandoverItemDetailStatusCancel And
        '        lstItemDetailStatus.SelectedValue = GeneralManager.GetHandoverItemDetailStatusProcessing Then
        '        'if re-purchase cancel item, reset approval
        '        objHandoverItem.Proc_RequiredApproval = True
        '      End If
        '    End If

        '    'objHandoverItem = New HandoverItem
        '    objHandoverItem.Sequence = Convert.ToInt32(lblSequence.Text)
        '    objHandoverItem.Item_Code = txtItemCode.Value.Trim
        '    objHandoverItem.Item_Description = lblItemDescription.Text.Trim
        '    objHandoverItem.Item_Remark = txtItemRemarks.Text.Trim
        '    objHandoverItem.Quantity = Convert.ToInt32(lblQuantity.Text)
        '    If chkDispose.Checked Then
        '      objHandoverItem.Is_Dispose = GeneralManager.GetYesCode
        '    End If
        '    objHandoverItem.ItemDetail_Status = lstItemDetailStatus.SelectedValue
        '    objHandoverItem.ItemDetail_Status_Desc = lstItemDetailStatus.Items(lstItemDetailStatus.SelectedIndex).ToString
        '    objHandoverItem.Status_Date = txtStatusDate.Text
        '    objHandoverItem.Status_Remark = txtStatusRemarks.Text.Trim
        '    objHandoverItem.Item_Info = hdnItemInfo.Value
        '    objHandoverItem.Item_SysNo = txtItemSysNo.Value
        '    objHandoverItem.MobilePlan_SysNo = txtMobilePlanSysNo.Value
        '    objHandoverItem.Entity_Group_Code = txtEntityGroupCode.Value
        '    'If lstItemProvider.SelectedValue = GeneralManager.GetItemProviderITCode And objHandoverItem.Item_Info = "" Then objHandoverItem.Item_Info = objHandoverItem.Item_Remark

        '    'lstHandoverItemDetails.Add(objHandoverItem)

        '  Next
        'End If


    End Function

    Public Function CheckItemStatus(ByVal rLstStatus As List(Of String)) As Boolean
        Dim blnResult As Boolean = False

        Dim lstHandoverItemDetails As New List(Of HandoverItem)
        If ViewState("lstHandoverItemDetails") IsNot Nothing Then lstHandoverItemDetails = ViewState("lstHandoverItemDetails")
        For Each item In lstHandoverItemDetails
            If rLstStatus.Contains(item.ItemDetail_Status) Then
                blnResult = blnResult Or True
            End If
        Next

        Return blnResult
    End Function

    'Protected Function CheckPurchasing() As Boolean
    '  Dim gvw As GridView = CType(frmHandoverItem.FindControl("gvwHandoverItemDetails"), GridView)
    '  Dim blnResult As Boolean = False

    '  For Each row As GridViewRow In gvw.Rows
    '    Dim lst As DropDownList = CType(row.FindControl("lstItemDetailStatus"), DropDownList)
    '    If lst.SelectedValue = GeneralManager.GetHandoverItemDetailStatusPurchasing Then
    '      blnResult = True
    '      Exit For
    '    End If
    '  Next

    '  If blnResult = False Then ShowPopupMessage(Resources.Message.PurchaseFormItemInvalid, "W")

    '  Return blnResult
    'End Function

    'Protected Function CheckAllProcessingOrPurchasingOrPendingCollection() As Boolean
    '  Dim gvw As GridView = CType(frmHandoverItem.FindControl("gvwHandoverItemDetails"), GridView)
    '  Dim blnResult As Boolean = True

    '  If gvw IsNot Nothing Then
    '    For Each row As GridViewRow In gvw.Rows
    '      Dim lst As DropDownList = CType(row.FindControl("lstItemDetailStatus"), DropDownList)
    '      If lst.SelectedValue <> GeneralManager.GetHandoverItemDetailStatusProcessing And
    '         lst.SelectedValue <> GeneralManager.GetHandoverItemDetailStatusPurchasing And
    '        lst.SelectedValue <> GeneralManager.GetHandoverItemDetailStatusPendingCollection Then
    '        blnResult = False
    '        Exit For
    '      End If
    '    Next
    '  End If

    '  Return blnResult
    'End Function

    Protected Sub GetRequestItem()

        Dim txtRequestSysNo As HiddenField = CType(frmHandoverItem.FindControl("txtRequestSysNo"), HiddenField)
        Dim txtRequestRefNo As TextBox = CType(frmHandoverItem.FindControl("txtRequestRefNo"), TextBox)
        Dim txtEmployeeID As TextBox = CType(frmHandoverItem.FindControl("txtEmployeeID"), TextBox)
        Dim btnViewRequest As Button = CType(frmHandoverItem.FindControl("btnViewRequest"), Button)
        Dim btnViewApprovalHistory As Button = CType(frmHandoverItem.FindControl("btnViewApprovalHistory"), Button)
        Dim lstExitClearance As List(Of ExitClearance) = New List(Of ExitClearance)
        Dim objMessage As MessageObject = Nothing
        Dim objRequest As RequestItem

        If txtRequestSysNo.Value <> "" Then
            objRequest = RequestItemManager.GetRequestItem(txtRequestSysNo.Value, objMessage)
            txtRequestRefNo.Text = objRequest.Request_RefNo
            txtEmployeeID.Text = objRequest.Employee_ID

            lstExitClearance = ExitClearanceManager.GetExitClearanceByEmployee(txtEmployeeID.Text, GeneralManager.GetStatusInactive, objMessage)
            If lstExitClearance.Count > 0 Then
                Call ShowPopupMessage(Resources.ErrorMsg.EmployeeInNoticePeriod, "W")
            End If

            GetEmployeeInformation()
            GetRequestItemDetails()

            btnViewRequest.CssClass = "cssButtonMid"
            btnViewRequest.Enabled = True
            btnViewApprovalHistory.CssClass = "cssButtonSemiLong"
            btnViewApprovalHistory.Enabled = True

        End If

    End Sub

    Private Sub ShowHideGridColumn()
        'If frmHandoverItem.CurrentMode = FormViewMode.Insert Then
        If IsInsertForm Then
            gvwHandoverItemDetails.Columns(2).Visible = False 'select item
            gvwHandoverItemDetails.Columns(3).Visible = False 'purchase status
        Else
            If CheckProcItemExists() Then
                If Not CheckItemStatus({GeneralManager.GetHandoverItemDetailStatusPurchasing}.ToList()) Then
                    gvwHandoverItemDetails.Columns(3).Visible = False 'purchase status
                Else
                    gvwHandoverItemDetails.Columns(2).Visible = False 'select item
                End If
                gvwHandoverItemDetails.Columns(10).Visible = False 'select asset
            Else
                gvwHandoverItemDetails.Columns(2).Visible = False 'select item
                gvwHandoverItemDetails.Columns(3).Visible = False 'purchase status
            End If
            gvwHandoverItemDetails.Columns(11).Visible = False 'multiple delete
        End If
    End Sub
    Private Sub SubmitForApproval(ByVal rObjHandover As HandoverItem)
        Dim objMessageAction As MessageObject = Nothing
        Dim objApprovalAction As Approval = New Approval
        Dim strJSONItemList As String = rObjHandover.ConvertToJSON({GeneralManager.GetHandoverItemDetailStatusPendingPRReview}.ToList())

        objApprovalAction.Handover_SysNo = rObjHandover.Handover_SysNo
        objApprovalAction.Company_Code = GeneralManager.GetCurrentCompanyCode
        objApprovalAction.Action_By = GeneralManager.GetCurrentUserID
        objApprovalAction.Action_Code = GeneralManager.GetApprovalActionRequestSubmitted
        objApprovalAction.Action_Remarks = String.Empty
        objApprovalAction.Item_List = strJSONItemList
        objMessageAction = PRManager.InsertApprovalAction(objApprovalAction, rObjHandover)
        If objMessageAction.MsgType <> "" Then
            Call ShowPopupMessage(Resources.Message.ResourceManager.GetString(objMessageAction.MsgCode), objMessageAction.MsgType)
        End If
    End Sub

    Private Sub BindHandoverItemDetails()
        gvwHandoverItemDetails.DataSource = ViewState("lstHandoverItemDetails")
        gvwHandoverItemDetails.DataBind()
    End Sub
    'Private Function CheckItemStatus(ByVal rStrStatus As String) As Boolean
    '  Dim bln As Boolean = False
    '  Dim lstHandoverItemDetails As List(Of HandoverItem) = ViewState("lstHandoverItemDetails")
    '  For Each item In lstHandoverItemDetails
    '    If String.Compare(rStrStatus, item.ItemDetail_Status, True) = 0 Then
    '      bln = bln Or True
    '    End If
    '  Next
    '  Return bln
    'End Function
    Private Function CheckProcItemExists() As Boolean
        Dim bln As Boolean = False
        Dim lstHandoverItemDetails As List(Of HandoverItem) = ViewState("lstHandoverItemDetails")
        For Each item In lstHandoverItemDetails
            bln = bln Or (Not String.IsNullOrEmpty(item.Proc_ItemID))
        Next
        Return bln
    End Function
    Private Function GetHandoverItemFromViewstate(ByVal gvw As GridViewRow, Optional ByVal rStrSeq As String = "", Optional ByVal rStrItemCode As String = "") As HandoverItem
        Dim strSeq As String = ""
        Dim strItemCode As String = ""
        If gvw IsNot Nothing Then
            Dim lblSequence As Label = CType(gvw.FindControl("lblSequence"), Label)
            Dim txtItemCode As HiddenField = CType(gvw.FindControl("txtItemCode"), HiddenField)
            strSeq = lblSequence.Text
            strItemCode = txtItemCode.Value
        Else
            strSeq = rStrSeq
            strItemCode = rStrItemCode
        End If
        Dim lstHandoverItemDetails As List(Of HandoverItem) = CType(ViewState("lstHandoverItemDetails"), List(Of HandoverItem))
        Dim objHandoverItem As HandoverItem = Nothing
        Try
            objHandoverItem = lstHandoverItemDetails.Where(Function(k) k.Sequence = strSeq And k.Item_Code = strItemCode).FirstOrDefault()
        Catch
            Return objHandoverItem
        End Try
        Return objHandoverItem
    End Function
    Private Function UpdateHandoverItemInViewstate(ByVal rObjHandoverItem As HandoverItem) As Boolean
        Dim lstHandoverItemDetails As List(Of HandoverItem) = CType(ViewState("lstHandoverItemDetails"), List(Of HandoverItem))
        Dim objHandoverItem As HandoverItem = Nothing
        Try
            objHandoverItem = lstHandoverItemDetails.Where(Function(k) k.Sequence = rObjHandoverItem.Sequence And k.Item_Code = rObjHandoverItem.Item_Code).FirstOrDefault()
            objHandoverItem = rObjHandoverItem

            ViewState("lstHandoverItemDetails") = lstHandoverItemDetails
        Catch
            Return False
        End Try
        Return True
    End Function

    Private Function GetOriginalHandoverItem(ByVal gvw As GridViewRow, Optional ByVal rStrSeq As String = "", Optional ByVal rStrItemCode As String = "") As HandoverItem
        Dim strSeq As String = ""
        Dim strItemCode As String = ""
        If gvw IsNot Nothing Then
            Dim lblSequence As Label = CType(gvw.FindControl("lblSequence"), Label)
            Dim txtItemCode As HiddenField = CType(gvw.FindControl("txtItemCode"), HiddenField)
            strSeq = lblSequence.Text
            strItemCode = txtItemCode.Value
        Else
            strSeq = rStrSeq
            strItemCode = rStrItemCode
        End If
        Dim lstHandoverItemDetails As List(Of HandoverItem) = CType(ViewState("lstOriginalHandoverItemDetails"), List(Of HandoverItem))
        Dim objHandoverItem As HandoverItem = Nothing
        Try
            objHandoverItem = lstHandoverItemDetails.Where(Function(k) k.Sequence = strSeq And k.Item_Code = strItemCode).FirstOrDefault()
        Catch
            Return objHandoverItem
        End Try
        Return objHandoverItem
    End Function
#End Region

#Region "Control Events"

    Protected Sub txtRequestSysNo_OnValueChanged(ByVal sender As Object, ByVal e As System.EventArgs)

        'Dim gppRequestItem As TextBoxPopup = CType(frmHandoverItem.FindControl("gppRequestItem"), TextBoxPopup)
        Dim txtRequestSysNo As HiddenField = CType(frmHandoverItem.FindControl("txtRequestSysNo"), HiddenField)
        Dim txtRequestRefNo As TextBox = CType(frmHandoverItem.FindControl("txtRequestRefNo"), TextBox)
        Dim txtRequestItemStatus As HiddenField = CType(frmHandoverItem.FindControl("txtRequestItemStatus"), HiddenField)
        Dim txtEmployeeID As TextBox = CType(frmHandoverItem.FindControl("txtEmployeeID"), TextBox)
        Dim btnViewRequest As Button = CType(frmHandoverItem.FindControl("btnViewRequest"), Button)
        Dim btnViewApprovalHistory As Button = CType(frmHandoverItem.FindControl("btnViewApprovalHistory"), Button)
        Dim lstExitClearance As List(Of ExitClearance) = New List(Of ExitClearance)
        Dim objMessage As MessageObject = Nothing
        Dim objRequest As RequestItem

        If txtRequestSysNo.Value <> "" Then
            'txtRequestRefNo.Text = gppRequestItem.SelectedDescription
            'txtEmployeeID.Text = gppRequestItem.SelectedCode
            'txtRequestItemStatus.Value = gppRequestItem.SelectedEmail
            objRequest = RequestItemManager.GetRequestItem(txtRequestSysNo.Value, objMessage)
            txtRequestRefNo.Text = objRequest.Request_RefNo
            txtEmployeeID.Text = objRequest.Employee_ID


            lstExitClearance = ExitClearanceManager.GetExitClearanceByEmployee(txtEmployeeID.Text, GeneralManager.GetStatusInactive, objMessage)
            If lstExitClearance.Count > 0 Then
                Call ShowPopupMessage(Resources.ErrorMsg.EmployeeInNoticePeriod, "W")
            End If

            GetEmployeeInformation()
            GetRequestItemDetails()

            btnViewRequest.CssClass = "cssButtonMid"
            btnViewRequest.Enabled = True
            btnViewApprovalHistory.CssClass = "cssButtonSemiLong"
            btnViewApprovalHistory.Enabled = True

        End If

    End Sub
    Protected Sub chkDispose_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        'Dim chkDispose As CheckBox = CType(sender, CheckBox)
        'Dim gvrRow As GridViewRow = CType(chkDispose.NamingContainer, GridViewRow)

        'pnlItemLocation_setView(gvrRow)

    End Sub

    Protected Sub pnlItemLocation_setView(ByVal row As GridViewRow)

        Dim pnlItemLocation As Panel = CType(row.FindControl("pnlItemLocation"), Panel)
        Dim txtItemCode As HiddenField = CType(row.FindControl("txtItemCode"), HiddenField)
        Dim txtItemSysNo As HiddenField = CType(row.FindControl("txtItemSysNo"), HiddenField)
        Dim txtitemLocation As TextBox = CType(row.FindControl("txtitemLocation"), TextBox)
        Dim lblitemLocation As Label = CType(row.FindControl("lblitemLocation"), Label)
        Dim txtItemDetailStatus As HiddenField = CType(row.FindControl("txtItemDetailStatus"), HiddenField)
        Dim lstItemDetailStatus As DropDownList = CType(row.FindControl("lstItemDetailStatus"), DropDownList)
        'Dim chkDispose As CheckBox = CType(row.FindControl("chkDispose"), CheckBox)

        pnlItemLocation.Visible = False

        If (txtItemCode.Value = GeneralManager.GetItemMobilePhone) And Not String.IsNullOrEmpty(txtItemSysNo.Value) Then

            Dim status() As String = {GeneralManager.GetHandoverItemDetailStatusDamaged, GeneralManager.GetHandoverItemDetailStatusReturned, GeneralManager.GetHandoverItemDetailStatusProcessing, GeneralManager.GetHandoverItemDetailStatusPendingCollection}
            If (status.Contains(lstItemDetailStatus.SelectedValue)) Then
                'If Not (chkDispose.Checked) Then
                '    pnlItemLocation.Visible = True
                'End If
                pnlItemLocation.Visible = True
            End If

        End If


    End Sub

    Protected Sub txtItemSysNo_OnValueChanged(ByVal sender As Object, ByVal e As System.EventArgs)



        For intRow As Integer = 0 To gvwHandoverItemDetails.Rows.Count - 1
            Dim txtItemSysNo As HiddenField = CType(gvwHandoverItemDetails.Rows(intRow).FindControl("txtItemSysNo"), HiddenField)
            Dim gppItem As TextBoxPopup = CType(gvwHandoverItemDetails.Rows(intRow).FindControl("gppItem"), TextBoxPopup)
            Dim lblItemInfo As Label = CType(gvwHandoverItemDetails.Rows(intRow).FindControl("lblItemInfo"), Label)
            Dim hdnItemInfo As HiddenField = CType(gvwHandoverItemDetails.Rows(intRow).FindControl("hdnItemInfo"), HiddenField)
            Dim hditemLocationDefault As HiddenField = CType(gvwHandoverItemDetails.Rows(intRow).FindControl("hditemLocationDefault"), HiddenField)
            Dim lblitemLocation As Label = CType(gvwHandoverItemDetails.Rows(intRow).FindControl("lblitemLocation"), Label)
            Dim txtitemLocation As TextBox = CType(gvwHandoverItemDetails.Rows(intRow).FindControl("txtitemLocation"), TextBox)

            If txtItemSysNo.Value <> "" And gppItem.SelectedEmail <> "" Then
                lblItemInfo.Text = gppItem.SelectedEmail  'Iteminfo in local
                hdnItemInfo.Value = gppItem.SelectedEmail 'ItemInfo in EN

                If gppItem.SelectedDescription = GeneralManager.GetItemMobilePhone Then
                    Dim objMessage As MessageObject = New MessageObject
                    Dim objMPhone As ItemMobilePhone = ItemMobilePhoneManager.GetItemMobilePhone(gppItem.SelectedCode, objMessage)
                    hditemLocationDefault.Value = objMPhone.defaultLocation
                    lblitemLocation.Text = objMPhone.Location
                    txtitemLocation.Text = objMPhone.Location
                    If objMPhone.OwnedCompany_Code = "" Then
                        Response.Redirect("ItemMobilePhoneEntry.aspx?id=" & gppItem.SelectedCode)
                    End If
                End If

            End If

            lblItemInfo.Text = GeneralManager.GetLocalizedItemInfo(lblItemInfo.Text, GeneralManager.GetUserCulture).Replace(",", "<BR>")
            lblItemInfo.Text = HttpUtility.HtmlDecode(lblItemInfo.Text) 'get <br> functionality

            pnlItemLocation_setView(gvwHandoverItemDetails.Rows(intRow))
        Next
    End Sub

    Protected Sub txtItemSysNoEdit_OnValueChanged(ByVal sender As Object, ByVal e As System.EventArgs)

        For Each row In gvwHandoverItemDetails.Rows
            Dim txtItemSysNo As HiddenField = CType(row.FindControl("txtItemSysNo"), HiddenField)
            Dim gppItem As TextBoxPopup = CType(row.FindControl("gppItem"), TextBoxPopup)
            Dim lblItemInfo As Label = CType(row.FindControl("lblItemInfo"), Label)
            Dim hdnItemInfo As HiddenField = CType(row.FindControl("hdnItemInfo"), HiddenField)
            Dim hditemLocationDefault As HiddenField = CType(row.FindControl("hditemLocationDefault"), HiddenField)
            Dim lblitemLocation As Label = CType(row.FindControl("lblitemLocation"), Label)
            Dim txtitemLocation As TextBox = CType(row.FindControl("txtitemLocation"), TextBox)

            If txtItemSysNo.Value <> "" And gppItem.SelectedEmail <> "" Then
                lblItemInfo.Text = gppItem.SelectedEmail  'Iteminfo in local
                hdnItemInfo.Value = gppItem.SelectedEmail 'ItemInfo in EN

                If gppItem.SelectedDescription = GeneralManager.GetItemMobilePhone Then
                    Dim objMessage As MessageObject = New MessageObject
                    Dim objMPhone As ItemMobilePhone = ItemMobilePhoneManager.GetItemMobilePhone(gppItem.SelectedCode, objMessage)
                    hditemLocationDefault.Value = objMPhone.defaultLocation
                    lblitemLocation.Text = objMPhone.Location
                    txtitemLocation.Text = objMPhone.Location

                    If objMPhone.OwnedCompany_Code = "" Then
                        Response.Redirect("ItemMobilePhoneEntry.aspx?id=" & gppItem.SelectedCode)
                    End If
                End If
            End If
            lblItemInfo.Text = GeneralManager.GetLocalizedItemInfo(lblItemInfo.Text, GeneralManager.GetUserCulture).Replace(",", "<BR>")
            lblItemInfo.Text = HttpUtility.HtmlDecode(lblItemInfo.Text) 'get <br> functionality

            pnlItemLocation_setView(row)
        Next
    End Sub

    Protected Sub lstItemProvider_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)

        If gvwHandoverItemDetails.Rows.Count > 0 Then
            mpeChangeItemProviderConfirmation.Show()
        Else
            GetRequestItemDetails()
        End If

    End Sub

    Protected Sub gvwHandoverItemDetails_PreRender(ByVal sender As Object, ByVal e As System.EventArgs)

        Dim gvwHandoverItemDetails As GridView = CType(sender, GridView)

        If Not Page.IsPostBack Then
            'If frmHandoverItem.CurrentMode = FormViewMode.Insert Then
            If Not IsInsertForm Then
                gvwHandoverItemDetails.Columns(0).HeaderText = Resources.Caption.Number
            Else
                gvwHandoverItemDetails.Columns(0).HeaderText = Resources.Caption.Number & " ▲"
            End If
            gvwHandoverItemDetails.Columns(1).HeaderText = Resources.Caption.Item
            gvwHandoverItemDetails.Columns(2).HeaderText = Resources.Caption.SelectItem
            gvwHandoverItemDetails.Columns(3).HeaderText = Resources.Caption.PurchaseStatus
            gvwHandoverItemDetails.Columns(4).HeaderText = Resources.Caption.ItemRemark
            gvwHandoverItemDetails.Columns(5).HeaderText = Resources.Caption.ItemInfo
            gvwHandoverItemDetails.Columns(6).HeaderText = Resources.Caption.Quantity
            gvwHandoverItemDetails.Columns(7).HeaderText = Resources.Caption.Status
            gvwHandoverItemDetails.Columns(8).HeaderText = Resources.Caption._Date
            gvwHandoverItemDetails.Columns(9).HeaderText = Resources.Caption.StatusRemark
            gvwHandoverItemDetails.Columns(10).HeaderText = Resources.Caption.SelectAsset
        End If
    End Sub

    'Protected Sub gvwHandoverItemDetailsEdit_PreRender(ByVal sender As Object, ByVal e As System.EventArgs)

    '  Dim gvwHandoverItemDetails As GridView = CType(sender, GridView)

    '  If Not Page.IsPostBack Then
    '    If frmHandoverItem.CurrentMode = FormViewMode.Insert Then
    '      gvwHandoverItemDetails.Columns(0).HeaderText = Resources.Caption.Number
    '    Else
    '      gvwHandoverItemDetails.Columns(0).HeaderText = Resources.Caption.Number & " ▲"
    '    End If
    '    gvwHandoverItemDetails.Columns(1).HeaderText = Resources.Caption.Item
    '    gvwHandoverItemDetails.Columns(2).HeaderText = Resources.Caption.SelectItem
    '    gvwHandoverItemDetails.Columns(3).HeaderText = Resources.Caption.PurchaseStatus
    '    gvwHandoverItemDetails.Columns(4).HeaderText = Resources.Caption.ItemRemarks
    '    gvwHandoverItemDetails.Columns(5).HeaderText = Resources.Caption.ItemInfo
    '    gvwHandoverItemDetails.Columns(6).HeaderText = Resources.Caption.Quantity
    '    gvwHandoverItemDetails.Columns(7).HeaderText = Resources.Caption.Status
    '    gvwHandoverItemDetails.Columns(8).HeaderText = Resources.Caption._Date
    '    gvwHandoverItemDetails.Columns(9).HeaderText = Resources.Caption.StatusRemark
    '    gvwHandoverItemDetails.Columns(10).HeaderText = Resources.Caption.SelectAsset

    '  End If

    'End Sub

    Protected Sub gvwHandoverItemDetails_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles gvwHandoverItemDetails.Load
        'Dim txtCanPrint As HiddenField = CType(frmHandoverItem.FindControl("txtCanPrint"), HiddenField)
        'Dim btnPrintHandoverForm As Button = CType(frmHandoverItem.FindControl("btnPrintHandoverForm"), Button)

        'If txtCanPrint IsNot Nothing Then
        '  txtCanPrint.Value = "0"
        'End If
        Dim txtRequestSysNo As HiddenField = CType(frmHandoverItem.FindControl("txtRequestSysNo"), HiddenField)
        For intRow As Integer = 0 To gvwHandoverItemDetails.Rows.Count - 1
            Dim txtItemSysNo As HiddenField = CType(gvwHandoverItemDetails.Rows(intRow).FindControl("txtItemSysNo"), HiddenField)
            Dim gppItems As TextBoxPopup = New TextBoxPopup
            Dim gppItem As TextBoxPopup = CType(gvwHandoverItemDetails.Rows(intRow).FindControl("gppItem"), TextBoxPopup)
            Dim txtEntityGroupCode As HiddenField = CType(gvwHandoverItemDetails.Rows(intRow).FindControl("txtEntityGroupCode"), HiddenField)
            Dim txtItemCode As HiddenField = CType(gvwHandoverItemDetails.Rows(intRow).FindControl("txtItemCode"), HiddenField)
            Dim lstItemDetailStatus As DropDownList = CType(gvwHandoverItemDetails.Rows(intRow).FindControl("lstItemDetailStatus"), DropDownList)


            gppItem.TargetControlID = txtItemSysNo.ClientID
            If txtItemCode.Value = GeneralManager.GetItemMobilePhone Then
                gppItem.Popup_URL = "popup_pages/MobilePhoneList.aspx"
            ElseIf txtItemCode.Value = GeneralManager.GetItemMobilePlan Then
                gppItem.Popup_URL = "popup_pages/MobilePlanList.aspx"
            ElseIf txtItemCode.Value = GeneralManager.GetItemCorporateCard Then
                gppItem.Popup_URL = "popup_pages/CorporateCardList.aspx"
            ElseIf txtItemCode.Value = GeneralManager.GetItemCarPark Then
                gppItem.Popup_URL = "popup_pages/CarParkList.aspx"
            ElseIf txtItemCode.Value = GeneralManager.GetItemBankTokenPhysical Then
                gppItem.Popup_URL = "popup_pages/BankTokenList.aspx"
                gppItem.Parameter_Value1 = txtRequestSysNo.Value
                gppItem.Parameter_Value2 = txtEntityGroupCode.Value
                gppItem.Parameter_Value3 = ""
            Else
                gppItem.Visible = "False"
            End If
        Next

    End Sub

    'Protected Sub gvwHandoverItemDetails_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvwHandoverItemDetails.RowDataBound

    '  Dim txtItemSysNo As HiddenField = CType(e.Row.FindControl("txtItemSysNo"), HiddenField)
    '  Dim gppItem As TextBoxPopup = CType(e.Row.FindControl("gppItem"), TextBoxPopup)
    '  Dim txtItemCode As HiddenField = CType(e.Row.FindControl("txtItemCode"), HiddenField)
    '  Dim txtEntityGroupCode As HiddenField = CType(e.Row.FindControl("txtEntityGroupCode"), HiddenField)
    '  Dim txtItemRemarks As TextBox = CType(e.Row.FindControl("txtItemRemarks"), TextBox)
    '  Dim txtStatusRemarks As TextBox = CType(e.Row.FindControl("txtStatusRemarks"), TextBox)
    '  Dim lblItemInfo As Label = CType(e.Row.FindControl("lblItemInfo"), Label)
    '  Dim lblItemDescription As Label = CType(e.Row.FindControl("lblItemDescription"), Label)
    '  Dim txtRequestSysNo As HiddenField = CType(frmHandoverItem.FindControl("txtRequestSysNo"), HiddenField)

    '  If e.Row.RowType = DataControlRowType.Header Then
    '    Dim btnMultipleDelete As ImageButton = CType(e.Row.FindControl("btnMultipleDelete"), ImageButton)
    '    ScriptManager.GetCurrent(Me).RegisterPostBackControl(btnMultipleDelete)
    '    e.Row.Cells(1).Text = Resources.Caption.Item
    '    e.Row.Cells(2).Text = Resources.Caption.SelectItem
    '    e.Row.Cells(3).Text = Resources.Caption.PurchaseStatus
    '    e.Row.Cells(4).Text = Resources.Caption.ItemRemarks
    '    e.Row.Cells(5).Text = Resources.Caption.ItemInfo
    '    e.Row.Cells(6).Text = Resources.Caption.Quantity
    '    e.Row.Cells(7).Text = Resources.Caption.Status
    '    e.Row.Cells(8).Text = Resources.Caption._Date
    '    e.Row.Cells(9).Text = Resources.Caption.StatusRemarks
    '    e.Row.Cells(10).Text = Resources.Caption.SelectAsset
    '  ElseIf e.Row.RowType = DataControlRowType.DataRow Then
    '    'change to localized item info
    '    If lblItemInfo IsNot Nothing Then
    '      lblItemInfo.Text = GeneralManager.GetLocalizedItemInfo(lblItemInfo.Text, GeneralManager.GetUserCulture)
    '      lblItemInfo.Text = HttpUtility.HtmlDecode(lblItemInfo.Text) 'get <br> functionality
    '    End If
    '    If txtItemRemarks IsNot Nothing Then txtItemRemarks.Text = HttpUtility.HtmlDecode(txtItemRemarks.Text)
    '    If txtStatusRemarks IsNot Nothing Then txtStatusRemarks.Text = HttpUtility.HtmlDecode(txtStatusRemarks.Text)
    '    If lblItemDescription IsNot Nothing Then lblItemDescription.Text = HttpUtility.HtmlDecode(lblItemDescription.Text)

    '    Dim txtQuantity As TextBox = CType(e.Row.FindControl("txtQuantity"), TextBox)
    '    If txtItemCode.Value <> "" Then
    '      txtQuantity.ReadOnly = True
    '      txtQuantity.CssClass = "cssTextBoxReadOnly"
    '    End If
    '    Dim cexStatusDate As AjaxControlToolkit.CalendarExtender = CType(frmHandoverItem.FindControl("cexStatusDate"), AjaxControlToolkit.CalendarExtender)
    '    If cexStatusDate IsNot Nothing Then cexStatusDate.Format = GeneralManager.GetDateTimeEntryFormatConfig

    '    If txtItemSysNo IsNot Nothing Then gppItem.TargetControlID = txtItemSysNo.ClientID
    '    If txtItemCode.Value = GeneralManager.GetItemMobilePhone Then
    '      gppItem.Popup_URL = "popup_pages/MobilePhoneList.aspx"
    '    ElseIf txtItemCode.Value = GeneralManager.GetItemMobilePlan Then
    '      gppItem.Popup_URL = "popup_pages/MobilePlanList.aspx"
    '    ElseIf txtItemCode.Value = GeneralManager.GetItemCorporateCard Then
    '      gppItem.Popup_URL = "popup_pages/CorporateCardList.aspx"
    '    ElseIf txtItemCode.Value = GeneralManager.GetItemCarPark Then
    '      gppItem.Popup_URL = "popup_pages/CarParkList.aspx"
    '    ElseIf txtItemCode.Value = GeneralManager.GetItemBankTokenPhysical Then
    '      gppItem.Popup_URL = "popup_pages/BankTokenList.aspx"
    '      gppItem.Parameter_Value1 = txtRequestSysNo.Value
    '      gppItem.Parameter_Value2 = txtEntityGroupCode.Value
    '      gppItem.Parameter_Value3 = ""

    '      If txtEntityGroupCode.Value = "" Then e.Row.Visible = False
    '    Else
    '      gppItem.Visible = "False"
    '    End If
    '    gppItem.AddOnClickScript()
    '    txtItemRemarks.Height = 100%
    '    txtStatusRemarks.Height = 100%

    '    'select proc item
    '    Dim strSeq As String = DataBinder.Eval(e.Row.DataItem, "Sequence")
    '    Dim strUAMItemCode As String = DataBinder.Eval(e.Row.DataItem, "Item_Code")
    '    Dim btnSelectProcItem As ImageButton = CType(e.Row.FindControl("btnSelectProcItem"), ImageButton)
    '    Dim strScript As String = ""
    '    strScript = strScript & "window.open("
    '    strScript = strScript & "'popup_pages/ProcItemList.aspx?"
    '    strScript = strScript & "code=" & strUAMItemCode & "&"
    '    strScript = strScript & "seq=" & strSeq & "',"
    '    strScript = strScript & "'Procurement Item List',"
    '    strScript = strScript & "'width=800px,"
    '    strScript = strScript & "height=600px,"
    '    strScript = strScript & "scrollbars=yes, menubar=no, toolbar=no, statusbar=no, resizable=no, location=no, "
    '    strScript = strScript & "left=100px,"
    '    strScript = strScript & "top=100px');"
    '    btnSelectProcItem.Attributes.Add("onClick", strScript)
    '  End If


    'End Sub

    'Protected Sub gvwHandoverItemDetailsEdit_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles gvwHandoverItemDetailsEdit.Load
    '  Dim txtRequestSysNo As HiddenField = CType(frmHandoverItem.FindControl("txtRequestSysNo"), HiddenField)
    '  For intRow As Integer = 0 To gvwHandoverItemDetailsEdit.Rows.Count - 1
    '    Dim txtItemSysNo As HiddenField = CType(gvwHandoverItemDetailsEdit.Rows(intRow).FindControl("txtItemSysNo"), HiddenField)
    '    Dim gppItems As TextBoxPopup = New TextBoxPopup
    '    Dim gppItem As TextBoxPopup = CType(gvwHandoverItemDetailsEdit.Rows(intRow).FindControl("gppItem"), TextBoxPopup)
    '    Dim txtEntityGroupCode As HiddenField = CType(gvwHandoverItemDetailsEdit.Rows(intRow).FindControl("txtEntityGroupCode"), HiddenField)
    '    Dim txtItemCode As HiddenField = CType(gvwHandoverItemDetailsEdit.Rows(intRow).FindControl("txtItemCode"), HiddenField)
    '    Dim txtItemDetailStatus As HiddenField = CType(gvwHandoverItemDetailsEdit.Rows(intRow).FindControl("txtItemDetailStatus"), HiddenField)
    '    Dim lstItemDetailStatus As DropDownList = CType(gvwHandoverItemDetailsEdit.Rows(intRow).FindControl("lstItemDetailStatus"), DropDownList)

    '    gppItem.TargetControlID = txtItemSysNo.ClientID
    '    If txtItemCode.Value = GeneralManager.GetItemMobilePhone Then
    '      gppItem.Popup_URL = "popup_pages/MobilePhoneList.aspx"
    '    ElseIf txtItemCode.Value = GeneralManager.GetItemMobilePlan Then
    '      gppItem.Popup_URL = "popup_pages/MobilePlanList.aspx"
    '    ElseIf txtItemCode.Value = GeneralManager.GetItemCorporateCard Then
    '      gppItem.Popup_URL = "popup_pages/CorporateCardList.aspx"
    '    ElseIf txtItemCode.Value = GeneralManager.GetItemCarPark Then
    '      gppItem.Popup_URL = "popup_pages/CarParkList.aspx"
    '    ElseIf txtItemCode.Value = GeneralManager.GetItemBankTokenPhysical Then
    '      gppItem.Popup_URL = "popup_pages/BankTokenList.aspx"
    '      gppItem.Parameter_Value1 = txtRequestSysNo.Value
    '      gppItem.Parameter_Value2 = txtEntityGroupCode.Value
    '      gppItem.Parameter_Value3 = ""
    '    Else
    '      gppItem.Visible = "False"
    '    End If

    '    If txtItemDetailStatus.Value <> "" And _
    '      txtItemDetailStatus.Value <> GeneralManager.GetHandoverItemDetailStatusProcessing And _
    '      txtItemDetailStatus.Value <> GeneralManager.GetHandoverItemDetailStatusPurchasing _
    '      Then gppItem.Visible = "False"
    '    If Session("gSessionLogin").LockedSection_ID = "" Then gppItem.Visible = "False"
    '  Next


    'End Sub

    Protected Sub gvwHandoverItemDetails_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvwHandoverItemDetails.RowDataBound
        'Dim txtCanPrint As HiddenField = CType(frmHandoverItem.FindControl("txtCanPrint"), HiddenField)
        'Dim btnPrintHandoverForm As Button = CType(frmHandoverItem.FindControl("btnPrintHandoverForm"), Button)

        Dim txtItemSysNo As HiddenField = CType(e.Row.FindControl("txtItemSysNo"), HiddenField)
        Dim gppItem As TextBoxPopup = CType(e.Row.FindControl("gppItem"), TextBoxPopup)
        Dim txtItemCode As HiddenField = CType(e.Row.FindControl("txtItemCode"), HiddenField)
        Dim txtEntityGroupCode As HiddenField = CType(e.Row.FindControl("txtEntityGroupCode"), HiddenField)
        Dim cexStatusDate As AjaxControlToolkit.CalendarExtender = CType(e.Row.FindControl("cexStatusDate"), AjaxControlToolkit.CalendarExtender)
        Dim txtItemRemarks As TextBox = CType(e.Row.FindControl("txtItemRemarks"), TextBox)
        Dim txtItemDetailStatus As HiddenField = CType(e.Row.FindControl("txtItemDetailStatus"), HiddenField)
        Dim lstItemDetailStatus As DropDownList = CType(e.Row.FindControl("lstItemDetailStatus"), DropDownList)
        Dim chkDispose As CheckBox = CType(e.Row.FindControl("chkDispose"), CheckBox)
        Dim txtStatusRemarks As TextBox = CType(e.Row.FindControl("txtStatusRemarks"), TextBox)
        Dim lblItemInfo As Label = CType(e.Row.FindControl("lblItemInfo"), Label)
        Dim lblItemDescription As Label = CType(e.Row.FindControl("lblItemDescription"), Label)
        Dim txtRequestSysNo As HiddenField = CType(frmHandoverItem.FindControl("txtRequestSysNo"), HiddenField)





        If e.Row.RowType = DataControlRowType.Header Then
            e.Row.Cells(1).Text = Resources.Caption.Item
            e.Row.Cells(2).Text = Resources.Caption.SelectItem
            e.Row.Cells(3).Text = Resources.Caption.PurchaseStatus
            e.Row.Cells(4).Text = Resources.Caption.ItemRemarks
            e.Row.Cells(5).Text = Resources.Caption.ItemInfo
            e.Row.Cells(6).Text = Resources.Caption.Quantity
            e.Row.Cells(7).Text = Resources.Caption.Status
            e.Row.Cells(8).Text = Resources.Caption._Date
            e.Row.Cells(9).Text = Resources.Caption.StatusRemarks
            e.Row.Cells(10).Text = Resources.Caption.SelectAsset
        ElseIf e.Row.RowType = DataControlRowType.DataRow Then



            Dim objCurrentHandoverItem As HandoverItem = e.Row.DataItem
            Dim objOriginalHandoverItem As HandoverItem = GetOriginalHandoverItem(e.Row) 'original data
            Dim strOriginalItemStatus As String = ""
            If objOriginalHandoverItem IsNot Nothing Then
                strOriginalItemStatus = objOriginalHandoverItem.ItemDetail_Status
            Else
                strOriginalItemStatus = objCurrentHandoverItem.ItemDetail_Status
            End If

            'change to localized item info
            If lblItemInfo IsNot Nothing Then
                lblItemInfo.Text = GeneralManager.GetLocalizedItemInfo(lblItemInfo.Text, GeneralManager.GetUserCulture)
                lblItemInfo.Text = HttpUtility.HtmlDecode(lblItemInfo.Text) 'get <br> functionality
            End If
            If txtItemRemarks IsNot Nothing Then txtItemRemarks.Text = HttpUtility.HtmlDecode(txtItemRemarks.Text)
            If txtStatusRemarks IsNot Nothing Then txtStatusRemarks.Text = HttpUtility.HtmlDecode(txtStatusRemarks.Text)
            If lblItemDescription IsNot Nothing Then lblItemDescription.Text = HttpUtility.HtmlDecode(lblItemDescription.Text)

            Dim txtQuantity As TextBox = CType(e.Row.FindControl("txtQuantity"), TextBox)
            If txtItemCode.Value <> "" Then
                txtQuantity.ReadOnly = True
                txtQuantity.CssClass = "cssTextBoxReadOnly"
            End If

            lstItemDetailStatus.Items.Clear()
            If lstItemDetailStatus.Items.Count < 1 Then
                dtsHandoverItemDetailStatusList.SelectParameters().Item("rStrCode").DefaultValue = strOriginalItemStatus
                dtsHandoverItemDetailStatusList.DataBind()
                lstItemDetailStatus.DataSource = dtsHandoverItemDetailStatusList
                lstItemDetailStatus.DataTextField = "description"
                lstItemDetailStatus.DataValueField = "code"
                lstItemDetailStatus.DataBind()
                lstItemDetailStatus.SelectedValue = objCurrentHandoverItem.ItemDetail_Status
            End If

            cexStatusDate.Format = GeneralManager.GetDateTimeEntryFormatConfig

            If lstItemDetailStatus.SelectedValue <> GeneralManager.GetHandoverItemDetailStatusProcessing And
         lstItemDetailStatus.SelectedValue <> GeneralManager.GetHandoverItemDetailStatusPendingCollection And
         lstItemDetailStatus.SelectedValue <> "" Then
                txtItemRemarks.ReadOnly = True
                txtItemRemarks.CssClass = "cssTextBoxReadOnly"
            End If

            If lstItemDetailStatus.SelectedValue = GeneralManager.GetHandoverItemDetailStatusReturned And
       (txtItemCode.Value = GeneralManager.GetItemMobilePhone Or
                 txtItemCode.Value = GeneralManager.GetItemMobilePlan Or
                 txtItemCode.Value = GeneralManager.GetItemCorporateCard Or
                 txtItemCode.Value = GeneralManager.GetItemCarPark Or
                 txtItemCode.Value = GeneralManager.GetItemBankTokenPhysical) Then
                chkDispose.Visible = True
                chkDispose.Enabled = False
                If chkDispose.ToolTip = GeneralManager.GetYesCode Then chkDispose.Checked = True
            Else
                chkDispose.Visible = False
            End If

            If txtItemSysNo IsNot Nothing Then gppItem.TargetControlID = txtItemSysNo.ClientID

            If {GeneralManager.GetHandoverItemDetailStatusIssued, GeneralManager.GetHandoverItemDetailStatusLost, GeneralManager.GetHandoverItemDetailStatusDamaged, GeneralManager.GetHandoverItemDetailStatusCancel, GeneralManager.GetHandoverItemDetailStatusReturned}.Contains(strOriginalItemStatus) Or
        (Not IsInsertForm And Session("gSessionLogin").LockedSection_ID = "") Then
                gppItem.Visible = "False"
            Else
                If txtItemCode.Value = GeneralManager.GetItemMobilePhone Then
                    gppItem.Popup_URL = "popup_pages/MobilePhoneList.aspx"
                ElseIf txtItemCode.Value = GeneralManager.GetItemMobilePlan Then
                    gppItem.Popup_URL = "popup_pages/MobilePlanList.aspx"
                ElseIf txtItemCode.Value = GeneralManager.GetItemCorporateCard Then
                    gppItem.Popup_URL = "popup_pages/CorporateCardList.aspx"
                ElseIf txtItemCode.Value = GeneralManager.GetItemCarPark Then
                    gppItem.Popup_URL = "popup_pages/CarParkList.aspx"
                ElseIf txtItemCode.Value = GeneralManager.GetItemBankTokenPhysical Then
                    gppItem.Popup_URL = "popup_pages/BankTokenList.aspx"
                    gppItem.Parameter_Value1 = txtRequestSysNo.Value
                    gppItem.Parameter_Value2 = txtEntityGroupCode.Value
                    gppItem.Parameter_Value3 = ""
                Else
                    gppItem.Visible = "False"
                End If
                gppItem.AddOnClickScript()
            End If

            'If txtItemDetailStatus.Value <> "" And txtItemDetailStatus.Value <> GeneralManager.GetHandoverItemDetailStatusProcessing Then gppItem.Visible = "False"
            'If objHandoverItem.ItemDetail_Status <> "" And
            '  objHandoverItem.ItemDetail_Status <> GeneralManager.GetHandoverItemDetailStatusProcessing And
            '  objHandoverItem.ItemDetail_Status <> GeneralManager.GetHandoverItemDetailStatusPurchasing _
            '  Then gppItem.Visible = "False"
            'If Session("gSessionLogin").LockedSection_ID = "" Then gppItem.Visible = "False"

            txtItemRemarks.Height = 100%
            txtStatusRemarks.Height = 100%

            'select proc item
            Dim btnSelectProcItem As ImageButton = CType(e.Row.FindControl("btnSelectProcItem"), ImageButton)
            Dim strScript As String = ""
            If Not String.IsNullOrEmpty(objCurrentHandoverItem.ItemDetail_Status) And objCurrentHandoverItem.ItemDetail_Status <> GeneralManager.GetHandoverItemDetailStatusProcessing Then
                btnSelectProcItem.Visible = False
            Else
                strScript = strScript & "window.open("
                strScript = strScript & "'popup_pages/ProcItemList.aspx?"
                strScript = strScript & "code=" & objCurrentHandoverItem.Item_Code & "&"
                strScript = strScript & "seq=" & objCurrentHandoverItem.Sequence & "',"
                strScript = strScript & "'Procurement Item List',"
                strScript = strScript & "'width=800px,"
                strScript = strScript & "height=600px,"
                strScript = strScript & "scrollbars=yes, menubar=no, toolbar=no, statusbar=no, resizable=no, location=no, "
                strScript = strScript & "left=100px,"
                strScript = strScript & "top=100px');"
                btnSelectProcItem.Visible = True
                btnSelectProcItem.Attributes.Add("onClick", strScript)
            End If

            'purchase status
            Dim strPRNo As String = objCurrentHandoverItem.Proc_PRNo
            Dim btnViewPurchaseStatus As ImageButton = CType(e.Row.FindControl("btnViewPurchaseStatus"), ImageButton)
            If objCurrentHandoverItem.ItemDetail_Status <> GeneralManager.GetHandoverItemDetailStatusPurchasing Then
                btnViewPurchaseStatus.Visible = False
            Else
                strScript = ""
                strScript = strScript & "window.open("
                strScript = strScript & "'popup_pages/ProcStatusTrackList.aspx?"
                strScript = strScript & "prno=" & strPRNo & "',"
                strScript = strScript & "'Purchase Status',"
                strScript = strScript & "'width=600px,"
                strScript = strScript & "height=400px,"
                strScript = strScript & "scrollbars=yes, menubar=no, toolbar=no, statusbar=no, resizable=no, location=no, "
                strScript = strScript & "left=100px,"
                strScript = strScript & "top=100px');"
                btnViewPurchaseStatus.Visible = True
                btnViewPurchaseStatus.Attributes.Add("onClick", strScript)
            End If

            pnlItemLocation_setView(e.Row)

        End If
    End Sub

    Protected Sub gvwHandoverItemDetails_Sorting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewSortEventArgs) Handles gvwHandoverItemDetails.Sorting

        Dim strDirection As String

        Select Case e.SortDirection
            Case "1" 'desc
                strDirection = " ▼"
            Case Else 'asc
                strDirection = " ▲"
        End Select

        For i = 0 To gvwHandoverItemDetails.Columns.Count - 1
            gvwHandoverItemDetails.Columns(i).HeaderText =
        gvwHandoverItemDetails.Columns(i).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
        Next

        Select Case e.SortExpression
            Case "Sequence"
                gvwHandoverItemDetails.Columns(0).HeaderText = gvwHandoverItemDetails.Columns(0).HeaderText + strDirection
            Case "Item_Description"
                gvwHandoverItemDetails.Columns(1).HeaderText = gvwHandoverItemDetails.Columns(1).HeaderText + strDirection
            Case "Item_Remark"
                gvwHandoverItemDetails.Columns(2).HeaderText = gvwHandoverItemDetails.Columns(2).HeaderText + strDirection
            Case "Quantity"
                gvwHandoverItemDetails.Columns(3).HeaderText = gvwHandoverItemDetails.Columns(3).HeaderText + strDirection
            Case "ItemDetail_Status_Desc"
                gvwHandoverItemDetails.Columns(4).HeaderText = gvwHandoverItemDetails.Columns(4).HeaderText + strDirection
            Case "Status_Date"
                gvwHandoverItemDetails.Columns(5).HeaderText = gvwHandoverItemDetails.Columns(5).HeaderText + strDirection
            Case "Status_Remark"
                gvwHandoverItemDetails.Columns(6).HeaderText = gvwHandoverItemDetails.Columns(6).HeaderText + strDirection
            Case Else
                gvwHandoverItemDetails.Columns(0).HeaderText = gvwHandoverItemDetails.Columns(0).HeaderText + strDirection
        End Select

    End Sub
    Protected Sub gvwHandoverItemDetails_PageIndexChanging(sender As Object, e As GridViewPageEventArgs)
        SaveGridviewItemDetailsData() 'save current page
        gvwHandoverItemDetails.PageIndex = e.NewPageIndex
    End Sub
    Protected Sub gvwHandoverItemDetails_PageIndexChanged(sender As Object, e As EventArgs)
        BindHandoverItemDetails()
    End Sub
    Protected Sub lstItemDetailStatus_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)

        Dim lstItemDetailStatus As DropDownList = CType(sender, DropDownList)
        Dim gvrRow As GridViewRow = CType(lstItemDetailStatus.NamingContainer, GridViewRow)
        Dim gvw As GridView = CType(gvrRow.NamingContainer, GridView)
        Dim strSeq As String = gvw.DataKeys(gvrRow.RowIndex).Values(0)
        Dim strItemCode As String = gvw.DataKeys(gvrRow.RowIndex).Values(1)

        Dim rfvStatusDate As RequiredFieldValidator = CType(gvrRow.FindControl("rfvStatusDate"), RequiredFieldValidator)
        Dim txtItemCode As HiddenField = CType(gvrRow.FindControl("txtItemCode"), HiddenField)
        Dim txtItemDetailStatus As HiddenField = CType(gvrRow.FindControl("txtItemDetailStatus"), HiddenField)

        Dim objMessage As New MessageObject
        Dim objHandoverItem As HandoverItem = GetHandoverItemFromViewstate(gvrRow)

        Dim chkDispose As CheckBox = CType(gvrRow.FindControl("chkDispose"), CheckBox)
        If chkDispose IsNot Nothing Then
            If lstItemDetailStatus.SelectedValue = GeneralManager.GetHandoverItemDetailStatusReturned And
         (txtItemCode.Value = GeneralManager.GetItemMobilePhone Or
                   txtItemCode.Value = GeneralManager.GetItemMobilePlan Or
                   txtItemCode.Value = GeneralManager.GetItemCorporateCard Or
                   txtItemCode.Value = GeneralManager.GetItemCarPark Or
                   txtItemCode.Value = GeneralManager.GetItemBankTokenPhysical) Then
                chkDispose.Visible = True
            Else
                chkDispose.Visible = False
            End If
        End If

        If rfvStatusDate IsNot Nothing Then
            If lstItemDetailStatus.SelectedValue <> "" Then
                rfvStatusDate.Enabled = True
            Else
                rfvStatusDate.Enabled = False
            End If
        End If


        'logic for proc item
        If Not String.IsNullOrEmpty(objHandoverItem.Proc_ItemID) Then

            Select Case lstItemDetailStatus.SelectedValue
                Case GeneralManager.GetHandoverItemDetailStatusCancel, GeneralManager.GetHandoverItemDetailStatusPendingCancel
                    objHandoverItem.Proc_ProcessFlag = PRManager.GetPRProcessFlag(objHandoverItem.Proc_PRNo, objMessage)
                    'cancel - cancel , pending for cancellation - cancel just selected index changing
                    If Not {GeneralManager.GetHandoverItemDetailStatusPendingCancel, GeneralManager.GetHandoverItemDetailStatusCancel}.Contains(objHandoverItem.ItemDetail_Status) Then
                        Dim btnCancelPurchasePopup As Button = CType(frmHandoverItem.FindControl("btnCancelPurchasePopup"), Button)
                        btnCancelPurchasePopup_Click(sender, e)
                    Else
                        'cancel-cancel, reset re-purchase flag
                        objHandoverItem.Proc_IsRePurchase = False
                        objHandoverItem.Send_Email = False
                    End If

                Case GeneralManager.GetHandoverItemDetailStatusPurchasing
                    'cancel -> purchasing, selected index changing
                    If objHandoverItem.ItemDetail_Status = GeneralManager.GetHandoverItemDetailStatusCancel Then
                        objHandoverItem.ItemDetail_Status = GeneralManager.GetHandoverItemDetailStatusPurchasing
                        objHandoverItem.Proc_CancelReason = String.Empty
                    Else
                        objHandoverItem.Send_Email = False
                    End If

                Case GeneralManager.GetHandoverItemDetailStatusProcessing
                    If objHandoverItem.ItemDetail_Status = GeneralManager.GetHandoverItemDetailStatusCancel Then
                        btnRepurchasePopup_Click(sender, e)
                    End If

                Case Else
                    If lstItemDetailStatus.SelectedValue <> "" And lstItemDetailStatus.SelectedValue <> objHandoverItem.ItemDetail_Status Then
                        objHandoverItem.Send_Email = True
                    Else
                        objHandoverItem.Send_Email = False
                    End If
            End Select
        Else
            'non-procurement item
            If lstItemDetailStatus.SelectedValue <> "" And
         lstItemDetailStatus.SelectedValue <> objHandoverItem.ItemDetail_Status And
         lstItemDetailStatus.SelectedValue <> txtItemDetailStatus.Value Then 'compare with original value
                objHandoverItem.Send_Email = True
            Else
                objHandoverItem.Send_Email = False
            End If
            objHandoverItem.ItemDetail_Status = lstItemDetailStatus.SelectedValue
        End If

        UpdateHandoverItemInViewstate(objHandoverItem)

        pnlItemLocation_setView(gvrRow)

    End Sub
    Protected Sub lstItemDetailStatus_DataBound(sender As Object, e As EventArgs)
        If Not GridInEditMode Then Exit Sub

        Dim lst As DropDownList = DirectCast(sender, DropDownList)
        Dim row As GridViewRow = CType(lst.NamingContainer, GridViewRow)
        Dim strSeq As String = gvwHandoverItemDetails.DataKeys(row.RowIndex).Values(0)
        Dim strItemCode As String = gvwHandoverItemDetails.DataKeys(row.RowIndex).Values(1)

        Dim objHandoverItem As HandoverItem = GetHandoverItemFromViewstate(Nothing, strSeq, strItemCode)
        If objHandoverItem Is Nothing Then Exit Sub

        Select Case objHandoverItem.ItemDetail_Status

            Case GeneralManager.GetHandoverItemDetailStatusPurchasing
                Dim blnDraft As Boolean = String.IsNullOrEmpty(objHandoverItem.Proc_PRNo)
                If Not String.IsNullOrEmpty(objHandoverItem.Proc_PRNo) Then
                    Dim strProcessStatus As String = PRManager.GetPRProcessFlag(objHandoverItem.Proc_PRNo, Nothing)
                    blnDraft = {GeneralManager.GetDraftPRStatus, GeneralManager.GetCancelledProcessedPRStatus, GeneralManager.GetCancelledNonProcessedPRStatus}.Contains(strProcessStatus)
                End If
                If blnDraft Then
                    Dim intIndex As Integer = lst.Items.IndexOf(lst.Items.FindByValue(GeneralManager.GetHandoverItemDetailStatusPendingCancel))
                    If intIndex > -1 Then lst.Items.RemoveAt(intIndex)
                Else
                    Dim intIndex As Integer = lst.Items.IndexOf(lst.Items.FindByValue(GeneralManager.GetHandoverItemDetailStatusCancel))
                    If intIndex > -1 Then lst.Items.RemoveAt(intIndex)
                End If

            Case GeneralManager.GetHandoverItemDetailStatusCancel
                If Not String.IsNullOrEmpty(objHandoverItem.Proc_PRNo) Then
                    Dim strCancelStatus As String = PRManager.GetPRProcessFlag(objHandoverItem.Proc_PRNo, Nothing)
                    If Not {GeneralManager.GetCancelledProcessedPRStatus, GeneralManager.GetCancelledNonProcessedPRStatus}.Contains(strCancelStatus) Then
                        Dim intIndex As Integer = lst.Items.IndexOf(lst.Items.FindByValue(GeneralManager.GetHandoverItemDetailStatusProcessing))
                        If intIndex > -1 Then lst.Items.RemoveAt(intIndex)
                    End If
                End If

            Case GeneralManager.GetHandoverItemDetailStatusPendingCancel
                If Not String.IsNullOrEmpty(objHandoverItem.Proc_PRNo) Then
                    Dim strCancelStatus As String = PRManager.GetPRProcessFlag(objHandoverItem.Proc_PRNo, Nothing)
                    If Not {GeneralManager.GetCancelledProcessedPRStatus, GeneralManager.GetCancelledNonProcessedPRStatus}.Contains(strCancelStatus) Then
                        Dim intIndex As Integer = lst.Items.IndexOf(lst.Items.FindByValue(GeneralManager.GetHandoverItemDetailStatusCancel))
                        If intIndex > -1 Then lst.Items.RemoveAt(intIndex)
                    End If
                End If
        End Select
    End Sub

    Protected Sub cvStatusDate_OnServerValidate(ByVal source As Object, ByVal args As ServerValidateEventArgs)
        Dim cvStatusDate As CustomValidator = CType(source, CustomValidator)
        Dim gvrRow As GridViewRow = CType(cvStatusDate.NamingContainer, GridViewRow)
        Dim txtStatusDate As TextBox = CType(gvrRow.FindControl("txtStatusDate"), TextBox)
        If txtStatusDate.Text <> "" Then
            If IsDate(txtStatusDate.Text) Then
                args.IsValid = True
            Else
                args.IsValid = False
            End If
        Else
            args.IsValid = True
        End If

    End Sub

    Protected Sub cvItemInfo_OnServerValidate(ByVal source As Object, ByVal args As ServerValidateEventArgs)
        Dim cvItemSysNo As CustomValidator = CType(source, CustomValidator)
        Dim gvrRow As GridViewRow = CType(cvItemSysNo.NamingContainer, GridViewRow)
        Dim txtItemSysNo As HiddenField = CType(gvrRow.FindControl("txtItemSysNo"), HiddenField)
        Dim txtItemCode As HiddenField = CType(gvrRow.FindControl("txtItemCode"), HiddenField)
        Dim lstItemDetailStatus As DropDownList = CType(gvrRow.FindControl("lstItemDetailStatus"), DropDownList)

        If txtItemSysNo.Value <> "" Then
            args.IsValid = True
        ElseIf lstItemDetailStatus.SelectedValue = GeneralManager.GetHandoverItemDetailStatusProcessing Or
      lstItemDetailStatus.SelectedValue = GeneralManager.GetHandoverItemDetailStatusPurchasing Then
            args.IsValid = True
        ElseIf txtItemCode.Value <> GeneralManager.GetItemMobilePhone And
            txtItemCode.Value <> GeneralManager.GetItemMobilePlan And
            txtItemCode.Value <> GeneralManager.GetItemCorporateCard And
            txtItemCode.Value <> GeneralManager.GetItemCarPark And
            txtItemCode.Value <> GeneralManager.GetItemBankTokenPhysical Then
            args.IsValid = True
        Else
            args.IsValid = False
        End If
    End Sub

    Protected Sub txtStatusDate_OnTextChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim txtStatusDate As TextBox = CType(sender, TextBox)
        If IsDate(txtStatusDate.Text) Then
            txtStatusDate.Text = Format(Convert.ToDateTime(txtStatusDate.Text), GeneralManager.GetDateTimeEntryFormatConfig)
        End If
    End Sub

    Protected Sub cvItemDetailStatus_OnServerValidate(ByVal source As Object, ByVal args As ServerValidateEventArgs)

        'this validation is commented out in markup

        Dim cvItemDetailStatus As CustomValidator = CType(source, CustomValidator)
        Dim gvrRow As GridViewRow = CType(cvItemDetailStatus.NamingContainer, GridViewRow)
        Dim txtItemDetailStatus As HiddenField = CType(gvrRow.FindControl("txtItemDetailStatus"), HiddenField)
        Dim lstItemDetailStatus As DropDownList = CType(gvrRow.FindControl("lstItemDetailStatus"), DropDownList)

        Dim objHandoverItem As HandoverItem = GetHandoverItemFromViewstate(gvrRow)
        If objHandoverItem Is Nothing Then
            args.IsValid = False
            Return
        End If

        'comparing previous & current status
        If objHandoverItem.ItemDetail_Status <> GeneralManager.GetHandoverItemDetailStatusProcessing And
       objHandoverItem.ItemDetail_Status <> GeneralManager.GetHandoverItemDetailStatusPurchasing And
       objHandoverItem.ItemDetail_Status <> GeneralManager.GetHandoverItemDetailStatusCancel And
       objHandoverItem.ItemDetail_Status <> GeneralManager.GetHandoverItemDetailStatusPendingPRReview And
      lstItemDetailStatus.SelectedValue = GeneralManager.GetHandoverItemDetailStatusProcessing Then
            args.IsValid = False
        ElseIf objHandoverItem.ItemDetail_Status <> GeneralManager.GetHandoverItemDetailStatusProcessing And
           objHandoverItem.ItemDetail_Status <> GeneralManager.GetHandoverItemDetailStatusPurchasing And
           objHandoverItem.ItemDetail_Status <> GeneralManager.GetHandoverItemDetailStatusPendingCollection And
            lstItemDetailStatus.SelectedValue = GeneralManager.GetHandoverItemDetailStatusPendingCollection Then
            args.IsValid = False
        ElseIf objHandoverItem.ItemDetail_Status <> GeneralManager.GetHandoverItemDetailStatusProcessing And
           objHandoverItem.ItemDetail_Status <> GeneralManager.GetHandoverItemDetailStatusPurchasing And
           objHandoverItem.ItemDetail_Status <> GeneralManager.GetHandoverItemDetailStatusPendingCollection And
           objHandoverItem.ItemDetail_Status <> GeneralManager.GetHandoverItemDetailStatusIssued And
            lstItemDetailStatus.SelectedValue = GeneralManager.GetHandoverItemDetailStatusIssued Then
            args.IsValid = False
        Else
            args.IsValid = True
        End If
    End Sub

    Protected Sub udpItemDetails_Load(sender As Object, e As EventArgs)
        If hdnSeq.Value <> "" And hdnUAMItemCode.Value <> "" And hdnProcItemID.Value <> "" And hdnProcItemName.Value <> "" Then
            Dim objItem As HandoverItem = GetHandoverItemFromViewstate(Nothing, hdnSeq.Value, hdnUAMItemCode.Value)
            objItem.Proc_ItemID = hdnProcItemID.Value
            objItem.Item_Info = hdnProcItemName.Value
            UpdateHandoverItemInViewstate(objItem)
            BindHandoverItemDetails()

            'reset hidden fields
            hdnSeq.Value = String.Empty
            hdnUAMItemCode.Value = String.Empty
            hdnProcItemID.Value = String.Empty
            hdnProcItemName.Value = String.Empty
        End If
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

        Dim txtCompanyCode As HiddenField = CType(frmHandoverItem.FindControl("txtCompanyCode"), HiddenField)
        Dim txtHandoverSysNo As HiddenField = CType(frmHandoverItem.FindControl("txtHandoverSysNo"), HiddenField)
        Dim objMessage As MessageObject = Nothing

        Call LockingManager.ExtendLockRecord(txtCompanyCode.Value, HandoverItemManager.GetHandoverItemObjectProperty().Section_ID, txtHandoverSysNo.Value, tmrSessionExpiration, txtStartSessionExpiration, objMessage)

    End Sub

    Private Sub CheckLockedRecord()

        '--------------------------------------------------------------------------------------------
        '---  1. This section checks whether or not record is being locked.                        ---
        '---  2. If not locked, then lock the record now.                                         ---
        '---  3. If locked, check whether was it locked by the same user. if yes then reactivate. ---
        '---  4. If locked by other people then check the expiration, if expire then release.     ---
        '---  5. If locked by other people and not expire, then pop-up a message.                 ---
        '---  6. Open a form which is the part of the previous for will be considered as          ---
        '---     continuing the previous lock                                                     ---
        '--------------------------------------------------------------------------------------------
        Dim objMessage As MessageObject = Nothing

        Try

            Dim objLocking As Locking = Nothing
            Dim txtCompanyCode As HiddenField = CType(frmHandoverItem.FindControl("txtCompanyCode"), HiddenField)
            Dim txtHandoverSysNo As HiddenField = CType(frmHandoverItem.FindControl("txtHandoverSysNo"), HiddenField)
            Dim strLockedMessage As String = ""

            Dim strSessionID As String = HandoverItemManager.GetHandoverItemObjectProperty().Section_ID
            Dim strRecordID As String = txtHandoverSysNo.Value

            objLocking = LockingManager.GetLocking(strSessionID, strRecordID, objMessage)
            Session("gSessionLogin").LockedSection_ID = strSessionID

            If (objLocking Is Nothing) Then '--- Lock the record
                Call SetEnableLockUnlockButton(True)
                Call LockingManager.LockRecord(txtCompanyCode.Value, HandoverItemManager.GetHandoverItemObjectProperty().Section_ID, txtHandoverSysNo.Value, tmrSessionExpiration, tmrSessionExtension, txtStartSessionExpiration, objMessage)

            Else '--- Reactivate previous locked-record
                If (objLocking.Using_Previous_Session = "Y") Then
                    Call SetEnableLockUnlockButton(True)
                    If HttpContext.Current.Session("gSessionLogin").LockedStarting_Time = "" Then
                        '--- Reactivate previous session
                        Call LockingManager.ReactivatePreviousLockRecord(objLocking.Company_Code, objLocking.Section_ID, objLocking.Record_ID, tmrSessionExpiration, tmrSessionExtension, txtStartSessionExpiration, objMessage)
                    Else
                        '--- Continue previous session
                        Call LockingManager.ContinueLockRecord(objLocking.Company_Code, objLocking.Section_ID, objLocking.Record_ID, tmrSessionExpiration, tmrSessionExtension, txtStartSessionExpiration, objMessage)
                    End If
                Else '--- Show locked-record message
                    GridInEditMode = False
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

            Dim txtCompanyCode As HiddenField = CType(frmHandoverItem.FindControl("txtCompanyCode"), HiddenField)
            Dim txtHandoverSysNo As HiddenField = CType(frmHandoverItem.FindControl("txtHandoverSysNo"), HiddenField)

            Call LockingManager.UnlockRecord(txtCompanyCode.Value, HandoverItemManager.GetHandoverItemObjectProperty().Section_ID, txtHandoverSysNo.Value, tmrSessionExpiration, tmrSessionExtension, objMessage)
            Session("gSessionLogin").LockedSection_ID = ""

        Catch ex As Exception

            Response.Redirect("MessagePage.aspx?msgcode=" & objMessage.MsgCode)

        End Try

    End Sub

#End Region

#Region "Restricted Objects"

    Private Sub CheckRestriction_EditMode_Screen()

        Call UserManager.GetIsRestrictedAccess("IHHD003", False)

    End Sub

    Private Sub CheckRestriction_EditMode_LockModeHandoverItemButton()

        Dim btnLockModeHandoverItem As Button = CType(frmHandoverItem.FindControl("btnLockModeHandoverItem"), Button)
        Dim txtStatus As HiddenField = CType(frmHandoverItem.FindControl("txtStatus"), HiddenField)

        'Not allow to edit if status is inactive
        If txtStatus.Value = GeneralManager.GetHandoverItemStatusInactive Or
      (UserManager.GetIsRestrictedAccess("IHHD007", True)) Or
      IsInsertForm Then
            btnLockModeHandoverItem.Visible = False
            btnLockModeHandoverItem.CssClass = "cssButtonMidDisabled"
        End If

    End Sub

    Private Sub CheckRestriction_EditMode_SaveHandoverItemButton()

        Dim btnSaveHandoverItem As Button = CType(frmHandoverItem.FindControl("btnSaveHandoverItem"), Button)
        If (UserManager.GetIsRestrictedAccess("IHHD005", True)) Then
            btnSaveHandoverItem.Visible = False
            btnSaveHandoverItem.CssClass = "cssButtonDisabled"
        End If

    End Sub

    Private Sub CheckRestriction_EditMode_SaveNewHandoverItemButton()

        '-----------------------------------------------------------------------------------------
        '---  1. Combination of AddNewHandoverItemButton and SaveHandoverItemButton.           ---
        '-----------------------------------------------------------------------------------------

        Dim btnSaveHandoverItem As Button = CType(frmHandoverItem.FindControl("btnSaveHandoverItem"), Button)

        If (UserManager.GetIsRestrictedAccess("IHHD004", True)) Or (UserManager.GetIsRestrictedAccess("IHHD005", True)) Then
            btnSaveHandoverItem.Visible = False
            btnSaveHandoverItem.CssClass = "cssButtonMidDisabled"
        End If

    End Sub

    Private Sub CheckRestriction_EditMode_DeleteHandoverItemButton()

        Dim btnDeleteHandoverItem As Button = CType(frmHandoverItem.FindControl("btnDeleteHandoverItem"), Button)
        Dim txtStatus As HiddenField = CType(frmHandoverItem.FindControl("txtStatus"), HiddenField)
        Dim txtEmployeeID As TextBox = CType(frmHandoverItem.FindControl("txtEmployeeID"), TextBox)
        Dim txtPurchaseFormPrintedDate As TextBox = CType(frmHandoverItem.FindControl("txtPurchaseFormPrintedDate"), TextBox)

        'Not allow to delete if status is closed or inactive
        If txtPurchaseFormPrintedDate.Text <> "" Or txtStatus.Value = GeneralManager.GetHandoverItemStatusClosed Or txtStatus.Value = GeneralManager.GetHandoverItemStatusInactive Or (UserManager.GetIsRestrictedAccess("IHHD006", True)) Then
            btnDeleteHandoverItem.Visible = False
            btnDeleteHandoverItem.CssClass = "cssButtonDisabled"
        End If

        Dim objMessage As MessageObject = Nothing
        Dim objEmp As Employee = EmployeeManager.GetEmployee(txtEmployeeID.Text, objMessage)
        If objEmp IsNot Nothing Then
            If objEmp.PhysicalLast_Date <> "" Then
                btnDeleteHandoverItem.Visible = False
                btnDeleteHandoverItem.CssClass = "cssButtonDisabled"
            End If
        End If

    End Sub

    Private Sub CheckRestriction_EditMode_AddNewHandoverItemButton()

        Dim btnAddNewHandoverItem As Button = CType(frmHandoverItem.FindControl("btnAddNewHandoverItem"), Button)

        If (UserManager.GetIsRestrictedAccess("IHHD004", True)) Then
            btnAddNewHandoverItem.Visible = False
            btnAddNewHandoverItem.CssClass = "cssButtonDisabled"
        End If


    End Sub

    Private Sub CheckRestriction_EditMode_AuditHandoverItemButton()

        Dim btnAuditHandoverItem As Button = CType(frmHandoverItem.FindControl("btnAuditHandoverItem"), Button)

        If (UserManager.GetIsRestrictedAccess("IHHD008", True)) Then
            btnAuditHandoverItem.Visible = False
            btnAuditHandoverItem.CssClass = "cssButtonDisabled"
        End If

    End Sub

    Private Sub CheckRestriction_EditMode_PrintPurchaseFormButton()

        Dim btnPrintPurchaseForm As Button = CType(frmHandoverItem.FindControl("btnPrintPurchaseForm"), Button)
        Dim txtPurchaseFormPrintedDate As TextBox = CType(frmHandoverItem.FindControl("txtPurchaseFormPrintedDate"), TextBox)
        Dim txtStatus As HiddenField = CType(frmHandoverItem.FindControl("txtStatus"), HiddenField)

        If UserManager.GetIsRestrictedAccess("IHHD010", True) Then
            btnPrintPurchaseForm.Visible = False
        ElseIf txtPurchaseFormPrintedDate.Text.Length > 0 Then
            btnPrintPurchaseForm.Visible = False
            btnPrintPurchaseForm.CssClass = "cssButtonLongDisabled"
        ElseIf txtStatus.Value = GeneralManager.GetHandoverItemStatusInactive Then
            btnPrintPurchaseForm.Visible = False
            btnPrintPurchaseForm.CssClass = "cssButtonLongDisabled"
        End If

    End Sub

    Private Sub CheckRestriction_EditMode_PrintHandoverFormButton()

        Dim btnPrintHandoverForm As Button = CType(frmHandoverItem.FindControl("btnPrintHandoverForm"), Button)
        Dim txtCanPrint As HiddenField = CType(frmHandoverItem.FindControl("txtCanPrint"), HiddenField)
        Dim txtStatus As HiddenField = CType(frmHandoverItem.FindControl("txtStatus"), HiddenField)

        If (UserManager.GetIsRestrictedAccess("IHHD009", True)) Then
            btnPrintHandoverForm.Visible = False
            btnPrintHandoverForm.CssClass = "cssButtonLongDisabled"
            'ElseIf CheckAllProcessingOrPurchasingOrPendingCollection() Then
        ElseIf CheckItemStatus({GeneralManager.GetHandoverItemDetailStatusProcessing, GeneralManager.GetHandoverItemDetailStatusPurchasing, GeneralManager.GetHandoverItemDetailStatusPendingCollection}.ToList()) Then
            btnPrintHandoverForm.Visible = False
            btnPrintHandoverForm.CssClass = "cssButtonLongDisabled"
        ElseIf txtStatus.Value = GeneralManager.GetHandoverItemStatusInactive Then
            btnPrintHandoverForm.Visible = False
            btnPrintHandoverForm.CssClass = "cssButtonLongDisabled"
        End If

    End Sub
    Private Sub CheckRestriction_EditMode_UnlockPurchaseFormButton()

        Dim btnUnlockPurchaseForm As Button = CType(frmHandoverItem.FindControl("btnunlockPurchaseForm"), Button)
        Dim txtPurchaseFormPrintedDate As TextBox = CType(frmHandoverItem.FindControl("txtPurchaseFormPrintedDate"), TextBox)
        Dim txtStatus As HiddenField = CType(frmHandoverItem.FindControl("txtStatus"), HiddenField)
        Dim txtItemProviderCode As HiddenField = CType(frmHandoverItem.FindControl("txtItemProviderCode"), HiddenField)

        If (UserManager.GetIsRestrictedAccess("IHHD011", True) Or txtPurchaseFormPrintedDate.Text.Length <= 0) Then
            btnUnlockPurchaseForm.Visible = False
        ElseIf txtStatus.Value = GeneralManager.GetHandoverItemStatusInactive Then
            btnUnlockPurchaseForm.Visible = False
        End If

    End Sub

    Private Sub CheckRestriction_RaisePRButton()

        Dim btnRaisePR As Button = CType(frmHandoverItem.FindControl("btnRaisePR"), Button)
        Dim txtEmployeeID As TextBox = CType(frmHandoverItem.FindControl("txtEmployeeID"), TextBox)
        Dim txtItemProviderCode As HiddenField = CType(frmHandoverItem.FindControl("txtItemProviderCode"), HiddenField)

        If ViewState("ClickRaisePR") IsNot Nothing Then
            If CBool(ViewState("ClickRaisePR")) Then
                btnRaisePR.Visible = False
                btnRaisePR.CssClass = "cssButtonLongDisabled"
            End If
        Else
            Dim txtHandoverSysNo As HiddenField = CType(frmHandoverItem.FindControl("txtHandoverSysNo"), HiddenField)
            Dim txtRequestSysNo As HiddenField = CType(frmHandoverItem.FindControl("txtRequestSysNo"), HiddenField)
            Dim lstHandoverItemDetail As List(Of HandoverItem) = HandoverItemManager.GetHandoverItemDetails(txtHandoverSysNo.Value, txtRequestSysNo.Value, Nothing, "")
            Dim blnProcItem As Boolean = False
            Dim blnProcessing As Boolean = False
            For Each obj In lstHandoverItemDetail
                blnProcItem = blnProcItem Or Not String.IsNullOrEmpty(obj.Proc_ItemID)
                blnProcessing = blnProcessing Or (obj.ItemDetail_Status = GeneralManager.GetHandoverItemDetailStatusProcessing)
            Next
            If Not (Not (String.IsNullOrEmpty(GeneralManager.GetProcCustomerID(txtEmployeeID.Text))) AndAlso blnProcessing AndAlso txtItemProviderCode.Value = GeneralManager.GetItemProviderITCode) Then
                btnRaisePR.Visible = False
                btnRaisePR.CssClass = "cssButtonLongDisabled"
            Else
                btnRaisePR.Visible = True
                btnRaisePR.CssClass = "cssButtonLong"
            End If
        End If
    End Sub

    Private Sub CheckRestriction_SubmitforApprovalButton()
        Dim btnRaisePR As Button = CType(frmHandoverItem.FindControl("btnRaisePR"), Button)
        Dim btnSubmitforApproval As Button = CType(frmHandoverItem.FindControl("btnSubmitforApproval"), Button)
        Dim txtItemProviderCode As HiddenField = CType(frmHandoverItem.FindControl("txtItemProviderCode"), HiddenField)

        If ViewState("ClickRaisePR") IsNot Nothing Then
            If CBool(ViewState("ClickRaisePR")) Then
                btnSubmitforApproval.Visible = True
                btnSubmitforApproval.CssClass = "cssButtonLong"
            Else
                btnSubmitforApproval.Visible = False
                btnSubmitforApproval.CssClass = "cssButtonLongDisabled"
            End If
        Else
            btnSubmitforApproval.Visible = False
            btnSubmitforApproval.CssClass = "cssButtonLongDisabled"

            'If btnRaisePR.Visible Then
            '  btnSubmitforApproval.Visible = False
            '  btnSubmitforApproval.CssClass = "cssButtonLongDisabled"
            'Else
            '  Dim txtHandoverSysNo As HiddenField = CType(frmHandoverItem.FindControl("txtHandoverSysNo"), HiddenField)
            '  Dim txtRequestSysNo As HiddenField = CType(frmHandoverItem.FindControl("txtRequestSysNo"), HiddenField)
            '  Dim lstHandoverItemDetail As List(Of HandoverItem) = HandoverItemManager.GetHandoverItemDetails(txtHandoverSysNo.Value, txtRequestSysNo.Value, Nothing, "")
            '  Dim blnProcessing As Boolean = False
            '  For Each obj In lstHandoverItemDetail
            '    blnProcessing = blnProcessing Or (obj.ItemDetail_Status = GeneralManager.GetHandoverItemDetailStatusProcessing)
            '  Next
            '  If blnProcessing AndAlso txtItemProviderCode.Value = GeneralManager.GetItemProviderITCode Then
            '    btnSubmitforApproval.Visible = True
            '    btnSubmitforApproval.CssClass = "cssButtonLong"
            '  Else
            '    btnSubmitforApproval.Visible = False
            '    btnSubmitforApproval.CssClass = "cssButtonLongDisabled"
            '  End If
            'End If
        End If
    End Sub

    Private Sub CheckRestriction_bankTokenType()

        Dim objMessage As MessageObject = Nothing
        Dim txtItemProviderCode As HiddenField = CType(frmHandoverItem.FindControl("txtItemProviderCode"), HiddenField)
        Dim txtRequestSysNo As HiddenField = CType(frmHandoverItem.FindControl("txtRequestSysNo"), HiddenField)

        If txtItemProviderCode.Value = GeneralManager.GetItemProviderCorporateSecretaryCode Then
            Dim BankTokenRequestType = ItemBankTokenManager.GetRequestItemBankTokenType(txtRequestSysNo.Value, objMessage)

            btnLockModeHandoverItem_disabled(False)

            If (BankTokenRequestType = "Payroll") Then
                If lsUserList.Any(Function(s) s.Group_Code.ToUpper() = GeneralManager.GetGroupBTPayroll.ToUpper()) = True Then
                    Call btnLockModeHandoverItem_disabled(True)
                End If
            ElseIf (BankTokenRequestType = "Non-Payroll") Then
                If lsUserList.Any(Function(s) s.Group_Code.ToUpper() = GeneralManager.GetGroupBTNonePayroll.ToUpper()) = True Then
                    Call btnLockModeHandoverItem_disabled(True)
                End If
            Else
                If lsUserList.Any(Function(s) s.Group_Code.ToUpper() = GeneralManager.GetGroupItemProviderCS) = True Then
                    Call btnLockModeHandoverItem_disabled(True)
                End If
            End If
        End If



    End Sub

    Private Sub btnLockModeHandoverItem_disabled(ByVal isAllow As Boolean)

        Dim btnLockModeHandoverItem As Button = CType(frmHandoverItem.FindControl("btnLockModeHandoverItem"), Button)

        If (isAllow) Then
            btnLockModeHandoverItem.Visible = True
            btnLockModeHandoverItem.CssClass = "cssButton"
        Else
            btnLockModeHandoverItem.Visible = False
            btnLockModeHandoverItem.CssClass = "cssButtonMidDisabled"
        End If



    End Sub

#End Region

#Region "Properties"

    Public Property GridInEditMode() As Boolean
        Get
            Return CBool(ViewState("_grid_inEditMode"))
        End Get
        Set(ByVal rBlnValue As Boolean)
            ViewState("_grid_inEditMode") = rBlnValue
        End Set
    End Property

    Public Property IsInsertForm() As Boolean
        Get
            Return IIf(ViewState("_insert_form") Is Nothing, False, CBool(ViewState("_insert_form")))
        End Get
        Set(ByVal rBlnValue As Boolean)
            ViewState("_insert_form") = rBlnValue
        End Set
    End Property


#End Region



End Class


