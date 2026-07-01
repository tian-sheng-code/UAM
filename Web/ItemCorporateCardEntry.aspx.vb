Imports System.IO
Imports System.Collections.Generic

Partial Class ItemCorporateCardEntry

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
            Dim lblBank As Label = CType(frmMaster.FindControl("lblBank"), Label)
            Dim lblCardNo As Label = CType(frmMaster.FindControl("lblCardNo"), Label)
            Dim lblCardType As Label = CType(frmMaster.FindControl("lblCardType"), Label)
            Dim lblDisplayedName As Label = CType(frmMaster.FindControl("lblDisplayedName"), Label)
            Dim lblCardHolderName As Label = CType(frmMaster.FindControl("lblCardHolderName"), Label)
            Dim lblExpiryDate As Label = CType(frmMaster.FindControl("lblExpiryDate"), Label)
            Dim lblCardIssuanceDate As Label = CType(frmMaster.FindControl("lblCardIssuanceDate"), Label)
            Dim lblCreditLimit As Label = CType(frmMaster.FindControl("lblCreditLimit"), Label)
            Dim lblCurrency As Label = CType(frmMaster.FindControl("lblCurrency"), Label)
            Dim lblStatus As Label = CType(frmMaster.FindControl("lblStatus"), Label)
            Dim lblRemark As Label = CType(frmMaster.FindControl("lblRemark"), Label)

            Dim btnSave As Button = CType(frmMaster.FindControl("btnSave"), Button)
            Dim btnSaveNew As Button = CType(frmMaster.FindControl("btnSaveNew"), Button)
            Dim btnClose As Button = CType(frmMaster.FindControl("btnClose"), Button)

            Dim rfvCompany As RequiredFieldValidator = CType(frmMaster.FindControl("rfvCompany"), RequiredFieldValidator)
            Dim rfvBank As RequiredFieldValidator = CType(frmMaster.FindControl("rfvBank"), RequiredFieldValidator)
            Dim rfvCardNo As RequiredFieldValidator = CType(frmMaster.FindControl("rfvCardNo"), RequiredFieldValidator)
            Dim revCardNo As RegularExpressionValidator = CType(frmMaster.FindControl("revCardNo"), RegularExpressionValidator)
            Dim rfvCardType As RequiredFieldValidator = CType(frmMaster.FindControl("rfvCardType"), RequiredFieldValidator)
            Dim rfvDisplayedName As RequiredFieldValidator = CType(frmMaster.FindControl("rfvDisplayedName"), RequiredFieldValidator)
            Dim rfvCardHolderName As RequiredFieldValidator = CType(frmMaster.FindControl("rfvCardHolderName"), RequiredFieldValidator)
            Dim rfvIssuedFromBankDate As RequiredFieldValidator = CType(frmMaster.FindControl("rfvIssuedFromBankDate"), RequiredFieldValidator)
            Dim rfvExpiryDate As RequiredFieldValidator = CType(frmMaster.FindControl("rfvExpiryDate"), RequiredFieldValidator)
            Dim rfvCreditLimit As RequiredFieldValidator = CType(frmMaster.FindControl("rfvCreditLimit"), RequiredFieldValidator)
            Dim cfvCreditLimit As CompareValidator = CType(frmMaster.FindControl("cfvCreditLimit"), CompareValidator)
            Dim rgvCreditLimit As RangeValidator = CType(frmMaster.FindControl("rgvCreditLimit"), RangeValidator)
            Dim rfvCurrency As RequiredFieldValidator = CType(frmMaster.FindControl("rfvCurrency"), RequiredFieldValidator)
            Dim rfvStatus As RequiredFieldValidator = CType(frmMaster.FindControl("rfvStatus"), RequiredFieldValidator)
            Dim revRemark As RegularExpressionValidator = CType(frmMaster.FindControl("revRemark"), RegularExpressionValidator)

            '--- Set Language
            lblPageTitle.Text = Resources.Caption.ScreenItemCorporateCardEntry
            lblItem.Text = Resources.Caption.Item
            txtItem.Text = Resources.Caption.ItemCorporateCardDescription
            lblCode.Text = Resources.Caption.ItemCorporateCardCode
            lblCompany.Text = Resources.Caption.ItemCorporateCardCompany
            lblBank.Text = Resources.Caption.ItemCorporateCardBank
            lblCardNo.Text = Resources.Caption.ItemCorporateCardCardNo
            lblCardType.Text = Resources.Caption.ItemCorporateCardCardType
            lblDisplayedName.Text = Resources.Caption.ItemCorporateCardDisplayedName
            lblCardHolderName.Text = Resources.Caption.ItemCorporateCardCardholderName
            lblExpiryDate.Text = Resources.Caption.ItemCorporateCardExpiryDate
            lblCardIssuanceDate.Text = Resources.Caption.ItemCorporateCardIssuanceDate
            lblCreditLimit.Text = Resources.Caption.ItemCorporateCardCreditLimit
            lblCurrency.Text = Resources.Caption.ItemCorporateCardCurrency
            lblStatus.Text = Resources.Caption.ItemCorporateCardStatus
            lblRemark.Text = Resources.Caption.ItemCorporateCardRemark

            btnSave.Text = Resources.Caption.ButtonSave
            btnSaveNew.Text = Resources.Caption.ButtonSaveNew
            btnClose.Text = Resources.Caption.ButtonClose

            rfvCompany.ErrorMessage = Resources.Message.ItemCorporateCardCompanyRequired
            rfvBank.ErrorMessage = Resources.Message.ItemCorporateCardBankRequired
            rfvCardNo.ErrorMessage = Resources.Message.ItemCorporateCardCardNoRequired
            revCardNo.ErrorMessage = Resources.Message.ItemCorporateCardCardNoInvalid
            rfvCardType.ErrorMessage = Resources.Message.ItemCorporateCardCardTypeRequired
            rfvDisplayedName.ErrorMessage = Resources.Message.ItemCorporateCardDisplayedNameRequired
            rfvCardHolderName.ErrorMessage = Resources.Message.ItemCorporateCardCardHolderNameRequired
            rfvIssuedFromBankDate.ErrorMessage = Resources.Message.IssuedDateRequired
            rfvExpiryDate.ErrorMessage = Resources.Message.ItemCorporateCardExpiryDateRequired
            rfvCreditLimit.ErrorMessage = Resources.Message.ItemCorporateCardCreditLimitRequired
            cfvCreditLimit.ErrorMessage = Resources.Message.ItemCorporateCardCreditLimitInvalid
            rgvCreditLimit.ErrorMessage = Resources.Message.ItemCorporateCardCreditLimitInvalidRange
            rfvCurrency.ErrorMessage = Resources.Message.ItemCorporateCardCurrencyRequired
            rfvStatus.ErrorMessage = Resources.Message.ItemCorporateCardStatusRequired
            revRemark.ErrorMessage = Resources.Message.ItemCorporateCardRemarkMaxChars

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

                '--- Set Language
                litDeleteConfirmation.Text = Resources.Message.DeleteConfirmation
                btnDelete.Text = Resources.Caption.ButtonDelete
                btnAddNew.Text = Resources.Caption.ButtonAddNew
                btnDeleteOK.Text = Resources.Caption.ButtonDelete
                btnDeleteCancel.Text = Resources.Caption.ButtonCancel
                btnAudit.Text = Resources.Caption.ButtonAudit
                btnPrint.Text = Resources.Caption.ButtonPrint
                lblDeleteTitle.Text = Resources.Caption.Confirmation

            Else '--- NEW

                '--- Control Declarations
                Dim rfvCode As RequiredFieldValidator = CType(frmMaster.FindControl("rfvCode"), RequiredFieldValidator)
                Dim revCode As RegularExpressionValidator = CType(frmMaster.FindControl("revCode"), RegularExpressionValidator)

                '--- Set Language
                rfvCode.ErrorMessage = Resources.Message.ItemCorporateCardCodeRequired
                revCode.ErrorMessage = Resources.Message.ItemCorporateCardCodeInvalid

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

        If (frmMaster.CurrentMode = FormViewMode.Edit) Then '--- EDIT

        Else '--- NEW

            '--- Control Declarations
            Dim revCode As RegularExpressionValidator = CType(frmMaster.FindControl("revCode"), RegularExpressionValidator)

            '--- Set expression
            revCode.ValidationExpression = GeneralManager.GetRegularExpressionValidatorURLConfig

        End If

        Dim txtIssuedFromBankDate As TextBox = CType(frmMaster.FindControl("txtIssuedFromBankDate"), TextBox)
        Dim txtExpiryDate As TextBox = CType(frmMaster.FindControl("txtExpiryDate"), TextBox)
        Dim revCardNo As RegularExpressionValidator = CType(frmMaster.FindControl("revCardNo"), RegularExpressionValidator)

        'txtExpiryDate.Attributes.Add("readonly", "readonly")
        'txtExpiryDate.Attributes.Add("readonly", "readonly")
        revCardNo.ValidationExpression = GeneralManager.GetRegularExpressionValidatorNumbersConfig


    End Sub

#End Region

#Region "Item Inserting, Updating, Deleting"

    Protected Sub frmMaster_ItemInserting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewInsertEventArgs) Handles frmMaster.ItemInserting

        Dim txtSaveNew As HiddenField = CType(frmMaster.FindControl("txtSaveNew"), HiddenField)
        Dim lstStatus As DropDownList = CType(frmMaster.FindControl("lstStatus"), DropDownList)
        txtSaveNew.Value = e.CommandArgument

        e.Values("Action") = "INSERT"
        e.Values("Company_Code") = GeneralManager.GetCurrentCompanyCode
        e.Values("Status") = lstStatus.SelectedValue

    End Sub

    Protected Sub frmMaster_ItemUpdating(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewUpdateEventArgs) Handles frmMaster.ItemUpdating

        Dim txtSaveNew As HiddenField = CType(frmMaster.FindControl("txtSaveNew"), HiddenField)
        Dim lstCompany As DropDownList = CType(frmMaster.FindControl("lstCompany"), DropDownList)
        Dim lstStatus As DropDownList = CType(frmMaster.FindControl("lstStatus"), DropDownList)

        Dim txtRemark As TextBox = CType(frmMaster.FindControl("txtRemark"), TextBox)
        Dim txtlstStatus As HiddenField = CType(frmMaster.FindControl("txtlstStatus"), HiddenField)
        Dim txtDisposalSourceCode As HiddenField = CType(frmMaster.FindControl("txtDisposalSourceCode"), HiddenField)
        Dim txtDisposalDate As HiddenField = CType(frmMaster.FindControl("txtDisposalDate"), HiddenField)
        Dim txtDisposalRemark As HiddenField = CType(frmMaster.FindControl("txtDisposalRemark"), HiddenField)

        If txtlstStatus.Value <> lstStatus.SelectedValue Then
            If lstStatus.SelectedValue = GeneralManager.GetItemMobilePhoneStatusDisposed Then
                e.NewValues("Disposal_Source_Code") = GeneralManager.GetDisposalSource_MasterScreen
                e.NewValues("Disposal_Date") = Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)
                e.NewValues("Disposal_Remark") = txtRemark.Text
            Else
                e.NewValues("Disposal_Source_Code") = txtDisposalSourceCode.Value
                e.NewValues("Disposal_Date") = txtDisposalDate.Value
                e.NewValues("Disposal_Remark") = txtRemark.Text
            End If
        End If
        txtSaveNew.Value = e.CommandArgument

        e.NewValues("Action") = "UPDATE"
        e.NewValues("OwnedCompany_Code") = lstCompany.SelectedValue
        e.NewValues("Status") = lstStatus.SelectedValue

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
            If (txtSaveNew.Value = "SaveNew") Then
                Call btnAddNew_Click()
            Else
                Call BackToBrowsePage()
            End If
        Else
            Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(e.ReturnValue.MsgCode), e.ReturnValue.MsgType)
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
        Response.Redirect("ItemCorporateCardEntry.aspx")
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

        Response.Redirect("ItemCorporateCardAudit.aspx?id=" & txtCode.Text)

    End Sub

    Protected Sub btnPrint_Click()

        Dim txtCode As TextBox = CType(frmMaster.FindControl("txtCode"), TextBox)

    End Sub

#End Region

#Region "Sub / Function"

    Private Sub BackToBrowsePage()

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns to Browser Page.                                          ---
        '-----------------------------------------------------------------------------------------

        Response.Redirect("ItemCorporateCardBrowse.aspx")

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


        btnSave.Visible = rBlnValue
        btnSaveNew.Visible = rBlnValue
        btnDelete.Visible = rBlnValue
        btnAddNew.Visible = Not rBlnValue
        btnAudit.Visible = Not rBlnValue
        btnPrint.Visible = Not rBlnValue
        btnClose.Visible = Not rBlnValue

        btnSave.CssClass = IIf(rBlnValue, "cssButton", "cssButtonDisabled")
        btnSaveNew.CssClass = IIf(rBlnValue, "cssButtonMid", "cssButtonMidDisabled")
        btnDelete.CssClass = IIf(rBlnValue, "cssButton", "cssButtonDisabled")
        btnAddNew.CssClass = IIf(rBlnValue, "cssButtonDisabled", "cssButton")
        btnAudit.CssClass = IIf(rBlnValue, "cssButtonDisabled", "cssButton")
        btnPrint.CssClass = IIf(rBlnValue, "cssButtonDisabled", "cssButton")
        btnClose.CssClass = IIf(rBlnValue, "cssButtonDisabled", "cssButton")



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


        ''disable head if status is issued
        Dim lstStatus As DropDownList = CType(frmMaster.FindControl("lstStatus"), DropDownList)
        Dim tblNoneEdit As HtmlTable = CType(frmMaster.FindControl("tblNoneEdit"), HtmlTable)
        Dim AllowEdit As Boolean = False

        If rBlnValue Then
            If (lstStatus.SelectedValue = "P" Or lstStatus.SelectedValue = "C" Or lstStatus.SelectedValue = "I") Then
                'LockingManager.LockInput(Me.Master)
                AllowEdit = False
            Else
                AllowEdit = True
            End If

        Else
            AllowEdit = False
        End If

        If tblNoneEdit IsNot Nothing Then
            For Each row As HtmlTableRow In tblNoneEdit.Rows
                For Each cell As Control In row.Cells
                    LockingManager.SetEnableDisableObjectOnForm(cell, AllowEdit)
                Next
            Next
        End If


        Dim txtExpiryDate As TextBox = CType(frmMaster.FindControl("txtExpiryDate"), TextBox)
        Dim txtIssuedFromBankDate As TextBox = CType(frmMaster.FindControl("txtIssuedFromBankDate"), TextBox)
        Dim txtCreditLimit As TextBox = CType(frmMaster.FindControl("txtCreditLimit"), TextBox)
        Dim txtRemark As TextBox = CType(frmMaster.FindControl("txtRemark"), TextBox)

        If Not (txtExpiryDate Is Nothing) Then
            txtExpiryDate.Enabled = rBlnValue
            txtExpiryDate.ReadOnly = Not rBlnValue
        End If

        If Not (txtIssuedFromBankDate Is Nothing) Then
            txtIssuedFromBankDate.Enabled = rBlnValue
            txtIssuedFromBankDate.ReadOnly = Not rBlnValue
        End If

        If Not (txtCreditLimit Is Nothing) Then
            txtCreditLimit.Enabled = rBlnValue
            txtCreditLimit.ReadOnly = Not rBlnValue
        End If

        If Not (txtRemark Is Nothing) Then
            txtRemark.Enabled = rBlnValue
            txtRemark.ReadOnly = Not rBlnValue
        End If

    End Sub

    Private Sub ShowPopupMessage(ByVal rStrMessage As String, ByVal rStrMsgType As String)
        Dim mstCommonPage As CommonMasterPage = Me.Master
        mstCommonPage.ShowPopup(rStrMessage, rStrMsgType)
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
                    If lst.ID = "lstStatus" Then strDesc = MasterManager.GetMaster(txt.Value, "SYSITEMCORPORATECARDHEADSTATUS", Nothing).Description
                    lst.Items.Add(New ListItem(strDesc, txt.Value))
                    lst.SelectedIndex = lst.Items.Count - 1
                End Try
            End If
        Else
            GeneralManager.AddBlankDropDown(lst, String.Empty)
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

        Dim txtCompanyCode As HiddenField = CType(frmMaster.FindControl("txtCompanyCode"), HiddenField)
        Dim txtSourceTable As HiddenField = CType(frmMaster.FindControl("txtSourceTable"), HiddenField)
        Dim txtCode As TextBox = CType(frmMaster.FindControl("txtCode"), TextBox)
        Dim objMessage As MessageObject = Nothing

        objMessage = New MessageObject()
        Call LockingManager.ExtendLockRecord(txtCompanyCode.Value, ItemCorporateCardManager.GetItemCorporateCardObjectProperty().Section_ID, txtCode.Text, tmrSessionExpiration, txtStartSessionExpiration, objMessage)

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

            Dim strSessionID As String = ItemCorporateCardManager.GetItemCorporateCardObjectProperty().Section_ID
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

            Call LockingManager.UnlockRecord(txtCompanyCode.Value, ItemCorporateCardManager.GetItemCorporateCardObjectProperty().Section_ID, txtCode.Text, tmrSessionExpiration, tmrSessionExtension, objMessage)
        Catch ex As Exception

            Response.Redirect("MessagePage.aspx?msgcode=" & objMessage.MsgCode)

        End Try

    End Sub

#End Region

#Region "Restricted Objects"

    Private Sub CheckRestriction_InsertMode_Screen()

        Call UserManager.GetIsRestrictedAccess("CCHD002", False)

    End Sub

    Private Sub CheckRestriction_EditMode_Screen()

        Call UserManager.GetIsRestrictedAccess("CCHD003", False)

    End Sub

    Private Sub CheckRestriction_EditMode_LockModeButton()

        Dim btnLockMode As Button = CType(frmMaster.FindControl("btnLockMode"), Button)

        If (UserManager.GetIsRestrictedAccess("CCHD007", True)) Then
            btnLockMode.Enabled = False
            btnLockMode.CssClass = "cssButtonDisabledMid"
        End If

    End Sub

    Private Sub CheckRestriction_EditMode_SaveButton()

        Dim btnSave As Button = CType(frmMaster.FindControl("btnSave"), Button)

        If (UserManager.GetIsRestrictedAccess("CCHD005", True)) Then
            btnSave.Visible = False
            btnSave.CssClass = "cssButtonDisabled"
        End If

    End Sub

    Private Sub CheckRestriction_EditMode_SaveNewButton()

        '-----------------------------------------------------------------------------------------
        '---  1. Combination of AddNewMasterButton and SaveMasterButton.                       ---
        '-----------------------------------------------------------------------------------------

        Dim btnSaveNew As Button = CType(frmMaster.FindControl("btnSaveNew"), Button)

        If (UserManager.GetIsRestrictedAccess("CCHD004", True)) Or (UserManager.GetIsRestrictedAccess("HPHD005", True)) Then
            btnSaveNew.Visible = False
            btnSaveNew.CssClass = "cssButtonMidDisabled"
        End If

    End Sub

    Private Sub CheckRestriction_EditMode_DeleteButton()

        Dim btnDelete As Button = CType(frmMaster.FindControl("btnDelete"), Button)

        If (UserManager.GetIsRestrictedAccess("CCHD006", True)) Then
            btnDelete.Visible = False
            btnDelete.CssClass = "cssButtonDisabled"
        End If

    End Sub

    Private Sub CheckRestriction_EditMode_AddNewButton()

        Dim btnAddNew As Button = CType(frmMaster.FindControl("btnAddNew"), Button)

        If (UserManager.GetIsRestrictedAccess("CCHD004", True)) Then
            btnAddNew.Visible = False
            btnAddNew.CssClass = "cssButtonDisabled"
        End If

    End Sub

    Private Sub CheckRestriction_EditMode_AuditButton()

        Dim btnAudit As Button = CType(frmMaster.FindControl("btnAudit"), Button)

        If (UserManager.GetIsRestrictedAccess("CCHD008", True)) Then
            btnAudit.Visible = False
            btnAudit.CssClass = "cssButtonDisabled"
        End If

    End Sub

    Private Sub CheckRestriction_EditMode_PrintButton()

        Dim btnPrint As Button = CType(frmMaster.FindControl("btnPrint"), Button)

        If (UserManager.GetIsRestrictedAccess("CCHD009", True)) Then
            btnPrint.Visible = False
            btnPrint.CssClass = "cssButtonDisabled"
        End If

    End Sub

#End Region

End Class

