Imports System.Data.SqlClient



Partial Class RequestItemEntry
    Inherits BasePage

    Dim blnQuantityChecking As Boolean
    Dim blnSelectedItem As Boolean
    Dim blnDraft As Boolean = False
    Dim blnIsSubscriptionOnly As Boolean = False
    Dim objEmployee As Employee = New Employee
    Dim lstEmployeeEmail As List(Of Employee) = Nothing
    Dim lsobjRequestItem As List(Of RequestItem) = New List(Of RequestItem)







#Region "Page Standard"

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        '-----------------------------------------------------------------------------------------
        '---  1. Called when the page is being loaded.                                         ---
        '-----------------------------------------------------------------------------------------
        ViewState("bindgrid") = Nothing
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



            Session("CheckboxReload") = False
            If Request.QueryString("id") IsNot Nothing Then
                If (HttpUtility.UrlEncode(Request.QueryString("id")) = Request.QueryString("id")) And Request.QueryString("id") <> "" Then
                    frmRequestItem.DefaultMode = FormViewMode.Edit
                    frmRequestItem.DataBind()
                Else
                    frmRequestItem.DefaultMode = FormViewMode.Insert
                    LockingManager.SetEnableDisableMenu(Me.Master, False)
                    ExecutePageLoad()
                End If
            Else
                frmRequestItem.DefaultMode = FormViewMode.Insert
                LockingManager.SetEnableDisableMenu(Me.Master, False)
                ExecutePageLoad()
            End If
            If Request.QueryString("sb") IsNot Nothing Then

                HideAllButton()
            End If

            If Not (Request.QueryString("TransferDeptEid") Is Nothing) Then
                HideAllButton()
                ShowPopupMessage($"The selected employee ({Request.QueryString("TransferDeptEid")}) is currently in the process of transferring departments. Item requests are not allowed due to this ongoing transfer process.", "I")

            End If

            If (frmRequestItem.DefaultMode = FormViewMode.Edit) And (frmRequestItem.DataItemCount = 0) Then
                GeneralManager.RedirectToErrorPage()
            End If

            Dim txtSelectedUserID As HiddenField = CType(frmRequestItem.FindControl("txtSelectedUserID"), HiddenField)
            Dim gppUser As TextBoxPopup = CType(frmRequestItem.FindControl("gppUser"), TextBoxPopup)
            If txtSelectedUserID IsNot Nothing Then gppUser.TargetControlID = txtSelectedUserID.ClientID


        End If

    End Sub

    Private Sub SetHandler()
        If (frmRequestItem.CurrentMode = FormViewMode.Edit) Then
            AddHandler popShowSessionExpirationPopup.btnOK_Click, AddressOf SessionExpirationOK
            AddHandler popShowSessionExtensionPopup.btnOK_Click, AddressOf SessionExtensionOK
        End If
    End Sub

    Protected Sub frmRequestItem_DataBound() Handles frmRequestItem.DataBound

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
            Dim lblPageTitle As Label = CType(frmRequestItem.FindControl("lblPageTitle"), Label)
            Dim lblEmployeeName As Label = CType(frmRequestItem.FindControl("lblEmployeeName"), Label)
            Dim lblRequestCategory As Label = CType(frmRequestItem.FindControl("lblRequestCategory"), Label)
            Dim lblEmployeeID As Label = CType(frmRequestItem.FindControl("lblEmployeeID"), Label)
            Dim lblCompany As Label = CType(frmRequestItem.FindControl("lblCompany"), Label)
            Dim lblReportingTo As Label = CType(frmRequestItem.FindControl("lblReportingTo"), Label)
            Dim lblEmailAccount As Label = CType(frmRequestItem.FindControl("lblEmailAccount"), Label)
            Dim lblDepartment As Label = CType(frmRequestItem.FindControl("lblDepartment"), Label)
            Dim lblHOD As Label = CType(frmRequestItem.FindControl("lblHOD"), Label)

            Dim lblSaveRequestItemTitle As Label = CType(frmRequestItem.FindControl("pnlSaveRequestItem").FindControl("lblSaveRequestItemTitle"), Label)
            Dim lblNewItemRequestTitle As Label = CType(frmRequestItem.FindControl("pnlNewItemRequest").FindControl("lblNewItemRequestTitle"), Label)
            Dim lblNewItemRevokeTitle As Label = CType(frmRequestItem.FindControl("pnlNewItemRevoke").FindControl("lblNewItemRevokeTitle"), Label)
            Dim lblShowLentItemTitle As Label = CType(frmRequestItem.FindControl("pnlShowLentItem").FindControl("lblShowLentItemTitle"), Label)
            Dim lblLentItemTitle As Label = CType(frmRequestItem.FindControl("pnlShowLentItem").FindControl("lblLentItemTitle"), Label)


            Dim btnShowLentItem As Button = CType(frmRequestItem.FindControl("btnShowLentItem"), Button)
            Dim btnSaveAsDraft As Button = CType(frmRequestItem.FindControl("btnSaveAsDraft"), Button)
            Dim btnSaveRequestItem As Button = CType(frmRequestItem.FindControl("btnSaveRequestItem"), Button)
            Dim btnCloseRequestItem As Button = CType(frmRequestItem.FindControl("btnCloseRequestItem"), Button)

            Dim btnSaveRequestItemOK As Button = CType(frmRequestItem.FindControl("pnlSaveRequestItem").FindControl("btnSaveRequestItemOK"), Button)
            Dim btnSaveRequestItemCancel As Button = CType(frmRequestItem.FindControl("pnlSaveRequestItem").FindControl("btnSaveRequestItemCancel"), Button)
            Dim btnShowLentItemCancel As Button = CType(frmRequestItem.FindControl("pnlShowLentItem").FindControl("btnShowLentItemCancel"), Button)
            Dim btnBankTokenSaveRequestItemSubmit As Button = CType(frmRequestItem.FindControl("pnlBankTokenSaveRequestItem").FindControl("btnBankTokenSaveRequestItemSubmit"), Button)
            Dim btnBankTokenSaveRequestItemCancel As Button = CType(frmRequestItem.FindControl("pnlBankTokenSaveRequestItem").FindControl("btnBankTokenSaveRequestItemCancel"), Button)

            Dim tpIT As AjaxControlToolkit.TabPanel = CType(frmRequestItem.FindControl("tcRequestItem").FindControl("tpIT"), AjaxControlToolkit.TabPanel)
            Dim tpHR As AjaxControlToolkit.TabPanel = CType(frmRequestItem.FindControl("tcRequestItem").FindControl("tpHR"), AjaxControlToolkit.TabPanel)
            Dim tpCS As AjaxControlToolkit.TabPanel = CType(frmRequestItem.FindControl("tcRequestItem").FindControl("tpCS"), AjaxControlToolkit.TabPanel)

            btnSaveRequestItemOK.Attributes.Add("onClick", "this.disabled = true; this.className='cssButtonDisabled'; " + ClientScript.GetPostBackEventReference(btnSaveRequestItemOK, Nothing) + "; document.getElementById('" & btnSaveRequestItemCancel.ClientID & "').disabled = true; document.getElementById('" & btnSaveRequestItemCancel.ClientID & "').className='cssButtonDisabled';")
            btnBankTokenSaveRequestItemSubmit.Attributes.Add("onClick", "this.disabled = true; this.className='cssButtonDisabled'; " + ClientScript.GetPostBackEventReference(btnBankTokenSaveRequestItemSubmit, Nothing) + "; document.getElementById('" & btnBankTokenSaveRequestItemCancel.ClientID & "').disabled = true; document.getElementById('" & btnBankTokenSaveRequestItemCancel.ClientID & "').className='cssButtonDisabled';")

            ''--- Set Language
            tpIT.HeaderText = Resources.Caption.ITItemRequest
            tpHR.HeaderText = Resources.Caption.AdminItemRequest
            tpCS.HeaderText = Resources.Caption.CorpSecItemRequest
            lblPageTitle.Text = Resources.Caption.ScreenRequestItemEntry
            Page.Title = Resources.Caption.ScreenRequestItemEntry
            lblEmployeeName.Text = Resources.Caption.EmployeeName
            lblEmployeeID.Text = Resources.Caption.EmployeeID
            lblRequestCategory.Text = Resources.Caption.ItemType
            lblCompany.Text = Resources.Caption.Company
            lblReportingTo.Text = Resources.Caption.ReportingTo
            lblEmailAccount.Text = Resources.Caption.EmailAccount
            lblDepartment.Text = Resources.Caption.Department
            lblHOD.Text = Resources.Caption.HOD

            lblSaveRequestItemTitle.Text = Resources.Caption.Confirmation
            lblNewItemRequestTitle.Text = Resources.Caption.NewItemsToRequest
            lblNewItemRevokeTitle.Text = Resources.Caption.ItemsToRevoke
            lblShowLentItemTitle.Text = Resources.Caption.Information
            lblLentItemTitle.Text = Resources.Caption.ListofIssuedItems

            btnShowLentItem.Text = Resources.Caption.ButtonShowIssuedItem
            btnSaveAsDraft.Text = Resources.Caption.ButtonSaveAsDraft
            btnSaveRequestItem.Text = Resources.Caption.ButtonSubmit
            btnCloseRequestItem.Text = Resources.Caption.ButtonClose

            btnSaveRequestItemOK.Text = Resources.Caption.ButtonSubmit
            btnSaveRequestItemCancel.Text = Resources.Caption.ButtonCancel
            btnShowLentItemCancel.Text = Resources.Caption.ButtonOK


            If (frmRequestItem.CurrentMode = FormViewMode.Edit) Then '--- EDIT
                Dim lblRequestRefNo As Label = CType(frmRequestItem.FindControl("lblRequestRefNo"), Label)
                Dim lblRequestDate As Label = CType(frmRequestItem.FindControl("lblRequestDate"), Label)
                Dim lblApprovalRequesterBy As Label = CType(frmRequestItem.FindControl("lblApprovalRequesterBy"), Label)
                Dim lblRequestStatus As Label = CType(frmRequestItem.FindControl("lblRequestStatus"), Label)
                'IT Edit
                Dim lblITRemarksEdit As Label = CType(frmRequestItem.FindControl("tcRequestItem").FindControl("tpIT").FindControl("lblITRemarksEdit"), Label)
                Dim lblITProviderComment As Label = CType(pnlITProviderReview.FindControl("lblITProviderComment"), Label)
                Dim lblITReviewedBy As Label = CType(pnlITProviderReview.FindControl("lblITReviewedBy"), Label)
                Dim lblITReviewedDate As Label = CType(pnlITProviderReview.FindControl("lblITReviewedDate"), Label)
                Dim lblITReviewedStatus As Label = CType(pnlITProviderReview.FindControl("lblITReviewedStatus"), Label)
                Dim btnITProviderReview As Button = CType(pnlITProviderReview.FindControl("btnITProviderReview"), Button)
                Dim btnITProviderReviewWComment As Button = CType(pnlITProviderReview.FindControl("btnITProviderReviewWComment"), Button)
                Dim btnITProviderReject As Button = CType(pnlITProviderReview.FindControl("btnITProviderReject"), Button)
                'HR Edit
                Dim lblHRRemarksEdit As Label = CType(frmRequestItem.FindControl("tcRequestItem").FindControl("tpHR").FindControl("lblHRRemarksEdit"), Label)
                Dim lblHRProviderComment As Label = CType(pnlHRProviderReview.FindControl("lblHRProviderComment"), Label)
                Dim lblHRReviewedBy As Label = CType(pnlHRProviderReview.FindControl("lblHRReviewedBy"), Label)
                Dim lblHRReviewedDate As Label = CType(pnlHRProviderReview.FindControl("lblHRReviewedDate"), Label)
                Dim lblHRReviewedStatus As Label = CType(pnlHRProviderReview.FindControl("lblHRReviewedStatus"), Label)
                Dim btnHRProviderReview As Button = CType(pnlHRProviderReview.FindControl("btnHRProviderReview"), Button)
                Dim btnHRProviderReviewWComment As Button = CType(pnlHRProviderReview.FindControl("btnHRProviderReviewWComment"), Button)
                Dim btnHRProviderReject As Button = CType(pnlHRProviderReview.FindControl("btnHRProviderReject"), Button)
                'CS Edit
                Dim lblCSRemarksEdit As Label = CType(frmRequestItem.FindControl("tcRequestItem").FindControl("tpCS").FindControl("lblCSRemarksEdit"), Label)
                Dim lblCSProviderComment As Label = CType(pnlCSProviderReview.FindControl("lblCSProviderComment"), Label)
                Dim lblCSReviewedBy As Label = CType(pnlCSProviderReview.FindControl("lblCSReviewedBy"), Label)
                Dim lblCSReviewedDate As Label = CType(pnlCSProviderReview.FindControl("lblCSReviewedDate"), Label)
                Dim lblCSReviewedStatus As Label = CType(pnlCSProviderReview.FindControl("lblCSReviewedStatus"), Label)
                Dim btnCSProviderReview As Button = CType(pnlCSProviderReview.FindControl("btnCSProviderReview"), Button)
                Dim btnCSProviderReviewWComment As Button = CType(pnlCSProviderReview.FindControl("btnCSProviderReviewWComment"), Button)
                Dim btnCSProviderReject As Button = CType(pnlCSProviderReview.FindControl("btnCSProviderReject"), Button)
                'Approval
                Dim lblApprovalInformation As Label = CType(frmRequestItem.FindControl("lblApprovalInformation"), Label)
                Dim btnViewApprovalHistory As Button = CType(frmRequestItem.FindControl("btnViewApprovalHistory"), Button)
                Dim btnLockModeRequestItem As Button = CType(frmRequestItem.FindControl("btnLockModeRequestItem"), Button)
                Dim btnDeleteRequestItem As Button = CType(frmRequestItem.FindControl("btnDeleteRequestItem"), Button)
                Dim btnSummarySystemRequest As Button = CType(frmRequestItem.FindControl("btnSummarySystemRequest"), Button)
                Dim btnPrintRequestItem As Button = CType(frmRequestItem.FindControl("btnPrintRequestItem"), Button)
                Dim btnAuditRequestItem As Button = CType(frmRequestItem.FindControl("btnAuditRequestItem"), Button)

                Dim lblExistingBankToken As Label = CType(frmRequestItem.FindControl("mvNewRequest").FindControl("vwModifyBankTokenScreen").FindControl("lblExistingBankToken"), Label)
                Dim lblBankTokenRequestDetails As Label = CType(frmRequestItem.FindControl("mvNewRequest").FindControl("vwModifyBankTokenScreen").FindControl("lblBankTokenRequestDetails"), Label)
                Dim lblBankTokenGroupIDEdit As Label = CType(frmRequestItem.FindControl("pnlBankTokenSearchGroupFilterEdit").FindControl("lblBankTokenGroupIDEdit"), Label)
                Dim lblBankTokenSearchBankEdit As Label = CType(frmRequestItem.FindControl("pnlBankTokenSearchBankFilterEdit").FindControl("lblBankTokenSearchBankEdit"), Label)
                Dim lblBankTokenSearchCompanyEdit As Label = CType(frmRequestItem.FindControl("pnlBankTokenSearchCompanyFilterEdit").FindControl("lblBankTokenSearchCompanyEdit"), Label)

                Dim btnBankTokenGroupSelectionContinueEdit As Button = CType(frmRequestItem.FindControl("pnlBankTokenGroupSelection").FindControl("btnBankTokenGroupSelectionContinueEdit"), Button)
                Dim btnBankTokenGroupSelectionCancelEdit As Button = CType(frmRequestItem.FindControl("pnlBankTokenGroupSelection").FindControl("btnBankTokenGroupSelectionCancelEdit"), Button)
                Dim btnBankTokenRoleDetailsContinue As Button = CType(frmRequestItem.FindControl("pnlBankTokenRoleDetails").FindControl("btnBankTokenRoleDetailsContinue"), Button)
                Dim btnBankTokenRoleDetailsCancel As Button = CType(frmRequestItem.FindControl("pnlBankTokenRoleDetails").FindControl("btnBankTokenRoleDetailsCancel"), Button)
                Dim btnBankTokenGroupSelectionCancel As Button = CType(frmRequestItem.FindControl("pnlBankTokenGroupSelection").FindControl("btnBankTokenGroupSelectionCancel"), Button)

                Dim btnSelectBankToken As Button = CType(frmRequestItem.FindControl("mvNewRequest").FindControl("vwModifyBankTokenScreen").FindControl("btnSelectBankToken"), Button)

                btnViewApprovalHistory.Text = Resources.Caption.ButtonViewRequestFlow
                lblRequestRefNo.Text = Resources.Caption.RequestRefNo
                lblApprovalRequesterBy.Text = Resources.Caption.RequesterBy
                lblRequestStatus.Text = Resources.Caption.RequestStatus
                lblRequestDate.Text = Resources.Caption.RequestDate
                lblApprovalInformation.Text = Resources.Caption.ApprovalInformation

                btnDeleteRequestItem.Text = Resources.Caption.ButtonDelete
                btnSummarySystemRequest.Text = Resources.Caption.ButtonSummarySystemRequest
                btnPrintRequestItem.Text = Resources.Caption.ButtonPrintPreview
                btnAuditRequestItem.Text = Resources.Caption.ButtonAudit

                lblITRemarksEdit.Text = Resources.Caption.Remarks
                lblITProviderComment.Text = Resources.Caption.CommentedByReviewer
                lblITReviewedBy.Text = Resources.Caption.ReviewedBy
                lblITReviewedDate.Text = Resources.Caption.ReviewedDate
                lblITReviewedStatus.Text = Resources.Caption.ReviewStatus
                btnITProviderReview.Text = Resources.Caption.ButtonReviewWithoutComment
                btnITProviderReviewWComment.Text = Resources.Caption.ButtonReviewWithComment
                btnITProviderReject.Text = Resources.Caption.ButtonReject

                lblHRRemarksEdit.Text = Resources.Caption.Remarks
                lblHRProviderComment.Text = Resources.Caption.CommentedByReviewer
                lblHRReviewedBy.Text = Resources.Caption.ReviewedBy
                lblHRReviewedDate.Text = Resources.Caption.ReviewedDate
                lblHRReviewedStatus.Text = Resources.Caption.ReviewStatus
                btnHRProviderReview.Text = Resources.Caption.ButtonReviewWithoutComment
                btnHRProviderReviewWComment.Text = Resources.Caption.ButtonReviewWithComment
                btnHRProviderReject.Text = Resources.Caption.ButtonReject

                lblCSRemarksEdit.Text = Resources.Caption.Remarks
                lblCSProviderComment.Text = Resources.Caption.CommentedByReviewer
                lblCSReviewedBy.Text = Resources.Caption.ReviewedBy
                lblCSReviewedDate.Text = Resources.Caption.ReviewedDate
                lblCSReviewedStatus.Text = Resources.Caption.ReviewStatus
                btnCSProviderReview.Text = Resources.Caption.ButtonReviewWithoutComment
                btnCSProviderReviewWComment.Text = Resources.Caption.ButtonReviewWithComment
                btnCSProviderReject.Text = Resources.Caption.ButtonReject

                lblExistingBankToken.Text = Resources.Caption.ExistingBankToken
                lblBankTokenRequestDetails.Text = Resources.Caption.BankTokenRequestDetails
                lblBankTokenGroupIDEdit.Text = Resources.Caption.Group
                lblBankTokenSearchBankEdit.Text = Resources.Caption.Bank
                lblBankTokenSearchCompanyEdit.Text = Resources.Caption.Company
                btnSelectBankToken.Text = Resources.Caption.ButtonSelectBankToken
                If btnBankTokenGroupSelectionContinueEdit IsNot Nothing And btnBankTokenGroupSelectionCancelEdit IsNot Nothing Then
                    btnBankTokenGroupSelectionContinueEdit.Attributes.Add("onclick", " this.disabled = true; this.className='cssButtonDisabled'; " + ClientScript.GetPostBackEventReference(btnBankTokenGroupSelectionContinueEdit, Nothing) + "; document.getElementById('" & btnBankTokenGroupSelectionCancelEdit.ClientID & "').disabled = true; document.getElementById('" & btnBankTokenGroupSelectionCancelEdit.ClientID & "').className='cssButtonDisabled';")
                    btnBankTokenGroupSelectionCancelEdit.Attributes.Add("onclick", " this.disabled = true; this.className='cssButtonDisabled'; " + ClientScript.GetPostBackEventReference(btnBankTokenGroupSelectionCancelEdit, Nothing) + "; document.getElementById('" & btnBankTokenGroupSelectionContinueEdit.ClientID & "').disabled = true; document.getElementById('" & btnBankTokenGroupSelectionContinueEdit.ClientID & "').className='cssButtonDisabled';")
                End If

                If btnBankTokenRoleDetailsContinue IsNot Nothing And btnBankTokenGroupSelectionCancel IsNot Nothing Then
                    btnBankTokenRoleDetailsContinue.Attributes.Add("onclick", " this.disabled = true; this.className='cssButtonDisabled'; " + ClientScript.GetPostBackEventReference(btnBankTokenRoleDetailsContinue, Nothing) + "; document.getElementById('" & btnBankTokenRoleDetailsCancel.ClientID & "').disabled = true; document.getElementById('" & btnBankTokenRoleDetailsCancel.ClientID & "').className='cssButtonDisabled';")
                    btnBankTokenRoleDetailsCancel.Attributes.Add("onclick", " this.disabled = true; this.className='cssButtonDisabled'; " + ClientScript.GetPostBackEventReference(btnBankTokenRoleDetailsCancel, Nothing) + "; document.getElementById('" & btnBankTokenRoleDetailsContinue.ClientID & "').disabled = true; document.getElementById('" & btnBankTokenRoleDetailsContinue.ClientID & "').className='cssButtonDisabled';")
                End If

            Else '--- NEW

                Dim lblDraftRejectedRequest As Label = CType(frmRequestItem.FindControl("mvNewRequest").FindControl("vwDraftList").FindControl("lblDraftRejectedRequest"), Label)
                Dim lblRequestitemRemark As Label = CType(frmRequestItem.FindControl("mvNewRequest").FindControl("vwNewEntryScreen").FindControl("lblRequestitemRemark"), Label)
                Dim lblITRemarks As Label = CType(frmRequestItem.FindControl("mvNewRequest").FindControl("vwNewEntryScreen").FindControl("tcRequestItem").FindControl("tpIT").FindControl("lblITRemarks"), Label)
                Dim lblHRRemarks As Label = CType(frmRequestItem.FindControl("mvNewRequest").FindControl("vwNewEntryScreen").FindControl("tcRequestItem").FindControl("tpHR").FindControl("lblHRRemarks"), Label)
                Dim lblCSRemarks As Label = CType(frmRequestItem.FindControl("mvNewRequest").FindControl("vwNewEntryScreen").FindControl("tcRequestItem").FindControl("tpCS").FindControl("lblCSRemarks"), Label)
                Dim lblShowSystemRequestTitle As Label = CType(frmRequestItem.FindControl("pnlShowSystemRequest").FindControl("lblShowSystemRequestTitle"), Label)
                Dim lblError As Label = CType(frmRequestItem.FindControl("pnlErrorDuplicateItem").FindControl("lblError"), Label)
                Dim litDuplicationRecord As Literal = CType(frmRequestItem.FindControl("pnlErrorDuplicateItem").FindControl("litDuplicationRecord"), Literal)

                Dim btnAddNewRequest As Button = CType(frmRequestItem.FindControl("btnAddNewRequest"), Button)
                Dim btnShowSystemRequestOK As Button = CType(frmRequestItem.FindControl("pnlShowSystemRequest").FindControl("btnShowSystemRequestOK"), Button)
                Dim btnShowSystemRequestNo As Button = CType(frmRequestItem.FindControl("pnlShowSystemRequest").FindControl("btnShowSystemRequestNo"), Button)
                Dim btnErrorDuplicateItemCancel As Button = CType(frmRequestItem.FindControl("pnlErrorDuplicateItem").FindControl("btnErrorDuplicateItemCancel"), Button)

                Dim lblExistingBankToken As Label = CType(frmRequestItem.FindControl("mvNewRequest").FindControl("vwNewBankTokenScreen").FindControl("lblExistingBankToken"), Label)
                Dim lblBankTokenRequestDetails As Label = CType(frmRequestItem.FindControl("mvNewRequest").FindControl("vwNewBankTokenScreen").FindControl("lblBankTokenRequestDetails"), Label)
                Dim btnSelectBankToken As Button = CType(frmRequestItem.FindControl("mvNewRequest").FindControl("vwNewBankTokenScreen").FindControl("btnSelectBankToken"), Button)

                Dim lblBankTokenGroupID As Label = CType(frmRequestItem.FindControl("pnlBankTokenSearchGroupFilter").FindControl("lblBankTokenGroupID"), Label)
                Dim lblBankTokenSearchBank As Label = CType(frmRequestItem.FindControl("pnlBankTokenSearchBankFilter").FindControl("lblBankTokenSearchBank"), Label)
                Dim lblBankTokenSearchCompany As Label = CType(frmRequestItem.FindControl("pnlBankTokenSearchCompanyFilter").FindControl("lblBankTokenSearchCompany"), Label)

                Dim btnBankTokenGroupSelectionContinue As Button = CType(frmRequestItem.FindControl("pnlBankTokenGroupSelection").FindControl("btnBankTokenGroupSelectionContinue"), Button)
                Dim btnBankTokenGroupSelectionCancel As Button = CType(frmRequestItem.FindControl("pnlBankTokenGroupSelection").FindControl("btnBankTokenGroupSelectionCancel"), Button)
                Dim btnBankTokenRoleDetailsContinue As Button = CType(frmRequestItem.FindControl("pnlBankTokenRoleDetails").FindControl("btnBankTokenRoleDetailsContinue"), Button)
                Dim btnBankTokenRoleDetailsCancel As Button = CType(frmRequestItem.FindControl("pnlBankTokenRoleDetails").FindControl("btnBankTokenRoleDetailsCancel"), Button)

                Dim rfvUserID As RequiredFieldValidator = CType(frmRequestItem.FindControl("rfvUserID"), RequiredFieldValidator)
                Dim rfvSearchRequestCategory As RequiredFieldValidator = CType(frmRequestItem.FindControl("rfvSearchRequestCategory"), RequiredFieldValidator)

                rfvUserID.ErrorMessage = Resources.Message.EmployeeIDRequiredSelect
                rfvSearchRequestCategory.ErrorMessage = Resources.Message.ItemTypeRequiredSelect

                lblDraftRejectedRequest.Text = Resources.Caption.DraftRejectedRequest
                'lblRequestitemRemark.Text = Resources.Caption.
                lblITRemarks.Text = Resources.Caption.Remarks
                lblHRRemarks.Text = Resources.Caption.Remarks
                lblCSRemarks.Text = Resources.Caption.Remarks
                lblShowSystemRequestTitle.Text = Resources.Caption.Confirmation
                lblError.Text = Resources.Caption._Error
                If litDuplicationRecord IsNot Nothing Then litDuplicationRecord.Text = Resources.Message.DuplicationofRecord
                lblExistingBankToken.Text = Resources.Caption.ExistingBankToken
                lblBankTokenRequestDetails.Text = Resources.Caption.BankTokenRequestDetails
                btnSelectBankToken.Text = Resources.Caption.ButtonSelectBankToken

                btnAddNewRequest.Text = Resources.Caption.ButtonAddNewRequest
                btnShowSystemRequestOK.Text = Resources.Caption.ButtonYes
                btnShowSystemRequestNo.Text = Resources.Caption.ButtonNo
                btnErrorDuplicateItemCancel.Text = Resources.Caption.ButtonOK

                lblBankTokenGroupID.Text = Resources.Caption.Group
                lblBankTokenSearchBank.Text = Resources.Caption.Bank
                lblBankTokenSearchCompany.Text = Resources.Caption.Company
                If btnBankTokenGroupSelectionContinue IsNot Nothing And btnBankTokenGroupSelectionCancel IsNot Nothing Then
                    btnBankTokenGroupSelectionContinue.Attributes.Add("onclick", " this.disabled = true; this.className='cssButtonDisabled'; " + ClientScript.GetPostBackEventReference(btnBankTokenGroupSelectionContinue, Nothing) + "; document.getElementById('" & btnBankTokenGroupSelectionCancel.ClientID & "').disabled = true; document.getElementById('" & btnBankTokenGroupSelectionCancel.ClientID & "').className='cssButtonDisabled';")
                    btnBankTokenGroupSelectionCancel.Attributes.Add("onclick", " this.disabled = true; this.className='cssButtonDisabled'; " + ClientScript.GetPostBackEventReference(btnBankTokenGroupSelectionCancel, Nothing) + "; document.getElementById('" & btnBankTokenGroupSelectionContinue.ClientID & "').disabled = true; document.getElementById('" & btnBankTokenGroupSelectionContinue.ClientID & "').className='cssButtonDisabled';")
                End If

                If btnBankTokenRoleDetailsContinue IsNot Nothing And btnBankTokenGroupSelectionCancel IsNot Nothing Then
                    btnBankTokenRoleDetailsContinue.Attributes.Add("onclick", " this.disabled = true; this.className='cssButtonDisabled'; " + ClientScript.GetPostBackEventReference(btnBankTokenRoleDetailsContinue, Nothing) + "; document.getElementById('" & btnBankTokenRoleDetailsCancel.ClientID & "').disabled = true; document.getElementById('" & btnBankTokenRoleDetailsCancel.ClientID & "').className='cssButtonDisabled';")
                    btnBankTokenRoleDetailsCancel.Attributes.Add("onclick", " this.disabled = true; this.className='cssButtonDisabled'; " + ClientScript.GetPostBackEventReference(btnBankTokenRoleDetailsCancel, Nothing) + "; document.getElementById('" & btnBankTokenRoleDetailsContinue.ClientID & "').disabled = true; document.getElementById('" & btnBankTokenRoleDetailsContinue.ClientID & "').className='cssButtonDisabled';")
                End If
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
        '---     Sub btnLockModeUser_Click                                                     ---
        '-----------------------------------------------------------------------------------------

        If (frmRequestItem.CurrentMode = FormViewMode.Edit) Then '--- EDIT

            Dim blnEditMode As Boolean = IIf(Session("gSessionLogin").LockedSection_ID = "", False, True)

            Call CheckRestriction_EditMode_Screen()
            Call SetEnableLockUnlockButton(blnEditMode) '--- this sub must be executed before CheckRestriction
            Call CheckRestriction_EditMode_LockModeRequestButton()
            Call CheckRestriction_EditMode_AuditRequestButton()
            Call CheckRestriction_EditMode_PrintRequestButton()
            Call CheckRestriction_EditMode_PrintSummarySystemRequestButton()
            Call CheckRestriction_EditMode_ProviderRejectButton()
            Call CheckRestriction_EditMode_ProviderReviewButton()
            ' Call CheckRestriction_EditMode_AddNewRequestButton()

            If (blnEditMode) Then
                Call CheckLockedRecord()
            End If

        Else '--- NEW

        End If

    End Sub

    Private Sub ExecutePageLoad()

        '-----------------------------------------------------------------------------------------
        '---  1. Codes to be executed after page load.                                         ---
        '-----------------------------------------------------------------------------------------
        Dim txtEmployeeID As TextBox = CType(frmRequestItem.FindControl("txtEmployeeID"), TextBox)
        Dim txtEmployeeName As TextBox = CType(frmRequestItem.FindControl("txtEmployeeName"), TextBox)
        Dim txtCompanyName As TextBox = CType(frmRequestItem.FindControl("txtCompanyName"), TextBox)
        Dim txtDepartmentName As TextBox = CType(frmRequestItem.FindControl("txtDepartmentName"), TextBox)
        Dim txtReportingToName As TextBox = CType(frmRequestItem.FindControl("txtReportingToName"), TextBox)
        Dim txtHODName As TextBox = CType(frmRequestItem.FindControl("txtHODName"), TextBox)
        Dim txtEmailAccount As TextBox = CType(frmRequestItem.FindControl("txtEmailAccount"), TextBox)
        Dim objMessage As MessageObject = New MessageObject
        txtEmployeeID.Text = Request.QueryString("eid")


        '----prevent multiple click
        Dim btnSaveRequestItemOK As Button = CType(frmRequestItem.FindControl("btnSaveRequestItemOK"), Button)
        Dim btnSaveRequestItemCancel As Button = CType(frmRequestItem.FindControl("btnSaveRequestItemCancel"), Button)
        If btnSaveRequestItemOK IsNot Nothing Then btnSaveRequestItemOK.Attributes.Add("onclick", " this.disabled = true; this.className='cssButtonDisabled'; " + ClientScript.GetPostBackEventReference(btnSaveRequestItemOK, Nothing) + "; document.getElementById('" & btnSaveRequestItemCancel.ClientID & "').disabled = true; document.getElementById('" & btnSaveRequestItemCancel.ClientID & "').className='cssButtonDisabled';")

        If btnSaveRequestItemCancel IsNot Nothing Then btnSaveRequestItemCancel.Attributes.Add("onclick", " this.disabled = true; this.className='cssButtonDisabled'; " + ClientScript.GetPostBackEventReference(btnSaveRequestItemCancel, Nothing) + "; document.getElementById('" & btnSaveRequestItemOK.ClientID & "').disabled = true; document.getElementById('" & btnSaveRequestItemOK.ClientID & "').className='cssButtonDisabled';")
        Dim lstSearchRequestCategory As DropDownList = CType(frmRequestItem.FindControl("lstSearchRequestCategory"), DropDownList)

        ''----End prevent multiple click

        If (String.IsNullOrEmpty(txtEmployeeID.Text)) Then
            objEmployee = Nothing
        Else
            bindEmployee(txtEmployeeID.Text)
        End If


        If (frmRequestItem.CurrentMode = FormViewMode.Edit) Then '--- EDIT

            bindGrid(False)

            Dim objRequestRemarks As RequestItem
            objRequestRemarks = RequestItemManager.GetRequestItemRemark(Request.QueryString("id"), GeneralManager.GetItemProviderITCode, objMessage)
            If objRequestRemarks IsNot Nothing Then
                txtITRemarksEdit.Text = objRequestRemarks.Remark
                txtITProviderComment.Text = objRequestRemarks.Provider_Comment
                txtITReviewedBy.Text = objRequestRemarks.Provider_Review_By_Name
                txtITReviewedDate.Text = objRequestRemarks.Provider_Review_Date
                txtITReviewedStatus.Text = objRequestRemarks.Provider_Review_Status_Desc
                If objRequestRemarks.Provider_Review_By = GeneralManager.GetSystemDesc Then
                    pnlITProviderReview.Visible = False
                Else
                    pnlITProviderReview.Visible = True
                End If
                If txtITRemarksEdit.Text <> "" Then txtITRemarksEdit.BackColor = Drawing.ColorTranslator.FromHtml("#fde783")
                If txtITProviderComment.Text <> "" Then txtITProviderComment.BackColor = Drawing.ColorTranslator.FromHtml("#fde783")
            End If

            objRequestRemarks = RequestItemManager.GetRequestItemRemark(Request.QueryString("id"), GeneralManager.GetItemProviderHRCode, objMessage)
            If objRequestRemarks IsNot Nothing Then
                txtHRRemarksEdit.Text = objRequestRemarks.Remark
                txtHRProviderComment.Text = objRequestRemarks.Provider_Comment
                txtHRReviewedBy.Text = objRequestRemarks.Provider_Review_By_Name
                txtHRReviewedDate.Text = objRequestRemarks.Provider_Review_Date
                txtHRReviewedStatus.Text = objRequestRemarks.Provider_Review_Status_Desc
                If objRequestRemarks.Provider_Review_By = GeneralManager.GetSystemDesc Then
                    pnlHRProviderReview.Visible = False
                Else
                    pnlHRProviderReview.Visible = True
                End If
                If txtHRRemarksEdit.Text <> "" Then txtHRRemarksEdit.BackColor = Drawing.ColorTranslator.FromHtml("#fde783")
                If txtHRProviderComment.Text <> "" Then txtHRProviderComment.BackColor = Drawing.ColorTranslator.FromHtml("#fde783")
            End If

            objRequestRemarks = RequestItemManager.GetRequestItemRemark(Request.QueryString("id"), GeneralManager.GetItemProviderCorporateSecretaryCode, objMessage)
            If objRequestRemarks IsNot Nothing Then
                txtCSRemarksEdit.Text = objRequestRemarks.Remark
                txtCSProviderComment.Text = objRequestRemarks.Provider_Comment
                txtCSReviewedBy.Text = objRequestRemarks.Provider_Review_By_Name
                txtCSReviewedDate.Text = objRequestRemarks.Provider_Review_Date
                txtCSReviewedStatus.Text = objRequestRemarks.Provider_Review_Status_Desc
                If objRequestRemarks.Provider_Review_By = GeneralManager.GetSystemDesc Then
                    pnlCSProviderReview.Visible = False
                Else
                    pnlCSProviderReview.Visible = True
                End If
                If txtCSRemarksEdit.Text <> "" Then txtCSRemarksEdit.BackColor = Drawing.ColorTranslator.FromHtml("#fde783")
                If txtCSProviderComment.Text <> "" Then txtCSProviderComment.BackColor = Drawing.ColorTranslator.FromHtml("#fde783")
            End If

            'firefox error
            'ViewState("SelectedBankToken") = Nothing 
            'Dim lstBankTokenRequestItem As List(Of RequestItem) = New List(Of RequestItem)
            'Dim lstPrevBankTokenRequestItem As List(Of RequestItem) = New List(Of RequestItem)
            'lstBankTokenRequestItem = RequestItemManager.GetBankTokenRequestList(Request.QueryString("id"))
            'For Each objBankTokenRequestItem As RequestItem In lstBankTokenRequestItem
            '  'If objBankTokenRequestItem.BankToken_SysNo <> "" Then
            '  If objBankTokenRequestItemBankToken_Action_Code = GeneralManager.GetRequestItemBankTokenStatusUpdate Or objBankTokenRequestItemBankToken_Action_Code = GeneralManager.GetRequestItemBankTokenStatusNoChange Then
            '    Dim strPrevRequestSysNo As String = ""
            '    strPrevRequestSysNo = RequestItemManager.GetPreviousBankTokenRequestSysNo(txtEmployeeID.Text, Request.QueryString("id"))
            '    If strPrevRequestSysNo <> "" Then
            '      lstPrevBankTokenRequestItem = RequestItemManager.GetBankTokenRequestList(strPrevRequestSysNo)
            '      For Each objPrevBankTokenRequestItem As RequestItem In lstPrevBankTokenRequestItem
            '        If objPrevBankTokenRequestItem.BankToken_Bank_Code = objBankTokenRequestItem.BankToken_Bank_Code And objPrevBankTokenRequestItem.BankToken_CompanyGroup_Code = objBankTokenRequestItem.BankToken_CompanyGroup_Code And objPrevBankTokenRequestItem.BankToken_Company_Code = objBankTokenRequestItem.BankToken_Company_Code Then
            '          objBankTokenRequestItem.BankToken_AccessRight_Code_Original = objPrevBankTokenRequestItem.BankToken_AccessRight_Code
            '          objBankTokenRequestItem.BankToken_AccessRight_Desc_Original = objPrevBankTokenRequestItem.BankToken_AccessRight_Desc
            '        End If
            '      Next
            '    End If 
            '  End If 
            'Next
            'ViewState("SelectedBankToken") = lstBankTokenRequestItem


            'gvwBankTokenEdit.DataSource = lstBankTokenRequestItem
            'gvwBankTokenEdit.DataBind()

            'firefox error
            'ctrItemRequestBankTokenEdit.LstBankTokenRequestItem = lstBankTokenRequestItem
            'ctrItemRequestBankTokenEdit.Emp_ID = txtEmployeeID.Text
            'ctrItemRequestBankTokenEdit.Emp_Name = objEmployee.Employee_Name


            Dim txtRequestCategory As HiddenField = CType(frmRequestItem.FindControl("txtRequestCategory"), HiddenField)

            If lstSearchRequestCategory.Items.FindByValue(txtRequestCategory.Value) IsNot Nothing Then
                lstSearchRequestCategory.SelectedValue = txtRequestCategory.Value
                lstSearchRequestCategory_SelectedIndexChanged(lstSearchRequestCategory, Nothing)
            End If

            Dim udcRequestStatus As controls_RequestStatus = CType(frmRequestItem.FindControl("udcRequestStatus"), controls_RequestStatus)
            udcRequestStatus.Request_SysNo = Request.QueryString("id")
            udcRequestStatus.Request_Category = "ITEM"
            udcRequestStatus.IsPopUp = False

            If txtRequestCategory.Value = GeneralManager.GetRequestBankToken Then
                udcRequestStatus.Request_SysNo = Request.QueryString("id")
                udcRequestStatus.Request_Category = "ITEM_" & txtRequestCategory.Value
                udcRequestStatus.IsPopUp = False

                'Load Bank Token Data and assign it to the gridview
                Dim lstBankTokenRequestList As List(Of RequestItem) = New List(Of RequestItem)
                lstBankTokenRequestList = RequestItemManager.GetBankTokenRequestList(Request.QueryString("id"))
                ViewState("BankTokenGroupSelection") = lstBankTokenRequestList
                BindBankTokenRoleDetailsGridView()

            End If

            Dim pnlStatus As Panel = CType(frmRequestItem.FindControl("pnlStatus"), Panel)
            Dim objForm As Approval = ApprovalManager.GetRequestForm(Request.QueryString("id"), Nothing)
            Dim lstAction As List(Of Approval) = ApprovalManager.GetRequestActions(Request.QueryString("id"), objMessage, "")
            If objForm Is Nothing Or lstAction Is Nothing Then
                pnlStatus.Visible = False
            Else
                If lstAction.Count = 0 Then pnlStatus.Visible = False
            End If
        Else '--- NEW

            If Not IsPostBack Then


                objMessage = New MessageObject
                Dim objEmployeeChecking As Employee
                Dim objRequester As User = UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupRequester, objMessage)
                Dim blnAllowFilter As Boolean = Not UserManager.GetIsRestrictedAccess("EMHD024", True)
                Dim strReportingTo As String = ""
                Dim strHOD As String = ""
                If objRequester IsNot Nothing Then 'And Not blnAllowFilter Then

                    objEmployeeChecking = EmployeeManager.GetEmployee(GeneralManager.GetCurrentUserID, objMessage)
                    If objEmployeeChecking IsNot Nothing Then
                        If objEmployeeChecking.PositionType_Code = "HOD" Then
                            strHOD = GeneralManager.GetCurrentUserID
                        Else
                            strReportingTo = GeneralManager.GetCurrentUserID
                        End If
                    Else
                        strReportingTo = GeneralManager.GetCurrentUserID
                    End If


                End If
                Dim btnSaveRequestItem As Button = CType(frmRequestItem.FindControl("btnSaveRequestItem"), Button)
                Dim btnSaveAsDraft As Button = CType(frmRequestItem.FindControl("btnSaveAsDraft"), Button)

                btnSaveRequestItem.Visible = False
                btnSaveAsDraft.Visible = False

                LoadEmployeeList()

                ViewState("BankTokenGroupSelection") = Nothing

            End If
            'Dim tcRequestItem As AjaxControlToolkit.TabContainer = CType(frmRequestItem.FindControl("tcRequestItem"), AjaxControlToolkit.TabContainer)


            'firefox error
            'Dim lstBankTokenRequestItem As List(Of RequestItem) = New List(Of RequestItem)
            'If strPrevRequestSysNo <> "" Then lstBankTokenRequestItem = RequestItemManager.GetPreviousBankTokenRequestList(strPrevRequestSysNo)
            'ViewState("SelectedBankToken") = lstBankTokenRequestItem


            'gvwBankToken.DataSource = lstBankTokenRequestItem
            'gvwBankToken.DataBind()


            'firefox error
            'ctrItemRequestBankToken.LstBankTokenRequestItem = lstBankTokenRequestItem
            'ctrItemRequestBankToken.Emp_ID = txtEmployeeID.Text
            'If objEmployee IsNot Nothing Then ctrItemRequestBankToken.Emp_Name = objEmployee.Employee_Name

            If objEmployee IsNot Nothing AndAlso Not String.IsNullOrEmpty(objEmployee.Employee_ID) Then

                ViewState("SelectedBankToken") = Nothing
                Dim strPrevRequestSysNo As String = ""
                strPrevRequestSysNo = RequestItemManager.GetPreviousBankTokenRequestSysNo(txtEmployeeID.Text, "")


                lstSearchRequestCategory.Enabled = True
                lstSearchRequestCategory.SelectedIndex = 0
                Dim blnFound As Boolean = False
                Dim lstMasterBankTokenDept As List(Of MasterBankTokenEntityGroup) = MasterBankTokenEntityGroupManager.GetMasterBankTokenDepts(objMessage, "")
                lstSearchRequestCategory.SelectedIndex = 0
                For Each objMasterBankTokenDept As MasterBankTokenEntityGroup In lstMasterBankTokenDept
                    If objEmployee.Department_Code = objMasterBankTokenDept.Dept_Code Then
                        blnFound = True
                        Exit For
                    End If
                Next
                If blnFound = False Then
                    lstSearchRequestCategory.SelectedValue = GeneralManager.GetRequestITAdminCSItem
                    lstSearchRequestCategory.Enabled = False
                    lstSearchRequestCategory.CssClass = "cssDropdownReadOnly"
                Else

                End If

                bindGrid(True)


                Dim objRequesterCS As User = UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupRequesterCS, objMessage)

                If gvwCSLeft.Rows.Count = 0 And gvwCSRight.Rows.Count = 0 And objRequesterCS IsNot Nothing And objEmployee.ReportingTo_ID <> GeneralManager.GetCurrentUserID And objEmployee.HOD_ID <> GeneralManager.GetCurrentUserID Then
                    lstSearchRequestCategory.Enabled = False
                    lstSearchRequestCategory.SelectedValue = GeneralManager.GetRequestBankToken
                    lstSearchRequestCategory_SelectedIndexChanged(Me, Nothing)
                Else

                End If


            End If

            SetDisplayedScreen()


        End If

        If lstSearchRequestCategory.SelectedValue = GeneralManager.GetRequestBankToken Then

        Else
            TabChecking()
            HideEmptyTab()
        End If

        SetAccessRightsColumn()
        GetExistingBankToken()

        If objMessage.MsgType = "W" Then
            Call ShowPopupMessage(Resources.Message.ResourceManager.GetString(objMessage.MsgCode), "W")
        ElseIf objMessage.MsgType = "E" Then
            Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(objMessage.MsgCode), "E")
        ElseIf objEmployee IsNot Nothing Then
            If objEmployee.Employee_ID = "" Then
                GeneralManager.RedirectToErrorPage()
            End If
            Dim txtRequestSysNo As HiddenField = CType(frmRequestItem.FindControl("txtRequestSysNo"), HiddenField)
            If txtRequestSysNo.Value <> "" Then
                Dim objRequestItem As RequestItem = RequestItemManager.GetRequestItem(txtRequestSysNo.Value, objMessage)
                If objRequestItem.Employee_ID <> txtEmployeeID.Text Then
                    GeneralManager.RedirectToErrorPage()
                End If
            End If
            txtEmployeeName.Text = objEmployee.Employee_Name
            txtCompanyName.Text = objEmployee.OrgStruct_Short_Name
            txtDepartmentName.Text = objEmployee.Department_Desc
            txtReportingToName.Text = objEmployee.ReportingTo_Name
            txtHODName.Text = objEmployee.HOD_Name
            If lstEmployeeEmail.Count > 0 Then
                txtEmailAccount.Text = lstEmployeeEmail.Item(0).Email
            End If
            Dim lstEmployee As DropDownList = CType(frmRequestItem.FindControl("lstEmployee"), DropDownList)
            If lstEmployee IsNot Nothing Then lstEmployee.SelectedValue = txtEmployeeID.Text
            'ElseIf objEmployee Is Nothing Then
            '  GeneralManager.RedirectToErrorPage()



        End If

        Dim btnShowLentItem As Button = CType(frmRequestItem.FindControl("btnShowLentItem"), Button)
        Dim lblListLentItem As Label = CType(frmRequestItem.FindControl("lblListLentItem"), Label)

        Dim strProviderCode As String = ""
        Dim strCategoryCode As String = ""
        Dim lstRequestItemDetail As List(Of RequestItem) = New List(Of RequestItem)
        lsobjRequestItem = RequestItemManager.GetRequestItemDetailHistorys(txtEmployeeID.Text, "", objMessage, "")


        lblListLentItem.Text = ""
        For i As Integer = 0 To lsobjRequestItem.Count - 1
            If lsobjRequestItem(i).Item_Code = GeneralManager.GetItemBankTokenPhysical Or lsobjRequestItem(i).Item_Code = GeneralManager.GetItemBankTokenNonPhysical Then
                lstRequestItemDetail = RequestItemManager.GetHistoryBankTokenRequestList(lsobjRequestItem(i).Request_SysNo)
                If lstRequestItemDetail.Count > 0 Then
                    If lsobjRequestItem(i).ItemProvider_Code <> strProviderCode Then
                        'add Provider Code Text
                        lblListLentItem.Text = lblListLentItem.Text & "<br/><u><b>" & lsobjRequestItem(i).ItemProvider_Desc & "</b></u><br/>"
                        strProviderCode = lsobjRequestItem(i).ItemProvider_Code
                    End If

                    If lsobjRequestItem(i).ItemCategory_Code <> strCategoryCode Then
                        'add Category Text
                        lblListLentItem.Text = lblListLentItem.Text & "<br/><b>" & lsobjRequestItem(i).ItemCategory_Desc & "</b><br/>"
                        strCategoryCode = lsobjRequestItem(i).ItemCategory_Code
                    End If


                    lblListLentItem.Text = lblListLentItem.Text & lsobjRequestItem(i).Quantity & " x " & lsobjRequestItem(i).Item_Desc & " on " & lsobjRequestItem(i).Effective_Date & "<br/>"

                    For Each objBankTokenDetail As RequestItem In lstRequestItemDetail
                        If objBankTokenDetail.BankToken_Action_Code = GeneralManager.GetRequestItemBankTokenStatusAdd Or objBankTokenDetail.BankToken_Action_Code = GeneralManager.GetRequestItemBankTokenStatusUpdate Or objBankTokenDetail.BankToken_Action_Code = GeneralManager.GetRequestItemBankTokenStatusRevoke Then

                            lblListLentItem.Text = lblListLentItem.Text & "- "
                            lblListLentItem.Text = lblListLentItem.Text & objBankTokenDetail.BankToken_CompanyGroup_Desc & " - " & objBankTokenDetail.BankToken_Bank_Desc & " - " & objBankTokenDetail.BankToken_BankLocation_Desc & " - " & objBankTokenDetail.BankToken_Company_Desc & " - " & objBankTokenDetail.BankToken_AccessRight_Desc
                            lblListLentItem.Text = lblListLentItem.Text & "<br/> "
                        End If
                    Next
                End If

            Else
                If lsobjRequestItem(i).ItemProvider_Code <> strProviderCode Then
                    'add Provider Code Text
                    lblListLentItem.Text = lblListLentItem.Text & "<br/><u><b>" & lsobjRequestItem(i).ItemProvider_Desc & "</b></u><br/>"
                    strProviderCode = lsobjRequestItem(i).ItemProvider_Code
                End If
                If lsobjRequestItem(i).ItemCategory_Code <> strCategoryCode Then
                    'add Category Text
                    lblListLentItem.Text = lblListLentItem.Text & "<br/><b>" & lsobjRequestItem(i).ItemCategory_Desc & "</b><br/>"
                    strCategoryCode = lsobjRequestItem(i).ItemCategory_Code
                End If
                lblListLentItem.Text = lblListLentItem.Text & lsobjRequestItem(i).Quantity & " x " & lsobjRequestItem(i).Item_Desc & " on " & lsobjRequestItem(i).Effective_Date & "<br/>"

            End If
        Next

        If lsobjRequestItem.Count = 0 Then
            lblListLentItem.Text = Resources.Message.NoItemIssued
            btnShowLentItem.Visible = False
            'btnShowLentItem.CssClass = "cssButtonLongDisabled"
        Else
            btnShowLentItem.Visible = True
            btnShowLentItem.CssClass = "cssButtonSemiLong"
        End If

    End Sub
    Private Sub bindEmployee(strEmpID)

        Dim objMessage As MessageObject = New MessageObject

        objEmployee = EmployeeManager.GetEmployee(strEmpID, objMessage)

        If (objEmployee IsNot Nothing) Then
            If objEmployee.TransferHistory IsNot Nothing Then

                Response.Redirect("RequestItemEntry.aspx?TransferDeptEid=" & strEmpID)

            End If

            lstEmployeeEmail = EmployeeManager.GetEmployeeEmails(strEmpID, objMessage, "")
            lsobjRequestItem = RequestItemManager.GetRequestItemDetailHistorys(strEmpID, "", objMessage, "")
            ViewState("RequestItemDetailHistorys") = lsobjRequestItem
        End If


    End Sub

    Private Sub bindGrid(ByVal isNewMode As Boolean)

        If Not (ViewState("bindgrid") = Nothing) Then
            Return
        End If

        dtsItemCategoryList.SelectParameters().Item("rStrItemProviderCode").DefaultValue = "ITHD"
        dtsItemCategoryList.SelectParameters().Item("rStrItemColumnCode").DefaultValue = "L"
        dtsItemCategoryList.SelectParameters().Item("rBlnIsNewRequest").DefaultValue = isNewMode


        If (isNewMode) Then
            gvwITLeft.DataSource = dtsItemCategoryList
            gvwITLeft.DataBind()
        Else
            gvwITLeftEdit.DataSource = dtsItemCategoryList
            gvwITLeftEdit.DataBind()
        End If

        dtsItemCategoryList.SelectParameters().Item("rStrItemProviderCode").DefaultValue = "ITHD"
        dtsItemCategoryList.SelectParameters().Item("rStrItemColumnCode").DefaultValue = "R"
        If (isNewMode) Then
            gvwITRight.DataSource = dtsItemCategoryList
            gvwITRight.DataBind()
        Else
            gvwITRightEdit.DataSource = dtsItemCategoryList
            gvwITRightEdit.DataBind()
        End If



        dtsItemCategoryList.SelectParameters().Item("rStrItemProviderCode").DefaultValue = "HRADM"
        dtsItemCategoryList.SelectParameters().Item("rStrItemColumnCode").DefaultValue = "L"
        If (isNewMode) Then
            gvwHRLeft.DataSource = dtsItemCategoryList
            gvwHRLeft.DataBind()
        Else
            gvwHRLeftEdit.DataSource = dtsItemCategoryList
            gvwHRLeftEdit.DataBind()
        End If


        dtsItemCategoryList.SelectParameters().Item("rStrItemProviderCode").DefaultValue = "HRADM"
        dtsItemCategoryList.SelectParameters().Item("rStrItemColumnCode").DefaultValue = "R"
        If (isNewMode) Then
            gvwHRRight.DataSource = dtsItemCategoryList
            gvwHRRight.DataBind()
        Else
            gvwHRRightEdit.DataSource = dtsItemCategoryList
            gvwHRRightEdit.DataBind()
        End If


        dtsItemCategoryList.SelectParameters().Item("rStrItemProviderCode").DefaultValue = "CORSEC"
        dtsItemCategoryList.SelectParameters().Item("rStrItemColumnCode").DefaultValue = "L"
        If (isNewMode) Then
            gvwCSLeft.DataSource = dtsItemCategoryList
            gvwCSLeft.DataBind()
        Else
            gvwCSLeftEdit.DataSource = dtsItemCategoryList
            gvwCSLeftEdit.DataBind()
        End If


        dtsItemCategoryList.SelectParameters().Item("rStrItemProviderCode").DefaultValue = "CORSEC"
        dtsItemCategoryList.SelectParameters().Item("rStrItemColumnCode").DefaultValue = "R"
        If (isNewMode) Then
            gvwCSRight.DataSource = dtsItemCategoryList
            gvwCSRight.DataBind()
        Else
            gvwCSRightEdit.DataSource = dtsItemCategoryList
            gvwCSRightEdit.DataBind()
        End If

        ViewState("bindgrid") = "Y"
    End Sub


#End Region

#Region "Item Inserting, Updating, Deleting"


    Protected Sub frmRequestItem_ItemInserting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewInsertEventArgs) Handles frmRequestItem.ItemInserting
        Dim lstSearchRequestCategory As DropDownList = CType(frmRequestItem.FindControl("lstSearchRequestCategory"), DropDownList)
        Dim txtEmployeeID As TextBox = CType(frmRequestItem.FindControl("txtEmployeeID"), TextBox)
        Dim gvwBankTokenRequestDetail As GridView = New GridView
        Dim StatusPendingTopManagementApproval As Boolean = False

        Dim lblBankTokenActionCode As HiddenField


        gvwBankTokenRequestDetail = CType(frmRequestItem.FindControl("gvwBankTokenRequestDetail"), GridView)


        Dim blnTopMgmtGroup As Boolean = RequestItemManager.CheckTopMgmtGroup(txtEmployeeID.Text, GeneralManager.GetCurrentUserID)

        e.Values("Action") = "INSERT"
        e.Values("Company_Code") = GeneralManager.GetCurrentCompanyCode
        If blnDraft = True Then
            e.Values("Request_Status") = GeneralManager.GetRequestStatusNew
        Else
            '--- skip all approvals
            'If blnTopMgmtGroup Then        
            If "x" = "y" Then
                '--change to all need approval
                e.Values("Request_Status") = GeneralManager.GetRequestStatusPendingHandover
            Else
                If lstSearchRequestCategory.SelectedValue = GeneralManager.GetRequestBankToken Then
                    'Dim chkAdministrator As CheckBox
                    'Dim cbApprover As CheckBox
                    StatusPendingTopManagementApproval = False
                    For Each row In gvwBankTokenRequestDetail.Rows
                        lblBankTokenActionCode = CType(row.FindControl("lblBankTokenActionCode"), HiddenField)
                        'chkAdministrator = CType(row.FindControl("cbAdministrator"), CheckBox)
                        'cbApprover = CType(row.FindControl("cbApprover"), CheckBox)
                        'If chkAdministrator.Checked Or cbApprover.Checked Then
                        If lblBankTokenActionCode.Value = GeneralManager.GetBankTokenAccessApprover Or lblBankTokenActionCode.Value = GeneralManager.GetBankTokenAccessAdministrator Then
                            StatusPendingTopManagementApproval = True
                            Exit For
                        End If
                    Next
                    If StatusPendingTopManagementApproval Then
                        e.Values("Request_Status") = GeneralManager.GetRequestStatusPendingTopManagementApproval
                    Else
                        e.Values("Request_Status") = GeneralManager.GetRequestStatusPendingHODApproval
                    End If
                Else
                    e.Values("Request_Status") = GeneralManager.GetRequestStatusPendingItemProviderReview
                End If
            End If
        End If
        e.Values("Request_Type") = GeneralManager.GetRequestNew
        e.Values("Request_Category") = lstSearchRequestCategory.SelectedValue
        e.Values("Status") = GeneralManager.GetStatusActive
        e.Values("Effective_Date") = Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)

        'combine all remarks
        Dim strAllRemarks As New StringBuilder
        If Not String.IsNullOrEmpty(txtITRemarks.Text) Then strAllRemarks.Append(txtITRemarks.Text)
        If Not String.IsNullOrEmpty(txtHRRemarks.Text) Then strAllRemarks.Append(IIf(strAllRemarks.Length > 0, ",", String.Empty) & txtHRRemarks.Text)
        If Not String.IsNullOrEmpty(txtCSRemarks.Text) Then strAllRemarks.Append(IIf(strAllRemarks.Length > 0, ",", String.Empty) & txtCSRemarks.Text)
        e.Values("Remark") = strAllRemarks.ToString()

    End Sub

    Protected Sub frmRequestItem_ItemUpdating(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewUpdateEventArgs) Handles frmRequestItem.ItemUpdating
        Dim txtRequestItemStatus As HiddenField = CType(frmRequestItem.FindControl("txtRequestItemStatus"), HiddenField)
        Dim txtRequestSysNo As HiddenField = CType(frmRequestItem.FindControl("txtRequestSysNo"), HiddenField)
        Dim txtRequestBy As HiddenField = CType(frmRequestItem.FindControl("txtRequestBy"), HiddenField)
        Dim txtOnBehalfBy As HiddenField = CType(frmRequestItem.FindControl("txtOnBehalfBy"), HiddenField)
        Dim lstSearchRequestCategory As DropDownList = CType(frmRequestItem.FindControl("lstSearchRequestCategory"), DropDownList)
        Dim txtEmployeeID As TextBox = CType(frmRequestItem.FindControl("txtEmployeeID"), TextBox)
        Dim StatusPendingTopManagementApproval As Boolean = False
        Dim gvwBankTokenRequestDetailEdit As GridView = New GridView
        Dim lblBankTokenActionCode As HiddenField


        gvwBankTokenRequestDetailEdit = CType(frmRequestItem.FindControl("gvwBankTokenRequestDetailEdit"), GridView)


        Dim blnTopMgmtGroup As Boolean = RequestItemManager.CheckTopMgmtGroup(txtEmployeeID.Text, txtRequestBy.Value)

        e.NewValues("Action") = "UPDATE"
        e.NewValues("Company_Code") = GeneralManager.GetCurrentCompanyCode
        e.NewValues("Section_ID") = EmployeeManager.GetEmployeeObjectProperty().Section_ID
        e.NewValues("Employee_Id") = txtEmployeeID.Text

        If blnDraft = True Then
            e.NewValues("Request_Status") = GeneralManager.GetRequestStatusNew
        Else
            If blnTopMgmtGroup And e.OldValues("Request_Status") = GeneralManager.GetRequestStatusNew Then
                '--- TopMgmt save the request as draft
                e.NewValues("Request_Status") = GeneralManager.GetRequestStatusPendingHandover
            Else
                If lstSearchRequestCategory.SelectedValue = GeneralManager.GetRequestBankToken Then
                    'Dim chkAdministrator As CheckBox
                    'Dim cbApprover As CheckBox
                    StatusPendingTopManagementApproval = False
                    For Each row In gvwBankTokenRequestDetailEdit.Rows
                        lblBankTokenActionCode = CType(row.FindControl("lblBankTokenActionCode"), HiddenField)
                        'chkAdministrator = CType(row.FindControl("cbAdministrator"), CheckBox)
                        'cbApprover = CType(row.FindControl("cbApprover"), CheckBox)
                        'If chkAdministrator.Checked Or cbApprover.Checked Then
                        If lblBankTokenActionCode.Value = GeneralManager.GetBankTokenAccessApprover Or lblBankTokenActionCode.Value = GeneralManager.GetBankTokenAccessAdministrator Then
                            StatusPendingTopManagementApproval = True
                            Exit For
                        End If
                    Next

                    If StatusPendingTopManagementApproval Then
                        e.NewValues("Request_Status") = GeneralManager.GetRequestStatusPendingTopManagementApproval
                    Else
                        e.NewValues("Request_Status") = GeneralManager.GetRequestStatusPendingHODApproval
                    End If
                Else
                    e.NewValues("Request_Status") = GeneralManager.GetRequestStatusPendingItemProviderReview
                End If
            End If
        End If
        e.NewValues("Previous_Status") = txtRequestItemStatus.Value
        e.NewValues("Status") = GeneralManager.GetStatusActive

        e.NewValues("Effective_Date") = Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)
        If txtRequestItemStatus.Value = GeneralManager.GetRequestStatusNew Then
            'RequestItemManager.DeleteRequestItemRemarks(txtRequestSysNo.Value)
        End If

        'combine all remarks
        Dim strAllRemarks As New StringBuilder
        If Not String.IsNullOrEmpty(txtITRemarksEdit.Text) Then strAllRemarks.Append(txtITRemarksEdit.Text)
        If Not String.IsNullOrEmpty(txtHRRemarksEdit.Text) Then strAllRemarks.Append(IIf(strAllRemarks.Length > 0, ",", String.Empty) & txtHRRemarksEdit.Text)
        If Not String.IsNullOrEmpty(txtCSRemarksEdit.Text) Then strAllRemarks.Append(IIf(strAllRemarks.Length > 0, ",", String.Empty) & txtCSRemarksEdit.Text)
        e.NewValues("Remark") = strAllRemarks.ToString()

        e.NewValues("OnBehalf_By") = txtOnBehalfBy.Value


    End Sub

    Protected Sub frmRequestItem_ItemDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewDeleteEventArgs) Handles frmRequestItem.ItemDeleting

        Dim txtCompanyCode As HiddenField = CType(frmRequestItem.FindControl("txtCompanyCode"), HiddenField)
        Dim txtEmployeeID As TextBox = CType(frmRequestItem.FindControl("txtEmployeeID"), TextBox)
        Dim txtRequestSysNo As HiddenField = CType(frmRequestItem.FindControl("txtRequestSysNo"), HiddenField)
        Dim txtRequestBy As HiddenField = CType(frmRequestItem.FindControl("txtRequestBy"), HiddenField)
        Dim txtRequestItemStatus As HiddenField = CType(frmRequestItem.FindControl("txtRequestItemStatus"), HiddenField)
        e.Keys("Action") = "DELETE"
        e.Keys("Company_Code") = txtCompanyCode.Value
        e.Keys("Employee_ID") = txtEmployeeID.Text
        e.Keys("Request_SysNo") = txtRequestSysNo.Value
        e.Keys("Request_By") = txtRequestBy.Value
        e.Keys("Request_Status") = txtRequestItemStatus.Value
    End Sub

#End Region

#Region "Item Inserted, Updated, Deleted"

    Protected Sub frmRequestItem_ItemInserted(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewInsertedEventArgs) Handles frmRequestItem.ItemInserted

        GeneralManager.PreservedInsertedData(frmRequestItem, e)

    End Sub

    Protected Sub frmRequestItem_ItemUpdated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.FormViewUpdatedEventArgs) Handles frmRequestItem.ItemUpdated

        GeneralManager.PreservedUpdatedData(frmRequestItem, e)

    End Sub

    Protected Sub dtsRequestItem_Inserted(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsRequestItem.Inserted
        Dim HasGeneratedPDF As Boolean = False

        If objEmployee.TransferHistory IsNot Nothing Then
            Call ShowPopupMessage("The selected employee is currently in the process of transferring departments. Item requests are not allowed due to this ongoing transfer process.", "I")
            Return
        End If

        If (e.ReturnValue.MsgCode = "") Then '--- Check For Error
            Dim strApprovalStatus As String = ""
            Dim objMessage As MessageObject = New MessageObject
            Dim txtRequestSysNo As HiddenField = CType(frmRequestItem.FindControl("txtRequestSysNo"), HiddenField)
            Dim objRequestItem As RequestItem = RequestItemManager.GetRequestItem(e.ReturnValue.ReturnKey, objMessage)
            Dim txtEmployeeID As TextBox = CType(frmRequestItem.FindControl("txtEmployeeID"), TextBox)
            Dim txtEmployeeName As TextBox = CType(frmRequestItem.FindControl("txtEmployeeName"), TextBox)
            Dim blnTopMgmtGroup As Boolean = RequestItemManager.CheckTopMgmtGroup(txtEmployeeID.Text, GeneralManager.GetCurrentUserID)

            If objRequestItem.Request_Category = GeneralManager.GetRequestBankToken Then
                SaveBankToken(e.ReturnValue.ReturnKey)
            Else
                ' Insert IT Item Detail
                SaveItemDetails(gvwITLeft, e.ReturnValue.ReturnKey, strApprovalStatus, e)
                SaveItemDetails(gvwITRight, e.ReturnValue.ReturnKey, strApprovalStatus, e)

                ' Insert HR Item Detail
                SaveItemDetails(gvwHRLeft, e.ReturnValue.ReturnKey, strApprovalStatus, e)
                SaveItemDetails(gvwHRRight, e.ReturnValue.ReturnKey, strApprovalStatus, e)

                'CR 19:012

                ' Insert CS Item Detail
                SaveItemDetails(gvwCSLeft, e.ReturnValue.ReturnKey, strApprovalStatus, e)
                SaveItemDetails(gvwCSRight, e.ReturnValue.ReturnKey, strApprovalStatus, e)
            End If

            If (e.ReturnValue.MsgCode <> "") Then
                'Call ShowPopupMessage(e.ReturnValue.MsgCode, "w")
                Dim rObjRequestItem As New RequestItem
                rObjRequestItem.Company_Code = GeneralManager.GetCurrentCompanyCode
                rObjRequestItem.Request_SysNo = e.ReturnValue.ReturnKey
                rObjRequestItem.Request_Status = GeneralManager.GetRequestItemStatusDraft
                rObjRequestItem.Status = GeneralManager.GetRequestItemStatusActive
                rObjRequestItem.LastUpdated_By = GeneralManager.GetCurrentUserID
                RequestItemDB.UpdateRequestItemStatus(rObjRequestItem, objMessage)
                Return
            End If

            If (RequestItemDB.CheckIsOnlySUBSC(GeneralManager.GetCurrentCompanyCode, e.ReturnValue.ReturnKey) = True And Not (ViewState("gvwSubscriptionEdit") Is Nothing)) Then

                'subscription doesnt need to go through approval

                If Not (blnDraft) Then
                    'subscription doesnt need to go through approval
                    Dim rObjRequestItem As New RequestItem
                    rObjRequestItem.Company_Code = GeneralManager.GetCurrentCompanyCode
                    rObjRequestItem.Request_SysNo = e.ReturnValue.ReturnKey
                    rObjRequestItem.Request_Status = GeneralManager.GetRequestItemStatusFulfilled
                    rObjRequestItem.Status = GeneralManager.GetRequestItemStatusActive
                    rObjRequestItem.LastUpdated_By = GeneralManager.GetCurrentUserID
                    RequestItemDB.UpdateRequestItemStatus(rObjRequestItem, objMessage)
                End If

                Response.Redirect("ApprovalList.aspx?StatusType=P")

            Else

                'firefox error
                'ctrItemRequestBankToken.SaveBankToken(e.ReturnValue.ReturnKey, strApprovalStatus)
                If objRequestItem.Request_Category <> GeneralManager.GetRequestBankToken Then

                    Dim lstRequestRemarks As New List(Of RequestItem)
                    ' Insert IT Remarks
                    Dim objRequestRemarks As RequestItem = New RequestItem
                    objRequestRemarks.Request_Status = objRequestItem.Request_Status
                    objRequestRemarks.Request_SysNo = e.ReturnValue.ReturnKey
                    objRequestRemarks.Provider_Code = GeneralManager.GetItemProviderITCode
                    objRequestRemarks.Remark = txtITRemarks.Text
                    objRequestRemarks.Action = "INSERT"

                    objRequestRemarks.Provider_Review_Status = GeneralManager.GetItemProviderReviewStatusReviewed
                    objRequestRemarks.Provider_Review_By = GeneralManager.GetSystemDesc
                    objRequestRemarks.Provider_Review_Date = Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)
                    If Not blnTopMgmtGroup And ItemProviderReviewManager.CheckReviewItemRequired(objRequestRemarks.Provider_Code, e.ReturnValue.ReturnKey) Then
                        objRequestRemarks.Provider_Review_Status = GeneralManager.GetItemProviderReviewStatusPending
                        objRequestRemarks.Provider_Review_By = Nothing
                        objRequestRemarks.Provider_Review_Date = Nothing
                    End If
                    'If txtITRemarks.Text.Trim <> "" Then 
                    'RequestItemManager.InsertUpdateRequestItemRemark(objRequestRemarks, txtEmployeeID.Text, txtEmployeeName.Text, Nothing)
                    lstRequestRemarks.Add(objRequestRemarks)

                    ' Insert HR Remarks
                    objRequestRemarks = New RequestItem
                    objRequestRemarks.Request_Status = objRequestItem.Request_Status
                    objRequestRemarks.Request_SysNo = e.ReturnValue.ReturnKey
                    objRequestRemarks.Provider_Code = GeneralManager.GetItemProviderHRCode
                    objRequestRemarks.Remark = txtHRRemarks.Text
                    objRequestRemarks.Action = "INSERT"
                    'If txtHRRemarks.Text.Trim <> "" Then 

                    objRequestRemarks.Provider_Review_Status = GeneralManager.GetItemProviderReviewStatusReviewed
                    objRequestRemarks.Provider_Review_By = GeneralManager.GetSystemDesc
                    objRequestRemarks.Provider_Review_Date = Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)
                    If Not blnTopMgmtGroup And ItemProviderReviewManager.CheckReviewItemRequired(objRequestRemarks.Provider_Code, e.ReturnValue.ReturnKey) Then
                        objRequestRemarks.Provider_Review_Status = GeneralManager.GetItemProviderReviewStatusPending
                        objRequestRemarks.Provider_Review_By = Nothing
                        objRequestRemarks.Provider_Review_Date = Nothing
                    End If
                    'RequestItemManager.InsertUpdateRequestItemRemark(objRequestRemarks, txtEmployeeID.Text, txtEmployeeName.Text, Nothing)
                    lstRequestRemarks.Add(objRequestRemarks)

                    ' Insert CS Remarks
                    objRequestRemarks = New RequestItem
                    objRequestRemarks.Request_Status = objRequestItem.Request_Status
                    objRequestRemarks.Request_SysNo = e.ReturnValue.ReturnKey
                    objRequestRemarks.Provider_Code = GeneralManager.GetItemProviderCorporateSecretaryCode
                    objRequestRemarks.Remark = txtCSRemarks.Text
                    objRequestRemarks.Action = "INSERT"

                    objRequestRemarks.Provider_Review_Status = GeneralManager.GetItemProviderReviewStatusReviewed
                    objRequestRemarks.Provider_Review_By = GeneralManager.GetSystemDesc
                    objRequestRemarks.Provider_Review_Date = Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)
                    If Not blnTopMgmtGroup And ItemProviderReviewManager.CheckReviewItemRequired(objRequestRemarks.Provider_Code, e.ReturnValue.ReturnKey) Then
                        objRequestRemarks.Provider_Review_Status = GeneralManager.GetItemProviderReviewStatusPending
                        objRequestRemarks.Provider_Review_By = Nothing
                        objRequestRemarks.Provider_Review_Date = Nothing
                    End If

                    'If txtCSRemarks.Text.Trim <> "" Then 
                    lstRequestRemarks.Add(objRequestRemarks)
                    'RequestItemManager.InsertUpdateRequestItemRemark(objRequestRemarks, txtEmployeeID.Text, txtEmployeeName.Text, Nothing)

                    'update all remarks as one transaction
                    If lstRequestRemarks.Count > 0 Then
                        RequestItemManager.InsertUpdateRequestItemRemarks(lstRequestRemarks, txtEmployeeID.Text, txtEmployeeName.Text)
                        HasGeneratedPDF = True
                    End If
                End If

                'If blnTopMgmtGroup And objRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingHandover Then
                If "x" = "y" Then
                    '--change to all need approval
                    '--- skip all approvals
                    ReportManager.SaveItemApprovalForm(e.ReturnValue.ReturnKey)
                    HasGeneratedPDF = True

                    Dim objApproval As Approval = ApprovalManager.GetOutstandingApproval("Item", objRequestItem.Request_SysNo, objMessage)
                    RequestItemManager.SendEmailToItemProvider(objRequestItem, objApproval, objMessage) 'follow-up email
                Else
                    '--- check if all Provider has reviewed
                    If RequestItemManager.GetRequestItemRemarks(e.ReturnValue.ReturnKey, GeneralManager.GetItemProviderReviewStatusReviewed, objMessage).Count =
                     MasterManager.GetMasters(Nothing, Nothing, GeneralManager.GetStatusActive, "SYSITEMPROVIDER", objMessage, Nothing).Count And blnDraft = False And objRequestItem.Request_Category <> GeneralManager.GetRequestBankToken Then
                        Dim txtRequestBy As HiddenField = CType(frmRequestItem.FindControl("txtRequestBy"), HiddenField)
                        objRequestItem = New RequestItem()
                        objRequestItem = RequestItemManager.GetRequestItem(e.ReturnValue.ReturnKey, objMessage)
                        objRequestItem.Request_SysNo = e.ReturnValue.ReturnKey
                        objRequestItem.Company_Code = GeneralManager.GetCurrentCompanyCode
                        objRequestItem.Previous_Status = objRequestItem.Request_Status
                        objRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval
                        objRequestItem.LastUpdated_By = GeneralManager.GetCurrentUserID
                        objRequestItem.Request_By = GeneralManager.GetCurrentUserID
                        RequestItemManager.UpdateRequestStatus(objRequestItem)

                        'ApprovalManager.UpdateApprovalStatus(e.ReturnValue.ReturnKey, GeneralManager.GetApprovalStatusPending, "")

                        'send email To HOD 
                        ApprovalManager.SendEmailItemApprovalMessageToHOD(e.ReturnValue.ReturnKey, txtEmployeeID.Text, txtEmployeeName.Text)
                        HasGeneratedPDF = True
                    ElseIf objRequestItem.Request_Category = GeneralManager.GetRequestBankToken Then
                        ReportManager.SaveItemApprovalForm(e.ReturnValue.ReturnKey)
                        HasGeneratedPDF = True
                        If objRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval Then
                            ApprovalManager.SendEmailItemApprovalMessageToHOD(e.ReturnValue.ReturnKey, txtEmployeeID.Text, txtEmployeeName.Text)
                        ElseIf objRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingTopManagementApproval Then
                            ApprovalManager.SendEmailItemApprovalMessageToGroup(GeneralManager.GetManagementDepartment, e.ReturnValue.ReturnKey, txtEmployeeID.Text, txtEmployeeName.Text)
                        End If
                    Else
                        'ReportManager.SaveItemApprovalForm(e.ReturnValue.ReturnKey)
                        'HasGeneratedPDF = True
                    End If
                End If

                ''''''''''''''''''''''''''''''
                If HasGeneratedPDF = False Then ReportManager.SaveItemApprovalForm(e.ReturnValue.ReturnKey)

                Dim lstExistingItemRequest As List(Of RequestItem) = New List(Of RequestItem)
                'Dim objEmployee As Employee = EmployeeManager.GetEmployee(txtEmployeeID.Text, objMessage)

                lstExistingItemRequest = RequestItemManager.GetRequestItems(txtEmployeeID.Text, "", "", "", "", "", "", "", "", "", "", "", False, "", objMessage)
                If lstExistingItemRequest.Count = 1 And (objEmployee.ReportingTo_ID = GeneralManager.GetCurrentUserID Or objEmployee.HOD_ID = GeneralManager.GetCurrentUserID) Then
                    Dim mpeShowSystemRequest As AjaxControlToolkit.ModalPopupExtender = CType(frmRequestItem.FindControl("mpeShowSystemRequest"), AjaxControlToolkit.ModalPopupExtender)
                    mpeShowSystemRequest.Show()
                Else
                    Response.Redirect("ApprovalList.aspx?StatusType=P")
                End If
            End If



        Else
            If (e.ReturnValue.MsgType = "W") Then '--- Duplication of Record
                Call ShowPopupMessage(Resources.Message.ResourceManager.GetString(e.ReturnValue.MsgCode), e.ReturnValue.MsgType)
            Else '--- Other Errors
                Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(e.ReturnValue.MsgCode), e.ReturnValue.MsgType)
            End If
        End If

    End Sub

    Protected Sub dtsRequestItem_Updated(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsRequestItem.Updated
        Dim HasGeneratedPDF As Boolean = False

        If objEmployee.TransferHistory IsNot Nothing Then
            Call ShowPopupMessage("The selected employee is currently in the process of transferring departments. Item requests are not allowed due to this ongoing transfer process.", "I")
            Return
        End If

        If (e.ReturnValue.MsgCode = "") Then '--- Check For Error
            Dim strApprovalStatus As String = ""
            Dim objMessage As MessageObject = New MessageObject
            Dim objRequestItem As RequestItem = RequestItemManager.GetRequestItem(e.ReturnValue.ReturnKey, objMessage)
            Dim txtRequestItemStatus As HiddenField = CType(frmRequestItem.FindControl("txtRequestItemStatus"), HiddenField)
            Dim txtRequestBy As HiddenField = CType(frmRequestItem.FindControl("txtRequestBy"), HiddenField)
            txtRequestItemStatus.Value = objRequestItem.Request_Status
            Dim txtEmployeeID As TextBox = CType(frmRequestItem.FindControl("txtEmployeeID"), TextBox)
            Dim txtEmployeeName As TextBox = CType(frmRequestItem.FindControl("txtEmployeeName"), TextBox)
            Dim blnTopMgmtGroup As Boolean = RequestItemManager.CheckTopMgmtGroup(txtEmployeeID.Text, txtRequestBy.Value)

            RequestItemManager.DeleteRequestItemDetails(e.ReturnValue.ReturnKey)
            RequestItemManager.DeleteRequestItemBankTokens(e.ReturnValue.ReturnKey)
            'RequestItemManager.DeleteRequestItemRemarks(e.ReturnValue.ReturnKey)
            ApprovalManager.DeleteApprovalItems(e.ReturnValue.ReturnKey)

            If objRequestItem.Request_Category = GeneralManager.GetRequestBankToken Then
                SaveBankToken(e.ReturnValue.ReturnKey)
            Else
                ' Insert IT Item Detail
                SaveItemDetails(gvwITLeftEdit, e.ReturnValue.ReturnKey, strApprovalStatus, e)
                SaveItemDetails(gvwITRightEdit, e.ReturnValue.ReturnKey, strApprovalStatus, e)

                ' Insert HR Item Detail
                SaveItemDetails(gvwHRLeftEdit, e.ReturnValue.ReturnKey, strApprovalStatus, e)
                SaveItemDetails(gvwHRRightEdit, e.ReturnValue.ReturnKey, strApprovalStatus, e)

                ' Insert CS Item Detail
                SaveItemDetails(gvwCSLeftEdit, e.ReturnValue.ReturnKey, strApprovalStatus, e)
                SaveItemDetails(gvwCSRightEdit, e.ReturnValue.ReturnKey, strApprovalStatus, e)

            End If

            If (e.ReturnValue.MsgCode <> "") Then
                'Call ShowPopupMessage(e.ReturnValue.MsgCode, "w")
                Dim rObjRequestItem As New RequestItem
                rObjRequestItem.Company_Code = GeneralManager.GetCurrentCompanyCode
                rObjRequestItem.Request_SysNo = e.ReturnValue.ReturnKey
                rObjRequestItem.Request_Status = GeneralManager.GetRequestItemStatusDraft
                rObjRequestItem.Status = GeneralManager.GetRequestItemStatusActive
                rObjRequestItem.LastUpdated_By = GeneralManager.GetCurrentUserID
                RequestItemDB.UpdateRequestItemStatus(rObjRequestItem, objMessage)

                Return
            End If


            If (RequestItemDB.CheckIsOnlySUBSC(GeneralManager.GetCurrentCompanyCode, e.ReturnValue.ReturnKey) = True And Not (ViewState("gvwSubscriptionEdit") Is Nothing)) Then

                If Not (blnDraft) Then
                    'subscription doesnt need to go through approval
                    Dim rObjRequestItem As New RequestItem
                    rObjRequestItem.Company_Code = GeneralManager.GetCurrentCompanyCode
                    rObjRequestItem.Request_SysNo = e.ReturnValue.ReturnKey
                    rObjRequestItem.Request_Status = GeneralManager.GetRequestItemStatusFulfilled
                    rObjRequestItem.Status = GeneralManager.GetRequestItemStatusActive
                    rObjRequestItem.LastUpdated_By = GeneralManager.GetCurrentUserID
                    RequestItemDB.UpdateRequestItemStatus(rObjRequestItem, objMessage)
                End If


                Response.Redirect("ApprovalList.aspx?StatusType=P")

            Else

                'ReportManager.SaveItemApprovalForm(e.ReturnValue.ReturnKey)
                'SaveBankToken(e.ReturnValue.ReturnKey, strApprovalStatus)
                If objRequestItem.Request_Category <> GeneralManager.GetRequestBankToken Then

                    Dim lstRequestRemarks As New List(Of RequestItem)

                    'firefox error
                    'ctrItemRequestBankTokenEdit.SaveBankToken(e.ReturnValue.ReturnKey, strApprovalStatus)
                    Dim objRequestRemarks As RequestItem = Nothing

                    'IT Item provider 
                    objRequestRemarks = RequestItemManager.GetRequestItemRemark(e.ReturnValue.ReturnKey, GeneralManager.GetItemProviderITCode, objMessage)
                    Dim lstApprovalAction As List(Of Approval) = ApprovalManager.GetRequestActions(e.ReturnValue.ReturnKey, objMessage, "action_date")

                    If objRequestRemarks Is Nothing Then
                        ' Insert IT Remarks
                        objRequestRemarks = New RequestItem
                        objRequestRemarks.Request_Status = objRequestItem.Request_Status
                        objRequestRemarks.Request_SysNo = e.ReturnValue.ReturnKey
                        objRequestRemarks.Provider_Code = GeneralManager.GetItemProviderITCode
                        objRequestRemarks.Remark = txtITRemarksEdit.Text
                        objRequestRemarks.Action = "INSERT"
                        objRequestRemarks.Provider_Review_Status = GeneralManager.GetItemProviderReviewStatusReviewed
                        objRequestRemarks.Provider_Review_By = GeneralManager.GetSystemDesc
                        objRequestRemarks.Provider_Review_Date = Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)
                        If Not blnTopMgmtGroup And ItemProviderReviewManager.CheckReviewItemRequired(objRequestRemarks.Provider_Code, e.ReturnValue.ReturnKey) Then
                            objRequestRemarks.Provider_Review_Status = GeneralManager.GetItemProviderReviewStatusPending
                            objRequestRemarks.Provider_Review_By = Nothing
                            objRequestRemarks.Provider_Review_Date = Nothing
                        End If

                        'RequestItemManager.InsertUpdateRequestItemRemark(objRequestRemarks, txtEmployeeID.Text, txtEmployeeName.Text, Nothing)
                        lstRequestRemarks.Add(objRequestRemarks)
                    ElseIf (objRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingItemProviderReview Or objRequestItem.Request_Status = GeneralManager.GetRequestStatusNew) And
                      objRequestRemarks.Provider_Review_Status = GeneralManager.GetItemProviderReviewStatusReviewed And
                      objRequestRemarks.Provider_Review_By <> GeneralManager.GetSystemDesc Then

                        'RequestItemManager.UpdateRequestItemRemarksStatus(objRequestRemarks.Request_SysNo, objRequestRemarks.Provider_Code, GeneralManager.GetItemProviderReviewStatusPending)
                        If lstApprovalAction.Count > 0 Then
                            '--check HOD or TopMgmt rejection
                            Dim objTopApproval As Approval = lstApprovalAction.Item(lstApprovalAction.Count - 2)
                            If (objTopApproval.Action_Code = GeneralManager.GetHODReject Or objTopApproval.Action_Code = GeneralManager.GetTopManagementReject) Then
                                objRequestRemarks = New RequestItem
                                objRequestRemarks.Request_Status = objRequestItem.Request_Status
                                objRequestRemarks.Request_SysNo = e.ReturnValue.ReturnKey
                                objRequestRemarks.Provider_Code = GeneralManager.GetItemProviderITCode
                                objRequestRemarks.Remark = ""
                                objRequestRemarks.Action = "UPDATE"
                                objRequestRemarks.Provider_Review_Status = GeneralManager.GetItemProviderReviewStatusPending
                                objRequestRemarks.Provider_Review_By = Nothing
                                objRequestRemarks.Provider_Review_Date = Nothing
                                'RequestItemManager.InsertUpdateRequestItemRemark(objRequestRemarks, txtEmployeeID.Text, txtEmployeeName.Text, Nothing)
                                lstRequestRemarks.Add(objRequestRemarks)
                            End If
                        End If
                    ElseIf objRequestRemarks.Provider_Review_Status <> GeneralManager.GetItemProviderReviewStatusReviewed Then
                        If ItemProviderReviewManager.CheckReviewItemRequired(objRequestRemarks.Provider_Code, e.ReturnValue.ReturnKey) Then
                            UpdateRequestRemark(e.ReturnValue.ReturnKey, GeneralManager.GetItemProviderITCode, txtITRemarksEdit.Text, objRequestRemarks.Provider_Comment, GeneralManager.GetItemProviderReviewStatusPending, "")
                        Else
                            objRequestRemarks = New RequestItem
                            objRequestRemarks.Request_Status = objRequestItem.Request_Status
                            objRequestRemarks.Request_SysNo = e.ReturnValue.ReturnKey
                            objRequestRemarks.Provider_Code = GeneralManager.GetItemProviderITCode
                            objRequestRemarks.Provider_Review_Status = GeneralManager.GetItemProviderReviewStatusReviewed
                            objRequestRemarks.Provider_Review_By = GeneralManager.GetSystemDesc
                            objRequestRemarks.Provider_Review_Date = Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)
                            'RequestItemManager.InsertUpdateRequestItemRemark(objRequestRemarks, txtEmployeeID.Text, txtEmployeeName.Text, Nothing)
                            lstRequestRemarks.Add(objRequestRemarks)
                        End If
                    End If

                    'HR Item provider 
                    objRequestRemarks = Nothing
                    objRequestRemarks = RequestItemManager.GetRequestItemRemark(e.ReturnValue.ReturnKey, GeneralManager.GetItemProviderHRCode, objMessage)
                    If objRequestRemarks Is Nothing Then
                        ' Insert HR Remarks
                        objRequestRemarks = New RequestItem()
                        objRequestRemarks.Request_Status = objRequestItem.Request_Status
                        objRequestRemarks.Request_SysNo = e.ReturnValue.ReturnKey
                        objRequestRemarks.Provider_Code = GeneralManager.GetItemProviderHRCode
                        objRequestRemarks.Remark = txtHRRemarksEdit.Text
                        objRequestRemarks.Action = "INSERT"
                        objRequestRemarks.Provider_Review_Status = GeneralManager.GetItemProviderReviewStatusReviewed
                        objRequestRemarks.Provider_Review_By = GeneralManager.GetSystemDesc
                        objRequestRemarks.Provider_Review_Date = Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)
                        If Not blnTopMgmtGroup And ItemProviderReviewManager.CheckReviewItemRequired(objRequestRemarks.Provider_Code, e.ReturnValue.ReturnKey) Then
                            objRequestRemarks.Provider_Review_Status = GeneralManager.GetItemProviderReviewStatusPending
                            objRequestRemarks.Provider_Review_By = Nothing
                            objRequestRemarks.Provider_Review_Date = Nothing
                        End If

                        'RequestItemManager.InsertUpdateRequestItemRemark(objRequestRemarks, txtEmployeeID.Text, txtEmployeeName.Text, Nothing)
                        lstRequestRemarks.Add(objRequestRemarks)
                        'ElseIf objRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingItemProviderReview And objRequestRemarks.Provider_Review_Status = GeneralManager.GetItemProviderReviewStatusReviewed And objRequestRemarks.Provider_Review_By <> GeneralManager.GetSystemDesc Then
                    ElseIf (objRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingItemProviderReview Or objRequestItem.Request_Status = GeneralManager.GetRequestStatusNew) And
                            objRequestRemarks.Provider_Review_Status = GeneralManager.GetItemProviderReviewStatusReviewed And
                            objRequestRemarks.Provider_Review_By <> GeneralManager.GetSystemDesc Then
                        'HR done review
                        If lstApprovalAction.Count > 0 Then
                            '--check HOD or TopMgmt rejection
                            Dim objTopApproval As Approval = lstApprovalAction.Item(lstApprovalAction.Count - 2)
                            If (objTopApproval.Action_Code = GeneralManager.GetHODReject Or objTopApproval.Action_Code = GeneralManager.GetTopManagementReject) Then
                                objRequestRemarks = New RequestItem()
                                objRequestRemarks.Request_Status = objRequestItem.Request_Status
                                objRequestRemarks.Request_SysNo = e.ReturnValue.ReturnKey
                                objRequestRemarks.Provider_Code = GeneralManager.GetItemProviderHRCode
                                objRequestRemarks.Remark = ""
                                objRequestRemarks.Action = "UPDATE"
                                objRequestRemarks.Provider_Review_Status = GeneralManager.GetItemProviderReviewStatusPending
                                objRequestRemarks.Provider_Review_By = Nothing
                                objRequestRemarks.Provider_Review_Date = Nothing
                                'RequestItemManager.InsertUpdateRequestItemRemark(objRequestRemarks, txtEmployeeID.Text, txtEmployeeName.Text, Nothing)
                                lstRequestRemarks.Add(objRequestRemarks)
                            End If
                        End If

                    ElseIf objRequestRemarks.Provider_Review_Status <> GeneralManager.GetItemProviderReviewStatusReviewed Then

                        If ItemProviderReviewManager.CheckReviewItemRequired(objRequestRemarks.Provider_Code, e.ReturnValue.ReturnKey) Then
                            UpdateRequestRemark(e.ReturnValue.ReturnKey, GeneralManager.GetItemProviderHRCode, txtHRRemarksEdit.Text, objRequestRemarks.Provider_Comment, GeneralManager.GetItemProviderReviewStatusPending, "")
                        Else
                            objRequestRemarks = New RequestItem()
                            objRequestRemarks.Request_Status = objRequestItem.Request_Status
                            objRequestRemarks.Request_SysNo = e.ReturnValue.ReturnKey
                            objRequestRemarks.Provider_Code = GeneralManager.GetItemProviderHRCode
                            objRequestRemarks.Provider_Review_Status = GeneralManager.GetItemProviderReviewStatusReviewed
                            objRequestRemarks.Provider_Review_By = GeneralManager.GetSystemDesc
                            objRequestRemarks.Provider_Review_Date = Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)
                            'RequestItemManager.InsertUpdateRequestItemRemark(objRequestRemarks, txtEmployeeID.Text, txtEmployeeName.Text, Nothing)
                            lstRequestRemarks.Add(objRequestRemarks)
                        End If
                    End If

                    'Corp.Sec Item provider 
                    objRequestRemarks = Nothing
                    objRequestRemarks = RequestItemManager.GetRequestItemRemark(e.ReturnValue.ReturnKey, GeneralManager.GetItemProviderCorporateSecretaryCode, objMessage)
                    If objRequestRemarks Is Nothing Then
                        ' Insert CS Remarks
                        objRequestRemarks = New RequestItem()
                        objRequestRemarks.Request_Status = objRequestItem.Request_Status
                        objRequestRemarks.Request_SysNo = e.ReturnValue.ReturnKey
                        objRequestRemarks.Provider_Code = GeneralManager.GetItemProviderCorporateSecretaryCode
                        objRequestRemarks.Remark = txtCSRemarksEdit.Text
                        objRequestRemarks.Action = "INSERT"
                        objRequestRemarks.Provider_Review_Status = GeneralManager.GetItemProviderReviewStatusReviewed
                        objRequestRemarks.Provider_Review_By = GeneralManager.GetSystemDesc
                        objRequestRemarks.Provider_Review_Date = Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)
                        If Not blnTopMgmtGroup And ItemProviderReviewManager.CheckReviewItemRequired(objRequestRemarks.Provider_Code, e.ReturnValue.ReturnKey) Then
                            objRequestRemarks.Provider_Review_Status = GeneralManager.GetItemProviderReviewStatusPending
                            objRequestRemarks.Provider_Review_By = Nothing
                            objRequestRemarks.Provider_Review_Date = Nothing
                        End If

                        'RequestItemManager.InsertUpdateRequestItemRemark(objRequestRemarks, txtEmployeeID.Text, txtEmployeeName.Text, Nothing)
                        lstRequestRemarks.Add(objRequestRemarks)

                        ' ElseIf objRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingItemProviderReview And objRequestRemarks.Provider_Review_Status = GeneralManager.GetItemProviderReviewStatusReviewed And objRequestRemarks.Provider_Review_By <> GeneralManager.GetSystemDesc Then
                    ElseIf (objRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingItemProviderReview Or objRequestItem.Request_Status = GeneralManager.GetRequestStatusNew) And
                            objRequestRemarks.Provider_Review_Status = GeneralManager.GetItemProviderReviewStatusReviewed And
                            objRequestRemarks.Provider_Review_By <> GeneralManager.GetSystemDesc Then

                        If lstApprovalAction.Count > 0 Then
                            '--check HOD or TopMgmt rejection
                            Dim objTopApproval As Approval = lstApprovalAction.Item(lstApprovalAction.Count - 2)
                            If (objTopApproval.Action_Code = GeneralManager.GetHODReject Or objTopApproval.Action_Code = GeneralManager.GetTopManagementReject) Then
                                objRequestRemarks = New RequestItem()
                                objRequestRemarks.Request_Status = objRequestItem.Request_Status
                                objRequestRemarks.Request_SysNo = e.ReturnValue.ReturnKey
                                objRequestRemarks.Provider_Code = GeneralManager.GetItemProviderCorporateSecretaryCode
                                objRequestRemarks.Remark = ""
                                objRequestRemarks.Action = "UPDATE"
                                objRequestRemarks.Provider_Review_Status = GeneralManager.GetItemProviderReviewStatusPending
                                objRequestRemarks.Provider_Review_By = Nothing
                                objRequestRemarks.Provider_Review_Date = Nothing
                                'RequestItemManager.InsertUpdateRequestItemRemark(objRequestRemarks, txtEmployeeID.Text, txtEmployeeName.Text, Nothing)
                                lstRequestRemarks.Add(objRequestRemarks)
                            End If
                        End If
                    ElseIf objRequestRemarks.Provider_Review_Status <> GeneralManager.GetItemProviderReviewStatusReviewed Then

                        If ItemProviderReviewManager.CheckReviewItemRequired(objRequestRemarks.Provider_Code, e.ReturnValue.ReturnKey) Then
                            UpdateRequestRemark(e.ReturnValue.ReturnKey, GeneralManager.GetItemProviderCorporateSecretaryCode, txtCSRemarksEdit.Text, objRequestRemarks.Provider_Comment, GeneralManager.GetItemProviderReviewStatusPending, "")
                        Else
                            objRequestRemarks = New RequestItem()
                            objRequestRemarks.Request_Status = objRequestItem.Request_Status
                            objRequestRemarks.Provider_Review_Status = GeneralManager.GetItemProviderReviewStatusReviewed
                            objRequestRemarks.Provider_Review_By = GeneralManager.GetSystemDesc
                            objRequestRemarks.Provider_Review_Date = Format(Date.Now, GeneralManager.GetDateTimeEntryFormatConfig)
                            'RequestItemManager.InsertUpdateRequestItemRemark(objRequestRemarks, txtEmployeeID.Text, txtEmployeeName.Text, Nothing)
                            lstRequestRemarks.Add(objRequestRemarks)
                        End If
                    End If
                    'update all remarks as a one transaction
                    If lstRequestRemarks.Count > 0 Then
                        RequestItemManager.InsertUpdateRequestItemRemarks(lstRequestRemarks, txtEmployeeID.Text, txtEmployeeName.Text)
                        HasGeneratedPDF = True
                    End If
                End If

                'If blnTopMgmtGroup And objRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingHandover Then
                '--- skip all approvals
                If "x" = "y" Then
                    '--change to all need approval
                    ReportManager.SaveItemApprovalForm(e.ReturnValue.ReturnKey)
                    HasGeneratedPDF = True

                    Dim objApproval As Approval = ApprovalManager.GetOutstandingApproval("Item", objRequestItem.Request_SysNo, objMessage)
                    RequestItemManager.SendEmailToItemProvider(objRequestItem, objApproval, objMessage)
                    Response.Redirect("ApprovalList.aspx?StatusType=P")
                Else
                    '''''''''''''''''''check if all Provider has reviewed
                    If RequestItemManager.GetRequestItemRemarks(e.ReturnValue.ReturnKey, GeneralManager.GetItemProviderReviewStatusReviewed, objMessage).Count =
                     MasterManager.GetMasters(Nothing, Nothing, GeneralManager.GetStatusActive, "SYSITEMPROVIDER", objMessage, Nothing).Count And blnDraft = False And objRequestItem.Request_Category <> GeneralManager.GetRequestBankToken Then
                        'Dim txtRequestBy As HiddenField = CType(frmRequestItem.FindControl("txtRequestBy"), HiddenField)

                        objRequestItem.Request_SysNo = e.ReturnValue.ReturnKey
                        objRequestItem.Company_Code = GeneralManager.GetCurrentCompanyCode
                        objRequestItem.Previous_Status = objRequestItem.Request_Status
                        objRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval
                        objRequestItem.LastUpdated_By = GeneralManager.GetCurrentUserID
                        objRequestItem.Request_By = txtRequestBy.Value
                        RequestItemManager.UpdateRequestStatus(objRequestItem)

                        'ApprovalManager.UpdateApprovalStatus(e.ReturnValue.ReturnKey, GeneralManager.GetApprovalStatusPending, "")

                        'send email To HOD 
                        ApprovalManager.SendEmailItemApprovalMessageToHOD(e.ReturnValue.ReturnKey, txtEmployeeID.Text, txtEmployeeName.Text)
                        HasGeneratedPDF = True
                    ElseIf blnDraft = False Then

                        'Dim objMessageAction As MessageObject = Nothing
                        'Dim objApproval As Approval = New Approval
                        'objApproval.Request_ID = e.ReturnValue.ReturnKey
                        'objApproval.Company_Code = GeneralManager.GetCurrentCompanyCode
                        'objApproval.Action_By = GeneralManager.GetCurrentUserID

                        'objApproval.Action_Description = GeneralManager.GetRequestorSubmit
                        'objApproval.Previous_Status = GeneralManager.GetRequestStatusNew
                        'If objRequestItem.Request_Category = GeneralManager.GetRequestBankToken Then
                        '  Dim gvwBankTokenGroupDetails As GridView = CType(frmRequestItem.FindControl("gvwBankTokenGroupDetails"), GridView)
                        '  If frmRequestItem.CurrentMode <> FormViewMode.Insert Then
                        '    gvwBankTokenGroupDetails = CType(frmRequestItem.FindControl("gvwBankTokenGroupDetailsEdit"), GridView)
                        '  End If
                        '  If gvwBankTokenGroupDetails.Columns(4).Visible = True Then
                        '    objApproval.Next_Status = GeneralManager.GetRequestStatusPendingTopManagementApproval
                        '  Else
                        '    objApproval.Next_Status = GeneralManager.GetRequestStatusPendingHODApproval
                        '  End If
                        'Else
                        '  objApproval.Next_Status = GeneralManager.GetRequestStatusPendingItemProviderReview
                        'End If
                        'objMessageAction = ApprovalManager.InsertRequestAction(objApproval)
                        If Not HasGeneratedPDF Then
                            ReportManager.SaveItemApprovalForm(e.ReturnValue.ReturnKey)
                            HasGeneratedPDF = True
                        End If
                        If objRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval Then
                            ApprovalManager.SendEmailItemApprovalMessageToHOD(e.ReturnValue.ReturnKey, txtEmployeeID.Text, txtEmployeeName.Text)
                        ElseIf objRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingTopManagementApproval Then
                            ApprovalManager.SendEmailItemApprovalMessageToGroup(GeneralManager.GetManagementDepartment, e.ReturnValue.ReturnKey, txtEmployeeID.Text, txtEmployeeName.Text)
                        End If
                    Else
                        'ReportManager.SaveItemApprovalForm(e.ReturnValue.ReturnKey)
                        'HasGeneratedPDF = True
                    End If
                    '''''''''''''''''''
                    If HasGeneratedPDF = False Then ReportManager.SaveItemApprovalForm(e.ReturnValue.ReturnKey)

                    Dim lstSystemAccess As List(Of SystemAccess) = New List(Of SystemAccess)
                    lstSystemAccess = SystemAccessManager.GetRequestItemApps(e.ReturnValue.ReturnKey, objMessage)
                    If lstSystemAccess.Count > 0 Then
                        If Request.QueryString("type") IsNot Nothing Then
                            Response.AddHeader("REFRESH", "2;URL=RequestItemAppsBrowse.aspx?id=" & e.ReturnValue.ReturnKey & "&eid=" & Request.QueryString("eid") & "&type=" & Request.QueryString("type"))
                        Else
                            Response.AddHeader("REFRESH", "2;URL=RequestItemAppsBrowse.aspx?id=" & e.ReturnValue.ReturnKey & "&eid=" & Request.QueryString("eid"))
                        End If
                    Else
                        'If Request.QueryString("type") IsNot Nothing Then
                        '  Response.AddHeader("REFRESH", "2;URL=RequestItemEntry.aspx?id=" & e.ReturnValue.ReturnKey & "&eid=" & Request.QueryString("eid") & "&type=" & Request.QueryString("type"))
                        'Else
                        '  Response.AddHeader("REFRESH", "2;URL=RequestItemEntry.aspx?id=" & e.ReturnValue.ReturnKey & "&eid=" & Request.QueryString("eid"))
                        'End If
                        Response.Redirect("ApprovalList.aspx?StatusType=P")
                    End If
                End If
            End If



        Else
            If (e.ReturnValue.MsgType = "W") Then '--- Duplication of Record
                Call ShowPopupMessage(Resources.Message.ResourceManager.GetString(e.ReturnValue.MsgCode), e.ReturnValue.MsgType)
            Else '--- Other Errors
                Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(e.ReturnValue.MsgCode), e.ReturnValue.MsgType)
            End If
        End If
    End Sub

    Protected Sub dtsRequestItem_Deleted(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsRequestItem.Deleted

        If (e.ReturnValue.MsgCode = "") Then '--- Check For Error      
            Call BackToBrowsePage()
        Else
            Call ShowPopupMessage(Resources.ErrorMsg.ResourceManager.GetString(e.ReturnValue.MsgCode), e.ReturnValue.MsgType)
        End If

    End Sub

    Protected Sub dtsRequestItem_Selected(ByVal sender As Object, ByVal e As ObjectDataSourceStatusEventArgs) Handles dtsRequestItem.Selected

        If (e.OutputParameters("rObjMessage").MsgCode <> "") Then '--- Check For Error
            Response.Redirect("MessagePage.aspx?msgcode=" & e.OutputParameters("rObjMessage").MsgCode)
        End If

    End Sub

#End Region

#Region "Button Action"

    Protected Sub btnCloseRequestItem_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Call BackToBrowsePage()
    End Sub



    Protected Sub btnAddNewRequest_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim mvNewRequest As MultiView = CType(frmRequestItem.FindControl("mvNewRequest"), MultiView)
        Dim vwDraftList As View = CType(mvNewRequest.FindControl("vwDraftList"), View)
        Dim vwNewEntryScreen As View = CType(mvNewRequest.FindControl("vwNewEntryScreen"), View)
        Dim vwNewBankTokenScreen As View = CType(mvNewRequest.FindControl("vwNewBankTokenScreen"), View)
        Dim lstSearchRequestCategory As DropDownList = CType(frmRequestItem.FindControl("lstSearchRequestCategory"), DropDownList)

        If lstSearchRequestCategory.SelectedValue = GeneralManager.GetRequestBankToken Then
            If (vwNewBankTokenScreen IsNot Nothing) Then
                mvNewRequest.SetActiveView(vwNewBankTokenScreen)
            End If

        Else
            If (vwNewEntryScreen IsNot Nothing) Then
                mvNewRequest.SetActiveView(vwNewEntryScreen)
                TabChecking()
                HideEmptyTab()
            End If

        End If

    End Sub

    Protected Sub mvNewRequest_ActiveViewChanged()
        Try
            ' Get references to the MultiView and its Views
            Dim mvNewRequest As MultiView = TryCast(frmRequestItem.FindControl("mvNewRequest"), MultiView)
            If mvNewRequest Is Nothing Then Throw New Exception("MultiView 'mvNewRequest' not found.")

            Dim vwModifyEntryScreen As View = TryCast(frmRequestItem.FindControl("vwModifyEntryScreen"), View)
            Dim vwDraftList As View = TryCast(mvNewRequest.FindControl("vwDraftList"), View)
            Dim vwNewEntryScreen As View = TryCast(mvNewRequest.FindControl("vwNewEntryScreen"), View)
            Dim vwEmptyScreen As View = TryCast(mvNewRequest.FindControl("vwEmptyScreen"), View)

            ' Get references to buttons
            Dim btnAddNewRequest As Button = TryCast(frmRequestItem.FindControl("btnAddNewRequest"), Button)
            Dim btnSaveAsDraft As Button = TryCast(frmRequestItem.FindControl("btnSaveAsDraft"), Button)
            Dim btnSaveRequestItem As Button = TryCast(frmRequestItem.FindControl("btnSaveRequestItem"), Button)
            Dim btnLockModeRequestItem As Button = TryCast(frmRequestItem.FindControl("btnLockModeRequestItem"), Button)

            ' Ensure active view is not null
            If mvNewRequest.GetActiveView Is Nothing Then Throw New Exception("Active view in MultiView is null.")

            ' Handle visibility based on the active view
            If (vwDraftList IsNot Nothing AndAlso mvNewRequest.GetActiveView.ID = vwDraftList.ID) OrElse
           (vwEmptyScreen IsNot Nothing AndAlso mvNewRequest.GetActiveView.ID = vwEmptyScreen.ID) Then
                If btnAddNewRequest IsNot Nothing Then btnAddNewRequest.Visible = True
                If btnSaveAsDraft IsNot Nothing Then btnSaveAsDraft.Visible = False
                If btnSaveRequestItem IsNot Nothing Then btnSaveRequestItem.Visible = False
            Else
                If vwNewEntryScreen IsNot Nothing AndAlso mvNewRequest.GetActiveView.ID = vwNewEntryScreen.ID Then
                    If btnAddNewRequest IsNot Nothing Then btnAddNewRequest.Visible = False
                    If btnSaveAsDraft IsNot Nothing Then btnSaveAsDraft.Visible = True
                    If btnSaveRequestItem IsNot Nothing Then btnSaveRequestItem.Visible = True
                    TabChecking()
                    HideEmptyTab()
                Else
                    If btnAddNewRequest IsNot Nothing Then btnAddNewRequest.Visible = False
                    If btnSaveAsDraft IsNot Nothing Then btnSaveAsDraft.Visible = True
                    If btnSaveRequestItem IsNot Nothing Then btnSaveRequestItem.Visible = True
                    TabChecking()
                    HideEmptyTab()
                End If
            End If

            If btnLockModeRequestItem IsNot Nothing Then
                If (btnLockModeRequestItem.CommandArgument <> "View") Then
                    SetEnableLockUnlockButton(False)
                End If
            End If
        Catch ex As Exception
            GeneralManager.Log(
            "[" & GeneralManager.GetUAMSiteName() & "] mvNewRequest_ActiveViewChanged" +
            ex.ToString()
        )
        End Try
    End Sub


    'Protected Sub mvNewRequest_ActiveViewChanged()

    '    Try

    '        Dim mvNewRequest As MultiView = CType(frmRequestItem.FindControl("mvNewRequest"), MultiView)
    '        Dim vwModifyEntryScreen As View = CType(frmRequestItem.FindControl("vwModifyEntryScreen"), View)
    '        Dim vwDraftList As View = CType(mvNewRequest.FindControl("vwDraftList"), View)
    '        Dim vwNewEntryScreen As View = CType(mvNewRequest.FindControl("vwNewEntryScreen"), View)
    '        Dim vwEmptyScreen As View = CType(mvNewRequest.FindControl("vwEmptyScreen"), View)

    '        Dim btnAddNewRequest As Button = CType(frmRequestItem.FindControl("btnAddNewRequest"), Button)
    '        Dim btnSaveAsDraft As Button = CType(frmRequestItem.FindControl("btnSaveAsDraft"), Button)
    '        Dim btnSaveRequestItem As Button = CType(frmRequestItem.FindControl("btnSaveRequestItem"), Button)
    '        Dim btnLockModeRequestItem As Button = CType(frmRequestItem.FindControl("btnLockModeRequestItem"), Button)

    '        If mvNewRequest.GetActiveView.ID = vwDraftList.ID Or mvNewRequest.GetActiveView.ID = vwEmptyScreen.ID Then
    '            btnAddNewRequest.Visible = True
    '            btnSaveAsDraft.Visible = False
    '            btnSaveRequestItem.Visible = False
    '        Else
    '            If vwNewEntryScreen IsNot Nothing Then
    '                If mvNewRequest.GetActiveView.ID = vwNewEntryScreen.ID Then
    '                    btnAddNewRequest.Visible = False
    '                    btnSaveAsDraft.Visible = True
    '                    btnSaveRequestItem.Visible = True
    '                    TabChecking()
    '                    HideEmptyTab()
    '                Else
    '                    'ShowPopupMessage(mvNewRequest.GetActiveView.ID, "W")
    '                    btnAddNewRequest.Visible = False
    '                    btnSaveAsDraft.Visible = True
    '                    btnSaveRequestItem.Visible = True
    '                    TabChecking()
    '                    HideEmptyTab()
    '                End If
    '            Else
    '                btnSaveAsDraft.Visible = True
    '                btnSaveRequestItem.Visible = True
    '                Dim lstSearchRequestCategory As DropDownList = CType(frmRequestItem.FindControl("lstSearchRequestCategory"), DropDownList)
    '                If lstSearchRequestCategory.SelectedValue = GeneralManager.GetRequestBankToken Then
    '                Else
    '                    TabChecking()
    '                    HideEmptyTab()
    '                End If

    '            End If
    '        End If
    '        If btnLockModeRequestItem IsNot Nothing Then
    '            If (btnLockModeRequestItem.CommandArgument <> "View") Then
    '                SetEnableLockUnlockButton(False)
    '            End If
    '        End If
    '    Catch ex As Exception
    '        GeneralManager.sentEmail_direct(GeneralManager.GetTechnicalSupportEmail_Secondary(), "[" + GeneralManager.GetUAMSiteName + "] mvNewRequest_ActiveViewChanged", ex.ToString())
    '    End Try



    'End Sub

    Protected Sub btnLockModeRequestItem_Click()
        Dim btnLockModeRequestItem As Button = CType(frmRequestItem.FindControl("btnLockModeRequestItem"), Button)
        Dim txtRequestSysNo As HiddenField = CType(frmRequestItem.FindControl("txtRequestSysNo"), HiddenField)
        Dim txtEmployeeID As TextBox = CType(frmRequestItem.FindControl("txtEmployeeID"), TextBox)
        Dim txtRequestItemStatus As HiddenField = CType(frmRequestItem.FindControl("txtRequestItemStatus"), HiddenField)

        Dim ObjMessage As MessageObject = Nothing


        If (btnLockModeRequestItem.CommandArgument = "View") Then
            Call SetEnableLockUnlockButton(False)
            Call UnlockRecord()
            'Call CheckRestriction_EditMode_AddNewRequestButton()
            Call CheckRestriction_EditMode_AuditRequestButton()
            Call CheckRestriction_EditMode_PrintRequestButton()
            Call CheckRestriction_EditMode_PrintSummarySystemRequestButton()

            frmRequestItem.DataBind()
        Else

            Dim txtRequestBy As HiddenField = CType(frmRequestItem.FindControl("txtRequestBy"), HiddenField)
            Dim txtOnBehalfBy As HiddenField = CType(frmRequestItem.FindControl("txtOnBehalfBy"), HiddenField)

            'If txtRequestItemStatus.Value = GeneralManager.GetRequestStatusPendingHODApproval Or txtRequestItemStatus.Value = GeneralManager.GetRequestStatusPendingTopManagementApproval Or _
            '   (txtRequestItemStatus.Value = GeneralManager.GetRequestStatusRejected And _
            '    Not EmployeeManager.GetEmployeeReportingTo(txtEmployeeID.Text, GeneralManager.GetCurrentUserID, ObjMessage) And _
            '    Not EmployeeManager.GetEmployeeHOD(txtEmployeeID.Text, GeneralManager.GetCurrentUserID, ObjMessage)) Then
            If txtRequestItemStatus.Value = GeneralManager.GetRequestStatusPendingHODApproval Or txtRequestItemStatus.Value = GeneralManager.GetRequestStatusPendingTopManagementApproval _
               Or (txtRequestItemStatus.Value = GeneralManager.GetRequestStatusRejected And
                     Not EmployeeManager.GetEmployeeReportingTo(txtEmployeeID.Text, GeneralManager.GetCurrentUserID, ObjMessage) And
                     Not EmployeeManager.GetEmployeeHOD(txtEmployeeID.Text, GeneralManager.GetCurrentUserID, ObjMessage) And
                     txtRequestBy.Value <> GeneralManager.GetCurrentUserID And txtOnBehalfBy.Value <> GeneralManager.GetCurrentUserID) Then

                frmRequestItem.DataBind()
            Else

                Call CheckLockedRecord()
                Call CheckRestriction_EditMode_SaveRequestButton()
                'Call CheckRestriction_EditMode_SaveNewRequestButton()
                Call CheckRestriction_EditMode_DeleteRequestButton()
                Call CheckRestriction_EditMode_ProviderRejectButton()
                Call CheckRestriction_EditMode_ProviderReviewButton()
                frmRequestItem.DataBind()
            End If
        End If
    End Sub

    Protected Sub btnSaveAsDraft_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim mpeSaveRequestItem As AjaxControlToolkit.ModalPopupExtender = CType(frmRequestItem.FindControl("mpeSaveRequestItem"), AjaxControlToolkit.ModalPopupExtender)
        Dim lblNewItemRequest As Label = CType(frmRequestItem.FindControl("lblNewItemRequest"), Label)
        Dim lblNewItemRevoke As Label = CType(frmRequestItem.FindControl("lblNewItemRevoke"), Label)
        Dim lblNewItemRevokeTitle As Label = CType(frmRequestItem.FindControl("lblNewItemRevokeTitle"), Label)
        Dim lblNewItemRequestTitle As Label = CType(frmRequestItem.FindControl("lblNewItemRequestTitle"), Label)
        Dim pnlNewItemRequest As Panel = CType(frmRequestItem.FindControl("pnlNewItemRequest"), Panel)
        Dim pnlNewItemRevoke As Panel = CType(frmRequestItem.FindControl("pnlNewItemRevoke"), Panel)
        Dim lstSearchRequestCategory As DropDownList = CType(frmRequestItem.FindControl("lstSearchRequestCategory"), DropDownList)

        Dim strResult As String = ""
        Dim strResultBankToken As String = ""
        blnDraft = True
        lblNewItemRequest.Text = ""
        blnSelectedItem = False
        blnQuantityChecking = True
        If (frmRequestItem.CurrentMode = FormViewMode.Edit) Then
            strResult = GetRequestItem(gvwITLeftEdit) & GetRequestItem(gvwITRightEdit)
            If strResult <> "" Then
                lblNewItemRequest.Text = "<u><b>IT Items</b></u><br/><br/>" & strResult
            End If
            strResult = GetRequestItem(gvwHRLeftEdit) & GetRequestItem(gvwHRRightEdit)
            If strResult <> "" Then
                lblNewItemRequest.Text = lblNewItemRequest.Text & "<u><b>Admin Items</b></u><br/><br/>" & strResult
            End If
            strResult = GetRequestItem(gvwCSLeftEdit) & GetRequestItem(gvwCSRightEdit)
            strResultBankToken = GetRequestBankToken()
            If strResult <> "" Or strResultBankToken <> "" Then
                lblNewItemRequest.Text = lblNewItemRequest.Text & "<u><b>BankToken Items</b></u><br/><br/>" & strResult & strResultBankToken
            End If
            lblNewItemRevoke.Text = ""
            strResult = GetRevokeItem(gvwITLeftEdit) & GetRevokeItem(gvwITRightEdit)
            If strResult <> "" Then
                lblNewItemRevoke.Text = "<u><b>IT Items</b></u><br/><br/>" & strResult
            End If
            strResult = GetRevokeItem(gvwHRLeftEdit) & GetRevokeItem(gvwHRRightEdit)
            If strResult <> "" Then
                lblNewItemRevoke.Text = lblNewItemRequest.Text & "<u><b>Admin Items</b></u><br/><br/>" & strResult
            End If
            strResult = GetRevokeItem(gvwCSLeftEdit) & GetRevokeItem(gvwCSRightEdit)
            strResultBankToken = GetRevokeBankToken()
            If strResult <> "" Or strResultBankToken <> "" Then
                lblNewItemRevoke.Text = lblNewItemRequest.Text & "<u><b>BankToken Items</b></u><br/><br/>" & strResult & strResultBankToken
            End If


        Else
            strResult = GetRequestItem(gvwITLeft) & GetRequestItem(gvwITRight)
            If strResult <> "" Then
                lblNewItemRequest.Text = "<u><b>IT Items</b></u><br/><br/>" & strResult
            End If
            strResult = GetRequestItem(gvwHRLeft) & GetRequestItem(gvwHRRight)
            If strResult <> "" Then
                lblNewItemRequest.Text = lblNewItemRequest.Text & "<u><b>Admin Items</b></u><br/><br/>" & strResult
            End If
            strResult = GetRequestItem(gvwCSLeft) & GetRequestItem(gvwCSRight)
            strResultBankToken = GetRequestBankToken()
            If strResult <> "" Or strResultBankToken <> "" Then
                lblNewItemRequest.Text = lblNewItemRequest.Text & "<u><b>BankToken Items</b></u><br/><br/>" & strResult & strResultBankToken
            End If

            lblNewItemRevoke.Text = ""
            strResult = GetRevokeItem(gvwITLeft) & GetRevokeItem(gvwITRight)
            If strResult <> "" Then
                lblNewItemRevoke.Text = "<u><b>IT Items</b></u><br/><br/>" & strResult
            End If
            strResult = GetRevokeItem(gvwHRLeft) & GetRevokeItem(gvwHRRight)
            If strResult <> "" Then
                lblNewItemRevoke.Text = lblNewItemRevoke.Text & "<u><b>Admin Items</b></u><br/><br/>" & strResult
            End If
            strResult = GetRevokeItem(gvwCSLeft) & GetRevokeItem(gvwCSRight)
            strResultBankToken = GetRevokeBankToken()
            If strResult <> "" Or strResultBankToken <> "" Then
                lblNewItemRevoke.Text = lblNewItemRevoke.Text & "<u><b>BankToken Items</b></u><br/><br/>" & strResult & strResultBankToken
            End If

        End If

        If lblNewItemRevoke.Text = "" Then
            lblNewItemRevoke.Visible = False
            lblNewItemRevokeTitle.Visible = False
            lblNewItemRequest.Width = "520"
            lblNewItemRequestTitle.Width = "520"
            pnlNewItemRevoke.Visible = False
        ElseIf lblNewItemRequest.Text = "" Then
            lblNewItemRequest.Visible = False
            lblNewItemRequestTitle.Visible = False
            lblNewItemRevoke.Width = "520"
            lblNewItemRevokeTitle.Width = "520"
            pnlNewItemRequest.Visible = False
        End If
        If lstSearchRequestCategory.SelectedValue = GeneralManager.GetRequestBankToken Then
        Else
            If blnQuantityChecking = False Then
                ShowPopupMessage(Resources.Message.QuantityRequired, "W")
                Exit Sub
            End If
            If blnSelectedItem = False Then
                ShowPopupMessage(Resources.Message.ItemRequired, "W")
                Exit Sub
            End If
        End If

        If (frmRequestItem.CurrentMode = FormViewMode.Edit) Then
            frmRequestItem.UpdateItem(True)
        Else
            frmRequestItem.InsertItem(True)
        End If
    End Sub

    Protected Sub btnDeleteRequestItem_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim mpeDeleteRequestItem As AjaxControlToolkit.ModalPopupExtender = CType(frmRequestItem.FindControl("mpeDeleteRequestItem"), AjaxControlToolkit.ModalPopupExtender)
        Dim mpeDeleteRequestBankToken As AjaxControlToolkit.ModalPopupExtender = CType(frmRequestItem.FindControl("mpeDeleteRequestBankToken"), AjaxControlToolkit.ModalPopupExtender)
        Dim lstSearchRequestCategory As DropDownList = CType(frmRequestItem.FindControl("lstSearchRequestCategory"), DropDownList)

        Dim lblDeleteItemRequest As Label = CType(frmRequestItem.FindControl("lblDeleteItemRequest"), Label)
        Dim lblDeleteItemRevoke As Label = CType(frmRequestItem.FindControl("lblDeleteItemRevoke"), Label)
        Dim lblDeleteItemRequestTitle As Label = CType(frmRequestItem.FindControl("lblDeleteItemRequestTitle"), Label)
        Dim lblDeleteItemRevokeTitle As Label = CType(frmRequestItem.FindControl("lblDeleteItemRevokeTitle"), Label)
        Dim pnlDeleteItemRequest As Panel = CType(frmRequestItem.FindControl("pnlDeleteItemRequest"), Panel)
        Dim pnlDeleteItemRevoke As Panel = CType(frmRequestItem.FindControl("pnlDeleteItemRevoke"), Panel)
        Dim strResult As String = ""
        Dim strResultBankToken As String = ""
        lblDeleteItemRequest.Text = ""
        blnSelectedItem = False
        blnQuantityChecking = True
        If (frmRequestItem.CurrentMode = FormViewMode.Edit) Then
            strResult = GetRequestItem(gvwITLeftEdit) & GetRequestItem(gvwITRightEdit)
            If strResult <> "" Then
                lblDeleteItemRequest.Text = "<u><b>IT Items</b></u><br/><br/>" & strResult
            End If
            strResult = GetRequestItem(gvwHRLeftEdit) & GetRequestItem(gvwHRRightEdit)
            If strResult <> "" Then
                lblDeleteItemRequest.Text = lblDeleteItemRequest.Text & "<u><b>Admin Items</b></u><br/><br/>" & strResult
            End If
            strResult = GetRequestItem(gvwCSLeftEdit) & GetRequestItem(gvwCSRightEdit)
            strResultBankToken = GetRequestBankToken()
            If strResult <> "" Or strResultBankToken <> "" Then
                lblDeleteItemRequest.Text = lblDeleteItemRequest.Text & "<u><b>BankToken Items</b></u><br/><br/>" & strResult & strResultBankToken
            End If
            lblDeleteItemRevoke.Text = ""
            strResult = GetRevokeItem(gvwITLeftEdit) & GetRevokeItem(gvwITRightEdit)
            If strResult <> "" Then
                lblDeleteItemRevoke.Text = "<u><b>IT Items</b></u><br/><br/>" & strResult
            End If
            strResult = GetRevokeItem(gvwHRLeftEdit) & GetRevokeItem(gvwHRRightEdit)
            If strResult <> "" Then
                lblDeleteItemRevoke.Text = lblDeleteItemRevoke.Text & "<u><b>Admin Items</b></u><br/><br/>" & strResult
            End If
            strResult = GetRevokeItem(gvwCSLeftEdit) & GetRevokeItem(gvwCSRightEdit)
            strResultBankToken = GetRevokeBankToken()
            If strResult <> "" Or strResultBankToken <> "" Then
                lblDeleteItemRevoke.Text = lblDeleteItemRevoke.Text & "<u><b>BankToken Items</b></u><br/><br/>" & strResult & strResultBankToken
            End If


        Else
            strResult = GetRequestItem(gvwITLeft) & GetRequestItem(gvwITRight)
            If strResult <> "" Then
                lblDeleteItemRequest.Text = "<u><b>IT Items</b></u><br/><br/>" & strResult
            End If
            strResult = GetRequestItem(gvwHRLeft) & GetRequestItem(gvwHRRight)
            If strResult <> "" Then
                lblDeleteItemRequest.Text = lblDeleteItemRequest.Text & "<u><b>Admin Items</b></u><br/><br/>" & strResult
            End If
            strResult = GetRequestItem(gvwCSLeft) & GetRequestItem(gvwCSRight)
            strResultBankToken = GetRequestBankToken()
            If strResult <> "" Or strResultBankToken <> "" Then
                lblDeleteItemRequest.Text = lblDeleteItemRequest.Text & "<u><b>BankToken Items</b></u><br/><br/>" & strResult & strResultBankToken
            End If

            lblDeleteItemRevoke.Text = ""
            strResult = GetRevokeItem(gvwITLeft) & GetRevokeItem(gvwITRight)
            If strResult <> "" Then
                lblDeleteItemRevoke.Text = "<u><b>IT Items</b></u><br/><br/>" & strResult
            End If
            strResult = GetRevokeItem(gvwHRLeft) & GetRevokeItem(gvwHRRight)
            If strResult <> "" Then
                lblDeleteItemRevoke.Text = lblDeleteItemRevoke.Text & "<u><b>Admin Items</b></u><br/><br/>" & strResult
            End If
            strResult = GetRevokeItem(gvwCSLeft) & GetRevokeItem(gvwCSRight)
            strResultBankToken = GetRevokeBankToken()
            If strResult <> "" Or strResultBankToken <> "" Then
                lblDeleteItemRevoke.Text = lblDeleteItemRevoke.Text & "<u><b>BankToken Items</b></u><br/><br/>" & strResult & strResultBankToken
            End If

        End If

        If lblDeleteItemRevoke.Text = "" Then
            lblDeleteItemRevoke.Visible = False
            lblDeleteItemRevokeTitle.Visible = False
            lblDeleteItemRequest.Width = "520"
            lblDeleteItemRequestTitle.Width = "520"
            pnlDeleteItemRevoke.Visible = False
        ElseIf lblDeleteItemRequest.Text = "" Then
            lblDeleteItemRequest.Visible = False
            lblDeleteItemRequestTitle.Visible = False
            lblDeleteItemRevoke.Width = "520"
            lblDeleteItemRevokeTitle.Width = "520"
            pnlDeleteItemRequest.Visible = False
        End If



        If lstSearchRequestCategory.SelectedValue = GeneralManager.GetRequestBankToken Then
            mpeDeleteRequestBankToken.Show()
        Else
            'If blnQuantityChecking = False Then
            '  ShowPopupMessage(Resources.Message.QuantityRequired, "W")
            '  Exit Sub
            'End If
            'If blnSelectedItem = False Then
            '  ShowPopupMessage(Resources.Message.ItemRequired, "W")
            '  Exit Sub
            'End If

            mpeDeleteRequestItem.Show()
        End If
    End Sub

    Protected Sub btnDeleteRequestItemOK_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        frmRequestItem.DeleteItem()
    End Sub

    Protected Sub btnSaveRequestItem_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim txtEmployeeID As TextBox = CType(frmRequestItem.FindControl("txtEmployeeID"), TextBox)
        Dim mpeSaveRequestItem As AjaxControlToolkit.ModalPopupExtender = CType(frmRequestItem.FindControl("mpeSaveRequestItem"), AjaxControlToolkit.ModalPopupExtender)
        Dim mpeBankTokenSaveRequestItem As AjaxControlToolkit.ModalPopupExtender = CType(frmRequestItem.FindControl("mpeBankTokenSaveRequestItem"), AjaxControlToolkit.ModalPopupExtender)
        Dim lblNewItemRequest As Label = CType(frmRequestItem.FindControl("lblNewItemRequest"), Label)
        Dim lblNewItemRevoke As Label = CType(frmRequestItem.FindControl("lblNewItemRevoke"), Label)
        Dim lblNewItemRevokeTitle As Label = CType(frmRequestItem.FindControl("lblNewItemRevokeTitle"), Label)
        Dim lblNewItemRequestTitle As Label = CType(frmRequestItem.FindControl("lblNewItemRequestTitle"), Label)
        Dim pnlNewItemRequest As Panel = CType(frmRequestItem.FindControl("pnlNewItemRequest"), Panel)
        Dim pnlNewItemRevoke As Panel = CType(frmRequestItem.FindControl("pnlNewItemRevoke"), Panel)
        Dim lstSearchRequestCategory As DropDownList = CType(frmRequestItem.FindControl("lstSearchRequestCategory"), DropDownList)
        Dim objMessage As MessageObject = New MessageObject()
        Dim strResult As String = ""
        Dim strResultBankToken As String = ""
        lblNewItemRequest.Text = ""
        blnSelectedItem = False
        blnQuantityChecking = True
        If (frmRequestItem.CurrentMode = FormViewMode.Edit) Then
            strResult = GetRequestItem(gvwITLeftEdit) & GetRequestItem(gvwITRightEdit)
            If strResult <> "" Then
                lblNewItemRequest.Text = "<u><b>" & Resources.Caption.ITItem & "</b></u><br/><br/>" & strResult
            End If
            strResult = GetRequestItem(gvwHRLeftEdit) & GetRequestItem(gvwHRRightEdit)
            If strResult <> "" Then
                lblNewItemRequest.Text = lblNewItemRequest.Text & "<u><b>" & Resources.Caption.AdminItem & "</b></u><br/><br/>" & strResult
            End If
            strResult = GetRequestItem(gvwCSLeftEdit) & GetRequestItem(gvwCSRightEdit)
            strResultBankToken = GetRequestBankToken()
            If strResult <> "" Or strResultBankToken <> "" Then
                lblNewItemRequest.Text = lblNewItemRequest.Text & "<u><b>" & Resources.Caption.CorporateSecretaryItem & "</b></u><br/><br/>" & strResult & strResultBankToken
            End If
            lblNewItemRevoke.Text = ""
            strResult = GetRevokeItem(gvwITLeftEdit) & GetRevokeItem(gvwITRightEdit)
            If strResult <> "" Then
                lblNewItemRevoke.Text = "<u><b>" & Resources.Caption.ITItem & "</b></u><br/><br/>" & strResult
            End If
            strResult = GetRevokeItem(gvwHRLeftEdit) & GetRevokeItem(gvwHRRightEdit)
            If strResult <> "" Then
                lblNewItemRevoke.Text = lblNewItemRequest.Text & "<u><b>" & Resources.Caption.AdminItem & "</b></u><br/><br/>" & strResult
            End If
            strResult = GetRevokeItem(gvwCSLeftEdit) & GetRevokeItem(gvwCSRightEdit)
            strResultBankToken = GetRevokeBankToken()
            If strResult <> "" Or strResultBankToken <> "" Then
                lblNewItemRevoke.Text = lblNewItemRequest.Text & "<u><b>" & Resources.Caption.CorporateSecretaryItem & "</b></u><br/><br/>" & strResult & strResultBankToken
            End If


        Else
            strResult = GetRequestItem(gvwITLeft) & GetRequestItem(gvwITRight)
            If strResult <> "" Then
                lblNewItemRequest.Text = "<u><b>" & Resources.Caption.ITItem & "</b></u><br/><br/>" & strResult
            End If
            strResult = GetRequestItem(gvwHRLeft) & GetRequestItem(gvwHRRight)
            If strResult <> "" Then
                lblNewItemRequest.Text = lblNewItemRequest.Text & "<u><b>" & Resources.Caption.AdminItem & "</b></u><br/><br/>" & strResult
            End If
            strResult = GetRequestItem(gvwCSLeft) & GetRequestItem(gvwCSRight)
            strResultBankToken = GetRequestBankToken()
            If strResult <> "" Or strResultBankToken <> "" Then
                lblNewItemRequest.Text = lblNewItemRequest.Text & "<u><b>" & Resources.Caption.CorporateSecretaryItem & "</b></u><br/><br/>" & strResult & strResultBankToken
            End If

            lblNewItemRevoke.Text = ""
            strResult = GetRevokeItem(gvwITLeft) & GetRevokeItem(gvwITRight)
            If strResult <> "" Then
                lblNewItemRevoke.Text = "<u><b>" & Resources.Caption.ITItem & "</b></u><br/><br/>" & strResult
            End If
            strResult = GetRevokeItem(gvwHRLeft) & GetRevokeItem(gvwHRRight)
            If strResult <> "" Then
                lblNewItemRevoke.Text = lblNewItemRevoke.Text & "<u><b>" & Resources.Caption.AdminItem & "</b></u><br/><br/>" & strResult
            End If
            strResult = GetRevokeItem(gvwCSLeft) & GetRevokeItem(gvwCSRight)
            strResultBankToken = GetRevokeBankToken()
            If strResult <> "" Or strResultBankToken <> "" Then
                lblNewItemRevoke.Text = lblNewItemRevoke.Text & "<u><b>" & Resources.Caption.CorporateSecretaryItem & "</b></u><br/><br/>" & strResult & strResultBankToken
            End If

        End If

        If lblNewItemRevoke.Text = "" Then
            lblNewItemRevoke.Visible = False
            lblNewItemRevokeTitle.Visible = False
            lblNewItemRequest.Width = "520"
            lblNewItemRequestTitle.Width = "520"
            pnlNewItemRevoke.Visible = False
        ElseIf lblNewItemRequest.Text = "" Then
            lblNewItemRequest.Visible = False
            lblNewItemRequestTitle.Visible = False
            lblNewItemRevoke.Width = "520"
            lblNewItemRevokeTitle.Width = "520"
            pnlNewItemRequest.Visible = False
        End If

        If lstSearchRequestCategory.SelectedValue = GeneralManager.GetRequestBankToken Then
            Dim objEmployee As Employee = EmployeeManager.GetEmployee(txtEmployeeID.Text, objMessage)
            If Not (objEmployee.Joined_Date Is Nothing) Then
                If DateDiff(DateInterval.Day, Date.Now, CDate(objEmployee.Joined_Date)) > 0 Then
                    ShowPopupMessage(Resources.Message.BankTokenRequestOnlyAfterJoinedDate, "W")
                    Exit Sub
                End If
            Else
                ShowPopupMessage(Resources.Message.BankTokenRequestOnlyAfterJoinedDate, "W")
                Exit Sub
            End If

        End If

        If lstSearchRequestCategory.SelectedValue = GeneralManager.GetRequestBankToken Then
            Dim lstRequestItem As List(Of RequestItem) = ViewState("BankTokenGroupSelection")
            If lstRequestItem Is Nothing Then lstRequestItem = New List(Of RequestItem)
            If lstRequestItem.Count = 0 Then
                ShowPopupMessage(Resources.Message.ItemRequired, "W")
                Exit Sub
            End If

            If Not (validateBankTokenRequestType()) Then
                ShowPopupMessage("Requester are not allowed to perform payroll and non-payroll bank token within a same request", "W")
                Exit Sub
            End If

            mpeBankTokenSaveRequestItem.Show()
        Else
            If blnQuantityChecking = False Then
                ShowPopupMessage(Resources.Message.QuantityRequired, "W")
                Exit Sub
            End If
            If blnSelectedItem = False Then
                ShowPopupMessage(Resources.Message.ItemRequired, "W")
                Exit Sub
            End If
            mpeSaveRequestItem.Show()
        End If
        'If lblNewItemRequest.Text = "" Then
        '  lblNewItemRequestTitle.Visible = False
        'Else
        '  lblNewItemRequestTitle.Visible = True
        'End If
        'If lblNewItemRevoke.Text = "" Then
        '  lblNewItemRevokeTitle.Visible = False
        'Else
        '  lblNewItemRevokeTitle.Visible = True
        'End If


    End Sub

    Protected Sub btnSaveRequestItemOK_Click()

        If (frmRequestItem.CurrentMode = FormViewMode.Edit) Then
            frmRequestItem.UpdateItem(True)
        Else
            frmRequestItem.InsertItem(True)
        End If

    End Sub

    Protected Sub btnShowSystemRequestNo_Click()
        BackToBrowsePage()

    End Sub


    Protected Sub btnShowSystemRequestOK_Click()
        Dim txtEmployeeID As TextBox = CType(frmRequestItem.FindControl("txtEmployeeID"), TextBox)
        Dim objMessage As MessageObject = New MessageObject
        Dim lstEmail As List(Of Employee) = EmployeeManager.GetEmployeeEmails(txtEmployeeID.Text, objMessage, "")
        'Dim objEmployee As Employee = EmployeeManager.GetEmployee(txtEmployeeID.Text, objMessage)
        If lstEmail.Count = 0 Then
            ShowPopupMessage(Resources.Message.EmployeeInformationRequired, "I")
        Else
            If objEmployee.TransferHistory IsNot Nothing Then
                If objEmployee.TransferHistory.HOD_ID = GeneralManager.GetCurrentUserID Or objEmployee.TransferHistory.ReportingTo_ID = GeneralManager.GetCurrentUserID Then
                    'Response.Redirect("SystemUserBrowse.aspx?type=N&eid=" & txtEmployeeID.Text & "&d=" & objEmployee.TransferHistory.OrgStruct_Code & objEmployee.TransferHistory.Department_Code)
                    Response.Redirect("RequestSystemEntry.aspx")
                Else
                    ' Response.Redirect("SystemUserBrowse.aspx?type=N&eid=" & txtEmployeeID.Text & "&d=" & objEmployee.OrgStruct_Code & objEmployee.Department_Code)
                    Response.Redirect("RequestSystemEntry.aspx")
                End If
            Else
                'Response.Redirect("SystemUserBrowse.aspx?type=N&eid=" & txtEmployeeID.Text & "&d=" & objEmployee.OrgStruct_Code & objEmployee.Department_Code)
                Response.Redirect("RequestSystemEntry.aspx")
            End If

        End If
    End Sub

    Protected Sub btnAuditRequestItem_Click()

        Dim txtRequestSysNo As HiddenField = CType(frmRequestItem.FindControl("txtRequestSysNo"), HiddenField)
        Dim txtEmployeeID As TextBox = CType(frmRequestItem.FindControl("txtEmployeeID"), TextBox)
        Response.Redirect("RequestItemAudit.aspx?id=" & txtRequestSysNo.Value)

    End Sub

    Protected Sub btnAddRow_Click(ByVal sender As Object, ByVal e As System.EventArgs)

        Dim pnlNewRow As Panel = CType(sender.Parent.FindControl("pnlNewRow"), Panel)
        'Dim dtsItemCustomDropDown As DataSet = ItemManager.GetItemCustomDropDownList(GeneralManager.GetItemCustomCompany, "", "", "", "")
        Dim lstRequestSelectCompany As DropDownList = CType(sender.Parent.FindControl("lstRequestSelectCompany"), DropDownList)
        'lstRequestSelectCompany.DataSource = dtsItemCustomDropDown
        'lstRequestSelectCompany.DataTextField = "Custom_Value"
        'lstRequestSelectCompany.DataValueField = "Custom_Value"
        'lstRequestSelectCompany.DataBind()
        Dim lstRequestSelectBank As DropDownList = CType(sender.parent.FindControl("lstRequestSelectBank"), DropDownList)
        Dim lstSelectRemarks As DropDownList = CType(sender.parent.FindControl("lstSelectRemarks"), DropDownList)



        dtsCustomDropDownList.SelectParameters("rStrCustomCodeSelection").DefaultValue = GeneralManager.GetItemCustomCompany
        dtsCustomDropDownList.SelectParameters("rStrCustomCodeFilter1").DefaultValue = ""
        dtsCustomDropDownList.SelectParameters("rStrCustomValueFilter1").DefaultValue = ""
        dtsCustomDropDownList.SelectParameters("rStrCustomCodeFilter2").DefaultValue = ""
        dtsCustomDropDownList.SelectParameters("rStrCustomValueFilter2").DefaultValue = ""

        lstRequestSelectCompany.DataSource = dtsCustomDropDownList
        lstRequestSelectCompany.DataTextField = "Custom_Value"
        lstRequestSelectCompany.DataValueField = "Custom_Value"
        lstRequestSelectCompany.DataBind()

        lstRequestSelectBank.DataSource = Nothing
        lstRequestSelectBank.DataBind()
        lstRequestSelectBank.SelectedIndex = -1
        lstSelectRemarks.DataSource = Nothing
        lstSelectRemarks.DataBind()
        lstSelectRemarks.SelectedIndex = -1
        pnlNewRow.Visible = True

    End Sub

    Protected Sub btnAddNewRow_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim pnlNewRow As Panel = CType(sender.Parent.FindControl("pnlNewRow"), Panel)
        Dim gvwItemDetails As GridView = CType(sender.parent.parent.parent.FindControl("gvwItemDetails"), GridView)
        Dim gvwCustom As GridView = CType(sender.parent.parent.parent.FindControl("gvwCustom"), GridView)


        Dim lstRequestSelectBank As DropDownList = CType(sender.parent.FindControl("lstRequestSelectBank"), DropDownList)
        Dim lstRequestSelectCompany As DropDownList = CType(sender.parent.FindControl("lstRequestSelectCompany"), DropDownList)
        Dim lstSelectRemarks As DropDownList = CType(sender.parent.FindControl("lstSelectRemarks"), DropDownList)

        Dim objRequestItemCustom As RequestItem = New RequestItem
        Dim objSelectedItem As Item = New Item
        Dim objMessage As MessageObject = New MessageObject

        Dim lstRequestItemCustom As List(Of RequestItem) = New List(Of RequestItem)
        objSelectedItem = ItemManager.GetItemCustomDropDownCode(GeneralManager.GetItemCustomCompany, lstRequestSelectCompany.SelectedValue, GeneralManager.GetItemCustomBank, lstRequestSelectBank.SelectedValue, GeneralManager.GetItemCustomRights, lstSelectRemarks.SelectedValue, objMessage)

        For i As Integer = 0 To gvwCustom.Rows.Count - 1
            Dim txtCustomCode As HiddenField = CType(gvwCustom.Rows(i).Cells(0).FindControl("txtCustomCode"), HiddenField)
            Dim lblCustomDesc As Label = CType(gvwCustom.Rows(i).Cells(0).FindControl("lblCustomDesc"), Label)
            objRequestItemCustom = New RequestItem
            objRequestItemCustom.Item_Code = txtCustomCode.Value
            objRequestItemCustom.Item_Desc = lblCustomDesc.Text
            objRequestItemCustom.Selected = True
            lstRequestItemCustom.Add(objRequestItemCustom)
            If objRequestItemCustom.Item_Code = objSelectedItem.Code Then
                Dim mpeErrorDuplicateItem As AjaxControlToolkit.ModalPopupExtender = CType(frmRequestItem.FindControl("mpeErrorDuplicateItem"), AjaxControlToolkit.ModalPopupExtender)
                mpeErrorDuplicateItem.Show()
                Exit Sub
            End If
        Next
        pnlNewRow.Visible = False
        objRequestItemCustom = New RequestItem
        objRequestItemCustom.Item_Code = objSelectedItem.Code
        objRequestItemCustom.Item_Desc = lstRequestSelectCompany.SelectedItem.Text & " " & lstRequestSelectBank.SelectedItem.Text & " " & lstSelectRemarks.SelectedItem.Text
        lstRequestItemCustom.Add(objRequestItemCustom)
        gvwCustom.DataSource = lstRequestItemCustom
        gvwCustom.DataBind()

        For Each rowDetail In gvwCustom.Rows
            Dim lblCustomDesc As Label = CType(rowDetail.Cells(1).FindControl("lblCustomDesc"), Label)
            Dim txtCustomCode As HiddenField = CType(rowDetail.Cells(0).FindControl("txtCustomCode"), HiddenField)

            Dim lstHistory As List(Of RequestItem) = New List(Of RequestItem)
            lstHistory = RequestItemManager.GetRequestItemDetailHistorys(Request.QueryString("eid"), txtCustomCode.Value, objMessage, "")
            If lstHistory.Count > 0 Then
                lblCustomDesc.CssClass = "cssLabelError"
                lblCustomDesc.ToolTip = lblCustomDesc.ToolTip & "The following has been issued to staff:  " & vbCrLf

                For i = 0 To lstHistory.Count - 1
                    lblCustomDesc.ToolTip = lblCustomDesc.ToolTip & vbCrLf & lstHistory(i).Quantity & " x " & lstHistory(i).Item_Desc & " on " & lstHistory(i).Effective_Date
                Next
            End If
        Next
    End Sub

    Protected Sub btnCancelNewRow_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim pnlNewRow As Panel = CType(sender.Parent.FindControl("pnlNewRow"), Panel)
        pnlNewRow.Visible = False
    End Sub

    Protected Sub btnDeleteRow_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim txtCustomCodeDelete As HiddenField = CType(CType(sender, ImageButton).Parent.Parent.FindControl("txtCustomCode"), HiddenField)
        Dim gvwCustom As GridView = CType(CType(sender, ImageButton).Parent.Parent.Parent.Parent, GridView)
        Dim intDeleteIndex As Integer = 0
        For i As Integer = 0 To gvwCustom.Rows.Count - 1
            Dim txtCustomCode As HiddenField = CType(gvwCustom.Rows(i).Cells(0).FindControl("txtCustomCode"), HiddenField)
            If txtCustomCode.Value = txtCustomCodeDelete.Value Then
                intDeleteIndex = i
                Exit For
            End If
        Next
        Dim lstRequestItemCustom As List(Of RequestItem) = New List(Of RequestItem)
        Dim objRequestItemCustom As RequestItem = New RequestItem
        For i As Integer = 0 To gvwCustom.Rows.Count - 1
            Dim txtCustomCode As HiddenField = CType(gvwCustom.Rows(i).Cells(0).FindControl("txtCustomCode"), HiddenField)
            Dim lblCustomDesc As Label = CType(gvwCustom.Rows(i).Cells(0).FindControl("lblCustomDesc"), Label)
            objRequestItemCustom = New RequestItem
            objRequestItemCustom.Item_Code = txtCustomCode.Value
            objRequestItemCustom.Item_Desc = lblCustomDesc.Text
            objRequestItemCustom.Selected = True
            lstRequestItemCustom.Add(objRequestItemCustom)
        Next
        lstRequestItemCustom.RemoveAt(intDeleteIndex)

        gvwCustom.DataSource = lstRequestItemCustom
        gvwCustom.DataBind()
    End Sub

    Protected Sub btnHRAddRow_Click(ByVal sender As Object, ByVal e As System.EventArgs)


        Dim lblCategoryDesc As Label = CType(sender.parent.FindControl("lblCategoryDesc"), Label)

        If (lblCategoryDesc.Text.ToLower = "subscription") Then
            Dim gvwSubscriptionEdit As GridView = CType(sender.parent.FindControl("gvwSubscriptionEdit"), GridView)

            bind_gvwSubscriptionEdit(gvwSubscriptionEdit, "Add")
        Else
            Dim pnlCabKeyRow As Panel = CType(sender.Parent.FindControl("pnlCabKeyRow"), Panel)
            Dim lstRequestSelectLocation As DropDownList = CType(sender.Parent.FindControl("lstRequestSelectLocation"), DropDownList)
            Dim lstRequestSelectType As DropDownList = CType(sender.parent.FindControl("lstRequestSelectType"), DropDownList)
            Dim lstRequestSelectName As DropDownList = CType(sender.parent.FindControl("lstRequestSelectName"), DropDownList)

            dtsCustomDropDownList.SelectParameters("rStrCustomCodeSelection").DefaultValue = ItemManager.GetItem_CustomDropDown_Custom_Code_NAME
            dtsCustomDropDownList.SelectParameters("rStrCustomCodeFilter1").DefaultValue = ""
            dtsCustomDropDownList.SelectParameters("rStrCustomValueFilter1").DefaultValue = ""
            dtsCustomDropDownList.SelectParameters("rStrCustomCodeFilter2").DefaultValue = ""
            dtsCustomDropDownList.SelectParameters("rStrCustomValueFilter2").DefaultValue = ""

            lstRequestSelectName.DataSource = dtsCustomDropDownList
            lstRequestSelectName.DataTextField = "Description"
            lstRequestSelectName.DataValueField = "Custom_Value"
            lstRequestSelectName.DataBind()

            lstRequestSelectType.DataSource = Nothing
            lstRequestSelectType.DataBind()
            lstRequestSelectType.SelectedIndex = -1
            lstRequestSelectLocation.DataSource = Nothing
            lstRequestSelectLocation.DataBind()
            lstRequestSelectLocation.SelectedIndex = -1
            pnlCabKeyRow.Visible = True
        End If


    End Sub

    Protected Sub btnHRAddNewRow_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim pnlCabKeyRow As Panel = CType(sender.Parent.FindControl("pnlCabKeyRow"), Panel)
        Dim gvwItemDetails As GridView = CType(sender.parent.parent.parent.FindControl("gvwItemDetails"), GridView)
        Dim gvwCustom As GridView = CType(sender.parent.parent.parent.FindControl("gvwCustom"), GridView)


        Dim lstRequestSelectLocation As DropDownList = CType(sender.Parent.FindControl("lstRequestSelectLocation"), DropDownList)
        Dim lstRequestSelectType As DropDownList = CType(sender.parent.FindControl("lstRequestSelectType"), DropDownList)
        Dim lstRequestSelectName As DropDownList = CType(sender.parent.FindControl("lstRequestSelectName"), DropDownList)

        Dim objRequestItemCustom As RequestItem = New RequestItem
        Dim objSelectedItem As Item = New Item
        Dim objMessage As MessageObject = New MessageObject

        Dim lstRequestItemCustom As List(Of RequestItem) = New List(Of RequestItem)
        objSelectedItem = ItemManager.GetItemCustomDropDownCode(ItemManager.GetItem_CustomDropDown_Custom_Code_NAME, lstRequestSelectName.SelectedValue, ItemManager.GetItem_CustomDropDown_Custom_Code_TYPE, lstRequestSelectType.SelectedValue, ItemManager.GetItem_CustomDropDown_Custom_Code_LOCATION, lstRequestSelectLocation.SelectedValue, objMessage)

        For i As Integer = 0 To gvwCustom.Rows.Count - 1
            Dim txtCustomCode As HiddenField = CType(gvwCustom.Rows(i).Cells(0).FindControl("txtCustomCode"), HiddenField)
            Dim lblCustomDesc As Label = CType(gvwCustom.Rows(i).Cells(0).FindControl("lblCustomDesc"), Label)
            objRequestItemCustom = New RequestItem
            objRequestItemCustom.Item_Code = txtCustomCode.Value
            objRequestItemCustom.Item_Desc = lblCustomDesc.Text
            objRequestItemCustom.Selected = True
            lstRequestItemCustom.Add(objRequestItemCustom)
            If objRequestItemCustom.Item_Code = objSelectedItem.Code Then
                Dim mpeErrorDuplicateItem As AjaxControlToolkit.ModalPopupExtender = CType(frmRequestItem.FindControl("mpeErrorDuplicateItem"), AjaxControlToolkit.ModalPopupExtender)
                mpeErrorDuplicateItem.Show()
                Exit Sub
            End If
        Next
        pnlCabKeyRow.Visible = False
        objRequestItemCustom = New RequestItem
        objRequestItemCustom.Item_Code = objSelectedItem.Code
        objRequestItemCustom.Item_Desc = lstRequestSelectType.SelectedItem.Text & " " & lstRequestSelectName.SelectedItem.Text & " - " & lstRequestSelectLocation.SelectedItem.Text
        lstRequestItemCustom.Add(objRequestItemCustom)
        gvwCustom.DataSource = lstRequestItemCustom
        gvwCustom.DataBind()

        For Each rowDetail In gvwCustom.Rows
            Dim lblCustomDesc As Label = CType(rowDetail.Cells(1).FindControl("lblCustomDesc"), Label)
            Dim txtCustomCode As HiddenField = CType(rowDetail.Cells(0).FindControl("txtCustomCode"), HiddenField)

            Dim lstHistory As List(Of RequestItem) = New List(Of RequestItem)
            lstHistory = RequestItemManager.GetRequestItemDetailHistorys(Request.QueryString("eid"), txtCustomCode.Value, objMessage, "")
            If lstHistory.Count > 0 Then
                lblCustomDesc.CssClass = "cssLabelError"
                lblCustomDesc.ToolTip = lblCustomDesc.ToolTip & "The following has been issued to staff:  " & vbCrLf

                For i = 0 To lstHistory.Count - 1
                    lblCustomDesc.ToolTip = lblCustomDesc.ToolTip & vbCrLf & lstHistory(i).Quantity & " x " & lstHistory(i).Item_Desc & " on " & lstHistory(i).Effective_Date
                Next
            End If
        Next
    End Sub

    Protected Sub btnHRCancelNewRow_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim pnlCabKeyRow As Panel = CType(sender.Parent.FindControl("pnlCabKeyRow"), Panel)
        pnlCabKeyRow.Visible = False
    End Sub


    Protected Sub btnPrintOnBoardingForm_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim txtRequestSysNo As HiddenField = CType(frmRequestItem.FindControl("txtRequestSysNo"), HiddenField)
        'Dim txtItemProvider As HiddenField = CType(frmRequestItem.FindControl("txtItemProvider"), HiddenField)
        'Dim strPop As String = "<script language='javascript'>" & vbCrLf & "window.open('CrystalReportView.aspx?id=REQUESTITEM_FORM" & "&para1=" & txtRequestSysNo.Value & "&para2=" & txtItemProvider.Value & "','Report','width=790, height=485, scrollbars=yes, menubar=no, toolbar=no, statusbar=no, resizable=yes');" & vbCrLf & "</script>" & vbCrLf
        'ClientScript.RegisterStartupScript(Me.GetType, "Report", strPop)

        Dim strRequestID As String = txtRequestSysNo.Value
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


    Protected Sub btnSummarySystemRequest_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim lstSystemAccess As List(Of SystemAccess) = New List(Of SystemAccess)
        Dim objMessage As MessageObject = New MessageObject
        lstSystemAccess = SystemAccessManager.GetRequestItemApps(Request.QueryString("id"), objMessage)
        If lstSystemAccess.Count > 0 Then
            If Request.QueryString("type") IsNot Nothing Then
                Response.Redirect("RequestItemAppsBrowse.aspx?id=" & Request.QueryString("id") & "&eid=" & Request.QueryString("eid") & "&type=" & Request.QueryString("type"))
            Else
                Response.Redirect("RequestItemAppsBrowse.aspx?id=" & Request.QueryString("id") & "&eid=" & Request.QueryString("eid"))
            End If
        Else
            ShowPopupMessage(Resources.Message.NoSystemRequestRequired, "W")
        End If
    End Sub

    Protected Sub btnViewHistory_Click()
        Dim txtRequestSysNo As HiddenField = CType(frmRequestItem.FindControl("txtRequestSysNo"), HiddenField)

        Dim btnViewApprovalHistory As Button = CType(frmRequestItem.FindControl("btnViewApprovalHistory"), Button)
        Dim strScript As String = "<script language='javascript'>" & vbCrLf
        strScript = strScript & "window.open("
        strScript = strScript & "'popup_pages/ApprovalHistoryList.aspx?"
        strScript = strScript & "id=" & txtRequestSysNo.Value & "',"
        strScript = strScript & "'Details',"
        strScript = strScript & "'width=800px,"
        strScript = strScript & "height=600px,"
        strScript = strScript & "scrollbars=yes, menubar=no, toolbar=no, statusbar=no, resizable=yes, location=no,"
        strScript = strScript & "left=100px,"
        strScript = strScript & "top=100px');"

        strScript = strScript & vbCrLf & "</script>" & vbCrLf
        ClientScript.RegisterStartupScript(Me.GetType, "Report", strScript)

    End Sub



    ''' Item Provider Review Button
    '''  
    Protected Sub btnITProviderReviewWComment_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        If txtITProviderComment.Text = "" Then
            ShowPopupMessage(Resources.Message.CommentRequired, "W")
        Else
            ITProviderReview()
        End If
    End Sub

    Protected Sub btnHRProviderReviewWComment_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        If txtHRProviderComment.Text = "" Then
            ShowPopupMessage(Resources.Message.CommentRequired, "W")
        Else
            HRProviderReview()
        End If
    End Sub

    Protected Sub btnCSProviderReviewWComment_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        If txtCSProviderComment.Text = "" Then
            ShowPopupMessage(Resources.Message.CommentRequired, "W")
        Else
            CSProviderReview()
        End If
    End Sub

    Protected Sub btnITProviderReject_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        If txtITProviderComment.Text = "" Then
            ShowPopupMessage(Resources.Message.CommentRequired, "W")
        Else
            ITProviderReject()
        End If
    End Sub

    Protected Sub btnHRProviderReject_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        If txtHRProviderComment.Text = "" Then
            ShowPopupMessage(Resources.Message.CommentRequired, "W")
        Else
            HRProviderReject()
        End If
    End Sub

    Protected Sub btnCSProviderReject_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        If txtCSProviderComment.Text = "" Then
            ShowPopupMessage(Resources.Message.CommentRequired, "W")
        Else
            CSProviderReject()
        End If
    End Sub

    Protected Sub btnITProviderReview_Click()
        txtITProviderComment.Text = ""
        ITProviderReview()
    End Sub

    Protected Sub btnHRProviderReview_Click()
        txtHRProviderComment.Text = ""
        HRProviderReview()
    End Sub

    Protected Sub btnCSProviderReview_Click()
        txtCSProviderComment.Text = ""
        CSProviderReview()
    End Sub
    '  
    ' end Item provider review button



    'Bank Token related
    Protected Sub btnSelectBankToken_Click()
        Dim lstBankTokenGroupID As DropDownList = CType(frmRequestItem.FindControl("lstBankTokenGroupID"), DropDownList)
        Dim lstBankTokenSearchBank As DropDownList = CType(frmRequestItem.FindControl("lstBankTokenSearchBank"), DropDownList)
        Dim lstBankTokenSearchCompany As DropDownList = CType(frmRequestItem.FindControl("lstBankTokenSearchCompany"), DropDownList)
        Dim txtBankTokenSearchCompanyValue As HiddenField = CType(frmRequestItem.FindControl("txtBankTokenSearchCompanyValue"), HiddenField)
        Dim txtBankTokenSearchBankValue As HiddenField = CType(frmRequestItem.FindControl("txtBankTokenSearchBankValue"), HiddenField)
        Dim pnlBankTokenSearchBankFilter As Panel = CType(frmRequestItem.FindControl("pnlBankTokenSearchBankFilter"), Panel)
        If frmRequestItem.CurrentMode <> FormViewMode.Insert Then
            lstBankTokenGroupID = CType(frmRequestItem.FindControl("lstBankTokenGroupIDEdit"), DropDownList)
            lstBankTokenSearchBank = CType(frmRequestItem.FindControl("lstBankTokenSearchBankEdit"), DropDownList)
            lstBankTokenSearchCompany = CType(frmRequestItem.FindControl("lstBankTokenSearchCompanyEdit"), DropDownList)
            txtBankTokenSearchCompanyValue = CType(frmRequestItem.FindControl("txtBankTokenSearchCompanyValueEdit"), HiddenField)
            txtBankTokenSearchBankValue = CType(frmRequestItem.FindControl("txtBankTokenSearchBankValueEdit"), HiddenField)
            pnlBankTokenSearchBankFilter = CType(frmRequestItem.FindControl("pnlBankTokenSearchBankFilterEdit"), Panel)

        End If
        lstBankTokenSearchBank.SelectedIndex = 0
        lstBankTokenSearchCompany.SelectedIndex = 0
        lstBankTokenGroupID.SelectedIndex = 0
        lstBankTokenGroupID_SelectedIndexChanged(lstBankTokenGroupID, Nothing)
        lstBankTokenSearchBank_SelectedIndexChanged(lstBankTokenSearchBank, Nothing)
        txtBankTokenSearchBankValue.Value = ""
        txtBankTokenSearchCompanyValue.Value = ""
        pnlBankTokenSearchBankFilter.Visible = False

        Dim lstRequestItem As List(Of RequestItem) = ViewState("BankTokenGroupSelection")
        If lstRequestItem Is Nothing Then lstRequestItem = New List(Of RequestItem)
        ViewState("BankTokenGroupSelectionTemp") = lstRequestItem

        ReloadBankTokenSearchGridview()
        'Dim mpeBankTokenGroupSelection As AjaxControlToolkit.ModalPopupExtender = CType(frmRequestItem.FindControl("mpeBankTokenGroupSelection"), AjaxControlToolkit.ModalPopupExtender)
        'mpeBankTokenGroupSelection.Show()
    End Sub

    Protected Sub btnRemoveExistingBankToken_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim lstRequestItem As List(Of RequestItem) = ViewState("BankTokenGroupSelection")
        If lstRequestItem Is Nothing Then lstRequestItem = New List(Of RequestItem)
        Dim btnRemoveExistingBankToken As Button = CType(sender, Button)

        Dim txtExistingBankTokenGroupDetailSysNo As HiddenField = CType(sender.Parent.FindControl("txtExistingBankTokenGroupDetailSysNo"), HiddenField)
        Dim txtExistingBankTokenBankCode As HiddenField = CType(sender.Parent.FindControl("txtExistingBankTokenBankCode"), HiddenField)
        Dim txtExistingBankTokenLocationCode As HiddenField = CType(sender.Parent.FindControl("txtExistingBankTokenLocationCode"), HiddenField)
        Dim txtExistingBankTokenCompanyCode As HiddenField = CType(sender.Parent.FindControl("txtExistingBankTokenCompanyCode"), HiddenField)
        Dim txtExistingBankTokenAccessRightCode As HiddenField = CType(sender.Parent.FindControl("txtExistingBankTokenAccessRightCode"), HiddenField)
        Dim txtExistingBankTokenCompanyGroupCode As HiddenField = CType(sender.Parent.FindControl("txtExistingBankTokenCompanyGroupCode"), HiddenField)
        Dim txtBankToken_Request_Type As HiddenField = CType(sender.Parent.FindControl("txtBankToken_Request_Type"), HiddenField)

        Dim lblExistingBankTokenBank As Label = CType(sender.Parent.FindControl("lblExistingBankTokenBank"), Label)
        Dim lblExistingBankTokenLocation As Label = CType(sender.Parent.FindControl("lblExistingBankTokenLocation"), Label)
        Dim lblExistingBankTokenCompany As Label = CType(sender.Parent.FindControl("lblExistingBankTokenCompany"), Label)
        Dim lblExistingBankTokenAcccessRight As Label = CType(sender.Parent.FindControl("lblExistingBankTokenAcccessRight"), Label)

        Dim objMessage As MessageObject = New MessageObject
        Dim objRequestItem As RequestItem = New RequestItem
        objRequestItem.BankToken_AccessRight_Code = txtExistingBankTokenAccessRightCode.Value
        objRequestItem.BankToken_AccessRight_Desc = lblExistingBankTokenAcccessRight.Text
        objRequestItem.BankToken_CompanyGroup_Code = txtExistingBankTokenCompanyGroupCode.Value
        objRequestItem.BankToken_GroupDetail_SysNo = txtExistingBankTokenGroupDetailSysNo.Value
        objRequestItem.BankToken_Bank_Code = txtExistingBankTokenBankCode.Value
        objRequestItem.BankToken_Bank_Desc = lblExistingBankTokenBank.Text
        objRequestItem.BankToken_BankLocation_Code = txtExistingBankTokenLocationCode.Value
        objRequestItem.BankToken_BankLocation_Desc = lblExistingBankTokenLocation.Text
        objRequestItem.BankToken_Company_Code = txtExistingBankTokenCompanyCode.Value
        objRequestItem.BankToken_Company_Desc = HttpUtility.HtmlDecode(lblExistingBankTokenCompany.Text)
        objRequestItem.BankToken_Request_Type = txtBankToken_Request_Type.Value
        objRequestItem.BankToken_Action_Code = GeneralManager.GetRequestItemBankTokenStatusRevoke
        objRequestItem.BankToken_Action_Desc = MasterManager.GetMaster(GeneralManager.GetRequestItemBankTokenStatusRevoke, "SYSREQUESTITEMBANKTOKENSTATUS", objMessage).Description
        lstRequestItem.Add(objRequestItem)
        btnRemoveExistingBankToken.Visible = True
        ViewState("BankTokenGroupSelection") = lstRequestItem
        GetExistingBankToken()
        BindBankTokenRoleDetailsGridView()


    End Sub

    Protected Sub btnRemoveBankTokenRequestDetail_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim lstRequestItem As List(Of RequestItem) = ViewState("BankTokenGroupSelection")
        Dim txtBankTokenBankCode As HiddenField = CType(sender.Parent.FindControl("txtBankTokenBankCode"), HiddenField)
        Dim txtBankTokenLocationCode As HiddenField = CType(sender.Parent.FindControl("txtBankTokenLocationCode"), HiddenField)
        Dim txtBankTokenCompanyCode As HiddenField = CType(sender.Parent.FindControl("txtBankTokenCompanyCode"), HiddenField)
        Dim lblBankTokenActionCode As HiddenField = CType(sender.Parent.FindControl("lblBankTokenActionCode"), HiddenField)


        For intIndex As Integer = 0 To lstRequestItem.Count - 1
            If lstRequestItem(intIndex).BankToken_Bank_Code = txtBankTokenBankCode.Value And lstRequestItem(intIndex).BankToken_BankLocation_Code = txtBankTokenLocationCode.Value And lstRequestItem(intIndex).BankToken_Company_Code = txtBankTokenCompanyCode.Value And lstRequestItem(intIndex).BankToken_AccessRight_Code = lblBankTokenActionCode.Value Then
                lstRequestItem.RemoveAt(intIndex)
                Exit For
            End If
        Next
        ViewState("BankTokenGroupSelection") = lstRequestItem
        BindBankTokenRoleDetailsGridView()
        GetExistingBankToken()
    End Sub

    Protected Sub btnBankTokenGroupSelectionContinue_Click()
        Dim rptRoleDetails As Repeater = CType(frmRequestItem.FindControl("rptRoleDetails"), Repeater)
        Dim lstRequestItem As List(Of RequestItem) = ViewState("BankTokenGroupSelection")
        Dim txtBankTokenSearchCompanyValue As HiddenField = CType(frmRequestItem.FindControl("txtBankTokenSearchCompanyValue"), HiddenField)
        Dim txtBankTokenSearchBankValue As HiddenField = CType(frmRequestItem.FindControl("txtBankTokenSearchBankValue"), HiddenField)

        Dim lstBankTokenRequestType As DropDownList = CType(frmRequestItem.FindControl("lstBankTokenRequestType"), DropDownList)

        If frmRequestItem.CurrentMode <> FormViewMode.Insert Then
            txtBankTokenSearchCompanyValue = CType(frmRequestItem.FindControl("txtBankTokenSearchCompanyValueEdit"), HiddenField)
            txtBankTokenSearchBankValue = CType(frmRequestItem.FindControl("txtBankTokenSearchBankValueEdit"), HiddenField)
            rptRoleDetails = CType(frmRequestItem.FindControl("rptRoleDetailsEdit"), Repeater)
        End If
        txtBankTokenSearchCompanyValue.Value = ""
        txtBankTokenSearchBankValue.Value = ""
        If lstRequestItem Is Nothing Then
            'sShowPopupMessage(Resources.Message.SelectBankTokenDetail, "W")
            BindBankTokenRoleDetailsGridView()
            Dim mpeBankTokenGroupSelection As AjaxControlToolkit.ModalPopupExtender = CType(frmRequestItem.FindControl("mpeBankTokenGroupSelection"), AjaxControlToolkit.ModalPopupExtender)
            mpeBankTokenGroupSelection.Hide()
        Else

            For Each ls As RequestItem In lstRequestItem.ToList
                If (String.IsNullOrEmpty(ls.BankToken_Request_Type)) Then
                    ls.BankToken_Request_Type = lstBankTokenRequestType.SelectedValue
                End If

            Next
            rptRoleDetails.DataSource = lstRequestItem
            rptRoleDetails.DataBind()

            Dim gvwBankTokenGroupDetails As GridView = CType(frmRequestItem.FindControl("gvwBankTokenGroupDetails"), GridView)
            If frmRequestItem.CurrentMode <> FormViewMode.Insert Then
                gvwBankTokenGroupDetails = CType(frmRequestItem.FindControl("gvwBankTokenGroupDetailsEdit"), GridView)
            End If

            If gvwBankTokenGroupDetails.Columns(4).Visible = True Then
                Dim udpPopupBankTokenRoleDetails As UpdatePanel = CType(frmRequestItem.FindControl("udpPopupBankTokenRoleDetails"), UpdatePanel)
                udpPopupBankTokenRoleDetails.Update()
                Dim mpeBankTokenRoleDetails As AjaxControlToolkit.ModalPopupExtender = CType(frmRequestItem.FindControl("mpeBankTokenRoleDetails"), AjaxControlToolkit.ModalPopupExtender)
                mpeBankTokenRoleDetails.Show()
            Else
                BindBankTokenRoleDetailsGridView()
                Dim mpeBankTokenGroupSelection As AjaxControlToolkit.ModalPopupExtender = CType(frmRequestItem.FindControl("mpeBankTokenGroupSelection"), AjaxControlToolkit.ModalPopupExtender)
                mpeBankTokenGroupSelection.Hide()
            End If

        End If

    End Sub


    Protected Sub btnBankTokenGroupSelectionCancel_Click()
        Dim gvwBankTokenRequestDetail As GridView = CType(frmRequestItem.FindControl("gvwBankTokenRequestDetail"), GridView)
        Dim lstRequestItem As List(Of RequestItem) = New List(Of RequestItem)
        lstRequestItem = ViewState("BankTokenGroupSelectionTemp")
        ViewState("BankTokenGroupSelection") = lstRequestItem
        BindBankTokenRoleDetailsGridView()
        Dim mpeBankTokenGroupSelection As AjaxControlToolkit.ModalPopupExtender = CType(frmRequestItem.FindControl("mpeBankTokenGroupSelection"), AjaxControlToolkit.ModalPopupExtender)
        mpeBankTokenGroupSelection.Hide()
    End Sub


    Protected Sub btnBankTokenRoleDetailsContinue_Click()
        BindBankTokenRoleDetailsGridView()
    End Sub

    Protected Sub btnBankTokenRoleDetailsCancel_Click()
        Dim gvwBankTokenRequestDetail As GridView = CType(frmRequestItem.FindControl("gvwBankTokenRequestDetail"), GridView)
        Dim lstRequestItem As List(Of RequestItem) = New List(Of RequestItem)
        lstRequestItem = ViewState("BankTokenGroupSelectionTemp")
        ViewState("BankTokenGroupSelection") = lstRequestItem
        BindBankTokenRoleDetailsGridView()

    End Sub

    Protected Sub BindBankTokenRoleDetailsGridView()
        Dim gvwBankTokenRequestDetail As GridView = CType(frmRequestItem.FindControl("gvwBankTokenRequestDetail"), GridView)
        Dim lstRequestItem As List(Of RequestItem) = ViewState("BankTokenGroupSelection")
        If frmRequestItem.CurrentMode <> FormViewMode.Insert Then
            gvwBankTokenRequestDetail = CType(frmRequestItem.FindControl("gvwBankTokenRequestDetailEdit"), GridView)
        End If
        gvwBankTokenRequestDetail.DataSource = lstRequestItem
        gvwBankTokenRequestDetail.DataBind()
        Dim udpBankTokenRequestDetail As UpdatePanel = CType(frmRequestItem.FindControl("udpBankTokenRequestDetail"), UpdatePanel)
        udpBankTokenRequestDetail.Update()
    End Sub

#End Region

#Region "Sub / Function"

    Private Sub SetDisplayedScreen()
        Dim txtEmployeeID As TextBox = CType(frmRequestItem.FindControl("txtEmployeeID"), TextBox)
        Dim lstSearchRequestCategory As DropDownList = CType(frmRequestItem.FindControl("lstSearchRequestCategory"), DropDownList)
        Dim objMessage As MessageObject = New MessageObject
        If txtEmployeeID.Text <> "" Then
            'Dim objEmployee As Employee = EmployeeManager.GetEmployee(txtEmployeeID.Text, objMessage)

            'Check if any draft Request for this employee
            Dim mvNewRequest As MultiView = CType(frmRequestItem.FindControl("mvNewRequest"), MultiView)
            Dim vwEmptyScreen As View = CType(mvNewRequest.FindControl("vwEmptyScreen"), View)

            Dim vwDraftList As View = CType(mvNewRequest.FindControl("vwDraftList"), View)
            Dim vwNewEntryScreen As View = CType(mvNewRequest.FindControl("vwNewEntryScreen"), View)
            Dim lstDraftRequest As List(Of Approval) = New List(Of Approval)
            Dim gvwApproval As GridView = CType(frmRequestItem.FindControl("gvwApproval"), GridView)
            lstDraftRequest = ApprovalManager.GetOutstandingRequests(GeneralManager.GetRequestStatusNew, "Item", "", "", "", "", txtEmployeeID.Text, "", "", "", objMessage, "")
            For i As Integer = lstDraftRequest.Count - 1 To 0 Step -1
                Dim objDraftRequest As Approval = lstDraftRequest(i)
                If objDraftRequest.Status <> GeneralManager.GetRequestStatusNew And objDraftRequest.Status <> GeneralManager.GetRequestStatusRejected Then
                    lstDraftRequest.Remove(objDraftRequest)
                Else
                    If objDraftRequest.Request_By = GeneralManager.GetCurrentUserID Or objDraftRequest.OnBehalf_By = GeneralManager.GetCurrentUserID Then
                    Else
                        lstDraftRequest.Remove(objDraftRequest)
                    End If
                End If

            Next

            gvwApproval.DataSource = lstDraftRequest
            gvwApproval.DataBind()

            If lstDraftRequest.Count > 0 Then
                If (vwDraftList IsNot Nothing) Then
                    mvNewRequest.SetActiveView(vwDraftList)
                End If

            Else
                lstSearchRequestCategory_SelectedIndexChanged(Me, Nothing)

            End If
        Else

        End If
    End Sub

    Private Sub LoadEmployeeList()
        Dim strReportingTo As String = ""
        Dim strHOD As String = ""
        Dim objMessage As MessageObject = New MessageObject
        Dim blnAllowFilter As Boolean = Not UserManager.GetIsRestrictedAccess("EMHD024", True)

        If Not blnAllowFilter Then


            Dim objCurrUser As Employee = EmployeeManager.GetEmployee(GeneralManager.GetCurrentUserID, objMessage)
            If objCurrUser IsNot Nothing Then
                If objCurrUser.PositionType_Code = "HOD" Then
                    strHOD = GeneralManager.GetCurrentUserID
                Else
                    strReportingTo = GeneralManager.GetCurrentUserID
                End If
            Else
                strReportingTo = GeneralManager.GetCurrentUserID
            End If


        End If

        Dim lstEmployeeList As List(Of Employee) = New List(Of Employee)
        Dim lstEmployee As DropDownList = CType(frmRequestItem.FindControl("lstEmployee"), DropDownList)
        lstEmployeeList = EmployeeManager.GetEmployeesExceptPendingExitClearance("", "", "", "", "A", strReportingTo, strHOD, "", "", objMessage, True, "")

        lstEmployee.DataSource = lstEmployeeList
        lstEmployee.DataValueField = "Employee_ID"
        lstEmployee.DataTextField = "Employee_Name"
        lstEmployee.DataBind()
    End Sub

    Private Sub BackToBrowsePage()

        '-----------------------------------------------------------------------------------------
        '---  1. This section returns to Browser Page.                                          ---
        '-----------------------------------------------------------------------------------------
        If Request.QueryString("type") IsNot Nothing Then
            If Request.QueryString("type") = "eid" Then
                Response.Redirect("RequestItemBrowse.aspx?eid=" & Request.QueryString("eid"))
            Else
                Response.Redirect("ApprovalList.aspx?StatusType=P")
            End If
        ElseIf Request.QueryString("rl") IsNot Nothing Then
            Response.Redirect("ReviewList.aspx")
        Else
            Response.Redirect("ApprovalList.aspx?StatusType=P")
        End If


    End Sub

    Private Sub SetEnableLockUnlockButton(ByVal rBlnValue As Boolean)

        '-----------------------------------------------------------------------------------------
        '---  1. This section controls Lock Unlock Button Enablement.                           ---
        '-----------------------------------------------------------------------------------------

        Dim txtRequestItemStatus As HiddenField = CType(frmRequestItem.FindControl("txtRequestItemStatus"), HiddenField)

        Dim btnSaveAsDraft As Button = CType(frmRequestItem.FindControl("btnSaveAsDraft"), Button)
        Dim btnSaveRequestItem As Button = CType(frmRequestItem.FindControl("btnSaveRequestItem"), Button)
        Dim btnDeleteRequestItem As Button = CType(frmRequestItem.FindControl("btnDeleteRequestItem"), Button)
        Dim btnPrintRequestItem As Button = CType(frmRequestItem.FindControl("btnPrintRequestItem"), Button)
        Dim btnLockModeRequestItem As Button = CType(frmRequestItem.FindControl("btnLockModeRequestItem"), Button)
        Dim btnCloseRequestItem As Button = CType(frmRequestItem.FindControl("btnCloseRequestItem"), Button)
        Dim btnSelectBankToken As Button = CType(frmRequestItem.FindControl("btnSelectBankToken"), Button)
        Dim gvwBankTokenRequestDetail As GridView = CType(frmRequestItem.FindControl("gvwBankTokenRequestDetail"), GridView)
        Dim gvwExistingBankToken As GridView = CType(frmRequestItem.FindControl("gvwExistingBankToken"), GridView)
        If frmRequestItem.CurrentMode <> FormViewMode.Insert Then
            gvwBankTokenRequestDetail = CType(frmRequestItem.FindControl("gvwBankTokenRequestDetailEdit"), GridView)
        End If
        btnSaveAsDraft.Visible = rBlnValue
        btnSaveRequestItem.Visible = rBlnValue
        btnDeleteRequestItem.Visible = rBlnValue
        btnPrintRequestItem.Visible = Not rBlnValue
        btnCloseRequestItem.Visible = Not rBlnValue
        btnSelectBankToken.Visible = rBlnValue

        If gvwExistingBankToken IsNot Nothing Then
            For i = 0 To gvwExistingBankToken.Rows.Count - 1
                Dim btnRemoveExistingBankToken As Button = CType(gvwExistingBankToken.Rows(i).FindControl("btnRemoveExistingBankToken"), Button)
                btnRemoveExistingBankToken.Visible = rBlnValue
            Next
        End If

        If gvwBankTokenRequestDetail IsNot Nothing Then
            For i = 0 To gvwBankTokenRequestDetail.Rows.Count - 1
                Dim btnRemoveBankTokenRequestDetail As ImageButton = CType(gvwBankTokenRequestDetail.Rows(i).FindControl("btnRemoveBankTokenRequestDetail"), ImageButton)
                btnRemoveBankTokenRequestDetail.Visible = rBlnValue
            Next
        End If

        If (rBlnValue) Then
            btnLockModeRequestItem.CommandArgument = "View"
            btnLockModeRequestItem.Text = Resources.Caption.ViewMode
            btnLockModeRequestItem.CssClass = "cssButtonMid"
            If txtRequestItemStatus.Value = GeneralManager.GetRequestStatusPendingItemProviderReview Then
                LockingManager.SetEnableDisableObjectOnForm(Me.Controls(0), Not rBlnValue)

                'firefox error
                'ctrItemRequestBankTokenEdit.Lock_Mode = Not rBlnValue
            Else
                LockingManager.SetEnableDisableObjectOnForm(Me.Controls(0), rBlnValue)

                'firefox error
                'ctrItemRequestBankTokenEdit.Lock_Mode = rBlnValue
            End If
        Else
            btnLockModeRequestItem.CommandArgument = "Edit"
            btnLockModeRequestItem.Text = Resources.Caption.EditMode
            btnLockModeRequestItem.CssClass = "cssButton"
            LockingManager.SetEnableDisableObjectOnForm(Me.Controls(0), rBlnValue)

            'firefox error
            'ctrItemRequestBankTokenEdit.Lock_Mode = rBlnValue
        End If

        Dim ctrItemRequestBankTokenEdit As controls_ItemRequestBankToken = CType(frmRequestItem.FindControl("mvNewRequest").FindControl("vwModifyEntryScreen").FindControl("tcRequestItem").FindControl("tpCS").FindControl("ctrItemRequestBankTokenEdit"), controls_ItemRequestBankToken)
        ctrItemRequestBankTokenEdit.Hide_Button = (frmRequestItem.CurrentMode = FormViewMode.Edit And txtRequestItemStatus.Value <> GeneralManager.GetRequestStatusRejected)

        LockingManager.SetEnableDisableMenu(Me.Master, Not rBlnValue)
        Call ProviderReviewChecking(rBlnValue)
        Call CheckRestriction_EditMode_AllButton()

    End Sub

    Private Sub ShowPopupMessage(ByVal rStrMessage As String, ByVal rStrMsgType As String)
        Dim mstCommonPage As CommonMasterPage = Me.Master
        mstCommonPage.ShowPopup(rStrMessage, rStrMsgType)
    End Sub

    Private Sub HideAllButton()

        Dim btnLockModeRequestItem As Button = CType(frmRequestItem.FindControl("btnLockModeRequestItem"), Button)
        Dim btnSaveAsDraft As Button = CType(frmRequestItem.FindControl("btnSaveAsDraft"), Button)
        Dim btnSaveRequestItem As Button = CType(frmRequestItem.FindControl("btnSaveRequestItem"), Button)
        Dim btnDeleteRequestItem As Button = CType(frmRequestItem.FindControl("btnDeleteRequestItem"), Button)
        Dim btnShowLentItem As Button = CType(frmRequestItem.FindControl("btnShowLentItem"), Button)
        Dim btnSummarySystemRequest As Button = CType(frmRequestItem.FindControl("btnSummarySystemRequest"), Button)
        Dim btnPrintRequestItem As Button = CType(frmRequestItem.FindControl("btnPrintRequestItem"), Button)
        Dim btnAuditRequestItem As Button = CType(frmRequestItem.FindControl("btnAuditRequestItem"), Button)
        Dim btnCloseRequestItem As Button = CType(frmRequestItem.FindControl("btnCloseRequestItem"), Button)

        If (btnLockModeRequestItem IsNot Nothing) Then
            If btnLockModeRequestItem.CommandArgument = "View" Then
                btnLockModeRequestItem_Click()
            End If
            btnLockModeRequestItem.Visible = False
            btnSaveAsDraft.Visible = False
            btnSaveRequestItem.Visible = False
            btnDeleteRequestItem.Visible = False
            btnShowLentItem.Visible = False
            btnSummarySystemRequest.Visible = False
            btnPrintRequestItem.Visible = False
            btnAuditRequestItem.Visible = False
            btnCloseRequestItem.Visible = False

            LockingManager.SetShowHideMenu(Me.Master, False)

            Dim pnlButtons As Panel = CType(frmRequestItem.FindControl("pnlButtons"), Panel)
            pnlButtons.CssClass = "buttonsWithoutMenu"
        End If


    End Sub

    Private Sub HideButtons()
        Dim btnLockModeRequestItem As Button = CType(frmRequestItem.FindControl("btnLockModeRequestItem"), Button)
        Dim btnSaveAsDraft As Button = CType(frmRequestItem.FindControl("btnSaveAsDraft"), Button)
        Dim btnSaveRequestItem As Button = CType(frmRequestItem.FindControl("btnSaveRequestItem"), Button)
        Dim btnDeleteRequestItem As Button = CType(frmRequestItem.FindControl("btnDeleteRequestItem"), Button)
        Dim btnShowLentItem As Button = CType(frmRequestItem.FindControl("btnShowLentItem"), Button)
        Dim btnSummarySystemRequest As Button = CType(frmRequestItem.FindControl("btnSummarySystemRequest"), Button)
        Dim btnPrintRequestItem As Button = CType(frmRequestItem.FindControl("btnPrintRequestItem"), Button)
        Dim btnAuditRequestItem As Button = CType(frmRequestItem.FindControl("btnAuditRequestItem"), Button)
        Dim btnCloseRequestItem As Button = CType(frmRequestItem.FindControl("btnCloseRequestItem"), Button)

        btnSaveAsDraft.Visible = False
        btnSaveRequestItem.Visible = False
        btnDeleteRequestItem.Visible = False
        'btnShowLentItem.Visible = False
        btnSummarySystemRequest.Visible = False
        btnAuditRequestItem.Visible = False

        Dim ctrItemRequestBankTokenEdit As controls_ItemRequestBankToken = CType(frmRequestItem.FindControl("mvNewRequest").FindControl("vwModifyEntryScreen").FindControl("tcRequestItem").FindControl("tpCS").FindControl("ctrItemRequestBankTokenEdit"), controls_ItemRequestBankToken)
        ctrItemRequestBankTokenEdit.Hide_Button = True
    End Sub

    Protected Function GetRequestItem(ByVal gvwItem As GridView) As String
        Dim strResult As String = ""

        For Each rowCategory As GridViewRow In gvwItem.Rows
            Dim gvwItemDetails As GridView = CType(rowCategory.Cells(0).FindControl("gvwItemDetails"), GridView)
            Dim strResultDetails As String = ""
            Dim lblCategoryDesc As Label = CType(rowCategory.Cells(0).FindControl("lblCategoryDesc"), Label)
            For Each row As GridViewRow In gvwItemDetails.Rows
                If gvwItemDetails.Columns(0).Visible = True Then
                    'request checkbox
                    Dim chkRequest As CheckBox = CType(row.Cells(0).FindControl("chkRequest"), CheckBox)
                    Dim txtQuantity As TextBox = CType(row.Cells(4).FindControl("txtQuantity"), TextBox)
                    Dim lblItemDesc As Label = CType(row.Cells(3).FindControl("lblItemDesc"), Label)
                    If chkRequest.Checked = True Then
                        blnSelectedItem = True
                        strResultDetails = strResultDetails & "<br/>- "
                        If txtQuantity.Text <> "" Then
                            If txtQuantity.Text.Trim = "0" Then
                                blnQuantityChecking = False
                            Else
                                strResultDetails = strResultDetails & txtQuantity.Text & " x "
                            End If

                        End If
                        strResultDetails = strResultDetails & lblItemDesc.Text
                    End If
                Else
                    ''request dropdown
                    'Dim lstRequestCompany As DropDownList = CType(row.Cells(1).FindControl("lstRequestCompany"), DropDownList)
                    'Dim lstRequestBank As DropDownList = CType(row.Cells(1).FindControl("lstRequestBank"), DropDownList)
                    'Dim lstRemarks As DropDownList = CType(row.Cells(6).FindControl("lstRemarks"), DropDownList)
                    'If lstRequestCompany.SelectedValue <> "" And lstRequestBank.SelectedValue <> "" And lstRemarks.SelectedValue <> "" Then
                    '  strResultDetails = strResultDetails & "<br/>- "
                    '  strResultDetails = strResultDetails & lstRequestCompany.SelectedItem.Text & " - " & lstRequestBank.SelectedItem.Text & " - " & lstRemarks.SelectedItem.Text
                    'End If
                End If
            Next
            If gvwItemDetails.Columns(0).Visible = False Then

                If (lblCategoryDesc.Text = "Subscription") Then

                    Dim lstSubscriptionItem As List(Of SubscriptionItem)
                    If Not (ViewState("gvwSubscriptionEdit") Is Nothing) Then
                        lstSubscriptionItem = ViewState("gvwSubscriptionEdit")
                        For Each s As SubscriptionItem In lstSubscriptionItem
                            strResultDetails = strResultDetails & "<br/>- "
                            strResultDetails = strResultDetails & s.Subscription_Subcategory_Description + " - " + s.Subscription_Description + " (" + IIf(s.Action.ToLower = "add", "New Subscription", "Unsubscribe") + ")"
                            blnSelectedItem = True
                        Next
                    End If
                Else
                    'request dropdown
                    Dim gvwCustom As GridView = CType(rowCategory.Cells(0).FindControl("gvwCustom"), GridView)
                    For Each rowDetail As GridViewRow In gvwCustom.Rows

                        Dim txtCustomCode As HiddenField = CType(rowDetail.Cells(0).FindControl("txtCustomCode"), HiddenField)
                        Dim lblCustomDesc As Label = CType(rowDetail.Cells(0).FindControl("lblCustomDesc"), Label)
                        strResultDetails = strResultDetails & "<br/>- "

                        strResultDetails = strResultDetails & lblCustomDesc.Text
                        blnSelectedItem = True
                    Next
                End If

            End If
            If strResultDetails <> "" Then
                strResult = strResult & "<b>" & lblCategoryDesc.Text & ":</b>" & strResultDetails & "<br/><br/>"
            End If
        Next

        Return strResult
    End Function

    Protected Function GetRequestBankToken() As String
        Dim strResult As String = ""
        Dim strResultDetails As String = ""
        Dim lstBankTokenRequestItem As List(Of RequestItem) = New List(Of RequestItem)

        'firefox error
        'If ctrItemRequestBankTokenEdit IsNot Nothing Then
        '  lstBankTokenRequestItem = ctrItemRequestBankTokenEdit.LstBankTokenRequestItem
        'Else
        '  lstBankTokenRequestItem = ctrItemRequestBankToken.LstBankTokenRequestItem
        'End If 
        'For i = 0 To lstBankTokenRequestItem.Count - 1 
        '  If lstBankTokenRequestItem(i)BankToken_Action_Code = GeneralManager.GetRequestItemBankTokenStatusAdd Or lstBankTokenRequestItem(i)BankToken_Action_Code = GeneralManager.GetRequestItemBankTokenStatusUpdate Then
        '    blnSelectedItem = True
        '    strResultDetails = strResultDetails & "<br/>- "
        '    strResultDetails = strResultDetails & lstBankTokenRequestItem(i).BankToken_Status_Desc & " " & lstBankTokenRequestItem(i).BankToken_Bank_Desc & " - " & lstBankTokenRequestItem(i).BankToken_CompanyGroup_Desc & " - " & lstBankTokenRequestItem(i).BankToken_Company_Desc & " - " & lstBankTokenRequestItem(i).BankToken_AccessRight_Desc
        '  End If 
        'Next


        If strResultDetails <> "" Then
            strResult = strResult & "<b>" & Resources.Caption.BankToken & ":</b>" & strResultDetails & "<br/><br/>"
        End If
        Return strResult
    End Function

    Protected Function GetRevokeBankToken() As String
        Dim strResult As String = ""
        Dim strResultDetails As String = ""

        'firefox error
        'Dim lstBankTokenRequestItem As List(Of RequestItem) = New List(Of RequestItem)
        'If ctrItemRequestBankTokenEdit IsNot Nothing Then
        '  lstBankTokenRequestItem = ctrItemRequestBankTokenEdit.LstBankTokenRequestItem
        'Else
        '  lstBankTokenRequestItem = ctrItemRequestBankToken.LstBankTokenRequestItem
        'End If
        'For i = 0 To lstBankTokenRequestItem.Count - 1

        '  If lstBankTokenRequestItem(i)BankToken_Action_Code = GeneralManager.GetRequestItemBankTokenStatusRevoke Then
        '    blnSelectedItem = True
        '    strResultDetails = strResultDetails & "<br/>- "
        '    strResultDetails = strResultDetails & lstBankTokenRequestItem(i).BankToken_Status_Desc & " " & lstBankTokenRequestItem(i).BankToken_Bank_Desc & " - " & lstBankTokenRequestItem(i).BankToken_CompanyGroup_Desc & " - " & lstBankTokenRequestItem(i).BankToken_Company_Desc & " - " & lstBankTokenRequestItem(i).BankToken_AccessRight_Desc
        '  End If

        'Next
        'If strResultDetails <> "" Then
        '  strResult = strResult & "<b>" & Resources.Caption.BankToken & ":</b>" & strResultDetails & "<br/><br/>"
        'End If
        Return strResult
    End Function

    Protected Function GetRevokeItem(ByVal gvwItem As GridView) As String
        Dim strResult As String = ""

        For Each rowCategory As GridViewRow In gvwItem.Rows
            Dim gvwItemDetails As GridView = CType(rowCategory.Cells(0).FindControl("gvwItemDetails"), GridView)
            Dim strResultDetails As String = ""
            Dim lblCategoryDesc As Label = CType(rowCategory.Cells(0).FindControl("lblCategoryDesc"), Label)
            For Each row As GridViewRow In gvwItemDetails.Rows
                If gvwItemDetails.Columns(2).Visible = True Then
                    'revoke checkbox
                    Dim chkRevoke As CheckBox = CType(row.Cells(2).FindControl("chkRevoke"), CheckBox)
                    Dim lblItemDesc As Label = CType(row.Cells(3).FindControl("lblItemDesc"), Label)
                    If chkRevoke.Checked = True Then
                        blnSelectedItem = True
                        strResultDetails = strResultDetails & "<br/>- "
                        strResultDetails = strResultDetails & lblItemDesc.Text
                    End If

                End If
            Next
            If strResultDetails <> "" Then
                strResult = strResult & "<b>" & lblCategoryDesc.Text & ":</b>" & strResultDetails & "<br/><br/>"
            End If
        Next

        Return strResult
    End Function

    Protected Sub SaveItemDetails(ByVal gvwItem As GridView, ByVal rStrRequestSysNo As String, ByRef rStrApprovalStatus As String, e As ObjectDataSourceStatusEventArgs)
        For Each rowCategory As GridViewRow In gvwItem.Rows
            Dim gvwItemDetails As GridView = CType(rowCategory.Cells(0).FindControl("gvwItemDetails"), GridView)
            Dim strResultDetails As String = ""
            Dim lblCategoryDesc As Label = CType(rowCategory.Cells(0).FindControl("lblCategoryDesc"), Label)
            Dim objRequestItemDetails As RequestItem = New RequestItem
            Dim objMessage As MessageObject = New MessageObject
            For Each row As GridViewRow In gvwItemDetails.Rows
                objRequestItemDetails = New RequestItem
                If gvwItemDetails.Columns(0).Visible = True Then
                    'request checkbox
                    Dim chkRequest As CheckBox = CType(row.Cells(0).FindControl("chkRequest"), CheckBox)
                    Dim chkRevoke As CheckBox = CType(row.Cells(2).FindControl("chkRevoke"), CheckBox)
                    Dim txtQuantity As TextBox = CType(row.Cells(4).FindControl("txtQuantity"), TextBox)
                    Dim txtRemarks As TextBox = CType(row.Cells(4).FindControl("txtRemarks"), TextBox)
                    Dim txtItemCode As HiddenField = CType(row.Cells(3).FindControl("txtItemCode"), HiddenField)
                    If chkRequest.Checked = True Then
                        objRequestItemDetails.Action = "INSERT"
                        objRequestItemDetails.Request_SysNo = rStrRequestSysNo
                        objRequestItemDetails.Item_Code = txtItemCode.Value
                        If txtQuantity.Text <> "" Then
                            objRequestItemDetails.Quantity = txtQuantity.Text
                        Else
                            objRequestItemDetails.Quantity = 1
                        End If
                        objRequestItemDetails.RequestItemAction_Code = GeneralManager.GetRequestItemActionRequest
                        objRequestItemDetails.RequestItemDetail_Status = GeneralManager.GetRequestItemStatusActive
                        objRequestItemDetails.Remark = txtRemarks.Text

                        objMessage = RequestItemManager.InsertUpdateRequestItemDetail(objRequestItemDetails)

                        If rStrApprovalStatus = "" Then
                            rStrApprovalStatus = CheckApprovalRequired(txtItemCode.Value)
                        End If

                        If objMessage.MsgCode = "" Then CreateApprovalRequest(objRequestItemDetails.Item_Code, rStrRequestSysNo)


                    ElseIf chkRevoke.Checked = True Then
                        objRequestItemDetails.Action = "INSERT"
                        objRequestItemDetails.Request_SysNo = rStrRequestSysNo
                        objRequestItemDetails.Item_Code = txtItemCode.Value

                        objRequestItemDetails.Quantity = 1

                        objRequestItemDetails.RequestItemAction_Code = GeneralManager.GetRequestItemActionRevoke
                        objRequestItemDetails.RequestItemDetail_Status = GeneralManager.GetRequestItemStatusActive
                        objRequestItemDetails.Remark = txtRemarks.Text

                        objMessage = RequestItemManager.InsertUpdateRequestItemDetail(objRequestItemDetails)
                        If rStrApprovalStatus = "" Then
                            rStrApprovalStatus = CheckApprovalRequired(txtItemCode.Value)
                        End If
                        If objMessage.MsgCode = "" Then CreateApprovalRequest(objRequestItemDetails.Item_Code, rStrRequestSysNo)

                    End If
                End If


            Next
            If gvwItemDetails.Columns(0).Visible = False Then
                Dim gvwCustom As GridView = CType(rowCategory.Cells(0).FindControl("gvwCustom"), GridView)
                For Each rowDetail As GridViewRow In gvwCustom.Rows

                    Dim txtCustomCode As HiddenField = CType(rowDetail.Cells(0).FindControl("txtCustomCode"), HiddenField)

                    objRequestItemDetails = New RequestItem
                    objRequestItemDetails.Action = "INSERT"
                    objRequestItemDetails.Request_SysNo = rStrRequestSysNo
                    objRequestItemDetails.Item_Code = txtCustomCode.Value

                    objRequestItemDetails.Quantity = 1

                    objRequestItemDetails.RequestItemAction_Code = GeneralManager.GetRequestItemActionRequest
                    objRequestItemDetails.RequestItemDetail_Status = GeneralManager.GetRequestItemStatusActive
                    objRequestItemDetails.Remark = ""

                    RequestItemManager.InsertUpdateRequestItemDetail(objRequestItemDetails)
                    If rStrApprovalStatus = "" Then
                        rStrApprovalStatus = CheckApprovalRequired(txtCustomCode.Value)
                    End If
                    CreateApprovalRequest(objRequestItemDetails.Item_Code, rStrRequestSysNo)

                Next



            End If


            Dim pnlSubscriptionRow As Panel = CType(rowCategory.Cells(0).FindControl("pnlSubscriptionRow"), Panel)
            Dim txtEmployeeID As TextBox = CType(frmRequestItem.FindControl("txtEmployeeID"), TextBox)
            Dim txtEmployeeName As TextBox = CType(frmRequestItem.FindControl("txtEmployeeName"), TextBox)
            Dim txtEmailAccount As TextBox = CType(frmRequestItem.FindControl("txtEmailAccount"), TextBox)

            If Not (pnlSubscriptionRow Is Nothing) Then
                If (pnlSubscriptionRow.Visible = True) Then

                    Dim lstSubscriptionItem As New List(Of SubscriptionItem)
                    If Not (ViewState("gvwSubscriptionEdit") Is Nothing) Then
                        lstSubscriptionItem = ViewState("gvwSubscriptionEdit")

                        For Each s As SubscriptionItem In lstSubscriptionItem
                            s.Employee_ID = txtEmployeeID.Text
                            s.Employee_Name = txtEmployeeName.Text
                            s.Email = txtEmailAccount.Text
                            s.Request_SysNo = rStrRequestSysNo
                            s.ItemCode = GeneralManager.getSubscriptionCategoryCode + s.Subscription_ID
                            s.Company_Code = GeneralManager.GetCurrentCompanyCode
                        Next

                    End If

                    FullfillSubscription(rStrRequestSysNo, lstSubscriptionItem, objMessage)

                    If Not (String.IsNullOrEmpty(objMessage.MsgCode)) Then
                        e.ReturnValue.MsgCode = objMessage.MsgCode
                        Return
                    End If

                End If
            End If


        Next


        ' ReportManager.SaveItemApprovalForm(rStrRequestSysNo)
    End Sub


    Protected Sub FullfillSubscription(ByVal rStrRequestSysNo As String, ByVal lstSubscriptionItem As List(Of SubscriptionItem), ByRef rObjMessage As MessageObject)
        Dim sqlCmd As SqlCommand

        Using conSQL = New SqlConnection(GeneralManager.GetConnectionString)
            conSQL.Open()

            Using trnSQL = conSQL.BeginTransaction()

                Try
                    sqlCmd = New SqlCommand()
                    sqlCmd.Connection = conSQL
                    sqlCmd.CommandTimeout = GeneralManager.GetSQLLockingTimeoutSecondConfig()
                    sqlCmd.Transaction = trnSQL


                    RequestItemDB.InsertSubscriptionItem(lstSubscriptionItem, rStrRequestSysNo, rObjMessage, sqlCmd)

                    If Not (String.IsNullOrEmpty(rObjMessage.MsgCode)) Then
                        trnSQL.Rollback()
                        Return
                    End If

                    If Not (blnDraft) Then
                        For Each s As SubscriptionItem In lstSubscriptionItem

                            Dim objRequestItemDetails = New RequestItem()
                            objRequestItemDetails.Action = "INSERT"
                            objRequestItemDetails.Request_SysNo = s.Request_SysNo
                            objRequestItemDetails.Item_Code = s.ItemCode

                            objRequestItemDetails.Quantity = 1

                            objRequestItemDetails.RequestItemAction_Code = GeneralManager.GetRequestItemActionRequest
                            objRequestItemDetails.RequestItemDetail_Status = GeneralManager.GetRequestItemDetailStatusFulfilled
                            objRequestItemDetails.Remark = s.Subscription_Description + " (" + IIf(s.Action.ToLower = "add", "Subscribed", "Unsubscribed") + ")"
                            objRequestItemDetails.Employee_ID = s.Employee_ID
                            objRequestItemDetails.Employee_Name = s.Employee_Name
                            objRequestItemDetails.Company_Code = GeneralManager.GetCurrentCompanyCode

                            RequestItemDB.InsertUpdateRequestItemDetail(objRequestItemDetails, rObjMessage, sqlCmd)

                            If Not (String.IsNullOrEmpty(rObjMessage.MsgCode)) Then
                                trnSQL.Rollback()
                                Return
                            End If

                            RequestItemManager.Subscription_PostSubscription(s, rObjMessage, sqlCmd)

                            If Not (String.IsNullOrEmpty(rObjMessage.MsgCode)) Then
                                trnSQL.Rollback()
                                Return
                            End If

                            'If (String.IsNullOrEmpty(rObjMessage.MsgCode)) Then

                            '    Dim rStrApprovalStatus = CheckApprovalRequired(customCode)

                            '    CreateApprovalRequest(customCode, s.Request_SysNo)

                            'Else
                            '    Return
                            '    ' log error
                            'End If

                        Next
                    End If



                    trnSQL.Commit()

                Catch ex As Exception

                    trnSQL.Rollback()
                    rObjMessage.MsgCode = ex.Message
                    Return

                End Try
            End Using

        End Using


    End Sub

    Public Shared Function AttachmentPopupScript(ByVal strmethod As String, ByVal rstrCode As String, ByVal strHeight As String, ByVal strWidth As String) As String
        Dim strScript As String = ""
        strScript = ""
        strScript = strScript & "window.open("
        strScript = strScript & "'popup_pages/ItemAttachmentPopup.aspx?"
        strScript = strScript & "cd=" & rstrCode & "&"
        strScript = strScript & "method=" & strmethod & "',"
        strScript = strScript & "'Item Attachment',"
        strScript = strScript & "'width=" & strWidth & ","
        strScript = strScript & "height=" & strHeight & ","
        strScript = strScript & "scrollbars=yes, menubar=no, toolbar=no, statusbar=no, resizable=no, location=no, "
        strScript = strScript & "left=100px,"
        strScript = strScript & "top=100px');"

        Return strScript

    End Function

    Public Function validateBankTokenRequestType() As Boolean

        Dim lstBankTokenGroup As List(Of String) = New List(Of String)
        Dim lstBankTokenRequestItem As List(Of RequestItem) = ViewState("BankTokenGroupSelection")
        If lstBankTokenRequestItem Is Nothing Then Return True
        If lstBankTokenRequestItem.Count = 0 Then Return True

        Dim ctPayroll = 0
        Dim ctNPayroll = 0

        For Each objRequestItemBankToken As RequestItem In lstBankTokenRequestItem
            If (objRequestItemBankToken.BankToken_Request_Type = "Payroll") Then
                ctPayroll = ctPayroll + 1
            ElseIf (objRequestItemBankToken.BankToken_Request_Type = "Non-Payroll") Then
                ctNPayroll = ctNPayroll + 1
            End If
        Next

        If (ctPayroll > 0 And ctNPayroll > 0) Then
            Return False
        End If

        Return True
    End Function
    Public Sub SaveBankToken(ByVal rStrRequestSysNo As String)


        Dim objMessage As MessageObject = New MessageObject
        Dim strPrevGroup As String = ""
        Dim intCountPhysical As Integer = 0
        Dim intCountNonPhysical As Integer = 0
        Dim i As Integer = 0

        Dim strItemCode As String = ""

        Dim lstBankTokenGroup As List(Of String) = New List(Of String)
        Dim lstBankTokenRequestItem As List(Of RequestItem) = ViewState("BankTokenGroupSelection")
        If lstBankTokenRequestItem Is Nothing Then Exit Sub
        If lstBankTokenRequestItem.Count = 0 Then Exit Sub

        strItemCode = GeneralManager.GetItemBankTokenPhysical
        For Each objRequestItemBankToken As RequestItem In lstBankTokenRequestItem
            'If strPrevGroup = "" Or strPrevGroup <> objRequestItemBankToken.BankToken_CompanyGroup_Code Then

            If lstBankTokenGroup.Contains(objRequestItemBankToken.BankToken_CompanyGroup_Code) = False Then
                intCountPhysical = intCountPhysical + 1
                'strPrevGroup = objRequestItemBankToken.BankToken_CompanyGroup_Code
                lstBankTokenGroup.Add(objRequestItemBankToken.BankToken_CompanyGroup_Code)
            End If
            objRequestItemBankToken.Request_SysNo = rStrRequestSysNo
            objRequestItemBankToken.Action = "INSERT"
            objRequestItemBankToken.Item_Code = GeneralManager.GetItemBankTokenPhysical
            objRequestItemBankToken.BankToken_Action_Code = objRequestItemBankToken.BankToken_Action_Code
            objRequestItemBankToken.BankToken_Status_Code = GeneralManager.GetRequestItemStatusActive

            objMessage = RequestItemManager.InsertUpdateRequestItemBankToken(objRequestItemBankToken)
        Next

        Dim objRequestItemDetail As RequestItem
        objRequestItemDetail = New RequestItem
        objRequestItemDetail.Action = "INSERT"
        objRequestItemDetail.Request_SysNo = rStrRequestSysNo
        objRequestItemDetail.Item_Code = GeneralManager.GetItemBankTokenPhysical

        objRequestItemDetail.Quantity = intCountPhysical

        objRequestItemDetail.RequestItemAction_Code = GeneralManager.GetRequestItemActionRequest
        objRequestItemDetail.RequestItemDetail_Status = GeneralManager.GetRequestItemStatusActive
        objRequestItemDetail.Remark = ""

        RequestItemManager.InsertUpdateRequestItemDetail(objRequestItemDetail)

    End Sub


    Public Function CheckApprovalRequired(ByVal rStrItemCode As String) As String
        CheckApprovalRequired = ""
        Dim objItem As Item = New Item
        Dim objMessage As MessageObject = New MessageObject
        objItem = ItemManager.GetItem(rStrItemCode, objMessage)
        If objItem IsNot Nothing Then
            CheckApprovalRequired = objItem.ItemApprovalMgt_Code
        End If
    End Function

    Public Sub CreateApprovalRequest(ByVal rStrItemCode As String, ByVal rStrRequestSysNo As String)
        ', ByVal rStrApprovalStatus As String, 

        Dim objItem As Item = New Item
        Dim objApproval As Approval = New Approval
        Dim objMessage As MessageObject = New MessageObject
        Dim txtEmployeeID As TextBox = CType(frmRequestItem.FindControl("txtEmployeeID"), TextBox)
        Dim txtEmployeeName As TextBox = CType(frmRequestItem.FindControl("txtEmployeeName"), TextBox)


        'objApproval = New Approval
        'objApproval.Company_Code = GeneralManager.GetCurrentCompanyCode
        'objApproval.User_ID = Request.QueryString("eid")
        'objApproval.User_Name = txtEmployeeName.Text
        'objApproval.System_Code = rStrRequestSysNo
        'objApproval.Request_Type = GeneralManager.GetRequestNew
        'objApproval.Status = rStrApprovalStatus
        'objApproval.Request_ID = rStrRequestSysNo

        'objMessage = ApprovalManager.InsertApproval(objApproval)

        objItem = New Item
        objItem = ItemManager.GetItem(rStrItemCode, objMessage)

        objApproval = New Approval
        objApproval.Company_Code = GeneralManager.GetCurrentCompanyCode
        objApproval.User_ID = Request.QueryString("eid")
        objApproval.User_Name = txtEmployeeName.Text
        objApproval.System_Code = objItem.Code
        objApproval.Request_Type = GeneralManager.GetRequestNew

        objApproval.Request_ID = rStrRequestSysNo

        ' If objItem.ItemApprovalMgt_Code <> "" Then
        objApproval.Status = GeneralManager.GetApprovalStatusReview
        'Else
        'objApproval.Status = GeneralManager.GetApprovalStatusApprovedWithEffectiveDate
        'End If

        'objMessage = ApprovalManager.InsertApproval(objApproval)
        objMessage = ApprovalManager.InsertApprovalItem(objApproval)

    End Sub

    Protected Sub SetEnableLockProviderReview(ByVal rBlnIT As Boolean, ByVal rBlnITValue As Boolean _
                                              , ByVal rBlnHR As Boolean, ByVal rBlnHRValue As Boolean _
                                              , ByVal rBlnCS As Boolean, ByVal rBlnCSValue As Boolean)
        Dim txtITProviderComment As TextBox = CType(pnlITProviderReview.FindControl("txtITProviderComment"), TextBox)
        Dim txtHRProviderComment As TextBox = CType(pnlHRProviderReview.FindControl("txtHRProviderComment"), TextBox)
        Dim txtCSProviderComment As TextBox = CType(pnlCSProviderReview.FindControl("txtCSProviderComment"), TextBox)

        Dim btnITProviderReview As Button = CType(pnlITProviderReview.FindControl("btnITProviderReview"), Button)
        Dim btnHRProviderReview As Button = CType(pnlHRProviderReview.FindControl("btnHRProviderReview"), Button)
        Dim btnCSProviderReview As Button = CType(pnlCSProviderReview.FindControl("btnCSProviderReview"), Button)

        Dim btnITProviderReviewWComment As Button = CType(pnlITProviderReview.FindControl("btnITProviderReviewWComment"), Button)
        Dim btnHRProviderReviewWComment As Button = CType(pnlHRProviderReview.FindControl("btnHRProviderReviewWComment"), Button)
        Dim btnCSProviderReviewWComment As Button = CType(pnlCSProviderReview.FindControl("btnCSProviderReviewWComment"), Button)

        Dim btnITProviderReject As Button = CType(pnlITProviderReview.FindControl("btnITProviderReject"), Button)
        Dim btnHRProviderReject As Button = CType(pnlHRProviderReview.FindControl("btnHRProviderReject"), Button)
        Dim btnCSProviderReject As Button = CType(pnlCSProviderReview.FindControl("btnCSProviderReject"), Button)

        If rBlnIT Then
            txtITProviderComment.ReadOnly = Not rBlnITValue
            btnITProviderReject.Visible = rBlnITValue
            btnITProviderReview.Visible = rBlnITValue
            btnITProviderReviewWComment.Visible = rBlnITValue
            txtITProviderComment.BackColor = IIf(rBlnITValue, Drawing.Color.White, Drawing.Color.LightGray)
        End If

        If rBlnHR Then
            txtHRProviderComment.ReadOnly = Not rBlnHRValue
            btnHRProviderReject.Visible = rBlnHRValue
            btnHRProviderReview.Visible = rBlnHRValue
            btnHRProviderReviewWComment.Visible = rBlnHRValue
            txtHRProviderComment.BackColor = IIf(rBlnHRValue, Drawing.Color.White, Drawing.Color.LightGray)
        End If

        If rBlnCS Then
            txtCSProviderComment.ReadOnly = Not rBlnCSValue
            btnCSProviderReject.Visible = rBlnCSValue
            btnCSProviderReview.Visible = rBlnCSValue
            btnCSProviderReviewWComment.Visible = rBlnCSValue
            txtCSProviderComment.BackColor = IIf(rBlnCSValue, Drawing.Color.White, Drawing.Color.LightGray)
        End If


        '----prevent multiple click

        If btnITProviderReview IsNot Nothing Then btnITProviderReview.Attributes.Add("onclick", " this.disabled = true; " + ClientScript.GetPostBackEventReference(btnITProviderReview, Nothing) + ";")
        If btnITProviderReviewWComment IsNot Nothing Then btnITProviderReviewWComment.Attributes.Add("onclick", " this.disabled = true; " + ClientScript.GetPostBackEventReference(btnITProviderReviewWComment, Nothing) + ";")
        If btnITProviderReject IsNot Nothing Then btnITProviderReject.Attributes.Add("onclick", " this.disabled = true; " + ClientScript.GetPostBackEventReference(btnITProviderReject, Nothing) + ";")

        If btnHRProviderReview IsNot Nothing Then btnHRProviderReview.Attributes.Add("onclick", " this.disabled = true; " + ClientScript.GetPostBackEventReference(btnHRProviderReview, Nothing) + ";")
        If btnHRProviderReviewWComment IsNot Nothing Then btnHRProviderReviewWComment.Attributes.Add("onclick", " this.disabled = true; " + ClientScript.GetPostBackEventReference(btnHRProviderReviewWComment, Nothing) + ";")
        If btnHRProviderReject IsNot Nothing Then btnHRProviderReject.Attributes.Add("onclick", " this.disabled = true; " + ClientScript.GetPostBackEventReference(btnHRProviderReject, Nothing) + ";")

        If btnCSProviderReview IsNot Nothing Then btnCSProviderReview.Attributes.Add("onclick", " this.disabled = true; " + ClientScript.GetPostBackEventReference(btnCSProviderReview, Nothing) + ";")
        If btnCSProviderReviewWComment IsNot Nothing Then btnCSProviderReviewWComment.Attributes.Add("onclick", " this.disabled = true; " + ClientScript.GetPostBackEventReference(btnCSProviderReviewWComment, Nothing) + ";")
        If btnCSProviderReject IsNot Nothing Then btnCSProviderReject.Attributes.Add("onclick", " this.disabled = true; " + ClientScript.GetPostBackEventReference(btnCSProviderReject, Nothing) + ";")

        '----End prevent multiple click
    End Sub

    Protected Sub ProviderReviewChecking(ByVal rBlnValue As Boolean)

        Dim btnLockModeRequestItem As Button = CType(pnlITProviderReview.FindControl("btnLockModeRequestItem"), Button)
        Dim txtRequestSysNo As HiddenField = CType(frmRequestItem.FindControl("txtRequestSysNo"), HiddenField)
        Dim txtEmployeeID As TextBox = CType(frmRequestItem.FindControl("txtEmployeeID"), TextBox)
        Dim txtRequestItemStatus As HiddenField = CType(frmRequestItem.FindControl("txtRequestItemStatus"), HiddenField)
        Dim objMessage As MessageObject = Nothing
        objMessage = New MessageObject()

        Dim ObjRequestItemRemark As RequestItem
        Dim blnLock As Boolean

        If txtRequestItemStatus.Value = GeneralManager.GetRequestStatusPendingItemProviderReview And rBlnValue Then
            Dim UserID As String = GeneralManager.GetCurrentUserID

            Call HideButtons()

            'If UserManager.GetUserItemProvider(UserID, GeneralManager.GetItemProviderITCode) IsNot Nothing And ItemProviderReviewManager.CheckReviewItemRequired(GeneralManager.GetItemProviderITCode, txtRequestSysNo.Value) Then
            If UserManager.GetUserGroup(UserID, GeneralManager.GetGroupItemReviewerIT, objMessage) IsNot Nothing And ItemProviderReviewManager.CheckReviewItemRequired(GeneralManager.GetItemProviderITCode, txtRequestSysNo.Value) Then

                ObjRequestItemRemark = RequestItemManager.GetRequestItemRemark(txtRequestSysNo.Value, GeneralManager.GetItemProviderITCode, objMessage)
                If ObjRequestItemRemark Is Nothing Then
                    blnLock = True
                ElseIf ObjRequestItemRemark.Provider_Review_Status = GeneralManager.GetItemProviderReviewStatusPending Then
                    blnLock = True
                Else
                    'else, LockMode button is disable
                    blnLock = False
                End If

                SetEnableLockProviderReview(rBlnValue, blnLock, Not rBlnValue, Not rBlnValue, Not rBlnValue, Not rBlnValue)
            Else
                SetEnableLockProviderReview(rBlnValue, Not rBlnValue, Not rBlnValue, Not rBlnValue, Not rBlnValue, Not rBlnValue)
            End If
            'If UserManager.GetUserItemProvider(UserID, GeneralManager.GetItemProviderHRCode) IsNot Nothing And ItemProviderReviewManager.CheckReviewItemRequired(GeneralManager.GetItemProviderHRCode, txtRequestSysNo.Value) Then
            If UserManager.GetUserGroup(UserID, GeneralManager.GetGroupItemReviewerHR, objMessage) IsNot Nothing And ItemProviderReviewManager.CheckReviewItemRequired(GeneralManager.GetItemProviderHRCode, txtRequestSysNo.Value) Then

                ObjRequestItemRemark = RequestItemManager.GetRequestItemRemark(txtRequestSysNo.Value, GeneralManager.GetItemProviderHRCode, objMessage)
                If ObjRequestItemRemark Is Nothing Then
                    blnLock = True
                ElseIf ObjRequestItemRemark.Provider_Review_Status = GeneralManager.GetItemProviderReviewStatusPending Then
                    blnLock = True
                Else
                    'else, LockMode button is disable
                    blnLock = False
                End If


                SetEnableLockProviderReview(Not rBlnValue, Not rBlnValue, rBlnValue, blnLock, Not rBlnValue, Not rBlnValue)
            Else
                SetEnableLockProviderReview(Not rBlnValue, Not rBlnValue, rBlnValue, Not rBlnValue, Not rBlnValue, Not rBlnValue)
            End If
            'If UserManager.GetUserItemProvider(UserID, GeneralManager.GetItemProviderCorporateSecretaryCode) IsNot Nothing And ItemProviderReviewManager.CheckReviewItemRequired(GeneralManager.GetItemProviderCorporateSecretaryCode, txtRequestSysNo.Value) Then
            If UserManager.GetUserGroup(UserID, GeneralManager.GetGroupItemReviewerCS, objMessage) IsNot Nothing And ItemProviderReviewManager.CheckReviewItemRequired(GeneralManager.GetItemProviderCorporateSecretaryCode, txtRequestSysNo.Value) Then

                ObjRequestItemRemark = RequestItemManager.GetRequestItemRemark(txtRequestSysNo.Value, GeneralManager.GetItemProviderCorporateSecretaryCode, objMessage)
                If ObjRequestItemRemark Is Nothing Then
                    blnLock = True
                ElseIf ObjRequestItemRemark.Provider_Review_Status = GeneralManager.GetItemProviderReviewStatusPending Then
                    blnLock = True
                Else
                    'else, LockMode button is disable
                    blnLock = False
                End If


                SetEnableLockProviderReview(Not rBlnValue, Not rBlnValue, Not rBlnValue, Not rBlnValue, rBlnValue, blnLock)
            Else
                SetEnableLockProviderReview(Not rBlnValue, Not rBlnValue, Not rBlnValue, Not rBlnValue, rBlnValue, Not rBlnValue)
            End If
        Else
            SetEnableLockProviderReview(True, False, True, False, True, False)
        End If

    End Sub

    Protected Sub GetExistingBankToken()

        Dim txtEmployeeID As TextBox = CType(frmRequestItem.FindControl("txtEmployeeID"), TextBox)

        'Dim lstBankTokenRequestType As DropDownList = CType(frmRequestItem.FindControl("lstBankTokenRequestType"), DropDownList)

        'If (lstBankTokenRequestType IsNot Nothing) Then
        '    If (lstBankTokenRequestType.Items.Count = 0) Then

        '        If UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupAllModules, Nothing) IsNot Nothing Or
        '    UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupLimitedAdmin, Nothing) IsNot Nothing Or
        '    UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupRequester, Nothing) IsNot Nothing Or
        '    UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupRequesterCommon, Nothing) IsNot Nothing Then

        '            lstBankTokenRequestType.Items.Insert(0, New ListItem("Payroll", "Payroll"))
        '            lstBankTokenRequestType.Items.Insert(1, New ListItem("Non-Payroll", "Non-Payroll"))

        '        ElseIf UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupBTNonePayroll, Nothing) IsNot Nothing And UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupBTPayroll, Nothing) Is Nothing Then
        '            lstBankTokenRequestType.Items.Insert(0, New ListItem("Non-Payroll", "Non-Payroll"))
        '        ElseIf UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupBTNonePayroll, Nothing) Is Nothing And UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupBTPayroll, Nothing) IsNot Nothing Then
        '            lstBankTokenRequestType.Items.Insert(0, New ListItem("Payroll", "Payroll"))
        '        Else
        '        End If
        '    End If
        'End If








        Dim objMessage As MessageObject = New MessageObject
        Dim gvwExistingBankToken As GridView = CType(frmRequestItem.FindControl("gvwExistingBankToken"), GridView)
        If txtEmployeeID.Text <> "" Then
            Dim lstExistingBankToken As List(Of RequestItem) = ItemBankTokenManager.GetItemBankTokenListByEmployee(txtEmployeeID.Text, objMessage, "")
            ViewState("BankTokenGroupExisting") = lstExistingBankToken
            gvwExistingBankToken.DataSource = lstExistingBankToken
            gvwExistingBankToken.DataBind()

            gvwExistingBankToken.Columns(0).HeaderText = Resources.Caption.BankTokenSerialNo
            gvwExistingBankToken.Columns(1).HeaderText = Resources.Caption.Company
            gvwExistingBankToken.Columns(2).HeaderText = Resources.Caption.Bank
            gvwExistingBankToken.Columns(3).HeaderText = Resources.Caption.BankLocation
            gvwExistingBankToken.Columns(4).HeaderText = Resources.Caption.CurrentAccess
            gvwExistingBankToken.Columns(5).HeaderText = "Bank Token Type"
            gvwExistingBankToken.Columns(6).HeaderText = Resources.Caption.Action

        End If
    End Sub

    Protected Sub HideEmptyTab()
        Dim tcTab As AjaxControlToolkit.TabContainer = CType(frmRequestItem.FindControl("tcRequestItem"), AjaxControlToolkit.TabContainer)

        If (frmRequestItem.CurrentMode = FormViewMode.Edit) Then
            If gvwITLeftEdit.Rows.Count = 0 And gvwITRightEdit.Rows.Count = 0 Then tcTab.Controls.Item(0).Visible = False
            If gvwHRLeftEdit.Rows.Count = 0 And gvwHRRightEdit.Rows.Count = 0 Then tcTab.Controls.Item(1).Visible = False
            If gvwCSLeftEdit.Rows.Count = 0 And gvwCSRightEdit.Rows.Count = 0 Then tcTab.Controls.Item(2).Visible = False
        Else
            If gvwITLeft.Rows.Count = 0 And gvwITRight.Rows.Count = 0 Then tcTab.Controls.Item(0).Visible = False
            If gvwHRLeft.Rows.Count = 0 And gvwHRRight.Rows.Count = 0 Then tcTab.Controls.Item(1).Visible = False
            If gvwCSLeft.Rows.Count = 0 And gvwCSRight.Rows.Count = 0 Then tcTab.Controls.Item(2).Visible = False
        End If
    End Sub

    Protected Sub TabChecking()
        Dim blnReportingTo As Boolean = False
        Dim blnHODEmployee As Boolean = False
        Dim blnHOD As Boolean = False
        Dim blnRequestBy As Boolean = False
        Dim blnOnBehalfBy As Boolean = False
        Dim txtEmployeeID As TextBox = CType(frmRequestItem.FindControl("txtEmployeeID"), TextBox)
        Dim txtItemProvider As HiddenField = CType(frmRequestItem.FindControl("txtItemProvider"), HiddenField)
        Dim txtRequestSysNo As HiddenField = CType(frmRequestItem.FindControl("txtRequestSysNo"), HiddenField)
        Dim tcTab As AjaxControlToolkit.TabContainer = CType(frmRequestItem.FindControl("tcRequestItem"), AjaxControlToolkit.TabContainer)
        txtItemProvider.Value = "ALL"
        Dim objMessage As MessageObject = Nothing
        Dim UserID As String = GeneralManager.GetCurrentUserID
        Dim txtRequestItemStatus As HiddenField = CType(frmRequestItem.FindControl("txtRequestItemStatus"), HiddenField)

        Dim txtRequestBy As HiddenField = CType(frmRequestItem.FindControl("txtRequestBy"), HiddenField)
        Dim txtOnBehalfBy As HiddenField = CType(frmRequestItem.FindControl("txtOnBehalfBy"), HiddenField)

        If txtRequestBy IsNot Nothing Then
            If txtRequestBy.Value = GeneralManager.GetCurrentUserID Then blnRequestBy = True
        End If
        If txtOnBehalfBy IsNot Nothing Then
            If txtOnBehalfBy.Value = GeneralManager.GetCurrentUserID Then blnOnBehalfBy = True
        Else
            If Not String.IsNullOrEmpty(txtEmployeeID.Text) Then
                Dim lstDelegatee As List(Of Employee) = EmployeeManager.GetRequesterDelegations(txtEmployeeID.Text, "", "", objMessage, "")
                blnOnBehalfBy = (From obj In lstDelegatee Where UCase(obj.Delegatee_ID) = GeneralManager.GetCurrentUserID).Any()
            End If
        End If

        If txtEmployeeID.Text <> "" Then
            blnReportingTo = EmployeeManager.GetEmployeeReportingTo(txtEmployeeID.Text, UserID, objMessage)
            blnHOD = EmployeeManager.GetEmployeeHOD_RequesterDelegation(txtEmployeeID.Text, UserID, objMessage)

            tcTab.Controls.Item(0).Visible = True
            tcTab.Controls.Item(1).Visible = True
            tcTab.Controls.Item(2).Visible = True
        Else
            tcTab.Controls.Item(0).Visible = False
            tcTab.Controls.Item(1).Visible = False
            tcTab.Controls.Item(2).Visible = False
            Exit Sub
        End If

        If blnReportingTo Or blnHOD Or blnRequestBy Or blnOnBehalfBy Then
            If txtRequestItemStatus IsNot Nothing Then
                If txtRequestItemStatus.Value = GeneralManager.GetRequestStatusNew Then Exit Sub
                Dim blnITReviewed As Boolean = False
                Dim blnHRReviewed As Boolean = False
                Dim blnCorpSecReviewed As Boolean = False

                If RequestItemManager.GetRequestItemRemark(txtRequestSysNo.Value, GeneralManager.GetItemProviderITCode, objMessage) IsNot Nothing Then
                    If RequestItemManager.GetRequestItemRemark(txtRequestSysNo.Value, GeneralManager.GetItemProviderITCode, objMessage).Provider_Review_Status =
                        GeneralManager.GetItemProviderReviewStatusReviewed Then
                        blnITReviewed = True
                        'tcTab.Controls.Item(0).Visible = False
                    End If
                    If RequestItemManager.GetRequestItemRemark(txtRequestSysNo.Value, GeneralManager.GetItemProviderHRCode, objMessage).Provider_Review_Status =
                        GeneralManager.GetItemProviderReviewStatusReviewed Then
                        blnHRReviewed = True
                        'tcTab.Controls.Item(1).Visible = False
                    End If
                    If RequestItemManager.GetRequestItemRemark(txtRequestSysNo.Value, GeneralManager.GetItemProviderCorporateSecretaryCode, objMessage).Provider_Review_Status =
                          GeneralManager.GetItemProviderReviewStatusReviewed Then
                        blnCorpSecReviewed = True
                        'tcTab.Controls.Item(2).Visible = False
                    End If
                    'If RequestItemManager.GetRequestItemRemark(txtRequestSysNo.Value, GeneralManager.GetItemProviderITCode, objMessage).Provider_Review_Status = _
                    '    GeneralManager.GetItemProviderReviewStatusReviewed _
                    '    And RequestItemManager.GetRequestItemRemark(txtRequestSysNo.Value, GeneralManager.GetItemProviderHRCode, objMessage).Provider_Review_Status = _
                    '    GeneralManager.GetItemProviderReviewStatusReviewed _
                    '    And RequestItemManager.GetRequestItemRemark(txtRequestSysNo.Value, GeneralManager.GetItemProviderCorporateSecretaryCode, objMessage).Provider_Review_Status = _
                    '    GeneralManager.GetItemProviderReviewStatusReviewed Then

                    '  tcTab.Controls.Item(0).Visible = True
                    '  tcTab.Controls.Item(1).Visible = True
                    '  tcTab.Controls.Item(2).Visible = True

                    'End If

                    tcTab.Tabs(0).Visible = Not blnITReviewed
                    tcTab.Tabs(1).Visible = Not blnHRReviewed
                    tcTab.Tabs(2).Visible = Not blnCorpSecReviewed

                    If blnITReviewed And blnHRReviewed And blnCorpSecReviewed Then
                        tcTab.Tabs(0).Visible = True
                        tcTab.Tabs(1).Visible = True
                        tcTab.Tabs(2).Visible = True
                    End If

                End If
            Else
                Exit Sub
            End If
        Else
            If UserManager.GetUserGroup(UserID, GeneralManager.GetGroupApprover, objMessage) IsNot Nothing And txtEmployeeID.Text <> "" And frmRequestItem.CurrentMode = FormViewMode.Edit Then

                If RequestItemManager.GetRequestItemDetailsForNotification(txtRequestSysNo.Value, GeneralManager.GetItemProviderITCode, objMessage).Count < 1 Then
                    tcTab.Controls.Item(0).Visible = False
                End If
                If RequestItemManager.GetRequestItemDetailsForNotification(txtRequestSysNo.Value, GeneralManager.GetItemProviderHRCode, objMessage).Count < 1 Then
                    tcTab.Controls.Item(1).Visible = False
                End If
                If RequestItemManager.GetRequestItemDetailsForNotification(txtRequestSysNo.Value, GeneralManager.GetItemProviderCorporateSecretaryCode, objMessage).Count < 1 Then
                    tcTab.Controls.Item(2).Visible = False
                End If


            ElseIf UserManager.GetUserGroup(UserID, GeneralManager.GetGroupAllModules, objMessage) Is Nothing And
               UserManager.GetUserGroup(UserID, GeneralManager.GetGroupLimitedAdmin, objMessage) Is Nothing And
               UserManager.GetUserGroup(UserID, GeneralManager.GetGroupRequesterCommon, objMessage) Is Nothing And
               UserManager.GetUserGroup(UserID, GeneralManager.GetGroupViewAllRequest, objMessage) Is Nothing Then



                If UserManager.GetUserItemProvider(UserID, GeneralManager.GetItemProviderITCode) Is Nothing And
                   UserManager.GetUserGroup(UserID, GeneralManager.GetGroupItemReviewerIT, objMessage) Is Nothing Then
                    tcTab.Controls.Item(0).Visible = False
                    'Call HideButtons()
                Else
                    txtItemProvider.Value = GeneralManager.GetItemProviderITCode
                End If
                If UserManager.GetUserItemProvider(UserID, GeneralManager.GetItemProviderHRCode) Is Nothing And
                   UserManager.GetUserGroup(UserID, GeneralManager.GetGroupItemReviewerHR, objMessage) Is Nothing And
                   UserManager.GetUserGroup(UserID, GeneralManager.GetGroupRequesterHR, objMessage) Is Nothing Then
                    tcTab.Controls.Item(1).Visible = False
                    'Call HideButtons()
                Else
                    txtItemProvider.Value = GeneralManager.GetItemProviderHRCode
                End If
                If UserManager.GetUserItemProvider(UserID, GeneralManager.GetItemProviderCorporateSecretaryCode) Is Nothing And
                   UserManager.GetUserGroup(UserID, GeneralManager.GetGroupItemReviewerCS, objMessage) Is Nothing And
                   UserManager.GetUserGroup(UserID, GeneralManager.GetGroupRequesterCS, objMessage) Is Nothing Then
                    tcTab.Controls.Item(2).Visible = False
                    'Call HideButtons()
                Else
                    txtItemProvider.Value = GeneralManager.GetItemProviderCorporateSecretaryCode
                End If

                ' UserManager.GetUserGroup(UserID, GeneralManager.GetGroupRequester, objMessage) Is Nothing And _

                'If UserManager.GetUserGroup(UserID, GeneralManager.GetGroupRequesterCS, objMessage) Is Nothing And _
                '         UserManager.GetUserGroup(UserID, GeneralManager.GetGroupRequesterHR, objMessage) Is Nothing Then

                '  Call HideButtons()

                '  If UserManager.GetUserItemProvider(UserID, GeneralManager.GetItemProviderITCode) Is Nothing Then
                '    tcTab.Controls.Item(0).Visible = False
                '  Else
                '    txtItemProvider.Value = GeneralManager.GetItemProviderITCode
                '  End If
                '  If UserManager.GetUserItemProvider(UserID, GeneralManager.GetItemProviderHRCode) Is Nothing Then
                '    tcTab.Controls.Item(1).Visible = False
                '  Else
                '    txtItemProvider.Value = GeneralManager.GetItemProviderHRCode
                '  End If
                '  If UserManager.GetUserItemProvider(UserID, GeneralManager.GetItemProviderCorporateSecretaryCode) Is Nothing Then
                '    tcTab.Controls.Item(2).Visible = False
                '  Else
                '    txtItemProvider.Value = GeneralManager.GetItemProviderCorporateSecretaryCode
                '  End If

                'ElseIf UserManager.GetUserGroup(UserID, GeneralManager.GetGroupRequesterCS, objMessage) IsNot Nothing And _
                '       UserManager.GetUserGroup(UserID, GeneralManager.GetGroupRequesterHR, objMessage) Is Nothing Then
                '  Call HideButtons()

                '  If UserManager.GetUserItemProvider(UserID, GeneralManager.GetItemProviderITCode) Is Nothing Then
                '    tcTab.Controls.Item(0).Visible = False
                '  Else
                '    txtItemProvider.Value = GeneralManager.GetItemProviderITCode
                '  End If
                '  If UserManager.GetUserItemProvider(UserID, GeneralManager.GetItemProviderHRCode) Is Nothing Then
                '    tcTab.Controls.Item(1).Visible = False
                '  Else
                '    txtItemProvider.Value = GeneralManager.GetItemProviderHRCode
                '  End If
                'ElseIf UserManager.GetUserGroup(UserID, GeneralManager.GetGroupRequesterCS, objMessage) Is Nothing And _
                '     UserManager.GetUserGroup(UserID, GeneralManager.GetGroupRequesterHR, objMessage) IsNot Nothing Then

                '  If UserManager.GetUserItemProvider(UserID, GeneralManager.GetItemProviderITCode) Is Nothing Then
                '    tcTab.Controls.Item(0).Visible = False
                '  Else
                '    txtItemProvider.Value = GeneralManager.GetItemProviderITCode
                '  End If
                '  If UserManager.GetUserItemProvider(UserID, GeneralManager.GetItemProviderCorporateSecretaryCode) Is Nothing Then
                '    tcTab.Controls.Item(2).Visible = False
                '  Else
                '    txtItemProvider.Value = GeneralManager.GetItemProviderCorporateSecretaryCode
                '  End If
                'End If

            End If
        End If

        If tcTab.Controls.Item(0).Visible = True Then
            tcTab.ActiveTabIndex = 0
        ElseIf tcTab.Controls.Item(1).Visible = True Then
            tcTab.ActiveTabIndex = 1
        ElseIf tcTab.Controls.Item(2).Visible = True Then
            tcTab.ActiveTabIndex = 2
        End If

        If frmRequestItem.CurrentMode = FormViewMode.Insert Then Return

        If tcTab.Controls.Item(0).Visible = False And tcTab.Controls.Item(1).Visible = False And tcTab.Controls.Item(2).Visible = False Then
            GeneralManager.RedirectToErrorPage()
        End If
    End Sub

    Protected Sub UpdateRequestRemark(ByVal rStrRequestSysNo As String, ByVal rStrProviderCode As String, ByVal rStrRemark As String, ByVal rStrComment As String, ByVal rStrReviewStatus As String, rStrRequestAction As String)

        Dim objMessageAction As MessageObject = Nothing
        Dim objApprovalAction As Approval = New Approval
        objApprovalAction.Request_ID = rStrRequestSysNo
        objApprovalAction.Company_Code = GeneralManager.GetCurrentCompanyCode
        objApprovalAction.Action_Remarks = rStrComment
        objApprovalAction.Action_By = GeneralManager.GetCurrentUserID
        objApprovalAction.Action_Description = rStrRequestAction
        'If rStrRequestAction <> "" Then objMessageAction = ApprovalManager.InsertRequestAction(objApprovalAction)
        Dim lstRequestRemark As New List(Of RequestItem)
        Dim objRequestRemarks As RequestItem = New RequestItem
        Dim objMessage As MessageObject = New MessageObject
        Dim txtEmployeeID As TextBox = CType(frmRequestItem.FindControl("txtEmployeeID"), TextBox)
        Dim txtEmployeeName As TextBox = CType(frmRequestItem.FindControl("txtEmployeeName"), TextBox)
        Dim txtRequestItemStatus As HiddenField = CType(frmRequestItem.FindControl("txtRequestItemStatus"), HiddenField)

        objRequestRemarks.Request_SysNo = rStrRequestSysNo
        objRequestRemarks.Provider_Code = rStrProviderCode
        objRequestRemarks.Remark = rStrRemark
        objRequestRemarks.Provider_Comment = rStrComment
        objRequestRemarks.Action = "UPDATE"
        objRequestRemarks.Provider_Review_Status = rStrReviewStatus
        If rStrReviewStatus = GeneralManager.GetItemProviderReviewStatusPending Then
            objRequestRemarks.Request_Status = txtRequestItemStatus.Value
            objRequestRemarks.Provider_Review_By = Nothing
            objRequestRemarks.Provider_Review_Date = Nothing
        Else
            objRequestRemarks.Provider_Review_By = GeneralManager.GetCurrentUserID
            objRequestRemarks.Provider_Review_Date = Format(Date.Now, GeneralManager.GetDateTimeSaveFormatConfig)
        End If
        lstRequestRemark.Add(objRequestRemarks)
        objMessage = RequestItemManager.InsertUpdateRequestItemRemarks(lstRequestRemark, txtEmployeeID.Text, txtEmployeeName.Text, objApprovalAction)
    End Sub


    ''' Item Provider Review 

    Protected Sub ITProviderReview()
        Dim txtRequestSysNo As HiddenField = CType(frmRequestItem.FindControl("txtRequestSysNo"), HiddenField)
        Dim txtRequestBy As HiddenField = CType(frmRequestItem.FindControl("txtRequestBy"), HiddenField)
        Dim lstSearchRequestCategory As DropDownList = CType(frmRequestItem.FindControl("lstSearchRequestCategory"), DropDownList)

        UpdateRequestRemark(txtRequestSysNo.Value, GeneralManager.GetItemProviderITCode, txtITRemarksEdit.Text, txtITProviderComment.Text, GeneralManager.GetItemProviderReviewStatusReviewed, GeneralManager.GetItemProviderITApprove) 'Resources.Caption.ItemProviderITApprove

        Dim objMessage As MessageObject = Nothing
        If RequestItemManager.GetRequestItemRemarks(txtRequestSysNo.Value, GeneralManager.GetItemProviderReviewStatusReviewed, objMessage).Count =
            MasterManager.GetMasters(Nothing, Nothing, GeneralManager.GetStatusActive, "SYSITEMPROVIDER", objMessage, Nothing).Count Then

            Dim objRequestItem As RequestItem = New RequestItem()
            objRequestItem.Request_SysNo = txtRequestSysNo.Value
            objRequestItem.Company_Code = GeneralManager.GetCurrentCompanyCode
            objRequestItem.Previous_Status = GeneralManager.GetRequestStatusPendingItemProviderReview
            objRequestItem.Action = Resources.Caption.ItemProviderITApprove
            objRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval
            objRequestItem.LastUpdated_By = GeneralManager.GetCurrentUserID
            objRequestItem.Request_By = txtRequestBy.Value
            objRequestItem.Request_Category = lstSearchRequestCategory.SelectedValue
            RequestItemManager.UpdateRequestStatus(objRequestItem)


            'send email To HOD
            Dim txtEmployeeID As TextBox = CType(frmRequestItem.FindControl("txtEmployeeID"), TextBox)
            Dim txtEmployeeName As TextBox = CType(frmRequestItem.FindControl("txtEmployeeName"), TextBox)
            ApprovalManager.SendEmailItemApprovalMessageToHOD(txtRequestSysNo.Value, txtEmployeeID.Text, txtEmployeeName.Text)

        ElseIf RequestItemManager.GetRequestItemRemarks(txtRequestSysNo.Value, GeneralManager.GetItemProviderReviewStatusPending, objMessage).Count = 0 And
             RequestItemManager.GetRequestItemRemarks(txtRequestSysNo.Value, GeneralManager.GetItemProviderReviewStatusReject, objMessage).Count > 0 Then
            Dim objRequestItem As RequestItem = New RequestItem()
            objRequestItem.Request_SysNo = txtRequestSysNo.Value
            objRequestItem.Company_Code = GeneralManager.GetCurrentCompanyCode
            objRequestItem.Previous_Status = GeneralManager.GetRequestStatusPendingItemProviderReview
            objRequestItem.Action = Resources.Caption.ItemProviderITReject
            objRequestItem.Request_Status = GeneralManager.GetRequestStatusRejected
            objRequestItem.LastUpdated_By = GeneralManager.GetCurrentUserID
            objRequestItem.Request_By = txtRequestBy.Value
            objRequestItem.Request_Category = lstSearchRequestCategory.SelectedValue
            RequestItemManager.UpdateRequestStatus(objRequestItem)
            'email to Requester
            Dim txtEmployeeID As TextBox = CType(frmRequestItem.FindControl("txtEmployeeID"), TextBox)
            Dim txtEmployeeName As TextBox = CType(frmRequestItem.FindControl("txtEmployeeName"), TextBox)
            ItemProviderReviewManager.SendEmailItemReviewRejectedToRequester(txtRequestSysNo.Value, txtEmployeeID.Text, txtEmployeeName.Text)
        Else
            ReportManager.SaveItemApprovalForm(txtRequestSysNo.Value)
        End If

        btnLockModeRequestItem_Click()
    End Sub

    Protected Sub ITProviderReject()
        Dim txtRequestBy As HiddenField = CType(frmRequestItem.FindControl("txtRequestBy"), HiddenField)
        If txtITProviderComment.Text = "" Then
            ShowPopupMessage(Resources.Message.CommentRequired, "W")
        Else
            Dim objMessage As MessageObject = Nothing
            Dim txtRequestSysNo As HiddenField = CType(frmRequestItem.FindControl("txtRequestSysNo"), HiddenField)
            Dim lstSearchRequestCategory As DropDownList = CType(frmRequestItem.FindControl("lstSearchRequestCategory"), DropDownList)

            UpdateRequestRemark(txtRequestSysNo.Value, GeneralManager.GetItemProviderITCode, txtITRemarksEdit.Text, txtITProviderComment.Text, GeneralManager.GetItemProviderReviewStatusReject, GeneralManager.GetItemProviderITReject) 'Resources.Caption.ItemProviderITReject

            If RequestItemManager.GetRequestItemRemarks(txtRequestSysNo.Value, GeneralManager.GetItemProviderReviewStatusPending, objMessage).Count = 0 Then
                Dim objRequestItem As RequestItem = New RequestItem()
                objRequestItem.Request_SysNo = txtRequestSysNo.Value
                objRequestItem.Company_Code = GeneralManager.GetCurrentCompanyCode
                objRequestItem.Previous_Status = GeneralManager.GetRequestStatusPendingItemProviderReview
                objRequestItem.Action = Resources.Caption.ItemProviderITReject
                objRequestItem.Request_Status = GeneralManager.GetRequestStatusRejected
                objRequestItem.LastUpdated_By = GeneralManager.GetCurrentUserID
                objRequestItem.Request_By = txtRequestBy.Value
                objRequestItem.Request_Category = lstSearchRequestCategory.SelectedValue
                RequestItemManager.UpdateRequestStatus(objRequestItem)

                'email to Requester
                Dim txtEmployeeID As TextBox = CType(frmRequestItem.FindControl("txtEmployeeID"), TextBox)
                Dim txtEmployeeName As TextBox = CType(frmRequestItem.FindControl("txtEmployeeName"), TextBox)
                ItemProviderReviewManager.SendEmailItemReviewRejectedToRequester(txtRequestSysNo.Value, txtEmployeeID.Text, txtEmployeeName.Text)


            Else
                ReportManager.SaveItemApprovalForm(txtRequestSysNo.Value)
            End If
            btnLockModeRequestItem_Click()
        End If
    End Sub

    Protected Sub HRProviderReview()
        Dim txtRequestBy As HiddenField = CType(frmRequestItem.FindControl("txtRequestBy"), HiddenField)
        Dim txtRequestSysNo As HiddenField = CType(frmRequestItem.FindControl("txtRequestSysNo"), HiddenField)
        Dim lstSearchRequestCategory As DropDownList = CType(frmRequestItem.FindControl("lstSearchRequestCategory"), DropDownList)

        UpdateRequestRemark(txtRequestSysNo.Value, GeneralManager.GetItemProviderHRCode, txtHRRemarksEdit.Text, txtHRProviderComment.Text, GeneralManager.GetItemProviderReviewStatusReviewed, GeneralManager.GetItemProviderHRApprove) 'Resources.Caption.ItemProviderHRApprove

        Dim objMessage As MessageObject = Nothing
        If RequestItemManager.GetRequestItemRemarks(txtRequestSysNo.Value, GeneralManager.GetItemProviderReviewStatusReviewed, objMessage).Count =
            MasterManager.GetMasters(Nothing, Nothing, GeneralManager.GetStatusActive, "SYSITEMPROVIDER", objMessage, Nothing).Count Then

            Dim objRequestItem As RequestItem = New RequestItem()
            objRequestItem.Request_SysNo = txtRequestSysNo.Value
            objRequestItem.Company_Code = GeneralManager.GetCurrentCompanyCode
            objRequestItem.Previous_Status = GeneralManager.GetRequestStatusPendingItemProviderReview
            objRequestItem.Action = Resources.Caption.ItemProviderHRApprove
            objRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval
            objRequestItem.LastUpdated_By = GeneralManager.GetCurrentUserID
            objRequestItem.Request_By = txtRequestBy.Value
            objRequestItem.Request_Category = lstSearchRequestCategory.SelectedValue
            RequestItemManager.UpdateRequestStatus(objRequestItem)

            'send email To HOD
            Dim txtEmployeeID As TextBox = CType(frmRequestItem.FindControl("txtEmployeeID"), TextBox)
            Dim txtEmployeeName As TextBox = CType(frmRequestItem.FindControl("txtEmployeeName"), TextBox)
            ApprovalManager.SendEmailItemApprovalMessageToHOD(txtRequestSysNo.Value, txtEmployeeID.Text, txtEmployeeName.Text)

        ElseIf RequestItemManager.GetRequestItemRemarks(txtRequestSysNo.Value, GeneralManager.GetItemProviderReviewStatusPending, objMessage).Count = 0 And
             RequestItemManager.GetRequestItemRemarks(txtRequestSysNo.Value, GeneralManager.GetItemProviderReviewStatusReject, objMessage).Count > 0 Then
            Dim objRequestItem As RequestItem = New RequestItem()
            objRequestItem.Request_SysNo = txtRequestSysNo.Value
            objRequestItem.Company_Code = GeneralManager.GetCurrentCompanyCode
            objRequestItem.Previous_Status = GeneralManager.GetRequestStatusPendingItemProviderReview
            objRequestItem.Action = Resources.Caption.ItemProviderHRReject
            objRequestItem.Request_Status = GeneralManager.GetRequestStatusRejected
            objRequestItem.LastUpdated_By = GeneralManager.GetCurrentUserID
            objRequestItem.Request_By = txtRequestBy.Value
            RequestItemManager.UpdateRequestStatus(objRequestItem)
            'email to Requester
            Dim txtEmployeeID As TextBox = CType(frmRequestItem.FindControl("txtEmployeeID"), TextBox)
            Dim txtEmployeeName As TextBox = CType(frmRequestItem.FindControl("txtEmployeeName"), TextBox)
            ItemProviderReviewManager.SendEmailItemReviewRejectedToRequester(txtRequestSysNo.Value, txtEmployeeID.Text, txtEmployeeName.Text)
        Else
            ReportManager.SaveItemApprovalForm(txtRequestSysNo.Value)
        End If

        btnLockModeRequestItem_Click()
    End Sub

    Protected Sub HRProviderReject()
        Dim txtRequestBy As HiddenField = CType(frmRequestItem.FindControl("txtRequestBy"), HiddenField)
        Dim objMessage As MessageObject = Nothing
        Dim txtRequestSysNo As HiddenField = CType(frmRequestItem.FindControl("txtRequestSysNo"), HiddenField)
        Dim lstSearchRequestCategory As DropDownList = CType(frmRequestItem.FindControl("lstSearchRequestCategory"), DropDownList)

        UpdateRequestRemark(txtRequestSysNo.Value, GeneralManager.GetItemProviderHRCode, txtHRRemarksEdit.Text, txtHRProviderComment.Text, GeneralManager.GetItemProviderReviewStatusReject, GeneralManager.GetItemProviderHRReject) 'Resources.Caption.ItemProviderHRReject

        If RequestItemManager.GetRequestItemRemarks(txtRequestSysNo.Value, GeneralManager.GetItemProviderReviewStatusPending, objMessage).Count = 0 Then
            Dim objRequestItem As RequestItem = New RequestItem()
            objRequestItem.Request_SysNo = txtRequestSysNo.Value
            objRequestItem.Company_Code = GeneralManager.GetCurrentCompanyCode
            objRequestItem.Previous_Status = GeneralManager.GetRequestStatusPendingItemProviderReview

            objRequestItem.Action = Resources.Caption.ItemProviderHRReject
            objRequestItem.Request_Status = GeneralManager.GetRequestStatusRejected
            objRequestItem.LastUpdated_By = GeneralManager.GetCurrentUserID
            objRequestItem.Request_By = txtRequestBy.Value
            objRequestItem.Request_Category = lstSearchRequestCategory.SelectedValue
            RequestItemManager.UpdateRequestStatus(objRequestItem)
            'email to Requester
            Dim txtEmployeeID As TextBox = CType(frmRequestItem.FindControl("txtEmployeeID"), TextBox)
            Dim txtEmployeeName As TextBox = CType(frmRequestItem.FindControl("txtEmployeeName"), TextBox)
            ItemProviderReviewManager.SendEmailItemReviewRejectedToRequester(txtRequestSysNo.Value, txtEmployeeID.Text, txtEmployeeName.Text)
        Else
            ReportManager.SaveItemApprovalForm(txtRequestSysNo.Value)
        End If
        btnLockModeRequestItem_Click()

    End Sub

    Protected Sub CSProviderReview()
        Dim txtRequestBy As HiddenField = CType(frmRequestItem.FindControl("txtRequestBy"), HiddenField)
        Dim lstSearchRequestCategory As DropDownList = CType(frmRequestItem.FindControl("lstSearchRequestCategory"), DropDownList)

        Dim txtRequestSysNo As HiddenField = CType(frmRequestItem.FindControl("txtRequestSysNo"), HiddenField)
        UpdateRequestRemark(txtRequestSysNo.Value, GeneralManager.GetItemProviderCorporateSecretaryCode, txtCSRemarksEdit.Text, txtCSProviderComment.Text, GeneralManager.GetItemProviderReviewStatusReviewed, GeneralManager.GetItemProviderCSApprove) 'Resources.Caption.ItemProviderCSApprove


        Dim objMessage As MessageObject = Nothing
        If RequestItemManager.GetRequestItemRemarks(txtRequestSysNo.Value, GeneralManager.GetItemProviderReviewStatusReviewed, objMessage).Count =
            MasterManager.GetMasters(Nothing, Nothing, GeneralManager.GetStatusActive, "SYSITEMPROVIDER", objMessage, Nothing).Count Then

            Dim objRequestItem As RequestItem = New RequestItem()
            objRequestItem.Request_SysNo = txtRequestSysNo.Value
            objRequestItem.Company_Code = GeneralManager.GetCurrentCompanyCode
            objRequestItem.Previous_Status = GeneralManager.GetRequestStatusPendingItemProviderReview
            objRequestItem.Action = Resources.Caption.ItemProviderCSApprove
            objRequestItem.Request_Status = GeneralManager.GetRequestStatusPendingHODApproval
            objRequestItem.LastUpdated_By = GeneralManager.GetCurrentUserID
            objRequestItem.Request_By = txtRequestBy.Value
            objRequestItem.Request_Category = lstSearchRequestCategory.SelectedValue
            RequestItemManager.UpdateRequestStatus(objRequestItem)

            'send email To HOD
            Dim txtEmployeeID As TextBox = CType(frmRequestItem.FindControl("txtEmployeeID"), TextBox)
            Dim txtEmployeeName As TextBox = CType(frmRequestItem.FindControl("txtEmployeeName"), TextBox)
            ApprovalManager.SendEmailItemApprovalMessageToHOD(txtRequestSysNo.Value, txtEmployeeID.Text, txtEmployeeName.Text)

        ElseIf RequestItemManager.GetRequestItemRemarks(txtRequestSysNo.Value, GeneralManager.GetItemProviderReviewStatusPending, objMessage).Count = 0 And
              RequestItemManager.GetRequestItemRemarks(txtRequestSysNo.Value, GeneralManager.GetItemProviderReviewStatusReject, objMessage).Count > 0 Then
            Dim objRequestItem As RequestItem = New RequestItem()
            objRequestItem.Request_SysNo = txtRequestSysNo.Value
            objRequestItem.Company_Code = GeneralManager.GetCurrentCompanyCode
            objRequestItem.Previous_Status = GeneralManager.GetRequestStatusPendingItemProviderReview
            objRequestItem.Action = Resources.Caption.ItemProviderCSReject
            objRequestItem.Request_Status = GeneralManager.GetRequestStatusRejected
            objRequestItem.LastUpdated_By = GeneralManager.GetCurrentUserID
            objRequestItem.Request_By = txtRequestBy.Value
            RequestItemManager.UpdateRequestStatus(objRequestItem)
            'email to Requester
            Dim txtEmployeeID As TextBox = CType(frmRequestItem.FindControl("txtEmployeeID"), TextBox)
            Dim txtEmployeeName As TextBox = CType(frmRequestItem.FindControl("txtEmployeeName"), TextBox)
            ItemProviderReviewManager.SendEmailItemReviewRejectedToRequester(txtRequestSysNo.Value, txtEmployeeID.Text, txtEmployeeName.Text)
        Else
            ReportManager.SaveItemApprovalForm(txtRequestSysNo.Value)
        End If

        btnLockModeRequestItem_Click()
    End Sub

    Protected Sub CSProviderReject()
        Dim txtRequestBy As HiddenField = CType(frmRequestItem.FindControl("txtRequestBy"), HiddenField)
        Dim lstSearchRequestCategory As DropDownList = CType(frmRequestItem.FindControl("lstSearchRequestCategory"), DropDownList)

        Dim objMessage As MessageObject = Nothing
        Dim txtRequestSysNo As HiddenField = CType(frmRequestItem.FindControl("txtRequestSysNo"), HiddenField)
        UpdateRequestRemark(txtRequestSysNo.Value, GeneralManager.GetItemProviderCorporateSecretaryCode, txtCSRemarksEdit.Text, txtCSProviderComment.Text, GeneralManager.GetItemProviderReviewStatusReject, GeneralManager.GetItemProviderCSReject) 'Resources.Caption.ItemProviderCSReject

        If RequestItemManager.GetRequestItemRemarks(txtRequestSysNo.Value, GeneralManager.GetItemProviderReviewStatusPending, objMessage).Count = 0 Then
            Dim objRequestItem As RequestItem = New RequestItem()
            objRequestItem.Request_SysNo = txtRequestSysNo.Value
            objRequestItem.Company_Code = GeneralManager.GetCurrentCompanyCode
            objRequestItem.Previous_Status = GeneralManager.GetRequestStatusPendingItemProviderReview
            objRequestItem.Action = Resources.Caption.ItemProviderCSReject
            objRequestItem.Request_Status = GeneralManager.GetRequestStatusRejected
            objRequestItem.LastUpdated_By = GeneralManager.GetCurrentUserID
            objRequestItem.Request_By = txtRequestBy.Value
            objRequestItem.Request_Category = lstSearchRequestCategory.SelectedValue
            RequestItemManager.UpdateRequestStatus(objRequestItem)
            'email to Requester
            Dim txtEmployeeID As TextBox = CType(frmRequestItem.FindControl("txtEmployeeID"), TextBox)
            Dim txtEmployeeName As TextBox = CType(frmRequestItem.FindControl("txtEmployeeName"), TextBox)
            ItemProviderReviewManager.SendEmailItemReviewRejectedToRequester(txtRequestSysNo.Value, txtEmployeeID.Text, txtEmployeeName.Text)
        Else
            ReportManager.SaveItemApprovalForm(txtRequestSysNo.Value)
        End If
        btnLockModeRequestItem_Click()

    End Sub
    '''end  Item Provider Review 

#End Region

#Region "Other Events"

    Protected Sub txtSelectedUserID_OnValueChanged()

        Dim gppUser As TextBoxPopup = CType(frmRequestItem.FindControl("gppUser"), TextBoxPopup)
        Dim txtEmployeeID As TextBox = CType(frmRequestItem.FindControl("txtEmployeeID"), TextBox)
        Dim txtSelectedUserID As HiddenField = CType(frmRequestItem.FindControl("txtSelectedUserID"), HiddenField)
        Dim objMessage As MessageObject = New MessageObject


        If Request.QueryString("eid") Is Nothing Then
            Response.Redirect("RequestItemEntry.aspx?eid=" & txtSelectedUserID.Value)
        ElseIf Request.QueryString("eid") <> txtSelectedUserID.Value Then
            Response.Redirect("RequestItemEntry.aspx?eid=" & txtSelectedUserID.Value)
        End If

        Dim txtEmployeeName As TextBox = CType(frmRequestItem.FindControl("txtEmployeeName"), TextBox)
        Dim txtCompanyName As TextBox = CType(frmRequestItem.FindControl("txtCompanyName"), TextBox)
        Dim txtDepartmentName As TextBox = CType(frmRequestItem.FindControl("txtDepartmentName"), TextBox)
        Dim txtReportingToName As TextBox = CType(frmRequestItem.FindControl("txtReportingToName"), TextBox)
        Dim txtHODName As TextBox = CType(frmRequestItem.FindControl("txtHODName"), TextBox)
        Dim txtEmailAccount As TextBox = CType(frmRequestItem.FindControl("txtEmailAccount"), TextBox)

        txtEmployeeID.Text = txtSelectedUserID.Value
        bindEmployee(txtEmployeeID.Text)
        'objEmployee = EmployeeManager.GetEmployee(txtEmployeeID.Text, objMessage)
        Dim lstEmployeeEmail As List(Of Employee) = EmployeeManager.GetEmployeeEmails(txtEmployeeID.Text, objMessage, "")
        Dim lstEmployee As DropDownList = CType(frmRequestItem.FindControl("lstEmployee"), DropDownList)

        txtEmployeeName.Text = objEmployee.Employee_Name
        txtCompanyName.Text = objEmployee.OrgStruct_Short_Name
        txtDepartmentName.Text = objEmployee.Department_Desc
        txtReportingToName.Text = objEmployee.ReportingTo_Name
        txtHODName.Text = objEmployee.HOD_Name
        If lstEmployeeEmail.Count > 0 Then
            txtEmailAccount.Text = lstEmployeeEmail.Item(0).Email
        End If

        If txtSelectedUserID.Value <> lstEmployee.SelectedValue Then
            lstEmployee.SelectedValue = txtSelectedUserID.Value
        End If
        SetDisplayedScreen()

    End Sub

    Protected Sub gvwExistingBankToken_PageIndexChanged()
        Dim udpExistingBankToken As UpdatePanel = CType(frmRequestItem.FindControl("udpExistingBankToken"), UpdatePanel)
        If udpExistingBankToken IsNot Nothing Then udpExistingBankToken.Update()
    End Sub

    Protected Sub gvwExistingBankToken_PageIndexChanging(sender As Object, e As GridViewPageEventArgs)
        Dim gvwExistingBankToken As GridView = CType(sender, GridView)

        Dim lstExistingBankToken As List(Of RequestItem)
        lstExistingBankToken = ViewState("BankTokenGroupExisting")

        If lstExistingBankToken Is Nothing Then lstExistingBankToken = New List(Of RequestItem)
        gvwExistingBankToken.DataSource = lstExistingBankToken
        gvwExistingBankToken.PageIndex = e.NewPageIndex
        gvwExistingBankToken.DataBind()
        gvwExistingBankToken.PageIndex = e.NewPageIndex

    End Sub

    Protected Sub gvwApproval_RowDataBound(sender As Object, e As GridViewRowEventArgs)
        If e.Row.RowType = DataControlRowType.Header Then
            e.Row.Cells(0).Text = Resources.Caption.RequestRefNo
            e.Row.Cells(1).Text = Resources.Caption.RequestDate
            e.Row.Cells(2).Text = Resources.Caption.ItemType
            e.Row.Cells(3).Text = Resources.Caption.Status
            e.Row.Cells(4).Text = Resources.Caption.Modify
        ElseIf e.Row.RowType = DataControlRowType.DataRow Then
            Dim btnView As HyperLink = CType(e.Row.FindControl("btnView"), HyperLink)
            If btnView IsNot Nothing Then btnView.Text = Resources.Caption.ButtonModify
        End If
    End Sub

    Protected Sub Item_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) 'Handles gvwCSLeft.RowDataBound, gvwCSRight.RowDataBound, gvwHRLeft.RowDataBound, gvwHRRight.RowDataBound, gvwITLeft.RowDataBound, gvwITRight.RowDataBound
        If e.Row.RowType = DataControlRowType.Header Then
            Dim gvwItemDetails As GridView = CType(e.Row.Cells(0).FindControl("gvwItemDetails"), GridView)
            If gvwItemDetails IsNot Nothing Then
                gvwItemDetails.Columns(2).HeaderText = ""
                gvwItemDetails.Columns(3).HeaderText = Resources.Caption.Item
                gvwItemDetails.Columns(4).HeaderText = Resources.Caption.Quantity
                gvwItemDetails.Columns(5).HeaderText = Resources.Caption.Remarks
            End If
        ElseIf e.Row.RowType = DataControlRowType.DataRow Then
            Dim txtEmployeeID As TextBox = CType(frmRequestItem.FindControl("txtEmployeeID"), TextBox)
            Dim txtItemProviderCode As HiddenField = CType(e.Row.Cells(0).FindControl("txtItemProviderCode"), HiddenField)
            Dim txtItemCategoryCode As HiddenField = CType(e.Row.Cells(0).FindControl("txtItemCategoryCode"), HiddenField)
            Dim txtItemColumnCode As HiddenField = CType(e.Row.Cells(0).FindControl("txtItemColumnCode"), HiddenField)
            Dim txtControlTypeCode As HiddenField = CType(e.Row.Cells(0).FindControl("txtControlTypeCode"), HiddenField)
            Dim txtItemFormCode As HiddenField = CType(e.Row.Cells(0).FindControl("txtItemFormCode"), HiddenField)
            Dim btnAddRow As Button = CType(e.Row.Cells(0).FindControl("btnAddRow"), Button)
            Dim gvwItemDetails As GridView = CType(e.Row.Cells(0).FindControl("gvwItemDetails"), GridView)
            Dim gvwCustom As GridView = CType(e.Row.Cells(0).FindControl("gvwCustom"), GridView)
            Dim btnLockModeRequestItem As Button = CType(frmRequestItem.FindControl("btnLockModeRequestItem"), Button)
            Dim txtRequestItemStatus As HiddenField = CType(frmRequestItem.FindControl("txtRequestItemStatus"), HiddenField)

            btnAddRow.Text = Resources.Caption.ButtonAddNew

            dtsRequestItemDetail.SelectParameters().Item("rStrItemProviderCode").DefaultValue = txtItemProviderCode.Value
            dtsRequestItemDetail.SelectParameters().Item("rStrItemColumnCode").DefaultValue = txtItemColumnCode.Value
            If txtControlTypeCode.Value = GeneralManager.GetItemControlDropdown Then
                dtsRequestItemDetail.SelectParameters().Item("rStrItemCategoryCode").DefaultValue = txtItemCategoryCode.Value & "xxx"
            Else
                dtsRequestItemDetail.SelectParameters().Item("rStrItemCategoryCode").DefaultValue = txtItemCategoryCode.Value
            End If
            If txtRequestItemStatus IsNot Nothing Then
                If (txtRequestItemStatus.Value = GeneralManager.GetRequestStatusPendingItemProviderReview) Then
                    gvwItemDetails.Enabled = False
                    If gvwCustom IsNot Nothing Then
                        gvwCustom.Enabled = False
                    End If
                End If
            End If

            gvwItemDetails.DataSource = dtsRequestItemDetail
            gvwItemDetails.DataBind()
            'gvwItemDetails.Columns(2).HeaderText = Resources.Caption.Action
            gvwItemDetails.Columns(2).HeaderText = ""
            gvwItemDetails.Columns(3).HeaderText = Resources.Caption.Item
            gvwItemDetails.Columns(4).HeaderText = Resources.Caption.Quantity
            gvwItemDetails.Columns(5).HeaderText = Resources.Caption.Remarks

            If txtControlTypeCode.Value = GeneralManager.GetItemControlDropdown Then
                gvwItemDetails.Columns(1).Visible = True
                gvwItemDetails.Columns(6).Visible = True
                If (txtRequestItemStatus IsNot Nothing) Then
                    If (txtRequestItemStatus.Value <> GeneralManager.GetRequestStatusPendingItemProviderReview) Then btnAddRow.Visible = True
                Else
                    btnAddRow.Visible = True
                End If

                If (frmRequestItem.CurrentMode = FormViewMode.Edit) Then
                    If btnLockModeRequestItem.CommandArgument = "View" Then
                        btnAddRow.Enabled = True
                        btnAddRow.CssClass = "cssButton"
                    Else
                        btnAddRow.Enabled = False
                        btnAddRow.CssClass = "cssButtonDisabled"
                    End If
                End If
            ElseIf txtItemCategoryCode.Value.ToUpper = GeneralManager.getSubscriptionCategoryCode Then


                If Not (Request.QueryString("eid") Is Nothing) Then

                    Dim pnlSubscriptionRow As Panel = CType(e.Row.Cells(0).FindControl("pnlSubscriptionRow"), Panel)
                    Dim gvwSubscribedEdit As GridView = CType(pnlSubscriptionRow.FindControl("gvwSubscribedEdit"), GridView)
                    Dim gvwSubscriptionEdit As GridView = CType(pnlSubscriptionRow.FindControl("gvwSubscriptionEdit"), GridView)

                    Dim objMessage As MessageObject = New MessageObject

                    'call API

                    GetSubscriptionMaster(GeneralManager.getSubscriptionCategoryCode, objMessage)

                    If (objMessage.MsgBody = "") Then

                        GetSubscribed_List(gvwSubscribedEdit)
                        GetSubscription_Pending(gvwSubscriptionEdit)


                        If (txtRequestItemStatus IsNot Nothing) Then
                            If (txtRequestItemStatus.Value <> GeneralManager.GetRequestStatusPendingItemProviderReview) Then btnAddRow.Visible = True
                        Else
                            btnAddRow.Visible = True
                        End If

                        'gvwItemDetails.Columns(1).Visible = True
                        'gvwItemDetails.Columns(6).Visible = True



                        pnlSubscriptionRow.Visible = True

                        If (frmRequestItem.CurrentMode = FormViewMode.Edit) Then

                            If btnLockModeRequestItem.CommandArgument = "View" Then
                                btnAddRow.Enabled = True
                                btnAddRow.CssClass = "cssButton"
                            Else
                                btnAddRow.Enabled = False
                                btnAddRow.CssClass = "cssButtonDisabled"
                            End If


                        End If

                    Else

                        'Call ShowPopupMessage("Subscription Web Service unreachable", "W")

                    End If


                End If



            Else
                If gvwItemDetails.Rows.Count <= 0 Then 'hide category if no item
                    e.Row.Visible = False
                End If

                gvwItemDetails.Columns(0).Visible = True
                gvwItemDetails.Columns(3).Visible = True

                gvwItemDetails.Columns(5).Visible = True
                If txtItemFormCode.Value = GeneralManager.GetItemFormNonPhysical Then
                    gvwItemDetails.Columns(2).Visible = True
                Else
                    gvwItemDetails.Columns(4).Visible = True
                End If
            End If



            'For Each rowDetail As GridViewRow In gvwItemDetails.Rows
            '    Dim lstRequestCompany As DropDownList = CType(rowDetail.Cells(0).FindControl("lstRequestCompany"), DropDownList)
            '    Dim lstRequestBank As DropDownList = CType(rowDetail.Cells(0).FindControl("lstRequestBank"), DropDownList)
            '    Dim chkRequest As CheckBox = CType(rowDetail.Cells(0).FindControl("chkRequest"), CheckBox)
            '    Dim chkRevoke As CheckBox = CType(rowDetail.Cells(2).FindControl("chkRevoke"), CheckBox)
            '    Dim txtQuantity As TextBox = CType(rowDetail.Cells(4).FindControl("txtQuantity"), TextBox)
            '    Dim txtRemarks As TextBox = CType(rowDetail.Cells(4).FindControl("txtRemarks"), TextBox)
            '    Dim txtRequestItemAction As HiddenField = CType(rowDetail.Cells(0).FindControl("txtRequestItemAction"), HiddenField)
            '    Dim txtItemCode As HiddenField = CType(rowDetail.Cells(3).FindControl("txtItemCode"), HiddenField)
            '    Dim hdAttachement As HiddenField = CType(rowDetail.Cells(3).FindControl("hdAttachement"), HiddenField)
            '    Dim hdRemark_External As HiddenField = CType(rowDetail.Cells(3).FindControl("hdRemark_External"), HiddenField)
            '    Dim lblItemDesc As Label = CType(rowDetail.Cells(3).FindControl("lblItemDesc"), Label)
            '    Dim btnAttachmentView As LinkButton = CType(rowDetail.Cells(3).FindControl("btnAttachmentView"), LinkButton)

            '    Dim lblRequestAction As Label = CType(rowDetail.Cells(2).FindControl("lblRequestAction"), Label)

            '    If gvwItemDetails.Columns(0).Visible = True Then
            '        If txtRequestItemAction.Value = GeneralManager.GetRequestItemActionRequest Then
            '            chkRequest.Checked = True
            '            rowDetail.BackColor = Drawing.ColorTranslator.FromHtml("#fde783")
            '            chkRequest.Visible = True
            '            chkRevoke.Visible = False
            '            lblRequestAction.Text = "Request"
            '        ElseIf txtRequestItemAction.Value = GeneralManager.GetRequestItemActionRevoke Then
            '            chkRevoke.Checked = True
            '            rowDetail.BackColor = Drawing.ColorTranslator.FromHtml("#fde783")
            '            chkRevoke.Visible = True
            '            chkRequest.Visible = False
            '            lblRequestAction.Text = "Revoke"
            '        End If
            '    Else

            '    End If

            '    If hdRemark_External.Value <> "" Then
            '        lblItemDesc.ToolTip = hdRemark_External.Value & vbCrLf
            '    Else
            '        lblItemDesc.ToolTip = ""
            '    End If

            '    If hdAttachement.Value = "1" Then
            '        If txtItemCode.Value <> "" Then
            '            btnAttachmentView.Attributes.Add("OnClick", AttachmentPopupScript("download", txtItemCode.Value, 400, 500))
            '            btnAttachmentView.Visible = True
            '            btnAttachmentView.Text = " " & Resources.Caption.ButtonView & " "
            '        End If
            '    Else
            '        btnAttachmentView.Visible = False
            '    End If

            '    Dim lstHistory As List(Of RequestItem) = New List(Of RequestItem)
            '    Dim objMessage As MessageObject = New MessageObject

            '    'Dim objItem As Item = ItemManager.GetItem(txtItemCode.Value, objMessage)
            '    'If objItem IsNot Nothing Then
            '    '    If hdRemark_External.Value <> "" Then
            '    '        lblItemDesc.ToolTip = hdRemark_External.Value & vbCrLf
            '    '    Else
            '    '        lblItemDesc.ToolTip = ""
            '    '    End If
            '    '    btnAttachmentView.Visible = False
            '    '    If objItem.HasItemAttachment Then
            '    '        If objItem.Code <> "" Then
            '    '            btnAttachmentView.Attributes.Add("OnClick", AttachmentPopupScript("download", objItem.Code, 400, 500))
            '    '            btnAttachmentView.Visible = True
            '    '            btnAttachmentView.Text = " " & Resources.Caption.ButtonView & " "
            '    '        End If

            '    '    End If

            '    'End If

            '    'If objItem IsNot Nothing Then
            '    '    If objItem.System_Code <> "" Then
            '    '        'Check if the employee can has access for this apps based on department settings
            '    '        Dim objEmployee As Employee = New Employee
            '    '        objEmployee = EmployeeManager.GetEmployee(Request.QueryString("eid"), objMessage)
            '    '        If objEmployee IsNot Nothing Then
            '    '            Dim objSystemDept As SystemAccess = Nothing
            '    '            objSystemDept = SystemAccessManager.GetSystemDept(objItem.System_Code, objEmployee.OrgStruct_Code, objEmployee.Department_Code, objMessage)
            '    '            If objSystemDept Is Nothing Then
            '    '                chkRequest.Enabled = False
            '    '                chkRequest.Visible = False
            '    '                lblRequestAction.Visible = False
            '    '                'fransisca 2014-06-12, allow user to revoke
            '    '                If txtRequestItemAction.Value = GeneralManager.GetRequestItemActionRequest Then
            '    '                    chkRevoke.Enabled = False
            '    '                    chkRevoke.Visible = False
            '    '                    lblRequestAction.Text = "Request"
            '    '                End If

            '    '            End If
            '    '        End If
            '    '    End If

            '    'End If



            '    lstHistory = RequestItemManager.GetRequestItemDetailHistorys(Request.QueryString("eid"), txtItemCode.Value, objMessage, "")
            '    If lstHistory.Count > 0 Then
            '        lblItemDesc.ToolTip = lblItemDesc.ToolTip & "The following has been issued to staff:  " & vbCrLf
            '        lblItemDesc.CssClass = "cssLabelError"
            '        If txtItemFormCode.Value = GeneralManager.GetItemFormNonPhysical And chkRequest.Checked = False Then
            '            chkRequest.Enabled = False
            '            chkRequest.Visible = False
            '            chkRevoke.Visible = True
            '            lblRequestAction.Text = "Revoke"
            '        Else
            '            chkRevoke.Enabled = False
            '            chkRevoke.Visible = False
            '            lblRequestAction.Text = "Request"
            '        End If
            '    Else
            '        If txtItemFormCode.Value = GeneralManager.GetItemFormNonPhysical And chkRevoke.Checked = False Then
            '            chkRevoke.Enabled = False
            '            chkRevoke.Visible = False
            '            lblRequestAction.Text = "Request"
            '            'If txtItemCode.Value = GeneralManager.GetItemRCS Or txtItemCode.Value = GeneralManager.GetItemELeave Then
            '            '  If (frmRequestItem.DefaultMode = FormViewMode.Insert) Then
            '            '    Dim objEmployee As Employee = EmployeeManager.GetEmployee(txtEmployeeID.Text, objMessage)
            '            '    If objEmployee IsNot Nothing Then
            '            '      If objEmployee.PositionType_Code <> GeneralManager.GetTemporaryEmployeeCode Then chkRequest.Checked = True
            '            '    End If 
            '            '  End If 
            '            'End If
            '        End If
            '    End If
            '    For i = 0 To lstHistory.Count - 1
            '        lblItemDesc.ToolTip = lblItemDesc.ToolTip & vbCrLf & lstHistory(i).Quantity & " x " & lstHistory(i).Item_Desc & " on " & lstHistory(i).Effective_Date
            '    Next


            '    If chkRequest.Visible = True And chkRevoke.Visible = True Then
            '        If chkRequest.Checked = False And chkRevoke.Checked = False Then
            '            chkRequest.Visible = True
            '            chkRevoke.Visible = False
            '            lblRequestAction.Text = "Action"
            '        ElseIf chkRevoke.Checked = True Then
            '            chkRequest.Visible = False
            '            chkRevoke.Visible = True
            '            lblRequestAction.Text = "Revoke"
            '        Else
            '            chkRequest.Visible = True
            '            chkRevoke.Visible = False
            '            lblRequestAction.Text = "Action"
            '        End If

            '    End If
            'Next

            If gvwCustom IsNot Nothing Then

                If (frmRequestItem.CurrentMode = FormViewMode.Edit) Then
                    Dim objMessage As MessageObject = New MessageObject
                    Dim lstRequestItemCustom As List(Of RequestItem) = New List(Of RequestItem)
                    Dim objRequestItemCustom As RequestItem = New RequestItem

                    If txtItemProviderCode.Value = GeneralManager.GetItemProviderCorporateSecretaryCode And txtItemCategoryCode.Value = GeneralManager.GetItemCategoryBankToken Then
                        lstRequestItemCustom = RequestItemManager.GetRequestItemDetails(Request.QueryString("id"), GeneralManager.GetItemProviderCorporateSecretaryCode, GeneralManager.GetItemCategoryBankToken, "", objMessage, "")
                    ElseIf txtItemProviderCode.Value = GeneralManager.GetItemProviderHRCode And txtItemCategoryCode.Value = ItemManager.Get_Key_Item_Category Then
                        lstRequestItemCustom = RequestItemManager.GetRequestItemDetails(Request.QueryString("id"), GeneralManager.GetItemProviderHRCode, ItemManager.Get_Key_Item_Category, "", objMessage, "")
                    End If

                    For i As Integer = lstRequestItemCustom.Count - 1 To 0 Step -1
                        objRequestItemCustom = lstRequestItemCustom(i)
                        If objRequestItemCustom.Quantity = 0 Then lstRequestItemCustom.RemoveAt(i)
                    Next

                    gvwCustom.DataSource = lstRequestItemCustom
                    gvwCustom.DataBind()
                End If

                For Each rowDetail In gvwCustom.Rows
                    Dim lblCustomDesc As Label = CType(rowDetail.Cells(1).FindControl("lblCustomDesc"), Label)
                    Dim txtCustomCode As HiddenField = CType(rowDetail.Cells(0).FindControl("txtCustomCode"), HiddenField)

                    Dim lstHistory As List(Of RequestItem) = New List(Of RequestItem)
                    Dim objMessage As MessageObject = New MessageObject
                    lstHistory = RequestItemManager.GetRequestItemDetailHistorys(Request.QueryString("eid"), txtCustomCode.Value, objMessage, "")
                    If lstHistory.Count > 0 Then
                        lblCustomDesc.CssClass = "cssLabelError"
                        lblCustomDesc.ToolTip = lblCustomDesc.ToolTip & "The following has been issued to staff:  " & vbCrLf

                        For i = 0 To lstHistory.Count - 1
                            lblCustomDesc.ToolTip = lblCustomDesc.ToolTip & vbCrLf & lstHistory(i).Quantity & " x " & lstHistory(i).Item_Desc & " on " & lstHistory(i).Effective_Date
                        Next
                    End If
                    rowDetail.BackColor = Drawing.ColorTranslator.FromHtml("#fde783")
                Next


                'Dim blnRowDisplayed As Boolean = False
                'For Each rowDetail As GridViewRow In gvwItemDetails.Rows
                '  If rowDetail.Visible = True Then
                '    blnRowDisplayed = True
                '    Exit For
                '  End If
                'Next

                'If blnRowDisplayed = False Then e.Row.Visible = False

            End If

        End If
    End Sub


    Protected Sub Item_RowDataBound2(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) 'Handles gvwCSLeft.RowDataBound, gvwCSRight.RowDataBound, gvwHRLeft.RowDataBound, gvwHRRight.RowDataBound, gvwITLeft.RowDataBound, gvwITRight.RowDataBound
        If e.Row.RowType = DataControlRowType.Header Then
            Dim gvwItemDetails As GridView = CType(e.Row.Cells(0).FindControl("gvwItemDetails"), GridView)
            If gvwItemDetails IsNot Nothing Then
                gvwItemDetails.Columns(2).HeaderText = ""
                gvwItemDetails.Columns(3).HeaderText = Resources.Caption.Item
                gvwItemDetails.Columns(4).HeaderText = Resources.Caption.Quantity
                gvwItemDetails.Columns(5).HeaderText = Resources.Caption.Remarks
            End If
        ElseIf e.Row.RowType = DataControlRowType.DataRow Then
            Dim txtEmployeeID As TextBox = CType(frmRequestItem.FindControl("txtEmployeeID"), TextBox)
            Dim txtItemProviderCode As HiddenField = CType(e.Row.Cells(0).FindControl("txtItemProviderCode"), HiddenField)
            Dim txtItemCategoryCode As HiddenField = CType(e.Row.Cells(0).FindControl("txtItemCategoryCode"), HiddenField)
            Dim txtItemColumnCode As HiddenField = CType(e.Row.Cells(0).FindControl("txtItemColumnCode"), HiddenField)
            Dim txtControlTypeCode As HiddenField = CType(e.Row.Cells(0).FindControl("txtControlTypeCode"), HiddenField)
            Dim txtItemFormCode As HiddenField = CType(e.Row.Cells(0).FindControl("txtItemFormCode"), HiddenField)
            Dim btnAddRow As Button = CType(e.Row.Cells(0).FindControl("btnAddRow"), Button)
            Dim gvwItemDetails As GridView = CType(e.Row.Cells(0).FindControl("gvwItemDetails"), GridView)
            Dim gvwCustom As GridView = CType(e.Row.Cells(0).FindControl("gvwCustom"), GridView)
            Dim btnLockModeRequestItem As Button = CType(frmRequestItem.FindControl("btnLockModeRequestItem"), Button)
            Dim txtRequestItemStatus As HiddenField = CType(frmRequestItem.FindControl("txtRequestItemStatus"), HiddenField)

            btnAddRow.Text = Resources.Caption.ButtonAddNew

            dtsRequestItemDetail.SelectParameters().Item("rStrItemProviderCode").DefaultValue = txtItemProviderCode.Value
            dtsRequestItemDetail.SelectParameters().Item("rStrItemColumnCode").DefaultValue = txtItemColumnCode.Value
            If txtControlTypeCode.Value = GeneralManager.GetItemControlDropdown Then
                dtsRequestItemDetail.SelectParameters().Item("rStrItemCategoryCode").DefaultValue = txtItemCategoryCode.Value & "xxx"
            Else
                dtsRequestItemDetail.SelectParameters().Item("rStrItemCategoryCode").DefaultValue = txtItemCategoryCode.Value
            End If
            If txtRequestItemStatus IsNot Nothing Then
                If (txtRequestItemStatus.Value = GeneralManager.GetRequestStatusPendingItemProviderReview) Then
                    gvwItemDetails.Enabled = False
                    If gvwCustom IsNot Nothing Then
                        gvwCustom.Enabled = False
                    End If
                End If
            End If

            gvwItemDetails.DataSource = dtsRequestItemDetail
            gvwItemDetails.DataBind()
            'gvwItemDetails.Columns(2).HeaderText = Resources.Caption.Action
            gvwItemDetails.Columns(2).HeaderText = ""
            gvwItemDetails.Columns(3).HeaderText = Resources.Caption.Item
            gvwItemDetails.Columns(4).HeaderText = Resources.Caption.Quantity
            gvwItemDetails.Columns(5).HeaderText = Resources.Caption.Remarks

            If txtControlTypeCode.Value = GeneralManager.GetItemControlDropdown Then
                gvwItemDetails.Columns(1).Visible = True
                gvwItemDetails.Columns(6).Visible = True
                If (txtRequestItemStatus IsNot Nothing) Then
                    If (txtRequestItemStatus.Value <> GeneralManager.GetRequestStatusPendingItemProviderReview) Then btnAddRow.Visible = True
                Else
                    btnAddRow.Visible = True
                End If

                If (frmRequestItem.CurrentMode = FormViewMode.Edit) Then
                    If btnLockModeRequestItem.CommandArgument = "View" Then
                        btnAddRow.Enabled = True
                        btnAddRow.CssClass = "cssButton"
                    Else
                        btnAddRow.Enabled = False
                        btnAddRow.CssClass = "cssButtonDisabled"
                    End If
                End If
            Else
                If gvwItemDetails.Rows.Count <= 0 Then 'hide category if no item
                    e.Row.Visible = False
                End If

                gvwItemDetails.Columns(0).Visible = True
                gvwItemDetails.Columns(3).Visible = True

                gvwItemDetails.Columns(5).Visible = True
                If txtItemFormCode.Value = GeneralManager.GetItemFormNonPhysical Then
                    gvwItemDetails.Columns(2).Visible = True
                Else
                    gvwItemDetails.Columns(4).Visible = True
                End If
            End If

            For Each rowDetail As GridViewRow In gvwItemDetails.Rows
                Dim lstRequestCompany As DropDownList = CType(rowDetail.Cells(0).FindControl("lstRequestCompany"), DropDownList)
                Dim lstRequestBank As DropDownList = CType(rowDetail.Cells(0).FindControl("lstRequestBank"), DropDownList)
                Dim chkRequest As CheckBox = CType(rowDetail.Cells(0).FindControl("chkRequest"), CheckBox)
                Dim chkRevoke As CheckBox = CType(rowDetail.Cells(2).FindControl("chkRevoke"), CheckBox)
                Dim txtQuantity As TextBox = CType(rowDetail.Cells(4).FindControl("txtQuantity"), TextBox)
                Dim txtRemarks As TextBox = CType(rowDetail.Cells(4).FindControl("txtRemarks"), TextBox)
                Dim txtRequestItemAction As HiddenField = CType(rowDetail.Cells(0).FindControl("txtRequestItemAction"), HiddenField)
                Dim txtItemCode As HiddenField = CType(rowDetail.Cells(3).FindControl("txtItemCode"), HiddenField)
                Dim lblItemDesc As Label = CType(rowDetail.Cells(3).FindControl("lblItemDesc"), Label)
                Dim btnAttachmentView As ImageButton = CType(rowDetail.Cells(3).FindControl("btnAttachmentView"), ImageButton)

                Dim lblRequestAction As Label = CType(rowDetail.Cells(2).FindControl("lblRequestAction"), Label)

                If gvwItemDetails.Columns(0).Visible = True Then
                    If txtRequestItemAction.Value = GeneralManager.GetRequestItemActionRequest Then
                        chkRequest.Checked = True
                        rowDetail.BackColor = Drawing.ColorTranslator.FromHtml("#fde783")
                        chkRequest.Visible = True
                        chkRevoke.Visible = False
                        lblRequestAction.Text = "Request"
                    ElseIf txtRequestItemAction.Value = GeneralManager.GetRequestItemActionRevoke Then
                        chkRevoke.Checked = True
                        rowDetail.BackColor = Drawing.ColorTranslator.FromHtml("#fde783")
                        chkRevoke.Visible = True
                        chkRequest.Visible = False
                        lblRequestAction.Text = "Revoke"
                    End If
                Else

                End If



                Dim lstHistory As List(Of RequestItem) = New List(Of RequestItem)
                Dim objMessage As MessageObject = New MessageObject

                Dim objItem As Item = ItemManager.GetItem(txtItemCode.Value, objMessage)
                If objItem IsNot Nothing Then
                    If objItem.Remark_External <> "" Then
                        lblItemDesc.ToolTip = objItem.Remark_External & vbCrLf
                    Else
                        lblItemDesc.ToolTip = ""
                    End If
                    btnAttachmentView.Visible = False
                    If objItem.HasItemAttachment Then
                        If objItem.Code <> "" Then
                            btnAttachmentView.Attributes.Add("OnClick", AttachmentPopupScript("download", objItem.Code, 400, 500))
                            btnAttachmentView.Visible = True
                        End If

                    End If

                End If
                If objItem IsNot Nothing Then
                    If objItem.System_Code <> "" Then
                        'Check if the employee can has access for this apps based on department settings
                        Dim objEmployee As Employee = New Employee
                        objEmployee = EmployeeManager.GetEmployee(Request.QueryString("eid"), objMessage)
                        If objEmployee IsNot Nothing Then
                            Dim objSystemDept As SystemAccess = Nothing
                            objSystemDept = SystemAccessManager.GetSystemDept(objItem.System_Code, objEmployee.OrgStruct_Code, objEmployee.Department_Code, objMessage)
                            If objSystemDept Is Nothing Then
                                chkRequest.Enabled = False
                                chkRequest.Visible = False
                                lblRequestAction.Visible = False
                                'fransisca 2014-06-12, allow user to revoke
                                If txtRequestItemAction.Value = GeneralManager.GetRequestItemActionRequest Then
                                    chkRevoke.Enabled = False
                                    chkRevoke.Visible = False
                                    lblRequestAction.Text = "Request"
                                End If

                            End If
                        End If
                    End If

                End If



                lstHistory = RequestItemManager.GetRequestItemDetailHistorys(Request.QueryString("eid"), txtItemCode.Value, objMessage, "")
                If lstHistory.Count > 0 Then
                    lblItemDesc.ToolTip = lblItemDesc.ToolTip & "The following has been issued to staff:  " & vbCrLf
                    lblItemDesc.CssClass = "cssLabelError"
                    If txtItemFormCode.Value = GeneralManager.GetItemFormNonPhysical And chkRequest.Checked = False Then
                        chkRequest.Enabled = False
                        chkRequest.Visible = False
                        chkRevoke.Visible = True
                        lblRequestAction.Text = "Revoke"
                    Else
                        chkRevoke.Enabled = False
                        chkRevoke.Visible = False
                        lblRequestAction.Text = "Request"
                    End If
                Else
                    If txtItemFormCode.Value = GeneralManager.GetItemFormNonPhysical And chkRevoke.Checked = False Then
                        chkRevoke.Enabled = False
                        chkRevoke.Visible = False
                        lblRequestAction.Text = "Request"
                        'If txtItemCode.Value = GeneralManager.GetItemRCS Or txtItemCode.Value = GeneralManager.GetItemELeave Then
                        '  If (frmRequestItem.DefaultMode = FormViewMode.Insert) Then
                        '    Dim objEmployee As Employee = EmployeeManager.GetEmployee(txtEmployeeID.Text, objMessage)
                        '    If objEmployee IsNot Nothing Then
                        '      If objEmployee.PositionType_Code <> GeneralManager.GetTemporaryEmployeeCode Then chkRequest.Checked = True
                        '    End If 
                        '  End If 
                        'End If
                    End If
                End If
                For i = 0 To lstHistory.Count - 1
                    lblItemDesc.ToolTip = lblItemDesc.ToolTip & vbCrLf & lstHistory(i).Quantity & " x " & lstHistory(i).Item_Desc & " on " & lstHistory(i).Effective_Date
                Next


                If chkRequest.Visible = True And chkRevoke.Visible = True Then
                    If chkRequest.Checked = False And chkRevoke.Checked = False Then
                        chkRequest.Visible = True
                        chkRevoke.Visible = False
                        lblRequestAction.Text = "Action"
                    ElseIf chkRevoke.Checked = True Then
                        chkRequest.Visible = False
                        chkRevoke.Visible = True
                        lblRequestAction.Text = "Revoke"
                    Else
                        chkRequest.Visible = True
                        chkRevoke.Visible = False
                        lblRequestAction.Text = "Action"
                    End If

                End If
            Next

            If gvwCustom IsNot Nothing Then

                If (frmRequestItem.CurrentMode = FormViewMode.Edit) Then
                    Dim objMessage As MessageObject = New MessageObject
                    Dim lstRequestItemCustom As List(Of RequestItem) = New List(Of RequestItem)
                    Dim objRequestItemCustom As RequestItem = New RequestItem

                    If txtItemProviderCode.Value = GeneralManager.GetItemProviderCorporateSecretaryCode And txtItemCategoryCode.Value = GeneralManager.GetItemCategoryBankToken Then
                        lstRequestItemCustom = RequestItemManager.GetRequestItemDetails(Request.QueryString("id"), GeneralManager.GetItemProviderCorporateSecretaryCode, GeneralManager.GetItemCategoryBankToken, "", objMessage, "")
                    ElseIf txtItemProviderCode.Value = GeneralManager.GetItemProviderHRCode And txtItemCategoryCode.Value = ItemManager.Get_Key_Item_Category Then
                        lstRequestItemCustom = RequestItemManager.GetRequestItemDetails(Request.QueryString("id"), GeneralManager.GetItemProviderHRCode, ItemManager.Get_Key_Item_Category, "", objMessage, "")
                    End If

                    For i As Integer = lstRequestItemCustom.Count - 1 To 0 Step -1
                        objRequestItemCustom = lstRequestItemCustom(i)
                        If objRequestItemCustom.Quantity = 0 Then lstRequestItemCustom.RemoveAt(i)
                    Next

                    gvwCustom.DataSource = lstRequestItemCustom
                    gvwCustom.DataBind()
                End If

                For Each rowDetail In gvwCustom.Rows
                    Dim lblCustomDesc As Label = CType(rowDetail.Cells(1).FindControl("lblCustomDesc"), Label)
                    Dim txtCustomCode As HiddenField = CType(rowDetail.Cells(0).FindControl("txtCustomCode"), HiddenField)

                    Dim lstHistory As List(Of RequestItem) = New List(Of RequestItem)
                    Dim objMessage As MessageObject = New MessageObject
                    lstHistory = RequestItemManager.GetRequestItemDetailHistorys(Request.QueryString("eid"), txtCustomCode.Value, objMessage, "")
                    If lstHistory.Count > 0 Then
                        lblCustomDesc.CssClass = "cssLabelError"
                        lblCustomDesc.ToolTip = lblCustomDesc.ToolTip & "The following has been issued to staff:  " & vbCrLf

                        For i = 0 To lstHistory.Count - 1
                            lblCustomDesc.ToolTip = lblCustomDesc.ToolTip & vbCrLf & lstHistory(i).Quantity & " x " & lstHistory(i).Item_Desc & " on " & lstHistory(i).Effective_Date
                        Next
                    End If
                    rowDetail.BackColor = Drawing.ColorTranslator.FromHtml("#fde783")
                Next


                'Dim blnRowDisplayed As Boolean = False
                'For Each rowDetail As GridViewRow In gvwItemDetails.Rows
                '  If rowDetail.Visible = True Then
                '    blnRowDisplayed = True
                '    Exit For
                '  End If
                'Next

                'If blnRowDisplayed = False Then e.Row.Visible = False

            End If

        End If
    End Sub

    Protected Sub Item_RowDataBound3(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) 'Handles gvwCSLeft.RowDataBound, gvwCSRight.RowDataBound, gvwHRLeft.RowDataBound, gvwHRRight.RowDataBound, gvwITLeft.RowDataBound, gvwITRight.RowDataBound

    End Sub
    Protected Sub ItemDetails_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs)
        'Protected Sub ItemDetails_RowDataBound(ByVal sender As Object, ByVal e As System.EventArgs)
        If e.Row.RowType = DataControlRowType.Header Then
            e.Row.Cells(2).Text = ""
            e.Row.Cells(3).Text = Resources.Caption.Item
            e.Row.Cells(4).Text = Resources.Caption.Quantity
            e.Row.Cells(5).Text = Resources.Caption.Remarks
        ElseIf e.Row.RowType = DataControlRowType.DataRow Then

            Dim txtItemFormCode As HiddenField = CType(sender.Parent.FindControl("txtItemFormCode"), HiddenField)

            Dim lstRequestCompany As DropDownList = CType(e.Row.Cells(0).FindControl("lstRequestCompany"), DropDownList)
            Dim lstRequestBank As DropDownList = CType(e.Row.Cells(0).FindControl("lstRequestBank"), DropDownList)
            Dim chkRequest As CheckBox = CType(e.Row.Cells(0).FindControl("chkRequest"), CheckBox)
            Dim chkRevoke As CheckBox = CType(e.Row.Cells(2).FindControl("chkRevoke"), CheckBox)
            Dim txtQuantity As TextBox = CType(e.Row.Cells(4).FindControl("txtQuantity"), TextBox)
            Dim txtRemarks As TextBox = CType(e.Row.Cells(4).FindControl("txtRemarks"), TextBox)
            Dim txtRequestItemAction As HiddenField = CType(e.Row.Cells(0).FindControl("txtRequestItemAction"), HiddenField)
            Dim txtItemCode As HiddenField = CType(e.Row.Cells(3).FindControl("txtItemCode"), HiddenField)
            Dim lblItemDesc As Label = CType(e.Row.Cells(3).FindControl("lblItemDesc"), Label)
            Dim btnAttachmentView As ImageButton = CType(e.Row.Cells(3).FindControl("btnAttachmentView"), ImageButton)
            Dim hdAttachement As HiddenField = CType(e.Row.Cells(3).FindControl("hdAttachement"), HiddenField)
            Dim hdRemark_External As HiddenField = CType(e.Row.Cells(3).FindControl("hdRemark_External"), HiddenField)

            Dim lblRequestAction As Label = CType(e.Row.Cells(2).FindControl("lblRequestAction"), Label)

            If txtRequestItemAction.Value = GeneralManager.GetRequestItemActionRequest Then
                chkRequest.Checked = True
                e.Row.BackColor = Drawing.ColorTranslator.FromHtml("#fde783")
                chkRequest.Visible = True
                chkRevoke.Visible = False
                lblRequestAction.Text = "Request"
            ElseIf txtRequestItemAction.Value = GeneralManager.GetRequestItemActionRevoke Then
                chkRevoke.Checked = True
                e.Row.BackColor = Drawing.ColorTranslator.FromHtml("#fde783")
                chkRevoke.Visible = True
                chkRequest.Visible = False
                lblRequestAction.Text = "Revoke"
            End If





            Dim lstHistory As List(Of RequestItem) = New List(Of RequestItem)
            Dim objMessage As MessageObject = New MessageObject

            If hdRemark_External.Value <> "" Then
                lblItemDesc.ToolTip = hdRemark_External.Value & vbCrLf
            Else
                lblItemDesc.ToolTip = ""
            End If

            If hdAttachement.Value = "True" Then
                If txtItemCode.Value <> "" Then
                    btnAttachmentView.Attributes.Add("OnClick", AttachmentPopupScript("download", txtItemCode.Value, 400, 500))
                    btnAttachmentView.Style.Item("height") = "20px"
                    btnAttachmentView.Visible = True
                    'btnAttachmentView.Text = " " & Resources.Caption.ButtonView & " "
                End If
            Else
                btnAttachmentView.Visible = False
            End If

            'Dim lstItem As List(Of Item) = ViewState("lstItem")
            'If Not (lstItem Is Nothing) Then

            '    Dim lstItem_filter As New List(Of Item)
            '    lstItem_filter = lstItem.Where(Function(s) s.Code = txtItemCode.Value).ToList()

            '    If (lstItem_filter.Count > 0) Then
            '        Dim objItem = lstItem_filter(0)

            '        If objItem IsNot Nothing Then
            '            If objItem.Remark_External <> "" Then
            '                lblItemDesc.ToolTip = objItem.Remark_External & vbCrLf
            '            Else
            '                lblItemDesc.ToolTip = ""
            '            End If
            '            btnAttachmentView.Visible = False
            '            If objItem.HasItemAttachment Then
            '                If objItem.Code <> "" Then
            '                    btnAttachmentView.Attributes.Add("OnClick", AttachmentPopupScript("download", objItem.Code, 400, 500))
            '                    btnAttachmentView.Visible = True
            '                    btnAttachmentView.Text = " " & Resources.Caption.ButtonView & " "
            '                End If

            '            End If

            '            'If objItem.System_Code <> "" Then
            '            '    'Check if the employee can has access for this apps based on department settings
            '            '    ''Dim objEmployee As Employee = New Employee
            '            '    ''objEmployee = EmployeeManager.GetEmployee(Request.QueryString("eid"), objMessage)
            '            '    If objEmployee IsNot Nothing Then
            '            '        Dim objSystemDept As SystemAccess = Nothing
            '            '        objSystemDept = SystemAccessManager.GetSystemDept(objItem.System_Code, objEmployee.OrgStruct_Code, objEmployee.Department_Code, objMessage)
            '            '        If objSystemDept Is Nothing Then
            '            '            chkRequest.Enabled = False
            '            '            chkRequest.Visible = False
            '            '            lblRequestAction.Visible = False
            '            '            'fransisca 2014-06-12, allow user to revoke
            '            '            If txtRequestItemAction.Value = GeneralManager.GetRequestItemActionRequest Then
            '            '                chkRevoke.Enabled = False
            '            '                chkRevoke.Visible = False
            '            '                lblRequestAction.Text = "Request"
            '            '            End If

            '            '        End If
            '            '    End If
            '            'End If
            '        End If
            '    End If

            'End If

            lstHistory = lsobjRequestItem.Where(Function(s) s.Item_Code = txtItemCode.Value).ToList()

            If lstHistory.Count > 0 Then
                lblItemDesc.ToolTip = lblItemDesc.ToolTip & "The following has been issued to staff:  " & vbCrLf
                lblItemDesc.CssClass = "cssLabelError"
                If txtItemFormCode.Value = GeneralManager.GetItemFormNonPhysical And chkRequest.Checked = False Then
                    chkRequest.Enabled = False
                    chkRequest.Visible = False
                    chkRevoke.Visible = True
                    lblRequestAction.Text = "Revoke"
                Else
                    chkRevoke.Enabled = False
                    chkRevoke.Visible = False
                    lblRequestAction.Text = "Request"
                End If
            Else
                If txtItemFormCode.Value = GeneralManager.GetItemFormNonPhysical And chkRevoke.Checked = False Then
                    chkRevoke.Enabled = False
                    chkRevoke.Visible = False
                    lblRequestAction.Text = "Request"
                    'If txtItemCode.Value = GeneralManager.GetItemRCS Or txtItemCode.Value = GeneralManager.GetItemELeave Then
                    '  If (frmRequestItem.DefaultMode = FormViewMode.Insert) Then
                    '    Dim objEmployee As Employee = EmployeeManager.GetEmployee(txtEmployeeID.Text, objMessage)
                    '    If objEmployee IsNot Nothing Then
                    '      If objEmployee.PositionType_Code <> GeneralManager.GetTemporaryEmployeeCode Then chkRequest.Checked = True
                    '    End If 
                    '  End If 
                    'End If
                End If
            End If
            For i = 0 To lstHistory.Count - 1
                lblItemDesc.ToolTip = lblItemDesc.ToolTip & vbCrLf & lstHistory(i).Quantity & " x " & lstHistory(i).Item_Desc & " on " & lstHistory(i).Effective_Date
            Next


            If chkRequest.Visible = True And chkRevoke.Visible = True Then
                If chkRequest.Checked = False And chkRevoke.Checked = False Then
                    chkRequest.Visible = True
                    chkRevoke.Visible = False
                    lblRequestAction.Text = "Action"
                ElseIf chkRevoke.Checked = True Then
                    chkRequest.Visible = False
                    chkRevoke.Visible = True
                    lblRequestAction.Text = "Revoke"
                Else
                    chkRequest.Visible = True
                    chkRevoke.Visible = False
                    lblRequestAction.Text = "Action"
                End If

            End If


        End If
    End Sub


    Protected Sub lstEmployee_OnSelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim lstEmployee As DropDownList = CType(frmRequestItem.FindControl("lstEmployee"), DropDownList)
        Dim txtSelectedUserID As HiddenField = CType(frmRequestItem.FindControl("txtSelectedUserID"), HiddenField)
        If txtSelectedUserID.Value <> lstEmployee.SelectedValue Then
            txtSelectedUserID.Value = lstEmployee.SelectedValue
            txtSelectedUserID_OnValueChanged()
        End If

    End Sub

    Protected Sub lstEmployee_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim lstEmployee As DropDownList = CType(frmRequestItem.FindControl("lstEmployee"), DropDownList)
        If lstEmployee.Items.Count > 0 Then
            If (lstEmployee.Items(0).Value <> "") Then
                Call GeneralManager.AddBlankDropDown(lstEmployee, "")
            End If
        End If


    End Sub

    Protected Sub lstRequestCompany_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)

        Dim lstRequestCompany As DropDownList = CType(sender, DropDownList)
        If lstRequestCompany.Items.Count > 0 Then
            If (lstRequestCompany.Items(0).Value <> "") Then
                lstRequestCompany.Items.Insert(0, New ListItem(Resources.Caption.DropDownSelectOneRecord, ""))
            Else
                lstRequestCompany.Items(0).Text = Resources.Caption.DropDownSelectOneRecord
            End If
        Else
            lstRequestCompany.Items.Insert(0, New ListItem(Resources.Caption.DropDownSelectOneRecord, ""))
        End If


    End Sub

    Protected Sub lstRequestSelectCompany_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)

        Dim lstRequestCompany As DropDownList = CType(sender, DropDownList)
        If lstRequestCompany.Items.Count > 0 Then
            If (lstRequestCompany.Items(0).Value <> "") Then
                lstRequestCompany.Items.Insert(0, New ListItem(Resources.Caption.DropdownAllRecords, ""))
                lstRequestCompany.Items.Insert(0, New ListItem(Resources.Caption.DropDownSelectOneRecord, ""))
            Else
                lstRequestCompany.Items(0).Text = Resources.Caption.DropDownSelectOneRecord
            End If
        Else
            lstRequestCompany.Items.Insert(0, New ListItem(Resources.Caption.DropdownAllRecords, ""))
            lstRequestCompany.Items.Insert(0, New ListItem(Resources.Caption.DropDownSelectOneRecord, ""))
        End If


    End Sub

    Protected Sub lstRequestSelectCompany_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)

        Dim lstRequestSelectCompany As DropDownList = CType(sender, DropDownList)
        Dim lstRequestSelectBank As DropDownList = CType(sender.parent.FindControl("lstRequestSelectBank"), DropDownList)


        Dim dtsItemCustomDropDown As DataSet = ItemManager.GetItemCustomDropDownList(GeneralManager.GetItemCustomBank, GeneralManager.GetItemCustomCompany, lstRequestSelectCompany.SelectedValue, "", "")
        lstRequestSelectBank.DataSource = dtsItemCustomDropDown
        lstRequestSelectBank.DataTextField = "Custom_Value"
        lstRequestSelectBank.DataValueField = "Custom_Value"
        lstRequestSelectBank.DataBind()

    End Sub

    Protected Sub lstRequestBank_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)

        Dim lstRequestBank As DropDownList = CType(sender, DropDownList)
        If lstRequestBank.Items.Count > 0 Then
            If (lstRequestBank.Items(0).Value <> "") Then
                lstRequestBank.Items.Insert(0, New ListItem(Resources.Caption.DropDownSelectOneRecord, ""))
            Else
                lstRequestBank.Items(0).Text = Resources.Caption.DropDownSelectOneRecord
            End If
        Else
            lstRequestBank.Items.Insert(0, New ListItem(Resources.Caption.DropDownSelectOneRecord, ""))
        End If

    End Sub

    Protected Sub lstRequestSelectBank_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)

        Dim lstRequestSelectBank As DropDownList = CType(sender, DropDownList)
        If lstRequestSelectBank.Items.Count > 0 Then
            If (lstRequestSelectBank.Items(0).Value <> "") Then
                lstRequestSelectBank.Items.Insert(1, New ListItem(Resources.Caption.DropDownSelectOneRecord, ""))
                lstRequestSelectBank.Items.Insert(0, New ListItem(Resources.Caption.DropdownAllRecords, ""))
            Else
                lstRequestSelectBank.Items(0).Text = Resources.Caption.DropDownSelectOneRecord
            End If
        Else
            lstRequestSelectBank.Items.Insert(1, New ListItem(Resources.Caption.DropDownSelectOneRecord, ""))
            lstRequestSelectBank.Items.Insert(0, New ListItem(Resources.Caption.DropdownAllRecords, ""))
        End If


    End Sub

    Protected Sub lstRequestSelectBank_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim lstRequestSelectBank As DropDownList = CType(sender, DropDownList)
        Dim lstRequestSelectCompany As DropDownList = CType(sender.parent.FindControl("lstRequestSelectCompany"), DropDownList)
        Dim lstSelectRemarks As DropDownList = CType(sender.parent.FindControl("lstSelectRemarks"), DropDownList)

        Dim dtsItemCustomDropDown As DataSet = ItemManager.GetItemCustomDropDownList(GeneralManager.GetItemCustomRights, GeneralManager.GetItemCustomCompany, lstRequestSelectCompany.SelectedValue, GeneralManager.GetItemCustomBank, lstRequestSelectBank.SelectedValue)
        lstSelectRemarks.DataSource = dtsItemCustomDropDown
        lstSelectRemarks.DataTextField = "Custom_Value"
        lstSelectRemarks.DataValueField = "Custom_Value"
        lstSelectRemarks.DataBind()
    End Sub

    Protected Sub lstRemarks_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)

        Dim lstRemarks As DropDownList = CType(sender, DropDownList)
        If lstRemarks.Items.Count > 0 Then
            If (lstRemarks.Items(0).Value <> "") Then
                lstRemarks.Items.Insert(0, New ListItem(Resources.Caption.DropDownSelectOneRecord, ""))
            Else
                lstRemarks.Items(0).Text = Resources.Caption.DropDownSelectOneRecord
            End If
        Else
            lstRemarks.Items.Insert(0, New ListItem(Resources.Caption.DropDownSelectOneRecord, ""))
        End If

    End Sub

    Protected Sub lstSelectRemarks_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)

        Dim lstSelectRemarks As DropDownList = CType(sender, DropDownList)
        If lstSelectRemarks.Items.Count > 0 Then
            If (lstSelectRemarks.Items(0).Value <> "") Then
                lstSelectRemarks.Items.Insert(0, New ListItem(Resources.Caption.DropDownSelectOneRecord, ""))
            Else
                lstSelectRemarks.Items(0).Text = Resources.Caption.DropDownSelectOneRecord
            End If
        Else
            lstSelectRemarks.Items.Insert(0, New ListItem(Resources.Caption.DropDownSelectOneRecord, ""))
        End If

    End Sub

    Protected Sub chkRequest_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim chkRequest As CheckBox = CType(sender, CheckBox)
        Dim txtQuantity As TextBox = CType(sender.parent.findControl("txtQuantity"), TextBox)
        Dim rvdQuantity As RangeValidator = CType(sender.parent.findControl("rvdQuantity"), RangeValidator)
        If chkRequest.Checked = True Then
            txtQuantity.Text = "1"
            rvdQuantity.Enabled = True
        Else
            txtQuantity.Text = "0"
            rvdQuantity.Enabled = False
        End If

    End Sub

    Protected Sub lstRequestSelectLocation_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)

        Dim lstRequestSelectLocation As DropDownList = CType(sender, DropDownList)
        If lstRequestSelectLocation.Items.Count > 0 Then
            If (lstRequestSelectLocation.Items(0).Value <> "") Then
                lstRequestSelectLocation.Items.Insert(0, New ListItem(Resources.Caption.DropDownSelectOneRecord, ""))
            Else
                lstRequestSelectLocation.Items(0).Text = Resources.Caption.DropDownSelectOneRecord
            End If
        Else
            lstRequestSelectLocation.Items.Insert(0, New ListItem(Resources.Caption.DropDownSelectOneRecord, ""))
        End If
    End Sub

    Protected Sub lstRequestSelectType_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)

        Dim lstRequestSelectType As DropDownList = CType(sender, DropDownList)
        If lstRequestSelectType.Items.Count > 0 Then
            If (lstRequestSelectType.Items(0).Value <> "") Then
                lstRequestSelectType.Items.Insert(0, New ListItem(Resources.Caption.DropDownSelectOneRecord, ""))
            Else
                lstRequestSelectType.Items(0).Text = Resources.Caption.DropDownSelectOneRecord
            End If
        Else
            lstRequestSelectType.Items.Insert(0, New ListItem(Resources.Caption.DropDownSelectOneRecord, ""))
        End If

    End Sub

    Protected Sub lstRequestSelectName_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)

        Dim lstRequestSelectName As DropDownList = CType(sender, DropDownList)
        If lstRequestSelectName.Items.Count > 0 Then
            If (lstRequestSelectName.Items(0).Value <> "") Then
                lstRequestSelectName.Items.Insert(0, New ListItem(Resources.Caption.DropDownSelectOneRecord, ""))
            Else
                lstRequestSelectName.Items(0).Text = Resources.Caption.DropDownSelectOneRecord
            End If
        Else
            lstRequestSelectName.Items.Insert(0, New ListItem(Resources.Caption.DropDownSelectOneRecord, ""))
        End If


    End Sub

    Protected Sub lstRequestSelectName_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)

        Dim lstRequestSelectName As DropDownList = CType(sender, DropDownList)
        Dim lstRequestSelectType As DropDownList = CType(sender.parent.FindControl("lstRequestSelectType"), DropDownList)


        Dim dtsItemCustomDropDown As DataSet = ItemManager.GetItemCustomDropDownList(ItemManager.GetItem_CustomDropDown_Custom_Code_TYPE, ItemManager.GetItem_CustomDropDown_Custom_Code_NAME, lstRequestSelectName.SelectedValue, "", "")
        lstRequestSelectType.DataSource = dtsItemCustomDropDown
        lstRequestSelectType.DataTextField = "Description"
        lstRequestSelectType.DataValueField = "Custom_Value"
        lstRequestSelectType.DataBind()

    End Sub


    Protected Sub lstRequestSelectType_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim lstRequestSelectType As DropDownList = CType(sender, DropDownList)
        Dim lstRequestSelectLocation As DropDownList = CType(sender.parent.FindControl("lstRequestSelectLocation"), DropDownList)
        Dim lstRequestSelectName As DropDownList = CType(sender.parent.FindControl("lstRequestSelectName"), DropDownList)

        Dim dtsItemCustomDropDown As DataSet = ItemManager.GetItemCustomDropDownList(ItemManager.GetItem_CustomDropDown_Custom_Code_LOCATION, ItemManager.GetItem_CustomDropDown_Custom_Code_NAME, lstRequestSelectName.SelectedValue, ItemManager.GetItem_CustomDropDown_Custom_Code_TYPE, lstRequestSelectType.SelectedValue)
        lstRequestSelectLocation.DataSource = dtsItemCustomDropDown
        lstRequestSelectLocation.DataTextField = "Description"
        lstRequestSelectLocation.DataValueField = "Custom_Value"
        lstRequestSelectLocation.DataBind()
    End Sub


    Protected Sub lstSearchRequestCategory_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)

        Dim lstSearchRequestCategory As DropDownList = CType(sender, DropDownList)
        For i As Integer = lstSearchRequestCategory.Items.Count - 1 To 0 Step -1
            If lstSearchRequestCategory.Items(i).Value <> GeneralManager.GetRequestITAdminCSItem And lstSearchRequestCategory.Items(i).Value <> GeneralManager.GetRequestBankToken Then
                lstSearchRequestCategory.Items.Remove(lstSearchRequestCategory.Items(i))
            End If
        Next
        If lstSearchRequestCategory.Items.Count > 0 Then
            If (lstSearchRequestCategory.Items(0).Value <> "") Then
                lstSearchRequestCategory.Items.Insert(0, New ListItem(Resources.Caption.DropDownSelectOneRecord, ""))
            Else
                lstSearchRequestCategory.Items(0).Text = Resources.Caption.DropDownSelectOneRecord
            End If
        Else
            lstSearchRequestCategory.Items.Insert(0, New ListItem(Resources.Caption.DropDownSelectOneRecord, ""))
        End If



    End Sub

    Protected Sub lstSearchRequestCategory_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)

        Dim btnSaveRequestItem As Button = CType(frmRequestItem.FindControl("btnSaveRequestItem"), Button)
        Dim btnSaveAsDraft As Button = CType(frmRequestItem.FindControl("btnSaveAsDraft"), Button)
        Dim mvNewRequest As MultiView = CType(frmRequestItem.FindControl("mvNewRequest"), MultiView)
        Dim vwDraftList As View = CType(mvNewRequest.FindControl("vwDraftList"), View)
        Dim vwEmptyScreen As View = CType(mvNewRequest.FindControl("vwEmptyScreen"), View)
        Dim vwNewEntryScreen As View = CType(mvNewRequest.FindControl("vwNewEntryScreen"), View)
        Dim vwNewBankTokenScreen As View = CType(mvNewRequest.FindControl("vwNewBankTokenScreen"), View)
        Dim vwModifyBankTokenScreen As View = CType(mvNewRequest.FindControl("vwModifyBankTokenScreen"), View)
        Dim vwModifyEntryScreen As View = CType(mvNewRequest.FindControl("vwModifyEntryScreen"), View)
        Dim lstSearchRequestCategory As DropDownList = CType(frmRequestItem.FindControl("lstSearchRequestCategory"), DropDownList)

        If frmRequestItem.CurrentMode = FormViewMode.Edit Then
        Else
            btnSaveRequestItem.Visible = True
            btnSaveAsDraft.Visible = True
        End If

        If lstSearchRequestCategory.SelectedValue = GeneralManager.GetRequestBankToken Then
            Dim objMessage As MessageObject = New MessageObject()
            Dim txtEmployeeID As TextBox = CType(frmRequestItem.FindControl("txtEmployeeID"), TextBox)
            Dim objEmployee As Employee = EmployeeManager.GetEmployee(txtEmployeeID.Text, objMessage)
            If (objEmployee Is Nothing) Then
                ShowPopupMessage("No Employee selected", "W")
                Return
            End If
            If Not (objEmployee.Joined_Date Is Nothing) Then
                If DateDiff(DateInterval.Day, Date.Now, CDate(objEmployee.Joined_Date)) > 0 Then
                    ShowPopupMessage(Resources.Message.BankTokenRequestOnlyAfterJoinedDate, "W")
                    Return
                End If
            Else
                ShowPopupMessage(Resources.Message.BankTokenRequestOnlyAfterJoinedDate, "W")
                Return
            End If

        End If

        If lstSearchRequestCategory.SelectedValue = GeneralManager.GetRequestBankToken And vwNewEntryScreen IsNot Nothing Then
            'If mvNewRequest.GetActiveView.ID = vwNewEntryScreen.ID Then
            If (vwNewBankTokenScreen IsNot Nothing) Then
                mvNewRequest.SetActiveView(vwNewBankTokenScreen)
            End If

            'End If
        ElseIf lstSearchRequestCategory.SelectedValue = GeneralManager.GetRequestBankToken And vwModifyEntryScreen IsNot Nothing Then
            ' If mvNewRequest.GetActiveView.ID = vwModifyEntryScreen.ID Then
            If (vwModifyBankTokenScreen IsNot Nothing) Then
                mvNewRequest.SetActiveView(vwModifyBankTokenScreen)
            End If

            ' End If

        ElseIf lstSearchRequestCategory.SelectedValue = GeneralManager.GetRequestITAdminCSItem And vwNewEntryScreen IsNot Nothing Then
            'If mvNewRequest.GetActiveView.ID = vwNewBankTokenScreen.ID Then
            If (vwNewEntryScreen IsNot Nothing) Then
                mvNewRequest.SetActiveView(vwNewEntryScreen)
            End If

            'End If
        ElseIf lstSearchRequestCategory.SelectedValue = GeneralManager.GetRequestITAdminCSItem And vwModifyEntryScreen IsNot Nothing Then
            'If mvNewRequest.GetActiveView.ID = vwModifyBankTokenScreen.ID Then
            If (vwModifyEntryScreen IsNot Nothing) Then
                mvNewRequest.SetActiveView(vwModifyEntryScreen)
            End If

            'End If
        ElseIf lstSearchRequestCategory.SelectedValue = "" Then
            If (vwEmptyScreen IsNot Nothing) Then
                mvNewRequest.SetActiveView(vwEmptyScreen)
            End If

            If frmRequestItem.CurrentMode = FormViewMode.Edit Then
            Else
                btnSaveRequestItem.Visible = False
                btnSaveAsDraft.Visible = False
            End If
        End If

    End Sub


    Protected Sub lstBankTokenGroupID_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)

        Dim lstBankTokenGroupID As DropDownList = CType(sender, DropDownList)
        If frmRequestItem.CurrentMode <> FormViewMode.Insert Then
            lstBankTokenGroupID = CType(frmRequestItem.FindControl("lstBankTokenGroupIDEdit"), DropDownList)
        End If
        If lstBankTokenGroupID.Items.Count > 0 Then
            If (lstBankTokenGroupID.Items(0).Value <> "") Then
                lstBankTokenGroupID.Items.Insert(0, New ListItem(Resources.Caption.DropDownSelectOneRecord, ""))
            Else
                lstBankTokenGroupID.Items(0).Text = Resources.Caption.DropDownSelectOneRecord
            End If
        Else
            lstBankTokenGroupID.Items.Insert(0, New ListItem(Resources.Caption.DropDownSelectOneRecord, ""))
        End If


    End Sub

    Protected Sub lstBankTokenGroupID_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)

        Dim lstSelectedBankTokenDetail As List(Of RequestItem) = ViewState("BankTokenGroupSelection")
        If lstSelectedBankTokenDetail Is Nothing Then lstSelectedBankTokenDetail = New List(Of RequestItem)
        Dim lstBankTokenGroupID As DropDownList = CType(sender, DropDownList)

        Dim txtEmployeeID As TextBox = CType(frmRequestItem.FindControl("txtEmployeeID"), TextBox)
        Dim gvwBankTokenGroupDetails As GridView = CType(frmRequestItem.FindControl("gvwBankTokenGroupDetails"), GridView)
        If frmRequestItem.CurrentMode <> FormViewMode.Insert Then
            gvwBankTokenGroupDetails = CType(frmRequestItem.FindControl("gvwBankTokenGroupDetailsEdit"), GridView)
            lstBankTokenGroupID = CType(frmRequestItem.FindControl("lstBankTokenGroupIDEdit"), DropDownList)
        End If
        Dim objMessage As MessageObject = New MessageObject
        If lstBankTokenGroupID.SelectedValue <> "" Then
            'Dim objBankTokenGroup As MasterBankTokenEntityGroup = MasterBankTokenEntityGroupManager.GetMasterBankTokenEntityGroup(lstBankTokenGroupID.SelectedValue, objMessage)
            Dim lstBankTokenList As List(Of RequestItem) = ItemBankTokenManager.GetItemBankTokenDetailListForSelection(lstBankTokenGroupID.SelectedValue, "", "", "", objMessage, "")
            Dim lstBankTokenListForSelection As List(Of RequestItem) = New List(Of RequestItem)
            For Each objBankTokenItem As RequestItem In lstSelectedBankTokenDetail
                lstBankTokenListForSelection.Add(objBankTokenItem)
            Next
            For Each objBankTokenItem As RequestItem In lstBankTokenList
                Dim blnFound As Boolean = False
                For Each objBankTokenDetails As RequestItem In lstBankTokenListForSelection
                    If objBankTokenItem.BankToken_CompanyGroup_Code = objBankTokenDetails.BankToken_CompanyGroup_Code And objBankTokenItem.BankToken_GroupDetail_SysNo = objBankTokenDetails.BankToken_GroupDetail_SysNo Then
                        blnFound = True
                        Exit For
                    End If
                Next
                If blnFound = False Then lstBankTokenListForSelection.Add(objBankTokenItem)
            Next
            gvwBankTokenGroupDetails.DataSource = lstBankTokenListForSelection



            SetAccessRightsColumn()
            gvwBankTokenGroupDetails.DataBind()


            'Load already selected token
            Dim lstRequestItem As List(Of RequestItem) = ViewState("BankTokenGroupSelection")
            If lstRequestItem Is Nothing Then lstRequestItem = New List(Of RequestItem)
            For Each objBankTokenItem As RequestItem In lstBankTokenListForSelection
                ' If objBankTokenItem.BankToken_CompanyGroup_Code = lstBankTokenGroupID.SelectedValue Then
                For Each row In gvwBankTokenGroupDetails.Rows
                    Dim txtBankTokenGroupDetailSysNo As HiddenField = CType(row.FindControl("txtBankTokenGroupDetailSysNo"), HiddenField)
                    If txtBankTokenGroupDetailSysNo.Value = objBankTokenItem.BankToken_GroupDetail_SysNo Then
                        Dim cb As CheckBox
                        If objBankTokenItem.BankToken_AccessRight_Code = GeneralManager.GetBankTokenAccessAdministrator Then
                            cb = CType(row.FindControl("cbAdministrator"), CheckBox)
                        ElseIf objBankTokenItem.BankToken_AccessRight_Code = GeneralManager.GetBankTokenAccessApprover Then
                            cb = CType(row.FindControl("cbApprover"), CheckBox)
                        ElseIf objBankTokenItem.BankToken_AccessRight_Code = GeneralManager.GetBankTokenAccessPreparer Then
                            cb = CType(row.FindControl("cbPreparer"), CheckBox)
                        Else
                            cb = CType(row.FindControl("cbViewer"), CheckBox)
                        End If
                        If objBankTokenItem.BankToken_Action_Code = GeneralManager.GetRequestItemBankTokenStatusAdd Then
                            cb.Checked = True
                            Exit For
                        End If
                    End If
                Next

                'End If
            Next

        Else
            gvwBankTokenGroupDetails.DataSource = lstSelectedBankTokenDetail
            gvwBankTokenGroupDetails.DataBind()

        End If




        'Disable issued token
        Dim lstExistingBankToken As List(Of RequestItem) = ItemBankTokenManager.GetItemBankTokenListByEmployee(txtEmployeeID.Text, objMessage, "")
        lstExistingBankToken = ViewState("BankTokenGroupExisting")
        'Dim gvwExistingBankToken As GridView = CType(frmRequestItem.FindControl("gvwExistingBankToken"), GridView)

        If lstExistingBankToken Is Nothing Then lstExistingBankToken = New List(Of RequestItem)
        For Each objBankTokenItem As RequestItem In lstExistingBankToken
            'For Each rowExisting In gvwExistingBankToken.Rows
            'Dim txtExistingBankTokenCompanyGroupCode As HiddenField = CType(rowExisting.FindControl("txtExistingBankTokenCompanyGroupCode"), HiddenField)
            'Dim txtExistingBankTokenGroupDetailSysNo As HiddenField = CType(rowExisting.FindControl("txtExistingBankTokenGroupDetailSysNo"), HiddenField)
            'Dim txtExistingBankTokenAccessRightCode As HiddenField = CType(rowExisting.FindControl("txtExistingBankTokenAccessRightCode"), HiddenField)

            If objBankTokenItem.BankToken_CompanyGroup_Code = lstBankTokenGroupID.SelectedValue Then
                For Each row In gvwBankTokenGroupDetails.Rows
                    Dim txtBankTokenGroupDetailSysNo As HiddenField = CType(row.FindControl("txtBankTokenGroupDetailSysNo"), HiddenField)
                    If txtBankTokenGroupDetailSysNo.Value = objBankTokenItem.BankToken_GroupDetail_SysNo Then
                        Dim cb As CheckBox
                        If objBankTokenItem.BankToken_AccessRight_Code = GeneralManager.GetBankTokenAccessAdministrator Then
                            cb = CType(row.FindControl("cbAdministrator"), CheckBox)
                        ElseIf objBankTokenItem.BankToken_AccessRight_Code = GeneralManager.GetBankTokenAccessApprover Then
                            cb = CType(row.FindControl("cbApprover"), CheckBox)
                        ElseIf objBankTokenItem.BankToken_AccessRight_Code = GeneralManager.GetBankTokenAccessPreparer Then
                            cb = CType(row.FindControl("cbPreparer"), CheckBox)
                        Else
                            cb = CType(row.FindControl("cbViewer"), CheckBox)
                        End If
                        ' If objBankTokenItem.BankToken_Action_Code = GeneralManager.GetRequestItemBankTokenStatusAdd Then
                        cb.Checked = True
                        cb.Enabled = False
                        Exit For
                        'ElseIf objBankTokenItem.BankToken_Action_Code = GeneralManager.GetRequestItemBankTokenStatusRevoke Then
                        '  cb.Checked = True
                        '  cb.Enabled = False
                        '  Exit For


                        'End If
                    End If
                Next

            End If
        Next


        Dim mpeBankTokenGroupSelection As AjaxControlToolkit.ModalPopupExtender = CType(frmRequestItem.FindControl("mpeBankTokenGroupSelection"), AjaxControlToolkit.ModalPopupExtender)
        mpeBankTokenGroupSelection.Show()
    End Sub

    Protected Sub lstBankTokenSearchBank_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim txtBankTokenSearchCompanyValue As HiddenField = CType(frmRequestItem.FindControl("txtBankTokenSearchCompanyValue"), HiddenField)
        Dim txtBankTokenSearchBankValue As HiddenField = CType(frmRequestItem.FindControl("txtBankTokenSearchBankValue"), HiddenField)

        Dim lstBankTokenSearchBank As DropDownList = CType(sender, DropDownList)
        If frmRequestItem.CurrentMode <> FormViewMode.Insert Then
            lstBankTokenSearchBank = CType(frmRequestItem.FindControl("lstBankTokenSearchBankEdit"), DropDownList)
            txtBankTokenSearchCompanyValue = CType(frmRequestItem.FindControl("txtBankTokenSearchCompanyValueEdit"), HiddenField)
            txtBankTokenSearchBankValue = CType(frmRequestItem.FindControl("txtBankTokenSearchBankValueEdit"), HiddenField)
        End If
        If lstBankTokenSearchBank.Items.Count > 0 Then
            If (lstBankTokenSearchBank.Items(0).Value <> "") Then
                lstBankTokenSearchBank.Items.Insert(0, New ListItem(Resources.Caption.DropdownAllRecords, "ALLXXX"))
                'lstBankTokenSearchBank.Items.Insert(0, New ListItem(Resources.Caption.DropDownSelectOneRecord, ""))
            Else
                lstBankTokenSearchBank.Items(0).Text = Resources.Caption.DropdownAllRecords
            End If
        Else
            lstBankTokenSearchBank.Items.Insert(0, New ListItem(Resources.Caption.DropdownAllRecords, "ALLXXX"))
            'lstBankTokenSearchBank.Items.Insert(0, New ListItem(Resources.Caption.DropDownSelectOneRecord, ""))
        End If
        lstBankTokenSearchBank.SelectedIndex = 0
        txtBankTokenSearchBank.Value = ""
        txtBankTokenSearchBankValue.Value = ""
    End Sub

    Protected Sub lstBankTokenSearchBank_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        If Session("CheckboxReload") = False Then

            Dim lstBankTokenSearchBank As DropDownList = CType(sender, DropDownList)
            Dim lstBankTokenSearchCompany As DropDownList = CType(frmRequestItem.FindControl("lstBankTokenSearchCompany"), DropDownList)
            Dim txtBankTokenSearchCompanyValue As HiddenField = CType(frmRequestItem.FindControl("txtBankTokenSearchCompanyValue"), HiddenField)
            Dim txtBankTokenSearchBankValue As HiddenField = CType(frmRequestItem.FindControl("txtBankTokenSearchBankValue"), HiddenField)
            If frmRequestItem.CurrentMode <> FormViewMode.Insert Then
                lstBankTokenSearchBank = CType(frmRequestItem.FindControl("lstBankTokenSearchBankEdit"), DropDownList)
                lstBankTokenSearchCompany = CType(frmRequestItem.FindControl("lstBankTokenSearchCompanyEdit"), DropDownList)
                txtBankTokenSearchCompanyValue = CType(frmRequestItem.FindControl("txtBankTokenSearchCompanyValueEdit"), HiddenField)
                txtBankTokenSearchBankValue = CType(frmRequestItem.FindControl("txtBankTokenSearchBankValueEdit"), HiddenField)
            End If

            txtBankTokenSearchBankValue.Value = lstBankTokenSearchBank.SelectedValue

            'If txtBankTokenSearchBankValue.Value <> "" Then
            'If txtBankTokenSearchCompanyValue.Value = "" Then
            txtBankTokenSearchBank.Value = lstBankTokenSearchBank.SelectedValue
            'dtsMasterBankTokenCompany.DataBind()
            'End If
            If txtBankTokenSearchCompanyValue.Value <> txtBankTokenSearchCompany.Value Then
                txtBankTokenSearchCompany.Value = txtBankTokenSearchCompanyValue.Value
                If txtBankTokenSearchCompanyValue.Value = "ALLXXX" Then
                    txtBankTokenSearchCompany.Value = ""
                End If
            End If
            ReloadBankTokenSearchGridview()
            'End If

            'If lstBankTokenSearchCompany.Items.FindByValue(txtBankTokenSearchCompany.Value) IsNot Nothing Then lstBankTokenSearchCompany.SelectedValue = txtBankTokenSearchCompany.Value

        End If
    End Sub

    Protected Sub ReloadBankTokenSearchGridview()
        Dim txtBankTokenSearchCompanyValue As HiddenField = CType(frmRequestItem.FindControl("txtBankTokenSearchCompanyValue"), HiddenField)
        Dim txtBankTokenSearchBankValue As HiddenField = CType(frmRequestItem.FindControl("txtBankTokenSearchBankValue"), HiddenField)

        Dim lstSelectedBankTokenDetail As List(Of RequestItem) = ViewState("BankTokenGroupSelection")
        If lstSelectedBankTokenDetail Is Nothing Then lstSelectedBankTokenDetail = New List(Of RequestItem)
        Dim lstBankTokenSearchBank As DropDownList = CType(frmRequestItem.FindControl("lstBankTokenSearchBank"), DropDownList)
        Dim lstBankTokenSearchCompany As DropDownList = CType(frmRequestItem.FindControl("lstBankTokenSearchCompany"), DropDownList)
        Dim txtEmployeeID As TextBox = CType(frmRequestItem.FindControl("txtEmployeeID"), TextBox)
        Dim gvwBankTokenGroupDetails As GridView = CType(frmRequestItem.FindControl("gvwBankTokenGroupDetails"), GridView)
        If frmRequestItem.CurrentMode <> FormViewMode.Insert Then
            gvwBankTokenGroupDetails = CType(frmRequestItem.FindControl("gvwBankTokenGroupDetailsEdit"), GridView)
            lstBankTokenSearchBank = CType(frmRequestItem.FindControl("lstBankTokenSearchBankEdit"), DropDownList)
            lstBankTokenSearchCompany = CType(frmRequestItem.FindControl("lstBankTokenSearchCompanyEdit"), DropDownList)
            txtBankTokenSearchCompanyValue = CType(frmRequestItem.FindControl("txtBankTokenSearchCompanyValueEdit"), HiddenField)
            txtBankTokenSearchBankValue = CType(frmRequestItem.FindControl("txtBankTokenSearchBankValueEdit"), HiddenField)
        End If
        Dim objMessage As MessageObject = New MessageObject


        'If lstBankTokenSearchBank.Items.FindByValue(txtBankTokenSearchBank.Value) IsNot Nothing Then lstBankTokenSearchBank.SelectedValue = txtBankTokenSearchBank.Value
        'If lstBankTokenSearchCompany.Items.FindByValue(txtBankTokenSearchCompany.Value) IsNot Nothing Then lstBankTokenSearchCompany.SelectedValue = txtBankTokenSearchCompany.Value

        Dim lstBankTokenList As List(Of RequestItem) = New List(Of RequestItem)

        If IIf(txtBankTokenSearchBankValue.Value = "ALLXXX", "", txtBankTokenSearchBankValue.Value) <> "" Or IIf(txtBankTokenSearchCompanyValue.Value = "ALLXXX", "", txtBankTokenSearchCompanyValue.Value) <> "" Then
            lstBankTokenList = ItemBankTokenManager.GetItemBankTokenDetailListForSelection("", IIf(txtBankTokenSearchBankValue.Value = "ALLXXX", "", txtBankTokenSearchBankValue.Value), "", IIf(txtBankTokenSearchCompanyValue.Value = "ALLXXX", "", txtBankTokenSearchCompanyValue.Value), objMessage, "")
        End If
        'Dim objBankTokenGroup As MasterBankTokenEntityGroup = MasterBankTokenEntityGroupManager.GetMasterBankTokenEntityGroup(lstBankTokenGroupID.SelectedValue, objMessage)
        Dim lstBankTokenListForSelection As List(Of RequestItem) = New List(Of RequestItem)
        For Each objBankTokenItem As RequestItem In lstSelectedBankTokenDetail
            Dim blnFound As Boolean = False
            For Each objBankTokenDetails As RequestItem In lstBankTokenListForSelection
                If objBankTokenItem.BankToken_CompanyGroup_Code = objBankTokenDetails.BankToken_CompanyGroup_Code And objBankTokenItem.BankToken_GroupDetail_SysNo = objBankTokenDetails.BankToken_GroupDetail_SysNo Then
                    blnFound = True
                    Exit For
                End If
            Next
            If blnFound = False Then lstBankTokenListForSelection.Add(objBankTokenItem)
        Next
        For Each objBankTokenItem As RequestItem In lstBankTokenList
            Dim blnFound As Boolean = False
            For Each objBankTokenDetails As RequestItem In lstBankTokenListForSelection
                If objBankTokenItem.BankToken_CompanyGroup_Code = objBankTokenDetails.BankToken_CompanyGroup_Code And objBankTokenItem.BankToken_GroupDetail_SysNo = objBankTokenDetails.BankToken_GroupDetail_SysNo Then
                    blnFound = True
                    Exit For
                End If
            Next
            If blnFound = False Then lstBankTokenListForSelection.Add(objBankTokenItem)
        Next
        gvwBankTokenGroupDetails.DataSource = lstBankTokenListForSelection


        SetAccessRightsColumn()
        gvwBankTokenGroupDetails.DataBind()

        'Load already selected token
        Dim lstRequestItem As List(Of RequestItem) = ViewState("BankTokenGroupSelection")
        If lstRequestItem Is Nothing Then lstRequestItem = New List(Of RequestItem)
        For Each objBankTokenItem As RequestItem In lstRequestItem
            For Each objBankTokenDetails As RequestItem In lstBankTokenListForSelection
                If objBankTokenItem.BankToken_CompanyGroup_Code = objBankTokenDetails.BankToken_CompanyGroup_Code Then
                    For Each row In gvwBankTokenGroupDetails.Rows
                        Dim txtBankTokenGroupDetailSysNo As HiddenField = CType(row.FindControl("txtBankTokenGroupDetailSysNo"), HiddenField)
                        If txtBankTokenGroupDetailSysNo.Value = objBankTokenItem.BankToken_GroupDetail_SysNo Then
                            Dim cb As CheckBox
                            If objBankTokenItem.BankToken_AccessRight_Code = GeneralManager.GetBankTokenAccessAdministrator Then
                                cb = CType(row.FindControl("cbAdministrator"), CheckBox)
                            ElseIf objBankTokenItem.BankToken_AccessRight_Code = GeneralManager.GetBankTokenAccessApprover Then
                                cb = CType(row.FindControl("cbApprover"), CheckBox)
                            ElseIf objBankTokenItem.BankToken_AccessRight_Code = GeneralManager.GetBankTokenAccessPreparer Then
                                cb = CType(row.FindControl("cbPreparer"), CheckBox)
                            Else
                                cb = CType(row.FindControl("cbViewer"), CheckBox)
                            End If
                            If objBankTokenItem.BankToken_Action_Code = GeneralManager.GetRequestItemBankTokenStatusAdd Then
                                cb.Checked = True
                                Exit For
                            End If
                        End If
                    Next
                End If
            Next

        Next

        'Disable issued token
        Dim lstExistingBankToken As List(Of RequestItem) = ItemBankTokenManager.GetItemBankTokenListByEmployee(txtEmployeeID.Text, objMessage, "")
        lstExistingBankToken = ViewState("BankTokenGroupExisting")

        If lstExistingBankToken Is Nothing Then lstExistingBankToken = New List(Of RequestItem)
        For Each objBankTokenItem As RequestItem In lstExistingBankToken
            For Each objBankTokenDetails As RequestItem In lstBankTokenListForSelection
                If objBankTokenItem.BankToken_CompanyGroup_Code = objBankTokenDetails.BankToken_CompanyGroup_Code Then
                    For Each row In gvwBankTokenGroupDetails.Rows
                        Dim txtBankTokenGroupDetailSysNo As HiddenField = CType(row.FindControl("txtBankTokenGroupDetailSysNo"), HiddenField)
                        If txtBankTokenGroupDetailSysNo.Value = objBankTokenItem.BankToken_GroupDetail_SysNo Then
                            Dim cb As CheckBox
                            If objBankTokenItem.BankToken_AccessRight_Code = GeneralManager.GetBankTokenAccessAdministrator Then
                                cb = CType(row.FindControl("cbAdministrator"), CheckBox)
                            ElseIf objBankTokenItem.BankToken_AccessRight_Code = GeneralManager.GetBankTokenAccessApprover Then
                                cb = CType(row.FindControl("cbApprover"), CheckBox)
                            ElseIf objBankTokenItem.BankToken_AccessRight_Code = GeneralManager.GetBankTokenAccessPreparer Then
                                cb = CType(row.FindControl("cbPreparer"), CheckBox)
                            Else
                                cb = CType(row.FindControl("cbViewer"), CheckBox)
                            End If
                            'If objBankTokenItem.BankToken_Action_Code = GeneralManager.GetRequestItemBankTokenStatusAdd Then
                            cb.Checked = True
                            cb.Enabled = False
                            Exit For
                            'ElseIf objBankTokenItem.BankToken_Action_Code = GeneralManager.GetRequestItemBankTokenStatusRevoke Then
                            '  cb.Checked = True
                            '  cb.Enabled = False
                            '  Exit For
                            'End If
                        End If
                    Next

                End If
            Next
        Next

        'Else
        'gvwBankTokenGroupDetails.DataSource = lstSelectedBankTokenDetail
        'gvwBankTokenGroupDetails.DataBind()

        'End If

        Dim mpeBankTokenGroupSelection As AjaxControlToolkit.ModalPopupExtender = CType(frmRequestItem.FindControl("mpeBankTokenGroupSelection"), AjaxControlToolkit.ModalPopupExtender)
        mpeBankTokenGroupSelection.Show()
    End Sub

    Protected Sub lstBankTokenSearchCompany_DataBound(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim txtBankTokenSearchCompanyValue As HiddenField = CType(frmRequestItem.FindControl("txtBankTokenSearchCompanyValue"), HiddenField)
        Dim txtBankTokenSearchBankValue As HiddenField = CType(frmRequestItem.FindControl("txtBankTokenSearchBankValue"), HiddenField)

        Dim lstBankTokenSearchCompany As DropDownList = CType(sender, DropDownList)

        If frmRequestItem.CurrentMode <> FormViewMode.Insert Then
            lstBankTokenSearchCompany = CType(frmRequestItem.FindControl("lstBankTokenSearchCompanyEdit"), DropDownList)
            txtBankTokenSearchCompanyValue = CType(frmRequestItem.FindControl("txtBankTokenSearchCompanyValueEdit"), HiddenField)
            txtBankTokenSearchBankValue = CType(frmRequestItem.FindControl("txtBankTokenSearchBankValueEdit"), HiddenField)

        End If
        If lstBankTokenSearchCompany.Items.Count > 0 Then
            If (lstBankTokenSearchCompany.Items(0).Value <> "") Then
                'lstBankTokenSearchCompany.Items.Insert(0, New ListItem(Resources.Caption.DropdownAllRecords, "ALLXXX"))
                lstBankTokenSearchCompany.Items.Insert(0, New ListItem(Resources.Caption.DropDownSelectOneRecord, ""))
            Else
                lstBankTokenSearchCompany.Items(0).Text = Resources.Caption.DropDownSelectOneRecord
            End If
        Else
            'lstBankTokenSearchCompany.Items.Insert(0, New ListItem(Resources.Caption.DropdownAllRecords, "ALLXXX"))
            lstBankTokenSearchCompany.Items.Insert(0, New ListItem(Resources.Caption.DropDownSelectOneRecord, ""))
        End If
        lstBankTokenSearchCompany.SelectedIndex = 0
        txtBankTokenSearchCompanyValue.Value = ""
        txtBankTokenSearchCompany.Value = ""
    End Sub

    Protected Sub lstBankTokenSearchCompany_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        If Session("CheckboxReload") = False Then
            Dim lstBankTokenSearchCompany As DropDownList = CType(sender, DropDownList)
            Dim lstBankTokenSearchBank As DropDownList = CType(frmRequestItem.FindControl("lstBankTokenSearchBank"), DropDownList)
            Dim txtBankTokenSearchCompanyValue As HiddenField = CType(frmRequestItem.FindControl("txtBankTokenSearchCompanyValue"), HiddenField)
            Dim txtBankTokenSearchBankValue As HiddenField = CType(frmRequestItem.FindControl("txtBankTokenSearchBankValue"), HiddenField)
            Dim pnlBankTokenSearchBankFilter As Panel = CType(frmRequestItem.FindControl("pnlBankTokenSearchBankFilter"), Panel)

            If frmRequestItem.CurrentMode <> FormViewMode.Insert Then
                pnlBankTokenSearchBankFilter = CType(frmRequestItem.FindControl("pnlBankTokenSearchBankFilterEdit"), Panel)
                lstBankTokenSearchBank = CType(frmRequestItem.FindControl("lstBankTokenSearchBankEdit"), DropDownList)
                lstBankTokenSearchCompany = CType(frmRequestItem.FindControl("lstBankTokenSearchCompanyEdit"), DropDownList)
                txtBankTokenSearchCompanyValue = CType(frmRequestItem.FindControl("txtBankTokenSearchCompanyValueEdit"), HiddenField)
                txtBankTokenSearchBankValue = CType(frmRequestItem.FindControl("txtBankTokenSearchBankValueEdit"), HiddenField)

            End If
            If txtBankTokenSearchCompanyValue.Value = lstBankTokenSearchCompany.SelectedValue Then Exit Sub

            txtBankTokenSearchCompanyValue.Value = lstBankTokenSearchCompany.SelectedValue
            txtBankTokenSearchBank.Value = ""
            txtBankTokenSearchBankValue.Value = ""
            'If txtBankTokenSearchCompanyValue.Value <> "" Then
            'If txtBankTokenSearchBankValue.Value = "" Then

            txtBankTokenSearchCompany.Value = lstBankTokenSearchCompany.SelectedValue
            If txtBankTokenSearchCompanyValue.Value = "ALLXXX" Then txtBankTokenSearchCompany.Value = ""
            If txtBankTokenSearchCompanyValue.Value = "" Then
                pnlBankTokenSearchBankFilter.Visible = False
            Else
                pnlBankTokenSearchBankFilter.Visible = True
            End If
            dtsMasterBankTokenBank.DataBind()
            'End If
            If txtBankTokenSearchBankValue.Value <> txtBankTokenSearchBank.Value Then
                txtBankTokenSearchBank.Value = txtBankTokenSearchBankValue.Value
                If txtBankTokenSearchBankValue.Value = "ALLXXX" Then
                    txtBankTokenSearchBankValue.Value = ""
                End If
            End If

            ReloadBankTokenSearchGridview()
            'End If

            ' If lstBankTokenSearchBank.Items.FindByValue(txtBankTokenSearchBank.Value) IsNot Nothing Then lstBankTokenSearchBank.SelectedValue = txtBankTokenSearchBank.Value
        End If
    End Sub

    Protected Sub SetAccessRightsColumn()
        Dim gvwBankTokenGroupDetails As GridView = CType(frmRequestItem.FindControl("gvwBankTokenGroupDetails"), GridView)
        If frmRequestItem.CurrentMode <> FormViewMode.Insert Then
            gvwBankTokenGroupDetails = CType(frmRequestItem.FindControl("gvwBankTokenGroupDetailsEdit"), GridView)
        End If
        Dim objMessage As MessageObject = New MessageObject
        Dim lstFilter As List(Of String) = New List(Of String)
        Dim txtEmployeeID As TextBox = CType(frmRequestItem.FindControl("txtEmployeeID"), TextBox)
        Dim pnlBankTokenSearchCompanyFilter As Panel = CType(frmRequestItem.FindControl("pnlBankTokenSearchCompanyFilter"), Panel)
        Dim pnlBankTokenSearchBankFilter As Panel = CType(frmRequestItem.FindControl("pnlBankTokenSearchBankFilter"), Panel)
        Dim pnlBankTokenSearchGroupFilter As Panel = CType(frmRequestItem.FindControl("pnlBankTokenSearchGroupFilter"), Panel)
        If frmRequestItem.CurrentMode <> FormViewMode.Insert Then
            pnlBankTokenSearchCompanyFilter = CType(frmRequestItem.FindControl("pnlBankTokenSearchCompanyFilterEdit"), Panel)
            pnlBankTokenSearchBankFilter = CType(frmRequestItem.FindControl("pnlBankTokenSearchBankFilterEdit"), Panel)
            pnlBankTokenSearchGroupFilter = CType(frmRequestItem.FindControl("pnlBankTokenSearchGroupFilterEdit"), Panel)
        End If

        If UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupAllModules, objMessage) IsNot Nothing Or
           UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupLimitedAdmin, objMessage) IsNot Nothing Then
            lstFilter.Add(GeneralManager.GetItemFilterCommon)
            lstFilter.Add(GeneralManager.GetItemFilterCS)
        End If

        If UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupRequesterCS, objMessage) IsNot Nothing And
            lstFilter.Contains(GeneralManager.GetItemFilterCS) = False Then
            lstFilter.Add(GeneralManager.GetItemFilterCS)
        End If

        If (UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupRequester, objMessage) IsNot Nothing Or
           UserManager.GetUserGroup(GeneralManager.GetCurrentUserID, GeneralManager.GetGroupRequesterCommon, objMessage) IsNot Nothing) And
           lstFilter.Contains(GeneralManager.GetItemFilterCommon) = False Then
            lstFilter.Add(GeneralManager.GetItemFilterCommon)
        End If

        If lstFilter.Contains(GeneralManager.GetItemFilterCS) Then
            gvwBankTokenGroupDetails.Columns(4).Visible = True
            gvwBankTokenGroupDetails.Columns(5).Visible = True
            pnlBankTokenSearchGroupFilter.Visible = True
            pnlBankTokenSearchCompanyFilter.Visible = False
        End If

        If lstFilter.Contains(GeneralManager.GetItemFilterCommon) Then
            gvwBankTokenGroupDetails.Columns(6).Visible = True
            gvwBankTokenGroupDetails.Columns(7).Visible = True
            pnlBankTokenSearchGroupFilter.Visible = False
            pnlBankTokenSearchCompanyFilter.Visible = True
        End If

        'If gvwBankTokenGroupDetails.Columns.Count = 4 Then
        '  Dim lstMaster As List(Of MasterBankTokenEntityGroup) = MasterBankTokenEntityGroupManager.GetMasterBankTokenAccessRightList(objMessage)
        '  For Each objMaster In lstMaster
        '    'Dim objCheckboxField As CheckBoxField = New CheckBoxField
        '    'objCheckboxField.HeaderText = objMaster.Description
        '    If lstFilter.Contains(objMaster.Access_FilterCode) Then
        '      Dim objField As TemplateField = New TemplateField
        '      objField.HeaderText = objMaster.Access_Desc
        '      objField.FooterText = objMaster.Access_Code
        '      gvwBankTokenGroupDetails.Columns.Add(objField)
        '    End If
        '  Next
        'End If
    End Sub

    Protected Sub gvwBankTokenGroupDetailsEdit_DataBound(sender As Object, e As EventArgs)
        Dim gvwBankTokenGroupDetails As GridView = CType(sender, GridView)
        Dim objMessage As MessageObject = New MessageObject


    End Sub

    Protected Sub gvwBankTokenRequestDetail_DataBound(sender As Object, e As EventArgs)
        Dim gvwBankTokenRequestDetail As GridView = CType(sender, GridView)
        Dim objMessage As MessageObject = New MessageObject

        Dim btnLockModeRequestItem As Button = CType(frmRequestItem.FindControl("btnLockModeRequestItem"), Button)

        If gvwBankTokenRequestDetail IsNot Nothing Then
            For i = 0 To gvwBankTokenRequestDetail.Rows.Count - 1
                Dim btnRemoveBankTokenRequestDetail As ImageButton = CType(gvwBankTokenRequestDetail.Rows(i).FindControl("btnRemoveBankTokenRequestDetail"), ImageButton)
                If btnLockModeRequestItem Is Nothing Then
                    btnRemoveBankTokenRequestDetail.Visible = True
                Else
                    If btnLockModeRequestItem.CommandArgument = "View" Then
                        btnRemoveBankTokenRequestDetail.Visible = True
                    Else
                        btnRemoveBankTokenRequestDetail.Visible = False
                    End If
                End If
            Next
        End If




    End Sub

    Protected Function is_Request_Item_BankToken_Active(groupDetailSysNo As String, access As String, bankCode As String) As Boolean
        Dim txtEmployeeID As TextBox = CType(frmRequestItem.FindControl("txtEmployeeID"), TextBox)
        Dim objMessage As New MessageObject()

        Try
            Dim ds As DataSet = RequestItemDB.get_Request_Item_BankToken_Active(txtEmployeeID.Text.Trim(), groupDetailSysNo, access, bankCode, objMessage)

            If ds IsNot Nothing AndAlso ds.Tables.Count > 0 AndAlso ds.Tables(0).Rows.Count > 0 Then
                Return True
            End If
        Catch ex As Exception

        End Try

        Return False
    End Function

    Protected Sub gvwBankTokenGroupDetails_RowDataBound(sender As Object, e As GridViewRowEventArgs)

        If e.Row.RowType = DataControlRowType.Header Then
            e.Row.Cells(0).Text = Resources.Caption.Company
            e.Row.Cells(1).Text = Resources.Caption.Bank
            e.Row.Cells(2).Text = Resources.Caption.BankLocation
            e.Row.Cells(3).Text = Resources.Caption.Company
            e.Row.Cells(4).Text = Resources.Caption.Approver
            e.Row.Cells(5).Text = Resources.Caption.Administrator
            e.Row.Cells(6).Text = Resources.Caption.Preparer
            e.Row.Cells(7).Text = Resources.Caption.Viewer
        End If

    End Sub




    Protected Sub gvwExistingBankToken_Sort(ByVal sender As Object, ByVal e As GridViewSortEventArgs)
        Dim gvwExistingBankToken As GridView = CType(sender, GridView)
        Dim strDirection As String

        Select Case e.SortDirection
            Case "1" 'desc
                strDirection = " ▼"
            Case Else 'asc
                strDirection = " ▲"
        End Select

        For i = 0 To gvwExistingBankToken.Columns.Count - 1
            gvwExistingBankToken.Columns(i).HeaderText = gvwExistingBankToken.Columns(i).HeaderText.Replace(" ▼", "").Replace(" ▲", "")
        Next

        Select Case e.SortExpression
            Case "BankToken_RefNo"
                gvwExistingBankToken.Columns(0).HeaderText = gvwExistingBankToken.Columns(0).HeaderText + strDirection
            Case "BankToken_Company_Desc"
                gvwExistingBankToken.Columns(1).HeaderText = gvwExistingBankToken.Columns(1).HeaderText + strDirection
            Case "BankToken_Bank_Desc"
                gvwExistingBankToken.Columns(2).HeaderText = gvwExistingBankToken.Columns(2).HeaderText + strDirection
            Case "BankToken_BankLocation_Desc"
                gvwExistingBankToken.Columns(3).HeaderText = gvwExistingBankToken.Columns(3).HeaderText + strDirection
            Case "BankToken_AccessRight_Desc"
                gvwExistingBankToken.Columns(4).HeaderText = gvwExistingBankToken.Columns(4).HeaderText + strDirection
            Case Else
                gvwExistingBankToken.Columns(1).HeaderText = gvwExistingBankToken.Columns(1).HeaderText + strDirection
        End Select

    End Sub


    Protected Sub gvwExistingBankToken_RowDataBound(sender As Object, e As GridViewRowEventArgs)
        If e.Row.RowType = DataControlRowType.DataRow Then
            Dim objBankTokenRequestItem As RequestItem = e.Row.DataItem
            Dim btnRemoveExistingBankToken As Button = CType(e.Row.FindControl("btnRemoveExistingBankToken"), Button)
            Dim lstRequestItemDetail As List(Of RequestItem) = ViewState("BankTokenGroupSelection")
            btnRemoveExistingBankToken.Text = Resources.Caption.ButtonRemove
            If gvwBankTokenGroupDetails IsNot Nothing Then
                If gvwBankTokenGroupDetails.Columns(4).Visible = False And (objBankTokenRequestItem.BankToken_AccessRight_Code = GeneralManager.GetBankTokenAccessAdministrator Or objBankTokenRequestItem.BankToken_AccessRight_Code = GeneralManager.GetBankTokenAccessApprover) Then
                    btnRemoveExistingBankToken.Visible = False
                    Exit Sub
                ElseIf gvwBankTokenGroupDetails.Columns(6).Visible = False And (objBankTokenRequestItem.BankToken_AccessRight_Code = GeneralManager.GetBankTokenAccessViewer Or objBankTokenRequestItem.BankToken_AccessRight_Code = GeneralManager.GetBankTokenAccessPreparer) Then
                    btnRemoveExistingBankToken.Visible = False
                    Exit Sub
                End If
            Else
                If gvwBankTokenGroupDetailsEdit.Columns(4).Visible = False And (objBankTokenRequestItem.BankToken_AccessRight_Code = GeneralManager.GetBankTokenAccessAdministrator Or objBankTokenRequestItem.BankToken_AccessRight_Code = GeneralManager.GetBankTokenAccessApprover) Then
                    btnRemoveExistingBankToken.Visible = False
                    Exit Sub
                ElseIf gvwBankTokenGroupDetailsEdit.Columns(6).Visible = False And (objBankTokenRequestItem.BankToken_AccessRight_Code = GeneralManager.GetBankTokenAccessViewer Or objBankTokenRequestItem.BankToken_AccessRight_Code = GeneralManager.GetBankTokenAccessPreparer) Then
                    btnRemoveExistingBankToken.Visible = False
                    Exit Sub
                End If
            End If

            If lstRequestItemDetail IsNot Nothing Then
                For Each objRequestItemDetails In lstRequestItemDetail
                    If objRequestItemDetails.BankToken_GroupDetail_SysNo = objBankTokenRequestItem.BankToken_GroupDetail_SysNo And objRequestItemDetails.BankToken_AccessRight_Code = objBankTokenRequestItem.BankToken_AccessRight_Code Then
                        btnRemoveExistingBankToken.Visible = False
                        Exit For
                    End If
                Next
            End If
        ElseIf e.Row.RowType = DataControlRowType.Header Then
            e.Row.Cells(0).Text = Resources.Caption.BankTokenSerialNo
            e.Row.Cells(1).Text = Resources.Caption.Bank
            e.Row.Cells(2).Text = Resources.Caption.BankLocation
            e.Row.Cells(3).Text = Resources.Caption.Company
            e.Row.Cells(4).Text = Resources.Caption.CurrentAccess
            e.Row.Cells(5).Text = "Bank Token Type"
            e.Row.Cells(6).Text = Resources.Caption.Action
        End If
    End Sub

    Protected Sub gvwExistingBankToken_DataBound(sender As Object, e As EventArgs)
        Dim gvwExistingBankToken As GridView = CType(sender, GridView)
        Dim btnLockModeRequestItem As Button = CType(frmRequestItem.FindControl("btnLockModeRequestItem"), Button)

        Dim objMessage As MessageObject = New MessageObject
        If gvwExistingBankToken IsNot Nothing Then
            For i = 0 To gvwExistingBankToken.Rows.Count - 1
                Dim btnRemoveExistingBankToken As Button = CType(gvwExistingBankToken.Rows(i).FindControl("btnRemoveExistingBankToken"), Button)
                If btnLockModeRequestItem Is Nothing Then
                    btnRemoveExistingBankToken.Visible = True
                Else
                    If btnLockModeRequestItem.CommandArgument = "View" Then
                        btnRemoveExistingBankToken.Visible = True
                    Else
                        btnRemoveExistingBankToken.Visible = False
                    End If
                End If
            Next
        End If



    End Sub


    Protected Sub cb_CheckedChanged(sender As Object, e As EventArgs)
        Dim lstRequestItem As List(Of RequestItem) = ViewState("BankTokenGroupSelection")
        Dim txtBankTokenBankCode As HiddenField = CType(sender.Parent.FindControl("txtBankTokenBankCode"), HiddenField)
        Dim txtBankTokenLocationCode As HiddenField = CType(sender.Parent.FindControl("txtBankTokenLocationCode"), HiddenField)
        Dim txtBankTokenCompanyCode As HiddenField = CType(sender.Parent.FindControl("txtBankTokenCompanyCode"), HiddenField)
        If lstRequestItem Is Nothing Then lstRequestItem = New List(Of RequestItem)
        Dim objRequestItem As RequestItem = New RequestItem
        Dim cb As CheckBox = CType(sender, CheckBox)
        If cb.HasAttributes Then
            If cb.Checked = True Then
                objRequestItem.BankToken_AccessRight_Code = cb.Attributes("ID")
                objRequestItem.BankToken_Bank_Code = txtBankTokenBankCode.Value
            End If
        End If
    End Sub

    Protected Sub cbApprover_CheckedChanged(sender As Object, e As EventArgs)
        Dim lstBankTokenGroupID As DropDownList = CType(frmRequestItem.FindControl("lstBankTokenGroupID"), DropDownList)

        Dim lstRequestItem As List(Of RequestItem) = ViewState("BankTokenGroupSelection")
        Dim txtBankTokenBankCode As HiddenField = CType(sender.Parent.FindControl("txtBankTokenBankCode"), HiddenField)
        Dim txtBankTokenGroupDetailSysNo As HiddenField = CType(sender.Parent.FindControl("txtBankTokenGroupDetailSysNo"), HiddenField)
        Dim txtBankTokenLocationCode As HiddenField = CType(sender.Parent.FindControl("txtBankTokenLocationCode"), HiddenField)
        Dim txtBankTokenCompanyCode As HiddenField = CType(sender.Parent.FindControl("txtBankTokenCompanyCode"), HiddenField)
        Dim txtBankTokenCompanyGroupCode As HiddenField = CType(sender.Parent.FindControl("txtBankTokenCompanyGroupCode"), HiddenField)

        Dim lblBankTokenBank As Label = CType(sender.Parent.FindControl("lblBankTokenBank"), Label)
        Dim lblBankTokenLocation As Label = CType(sender.Parent.FindControl("lblBankTokenLocation"), Label)
        Dim lblBankTokenCompany As Label = CType(sender.Parent.FindControl("lblBankTokenCompany"), Label)
        Dim txtBankTokenCompanyGroupName As HiddenField = CType(sender.Parent.FindControl("txtBankTokenCompanyGroupName"), HiddenField)

        If frmRequestItem.CurrentMode <> FormViewMode.Insert Then
            lstBankTokenGroupID = CType(frmRequestItem.FindControl("lstBankTokenGroupIDEdit"), DropDownList)
        End If

        If lstRequestItem Is Nothing Then lstRequestItem = New List(Of RequestItem)
        Dim objRequestItem As RequestItem = New RequestItem
        Dim cb As CheckBox = CType(sender, CheckBox)
        Dim objMessage As MessageObject = New MessageObject
        If cb.Checked = True Then
            objRequestItem.BankToken_AccessRight_Code = GeneralManager.GetBankTokenAccessApprover
            objRequestItem.BankToken_AccessRight_Desc = MasterManager.GetMaster(GeneralManager.GetBankTokenAccessApprover, "SYSBANKTOKENACCESSRIGHT", objMessage).Description
            objRequestItem.BankToken_CompanyGroup_Code = txtBankTokenCompanyGroupCode.Value
            objRequestItem.BankToken_CompanyGroup_Desc = txtBankTokenCompanyGroupName.Value
            objRequestItem.BankToken_GroupDetail_SysNo = txtBankTokenGroupDetailSysNo.Value
            objRequestItem.BankToken_Bank_Code = txtBankTokenBankCode.Value
            objRequestItem.BankToken_Bank_Desc = lblBankTokenBank.Text
            objRequestItem.BankToken_BankLocation_Code = txtBankTokenLocationCode.Value
            objRequestItem.BankToken_BankLocation_Desc = lblBankTokenLocation.Text
            objRequestItem.BankToken_Company_Code = txtBankTokenCompanyCode.Value
            objRequestItem.BankToken_Company_Desc = HttpUtility.HtmlDecode(lblBankTokenCompany.Text)
            objRequestItem.BankToken_Action_Code = GeneralManager.GetRequestItemBankTokenStatusAdd
            objRequestItem.BankToken_Action_Desc = MasterManager.GetMaster(GeneralManager.GetRequestItemBankTokenStatusAdd, "SYSREQUESTITEMBANKTOKENSTATUS", objMessage).Description
            lstRequestItem.Add(objRequestItem)
        Else
            For Each objRequestItem In lstRequestItem
                If objRequestItem.BankToken_AccessRight_Code = GeneralManager.GetBankTokenAccessApprover And
                  objRequestItem.BankToken_Bank_Code = txtBankTokenBankCode.Value And
                  objRequestItem.BankToken_BankLocation_Code = txtBankTokenLocationCode.Value And
                  objRequestItem.BankToken_Company_Code = txtBankTokenCompanyCode.Value Then
                    lstRequestItem.Remove(objRequestItem)
                    Exit For
                End If
            Next
        End If

        ViewState("BankTokenGroupSelection") = lstRequestItem

    End Sub

    Protected Sub cbAdministrator_CheckedChanged(sender As Object, e As EventArgs)
        Dim lstBankTokenGroupID As DropDownList = CType(frmRequestItem.FindControl("lstBankTokenGroupID"), DropDownList)

        Dim lstRequestItem As List(Of RequestItem) = ViewState("BankTokenGroupSelection")
        Dim txtBankTokenGroupDetailSysNo As HiddenField = CType(sender.Parent.FindControl("txtBankTokenGroupDetailSysNo"), HiddenField)
        Dim txtBankTokenBankCode As HiddenField = CType(sender.Parent.FindControl("txtBankTokenBankCode"), HiddenField)
        Dim txtBankTokenLocationCode As HiddenField = CType(sender.Parent.FindControl("txtBankTokenLocationCode"), HiddenField)
        Dim txtBankTokenCompanyCode As HiddenField = CType(sender.Parent.FindControl("txtBankTokenCompanyCode"), HiddenField)
        Dim txtBankTokenCompanyGroupCode As HiddenField = CType(sender.Parent.FindControl("txtBankTokenCompanyGroupCode"), HiddenField)

        Dim lblBankTokenBank As Label = CType(sender.Parent.FindControl("lblBankTokenBank"), Label)
        Dim lblBankTokenLocation As Label = CType(sender.Parent.FindControl("lblBankTokenLocation"), Label)
        Dim lblBankTokenCompany As Label = CType(sender.Parent.FindControl("lblBankTokenCompany"), Label)
        Dim txtBankTokenCompanyGroupName As HiddenField = CType(sender.Parent.FindControl("txtBankTokenCompanyGroupName"), HiddenField)

        If frmRequestItem.CurrentMode <> FormViewMode.Insert Then
            lstBankTokenGroupID = CType(frmRequestItem.FindControl("lstBankTokenGroupIDEdit"), DropDownList)
        End If

        If lstRequestItem Is Nothing Then lstRequestItem = New List(Of RequestItem)
        Dim objRequestItem As RequestItem = New RequestItem
        Dim cb As CheckBox = CType(sender, CheckBox)
        Dim objMessage As MessageObject = New MessageObject
        If cb.Checked = True Then
            objRequestItem.BankToken_AccessRight_Code = GeneralManager.GetBankTokenAccessAdministrator
            objRequestItem.BankToken_AccessRight_Desc = MasterManager.GetMaster(GeneralManager.GetBankTokenAccessAdministrator, "SYSBANKTOKENACCESSRIGHT", objMessage).Description
            objRequestItem.BankToken_CompanyGroup_Code = txtBankTokenCompanyGroupCode.Value
            objRequestItem.BankToken_CompanyGroup_Desc = txtBankTokenCompanyGroupName.Value
            objRequestItem.BankToken_GroupDetail_SysNo = txtBankTokenGroupDetailSysNo.Value
            objRequestItem.BankToken_Bank_Code = txtBankTokenBankCode.Value
            objRequestItem.BankToken_Bank_Desc = lblBankTokenBank.Text
            objRequestItem.BankToken_BankLocation_Code = txtBankTokenLocationCode.Value
            objRequestItem.BankToken_BankLocation_Desc = lblBankTokenLocation.Text
            objRequestItem.BankToken_Company_Code = txtBankTokenCompanyCode.Value
            objRequestItem.BankToken_Company_Desc = HttpUtility.HtmlDecode(lblBankTokenCompany.Text)
            objRequestItem.BankToken_Action_Code = GeneralManager.GetRequestItemBankTokenStatusAdd
            objRequestItem.BankToken_Action_Desc = MasterManager.GetMaster(GeneralManager.GetRequestItemBankTokenStatusAdd, "SYSREQUESTITEMBANKTOKENSTATUS", objMessage).Description
            lstRequestItem.Add(objRequestItem)
        Else
            For Each objRequestItem In lstRequestItem
                If objRequestItem.BankToken_AccessRight_Code = GeneralManager.GetBankTokenAccessAdministrator And
                  objRequestItem.BankToken_Bank_Code = txtBankTokenBankCode.Value And
                  objRequestItem.BankToken_BankLocation_Code = txtBankTokenLocationCode.Value And
                  objRequestItem.BankToken_Company_Code = txtBankTokenCompanyCode.Value Then
                    lstRequestItem.Remove(objRequestItem)
                    Exit For
                End If
            Next
        End If

        ViewState("BankTokenGroupSelection") = lstRequestItem
    End Sub

    Protected Sub cbPreparer_CheckedChanged(sender As Object, e As EventArgs)
        Dim lstBankTokenGroupID As DropDownList = CType(frmRequestItem.FindControl("lstBankTokenGroupID"), DropDownList)
        Dim lstRequestItem As List(Of RequestItem) = ViewState("BankTokenGroupSelection")
        Dim txtBankTokenGroupDetailSysNo As HiddenField = CType(sender.Parent.FindControl("txtBankTokenGroupDetailSysNo"), HiddenField)
        Dim txtBankTokenBankCode As HiddenField = CType(sender.Parent.FindControl("txtBankTokenBankCode"), HiddenField)
        Dim txtBankTokenLocationCode As HiddenField = CType(sender.Parent.FindControl("txtBankTokenLocationCode"), HiddenField)
        Dim txtBankTokenCompanyCode As HiddenField = CType(sender.Parent.FindControl("txtBankTokenCompanyCode"), HiddenField)
        Dim txtBankTokenCompanyGroupCode As HiddenField = CType(sender.Parent.FindControl("txtBankTokenCompanyGroupCode"), HiddenField)

        Dim lblBankTokenBank As Label = CType(sender.Parent.FindControl("lblBankTokenBank"), Label)
        Dim lblBankTokenLocation As Label = CType(sender.Parent.FindControl("lblBankTokenLocation"), Label)
        Dim lblBankTokenCompany As Label = CType(sender.Parent.FindControl("lblBankTokenCompany"), Label)
        Dim txtBankTokenCompanyGroupName As HiddenField = CType(sender.Parent.FindControl("txtBankTokenCompanyGroupName"), HiddenField)

        If frmRequestItem.CurrentMode <> FormViewMode.Insert Then
            lstBankTokenGroupID = CType(frmRequestItem.FindControl("lstBankTokenGroupIDEdit"), DropDownList)
        End If

        If lstRequestItem Is Nothing Then lstRequestItem = New List(Of RequestItem)
        Dim objRequestItem As RequestItem = New RequestItem
        Dim cb As CheckBox = CType(sender, CheckBox)
        Dim objMessage As MessageObject = New MessageObject
        If cb.Checked = True Then
            objRequestItem.BankToken_AccessRight_Code = GeneralManager.GetBankTokenAccessPreparer
            objRequestItem.BankToken_AccessRight_Desc = MasterManager.GetMaster(GeneralManager.GetBankTokenAccessPreparer, "SYSBANKTOKENACCESSRIGHT", objMessage).Description
            objRequestItem.BankToken_GroupDetail_SysNo = txtBankTokenGroupDetailSysNo.Value
            objRequestItem.BankToken_CompanyGroup_Code = txtBankTokenCompanyGroupCode.Value
            objRequestItem.BankToken_CompanyGroup_Desc = txtBankTokenCompanyGroupName.Value
            objRequestItem.BankToken_GroupDetail_SysNo = txtBankTokenGroupDetailSysNo.Value
            objRequestItem.BankToken_Bank_Code = txtBankTokenBankCode.Value
            objRequestItem.BankToken_Bank_Desc = lblBankTokenBank.Text
            objRequestItem.BankToken_BankLocation_Code = txtBankTokenLocationCode.Value
            objRequestItem.BankToken_BankLocation_Desc = lblBankTokenLocation.Text
            objRequestItem.BankToken_Company_Code = txtBankTokenCompanyCode.Value
            objRequestItem.BankToken_Company_Desc = HttpUtility.HtmlDecode(lblBankTokenCompany.Text)
            objRequestItem.BankToken_Action_Code = GeneralManager.GetRequestItemBankTokenStatusAdd
            objRequestItem.BankToken_Action_Desc = MasterManager.GetMaster(GeneralManager.GetRequestItemBankTokenStatusAdd, "SYSREQUESTITEMBANKTOKENSTATUS", objMessage).Description
            lstRequestItem.Add(objRequestItem)
        Else
            For Each objRequestItem In lstRequestItem
                If objRequestItem.BankToken_AccessRight_Code = GeneralManager.GetBankTokenAccessPreparer And
                  objRequestItem.BankToken_Bank_Code = txtBankTokenBankCode.Value And
                  objRequestItem.BankToken_BankLocation_Code = txtBankTokenLocationCode.Value And
                  objRequestItem.BankToken_Company_Code = txtBankTokenCompanyCode.Value Then
                    lstRequestItem.Remove(objRequestItem)
                    Exit For
                End If
            Next
        End If

        ViewState("BankTokenGroupSelection") = lstRequestItem
        Session("CheckboxReload") = True
        Dim lstBankTokenSearchBank As DropDownList
        Dim lstBankTokenSearchCompany As DropDownList
        Dim udpBankTokenGroupDetails As UpdatePanel = CType(frmRequestItem.FindControl("udpBankTokenGroupDetails"), UpdatePanel)
        Dim udpBankTokenGroupDetailsFilter As UpdatePanel = CType(frmRequestItem.FindControl("udpBankTokenGroupDetailsFilter"), UpdatePanel)
        Dim pnlBankTokenSearchBankFilter As Panel
        If frmRequestItem.CurrentMode <> FormViewMode.Insert Then
            pnlBankTokenSearchBankFilter = CType(frmRequestItem.FindControl("pnlBankTokenSearchBankFilterEdit"), Panel)
            lstBankTokenSearchBank = CType(frmRequestItem.FindControl("pnlBankTokenSearchBankFilterEdit").FindControl("lstBankTokenSearchBankEdit"), DropDownList)
            lstBankTokenSearchCompany = CType(frmRequestItem.FindControl("pnlBankTokenSearchCompanyFilterEdit").FindControl("lstBankTokenSearchCompanyEdit"), DropDownList)
        Else
            pnlBankTokenSearchBankFilter = CType(frmRequestItem.FindControl("pnlBankTokenSearchBankFilter"), Panel)
            lstBankTokenSearchBank = CType(frmRequestItem.FindControl("pnlBankTokenSearchBankFilter").FindControl("lstBankTokenSearchBank"), DropDownList)
            lstBankTokenSearchCompany = CType(frmRequestItem.FindControl("pnlBankTokenSearchCompanyFilter").FindControl("lstBankTokenSearchCompany"), DropDownList)
        End If
        'If lstBankTokenSearchCompany.SelectedIndex <> 0 Then
        lstBankTokenSearchBank.SelectedIndex = 0
        lstBankTokenSearchCompany.SelectedIndex = 0
        pnlBankTokenSearchBankFilter.Visible = False
        udpBankTokenGroupDetails.Update()
        Session("CheckboxReload") = False
        'Dim mpeBankTokenGroupSelection As AjaxControlToolkit.ModalPopupExtender = CType(frmRequestItem.FindControl("mpeBankTokenGroupSelection"), AjaxControlToolkit.ModalPopupExtender)
        'mpeBankTokenGroupSelection.Show()
        'End If

    End Sub

    Protected Sub cbViewer_CheckedChanged(sender As Object, e As EventArgs)
        Dim lstBankTokenGroupID As DropDownList = CType(frmRequestItem.FindControl("lstBankTokenGroupID"), DropDownList)

        Dim lstRequestItem As List(Of RequestItem) = ViewState("BankTokenGroupSelection")
        Dim txtBankTokenGroupDetailSysNo As HiddenField = CType(sender.Parent.FindControl("txtBankTokenGroupDetailSysNo"), HiddenField)
        Dim txtBankTokenBankCode As HiddenField = CType(sender.Parent.FindControl("txtBankTokenBankCode"), HiddenField)
        Dim txtBankTokenLocationCode As HiddenField = CType(sender.Parent.FindControl("txtBankTokenLocationCode"), HiddenField)
        Dim txtBankTokenCompanyCode As HiddenField = CType(sender.Parent.FindControl("txtBankTokenCompanyCode"), HiddenField)
        Dim txtBankTokenCompanyGroupCode As HiddenField = CType(sender.Parent.FindControl("txtBankTokenCompanyGroupCode"), HiddenField)

        Dim lblBankTokenBank As Label = CType(sender.Parent.FindControl("lblBankTokenBank"), Label)
        Dim lblBankTokenLocation As Label = CType(sender.Parent.FindControl("lblBankTokenLocation"), Label)
        Dim lblBankTokenCompany As Label = CType(sender.Parent.FindControl("lblBankTokenCompany"), Label)
        Dim txtBankTokenCompanyGroupName As HiddenField = CType(sender.Parent.FindControl("txtBankTokenCompanyGroupName"), HiddenField)

        If frmRequestItem.CurrentMode <> FormViewMode.Insert Then
            lstBankTokenGroupID = CType(frmRequestItem.FindControl("lstBankTokenGroupIDEdit"), DropDownList)
        End If

        If lstRequestItem Is Nothing Then lstRequestItem = New List(Of RequestItem)
        Dim objRequestItem As RequestItem = New RequestItem
        Dim cb As CheckBox = CType(sender, CheckBox)
        Dim objMessage As MessageObject = New MessageObject

        If cb.Checked = True Then
            objRequestItem.BankToken_AccessRight_Code = GeneralManager.GetBankTokenAccessViewer
            objRequestItem.BankToken_AccessRight_Desc = MasterManager.GetMaster(GeneralManager.GetBankTokenAccessViewer, "SYSBANKTOKENACCESSRIGHT", objMessage).Description
            objRequestItem.BankToken_GroupDetail_SysNo = txtBankTokenGroupDetailSysNo.Value
            objRequestItem.BankToken_CompanyGroup_Code = txtBankTokenCompanyGroupCode.Value
            objRequestItem.BankToken_CompanyGroup_Desc = txtBankTokenCompanyGroupName.Value
            objRequestItem.BankToken_Bank_Code = txtBankTokenBankCode.Value
            objRequestItem.BankToken_Bank_Desc = lblBankTokenBank.Text
            objRequestItem.BankToken_BankLocation_Code = txtBankTokenLocationCode.Value
            objRequestItem.BankToken_BankLocation_Desc = lblBankTokenLocation.Text
            objRequestItem.BankToken_Company_Code = txtBankTokenCompanyCode.Value
            objRequestItem.BankToken_Company_Desc = HttpUtility.HtmlDecode(lblBankTokenCompany.Text)
            objRequestItem.BankToken_Action_Code = GeneralManager.GetRequestItemBankTokenStatusAdd
            objRequestItem.BankToken_Action_Desc = MasterManager.GetMaster(GeneralManager.GetRequestItemBankTokenStatusAdd, "SYSREQUESTITEMBANKTOKENSTATUS", objMessage).Description
            lstRequestItem.Add(objRequestItem)
        Else
            For Each objRequestItem In lstRequestItem
                If objRequestItem.BankToken_AccessRight_Code = GeneralManager.GetBankTokenAccessViewer And
                  objRequestItem.BankToken_Bank_Code = txtBankTokenBankCode.Value And
                  objRequestItem.BankToken_BankLocation_Code = txtBankTokenLocationCode.Value And
                  objRequestItem.BankToken_Company_Code = txtBankTokenCompanyCode.Value Then
                    lstRequestItem.Remove(objRequestItem)
                    Exit For
                End If
            Next
        End If

        ViewState("BankTokenGroupSelection") = lstRequestItem
        Session("CheckboxReload") = True
        Dim lstBankTokenSearchBank As DropDownList
        Dim lstBankTokenSearchCompany As DropDownList
        Dim udpBankTokenGroupDetails As UpdatePanel = CType(frmRequestItem.FindControl("udpBankTokenGroupDetails"), UpdatePanel)
        Dim udpBankTokenGroupDetailsFilter As UpdatePanel = CType(frmRequestItem.FindControl("udpBankTokenGroupDetailsFilter"), UpdatePanel)
        Dim pnlBankTokenSearchBankFilter As Panel
        If frmRequestItem.CurrentMode <> FormViewMode.Insert Then
            pnlBankTokenSearchBankFilter = CType(frmRequestItem.FindControl("pnlBankTokenSearchBankFilterEdit"), Panel)
            lstBankTokenSearchBank = CType(frmRequestItem.FindControl("lstBankTokenSearchBankEdit"), DropDownList)
            lstBankTokenSearchCompany = CType(frmRequestItem.FindControl("lstBankTokenSearchCompanyEdit"), DropDownList)
        Else
            pnlBankTokenSearchBankFilter = CType(frmRequestItem.FindControl("pnlBankTokenSearchBankFilter"), Panel)
            lstBankTokenSearchBank = CType(frmRequestItem.FindControl("pnlBankTokenSearchBankFilter").FindControl("lstBankTokenSearchBank"), DropDownList)
            lstBankTokenSearchCompany = CType(frmRequestItem.FindControl("pnlBankTokenSearchCompanyFilter").FindControl("lstBankTokenSearchCompany"), DropDownList)

        End If
        lstBankTokenSearchBank.SelectedIndex = 0
        lstBankTokenSearchCompany.SelectedIndex = 0
        pnlBankTokenSearchBankFilter.Visible = False
        udpBankTokenGroupDetails.Update()
        Session("CheckboxReload") = False
        'Dim mpeBankTokenGroupSelection As AjaxControlToolkit.ModalPopupExtender = CType(frmRequestItem.FindControl("mpeBankTokenGroupSelection"), AjaxControlToolkit.ModalPopupExtender)
        'mpeBankTokenGroupSelection.Show()
    End Sub

    Protected Sub rptRoleDetails_ItemDataBound(Sender As Object, e As RepeaterItemEventArgs)
        If (e.Item.ItemType = ListItemType.Item) Or
               (e.Item.ItemType = ListItemType.AlternatingItem) Then
            Dim lblRoleDetailsGroupIDTitle As Label = CType(e.Item.FindControl("lblRoleDetailsGroupIDTitle"), Label)
            Dim lblRoleDetailsBankTitle As Label = CType(e.Item.FindControl("lblRoleDetailsBankTitle"), Label)
            Dim lblRoleDetailsLocationTitle As Label = CType(e.Item.FindControl("lblRoleDetailsLocationTitle"), Label)
            Dim lblRoleDetailsCompanyTitle As Label = CType(e.Item.FindControl("lblRoleDetailsCompanyTitle"), Label)
            Dim txtEmployeeID As TextBox = CType(frmRequestItem.FindControl("txtEmployeeID"), TextBox)
            Dim txtEmployeeName As TextBox = CType(frmRequestItem.FindControl("txtEmployeeName"), TextBox)
            Dim lstBankTokenRoleList As List(Of RequestItem) = New List(Of RequestItem)
            Dim objItemBankToken As RequestItem = New RequestItem
            Dim objMessage As MessageObject = New MessageObject

            '--set language
            lblRoleDetailsGroupIDTitle.Text = Resources.Caption.GroupID
            lblRoleDetailsBankTitle.Text = Resources.Caption.Bank
            lblRoleDetailsLocationTitle.Text = Resources.Caption.BankLocation
            lblRoleDetailsCompanyTitle.Text = Resources.Caption.Company

            objItemBankToken = e.Item.DataItem
            objItemBankToken.Employee_ID = txtEmployeeID.Text
            objItemBankToken.Employee_Name = txtEmployeeName.Text
            'If CType(e.Item.DataItem, RequestItem).BankToken_AccessRight_Code = GeneralManager.GetBankTokenAccessApprover Then

            'objItemBankToken.BankToken_Status_Desc = objItemBankToken.BankToken_Status_Desc & " " & objItemBankToken.BankToken_AccessRight_Desc
            lstBankTokenRoleList.Add(objItemBankToken)

            Dim lstExistingAccess As List(Of RequestItem)
            lstExistingAccess = ItemBankTokenManager.GetItemBankTokenEmployeeList(objItemBankToken.BankToken_CompanyGroup_Code, objItemBankToken.BankToken_Bank_Code, objItemBankToken.BankToken_BankLocation_Code, objItemBankToken.BankToken_Company_Code, objMessage, "")
            For Each objExistingAccess In lstExistingAccess
                If objExistingAccess.BankToken_AccessRight_Code <> objItemBankToken.BankToken_AccessRight_Code Then Continue For
                objItemBankToken = New RequestItem
                objItemBankToken.Employee_ID = objExistingAccess.Employee_ID
                objItemBankToken.Employee_Name = objExistingAccess.Employee_Name
                'If CType(e.Item.DataItem, RequestItem).BankToken_AccessRight_Code = GeneralManager.GetBankTokenAccessApprover Then
                objItemBankToken.BankToken_Action_Desc = objExistingAccess.BankToken_Action_Desc & " " & objExistingAccess.BankToken_AccessRight_Desc

                lstBankTokenRoleList.Add(objItemBankToken)
            Next


            Dim gvwRoleDetails As GridView = CType(e.Item.FindControl("gvwRoleDetails"), GridView)
            gvwRoleDetails.DataSource = lstBankTokenRoleList
            gvwRoleDetails.DataBind()
            'End If
        End If
    End Sub

    Protected Sub gvwBankTokenRequestDetail_RowDataBound(sender As Object, e As GridViewRowEventArgs)
        If e.Row.RowType = DataControlRowType.Header Then

            If (e.Row.Cells.Count > 5) Then
                e.Row.Cells(1).Text = Resources.Caption.Company
                e.Row.Cells(2).Text = Resources.Caption.Bank
                e.Row.Cells(3).Text = Resources.Caption.BankLocation
                e.Row.Cells(4).Text = "Bank Token Type"
                e.Row.Cells(5).Text = Resources.Caption.Action
            Else
                e.Row.Cells(1).Text = Resources.Caption.Company
                e.Row.Cells(2).Text = Resources.Caption.Bank
                e.Row.Cells(3).Text = Resources.Caption.BankLocation
                e.Row.Cells(4).Text = Resources.Caption.Action
            End If

        End If
    End Sub

    Protected Sub gvwRoleDetails_RowDataBound(sender As Object, e As GridViewRowEventArgs)
        If e.Row.RowType = DataControlRowType.Header Then
            e.Row.Cells(0).Text = Resources.Caption.EmployeeName
            e.Row.Cells(1).Text = Resources.Caption.EmployeeID
            e.Row.Cells(2).Text = Resources.Caption.Role
        End If
    End Sub

    Protected Sub btnRemoveRequestSubscription_Click(ByVal sender As Object, ByVal e As System.EventArgs)

        Dim lstRequestSubscriptionCategory As DropDownList = CType(sender.parent.parent.FindControl("lstRequestSubscriptionCategory"), DropDownList)
        Dim lstRequestSubscriptionSubCategory As DropDownList = CType(sender.parent.parent.FindControl("lstRequestSubscriptionSubCategory"), DropDownList)
        Dim lstRequestSubscriptionName As DropDownList = CType(sender.parent.parent.FindControl("lstRequestSubscriptionName"), DropDownList)
        Dim lblRequestSubscriptionAction As Label = CType(sender.parent.parent.FindControl("lblRequestSubscriptionAction"), Label)

        Dim item As New SubscriptionItem
        item.Subscription_Category_ID = lstRequestSubscriptionCategory.SelectedValue
        item.Subscription_Subcategory_ID = lstRequestSubscriptionSubCategory.SelectedValue
        item.Subscription_ID = lstRequestSubscriptionName.SelectedValue

        Dim gvwSubscriptionEdit As GridView = CType(sender.parent.parent.parent.parent.parent.FindControl("gvwSubscriptionEdit"), GridView)

        If (lblRequestSubscriptionAction.Text.ToLower = "remove") Then
            bind_gvwSubscriptionEdit(gvwSubscriptionEdit, "RemoveUnsubscribe", item)
        Else
            bind_gvwSubscriptionEdit(gvwSubscriptionEdit, "Remove", item)
        End If


    End Sub

    Protected Sub btnRemoveRequestSubscribed_Click(ByVal sender As Object, ByVal e As System.EventArgs)

        Dim hdRequestSubscriptionCategory As HiddenField = CType(sender.parent.parent.FindControl("hdRequestSubscriptionCategory"), HiddenField)
        Dim hdRequestSubscriptionSubCategory As HiddenField = CType(sender.parent.parent.FindControl("hdRequestSubscriptionSubCategory"), HiddenField)
        Dim hdRequestSubscriptionSubscription As HiddenField = CType(sender.parent.parent.FindControl("hdRequestSubscriptionSubscription"), HiddenField)

        Dim lblRequestSubscriptionCategory As Label = CType(sender.parent.parent.FindControl("lblRequestSubscriptionCategory"), Label)
        Dim lblRequestSubscriptionSubCategory As Label = CType(sender.parent.parent.FindControl("lblRequestSubscriptionSubCategory"), Label)
        Dim lblRequestSubscriptionSubscription As Label = CType(sender.parent.parent.FindControl("lblRequestSubscriptionSubscription"), Label)

        Dim item As New SubscriptionItem
        item.Subscription_Category_ID = hdRequestSubscriptionCategory.Value
        item.Subscription_Subcategory_ID = hdRequestSubscriptionSubCategory.Value
        item.Subscription_ID = hdRequestSubscriptionSubscription.Value
        item.Subscription_Category_Description = lblRequestSubscriptionCategory.Text
        item.Subscription_Subcategory_Description = lblRequestSubscriptionSubCategory.Text
        item.Subscription_Description = lblRequestSubscriptionSubscription.Text
        item.Action = "Remove"

        Dim gvwSubscriptionEdit As GridView = CType(sender.parent.parent.parent.parent.parent.parent.FindControl("gvwSubscriptionEdit"), GridView)
        bind_gvwSubscriptionEdit(gvwSubscriptionEdit, "AddUnsubscribe", item)

    End Sub

    Protected Sub btnAddRequestSubscription_Click(ByVal sender As Object, ByVal e As System.EventArgs)

        Dim lstRequestSubscriptionCategory As DropDownList = CType(sender.parent.parent.FindControl("lstRequestSubscriptionCategory"), DropDownList)
        Dim lstRequestSubscriptionSubCategory As DropDownList = CType(sender.parent.parent.FindControl("lstRequestSubscriptionSubCategory"), DropDownList)
        Dim lstRequestSubscriptionName As DropDownList = CType(sender.parent.parent.FindControl("lstRequestSubscriptionName"), DropDownList)


        Dim t As New SubscriptionItem
        t.Subscription_Category_ID = lstRequestSubscriptionCategory.SelectedValue
        t.Subscription_Subcategory_ID = lstRequestSubscriptionSubCategory.SelectedValue
        t.Subscription_ID = lstRequestSubscriptionName.SelectedValue
        t.Action = "Add"

        Dim gvwSubscriptionEdit As GridView = CType(sender.parent.parent.parent.parent.parent.FindControl("gvwSubscriptionEdit"), GridView)
        bind_gvwSubscriptionEdit(gvwSubscriptionEdit, "Add", t)

    End Sub


    Protected Sub gvwSubscriptionEdit_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs)
        If ((e.Row.RowType = DataControlRowType.DataRow)) Then

            Try
                Dim lstRequestSubscriptionCategory As DropDownList = CType(e.Row.Cells(1).FindControl("lstRequestSubscriptionCategory"), DropDownList)
                Dim lstRequestSubscriptionSubCategory As DropDownList = CType(e.Row.Cells(2).FindControl("lstRequestSubscriptionSubCategory"), DropDownList)
                Dim lstRequestSubscriptionName As DropDownList = CType(e.Row.Cells(3).FindControl("lstRequestSubscriptionName"), DropDownList)

                Dim lblRequestSubscriptionCategory As Label = CType(e.Row.Cells(1).FindControl("lblRequestSubscriptionCategory"), Label)
                Dim lblRequestSubscriptionSubCategory As Label = CType(e.Row.Cells(2).FindControl("lblRequestSubscriptionSubCategory"), Label)
                Dim lblRequestSubscriptionSubscription As Label = CType(e.Row.Cells(3).FindControl("lblRequestSubscriptionSubscription"), Label)


                Dim RequestSubscriptionAction As Label = CType(e.Row.Cells(4).FindControl("lblRequestSubscriptionAction"), Label)
                Dim AddRequestSubscription As ImageButton = CType(e.Row.Cells(4).FindControl("btnAddRequestSubscription"), ImageButton)

                Dim item As SubscriptionItem = CType(e.Row.DataItem, SubscriptionItem)

                If (RequestSubscriptionAction.Text = "") Then
                    AddRequestSubscription.Visible = True
                    bind_SubscriptionCategory(lstRequestSubscriptionCategory, "")

                    lstRequestSubscriptionCategory.Visible = True
                    lstRequestSubscriptionSubCategory.Visible = True
                    lstRequestSubscriptionName.Visible = True
                    lblRequestSubscriptionCategory.Visible = False
                    lblRequestSubscriptionSubCategory.Visible = False
                    lblRequestSubscriptionSubscription.Visible = False
                Else
                    bind_SubscriptionCategory(lstRequestSubscriptionCategory, item.Subscription_Category_ID.ToString)
                    bind_SubscriptionSubCategory(item.Subscription_Category_ID.ToString, lstRequestSubscriptionSubCategory, item.Subscription_Subcategory_ID.ToString)
                    bind_SubscriptionSubscription(item.Subscription_Subcategory_ID.ToString, lstRequestSubscriptionName, item.Subscription_ID.ToString)
                    lstRequestSubscriptionCategory.Visible = False
                    lstRequestSubscriptionSubCategory.Visible = False
                    lstRequestSubscriptionName.Visible = False
                    lblRequestSubscriptionCategory.Visible = True
                    lblRequestSubscriptionSubCategory.Visible = True
                    lblRequestSubscriptionSubscription.Visible = True
                End If
            Catch ex As Exception

            End Try


        End If

    End Sub

    Protected Sub lstRequestSubscriptionCategory_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)

        Dim dd_sender As DropDownList = CType(sender, DropDownList)
        Dim dd_target As DropDownList = CType(sender.parent.parent.FindControl("lstRequestSubscriptionSubCategory"), DropDownList)
        Dim lstRequestSubscriptionName As DropDownList = CType(sender.parent.parent.FindControl("lstRequestSubscriptionName"), DropDownList)

        lstRequestSubscriptionName.Items.Clear()

        Dim id As String = dd_sender.SelectedItem.Value

        If (id <> "") Then
            bind_SubscriptionSubCategory(id, dd_target, "")
        End If

    End Sub

    Protected Sub lstRequestSubscriptionSubCategory_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)

        Try
            Dim dd_sender As DropDownList = CType(sender, DropDownList)
            Dim dd_target As DropDownList = CType(sender.parent.parent.FindControl("lstRequestSubscriptionName"), DropDownList)

            Dim id As String = dd_sender.SelectedItem.Value
            bind_SubscriptionSubscription(id, dd_target, "")

        Catch ex As Exception

        End Try


    End Sub

    Sub GetSubscriptionMaster(ItemCategoryCode As String, ByRef objMessage As MessageObject)

        Try

            If (System.Web.HttpContext.Current.Session("SubscriptionMaster") Is Nothing) Then

                RequestItemManager.Subscription_GetMaster(ItemCategoryCode, objMessage)

            End If

        Catch ex As Exception
            objMessage.MsgBody = ex.Message
        End Try


    End Sub

    Sub GetSubscribed_List(gvwSubscribedEdit As GridView)

        Try

            Dim lstSubscriptionItem As New List(Of SubscriptionItem)

            If (ViewState("lsSubscribed") Is Nothing) Then

                Dim txtEmployeeID As TextBox = CType(frmRequestItem.FindControl("txtEmployeeID"), TextBox)

                lstSubscriptionItem = RequestItemManager.Subscription_GetSubscribed(txtEmployeeID.Text)
                ViewState("lsSubscribed") = lstSubscriptionItem

            Else
                lstSubscriptionItem = ViewState("lsSubscribed")
            End If

            gvwSubscribedEdit.DataSource = lstSubscriptionItem
            gvwSubscribedEdit.DataBind()



        Catch ex As Exception

        End Try


    End Sub

    Sub GetSubscription_Pending(gvwSubscriptionEdit As GridView)
        Try
            Dim objMessage As MessageObject = New MessageObject
            Dim lstSubscriptionItem As List(Of SubscriptionItem) = New List(Of SubscriptionItem)

            If (ViewState("gvwSubscriptionEdit") Is Nothing) Then

                lstSubscriptionItem = RequestItemManager.GetSubscriptionDetails(Request.QueryString("id"), objMessage)


                Dim master As SubscriptionMaster = System.Web.HttpContext.Current.Session("SubscriptionMaster")

                For Each i As SubscriptionItem In lstSubscriptionItem
                    i.Subscription_Category_Description = (From s In master.Subscription_Category
                                                           Where s.Subscription_Category_ID = i.Subscription_Category_ID
                                                           Select s.Subscription_Category_Description).FirstOrDefault()

                    i.Subscription_Subcategory_Description = (From s In master.Subscription_Subcategory
                                                              Where s.Subscription_Subcategory_ID = i.Subscription_Subcategory_ID
                                                              Select s.Subscription_Subcategory_Description).FirstOrDefault()

                    i.Subscription_Description = (From s In master.Subscription
                                                  Where s.Subscription_ID = i.Subscription_ID
                                                  Select s.Subscription_Description).FirstOrDefault()
                Next

                ViewState("gvwSubscriptionEdit") = lstSubscriptionItem
            Else
                lstSubscriptionItem = ViewState("gvwSubscriptionEdit")
            End If

            gvwSubscriptionEdit.DataSource = lstSubscriptionItem
            gvwSubscriptionEdit.DataBind()

        Catch ex As Exception

        End Try
    End Sub

    Private Sub bind_gvwSubscriptionEdit(gv As GridView, type As String, Optional t As SubscriptionItem = Nothing)

        Try
            Dim lstSubscriptionItem As List(Of SubscriptionItem) = New List(Of SubscriptionItem)

            If Not (ViewState("gvwSubscriptionEdit") Is Nothing) Then
                lstSubscriptionItem = ViewState("gvwSubscriptionEdit")
            End If

            If (type = "AddUnsubscribe") Then

                If (lstSubscriptionItem.Any(Function(n) n.Subscription_Category_ID = t.Subscription_Category_ID And n.Subscription_Subcategory_ID = t.Subscription_Subcategory_ID And n.Subscription_ID = t.Subscription_ID)) Then
                    Call ShowPopupMessage("Record already exist in unsubscribe list", "W")
                    Return
                Else
                    lstSubscriptionItem.Insert(0, t)
                End If


            ElseIf (type = "RemoveUnsubscribe") Then

                lstSubscriptionItem.RemoveAll(Function(o) o.Subscription_Category_ID = t.Subscription_Category_ID And o.Subscription_Subcategory_ID = t.Subscription_Subcategory_ID And o.Subscription_ID = t.Subscription_ID)

            ElseIf (type = "Remove") Then

                lstSubscriptionItem.RemoveAll(Function(o) o.Subscription_Category_ID = t.Subscription_Category_ID And o.Subscription_Subcategory_ID = t.Subscription_Subcategory_ID And o.Subscription_ID = t.Subscription_ID)

            Else

                If Not (t Is Nothing) Then

                    If (t.Subscription_Category_ID = "" Or t.Subscription_ID = "" Or t.Subscription_Subcategory_ID = "") Then

                        Call ShowPopupMessage("Incomplete info", "W")
                        Return

                    Else

                        Dim lsSubscribed As List(Of SubscriptionItem) = New List(Of SubscriptionItem)

                        If Not (ViewState("lsSubscribed") Is Nothing) Then
                            lsSubscribed = ViewState("lsSubscribed")
                        End If

                        If (lstSubscriptionItem.Any(Function(n) n.Subscription_Category_ID = t.Subscription_Category_ID And n.Subscription_Subcategory_ID = t.Subscription_Subcategory_ID And n.Subscription_ID = t.Subscription_ID)) Then
                            Call ShowPopupMessage("Record already exist in list", "W")
                            gv.DataSource = lstSubscriptionItem
                            gv.DataBind()
                            Return
                        ElseIf (lsSubscribed.Any(Function(n) n.Subscription_Category_ID = t.Subscription_Category_ID And n.Subscription_Subcategory_ID = t.Subscription_Subcategory_ID And n.Subscription_ID = t.Subscription_ID)) Then
                            Call ShowPopupMessage("Record already subscribed", "W")
                            gv.DataSource = lstSubscriptionItem
                            gv.DataBind()
                            Return
                        Else

                            Dim master As SubscriptionMaster = System.Web.HttpContext.Current.Session("SubscriptionMaster")

                            t.Subscription_Category_Description = (From s In master.Subscription_Category
                                                                   Where s.Subscription_Category_ID = t.Subscription_Category_ID
                                                                   Select s.Subscription_Category_Description).FirstOrDefault()

                            t.Subscription_Subcategory_Description = (From s In master.Subscription_Subcategory
                                                                      Where s.Subscription_Subcategory_ID = t.Subscription_Subcategory_ID
                                                                      Select s.Subscription_Subcategory_Description).FirstOrDefault()

                            t.Subscription_Description = (From s In master.Subscription
                                                          Where s.Subscription_ID = t.Subscription_ID
                                                          Select s.Subscription_Description).FirstOrDefault()

                            lstSubscriptionItem.Add(t)
                        End If

                    End If

                End If

                Dim item As SubscriptionItem = New SubscriptionItem

                item.Subscription_Category_ID = String.Empty
                item.Subscription_Subcategory_ID = String.Empty
                item.Subscription_ID = String.Empty
                item.Action = String.Empty
                lstSubscriptionItem.Add(item)

            End If

            gv.DataSource = lstSubscriptionItem
            gv.DataBind()

            lstSubscriptionItem.RemoveAll(Function(o) o.Subscription_ID = String.Empty)
            ViewState("gvwSubscriptionEdit") = lstSubscriptionItem

        Catch ex As Exception

        End Try

    End Sub

    Private Sub bind_SubscriptionCategory(dd_target As DropDownList, value As String)

        Dim SubscriptionMaster As SubscriptionMaster = System.Web.HttpContext.Current.Session("SubscriptionMaster")

        dd_target.DataSource = SubscriptionMaster.Subscription_Category
        dd_target.DataTextField = "Subscription_Category_Description"
        dd_target.DataValueField = "Subscription_Category_ID"
        dd_target.DataBind()

        dd_target.Items.Insert(0, New ListItem("Select", ""))

        If (value <> "") Then
            If (dd_target.Items.FindByValue(value) IsNot Nothing) Then
                dd_target.SelectedValue = value
            End If
        End If

    End Sub

    Private Sub bind_SubscriptionSubCategory(id As String, dd_target As DropDownList, value As String)

        Dim SubscriptionMaster As SubscriptionMaster = System.Web.HttpContext.Current.Session("SubscriptionMaster")

        dd_target.Items.Clear()

        If (id <> "") Then
            Dim t As List(Of SubscriptionItem) = SubscriptionMaster.Subscription_Subcategory.Where(Function(s) s.Subscription_Category_ID = id).ToList()
            dd_target.DataSource = t
            dd_target.DataTextField = "Subscription_Subcategory_Description"
            dd_target.DataValueField = "Subscription_Subcategory_ID"
            dd_target.DataBind()

            dd_target.Items.Insert(0, New ListItem("Select", ""))

            If (value <> "") Then
                If (dd_target.Items.FindByValue(value) IsNot Nothing) Then
                    dd_target.SelectedValue = value
                End If
            End If
        End If

    End Sub

    Private Sub bind_SubscriptionSubscription(id As String, dd_target As DropDownList, value As String)

        Dim SubscriptionMaster As SubscriptionMaster = System.Web.HttpContext.Current.Session("SubscriptionMaster")

        dd_target.Items.Clear()

        If (id <> "") Then
            Dim t As List(Of SubscriptionItem) = SubscriptionMaster.Subscription.Where(Function(s) s.Subscription_Subcategory_ID = id).ToList()
            dd_target.DataSource = t
            dd_target.DataTextField = "Subscription_Description"
            dd_target.DataValueField = "Subscription_ID"
            dd_target.DataBind()

            dd_target.Items.Insert(0, New ListItem("Select", ""))

            If (value <> "") Then
                If (dd_target.Items.FindByValue(value) IsNot Nothing) Then
                    dd_target.SelectedValue = value
                End If
            End If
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

        Dim txtCompanyCode As HiddenField = CType(frmRequestItem.FindControl("txtCompanyCode"), HiddenField)
        Dim txtEmployeeID As TextBox = CType(frmRequestItem.FindControl("txtEmployeeID"), TextBox)
        Dim objMessage As MessageObject = Nothing

        Call LockingManager.ExtendLockRecord(txtCompanyCode.Value, EmployeeManager.GetEmployeeObjectProperty().Section_ID, txtEmployeeID.Text, tmrSessionExpiration, txtStartSessionExpiration, objMessage)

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
            Dim txtCompanyCode As HiddenField = CType(frmRequestItem.FindControl("txtCompanyCode"), HiddenField)
            Dim txtRequestSysNo As HiddenField = CType(frmRequestItem.FindControl("txtRequestSysNo"), HiddenField)
            Dim strLockedMessage As String = ""


            Dim strSessionID As String = EmployeeManager.GetEmployeeObjectProperty().Section_ID
            Dim strRecordID As String = txtRequestSysNo.Value

            objLocking = LockingManager.GetLocking(strSessionID, strRecordID, objMessage)

            If (objLocking Is Nothing) Then '--- Lock the record
                Call SetEnableLockUnlockButton(True)
                Call LockingManager.LockRecord(txtCompanyCode.Value, EmployeeManager.GetEmployeeObjectProperty().Section_ID, strRecordID, tmrSessionExpiration, tmrSessionExtension, txtStartSessionExpiration, objMessage)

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

            Dim txtCompanyCode As HiddenField = CType(frmRequestItem.FindControl("txtCompanyCode"), HiddenField)
            Dim txtRequestSysNo As HiddenField = CType(frmRequestItem.FindControl("txtRequestSysNo"), HiddenField)

            Call LockingManager.UnlockRecord(txtCompanyCode.Value, EmployeeManager.GetEmployeeObjectProperty().Section_ID, txtRequestSysNo.Value, tmrSessionExpiration, tmrSessionExtension, objMessage)

        Catch ex As Exception

            Response.Redirect("MessagePage.aspx?msgcode=" & objMessage.MsgCode)

        End Try

    End Sub

#End Region

#Region "Restricted Objects"

    Private Sub CheckRestriction_EditMode_AllButton()
        Dim btnLockModeRequestItem As Button = CType(frmRequestItem.FindControl("btnLockModeRequestItem"), Button)
        Dim txtRequestItemStatus As HiddenField = CType(frmRequestItem.FindControl("txtRequestItemStatus"), HiddenField)
        Dim txtRequestBy As HiddenField = CType(frmRequestItem.FindControl("txtRequestBy"), HiddenField)
        Dim txtOnBehalfBy As HiddenField = CType(frmRequestItem.FindControl("txtOnBehalfBy"), HiddenField)
        Dim txtEmployeeID As TextBox = CType(frmRequestItem.FindControl("txtEmployeeID"), TextBox)
        Dim pnlApproval As Panel = CType(frmRequestItem.FindControl("pnlApproval"), Panel)
        Dim objMessage As MessageObject = Nothing
        Dim UserID = GeneralManager.GetCurrentUserID
        Dim txtRequestSysNo As HiddenField = CType(frmRequestItem.FindControl("txtRequestSysNo"), HiddenField)
        Dim ObjRequestItemRemark As RequestItem
        Dim blnLock As Boolean = False

        Dim txtRequesterBy As TextBox = CType(frmRequestItem.FindControl("txtRequesterBy"), TextBox)
        Dim txtRequestStatusDesc As TextBox = CType(frmRequestItem.FindControl("txtRequestStatusDesc"), TextBox)


        If btnLockModeRequestItem IsNot Nothing Then
            'if rejected , LockMode button is enable
            If (EmployeeManager.GetEmployeeReportingTo(txtEmployeeID.Text, GeneralManager.GetCurrentUserID, objMessage) Or
                 EmployeeManager.GetEmployeeHOD(txtEmployeeID.Text, GeneralManager.GetCurrentUserID, objMessage) Or
                txtRequestBy.Value = UserID Or txtOnBehalfBy.Value = UserID
               ) And (txtRequestItemStatus.Value = GeneralManager.GetRequestItemStatusRejected Or txtRequestItemStatus.Value = GeneralManager.GetRequestStatusNew) Then
                blnLock = True

            ElseIf txtRequestItemStatus.Value = GeneralManager.GetRequestStatusPendingItemProviderReview Then
                'Checking if a user has multi item provider and check if alreayd approved
                If UserManager.GetUserItemProvider(UserID, GeneralManager.GetItemProviderITCode) IsNot Nothing Then
                    ObjRequestItemRemark = RequestItemManager.GetRequestItemRemark(txtRequestSysNo.Value, GeneralManager.GetItemProviderITCode, objMessage)
                    If ObjRequestItemRemark Is Nothing Then
                        blnLock = True
                    ElseIf ObjRequestItemRemark.Provider_Review_Status = GeneralManager.GetItemProviderReviewStatusPending Then
                        blnLock = True
                    Else
                        'else, LockMode button is disable
                        blnLock = False
                    End If
                End If
                If UserManager.GetUserItemProvider(UserID, GeneralManager.GetItemProviderHRCode) IsNot Nothing And blnLock <> True Then
                    ObjRequestItemRemark = RequestItemManager.GetRequestItemRemark(txtRequestSysNo.Value, GeneralManager.GetItemProviderHRCode, objMessage)
                    If ObjRequestItemRemark Is Nothing Then
                        blnLock = True
                    ElseIf ObjRequestItemRemark.Provider_Review_Status = GeneralManager.GetItemProviderReviewStatusPending Then
                        blnLock = True
                    Else
                        'else, LockMode button is disable
                        blnLock = False
                    End If
                End If
                If UserManager.GetUserItemProvider(UserID, GeneralManager.GetItemProviderCorporateSecretaryCode) IsNot Nothing And blnLock <> True Then
                    ObjRequestItemRemark = RequestItemManager.GetRequestItemRemark(txtRequestSysNo.Value, GeneralManager.GetItemProviderCorporateSecretaryCode, objMessage)
                    If ObjRequestItemRemark Is Nothing Then
                        blnLock = True
                    ElseIf ObjRequestItemRemark.Provider_Review_Status = GeneralManager.GetItemProviderReviewStatusPending Then
                        blnLock = True
                    Else
                        'else, LockMode button is disable
                        blnLock = False
                    End If
                End If
                'else, LockMode button is disable
                'blnLock = False
                'End If
            Else
                'else, LockMode button is disable
                blnLock = False
            End If

            If blnLock Then
                btnLockModeRequestItem.Visible = True
                'btnLockModeRequestItem.CssClass = "cssButton"
            Else
                btnLockModeRequestItem.Visible = False
                'btnLockModeRequestItem.CssClass = "cssButtonDisabled"
            End If

            'If txtRequestItemStatus.Value <> GeneralManager.GetRequestItemStatusActive And txtRequestItemStatus.Value <> GeneralManager.GetRequestItemStatusInactive And txtRequestItemStatus.Value <> GeneralManager.GetRequestItemStatusFulfilled Then
            '  pnlApproval.Visible = True
            '  Dim lstRequestItemApprovals As List(Of Approval) = New List(Of Approval)
            '  objMessage = New MessageObject
            '  Dim i As Integer
            '  Dim strHODApproverID As String = ""
            '  Dim strApprover1ID As String = ""
            '  lstRequestItemApprovals = ApprovalManager.GetApprovalItems(Request.QueryString("id"), Request.QueryString("eid"), objMessage, "")
            '  For i = 0 To lstRequestItemApprovals.Count - 1
            '    If lstRequestItemApprovals(i).HODApprover_ID <> "" Then strHODApproverID = lstRequestItemApprovals(i).HODApprover_ID
            '    If lstRequestItemApprovals(i).Approver1_ID <> "" Then
            '      strApprover1ID = lstRequestItemApprovals(i).Approver1_ID
            '      Exit For
            '    End If

            '  Next


            'Else
            '  Dim objHistory As SystemAccess = New SystemAccess
            '  objHistory = SystemAccessManager.GetLastHistoryByRequestID(txtRequestSysNo.Value, objMessage)
            '  Dim objMaster As Master = MasterManager.GetMaster(GeneralManager.GetApprovalStatusApproved, "SYSAPPROVALITEMSTATUS", objMessage)
            '  If objHistory IsNot Nothing Then

            '  Else
            '    pnlApproval.Visible = False
            '  End If


            'End If
        End If
    End Sub

    Private Sub CheckRestriction_InsertMode_Screen()

        Call UserManager.GetIsRestrictedAccess("IRHD002", False)

    End Sub

    Private Sub CheckRestriction_EditMode_Screen()

        Call UserManager.GetIsRestrictedAccess("IRHD003", False)

    End Sub

    Private Sub CheckRestriction_EditMode_LockModeRequestButton()

        Dim btnLockModeRequestItem As Button = CType(frmRequestItem.FindControl("btnLockModeRequestItem"), Button)
        Dim txtRequestBy As HiddenField = CType(frmRequestItem.FindControl("txtRequestBy"), HiddenField)
        Dim txtOnBehalfBy As HiddenField = CType(frmRequestItem.FindControl("txtOnBehalfBy"), HiddenField)
        Dim strActor As String = ""
        Dim lstActor As List(Of Employee) = New List(Of Employee)
        'Dim objEmployee As Employee = New Employee
        Dim objMessage As MessageObject = New MessageObject
        Dim blnActor As Boolean = False
        Dim txtRequestItemStatus As HiddenField = CType(frmRequestItem.FindControl("txtRequestItemStatus"), HiddenField)

        If Not String.IsNullOrEmpty(txtOnBehalfBy.Value) Then
            If txtOnBehalfBy.Value <> txtRequestBy.Value Then
                strActor = txtOnBehalfBy.Value
            Else
                strActor = txtRequestBy.Value
                lstActor = EmployeeManager.GetActiveRequesterDelegation(strActor, objMessage)
            End If
        Else
            strActor = txtRequestBy.Value
            lstActor = EmployeeManager.GetActiveRequesterDelegation(strActor, objMessage)
        End If

        lstActor.Add(New Employee(strActor))

        If (UserManager.GetIsRestrictedAccess("IRHD007", True)) Then
            btnLockModeRequestItem.Visible = False
            btnLockModeRequestItem.CssClass = "cssButtonDisabled"
        Else

            If txtRequestItemStatus.Value = GeneralManager.GetRequestStatusPendingItemProviderReview Then Exit Sub
            For Each objEmp In lstActor
                If objEmp.Employee_ID = GeneralManager.GetCurrentUserID Then
                    blnActor = True
                    Exit For
                End If
            Next
            If Not blnActor Then

                btnLockModeRequestItem.Visible = False
                btnLockModeRequestItem.CssClass = "cssButtonDisabled"
            End If
        End If


    End Sub

    Private Sub CheckRestriction_EditMode_SaveRequestButton()

        Dim btnSaveRequestItem As Button = CType(frmRequestItem.FindControl("btnSaveRequestItem"), Button)
        Dim btnSaveAsDraft As Button = CType(frmRequestItem.FindControl("btnSaveAsDraft"), Button)
        If (UserManager.GetIsRestrictedAccess("IRHD005", True)) Then
            btnSaveRequestItem.Visible = False
            btnSaveRequestItem.CssClass = "cssButtonDisabled"
            btnSaveAsDraft.Visible = False
        End If

    End Sub

    Private Sub CheckRestriction_EditMode_SaveNewRequestButton()

        '-----------------------------------------------------------------------------------------
        '---  1. Combination of AddNewUserButton and SaveUserButton.                       ---
        '-----------------------------------------------------------------------------------------

        'Dim btnSaveNewEmployee As Button = CType(frmEmployee.FindControl("btnSaveNewEmployee"), Button)

        'If (UserManager.GetIsRestrictedAccess("IRHD004", True)) Or (UserManager.GetIsRestrictedAccess("IRHD005", True)) Then
        '  btnSaveNewEmployee.Visible = False
        '  btnSaveNewEmployee.CssClass = "cssButtonMidDisabled"
        'End If

    End Sub

    Private Sub CheckRestriction_EditMode_DeleteRequestButton()

        Dim btnDeleteRequestItem As Button = CType(frmRequestItem.FindControl("btnDeleteRequestItem"), Button)

        If (UserManager.GetIsRestrictedAccess("IRHD006", True)) Then
            btnDeleteRequestItem.Visible = False
            btnDeleteRequestItem.CssClass = "cssButtonDisabled"
        End If

    End Sub

    Private Sub CheckRestriction_EditMode_AddNewRequestButton()

        'Dim btnAddNewEmployee As Button = CType(frmEmployee.FindControl("btnAddNewEmployee"), Button)

        'If (UserManager.GetIsRestrictedAccess("IRHD004", True)) Then
        '  btnAddNewEmployee.Visible = False
        '  btnAddNewEmployee.CssClass = "cssButtonDisabled"
        'End If

    End Sub

    Private Sub CheckRestriction_EditMode_AuditRequestButton()

        Dim btnAuditRequestItem As Button = CType(frmRequestItem.FindControl("btnAuditRequestItem"), Button)

        If (UserManager.GetIsRestrictedAccess("IRHD008", True)) Then
            btnAuditRequestItem.Visible = False
            btnAuditRequestItem.CssClass = "cssButtonDisabled"
        End If

    End Sub

    Private Sub CheckRestriction_EditMode_PrintRequestButton()

        Dim btnPrintRequestItem As Button = CType(frmRequestItem.FindControl("btnPrintRequestItem"), Button)

        If (UserManager.GetIsRestrictedAccess("IRHD009", True)) Then
            btnPrintRequestItem.Visible = False
            btnPrintRequestItem.CssClass = "cssButtonDisabled"
        End If

    End Sub

    Private Sub CheckRestriction_EditMode_PrintSummarySystemRequestButton()
        Dim txtEmployeeID As TextBox = CType(frmRequestItem.FindControl("txtEmployeeID"), TextBox)
        Dim ObjMessage As MessageObject = Nothing
        Dim btnSummarySystemRequest As Button = CType(frmRequestItem.FindControl("btnSummarySystemRequest"), Button)

        If (UserManager.GetIsRestrictedAccess("IRHD010", True)) Then
            btnSummarySystemRequest.Visible = False
            btnSummarySystemRequest.CssClass = "cssButtonLongDisabled"
        End If
        If Not EmployeeManager.GetEmployeeReportingTo(txtEmployeeID.Text, GeneralManager.GetCurrentUserID, ObjMessage) And
          Not EmployeeManager.GetEmployeeHOD(txtEmployeeID.Text, GeneralManager.GetCurrentUserID, ObjMessage) Then
            btnSummarySystemRequest.Visible = False
            btnSummarySystemRequest.CssClass = "cssButtonLongDisabled"
        End If
    End Sub



    Private Sub CheckRestriction_EditMode_ProviderReviewButton()
        Dim btnITProviderReview As Button = CType(pnlITProviderReview.FindControl("btnITProviderReview"), Button)
        Dim btnHRProviderReview As Button = CType(pnlHRProviderReview.FindControl("btnHRProviderReview"), Button)
        Dim btnCSProviderReview As Button = CType(pnlCSProviderReview.FindControl("btnCSProviderReview"), Button)
        Dim btnITProviderReviewWComment As Button = CType(pnlITProviderReview.FindControl("btnITProviderReviewWComment"), Button)
        Dim btnHRProviderReviewWComment As Button = CType(pnlHRProviderReview.FindControl("btnHRProviderReviewWComment"), Button)
        Dim btnCSProviderReviewWComment As Button = CType(pnlCSProviderReview.FindControl("btnCSProviderReviewWComment"), Button)
        If (UserManager.GetIsRestrictedAccess("IRHD011", True)) Then
            btnITProviderReview.Visible = False
            btnHRProviderReview.Visible = False
            btnCSProviderReview.Visible = False
            btnITProviderReviewWComment.Visible = False
            btnHRProviderReviewWComment.Visible = False
            btnCSProviderReviewWComment.Visible = False
        End If
    End Sub


    Private Sub CheckRestriction_EditMode_ProviderRejectButton()

        Dim btnITProviderReject As Button = CType(pnlITProviderReview.FindControl("btnITProviderReject"), Button)
        Dim btnHRProviderReject As Button = CType(pnlHRProviderReview.FindControl("btnHRProviderReject"), Button)
        Dim btnCSProviderReject As Button = CType(pnlCSProviderReview.FindControl("btnCSProviderReject"), Button)

        If (UserManager.GetIsRestrictedAccess("IRHD012", True)) Then
            btnITProviderReject.Visible = False
            btnHRProviderReject.Visible = False
            btnCSProviderReject.Visible = False
            btnITProviderReject.CssClass = "cssButtonDisabled"
            btnHRProviderReject.CssClass = "cssButtonDisabled"
            btnCSProviderReject.CssClass = "cssButtonDisabled"
        End If
    End Sub
#End Region


End Class


